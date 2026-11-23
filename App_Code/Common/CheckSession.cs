using System;
using System.Data;
using LearnSite.DBUtility;

namespace LearnSite.Common
{
    /// <summary>
    /// 检查记录的「自然日 + 节次」口径。
    /// 节次优先取 Skdj 当天该班最近一条 Ssession，取不到再按 45 分钟时间窗兜底。
    /// 统一归一成 P1 ~ P8，避免「第3节 / 3 / 第三节」三种写法各存一份。
    /// </summary>
    public static class CheckSession
    {
        public static string Today()
        {
            return DateTime.Now.ToString("yyyy-MM-dd");
        }

        /// <summary>按 45 分钟一节、08:00 起算的时间窗。</summary>
        public static string TimeSlot()
        {
            int minutes = DateTime.Now.Hour * 60 + DateTime.Now.Minute;
            int idx = (minutes - 480) / 45;
            if (idx < 0) { idx = 0; }
            if (idx > 7) { idx = 7; }
            return "P" + (idx + 1).ToString();
        }

        /// <summary>该班当天最近一节课的节次；没有记录则按时间窗。</summary>
        public static string ForClass(int grade, int klass)
        {
            string s = "";
            try
            {
                if (grade > 0 && klass > 0)
                {
                    string sql = "select top 1 Ssession from Skdj where SSgrade=" + grade.ToString()
                        + " and SSclass=" + klass.ToString()
                        + " and Ssdate>=convert(datetime,convert(varchar(10),getdate(),120))"
                        + " and Ssdate<dateadd(day,1,convert(datetime,convert(varchar(10),getdate(),120)))"
                        + " order by Ssid desc";
                    DataSet ds = DbHelperSQL.Query(sql);
                    if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                    {
                        s = ds.Tables[0].Rows[0][0].ToString();
                    }
                }
            }
            catch { }
            s = Normalize(s);
            if (s.Length == 0) { s = TimeSlot(); }
            return s;
        }

        /// <summary>把各种写法归一成 P3。</summary>
        public static string Normalize(string raw)
        {
            if (raw == null) { return ""; }
            string t = raw.Trim();
            if (t.Length == 0) { return ""; }
            if (t.Length <= 4 && (t[0] == 'P' || t[0] == 'p'))
            {
                return t.ToUpper();
            }

            string digits = "";
            for (int i = 0; i < t.Length; i++)
            {
                char c = t[i];
                if (c >= '0' && c <= '9') { digits += c; }
                else if (c >= '０' && c <= '９') { digits += (char)('0' + (c - '０')); }
            }
            if (digits.Length > 0) { return "P" + digits; }

            string cn = "一二三四五六七八九十";
            string body = t.Replace("第", "").Replace("节", "");
            int pos = cn.IndexOf(body);
            if (pos >= 0 && body.Length == 1) { return "P" + (pos + 1).ToString(); }
            return "";
        }

        /// <summary>P3 → 3，取不到返回 0。</summary>
        public static int Number(string session)
        {
            string s = Normalize(session);
            if (s.Length <= 1) { return 0; }
            int n;
            if (int.TryParse(s.Substring(1), out n)) { return n; }
            return 0;
        }
    }
}
