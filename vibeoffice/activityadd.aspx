<%@ Page Title="" Language="C#" MasterPageFile="~/teacher/Teach.master" StylesheetTheme="Teacher" Validaterequest="false" AutoEventWireup="true" CodeFile="activityadd.aspx.cs" Inherits="vibeoffice_activityadd" ResponseEncoding="utf-8" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">
    <link href="../css/theme/teacher/course-content-add.css" rel="stylesheet" />
    <link rel="stylesheet" type="text/css" href="/css/theme/teacher/missionadd.css" />
    <style type="text/css">
        .vibeoffice-add-msg {
            display: block;
            margin-bottom: 1.25rem;
            padding: 0.85rem 1rem;
            border: 1px solid #fecaca;
            border-radius: 0.95rem;
            background: #fef2f2;
            color: #b91c1c;
            font-size: 0.92rem;
            font-weight: 600;
        }
        .vibeoffice-add-hint {
            margin: 0;
            font-size: 0.8rem;
            line-height: 1.5;
            color: #64748b;
        }
    </style>

    <div class="content-add-page mission-add-page">
        <div class="content-add-shell is-medium">
            <section class="content-add-hero">
                <div class="content-add-hero-content">
                    <span class="content-add-eyebrow">Add Online Office Activity</span>
                    <h1 class="content-add-title">添加在线 Office 活动</h1>
                    <p class="content-add-subtitle">学生在学案里直接打开文字、表格或演示文稿编辑器，保存后自动计入「学习汇总」。</p>
                </div>
            </section>

            <asp:Label ID="LabelMsg" runat="server" CssClass="vibeoffice-add-msg" Visible="false"></asp:Label>

            <section class="content-add-panel">
                <h2 class="content-add-section-title">活动设置</h2>
                <p class="content-add-section-desc">创建成功后继续返回当前学案页面。</p>
                <div class="content-add-grid">
                    <div class="content-add-field content-add-field-title">
                        <label class="content-add-label" for="<%= TextTitle.ClientID %>">活动标题</label>
                        <asp:TextBox ID="TextTitle" runat="server" CssClass="content-add-input" MaxLength="60"></asp:TextBox>
                        <p class="vibeoffice-add-hint">会显示在学案的活动列表里，例如「在线文档：我的观察日记」。</p>
                    </div>

                    <div class="content-add-field content-add-field-type">
                        <label class="content-add-label" for="<%= DDLApp.ClientID %>">编辑器类型</label>
                        <asp:DropDownList ID="DDLApp" runat="server" CssClass="content-add-select content-add-select-worktype">
                            <asp:ListItem Value="quire" Selected="True">文字处理（Word 文档）</asp:ListItem>
                            <asp:ListItem Value="ledger">电子表格（Excel 工作簿）</asp:ListItem>
                            <asp:ListItem Value="lectern">演示文稿（PPT 演示）</asp:ListItem>
                        </asp:DropDownList>
                        <p class="vibeoffice-add-hint">每个活动只对应一种编辑器，学生保存的文件格式随之确定。</p>
                    </div>

                    <div class="content-add-field content-add-field-rubric">
                        <label class="content-add-label">活动选项</label>
                        <div class="content-add-checks">
                            <asp:CheckBox ID="CheckPublish" runat="server" Text="创建后立即发布给学生" Checked="true" />
                        </div>
                        <p class="vibeoffice-add-hint">取消发布后，活动会先保存为草稿，学生端暂不可见。</p>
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
                        <p class="content-add-section-desc">支持 KindEditor、WangEditor 和 Vditor 三种编辑方式切换。</p>
                        <p class="content-add-section-desc" style="color:#dc2626;font-weight:700;">若某些按钮点击后页面卡住，可以按F12开发者工具，出现后或关闭后可以正常使用，具体问题还在解决。</p>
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

                            <textarea name="textareaItem"><%= System.Web.HttpUtility.HtmlEncode(InitialContent) %></textarea>
                            <input type="hidden" id="editorContentPayload" name="editorContentPayload" />
                            <asp:TextBox ID="TextContent" runat="server" TextMode="MultiLine" style="display:none;"></asp:TextBox>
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
                <asp:Button ID="BtnSave" runat="server" Text="创建活动" OnClick="BtnSave_Click" OnClientClick="return syncContent();" CssClass="content-add-primary" />
                <asp:HyperLink ID="LinkCancel" runat="server" CssClass="content-add-secondary" NavigateUrl="~/teacher/courseshow.aspx" style="display:inline-flex;align-items:center;justify-content:center;text-decoration:none;">返回学案</asp:HyperLink>
            </section>
        </div>
    </div>

    <div id="mission-toast" class="mission-toast" aria-live="polite">
        <span id="mission-toast-icon" class="mission-toast-icon"></span>
        <span id="mission-toast-message" class="mission-toast-message"></span>
    </div>
    <link rel="stylesheet" type="text/css" href="../css/theme/teacher/editor-upload-modal.css" />
    <script src="../teacher/editor-upload-modal.js" type="text/javascript"></script>

    <script type="text/javascript">
        window.__missionaddConfig = {
            myCid: '<%=myCid() %>',
            aiUrl: '<%= ResolveUrl("~/teacher/aiprovider_api.ashx") %>'
        };
    </script>
    <script type="text/javascript" src="../js/missionadd.js"></script>
</asp:Content>
