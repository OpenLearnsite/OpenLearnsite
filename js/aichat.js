/**
 * aichat.js — 学生端 AI 对话助手
 *
 * 功能：
 *  - 页面加载时调用 aichat.ashx?action=status 判断是否启用了 chat 场景技能；
 *  - 已启用：显示右下角悬浮助手按钮，点击展开对话面板；
 *  - 学生可多轮提问，助手按技能提示词回答，历史对话存入 localStorage（按学号分 key）实现记忆。
 *
 * 说明：
 *  - 若页面里已有 .aichat-launcher 元素（母版页内固定悬浮图标），复用该元素做入口；
 *  - 没有则自动创建一个右下角按钮。
 */
(function (window, $) {
    'use strict';

    var API = 'aichat.ashx';
    var _cfg = {
        enabled: false,
        skillName: 'AI 助手',
        providerReady: false,
        studentName: '',
        studentNum: '',
        maxHistory: 40,         // localStorage 保留的最大条数
        access: 'normal',       // 服务端管控状态：normal / warned / blocked
        warnMessage: '请围绕本节课内容正常提问。',
        blockMessage: '你的对话已被暂停。'
    };
    var _panel = null;
    var _listEl = null;
    var _inputEl = null;
    var _debugEl = null;
    var _sending = false;
    var _fullscreen = false;
    var _panelBase = null;
    var _lastDebug = null;      // 最近一次发送给 DeepSeek 的请求内容（调试用）
    var _cid = '';

    function detectCid() {
        if (window.CURRENT_CID) { _cid = String(window.CURRENT_CID); return; }
        if (window.StudentCourseCid) { _cid = String(window.StudentCourseCid); return; }
        // Scm.master 学案页把 cid 放在 __learnStatus 中
        if (window.__learnStatus && window.__learnStatus.cid && /^\d+$/.test(String(window.__learnStatus.cid))) { _cid = String(window.__learnStatus.cid); return; }
        var cands = document.querySelectorAll('input[type=hidden][id*=Cid i], input[type=hidden][id*=CourseId i]');
        for (var i = 0; i < cands.length; i++) {
            var v = (cands[i].value || '').trim();
            if (/^\d+$/.test(v)) { _cid = v; return; }
        }
    }

    function storageKey() {
        var base = _cfg.studentNum || 'anonymous';
        return 'aichat_history_' + base;
    }

    function loadHistory() {
        try {
            var raw = window.localStorage.getItem(storageKey());
            var arr = JSON.parse(raw || '[]');
            return Array.isArray(arr) ? arr : [];
        } catch (e) {
            return [];
        }
    }

    function saveHistory(list) {
        try {
            if (list.length > _cfg.maxHistory) {
                list = list.slice(list.length - _cfg.maxHistory);
            }
            window.localStorage.setItem(storageKey(), JSON.stringify(list));
        } catch (e) {
            /* ignore quota errors */
        }
    }

    function clearHistory() {
        try {
            window.localStorage.removeItem(storageKey());
        } catch (e) {
        }
    }

    // ── DOM 构建 ──────────────────────────────────────────────

    function buildLauncherIfMissing() {
        if (document.querySelector('.aichat-launcher')) {
            return;
        }
        var btn = document.createElement('div');
        btn.className = 'aichat-launcher';
        btn.setAttribute('id', 'aichatLaunchBtn');
        btn.style.cssText = [
            'position:fixed', 'right:40px', 'bottom:24px', 'z-index:9999',
            'width:48px', 'height:48px', 'border-radius:50%', 'cursor:pointer',
            'background-size:contain', 'background-repeat:no-repeat', 'background-position:center',
            'filter:drop-shadow(0 2px 4px rgba(0,0,0,0.25))', 'transition:all .2s ease',
            'opacity:.85', 'background-image:url("'+ buildRobotImageUrl() +'")'
        ].join(';');
        btn.setAttribute('title', _cfg.skillName);
        document.body.appendChild(btn);
    }

    function buildRobotImageUrl() {
        // 优先使用本地机器人图标，避免外链失效
        return '/images/robotsleep.png';
    }

    function buildPanel() {
        if (_panel) {
            return;
        }
        var root = document.createElement('div');
        root.className = 'aichat-panel';
        root.style.cssText = [
            'position:fixed', 'right:20px', 'bottom:84px', 'z-index:10001',
            'width:min(360px, calc(100vw - 40px))', 'height:min(520px, calc(100vh - 140px))',
            'display:none', 'flex-direction:column', 'overflow:hidden',
            'background:#fff', 'border:1px solid #e2e8f0', 'border-radius:16px',
            'box-shadow:0 20px 50px rgba(15,23,42,.28)'
        ].join(';');

        // Header
        var head = document.createElement('div');
        head.style.cssText = 'flex-shrink:0;display:flex;align-items:center;justify-content:space-between;padding:12px 16px;background:linear-gradient(135deg,#2563eb,#4f46e5);color:#fff;';
        head.innerHTML = '<div style="display:flex;align-items:center;gap:8px;min-width:0;">' +
            '<span style="width:30px;height:30px;border-radius:50%;background:rgba(255,255,255,.22);display:flex;align-items:center;justify-content:center;flex-shrink:0;">' +
            '<svg width="17" height="17" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9.75 17L9 20l-1 1h8l-1-1-.75-3M3 13a9 9 0 0118 0v3a2 2 0 01-2 2H5a2 2 0 01-2-2v-3z"/></svg></span>' +
            '<span id="aichatTitle" style="font-weight:700;font-size:15px;white-space:nowrap;overflow:hidden;text-overflow:ellipsis;"></span>' +
            '</div>' +
            '<div style="display:flex;align-items:center;gap:4px;flex-shrink:0;">' +
            '<button type="button" id="aichatDebug" title="调试：查看本次发送给AI的请求内容" style="background:none;border:none;color:rgba(255,255,255,.9);cursor:pointer;padding:4px;"><svg width="16" height="16" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M10 20l4-16m4 4l4 4-4 4M6 16l-4-4 4-4"/></svg></button>' +
            '<button type="button" id="aichatClear" title="清空对话" style="background:none;border:none;color:rgba(255,255,255,.9);cursor:pointer;padding:4px;"><svg width="16" height="16" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16"/></svg></button>' +
            '<button type="button" id="aichatFullscreen" title="全屏" style="background:none;border:none;color:rgba(255,255,255,.9);cursor:pointer;padding:4px;">' +
            '<svg width="16" height="16" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 3H5a2 2 0 00-2 2v3m18 0V5a2 2 0 00-2-2h-3m0 18h3a2 2 0 002-2v-3M3 16v3a2 2 0 002 2h3"/></svg></button>' +
            '<button type="button" id="aichatClose" title="关闭" style="background:none;border:none;color:#fff;cursor:pointer;padding:4px;font-size:20px;line-height:1;">×</button>' +
            '</div>';
        root.appendChild(head);

        // Messages area
        _listEl = document.createElement('div');
        _listEl.style.cssText = 'flex:1;overflow-y:auto;padding:14px 14px 8px;background:#f8fafc;';
        root.appendChild(_listEl);

        // Debug area（默认隐藏）：显示最近一次发送给 DeepSeek 的请求内容
        _debugEl = document.createElement('div');
        _debugEl.style.cssText = 'flex-shrink:0;display:none;max-height:45%;overflow-y:auto;padding:10px 12px;background:#0f172a;color:#a5f3fc;font-size:11px;line-height:1.5;font-family:Consolas,Menlo,monospace;white-space:pre-wrap;word-break:break-word;border-top:1px solid #334155;';
        root.appendChild(_debugEl);

        // Footer input
        var foot = document.createElement('div');
        foot.style.cssText = 'flex-shrink:0;display:flex;gap:8px;align-items:flex-end;padding:10px 12px;border-top:1px solid #e2e8f0;background:#fff;';
        foot.innerHTML = '<textarea id="aichatInput" rows="1" placeholder="输入你的问题，回车发送…" style="flex:1;resize:none;border:1px solid #cbd5e1;border-radius:10px;padding:8px 10px;font-size:14px;outline:none;max-height:100px;line-height:1.4;color:#0f172a;"></textarea>' +
            '<button type="button" id="aichatSend" style="flex-shrink:0;background:#2563eb;color:#fff;border:none;border-radius:10px;padding:8px 14px;font-size:14px;font-weight:700;cursor:pointer;height:36px;">发送</button>';
        root.appendChild(foot);

        document.body.appendChild(root);
        _panel = root;
        _inputEl = root.querySelector('#aichatInput');

        root.querySelector('#aichatClose').addEventListener('click', function () { hidePanel(); });
        root.querySelector('#aichatDebug').addEventListener('click', function () { toggleDebug(); });
        root.querySelector('#aichatFullscreen').addEventListener('click', function () { toggleFullscreen(); });
        root.querySelector('#aichatClear').addEventListener('click', function () {
            if (window.confirm('确定要清空本次对话记忆吗？')) {
                clearHistory();
                _listEl.innerHTML = '';
            }
        });
        root.querySelector('#aichatSend').addEventListener('click', function () { sendCurrent(); });
        _inputEl.addEventListener('keydown', function (e) {
            if (e.key === 'Enter' && !e.shiftKey) {
                e.preventDefault();
                sendCurrent();
            }
        });
        _inputEl.addEventListener('input', function () {
            _inputEl.style.height = 'auto';
            _inputEl.style.height = Math.min(_inputEl.scrollHeight, 100) + 'px';
        });
    }

    // ── 渲染消息 ──────────────────────────────────────────────

    function bubbleEl(role, text) {
        var wrap = document.createElement('div');
        wrap.style.cssText = 'margin-bottom:10px;display:flex;' +
            (role === 'user' ? 'justify-content:flex-end;' : 'justify-content:flex-start;');
        var b = document.createElement('div');
        b.style.cssText = 'max-width:82%;padding:9px 12px;border-radius:14px;font-size:14px;line-height:1.6;white-space:pre-wrap;word-break:break-word;' +
            (role === 'user'
                ? 'background:linear-gradient(135deg,#2563eb,#4f46e5);color:#fff;border-bottom-right-radius:4px;'
                : 'background:#fff;color:#0f172a;border:1px solid #e2e8f0;border-bottom-left-radius:4px;');
        b.textContent = text;
        wrap.appendChild(b);
        return wrap;
    }

    function renderMessages(list) {
        _listEl.innerHTML = '';
        if (!list || list.length === 0) {
            var empty = document.createElement('div');
            empty.style.cssText = 'text-align:center;color:#94a3b8;font-size:13px;padding:24px 0;';
            var prefix = _cfg.studentName ? _cfg.studentName + '，' : '';
            empty.textContent = prefix + '你好，我是' + _cfg.skillName + '。有什么想了解的吗？';
            _listEl.appendChild(empty);
            return;
        }
        for (var i = 0; i < list.length; i++) {
            var m = list[i];
            var role = m.role === 'assistant' ? 'assistant' : 'user';
            _listEl.appendChild(bubbleEl(role, m.content));
        }
        _listEl.scrollTop = _listEl.scrollHeight;
    }

    // ── 交互 ─────────────────────────────────────────────────

    function showPanel() {
        buildPanel();
        _panel.style.display = 'flex';
        reloadHistory();
        setTimeout(function () { if (_inputEl) _inputEl.focus(); }, 60);
    }

    function hidePanel() {
        if (_panel) _panel.style.display = 'none';
    }

    // 全屏图标（展开）
    var FS_EXPAND = '<svg width="16" height="16" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 3H5a2 2 0 00-2 2v3m18 0V5a2 2 0 00-2-2h-3m0 18h3a2 2 0 002-2v-3M3 16v3a2 2 0 002 2h3"/></svg>';
    // 还原图标（收起）
    var FS_COLLAPSE = '<svg width="16" height="16" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 3v3a2 2 0 01-2 2H3m18 0h-3a2 2 0 01-2-2V3m0 18v-3a2 2 0 012-2h3M3 16h3a2 2 0 012 2v3"/></svg>';

    function toggleFullscreen() {
        if (!_panel) return;
        var fsBtn = _panel.querySelector('#aichatFullscreen');
        if (!_fullscreen) {
            // 进入全屏，记录当前尺寸以便还原
            _panelBase = {
                right: _panel.style.right,
                bottom: _panel.style.bottom,
                width: _panel.style.width,
                height: _panel.style.height,
                borderRadius: _panel.style.borderRadius,
                boxShadow: _panel.style.boxShadow
            };
            _panel.style.right = '0';
            _panel.style.bottom = '0';
            _panel.style.width = '100vw';
            _panel.style.height = '100vh';
            _panel.style.borderRadius = '0';
            _panel.style.boxShadow = 'none';
            _fullscreen = true;
            if (fsBtn) {
                fsBtn.innerHTML = FS_COLLAPSE;
                fsBtn.setAttribute('title', '还原');
            }
        } else {
            // 还原
            if (_panelBase) {
                _panel.style.right = _panelBase.right;
                _panel.style.bottom = _panelBase.bottom;
                _panel.style.width = _panelBase.width;
                _panel.style.height = _panelBase.height;
                _panel.style.borderRadius = _panelBase.borderRadius;
                _panel.style.boxShadow = _panelBase.boxShadow;
            }
            _fullscreen = false;
            if (fsBtn) {
                fsBtn.innerHTML = FS_EXPAND;
                fsBtn.setAttribute('title', '全屏');
            }
        }
    }

    // 调试面板：展开/收起最近一次发送给 DeepSeek 的请求内容
    function toggleDebug() {
        if (!_panel || !_debugEl) return;
        if (_debugEl.style.display === 'block') {
            _debugEl.style.display = 'none';
            return;
        }
        if (_lastDebug) {
            _debugEl.textContent = JSON.stringify(_lastDebug, null, 2);
        } else {
            _debugEl.textContent = '暂无调试数据。请先发送一条消息后，此处会显示本次实际发送给 AI 的请求内容（system 提示词、历史消息与模型参数）。';
        }
        _debugEl.style.display = 'block';
    }

    function toggle(e) {
        if (e && e.preventDefault) e.preventDefault();
        if (!_cfg.enabled) return;
        if (_panel && _panel.style.display === 'flex') {
            hidePanel();
        } else {
            showPanel();
        }
    }

    function reloadHistory() {
        var list = loadHistory();
        renderMessages(list);
    }

    function sendCurrent() {
        if (_sending || !_cfg.enabled) return;
        // 已被服务端断开：禁止继续发送
        if (_cfg.access === 'blocked') return;
        var text = _inputEl ? _inputEl.value.trim() : '';
        if (!text) return;

        var list = loadHistory();
        list.push({ role: 'user', content: text });
        _inputEl.value = '';
        _inputEl.style.height = 'auto';
        renderMessages(list);

        // 组装发送给后端的历史（不含 system，后端自行注入）
        var payload = list.slice(-20);
        var sendingBubble = document.createElement('div');
        sendingBubble.style.cssText = 'margin-bottom:10px;display:flex;justify-content:flex-start;';
        sendingBubble.innerHTML = '<div style="max-width:82%;padding:9px 12px;border-radius:14px;font-size:14px;line-height:1.6;background:#fff;color:#64748b;border:1px solid #e2e8f0;border-bottom-left-radius:4px;">正在思考…</div>';
        _listEl.appendChild(sendingBubble);

        _sending = true;
        var sendData = { action: 'send', messages: JSON.stringify(payload) };
        // 学生端不显示知识库选择，后端按 cid 自动解析当前学案绑定的知识库注入
        if (_cid) sendData.cid = _cid;
        $.ajax({
            url: API,
            type: 'POST',
            data: sendData,
            success: function (res) {
                if (res && res.debug) _lastDebug = res.debug;
                // 服务端判定为断开：锁定输入并提示，不再当普通回答
                if (res && (res.blocked || res.access === 'blocked')) {
                    _cfg.access = 'blocked';
                    if (res.msg) _cfg.blockMessage = res.msg;
                    list.push({ role: 'assistant', content: '（' + (res.msg || '对话已被暂停。') + '）' });
                    lockInput();
                    saveHistory(list);
                    renderMessages(list);
                    return;
                }
                // 服务端判定为提醒（本次仍回答）：弹出提示，不锁输入
                if (res && res.access === 'warned' && res.warnMessage) {
                    _cfg.access = 'warned';
                    showToast(res.warnMessage);
                }
                if (res && res.success) {
                    list.push({ role: 'assistant', content: res.data || '' });
                } else {
                    var err = (res && res.msg) ? res.msg : '请求失败，请稍后再试。';
                    list.push({ role: 'assistant', content: '（' + err + '）' });
                }
                saveHistory(list);
                renderMessages(list);
            },
            error: function () {
                list.push({ role: 'assistant', content: '（网络错误，请稍后再试。）' });
                saveHistory(list);
                renderMessages(list);
            },
            complete: function () {
                _sending = false;
            }
        });
    }

    // ── 管控状态：锁定输入 / 轻提示 ───────────────────────────────

    function lockInput() {
        if (_inputEl) {
            _inputEl.disabled = true;
            _inputEl.placeholder = '对话已被暂停';
        }
        var sendBtn = _panel ? _panel.querySelector('#aichatSend') : null;
        if (sendBtn) {
            sendBtn.disabled = true;
            sendBtn.style.cursor = 'not-allowed';
            sendBtn.style.opacity = '.6';
        }
    }

    // 面板内顶部轻提示条：不自动关闭，顶部带 × 按钮供手动关闭
    function showToast(text) {
        if (!_panel || !text) return;
        // 已存在提示条则先移除，避免重复堆叠
        var old = _panel.querySelector('.aichat-toast');
        if (old && old.parentNode) old.parentNode.removeChild(old);

        var tip = document.createElement('div');
        tip.className = 'aichat-toast';
        tip.style.cssText = 'flex-shrink:0;display:flex;align-items:flex-start;justify-content:space-between;gap:8px;padding:8px 8px 8px 12px;font-size:12px;line-height:1.5;color:#92400e;background:#fef3c7;border-bottom:1px solid #fde68a;';

        var msg = document.createElement('span');
        msg.style.cssText = 'word-break:break-word;';
        msg.textContent = text;

        var closeBtn = document.createElement('button');
        closeBtn.type = 'button';
        closeBtn.setAttribute('title', '关闭提醒');
        closeBtn.textContent = '×';
        closeBtn.style.cssText = 'flex-shrink:0;border:none;background:none;cursor:pointer;font-size:16px;line-height:1;color:#92400e;padding:2px 4px;';

        closeBtn.addEventListener('click', function () {
            if (tip.parentNode) tip.parentNode.removeChild(tip);
        });

        tip.appendChild(msg);
        tip.appendChild(closeBtn);
        _panel.insertBefore(tip, _listEl);
    }

    // ── 初始化 ───────────────────────────────────────────────

    function init() {
        $.ajax({
            url: API,
            type: 'POST',
            data: { action: 'status' },
            dataType: 'json',
            success: function (res) {
                if (!res || !res.success || !res.enabled) {
                    hideAllLaunchers();
                    return;
                }
                _cfg.enabled = true;
                _cfg.skillName = res.skillName || 'AI 助手';
                _cfg.providerReady = !!res.providerReady;
                _cfg.studentName = res.studentName || '';
                _cfg.studentNum = res.studentNum || '';
                _cfg.access = res.access || 'normal';
                if (res.accessReason) _cfg.blockMessage = res.accessReason;

                buildLauncherIfMissing();
                buildPanel();
                var titleEl = document.getElementById('aichatTitle');
                if (titleEl) titleEl.textContent = _cfg.skillName;
                // 识别当前学案 cid，用于后端自动解析绑定的知识库
                detectCid();
                // chat 技能已启用即显示悬浮按钮
                setLaunchersVisible(true);
                bindExistingLaunchers();
                // 已被服务端断开：打开面板时直接锁定输入并提示
                if (_cfg.access === 'blocked') {
                    lockInput();
                }
                if (_cfg.access === 'warned' && res.warnMessage) {
                    _cfg.warnMessage = res.warnMessage;
                }
            },
            error: function () {
                hideAllLaunchers();
            }
        });
    }

    function setLaunchersVisible(visible) {
        var list = document.querySelectorAll('.aichat-launcher');
        for (var i = 0; i < list.length; i++) {
            list[i].style.display = visible ? 'block' : 'none';
        }
    }

    function hideAllLaunchers() {
        var list = document.querySelectorAll('.aichat-launcher');
        for (var i = 0; i < list.length; i++) {
            list[i].style.display = 'none';
        }
    }

    function bindExistingLaunchers() {
        var list = document.querySelectorAll('.aichat-launcher');
        for (var i = 0; i < list.length; i++) {
            var el = list[i];
            if (!el.getAttribute('data-aichat-bound')) {
                el.setAttribute('data-aichat-bound', '1');
                el.addEventListener('click', function (e) { toggle(e); });
            }
        }
    }

    // 暴露给外部使用（母版页 onclick 可调用）
    window.AIChat = {
        init: init,
        toggle: toggle,
        open: showPanel,
        close: hidePanel,
        isReady: function () { return !!_cfg.enabled; }
    };

    // jQuery ready（主 jquery 已加载）
    if (window.jQuery) {
        $(function () { init(); });
    } else {
        document.addEventListener('DOMContentLoaded', init);
    }
})(window, window.jQuery);

/**
 * 说明：
 * - 若页面上已有标记 .aichat-launcher 的元素（如母版页的现有悬浮图标），init 会复用并显示它；
 *   chat 场景技能已启用即显示，provider 未配置时打开面板会提示，避免直接无响应。
 * - 没有 .aichat-launcher 时，自动在右下角创建按钮。
 * - 历史对话存 localStorage：aichat_history_{学号}，最多保留 maxHistory 条，实现带记忆的多轮对话。
 * - 学生端不显示知识库导航；发送时带上 cid，后端自动解析当前学案绑定的教材知识库注入回答。
 */