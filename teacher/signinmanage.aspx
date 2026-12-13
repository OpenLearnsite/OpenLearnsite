<%@ Page Title="" Language="C#" MasterPageFile="~/teacher/Teach.master" StylesheetTheme="Teacher" AutoEventWireup="true" CodeFile="signinmanage.aspx.cs" Inherits="Teacher_signinmanage" EnableEventValidation="false" %>
<%@ Register Assembly="Anthem" Namespace="Anthem" TagPrefix="anthem" %>
<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">
    <style>
        .signin-eval-section { margin-bottom: 15px; padding: 15px; background: #f8f9fa; border-radius: 8px; }
        .signin-eval-title { font-size: 14px; font-weight: bold; color: #333; margin-bottom: 10px; }
        .signin-eval-title-inline { font-size: 14px; font-weight: bold; color: #333; margin-right: 10px; }
        .score-options-container { display: flex; flex-wrap: wrap; justify-content: center; gap: 8px; }
        .signin-eval-btn { padding: 8px 16px; border: none; border-radius: 6px; font-size: 12px; cursor: pointer; transition: all 0.3s ease; }
        .signin-eval-btn.add { background: linear-gradient(135deg, #28a745, #20c997); color: white; box-shadow: 0 2px 4px rgba(40, 167, 69, 0.3); }
        .signin-eval-btn.sub { background: linear-gradient(135deg, #dc3545, #fd7e14); color: white; box-shadow: 0 2px 4px rgba(220, 53, 69, 0.3); }
        .signin-eval-btn:hover { transform: translateY(-1px); box-shadow: 0 4px 8px rgba(0, 0, 0, 0.2); }
        .signin-eval-input { margin-right: 10px; padding: 4px 8px; font-size: 12px; }
        .signin-eval-custom { display: flex; flex-wrap: wrap; gap: 10px; align-items: center; }
        .signin-eval-msg { font-size: 12px; color: #dc3545; margin-top: 5px; }
        .signin-select-all { margin-bottom: 10px; font-size: 12px; }
        .score-option-btn { padding: 8px 14px; border: 2px solid; border-radius: 6px; font-size: 12px; cursor: pointer; transition: all 0.2s ease; background: white; font-weight: normal; }
        .score-option-btn.add { border-color: #28a745; color: #28a745; }
        .score-option-btn.sub { border-color: #dc3545; color: #dc3545; }
        .score-option-btn:hover { transform: scale(1.08); }
        .score-option-btn.selected { transform: scale(1.1); font-weight: bold; }
        .score-option-btn.add.selected { background: #28a745 !important; border-color: #28a745 !important; color: white !important; box-shadow: 0 0 15px rgba(40, 167, 69, 0.7); }
        .score-option-btn.sub.selected { background: #dc3545 !important; border-color: #dc3545 !important; color: white !important; box-shadow: 0 0 15px rgba(220, 53, 69, 0.7); }
        .divonline { cursor: pointer; padding: 2px 3px; border: 1px solid #ddd; border-radius: 3px; margin: 1px; text-align: center; min-width: 40px; transition: all 0.2s ease; }
        .divonline:hover { background-color: #f0f0f0; border-color: #ccc; }
        .select-checkbox { width: 12px; height: 12px; vertical-align: middle; margin: 0 1px; }
        /* 未签到卡片外框：与 start.aspx 保持一致（浅灰底 + 圆角边框 + 悬浮效果） */
        .divunline {
            padding: 10px 15px;
            background: #f8fafc;
            border: 1px solid #e2e8f0;
            border-radius: 8px;
            text-align: center;
            transition: transform 0.2s, box-shadow 0.2s;
        }
        .divunline:hover {
            transform: translateY(-2px);
            box-shadow: 0 4px 6px -1px rgba(0, 0, 0, 0.1), 0 2px 4px -1px rgba(0, 0, 0, 0.06);
            border-color: #cbd5e1;
        }
        .unlineflex { display: block; width: 100%; box-sizing: border-box; }
        .unlinegrid { display: grid; grid-template-columns: repeat(10, minmax(0, 1fr)); gap: 8px; width: 100%; box-sizing: border-box; }
        .unlinegrid > * { min-width: 0; }
        .unlinegrid br { display: none; }
        .unlinegrid .divunline { display: block; width: 100%; min-width: 0; max-width: 100%; max-height: none; margin: 0; box-sizing: border-box; text-align: center; }
        .unlinegrid .divunline .labelname { display: inline-block; max-width: 100%; vertical-align: bottom; overflow-wrap: break-word; word-wrap: break-word; }
        /* 未签到卡片学号：10 位学号在窄卡片里会溢出，缩小字号并保持单行、水平居中 */
        .unlinenum {
            display: block;
            width: 100%;
            max-width: 100%;
            text-align: center;
            font-size: 13px;
            line-height: 1.2;
            letter-spacing: -0.2px;
            white-space: nowrap;
        }
        /* 未签到卡片姓名：类名直接命中元素并加 !important，
           不依赖 .unlinegrid/.divunline 祖先链，避免被主题 .divunline .labelname(9px) 覆盖 */
        .unlinename { font-size: 16px !important; color: #000 !important; }
        .labelname { font-size: 16px; font-weight: 600; color: #0f172a; }
    </style>

    <div class="placehold">
        <div class="startdiv">
            <div style="margin-bottom: 10px;">
                <asp:Label ID="lblScheduleInfo" runat="server" Font-Size="10pt" ForeColor="Blue"></asp:Label>
            </div>
            上课选择
            <asp:DropDownList ID="DDLgrade" runat="server" Font-Size="9pt" Width="120px" EnableTheming="True" AutoPostBack="True"
                onselectedindexchanged="DDLgrade_SelectedIndexChanged">
            </asp:DropDownList>
            年级
            <asp:DropDownList ID="DDLclass" runat="server" Font-Size="9pt" Width="120px" AutoPostBack="True"
                onselectedindexchanged="DDLclass_SelectedIndexChanged">
            </asp:DropDownList>
            班
            <asp:DropDownList ID="DDLhouse" runat="server" Font-Size="9pt" Width="100px" AutoPostBack="True"
                onselectedindexchanged="DDLhouse_SelectedIndexChanged">
            </asp:DropDownList>
            机房
            <asp:Button ID="BtnReturn" runat="server" Text="返回" SkinID="BtnNormal" onclick="BtnReturn_Click" BackColor="#9BCBFF" />
        </div>

        <div class="signin-eval-section">
            <div class="signin-eval-title">批量评价操作</div>
            <div class="signin-select-all">
                <asp:CheckBox ID="CBSelectAll" runat="server" AutoPostBack="True" OnCheckedChanged="CBSelectAll_CheckedChanged" />
                全选已签到学生
            </div>
            <div style="text-align: center; margin-bottom: 15px;">
            <div style="display: inline-flex; flex-wrap: nowrap; align-items: flex-start; gap: 20px; padding: 15px; background: linear-gradient(135deg, #f8f9fa 0%, #e9ecef 100%); border-radius: 12px; box-shadow: 0 4px 12px rgba(0,0,0,0.1);">
                <div style="background: white; border: 2px solid #28a745; border-radius: 10px; padding: 10px; box-shadow: 0 2px 8px rgba(40, 167, 69, 0.15); text-align: center;">
                    <div style="background: #f0fff4; border-radius: 8px; padding: 8px 20px; margin-bottom: 8px;">
                        <span style="color: #28a745; font-weight: bold; font-size: 28px;"><span id="totalAddScore">+0</span></span>
                    </div>
                    <div class="score-options-container">
                        <asp:Repeater ID="rptAddOptions" runat="server">
                            <ItemTemplate>
                                <button type="button" class="score-option-btn add" data-score="<%# Convert.ToInt32(Eval("score")) %>" data-reason="<%# Eval("name") %>" onclick="toggleScoreOption(this)" autocomplete="off">
                                <%# Eval("name") %> <%# Convert.ToInt32(Eval("score")) >= 0 ? "+" + Eval("score") : Eval("score").ToString() %>
                                </button>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </div>
                <div style="background: white; border: 2px solid #dc3545; border-radius: 10px; padding: 10px; box-shadow: 0 2px 8px rgba(220, 53, 69, 0.15); text-align: center;">
                    <div style="background: #fff5f5; border-radius: 8px; padding: 8px 20px; margin-bottom: 8px;">
                        <span style="color: #dc3545; font-weight: bold; font-size: 28px;"><span id="totalSubScore">-0</span></span>
                    </div>
                    <div class="score-options-container">
                        <asp:Repeater ID="rptSubOptions" runat="server">
                            <ItemTemplate>
                                <button type="button" class="score-option-btn sub" data-score="<%# Math.Abs(Convert.ToInt32(Eval("score"))) %>" data-reason="<%# Eval("name") %>" onclick="toggleScoreOption(this)" autocomplete="off">
                                <%# Eval("name") %> -<%# Math.Abs(Convert.ToInt32(Eval("score"))) %>
                            </button>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </div>
            </div>
            </div>
            <div style="text-align: center; margin-top: 15px;">
                <asp:Button ID="BtnApplyScore" runat="server" Text="确定应用" OnClick="BtnApplyScore_Click" OnClientClick="return prepareScoreData()"
                    Style="background: #007bff; color: black; padding: 8px 24px; border: none; border-radius: 4px; cursor: pointer; font-size: 14px; font-weight: bold;" />
            </div>
            <div class="signin-eval-custom">
                <input type="text" id="txtCustomReason" class="signin-eval-input" placeholder="自定义理由" />
                <input type="number" id="txtCustomScore" class="signin-eval-input" placeholder="自定义分值" min="-100" max="100" />
                <asp:Button ID="BtnCustomScore" runat="server" Text="应用自定义评分" OnClick="BtnCustomScore_Click" OnClientClick="return prepareCustomScore()"
                    CssClass="signin-eval-btn add" />
            </div>
            <asp:Label ID="lblEvalMsg" runat="server" CssClass="signin-eval-msg"></asp:Label>
            <asp:HiddenField ID="hidScoreReason" runat="server" />
            <asp:HiddenField ID="hidScoreValue" runat="server" />
            <asp:HiddenField ID="hidSelectedIds" runat="server" />
        </div>

        <div class="signin-eval-section">
            <div class="signin-eval-custom">
                <span class="signin-eval-title-inline">未签到统一扣分</span>
                <input type="number" id="txtUnSignScore" class="signin-eval-input" placeholder="输入扣分数" min="1" max="100" />
                <asp:Button ID="BtnUnSignSub" runat="server" Text="执行扣分" OnClick="BtnUnSignSub_Click" OnClientClick="return prepareUnSignScore()"
                    Style="background-color: #dc3545; color: black; padding: 6px 16px; border: 1px solid #c82333; border-radius: 4px; cursor: pointer; font-size: 12px; font-weight: bold;" />
                <span style="font-size:12px;color:#666;">上次设置: <asp:Label ID="lblLastScore" runat="server" Text="30"></asp:Label> 分</span>
            </div>
            <asp:Label ID="lblUnSignMsg" runat="server" CssClass="signin-eval-msg"></asp:Label>
            <asp:HiddenField ID="hidUnSignScore" runat="server" />
        </div>

        <div class="signin-eval-section">
            <div class="signin-eval-title">名单导入本课表现分</div>
            <div style="display:flex; align-items:center; gap:10px; flex-wrap:wrap; margin:8px 0;">
                <span style="font-size:12px; color:#334155;">导入日期</span>
                <asp:TextBox ID="txtAttitudeDate" runat="server" TextMode="Date" Width="140px"></asp:TextBox>
                <asp:Button ID="BtnExportAttitudeTpl" runat="server" Text="导出xls模板" OnClick="BtnExportAttitudeTpl_Click"
                    CssClass="signin-eval-btn add" />
                <asp:FileUpload ID="FUAttitude" runat="server" />
                <asp:Button ID="BtnImportAttitude" runat="server" Text="导入表现分" OnClick="BtnImportAttitude_Click"
                    CssClass="signin-eval-btn add" />
            </div>
            <div style="font-size:12px; color:#666;">
                模板字段：学号、姓名、表现分（可正可负，0 或留空表示不改）、自定义评语（可空）。
                模板含本班全部学生，姓名加粗表示该日期未签到；导入只对已签到的学生生效，未签到的自动跳过。
                日期默认为今天，隔天补录时请选择实际上课日期，表现分会记到当天的签到记录（及其学案）上。
            </div>
            <asp:Label ID="lblImportMsg" runat="server" CssClass="signin-eval-msg"></asp:Label>
        </div>

        <div class="startdiv" style="border:1px solid #fde68a; background:#fffbeb;">
            <div class="signin-eval-title">学生表现申请 <asp:Label ID="lblApplyCount" runat="server" ForeColor="#b45309"></asp:Label></div>
            <asp:Repeater ID="rptAttitudeApply" runat="server" OnItemCommand="rptAttitudeApply_ItemCommand">
                <ItemTemplate>
                    <div style="display:flex; align-items:center; gap:10px; padding:6px 4px; border-bottom:1px dashed #fde68a; font-size:12px;">
                        <span style="font-weight:700; color:#92400e;"><%# Server.HtmlEncode(Server.UrlDecode(Convert.ToString(Eval("Aasname")))) %></span>
                        <span style="color:#64748b;"><%# Server.HtmlEncode(Server.UrlDecode(Convert.ToString(Eval("Aasnum")))) %></span>
                        <span style="color:#334155;"><%# Server.HtmlEncode(Convert.ToString(Eval("Aatitle"))) %> <b style="color:#d97706;">+<%# Eval("Aascore") %></b></span>
                        <span style="color:#94a3b8;"><%# Eval("Aatime", "{0:HH:mm}") %></span>
                        <span style="margin-left:auto; display:flex; gap:8px;">
                            <asp:LinkButton ID="LnkApprove" runat="server" CommandName="approve" CommandArgument='<%# Eval("Aaid") %>' Text="同意加分" ForeColor="#16a34a" Font-Bold="true" />
                            <asp:LinkButton ID="LnkIgnore" runat="server" CommandName="ignore" CommandArgument='<%# Eval("Aaid") %>' Text="忽略" ForeColor="#94a3b8" OnClientClick="return confirm('确定忽略这条申请吗？');" />
                        </span>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
            <asp:Label ID="lblApplyEmpty" runat="server" Text="暂无待确认的申请。" ForeColor="#94a3b8" Font-Size="12px"></asp:Label>
            <asp:Label ID="lblApplyMsg" runat="server" CssClass="signin-eval-msg"></asp:Label>
        </div>

        <div class="startdiv" style="padding: 5px 8px;">
            <div style="margin-bottom: 3px; font-size: 9pt;">
                <asp:Label ID="Labelcount" runat="server" Font-Names="Arial" Font-Size="9pt" EnableViewState="False"></asp:Label>
                今天已签到情况：<asp:Label ID="Labelsigin" runat="server"></asp:Label>位
            </div>
            <asp:DataList ID="DLonline" runat="server" RepeatColumns="20" onitemdatabound="DLonline_ItemDataBound"
                DataKeyField="Qid" HorizontalAlign="Center" CellSpacing="1" CellPadding="0">
                <ItemTemplate>
                    <div class="divonline" data-qid='<%# Eval("Qid") %>' onclick="toggleSelect(this)" style="padding: 2px 3px; margin: 1px; min-width: 40px;">
                        <asp:CheckBox ID="CBSelect" runat="server" CssClass="select-checkbox" style="width:12px;height:12px;" />
                        <div style="line-height:1.1;"><asp:Label ID="Labelqnum" runat="server" Text='<%# Eval("Qnum") %>' Font-Size="16px"></asp:Label></div>
                        <div style="line-height:1.1;"><asp:Label ID="HyperSname" runat="server" Text='<%# Eval("Qname") %>' CssClass="labelname" Font-Size="16px"></asp:Label></div>
                        <div style="line-height:1.1;"><asp:Label ID="LabelQmachine" runat="server" Text='<%# Eval("QmachineShort") %>' Font-Size="9pt"
                            ToolTip="座位号" ForeColor='<%# string.IsNullOrEmpty(Eval("Qname").ToString()) ? System.Drawing.Color.Black : System.Drawing.Color.Red %>'></asp:Label></div>
                        <div style="line-height:1.1;">
                            <asp:Label ID="Labelattitude" runat="server" Text='<%# Eval("Qattitude") %>' Font-Size="7pt" ToolTip="表现分" CssClass="groupscore"></asp:Label>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:DataList>
            <asp:Label ID="lblNoData" runat="server" Text="暂无学生签到" Visible="false" style="color:Red"></asp:Label>
            <div style="margin-top: 3px; font-size: 9pt;">
            <anthem:RadioButtonList ID="RBsort" runat="server" AutoPostBack="True" Font-Size="9pt"
                onselectedindexchanged="RBsort_SelectedIndexChanged" RepeatDirection="Horizontal" RepeatLayout="Flow">
                <Items>
                    <asp:ListItem Value="3" Selected="True">机房视图</asp:ListItem>
                    <asp:ListItem Value="0">主机排序</asp:ListItem>
                    <asp:ListItem Value="1">学号排序</asp:ListItem>
                    <asp:ListItem Value="2">小组排序</asp:ListItem>
                </Items>
            </anthem:RadioButtonList>&nbsp;
            &nbsp;&nbsp; <asp:ImageButton ID="Btnrefresh" runat="server" onclick="Btnrefresh_Click" Enabled="True" ImageUrl="~/images/refresh.gif" />
            </div>
        </div>

        <div class="startdiv">
            <br />
            今天未签到情况：<asp:Label ID="Labelsigno" runat="server" Width="60px"></asp:Label>位
            <br />
            <br />
            <div class="unlineflex">
            <asp:DataList ID="DLnotline" runat="server" RepeatColumns="10" RepeatDirection="Horizontal" RepeatLayout="Flow" CssClass="unlinegrid"
                onitemdatabound="DLnotline_ItemDataBound" HorizontalAlign="Center" CellSpacing="1">
                <ItemTemplate>
                    <div class="divunline">
                        <div><asp:Label ID="LabelNnum" runat="server" Text='<%# Eval("Snum") %>' CssClass="unlinenum"></asp:Label></div>
                        <div><asp:Label ID="lbQname" runat="server" Text='<%# Eval("Sname") %>' CssClass="labelname unlinename"></asp:Label></div>
                        <div>
                            <asp:Label ID="LabelSscore" runat="server" Text='<%# Eval("Sscore") %>' Width="30px" ToolTip="总学分"></asp:Label>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:DataList>
            </div>
        </div>

        <asp:Label ID="LabelToday" runat="server" Font-Size="9pt" ToolTip="*服务器日期校准*"></asp:Label>
    </div>

    <script type="text/javascript">
        function toggleScoreOption(btn) {
            btn.classList.toggle('selected');
            updateScoreSummary();
        }

        function updateScoreSummary() {
            var addButtons = document.querySelectorAll('.score-option-btn.add');
            var subButtons = document.querySelectorAll('.score-option-btn.sub');
            
            var totalAdd = 0;
            addButtons.forEach(function(btn) {
                if (btn.classList.contains('selected')) {
                    totalAdd += parseInt(btn.getAttribute('data-score'));
                }
            });
            
            var totalSub = 0;
            subButtons.forEach(function(btn) {
                if (btn.classList.contains('selected')) {
                    totalSub += parseInt(btn.getAttribute('data-score'));
                }
            });
            
            document.getElementById('totalAddScore').textContent = (totalAdd >= 0 ? '+' : '') + totalAdd;
            document.getElementById('totalSubScore').textContent = '-' + totalSub;
        }

        function prepareScoreData() {
            var addButtons = document.querySelectorAll('button.score-option-btn.add');
            var subButtons = document.querySelectorAll('button.score-option-btn.sub');
            
            var reasons = [];
            var totalScore = 0;
            var hasSelection = false;
            
            addButtons.forEach(function(btn) {
                if (btn.classList.contains('selected')) {
                    hasSelection = true;
                    reasons.push(btn.getAttribute('data-reason'));
                    totalScore += parseInt(btn.getAttribute('data-score'));
                }
            });
            
            subButtons.forEach(function(btn) {
                if (btn.classList.contains('selected')) {
                    hasSelection = true;
                    reasons.push(btn.getAttribute('data-reason'));
                    totalScore -= parseInt(btn.getAttribute('data-score'));
                }
            });
            
            if (!hasSelection) {
                alert('请至少选择一个评分项');
                return false;
            }
            
            var selectedIds = [];
            var divs = document.querySelectorAll('.divonline');
            divs.forEach(function(div) {
                var cb = div.querySelector('input[type="checkbox"]');
                if (cb && cb.checked) {
                    var qid = div.getAttribute('data-qid');
                    if (qid) {
                        selectedIds.push(qid);
                    }
                }
            });
            
            if (selectedIds.length === 0) {
                alert('请先选择学生！');
                return false;
            }
            
            document.getElementById('<%= hidScoreReason.ClientID %>').value = reasons.join('; ');
            document.getElementById('<%= hidScoreValue.ClientID %>').value = totalScore;
            document.getElementById('<%= hidSelectedIds.ClientID %>').value = selectedIds.join(',');
            return true;
        }

        function prepareCustomScore() {
            var reason = document.getElementById('txtCustomReason').value;
            var score = document.getElementById('txtCustomScore').value;
            if (!reason || !score) {
                alert('请填写理由和分值');
                return false;
            }
            
            var selectedIds = [];
            var divs = document.querySelectorAll('.divonline');
            divs.forEach(function(div) {
                var cb = div.querySelector('input[type="checkbox"]');
                if (cb && cb.checked) {
                    var qid = div.getAttribute('data-qid');
                    if (qid) {
                        selectedIds.push(qid);
                    }
                }
            });
            
            if (selectedIds.length === 0) {
                alert('请先选择学生！');
                return false;
            }
            
            document.getElementById('<%= hidScoreReason.ClientID %>').value = reason;
            document.getElementById('<%= hidScoreValue.ClientID %>').value = score;
            document.getElementById('<%= hidSelectedIds.ClientID %>').value = selectedIds.join(',');
            return true;
        }

        function prepareUnSignScore() {
            var score = document.getElementById('txtUnSignScore').value;
            if (!score || parseInt(score) <= 0) {
                alert('请输入有效的扣分数值');
                return false;
            }
            document.getElementById('<%= hidUnSignScore.ClientID %>').value = score;
            return true;
        }

        function toggleSelect(div) {
            var checkbox = div.querySelector('input[type="checkbox"]');
            if (checkbox) {
                checkbox.checked = !checkbox.checked;
                if (checkbox.checked) {
                    div.style.backgroundColor = '#FFFF99';
                    div.style.border = '2px solid #FFD700';
                } else {
                    div.style.backgroundColor = '';
                    div.style.border = '';
                }
            }
        }
    </script>
</asp:Content>
