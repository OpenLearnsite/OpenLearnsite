<%@ Page Title="" Language="C#" MasterPageFile="~/student/Stud.master" StylesheetTheme="Student" AutoEventWireup="true" CodeFile="mygauge.aspx.cs" Inherits="Student_mygauge" ResponseEncoding="utf-8" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Cphs" Runat="Server">
    <!-- Page Header -->
    <div class="flex items-center gap-4 mb-6 p-5 bg-gradient-to-r from-blue-600 to-indigo-600 rounded-2xl shadow text-white">
        <div class="w-12 h-12 rounded-xl bg-white/20 flex items-center justify-center flex-shrink-0">
            <svg class="w-7 h-7" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 19v-6a2 2 0 00-2-2H5a2 2 0 00-2 2v6a2 2 0 002 2h2a2 2 0 002-2zm0 0V9a2 2 0 012-2h2a2 2 0 012 2v10m-6 0a2 2 0 002 2h2a2 2 0 002-2m0 0V5a2 2 0 012-2h2a2 2 0 012 2v14a2 2 0 01-2 2h-2a2 2 0 01-2-2z"/></svg>
        </div>
        <div class="min-w-0">
            <h2 class="text-xl font-bold tracking-tight truncate">学习评价</h2>
            <p class="text-blue-100 text-sm mt-0.5">按课时查看每一课的总评、等第与作品得分，点击课时学案进入详细评价</p>
        </div>
    </div>

    <div class="grid grid-cols-1 lg:grid-cols-4 gap-6 lg:gap-8 w-full max-w-full">
        <!-- Main Content (Left Column) -->
        <div class="lg:col-span-3 space-y-8 overflow-hidden min-w-0">
            <div class="bg-white rounded-2xl shadow-sm border border-slate-200 overflow-hidden">
                <div class="px-5 py-4 border-b border-slate-100 flex items-center gap-2">
                    <span class="w-1.5 h-5 bg-blue-500 rounded-full inline-block"></span>
                    <h3 class="text-base font-bold text-slate-800">评价列表</h3>
                </div>
<div class="overflow-x-auto w-full">
    <asp:GridView ID="GridViewGauge" runat="server" AllowPaging="True" OnPageIndexChanging="GridViewGauge_PageIndexChanging"
        PageSize="15" Width="100%" SkinID="GridViewInfo"
        onrowdatabound="GridViewGauge_RowDataBound" AutoGenerateColumns="False" EnableModelValidation="True"
        CssClass="w-full text-slate-600 bg-white min-w-[700px]">
        <Columns>
            <asp:BoundField DataField="Cks" HeaderText="课时">
            <HeaderStyle CssClass="bg-slate-50 font-semibold px-4 py-3" />
            <ItemStyle Width="90px" HorizontalAlign="Center" CssClass="px-4 py-2 text-sm text-slate-500" />
            </asp:BoundField>
            <asp:HyperLinkField DataNavigateUrlFields="Cid"
                DataNavigateUrlFormatString="mycoursegauge.aspx?cid={0}" DataTextField="Ctitle" HeaderText="课时学案">
            <HeaderStyle HorizontalAlign="Left" CssClass="bg-slate-50 font-semibold px-4 py-3" />
            <ItemStyle HorizontalAlign="Left" CssClass="px-4 py-2 font-medium text-blue-600 hover:text-blue-800 transition truncate max-w-[240px]" />
            </asp:HyperLinkField>
            <asp:BoundField DataField="Total" HeaderText="本课总评">
            <HeaderStyle CssClass="bg-slate-50 font-semibold px-2 py-3" />
            <ItemStyle Width="100px" HorizontalAlign="Center" CssClass="text-center font-semibold text-emerald-600 px-2 py-2" />
            </asp:BoundField>
            <asp:BoundField DataField="Grade" HeaderText="等第">
            <HeaderStyle CssClass="bg-slate-50 font-semibold px-2 py-3" />
            <ItemStyle Width="90px" HorizontalAlign="Center" CssClass="text-center font-semibold text-indigo-600 px-2 py-2" />
            </asp:BoundField>
            <asp:BoundField DataField="Work" HeaderText="作品">
            <HeaderStyle CssClass="bg-slate-50 font-semibold px-2 py-3" />
            <ItemStyle Width="100px" HorizontalAlign="Center" CssClass="text-center text-orange-500 font-medium px-2 py-2" />
            </asp:BoundField>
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
        <EmptyDataTemplate>
            <div class="px-6 py-12 text-center text-sm text-slate-500">本学期还没有可以查看的课时评价。</div>
        </EmptyDataTemplate>
        <RowStyle Height="44px" CssClass="border-b border-slate-100 hover:bg-slate-50 transition" />
    </asp:GridView>
</div>
            </div>
        </div>

        <!-- Sidebar (Right Column) - empty placeholder for layout balance -->
        <div class="lg:col-span-1">
        </div>
    </div>
</asp:Content>
