<%@ Page Title="" Language="C#" MasterPageFile="~/teacher/Teach.master" StylesheetTheme="Teacher"
    AutoEventWireup="true" CodeFile="qfshow.aspx.cs" Inherits="teacher_qfshow" ResponseEncoding="utf-8" %>
<%@ Register TagPrefix="ucGauge" TagName="GaugeSetup" Src="~/teacher/controls/GaugeSetup.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">
    <link href="../css/theme/teacher/admin-form.css" rel="stylesheet" />
    <style type="text/css">
        .qf-show-page {
            --admin-form-page-bg: linear-gradient(180deg, #f8fafc 0%, #f5f3ff 100%);
            --admin-form-hero-bg: linear-gradient(135deg, #1e1b4b 0%, #4f46e5 55%, #7c3aed 100%);
            --admin-form-hero-shadow: 0 22px 45px -28px rgba(79, 70, 229, 0.72);
            --admin-form-primary-bg: #4f46e5;
            --admin-form-primary-hover: #4338ca;
            --admin-form-primary-shadow: 0 14px 24px -18px rgba(79, 70, 229, 0.85);
            --admin-form-secondary-border: #c7d2fe;
            --admin-form-secondary-bg: #eef2ff;
            --admin-form-secondary-hover: #e0e7ff;
            --admin-form-secondary-fg: #4338ca;
        }

        .qf-show-frame {
            width: 100%;
            min-height: 80vh;
            border: 1px solid #cbd5e1;
            border-radius: 1rem;
            background: #ffffff;
        }

        .qf-show-notice {
            padding: 40px 24px;
            text-align: center;
            color: #64748b;
            font-size: 14px;
            line-height: 1.9;
            background: #f8fafc;
            border: 1px dashed #cbd5e1;
            border-radius: 1rem;
        }

        .qf-show-msg {
            font-size: 13px;
            font-weight: 600;
            align-self: center;
        }

        .qf-show-msg.is-ok { color: #047857; }

        .qf-show-msg.is-warn { color: #b45309; }
    </style>
    <div class="admin-form-page qf-show-page">
        <div class="admin-form-shell">
            <section class="admin-form-hero">
                <div class="admin-form-hero-content">
                    <div class="admin-form-eyebrow">Data Collection</div>
                    <h1 class="admin-form-title"><asp:Label ID="LabelQtitle" runat="server"></asp:Label></h1>
                    <p class="admin-form-subtitle">预览学生收集页、查看收集状态，并为这个环节配置学生自评。</p>
                </div>
            </section>

            <section class="admin-form-panel">
                <div class="admin-form-toolbar">
                    <div>
                        <h2 class="admin-form-section-title">收集表信息</h2>
                        <p class="admin-form-section-desc">收集表的字段、学生收集页与汇总大屏都在「收集表管理」里维护。</p>
                    </div>
                    <div class="admin-form-action-row">
                        <asp:Button ID="BtnEdit" runat="server" Text="编辑收集表" ToolTip="进入收集表管理"
                            OnClick="BtnEdit_Click" CssClass="admin-form-btn admin-form-btn--primary" />
                        <asp:Button ID="BtnReturnSmall" runat="server" Text="返回学案" ToolTip="返回"
                            OnClick="BtnReturnSmall_Click" CssClass="admin-form-btn admin-form-btn--secondary" />
                        <asp:HyperLink ID="LinkGauge" runat="server" CssClass="admin-form-link" Text="查看学生自评"
                            ToolTip="查看本班学生对本环节的自评" />
                    </div>
                </div>
                <div class="admin-form-kv">
                    <div class="admin-form-kv-item">
                        <span class="admin-form-kv-label">日期</span>
                        <span class="admin-form-kv-value"><asp:Label ID="LabelQdate" runat="server"></asp:Label></span>
                    </div>
                    <div class="admin-form-kv-item">
                        <span class="admin-form-kv-label">收集状态</span>
                        <span class="admin-form-kv-value"><asp:Label ID="LabelQstate" runat="server"></asp:Label></span>
                    </div>
                    <div class="admin-form-kv-item">
                        <span class="admin-form-kv-label">学生收集页</span>
                        <span class="admin-form-kv-value"><asp:Label ID="LabelH5" runat="server"></asp:Label></span>
                    </div>
                    <div class="admin-form-kv-item">
                        <span class="admin-form-kv-label">汇总大屏</span>
                        <span class="admin-form-kv-value"><asp:Label ID="LabelDash" runat="server"></asp:Label></span>
                    </div>
                    <div class="admin-form-kv-item">
                        <span class="admin-form-kv-label">环节绑定</span>
                        <span class="admin-form-kv-value"><asp:Label ID="LabelBind" runat="server"></asp:Label></span>
                    </div>
                </div>
            </section>

            <asp:Panel ID="PanelGauge" runat="server" CssClass="admin-form-panel">
                <div class="admin-form-toolbar">
                    <div>
                        <h2 class="admin-form-section-title">环节自评</h2>
                        <p class="admin-form-section-desc">开启后，学生在本环节页面的右侧提交自评；关闭则本环节不出现自评卡片。条目可来自量规库，也可直接写自定义单项。</p>
                    </div>
                    <div class="admin-form-action-row">
                        <asp:Button ID="BtnSaveGauge" runat="server" Text="保存自评设置" ToolTip="保存本环节的自评设置"
                            OnClick="BtnSaveGauge_Click" CausesValidation="false"
                            CssClass="admin-form-btn admin-form-btn--primary" />
                        <asp:Literal ID="LitGaugeMsg" runat="server"></asp:Literal>
                    </div>
                </div>
                <ucGauge:GaugeSetup ID="ctlGauge" runat="server" />
            </asp:Panel>

            <section class="admin-form-panel">
                <h2 class="admin-form-section-title">学生收集页预览</h2>
                <p class="admin-form-section-desc">以下 iframe 直接预览学生打开这个环节时看到的收集页效果。</p>
                <asp:PlaceHolder ID="PhFrame" runat="server" Visible="false">
                    <iframe id="qfframe" src="<%=FrameUrl %>" class="qf-show-frame" title="学生收集页预览"></iframe>
                </asp:PlaceHolder>
                <asp:PlaceHolder ID="PhNotice" runat="server" Visible="false">
                    <div class="qf-show-notice"><asp:Label ID="LabelNotice" runat="server"></asp:Label></div>
                </asp:PlaceHolder>
            </section>
        </div>
    </div>
</asp:Content>
