<%@ Page Title="" Language="C#" MasterPageFile="~/manager/Manage.master" AutoEventWireup="true" CodeFile="clearold.aspx.cs" Inherits="Manager_clearold" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">
<style type="text/css">
    .cl-page { padding: 28px; background: linear-gradient(180deg,#f8fbff 0%,#f3f7ff 100%); min-height: calc(100vh - 8rem); box-sizing: border-box; }
    .cl-page * { box-sizing: border-box; }
    .cl-shell { display: flex; flex-direction: column; gap: 20px; }
    .cl-hero { border: 1px solid #fecaca; border-radius: 1rem; padding: 24px 28px; background: linear-gradient(135deg,#fff1f2 0%,#ffe4e6 100%); color: #7f1d1d; box-shadow: 0 4px 16px rgba(220,38,38,.08); }
    .cl-hero h1 { margin: 0; font-size: 22px; font-weight: 800; }
    .cl-hero p  { margin: 6px 0 0; font-size: 14px; color: #991b1b; line-height: 1.8; }
    .cl-card { border: 1px solid #dbe6f5; border-radius: 1rem; background: rgba(255,255,255,.96); box-shadow: 0 12px 30px rgba(15,23,42,.05); overflow: hidden; }
    .cl-card__head { padding: 18px 24px; border-bottom: 1px solid #f1f5f9; }
    .cl-card__title { margin: 0; font-size: 16px; font-weight: 800; color: #0f172a; }
    .cl-card__body { padding: 20px 24px; display: flex; flex-direction: column; gap: 14px; }
    .cl-row { display: flex; align-items: center; gap: 12px; flex-wrap: wrap; }
    .cl-label { font-size: 14px; color: #334155; font-weight: 600; white-space: nowrap; }
    .cl-select { height: 38px; padding: 0 10px; border: 1px solid #cbd5e1; border-radius: 0.5rem; font-size: 14px; color: #0f172a; background: #fff; }
    .cl-input { height: 38px; width: 80px; padding: 0 10px; border: 1px solid #cbd5e1; border-radius: 0.5rem; font-size: 14px; color: #0f172a; background: #f8fafc; text-align: center; }
    .cl-btn { display: inline-flex; align-items: center; justify-content: center; min-height: 38px; padding: 0 18px; border: none; border-radius: 0.75rem; font-size: 14px; font-weight: 700; cursor: pointer; transition: transform .15s; }
    .cl-btn--red  { background: linear-gradient(135deg,#dc2626 0%,#b91c1c 100%); color: #fff; box-shadow: 0 6px 14px rgba(220,38,38,.2); }
    .cl-btn--red:hover { transform: translateY(-1px); }
    .cl-btn--gray { background: linear-gradient(135deg,#64748b 0%,#475569 100%); color: #fff; box-shadow: 0 6px 14px rgba(71,85,105,.2); }
    .cl-btn--gray:hover { transform: translateY(-1px); }
    .cl-warn { padding: 12px 16px; border-radius: 0.75rem; background: #fff7ed; border: 1px solid #fed7aa; font-size: 13px; color: #9a3412; line-height: 1.8; }
    .cl-msg { font-size: 14px; font-weight: 700; color: #dc2626; }
    .cl-check-row { display: flex; align-items: center; gap: 8px; font-size: 14px; color: #334155; }
</style>

<div class="cl-page">
    <div class="cl-shell">
        <div class="cl-hero">
            <h1>🗑️ 数据清理</h1>
            <p>清除过期学年的作品、签到、测验记录，或清空指定班级的学生数据。操作不可恢复，请谨慎执行。</p>
        </div>

        <%-- 清理过期记录 --%>
        <div class="cl-card">
            <div class="cl-card__head"><h2 class="cl-card__title">清理过期学年记录</h2></div>
            <div class="cl-card__body">
                <div class="cl-warn">将删除所选学年之前的作品、签到、测验记录，操作不可撤销。</div>
                <div class="cl-row">
                    <span class="cl-label">清理学年早于：</span>
                    <asp:DropDownList ID="DDLyear" runat="server" CssClass="cl-select">
                        <asp:ListItem Text="2020" Value="2020"></asp:ListItem>
                        <asp:ListItem Text="2021" Value="2021"></asp:ListItem>
                        <asp:ListItem Text="2022" Value="2022"></asp:ListItem>
                        <asp:ListItem Text="2023" Value="2023"></asp:ListItem>
                        <asp:ListItem Text="2024" Value="2024"></asp:ListItem>
                        <asp:ListItem Text="2025" Value="2025"></asp:ListItem>
                    </asp:DropDownList>
                    <asp:Button ID="ButtonClear" runat="server" Text="执行清理" OnClick="ButtonClear_Click" CssClass="cl-btn cl-btn--red" />
                </div>
            </div>
        </div>

        <%-- 清理打字成绩 --%>
        <div class="cl-card">
            <div class="cl-card__head"><h2 class="cl-card__title">清理打字成绩</h2></div>
            <div class="cl-card__body">
                <div class="cl-row">
                    <asp:Button ID="ButtonClearTyper" runat="server" Text="清除中文打字成绩" OnClick="ButtonClearTyper_Click" CssClass="cl-btn cl-btn--gray" />
                    <asp:Button ID="ButtonClearFinger" runat="server" Text="清除指法练习成绩" OnClick="ButtonClearFinger_Click" CssClass="cl-btn cl-btn--gray" />
                </div>
            </div>
        </div>

        <%-- 清空班级学生 --%>
        <div class="cl-card">
            <div class="cl-card__head"><h2 class="cl-card__title">清空班级学生</h2></div>
            <div class="cl-card__body">
                <div class="cl-warn">⚠️ 此操作仅限在服务器本机执行，将删除所选班级全部学生及其签到、作品、调查、讨论记录，不可恢复！</div>
                <div class="cl-row">
                    <span class="cl-label">年级：</span>
                    <asp:DropDownList ID="DDLgrade" runat="server" CssClass="cl-select" AutoPostBack="true" OnSelectedIndexChanged="DDLgrade_SelectedIndexChanged"></asp:DropDownList>
                    <span class="cl-label">班级：</span>
                    <asp:DropDownList ID="DDLclass" runat="server" CssClass="cl-select" AutoPostBack="true" OnSelectedIndexChanged="DDLclass_SelectedIndexChanged"></asp:DropDownList>
                    <span class="cl-label">当前人数：</span>
                    <asp:TextBox ID="TextBoxcount" runat="server" CssClass="cl-input" ReadOnly="true"></asp:TextBox>
                </div>
                <div class="cl-check-row">
                    <asp:CheckBox ID="CheckBoxDel" runat="server" />
                    <span>我已确认，同意清空该班级所有学生数据</span>
                </div>
                <div class="cl-row">
                    <asp:Button ID="ButtonClearStudent" runat="server" Text="清空班级学生" OnClick="ButtonClearStudent_Click" CssClass="cl-btn cl-btn--red" />
                </div>
            </div>
        </div>

        <%-- 结果消息 --%>
        <asp:Label ID="Labelmsg" runat="server" CssClass="cl-msg"></asp:Label>
    </div>
</div>
</asp:Content>
