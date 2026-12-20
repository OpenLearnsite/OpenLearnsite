<%@ Page Title="" Language="C#" MasterPageFile="~/teacher/Teach.master" StylesheetTheme="Teacher" Validaterequest="false" AutoEventWireup="true" CodeFile="markdownedit.aspx.cs" Inherits="teacher_markdownedit" ResponseEncoding="utf-8" %>
<%@ Register TagPrefix="ucGauge" TagName="GaugeSetup" Src="~/teacher/controls/GaugeSetup.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">
    <link href="../css/theme/teacher/admin-form.css" rel="stylesheet" />
    <link href="../js/vendors/wangeditor/style.css" rel="stylesheet" />
    <link rel="stylesheet" href="../js/vendors/vditor/index.css" />

    <div class="admin-form-page pixel-edit-page">
        <div class="admin-form-shell">
            <section class="admin-form-hero">
                <div class="admin-form-hero-content">
                    <div class="admin-form-eyebrow">Edit Markdown Writing</div>
                    <h1 class="admin-form-title">编辑 Markdown 写作</h1>
                    <p class="admin-form-subtitle">修改活动名称、发布状态、评价标准与主题说明，保存后返回课程内容列表。</p>
                </div>
            </section>

            <section class="admin-form-panel">
                <div class="admin-form-toolbar">
                    <div>
                        <h2 class="admin-form-section-title">活动设置</h2>
                        <p class="admin-form-section-desc">活动类型固定为 Markdown 写作，学生端入口保持不变。</p>
                    </div>
                </div>

                <div class="admin-form-grid">
                    <div class="admin-form-field admin-form-field-wide">
                        <label class="admin-form-label" for="<%= Texttitle.ClientID %>">活动名称</label>
                        <asp:TextBox ID="Texttitle" runat="server" SkinID="TextBoxNormal" CssClass="admin-form-input"></asp:TextBox>
                    </div>

                    <div class="admin-form-field">
                        <label class="admin-form-label" for="<%= DDLMgid.ClientID %>">评价标准</label>
                        <asp:DropDownList ID="DDLMgid" runat="server" Font-Size="9pt" Font-Names="Arial" CssClass="admin-form-select"></asp:DropDownList>
                    </div>

                    <div class="admin-form-field">
                        <span class="admin-form-label">发布设置</span>
                        <div class="admin-form-checks">
                            <asp:CheckBox ID="CheckPublish" runat="server" Text="是否发布" Checked="True" />
                        </div>
                    </div>

                    <div class="admin-form-field admin-form-field-wide">
                        <span class="admin-form-label">小组协作</span>
                        <div class="admin-form-checks">
                            <asp:CheckBox ID="CheckGroup" runat="server" Text="小组协作（同组共用一份 Markdown）" />
                        </div>
                    </div>

                    <div class="admin-form-field admin-form-field-wide">
                        <span class="admin-form-label">仅预览模式</span>
                        <div class="admin-form-checks">
                            <asp:CheckBox ID="CheckPreviewOnly" runat="server" Text="仅预览模式（学生进入后固定在全预览模式，仅可在预览区编辑）" />
                        </div>
                    </div>

                    <div class="admin-form-field admin-form-field-wide">
                        <span class="admin-form-label">范例锁定</span>
                        <div class="admin-form-checks">
                            <asp:CheckBox ID="CheckTemplateLock" runat="server" Text="范例锁定（不能修改范例或新增 Markdown 语法，学生只能补充纯文本内容）" />
                        </div>
                    </div>

                    <div class="admin-form-field admin-form-field-wide">
                        <div class="admin-form-type-note">
                            <span class="admin-form-chip" style="background:#e2e8f0;color:#334155;">Markdown写作</span>
                            <div class="admin-form-type-copy">学生端进入 Markdown 编辑器，适合项目说明、过程记录和反思日志。</div>
                        </div>
                    </div>
                </div>

                <ucGauge:GaugeSetup ID="ctlGauge" runat="server" />
            </section>

            <section class="admin-form-panel">
                <div class="admin-form-toolbar">
                    <div>
                        <h2 class="admin-form-section-title">范例（半成品）</h2>
                        <p class="admin-form-section-desc">可选。导入或粘贴一份 Markdown 半成品作为范例：还没有提交过作品的学生进入活动时会自动载入这份内容继续写作；已有作品的学生可点「导入范例」重新载入。小组协作活动会在共享文档为空时自动以范例作为初始内容。</p>
                    </div>
                </div>
                <div class="admin-form-field admin-form-field-wide">
                    <div style="display:flex; flex-wrap:wrap; align-items:center; gap:10px; margin-bottom:8px;">
                        <label class="admin-form-label" for="tplFileInput" style="margin:0;">导入 Markdown 文件</label>
                        <input type="file" id="tplFileInput" accept=".md,.markdown,.txt,text/markdown,text/plain" onchange="importTplFile(this)" />
                        <button type="button" class="admin-form-btn admin-form-btn--secondary" onclick="clearTplFile()">清空范例</button>
                        <span id="tplFileHint" style="font-size:13px; color:#64748b;">支持 .md / .markdown / .txt，单个文件不超过 512KB</span>
                    </div>
                    <asp:TextBox ID="TextTpl" runat="server" TextMode="MultiLine" Rows="12" CssClass="admin-form-input" style="width:100%; font-family:Consolas,Monaco,monospace; line-height:1.6;"></asp:TextBox>
                </div>
            </section>

            <section class="admin-form-list">
                <h2 class="admin-form-section-title">开展方式</h2>
                <p class="admin-form-section-desc">当前活动修改后返回课程内容页，可继续在课程列表中预览或再次编辑。</p>
                <div class="admin-form-list-items">
                    <div class="admin-form-list-item">
                        <strong>学生端实际入口</strong>
                        <span class="admin-form-link-inline">~/student/markdown.aspx?lid=[活动目录编号]</span>
                    </div>
                    <div class="admin-form-list-item">
                        <strong>本页编辑重点</strong>
                        重点维护活动说明、发布状态和评价标准，让学生清楚文档结构、格式要求和输出目标。
                    </div>
                </div>
            </section>

            <section class="admin-form-panel">
                <div class="admin-form-editor-toolbar">
                    <div>
                        <h2 class="admin-form-section-title">主题说明</h2>
                        <p class="admin-form-section-desc">默认使用 Vditor 编辑 Markdown，也支持切换 WangEditor 和 KindEditor，提交前会自动同步内容。</p>
                    </div>
                    <div>
                        <label class="admin-form-label" for="editorSelector">编辑器</label><br />
                        <select id="editorSelector" onchange="switchEditor(this.value)" class="admin-form-editor-select">
                            <option value="vditor" selected>Markdown 编辑器 (Vditor)</option>
                            <option value="wangeditor">富文本编辑器 (WangEditor)</option>
                            <option value="kindeditor">原生编辑器 (KindEditor)</option>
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

                <div class="admin-form-editor-stage">
                    <div id="wangeditor-wrap" style="display:none; width:100%; position:relative; border:1px solid #cbd5e1; z-index:100; margin-bottom:10px; border-radius:14px; overflow:hidden;">
                        <div id="wangeditor-toolbar" style="border-bottom:1px solid #cbd5e1;"></div>
                        <div id="wangeditor-text" style="height:360px;"></div>
                    </div>
                    <div id="vditor-wrap" style="display:none; width:100%; position:relative; margin-bottom:10px;">
                        <div id="vditor-container"></div>
                    </div>
                    <textarea id="mcontent" runat="server"></textarea>
                </div>
            </section>

            <section class="admin-form-feedback">
                <h2 class="admin-form-section-title">处理反馈</h2>
                <p class="admin-form-section-desc">标题或说明为空时将提示并停留在当前页面。</p>
                <asp:Label ID="Labelmsg" runat="server" ForeColor="Red"></asp:Label>
            </section>

            <section class="admin-form-actions">
                <div class="admin-form-action-row">
                    <asp:Button ID="Btnedit" runat="server" Text="保存修改" OnClick="Btnedit_Click" OnClientClick="return syncContent();" CssClass="admin-form-btn admin-form-btn--primary" />
                    <asp:Button ID="BtnCourse" runat="server" Text="返回学案" OnClick="BtnCourse_Click" CssClass="admin-form-btn admin-form-btn--secondary" />
                </div>
            </section>
        </div>
    </div>
    <script type="text/javascript">
        window.__pixeleditConfig = {
            myCid: '<%=myCid() %>',
            mcontentId: '<%= mcontent.ClientID %>',
            defaultEditor: 'vditor'
        };
    </script>
    <script type="text/javascript" src="../js/pixeledit.js"></script>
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
