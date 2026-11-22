<%@ Page Title="" Language="C#" MasterPageFile="~/teacher/Teach.master" StylesheetTheme="Teacher" Validaterequest="false" AutoEventWireup="true" CodeFile="typingshow.aspx.cs" Inherits="Teacher_typingshow" ResponseEncoding="utf-8" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">
    <script src="../markdown/lib/marked.min.js"></script>
    <link href="../css/theme/teacher/content-show-markdown.css" rel="stylesheet" />
    <link href="../css/theme/teacher/admin-form.css" rel="stylesheet" />
    <style type="text/css">
        .typing-show-page {
            --admin-form-page-bg: linear-gradient(180deg, #f8fafc 0%, #eef2ff 100%);
            --admin-form-hero-bg: linear-gradient(135deg, #1d4ed8 0%, #2563eb 55%, #06b6d4 100%);
            --admin-form-hero-shadow: 0 22px 45px -28px rgba(37, 99, 235, 0.72);
            --admin-form-primary-bg: #2563eb;
            --admin-form-primary-hover: #1d4ed8;
            --admin-form-secondary-border: #bfdbfe;
            --admin-form-secondary-bg: #eff6ff;
            --admin-form-secondary-hover: #dbeafe;
            --admin-form-secondary-fg: #1d4ed8;
        }

        .typing-show-content {
            line-height: 1.8;
            word-break: break-word;
        }

        .typing-show-page .admin-form-chip {
            display: inline-flex;
            align-items: center;
            gap: 0.5rem;
            min-height: 2rem;
            padding: 0.2rem 0.8rem;
            border-radius: 9999px;
            font-size: 0.82rem;
            font-weight: 700;
            background: #dbeafe;
            color: #1d4ed8;
        }

        .typing-show-page .admin-form-chip-icon {
            width: 1.1rem;
            height: 1.1rem;
            object-fit: contain;
            flex-shrink: 0;
        }

        .typing-show-page .typing-show-route {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(220px, 1fr));
            gap: 1rem;
        }

        .typing-show-page .typing-show-route-item {
            padding: 0.95rem 1rem;
            border: 1px solid #e2e8f0;
            border-radius: 1rem;
            background: #f8fafc;
        }

        .typing-show-page .typing-show-route-item strong {
            display: block;
            margin-bottom: 0.35rem;
            color: #0f172a;
        }

        .typing-show-page .typing-show-path {
            color: #2563eb;
            font-weight: 700;
            word-break: break-all;
        }

        .typing-show-page .typing-show-preview {
            margin-top: 1rem;
            padding: 1rem 1.05rem;
            border: 1px solid #dbeafe;
            border-radius: 1rem;
            background: linear-gradient(135deg, #eff6ff 0%, #f8fbff 100%);
            color: #334155;
            line-height: 1.75;
            max-height: 260px;
            overflow: auto;
        }

        .typing-show-page .typing-show-preview strong {
            display: block;
            margin-bottom: 0.35rem;
            color: #0f172a;
        }

        .typing-show-page .typing-show-preview ol {
            margin: 0.35rem 0 0 1.2rem;
            padding: 0;
        }

        .typing-show-page .typing-show-preview li {
            margin-bottom: 0.25rem;
        }

        .typing-show-page .typing-show-note {
            color: #64748b;
            font-size: 0.82rem;
        }
    </style>
    <div class="admin-form-page typing-show-page">
        <div class="admin-form-shell">
            <section class="admin-form-hero">
                <div class="admin-form-hero-content">
                    <div class="admin-form-eyebrow">Typing Activity Preview</div>
                    <h1 class="admin-form-title"><asp:Label ID="LabelMtitle" runat="server"></asp:Label></h1>
                    <p class="admin-form-subtitle">预览当前打字活动的题型、练习内容与成绩规则，学生端将进入打字练习页面。</p>
                </div>
            </section>

            <section class="admin-form-panel">
                <div class="admin-form-toolbar">
                    <div>
                        <h2 class="admin-form-section-title">活动预览</h2>
                        <p class="admin-form-section-desc">这里显示当前打字活动的基础属性。</p>
                    </div>
                    <div class="admin-form-action-row">
                        <asp:Button ID="BtnEdit" runat="server" Text="编辑内容" ToolTip="点击修改"
                            OnClick="BtnEdit_Click" CssClass="admin-form-btn admin-form-btn--primary" />
                        <asp:Button ID="BtnReturnSmall" runat="server" Text="返回学案" ToolTip="返回"
                            OnClick="BtnReturnSmall_Click" CssClass="admin-form-btn admin-form-btn--secondary" />
                    </div>
                </div>
                <div class="admin-form-kv">
                    <div class="admin-form-kv-item">
                        <span class="admin-form-kv-label">日期</span>
                        <span class="admin-form-kv-value"><asp:Label ID="LabelMdate" runat="server"></asp:Label></span>
                    </div>
                    <div class="admin-form-kv-item">
                        <span class="admin-form-kv-label">作品类型</span>
                        <span class="admin-form-kv-value"><asp:Image ID="ImageType" runat="server" /> <asp:Label ID="LabelMfiletype" runat="server"></asp:Label></span>
                    </div>
                    <div class="admin-form-kv-item">
                        <span class="admin-form-kv-label">发布状态</span>
                        <span class="admin-form-kv-value"><asp:CheckBox ID="CheckPublish" runat="server" Text="是否发布" Enabled="False" /></span>
                    </div>
                    <div class="admin-form-kv-item">
                        <span class="admin-form-kv-label">评价标准</span>
                        <span class="admin-form-kv-value"><asp:HyperLink ID="HLMgid" runat="server" CssClass="admin-form-link">评价标准</asp:HyperLink></span>
                    </div>
                    <div class="admin-form-kv-item">
                        <span class="admin-form-kv-label">活动类型</span>
                        <span class="admin-form-kv-value">
                            <span class="admin-form-chip">
                                <asp:Image ID="ImageActivityIcon" runat="server" ImageUrl="~/images/typing.png" CssClass="admin-form-chip-icon" AlternateText="" />
                                <asp:Label ID="LabelActivityName" runat="server" Text="打字活动"></asp:Label>
                            </span>
                        </span>
                    </div>
                </div>
            </section>

            <section class="admin-form-panel">
                <h2 class="admin-form-section-title">练习设置</h2>
                <p class="admin-form-section-desc">学生点“完成”后成绩自动写入作品，未打完的部分按完成率折算。</p>
                <div class="typing-show-route">
                    <div class="typing-show-route-item">
                        <strong>打字类型</strong>
                        <asp:Label ID="LabelModeName" runat="server"></asp:Label>
                        <div class="typing-show-note"><asp:Label ID="LabelModeHint" runat="server"></asp:Label></div>
                    </div>
                    <div class="typing-show-route-item">
                        <strong>内容来源</strong>
                        <asp:Label ID="LabelSource" runat="server"></asp:Label>
                    </div>
                    <div class="typing-show-route-item">
                        <strong>限时 / 目标速度</strong>
                        <asp:Label ID="LabelLimits" runat="server"></asp:Label>
                    </div>
                    <div class="typing-show-route-item">
                        <strong>成绩处理</strong>
                        <asp:Label ID="LabelScore" runat="server"></asp:Label>
                    </div>
                </div>
                <asp:Panel ID="PanelPreview" runat="server" CssClass="typing-show-preview" Visible="False">
                    <strong>练习内容预览</strong>
                    <asp:Literal ID="LitPreview" runat="server"></asp:Literal>
                </asp:Panel>
            </section>

            <section class="admin-form-panel">
                <h2 class="admin-form-section-title">活动内容</h2>
                <p class="admin-form-section-desc">以下为当前活动向学生展示的说明内容（学生端可点“学案说明”查看）。</p>
                <div id="Mcontent" class="typing-show-content" runat="server"></div>
            </section>

            <section class="admin-form-actions">
                <div class="admin-form-action-row">
                    <asp:LinkButton ID="LinkBtn" runat="server" OnClick="LinkBtn_Click" CssClass="admin-form-btn admin-form-btn--secondary">返回学案</asp:LinkButton>
                </div>
            </section>
        </div>
    </div>
    <script type="text/javascript">
        window.__contentShowMarkdown = {
            contentId: '<%= Mcontent.ClientID %>'
        };
    </script>
    <script type="text/javascript" src="../js/content-show-markdown.js"></script>
</asp:Content>
