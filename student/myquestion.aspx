<%@ Page Language="C#" AutoEventWireup="true" CodeFile="myquestion.aspx.cs" Inherits="Student_myquestion" Validaterequest="false" ResponseEncoding="utf-8" %>

<!DOCTYPE html>
<html>
<head>
    <meta charset="utf-8" />
    <title>我有问题</title>
    <style>
        * { box-sizing: border-box; }
        body { margin: 0; font-family: -apple-system, "Segoe UI", "Microsoft YaHei", sans-serif; background: #f8fafc; color: #0f172a; font-size: 14px; }
        .wrap { padding: 16px; }
        .head { padding-bottom: 10px; border-bottom: 1px solid #e2e8f0; margin-bottom: 12px; }
        .head h1 { margin: 0; font-size: 17px; }
        .course { color: #64748b; font-size: 13px; margin-top: 4px; }
        .ask textarea { width: 100%; min-height: 76px; padding: 8px 10px; border: 1px solid #cbd5e1; border-radius: 8px; font: inherit; color: inherit; resize: vertical; outline: none; }
        .ask textarea:focus { border-color: #93c5fd; box-shadow: 0 0 0 2px rgba(147,197,253,.35); }
        .ask .row { display: flex; align-items: center; gap: 10px; margin-top: 8px; }
        .btn { padding: 7px 16px; border: 0; border-radius: 8px; background: #2563eb; color: #fff; font-weight: 600; font-size: 14px; cursor: pointer; }
        .btn:hover { background: #1d4ed8; }
        .msg { color: #059669; font-size: 13px; }
        .closed { display: block; color: #b45309; font-size: 13px; background: #fffbeb; border: 1px solid #fde68a; border-radius: 8px; padding: 8px 10px; }
        .empty { display: block; color: #94a3b8; font-size: 13px; margin-top: 12px; }
        .item { background: #fff; border: 1px solid #e2e8f0; border-radius: 10px; padding: 10px 12px; margin-top: 10px; }
        .time { color: #94a3b8; font-size: 12px; }
        .q { margin-top: 4px; white-space: pre-wrap; }
        .a { margin-top: 8px; padding-top: 8px; border-top: 1px dashed #e2e8f0; font-size: 13px; }
        .a .who { color: #059669; font-weight: 600; }
        .a .body { color: #334155; white-space: pre-wrap; margin-top: 2px; }
        .waiting { color: #d97706; font-size: 13px; }
    </style>
</head>
<body>
<form id="form1" runat="server">
    <div class="wrap">
        <div class="head">
            <h1>我有问题</h1>
            <div class="course">课时：<asp:Label ID="LabelCtitle" runat="server"></asp:Label></div>
        </div>

        <asp:Panel ID="PanelAskForm" runat="server">
            <div class="ask">
                <asp:TextBox ID="TBAsk" runat="server" TextMode="MultiLine" MaxLength="500"
                    placeholder="输入你的问题（最多 500 字）"></asp:TextBox>
                <div class="row">
                    <asp:Button ID="BtnAsk" runat="server" Text="提交问题" CssClass="btn" OnClick="BtnAsk_Click" />
                    <asp:Label ID="LblAskMsg" runat="server" CssClass="msg"></asp:Label>
                </div>
            </div>
        </asp:Panel>
        <asp:Label ID="LabelAskClosed" runat="server" Visible="false" CssClass="closed"
            Text="该学案已学完，提问已截止；可在下方查看老师对你问题的回复。"></asp:Label>

        <asp:Label ID="LabelMyAskEmpty" runat="server" CssClass="empty" Text="你还没有提问。"></asp:Label>
        <asp:Repeater ID="RptMyAsk" runat="server">
            <ItemTemplate>
                <div class="item">
                    <div class="time"><%# Eval("Sqtime", "{0:MM-dd HH:mm}") %></div>
                    <div class="q"><%# Server.HtmlEncode(Convert.ToString(Eval("Sqcontent"))) %></div>
                    <div class="a"><%# Convert.ToString(Eval("Sqreply")).Length == 0
                        ? "<span class='waiting'>等待老师回复…</span>"
                        : "<span class='who'>老师回复：</span><div class='body'>" + Server.HtmlEncode(Convert.ToString(Eval("Sqreply"))) + "</div>" %></div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</form>
</body>
</html>
