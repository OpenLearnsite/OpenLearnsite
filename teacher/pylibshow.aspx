<%@ Page Title="" Language="C#" MasterPageFile="~/teacher/Teach.master" StylesheetTheme="Teacher" AutoEventWireup="true" CodeFile="pylibshow.aspx.cs" inherits="Teacher_pylibshow" ResponseEncoding="utf-8" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">
    <link href="../css/theme/teacher/admin-form.css" rel="stylesheet" />
    <style type="text/css">
        .pylib-show-page {
            --admin-form-page-bg: linear-gradient(180deg, #f8fafc 0%, #eef2ff 100%);
            --admin-form-hero-bg: linear-gradient(135deg, #0f766e 0%, #0d9488 55%, #22d3ee 100%);
            --admin-form-hero-shadow: 0 22px 45px -28px rgba(13, 148, 136, 0.72);
            --admin-form-primary-bg: #0d9488;
            --admin-form-primary-hover: #0f766e;
            --admin-form-primary-shadow: 0 14px 24px -18px rgba(13, 148, 136, 0.85);
            --admin-form-secondary-border: #99f6e4;
            --admin-form-secondary-bg: #f0fdfa;
            --admin-form-secondary-hover: #ccfbf1;
            --admin-form-secondary-fg: #0f766e;
        }
        .pylib-show-content { line-height: 1.8; word-break: break-word; }
        .pylib-chip { display: inline-block; margin: 0 8px 8px 0; padding: 4px 10px; border-radius: 999px; background: #ecfdf5; border: 1px solid #99f6e4; color: #0f766e; font-size: 12px; font-weight: 600; }
    </style>

    <div class="admin-form-page pylib-show-page">
        <div class="admin-form-shell">
            <section class="admin-form-hero">
                <div class="admin-form-hero-content">
                    <div class="admin-form-eyebrow">Python Libraries Activity</div>
                    <h1 class="admin-form-title"><asp:Label ID="LabelMtitle" runat="server"></asp:Label></h1>
                    <p class="admin-form-subtitle">本节「Python 常用库」活动：学生进入后会自动预加载下面勾选的库。</p>
                </div>
            </section>

            <section class="admin-form-panel">
                <div class="admin-form-toolbar">
                    <div>
                        <h2 class="admin-form-section-title">活动信息</h2>
                    </div>
                    <div class="admin-form-action-row">
                        <asp:Button ID="BtnEdit" runat="server" Text="编辑内容"
                            OnClick="BtnEdit_Click" CssClass="admin-form-btn admin-form-btn--primary" />
                        <asp:Button ID="BtnReturnSmall" runat="server" Text="返回学案"
                            OnClick="BtnReturnSmall_Click" CssClass="admin-form-btn admin-form-btn--secondary" />
                    </div>
                </div>
                <div class="admin-form-kv">
                    <div class="admin-form-kv-item">
                        <span class="admin-form-kv-label">日期</span>
                        <span class="admin-form-kv-value"><asp:Label ID="LabelMdate" runat="server"></asp:Label></span>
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
                        <span class="admin-form-kv-label">已加载库</span>
                        <span class="admin-form-kv-value"><asp:Literal ID="LitLibs" runat="server"></asp:Literal></span>
                    </div>
                </div>
            </section>

            <section class="admin-form-panel">
                <h2 class="admin-form-section-title">活动说明</h2>
                <div id="Mcontent" runat="server" class="pylib-show-content"></div>
            </section>
        </div>
    </div>
</asp:Content>
