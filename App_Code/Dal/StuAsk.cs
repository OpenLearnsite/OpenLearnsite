using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using LearnSite.DBUtility;

namespace LearnSite.DAL
{
    /// <summary>
    /// 数据访问类:StuAsk（学案「我有问题」学生提问与教师回复）
    /// </summary>
    public partial class StuAsk
    {
        public StuAsk()
        {
        }

        #region  Method

        /// <summary>
        /// 新增一条学生提问，返回新记录ID（失败返回0）
        /// </summary>
        public int Add(LearnSite.Model.StuAsk model)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("insert into StuAsk(");
            strSql.Append("Sqcid,Sqsid,Sqsnum,Sqsname,Sqgrade,Sqclass,Sqcontent,Sqtime)");
            strSql.Append(" values (");
            strSql.Append("@Sqcid,@Sqsid,@Sqsnum,@Sqsname,@Sqgrade,@Sqclass,@Sqcontent,@Sqtime)");
            strSql.Append(";select @@IDENTITY");
            SqlParameter[] parameters = {
                    new SqlParameter("@Sqcid", SqlDbType.Int, 4),
                    new SqlParameter("@Sqsid", SqlDbType.Int, 4),
                    new SqlParameter("@Sqsnum", SqlDbType.NVarChar, 50),
                    new SqlParameter("@Sqsname", SqlDbType.NVarChar, 50),
                    new SqlParameter("@Sqgrade", SqlDbType.Int, 4),
                    new SqlParameter("@Sqclass", SqlDbType.Int, 4),
                    new SqlParameter("@Sqcontent", SqlDbType.NVarChar, 1000),
                    new SqlParameter("@Sqtime", SqlDbType.DateTime)};
            parameters[0].Value = model.Sqcid;
            parameters[1].Value = model.Sqsid;
            parameters[2].Value = model.Sqsnum ?? "";
            parameters[3].Value = model.Sqsname ?? "";
            parameters[4].Value = model.Sqgrade;
            parameters[5].Value = model.Sqclass;
            parameters[6].Value = model.Sqcontent ?? "";
            parameters[7].Value = model.Sqtime == DateTime.MinValue ? DateTime.Now : model.Sqtime;

            object obj = DbHelperSQL.GetSingle(strSql.ToString(), parameters);
            if (obj == null)
                return 0;
            return Convert.ToInt32(obj);
        }

        /// <summary>
        /// 教师回复某条提问（同时记录回复教师与回复时间）
        /// </summary>
        public bool Reply(int Sqid, int Sqhid, string Sqhname, string Sqreply)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update StuAsk set ");
            strSql.Append("Sqreply=@Sqreply,Sqreplytime=@Sqreplytime,Sqhid=@Sqhid,Sqhname=@Sqhname ");
            strSql.Append("where Sqid=@Sqid");
            SqlParameter[] parameters = {
                    new SqlParameter("@Sqreply", SqlDbType.NVarChar, 1000),
                    new SqlParameter("@Sqreplytime", SqlDbType.DateTime),
                    new SqlParameter("@Sqhid", SqlDbType.Int, 4),
                    new SqlParameter("@Sqhname", SqlDbType.NVarChar, 50),
                    new SqlParameter("@Sqid", SqlDbType.Int, 4)};
            parameters[0].Value = Sqreply ?? "";
            parameters[1].Value = DateTime.Now;
            parameters[2].Value = Sqhid;
            parameters[3].Value = Sqhname ?? "";
            parameters[4].Value = Sqid;

            int rows = DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
            return rows > 0;
        }

        /// <summary>
        /// 取某学案、某班（年级+班级）的全部提问：未回复的排前面，再按提问时间倒序
        /// </summary>
        public DataSet GetListByClass(int Sqcid, int Sqgrade, int Sqclass)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select Sqid,Sqcid,Sqsid,Sqsnum,Sqsname,Sqgrade,Sqclass,Sqcontent,Sqtime,Sqreply,Sqreplytime,Sqhid,Sqhname ");
            strSql.Append(" from StuAsk where Sqcid=@Sqcid and Sqgrade=@Sqgrade and Sqclass=@Sqclass");
            strSql.Append(" order by case when Sqreply is null or Sqreply='' then 0 else 1 end asc,Sqtime desc,Sqid desc");
            SqlParameter[] parameters = {
                    new SqlParameter("@Sqcid", SqlDbType.Int, 4),
                    new SqlParameter("@Sqgrade", SqlDbType.Int, 4),
                    new SqlParameter("@Sqclass", SqlDbType.Int, 4)};
            parameters[0].Value = Sqcid;
            parameters[1].Value = Sqgrade;
            parameters[2].Value = Sqclass;

            return DbHelperSQL.Query(strSql.ToString(), parameters);
        }

        /// <summary>
        /// 取某学生在本学案的提问（学生端「我有问题」查看回复用），按提问时间倒序
        /// </summary>
        public DataSet GetListByStudent(int Sqcid, int Sqsid)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select Sqid,Sqcid,Sqsid,Sqcontent,Sqtime,Sqreply,Sqreplytime,Sqhname ");
            strSql.Append(" from StuAsk where Sqcid=@Sqcid and Sqsid=@Sqsid");
            strSql.Append(" order by Sqtime desc,Sqid desc");
            SqlParameter[] parameters = {
                    new SqlParameter("@Sqcid", SqlDbType.Int, 4),
                    new SqlParameter("@Sqsid", SqlDbType.Int, 4)};
            parameters[0].Value = Sqcid;
            parameters[1].Value = Sqsid;

            return DbHelperSQL.Query(strSql.ToString(), parameters);
        }

        /// <summary>
        /// 某学案某班中尚未回复的提问条数
        /// </summary>
        public int CountUnanswered(int Sqcid, int Sqgrade, int Sqclass)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) from StuAsk ");
            strSql.Append(" where Sqcid=@Sqcid and Sqgrade=@Sqgrade and Sqclass=@Sqclass");
            strSql.Append(" and (Sqreply is null or Sqreply='')");
            SqlParameter[] parameters = {
                    new SqlParameter("@Sqcid", SqlDbType.Int, 4),
                    new SqlParameter("@Sqgrade", SqlDbType.Int, 4),
                    new SqlParameter("@Sqclass", SqlDbType.Int, 4)};
            parameters[0].Value = Sqcid;
            parameters[1].Value = Sqgrade;
            parameters[2].Value = Sqclass;

            object obj = DbHelperSQL.GetSingle(strSql.ToString(), parameters);
            if (obj == null)
                return 0;
            return Convert.ToInt32(obj);
        }

        #endregion  Method
    }
}
