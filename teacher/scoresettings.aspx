<%@ Page Language="C#" AutoEventWireup="true" CodeFile="scoresettings.aspx.cs" Inherits="Teacher_scoresettings" MasterPageFile="~/teacher/Teach.master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="Content" runat="Server">
    <div class="p-6">
        <div class="mb-6">
            <h1 class="text-2xl font-bold text-slate-800 mb-2">综合得分比例设置</h1>
            <p class="text-slate-500">设置表现分、作业分、测验分、签到分在综合得分中所占的比例</p>
        </div>

        <div class="bg-slate-50 rounded-xl p-6 border border-slate-200">
            <div class="space-y-6">
                <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6">
                    <div class="bg-white rounded-xl p-5 shadow-sm border border-slate-200">
                        <label class="block text-sm font-semibold text-slate-700 mb-3">表现分权重</label>
                        <div class="flex items-center gap-3">
                            <asp:TextBox ID="txtAttitude" runat="server" CssClass="flex-1 text-center text-2xl font-bold" MaxLength="5"></asp:TextBox>
                            <span class="text-lg font-semibold text-slate-600">%</span>
                        </div>
                        <p class="text-xs text-slate-400 mt-2">学生课堂表现得分所占比例</p>
                    </div>

                    <div class="bg-white rounded-xl p-5 shadow-sm border border-slate-200">
                        <label class="block text-sm font-semibold text-slate-700 mb-3">作业分权重</label>
                        <div class="flex items-center gap-3">
                            <asp:TextBox ID="txtWork" runat="server" CssClass="flex-1 text-center text-2xl font-bold" MaxLength="5"></asp:TextBox>
                            <span class="text-lg font-semibold text-slate-600">%</span>
                        </div>
                        <p class="text-xs text-slate-400 mt-2">学生作业完成得分所占比例</p>
                    </div>

                    <div class="bg-white rounded-xl p-5 shadow-sm border border-slate-200">
                        <label class="block text-sm font-semibold text-slate-700 mb-3">测验分权重</label>
                        <div class="flex items-center gap-3">
                            <asp:TextBox ID="txtExam" runat="server" CssClass="flex-1 text-center text-2xl font-bold" MaxLength="5"></asp:TextBox>
                            <span class="text-lg font-semibold text-slate-600">%</span>
                        </div>
                        <p class="text-xs text-slate-400 mt-2">学生测验考试得分所占比例</p>
                    </div>

                    <div class="bg-white rounded-xl p-5 shadow-sm border border-slate-200">
                        <label class="block text-sm font-semibold text-slate-700 mb-3">签到分权重</label>
                        <div class="flex items-center gap-3">
                            <asp:TextBox ID="txtSignIn" runat="server" CssClass="flex-1 text-center text-2xl font-bold" MaxLength="5"></asp:TextBox>
                            <span class="text-lg font-semibold text-slate-600">%</span>
                        </div>
                        <p class="text-xs text-slate-400 mt-2">学生课堂签到得分所占比例</p>
                    </div>
                </div>

                <div class="bg-gradient-to-r from-blue-50 to-indigo-50 rounded-xl p-4 border border-blue-200">
                    <div class="flex items-center justify-between">
                        <div class="flex items-center gap-3">
                            <svg class="w-5 h-5 text-blue-600" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 19v-6a2 2 0 00-2-2H5a2 2 0 00-2 2v6a2 2 0 002 2h2a2 2 0 002-2zm0 0V9a2 2 0 012-2h2a2 2 0 012 2v10m-6 0a2 2 0 002 2h2a2 2 0 002-2m0 0V5a2 2 0 012-2h2a2 2 0 012 2v14a2 2 0 01-2 2h-2a2 2 0 01-2-2z"></path>
                            </svg>
                            <span class="text-sm font-medium text-slate-700">当前权重总和</span>
                        </div>
                        <div class="flex items-center gap-2">
                            <asp:Label ID="lblTotal" runat="server" CssClass="text-xl font-bold" Text="100"></asp:Label>
                            <span class="text-slate-500">%</span>
                        </div>
                    </div>
                </div>

                <div class="bg-amber-50 rounded-xl p-5 border border-amber-200">
                    <label class="block text-sm font-semibold text-slate-700 mb-4">算分方式</label>
                    <div class="space-y-3">
                        <label class="flex items-center gap-3 cursor-pointer">
                            <asp:RadioButton ID="rdoProportion" runat="server" GroupName="CalculateType" Value="proportion" />
                            <div>
                                <div class="font-medium text-slate-800">按比例算分</div>
                                <div class="text-xs text-slate-500">综合得分 = 表现分×权重 + 作业分×权重 + 测验分×权重 + 签到分×权重</div>
                            </div>
                        </label>
                        <label class="flex items-center gap-3 cursor-pointer">
                            <asp:RadioButton ID="rdoCumulative" runat="server" GroupName="CalculateType" Value="cumulative" Checked="true" />
                            <div>
                                <div class="font-medium text-slate-800">累计加分</div>
                                <div class="text-xs text-slate-500">综合得分 = 表现分 + 作业分 + 测验分 + 签到分（各项直接累加）</div>
                            </div>
                        </label>
                    </div>
                </div>

                <div class="flex gap-4">
                    <asp:Button ID="btnSave" runat="server" Text="保存设置" CssClass="flex-1 bg-blue-600 hover:bg-blue-700 text-white font-semibold py-3 px-6 rounded-xl transition-all shadow-lg hover:shadow-xl" OnClick="btnSave_Click" />
                    <asp:Button ID="btnReset" runat="server" Text="恢复默认" CssClass="px-6 py-3 bg-slate-100 hover:bg-slate-200 text-slate-700 font-semibold rounded-xl transition-all" OnClick="btnReset_Click" />
                </div>
            </div>
        </div>

        <div class="mt-6 bg-white rounded-xl p-6 border border-slate-200">
            <h2 class="text-lg font-semibold text-slate-800 mb-4">综合得分计算公式</h2>
            <div class="bg-slate-50 rounded-lg p-4 font-mono text-sm text-slate-700">
                综合得分 = 表现分 × <asp:Label ID="lblAttitudeFormula" runat="server" Text="30%"></asp:Label> + 作业分 × <asp:Label ID="lblWorkFormula" runat="server" Text="40%"></asp:Label> + 测验分 × <asp:Label ID="lblExamFormula" runat="server" Text="20%"></asp:Label> + 签到分 × <asp:Label ID="lblSignInFormula" runat="server" Text="10%"></asp:Label>
            </div>
            <p class="mt-4 text-sm text-slate-500">
                <strong>说明：</strong>各项比例之和必须等于100%。当某项没有数据时（如没有作业或测验），系统会使用默认值50分进行计算。调整比例可以帮助教师根据实际教学情况灵活控制学生的综合得分。
            </p>
        </div>

        <asp:Label ID="lblMessage" runat="server" CssClass="mt-4 block px-4 py-3 rounded-lg" Visible="false"></asp:Label>
    </div>
</asp:Content>