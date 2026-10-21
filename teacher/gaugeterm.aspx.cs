using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using LearnSite.BLL;
using LearnSite.Common;
using LearnSite.DBUtility;

/// <summary>
/// 教师端 · 课堂评价「学期汇总中心」。
///
/// 与另外两页的分工（别混）：
///   gaugesum     —— 学案级：一个学案里每个环节、每个学生怎么样（看一节课）
///   gaugeterm    —— 学期级：一个学期里每个学案、每个学生累计多少（看总账）   ← 本页
///   termscores   —— 学期**成绩**折算中心（打字 / 签到 / 测验 / 表现那一套）  ← 本页不碰
///
/// 计分口径全部走 App_Code/Common/GaugeScore.cs + GaugeConfig.cs（全局设置），
/// 取数走 App_Code/Bll/GaugeReport.cs（与 gaugesum / mycoursegauge 共用同一份，
/// 避免三个页面各写一套折算）。
///
/// 附加分的两层结构（重要，别弄混）：
///   学案级：作品 G 溢出 + 教师手填加分 Wdscore  → 随学案进「学案合计」
///   学期级：表单 Stxtform + 讨论 Spscore + 行为习惯 Sattitude
///          这三个字段在 Students 表里是**学期累计**，所以只在学期合计里加一次，
///          否则学案越多、同一份分被重复加的次数越多。
///
/// ⚠️ v18 修的两处：
///   1) 取数按班收口 —— 原先把 GaugeCidReport.Load(cid) 用「整学案口径」，
///      同一个学案挂在多个班时会串味（实测会出现「应交 46 人 / 作品 276 件」）。
///      现在传 (cid, grade, klass)。
///   2) 界面按「学期评价汇总与权重设置-页面预览图.html」重做：
///      加了 ① 学案汇总表、② 明细展开行，计分设置面板把折算基准 / 等第阈值 / 超限截断也暴露出来。
/// </summary>
public partial class Teacher_gaugeterm : System.Web.UI.Page
{
    /// <summary>一个学案列</summary>
    private class ColInfo
    {
        public int Cid;
        public string Title = "";
    }

    /// <summary>① 里的一个「评价单元」（环节或整课）的参与情况</summary>
    private class UnitStat
    {
        public string Name = "";
        public int SelfN;
        public int PeerN;
        /// <summary>v50：在该单元交过作品的人数（含 0 分与未批的提交）。纯作品环节靠它才有非零参与数。</summary>
        public int WorkN;
        public bool IsWhole;
    }

    /// <summary>① 学案汇总：一个学案的班级级统计</summary>
    private class CourseStat
    {
        public int Cid;
        public string Title = "";
        /// <summary>v50：「环节参与」= 自评 ∪ 组评 ∪ 交过作品（去重）。纯作品环节不再恒 0。</summary>
        public int UnitSelfN;        // 「环节参与」人数（口径见 BuildCourseStats）
        public int WholeSelfN;       // 有「整课自评」的人数
        public int WholePeerN;       // 有「整课组评」的人数
        public int[] Wk = new int[6];  // G/A/B/C/D/E 各多少件（已评）
        public int WkZero;             // v50：**已评 0 分**（Wscore=0 且 Wcheck=1）—— 与「未批」是两回事
        public int WkUnscored;         // 交了但还没批（Wcheck=0）
        public int Submitters;         // 交过作品的人数
        public double BonusSum;        // 学案附加分合计
        public double Avg;             // 该班「学案合计」的平均
        public bool HasAvg;
        public string Grade = "";
        public bool HasWork;
        public int RosterN;
        public List<UnitStat> Units = new List<UnitStat>();
    }

    /// <summary>一个学生在整学期上的结果</summary>
    private class StuRow
    {
        public string Snum = "";
        public string Sname = "";
        public List<double?> Cells = new List<double?>();   // 每个学案的合计分，null = 该生该学案无评价数据
        public List<double> WkBonus = new List<double>();   // 每个学案的附加分
        public List<string> Tips = new List<string>();      // 鼠标悬停看的逐步算式
        public bool HasTerm;
        public double TermScore;                            // 有数据学案的平均（不含学期附加）
        public double TermBonus;                            // 学期附加分（只加一次）
        /// <summary>
        /// v50：学期附加分的**明细现算**版本（与 gaugesum「本课总评」同口径）。
        /// 与 <see cref="TermBonus"/> 的区别只在「明细有记录时以明细为准」——见
        /// <see cref="GaugeReport.TermBonusLiveMap"/>。**成长曲线的第一条线用它**。
        /// </summary>
        public double TermExtra;
        public double TermTotal;                            // + 学期附加分，按上限处理后的最终值
        public string Grade = "";
    }

    /// <summary>学期级附加分明细（学号 → 六元组），一次取数全班复用</summary>
    private Dictionary<string, double[]> _termLive = new Dictionary<string, double[]>();

    private readonly List<ColInfo> _cols = new List<ColInfo>();
    private readonly List<StuRow> _rows = new List<StuRow>();
    private readonly List<CourseStat> _stats = new List<CourseStat>();
    private readonly List<GaugeCidReport> _reports = new List<GaugeCidReport>();

    /// <summary>当前筛选（学案名链接要带上它们，这样从 gaugesum 点回来看的还是同一个班）</summary>
    private int _grade, _klass, _term;

    // ══════════════ 生命周期 ══════════════

    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        GaugeConfig.EnsureKeys();   // 首次访问补齐 website.xml 缺失的计分 key（幂等）

        if (!IsPostBack)
        {
            Master.Page.Title = LearnSite.Common.CookieHelp.SetMainPageTitle() + "课堂评价学期汇总";
            BindGrade();
            ApplyInitialSelection();
            BindConfig();
            ShowData();
        }
    }

    /// <summary>
    /// 首屏的年级 / 班级 / 学期落点，优先级：
    ///   ① URL 参数 <c>?grade=&amp;class=&amp;term=</c> —— 「学案汇总」页上的「学期汇总」入口会把当前班级带过来，
    ///      从那边切过来不用再点一次班级
    ///   ② 本班正在上课（<c>Room.Rset=1</c>）—— 与 gaugesum / start.aspx 同一套判据
    ///   ③ 下拉的第一项（原行为）
    /// 只在 !IsPostBack 时做一次：PostBack 之后下拉才是本页的选择，不能被覆盖回去。
    /// </summary>
    private void ApplyInitialSelection()
    {
        int qg = ToInt(Request.QueryString["grade"]);
        int qc = ToInt(Request.QueryString["class"]);
        int qt = ToInt(Request.QueryString["term"]);

        if (qt == 1 || qt == 2) { DDLterm.SelectedValue = qt.ToString(); }
        else { DDLterm.SelectedValue = XmlHelp.GetIntTerm() == 2 ? "2" : "1"; }

        if (qg > 0 && DDLgrade.Items.FindByValue(qg.ToString()) != null)
        {
            DDLgrade.SelectedValue = qg.ToString();
            BindClass();
            if (qc > 0 && DDLclass.Items.FindByValue(qc.ToString()) != null)
            {
                DDLclass.SelectedValue = qc.ToString();
                return;   // URL 指定优先，不再看「正在上课」
            }
        }

        int tg, tc;
        if (TryTeachingClass(out tg, out tc) && DDLgrade.Items.FindByValue(tg.ToString()) != null)
        {
            DDLgrade.SelectedValue = tg.ToString();
            BindClass();
            if (DDLclass.Items.FindByValue(tc.ToString()) != null)
            {
                DDLclass.SelectedValue = tc.ToString();
            }
        }
    }

    /// <summary>
    /// 该教师当前是否有班级正在上课（Room.Rset=1）。
    /// 一位老师同一时刻只会有一个班处于上课状态 —— Dal.Room.SetClass 会先
    /// <c>UPDATE Room SET Rset=0 WHERE Rhid=@Rhid</c> 再置新的那个。
    /// </summary>
    private bool TryTeachingClass(out int grade, out int klass)
    {
        grade = 0;
        klass = 0;
        try
        {
            DataTable dt = new LearnSite.BLL.Room().GetCurrentTeachingClass(TeacherHid());
            if (dt == null || dt.Rows.Count == 0) { return false; }
            grade = GaugeCidReport.ToInt(dt.Rows[0]["Rgrade"]);
            klass = GaugeCidReport.ToInt(dt.Rows[0]["Rclass"]);
            return grade > 0 && klass > 0;
        }
        catch
        {
            return false;   // 查不到（老库缺 Rset 等）就当没在上课
        }
    }

    private static int TeacherHid()
    {
        try { return new LearnSite.Model.TeaCook().Hid; }
        catch { return 0; }
    }

    // ══════════════ 下拉框 ══════════════

    private void BindGrade()
    {
        DDLgrade.Items.Clear();
        try
        {
            // GetGrade 内部已按「我教的班级」过滤
            DDLgrade.DataSource = new LearnSite.BLL.Room().GetGrade(TeacherHid());
            DDLgrade.DataTextField = "Rgrade";
            DDLgrade.DataValueField = "Rgrade";
            DDLgrade.DataBind();
        }
        catch
        {
        }
        BindClass();
    }

    private void BindClass()
    {
        DDLclass.Items.Clear();
        int grade = ToInt(DDLgrade.SelectedValue);
        if (grade <= 0) return;
        try
        {
            DDLclass.DataSource = new LearnSite.BLL.Room().GetLimitClass(grade);
            DDLclass.DataTextField = "Rclass";
            DDLclass.DataValueField = "Rclass";
            DDLclass.DataBind();
        }
        catch
        {
        }
    }

    protected void DDLgrade_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindClass();
        ShowData();
    }

    protected void DDLclass_SelectedIndexChanged(object sender, EventArgs e)
    {
        ShowData();
    }

    protected void DDLterm_SelectedIndexChanged(object sender, EventArgs e)
    {
        ShowData();
    }

    protected void BtnRefresh_Click(object sender, EventArgs e)
    {
        ShowData();
        LblMsg.Text = "已刷新。";
    }

    // ══════════════ 主流程 ══════════════

    private void ShowData()
    {
        LitTable.Text = "";
        LitCourse.Text = "";
        LitDims.Text = "";
        _cols.Clear();
        _rows.Clear();
        _stats.Clear();
        _reports.Clear();

        int grade = ToInt(DDLgrade.SelectedValue);
        int klass = ToInt(DDLclass.SelectedValue);
        int term = ToInt(DDLterm.SelectedValue);
        _grade = grade; _klass = klass; _term = term;
        if (grade <= 0 || klass <= 0)
        {
            LitTable.Text = "<div class='gt-empty'>请先选择年级与班级。</div>";
            return;
        }

        DataTable courses = LoadCourses(grade, term, klass);
        if (courses.Rows.Count == 0)
        {
            LitTable.Text = "<div class='gt-empty'>" + grade + " 年级 " + klass + " 班在第 " + term
                + " 学期没有可汇总的学案。<br/>"
                + "本页只列<b>本班已产生学习或评价数据</b>的学案，还没开始上的不占列。</div>";
            return;
        }

        DataTable roster = GaugeReport.GetRoster(grade, klass);
        if (roster.Rows.Count == 0)
        {
            LitTable.Text = "<div class='gt-empty'>该班级没有学生名单。</div>";
            return;
        }

        // 每个学案取一次数（快照），N 个学生复用，避免 N×M 次查询。
        // ⚠️ 必须传 (grade, klass) —— 按班收口，否则同学案挂多班时数据会串味。
        foreach (DataRow row in courses.Rows)
        {
            ColInfo c = new ColInfo();
            c.Cid = GaugeCidReport.ToInt(row["Cid"]);   // row[...] 是 object，本地 ToInt 只收 string，须走 BLL 的 object 重载
            c.Title = row["Ctitle"] == DBNull.Value ? "" : row["Ctitle"].ToString().Trim();
            _cols.Add(c);
            try { _reports.Add(GaugeCidReport.Load(c.Cid, grade, klass)); }
            catch { _reports.Add(null); }
        }

        // v50：学期级附加分的「明细现算」表（表单 / 讨论 / 行为习惯），一次取数全班复用 ——
        //   成长曲线第一条线要跟 gaugesum「本课总评」完全同口径，而 gaugesum 是**从明细表现算**的。
        try { _termLive = GaugeReport.TermBonusLiveMap(grade, klass, term); }
        catch { _termLive = new Dictionary<string, double[]>(); }

        foreach (DataRow stu in roster.Rows)
        {
            StuRow r = new StuRow();
            r.Snum = stu["Snum"] == DBNull.Value ? "" : stu["Snum"].ToString().Trim();
            r.Sname = stu["Sname"] == DBNull.Value ? "" : stu["Sname"].ToString().Trim();

            double sum = 0;
            int cnt = 0;
            for (int i = 0; i < _cols.Count; i++)
            {
                GaugeCidReport rep = _reports[i];
                double? cell = null;
                double wkb = 0;
                string tip = "";
                if (rep != null)
                {
                    GaugeResult res = rep.Calc(r.Snum);
                    if (res.HasData)
                    {
                        wkb = rep.WorkBonus(r.Snum);
                        double v = Cap(res.Score.Value + wkb);
                        cell = v;
                        tip = string.Join("\n", res.Steps.ToArray());
                    }
                    else
                    {
                        tip = "该学案没有可参与计分的评价数据。";
                    }
                }
                r.Cells.Add(cell);
                r.WkBonus.Add(wkb);
                r.Tips.Add(tip);
                if (cell.HasValue) { sum += cell.Value; cnt++; }
            }

            // 学期合计 = 有数据学案的平均 + 学期附加分（只加一次）
            r.TermBonus = GaugeReport.TermBonus(stu);
            r.TermExtra = TermExtraOf(r.Snum, stu);   // v50：明细现算版，只给成长曲线第一条线用
            r.HasTerm = cnt > 0;
            r.TermScore = cnt > 0 ? sum / cnt : 0;
            r.TermTotal = Cap(r.TermScore + r.TermBonus);
            r.Grade = cnt > 0 ? GaugeConfig.GradeOf(r.TermTotal) : "";
            _rows.Add(r);
        }

        BuildCourseStats(roster.Rows.Count);

        LitCourse.Text = BuildCourseTable();
        LitTable.Text = BuildStudentTable();
        LitDims.Text = BuildDims();
    }

    /// <summary>
    /// ③ 素养与成长（v22）：学期累计雷达 + 本学期成长折线。
    /// 折线两条线**分开画**、不相加不加权：素养综合率来自自评 + 组内互评，师评率来自作品折算 ——
    /// 两者不是同一把尺子（师评是整件作品的总分，没有逐条目），合成一条会误导。
    /// 某个学案没数据就断开，**不插值、不画 0**。
    /// </summary>
    private string BuildDims()
    {
        List<string> axes = LearnSite.Common.GaugeDim.Axes();
        if (axes.Count < 3)
        {
            return "<div class=\"gt-empty\">当前只启用了 " + axes.Count
                + " 个素养维度，画不出雷达图。<br/>到「课堂评价设置」里再勾几个（至少 3 个）。</div>";
        }

        // ── 学期累计各维度：各学案该维度达成率（有值的）再取平均 ──
        System.Text.StringBuilder rows = new System.Text.StringBuilder();
        List<double?> termAxis = new List<double?>();
        int hasAxis = 0;
        for (int k = 0; k < axes.Count; k++)
        {
            double sum = 0;
            int n = 0;
            for (int j = 0; j < _reports.Count; j++)
            {
                if (_reports[j] == null) { continue; }
                double? v = _reports[j].ClassAxis(axes[k]);
                if (v.HasValue) { sum += v.Value; n++; }
            }
            double? avg = n > 0 ? (double?)(sum / n) : null;
            termAxis.Add(avg);
            if (avg.HasValue) { hasAxis++; }

            string rate = avg.HasValue
                ? avg.Value.ToString("0.0") + "%"
                : "<span class=\"gt-none\">数据不足</span>";
            string lv = avg.HasValue
                ? (avg.Value * 3.0 / 100.0).ToString("0.0")
                : "<span class=\"gt-none\">—</span>";
            string cover = n > 0 ? n.ToString() + " / " + _cols.Count.ToString()
                : "<span class=\"gt-none\">—</span>";

            rows.Append("<tr><td>").Append(H(axes[k])).Append("</td>");
            rows.Append("<td class=\"n\">").Append(rate).Append("</td>");
            rows.Append("<td class=\"n\">").Append(cover).Append("</td>");
            rows.Append("<td class=\"n\">").Append(lv).Append("</td></tr>");
        }

        // ── 折线：一个学案一个点 ──
        List<string> labels = new List<string>();
        List<double?> sen = new List<double?>();
        List<double?> tea = new List<double?>();
        for (int j = 0; j < _cols.Count; j++)
        {
            labels.Add(TermCut(_cols[j].Title, 8));
            GaugeCidReport r = j < _reports.Count ? _reports[j] : null;
            if (r == null) { sen.Add(null); tea.Add(null); continue; }

            // 第一条线 = **班级平均「本课总评」**（v50）。
            //
            // 改之前画的是「素养综合率」（各素养维度自评/组评的平均）—— 与 v42 学生端
            // 成长曲线踩的是同一个坑：自评条目**没写【维度】前缀**的学案算不出任何轴，
            // 那条线整条画不出来。六6班实测整条线只剩 1 个孤点、连不成线。
            //
            // 现在的口径 = **gaugesum 学生明细「本课总评」列**（用户指定「完全按 gaugesum」）：
            //     评价分 <c>Calc().Score</c> + 学案级附加分 + 学期级附加分（表单/讨论/行为习惯），
            //     再按「合计上限」截断。
            //   ⚠️ 注意它 **≠** 上面「① 学案汇总」的「折算合计」：
            //      折算合计 = 评价分 + **只有学案级**附加分（本页设计：学期附加分是学期累计，
            //      只在学期合计里加一次，不摊到每个学案）。曲线摊了学期附加分 ⇒
            //      它相对折算合计是**整体上移一个常数**，趋势形状不变。
            double cSum = 0;
            int cN = 0;
            for (int i = 0; i < _rows.Count; i++)
            {
                GaugeResult cr = r.Calc(_rows[i].Snum);
                if (!cr.HasData || !cr.Score.HasValue) { continue; }
                cSum += Cap(cr.Score.Value + r.WorkBonus(_rows[i].Snum) + _rows[i].TermExtra);
                cN++;
            }
            sen.Add(cN > 0 ? (double?)(cSum / cN) : null);

            double wSum = 0;
            int wN = 0;
            for (int i = 0; i < _rows.Count; i++)
            {
                double? w = r.WorkRateEff(_rows[i].Snum);
                if (w.HasValue) { wSum += w.Value; wN++; }
            }
            tea.Add(wN > 0 ? (double?)(wSum / wN) : null);
        }

        string radar = LearnSite.Common.GaugeRadar.Radar(axes, termAxis,
            LearnSite.Common.GaugeRadar.Pri, LearnSite.Common.GaugeRadar.PriFill);

        List<string> colors = new List<string>();
        colors.Add(LearnSite.Common.GaugeRadar.Pri);
        colors.Add(LearnSite.Common.GaugeRadar.Orange);
        List<List<double?>> series = new List<List<double?>>();
        series.Add(sen);
        series.Add(tea);
        List<bool> dashed = new List<bool>();
        dashed.Add(false);
        dashed.Add(true);
        // v50：最后一个参数 true = 每个点标出数值；两条线的标签**一上一下**分开摆
        //（第 1 条标点上方、第 2 条标点下方），与学生端成长曲线同一处实现。
        string line = LearnSite.Common.GaugeRadar.Line(700, 240, labels, colors, series, dashed, true);

        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        sb.Append("<div class=\"gt-dim\"><div>");
        sb.Append("<div class=\"gt-dimh\">学期累计各维度</div>");
        sb.Append("<table class=\"gt-dimt\"><thead><tr><th>维度</th>")
          .Append("<th style=\"width:86px\">学期累计</th><th style=\"width:92px\">覆盖学案</th>")
          .Append("<th style=\"width:76px\">约合档位</th></tr></thead><tbody>");
        sb.Append(rows);
        sb.Append("</tbody></table>");
        sb.Append("<div class=\"gt-note\">");
        if (hasAxis == 0)
        {
            sb.Append("<b>还没有条目带上素养维度</b>，所以雷达是空的 —— 不是坏了，是数据还没攒起来。")
              .Append("到「整课评价配置」给每条选一个维度、保存后即可生效。");
        }
        else
        {
            sb.Append("「学期累计」= 本学期各个学案在该维度上的达成率（只算有数据的学案）再取平均；")
              .Append("「覆盖学案」= 有该维度数据的学案数 / 本学期学案总数。")
              .Append("<b>样本少的时候不建议横向比学生。</b>");
        }
        sb.Append("</div>");
        sb.Append("</div><div class=\"gt-rbox\"><div class=\"gt-dimh\">学期累计素养雷达（")
          .Append(axes.Count.ToString()).Append(" 维度）</div>").Append(radar).Append("</div></div>");

        sb.Append("<div class=\"gt-dimh\" style=\"margin-top:16px\">本学期成长曲线</div>");
        sb.Append("<div class=\"gt-lg\">")
          .Append("<span class=\"gt-lgi\"><i style=\"background:").Append(LearnSite.Common.GaugeRadar.Pri)
          .Append("\"></i>本课总评 · 含附加分（班级平均）</span>")
          .Append("<span class=\"gt-lgi\"><i style=\"background:").Append(LearnSite.Common.GaugeRadar.Orange)
          .Append(";opacity:.45\"></i>师评率（作品折算，班级平均）</span>")
          .Append("</div>");
        sb.Append("<div class=\"gt-chart\">").Append(line).Append("</div>");
        sb.Append("<div class=\"gt-note\">横轴 = 本学期上过的学案，<b>按课次升序</b>（第 1 课 → 最后一课）；纵轴 = 百分制。")
          .Append("两条线<b>各有各的来源，不相加、不加权</b>，就是并排看趋势；某个学案没数据就在那里断开（不插值、不画 0）。")
          .Append("<b>本课总评</b> = 评价分（自评 / 组内互评 / 作品师评加权）+ <b>附加分</b>，按「合计上限」截断，")
          .Append("口径与 <code>gaugesum</code> 学生明细的「本课总评」列<b>完全一致</b>。")
          .Append("⚠️ 它比上面「① 学案汇总」的「折算合计」多一份<b>学期级附加分</b>（表单 / 讨论 / 行为习惯）——")
          .Append("后者按本页设计只进学期合计、不摊到每个学案，所以曲线会整体略高于折算合计，趋势形状一致。")
          .Append("师评率单独画是因为它是整件作品的总分、没有逐条目，硬摊到各维会把雷达拉成正多边形，")
          .Append("而且它在四主体加权里已经占 3 份，再折进雷达等于同一个分计两次权。</div>");

        return sb.ToString();
    }

    /// <summary>学案名截断（折线图横轴标签用）</summary>
    private static string TermCut(string s, int n)
    {
        if (string.IsNullOrEmpty(s)) { return string.Empty; }
        string v = s.Trim();
        return v.Length <= n ? v : v.Substring(0, n) + "…";
    }

    /// <summary>把「合计上限」应用到分值上（下限 0）。关闭截断时 BonusCap 是哨兵值，等于不封顶。</summary>
    private static double Cap(double v)
    {
        if (v < 0) { return 0; }
        int cap = GaugeConfig.BonusCap;
        if (cap > 0 && v > cap) { return cap; }
        return v;
    }

    /// <summary>
    /// v50：一名学生的**学期级附加分（明细现算版）**。
    /// 口径与 `gaugesum.BonusParts` 的第 3~5 项一字不差：明细表里**有过记录**（条数 &gt; 0）
    /// 就用明细合计，否则退回 `Students` 上的汇总字段 —— 判据是「条数 &gt; 0」而不是「合计 ≠ 0」
    /// （合计正好为 0 时也该按明细算，不能因为等于 0 就退回可能有偏差的旧字段）。
    /// 成长曲线的第一条线用它，所以它和 gaugesum 的「本课总评」是同一把尺。
    /// </summary>
    private double TermExtraOf(string num, DataRow stu)
    {
        double[] arr;
        if (!_termLive.TryGetValue(num == null ? "" : num.Trim(), out arr)) { arr = null; }
        double v = 0;
        if (GaugeConfig.BonusForm) { v += LiveOrField(arr, 0, stu, "Stxtform"); }
        if (GaugeConfig.BonusDiscuss) { v += LiveOrField(arr, 2, stu, "Spscore"); }
        if (GaugeConfig.BonusAttitude) { v += LiveOrField(arr, 4, stu, "Sattitude"); }
        return v;
    }

    /// <summary>明细有记录（条数 &gt; 0）用明细合计，否则退回 Students 汇总字段</summary>
    private static double LiveOrField(double[] arr, int idx, DataRow stu, string col)
    {
        if (arr != null && idx + 1 < arr.Length && arr[idx + 1] > 0) { return arr[idx]; }
        return stu == null ? 0 : GaugeCidReport.ToDouble(stu[col]);
    }

    /// <summary>
    /// 本页的学案「列」= 该学期该年级、且**本班已经学过**的学案。
    /// 候选走 <see cref="CoursePick"/> 统一口径（= course.aspx「我的学案」：
    /// 本教师 / 本年级 / 本学期 / 未删除 / 未归档）；
    /// 未学的学案不占一列 —— 整列都是空的，纯噪音。
    ///
    /// ⚠️ v50 补排序：`CoursePick.List` 内部是 <c>order by Cks desc, Cid desc</c>
    ///    （学案列表页要"最新的在最上面"），直接拿来当**列**就成了
    ///    `10 → 4 → 1` 的倒序 —— 成长曲线的横轴反着走，完全不成立时序。
    ///    本页只在这一处**按课次升序重排**（<c>Cks asc, Cid asc</c>），
    ///    **不动 CoursePick 的统一口径**（那是别的页面在用的基准）。
    /// </summary>
    private DataTable LoadCourses(int grade, int term, int klass)
    {
        DataTable all = CoursePick.List(TeacherHid(), grade, term, klass);

        DataTable dt = new DataTable("CourseCols");
        dt.Columns.Add("Cid", typeof(int));
        dt.Columns.Add("Ctitle", typeof(string));
        dt.Columns.Add("Cks", typeof(int));
        foreach (DataRow r in all.Rows)
        {
            if (!CoursePick.ToBool(r["Learned"])) { continue; }
            DataRow n = dt.NewRow();
            n["Cid"] = CoursePick.ToInt(r["Cid"]);
            n["Ctitle"] = r["Ctitle"] == DBNull.Value ? "" : r["Ctitle"].ToString();
            n["Cks"] = CoursePick.ToInt(r["Cks"]);
            dt.Rows.Add(n);
        }

        // 课次升序（Cks 相同的按 Cid 兜底，保证顺序稳定）。DataTable.Select 的排序字符串里
        // Cks 可能为 0（老学案没填课次），0 会排在最前 —— 这是可接受的：它本来就"没有课次"。
        DataTable sorted = dt.Clone();
        DataRow[] ordered = dt.Select("1=1", "Cks asc, Cid asc");
        for (int i = 0; i < ordered.Length; i++) { sorted.ImportRow(ordered[i]); }
        return sorted;
    }

    // ══════════════ ① 学案汇总的班级级统计 ══════════════

    /// <summary>
    /// 逐学案算班级口径的统计。放在学生循环之后调用 ——
    /// 「折算合计」直接复用学生明细里已经算好的格子，不再把 N 个学生重算一遍。
    /// </summary>
    private void BuildCourseStats(int rosterN)
    {
        for (int i = 0; i < _cols.Count; i++)
        {
            CourseStat cs = new CourseStat();
            cs.Cid = _cols[i].Cid;
            cs.Title = _cols[i].Title;
            cs.RosterN = rosterN;

            GaugeCidReport rep = _reports[i];
            if (rep != null)
            {
                cs.HasWork = rep.HasWork;

                // ── 参与人数：v50 起「环节参与」= 自评 ∪ 组评 ∪ 交过作品（去重）──
                //
                // 改造前只数「环节自评」，于是**纯作品环节**（没配自评/互评、只有师评等级）
                // 恒显示 0 / N —— 六6班「4.算法程序体验」实际交了 23 人，那一列却是 0/47。
                // 与 v50 给 gaugesum「参与」列算上作品是同一个口径。
                //
                // ⚠️ 用**并集**而不是「取最大值」：三种行为的人不重合。
                // ⚠️ 0 分作品也算「交过」（见下面的作品循环）。
                HashSet<string> unitWho = new HashSet<string>();
                foreach (string num in rep.Self.Keys)
                {
                    Dictionary<int, double[]> d;
                    if (!rep.Self.TryGetValue(num, out d) || d == null) { continue; }
                    bool whole = false, unit = false;
                    foreach (int lid in d.Keys)
                    {
                        if (rep.WholeLid > 0 && lid == rep.WholeLid) { whole = true; }
                        else { unit = true; }
                    }
                    if (whole) { cs.WholeSelfN++; }
                    if (unit) { unitWho.Add(num); }
                }
                foreach (string num in rep.Peer.Keys)
                {
                    Dictionary<int, double[]> d;
                    if (!rep.Peer.TryGetValue(num, out d) || d == null) { continue; }
                    foreach (int lid in d.Keys)
                    {
                        if (rep.WholeLid > 0 && lid == rep.WholeLid) { cs.WholePeerN++; }
                        else { unitWho.Add(num); }
                    }
                }

                // 作品：按等级归档
                //
                // ⚠️ 只算 <b>看得见的环节</b>（UnitList 已按 Lshow=1 过滤过）。
                //    该学案的「测试活动」是 Lshow=0 的隐藏栏目，上面还挂着 2 件历史作品；
                //    不排除的话「未批」会显示 31 而真实是 29（老师一眼就看出来了）。
                HashSet<int> unitLids = new HashSet<int>();
                foreach (GaugeUnitInfo u in rep.UnitList) { unitLids.Add(u.Lid); }

                // 逐单元的「交过作品人数」（展开行用）
                Dictionary<int, HashSet<string>> workByUnit = new Dictionary<int, HashSet<string>>();
                foreach (GaugeUnitInfo u in rep.UnitList)
                {
                    workByUnit[u.Lid] = new HashSet<string>();
                }

                HashSet<string> subs = new HashSet<string>();
                foreach (DataRow w in rep.WorksRaw.Rows)
                {
                    int wlid = GaugeCidReport.ToInt(w["Wlid"]);
                    if (!unitLids.Contains(wlid)) { continue; }
                    string num = w["Wnum"] == DBNull.Value ? "" : w["Wnum"].ToString().Trim();
                    if (num.Length > 0)
                    {
                        subs.Add(num);
                        HashSet<string> per;
                        if (workByUnit.TryGetValue(wlid, out per)) { per.Add(num); }
                        // 走到这里说明该作品挂的环节在 UnitList（可见）里 —— 直接进「环节参与」并集
                        unitWho.Add(num);
                    }
                    int ws = GaugeCidReport.ToInt(w["Wscore"]);
                    // v50：0 分有两态，判据只有一个 —— Works.Wcheck
                    //   Wcheck=1 且 0 分 → **已评 0 分**，是有效成绩，单独归档
                    //   Wcheck=0 且 0 分 → 真未评，才进「未批」
                    // ⚠️ Wcheck 是 bit 列，读它必须走 GaugeCidReport.ToBool：
                    //    老写法 ToInt(row["Wcheck"]) 对 bit 会**静默返回 0**，
                    //    效果 = 老师明确给 0 分的那批被当成"还没批"（六6班实测 10 件）。
                    if (ws <= 0)
                    {
                        if (GaugeCidReport.ToBool(w["Wcheck"])) { cs.WkZero++; }
                        else { cs.WkUnscored++; }
                        continue;
                    }
                    cs.Wk[LevelIndex(ws)]++;
                }
                cs.Submitters = subs.Count;
                cs.UnitSelfN = unitWho.Count;

                // 评价单元（环节 + 整课）的参与情况，用于展开行
                foreach (GaugeUnitInfo u in rep.UnitList)
                {
                    UnitStat us = new UnitStat();
                    us.Name = u.DisplayName;
                    us.IsWhole = u.IsWhole;
                    us.SelfN = rep.FilledCount(rep.Self, u.Lid);
                    us.PeerN = rep.FilledCount(rep.Peer, u.Lid);
                    HashSet<string> per;
                    us.WorkN = workByUnit.TryGetValue(u.Lid, out per) ? per.Count : 0;
                    cs.Units.Add(us);
                }
            }

            // 班均 + 附加分合计（复用学生明细的格子）
            double cellSum = 0;
            int cellCnt = 0;
            for (int k = 0; k < _rows.Count; k++)
            {
                cs.BonusSum += _rows[k].WkBonus[i];
                double? cell = _rows[k].Cells[i];
                if (cell.HasValue) { cellSum += cell.Value; cellCnt++; }
            }
            cs.HasAvg = cellCnt > 0;
            cs.Avg = cellCnt > 0 ? cellSum / cellCnt : 0;
            cs.Grade = cs.HasAvg ? GaugeConfig.GradeOf(cs.Avg) : "";
            _stats.Add(cs);
        }
    }

    /// <summary>作品 Wscore（12/10/8/6/4/2）→ G/A/B/C/D/E 的下标</summary>
    private static int LevelIndex(int wscore)
    {
        if (wscore >= 12) { return 0; }   // G
        if (wscore >= 10) { return 1; }   // A
        if (wscore >= 8) { return 2; }    // B
        if (wscore >= 6) { return 3; }    // C
        if (wscore >= 4) { return 4; }    // D
        return 5;                          // E
    }

    // ══════════════ 渲染：① 学案汇总 ══════════════

    private string BuildCourseTable()
    {
        if (_stats.Count == 0) { return "<div class='gt-empty'>没有可汇总的学案。</div>"; }

        StringBuilder sb = new StringBuilder();
        sb.Append("<table class='gt-tb'>");
        sb.Append("<thead><tr>");
        sb.Append("<th style='width:56px'>#</th>");
        sb.Append("<th style='text-align:left;min-width:132px'>学案</th>");
        sb.Append("<th style='width:96px' title='自评 ∪ 组内互评 ∪ 交过作品（去重）。v50 起算上作品提交 —— 纯作品环节原来恒显示 0。'>环节参与</th>");
        sb.Append("<th style='width:96px'>整课自评参与</th>");
        sb.Append("<th style='width:96px'>整课组评参与</th>");
        sb.Append("<th style='width:296px'>作品等级分布</th>");
        sb.Append("<th style='width:82px'>附加分</th>");
        sb.Append("<th style='width:90px'>折算合计</th>");
        sb.Append("<th style='width:80px'>等第</th>");
        sb.Append("</tr></thead><tbody>");

        for (int i = 0; i < _stats.Count; i++)
        {
            CourseStat cs = _stats[i];
            string rid = "gtc" + cs.Cid.ToString();
            int n = cs.RosterN;

            sb.Append("<tr>");
            sb.Append("<td class='gt-idx'>")
              .Append("<button type='button' class='gt-xb' title='展开评价单元' onclick=\"gtToggle(this,'")
              .Append(rid).Append("')\">+</button></td>");
            sb.Append("<td class='name'><a href='").Append(SumUrl(cs.Cid))
              .Append("' title='打开该学案的评价详情'>").Append(H(cs.Title)).Append("</a></td>");
            sb.Append(JoinCell(cs.UnitSelfN, n));
            sb.Append(JoinCell(cs.WholeSelfN, n));
            sb.Append(JoinCell(cs.WholePeerN, n));
            sb.Append("<td>").Append(DistHtml(cs)).Append("</td>");
            sb.Append("<td title='学案附加分合计 ")
              .Append(cs.BonusSum.ToString("0.0")).Append(" 分 / ").Append(n).Append(" 人'>")
              .Append(n > 0 ? (cs.BonusSum / n).ToString("0.0") : "—").Append("</td>");
            sb.Append("<td class='gt-sum'>").Append(cs.HasAvg ? cs.Avg.ToString("0.0") : "—").Append("</td>");
            sb.Append("<td>").Append(GradeBadge(cs.Grade)).Append("</td>");
            sb.Append("</tr>");

            // 展开行：逐评价单元的参与人数
            sb.Append("<tr class='gt-xd' id='").Append(rid).Append("' style='display:none'><td colspan='9'>");
            if (cs.Units.Count == 0)
            {
                sb.Append("<div class='gt-tip'>该学案没有评价单元。</div>");
            }
            else
            {
                sb.Append("<div class='gt-dh'>评价单元参与情况（有数据人数 / 本班 ").Append(n).Append(" 人）</div>");
                sb.Append("<table class='gt-dt'><thead><tr><th>评价单元</th><th>自评参与</th>")
                  .Append("<th>组内互评参与</th><th>作品提交</th></tr></thead><tbody>");
                foreach (UnitStat us in cs.Units)
                {
                    sb.Append("<tr><td class='name'>").Append(H(us.Name)).Append("</td>");
                    sb.Append("<td>").Append(us.SelfN).Append(" / ").Append(n).Append("</td>");
                    sb.Append("<td>").Append(us.PeerN > 0 ? us.PeerN + " / " + n : "—").Append("</td>");
                    sb.Append("<td>").Append(us.WorkN > 0 ? us.WorkN + " 人" : "—").Append("</td></tr>");
                }
                sb.Append("</tbody></table>");
            }
            sb.Append("</td></tr>");
        }

        sb.Append("</tbody></table>");
        return sb.ToString();
    }

    /// <summary>「x / N」的参与度单元格，满参与变绿、低于一半变琥珀</summary>
    private static string JoinCell(int got, int total)
    {
        string cls = "gt-join";
        if (total > 0 && got >= total) { cls += " full"; }
        else if (total > 0 && got * 2 < total) { cls += " low"; }
        return "<td class='" + cls + "'>" + got.ToString() + " / " + total.ToString() + "</td>";
    }

    private static readonly string[] LevelKeys = { "G", "A", "B", "C", "D", "E" };
    private static readonly string[] LevelCls = { "g", "a", "b", "c", "d", "e" };
    private static readonly int[] LevelScores = { 12, 10, 8, 6, 4, 2 };

    private static string DistHtml(CourseStat cs)
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("<span class='gt-dist'>");
        if (!cs.HasWork)
        {
            sb.Append("<span class='gt-dc'>本学案无作业</span>");
        }
        else
        {
            for (int k = 0; k < 6; k++)
            {
                sb.Append("<span class='gt-dc ").Append(LevelCls[k]);
                if (cs.Wk[k] == 0) { sb.Append(" zero"); }
                sb.Append("' title='").Append(LevelKeys[k]).Append(" = ").Append(LevelScores[k])
                  .Append(" 分'>").Append(LevelKeys[k]).Append(" ").Append(cs.Wk[k]).Append("</span>");
            }
            // v50：第 7 格 = 老师明确评过的 0 分。与下面灰「未批」是两回事：
            //   0 分是**有效成绩**（已评），未批是**还没看**（不计入分母）。
            //   六6班「10"韩信点兵"枚举法的实现」有 10 件 —— 改造前它们混进了「未批」。
            if (cs.WkZero > 0)
            {
                sb.Append("<span class='gt-dc zero0' title='老师明确评过 0 分（已评，不是未批）；0 分照样进「作品」主体，按 0% 计'>0 ")
                  .Append(cs.WkZero).Append("</span>");
            }
            if (cs.WkUnscored > 0)
            {
                sb.Append("<span class='gt-dc pend' title='已提交但老师还没批；计分时按默认分（网站设置 GaugeWorkPendingScore，默认 70%）计入作品主体'>未批 ")
                  .Append(cs.WkUnscored).Append("</span>");
            }
        }
        sb.Append("</span>");
        sb.Append("<div class='gt-tip' style='margin-top:3px;'>交 ")
          .Append(cs.Submitters).Append(" 人</div>");
        return sb.ToString();
    }

    // ══════════════ 渲染：② 学生明细 ══════════════

    private string BuildStudentTable()
    {
        if (_cols.Count == 0) { return "<div class='gt-empty'>没有可汇总的学案。</div>"; }

        // ⚠️ 列数 = # (1) + 学号 (2) + 姓名 (3) + 学案 N + 附加分 + 学期合计 + 等第 = N + 6
        //    展开行的 colspan 必须与它完全一致，否则表格错位（静态自检查不出来，只能真机数格子）。
        int fixCols = 6;
        int colspan = _cols.Count + fixCols;

        StringBuilder sb = new StringBuilder();
        sb.Append("<table class='gt-tb'>");
        sb.Append("<thead><tr>");
        sb.Append("<th style='width:52px'>#</th><th style='width:84px'>学号</th>");
        sb.Append("<th style='text-align:left;min-width:88px'>姓名</th>");
        foreach (ColInfo c in _cols)
        {
            sb.Append("<th><a href='").Append(SumUrl(c.Cid))
              .Append("' title='打开该学案的评价详情'>").Append(H(c.Title)).Append("</a></th>");
        }
        sb.Append("<th style='width:78px'>附加分</th>");
        sb.Append("<th style='width:90px'>学期合计</th>");
        sb.Append("<th style='width:80px'>等第</th>");
        sb.Append("</tr></thead><tbody>");

        int[] filled = new int[_cols.Count];
        double[] colSum = new double[_cols.Count];

        for (int k = 0; k < _rows.Count; k++)
        {
            StuRow r = _rows[k];
            string rid = "gts" + k.ToString();

            sb.Append("<tr>");
            sb.Append("<td class='gt-idx'>")
              .Append("<button type='button' class='gt-xb' title='展开逐学案明细' onclick=\"gtToggle(this,'")
              .Append(rid).Append("')\">+</button></td>");
            sb.Append("<td class='gt-idx'>").Append(H(r.Snum)).Append("</td>");
            sb.Append("<td class='name'>").Append(H(r.Sname)).Append("</td>");

            for (int i = 0; i < _cols.Count; i++)
            {
                double? v = r.Cells[i];
                if (v.HasValue)
                {
                    colSum[i] += v.Value;
                    filled[i]++;
                    sb.Append("<td class='num' title='").Append(A(TipText(r.Tips[i])))
                      .Append("'>").Append(v.Value.ToString("0.0")).Append("</td>");
                }
                else
                {
                    sb.Append("<td class='gt-none' title='").Append(A(TipText(r.Tips[i]))).Append("'>—</td>");
                }
            }

            sb.Append("<td>").Append(r.HasTerm ? r.TermBonus.ToString("0.0") : "—").Append("</td>");
            sb.Append("<td class='gt-sum'>").Append(r.HasTerm ? r.TermTotal.ToString("0.0") : "—").Append("</td>");
            sb.Append("<td>").Append(GradeBadge(r.Grade)).Append("</td>");
            sb.Append("</tr>");

            // 展开行：该生逐个学案的明细
            sb.Append("<tr class='gt-xd' id='").Append(rid).Append("' style='display:none'><td colspan='")
              .Append(colspan).Append("'>");
            sb.Append("<div class='gt-dh'>").Append(H(r.Sname))
              .Append(" · 逐学案明细（率 = 该主体的得分率；附加 = 学案附加分；学案合计 = 总评分 + 附加，按上限处理）</div>");
            sb.Append("<table class='gt-dt'><thead><tr><th>学案</th><th>自评</th><th>组内互评</th>"
                    + "<th>师评（作品）</th><th>附加</th><th>学案合计</th></tr></thead><tbody>");
            for (int i = 0; i < _cols.Count; i++)
            {
                sb.Append("<tr><td class='name'>").Append(H(_cols[i].Title)).Append("</td>");
                GaugeCidReport rep = _reports[i];
                double? selfR = null, peerR = null, workR = null;
                if (rep != null)
                {
                    selfR = rep.SubjectRate(rep.Self, r.Snum, true);
                    peerR = rep.SubjectRate(rep.Peer, r.Snum, true);
                    workR = rep.WorkRateEff(r.Snum);
                }
                sb.Append("<td>").Append(Pct(selfR)).Append("</td>");
                sb.Append("<td>").Append(Pct(peerR)).Append("</td>");
                sb.Append("<td>").Append(Pct(workR)).Append("</td>");
                sb.Append("<td>").Append(r.WkBonus[i] > 0 ? "+" + r.WkBonus[i].ToString("0.0") : "—").Append("</td>");
                sb.Append("<td class='gt-sum'>").Append(r.Cells[i].HasValue ? r.Cells[i].Value.ToString("0.0") : "—").Append("</td>");
                sb.Append("</tr>");
            }
            sb.Append("</tbody></table></td></tr>");
        }

        // 班级平均行（只对有数据的学案取平均，不把缺数据的当 0 分）
        sb.Append("<tr class='gt-foot'><td></td><td class='name'>班级平均</td><td></td>");
        for (int i = 0; i < _cols.Count; i++)
        {
            if (filled[i] > 0)
                sb.Append("<td class='num'>").Append((colSum[i] / filled[i]).ToString("0.0")).Append("</td>");
            else
                sb.Append("<td class='gt-none'>—</td>");
        }
        sb.Append("<td colspan='3'>—</td></tr>");
        sb.Append("</tbody></table>");

        sb.Append("<div class='gt-note' style='margin-top:10px;'>鼠标悬停任意分数格可看逐步算式；"
                + "点行首 <b>+</b> 展开逐学案明细；点学案名打开该学案的评价详情页。</div>");
        return sb.ToString();
    }

    /// <summary>
    /// 跳到「学案汇总」时把当前年级/班级/学期一起带过去 ——
    /// 否则那边会落到「正在上课」或下拉第一项，老师得再点一次班级。
    /// </summary>
    private string SumUrl(int cid)
    {
        return "gaugesum.aspx?cid=" + cid.ToString()
             + "&grade=" + _grade.ToString()
             + "&class=" + _klass.ToString()
             + "&term=" + _term.ToString();
    }

    /// <summary>
    /// 得分率 → 百分数。
    /// ⚠️ <c>SubjectRate</c> 与 <c>WorkRateEff</c> 返回的**本来就是 0~100 的百分数**
    ///    （BLL 内部是 <c>got * 100.0 / max</c>），这里不能再乘 100 ——
    ///    曾经因此把 88.9% 显示成 8888.9%。
    /// </summary>
    private static string Pct(double? r)
    {
        if (!r.HasValue) { return "<span class='gt-none'>—</span>"; }
        return r.Value.ToString("0.0") + "%";
    }

    private static string TipText(string tip)
    {
        if (string.IsNullOrEmpty(tip)) return "";
        string t = tip.Replace("\r", "").Replace("\n", " ｜ ");
        if (t.Length > 600) t = t.Substring(0, 600) + "…";
        return t;
    }

    private static string GradeBadge(string grade)
    {
        if (string.IsNullOrEmpty(grade)) return "<span class='gt-none'>—</span>";
        string cls = "gt-g4";
        if (grade == "优秀") cls = "gt-g1";
        else if (grade == "良好") cls = "gt-g2";
        else if (grade == "合格") cls = "gt-g3";
        return "<span class='gt-grade " + cls + "'>" + H(grade) + "</span>";
    }

    private static string H(string s)
    {
        return HttpUtility.HtmlEncode(s == null ? "" : s);
    }

    private static string A(string s)
    {
        return HttpUtility.HtmlAttributeEncode(s == null ? "" : s);
    }

    // ══════════════ 导出 ══════════════

    /// <summary>
    /// 导出学生明细。
    /// ⚠️ <c>Common.DataExcel.DataSetToExcel</c> 只导 <b>Tables[0]</b> 一张表（源码里写死的），
    ///    所以两张表各给一个按钮，别指望一次导两个 sheet。
    /// </summary>
    protected void BtnExport_Click(object sender, EventArgs e)
    {
        ShowData();
        if (_cols.Count == 0 || _rows.Count == 0)
        {
            LblMsg.Text = "没有可导出的数据。";
            return;
        }

        DataTable d1 = new DataTable("学生明细");
        d1.Columns.Add("学号");
        d1.Columns.Add("姓名");
        foreach (ColInfo c in _cols) d1.Columns.Add(c.Title);
        d1.Columns.Add("学期附加分");
        d1.Columns.Add("学期合计");
        d1.Columns.Add("等第");
        foreach (StuRow r in _rows)
        {
            DataRow dr = d1.NewRow();
            dr["学号"] = r.Snum;
            dr["姓名"] = r.Sname;
            for (int i = 0; i < _cols.Count; i++)
            {
                dr[_cols[i].Title] = r.Cells[i].HasValue ? r.Cells[i].Value.ToString("0.0") : "";
            }
            dr["学期附加分"] = r.HasTerm ? r.TermBonus.ToString("0.0") : "";
            dr["学期合计"] = r.HasTerm ? r.TermTotal.ToString("0.0") : "";
            dr["等第"] = r.Grade;
            d1.Rows.Add(dr);
        }

        ExportOne(d1, "课堂评价学期汇总-学生明细");
    }

    /// <summary>导出学案汇总（① 表）</summary>
    protected void BtnExportCourse_Click(object sender, EventArgs e)
    {
        ShowData();
        if (_stats.Count == 0)
        {
            LblMsg.Text = "没有可导出的数据。";
            return;
        }

        DataTable d2 = new DataTable("学案汇总");
        d2.Columns.Add("学案");
        d2.Columns.Add("环节参与");
        d2.Columns.Add("整课自评参与");
        d2.Columns.Add("整课组评参与");
        d2.Columns.Add("应交人数");
        for (int k = 0; k < 6; k++) { d2.Columns.Add(LevelKeys[k] + "档件数"); }
        d2.Columns.Add("0分件数");
        d2.Columns.Add("交了没批");
        d2.Columns.Add("提交人数");
        d2.Columns.Add("附加分合计");
        d2.Columns.Add("折算合计");
        d2.Columns.Add("等第");
        foreach (CourseStat cs in _stats)
        {
            DataRow dr = d2.NewRow();
            dr["学案"] = cs.Title;
            dr["环节参与"] = cs.UnitSelfN;
            dr["整课自评参与"] = cs.WholeSelfN;
            dr["整课组评参与"] = cs.WholePeerN;
            dr["应交人数"] = cs.RosterN;
            for (int k = 0; k < 6; k++) { dr[LevelKeys[k] + "档件数"] = cs.Wk[k]; }
            dr["0分件数"] = cs.WkZero;
            dr["交了没批"] = cs.WkUnscored;
            dr["提交人数"] = cs.Submitters;
            dr["附加分合计"] = cs.BonusSum.ToString("0.0");
            dr["折算合计"] = cs.HasAvg ? cs.Avg.ToString("0.0") : "";
            dr["等第"] = cs.Grade;
            d2.Rows.Add(dr);
        }

        ExportOne(d2, "课堂评价学期汇总-学案汇总");
    }

    private void ExportOne(DataTable dt, string name)
    {
        DataSet ds = new DataSet();
        ds.Tables.Add(dt);
        try
        {
            LearnSite.Common.DataExcel.DataSetToExcel(ds, name);
        }
        catch (System.Threading.ThreadAbortException)
        {
            // DataSetToExcel 内部 Response.End() 会抛这个，属正常结束，不能当失败
            throw;
        }
        catch
        {
            LblMsg.Text = "导出失败，请稍后重试。";
        }
    }

    // ══════════════ 计分设置 ══════════════

    protected void BtnCfg_Click(object sender, EventArgs e)
    {
        PnlCfg.Visible = !PnlCfg.Visible;
        if (PnlCfg.Visible) BindConfig();
    }

    private void BindConfig()
    {
        TxtSelf.Text = GaugeConfig.SelfShare.ToString();
        TxtPeer.Text = GaugeConfig.PeerShare.ToString();
        TxtWork.Text = GaugeConfig.WorkShare.ToString();
        TxtSurvey.Text = GaugeConfig.SurveyShare.ToString();

        DDLmode.SelectedValue = GaugeConfig.Mode;

        ListItem li = RBLmiss.Items.FindByValue(GaugeConfig.MissingRule);
        if (li != null) { RBLmiss.ClearSelection(); li.Selected = true; }

        TxtWorkBase.Text = GaugeConfig.WorkBase.ToString();
        TxtGroupBase.Text = GaugeConfig.GroupBase.ToString();
        TxtWorkPending.Text = GaugeConfig.WorkPendingScore.ToString();

        CbForm.Checked = GaugeConfig.BonusForm;
        CbDiscuss.Checked = GaugeConfig.BonusDiscuss;
        CbAttitude.Checked = GaugeConfig.BonusAttitude;
        // ⚠️ 显示用原值：BonusCap 在「不截断」时是哨兵 Int32.MaxValue
        TxtCap.Text = GaugeConfig.BonusCapRaw.ToString();
        CbTruncate.Checked = GaugeConfig.Truncate;

        TxtGrade1.Text = GaugeConfig.GradeExcellent.ToString();
        TxtGrade2.Text = GaugeConfig.GradeGood.ToString();
        TxtGrade3.Text = GaugeConfig.GradePass.ToString();
    }

    protected void BtnSaveCfg_Click(object sender, EventArgs e)
    {
        int self = ToInt(TxtSelf.Text);
        int peer = ToInt(TxtPeer.Text);
        int work = ToInt(TxtWork.Text);
        int survey = ToInt(TxtSurvey.Text);
        int workBase = ToInt(TxtWorkBase.Text);
        int groupBase = ToInt(TxtGroupBase.Text);
        int workPending = ToInt(TxtWorkPending.Text);
        int cap = ToInt(TxtCap.Text);
        int g1 = ToInt(TxtGrade1.Text);
        int g2 = ToInt(TxtGrade2.Text);
        int g3 = ToInt(TxtGrade3.Text);

        if (self + peer + work + survey <= 0)
        {
            LblCfgMsg.Text = "四项权重不能全为 0。";
            return;
        }
        for (int i = 0; i < 4; i++)
        {
            int v = i == 0 ? self : i == 1 ? peer : i == 2 ? work : survey;
            if (v < 0 || v > 20)
            {
                LblCfgMsg.Text = "权重请填 0 ~ 20 之间的整数。";
                return;
            }
        }
        if (workBase <= 0 || workBase > 100 || groupBase <= 0 || groupBase > 100)
        {
            LblCfgMsg.Text = "折算基准请填 1 ~ 100 之间的整数。";
            return;
        }
        if (workPending < 0 || workPending > 100)
        {
            LblCfgMsg.Text = "「交了没批默认分」请填 0 ~ 100 之间（不能超过作品基准）。";
            return;
        }
        if (workPending > workBase)
        {
            LblCfgMsg.Text = "「交了没批默认分」不能大于作品基准分（否则没批的比批了的还高）。";
            return;
        }
        if (cap <= 0 || cap > 200)
        {
            LblCfgMsg.Text = "合计上限请填 1 ~ 200。";
            return;
        }
        if (g1 < 0 || g2 < 0 || g3 < 0 || g1 > 100 || g2 > 100 || g3 > 100)
        {
            LblCfgMsg.Text = "等第阈值请填 0 ~ 100 之间的整数。";
            return;
        }
        if (!(g1 > g2 && g2 > g3))
        {
            LblCfgMsg.Text = "等第阈值必须从高到低：优秀 > 良好 > 合格。";
            return;
        }

        string missRule = RBLmiss.SelectedValue;
        if (string.IsNullOrEmpty(missRule)) missRule = "shift";

        bool ok = GaugeConfig.Save(self, peer, work, survey, DDLmode.SelectedValue,
            workBase, workPending, groupBase,
            CbForm.Checked, CbDiscuss.Checked, CbAttitude.Checked, cap, missRule,
            CbTruncate.Checked, g1, g2, g3);

        LblCfgMsg.Text = ok ? "已保存，全站即时生效。" : "保存失败：请检查网站根目录 website.xml 是否可写。";
        BindConfig();
        ShowData();
    }

    protected void BtnResetCfg_Click(object sender, EventArgs e)
    {
        bool ok = GaugeConfig.ResetToDefault();
        LblCfgMsg.Text = ok ? "已恢复默认（权重 3/1/3/3、等第 90/75/60）。" : "恢复失败：请检查 website.xml 是否可写。";
        BindConfig();
        ShowData();
    }

    // ══════════════ 小工具 ══════════════

    private static int ToInt(string s)
    {
        int r;
        return int.TryParse((s ?? "").Trim(), out r) ? r : 0;
    }
}
