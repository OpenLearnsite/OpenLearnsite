<%@ Page Title="" Language="C#" MasterPageFile="~/teacher/Teach.master" StylesheetTheme="Teacher" AutoEventWireup="true" CodeFile="student.aspx.cs" Inherits="Teacher_student" ResponseEncoding="utf-8" %>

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
        .manage-hero__actions { display: flex; align-items: center; gap: 10px; flex-wrap: wrap; }
        .manage-section {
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
        /* 右上角按钮：与其它页面的 qf-help 保持一致的深黄样式 */
        .qf-help { display: inline-flex; align-items: center; padding: 10px 16px; border-radius: 14px; background: #C8A200; border: 1px solid #B08E00; color: #ffffff; font-size: 14px; font-weight: 700; text-decoration: none; }
        .qf-help:hover { background: #B08E00; color: #ffffff; }
        @media (max-width: 640px) {
            .manage-page { padding: 16px; }
            .manage-hero { padding: 22px 20px; }
            .manage-hero__title { font-size: 26px; }
            .manage-section__head, .manage-section__body { padding-left: 18px; padding-right: 18px; }
        }
    </style>

    <div class="manage-page">
        <div class="manage-shell">
            <section class="manage-hero">
                <div class="manage-hero__content">
                    <div>
                        <h1 class="manage-hero__title">学生名册与权限</h1>
                        <p class="manage-hero__subtitle">按年级与班级浏览学生名册，完成密码初始化、分组管理，并统一设置学生资料修改权限。</p>
                    </div>
                    <div class="manage-hero__actions">
                        <div class="manage-hero__chip">Roster</div>
                        <asp:HyperLink ID="HLBack" runat="server" NavigateUrl="~/teacher/teachermanage.aspx" CssClass="qf-help" ToolTip="返回课堂管理中心">返回管理中心</asp:HyperLink>
                    </div>
                </div>
            </section>

            <section class="manage-section manage-section--student">
                <div class="manage-section__head">
                    <div>
                        <h2 class="manage-section__title">班级学生名册</h2>
                        <p class="manage-section__desc">直接在下方完成班级学生浏览、密码初始化、分组操作与资料权限设置。</p>
                    </div>
                    <span class="manage-badge">Roster</span>
                </div>
                <div class="manage-section__body">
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
        </div>
    </div>

    <script type="text/javascript" src="../js/student.js"></script>
</asp:Content>
