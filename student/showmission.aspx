<%@ Page Title="" Language="C#" MasterPageFile="~/student/Scm.master" AutoEventWireup="true"  StylesheetTheme="Student"  CodeFile="showmission.aspx.cs" Inherits="Student_showmission" ResponseEncoding="utf-8" %>
<%@ Register TagPrefix="ucGaugePanel" TagName="GaugePanel" Src="~/student/controls/GaugePanel.ascx" %>

<asp:Content ID="ContentHead" ContentPlaceHolderID="HeadContent" Runat="Server">
<link rel="stylesheet" href="../js/vendors/vditor/index.css" />
<link rel="stylesheet" href="../js/vendors/reveal/dist/reveal.css" />
<link rel="stylesheet" href="../js/vendors/reveal/dist/theme/white.css" />
<link rel="stylesheet" href="../js/vendors/highlight/github.min.css" />
<link rel="stylesheet" href="../css/theme/teacher/content-show-markdown.css" />
<link rel="stylesheet" type="text/css" href="../css/theme/student/showmission.css" />
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="Cpcm" Runat="Server">
<script src="../markdown/lib/marked.min.js"></script>
<script src="../webform/highlight.min.js"></script>
<div class="prog-wrap">
<link href="../kindeditor/themes/me/me.css" rel="stylesheet" type="text/css" />
<script charset="utf-8" src="../kindeditor/kindeditor-min.js"></script>
<script charset="utf-8" src="../kindeditor/lang/zh_CN.js"></script>
<div id="showcontent" class="prog-grid">

    <!-- Main Mission Content -->
    <div class="prog-card" style="background:linear-gradient(160deg,#fff 0%,#f0f7ff 100%);">
        <div class="prog-card__body">
            <div class="course-node-head" style="text-align:center;padding:20px 20px 24px;border-bottom:1px solid #e2e8f0;margin:-14px -20px 16px; border-radius:0.75rem 0.75rem 0 0;">
                <asp:Label ID="LabelMtitle" runat="server" CssClass="course-node-title text-2xl sm:text-3xl font-extrabold text-slate-800 tracking-tight"></asp:Label>
            </div>
            <div class="hidden" style="display:none;">
                <asp:Label ID="LabelSnum" runat="server" Visible="False"></asp:Label>
                <asp:CheckBox ID="CkMupload" runat="server" Enabled="false" Visible="False" />
                <asp:CheckBox ID="CkMgroup" runat="server" Enabled="false" Visible="False" />
                <asp:Label ID="LabelMid" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="LabelUploadType" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="LabelMcid" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="LabelMsort" runat="server" Visible="False"></asp:Label>
                <asp:Label ID="LabelLid" runat="server" Visible="False"></asp:Label>
                <asp:HiddenField ID="HiddenMissionRaw" runat="server" />
            </div>
            <asp:Panel ID="PanelComposedRuntime" runat="server" Visible="False">
                <div class="prog-subpanel" style="margin-bottom:16px;background:#f8fafc;border:1px solid #dbeafe;">
                    <div class="prog-subpanel-title">整课进度</div>
                    <div class="prog-guide-copy"><asp:Literal ID="LiteralComposedRuntime" runat="server"></asp:Literal></div>
                </div>
            </asp:Panel>
            <asp:Panel ID="PanelActivityGuide" runat="server" Visible="False">
                <div class="prog-subpanel" style="margin-bottom:16px;background:#eff6ff;border:1px solid #bfdbfe;">
                    <div class="prog-subpanel-title">学习建议</div>
                    <div class="prog-guide-copy"><asp:Literal ID="LiteralActivityGuideNotice" runat="server"></asp:Literal></div>
                </div>
                <div class="prog-subpanel" style="margin-bottom:16px;background:#f8fbff;border:1px solid #dbeafe;">
                    <div class="prog-subpanel-title">学习目标</div>
                    <div class="prog-guide-copy"><asp:Literal ID="LiteralActivityGuideGoal" runat="server"></asp:Literal></div>
                </div>
                <div class="prog-subpanel" style="margin-bottom:16px;background:#f8fbff;border:1px solid #dbeafe;">
                    <div class="prog-subpanel-title">活动说明</div>
                    <div class="prog-guide-copy"><asp:Literal ID="LiteralActivityGuideInstructions" runat="server"></asp:Literal></div>
                </div>
                <div class="prog-subpanel" style="margin-bottom:16px;background:#f8fbff;border:1px solid #dbeafe;">
                    <div class="prog-subpanel-title">任务步骤</div>
                    <div class="prog-guide-copy"><asp:Literal ID="LiteralActivityGuideSteps" runat="server"></asp:Literal></div>
                </div>
            </asp:Panel>
            <div id="Mcontent" style="color:#334155;line-height:1.85;font-size:1.125rem;word-wrap:break-word;word-break:break-word;" runat="server"></div>
            <div id="McontentRenderer" style="display:none;"></div>
        </div>
    </div>

    <!-- Right Sidebar -->
    <div class="prog-sidebar">
        <div class="prog-card prog-sidebar-card">
            <div class="prog-card__head">
                <div class="prog-sidebar-icon">
                    <svg width="12" height="12" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 6V4m0 2a2 2 0 100 4m0-4a2 2 0 110 4m-6 8a2 2 0 100-4m0 4a2 2 0 110-4m0 4v2m0-6V4m6 6v10m6-2a2 2 0 100-4m0 4a2 2 0 110-4m0 4v2m0-6V4"></path></svg>
                </div>
                <h3 class="prog-card__title">操作面板</h3>
            </div>
            <div class="prog-card__body">
                <div class="prog-btn-stack">
                    <asp:Panel ID="PanelRenderToggles" runat="server" style="display:flex;flex-direction:column;gap:8px;">
                    <div class="prog-subpanel prog-toggle-card">
                        <div class="prog-toggle-row">
                            <div class="prog-toggle-copy">
                                <div class="prog-toggle-title">交互式内容渲染</div>
                                <div class="prog-toggle-desc">自动检测 HTML 练习题、交互式程序，使用独立环境完整执行 JavaScript。</div>
                            </div>
                            <button type="button" id="interactiveToggle" runat="server" class="prog-toggle-switch is-on" aria-pressed="true" title="切换交互式渲染" onclick="toggleInteractiveRender()"><span class="prog-toggle-knob"></span></button>
                        </div>
                        <div id="interactiveToggleStatus" runat="server" class="prog-toggle-status">当前：开启</div>
                    </div>
                    <div class="prog-subpanel prog-toggle-card">
                        <div class="prog-toggle-row">
                            <div class="prog-toggle-copy">
                                <div class="prog-toggle-title">Markdown 渲染</div>
                                <div class="prog-toggle-desc">打开后，自动解析 Markdown、Mermaid、Reveal.js 和代码高亮。</div>
                            </div>
                            <button type="button" id="markdownToggle" runat="server" class="prog-toggle-switch is-on" aria-pressed="true" title="切换 Markdown 渲染" onclick="toggleMissionMarkdown()"><span class="prog-toggle-knob"></span></button>
                        </div>
                        <div id="markdownToggleStatus" runat="server" class="prog-toggle-status">当前：开启</div>
                    </div>
                    <div class="prog-subpanel prog-toggle-card">
                        <div class="prog-toggle-row">
                            <div class="prog-toggle-copy">
                                <div class="prog-toggle-title">Reveal 演示文稿</div>
                                <div class="prog-toggle-desc">检测到幻灯片分隔符时，允许按 Reveal.js 方式渲染。</div>
                            </div>
                            <button type="button" id="revealToggle" runat="server" class="prog-toggle-switch" aria-pressed="false" title="切换 Reveal 演示文稿" onclick="toggleMissionReveal()"><span class="prog-toggle-knob"></span></button>
                        </div>
                        <div id="revealToggleStatus" runat="server" class="prog-toggle-status">当前：关闭</div>
                    </div>
                    </asp:Panel>
                    <input type="button" class="prog-btn-secondary" id="share" value="我的网盘" onclick="showShare()" />
                    <asp:HyperLink ID="VoteLink" runat="server" Target="_blank"
                        CssClass="prog-btn-outline" SkinID="HyperLinkPink">作品互评</asp:HyperLink>
                </div>

                <asp:Panel ID="Panelworks" runat="server">
                    <hr class="prog-divider" />
                    <div class="prog-subpanel prog-submit-card">
                        <div class="prog-subpanel-title">
                            <svg width="13" height="13" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 16v1a3 3 0 003 3h10a3 3 0 003-3v-1m-4-8l-4-4m0 0L8 8m4-4v12"></path></svg>
                            作品提交区
                        </div>
                        <div class="prog-upload-flow">
                            <div class="prog-upload-lead">
                                <div class="prog-upload-lead-title">完成任务后，在这里统一查看状态并提交作品</div>
                                <div class="prog-upload-lead-desc">保留原有提交链路，你可以先查看已交状态，再按要求上传或重新提交文件。</div>
                            </div>
                            <asp:Panel ID="PanelWorkStatus" runat="server" CssClass="prog-upload-status is-info">
                                <div class="prog-upload-status-chip"><asp:Label ID="LabelWorkStatusTitle" runat="server">待提交</asp:Label></div>
                                <div class="prog-upload-status-text"><asp:Label ID="Labelmsg" runat="server"></asp:Label></div>
                            </asp:Panel>
                            <asp:Panel ID="PanelSubmittedWork" runat="server" CssClass="prog-upload-file" Visible="False">
                                <div class="prog-upload-file-head">
                                    <div class="prog-upload-file-title">已提交作品</div>
                                    <asp:Image runat="server" ID="upFileType" Visible="False" CssClass="prog-upload-file-icon" />
                                </div>
                                <asp:HyperLink ID="upFileUrl" runat="server" Visible="False" Target="_blank" CssClass="prog-upload-file-link">[upFileUrl]</asp:HyperLink>
                            </asp:Panel>
                            <asp:Panel ID="Panelswfupload" runat="server" CssClass="prog-upload-action">
                                <div class="prog-upload-action-head">上传入口</div>
                                <div class="prog-upload-action-copy">点击下方按钮后，沿用当前文件选择与自动提交流程。</div>
                                <div id="swfu_container" class="prog-upload-button-wrap">
                                    <input type="button" id="uploadButton" value="选择文件并提交" class="upload-btn" data-upload-label="选择文件并提交" aria-label="选择文件并提交作品" />
                                </div>
                                <div class="prog-filetype">
                                    <asp:Image ID="ImageType" runat="server" CssClass="prog-filetype-icon" />
                                    限制格式 <asp:Label ID="LabelMfiletype" runat="server" style="font-weight:700;color:#334155;"></asp:Label>
                                </div>
                            </asp:Panel>
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="Panelgroup" runat="server">
                    <hr class="prog-divider" />
                    <div class="prog-subpanel prog-submit-card">
                        <div class="prog-subpanel-title">
                            <svg width="13" height="13" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17 20h5v-2a3 3 0 00-5.356-1.857M17 20H7m10 0v-2c0-.656-.126-1.283-.356-1.857M7 20H2v-2a3 3 0 015.356-1.857M7 20v-2c0-.656.126-1.283.356-1.857m0 0a5.002 5.002 0 019.288 0M15 7a3 3 0 11-6 0 3 3 0 016 0zm6 3a2 2 0 11-4 0 2 2 0 014 0zM7 10a2 2 0 11-4 0 2 2 0 014 0z"></path></svg>
                            小组合作区
                        </div>
                        <div style="overflow-x:auto;">
                            <asp:GridView ID="GVgwork" runat="server"
                                AutoGenerateColumns="False" CellPadding="3" DataKeyNames="wid"
                                EnableModelValidation="True"
                                OnRowCommand="GVgwork_RowCommand"
                                onrowdatabound="GVgwork_RowDataBound" PageSize="15" SkinID="GridViewInfo"
                                Width="100%" CssClass="w-full text-xs text-slate-600 min-w-min">
                                <Columns>
                                    <asp:TemplateField HeaderText="组员">
                                        <ItemTemplate>
                                            <asp:HyperLink ID="HyperLinkWurl" runat="server" Target="_blank" Text='<%# Eval("Sname") %>'
                                                ToolTip='<%# Eval("Wurl") %>' CssClass="font-bold text-blue-600 hover:text-blue-800 transition"></asp:HyperLink>
                                        </ItemTemplate>
                                        <HeaderStyle CssClass="px-2 py-1 bg-slate-50 border-b border-slate-200 text-left" />
                                        <ItemStyle CssClass="px-2 py-1 border-b border-slate-100 whitespace-nowrap" />
                                    </asp:TemplateField>
                                    <asp:TemplateField ShowHeader="False">
                                        <ItemTemplate>
                                            <asp:Label ID="Label4" runat="server" Text='<%# Bind("Wlscore") %>' CssClass="text-orange-500 font-medium"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="px-1 py-1 border-b border-slate-100" />
                                    </asp:TemplateField>
                                    <asp:TemplateField ShowHeader="False">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="LinkButtonA" runat="server" CausesValidation="false"
                                                CommandArgument='<%# Bind("wid") %>' CommandName="A" Text="A" CssClass="px-1.5 py-0.5 bg-green-100 text-green-700 rounded hover:bg-green-200 transition"></asp:LinkButton>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" CssClass="px-1 py-1 border-b border-slate-100" />
                                    </asp:TemplateField>
                                    <asp:TemplateField ShowHeader="False">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="LinkButtonP" runat="server" CausesValidation="false"
                                                CommandArgument='<%# Bind("wid") %>' CommandName="P" Text="P" CssClass="px-1.5 py-0.5 bg-blue-100 text-blue-700 rounded hover:bg-blue-200 transition"></asp:LinkButton>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" CssClass="px-1 py-1 border-b border-slate-100" />
                                    </asp:TemplateField>
                                    <asp:TemplateField ShowHeader="False">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="LinkButtonE" runat="server" CausesValidation="false"
                                                CommandArgument='<%# Bind("wid") %>' CommandName="E" Text="E" CssClass="px-1.5 py-0.5 bg-red-100 text-red-700 rounded hover:bg-red-200 transition"></asp:LinkButton>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" CssClass="px-1 py-1 border-b border-slate-100" />
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                        <div class="prog-upload-flow prog-upload-flow--group">
                            <div class="prog-upload-lead prog-upload-lead--group">
                                <div class="prog-upload-lead-title">组长可在这里维护小组作品提交</div>
                                <div class="prog-upload-lead-desc">保留现有小组协作与互评流程，优先展示当前提交状态与入口。</div>
                            </div>
                            <asp:Panel ID="PanelGroupStatus" runat="server" CssClass="prog-upload-status is-neutral">
                                <div class="prog-upload-status-chip"><asp:Label ID="LabelGroupStatusTitle" runat="server">小组协作</asp:Label></div>
                                <div class="prog-upload-status-text"><asp:Label ID="Labelgroupmsg" runat="server"></asp:Label></div>
                            </asp:Panel>
                            <asp:Panel ID="PanelGroupSubmittedWork" runat="server" CssClass="prog-upload-file" Visible="False">
                                <div class="prog-upload-file-head">
                                    <div class="prog-upload-file-title">已提交小组作品</div>
                                    <asp:Image ID="upFileTypeGroup" runat="server" Visible="False" CssClass="prog-upload-file-icon" />
                                </div>
                                <asp:HyperLink ID="upFileUrlGroup" runat="server" Target="_blank" Visible="False" CssClass="prog-upload-file-link">[upFileUrlGroup]</asp:HyperLink>
                            </asp:Panel>
                            <asp:Panel ID="PanelGroupUp" runat="server" CssClass="prog-upload-action">
                                <div class="prog-upload-action-head">小组上传入口</div>
                                <div class="prog-upload-action-copy">保留现有小组作品上传方式，选择文件后会直接提交。</div>
                                <div id="swfu_containerTwo" class="prog-upload-button-wrap">
                                    <input type="button" id="uploadgroupButton" value="选择文件并提交" class="upload-btn" data-upload-label="选择文件并提交" aria-label="选择文件并提交小组作品" />
                                </div>
                            </asp:Panel>
                        </div>
                    </div>
                </asp:Panel>
            </div>
        </div>

        <ucGaugePanel:GaugePanel ID="ctlGauge" runat="server" />
    </div>

</div>
</div>
<script type="text/javascript">
    window.__showmissionConfig = {
        lid: '<%=LabelLid.Text %>',
        mContentId: '<%= Mcontent.ClientID %>',
        markdownToggleId: '<%= markdownToggle.ClientID %>',
        markdownToggleStatusId: '<%= markdownToggleStatus.ClientID %>',
        hiddenMissionRawId: '<%= HiddenMissionRaw.ClientID %>',
        revealToggleId: '<%= revealToggle.ClientID %>',
        revealToggleStatusId: '<%= revealToggleStatus.ClientID %>'
    };
    window.__contentShowMarkdown = {
        contentId: '<%= Mcontent.ClientID %>'
    };
</script>
<script type="text/javascript" src="../js/content-show-markdown.js"></script>
<script type="text/javascript" src="../js/content-renderer.js"></script>
<script src="../js/showmission.js" type="text/javascript"></script>
<script type="text/javascript">
    (function() {
        var interactiveEnabled = true;
        var originalContent = '';
        var mcontentEl = null;
        var rendererContainer = null;

        function syncToggleState(toggleBtn, statusEl, enabled, statusText) {
            if (toggleBtn) {
                toggleBtn.classList.toggle('is-on', enabled);
                toggleBtn.setAttribute('aria-pressed', enabled ? 'true' : 'false');
            }

            if (statusEl) {
                statusEl.textContent = statusText;
            }
        }

        function updateInteractiveToggleUI() {
            var toggleBtn = document.getElementById('<%= interactiveToggle.ClientID %>');
            var statusEl = document.getElementById('<%= interactiveToggleStatus.ClientID %>');

            syncToggleState(toggleBtn, statusEl, interactiveEnabled, interactiveEnabled ? '当前：开启' : '当前：关闭');
        }

        function initInteractiveRender() {
            mcontentEl = document.getElementById('<%= Mcontent.ClientID %>');
            rendererContainer = document.getElementById('McontentRenderer');

            if (!mcontentEl || !rendererContainer) return;

            originalContent = mcontentEl.innerHTML || '';
            updateInteractiveToggleUI();

            if (originalContent.trim()) {
                applyRendering();
            }
        }

        function applyRendering() {
            if (!mcontentEl || !rendererContainer) return;

            var savedScrollY = window.pageYOffset || document.documentElement.scrollTop || document.body.scrollTop || 0;

            var content = originalContent;

            if (interactiveEnabled) {
                var detection = ContentRenderer.detectType(content);

                console.log('🎯 交互式渲染检测:', detection);

                if (detection.type === 'interactive' || detection.type === 'semi-interactive') {
                    mcontentEl.style.display = 'none';
                    rendererContainer.style.display = 'block';

                    ContentRenderer.render(content, rendererContainer, {
                        source: 'showmission',
                        lid: window.__showmissionConfig ? window.__showmissionConfig.lid : ''
                    });

                    updateToggleUI(true);
                    
                    if (savedScrollY > 0) {
                        requestAnimationFrame(function() {
                            window.scrollTo(0, savedScrollY);
                            console.log('📍 恢复滚动位置到:', savedScrollY);
                        });
                    }
                    return;
                }
            }

            mcontentEl.style.display = 'block';
            rendererContainer.style.display = 'none';
            ContentRenderer.destroy(rendererContainer);
            
            if (savedScrollY > 0) {
                setTimeout(function() {
                    window.scrollTo(0, savedScrollY);
                }, 50);
            }
        }

        window.toggleInteractiveRender = function() {
            interactiveEnabled = !interactiveEnabled;
            updateInteractiveToggleUI();

            applyRendering();

            if (typeof localStorage !== 'undefined') {
                localStorage.setItem('interactiveRender_' + (window.__showmissionConfig ? window.__showmissionConfig.lid : ''), interactiveEnabled ? '1' : '0');
            }
        };

        function updateToggleUI(isInteractive) {
            var badge = document.querySelector('.renderer-type-badge');
            if (!badge && isInteractive) {
                badge = document.createElement('span');
                badge.className = 'renderer-type-badge';
                badge.innerHTML = '🎮 交互模式已启用';
                badge.style.cssText = 'display:inline-block;padding:4px 12px;background:linear-gradient(135deg,#667eea 0%,#764ba2 100%);color:white;border-radius:12px;font-size:12px;font-weight:600;margin:8px 0;';
                
                if (rendererContainer && rendererContainer.parentNode) {
                    rendererContainer.parentNode.insertBefore(badge, rendererContainer);
                }
            } else if (badge && !isInteractive) {
                badge.remove();
            }
        }

        if (document.readyState === 'loading') {
            document.addEventListener('DOMContentLoaded', initInteractiveRender);
        } else {
            initInteractiveRender();
        }

        window.getContentRendererState = function() {
            return {
                enabled: interactiveEnabled,
                hasContent: !!originalContent,
                activeIframes: ContentRenderer.getAllActiveIframes().length
            };
        };

        window.refreshInteractiveContent = function() {
            if (interactiveEnabled && originalContent) {
                applyRendering();
            }
        };
    })();
</script>
</asp:Content>
