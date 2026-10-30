using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using LearnSite.DBUtility;

namespace LearnSite.Common
{
    /// <summary>
    /// 学案候选列表 · 全站统一口径。
    ///
    /// ── 唯一口径来源 ──────────────────────────────────────────
    /// 「学案候选」= teacher/course.aspx（我的学案）里呈现的那一份，
    /// 即 Bll.Courses.GetLimitHidList 的条件，一个字都不多：
    ///     Chid    = 当前教师
    ///     Cobj    = 年级
    ///     Cterm   = 学期
    ///     Cdelete = 0   未删除
    ///     Cold    = 0   未归档到「学案仓库」
    /// 排序也沿用它的 Cks DESC。
    ///
    /// ⚠️ 不要在这个类里自己发明过滤条件：
    ///   · 不要按 Cdate（创建日期）推学年 —— 教材没变时学案会**跨年复用**，
    ///     一个 2024 年建的学案今天还在用，按创建日期过滤会把它藏起来。
    ///   · 不要加 Cpublish=1 —— course.aspx 不加；加了会和「我的学案」对不上，
    ///     老师会以为学案丢了。
    /// 要看归档进「学案仓库」的旧学案，请去 course.aspx 的学案仓库，
    /// 不要在调用方开「含历年」之类的开关。
    ///
    /// ── 「已学 / 未学」怎么算 ────────────────────────────────
    /// Courses 表既没有学年字段也没有班级字段（Cclass 是"学案分类"而不是班级），
    /// 全库也不存在「班级↔学案」关联表。所以"这个班学过没有"只能由**行为数据**推断：
    ///   ① 做过题   Solves.Vcid      + Vsid 在本班
    ///   ② 交过作品 Works.Wcid       + Wsid 在本班
    ///   ③ 有过评价 GaugeFeedback.Flid → ListMenu.Lcid + Fnum 在本班
    /// 三者任一命中即算"已学"。注意这只是**推断**：老师建好但学生还没动手的学案
    /// 会被判成"未学"，这正是我们要的效果（避免统计页出现整列空白的学案）。
    /// </summary>
    public static class CoursePick
    {
        // ══════════════ 主查询 ══════════════

        /// <summary>
        /// 取某教师、某年级、某学期的学案候选（口径 = course.aspx「我的学案」）。
        /// </summary>
        /// <param name="hid">教师 Hid；&lt;= 0 表示不限教师</param>
        /// <param name="grade">年级 Cobj</param>
        /// <param name="term">学期 Cterm（1 / 2）</param>
        /// <param name="klass">班级；&gt; 0 时才算 Learned。传 0 则 Learned 恒 false</param>
        /// <returns>列：Cid, Ctitle, Cks, Cdate, Learned(bool)</returns>
        public static DataTable List(int hid, int grade, int term, int klass)
        {
            DataTable dt = NewTable();
            if (grade <= 0 || term <= 0)
            {
                return dt;
            }

            string sql = "select Cid, ISNULL(Ctitle,'') as Ctitle, ISNULL(Cks,0) as Cks, Cdate"
                + " from Courses"
                + " where ISNULL(Cobj,0)=@G and ISNULL(Cterm,0)=@T"
                + " and ISNULL(Cdelete,0)=0";

            // 老库可能还没建 Cold 列；缺列时不加这个条件，别让整页查询失败
            if (HasColumn("Courses", "Cold"))
            {
                sql += " and ISNULL(Cold,0)=0";
            }
            if (hid > 0)
            {
                sql += " and ISNULL(Chid,0)=@H";
            }
            sql += " order by ISNULL(Cks,0) desc, Cid desc";

            List<SqlParameter> ps = new List<SqlParameter>();
            ps.Add(new SqlParameter("@G", SqlDbType.Int) { Value = grade });
            ps.Add(new SqlParameter("@T", SqlDbType.Int) { Value = term });
            if (hid > 0)
            {
                ps.Add(new SqlParameter("@H", SqlDbType.Int) { Value = hid });
            }

            try
            {
                DataTable raw = DbHelperSQL.Query(sql, ps.ToArray()).Tables[0];
                foreach (DataRow r in raw.Rows)
                {
                    DataRow n = dt.NewRow();
                    n["Cid"] = ToInt(r["Cid"]);
                    n["Ctitle"] = r["Ctitle"] == DBNull.Value ? "" : r["Ctitle"].ToString().Trim();
                    n["Cks"] = ToInt(r["Cks"]);
                    n["Cdate"] = r["Cdate"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(r["Cdate"]);
                    n["Learned"] = false;
                    dt.Rows.Add(n);
                }
            }
            catch
            {
            }

            if (klass > 0 && dt.Rows.Count > 0)
            {
                MarkLearned(dt, grade, klass);
            }
            return dt;
        }

        private static DataTable NewTable()
        {
            DataTable dt = new DataTable("CoursePick");
            dt.Columns.Add("Cid", typeof(int));
            dt.Columns.Add("Ctitle", typeof(string));
            dt.Columns.Add("Cks", typeof(int));
            dt.Columns.Add("Cdate", typeof(DateTime));
            dt.Columns.Add("Learned", typeof(bool));
            return dt;
        }

        // ══════════════ 已学判定 ══════════════

        /// <summary>
        /// 给 dt 打上 Learned 标记（该班是否学过）。三张行为表并集，一次查询完成。
        /// </summary>
        public static void MarkLearned(DataTable dt, int grade, int klass)
        {
            if (dt == null || dt.Rows.Count == 0 || grade <= 0 || klass <= 0)
            {
                return;
            }

            List<int> cids = new List<int>();
            foreach (DataRow r in dt.Rows)
            {
                int c = ToInt(r["Cid"]);
                if (c > 0)
                {
                    cids.Add(c);
                }
            }
            if (cids.Count == 0)
            {
                return;
            }

            // cids 全是 int，拼进 SQL 无注入风险；班级/年级仍走参数
            string cidList = JoinInts(cids);

            string sql = "select distinct Vcid as Cid from Solves"
                + " where Vcid in (" + cidList + ") and Vsid in ("
                + "   select Sid from Students where ISNULL(Sgrade,0)=@G and ISNULL(Sclass,0)=@K)"
                + " union"
                + " select distinct Wcid as Cid from Works"
                + " where Wcid in (" + cidList + ") and Wsid in ("
                + "   select Sid from Students where ISNULL(Sgrade,0)=@G and ISNULL(Sclass,0)=@K)"
                + " union"
                + " select distinct m.Lcid as Cid from GaugeFeedback f"
                + " inner join ListMenu m on m.Lid = f.Flid"
                + " where m.Lcid in (" + cidList + ")"
                + " and f.Flid is not null and f.Flid > 0"
                + " and ISNULL(f.Fnum,'') <> ''"
                + " and f.Fnum in ("
                + "   select Snum from Students where ISNULL(Sgrade,0)=@G and ISNULL(Sclass,0)=@K"
                + "   and ISNULL(Snum,'') <> '')";

            SqlParameter[] ps = {
                new SqlParameter("@G", SqlDbType.Int){Value=grade},
                new SqlParameter("@K", SqlDbType.Int){Value=klass}
            };

            try
            {
                DataTable hit = DbHelperSQL.Query(sql, ps).Tables[0];
                foreach (DataRow r in hit.Rows)
                {
                    int cid = ToInt(r["Cid"]);
                    if (cid <= 0)
                    {
                        continue;
                    }
                    DataRow[] found = dt.Select("Cid=" + cid);
                    for (int i = 0; i < found.Length; i++)
                    {
                        found[i]["Learned"] = true;
                    }
                }
            }
            catch
            {
            }
        }

        /// <summary>单个学案：某班学过没有。给"选中未学学案时给提示"用。</summary>
        public static bool IsLearned(int cid, int grade, int klass)
        {
            if (cid <= 0 || grade <= 0 || klass <= 0)
            {
                return true;   // 信息不全时不拦，宁可放行
            }
            DataTable dt = NewTable();
            DataRow r = dt.NewRow();
            r["Cid"] = cid;
            r["Ctitle"] = "";
            r["Cks"] = 0;
            r["Cdate"] = DateTime.MinValue;
            r["Learned"] = false;
            dt.Rows.Add(r);
            MarkLearned(dt, grade, klass);
            return ToBool(dt.Rows[0]["Learned"]);
        }

        // ══════════════ 页面用的小工具 ══════════════

        /// <summary>该表里有几个已学 / 未学。</summary>
        public static void SplitCount(DataTable dt, out int learned, out int unlearned)
        {
            learned = 0;
            unlearned = 0;
            if (dt == null)
            {
                return;
            }
            foreach (DataRow r in dt.Rows)
            {
                if (ToBool(r["Learned"]))
                {
                    learned++;
                }
                else
                {
                    unlearned++;
                }
            }
        }

        /// <summary>下拉里分组标题的文案，如 "已学 · 3 个"。</summary>
        public static string GroupTitle(string head, int n)
        {
            return "── " + head + " · " + n + " 个 ──";
        }

        /// <summary>下拉项显示文案：序号 + 标题（序号取 Cks，没有就不加）。</summary>
        public static string ItemText(DataRow row)
        {
            string title = row["Ctitle"] == DBNull.Value ? "" : row["Ctitle"].ToString();
            int ks = ToInt(row["Cks"]);
            if (ks > 0)
            {
                return ks.ToString().PadLeft(2, '0') + "  " + title;
            }
            return title;
        }

        public static bool ToBool(object v)
        {
            if (v == null || v == DBNull.Value)
            {
                return false;
            }
            try
            {
                return Convert.ToBoolean(v);
            }
            catch
            {
                return false;
            }
        }

        public static int ToInt(object v)
        {
            if (v == null || v == DBNull.Value)
            {
                return 0;
            }
            int r;
            return int.TryParse(v.ToString(), out r) ? r : 0;
        }

        // ══════════════ 内部 ══════════════

        private static string JoinInts(List<int> vals)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < vals.Count; i++)
            {
                if (i > 0)
                {
                    sb.Append(",");
                }
                sb.Append(vals[i].ToString());
            }
            return sb.ToString();
        }

        private static bool HasColumn(string table, string column)
        {
            try
            {
                return DbHelperSQL.ColumnExists(table, column);
            }
            catch
            {
                return false;
            }
        }
    }
}
