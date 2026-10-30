using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using LearnSite.Common;
using LearnSite.DBUtility;   // DbHelperSQL 在这个命名空间（不是 LearnSite.Common）

namespace LearnSite.BLL
{
    /// <summary>
    /// 课堂评价汇总 · 取数与计算（教师端 gaugesum / gaugeterm、学生端 mycoursegauge 共用）。
    ///
    /// 分两层：
    ///   GaugeCidReport —— 一个学案的评价数据快照。一次取数、N 个学生复用，
    ///                     避免"每个学生把 6 个环节再查一遍"的 N+1。
    ///   GaugeReport    —— 静态工具：名单、学期附加分、测评基准等零散查询。
    ///
    /// 数据来源（全部已核对字段）：
    ///   自评      GaugeFeedback(Frole=0, Flid=环节, Fnum=学号, Fscore=合计, Fselect="序号:档位")
    ///   组内互评  GaugeFeedback(Frole=1 且 Fwid 为空或 0)  ← Fwid>0 的是作品互评，不进汇总
    ///             ⚠️ 自评写入端(student/gauge-save.ashx)写的是 Fwid=0，不是 NULL；
    ///                老作品互评才是 Fwid=Wid>0。所以判定必须写成「is null or =0」，
    ///                只写「is null」会把全部自评记录漏掉（自评主体恒为空）。
    ///   作品师评  Works(Wlid=环节, Wscore=12/10/8/6/4/2, Wcheck, Wdscore=手填加分)
    ///   测评      Solves(Vcid=学案, Vscore) ／ 满分取 Problems(Pcid=学案).Sum(Pscore)
    ///   附加分    Students(Stxtform 表单 / Spscore 讨论 / Sattitude 行为习惯) —— 学期累计
    ///   单元      ListMenu(Lcid=学案, Ltype=41 为整课评价)
    /// </summary>
    public class GaugeCidReport
    {
        /// <summary>整课评价的 Ltype</summary>
        public const int WholeLtype = 41;

        public int Cid;

        /// <summary>数据口径的年级 / 班级；0 = 整个学案口径（不分班）。见 <see cref="ScopeByNum"/></summary>
        public int Grade;
        public int Klass;

        public DataTable Units;
        public List<GaugeUnitInfo> UnitList = new List<GaugeUnitInfo>();

        /// <summary>整课单元 Lid；0 = 本学案没有整课评价</summary>
        public int WholeLid;

        /// <summary>学号 → 环节Lid → {得分, 满分}（自评 / 组内互评）</summary>
        public Dictionary<string, Dictionary<int, double[]>> Self = new Dictionary<string, Dictionary<int, double[]>>();
        public Dictionary<string, Dictionary<int, double[]>> Peer = new Dictionary<string, Dictionary<int, double[]>>();

        /// <summary>学号 → { Σ得分率份额, 件数, ΣG溢出分, Σ手填加分 }</summary>
        public Dictionary<string, double[]> Works = new Dictionary<string, double[]>();

        /// <summary>作品原始行（Wnum / Wlid / Wscore / Wcheck），供环节级统计用</summary>
        public DataTable WorksRaw = new DataTable();

        /// <summary>
        /// 本学案是否**配置了可提交作品的环节**（学案级事实，`ListMenu.Lxid → Mission.Mupload`）。
        ///
        /// 为什么要这个标记（v15 修的致命口径问题）：
        ///   原来作品的份额只看「这个学生有没有已评作品」—— 没评就把 3 份份额转移/归一化掉，
        ///   于是**不交作业的人分母反而更小、分数比交了作业的人还高**。
        ///   学案一旦有作业，作品就是一个**该学案所有人共有的主体**，权重必须人人一致：
        ///     已评 → 按等级折算；交了没批 → 默认分（GaugeConfig.WorkPendingScore）；没交 → 0。
        ///   学案没有任何作业时 <c>HasWork = false</c>，作品权重才允许为 0（走原来的缺项规则）。
        /// </summary>
        public bool HasWork;

        // ══════════════ 收集表（qf）计入作品 · 迁移 1.9.3.1 ══════════════

        /// <summary>
        /// 本学案「配了可提交作品的环节」数（<c>ListMenu(Lshow=1) ⋈ Mission(Mdelete=0, Mupload=1)</c>）。
        /// 逐件结算时，它是应交件数的一部分。
        /// </summary>
        public int WorkUnitSlots;

        /// <summary>
        /// 本学案「勾了计入评价、且填了满分」的收集表数量 —— **每张表算一件作品**。
        /// 0 = 本学案没有任何 qf 参与计分 ⇒ 一律走老口径，分数与改造前逐位一致。
        /// （勾了开关但没填满分的表不算：宁可不算，也不能拿一个错误的满分把全班算歪。）
        /// </summary>
        public int QfSlotCount;

        /// <summary>
        /// 应交作品件数 = 作品环节数 + qf 计入件数（**全班一致**）。
        /// 仅当 <see cref="QfSlotCount"/> &gt; 0 时才有值；为 0 表示走老口径（现状算法）。
        ///
        /// ⚠️ 为什么需要它：老口径的分母是「该生实际有已评作品的件数」—— 逐人累加（<c>arr[1] += 1</c>），
        ///    于是**交得少的人分母更小、反而占便宜**；v15 只修了"一件都没交→0"，没修"少交一件"。
        ///    逐件结算把分母换成"应交件数"，全班一致，少交一件就少一件的分。
        /// </summary>
        public int WorkSlots;

        /// <summary>学号 → (Wlid → 该件的得分率 0~100)。仅逐件结算（新口径）下填充</summary>
        private Dictionary<string, Dictionary<int, double>> _workByUnit = new Dictionary<string, Dictionary<int, double>>();

        /// <summary>学号 → (qid → 该件的得分率 0~100)。仅逐件结算（新口径）下填充</summary>
        private Dictionary<string, Dictionary<int, double>> _qfByUnit = new Dictionary<string, Dictionary<int, double>>();

        /// <summary>应交作品环节的 Lid 清单（逐件结算时遍历它数"这一件交没交"）</summary>
        private List<int> _slotLids = new List<int>();

        /// <summary>参与计分的收集表 qid 清单（**一张表 = 一件作品**）</summary>
        private List<int> _qfQids = new List<int>();

        /// <summary>
        /// 参与计分的收集表清单（qid / 表名 / 满分），与 <see cref="QfSlotCount"/> 同长度。
        /// 给教师端把「这一件的分从哪来」摊开看，**不参与任何计分**。
        /// </summary>
        public List<QfSlot> QfSlots = new List<QfSlot>();

        /// <summary>
        /// 学号 → (qid → 该生在这张表的**原始得分**)。
        /// 只放"已提交且支架判过分"的行；查不到 = 没提交 / 没判分 ⇒ 该件按 0 分计，与逐件结算同一口径。
        /// 与 <see cref="_qfByUnit"/> 是同一批数据的两种粒度：那边存折算率（计分用），这里存原始分（展示用）。
        /// </summary>
        private Dictionary<string, Dictionary<int, int>> _qfRawScore = new Dictionary<string, Dictionary<int, int>>();

        /// <summary>
        /// 「学号|qid」集合：该生在这张收集表上**有提交记录**（不管支架判没判分）。
        ///
        /// 为什么要与 <see cref="_qfRawScore"/> 分开：Dscore 为 NULL 表示"交了但支架没判分"，
        /// 与"得 0 分"是两回事 —— 分母上都按 0 参与，但教师端要能看出是哪种，不能显示成「0 / 18」。
        /// </summary>
        private HashSet<string> _qfSubmit = new HashSet<string>();

        /// <summary>「已提交作品」的学号集合（本学案范围内，按<see cref="ScopeByNum"/>收口）</summary>
        private HashSet<string> _submitted = new HashSet<string>();

        /// <summary>
        /// 素养维度聚合：学号 → 维度 → { Σ档位, 条目数 }。
        /// 自评与互评**分开存** —— 定稿口径要求「先在来源内部按维度取均值，
        /// 再对来源取平均」；混在一起算会把互评的权重放大（互评通常只有 3 条、自评 6 条）。
        /// 只有「在轴清单里」的维度才进得来，未归类的条目一律不计。
        /// </summary>
        public Dictionary<string, Dictionary<string, double[]>> SelfDims = new Dictionary<string, Dictionary<string, double[]>>();
        public Dictionary<string, Dictionary<string, double[]>> PeerDims = new Dictionary<string, Dictionary<string, double[]>>();

        /// <summary>
        /// 学号 → 逐条明细（细目表用）。与 SelfDims / PeerDims 是同一批数据的不同粒度：
        /// 这里保留到条目级，聚合那两个只存 {Σ档位, 条数}。
        /// </summary>
        public Dictionary<string, List<GaugePick>> PickMap = new Dictionary<string, List<GaugePick>>();

        /// <summary>学号 → { 测评得分, 测评满分 }</summary>
        public Dictionary<string, double[]> Survey = new Dictionary<string, double[]>();

        /// <summary>测评满分基准（Problems 该学案题目分值和；取不到时为 0，回退到全班的最高得分）</summary>
        public double SurveyBase;

        // ══════════════ 取数 ══════════════

        public static GaugeCidReport Load(int cid)
        {
            return Load(cid, 0, 0);
        }

        /// <summary>
        /// 取一个学案的评价数据快照。
        /// grade / klass 传 0 = 「整学案口径」，不分班（旧行为，gaugesum 之外的调用方保持不变）；
        /// 传了具体值 = 只统计该班学生的数据。
        ///
        /// ⚠️ 圈学生必须用「学号 in (select Snum from Students where Sgrade=@G and Sclass=@C)」，
        ///    <b>不能</b>用 Works.Wgrade / Works.Wclass —— 那是**提交当时的班级**，
        ///    学生升班之后不再更新，会把上一届占着同一个班号的旧作品串进来。
        ///    实测学案 24202 的「绘制流程图」按 Wgrade/Wclass 统计 5-5 是 55 件，
        ///    按学生表当前班级只有 30 件 —— 差的 25 件是现在读 6 年级那批同学去年交的。
        ///    LearnSite 自己的 Dal/Works.cs 也是用「Wnum in (select Snum from Students ...)」这个口径。
        /// </summary>
        public static GaugeCidReport Load(int cid, int grade, int klass)
        {
            GaugeCidReport r = new GaugeCidReport();
            r.Cid = cid;
            r.Grade = grade;
            r.Klass = klass;
            r.LoadUnits();
            r.LoadWorkFlag();
            r.LoadGaugeFeedback();
            // ⚠️ 顺序要紧：LoadQfScores 必须在 LoadWorks 之前 ——
            //    它把「本学案一共有几件应交作品」（WorkSlots）先定下来，LoadWorks 才知道按哪套口径结算。
            r.LoadQfScores();
            r.LoadWorks();
            r.LoadSurvey();
            return r;
        }

        /// <summary>
        /// 判定本学案「有没有配可提交作品的环节」→ <see cref="HasWork"/>。
        ///
        /// 主判据：`ListMenu.Lxid → Mission.Mid`，要求该环节 <c>Lshow=1</c>（已发布给学生）、
        /// Mission <c>Mdelete=0</c> 且 <c>Mupload=1</c>（允许上传作品）。
        /// 兜底：万一 Mission 表结构不同/缺失（老库），退化为「本学案环节下有没有任何 Works 行」——
        /// 有学生交过就说明确实布置了作业。
        ///
        /// ⚠️ 这是**学案级**判断，**不按班收口**：同一个学案在不同班上课，作品主体的权重必须一样，
        /// 否则同一位学生的总评会因为换班而变。
        /// </summary>
        private void LoadWorkFlag()
        {
            HasWork = false;
            SqlParameter[] ps = { new SqlParameter("@Cid", SqlDbType.Int) { Value = Cid } };

            try
            {
                string sql = @"
select count(1)
from ListMenu m
inner join Mission mi on mi.Mid = m.Lxid
where m.Lcid = @Cid
  and m.Lshow = 1
  and mi.Mdelete = 0
  and mi.Mupload = 1";
                object n = DbHelperSQL.GetSingle(sql, ps);
                if (n != null)
                {
                    // 顺手记下环节数：逐件结算时它是「应交件数」的一部分（分母）
                    WorkUnitSlots = Convert.ToInt32(n);
                    if (WorkUnitSlots > 0) { HasWork = true; return; }
                }
            }
            catch
            {
                // Mission 表在老库可能字段不同 —— 落到下面的兜底
            }

            try
            {
                string sql = @"
select count(1)
from Works w
where w.Wlid in (select Lid from ListMenu where Lcid = @Cid)";
                object n = DbHelperSQL.GetSingle(sql, ps);
                if (n != null && Convert.ToInt32(n) > 0) { HasWork = true; }
            }
            catch
            {
                HasWork = false;   // 两路都问不出来 → 按「没有作业」处理（保持旧行为）
            }
        }

        /// <summary>
        /// 追加「只算本班学生」的过滤片段，学号列名由调用方给（GaugeFeedback 用 Fnum、Works 用 Wnum）。
        /// Grade / Klass 都是 int（来自年级班级下拉）且是代码里写死的字段，拼进 SQL 不存在注入问题；
        /// 任一为 0 表示不分班，返回空串。
        /// </summary>
        private string ScopeByNum(string numCol)
        {
            if (Grade <= 0 || Klass <= 0) { return ""; }
            return " and " + numCol + " in (select Snum from Students where Sgrade="
                 + Grade.ToString() + " and Sclass=" + Klass.ToString() + ")";
        }

        /// <summary>
        /// 单元 = 该学案**已发布给学生**（Lshow=1）的、且有评价意义的那几行：
        ///
        ///   整课评价行        Ltype=41
        ///   配了评价的环节    GaugeTask 有记录（Tself / Tpeer 由此而来）
        ///   收了作品的环节    Works.Wlid 命中 —— 这类环节通常**没有**评价配置，
        ///                     但作品上有师评等级 Wscore，漏掉它「师评」整列就是空白
        ///   有讨论回复的环节  TopicReply.Rlid 命中
        ///
        /// ⚠️ 两个坑，都是拿学案 24202「流程图描述算法」实测出来的：
        ///   1) 不能只看 GaugeTask。「绘制流程图」环节没配自评/互评，却有 280 份作品，
        ///      老写法把它排除在外 → 环节一览里根本没有这一行、师评一分都看不到。
        ///   2) 必须过滤 Lshow。导航里隐藏的栏目（学生根本走不到）如果留着历史 GaugeTask 记录，
        ///      会被当成"环节"混进来 —— 该学案就多出「测试」「测试活动」两个学生没走过的环节。
        /// </summary>
        private void LoadUnits()
        {
            string head = @"
select m.Lid, m.Ltitle, m.Ltype, m.Lxid, m.Lshow, m.Lsort,
       ISNULL(t.Tid,0) as Tid,
       ISNULL(t.Tself,0) as Tself,
       ISNULL(t.Tpeer,0) as Tpeer,
       ISNULL(t.TselfGid,0) as TselfGid,
       ISNULL(t.TpeerGid,0) as TpeerGid,
       t.TselfItems, t.TpeerItems
from ListMenu m
left join GaugeTask t on t.Tid = (select min(Tid) from GaugeTask where Tlid = m.Lid)
where m.Lcid = @Cid
  and m.Lshow = 1";

            SqlParameter[] ps = { new SqlParameter("@Cid", SqlDbType.Int) { Value = Cid } };

            string sql = head + @"
  and (m.Ltype = 41 or t.Tid is not null
       or exists (select 1 from Works w where w.Wlid = m.Lid)
       or exists (select 1 from TopicReply r where r.Rlid = m.Lid))
order by m.Lsort asc";
            try
            {
                Units = DbHelperSQL.Query(sql, ps).Tables[0];
            }
            catch
            {
                // 老库缺 Works.Wlid 或 TopicReply.Rlid → 退回「只看整课与评价配置」
                Units = DbHelperSQL.Query(head + @"
  and (m.Ltype = 41 or t.Tid is not null)
order by m.Lsort asc", ps).Tables[0];
            }

            foreach (DataRow row in Units.Rows)
            {
                GaugeUnitInfo u = new GaugeUnitInfo();
                u.Lid = ToInt(row["Lid"]);
                u.Title = row["Ltitle"] == DBNull.Value ? "" : row["Ltitle"].ToString().Trim();
                u.Ltype = ToInt(row["Ltype"]);
                u.Lxid = ToInt(row["Lxid"]);
                u.Sort = ToInt(row["Lsort"]);
                u.Tself = ToBool(row["Tself"]);
                u.Tpeer = ToBool(row["Tpeer"]);
                u.TselfGid = ToInt(row["TselfGid"]);
                u.TpeerGid = ToInt(row["TpeerGid"]);
                u.TselfItems = row["TselfItems"] == DBNull.Value ? "" : row["TselfItems"].ToString();
                u.TpeerItems = row["TpeerItems"] == DBNull.Value ? "" : row["TpeerItems"].ToString();
                u.SelfItemsList = ItemsOf(u.TselfGid, u.TselfItems);
                u.SelfItemCount = u.SelfItemsList.Count;
                u.PeerItemsList = ItemsOf(u.TpeerGid, u.TpeerItems);
                u.PeerItemCount = u.PeerItemsList.Count;
                if (u.PeerItemCount <= 0)
                {
                    // 与 GaugeItems.LoadPeerItems 同口径：组评没单配条目就沿用自评
                    u.PeerItemCount = u.SelfItemCount;
                    u.PeerItemsList = u.SelfItemsList;
                }

                if (u.IsWhole && WholeLid == 0) WholeLid = u.Lid;
                UnitList.Add(u);
            }
        }

        /// <summary>
        /// 自评 / 组内互评记录。
        /// 用「Fwid 为空或 0」排除作品互评（作品互评的 Fwid = Works.Wid > 0）。
        /// ⚠️ 不能只写 Fwid is null：自评写入端写的是 Fwid=0，会把自评整批漏掉。
        /// </summary>
        private void LoadGaugeFeedback()
        {
            string sql = @"
select Flid, Fnum, Fselect, Fscore, ISNULL(Frole,1) as Frole
from GaugeFeedback
where Fcid = @Cid
  and (Fwid is null or Fwid = 0)
  and Flid is not null and Flid > 0
  and Fnum is not null" + ScopeByNum("Fnum");
            SqlParameter[] ps = { new SqlParameter("@Cid", SqlDbType.Int) { Value = Cid } };
            DataTable dt = DbHelperSQL.Query(sql, ps).Tables[0];

            foreach (DataRow row in dt.Rows)
            {
                int lid = ToInt(row["Flid"]);
                GaugeUnitInfo u = FindUnit(lid);
                if (u == null) continue;      // 环节已被删除或不属于本学案

                string num = row["Fnum"].ToString().Trim();
                if (num.Length == 0) continue;

                int role = ToInt(row["Frole"]);
                if (role != 0 && role != 1) continue;   // 2=教师评价，暂不进本汇总

                int itemCount = role == 0 ? u.SelfItemCount : u.PeerItemCount;
                if (itemCount <= 0) continue;           // 没配条目 → 无法折算

                double got = ToDouble(row["Fscore"]);
                if (got <= 0)
                {
                    // Fscore 为空/0 时回退到解析 Fselect（"1:3|2:2"求和）
                    got = SumSelect(row["Fselect"] == DBNull.Value ? "" : row["Fselect"].ToString());
                }
                if (got <= 0) continue;

                Dictionary<string, Dictionary<int, double[]>> bucket = role == 0 ? Self : Peer;
                Accumulate(bucket, num, lid, got, itemCount * GaugeItems.LevelMax);

                string fsel = row["Fselect"] == DBNull.Value ? "" : row["Fselect"].ToString();

                // v22：同一个循环里把逐条档位按素养维度归集（复用已缓存的条目列表，不多查库）
                AccumulateDims(role == 0 ? SelfDims : PeerDims, num, u, role, fsel);

                // v22：同时留一份条目级明细，学生端的「本课评价细目」要用
                List<GaugePick> pk;
                if (!PickMap.TryGetValue(num, out pk))
                {
                    pk = new List<GaugePick>();
                    PickMap[num] = pk;
                }
                AddPicks(pk, u, role, fsel);
            }
        }

        /// <summary>
        /// 作品（师评等级 + 手填加分）。作品互评 Wfscore/Wvote 不进汇总，只做热度。
        ///
        /// ⚠️ 学案可以跨班发布（一个学案挂在多个班的 Rcid 上），所以
        ///    「一个班的作品数 / 师评率」必须按该班学生收口 —— 否则 46 人的班
        ///    会显示出 9 个班合计的 276 件作品、师评率也被别的班带着走。
        ///    收口用的是学生表的**当前**班级，理由见 <see cref="Load(int,int,int)"/>。
        /// </summary>
        private void LoadWorks()
        {
            string sql = @"
select w.Wnum, w.Wlid, ISNULL(w.Wscore,0) as Wscore, ISNULL(w.Wcheck,0) as Wcheck,
       ISNULL(w.Wdscore,0) as Wdscore
from Works w
where w.Wlid in (select Lid from ListMenu where Lcid = @Cid)" + ScopeByNum("w.Wnum");
            SqlParameter[] ps = { new SqlParameter("@Cid", SqlDbType.Int) { Value = Cid } };
            DataTable dt;
            try
            {
                dt = DbHelperSQL.Query(sql, ps).Tables[0];
            }
            catch
            {
                return;   // 老库缺 Wlid 列时静默跳过，作品主体按"无数据"处理
            }
            WorksRaw = dt;

            // ⚠️ 两套口径，按学案收口：
            //    本学案有 qf 表参与计分（WorkSlots > 0）→ **逐件结算**（新）
            //    否则                                   → 老算法，一个字不改
            //    作品率是每次打开页面**实时算**的（库里不存"成绩"），所以要让 244 个老学案的
            //    历史分数"不动"，只能靠这个分支。
            bool slotMode = WorkSlots > 0;

            foreach (DataRow row in dt.Rows)
            {
                string num = row["Wnum"] == DBNull.Value ? "" : row["Wnum"].ToString().Trim();
                if (num.Length == 0) continue;

                // 只要这个学号在本学案的环节下有过作品行，就算「交过」——
                // 后面 WorkRateEff 用它区分「交了没批（给默认分）」与「压根没交（0 分）」。
                _submitted.Add(num);

                int wscore = ToInt(row["Wscore"]);

                // Wcheck 是 bit 列。老写法 ToInt(row["Wcheck"]) 读 bit 会静默返回 0，
                // 效果 =「0 分的作品一律当没批」⇒ 老师明确给 0 分的那一件反而拿到 70%。
                // 全库有 170 件这种（老师点评过、给了 0 分）。
                //
                // ⚠️ 这个修正**只在逐件结算（新口径）下生效**：老学案要求分数逐位不变，
                //    而那 170 件散布在 4 个环节，全量修会让那些学案的历史分数发生变化。
                bool wcheck = slotMode ? ToBool(row["Wcheck"]) : (ToInt(row["Wcheck"]) == 1);

                double[] arr = GetOrAdd(Works, num);
                double? rate = GaugeScore.WorkRate(wscore, wcheck);
                if (rate.HasValue)
                {
                    arr[0] += rate.Value;
                    arr[1] += 1;
                }
                arr[2] += GaugeScore.WorkOverflow(wscore);        // G 溢出的 2 分
                arr[3] += ToDouble(row["Wdscore"]);                // 教师手填加分

                if (slotMode)
                {
                    // 逐件记账。同一 (学号, 环节) 有多行时**只留率最高的一件** —— 一件作品只算一次。
                    // 真库有 768 组这种重复行，很分散（每案 2~6 组），学案 24205 没有。
                    // 老口径是"每行都累加"（等价于按行加权），逐件结算必须去重。
                    // 没批（rate 为 null）= 交了但老师还没看 ⇒ 按 PendingWorkRate（默认 70%）计。
                    int wlid = ToInt(row["Wlid"]);
                    if (wlid > 0)
                        PutUnit(_workByUnit, num, wlid, rate.HasValue ? rate.Value : PendingWorkRate);
                }
            }
        }

        /// <summary>
        /// 逐件记账：同一件只留**率最高**的一次。
        /// 取最高而不是最后一条 —— 同一环节多次提交时用最好的成绩算，最不冤枉学生，
        /// 也与"老师批改后再覆盖"的直觉一致。
        /// </summary>
        /// <returns>true = 本次被采纳（首次登记、或率比原来高）。调用方用它同步原始分，
        /// 保证「7 / 18」这个原始分与参与计分的那个率**出自同一条记录**。</returns>
        private static bool PutUnit(Dictionary<string, Dictionary<int, double>> map, string num, int unitId, double rate)
        {
            Dictionary<int, double> byUnit;
            if (!map.TryGetValue(num, out byUnit))
            {
                byUnit = new Dictionary<int, double>();
                map[num] = byUnit;
            }
            double old;
            if (!byUnit.TryGetValue(unitId, out old) || rate > old)
            {
                byUnit[unitId] = rate;
                return true;
            }
            return false;
        }

        /// <summary>
        /// 取本学案「计入评价」的收集表数据（迁移 1.9.3.1）。
        ///
        /// 只认「勾了 Qaswork=1 **且** 填了 Qfull&gt;0」的表 —— 勾了但没填满分的不算：
        /// 宁可这张表不参与，也不能拿一个错误的满分把全班分数算歪。
        ///
        /// 顺带定下 <see cref="WorkSlots"/>（应交件数）。它决定 <see cref="LoadWorks"/> 走哪套口径，
        /// 所以本方法**必须在 LoadWorks 之前**调用。
        /// </summary>
        private void LoadQfScores()
        {
            QfSlotCount = 0;
            WorkSlots = 0;
            _qfByUnit.Clear();
            _qfQids.Clear();
            _slotLids.Clear();
            QfSlots.Clear();
            _qfRawScore.Clear();
            _qfSubmit.Clear();
            if (Cid <= 0) return;

            try
            {
                // ① 参与计分的表清单（Qaswork=1 且 Qfull>0）—— 一张表 = 一件作品
                //    顺手带出 Qtitle / Qfull：教师端要按表名把「这一件」摆出来（只展示，不计分）。
                //    v49：再带出它挂在学案里的序号（ListMenu Ltype=40 那一行的 Lsort）——
                //    教师端要把这一行插回「学案正常顺序」，不能再一律缀在所有环节之后。
                SqlParameter[] ps = { new SqlParameter("@Cid", SqlDbType.Int) { Value = Cid } };
                DataTable tasks = DbHelperSQL.Query(
                    "select f.Qid, ISNULL(f.Qtitle,'') as Qtitle, ISNULL(f.Qfull,0) as Qfull, " +
                    "ISNULL((select min(m.Lsort) from ListMenu m " +
                    "        where m.Lcid = f.Qcid and m.Ltype = 40 and m.Lxid = f.Qid), 0) as Qsort " +
                    "from QfTask f where f.Qcid=@Cid and f.Qaswork=1 and f.Qfull>0 " +
                    "order by Qsort, f.Qid", ps).Tables[0];
                foreach (DataRow row in tasks.Rows)
                {
                    int qid = ToInt(row["Qid"]);
                    if (qid <= 0) continue;
                    _qfQids.Add(qid);
                    QfSlot slot = new QfSlot();
                    slot.Qid = qid;
                    slot.Title = row["Qtitle"] == DBNull.Value ? "" : row["Qtitle"].ToString().Trim();
                    slot.Full = ToInt(row["Qfull"]);
                    slot.Sort = ToInt(row["Qsort"]);
                    QfSlots.Add(slot);
                }
                QfSlotCount = _qfQids.Count;
                if (QfSlotCount <= 0)
                    return;   // 本学案没有 qf 参与计分 ⇒ 保持 WorkSlots=0，LoadWorks 走老口径

                // ② 这些表的提交分数。Dscore 为 NULL = 交了但支架没判分 ⇒ 该件按 0 分参与分母
                //    （0 与"查不到这一件"在逐件结算里等价，都是加 0）。
                DataSet ds = new LearnSite.BLL.QfData().GetScoreByCid(Cid, Grade, Klass);
                DataTable dt = ds == null ? null : ds.Tables[0];
                if (dt != null)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        string num = row["Dsnum"] == DBNull.Value ? "" : row["Dsnum"].ToString().Trim();
                        if (num.Length == 0) continue;

                        int qid = ToInt(row["Qid"]);
                        double full = ToDouble(row["Dfull"]);
                        if (qid <= 0 || full <= 0) continue;

                        // 「交没交」看有没有这一行，与判没判分无关
                        _qfSubmit.Add(num + "|" + qid.ToString());

                        // 支架判过分才登记原始分；没判分时**故意不登记**，
                        // 教师端才能显示「已交 · 未判分」而不是骗人的「0 / 18」。
                        bool graded = row["Dscore"] != DBNull.Value;
                        double rate = graded ? ToDouble(row["Dscore"]) * 100.0 / full : 0;
                        if (rate < 0) rate = 0;
                        if (rate > 100) rate = 100;

                        if (PutUnit(_qfByUnit, num, qid, rate) && graded)
                        {
                            // 这件被采纳（首次 / 率更高）⇒ 原始分同步登记，
                            // 保证教师端看到的「7 / 18」与参与计分的那个率出自同一条记录。
                            Dictionary<int, int> raw;
                            if (!_qfRawScore.TryGetValue(num, out raw))
                            {
                                raw = new Dictionary<int, int>();
                                _qfRawScore[num] = raw;
                            }
                            raw[qid] = ToInt(row["Dscore"]);
                        }
                        _submitted.Add(num);   // 填了收集表也算"交过"（统计卡的「已参与」用它）
                    }
                }

                // ③ 作品环节清单（逐件结算的另一个分母部分）
                DataTable units = DbHelperSQL.Query(@"
select m.Lid
from ListMenu m
inner join Mission mi on mi.Mid = m.Lxid
where m.Lcid = @Cid
  and m.Lshow = 1
  and mi.Mdelete = 0
  and mi.Mupload = 1", ps).Tables[0];
                foreach (DataRow row in units.Rows)
                {
                    int lid = ToInt(row["Lid"]);
                    if (lid > 0) _slotLids.Add(lid);
                }

                // ④ 应交件数 = 作品环节数 + 勾选的收集表数（**全班一致**）
                WorkSlots = _slotLids.Count + QfSlotCount;

                // ⑤ HasWork 的第三来源：qf 表也算"布置了作业"
                //    （否则没有作品环节、只有收集表的学案会被判成"没作业"，作品主体直接不参与）
                HasWork = true;
            }
            catch
            {
                // 老库还没有 QfTask/QfData（或列还没加）⇒ 当作"没有 qf 参与计分"，安安静静走老口径
                QfSlotCount = 0;
                WorkSlots = 0;
                _qfQids.Clear();
                _slotLids.Clear();
                QfSlots.Clear();
                _qfRawScore.Clear();
                _qfSubmit.Clear();
            }
        }

        /// <summary>
        /// **逐件结算**的作品率（仅"含 qf 计入评价"的学案启用）。
        ///
        ///   分母 = 应交件数（全班一致）；逐件取率，没交的件记 0。
        ///   作品件：已评 → 等级折算率；交了没批 → <see cref="PendingWorkRate"/>（默认 70%）；没交 → 0
        ///   qf 件  ：Dscore ÷ Dfull；没提交 / 没判分 → 0
        ///
        /// ⚠️ 与 <see cref="WorkRate"/>（已评作品均分，分母个人化）区别开，别混用。
        /// </summary>
        public double SlotWorkRate(string snum)
        {
            if (WorkSlots <= 0) return 0;
            string key = snum == null ? "" : snum.Trim();
            if (key.Length == 0) return 0;

            double sum = 0;
            Dictionary<int, double> byUnit;

            // 作品件
            if (_workByUnit.TryGetValue(key, out byUnit))
            {
                foreach (int lid in _slotLids)
                {
                    double r;
                    if (byUnit.TryGetValue(lid, out r)) sum += r;
                }
            }

            // qf 件
            if (_qfByUnit.TryGetValue(key, out byUnit))
            {
                foreach (int qid in _qfQids)
                {
                    double r;
                    if (byUnit.TryGetValue(qid, out r)) sum += r;
                }
            }

            return sum / WorkSlots;
        }

        /// <summary>
        /// 该生在某张收集表上的**原始得分**（null = 没提交 / 支架没判分）。
        /// **只读展示用**，不参与计分 —— 计分看 <see cref="QfSlotRate"/>。
        /// </summary>
        public int? QfScoreOf(string snum, int qid)
        {
            string key = snum == null ? "" : snum.Trim();
            if (key.Length == 0) return null;
            Dictionary<int, int> byQ;
            if (_qfRawScore.TryGetValue(key, out byQ))
            {
                int v;
                if (byQ.TryGetValue(qid, out v)) return v;
            }
            return null;
        }

        /// <summary>
        /// 该生在某张收集表上的**折算率** 0~100（没提交 / 没判分 → 0）。
        /// 与逐件结算（<see cref="SlotWorkRate"/>）取的是同一份数据，所以页面上摊开的算式能对上总评。
        /// </summary>
        public double QfSlotRate(string snum, int qid)
        {
            string key = snum == null ? "" : snum.Trim();
            if (key.Length == 0) return 0;
            Dictionary<int, double> byUnit;
            if (_qfByUnit.TryGetValue(key, out byUnit))
            {
                double r;
                if (byUnit.TryGetValue(qid, out r)) return r;
            }
            return 0;
        }

        /// <summary>
        /// 该生在指定收集表上**有没有提交记录**（不看支架判没判分）。
        /// 用来把「交了但没判分」和「没交」在教师端区分开。
        /// </summary>
        public bool QfSubmitted(string snum, int qid)
        {
            string key = snum == null ? "" : snum.Trim();
            if (key.Length == 0) return false;
            return _qfSubmit.Contains(key + "|" + qid.ToString());
        }

        /// <summary>测评：Solves 按学案聚合，满分取 Problems 该学案的题目分值和。</summary>
        private void LoadSurvey()
        {
            try
            {
                SqlParameter[] p1 = { new SqlParameter("@Cid", SqlDbType.Int) { Value = Cid } };
                DataTable dt = DbHelperSQL.Query(
                    "select Vsid, SUM(ISNULL(Vscore,0)) as Got from Solves where Vcid=@Cid group by Vsid", p1).Tables[0];

                double baseScore = ToDouble(DbHelperSQL.FindString(
                    "select ISNULL(SUM(ISNULL(Pscore,0)),0) from Problems where Pcid=" + Cid));

                double maxGot = 0;
                foreach (DataRow row in dt.Rows)
                {
                    double got = ToDouble(row["Got"]);
                    if (got > maxGot) maxGot = got;
                }
                // 没有题库满分时，退回「全班最高得分」作基准 —— 保证测评率仍在 0~100 之间可比
                SurveyBase = baseScore > 0 ? baseScore : maxGot;

                if (SurveyBase <= 0) return;

                // Vsid 是学生主键，转成学号，与其它主体对齐
                SqlParameter[] p2 = { new SqlParameter("@Cid", SqlDbType.Int) { Value = Cid } };
                DataTable map = DbHelperSQL.Query(
                    "select Sid, Snum from Students where Sid in (select Vsid from Solves where Vcid=@Cid)", p2).Tables[0];
                Dictionary<int, string> sid2num = new Dictionary<int, string>();
                foreach (DataRow row in map.Rows)
                {
                    sid2num[ToInt(row["Sid"])] = row["Snum"] == DBNull.Value ? "" : row["Snum"].ToString().Trim();
                }

                foreach (DataRow row in dt.Rows)
                {
                    string num;
                    if (!sid2num.TryGetValue(ToInt(row["Vsid"]), out num) || string.IsNullOrEmpty(num)) continue;
                    double[] arr = new double[] { ToDouble(row["Got"]), SurveyBase };
                    Survey[num] = arr;
                }
            }
            catch
            {
                // Problems / Solves 缺表时不阻塞
            }
        }

        // ══════════════ 计算 ══════════════

        /// <summary>单个学生本课的得分（不含附加分；附加分由调用方按场景决定是否并入）</summary>
        public GaugeResult Calc(string snum)
        {
            double? self = SubjectRate(Self, snum, true);
            double? peer = SubjectRate(Peer, snum, true);
            double? work = WorkRateEff(snum);
            double? survey = SurveyRate(snum);
            return GaugeScore.Compose(self, peer, work, survey, 0);
        }

        /// <summary>
        /// 交过作品但一件都没被评时，该作品按多少分计（默认 7 分，与 WorkBase=10 同一把尺 → 70%）。
        /// </summary>
        public static double PendingWorkRate
        {
            get
            {
                int sc = GaugeConfig.WorkPendingScore;
                if (sc < 0) sc = 0;
                return GaugeScore.WorkRate(sc);
            }
        }

        /// <summary>
        /// **参与计分**的作品率（与「已评作品均分」<see cref="WorkRate"/> 不同，别混用）：
        ///
        ///   学案没有作业（<see cref="HasWork"/> = false）      → null（作品主体不参与，走原缺项规则）
        ///   学案有作业，该生有已评作品                        → 已评作品折算率的平均
        ///   学案有作业，该生交了但一件没评                    → <see cref="PendingWorkRate"/>
        ///   学案有作业，该生没交                              → 0
        ///
        /// ⚠️ 这是 v15 修「没交作业反而分高」的关键：只要学案有作业，返回值**永不为 null**，
        ///    于是 GaugeScore.Compose 里「缺作品 → 份额转测评」不再触发，
        ///    作品主体的份额对全班每个人都一样（权重要一致）。学案确实没作业时才允许为 0。
        /// </summary>
        public double? WorkRateEff(string snum)
        {
            if (!HasWork) { return null; }
            if (string.IsNullOrEmpty(snum)) { return null; }

            // 含 qf 计入评价的学案 → 逐件结算（分母 = 应交件数，全班一致，少交一件就少一件的分）。
            // WorkSlots > 0 **当且仅当**本学案有 qf 参与计分 ⇒ 老学案必走下面的老分支，分数逐位不变。
            if (WorkSlots > 0)
                return SlotWorkRate(snum);

            // ── 以下为老口径，一个字不改 ──
            double? graded = WorkRate(snum);
            if (graded.HasValue) { return graded.Value; }

            return _submitted.Contains(snum.Trim()) ? PendingWorkRate : 0;
        }

        /// <summary>该学号在本学案是否提交过作品（任意环节）</summary>
        public bool HasSubmitted(string snum)
        {
            return !string.IsNullOrEmpty(snum) && _submitted.Contains(snum.Trim());
        }

        /// <summary>该生在本学案的作品附加分（G 溢出 + 教师手填加分）</summary>
        public double WorkBonus(string snum)
        {
            double[] arr;
            if (Works.TryGetValue(snum == null ? "" : snum.Trim(), out arr)) return arr[2] + arr[3];
            return 0;
        }

        /// <summary>
        /// 单主体得分率。preferWhole = true 且本学案有整课评价时，
        /// 优先用整课那一次（Mode C「整课优先，环节只作过程展示」）；
        /// 整课没数据则退回所有环节的合计。
        /// </summary>
        public double? SubjectRate(Dictionary<string, Dictionary<int, double[]>> map, string snum, bool preferWhole)
        {
            if (string.IsNullOrEmpty(snum)) return null;
            Dictionary<int, double[]> byLid;
            if (!map.TryGetValue(snum.Trim(), out byLid)) return null;

            if (preferWhole && WholeLid > 0)
            {
                double[] w;
                if (byLid.TryGetValue(WholeLid, out w) && w[1] > 0)
                {
                    return w[0] * 100.0 / w[1];
                }
            }

            double got = 0, max = 0;
            foreach (KeyValuePair<int, double[]> kv in byLid)
            {
                if (preferWhole && kv.Key == WholeLid) continue;   // 整课只作为"优先项"，不重复计入
                got += kv.Value[0];
                max += kv.Value[1];
            }
            if (max <= 0) return null;
            return got * 100.0 / max;
        }

        /// <summary>作品得分率 = 该生本学案所有已评作品折算率的平均</summary>
        public double? WorkRate(string snum)
        {
            if (string.IsNullOrEmpty(snum)) return null;
            double[] arr;
            if (!Works.TryGetValue(snum.Trim(), out arr) || arr[1] <= 0) return null;
            return arr[0] / arr[1];
        }

        /// <summary>测评得分率</summary>
        public double? SurveyRate(string snum)
        {
            if (string.IsNullOrEmpty(snum)) return null;
            double[] arr;
            if (!Survey.TryGetValue(snum.Trim(), out arr) || arr[1] <= 0) return null;
            return GaugeScore.Rate(arr[0], arr[1]);
        }

        /// <summary>单环节的主体得分率（教师端环节一览 / 学生端环节明细用，不做整课优先）</summary>
        public double? UnitSubjectRate(Dictionary<string, Dictionary<int, double[]>> map, string snum, int lid)
        {
            if (string.IsNullOrEmpty(snum)) return null;
            Dictionary<int, double[]> byLid;
            if (!map.TryGetValue(snum.Trim(), out byLid)) return null;
            double[] w;
            if (!byLid.TryGetValue(lid, out w) || w[1] <= 0) return null;
            return w[0] * 100.0 / w[1];
        }

        /// <summary>该环节已提交自评（或组评）的人数，用于教师端"已填 x/y"</summary>
        public int FilledCount(Dictionary<string, Dictionary<int, double[]>> map, int lid)
        {
            int n = 0;
            foreach (KeyValuePair<string, Dictionary<int, double[]>> kv in map)
            {
                if (kv.Value.ContainsKey(lid)) n++;
            }
            return n;
        }

        public GaugeUnitInfo FindUnit(int lid)
        {
            foreach (GaugeUnitInfo u in UnitList)
            {
                if (u.Lid == lid) return u;
            }
            return null;
        }

        public GaugeUnitInfo FindWholeUnit()
        {
            return WholeLid > 0 ? FindUnit(WholeLid) : null;
        }

        // ══════════════ 内部小工具 ══════════════

        /// <summary>
        /// 取某单元的条目**原文**列表（保留【维度】前缀；量规优先、自定义兜底）。
        /// v22 起要逐条解析维度前缀，所以这里取全文而不是 COUNT。
        /// v23 起直接转发 GaugeItems.LoadItemsRaw —— 该口径全站只有一份实现，
        /// 以前这里抄了一份，两处一旦漂移就会出现「页面显示的条目数 ≠ 折算满分」。
        /// </summary>
        private static List<string> ItemsOf(int gid, string custom)
        {
            return GaugeItems.LoadItemsRaw(gid, custom);
        }

        /// <summary>
        /// 把一行的「逐条目档位」按素养维度累加。
        /// 序号从 1 起（Fselect 的约定），维度取条目文本行首的方括号标记；
        /// 没标记的条目（未归类）跳过，不参与雷达。
        /// </summary>
        private static void AccumulateDims(Dictionary<string, Dictionary<string, double[]>> bucket,
            string num, GaugeUnitInfo u, int role, string fselect)
        {
            if (u == null || string.IsNullOrEmpty(num)) return;

            List<string> items = role == 0 ? u.SelfItemsList : u.PeerItemsList;
            if (items == null || items.Count == 0) return;

            Dictionary<int, int> picks = GaugeItems.ParseSelect(fselect);
            if (picks.Count == 0) return;

            Dictionary<string, double[]> map;
            if (!bucket.TryGetValue(num, out map))
            {
                map = new Dictionary<string, double[]>();
                bucket[num] = map;
            }

            foreach (KeyValuePair<int, int> kv in picks)
            {
                int idx = kv.Key - 1;
                if (idx < 0 || idx >= items.Count) continue;
                string dim = GaugeDim.TagOf(items[idx]);
                if (dim.Length == 0) continue;

                double[] slot;
                if (!map.TryGetValue(dim, out slot))
                {
                    slot = new double[2];
                    map[dim] = slot;
                }
                slot[0] += kv.Value;
                slot[1] += 1;
            }
        }

        /// <summary>把一行的逐条档位连同条目正文、维度存成明细</summary>
        private static void AddPicks(List<GaugePick> list, GaugeUnitInfo u, int role, string fselect)
        {
            if (list == null || u == null) return;

            List<string> items = role == 0 ? u.SelfItemsList : u.PeerItemsList;
            if (items == null || items.Count == 0) return;

            Dictionary<int, int> picks = GaugeItems.ParseSelect(fselect);
            if (picks.Count == 0) return;

            foreach (KeyValuePair<int, int> kv in picks)
            {
                int idx = kv.Key - 1;
                if (idx < 0 || idx >= items.Count) continue;

                GaugePick p = new GaugePick();
                p.Lid = u.Lid;
                p.Unit = u.DisplayName;
                p.Role = role;
                p.Index = kv.Key;
                p.Dim = GaugeDim.TagOf(items[idx]);
                p.Item = GaugeDim.StripLine(items[idx]);
                p.Level = kv.Value;
                list.Add(p);
            }
        }

        /// <summary>
        /// 某生在某素养维度上的达成率（0~100）；没有数据返回 null。
        /// 口径：自评、互评各自先在该维度内取条目档位均值 → 再对两个来源取平均；
        ///       只有一边有数据就用那一边（**不当 0**，与「没数据 ≠ 0 分」一致）。
        /// </summary>
        public double? AxisScore(string snum, string dim)
        {
            double? s = AxisRateIn(SelfDims, snum, dim);
            double? p = AxisRateIn(PeerDims, snum, dim);
            if (s.HasValue && p.HasValue) return (s.Value + p.Value) / 2.0;
            if (s.HasValue) return s;
            return p;
        }

        private static double? AxisRateIn(Dictionary<string, Dictionary<string, double[]>> bucket,
            string snum, string dim)
        {
            if (string.IsNullOrEmpty(snum) || string.IsNullOrEmpty(dim)) return null;
            Dictionary<string, double[]> map;
            if (!bucket.TryGetValue(snum.Trim(), out map)) return null;
            double[] slot;
            if (!map.TryGetValue(dim, out slot) || slot[1] <= 0) return null;
            return slot[0] * 100.0 / (slot[1] * GaugeItems.LevelMax);
        }

        /// <summary>
        /// 某素养维度的班级平均（只统计**该维度上有数据**的学生）；一个都没有返回 null。
        /// 注意是「先算出每个学生的维度分，再对学生取平均」—— 不是把所有条目混在一起平均，
        /// 否则填得多的人会被高估权重。
        /// </summary>
        public double? ClassAxis(string dim)
        {
            if (string.IsNullOrEmpty(dim)) return null;
            HashSet<string> nums = new HashSet<string>();
            foreach (string k in SelfDims.Keys) nums.Add(k);
            foreach (string k in PeerDims.Keys) nums.Add(k);

            double sum = 0;
            int n = 0;
            foreach (string num in nums)
            {
                double? v = AxisScore(num, dim);
                if (v.HasValue) { sum += v.Value; n++; }
            }
            if (n == 0) return null;
            return sum / n;
        }

        /// <summary>某维度上有数据的学生数（页面写「样本」用）</summary>
        public int AxisSampleCount(string dim)
        {
            if (string.IsNullOrEmpty(dim)) return 0;
            HashSet<string> nums = new HashSet<string>();
            foreach (string k in SelfDims.Keys) nums.Add(k);
            foreach (string k in PeerDims.Keys) nums.Add(k);

            int n = 0;
            foreach (string num in nums)
            {
                if (AxisScore(num, dim).HasValue) n++;
            }
            return n;
        }

        /// <summary>
        /// 本学案所有单元里「没有维度标记」的条目原文（去重）。
        /// 页面据此提示「N 条未归类」—— 它们不进雷达图，但**不影响学生填写与计分**。
        /// </summary>
        public List<string> UnclassifiedItems()
        {
            List<string> list = new List<string>();
            foreach (GaugeUnitInfo u in UnitList)
            {
                List<List<string>> buckets = new List<List<string>>();
                buckets.Add(u.SelfItemsList);
                buckets.Add(u.PeerItemsList);
                foreach (List<string> bucket in buckets)
                {
                    if (bucket == null) continue;
                    foreach (string it in bucket)
                    {
                        if (it == null || it.Trim().Length == 0) continue;
                        if (GaugeDim.TagOf(it).Length == 0 && !list.Contains(it)) list.Add(it);
                    }
                }
            }
            return list;
        }

        private static int CountItems(int gid, string items)
        {
            if (gid > 0)
            {
                try
                {
                    string n = DbHelperSQL.FindString(
                        "select count(1) from GaugeItem where Mgid=" + gid);
                    int c = 0;
                    if (int.TryParse(n, out c) && c > 0) return c;
                }
                catch
                {
                }
            }
            if (string.IsNullOrEmpty(items)) return 0;
            int count = 0;
            foreach (string line in items.Split('\n'))
            {
                if ((line ?? "").Replace("\r", "").Trim().Length > 0) count++;
            }
            return count;
        }

        private static double SumSelect(string fselect)
        {
            double sum = 0;
            Dictionary<int, int> map = GaugeItems.ParseSelect(fselect);
            foreach (KeyValuePair<int, int> kv in map)
            {
                sum += kv.Value;
            }
            return sum;
        }

        private static void Accumulate(Dictionary<string, Dictionary<int, double[]>> map,
            string num, int lid, double got, double max)
        {
            Dictionary<int, double[]> byLid;
            if (!map.TryGetValue(num, out byLid))
            {
                byLid = new Dictionary<int, double[]>();
                map[num] = byLid;
            }
            double[] arr;
            if (!byLid.TryGetValue(lid, out arr))
            {
                arr = new double[] { 0, 0 };
                byLid[lid] = arr;
            }
            arr[0] += got;
            arr[1] += max;
        }

        private static double[] GetOrAdd(Dictionary<string, double[]> map, string key)
        {
            double[] arr;
            if (!map.TryGetValue(key, out arr))
            {
                arr = new double[] { 0, 0, 0, 0 };
                map[key] = arr;
            }
            return arr;
        }

        public static int ToInt(object v)
        {
            if (v == null || v == DBNull.Value) return 0;
            int r;
            return int.TryParse(v.ToString(), out r) ? r : 0;
        }

        /// <summary>
        /// 读「是 / 否」类字段（SQL bit → C# bool）。
        ///
        /// ⚠️ 别用 <see cref="ToInt"/> 读 bit：bit 值 ToString() 出来是 "True" / "False"，
        ///    int.TryParse 解析不了，会**静默**返回 0 —— 于是「已开启自评」被读成「未开启」。
        ///    GaugeTask.Tself / Tpeer 就是 bit，实测学案 24202 的「本课评价」明明配了
        ///    自评与互评（Tself / Tpeer 都是 1），环节一览里却一直显示「未开启」。
        ///
        /// 空值 / "0" / "false" / 空串一律算 false。
        /// </summary>
        public static bool ToBool(object v)
        {
            if (v == null || v == DBNull.Value) return false;
            if (v is bool) { return (bool)v; }
            string s = v.ToString().Trim();
            if (s.Length == 0) return false;
            return s == "1" || string.Equals(s, "true", StringComparison.OrdinalIgnoreCase);
        }

        public static double ToDouble(object v)
        {
            if (v == null || v == DBNull.Value) return 0;
            double r;
            return double.TryParse(v.ToString(), out r) ? r : 0;
        }
    }

    /// <summary>一个评价单元（环节 / 整课）的配置摘要</summary>
    public class GaugeUnitInfo
    {
        public int Lid;
        public string Title = "";
        public int Ltype;
        /// <summary>
        /// ListMenu.Lxid —— 环节挂的东西的 id：作品/讨论类环节指向 Mission.Mid，
        /// 整课评价为 0，收集表（Ltype=40）指向 QfTask.Qid。
        /// v50 加：teacher/workcheck.aspx 是从「活动（Mission）」进来的，
        /// 要反查它对应的学案环节才能拿到该生在本环节的自评分。
        /// </summary>
        public int Lxid;
        /// <summary>该环节在学案里的排序号（ListMenu.Lsort）。v49 起教师端要把
        /// 「数据收集表」也插回这个顺序里显示，两边得用同一把尺排。</summary>
        public int Sort;
        public bool Tself;
        public bool Tpeer;
        public int TselfGid;
        public int TpeerGid;
        public string TselfItems = "";
        public string TpeerItems = "";
        /// <summary>自评条目数（折算满分 = 条目数 × 3）</summary>
        public int SelfItemCount;
        /// <summary>组评条目数（没单独配时沿用自评条目数）</summary>
        public int PeerItemCount;

        /// <summary>
        /// 条目原文（保留【维度】前缀）。v22 起在这里缓存一份 ——
        /// 维度聚合要逐条解析前缀，按学生逐个去读量规库会多出 N 次查询。
        /// </summary>
        public List<string> SelfItemsList = new List<string>();
        public List<string> PeerItemsList = new List<string>();

        public bool IsWhole { get { return Ltype == GaugeCidReport.WholeLtype; } }

        /// <summary>显示名：整课行加后缀，避免与环节混淆</summary>
        public string DisplayName
        {
            get
            {
                if (IsWhole) return string.IsNullOrEmpty(Title) ? "本课评价" : Title + "（整课）";
                return Title;
            }
        }
    }

    /// <summary>
    /// 一条逐条明细（学生端「本课评价细目」用）：某生在某单元的第几条、选了什么档位。
    /// 与 SelfDims（只存聚合）不同，这里保留到条目级，才能把「这一分是怎么来的」摊开给学生看。
    /// </summary>
    public class GaugePick
    {
        public int Lid;
        public string Unit = "";
        /// <summary>0 = 自评 / 1 = 组内互评</summary>
        public int Role;
        /// <summary>条目序号（从 1 起，与 Fselect 一致）</summary>
        public int Index;
        /// <summary>条目正文（已剥掉【维度】前缀）</summary>
        public string Item = "";
        /// <summary>素养维度；空串 = 未归类</summary>
        public string Dim = "";
        public int Level;
    }

    /// <summary>
    /// 一张「计入作品」的收集表（数据收集表）的静态信息 —— 教师端 gaugesum 展示用。
    ///
    /// 一张表 = 一件作品；<see cref="Full"/> 就是这张表的标准满分（QfTask.Qfull）。
    /// ⚠️ 只作**展示**，不参与任何计分：计分走的是逐件结算里的折算率。
    /// </summary>
    public class QfSlot
    {
        public int Qid;
        public string Title = "";
        public int Full;

        /// <summary>该表挂在学案里的排序号（ListMenu 里 Ltype=40 且 Lxid=Qid 那一行的 Lsort）。
        /// v49 起教师端要把它插回「学案正常顺序」显示，不能再一律缀在所有环节之后。
        /// 没挂到任何环节上时为 0 ⇒ 排到最后。</summary>
        public int Sort;
    }

    /// <summary>零散查询：班级名单、学期附加分。</summary>
    public static class GaugeReport
    {
        /// <summary>班级名单（按学号排序），含附加分三项与测评累计</summary>
        public static DataTable GetRoster(int grade, int klass)
        {
            string sql = @"
select Sid, ISNULL(Snum,'') as Snum, ISNULL(Sname,'') as Sname,
       ISNULL(Stxtform,0) as Stxtform, ISNULL(Spscore,0) as Spscore,
       ISNULL(Sattitude,0) as Sattitude, ISNULL(Sidle,0) as Sidle,
       ISNULL(Sgroup,0) as Sgroup
from Students
where Sgrade=@G and Sclass=@C
order by Snum asc";
            SqlParameter[] ps = {
                new SqlParameter("@G", SqlDbType.Int){Value=grade},
                new SqlParameter("@C", SqlDbType.Int){Value=klass}
            };
            try
            {
                return DbHelperSQL.Query(sql, ps).Tables[0];
            }
            catch
            {
                return new DataTable();
            }
        }

        /// <summary>
        /// 学期附加分（表单 / 讨论 / 行为习惯）。
        /// ⚠️ 这三项在 Students 表里是「学期累计」，不是按学案分摊的 ——
        /// 所以只在学期合计里加一次，绝不摊进每个学案的学案合计（否则学案多了就重复计分）。
        /// 开关读全局计分设置。
        /// </summary>
        public static double TermBonus(DataRow student)
        {
            double bonus = 0;
            if (student == null) return bonus;
            if (GaugeConfig.BonusForm) bonus += GaugeCidReport.ToDouble(student["Stxtform"]);
            if (GaugeConfig.BonusDiscuss) bonus += GaugeCidReport.ToDouble(student["Spscore"]);
            if (GaugeConfig.BonusAttitude) bonus += GaugeCidReport.ToDouble(student["Sattitude"]);
            return bonus;
        }

        /// <summary>
        /// 学期级附加分的**明细实现**（v50）：从明细表现算，学号 → 六元组
        ///   [0]=表单合计 [1]=表单条数 [2]=讨论合计 [3]=讨论条数 [4]=行为习惯合计 [5]=行为习惯条数
        ///
        /// 为什么要「现算」而不是直接读 <see cref="TermBonus"/> 那三个字段：
        ///   `Students.Stxtform / Spscore / Sattitude` 是**「学期成绩计算」批量回填**出来的，
        ///   没跑过那一步就恒为 0 —— 学生会遇到「明明讨论过了、表单也交了，附加分里一分不加」。
        ///   实测六6班：`Sattitude` 字段合计 0，而 `Signin` 明细实际合计 −1（差 1 分）。
        ///   口径与 `teacher/gaugesum.aspx.cs` 的 `BonusParts` 第 3~5 项**一字不差**。
        ///
        /// 调用方拿到本表后按「条数 &gt; 0」判断用明细还是退回字段（见 gaugesum 的 `TermPartOf`）。
        /// 表 / 列不存在（老库）→ 对应项留空，调用方自动退回字段值。
        /// </summary>
        public static Dictionary<string, double[]> TermBonusLiveMap(int grade, int klass, int term)
        {
            Dictionary<string, double[]> map = new Dictionary<string, double[]>();
            if (grade <= 0 || klass <= 0) { return map; }

            // ① 表单 TxtFormBack.Rscore  ② 讨论 TopicReply.Rscore
            //    与 Dal/Students.cs 回填 Stxtform / Spscore 的 SQL 同口径：join Students 卡本班 + Rterm 卡学期
            AddTermLive(map, 0, "TxtFormBack", "Rsnum", "Rscore", "Rterm", grade, klass, term);
            AddTermLive(map, 2, "TopicReply", "Rsnum", "Rscore", "Rterm", grade, klass, term);

            // ③ 行为习惯 Signin.Qattitude
            //    ⚠️ Signin 是**跨学期攒下来的签到流水**，必须同时带 Qgrade + Qterm，
            //       只按学号滤会把学生往年甚至低年级的记录算进来（实测四年级那次 −1 会串进五年级）。
            try
            {
                string sql = "select Qnum as num, ISNULL(SUM(ISNULL(Qattitude,0)),0) as sc, COUNT(*) as cnt"
                    + " from Signin"
                    + " where Qnum in (select Snum from Students where Sgrade=@G and Sclass=@C)"
                    + " and Qgrade=@G and Qterm=@T and ISNULL(Qattitude,0) <> 0"
                    + " group by Qnum";
                SqlParameter[] ps = {
                    new SqlParameter("@G", SqlDbType.Int){Value=grade},
                    new SqlParameter("@C", SqlDbType.Int){Value=klass},
                    new SqlParameter("@T", SqlDbType.Int){Value=term}
                };
                foreach (DataRow row in DbHelperSQL.Query(sql, ps).Tables[0].Rows)
                {
                    string num = row["num"] == DBNull.Value ? "" : row["num"].ToString().Trim();
                    if (num.Length == 0) { continue; }
                    double[] arr = GetSlot(map, num);
                    arr[4] += GaugeCidReport.ToDouble(row["sc"]);
                    arr[5] += GaugeCidReport.ToDouble(row["cnt"]);
                }
            }
            catch
            {
                // 老库缺 Qattitude / Qnote 列 → 该项留空，调用方退回 Students.Sattitude
            }

            return map;
        }

        /// <summary>
        /// 学期累计明细求和：`学号 → 合计` 累加进 <paramref name="map"/> 的第 idx / idx+1 位。
        /// ⚠️ 表名 / 列名是**代码里写死的常量**（只有上面两处调用），不接受外部输入，
        ///    所以直接拼串是安全的；别改成能传用户数据的版本。
        /// </summary>
        private static void AddTermLive(Dictionary<string, double[]> map, int idx,
            string table, string numCol, string scoreCol, string termCol,
            int grade, int klass, int term)
        {
            try
            {
                string sql = "select r." + numCol + " as num,"
                    + " ISNULL(SUM(ISNULL(r." + scoreCol + ",0)),0) as sc, COUNT(*) as cnt"
                    + " from " + table + " r"
                    + " inner join Students s on s.Snum = r." + numCol
                    + " where s.Sgrade=@G and s.Sclass=@C and r." + termCol + "=@T"
                    + " group by r." + numCol;
                SqlParameter[] ps = {
                    new SqlParameter("@G", SqlDbType.Int){Value=grade},
                    new SqlParameter("@C", SqlDbType.Int){Value=klass},
                    new SqlParameter("@T", SqlDbType.Int){Value=term}
                };
                foreach (DataRow row in DbHelperSQL.Query(sql, ps).Tables[0].Rows)
                {
                    string num = row["num"] == DBNull.Value ? "" : row["num"].ToString().Trim();
                    if (num.Length == 0) { continue; }
                    double[] arr = GetSlot(map, num);
                    arr[idx] += GaugeCidReport.ToDouble(row["sc"]);
                    arr[idx + 1] += GaugeCidReport.ToDouble(row["cnt"]);
                }
            }
            catch
            {
                // 表 / 列不存在（老库）→ 该项留空
            }
        }

        private static double[] GetSlot(Dictionary<string, double[]> map, string num)
        {
            double[] arr;
            if (!map.TryGetValue(num, out arr))
            {
                arr = new double[6];
                map[num] = arr;
            }
            return arr;
        }

        /// <summary>该学案（学案行）的学期归属，用于学期筛选</summary>
        public static DataTable GetCidInfo(int cid)
        {
            if (cid <= 0) return new DataTable();
            try
            {
                SqlParameter[] ps = { new SqlParameter("@Cid", SqlDbType.Int) { Value = cid } };
                return DbHelperSQL.Query(
                    "select Cid, Ctitle, Cobj, Cterm from Courses where Cid=@Cid", ps).Tables[0];
            }
            catch
            {
                return new DataTable();
            }
        }

        /// <summary>
        /// 同组其他成员（组内互评的被评对象）。
        /// 用 Students.Sgroup 判定；未分组（Sgroup 为空或 0）时返回空表 —— 调用方据此
        /// 隐藏组内互评区块。不含自己（Sid&lt;&gt;@Sid）。
        ///
        /// 没有直接复用 Bll.Students.Teamer()：那个方法是给聊天页用的，
        /// 会把 Snum 改成 "stu{学号}" 并追加 Avatar 列，学号被污染后没法回写 GaugeFeedback。
        /// 列：Sid, Snum, Sname
        ///
        /// 学号为空的脏数据行一并排除：页面按这份名单渲染，保存接口也按同一份名单核对，
        /// 名单里若混进学号为空的行，学生端会出现「一个评不了的人」而永远提交不了。
        /// </summary>
        public static DataTable GetTeammates(int grade, int klass, int sgroup, int sid)
        {
            if (sgroup <= 0 || grade <= 0 || klass <= 0)
            {
                return new DataTable();
            }
            string sql = @"
select Sid, ISNULL(Snum,'') as Snum, ISNULL(Sname,'') as Sname
from Students
where Sgrade=@G and Sclass=@C and Sgroup=@Gp and Sgroup is not null and Sgroup <> 0
  and Sid <> @Sid and ISNULL(Snum,'') <> ''
order by Snum asc";
            SqlParameter[] ps = {
                new SqlParameter("@G", SqlDbType.Int){Value=grade},
                new SqlParameter("@C", SqlDbType.Int){Value=klass},
                new SqlParameter("@Gp", SqlDbType.Int){Value=sgroup},
                new SqlParameter("@Sid", SqlDbType.Int){Value=sid}
            };
            try
            {
                return DbHelperSQL.Query(sql, ps).Tables[0];
            }
            catch
            {
                return new DataTable();
            }
        }
    }
}
