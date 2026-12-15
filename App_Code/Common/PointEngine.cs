using System;
using System.Collections.Generic;
using LearnSite.Dal;
using LearnSite.Model;

namespace LearnSite.Common
{
    /// <summary>
    /// 积分内核：所有来源统一走 Award，禁止调用方自己判断开关 / 上限。
    /// Award 返回实际入账分值；0 表示被开关、每日上限、唯一索引或余额下限拦下。
    /// </summary>
    public static class PointEngine
    {
        private static readonly Point dal = new Point();

        public static int Award(int ssid, string source, string objId, int delta, string note, string operatorName)
        {
            if (delta <= 0) { return 0; }
            if (!BoolCfg("EnablePoints", true)) { return 0; }
            return dal.Apply(ssid, source, objId, delta, note, operatorName,
                IntCfg("DailyEarnCap", 50), IntCfg("DailyFloor", 0), true);
        }

        /// <summary>扣减积分（课堂违纪等），余额不低于 DailyFloor。</summary>
        public static int Deduct(int ssid, string source, string objId, int points, string note, string operatorName)
        {
            if (points <= 0) { return 0; }
            if (!BoolCfg("EnablePoints", true)) { return 0; }
            return -dal.Apply(ssid, source, objId, -points, note, operatorName,
                IntCfg("DailyEarnCap", 50), IntCfg("DailyFloor", 0), false);
        }

        /// <summary>教师手动调整：不占每日上限；正数可加，负数扣到下限为止。</summary>
        public static int Adjust(int ssid, int delta, string note, string operatorName)
        {
            if (delta == 0) { return 0; }
            return dal.Apply(ssid, "adjust", null, delta, note, operatorName,
                IntCfg("DailyEarnCap", 50), IntCfg("DailyFloor", 0), false);
        }

        /// <summary>
        /// 通用消费（不绑定商品）。返回是否成功。
        /// 兑换商品请用 <see cref="LearnSite.Bll.Point.Exchange"/>，那里会把兑换记录和流水放同一事务。
        /// </summary>
        public static bool Spend(int ssid, int cost, string memo, string operatorName)
        {
            if (cost <= 0) { return false; }
            int r = dal.Apply(ssid, "shop", null, -cost, memo, operatorName,
                IntCfg("DailyEarnCap", 50), IntCfg("DailyFloor", 0), false);
            return r != 0;
        }

        public static int Balance(int ssid)
        {
            if (ssid <= 0) { return 0; }
            return dal.Balance(ssid);
        }

        public static int TotalEarned(int ssid)
        {
            if (ssid <= 0) { return 0; }
            return dal.TotalEarned(ssid);
        }

        public static int TodayEarned(int ssid)
        {
            if (ssid <= 0) { return 0; }
            return dal.SumToday(ssid);
        }

        public static int WeekEarned(int ssid)
        {
            if (ssid <= 0) { return 0; }
            return dal.SumWeek(ssid);
        }

        public static int ClassRank(int ssid, int grade, int klass, out int total)
        {
            return dal.ClassRank(ssid, grade, klass, out total);
        }

        public static int IntCfg(string key, int def)
        {
            return PointConfig.Int(key, def);
        }

        public static bool BoolCfg(string key, bool def)
        {
            return PointConfig.Bool(key, def);
        }

        public static decimal DecimalCfg(string key, decimal def)
        {
            return PointConfig.Decimal(key, def);
        }

        public static PointLevel LevelOf(int ssid)
        {
            return PointLevel.Of(TotalEarned(ssid));
        }

        /// <summary>游戏免积分模式（教师后台开关，作为未单独设置游戏的默认值）</summary>
        public static bool FreeGameMode()
        {
            return BoolCfg("GameFreeMode", false);
        }

        /// <summary>
        /// 单个游戏的开放模式：free=免积分、points=需积分兑换、off=关闭。
        /// 配置键 GameMode 形如「sokoban=points;ztype=free」，未配置的游戏跟随全局开关。
        /// </summary>
        public static string GameMode(string key)
        {
            string k = (key == null ? "" : key.Trim().ToLower());
            string cfg = PointConfig.Str("GameMode", "");
            if (k.Length > 0 && cfg.Length > 0)
            {
                string[] parts = cfg.Split(';');
                for (int i = 0; i < parts.Length; i++)
                {
                    string[] kv = parts[i].Split('=');
                    if (kv.Length < 2) { continue; }
                    if (kv[0].Trim().ToLower() != k) { continue; }
                    string m = kv[1].Trim().ToLower();
                    if (m == "free" || m == "points" || m == "off") { return m; }
                }
            }
            return FreeGameMode() ? "free" : "points";
        }

        public static bool GameFree(string key)
        {
            return GameMode(key) == "free";
        }

        public static bool GameOff(string key)
        {
            return GameMode(key) == "off";
        }

        #region 来源接入辅助

        /// <summary>签到 +1（同一自然日只入账一次）</summary>
        public static void OnSignin(int ssid, string snum)
        {
            try
            {
                int p = IntCfg("SignIn", 1);
                if (p <= 0) { return; }
                Award(ssid, "signin", DateTime.Now.ToString("yyyy-MM-dd"), p, "每日签到", "system");
            }
            catch { }
        }

        /// <summary>课堂表现扣分 1:1 联动（只在扣分时调用）</summary>
        public static void OnAttitudeDeduct(int ssid, int points, string note, string objId, string operatorName)
        {
            try
            {
                if (points <= 0) { return; }
                if (!BoolCfg("EnableDeduct", true)) { return; }
                Deduct(ssid, "attitude", objId, points, string.IsNullOrEmpty(note) ? "课堂表现扣分" : note,
                    string.IsNullOrEmpty(operatorName) ? "system" : operatorName);
            }
            catch { }
        }

        /// <summary>课堂表现加分 1:1 联动。objId 每次唯一，保证同一天多次加分都能入账。</summary>
        public static void OnAttitudeAward(int ssid, int points, string note, string objId, string operatorName)
        {
            try
            {
                if (ssid <= 0 || points <= 0) { return; }
                Award(ssid, "attitude", objId, points, string.IsNullOrEmpty(note) ? "课堂表现加分" : note,
                    string.IsNullOrEmpty(operatorName) ? "system" : operatorName);
            }
            catch { }
        }

        /// <summary>撤销课堂表现加分：写一条负向 attitude 流水把分扣回。</summary>
        public static void OnAttitudeAwardRefund(int ssid, int points, string note, string objId, string operatorName)
        {
            try
            {
                if (ssid <= 0 || points <= 0) { return; }
                Deduct(ssid, "attitude", objId, points, string.IsNullOrEmpty(note) ? "撤销表现加分" : note,
                    string.IsNullOrEmpty(operatorName) ? "system" : operatorName);
            }
            catch { }
        }

        /// <summary>
        /// 作品批改：只发作品分。作品类环节不发环节分（防"不交内容直接提交"刷分）。
        /// 系统评分采用 12 分制：12=G 10=A 8=B 6=C 4=D 2=E，只有 G~D 有分，E 与 0（已交未批）不发。
        /// </summary>
        public static void OnWorkScored(int wid, int wscore)
        {
            try
            {
                if (wid <= 0 || wscore <= 0) { return; }   // 0 = 已交未批，不发

                // 系统评分采用 12 分制：12=G 10=A 8=B 6=C 4=D 2=E
                string key;
                switch (wscore)
                {
                    case 12: key = "WorkG"; break;
                    case 10: key = "WorkA"; break;
                    case 8: key = "WorkB"; break;
                    case 6: key = "WorkC"; break;
                    case 4: key = "WorkD"; break;
                    default: key = null; break;          // E 档 0 分，只发环节分
                }

                System.Data.DataSet ds = LearnSite.DBUtility.DbHelperSQL.Query(
                    "SELECT TOP 1 Wnum FROM Works WHERE Wid=@wid",
                    new System.Data.SqlClient.SqlParameter("@wid", wid));
                if (ds == null || ds.Tables[0].Rows.Count == 0) { return; }
                string snum = Convert.ToString(ds.Tables[0].Rows[0]["Wnum"]);

                object sid = LearnSite.DBUtility.DbHelperSQL.GetSingle(
                    "SELECT TOP 1 Sid FROM Students WHERE Snum=@snum", new System.Data.SqlClient.SqlParameter("@snum", snum));
                if (sid == null || sid == DBNull.Value) { return; }
                int ssid = Convert.ToInt32(sid);

                // 同一份作品只入账一次：重评、隔天重评都不再发
                object dup = LearnSite.DBUtility.DbHelperSQL.GetSingle(
                    "SELECT TOP 1 Id FROM PointLedger WHERE Ssid=@ssid AND Source='work' AND ObjId=@obj",
                    new System.Data.SqlClient.SqlParameter("@ssid", ssid),
                    new System.Data.SqlClient.SqlParameter("@obj", wid.ToString()));
                if (dup != null && dup != DBNull.Value) { return; }

                int p = key == null ? 0 : IntCfg(key, WorkDefault(key));
                if (p > 0)
                {
                    Award(ssid, "work", wid.ToString(), p, "作品评分 " + wscore.ToString() + " 分", "system");
                }
            }
            catch { }
        }

        /// <summary>作品档位未配置时的生效默认值（与部署文档一致：G/A/B/C/D=5/4/3/2/1）</summary>
        private static int WorkDefault(string key)
        {
            switch (key)
            {
                case "WorkG": return 5;
                case "WorkA": return 4;
                case "WorkB": return 3;
                case "WorkC": return 2;
                case "WorkD": return 1;
                default: return 0;
            }
        }

        /// <summary>
        /// 老师手工打数据分/取消打分后，同步这条收集表对应的作品积分：
        /// 先撤掉旧的 work 流水，再按当前 Dscore（或表级 Qfull）折算后重新入账。
        /// </summary>
        public static void SyncQfWorkScore(int qid, int dsid)
        {
            try
            {
                if (qid <= 0 || dsid <= 0) { return; }
                System.Data.DataSet ds = LearnSite.DBUtility.DbHelperSQL.Query(
                    "SELECT TOP 1 t.Qaswork,t.Qfull,d.Dscore,d.Dfull FROM QfTask t INNER JOIN QfData d ON d.Qid=t.Qid WHERE t.Qid=@qid AND d.Dsid=@sid",
                    new System.Data.SqlClient.SqlParameter("@qid", qid),
                    new System.Data.SqlClient.SqlParameter("@sid", dsid));
                if (ds == null || ds.Tables[0].Rows.Count == 0) { return; }
                System.Data.DataRow row = ds.Tables[0].Rows[0];

                string objId = "Q" + qid.ToString();
                int n = LearnSite.DBUtility.DbHelperSQL.ExecuteSql(
                    "DELETE FROM PointLedger WHERE Ssid=@ssid AND Source='work' AND ObjId=@obj",
                    new System.Data.SqlClient.SqlParameter("@ssid", dsid),
                    new System.Data.SqlClient.SqlParameter("@obj", objId));
                if (n > 0) { RecalcAccount(dsid); }

                if (!(row["Qaswork"] != DBNull.Value && Convert.ToBoolean(row["Qaswork"]))) { return; }
                int dscore = row["Dscore"] == DBNull.Value ? -1 : Convert.ToInt32(row["Dscore"]);
                int dfull = row["Dfull"] == DBNull.Value ? 0 : Convert.ToInt32(row["Dfull"]);
                int qfull = row["Qfull"] == DBNull.Value ? 0 : Convert.ToInt32(row["Qfull"]);
                int full = dfull > 0 ? dfull : qfull;
                if (dscore < 0 || full <= 0) { return; }

                int pct = dscore * 100 / full;
                if (pct > 100) { pct = 100; }
                int p = pct >= 90 ? 4 : pct >= 70 ? 3 : pct >= 50 ? 2 : pct >= 30 ? 1 : 0;
                if (p <= 0) { return; }
                Award(dsid, "work", objId, p, "数据收集得分 " + dscore.ToString() + "/" + full.ToString(), "system");
            }
            catch { }
        }

        /// <summary>
        /// 取消批改：撤回这份作品的作品分与随它一起发的环节分，并重算账户。
        /// </summary>
        /// <summary>
        /// 取消批改：撤回这份作品的作品分（作品类环节本就不发环节分），并重算账户。
        /// </summary>
        public static void OnWorkUnscored(int wid)
        {
            try
            {
                if (wid <= 0) { return; }
                object ssidObj = LearnSite.DBUtility.DbHelperSQL.GetSingle(
                    "SELECT TOP 1 Wsid FROM Works WHERE Wid=@wid",
                    new System.Data.SqlClient.SqlParameter("@wid", wid));
                if (ssidObj == null || ssidObj == DBNull.Value) { return; }
                int ssid = Convert.ToInt32(ssidObj);
                if (ssid <= 0) { return; }

                int n = LearnSite.DBUtility.DbHelperSQL.ExecuteSql(
                    "DELETE FROM PointLedger WHERE Ssid=@ssid AND Source='work' AND ObjId=@obj",
                    new System.Data.SqlClient.SqlParameter("@ssid", ssid),
                    new System.Data.SqlClient.SqlParameter("@obj", wid.ToString()));

                if (n > 0) { RecalcAccount(ssid); }
            }
            catch { }
        }

        /// <summary>
        /// 收集表（qf）提交：
        ///   计分表（Qaswork=1）按 10 分制折算成作品积分，最高 4 分（≥90%→4、≥70%→3、≥50%→2、≥30%→1）；
        ///   不计分表发学案环节分（LessonStep）。
        /// 同一张表同一学生只入账一次，重复提交（修改）不重复计分。
        /// </summary>
        public static void OnQfSubmitted(int ssid, int cid, int qid, bool asWork, int got, int full)
        {
            try
            {
                if (ssid <= 0 || qid <= 0) { return; }
                string objId = "Q" + qid.ToString();

                if (asWork)
                {
                    if (got < 0 || full <= 0) { return; }   // 计分表但没认得分 / 没满分：不发
                    int pct = got * 100 / full;
                    int p = pct >= 90 ? 4 : pct >= 70 ? 3 : pct >= 50 ? 2 : pct >= 30 ? 1 : 0;
                    if (p <= 0) { return; }
                    if (AlreadyAwarded(ssid, "work", objId)) { return; }
                    Award(ssid, "work", objId, p, "收集表得分 " + got.ToString() + "/" + full.ToString(), "system");
                }
                else
                {
                    int step = IntCfg("LessonStep", 1);
                    if (step <= 0) { return; }
                    if (AlreadyAwarded(ssid, "lesson", objId)) { return; }
                    Award(ssid, "lesson", objId, step, "完成学案环节（收集表）", "system");
                }
            }
            catch { }
        }

        /// <summary>
        /// 测验提交：Survey.Vpoint=1（计分）按 得分/总分 折 10 分制，最高 4 分；
        /// Vpoint=0（不计分调查）发学案环节分。同一份测验每人只发一次。
        /// </summary>
        public static void OnSurveySubmitted(int ssid, int vid, bool pointOn, int got, int full)
        {
            try
            {
                if (ssid <= 0 || vid <= 0) { return; }
                string objId = "V" + vid.ToString();

                if (pointOn)
                {
                    if (got < 0 || full <= 0) { return; }
                    int pct = got * 100 / full;
                    if (pct > 100) { pct = 100; }
                    int p = pct >= 90 ? 4 : pct >= 70 ? 3 : pct >= 50 ? 2 : pct >= 30 ? 1 : 0;
                    if (p <= 0) { return; }
                    if (AlreadyAwarded(ssid, "work", objId)) { return; }
                    Award(ssid, "work", objId, p, "测验得分 " + got.ToString() + "/" + full.ToString(), "system");
                }
                else
                {
                    int step = IntCfg("LessonStep", 1);
                    if (step <= 0) { return; }
                    if (AlreadyAwarded(ssid, "lesson", objId)) { return; }
                    Award(ssid, "lesson", objId, step, "完成学案环节（调查）", "system");
                }
            }
            catch { }
        }

        /// <summary>
        /// 网页课件：学习时长与鼠标/键盘操作都达标后，发一次学案环节分。
        /// 只认 Ltype=38 的环节，避免被拿来刷分。
        /// </summary>
        public static void OnWareStudied(int ssid, int lid)
        {
            try
            {
                if (ssid <= 0 || lid <= 0) { return; }
                object lt = LearnSite.DBUtility.DbHelperSQL.GetSingle(
                    "SELECT TOP 1 Ltype FROM ListMenu WHERE Lid=@lid",
                    new System.Data.SqlClient.SqlParameter("@lid", lid));
                if (lt == null || lt == DBNull.Value || Convert.ToInt32(lt) != 38) { return; }

                int p = IntCfg("LessonStep", 1);
                if (p <= 0) { return; }
                string objId = "W" + lid.ToString();
                if (AlreadyAwarded(ssid, "lesson", objId)) { return; }
                Award(ssid, "lesson", objId, p, "完成网页课件学习", "system");
            }
            catch { }
        }

        /// <summary>表现分撤销/删除明细时，把当时扣掉的积分退回去（删掉那条扣分流水后重算）</summary>
        public static void OnAttitudeRefund(int ssid, int points, string objId)
        {
            try
            {
                if (ssid <= 0 || points <= 0 || string.IsNullOrEmpty(objId)) { return; }
                int n = LearnSite.DBUtility.DbHelperSQL.ExecuteSql(
                    "DELETE FROM PointLedger WHERE Ssid=@ssid AND Source='attitude' AND ObjId=@obj AND Delta<0",
                    new System.Data.SqlClient.SqlParameter("@ssid", ssid),
                    new System.Data.SqlClient.SqlParameter("@obj", objId));
                if (n > 0) { RecalcAccount(ssid); }
            }
            catch { }
        }

        private static bool AlreadyAwarded(int ssid, string source, string objId)
        {
            object o = LearnSite.DBUtility.DbHelperSQL.GetSingle(
                "SELECT TOP 1 Id FROM PointLedger WHERE Ssid=@ssid AND Source=@src AND ObjId=@obj",
                new System.Data.SqlClient.SqlParameter("@ssid", ssid),
                new System.Data.SqlClient.SqlParameter("@src", source),
                new System.Data.SqlClient.SqlParameter("@obj", objId));
            return o != null && o != DBNull.Value;
        }

        /// <summary>按流水重算某学生的逐条余额与账户汇总（删流水后用）</summary>
        private static void RecalcAccount(int ssid)
        {
            LearnSite.DBUtility.DbHelperSQL.ExecuteSql(
                "WITH run AS (SELECT Id, SUM(Delta) OVER (PARTITION BY Ssid ORDER BY Day, Id ROWS UNBOUNDED PRECEDING) AS bal "
                + "FROM PointLedger WHERE Ssid=@ssid) "
                + "UPDATE l SET Balance=r.bal FROM PointLedger l INNER JOIN run r ON r.Id=l.Id",
                new System.Data.SqlClient.SqlParameter("@ssid", ssid));

            LearnSite.DBUtility.DbHelperSQL.ExecuteSql(
                "UPDATE a SET Balance=CASE WHEN x.bal<0 THEN 0 ELSE x.bal END, TotalEarned=x.earn, Updated=GETDATE() "
                + "FROM PointAccount a CROSS APPLY (SELECT ISNULL(SUM(Delta),0) AS bal, ISNULL(SUM(CASE WHEN Delta>0 THEN Delta ELSE 0 END),0) AS earn "
                + "FROM PointLedger WHERE Ssid=a.Ssid) x WHERE a.Ssid=@ssid",
                new System.Data.SqlClient.SqlParameter("@ssid", ssid));
        }

        /// <summary>打字：完成一节 / 优秀（同一对象同一天只入账一次，优秀优先）</summary>
        public static void OnTyping(int ssid, string objId, bool excellent, string note)
        {
            try
            {
                if (ssid <= 0 || string.IsNullOrEmpty(objId)) { return; }
                int p = excellent ? IntCfg("TypeExcellent", 3) : IntCfg("TypeLessonDone", 2);
                if (p <= 0) { return; }
                Award(ssid, "typing", objId, p, note, "system");

                // 打字类成绩入账后，顺带发每日首练、结算上周班级周榜
                OnTypingDaily(ssid);
                SettleTypingBoard(ssid);
            }
            catch { }
        }

        /// <summary>每日首练：每个自然日第一次打字只发一次（TypeFirst，默认 1 分）</summary>
        public static void OnTypingDaily(int ssid)
        {
            try
            {
                if (ssid <= 0) { return; }
                int p = IntCfg("TypeFirst", 1);
                if (p <= 0) { return; }
                string objId = "D" + DateTime.Now.ToString("yyyyMMdd");
                if (AlreadyAwarded(ssid, "typing", objId)) { return; }
                Award(ssid, "typing", objId, p, "每日首练", "system");
            }
            catch { }
        }

        /// <summary>
        /// 打字活动（Ltype=99）提交：完成发 TypeLessonDone，达到优秀线发 TypeExcellent。
        /// 优秀线按题型取 TypeWpmZh（中文，字/分）/ TypeWpmEn（英文，WPM），并要求正确率≥95%。
        /// 同一活动同一天只入账一次；随后顺带发每日首练、结算周榜。
        /// </summary>
        public static void OnTypingActivity(int ssid, int mid, string mode, int speed, double accuracy)
        {
            try
            {
                if (ssid <= 0 || mid <= 0) { return; }
                string m = TypingActivityConfig.NormalizeMode(mode);
                bool chinese = m != null && m.StartsWith("cn", StringComparison.OrdinalIgnoreCase);
                int line = chinese ? IntCfg("TypeWpmZh", 15) : IntCfg("TypeWpmEn", 15);
                bool excellent = accuracy >= 0.95 && line > 0 && speed >= line;
                int p = excellent ? IntCfg("TypeExcellent", 3) : IntCfg("TypeLessonDone", 2);

                string objId = "A" + mid.ToString() + ":" + DateTime.Now.ToString("yyyyMMdd");
                if (p > 0 && accuracy >= 0.5 && !AlreadyAwarded(ssid, "typing", objId))
                {
                    Award(ssid, "typing", objId, p,
                        (excellent ? "打字活动优秀（" : "完成打字活动（") + speed.ToString() + " 字符/分）", "system");
                }

                OnTypingDaily(ssid);
                SettleTypingBoard(ssid);
            }
            catch { }
        }

        /// <summary>
        /// 文章打字（mytype / mychinese / myfinger 保存成绩）：
        /// Typer.Ttype 11/12 为中文、21/22 为英文，按题型套用 TypeWpmZh / TypeWpmEn 判定优秀。
        /// 同一篇文章同一天只入账一次。
        /// </summary>
        public static void OnTypeArticle(int ssid, int ptid, int speed)
        {
            try
            {
                if (ssid <= 0 || ptid <= 0 || speed <= 0) { return; }

                object t = LearnSite.DBUtility.DbHelperSQL.GetSingle(
                    "SELECT TOP 1 Ttype FROM Typer WHERE Tid=@tid",
                    new System.Data.SqlClient.SqlParameter("@tid", ptid));
                int ttype = (t == null || t == DBNull.Value) ? 11 : Convert.ToInt32(t);
                bool chinese = ttype / 10 != 2;   // 21/22 为英文练习/比赛
                int line = chinese ? IntCfg("TypeWpmZh", 15) : IntCfg("TypeWpmEn", 15);
                bool excellent = line > 0 && speed >= line;
                int p = excellent ? IntCfg("TypeExcellent", 3) : IntCfg("TypeLessonDone", 2);

                string objId = "P" + ptid.ToString() + ":" + DateTime.Now.ToString("yyyyMMdd");
                if (p > 0 && !AlreadyAwarded(ssid, "typing", objId))
                {
                    Award(ssid, "typing", objId, p,
                        (excellent ? "文章打字优秀（" : "完成文章打字（") + speed.ToString() + " 字/分）", "system");
                }

                OnTypingDaily(ssid);
                SettleTypingBoard(ssid);
            }
            catch { }
        }

        /// <summary>
        /// 周打字榜奖励（后台开关 BoardReward）：按上一自然周（周一至周日）打字类积分合计给全班排名，
        /// 第 1~10 名 5 分、11~20 名 3 分、其余打过字的 1 分；同一周同一班级只结算一次。
        /// </summary>
        private static void SettleTypingBoard(int ssid)
        {
            try
            {
                if (ssid <= 0 || !BoolCfg("BoardReward", false)) { return; }

                System.Data.DataSet ds = LearnSite.DBUtility.DbHelperSQL.Query(
                    "SELECT TOP 1 Sgrade,Sclass FROM Students WHERE Sid=@ssid",
                    new System.Data.SqlClient.SqlParameter("@ssid", ssid));
                if (ds == null || ds.Tables[0].Rows.Count == 0) { return; }
                int grade = Convert.ToInt32(ds.Tables[0].Rows[0]["Sgrade"]);
                int klass = Convert.ToInt32(ds.Tables[0].Rows[0]["Sclass"]);
                if (grade <= 0 || klass <= 0) { return; }

                DateTime today = DateTime.Today;
                DateTime monday = today.AddDays(-(((int)today.DayOfWeek + 6) % 7));
                DateTime lastMonday = monday.AddDays(-7);
                string objId = "B" + lastMonday.ToString("yyyyMMdd");

                object done = LearnSite.DBUtility.DbHelperSQL.GetSingle(
                    "SELECT TOP 1 Id FROM PointLedger WHERE Source='board' AND ObjId=@obj",
                    new System.Data.SqlClient.SqlParameter("@obj", objId));
                if (done != null && done != DBNull.Value) { return; }

                System.Data.DataSet top = LearnSite.DBUtility.DbHelperSQL.Query(
                    "SELECT l.Ssid, SUM(l.Delta) AS s FROM PointLedger l "
                    + "INNER JOIN Students st ON st.Sid=l.Ssid "
                    + "WHERE st.Sgrade=@g AND st.Sclass=@c AND l.Source='typing' AND l.Delta>0 "
                    + "AND l.Day>=@d1 AND l.Day<@d2 GROUP BY l.Ssid ORDER BY s DESC, l.Ssid ASC",
                    new System.Data.SqlClient.SqlParameter("@g", grade),
                    new System.Data.SqlClient.SqlParameter("@c", klass),
                    new System.Data.SqlClient.SqlParameter("@d1", lastMonday.ToString("yyyy-MM-dd")),
                    new System.Data.SqlClient.SqlParameter("@d2", monday.ToString("yyyy-MM-dd")));
                if (top == null || top.Tables[0].Rows.Count == 0) { return; }

                for (int i = 0; i < top.Tables[0].Rows.Count; i++)
                {
                    int rank = i + 1;
                    int bonus = rank <= 10 ? 5 : rank <= 20 ? 3 : 1;
                    int winner = Convert.ToInt32(top.Tables[0].Rows[i]["Ssid"]);
                    if (!AlreadyAwarded(winner, "board", objId))
                    {
                        Award(winner, "board", objId, bonus,
                            "周打字榜第 " + rank.ToString() + " 名（前10名5分/11~20名3分/其余1分）", "system");
                    }
                }
            }
            catch { }
        }

        /// <summary>
        /// 整课完成：该学案所有已显示环节都完成后，额外发一次学案分（LessonDone，按学案永久只发一次）。
        /// 判断口径与 teacher/learnrate.aspx 一致：普通环节看 MenuWorks，Ltype=40 看 QfData，Ltype=41 看 GaugeFeedback。
        /// </summary>
        public static void OnLessonCompleted(int ssid, int lid)
        {
            try
            {
                if (ssid <= 0 || lid <= 0) { return; }
                int p = IntCfg("LessonDone", 2);
                if (p <= 0) { return; }

                object cidObj = LearnSite.DBUtility.DbHelperSQL.GetSingle(
                    "SELECT TOP 1 Lcid FROM ListMenu WHERE Lid=@lid",
                    new System.Data.SqlClient.SqlParameter("@lid", lid));
                if (cidObj == null || cidObj == DBNull.Value) { return; }
                int cid = Convert.ToInt32(cidObj);
                if (cid <= 0) { return; }

                string objId = "L" + cid.ToString();
                if (AlreadyAwarded(ssid, "lesson", objId)) { return; }

                object total = LearnSite.DBUtility.DbHelperSQL.GetSingle(
                    "SELECT COUNT(*) FROM ListMenu m WHERE m.Lcid=@cid AND m.Lshow=1",
                    new System.Data.SqlClient.SqlParameter("@cid", cid));
                if (total == null || total == DBNull.Value || Convert.ToInt32(total) <= 0) { return; }

                object miss = LearnSite.DBUtility.DbHelperSQL.GetSingle(
                    "SELECT COUNT(*) FROM ListMenu m WHERE m.Lcid=@cid AND m.Lshow=1 AND NOT ("
                    + " (m.Ltype NOT IN (40,41) AND EXISTS(SELECT 1 FROM MenuWorks w WHERE w.Ksid=@ssid AND w.Klid=m.Lid))"
                    + " OR (m.Ltype=40 AND EXISTS(SELECT 1 FROM QfData d WHERE d.Dsid=@ssid AND d.Qid=m.Lxid))"
                    + " OR (m.Ltype=41 AND EXISTS(SELECT 1 FROM GaugeFeedback f WHERE f.Fsid=@ssid AND f.Flid=m.Lid)) )",
                    new System.Data.SqlClient.SqlParameter("@cid", cid),
                    new System.Data.SqlClient.SqlParameter("@ssid", ssid));
                if (miss == null || miss == DBNull.Value || Convert.ToInt32(miss) > 0) { return; }

                string ctitle = "";
                object t = LearnSite.DBUtility.DbHelperSQL.GetSingle(
                    "SELECT TOP 1 Ctitle FROM Courses WHERE Cid=@cid",
                    new System.Data.SqlClient.SqlParameter("@cid", cid));
                if (t != null && t != DBNull.Value) { ctitle = t.ToString(); }

                Award(ssid, "lesson", objId, p,
                    string.IsNullOrEmpty(ctitle) ? "整课完成" : "整课完成：" + ctitle, "system");
            }
            catch { }
        }

        #endregion
    }
}
