using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using LearnSite.DBUtility;

namespace LearnSite.DAL
{
    /// <summary>
    /// 数据访问类:Notice（学习通知主表与接收明细）
    /// </summary>
    public partial class Notice
    {
        public Notice()
        {
        }

        #region  Method

        /// <summary>
        /// 新增一条通知及其接收学生（事务写入），返回通知编号（失败返回0）
        /// </summary>
        public int Add(LearnSite.Model.Notice model, IList<LearnSite.Model.NoticeTarget> targets)
        {
            if (model == null || targets == null || targets.Count == 0)
                return 0;

            using (SqlConnection conn = new SqlConnection(SqlHelper.connectionString))
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        int nid;
                        StringBuilder sql = new StringBuilder();
                        sql.Append("insert into Notice(Nhid,Ncontent,Ntitle,Ndate,Ngrade,Nclass,Ntype,Nrevoke,Nfloat,Nfpos)");
                        sql.Append(" values(@Nhid,@Ncontent,@Ntitle,@Ndate,@Ngrade,@Nclass,@Ntype,0,@Nfloat,@Nfpos);select @@IDENTITY;");
                        using (SqlCommand cmd = new SqlCommand(sql.ToString(), conn, tran))
                        {
                            cmd.Parameters.Add(new SqlParameter("@Nhid", SqlDbType.Int, 4)).Value = model.Nhid;
                            cmd.Parameters.Add(new SqlParameter("@Ncontent", SqlDbType.NVarChar, 500)).Value = model.Ncontent ?? "";
                            cmd.Parameters.Add(new SqlParameter("@Ntitle", SqlDbType.NVarChar, 100)).Value =
                                string.IsNullOrEmpty(model.Ntitle) ? (object)DBNull.Value : model.Ntitle;
                            cmd.Parameters.Add(new SqlParameter("@Ndate", SqlDbType.DateTime)).Value =
                                model.Ndate == DateTime.MinValue ? DateTime.Now : model.Ndate;
                            cmd.Parameters.Add(new SqlParameter("@Ngrade", SqlDbType.Int, 4)).Value = model.Ngrade;
                            cmd.Parameters.Add(new SqlParameter("@Nclass", SqlDbType.Int, 4)).Value = model.Nclass;
                            cmd.Parameters.Add(new SqlParameter("@Ntype", SqlDbType.Int, 4)).Value = model.Ntype;
                            cmd.Parameters.Add(new SqlParameter("@Nfloat", SqlDbType.Bit)).Value = model.Nfloat;
                            cmd.Parameters.Add(new SqlParameter("@Nfpos", SqlDbType.NVarChar, 10)).Value =
                                string.IsNullOrEmpty(model.Nfpos) ? "bottom" : model.Nfpos;

                            object obj = cmd.ExecuteScalar();
                            nid = obj == null ? 0 : Convert.ToInt32(obj);
                        }

                        if (nid <= 0)
                        {
                            tran.Rollback();
                            return 0;
                        }

                        string targetSql = "insert into NoticeTarget(Nid,Nsid,Snum,Tread) values(@Nid,@Nsid,@Snum,0)";
                        foreach (LearnSite.Model.NoticeTarget t in targets)
                        {
                            if (t == null || t.Nsid <= 0)
                                continue;
                            using (SqlCommand cmd = new SqlCommand(targetSql, conn, tran))
                            {
                                cmd.Parameters.Add(new SqlParameter("@Nid", SqlDbType.Int, 4)).Value = nid;
                                cmd.Parameters.Add(new SqlParameter("@Nsid", SqlDbType.Int, 4)).Value = t.Nsid;
                                cmd.Parameters.Add(new SqlParameter("@Snum", SqlDbType.NVarChar, 20)).Value = t.Snum ?? "";
                                cmd.ExecuteNonQuery();
                            }
                        }

                        tran.Commit();
                        return nid;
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
        /// 教师端通知记录：本班最近的通知及已读统计（Ttotal=接收人数，TreadCount=已读人数）
        /// </summary>
        public DataSet GetTeacherList(int Nhid, int Ngrade, int Nclass, int top)
        {
            if (top <= 0) top = 20;
            StringBuilder sql = new StringBuilder();
            sql.Append("select top (@top) n.Nid,n.Ncontent,n.Ntitle,n.Ndate,n.Nrevoke,n.Nrevokedate,n.Nfloat,n.Nstop,");
            sql.Append(" (select count(1) from NoticeTarget t where t.Nid=n.Nid) as Ttotal,");
            sql.Append(" (select count(1) from NoticeTarget t where t.Nid=n.Nid and t.Tread=1) as TreadCount");
            sql.Append(" from Notice n");
            sql.Append(" where n.Nhid=@Nhid and n.Ngrade=@Ngrade and n.Nclass=@Nclass");
            sql.Append(" order by n.Ndate desc,n.Nid desc");
            SqlParameter[] parameters = {
                    new SqlParameter("@top", SqlDbType.Int, 4),
                    new SqlParameter("@Nhid", SqlDbType.Int, 4),
                    new SqlParameter("@Ngrade", SqlDbType.Int, 4),
                    new SqlParameter("@Nclass", SqlDbType.Int, 4)};
            parameters[0].Value = top;
            parameters[1].Value = Nhid;
            parameters[2].Value = Ngrade;
            parameters[3].Value = Nclass;
            return DbHelperSQL.Query(sql.ToString(), parameters);
        }

        /// <summary>
        /// 教师端查看单条通知（仅能查看自己发布的）
        /// </summary>
        public DataTable GetModel(int Nid, int Nhid)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("select Nid,Ncontent,Ntitle,Ndate,Nrevoke,Nrevokedate,Nfloat,Nfpos,Nstop from Notice");
            sql.Append(" where Nid=@Nid and Nhid=@Nhid");
            SqlParameter[] parameters = {
                    new SqlParameter("@Nid", SqlDbType.Int, 4),
                    new SqlParameter("@Nhid", SqlDbType.Int, 4)};
            parameters[0].Value = Nid;
            parameters[1].Value = Nhid;
            DataSet ds = DbHelperSQL.Query(sql.ToString(), parameters);
            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                return ds.Tables[0];
            return null;
        }

        /// <summary>
        /// 某条通知的接收学生与已读状态（未读排前面）
        /// </summary>
        public DataSet GetTargets(int Nid, int Nhid)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("select t.Snum,isnull(s.Sname,'') as Sname,t.Tread,t.Treaddate");
            sql.Append(" from NoticeTarget t");
            sql.Append(" inner join Notice n on n.Nid=t.Nid and n.Nhid=@Nhid");
            sql.Append(" left join Students s on s.Sid=t.Nsid");
            sql.Append(" where t.Nid=@Nid");
            sql.Append(" order by t.Tread asc,t.Snum asc");
            SqlParameter[] parameters = {
                    new SqlParameter("@Nid", SqlDbType.Int, 4),
                    new SqlParameter("@Nhid", SqlDbType.Int, 4)};
            parameters[0].Value = Nid;
            parameters[1].Value = Nhid;
            return DbHelperSQL.Query(sql.ToString(), parameters);
        }

        /// <summary>
        /// 学生未读通知数（已撤回的不计）
        /// </summary>
        public int CountUnread(int Nsid)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("select count(1) from NoticeTarget t");
            sql.Append(" inner join Notice n on n.Nid=t.Nid");
            sql.Append(" where t.Nsid=@Nsid and t.Tread=0 and n.Nrevoke=0");
            SqlParameter[] parameters = {
                    new SqlParameter("@Nsid", SqlDbType.Int, 4)};
            parameters[0].Value = Nsid;
            object obj = DbHelperSQL.GetSingle(sql.ToString(), parameters);
            if (obj == null)
                return 0;
            return Convert.ToInt32(obj);
        }

        /// <summary>
        /// 学生端通知列表（已撤回的不返回），附带发布教师姓名与阅读状态
        /// </summary>
        public DataSet GetStudentList(int Nsid, int top)
        {
            if (top <= 0) top = 100;
            StringBuilder sql = new StringBuilder();
            sql.Append("select top (@top) n.Nid,n.Ncontent,n.Ntitle,n.Ndate,n.Ntype,n.Nfloat,n.Nfpos,t.Tread,t.Treaddate,");
            sql.Append(" isnull(th.Hname,'') as Hname");
            sql.Append(" from NoticeTarget t");
            sql.Append(" inner join Notice n on n.Nid=t.Nid");
            sql.Append(" left join Teacher th on th.Hid=n.Nhid");
            sql.Append(" where t.Nsid=@Nsid and n.Nrevoke=0");
            sql.Append(" order by n.Ndate desc,n.Nid desc");
            SqlParameter[] parameters = {
                    new SqlParameter("@top", SqlDbType.Int, 4),
                    new SqlParameter("@Nsid", SqlDbType.Int, 4)};
            parameters[0].Value = top;
            parameters[1].Value = Nsid;
            return DbHelperSQL.Query(sql.ToString(), parameters);
        }

        /// <summary>
        /// 学生未读通知列表（按时间正序，供自动弹窗逐条提醒）
        /// </summary>
        public DataSet GetUnreadList(int Nsid, int top)
        {
            if (top <= 0) top = 20;
            StringBuilder sql = new StringBuilder();
            sql.Append("select top (@top) n.Nid,n.Ncontent,n.Ndate,n.Ntype,");
            sql.Append(" isnull(th.Hname,'') as Hname");
            sql.Append(" from NoticeTarget t");
            sql.Append(" inner join Notice n on n.Nid=t.Nid");
            sql.Append(" left join Teacher th on th.Hid=n.Nhid");
            sql.Append(" where t.Nsid=@Nsid and t.Tread=0 and n.Nrevoke=0 and n.Nfloat=0");
            sql.Append(" order by n.Ndate asc,n.Nid asc");
            SqlParameter[] parameters = {
                    new SqlParameter("@top", SqlDbType.Int, 4),
                    new SqlParameter("@Nsid", SqlDbType.Int, 4)};
            parameters[0].Value = top;
            parameters[1].Value = Nsid;
            return DbHelperSQL.Query(sql.ToString(), parameters);
        }

        /// <summary>
        /// 学生确认已读某一条通知
        /// </summary>
        public bool MarkRead(int Nsid, int Nid)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("update NoticeTarget set Tread=1,Treaddate=getdate()");
            sql.Append(" where Nsid=@Nsid and Nid=@Nid and Tread=0");
            sql.Append(" and Nid in (select Nid from Notice where Nrevoke=0)");
            SqlParameter[] parameters = {
                    new SqlParameter("@Nsid", SqlDbType.Int, 4),
                    new SqlParameter("@Nid", SqlDbType.Int, 4)};
            parameters[0].Value = Nsid;
            parameters[1].Value = Nid;
            return DbHelperSQL.ExecuteSql(sql.ToString(), parameters) > 0;
        }

        /// <summary>
        /// 撤回通知（本人发布的通知；已读的也一并撤回，只改主表状态）
        /// </summary>
        public bool Revoke(int Nid, int Nhid)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("update Notice set Nrevoke=1,Nrevokedate=getdate()");
            sql.Append(" where Nid=@Nid and Nhid=@Nhid and Nrevoke=0");
            SqlParameter[] parameters = {
                    new SqlParameter("@Nid", SqlDbType.Int, 4),
                    new SqlParameter("@Nhid", SqlDbType.Int, 4)};
            parameters[0].Value = Nid;
            parameters[1].Value = Nhid;
            return DbHelperSQL.ExecuteSql(sql.ToString(), parameters) > 0;
        }

        /// <summary>
        /// 学生当前应显示的悬浮通知（最新一条未停止、未撤回的悬浮通知）
        /// </summary>
        public DataTable GetFloat(int Nsid)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("select top 1 n.Nid,n.Ntitle,n.Ncontent,n.Nfpos,n.Ndate,n.Ntype,");
            sql.Append(" isnull(th.Hname,'') as Hname");
            sql.Append(" from NoticeTarget t");
            sql.Append(" inner join Notice n on n.Nid=t.Nid");
            sql.Append(" left join Teacher th on th.Hid=n.Nhid");
            sql.Append(" where t.Nsid=@Nsid and n.Nfloat=1 and n.Nstop=0 and n.Nrevoke=0");
            sql.Append(" order by n.Nid desc");
            SqlParameter[] parameters = {
                    new SqlParameter("@Nsid", SqlDbType.Int, 4)};
            parameters[0].Value = Nsid;
            DataSet ds = DbHelperSQL.Query(sql.ToString(), parameters);
            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                return ds.Tables[0];
            return null;
        }

        /// <summary>
        /// 教师本班当前正在悬浮的通知（供发布弹窗回显内容）
        /// </summary>
        public DataTable GetActiveFloat(int Nhid, int Ngrade, int Nclass)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("select top 1 Nid,Ntitle,Ncontent,Nfpos,Ntype from Notice");
            sql.Append(" where Nhid=@Nhid and Ngrade=@Ngrade and Nclass=@Nclass");
            sql.Append(" and Nfloat=1 and Nstop=0 and Nrevoke=0");
            sql.Append(" order by Nid desc");
            SqlParameter[] parameters = {
                    new SqlParameter("@Nhid", SqlDbType.Int, 4),
                    new SqlParameter("@Ngrade", SqlDbType.Int, 4),
                    new SqlParameter("@Nclass", SqlDbType.Int, 4)};
            parameters[0].Value = Nhid;
            parameters[1].Value = Ngrade;
            parameters[2].Value = Nclass;
            DataSet ds = DbHelperSQL.Query(sql.ToString(), parameters);
            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                return ds.Tables[0];
            return null;
        }

        /// <summary>
        /// 停止本班正在悬浮的通知（只改主表 Nstop 状态，学生端随即消失）
        /// </summary>
        public int StopFloat(int Nhid, int Ngrade, int Nclass)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("update Notice set Nstop=1");
            sql.Append(" where Nhid=@Nhid and Ngrade=@Ngrade and Nclass=@Nclass");
            sql.Append(" and Nfloat=1 and Nstop=0 and Nrevoke=0");
            SqlParameter[] parameters = {
                    new SqlParameter("@Nhid", SqlDbType.Int, 4),
                    new SqlParameter("@Ngrade", SqlDbType.Int, 4),
                    new SqlParameter("@Nclass", SqlDbType.Int, 4)};
            parameters[0].Value = Nhid;
            parameters[1].Value = Ngrade;
            parameters[2].Value = Nclass;
            return DbHelperSQL.ExecuteSql(sql.ToString(), parameters);
        }

        #endregion  Method
    }
}
