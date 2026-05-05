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
                <button type="button" class="chat-refresh" onclick="refreshLog();return false;">
                    <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><polyline points="23 4 23 10 17 10"/><path d="M20.49 15a9 9 0 1 1-2.12-9.36L23 10"/></svg>
                    刷新
                </button>
            </div>
            <div class="chat-card__body">
                <div id="logViewer" class="chat-log-viewer"><span class="chat-log-empty">加载中...</span></div>
            </div>
        </div>
    </div>
</div>
</div>

<script>
function refreshLog() {
    var xhr = new XMLHttpRequest();
    xhr.open('GET', 'ChatLogProxy.ashx?n=50', true);
    xhr.onload = function() {
        var el = document.getElementById('logViewer');
        if (xhr.responseText.trim()) {
            el.textContent = xhr.responseText;
        } else {
            el.innerHTML = '<span class="chat-log-empty">暂无日志记录。</span>';
        }
        el.scrollTop = el.scrollHeight;
    };
    xhr.onerror = function() {
        document.getElementById('logViewer').innerHTML = '<span class="chat-log-empty">无法加载日志。</span>';
    };
    xhr.send();
}
// 初始加载 & 每10秒自动刷新
refreshLog();
setInterval(refreshLog, 10000);
</script>
</asp:Content>
