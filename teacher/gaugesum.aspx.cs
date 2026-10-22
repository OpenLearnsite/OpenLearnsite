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
/// 教师端 · 课堂评价「学案汇总」。
///
/// 看的是「这一节课上得怎么样」：
///   ① 环节一览 —— 每个环节开了哪些评价、班级均分、作品交了几件；整行可点展开量规与均分
///   ② 学生明细 —— 每生一行（各环节色阶 + 本课总评 + 师评差），点行展开该生逐项档位
///
/// 计分与取数全部复用 GaugeScore / GaugeConfig / GaugeCidReport（与 gaugeterm 同一份），
/// 本页只负责"把数摆出来"，不含任何自己的折算。
///
/// ⚠️ 本页为了"展开后能看到逐项档位与作品互评票数"，额外做了两个**只读**查询
/// （见 <see cref="LoadExtra"/>）：
///     GaugeFeedback.Fselect（自评逐项，解析一律走 GaugeItems）
///     Works.Wvote / Wfscore（作品互评票数与均分）
/// 这两项都**不进任何计分口径** —— GaugeCidReport / GaugeScore / GaugeConfig 一行未改，
/// 其它页面（gaugeterm、学生端）完全不受影响。
/// </summary>
public partial class Teacher_gaugesum : System.Web.UI.Page
{
    private GaugeCidReport _rep;
    private DataTable _roster;
    private int _cid;
    private int _grade;
    private int _klass;

    /// <summary>自评逐项档位：环节Lid → 学号 → { 序号 → 档位 }（补查，见 LoadExtra）</summary>
    private Dictionary<int, Dictionary<string, Dictionary<int, int>>> _pick =
        new Dictionary<int, Dictionary<string, Dictionary<int, int>>>();

    /// <summary>作品补充：学号 → 环节Lid → { 最高师评等级, 互评票数, 票数加权互评分, 作品数 }</summary>
    private Dictionary<string, Dictionary<int, double[]>> _workMore =
        new Dictionary<string, Dictionary<int, double[]>>();

    /// <summary>环节Lid → 自评条目（顺序 = Fselect 的序号，一律走 GaugeItems 取，两端不许各写一份）</summary>
    private Dictionary<int, List<string>> _items = new Dictionary<int, List<string>>();

    /// <summary>本学案收到的组内互评条数（补查，只用于统计卡展示）</summary>
    private int _peerRows;

    /// <summary>
    /// 组内互评明细（Frole=1 且 Fwid 空/0）= 别人给某位学生的打分：
    /// 环节Lid → 被评学号 → { 档位之和, 档位个数, 评价人数 }（评价人数按 Fsid 去重）。
    ///
    /// ⚠️ 这里的「互评」只认整课评价里的**组内互评**。
    /// 作品互评（Works.Wvote/Wfscore，Fwid=Wid>0）是另一回事，只作热度，不进任何计分。
    /// </summary>
    private Dictionary<int, Dictionary<string, double[]>> _peerGot =
        new Dictionary<int, Dictionary<string, double[]>>();

    /// <summary>
    /// 行为习惯的逐条记录（Signin 表 = 签到同源的「表现评价」）：
    /// 学号 → 明细（每条 = { 日期, 分值, 评语 }，最新在前）。
    /// 附加分里的 Sattitude 是这些记录的学期累计，展开时给老师看是哪几条。
    /// </summary>
    private Dictionary<string, List<string[]>> _att = new Dictionary<string, List<string[]>>();

    /// <summary>
    /// 学期级附加分的「明细实时汇总」：学号 → { 合计, 条数 }。
    /// 三张明细表各一份，口径与 Students.Spscore / Stxtform / Sattitude 完全一致
    /// （同年级 + 同学期）：
    ///   _disc   讨论      ← TopicReply.Rscore
    ///   _form   表单      ← TxtFormBack.Rscore
    ///   _attSum 行为习惯  ← Signin.Qattitude
    ///
    /// 为什么不直接用 Students 上那三个字段：它们是「学期成绩计算」批量回填的
    /// （见 App_Code/Dal/Students.cs 的几条 update ... from (select ... group by ...)），
    /// 那个动作没跑过时字段恒为 0 —— 学生会遇到「明明讨论过了，附加分里一分不加」。
    /// 明细表里有没有记录是事实，这里就按事实算。
    /// </summary>
    private Dictionary<string, double[]> _disc = new Dictionary<string, double[]>();
    private Dictionary<string, double[]> _form = new Dictionary<string, double[]>();
    private Dictionary<string, double[]> _attSum = new Dictionary<string, double[]>();

    // ══════════════ 生命周期 ══════════════

    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        GaugeConfig.EnsureKeys();

        if (!IsPostBack)
        {
            Master.Page.Title = LearnSite.Common.CookieHelp.SetMainPageTitle() + "学案评价汇总";
            BindGrade();

            // 本班正在上课（Room.Rset=1）→ 年级班级直接落到那个班，老师不用再手切。
            // 用户原话：「gaugesum.aspx打开的时候如果是上课中，那就直接显示上课的班级 不需要手动切换。」
            // 只在 !IsPostBack 时做一次：PostBack 之后下拉是本页的选择，不能被覆盖回去。
            // 落点优先级：URL 参数 → 正在上课 → 下拉第一项。
            // URL 参数是「学期汇总」页点学案名跳过来时带的，带上它才不会把班级重置掉。
            int qg = ToInt(Request.QueryString["grade"]);
            int qc = ToInt(Request.QueryString["class"]);
            // 兼容 start.aspx 的 wgrade/wclass/wcid（与 coursetotal.aspx 同一套参数名）
            if (qg <= 0) { qg = ToInt(Request.QueryString["wgrade"]); }
            if (qc <= 0) { qc = ToInt(Request.QueryString["wclass"]); }
            int qt = ToInt(Request.QueryString["term"]);
            if (qt == 1 || qt == 2) { DDLterm.SelectedValue = qt.ToString(); }
            else { DDLterm.SelectedValue = XmlHelp.GetIntTerm() == 2 ? "2" : "1"; }

            bool byUrl = false;
            if (qg > 0 && DDLgrade.Items.FindByValue(qg.ToString()) != null)
            {
                DDLgrade.SelectedValue = qg.ToString();
                BindClass();
                if (qc > 0 && DDLclass.Items.FindByValue(qc.ToString()) != null)
                {
                    DDLclass.SelectedValue = qc.ToString();
                    byUrl = true;
                }
            }

            if (!byUrl)
            {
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

            BindCid();
            ShowData();
        }
    }

    /// <summary>
    /// 该教师当前是否有班级正在上课（Room.Rset=1），命中就带回年级与班级。
    ///
    /// 一位老师同一时刻只会有一个班处于上课状态 —— Dal.Room 的 SetClass 会先
    /// <c>UPDATE Room SET Rset=0 WHERE Rhid=@Rhid</c> 再置新的那个，
    /// 所以 <see cref="LearnSite.BLL.Room.GetCurrentTeachingClass"/> 取第一行即可。
    /// 不这么做时，页面总是落在下拉的第一项（该校该年级的第一个班），
    /// 正在上课的老师每次进来都得手动切一次。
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
            return false;   // 查不到（老库缺 Rset 等）就当没在上课，落回原行为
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

    /// <summary>
    /// 学案下拉。候选 = teacher/course.aspx「我的学案」里的那一些
    /// （<see cref="CoursePick"/> 统一口径：本教师 / 本年级 / 本学期 / 未删除 / 未归档），
    /// 并按「这个班学过没有」分成「已学」「未学」两段 —— 不点进去就能看出进度。
    /// 支持 ?cid= 直接定位（gaugeterm 的学案名就是往这跳）。
    /// </summary>
    private void BindCid()
    {
        DDLcid.Items.Clear();

        int grade = ToInt(DDLgrade.SelectedValue);
        int term = ToInt(DDLterm.SelectedValue);
        int klass = ToInt(DDLclass.SelectedValue);
        if (grade <= 0) return;

        DataTable dt = CoursePick.List(TeacherHid(), grade, term, klass);

        int learned, unlearned;
        CoursePick.SplitCount(dt, out learned, out unlearned);

        if (learned > 0)
        {
            DDLcid.Items.Add(GroupItem("已学", learned));
            AddCidItems(dt, true);
        }
        if (unlearned > 0)
        {
            DDLcid.Items.Add(GroupItem("未学", unlearned));
            AddCidItems(dt, false);
        }

        string qcid = Request.QueryString["cid"];
        if (string.IsNullOrEmpty(qcid)) { qcid = Request.QueryString["wcid"]; }   // 兼容 start.aspx
        if (!string.IsNullOrEmpty(qcid) && DDLcid.Items.FindByValue(qcid) != null)
        {
            DDLcid.SelectedValue = qcid;
        }

        // 组标题的 value 是空串、且 disabled，绑完必须主动落到第一个真学案（优先「已学」那组）
        if (string.IsNullOrEmpty(DDLcid.SelectedValue))
        {
            for (int i = 0; i < DDLcid.Items.Count; i++)
            {
                if (!string.IsNullOrEmpty(DDLcid.Items[i].Value))
                {
                    DDLcid.SelectedIndex = i;
                    break;
                }
            }
        }
    }

    /// <summary>下拉里的分组标题（disabled，选不中）。</summary>
    private static ListItem GroupItem(string head, int n)
    {
        ListItem it = new ListItem(CoursePick.GroupTitle(head, n), "");
        it.Attributes.Add("disabled", "disabled");
        return it;
    }

    private void AddCidItems(DataTable dt, bool learned)
    {
        foreach (DataRow r in dt.Rows)
        {
            if (CoursePick.ToBool(r["Learned"]) != learned) { continue; }
            int cid = CoursePick.ToInt(r["Cid"]);
            if (cid <= 0) { continue; }
            DDLcid.Items.Add(new ListItem(CoursePick.ItemText(r), cid.ToString()));
        }
    }

    protected void DDLgrade_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindClass();
        BindCid();
        ShowData();
    }

    protected void Filter_Changed(object sender, EventArgs e)
    {
        // 班级变了要重算「已学」，学期变了要重取学案
        if (sender == DDLclass || sender == DDLterm)
        {
            BindCid();
        }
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
        LitUnits.Text = "";
        LitStudents.Text = "";
        LitStats.Text = "";
        LitDims.Text = "";
        _rep = null;
        _roster = null;
        _pick.Clear();
        _workMore.Clear();
        _items.Clear();
        _peerGot.Clear();
        _att.Clear();
        _disc.Clear();
        _form.Clear();
        _attSum.Clear();
        _peerRows = 0;

        _grade = ToInt(DDLgrade.SelectedValue);
        _klass = ToInt(DDLclass.SelectedValue);
        _cid = ToInt(DDLcid.SelectedValue);
        LitMeta.Text = MetaHtml(_cid, _grade, _klass, 0, 0);

        string box = "<div class=\"gs-empty-box\">";
        if (_grade <= 0 || _klass <= 0)
        {
            LitUnits.Text = box + "请选择年级与班级。</div>";
            return;
        }
        if (_cid <= 0)
        {
            LitUnits.Text = box + "本年级本学期还没有学案。<br />"
                + "请先到「我的学案」新建，或把已有的学案归到本学期。</div>";
            return;
        }

        // 这个班还没学过 → 直说，不摆一堆空表
        if (!CoursePick.IsLearned(_cid, _grade, _klass))
        {
            LitUnits.Text = box + "本班还没有在这个学案下产生学习或评价数据（未学）。<br />"
                + "可以从学案下拉的「已学」分组里挑一个。</div>";
            return;
        }

        _roster = GaugeReport.GetRoster(_grade, _klass);
        if (_roster.Rows.Count == 0)
        {
            LitUnits.Text = box + "该班级没有学生名单。</div>";
            return;
        }

        try
        {
            // 带上年级班级：学案可以跨班发布，不传的话作品与自评/互评会按「整个学案」汇总，
            // 46 人的班会显示出 9 个班合计的 276 件作品。口径见 GaugeCidReport.Load 的注释。
            _rep = GaugeCidReport.Load(_cid, _grade, _klass);
        }
        catch
        {
            LitUnits.Text = box + "该学案的评价数据读取失败。</div>";
            return;
        }

        // ⚠️ v39：判据从「有没有环节」放宽成「有没有任何计分来源」。
        //    只开了收集表的学案 UnitList **必然是 0 行** —— LoadUnits 只收「有评价意义」的行
        //    （Ltype=41 整课 / 配了 GaugeTask / 有作品 / 有讨论回复），普通环节不算。
        //    但这类学案已经能通过 qf 收集表参与计分 —— 原来这里直接 return，
        //    老师明明勾了「计入课堂评价」，gaugesum 却说「没有配置任何环节评价」，自相矛盾。
        bool anyScore = _rep.UnitList.Count > 0 || _rep.QfSlotCount > 0
                        || _rep.HasWork || _rep.SurveyBase > 0;
        if (!anyScore)
        {
            LitUnits.Text = box + "该学案还没有任何可计分的内容"
                + "（环节评价 / 整课评价 / 作品 / 收集表 / 测验，五类都没有）。<br />"
                + "请到学案编辑页给环节开启「学生自评」、添加整课评价，"
                + "或到「收集表管理」把某张表设为「计入课堂评价」。</div>";
            return;
        }

        LoadExtra();

        int whole = 0;
        foreach (GaugeUnitInfo u in _rep.UnitList)
        {
            if (u.IsWhole) { whole++; }
        }
        LitMeta.Text = MetaHtml(_cid, _grade, _klass, _rep.UnitList.Count, whole);

        LitStats.Text = BuildStats();
        LitUnits.Text = BuildUnits();
        LitStudents.Text = BuildStudents();
        LitDims.Text = BuildDims();
    }

    /// <summary>
    /// 只读补查 —— 只为「展开后看得到逐项档位 / 组内互评 / 附加分细目」，
    /// **不参与任何计分**，也不改共用数据层。
    /// </summary>
    private void LoadExtra()
    {
        // ① 自评逐项（Frole=0）+ 组内互评（Frole=1）
        //
        // 注意 where 里的 (Fwid is null or Fwid = 0)：
        // GaugeFeedback 里 Frole=1 的行有两种 —— 组内互评（Fwid 空/0）和作品互评（Fwid=Works.Wid>0）。
        // 本页的「互评」只认前者；作品互评另有 Works.Wvote/Wfscore 承载，只作热度。
        try
        {
            string sql = @"
select Flid, Frole, Fnum, Fsid, Fselect
from GaugeFeedback
where Fcid = @Cid
  and (Fwid is null or Fwid = 0)
  and Flid is not null and Flid > 0
  and Fnum is not null
  and Frole in (0,1)";
            SqlParameter[] ps = { new SqlParameter("@Cid", SqlDbType.Int) { Value = _cid } };
            DataTable dt = DbHelperSQL.Query(sql, ps).Tables[0];

            // 评价人去重用：lid|被评人 → 评价人 Sid 集合
            Dictionary<string, Dictionary<int, bool>> who = new Dictionary<string, Dictionary<int, bool>>();

            foreach (DataRow row in dt.Rows)
            {
                int role = GaugeCidReport.ToInt(row["Frole"]);
                int lid = GaugeCidReport.ToInt(row["Flid"]);
                if (_rep.FindUnit(lid) == null) { continue; }   // 环节已删 / 不属本学案
                string num = row["Fnum"] == DBNull.Value ? "" : row["Fnum"].ToString().Trim();
                if (num.Length == 0) { continue; }

                Dictionary<int, int> map = GaugeItems.ParseSelect(
                    row["Fselect"] == DBNull.Value ? "" : row["Fselect"].ToString());
                if (map.Count == 0) { continue; }

                if (role == 0)
                {
                    Dictionary<string, Dictionary<int, int>> byNum;
                    if (!_pick.TryGetValue(lid, out byNum))
                    {
                        byNum = new Dictionary<string, Dictionary<int, int>>();
                        _pick[lid] = byNum;
                    }
                    byNum[num] = map;
                    continue;
                }

                // ── 组内互评 ──
                _peerRows++;

                Dictionary<string, double[]> byStu;
                if (!_peerGot.TryGetValue(lid, out byStu))
                {
                    byStu = new Dictionary<string, double[]>();
                    _peerGot[lid] = byStu;
                }
                double[] arr;
                if (!byStu.TryGetValue(num, out arr))
                {
                    arr = new double[] { 0, 0, 0 };   // { 档位和, 档位个数, 评价人数 }
                    byStu[num] = arr;
                }
                foreach (KeyValuePair<int, int> kv in map)
                {
                    arr[0] += kv.Value;
                    arr[1] += 1;
                }

                string wkey = lid.ToString() + "|" + num;
                Dictionary<int, bool> set;
                if (!who.TryGetValue(wkey, out set))
                {
                    set = new Dictionary<int, bool>();
                    who[wkey] = set;
                }
                set[GaugeCidReport.ToInt(row["Fsid"])] = true;
                arr[2] = set.Count;
            }
        }
        catch
        {
            // 老库异常不阻塞页面：逐项档位 / 组内互评退化为不展示
        }

        // ② 作品互评票数与均分（Works.Wvote / Wfscore），按（学号,环节）聚合
        try
        {
            string sql2 = @"
select Wnum, Wlid, ISNULL(Wscore,0) as Wscore, ISNULL(Wvote,0) as Wvote,
       ISNULL(Wfscore,0) as Wfscore
from Works
where Wlid in (select Lid from ListMenu where Lcid = @Cid)";
            SqlParameter[] ps2 = { new SqlParameter("@Cid", SqlDbType.Int) { Value = _cid } };
            DataTable dt2 = DbHelperSQL.Query(sql2, ps2).Tables[0];

            foreach (DataRow row in dt2.Rows)
            {
                string num = row["Wnum"] == DBNull.Value ? "" : row["Wnum"].ToString().Trim();
                int lid = GaugeCidReport.ToInt(row["Wlid"]);
                if (num.Length == 0 || lid <= 0) { continue; }

                Dictionary<int, double[]> byLid;
                if (!_workMore.TryGetValue(num, out byLid))
                {
                    byLid = new Dictionary<int, double[]>();
                    _workMore[num] = byLid;
                }
                double[] arr;
                if (!byLid.TryGetValue(lid, out arr))
                {
                    arr = new double[] { 0, 0, 0, 0 };
                    byLid[lid] = arr;
                }
                int sc = GaugeCidReport.ToInt(row["Wscore"]);
                if (sc > arr[0]) { arr[0] = sc; }                       // 该环节最高师评等级
                int v = GaugeCidReport.ToInt(row["Wvote"]);
                arr[1] += v;                                            // 互评票数
                arr[2] += GaugeCidReport.ToDouble(row["Wfscore"]) * v;   // 按票数加权，便于求均分
                arr[3] += 1;                                            // 作品件数
            }
        }
        catch
        {
            // 老库缺 Wvote / Wfscore 列时静默跳过：作品互评退化为不展示
        }

        // ③ 行为习惯的逐条记录（Signin.Qattitude / Qnote，与「签到 · 表现评价」同源）。
        //    附加分里的行为习惯是学期累计值，这里把「到底是哪几条」摆出来给老师看。
        //
        //    ⚠️ 必须带 Qterm / Qgrade：Signin 是跨学期攒下来的签到流水，
        //    只按学号滤会把学生往年（甚至低年级）的记录也算进来
        //    —— 实测程致宇四年级那次扣的 -1，会串到五年级这一学期里。
        //    口径与 App_Code/Dal/Students.cs 回填 Sattitude 的那条 SQL 一致。
        try
        {
            const int ATT_MAX = 6;      // 每人最多留最近 6 条，页面不至于被刷屏

            string sql3 = @"
select Qnum, ISNULL(Qattitude,0) as Qattitude, Qnote, Qdate
from Signin
where Qnum in (select Snum from Students where Sgrade = @Grade and Sclass = @Class)
  and Qgrade = @Grade
  and Qterm = @Term
  and ISNULL(Qattitude,0) <> 0
order by Qnum, Qdate desc";
            SqlParameter[] ps3 = {
                new SqlParameter("@Grade", SqlDbType.Int) { Value = _grade },
                new SqlParameter("@Class", SqlDbType.Int) { Value = _klass },
                new SqlParameter("@Term", SqlDbType.Int) { Value = CurTerm() } };
            DataTable dt3 = DbHelperSQL.Query(sql3, ps3).Tables[0];

            foreach (DataRow row in dt3.Rows)
            {
                string num = row["Qnum"] == DBNull.Value ? "" : row["Qnum"].ToString().Trim();
                if (num.Length == 0) { continue; }

                // 合计要先累加，再判断「明细留不留」—— 截断只影响显示，不影响总分
                AddTo(_attSum, num, GaugeCidReport.ToDouble(row["Qattitude"]));

                List<string[]> list;
                if (!_att.TryGetValue(num, out list))
                {
                    list = new List<string[]>();
                    _att[num] = list;
                }
                if (list.Count >= ATT_MAX) { continue; }

                string date = "";
                if (row["Qdate"] != DBNull.Value)
                {
                    try { date = Convert.ToDateTime(row["Qdate"]).ToString("MM-dd"); }
                    catch { date = ""; }
                }
                string note = row["Qnote"] == DBNull.Value ? "" : row["Qnote"].ToString().Trim();
                list.Add(new string[] { date, note,
                    GaugeCidReport.ToDouble(row["Qattitude"]).ToString("0") });
            }
        }
        catch
        {
            // 老库缺 Qattitude / Qnote 列时静默跳过：行为习惯细目退化为不展示
        }

        // ④ 讨论分（TopicReply.Rscore）  ⑤ 表单分（TxtFormBack.Rscore）
        //    与 ③ 同属「学期累计」附加分。口径对齐 Dal/Students.cs 回填
        //    Spscore / Stxtform 的那两条 SQL：本班学生 + 本学案所在学期。
        _disc = LoadTermSum("TopicReply", "Rscore", "Rsnum");
        _form = LoadTermSum("TxtFormBack", "Rscore", "Rsnum");
    }

    /// <summary>
    /// 学期累计明细汇总：学号 → { 合计, 条数 }。
    /// 学号范围由 join Students 卡在本班，学期由 Rterm 卡住。
    /// 表/列不存在（老库）时返回空字典 —— 调用方会自动退回 Students 上的汇总字段。
    ///
    /// ⚠️ 这里的表名 / 列名是**代码里写死的常量**（本方法只在上面两处被调用），
    ///    不接受任何外部输入，所以直接拼串是安全的；别改成传用户数据的版本。
    /// </summary>
    private Dictionary<string, double[]> LoadTermSum(string table, string scoreCol, string numCol)
    {
        Dictionary<string, double[]> map = new Dictionary<string, double[]>();
        try
        {
            string sql = "select r." + numCol + " as num,"
                + " ISNULL(SUM(ISNULL(r." + scoreCol + ",0)),0) as sc, COUNT(*) as cnt"
                + " from " + table + " r"
                + " inner join Students s on s.Snum = r." + numCol
                + " where s.Sgrade = @Grade and s.Sclass = @Class and r.Rterm = @Term"
                + " group by r." + numCol;
            SqlParameter[] ps = {
                new SqlParameter("@Grade", SqlDbType.Int) { Value = _grade },
                new SqlParameter("@Class", SqlDbType.Int) { Value = _klass },
                new SqlParameter("@Term", SqlDbType.Int) { Value = CurTerm() } };
            DataTable dt = DbHelperSQL.Query(sql, ps).Tables[0];

            foreach (DataRow row in dt.Rows)
            {
                string num = row["num"] == DBNull.Value ? "" : row["num"].ToString().Trim();
                if (num.Length == 0) { continue; }
                map[num] = new double[] { GaugeCidReport.ToDouble(row["sc"]),
                                          GaugeCidReport.ToDouble(row["cnt"]) };
            }
        }
        catch
        {
            // 老库缺表 / 缺列 → 空字典，附加分退回 Students 上的汇总字段
        }
        return map;
    }

    /// <summary>当前筛选的学期（1 上 / 2 下）—— 与「学期成绩计算」用的是同一个口径</summary>
    private int CurTerm()
    {
        return ToInt(DDLterm.SelectedValue);
    }

    /// <summary>往 { 合计, 条数 } 里累加一条（附加分的几个明细汇总共用）</summary>
    private static void AddTo(Dictionary<string, double[]> map, string num, double v)
    {
        double[] arr;
        if (!map.TryGetValue(num, out arr))
        {
            arr = new double[] { 0, 0 };
            map[num] = arr;
        }
        arr[0] += v;
        arr[1] += 1;
    }

    // ══════════════ ① 环节一览 ══════════════

    private string BuildUnits()
    {
        int total = _roster.Rows.Count;
        StringBuilder sb = new StringBuilder();
        sb.Append("<table class=\"gs-tb\" id=\"gsUnits\"><thead><tr>");
        sb.Append("<th style=\"width:34px\">#</th>");
        sb.Append("<th>环节</th>");
        sb.Append("<th class=\"c\" style=\"width:88px\">类型</th>");
        sb.Append("<th class=\"c\" style=\"width:106px\"><span class=\"gs-role gs-r-self\"><i></i>自评</span></th>");
        sb.Append("<th class=\"c\" style=\"width:106px\"><span class=\"gs-role gs-r-peer\"><i></i>互评</span></th>");
        sb.Append("<th class=\"c\" style=\"width:106px\"><span class=\"gs-role gs-r-teach\"><i></i>师评</span></th>");
        sb.Append("<th class=\"c\" style=\"width:106px\">环节得分率</th>");
        sb.Append("<th class=\"c\" style=\"width:80px\">参与</th>");
        sb.Append("<th class=\"c\" style=\"width:76px\">等第</th>");
        sb.Append("</tr></thead><tbody>");

        double sSum = 0, pSum = 0, tSum = 0, uSum = 0;
        int sN = 0, pN = 0, tN = 0, uN = 0;

        // v49：环节与「数据收集表」按 ListMenu.Lsort **混排**。
        //   原来收集表一律缀在所有环节之后，位置看不出来（六6班实际顺序是
        //   ①流程图 ②程序实现 ③枚举法的实现(收集表) ④变式挑战 ⑤本课评价）。
        //   现在按 Sort 归位；没挂到任何环节（Sort=0）的表仍排最后。
        //
        //   ⚠️ 收集表仍然**不进「本课总评（按环节平均）」**：sSum/uSum 那几个累加器只收环节，
        //      收集表只单独成行展示，避免"同一份分被算两遍"。
        //   ⚠️ QfSlots 为空（老学案）⇒ 只走环节分支，与改造前逐位一致。
        int rowNo = 0;
        int ui = 0;
        int qi = 0;
        while (ui < _rep.UnitList.Count || qi < _rep.QfSlots.Count)
        {
            bool takeUnit;
            if (ui >= _rep.UnitList.Count) { takeUnit = false; }
            else if (qi >= _rep.QfSlots.Count) { takeUnit = true; }
            else
            {
                int qs = _rep.QfSlots[qi].Sort;
                takeUnit = (qs <= 0) || _rep.UnitList[ui].Sort <= qs;
            }

            if (takeUnit)
            {
                GaugeUnitInfo u = _rep.UnitList[ui];
                ui++;
                rowNo++;
                double? selfR = u.Tself ? UnitAvg(_rep.Self, u.Lid) : null;
                double? peerR = u.Tpeer ? UnitAvg(_rep.Peer, u.Lid) : null;
                double? teachR = TeacherRate(u.Lid);
                double? unitR = AvgOf(selfR, peerR, teachR);
                int filled = Filled(u);

                string rid = "gsu" + u.Lid.ToString();
                sb.Append("<tr class=\"gs-xr\" data-t=\"").Append(rid).Append("\">");
                sb.Append("<td class=\"gs-snum\">").Append(rowNo).Append("</td>");
                sb.Append("<td class=\"gs-name\">").Append(H(u.DisplayName)).Append("</td>");
                sb.Append("<td class=\"c\">").Append(TypeTag(u)).Append("</td>");
                sb.Append("<td class=\"c\">").Append(SubCell(u.Tself, selfR)).Append("</td>");
                sb.Append("<td class=\"c\">").Append(PeerCell(u.Tpeer, peerR)).Append("</td>");
                // 整课评价没有配作品，师评列不适用，显示 /
                sb.Append("<td class=\"c\">").Append(u.IsWhole ? SlashCell() : PlainCell(teachR)).Append("</td>");
                sb.Append("<td class=\"c\">").Append(UnitCell(unitR)).Append("</td>");
                sb.Append("<td class=\"c gs-snum\">").Append(filled).Append("/").Append(total).Append("</td>");
                sb.Append("<td class=\"c\">").Append(
                    GradeTag(unitR.HasValue ? GaugeConfig.GradeOf(unitR.Value) : "")).Append("</td>");
                sb.Append("</tr>");

                sb.Append("<tr class=\"gs-xd\" id=\"").Append(rid).Append("\" style=\"display:none\">");
                sb.Append("<td colspan=\"9\">").Append(BuildUnitDetail(u, total)).Append("</td></tr>");

                if (selfR.HasValue) { sSum += selfR.Value; sN++; }
                if (peerR.HasValue) { pSum += peerR.Value; pN++; }
                if (teachR.HasValue) { tSum += teachR.Value; tN++; }
                if (unitR.HasValue) { uSum += unitR.Value; uN++; }
            }
            else
            {
                // ── 收集表（qf）行（v36 起有，v49 起归位 + 分数进「师评」列）──
                //   一张表 = 一件作品 ⇒ 它的分数就是这一行的「师评」，
                //   按用户要求写成「平均 8.4/12 70%」（分数 / 满分 · 折算率）。
                QfSlot q = _rep.QfSlots[qi];
                qi++;
                rowNo++;
                double? qAvg = QfUnitAvg(q.Qid);
                int qFilled = QfFilled(q.Qid);
                string rid = "gsq" + q.Qid.ToString();

                sb.Append("<tr class=\"gs-xr\" data-t=\"").Append(rid).Append("\">");
                sb.Append("<td class=\"gs-snum\">").Append(rowNo).Append("</td>");
                sb.Append("<td class=\"gs-name\">")
                  .Append(H(string.IsNullOrEmpty(q.Title) ? "数据收集表" : q.Title))
                  .Append("<span class=\"gs-actsub\">数据收集表 · 满分 ").Append(q.Full).Append(" 分</span></td>");
                sb.Append("<td class=\"c\"><span class=\"gs-mtag qf\">收集表</span></td>");
                // 收集表没有自评/互评，两列都显示 /
                sb.Append("<td class=\"c\">").Append(SlashCell()).Append("</td>");
                sb.Append("<td class=\"c\">").Append(SlashCell()).Append("</td>");
                sb.Append("<td class=\"c\">").Append(AvgScoreCell(qAvg, q.Full)).Append("</td>");
                sb.Append("<td class=\"c\">").Append(UnitCell(qAvg)).Append("</td>");
                sb.Append("<td class=\"c gs-snum\">").Append(qFilled).Append("/").Append(total).Append("</td>");
                sb.Append("<td class=\"c\">").Append(
                    GradeTag(qAvg.HasValue ? GaugeConfig.GradeOf(qAvg.Value) : "")).Append("</td>");
                sb.Append("</tr>");

                sb.Append("<tr class=\"gs-xd\" id=\"").Append(rid).Append("\" style=\"display:none\">");
                sb.Append("<td colspan=\"9\">").Append(BuildQfDetail(q, total)).Append("</td></tr>");
            }
        }

        // 合计行：各主体「按环节平均」
        sb.Append("<tr class=\"gs-sum gs-last\">");
        sb.Append("<td></td><td>本课总评（按环节平均）</td><td class=\"c\">—</td>");
        sb.Append("<td class=\"c\">").Append(sN > 0 ? (sSum / sN).ToString("0.0") + "%" : "—").Append("</td>");
        sb.Append("<td class=\"c\">").Append(pN > 0 ? (pSum / pN).ToString("0.0") + "%" : "—").Append("</td>");
        sb.Append("<td class=\"c\">").Append(tN > 0 ? (tSum / tN).ToString("0.0") + "%" : "—").Append("</td>");
        sb.Append("<td class=\"c\"><span class=\"gs-cv ").Append(Heat(uN > 0 ? (double?)(uSum / uN) : null))
          .Append("\" style=\"font-size:13px\"><b>")
          .Append(uN > 0 ? (uSum / uN).ToString("0.0") + "%" : "—").Append("</b></span></td>");
        sb.Append("<td class=\"c\">—</td>");
        sb.Append("<td class=\"c\">").Append(
            GradeTag(uN > 0 ? GaugeConfig.GradeOf(uSum / uN) : "")).Append("</td>");
        sb.Append("</tr>");

        sb.Append("</tbody></table>");
        return sb.ToString();
    }

    /// <summary>环节展开区：该环节的量规条目 + 班级均分 + 作品提交/师评等级/作品互评 + 去批改</summary>
    private string BuildUnitDetail(GaugeUnitInfo u, int total)
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("<div class=\"gs-xin\">");

        List<string> items = ItemsOf(u);
        sb.Append("<div class=\"gs-rule-ttl\">本环节评价量规");
        if (u.TselfGid > 0)
        {
            sb.Append("<span class=\"gs-badge2\">引用量规库（第 ").Append(u.TselfGid).Append(" 组）</span>");
        }
        else
        {
            sb.Append("<span class=\"gs-badge2\">环节自定义条目</span>");
        }
        sb.Append("<span class=\"hint\">条目 + 班级均分（哪一条全班最弱，一眼看出来）</span></div>");

        int weakest = -1;
        double weakestV = 999;
        if (items.Count == 0)
        {
            sb.Append("<div class=\"gs-empty\">该环节没有可展示的自评条目（既没引用量规，也没写自定义条目）。</div>");
        }
        else
        {
            for (int i = 0; i < items.Count; i++)
            {
                double? avg = ItemAvg(u.Lid, i + 1);
                sb.Append("<div class=\"gs-ritem\"><span class=\"ix\">").Append(Circle(i + 1)).Append("</span>");
                sb.Append("<span class=\"txt\">").Append(H(items[i])).Append("</span>");
                if (avg.HasValue)
                {
                    sb.Append("<span class=\"gs-mbar\"><i class=\"")
                      .Append(avg.Value < 80 ? "low" : "").Append("\" style=\"width:")
                      .Append(avg.Value.ToString("0")).Append("%\"></i></span>");
                    sb.Append("<span class=\"avg\">").Append(avg.Value.ToString("0")).Append("%</span>");
                    if (avg.Value < weakestV) { weakestV = avg.Value; weakest = i; }
                }
                else
                {
                    sb.Append("<span class=\"gs-mbar\"></span><span class=\"avg gs-empty\">—</span>");
                }
                sb.Append("</div>");
            }
        }

        // ── 作品 / 师评等级 / 作品互评 / 去批改 ──
        int workTotal = 0, workChecked = 0;
        // v49：档位从 7 扩到 8 —— 把「已评 0 分」和「未评」拆成两档。
        //   原来 GradeIndex(0) 一律返回「未评」，六6班实测 10 件被老师「一键已评」置 0 的作品
        //   全被算成未评，分布对不上「作品提交 26」。
        int[] dist = new int[8];
        int votes = 0;
        double fScoreWeighted = 0;

        foreach (DataRow row in _rep.WorksRaw.Rows)
        {
            if (GaugeCidReport.ToInt(row["Wlid"]) != u.Lid) { continue; }
            workTotal++;
            int sc = GaugeCidReport.ToInt(row["Wscore"]);
            bool wck = GaugeCidReport.ToBool(row["Wcheck"]);
            if (wck || sc > 0) { workChecked++; }
            dist[WorkGradeIndex(sc, wck)]++;
        }
        foreach (KeyValuePair<string, Dictionary<int, double[]>> kv in _workMore)
        {
            double[] arr;
            if (kv.Value.TryGetValue(u.Lid, out arr))
            {
                votes += (int)arr[1];
                fScoreWeighted += arr[2];
            }
        }

        sb.Append("<div class=\"gs-worksum\">");
        if (workTotal > 0)
        {
            sb.Append("<span>作品提交：<b>").Append(workTotal).Append(" / ").Append(total).Append("</b></span>");
            sb.Append("<span>已评：<b>").Append(workChecked).Append("</b> 件</span>");
            sb.Append("<span>师评等级：");
            string[] names = new string[] { "G", "A", "B", "C", "D", "E", "0 分", "未评" };
            bool any = false;
            for (int i = 0; i < names.Length; i++)
            {
                if (dist[i] == 0) { continue; }
                // 0 分给红、未评给灰 —— 这两个不是一回事，颜色必须分开
                string st = i == 6 ? " style=\"background:#fee2e2;color:#b91c1c\""
                          : (i == 7 ? " style=\"background:#f1f5f9;color:#64748b\"" : "");
                sb.Append("<span class=\"gs-gchip\"").Append(st)
                  .Append(">").Append(names[i]).Append(" ").Append(dist[i]).Append("</span>");
                any = true;
            }
            if (!any) { sb.Append("<span class=\"gs-empty\">无</span>"); }
            sb.Append("</span>");

            // 组内互评：本环节全班收到的平均档位 —— 就是「互评」那一列的明细。
            double pSum = 0, pN = 0;
            int pWho = 0;
            foreach (DataRow stu in _roster.Rows)
            {
                double[] got = PeerGotOf(u.Lid, Snum(stu));
                if (got == null || got[1] <= 0) { continue; }
                pSum += got[0];
                pN += got[1];
                if ((int)got[2] > pWho) { pWho = (int)got[2]; }
            }
            if (pN > 0)
            {
                sb.Append("<span>组内互评：均分 <b>")
                  .Append((pSum / pN).ToString("0.0")).Append(" / ")
                  .Append(GaugeItems.LevelMax).Append("</b> · 最多 <b>")
                  .Append(pWho).Append("</b> 人参与</span>");
            }
            else
            {
                sb.Append("<span class=\"gs-empty\">组内互评：还没收到</span>");
            }

            // 作品投票（Works.Wvote / Wfscore）：只作热度，明确标注不进计分
            if (votes > 0)
            {
                sb.Append("<span class=\"gs-dtq\">作品投票：均分 <b>")
                  .Append((fScoreWeighted / votes).ToString("0.0")).Append(" / ")
                  .Append(GaugeItems.LevelMax).Append("</b> · <b>")
                  .Append(votes).Append("</b> 票（仅热度，不计分）</span>");
            }
        }
        else
        {
            sb.Append("<span class=\"gs-empty\">本环节没有配作品（师评等级、作品互评不适用）</span>");
        }

        if (weakest >= 0)
        {
            sb.Append("<span class=\"gs-warnline\">").Append(Circle(weakest + 1))
              .Append(" 仅 ").Append(weakestV.ToString("0")).Append("%，全班最弱 → 下节课建议复习这一条</span>");
        }
        sb.Append("<span style=\"flex:1\"></span>");
        if (workTotal > 0)
        {
            // 带上 class —— 不传的话 workcheck 只会按 grade 绑定班级下拉、默认落在该年级第一个班，
            // 老师还得自己再切一次。用户原话：「环节一览里面 批改作业跳转到班级而不是年级」。
            sb.Append("<a class=\"gs-exbtn\" target=\"_blank\" href=\"")
              .Append(A(ResolveUrl("~/teacher/workcheck.aspx")))
              .Append("?grade=").Append(_grade).Append("&amp;class=").Append(_klass)
              .Append("&amp;cid=").Append(_cid)
              .Append("\">去批改 ↪ 作品批改</a>");
        }
        sb.Append("</div>");

        sb.Append("</div>");
        return sb.ToString();
    }

    /// <summary>环节类型标签。样板里的「讨论/填表/流程图」是活动形态，本系统的 ListMenu.Ltype
    /// 没有中文映射表，所以这里如实显示「条目数 / 整课评价」。</summary>
    private static string TypeTag(GaugeUnitInfo u)
    {
        if (u.IsWhole)
        {
            return "<span class=\"gs-mtag whole\">整课评价</span>";
        }
        return "<span class=\"gs-mtag\">" + u.SelfItemCount + " 项</span>";
    }

    private static string SubCell(bool on, double? rate)
    {
        if (!on) { return "<span class=\"gs-empty\">未开启</span>"; }
        return Cell(rate);
    }

    /// <summary>互评列：未开启时显示 /（自评列仍显示「未开启」以区分）</summary>
    private static string PeerCell(bool on, double? rate)
    {
        if (!on) { return SlashCell(); }
        return Cell(rate);
    }

    private static string SlashCell()
    {
        return "<span class=\"gs-empty\">/</span>";
    }

    private static string PlainCell(double? rate)
    {
        if (!rate.HasValue) { return "<span class=\"gs-empty\">—</span>"; }
        return Cell(rate);
    }

    private static string UnitCell(double? rate)
    {
        if (!rate.HasValue) { return "<span class=\"gs-cv h0\">—</span>"; }
        return "<span class=\"gs-cv " + Heat(rate) + "\"><b>" + rate.Value.ToString("0") + "%</b></span>";
    }

    /// <summary>该环节的参与人数（自评 / 被评到的人里取大的那个）</summary>
    /// <summary>
    /// 「参与」列的分子（v50）：**有自评 ∪ 有组评 ∪ 交过作品** 的人数（去重）。
    ///
    /// 改造前只数自评/互评 —— 纯作品环节（没配自评/互评、只有师评等级）会显示成
    /// <c>0/47</c>，而那个环节实际交了 26 份，老师看着像"没人参与"。
    /// 现在把 <see cref="GaugeCidReport.WorksRaw"/> 里该环节的作品行也算进来。
    ///
    /// ⚠️ 用**并集**而不是「取最大值」：三种行为的人并不重合
    ///    （有人只交了作品没做自评），取最大值会少算。
    /// ⚠️ 0 分作品也算"交过"（WorksRaw 里 Wscore=0 的行照样是一份提交），
    ///    与「已评 0 分 ≠ 未交」同一口径。
    /// </summary>
    private int Filled(GaugeUnitInfo u)
    {
        HashSet<string> who = new HashSet<string>();
        if (u.Tself) { CollectFilled(_rep.Self, u.Lid, who); }
        if (u.Tpeer) { CollectFilled(_rep.Peer, u.Lid, who); }
        foreach (DataRow row in _rep.WorksRaw.Rows)
        {
            if (GaugeCidReport.ToInt(row["Wlid"]) != u.Lid) { continue; }
            string num = row["Wnum"] == DBNull.Value ? "" : row["Wnum"].ToString().Trim();
            if (num.Length > 0) { who.Add(num); }
        }
        return who.Count;
    }

    /// <summary>把「学号 → 环节 → 得分」这张表里在指定环节有记录的人倒进集合（Filled 用）</summary>
    private static void CollectFilled(Dictionary<string, Dictionary<int, double[]>> map, int lid, HashSet<string> who)
    {
        foreach (KeyValuePair<string, Dictionary<int, double[]>> kv in map)
        {
            if (kv.Value.ContainsKey(lid)) { who.Add(kv.Key); }
        }
    }

    // ══════════════ ② 学生明细 ══════════════

    /// <summary>
    /// 素养分布面板（v22）：全班各维度的平均达成率 + 雷达图 + 未归类条目提示。
    /// ⚠️ 空轴一律显示「数据不足」，**不画 0** —— 画 0 会被读成「这方面很差」，
    ///    事实是「没人评」。与 v15 作品列「没数据 ≠ 0 分」同一个原则。
    /// </summary>
    private string BuildDims()
    {
        List<string> axes = LearnSite.Common.GaugeDim.Axes();
        if (axes.Count < 3)
        {
            return "<div class=\"gr-empty\">当前只启用了 " + axes.Count
                + " 个素养维度，画不出雷达图。<br />到「课堂评价设置」里再勾几个（至少 3 个）。</div>";
        }

        System.Text.StringBuilder rows = new System.Text.StringBuilder();
        List<double?> cls = new List<double?>();
        int hasN = 0;
        for (int i = 0; i < axes.Count; i++)
        {
            double? v = _rep.ClassAxis(axes[i]);
            int sn = _rep.AxisSampleCount(axes[i]);
            cls.Add(v);
            if (v.HasValue) { hasN++; }

            string rate = v.HasValue
                ? v.Value.ToString("0.0") + "%"
                : "<span class=\"none\">数据不足</span>";
            string lv = v.HasValue
                ? (v.Value * 3.0 / 100.0).ToString("0.0")
                : "<span class=\"none\">—</span>";

            rows.Append("<tr><td>").Append(H(axes[i])).Append("</td>");
            rows.Append("<td class=\"n\">").Append(rate).Append("</td>");
            rows.Append("<td class=\"n\">").Append(sn > 0 ? sn.ToString() : "<span class=\"none\">—</span>").Append("</td>");
            rows.Append("<td class=\"n\">").Append(lv).Append("</td></tr>");
        }

        string svg = LearnSite.Common.GaugeRadar.Radar(axes, cls,
            LearnSite.Common.GaugeRadar.Pri, LearnSite.Common.GaugeRadar.PriFill);

        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        sb.Append("<div class=\"gs-dim\"><div>");
        sb.Append("<div class=\"gs-dimh\">各维度班级平均</div>");
        sb.Append("<table class=\"gs-dimt\"><thead><tr><th>维度</th>")
          .Append("<th style=\"width:86px\">达成率</th><th style=\"width:64px\">样本</th>")
          .Append("<th style=\"width:76px\">约合档位</th></tr></thead><tbody>");
        sb.Append(rows);
        sb.Append("</tbody></table>");
        sb.Append(UnclassifiedHtml());
        sb.Append("<div class=\"gs-dimnote\">");
        if (hasN == 0)
        {
            sb.Append("<b>目前还没有任何条目带上素养维度</b>，所以这张图是空的 —— "
                + "不是坏了，是数据还没攒起来。到「整课评价配置」给每条选一个维度、保存后即可生效。");
        }
        else
        {
            sb.Append("<b>全班平均</b>：先算出每个学生的维度分（自评与组评各自在该维度内取条目档位均值、再对两个来源取平均），"
                + "再对所有<b>有数据的</b>学生取平均。某维度只有一边有数据就用那一边，不当 0。");
        }
        sb.Append("</div>");
        sb.Append("</div>");
        sb.Append("<div class=\"gs-rbox\"><div class=\"gs-dimh\">全班素养雷达（")
          .Append(axes.Count.ToString()).Append(" 维度）</div>").Append(svg).Append("</div>");
        sb.Append("</div>");
        return sb.ToString();
    }

    /// <summary>未归类条目提示（不计入雷达，但不影响学生填写与计分）</summary>
    private string UnclassifiedHtml()
    {
        List<string> un = _rep.UnclassifiedItems();
        if (un.Count == 0)
        {
            return "<div class=\"gs-uni ok\"><b>本学案的条目都已标好素养维度。</b>"
                + "雷达图取的是全班平均，如果上面还有「数据不足」的维度，说明学生还没填到那些条目。</div>";
        }

        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        sb.Append("<div class=\"gs-uni\"><b>有 ").Append(un.Count)
          .Append(" 条条目没有素养维度</b>，不计入雷达图（<b>不影响学生填写与计分</b>）。")
          .Append("到「整课评价配置」或「量规项管理」里给它们选个维度即可。例如：");
        int show = un.Count > 3 ? 3 : un.Count;
        for (int i = 0; i < show; i++)
        {
            sb.Append("<br />· <code>").Append(H(DimCut(un[i], 42))).Append("</code>");
        }
        if (un.Count > show)
        {
            sb.Append("<br />· …还有 ").Append((un.Count - show).ToString()).Append(" 条");
        }
        sb.Append("</div>");
        return sb.ToString();
    }

    private static string DimCut(string s, int n)
    {
        if (string.IsNullOrEmpty(s)) { return string.Empty; }
        string v = s.Trim();
        return v.Length <= n ? v : v.Substring(0, n) + "…";
    }

    private string BuildStudents()
    {
        int cap = GaugeConfig.BonusCap;
        if (cap <= 0) { cap = 100; }

        // 表头颗粒度（v14 起；v49 调整）：
        //   # | 学号 | 姓名 | <每个真环节 + 每张计入作品的收集表，按学案顺序混排> |
        //   整课(自评) | 整课(组评) | 作品 | 测评 | 附加分 | 本课总评 | 等第 | 师评差
        //
        // ⚠️ 「整课」那行**不再混在环节列里**。它单独拆成「整课(自评)」「整课(组评)」两列 ——
        //    整课评价是 GUI 上独立的一页（student/gauge.aspx），不是环节，混在环节列里刻度就乱了。
        //
        // ⚠️ v49：「收集表」**不再单独占一列**（用户要求「按学案正常的顺序显示」）——
        //    它现在按 ListMenu.Lsort 插回环节列里，就在它本来的位置（六6班：枚举法的实现 排第 3）。
        //    「作品」列仍是作品件 + 收集表的**全部件**平均，口径没动。
        //
        // ⚠️ 「整课(自评)」「整课(组评)」「作品」「测评」四列**都是纯展示列**，不改任何计分：
        //    本课总评仍走 _rep.Calc()（内部带「整课优先」），这几列只把明细摆出来给老师看。
        //    用户原话：「这个是显示给我看的，不影响四主体加权。也不影响展开细节。」
        List<GaugeUnitInfo> ledger = new List<GaugeUnitInfo>();
        GaugeUnitInfo whole = _rep.FindWholeUnit();
        foreach (GaugeUnitInfo u in _rep.UnitList)
        {
            if (!u.IsWhole) { ledger.Add(u); }
        }

        // 列 = 真环节 + 收集表，按 Sort 混排（与 ① 环节一览同一把尺；老学案 QfSlots 为空 ⇒ 只有环节列）
        List<object> cols = new List<object>();
        {
            int ci = 0, cq = 0;
            while (ci < ledger.Count || cq < _rep.QfSlots.Count)
            {
                bool takeUnit;
                if (ci >= ledger.Count) { takeUnit = false; }
                else if (cq >= _rep.QfSlots.Count) { takeUnit = true; }
                else
                {
                    int qs = _rep.QfSlots[cq].Sort;
                    takeUnit = (qs <= 0) || ledger[ci].Sort <= qs;
                }
                if (takeUnit) { cols.Add(ledger[ci]); ci++; }
                else { cols.Add(_rep.QfSlots[cq]); cq++; }
            }
        }

        // 固定列 = 11：# / 学号 / 姓名 / 整课自评 / 整课组评 / 作品 / 测评 / 附加分 / 总评 / 等第 / 师评差
        // （展开行的 colspan 要盖住整行，数错一格表格就会错位 —— # 那一列也算）
        int fixCols = 11;
        int colspan = cols.Count + fixCols;

        StringBuilder sb = new StringBuilder();
        sb.Append("<table class=\"gs-tb\" id=\"gsStudents\"><thead><tr>");
        sb.Append("<th style=\"width:34px\">#</th>");
        sb.Append("<th style=\"width:78px\">学号</th>");
        sb.Append("<th style=\"width:88px\">姓名</th>");
        foreach (object o in cols)
        {
            GaugeUnitInfo cu = o as GaugeUnitInfo;
            if (cu != null)
            {
                sb.Append("<th class=\"c\" title=\"").Append(A(cu.DisplayName)).Append("\">")
                  .Append(H(ShortName(cu))).Append("</th>");
            }
            else
            {
                QfSlot cq2 = (QfSlot)o;
                string qn = string.IsNullOrEmpty(cq2.Title) ? "数据收集表" : cq2.Title;
                sb.Append("<th class=\"c\" title=\"").Append(A(qn + "（数据收集表 · 满分 " + cq2.Full
                    + " 分 · 一张表算一件作品）")).Append("\">")
                  .Append(H(ShortNameText(qn, "收集表"))).Append("</th>");
            }
        }

        sb.Append("<th class=\"c\" style=\"width:92px\" title=\"本课评价（student/gauge.aspx）那一次的自评得分率。纯展示，不影响本课总评。\">整课(自评)</th>");
        sb.Append("<th class=\"c\" style=\"width:92px\" title=\"同组同学给该生打的整课组内互评平均得分率。纯展示，不影响本课总评。\">整课(组评)</th>");
        sb.Append("<th class=\"c\" style=\"width:84px\" title=\"该生在本学案所有已评作品（作品环节 + 收集表）折算率的平均；多件取均分。一件都没评显示「—」。\">作品</th>");
        sb.Append("<th class=\"c\" style=\"width:76px\" title=\"该学案测验（Problems）的得分率。本学案没设测验时显示「—」。\">测评</th>");
        sb.Append("<th class=\"c\" style=\"width:88px\">附加分</th>");
        sb.Append("<th class=\"c\" style=\"width:98px\">本课总评</th>");
        sb.Append("<th class=\"c\" style=\"width:80px\">等第</th>");
        sb.Append("<th class=\"c\" style=\"width:90px\">师评差</th>");
        sb.Append("</tr></thead><tbody>");

        double sumTotal = 0; int cntTotal = 0;
        int idx = 0;

        foreach (DataRow stu in _roster.Rows)
        {
            idx++;
            string num = Snum(stu);
            string name = stu["Sname"] == DBNull.Value ? "" : stu["Sname"].ToString().Trim();

            double[] parts = BonusParts(num, stu);
            double bonus = SumOf(parts);

            GaugeResult res = _rep.Calc(num);
            double? total = null;
            string grade = "";
            string tip = "该生在本学案没有可参与计分的评价数据。";
            if (res.HasData)
            {
                // 合计 = 评价分 + 附加分（学案级 + 学期级），截断到上限
                double v = res.Score.Value + bonus;
                if (v > cap) { v = cap; }
                if (v < 0) { v = 0; }
                total = v;
                grade = GaugeConfig.GradeOf(v);
                tip = string.Join("\n", res.Steps.ToArray()) + "\n附加分 = " + Signed(bonus)
                    + "（" + BonusText(parts) + "）";
            }

            double? selfR = _rep.SubjectRate(_rep.Self, num, true);
            // 用「参与计分」的作品率（已评均分 / 交了没批=默认分 / 没交=0 / 学案没作业=无），
            // 这样「作品」列与「师评差」都能和「本课总评」的算式对上。
            double? workR = _rep.WorkRateEff(num);
            // v49：不再单算「收集表」列的率 —— 收集表已经是上面 cols 里的一列（按学案顺序），
            //   本行的作品率 workR 仍然是「作品件 + 收集表」的全部件平均，口径没变。
            double? selfWholeR = WholeRate(_rep.Self, num);
            double? peerWholeR = WholeRate(_rep.Peer, num);
            double? surveyR = _rep.SurveyRate(num);

            string rid = "gss" + idx.ToString();
            sb.Append("<tr class=\"gs-xr\" data-t=\"").Append(rid).Append("\">");
            sb.Append("<td class=\"gs-snum\">").Append(idx).Append("</td>");
            sb.Append("<td class=\"gs-snum\">").Append(H(num)).Append("</td>");
            sb.Append("<td class=\"gs-name\">").Append(H(name)).Append("</td>");
            // v49：列 = 环节 + 收集表（同一顺序）。作品环节不再一律「—」——
            //   自评优先，没有自评就看作品分（8/12 67%）；0 分照显，已交未评给「未评 · 70%」标签。
            foreach (object o in cols)
            {
                GaugeUnitInfo cu = o as GaugeUnitInfo;
                if (cu != null)
                {
                    double? r = _rep.UnitSubjectRate(_rep.Self, num, cu.Lid);
                    if (!r.HasValue && cu.Tpeer)
                    {
                        r = _rep.UnitSubjectRate(_rep.Peer, num, cu.Lid);
                    }
                    if (!r.HasValue && HasWork(cu.Lid))
                    {
                        double[] w = WorkOf(num, cu.Lid);
                        int wsc = w == null ? 0 : (int)w[0];
                        bool wck = w != null && w[1] > 0;
                        sb.Append("<td class=\"c\">")
                          .Append(ScoreCell12(wsc, wck, w != null))
                          .Append("</td>");
                    }
                    else
                    {
                        sb.Append("<td class=\"c\">").Append(Mini(r, GaugeItems.LevelMax)).Append("</td>");
                    }
                }
                else
                {
                    sb.Append("<td class=\"c\">").Append(QfCellOf(num, (QfSlot)o)).Append("</td>");
                }
            }
            sb.Append("<td class=\"c\">").Append(WholeCell(selfWholeR, whole, "自评")).Append("</td>");
            sb.Append("<td class=\"c\">").Append(WholeCell(peerWholeR, whole, "组评")).Append("</td>");
            sb.Append("<td class=\"c\" title=\"").Append(A(WorkTip(num))).Append("\">")
              .Append(Cell(workR)).Append("</td>");
            sb.Append("<td class=\"c\" title=\"").Append(A(SurveyTip(surveyR))).Append("\">")
              .Append(Cell(surveyR)).Append("</td>");
            sb.Append("<td class=\"c\" title=\"").Append(A(BonusText(parts)))
              .Append("\">").Append(BonusCell(bonus)).Append("</td>");
            sb.Append("<td class=\"c\" title=\"").Append(A(Tip(tip))).Append("\">");
            if (total.HasValue)
            {
                sb.Append("<span class=\"gs-cv ").Append(Heat(total)).Append("\"><b>")
                  .Append(total.Value.ToString("0.0")).Append("%</b></span>");
            }
            else
            {
                sb.Append("<span class=\"gs-cv h0\">数据不足</span>");
            }
            sb.Append("</td>");
            sb.Append("<td class=\"c\">").Append(GradeTag(grade)).Append("</td>");
            sb.Append("<td class=\"c gs-snum\">").Append(DiffCell(selfR, workR)).Append("</td>");
            sb.Append("</tr>");

            sb.Append("<tr class=\"gs-xd\" id=\"").Append(rid).Append("\" style=\"display:none\">");
            sb.Append("<td colspan=\"").Append(colspan).Append("\">")
              .Append(BuildStudentDetail(num, name, parts)).Append("</td></tr>");

            if (total.HasValue) { sumTotal += total.Value; cntTotal++; }
        }

        // 班级平均行
        sb.Append("<tr class=\"gs-sum gs-last\">");
        sb.Append("<td></td><td></td><td>班级平均</td>");
        for (int i = 0; i < cols.Count; i++) { sb.Append("<td></td>"); }
        // v49：整课(自评) / 整课(组评) / 作品 / 测评 四列给班里平均值（收集表已并入上面的列）
        sb.Append("<td class=\"c\">").Append(AvgCell(WholeAvg(_rep.Self))).Append("</td>");
        sb.Append("<td class=\"c\">").Append(AvgCell(WholeAvg(_rep.Peer))).Append("</td>");
        sb.Append("<td class=\"c\">").Append(AvgCell(WorkAvg())).Append("</td>");
        sb.Append("<td class=\"c\">").Append(AvgCell(SurveyAvg())).Append("</td>");
        sb.Append("<td></td>");
        sb.Append("<td class=\"c\">").Append(cntTotal > 0 ? (sumTotal / cntTotal).ToString("0.0") + "%" : "—").Append("</td>");
        sb.Append("<td class=\"c\">")
          .Append(GradeTag(cntTotal > 0 ? GaugeConfig.GradeOf(sumTotal / cntTotal) : "")).Append("</td>");
        sb.Append("<td></td></tr>");

        sb.Append("</tbody></table>");
        return sb.ToString();
    }

    /// <summary>一位学生的展开区：逐环节「自评逐项档位 + 组内互评 + 师评」+ 附加分细目</summary>
    private string BuildStudentDetail(string num, string name, double[] parts)
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("<div class=\"gs-dwrap\">");
        sb.Append("<div class=\"dh\">").Append(H(name)).Append(" · ").Append(H(num))
          .Append(" · 每一环节的详细打分</div>");
        sb.Append("<table class=\"gs-dtbl\"><thead><tr>");
        sb.Append("<th style=\"width:32px\">#</th>");
        sb.Append("<th style=\"width:226px\">环节</th>");
        sb.Append("<th>自评逐项（按该环节量规条目顺序）</th>");
        sb.Append("<th style=\"width:176px\">组内互评（同学给 TA 的）</th>");
        sb.Append("<th style=\"width:214px\">师评 / 作品分</th>");
        sb.Append("</tr></thead><tbody>");

        // v49：收集表也在这张表里占一行，按学案顺序（ListMenu.Lsort）与环节混排 ——
        //   用户原话：「数据收集表（计入作品）就不要单独列了，就按学案正常的顺序显示」。
        int idx = 0;
        int di = 0;
        int dq = 0;
        while (di < _rep.UnitList.Count || dq < _rep.QfSlots.Count)
        {
            bool takeUnit;
            if (di >= _rep.UnitList.Count) { takeUnit = false; }
            else if (dq >= _rep.QfSlots.Count) { takeUnit = true; }
            else
            {
                int qs = _rep.QfSlots[dq].Sort;
                takeUnit = (qs <= 0) || _rep.UnitList[di].Sort <= qs;
            }
            if (!takeUnit)
            {
                QfSlot dqf = _rep.QfSlots[dq];
                dq++;
                idx++;
                string dqn = string.IsNullOrEmpty(dqf.Title) ? "数据收集表" : dqf.Title;
                sb.Append("<tr><td class=\"ai\">").Append(idx).Append("</td>");
                sb.Append("<td><span class=\"gs-actname\">").Append(H(ShortNameText(dqn, "收集表")))
                  .Append("</span><span class=\"gs-actsub\">数据收集表 · 满分 ").Append(dqf.Full)
                  .Append(" 分 · 一张表算一件作品</span></td>");
                sb.Append("<td><span class=\"gs-empty\">收集表没有逐条自评</span></td>");
                sb.Append("<td><span class=\"gs-empty\">收集表不进组内互评</span></td>");
                sb.Append("<td>").Append(QfCellOf(num, dqf)).Append("</td>");
                sb.Append("</tr>");
                continue;
            }
            GaugeUnitInfo u = _rep.UnitList[di];
            di++;
            idx++;
            sb.Append("<tr><td class=\"ai\">").Append(idx).Append("</td>");
            sb.Append("<td><span class=\"gs-actname\">").Append(H(ShortName(u)))
              .Append("</span><span class=\"gs-actsub\">").Append(H(u.DisplayName))
              .Append(" · ").Append(u.SelfItemCount).Append(" 项</span></td>");

            // 自评逐项
            Dictionary<int, int> mine = PickOf(u.Lid, num);
            if (mine == null || mine.Count == 0)
            {
                sb.Append("<td><span class=\"gs-empty\">")
                  .Append(u.Tself ? "未提交自评" : "本环节未开启自评").Append("</span></td>");
            }
            else
            {
                int sum = 0;
                sb.Append("<td><span class=\"gs-lvrow\">");
                for (int i = 1; i <= u.SelfItemCount; i++)
                {
                    int lv;
                    if (mine.TryGetValue(i, out lv) && lv >= 1 && lv <= GaugeItems.LevelMax)
                    {
                        sb.Append("<i class=\"gs-lv ").Append(GaugeItems.LevelClass(lv)).Append("\">")
                          .Append(lv).Append("</i>");
                        sum += lv;
                    }
                    else
                    {
                        sb.Append("<i class=\"gs-lv xn\">—</i>");
                    }
                }
                // v14：这里原来显示「7 / 9」（原始分 / 满分），用户要求改显示百分数。
                //       分母仍是「条目数 × 3」，与 GaugeFeedback.Fscore 的折算满分同一份口径。
                int full = u.SelfItemCount * GaugeItems.LevelMax;
                sb.Append("<span class=\"gs-lvsum\">")
                  .Append(full > 0 ? (sum * 100.0 / full).ToString("0") + "%" : "—")
                  .Append("</span>")
                  .Append("<span class=\"gs-lvraw\">").Append(sum).Append(" / ").Append(full)
                  .Append("</span></span></td>");
            }

            // 组内互评（Frole=1）= 同学给这位同学打的，这才是本页说的「互评」。
            // 作品投票（Works.Wvote）是另一回事：只作热度、不进任何计分，缩成一行小字挂在下面。
            double[] peerGot = PeerGotOf(u.Lid, num);
            double[] more = WorkMore(num, u.Lid);
            int votes = more == null ? 0 : (int)more[1];

            sb.Append("<td>");
            if (peerGot != null && peerGot[1] > 0)
            {
                sb.Append("<span class=\"gs-dtq\">平均 <b>")
                  .Append((peerGot[0] / peerGot[1]).ToString("0.0")).Append(" / ")
                  .Append(GaugeItems.LevelMax).Append("</b> 档 · <b>")
                  .Append(((int)peerGot[2]).ToString()).Append("</b> 位同学评过</span>");
            }
            else
            {
                sb.Append("<span class=\"gs-empty\">")
                  .Append(u.Tpeer ? "还没收到组内互评" : "本环节未开启组内互评")
                  .Append("</span>");
            }
            if (votes > 0)
            {
                sb.Append("<div class=\"gs-dtsub\">作品投票 ")
                  .Append((more[2] / votes).ToString("0.0")).Append(" / ")
                  .Append(GaugeItems.LevelMax).Append(" · 收到 ")
                  .Append(votes).Append(" 票（仅热度，不计分）</div>");
            }
            sb.Append("</td>");

            // 师评 / 作品分（v49：合并成「8/12 67%」一栏）
            //   ⚠️ 原来判据是 `more[0] > 0`，0 分被当成「老师还没评」——
            //      六6班 10 件已评 0 分的作品在这里显示成"没评"，与事实相反。
            //      改用 WorkOf（带 Wcheck）分三态：已评（含 0 分）/ 已交未评（按 70%）/ 未交。
            if (HasWork(u.Lid))
            {
                double[] wk = WorkOf(num, u.Lid);
                int wsc = wk == null ? 0 : (int)wk[0];
                bool wck = wk != null && wk[1] > 0;
                sb.Append("<td>").Append(ScoreCell12(wsc, wck, wk != null)).Append("</td>");
            }
            else
            {
                sb.Append("<td><span class=\"gs-empty\">本环节不设作品</span></td>");
            }
            sb.Append("</tr>");
        }

        sb.Append("</tbody></table>");
        sb.Append("<div class=\"gs-lvlegend\">色块 = 该条目的档位分：")
          .Append("<b class=\"x3\">3</b> 完全做到 · <b class=\"x2\">2</b> 大部分做到 · <b class=\"x1\">1</b> 需要加油 · ")
          .Append("<i class=\"gs-lv xn\">—</i> 未填（不计入分母，也不默认成「需要加油」）。")
          .Append("自评满分 = 条目数 × 3。「组内互评」= 同组同学给 TA 打的平均档位，<b>不是作品投票</b>；")
          .Append("作品投票只作热度、不进计分。")
          .Append("「师评 / 作品分」两种写法（v50）：<b>作品</b>只写折算率 <b>80%</b>")
          .Append("（其 ").Append(GaugeConfig.WorkBase > 0 ? GaugeConfig.WorkBase : 10)
          .Append(" 分 = 100%，与「作品」列同一把尺；原始等级分在鼠标悬停里看）；")
          .Append("<b>收集表</b>写 <b>8/12 67%</b>（得分 / 该表满分，两个数同一把尺）。")
          .Append("<b>已评 0 分照显</b>（作品 0%，收集表 0/12 0%，都 ≠「未评」）；已交但老师还没评的按 <b>")
          .Append(GaugeCidReport.PendingWorkRate.ToString("0")).Append("%</b> 计入作品主体；没交显示「未交」。</div>");

        // v49：收集表的小节撤销 —— 它已经在上面那张表里按学案顺序占了行，
        //   再单独列一块就是同一份分说两遍。只留一行算式说明（老师要知道「作品」列怎么来的）。
        sb.Append(QfFormulaNote());
        sb.Append(BonusHtml(num, parts));
        sb.Append("</div>");
        return sb.ToString();
    }

    /// <summary>
    /// 作品列的算式说明（原 QfDetailHtml 的收尾那一段）。
    /// 收集表已经并入明细表，这里只解释「作品」列与「本课总评」里那份作品率是怎么平均出来的。
    /// 本学案没有 qf 计入 → 返回空串（老学案展开区逐位不变）。
    /// </summary>
    private string QfFormulaNote()
    {
        if (_rep.QfSlotCount <= 0) { return ""; }
        StringBuilder sb = new StringBuilder();
        sb.Append("<div class=\"gs-bonus-note\" style=\"margin-top:10px\">作品率算式：应交 <b>")
          .Append(_rep.WorkSlots).Append("</b> 件 = 作品环节 <b>").Append(_rep.WorkUnitSlots)
          .Append("</b> 件 + 收集表 <b>").Append(_rep.QfSlotCount)
          .Append("</b> 件（分母全班一致）；没交 / 没判分的表按 0 分参与平均，")
          .Append("已交未评的作品按 ").Append(GaugeCidReport.PendingWorkRate.ToString("0"))
          .Append("% 计入。结果就是上面「作品」列与本课总评的作品主体。</div>");
        return sb.ToString();
    }

    /// <summary>
    /// 附加分细目（展开区最下面那一块）：
    /// 左边五个分项的值，右边是行为习惯的逐条记录 —— 老师一眼看出这几分加在哪。
    /// </summary>
    private string BonusHtml(string num, double[] parts)
    {
        double sum = SumOf(parts);
        string key = num == null ? "" : num.Trim();

        StringBuilder sb = new StringBuilder();
        sb.Append("<div class=\"gs-bonus\">");
        sb.Append("<div class=\"gs-bonus-h\">附加分 <b class=\"")
          .Append(sum < 0 ? "dn" : "up").Append("\">").Append(Signed(sum))
          .Append("</b> —— 已并入本课总评</div>");

        sb.Append("<div class=\"gs-bonus-row\">");
        for (int i = 0; i < parts.Length; i++)
        {
            sb.Append("<span class=\"gs-bchip")
              .Append(parts[i] > 0 ? " up" : (parts[i] < 0 ? " dn" : ""))
              .Append("\">").Append(H(BONUS_NAMES[i])).Append(" ")
              .Append(Signed(parts[i])).Append("</span>");
        }
        sb.Append("</div>");

        List<string[]> att;
        sb.Append("<div class=\"gs-bonus-att\"><span class=\"lbl\">行为习惯逐条：</span>");
        if (_att.TryGetValue(key, out att) && att.Count > 0)
        {
            foreach (string[] a in att)
            {
                double v;
                if (!double.TryParse(a[2], out v)) { v = 0; }
                sb.Append("<span class=\"gs-att1\">");
                if (a[0].Length > 0) { sb.Append(H(a[0])).Append(" "); }
                if (a[1].Length > 0) { sb.Append(H(a[1])).Append(" "); }
                sb.Append("<b class=\"").Append(v < 0 ? "dn" : "up").Append("\">")
                  .Append(Signed(v)).Append("</b></span>");
            }
        }
        else
        {
            sb.Append("<span class=\"gs-empty\">本学期还没有带分值的表现评价记录</span>");
        }
        sb.Append("</div>");

        sb.Append("<div class=\"gs-bonus-note\">学案级（G 溢出 / 教师手填）随学案走；")
          .Append("学期级（表单 / 讨论 / 行为习惯）是学期累计，只在教师端「计分设置」里开启的项才计入。</div>");
        sb.Append("</div>");
        return sb.ToString();
    }

    // ══════════════ 统计卡 ══════════════

    private string BuildStats()
    {
        int total = _roster.Rows.Count;
        int joined = 0, selfN = 0, workN = 0;
        int[] g = new int[4];      // 优秀 / 良好 / 合格 / 待努力（含数据不足）
        double sum = 0;
        int cnt = 0;

        foreach (DataRow stu in _roster.Rows)
        {
            string num = Snum(stu);
            bool any = false;
            if (_rep.SubjectRate(_rep.Self, num, true).HasValue) { any = true; selfN++; }
            if (_rep.SubjectRate(_rep.Peer, num, true).HasValue) { any = true; }
            // 「已参与」：交过作业（哪怕还没批）就算参与过 —— 但**没交**的人不能因为作品率=0 就算参与，
            // 所以这里判的是「有没有交」而不是「作品率有没有值」。
            // workN 只数「有已评作品」的人 —— 那是「老师批过几件」，与参与与否是两回事。
            if (_rep.HasSubmitted(num)) { any = true; }
            if (_rep.WorkRate(num).HasValue) { any = true; workN++; }
            double? survey = _rep.SurveyRate(num);
            if (survey.HasValue) { any = true; }
            if (any) { joined++; }

            GaugeResult res = _rep.Calc(num);
            if (res.HasData)
            {
                double v = res.Score.Value + SumOf(BonusParts(num, stu));
                double cap = GaugeConfig.BonusCap;
                if (cap <= 0) { cap = 100; }
                if (v > cap) { v = cap; }
                if (v < 0) { v = 0; }
                sum += v; cnt++;
                string gr = GaugeConfig.GradeOf(v);
                if (gr == "优秀") { g[0]++; }
                else if (gr == "良好") { g[1]++; }
                else if (gr == "合格") { g[2]++; }
                else { g[3]++; }
            }
            else
            {
                g[3]++;
            }
        }

        StringBuilder sb = new StringBuilder();

        // ① 应交 / 已参与
        double joinedRate = total > 0 ? joined * 100.0 / total : 0;
        sb.Append("<div class=\"gs-stat\"><div class=\"k\">应交 / 已参与</div>");
        sb.Append("<div class=\"v gs-v-pri\">").Append(joined).Append("<small>/ ")
          .Append(total).Append("</small></div>");
        sb.Append("<div class=\"s\">参与率 ").Append(joinedRate.ToString("0.0")).Append("%");
        if (total - joined > 0) { sb.Append("，").Append(total - joined).Append(" 人未参与"); }
        sb.Append("；交过作业也算参与</div></div>");

        // ② 班级平均总评
        double avg = cnt > 0 ? sum / cnt : 0;
        sb.Append("<div class=\"gs-stat\"><div class=\"k\">班级平均总评</div>");
        sb.Append("<div class=\"v gs-v-ok\">").Append(cnt > 0 ? H(GaugeConfig.GradeOf(avg)) : "—").Append("</div>");
        sb.Append("<div class=\"s\">折算 ").Append(cnt > 0 ? avg.ToString("0.0") : "—")
          .Append(" / 100（评价分 + 附加分，上限 100）</div></div>");

        // ③ 等第分布
        sb.Append("<div class=\"gs-stat\"><div class=\"k\">等第分布</div>");
        sb.Append("<div class=\"gs-gdist\">");
        string[] gcls = new string[] { "gs-gd1", "gs-gd2", "gs-gd3", "gs-gd4" };
        for (int i = 0; i < 4; i++)
        {
            if (g[i] <= 0) { continue; }
            double w = total > 0 ? g[i] * 100.0 / total : 0;
            sb.Append("<i class=\"").Append(gcls[i]).Append("\" style=\"width:")
              .Append(w.ToString("0")).Append("%\"></i>");
        }
        sb.Append("</div><div class=\"gs-glegend\">");
        string[] gname = new string[] { "优秀", "良好", "合格", "待努力/数据不足" };
        for (int i = 0; i < 4; i++)
        {
            sb.Append("<span><i class=\"").Append(gcls[i]).Append("\"></i>")
              .Append(gname[i]).Append(" ").Append(g[i]).Append("</span>");
        }
        sb.Append("</div></div>");

        // ④ 评价数据覆盖
        sb.Append("<div class=\"gs-stat\"><div class=\"k\">评价数据覆盖</div>");
        sb.Append("<div class=\"v gs-v-gray\" style=\"font-size:19px\">自评 ")
          .Append(selfN).Append(" · 互评 ").Append(_peerRows)
          .Append(" · 师评 ").Append(workN).Append("</div>");
        sb.Append("<div class=\"s\">自评/师评 = 有数据的人数；互评 = 收到的评价条数</div></div>");

        return sb.ToString();
    }

    // ══════════════ 头部 meta ══════════════

    private string MetaHtml(int cid, int grade, int klass, int units, int whole)
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("<span><span class=\"k\">学案：</span><b>")
          .Append(cid > 0 ? H(CourseName(cid)) : "—").Append("</b></span>");
        if (grade > 0 && klass > 0)
        {
            sb.Append("<span><span class=\"k\">年级班级：</span>")
              .Append(grade).Append(" 年级 ").Append(klass).Append(" 班</span>");
        }
        sb.Append("<span><span class=\"k\">学期：</span>")
          .Append(ToInt(DDLterm.SelectedValue) == 2 ? "第二学期" : "第一学期").Append("</span>");
        if (units > 0)
        {
            sb.Append("<span><span class=\"k\">环节：</span>").Append(units).Append(" 个");
            if (whole > 0) { sb.Append("（含 ").Append(whole).Append(" 个整课评价）"); }
            sb.Append("</span>");
        }
        if (_roster != null)
        {
            sb.Append("<span><span class=\"k\">应交：</span>").Append(_roster.Rows.Count).Append(" 人</span>");
        }
        return sb.ToString();
    }

    private static string CourseName(int cid)
    {
        try
        {
            LearnSite.Model.Courses c = new LearnSite.BLL.Courses().GetModel(cid);
            if (c != null && c.Ctitle != null) { return c.Ctitle.Trim(); }
        }
        catch
        {
        }
        return "学案 " + cid.ToString();
    }

    // ══════════════ 取数与小题 ══════════════

    /// <summary>该环节的自评条目（顺序 = Fselect 的序号）。一律走 GaugeItems，两端不许各写一份。</summary>
    private List<string> ItemsOf(GaugeUnitInfo u)
    {
        List<string> list;
        if (_items.TryGetValue(u.Lid, out list)) { return list; }

        LearnSite.Model.GaugeTask t = new LearnSite.Model.GaugeTask();
        t.TselfGid = u.TselfGid;
        t.TselfItems = u.TselfItems;
        t.TpeerGid = u.TpeerGid;
        t.TpeerItems = u.TpeerItems;
        list = GaugeItems.LoadSelfItems(t);
        _items[u.Lid] = list;
        return list;
    }

    /// <summary>该生该环节的自评逐项档位（序号 → 档位）；没有则 null</summary>
    private Dictionary<int, int> PickOf(int lid, string num)
    {
        Dictionary<string, Dictionary<int, int>> byNum;
        if (!_pick.TryGetValue(lid, out byNum)) { return null; }
        Dictionary<int, int> map;
        if (byNum.TryGetValue(num == null ? "" : num.Trim(), out map)) { return map; }
        return null;
    }

    /// <summary>某条目在全班的平均档位（换算成 0–100）</summary>
    private double? ItemAvg(int lid, int idx)
    {
        Dictionary<string, Dictionary<int, int>> byNum;
        if (!_pick.TryGetValue(lid, out byNum)) { return null; }
        double sum = 0;
        int n = 0;
        foreach (KeyValuePair<string, Dictionary<int, int>> kv in byNum)
        {
            int lv;
            if (kv.Value.TryGetValue(idx, out lv) && lv >= 1 && lv <= GaugeItems.LevelMax)
            {
                sum += lv * 100.0 / GaugeItems.LevelMax;
                n++;
            }
        }
        if (n == 0) { return null; }
        return sum / n;
    }

    /// <summary>该生该环节的作品补充（{最高师评等级, 票数, 加权互评分, 件数}）；没有则 null</summary>
    private double[] WorkMore(string num, int lid)
    {
        Dictionary<int, double[]> byLid;
        if (!_workMore.TryGetValue(num == null ? "" : num.Trim(), out byLid)) { return null; }
        double[] arr;
        if (byLid.TryGetValue(lid, out arr)) { return arr; }
        return null;
    }

    // ══════════════ v49：作品分显示（0 分 / 未评 / 未交 的三态） ══════════════

    /// <summary>
    /// 该生该环节的作品行（同一环节多行时取**分数最高**的一件，与数据层逐件结算同一规则）。
    /// 返回 { 分数, 已评=1 / 未评=0 }；该生在这一环节没有作品行时返回 <c>null</c>。
    ///
    /// ⚠️ 为什么不复用 <see cref="WorkMore"/>：那条是页面自己的只读补查，**没有 Wcheck**，
    ///    而「0 分到底算已评还是未评」必须看 Wcheck（老师「一键已评」置 0 的那批就是已评 0 分）。
    /// </summary>
    private double[] WorkOf(string num, int lid)
    {
        string key = num == null ? "" : num.Trim();
        double[] best = null;
        foreach (DataRow row in _rep.WorksRaw.Rows)
        {
            string wnum = row["Wnum"] == DBNull.Value ? "" : row["Wnum"].ToString().Trim();
            if (wnum != key) { continue; }
            if (GaugeCidReport.ToInt(row["Wlid"]) != lid) { continue; }
            int sc = GaugeCidReport.ToInt(row["Wscore"]);
            bool ck = GaugeCidReport.ToBool(row["Wcheck"]);
            if (best == null || sc > best[0]) { best = new double[] { sc, ck ? 1 : 0 }; }
        }
        return best;
    }

    /// <summary>
    /// 「作品分」单元格：<c>8/12 80%</c> = 教师等级分 / 满档 12 · 折算率（计分基准 10 分）。
    /// 三态必须分清 —— 这是本次改动的核心：
    ///   已评 8 分    → 8/12 80%
    ///   已评 0 分    → 0/12 0%（**照显**；改造前 0 分被当成「没评」整批藏掉）
    ///   已交 · 未评  → 未评 · 70%（计分规则 <c>PendingWorkRate</c>：交而未批给默认分）
    ///   没交         → 未交
    /// ⚠️ 百分数走 <see cref="GaugeScore.WorkRate(int)"/>（基准 10 分），
    ///    与「作品」列、等第阈值（90/75/60）同一把尺；<c>/12</c> 只是等级满档。
    /// </summary>
    private static string ScoreCell12(int sc, bool wchecked, bool submitted)
    {
        if (!submitted)
        {
            return "<span class=\"gs-empty\" title=\"没有该生的作品记录\">未交</span>";
        }
        if (!wchecked && sc <= 0)
        {
            int pend = (int)Math.Round(GaugeCidReport.PendingWorkRate);
            return "<span class=\"gs-pend\" title=\"已交、老师还没评：按计分规则以 " + pend
                + "% 计入作品主体\">未评 · " + pend + "%</span>";
        }
        return RateChip(GaugeScore.WorkRate(sc), sc);
    }

    /// <summary>
    /// 「作品分」的**只显折算率**版本（v50）：<c>100%</c>。
    ///
    /// 为什么不再写 <c>10/12 100%</c>（用户原话：变式挑战不需要 10/12 100%，直接显示 100%）：
    ///   作品的两个数**不是一把尺** —— 分子是等级分、分母 12 是等级满档，
    ///   而百分数按**计分基准 10 分**折算。并排写容易让老师按 10/12 = 83% 去验算，
    ///   发现对不上就以为算错了。原始等级分挪进 tooltip，一眼仍是「算多少分进总评」。
    ///
    /// ⚠️ 收集表（<see cref="QfCellOf"/>）**保留** <c>8/12 67%</c> 的写法 ——
    ///    它是"得分 / 该表满分"两个同尺的数，用户明确要求这样显示。
    /// </summary>
    private static string RateChip(double rate, int sc)
    {
        int baseScore = GaugeConfig.WorkBase;
        if (baseScore <= 0) { baseScore = 10; }
        string cls = rate >= 90 ? "gs-gr1" : (rate >= 75 ? "gs-gr2" : (rate >= 60 ? "gs-gr3" : "gs-gr4"));
        return "<span class=\"gs-sc12 " + cls + "\" title=\"作品 " + sc + " 分 / 满档 12；折算率 "
            + rate.ToString("0.0") + "%（按计分基准 " + baseScore + " 分折算，与「作品」列同一把尺）\">"
            + "<b>" + rate.ToString("0") + "%</b></span>";
    }

    /// <summary>
    /// 一张收集表在某生身上的单元格：<c>8/12 67%</c> = 得分 / 该表满分（QfTask.Qfull）· 折算率。
    /// 口径与 <see cref="QfDetailHtml"/> 一致；已交未判分 / 未交 → 都按 0 分参与
    /// （表没判分就是没分，**不是** 70%）。
    /// </summary>
    private string QfCellOf(string num, QfSlot q)
    {
        int? sc = _rep.QfScoreOf(num, q.Qid);
        if (sc.HasValue)
        {
            return ScorePair(sc.Value, q.Full, _rep.QfSlotRate(num, q.Qid));
        }
        if (_rep.QfSubmitted(num, q.Qid))
        {
            return "<span class=\"gs-pend\" title=\"已提交、支架还没判分：按 0 分参与平均\">已交 · 未判分</span>";
        }
        return "<span class=\"gs-empty\" title=\"没有提交记录：按 0 分参与平均\">未交</span>";
    }

    /// <summary>统一渲染「分数/满分 百分比」，颜色按百分比分档（与等第阈值同一把尺）</summary>
    private static string ScorePair(int sc, int full, double rate)
    {
        if (full <= 0) { full = 12; }
        string cls = rate >= 90 ? "gs-gr1" : (rate >= 75 ? "gs-gr2" : (rate >= 60 ? "gs-gr3" : "gs-gr4"));
        return "<span class=\"gs-sc12 " + cls + "\" title=\"原始分 " + sc + " / 满档 " + full
            + "；折算率 " + rate.ToString("0.0") + "%（与上表「作品」列同一口径）\"><b>"
            + sc + "/" + full + "</b> " + rate.ToString("0") + "%</span>";
    }

    /// <summary>该生该环节收到的组内互评（{ 档位之和, 档位个数, 评价人数 }）；没有则 null</summary>
    private double[] PeerGotOf(int lid, string num)
    {
        Dictionary<string, double[]> byStu;
        if (!_peerGot.TryGetValue(lid, out byStu)) { return null; }
        double[] arr;
        if (byStu.TryGetValue(num == null ? "" : num.Trim(), out arr)) { return arr; }
        return null;
    }

    /// <summary>
    /// 附加分的五个细目（顺序：作品 G 溢出 / 教师手填 / 表单 / 讨论 / 行为习惯）。
    ///
    /// 两层结构别弄混（与 teacher/gaugeterm.aspx.cs 的注释同一份）：
    ///   学案级 —— 作品 G 溢出（Wscore−10）+ 教师手填 Wdscore，随学案走；
    ///   学期级 —— 表单 / 讨论 / 行为习惯，学期累计，
    ///             受后台「计分设置」的三个开关控制（关掉即不计）。
    ///
    /// 学期级这三项**从明细表现算**（TopicReply / TxtFormBack / Signin），
    /// 不直接吃 Students 上的 Stxtform / Spscore / Sattitude —— 那三个字段是
    /// 「学期成绩计算」批量回填的，没跑过就恒为 0，学生会遇到
    /// 「明明讨论过了，附加分里一分不加」。明细查不到才退回字段值（见 TermPartOf）。
    /// </summary>
    private double[] BonusParts(string num, DataRow stu)
    {
        double[] p = new double[5];

        string key = num == null ? "" : num.Trim();
        foreach (DataRow row in _rep.WorksRaw.Rows)
        {
            string wnum = row["Wnum"] == DBNull.Value ? "" : row["Wnum"].ToString().Trim();
            if (wnum != key) { continue; }
            p[0] += GaugeScore.WorkOverflow(GaugeCidReport.ToInt(row["Wscore"]));
            p[1] += GaugeCidReport.ToDouble(row["Wdscore"]);
        }

        if (stu != null)
        {
            try
            {
                // 学期级三项：先用明细表实时算的，明细里一条都没有才退回 Students 上的汇总字段。
                // 原因见 _disc / _form / _attSum 的字段注释 —— 那三个字段要等
                // 「学期成绩计算」跑过才有值，没跑过时恒为 0，附加分就会凭空少一块。
                if (GaugeConfig.BonusForm) { p[2] = TermPartOf(_form, key, stu, "Stxtform"); }
                if (GaugeConfig.BonusDiscuss) { p[3] = TermPartOf(_disc, key, stu, "Spscore"); }
                if (GaugeConfig.BonusAttitude) { p[4] = TermPartOf(_attSum, key, stu, "Sattitude"); }
            }
            catch
            {
                // 老库缺这三列时，学期级附加分按 0 处理
            }
        }
        return p;
    }

    /// <summary>
    /// 学期级附加分的一项：明细表里**有过记录**就用明细合计，否则退回 Students 上的汇总字段。
    /// 判据是「条数 &gt; 0」而不是「合计 ≠ 0」—— 合计正好为 0（加了又扣回来）时，
    /// 也该按明细算，不能因为等于 0 就退回可能有偏差的旧字段。
    /// </summary>
    private static double TermPartOf(Dictionary<string, double[]> live, string key, DataRow stu, string col)
    {
        double[] arr;
        if (live.TryGetValue(key, out arr) && arr[1] > 0) { return arr[0]; }
        return GaugeCidReport.ToDouble(stu[col]);
    }

    private static double SumOf(double[] parts)
    {
        double v = 0;
        foreach (double d in parts) { v += d; }
        return v;
    }

    /// <summary>带符号的数值显示（+2 / −3 / 0）</summary>
    private static string Signed(double v)
    {
        return v.ToString("+0.##;-0.##;0");
    }

    /// <summary>附加分五个细目的显示名（顺序必须与 BonusParts 一致）</summary>
    private static readonly string[] BONUS_NAMES = new string[]
        { "作品 G 溢出", "教师手填", "表单", "讨论", "行为习惯" };

    /// <summary>附加分的纯文本细目（列表「附加分」列的 title）</summary>
    private static string BonusText(double[] parts)
    {
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < parts.Length && i < BONUS_NAMES.Length; i++)
        {
            if (sb.Length > 0) { sb.Append(" · "); }
            sb.Append(BONUS_NAMES[i]).Append(" ").Append(Signed(parts[i]));
        }
        if (sb.Length == 0) { sb.Append("0"); }
        return sb.ToString();
    }

    /// <summary>列表里的「附加分」单元格：正绿负红，0 灰色</summary>
    private static string BonusCell(double bonus)
    {
        if (Math.Abs(bonus) < 0.005)
        {
            return "<span class=\"gs-empty\">0</span>";
        }
        return "<span class=\"gs-bchip " + (bonus > 0 ? "up" : "dn") + "\">"
            + Signed(bonus) + "</span>";
    }

    private bool HasWork(int lid)
    {
        foreach (DataRow row in _rep.WorksRaw.Rows)
        {
            if (GaugeCidReport.ToInt(row["Wlid"]) == lid) { return true; }
        }
        return false;
    }

    /// <summary>某主体在某环节的全班平均率</summary>
    private double? UnitAvg(Dictionary<string, Dictionary<int, double[]>> map, int lid)
    {
        double sum = 0;
        int n = 0;
        foreach (DataRow stu in _roster.Rows)
        {
            double? v = _rep.UnitSubjectRate(map, Snum(stu), lid);
            if (v.HasValue) { sum += v.Value; n++; }
        }
        if (n == 0) { return null; }
        return sum / n;
    }

    /// <summary>环节师评率 = 该环节已评作品的折算率平均（未评的不进分母）</summary>
    private double? TeacherRate(int lid)
    {
        double sum = 0;
        int n = 0;
        foreach (DataRow row in _rep.WorksRaw.Rows)
        {
            if (GaugeCidReport.ToInt(row["Wlid"]) != lid) { continue; }
            double? r = GaugeScore.WorkRate(GaugeCidReport.ToInt(row["Wscore"]),
                GaugeCidReport.ToInt(row["Wcheck"]) == 1);
            if (r.HasValue) { sum += r.Value; n++; }
        }
        if (n == 0) { return null; }
        return sum / n;
    }

    private static double? AvgOf(params double?[] vals)
    {
        double sum = 0;
        int n = 0;
        foreach (double? v in vals)
        {
            if (v.HasValue) { sum += v.Value; n++; }
        }
        if (n == 0) { return null; }
        return sum / n;
    }

    /// <summary>色阶（5 档）：≥90 h1 / 80–89 h2 / 70–79 h3 / &lt;70 h4 / 无数据 h0</summary>
    private static string Heat(double? rate)
    {
        if (!rate.HasValue) { return "h0"; }
        double v = rate.Value;
        if (v >= 90) { return "h1"; }
        if (v >= 80) { return "h2"; }
        if (v >= 70) { return "h3"; }
        return "h4";
    }

    private static string Cell(double? rate)
    {
        if (!rate.HasValue) { return "<span class=\"gs-cv h0\">—</span>"; }
        return "<span class=\"gs-cv " + Heat(rate) + "\">" + rate.Value.ToString("0") + "%</span>";
    }

    /// <summary>
    /// 迷你档位块（学生明细的每环节列）。
    ///
    /// v14 起色块里**显示档位档位分**（1/2/3），不再是纯色块 ——
    /// 用户原话：「学生明细那里 颜色框里面显示数字」→「档位分，如 3」。
    /// 所以这里的参数从「得分率」改成「率 + 档位」：率仍然决定颜色（Heat），
    /// 数字显示的是按率反推的平均档位（率 ÷ 100 × LevelMax，四舍五入到 1 位小数）。
    /// </summary>
    private static string Mini(double? rate, int levelMax)
    {
        if (!rate.HasValue)
        {
            return "<i class=\"gs-mini h0\" title=\"无数据\">—</i>";
        }
        double lv = rate.Value * levelMax / 100.0;
        string txt = lv.ToString("0.#");
        return "<i class=\"gs-mini " + Heat(rate) + "\" title=\"" + rate.Value.ToString("0") + "%（约 "
            + txt + " 档 / " + levelMax + " 档）\">" + txt + "</i>";
    }

    /// <summary>
    /// 整课(自评) / 整课(组评) 单元格 —— **取「整课那一次」的率，纯展示**。
    ///
    /// 与 <see cref="GaugeCidReport.SubjectRate"/> 的差异：这里**不做整课优先、也不退回环节合计**，
    /// 只认整课那一行本身的档位率。整课没数据就显示「未填」。
    /// 这样「整课(自评)」这一列才有明确含义：就是 student/gauge.aspx 填的那一次。
    /// </summary>
    private string WholeCell(double? rate, GaugeUnitInfo whole, string kind)
    {
        string who = whole == null ? "本课评价" : ShortName(whole);
        if (rate.HasValue)
        {
            return "<span class=\"gs-cv " + Heat(rate) + "\" title=\"" + H(who) + " · " + H(kind)
                + " " + rate.Value.ToString("0") + "%\">" + rate.Value.ToString("0") + "%</span>";
        }
        bool opened = whole != null && (kind == "自评" ? whole.Tself : whole.Tpeer);
        return "<span class=\"gs-empty\">" + (opened ? "未填" : "未开启") + "</span>";
    }

    /// <summary>整课那一行的主体得分率（只认整课，不退回环节）。没有再返回 null。</summary>
    private double? WholeRate(Dictionary<string, Dictionary<int, double[]>> map, string num)
    {
        if (_rep.WholeLid <= 0) { return null; }
        return _rep.UnitSubjectRate(map, num, _rep.WholeLid);
    }

    /// <summary>
    /// 作品列的提示文字：该生在本学案交了几件、几件已评，以及这一列的率是怎么来的。
    /// 率本身走 <see cref="GaugeCidReport.WorkRateEff"/> —— 与「本课总评」公式同一份取数。
    /// </summary>
    private string WorkTip(string num)
    {
        int all = 0, scored = 0;
        string key = num == null ? "" : num.Trim();
        foreach (DataRow row in _rep.WorksRaw.Rows)
        {
            string wnum = row["Wnum"] == DBNull.Value ? "" : row["Wnum"].ToString().Trim();
            if (wnum != key) { continue; }
            all++;
            if (GaugeCidReport.ToInt(row["Wscore"]) > 0) { scored++; }
        }

        // 学案没有作业 → 作品主体不参与计分，整列显示「—」
        if (!_rep.HasWork)
        {
            return all == 0
                ? "本学案没有配置可提交作品的环节，作品不参与计分。"
                : "本学案没有配置可提交作品的环节，作品不参与计分（该生有 " + all + " 件历史作品）。";
        }

        // 本学案有收集表计入（WorkSlots > 0）⇒ 「作品」列走**逐件结算**：
        //   分母是「应交件数」（全班一致），不是"该生已评了几件"。
        //   这里必须换一套说明 —— 否则老师看到「只有 1 件作品拿了 90 分，作品率却写 45%」会以为算错了。
        if (_rep.QfSlotCount > 0)
        {
            double? w = _rep.WorkRateEff(num);
            return "逐件结算：本学案应交 " + _rep.WorkSlots + " 件（作品环节 " + _rep.WorkUnitSlots
                + " 件 + 收集表 " + _rep.QfSlotCount + " 件，分母全班一致）。该生已交作品 " + all
                + " 件（其中已评 " + scored + " 件）；作品率 = 各件折算率之和 ÷ " + _rep.WorkSlots + " = "
                + (w.HasValue ? w.Value.ToString("0.0") + "%" : "—")
                + "。没交、以及交了但支架没判分的件，都按 0 分计。";
        }

        if (all == 0)
        {
            return "该生在本学案没有提交作品 → 作品计 0 分。学案有作业，作品权重对全班一致，不交就是 0。";
        }
        if (scored > 0)
        {
            return "该生在本学案共 " + all + " 件作品，其中已评 " + scored
                + " 件；作品率 = 已评作品折算率的平均（多件取均分）。";
        }
        return "该生在本学案交了 " + all + " 件作品，老师还没评 → 按默认 "
            + GaugeConfig.WorkPendingScore + " 分计（"
            + GaugeCidReport.PendingWorkRate.ToString("0.#") + "%）。";
    }

    /// <summary>测评列提示：本学案有没有配测验、该生拿了几分。</summary>
    private string SurveyTip(double? rate)
    {
        if (rate.HasValue)
        {
            return "该生在本学案测验的得分率（满分取 Problems 题目分值和）。";
        }
        if (_rep.SurveyBase <= 0)
        {
            return "本学案没有设置测验（Problems 无题目），测评不参与计分。";
        }
        return "该生在本学案没有测验成绩。";
    }

    // ══════════════ 收集表（qf）计入作品 · v36 展示 ══════════════
    //
    // 口径：一张「计入课堂评价」的数据收集表 = 一件作品，分母全班一致（WorkSlots）。
    //       没交的表照样进分母、按 0 分参与；「交了但支架没判分」同理。
    //       ⚠️ 下面这些方法**只读展示**，一行都不参与计分 —— 计分在 GaugeCidReport.SlotWorkRate。

    /// <summary>
    /// 该生在本学案「计入作品」收集表上的折算率平均（没交的表按 0 参与）。
    /// 本学案没有这类表 → null（整列显示「—」，老学案与改造前逐位一致）。
    /// </summary>
    private double? QfRateOf(string num)
    {
        if (_rep.QfSlotCount <= 0) { return null; }
        double sum = 0;
        foreach (QfSlot q in _rep.QfSlots) { sum += _rep.QfSlotRate(num, q.Qid); }
        return sum / _rep.QfSlotCount;
    }

    /// <summary>全班在收集表上的平均折算率（学生明细合计行用）</summary>
    private double? QfAvg()
    {
        if (_rep.QfSlotCount <= 0) { return null; }
        double sum = 0; int n = 0;
        foreach (DataRow stu in _roster.Rows)
        {
            double? r = QfRateOf(Snum(stu));
            if (r.HasValue) { sum += r.Value; n++; }
        }
        if (n == 0) { return null; }
        return sum / n;
    }

    /// <summary>某一张收集表的全班平均折算率（环节一览那一行的「得分率」列）</summary>
    private double? QfUnitAvg(int qid)
    {
        int n = 0; double sum = 0;
        foreach (DataRow stu in _roster.Rows)
        {
            sum += _rep.QfSlotRate(Snum(stu), qid);
            n++;
        }
        if (n == 0) { return null; }
        return sum / n;
    }

    /// <summary>某一张收集表在本班交了多少人（有提交记录即算，不管支架判没判分）</summary>
    private int QfFilled(int qid)
    {
        int n = 0;
        foreach (DataRow stu in _roster.Rows)
        {
            if (_rep.QfSubmitted(Snum(stu), qid)) { n++; }
        }
        return n;
    }

    /// <summary>「收集表」列提示：这几张表各自多少分、这一列的率怎么平均出来</summary>
    private string QfTip(string num)
    {
        if (_rep.QfSlotCount <= 0)
        {
            return "本学案没有「计入课堂评价」的数据收集表，这一列不参与计分。";
        }
        StringBuilder sb = new StringBuilder();
        sb.Append("本学案有 ").Append(_rep.QfSlotCount).Append(" 张收集表计入作品（一张表 = 一件作品）：");
        foreach (QfSlot q in _rep.QfSlots)
        {
            int? sc = _rep.QfScoreOf(num, q.Qid);
            bool sub = _rep.QfSubmitted(num, q.Qid);
            string name = string.IsNullOrEmpty(q.Title) ? "数据收集表" : q.Title;
            sb.Append("\n· ").Append(name).Append("：");
            if (sc.HasValue)
            {
                sb.Append(sc.Value).Append(" / ").Append(q.Full).Append("（")
                  .Append(_rep.QfSlotRate(num, q.Qid).ToString("0.0")).Append("%）");
            }
            else if (sub)
            {
                sb.Append("已交 · 支架未判分 → 按 0 分参与");
            }
            else
            {
                sb.Append("未提交 → 0 分");
            }
        }
        double? avg = QfRateOf(num);
        sb.Append("\n本列 = 这几张表的折算率平均 = ")
          .Append(avg.HasValue ? avg.Value.ToString("0.0") + "%" : "—");
        return sb.ToString();
    }

    /// <summary>
    /// 学生明细展开区的「数据收集表」小节（摆在环节表之后、附加分之前）。
    /// 逐张表列出「得分 / 满分 / 折算率」，并把作品率的算式摊开 —— 老师一眼看出分数从哪来。
    /// 本学案没有 qf 计入 → 返回空串（老学案展开区原样不变）。
    /// </summary>
    private string QfDetailHtml(string num)
    {
        if (_rep.QfSlotCount <= 0) { return ""; }

        double sum = 0;
        StringBuilder sb = new StringBuilder();
        sb.Append("<div class=\"gs-bonus\">");
        sb.Append("<div class=\"gs-bonus-h\">数据收集表（计入作品） · 共 ")
          .Append(_rep.QfSlotCount).Append(" 张</div>");
        sb.Append("<table class=\"gs-dtbl\"><thead><tr>");
        sb.Append("<th style=\"width:32px\">#</th>");
        sb.Append("<th>表名</th>");
        sb.Append("<th style=\"width:132px\">得分</th>");
        sb.Append("<th style=\"width:96px\">折算率</th>");
        sb.Append("</tr></thead><tbody>");

        int i = 0;
        foreach (QfSlot q in _rep.QfSlots)
        {
            i++;
            int? sc = _rep.QfScoreOf(num, q.Qid);
            bool sub = _rep.QfSubmitted(num, q.Qid);
            double r = _rep.QfSlotRate(num, q.Qid);
            sum += r;

            sb.Append("<tr><td class=\"ai\">").Append(i).Append("</td>");
            sb.Append("<td><span class=\"gs-actname\">")
              .Append(H(string.IsNullOrEmpty(q.Title) ? "数据收集表" : q.Title))
              .Append("</span><span class=\"gs-actsub\">满分 ").Append(q.Full).Append(" 分</span></td>");

            // 三态：已判分 / 已交但支架没判分 / 未提交 —— 后两种都按 0 分参与，但要能分清
            sb.Append("<td>");
            if (sc.HasValue)
            {
                sb.Append("<span class=\"gs-lvsum\" style=\"margin-left:0\">").Append(sc.Value)
                  .Append(" / ").Append(q.Full).Append("</span>");
            }
            else if (sub)
            {
                sb.Append("<span class=\"gs-empty\">已交 · 未判分</span>");
            }
            else
            {
                sb.Append("<span class=\"gs-empty\">未提交</span>");
            }
            sb.Append("</td>");

            sb.Append("<td>").Append(Cell(r)).Append("</td></tr>");
        }
        sb.Append("</tbody></table>");

        // 把算式摊开：这是用户要的「看得见分值」——知道作品率那个数是怎么来的
        sb.Append("<div class=\"gs-bonus-note\" style=\"margin-top:10px\">");
        sb.Append("本学案应交 <b>").Append(_rep.WorkSlots).Append("</b> 件 = 作品环节 <b>")
          .Append(_rep.WorkUnitSlots).Append("</b> 件 + 收集表 <b>").Append(_rep.QfSlotCount)
          .Append("</b> 件（分母全班一致）；本生收集表折算率平均 <b>")
          .Append((sum / _rep.QfSlotCount).ToString("0.0"))
          .Append("%</b>，已计入上方「作品」列与本课总评的作品主体。没交 / 没判分的表按 0 分参与平均。");
        sb.Append("</div>");
        sb.Append("</div>");
        return sb.ToString();
    }

    /// <summary>① 环节一览里「收集表」那一行的展开区：该表的提交与得分概况</summary>
    private string BuildQfDetail(QfSlot q, int total)
    {
        int submitted = QfFilled(q.Qid);
        int graded = 0;
        double sumScore = 0;
        foreach (DataRow stu in _roster.Rows)
        {
            int? sc = _rep.QfScoreOf(Snum(stu), q.Qid);
            if (sc.HasValue) { graded++; sumScore += sc.Value; }
        }
        double? avg = QfUnitAvg(q.Qid);

        StringBuilder sb = new StringBuilder();
        sb.Append("<div class=\"gs-xin\">");
        sb.Append("<div class=\"gs-rule-ttl\">数据收集表（计入作品）");
        sb.Append("<span class=\"gs-badge2\">一张表 = 一件作品</span>");
        sb.Append("<span class=\"hint\">满分 ").Append(q.Full).Append(" 分</span></div>");

        sb.Append("<div class=\"gs-worksum\">");
        sb.Append("<span>提交：<b>").Append(submitted).Append(" / ").Append(total).Append("</b></span>");
        sb.Append("<span>已判分：<b>").Append(graded).Append("</b> 人</span>");
        if (graded > 0)
        {
            sb.Append("<span>平均得分：<b>").Append((sumScore / graded).ToString("0.0"))
              .Append(" / ").Append(q.Full).Append("</b></span>");
        }
        sb.Append("<span>全班折算率：<b>").Append(avg.HasValue ? avg.Value.ToString("0.0") + "%" : "—")
          .Append("</b>（没交的按 0 进分母）</span>");
        sb.Append("<span style=\"flex:1\"></span>");
        if (submitted > 0)
        {
            // 与上方「去批改 ↪ 作品批改」同一套按钮样式；qfdetail 只需 qid，班级由表自身带出
            sb.Append("<a class=\"gs-exbtn\" target=\"_blank\" href=\"")
              .Append(A(ResolveUrl("~/teacher/qfdetail.aspx")))
              .Append("?qid=").Append(q.Qid)
              .Append("\">去批阅 ↪ 数据收集表</a>");
        }
        sb.Append("</div>");
        sb.Append("</div>");
        return sb.ToString();
    }

    private static string AvgCell(double? v)
    {
        if (!v.HasValue) { return "—"; }
        return v.Value.ToString("0.0") + "%";
    }

    /// <summary>
    /// v49：由折算率反推「平均得分 / 满分」（① 环节一览的收集表行专用）——<c>8.4/12 70%</c>。
    /// 用率反推而不是另算一遍原始分，是为了让「分数」与「折算率」在数学上永远自洽
    /// （同一行里两个数不会各说各话）。
    /// </summary>
    private static string AvgScoreCell(double? rate, int full)
    {
        if (!rate.HasValue) { return "<span class=\"gs-empty\">—</span>"; }
        if (full <= 0) { return Cell(rate); }
        double sc = rate.Value * full / 100.0;
        return "<span class=\"gs-sc12\"><b>" + sc.ToString("0.#") + "/" + full + "</b> "
            + rate.Value.ToString("0") + "%</span>";
    }

    /// <summary>列头短名（文本版，给收集表用）：按「·」取第一段，超 6 字截断</summary>
    private static string ShortNameText(string title, string fallback)
    {
        string t = title == null ? "" : title.Trim();
        int p = t.IndexOf('·');
        if (p > 0) { t = t.Substring(0, p).Trim(); }
        if (t.Length == 0) { t = fallback; }
        if (t.Length > 6) { t = t.Substring(0, 6) + "…"; }
        return t;
    }

    /// <summary>整课率的班级平均（只统计有整课数据的人）。</summary>
    private double? WholeAvg(Dictionary<string, Dictionary<int, double[]>> map)
    {
        if (_rep.WholeLid <= 0) { return null; }
        double sum = 0; int n = 0;
        foreach (DataRow stu in _roster.Rows)
        {
            double? r = _rep.UnitSubjectRate(map, Snum(stu), _rep.WholeLid);
            if (r.HasValue) { sum += r.Value; n++; }
        }
        if (n == 0) { return null; }
        return sum / n;
    }

    private double? WorkAvg()
    {
        double sum = 0; int n = 0;
        foreach (DataRow stu in _roster.Rows)
        {
            double? r = _rep.WorkRateEff(Snum(stu));
            if (r.HasValue) { sum += r.Value; n++; }
        }
        if (n == 0) { return null; }
        return sum / n;
    }

    private double? SurveyAvg()
    {
        double sum = 0; int n = 0;
        foreach (DataRow stu in _roster.Rows)
        {
            double? r = _rep.SurveyRate(Snum(stu));
            if (r.HasValue) { sum += r.Value; n++; }
        }
        if (n == 0) { return null; }
        return sum / n;
    }

    /// <summary>等第标签（GaugeConfig.GradeOf 给的是中文等第）</summary>
    private static string GradeTag(string grade)
    {
        if (string.IsNullOrEmpty(grade)) { return "<span class=\"gs-gr gs-gr4\">—</span>"; }
        string cls = "gs-gr4";
        if (grade == "优秀") { cls = "gs-gr1"; }
        else if (grade == "良好") { cls = "gs-gr2"; }
        else if (grade == "合格") { cls = "gs-gr3"; }
        return "<span class=\"gs-gr " + cls + "\">" + H(grade) + "</span>";
    }

    /// <summary>师评差 = 自评率 − 作品师评率。正数偏大说明自评偏高（本页最有教学价值的一列）。</summary>
    private static string DiffCell(double? self, double? work)
    {
        if (!self.HasValue || !work.HasValue) { return "<span class=\"gs-empty\">—</span>"; }
        double d = self.Value - work.Value;
        string sign = d >= 0 ? "+" : "−";
        string word = d >= 5 ? "虚高" : "稳";
        string color = d >= 5 ? "#b45309" : "#059669";
        return "<span style=\"font-weight:700;color:" + color + "\">" + sign
            + Math.Abs(d).ToString("0") + " " + word + "</span>";
    }

    /// <summary>作品等级 12/10/8/6/4/2 → 序（G A B C D E），0 分算「未评」</summary>
    private static int GradeIndex(int sc)
    {
        if (sc >= 12) { return 0; }
        if (sc >= 10) { return 1; }
        if (sc >= 8) { return 2; }
        if (sc >= 6) { return 3; }
        if (sc >= 4) { return 4; }
        if (sc >= 2) { return 5; }
        return 6;
    }

    /// <summary>
    /// 作品分档索引（v49，0~7）：0=G 1=A 2=B 3=C 4=D 5=E **6=已评 0 分** 7=未评。
    ///
    /// 与 <see cref="GradeIndex"/> 的唯一区别是最后两档：0 分不再一律当未评 ——
    /// 老师勾了「已评」(Wcheck=1) 的 0 分是**有效成绩**（「一键已评」置 0 的那批就是），
    /// 只有 Wcheck=0 才是真未评。GradeIndex 保留原样，别处仍在用。
    /// </summary>
    private static int WorkGradeIndex(int sc, bool wchecked)
    {
        if (sc >= 12) { return 0; }
        if (sc >= 10) { return 1; }
        if (sc >= 8) { return 2; }
        if (sc >= 6) { return 3; }
        if (sc >= 4) { return 4; }
        if (sc >= 2) { return 5; }
        return wchecked ? 6 : 7;
    }

    private static string WorkGradeName(int sc)
    {
        if (sc >= 12) { return "G"; }
        if (sc >= 10) { return "A"; }
        if (sc >= 8) { return "B"; }
        if (sc >= 6) { return "C"; }
        if (sc >= 4) { return "D"; }
        if (sc >= 2) { return "E"; }
        return "未评";
    }

    private static string GradeCls(int sc)
    {
        if (sc >= 10) { return "gs-gr1"; }
        if (sc >= 8) { return "gs-gr2"; }
        if (sc >= 2) { return "gs-gr3"; }
        return "gs-gr4";
    }

    /// <summary>列头短名：Title 里「·」前的第一段，超 6 字截断</summary>
    private static string ShortName(GaugeUnitInfo u)
    {
        string t = u.Title == null ? "" : u.Title.Trim();
        if (u.IsWhole) { return "整课"; }
        int p = t.IndexOf('·');
        if (p > 0) { t = t.Substring(0, p).Trim(); }
        if (t.Length == 0) { return "环节"; }
        if (t.Length > 6) { t = t.Substring(0, 6) + "…"; }
        return t;
    }

    /// <summary>①②③…（超 20 退回「n.」）</summary>
    private static string Circle(int n)
    {
        if (n <= 0 || n > 20) { return n.ToString() + "."; }
        return char.ConvertFromUtf32(0x2460 + n - 1).ToString();
    }

    private static string Snum(DataRow stu)
    {
        return stu["Snum"] == DBNull.Value ? "" : stu["Snum"].ToString().Trim();
    }

    // ══════════════ 导出 ══════════════

    protected void BtnExport_Click(object sender, EventArgs e)
    {
        ShowData();
        if (_rep == null || _roster == null)
        {
            LblMsg.Text = "没有可导出的数据。";
            return;
        }

        int cap = GaugeConfig.BonusCap;
        if (cap <= 0) cap = 100;

        DataTable dt = new DataTable("学案评价明细");
        dt.Columns.Add("学号");
        dt.Columns.Add("姓名");
        dt.Columns.Add("自评");
        dt.Columns.Add("组评");
        dt.Columns.Add("作品");
        dt.Columns.Add("测评");
        dt.Columns.Add("本课总评");
        dt.Columns.Add("等第");

        foreach (DataRow stu in _roster.Rows)
        {
            string num = Snum(stu);
            GaugeResult res = _rep.Calc(num);
            DataRow dr = dt.NewRow();
            dr["学号"] = num;
            dr["姓名"] = stu["Sname"] == DBNull.Value ? "" : stu["Sname"].ToString().Trim();
            dr["自评"] = Fmt(_rep.SubjectRate(_rep.Self, num, true));
            dr["组评"] = Fmt(_rep.SubjectRate(_rep.Peer, num, true));
            dr["作品"] = Fmt(_rep.WorkRateEff(num));
            dr["测评"] = Fmt(_rep.SurveyRate(num));
            if (res.HasData)
            {
                double v = res.Score.Value + SumOf(BonusParts(num, stu));
                if (v > cap) v = cap;
                if (v < 0) v = 0;
                dr["本课总评"] = v.ToString("0.0");
                dr["等第"] = GaugeConfig.GradeOf(v);
            }
            dt.Rows.Add(dr);
        }

        DataSet ds = new DataSet();
        ds.Tables.Add(dt);
        try
        {
            LearnSite.Common.DataExcel.DataSetToExcel(ds, "学案评价明细");
        }
        catch (System.Threading.ThreadAbortException)
        {
            throw;
        }
        catch
        {
            LblMsg.Text = "导出失败，请稍后重试。";
        }
    }

    private static string Fmt(double? v)
    {
        return v.HasValue ? v.Value.ToString("0.0") : "";
    }

    // ══════════════ 小工具 ══════════════

    private static string Tip(string s)
    {
        if (string.IsNullOrEmpty(s)) return "";
        string t = s.Replace("\r", "").Replace("\n", " ｜ ");
        return t.Length > 600 ? t.Substring(0, 600) + "…" : t;
    }

    private static string H(string s)
    {
        return HttpUtility.HtmlEncode(s == null ? "" : s);
    }

    private static string A(string s)
    {
        return HttpUtility.HtmlAttributeEncode(s == null ? "" : s);
    }

    private static int ToInt(string s)
    {
        int r;
        return int.TryParse((s ?? "").Trim(), out r) ? r : 0;
    }
}
