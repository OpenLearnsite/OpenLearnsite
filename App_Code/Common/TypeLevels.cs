using System;
using System.Data;

namespace LearnSite.Common
{
    /// <summary>
    /// 打字文章的「级别」口径统一收口。
    /// 级别约定：1~12 = 一年级上册 … 六年级下册（(年级-1)*2+1 = 上册，+2 = 下册），13 = 经典短文。
    /// 教师 + 年级配置存 TypeGradeLevel：无行 / 空值 走默认（本年级上册 + 下册 + 经典短文），"*" = 全部级别。
    /// </summary>
    public class TypeLevels
    {
        /// <summary>经典短文级别号，所有年级默认可练</summary>
        public const int EXTRA_LEVEL = 13;

        /// <summary>本年级上册级别号</summary>
        public static int FirstLevel(int grade)
        {
            return (grade - 1) * 2 + 1;
        }

        /// <summary>本年级下册级别号</summary>
        public static int SecondLevel(int grade)
        {
            return (grade - 1) * 2 + 2;
        }

        /// <summary>
        /// 默认级别串，形如 "5,6,13"。1~6 年级取本年级上下册 + 经典短文；
        /// 7~9 年级（初中）取六年级上下册 + 经典短文做复习与拓展；其余越界只给经典短文。
        /// </summary>
        public static string DefaultFor(int grade)
        {
            if (grade >= 7 && grade <= 9)
                return "11,12," + EXTRA_LEVEL;
            if (grade < 1 || grade > 6)
                return EXTRA_LEVEL.ToString();
            return FirstLevel(grade) + "," + SecondLevel(grade) + "," + EXTRA_LEVEL;
        }

        /// <summary>
        /// 取某教师某年级实际生效的级别串（已归一，不含首尾逗号）。
        /// 读库失败或未配置时退回该年级默认，绝不抛错影响页面。
        /// </summary>
        public static string ResolveFor(int hid, int grade)
        {
            string raw = "";
            if (hid > 0)
            {
                try
                {
                    LearnSite.BLL.TypeGradeLevel bl = new LearnSite.BLL.TypeGradeLevel();
                    raw = bl.Get(hid, grade);
                }
                catch
                {
                    raw = "";
                }
            }
            raw = (raw == null ? "" : raw.Trim());
            if (raw == "")
                return DefaultFor(grade);
            if (raw == "*")
                return "*";
            return Normalize(raw);
        }

        /// <summary>
        /// 兼容旧调用：没有教师上下文时只按年级默认级别返回。
        /// </summary>
        public static string ResolveFor(int grade)
        {
            return ResolveFor(0, grade);
        }

        /// <summary>
        /// 归一化级别串：只留数字，去重，逗号包裹成 ",5,6," 便于精确匹配
        /// </summary>
        public static string Pack(string csv)
        {
            string n = Normalize(csv);
            if (n == "") return "";
            return "," + n + ",";
        }

        /// <summary>
        /// 归一化成 "5,6,13" 形式（去空、去重、按升序）
        /// </summary>
        public static string Normalize(string csv)
        {
            if (csv == null) return "";
            csv = csv.Trim();
            if (csv == "") return "";
            string[] arr = csv.Split(new char[] { ',', '，', ' ', ';', '；' }, StringSplitOptions.RemoveEmptyEntries);
            bool[] hit = new bool[100];
            int i;
            for (i = 0; i < arr.Length; i++)
            {
                int v;
                if (!int.TryParse(arr[i].Trim(), out v)) continue;
                if (v > 0 && v < 100) hit[v] = true;
            }
            string r = "";
            for (i = 0; i < 100; i++)
            {
                if (!hit[i]) continue;
                if (r != "") r += ",";
                r += i.ToString();
            }
            return r;
        }

        /// <summary>
        /// 判断级别串里是否含某级别
        /// </summary>
        public static bool Has(string csv, int level)
        {
            return ("," + Normalize(csv) + ",").IndexOf("," + level + ",") >= 0;
        }

        /// <summary>
        /// 级别号 → 名称（一年级上册 / 经典短文），查不到时给「第X级」
        /// </summary>
        public static string Title(DataTable levels, int level)
        {
            if (levels != null)
            {
                for (int i = 0; i < levels.Rows.Count; i++)
                {
                    int lv;
                    if (int.TryParse(levels.Rows[i]["Tllevel"].ToString(), out lv) && lv == level)
                        return levels.Rows[i]["Tltitle"].ToString();
                }
            }
            return "第" + level + "级";
        }

        /// <summary>
        /// 年级 → 上册/下册 的简称「三上」「三下」，用于卡片小标题
        /// </summary>
        public static string ShortName(int level)
        {
            int[] head = new int[] { 0, 1, 1, 2, 2, 3, 3, 4, 4, 5, 5, 6, 6 };
            if (level >= 1 && level <= 12)
            {
                string[] cn = new string[] { "", "一", "二", "三", "四", "五", "六" };
                return cn[head[level]] + (level % 2 == 1 ? "上" : "下");
            }
            if (level == EXTRA_LEVEL) return "拓展";
            return "第" + level + "级";
        }
    }
}
