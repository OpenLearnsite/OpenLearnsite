using System;
using System.Data;
using System.Text;
using System.Data.SqlClient;
using LearnSite.DBUtility;

namespace LearnSite.DAL
{
    /// <summary>
    /// 数据访问类:QfTask（数据收集表任务）
    /// </summary>
    public partial class QfTask
    {
        public QfTask()
        {}

        #region  Method

        public int Add(LearnSite.Model.QfTask model)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("insert into QfTask(");
            strSql.Append("Qtitle,Qcid,Qschema,Qowner,Qpublish,Qdate,Qaswork,Qfull,Qcollab,Qallowedit)");
            strSql.Append(" values (");
            strSql.Append("@Qtitle,@Qcid,@Qschema,@Qowner,@Qpublish,@Qdate,@Qaswork,@Qfull,@Qcollab,@Qallowedit)");
            strSql.Append(";select @@IDENTITY");
            SqlParameter[] parameters = {
                    new SqlParameter("@Qtitle", SqlDbType.NVarChar, 200),
                    new SqlParameter("@Qcid", SqlDbType.Int, 4),
                    new SqlParameter("@Qschema", SqlDbType.NVarChar, -1),
                    new SqlParameter("@Qowner", SqlDbType.Int, 4),
                    new SqlParameter("@Qpublish", SqlDbType.Int, 4),
                    new SqlParameter("@Qdate", SqlDbType.DateTime),
                    new SqlParameter("@Qaswork", SqlDbType.Bit, 1),
                    new SqlParameter("@Qfull", SqlDbType.Int, 4),
                    new SqlParameter("@Qcollab", SqlDbType.Bit, 1),
                    new SqlParameter("@Qallowedit", SqlDbType.Bit, 1)};
            parameters[0].Value = model.Qtitle ?? "";
            parameters[1].Value = model.Qcid;
            parameters[2].Value = model.Qschema == null ? (object)DBNull.Value : model.Qschema;
            parameters[3].Value = model.Qowner;
            parameters[4].Value = model.Qpublish;
            parameters[5].Value = model.Qdate == DateTime.MinValue ? DateTime.Now : model.Qdate;
            parameters[6].Value = model.Qaswork == 1;      // bit 列：只认 0/1（默认 0 = 不计入评价）
            parameters[7].Value = model.Qfull;
            parameters[8].Value = model.Qcollab == 1;
            parameters[9].Value = model.Qcollab == 1 && model.Qallowedit == 1;

            object obj = DbHelperSQL.GetSingle(strSql.ToString(), parameters);
            if (obj == null)
                return 0;
            else
                return Convert.ToInt32(obj);
        }

        public bool Update(LearnSite.Model.QfTask model)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update QfTask set ");
            strSql.Append("Qtitle=@Qtitle,");
            strSql.Append("Qcid=@Qcid,");
            strSql.Append("Qschema=@Qschema,");
            strSql.Append("Qpublish=@Qpublish,");
            strSql.Append("Qaswork=@Qaswork,");
            strSql.Append("Qfull=@Qfull,");
            strSql.Append("Qcollab=@Qcollab,");
            strSql.Append("Qallowedit=@Qallowedit");
            strSql.Append(" where Qid=@Qid");
            SqlParameter[] parameters = {
                    new SqlParameter("@Qtitle", SqlDbType.NVarChar, 200),
                    new SqlParameter("@Qcid", SqlDbType.Int, 4),
                    new SqlParameter("@Qschema", SqlDbType.NVarChar, -1),
                    new SqlParameter("@Qpublish", SqlDbType.Int, 4),
                    new SqlParameter("@Qaswork", SqlDbType.Bit, 1),
                    new SqlParameter("@Qfull", SqlDbType.Int, 4),
                    new SqlParameter("@Qcollab", SqlDbType.Bit, 1),
                    new SqlParameter("@Qallowedit", SqlDbType.Bit, 1),
                    new SqlParameter("@Qid", SqlDbType.Int, 4)};
            parameters[0].Value = model.Qtitle ?? "";
            parameters[1].Value = model.Qcid;
            parameters[2].Value = model.Qschema == null ? (object)DBNull.Value : model.Qschema;
            parameters[3].Value = model.Qpublish;
            parameters[4].Value = model.Qaswork == 1;
            parameters[5].Value = model.Qfull;
            parameters[6].Value = model.Qcollab == 1;
            parameters[7].Value = model.Qcollab == 1 && model.Qallowedit == 1;
            parameters[8].Value = model.Qid;

            int rows = DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
            return rows > 0;
        }

        /// <summary>
        /// 删除收集表（不级联删除 QfData，由 Bll 层按需调用 QfData.ClearByQid）
        /// </summary>
        public bool Delete(int Qid)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("delete from QfTask ");
            strSql.Append(" where Qid=@Qid");
            SqlParameter[] parameters = {
                    new SqlParameter("@Qid", SqlDbType.Int, 4)
            };
            parameters[0].Value = Qid;

            int rows = DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
            return rows > 0;
        }

        public LearnSite.Model.QfTask GetModel(int Qid)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select top 1 Qid,Qtitle,Qcid,Qschema,Qowner,Qpublish,Qdate,Qaswork,Qfull,Qcollab,Qallowedit from QfTask ");
            // Qcollab 由升级脚本 20-qf-group-collab.sql 添加；Qallowedit 由 21-qf-collab-allow-edit.sql 添加
            strSql.Append(" where Qid=@Qid");
            SqlParameter[] parameters = {
                    new SqlParameter("@Qid", SqlDbType.Int, 4)
            };
            parameters[0].Value = Qid;

            DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters);
            if (ds.Tables[0].Rows.Count > 0)
                return DataRowToModel(ds.Tables[0].Rows[0]);
            else
                return null;
        }

        /// <summary>
        /// 按学案列出收集表（学案编辑页用）
        /// </summary>
        public DataSet GetListByCid(int Qcid)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select Qid,Qtitle,Qcid,Qschema,Qowner,Qpublish,Qdate,Qaswork,Qfull,Qcollab,Qallowedit from QfTask ");
            strSql.Append(" where Qcid=@Qcid order by Qid desc");
            SqlParameter[] parameters = {
                    new SqlParameter("@Qcid", SqlDbType.Int, 4)
            };
            parameters[0].Value = Qcid;

            return DbHelperSQL.Query(strSql.ToString(), parameters);
        }

        /// <summary>
        /// 已有收集表的学案编号（teacher/course.aspx 学案列表用它判断「数据收集表」按钮要不要置灰）。
        /// 不按创建老师过滤：收集表管理页 ?cid= 列出的是该学案下所有收集表。
        /// </summary>
        public DataSet GetBoundCourseIds()
        {
            return DbHelperSQL.Query("select distinct Qcid from QfTask where Qcid>0");
        }

        /// <summary>
        /// 按「教师 + 年级 + 学期」列出收集表：收集表本身没有年级/学期，
        /// 由它绑定的学案推导（QfTask.Qcid → Courses.Cobj / Courses.Cterm）；
        /// 未绑定学案的收集表（Qcid=0）没有年级/学期，任何筛选下都一并列出。
        /// </summary>
        public DataSet GetListByGradeTerm(int Qowner, int Cobj, int Cterm)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select t.Qid,t.Qtitle,t.Qcid,t.Qschema,t.Qowner,t.Qpublish,t.Qdate,t.Qaswork,t.Qfull,t.Qcollab,t.Qallowedit,");
            strSql.Append(" isnull(c.Ctitle,'') as Ctitle,c.Cobj,c.Cterm");
            strSql.Append(" from QfTask t left join Courses c on t.Qcid=c.Cid");
            strSql.Append(" where t.Qowner=@Qowner and (t.Qcid=0 or (c.Cobj=@Cobj and c.Cterm=@Cterm))");
            strSql.Append(" order by t.Qid desc");
            SqlParameter[] parameters = {
                    new SqlParameter("@Qowner", SqlDbType.Int, 4),
                    new SqlParameter("@Cobj", SqlDbType.Int, 4),
                    new SqlParameter("@Cterm", SqlDbType.Int, 4)
            };
            parameters[0].Value = Qowner;
            parameters[1].Value = Cobj;
            parameters[2].Value = Cterm;

            return DbHelperSQL.Query(strSql.ToString(), parameters);
        }

        /// <summary>
        /// 按创建老师列出收集表（独立使用的收集表 Qcid=0 也在这里）
        /// </summary>
        public DataSet GetListByOwner(int Qowner)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select Qid,Qtitle,Qcid,Qschema,Qowner,Qpublish,Qdate,Qaswork,Qfull,Qcollab,Qallowedit from QfTask ");
            strSql.Append(" where Qowner=@Qowner order by Qid desc");
            SqlParameter[] parameters = {
                    new SqlParameter("@Qowner", SqlDbType.Int, 4)
            };
            parameters[0].Value = Qowner;

            return DbHelperSQL.Query(strSql.ToString(), parameters);
        }

        /// <summary>
        /// 判断收集表是否属于该老师（越权校验用）
        /// </summary>
        public bool Exists(int Qid, int Qowner)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) from QfTask where Qid=@Qid and Qowner=@Qowner");
            SqlParameter[] parameters = {
                    new SqlParameter("@Qid", SqlDbType.Int, 4),
                    new SqlParameter("@Qowner", SqlDbType.Int, 4)
            };
            parameters[0].Value = Qid;
            parameters[1].Value = Qowner;

            object obj = DbHelperSQL.GetSingle(strSql.ToString(), parameters);
            if (obj == null)
                return false;
            return Convert.ToInt32(obj) > 0;
        }

        public LearnSite.Model.QfTask DataRowToModel(DataRow row)
        {
            LearnSite.Model.QfTask model = new LearnSite.Model.QfTask();
            if (row != null)
            {
                if (row["Qid"] != null && row["Qid"].ToString() != "")
                    model.Qid = int.Parse(row["Qid"].ToString());
                if (row["Qtitle"] != null)
                    model.Qtitle = row["Qtitle"].ToString();
                if (row["Qcid"] != null && row["Qcid"].ToString() != "")
                    model.Qcid = int.Parse(row["Qcid"].ToString());
                if (row["Qschema"] != null)
                    model.Qschema = row["Qschema"].ToString();
                if (row["Qowner"] != null && row["Qowner"].ToString() != "")
                    model.Qowner = int.Parse(row["Qowner"].ToString());
                if (row["Qpublish"] != null && row["Qpublish"].ToString() != "")
                    model.Qpublish = int.Parse(row["Qpublish"].ToString());
                model.Qaswork = ToBit(row, "Qaswork");
                model.Qcollab = ToBit(row, "Qcollab");
                model.Qallowedit = ToBit(row, "Qallowedit");
                if (row["Qfull"] != null && row["Qfull"].ToString() != "")
                    model.Qfull = int.Parse(row["Qfull"].ToString());
                if (row["Qdate"] != null && row["Qdate"].ToString() != "")
                {
                    DateTime tmp;
                    if (DateTime.TryParse(row["Qdate"].ToString(), out tmp))
                        model.Qdate = tmp;
                }
            }
            return model;
        }

        /// <summary>
        /// 读 bit 列的容错写法（0/1）。
        /// ⚠️ 千万别写成 int.Parse(row[col].ToString())：bit 列装箱成 System.Boolean，
        ///    ToString() 得到 "True"/"False"，int.Parse **抛 FormatException**。
        ///    也别写成 ToString()=="1"：DataRow 给的都是 "True"，恒为 false。
        ///    正解：两者都认（全库 150+ 处都是这么写的）。
        /// </summary>
        private static int ToBit(DataRow row, string column)
        {
            if (row == null || !row.Table.Columns.Contains(column))
                return 0;
            object v = row[column];
            if (v == null || v == DBNull.Value)
                return 0;
            string s = v.ToString().Trim();
            if (s.Length == 0)
                return 0;
            if (s == "1" || s.Equals("true", StringComparison.OrdinalIgnoreCase))
                return 1;
            int n;
            if (int.TryParse(s, out n))
                return n == 1 ? 1 : 0;
            return 0;
        }

        #endregion  Method
    }
}