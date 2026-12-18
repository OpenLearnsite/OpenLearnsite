<%@ Page Language="C#" AutoEventWireup="true" CodeFile="activityadd.aspx.cs" Inherits="vibeoffice_activityadd" ValidateRequest="false" ResponseEncoding="utf-8" %>
<!doctype html>
<html lang="zh-CN">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>新增在线 Office 活动</title>
    <link rel="stylesheet" href="integration/admin.css" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="adm-page">
            <div class="adm-head">
                <h1>新增在线 Office 活动</h1>
                <p>学生在学案里直接打开文字、表格或演示文稿编辑器，保存后自动计入「学习汇总」。</p>
            </div>

            <asp:Label ID="LabelMsg" runat="server" CssClass="adm-msg" Visible="false"></asp:Label>

            <div class="adm-field">
                <label for="<%= TextTitle.ClientID %>">活动标题</label>
                <asp:TextBox ID="TextTitle" runat="server" CssClass="adm-input" MaxLength="60"></asp:TextBox>
                <p class="adm-tip">会显示在学案的活动列表里，例如「在线文档：我的观察日记」。</p>
            </div>

            <div class="adm-field">
                <label for="<%= DDLApp.ClientID %>">编辑器类型</label>
                <asp:DropDownList ID="DDLApp" runat="server" CssClass="adm-input">
                    <asp:ListItem Value="quire" Selected="True">文字处理（Word 文档）</asp:ListItem>
                    <asp:ListItem Value="ledger">电子表格（Excel 工作簿）</asp:ListItem>
                    <asp:ListItem Value="lectern">演示文稿（PPT 演示）</asp:ListItem>
                </asp:DropDownList>
                <p class="adm-tip">每个活动只对应一种编辑器，学生保存的文件格式随之确定。</p>
            </div>

            <div class="adm-field">
                <label for="<%= TextContent.ClientID %>">活动说明</label>
                <asp:TextBox ID="TextContent" runat="server" CssClass="adm-input adm-textarea" TextMode="MultiLine" Rows="8"></asp:TextBox>
                <p class="adm-tip">学生在编辑器右上角点「活动说明」可以看到这些要求。</p>
            </div>

            <div class="adm-field adm-inline">
                <asp:CheckBox ID="CheckPublish" runat="server" Text="创建后立即发布给学生" Checked="true" />
            </div>

            <div class="adm-actions">
                <asp:Button ID="BtnSave" runat="server" Text="创建活动" CssClass="adm-btn adm-btn-primary" OnClick="BtnSave_Click" />
                <asp:HyperLink ID="LinkCancel" runat="server" CssClass="adm-btn" NavigateUrl="~/teacher/courseshow.aspx">返回学案</asp:HyperLink>
            </div>
        </div>
    </form>
</body>
</html>
