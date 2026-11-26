<%@ Page Language="C#" AutoEventWireup="true" CodeFile="applyattitude.aspx.cs" Inherits="Student_applyattitude" %>
<!DOCTYPE html>
<html lang="zh-CN">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>申请表现</title>
    <style>
        * { box-sizing: border-box; }
        body { margin: 0; padding: 16px; font-family: "Microsoft YaHei", "PingFang SC", Arial, sans-serif; background: #f8fafc; color: #334155; font-size: 14px; }
        .card { background: #fff; border: 1px solid #e2e8f0; border-radius: 10px; padding: 16px; }
        .title { font-size: 18px; font-weight: 700; color: #0f172a; margin-bottom: 6px; }
        .today { font-size: 13px; color: #166534; background: #f0fdf4; border: 1px solid #bbf7d0; border-radius: 6px; padding: 6px 10px; display: inline-block; margin-bottom: 12px; }
        .notice { font-size: 13px; color: #b45309; background: #fffbeb; border: 1px solid #fde68a; border-radius: 6px; padding: 8px 10px; margin-bottom: 12px; }
        .gauge-table { width: 100%; border-collapse: collapse; margin-bottom: 12px; }
        .gauge-table td { padding: 10px 8px; border-bottom: 1px solid #eef2f7; font-size: 14px; }
        .gauge-table label { cursor: pointer; }
        .gauge-table input[type=radio] { width: 16px; height: 16px; margin: 0 8px 0 0; vertical-align: middle; }
        .btn { width: 100%; padding: 10px 16px; border: none; border-radius: 8px; background: linear-gradient(135deg, #f59e0b, #f97316); color: #fff; font-size: 15px; font-weight: 700; cursor: pointer; }
        .btn:hover { filter: brightness(1.05); }
        .msg { display: block; margin-top: 10px; font-size: 13px; color: #2563eb; }
        .hist-title { margin: 18px 0 8px; font-size: 13px; font-weight: 700; color: #475569; }
        .hist { border-top: 1px dashed #e2e8f0; padding: 8px 0; font-size: 13px; display: flex; align-items: center; justify-content: space-between; gap: 8px; }
        .hist .score { color: #f59e0b; font-weight: 700; }
        .hist .st0 { color: #2563eb; }
        .hist .st1 { color: #16a34a; }
        .hist .st2 { color: #94a3b8; }
        .empty { font-size: 13px; color: #94a3b8; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="card">
            <div class="title">申请表现</div>
            <asp:Label ID="lblToday" runat="server" CssClass="today" Visible="false"></asp:Label>
            <asp:Label ID="lblNotice" runat="server" CssClass="notice" Visible="false"></asp:Label>

            <asp:Panel ID="PanelForm" runat="server">
                <asp:RadioButtonList ID="RBLGauge" runat="server" CssClass="gauge-table"
                    RepeatLayout="Table" RepeatDirection="Vertical" RepeatColumns="1" CellPadding="0" CellSpacing="0">
                </asp:RadioButtonList>
                <asp:Button ID="BtnSubmit" runat="server" Text="提交申请" CssClass="btn" OnClick="BtnSubmit_Click" />
                <asp:Label ID="lblMsg" runat="server" CssClass="msg"></asp:Label>
            </asp:Panel>

            <div class="hist-title">今天已申请</div>
            <asp:Repeater ID="rptMy" runat="server">
                <ItemTemplate>
                    <div class="hist">
                        <span><%# Server.HtmlEncode(Convert.ToString(Eval("Aatitle"))) %> <span class="score">+<%# Eval("Aascore") %></span></span>
                        <span class='<%# GetStatusCss(Eval("Aastatus")) %>'><%# GetStatusText(Eval("Aastatus")) %></span>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
            <asp:Label ID="lblNoHist" runat="server" CssClass="empty" Text="今天还没有提交过申请。"></asp:Label>
        </div>
    </form>
</body>
</html>
