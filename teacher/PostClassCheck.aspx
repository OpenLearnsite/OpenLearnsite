<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PostClassCheck.aspx.cs" Inherits="Teacher_PostClassCheck" MasterPageFile="~/teacher/Teach.master" %>
<%@ Import Namespace="System.Data" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="https://code.jquery.com/ui/1.12.1/themes/base/jquery-ui.css">
    <script src="https://code.jquery.com/jquery-1.12.4.min.js"></script>
    <script src="https://code.jquery.com/ui/1.12.1/jquery-ui.min.js"></script>
    <style>
        .pc-page, .pc-page * { box-sizing: border-box; }
        .pc-page { font-family: Microsoft YaHei, Arial, sans-serif; color: #0f172a; }
        
        .hero {
            position: relative; overflow: hidden; border-radius: 24px;
            padding: 28px 32px;
            background: linear-gradient(135deg, #0f172a 0%, #7c3aed 52%, #ec4899 100%);
            color: #fdf2f8; box-shadow: 0 20px 46px rgba(15,23,42,0.16);
            margin-bottom: 24px;
        }
        .hero-inner { position: relative; z-index: 1; display: flex; justify-content: space-between; gap: 20px; flex-wrap: wrap; align-items: flex-start; }
        .hero-title strong { font-size: 32px; font-weight: 800; letter-spacing: 0.04em; }
        .hero-title span { margin-top: 6px; max-width: 760px; color: rgba(253,242,248,0.9); font-size: 15px; line-height: 1.75; }
        .hero-actions { display: flex; align-items: center; gap: 10px; flex-wrap: wrap; padding: 10px 14px; border-radius: 14px; background: rgba(15,23,42,0.22); border: 1px solid rgba(255,255,255,0.16); }
        .hero-link {
            display: inline-flex; align-items: center; justify-content: center;
            min-height: 40px; padding: 0 14px; border-radius: 12px;
            background: rgba(255,255,255,0.12); border: 1px solid rgba(255,255,255,0.16);
            color: #fff; text-decoration: none; font-size: 14px; font-weight: 700;
            transition: all 0.18s ease;
        }
        .hero-link:hover { background: rgba(255,255,255,0.2); }
        
        .container { max-width: 1440px; margin: 0 auto; padding: 24px; }
        
        .check-panel {
            background: white; padding: 24px; border-radius: 22px;
            border: 1px solid #e2e8f0; box-shadow: 0 14px 34px rgba(15,23,42,0.06);
            margin-bottom: 24px;
        }
        .panel-title { font-size: 20px; font-weight: 800; color: #0f172a; margin-bottom: 20px; padding-bottom: 15px; border-bottom: 1px solid #e2e8f0; }
        
        .input-group { margin-bottom: 20px; }
        .input-group label { display: block; margin-bottom: 8px; color: #555; font-weight: 500; }
        .input-group select, .input-group input, .input-group textarea {
            width: 100%; padding: 12px 15px; border: 2px solid #e0e0e0;
            border-radius: 8px; font-size: 16px; transition: all 0.3s;
        }
        .input-group textarea { height: 80px; resize: vertical; }
        .input-group select:focus, .input-group input:focus, .input-group textarea:focus { border-color: #667eea; outline: none; box-shadow: 0 0 0 3px rgba(102, 126, 234, 0.1); }
        
        .message { padding: 15px 20px; border-radius: 8px; margin-bottom: 20px; display: none; }
        .message.show { display: flex; align-items: center; gap: 10px; }
        .message.success { background: #d4edda; color: #155724; border: 1px solid #c3e6cb; }
        .message.error { background: #f8d7da; color: #721c24; border: 1px solid #f5c6cb; }
        
        .classroom-panel {
            background: white; padding: 24px; border-radius: 22px;
            border: 1px solid #e2e8f0; box-shadow: 0 14px 34px rgba(15,23,42,0.06);
            margin-bottom: 24px;
        }
        .classroom-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 20px; }
        .class-info { font-size: 24px; font-weight: bold; color: #1e3a8a; }
        
        .classroom-grid {
            display: grid; grid-template-columns: repeat(8, 1fr);
            gap: 10px; margin-top: 20px;
        }
        .seat {
            background: #f8fafc; border: 2px solid #e2e8f0;
            border-radius: 14px; padding: 15px; text-align: center;
            cursor: pointer; transition: all 0.3s; position: relative;
        }
        .seat:hover { border-color: #667eea; background: #f8f9ff; transform: translateY(-2px); }
        .seat.selected { background: #667eea; border-color: #667eea; color: white; }
        .seat.has-student { background: #e8f5e8; border-color: #4caf50; }
        .seat.has-student:hover { background: #c8e6c9; }
        .seat-number { font-size: 18px; font-weight: bold; margin-bottom: 5px; }
        .seat-student { font-size: 14px; color: #666; }
        .seat.has-student .seat-student { color: #2e7d32; }
        .seat.selected .seat-student { color: white; }
        .seat-attitude { font-size: 12px; margin-top: 5px; opacity: 0.7; }
        .seat.selected .seat-attitude { color: #fff; }
        
        .batch-actions {
            margin-top: 20px; padding: 20px;
            background: linear-gradient(180deg, #fff7ed 0%, #ffedd5 100%);
            border: 1px solid #fdba74; border-radius: 18px;
            display: none;
        }
        .batch-actions.show { display: block; }
        
        .score-section { display: grid; grid-template-columns: repeat(3, 1fr); gap: 15px; margin-top: 20px; }
        .score-card {
            background: white; border: 2px solid #e2e8f0;
            border-radius: 16px; padding: 20px; cursor: pointer;
            transition: all 0.3s; text-align: center;
        }
        .score-card:hover { border-color: #667eea; transform: translateY(-3px); }
        .score-card.selected {
            background: linear-gradient(135deg, #2563eb 0%, #1d4ed8 100%);
            border-color: #2563eb; color: white;
        }
        .score-icon { font-size: 32px; margin-bottom: 10px; }
        .score-name { font-size: 18px; font-weight: bold; margin-bottom: 8px; }
        .score-value { font-size: 24px; font-weight: bold; }
        .score-card.positive .score-value { color: #22c55e; }
        .score-card.negative .score-value { color: #ef4444; }
        .score-card.selected .score-value { color: #ffeb3b; }
        
        .btn-submit {
            width: 100%; padding: 18px;
            background: linear-gradient(135deg, #2563eb 0%, #1d4ed8 100%);
            color: white; border: none; border-radius: 14px;
            font-size: 18px; font-weight: bold; cursor: pointer;
            transition: all 0.3s; margin-top: 20px;
        }
        .btn-submit:hover { transform: translateY(-2px); box-shadow: 0 5px 15px rgba(37, 99, 235, 0.4); }
        .btn-submit:disabled { background: #ccc; cursor: not-allowed; transform: none; box-shadow: none; }
        
        .no-class {
            text-align: center; padding: 60px 20px;
            background: linear-gradient(135deg, #f8fafc 0%, #e2e8f0 100%);
            border-radius: 22px;
        }
        .no-class-icon { font-size: 64px; margin-bottom: 20px; color: #94a3b8; }
        .no-class-title { font-size: 24px; font-weight: bold; color: #64748b; margin-bottom: 10px; }
        .no-class-desc { color: #94a3b8; margin-bottom: 20px; }
        .no-class-btn {
            display: inline-block; padding: 12px 30px;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white; border-radius: 12px; text-decoration: none;
            font-weight: bold; transition: all 0.3s;
        }
        .no-class-btn:hover { transform: translateY(-2px); box-shadow: 0 5px 15px rgba(152, 118, 170, 0.4); }
        
        .selected-count {
            display: inline-block; padding: 8px 16px;
            background: #667eea; color: white;
            border-radius: 999px; font-size: 14px; font-weight: bold;
        }
        
        .select-all-btn {
            padding: 8px 16px;
            background: #f1f5f9; border: 1px solid #cbd5e1;
            border-radius: 8px; cursor: pointer;
            font-size: 14px; color: #475569;
            transition: all 0.3s;
        }
        .select-all-btn:hover { background: #e2e8f0; }
        
        .score-type-tabs {
            display: flex; gap: 10px; margin-bottom: 20px;
        }
        .score-tab {
            padding: 12px 24px;
            border-radius: 12px; cursor: pointer;
            font-weight: bold;
            transition: all 0.3s;
        }
        .score-tab.active {
            background: linear-gradient(135deg, #22c55e 0%, #16a34a 100%);
            color: white;
        }
        .score-tab.inactive {
            background: #f1f5f9; color: #64748b;
        }
        .score-tab.inactive:hover { background: #e2e8f0; }
        
        .custom-score-row {
            display: flex; gap: 15px; align-items: flex-end;
        }
        .custom-score-row .input-group { flex: 1; }
        .custom-score-row .input-group:last-child { flex: 2; }
        
        @media (max-width: 900px) {
            .container { padding: 16px; }
            .classroom-grid { grid-template-columns: repeat(4, 1fr); }
            .score-section { grid-template-columns: repeat(2, 1fr); }
            .custom-score-row { flex-direction: column; }
        }
        @media (max-width: 640px) {
            .classroom-grid { grid-template-columns: repeat(2, 1fr); }
            .score-section { grid-template-columns: 1fr; }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="Content" runat="server">
    <div class="pc-page">
        <div class="container">
            <div class="hero">
                <div class="hero-inner">
                    <div class="hero-title">
                        <strong>课后检查中心</strong>
                        <span>座位巡检、加减分登记与当日记录</span>
                    </div>
                    <div class="hero-actions">
                        <a href="teachermanage.aspx" class="hero-link">返回管理页</a>
                        <a href="start.aspx" class="hero-link">返回课堂启动</a>
                    </div>
                </div>
            </div>

            <% if (!HasCurrentClass) { %>
                <div class="no-class">
                    <div class="no-class-icon">🏫</div>
                    <div class="no-class-title">暂无当前上课班级</div>
                    <div class="no-class-desc">请先在课堂启动页面选择班级并开始上课</div>
                    <a href="start.aspx" class="no-class-btn">去上课</a>
                </div>
            <% } else { %>
                <div class="check-panel">
                    <h2 class="panel-title">🏫 当前上课班级</h2>
                    <div class="classroom-header">
                        <div class="class-info">
                            <%= CurrentGrade %>年级<%= CurrentClass %>班
                        </div>
                        <div style="display: flex; gap: 10px; align-items: center;">
                            <button class="select-all-btn" onclick="selectAllSeats()">全选已签到学生</button>
                            <button class="select-all-btn" onclick="clearAllSeats()">取消选择</button>
                            <div id="selectedCountDiv" style="display: none;">
                                <span class="selected-count" id="selectedCount">已选择 0 人</span>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="classroom-panel">
                    <h2 class="panel-title">🪑 机房座位排列</h2>
                    <div class="classroom-grid" id="classroomGrid">
                        <% if (SeatTable != null) { %>
                            <% foreach (DataRow row in SeatTable.Rows) { %>
                                <% string pmachine = row["Pmachine"].ToString(); %>
                                <% string snum = row["Snum"].ToString(); %>
                                <% string sname = row["Sname"].ToString(); %>
                                <% int qid = Convert.ToInt32(row["Qid"]); %>
                                <% int qattitude = Convert.ToInt32(row["Qattitude"]); %>
                                <% bool hasStudent = !string.IsNullOrEmpty(snum); %>
                                <div class="seat <%= hasStudent ? "has-student" : "" %>" 
                                     data-machine="<%= pmachine %>" 
                                     data-student-num="<%= snum %>" 
                                     data-student-name="<%= sname %>"
                                     data-qid="<%= qid %>"
                                     data-qattitude="<%= qattitude %>"
                                     onclick="toggleSeat(this)">
                                    <div class="seat-number"><%= pmachine %>号</div>
                                    <div class="seat-student"><%= sname %></div>
                                    <% if (hasStudent) { %>
                                        <div class="seat-attitude">表现分: <%= qattitude %></div>
                                    <% } %>
                                </div>
                            <% } %>
                        <% } %>
                    </div>
                </div>

                <div class="check-panel" id="scorePanel">
                    <h2 class="panel-title">📊 加减分操作</h2>
                    
                    <form id="scoreForm" method="post">
                        <input type="hidden" name="action" value="updateScore" />
                        <input type="hidden" name="selectedSeats" id="selectedSeats" />
                        <input type="hidden" name="reason" id="selectedReason" />
                        <input type="hidden" name="score" id="selectedScore" />
                        
                        <div class="score-type-tabs">
                            <div class="score-tab active" id="addTab" onclick="switchScoreType('add')">📈 加分</div>
                            <div class="score-tab inactive" id="subTab" onclick="switchScoreType('sub')">📉 扣分</div>
                        </div>
                        
                        <div class="input-group">
                            <label>选择评分类型</label>
                            <div class="score-section" id="scoreSection">
                                <div class="score-card positive" onclick="selectScore(this, '卫生优秀', 20)">
                                    <div class="score-icon">✨</div>
                                    <div class="score-name">卫生优秀</div>
                                    <div class="score-value">+20分</div>
                                </div>
                                <div class="score-card positive" onclick="selectScore(this, '纪律良好', 10)">
                                    <div class="score-icon">⭐</div>
                                    <div class="score-name">纪律良好</div>
                                    <div class="score-value">+10分</div>
                                </div>
                                <div class="score-card positive" onclick="selectScore(this, '积极表现', 15)">
                                    <div class="score-icon">🌟</div>
                                    <div class="score-name">积极表现</div>
                                    <div class="score-value">+15分</div>
                                </div>
                                <div class="score-card positive" onclick="selectScore(this, '主动提问', 15)">
                                    <div class="score-icon">❓</div>
                                    <div class="score-name">主动提问</div>
                                    <div class="score-value">+15分</div>
                                </div>
                                <div class="score-card positive" onclick="selectScore(this, '作业优秀', 25)">
                                    <div class="score-icon">🏆</div>
                                    <div class="score-name">作业优秀</div>
                                    <div class="score-value">+25分</div>
                                </div>
                                <div class="score-card positive" onclick="selectScore(this, '帮助同学', 10)">
                                    <div class="score-icon">🤝</div>
                                    <div class="score-name">帮助同学</div>
                                    <div class="score-value">+10分</div>
                                </div>
                                <div class="score-card positive" onclick="selectScore(this, '按时完成', 5)">
                                    <div class="score-icon">⏰</div>
                                    <div class="score-name">按时完成</div>
                                    <div class="score-value">+5分</div>
                                </div>
                                <div class="score-card positive" onclick="selectScore(this, '课堂发言', 10)">
                                    <div class="score-icon">💬</div>
                                    <div class="score-name">课堂发言</div>
                                    <div class="score-value">+10分</div>
                                </div>
                                <div class="score-card positive" onclick="selectScore(this, '创意想法', 20)">
                                    <div class="score-icon">💡</div>
                                    <div class="score-name">创意想法</div>
                                    <div class="score-value">+20分</div>
                                </div>
                                <div class="score-card negative" onclick="selectScore(this, '凳子未放', -20)">
                                    <div class="score-icon">🪑</div>
                                    <div class="score-name">凳子未放</div>
                                    <div class="score-value">-20分</div>
                                </div>
                                <div class="score-card negative" onclick="selectScore(this, '乱扔垃圾', -50)">
                                    <div class="score-icon">🗑️</div>
                                    <div class="score-name">乱扔垃圾</div>
                                    <div class="score-value">-50分</div>
                                </div>
                                <div class="score-card negative" onclick="selectScore(this, '乱动电脑', -50)">
                                    <div class="score-icon">💻</div>
                                    <div class="score-name">乱动电脑</div>
                                    <div class="score-value">-50分</div>
                                </div>
                                <div class="score-card negative" onclick="selectScore(this, '迟到早退', -30)">
                                    <div class="score-icon">⏳</div>
                                    <div class="score-name">迟到早退</div>
                                    <div class="score-value">-30分</div>
                                </div>
                                <div class="score-card negative" onclick="selectScore(this, '上课说话', -15)">
                                    <div class="score-icon">🔊</div>
                                    <div class="score-name">上课说话</div>
                                    <div class="score-value">-15分</div>
                                </div>
                                <div class="score-card negative" onclick="selectScore(this, '扰乱课堂', -40)">
                                    <div class="score-icon">😠</div>
                                    <div class="score-name">扰乱课堂</div>
                                    <div class="score-value">-40分</div>
                                </div>
                                <div class="score-card negative" onclick="selectScore(this, '不交作业', -25)">
                                    <div class="score-icon">📝</div>
                                    <div class="score-name">不交作业</div>
                                    <div class="score-value">-25分</div>
                                </div>
                                <div class="score-card negative" onclick="selectScore(this, '损坏设备', -50)">
                                    <div class="score-icon">🔧</div>
                                    <div class="score-name">损坏设备</div>
                                    <div class="score-value">-50分</div>
                                </div>
                                <div class="score-card negative" onclick="selectScore(this, '不遵守纪律', -20)">
                                    <div class="score-icon">🚫</div>
                                    <div class="score-name">不遵守纪律</div>
                                    <div class="score-value">-20分</div>
                                </div>
                            </div>
                        </div>
                        
                        <div class="custom-score-row">
                            <div class="input-group">
                                <label>自定义分值</label>
                                <input type="number" id="customScore" placeholder="输入分值" min="-100" max="100" />
                            </div>
                            <div class="input-group">
                                <label>自定义理由</label>
                                <textarea id="customReason" placeholder="输入详细理由（选填，优先使用）"></textarea>
                            </div>
                        </div>
                        
                        <button type="submit" class="btn-submit" id="submitBtn" disabled>
                            ⚠️ 请先选择学生和评分类型
                        </button>
                    </form>
                </div>
            <% } %>
        </div>
    </div>

    <script>
        var selectedSeats = [];
        var selectedReason = "";
        var selectedScore = 0;
        var currentScoreType = 'add';

        function toggleSeat(element) {
            if (!element.classList.contains('has-student')) return;

            var machine = element.dataset.machine;
            var studentNum = element.dataset.studentNum;
            var studentName = element.dataset.studentName;
            var qid = element.dataset.qid;
            var seatKey = studentNum + '|' + studentName + '|' + qid;

            element.classList.toggle('selected');

            var index = selectedSeats.indexOf(seatKey);
            if (index > -1) {
                selectedSeats.splice(index, 1);
            } else {
                selectedSeats.push(seatKey);
            }

            updateUI();
        }

        function selectAllSeats() {
            document.querySelectorAll('.seat.has-student').forEach(seat => {
                if (!seat.classList.contains('selected')) {
                    toggleSeat(seat);
                }
            });
        }

        function clearAllSeats() {
            document.querySelectorAll('.seat.selected').forEach(seat => {
                seat.classList.remove('selected');
            });
            selectedSeats = [];
            updateUI();
        }

        function switchScoreType(type) {
            currentScoreType = type;
            
            document.getElementById('addTab').classList.toggle('active', type === 'add');
            document.getElementById('addTab').classList.toggle('inactive', type !== 'add');
            document.getElementById('subTab').classList.toggle('active', type === 'sub');
            document.getElementById('subTab').classList.toggle('inactive', type !== 'sub');
            
            document.querySelectorAll('.score-card').forEach(card => {
                if (type === 'add') {
                    card.style.display = card.classList.contains('positive') ? 'block' : 'none';
                } else {
                    card.style.display = card.classList.contains('negative') ? 'block' : 'none';
                }
            });
            
            selectedReason = "";
            selectedScore = 0;
            document.querySelectorAll('.score-card').forEach(card => card.classList.remove('selected'));
            updateUI();
        }

        function selectScore(element, reason, score) {
            document.querySelectorAll('.score-card').forEach(card => {
                card.classList.remove('selected');
            });

            element.classList.add('selected');
            selectedReason = reason;
            selectedScore = currentScoreType === 'add' ? Math.abs(score) : -Math.abs(score);

            updateUI();
        }

        function updateUI() {
            var countDiv = document.getElementById('selectedCountDiv');
            var countSpan = document.getElementById('selectedCount');
            var submitBtn = document.getElementById('submitBtn');
            var selectedSeatsInput = document.getElementById('selectedSeats');
            var selectedReasonInput = document.getElementById('selectedReason');
            var selectedScoreInput = document.getElementById('selectedScore');

            if (selectedSeats.length > 0) {
                countDiv.style.display = 'block';
                countSpan.textContent = '已选择 ' + selectedSeats.length + ' 人';
            } else {
                countDiv.style.display = 'none';
            }

            var customScore = document.getElementById('customScore').value;
            var customReason = document.getElementById('customReason').value;
            var hasScore = selectedScore !== 0 || (customScore !== '' && customScore !== '0');
            var hasReason = selectedReason !== '' || customReason !== '';

            if (selectedSeats.length > 0 && hasScore && hasReason) {
                submitBtn.disabled = false;
                var finalScore = customScore !== '' ? (currentScoreType === 'add' ? '' : '-') + customScore : (selectedScore > 0 ? '+' + selectedScore : selectedScore);
                var finalReason = customReason !== '' ? customReason : selectedReason;
                submitBtn.innerHTML = '✅ 确认' + finalScore + '分：' + finalReason + '（' + selectedSeats.length + '人）';
            } else {
                submitBtn.disabled = true;
                submitBtn.innerHTML = '⚠️ 请先选择学生、评分类型/分值，并填写理由';
            }

            selectedSeatsInput.value = selectedSeats.join(',');
            selectedReasonInput.value = customReason !== '' ? customReason : selectedReason;
            
            if (customScore !== '') {
                selectedScoreInput.value = currentScoreType === 'add' ? parseInt(customScore) : -parseInt(customScore);
            } else {
                selectedScoreInput.value = selectedScore;
            }
        }

        document.getElementById('customScore')?.addEventListener('input', updateUI);
        document.getElementById('customReason')?.addEventListener('input', updateUI);

        document.getElementById('scoreForm')?.addEventListener('submit', function(e) {
            var customScore = document.getElementById('customScore').value;
            var customReason = document.getElementById('customReason').value;
            
            if (selectedSeats.length === 0) {
                e.preventDefault();
                alert('请先选择学生！');
                return;
            }
            
            if (!((customScore !== '' && customScore !== '0') || selectedScore !== 0)) {
                e.preventDefault();
                alert('请选择评分类型或输入自定义分值！');
                return;
            }
            
            if (customReason === '' && selectedReason === '') {
                e.preventDefault();
                alert('请填写理由！');
                return;
            }
        });
    </script>
</asp:Content>