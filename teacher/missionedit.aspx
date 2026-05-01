<%@ Page Title="" Language="C#" MasterPageFile="~/teacher/Teach.master" StylesheetTheme="Teacher" Validaterequest="false" AutoEventWireup="true" CodeFile="missionedit.aspx.cs" Inherits="Teacher_missionedit" ResponseEncoding="utf-8" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">
    <link href="../App_Themes/Teacher/course-content-add.css" rel="stylesheet" />
    <link href="../App_Themes/Teacher/missionedit.css" rel="stylesheet" />

    <div class="content-add-page mission-add-page missionedit-page">
        <div class="content-add-shell is-medium">
            <section class="content-add-hero">
                <div class="content-add-hero-content">
                    <span class="content-add-eyebrow">Edit Learning Activity</span>
                    <h1 class="content-add-title">编辑学习活动</h1>
                    <p class="content-add-subtitle">保持现有活动标题、提交方式、分组协作、远程图片和评价量规逻辑不变，同时兼容 KindEditor、WangEditor 和 Vditor 的稳定保存。</p>
                </div>
            </section>

            <section class="content-add-panel">
                <h2 class="content-add-section-title">活动设置</h2>
                <p class="content-add-section-desc">修改后将更新当前活动内容，并返回活动详情页查看效果。</p>
                <div class="content-add-grid">
                    <div class="content-add-field content-add-field-title">
                        <label class="content-add-label" for="<%= Texttitle.ClientID %>">活动名称</label>
                        <asp:TextBox ID="Texttitle" runat="server" SkinID="TextBoxNormal" CssClass="content-add-input"></asp:TextBox>
                    </div>

                    <div class="content-add-field content-add-field-type">
                        <label class="content-add-label" for="<%= DDLmfiletype.ClientID %>">作品类型</label>
                        <asp:DropDownList ID="DDLmfiletype" runat="server" Font-Names="Arial" CssClass="content-add-select content-add-select-worktype"></asp:DropDownList>
                    </div>

                    <div class="content-add-field content-add-field-rubric">
                        <label class="content-add-label" for="<%= DDLMgid.ClientID %>">评价标准</label>
                        <asp:DropDownList ID="DDLMgid" runat="server" Font-Size="9pt" Font-Names="Arial" CssClass="content-add-select"></asp:DropDownList>
                    </div>

                    <div class="content-add-field content-add-field-options">
                        <span class="content-add-label">活动选项</span>
                        <div class="content-add-checks">
                            <asp:CheckBox ID="CheckUpload" runat="server" Text="是否提交" Checked="True" />
                            <asp:CheckBox ID="CheckPublish" runat="server" Text="是否发布" Checked="True" />
                            <asp:CheckBox ID="CheckGroup" runat="server" Text="小组合作" />
                            <asp:CheckBox ID="CheckRemote" runat="server" Text="远程图片" ToolTip="自动下载远程图片，有时失效！" />
                            <asp:CheckBox ID="CheckMicoWorld" runat="server" Text="上次作品" Checked="False" ToolTip="显示上一节课作品提供下载，适合项目学习连续制作" />
                        </div>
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
                <p class="content-add-section-desc">如果标题或活动说明为空，将在这里显示明确提示。</p>
                <asp:Label ID="Labelmsg" runat="server" CssClass="missionedit-message"></asp:Label>
            </section>

            <section class="content-add-actions">
                <asp:Button ID="Btnedit" runat="server" Text="修改活动" OnClick="Btnedit_Click" OnClientClick="return syncContent();" CssClass="content-add-primary" />
                <asp:Button ID="BtnCourse" runat="server" Text="返回学案" OnClick="BtnCourse_Click" CssClass="content-add-secondary" />
            </section>
        </div>
    </div>
    <script type="text/javascript">
        window.__missioneditConfig = {
            myCid: '<%=myCid() %>',
            mcontentId: '<%= mcontent.ClientID %>'
        };
    </script>
    <script type="text/javascript" src="../js/missionedit.js"></script>
    <script type="text/javascript">
        (function () {
            var form = document.forms[0];
            if (form && !form.getAttribute('data-missionedit-sync-bound')) {
                form.setAttribute('data-missionedit-sync-bound', '1');
                form.addEventListener('submit', function () {
                    if (typeof syncContent === 'function') {
                        syncContent();
                    }
                });
            }
        })();
    </script>
    <div id="MissionEditKindEditorModal" class="missionedit-kindeditor-modal" aria-hidden="true" data-mode="image">
        <div class="missionedit-kindeditor-modal__dialog" role="dialog" aria-modal="true" aria-labelledby="MissionEditKindEditorModalTitle">
            <div class="missionedit-kindeditor-modal__header">
                <div>
                    <h2 id="MissionEditKindEditorModalTitle" class="missionedit-kindeditor-modal__title">插入图片</h2>
                    <p id="MissionEditKindEditorModalDesc" class="missionedit-kindeditor-modal__desc">上传图片或填写链接后，会把图片节点插入当前 KindEditor 光标位置。</p>
                </div>
                <button type="button" id="MissionEditKindEditorModalClose" class="missionedit-kindeditor-modal__close" aria-label="关闭弹窗">
                    <svg viewBox="0 0 24 24" aria-hidden="true"><path d="M6 6l12 12"></path><path d="M18 6l-12 12"></path></svg>
                </button>
            </div>
            <div class="missionedit-kindeditor-modal__body">
                <section id="MissionEditKindEditorImagePanel" class="missionedit-kindeditor-modal__panel is-active" data-missionedit-kindeditor-panel="image">
                    <div class="missionedit-kindeditor-modal__grid">
                        <label class="missionedit-kindeditor-modal__field missionedit-kindeditor-modal__field--wide">
                            <span class="missionedit-kindeditor-modal__label">图片地址</span>
                            <input type="text" id="MissionEditKindEditorImageUrl" class="missionedit-kindeditor-modal__input" placeholder="上传成功后会自动填充，也可直接填写已有图片链接" />
                        </label>
                        <label class="missionedit-kindeditor-modal__field">
                            <span class="missionedit-kindeditor-modal__label">图片说明</span>
                            <input type="text" id="MissionEditKindEditorImageTitle" class="missionedit-kindeditor-modal__input" placeholder="可选，默认使用文件名" />
                        </label>
                        <label class="missionedit-kindeditor-modal__field">
                            <span class="missionedit-kindeditor-modal__label">对齐方式</span>
                            <select id="MissionEditKindEditorImageAlign" class="missionedit-kindeditor-modal__input">
                                <option value="">默认方式</option>
                                <option value="left">左对齐</option>
                                <option value="right">右对齐</option>
                            </select>
                        </label>
                        <label class="missionedit-kindeditor-modal__field">
                            <span class="missionedit-kindeditor-modal__label">图片宽度</span>
                            <input type="text" id="MissionEditKindEditorImageWidth" class="missionedit-kindeditor-modal__input" maxlength="4" placeholder="可选，例如 800" />
                        </label>
                        <label class="missionedit-kindeditor-modal__field">
                            <span class="missionedit-kindeditor-modal__label">图片高度</span>
                            <input type="text" id="MissionEditKindEditorImageHeight" class="missionedit-kindeditor-modal__input" maxlength="4" placeholder="可选，例如 600" />
                        </label>
                    </div>
                    <div class="missionedit-kindeditor-modal__upload-row">
                        <label for="MissionEditKindEditorImageUpload" class="missionedit-kindeditor-modal__upload-btn">选择图片并上传</label>
                        <input type="file" id="MissionEditKindEditorImageUpload" class="missionedit-kindeditor-modal__file-input" accept="image/*" />
                        <span id="MissionEditKindEditorImageStatus" class="missionedit-kindeditor-modal__status" aria-live="polite">可直接输入已有图片链接，或选择本地图片上传。</span>
                    </div>
                    <div class="missionedit-kindeditor-modal__preview-card">
                        <span class="missionedit-kindeditor-modal__preview-label">插入预览</span>
                        <div id="MissionEditKindEditorImagePreview" class="missionedit-kindeditor-modal__preview">上传后会在这里显示将要插入编辑器的图片预览。</div>
                    </div>
                </section>
                <section id="MissionEditKindEditorVideoPanel" class="missionedit-kindeditor-modal__panel" data-missionedit-kindeditor-panel="video" hidden="hidden">
                    <div class="missionedit-kindeditor-modal__grid missionedit-kindeditor-modal__grid--video">
                        <label class="missionedit-kindeditor-modal__field missionedit-kindeditor-modal__field--wide">
                            <span class="missionedit-kindeditor-modal__label">视频地址</span>
                            <input type="text" id="MissionEditKindEditorVideoUrl" class="missionedit-kindeditor-modal__input" placeholder="请输入 http:// 或 https:// 开头的 mp4/flv/f4v/m3u8 地址" />
                        </label>
                        <label class="missionedit-kindeditor-modal__field">
                            <span class="missionedit-kindeditor-modal__label">显示宽度</span>
                            <input type="text" id="MissionEditKindEditorVideoWidth" class="missionedit-kindeditor-modal__input" value="800" maxlength="4" />
                        </label>
                        <label class="missionedit-kindeditor-modal__field">
                            <span class="missionedit-kindeditor-modal__label">标题</span>
                            <input type="text" id="MissionEditKindEditorVideoTitle" class="missionedit-kindeditor-modal__input" placeholder="默认显示 web视频" />
                        </label>
                        <label class="missionedit-kindeditor-modal__checkbox">
                            <input type="checkbox" id="MissionEditKindEditorVideoHide" />
                            <span>默认折叠视频区域</span>
                        </label>
                    </div>
                    <div class="missionedit-kindeditor-modal__preview-card missionedit-kindeditor-modal__preview-card--compact">
                        <span class="missionedit-kindeditor-modal__preview-label">嵌入预览</span>
                        <div id="MissionEditKindEditorVideoPreview" class="missionedit-kindeditor-modal__preview">输入视频地址后，会在这里展示将写入编辑器的嵌入片段预览。</div>
                    </div>
                </section>
            </div>
            <div class="missionedit-kindeditor-modal__footer">
                <p id="MissionEditKindEditorModalFootNote" class="missionedit-kindeditor-modal__footnote">图片模式继续复用现有 KindEditor 上传后端 upload_json.aspx 的 dir=image 契约。</p>
                <div class="missionedit-kindeditor-modal__actions">
                    <button type="button" id="MissionEditKindEditorModalCancel" class="missionedit-kindeditor-modal__action">取消</button>
                    <button type="button" id="MissionEditKindEditorModalConfirm" class="missionedit-kindeditor-modal__action missionedit-kindeditor-modal__action--primary">确认插入图片</button>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
