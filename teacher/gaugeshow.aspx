<%@ Page Title="" Language="C#" MasterPageFile="~/teacher/Teach.master" StylesheetTheme="Teacher" AutoEventWireup="true" CodeFile="gaugeshow.aspx.cs" Inherits="Teacher_gaugeshow" ResponseEncoding="utf-8" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">
    <link href="../css/theme/teacher/admin-form.css" rel="stylesheet" />
    <link href="../css/theme/teacher/gauge-show.css" rel="stylesheet" />
    <style>
        /* 右上角「使用帮助」按钮：与教师端其它页面的 .qf-help 保持同一深黄样式 */
        .gauge-show-help {
            position: absolute;
            top: 1.25rem;
            right: 1.25rem;
            z-index: 3;
            display: inline-flex;
            align-items: center;
            padding: 8px 16px;
            border-radius: 10px;
            background: #C8A200;
            border: 1px solid #B08E00;
            color: #ffffff;
            font-size: 13px;
            font-weight: 700;
            text-decoration: none;
        }
        .gauge-show-help:hover { background: #B08E00; color: #ffffff; }
    </style>
    <div class="admin-form-page gauge-show-page">
        <div class="admin-form-shell">
            <section class="admin-form-hero">
                <asp:HyperLink ID="HLHelp" runat="server" NavigateUrl="~/help/teacher-gauge.html"
                    Target="_blank" CssClass="gauge-show-help" ToolTip="打开课堂评价使用帮助">使用帮助</asp:HyperLink>
                <div class="admin-form-hero-content">
                    <div class="admin-form-eyebrow">Student Self-Assessment</div>
                    <h1 class="admin-form-title">学生自评查看</h1>
                    <p class="admin-form-subtitle">按环节查看全班学生的自评明细：逐条档位、得分、提交时间与未填名单，可导出 Excel 留存。</p>
                </div>
            </section>

            <section class="admin-form-panel">
                <div class="admin-form-toolbar">
                    <div>
                        <h2 class="admin-form-section-title">筛选条件</h2>
                        <p class="admin-form-section-desc">下拉里只列出「已开启学生自评」的环节。选好环节与班级后点「查询」。</p>
                    </div>
                    <div class="admin-form-action-row">
                        <asp:Button ID="BtnShow" runat="server" Text="查询" ToolTip="重新读取当前条件下的自评明细"
                            OnClick="BtnShow_Click" CssClass="admin-form-btn admin-form-btn--primary" />
                        <asp:Button ID="BtnExcel" runat="server" Text="导出 Excel" ToolTip="把当前条件下的自评明细导出为 Excel"
                            OnClick="BtnExcel_Click" CssClass="admin-form-btn admin-form-btn--secondary" />
                    </div>
                </div>
                <div class="admin-form-grid">
                    <div class="admin-form-field admin-form-field-wide">
                        <label class="admin-form-label" for="<%= DDLLid.ClientID %>">环节</label>
                        <asp:DropDownList ID="DDLLid" runat="server" AutoPostBack="True"
                            OnSelectedIndexChanged="DDLLid_SelectedIndexChanged" CssClass="admin-form-select"></asp:DropDownList>
                    </div>
                    <div class="admin-form-field">
                        <label class="admin-form-label" for="<%= DDLgrade.ClientID %>">年级</label>
                        <asp:DropDownList ID="DDLgrade" runat="server" AutoPostBack="True"
                            OnSelectedIndexChanged="DDLgrade_SelectedIndexChanged" CssClass="admin-form-select"></asp:DropDownList>
                    </div>
                    <div class="admin-form-field">
                        <label class="admin-form-label" for="<%= DDLclass.ClientID %>">班级</label>
                        <asp:DropDownList ID="DDLclass" runat="server" CssClass="admin-form-select"></asp:DropDownList>
                    </div>
                </div>
            </section>

            <section class="admin-form-feedback">
                <asp:Label ID="Labelmsg" runat="server" SkinID="LabelMsgRed"></asp:Label>
            </section>

            <asp:Panel ID="PanelOverview" runat="server" Visible="false" CssClass="admin-form-panel">
                <h2 class="admin-form-section-title">自评概览</h2>
                <p class="admin-form-section-desc">统计对象是当前筛选班级的全部学生。</p>
                <div class="admin-form-kv">
                    <div class="admin-form-kv-item gauge-show-stat">
                        <span class="admin-form-kv-label">应交人数</span>
                        <span class="gauge-show-stat-value"><asp:Label ID="LabelTotal" runat="server"></asp:Label></span>
                    </div>
                    <div class="admin-form-kv-item gauge-show-stat">
                        <span class="admin-form-kv-label">已填人数</span>
                        <span class="gauge-show-stat-value gauge-show-stat-value--ok"><asp:Label ID="LabelDone" runat="server"></asp:Label></span>
                    </div>
                    <div class="admin-form-kv-item gauge-show-stat">
                        <span class="admin-form-kv-label">未填人数</span>
                        <span class="gauge-show-stat-value gauge-show-stat-value--warn"><asp:Label ID="LabelMissing" runat="server"></asp:Label></span>
                    </div>
                    <div class="admin-form-kv-item gauge-show-stat">
                        <span class="admin-form-kv-label">平均得分</span>
                        <span class="gauge-show-stat-value"><asp:Label ID="LabelAvg" runat="server"></asp:Label></span>
                    </div>
                    <div class="admin-form-kv-item gauge-show-stat">
                        <span class="admin-form-kv-label">单条满分</span>
                        <span class="gauge-show-stat-value"><asp:Label ID="LabelFull" runat="server"></asp:Label></span>
                    </div>
                </div>
            </asp:Panel>

            <asp:Panel ID="PanelItems" runat="server" Visible="false" CssClass="admin-form-panel">
                <h2 class="admin-form-section-title">本次评价条目</h2>
                <p class="admin-form-section-desc">明细表「逐条档位」列里的数字，就是下面这些条目的序号。</p>
                <asp:Literal ID="LitItems" runat="server" />
            </asp:Panel>

            <asp:Panel ID="PanelDetail" runat="server" Visible="false" CssClass="admin-form-panel">
                <h2 class="admin-form-section-title">自评明细</h2>
                <p class="admin-form-section-desc">只列出已提交自评的学生。鼠标悬停在档位上可看到该条目的完整描述。点「撤销」可删掉某生的这条自评记录，<b>他就能重新评价</b>。</p>
                <div class="admin-form-grid-wrap">
                    <asp:GridView ID="GVGauge" runat="server" AutoGenerateColumns="False" SkinID="GVmission"
                        Width="100%" EnableModelValidation="True" HorizontalAlign="Center"
                        EmptyDataText="当前班级还没有人提交自评。" OnRowDataBound="GVGauge_RowDataBound"
                        OnRowCommand="GVGauge_RowCommand">
                        <Columns>
                            <asp:BoundField HeaderText="序号" />
                            <asp:BoundField DataField="Snum" HeaderText="学号" />
                            <asp:BoundField DataField="Sname" HeaderText="姓名" />
                            <asp:TemplateField HeaderText="逐条档位">
                                <ItemTemplate>
                                    <asp:Literal ID="LitLevels" runat="server"></asp:Literal>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="Fscore" HeaderText="得分" />
                            <asp:BoundField DataField="FullScore" HeaderText="满分" />
                            <asp:TemplateField HeaderText="填写进度">
                                <ItemTemplate>
                                    <asp:Literal ID="LitProgress" runat="server"></asp:Literal>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="Fdate" HeaderText="提交时间" DataFormatString="{0:yyyy-MM-dd HH:mm}" />
                            <asp:TemplateField HeaderText="操作">
                                <ItemTemplate>
                                    <asp:LinkButton ID="BtnUndo" runat="server" CssClass="gauge-show-undo"
                                        CommandName="undo" CommandArgument='<%# Eval("Snum") %>'
                                        ToolTip="删掉这条自评记录，该生就能重新评价"
                                        OnClientClick="return confirm('确定撤销这名学生的自评吗？\n\n撤销后他就可以重新填写。');">撤销</asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </asp:Panel>

            <asp:Panel ID="PanelMissing" runat="server" Visible="false" CssClass="admin-form-panel">
                <h2 class="admin-form-section-title">未填名单</h2>
                <p class="admin-form-section-desc">当前班级里还没有提交自评的学生。</p>
                <asp:Literal ID="LitMissing" runat="server" />
            </asp:Panel>
        </div>
    </div>
</asp:Content>
