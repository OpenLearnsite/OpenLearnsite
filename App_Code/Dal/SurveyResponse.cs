using System;
using System.Data;
using System.Text;
using System.Collections.Generic;
using System.Data.SqlClient;
using LearnSite.DBUtility;
namespace LearnSite.DAL
{
    /// <summary>
    /// 数据访问类:SurveyResponse
    /// </summary>
    public partial class SurveyResponse
    {
        public SurveyResponse()
        { }
        #region  BasicMethod

        /// <summary>
        /// 增加一条数据
        /// </summary>
        public int Add(LearnSite.Model.SurveyResponse model)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("insert into SurveyResponse(");
            strSql.Append("Sid,Rsid,Rsnum,Rsname,Rsgrade,Rsclass,Rtime,Rdata)");
            strSql.Append(" values (");
            strSql.Append("@Sid,@Rsid,@Rsnum,@Rsname,@Rsgrade,@Rsclass,@Rtime,@Rdata)");
            strSql.Append(";select @@IDENTITY");
            SqlParameter[] parameters = {
                    new SqlParameter("@Sid", SqlDbType.Int,4),
                    new SqlParameter("@Rsid", SqlDbType.Int,4),
                    new SqlParameter("@Rsnum", SqlDbType.NVarChar,50),
                    new SqlParameter("@Rsname", SqlDbType.NVarChar,50),
                    new SqlParameter("@Rsgrade", SqlDbType.Int,4),
                    new SqlParameter("@Rsclass", SqlDbType.Int,4),
                    new SqlParameter("@Rtime", SqlDbType.DateTime),
                    new SqlParameter("@Rdata", SqlDbType.NText)};
            parameters[0].Value = model.Sid;
            parameters[1].Value = model.Rsid;
            parameters[2].Value = model.Rsnum;
            parameters[3].Value = model.Rsname;
            parameters[4].Value = model.Rsgrade;
            parameters[5].Value = model.Rsclass;
            parameters[6].Value = model.Rtime;
            parameters[7].Value = model.Rdata;

            object obj = DbHelperSQL.GetSingle(strSql.ToString(), parameters);
            if (obj == null)
            {
                return 0;
            }
            else
            {
                return Convert.ToInt32(obj);
            }
        }

        /// <summary>
        /// 更新一条数据
        /// </summary>
        public bool Update(LearnSite.Model.SurveyResponse model)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update SurveyResponse set ");
            strSql.Append("Sid=@Sid,");
            strSql.Append("Rsid=@Rsid,");
            strSql.Append("Rsnum=@Rsnum,");
            strSql.Append("Rsname=@Rsname,");
            strSql.Append("Rsgrade=@Rsgrade,");
            strSql.Append("Rsclass=@Rsclass,");
            strSql.Append("Rtime=@Rtime,");
            strSql.Append("Rdata=@Rdata");
            strSql.Append(" where Rid=@Rid");
            SqlParameter[] parameters = {
                    new SqlParameter("@Sid", SqlDbType.Int,4),
                    new SqlParameter("@Rsid", SqlDbType.Int,4),
                    new SqlParameter("@Rsnum", SqlDbType.NVarChar,50),
                    new SqlParameter("@Rsname", SqlDbType.NVarChar,50),
                    new SqlParameter("@Rsgrade", SqlDbType.Int,4),
                    new SqlParameter("@Rsclass", SqlDbType.Int,4),
                    new SqlParameter("@Rtime", SqlDbType.DateTime),
                    new SqlParameter("@Rdata", SqlDbType.NText),
                    new SqlParameter("@Rid", SqlDbType.Int,4)};
            parameters[0].Value = model.Sid;
            parameters[1].Value = model.Rsid;
            parameters[2].Value = model.Rsnum;
            parameters[3].Value = model.Rsname;
            parameters[4].Value = model.Rsgrade;
            parameters[5].Value = model.Rsclass;
            parameters[6].Value = model.Rtime;
            parameters[7].Value = model.Rdata;
            parameters[8].Value = model.Rid;

            return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters) > 0;
        }

        /// <summary>
        /// 删除一条数据
        /// </summary>
        public bool Delete(int Rid)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("delete from SurveyResponse where Rid=@Rid");
            SqlParameter[] parameters = {
                    new SqlParameter("@Rid", SqlDbType.Int,4)
            };
            parameters[0].Value = Rid;
            return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters) > 0;
        }

        /// <summary>
        /// 删除某调查的全部答卷
        /// </summary>
        public bool DeleteBySid(int Sid)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("delete from SurveyResponse where Sid=@Sid");
            SqlParameter[] parameters = {
                    new SqlParameter("@Sid", SqlDbType.Int,4)
            };
            parameters[0].Value = Sid;
            return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters) > 0;
        }

        /// <summary>
        /// 得到一个对象实体
        /// </summary>
        public LearnSite.Model.SurveyResponse GetModel(int Rid)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select top 1 Rid,Sid,Rsid,Rsnum,Rsname,Rsgrade,Rsclass,Rtime,Rdata from SurveyResponse ");
            strSql.Append(" where Rid=@Rid");
            SqlParameter[] parameters = {
                    new SqlParameter("@Rid", SqlDbType.Int,4)
            };
            parameters[0].Value = Rid;

            DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters);
            if (ds.Tables[0].Rows.Count > 0)
            {
                return DataRowToModel(ds.Tables[0].Rows[0]);
            }
            return null;
        }

        /// <summary>
        /// 得到某学生某调查的答卷
        /// </summary>
        public LearnSite.Model.SurveyResponse GetModelme(int Sid, int Rsid)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select top 1 Rid,Sid,Rsid,Rsnum,Rsname,Rsgrade,Rsclass,Rtime,Rdata from SurveyResponse ");
            strSql.Append(" where Sid=@Sid and Rsid=@Rsid");
            SqlParameter[] parameters = {
                    new SqlParameter("@Sid", SqlDbType.Int,4),
                    new SqlParameter("@Rsid", SqlDbType.Int,4)
            };
            parameters[0].Value = Sid;
            parameters[1].Value = Rsid;

            DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters);
            if (ds.Tables[0].Rows.Count > 0)
            {
                return DataRowToModel(ds.Tables[0].Rows[0]);
            }
            return null;
        }

        /// <summary>
        /// DataRow 转模型
        /// </summary>
        public LearnSite.Model.SurveyResponse DataRowToModel(DataRow row)
        {
            if (row == null) return null;
            LearnSite.Model.SurveyResponse model = new LearnSite.Model.SurveyResponse();
            if (row["Rid"] != null && row["Rid"].ToString() != "")
                model.Rid = int.Parse(row["Rid"].ToString());
            if (row["Sid"] != null && row["Sid"].ToString() != "")
                model.Sid = int.Parse(row["Sid"].ToString());
            if (row["Rsid"] != null && row["Rsid"].ToString() != "")
                model.Rsid = int.Parse(row["Rsid"].ToString());
            if (row["Rsnum"] != null)
                model.Rsnum = row["Rsnum"].ToString();
            if (row["Rsname"] != null)
                model.Rsname = row["Rsname"].ToString();
            if (row["Rsgrade"] != null && row["Rsgrade"].ToString() != "")
                model.Rsgrade = int.Parse(row["Rsgrade"].ToString());
            if (row["Rsclass"] != null && row["Rsclass"].ToString() != "")
                model.Rsclass = int.Parse(row["Rsclass"].ToString());
            if (row["Rtime"] != null && row["Rtime"].ToString() != "")
                model.Rtime = DateTime.Parse(row["Rtime"].ToString());
            if (row["Rdata"] != null)
                model.Rdata = row["Rdata"].ToString();
            return model;
        }

        /// <summary>
        /// 获得数据列表
        /// </summary>
        public DataSet GetList(string strWhere)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select Rid,Sid,Rsid,Rsnum,Rsname,Rsgrade,Rsclass,Rtime,Rdata from SurveyResponse ");
            if (strWhere.Trim() != "")
            {
                strSql.Append(" where " + strWhere);
            }
            return DbHelperSQL.Query(strSql.ToString());
        }

        /// <summary>
        /// 获得班级已填答卷列表
        /// </summary>
        public DataTable GetListClass(int Sid, int Rsgrade, int Rsclass)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select R.Rid,R.Sid,R.Rsid,R.Rsnum,R.Rsname,R.Rsgrade,R.Rsclass,R.Rtime,R.Rdata ");
            strSql.Append(" from SurveyResponse R,Students S ");
            strSql.Append(" where R.Sid=@Sid and R.Rsgrade=@Rsgrade and R.Rsclass=@Rsclass and R.Rsid=S.Sid ");
            SqlParameter[] parameters = {
                    new SqlParameter("@Sid", SqlDbType.Int,4),
                    new SqlParameter("@Rsgrade", SqlDbType.Int,4),
                    new SqlParameter("@Rsclass", SqlDbType.Int,4)
            };
            parameters[0].Value = Sid;
            parameters[1].Value = Rsgrade;
            parameters[2].Value = Rsclass;
            return DbHelperSQL.Query(strSql.ToString(), parameters).Tables[0];
        }

        /// <summary>
        /// 获得未填写调查的学生列表
        /// </summary>
        public DataTable GetListClassSname(int Sid, int Rsgrade, int Rsclass)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("SELECT s.Sname, s.Snum, ");
            strSql.Append("CASE WHEN q.Qsid IS NOT NULL THEN 1 ELSE 0 END AS IsSigned ");
            strSql.Append("FROM Students s LEFT JOIN SurveyResponse r ON s.Sid = r.Rsid AND s.Snum = r.Rsnum AND s.Sgrade = r.Rsgrade AND s.Sclass = r.Rsclass AND r.Sid = @Sid ");
            strSql.Append("LEFT JOIN Signin q ON s.Sid = q.Qsid AND q.Qyear=YEAR(GETDATE()) AND q.Qmonth=MONTH(GETDATE()) AND q.Qday=DAY(GETDATE()) ");
            strSql.Append("WHERE r.Rid IS NULL AND s.Sgrade = @Rsgrade AND s.Sclass = @Rsclass ");
            SqlParameter[] parameters = {
                    new SqlParameter("@Sid", SqlDbType.Int,4),
                    new SqlParameter("@Rsgrade", SqlDbType.Int,4),
                    new SqlParameter("@Rsclass", SqlDbType.Int,4)
            };
            parameters[0].Value = Sid;
            parameters[1].Value = Rsgrade;
            parameters[2].Value = Rsclass;
            return DbHelperSQL.Query(strSql.ToString(), parameters).Tables[0];
        }

        #endregion  BasicMethod
    }
}
