<%@ Page Title="游戏券" Language="C#" AutoEventWireup="true" CodeFile="pointgame.aspx.cs" Inherits="Student_pointgame" ResponseEncoding="utf-8" %>

<!DOCTYPE html>
<html>
<head id="Head1" runat="server">
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>游戏券</title>
    <style>
        * { box-sizing: border-box; }
        body { margin: 0; font-family: -apple-system, BlinkMacSystemFont, "Segoe UI", "PingFang SC", "Microsoft YaHei", sans-serif;
            background: #f1f5f9; color: #0f172a; }
        .pg-top { background: linear-gradient(135deg, #0b1220, #16224a 60%, #1d3a8a); color: #e2e8f0; padding: 14px 20px; display: flex; align-items: center; gap: 12px; }
        .pg-top b { font-size: 16px; font-weight: 900; letter-spacing: .02em; }
        .pg-top .sp { flex: 1; }
        .pg-top a { color: #bfdbfe !important; text-decoration: none; font-size: 12.5px; font-weight: 800; padding: 6px 12px; border-radius: 9px; background: rgba(255,255,255,.08); border: 1px solid rgba(255,255,255,.14); }
        .pg-wrap { max-width: 1180px; margin: 12px auto; padding: 0 16px 10px; }
        .pg-card { background: #fff; border: 1px solid #e8edf5; border-radius: 16px; box-shadow: 0 8px 22px rgba(15,23,42,.06); padding: 18px; margin-bottom: 16px; }
        .pg-h { display: flex; align-items: center; justify-content: space-between; gap: 10px; margin-bottom: 12px; }
        .pg-h b { font-size: 15px; font-weight: 900; display: flex; align-items: center; gap: 8px; }
        .pg-h b i { width: 8px; height: 8px; border-radius: 50%; background: #2563eb; display: inline-block; }
        .pg-h span { font-size: 11.5px; color: #94a3b8; font-weight: 700; }
        .pg-ticket { position: sticky; top: 10px; z-index: 30; overflow: hidden; border-radius: 18px; padding: 20px; color: #fef3c7;
            background: linear-gradient(140deg, #0f172a, #1e3a8a); box-shadow: 0 14px 30px rgba(15,23,42,.25); }
        .pg-ticket::after { content: ""; position: absolute; width: 200px; height: 200px; right: -70px; top: -90px; border-radius: 50%;
            background: radial-gradient(circle, rgba(251,191,36,.3), transparent 70%); }
        .pg-ticket .lab { font-size: 13px; color: #93c5fd; font-weight: 800; position: relative; z-index: 1; letter-spacing: .04em; }
        .pg-ticket .time { font-size: 76px; font-weight: 900; letter-spacing: -2px; color: #fde68a; margin: 2px 0 0; position: relative; z-index: 1;
            font-variant-numeric: tabular-nums; line-height: 1.05; text-shadow: 0 0 26px rgba(251,191,36,.45); }
        .pg-ticket .sub { font-size: 12.5px; color: #bfdbfe; font-weight: 600; position: relative; z-index: 1; }
        .pg-ticket.urgent { background: linear-gradient(140deg, #450a0a, #991b1b); }
        .pg-ticket.urgent .time { color: #fecaca; animation: pgPulse 1s ease-in-out infinite; }
        .pg-ticket.urgent .lab, .pg-ticket.urgent .sub { color: #fecaca; }
        @keyframes pgPulse { 0%,100% { opacity: 1; transform: scale(1); } 50% { opacity: .6; transform: scale(1.05); } }
        .pg-ticket .bar { height: 10px; border-radius: 999px; background: rgba(255,255,255,.14); margin-top: 14px; overflow: hidden; position: relative; z-index: 1; }
        .pg-ticket .bar i { display: block; height: 100%; border-radius: 999px; background: linear-gradient(90deg,#fbbf24,#fde68a); transition: width .9s linear; }
        .pg-tabs { display: flex; gap: 8px; flex-wrap: wrap; margin-bottom: 12px; }
        .pg-types { display: flex; gap: 8px; flex-wrap: wrap; margin-bottom: 10px; }
        .pg-tchip { border: 1px solid #e2e8f0; background: #f8fafc; border-radius: 999px; padding: 6px 13px; font-size: 12px;
            font-weight: 800; color: #475569; cursor: pointer; }
        .pg-tchip.on { background: #eff6ff; border-color: #bfdbfe; color: #1d4ed8; }
        .pg-tab { border: 1px solid #e2e8f0; background: #fff; border-radius: 10px; padding: 9px 15px; font-size: 12.5px;
            font-weight: 800; color: #475569; cursor: pointer; }
        .pg-tab.active { background: #2563eb; border-color: #2563eb; color: #fff; }
        .pg-frame { position: relative; border: 1px solid #e2e8f0; border-radius: 14px; overflow: hidden; background: #0f172a;
            height: 600px; min-height: 320px; }
        .pg-frame iframe { display: block; width: 100%; height: 100%; border: 0; background: #fff; }
        .pg-game-card { display: flex; flex-direction: column; min-height: 0; margin-bottom: 0 !important; }
        #gwrap:fullscreen { height: 100vh !important; border-radius: 0; border: 0; }
        .pg-lock { position: absolute; inset: 0; display: flex; flex-direction: column; align-items: center; justify-content: center;
            gap: 10px; background: rgba(15,23,42,.94); color: #fecaca; font-size: 15px; font-weight: 800; text-align: center; padding: 20px; }
        .pg-lock a { color: #fde68a !important; font-size: 13px; }
        .pg-only { font-size: 11px; color: #94a3b8; margin-top: 8px; }
        .pg-empty { padding: 26px 10px; text-align: center; color: #94a3b8; font-size: 13px; font-weight: 600; }
        .pg-btn { display: inline-block; border: 0; cursor: pointer; padding: 10px 16px; border-radius: 10px; font-size: 12.5px; font-weight: 900;
            background: linear-gradient(135deg,#fbbf24,#f59e0b); color: #422006 !important; box-shadow: 0 4px 12px rgba(245,158,11,.3); text-decoration: none !important; }
        .pg-btn.blue { background: linear-gradient(135deg,#3b82f6,#2563eb); color: #fff !important; box-shadow: 0 4px 12px rgba(37,99,235,.3); }
        .pg-btn.gray { background: #e2e8f0; color: #475569 !important; box-shadow: none; }
        .pg-input { height: 40px; border: 1px solid #cbd5e1; border-radius: 10px; padding: 0 12px; font-size: 14px; font-weight: 700; outline: none; }
        .pg-input:focus { border-color: #3b82f6; box-shadow: 0 0 0 3px rgba(59,130,246,.15); }
        .pg-form { display: flex; gap: 9px; flex-wrap: wrap; align-items: center; }
        .pg-stu { display: flex; align-items: center; gap: 12px; padding: 12px 0; border-bottom: 1px dashed #eef2f7; }
        .pg-stu .nm { flex: 1; }
        .pg-stu .nm b { display: block; font-size: 14px; }
        .pg-stu .nm span { display: block; font-size: 11.5px; color: #94a3b8; margin-top: 2px; }
        .pg-stu .tm { font-size: 15px; font-weight: 900; color: #b45309; }
        .pg-row { display: flex; align-items: center; gap: 10px; padding: 9px 0; border-top: 1px dashed #eef2f7; font-size: 12.5px; }
        .pg-row .nm { flex: 1; color: #334155; font-weight: 700; }
        .pg-row .st { font-size: 10.5px; font-weight: 800; padding: 2px 8px; border-radius: 999px; background: #ecfdf5; color: #047857; }
        .pg-row .st.off { background: #f1f5f9; color: #94a3b8; }
        .pg-msg { border-radius: 12px; padding: 11px 14px; font-size: 13px; font-weight: 700; margin-bottom: 14px; }
        .pg-msg.ok { background: #ecfdf5; border: 1px solid #a7f3d0; color: #047857; }
        .pg-msg.err { background: #fef2f2; border: 1px solid #fecaca; color: #b91c1c; }
        .pg-tip { background: #f8fafc; border: 1px dashed #dbe3ee; border-radius: 12px; padding: 12px 14px; font-size: 11.5px; color: #64748b; line-height: 1.8; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="pg-top">
            <b>🎮 游戏券</b>
            <span style="font-size:11.5px;color:#93c5fd;font-weight:700;"><asp:Literal ID="LitMode" runat="server" /></span>
            <span class="sp"></span>
            <asp:HyperLink ID="HlBack" runat="server" NavigateUrl="point.aspx" Text="返回积分中心" />
        </div>
        <div class="pg-wrap">
            <asp:Literal ID="LitMsg" runat="server" />
            <asp:Panel ID="PanelStudent" runat="server">
                <asp:Literal ID="LitStudent" runat="server" />
            </asp:Panel>
            <asp:Panel ID="PanelTeacher" runat="server">
                <div class="pg-card">
                    <div class="pg-h"><b><i></i>学生游戏券核销</b><span>输入学号查询</span></div>
                    <div class="pg-form">
                        <asp:TextBox ID="TxtSnum" runat="server" CssClass="pg-input" placeholder="输入学号，如 50501" />
                        <asp:Button ID="BtnQuery" runat="server" Text="查询" CssClass="pg-btn blue" OnClick="BtnQuery_Click" />
                        <asp:TextBox ID="TxtMinutes" runat="server" CssClass="pg-input" Width="80" Text="10" />
                        <asp:Button ID="BtnGrant" runat="server" Text="补发一张券" CssClass="pg-btn" OnClick="BtnGrant_Click" />
                    </div>
                    <div style="font-size:11px;color:#94a3b8;margin-top:8px;">「补发」= 不扣积分直接发票，用于免积分模式或临时奖励。</div>
                </div>
                <asp:Literal ID="LitTeacherResult" runat="server" />
            </asp:Panel>
        </div>
        <asp:Literal ID="LitScript" runat="server" />
    </form>
</body>
</html>
