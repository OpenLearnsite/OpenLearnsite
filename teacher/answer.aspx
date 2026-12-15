<%@ Page Language="C#" AutoEventWireup="true" CodeFile="answer.aspx.cs" Inherits="teacher_answer" ResponseEncoding="utf-8" Culture="zh-CN" UICulture="zh-CN" %>
<!DOCTYPE html>
<html lang="zh-CN">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>学生提问</title>
    <style>
        * { box-sizing: border-box; }
        body { margin: 0; padding: 18px; font-family: "Microsoft YaHei", "PingFang SC", Arial, sans-serif; background: #f8fafc; color: #334155; font-size: 14px; }
        .wrap { max-width: 820px; margin: 0 auto; }
        .title { font-size: 20px; font-weight: 700; color: #0f172a; }
        .sub { margin-top: 4px; font-size: 13px; color: #64748b; }
        .bar { display: flex; align-items: center; gap: 14px; margin: 14px 0 10px; }
        .count { font-size: 13px; color: #2563eb; }
        .refresh { font-size: 13px; color: #2563eb; }
        .notice { display: block; margin: 12px 0; padding: 8px 10px; border: 1px solid #fde68a; background: #fffbeb; color: #b45309; border-radius: 6px; font-size: 13px; }
        .empty { display: block; padding: 24px 0; text-align: center; color: #94a3b8; font-size: 13px; }
        .ask { margin-bottom: 10px; padding: 12px 14px; background: #fff; border: 1px solid #e2e8f0; border-radius: 8px; }
        .meta { margin-bottom: 4px; }
        .name { font-weight: 700; color: #0f172a; }
        .num, .time { color: #94a3b8; font-size: 12px; margin-left: 6px; }
        .st-no { color: #dc2626; font-size: 12px; margin-left: 6px; }
        .st-yes { color: #059669; font-size: 12px; margin-left: 6px; }
        .content { margin: 6px 0; color: #0f172a; white-space: pre-wrap; word-break: break-word; }
        .reply { width: 100%; min-height: 52px; padding: 8px 10px; border: 1px solid #cbd5e1; border-radius: 6px; font-family: inherit; font-size: 13px; resize: vertical; }
        .save { display: inline-block; margin-top: 6px; font-size: 13px; color: #2563eb; }
        .msg { display: block; margin-top: 12px; font-size: 13px; color: #dc2626; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="wrap">
            <div class="title">学生提问</div>
            <div class="sub">
                <asp:Label ID="LabelGradeClass" runat="server"></asp:Label>
                <asp:Label ID="LabelCtitle" runat="server"></asp:Label>
            </div>

            <asp:Label ID="LabelNotice" runat="server" CssClass="notice" Visible="false"></asp:Label>

            <div class="bar">
                <asp:Label ID="LabelCount" runat="server" CssClass="count"></asp:Label>
                <asp:LinkButton ID="LnkRefresh" runat="server" Text="刷新列表" OnClick="LnkRefresh_Click" CssClass="refresh"></asp:LinkButton>
            </div>

            <asp:Label ID="LabelEmpty" runat="server" Text="本节课还没有学生提问。" CssClass="empty" Visible="false"></asp:Label>
            <asp:Repeater ID="RptStuAsk" runat="server" OnItemCommand="RptStuAsk_ItemCommand">
                <ItemTemplate>
                    <div class="ask">
                        <div class="meta">
                            <span class="name"><%# Server.HtmlEncode(Server.UrlDecode(Convert.ToString(Eval("Sqsname")))) %></span>
                            <span class="num"><%# Server.HtmlEncode(Convert.ToString(Eval("Sqsnum"))) %></span>
                            <span class="time"><%# Eval("Sqtime", "{0:MM-dd HH:mm}") %></span>
                            <span class='<%# Convert.ToString(Eval("Sqreply")).Length == 0 ? "st-no" : "st-yes" %>'><%# Convert.ToString(Eval("Sqreply")).Length == 0 ? "未回复" : "已回复" %></span>
                        </div>
                        <div class="content"><%# Server.HtmlEncode(Convert.ToString(Eval("Sqcontent"))) %></div>
                        <asp:TextBox ID="TBReply" runat="server" TextMode="MultiLine" MaxLength="1000" CssClass="reply" Text='<%# Eval("Sqreply") %>'></asp:TextBox>
                        <div>
                            <asp:LinkButton ID="LnkReply" runat="server" CommandName="Reply" CommandArgument='<%# Eval("Sqid") %>' Text="保存回复" CssClass="save"></asp:LinkButton>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>

            <asp:Label ID="LabelMsg" runat="server" CssClass="msg"></asp:Label>
        </div>
    </form>
</body>
</html>
