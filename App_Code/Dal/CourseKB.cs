using System;
using System.Data;
using System.Text;
using System.Data.SqlClient;
using LearnSite.DBUtility;

namespace LearnSite.DAL
{
    /// <summary>
    /// 数据访问类:CourseKB（学案-知识库绑定）
    /// </summary>
    public partial class CourseKB
    {
        public CourseKB()
        {}

        #region  Method

        public int Add(LearnSite.Model.CourseKB model)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("insert into CourseKB(");
            strSql.Append("Cid,KbPath,CreateTime)");
            strSql.Append(" values (");
            strSql.Append("@Cid,@KbPath,@CreateTime)");
            strSql.Append(";select @@IDENTITY");
            SqlParameter[] parameters = {
                    new SqlParameter("@Cid", SqlDbType.Int, 4),
                    new SqlParameter("@KbPath", SqlDbType.NVarChar, 255),
                    new SqlParameter("@CreateTime", SqlDbType.DateTime)};
            parameters[0].Value = model.Cid;
            parameters[1].Value = model.KbPath ?? "";
            parameters[2].Value = model.CreateTime == DateTime.MinValue ? DateTime.Now : model.CreateTime;

            object obj = DbHelperSQL.GetSingle(strSql.ToString(), parameters);
            if (obj == null)
                return 0;
            else
                return Convert.ToInt32(obj);
        }

        public bool Update(LearnSite.Model.CourseKB model)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update CourseKB set ");
            strSql.Append("Cid=@Cid,");
            strSql.Append("KbPath=@KbPath,");
            strSql.Append("CreateTime=@CreateTime");
            strSql.Append(" where Id=@Id");
            SqlParameter[] parameters = {
                    new SqlParameter("@Cid", SqlDbType.Int, 4),
                    new SqlParameter("@KbPath", SqlDbType.NVarChar, 255),
                    new SqlParameter("@CreateTime", SqlDbType.DateTime),
                    new SqlParameter("@Id", SqlDbType.Int, 4)};
            parameters[0].Value = model.Cid;
            parameters[1].Value = model.KbPath ?? "";
            parameters[2].Value = model.CreateTime == DateTime.MinValue ? DateTime.Now : model.CreateTime;
            parameters[3].Value = model.Id;

            int rows = DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
            return rows > 0;
        }

        public bool Delete(int Id)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("delete from CourseKB ");
            strSql.Append(" where Id=@Id");
            SqlParameter[] parameters = {
                    new SqlParameter("@Id", SqlDbType.Int, 4)
            };
            parameters[0].Value = Id;

            int rows = DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
            return rows > 0;
        }

        /// <summary>
        /// 删除指定学案的知识库绑定
        /// </summary>
        public bool DeleteByCid(int Cid)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("delete from CourseKB ");
            strSql.Append(" where Cid=@Cid");
            SqlParameter[] parameters = {
                    new SqlParameter("@Cid", SqlDbType.Int, 4)
            };
            parameters[0].Value = Cid;

            int rows = DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
            return rows > 0;
        }

        public LearnSite.Model.CourseKB GetModel(int Id)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select top 1 Id,Cid,KbPath,CreateTime from CourseKB ");
            strSql.Append(" where Id=@Id");
            SqlParameter[] parameters = {
                    new SqlParameter("@Id", SqlDbType.Int, 4)
            };
            parameters[0].Value = Id;

            DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters);
            if (ds.Tables[0].Rows.Count > 0)
                return DataRowToModel(ds.Tables[0].Rows[0]);
            else
                return null;
        }

        /// <summary>
        /// 按学案ID查询绑定
        /// </summary>
        public LearnSite.Model.CourseKB GetModelByCid(int Cid)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select top 1 Id,Cid,KbPath,CreateTime from CourseKB ");
            strSql.Append(" where Cid=@Cid");
            SqlParameter[] parameters = {
                    new SqlParameter("@Cid", SqlDbType.Int, 4)
            };
            parameters[0].Value = Cid;

            DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters);
            if (ds.Tables[0].Rows.Count > 0)
                return DataRowToModel(ds.Tables[0].Rows[0]);
            else
                return null;
        }

        public LearnSite.Model.CourseKB DataRowToModel(DataRow row)
        {
            LearnSite.Model.CourseKB model = new LearnSite.Model.CourseKB();
            if (row != null)
            {
                if (row["Id"] != null && row["Id"].ToString() != "")
                    model.Id = int.Parse(row["Id"].ToString());
                if (row["Cid"] != null && row["Cid"].ToString() != "")
                    model.Cid = int.Parse(row["Cid"].ToString());
                if (row["KbPath"] != null)
                    model.KbPath = row["KbPath"].ToString();
                if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
                {
                    DateTime tmp;
                    if (DateTime.TryParse(row["CreateTime"].ToString(), out tmp))
                        model.CreateTime = tmp;
                }
            }
            return model;
        }

        public DataSet GetList(string strWhere)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select Id,Cid,KbPath,CreateTime ");
            strSql.Append(" FROM CourseKB ");
            if (!string.IsNullOrEmpty(strWhere))
                strSql.Append(" where " + strWhere);
            strSql.Append(" order by Id desc ");
            return DbHelperSQL.Query(strSql.ToString());
        }

        #endregion  Method
    }
}
