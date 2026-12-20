<%@ Page Title="" Language="C#" MasterPageFile="~/teacher/Teach.master" StylesheetTheme="Teacher" Validaterequest="false" AutoEventWireup="true" CodeFile="activityedit.aspx.cs" Inherits="vibeoffice_activityedit" ResponseEncoding="utf-8" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">
    <link href="../css/theme/teacher/course-content-add.css" rel="stylesheet" />
    <link href="../css/theme/teacher/missionedit.css" rel="stylesheet" />
    <style type="text/css">
        .vibeoffice-edit-hint {
            margin: 0;
            font-size: 0.8rem;
            line-height: 1.55;
            color: #64748b;
        }
        .vibeoffice-upload-row {
            display: flex;
            flex-wrap: wrap;
            align-items: center;
            gap: 0.75rem;
        }
        .vibeoffice-upload-row input[type="file"] {
            flex: 1 1 18rem;
            min-width: 0;
            padding: 0.55rem 0.7rem;
            border: 1px dashed #c7d2fe;
            border-radius: 0.85rem;
            background: #f8faff;
            color: #334155;
            font-size: 0.86rem;
        }
        .vibeoffice-upload-btn {
            min-height: 2.35rem;
            padding: 0 1rem;
            border: 1px solid #c7d2fe;
            border-radius: 0.8rem;
            background: #eef2ff;
            color: #3730a3;
            font-size: 0.86rem;
            font-weight: 700;
            cursor: pointer;
        }
        .vibeoffice-upload-btn:hover {
            background: #e0e7ff;
        }
        .vibeoffice-tpl-label {
            display: block;
            font-size: 0.82rem;
            line-height: 1.6;
            color: #475569;
        }
        .vibeoffice-lock-check > span {
            display: flex;
            align-items: flex-start;
            gap: 0.45rem;
        }
        .vibeoffice-lock-check input {
            margin-top: 0.25rem;
        }
        .vibeoffice-lock-check label {
            font-weight: 600;
            color: #334155;
            line-height: 1.6;
            cursor: pointer;
        }
    </style>

    <div class="content-add-page mission-add-page missionedit-page">
        <div class="content-add-shell is-medium">
            <section class="content-add-hero">
                <div class="content-add-hero-content">
                    <span class="content-add-eyebrow">Edit Online Office Activity</span>
                    <h1 class="content-add-title">编辑在线 Office 活动</h1>
                    <p class="content-add-subtitle">修改标题、编辑器类型、界面主题、范例文件与活动说明；已保存的学生文档不会被删除。</p>
                </div>
            </section>

            <section class="content-add-panel">
                <h2 class="content-add-section-title">活动设置</h2>
                <p class="content-add-section-desc">修改后将更新当前活动内容，并返回学案页面查看效果。</p>
                <div class="content-add-grid">
                    <div class="content-add-field content-add-field-title">
                        <label class="content-add-label" for="<%= TextTitle.ClientID %>">活动标题</label>
                        <asp:TextBox ID="TextTitle" runat="server" CssClass="content-add-input" MaxLength="60"></asp:TextBox>
                    </div>

                    <div class="content-add-field content-add-field-type">
                        <label class="content-add-label" for="<%= DDLApp.ClientID %>">编辑器类型</label>
                        <asp:DropDownList ID="DDLApp" runat="server" CssClass="content-add-select content-add-select-worktype">
                            <asp:ListItem Value="quire">文字处理（Word 文档）</asp:ListItem>
                            <asp:ListItem Value="ledger">电子表格（Excel 工作簿）</asp:ListItem>
                            <asp:ListItem Value="lectern">演示文稿（PPT 演示）</asp:ListItem>
                        </asp:DropDownList>
                        <p class="vibeoffice-edit-hint">切换类型后学生打开的是新类型，旧类型下保存的文档不会自动迁移。</p>
                    </div>

                    <div class="content-add-field content-add-field-rubric">
                        <label class="content-add-label" for="<%= DDLTheme.ClientID %>">界面主题</label>
                        <asp:DropDownList ID="DDLTheme" runat="server" CssClass="content-add-select">
                            <asp:ListItem Value="classic">经典</asp:ListItem>
                            <asp:ListItem Value="paper">纸张</asp:ListItem>
                            <asp:ListItem Value="paper2016">纸张 2016</asp:ListItem>
                        </asp:DropDownList>
                        <p class="vibeoffice-edit-hint">只影响编辑器界面外观，不影响文档内容与保存结果。</p>
                    </div>

                    <div class="content-add-field content-add-field-options">
                        <span class="content-add-label">活动选项</span>
                        <div class="content-add-checks">
                            <asp:CheckBox ID="CheckPublish" runat="server" Text="发布给学生" />
                            <asp:CheckBox ID="CheckCoop" runat="server" Text="协作文档（小组共用一份）" />
                        </div>
                        <p class="vibeoffice-edit-hint">协作文档开启后同组学生共用一份文档，需要已按班级分组；关闭后恢复每人一份文档，已有个人文件不会删除。</p>
                    </div>

                    <div class="content-add-field content-add-field-wide">
                        <span class="content-add-label">范例文件</span>
                        <div class="vibeoffice-upload-row">
                            <asp:FileUpload ID="FileTpl" runat="server" />
                            <asp:Button ID="BtnTpl" runat="server" Text="上传 / 替换范例" CssClass="vibeoffice-upload-btn" OnClick="BtnTpl_Click" />
                        </div>
                        <p class="vibeoffice-edit-hint">学生第一次进入时先看到这个文件；点「重新载入」也会恢复到它。格式需与编辑器类型一致。</p>
                        <asp:Label ID="LabelTpl" runat="server" CssClass="vibeoffice-tpl-label"></asp:Label>
                    </div>

                    <div class="content-add-field content-add-field-wide">
                        <div class="vibeoffice-lock-check">
                            <asp:CheckBox ID="CheckTplLock" runat="server" Text="范例锁定（学生只能在 Word 范例中补充文本，不能修改范例或其他内容与格式）" />
                        </div>
                        <p class="vibeoffice-edit-hint">仅对文字处理（Word 文档）生效，开启前请先上传范例文件；开启后学生只能添加纯文本，不能删除或覆盖范例、不能改格式、不能新增段落/表格/图片等，保存后仍保持锁定。若范例中的部分文字设置了颜色底纹（Word 高亮或字符底纹，如黄色填空位），学生只能在有底纹的位置补充文本；范例没有设置底纹时，可在正文和表格单元格里任意补充。</p>
                    </div>
                </div>
            </section>

            <section class="content-add-editor">
                <link href="../js/vendors/wangeditor/style.css" rel="stylesheet">
                <link rel="stylesheet" href="../js/vendors/vditor/index.css" />
                <script src="../js/vendors/vditor/index.min.js"></script>
                <script src="../js/vendors/wangeditor/index.js"></script>

                <div class="content-add-editor-toolbar">
                    <div>
                        <h2 class="content-add-section-title">活动说明</h2>
                        <p class="content-add-section-desc">支持 KindEditor、WangEditor 和 Vditor 三种编辑方式切换，保存时会自动同步当前编辑器内容。</p>
                        <p class="content-add-section-desc" style="color:#dc2626;font-weight:700;">若某些按钮点击后页面卡住，可以按F12开发者工具，出现后或关闭后可以正常使用，具体问题还在解决。</p>
                    </div>
                    <div class="mission-add-toolbar-actions">
                        <label class="content-add-label" for="editorSelector">编辑器选择</label><br />
                        <select id="editorSelector" onchange="switchEditor(this.value)" class="content-add-editor-select">
                            <option value="kindeditor" selected>原生编辑器 (KindEditor)</option>
                            <option value="wangeditor">富文本编辑器 (WangEditor)</option>
                            <option value="vditor">Markdown编辑器 (Vditor)</option>
                        </select>
                        <div class="missionedit-import-controls">
                            <span class="missionedit-import-label">Markdown 导入</span>
                            <label class="missionedit-import-button" for="markdownImportInput">导入 Markdown 文档</label>
                            <input type="file" id="markdownImportInput" class="missionedit-import-input" accept=".md,text/markdown,text/plain,.markdown" />
                            <p class="missionedit-import-note">导入前会明确提示：会整体覆盖当前活动说明内容。仅确认后才会切换到 Vditor 并覆盖正文。</p>
                        </div>
                        <div id="vditorPasteControls" class="mission-add-paste-controls" style="display:none;">
                            <span class="mission-add-paste-label">Vditor 粘贴</span>
                            <label class="mission-add-paste-option"><input type="radio" name="vditorPasteMode" value="keep" checked="checked" /> 保持原样</label>
                            <label class="mission-add-paste-option"><input type="radio" name="vditorPasteMode" value="plain" /> 清理格式</label>
                            <button type="button" class="mission-add-paste-btn" onclick="pastePlainTextToVditor()">粘贴纯文本</button>
                        </div>
                    </div>
                </div>

                <script charset="utf-8" src="../kindeditor/kindeditor-min.js"></script>
                <script charset="utf-8" src="../kindeditor/lang/zh_CN.js"></script>
                <script src="../teacher/editor-upload-helper.js" type="text/javascript"></script>

                <div class="missionedit-editor-wrap">
                    <div class="content-add-editor-stage mission-add-editor-stage custom-scrollbar">
                        <div id="wangeditor-wrap" style="display:none; width: 100%; position:relative; border: 1px solid #ccc; z-index: 100;">
                            <div id="wangeditor-toolbar" style="border-bottom: 1px solid #ccc;"></div>
                            <div id="wangeditor-text" style="height: 350px;"></div>
                        </div>

                        <div id="vditor-wrap" style="display:none; width: 100%; position:relative; margin-bottom: 10px;">
                            <div id="vditor-container"></div>
                        </div>

                        <textarea id="mcontent" runat="server" style="width: 100%; height:550px; box-sizing:border-box;"></textarea>
                        <input type="hidden" id="editorContentPayload" name="editorContentPayload" />
                        <input type="hidden" id="editorSyncSource" name="editorSyncSource" />
                        <input type="hidden" id="editorSyncLength" name="editorSyncLength" />
                    </div>
                </div>
            </section>

            <section id="FeedbackSection" runat="server" class="content-add-feedback" visible="false">
                <h2 class="content-add-section-title">保存反馈</h2>
                <p class="content-add-section-desc">如果标题、范例或活动说明校验未通过，将在这里显示明确提示。</p>
                <asp:Label ID="LabelMsg" runat="server" CssClass="missionedit-message"></asp:Label>
            </section>

            <section class="content-add-actions">
                <asp:Button ID="BtnSave" runat="server" Text="保存修改" OnClick="BtnSave_Click" OnClientClick="return syncContent();" CssClass="content-add-primary" />
                <asp:HyperLink ID="LinkCoopView" runat="server" CssClass="content-add-secondary" Target="_blank" Visible="false" style="display:inline-flex;align-items:center;justify-content:center;text-decoration:none;">查看全班协作情况</asp:HyperLink>
                <asp:HyperLink ID="LinkCancel" runat="server" CssClass="content-add-secondary" NavigateUrl="~/teacher/courseshow.aspx" style="display:inline-flex;align-items:center;justify-content:center;text-decoration:none;">返回学案</asp:HyperLink>
            </section>
        </div>
    </div>

    <script type="text/javascript">
        window.__missioneditConfig = {
            myCid: '<%=myCid() %>',
            mcontentId: '<%= mcontent.ClientID %>'
        };
    </script>
    <link href="../css/theme/teacher/editor-upload-modal.css" rel="stylesheet" />
    <script type="text/javascript" src="../teacher/editor-upload-modal.js"></script>
    <script type="text/javascript" src="../js/missionedit.js?v=20261220"></script>
</asp:Content>
