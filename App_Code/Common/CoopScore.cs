using System;
using System.Data;
using System.Data.SqlClient;

namespace LearnSite.Common
{
    /// <summary>
    /// 协作文档评分同步：活动开启「协作文档」时，教师给组内任一成员打分，
    /// 同班同组全体成员该活动的作品同步为同一评分状态（学习汇总中全组同分）。
    /// 非协作活动直接返回，不影响原有评分行为。
    /// </summary>
    public static class CoopScore
    {
        /// <summary>按作品 Wid 评分，并同步全组</summary>
        public static void ScoreByWid(int wid, int score)
        {
            int mid;
            string snum;
            if (!ResolveWid(wid, out mid, out snum)) return;
            ScoreByWork(mid, snum, score);
        }

        /// <summary>按活动与学号评分，并同步全组</summary>
        public static void ScoreByWork(int mid, string snum, int score)
        {
            CoopTarget target;
            if (!TryGetTarget(mid, snum, out target)) return;
            try
            {
                LearnSite.DBUtility.DbHelperSQL.ExecuteSql(
                    "update Works set Wscore=@Wscore, Wcheck=1, Wgood=@Wgood, Wlemotion=0"
                    + " where Wmid=@Wmid and Wnum in (select Snum from Students where Sgrade=@Grade and Sclass=@Class and Sgroup=@Gid)",
                    new SqlParameter[]
                    {
                        new SqlParameter("@Wscore", score),
                        new SqlParameter("@Wgood", score == 12 ? 1 : 0),
                        new SqlParameter("@Wmid", target.Mid),
                        new SqlParameter("@Grade", target.Grade),
                        new SqlParameter("@Class", target.Sclass),
                        new SqlParameter("@Gid", target.Gid)
                    });
                CaptureScore(target);
            }
            catch
            {
            }
        }

        /// <summary>按作品 Wid 取消/恢复评价状态（分数清零），并同步全组</summary>
        public static void CancelByWid(int wid, bool check)
        {
            int mid;
            string snum;
            if (!ResolveWid(wid, out mid, out snum)) return;
            CoopTarget target;
            if (!TryGetTarget(mid, snum, out target)) return;
            ExecuteCancel(target, check);
        }

        /// <summary>仅把全组该活动标记为已评，不改分数</summary>
        public static void CheckByWork(int mid, string snum)
        {
            CoopTarget target;
            if (!TryGetTarget(mid, snum, out target)) return;
            try
            {
                LearnSite.DBUtility.DbHelperSQL.ExecuteSql(
                    "update Works set Wcheck=1"
                    + " where Wmid=@Wmid and Wnum in (select Snum from Students where Sgrade=@Grade and Sclass=@Class and Sgroup=@Gid)",
                    new SqlParameter[]
                    {
                        new SqlParameter("@Wmid", target.Mid),
                        new SqlParameter("@Grade", target.Grade),
                        new SqlParameter("@Class", target.Sclass),
                        new SqlParameter("@Gid", target.Gid)
                    });
                CaptureScore(target);
            }
            catch
            {
            }
        }

        private static void ExecuteCancel(CoopTarget target, bool check)
        {
            try
            {
                LearnSite.DBUtility.DbHelperSQL.ExecuteSql(
                    "update Works set Wscore=0, Wcheck=@Wcheck, Wgood=0, Wlemotion=0"
                    + " where Wmid=@Wmid and Wnum in (select Snum from Students where Sgrade=@Grade and Sclass=@Class and Sgroup=@Gid)",
                    new SqlParameter[]
                    {
                        new SqlParameter("@Wcheck", check),
                        new SqlParameter("@Wmid", target.Mid),
                        new SqlParameter("@Grade", target.Grade),
                        new SqlParameter("@Class", target.Sclass),
                        new SqlParameter("@Gid", target.Gid)
                    });
            }
            catch
            {
            }
        }

        /// <summary>由作品 Wid 取活动编号与学生学号</summary>
        private static bool ResolveWid(int wid, out int mid, out string snum)
        {
            mid = 0;
            snum = "";
            if (wid <= 0) return false;
            try
            {
                DataTable dt = LearnSite.DBUtility.DbHelperSQL.Query(
                    "select top 1 Wmid, Wnum from Works where Wid=@Wid",
                    new SqlParameter[] { new SqlParameter("@Wid", wid) }).Tables[0];
                if (dt == null || dt.Rows.Count == 0) return false;
                DataRow row = dt.Rows[0];
                mid = row["Wmid"] == DBNull.Value ? 0 : Convert.ToInt32(row["Wmid"]);
                snum = row["Wnum"] == DBNull.Value ? "" : row["Wnum"].ToString().Trim();
                return mid > 0 && snum.Length > 0;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>确认活动为协作文档，并取得该生所在年级、班级与组号</summary>
        private static bool TryGetTarget(int mid, string snum, out CoopTarget target)
        {
            target = new CoopTarget();
            if (mid <= 0 || string.IsNullOrEmpty(snum)) return false;
            snum = snum.Trim();
            try
            {
                if (!IsCoopMission(mid)) return false;

                DataTable dt = LearnSite.DBUtility.DbHelperSQL.Query(
                    "select top 1 Wgrade, Wclass from Works where Wmid=@Wmid and Wnum=@Wnum",
                    new SqlParameter[]
                    {
                        new SqlParameter("@Wmid", mid),
                        new SqlParameter("@Wnum", snum)
                    }).Tables[0];
                if (dt == null || dt.Rows.Count == 0) return false;
                int grade = dt.Rows[0]["Wgrade"] == DBNull.Value ? 0 : Convert.ToInt32(dt.Rows[0]["Wgrade"]);
                int sclass = dt.Rows[0]["Wclass"] == DBNull.Value ? 0 : Convert.ToInt32(dt.Rows[0]["Wclass"]);
                if (grade <= 0 || sclass <= 0) return false;

                object obj = LearnSite.DBUtility.DbHelperSQL.GetSingle(
                    "select top 1 Sgroup from Students where Sgrade=@Grade and Sclass=@Class and Snum=@Snum",
                    new SqlParameter[]
                    {
                        new SqlParameter("@Grade", grade),
                        new SqlParameter("@Class", sclass),
                        new SqlParameter("@Snum", snum)
                    });
                int gid = 0;
                if (obj != null && obj != DBNull.Value) int.TryParse(obj.ToString(), out gid);
                if (gid <= 0) return false;

                target.Mid = mid;
                target.Grade = grade;
                target.Sclass = sclass;
                target.Gid = gid;
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 协作文档判定：活动地址里带 coop=1 的在线 Office 协作，
        /// 或 Markdown 写作（Mcategory=33）开启「小组协作」（Mgroup=1）。
        /// </summary>
        private static bool IsCoopMission(int mid)
        {
            try
            {
                DataTable dt = LearnSite.DBUtility.DbHelperSQL.Query(
                    "select top 1 Mexample, Mcategory, Mgroup from Mission where Mid=@Mid",
                    new SqlParameter[] { new SqlParameter("@Mid", mid) }).Tables[0];
                if (dt == null || dt.Rows.Count == 0) return false;
                DataRow row = dt.Rows[0];
                string example = row["Mexample"] == DBNull.Value ? "" : row["Mexample"].ToString();
                if (!string.IsNullOrEmpty(example))
                {
                    int index = example.IndexOf('?');
                    if (index >= 0 && index < example.Length - 1)
                    {
                        System.Collections.Specialized.NameValueCollection nv = System.Web.HttpUtility.ParseQueryString(example.Substring(index));
                        string v = (nv["coop"] == null ? "" : nv["coop"]).Trim().ToLowerInvariant();
                        if (v == "1" || v == "true" || v == "yes") return true;
                    }
                }
                int category = row["Mcategory"] == DBNull.Value ? 0 : Convert.ToInt32(row["Mcategory"]);
                bool mgroup = false;
                if (row["Mgroup"] != DBNull.Value)
                {
                    string g = row["Mgroup"].ToString().Trim().ToLowerInvariant();
                    mgroup = g == "1" || g == "true";
                }
                return category == 33 && mgroup;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>评分时冻结当前组文件，作为评阅预览与追溯依据。</summary>
        private static void CaptureScore(CoopTarget target)
        {
            try
            {
                System.Web.HttpContext ctx = System.Web.HttpContext.Current;
                if (ctx == null) return;
                DataTable dt = LearnSite.DBUtility.DbHelperSQL.Query(
                    "select top 1 Mcid, Mfiletype, Mexample from Mission where Mid=@Mid",
                    new SqlParameter[] { new SqlParameter("@Mid", target.Mid) }).Tables[0];
                if (dt == null || dt.Rows.Count == 0) return;
                DataRow row = dt.Rows[0];
                int cid = row["Mcid"] == DBNull.Value ? 0 : Convert.ToInt32(row["Mcid"]);
                if (cid <= 0) return;

                string ext = LearnSite.Common.CoopHistory.ExtFor(
                    row["Mfiletype"] == DBNull.Value ? "" : row["Mfiletype"].ToString(),
                    row["Mexample"] == DBNull.Value ? "" : row["Mexample"].ToString());
                string root = ctx.Server.MapPath("~/vibeoffice/data");
                string dir = LearnSite.Common.CoopHistory.FindGroupDir(root, cid, target.Mid, target.Gid);
                if (!string.IsNullOrEmpty(dir))
                {
                    LearnSite.Common.CoopHistory.CaptureScoreSnapshot(dir, target.Gid, ext);
                }
            }
            catch
            {
            }
        }

        private struct CoopTarget
        {
            public int Mid;
            public int Grade;
            public int Sclass;
            public int Gid;
        }
    }
}
