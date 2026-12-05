/* ============================================================
   实时手势键盘（非入门页专用：mytype.aspx / mychinese.aspx）
   - 组件原样复用 student/typeraloud/vendor/vkeyboardhand，零改动
   - listenKeyboard:true  → 按下哪个键就亮哪个键，松开复位（不提前预告）
   - preventScroll:false  → 必须！否则 Space/Tab 被 preventDefault，
     中文输入法空格选字、文章打字空格都会失效
   - 页面 URL 是 /student/xxx.aspx，SVG 相对路径要带 typeraloud/ 前缀
   - 手：待机 = 双手放在基准键上；按键 = 动的那只手换成按键手势，
     不动的那只手继续留在基准键（组件原版 showHandBoth:false 分支）。
     入门页 typeraloud 不传该选项，仍走原版双手常显，零影响。
   - Shift 兜底：输入法切换中英文时 Shift 的 keyup 常被改写/吞掉，
     组件按 e.code 映射不到键名 → held 残留 → 手势与键帽一直高亮。
     这里按事件自带的 shiftKey 物理状态复位，不动组件本体。
   - 空格：FINGER_MAP 里 space 是拇指 'th'，组件判左右侧时谁都不算，
     按住时会出现「两只自然手 + hand-space」三套重影 → 只在按住期间
     压掉右手自然手（作用域样式），松手自动恢复。
   - v134 普通字母键兜底：IME 组合期 keyup 会被吞或把 e.code 置空
     （e.key 变成 Process/229），组件 _onKeyUp 的 _codeToKey 返回 null
     就直接 return → held['w'|'d'] 永远删不掉，键帽和手势一直按住；
     而 window blur 又恰好触发组件 reset() → 表现为「失焦就正常」。
     这里用三层复位（keyup 用 e.key 归一补刀 / 新键到来清扫旧按下态 /
     超时看门狗）兜住，组件本体与入门页 app.js 均零改动。
   ============================================================ */
(function () {
    if (typeof window.VKeyboardHand === 'undefined') return;
    var box = document.getElementById('vkContainer');
    if (!box) return;

    function fit() {
        var root = box.querySelector('.vk-hand');
        if (!root) return;
        // 键盘缩小一点：上限 0.85（原 1.2），宽屏也不放大到铺满
        var scale = Math.min(0.85, Math.max(0.52, box.clientWidth / 1000));
        root.style.transformOrigin = 'top center';
        root.style.transform = 'scale(' + scale + ')';
        box.style.height = Math.ceil(6 + 305 * scale) + 'px';
        box.style.textAlign = 'center';
    }

    try {
        /* ---- v134：普通字母键 held 残留兜底（只在本文件，组件零改动） ---- */
        var heldAt = {};   // 组件键名 -> 最后一次 keydown 时刻（长按自动重复会刷新）
        var hintUntil = {}; // 页面提示键 -> 保活截止时刻（提示显示后至少保留 5 秒）
        // 这些键用户可能合法长按，交给原有 dropShift / blur 处理，不主动清扫
        var MODS = {
            'shift-left': 1, 'shift-right': 1,
            control: 1, 'alt-left': 1, 'alt-right': 1
        };
        function isMod(k) { return !!MODS[k]; }

        // 组件 _onKeyUp 只认 e.code；IME 组合期 code 为空时，用 e.key 再解一次
        function resolveKey(e) {
            var code = e.code || '';
            if (/^Key[A-Z]$/.test(code)) return code.slice(3).toLowerCase();
            if (/^Digit[0-9]$/.test(code)) return code.slice(5);
            var k = e.key || '';
            if (/^[a-zA-Z0-9]$/.test(k)) return k.toLowerCase();
            return null;
        }

        // 清掉超过 age 毫秒仍挂着的非修饰键（exceptKey = 本次刚按下的键）
        function sweepStale(exceptKey, age) {
            if (!v || !v.held) return;
            var now = Date.now();
            var keys = Object.keys(v.held);
            for (var i = 0; i < keys.length; i++) {
                var k = keys[i];
                if (k === exceptKey || isMod(k)) continue;
                // 页面主动点亮的「下一个键」提示在保活期内不清理
                if (hintUntil[k] && now < hintUntil[k]) continue;
                var t = heldAt[k] || now;
                if (now - t < age) continue;
                v.release(k);            // 触发组件 onKeyUp → delete heldAt[k]
                delete heldAt[k];
                delete hintUntil[k];
            }
        }

        function onVkDown(key) {
            if (!key || isMod(key)) return;
            heldAt[key] = Date.now();
            // keyup 整个被吞时，下一次按键立刻把 400ms 前的旧按下态复位
            sweepStale(key, 400);
        }

        var v = window.VKeyboardHand.create('#vkContainer', {
            keyboard: 'typeraloud/vendor/vkeyboardhand/keyboard.svg',
            hand: 'typeraloud/vendor/vkeyboardhand/hand.svg?v=130',
            theme: 'colorful',
            listenKeyboard: true,
            preventScroll: false,
            enableClick: false,
            // false = 按键时同侧自然手让位给按键手势，对侧自然手保留
            // → 屏幕上始终两只手、手会动、且不重影
            showHandBoth: false,
            showBanner: false,
            // 组件 press()/release() 自带的回调，用来维护 heldAt
            onKeyDown: function (info) { onVkDown(info.key); },
            onKeyUp: function (info) { delete heldAt[info.key]; },
            onReady: fit
        });
        window.__vkReal = v;
        // 页面调用 press() 显示的是「下一个键」的提示，不是真实按键，
        // 让它在 5 秒内不被 1.2 秒看门狗提前复位；真实键盘按键不走这里。
        if (v) {
            var rawPress = v.press;
            var rawReset = v.reset;
            if (rawPress) {
                v.press = function (key) {
                    var r = rawPress.apply(v, arguments);
                    if (key && !isMod(key)) { hintUntil[key] = Date.now() + 5000; }
                    return r;
                };
            }
            if (rawReset) {
                v.reset = function () {
                    hintUntil = {};
                    return rawReset.apply(v, arguments);
                };
            }
        }
        // options 合并 + 显式 API 双保险，确保只有这两个实时页生效
        if (v && v.setShowHandBoth) v.setShowHandBoth(false);
        if (window.addEventListener) window.addEventListener('resize', fit);

        /* ---- 空格三手重影兜底（组件零改动，作用域只限本容器） ---- */
        var st = document.createElement('style');
        st.type = 'text/css';
        st.appendChild(document.createTextNode(
            '#vkContainer.vk-space-down .vk-hand-layer g#hand-neutral-right{display:none !important;}' +
            /* ---- 键帽显示大写字母（对齐真实键盘键帽印刷）----
               keyboard.svg 每个字母键画了两份文本：letter-upper-*（大写，仅 st1）与
               letter-lower-*（小写，st1 b st2）；组件 CSS .st1{opacity:0} 默认全藏、
               .st2{opacity:1} 只放行小写，于是键帽只见小写。这里反过来：藏小写、
               放大写并补齐 26px 加粗与 colorful 主题墨色。
               注意选择器不带 #vkContainer 前缀：带 ID 会压过 text.active 的白字
               规则，按键高亮（深底）时字母会变深墨色看不见；不带 ID 时
               .active{fill:#fff}（0-4-0）优先于本规则（0-1-0），高亮态白字正常。
               键位定位按元素 id 归并（umd.js 剥掉 upper/lower 前缀），改显示不
               影响高亮与按键映射。 */
            '[id^="letter-lower-"]{opacity:0 !important;}' +
            /* dominant-baseline:central：大写文本基线原在键帽上部（y≈75，键帽
               62~98），字母整体偏高且按压高亮时顶部出块；central 让字形垂直
               居中于原基线位置，视觉正好落在键帽中间 */
            '[id^="letter-upper-"]{opacity:1 !important;font-size:26px !important;font-weight:bold;fill:#26303c;dominant-baseline:central;}'
        ));
        (document.head || document.documentElement).appendChild(st);

        function syncSpace() {
            if (!v || !v.held) return;
            if (v.held['space']) box.classList.add('vk-space-down');
            else box.classList.remove('vk-space-down');
        }

        /* ---- Shift 松开兜底（实时页专用，组件与入门页零改动） ----
           组件 _onKeyUp 用 e.code 查表，表内只有 ShiftLeft/ShiftRight；
           输入法切中英文时 keyup 常变成 e.key='Shift' / e.code='' 甚至整个丢事件，
           于是 held['shift-left'|'shift-right'] 永远删不掉，手势与键帽一直按住。
           浏览器事件里的 shiftKey 才是物理状态，用它复位最可靠。 */
        function dropShift() {
            if (!v || !v.held) return;
            if (v.held['shift-left']) v.release('shift-left');
            if (v.held['shift-right']) v.release('shift-right');
        }
        if (window.addEventListener) {
            window.addEventListener('keyup', function (e) {
                // Shift 自己的 keyup（不管 code 被改成什么）或任意键松开时
                // shiftKey=false，都说明 Shift 已物理松开
                if (e.key === 'Shift' || !e.shiftKey) dropShift();
                // v134：组件没解出键名时（IME 把 code 置空 / key 变成 Process），
                // 先按 e.key 归一补一刀；仍完全认不出，就说明这次 keyup 被 IME
                // 改写过 —— 把「最近按下的非修饰键」视为本次松手立即复位，不必等
                // 新键清扫或看门狗。功能键 keyup 有明确 code，不参与猜测，避免
                // Backspace / Enter 的 keyup 误清还在按着的字母键。
                var k = resolveKey(e);
                if (k) {
                    if (v && v.held && v.held[k]) v.release(k);
                } else if (!e.code || e.key === 'Process' || e.key === 'Unidentified' || e.key === '') {
                    var cand = null, last = -1;
                    if (v && v.held) {
                        Object.keys(v.held).forEach(function (kk) {
                            if (isMod(kk)) return;
                            var t = heldAt[kk] || 0;
                            if (t > last) { last = t; cand = kk; }
                        });
                    }
                    if (cand) v.release(cand);
                }
                syncSpace();
            }, true);
            window.addEventListener('keydown', function (e) {
                // keyup 被输入法整个吞掉时，下一次按键立刻复位
                if (!e.shiftKey) dropShift();
                // 空格选字后输入法可能吞掉 keyup：来了别的键就说明空格已松开
                if (e.code !== 'Space' && v && v.held && v.held['space']) v.release('space');
                syncSpace();
            }, true);
            // 组合/输入过程中的兜底：只清非修饰键残留与空格。
            // 这里不能调 dropShift —— 用户按住 Shift 打大写字母也会触发 input，
            // 无物理状态可判，误清会让按键手势闪掉。
            function onInputFallback() {
                sweepStale(null, 350);
                if (v && v.held && v.held['space']) v.release('space');
                syncSpace();
            }
            if (document.addEventListener) {
                document.addEventListener('compositionstart', onInputFallback, true);
                document.addEventListener('compositionend', onInputFallback, true);
                document.addEventListener('input', onInputFallback, true);
            }
            // 超时看门狗：keyup 彻底丢失且用户停手不打了，1.2 秒后也自动松手；
            // 长按会自动重复 keydown → onVkDown 刷新时刻，不会被误释放
            window.setInterval(function () {
                sweepStale(null, 1200);
                syncSpace();
            }, 300);
            // 组件只在 window blur 时 reset；切标签页/页面隐藏时补一层
            function resetAll() {
                if (v && v.reset) v.reset();
                heldAt = {};
                syncSpace();
            }
            if (document.addEventListener) {
                document.addEventListener('visibilitychange', function () {
                    if (document.hidden) resetAll();
                }, true);
            }
            window.addEventListener('pagehide', resetAll, true);
        }
    } catch (e) {
        if (box) box.style.display = 'none';
    }
})();
