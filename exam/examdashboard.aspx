<%@ Page Language="C#" AutoEventWireup="true" CodeFile="examdashboard.aspx.cs" Inherits="exam_examdashboard" MasterPageFile="~/teacher/Teach.master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="/js/jquery-1.8.2.min.js" type="text/javascript"></script>
    <script src="../code/chart.js"></script>
    <style>
        .dashboard-page { min-height: calc(100vh - 8rem); padding: 1rem; background: #f8fafc; }
        .dashboard-shell { margin: 0 auto; display: flex; flex-direction: column; gap: 1rem; }
        .dashboard-header { background: #ffffff; border: 1px solid #e2e8f0; border-radius: 1rem; padding: 1rem 1.5rem; display: flex; justify-content: space-between; align-items: center; gap: 1rem; box-shadow: 0 2px 8px rgba(0,0,0,0.04); flex-wrap: wrap; }
        .dashboard-title { margin: 0; color: #1e293b; font-size: 1.5rem; font-weight: 600; }
        .dashboard-links { display: flex; gap: 0.75rem; flex-wrap: wrap; }
        .dashboard-link { color: #475569; padding: 0.4rem 0.9rem; background: #f1f5f9; border-radius: 0.5rem; text-decoration: none; font-size: 0.85rem; border: 1px solid #e2e8f0; }
        .dashboard-link:hover { background: #e2e8f0; color: #1e293b; }
        .link-off { cursor: default; opacity: 0.55; }
        .dashboard-link.link-off:hover { background: #f1f5f9; color: #475569; }
        /* 右上角「使用帮助」按钮：与其它页面的 qf-help 保持一致的深黄样式 */
        .qf-help { background: #C8A200; border: 1px solid #B08E00; color: #ffffff; }
        .qf-help:hover { background: #B08E00; color: #ffffff; }
        
        .stats-grid { display: flex; gap: 0.75rem; overflow-x: auto; padding-bottom: 0.5rem; }
        .stats-grid::-webkit-scrollbar { height: 6px; }
        .stats-grid::-webkit-scrollbar-track { background: #e2e8f0; border-radius: 3px; }
        .stats-grid::-webkit-scrollbar-thumb { background: #94a3b8; border-radius: 3px; }
        .stat-card { background: #ffffff; border-radius: 0.75rem; padding: 0.75rem 1rem; box-shadow: 0 4px 16px rgba(0,0,0,0.08); min-width: 100px; flex-shrink: 0; display: flex; align-items: center; gap: 0.75rem; }
        .stat-icon { width: 2.5rem; height: 2.5rem; border-radius: 0.75rem; display: flex; align-items: center; justify-content: center; flex-shrink: 0; }
        .stat-icon.blue { background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); }
        .stat-icon.green { background: linear-gradient(135deg, #11998e 0%, #38ef7d 100%); }
        .stat-icon.orange { background: linear-gradient(135deg, #fc4a1a 0%, #f7b733 100%); }
        .stat-icon.purple { background: linear-gradient(135deg, #a18cd1 0%, #fbc2eb 100%); }
        .stat-icon.red { background: linear-gradient(135deg, #ff6b6b 0%, #ee5a24 100%); }
        .stat-icon.yellow { background: linear-gradient(135deg, #f12711 0%, #f5af19 100%); }
        .stat-icon i { color: #ffffff; font-size: 1rem; }
        .stat-content { display: flex; flex-direction: column; }
        .stat-value { font-size: 1.5rem; font-weight: 700; color: #1a1a2e; line-height: 1.2; }
        .stat-label { font-size: 0.75rem; color: #6b7280; font-weight: 500; }

        .charts-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(500px, 1fr)); gap: 1.25rem; }
        .chart-card { background: #ffffff; border-radius: 1.25rem; padding: 1.5rem; box-shadow: 0 8px 32px rgba(0,0,0,0.1); }
        .chart-title { font-size: 1.1rem; font-weight: 600; color: #1a1a2e; margin-bottom: 1.5rem; }
        .chart-container { height: 280px; }

        .recent-section { background: #ffffff; border-radius: 1.25rem; padding: 1.5rem; box-shadow: 0 8px 32px rgba(0,0,0,0.1); }
        .section-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 1.5rem; }
        .section-title { font-size: 1.1rem; font-weight: 600; color: #1a1a2e; }
        .view-all { color: #667eea; font-size: 0.9rem; text-decoration: none; }
        .view-all:hover { text-decoration: underline; }

        .table { width: 100%; border-collapse: collapse; }
        .table th, .table td { padding: 0.75rem; text-align: left; border-bottom: 1px solid #e5e7eb; }
        .table th { font-weight: 600; color: #6b7280; font-size: 0.85rem; }
        .table td { color: #374151; }
        .status-badge { display: inline-block; padding: 0.25rem 0.75rem; border-radius: 999px; font-size: 0.75rem; font-weight: 600; }
        .status-pending { background: #fef3c7; color: #d97706; }
        .status-active { background: #dbeafe; color: #2563eb; }
        .status-completed { background: #d1fae5; color: #059669; }
        .status-archived { background: #e5e7eb; color: #6b7280; }

        .progress-bar { height: 8px; background: #e5e7eb; border-radius: 4px; overflow: hidden; }
        .progress-fill { height: 100%; border-radius: 4px; transition: width 0.3s ease; }
        .progress-blue { background: linear-gradient(90deg, #667eea 0%, #764ba2 100%); }

        .online-indicator { display: inline-flex; align-items: center; gap: 0.5rem; }
        .online-dot { width: 8px; height: 8px; background: #10b981; border-radius: 50%; animation: pulse 2s infinite; }
        @keyframes pulse { 0%, 100% { opacity: 1; } 50% { opacity: 0.5; } }

        @media (max-width: 768px) {
            .dashboard-page { padding: 1rem; }
            .charts-grid { grid-template-columns: 1fr; }
            .stats-grid { grid-template-columns: repeat(2, 1fr); }
            .stat-value { font-size: 1.75rem; }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="Content" runat="server">
    <div class="dashboard-page">
        <div class="dashboard-shell">
            <header class="dashboard-header">
                <h1 class="dashboard-title">检测管理仪表盘<span style="font-size: 13px; color: #ef4444; margin-left: 10px; font-weight: normal;">（功能尚未全部完成，仅可使用"题库管理"——>添加题库，为学案中的添加测验的题库导入所用。）</span></h1>
                <div class="dashboard-links">
                    <a href="../examext/index.htm?mode=teacher" class="dashboard-link" target="_blank" rel="noopener">检测功能2</a>
                    <a href="examlist.aspx" class="dashboard-link link-off">检测列表</a>
                    <a href="exammonitor.aspx" class="dashboard-link link-off">📡 检测监控</a>
                    <a href="paper/paperlist.aspx" class="dashboard-link link-off">试卷管理</a>
                    <a href="question/banklist.aspx" class="dashboard-link">题库管理</a>
                    <a href="examadd.aspx" class="dashboard-link link-off">创建检测</a>
                    <asp:HyperLink ID="HLHelp" runat="server" NavigateUrl="~/help/teacher-exam.html" Target="_blank" CssClass="dashboard-link qf-help" ToolTip="打开检测与题库使用帮助">使用帮助</asp:HyperLink>
                </div>
            </header>

            <div class="stats-grid">
                <div class="stat-card">
                    <div class="stat-icon blue"><i>📝</i></div>
                    <div class="stat-content">
                        <div class="stat-value"><asp:Literal ID="ltlTotalExams" runat="server">0</asp:Literal></div>
                        <div class="stat-label">总检测数</div>
                    </div>
                </div>
                <div class="stat-card">
                    <div class="stat-icon green"><i>✅</i></div>
                    <div class="stat-content">
                        <div class="stat-value"><asp:Literal ID="ltlCompletedExams" runat="server">0</asp:Literal></div>
                        <div class="stat-label">已完成检测</div>
                    </div>
                </div>
                <div class="stat-card">
                    <div class="stat-icon orange"><i>🎯</i></div>
                    <div class="stat-content">
                        <div class="stat-value"><asp:Literal ID="ltlActiveExams" runat="server">0</asp:Literal></div>
                        <div class="stat-label">进行中检测</div>
                    </div>
                </div>
                <div class="stat-card">
                    <div class="stat-icon purple"><i>👥</i></div>
                    <div class="stat-content">
                        <div class="stat-value"><asp:Literal ID="ltlTotalStudents" runat="server">0</asp:Literal></div>
                        <div class="stat-label">参与学生数</div>
                    </div>
                </div>
                <div class="stat-card">
                    <div class="stat-icon red"><i>📊</i></div>
                    <div class="stat-content">
                        <div class="stat-value"><asp:Literal ID="ltlAvgScore" runat="server">0</asp:Literal></div>
                        <div class="stat-label">平均分</div>
                    </div>
                </div>
                <div class="stat-card">
                    <div class="stat-icon yellow"><i>🎊</i></div>
                    <div class="stat-content">
                        <div class="stat-value"><asp:Literal ID="ltlPassRate" runat="server">0</asp:Literal>%</div>
                        <div class="stat-label">及格率</div>
                    </div>
                </div>
            </div>

            <div class="charts-grid">
                <div class="chart-card">
                    <h3 class="chart-title">近7天检测趋势</h3>
                    <div class="chart-container">
                        <canvas id="examTrendChart"></canvas>
                    </div>
                </div>
                <div class="chart-card">
                    <h3 class="chart-title">成绩分布统计</h3>
                    <div class="chart-container">
                        <canvas id="scoreDistributionChart"></canvas>
                    </div>
                </div>
            </div>

            <div class="recent-section">
                <div class="section-header">
                    <h3 class="section-title">最近检测</h3>
                    <a href="examlist.aspx" class="view-all link-off">查看全部 →</a>
                </div>
                <table class="table">
                    <thead>
                        <tr>
                            <th>检测名称</th>
                            <th>时间</th>
                            <th>状态</th>
                            <th>参与人数</th>
                            <th>平均分</th>
                            <th>操作</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptRecentExams" runat="server">
                            <ItemTemplate>
                                <tr>
                                    <td><%# Eval("ExamName") %></td>
                                    <td><%# Eval("StartTime", "{0:MM-dd HH:mm}") %></td>
                                    <td>
                                        <span class='status-badge status-<%# Eval("Status") %>'>
                                            <%# GetStatusText(Eval("Status")) %>
                                        </span>
                                    </td>
                                    <td><%# Eval("ParticipantCount") %> 人</td>
                                    <td><%# Eval("AvgScore") %> 分</td>
                                    <td>
                                        <a href='exammonitor.aspx?id=<%# Eval("ExamId") %>' class="view-all link-off">监控</a>
                                        <a href='examresult.aspx?id=<%# Eval("ExamId") %>' class="view-all link-off" style="margin-left:10px">结果</a>
                                    </td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
            </div>

            <div class="recent-section">
                <div class="section-header">
                    <h3 class="section-title">实时答题监控</h3>
                    <span class="online-indicator"><span class="online-dot"></span> 实时更新</span>
                </div>
                <table class="table">
                    <thead>
                        <tr>
                            <th>学生</th>
                            <th>班级</th>
                            <th>检测</th>
                            <th>进度</th>
                            <th>用时</th>
                            <th>状态</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptRealtimeAnswers" runat="server">
                            <ItemTemplate>
                                <tr>
                                    <td><%# Eval("StudentName") %></td>
                                    <td><%# Eval("ClassName") %></td>
                                    <td><%# Eval("ExamName") %></td>
                                    <td>
                                        <div class="progress-bar">
                                            <div class="progress-fill progress-blue" style='width:<%# Eval("Progress") %>%'></div>
                                        </div>
                                        <span style="font-size:0.8rem;color:#6b7280"><%# Eval("Progress") %>%</span>
                                    </td>
                                    <td><%# FormatDuration(Eval("Duration")) %></td>
                                    <td>
                                        <span class='status-badge status-<%# (int)Eval("Status") == 0 ? "active" : "completed" %>'>
                                            <%# (int)Eval("Status") == 0 ? "答题中" : "已提交" %>
                                        </span>
                                    </td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        $(document).ready(function () {
            // 检测列表 / 检测监控 / 试卷管理 / 创建检测 / 查看全部 / 行内监控与结果：功能未完成，保留原链接但不跳转
            $('.link-off').on('click', function (e) {
                e.preventDefault();
                return false;
            });

            var examTrendCtx = document.getElementById('examTrendChart').getContext('2d');
            new Chart(examTrendCtx, {
                type: 'line',
                data: {
                    labels: ['周一', '周二', '周三', '周四', '周五', '周六', '周日'],
                    datasets: [{
                        label: '检测数',
                        data: [<%= ExamTrendData %>],
                        borderColor: '#667eea',
                        backgroundColor: 'rgba(102, 126, 234, 0.1)',
                        fill: true,
                        tension: 0.4
                    }]
                },
                options: {
                    responsive: true,
                    plugins: { legend: { display: false } },
                    scales: {
                        y: { beginAtZero: true, grid: { color: '#f3f4f6' } },
                        x: { grid: { display: false } }
                    }
                }
            });

            var scoreCtx = document.getElementById('scoreDistributionChart').getContext('2d');
            new Chart(scoreCtx, {
                type: 'bar',
                data: {
                    labels: ['0-59', '60-69', '70-79', '80-89', '90-100'],
                    datasets: [{
                        label: '人数',
                        data: [<%= ScoreDistributionData %>],
                        backgroundColor: ['#ef4444', '#f59e0b', '#84cc16', '#22c55e', '#10b981'],
                        borderRadius: 8
                    }]
                },
                options: {
                    responsive: true,
                    plugins: { legend: { display: false } },
                    scales: {
                        y: { beginAtZero: true, grid: { color: '#f3f4f6' } },
                        x: { grid: { display: false } }
                    }
                }
            });

            setInterval(function () {
                location.reload();
            }, 30000);
        });
    </script>
</asp:Content>
