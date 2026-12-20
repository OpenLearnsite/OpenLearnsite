<%@ Page Language="C#" MasterPageFile="~/teacher/Teach.master" StylesheetTheme="Teacher" Validaterequest="false" AutoEventWireup="true" CodeFile="markdownadd.aspx.cs" Inherits="teacher_markdownadd" ResponseEncoding="utf-8" %>
<%@ Register TagPrefix="ucGauge" TagName="GaugeSetup" Src="~/teacher/controls/GaugeSetup.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">
    <link href="../css/theme/teacher/htmladd.css" rel="stylesheet" />
    <link href="../js/vendors/wangeditor/style.css" rel="stylesheet" />
    <link rel="stylesheet" href="../js/vendors/vditor/index.css" />

    <div class="content-add-page html-add-page">
        <div class="content-add-shell is-medium">
            <section class="content-add-hero">
                <div class="content-add-hero-content">
                    <span class="content-add-eyebrow">Add Markdown Writing</span>
                    <h1 class="content-add-title">添加 Markdown 写作</h1>
                    <p class="content-add-subtitle">添加一个 Markdown 写作活动，学生端进入 Markdown 编辑器完成文档</p>
                </div>
            </section>

            <section class="content-add-panel">
                <h2 class="content-add-section-title">基础设置</h2>
                <p class="content-add-section-desc"></p>
                <div class="content-add-grid">
                    <div class="content-add-field content-add-field-wide">
                        <label class="content-add-label" for="<%= Texttitle.ClientID %>">主题名称</label>
                        <asp:TextBox ID="Texttitle" runat="server" SkinID="TextBoxNormal" Width="100%" CssClass="content-add-input"></asp:TextBox>
                    </div>

                    <div class="content-add-field">
                        <label class="content-add-label" for="<%= DDLMgid.ClientID %>">评价标准</label>
                        <asp:DropDownList ID="DDLMgid" runat="server" CssClass="content-add-select"></asp:DropDownList>
                    </div>

                    <div class="content-add-field content-add-field-publish">
                        <span class="content-add-label">发布设置</span>
                        <div class="content-add-checks">
                            <asp:CheckBox ID="CheckPublish" runat="server" Text="是否发布" Checked="True" />
                        </div>
                    </div>

                    <div class="content-add-field content-add-field-wide">
                        <span class="content-add-label">小组协作</span>
                        <div class="content-add-checks">
                            <asp:CheckBox ID="CheckGroup" runat="server" Text="小组协作（同组共用一份 Markdown）" />
                        </div>
                    </div>

                    <div class="content-add-field content-add-field-wide">
                        <span class="content-add-label">仅预览模式</span>
                        <div class="content-add-checks">
                            <asp:CheckBox ID="CheckPreviewOnly" runat="server" Text="仅预览模式（学生进入后固定在全预览模式，仅可在预览区编辑）" />
                        </div>
                    </div>

                    <div class="content-add-field content-add-field-wide">
                        <span class="content-add-label">范例锁定</span>
                        <div class="content-add-checks">
                            <asp:CheckBox ID="CheckTemplateLock" runat="server" Text="范例锁定（不能修改范例或新增 Markdown 语法，学生只能补充纯文本内容）" />
                        </div>
                    </div>
                </div>

                <ucGauge:GaugeSetup ID="ctlGauge" runat="server" />
            </section>

            <section class="content-add-panel">
                <h2 class="content-add-section-title">范例（半成品）</h2>
                <p class="content-add-section-desc">可选。导入或粘贴一份 Markdown 半成品作为范例：还没有提交过作品的学生进入活动时会自动载入这份内容继续写作；已有作品的学生可点「导入范例」重新载入。小组协作活动会在共享文档为空时自动以范例作为初始内容。</p>
                <div class="content-add-field content-add-field-wide">
                    <div style="display:flex; flex-wrap:wrap; align-items:center; gap:10px; margin-bottom:8px;">
                        <label class="content-add-label" for="tplFileInput" style="margin:0;">导入 Markdown 文件</label>
                        <input type="file" id="tplFileInput" accept=".md,.markdown,.txt,text/markdown,text/plain" onchange="importTplFile(this)" />
                        <button type="button" class="content-add-secondary" onclick="clearTplFile()">清空范例</button>
                        <span id="tplFileHint" style="font-size:13px; color:#64748b;">支持 .md / .markdown / .txt，单个文件不超过 512KB</span>
                    </div>
                    <asp:TextBox ID="TextTpl" runat="server" TextMode="MultiLine" Rows="12" CssClass="content-add-input" style="width:100%; font-family:Consolas,Monaco,monospace; line-height:1.6;"></asp:TextBox>
                </div>
            </section>

            <section class="content-add-editor">
                <div class="html-add-editor-header">
                    <h2 class="content-add-section-title">主题说明</h2>
                    <div class="html-add-editor-selector">
                        <label class="content-add-label" for="editorSelector">编辑器</label>
                        <select id="editorSelector" onchange="switchEditor(this.value)" class="html-add-editor-select">
                            <option value="vditor" selected>Markdown 编辑器 (Vditor)</option>
                            <option value="wangeditor">富文本编辑器 (WangEditor)</option>
                            <option value="kindeditor">原生编辑器 (KindEditor)</option>
                        </select>
                    </div>
                </div>
                <p class="content-add-section-desc">默认使用 Vditor 编辑 Markdown，也支持切换 WangEditor 和 KindEditor。</p>
                <script charset="utf-8" src="../kindeditor/kindeditor-min.js"></script>
                <script charset="utf-8" src="../kindeditor/lang/zh_CN.js"></script>
                <script src="../js/vendors/vditor/index.min.js"></script>
                <script src="../js/vendors/wangeditor/index.js"></script>
                <script src="../teacher/editor-upload-helper.js" type="text/javascript"></script>
                <link rel="stylesheet" href="../css/theme/teacher/editor-upload-modal.css" />
                <script src="../teacher/editor-upload-modal.js" type="text/javascript"></script>

                <div class="content-add-editor-stage html-add-editor-stage custom-scrollbar">
                    <div id="wangeditor-wrap" style="display: none; width: 100%; position: relative; border: 1px solid #e2e8f0; border-radius: 0.5rem; z-index: 100;">
                        <div id="wangeditor-toolbar" style="border-bottom: 1px solid #e2e8f0"></div>
                        <div id="wangeditor-text" style="height: 350px"></div>
                    </div>
                    <div id="vditor-wrap" style="display: none; width: 100%; position: relative; margin-bottom: 10px;">
                        <div id="vditor-container"></div>
                    </div>
                    <textarea name="textareaItem"></textarea>
                </div>
            </section>

            <section class="content-add-feedback">
                <h2 class="content-add-section-title">处理反馈</h2>
                <p class="content-add-section-desc">主题或说明为空时，将提示并停留在当前页面。</p>
                <asp:Label ID="Labelmsg" runat="server" ForeColor="Red"></asp:Label>
            </section>

            <section class="content-add-actions">
                <asp:Button ID="Btnadd" runat="server" Text="添加主题" OnClick="Btnadd_Click" OnClientClick="return syncContent();" CssClass="content-add-primary" />
                <asp:Button ID="BtnCourse" runat="server" Text="返回学案" OnClick="BtnCourse_Click" CssClass="content-add-secondary" />
            </section>
        </div>
    </div>
    <script type="text/javascript">
        window.__pixeladdConfig = {
            myCid: '<%=myCid() %>',
            defaultEditor: 'vditor'
        };
    </script>
    <script type="text/javascript" src="../js/pixeladd.js"></script>
    <script type="text/javascript">
        function importTplFile(input) {
            var file = input && input.files ? input.files[0] : null;
            if (!file) return;
            if (!/\.(md|markdown|txt)$/i.test(file.name)) {
                alert('请选择 .md / .markdown / .txt 格式的范例文件');
                input.value = '';
                return;
            }
            if (file.size > 512 * 1024) {
                alert('范例文件不能超过 512KB');
                input.value = '';
                return;
            }
            var target = document.getElementById('<%=TextTpl.ClientID %>');
            var hint = document.getElementById('tplFileHint');
            var reader = new FileReader();
            reader.onload = function () {
                var text = String(reader.result || '').replace(/^\uFEFF/, '');
                if (target) target.value = text;
                if (hint) hint.textContent = '已导入：' + file.name + '（' + Math.max(1, Math.round(text.length / 1024)) + ' KB 文本）';
            };
            reader.onerror = function () {
                alert('读取范例文件失败，请重试或直接粘贴内容');
            };
            reader.readAsText(file, 'UTF-8');
        }
        function clearTplFile() {
            var target = document.getElementById('<%=TextTpl.ClientID %>');
            var input = document.getElementById('tplFileInput');
            var hint = document.getElementById('tplFileHint');
            if (target) target.value = '';
            if (input) input.value = '';
            if (hint) hint.textContent = '已清空范例';
        }
    </script>
</asp:Content>
