<%@ Page Title="" Language="C#" MasterPageFile="~/teacher/Teach.master" StylesheetTheme="Teacher" Validaterequest="false" AutoEventWireup="true" CodeFile="missionadd.aspx.cs" Inherits="Teacher_missionadd" ResponseEncoding="utf-8" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">
    <link rel="stylesheet" type="text/css" href="/App_Themes/Teacher/missionadd.css" />

    <div class="content-add-page mission-add-page">
        <div class="content-add-shell is-medium">
            <section class="content-add-hero">
                <div class="content-add-hero-content">
                    <span class="content-add-eyebrow">Add Learning Activity</span>
                    <h1 class="content-add-title">添加学习活动</h1>
                    <p class="content-add-subtitle">保留活动标题、作品类型、提交方式、分组协作、远程图片和评价量规等原有业务逻辑，只重构页面布局与编辑体验。</p>
                </div>
            </section>

            <section class="content-add-panel">
                <h2 class="content-add-section-title">活动设置</h2>
                <p class="content-add-section-desc">以下字段仍沿用当前后台逻辑与提交方式，创建成功后继续返回当前学案页面。</p>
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
                            <asp:CheckBox ID="CheckMicoWorld" runat="server" Text="上次作品" Checked="False" ToolTip="显示上一节课作品，适合项目学习" />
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
                        <p class="content-add-section-desc">支持 KindEditor、WangEditor 和 Vditor 三种编辑方式切换，仍通过原有 `textareaItem` 完成内容提交。</p>
                    </div>
                    <div class="mission-add-toolbar-actions">
                        <label class="content-add-label" for="editorSelector">编辑器选择</label><br />
                        <select id="editorSelector" onchange="switchEditor(this.value)" class="content-add-editor-select">
                            <option value="kindeditor" selected>原生编辑器 (KindEditor)</option>
                            <option value="wangeditor">富文本编辑器 (WangEditor)</option>
                            <option value="vditor">Markdown编辑器 (Vditor)</option>
                        </select>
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
                

                <div class="editor-ai-layout">
                    <div class="editor-container">
                        <div class="content-add-editor-stage mission-add-editor-stage custom-scrollbar">
                            <div id="wangeditor-wrap" style="display:none; width: 100%; position:relative; border: 1px solid #ccc; z-index: 100;">
                                <div id="wangeditor-toolbar" style="border-bottom: 1px solid #ccc;"></div>
                                <div id="wangeditor-text" style="height: 350px;"></div>
                            </div>

                            <div id="vditor-wrap" style="display:none; width: 100%; position:relative; margin-bottom: 10px;">
                                <div id="vditor-container"></div>
                            </div>

                            <textarea name="textareaItem"></textarea>
                            <input type="hidden" id="editorContentPayload" name="editorContentPayload" />
                        </div>
                    </div>
                    
                    <div class="ai-assistant-panel is-collapsed" id="mission-ai-panel" data-collapsible-panel="true">
                        <button type="button" class="ai-panel-toggle" onclick="toggleMissionAIPanel()" aria-expanded="false" aria-controls="mission-ai-panel-content">
                        <div class="ai-panel-header">
                            <span class="ai-panel-icon" aria-hidden="true">
                                <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M12 2a2 2 0 0 1 2 2c-.11.89-.34 2.08-1.52 3.16C11.3 8.24 10.38 9 8 9a2 2 0 0 1-2-2c.11-.89.34-2.08 1.52-3.16C8.7 2.76 9.62 2 12 2Z"></path><path d="M12 10v12"></path><path d="M12 10a2 2 0 0 0-2 2c.11.89.34 2.08 1.52 3.16.89.8 1.81 1.56 4.19 1.56a2 2 0 0 0 2-2c-.11-.89-.34-2.08-1.52-3.16C15.3 10.76 14.38 10 12 10Z"></path></svg>
                            </span>
                            <div class="ai-panel-heading">
                                <strong class="ai-panel-title">AI 教学助手</strong>
                                <p class="ai-panel-desc">围绕教学主题快速生成活动说明、学习目标、示例内容和练习素材。</p>
                            </div>
                            <span class="ai-panel-toggle-indicator" aria-hidden="true">
                                <svg viewBox="0 0 20 20" fill="none" stroke="currentColor" stroke-width="2"><path d="M5 7.5 10 12.5 15 7.5" stroke-linecap="round" stroke-linejoin="round"></path></svg>
                            </span>
                        </div>
                        </button>
                        <div class="ai-panel-collapsible" id="mission-ai-panel-content" hidden="hidden">
                        <div class="ai-panel-body">
                            <div class="ai-panel-tip">
                                <span class="ai-panel-tip-badge">使用建议</span>
                                <p class="ai-panel-tip-text">提示词里尽量写清年级、主题、学习目标、产出形式和练习要求，生成结果会更贴合课堂使用场景。</p>
                            </div>
                            <div class="ai-panel-group">
                                <label class="ai-panel-label" for="ai-prompt">描述您需要的教学内容：</label>
                                <textarea id="ai-prompt" class="ai-prompt-input" placeholder="例如：帮我生成一份关于《Python条件判断》的学案，包含学习目标、示例代码和练习题。"></textarea>
                            </div>
                            <button type="button" id="ai-generate-btn" class="ai-generate-btn" onclick="generateAIContent()">
                                <div id="ai-loading" class="ai-loading-spinner"></div>
                                <span id="ai-btn-text">生成内容</span>
                            </button>
                            <div id="ai-progress-wrap" class="ai-progress-wrap">
                                <div class="ai-progress-header">
                                    <span id="ai-progress-text" class="ai-progress-text">准备生成</span>
                                    <span id="ai-progress-percent" class="ai-progress-percent">0%</span>
                                </div>
                                <div class="ai-progress-track">
                                    <div id="ai-progress-bar" class="ai-progress-bar"></div>
                                </div>
                                <div id="ai-progress-note" class="ai-progress-note">输入提示词后，系统会调用当前默认 AI Provider 生成教学内容。</div>
                            </div>
                            <div class="ai-panel-group">
                                <label class="ai-panel-label" for="ai-result">生成结果：</label>
                                <div id="ai-result" class="ai-result-area"></div>
                            </div>
                        </div>
                        <div class="ai-panel-footer">
                            <button type="button" class="ai-action-btn" onclick="copyAIContent()">复制结果</button>
                            <button type="button" class="ai-action-btn primary" onclick="insertAIContent()">一键插入编辑器</button>
                        </div>
                        </div>
                    </div>
                </div>
                
                
            </section>

            <section class="content-add-actions">
                <asp:Button ID="Btnadd" runat="server" Text="添加活动" OnClick="Btnadd_Click" OnClientClick="return syncContent();" CssClass="content-add-primary" />
                <asp:Button ID="BtnCourse" runat="server" Text="返回学案" OnClick="BtnCourse_Click" CssClass="content-add-secondary" />
            </section>
        </div>
    </div>
    <div id="mission-toast" class="mission-toast" aria-live="polite">
        <span id="mission-toast-icon" class="mission-toast-icon"></span>
        <span id="mission-toast-message" class="mission-toast-message"></span>
    </div>
    <div id="MissionKindEditorModal" class="mission-kindeditor-modal" aria-hidden="true" data-mode="file">
        <div class="mission-kindeditor-modal__dialog" role="dialog" aria-modal="true" aria-labelledby="MissionKindEditorModalTitle">
            <div class="mission-kindeditor-modal__header">
                <div>
                    <h2 id="MissionKindEditorModalTitle" class="mission-kindeditor-modal__title">插入文件</h2>
                    <p id="MissionKindEditorModalDesc" class="mission-kindeditor-modal__desc">上传文件或填写链接后，会直接插入到当前 KindEditor 光标位置。</p>
                </div>
                <button type="button" id="MissionKindEditorModalClose" class="mission-kindeditor-modal__close" aria-label="关闭弹窗">
                    <svg viewBox="0 0 24 24" aria-hidden="true"><path d="M6 6l12 12"></path><path d="M18 6l-12 12"></path></svg>
                </button>
            </div>
            <div class="mission-kindeditor-modal__body">
                <div class="mission-kindeditor-modal__tabs" role="tablist" aria-label="插入类型选择">
                    <button type="button" id="MissionKindEditorFileTab" class="mission-kindeditor-modal__tab is-active" data-mission-kindeditor-tab="file" aria-controls="MissionKindEditorFilePanel" aria-selected="true">插入文件</button>
                    <button type="button" id="MissionKindEditorImageTab" class="mission-kindeditor-modal__tab" data-mission-kindeditor-tab="image" aria-controls="MissionKindEditorImagePanel" aria-selected="false">图片</button>
                    <button type="button" id="MissionKindEditorFlashTab" class="mission-kindeditor-modal__tab" data-mission-kindeditor-tab="flash" aria-controls="MissionKindEditorFlashPanel" aria-selected="false">Flash</button>
                    <button type="button" id="MissionKindEditorVideoTab" class="mission-kindeditor-modal__tab" data-mission-kindeditor-tab="video" aria-controls="MissionKindEditorVideoPanel" aria-selected="false">web视频</button>
                    <button type="button" id="MissionKindEditorFreemindTab" class="mission-kindeditor-modal__tab" data-mission-kindeditor-tab="freemind" aria-controls="MissionKindEditorFreemindPanel" aria-selected="false">思维导图</button>
                </div>
                <div class="mission-kindeditor-modal__content">
                    <section id="MissionKindEditorFilePanel" class="mission-kindeditor-modal__panel is-active" data-mission-kindeditor-panel="file">
                        <div class="mission-kindeditor-modal__grid">
                            <label class="mission-kindeditor-modal__field">
                                <span class="mission-kindeditor-modal__label">文件链接</span>
                                <input type="text" id="MissionKindEditorFileUrl" class="mission-kindeditor-modal__input" placeholder="上传成功后会自动填充，也可直接填写已有链接" />
                            </label>
                            <label class="mission-kindeditor-modal__field">
                                <span class="mission-kindeditor-modal__label">文件说明</span>
                                <input type="text" id="MissionKindEditorFileTitle" class="mission-kindeditor-modal__input" placeholder="默认使用文件名或链接末尾名称" />
                            </label>
                        </div>
                        <div class="mission-kindeditor-modal__upload-row">
                            <label for="MissionKindEditorFileUpload" class="mission-kindeditor-modal__upload-btn">选择文件并上传</label>
                            <input type="file" id="MissionKindEditorFileUpload" class="mission-kindeditor-modal__file-input" />
                            <span id="MissionKindEditorFileStatus" class="mission-kindeditor-modal__status" aria-live="polite">可直接输入已有文件链接，或选择本地文件上传。</span>
                        </div>
                        <div class="mission-kindeditor-modal__preview-card">
                            <span class="mission-kindeditor-modal__preview-label">插入预览</span>
                            <div id="MissionKindEditorFilePreview" class="mission-kindeditor-modal__preview">上传后会在这里显示将要插入编辑器的文件链接。</div>
                        </div>
                    </section>
                    <section id="MissionKindEditorImagePanel" class="mission-kindeditor-modal__panel" data-mission-kindeditor-panel="image" hidden="hidden">
                        <div class="mission-kindeditor-modal__grid">
                            <label class="mission-kindeditor-modal__field mission-kindeditor-modal__field--wide">
                                <span class="mission-kindeditor-modal__label">图片地址</span>
                                <input type="text" id="MissionKindEditorImageUrl" class="mission-kindeditor-modal__input" placeholder="上传成功后会自动填充，也可直接填写已有图片链接" />
                            </label>
                            <label class="mission-kindeditor-modal__field">
                                <span class="mission-kindeditor-modal__label">图片说明</span>
                                <input type="text" id="MissionKindEditorImageTitle" class="mission-kindeditor-modal__input" placeholder="可选，默认使用文件名" />
                            </label>
                            <label class="mission-kindeditor-modal__field">
                                <span class="mission-kindeditor-modal__label">对齐方式</span>
                                <select id="MissionKindEditorImageAlign" class="mission-kindeditor-modal__input">
                                    <option value="">默认方式</option>
                                    <option value="left">左对齐</option>
                                    <option value="right">右对齐</option>
                                </select>
                            </label>
                            <label class="mission-kindeditor-modal__field">
                                <span class="mission-kindeditor-modal__label">图片宽度</span>
                                <input type="text" id="MissionKindEditorImageWidth" class="mission-kindeditor-modal__input" maxlength="4" placeholder="可选，例如 800" />
                            </label>
                            <label class="mission-kindeditor-modal__field">
                                <span class="mission-kindeditor-modal__label">图片高度</span>
                                <input type="text" id="MissionKindEditorImageHeight" class="mission-kindeditor-modal__input" maxlength="4" placeholder="可选，例如 600" />
                            </label>
                        </div>
                        <div class="mission-kindeditor-modal__upload-row">
                            <label for="MissionKindEditorImageUpload" class="mission-kindeditor-modal__upload-btn">选择图片并上传</label>
                            <input type="file" id="MissionKindEditorImageUpload" class="mission-kindeditor-modal__file-input" accept="image/*" />
                            <span id="MissionKindEditorImageStatus" class="mission-kindeditor-modal__status" aria-live="polite">可直接输入已有图片链接，或选择本地图片上传。</span>
                        </div>
                        <div class="mission-kindeditor-modal__preview-card">
                            <span class="mission-kindeditor-modal__preview-label">插入预览</span>
                            <div id="MissionKindEditorImagePreview" class="mission-kindeditor-modal__preview">上传后会在这里显示将要插入编辑器的图片预览。</div>
                        </div>
                    </section>
                    <section id="MissionKindEditorFlashPanel" class="mission-kindeditor-modal__panel" data-mission-kindeditor-panel="flash" hidden="hidden">
                        <div class="mission-kindeditor-modal__grid">
                            <label class="mission-kindeditor-modal__field mission-kindeditor-modal__field--wide">
                                <span class="mission-kindeditor-modal__label">Flash 地址</span>
                                <input type="text" id="MissionKindEditorFlashUrl" class="mission-kindeditor-modal__input" placeholder="上传成功后会自动填充，也可直接填写已有 swf 链接" />
                            </label>
                            <label class="mission-kindeditor-modal__field">
                                <span class="mission-kindeditor-modal__label">显示宽度</span>
                                <input type="text" id="MissionKindEditorFlashWidth" class="mission-kindeditor-modal__input" value="550" maxlength="4" />
                            </label>
                            <label class="mission-kindeditor-modal__field">
                                <span class="mission-kindeditor-modal__label">显示高度</span>
                                <input type="text" id="MissionKindEditorFlashHeight" class="mission-kindeditor-modal__input" value="400" maxlength="4" />
                            </label>
                        </div>
                        <div class="mission-kindeditor-modal__upload-row">
                            <label for="MissionKindEditorFlashUpload" class="mission-kindeditor-modal__upload-btn">选择 Flash 并上传</label>
                            <input type="file" id="MissionKindEditorFlashUpload" class="mission-kindeditor-modal__file-input" accept=".swf" />
                            <span id="MissionKindEditorFlashStatus" class="mission-kindeditor-modal__status" aria-live="polite">可直接输入已有 swf 链接，或上传本地 Flash 文件。</span>
                        </div>
                        <div class="mission-kindeditor-modal__preview-card">
                            <span class="mission-kindeditor-modal__preview-label">插入预览</span>
                            <div id="MissionKindEditorFlashPreview" class="mission-kindeditor-modal__preview">填写 Flash 地址后，会在这里展示将写入编辑器的占位信息。</div>
                        </div>
                    </section>
                    <section id="MissionKindEditorVideoPanel" class="mission-kindeditor-modal__panel" data-mission-kindeditor-panel="video" hidden="hidden">
                        <div class="mission-kindeditor-modal__grid mission-kindeditor-modal__grid--video">
                            <label class="mission-kindeditor-modal__field mission-kindeditor-modal__field--wide">
                                <span class="mission-kindeditor-modal__label">视频地址</span>
                                <input type="text" id="MissionKindEditorVideoUrl" class="mission-kindeditor-modal__input" placeholder="请输入 http:// 或 https:// 开头的视频地址" />
                            </label>
                            <label class="mission-kindeditor-modal__field">
                                <span class="mission-kindeditor-modal__label">显示宽度</span>
                                <input type="text" id="MissionKindEditorVideoWidth" class="mission-kindeditor-modal__input" value="800" maxlength="4" />
                            </label>
                            <label class="mission-kindeditor-modal__field">
                                <span class="mission-kindeditor-modal__label">视频标题</span>
                                <input type="text" id="MissionKindEditorVideoTitle" class="mission-kindeditor-modal__input" placeholder="可选，插入时显示为说明文字" />
                            </label>
                        </div>
                        <label class="mission-kindeditor-modal__checkbox">
                            <input type="checkbox" id="MissionKindEditorVideoHide" checked="checked" />
                            <span>默认折叠视频区域，仅显示展开入口</span>
                        </label>
                        <div class="mission-kindeditor-modal__preview-card">
                            <span class="mission-kindeditor-modal__preview-label">嵌入预览</span>
                            <div id="MissionKindEditorVideoPreview" class="mission-kindeditor-modal__preview">输入视频地址后，会在这里展示将写入编辑器的嵌入片段预览。</div>
                        </div>
                    </section>
                    <section id="MissionKindEditorFreemindPanel" class="mission-kindeditor-modal__panel" data-mission-kindeditor-panel="freemind" hidden="hidden">
                        <div class="mission-kindeditor-modal__grid">
                            <label class="mission-kindeditor-modal__field mission-kindeditor-modal__field--wide">
                                <span class="mission-kindeditor-modal__label">思维导图地址</span>
                                <input type="text" id="MissionKindEditorFreemindUrl" class="mission-kindeditor-modal__input" placeholder="上传成功后会自动填充，也可直接填写已有 FreeMind 文件链接" />
                            </label>
                            <label class="mission-kindeditor-modal__field">
                                <span class="mission-kindeditor-modal__label">显示高度</span>
                                <input type="text" id="MissionKindEditorFreemindHeight" class="mission-kindeditor-modal__input" value="500" maxlength="4" />
                            </label>
                            <div class="mission-kindeditor-modal__field">
                                <span class="mission-kindeditor-modal__label">兼容说明</span>
                                <div class="mission-kindeditor-modal__preview mission-kindeditor-modal__preview--compact">沿用 KindEditor 原有 FreeMind 嵌入方式，继续写入 `visorFreemind.swf` 播放器脚本。</div>
                            </div>
                        </div>
                        <div class="mission-kindeditor-modal__upload-row">
                            <label for="MissionKindEditorFreemindUpload" class="mission-kindeditor-modal__upload-btn">选择思维导图并上传</label>
                            <input type="file" id="MissionKindEditorFreemindUpload" class="mission-kindeditor-modal__file-input" accept=".mm,.xml" />
                            <span id="MissionKindEditorFreemindStatus" class="mission-kindeditor-modal__status" aria-live="polite">可直接输入已有思维导图链接，或上传本地导图文件。</span>
                        </div>
                        <div class="mission-kindeditor-modal__preview-card">
                            <span class="mission-kindeditor-modal__preview-label">插入预览</span>
                            <div id="MissionKindEditorFreemindPreview" class="mission-kindeditor-modal__preview">填写思维导图地址后，会在这里展示将写入编辑器的嵌入信息。</div>
                        </div>
                    </section>
                </div>
            </div>
            <div class="mission-kindeditor-modal__footer">
                <div id="MissionKindEditorModalFootNote" class="mission-kindeditor-modal__footnote">仅影响当前页面的 KindEditor 文件与视频插入，不改动 WangEditor、Vditor 和保存链路。</div>
                <div class="mission-kindeditor-modal__actions">
                    <button type="button" id="MissionKindEditorModalCancel" class="mission-kindeditor-modal__action">取消</button>
                    <button type="button" id="MissionKindEditorModalConfirm" class="mission-kindeditor-modal__action mission-kindeditor-modal__action--primary">确认插入</button>
                </div>
            </div>
        </div>
    </div>
    <script type="text/javascript">
        window.__missionaddConfig = {
            myCid: '<%=myCid() %>'
        };
    </script>
    <script type="text/javascript" src="../js/missionadd.js"></script>
</asp:Content>
