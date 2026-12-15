<%@ Page Title="" Language="C#" MasterPageFile="~/teacher/Teach.master" AutoEventWireup="true" CodeFile="qfdetail.aspx.cs" Inherits="Teacher_qfdetail" ResponseEncoding="utf-8" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">
<style>
    .qfd-page { padding: 18px; }
    .qfd-head { margin-bottom: 14px; }
    .qfd-head h1 { margin: 0 0 6px; font-size: 22px; color: #0f172a; }
    .qfd-sub { margin: 0; color: #64748b; font-size: 13px; line-height: 1.7; }
    .qfd-msg { padding: 10px 14px; border-radius: 8px; font-size: 13px; font-weight: 600; margin-bottom: 14px; }
    .qfd-msg--info { background: #eff6ff; color: #1d4ed8; border: 1px solid #bfdbfe; }
    .qfd-msg--error { background: #fef2f2; color: #dc2626; border: 1px solid #fecaca; }
    .qfd-card { background: #fff; border: 1px solid #e2e8f0; border-radius: 12px; overflow: hidden; }
    .qfd-bar { display: flex; align-items: center; gap: 10px; flex-wrap: wrap; padding: 12px 14px; border-bottom: 1px solid #f1f5f9; background: #f8fafc; }
    .qfd-bar .qfd-sp { flex: 1; }
    /* 强制换行：放在「显示姓名」勾选框后，让后面的班级/学号/姓名等控件另起一行 */
    .qfd-bar .qfd-br { flex-basis: 100%; height: 0; }
    .qfd-btn { display: inline-block; padding: 6px 13px; border-radius: 8px; font-size: 13px; font-weight: 600; cursor: pointer; border: 1px solid #dbe3ef; background: #fff; color: #334155; text-decoration: none; }
    .qfd-btn:hover { background: #f1f5f9; }
    .qfd-btn--danger { color: #b91c1c; border-color: #fca5a5; }
    .qfd-btn--danger:hover { background: #fef2f2; }
    .qfd-select { padding: 6px 9px; border: 1px solid #cbd5e1; border-radius: 8px; font-size: 13px; background: #fff; color: #0f172a; max-width: 320px; }
    .qfd-select--sm { max-width: 130px; }
    .qfd-pick { display: inline-flex; align-items: center; gap: 4px; font-size: 13px; color: #475569; }
    .qfd-score { display: inline-flex; align-items: center; gap: 8px; font-size: 13px; font-weight: 600; color: #475569; }
    .qfd-score-btns { display: inline-flex; align-items: center; gap: 4px; }
    .qfd-score-btn { padding: 4px 11px; }
    .qfd-score-btn--on { background: #2563eb; border-color: #2563eb; color: #fff; }
    .qfd-score-btn--on:hover { background: #1d4ed8; }
    .qfd-score-tip { font-weight: 400; color: #64748b; }
    .qfd-meta { padding: 10px 14px; font-size: 13px; color: #334155; border-bottom: 1px solid #f1f5f9; line-height: 1.9; }
    .qfd-meta b { color: #0f172a; }
    .qfd-meta .qfd-empty { color: #94a3b8; }
    .qfd-note { margin-left: 8px; color: #94a3b8; font-size: 12px; }
    .qfd-frame { width: 100%; height: 76vh; border: 0; display: block; background: #fff; }
    /* 「显示未上交名单」：样式参考 webform/Analysis.aspx 的未测验学生名单 */
    .qfd-missing-chk { display: inline-flex; align-items: center; gap: 4px; font-size: 13px; color: #475569; }
    .qfd-missing { padding: 10px 14px; border-bottom: 1px solid #f1f5f9; background: #fff; }
    .qfd-missing-h { font-size: 13px; font-weight: 700; color: #334155; margin-bottom: 8px; }
    .qfd-missing-legend { font-weight: 400; color: #94a3b8; font-size: 12px; margin-left: 6px; }
    .qfd-error-list { display: flex; flex-wrap: wrap; gap: 6px; }
    .qfd-error-tag { background: #fee2e2; color: #991b1b; padding: 3px 10px; border-radius: 8px; font-size: 12px; }
    .qfd-error-tag.not-signed { background: #f1f5f9; color: #94a3b8; }
    .qfd-no-missing { color: #94a3b8; font-style: italic; font-size: 13px; }
</style>

<div class="qfd-page">
    <div class="qfd-head">
        <h1>学生详细收集页</h1>
        <p class="qfd-sub">按收集页原样查看某个学生填写的具体内容，可按「班级 / 学号 / 姓名」分别筛选，或用上一个/下一个切换学生；并可为该学生在本次收集表打「数据分」（点击 A–E 任一等级即保存，并自动切到下一个学生，A 最高、E 最低）。打过分的学生会被锁定、不能重新提交，点「取消打分」可以退回未打分状态。</p>
    </div>

    <asp:Literal ID="LitFeedback" runat="server" />

    <asp:Panel ID="PanelDetail" runat="server" Visible="false">
        <div class="qfd-card">
            <div class="qfd-bar">
                <asp:HyperLink ID="HLBack" runat="server" CssClass="qfd-btn" Text="返回收集表管理" />
                <asp:HyperLink ID="HLstudent" runat="server" CssClass="qfd-btn" Text="打开学生收集页" Target="_blank" />
                <asp:CheckBox ID="ChkMissing" runat="server" CssClass="qfd-missing-chk"
                    Text="显示未上交名单" AutoPostBack="true" OnCheckedChanged="ChkMissing_CheckedChanged"
                    ToolTip="列出本班还没有提交这张收集表的学生：红底＝今天已签到但没交，灰底＝今天未签到" />
                <asp:CheckBox ID="ChkShowName" runat="server" CssClass="qfd-missing-chk" Checked="true"
                    Text="显示姓名" AutoPostBack="true" OnCheckedChanged="ChkShowName_CheckedChanged"
                    ToolTip="勾选＝姓名下拉显示学生姓名；不勾选＝用作品1、作品2…代替，便于盲评" />
                <span class="qfd-pick">
                    <asp:CheckBox ID="ChkShowSnum" runat="server" CssClass="qfd-missing-chk" Checked="true"
                        Text="显示学号" AutoPostBack="true" OnCheckedChanged="ChkShowSnum_CheckedChanged"
                        ToolTip="勾选＝显示学号下拉；不勾选＝隐藏学号下拉，便于盲评" />
                </span>
                <span class="qfd-pick">排序
                    <asp:DropDownList ID="DDLSort" runat="server" CssClass="qfd-select qfd-select--sm" AutoPostBack="true"
                        OnSelectedIndexChanged="DDLSort_SelectedIndexChanged" ToolTip="决定学号 / 姓名下拉里学生的排列顺序">
                        <asp:ListItem Value="0" Text="时间排序" />
                        <asp:ListItem Value="1" Text="学号排序" Selected="true" />
                        <asp:ListItem Value="2" Text="IP排序" />
                        <asp:ListItem Value="3" Text="小组排序" />
                        <asp:ListItem Value="4" Text="机号排序" />
                    </asp:DropDownList>
                </span>
                <span class="qfd-br"></span>
                <span class="qfd-sp"></span>
                <span class="qfd-pick">班级
                    <asp:DropDownList ID="DDLClass" runat="server" CssClass="qfd-select qfd-select--sm" AutoPostBack="true" />
                </span>
                <span id="SpanSnum" runat="server" class="qfd-pick">学号
                    <asp:DropDownList ID="DDLSnum" runat="server" CssClass="qfd-select qfd-select--sm" AutoPostBack="true" />
                </span>
                <span class="qfd-pick">姓名
                    <asp:DropDownList ID="DDLName" runat="server" CssClass="qfd-select qfd-select--sm" AutoPostBack="true" />
                </span>
                <asp:Button ID="BtnPrev" runat="server" CssClass="qfd-btn" Text="上一个" OnClick="BtnPrev_Click" />
                <asp:Button ID="BtnNext" runat="server" CssClass="qfd-btn" Text="下一个" OnClick="BtnNext_Click" />
                <asp:Button ID="BtnDelete" runat="server" CssClass="qfd-btn qfd-btn--danger" Text="删除"
                    OnClick="BtnDelete_Click" OnClientClick="return confirm('确定删除该学生的提交信息吗？删除后无法恢复。');" />
                <span class="qfd-score">
                    数据分
                    <span class="qfd-score-btns"><asp:Literal ID="LitScoreBtns" runat="server" /></span>
                    <span class="qfd-score-tip"><asp:Literal ID="LitScoreTip" runat="server" /></span>
                </span>
            </div>
            <asp:Panel ID="PanelMissing" runat="server" Visible="false" CssClass="qfd-missing">
                <div class="qfd-missing-h"><asp:Literal ID="LitMissingHead" runat="server" /></div>
                <asp:Literal ID="LitMissing" runat="server" />
            </asp:Panel>
            <div class="qfd-meta"><asp:Literal ID="LitMeta" runat="server" /></div>
            <asp:Literal ID="LitFrame" runat="server" />
        </div>
    </asp:Panel>
</div>
</asp:Content>