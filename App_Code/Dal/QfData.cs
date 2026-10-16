using System;
using System.Data;
using System.Text;
using System.Data.SqlClient;
using LearnSite.DBUtility;

namespace LearnSite.DAL
{
    /// <summary>
    /// 数据访问类:QfData（收集数据）
    /// </summary>
    public partial class QfData
    {
        public QfData()
        {}

        #region  Method

        /// <summary>
        /// 写入学生提交：同一收集表同一学生已存在则更新（返回 true），不存在则新增（返回 false）。
        /// 并发唯一冲突由 UQ_QfData_QidDsid 约束兜底。
        /// </summary>
        public bool Upsert(LearnSite.Model.QfData model, out int did)
        {
            did = 0;

            StringBuilder up = new StringBuilder();
            up.Append("update QfData set ");
            up.Append("Dsnum=@Dsnum,Dsname=@Dsname,Dgrade=@Dgrade,Dclass=@Dclass,Dgroup=@Dgroup,");
            up.Append("Ddata=@Ddata,Dtime=@Dtime,Dip=@Dip ");
            up.Append("where Qid=@Qid and Dsid=@Dsid");
            SqlParameter[] upParams = {
                    new SqlParameter("@Dsnum", SqlDbType.NVarChar, 50),
                    new SqlParameter("@Dsname", SqlDbType.NVarChar, 50),
                    new SqlParameter("@Dgrade", SqlDbType.Int, 4),
                    new SqlParameter("@Dclass", SqlDbType.Int, 4),
                    new SqlParameter("@Dgroup", SqlDbType.Int, 4),
                    new SqlParameter("@Ddata", SqlDbType.NVarChar, -1),
                    new SqlParameter("@Dtime", SqlDbType.DateTime),
                    new SqlParameter("@Dip", SqlDbType.NVarChar, 50),
                    new SqlParameter("@Qid", SqlDbType.Int, 4),
                    new SqlParameter("@Dsid", SqlDbType.Int, 4)};
            upParams[0].Value = model.Dsnum ?? "";
            upParams[1].Value = model.Dsname ?? "";
            upParams[2].Value = model.Dgrade;
            upParams[3].Value = model.Dclass;
            upParams[4].Value = model.Dgroup;
            upParams[5].Value = model.Ddata ?? "";
            upParams[6].Value = model.Dtime == DateTime.MinValue ? DateTime.Now : model.Dtime;
            upParams[7].Value = model.Dip ?? "";
            upParams[8].Value = model.Qid;
            upParams[9].Value = model.Dsid;

            int upRows = DbHelperSQL.ExecuteSql(up.ToString(), upParams);
            if (upRows > 0)
            {
                LearnSite.Model.QfData exist = GetModelByQidSid(model.Qid, model.Dsid);
                if (exist != null)
                    did = exist.Did;
                return true;
            }

            StringBuilder ins = new StringBuilder();
            ins.Append("insert into QfData(");
            // Dscore 显式写 -1（未打分）：不能依赖列默认值，历史库里这一列曾是 default 0，
            // 而 0 现在等于 F，会让新提交一进来就显示成 F 分。
            ins.Append("Qid,Dsid,Dsnum,Dsname,Dgrade,Dclass,Dgroup,Ddata,Dtime,Dip,Dscore)");
            ins.Append(" values (");
            ins.Append("@Qid,@Dsid,@Dsnum,@Dsname,@Dgrade,@Dclass,@Dgroup,@Ddata,@Dtime,@Dip,-1)");
            ins.Append(";select @@IDENTITY");
            SqlParameter[] insParams = {
                    new SqlParameter("@Qid", SqlDbType.Int, 4),
                    new SqlParameter("@Dsid", SqlDbType.Int, 4),
                    new SqlParameter("@Dsnum", SqlDbType.NVarChar, 50),
                    new SqlParameter("@Dsname", SqlDbType.NVarChar, 50),
                    new SqlParameter("@Dgrade", SqlDbType.Int, 4),
                    new SqlParameter("@Dclass", SqlDbType.Int, 4),
                    new SqlParameter("@Dgroup", SqlDbType.Int, 4),
                    new SqlParameter("@Ddata", SqlDbType.NVarChar, -1),
                    new SqlParameter("@Dtime", SqlDbType.DateTime),
                    new SqlParameter("@Dip", SqlDbType.NVarChar, 50)};
            insParams[0].Value = model.Qid;
            insParams[1].Value = model.Dsid;
            insParams[2].Value = model.Dsnum ?? "";
            insParams[3].Value = model.Dsname ?? "";
            insParams[4].Value = model.Dgrade;
            insParams[5].Value = model.Dclass;
            insParams[6].Value = model.Dgroup;
            insParams[7].Value = model.Ddata ?? "";
            insParams[8].Value = model.Dtime == DateTime.MinValue ? DateTime.Now : model.Dtime;
            insParams[9].Value = model.Dip ?? "";

            try
            {
                object obj = DbHelperSQL.GetSingle(ins.ToString(), insParams);
                if (obj == null)
                    return false;
                did = Convert.ToInt32(obj);
                return false;
            }
            catch
            {
                // 并发插入冲突：说明另一事务已写入，改按更新处理一次
                int again = DbHelperSQL.ExecuteSql(up.ToString(), upParams);
                if (again > 0)
                {
                    LearnSite.Model.QfData exist = GetModelByQidSid(model.Qid, model.Dsid);
                    if (exist != null)
                        did = exist.Did;
                    return true;
                }
                return false;
            }
        }

        /// <summary>
        /// 取某学生在本收集表的提交（回填用）
        /// </summary>
        public LearnSite.Model.QfData GetModelByQidSid(int Qid, int Dsid)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select top 1 Did,Qid,Dsid,Dsnum,Dsname,Dgrade,Dclass,Dgroup,Ddata,Dtime,Dip,Dscore from QfData ");
            strSql.Append(" where Qid=@Qid and Dsid=@Dsid");
            SqlParameter[] parameters = {
                    new SqlParameter("@Qid", SqlDbType.Int, 4),
                    new SqlParameter("@Dsid", SqlDbType.Int, 4)
            };
            parameters[0].Value = Qid;
            parameters[1].Value = Dsid;

            DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters);
            if (ds.Tables[0].Rows.Count > 0)
                return DataRowToModel(ds.Tables[0].Rows[0]);
            else
                return null;
        }

        /// <summary>
        /// 取某收集表的全部提交（可按年级班级过滤，grade/class 为 0 表示不过滤）
        /// </summary>
        public DataSet GetListByQid(int Qid, int grade, int classNum)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select Did,Qid,Dsid,Dsnum,Dsname,Dgrade,Dclass,Dgroup,Ddata,Dtime,Dip,Dscore from QfData ");
            strSql.Append(" where Qid=@Qid");
            if (grade > 0)
                strSql.Append(" and Dgrade=@Dgrade");
            if (classNum > 0)
                strSql.Append(" and Dclass=@Dclass");
            strSql.Append(" order by Dclass asc,Dgroup asc,Dsnum asc");

            SqlParameter[] parameters = {
                    new SqlParameter("@Qid", SqlDbType.Int, 4),
                    new SqlParameter("@Dgrade", SqlDbType.Int, 4),
                    new SqlParameter("@Dclass", SqlDbType.Int, 4)};
            parameters[0].Value = Qid;
            parameters[1].Value = grade;
            parameters[2].Value = classNum;

            return DbHelperSQL.Query(strSql.ToString(), parameters);
        }

        /// <summary>
        /// 取某收集表最新的 N 条提交（按提交时间倒序，同一时间再按 Did 倒序）
        /// </summary>
        public DataSet GetLatestByQid(int Qid, int top)
        {
            if (top <= 0)
                top = 3;

            StringBuilder strSql = new StringBuilder();
            strSql.Append("select top ").Append(top)
                  .Append(" Did,Qid,Dsid,Dsnum,Dsname,Dgrade,Dclass,Dgroup,Ddata,Dtime,Dip,Dscore from QfData ");
            strSql.Append(" where Qid=@Qid order by Dtime desc,Did desc");
            SqlParameter[] parameters = {
                    new SqlParameter("@Qid", SqlDbType.Int, 4)};
            parameters[0].Value = Qid;

            return DbHelperSQL.Query(strSql.ToString(), parameters);
        }

        public int CountByQid(int Qid)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) from QfData where Qid=@Qid");
            SqlParameter[] parameters = {
                    new SqlParameter("@Qid", SqlDbType.Int, 4)
            };
            parameters[0].Value = Qid;

            object obj = DbHelperSQL.GetSingle(strSql.ToString(), parameters);
            if (obj == null)
                return 0;
            return Convert.ToInt32(obj);
        }

        /// <summary>某收集表里已打数据分（Dscore 不为 -1）的提交条数</summary>
        public int CountScoredByQid(int Qid)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) from QfData where Qid=@Qid and Dscore>=0");
            SqlParameter[] parameters = {
                    new SqlParameter("@Qid", SqlDbType.Int, 4)
            };
            parameters[0].Value = Qid;

            object obj = DbHelperSQL.GetSingle(strSql.ToString(), parameters);
            if (obj == null)
                return 0;
            return Convert.ToInt32(obj);
        }

        public bool Delete(int Did)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("delete from QfData ");
            strSql.Append(" where Did=@Did");
            SqlParameter[] parameters = {
                    new SqlParameter("@Did", SqlDbType.Int, 4)
            };
            parameters[0].Value = Did;

            int rows = DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
            return rows > 0;
        }

        /// <summary>
        /// 只更新某条提交的数据内容（Ddata），供教师在管理页行内修正
        /// </summary>
        public bool UpdateDdata(int Did, string Ddata)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update QfData set Ddata=@Ddata ");
            strSql.Append(" where Did=@Did");
            SqlParameter[] parameters = {
                    new SqlParameter("@Ddata", SqlDbType.NVarChar, -1),
                    new SqlParameter("@Did", SqlDbType.Int, 4)};
            parameters[0].Value = Ddata ?? "";
            parameters[1].Value = Did;

            int rows = DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
            return rows > 0;
        }

        /// <summary>
        /// 只更新某条提交的数据分（Dscore），供老师在详细收集页打分
        /// </summary>
        public bool UpdateScore(int Did, int Dscore)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update QfData set Dscore=@Dscore ");
            strSql.Append(" where Did=@Did");
            SqlParameter[] parameters = {
                    new SqlParameter("@Dscore", SqlDbType.Int, 4),
                    new SqlParameter("@Did", SqlDbType.Int, 4)};
            parameters[0].Value = Dscore;
            parameters[1].Value = Did;

            int rows = DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
            return rows > 0;
        }

        /// <summary>
        /// 清空某收集表的全部提交
        /// </summary>
        public bool ClearByQid(int Qid)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("delete from QfData ");
            strSql.Append(" where Qid=@Qid");
            SqlParameter[] parameters = {
                    new SqlParameter("@Qid", SqlDbType.Int, 4)
            };
            parameters[0].Value = Qid;

            DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
            return true;
        }

        public LearnSite.Model.QfData DataRowToModel(DataRow row)
        {
            LearnSite.Model.QfData model = new LearnSite.Model.QfData();
            if (row != null)
            {
                if (row["Did"] != null && row["Did"].ToString() != "")
                    model.Did = int.Parse(row["Did"].ToString());
                if (row["Qid"] != null && row["Qid"].ToString() != "")
                    model.Qid = int.Parse(row["Qid"].ToString());
                if (row["Dsid"] != null && row["Dsid"].ToString() != "")
                    model.Dsid = int.Parse(row["Dsid"].ToString());
                if (row["Dsnum"] != null)
                    model.Dsnum = row["Dsnum"].ToString();
                if (row["Dsname"] != null)
                    model.Dsname = row["Dsname"].ToString();
                if (row["Dgrade"] != null && row["Dgrade"].ToString() != "")
                    model.Dgrade = int.Parse(row["Dgrade"].ToString());
                if (row["Dclass"] != null && row["Dclass"].ToString() != "")
                    model.Dclass = int.Parse(row["Dclass"].ToString());
                if (row["Dgroup"] != null && row["Dgroup"].ToString() != "")
                    model.Dgroup = int.Parse(row["Dgroup"].ToString());
                if (row["Ddata"] != null)
                    model.Ddata = row["Ddata"].ToString();
                if (row["Dtime"] != null && row["Dtime"].ToString() != "")
                {
                    DateTime tmp;
                    if (DateTime.TryParse(row["Dtime"].ToString(), out tmp))
                        model.Dtime = tmp;
                }
                if (row["Dip"] != null)
                    model.Dip = row["Dip"].ToString();
                if (row["Dscore"] != null && row["Dscore"].ToString() != "")
                    model.Dscore = int.Parse(row["Dscore"].ToString());
            }
            return model;
        }

        #endregion  Method
    }
}