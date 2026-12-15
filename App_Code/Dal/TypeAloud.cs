using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using LearnSite.DBUtility;

namespace LearnSite.DAL
{
    /// <summary>
    /// 打字宝典「入门」模块（TypeAloud）数据访问。
    /// 只读写 TypeAloudProgress / TypeAloudSession 两张新表，不碰任何既有表结构。
    /// </summary>
    public class TypeAloud
    {
        public TypeAloud()
        { }

        /// <summary>取某个学生的全部课程进度（断点续学用）</summary>
        public DataTable GetProgress(int psid)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("select Plevel,Plesson,Pwords,Pmastered,Ptotal,Prows,PbestWpm,PbestAcc,Pupdated");
            sql.Append(" from TypeAloudProgress where Psid=@Psid order by Plevel,Plesson");
            SqlParameter[] p = {
                new SqlParameter("@Psid", SqlDbType.Int, 4)
            };
            p[0].Value = psid;
            return DbHelperSQL.Query(sql.ToString(), p).Tables[0];
        }

        /// <summary>
        /// 保存一课进度：存在则更新，不存在则插入。
        /// 唯一键 (Psid,Plevel,Plesson) 由数据库约束兜底，重复提交不会产生多行。
        /// </summary>
        public int UpsertProgress(LearnSite.Model.TypeAloudProgress model)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("update TypeAloudProgress set Psnum=@Psnum,Pwords=@Pwords,Pmastered=@Pmastered,");
            sql.Append("Ptotal=@Ptotal,Prows=@Prows,PbestWpm=@PbestWpm,PbestAcc=@PbestAcc,Pupdated=@Pupdated");
            sql.Append(" where Psid=@Psid and Plevel=@Plevel and Plesson=@Plesson;");
            sql.Append(" if @@rowcount=0 ");
            sql.Append("insert into TypeAloudProgress(Psid,Psnum,Plevel,Plesson,Pwords,Pmastered,Ptotal,Prows,PbestWpm,PbestAcc,Pupdated)");
            sql.Append(" values(@Psid,@Psnum,@Plevel,@Plesson,@Pwords,@Pmastered,@Ptotal,@Prows,@PbestWpm,@PbestAcc,@Pupdated);");

            SqlParameter[] p = {
                new SqlParameter("@Psid", SqlDbType.Int, 4),
                new SqlParameter("@Psnum", SqlDbType.NVarChar, 50),
                new SqlParameter("@Plevel", SqlDbType.Int, 4),
                new SqlParameter("@Plesson", SqlDbType.Int, 4),
                new SqlParameter("@Pwords", SqlDbType.NText),
                new SqlParameter("@Pmastered", SqlDbType.Int, 4),
                new SqlParameter("@Ptotal", SqlDbType.Int, 4),
                new SqlParameter("@Prows", SqlDbType.Int, 4),
                new SqlParameter("@PbestWpm", SqlDbType.Int, 4),
                new SqlParameter("@PbestAcc", SqlDbType.Int, 4),
                new SqlParameter("@Pupdated", SqlDbType.DateTime)
            };
            p[0].Value = model.Psid;
            p[1].Value = model.Psnum == null ? "" : model.Psnum;
            p[2].Value = model.Plevel;
            p[3].Value = model.Plesson;
            p[4].Value = model.Pwords == null ? "" : model.Pwords;
            p[5].Value = model.Pmastered;
            p[6].Value = model.Ptotal;
            p[7].Value = model.Prows;
            p[8].Value = model.PbestWpm;
            p[9].Value = model.PbestAcc;
            p[10].Value = model.Pupdated;
            return DbHelperSQL.ExecuteSql(sql.ToString(), p);
        }

        /// <summary>记一条练习流水（完成一课记一条）</summary>
        public int AddSession(LearnSite.Model.TypeAloudSession model)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("insert into TypeAloudSession(Ssid,Snum,Slevel,Slesson,Swpm,Sacc,Sperfect,Srows,Sseconds,Sdate,Smeta)");
            sql.Append(" values(@Ssid,@Snum,@Slevel,@Slesson,@Swpm,@Sacc,@Sperfect,@Srows,@Sseconds,@Sdate,@Smeta)");
            SqlParameter[] p = {
                new SqlParameter("@Ssid", SqlDbType.Int, 4),
                new SqlParameter("@Snum", SqlDbType.NVarChar, 50),
                new SqlParameter("@Slevel", SqlDbType.Int, 4),
                new SqlParameter("@Slesson", SqlDbType.Int, 4),
                new SqlParameter("@Swpm", SqlDbType.Int, 4),
                new SqlParameter("@Sacc", SqlDbType.Int, 4),
                new SqlParameter("@Sperfect", SqlDbType.Int, 4),
                new SqlParameter("@Srows", SqlDbType.Int, 4),
                new SqlParameter("@Sseconds", SqlDbType.Int, 4),
                new SqlParameter("@Sdate", SqlDbType.DateTime),
                new SqlParameter("@Smeta", SqlDbType.NText)
            };
            p[0].Value = model.Ssid;
            p[1].Value = model.Snum == null ? "" : model.Snum;
            p[2].Value = model.Slevel;
            p[3].Value = model.Slesson;
            p[4].Value = model.Swpm;
            p[5].Value = model.Sacc;
            p[6].Value = model.Sperfect;
            p[7].Value = model.Srows;
            p[8].Value = model.Sseconds;
            p[9].Value = model.Sdate;
            p[10].Value = model.Smeta == null ? (object)DBNull.Value : model.Smeta;
            return DbHelperSQL.ExecuteSql(sql.ToString(), p);
        }

        /// <summary>清空某个学生的进度、流水与今日统计</summary>
        public int Reset(int psid)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("delete from TypeAloudSession where Ssid=@Psid;");
            sql.Append("delete from TypeAloudDayStat where Ksid=@Psid;");
            sql.Append("delete from TypeAloudProgress where Psid=@Psid;");
            SqlParameter[] p = {
                new SqlParameter("@Psid", SqlDbType.Int, 4)
            };
            p[0].Value = psid;
            return DbHelperSQL.ExecuteSql(sql.ToString(), p);
        }

        /// <summary>
        /// 排行榜。
        /// scope: class / grade / school
        /// metric: progress / speed / acc（acc 要求累计完成 ≥3 行才进榜）
        /// </summary>
        public DataTable GetBoard(string scope, int grade, int klass, string metric, int topN)
        {
            if (topN <= 0) topN = 20;
            if (metric != "speed" && metric != "acc") metric = "progress";

            StringBuilder sql = new StringBuilder();
            sql.Append("select top (@TopN) p.Psid, s.Snum, s.Sname, s.Sgrade, s.Sclass,");
            sql.Append(" sum(case when p.Ptotal>0 and p.Pmastered>=p.Ptotal then 1 else 0 end) as LessonsDone,");
            sql.Append(" isnull(sum(p.Pmastered),0) as WordsMastered,");
            sql.Append(" isnull(max(p.PbestWpm),0) as BestWpm,");
            sql.Append(" isnull(avg(case when p.PbestAcc>0 then p.PbestAcc end),0) as AvgAcc,");
            sql.Append(" isnull(sum(p.Prows),0) as RowsDone,");
            sql.Append(" max(p.Pupdated) as LastTime");
            sql.Append(" from TypeAloudProgress p inner join Students s on s.Sid=p.Psid");
            sql.Append(" where isnull(s.Snum,'')<>''");

            List<SqlParameter> ps = new List<SqlParameter>();
            if (scope == "class")
            {
                sql.Append(" and s.Sgrade=@G and s.Sclass=@C");
                ps.Add(new SqlParameter("@G", SqlDbType.Int, 4));
                ps.Add(new SqlParameter("@C", SqlDbType.Int, 4));
                ps[ps.Count - 2].Value = grade;
                ps[ps.Count - 1].Value = klass;
            }
            else if (scope == "grade")
            {
                sql.Append(" and s.Sgrade=@G");
                ps.Add(new SqlParameter("@G", SqlDbType.Int, 4));
                ps[ps.Count - 1].Value = grade;
            }

            sql.Append(" group by p.Psid,s.Snum,s.Sname,s.Sgrade,s.Sclass");
            if (metric == "acc")
            {
                sql.Append(" having isnull(sum(p.Prows),0)>=3");
            }
            if (metric == "speed")
            {
                sql.Append(" order by BestWpm desc, LessonsDone desc");
            }
            else if (metric == "acc")
            {
                sql.Append(" order by AvgAcc desc, LessonsDone desc");
            }
            else
            {
                sql.Append(" order by LessonsDone desc, BestWpm desc");
            }

            SqlParameter top = new SqlParameter("@TopN", SqlDbType.Int, 4);
            top.Value = topN;
            ps.Add(top);
            return DbHelperSQL.Query(sql.ToString(), ps.ToArray()).Tables[0];
        }

        /// <summary>
        /// 教师端班级总览：以 Students 为左表，保证未开始的学生也出现。
        /// 名单按当前 Sgrade/Sclass，不使用任何冗余年级班级字段。
        /// </summary>
        public DataTable GetOverview(int grade, int klass)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("select s.Sid, s.Snum, s.Sname,");
            sql.Append(" isnull(sum(case when p.Ptotal>0 and p.Pmastered>=p.Ptotal then 1 else 0 end),0) as LessonsDone,");
            sql.Append(" isnull(sum(p.Pmastered),0) as WordsMastered,");
            sql.Append(" isnull(max(p.PbestWpm),0) as BestWpm,");
            sql.Append(" isnull(avg(case when p.PbestAcc>0 then p.PbestAcc end),0) as AvgAcc,");
            sql.Append(" isnull(sum(p.Prows),0) as RowsDone,");
            sql.Append(" max(p.Pupdated) as LastTime");
            sql.Append(" from Students s left join TypeAloudProgress p on p.Psid=s.Sid");
            sql.Append(" where s.Sgrade=@G and s.Sclass=@C and isnull(s.Snum,'')<>''");
            sql.Append(" group by s.Sid,s.Snum,s.Sname");
            sql.Append(" order by LessonsDone desc, BestWpm desc");
            SqlParameter[] p = {
                new SqlParameter("@G", SqlDbType.Int, 4),
                new SqlParameter("@C", SqlDbType.Int, 4)
            };
            p[0].Value = grade;
            p[1].Value = klass;
            return DbHelperSQL.Query(sql.ToString(), p).Tables[0];
        }

        // ==================== 课程覆盖配置（TypeAloudLesson） ====================
        // 内置 240 课不动，这里只存「与内置不同」的部分：
        //   Lstatus=0 停用；Lcustom=1 后台新增；Ltitle/Lwords 非空则覆盖内置值。

        /// <summary>全部课程配置</summary>
        public DataTable GetLessonConfigs()
        {
            StringBuilder sql = new StringBuilder();
            // Lcustom 是 BIT：ToInt("True") 会得 0（本项目铁律），SQL 层 CAST 成 INT
            sql.Append("select Llevel,Llesson,Ltitle,Lwords,Lstatus,CAST(Lcustom AS INT) AS Lcustom");
            sql.Append(" from TypeAloudLesson order by Llevel,Llesson");
            return DbHelperSQL.Query(sql.ToString()).Tables[0];
        }

        /// <summary>启用课程总数（内置 240 - 停用数 + 自定义新增数），供进度分母用</summary>
        public int GetActiveLessonCount(int builtinTotal)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("select");
            sql.Append(" (select count(1) from TypeAloudLesson where Lcustom=1 and Lstatus=1) as CustomOn,");
            sql.Append(" (select count(1) from TypeAloudLesson where Lcustom=0 and Lstatus=0) as BuiltinOff");
            DataTable dt = DbHelperSQL.Query(sql.ToString()).Tables[0];
            int customOn = 0, builtinOff = 0;
            if (dt.Rows.Count > 0)
            {
                int.TryParse(dt.Rows[0]["CustomOn"].ToString(), out customOn);
                int.TryParse(dt.Rows[0]["BuiltinOff"].ToString(), out builtinOff);
            }
            int active = builtinTotal - builtinOff + customOn;
            return active < 0 ? 0 : active;
        }

        /// <summary>保存一条课程配置（Llevel+Llesson 唯一，存在则更新）</summary>
        public int UpsertLessonConfig(int level, int lesson, string title, string words, int status, bool custom)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("update TypeAloudLesson set Ltitle=@Ltitle,Lwords=@Lwords,Lstatus=@Lstatus,Lcustom=@Lcustom,Lupdated=getdate()");
            sql.Append(" where Llevel=@Llevel and Llesson=@Llesson;");
            sql.Append(" if @@rowcount=0 ");
            sql.Append("insert into TypeAloudLesson(Llevel,Llesson,Ltitle,Lwords,Lstatus,Lcustom,Lupdated)");
            sql.Append(" values(@Llevel,@Llesson,@Ltitle,@Lwords,@Lstatus,@Lcustom,getdate());");

            SqlParameter[] ps = new SqlParameter[6];
            ps[0] = new SqlParameter("@Llevel", SqlDbType.Int, 4); ps[0].Value = level;
            ps[1] = new SqlParameter("@Llesson", SqlDbType.Int, 4); ps[1].Value = lesson;
            ps[2] = new SqlParameter("@Ltitle", SqlDbType.NVarChar, 50); ps[2].Value = (title == null) ? (object)DBNull.Value : title;
            ps[3] = new SqlParameter("@Lwords", SqlDbType.NVarChar, 2000); ps[3].Value = (words == null) ? (object)DBNull.Value : words;
            ps[4] = new SqlParameter("@Lstatus", SqlDbType.Int, 4); ps[4].Value = status;
            ps[5] = new SqlParameter("@Lcustom", SqlDbType.Bit); ps[5].Value = custom;
            return DbHelperSQL.ExecuteSql(sql.ToString(), ps);
        }

        /// <summary>删除一条配置（只允许删后台新增的课，内置课只能停用）</summary>
        public int DeleteLessonConfig(int level, int lesson)
        {
            SqlParameter[] ps = new SqlParameter[2];
            ps[0] = new SqlParameter("@Llevel", SqlDbType.Int, 4); ps[0].Value = level;
            ps[1] = new SqlParameter("@Llesson", SqlDbType.Int, 4); ps[1].Value = lesson;
            return DbHelperSQL.ExecuteSql("delete from TypeAloudLesson where Llevel=@Llevel and Llesson=@Llesson and Lcustom=1", ps);
        }

        // ==================== 学生键位统计（TypeAloudKeyStat） ====================

        /// <summary>某个学生的键位统计原始 JSON</summary>
        public DataTable GetKeyStat(int sid)
        {
            SqlParameter[] ps = new SqlParameter[1];
            ps[0] = new SqlParameter("@Ksid", SqlDbType.Int, 4); ps[0].Value = sid;
            return DbHelperSQL.Query("select Ksid,Kjson,Ktotal,Kupdated from TypeAloudKeyStat where Ksid=@Ksid", ps).Tables[0];
        }

        /// <summary>保存某个学生的键位统计（一人一行）</summary>
        public int SaveKeyStat(int sid, string json, int total)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("update TypeAloudKeyStat set Kjson=@Kjson,Ktotal=@Ktotal,Kupdated=getdate() where Ksid=@Ksid;");
            sql.Append(" if @@rowcount=0 ");
            sql.Append("insert into TypeAloudKeyStat(Ksid,Kjson,Ktotal,Kupdated) values(@Ksid,@Kjson,@Ktotal,getdate());");

            SqlParameter[] ps = new SqlParameter[3];
            ps[0] = new SqlParameter("@Ksid", SqlDbType.Int, 4); ps[0].Value = sid;
            ps[1] = new SqlParameter("@Kjson", SqlDbType.NText); ps[1].Value = (json == null) ? (object)DBNull.Value : json;
            ps[2] = new SqlParameter("@Ktotal", SqlDbType.Int, 4); ps[2].Value = total;
            return DbHelperSQL.ExecuteSql(sql.ToString(), ps);
        }

        /// <summary>整班键位统计（「展开全部」一次取完，避免逐个请求）</summary>
        public DataTable GetKeyStatsByClass(int grade, int klass)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("select s.Sid,s.Snum,s.Sname,k.Kjson,k.Ktotal,k.Kupdated");
            sql.Append(" from Students s left join TypeAloudKeyStat k on k.Ksid=s.Sid");
            sql.Append(" where s.Sgrade=@G and s.Sclass=@C and isnull(s.Snum,'')<>''");
            SqlParameter[] ps = new SqlParameter[2];
            ps[0] = new SqlParameter("@G", SqlDbType.Int, 4); ps[0].Value = grade;
            ps[1] = new SqlParameter("@C", SqlDbType.Int, 4); ps[1].Value = klass;
            return DbHelperSQL.Query(sql.ToString(), ps).Tables[0];
        }

        // ==================== 今日统计（TypeAloudDayStat，一人一天一行） ====================

        /// <summary>某个学生某天的今日统计（date 形如 2026-11-17）</summary>
        public DataTable GetDayStat(int sid, string date)
        {
            SqlParameter[] ps = new SqlParameter[2];
            ps[0] = new SqlParameter("@Ksid", SqlDbType.Int, 4); ps[0].Value = sid;
            ps[1] = new SqlParameter("@Kdate", SqlDbType.Char, 10); ps[1].Value = date == null ? "" : date;
            return DbHelperSQL.Query("select Ksid,Kdate,Kjson,Ktotal,Kupdated from TypeAloudDayStat where Ksid=@Ksid and Kdate=@Kdate", ps).Tables[0];
        }

        /// <summary>保存某个学生某天的今日统计（存在则更新）</summary>
        public int SaveDayStat(int sid, string date, string json, int total)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("update TypeAloudDayStat set Kjson=@Kjson,Ktotal=@Ktotal,Kupdated=getdate() where Ksid=@Ksid and Kdate=@Kdate;");
            sql.Append(" if @@rowcount=0 ");
            sql.Append("insert into TypeAloudDayStat(Ksid,Kdate,Kjson,Ktotal,Kupdated) values(@Ksid,@Kdate,@Kjson,@Ktotal,getdate());");

            SqlParameter[] ps = new SqlParameter[4];
            ps[0] = new SqlParameter("@Ksid", SqlDbType.Int, 4); ps[0].Value = sid;
            ps[1] = new SqlParameter("@Kdate", SqlDbType.Char, 10); ps[1].Value = date == null ? "" : date;
            ps[2] = new SqlParameter("@Kjson", SqlDbType.NText); ps[2].Value = (json == null) ? (object)DBNull.Value : json;
            ps[3] = new SqlParameter("@Ktotal", SqlDbType.Int, 4); ps[3].Value = total;
            return DbHelperSQL.ExecuteSql(sql.ToString(), ps);
        }

        /// <summary>最近 N 条练习流水（进步分析 / 教师端趋势）</summary>
        public DataTable GetRecentSessions(int sid, int limit)
        {
            if (limit <= 0) limit = 30;
            if (limit > 200) limit = 200;
            StringBuilder sql = new StringBuilder();
            sql.Append("select top (@TopN) Sdate,Slevel,Slesson,Swpm,Sacc,Sperfect,Srows,Sseconds,Smeta");
            sql.Append(" from TypeAloudSession where Ssid=@Ssid order by Sdate desc,Sid desc");
            SqlParameter[] ps = new SqlParameter[2];
            ps[0] = new SqlParameter("@TopN", SqlDbType.Int, 4); ps[0].Value = limit;
            ps[1] = new SqlParameter("@Ssid", SqlDbType.Int, 4); ps[1].Value = sid;
            return DbHelperSQL.Query(sql.ToString(), ps).Tables[0];
        }

        // ==================== 自定义级别定义（TypeAloudLevel） ====================
        // 内置 1~10 级不写这里；教师新增的级别（第 11 级起）存这里。

        /// <summary>全部自定义级别定义</summary>
        public DataTable GetLevelConfigs()
        {
            // BIT → CAST INT（同上铁律）
            return DbHelperSQL.Query("select Llevel,Ltitle,CAST(Lcustom AS INT) AS Lcustom from TypeAloudLevel order by Llevel").Tables[0];
        }

        /// <summary>保存一个级别定义（Llevel 唯一，存在则更新标题）</summary>
        public int UpsertLevelConfig(int level, string title, bool custom)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("update TypeAloudLevel set Ltitle=@Ltitle,Lcustom=@Lcustom,Lupdated=getdate()");
            sql.Append(" where Llevel=@Llevel;");
            sql.Append(" if @@rowcount=0 ");
            sql.Append("insert into TypeAloudLevel(Llevel,Ltitle,Lcustom,Lupdated)");
            sql.Append(" values(@Llevel,@Ltitle,@Lcustom,getdate());");

            SqlParameter[] ps = new SqlParameter[3];
            ps[0] = new SqlParameter("@Llevel", SqlDbType.Int, 4); ps[0].Value = level;
            ps[1] = new SqlParameter("@Ltitle", SqlDbType.NVarChar, 50); ps[1].Value = title;
            ps[2] = new SqlParameter("@Lcustom", SqlDbType.Bit); ps[2].Value = custom;
            return DbHelperSQL.ExecuteSql(sql.ToString(), ps);
        }

        /// <summary>
        /// 删除一个自定义级别：连同该级全部课程配置一起删。
        /// 内置级（Lcustom=0 不可能出现在本表，但防御一下）不删。
        /// </summary>
        public int DeleteLevelConfig(int level)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("delete from TypeAloudLesson where Llevel=@Llevel;");
            sql.Append("delete from TypeAloudLevel where Llevel=@Llevel and Lcustom=1;");
            SqlParameter[] ps = new SqlParameter[1];
            ps[0] = new SqlParameter("@Llevel", SqlDbType.Int, 4); ps[0].Value = level;
            return DbHelperSQL.ExecuteSql(sql.ToString(), ps);
        }

        /// <summary>当前最大级别号（内置 10 与自定义级别取大者），新增级别自动编号用</summary>
        public int GetMaxLevel(int builtinMax)
        {
            DataTable dt = DbHelperSQL.Query("select isnull(max(Llevel),0) as MaxLevel from TypeAloudLevel").Tables[0];
            int max = builtinMax;
            if (dt.Rows.Count > 0)
            {
                int v;
                if (int.TryParse(dt.Rows[0]["MaxLevel"].ToString(), out v) && v > max) max = v;
            }
            return max;
        }

        // ==================== 全局词库字典（TypeAloudWord） ====================

        /// <summary>按词条键批量取（IN 参数化，键数由 Bll 收口 ≤100）</summary>
        public DataTable GetWordsByKeys(System.Collections.Generic.List<string> keys)
        {
            StringBuilder inList = new StringBuilder();
            SqlParameter[] ps = new SqlParameter[keys.Count];
            for (int i = 0; i < keys.Count; i++)
            {
                if (i > 0) inList.Append(",");
                inList.Append("@K").Append(i);
                ps[i] = new SqlParameter("@K" + i, SqlDbType.NVarChar, 200);
                ps[i].Value = keys[i];
            }
            StringBuilder sql = new StringBuilder();
            sql.Append("select Wword,Wphonetic,Wtrans from TypeAloudWord");
            sql.Append(" where Wword in (").Append(inList).Append(")");
            return DbHelperSQL.Query(sql.ToString(), ps).Tables[0];
        }

        /// <summary>词库分页浏览/搜索（无搜索词时不传参数，避免空 SqlParameter 报错）</summary>
        public DataTable SearchWords(string like, int pageIndex, int pageSize)
        {
            StringBuilder where = new StringBuilder();
            where.Append(" where 1=1");
            SqlParameter[] ps = new SqlParameter[0];
            if (!string.IsNullOrEmpty(like))
            {
                where.Append(" and (Wword like @Q or Wtrans like @Q)");
                ps = new SqlParameter[1];
                ps[0] = new SqlParameter("@Q", SqlDbType.NVarChar, 200);
                ps[0].Value = "%" + like + "%";
            }
            StringBuilder sql = new StringBuilder();
            sql.Append("select count(1) from TypeAloudWord").Append(where).Append(";");
            sql.Append("select Wwid=null,Wid,Wword,Wphonetic,Wtrans,Wupdated from (");
            sql.Append(" select top 200 row_number() over(order by Wupdated desc) as rn,");
            sql.Append(" Wid,Wword,Wphonetic,Wtrans,Wupdated from TypeAloudWord").Append(where);
            sql.Append(" ) t where rn between ").Append((pageIndex - 1) * pageSize + 1);
            sql.Append(" and ").Append(pageIndex * pageSize);
            return DbHelperSQL.Query(sql.ToString(), ps).Tables[1];
        }

        public int CountWords(string like)
        {
            StringBuilder where = new StringBuilder();
            where.Append(" where 1=1");
            SqlParameter[] ps = new SqlParameter[0];
            if (!string.IsNullOrEmpty(like))
            {
                where.Append(" and (Wword like @Q or Wtrans like @Q)");
                ps = new SqlParameter[1];
                ps[0] = new SqlParameter("@Q", SqlDbType.NVarChar, 200);
                ps[0].Value = "%" + like + "%";
            }
            object o = DbHelperSQL.GetSingle("select count(1) from TypeAloudWord" + where.ToString(), ps);
            int n;
            return (o == null || !int.TryParse(o.ToString(), out n)) ? 0 : n;
        }

        /// <summary>保存一个词条（Wword 唯一，存在则更新音标/翻译）</summary>
        public int UpsertWord(string word, string phonetic, string trans)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("update TypeAloudWord set Wphonetic=@Wphonetic,Wtrans=@Wtrans,Wupdated=getdate()");
            sql.Append(" where Wword=@Wword;");
            sql.Append(" if @@rowcount=0 ");
            sql.Append("insert into TypeAloudWord(Wword,Wphonetic,Wtrans,Wupdated)");
            sql.Append(" values(@Wword,@Wphonetic,@Wtrans,getdate());");

            SqlParameter[] ps = new SqlParameter[3];
            ps[0] = new SqlParameter("@Wword", SqlDbType.NVarChar, 200); ps[0].Value = word;
            ps[1] = new SqlParameter("@Wphonetic", SqlDbType.NVarChar, 120); ps[1].Value = (phonetic == null) ? (object)DBNull.Value : phonetic;
            ps[2] = new SqlParameter("@Wtrans", SqlDbType.NVarChar, 2000); ps[2].Value = (trans == null) ? (object)DBNull.Value : trans;
            return DbHelperSQL.ExecuteSql(sql.ToString(), ps);
        }

        /// <summary>删除一个词条</summary>
        public int DeleteWord(string word)
        {
            SqlParameter[] ps = new SqlParameter[1];
            ps[0] = new SqlParameter("@Wword", SqlDbType.NVarChar, 200); ps[0].Value = word;
            return DbHelperSQL.ExecuteSql("delete from TypeAloudWord where Wword=@Wword", ps);
        }
    }
}
