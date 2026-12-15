<%@ Page Title="" Language="C#" MasterPageFile="~/student/Stud.master" StylesheetTheme="Student" AutoEventWireup="true" CodeFile="mynotice.aspx.cs" Inherits="Student_mynotice" ResponseEncoding="utf-8" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Cphs" Runat="Server">
    <style>
        .mn-wrap { max-width: 960px; margin: 0 auto; }
        .mn-hero {
            display: flex; align-items: center; gap: 16px;
            padding: 22px 24px; border-radius: 20px; color: #fff;
            background: linear-gradient(120deg, #2563eb 0%, #4f46e5 55%, #7c3aed 100%);
            box-shadow: 0 12px 30px -12px rgba(37, 99, 235, 0.55);
        }
        .mn-hero-icon {
            width: 54px; height: 54px; border-radius: 16px; flex-shrink: 0;
            display: flex; align-items: center; justify-content: center;
            background: rgba(255, 255, 255, 0.18);
            border: 1px solid rgba(255, 255, 255, 0.28);
        }
        .mn-hero h2 { font-size: 22px; font-weight: 800; letter-spacing: 0.02em; margin: 0; }
        .mn-hero p { margin: 4px 0 0; font-size: 13px; color: rgba(255, 255, 255, 0.92); }
        .mn-list { margin-top: 20px; display: flex; flex-direction: column; gap: 12px; }
        .mn-card {
            position: relative; padding: 16px 18px; border-radius: 16px;
            background: #ffffff; border: 1px solid #e2e8f0;
            box-shadow: 0 1px 2px rgba(15, 23, 42, 0.04);
            cursor: pointer; transition: transform 0.18s ease, box-shadow 0.18s ease, border-color 0.18s ease;
        }
        .mn-card:hover {
            transform: translateY(-2px);
            border-color: #bfdbfe;
            box-shadow: 0 12px 24px -14px rgba(37, 99, 235, 0.45);
        }
        .mn-card.is-new {
            background: linear-gradient(180deg, #eff6ff 0%, #ffffff 70%);
            border-color: #bfdbfe;
        }
        .mn-card.is-new::before {
            content: ""; position: absolute; left: 0; top: 14px; bottom: 14px; width: 4px;
            border-radius: 0 4px 4px 0; background: linear-gradient(180deg, #3b82f6, #6366f1);
        }
        .mn-top { display: flex; align-items: center; gap: 10px; flex-wrap: wrap; }
        .mn-avatar {
            width: 34px; height: 34px; border-radius: 50%; flex-shrink: 0;
            display: flex; align-items: center; justify-content: center;
            font-size: 14px; font-weight: 800; color: #fff;
            background: linear-gradient(135deg, #60a5fa, #6366f1);
        }
        .mn-teacher { font-size: 14px; font-weight: 700; color: #1e293b; }
        .mn-new {
            font-size: 11px; font-weight: 700; color: #fff; background: #ef4444;
            padding: 1px 7px; border-radius: 999px; line-height: 18px;
        }
        .mn-time { margin-left: auto; font-size: 12px; color: #94a3b8; white-space: nowrap; }
        .mn-title { margin-top: 8px; font-size: 14px; font-weight: 800; color: #4338ca; }
        .mn-float-tag {
            margin-left: 6px; font-size: 11px; font-weight: 700; color: #fff;
            background: linear-gradient(135deg, #6366f1, #8b5cf6);
            padding: 1px 7px; border-radius: 999px; line-height: 18px;
        }
        .mn-body {
            margin-top: 10px; font-size: 14px; line-height: 1.75; color: #334155;
            white-space: pre-wrap; word-break: break-word;
            display: -webkit-box; -webkit-line-clamp: 4; -webkit-box-orient: vertical; overflow: hidden;
        }
        .mn-foot {
            margin-top: 10px; font-size: 12px; font-weight: 600; color: #3b82f6;
            display: inline-flex; align-items: center; gap: 4px;
        }
        .mn-empty {
            margin-top: 20px; padding: 54px 20px; text-align: center;
            background: #fff; border: 1px dashed #cbd5e1; border-radius: 18px; color: #94a3b8;
        }
        .mn-empty svg { width: 46px; height: 46px; margin: 0 auto 12px; color: #cbd5e1; display: block; }
        .mn-loading { margin-top: 20px; padding: 40px; text-align: center; color: #94a3b8; font-size: 14px; }

        /* 详情弹窗 */
        .mn-mask {
            position: fixed; inset: 0; z-index: 3000; display: none;
            align-items: center; justify-content: center; padding: 18px;
            background: rgba(15, 23, 42, 0.5); backdrop-filter: blur(3px);
        }
        .mn-mask.show { display: flex; }
        .mn-dialog {
            width: 100%; max-width: 560px; max-height: 86vh; overflow: hidden;
            background: #fff; border-radius: 20px; box-shadow: 0 30px 60px -20px rgba(15, 23, 42, 0.5);
            display: flex; flex-direction: column; animation: mnPop 0.18s ease-out;
        }
        @keyframes mnPop { from { opacity: 0; transform: translateY(10px) scale(0.98); } to { opacity: 1; transform: none; } }
        .mn-dialog-head {
            display: flex; align-items: center; gap: 12px; padding: 18px 20px;
            background: linear-gradient(120deg, #2563eb 0%, #4f46e5 100%); color: #fff;
        }
        .mn-dialog-head .mn-avatar { background: rgba(255, 255, 255, 0.22); border: 1px solid rgba(255, 255, 255, 0.3); }
        .mn-dialog-head.lv1 { background: linear-gradient(120deg, #22c55e, #16a34a); }
        .mn-dialog-head.lv2 { background: linear-gradient(120deg, #f59e0b, #d97706); }
        .mn-dialog-head.lv3 { background: linear-gradient(120deg, #ef4444, #dc2626); }
        .mn-okbtn.lv1 { background: linear-gradient(135deg, #22c55e, #16a34a); }
        .mn-okbtn.lv2 { background: linear-gradient(135deg, #f59e0b, #d97706); }
        .mn-okbtn.lv3 { background: linear-gradient(135deg, #ef4444, #dc2626); }
        .mn-dialog-title { font-size: 15px; font-weight: 700; }
        .mn-dialog-sub { font-size: 12px; color: rgba(255, 255, 255, 0.85); margin-top: 2px; }
        .mn-dialog-body { padding: 18px 20px; overflow-y: auto; }
        .mn-chips { display: flex; gap: 8px; flex-wrap: wrap; margin-bottom: 14px; }
        .mn-chip {
            font-size: 12px; font-weight: 600; color: #475569; background: #f1f5f9;
            border: 1px solid #e2e8f0; padding: 4px 10px; border-radius: 999px;
        }
        .mn-content {
            font-size: 15px; line-height: 1.85; color: #1e293b; white-space: pre-wrap; word-break: break-word;
            background: #f8fafc; border: 1px solid #e8eef7; border-radius: 14px; padding: 16px 16px;
        }
        .mn-dialog-foot { padding: 0 20px 20px; display: flex; justify-content: flex-end; }
        .mn-okbtn {
            padding: 9px 24px; border-radius: 10px; border: 0; cursor: pointer;
            font-size: 14px; font-weight: 700; color: #fff;
            background: linear-gradient(135deg, #3b82f6, #6366f1);
            box-shadow: 0 8px 18px -8px rgba(59, 130, 246, 0.7);
        }
        .mn-okbtn:hover { filter: brightness(1.05); }
    </style>

    <div class="mn-wrap">
        <div class="mn-hero">
            <div class="mn-hero-icon">
                <svg width="28" height="28" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2"
                        d="M15 17h5l-1.405-1.405A2.032 2.032 0 0118 14.158V11a6.002 6.002 0 00-4-5.659V5a2 2 0 10-4 0v.341C7.67 6.165 6 8.388 6 11v3.159c0 .538-.214 1.055-.595 1.436L4 17h5m6 0v1a3 3 0 11-6 0v-1m6 0H9" />
                </svg>
            </div>
            <div>
                <h2>学习通知</h2>
                <p>老师发布的学习提醒</p>
            </div>
        </div>

        <div id="mnLoading" class="mn-loading">正在加载通知…</div>
        <div id="mnList" class="mn-list" style="display:none;"></div>
        <div id="mnEmpty" class="mn-empty" style="display:none;">
            <svg fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="1.6"
                    d="M15 17h5l-1.405-1.405A2.032 2.032 0 0118 14.158V11a6.002 6.002 0 00-4-5.659V5a2 2 0 10-4 0v.341C7.67 6.165 6 8.388 6 11v3.159c0 .538-.214 1.055-.595 1.436L4 17h5m6 0v1a3 3 0 11-6 0v-1m6 0H9" />
            </svg>
            <div style="font-size:15px;font-weight:600;color:#64748b;">暂时没有学习通知</div>
            <div style="font-size:13px;margin-top:6px;">老师发布通知后会显示在这里</div>
        </div>
    </div>

    <div id="mnMask" class="mn-mask">
        <div class="mn-dialog" role="dialog" aria-modal="true">
            <div class="mn-dialog-head" id="mnDialogHead">
                <div class="mn-avatar" id="mnModalAvatar">师</div>
                <div>
                    <div class="mn-dialog-title" id="mnModalTeacher">老师</div>
                    <div class="mn-dialog-sub">学习通知详情</div>
                </div>
            </div>
            <div class="mn-dialog-body">
                <div class="mn-chips">
                    <span class="mn-chip" id="mnModalDate"></span>
                    <span class="mn-chip" id="mnModalTime"></span>
                </div>
                <div class="mn-modal-title" id="mnModalTitle" style="display:none;font-size:15px;font-weight:800;color:#4338ca;margin-bottom:8px;"></div>
                <div class="mn-content" id="mnModalContent"></div>
            </div>
            <div class="mn-dialog-foot">
                <button type="button" class="mn-okbtn" id="mnOkBtn" onclick="mnAck()">知道了</button>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        window.STUDENT_NOTICE_PAGE = true;
        var MN_URL = '../api/NoticePoll.ashx';
        var mnNotices = [];
        var mnCurrentNid = 0;
        var mnLastAutoNid = 0;

        function mnEsc(s) {
            return String(s == null ? '' : s).replace(/[&<>"']/g, function (c) {
                return { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c];
            });
        }

        function mnSetDot(show) {
            var dots = document.querySelectorAll('.notice-dot');
            for (var i = 0; i < dots.length; i++) { dots[i].style.display = show ? 'block' : 'none'; }
        }

        function mnRender(list) {
            var loading = document.getElementById('mnLoading');
            var box = document.getElementById('mnList');
            var empty = document.getElementById('mnEmpty');
            loading.style.display = 'none';
            mnNotices = list || [];

            if (mnNotices.length === 0) {
                box.style.display = 'none';
                empty.style.display = 'block';
                return;
            }
            empty.style.display = 'none';
            box.style.display = 'flex';

            var html = '';
            for (var i = 0; i < mnNotices.length; i++) {
                var n = mnNotices[i];
                var name = n.hname || '老师';
                html += '<div class="mn-card' + (n.isNew ? ' is-new' : '') + '" onclick="mnOpen(' + i + ')">'
                    + '<div class="mn-top">'
                    + '<div class="mn-avatar">' + mnEsc(name.charAt(0)) + '</div>'
                    + '<span class="mn-teacher">' + mnEsc(name) + '</span>'
                    + (n.isFloat ? '<span class="mn-float-tag">悬浮</span>' : '')
                    + (n.isNew ? '<span class="mn-new">新</span>' : '')
                    + '<span class="mn-time">' + mnEsc(n.date) + ' ' + mnEsc(n.time) + '</span>'
                    + '</div>'
                    + (n.title ? '<div class="mn-title">' + mnEsc(n.title) + '</div>' : '')
                    + '<div class="mn-body">' + mnEsc(n.content) + '</div>'
                    + '<div class="mn-foot">查看详情 <span aria-hidden="true">&rarr;</span></div>'
                    + '</div>';
            }
            box.innerHTML = html;
        }

        function mnLoad() {
            var xhr = new XMLHttpRequest();
            xhr.open('GET', MN_URL + '?action=list&t=' + new Date().getTime(), true);
            xhr.onreadystatechange = function () {
                if (xhr.readyState !== 4) { return; }
                var data = null;
                try { data = JSON.parse(xhr.responseText); } catch (e) { data = null; }
                if (xhr.status === 200 && data && data.code === 1) {
                    var list = data.list || [];
                    mnRender(list);
                    var hasNew = false;
                    for (var i = 0; i < list.length; i++) {
                        if (list[i].isNew) { hasNew = true; break; }
                    }
                    mnSetDot(hasNew);
                    mnAutoOpen();
                } else {
                    var loading = document.getElementById('mnLoading');
                    if (loading) { loading.style.display = 'none'; }
                }
            };
            try { xhr.send(); } catch (e) { }
        }

        function mnAutoOpen() {
            var mask = document.getElementById('mnMask');
            if (mask.className.indexOf('show') >= 0) { return; }
            for (var i = 0; i < mnNotices.length; i++) {
                if (mnNotices[i].isNew && !mnNotices[i].isFloat && mnNotices[i].nid !== mnLastAutoNid) {
                    mnLastAutoNid = mnNotices[i].nid;
                    mnOpen(i);
                    return;
                }
            }
            mnLastAutoNid = 0;
        }

        function mnOpen(i) {
            var n = mnNotices[i];
            if (!n) { return; }
            var name = n.hname || '老师';
            mnCurrentNid = n.nid;
            document.getElementById('mnModalAvatar').innerHTML = mnEsc(name.charAt(0));
            document.getElementById('mnModalTeacher').innerHTML = mnEsc(name);
            document.getElementById('mnModalDate').innerHTML = mnEsc(n.date);
            document.getElementById('mnModalTime').innerHTML = mnEsc(n.time);
            document.getElementById('mnModalContent').innerHTML = mnEsc(n.content);
            var mt = document.getElementById('mnModalTitle');
            if (mt) {
                mt.style.display = n.title ? '' : 'none';
                mt.innerHTML = n.title ? mnEsc(n.title) : '';
            }
            // 弹窗配色跟随通知级别：1=绿色任务、2=黄色提醒、3=红色警告
            var lv = (n.level >= 1 && n.level <= 3) ? n.level : 0;
            var headEl = document.getElementById('mnDialogHead');
            var okEl = document.getElementById('mnOkBtn');
            if (headEl) { headEl.className = 'mn-dialog-head' + (lv ? ' lv' + lv : ''); }
            if (okEl) { okEl.className = 'mn-okbtn' + (lv ? ' lv' + lv : ''); }
            document.getElementById('mnMask').className = 'mn-mask show';
        }

        function mnClose() {
            document.getElementById('mnMask').className = 'mn-mask';
        }

        // 「知道了」：先关闭弹窗，再确认已读；确认完成后刷新列表并继续弹出下一条未读
        function mnAck() {
            var nid = mnCurrentNid;
            mnCurrentNid = 0;
            mnLastAutoNid = 0;
            mnClose();
            if (!nid) { mnLoad(); return; }
            try {
                var xhr = new XMLHttpRequest();
                xhr.open('POST', MN_URL + '?action=ack&nid=' + nid + '&t=' + new Date().getTime(), true);
                xhr.onreadystatechange = function () {
                    if (xhr.readyState === 4) { mnLoad(); }
                };
                xhr.send();
            } catch (e) { mnLoad(); }
        }

        mnLoad();
        setInterval(mnLoad, 30000);
    </script>
</asp:Content>
