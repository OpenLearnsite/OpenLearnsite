using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using LearnSite.DBUtility;

namespace LearnSite.DAL
{
    /// <summary>
    /// 数据访问类:ActivityTimer（活动计时）
    /// </summary>
    public partial class ActivityTimer
    {
        public ActivityTimer()
        {
        }

        #region  Method

        /// <summary>
        /// 开始一次计时：先停止本班旧的运行/暂停记录，再插入新记录，返回计时编号（失败返回0）
        /// </summary>
        public int Start(int Thid, int grade, int classId, string title, int duration, DateTime start, DateTime end)
        {
            if (Thid <= 0 || grade <= 0 || classId <= 0 || duration <= 0)
                return 0;

            using (SqlConnection conn = new SqlConnection(SqlHelper.connectionString))
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        string stopSql = "update ActivityTimer set Tstatus=0,Tend=null,Tremain=null,Tupdated=@now"
                            + " where Tgrade=@grade and Tclass=@class and Tstatus in (1,2)";
                        using (SqlCommand cmd = new SqlCommand(stopSql, conn, tran))
                        {
                            cmd.Parameters.Add(new SqlParameter("@now", SqlDbType.DateTime)).Value = start;
                            cmd.Parameters.Add(new SqlParameter("@grade", SqlDbType.Int, 4)).Value = grade;
                            cmd.Parameters.Add(new SqlParameter("@class", SqlDbType.Int, 4)).Value = classId;
                            cmd.ExecuteNonQuery();
                        }

                        int tid;
                        StringBuilder sql = new StringBuilder();
                        sql.Append("insert into ActivityTimer(Thid,Tgrade,Tclass,Ttitle,Tduration,Tstart,Tend,Tremain,Tstatus,Tupdated)");
                        sql.Append(" values(@Thid,@grade,@class,@title,@duration,@start,@end,null,1,@now);select @@IDENTITY;");
                        using (SqlCommand cmd = new SqlCommand(sql.ToString(), conn, tran))
                        {
                            cmd.Parameters.Add(new SqlParameter("@Thid", SqlDbType.Int, 4)).Value = Thid;
                            cmd.Parameters.Add(new SqlParameter("@grade", SqlDbType.Int, 4)).Value = grade;
                            cmd.Parameters.Add(new SqlParameter("@class", SqlDbType.Int, 4)).Value = classId;
                            cmd.Parameters.Add(new SqlParameter("@title", SqlDbType.NVarChar, 50)).Value = title ?? "";
                            cmd.Parameters.Add(new SqlParameter("@duration", SqlDbType.Int, 4)).Value = duration;
                            cmd.Parameters.Add(new SqlParameter("@start", SqlDbType.DateTime)).Value = start;
                            cmd.Parameters.Add(new SqlParameter("@end", SqlDbType.DateTime)).Value = end;
                            cmd.Parameters.Add(new SqlParameter("@now", SqlDbType.DateTime)).Value = start;

                            object obj = cmd.ExecuteScalar();
                            tid = obj == null ? 0 : Convert.ToInt32(obj);
                        }

                        if (tid <= 0)
                        {
                            tran.Rollback();
                            return 0;
                        }

                        tran.Commit();
                        return tid;
                    }
                    catch
                    {
                        try { tran.Rollback(); }
                        catch { }
                        return 0;
                    }
                }
            }
        }

        /// <summary>
        /// 本班当前计时（运行中或已暂停的最新一条）
        /// </summary>
        public DataTable GetCurrent(int grade, int classId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("select top 1 Tid,Thid,Tgrade,Tclass,Ttitle,Tduration,Tstart,Tend,Tremain,Tstatus,Tupdated");
            sql.Append(" from ActivityTimer");
            sql.Append(" where Tgrade=@grade and Tclass=@class and Tstatus in (1,2)");
            sql.Append(" order by Tid desc");
            SqlParameter[] parameters = {
                    new SqlParameter("@grade", SqlDbType.Int, 4),
                    new SqlParameter("@class", SqlDbType.Int, 4)};
            parameters[0].Value = grade;
            parameters[1].Value = classId;
            DataSet ds = DbHelperSQL.Query(sql.ToString(), parameters);
            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                return ds.Tables[0];
            return null;
        }

        /// <summary>
        /// 按编号取本班某条计时
        /// </summary>
        public DataTable GetByTid(int Tid, int grade, int classId)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("select Tid,Thid,Tgrade,Tclass,Ttitle,Tduration,Tstart,Tend,Tremain,Tstatus,Tupdated");
            sql.Append(" from ActivityTimer");
            sql.Append(" where Tid=@Tid and Tgrade=@grade and Tclass=@class");
            SqlParameter[] parameters = {
                    new SqlParameter("@Tid", SqlDbType.Int, 4),
                    new SqlParameter("@grade", SqlDbType.Int, 4),
                    new SqlParameter("@class", SqlDbType.Int, 4)};
            parameters[0].Value = Tid;
            parameters[1].Value = grade;
            parameters[2].Value = classId;
            DataSet ds = DbHelperSQL.Query(sql.ToString(), parameters);
            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                return ds.Tables[0];
            return null;
        }

        /// <summary>
        /// 暂停计时：记录剩余秒数并清空结束时间
        /// </summary>
        public bool Pause(int Tid, int grade, int classId, int remainSeconds, DateTime now)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("update ActivityTimer set Tremain=@remain,Tend=null,Tstatus=2,Tupdated=@now");
            sql.Append(" where Tid=@Tid and Tgrade=@grade and Tclass=@class and Tstatus=1");
            SqlParameter[] parameters = {
                    new SqlParameter("@remain", SqlDbType.Int, 4),
                    new SqlParameter("@now", SqlDbType.DateTime),
                    new SqlParameter("@Tid", SqlDbType.Int, 4),
                    new SqlParameter("@grade", SqlDbType.Int, 4),
                    new SqlParameter("@class", SqlDbType.Int, 4)};
            parameters[0].Value = remainSeconds;
            parameters[1].Value = now;
            parameters[2].Value = Tid;
            parameters[3].Value = grade;
            parameters[4].Value = classId;
            return DbHelperSQL.ExecuteSql(sql.ToString(), parameters) > 0;
        }

        /// <summary>
        /// 继续计时：用暂停剩余秒数重新计算结束时间
        /// </summary>
        public bool Resume(int Tid, int grade, int classId, DateTime newEnd, DateTime now)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("update ActivityTimer set Tend=@end,Tremain=null,Tstatus=1,Tupdated=@now");
            sql.Append(" where Tid=@Tid and Tgrade=@grade and Tclass=@class and Tstatus=2");
            SqlParameter[] parameters = {
                    new SqlParameter("@end", SqlDbType.DateTime),
                    new SqlParameter("@now", SqlDbType.DateTime),
                    new SqlParameter("@Tid", SqlDbType.Int, 4),
                    new SqlParameter("@grade", SqlDbType.Int, 4),
                    new SqlParameter("@class", SqlDbType.Int, 4)};
            parameters[0].Value = newEnd;
            parameters[1].Value = now;
            parameters[2].Value = Tid;
            parameters[3].Value = grade;
            parameters[4].Value = classId;
            return DbHelperSQL.ExecuteSql(sql.ToString(), parameters) > 0;
        }

        /// <summary>
        /// 停止计时
        /// </summary>
        public bool Stop(int Tid, int grade, int classId, DateTime now)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("update ActivityTimer set Tstatus=0,Tend=null,Tremain=null,Tupdated=@now");
            sql.Append(" where Tid=@Tid and Tgrade=@grade and Tclass=@class and Tstatus in (1,2)");
            SqlParameter[] parameters = {
                    new SqlParameter("@now", SqlDbType.DateTime),
                    new SqlParameter("@Tid", SqlDbType.Int, 4),
                    new SqlParameter("@grade", SqlDbType.Int, 4),
                    new SqlParameter("@class", SqlDbType.Int, 4)};
            parameters[0].Value = now;
            parameters[1].Value = Tid;
            parameters[2].Value = grade;
            parameters[3].Value = classId;
            return DbHelperSQL.ExecuteSql(sql.ToString(), parameters) > 0;
        }

        #endregion  Method
    }
}
