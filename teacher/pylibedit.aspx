<%@ Page Title="" Language="C#" MasterPageFile="~/teacher/Teach.master" StylesheetTheme="Teacher" Validaterequest="false" AutoEventWireup="true" CodeFile="pylibedit.aspx.cs" inherits="Teacher_pylibedit" ResponseEncoding="utf-8" %>
<%@ Register TagPrefix="ucGauge" TagName="GaugeSetup" Src="~/teacher/controls/GaugeSetup.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">
    <link href="../js/fileupload.css" rel="stylesheet" />
    <link href="../js/vendors/wangeditor/style.css" rel="stylesheet" />
    <link rel="stylesheet" href="../js/vendors/vditor/index.css" />
    <link href="../css/theme/teacher/pythonadd.css" rel="stylesheet" />
    <link href="../css/theme/teacher/pythonedit.css" rel="stylesheet" />
    <style type="text/css">
        .pylib-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(220px, 1fr)); gap: 10px 18px; margin-top: 8px; }
        .pylib-grid .pylib-cell { display: flex; align-items: center; gap: 6px; font-size: 13px; color: #334155; }
        .pylib-grid input[type="checkbox"] { width: 16px; height: 16px; }
        .pylib-hint { color: #64748b; font-size: 12px; margin: 4px 0 0; }
        .pylib-current { margin-left: 10px; font-size: 12px; color: #0f766e; }
    </style>

    <div class="content-add-page python-edit-page">
        <div class="content-add-shell is-medium">
            <section class="content-add-hero">
                <div class="content-add-hero-content">
                    <span class="content-add-eyebrow">Edit Python Libraries</span>
                    <h1 class="content-add-title">编辑 Python 常用库活动</h1>
                    <p class="content-add-subtitle">修改活动说明、量规与要加载的库；学生端会按这里的勾选自动预加载。</p>
                </div>
            </section>

            <section class="content-add-panel">
                <h2 class="content-add-section-title">基础设置</h2>
                <div class="content-add-grid">
                    <div class="content-add-field content-add-field-wide">
                        <label class="content-add-label" for="<%= Texttitle.ClientID %>">活动主题</label>
                        <asp:TextBox ID="Texttitle" runat="server" Width="260px" CssClass="content-add-input" MaxLength="50"></asp:TextBox>
                    </div>

                    <div class="content-add-field">
                        <label class="content-add-label" for="<%= DDLMgid.ClientID %>">评价标准</label>
                        <asp:DropDownList ID="DDLMgid" runat="server" CssClass="content-add-select"></asp:DropDownList>
                    </div>

                    <div class="content-add-field">
                        <span class="content-add-label">发布</span>
                        <div class="content-add-static">
                            <asp:CheckBox ID="CheckPublish" runat="server" Text="发布到学案" />
                        </div>
                    </div>

                    <div class="content-add-field content-add-field-wide">
                        <label class="content-add-label" for="<%= Fupload.ClientID %>">替换起始代码（可选）</label>
                        <div class="ls-upload" data-accept=".py" data-label="点击或拖拽上传新的 .py 起始代码" data-hint="不上传则保留当前代码；上传后学生打开活动会看到新代码">
                            <asp:FileUpload ID="Fupload" runat="server" />
                        </div>
                        <asp:HyperLink ID="HlExample" runat="server" Target="_blank" CssClass="pylib-current">当前起始代码</asp:HyperLink>
                    </div>

                    <div class="content-add-field content-add-field-wide">
                        <span class="content-add-label">要加载的库</span>
                        <p class="pylib-hint">已勾选当前活动加载的库；可增删，保存后学生端按新的选择预加载。</p>
                        <div class="pylib-grid">
                            <asp:PlaceHolder ID="PhLibs" runat="server"></asp:PlaceHolder>
                        </div>
                        <asp:Label ID="LabelLibMsg" runat="server" ForeColor="#b45309"></asp:Label>
                    </div>
                </div>

                <ucGauge:GaugeSetup ID="ctlGauge" runat="server" />
            </section>

            <section class="content-add-editor">
                <h2 class="content-add-section-title">编程说明</h2>
                <div class="python-edit-editor-wrap">
                    <p class="content-add-section-desc" style="margin:0;">支持 KindEditor、WangEditor 和 Vditor 三种编辑方式切换。</p>
                    <div>
                        <label class="content-add-label" for="editorSelector">编辑器选择</label><br />
                        <select id="editorSelector" onchange="switchEditor(this.value)" class="python-edit-editor-select">
                            <option value="kindeditor" selected>原生编辑器 (KindEditor)</option>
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

                <div class="content-add-editor-stage python-edit-editor-stage custom-scrollbar">
                    <div id="wangeditor-wrap" style="display:none; width:100%; position:relative; border:1px solid #ccc; z-index:100;">
                        <div id="wangeditor-toolbar" style="border-bottom:1px solid #ccc;"></div>
                        <div id="wangeditor-text" style="height:350px;"></div>
                    </div>
                    <div id="vditor-wrap" style="display:none; width:100%; position:relative; margin-bottom:10px;">
                        <div id="vditor-container"></div>
                    </div>
                    <textarea id="mcontent" runat="server"></textarea>
                </div>
            </section>

            <section class="content-add-feedback">
                <h2 class="content-add-section-title">处理反馈</h2>
                <asp:Label ID="Labelmsg" runat="server"></asp:Label>
            </section>

            <section class="content-add-actions">
                <asp:Button ID="Btnedit" runat="server" Text="保存修改" OnClick="Btnedit_Click" OnClientClick="return syncContent();" CssClass="content-add-primary" />
                <asp:Button ID="BtnCourse" runat="server" Text="返回学案" OnClick="BtnCourse_Click" CssClass="content-add-secondary" />
            </section>
        </div>
    </div>

    <script src="../js/fileupload.js"></script>
    <link rel="stylesheet" type="text/css" href="../css/theme/teacher/editor-upload-modal.css" />
    <script src="../teacher/editor-upload-modal.js" type="text/javascript"></script>
    <script type="text/javascript">
        window.__pythoneditConfig = {
            myCid: '<%=myCid() %>',
            mcontentId: '<%= mcontent.ClientID %>'
        };
    </script>
    <script type="text/javascript" src="../js/pythonedit.js"></script>
</asp:Content>
