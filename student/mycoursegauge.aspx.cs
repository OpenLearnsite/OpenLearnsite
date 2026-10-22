using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;

/// <summary>
/// 学生端「我的评价」（v22）。
///
/// 主视角 = **本课**（从学案卡片的「我的评价」进来，URL 一定带 cid）：
///   本课总评 / 素养雷达 / 各维度对比 / **本课评价细目** / 同学给我的建议。
/// 学期趋势单独一块（成长曲线）—— 同页两个时间尺度，用分块标题隔开，免得学生混。
///
/// 细目表分两段，这是刻意的：
///   第一段「计入本课总评」= 自评 / 组内互评 / 作品（师评）/ 测评 / 附加分，每项都能追到条目；
///   第二段「过程记录」= 学期级附加分（表单 / 讨论 / 行为习惯）—— 它们**不进本课总评**，
///   混在一起会让学生以为「多发言就能提高本课总评」，与 v6/v7 定的计分口径冲突。
///
/// 学生只看得到**自己**的明细与「班级平均」，看不到任何同学的名字。
/// </summary>
public partial class Student_mycoursegauge : System.Web.UI.Page
{
    private readonly LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
    private string _snum = "";
    private string _sname = "";
    private int _grade;
    private int _klass;
    private int _cid;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            LearnSite.Common.CookieHelp.JudgeStudentCookies();
            return;
        }
        LearnSite.Common.CookieHelp.KickStudent();
        if (!IsPostBack)
        {
            Master.Page.Title = LearnSite.Common.CookieHelp.SetMainPageTitle() + "我的评价";
            Show();
        }
    }

    // ══════════════ 主流程 ══════════════

    private void Show()
    {
        _cid = ToInt(Request.QueryString["cid"]);
        _snum = cook.Snum == null ? "" : cook.Snum.Trim();
        // ⚠️ cookie 里的 `Sname` 是 **URL 编码**存的（全站惯例，见 Scm.master.cs / coding.aspx.cs 等
        //    都写了 `HttpUtility.UrlDecode(cook.Sname)`）。这里漏解就会显示成
        //    `%e9%99%88%e5%90%af%e5%93%b2` 这种东西 —— 必须 UrlDecode。
        _sname = string.IsNullOrEmpty(cook.Sname)
            ? "" : System.Web.HttpUtility.UrlDecode(cook.Sname).Trim();
        _grade = cook.Sgrade;
        _klass = cook.Sclass;

        if (_cid <= 0)
        {
            LitBody.Text = Empty("没有指定学案", "地址里缺少学案编号（cid）。请从「我的学案」里点卡片右下角的「我的评价」进来。");
            return;
        }
        if (_snum.Length == 0)
        {
            LitBody.Text = Empty("登录信息不完整", "请退出后重新登录。");
            return;
        }

        LearnSite.Model.Courses course = null;
        try { course = new LearnSite.BLL.Courses().GetModel(_cid); }
        catch { course = null; }
        if (course == null)
        {
            LitBody.Text = Empty("这个学案不存在了", "可能已被老师删除。请回到「我的学案」看看还有哪些。");
            return;
        }

        LearnSite.BLL.GaugeCidReport rep = null;
        try { rep = LearnSite.BLL.GaugeCidReport.Load(_cid, _grade, _klass); }
        catch { rep = null; }

        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        sb.Append(BuildHero(course, rep));
        sb.Append(BuildKpi(rep));
        sb.Append(BuildRadar(rep));
        sb.Append(BuildDetail(rep, course));
        sb.Append(BuildLine(course));
        sb.Append(BuildNotes());
        LitBody.Text = sb.ToString();
    }

    // ══════════════ 头部 + KPI ══════════════

    private string BuildHero(LearnSite.Model.Courses course, LearnSite.BLL.GaugeCidReport rep)
    {
        string grade = "";
        if (rep != null)
        {
            LearnSite.Common.GaugeResult res = rep.Calc(_snum);
            if (res.HasData && res.Score.HasValue)
            {
                double total = Cap(res.Score.Value + rep.WorkBonus(_snum));
                grade = LearnSite.Common.GaugeConfig.GradeOf(total);
            }
        }

        string sub = LearnSite.Common.GaugeDim.Category(course.Cclass == null ? "" : course.Cclass);
        string term = "";
        try
        {
            term = LearnSite.Common.CourseCard.TermFull(ToInt(course.Cobj), ToInt(course.Cterm));
        }
        catch
        {
            term = "";
        }
        if (term.Length == 0) { term = sub; }

        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        sb.Append("<div class=\"gm-hero\"><div>");
        sb.Append("<div class=\"eye\">My Gauge Report</div>");
        sb.Append("<h1>我的评价 —— ").Append(H(course.Ctitle)).Append("</h1>");
        sb.Append("<p>").Append(H(_sname)).Append("　|　").Append(H(term));
        if (ToInt(course.Cks) > 0) { sb.Append("　|　第 ").Append(course.Cks.ToString().Trim()).Append(" 课"); }
        sb.Append("</p>");
        sb.Append("<a class=\"gm-back\" href=\"showcourse.aspx?cid=").Append(_cid.ToString())
          .Append("\">← 回到学案</a>");
        sb.Append("</div>");
        if (grade.Length > 0)
        {
            sb.Append("<div class=\"gm-badge\">本课总评 · ").Append(H(grade)).Append("</div>");
        }
        sb.Append("</div>");
        return sb.ToString();
    }

    private string BuildKpi(LearnSite.BLL.GaugeCidReport rep)
    {
        string total = "—";
        string grade = "—";
        if (rep != null)
        {
            LearnSite.Common.GaugeResult res = rep.Calc(_snum);
            if (res.HasData && res.Score.HasValue)
            {
                double v = Cap(res.Score.Value + rep.WorkBonus(_snum));
                total = v.ToString("0.0") + "%";
                grade = LearnSite.Common.GaugeConfig.GradeOf(v);
            }
        }

        string work = "—";
        if (rep != null)
        {
            double? w = rep.WorkRateEff(_snum);
            if (w.HasValue) { work = w.Value.ToString("0.0") + "%"; }
            else if (!rep.HasWork) { work = "无作业"; }
        }

        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        sb.Append("<div class=\"gm-kpi\">");
        sb.Append("<div><b>").Append(H(total)).Append("</b><span>本课总评</span></div>");
        sb.Append("<div><b>").Append(H(grade)).Append("</b><span>等第</span></div>");
        sb.Append("<div><b>").Append(H(work)).Append("</b><span>作品（师评）</span></div>");
        sb.Append("</div>");
        return sb.ToString();
    }

    // ══════════════ 素养雷达（本课） ══════════════

    private string BuildRadar(LearnSite.BLL.GaugeCidReport rep)
    {
        List<string> axes = LearnSite.Common.GaugeDim.Axes();
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        sb.Append("<div class=\"gm-card\"><h2>我这节课的素养表现</h2>");
        sb.Append("<p class=\"desc\">自评和组内互评合在一起看。<b>老师配置了几个维度就画几边形</b>；"
            + "没有数据的维度显示「数据不足」，不会当成 0 分。</p>");

        if (axes.Count < 3 || rep == null)
        {
            sb.Append("<div class=\"gm-empty\">这个学案还没有配置素养维度，暂时画不出雷达图。</div></div>");
            return sb.ToString();
        }

        List<double?> mine = new List<double?>();
        System.Text.StringBuilder rows = new System.Text.StringBuilder();
        for (int i = 0; i < axes.Count; i++)
        {
            double? v = rep.AxisScore(_snum, axes[i]);
            double? c = rep.ClassAxis(axes[i]);
            mine.Add(v);

            string gap = "";
            if (v.HasValue && c.HasValue)
            {
                double d = v.Value - c.Value;
                gap = d >= 0
                    ? "<span class=\"gm-up\">+" + d.ToString("0") + "</span>"
                    : "<span class=\"gm-down\">" + d.ToString("0") + "</span>";
            }

            rows.Append("<tr><td>").Append(H(axes[i])).Append("</td>");
            rows.Append("<td class=\"n\">").Append(v.HasValue ? v.Value.ToString("0") + "%" : "<span class=\"gm-none\">数据不足</span>").Append("</td>");
            rows.Append("<td class=\"n\">").Append(c.HasValue ? c.Value.ToString("0") + "%" : "<span class=\"gm-none\">—</span>").Append("</td>");
            rows.Append("<td class=\"n\">").Append(gap.Length > 0 ? gap : "<span class=\"gm-none\">—</span>").Append("</td></tr>");
        }

        string svg = LearnSite.Common.GaugeRadar.Radar(axes, mine,
            LearnSite.Common.GaugeRadar.Teal, LearnSite.Common.GaugeRadar.TealFill);

        sb.Append("<div class=\"gm-g2\"><div>");
        sb.Append("<div class=\"gm-h3\">各维度对比</div>");
        sb.Append("<table class=\"gm-tb\"><thead><tr><th>维度</th><th style=\"width:80px\">我的</th>")
          .Append("<th style=\"width:90px\">班级平均</th><th style=\"width:70px\">差值</th></tr></thead><tbody>");
        sb.Append(rows);
        sb.Append("</tbody></table>");
        sb.Append("<div class=\"gm-note\">班级平均也是<b>这节课</b>的口径，只统计有数据的同学。"
            + "你看不到任何同学的名字与明细。</div>");
        sb.Append("</div><div class=\"gm-rbox\"><div class=\"gm-h3\">我的素养雷达（")
          .Append(axes.Count.ToString()).Append(" 维度）</div>")
          .Append(svg)
          .Append("<div class=\"gm-lg\"><span class=\"gm-lgi\"><i style=\"background:")
          .Append(LearnSite.Common.GaugeRadar.Teal).Append("\"></i>我的表现</span></div>")
          .Append("</div></div></div>");
        return sb.ToString();
    }

    // ══════════════ 本课评价细目 ══════════════

    private string BuildDetail(LearnSite.BLL.GaugeCidReport rep, LearnSite.Model.Courses course)
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        sb.Append("<div class=\"gm-card\"><h2>本课评价细目</h2>");
        sb.Append("<p class=\"desc\">这一节课的<b>每一项评价</b>都摊在这里 —— 每一分从哪儿来、"
            + "哪一项进了总评、哪一项只是过程记录。</p>");

        if (rep == null)
        {
            sb.Append("<div class=\"gm-empty\">这节课的评价数据暂时读不出来。</div></div>");
            return sb.ToString();
        }

        List<LearnSite.BLL.GaugePick> picks = null;
        rep.PickMap.TryGetValue(_snum, out picks);
        if (picks == null) { picks = new List<LearnSite.BLL.GaugePick>(); }

        // 该生作品按环节归位 —— WorksRaw 是 GaugeCidReport 已经查好的表（带 Wlid/Wscore/Wcheck），
        // 直接复用，不新增查询。一个环节可以不止一件作品（MenuWorks），所以用 List 收。
        Dictionary<int, List<int[]>> myWork = new Dictionary<int, List<int[]>>();
        try
        {
            foreach (DataRow row in rep.WorksRaw.Rows)
            {
                string wnum = row["Wnum"] == DBNull.Value ? "" : row["Wnum"].ToString().Trim();
                if (wnum.Length == 0 || wnum != _snum) { continue; }
                int wlid = LearnSite.BLL.GaugeCidReport.ToInt(row["Wlid"]);
                List<int[]> list;
                if (!myWork.TryGetValue(wlid, out list)) { list = new List<int[]>(); myWork[wlid] = list; }
                list.Add(new int[] { ToInt(row["Wscore"]), LearnSite.BLL.GaugeCidReport.ToBool(row["Wcheck"]) ? 1 : 0 });
            }
        }
        catch { myWork.Clear(); }

        // ⚠️ 环节清单**不能**用 rep.UnitList —— 它只收「配了评价 / 有作品 / 有讨论」的行。
        //    v42 第一版就栽在这里：17181「10韩信点兵」只在「本课评价」(Ltype=41) 上配了自评，
        //    UnitList 里就只剩那一行；把它一滤 ⇒ 页面上一个环节都没有。
        //    学生要看的是**这节课的环节本身**，所以直接读 ListMenu(Lshow=1)，顺序按 Lsort。
        // 哪些环节**布置了作品任务** —— 用来把「没交」和「这个环节根本没作品」分开：
        // 布置了却没交，要算 0 分（显示「—」会让人以为这环节跟计分无关）。判据见 LoadWorkLids。
        HashSet<int> workLids = LoadWorkLids(rep.Cid);

        DataTable units = LoadUnitRows(rep.Cid);

        sb.Append("<table class=\"gm-dt\"><thead><tr>");
        sb.Append("<th style=\"width:170px\">环节</th>");
        sb.Append("<th style=\"width:136px\">自评</th>");
        sb.Append("<th style=\"width:112px\">组内互评</th>");
        sb.Append("<th>作品 / 提交物</th>");
        sb.Append("<th style=\"width:66px\">计入总评</th>");
        sb.Append("</tr></thead><tbody>");

        // ── 环节行 ──
        int shown = 0;
        for (int i = 0; i < units.Rows.Count; i++)
        {
            DataRow u = units.Rows[i];
            int lid = ToInt(u["Lid"]);
            int ltype = ToInt(u["Ltype"]);
            string ltitle = u["Ltitle"] == DBNull.Value ? "" : u["Ltitle"].ToString().Trim();
            int lxid = ToInt(u["Lxid"]);

            // 整课评价（Ltype=41）：**只有它上面真的挂了自评/组评明细时才显示**。
            // 各环节自己配了评价的学案里，它会自然消失（避免重复展示）；
            // 但像 17181 这种「自评恰好配在整课评价上」的学案，丢掉它就等于学生看不到自己的自评。
            if (ltype == LearnSite.BLL.GaugeCidReport.WholeLtype && PickCount(picks, lid) == 0)
            {
                continue;
            }

            AppendUnitRow(sb, rep, lid, ltitle, ltype, lxid, picks, myWork, workLids);
            shown++;
        }
        if (shown == 0)
        {
            sb.Append("<tr><td colspan=\"5\" class=\"dim none\">这节课还没有配置任何环节。</td></tr>");
        }

        // ── 测评（学案级，不属于任何环节，独立成行）──
        double? sv = rep.SurveyRate(_snum);
        sb.Append("<tr><td class=\"dim none\">测评</td><td class=\"dim none\">—</td><td class=\"dim none\">—</td><td>")
          .Append(sv.HasValue
              ? "本节课测验 <b>" + sv.Value.ToString("0.0") + "%</b>"
              : "<span class=\"gm-none\">本学案未设置</span>")
          .Append("</td><td class=\"ck").Append(sv.HasValue ? "" : " empty").Append("\">")
          .Append(sv.HasValue ? "✓" : "—").Append("</td></tr>");

        // ── 附加分 ──
        double bonus = rep.WorkBonus(_snum);
        sb.Append("<tr><td class=\"dim none\">附加分</td><td class=\"dim none\">—</td><td class=\"dim none\">—</td>")
          .Append("<td><b>").Append(bonus > 0 ? "+" + bonus.ToString("0.0") : "+0")
          .Append("</b><span class=\"max\"> 作品 G 档溢出 + 老师手动加分</span></td>")
          .Append("<td class=\"ck").Append(bonus > 0 ? "" : " empty").Append("\">")
          .Append(bonus > 0 ? "✓" : "—").Append("</td></tr>");

        // ── 本课总评 ──
        LearnSite.Common.GaugeResult res = rep.Calc(_snum);
        if (res.HasData && res.Score.HasValue)
        {
            double total = Cap(res.Score.Value + bonus);
            string fx = "";
            if (res.Steps != null && res.Steps.Count > 0)
            {
                fx = H(string.Join("　", res.Steps.ToArray()));
            }
            sb.Append("<tr class=\"tot\"><td colspan=\"3\">本课总评")
              .Append(fx.Length > 0 ? "<span class=\"fx\">" + fx + "</span>" : "")
              .Append("</td><td class=\"n big\">").Append(total.ToString("0.0"))
              .Append("<span class=\"max\">%</span></td>")
              .Append("<td class=\"ck\">").Append(H(LearnSite.Common.GaugeConfig.GradeOf(total))).Append("</td></tr>");
        }
        else
        {
            sb.Append("<tr class=\"tot\"><td colspan=\"3\">本课总评</td>")
              .Append("<td class=\"n big gm-none\">数据不足</td>")
              .Append("<td class=\"ck\">—</td></tr>");
        }

        // ── 第二段：过程记录（不进本课总评）──
        sb.Append("<tr class=\"sep\"><td colspan=\"5\">以下为本学期<b>过程记录</b>，只作参考，"
            + "<b>不计入本课总评</b></td></tr>");

        DataRow stu = null;
        try
        {
            DataTable dt = LearnSite.BLL.GaugeReport.GetRoster(_grade, _klass);
            foreach (DataRow r in dt.Rows)
            {
                if (Convert.ToString(r["Snum"]).Trim() == _snum) { stu = r; break; }
            }
        }
        catch { stu = null; }

        sb.Append("<tr class=\"muted\"><td class=\"dim\">课堂表现<br/><span class=\"max\">学期累计</span></td>")
          .Append("<td class=\"dim none\">—</td><td class=\"dim none\">—</td>")
          .Append("<td>签到次数 · 讨论得分 · 行为习惯</td>")
          .Append("<td class=\"n\">+").Append(stu == null ? "0.0" : LearnSite.BLL.GaugeReport.TermBonus(stu).ToString("0.0"))
          .Append("</td></tr>");

        sb.Append("<tr class=\"muted\"><td class=\"dim\">本课收到</td>")
          .Append("<td class=\"dim none\">—</td>")
          .Append("<td>").Append(CountRole(picks, 1).ToString()).Append(" 条</td>")
          .Append("<td><span class=\"gm-none\">组内同学给我的评价条数</span></td>")
          .Append("<td class=\"ck empty\">—</td></tr>");

        sb.Append("</tbody></table>");
        sb.Append("<div class=\"gm-note\">总评公式：<b>自评 × ")
          .Append(LearnSite.Common.GaugeConfig.SelfShare.ToString()).Append(" + 组评 × ")
          .Append(LearnSite.Common.GaugeConfig.PeerShare.ToString()).Append(" + 作品 × ")
          .Append(LearnSite.Common.GaugeConfig.WorkShare.ToString()).Append(" + 测评 × ")
          .Append(LearnSite.Common.GaugeConfig.SurveyShare.ToString())
          .Append("，再除以 10</b>，加上附加分后封顶 100；等第线 ")
          .Append(LearnSite.Common.GaugeConfig.GradeExcellent.ToString()).Append(" / ")
          .Append(LearnSite.Common.GaugeConfig.GradeGood.ToString()).Append(" / ")
          .Append(LearnSite.Common.GaugeConfig.GradePass.ToString()).Append("。</div>");
        sb.Append("</div>");
        return sb.ToString();
    }

    /// <summary>
    /// 一个环节一行（v42）。
    ///
    /// 列 = 环节 / 自评 / 组内互评 / 作品·提交物 / 计入总评。
    /// 自评**逐条摊开**、不给汇总率 —— 学生要能追到"这一分是哪一条给的"，
    /// 这也正是把「按类别平铺」改成「按环节」的意义所在。
    ///
    /// 数据来源：picks（带 Lid）、WorksRaw（带 Wlid）、QfSlots（配合 ListMenu 的 Lxid 定位到环节）
    /// —— 除了 ListMenu 那份环节清单，**没有新增查询、也没改任何计分口径**。
    /// </summary>
    private void AppendUnitRow(System.Text.StringBuilder sb, LearnSite.BLL.GaugeCidReport rep,
        int lid, string title, int ltype, int lxid,
        List<LearnSite.BLL.GaugePick> picks, Dictionary<int, List<int[]>> myWork,
        HashSet<int> workLids)
    {
        List<LearnSite.BLL.GaugePick> self = new List<LearnSite.BLL.GaugePick>();
        List<LearnSite.BLL.GaugePick> peer = new List<LearnSite.BLL.GaugePick>();
        for (int i = 0; i < picks.Count; i++)
        {
            LearnSite.BLL.GaugePick p = picks[i];
            if (p.Lid != lid) { continue; }
            if (p.Role == 0) { self.Add(p); }
            else if (p.Role == 1) { peer.Add(p); }
        }

        // 这个环节配了自评 / 组评没有 —— 从 GaugeCidReport 的环节表里取（拿不到就当没配）
        LearnSite.BLL.GaugeUnitInfo cfg = FindUnit(rep, lid);
        bool wantSelf = cfg != null && cfg.Tself;
        bool wantPeer = cfg != null && cfg.Tpeer;

        bool hasContent = self.Count > 0 || peer.Count > 0;

        sb.Append("<tr><td class=\"u-name\">").Append(H(UnitName(title, ltype))).Append("</td>");

        // ── 自评：逐条 ──
        sb.Append("<td class=\"it\">");
        if (self.Count == 0)
        {
            sb.Append("<span class=\"gm-none\">").Append(wantSelf ? "还没填" : "—").Append("</span>");
        }
        else
        {
            // v43：自评格不再显示量规文字，改成**一排分数方块** ——
            // 五条都满分就是「3 3 3 3 3」。方块底色按档位分：3 绿 / 2 橙 / 1 红。
            // 「这一分是哪一条给的」不丢：方块上挂 title，鼠标停上去能看到「维度 · 条目 — 档位」。
            sb.Append("<span class=\"sc\">");
            for (int i = 0; i < self.Count; i++)
            {
                LearnSite.BLL.GaugePick p = self[i];
                sb.Append("<i class=\"lv").Append(p.Level.ToString()).Append("\" title=\"")
                  .Append(A(ScTip(p))).Append("\">").Append(p.Level.ToString()).Append("</i>");
            }
            sb.Append("</span>");
        }
        sb.Append("</td>");

        // ── 组内互评：收到的条数 + 合计 ──
        sb.Append("<td>");
        if (peer.Count == 0)
        {
            sb.Append("<span class=\"gm-none\">").Append(wantPeer ? "还没有" : "—").Append("</span>");
        }
        else
        {
            int sum = 0;
            int pmax = 0;
            for (int i = 0; i < peer.Count; i++)
            {
                sum += peer[i].Level;
                pmax += LearnSite.Common.GaugeItems.LevelMax;
            }
            sb.Append(peer.Count.ToString()).Append(" 条");
            if (pmax > 0)
            {
                sb.Append("<span class=\"line\"><span class=\"bad\">").Append(sum.ToString())
                  .Append("/").Append(pmax.ToString()).Append("</span> ")
                  .Append((sum * 100.0 / pmax).ToString("0.0")).Append("%</span>");
            }
        }
        sb.Append("</td>");

        // ── 作品 / 提交物：这个环节下我交了什么 ──
        sb.Append("<td>");
        bool hasWork = false;

        List<int[]> mine;
        if (myWork.TryGetValue(lid, out mine) && mine != null)
        {
            for (int i = 0; i < mine.Count; i++)
            {
                int sc = mine[i][0];
                bool ck = mine[i][1] == 1;
                double? rate = LearnSite.Common.GaugeScore.WorkRate(sc, ck);
                sb.Append("<span class=\"line\">作品 <span class=\"bad\">")
                  .Append(H(LearnSite.Common.GaugeScore.WorkLevelLabel(sc))).Append("</span> ");
                if (rate.HasValue)
                {
                    sb.Append(rate.Value.ToString("0.0")).Append("%");
                }
                else
                {
                    sb.Append("<span class=\"gm-none\">已交 · 待批</span>");
                }
                sb.Append("</span>");
                hasWork = true;
            }
        }
        else if (workLids != null && workLids.Contains(lid))
        {
            // 这个环节**布置了作品**，我一件都没交 —— 按 0 分参与计分（用户实测反馈：
            // 「变式挑战的作品分不应该是 —，他是没做，应该 0 分」）。显示「—」会让人
            // 误以为这个环节跟计分无关，而实际上它是作品主体的一部分、全班都要算。
            sb.Append("<span class=\"line\">作品 <span class=\"gm-none\">未提交</span> ")
              .Append("<span class=\"gm-down\">0.0%</span></span>");
            hasWork = true;
        }

        // 收集表环节：ListMenu 里 Ltype=40 的行挂在收集表上，Lxid 就是 QfTask.Qid
        if (ltype == 40 && lxid > 0)
        {
            int full = QfFullOf(rep, lxid);
            int? got = rep.QfScoreOf(_snum, lxid);
            sb.Append("<span class=\"line\">收集表 ");
            if (got.HasValue)
            {
                sb.Append("<span class=\"bad\">").Append(got.Value.ToString());
                if (full > 0)
                {
                    sb.Append("/").Append(full.ToString()).Append("</span> ")
                      .Append((got.Value * 100.0 / full).ToString("0.0")).Append("%");
                }
                else
                {
                    sb.Append(" 分</span>");
                }
            }
            else if (rep.QfSubmitted(_snum, lxid))
            {
                sb.Append("<span class=\"gm-none\">已交 · 待判分</span>");
            }
            else
            {
                sb.Append("<span class=\"gm-none\">未提交</span>");
            }
            sb.Append("</span>");
            hasWork = true;
        }

        if (!hasWork)
        {
            sb.Append("<span class=\"gm-none\">—</span>");
        }
        sb.Append("</td>");

        // 「计入总评」：自评 / 组评 / 作品 / 收集表 任一有内容就勾。
        // 作品是**学案级**的份额（全班一致），但它随这个环节交上来的东西而定，
        // 所以这一格只要有东西就说明"这一行参与了总评"。
        bool counted = hasContent || hasWork;
        sb.Append("<td class=\"ck").Append(counted ? "" : " empty").Append("\">")
          .Append(counted ? "✓" : "—").Append("</td></tr>");
    }

    /// <summary>该环节下有几条评价明细（自评 + 组评）—— 用来决定「整课评价」那行要不要露面</summary>
    private static int PickCount(List<LearnSite.BLL.GaugePick> picks, int lid)
    {
        int n = 0;
        for (int i = 0; i < picks.Count; i++)
        {
            if (picks[i].Lid == lid) { n++; }
        }
        return n;
    }

    /// <summary>从 GaugeCidReport 的环节清单里找同 Lid 的那条（借它的「配没配自评/组评」）</summary>
    private static LearnSite.BLL.GaugeUnitInfo FindUnit(LearnSite.BLL.GaugeCidReport rep, int lid)
    {
        for (int i = 0; i < rep.UnitList.Count; i++)
        {
            if (rep.UnitList[i].Lid == lid) { return rep.UnitList[i]; }
        }
        return null;
    }

    /// <summary>环节显示名（空标题兜一个，免得格子里一片空白看不出这里是个环节）</summary>
    private static string UnitName(string title, int ltype)
    {
        string t = title == null ? "" : title.Trim();
        if (t.Length > 0) { return t; }
        return ltype == LearnSite.BLL.GaugeCidReport.WholeLtype ? "整课评价" : "未命名环节";
    }

    /// <summary>收集表的满分（从 QfSlots 里找；没勾「计入评价」的表不在这里面）</summary>
    private static int QfFullOf(LearnSite.BLL.GaugeCidReport rep, int qid)
    {
        for (int i = 0; i < rep.QfSlots.Count; i++)
        {
            if (rep.QfSlots[i].Qid == qid) { return rep.QfSlots[i].Full; }
        }
        return 0;
    }

    /// <summary>
    /// 这节课的**环节清单**（显示用）：ListMenu 里 Lshow=1 的行，按 Lsort 排。
    ///
    /// ⚠️ 不能拿 GaugeCidReport.UnitList 当清单 —— 它只收「配了评价 / 有作品 / 有讨论」的行；
    ///    17181「10韩信点兵」只在「本课评价」上配了自评，UnitList 里就只剩那一行。
    /// 这里读的是**环节本身**：Ltype=41 是整课评价、40 是数据收集表（Lxid = QfTask.Qid）。
    /// </summary>
    private DataTable LoadUnitRows(int cid)
    {
        DataTable dt = new DataTable();
        if (cid <= 0) { return dt; }
        try
        {
            dt = LearnSite.DBUtility.DbHelperSQL.Query(
                "select Lid, ISNULL(Ltitle,'') as Ltitle, ISNULL(Ltype,0) as Ltype, ISNULL(Lxid,0) as Lxid"
                + " from ListMenu where Lcid = " + cid.ToString()
                + " and Lshow = 1 order by Lsort asc").Tables[0];
        }
        catch
        {
            dt = new DataTable();
        }
        return dt;
    }

    /// <summary>
    /// 本学案里**布置了作品任务**的环节 Lid 集合（显示用）：
    /// `ListMenu(Lshow=1) ⋈ Mission(Mid = Lxid, Mdelete=0, Mupload=1)`。
    ///
    /// ⚠️ 判据必须是 **`Mission.Mupload`**，**不能看 `ListMenu.Ltype`** —— 17181 实测：
    ///    作品环节的 Ltype 既有 8（变式挑战、程序实现）也有 10（流程图），值不固定；
    ///    拿 Ltype 判会漏掉一半。这里的口径与教师端 `GaugeCidReport.HasWork`（`LoadWorkFlag`）
    ///    是**同一把尺**，只是这一处要的是"哪几个环节"，它那边只要"有没有"。
    ///
    /// 用途：某环节布置了作品、学生却一件没交时，表里要显示 **0 分**而不是「—」。
    /// </summary>
    private HashSet<int> LoadWorkLids(int cid)
    {
        HashSet<int> set = new HashSet<int>();
        if (cid <= 0) { return set; }
        try
        {
            DataTable dt = LearnSite.DBUtility.DbHelperSQL.Query(
                "select m.Lid from ListMenu m inner join Mission mi on mi.Mid = m.Lxid"
                + " where m.Lcid = " + cid.ToString()
                + " and m.Lshow = 1 and mi.Mdelete = 0 and mi.Mupload = 1").Tables[0];
            foreach (DataRow r in dt.Rows)
            {
                int lid = ToInt(r["Lid"]);
                if (lid > 0) { set.Add(lid); }
            }
        }
        catch { set.Clear(); }
        return set;
    }

    private static int CountRole(List<LearnSite.BLL.GaugePick> picks, int role)    {
        int n = 0;
        foreach (LearnSite.BLL.GaugePick p in picks)
        {
            if (p.Role == role) { n++; }
        }
        return n;
    }

    // ══════════════ 成长曲线（默认本学期，可切「所有学案」） ══════════════

    private string BuildLine(LearnSite.Model.Courses course)
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        sb.Append("<div class=\"gm-card\"><h2>我的成长曲线</h2>");

        // 默认只画**本学期**（v42）。学期取法全站统一用 XmlHelp.GetIntTerm()；
        // 万一学期没配（返回 0）就自动退化成「所有学案」，免得整块图空着。
        bool allTerm = ToInt(Request.QueryString["all"]) == 1;
        int term = LearnSite.Common.XmlHelp.GetIntTerm();
        if (term <= 0) { allTerm = true; }

        sb.Append("<div class=\"gm-tabs\">");
        sb.Append("<a class=\"").Append(allTerm ? "" : "on").Append("\" href=\"mycoursegauge.aspx?cid=")
          .Append(_cid.ToString()).Append("\">本学期</a>");
        sb.Append("<a class=\"").Append(allTerm ? "on" : "").Append("\" href=\"mycoursegauge.aspx?cid=")
          .Append(_cid.ToString()).Append("&all=1\">全部</a>");
        sb.Append("</div>");

        sb.Append("<p class=\"desc\">纵向看趋势。两条线<b>分开画</b>：本课总评是我这一课的评价分，"
            + "作品分来自老师批改 —— 不是同一把尺子，所以不相加、不加权。</p>");

        List<string> labels = new List<string>();
        List<double?> sen = new List<double?>();
        List<double?> tea = new List<double?>();

        // ⚠️ 「本学期」**不能只用 `Cterm = 当前学期` 筛** —— `Cterm` 每学年重置（1=上 / 2=下），
        //    单按它筛会把**往年同学期**的学案一起捞进来：实测 17181 这条曲线里就混进了五上的
        //    「3.流程图描述算法 / 7.分支结构 / 8.双分支结构」，而它们跟本学期没关系。
        //    正确口径 = **当前年级 + 当前学期**。
        // 排序同理：只按 `Cterm` 排会交错（每个学年都从 1 重来），要
        //    `Cobj → Cterm → Cks` 才是「三上 → 三下 → 四上 → 四下 → 五上 → 五下 …」的真实时间序。
        // 另外：本学期**老师点过上课的学案也要进来**（哪怕学生一项都没做）——
        //    判据用上课登记表 `Skdj`（按本班 + 当前年级取标题），否则"没做作业"的课
        //    会整条从横轴上消失，学生反而看不见自己漏了什么。
        string sql = @"
select distinct c.Cid, c.Ctitle, ISNULL(c.Cks,0) as Cks, ISNULL(c.Cobj,0) as Cobj, ISNULL(c.Cterm,0) as Cterm
from Courses c
where c.Cdelete = 0 and c.Cold = 0
  and (c.Cid in (
        select Fcid from GaugeFeedback where Fnum = @N and (Fwid is null or Fwid = 0)
        union
        select Wcid from Works where Wnum = @N)
       or (c.Cobj = @G and c.Cterm = @T
           and c.Ctitle in (select Ssctitle from Skdj where SSclass = @C and SSgrade = @G)))";
        if (!allTerm)
        {
            sql += " and c.Cobj = " + _grade.ToString() + " and c.Cterm = " + term.ToString();
        }
        sql += " order by Cobj asc, Cterm asc, Cks asc, c.Cid asc";
        SqlParameter[] ps = {
            new SqlParameter("@N", SqlDbType.NVarChar, 50) { Value = _snum },
            new SqlParameter("@G", SqlDbType.Int) { Value = _grade },
            new SqlParameter("@C", SqlDbType.Int) { Value = _klass },
            new SqlParameter("@T", SqlDbType.Int) { Value = term }
        };

        try
        {
            DataTable dt = LearnSite.DBUtility.DbHelperSQL.Query(sql, ps).Tables[0];
            foreach (DataRow row in dt.Rows)
            {
                int cid = LearnSite.BLL.GaugeCidReport.ToInt(row["Cid"]);
                string title = row["Ctitle"] == DBNull.Value ? "" : row["Ctitle"].ToString().Trim();
                labels.Add(Cut(title, 8));

                LearnSite.BLL.GaugeCidReport r = null;
                try { r = LearnSite.BLL.GaugeCidReport.Load(cid, _grade, _klass); }
                catch { r = null; }
                if (r == null) { sen.Add(null); tea.Add(null); continue; }

                // 第一条线 = **本课总评**（就是页面顶部 KPI 的那个分数）。
                // 早先画的是「素养综合率」（各素养维度自评/组评的平均），但自评条目没写【维度】
                // 前缀的学案算不出任何轴 ⇒ 那条线整条画不出来（17181 就是这样）。
                LearnSite.Common.GaugeResult gres = r.Calc(_snum);
                sen.Add(gres.HasData ? gres.Score : null);
                tea.Add(r.WorkRateEff(_snum));
            }
        }
        catch
        {
            // 取不到就当没有趋势数据
        }

        if (labels.Count == 0)
        {
            if (!allTerm)
            {
                sb.Append("<div class=\"gm-empty\">本学期还没有可以画的评价数据。<br/>"
                    + "上完课在「本课评价」里填一次自评，这里就会长出一个点 —— 也可以切到 "
                    + "<a href=\"mycoursegauge.aspx?cid=").Append(_cid.ToString())
                  .Append("&all=1\">全部</a> 看看以前的。</div></div>");
            }
            else
            {
                sb.Append("<div class=\"gm-empty\">还没有可以画的评价数据。<br/>"
                    + "上完课在「本课评价」里填一次自评，这里就会长出一个点。</div></div>");
            }
            return sb.ToString();
        }

        List<string> colors = new List<string>();
        colors.Add(LearnSite.Common.GaugeRadar.Teal);
        colors.Add(LearnSite.Common.GaugeRadar.Orange);
        List<List<double?>> series = new List<List<double?>>();
        series.Add(sen);
        series.Add(tea);
        List<bool> dashed = new List<bool>();
        dashed.Add(false);
        dashed.Add(true);

        sb.Append("<div class=\"gm-chart\">");
        sb.Append("<div class=\"gm-lg\" style=\"justify-content:flex-start;margin:0 0 8px\">")
          .Append("<span class=\"gm-lgi\"><i style=\"background:").Append(LearnSite.Common.GaugeRadar.Teal)
          .Append("\"></i>本课总评</span>")
          .Append("<span class=\"gm-lgi\"><i style=\"background:").Append(LearnSite.Common.GaugeRadar.Orange)
          .Append(";opacity:.45\"></i>老师给我的作品分</span></div>");
        // v43：最后一个参数 true = 在每个点上标出数值。两条线的标签一上一下分开摆（见 GaugeRadar.Line）。
        sb.Append(LearnSite.Common.GaugeRadar.Line(660, 220, labels, colors, series, dashed, true));
        sb.Append("<div class=\"gm-note\">横轴 = ")
          .Append(allTerm
              ? "我做过的全部学案，按<b>年级 → 学期 → 课次</b>排（三上 → 三下 → 四上 → 四下 …）"
              : "本学期（" + H(GradeTermLabel(_grade, term)) + "）老师上过的课，按课次排")
          .Append("。某个学案没数据就<b>断开</b>，不插值、不画 0 ——「没数据」和「0 分」是两回事。</div>");
        sb.Append("</div></div>");
        return sb.ToString();
    }

    // ══════════════ 收到的建议 ══════════════

    private string BuildNotes()
    {
        List<string> notes = new List<string>();
        string sql = @"
select Fselect from GaugeFeedback
where Fcid = @Cid and Fnum = @N and ISNULL(Frole,1) = 1 and (Fwid is null or Fwid = 0)";
        SqlParameter[] ps = {
            new SqlParameter("@Cid", SqlDbType.Int) { Value = _cid },
            new SqlParameter("@N", SqlDbType.NVarChar, 50) { Value = _snum }
        };
        try
        {
            DataTable dt = LearnSite.DBUtility.DbHelperSQL.Query(sql, ps).Tables[0];
            foreach (DataRow row in dt.Rows)
            {
                string txt = LearnSite.Common.GaugeItems.ParseNote(
                    row["Fselect"] == DBNull.Value ? "" : row["Fselect"].ToString());
                if (txt.Length > 0) { notes.Add(txt); }
            }
        }
        catch
        {
            // 读不到就不显示这一块
        }
        if (notes.Count == 0) { return ""; }

        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        sb.Append("<div class=\"gm-card\"><h2>同学给我的建议</h2>");
        sb.Append("<p class=\"desc\">组内匿名，只显示内容、不显示是谁写的。老师那边能看到完整明细。</p>");
        foreach (string t in notes)
        {
            sb.Append("<div class=\"gm-anon\">").Append(H(t))
              .Append("<span class=\"who\">来自组内同学</span></div>");
        }
        sb.Append("</div>");
        return sb.ToString();
    }

    // ══════════════ 辅助 ══════════════

    private static int ToInt(object v)
    {
        int r;
        return v != null && int.TryParse(v.ToString(), out r) ? r : 0;
    }

    private static double Cap(double v)
    {
        if (v < 0) { return 0; }
        int cap = LearnSite.Common.GaugeConfig.BonusCap;
        return v > cap ? cap : v;
    }

    private static string Cut(string s, int n)
    {
        if (string.IsNullOrEmpty(s)) { return ""; }
        string v = s.Trim();
        return v.Length <= n ? v : v.Substring(0, n) + "…";
    }

    /// <summary>「六年级上」这类显示名（年级 1~6，学期 1=上 / 2=下）—— 只给曲线说明文字用</summary>
    private static string GradeTermLabel(int grade, int term)
    {
        string[] cn = new string[] { "", "一", "二", "三", "四", "五", "六" };
        string g = (grade >= 1 && grade <= 6)
            ? cn[grade] + "年级"
            : (grade > 0 ? grade.ToString() + "年级" : "");
        string t = term == 2 ? "下" : (term == 1 ? "上" : "");
        return g + t;
    }

    private static string H(string s)
    {
        if (string.IsNullOrEmpty(s)) { return ""; }
        return s.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");
    }

    /// <summary>HTML 属性值转义（title 里会带条目原文，可能含引号，所以比 H 多转一个 &quot;）</summary>
    private static string A(string s)
    {
        return H(s).Replace("\"", "&quot;");
    }

    /// <summary>自评分数方块（v43）的悬停提示：「维度 · 条目 — 档位」</summary>
    private static string ScTip(LearnSite.BLL.GaugePick p)
    {
        System.Text.StringBuilder t = new System.Text.StringBuilder();
        if (p.Dim != null && p.Dim.Length > 0) { t.Append(p.Dim).Append(" · "); }
        t.Append(p.Item);
        t.Append(" — ").Append(LearnSite.Common.GaugeItems.LevelLabel(p.Level));
        return t.ToString();
    }

    private static string Empty(string title, string sub)
    {
        return "<div class=\"gm-card\"><h2>" + H(title) + "</h2><p class=\"desc\">"
            + H(sub) + "</p><div class=\"gm-empty\">想看看别的？回到 <a href=\"myinfo.aspx\">我的学案</a> 再挑一个。</div></div>";
    }
}
