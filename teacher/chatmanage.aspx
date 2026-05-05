<%@ Page Title="" Language="C#" MasterPageFile="~/teacher/Teach.master" AutoEventWireup="true" CodeFile="chatmanage.aspx.cs" Inherits="Teacher_chatmanage" ResponseEncoding="utf-8" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">
<style>
    .chat-page { padding: 24px; }
    .chat-shell { display: flex; flex-direction: column; gap: 24px; }
    .chat-hero {
        position: relative; overflow: hidden; border-radius: 24px;
        padding: 28px 32px;
        background: linear-gradient(135deg, #0f172a 0%, #059669 52%, #34d399 100%);
        color: #eff6ff;
        box-shadow: 0 20px 45px rgba(15, 23, 42, 0.18);
    }
    .chat-hero::after {
        content: ""; position: absolute; right: -60px; top: -60px;
        width: 220px; height: 220px; border-radius: 999px;
        background: rgba(255,255,255,0.08);
    }
    .chat-hero__content { position: relative; z-index: 1; display: flex; justify-content: space-between; gap: 24px; align-items: flex-start; flex-wrap: wrap; }
    .chat-hero__title { margin: 0; font-size: 32px; font-weight: 800; letter-spacing: 0.04em; }
    .chat-hero__subtitle { margin: 10px 0 0; max-width: 720px; color: rgba(239, 246, 255, 0.88); line-height: 1.7; font-size: 15px; }
    .chat-port-chip {
        display: inline-flex; align-items: center; gap: 10px;
        padding: 10px 14px; border-radius: 14px;
        background: rgba(15, 23, 42, 0.22);
        border: 1px solid rgba(255,255,255,0.16);
        font-weight: 700; white-space: nowrap;
    }
    .chat-grid { display: grid; grid-template-columns: repeat(12, minmax(0, 1fr)); gap: 20px; }
    .chat-card { grid-column: span 8; background: #fff; border: 1px solid #e2e8f0; border-radius: 22px; box-shadow: 0 14px 35px rgba(15,23,42,0.06); overflow: hidden; }
    .chat-card--action { grid-column: span 4; }
    .chat-card--log { grid-column: span 12; }
    .chat-card__head { display: flex; justify-content: space-between; align-items: center; padding: 20px 24px; border-bottom: 1px solid #f1f5f9; }
    .chat-card__title { margin: 0; font-size: 16px; font-weight: 700; color: #0f172a; }
    .chat-card__body { padding: 20px 24px; }
    .chat-stat-grid { display: grid; grid-template-columns: repeat(2, minmax(0, 1fr)); gap: 16px; }
    .chat-stat-item { display: flex; flex-direction: column; gap: 4px; }
    .chat-stat-item__label { font-size: 12px; font-weight: 600; color: #64748b; text-transform: uppercase; letter-spacing: 0.05em; }
    .chat-stat-item__value { font-size: 15px; font-weight: 600; color: #1e293b; }
    .chat-stat-item__value--green { color: #059669; }
    .chat-stat-item__value--red { color: #dc2626; }
    .chat-btn { display: inline-flex; align-items: center; gap: 8px; padding: 12px 20px; border-radius: 12px; font-weight: 700; font-size: 14px; cursor: pointer; border: none; transition: all 0.15s ease; width: 100%; justify-content: center; }
    .chat-btn--start { background: linear-gradient(135deg, #059669, #10b981); color: #fff; }
    .chat-btn--start:hover { transform: translateY(-1px); box-shadow: 0 6px 18px rgba(5,150,105,0.3); }
    .chat-btn--start:disabled { background: #cbd5e1; color: #94a3b8; cursor: not-allowed; transform: none; box-shadow: none; }
    .chat-btn--stop { background: #fff; color: #dc2626; border: 2px solid #dc2626; }
    .chat-btn--stop:hover { background: #fef2f2; transform: translateY(-1px); box-shadow: 0 6px 18px rgba(220,38,38,0.15); }
    .chat-btn--stop:disabled { border-color: #e2e8f0; color: #94a3b8; background: #f8fafc; cursor: not-allowed; transform: none; box-shadow: none; }
    .chat-btn--restart { background: #f59e0b; color: #fff; }
    .chat-btn--restart:hover { background: #d97706; transform: translateY(-1px); box-shadow: 0 6px 18px rgba(245,158,11,0.3); }
    .chat-btn--restart:disabled { background: #cbd5e1; color: #94a3b8; cursor: not-allowed; transform: none; box-shadow: none; }
    .chat-btn-group { display: flex; flex-direction: column; gap: 12px; }
    .chat-msg { margin-top: 16px; padding: 10px 14px; border-radius: 10px; font-size: 13px; font-weight: 600; }
    .chat-msg--info { background: #eff6ff; color: #1d4ed8; border: 1px solid #bfdbfe; }
    .chat-msg--error { background: #fef2f2; color: #dc2626; border: 1px solid #fecaca; }
    .chat-log-viewer { background: #0f172a; color: #e2e8f0; border-radius: 12px; padding: 16px 20px; font-family: 'Courier New', monospace; font-size: 12px; line-height: 1.7; max-height: 400px; overflow-y: auto; white-space: pre-wrap; word-break: break-all; }
    .chat-log-empty { color: #64748b; font-style: italic; }
    .chat-refresh { display: flex; align-items: center; gap: 6px; padding: 6px 12px; border-radius: 8px; border: 1px solid #e2e8f0; background: #fff; color: #475569; cursor: pointer; font-size: 13px; font-weight: 600; transition: all 0.12s ease; }
    .chat-refresh:hover { background: #f8fafc; border-color: #cbd5e1; }
    .chat-alert-item { padding: 10px 14px; border-radius: 10px; background: #fef2f2; border: 1px solid #fecaca; margin-bottom: 8px; font-size: 13px; line-height: 1.6; }
    .chat-alert-item__time { color: #dc2626; font-weight: 700; }
    .chat-alert-item__hits { color: #b91c1c; }
    .word-tags { display: flex; flex-wrap: wrap; gap: 8px; }
    .word-tag { display: inline-flex; align-items: center; gap: 6px; padding: 6px 12px; border-radius: 8px; background: #f1f5f9; color: #334155; font-size: 13px; font-weight: 600; border: 1px solid #e2e8f0; }
    .word-tag__del { cursor: pointer; color: #94a3b8; font-weight: 700; font-size: 14px; line-height: 1; transition: color 0.12s; }
    .word-tag__del:hover { color: #dc2626; }
    .word-add-bar { display: flex; gap: 8px; margin-top: 12px; }
    .word-add-bar input { flex: 1; padding: 8px 12px; border-radius: 8px; border: 1px solid #e2e8f0; font-size: 13px; }
    .word-add-bar button { padding: 8px 16px; border-radius: 8px; border: none; font-weight: 700; font-size: 13px; cursor: pointer; }
    .word-save-bar { display: flex; gap: 8px; margin-top: 16px; }
    .word-save-bar button { padding: 8px 16px; border-radius: 8px; border: none; font-weight: 700; font-size: 13px; cursor: pointer; }
    .btn-sm { padding: 8px 16px !important; border-radius: 8px !important; font-weight: 700 !important; font-size: 13px !important; cursor: pointer; border: none; width: auto !important; }
    .btn-sm--blue { background: #3b82f6; color: #fff; }
    .btn-sm--blue:hover { background: #2563eb; }
    .btn-sm--slate { background: #64748b; color: #fff; }
    .btn-sm--slate:hover { background: #475569; }
    .btn-sm--green { background: #059669; color: #fff; }
    .btn-sm--green:hover { background: #047857; }
</style>

<div class="chat-page">
<div class="chat-shell">
    <!-- Hero -->
    <div class="chat-hero">
        <div class="chat-hero__content">
            <div>
                <h1 class="chat-hero__title">聊天服务器管理</h1>
                <p class="chat-hero__subtitle">管理课堂小组讨论的 WebSocket 实时聊天服务。可在此启动、停止服务并查看系统事件日志。</p>
            </div>
            <div class="chat-port-chip">
                <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><circle cx="12" cy="12" r="10"/><path d="M12 6v6l4 2"/></svg>
                端口 <asp:Literal ID="LitPortChip" runat="server">8188</asp:Literal>
            </div>
        </div>
    </div>

    <!-- Status + Actions -->
    <div class="chat-grid">
        <!-- Status card -->
        <div class="chat-card">
            <div class="chat-card__head">
                <h2 class="chat-card__title">服务器状态</h2>
            </div>
            <div class="chat-card__body">
                <div class="chat-stat-grid">
                    <div class="chat-stat-item">
                        <span class="chat-stat-item__label">运行状态</span>
                        <asp:Literal ID="LitStatus" runat="server"><span class="chat-stat-item__value chat-stat-item__value--green">运行中</span></asp:Literal>
                    </div>
                    <div class="chat-stat-item">
                        <span class="chat-stat-item__label">已连接客户端</span>
                        <asp:Literal ID="LitClientCount" runat="server"><span class="chat-stat-item__value">0</span></asp:Literal>
                    </div>
                    <div class="chat-stat-item">
                        <span class="chat-stat-item__label">运行时长</span>
                        <asp:Literal ID="LitUptime" runat="server"><span class="chat-stat-item__value">--</span></asp:Literal>
                    </div>
                    <div class="chat-stat-item">
                        <span class="chat-stat-item__label">端口号</span>
                        <asp:Literal ID="LitPort" runat="server"><span class="chat-stat-item__value">8188</span></asp:Literal>
                    </div>
                    <div class="chat-stat-item">
                        <span class="chat-stat-item__label">敏感词数量</span>
                        <asp:Literal ID="LitSensitiveCount" runat="server"><span class="chat-stat-item__value">--</span></asp:Literal>
                    </div>
                    <div class="chat-stat-item">
                        <span class="chat-stat-item__label">日志目录</span>
                        <asp:Literal ID="LitLogDir" runat="server"><span class="chat-stat-item__value" style="font-size:12px">--</span></asp:Literal>
                    </div>
                </div>
            </div>
        </div>

        <!-- Actions card -->
        <div class="chat-card chat-card--action">
            <div class="chat-card__head">
                <h2 class="chat-card__title">服务控制</h2>
            </div>
            <div class="chat-card__body">
                <div class="chat-btn-group">
                    <asp:Button ID="BtnStart" runat="server" Text="启动服务器" OnClick="BtnStart_Click" CssClass="chat-btn chat-btn--start" />
                    <asp:Button ID="BtnStop" runat="server" Text="停止服务器" OnClick="BtnStop_Click" CssClass="chat-btn chat-btn--stop" OnClientClick="return confirm('确定要停止 WebSocket 聊天服务器吗？所有已连接的学生将断开。');" />
                    <asp:Button ID="BtnRestart" runat="server" Text="重启服务器" OnClick="BtnRestart_Click" CssClass="chat-btn chat-btn--restart" OnClientClick="return confirm('确定要重启 WebSocket 聊天服务器吗？已连接的学生将短暂断开。');" />
                </div>
                <asp:Literal ID="LitMsg" runat="server" />
            </div>
        </div>

        <!-- Event log card -->
        <div class="chat-card chat-card--log">
            <div class="chat-card__head">
                <h2 class="chat-card__title">事件日志（今日）</h2>
                <button type="button" class="chat-refresh" onclick="refreshLog('events','logViewer');return false;">
                    <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><polyline points="23 4 23 10 17 10"/><path d="M20.49 15a9 9 0 1 1-2.12-9.36L23 10"/></svg>
                    刷新
                </button>
            </div>
            <div class="chat-card__body">
                <div id="logViewer" class="chat-log-viewer"><span class="chat-log-empty">加载中...</span></div>
            </div>
        </div>

        <!-- Chat message log card -->
        <div class="chat-card chat-card--log">
            <div class="chat-card__head">
                <h2 class="chat-card__title">聊天消息（今日）</h2>
                <button type="button" class="chat-refresh" onclick="refreshLog('messages','msgViewer');return false;">
                    <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><polyline points="23 4 23 10 17 10"/><path d="M20.49 15a9 9 0 1 1-2.12-9.36L23 10"/></svg>
                    刷新
                </button>
            </div>
            <div class="chat-card__body">
                <div id="msgViewer" class="chat-log-viewer"><span class="chat-log-empty">加载中...</span></div>
            </div>
        </div>

        <!-- Sensitive word management card -->
        <div class="chat-card chat-card--log">
            <div class="chat-card__head">
                <h2 class="chat-card__title">敏感词管理</h2>
                <span style="font-size:12px;color:#64748b;">共 <asp:Literal ID="LitWordCount" runat="server">0</asp:Literal> 个词</span>
            </div>
            <div class="chat-card__body">
                <div class="word-tags" id="wordTags">
                    <asp:Literal ID="LitWordTags" runat="server"></asp:Literal>
                </div>
                <div class="word-add-bar">
                    <input type="text" id="txtNewWord" placeholder="输入新敏感词，回车添加" />
                    <button type="button" class="btn-sm btn-sm--blue" onclick="addWord();return false;">添加</button>
                </div>
                <div class="word-save-bar">
                    <asp:Button ID="BtnSaveWords" runat="server" Text="保存到文件" OnClick="BtnSaveWords_Click" CssClass="btn-sm btn-sm--green" />
                    <asp:Button ID="BtnReloadWords" runat="server" Text="从文件重新加载" OnClick="BtnReloadWords_Click" CssClass="btn-sm btn-sm--slate" OnClientClick="return confirm('重新加载将丢失未保存的修改，确定继续？');" />
                </div>
                <asp:Literal ID="LitWordMsg" runat="server" />
            </div>
        </div>
    </div>
</div>
</div>

<script>
function ajaxGet(url, callback) {
    var xhr = new XMLHttpRequest();
    xhr.open('GET', url, true);
    xhr.onload = function() { callback(xhr.responseText); };
    xhr.send();
}

function refreshLog(action, elId) {
    ajaxGet('ChatLogProxy.ashx?action=' + action + '&n=50', function(text) {
        var el = document.getElementById(elId);
        if (text.trim()) {
            el.textContent = text;
        } else {
            el.innerHTML = '<span class="chat-log-empty">暂无记录。</span>';
        }
        el.scrollTop = el.scrollHeight;
    });
}

// 初始加载 & 每10秒自动刷新
refreshLog('events', 'logViewer');
refreshLog('messages', 'msgViewer');
setInterval(function() { refreshLog('events', 'logViewer'); }, 10000);
setInterval(function() { refreshLog('messages', 'msgViewer'); }, 10000);

function addWord() {
    var input = document.getElementById('txtNewWord');
    var word = input.value.trim();
    if (!word) return;
    __doPostBack('AddWord', word);
    input.value = '';
}

function delWord(word) {
    if (!confirm('确定要删除敏感词 "' + word + '" 吗？')) return;
    __doPostBack('DelWord', word);
}
</script>
</asp:Content>
