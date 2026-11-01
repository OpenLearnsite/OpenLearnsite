<%@ Page Title="" Language="C#" MasterPageFile="~/teacher/Teach.master" StylesheetTheme="Teacher" Validaterequest="false" AutoEventWireup="true" CodeFile="newhwedit.aspx.cs" inherits="Teacher_newhwedit" ResponseEncoding="utf-8" %>
<%@ Register TagPrefix="ucGauge" TagName="GaugeSetup" Src="~/teacher/controls/GaugeSetup.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">
<link href="../js/fileupload.css" rel="stylesheet" />
<link href="../js/vendors/wangeditor/style.css" rel="stylesheet" />
<link rel="stylesheet" href="../js/vendors/vditor/index.css" />
<link rel="stylesheet" href="../css/theme/teacher/graphedit.css" />

<div class="content-add-page graph-edit-page">
    <div class="content-add-shell is-medium">
        <section class="content-add-hero">
            <div class="content-add-hero-content">
                <span class="content-add-eyebrow">Edit Hardware Simulation Task</span>
                <h1 class="content-add-title">编辑硬件模拟主题</h1>
                <p class="content-add-subtitle">修改主题、发布状态、示例工程、课堂开关和评价量规。</p>
            </div>
        </section>

        <section class="content-add-panel">
            <h2 class="content-add-section-title">基础设置</h2>
            <div class="content-add-grid">
                <div class="content-add-field content-add-field-wide">
                    <label class="content-add-label" for="<%= Texttitle.ClientID %>">硬件模拟主题</label>
                    <asp:TextBox ID="Texttitle" runat="server" SkinID="TextBoxNormal" Width="300px" CssClass="content-add-input"></asp:TextBox>
                </div>

                <div class="content-add-field">
                    <span class="content-add-label">发布设置</span>
                    <div class="content-add-checks">
                        <asp:CheckBox ID="CheckPublish" runat="server" Text="是否发布" Checked="True" />
                    </div>
                </div>

                <div class="content-add-field">
                    <label class="content-add-label" for="<%= HlExample.ClientID %>">示例工程</label>
                    <asp:HyperLink ID="HlExample" runat="server" Target="_blank" CssClass="content-add-secondary">查看示例</asp:HyperLink>
                </div>

                <div class="content-add-field content-add-field-wide">
                    <label class="content-add-label" for="<%= Fupload.ClientID %>">上传新实例</label>
                    <div class="ls-upload" data-accept=".mxml,.xml" data-label="点击或拖拽上传示例工程" data-hint="支持 mxml / xml">
                        <asp:FileUpload ID="Fupload" runat="server" />
                    </div>
                </div>

                <div class="content-add-field">
                    <label class="content-add-label" for="<%= DDLMgid.ClientID %>">评价标准</label>
                    <asp:DropDownList ID="DDLMgid" runat="server" Font-Size="9pt" Width="160px" Font-Names="Arial" CssClass="content-add-select"></asp:DropDownList>
                </div>

                <div class="content-add-field">
                    <span class="content-add-label">课堂开关</span>
                    <div class="content-add-checks">
                        <asp:CheckBox ID="CheckShare" runat="server" Text="允许学生互看作品" />
                        <asp:CheckBox ID="CheckShow" runat="server" Text="允许大屏展示" />
                    </div>
                </div>
            </div>

            <ucGauge:GaugeSetup ID="ctlGauge" runat="server" />
        </section>

        <section class="content-add-editor">
            <h2 class="content-add-section-title">任务说明</h2>
            <div class="graph-edit-editor-wrap">
                <p class="content-add-section-desc" style="margin:0;">支持 KindEditor、WangEditor 和 Vditor 三种编辑方式切换。</p>
                <div>
                    <label class="content-add-label" for="editorSelector">编辑器选择</label><br />
                    <select id="editorSelector" onchange="switchEditor(this.value)" class="graph-edit-editor-select">
                        <option value="kindeditor" selected>KindEditor</option>
                        <option value="wangeditor">WangEditor</option>
                        <option value="vditor">Vditor</option>
                    </select>
                </div>
            </div>

            <script charset="utf-8" src="../kindeditor/kindeditor-min.js"></script>
            <script charset="utf-8" src="../kindeditor/lang/zh_CN.js"></script>
            <script src="../js/vendors/vditor/index.min.js"></script>
            <script src="../js/vendors/wangeditor/index.js"></script>
            <script src="../teacher/editor-upload-helper.js" type="text/javascript"></script>
            <link rel="stylesheet" href="../css/theme/teacher/editor-upload-modal.css" />
            <script src="../teacher/editor-upload-modal.js" type="text/javascript"></script>

            <div class="content-add-editor-stage graph-edit-editor-stage custom-scrollbar">
                <div id="wangeditor-wrap" style="display:none; width:100%; position:relative; border:1px solid #ccc; z-index:100;">
                    <div id="wangeditor-toolbar" style="border-bottom:1px solid #ccc;"></div>
                    <div id="wangeditor-text" style="height:360px;"></div>
                </div>
                <div id="vditor-wrap" style="display:none; width:100%; position:relative; margin-bottom:10px;">
                    <div id="vditor-container"></div>
                </div>
                <textarea id="mcontent" runat="server"></textarea>
            </div>
        </section>

        <% if (!string.IsNullOrEmpty(Labelmsg.Text)) { %>
        <section class="content-add-feedback">
            <h2 class="content-add-section-title">处理反馈</h2>
            <asp:Label ID="Labelmsg" runat="server"></asp:Label>
        </section>
        <% } %>

        <section class="content-add-actions">
            <asp:Button ID="Btnedit" runat="server" Text="修改主题" OnClick="Btnedit_Click" OnClientClick="return syncContent();" CssClass="content-add-primary" />
            <asp:Button ID="BtnCourse" runat="server" Text="返回学案" OnClick="BtnCourse_Click" CssClass="content-add-secondary" />
        </section>
    </div>
</div>

<script src="../js/fileupload.js"></script>
<script type="text/javascript">
    window.__grapheditConfig = {
        myCid: '<%=myCid() %>',
        mcontentId: '<%= mcontent.ClientID %>'
    };
</script>
<script type="text/javascript" src="../js/graphedit.js"></script>
</asp:Content>
