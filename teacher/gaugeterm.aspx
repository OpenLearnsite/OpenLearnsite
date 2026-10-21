<%@ Page Title="课堂评价学期汇总" Language="C#" MasterPageFile="~/teacher/Teach.master" StylesheetTheme="Teacher" AutoEventWireup="true" CodeFile="gaugeterm.aspx.cs" Inherits="Teacher_gaugeterm" %>
<asp:Content ID="ContentHead" ContentPlaceHolderID="head" Runat="Server">
    <%-- 学期汇总中心的样式（gt- 前缀）；本页不再留内联 <style> --%>
    <link href="../css/theme/teacher/gauge-term.css" rel="stylesheet" type="text/css" />
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">
    <div class="gt-wrap">
        <div class="gt-hero">
            <div class="gt-hero-eye">Gauge Term Report</div>
            <div class="gt-hero-title">课堂评价 · 学期汇总中心</div>
            <div class="gt-hero-sub">
                看<b>一个学期</b>的总账：<b>① 学案汇总</b>（本学期每个学案上得怎么样，一行一个学案）｜
                <b>② 学生明细</b>（每个学生一行，逐个学案列出合计分）。<br />
                学期合计 = <b>有评价数据的学案</b>取平均，<b>再加一次</b>学期附加分（表单 / 讨论 / 行为习惯）。
                「学期成绩折算」（打字 / 签到 / 测验那一套）在 <code>termscores.aspx</code>，<b>本页不碰</b>。
            </div>
        </div>

        <div class="gt-card">
            <div class="gt-row">
                <span class="gt-lbl">年级</span>
                <asp:DropDownList ID="DDLgrade" runat="server" CssClass="gt-sel" AutoPostBack="true"
                    OnSelectedIndexChanged="DDLgrade_SelectedIndexChanged" />
                <span class="gt-lbl">班级</span>
                <asp:DropDownList ID="DDLclass" runat="server" CssClass="gt-sel" AutoPostBack="true"
                    OnSelectedIndexChanged="DDLclass_SelectedIndexChanged" />
                <span class="gt-lbl">学期</span>
                <asp:DropDownList ID="DDLterm" runat="server" CssClass="gt-sel" AutoPostBack="true"
                    OnSelectedIndexChanged="DDLterm_SelectedIndexChanged">
                    <asp:ListItem Value="1">第一学期</asp:ListItem>
                    <asp:ListItem Value="2">第二学期</asp:ListItem>
                </asp:DropDownList>
                <asp:Button ID="BtnRefresh" runat="server" Text="刷新" CssClass="gt-btn" OnClick="BtnRefresh_Click" />
                <asp:Button ID="BtnExport" runat="server" Text="导出学生明细" CssClass="gt-btn ghost" OnClick="BtnExport_Click" />
                <asp:Button ID="BtnExportCourse" runat="server" Text="导出学案汇总" CssClass="gt-btn ghost" OnClick="BtnExportCourse_Click" />
                <asp:Button ID="BtnCfg" runat="server" Text="计分设置" CssClass="gt-btn ghost" OnClick="BtnCfg_Click" />
                <asp:Label ID="LblMsg" runat="server" CssClass="gt-msg" />
            </div>
        </div>

        <asp:Panel ID="PnlCfg" runat="server" CssClass="gt-card" Visible="false">
            <div class="gt-card-title">
                计分设置
                <span class="gt-chip">全局 · 全体教师共用</span>
                <span class="gt-tip">存数据库表 <code>GaugeConfig</code>（全校统一），保存后全站即时生效；已存的历史成绩不变。</span>
            </div>

            <div class="gt-cfg-grp">
                <div class="gt-cfg-t">① 四主体权重</div>
                <div class="gt-cfg-b">
                    <label>自评</label><asp:TextBox ID="TxtSelf" runat="server" CssClass="gt-num" />
                    <label>组内互评</label><asp:TextBox ID="TxtPeer" runat="server" CssClass="gt-num" />
                    <label>作品（师评）</label><asp:TextBox ID="TxtWork" runat="server" CssClass="gt-num" />
                    <label>测评</label><asp:TextBox ID="TxtSurvey" runat="server" CssClass="gt-num" />
                    <span class="gt-tip">四项之和 = 权重分母 W（默认 3 / 1 / 3 / 3，即 30 / 10 / 30 / 30）</span>
                </div>
            </div>

            <div class="gt-cfg-grp">
                <div class="gt-cfg-t">② 环节与整课同时存在时怎么合成</div>
                <div class="gt-cfg-b">
                    <asp:DropDownList ID="DDLmode" runat="server" CssClass="gt-sel">
                        <asp:ListItem Value="A">A · 等权合并（环节与整课都是矩阵里的一行）</asp:ListItem>
                        <asp:ListItem Value="B">B · 整课算 2 个单元（整课权重是单个环节的 2 倍）</asp:ListItem>
                        <asp:ListItem Value="C" Selected="True">C · 整课优先（有整课就用整课，环节只作过程展示）</asp:ListItem>
                        <asp:ListItem Value="D">D · 自定义比例</asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>

            <div class="gt-cfg-grp">
                <div class="gt-cfg-t">③ 缺项规则</div>
                <div class="gt-cfg-b">
                    <asp:RadioButtonList ID="RBLmiss" runat="server" RepeatDirection="Horizontal">
                        <asp:ListItem Value="shift" Selected="True">份额转移（缺作品 → 作品的 3 份转给测评，测评按 6 份计；缺测验同理）</asp:ListItem>
                        <asp:ListItem Value="norm">全部归一化（缺谁就把谁的份额丢掉，分母随之缩小）</asp:ListItem>
                    </asp:RadioButtonList>
                </div>
            </div>

            <div class="gt-cfg-grp">
                <div class="gt-cfg-t">④ 折算基准（把等级分折成得分率）</div>
                <div class="gt-cfg-b">
                    <label>作品基准</label><asp:TextBox ID="TxtWorkBase" runat="server" CssClass="gt-num" /><span class="gt-tip">分 = 100%</span>
                    <label>小组基准</label><asp:TextBox ID="TxtGroupBase" runat="server" CssClass="gt-num" /><span class="gt-tip">分 = 100%</span>
                    <label>交了没批默认</label><asp:TextBox ID="TxtWorkPending" runat="server" CssClass="gt-num" /><span class="gt-tip">分（与作品基准同一把尺）</span>
                </div>
                <div class="gt-cfg-b" style="margin-top:7px;">
                    <span class="gt-tip">
                        作品 <code>Wscore</code>：G12 / A10 / B8 / C6 / D4 / E2 → 基准以上按比例，<b>超出部分进附加分</b>；
                        小组 <code>Gscore</code>：以小组基准为满分。
                    </span>
                </div>
            </div>

            <div class="gt-cfg-grp">
                <div class="gt-cfg-t">⑤ 附加分（不折算，直接加）</div>
                <div class="gt-cfg-b">
                    <asp:CheckBox ID="CbForm" runat="server" Text="表单分" />
                    <asp:CheckBox ID="CbDiscuss" runat="server" Text="讨论分" />
                    <asp:CheckBox ID="CbAttitude" runat="server" Text="行为习惯分（与签到同源）" />
                    <span class="gt-tip">作品 G 溢出与教师手填加分恒定计入，不受此处开关影响</span>
                </div>
                <div class="gt-cfg-b" style="margin-top:7px;">
                    <label>合计上限</label><asp:TextBox ID="TxtCap" runat="server" CssClass="gt-num" /><span class="gt-tip">分</span>
                    <asp:CheckBox ID="CbTruncate" runat="server" Text="超过上限时截断（不勾选则允许 &gt; 上限）" />
                    <span class="gt-tip">表单 / 讨论 / 行为习惯在 <code>Students</code> 里是学期累计，只在学期合计里加一次</span>
                </div>
            </div>

            <div class="gt-cfg-grp">
                <div class="gt-cfg-t">⑥ 等第阈值（作用在折算后的百分制分上）</div>
                <div class="gt-cfg-b">
                    <label>优秀 ≥</label><asp:TextBox ID="TxtGrade1" runat="server" CssClass="gt-num" />
                    <label>良好 ≥</label><asp:TextBox ID="TxtGrade2" runat="server" CssClass="gt-num" />
                    <label>合格 ≥</label><asp:TextBox ID="TxtGrade3" runat="server" CssClass="gt-num" />
                    <span class="gt-tip">默认 90 / 75 / 60；低于合格 = 待努力，完全无评价数据 = 未参与</span>
                </div>
            </div>

            <div class="gt-cfg-foot">
                <asp:Button ID="BtnSaveCfg" runat="server" Text="保存设置" CssClass="gt-btn" OnClick="BtnSaveCfg_Click" />
                <asp:Button ID="BtnResetCfg" runat="server" Text="恢复默认" CssClass="gt-btn ghost" OnClick="BtnResetCfg_Click" />
                <asp:Label ID="LblCfgMsg" runat="server" CssClass="gt-msg" />
            </div>
        </asp:Panel>

        <div class="gt-card">
            <div class="gt-card-title">
                ① 学案汇总
                <span class="gt-chip">本学期逐学案 · 按课次升序</span>
                <span class="gt-tip"><b>环节参与</b> = 自评 ∪ 组内互评 ∪ 交过作品（去重）；<b>折算合计</b> = 该班「学案合计」的平均；学案列按<b>课次升序</b>排（第 1 课在最左）。</span>
            </div>
            <asp:Literal ID="LitCourse" runat="server" />
        </div>

        <div class="gt-card">
            <div class="gt-card-title">
                ② 学生明细
                <span class="gt-chip">本学期每生一行 · 学案按课次升序</span>
                <span class="gt-tip">格子 = 该生该学案的「学案合计」（评价分 + 学案附加分）；点 <b>+</b> 展开逐个学案的明细。列顺序 = <b>课次升序</b>。</span>
            </div>
            <asp:Literal ID="LitTable" runat="server" />
            </div>

            <div class="gt-card">
                <div class="gt-card-title">③ 素养与成长（本学期累计）
                    <span class="gt-chip">曲线按课次升序 · 带数值</span>
                    <span class="gt-tip">第一条线 = <b>本课总评（含附加分，班级平均）</b>，与 <code>gaugesum</code> 的「本课总评」同口径；第二条线 = 师评率（作品折算）。</span>
                </div>
                <asp:Literal ID="LitDims" runat="server" />
            </div>

        <div class="gt-card">
            <div class="gt-card-title">口径说明</div>
            <div class="gt-note">
                <b>1. 四主体加权</b>：总评分 = 自评×(3/W) + 组评×(1/W) + 作品师评×(3/W) + 测评×(3/W)，W = 有数据主体的权重之和。<br />
                <b>2. 作品折算</b>：以「A = 作品基准分 = 100%」为基准（G 溢出的分进附加分）。学案一旦有作业，
                作品主体的份额<b>对全班每人一致</b>：已评按等级折算、<b>交了没批给默认分</b>、<b>没交记 0</b>；学案完全没作业时作品不参与计分。<br />
                <b>3. 缺项</b>：缺作品时作品的份额转给测评（测评按 6 份计）；缺测验时转给作品；缺组评与缺自评按剩余主体归一化。<br />
                <b>4. 附加分</b>：作品 G 溢出 + 教师手填加分（<b>随学案</b>计入） + 表单 + 讨论 + 行为习惯（学期累计，<b>只在学期合计里加一次</b>，不摊到每个学案）。<br />
                <b>5. 学期合计</b>：只对<b>有评价数据</b>的学案取平均，缺数据的学案不参与分母、也不当 0 分。<br />
                <b>6. 按班收口</b>：本页所有统计只算<b>当前选中的年级班级</b>。学案可能同时挂在多个班上，
                不按班收口就会出现「应交 46 人 / 作品 276 件」这种跨班串味的数。<br />
                <b>7. 作品互评（同学投票）不进本汇总</b>，它只作为作品广场的热度（票数）。<br />
                <b>8. 「已评 0 分」≠「未批」</b>：作品等级分布里 <b>0</b> 那一格是老师<b>明确评过 0 分</b>的件数（有效成绩，按 0% 进「作品」主体）；
                灰标签<b>「未批」</b>是<b>交了但老师还没看</b>的（计分时按默认分，默认 70%）。两者判据只有一个：<code>Works.Wcheck</code>。<br />
                <b>9. 学案列按课次升序</b>（第 1 课在最左）：成长曲线的横轴必须是时间正序，所以 ① ② 两张表也跟着一起排，
                三处顺序一致。<br />
                <b>10. 成长曲线第一条线 = 本课总评（含附加分，班级平均）</b>：口径与 <code>gaugesum</code> 学生明细的「本课总评」列一致
                （评价分 + 学案级附加分 + 学期级附加分，按合计上限截断）。<b>第二条线</b>是师评率（作品折算的班级平均）。
                两条线都标数值，标签一上一下错开。<br />
                <b>11. 与「学期成绩折算」的分工</b>：<code>termscores.aspx</code> 算的是打字 / 签到 / 测验 / 表现那套学期成绩，
                <b>本页不写、也不改它</b>；本页是课堂评价（量规）的学期汇总，两者数据血统不同，不合并进同一个桶。
            </div>
        </div>
    </div>

    <%-- 展开 / 收起明细行；抽成独立文件，页面里不再留行内脚本 --%>
    <script type="text/javascript" src="../js/gaugeterm.js"></script>
</asp:Content>
