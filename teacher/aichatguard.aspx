<%@ Page Title="" Language="C#" MasterPageFile="~/teacher/Teach.master" StylesheetTheme="Teacher" AutoEventWireup="true" CodeFile="aichatguard.aspx.cs" Inherits="Teacher_aichatguard" ResponseEncoding="utf-8" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">
    <style type="text/css">
        .kb-page { padding: 1.25rem; max-width: 1000px; margin: 0 auto; }
        .kb-shell { display: grid; gap: 1rem; }
        .kb-hero { padding: 1.5rem; border-radius: 1rem; background: linear-gradient(135deg, #2563eb, #4f46e5); color: #fff; }
        .kb-hero h1 { margin: 0 0 0.35rem; font-size: 1.4rem; }
        .kb-hero p { margin: 0; font-size: 0.85rem; opacity: .9; line-height: 1.6; }
        .kb-panel { background: #fff; border: 1px solid #e2e8f0; border-radius: 1rem; padding: 1.15rem 1.25rem; }
        .kb-panel-title { margin: 0 0 0.6rem; font-size: 1.02rem; font-weight: 700; color: #1e293b; }
        .kb-panel-desc { margin: 0 0 1rem; font-size: 0.8rem; color: #64748b; line-height: 1.6; }
        .kb-grid { display: grid; gap: 0.85rem; }
        .kb-field { display: grid; gap: 0.3rem; }
        .kb-label { font-size: 0.82rem; font-weight: 700; color: #334155; }
        .kb-select, .kb-input, .kb-textarea {
            padding: 0.5rem 0.65rem; border: 1px solid #cbd5e1; border-radius: 0.55rem;
            font-size: 0.85rem; background: #fff; color: #0f172a; outline: none;
        }
        .kb-input { width: 160px; }
        .kb-textarea { width: 100%; min-height: 90px; resize: vertical; font-family: inherit; }
        .kb-btn {
            padding: 0.5rem 1rem; border: none; border-radius: 0.55rem; cursor: pointer;
            font-size: 0.85rem; font-weight: 700;
        }
        .kb-btn-primary { background: #2563eb; color: #fff; }
        .kb-btn-secondary { background: #eef2ff; color: #3730a3; }
        .kb-row2 { display: flex; gap: 1.2rem; flex-wrap: wrap; }
        .kb-feedback { padding: 0.6rem 0.85rem; border-radius: 0.6rem; font-size: 0.82rem; margin-bottom: 0.85rem; }
        .kb-feedback.is-success { background: #ecfdf5; color: #047857; }
        .kb-feedback.is-error { background: #fef2f2; color: #b91c1c; }
        .kb-note { font-size: 0.78rem; color: #64748b; line-height: 1.6; }
        .kb-check { display: flex; align-items: center; gap: 0.5rem; font-size: 0.85rem; color: #334155; }
    </style>

    <div class="kb-page">
        <div class="kb-shell">
            <section class="kb-hero" style="display:flex;align-items:center;justify-content:space-between;gap:1rem;">
                <div>
                    <h1>AI 对话管控规则</h1>
                    <p>配置自动判定规则：敏感词黑名单、学习白名单、刷屏/重复阈值、提醒与断开文案、自动恢复天数。规则保存在 <b>App_Data/aichat_guard.json</b>，保存后立即生效。</p>
                </div>
                <div style="flex-shrink:0;">
                    <a href="aichatlog.aspx" style="display:inline-block;padding:0.55rem 1rem;border-radius:0.6rem;background:rgba(255,255,255,.16);color:#fff;font-size:0.85rem;font-weight:700;text-decoration:none;white-space:nowrap;">返回对话审查</a>
                </div>
            </section>

            <% if (!string.IsNullOrEmpty(FeedbackMessage)) { %>
            <div class="kb-feedback <%= FeedbackType == "error" ? "is-error" : "is-success" %>"><%= FeedbackMessage %></div>
            <% } %>

            <section class="kb-panel">
                <h2 class="kb-panel-title">开关</h2>
                <div class="kb-row2">
                    <div class="kb-check">
                        <asp:CheckBox ID="ChkEnabled" runat="server" Text="启用管控（勾选后自动判定并记录；取消后仅关闭自动判定）" />
                    </div>
                    <div class="kb-check">
                        <asp:CheckBox ID="ChkAutoBlock" runat="server" Text="自动提醒/断开（取消后只记录风险不改变状态）" />
                    </div>
                </div>
            </section>

            <section class="kb-panel">
                <h2 class="kb-panel-title">敏感词黑名单与学习白名单</h2>
                <p class="kb-panel-desc">每个词一行。命中黑名单扣分；提问包含白名单（怎么/为什么/解释…）则视为正常学习提问，不扣分。</p>
                <div class="kb-grid">
                    <div class="kb-field">
                        <span class="kb-label">敏感词黑名单（索要答案/无关闲聊/攻击词）</span>
                        <asp:TextBox ID="TxtSensitive" runat="server" CssClass="kb-textarea" TextMode="MultiLine"></asp:TextBox>
                    </div>
                    <div class="kb-field">
                        <span class="kb-label">学习白名单（豁免词）</span>
                        <asp:TextBox ID="TxtSafe" runat="server" CssClass="kb-textarea" TextMode="MultiLine"></asp:TextBox>
                    </div>
                </div>
            </section>

            <section class="kb-panel">
                <h2 class="kb-panel-title">阈值与分数</h2>
                <div class="kb-row2">
                    <div class="kb-field">
                        <span class="kb-label">无效短消息长度（≤）</span>
                        <asp:TextBox ID="TxtShortMsgMaxLen" runat="server" CssClass="kb-input"></asp:TextBox>
                    </div>
                    <div class="kb-field">
                        <span class="kb-label">刷屏时间窗（秒）</span>
                        <asp:TextBox ID="TxtFloodWindowSeconds" runat="server" CssClass="kb-input"></asp:TextBox>
                    </div>
                    <div class="kb-field">
                        <span class="kb-label">时间窗内消息上限</span>
                        <asp:TextBox ID="TxtFloodMaxCount" runat="server" CssClass="kb-input"></asp:TextBox>
                    </div>
                    <div class="kb-field">
                        <span class="kb-label">连续相同消息上限</span>
                        <asp:TextBox ID="TxtRepeatThreshold" runat="server" CssClass="kb-input"></asp:TextBox>
                    </div>
                </div>
                <div class="kb-row2" style="margin-top: 0.85rem;">
                    <div class="kb-field">
                        <span class="kb-label">敏感词扣分</span>
                        <asp:TextBox ID="TxtRiskForSensitive" runat="server" CssClass="kb-input"></asp:TextBox>
                    </div>
                    <div class="kb-field">
                        <span class="kb-label">刷屏扣分</span>
                        <asp:TextBox ID="TxtRiskForFlood" runat="server" CssClass="kb-input"></asp:TextBox>
                    </div>
                    <div class="kb-field">
                        <span class="kb-label">重复扣分</span>
                        <asp:TextBox ID="TxtRiskForRepeat" runat="server" CssClass="kb-input"></asp:TextBox>
                    </div>
                    <div class="kb-field">
                        <span class="kb-label">乱输入扣分</span>
                        <asp:TextBox ID="TxtRiskForNonsense" runat="server" CssClass="kb-input"></asp:TextBox>
                    </div>
                    <div class="kb-field">
                        <span class="kb-label">提醒触发分</span>
                        <asp:TextBox ID="TxtRiskToWarn" runat="server" CssClass="kb-input"></asp:TextBox>
                    </div>
                    <div class="kb-field">
                        <span class="kb-label">断开触发分（已提醒后）</span>
                        <asp:TextBox ID="TxtRiskToBlock" runat="server" CssClass="kb-input"></asp:TextBox>
                    </div>
                </div>
                <p class="kb-note" style="margin-top: 0.6rem;">判定流程：提问含白名单词 → 正常；否则累计敏感词/刷屏/重复/乱输入分，达到"提醒触发分"先提醒（仍回答），已提醒后再达到"断开触发分"即断开。乱输入指键盘乱按、乱码及中文句内杂散字母噪声。</p>
            </section>

            <section class="kb-panel">
                <h2 class="kb-panel-title">文案与自动恢复</h2>
                <div class="kb-grid">
                    <div class="kb-field">
                        <span class="kb-label">首次提醒文案</span>
                        <asp:TextBox ID="TxtWarnMessage" runat="server" CssClass="kb-input" style="width:100%;"></asp:TextBox>
                    </div>
                    <div class="kb-field">
                        <span class="kb-label">断开提示文案</span>
                        <asp:TextBox ID="TxtBlockMessage" runat="server" CssClass="kb-input" style="width:100%;"></asp:TextBox>
                    </div>
                    <div class="kb-field">
                        <span class="kb-label">自动恢复天数</span>
                        <asp:TextBox ID="TxtAutoRecoverDays" runat="server" CssClass="kb-input"></asp:TextBox>
                    </div>
                </div>
            </section>

            <div class="kb-upload-row">
                <asp:Button ID="BtnSave" runat="server" Text="保存规则" OnClick="BtnSave_Click" CssClass="kb-btn kb-btn-primary" />
            </div>
        </div>
    </div>
</asp:Content>
