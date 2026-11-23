using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Web;
using LearnSite.DBUtility;

namespace LearnSite.Common
{
    /// <summary>
    /// 积分参数读取（PointConfig 表）+ 60 秒缓存。
    /// 后台保存后调用 <see cref="ClearCache"/> 让新值立即生效。
    /// </summary>
    public static class PointConfig
    {
        private const string CacheKey = "LearnSite_PointConfig_v1";

        public static Dictionary<string, string> All()
        {
            Dictionary<string, string> map = HttpRuntime.Cache[CacheKey] as Dictionary<string, string>;
            if (map != null) { return map; }

            map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                DataSet ds = DbHelperSQL.Query("SELECT CfgKey,CfgValue FROM PointConfig");
                if (ds != null && ds.Tables.Count > 0)
                {
                    foreach (DataRow r in ds.Tables[0].Rows)
                    {
                        string k = r["CfgKey"].ToString();
                        if (!map.ContainsKey(k))
                        {
                            map.Add(k, r["CfgValue"] == DBNull.Value ? "" : r["CfgValue"].ToString());
                        }
                    }
                }
            }
            catch { }

            HttpRuntime.Cache.Insert(CacheKey, map, null, DateTime.Now.AddSeconds(60), System.Web.Caching.Cache.NoSlidingExpiration);
            return map;
        }

        public static void ClearCache()
        {
            HttpRuntime.Cache.Remove(CacheKey);
        }

        public static int Int(string key, int def)
        {
            string v;
            if (All().TryGetValue(key, out v))
            {
                int n;
                if (int.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out n)) { return n; }
            }
            return def;
        }

        public static decimal Decimal(string key, decimal def)
        {
            string v;
            if (All().TryGetValue(key, out v))
            {
                decimal n;
                if (decimal.TryParse(v, NumberStyles.Number, CultureInfo.InvariantCulture, out n)) { return n; }
            }
            return def;
        }

        public static bool Bool(string key, bool def)
        {
            string v;
            if (All().TryGetValue(key, out v))
            {
                if (v == "1" || string.Equals(v, "true", StringComparison.OrdinalIgnoreCase)) { return true; }
                if (v == "0" || string.Equals(v, "false", StringComparison.OrdinalIgnoreCase)) { return false; }
            }
            return def;
        }

        public static string Str(string key, string def)
        {
            string v;
            if (All().TryGetValue(key, out v) && !string.IsNullOrEmpty(v)) { return v; }
            return def;
        }
    }
}
