using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using LearnSite.DBUtility;

namespace LearnSite.Common
{
    /// <summary>
    /// 学生端「我的学案」＝ <b>学期选项卡 + 正方形卡片网格</b>。
    ///
    /// 用在 <c>student/myinfo.aspx</c>（导航里的「我的学案」也指向它，两处入口统一）。
    /// 设计取自 <c>评价界面样板/学案评价汇总-页面预览图.html</c> 的第 ③ 屏。
    ///
    /// 与旧版（未学/已学两个 GridView 表格）的关键差异：
    ///   1) 一个学案一个卡片，点整张卡进 <c>showcourse.aspx?cid=</c>
    ///   2) 顶部 8 个学期选项卡（三上 → 六下），默认停当前学期，未来学期灰虚线不可点
    ///   3) 卡片里显示「作业完成情况」（已交环节数 / 应交环节数）+ 左下角本课等第
    ///
    /// ⚠️ 「已完成清单」口径与旧版不同（**这是有意的**）：
    ///   旧版 <c>getoldCids()</c> 把每张表都按「本学期 + 本年级」过滤，于是切到历史学期时
    ///   一张卡片都没有，选项卡就等于摆设。这里改成**不加学期/年级过滤**的合并查询，
    ///   才能把「四上 / 四下」这些历史学期的学案摆出来。
    ///
    /// ⚠️ 状态标签三档 → v27 起按「本班上课登记」判：
    ///   本班**今天**点过上课的那一课 → 「正在学」；其余按该生本人：学过 → 「已学」、没学过 → 「未学」。
    ///
    /// ⚠️ v25 ~ v28 五道规则（取代 v24 的「班级级门禁 + Room.Rcid 例外」）：
    ///
    ///   **判据来源 = `Skdj` 上课登记表**（老师在 <c>teacher/start.aspx</c> 点一次「上课」写一条：
    ///   Ssgrade / SSclass / Ssctitle 学案名 / Ssdate / Sstid 教师）。
    ///   ⚠️ `Skdj` **只存学案标题、没有 Cid** → 只能拿 `(上课年级, 标题)` 去候选学案里匹配成 Cid。
    ///   同一个 (年级, 标题) 撞上多个候选时**优先取唯一「已发布」的那个**，仍不唯一就整条丢弃
    ///   （宁可少列，不可错列）。见 <c>LoadTeach</c>。
    ///
    ///   1) **「未学学案」= 该生本人未学 ∩ 本班点过上课的学案**（v25，**不限时间**）：
    ///      老师没给本班点过上课的学案，学生端根本不出现。
    ///      点过上课、但该生本人没学的，照常挂在这一栏等他去学（**v26 明确**）。
    ///   2) **「正在学」= 本班「今天」上课那一课，有且只有一张**（v25 立规则、**v27 加「当天」时效**）：
    ///      ⚠️ **不能只看 `Room.Rcid`**：点过「下课」会被清成 null（实测 5 年 6 班就是 null），
    ///      而下课不清的班级又留着一堆**过期残留值** → 一律以 `Skdj` **当天**最新一条为准。
    ///      ⚠️ v27：**过了当天就不再叫「正在学」**，该学案落回该生自己的状态
    ///      （没学过 → 未学；学过 → 已学）。实测 5 年 5 班 09-23 点的「顺序结构」，
    ///      到 09-29 还挂着「正在学」，可老师早就上完了 —— 这就是加时效的理由。
    ///   3) **「已学」只认该生本人**（**v26**）：不再并入 `MenuWorks` 里**班级级假学生**
    ///      （`ksid = -(入学年*100+年级*10+班级)`）那一脉 —— 老师「点上课」、全班统一标记，
    ///      **都不代表该生已学**。见 <c>LoadDoneCids</c>。
    ///   4) **分栏收敛为两栏**（**v28**）：`未学学案` / `已学学案`。
    ///      「正在学」不再单独占一栏，而是**排在「已学学案」的第一个**（角标仍是「正在学」）。
    ///   5) **候选学案不再限定当前年级，也不再要求已发布**（**v28**）。
    ///      旧写法候选只取 `Cobj = 当前年级`，于是历史学期（三上/三下/四上/四下）的「未学」
    ///      **永远是空的** —— 历史年级的学案根本进不了候选；已学那栏却不受影响（它按 Cid 取），
    ///      正好就是「历史记录只保存了已学学案」那个现象。
    ///      同理**不能再卡 `Cpublish=1`**：判据是「老师点过上课」（教学事实），而四年级那批
    ///      点过课的学案恰好一条都没发布，卡着发布状态它们照样出不来。
    ///      ⚠️ 但配置开关**关掉**时仍按旧行为只列已发布的（见 <c>Load</c>）。
    ///
    ///   ⚠️ **届别对齐**（v28，配合第 5 条）：`Skdj.Ssgrade/SSclass` 记的是**上课当时**的年级班级，
    ///      升班后不会更新 → 同一个 `(5, 5)` 里混着「现在的 5 年 5 班」和「上一届的 5 年 5 班
    ///      （现在是 6 年 5 班）」两批记录。实测 2026-05 那批 `SSgrade=5,SSclass=5` 的课
    ///      （第11课查表计算 / 期末检测…）其实属于现在的 6-5 班，放开年级后会误挂给现在的 5-5 班。
    ///      判据：一条记录所属届别的「年级 − 学年起始年」必须等于该生的同一个值
    ///      （学年从 9 月起算）。见 <c>LoadTeach</c> / <c>AcademicYear</c>。
    ///
    ///   ⚠️ 容错：`Skdj` **整表读不到**（老库缺表）→ 点过上课的集合为空、最近一课退回 `Room.Rcid`。
    ///      兜底**只在整表读不到时**才做：否则「今天没点课」会被 `Room.Rcid` 的残留值
    ///      兜出一个「正在学」，等于「限当天」彻底失效（v27 修的正是这个）。
    ///      配置开关 `EnableUnlearnNeedClassStart` 关掉 → 退回「只要发布了就显示」的旧行为。
    /// </summary>
    public static class CourseCard
    {
        /// <summary>学期选项卡的年级区间（信息科技从三年级开课，到六年级毕业）</summary>
        public const int GradeFrom = 3;
        public const int GradeTo = 6;

        private static readonly string[] GradeCnWords = { "", "一", "二", "三", "四", "五", "六" };

        // ══════════════ 数据模型 ══════════════

        /// <summary>一张学案卡片</summary>
        public class Card
        {
            public int Cid;
            public string Title = "";
            /// <summary>学案分类（Courses.Cclass）—— 注意是「分类」，不是班级</summary>
            public string CClass = "";
            public int Cobj;
            public int Cterm;
            public int Cks;
            /// <summary>
            /// 是否已发布（`Courses.Cpublish`）。
            ///
            /// ⚠️ v28：它**只用于两处**——① 标题撞车时优先挑已发布的那一个；② 配置开关**关掉**时
            /// 退回旧行为（未学段只列已发布的）。开关**打开**时判据是「老师点过上课」，与它无关。
            /// ⚠️ `Cpublish` 是 **bit** 列，读它**不能**用 <c>ToInt</c>（`int.TryParse("True")` 静默返回 0）
            /// → 必须走 <c>ToBool</c>。
            /// </summary>
            public bool Publish;
            /// <summary>是否已学</summary>
            public bool Done;
            /// <summary>
            /// 是否「本班**今天**上课的那一课」（取自 `Skdj` 当天最新一条，见 <c>LoadTeach</c>）。
            /// true 时角标显示「正在学」—— v28 起它不再单独占一栏，而是排在「已学学案」的第一个。
            /// </summary>
            public bool Teaching;
            /// <summary>本课等第（只有配了评价、且该生有数据的学案才有值）</summary>
            public string Grade = "";
            /// <summary>已提交作业的环节数</summary>
            public int WorkDone;
            /// <summary>要求提交作业的环节数</summary>
            public int WorkTotal;
        }

        // ══════════════ 文字 ══════════════

        public static string GradeCn(int grade)
        {
            if (grade >= 1 && grade < GradeCnWords.Length) { return GradeCnWords[grade]; }
            return grade.ToString();
        }

        /// <summary>学期短标签：5/1 →「五上」</summary>
        public static string TermLabel(int grade, int term)
        {
            return GradeCn(grade) + (term == 2 ? "下" : "上");
        }

        /// <summary>学期全称：5/1 →「五年级第一学期」</summary>
        public static string TermFull(int grade, int term)
        {
            return GradeCn(grade) + "年级" + (term == 2 ? "第二学期" : "第一学期");
        }

        // ══════════════ 取数 ══════════════

        /// <summary>
        /// 取该生的全部学案卡片（未学 + 已学，含作业进度与本课等第）。
        /// </summary>
        /// <param name="sid">学生 Sid</param>
        /// <param name="simiSid">「班级级」模拟学生 ID（0 减去 入学年|年级|班级），沿用旧版 readCids 的写法</param>
        /// <param name="snum">学号</param>
        /// <param name="sgrade">年级</param>
        /// <param name="sclass">班级</param>
        /// <param name="hid">本班任课教师 ID（Courses.Chid）</param>
        public static List<Card> Load(int sid, int simiSid, string snum, int sgrade, int sclass, int hid)
        {
            List<Card> list = new List<Card>();
            if (string.IsNullOrEmpty(snum) || sgrade <= 0) { return list; }

            HashSet<int> doneIds = LoadDoneCids(sid, simiSid, snum);

            // ① 候选学案：本班任课教师 + **全部年级** + 未归档（不限学期、**不限发布状态**）
            //    ⚠️ v28 放开年级：旧写法限定 `Cobj=@G`，历史学期（三上/三下/四上/四下）的「未学」
            //       永远是空的 —— 历史年级的学案根本进不了候选（已学那栏按 Cid 取，所以不受影响，
            //       正好就是「历史记录只保存了已学学案」那个现象）。
            //    ⚠️ v28 放开 `Cpublish`：未学段的判据是「老师点过上课」（教学事实），与发布状态无关，
            //       而四年级那批点过课的学案恰好一条都没发布。发布状态只用于：① 标题撞车时挑重
            //       ② 配置开关**关掉**时退回旧行为（只列已发布的）。
            //    ⚠️ 这里**先不过滤「已学」** —— 要拿全量候选去和 Skdj 的学案标题做匹配（见 LoadTeach）
            List<Card> cand = LoadFromCourses(
                "select Cid, ISNULL(Ctitle,'') as Ctitle, ISNULL(Cclass,'') as Cclass, "
                + "ISNULL(Cobj,0) as Cobj, ISNULL(Cterm,0) as Cterm, ISNULL(Cks,0) as Cks, "
                + "ISNULL(Cpublish,0) as Cpublish "
                + "from Courses where Chid=@Hid and Cdelete=0 and Cold=0 "
                + "order by Cobj asc, Cterm asc, Cks asc, Cid asc",
                new SqlParameter("@Hid", SqlDbType.Int) { Value = hid },
                null, false, new HashSet<int>());

            // v25/v27/v28：本班「点过上课的学案集合」（不限时间）与「**今天**上课那一课」（见 LoadTeach）
            HashSet<int> taught;
            int teachCid;
            LoadTeach(sgrade, sclass, hid, cand, out taught, out teachCid);

            // ① 未学 = 本班**点过上课**的学案 − 该生已学
            //    ⚠️ 开关关掉时退回旧行为：候选里凡该生没学过**且已发布**的都列
            bool onlyStarted = XmlHelp.GetUnlearnNeedClassStart();
            List<Card> fresh = new List<Card>();
            foreach (Card c in cand)
            {
                if (doneIds.Contains(c.Cid)) { continue; }
                // ⚠️ 候选现在是**全年级**的（见上），别把「未来年级」的学案漏出来：
                //    实测关掉开关后 5 年级学生会看到 4 张 6 年级学案
                if (c.Cobj > sgrade) { continue; }
                if (onlyStarted && !taught.Contains(c.Cid)) { continue; }
                if (!onlyStarted && !c.Publish) { continue; }
                fresh.Add(c);
            }
            list.AddRange(fresh);

            // ② 已学：完成清单里的学案（跨年级跨学期）
            if (doneIds.Count > 0)
            {
                list.AddRange(LoadFromCourses(
                    "select Cid, ISNULL(Ctitle,'') as Ctitle, ISNULL(Cclass,'') as Cclass, "
                    + "ISNULL(Cobj,0) as Cobj, ISNULL(Cterm,0) as Cterm, ISNULL(Cks,0) as Cks, "
                    + "ISNULL(Cpublish,0) as Cpublish "
                    + "from Courses where Cid in (" + JoinInts(doneIds) + ") "
                    + "order by Cobj asc, Cterm asc, Cks asc, Cid asc",
                    null, null, true, doneIds));
            }

            // 角标「正在学」只挂**本班今天上课那一课**（已学、未学都算）
            // ⚠️ 必须放在②之后：这张卡很可能走的是「已学」那一支
            // ⚠️ v27：teachCid = 0 表示「本班今天没点过课」→ 谁都不挂「正在学」
            //    （旧版会一直挂着上一次课的角标 —— 实测 5 年 5 班 09-23 的课挂到了 09-29）
            if (teachCid > 0)
            {
                foreach (Card c in list)
                {
                    if (c.Cid == teachCid) { c.Teaching = true; }
                }
            }

            FillWorkProgress(list, snum);
            FillGrades(list, snum, sgrade, sclass);
            return list;
        }

        // ══════════════ v25：本班「上课登记」→ 学案编号 ══════════════

        /// <summary>
        /// 从 <c>Skdj</c>（上课登记表）解析本班的两件事：
        ///   <paramref name="taught"/> = **本班点过上课**的学案编号集合（**不限时间**，供「未学学案」过滤）；
        ///   <paramref name="latest"/> = **本班「今天」上课那一课**的学案编号（不是今天 → 返回 0）。
        ///
        /// ⚠️ `Skdj` **只存学案标题 `Ssctitle`、没有 Cid** ⇒ 只能拿 `(上课年级, 标题)` 去
        /// <paramref name="cand"/>（候选学案：同教师 + **全部年级** + 未归档）里匹配成 Cid。
        /// 同一个 (年级, 标题) 撞上多个候选时**优先取唯一「已发布」的那一个**，仍不唯一就整条丢弃
        /// （宁可少列，不可错列）。见 <c>PickCid</c>。
        ///
        /// ⚠️ **不按 `Ssgrade` 过滤**（v28）：历史年级的课也要认，否则历史学期（三上/三下/四上/四下）
        /// 的「未学」恒空 —— 这正是「历史记录只保存了已学学案」那个现象的根因。
        ///
        /// ⚠️ **届别对齐**（v28）：`Ssgrade/SSclass` 是**上课当时**的年级班级，升班不更新，
        /// 所以同一个 `(5, 5)` 里混着两届 ——「现在的 5 年 5 班」与「上一届的 5 年 5 班（现在是 6 年 5 班）」。
        /// 实测 2026-05 那批 `SSgrade=5,SSclass=5` 的课（第11课查表计算 / 期末检测…）其实属于现在的 6-5 班；
        /// 放开年级后若不筛届别，它们会被误挂给现在的 5-5 班当「未学」。
        /// 判据：记录的「年级 − 学年起始年」必须等于该生的同一个值（学年 9 月起算，见 <c>AcademicYear</c>）。
        ///
        /// ⚠️ 「正在学」**不能只看 `Room.Rcid`**：点过「下课」会被清成 null
        /// （`UPDATE Room SET Rset=0,Rcid=null WHERE Rset=1 and Rhid=…`），而没下过课的班级
        /// 又留着一堆**过期残留值**（实测 5 年 1~5 班留着好几天前的旧学案、5 年 6 班是 null）。
        /// 所以以 `Skdj` 里 `Ssdate` 最新的一条为准。
        ///
        /// ⚠️ v27 加「**当天**」时效：只有 `Ssdate` 落在**今天**的课才算「正在学」。
        /// 实测 5 年 5 班 09-23 19:35 点过「顺序结构」，到 09-29 还挂着「正在学」——
        /// 老师早上下课了、学生也从没学过它，却既不在「未学」也不在「已学」。
        /// 「今天」用 <c>DateTime.Today</c>（Web 服务器）算，与写入端 `start.aspx.cs`
        /// 的 `DateTime.Now` **同源**，不依赖数据库服务器时钟。
        ///
        /// 容错：老库没有 Skdj 表 / 参数不全 → `taught` 为空、`latest` 退回 `Room.Rcid`。
        /// </summary>
        public static void LoadTeach(int sgrade, int sclass, int hid, List<Card> cand,
            out HashSet<int> taught, out int latest)
        {
            taught = new HashSet<int>();
            latest = 0;
            if (sgrade <= 0 || sclass <= 0 || hid <= 0 || cand == null || cand.Count == 0) { return; }

            // 候选索引：(年级|标题) → 该键下的候选卡；同键多个时按 PickCid 挑重
            Dictionary<string, List<Card>> byKey = new Dictionary<string, List<Card>>();
            foreach (Card c in cand)
            {
                string t = (c.Title == null ? "" : c.Title.Trim());
                if (t.Length == 0) { continue; }
                string k = c.Cobj.ToString() + "|" + t;
                List<Card> bucket;
                if (!byKey.TryGetValue(k, out bucket)) { bucket = new List<Card>(); byKey[k] = bucket; }
                bucket.Add(c);
            }

            // 届别常量：该生「年级 − 学年起始年」—— 同一届的这个值恒定
            int target = sgrade - AcademicYear(DateTime.Today);

            // Skdj 是否**整表可用**（决定要不要退回 Room.Rcid 兜底，见说明）
            bool skdjOk = false;
            try
            {
                DateTime today = DateTime.Today;
                SqlParameter[] ps = {
                    new SqlParameter("@C", SqlDbType.Int) { Value = sclass },
                    new SqlParameter("@H", SqlDbType.Int) { Value = hid }
                };
                // ⚠️ 不按 Ssgrade 过滤（历史年级的课也要认），也不在 SQL 里聚合 ——
                //    必须**先按届别筛掉「别的届」的记录**，再对同一条课取最新时间
                DataTable dt = DbHelperSQL.Query(
                    "select Ssgrade as g, ISNULL(Ssctitle,'') as t, Ssdate as d "
                    + "from Skdj where SSclass=@C and Sstid=@H order by Ssdate desc", ps).Tables[0];
                skdjOk = true;

                // (年级|标题) → 最近一次点课时间；另记「今天点过」的键
                Dictionary<string, DateTime> newest = new Dictionary<string, DateTime>();
                HashSet<string> todayKeys = new HashSet<string>();
                foreach (DataRow row in dt.Rows)
                {
                    int g = ToInt(row["g"]);
                    string t = row["t"].ToString().Trim();
                    if (g <= 0 || t.Length == 0 || !(row["d"] is DateTime)) { continue; }
                    DateTime d = (DateTime)row["d"];
                    // 届别对齐：这条记录属于哪一届，必须与该生同届
                    if (g - AcademicYear(d) != target) { continue; }

                    string k = g.ToString() + "|" + t;
                    DateTime old;
                    if (!newest.TryGetValue(k, out old) || d > old) { newest[k] = d; }
                    if (d >= today && d < today.AddDays(1)) { todayKeys.Add(k); }
                }

                // 按最近点课时间倒序 → 第一条「今天点过」的就是最近这一节课
                List<KeyValuePair<string, DateTime>> arr =
                    new List<KeyValuePair<string, DateTime>>(newest);
                arr.Sort((a, b) => b.Value.CompareTo(a.Value));
                foreach (KeyValuePair<string, DateTime> kv in arr)
                {
                    List<Card> bucket;
                    if (!byKey.TryGetValue(kv.Key, out bucket)) { continue; }
                    int cid = PickCid(bucket);
                    if (cid <= 0) { continue; }
                    taught.Add(cid);
                    if (latest <= 0 && todayKeys.Contains(kv.Key)) { latest = cid; }
                }
            }
            catch
            {
                // 老库没有 Skdj → 点过上课的集合为空（配合开关会退化成「不列未学」）
            }

            // ⚠️ v27：兜底**只留给「Skdj 整表读不到」**的老库降级路径。
            //    若写成 `if (latest <= 0)`，那么「今天没点课」也会被 Room.Rcid 的
            //    残留值兜出一个「正在学」→「限当天」直接失效（5-5 就是这个坑）。
            if (!skdjOk) { latest = RoomRcid(sgrade, sclass); }
        }

        /// <summary>
        /// 学年起始年（**9 月**起算）：2026-09-29 → 2026；2026-05-06 → 2025。
        ///
        /// `Skdj.Ssgrade` 是上课当时的年级且升班不更新，靠「年级 − 学年起始年」这个常量
        /// 把「同一届」的记录认出来（见 <c>LoadTeach</c> 的届别对齐）。
        /// </summary>
        private static int AcademicYear(DateTime d)
        {
            return d.Month >= 9 ? d.Year : d.Year - 1;
        }

        /// <summary>
        /// 同一个 (年级, 标题) 撞上多个候选学案时挑一个：
        /// 只有一个候选 → 用它；多个候选 → **有且只有一个「已发布」时用它**，否则返回 0（不可判定，丢弃）。
        /// 宁可少列，不可错列。
        /// </summary>
        private static int PickCid(List<Card> group)
        {
            if (group == null || group.Count == 0) { return 0; }
            if (group.Count == 1) { return group[0].Cid; }
            int found = 0;
            foreach (Card c in group)
            {
                if (!c.Publish) { continue; }
                if (found > 0) { return 0; }
                found = c.Cid;
            }
            return found;
        }

        /// <summary>
        /// 本班 <c>Room.Rcid</c>（老师点「上课」时选中的学案）；取不到返回 0。
        ///
        /// ⚠️ 只当**老库降级兜底**用（`Skdj` 整表读不到时）：点过「下课」会被清成 null，
        /// 没下过课的班级又留着过期值（实测 5 年 5 班 `Rcid=28227` 是 09-23 那次的残留）。
        /// 另外**不要用 `Dal.Room.GetRcid`** —— 它的 SQL 带 `Rset=1`（只在「正在上课」那段时间有效）。
        /// </summary>
        private static int RoomRcid(int grade, int klass)
        {
            if (grade <= 0 || klass <= 0) { return 0; }
            try
            {
                SqlParameter[] ps = {
                    new SqlParameter("@G", SqlDbType.Int) { Value = grade },
                    new SqlParameter("@C", SqlDbType.Int) { Value = klass }
                };
                string s = DbHelperSQL.FindString("select Rcid from Room where Rgrade=@G and Rclass=@C", ps);
                return ToInt(s);
            }
            catch
            {
                return 0;
            }
        }

        /// <summary>
        /// 「这个学生**本人**完成过哪些学案」的合并清单。
        ///
        /// ⚠️ **刻意不加 Vterm/Vgrade/Fterm/Fgrade 等过滤** —— 旧版每张表都按「本学期+本年级」筛，
        /// 导致切到历史学期一张卡都没有。这里要的是「这个学生这一辈子学过哪些学案」。
        ///
        /// 六路来源（缺一路对应学案就会一直挂在「未学」）：
        ///   Solves            测验
        ///   SurveyFeedback    问卷 / 收集表
        ///   TopicReply        讨论
        ///   Works             作品提交
        ///   TxtFormBack       填表（经 TxtForm.Mid = Rmid 拿 Mcid）
        ///   MenuWorks         阅读任务标记已学（经 ListMenu.Lid = klid 拿 Lcid）
        ///
        /// ⚠️ **v26：不再并入「班级级假学生」（simiSid）那一脉**。
        ///   老师给**全班**统一标记的完成记录写在 `MenuWorks.ksid = -(入学年*100+年级*10+班级)`
        ///   这个假学生名下，它只说明「这一课在班里上过了」，**不代表这个学生本人学过**。
        ///   实测 5-6 班「流程图描述算法」的"已学"就只来自这条班级级记录（`ksid=-202256`），
        ///   于是个人学习记录为 0 的胡彦迪（20220608）也看到它躺在「已学」里。
        ///   老师「点上课」≠ 该生已学 —— 点过课的学案若本人没学，会老实挂在「未学学案」等他去学。
        /// </summary>
        /// <param name="simiSid">v26 起**不再使用**（保留形参以兼容 myinfo.aspx.cs 的调用）</param>
        private static HashSet<int> LoadDoneCids(int sid, int simiSid, string snum)
        {
            HashSet<int> set = new HashSet<int>();
            try
            {
                string sql = @"
select distinct cid from (
    select Vcid as cid from Solves where Vsid = @Sid
    union select Fcid as cid from SurveyFeedback where Fnum = @Snum
    union select Rcid as cid from TopicReply where Rsnum = @Snum
    union select Wcid as cid from Works where Wnum = @Snum
    union select f.Mcid as cid from TxtForm f
           inner join TxtFormBack b on f.Mid = b.Rmid where b.Rsnum = @Snum
    union select m.Lcid as cid from ListMenu m
           inner join MenuWorks k on k.klid = m.Lid where k.ksid = @Sid
) t
where cid is not null and cid > 0";
                SqlParameter[] ps = {
                    new SqlParameter("@Sid", SqlDbType.Int) { Value = sid },
                    new SqlParameter("@Snum", SqlDbType.NVarChar, 50) { Value = snum.Trim() }
                };
                DataTable dt = DbHelperSQL.Query(sql, ps).Tables[0];
                foreach (DataRow row in dt.Rows)
                {
                    int cid = ToInt(row[0]);
                    if (cid > 0) { set.Add(cid); }
                }
            }
            catch
            {
                // 老库缺某张表 / 列名不同时不阻塞页面：退化为「没有已学学案」
            }
            return set;
        }

        /// <summary>按 Courses 取一批卡片；<paramref name="done"/> = 是否标为已学。</summary>
        private static List<Card> LoadFromCourses(string sql, SqlParameter p1, SqlParameter p2,
            bool done, HashSet<int> doneIds)
        {
            List<Card> list = new List<Card>();
            try
            {
                List<SqlParameter> ps = new List<SqlParameter>();
                if (p1 != null) { ps.Add(p1); }
                if (p2 != null) { ps.Add(p2); }

                DataTable dt = DbHelperSQL.Query(sql, ps.ToArray()).Tables[0];
                foreach (DataRow row in dt.Rows)
                {
                    int cid = ToInt(row["Cid"]);
                    if (cid <= 0) { continue; }
                    Card c = new Card();
                    c.Cid = cid;
                    c.Title = row["Ctitle"] == DBNull.Value ? "" : row["Ctitle"].ToString().Trim();
                    c.CClass = row["Cclass"] == DBNull.Value ? "" : row["Cclass"].ToString().Trim();
                    c.Cobj = ToInt(row["Cobj"]);
                    c.Cterm = ToInt(row["Cterm"]);
                    c.Cks = ToInt(row["Cks"]);
                    // ⚠️ `Cpublish` 是 **bit** 列 → 必须走 ToBool（ToInt 读 "True" 会静默返回 0）
                    c.Publish = dt.Columns.Contains("Cpublish") && ToBool(row["Cpublish"]);
                    c.Done = done;
                    // 未学列表里可能混进「其实已经学过」的（清单里 Cid 不在 Courses 里被删过等）→ 以清单为准
                    if (!done && doneIds.Contains(cid)) { continue; }
                    list.Add(c);
                }
            }
            catch
            {
                // 取不到就当没有
            }
            return list;
        }

        /// <summary>
        /// 作业完成情况：分母 = 该学案「要求交作业」的环节数，分子 = 该生其中已完成的环节数。
        /// 两类环节都要数：
        ///   ① 作品类 —— ListMenu ⋈ Mission（Mupload=1），口径与教师端 <c>HasWork</c> 同一把尺；
        ///   ② 数据收集表 —— ListMenu(Ltype=40) ⋈ QfTask。收集表环节**没有 Mission 记录**
        ///      （ListMenu.Lxid 存的是 qid，指向 QfTask），必须单独查；学生交了收集表即该环节完成。
        /// </summary>
        private static void FillWorkProgress(List<Card> cards, string snum)
        {
            if (cards.Count == 0) { return; }
            string inList = JoinCardIds(cards);

            Dictionary<int, HashSet<int>> need = new Dictionary<int, HashSet<int>>();

            // ① 作品类环节
            try
            {
                string sql = @"
select m.Lcid as cid, m.Lid as lid
from ListMenu m
inner join Mission mi on mi.Mid = m.Lxid
where m.Lshow = 1 and mi.Mdelete = 0 and mi.Mupload = 1
  and m.Lcid in (" + inList + ")";
                foreach (DataRow row in DbHelperSQL.Query(sql).Tables[0].Rows)
                {
                    AddNeed(need, row);
                }
            }
            catch
            {
                // 老库没有 Mission 表 → 这一类环节不参与分母（need 为空时卡片显示「无需交作业」）
            }

            // ② 数据收集表环节。
            //    独立 try：老库没有 QfTask 表时只丢这一类，不能连累上面的作品类环节
            //    （原来是一个大 try + catch{return;}，加第二段后必须拆开）。
            try
            {
                string sql = @"
select m.Lcid as cid, m.Lid as lid
from ListMenu m
inner join QfTask q on q.Qid = m.Lxid
where m.Lshow = 1 and m.Ltype = 40
  and m.Lcid in (" + inList + ")";
                foreach (DataRow row in DbHelperSQL.Query(sql).Tables[0].Rows)
                {
                    AddNeed(need, row);
                }
            }
            catch
            {
                // 老库没有 QfTask 表 → 收集表环节不参与分母
            }

            // 分子的完成证据：**不只是交作品**。
            //   一个环节可能是「交作品 / 回帖讨论 / 填自评 / 交收集表」中的任意一种，
            //   只数 Works 会让「只在讨论里完成了环节」的学生永远差一格
            //   （实测 24202：程致宇的「测试讨论」完成证据在 TopicReply 里 → 显示 1/2）。
            Dictionary<int, HashSet<int>> got = new Dictionary<int, HashSet<int>>();
            AddDoneLids(got,
                "select distinct Wcid as cid, Wlid as lid from Works "
                + "where Wnum = @Snum and Wcid in (" + inList + ") and Wlid > 0", snum);
            AddDoneLids(got,
                "select distinct Rcid as cid, Rlid as lid from TopicReply "
                + "where Rsnum = @Snum and Rcid in (" + inList + ") and Rlid > 0", snum);
            AddDoneLids(got,
                "select distinct Fcid as cid, Flid as lid from GaugeFeedback "
                + "where Fnum = @Snum and Fcid in (" + inList + ") and Flid > 0", snum);
            // ④ 数据收集表：提交证据在 QfData（收集表不写 MenuWorks），
            //    经 ListMenu.Lxid = QfData.Qid 映射回环节 Lid。同一学生重复提交=修改，只有一行。
            AddDoneLids(got,
                "select distinct m.Lcid as cid, m.Lid as lid from QfData d "
                + "inner join ListMenu m on m.Lxid = d.Qid and m.Ltype = 40 "
                + "where d.Dsnum = @Snum and m.Lcid in (" + inList + ")", snum);

            foreach (Card c in cards)
            {
                HashSet<int> s;
                if (!need.TryGetValue(c.Cid, out s)) { c.WorkTotal = 0; c.WorkDone = 0; continue; }
                c.WorkTotal = s.Count;
                int n = 0;
                HashSet<int> g;
                if (got.TryGetValue(c.Cid, out g))
                {
                    foreach (int lid in s)
                    {
                        if (g.Contains(lid)) { n++; }
                    }
                }
                c.WorkDone = n;
            }
        }

        /// <summary>
        /// 把一行 (cid, lid) 并进「应交作业的环节」集合。<c>lid</c> 用 HashSet 去重，
        /// 所以同一个 Lid 被两类环节查询同时命中也不会重复计数。
        /// </summary>
        private static void AddNeed(Dictionary<int, HashSet<int>> need, DataRow row)
        {
            int cid = ToInt(row["cid"]);
            int lid = ToInt(row["lid"]);
            if (cid <= 0 || lid <= 0) { return; }
            HashSet<int> s;
            if (!need.TryGetValue(cid, out s)) { s = new HashSet<int>(); need[cid] = s; }
            s.Add(lid);
        }

        /// <summary>
        /// 把一张「该生在某学案某环节留有记录」的结果并进 <paramref name="got"/>。
        /// 表结构对不上（老库没这张表）时静默跳过，不影响其它来源。
        /// </summary>
        private static void AddDoneLids(Dictionary<int, HashSet<int>> got, string sql, string snum)
        {
            try
            {
                SqlParameter[] ps = { new SqlParameter("@Snum", SqlDbType.NVarChar, 50) { Value = snum.Trim() } };
                foreach (DataRow row in DbHelperSQL.Query(sql, ps).Tables[0].Rows)
                {
                    int cid = ToInt(row["cid"]);
                    int lid = ToInt(row["lid"]);
                    if (cid <= 0 || lid <= 0) { continue; }
                    HashSet<int> s;
                    if (!got.TryGetValue(cid, out s)) { s = new HashSet<int>(); got[cid] = s; }
                    s.Add(lid);
                }
            }
            catch
            {
                // 缺表 / 缺列：这一路来源当作没有
            }
        }

        /// <summary>
        /// 本课等第角标。
        ///
        /// ⚠️ 先花一次查询问出「哪些学案配了评价」，**只给这些学案**调
        /// <c>GaugeCidReport.Load</c>（一个学案 5~6 次查询）——
        /// 否则一个五年级学生十几张卡就要几十次查询，页面会明显变慢。
        /// </summary>
        private static void FillGrades(List<Card> cards, string snum, int sgrade, int sclass)
        {
            if (cards.Count == 0) { return; }
            string inList = JoinCardIds(cards);

            HashSet<int> hasGauge = new HashSet<int>();
            try
            {
                string sql = @"
select distinct cid from (
    select m.Lcid as cid from ListMenu m
           inner join GaugeTask t on t.Tlid = m.Lid where m.Lcid in (" + inList + @")
    union select g.Fcid as cid from GaugeFeedback g where g.Fcid in (" + inList + @")
) t where cid is not null and cid > 0";
                foreach (DataRow row in DbHelperSQL.Query(sql).Tables[0].Rows)
                {
                    int cid = ToInt(row[0]);
                    if (cid > 0) { hasGauge.Add(cid); }
                }
            }
            catch
            {
                return;   // 老库没有评价表 → 卡片不显示等第
            }

            foreach (Card c in cards)
            {
                if (!c.Done || !hasGauge.Contains(c.Cid)) { continue; }
                try
                {
                    LearnSite.BLL.GaugeCidReport rep = LearnSite.BLL.GaugeCidReport.Load(c.Cid, sgrade, sclass);
                    GaugeResult r = rep.Calc(snum);
                    if (r != null && r.HasData) { c.Grade = r.Grade; }
                }
                catch
                {
                    // 单个学案算不出来不影响其它卡片
                }
            }
        }

        // ══════════════ 渲染 ══════════════

        /// <summary>学期选项卡 + 各学期的卡片网格（含切换用的内联脚本）。</summary>
        public static string Render(List<Card> cards, int sgrade, int curTerm)
        {
            int gFrom = Math.Min(GradeFrom, sgrade);
            int gTo = Math.Max(GradeTo, sgrade);
            if (gFrom < 1) { gFrom = 1; }
            if (curTerm != 2) { curTerm = 1; }

            StringBuilder b = new StringBuilder();
            b.Append("<div class=\"cc-wrap\">");
            b.Append(BuildTabs(gFrom, gTo, sgrade, curTerm));
            for (int g = gFrom; g <= gTo; g++)
            {
                for (int t = 1; t <= 2; t++)
                {
                    b.Append(BuildPane(cards, g, t, sgrade, curTerm));
                }
            }
            b.Append("</div>");
            b.Append(BuildScript());
            return b.ToString();
        }

        private static string BuildTabs(int gFrom, int gTo, int sgrade, int curTerm)
        {
            StringBuilder b = new StringBuilder();
            b.Append("<div class=\"cc-tabs\">");
            b.Append("<span class=\"cc-tabs-l\">学期</span>");
            for (int g = gFrom; g <= gTo; g++)
            {
                for (int t = 1; t <= 2; t++)
                {
                    string key = g.ToString() + "-" + t.ToString();
                    bool isCur = (g == sgrade && t == curTerm);
                    bool isFuture = (g > sgrade) || (g == sgrade && t > curTerm);
                    b.Append("<button type=\"button\" class=\"cc-tab");
                    if (isCur) { b.Append(" on"); }
                    if (isFuture) { b.Append(" future"); }
                    b.Append("\" data-tab=\"").Append(key).Append("\"");
                    if (isFuture) { b.Append(" title=\"还没到这一学期\""); }
                    b.Append(">").Append(H(TermLabel(g, t)));
                    if (isCur) { b.Append("<span class=\"cc-cur\">· 当前</span>"); }
                    b.Append("</button>");
                }
            }
            b.Append("</div>");
            return b.ToString();
        }

        private static string BuildPane(List<Card> cards, int g, int t, int sgrade, int curTerm)
        {
            List<Card> fresh = new List<Card>();   // 未学
            List<Card> past = new List<Card>();    // 已学
            Card teach = null;                     // 正在学（本班今天上课那一课，全站只有一张）
            foreach (Card c in cards)
            {
                if (c.Cobj != g || c.Cterm != t) { continue; }
                // ⚠️ v28：分栏收敛成两栏 —— 「正在学」不再单独占一栏，
                //    摘出来放到「已学学案」的**第一个**（角标仍是「正在学」）
                if (c.Teaching) { teach = c; continue; }
                if (c.Done) { past.Add(c); }
                else { fresh.Add(c); }
            }
            if (teach != null) { past.Insert(0, teach); }

            bool isCur = (g == sgrade && t == curTerm);
            StringBuilder b = new StringBuilder();
            b.Append("<div class=\"cc-pane");
            if (isCur) { b.Append(" on"); }
            b.Append("\" id=\"ccp-").Append(g).Append("-").Append(t).Append("\">");

            b.Append(SectionHead("未学学案", fresh.Count, "#fb923c"));
            b.Append("<div class=\"cc-grid\">");
            if (fresh.Count == 0)
            {
                b.Append("<div class=\"cc-none\">这一学期没有待学学案</div>");
            }
            else
            {
                foreach (Card c in fresh) { b.Append(CardHtml(c)); }
            }
            b.Append("</div>");

            // 已学：往期和本学期的都叫「已学」；「正在学」那张排在最前面（v28）
            b.Append(SectionHead("已学学案", past.Count, "#22c55e"));
            b.Append("<div class=\"cc-grid\">");
            if (past.Count == 0)
            {
                b.Append("<div class=\"cc-none\">这一学期还没有学过的学案</div>");
            }
            else
            {
                foreach (Card c in past) { b.Append(CardHtml(c)); }
            }
            b.Append("</div>");

            b.Append("</div>");
            return b.ToString();
        }

        private static string SectionHead(string title, int count, string dotColor)
        {
            StringBuilder b = new StringBuilder();
            b.Append("<div class=\"cc-sec\"><span class=\"cc-dot\" style=\"background:")
             .Append(dotColor).Append("\"></span>").Append(H(title))
             .Append("<span class=\"cc-cnt\">").Append(count).Append("</span>")
             .Append("</div>");
            return b.ToString();
        }

        private static string CardHtml(Card c)
        {
            // 三档：正在学（本班最近一次上课那一课）、已学、未学
            // ⚠️ v25 起「正在学」**只看** `Teaching`（= Skdj 里最近这一课），
            //    不再用 v17 的「已学 且 属当前学期」——那张卡现在老老实实叫「已学」
            string state;
            string label;
            string face;
            if (c.Teaching)
            {
                state = "now"; label = "正在学"; face = "\uD83C\uDF31";
            }
            else if (c.Done)
            {
                state = "done"; label = "已学"; face = "\uD83C\uDF4E";
            }
            else
            {
                state = "new"; label = "未学"; face = "\uD83C\uDF43";
            }

            StringBuilder b = new StringBuilder();
            b.Append("<div class=\"cc-card ").Append(state).Append("\">");
            b.Append("<a class=\"cc-link\" href=\"showcourse.aspx?cid=").Append(c.Cid).Append("\">");
            // 封面区：固定占卡片高度的 38%，没有缩略图也用彩色底撑住，避免「内容全挤到上面」
            b.Append("<div class=\"cc-bar\"><span class=\"cc-st\">").Append(label)
             .Append("</span><span class=\"cc-ico\">").Append(face).Append("</span></div>");
            b.Append("<div class=\"cc-body\">");
            b.Append("<div class=\"cc-title\">").Append(H(c.Title)).Append("</div>");
            b.Append("<div class=\"cc-meta\">").Append(H(MetaOf(c))).Append("</div>");
            b.Append(ProgHtml(c));
            b.Append("</div></a>");
            b.Append("<div class=\"cc-foot\">");
            b.Append(GradeHtml(c));
            // 「我的评价」入口：v22 起 student/mycoursegauge.aspx 已上线，改成真链接（相对同目录）
            b.Append("<a class=\"cc-entry\" href=\"mycoursegauge.aspx?cid=").Append(c.Cid)
             .Append("\" title=\"看这节课的评价：素养雷达 + 评价细目 + 成长曲线\">我的评价</a>");
            b.Append("</div></div>");
            return b.ToString();
        }

        private static string MetaOf(Card c)
        {
            string term = TermLabel(c.Cobj, c.Cterm);
            if (string.IsNullOrEmpty(c.CClass)) { return term; }
            return c.CClass + " · " + term;
        }

        private static string ProgHtml(Card c)
        {
            if (c.WorkTotal <= 0)
            {
                return "<div class=\"cc-prog none\"><span>无需交作业</span>"
                     + "<span class=\"cc-pb\"><i style=\"width:0\"></i></span></div>";
            }
            int pct = (int)Math.Round(c.WorkDone * 100.0 / c.WorkTotal);
            if (pct > 100) { pct = 100; }
            if (pct < 0) { pct = 0; }
            string cls = c.WorkDone >= c.WorkTotal ? " done" : "";
            return "<div class=\"cc-prog" + cls + "\"><span>作业 "
                 + c.WorkDone + "/" + c.WorkTotal + "</span>"
                 + "<span class=\"cc-pb\"><i style=\"width:" + pct.ToString() + "%\"></i></span></div>";
        }

        private static string GradeHtml(Card c)
        {
            if (!c.Done || string.IsNullOrEmpty(c.Grade))
            {
                return "<span class=\"cc-empty\">暂无评价</span>";
            }
            string cls = "cc-gr-4";
            if (c.Grade == "优秀") { cls = "cc-gr-1"; }
            else if (c.Grade == "良好") { cls = "cc-gr-2"; }
            else if (c.Grade == "合格") { cls = "cc-gr-3"; }
            return "<span class=\"cc-gr " + cls + "\">" + H(c.Grade) + "</span>";
        }

        /// <summary>选项卡切换。纯前端切显示，不产生回发。</summary>
        private static string BuildScript()
        {
            StringBuilder b = new StringBuilder();
            b.Append("<script type=\"text/javascript\">");
            b.Append("(function(){");
            b.Append("var bar=document.querySelector('.cc-tabs');if(!bar)return;");
            b.Append("var tabs=bar.querySelectorAll('.cc-tab');");
            b.Append("function go(key){");
            b.Append("var panes=document.querySelectorAll('.cc-pane'),i;");
            b.Append("for(i=0;i<panes.length;i++){");
            b.Append("panes[i].className=panes[i].id==='ccp-'+key?'cc-pane on':'cc-pane';}");
            b.Append("for(i=0;i<tabs.length;i++){");
            b.Append("var t=tabs[i],on=(t.getAttribute('data-tab')===key);");
            b.Append("var fut=t.className.indexOf('future')>=0;");
            b.Append("t.className=on?'cc-tab on':(fut?'cc-tab future':'cc-tab');}}");
            b.Append("for(var j=0;j<tabs.length;j++){");
            b.Append("(function(t){");
            b.Append("t.onclick=function(){");
            b.Append("if(t.className.indexOf('future')>=0)return;");
            b.Append("go(t.getAttribute('data-tab'));};})(tabs[j]);}");
            b.Append("})();");
            b.Append("</script>");
            return b.ToString();
        }

        // ══════════════ 小工具 ══════════════

        private static string JoinCardIds(List<Card> cards)
        {
            HashSet<int> ids = new HashSet<int>();
            foreach (Card c in cards) { if (c.Cid > 0) { ids.Add(c.Cid); } }
            return JoinInts(ids);
        }

        private static string JoinInts(HashSet<int> ids)
        {
            StringBuilder b = new StringBuilder();
            foreach (int id in ids)
            {
                if (b.Length > 0) { b.Append(","); }
                b.Append(id.ToString());
            }
            if (b.Length == 0) { b.Append("0"); }
            return b.ToString();
        }

        private static int ToInt(object v)
        {
            if (v == null || v == DBNull.Value) { return 0; }
            int r;
            if (int.TryParse(v.ToString(), out r)) { return r; }
            return 0;
        }

        /// <summary>
        /// 读 **bit** 列。⚠️ `ToInt` 读不了它 —— `int.TryParse("True")` 会**静默返回 0**，
        /// 于是「已发布」被当成「未发布」（本项目在 `GaugeTask.Tself/Tpeer` 上踩过同一个坑）。
        /// </summary>
        private static bool ToBool(object v)
        {
            if (v == null || v == DBNull.Value) { return false; }
            if (v is bool) { return (bool)v; }
            string s = v.ToString().Trim();
            return s == "1" || s == "True" || s == "true" || s == "TRUE";
        }

        private static string H(string s)
        {
            if (string.IsNullOrEmpty(s)) { return ""; }
            return s.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;")
                    .Replace("\"", "&quot;");
        }
    }
}
