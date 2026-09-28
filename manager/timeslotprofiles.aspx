<%@ Page Title="" Language="C#" MasterPageFile="~/manager/Manage.master" AutoEventWireup="true" CodeFile="timeslotprofiles.aspx.cs" Inherits="Manager_timeslotprofiles" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">
    <link href="../css/theme/teacher/setting.css" rel="stylesheet" />
    <div class="mgr-page">
        <div class="mgr-shell">
            <div class="mgr-hero">
                <div class="mgr-hero__eyebrow">Time Slot Profiles</div>
                <h1 class="mgr-hero__title">学段作息设置</h1>
                <p class="mgr-hero__subtitle">设置小学/初中/高中各对应哪些年级。班级会按年级自动套用对应学段的作息时间；每节课的具体时间由教师在「课表管理 - 作息时间」中维护。</p>
                <div class="mgr-hero__meta">
                    <span class="mgr-chip">按年级区间对应</span>
                    <span class="mgr-chip">支持多个学段</span>
                    <span class="mgr-chip">节次时间由教师维护</span>
                </div>
            </div>

            <div class="mgr-card">
                <div class="mgr-card__head">
                    <h2 class="mgr-card__title">作息表档案</h2>
                    <p class="mgr-card__desc">例如：小学 1-6、初中 7-9、高中 10。建议区间不要重叠；如有重叠，系统按较窄的区间匹配。</p>
                </div>
                <div class="mgr-card__body">
                    <div class="mgr-section">
                        <div class="mgr-section__head">
                            <span class="mgr-section__title">新增学段</span>
                            <span class="mgr-section__hint">填写名称、年级区间与排序后点击添加。</span>
                        </div>
                        <div class="mgr-field">
                            <span class="mgr-label">名称</span>
                            <asp:TextBox ID="TextBoxName" runat="server" CssClass="mgr-input" Width="150px" placeholder="小学"></asp:TextBox>
                            <span class="mgr-label">年级</span>
                            <asp:TextBox ID="TextBoxGradeFrom" runat="server" CssClass="mgr-input" Width="64px" ToolTip="起始年级"></asp:TextBox>
                            <span class="mgr-label">至</span>
                            <asp:TextBox ID="TextBoxGradeTo" runat="server" CssClass="mgr-input" Width="64px" ToolTip="结束年级"></asp:TextBox>
                            <span class="mgr-label">排序</span>
                            <asp:TextBox ID="TextBoxOrder" runat="server" CssClass="mgr-input" Width="64px" Text="0"></asp:TextBox>
                            <asp:Button ID="BtnAdd" runat="server" Text="添加" CssClass="mgr-btn mgr-btn--primary" OnClick="BtnAdd_Click" />
                        </div>
                        <asp:Label ID="lblMessage" runat="server" Visible="false" style="display:block;margin-top:12px;padding:10px 12px;border-radius:10px;font-size:13px;"></asp:Label>
                    </div>

                    <div style="overflow-x:auto;">
                        <asp:GridView ID="GVProfiles" runat="server" AutoGenerateColumns="False" DataKeyNames="ProfileID"
                            CellPadding="6" Width="100%" GridLines="Horizontal" BorderColor="#e2e8f0"
                            OnRowEditing="GVProfiles_RowEditing" OnRowCancelingEdit="GVProfiles_RowCancelingEdit"
                            OnRowUpdating="GVProfiles_RowUpdating" OnRowDeleting="GVProfiles_RowDeleting"
                            EnableModelValidation="True">
                            <HeaderStyle BackColor="#f1f5f9" ForeColor="#334155" Font-Bold="True" />
                            <RowStyle BackColor="#ffffff" ForeColor="#334155" />
                            <AlternatingRowStyle BackColor="#f8fafc" />
                            <Columns>
                                <asp:BoundField DataField="ProfileID" HeaderText="编号" ReadOnly="true" ItemStyle-Width="70px" />
                                <asp:BoundField DataField="ProfileName" HeaderText="名称" />
                                <asp:BoundField DataField="GradeFrom" HeaderText="起始年级" ItemStyle-Width="100px" />
                                <asp:BoundField DataField="GradeTo" HeaderText="结束年级" ItemStyle-Width="100px" />
                                <asp:BoundField DataField="DisplayOrder" HeaderText="排序" ItemStyle-Width="80px" />
                                <asp:TemplateField HeaderText="节次数" ItemStyle-Width="80px">
                                    <ItemTemplate><%# Eval("SlotCount") %></ItemTemplate>
                                </asp:TemplateField>
                                <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" HeaderText="操作" ItemStyle-Width="120px" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
