/* ============================================================
   手势提示桥接层（student/typing.aspx 专用，配合 js/typing.js 使用）
   移植打字宝典（mychinese.aspx / mytype.aspx）的 vkeyboardhand
   真实手势组件：真实手型 SVG + 按键手势 + 键帽按下高亮 + 真实键盘
   联动（listenKeyboard 由 js/vkreal.js 统一维护，含 IME 残留兜底）。

   对外接口与旧版手画 SVG 完全一致，typing.js 零改动：
     window.TypingHand.show(ch)   预告下一个要按的键（600ms 保活刷新，持续显示）
     window.TypingHand.clear()    清除预告

   组件键名（vkeyboardhand.umd.js _codeToKey）：
     字母小写 / 数字 / space / enter / backspace / tab / capslock /
     shift-left / shift-right / control / alt-left / alt-right /
     minus / equal / backslash / semicolon / quote / dot(,. 共用) /
     slash / tilda(`) / left-center-bracket([) / right-center-bracket(])
   ============================================================ */
(function () {
    var wrap = document.getElementById('typingKeyPad');
    var label = document.getElementById('typingHandLabel');
    var toggleBtn = document.getElementById('typingHandToggle');
    if (!wrap) {
        return;
    }

    // 上档符号 → 基本键（Shift 组合）
    var SHIFT_MAP = {
        '~': '`', '!': '1', '@': '2', '#': '3', '$': '4', '%': '5', '^': '6',
        '&': '7', '*': '8', '(': '9', ')': '0', '_': '-', '+': '=', '{': '[',
        '}': ']', '|': '\\', ':': ';', '"': "'", '<': ',', '>': '.', '?': '/'
    };
    // 无 Shift 的符号 → 组件键名
    var NAME_MAP = {
        '`': 'tilda', '-': 'minus', '=': 'equal', '[': 'left-center-bracket',
        ']': 'right-center-bracket', '\\': 'backslash', ';': 'semicolon',
        "'": 'quote', ',': 'dot', '.': 'dot', '/': 'slash',
        '\n': 'enter', '\r': 'enter'
    };
    // 左手管辖的字符（决定按哪个 Shift：左手按键 → 右手小指 Shift）
    var LEFT_SET = '12345qwertasdfgzxcvb';
    // 组件键名 → 展示名
    var SHOW_NAME = {
        space: '空格', enter: 'Enter', backspace: '退格',
        'tilda': '`', minus: '-', equal: '=',
        'left-center-bracket': '[', 'right-center-bracket': ']',
        backslash: '\\', semicolon: ';', quote: "'", dot: ', / .', slash: '/'
    };

    var pressed = [];   // 当前由本层 press 的键（不含真实按键联动）
    var lastCh = '';
    var hidden = false;
    // 组件是异步初始化的：create() 立即返回实例，但 SVG 要等网络/解析完成后
    // _mountKeyboard() 才填充 keyPaths，且 _init() 末尾会 _reset(true) 清空一次。
    // 若此时 press（如页面 init 亮第一个词首字母），会被组件 press() 里的
    // `if (!this.keyPaths[key]) return` 直接吞掉，导致"第一个词不提示"。
    // 这里记录"待重放"的目标键，等 keyPaths 就绪后补发一次。
    var pendingReplay = false;
    var replayTimer = null;
    // 目标键守护：真实 IME（尤其中文选字）事件顺序因输入法而异，可能出现
    // show(ch) 的 press 刚按下就被紧随的 composition/input 兜底逻辑清掉，
    // 表现为"提示闪一下就没了/上屏后不再提示"。show 后短窗口内检查一次，
    // 若目标键意外丢失则补发；切词/清空时自动取消，不干扰 5 秒保活。
    var guardTimer = null;
    var guardTarget = '';   // 当前守护的组件键名
    try {
        hidden = localStorage.getItem('lsTypingHandHidden') === '1';
    } catch (e) { }

    function vk() {
        return window.__vkReal;
    }

    /** 组件是否已挂载键盘（keyPaths 就绪，press 才会生效） */
    function vkMounted() {
        var v = vk();
        return !!(v && v.keyPaths && Object.keys(v.keyPaths).length > 0);
    }

    function releaseAll() {
        var v = vk();
        if (v && v.release) {
            for (var i = 0; i < pressed.length; i++) {
                try { v.release(pressed[i]); } catch (e) { }
            }
        }
        pressed = [];
    }

    function pressKey(name) {
        var v = vk();
        if (!v || !v.press) { return false; }
        // 组件已挂载但该键不存在 → 真正无效，标记待重放
        if (!v.keyPaths || !v.keyPaths[name]) {
            pendingReplay = true;
            return false;
        }
        try { v.press(name); pressed.push(name); return true; } catch (e) {
            pendingReplay = true;
            return false;
        }
    }

    /** show 后短窗口守护：目标键若被 IME 兜底逻辑清掉则补发一次 */
    function armGuard(baseName) {
        if (guardTimer) { window.clearTimeout(guardTimer); guardTimer = null; }
        guardTarget = baseName;
        guardTimer = window.setTimeout(function () {
            guardTimer = null;
            var v = vk();
            // 目标已变（切词/清空）不补；组件未就绪不补
            if (!lastCh || !v || !v.held || !vkMounted()) { return; }
            if (guardTarget && !v.held[guardTarget] && v.press) {
                try { v.press(guardTarget); } catch (e) { }
            }
        }, 120);
    }

    /** keyPaths 就绪后，把当前 lastCh 重新 show 一次（补发被吞掉的初始提示） */
    function ensureReplay() {
        if (!pendingReplay) { return; }
        if (!vkMounted()) {
            // 组件还没挂载完，稍后再试（最多约 5 秒，之后放弃避免空转）
            if (replayTimer) { return; }
            replayTimer = window.setTimeout(function () {
                replayTimer = null;
                ensureReplay();
            }, 120);
            return;
        }
        pendingReplay = false;
        // 组件挂载完成的瞬间 _reset(true) 可能刚好执行，稍延迟一拍再补发更稳
        window.setTimeout(function () {
            if (lastCh) {
                show(lastCh);
            }
        }, 60);
    }

    // 字符 → { base: 组件键名, shift: 是否需要 Shift }；解析不出返回 null
    function resolveCh(ch) {
        if (!ch) { return null; }
        if (ch === ' ') { return { base: 'space' }; }
        if (NAME_MAP[ch]) { return { base: NAME_MAP[ch] }; }
        if (ch >= 'A' && ch <= 'Z') { return { base: ch.toLowerCase(), shift: true }; }
        if (SHIFT_MAP[ch]) { return { base: SHIFT_MAP[ch], shift: true }; }
        if ((ch >= 'a' && ch <= 'z') || (ch >= '0' && ch <= '9')) {
            return { base: ch };
        }
        return null;
    }

    function shiftSideOf(base) {
        // 左手按键 → 右手小指按 Shift；反之亦然
        return base && LEFT_SET.indexOf(base.charAt(0)) >= 0 ? 'shift-right' : 'shift-left';
    }

    function keyText(base) {
        if (SHOW_NAME[base]) { return SHOW_NAME[base]; }
        return base.length === 1 ? base.toUpperCase() : base;
    }

    function show(ch) {
        lastCh = ch || '';
        // 收起手势只隐藏手型图层（CSS），键盘键帽高亮仍继续工作
        releaseAll();
        var r = resolveCh(ch);
        if (!r) {
            if (label) { label.textContent = ''; }
            return;
        }
        var ok = pressKey(r.base);
        if (r.shift) {
            ok = pressKey(shiftSideOf(r.base)) && ok;
        }
        // press 被吞（组件未挂载完）→ 挂起重放，等 keyPaths 就绪后补发
        if (!ok || !vkMounted()) {
            pendingReplay = true;
            ensureReplay();
        } else {
            // 组件已就绪：短窗口守护，防止 press 被 IME 兜底逻辑清掉
            armGuard(r.base);
        }
        if (label) {
            var txt = '目标键 ' + keyText(r.base);
            if (r.shift) {
                txt += '（' + (r.base && LEFT_SET.indexOf(r.base.charAt(0)) >= 0 ? '右手' : '左手') + '小指按 Shift）';
            }
            label.textContent = txt;
        }
    }

    /** 低频保活（对齐 mychinese.aspx 思路）：vkreal.js 看门狗对提示键只保活
        5 秒，超时即 release。这里每 600ms 检查一次，目标键不在 held 态就重新
        press——学生停手思考时高亮持续显示，直到打对切换目标。只在丢键时补发，
        不覆盖真实按键联动；clear() 清空 lastCh 后自然停止补发。 */
    function keepAlive() {
        var v = vk();
        if (!lastCh || !v || !v.held || !v.press || !vkMounted()) { return; }
        var r = resolveCh(lastCh);
        if (!r) { return; }
        if (!v.held[r.base]) { try { v.press(r.base); } catch (e) { } }
        if (r.shift) {
            var sh = shiftSideOf(r.base);
            if (!v.held[sh]) { try { v.press(sh); } catch (e) { } }
        }
    }

    function clear() {
        releaseAll();
        lastCh = '';
        pendingReplay = false;
        guardTarget = '';
        if (replayTimer) { window.clearTimeout(replayTimer); replayTimer = null; }
        if (guardTimer) { window.clearTimeout(guardTimer); guardTimer = null; }
        if (label) { label.textContent = '待输入'; }
    }

    function applyHidden(v) {
        hidden = v;
        var cls = ' ' + wrap.className + ' ';
        if (v) {
            wrap.className = cls.replace(' typing-hand-off ', ' ') + ' typing-hand-off ';
        } else {
            wrap.className = cls.replace(' typing-hand-off ', ' ').replace(/^\s+|\s+$/g, '');
        }
        try { localStorage.setItem('lsTypingHandHidden', v ? '1' : '0'); } catch (e) { }
        if (toggleBtn) { toggleBtn.textContent = v ? '展开手势' : '收起手势'; }
        // 收起只隐藏手型图层，键盘与键帽高亮继续工作；展开时恢复当前提示
        if (!v && lastCh) {
            show(lastCh);
        }
    }

    if (toggleBtn) {
        toggleBtn.onclick = function () { applyHidden(!hidden); };
    }
    if (hidden) {
        applyHidden(true);
    } else if (label) {
        label.textContent = '待输入';
    }

    // 提示键保活：每 600ms 补发被看门狗回收的目标键（见 keepAlive）
    window.setInterval(keepAlive, 600);

    // 供 js/typing.js 的键位高亮钩子调用（接口与旧版一致）
    window.TypingHand = { show: show, clear: clear };
})();
