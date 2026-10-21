using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using LearnSite.DBUtility;

namespace LearnSite.DAL
{
    /// <summary>
    /// 课堂评价 · 快捷评语表 GaugeScoreOption 的数据访问。
    /// 表由迁移 1.9.4.22 创建；表缺失时各方法返回空结果，调用方回落 website.xml。
    /// </summary>
    public class GaugeScoreOption
    {
        public static bool TableReady()
        {
            try
            {
                return DbHelperSQL.TabExists("GaugeScoreOption");
            }
            catch
            {
                return false;
            }
        }

        public static int Count()
        {
            if (!TableReady()) return 0;
            object o = DbHelperSQL.GetSingle("SELECT COUNT(1) FROM [dbo].[GaugeScoreOption]");
            return o == null ? 0 : Convert.ToInt32(o);
        }

        /// <summary>取全部启用条目，按类型、排序号、Id 升序。</summary>
        public static DataTable GetTable()
        {
            if (!TableReady()) return null;
            DataSet ds = DbHelperSQL.Query(
                "SELECT [Oid],[Okind],[Oname],[Oscore],[Oicon],[Osort],[Oenabled] " +
                "FROM [dbo].[GaugeScoreOption] WHERE [Oenabled]=1 " +
                "ORDER BY [Okind] ASC, [Osort] ASC, [Oid] ASC");
            return (ds != null && ds.Tables.Count > 0) ? ds.Tables[0] : null;
        }

        public static bool DeleteAll()
        {
            if (!TableReady()) return false;
            DbHelperSQL.ExecuteSql("DELETE FROM [dbo].[GaugeScoreOption]");
            return true;
        }

        public static int Insert(string kind, string name, int score, string icon, int sort)
        {
            if (!TableReady()) return 0;
            return DbHelperSQL.ExecuteSql(
                "INSERT INTO [dbo].[GaugeScoreOption] ([Okind],[Oname],[Oscore],[Oicon],[Osort],[Oenabled]) " +
                "VALUES (@k,@n,@s,@i,@o,1)",
                new SqlParameter("@k", kind ?? ""),
                new SqlParameter("@n", name ?? ""),
                new SqlParameter("@s", score),
                new SqlParameter("@i", icon ?? ""),
                new SqlParameter("@o", sort));
        }
    }
}
