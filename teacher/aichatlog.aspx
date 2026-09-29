<%@ Page Title="" Language="C#" MasterPageFile="~/teacher/Teach.master" StylesheetTheme="Teacher" AutoEventWireup="true" CodeFile="aichatlog.aspx.cs" Inherits="Teacher_aichatlog" ResponseEncoding="utf-8" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">
    <style type="text/css">
        .kb-page { padding: 1.25rem; max-width: 1180px; margin: 0 auto; }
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
        .kb-select, .kb-input {
            padding: 0.5rem 0.65rem; border: 1px solid #cbd5e1; border-radius: 0.55rem;
            font-size: 0.85rem; background: #fff; color: #0f172a; outline: none;
        }
        .kb-input { width: 180px; }
        .kb-btn {
            padding: 0.5rem 1rem; border: none; border-radius: 0.55rem; cursor: pointer;
            font-size: 0.85rem; font-weight: 700;
        }
        .kb-btn-primary { background: #2563eb; color: #fff; }
        .kb-btn-secondary { background: #eef2ff; color: #3730a3; }
        .kb-btn-danger { background: #fef2f2; color: #b91c1c; }
        .kb-upload-row { display: flex; flex-wrap: wrap; gap: 0.85rem; align-items: flex-end; }
        .kb-note { font-size: 0.78rem; color: #64748b; line-height: 1.6; }
        .kb-gridview { width: 100%; border-collapse: collapse; font-size: 0.82rem; }
        .kb-gridview th { background: #f8fafc; color: #475569; text-align: left; padding: 0.55rem 0.6rem; border-bottom: 1px solid #e2e8f0; }
        .kb-gridview td { padding: 0.5rem 0.6rem; border-bottom: 1px solid #f1f5f9; color: #334155; }
        .kb-gridview tr:hover td { background: #f8faff; }
        .kb-feedback { padding: 0.6rem 0.85rem; border-radius: 0.6rem; font-size: 0.82rem; margin-bottom: 0.85rem; }
        .kb-feedback.is-success { background: #ecfdf5; color: #047857; }
        .kb-feedback.is-error { background: #fef2f2; color: #b91c1c; }
        .kb-badge { display: inline-block; padding: 0.15rem 0.5rem; border-radius: 999px; font-size: 0.72rem; background: #eef2ff; color: #3730a3; }
        .kb-badge.is-block { background: #fef2f2; color: #b91c1c; }
        .kb-badge.is-warn { background: #fef3c7; color: #92400e; }
        .kb-empty { padding: 1.2rem; text-align: center; color: #94a3b8; font-size: 0.85rem; }
        .kb-detail { margin-top: 0.5rem; white-space: pre-wrap; font-size: 0.82rem; line-height: 1.7; color: #334155; background: #f8fafc; border: 1px solid #e2e8f0; border-radius: 0.6rem; padding: 0.85rem 1rem; word-break: break-word; }
        .kb-detail-evt { margin-top: 0.5rem; font-size: 0.78rem; color: #b91c1c; line-height: 1.6; }
    </style>

    <div class="kb-page">
        <div class="kb-shell">
            <section class="kb-hero" style="display:flex;align-items:center;justify-content:space-between;gap:1rem;">
                <div>
                    <h1>学生 AI 对话审查</h1>
                    <p>查看学生与 AI 助手的对话记录（每天每人一条，自动累积），并根据自动判定的风险事件进行<b>人工审核</b>。可选中学生批量<b>断开</b>或<b>恢复</b>智能体对话。</p>
                </div>
                <div style="flex-shrink:0;">
                    <a href="aichatguard.aspx" style="display:inline-block;padding:0.55rem 1rem;border-radius:0.6rem;background:rgba(255,255,255,.16);color:#fff;font-size:0.85rem;font-weight:700;text-decoration:none;white-space:nowrap;">自动判定规则设置</a>
                </div>
            </section>

            <% if (!string.IsNullOrEmpty(FeedbackMessage)) { %>
            <div class="kb-feedback <%= FeedbackType == "error" ? "is-error" : "is-success" %>"><%= FeedbackMessage %></div>
            <% } %>

            <section class="kb-panel">
                <h2 class="kb-panel-title">筛选</h2>
                <div class="kb-upload-row">
                    <div class="kb-field">
                        <span class="kb-label">日期</span>
                        <asp:TextBox ID="TxtDate" runat="server" CssClass="kb-input" TextMode="Date"></asp:TextBox>
                    </div>
                    <div class="kb-field">
                        <span class="kb-label">学号</span>
                        <asp:TextBox ID="TxtSnum" runat="server" CssClass="kb-input" placeholder="学号，留空不限"></asp:TextBox>
                    </div>
                    <div class="kb-field">
                        <span class="kb-label">内容关键字</span>
                        <asp:TextBox ID="TxtKeyword" runat="server" CssClass="kb-input" placeholder="对话内容包含，留空不限"></asp:TextBox>
                    </div>
                    <div class="kb-field">
                        <span class="kb-label">违规筛选</span>
                        <div class="kb-check" style="align-items:center;gap:0.5rem;padding:0.5rem 0;">
                            <asp:CheckBox ID="ChkRiskOnly" runat="server" Text="仅看违规" />
                        </div>
                    </div>
                    <div class="kb-field">
                        <span class="kb-label">&nbsp;</span>
                        <asp:Button ID="BtnQuery" runat="server" Text="查询" OnClick="BtnQuery_Click" CssClass="kb-btn kb-btn-primary" />
                    </div>
                </div>
                <p class="kb-note" style="margin-top: 0.6rem;">日期留空则显示全部学生的全部对话记录；勾选"仅看违规"只列出被判定的风险记录（越界分 &gt; 0）。</p>
            </section>

            <section class="kb-panel">
                <div class="kb-upload-row" style="margin-bottom: 0.85rem;">
                    <asp:Button ID="BtnBlock" runat="server" Text="断开选中学生（主动断开）" OnClick="BtnBlock_Click" CssClass="kb-btn kb-btn-danger" OnClientClick="return confirm('确定断开所选学生的 AI 对话？断开后学生无法继续提问，需手动恢复。');" />
                    <asp:Button ID="BtnRestore" runat="server" Text="恢复选中学生" OnClick="BtnRestore_Click" CssClass="kb-btn kb-btn-secondary" />
                    <span class="kb-note">已自动判定（提醒/断开）的记录会在列表中标记，点击"查看"可人工核对后决定是否恢复。</span>
                </div>

                <asp:GridView ID="GVLogs" runat="server"
                    AutoGenerateColumns="False" DataKeyNames="Sid,LogDate"
                    Width="100%" CellPadding="3" GridLines="None"
                    CssClass="kb-gridview"
                    OnRowDataBound="GVLogs_RowDataBound"
                    OnRowCommand="GVLogs_RowCommand"
                    EmptyDataText="当日暂无对话记录。">
                    <Columns>
                        <asp:TemplateField HeaderText="选择">
                            <HeaderTemplate>
                                <asp:CheckBox ID="ChkAll" runat="server" onclick="toggleAll(this);" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="ChkRow" runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="LogDate" HeaderText="日期" DataFormatString="{0:MM-dd}" />
                        <asp:BoundField DataField="Sgrade" HeaderText="年级" />
                        <asp:BoundField DataField="Sclass" HeaderText="班级" />
                        <asp:BoundField DataField="Snum" HeaderText="学号" />
                        <asp:BoundField DataField="Sname" HeaderText="姓名" />
                        <asp:BoundField DataField="MsgCount" HeaderText="消息数" />
                        <asp:BoundField DataField="RiskScore" HeaderText="越界分" />
                        <asp:TemplateField HeaderText="管控状态">
                            <ItemTemplate>
                                <span class="kb-badge" id="GuardBadge" runat="server">--</span>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="操作">
                            <ItemTemplate>
                                <asp:LinkButton ID="LbtnDetail" runat="server" CommandName="Detail"
                                    CommandArgument='<%# Eval("Sid") + "|" + Eval("LogDate", "{0:yyyy-MM-dd}") %>'
                                    Text="查看对话" CssClass="kb-btn kb-btn-secondary"></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </section>

            <% if (!string.IsNullOrEmpty(DetailHtml)) { %>
            <section class="kb-panel">
                <h2 class="kb-panel-title">对话详情（人工审核）</h2>
                <% if (!string.IsNullOrEmpty(DetailEvents)) { %>
                <div class="kb-detail-evt">自动判定事件：<%= DetailEvents %></div>
                <% } %>
                <div class="kb-detail"><%= DetailHtml %></div>
            </section>
            <% } %>
        </div>
    </div>

    <script type="text/javascript">
        function toggleAll(master) {
            var rows = document.querySelectorAll('#<%= GVLogs.ClientID %> input[id$="_ChkRow"]');
            for (var i = 0; i < rows.length; i++) {
                rows[i].checked = master.checked;
            }
        }
    </script>
</asp:Content>
