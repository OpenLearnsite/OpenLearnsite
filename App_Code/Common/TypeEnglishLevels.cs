using System;
using System.Collections.Generic;
using System.Data;

namespace LearnSite.Common
{
    /// <summary>
    /// 英文词库「级别」口径：TypeEnglishGradeLevel 按教师个人 + 年级保存开放级别；
    /// 无配置 / 空值默认开放全部内置级别（Elcustom=0），"*" 表示全部级别（含自定义级别）。
    /// </summary>
    public static class TypeEnglishLevels
    {
        public const int MAX_LEVEL = 50;

        /// <summary>默认级别串：全部内置级别，按升序；若没有任何内置级别则回退 "*"</summary>
        public static string DefaultFor()
        {
            try
            {
                DataSet ds = LearnSite.DBUtility.DbHelperSQL.Query(
                    "select Ellevel from TypeEnglishLevel where Elcustom=0 order by Ellevel");
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    List<string> ids = new List<string>();
                    foreach (DataRow row in ds.Tables[0].Rows)
                    {
                        int lv;
                        if (int.TryParse(row["Ellevel"].ToString(), out lv) && lv > 0 && lv <= MAX_LEVEL)
                            ids.Add(lv.ToString());
                    }
                    if (ids.Count > 0) return string.Join(",", ids.ToArray());
                }
            }
            catch
            {
                // 读取失败时退回全部级别
            }
            return "*";
        }

        /// <summary>取某教师某年级实际生效的英文词库级别串</summary>
        public static string ResolveFor(int hid, int grade)
        {
            string raw = "";
            if (hid > 0)
            {
                try
                {
                    DataSet ds = LearnSite.DBUtility.DbHelperSQL.Query(
                        "select top 1 TeleLevels from TypeEnglishGradeLevel where TeleHid=" + hid + " and TeleGrade=" + grade);
                    if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                        raw = ds.Tables[0].Rows[0]["TeleLevels"].ToString();
                }
                catch
                {
                    raw = "";
                }
            }
            raw = (raw == null ? "" : raw.Trim());
            if (raw == "") return DefaultFor();
            if (raw == "*") return "*";
            return Normalize(raw);
        }

        public static string Normalize(string csv)
        {
            if (csv == null) return "";
            csv = csv.Trim();
            if (csv == "") return "";
            string[] arr = csv.Split(new char[] { ',', '，', ' ', ';', '；' }, StringSplitOptions.RemoveEmptyEntries);
            bool[] hit = new bool[MAX_LEVEL + 1];
            for (int i = 0; i < arr.Length; i++)
            {
                int v;
                if (!int.TryParse(arr[i].Trim(), out v)) continue;
                if (v > 0 && v <= MAX_LEVEL) hit[v] = true;
            }
            List<string> list = new List<string>();
            for (int i = 1; i <= MAX_LEVEL; i++)
            {
                if (hit[i]) list.Add(i.ToString());
            }
            return string.Join(",", list.ToArray());
        }

        public static bool Has(string csv, int level)
        {
            return ("," + Normalize(csv) + ",").IndexOf("," + level + ",", StringComparison.Ordinal) >= 0;
        }
    }
}
