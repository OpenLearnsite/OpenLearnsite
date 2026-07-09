<%@ Page Title="" Language="C#" MasterPageFile="~/student/Stud.master" StylesheetTheme="Student" AutoEventWireup="true" CodeFile="mynewexam.aspx.cs" Inherits="Student_mynewexam" ResponseEncoding="utf-8" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Cphs" Runat="Server">
    <!-- Page Header -->
    <div class="flex items-center gap-4 mb-6 p-5 bg-gradient-to-r from-blue-600 to-indigo-600 rounded-2xl shadow text-white">
        <div class="w-12 h-12 rounded-xl bg-white/20 flex items-center justify-center flex-shrink-0">
            <svg class="w-7 h-7" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 5H7a2 2 0 00-2 2v12a2 2 0 002 2h10a2 2 0 002-2V7a2 2 0 00-2-2h-2M9 5a2 2 0 002 2h2a2 2 0 002-2M9 5a2 2 0 012-2h2a2 2 0 012 2m-6 9l2 2 4-4"/></svg>
        </div>
        <div class="min-w-0">
            <h2 class="text-xl font-bold tracking-tight truncate">我的测验</h2>
            <p class="text-blue-100 text-sm mt-0.5">查看你提交的所有课堂测验记录</p>
        </div>
    </div>

    <div class="grid grid-cols-1 lg:grid-cols-4 gap-6 lg:gap-8 w-full max-w-full">
        <!-- Main Content (Left Column) -->
        <div class="lg:col-span-3 space-y-8 overflow-hidden min-w-0">
            <div class="bg-white rounded-2xl shadow-sm border border-slate-200 overflow-hidden">
                <div class="px-5 py-4 border-b border-slate-100 flex items-center gap-2">
                    <span class="w-1.5 h-5 bg-blue-500 rounded-full inline-block"></span>
                    <h3 class="text-base font-bold text-slate-800">测验列表</h3>
                </div>
<div class="overflow-x-auto w-full">
    <asp:GridView ID="GridViewExams" runat="server" AllowPaging="True" OnPageIndexChanging="GridViewExams_PageIndexChanging"
        PageSize="15" Width="100%" SkinID="GridViewInfo"
        onrowdatabound="GridViewExams_RowDataBound" AutoGenerateColumns="False" EnableModelValidation="True"
        CssClass="w-full text-slate-600 bg-white min-w-[700px]">
        <Columns>
            <asp:TemplateField>
            <ItemTemplate>
                <div class="flex justify-center"><asp:Image ID="ImageLeaf" runat="server" ImageUrl="~/images/fruit.gif" Height="16px" /></div>
            </ItemTemplate>
            <ItemStyle Width="60px" />
            </asp:TemplateField>
            <asp:BoundField DataField="Ctitle" HeaderText="所属学案" >
            <HeaderStyle HorizontalAlign="Left" CssClass="bg-slate-50 font-semibold px-4 py-3" />
            <ItemStyle HorizontalAlign="Left" CssClass="px-4 py-2 text-sm text-slate-600 truncate max-w-[200px]" />
            </asp:BoundField>
            <asp:BoundField DataField="Mtitle" HeaderText="测验名称" >
            <HeaderStyle HorizontalAlign="Left" CssClass="bg-slate-50 font-semibold px-4 py-3" />
            <ItemStyle HorizontalAlign="Left" CssClass="px-4 py-2 font-medium text-slate-800" />
            </asp:BoundField>
            <asp:HyperLinkField DataNavigateUrlFields="Lid"
                DataNavigateUrlFormatString="../webform/preview.aspx?lid={0}" HeaderText="操作"
                Text="查看" Target="_blank">
            <HeaderStyle CssClass="bg-slate-50 font-semibold px-4 py-3" />
            <ItemStyle Width="140px" CssClass="px-4 py-2 font-medium text-blue-600 hover:text-blue-800 transition" />
            </asp:HyperLinkField>
            <asp:BoundField DataField="Ascore" HeaderText="得分">
            <HeaderStyle CssClass="bg-slate-50 font-semibold px-2 py-3" />
            <ItemStyle Width="60px" CssClass="text-center font-semibold text-emerald-600 px-2 py-2" />
            </asp:BoundField>
            <asp:BoundField DataField="Acredit" HeaderText="学分">
            <HeaderStyle CssClass="bg-slate-50 font-semibold px-2 py-3" />
            <ItemStyle Width="60px" CssClass="text-center text-orange-500 font-medium px-2 py-2" />
            </asp:BoundField>
            <asp:BoundField DataField="cobj" HeaderText="年级" >
            <HeaderStyle CssClass="bg-slate-50 font-semibold px-2 py-3 hidden sm:table-cell" />
            <ItemStyle Width="60px" CssClass="text-center text-slate-500 text-sm hidden sm:table-cell" />
            </asp:BoundField>
            <asp:BoundField DataField="cterm" HeaderText="学期" >
            <HeaderStyle CssClass="bg-slate-50 font-semibold px-2 py-3 hidden md:table-cell" />
            <ItemStyle Width="60px" CssClass="text-center text-slate-500 text-sm hidden md:table-cell" />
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
