<%@ Page Language="C#" AutoEventWireup="true" CodeFile="coophistory.aspx.cs" Inherits="vibeoffice_coophistory" ResponseEncoding="utf-8" %>
<!doctype html>
<html lang="zh-CN">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>历史版本 - 在线 Office</title>
    <link rel="stylesheet" href="integration/admin.css" />
    <link rel="stylesheet" href="integration/coopview.css" />
    <link rel="stylesheet" href="integration/coophistory.css" />
</head>
<body>
    <form id="form1" runat="server">
    <div class="cv-page ch-page">
        <div class="cv-head">
            <div>
                <h1>历史版本 <span class="cv-sub">在线 Office</span></h1>
                <p class="cv-activity">活动：<%= Server.HtmlEncode(ActivityTitle) %> · <%= Server.HtmlEncode(GroupTitle) %></p>
            </div>
            <div class="cv-actions">
                <a class="adm-btn" href="<%= Server.HtmlEncode(BackUrl) %>">返回观察页</a>
                <a class="adm-btn" href="<%= Server.HtmlEncode(EditUrl) %>">返回编辑活动</a>
                <% if (!string.IsNullOrEmpty(ResetUrl)) { %>
                <a class="adm-btn ch-danger" href="<%= Server.HtmlEncode(ResetUrl) %>"
                   onclick="return confirm('确定重置本组文档吗？会用活动范例（没有范例时表格为空白）生成新版本，当前内容会保留在历史版本中。');">重置为范例/空白</a>
                <% } %>
            </div>
        </div>

        <% if (!string.IsNullOrEmpty(Message)) { %>
        <div class="cv-msg"><%= Server.HtmlEncode(Message) %></div>
        <% } %>

        <% if (!Allowed) { %>
        <div class="cv-msg"><%= Server.HtmlEncode(DenyReason) %></div>
        <% } else { %>
        <p class="ch-tip">每次保存前自动留档，只保留最近 10 版。回滚会把选中的版本复制为新的当前版本（版本号继续增加，历史不会被覆盖）。</p>
        <% if (!HasRows) { %>
        <div class="cv-msg">还没有历史版本：该组保存过文档后才会出现记录。</div>
        <% } else { %>
        <table class="ch-table">
            <thead>
                <tr>
                    <th>版本</th>
                    <th>保存时间</th>
                    <th>保存者</th>
                    <th>位置</th>
                    <th>大小</th>
                    <th>操作</th>
                </tr>
            </thead>
            <tbody>
                <asp:Repeater ID="RepVersions" runat="server">
                    <ItemTemplate>
                        <tr class="<%# Eval("RowClass") %>">
                            <td><%# Eval("VersionText") %></td>
                            <td><%# Eval("Time") %></td>
                            <td><%# Eval("Saver") %></td>
                            <td><%# Eval("Pos") %></td>
                            <td><%# Eval("SizeText") %></td>
                            <td class="ch-ops"><%# Eval("ActionsHtml") %></td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
            </tbody>
        </table>
        <% } %>
        <% } %>
    </div>
    </form>
</body>
</html>
