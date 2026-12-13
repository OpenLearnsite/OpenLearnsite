<%@ Page Title="" Language="C#" MasterPageFile="~/teacher/Teach.master" StylesheetTheme="Teacher"  Validaterequest="false"  AutoEventWireup="true" CodeFile="softedit.aspx.cs" Inherits="Teacher_softedit" ResponseEncoding="utf-8" %>

<asp:Content ID="Content2" ContentPlaceHolderID="head" Runat="Server">
    <link href="../css/theme/teacher/admin-form.css" rel="stylesheet" />
    <link href="../js/fileupload.css" rel="stylesheet" />
    <link href="../js/vendors/wangeditor/style.css" rel="stylesheet" />
    <link rel="stylesheet" href="../js/vendors/vditor/index.css" />
    <style>
        .softedit-container {
            padding: 20px;
            display: flex;
            flex-direction: column;
            gap: 20px;
        }
        .softedit-card {
            background: #fff;
            border: 1px solid #e2e8f0;
            border-radius: 12px;
            padding: 20px;
            box-shadow: 0 4px 12px rgba(15, 23, 42, 0.04);
        }
        .softedit-card__title {
            font-size: 16px;
            font-weight: 700;
            color: #0f172a;
            margin: 0 0 16px;
            padding-bottom: 12px;
            border-bottom: 1px solid #e2e8f0;
        }
        .softedit-form {
            display: flex;
            flex-wrap: wrap;
            gap: 16px;
            align-items: center;
        }
        .softedit-field {
            display: flex;
            align-items: center;
            gap: 8px;
        }
        .softedit-field label {
            font-size: 14px;
            font-weight: 600;
            color: #475569;
            white-space: nowrap;
        }
        .softedit-field input[type="text"] {
            padding: 8px 12px;
            border: 1px solid #cbd5e1;
            border-radius: 8px;
            font-size: 14px;
            width: 200px;
        }
        .softedit-field input[type="text"]:focus {
            outline: none;
            border-color: #60a5fa;
            box-shadow: 0 0 0 3px rgba(96, 165, 250, 0.15);
        }
        .softedit-field select {
            padding: 8px 12px;
            border: 1px solid #cbd5e1;
            border-radius: 8px;
            font-size: 14px;
            background: #fff;
        }
        .softedit-field input[type="checkbox"] {
            width: 16px;
            height: 16px;
            accent-color: #4f46e5;
        }
        .softedit-field .ls-upload {
            border: 2px dashed #cbd5e1;
            border-radius: 8px;
            padding: 20px;
            text-align: center;
            cursor: pointer;
            transition: all 0.2s;
        }
        .softedit-field .ls-upload:hover {
            border-color: #60a5fa;
            background: #f8fafc;
        }
        .softedit-msg {
            display: block;
            margin-top: 12px;
            padding: 8px 12px;
            border-radius: 6px;
            font-size: 13px;
        }
        .softedit-editor-header {
            display: flex;
            align-items: center;
            gap: 12px;
            margin-bottom: 12px;
            flex-wrap: wrap;
        }
        .softedit-editor-header label {
            font-size: 14px;
            font-weight: 700;
            color: #334155;
        }
        .softedit-editor-header select {
            min-height: 36px;
            padding: 0 28px 0 10px;
            border: 1px solid #cbd5e1;
            border-radius: 8px;
            background: #fff;
            color: #0f172a;
            font-size: 14px;
        }
        .softedit-textarea {
            width: 100% !important;
            min-height: 350px;
            padding: 12px;
            border: 1px solid #cbd5e1;
            border-radius: 8px;
            font-size: 14px;
            line-height: 1.6;
            resize: vertical;
            box-sizing: border-box;
        }
        .softedit-editor-wrap {
            width: 100% !important;
            position: relative;
            border: 1px solid #ccc;
            z-index: 100;
            margin-bottom: 10px;
            box-sizing: border-box;
        }
        .softedit-editor-wrap #wangeditor-toolbar {
            border-bottom: 1px solid #ccc;
        }
        .softedit-actions {
            display: flex;
            gap: 12px;
            justify-content: center;
            padding-top: 16px;
        }
        @media (max-width: 768px) {
            .softedit-form { flex-direction: column; align-items: flex-start; }
            .softedit-field { width: 100%; }
            .softedit-field input[type="text"] { width: 100%; flex: 1; }
        }
    </style>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">
  <div class="softedit-container">
    <div class="softedit-card">
        <h3 class="softedit-card__title">基本设置</h3>
        <div class="softedit-form">
            <div class="softedit-field">
                <label>资源名称：</label>
                <asp:TextBox ID="Texttitle" runat="server" SkinID="TextBoxNormal"></asp:TextBox>
            </div>
            <div class="softedit-field">
                <label>资源分类：</label>
                <asp:DropDownList ID="ddlcategory" runat="server"></asp:DropDownList>
            </div>
            <div class="softedit-field">
                <label>资源属性：</label>
                <asp:DropDownList ID="DDLclass" runat="server">
                    <asp:ListItem Selected="True">教程</asp:ListItem>
                    <asp:ListItem>微课</asp:ListItem>
                    <asp:ListItem>资料</asp:ListItem>
                    <asp:ListItem>软件</asp:ListItem>
                    <asp:ListItem>游戏</asp:ListItem>
                    <asp:ListItem>课程</asp:ListItem>
                    <asp:ListItem>外链</asp:ListItem>
                </asp:DropDownList>
            </div>
            <div class="softedit-field">
                <label>评分方式：</label>
                <asp:DropDownList ID="DDLscoreType" runat="server">
                    <asp:ListItem Value="original">原学分制</asp:ListItem>
                    <asp:ListItem Value="comprehensive">综合评分制</asp:ListItem>
                </asp:DropDownList>
            </div>
            <div class="softedit-field">
                <label>学分限制：</label>
                <asp:DropDownList ID="DDLopen" runat="server">
                    <asp:ListItem Value="10">A</asp:ListItem>
                    <asp:ListItem Value="8">B</asp:ListItem>
                    <asp:ListItem Value="6">C</asp:ListItem>
                    <asp:ListItem Value="4">D</asp:ListItem>
                    <asp:ListItem Value="2">E</asp:ListItem>
                </asp:DropDownList>
            </div>
            <div class="softedit-field">
                <label>综合得分：</label>
                <asp:TextBox ID="TXTscore" runat="server" Width="50px" Text="60" ToolTip="学生综合得分达到此值才能访问资源（0-100分）"></asp:TextBox>
            </div>
            <div class="softedit-field">
                <asp:CheckBox ID="CheckBoxFhide" runat="server" Text="隐藏" />
            </div>
            <div class="softedit-field">
                <asp:CheckBox ID="CheckBoxFhid" runat="server" Text="共享" />
            </div>
            <div class="softedit-field">
                <asp:CheckBox ID="CheckBoxFfree" runat="server" Text="免学分下载" ToolTip="开启后学生下载此资源不扣除学分" style="accent-color: #059669;" />
            </div>
        </div>
    </div>
    <div class="softedit-card">
        <h3 class="softedit-card__title">内容编辑</h3>
        <div class="softedit-editor-header">
            <label>编辑器：</label>
            <select id="editorSelector" onchange="switchEditor(this.value)">
                <option value="kindeditor" selected>KindEditor</option>
                <option value="wangeditor">WangEditor</option>
                <option value="vditor">Vditor</option>
            </select>
        </div>
           <script charset="utf-8" src="../kindeditor/kindeditor-min.js"></script>
		<script charset="utf-8" src="../kindeditor/lang/zh_CN.js"></script>
		<script src="../js/vendors/vditor/index.min.js"></script>
		<script src="../js/vendors/wangeditor/index.js"></script>
		<script src="../teacher/editor-upload-helper.js" type="text/javascript"></script>
		
    <div id="wangeditor-wrap" class="softedit-editor-wrap" style="display:none;">
        <div id="wangeditor-toolbar"></div>
        <div id="wangeditor-text" style="height:300px;"></div>
    </div>
    <div id="vditor-wrap" class="softedit-editor-wrap" style="display:none;">
        <div id="vditor-container"></div>
    </div>
		<script>
		    var editor;
            var cid= '-1';
            var ty="Soft";
            var upjs= '../kindeditor/aspnet/upload_json.aspx?cid='+cid+'&ty='+ty;
            var fmjs='../kindeditor/aspnet/file_manager_json.aspx?cid='+cid+'&ty='+ty;
		    KindEditor.ready(function (K) {
                editor = K.create('textarea[name="ctl00$Content$mcontent"]', {
		            resizeType: 1,
		            newlineTag: "br",
		            width: '100%',
		            minWidth: '100%',
		            uploadJson : upjs,
				fileManagerJson : fmjs,
				allowFileManager: true,
				filterMode: false
		        });
		    });
		</script>
<textarea id="mcontent" runat="server" class="softedit-textarea"></textarea>
    </div>
    <div class="softedit-card">
        <h3 class="softedit-card__title">文件上传</h3>
        <asp:Label ID="LabelFhit" runat="server" Visible="False"></asp:Label>
        <asp:Label ID="LabelFfiletype" runat="server" Visible="False"></asp:Label>
        <div class="softedit-field" style="margin-bottom: 12px;">
            <label>原上传资源：</label>
            <asp:LinkButton ID="Linkold" runat="server" onclick="Linkold_Click"></asp:LinkButton>
        </div>
        <div class="softedit-field">
            <label>更新资源：</label>
            <div class="ls-upload" data-label="点击或拖拽上传资源文件" data-hint="可上传任意类型文件">
                <asp:FileUpload ID="FUsoft" runat="server" />
            </div>
        </div>
        <asp:Label ID="Labelmsg" runat="server" CssClass="softedit-msg"></asp:Label>
    </div>
    <div class="softedit-actions">
        <asp:Button ID="Btnedit" runat="server" Text="保存修改" OnClick="Btnedit_Click" OnClientClick="return syncContent();"
            CssClass="admin-form-btn admin-form-btn--primary" />
        <asp:Button ID="Btnreturn" runat="server" Text="返回列表" OnClick="Btnreturn_Click"
            CssClass="admin-form-btn admin-form-btn--secondary" />
    </div>
  </div>
    <script src="../js/fileupload.js"></script>
    <script type="text/javascript">
        window.__softeditConfig = {
            mcontentId: '<%= mcontent.ClientID %>'
        };
    </script>
    <link rel="stylesheet" type="text/css" href="../css/theme/teacher/editor-upload-modal.css" />
    <script src="../teacher/editor-upload-modal.js" type="text/javascript"></script>
    <script type="text/javascript" src="../js/softedit.js"></script>
</asp:Content>
