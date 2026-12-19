<%@ Page Language="C#" AutoEventWireup="true" CodeFile="activityedit.aspx.cs" Inherits="vibeoffice_activityedit" ValidateRequest="false" ResponseEncoding="utf-8" %>
<!doctype html>
<html lang="zh-CN">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>编辑在线 Office 活动</title>
    <link rel="stylesheet" href="integration/admin.css" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="adm-page">
            <div class="adm-head">
                <h1>编辑在线 Office 活动</h1>
                <p>修改标题、编辑器类型、界面主题、范例文件与活动说明；已保存的学生文档不会被删除。</p>
            </div>

            <asp:Label ID="LabelMsg" runat="server" CssClass="adm-msg" Visible="false"></asp:Label>

            <div class="adm-field">
                <label for="<%= TextTitle.ClientID %>">活动标题</label>
                <asp:TextBox ID="TextTitle" runat="server" CssClass="adm-input" MaxLength="60"></asp:TextBox>
            </div>

            <div class="adm-field">
                <label for="<%= DDLApp.ClientID %>">编辑器类型</label>
                <asp:DropDownList ID="DDLApp" runat="server" CssClass="adm-input">
                    <asp:ListItem Value="quire">文字处理（Word 文档）</asp:ListItem>
                    <asp:ListItem Value="ledger">电子表格（Excel 工作簿）</asp:ListItem>
                    <asp:ListItem Value="lectern">演示文稿（PPT 演示）</asp:ListItem>
                </asp:DropDownList>
                <p class="adm-tip">切换类型后学生打开的是新类型，旧类型下保存的文档不会自动迁移。</p>
            </div>

            <div class="adm-field">
                <label for="<%= DDLTheme.ClientID %>">界面主题</label>
                <asp:DropDownList ID="DDLTheme" runat="server" CssClass="adm-input">
                    <asp:ListItem Value="classic">经典</asp:ListItem>
                    <asp:ListItem Value="paper">纸张</asp:ListItem>
                    <asp:ListItem Value="paper2016">纸张 2016</asp:ListItem>
                </asp:DropDownList>
                <p class="adm-tip">只影响编辑器界面外观，不影响文档内容与保存结果。</p>
            </div>

            <div class="adm-field">
                <asp:CheckBox ID="CheckCoop" runat="server" Text="协作文档（小组共用一份）" />
                <p class="adm-tip">开启后同组学生共用一份文档。需要已按班级分组，未分组学生无法进入；关闭后恢复每人一份文档，已有个人文件不会删除。</p>
            </div>

            <div class="adm-field">
                <label for="<%= FileTpl.ClientID %>">范例文件</label>
                <asp:FileUpload ID="FileTpl" runat="server" CssClass="adm-input" />
                <p class="adm-tip">学生第一次进入时先看到这个文件；点「重新载入」也会恢复到它。格式需与编辑器类型一致。</p>
                <asp:Label ID="LabelTpl" runat="server" CssClass="adm-tip"></asp:Label>
                <div class="adm-actions">
                    <asp:Button ID="BtnTpl" runat="server" Text="上传 / 替换范例" CssClass="adm-btn" OnClick="BtnTpl_Click" />
                </div>
            </div>

            <div class="adm-field">
                <label for="<%= TextContent.ClientID %>">活动说明</label>
                <asp:TextBox ID="TextContent" runat="server" CssClass="adm-input adm-textarea" TextMode="MultiLine" Rows="8"></asp:TextBox>
            </div>

            <div class="adm-field adm-inline">
                <asp:CheckBox ID="CheckPublish" runat="server" Text="发布给学生" />
            </div>

            <div class="adm-actions">
                <asp:Button ID="BtnSave" runat="server" Text="保存修改" CssClass="adm-btn adm-btn-primary" OnClick="BtnSave_Click" />
                <asp:HyperLink ID="LinkCoopView" runat="server" CssClass="adm-btn" Target="_blank" Visible="false">查看全班协作情况</asp:HyperLink>
                <asp:HyperLink ID="LinkCancel" runat="server" CssClass="adm-btn" NavigateUrl="~/teacher/courseshow.aspx">返回学案</asp:HyperLink>
            </div>
        </div>
    </form>
</body>
</html>
