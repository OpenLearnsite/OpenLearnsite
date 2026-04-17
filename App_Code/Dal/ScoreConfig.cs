using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using LearnSite.DBUtility;

namespace LearnSite.DAL
{
    public class ScoreConfig
    {
        public ScoreConfig()
        { }

        public bool Exists(int SCid)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) from ScoreConfig");
            strSql.Append(" where SCid=@SCid ");
            SqlParameter[] parameters = {
                    new SqlParameter("@SCid", SqlDbType.Int,4)};
            parameters[0].Value = SCid;

            return DbHelperSQL.Exists(strSql.ToString(), parameters);
        }

        public int Add(LearnSite.Model.ScoreWeightConfig model)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("insert into ScoreConfig(");
            strSql.Append("SCname,AttitudeWeight,WorkWeight,ExamWeight,SignInWeight,CalculateType,SCreatetime,SUpdatetime)");
            strSql.Append(" values (");
            strSql.Append("@SCname,@AttitudeWeight,@WorkWeight,@ExamWeight,@SignInWeight,@CalculateType,@SCreatetime,@SUpdatetime)");
            strSql.Append(";select @@IDENTITY");
            SqlParameter[] parameters = {
                    new SqlParameter("@SCname", SqlDbType.NVarChar,50),
                    new SqlParameter("@AttitudeWeight", SqlDbType.Decimal,5),
                    new SqlParameter("@WorkWeight", SqlDbType.Decimal,5),
                    new SqlParameter("@ExamWeight", SqlDbType.Decimal,5),
                    new SqlParameter("@SignInWeight", SqlDbType.Decimal,5),
                    new SqlParameter("@CalculateType", SqlDbType.NVarChar,20),
                    new SqlParameter("@SCreatetime", SqlDbType.DateTime),
                    new SqlParameter("@SUpdatetime", SqlDbType.DateTime)};
            parameters[0].Value = model.SCname;
            parameters[1].Value = model.AttitudeWeight;
            parameters[2].Value = model.WorkWeight;
            parameters[3].Value = model.ExamWeight;
            parameters[4].Value = model.SignInWeight;
            parameters[5].Value = model.CalculateType;
            parameters[6].Value = model.SCreatetime;
            parameters[7].Value = model.SUpdatetime;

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

        public void Update(LearnSite.Model.ScoreWeightConfig model)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update ScoreConfig set ");
            strSql.Append("SCname=@SCname,");
            strSql.Append("AttitudeWeight=@AttitudeWeight,");
            strSql.Append("WorkWeight=@WorkWeight,");
            strSql.Append("ExamWeight=@ExamWeight,");
            strSql.Append("SignInWeight=@SignInWeight,");
            strSql.Append("CalculateType=@CalculateType,");
            strSql.Append("SUpdatetime=@SUpdatetime");
            strSql.Append(" where SCid=@SCid ");
            SqlParameter[] parameters = {
                    new SqlParameter("@SCname", SqlDbType.NVarChar,50),
                    new SqlParameter("@AttitudeWeight", SqlDbType.Decimal,5),
                    new SqlParameter("@WorkWeight", SqlDbType.Decimal,5),
                    new SqlParameter("@ExamWeight", SqlDbType.Decimal,5),
                    new SqlParameter("@SignInWeight", SqlDbType.Decimal,5),
                    new SqlParameter("@CalculateType", SqlDbType.NVarChar,20),
                    new SqlParameter("@SUpdatetime", SqlDbType.DateTime),
                    new SqlParameter("@SCid", SqlDbType.Int,4)};
            parameters[0].Value = model.SCname;
            parameters[1].Value = model.AttitudeWeight;
            parameters[2].Value = model.WorkWeight;
            parameters[3].Value = model.ExamWeight;
            parameters[4].Value = model.SignInWeight;
            parameters[5].Value = model.CalculateType;
            parameters[6].Value = model.SUpdatetime;
            parameters[7].Value = model.SCid;

            DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
        }

        public void Delete(int SCid)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("delete from ScoreConfig ");
            strSql.Append(" where SCid=@SCid ");
            SqlParameter[] parameters = {
                    new SqlParameter("@SCid", SqlDbType.Int,4)};
            parameters[0].Value = SCid;

            DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
        }

        public LearnSite.Model.ScoreWeightConfig GetModel(int SCid)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select  top 1 SCid,SCname,AttitudeWeight,WorkWeight,ExamWeight,SignInWeight,CalculateType,SCreatetime,SUpdatetime from ScoreConfig ");
            strSql.Append(" where SCid=@SCid ");
            SqlParameter[] parameters = {
                    new SqlParameter("@SCid", SqlDbType.Int,4)};
            parameters[0].Value = SCid;

            LearnSite.Model.ScoreWeightConfig model = new LearnSite.Model.ScoreWeightConfig();
            DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters);
            if (ds.Tables[0].Rows.Count > 0)
            {
                if (ds.Tables[0].Rows[0]["SCid"].ToString() != "")
                {
                    model.SCid = int.Parse(ds.Tables[0].Rows[0]["SCid"].ToString());
                }
                model.SCname = ds.Tables[0].Rows[0]["SCname"].ToString();
                if (ds.Tables[0].Rows[0]["AttitudeWeight"].ToString() != "")
                {
                    model.AttitudeWeight = decimal.Parse(ds.Tables[0].Rows[0]["AttitudeWeight"].ToString());
                }
                if (ds.Tables[0].Rows[0]["WorkWeight"].ToString() != "")
                {
                    model.WorkWeight = decimal.Parse(ds.Tables[0].Rows[0]["WorkWeight"].ToString());
                }
                if (ds.Tables[0].Rows[0]["ExamWeight"].ToString() != "")
                {
                    model.ExamWeight = decimal.Parse(ds.Tables[0].Rows[0]["ExamWeight"].ToString());
                }
                if (ds.Tables[0].Rows[0]["SignInWeight"].ToString() != "")
                {
                    model.SignInWeight = decimal.Parse(ds.Tables[0].Rows[0]["SignInWeight"].ToString());
                }
                model.CalculateType = ds.Tables[0].Rows[0]["CalculateType"].ToString();
                if (ds.Tables[0].Rows[0]["SCreatetime"].ToString() != "")
                {
                    model.SCreatetime = DateTime.Parse(ds.Tables[0].Rows[0]["SCreatetime"].ToString());
                }
                if (ds.Tables[0].Rows[0]["SUpdatetime"].ToString() != "")
                {
                    model.SUpdatetime = DateTime.Parse(ds.Tables[0].Rows[0]["SUpdatetime"].ToString());
                }
                return model;
            }
            else
            {
                return null;
            }
        }

        public LearnSite.Model.ScoreWeightConfig GetDefaultConfig()
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select top 1 SCid,SCname,AttitudeWeight,WorkWeight,ExamWeight,SignInWeight,CalculateType,SCreatetime,SUpdatetime from ScoreConfig ");
            strSql.Append("order by SCid asc");

            DataSet ds = DbHelperSQL.Query(strSql.ToString());
            if (ds.Tables[0].Rows.Count > 0)
            {
                LearnSite.Model.ScoreWeightConfig model = new LearnSite.Model.ScoreWeightConfig();
                if (ds.Tables[0].Rows[0]["SCid"].ToString() != "")
                {
                    model.SCid = int.Parse(ds.Tables[0].Rows[0]["SCid"].ToString());
                }
                model.SCname = ds.Tables[0].Rows[0]["SCname"].ToString();
                if (ds.Tables[0].Rows[0]["AttitudeWeight"].ToString() != "")
                {
                    model.AttitudeWeight = decimal.Parse(ds.Tables[0].Rows[0]["AttitudeWeight"].ToString());
                }
                if (ds.Tables[0].Rows[0]["WorkWeight"].ToString() != "")
                {
                    model.WorkWeight = decimal.Parse(ds.Tables[0].Rows[0]["WorkWeight"].ToString());
                }
                if (ds.Tables[0].Rows[0]["ExamWeight"].ToString() != "")
                {
                    model.ExamWeight = decimal.Parse(ds.Tables[0].Rows[0]["ExamWeight"].ToString());
                }
                if (ds.Tables[0].Rows[0]["SignInWeight"].ToString() != "")
                {
                    model.SignInWeight = decimal.Parse(ds.Tables[0].Rows[0]["SignInWeight"].ToString());
                }
                model.CalculateType = ds.Tables[0].Rows[0]["CalculateType"].ToString();
                if (ds.Tables[0].Rows[0]["SCreatetime"].ToString() != "")
                {
                    model.SCreatetime = DateTime.Parse(ds.Tables[0].Rows[0]["SCreatetime"].ToString());
                }
                if (ds.Tables[0].Rows[0]["SUpdatetime"].ToString() != "")
                {
                    model.SUpdatetime = DateTime.Parse(ds.Tables[0].Rows[0]["SUpdatetime"].ToString());
                }
                return model;
            }
            else
            {
                return null;
            }
        }

        public DataSet GetList(string strWhere)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select SCid,SCname,AttitudeWeight,WorkWeight,ExamWeight,SignInWeight,SCreatetime,SUpdatetime ");
            strSql.Append(" FROM ScoreConfig ");
            if (strWhere.Trim() != "")
            {
                strSql.Append(" where " + strWhere);
            }
            return DbHelperSQL.Query(strSql.ToString());
        }

        public int GetRecordCount(string strWhere)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) FROM ScoreConfig ");
            if (strWhere.Trim() != "")
            {
                strSql.Append(" where " + strWhere);
            }
            object obj = DbHelperSQL.GetSingle(strSql.ToString());
            if (obj == null)
            {
                return 0;
            }
            else
            {
                return Convert.ToInt32(obj);
            }
        }

        public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("SELECT * FROM ( ");
            strSql.Append(" SELECT ROW_NUMBER() OVER (");
            if (!string.IsNullOrEmpty(orderby.Trim()))
            {
                strSql.Append("order by T." + orderby);
            }
            else
            {
                strSql.Append("order by T.SCid desc");
            }
            strSql.Append(")AS Row, T.*  from ScoreConfig T ");
            if (!string.IsNullOrEmpty(strWhere.Trim()))
            {
                strSql.Append(" WHERE " + strWhere);
            }
            strSql.Append(" ) TT");
            strSql.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
            return DbHelperSQL.Query(strSql.ToString());
        }
    }
}