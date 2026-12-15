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
                <section class="manage-section manage-section--student" style="border-color:#ddd6fe; background:linear-gradient(180deg, #ffffff 0%, #faf8ff 100%);">
                    <div class="manage-section__head">
                        <div>
                            <h2 class="manage-section__title">学生名册与权限</h2>
                            <p class="manage-section__desc">班级学生浏览、密码初始化、分组操作与资料权限设置已独立成页，点击下方入口进入。</p>
                        </div>
                        <span class="manage-badge" style="background:#ede9fe; color:#6d28d9;">Roster</span>
                    </div>
                    <div class="manage-section__body">
                        <div class="manage-link-grid" style="grid-template-columns:repeat(auto-fit, minmax(280px, 1fr));">
                            <asp:HyperLink ID="HLstudentroster" runat="server" NavigateUrl="~/teacher/student.aspx" CssClass="manage-link">
                                <span class="manage-link__icon" style="background:linear-gradient(135deg, #ede9fe 0%, #ddd6fe 100%); color:#6d28d9;">
                                    <svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M17 21v-2a4 4 0 0 0-4-4H5a4 4 0 0 0-4 4v2"></path><circle cx="9" cy="7" r="4"></circle><path d="M23 21v-2a4 4 0 0 0-3-3.87"></path><path d="M16 3.13a4 4 0 0 1 0 7.75"></path></svg>
                                </span>
                                <span class="manage-link__text"><span class="manage-link__title">学生名册与权限</span><span class="manage-link__desc">浏览班级学生、初始化密码、分组与资料权限设置</span></span>
                            </asp:HyperLink>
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
</asp:Content>
