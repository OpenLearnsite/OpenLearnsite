/*
 * 学习通知自动弹窗（学生端通用，Stud.master / Scm.master 均可引入）
 * 有新通知时自动弹出，必须点击「知道了」才能关闭并标记已读。
 */
(function () {
    'use strict';

    if (window.__lessonNoticeLoaded) { return; }
    window.__lessonNoticeLoaded = true;

    var NOTICE_API = '../api/NoticePoll.ashx';
    var noticeQueue = [];
    var noticeCurrent = null;
    var noticePopOpen = false;

    function esc(s) {
        return String(s == null ? '' : s).replace(/[&<>"']/g, function (c) {
            return { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c];
        });
    }

    function setDot(show) {
        var dots = document.querySelectorAll('.notice-dot');
        for (var i = 0; i < dots.length; i++) {
            dots[i].style.display = show ? 'block' : 'none';
        }
    }

    function isQueued(nid) {
        if (noticeCurrent && noticeCurrent.nid === nid) { return true; }
        for (var i = 0; i < noticeQueue.length; i++) {
            if (noticeQueue[i].nid === nid) { return true; }
        }
        return false;
    }

    function ensureDom() {
        if (document.getElementById('noticePopMask')) { return; }

        var css = [
            '.notice-pop-mask{position:fixed;inset:0;z-index:5000;display:none;align-items:center;justify-content:center;padding:18px;background:rgba(15,23,42,.55);backdrop-filter:blur(3px);}',
            '.notice-pop-card{width:100%;max-width:520px;max-height:86vh;overflow:hidden;background:#fff;border-radius:20px;box-shadow:0 30px 70px -20px rgba(15,23,42,.55);display:flex;flex-direction:column;animation:noticePop .2s ease-out;}',
            '@keyframes noticePop{from{opacity:0;transform:translateY(12px) scale(.97);}to{opacity:1;transform:none;}}',
            '.notice-pop-head{display:flex;align-items:center;gap:12px;padding:20px 22px;background:linear-gradient(120deg,#2563eb 0%,#4f46e5 60%,#7c3aed 100%);color:#fff;}',
            '.notice-pop-avatar{width:44px;height:44px;border-radius:14px;flex-shrink:0;display:flex;align-items:center;justify-content:center;font-size:18px;font-weight:800;background:rgba(255,255,255,.2);border:1px solid rgba(255,255,255,.3);}',
            '.notice-pop-title{font-size:17px;font-weight:800;}',
            '.notice-pop-sub{font-size:12px;color:rgba(255,255,255,.85);margin-top:2px;}',
            '.notice-pop-body{padding:18px 22px 6px;overflow-y:auto;}',
            '.notice-pop-meta{display:flex;gap:8px;flex-wrap:wrap;margin-bottom:12px;}',
            '.notice-pop-meta span{font-size:12px;font-weight:600;color:#475569;background:#f1f5f9;border:1px solid #e2e8f0;padding:4px 10px;border-radius:999px;}',
            '.notice-pop-content{font-size:15px;line-height:1.85;color:#1e293b;white-space:pre-wrap;word-break:break-word;background:#f8fafc;border:1px solid #e8eef7;border-radius:14px;padding:16px;}',
            '.notice-pop-foot{padding:16px 22px 20px;}',
            '.notice-pop-ok{width:100%;padding:12px 18px;border:0;border-radius:12px;cursor:pointer;font-size:15px;font-weight:800;color:#fff;background:linear-gradient(135deg,#3b82f6,#6366f1);box-shadow:0 10px 22px -10px rgba(59,130,246,.8);transition:filter .18s ease;}',
            '.notice-pop-ok:hover{filter:brightness(1.06);}',
            '.notice-pop-head.lv1{background:linear-gradient(120deg,#16a34a,#22c55e);}',
            '.notice-pop-head.lv2{background:linear-gradient(120deg,#d97706,#f59e0b);}',
            '.notice-pop-head.lv3{background:linear-gradient(120deg,#dc2626,#ef4444);}',
            '.notice-pop-ok.lv1{background:linear-gradient(135deg,#22c55e,#16a34a);box-shadow:0 10px 22px -10px rgba(34,197,94,.8);}',
            '.notice-pop-ok.lv2{background:linear-gradient(135deg,#f59e0b,#d97706);box-shadow:0 10px 22px -10px rgba(245,158,11,.8);}',
            '.notice-pop-ok.lv3{background:linear-gradient(135deg,#ef4444,#dc2626);box-shadow:0 10px 22px -10px rgba(239,68,68,.8);}'
        ].join('\n');

        var style = document.createElement('style');
        style.type = 'text/css';
        if (style.styleSheet) { style.styleSheet.cssText = css; } else { style.appendChild(document.createTextNode(css)); }
        document.getElementsByTagName('head')[0].appendChild(style);

        var wrap = document.createElement('div');
        wrap.innerHTML = '<div id="noticePopMask" class="notice-pop-mask">'
            + '<div class="notice-pop-card" id="noticePopCard" role="dialog" aria-modal="true">'
            + '<div class="notice-pop-head" id="noticePopHead">'
            + '<div class="notice-pop-avatar" id="noticePopAvatar">师</div>'
            + '<div><div class="notice-pop-title" id="noticePopTitle">学习通知</div>'
            + '<div class="notice-pop-sub">老师发布了一条学习通知</div></div>'
            + '</div>'
            + '<div class="notice-pop-body">'
            + '<div class="notice-pop-meta"><span id="noticePopDate"></span><span id="noticePopTime"></span></div>'
            + '<div class="notice-pop-content" id="noticePopContent"></div>'
            + '</div>'
            + '<div class="notice-pop-foot"><button type="button" class="notice-pop-ok" id="noticePopOk">知道了</button></div>'
            + '</div></div>';
        document.body.appendChild(wrap.firstElementChild || wrap.firstChild);
        document.getElementById('noticePopOk').onclick = ack;
    }

    // 悬浮通知：固定在页面顶部或底部中间，教师点「停止悬浮」前一直显示
    function ensureFloatDom() {
        if (document.getElementById('noticeFloatBar')) { return; }

        var css = [
            '.notice-float{position:fixed;left:50%;transform:translateX(-50%);z-index:4000;display:none;width:fit-content;',
            'max-width:min(720px,92vw);padding:10px 16px;border-radius:14px;text-align:center;pointer-events:none;',
            'background:linear-gradient(120deg,#2563eb,#4f46e5 60%,#7c3aed);color:#fff;font-family:inherit;',
            'border:1px solid rgba(255,255,255,.25);box-shadow:0 18px 40px -16px rgba(30,41,59,.55);}',
            '.notice-float.show{display:block;}',
            '.notice-float.lv1{background:linear-gradient(120deg,#16a34a,#22c55e);}',
            '.notice-float.lv2{background:linear-gradient(120deg,#d97706,#f59e0b);}',
            '.notice-float.lv3{background:linear-gradient(120deg,#dc2626,#ef4444);}',
            '.notice-float.top{top:84px;}',
            '.notice-float.bottom{bottom:18px;}',
            '.notice-float-title{font-size:13px;font-weight:800;letter-spacing:.2px;margin-bottom:2px;}',
            '.notice-float-body{font-size:13px;line-height:1.65;white-space:pre-wrap;word-break:break-word;max-height:38vh;overflow:hidden;}',
            '@media (max-width:640px){.notice-float{padding:8px 12px;}.notice-float.top{top:70px;}',
            '.notice-float.bottom{bottom:12px;}.notice-float-body{font-size:12px;}}'
        ].join('');

        var style = document.createElement('style');
        style.type = 'text/css';
        if (style.styleSheet) { style.styleSheet.cssText = css; } else { style.appendChild(document.createTextNode(css)); }
        document.getElementsByTagName('head')[0].appendChild(style);

        var bar = document.createElement('div');
        bar.id = 'noticeFloatBar';
        bar.className = 'notice-float';
        bar.innerHTML = '<div class="notice-float-title" id="noticeFloatTitle" style="display:none;"></div>'
            + '<div class="notice-float-body" id="noticeFloatBody"></div>';
        document.body.appendChild(bar);
    }

    function renderFloat(f) {
        var bar = document.getElementById('noticeFloatBar');
        if (!bar) { return; }
        if (!f || !f.content) {
            bar.className = 'notice-float';
            return;
        }
        var titleEl = document.getElementById('noticeFloatTitle');
        var hasTitle = !!(f.title && String(f.title).replace(/\s/g, ''));
        titleEl.style.display = hasTitle ? '' : 'none';
        titleEl.innerHTML = hasTitle ? esc(f.title) : '';
        document.getElementById('noticeFloatBody').innerHTML = esc(f.content);
        bar.className = 'notice-float show ' + (f.pos === 'top' ? 'top' : 'bottom')
            + ((f.level >= 1 && f.level <= 3) ? ' lv' + f.level : '');
    }

    function poll() {
        try {
            var xhr = new XMLHttpRequest();
            xhr.open('GET', NOTICE_API + '?action=pending&t=' + new Date().getTime(), true);
            xhr.onreadystatechange = function () {
                if (xhr.readyState !== 4 || xhr.status !== 200) { return; }
                var data = null;
                try { data = JSON.parse(xhr.responseText); } catch (e) { return; }
                if (!data || data.code !== 1) { setDot(false); renderFloat(null); return; }
                setDot(data.count > 0);
                renderFloat(data.float);
                // 通知页自行处理弹窗，避免同时出现两个窗口
                if (window.STUDENT_NOTICE_PAGE) { return; }
                var list = data.list || [];
                for (var i = 0; i < list.length; i++) {
                    if (!isQueued(list[i].nid)) { noticeQueue.push(list[i]); }
                }
                showNext();
            };
            xhr.send();
        } catch (e) { }
    }

    function showNext() {
        if (noticePopOpen || noticeQueue.length === 0) { return; }
        var n = noticeQueue.shift();
        noticeCurrent = n;
        noticePopOpen = true;
        var name = n.hname || '老师';
        document.getElementById('noticePopAvatar').innerHTML = esc(name.charAt(0));
        document.getElementById('noticePopTitle').innerHTML = esc(name) + ' 发布的通知';
        document.getElementById('noticePopDate').innerHTML = esc(n.date);
        document.getElementById('noticePopTime').innerHTML = esc(n.time);
        document.getElementById('noticePopContent').innerHTML = esc(n.content);
        // 弹窗配色跟随通知级别：1=绿色任务、2=黄色提醒、3=红色警告
        var lv = (n.level >= 1 && n.level <= 3) ? n.level : 0;
        document.getElementById('noticePopHead').className = 'notice-pop-head' + (lv ? ' lv' + lv : '');
        document.getElementById('noticePopOk').className = 'notice-pop-ok' + (lv ? ' lv' + lv : '');
        document.getElementById('noticePopMask').style.display = 'flex';
        document.body.style.overflow = 'hidden';
    }

    function ack() {
        var n = noticeCurrent;
        noticeCurrent = null;
        noticePopOpen = false;
        var mask = document.getElementById('noticePopMask');
        if (mask) { mask.style.display = 'none'; }
        document.body.style.overflow = '';
        if (!n) { showNext(); return; }
        try {
            var xhr = new XMLHttpRequest();
            xhr.open('POST', NOTICE_API + '?action=ack&nid=' + n.nid + '&t=' + new Date().getTime(), true);
            xhr.onreadystatechange = function () {
                if (xhr.readyState !== 4) { return; }
                var data = null;
                try { data = JSON.parse(xhr.responseText); } catch (e) { data = null; }
                if (data && data.code === 1) { setDot(data.count > 0); }
                else { setDot(true); }
                showNext();
            };
            xhr.send();
        } catch (e) { showNext(); }
    }

    function init() {
        ensureDom();
        ensureFloatDom();
        poll();
        setInterval(poll, 30000);
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', init);
    } else {
        init();
    }
})();
