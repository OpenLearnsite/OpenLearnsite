<%@ Page Title="" Language="C#" MasterPageFile="~/student/Stud.master"  StylesheetTheme="Student"  AutoEventWireup="true" CodeFile="alltyper.aspx.cs" Inherits="Student_alltyper" ResponseEncoding="utf-8" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Cphs" Runat="Server">
<div class="w-full max-w-full mx-auto space-y-6">
    <div class="bg-white rounded-2xl shadow-sm border border-slate-200/60 p-6 sm:p-10 text-center">
        <h2 class="text-3xl font-extrabold text-slate-800 mb-6 flex items-center justify-center gap-3">
            <span class="text-4xl">👑</span> 中文输入英雄榜
        </h2>
        
        <div class="mb-8 flex justify-center items-center gap-3">
            <span class="text-slate-600 font-medium whitespace-nowrap">排版显示:</span>
            <asp:DropDownList ID="DDLselect" runat="server" AutoPostBack="True" 
                onselectedindexchanged="DDLselect_SelectedIndexChanged"
                CssClass="bg-slate-50 border border-slate-300 text-slate-700 text-sm rounded-lg focus:ring-blue-500 focus:border-blue-500 block p-2 cursor-pointer outline-none transition">
                <asp:ListItem Value="1">全校排行显示</asp:ListItem>
                <asp:ListItem Value="2">年级排行显示</asp:ListItem>
                <asp:ListItem Selected="True" Value="3">班级排行显示</asp:ListItem>
            </asp:DropDownList>
        </div>

        <div class="overflow-x-auto bg-white rounded-xl border border-slate-200">
            <asp:GridView ID="GVTyper" runat="server" AutoGenerateColumns="False" CellPadding="0" 
                Width="100%" PageSize="40" 
                OnRowDataBound="GVTyper_RowDataBound" AllowPaging="True" 
                onpageindexchanging="GVTyper_PageIndexChanging" SkinID="GridViewInfo" 
                        EnableModelValidation="True" CssClass="w-full text-slate-600 text-sm">
                <Columns>
                    <asp:BoundField HeaderText="名次">
                        <HeaderStyle CssClass="bg-slate-50 font-semibold px-4 py-3 text-center" />
                        <ItemStyle CssClass="text-center py-2.5 font-medium text-slate-500" />
                    </asp:BoundField>
                    <asp:BoundField DataField="Ptid" HeaderText="文章">
                        <HeaderStyle HorizontalAlign="Left" CssClass="bg-slate-50 font-semibold px-4 py-3" />
                        <ItemStyle HorizontalAlign="Left" CssClass="py-2.5 font-medium" />
                    </asp:BoundField>
                    <asp:BoundField DataField="Psnum" HeaderText="学号">
                        <HeaderStyle CssClass="bg-slate-50 font-semibold px-4 py-3 text-center" />
                        <ItemStyle CssClass="text-center py-2.5 font-mono text-slate-500" />
                    </asp:BoundField>
                    <asp:BoundField DataField="Sname" HeaderText="姓名">
                        <HeaderStyle HorizontalAlign="Left" CssClass="bg-slate-50 font-semibold px-4 py-3" />
                        <ItemStyle HorizontalAlign="Left" CssClass="py-2.5 font-bold text-slate-800" />
                    </asp:BoundField>
                    <asp:BoundField DataField="Sgrade" HeaderText="年级">
                        <HeaderStyle CssClass="bg-slate-50 font-semibold px-4 py-3 text-center" />
                        <ItemStyle CssClass="text-center py-2.5" />
                    </asp:BoundField>
                    <asp:BoundField DataField="Sclass" HeaderText="班级">
                        <HeaderStyle CssClass="bg-slate-50 font-semibold px-4 py-3 text-center" />
                        <ItemStyle CssClass="text-center py-2.5" />
                    </asp:BoundField>
                    <asp:BoundField DataField="Pscore" HeaderText="速度">
                        <HeaderStyle HorizontalAlign="Left" CssClass="bg-slate-50 font-semibold px-4 py-3" />
                        <ItemStyle HorizontalAlign="Left" CssClass="py-2.5 font-bold text-blue-600 text-base" />
                    </asp:BoundField>
                    <asp:BoundField DataField="Ptype" HeaderText="次数">
                        <HeaderStyle HorizontalAlign="Left" CssClass="bg-slate-50 font-semibold px-4 py-3" />
                        <ItemStyle HorizontalAlign="Left" CssClass="py-2.5 font-medium text-slate-500 text-center" />
                    </asp:BoundField>
                    <asp:BoundField DataField="Pip" HeaderText=" IP ">
                        <HeaderStyle HorizontalAlign="Left" CssClass="bg-slate-50 font-semibold px-4 py-3 hidden md:table-cell" />
                        <ItemStyle HorizontalAlign="Left" CssClass="py-2.5 text-xs text-slate-400 font-mono hidden md:table-cell" />
                    </asp:BoundField>
                    <asp:BoundField DataField="Pdate" HeaderText="日期">
                        <HeaderStyle HorizontalAlign="Left" CssClass="bg-slate-50 font-semibold px-4 py-3 hidden sm:table-cell" />
                        <ItemStyle Width="120px" HorizontalAlign="Left" CssClass="py-2.5 text-xs text-slate-400 hidden sm:table-cell" />
                    </asp:BoundField>
                </Columns>
                <PagerTemplate>
                    <div class="flex items-center justify-between px-4 py-3 bg-slate-50 border-t border-slate-200">
                        <div class="text-sm text-slate-500">
                            第 <asp:Label ID="lblPageIndex" runat="server" CssClass="font-medium text-slate-900 mx-0.5" Text="<%# ((GridView)Container.Parent.Parent).PageIndex + 1 %>"></asp:Label> /
                            <asp:Label ID="lblPageCount" runat="server" CssClass="font-medium text-slate-900 mx-0.5" Text="<%# ((GridView)Container.Parent.Parent).PageCount %>"></asp:Label> 页
                        </div>
                        <div class="flex gap-2">
                            <asp:LinkButton ID="btnFirst" runat="server" CausesValidation="False" CommandArgument="First"
                                CommandName="Page" CssClass="px-3 py-1.5 text-sm border border-slate-300 rounded-md hover:bg-slate-100 transition text-slate-600 font-medium bg-white" Text="首页"></asp:LinkButton>
                            <asp:LinkButton ID="btnPrev" runat="server" CausesValidation="False" CommandArgument="Prev"
                                CommandName="Page" CssClass="px-3 py-1.5 text-sm border border-slate-300 rounded-md hover:bg-slate-100 transition text-slate-600 font-medium bg-white" Text="上页"></asp:LinkButton>
                            <asp:LinkButton ID="btnNext" runat="server" CausesValidation="False" CommandArgument="Next"
                                CommandName="Page" CssClass="px-3 py-1.5 text-sm border border-slate-300 rounded-md hover:bg-slate-100 transition text-slate-600 font-medium bg-white" Text="下页"></asp:LinkButton>
                            <asp:LinkButton ID="btnLast" runat="server" CausesValidation="False" CommandArgument="Last"
                                CommandName="Page" CssClass="px-3 py-1.5 text-sm border border-slate-300 rounded-md hover:bg-slate-100 transition text-slate-600 font-medium bg-white" Text="尾页"></asp:LinkButton>
                        </div>
                    </div>
                </PagerTemplate>
                <RowStyle CssClass="border-b border-slate-100 hover:bg-slate-50 transition" />
            </asp:GridView>
        </div>
        
        <div class="mt-8">
            <asp:HyperLink ID="HLtyperank" runat="server" NavigateUrl="~/student/typerank.aspx" 
                Target="_blank" CssClass="inline-flex items-center justify-center gap-2 rounded-md text-sm font-medium transition-colors focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-offset-2 bg-yellow-500 text-white hover:bg-yellow-600 shadow-sm px-8 py-3">
                ⚔️ 打字擂台榜
            </asp:HyperLink>
        </div>
    </div>
</div>
</asp:Content>
