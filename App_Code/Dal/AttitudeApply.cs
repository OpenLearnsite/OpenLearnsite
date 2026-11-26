using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using LearnSite.DBUtility;

namespace LearnSite.DAL
{
    /// <summary>
    /// 数据访问类:AttitudeApply（学生表现申请）
    /// </summary>
    public partial class AttitudeApply
    {
        public AttitudeApply()
        {
        }

        /// <summary>
        /// 新增一条表现申请，返回新记录ID（失败返回0）
        /// </summary>
        public int Add(LearnSite.Model.AttitudeApply model)
        {
            if (!DbHelperSQL.TabExists("AttitudeApply"))
            {
                return 0;
            }
            StringBuilder strSql = new StringBuilder();
            strSql.Append("insert into AttitudeApply(");
            strSql.Append("Aaqid,Aacid,Aasid,Aasnum,Aasname,Aagrade,Aaclass,Aatitle,Aascore,Aatime,Aastatus)");
            strSql.Append(" values (");
            strSql.Append("@Aaqid,@Aacid,@Aasid,@Aasnum,@Aasname,@Aagrade,@Aaclass,@Aatitle,@Aascore,@Aatime,@Aastatus)");
            strSql.Append(";select @@IDENTITY");
            SqlParameter[] parameters = {
                    new SqlParameter("@Aaqid", SqlDbType.Int, 4),
                    new SqlParameter("@Aacid", SqlDbType.Int, 4),
                    new SqlParameter("@Aasid", SqlDbType.Int, 4),
                    new SqlParameter("@Aasnum", SqlDbType.NVarChar, 50),
                    new SqlParameter("@Aasname", SqlDbType.NVarChar, 50),
                    new SqlParameter("@Aagrade", SqlDbType.Int, 4),
                    new SqlParameter("@Aaclass", SqlDbType.Int, 4),
                    new SqlParameter("@Aatitle", SqlDbType.NVarChar, 100),
                    new SqlParameter("@Aascore", SqlDbType.Int, 4),
                    new SqlParameter("@Aatime", SqlDbType.DateTime),
                    new SqlParameter("@Aastatus", SqlDbType.Int, 4)};
            parameters[0].Value = model.Aaqid;
            parameters[1].Value = model.Aacid;
            parameters[2].Value = model.Aasid;
            parameters[3].Value = model.Aasnum ?? "";
            parameters[4].Value = model.Aasname ?? "";
            parameters[5].Value = model.Aagrade;
            parameters[6].Value = model.Aaclass;
            parameters[7].Value = model.Aatitle ?? "";
            parameters[8].Value = model.Aascore;
            parameters[9].Value = model.Aatime == DateTime.MinValue ? DateTime.Now : model.Aatime;
            parameters[10].Value = model.Aastatus;

            object obj = DbHelperSQL.GetSingle(strSql.ToString(), parameters);
            if (obj == null)
                return 0;
            return Convert.ToInt32(obj);
        }

        /// <summary>
        /// 取一条申请
        /// </summary>
        public LearnSite.Model.AttitudeApply GetModel(int Aaid)
        {
            if (!DbHelperSQL.TabExists("AttitudeApply"))
            {
                return null;
            }
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select top 1 Aaid,Aaqid,Aacid,Aasid,Aasnum,Aasname,Aagrade,Aaclass,Aatitle,Aascore,Aatime,Aastatus,Aahid,Aahname,Aahandletime ");
            strSql.Append(" from AttitudeApply where Aaid=@Aaid");
            SqlParameter[] parameters = { new SqlParameter("@Aaid", SqlDbType.Int, 4) };
            parameters[0].Value = Aaid;

            DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters);
            if (ds.Tables[0].Rows.Count == 0)
                return null;

            DataRow row = ds.Tables[0].Rows[0];
            LearnSite.Model.AttitudeApply model = new LearnSite.Model.AttitudeApply();
            model.Aaid = Convert.ToInt32(row["Aaid"]);
            model.Aaqid = Convert.ToInt32(row["Aaqid"]);
            model.Aacid = Convert.ToInt32(row["Aacid"]);
            model.Aasid = Convert.ToInt32(row["Aasid"]);
            model.Aasnum = row["Aasnum"] == DBNull.Value ? "" : row["Aasnum"].ToString();
            model.Aasname = row["Aasname"] == DBNull.Value ? "" : row["Aasname"].ToString();
            model.Aagrade = Convert.ToInt32(row["Aagrade"]);
            model.Aaclass = Convert.ToInt32(row["Aaclass"]);
            model.Aatitle = row["Aatitle"] == DBNull.Value ? "" : row["Aatitle"].ToString();
            model.Aascore = Convert.ToInt32(row["Aascore"]);
            model.Aatime = Convert.ToDateTime(row["Aatime"]);
            model.Aastatus = Convert.ToInt32(row["Aastatus"]);
            model.Aahid = Convert.ToInt32(row["Aahid"]);
            model.Aahname = row["Aahname"] == DBNull.Value ? "" : row["Aahname"].ToString();
            if (row["Aahandletime"] != DBNull.Value)
                model.Aahandletime = Convert.ToDateTime(row["Aahandletime"]);
            return model;
        }

        /// <summary>
        /// 某年级某班今天待确认的申请，按提交时间正序
        /// </summary>
        public DataTable GetTodayPending(int Aagrade, int Aaclass)
        {
            if (!DbHelperSQL.TabExists("AttitudeApply"))
            {
                return new DataTable();
            }
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select Aaid,Aaqid,Aacid,Aasid,Aasnum,Aasname,Aatitle,Aascore,Aatime ");
            strSql.Append(" from AttitudeApply ");
            strSql.Append(" where Aagrade=@Aagrade and Aaclass=@Aaclass and Aastatus=0");
            strSql.Append(" and Aatime>=@today and Aatime<@tomorrow");
            strSql.Append(" order by Aatime asc,Aaid asc");
            SqlParameter[] parameters = {
                    new SqlParameter("@Aagrade", SqlDbType.Int, 4),
                    new SqlParameter("@Aaclass", SqlDbType.Int, 4),
                    new SqlParameter("@today", SqlDbType.DateTime),
                    new SqlParameter("@tomorrow", SqlDbType.DateTime)};
            parameters[0].Value = Aagrade;
            parameters[1].Value = Aaclass;
            parameters[2].Value = DateTime.Today;
            parameters[3].Value = DateTime.Today.AddDays(1);

            return DbHelperSQL.Query(strSql.ToString(), parameters).Tables[0];
        }

        /// <summary>
        /// 某学生今天的全部申请（学生端弹窗展示用），按提交时间倒序
        /// </summary>
        public DataTable GetTodayBySnum(string Aasnum)
        {
            if (!DbHelperSQL.TabExists("AttitudeApply"))
            {
                return new DataTable();
            }
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select Aaid,Aatitle,Aascore,Aatime,Aastatus ");
            strSql.Append(" from AttitudeApply ");
            strSql.Append(" where Aasnum=@Aasnum and Aatime>=@today and Aatime<@tomorrow");
            strSql.Append(" order by Aatime desc,Aaid desc");
            SqlParameter[] parameters = {
                    new SqlParameter("@Aasnum", SqlDbType.NVarChar, 50),
                    new SqlParameter("@today", SqlDbType.DateTime),
                    new SqlParameter("@tomorrow", SqlDbType.DateTime)};
            parameters[0].Value = Aasnum ?? "";
            parameters[1].Value = DateTime.Today;
            parameters[2].Value = DateTime.Today.AddDays(1);

            return DbHelperSQL.Query(strSql.ToString(), parameters).Tables[0];
        }

        /// <summary>
        /// 教师处理申请：1=已加分 2=已忽略。只处理仍为待确认的记录。
        /// </summary>
        public int Handle(int Aaid, int Aastatus, int Aahid, string Aahname)
        {
            if (!DbHelperSQL.TabExists("AttitudeApply"))
            {
                return 0;
            }
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update AttitudeApply set ");
            strSql.Append("Aastatus=@Aastatus,Aahid=@Aahid,Aahname=@Aahname,Aahandletime=@Aahandletime ");
            strSql.Append(" where Aaid=@Aaid and Aastatus=0");
            SqlParameter[] parameters = {
                    new SqlParameter("@Aastatus", SqlDbType.Int, 4),
                    new SqlParameter("@Aahid", SqlDbType.Int, 4),
                    new SqlParameter("@Aahname", SqlDbType.NVarChar, 50),
                    new SqlParameter("@Aahandletime", SqlDbType.DateTime),
                    new SqlParameter("@Aaid", SqlDbType.Int, 4)};
            parameters[0].Value = Aastatus;
            parameters[1].Value = Aahid;
            parameters[2].Value = Aahname ?? "";
            parameters[3].Value = DateTime.Now;
            parameters[4].Value = Aaid;

            return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
        }
    }
}
