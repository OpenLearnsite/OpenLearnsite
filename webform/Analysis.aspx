<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Analysis.aspx.cs" Inherits="webform_Analysis" ResponseEncoding="utf-8" Culture="zh-CN" UICulture="zh-CN" %>

<!DOCTYPE html>
<html lang="zh-CN">
<head id="Head1" runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>学生成绩分析</title>
    <link href="../js/css/tailwind-utilities-2.2.19.min.css" rel="stylesheet">
    <link rel="stylesheet" type="text/css" href="../css/theme/teacher/Analysis.css" />
    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
    <style type="text/css">
        .analysis-page { background: #f8fafc; min-height: 100vh; }
        .analysis-header { background: linear-gradient(135deg, #312e81 0%, #4338ca 100%); color: white; padding: 2rem; }
        .analysis-header h1 { margin: 0 0 0.5rem 0; font-size: 1.75rem; }
        .analysis-header p { margin: 0; opacity: 0.9; }
        .analysis-body { padding: 1.5rem; max-width: 1400px; margin: 0 auto; }
        .stats-row { display: flex; gap: 0.5rem; flex-wrap: nowrap; margin-bottom: 1rem; }
        .stat-card { background: white; border-radius: 0.5rem; padding: 0.5rem; flex: 1; min-width: 100px; box-shadow: 0 1px 3px rgba(0,0,0,0.1); }
        .stat-card h3 { margin: 0; font-size: 1.25rem; color: #1e40af; }
        .stat-card p { margin: 0.25rem 0 0 0; color: #64748b; font-size: 0.75rem; }
        .stat-card.excellent { border-left: 4px solid #22c55e; }
        .stat-card.good { border-left: 4px solid #3b82f6; }
        .stat-card.pass { border-left: 4px solid #f59e0b; }
        .stat-card.fail { border-left: 4px solid #ef4444; }
        .section { background: white; border-radius: 0.75rem; padding: 1.25rem; margin-bottom: 1.25rem; box-shadow: 0 1px 3px rgba(0,0,0,0.1); }
        .section-title { font-size: 1.125rem; font-weight: 600; margin: 0 0 1rem 0; color: #1e293b; border-bottom: 1px solid #e2e8f0; padding-bottom: 0.75rem; }
        .score-table { width: 100%; border-collapse: collapse; }
        .score-table th, .score-table td { padding: 0.75rem; text-align: left; border-bottom: 1px solid #e2e8f0; }
        .score-table th { background: #f8fafc; font-weight: 600; color: #475569; }
        .score-table tr:hover { background: #f8fafc; }
        .score-table .clickable { cursor: pointer; }
        .score-table .clickable:hover { background: #eef2ff; }
        .score-badge { display: inline-block; padding: 0.25rem 0.75rem; border-radius: 9999px; font-size: 0.75rem; font-weight: 600; }
        .score-badge.excellent { background: #dcfce7; color: #166534; }
        .score-badge.good { background: #dbeafe; color: #1e40af; }
        .score-badge.pass { background: #fef3c7; color: #92400e; }
        .score-badge.fail { background: #fee2e2; color: #991b1b; }
        .accuracy-bar { display: flex; align-items: center; gap: 0.5rem; }
        .accuracy-bar .bar { flex: 1; height: 8px; background: #e2e8f0; border-radius: 4px; overflow: hidden; }
        .accuracy-bar .bar-fill { height: 100%; border-radius: 4px; }
        .accuracy-bar .bar-fill.high { background: #22c55e; }
        .accuracy-bar .bar-fill.medium { background: #f59e0b; }
        .accuracy-bar .bar-fill.low { background: #ef4444; }
        .error-list { display: flex; flex-wrap: wrap; gap: 0.5rem; }
        .error-tag { background: #fee2e2; color: #991b1b; padding: 0.25rem 0.75rem; border-radius: 0.5rem; font-size: 0.75rem; }
        .error-tag.not-signed { background: #f1f5f9; color: #94a3b8; }
        .no-student { color: #94a3b8; font-style: italic; }
        .modal { display: none; position: fixed; top: 0; left: 0; width: 100%; height: 100%; background: rgba(0,0,0,0.5); z-index: 1000; }
        .modal.show { display: flex; align-items: center; justify-content: center; }
        .modal-content { background: white; border-radius: 1rem; max-width: 800px; width: 90%; max-height: 90vh; overflow-y: auto; }
        .modal-header { padding: 1.25rem 1.5rem; border-bottom: 1px solid #e2e8f0; display: flex; justify-content: space-between; align-items: center; }
        .modal-header h3 { margin: 0; }
        .expand-btn {
            background: #3b82f6;
            color: white;
            border: none;
            padding: 0.25rem 0.75rem;
            border-radius: 0.5rem;
            font-size: 0.75rem;
            font-weight: 600;
            cursor: pointer;
            transition: background-color 0.2s;
        }
        .expand-btn:hover {
            background: #2563eb;
        }
        .chart-container {
            height: 200px;
        }
        .modal-close { background: none; border: none; font-size: 1.5rem; cursor: pointer; color: #64748b; }
        .modal-body { padding: 1.5rem; }
        .detail-item { margin-bottom: 1rem; }
        .detail-item label { font-weight: 600; color: #475569; display: block; margin-bottom: 0.25rem; }
        .detail-item .value { color: #1e293b; }
        .question-result { padding: 1rem; border-radius: 0.5rem; margin-bottom: 0.75rem; }
        .question-result.correct { background: #f0fdf4; border-left: 4px solid #22c55e; }
        .question-result.wrong { background: #fef2f2; border-left: 4px solid #ef4444; }
        .distribution-chart { display: flex; height: 120px; align-items: flex-end; gap: 1rem; padding: 1rem 0; }
        .distribution-bar { flex: 1; display: flex; flex-direction: column; align-items: center; }
        .distribution-bar .bar { width: 100%; border-radius: 0.5rem 0.5rem 0 0; }
        .distribution-bar .label { margin-top: 0.5rem; font-size: 0.75rem; color: #64748b; }
        .distribution-bar .count { font-weight: 600; color: #1e293b; }
        .refresh-info { text-align: center; color: #64748b; font-size: 0.875rem; margin-bottom: 1rem; }
        .action-btn { background: #3b82f6; color: white; border: none; padding: 0.5rem 1rem; border-radius: 0.5rem; cursor: pointer; font-size: 0.875rem; }
        .action-btn:hover { background: #2563eb; }
        .view-detail { color: #3b82f6; cursor: pointer; font-size: 0.875rem; }
        .view-detail:hover { text-decoration: underline; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="analysis-page">
            <div class="analysis-header">
                <h1>学生成绩分析</h1>
                <p>查看班级测验得分、用时、题目正确率与未参加名单，支持详细错误分析。</p>
            </div>

            <div class="analysis-body">
                <div class="refresh-info">
                    <div style="display: flex; align-items: center; justify-content: center; margin-bottom: 1rem; gap: 1rem;">
                        <div>
                            <label for="ddlGrade" style="margin-right: 0.5rem; font-size: 0.875rem; color: #475569;">年级：</label>
                            <select id="ddlGrade" name="ddlGrade" onchange="this.form.submit();" style="padding: 0.25rem 0.5rem; border-radius: 0.375rem; border: 1px solid #e2e8f0; font-size: 0.875rem;" <%= !IsTeacher ? "disabled" : "" %>>
                                <% foreach (var grade in Grades) { %>
                                    <option value="<%= grade %>" <%= grade == SelectedGrade ? "selected" : "" %>>
                                        <%= grade %>年级
                                    </option>
                                <% } %>
                            </select>
                        </div>
                        <div>
                            <label for="ddlClass" style="margin-right: 0.5rem; font-size: 0.875rem; color: #475569;">班级：</label>
                            <select id="ddlClass" name="ddlClass" onchange="this.form.submit();" style="padding: 0.25rem 0.5rem; border-radius: 0.375rem; border: 1px solid #e2e8f0; font-size: 0.875rem;" <%= !IsTeacher ? "disabled" : "" %>>
                                <% foreach (var cls in Classes) { %>
                                    <option value="<%= cls %>" <%= cls == SelectedClass ? "selected" : "" %>>
                                        <%= cls %>班
                                    </option>
                                <% } %>
                            </select>
                        </div>
                        <div>
                            <label for="ddlEid" style="margin-right: 0.5rem; font-size: 0.875rem; color: #475569;">答卷：</label>
                            <select id="ddlEid" name="ddlEid" onchange="this.form.submit();" style="padding: 0.25rem 0.5rem; border-radius: 0.375rem; border: 1px solid #e2e8f0; font-size: 0.875rem;" <%= !IsTeacher ? "disabled" : "" %>>
                                <% foreach (var exam in Exams) { %>
                                    <option value="<%= exam.Eid %>" <%= exam.Eid.ToString() == SelectedEid ? "selected" : "" %>>
                                        <%= exam.Etitle %>
                                    </option>
                                <% } %>
                            </select>
                        </div>
                        <asp:Button ID="BtnFilter" runat="server" Text="筛选" OnClick="BtnFilter_Click" CssClass="action-btn" />
                    </div>
                    <div style="text-align: center;">
                        <%=PageStatus %>
                        <asp:Button ID="BtnRefresh" runat="server" Text="刷新数据" OnClick="BtnRefresh_Click" CssClass="action-btn" style="margin-left: 1rem;" />
                    </div>
                </div>

                <div class="section">
                    <h3 class="section-title">成绩分布</h3>
                    <div class="stats-row">
                        <div class="stat-card">
                            <h3><%=TotalStudents %>人</h3>
                            <p>班级总人数</p>
                        </div>
                        <div class="stat-card">
                            <h3><%=Persons %>人</h3>
                            <p>已参与测验</p>
                        </div>
                        <div class="stat-card">
                            <h3><%=avgScore %>分</h3>
                            <p>平均分</p>
                        </div>
                        <div class="stat-card">
                            <h3><%=avgSpent %>秒</h3>
                            <p>平均用时</p>
                        </div>
                        <div class="stat-card excellent">
                            <h3><%=ExcellentCount %>人</h3>
                            <p>优秀 (≥90分)</p>
                        </div>
                        <div class="stat-card good">
                            <h3><%=GoodCount %>人</h3>
                            <p>良好 (80-89分)</p>
                        </div>
                        <div class="stat-card pass">
                            <h3><%=PassCount %>人</h3>
                            <p>及格 (60-79分)</p>
                        </div>
                        <div class="stat-card fail">
                            <h3><%=FailCount %>人</h3>
                            <p>不及格 (<60分)</p>
                        </div>
                    </div>

                </div>

                <div class="section">
                    <h3 class="section-title">未测验学生名单 (<%=NoPersons %>人)</h3>
                    <div class="error-list">
                        <asp:Repeater ID="RepeaterNo" runat="server">
                            <ItemTemplate>
                                <span class="error-tag <%# Convert.ToBoolean(Eval("IsSigned")) ? "" : "not-signed" %>"><%# GetSnumLastTwo(Eval("Snum")) %> <%# Eval("Sname") %></span>
                            </ItemTemplate>
                        </asp:Repeater>
                        <asp:Label ID="LabelNoAbsent" runat="server" Text="全部学生已完成测验" CssClass="no-student" Visible="false"></asp:Label>
                    </div>
                </div>

                <div class="section">
                    <h3 class="section-title">学生成绩详情 <span style="font-weight: normal; font-size: 0.875rem; color: #64748b;">（点击姓名查看详细答题情况）</span></h3>
                    <asp:Repeater ID="RepeaterList" runat="server">
                        <HeaderTemplate>
                            <table class="score-table">
                                <thead>
                                    <tr>
                                        <th style="width: 80px;" class="sortable" data-sort="num">学号</th>
                                        <th style="width: 50px;" class="sortable" data-sort="index">序号</th>
                                        <th style="width: 100px;">姓名</th>
                                        <th style="width: 80px;" class="sortable" data-sort="score">成绩</th>
                                        <th style="width: 80px;">等级</th>
                                        <th style="width: 80px;">用时</th>
                                        <th style="width: 80px;">错题数</th>
                                        <th class="sortable" data-sort="rev">是否订正</th>
                                        <th style="width: 80px;">操作</th>
                                    </tr>
                                </thead>
                                <tbody>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <tr class="clickable" onclick="showStudentDetail(<%# Container.ItemIndex %>)">
                                
                                <td class="student-num"><%# Eval("Asnum") %></td>
                                <td class="student-index"><%# Container.ItemIndex + 1 %></td>
                                <td><%# HttpUtility.UrlDecode(Eval("Asname").ToString()) %></td>
                                <td class="student-score"><strong><%# Eval("Ascore") %></strong>分</td>
                                <td><span class="score-badge <%# GetScoreClass(Eval("Ascore"), CurrentExamScore) %>"><%# GetScoreLevel(Eval("Ascore"), CurrentExamScore) %></span></td>
                                <td><%# Eval("Aspent") %>秒</td>
                                <td><%# Eval("WrongCount") %>题</td>
                                <td class="student-rev">
                                    <%# Convert.ToBoolean(Eval("Arev")) ? "<span style='color: #22c55e; font-weight: bold;'>√</span>" : "<span style='color: #ef4444; font-weight: bold;'>×</span>" %>
                                </td>
                                <td>
                                    <span class="view-detail">查看详情</span>
                                    <span style="margin-left: 1rem;">
                                        <%# ShowDeleteLink(Eval("Aid"), Request.QueryString["eid"], Eval("Asid")) %>
                                    </span>
                                </td>
                            </tr>
                        </ItemTemplate>
                        <FooterTemplate>
                                </tbody>
                            </table>
                        </FooterTemplate>
                    </asp:Repeater>
                </div>

                <% if (IsTeacher) { %>
                <div class="section">
                    <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 1rem;">
                        <h3 class="section-title">题目分析（按错误率排序）</h3>
                        <div style="display: flex; gap: 0.5rem;">
                            <button type="button" class="expand-btn" onclick="expandAll()">全部展开</button>
                            <button type="button" class="expand-btn" onclick="collapseAll()">全部收起</button>
                        </div>
                    </div>
                    <asp:Repeater ID="RepeaterAnalysis" runat="server">
                        <HeaderTemplate>
                            <table class="score-table">
                                <thead>
                                    <tr>
                                        <th style="width: 50px;">序号</th>
                                        <th style="width: 80px;">题型</th>
                                        <th>题目内容</th>
                                        <th style="width: 80px;">答对数</th>
                                        <th style="width: 80px;">答错数</th>
                                        <th style="width: 120px;">正确率</th>
                                        <th style="width: 120px;">错误率</th>
                                        <th style="width: 80px;">操作</th>
                                    </tr>
                                </thead>
                                <tbody>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <tr>
                                <td><%# Container.ItemIndex + 1 %></td>
                                <td><%# Eval("QuestionTypeText") %></td>
                                <td><%# GetShortTitle(Eval("QuestionTitle").ToString()) %></td>
                                <td style="color: #22c55e;"><%# Eval("CorrectCount") %></td>
                                <td style="color: #ef4444;"><%# Eval("WrongCount") %></td>
                                <td>
                                    <div class="accuracy-bar">
                                        <span><%# Eval("Accuracy") %>%</span>
                                        <div class="bar"><div class="bar-fill <%# GetAccuracyClass(Eval("Accuracy")) %>" style="width: <%# Eval("Accuracy") %>%;"></div></div>
                                    </div>
                                </td>
                                <td>
                                    <div class="accuracy-bar">
                                        <span style="color: #ef4444;"><%# Eval("ErrorRate") %>%</span>
                                        <div class="bar"><div class="bar-fill low" style="width: <%# Eval("ErrorRate") %>%;"></div></div>
                                    </div>
                                </td>
                                <td style="width: 80px;">
                                    <button type="button" class="expand-btn" onclick="toggleChart('chart-<%# Container.ItemIndex %>')" style="display: <%# Eval("QuestionTypeText").ToString() == "单选题" || Eval("QuestionTypeText").ToString() == "多选题" ? "inline-block" : "none" %>">
                                        展开
                                    </button>
                                </td>
                            </tr>
                            <tr id="chart-row-<%# Container.ItemIndex %>" style="display: <%# Eval("QuestionTypeText").ToString() == "单选题" || Eval("QuestionTypeText").ToString() == "多选题" ? "table-row" : "none" %>">
                                <td colspan="8">
                                    <div id="chart-<%# Container.ItemIndex %>" class="chart-container" style="display: none; padding: 1rem; border-top: 1px solid #e2e8f0;">
                                        <div style="display: flex; gap: 2rem; align-items: flex-start;">
                                            <div style="flex: 1;">
                                                <h4>选项分布（条形图）</h4>
                                                <canvas id="bar-chart-<%# Container.ItemIndex %>"></canvas>
                                            </div>
                                            <div style="min-width: 200px; padding: 1rem; background: #f8fafc; border-radius: 8px;">
                                                <h4 style="font-size: 14px; margin-bottom: 0.75rem; color: #334155;">选项图例</h4>
                                                <div id="legend-<%# Container.ItemIndex %>" class="chart-legend" style="display: flex; flex-direction: column; gap: 0.5rem;"></div>
                                            </div>
                                            <div style="flex: 1;">
                                                <h4>选项占比（饼图）</h4>
                                                <canvas id="pie-chart-<%# Container.ItemIndex %>"></canvas>
                                            </div>
                                        </div>
                                    </div>
                                </td>
                            </tr>
                        </ItemTemplate>
                        <FooterTemplate>
                                </tbody>
                            </table>
                        </FooterTemplate>
                    </asp:Repeater>
                </div>
                <% } %>

                <% if (IsTeacher) { %>
                <div class="section">
                    <h3 class="section-title">高频错题（错误率≥50%）</h3>
                    <asp:Repeater ID="RepeaterHighError" runat="server">
                        <HeaderTemplate>
                            <table class="score-table">
                                <thead>
                                    <tr>
                                        <th style="width: 50px;">序号</th>
                                        <th style="width: 80px;">题型</th>
                                        <th>题目内容</th>
                                        <th style="width: 80px;">错误率</th>
                                        <th>主要错误</th>
                                    </tr>
                                </thead>
                                <tbody>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <tr style="background: #fef2f2;">
                                <td><%# Container.ItemIndex + 1 %></td>
                                <td><%# Eval("QuestionTypeText") %></td>
                                <td><%# GetShortTitle(Eval("QuestionTitle").ToString()) %></td>
                                <td style="color: #ef4444; font-weight: 600;"><%# Eval("ErrorRate") %>%</td>
                                <td><%# Eval("CommonWrongAnswer") %></td>
                            </tr>
                        </ItemTemplate>
                        <FooterTemplate>
                                </tbody>
                            </table>
                        </FooterTemplate>
                    </asp:Repeater>
                    <asp:Label ID="LabelNoHighError" runat="server" Text="暂无高频错题" CssClass="no-student" Visible="false"></asp:Label>
                </div>
                <% } %>

                </div>
            </div>
        </div>

        <div class="modal" id="studentModal">
            <div class="modal-content">
                <div class="modal-header">
                    <h3 id="modalTitle">学生答题详情</h3>
                    <button type="button" class="modal-close" onclick="closeModal()">&times;</button>
                </div>
                <div class="modal-body" id="modalBody">
                </div>
            </div>
        </div>

        <asp:HiddenField ID="HiddenStudentData" runat="server" />
    </form>

    <script type="text/javascript">
        var studentData = <%=StudentJsonData %>;
        var chartInstances = {};

        function showStudentDetail(index) {
            var student = studentData.students[index];
            if (!student) return;

            var title = student.name + ' 的答题详情';
            document.getElementById('modalTitle').innerText = title;

            var html = '<div class="detail-item"><label>学号</label><span class="value">' + student.num + '</span></div>';
            html += '<div class="detail-item"><label>成绩</label><span class="value"><strong>' + student.score + '</strong> 分 (' + student.level + ')</span></div>';
            html += '<div class="detail-item"><label>用时</label><span class="value">' + student.spent + ' 秒</span></div>';
            html += '<div class="detail-item"><label>正确率</label><span class="value">' + student.accuracy + '%</span></div>';
            html += '<div class="detail-item"><label>错题数</label><span class="value" style="color: #ef4444;">' + student.wrongCount + ' 题</span></div>';
            html += '<hr style="margin: 1rem 0; border: none; border-top: 1px solid #e2e8f0;"/>';
            html += '<h4 style="margin: 0 0 1rem 0;">答题详情</h4>';

            if (student.answers && student.answers.length > 0) {
                for (var i = 0; i < student.answers.length; i++) {
                    var ans = student.answers[i];
                    var cls = ans.isCorrect ? 'correct' : 'wrong';
                    var status = ans.isCorrect ? '正确' : '错误';
                    html += '<div class="question-result ' + cls + '">';
                    html += '<div style="display: flex; justify-content: space-between; margin-bottom: 0.5rem;">';
                    html += '<strong>第' + (i + 1) + '题 (' + ans.typeText + ')</strong>';
                    html += '<span style="color: ' + (ans.isCorrect ? '#22c55e' : '#ef4444') + ';">' + status + '</span>';
                    html += '</div>';
                    html += '<div style="font-size: 0.875rem; color: #475569; margin-bottom: 0.5rem;">' + ans.title + '</div>';
                    if (!ans.isCorrect) {
                        html += '<div style="font-size: 0.875rem;"><span style="color: #ef4444;">学生答案：</span>' + ans.studentAnswer + '</div>';
                        html += '<div style="font-size: 0.875rem;"><span style="color: #22c55e;">正确答案：</span>' + ans.correctAnswer + '</div>';
                    } else {
                        html += '<div style="font-size: 0.875rem;"><span style="color: #22c55e;">正确答案：</span>' + ans.correctAnswer + '</div>';
                    }
                    html += '</div>';
                }
            } else {
                html += '<p class="no-student">暂无答题详情</p>';
            }

            document.getElementById('modalBody').innerHTML = html;
            document.getElementById('studentModal').classList.add('show');
        }

        function closeModal() {
            document.getElementById('studentModal').classList.remove('show');
        }

        document.getElementById('studentModal').addEventListener('click', function(e) {
            if (e.target === this) {
                closeModal();
            }
        });

        // 展开/折叠图表
        function toggleChart(chartId) {
            const chartContainer = document.getElementById(chartId);
            const button = chartContainer.parentElement.parentElement.previousElementSibling.querySelector('.expand-btn');
            if (chartContainer.style.display === 'none') {
                chartContainer.style.display = 'block';
                button.textContent = '折叠';
                // 绘制图表
                drawCharts(chartId);
            } else {
                chartContainer.style.display = 'none';
                button.textContent = '展开';
            }
        }

        // 全部展开
        function expandAll() {
            const chartContainers = document.querySelectorAll('.chart-container');
            chartContainers.forEach((container, index) => {
                if (container.style.display === 'none') {
                    container.style.display = 'block';
                    const button = container.parentElement.parentElement.previousElementSibling.querySelector('.expand-btn');
                    if (button) {
                        button.textContent = '折叠';
                        // 绘制图表
                        drawCharts(container.id);
                    }
                }
            });
        }

        // 全部收起
        function collapseAll() {
            const chartContainers = document.querySelectorAll('.chart-container');
            chartContainers.forEach((container, index) => {
                if (container.style.display === 'block') {
                    container.style.display = 'none';
                    const button = container.parentElement.parentElement.previousElementSibling.querySelector('.expand-btn');
                    if (button) {
                        button.textContent = '展开';
                    }
                }
            });
        }

        // 绘制图表
        function drawCharts(chartId) {
            const index = chartId.split('-')[1];
            const barChartId = 'bar-chart-' + index;
            const pieChartId = 'pie-chart-' + index;

            // 从真实数据中获取选项分布
            var baseLabels = [];
            var data = [];
            var optionTexts = {};
            
            // 查找当前题目的选项分布数据
            var correctOption = '';
            var correctOptions = [];
            if (studentData.questionStats && studentData.questionStats[index]) {
                const questionStat = studentData.questionStats[index];
                const optionDistribution = questionStat.optionDistribution;
                if (optionDistribution) {
                    baseLabels = Object.keys(optionDistribution).sort();
                    data = baseLabels.map(function(label) { return optionDistribution[label] || 0; });
                }
                if (questionStat.optionTexts) {
                    optionTexts = questionStat.optionTexts;
                }
                // 获取正确选项
                correctOption = questionStat.correctOption || '';
                correctOptions = correctOption.split(',').filter(function(s) { return s; });
            }
            
            if (baseLabels.length === 0) {
                baseLabels = ['A', 'B', 'C', 'D'];
                data = [0, 0, 0, 0];
            }
            
            const labels = baseLabels;

            // 为canvas元素设置固定大小
            const barCanvas = document.getElementById(barChartId);
            const pieCanvas = document.getElementById(pieChartId);
            barCanvas.width = 300;
            barCanvas.height = 160;
            pieCanvas.width = 300;
            pieCanvas.height = 160;

            // 销毁之前的图表实例
            if (chartInstances[barChartId]) {
                chartInstances[barChartId].destroy();
            }
            if (chartInstances[pieChartId]) {
                chartInstances[pieChartId].destroy();
            }

            // 绘制条形图
            const barCtx = barCanvas.getContext('2d');
            // 条形图：正确答案蓝色，错误答案黑色
            var bgColors = labels.map(function(label) {
                return correctOptions.indexOf(label) !== -1 ? 'rgba(37, 99, 235, 0.7)' : 'rgba(51, 51, 51, 0.5)';
            });
            var borderColors = labels.map(function(label) {
                return correctOptions.indexOf(label) !== -1 ? 'rgba(37, 99, 235, 1)' : 'rgba(51, 51, 51, 1)';
            });

            chartInstances[barChartId] = new Chart(barCtx, {
                type: 'bar',
                data: {
                    labels: labels,
                    datasets: [{
                        label: '选择人数',
                        data: data,
                        backgroundColor: bgColors,
                        borderColor: borderColors,
                        borderWidth: 1
                    }]
                },
                options: {
                    responsive: false,
                    maintainAspectRatio: true,
                    plugins: {
                        tooltip: {
                            callbacks: {
                                label: function(context) {
                                    const label = context.label || '';
                                    const value = context.raw || 0;
                                    const fullText = optionTexts[label] ? label + '. ' + optionTexts[label] : label;
                                    return `${fullText}: ${value}人`;
                                }
                            }
                        }
                    },
                    scales: {
                        y: {
                            beginAtZero: true,
                            ticks: {
                                precision: 0
                            }
                        }
                    }
                }
            });

            // 绘制饼图
            const pieCtx = pieCanvas.getContext('2d');
            // 饼图颜色也保持与条形图一致
            var pieBgColors = labels.map(function(label) {
                return correctOptions.indexOf(label) !== -1 ? 'rgba(37, 99, 235, 0.7)' : 'rgba(51, 51, 51, 0.5)';
            });
            var pieBorderColors = labels.map(function(label) {
                return correctOptions.indexOf(label) !== -1 ? 'rgba(37, 99, 235, 1)' : 'rgba(51, 51, 51, 1)';
            });
            chartInstances[pieChartId] = new Chart(pieCtx, {
                type: 'pie',
                data: {
                    labels: labels,
                    datasets: [{
                        data: data,
                        backgroundColor: pieBgColors,
                        borderColor: pieBorderColors,
                        borderWidth: 1
                    }]
                },
                options: {
                    responsive: false,
                    maintainAspectRatio: true,
                    plugins: {
                        legend: {
                            display: false
                        },
                        tooltip: {
                            callbacks: {
                                label: function(context) {
                                    const label = context.label || '';
                                    const value = context.raw || 0;
                                    const total = context.dataset.data.reduce((a, b) => a + b, 0);
                                    const percentage = Math.round((value / total) * 100);
                                    const fullText = optionTexts[label] ? label + '. ' + optionTexts[label] : label;
                                    return `${fullText}: ${value}人 (${percentage}%)`;
                                }
                            }
                        }
                    }
                }
            });

            // 渲染图例
            const legendContainer = document.getElementById('legend-' + index);
            if (legendContainer) {
                legendContainer.innerHTML = '';
                baseLabels.forEach(function(label, i) {
                    if (optionTexts[label]) {
                        const legendItem = document.createElement('div');
                        legendItem.style.display = 'flex';
                        legendItem.style.alignItems = 'center';
                        legendItem.style.gap = '0.5rem';
                        legendItem.style.fontSize = '12px';
                        
                        const colorBox = document.createElement('span');
                        colorBox.style.width = '12px';
                        colorBox.style.height = '12px';
                        colorBox.style.borderRadius = '3px';
                        colorBox.style.backgroundColor = correctOptions.indexOf(label) !== -1 ? '#2563eb' : '#333333';
                        
                        const labelText = document.createElement('span');
                        labelText.style.color = '#475569';
                        labelText.textContent = label + '. ' + optionTexts[label];
                        labelText.style.maxWidth = '300px';
                        labelText.style.overflow = 'hidden';
                        labelText.style.textOverflow = 'ellipsis';
                        labelText.style.whiteSpace = 'nowrap';
                        labelText.title = label + '. ' + optionTexts[label];
                        
                        legendItem.appendChild(colorBox);
                        legendItem.appendChild(labelText);
                        legendContainer.appendChild(legendItem);
                    }
                });
            }
        }

        // 排序功能
        (function() {
            var sortDirections = {};

            document.querySelectorAll('.sortable').forEach(function(header) {
                header.style.cursor = 'pointer';
                header.addEventListener('click', function() {
                    var sortKey = this.getAttribute('data-sort');
                    var table = this.closest('table');
                    var tbody = table.querySelector('tbody');
                    var rows = Array.from(tbody.querySelectorAll('tr'));

                    // Toggle sort direction
                    if (!sortDirections[sortKey]) {
                        sortDirections[sortKey] = 'asc';
                    } else {
                        sortDirections[sortKey] = sortDirections[sortKey] === 'asc' ? 'desc' : 'asc';
                    }
                    var direction = sortDirections[sortKey];

                    // Update header indicators
                    document.querySelectorAll('.sortable').forEach(function(h) {
                        h.textContent = h.textContent.replace(' ▲', '').replace(' ▼', '');
                    });
                    this.textContent += direction === 'asc' ? ' ▲' : ' ▼';

                    // Sort rows
                    rows.sort(function(a, b) {
                        var aVal, bVal;

                        if (sortKey === 'num') {
                            aVal = a.querySelector('.student-num') ? a.querySelector('.student-num').textContent.trim() : '';
                            bVal = b.querySelector('.student-num') ? b.querySelector('.student-num').textContent.trim() : '';
                            aVal = parseInt(aVal) || 0;
                            bVal = parseInt(bVal) || 0;
                        } else if (sortKey === 'index') {
                            aVal = a.querySelector('.student-index') ? parseInt(a.querySelector('.student-index').textContent.trim()) : 0;
                            bVal = b.querySelector('.student-index') ? parseInt(b.querySelector('.student-index').textContent.trim()) : 0;
                        } else if (sortKey === 'score') {
                            aVal = a.querySelector('.student-score') ? parseFloat(a.querySelector('.student-score').textContent.trim()) : 0;
                            bVal = b.querySelector('.student-score') ? parseFloat(b.querySelector('.student-score').textContent.trim()) : 0;
                        } else if (sortKey === 'rev') {
                            aVal = a.querySelector('.student-rev') ? a.querySelector('.student-rev').textContent.trim() : '';
                            bVal = b.querySelector('.student-rev') ? b.querySelector('.student-rev').textContent.trim() : '';
                        }

                        if (direction === 'asc') {
                            return aVal > bVal ? 1 : aVal < bVal ? -1 : 0;
                        } else {
                            return aVal < bVal ? 1 : aVal > bVal ? -1 : 0;
                        }
                    });

                    // Re-append sorted rows
                    rows.forEach(function(row) {
                        tbody.appendChild(row);
                    });
                });
            });
        })();
    </script>
</body>
</html>
