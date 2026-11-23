<%@ Page Title="" Language="C#" MasterPageFile="~/teacher/Teach.master" StylesheetTheme="Teacher" AutoEventWireup="true" CodeFile="teachermanage.aspx.cs" Inherits="Teacher_teachermanage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">
    <style>
        .manage-page { padding: 24px; }
        .manage-shell { display: flex; flex-direction: column; gap: 24px; }
        .manage-hero {
            position: relative;
            overflow: hidden;
            border-radius: 24px;
            padding: 28px 32px;
            background: linear-gradient(135deg, #0f172a 0%, #4f46e5 50%, #06b6d4 100%);
            color: #eff6ff;
            box-shadow: 0 20px 46px rgba(15, 23, 42, 0.16);
        }
        .manage-hero::after {
            content: "";
            position: absolute;
            top: -60px;
            right: -40px;
            width: 220px;
            height: 220px;
            border-radius: 999px;
            background: rgba(255,255,255,0.08);
        }
        .manage-hero__content {
            position: relative;
            z-index: 1;
            display: flex;
            justify-content: space-between;
            gap: 20px;
            flex-wrap: wrap;
            align-items: flex-start;
        }
        .manage-hero__title { margin: 0; font-size: 32px; font-weight: 800; letter-spacing: 0.04em; }
        .manage-hero__subtitle { margin: 10px 0 0; max-width: 760px; color: rgba(239,246,255,0.9); line-height: 1.75; }
        .manage-hero__chip {
            display: inline-flex;
            align-items: center;
            gap: 10px;
            padding: 10px 14px;
            border-radius: 14px;
            background: rgba(15,23,42,0.22);
            border: 1px solid rgba(255,255,255,0.16);
            font-weight: 700;
        }
        .manage-grid {
            display: grid;
            grid-template-columns: repeat(12, minmax(0, 1fr));
            gap: 20px;
        }
        .manage-section {
            grid-column: span 12;
            background: #fff;
            border: 1px solid #e2e8f0;
            border-radius: 22px;
            box-shadow: 0 14px 34px rgba(15, 23, 42, 0.06);
            overflow: hidden;
        }
        .manage-section--student {
            border-color: #bbf7d0;
            background: linear-gradient(180deg, #ffffff 0%, #f6fff8 100%);
        }
        .manage-section--teach {
            border-color: #bfdbfe;
            background: linear-gradient(180deg, #ffffff 0%, #f7fbff 100%);
        }
        .manage-section--system {
            border-color: #fecaca;
            background: linear-gradient(180deg, #ffffff 0%, #fff8f8 100%);
        }
        .manage-student-panel {
            border-color: #ddd6fe;
            background: linear-gradient(180deg, #ffffff 0%, #faf8ff 100%);
        }
        .manage-section__head {
            display: flex;
            align-items: center;
            justify-content: space-between;
            gap: 16px;
            padding: 22px 24px 0;
        }
        .manage-section__title { margin: 0; font-size: 20px; font-weight: 800; color: #0f172a; }
        .manage-section__desc { margin: 6px 0 0; color: #64748b; font-size: 14px; }
        .manage-section__body { padding: 22px 24px 24px; }
        .manage-section--student .manage-badge { background: #dcfce7; color: #15803d; }
        .manage-section--teach .manage-badge { background: #dbeafe; color: #1d4ed8; }
        .manage-section--system .manage-badge { background: #fee2e2; color: #dc2626; }
        .manage-badge {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            min-width: 84px;
            padding: 8px 12px;
            border-radius: 999px;
            font-size: 12px;
            font-weight: 800;
        }
        .manage-link-grid {
            display: grid;
            grid-template-columns: repeat(4, minmax(0, 1fr));
            gap: 14px;
        }
        .manage-link {
            display: flex;
            align-items: center;
            gap: 14px;
            padding: 18px 18px;
            border-radius: 18px;
            border: 1px solid #e2e8f0;
            background: linear-gradient(180deg, #ffffff 0%, #f8fbff 100%);
            text-decoration: none;
            color: #0f172a;
            transition: transform 0.18s ease, box-shadow 0.18s ease, border-color 0.18s ease;
        }
        .manage-link:hover {
            transform: translateY(-2px);
            box-shadow: 0 12px 24px rgba(59, 130, 246, 0.12);
            border-color: #93c5fd;
            color: #0f172a;
        }
        .manage-link__icon {
            width: 48px;
            height: 48px;
            border-radius: 16px;
            display: inline-flex;
            align-items: center;
            justify-content: center;
            flex-shrink: 0;
            font-size: 24px;
            box-shadow: inset 0 0 0 1px rgba(255,255,255,0.5);
        }
        .manage-section--student .manage-link__icon { background: linear-gradient(135deg, #dcfce7 0%, #bbf7d0 100%); }
        .manage-section--teach .manage-link__icon { background: linear-gradient(135deg, #dbeafe 0%, #bfdbfe 100%); }
        .manage-section--system .manage-link__icon { background: linear-gradient(135deg, #fee2e2 0%, #fecaca 100%); }
        .manage-link__text { display: flex; flex-direction: column; gap: 4px; min-width: 0; }
        .manage-link__title { font-size: 15px; font-weight: 800; }
        .manage-link__desc { font-size: 13px; color: #64748b; line-height: 1.5; }
        .manage-student-panel {
            grid-column: span 12;
            display: flex;
            flex-direction: column;
            gap: 20px;
        }
        .manage-student-panel__content {
            overflow: hidden;
            max-height: 0;
            opacity: 0;
            transition: max-height 0.28s ease, opacity 0.2s ease;
        }
        .manage-student-panel.is-open .manage-student-panel__content {
            max-height: 5000px;
            opacity: 1;
        }
        .manage-collapse-btn {
            display: inline-flex;
            align-items: center;
            gap: 8px;
            min-height: 38px;
            padding: 0 14px;
            border-radius: 12px;
            border: 1px solid #ddd6fe;
            background: #f5f3ff;
            color: #6d28d9;
            font-weight: 700;
            cursor: pointer;
        }
        .manage-collapse-btn svg {
            transition: transform 0.2s ease;
        }
        .manage-student-panel.is-open .manage-collapse-btn svg {
            transform: rotate(180deg);
        }
        .manage-student-head {
            display: flex;
            justify-content: space-between;
            gap: 16px;
            align-items: flex-end;
            flex-wrap: wrap;
        }
        .manage-student-head__title {
            margin: 0;
            font-size: 20px;
            font-weight: 800;
            color: #0f172a;
        }
        .manage-student-head__desc {
            margin: 6px 0 0;
            color: #64748b;
            font-size: 14px;
        }
        @media (max-width: 1180px) {
            .manage-link-grid { grid-template-columns: repeat(3, minmax(0, 1fr)); }
        }
        @media (max-width: 860px) {
            .manage-link-grid { grid-template-columns: repeat(2, minmax(0, 1fr)); }
        }
        @media (max-width: 640px) {
            .manage-page { padding: 16px; }
            .manage-hero { padding: 22px 20px; }
            .manage-hero__title { font-size: 26px; }
            .manage-section__head, .manage-section__body { padding-left: 18px; padding-right: 18px; }
            .manage-link-grid { grid-template-columns: 1fr; }
        }
        .manage-hero__actions { display: flex; align-items: center; gap: 10px; flex-wrap: wrap; }
        /* 右上角「使用帮助」按钮：与其它页面的 qf-help 保持一致的深黄样式 */
        .qf-help { display: inline-flex; align-items: center; padding: 10px 16px; border-radius: 14px; background: #C8A200; border: 1px solid #B08E00; color: #ffffff; font-size: 14px; font-weight: 700; text-decoration: none; }
        .qf-help:hover { background: #B08E00; color: #ffffff; }
    </style>

    <div class="manage-page">
        <div class="manage-shell">
            <section class="manage-hero">
                <div class="manage-hero__content">
                    <div>
                        <h1 class="manage-hero__title">课堂管理中心</h1>
                        <p class="manage-hero__subtitle">汇总学生管理、教学巡检与机房系统工具入口，方便教师在课堂前、中、后快速切换常用管理功能。</p>
                    </div>
                    <div class="manage-hero__actions">
                        <div class="manage-hero__chip">Teacher Control Hub</div>
                        <asp:HyperLink ID="HLHelp" runat="server" NavigateUrl="~/help/teacher-manage.html" Target="_blank" CssClass="qf-help" ToolTip="打开课堂管理中心使用帮助">使用帮助</asp:HyperLink>
                    </div>
                </div>
            </section>

            <div class="manage-grid">
                <section class="manage-section manage-student-panel">
                    <div class="manage-section__head">
                        <div>
                            <h2 class="manage-section__title">学生名册与权限</h2>
                            <p class="manage-section__desc">直接在管理中心内完成班级学生浏览、密码初始化、分组操作与资料权限设置。</p>
                        </div>
                        <div style="display:flex;align-items:center;gap:10px;flex-wrap:wrap;">
                            <span class="manage-badge" style="background:#ede9fe;color:#6d28d9;">Roster</span>
                            <button type="button" id="toggleStudentPanel" class="manage-collapse-btn" aria-expanded="false">
                                <span>展开名册</span>
                                <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="m6 9 6 6 6-6"></path></svg>
                            </button>
                        </div>
                    </div>
                    <div class="manage-section__body manage-student-panel__content">
                        <div class="roster-top-bar" style="display:flex; justify-content:space-between; align-items:center; background:#f8fafc; padding:16px 20px; border-radius:16px; border:1px solid #e2e8f0; margin-bottom:24px; flex-wrap:wrap; gap:16px;">
                            <div style="display:flex; align-items:center; gap:16px;">
                                <div style="display:flex; align-items:center; gap:8px;">
                                    <span style="font-size:14px; font-weight:600; color:#64748b;">年级</span>
                                    <asp:DropDownList ID="DDLgrade" runat="server" AutoPostBack="True" onselectedindexchanged="DDLgrade_SelectedIndexChanged" style="min-height:36px; padding:0 32px 0 12px; border-radius:10px; border:1px solid #cbd5e1; background:#fff; font-weight:700; color:#0f172a; box-shadow:0 1px 2px rgba(0,0,0,0.05);"></asp:DropDownList>
                                </div>
                                <div style="width:1px; height:16px; background:#cbd5e1;"></div>
                                <div style="display:flex; align-items:center; gap:8px;">
                                    <span style="font-size:14px; font-weight:600; color:#64748b;">班级</span>
                                    <asp:DropDownList ID="DDLclass" runat="server" AutoPostBack="True" onselectedindexchanged="DDLclass_SelectedIndexChanged" style="min-height:36px; padding:0 32px 0 12px; border-radius:10px; border:1px solid #cbd5e1; background:#fff; font-weight:700; color:#0f172a; box-shadow:0 1px 2px rgba(0,0,0,0.05);"></asp:DropDownList>
                                </div>
                            </div>
                            <div>
                                <asp:Label ID="Label1" runat="server" style="font-size:13px; color:#64748b; font-weight:600; margin-right:16px;"></asp:Label>
                                <asp:HyperLink ID="HkaddStu" runat="server" style="display:inline-flex; align-items:center; height:36px; padding:0 16px; border-radius:10px; background:#4f46e5; color:#fff; font-size:13px; font-weight:700; text-decoration:none; box-shadow:0 4px 10px rgba(79,70,229,0.2); transition:all 0.2s;" onmouseover="this.style.background='#4338ca'" onmouseout="this.style.background='#4f46e5'">+ 添加学生</asp:HyperLink>
                            </div>
                        </div>

                        <div class="roster-card" style="background:#fff; border-radius:16px; border:1px solid #e2e8f0; box-shadow:0 4px 12px rgba(15,23,42,0.03); overflow:hidden; margin-bottom:24px;">
                            <div style="overflow-x:auto;">
                                <table style="width:100%; min-width:960px; border-collapse:collapse; text-align:left;">
                                    <thead style="background:#f8fafc; border-bottom:2px solid #e2e8f0;">
                                        <tr>
                                            <th style="padding:14px 16px; font-size:13px; font-weight:700; color:#64748b;">序号</th>
                                            <th style="padding:14px 16px; font-size:13px; font-weight:700; color:#64748b;">学号</th>
                                            <th style="padding:14px 16px; font-size:13px; font-weight:700; color:#64748b; text-align:center;">密码管理</th>
                                            <th style="padding:14px 16px; font-size:13px; font-weight:700; color:#64748b; text-align:center;">年级</th>
                                            <th style="padding:14px 16px; font-size:13px; font-weight:700; color:#64748b; text-align:center;">班级</th>
                                            <th style="padding:14px 16px; font-size:13px; font-weight:700; color:#64748b;">姓名</th>
                                            <th style="padding:14px 16px; font-size:13px; font-weight:700; color:#64748b; text-align:center;">性别</th>
                                            <th style="padding:14px 16px; font-size:13px; font-weight:700; color:#64748b; text-align:center;">分组管理</th>
                                            <th style="padding:14px 16px; font-size:13px; font-weight:700; color:#64748b; text-align:center;">成绩</th>
                                            <th style="padding:14px 16px; font-size:13px; font-weight:700; color:#64748b; text-align:center;">作品</th>
                                            <th style="padding:14px 16px; font-size:13px; font-weight:700; color:#64748b; text-align:center;">表现</th>
                                            <th style="padding:14px 16px; font-size:13px; font-weight:700; color:#64748b; text-align:center;">操作</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        <asp:Repeater ID="RptStudent" runat="server" OnItemDataBound="RptStudent_ItemDataBound" OnItemCommand="RptStudent_ItemCommand">
                                            <ItemTemplate>
                                                <tr style="border-bottom:1px solid #f1f5f9; transition:background 0.2s;" onmouseover="this.style.background='#f8fafc'" onmouseout="this.style.background='transparent'">
                                                    <td style="padding:12px 16px; font-size:13px; color:#94a3b8; font-weight:600;"><asp:Label ID="LabelRowIndex" runat="server"></asp:Label></td>
                                                    <td style="padding:12px 16px; font-size:14px; font-weight:700; color:#4f46e5; font-family:monospace;"><%# Eval("Snum") %></td>
                                                    <td style="padding:12px 16px; text-align:center; white-space:nowrap;">
                                                        <div style="display:flex; align-items:center; justify-content:center; gap:8px;">
                                                            <asp:Label ID="Labelpwd" runat="server" Text="******" ToolTip='<%# Eval("Spwd") %>' style="color:#94a3b8; font-size:13px;"></asp:Label>
                                                            <asp:Button ID="ImageButton1" runat="server" CausesValidation="False" CommandArgument='<%# Eval("Sid") %>' CommandName="ChangePwd" Text="重置" ToolTip="自动更新密码" style="height:26px; padding:0 10px; border-radius:8px; border:1px solid #e2e8f0; background:#fff; color:#475569; font-size:12px; font-weight:600; cursor:pointer;" onmouseover="this.style.background='#f1f5f9'" onmouseout="this.style.background='#fff'" />
                                                        </div>
                                                    </td>
                                                    <td style="padding:12px 16px; text-align:center; font-size:13px; color:#475569;"><%# Eval("Sgrade") %></td>
                                                    <td style="padding:12px 16px; text-align:center; font-size:13px; font-weight:700; color:#0f172a;"><%# Eval("Sclass") %></td>
                                                    <td style="padding:12px 16px; font-size:14px; font-weight:700;"><asp:HyperLink ID="Hlname" runat="server" Text='<%# Eval("Sname") %>' ToolTip='<%# Eval("Sid") %>' style="color:#0f172a; text-decoration:none;" onmouseover="this.style.color='#4f46e5'" onmouseout="this.style.color='#0f172a'"></asp:HyperLink></td>
                                                    <td style="padding:12px 16px; text-align:center; font-size:13px; color:#475569;"><%# Eval("Sex") %></td>
                                                    <td style="padding:12px 16px; text-align:center; white-space:nowrap;">
                                                        <div style="display:flex; align-items:center; justify-content:center; gap:8px;">
                                                            <asp:Button ID="ImageBtnGroup" runat="server" CausesValidation="False" CommandArgument='<%# Eval("Sid") %>' CommandName="ChangeGroup" Text="分组" style="height:26px; padding:0 10px; border-radius:8px; border:1px solid #e2e8f0; background:#fff; color:#475569; font-size:12px; font-weight:600; cursor:pointer;" onmouseover="this.style.background='#f1f5f9'" onmouseout="this.style.background='#fff'" />
                                                            <asp:LinkButton ID="LinkBtnQuit" runat="server" CausesValidation="false" CommandArgument='<%# Eval("Sid") %>' CommandName="QuitGroup" Text='<%# Eval("Sgroup") %>' style="display:inline-flex; align-items:center; justify-content:center; min-width:26px; height:26px; padding:0 6px; border-radius:8px; background:#f8fafc; color:#3b82f6; border:1px solid #bfdbfe; font-size:12px; font-weight:800; text-decoration:none;" onmouseover="this.style.background='#eff6ff'" onmouseout="this.style.background='#f8fafc'"></asp:LinkButton>
                                                        </div>
                                                    </td>
                                                    <td style="padding:12px 16px; text-align:center;"><a href='<%# "studentwork.aspx?snum=" + Eval("Snum") %>' target="_blank" style="color:#10b981; font-weight:700; text-decoration:none;"><%# Eval("Sscore") %></a></td>
                                                    <td style="padding:12px 16px; text-align:center;"><a href='<%# "studentworks.aspx?snum=" + Eval("Snum") %>' target="_blank" style="color:#6366f1; font-weight:600; text-decoration:none; font-size:13px;" onmouseover="this.style.textDecoration='underline'" onmouseout="this.style.textDecoration='none'">浏览</a></td>
                                                    <td style="padding:12px 16px; text-align:center; color:#f43f5e; font-weight:700; font-size:13px;"><%# Eval("Sattitude") %></td>
                                                    <td style="padding:12px 16px; text-align:center;"><a href='<%# "studentdel.aspx?sid=" + Eval("Sid") + "&sgrade=" + Eval("Sgrade") + "&sclass=" + Eval("Sclass") %>' style="color:#ef4444; font-size:13px; font-weight:600; text-decoration:none;" onmouseover="this.style.background='#fef2f2'; this.style.borderRadius='6px'; this.style.padding='4px 8px';" onmouseout="this.style.background='transparent'; this.style.padding='0';">删除</a></td>
                                                    <asp:Label ID="LabelSleader" runat="server" Text='<%# Eval("Sleader") %>' style="display:none;"></asp:Label>
                                                    <asp:Label ID="LabelSnum" runat="server" Text='<%# Eval("Snum") %>' style="display:none;"></asp:Label>
                                                </tr>
                                            </ItemTemplate>
                                        </asp:Repeater>
                                    </tbody>
                                </table>
                            </div>
                            <div id="PagerDiv" runat="server" style="padding:16px 20px; background:#f8fafc; border-top:1px solid #e2e8f0; display:flex; align-items:center; justify-content:space-between; flex-wrap:wrap; gap:16px;">
                                <span style="font-size:13px; font-weight:600; color:#64748b;">第 <asp:Label ID="LblPageIndex" runat="server" style="color:#4f46e5; font-weight:800;"></asp:Label> / <asp:Label ID="LblPageCount" runat="server"></asp:Label> 页</span>
                                <div style="display:flex; flex-wrap:wrap; gap:8px;">
                                    <asp:LinkButton ID="btnFirst" runat="server" CommandName="Page" CommandArgument="First" OnClick="Pager_Click" style="padding:6px 14px; border-radius:8px; border:1px solid #cbd5e1; background:#fff; color:#475569; font-size:12px; font-weight:600; text-decoration:none;" onmouseover="this.style.background='#f1f5f9'" onmouseout="this.style.background='#fff'">首页</asp:LinkButton>
                                    <asp:LinkButton ID="btnPrev" runat="server" CommandName="Page" CommandArgument="Prev" OnClick="Pager_Click" style="padding:6px 14px; border-radius:8px; border:1px solid #cbd5e1; background:#fff; color:#475569; font-size:12px; font-weight:600; text-decoration:none;" onmouseover="this.style.background='#f1f5f9'" onmouseout="this.style.background='#fff'">上一页</asp:LinkButton>
                                    <asp:LinkButton ID="btnNext" runat="server" CommandName="Page" CommandArgument="Next" OnClick="Pager_Click" style="padding:6px 14px; border-radius:8px; border:1px solid #cbd5e1; background:#fff; color:#475569; font-size:12px; font-weight:600; text-decoration:none;" onmouseover="this.style.background='#f1f5f9'" onmouseout="this.style.background='#fff'">下一页</asp:LinkButton>
                                    <asp:LinkButton ID="btnLast" runat="server" CommandName="Page" CommandArgument="Last" OnClick="Pager_Click" style="padding:6px 14px; border-radius:8px; border:1px solid #cbd5e1; background:#fff; color:#475569; font-size:12px; font-weight:600; text-decoration:none;" onmouseover="this.style.background='#f1f5f9'" onmouseout="this.style.background='#fff'">尾页</asp:LinkButton>
                                </div>
                            </div>
                        </div>

                        <div style="display:grid; grid-template-columns:repeat(auto-fit, minmax(320px, 1fr)); gap:24px;">
                            <div style="background:#fff; border-radius:16px; border:1px solid #e2e8f0; box-shadow:0 4px 12px rgba(15,23,42,0.03); padding:24px;">
                                <h3 style="margin:0 0 20px; font-size:16px; font-weight:800; color:#0f172a; display:flex; align-items:center; gap:10px;">
                                    <svg width="20" height="20" fill="none" stroke="#4f46e5" stroke-width="2" viewBox="0 0 24 24"><path d="M12 20h9"></path><path d="M16.5 3.5a2.121 2.121 0 0 1 3 3L7 19l-4 1 1-4L16.5 3.5z"></path></svg>
                                    数据管理
                                </h3>
                                <div style="display:flex; flex-direction:column; gap:16px;">
                                    <div style="display:flex; align-items:center; gap:12px; flex-wrap:wrap;">
                                        <div style="display:flex; align-items:stretch; border:1px solid #cbd5e1; border-radius:10px; overflow:hidden;">
                                            <span style="display:flex; align-items:center; padding:0 12px; background:#f8fafc; color:#475569; font-size:13px; font-weight:700; border-right:1px solid #cbd5e1;">初始密码</span>
                                            <asp:TextBox ID="TextBoxPwd" runat="server" style="width:80px; border:none; padding:0 10px; background:#fff; text-align:center; font-weight:800; color:#0f172a; outline:none; font-size:14px;">12345</asp:TextBox>
                                        </div>
                                        <asp:Button ID="BtnSpwdInit" runat="server" OnClick="BtnSpwdInit_Click" Text="初始化本班" ToolTip="将本班所有学生的密码初始为左侧自定义密码" style="height:38px; padding:0 16px; border-radius:10px; background:#f59e0b; color:#fff; font-size:13px; font-weight:700; border:none; cursor:pointer; box-shadow:0 4px 10px rgba(245,158,11,0.2);" onmouseover="this.style.background='#d97706'" onmouseout="this.style.background='#f59e0b'" />
                                        <asp:Button ID="BtnSpell" runat="server" OnClick="BtnSpell_Click" Text="转拼音缩写" ToolTip="将当前为原初始化密码的学生密码转换为其姓名拼音缩写" style="height:38px; padding:0 16px; border-radius:10px; background:#fff; border:1px solid #cbd5e1; color:#475569; font-size:13px; font-weight:700; cursor:pointer;" onmouseover="this.style.background='#f8fafc'" onmouseout="this.style.background='#fff'" />
                                    </div>
                                    
                                    <div style="width:100%; height:1px; background:#f1f5f9; margin:4px 0;"></div>

                                    <div style="display:flex; align-items:center; gap:12px; flex-wrap:wrap;">
                                        <asp:Button ID="BtnExcel" runat="server" OnClick="BtnExcel_Click" Text="导出学生信息" ToolTip="将本班学生的基本信息导出Excel" style="height:38px; padding:0 16px; border-radius:10px; background:#10b981; color:#fff; font-size:13px; font-weight:700; border:none; cursor:pointer; display:inline-flex; align-items:center; gap:6px; box-shadow:0 4px 10px rgba(16,185,129,0.2);" onmouseover="this.style.background='#059669'" onmouseout="this.style.background='#10b981'" />
                                        <asp:Button ID="BtnRevive" runat="server" Text="恢复已删学生" onclick="BtnRevive_Click" style="height:38px; padding:0 16px; border-radius:10px; background:#fff; border:1px solid #cbd5e1; color:#3b82f6; font-size:13px; font-weight:700; cursor:pointer;" onmouseover="this.style.background='#eff6ff'" onmouseout="this.style.background='#fff'" />
                                    </div>
                                </div>
                            </div>

                            <div style="background:#fff; border-radius:16px; border:1px solid #e2e8f0; box-shadow:0 4px 12px rgba(15,23,42,0.03); padding:24px;">
                                <h3 style="margin:0 0 20px; font-size:16px; font-weight:800; color:#0f172a; display:flex; align-items:center; gap:10px;">
                                    <svg width="20" height="20" fill="none" stroke="#4f46e5" stroke-width="2" viewBox="0 0 24 24"><path d="M17 21v-2a4 4 0 0 0-4-4H5a4 4 0 0 0-4 4v2"></path><circle cx="9" cy="7" r="4"></circle><path d="M23 21v-2a4 4 0 0 0-3-3.87"></path><path d="M16 3.13a4 4 0 0 1 0 7.75"></path></svg>
                                    分组与权限设置
                                </h3>
                                
                                <div style="display:flex; flex-direction:column; gap:16px;">
                                    <div style="display:flex; align-items:center; gap:12px; flex-wrap:wrap;">
                                        <div style="display:flex; align-items:center; gap:8px;">
                                            <span style="font-size:13px; font-weight:700; color:#475569;">单组人数上限</span>
                                            <asp:DropDownList ID="DDLgroupMax" runat="server" AutoPostBack="True" onselectedindexchanged="DDLgroupMax_SelectedIndexChanged" style="min-height:38px; padding:0 32px 0 12px; border-radius:10px; border:1px solid #cbd5e1; background:#fff; font-weight:800; color:#0f172a; text-align:center;">
                                                <asp:ListItem>0</asp:ListItem><asp:ListItem>1</asp:ListItem><asp:ListItem>2</asp:ListItem><asp:ListItem>3</asp:ListItem><asp:ListItem>4</asp:ListItem><asp:ListItem>5</asp:ListItem><asp:ListItem Selected="True">6</asp:ListItem><asp:ListItem>7</asp:ListItem><asp:ListItem>8</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                        <asp:Button ID="Btngroups" runat="server" Text="进行分组" onclick="Btngroups_Click" style="height:38px; padding:0 20px; border-radius:10px; background:#4f46e5; color:#fff; font-size:13px; font-weight:700; border:none; cursor:pointer; box-shadow:0 4px 10px rgba(79,70,229,0.2);" onmouseover="this.style.background='#4338ca'" onmouseout="this.style.background='#4f46e5'" />
                                        <asp:Button ID="BtnNoGroup" runat="server" OnClick="BtnNoGroup_Click" Text="一键解除分组" ToolTip="一键将本班所有学生解除分组" style="height:38px; padding:0 16px; border-radius:10px; background:#fef2f2; border:1px solid #fecaca; color:#ef4444; font-size:13px; font-weight:700; cursor:pointer;" onmouseover="this.style.background='#fee2e2'" onmouseout="this.style.background='#fef2f2'" />
                                    </div>
                                    
                                    <div style="width:100%; height:1px; background:#f1f5f9; margin:4px 0;"></div>
                                    
                                    <div style="display:flex; align-items:center; gap:16px; flex-wrap:wrap; background:#f8fafc; padding:12px 16px; border-radius:12px; border:1px solid #e2e8f0;">
                                        <label style="display:inline-flex; align-items:center; gap:6px; font-size:13px; font-weight:600; color:#334155; cursor:pointer;"><asp:CheckBox ID="Ckreg" runat="server" oncheckedchanged="Ckreg_CheckedChanged" AutoPostBack="True" />允许自行注册</label>
                                        <div style="width:1px; height:16px; background:#cbd5e1;"></div>
                                        <span style="font-size:13px; font-weight:700; color:#64748b;">资料修改权限:</span>
                                        <label style="display:inline-flex; align-items:center; gap:6px; font-size:13px; font-weight:600; color:#334155; cursor:pointer;"><asp:CheckBox ID="Ckclass" runat="server" oncheckedchanged="Ckclass_CheckedChanged" AutoPostBack="True" />班级</label>
                                        <label style="display:inline-flex; align-items:center; gap:6px; font-size:13px; font-weight:600; color:#334155; cursor:pointer;"><asp:CheckBox ID="Ckphoto" runat="server" oncheckedchanged="Ckphoto_CheckedChanged" AutoPostBack="True" />相片</label>
                                        <label style="display:inline-flex; align-items:center; gap:6px; font-size:13px; font-weight:600; color:#334155; cursor:pointer;"><asp:CheckBox ID="Cksex" runat="server" oncheckedchanged="Cksex_CheckedChanged" AutoPostBack="True" />性别</label>
                                        <label style="display:inline-flex; align-items:center; gap:6px; font-size:13px; font-weight:600; color:#334155; cursor:pointer;"><asp:CheckBox ID="Ckname" runat="server" oncheckedchanged="Ckname_CheckedChanged" AutoPostBack="True" />姓名</label>
                                        <label style="display:inline-flex; align-items:center; gap:6px; font-size:13px; font-weight:600; color:#334155; cursor:pointer;"><asp:CheckBox ID="Ckpwd" runat="server" oncheckedchanged="Ckpwd_CheckedChanged" AutoPostBack="True" />密码</label>
                                    </div>
                                </div>
                            </div>
                        </div>
                        
                        <div style="margin-top:20px; text-align:center; min-height:24px;">
                            <asp:Label ID="Labelmsg" runat="server" style="font-size:14px; font-weight:700; color:#10b981;"></asp:Label>
                        </div>
                    </div>
                </section>

                <section class="manage-section manage-section--student">
                    <div class="manage-section__head">
                        <div>
                            <h2 class="manage-section__title">学生工具</h2>
                            <p class="manage-section__desc">围绕课堂表现、统计、检查、评价与荣誉展示的快捷入口。</p>
                        </div>
                        <span class="manage-badge">Student</span>
                    </div>
                    <div class="manage-section__body">
                        <div class="manage-link-grid">
                            <asp:HyperLink ID="HLsignin" runat="server" NavigateUrl="~/teacher/signinmanage.aspx" CssClass="manage-link">
                                <span class="manage-link__icon"><svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M12 3l2.4 4.86L20 8.76l-4 3.9.94 5.47L12 15.9l-4.94 2.23L8 12.66l-4-3.9 5.6-.9L12 3z"></path></svg></span>
                                <span class="manage-link__text"><span class="manage-link__title">表现评价</span><span class="manage-link__desc">查看并管理学生课堂表现记录</span></span>
                            </asp:HyperLink>
                            <asp:HyperLink ID="HLstudentstats" runat="server" NavigateUrl="~/teacher/studentstats.aspx" CssClass="manage-link">
                                <span class="manage-link__icon"><svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M4 19h16"></path><path d="M7 16V8"></path><path d="M12 16V5"></path><path d="M17 16v-6"></path></svg></span>
                                <span class="manage-link__text"><span class="manage-link__title">学习统计</span><span class="manage-link__desc">统计学生学习数据与参与情况</span></span>
                            </asp:HyperLink>
                            <asp:HyperLink ID="HLpingjia" runat="server" NavigateUrl="~/pingjia/pingjia.aspx" CssClass="manage-link">
                                <span class="manage-link__icon"><svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M4 5h16v12H7l-3 3V5z"></path><path d="M8 9h8"></path><path d="M8 13h5"></path></svg></span>
                                <span class="manage-link__text"><span class="manage-link__title">期末总评</span><span class="manage-link__desc">进入学生期末综合评价模块</span></span>
                            </asp:HyperLink>
                            <asp:HyperLink ID="HLhonorboard" runat="server" NavigateUrl="~/teacher/honorboardmanage.aspx" CssClass="manage-link">
                                <span class="manage-link__icon"><svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M8 21h8"></path><path d="M12 17v4"></path><path d="M7 4h10v3a5 5 0 0 1-10 0V4z"></path><path d="M17 5h3a2 2 0 0 1-2 2"></path><path d="M7 5H4a2 2 0 0 0 2 2"></path></svg></span>
                                <span class="manage-link__text"><span class="manage-link__title">荣誉榜设置</span><span class="manage-link__desc">配置荣誉榜展示与荣誉规则</span></span>
                            </asp:HyperLink>
                            <asp:HyperLink ID="HLseatmanage" runat="server" NavigateUrl="~/teacher/seatmanage.aspx" CssClass="manage-link">
                                <span class="manage-link__icon"><svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><rect x="5" y="3" width="14" height="8" rx="1"></rect><path d="M5 11v3a2 2 0 0 0 2 2h10a2 2 0 0 0 2-2v-3"></path><path d="M8 16v5"></path><path d="M16 16v5"></path><path d="M8 21h8"></path></svg></span>
                                <span class="manage-link__text"><span class="manage-link__title">座位管理</span><span class="manage-link__desc">从签到记录导入固定座位、临时换机与解绑</span></span>
                            </asp:HyperLink>
                            <asp:HyperLink ID="HLpointadmin" runat="server" NavigateUrl="~/teacher/pointadmin.aspx" CssClass="manage-link">
                                <span class="manage-link__icon" style="background: linear-gradient(135deg, #fef3c7 0%, #fde68a 100%); color: #b45309;">
                                    <svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><circle cx="12" cy="12" r="8"></circle><path d="M12 8v8"></path><path d="M9.5 10.5h5"></path><path d="M9.5 13.5h5"></path></svg>
                                </span>
                                <span class="manage-link__text"><span class="manage-link__title">积分与商店</span><span class="manage-link__desc">规则参数、商品上下架、兑换审核与游戏券</span></span>
                            </asp:HyperLink>
                        </div>
                    </div>
                </section>

                <section class="manage-section manage-section--teach">
                    <div class="manage-section__head">
                        <div>
                            <h2 class="manage-section__title">教学管理</h2>
                            <p class="manage-section__desc">课表、登记与签到等教学过程类管理功能入口。</p>
                        </div>
                        <span class="manage-badge">Teaching</span>
                    </div>
                    <div class="manage-section__body">
                        <div class="manage-link-grid">
                            <asp:HyperLink ID="HLskdjshow" runat="server" NavigateUrl="~/teacher/skdjshow.aspx" CssClass="manage-link">
                                <span class="manage-link__icon"><svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M9 3h6v4H9z"></path><path d="M9 3H7a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h10a2 2 0 0 0 2-2V5a2 2 0 0 0-2-2h-2"></path><path d="M9 12h6"></path><path d="M9 16h4"></path></svg></span>
                                <span class="manage-link__text"><span class="manage-link__title">登记查看</span><span class="manage-link__desc">查看课堂登记与教学记录信息</span></span>
                            </asp:HyperLink>
                            <asp:HyperLink ID="HLsigninview" runat="server" NavigateUrl="~/teacher/signin.aspx" CssClass="manage-link">
                                <span class="manage-link__icon"><svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M12 2v20"></path><path d="m5 7 7-4 7 4-7 4-7-4z"></path></svg></span>
                                <span class="manage-link__text"><span class="manage-link__title">签到查看</span><span class="manage-link__desc">浏览学生签到历史和统计情况</span></span>
                            </asp:HyperLink>
                            <asp:HyperLink ID="HLclasscheck" runat="server" NavigateUrl="~/teacher/check.aspx" CssClass="manage-link">
                                <span class="manage-link__icon"><svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M20 6 9 17l-5-5"></path></svg></span>
                                <span class="manage-link__text"><span class="manage-link__title">课前检查</span><span class="manage-link__desc">上课前机房与学生状态检查</span></span>
                            </asp:HyperLink>
                            <asp:HyperLink ID="HLlesson" runat="server" NavigateUrl="~/kcb/CourseSchedule.aspx" CssClass="manage-link">
                                <span class="manage-link__icon"><svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><rect x="3" y="5" width="18" height="16" rx="2"></rect><path d="M16 3v4"></path><path d="M8 3v4"></path><path d="M3 11h18"></path></svg></span>
                                <span class="manage-link__text"><span class="manage-link__title">课表管理</span><span class="manage-link__desc">维护机房课程表与上课时间安排</span></span>
                            </asp:HyperLink>
                            <asp:HyperLink ID="HLscoresettings" runat="server" NavigateUrl="~/teacher/scoresettings.aspx" CssClass="manage-link">
                                <span class="manage-link__icon"><svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M12 8v4l3 3"></path><circle cx="12" cy="12" r="10"></circle></svg></span>
                                <span class="manage-link__text"><span class="manage-link__title">评分设置</span><span class="manage-link__desc">管理课堂表现评分项与分值</span></span>
                            </asp:HyperLink>
                            <asp:HyperLink ID="HLchatmanage" runat="server" NavigateUrl="~/teacher/chatmanage.aspx" CssClass="manage-link">
                                <span class="manage-link__icon"><svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M21 15a2 2 0 0 1-2 2H7l-4 4V5a2 2 0 0 1 2-2h14a2 2 0 0 1 2 2z"/><path d="M8 10h.01M12 10h.01M16 10h.01"/></svg></span>
                                <span class="manage-link__text"><span class="manage-link__title">聊天服务管理</span><span class="manage-link__desc">启动/停止 WebSocket 聊天服务器并查看日志</span></span>
                            </asp:HyperLink>
                        </div>
                    </div>
                </section>

                <section class="manage-section manage-section--system">
                    <div class="manage-section__head">
                        <div>
                            <h2 class="manage-section__title">系统管理</h2>
                            <p class="manage-section__desc">机房设备映射、广播模型等系统级支持工具。</p>
                        </div>
                        <span class="manage-badge">System</span>
                    </div>
                    <div class="manage-section__body">
                        <div class="manage-link-grid">
                            <asp:HyperLink ID="HLcomputer" runat="server" NavigateUrl="~/teacher/computers.aspx" CssClass="manage-link">
                                <span class="manage-link__icon"><svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><rect x="3" y="4" width="18" height="12" rx="2"></rect><path d="M8 20h8"></path><path d="M12 16v4"></path></svg></span>
                                <span class="manage-link__text"><span class="manage-link__title">机器名 IP 对应表</span><span class="manage-link__desc">查看计算机名称与 IP 地址对应关系</span></span>
                            </asp:HyperLink>
                            <asp:HyperLink ID="HLmythware" runat="server" NavigateUrl="~/teacher/mythware.aspx" CssClass="manage-link">
                                <span class="manage-link__icon"><svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M4 5h16v10H4z"></path><path d="M2 19h20"></path><path d="M8 9h8"></path></svg></span>
                                <span class="manage-link__text"><span class="manage-link__title">极域班级模型</span><span class="manage-link__desc">查看并维护极域广播相关模型数据</span></span>
                            </asp:HyperLink>
                        </div>
                    </div>
                </section>
            </div>
        </div>
    </div>

    <script type="text/javascript" src="../js/student.js"></script>
    <script type="text/javascript">
        (function () {
            var section = document.querySelector('.manage-student-panel');
            var btn = document.getElementById('toggleStudentPanel');
            if (!section || !btn) return;
            var key = 'teachermanage.studentpanel.open';

            function setOpen(open) {
                section.classList.toggle('is-open', open);
                btn.setAttribute('aria-expanded', open ? 'true' : 'false');
                btn.querySelector('span').textContent = open ? '收起名册' : '展开名册';
                try { localStorage.setItem(key, open ? '1' : '0'); } catch (e) {}
            }

            var params = new URLSearchParams(window.location.search);
            var hasQuerySelection = params.has('sgrade') || params.has('sclass');
            var stored = null;
            try { stored = localStorage.getItem(key); } catch (e) {}

            if (hasQuerySelection) {
                setOpen(true);
            } else {
                setOpen(stored === '1');
            }

            btn.addEventListener('click', function () {
                setOpen(!section.classList.contains('is-open'));
            });
        })();
    </script>
</asp:Content>
