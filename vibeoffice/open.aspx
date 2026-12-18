<%@ Page Language="C#" AutoEventWireup="true" CodeFile="open.aspx.cs" Inherits="vibeoffice_open" ResponseEncoding="utf-8" %>
<!doctype html>
<html lang="zh-CN">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>在线 Office</title>
    <script type="text/javascript">
        /* 首屏前写入界面主题（key: vibeoffice.look），编辑器据此选择经典 / 纸张 / 纸张2016 */
        try { localStorage.setItem('vibeoffice.look', '<%= Look %>'); } catch (e) { }
    </script>
    <link rel="stylesheet" href="integration/shell.css" />
</head>
<body>
<% if (ShowShell) { %>
    <div class="vo-shell">
        <div class="vo-bar">
            <div class="vo-brand">
                <span class="vo-dot"></span>
                <span class="vo-name">在线 Office</span>
                <span class="vo-tag"><%= AppLabel %></span>
                <span class="vo-mode <%= ModeClass %>"><%= ModeText %></span>
            </div>
            <div class="vo-tools">
                <button type="button" id="voSave" class="vo-btn vo-btn-primary">保存</button>
                <button type="button" id="voReload" class="vo-btn">重新载入</button>
                <a id="voDownload" class="vo-btn" href="#" target="_blank" style="display:none">下载原件</a>
                <button type="button" id="voHelp" class="vo-btn">活动说明</button>
                <button type="button" id="voBack" class="vo-btn vo-btn-ghost">返回学案</button>
            </div>
            <div class="vo-status" id="voStatus">就绪</div>
        </div>
        <div class="vo-stage">
            <iframe id="voFrame" title="在线 Office 编辑区" src="<%= AppUrl %>"></iframe>
        </div>
    </div>
    <div id="voHelpPanel" class="vo-help" hidden>
        <div class="vo-help-card" role="dialog" aria-label="活动说明">
            <div class="vo-help-head">
                <span>活动说明</span>
                <button type="button" id="voHelpClose" class="vo-help-close" aria-label="关闭">&times;</button>
            </div>
            <div id="voHelpBody" class="vo-help-body"></div>
        </div>
    </div>
    <div id="voToast" class="vo-toast" hidden></div>
    <script type="text/javascript">
        window.__voConfig = <%= ConfigJson %>;
    </script>
    <script type="text/javascript" src="integration/shell.js"></script>
<% } else { %>
    <div class="vo-hint">
        <h1>在线 Office 活动</h1>
        <p class="vo-hint-msg"><%= HintText %></p>
        <h2>教师使用说明</h2>
        <ol>
            <li>在学案中新增一个「嵌入网页」活动，标题可写「在线文档」。</li>
            <li>把活动里的「目标网页地址」填成下面之一（可带参数）：</li>
        </ol>
        <table class="vo-hint-table">
            <tr><th>用途</th><th>填写地址</th></tr>
            <tr><td>文字处理（Word）</td><td><code>/vibeoffice/open.aspx?app=quire</code></td></tr>
            <tr><td>电子表格（Excel）</td><td><code>/vibeoffice/open.aspx?app=ledger</code></td></tr>
            <tr><td>演示文稿（PPT）</td><td><code>/vibeoffice/open.aspx?app=lectern</code></td></tr>
        </table>
        <h2>参数</h2>
        <ul>
            <li><code>app</code>：编辑器类型，<code>quire</code>（默认）/ <code>ledger</code> / <code>lectern</code>。</li>
            <li><code>look</code>：界面主题，默认 <code>paper2016</code>，可选 <code>classic</code> / <code>paper</code>。</li>
        </ul>
        <h2>计分与汇总</h2>
        <p>学生在页面里点「保存」，文件保存到平台的 <code>vibeoffice/data</code> 目录，同时写入作品记录；保存过就会出现在「学习汇总」的对应列，但<b>不会自动打分</b>，分数由教师在 <code>teacher/workcheck.aspx</code> 或 <code>teacher/circleshow.aspx</code> 里评。</p>
        <p class="vo-hint-note">学生重新进入活动会自动打开上次保存的文件继续编辑。</p>
    </div>
    <script type="text/javascript">
        // 兜底：浏览器没带 referrer 时，从外层活动页（student/iframe.aspx?lid=）自己补活动编号
        (function () {
            try {
                if (/[?&]lid=\d+/.test(window.location.search || '')) return; // 已经带上编号就不再跳，避免循环
                var top = window.parent;
                if (!top || top === window) return;
                var m = /[?&]lid=(\d+)/.exec(top.location.search || '');
                if (!m) return;
                var extra = window.location.search ? '&' + window.location.search.replace(/^\?/, '') : '';
                window.location.replace('open.aspx?lid=' + m[1] + extra);
            } catch (e) {
            }
        })();
    </script>
<% } %>
</body>
</html>
