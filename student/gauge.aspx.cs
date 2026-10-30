using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;

/// <summary>
/// 整课评价（ListMenu.Ltype=41）· 学生填写页。
///
/// 入口：学生端学案导航 → student/Scm.master.cs 的 case "41" → 本页 ?lid=…
///     （教师端固定入口在 teacher/courseshow.aspx 的「整课评价」卡片）
///
/// 布局按「评价界面样板\课程评价-页面预览图.html」实现：
///   头部（标题 + 元信息 + 环形进度）→ 步骤条 → 左主区 / 右侧栏
///     左：① 我的自评（含选填反思）  ② 组内互评（逐组员）  底部一次提交
///     右：评价进度 / 三档说明 / 关于匿名 / 评价说明
/// 「我的自评」与「组内互评」同屏上下排列、**不切选项卡** —— 滚一遍就填完。
/// 样式类名统一 cg- 前缀（预览稿用的是 .card/.sec 这类通用名，直接搬会和全局样式打架）。
///
/// 提交走 student/gaugewhole-save.ashx，写 GaugeFeedback：
///   自评      Frole=0 · Fnum=Fsid=本人 · Flid=本页 Lid
///   组内互评  Frole=1 · Fnum=被评组员   · Fsid=本人（评价人）
/// 自评反思与组评建议都以 "N:…" 片段拼在 Fselect 尾部（见 LearnSite.Common.GaugeItems）。
///
/// ⚠️ 本页**一次性提交、交完全锁**（老师定的口径）：只要库里已经有了我写的记录
/// （我自己的自评，或我给组员写的组评，任一条），整页即转只读回看 ——
/// 能回看当时选了什么、给同学写了什么建议，但改不了、也没有任何重填入口。
/// 判定看「库里有没有我的记录」，不看完成度；原来那个 ?edit=1 后门已删除。
/// 服务端 gaugewhole-save.ashx 另有一道同口径的二次拦截（防直接 POST）。
/// </summary>
public partial class Student_gauge : System.Web.UI.Page
{
    private static readonly int[] LEVEL_VALUES = LearnSite.Common.GaugeItems.LevelValues;
    private static readonly string[] LEVEL_LABELS = LearnSite.Common.GaugeItems.LevelLabels;
    private const int LEVEL_MAX = LearnSite.Common.GaugeItems.LevelMax;

    /// <summary>建议最少字数（与 gaugewhole-save.ashx 的 NOTE_MIN 保持一致）</summary>
    private const int NOTE_MIN = 10;

    /// <summary>环形进度的周长（2π × r26），与服务端/前端两边算同一个值</summary>
    private const double RING_C = 163.4;

    /// <summary>组员头像的配色池（背景 / 前景），按**组内序号**取模</summary>
    private static readonly string[,] AV_COLORS = new string[,] {
        { "#eef2ff", "#4338ca" }, { "#fdf2f8", "#be185d" }, { "#ecfeff", "#0e7490" },
        { "#f0fdf4", "#15803d" }, { "#fff7ed", "#c2410c" }, { "#f5f3ff", "#6d28d9" }
    };

    /// <summary>
    /// 组员块的 6 组背景色（已调到"刚能分辨"的极淡档）。
    ///
    /// ⚠ 必须按**组内序号**取，不能按学号取模 —— 学号 1 和 7 会撞成同一个颜色，
    /// 那就失去"每位组员一个底色"的意义了。小组人数一般 ≤ 6，够用；超过就循环。
    /// 用内联 style 写出（不是 CSS 变量）：本系统要兼容不支持 var(--x) 的老浏览器。
    /// </summary>
    private static readonly string[] PSN_BG = new string[] {
        "#f7f9ff", "#fef8fb", "#f4fcfe", "#f8fdf5", "#fffaf2", "#faf7ff"
    };

    private int _lid;
    private int _cid;
    /// <summary>自评末尾的「反思」正文（选填），存 Fselect 的 "N:…" 片段</summary>
    private string _mySelfNote = string.Empty;
    private LearnSite.Model.Cook _cook;

    /// <summary>某位组员：我给 TA 的明细 + 建议</summary>
    private class PeerMine
    {
        public Dictionary<int, int> Sel = new Dictionary<int, int>();
        public string Note = string.Empty;
        public bool Has { get { return Sel.Count > 0 || Note.Length > 0; } }
    }

    /// <summary>
    /// 我**收到**的组内互评（别人给我的）。
    /// 口径是「只要有人评了就显示」—— 与我自己有没有提交无关，
    /// 所以页面一打开（editable 还没提交的态）就应该能看到。
    /// </summary>
    private class PeerGot
    {
        /// <summary>有几位同学评了我（按 Fsid 去重）</summary>
        public int Raters = 0;
        /// <summary>收到的档位片段总数（= 人数 × 每人条目数，按实际收到的算）</summary>
        public int Levels = 0;
        /// <summary>收到的档位合计</summary>
        public int Sum = 0;
        public bool Has { get { return Raters > 0 && Levels > 0; } }
        public double Avg { get { return Levels > 0 ? Sum / (double)Levels : 0; } }
    }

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
            Show();
        }
    }

    private void Show()
    {
        int lid = ToInt(Request.QueryString["lid"]);
        if (lid <= 0)
        {
            LitGauge.Text = Empty("没有找到这节课的评价",
                "地址里缺少评价编号（lid）。请从学案的导航条点「本课评价」进入。");
            return;
        }

        LearnSite.Model.ListMenu menu = null;
        try
        {
            menu = new LearnSite.BLL.ListMenu().GetModel(lid);
        }
        catch
        {
            menu = null;
        }
        if (menu == null)
        {
            LitGauge.Text = Empty("这节课的评价已经不存在了",
                "可能已被老师删除。请回到学案页看看还剩哪些内容。");
            return;
        }
        if (!menu.Ltype.HasValue || menu.Ltype.Value != LearnSite.BLL.GaugeCidReport.WholeLtype)
        {
            LitGauge.Text = Empty("这不是整课评价的入口",
                "请从学案的导航条点「本课评价」进入。");
            return;
        }

        _lid = lid;
        _cid = menu.Lcid.HasValue ? menu.Lcid.Value : 0;
        _cook = new LearnSite.Model.Cook();

        LearnSite.Model.GaugeTask task = null;
        try
        {
            task = new LearnSite.BLL.GaugeTask().GetModelByLid(lid);
        }
        catch
        {
            task = null;
        }

        bool selfOn = task != null && task.Tself.HasValue && task.Tself.Value;
        bool peerOn = task != null && task.Tpeer.HasValue && task.Tpeer.Value;
        if (!selfOn && !peerOn)
        {
            LitGauge.Text = Empty("这节课还没有开放评价",
                "老师可以在「添加课堂内容 → 整课评价」里配置自评条目、决定是否开启组内互评，保存后这里就会出现。");
            return;
        }

        List<string> selfItems = selfOn ? LearnSite.Common.GaugeItems.LoadSelfItems(task) : new List<string>();
        List<string> peerItems = peerOn ? LearnSite.Common.GaugeItems.LoadPeerItems(task) : new List<string>();
        if (selfOn && selfItems.Count == 0) { selfOn = false; }
        if (peerOn && peerItems.Count == 0) { peerOn = false; }
        if (!selfOn && !peerOn)
        {
            LitGauge.Text = Empty("这节课还没有配置评价条目",
                "老师还没有填评价内容，稍后再来看看。");
            return;
        }

        // 组内互评的候选范围 = 本班同组同学。未分组时该区块改成一句提示，不影响自评。
        DataTable mates = new DataTable();
        string peerUnavailable = string.Empty;
        if (peerOn)
        {
            try
            {
                mates = LearnSite.BLL.GaugeReport.GetTeammates(_cook.Sgrade, _cook.Sclass, _cook.Sgroup, _cook.Sid);
            }
            catch
            {
                mates = new DataTable();
            }
            if (mates.Rows.Count == 0)
            {
                peerOn = false;
                peerUnavailable = _cook.Sgroup > 0
                    ? "你的小组里目前只有你一个人，组内互评暂时不用填。"
                    : "你还没有加入小组，组内互评暂时不用填（自评照常提交）。";
            }
        }

        Dictionary<int, int> mySelf = selfOn ? LoadMySelf() : new Dictionary<int, int>();
        Dictionary<string, PeerMine> myPeer = peerOn ? LoadMyPeer() : new Dictionary<string, PeerMine>();

        // 别人给我的互评：**无条件查**。即这节课现在没开互评、或我暂时没被分组，
        // 只要历史上有同学评过我，也应该让学生看到（口径就是"只要有人评了就该显示"）。
        PeerGot got = LoadGot();

        int selfDone = 0;
        for (int i = 1; i <= selfItems.Count; i++)
        {
            if (mySelf.ContainsKey(i)) { selfDone++; }
        }

        // 「已评」= 三个方面都选了 **且** 建议够 10 字 —— 与前端 peerPassed / ashx 的校验同一口径
        int peerDone = 0;
        foreach (DataRow row in mates.Rows)
        {
            string num = row["Snum"] == null ? string.Empty : row["Snum"].ToString().Trim();
            PeerMine pm;
            if (num.Length > 0 && myPeer.TryGetValue(num, out pm)
                && pm.Sel.Count >= peerItems.Count && CountPlain(pm.Note) >= NOTE_MIN)
            {
                peerDone++;
            }
        }

        bool selfOk = !selfOn || (selfItems.Count > 0 && selfDone >= selfItems.Count);
        bool peerOk = !peerOn || (mates.Rows.Count > 0 && peerDone >= mates.Rows.Count);
        bool allDone = selfOk && peerOk && (selfOn || peerOn);

        // ⚠️ 「一提交就锁整页」——学生交完不能再改，这是老师定的口径。
        //
        // 判定看的是「库里有没有我写进去的记录」，不是看完成度：
        // 若按完成度锁，会出现「自评已提交、组评还差一人 → 整页仍可编辑 → 自评被悄悄改掉」这个洞。
        //
        // 顺带删掉了原来的 Request.QueryString["edit"] 后门：
        // 留着等于给了一个改分入口（?edit=1 就能把已提交的页面变回可编辑）。
        bool submitted = (selfOn && mySelf.Count > 0) || (peerOn && peerDone > 0);
        bool editable = !submitted;

        LitGauge.Text = BuildHtml(menu, selfOn, selfItems, mySelf, selfDone,
            peerOn, peerItems, mates, myPeer, peerDone, peerUnavailable, editable, allDone, got);
    }

    // ══════════════ 取「我已填的」 ══════════════

    /// <summary>我在这条整课评价上的自评（序号 → 档位）；顺手把「反思」正文读进 _mySelfNote</summary>
    private Dictionary<int, int> LoadMySelf()
    {
        Dictionary<int, int> map = new Dictionary<int, int>();
        string where = "Flid=" + _lid.ToString()
            + " and Frole=0 and Fnum='" + Esc(_cook.Snum) + "'";
        DataSet ds = Query(where);
        if (ds == null || ds.Tables.Count == 0) { return map; }
        foreach (DataRow row in ds.Tables[0].Rows)
        {
            string fselect = row["Fselect"] == null ? string.Empty : row["Fselect"].ToString();
            foreach (KeyValuePair<int, int> kv in LearnSite.Common.GaugeItems.ParseSelect(fselect))
            {
                map[kv.Key] = kv.Value;
            }
            string note = LearnSite.Common.GaugeItems.ParseNote(fselect);
            if (note.Length > 0) { _mySelfNote = note; }
        }
        return map;
    }

    /// <summary>我给每位组员的互评（被评人学号 → 明细 + 建议）。只认 Fsid=我 的那些行。</summary>
    private Dictionary<string, PeerMine> LoadMyPeer()
    {
        Dictionary<string, PeerMine> map = new Dictionary<string, PeerMine>();
        string where = "Flid=" + _lid.ToString()
            + " and Frole=1 and Fsid=" + _cook.Sid.ToString();
        DataSet ds = Query(where);
        if (ds == null || ds.Tables.Count == 0) { return map; }

        bool hasNum = ds.Tables[0].Columns.Contains("Fnum");
        bool hasSel = ds.Tables[0].Columns.Contains("Fselect");
        if (!hasNum || !hasSel) { return map; }

        foreach (DataRow row in ds.Tables[0].Rows)
        {
            string num = row["Fnum"] == null ? string.Empty : row["Fnum"].ToString().Trim();
            if (num.Length == 0) { continue; }
            string fselect = row["Fselect"] == null ? string.Empty : row["Fselect"].ToString();

            PeerMine pm;
            if (!map.TryGetValue(num, out pm))
            {
                pm = new PeerMine();
                map[num] = pm;
            }
            foreach (KeyValuePair<int, int> kv in LearnSite.Common.GaugeItems.ParseSelect(fselect))
            {
                pm.Sel[kv.Key] = kv.Value;
            }
            string note = LearnSite.Common.GaugeItems.ParseNote(fselect);
            if (note.Length > 0) { pm.Note = note; }
        }
        return map;
    }

    /// <summary>
    /// 别人给我的组内互评：Frole=1 且 Fnum=我的学号 且 Fsid≠我。
    ///
    /// 为什么要排除 Fsid=我：SaveOne 写组评时 Fsid=评价人，正常不会出现"自己评自己"，
    /// 但历史脏数据或手工改库可能留下，排除掉免得把自己的分算进"同学给我的平均"。
    ///
    /// 平均值的分母用**实际收到的档位片段数**（不是 人数 × 条目数）：
    /// 万一有某位同学的记录只写了一半，也不会把平均值拉偏。
    /// </summary>
    private PeerGot LoadGot()
    {
        PeerGot got = new PeerGot();
        string myNum = _cook.Snum == null ? string.Empty : _cook.Snum.Trim();
        if (myNum.Length == 0) { return got; }

        string where = "Flid=" + _lid.ToString()
            + " and Frole=1 and Fnum='" + Esc(myNum) + "'"
            + " and Fsid<>" + _cook.Sid.ToString();
        DataSet ds = Query(where);
        if (ds == null || ds.Tables.Count == 0) { return got; }

        DataTable t = ds.Tables[0];
        if (!t.Columns.Contains("Fselect") || !t.Columns.Contains("Fsid")) { return got; }

        Dictionary<int, bool> raters = new Dictionary<int, bool>();
        foreach (DataRow row in t.Rows)
        {
            string fselect = row["Fselect"] == null ? string.Empty : row["Fselect"].ToString();
            Dictionary<int, int> sel = LearnSite.Common.GaugeItems.ParseSelect(fselect);
            if (sel.Count == 0) { continue; }   // 只写了建议没选档位的行不计入平均

            int fsid = ToInt(row["Fsid"] == null ? string.Empty : row["Fsid"].ToString());
            if (!raters.ContainsKey(fsid)) { raters[fsid] = true; }

            foreach (KeyValuePair<int, int> kv in sel)
            {
                got.Sum += kv.Value;
                got.Levels++;
            }
        }
        got.Raters = raters.Count;
        return got;
    }

    private DataSet Query(string where)
    {
        try
        {
            return new LearnSite.BLL.GaugeFeedback().GetList(where);
        }
        catch
        {
            return null;
        }
    }

    // ══════════════ 渲染 ══════════════

    private string BuildHtml(LearnSite.Model.ListMenu menu,
        bool selfOn, List<string> selfItems, Dictionary<int, int> mySelf, int selfDone,
        bool peerOn, List<string> peerItems, DataTable mates, Dictionary<string, PeerMine> myPeer,
        int peerDone, string peerUnavailable, bool editable, bool allDone, PeerGot got)
    {
        StringBuilder sb = new StringBuilder();

        int nPeer = peerOn ? mates.Rows.Count : 0;
        int total = (selfOn ? 1 : 0) + nPeer;
        bool selfFull = selfOn && selfItems.Count > 0 && selfDone >= selfItems.Count;
        // 注意：这里不能叫 got —— 形参 got 是「同学给我的评价」，同名会 CS0136
        int doneCnt = (selfFull ? 1 : 0) + peerDone;
        int pct = total > 0 ? (int)Math.Round(doneCnt * 100.0 / total) : 0;
        int off = (int)Math.Round(RING_C * (1 - pct / 100.0));

        bool canSubmit = (!selfOn || selfFull) && (!peerOn || (nPeer > 0 && peerDone >= nPeer));

        if (editable)
        {
            sb.Append("<div class=\"cg-form\" data-url=\"")
              .Append(A(ResolveUrl("~/student/gaugewhole-save.ashx")))
              .Append("\" data-lid=\"").Append(_lid)
              .Append("\" data-cid=\"").Append(_cid).Append("\">\n");
        }
        else
        {
            sb.Append("<div class=\"cg-readonly\">\n");
        }

        // ── 头部 ──
        sb.Append("<div class=\"cg-head\"><div class=\"cg-gh-l\">");
        sb.Append("<h1 class=\"cg-gh-t\">").Append(H(PageTitle(menu))).Append("</h1>");
        sb.Append("<div class=\"cg-gh-m\">");
        sb.Append("<span><span class=\"k\">日期</span> ")
          .Append(DateTime.Now.ToString("yyyy-MM-dd")).Append(" ").Append(WeekCn()).Append("</span>");
        sb.Append("<span><span class=\"k\">班级</span> ")
          .Append(_cook.Sgrade).Append(" 年级 ").Append(_cook.Sclass).Append(" 班</span>");
        sb.Append("<span><span class=\"k\">方式</span> ")
          .Append(H(ModeText(selfOn, peerOn, _cook.Sgroup, nPeer))).Append("</span>");
        if (selfOn && selfDone > 0)
        {
            sb.Append("<span><span class=\"k\">当前自评等第</span> <b>")
              .Append(H(GradeOf(SelfAvg(mySelf)))).Append("</b></span>");
        }
        // 「同学给我的平均」与自评等第并列 —— 学生一眼就能把"我怎么看自己"和"同学怎么看我"对上
        if (got != null && got.Has)
        {
            sb.Append("<span><span class=\"k\">同学给我的平均</span> <b style=\"color:#059669\">")
              .Append(H(GotText(got))).Append("</b>（").Append(got.Raters).Append(" 人已评）</span>");
        }
        sb.Append("</div></div>");

        sb.Append("<div class=\"cg-ring\"><svg width=\"64\" height=\"64\" viewBox=\"0 0 64 64\">");
        sb.Append("<circle cx=\"32\" cy=\"32\" r=\"26\" fill=\"none\" stroke=\"#e8edf6\" stroke-width=\"7\"></circle>");
        sb.Append("<circle class=\"cg-ring-arc\" data-c=\"").Append((int)RING_C)
          .Append("\" cx=\"32\" cy=\"32\" r=\"26\" fill=\"none\" stroke=\"#4f46e5\" stroke-width=\"7\"")
          .Append(" stroke-linecap=\"round\" stroke-dasharray=\"").Append((int)RING_C)
          .Append("\" stroke-dashoffset=\"").Append(off).Append("\"></circle>");
        sb.Append("</svg><span class=\"cg-ring-v\">").Append(pct).Append("%</span></div></div>\n");

        // ── 步骤条 ──
        sb.Append("<div class=\"cg-stepper\">");
        if (selfOn)
        {
            string cls = selfFull ? "ok" : (selfDone > 0 ? "cur" : "");
            sb.Append("<span class=\"cg-step ").Append(cls).Append("\" id=\"cg-step-self\" onclick=\"cgJump('cg-sec-self')\">");
            sb.Append("<span class=\"n\">").Append(selfFull ? "&#10003;" : "1").Append("</span>我的自评");
            sb.Append("<span class=\"pg\">").Append(selfDone).Append("/").Append(selfItems.Count).Append(" 项</span></span>");
        }
        if (peerOn)
        {
            bool pok = nPeer > 0 && peerDone >= nPeer;
            string cls = pok ? "ok" : (selfDone > 0 ? "cur" : "");
            sb.Append("<span class=\"cg-step ").Append(cls).Append("\" id=\"cg-step-peer\" onclick=\"cgJump('cg-sec-peer')\">");
            sb.Append("<span class=\"n\">").Append(pok ? "&#10003;" : "2").Append("</span>组内互评");
            sb.Append("<span class=\"pg\">").Append(peerDone).Append("/").Append(nPeer).Append(" 人</span></span>");
        }
        sb.Append("<span class=\"cg-sp\"></span>");
        if (editable)
        {
            sb.Append("<button type=\"button\" class=\"cg-sbtn cg-submit\"")
              .Append(canSubmit ? "" : " disabled=\"disabled\"").Append(">提交本课评价</button>");
            sb.Append("<span class=\"cg-lockhint\">提交后不能再修改</span>");
        }
        else
        {
            sb.Append("<span class=\"cg-lockmark\">&#128274; 已提交 · 不可修改</span>");
        }
        sb.Append("</div>\n");

        // ── 两栏 ──
        sb.Append("<div class=\"cg-grid\"><div class=\"cg-main\">");

        if (!editable)
        {
            sb.Append("<div class=\"cg-done\"><span class=\"ic\">&#10003;</span>");
            sb.Append("<div><div class=\"db-t\">本课评价已提交，不能再修改</div>");
            sb.Append("<div class=\"db-d\">下面两段已转为<b>只读</b>：可以回看你当时选了什么、给同学写了什么建议，但改不了了。如果确实选错了，请找老师处理。</div></div>");
            if (selfOn && selfDone > 0 || got != null && got.Has)
            {
                sb.Append("<div class=\"cg-done-gs\">");
                if (selfOn && selfDone > 0)
                {
                    sb.Append("<div class=\"db-grade\"><b>").Append(H(GradeKey(SelfAvg(mySelf))))
                      .Append("</b><span>我的自评等第</span></div>");
                }
                if (got != null && got.Has)
                {
                    sb.Append("<div class=\"db-grade\"><b style=\"color:#4f46e5\">")
                      .Append(H(GradeKey(got.Avg))).Append("</b><span>同学评我 ")
                      .Append(H(got.Avg.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)))
                      .Append(" 分</span></div>");
                }
                sb.Append("</div>");
            }
            sb.Append("</div>");
        }

        // ① 我的自评
        if (selfOn)
        {
            sb.Append("<div class=\"cg-sec\" id=\"cg-sec-self\">");
            sb.Append("<div class=\"cg-sec-h\"><span class=\"no\">1</span><h3>我的自评</h3>");
            sb.Append("<span class=\"cg-sec-badge\">");
            if (editable)
            {
                sb.Append(selfDone).Append(" / ").Append(selfItems.Count).Append(" 项");
            }
            else
            {
                sb.Append("等第 ").Append(H(GradeOf(SelfAvg(mySelf))));
            }
            sb.Append("</span></div><div class=\"cg-sec-b\">");

            if (editable)
            {
                sb.Append("<div class=\"cg-note\">这节课有 ").Append(selfItems.Count)
                  .Append(" 个方面需要你自己判断。请按<b>这节课的真实表现</b>选，没有做到的地方选「需要加油」也完全没问题 —— 老师看的是你有没有认真想。</div>");
            }
            AppendSelfItems(sb, selfItems, mySelf, editable);

            sb.Append("<div class=\"cg-ta-wrap\"><div class=\"cg-ta-l\">这节课我最大的收获，或者还想改进的一点 <span class=\"cg-opt\">选填</span></div>");
            if (editable)
            {
                sb.Append("<textarea class=\"cg-textarea cg-selfnote\" maxlength=\"400\" placeholder=\"例如：我今天第一次自己看懂了报错提示，原来错在循环里少了一个变量更新。\">")
                  .Append(H(_mySelfNote)).Append("</textarea>");
            }
            else
            {
                sb.Append("<div class=\"cg-readtext\">")
                  .Append(_mySelfNote.Length > 0 ? H(_mySelfNote) : "<span class=\"cg-none\">没有填写</span>")
                  .Append("</div>");
            }
            sb.Append("</div></div></div>\n");
        }

        // ② 组内互评
        if (peerOn)
        {
            sb.Append("<div class=\"cg-sec\" id=\"cg-sec-peer\">");
            sb.Append("<div class=\"cg-sec-h\"><span class=\"no\">2</span><h3>组内互评</h3>");
            sb.Append("<span class=\"cg-sec-badge\">");
            if (editable)
            {
                sb.Append(peerDone).Append(" / ").Append(nPeer).Append(" 人已完成");
            }
            else
            {
                sb.Append("已提交 ").Append(nPeer).Append(" 份");
            }
            sb.Append("</span></div><div class=\"cg-sec-b\">");

            if (editable)
            {
                sb.Append("<div class=\"cg-note\">你在<b>第 ").Append(_cook.Sgroup).Append(" 小组</b>，组里除你之外有 ")
                  .Append(nPeer).Append(" 位同学。每人 ").Append(peerItems.Count)
                  .Append(" 个方面，另加一条建议（<b>建议至少写 ").Append(NOTE_MIN)
                  .Append(" 个字，要具体</b>，不要只写「很好」「加油」）。你写的内容会显示给 TA，但<b>不会显示是你写的</b>。为同一位同学写建议时，请只针对 TA 的真实表现。</div>");
            }

            // 同学给我的平均：只要有人评了就显示（连我自己还没提交时也显示）
            if (got != null && got.Has)
            {
                sb.Append("<div class=\"cg-got\"><span class=\"cg-got-t\">同学给我的平均</span>");
                sb.Append("<b class=\"cg-got-v\">").Append(H(GotText(got))).Append("</b>");
                sb.Append("<span class=\"cg-got-d\">已有 ").Append(got.Raters)
                  .Append(" 位同学评了你</span></div>");
            }

            int pi = 0;
            foreach (DataRow row in mates.Rows)
            {
                AppendPeerBlock(sb, row, peerItems, myPeer, editable, pi);
                pi++;
            }
            sb.Append("</div></div>\n");
        }
        else if (peerUnavailable.Length > 0)
        {
            sb.Append("<div class=\"cg-sec\"><div class=\"cg-sec-h\"><span class=\"no\">2</span><h3>组内互评</h3>");
            sb.Append("<span class=\"cg-sec-badge\">未开放</span></div><div class=\"cg-sec-b\">");
            sb.Append("<div class=\"cg-note\">").Append(H(peerUnavailable)).Append("</div>");
            sb.Append("</div></div>\n");
        }

        // ── 底部提交区 ──
        if (editable)
        {
            sb.Append("<div class=\"cg-foot\">");
            sb.Append("<div class=\"cg-fl\"><div class=\"cg-ft\" id=\"cg-foot-t\">")
              .Append(canSubmit ? "都填好了，可以提交"
                  : "还差一点：" + H(BlockReason(selfOn, selfItems.Count, selfDone, mates, peerItems, myPeer)))
              .Append("</div>");
            sb.Append("<div class=\"cg-fd\" id=\"cg-foot-d\">");
            if (canSubmit)
            {
                sb.Append("提交后这节课的评价就不能再改了。");
            }
            else
            {
                if (selfOn) { sb.Append("自评 ").Append(selfDone).Append("/").Append(selfItems.Count).Append(" 项"); }
                if (selfOn && peerOn) { sb.Append(" · "); }
                if (peerOn) { sb.Append("组内互评 ").Append(peerDone).Append("/").Append(nPeer).Append(" 人"); }
            }
            sb.Append("</div></div>");
            sb.Append("<button type=\"button\" class=\"cg-btn primary cg-submit\"")
              .Append(canSubmit ? "" : " disabled=\"disabled\"").Append(">提交本课评价</button>");
            sb.Append("</div>\n");
            sb.Append("<div class=\"cg-msg\"></div>\n");
        }
        else
        {
            // 只读态的收尾。这里**不给「重新填写」入口**：
            // 本课评价是一次性提交、交完全锁，留个入口等于留个改分入口。
            // 入口在这里断掉的同时，页面判定也不再认 ?edit=1（见上方 editable 的算法）。
            sb.Append("<div class=\"cg-foot\">");
            sb.Append("<div class=\"cg-fl\"><div class=\"cg-ft\">&#10003; 本课评价已提交</div>");
            sb.Append("<div class=\"cg-fd\">这节课的评价已经提交并锁定，<b>提交后不能再修改</b>。如果确实选错了、需要更正，请找老师处理。</div></div>");
            sb.Append("</div>\n");
        }

        sb.Append("</div>");   // .cg-main
        sb.Append(SideHtml(selfOn, selfItems.Count, selfDone, SelfAvg(mySelf), peerOn, nPeer, peerDone));
        sb.Append("</div>\n"); // .cg-grid

        sb.Append("</div>\n"); // .cg-form / .cg-readonly
        return sb.ToString();
    }

    /// <summary>自评条目。editable=false 时只留当时选中的那一档（ron 样式），不做成控件。</summary>
    private void AppendSelfItems(StringBuilder sb, List<string> items,
        Dictionary<int, int> picked, bool editable)
    {
        for (int i = 0; i < items.Count; i++)
        {
            int idx = i + 1;
            int lv;
            picked.TryGetValue(idx, out lv);

            sb.Append("<div class=\"cg-si\" data-idx=\"").Append(idx).Append("\">");
            sb.Append("<div class=\"cg-qt\"><span class=\"cg-ix\">").Append(idx).Append(".</span><span>")
              .Append(H(items[i])).Append("</span></div>");
            sb.Append("<div class=\"cg-ladder\">");

            if (editable)
            {
                for (int v = 1; v <= LEVEL_MAX; v++)
                {
                    sb.Append("<button type=\"button\" class=\"cg-lv").Append(lv == v ? " on" : "")
                      .Append("\" data-v=\"").Append(v).Append("\"><span class=\"s\">")
                      .Append(Stars(v)).Append("</span>").Append(H(LabelOf(v))).Append("</button>");
                }
            }
            else if (lv > 0)
            {
                sb.Append("<button type=\"button\" class=\"cg-lv ron\" disabled=\"disabled\"><span class=\"s\">")
                  .Append(Stars(lv)).Append("</span>").Append(H(LabelOf(lv))).Append("</button>");
            }
            else
            {
                sb.Append("<span class=\"cg-none\">未填写</span>");
            }

            sb.Append("</div></div>\n");
        }
    }

    /// <summary>
    /// 一位组员一块：3 个方面 + 一条建议。
    /// index = 该组员在组内的**位置**（从 0 起），用来分配底色与头像色 ——
    /// 按位置而不是按学号，才能保证同一页里每位组员的颜色都不撞。
    /// </summary>
    private void AppendPeerBlock(StringBuilder sb, DataRow row, List<string> peerItems,
        Dictionary<string, PeerMine> myPeer, bool editable, int index)
    {
        string num = row["Snum"] == null ? string.Empty : row["Snum"].ToString().Trim();
        string name = row["Sname"] == null ? string.Empty : row["Sname"].ToString().Trim();
        if (name.Length == 0) { name = num.Length > 0 ? num : "组员"; }

        PeerMine pm = null;
        if (num.Length > 0) { myPeer.TryGetValue(num, out pm); }
        Dictionary<int, int> sel = pm == null ? new Dictionary<int, int>() : pm.Sel;
        string note = pm == null ? string.Empty : pm.Note;

        bool full = pm != null && sel.Count >= peerItems.Count && CountPlain(note) >= NOTE_MIN;

        int ck = ((index % PSN_BG.Length) + PSN_BG.Length) % PSN_BG.Length;

        // 底色写成内联 style：一来本系统要兼容不支持 CSS 变量的老浏览器，
        // 二来 .cg-psn.done 那条规则里已经不放 background 了，内联不会被它盖掉。
        sb.Append("<div class=\"cg-psn").Append(full ? " done" : "")
          .Append("\" data-num=\"").Append(A(num))
          .Append("\" data-name=\"").Append(A(name))
          .Append("\" style=\"background:").Append(PSN_BG[ck]).Append("\">");
        sb.Append("<div class=\"cg-psn-h\">");
        sb.Append("<span class=\"cg-av\" style=\"background:").Append(AV_COLORS[ck, 0])
          .Append(";color:").Append(AV_COLORS[ck, 1]).Append("\">")
          .Append(H(Avatar(name))).Append("</span>");
        sb.Append("<span class=\"cg-nm\">").Append(H(name)).Append("</span>");
        sb.Append("<span class=\"cg-stt ").Append(full ? "yes" : "no").Append("\">")
          .Append(full ? "&#10003; 已评" : "待评价").Append("</span>");
        sb.Append("</div><div class=\"cg-psn-b\">");

        for (int i = 0; i < peerItems.Count; i++)
        {
            int idx = i + 1;
            int lv;
            sel.TryGetValue(idx, out lv);

            sb.Append("<div class=\"cg-pr\"><span class=\"t\">").Append(H(peerItems[i])).Append("</span>");
            sb.Append("<span class=\"cg-plv\" data-idx=\"").Append(idx).Append("\">");
            if (editable)
            {
                for (int v = 1; v <= LEVEL_MAX; v++)
                {
                    sb.Append("<button type=\"button\" class=\"cg-plv-b").Append(lv == v ? " on" : "")
                      .Append("\" data-v=\"").Append(v)
                      .Append("\" title=\"").Append(A(LabelOf(v))).Append("\">")
                      .Append(Stars(v)).Append("</button>");
                }
            }
            else if (lv > 0)
            {
                sb.Append("<button type=\"button\" class=\"cg-plv-b ron\" disabled=\"disabled\">")
                  .Append(Stars(lv)).Append("</button>");
            }
            else
            {
                sb.Append("<span class=\"cg-none\">未填</span>");
            }
            sb.Append("</span></div>");
        }

        sb.Append("<div class=\"cg-pnote\"><div class=\"cg-plab\">给 ").Append(H(name)).Append(" 的一条建议");
        if (editable)
        {
            sb.Append("<span class=\"cg-req\">必填 · 至少 ").Append(NOTE_MIN).Append(" 字</span>");
        }
        sb.Append("</div>");

        if (editable)
        {
            sb.Append("<textarea maxlength=\"400\" placeholder=\"具体说一件事，例如：你在画三角形的时候先试了边长，这个方法很聪明；如果能把循环次数改成变量就更好了。\">")
              .Append(H(note)).Append("</textarea>");
            int need = NOTE_MIN - CountPlain(note);
            sb.Append("<div class=\"cg-pm\"><span class=\"cg-cnt ").Append(need > 0 ? "req" : "ok").Append("\">")
              .Append(need > 0 ? "还差 " + need + " 个字" : "&#10003; 已够 " + NOTE_MIN + " 字")
              .Append("</span></div>");
        }
        else
        {
            sb.Append("<div class=\"cg-readtext\">")
              .Append(note.Length > 0 ? H(note) : "<span class=\"cg-none\">没有填写</span>")
              .Append("</div>");
        }

        sb.Append("</div></div></div>\n");
    }

    /// <summary>右侧栏四张卡：进度 / 三档说明 / 关于匿名 / 评价说明</summary>
    private string SideHtml(bool selfOn, int selfTotal, int selfDone, double selfAvg,
        bool peerOn, int nPeer, int peerDone)
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("<div class=\"cg-side\" id=\"cg-side\">");

        // ① 进度
        int total = (selfOn ? 1 : 0) + nPeer;
        bool selfFull = selfOn && selfTotal > 0 && selfDone >= selfTotal;
        int pct = total > 0 ? (int)Math.Round(((selfFull ? 1 : 0) + peerDone) * 100.0 / total) : 0;

        sb.Append("<div class=\"cg-pcard\">");
        sb.Append("<div class=\"cg-pcard-h\"><span class=\"cg-pcard-i\">&#10003;</span><h4 class=\"cg-pcard-t\">本课评价进度</h4></div>");
        sb.Append("<div class=\"cg-pcard-b\">");

        if (selfOn)
        {
            sb.Append("<div class=\"cg-pg-row\"><span class=\"n\">① 我的自评</span><span class=\"v\" id=\"cg-tx-self\">")
              .Append(selfDone).Append(" / ").Append(selfTotal).Append(" 项</span></div>");
            sb.Append("<div class=\"cg-bar").Append(selfFull ? " g" : "").Append("\" id=\"cg-bw-self\"><i id=\"cg-bar-self\" style=\"width:")
              .Append(selfTotal > 0 ? (int)Math.Round(selfDone * 100.0 / selfTotal) : 0).Append("%\"></i></div>");
        }
        if (peerOn)
        {
            sb.Append("<div class=\"cg-pg-row\"><span class=\"n\">② 组内互评</span><span class=\"v\" id=\"cg-tx-peer\">")
              .Append(peerDone).Append(" / ").Append(nPeer).Append(" 人</span></div>");
            sb.Append("<div class=\"cg-bar").Append(nPeer > 0 && peerDone >= nPeer ? " g" : "").Append("\" id=\"cg-bw-peer\"><i id=\"cg-bar-peer\" style=\"width:")
              .Append(nPeer > 0 ? (int)Math.Round(peerDone * 100.0 / nPeer) : 0).Append("%\"></i></div>");
        }
        sb.Append("<div class=\"cg-pg-total\">总进度<b id=\"cg-pct-total\">").Append(pct).Append("%</b></div>");
        if (selfOn)
        {
            sb.Append("<div class=\"cg-pg-total\" style=\"border-top:none;padding-top:4px\">当前自评等第<b id=\"cg-side-grade\" style=\"font-size:13px\">")
              .Append(selfDone > 0 ? H(GradeOf(selfAvg)) : "—").Append("</b></div>");
        }
        sb.Append("</div></div>");

        // ② 三档说明
        sb.Append("<div class=\"cg-pcard\">");
        sb.Append("<div class=\"cg-pcard-h\"><span class=\"cg-pcard-i\">&#9733;</span><h4 class=\"cg-pcard-t\">三档是什么意思</h4></div>");
        sb.Append("<div class=\"cg-pcard-b\"><ul class=\"cg-list\">");
        sb.Append("<li><span class=\"sk\">&#9733;</span><span><b>需要加油</b><br>这次还没做到，下次重点改</span></li>");
        sb.Append("<li><span class=\"sk\">&#9733;&#9733;</span><span><b>大部分做到</b><br>基本做到了，个别时候没做到</span></li>");
        sb.Append("<li><span class=\"sk\">&#9733;&#9733;&#9733;</span><span><b>完全做到</b><br>整节课都做到了</span></li>");
        sb.Append("</ul></div></div>");

        // ③ 关于匿名
        sb.Append("<div class=\"cg-pcard\">");
        sb.Append("<div class=\"cg-pcard-h\"><span class=\"cg-pcard-i\">i</span><h4 class=\"cg-pcard-t\">关于匿名</h4></div>");
        sb.Append("<div class=\"cg-pcard-b\"><ul class=\"cg-list tips\">");
        sb.Append("<li><span class=\"sk\">•</span><span>你写的建议会显示给 TA，但<b>不显示是你写的</b></span></li>");
        sb.Append("<li><span class=\"sk\">•</span><span>同学给你的评价，你只看到<b>平均等第和建议列表</b></span></li>");
        sb.Append("<li><span class=\"sk\">•</span><span>给同一位同学三个方面全打满星时，提交前会<b>再确认一次</b></span></li>");
        sb.Append("</ul></div></div>");

        // ④ 评价说明（预览稿这里放的是「往次评价」，那条属于学期成长档案，本版先给口径说明）
        sb.Append("<div class=\"cg-pcard\">");
        sb.Append("<div class=\"cg-pcard-h\"><span class=\"cg-pcard-i\">&#9673;</span><h4 class=\"cg-pcard-t\">这节课评什么</h4></div>");
        sb.Append("<div class=\"cg-pcard-b\"><ul class=\"cg-list tips\">");
        sb.Append("<li><span class=\"sk\">•</span><span>本页评的是<b>整节课</b>的表现，一节课只填一次</span></li>");
        sb.Append("<li><span class=\"sk\">•</span><span>各个操作环节还有各自的评价，在你做活动时<b>右边栏</b>里单独填</span></li>");
        sb.Append("<li><span class=\"sk\">•</span><span>两边的记录学期末会一起折算，作为你的学习过程记录</span></li>");
        sb.Append("</ul></div></div>");

        sb.Append("</div>");
        return sb.ToString();
    }

    // ══════════════ 小工具 ══════════════

    /// <summary>
    /// 页面大标题。老师把 Ltitle 改过就用它；还是默认的「本课评价」时补上学案名，
    /// 免得标题只有四个字、看不出这是哪节课。
    /// </summary>
    private string PageTitle(LearnSite.Model.ListMenu menu)
    {
        string own = menu == null || menu.Ltitle == null ? string.Empty : menu.Ltitle.Trim();
        if (own.Length > 0 && own != "本课评价")
        {
            return own;
        }
        string cname = CourseTitle();
        return cname.Length > 0 ? "本课评价 · " + cname : "本课评价";
    }

    /// <summary>学案标题（取不到就返回空串，不影响页面）</summary>
    private string CourseTitle()
    {
        if (_cid <= 0) { return string.Empty; }
        try
        {
            LearnSite.Model.Courses c = new LearnSite.BLL.Courses().GetModel(_cid);
            if (c != null && c.Ctitle != null) { return c.Ctitle.Trim(); }
        }
        catch
        {
        }
        return string.Empty;
    }

    /// <summary>未填完时给底部的一句原因（与前端 blockReason 同口径）</summary>
    private string BlockReason(bool selfOn, int selfTotal, int selfDone,
        DataTable mates, List<string> peerItems, Dictionary<string, PeerMine> myPeer)
    {
        if (selfOn && selfDone < selfTotal)
        {
            return "自评还有 " + (selfTotal - selfDone).ToString() + " 项没选";
        }
        if (mates != null)
        {
            foreach (DataRow row in mates.Rows)
            {
                string num = row["Snum"] == null ? string.Empty : row["Snum"].ToString().Trim();
                string name = row["Sname"] == null ? string.Empty : row["Sname"].ToString().Trim();
                if (name.Length == 0) { name = num; }
                PeerMine pm;
                int has = 0;
                string note = string.Empty;
                if (num.Length > 0 && myPeer.TryGetValue(num, out pm))
                {
                    has = pm.Sel.Count;
                    note = pm.Note;
                }
                if (has < peerItems.Count) { return name + " 的互评还有没选的项"; }
                if (CountPlain(note) < NOTE_MIN) { return "给 " + name + " 的建议还差 " + (NOTE_MIN - CountPlain(note)).ToString() + " 个字"; }
            }
        }
        return "";
    }

    /// <summary>已选档位的平均值（只算已选的）</summary>
    private static double SelfAvg(Dictionary<int, int> map)
    {
        int sum = 0, n = 0;
        foreach (KeyValuePair<int, int> kv in map)
        {
            if (kv.Value > 0) { sum += kv.Value; n++; }
        }
        return n > 0 ? (double)sum / n : 0;
    }

    /// <summary>
    /// 「同学给我的平均」的一句话，例：2.7 分 · B 良好。
    /// 还没人评时返回空串 —— 调用方据此整块不渲染（口径就是「有人评了才显示」）。
    /// 用 InvariantCulture 格式化，避免个别环境的数字本地化把小数点变成逗号。
    /// </summary>
    private static string GotText(PeerGot got)
    {
        if (got == null || !got.Has) { return string.Empty; }
        return got.Avg.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)
            + " 分 · " + GradeOf(got.Avg);
    }

    /// <summary>等第（只给学生看等第，不给百分数）</summary>
    private static string GradeOf(double avg)
    {
        if (avg >= 2.6) { return "A 优秀"; }
        if (avg >= 2.0) { return "B 良好"; }
        if (avg >= 1.3) { return "C 合格"; }
        return "D 待努力";
    }

    /// <summary>只取等第字母，给只读横幅的大字用</summary>
    private static string GradeKey(double avg)
    {
        string g = GradeOf(avg);
        return g.Length > 0 ? g.Substring(0, 1) : "—";
    }

    /// <summary>评价方式的一句话</summary>
    private static string ModeText(bool selfOn, bool peerOn, int group, int nPeer)
    {
        if (selfOn && peerOn) { return "学生自评 + 第 " + group + " 小组组内互评（" + nPeer + " 人）"; }
        if (selfOn) { return "学生自评"; }
        return "第 " + group + " 小组组内互评（" + nPeer + " 人）";
    }

    /// <summary>档位星数：1 → ★，2 → ★★，3 → ★★★</summary>
    private static string Stars(int v)
    {
        if (v >= 3) { return "&#9733;&#9733;&#9733;"; }
        if (v == 2) { return "&#9733;&#9733;"; }
        if (v == 1) { return "&#9733;"; }
        return "";
    }

    /// <summary>档位文案（走 GaugeItems 的唯一口径）</summary>
    private static string LabelOf(int v)
    {
        string s = LearnSite.Common.GaugeItems.LevelLabel(v);
        return s.Length > 0 ? s : "";
    }

    /// <summary>头像里的字：取姓名最后一个字，英文名取首字母</summary>
    private static string Avatar(string name)
    {
        if (name == null || name.Length == 0) { return "?"; }
        return name.Substring(name.Length - 1, 1);
    }

    /// <summary>去掉空白后的字数（与前端 replace(/\s/g,"") 同口径）</summary>
    private static int CountPlain(string s)
    {
        if (string.IsNullOrEmpty(s)) { return 0; }
        int n = 0;
        for (int i = 0; i < s.Length; i++)
        {
            if (!char.IsWhiteSpace(s[i])) { n++; }
        }
        return n;
    }

    private static string WeekCn()
    {
        string[] w = new string[] { "星期日", "星期一", "星期二", "星期三", "星期四", "星期五", "星期六" };
        return w[(int)DateTime.Now.DayOfWeek];
    }

    private static string Empty(string title, string text)
    {
        return "<div class=\"cg-empty\"><h3>" + H(title) + "</h3><p>" + H(text) + "</p></div>";
    }

    private static string H(string s)
    {
        return HttpUtility.HtmlEncode(s == null ? string.Empty : s);
    }

    private static string A(string s)
    {
        return HttpUtility.HtmlAttributeEncode(s == null ? string.Empty : s);
    }

    private static string Esc(string s)
    {
        return s == null ? string.Empty : s.Replace("'", "''");
    }

    private static int ToInt(string value)
    {
        int n;
        if (int.TryParse(value, out n)) { return n; }
        return 0;
    }
}
