/*
 * 活动计时（学生端全局悬浮倒计时）
 * 服务器只下发绝对结束时间，客户端用「服务器时间偏移」本地计算剩余时间，
 * 因此不同页面、不同时间打开都能显示一致的数字，切换页面也不会重置。
 */
(function () {
    'use strict';

    if (window.__lessonTimerLoaded) { return; }
    window.__lessonTimerLoaded = true;

    var TIMER_API = '../api/TimerPoll.ashx';
    var CACHE_KEY = 'lessonTimerStateV1';
    var POS_KEY = 'lessonTimerPosV1';
    var timerState = null;
    var lastRenderKey = '';
    // 计时窗口停靠位置：tl=左上，tr=右上，bl=左下（默认），br=右下
    var pos = 'bl';

    function loadPos() {
        try {
            var p = localStorage.getItem(POS_KEY);
            if (/^(tl|tr|bl|br)$/.test(p || '')) { return p; }
        } catch (e) { }
        return 'bl';
    }

    function applyPos(p) {
        if (!/^(tl|tr|bl|br)$/.test(p || '')) { p = 'bl'; }
        pos = p;
        try { localStorage.setItem(POS_KEY, p); } catch (e) { }
        var widget = document.getElementById('lessonTimerWidget');
        if (!widget) { return; }
        widget.className = widget.className.replace(/\s*lt-pos-\w+/g, '') + ' lt-pos-' + p;
        var btns = widget.getElementsByTagName('button');
        for (var i = 0; i < btns.length; i++) {
            btns[i].className = btns[i].getAttribute('data-pos') === p ? 'lt-dock-btn active' : 'lt-dock-btn';
        }
    }

    function widgetClass(paused, ended) {
        var c = 'lt-widget show';
        if (paused) { c += ' paused'; }
        if (ended) { c += ' ended'; }
        return c + ' lt-pos-' + pos;
    }

    function ensureDom() {
        if (document.getElementById('lessonTimerWidget')) { return; }

        var css = [
            '.lt-widget{position:fixed;left:16px;bottom:16px;z-index:2000;width:192px;padding:12px 14px;border-radius:16px;',
            'background:linear-gradient(135deg,#1e293b,#334155);color:#fff;box-shadow:0 14px 30px -12px rgba(15,23,42,.6);',
            'display:none;pointer-events:none;font-family:inherit;}',
            '.lt-widget.show{display:block;}',
            '.lt-top{display:flex;align-items:center;gap:8px;}',
            '.lt-icon{width:26px;height:26px;border-radius:9px;flex-shrink:0;display:flex;align-items:center;justify-content:center;background:rgba(96,165,250,.2);color:#93c5fd;}',
            '.lt-icon svg{width:16px;height:16px;}',
            '.lt-title{font-size:12px;font-weight:600;color:#cbd5e1;flex:1;min-width:0;white-space:nowrap;overflow:hidden;text-overflow:ellipsis;}',
            '.lt-status{font-size:11px;font-weight:700;padding:1px 7px;border-radius:999px;background:rgba(96,165,250,.2);color:#93c5fd;white-space:nowrap;}',
            '.lt-time{font-size:30px;font-weight:800;letter-spacing:1px;margin:6px 0 8px;font-variant-numeric:tabular-nums;line-height:1.1;}',
            '.lt-bar{height:4px;border-radius:999px;background:rgba(255,255,255,.15);overflow:hidden;}',
            '.lt-bar-fill{height:100%;width:100%;background:linear-gradient(90deg,#60a5fa,#818cf8);transition:width .4s linear;}',
            '.lt-widget.paused .lt-status{background:rgba(148,163,184,.25);color:#cbd5e1;}',
            '.lt-widget.paused .lt-bar-fill{background:#94a3b8;}',
            '.lt-widget.ended{background:linear-gradient(135deg,#7f1d1d,#991b1b);}',
            '.lt-widget.ended .lt-status{background:rgba(254,202,202,.2);color:#fecaca;}',
            '.lt-widget.ended .lt-bar-fill{background:#f87171;}',
            '.lt-widget.ended .lt-time{animation:ltPulse 1s ease-in-out infinite;}',
            '@keyframes ltPulse{0%,100%{opacity:1;}50%{opacity:.55;}}',
            '.lt-widget.lt-pos-bl{left:16px;bottom:16px;top:auto;right:auto;}',
            '.lt-widget.lt-pos-tl{left:16px;top:16px;bottom:auto;right:auto;}',
            '.lt-widget.lt-pos-tr{right:16px;top:16px;left:auto;bottom:auto;}',
            '.lt-widget.lt-pos-br{right:16px;bottom:16px;left:auto;top:auto;}',
            '.lt-dock{display:flex;gap:4px;margin-top:8px;pointer-events:auto;}',
            '.lt-dock-btn{flex:1;padding:3px 0;border-radius:6px;border:1px solid rgba(255,255,255,.18);',
            'background:rgba(255,255,255,.08);color:#cbd5e1;font-size:11px;line-height:1.2;font-family:inherit;',
            'cursor:pointer;transition:all .15s ease;}',
            '.lt-dock-btn:hover{background:rgba(255,255,255,.2);color:#fff;}',
            '.lt-dock-btn.active{background:rgba(96,165,250,.35);border-color:rgba(147,197,253,.6);color:#fff;}',
            '@media (max-width:640px){.lt-widget{width:168px;padding:10px 12px;}.lt-time{font-size:26px;}',
            '.lt-widget.lt-pos-bl{left:10px;bottom:10px;}.lt-widget.lt-pos-tl{left:10px;top:10px;}',
            '.lt-widget.lt-pos-tr{right:10px;top:10px;}.lt-widget.lt-pos-br{right:10px;bottom:10px;}}'
        ].join('');

        var style = document.createElement('style');
        style.type = 'text/css';
        if (style.styleSheet) { style.styleSheet.cssText = css; } else { style.appendChild(document.createTextNode(css)); }
        document.getElementsByTagName('head')[0].appendChild(style);

        var wrap = document.createElement('div');
        wrap.innerHTML = '<div id="lessonTimerWidget" class="lt-widget lt-pos-' + pos + '">'
            + '<div class="lt-top">'
            + '<div class="lt-icon"><svg fill="none" stroke="currentColor" viewBox="0 0 24 24">'
            + '<path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z"/></svg></div>'
            + '<div class="lt-title" id="ltTitle">活动计时</div>'
            + '<div class="lt-status" id="ltStatus">进行中</div>'
            + '</div>'
            + '<div class="lt-time" id="ltTime">00:00</div>'
            + '<div class="lt-bar"><div class="lt-bar-fill" id="ltBarFill"></div></div>'
            + '<div class="lt-dock" id="ltDock">'
            + '<button type="button" class="lt-dock-btn" data-pos="tl" title="移到左上角">左上</button>'
            + '<button type="button" class="lt-dock-btn" data-pos="bl" title="移到左下角">左下</button>'
            + '<button type="button" class="lt-dock-btn" data-pos="br" title="移到右下角">右下</button>'
            + '<button type="button" class="lt-dock-btn" data-pos="tr" title="移到右上角">右上</button>'
            + '</div>'
            + '</div>';
        document.body.appendChild(wrap.firstElementChild || wrap.firstChild);
    }

    function computeRemainMs() {
        if (!timerState || !timerState.active) { return 0; }
        if (timerState.status === 2) {
            return Math.max(0, timerState.remainMs || 0);
        }
        if (timerState.status === 1) {
            var now = Date.now() + (timerState.offset || 0);
            return Math.max(0, (timerState.endTimeMs || 0) - now);
        }
        return 0;
    }

    function formatTime(seconds) {
        if (seconds < 0) { seconds = 0; }
        var h = Math.floor(seconds / 3600);
        var m = Math.floor((seconds % 3600) / 60);
        var s = seconds % 60;
        if (h > 0) {
            return h + ':' + (m < 10 ? '0' : '') + m + ':' + (s < 10 ? '0' : '') + s;
        }
        return (m < 10 ? '0' : '') + m + ':' + (s < 10 ? '0' : '') + s;
    }

    function render() {
        var widget = document.getElementById('lessonTimerWidget');
        if (!widget) { return; }

        if (!timerState || !timerState.active || timerState.status === 0) {
            widget.className = 'lt-widget lt-pos-' + pos;
            lastRenderKey = '';
            return;
        }

        var remain = computeRemainMs();
        var totalSec = Math.ceil(remain / 1000);
        var ended = totalSec <= 0;
        var paused = timerState.status === 2 && !ended;
        var timeText = formatTime(totalSec);
        var statusText = ended ? '时间到' : (paused ? '已暂停' : '进行中');
        var durationMs = (timerState.duration || 0) * 1000;
        var barPct = durationMs > 0 ? Math.max(0, Math.min(100, remain / durationMs * 100)) : 0;

        var renderKey = timeText + '|' + statusText + '|' + Math.round(barPct);
        if (renderKey === lastRenderKey) {
            widget.className = widgetClass(paused, ended);
            return;
        }
        lastRenderKey = renderKey;

        widget.className = widgetClass(paused, ended);
        document.getElementById('ltTitle').innerHTML = escapeHtml(timerState.title || '活动计时');
        document.getElementById('ltStatus').innerHTML = statusText;
        document.getElementById('ltTime').innerHTML = timeText;
        document.getElementById('ltBarFill').style.width = barPct.toFixed(2) + '%';
    }

    function escapeHtml(s) {
        return String(s == null ? '' : s).replace(/[&<>"']/g, function (c) {
            return { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c];
        });
    }

    function saveCache() {
        try {
            if (!timerState || !timerState.active) {
                sessionStorage.removeItem(CACHE_KEY);
                return;
            }
            sessionStorage.setItem(CACHE_KEY, JSON.stringify({
                active: timerState.active,
                tid: timerState.tid,
                status: timerState.status,
                title: timerState.title,
                duration: timerState.duration,
                endTimeMs: timerState.endTimeMs,
                remainMs: timerState.remainMs,
                offset: timerState.offset || 0
            }));
        } catch (e) { }
    }

    function readCache() {
        try {
            var raw = sessionStorage.getItem(CACHE_KEY);
            if (!raw) { return; }
            var data = JSON.parse(raw);
            if (data && data.active) {
                timerState = data;
                render();
            }
        } catch (e) { }
    }

    function poll() {
        var t0 = Date.now();
        try {
            var xhr = new XMLHttpRequest();
            xhr.open('GET', TIMER_API + '?action=state&t=' + t0, true);
            xhr.onreadystatechange = function () {
                if (xhr.readyState !== 4 || xhr.status !== 200) { return; }
                var data = null;
                try { data = JSON.parse(xhr.responseText); } catch (e) { return; }
                if (!data || data.code !== 1) { return; }

                var t1 = Date.now();
                if (data.active) {
                    data.offset = data.serverNowMs - Math.round((t0 + t1) / 2);
                }
                timerState = data;
                saveCache();
                render();
            };
            xhr.send();
        } catch (e) { }
    }

    function init() {
        pos = loadPos();
        ensureDom();
        applyPos(pos);

        // 「左上 / 左下 / 右下 / 右上」按钮：把计时窗口停靠到对应角落（默认左下）
        var dock = document.getElementById('ltDock');
        if (dock) {
            dock.onclick = function (e) {
                var target = e.target || e.srcElement;
                var p = target && target.getAttribute ? target.getAttribute('data-pos') : '';
                if (p) { applyPos(p); }
            };
        }

        readCache();
        poll();
        setInterval(function () { render(); }, 500);
        setInterval(poll, 30000);

        document.addEventListener('visibilitychange', function () {
            if (!document.hidden) { poll(); }
        });
        window.addEventListener('pageshow', function () { poll(); });
        window.addEventListener('focus', function () { poll(); });
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', init);
    } else {
        init();
    }
})();
