<%@ Page Title="" Language="C#" MasterPageFile="~/student/Stud.master" StylesheetTheme="Student" AutoEventWireup="true" CodeFile="mylesson.aspx.cs" Inherits="Student_mylesson" ResponseEncoding="utf-8" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Cphs" Runat="Server">
    <div class="max-w-6xl mx-auto">
    <!-- Page Header -->
    <div class="flex items-center gap-4 mb-6 p-5 bg-gradient-to-r from-blue-600 to-indigo-600 rounded-2xl shadow text-white">
        <div class="w-14 h-14 rounded-xl bg-white/20 flex items-center justify-center flex-shrink-0">
            <svg class="w-8 h-8" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 6.253v13m0-13C10.832 5.477 9.246 5 7.5 5S4.168 5.477 3 6.253v13C4.168 18.477 5.754 18 7.5 18s3.332.477 4.5 1.253m0-13C13.168 5.477 14.754 5 16.5 5c1.747 0 3.332.477 4.5 1.253v13C19.832 18.477 18.247 18 16.5 18c-1.746 0-3.332.477-4.5 1.253"/></svg>
        </div>
        <div class="min-w-0">
            <h2 class="text-2xl font-bold tracking-tight truncate">已学学案</h2>
            <p class="text-blue-100 text-sm mt-1">按课堂活动列出你已学的学案，可进入活动查看或继续完成</p>
        </div>
    </div>

    <div class="bg-white rounded-2xl shadow-sm border border-slate-200 overflow-hidden">
        <div class="px-5 py-4 border-b border-slate-100 flex items-center gap-2 flex-wrap">
            <span class="w-1.5 h-5 bg-blue-500 rounded-full inline-block"></span>
            <h3 class="text-base font-bold text-slate-800">学案列表</h3>
            <div class="ml-auto flex items-center gap-2 text-sm text-slate-500">
                <span>类型</span>
                <asp:DropDownList ID="DDLtypeFilter" runat="server" AutoPostBack="True"
                    OnSelectedIndexChanged="DDLtypeFilter_SelectedIndexChanged"
                    CssClass="px-2 py-1.5 border border-slate-300 rounded-md bg-white text-sm text-slate-700 focus:outline-none focus:ring-2 focus:ring-blue-500">
                </asp:DropDownList>
            </div>
        </div>
        <div class="overflow-x-auto w-full">
            <%-- 类型筛选需要覆盖全部已学学案：关闭分页，避免下拉出现当前页看不到的类型 --%>
            <asp:GridView ID="GridViewlessons" runat="server" AllowPaging="False"
                OnPageIndexChanging="GridViewlessons_PageIndexChanging"
                OnDataBound="GridViewlessons_DataBound"
                DataKeyNames="Cid"
                PageSize="15" Width="100%" SkinID="GridViewInfo"
                AutoGenerateColumns="False" EnableModelValidation="True"
                EmptyDataText="暂无已学学案"
                CssClass="w-full text-slate-600 bg-white min-w-[640px]">
                <Columns>
                    <asp:TemplateField HeaderText="学案名称">
                        <ItemTemplate>
                            <asp:Literal ID="LitCtitle" runat="server" Text='<%# Eval("Ctitle") %>' />
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" CssClass="bg-slate-50 font-semibold px-4 py-3" />
                        <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" CssClass="px-4 py-3 font-medium text-slate-800 border-r border-slate-100" />
                    </asp:TemplateField>
                    <asp:BoundField DataField="Ltitle" HeaderText="课堂内容">
                        <HeaderStyle HorizontalAlign="Left" CssClass="bg-slate-50 font-semibold px-4 py-3" />
                        <ItemStyle HorizontalAlign="Left" CssClass="px-4 py-2 text-sm text-slate-600" />
                    </asp:BoundField>
                    <asp:BoundField DataField="TypeName" HeaderText="类型">
                        <HeaderStyle HorizontalAlign="Center" CssClass="bg-slate-50 font-semibold px-4 py-3" />
                        <ItemStyle HorizontalAlign="Center" Width="110px" CssClass="px-4 py-2 text-sm text-slate-600 whitespace-nowrap" />
                    </asp:BoundField>
                    <asp:TemplateField HeaderText="查看">
                        <ItemTemplate>
                            <asp:HyperLink ID="HLview" runat="server" NavigateUrl='<%# Eval("ViewUrl") %>'
                                Text="进入活动" CssClass="font-medium text-blue-600 hover:text-blue-800 transition" />
                        </ItemTemplate>
                        <HeaderStyle CssClass="bg-slate-50 font-semibold px-4 py-3" />
                        <ItemStyle Width="160px" CssClass="px-4 py-2" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="学分">
                        <ItemTemplate>
                            <asp:Literal ID="LitCredit" runat="server" Text='<%# Eval("CreditHtml") %>' />
                        </ItemTemplate>
                        <HeaderStyle CssClass="bg-slate-50 font-semibold px-2 py-3" />
                        <ItemStyle Width="130px" CssClass="text-center px-2 py-2" />
                    </asp:TemplateField>
                </Columns>
                <PagerTemplate>
                    <div class="flex items-center justify-between px-4 py-3 bg-slate-50 border-t border-slate-200 sm:px-6">
                        <div class="text-sm text-slate-500">
                            第<asp:Label ID="lblPageIndex" runat="server" CssClass="font-medium text-slate-900 mx-1"
                                Text="<%# ((GridView)Container.Parent.Parent).PageIndex + 1 %>"></asp:Label>
                            页 / 共<asp:Label ID="lblPageCount" runat="server" CssClass="font-medium text-slate-900 mx-1"
                                Text="<%# ((GridView)Container.Parent.Parent).PageCount %>"></asp:Label>
                            页
                        </div>
                        <div class="flex gap-2">
                            <asp:LinkButton ID="btnFirst" runat="server" CausesValidation="False"
                                CommandArgument="First" CommandName="Page" CssClass="px-3 py-1 text-sm border border-slate-300 rounded-md hover:bg-slate-100 transition text-slate-600" Text="首页"></asp:LinkButton>
                            <asp:LinkButton ID="btnPrev" runat="server" CausesValidation="False"
                                CommandArgument="Prev" CommandName="Page" CssClass="px-3 py-1 text-sm border border-slate-300 rounded-md hover:bg-slate-100 transition text-slate-600" Text="上一页"></asp:LinkButton>
                            <asp:LinkButton ID="btnNext" runat="server" CausesValidation="False"
                                CommandArgument="Next" CommandName="Page" CssClass="px-3 py-1 text-sm border border-slate-300 rounded-md hover:bg-slate-100 transition text-slate-600" Text="下一页"></asp:LinkButton>
                            <asp:LinkButton ID="btnLast" runat="server" CausesValidation="False"
                                CommandArgument="Last" CommandName="Page" CssClass="px-3 py-1 text-sm border border-slate-300 rounded-md hover:bg-slate-100 transition text-slate-600" Text="尾页"></asp:LinkButton>
                        </div>
                    </div>
                </PagerTemplate>
                <RowStyle Height="44px" CssClass="border-b border-slate-100 hover:bg-slate-50 transition" />
            </asp:GridView>
        </div>
    </div>
    </div>
</asp:Content>
