using System;
using System.Data;
using System.Text;
using System.Collections.Generic;
using System.Data.SqlClient;
using LearnSite.DBUtility;
namespace LearnSite.DAL
{
    /// <summary>
    /// 数据访问类:SurveyPaper
    /// </summary>
    public partial class SurveyPaper
    {
        public SurveyPaper()
        { }
        #region  BasicMethod

        /// <summary>
        /// 增加一条数据
        /// </summary>
        public int Add(LearnSite.Model.SurveyPaper model)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("insert into SurveyPaper(");
            strSql.Append("Stitle,Sdescription,Scid,Shid,Stime,Sclose,Scount,Sdata,Sorder)");
            strSql.Append(" values (");
            strSql.Append("@Stitle,@Sdescription,@Scid,@Shid,@Stime,@Sclose,@Scount,@Sdata,@Sorder)");
            strSql.Append(";select @@IDENTITY");
            SqlParameter[] parameters = {
                    new SqlParameter("@Stitle", SqlDbType.NVarChar,200),
                    new SqlParameter("@Sdescription", SqlDbType.NVarChar,500),
                    new SqlParameter("@Scid", SqlDbType.Int,4),
                    new SqlParameter("@Shid", SqlDbType.Int,4),
                    new SqlParameter("@Stime", SqlDbType.DateTime),
                    new SqlParameter("@Sclose", SqlDbType.Bit,1),
                    new SqlParameter("@Scount", SqlDbType.Int,4),
                    new SqlParameter("@Sdata", SqlDbType.NText),
                    new SqlParameter("@Sorder", SqlDbType.NVarChar,50)};
            parameters[0].Value = model.Stitle;
            parameters[1].Value = model.Sdescription;
            parameters[2].Value = model.Scid;
            parameters[3].Value = model.Shid;
            parameters[4].Value = model.Stime;
            parameters[5].Value = model.Sclose;
            parameters[6].Value = model.Scount;
            parameters[7].Value = model.Sdata;
            parameters[8].Value = model.Sorder ?? "";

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
        public bool Update(LearnSite.Model.SurveyPaper model)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update SurveyPaper set ");
            strSql.Append("Stitle=@Stitle,");
            strSql.Append("Sdescription=@Sdescription,");
            strSql.Append("Scid=@Scid,");
            strSql.Append("Shid=@Shid,");
            strSql.Append("Stime=@Stime,");
            strSql.Append("Sclose=@Sclose,");
            strSql.Append("Scount=@Scount,");
            strSql.Append("Sdata=@Sdata,");
            strSql.Append("Sorder=@Sorder");
            strSql.Append(" where Sid=@Sid");
            SqlParameter[] parameters = {
                    new SqlParameter("@Stitle", SqlDbType.NVarChar,200),
                    new SqlParameter("@Sdescription", SqlDbType.NVarChar,500),
                    new SqlParameter("@Scid", SqlDbType.Int,4),
                    new SqlParameter("@Shid", SqlDbType.Int,4),
                    new SqlParameter("@Stime", SqlDbType.DateTime),
                    new SqlParameter("@Sclose", SqlDbType.Bit,1),
                    new SqlParameter("@Scount", SqlDbType.Int,4),
                    new SqlParameter("@Sdata", SqlDbType.NText),
                    new SqlParameter("@Sorder", SqlDbType.NVarChar,50),
                    new SqlParameter("@Sid", SqlDbType.Int,4)};
            parameters[0].Value = model.Stitle;
            parameters[1].Value = model.Sdescription;
            parameters[2].Value = model.Scid;
            parameters[3].Value = model.Shid;
            parameters[4].Value = model.Stime;
            parameters[5].Value = model.Sclose;
            parameters[6].Value = model.Scount;
            parameters[7].Value = model.Sdata;
            parameters[8].Value = model.Sorder ?? "";
            parameters[9].Value = model.Sid;

            int rows = DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
            return rows > 0;
        }

        /// <summary>
        /// 删除一条数据
        /// </summary>
        public bool Delete(int Sid)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("delete from SurveyPaper where Sid=@Sid");
            SqlParameter[] parameters = {
                    new SqlParameter("@Sid", SqlDbType.Int,4)
            };
            parameters[0].Value = Sid;
            return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters) > 0;
        }

        /// <summary>
        /// 得到一个对象实体
        /// </summary>
        public LearnSite.Model.SurveyPaper GetModel(int Sid)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select top 1 Sid,Stitle,Sdescription,Scid,Shid,Stime,Sclose,Scount,Sdata,Sorder from SurveyPaper ");
            strSql.Append(" where Sid=@Sid");
            SqlParameter[] parameters = {
                    new SqlParameter("@Sid", SqlDbType.Int,4)
            };
            parameters[0].Value = Sid;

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
        public LearnSite.Model.SurveyPaper DataRowToModel(DataRow row)
        {
            if (row == null) return null;
            LearnSite.Model.SurveyPaper model = new LearnSite.Model.SurveyPaper();
            if (row["Sid"] != null && row["Sid"].ToString() != "")
                model.Sid = int.Parse(row["Sid"].ToString());
            if (row["Stitle"] != null)
                model.Stitle = row["Stitle"].ToString();
            if (row["Sdescription"] != null)
                model.Sdescription = row["Sdescription"].ToString();
            if (row["Scid"] != null && row["Scid"].ToString() != "")
                model.Scid = int.Parse(row["Scid"].ToString());
            if (row["Shid"] != null && row["Shid"].ToString() != "")
                model.Shid = int.Parse(row["Shid"].ToString());
            if (row["Stime"] != null && row["Stime"].ToString() != "")
                model.Stime = DateTime.Parse(row["Stime"].ToString());
            if (row["Sclose"] != null && row["Sclose"].ToString() != "")
                model.Sclose = bool.Parse(row["Sclose"].ToString());
            if (row["Scount"] != null && row["Scount"].ToString() != "")
                model.Scount = int.Parse(row["Scount"].ToString());
            if (row["Sdata"] != null)
                model.Sdata = row["Sdata"].ToString();
            if (row["Sorder"] != null)
                model.Sorder = row["Sorder"].ToString();
            return model;
        }

        /// <summary>
        /// 获得数据列表
        /// </summary>
        public DataSet GetList(string strWhere)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select Sid,Stitle,Sdescription,Scid,Shid,Stime,Sclose,Scount,Sdata,Sorder from SurveyPaper ");
            if (strWhere.Trim() != "")
            {
                strSql.Append(" where " + strWhere);
            }
            return DbHelperSQL.Query(strSql.ToString());
        }

        /// <summary>
        /// 获得数据列表
        /// </summary>
        public List<LearnSite.Model.SurveyPaper> GetModelList(string strWhere)
        {
            DataSet ds = GetList(strWhere);
            List<LearnSite.Model.SurveyPaper> list = new List<LearnSite.Model.SurveyPaper>();
            foreach (DataRow row in ds.Tables[0].Rows)
            {
                list.Add(DataRowToModel(row));
            }
            return list;
        }

        #endregion  BasicMethod
    }
}
