using System;
using System.Data;
using System.Text;
using System.Web;
using System.Data.SqlClient;
using System.Collections.Generic;
using LearnSite.DBUtility;
namespace LearnSite.DAL
{
    public class Students
    {
        public Students()
        { }

        #region 成员方法

        public void initSztype()
        {
            string mysql = "update Students set Sztype=0 where Sztype is null";
            DbHelperSQL.ExecuteSql(mysql);
        }

        public void updateSztype(int Sztype)
        {
            string mysql = "update Students set Sztype=" + Sztype.ToString() + " where Sztype=0";
            DbHelperSQL.ExecuteSql(mysql);
        }

        public bool isRlogin(string Snum)
        {
            string strSql = "select count(1) from Students,Room where Students.Snum=@Snum and Students.Sgrade=Room.Rgrade and Students.Sclass=Room.Rclass and Room.Rlogin=1";
            SqlParameter[] parameters = {
					new SqlParameter("@Snum", SqlDbType.NVarChar,50)};
            parameters[0].Value = Snum;
            object obj = DbHelperSQL.GetSingle(strSql, parameters);
            return obj != null && int.Parse(obj.ToString()) > 0;
        }

        public void initSwdscore()
        {
            string mysql = "update Students set Swdscore=0 where Swdscore is null";
            DbHelperSQL.ExecuteSql(mysql);
        }

        public void initSchinese()
        {
            string mysql = "update Students set Schinese=0 where Schinese is null";
            DbHelperSQL.ExecuteSql(mysql);
        }

        public void initStxtform()
        {
            string mysql = "update Students set Stxtform=0 where Stxtform is null";
            DbHelperSQL.ExecuteSql(mysql);
        }

        public int GetMaxId()
        {
            return DbHelperSQL.GetMaxID("Sid", "Students");
        }

        public long GetMaxSnum(int Sgrade, int Sclass)
        {
            // Snum 是 nvarchar 列，直接 max(Snum) 得到的是字符串比较结果（如 '9' 会大于 '10'），
            // 这里只取纯数字学号并按数值取最大，保证新学号接在班级最后一个学号之后
            string strSql = "select max(cast(Snum as bigint)) from Students where Sgrade=" + Sgrade
                + " and Sclass=" + Sclass
                + " and Snum is not null and Snum <> '' and Snum not like '%[^0-9]%'";
            object obj = DbHelperSQL.GetSingle(strSql);
            if (obj == null) return 0;
            return long.Parse(obj.ToString());
        }

        public bool ExistsSnum(string Snum)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) from Students");
            strSql.Append(" where Snum=@Snum");
            SqlParameter[] parameters = {
                new SqlParameter("@Snum", SqlDbType.NVarChar,50)
            };
            parameters[0].Value = Snum;
            return DbHelperSQL.Exists(strSql.ToString(), parameters);
        }

        public bool UpdateSnum(int Sid, string newSnum)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update Students set Snum=@newSnum where Sid=@Sid");
            SqlParameter[] parameters = {
                new SqlParameter("@Sid", SqlDbType.Int,4),
                new SqlParameter("@newSnum", SqlDbType.NVarChar,50)
            };
            parameters[0].Value = Sid;
            parameters[1].Value = newSnum;
            return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters) > 0;
        }

        public bool Exists(int Sid)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) from Students");
            strSql.Append(" where Sid=@Sid");
            SqlParameter[] parameters = {
                new SqlParameter("@Sid", SqlDbType.Int,4)
            };
            parameters[0].Value = Sid;
            return DbHelperSQL.Exists(strSql.ToString(), parameters);
        }

        public DataTable SolveAll(int Sgrade, int Sclass, int Nid)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select Snum,Sname from Students where Sgrade=" + Sgrade + " and Sclass=" + Sclass);
            return DbHelperSQL.Query(strSql.ToString()).Tables[0];
        }

        public int Add(LearnSite.Model.Students model)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("insert into Students(");
            strSql.Append("Snum,Syear,Sgrade,Sclass,Sname,Spwd,Sex,Saddress,Sphone,Sparents,Sheadtheacher,Sscore,Squiz,Sattitude,Sape,Swscore,Stscore,Sallscore,Spscore,Sgroup,Sleader,Svote,Sgscore)");
            strSql.Append(" values (");
            strSql.Append("@Snum,@Syear,@Sgrade,@Sclass,@Sname,@Spwd,@Sex,@Saddress,@Sphone,@Sparents,@Sheadtheacher,@Sscore,@Squiz,@Sattitude,@Sape,@Swscore,@Stscore,@Sallscore,@Spscore,@Sgroup,@Sleader,@Svote,@Sgscore)");
            strSql.Append(";select @@IDENTITY");
            SqlParameter[] parameters = {
                new SqlParameter("@Snum", SqlDbType.NVarChar,50),
                new SqlParameter("@Syear", SqlDbType.Int,4),
                new SqlParameter("@Sgrade", SqlDbType.Int,4),
                new SqlParameter("@Sclass", SqlDbType.Int,4),
                new SqlParameter("@Sname", SqlDbType.NVarChar,50),
                new SqlParameter("@Spwd", SqlDbType.NVarChar,50),
                new SqlParameter("@Sex", SqlDbType.NVarChar,2),
                new SqlParameter("@Saddress", SqlDbType.NVarChar,200),
                new SqlParameter("@Sphone", SqlDbType.NVarChar,50),
                new SqlParameter("@Sparents", SqlDbType.NVarChar,100),
                new SqlParameter("@Sheadtheacher", SqlDbType.NVarChar,50),
                new SqlParameter("@Sscore", SqlDbType.Int,4),
                new SqlParameter("@Squiz", SqlDbType.Int,4),
                new SqlParameter("@Sattitude", SqlDbType.Int,4),
                new SqlParameter("@Sape", SqlDbType.NVarChar,10),
                new SqlParameter("@Swscore", SqlDbType.Int,4),
                new SqlParameter("@Stscore", SqlDbType.Int,4),
                new SqlParameter("@Sallscore", SqlDbType.Int,4),
                new SqlParameter("@Spscore", SqlDbType.Int,4),
                new SqlParameter("@Sgroup", SqlDbType.Int,4),
                new SqlParameter("@Sleader", SqlDbType.Bit),
                new SqlParameter("@Svote", SqlDbType.Int,4),
                new SqlParameter("@Sgscore", SqlDbType.Int,4)
            };
            parameters[0].Value = (object)model.Snum ?? DBNull.Value;
            parameters[1].Value = (object)model.Syear ?? DBNull.Value;
            parameters[2].Value = (object)model.Sgrade ?? DBNull.Value;
            parameters[3].Value = (object)model.Sclass ?? DBNull.Value;
            parameters[4].Value = (object)model.Sname ?? DBNull.Value;
            parameters[5].Value = (object)model.Spwd ?? DBNull.Value;
            parameters[6].Value = (object)model.Sex ?? DBNull.Value;
            parameters[7].Value = (object)model.Saddress ?? DBNull.Value;
            parameters[8].Value = (object)model.Sphone ?? DBNull.Value;
            parameters[9].Value = (object)model.Sparents ?? DBNull.Value;
            parameters[10].Value = (object)model.Sheadtheacher ?? DBNull.Value;
            parameters[11].Value = (object)model.Sscore ?? DBNull.Value;
            parameters[12].Value = (object)model.Squiz ?? DBNull.Value;
            parameters[13].Value = (object)model.Sattitude ?? DBNull.Value;
            parameters[14].Value = (object)model.Sape ?? DBNull.Value;
            parameters[15].Value = (object)model.Swscore ?? DBNull.Value;
            parameters[16].Value = (object)model.Stscore ?? DBNull.Value;
            parameters[17].Value = (object)model.Sallscore ?? DBNull.Value;
            parameters[18].Value = (object)model.Spscore ?? DBNull.Value;
            parameters[19].Value = (object)model.Sgroup ?? DBNull.Value;
            parameters[20].Value = (object)model.Sleader ?? DBNull.Value;
            parameters[21].Value = (object)model.Svote ?? DBNull.Value;
            parameters[22].Value = (object)model.Sgscore ?? DBNull.Value;
            object obj = DbHelperSQL.GetSingle(strSql.ToString(), parameters);
            if (obj == null) return 0;
            return int.Parse(obj.ToString());
        }

        public int AddStudent(LearnSite.Model.Students model)
        {
            return Add(model);
        }

        public void UpdateMyClassPwd(int Sgrade, int Sclass, string Spwd)
        {
            string strSql = "update Students set Spwd='" + Spwd + "' where Sgrade=" + Sgrade + " and Sclass=" + Sclass;
            DbHelperSQL.ExecuteSql(strSql);
        }

        public void UpdatePwd(string Snum, string Spwd)
        {
            string strSql = "update Students set Spwd='" + Spwd + "' where Snum='" + Snum + "'";
            DbHelperSQL.ExecuteSql(strSql);
        }

        public void UpdateSidPwd(string Sid, string Spwd)
        {
            string strSql = "update Students set Spwd='" + Spwd + "' where Sid=" + Sid;
            DbHelperSQL.ExecuteSql(strSql);
        }

        public void UpdateSex(string Snum, string Sex)
        {
            string strSql = "update Students set Sex='" + Sex + "' where Snum='" + Snum + "'";
            DbHelperSQL.ExecuteSql(strSql);
        }

        public bool UpdateDivide(int Sgrade, int Sclass, string Sname)
        {
            string strSql = "update Students set Sgrade=" + Sgrade + ",Sclass=" + Sclass + " where Sname='" + Sname + "'";
            return DbHelperSQL.ExecuteSql(strSql) > 0;
        }

        public void Update(LearnSite.Model.Students model)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update Students set ");
            strSql.Append("Snum=@Snum,");
            strSql.Append("Syear=@Syear,");
            strSql.Append("Sgrade=@Sgrade,");
            strSql.Append("Sclass=@Sclass,");
            strSql.Append("Sname=@Sname,");
            strSql.Append("Spwd=@Spwd,");
            strSql.Append("Sex=@Sex,");
            strSql.Append("Saddress=@Saddress,");
            strSql.Append("Sphone=@Sphone,");
            strSql.Append("Sparents=@Sparents,");
            strSql.Append("Sheadtheacher=@Sheadtheacher,");
            strSql.Append("Sscore=@Sscore,");
            strSql.Append("Squiz=@Squiz,");
            strSql.Append("Sattitude=@Sattitude,");
            strSql.Append("Sape=@Sape,");
            strSql.Append("Swscore=@Swscore,");
            strSql.Append("Stscore=@Stscore,");
            strSql.Append("Sallscore=@Sallscore,");
            strSql.Append("Spscore=@Spscore,");
            strSql.Append("Sgroup=@Sgroup,");
            strSql.Append("Sleader=@Sleader,");
            strSql.Append("Svote=@Svote,");
            strSql.Append("Sgscore=@Sgscore");
            strSql.Append(" where Sid=@Sid");
            SqlParameter[] parameters = {
                new SqlParameter("@Sid", SqlDbType.Int,4),
                new SqlParameter("@Snum", SqlDbType.NVarChar,50),
                new SqlParameter("@Syear", SqlDbType.Int,4),
                new SqlParameter("@Sgrade", SqlDbType.Int,4),
                new SqlParameter("@Sclass", SqlDbType.Int,4),
                new SqlParameter("@Sname", SqlDbType.NVarChar,50),
                new SqlParameter("@Spwd", SqlDbType.NVarChar,50),
                new SqlParameter("@Sex", SqlDbType.NVarChar,2),
                new SqlParameter("@Saddress", SqlDbType.NVarChar,200),
                new SqlParameter("@Sphone", SqlDbType.NVarChar,50),
                new SqlParameter("@Sparents", SqlDbType.NVarChar,100),
                new SqlParameter("@Sheadtheacher", SqlDbType.NVarChar,50),
                new SqlParameter("@Sscore", SqlDbType.Int,4),
                new SqlParameter("@Squiz", SqlDbType.Int,4),
                new SqlParameter("@Sattitude", SqlDbType.Int,4),
                new SqlParameter("@Sape", SqlDbType.NVarChar,10),
                new SqlParameter("@Swscore", SqlDbType.Int,4),
                new SqlParameter("@Stscore", SqlDbType.Int,4),
                new SqlParameter("@Sallscore", SqlDbType.Int,4),
                new SqlParameter("@Spscore", SqlDbType.Int,4),
                new SqlParameter("@Sgroup", SqlDbType.Int,4),
                new SqlParameter("@Sleader", SqlDbType.Bit),
                new SqlParameter("@Svote", SqlDbType.Int,4),
                new SqlParameter("@Sgscore", SqlDbType.Int,4)
            };
            parameters[0].Value = (object)model.Sid ?? DBNull.Value;
            parameters[1].Value = (object)model.Snum ?? DBNull.Value;
            parameters[2].Value = (object)model.Syear ?? DBNull.Value;
            parameters[3].Value = (object)model.Sgrade ?? DBNull.Value;
            parameters[4].Value = (object)model.Sclass ?? DBNull.Value;
            parameters[5].Value = (object)model.Sname ?? DBNull.Value;
            parameters[6].Value = (object)model.Spwd ?? DBNull.Value;
            parameters[7].Value = (object)model.Sex ?? DBNull.Value;
            parameters[8].Value = (object)model.Saddress ?? DBNull.Value;
            parameters[9].Value = (object)model.Sphone ?? DBNull.Value;
            parameters[10].Value = (object)model.Sparents ?? DBNull.Value;
            parameters[11].Value = (object)model.Sheadtheacher ?? DBNull.Value;
            parameters[12].Value = (object)model.Sscore ?? DBNull.Value;
            parameters[13].Value = (object)model.Squiz ?? DBNull.Value;
            parameters[14].Value = (object)model.Sattitude ?? DBNull.Value;
            parameters[15].Value = (object)model.Sape ?? DBNull.Value;
            parameters[16].Value = (object)model.Swscore ?? DBNull.Value;
            parameters[17].Value = (object)model.Stscore ?? DBNull.Value;
            parameters[18].Value = (object)model.Sallscore ?? DBNull.Value;
            parameters[19].Value = (object)model.Spscore ?? DBNull.Value;
            parameters[20].Value = (object)model.Sgroup ?? DBNull.Value;
            parameters[21].Value = (object)model.Sleader ?? DBNull.Value;
            parameters[22].Value = (object)model.Svote ?? DBNull.Value;
            parameters[23].Value = (object)model.Sgscore ?? DBNull.Value;
            DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
        }

        public bool UpdateFixedSeat(string Snum, string Seat)
        {
            return DbHelperSQL.ExecuteSql("update Students set Sseat='" + Seat + "' where Snum='" + Snum + "'") > 0;
        }

        public void ClearAllSeats(int Sgrade, int Sclass)
        {
            string strSql = "update Students set Sseat=null where Sgrade=" + Sgrade + " and Sclass=" + Sclass;
            DbHelperSQL.ExecuteSql(strSql);
        }

        public int AssignSeatsBySnum(int Sgrade, int Sclass, int HouseId)
        {
            // 上游空壳：本方法需跨 Ip/Computers 表，实现在 Bll.Students.AssignSeatsBySnum（2026-11-11），此处不再被调用。
            return 0;
        }

        public void ClearStudentSeat(string Snum)
        {
            string strSql = "update Students set Sseat=null where Snum='" + Snum + "'";
            DbHelperSQL.ExecuteSql(strSql);
        }

        public bool AssignSeatToStudent(string Snum, int HouseId, int SeatNum)
        {
            // 上游空壳：本方法需跨 Ip/Computers 表，实现在 Bll.Students.AssignSeatToStudent（2026-11-11），此处不再被调用。
            return false;
        }

        public bool TempAssignSeat(string Snum, string TempIp, string TempSeat, int ExpireMinutes)
        {
            // 2026-11-06 实现：写入 TempSeat（45 分钟=一节课的有效期语义由调用方决定）。
            // 先清掉该生已过期的残留行，再插入新行；GetSeatMap / GetActualSeat 取最新一条。
            ClearExpiredTempSeat(Snum);
            string strSql = "insert into TempSeat(Snum, TempIp, TempSeat, ExpireTime, CreateTime) "
                + "values(@Snum, @TempIp, @TempSeat, dateadd(minute, @ExpireMinutes, getdate()), getdate())";
            SqlParameter[] parameters = {
                new SqlParameter("@Snum", SqlDbType.NVarChar, 50),
                new SqlParameter("@TempIp", SqlDbType.NVarChar, 50),
                new SqlParameter("@TempSeat", SqlDbType.NVarChar, 50),
                new SqlParameter("@ExpireMinutes", SqlDbType.Int, 4)
            };
            parameters[0].Value = Snum;
            parameters[1].Value = TempIp ?? "";
            parameters[2].Value = TempSeat ?? "";
            parameters[3].Value = ExpireMinutes;
            return DbHelperSQL.ExecuteSql(strSql, parameters) > 0;
        }

        public int ClearExpiredTempSeat(string Snum)
        {
            string strSql = "delete from TempSeat where Snum=@Snum and ExpireTime <= getdate()";
            SqlParameter[] parameters = {
                new SqlParameter("@Snum", SqlDbType.NVarChar, 50)
            };
            parameters[0].Value = Snum;
            return DbHelperSQL.ExecuteSql(strSql, parameters);
        }

        public int ClearTempSeat(string Snum)
        {
            string strSql = "delete from TempSeat where Snum=@Snum";
            SqlParameter[] parameters = {
                new SqlParameter("@Snum", SqlDbType.NVarChar, 50)
            };
            parameters[0].Value = Snum;
            return DbHelperSQL.ExecuteSql(strSql, parameters);
        }

        public DataTable GetTempSeat(string Snum)
        {
            // 2026-11-06 实现：返回该生有效期内的临时座位（最新在前）。
            // 列名保持 TempSeat，Bll.GetActualSeat() 按 Rows[0]["TempSeat"] 取值。
            string strSql = "select Tid, Snum, ISNULL(TempIp,'') as TempIp, ISNULL(TempSeat,'') as TempSeat, "
                + "ExpireTime, CreateTime from TempSeat where Snum=@Snum and ExpireTime > getdate() "
                + "order by CreateTime desc";
            SqlParameter[] parameters = {
                new SqlParameter("@Snum", SqlDbType.NVarChar, 50)
            };
            parameters[0].Value = Snum;
            return DbHelperSQL.Query(strSql, parameters).Tables[0];
        }

        public string GetTodayMachine(string Snum)
        {
            return "";
        }

        /// <summary>
        /// 2026-11-05：本班座位表（学号 / 固定座位 / 有效期内的临时座位），供「疑似换位置」判据使用。
        /// 临时座位 TempSeat 优先的语义与 Bll.GetActualSeat() 一致，调用方自行决定取哪一列。
        /// 注：本方法只读，不改任何数据。
        /// </summary>
        public DataTable GetSeatMap(int Sgrade, int Sclass)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select st.Snum as Snum, ISNULL(st.Sseat,'') as Sseat, ISNULL(t.TempSeat,'') as TempSeat ");
            strSql.Append(" from Students st outer apply ( ");
            strSql.Append("   select top 1 ts.TempSeat from TempSeat ts ");
            strSql.Append("   where ts.Snum = st.Snum and ts.ExpireTime > getdate() ");
            strSql.Append("   order by ts.CreateTime desc ");
            strSql.Append(" ) t ");
            strSql.Append(" where st.Sgrade=@Sgrade and st.Sclass=@Sclass ");
            SqlParameter[] parameters = {
                new SqlParameter("@Sgrade", SqlDbType.Int,4),
                new SqlParameter("@Sclass", SqlDbType.Int,4)
            };
            parameters[0].Value = Sgrade;
            parameters[1].Value = Sclass;
            return DbHelperSQL.Query(strSql.ToString(), parameters).Tables[0];
        }

        public DataSet GetGradeList()
        {
            string strSql = "select distinct Sgrade from Students order by Sgrade";
            return DbHelperSQL.Query(strSql);
        }

        public DataSet GetClassList(int Sgrade)
        {
            // 2026-11-11 修复：加 as Class 别名。原 SQL 返回列名 Sclass，
            // 而 seatmanage.aspx 绑定的是 "Class"，切换年级必报
            // "DataRowView 不包含名为 Class 的属性"（初始年级不回发才没暴露）。
            string strSql = "select distinct Sclass as Class from Students where Sgrade=" + Sgrade + " order by Sclass";
            return DbHelperSQL.Query(strSql);
        }

        public int GetSignInCountBySnum(string snum, int Sgrade, int Sclass)
        {
            string currentTerm = LearnSite.Common.XmlHelp.GetTerm();
            string strSql = "SELECT COUNT(DISTINCT Qdate) FROM Signin WHERE Qnum='" + snum + "' AND Qgrade=" + Sgrade + " AND Qclass=" + Sclass + " AND Qterm=" + currentTerm;
            object obj = DbHelperSQL.GetSingle(strSql);
            if (obj == null) return 0;
            return int.Parse(obj.ToString());
        }

        public int ImportSeatsFromSignin(int Sgrade, int Sclass)
        {
            // 2026-11-06 实现：把该班每个学生最近一次有效登录的机位写入其固定座位 Sseat。
            // 口径：只填充 Sseat 为空的学生（不覆盖教师用 studentseatedit 手工调过的座位）；
            // 排除"手动评价"等无机号的行；登录记录按本班 Qgrade/Qclass 过滤。
            string strSql = "update st set st.Sseat = s.Qmachine "
                + " from Students st inner join Signin s on s.Qid = ("
                + "   select max(x.Qid) from Signin x"
                + "   where x.Qnum = st.Snum and x.Qgrade = st.Sgrade and x.Qclass = st.Sclass"
                + "     and isnull(x.Qmachine,'') <> '' and x.Qmachine <> '手动评价'"
                + " )"
                + " where st.Sgrade=@Sgrade and st.Sclass=@Sclass"
                + " and isnull(st.Sseat,'') = ''";
            SqlParameter[] parameters = {
                new SqlParameter("@Sgrade", SqlDbType.Int, 4),
                new SqlParameter("@Sclass", SqlDbType.Int, 4)
            };
            parameters[0].Value = Sgrade;
            parameters[1].Value = Sclass;
            return DbHelperSQL.ExecuteSql(strSql, parameters);
        }

        public void Delete(int Sid)
        {
            string strSql = "delete from Students where Sid=" + Sid;
            DbHelperSQL.ExecuteSql(strSql);
        }

        public LearnSite.Model.Students GetRndModel(int Sgrade, int Sclass)
        {
            string strSql = "select top 1 * from Students where Sgrade=" + Sgrade + " and Sclass=" + Sclass + " order by newid()";
            DataSet ds = DbHelperSQL.Query(strSql);
            if (ds.Tables[0].Rows.Count > 0)
            {
                return DataRowToModel(ds.Tables[0].Rows[0]);
            }
            return null;
        }

        public LearnSite.Model.Students GetStudentModel(string Snum, string Spwd)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select * from Students");
            strSql.Append(" where Snum=@Snum and Spwd=@Spwd");
            SqlParameter[] parameters = {
                new SqlParameter("@Snum", SqlDbType.NVarChar,50),
                new SqlParameter("@Spwd", SqlDbType.NVarChar,50)
            };
            parameters[0].Value = Snum;
            parameters[1].Value = Spwd;
            DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters);
            if (ds.Tables[0].Rows.Count > 0)
            {
                return DataRowToModel(ds.Tables[0].Rows[0]);
            }
            return null;
        }

        public LearnSite.Model.Students SnumGetModel(string Snum)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select * from Students");
            strSql.Append(" where Snum=@Snum");
            SqlParameter[] parameters = {
                new SqlParameter("@Snum", SqlDbType.NVarChar,50)
            };
            parameters[0].Value = Snum;
            DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters);
            if (ds.Tables[0].Rows.Count > 0)
            {
                return DataRowToModel(ds.Tables[0].Rows[0]);
            }
            return null;
        }

        public string GetSnameBySid(int Sid)
        {
            string strSql = "select Sname from Students where Sid=" + Sid;
            object obj = DbHelperSQL.GetSingle(strSql);
            if (obj == null) return "";
            return obj.ToString();
        }

        public string GetSnameBySnum(string Snum)
        {
            string strSql = "select Sname from Students where Snum='" + Snum + "'";
            object obj = DbHelperSQL.GetSingle(strSql);
            if (obj == null) return "";
            return obj.ToString();
        }

        public LearnSite.Model.Students GetModel(int Sid)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select * from Students");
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
        /// 学生端「学分/总分」：学分 = 13 项原始分之和（与 pingjia/pingjia.aspx 口径一致，不含表现、签到）；
        /// 总分 = Students.Sallscore（按教师权重折算的百分制）。
        /// 返回列：Credit、Total。
        /// </summary>
        public DataTable GetCreditTotal(int Sid)
        {
            string slearn = DbHelperSQL.ColumnExists("Students", "Slearnscore") ? "ISNULL(Slearnscore,0)" : "0";
            string speer = DbHelperSQL.ColumnExists("Students", "Speerevalscore") ? "ISNULL(Speerevalscore,0)" : "0";
            string saut = DbHelperSQL.ColumnExists("Students", "Sautonomic") ? "ISNULL(Sautonomic,0)" : "0";
            string sgame = DbHelperSQL.ColumnExists("Students", "Sgame") ? "ISNULL(Sgame,0)" : "0";
            string sdetect = DbHelperSQL.ColumnExists("Students", "Sdetect") ? "ISNULL(Sdetect,0)" : "0";

            StringBuilder strSql = new StringBuilder();
            strSql.Append("select ");
            strSql.Append("ISNULL(Sscore,0)+ISNULL(Spscore,0)+ISNULL(Sgscore,0)+ISNULL(Svscore,0)+ISNULL(Stxtform,0)+ISNULL(Squiz,0)+");
            strSql.Append(slearn + "+" + speer + "+ISNULL(Swscore,0)+" + saut + "+ISNULL(Sidle,0)+" + sgame + "+" + sdetect);
            strSql.Append(" as Credit,ISNULL(Sallscore,0) as Total from Students where Sid=@Sid");
            SqlParameter[] parameters = {
                new SqlParameter("@Sid", SqlDbType.Int,4)
            };
            parameters[0].Value = Sid;

            return DbHelperSQL.Query(strSql.ToString(), parameters).Tables[0];
        }

        public DataSet GetListTerm(int Sgrade, int Sclass)
        {
            string currentTerm = LearnSite.Common.XmlHelp.GetTerm();
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select Sid,Snum,(STR(Sgrade)+'.'+STR(Sclass)) as Sgradeclass,Sname,Sscore,Squiz,Sattitude,Swscore,Stscore,Sallscore,Sape,Spscore,Sgscore,Sfscore,Svscore,Stxtform,Schinese,Stenscore,Sidle,");
            strSql.Append("ISNULL((SELECT COUNT(DISTINCT Qdate) FROM Signin WHERE Signin.Qnum=Students.Snum AND Signin.Qgrade=Students.Sgrade AND Signin.Qclass=Students.Sclass AND Signin.Qterm=" + currentTerm + "),0) as Ssignin,");
            
            string slearnscore = DbHelperSQL.ColumnExists("Students", "Slearnscore") ? "ISNULL(Slearnscore,0)" : "0";
            string speerevalscore = DbHelperSQL.ColumnExists("Students", "Speerevalscore") ? "ISNULL(Speerevalscore,0)" : "0";
            string swebstudy = DbHelperSQL.ColumnExists("Students", "Swebstudy") ? "ISNULL(Swebstudy,0)" : "0";
            string sautonomic = DbHelperSQL.ColumnExists("Students", "Sautonomic") ? "ISNULL(Sautonomic,0)" : "0";
            string sgame = DbHelperSQL.ColumnExists("Students", "Sgame") ? "ISNULL(Sgame,0)" : "0";
            string sdetect = DbHelperSQL.ColumnExists("Students", "Sdetect") ? "ISNULL(Sdetect,0)" : "0";
            
            strSql.Append(slearnscore + " as Slearnscore," + speerevalscore + " as Speerevalscore," + swebstudy + " as Swebstudy," + sautonomic + " as Sautonomic," + sgame + " as Sgame," + sdetect + " as Sdetect,");
            strSql.Append("(SELECT COUNT(DISTINCT Qdate) FROM Signin WHERE Signin.Qnum=Students.Snum AND Signin.Qgrade=Students.Sgrade AND Signin.Qclass=Students.Sclass AND Signin.Qterm=" + currentTerm + ") as SignInCount ");
            strSql.Append(" FROM Students ");
            strSql.Append(" where Sgrade=@Sgrade and Sclass=@Sclass ");
            SqlParameter[] parameters = {
                new SqlParameter("@Sgrade", SqlDbType.Int,4),
                new SqlParameter("@Sclass", SqlDbType.Int,4)
            };
            parameters[0].Value = Sgrade;
            parameters[1].Value = Sclass;
            return DbHelperSQL.Query(strSql.ToString(), parameters);
        }

        public DataSet GetList(string strWhere)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select Sid,Snum,Syear,Sgrade,Sclass,Sname,Spwd,Sex,Saddress,Sphone,Sparents,Sheadtheacher,Sscore,Squiz,Sattitude,Sape,Swscore,Stscore,Sallscore,Spscore,Sgroup,Sleader,Svote,Sgscore ");
            strSql.Append(" FROM Students ");
            if (strWhere.Trim() != "")
            {
                strSql.Append(" where " + strWhere);
            }
            return DbHelperSQL.Query(strSql.ToString());
        }

        public DataSet GetSqlList(string strSql)
        {
            return DbHelperSQL.Query(strSql);
        }

        public DataSet GetList(int Top, string strWhere, string filedOrder)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select ");
            if (Top > 0) strSql.Append(" top " + Top.ToString());
            strSql.Append(" Sid,Snum,Syear,Sgrade,Sclass,Sname,Spwd,Sex,Saddress,Sphone,Sparents,Sheadtheacher,Sscore,Squiz,Sattitude,Sape,Swscore,Stscore,Sallscore,Spscore,Sgroup,Sleader,Svote,Sgscore ");
            strSql.Append(" FROM Students ");
            if (strWhere.Trim() != "") strSql.Append(" where " + strWhere);
            if (filedOrder.Trim() != "") strSql.Append(" order by " + filedOrder);
            return DbHelperSQL.Query(strSql.ToString());
        }

        public List<LearnSite.Model.Students> GetModelList(string strWhere)
        {
            DataSet ds = GetList(strWhere);
            return DataTableToList(ds.Tables[0]);
        }

        public List<LearnSite.Model.Students> DataTableToList(DataTable dt)
        {
            List<LearnSite.Model.Students> modelList = new List<LearnSite.Model.Students>();
            int rowsCount = dt.Rows.Count;
            if (rowsCount > 0)
            {
                LearnSite.Model.Students model;
                for (int n = 0; n < rowsCount; n++)
                {
                    model = new LearnSite.Model.Students();
                    if (dt.Rows[n]["Sid"].ToString() != "") model.Sid = int.Parse(dt.Rows[n]["Sid"].ToString());
                    model.Snum = dt.Rows[n]["Snum"].ToString();
                    if (dt.Rows[n]["Syear"].ToString() != "") model.Syear = int.Parse(dt.Rows[n]["Syear"].ToString());
                    if (dt.Rows[n]["Sgrade"].ToString() != "") model.Sgrade = int.Parse(dt.Rows[n]["Sgrade"].ToString());
                    if (dt.Rows[n]["Sclass"].ToString() != "") model.Sclass = int.Parse(dt.Rows[n]["Sclass"].ToString());
                    model.Sname = dt.Rows[n]["Sname"].ToString();
                    model.Spwd = dt.Rows[n]["Spwd"].ToString();
                    model.Sex = dt.Rows[n]["Sex"].ToString();
                    model.Saddress = dt.Rows[n]["Saddress"].ToString();
                    model.Sphone = dt.Rows[n]["Sphone"].ToString();
                    model.Sparents = dt.Rows[n]["Sparents"].ToString();
                    model.Sheadtheacher = dt.Rows[n]["Sheadtheacher"].ToString();
                    if (dt.Rows[n]["Sscore"].ToString() != "") model.Sscore = int.Parse(dt.Rows[n]["Sscore"].ToString());
                    if (dt.Rows[n]["Squiz"].ToString() != "") model.Squiz = int.Parse(dt.Rows[n]["Squiz"].ToString());
                    if (dt.Rows[n]["Sattitude"].ToString() != "") model.Sattitude = int.Parse(dt.Rows[n]["Sattitude"].ToString());
                    model.Sape = dt.Rows[n]["Sape"].ToString();
                    if (dt.Rows[n]["Swscore"].ToString() != "") model.Swscore = int.Parse(dt.Rows[n]["Swscore"].ToString());
                    if (dt.Rows[n]["Stscore"].ToString() != "") model.Stscore = int.Parse(dt.Rows[n]["Stscore"].ToString());
                    if (dt.Rows[n]["Sallscore"].ToString() != "") model.Sallscore = int.Parse(dt.Rows[n]["Sallscore"].ToString());
                    if (dt.Rows[n]["Spscore"].ToString() != "") model.Spscore = int.Parse(dt.Rows[n]["Spscore"].ToString());
                    if (dt.Rows[n]["Sgroup"].ToString() != "") model.Sgroup = int.Parse(dt.Rows[n]["Sgroup"].ToString());
                    if (dt.Rows[n]["Sleader"].ToString() != "") model.Sleader = (dt.Rows[n]["Sleader"].ToString() == "1" || dt.Rows[n]["Sleader"].ToString().ToLower() == "true");
                    if (dt.Rows[n]["Svote"].ToString() != "") model.Svote = int.Parse(dt.Rows[n]["Svote"].ToString());
                    if (dt.Rows[n]["Sgscore"].ToString() != "") model.Sgscore = int.Parse(dt.Rows[n]["Sgscore"].ToString());
                    modelList.Add(model);
                }
            }
            return modelList;
        }

        public DataSet GetAllList()
        {
            return GetList("");
        }

        public DataTable GetListSattitude(int Syear, int Sgrade, int Sclass)
        {
            string strSql = "select Snum,Sname,Sattitude from Students where Syear=" + Syear + " and Sgrade=" + Sgrade + " and Sclass=" + Sclass;
            return DbHelperSQL.Query(strSql).Tables[0];
        }

        public DataSet GetOneStudent(int Sid)
        {
            string strSql = "select * from Students where Sid=" + Sid;
            return DbHelperSQL.Query(strSql);
        }

        public void TeamScores()
        {
            string strSql = "update Students set Sscore=0";
            DbHelperSQL.ExecuteSql(strSql);
        }

        public void TotalSgscore(string gstudnets, int Cobj, int Cterm)
        {
            if (string.IsNullOrEmpty(gstudnets)) return;
            string[] snums = gstudnets.Split(new char[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string snum in snums)
            {
                string safeSnum = snum.Trim().Replace("'", "''");
                if (safeSnum == "") continue;
                string strSql = "UPDATE Students SET Sgscore = ISNULL((SELECT SUM(Gscore) FROM GroupWork WHERE Ggrade=" + Cobj + " AND Gterm=" + Cterm + " AND Gstudents LIKE '%" + safeSnum + "%'), 0) WHERE Snum='" + safeSnum + "'";
                DbHelperSQL.ExecuteSql(strSql);
            }
        }

        public void ThisTeamGroupScores(int Rhid)
        {
            string strSql = " select distinct Syear,Sgrade from Students,Room where Sgrade=Rgrade and Sclass=Rclass and Rhid=" + Rhid;
            DataSet ds = DbHelperSQL.GetDataSet(strSql);
            int counts = ds.Tables[0].Rows.Count;
            int Cterm = Int32.Parse(LearnSite.Common.XmlHelp.GetTerm());
            if (counts > 0)
            {
                for (int i = 0; i < counts; i++)
                {
                    if (ds.Tables[0].Rows[i]["Sgrade"].ToString() != "")
                    {
                        int Syear = Int32.Parse(ds.Tables[0].Rows[i]["Syear"].ToString());
                        int Sgrade = Int32.Parse(ds.Tables[0].Rows[i]["Sgrade"].ToString());
                        AllClassTeamGroupScores(Sgrade, Syear, Cterm);
                    }
                }
            }
        }

        private void AllClassTeamGroupScores(int Sgrade, int Syear, int Cterm)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update Students set Sgscore=gw.gs from ( ");
            strSql.Append("SELECT Sid, ISNULL(SUM(Gscore), 0) as gs FROM Students ");
            strSql.Append("LEFT JOIN GroupWork ON Sgrade=Ggrade and Sclass=Gclass and Gterm=@Cterm and Gstudents like '%' + Snum + '%' ");
            strSql.Append("WHERE Sgrade=@Sgrade and Syear=@Syear ");
            strSql.Append("GROUP BY Sid) as gw WHERE Students.Sid=gw.Sid and Sgrade=@Sgrade");
            
            SqlParameter[] parameters = {
                new SqlParameter("@Sgrade", SqlDbType.Int,4),
                new SqlParameter("@Cterm", SqlDbType.Int,4),
                new SqlParameter("@Syear", SqlDbType.Int,4)};
            
            parameters[0].Value = Sgrade;
            parameters[1].Value = Cterm;
            parameters[2].Value = Syear;
            
            DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
        }

        public void ThisTeamScoresNew(int Rhid)
        {
            string strSql = " select distinct Syear,Sgrade from Students,Room where Sgrade=Rgrade and Sclass=Rclass and Rhid=" + Rhid;
            DataSet ds = DbHelperSQL.GetDataSet(strSql);
            int counts = ds.Tables[0].Rows.Count;
            int Cterm = Int32.Parse(LearnSite.Common.XmlHelp.GetTerm());
            if (counts > 0)
            {
                for (int i = 0; i < counts; i++)
                {
                    if (ds.Tables[0].Rows[i]["Sgrade"].ToString() != "")
                    {
                        int Syear = Int32.Parse(ds.Tables[0].Rows[i]["Syear"].ToString());
                        int Sgrade = Int32.Parse(ds.Tables[0].Rows[i]["Sgrade"].ToString());
                        AllClassTeamScoresNew(Sgrade, Syear, Cterm);
                    }
                }
            }
        }

        private void AllClassTeamScoresNew(int Sgrade, int Syear, int Cterm)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update Students set Sscore=nc.ws from( SELECT Wnum, ISNULL(SUM(Wscore)+SUM(Wdscore),0)as ws FROM Works ");
            strSql.Append(" where Wyear=@Syear and Wcid in ( ");
            strSql.Append("select Cid from Courses where Cterm=@Cterm and Cobj=@Sgrade");
            strSql.Append(" ) group by Wnum )as nc ");
            strSql.Append(" where Snum=nc.Wnum and Sgrade=@Sgrade ");

            SqlParameter[] parameters = {
                new SqlParameter("@Sgrade", SqlDbType.Int,4),
                new SqlParameter("@Cterm", SqlDbType.Int,4),
                new SqlParameter("@Syear", SqlDbType.Int,4)
            };

            parameters[0].Value = Sgrade;
            parameters[1].Value = Cterm;
            parameters[2].Value = Syear;
            DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);

            StringBuilder mySql = new StringBuilder();
            mySql.Append("update Students set Sattitude=qt.sqe from( SELECT Qnum, ISNULL(SUM(Qattitude),0)as sqe FROM Signin ");
            mySql.Append(" where Qsyear=@Syear and Qgrade=@Sgrade and Qterm=@Cterm group by Qnum )as qt ");
            mySql.Append(" where Snum=qt.Qnum and Sgrade=@Sgrade ");
            DbHelperSQL.ExecuteSql(mySql.ToString(), parameters);

            // 调查（H5）：累加数据收集表里老师给的数据分（teacher/qfdetail.aspx 打分，-1 表示未打分不计入）。
            // 收集表本身没有学期，只累加「绑定在本年级本学案学期」的收集表，未绑定收集表的分不参与。
            StringBuilder mySqlv = new StringBuilder();
            mySqlv.Append("update Students set Svscore=qv.sqe from( SELECT Dsid, ISNULL(SUM(Dscore),0)as sqe FROM QfData ");
            mySqlv.Append(" where Dscore>=0 and Qid in ( ");
            mySqlv.Append("select Qid from QfTask where Qcid in ( ");
            mySqlv.Append("select Cid from Courses where Cterm=@Cterm and Cobj=@Sgrade");
            mySqlv.Append(" )) group by Dsid )as qv ");
            mySqlv.Append(" where Sid=qv.Dsid and Sgrade=@Sgrade ");
            DbHelperSQL.ExecuteSql(mySqlv.ToString(), parameters);

            StringBuilder mySqlp = new StringBuilder();
            mySqlp.Append("update Students set Spscore=sp.sqe from( SELECT Rsnum, ISNULL(SUM(Rscore),0)as sqe FROM TopicReply ");
            mySqlp.Append(" where Ryear=@Syear and Rgrade=@Sgrade and Rterm=@Cterm group by Rsnum )as sp ");
            mySqlp.Append(" where Snum=sp.Rsnum and Sgrade=@Sgrade ");
            DbHelperSQL.ExecuteSql(mySqlp.ToString(), parameters);

            StringBuilder mySqlf = new StringBuilder();
            mySqlf.Append("update Students set Stxtform=sp.sqe from( SELECT Rsnum, ISNULL(SUM(Rscore),0)as sqe FROM TxtFormBack ");
            mySqlf.Append(" where Ryear=@Syear and Rgrade=@Sgrade and Rterm=@Cterm group by Rsnum )as sp ");
            mySqlf.Append(" where Snum=sp.Rsnum and Sgrade=@Sgrade ");
            DbHelperSQL.ExecuteSql(mySqlf.ToString(), parameters);
        }

        public void ThisClassTeamScoresNew(int Sgrade, int Sclass)
        {
            int Cterm = Int32.Parse(LearnSite.Common.XmlHelp.GetTerm());
            int Syear = GetYear(Sgrade, Sclass);
            string mysqla = "update Students set Sscore=0,Sattitude=0 where Sgrade=" + Sgrade + " and Sclass=" + Sclass;
            DbHelperSQL.ExecuteSql(mysqla);
        }

        public void TermAPE(int perA, int perE)
        {
        }

        public void TermABCD()
        {
            string mysql = @"UPDATE Students SET Sape = 
                CASE 
                    WHEN Sallscore >= 90 THEN 'A'
                    WHEN Sallscore >= 80 AND Sallscore < 90 THEN 'B'
                    WHEN Sallscore >= 70 AND Sallscore < 80 THEN 'C'
                    WHEN Sallscore >= 60 AND Sallscore < 70 THEN 'D'
                    ELSE 'E'
                END
                WHERE Sallscore IS NOT NULL";
            DbHelperSQL.ExecuteSql(mysql);
        }

        /// <summary>
        /// 最终成绩评定导出Excel
        /// </summary>
        public void TermExcel(int hid)
        {
            DateTime dt = DateTime.Now;
            string today = dt.Year.ToString() + "-" + dt.Month.ToString() + "-" + dt.Day;
            string FileName = "TermExcel" + today;
            string strSql = "select Snum as 学号,(cast(Sgrade as nvarchar(20))+'.'+cast(Sclass as nvarchar(20))) as 班级,Sname as 姓名,Sscore as 作品,Sgscore as 小组,Spscore as 讨论,Stxtform as 表单,Svscore as H5,Swscore as 网页, Squiz as 测验,Schinese as 拼音,Sfscore as 英语,Stscore as 中文,Sattitude as 表现,Sallscore as 总分折算,Sape as 评定,Stenscore as 综合 FROM Students,Room where Sgrade=Rgrade and Sclass=Rclass and Rhid=" + hid.ToString() + " order by Sgrade asc,Sclass asc,Snum asc";
            DataSet ds = DbHelperSQL.Query(strSql);
            Common.DataExcel.DataSetToExcel(ds, FileName);
        }

        /// <summary>
        /// 导出指定年级班级学生表基本数据Excel
        /// </summary>
        public void StudentsToExcel(int Sgrade, int Sclass)
        {
            DateTime dt = DateTime.Now;
            string today = dt.Year.ToString() + "-" + dt.Month.ToString() + "-" + dt.Day;
            string FileName = Sgrade.ToString() + "-" + Sclass.ToString() + "-Students-" + today;
            string strSql = "select Snum as 学号,Syear as 入学年度, Sgrade as 年级,Sclass as 班级, Sname as 姓名,Spwd as 密码,Sex as 性别,Saddress as 家庭住址,Sphone as 联系电话,Sparents as 家长姓名,Sheadtheacher as 班主任 FROM Students where Sgrade=" + Sgrade + " and Sclass=" + Sclass + " order by Snum asc";
            DataSet ds = DbHelperSQL.Query(strSql);
            Common.DataExcel.DataSetToExcel(ds, FileName);
        }

        /// <summary>
        /// 学生表基本数据导出Excel（全校）
        /// </summary>
        public void StudentsToExcel()
        {
            DateTime dt = DateTime.Now;
            string today = dt.Year.ToString() + "-" + dt.Month.ToString() + "-" + dt.Day;
            string FileName = "StudentsToExcel" + today;
            string strSql = "select Snum as 学号,Syear as 入学年度, Sgrade as 年级,Sclass as 班级, Sname as 姓名,Spwd as 密码,Sex as 性别,Saddress as 家庭住址,Sphone as 联系电话,Sparents as 家长姓名,Sheadtheacher as 班主任 FROM Students order by Sgrade asc,Sclass asc,Snum asc";
            DataSet ds = DbHelperSQL.Query(strSql);
            Common.DataExcel.DataSetToExcel(ds, FileName);
        }

        public DataSet GetListStudents(int Sgrade, int Sclass, string sortField)
        {
            string strSql = "select * from Students where Sgrade=" + Sgrade + " and Sclass=" + Sclass + " order by " + sortField;
            return DbHelperSQL.Query(strSql);
        }

        public DataSet GetListStudents(int Sgrade, int Sclass)
{
    return GetListStudents(Sgrade, Sclass, "Snum");
}

        public DataSet GetStudentsSnumSname(int Sgrade, int Sclass)
        {
            string strSql = "select Snum,Sname from Students where Sgrade=" + Sgrade + " and Sclass=" + Sclass + " order by Snum";
            return DbHelperSQL.Query(strSql);
        }

        public DataSet GetStudentsSnumSidSname(int Sgrade, int Sclass)
        {
            string strSql = "select Snum,Sid,Sname from Students where Sgrade=" + Sgrade + " and Sclass=" + Sclass + " order by Snum";
            return DbHelperSQL.Query(strSql);
        }

        public DataTable GetStudentsSnumSname(int Sgrade)
        {
            string strSql = "select Snum,Sname,Sclass from Students where Sgrade=" + Sgrade + " order by Sclass,Snum";
            return DbHelperSQL.Query(strSql).Tables[0];
        }

        public DataSet GetAllYears()
        {
            string strSql = "select distinct Syear from Students order by Syear desc";
            return DbHelperSQL.Query(strSql);
        }

        public int FindCount(int Syear)
        {
            string strSql = "select count(1) from Students where Syear=" + Syear;
            object obj = DbHelperSQL.GetSingle(strSql);
            if (obj == null) return 0;
            return int.Parse(obj.ToString());
        }

        public void Upgrade()
        {
            string mysql = "UPDATE Students SET Sgrade = Sgrade + 1";
            DbHelperSQL.ExecuteSql(mysql);

            mysql = "DELETE FROM Students WHERE NOT EXISTS (SELECT 1 FROM Room WHERE Rgrade = Sgrade AND Rclass = Sclass)";
            DbHelperSQL.ExecuteSql(mysql);
        }

        public string GetYear(int Sgrade)
        {
            // studentadd.aspx 的入学年份下拉只取 Sgrade 一级即可；空实现会让学生添加页
            // 的 DDLyear 为空、提交时 Int32.Parse("") 抛 FormatException。
            string strSql = "select top 1 Syear from Students where Sgrade=" + Sgrade;
            object obj = DbHelperSQL.GetSingle(strSql);
            if (obj == null) return "";
            return obj.ToString();
        }

        public int GetYear(int Sgrade, int Sclass)
        {
            string strSql = "select top 1 Syear from Students where Sgrade=" + Sgrade + " and Sclass=" + Sclass;
            object obj = DbHelperSQL.GetSingle(strSql);
            if (obj == null) return 0;
            return int.Parse(obj.ToString());
        }

        public DataSet GetNameNum(int Sgrade, int Sclass)
        {
            string strSql = "select Sname,Snum from Students where Sgrade=" + Sgrade + " and Sclass=" + Sclass + " order by Snum";
            return DbHelperSQL.Query(strSql);
        }

        public DataSet ShowTopScore(int Sgrade)
        {
            string strSql = "select top 20 * from Students where Sgrade=" + Sgrade + " order by Sscore desc";
            return DbHelperSQL.Query(strSql);
        }

        public DataSet ShowTopScore(int Sgrade, int Sclass)
        {
            string strSql = "select top 20 * from Students where Sgrade=" + Sgrade + " and Sclass=" + Sclass + " order by Sscore desc";
            return DbHelperSQL.Query(strSql);
        }

        public DataSet ShowMyclassScore(int Sgrade, int Sclass)
        {
            string strSql = "select * from Students where Sgrade=" + Sgrade + " and Sclass=" + Sclass + " order by Sscore desc";
            return DbHelperSQL.Query(strSql);
        }

        public int GetCounts()
        {
            string strSql = "select count(1) from Students";
            object obj = DbHelperSQL.GetSingle(strSql);
            if (obj == null) return 0;
            return int.Parse(obj.ToString());
        }

        public void SetSquiz(int Rsid, int Squiz)
        {
            string strSql = "update Students set Squiz=" + Squiz + " where Sid=" + Rsid;
            DbHelperSQL.ExecuteSql(strSql);
        }

        public void UpdateBestSquiz()
        {
            string mysql = @"UPDATE Students SET Squiz = ISNULL(quizScores.TotalCredit, 0)
                             FROM Students
                             LEFT JOIN (
                                 SELECT Asid, SUM(ISNULL(Acredit, 0)) as TotalCredit
                                 FROM Answers
                                 GROUP BY Asid
                             ) quizScores ON Students.Sid = quizScores.Asid";
            DbHelperSQL.ExecuteSql(mysql);
        }

        public DataSet TopGradeQuiz(int Sgrade)
        {
            string strSql = "select top 50 * from Students where Sgrade=" + Sgrade + " order by Squiz desc";
            return DbHelperSQL.Query(strSql);
        }

        public DataSet TopClassQuiz(int Sgrade, int Sclass)
        {
            string strSql = "select * from Students where Sgrade=" + Sgrade + " and Sclass=" + Sclass + " order by Squiz desc";
            return DbHelperSQL.Query(strSql);
        }

        public string MySquiz(string Snum)
        {
            string strSql = "select Squiz from Students where Snum='" + Snum + "'";
            object obj = DbHelperSQL.GetSingle(strSql);
            if (obj == null) return "0";
            return obj.ToString();
        }

        public bool ExistsLogin(string Snum, string Rpwd)
        {
            string strSql = "select count(1) from Students,Room where Students.Snum=@Snum and Room.Rpwd=@Rpwd and Students.Sgrade=Room.Rgrade and Students.Sclass=Room.Rclass";
            SqlParameter[] parameters = {
                new SqlParameter("@Snum", SqlDbType.NVarChar,50),
                new SqlParameter("@Rpwd", SqlDbType.NVarChar,50)
            };
            parameters[0].Value = Snum;
            parameters[1].Value = Rpwd;
            object obj = DbHelperSQL.GetSingle(strSql, parameters);
            return obj != null && int.Parse(obj.ToString()) > 0;
        }

        public bool ExistsLoginSelf(string Snum, string Spwd)
        {
            string strSql = "select count(1) from Students where Snum='" + Snum + "' and Spwd='" + Spwd + "'";
            object obj = DbHelperSQL.GetSingle(strSql);
            return obj != null && int.Parse(obj.ToString()) > 0;
        }

        public void UpdateWebScore()
        {
        }

        public void UpdateAllScore(int persscore, int persexam, int perstscore, int perattitude, int persurvey, int perssignin, int Rhid)
        {
            UpdateAllScoreWithFilter(persscore, persexam, perstscore, perattitude, persurvey, perssignin, 0, Rhid,
                                     true, true, true, true, true,
                                     true, true, true, true, true,
                                     true, true, true, true, true);
        }

        public void CalculateAllScores(int hid, int perscore, int persquiz, int perstscore, int perattitude, int perssignin, int persidle, int persgame,
                                       bool useWork, bool useGroup, bool useDiscuss, bool useForm, bool useSurvey,
                                       bool useWeb, bool usePeer, bool useAutonomic, bool useLearn,
                                       bool useQuiz, bool useIdle, bool useAttitude, bool useSignin,
                                       bool useTyping, bool useGame)
        {
            ClearAllScores(hid);
            InitSidle();
            UpdateSdetect();
            UpdateBestSquiz();
            ThisTeamScoresNew(hid);
            ThisTeamGroupScores(hid);
            UpdateStscore();
            UpdateSfscore();
            UpdateSchinese();
            UpdateStenscore();
            UpdateSwscore();
            UpdateAllScoreWithFilter(perscore, persquiz, perstscore, perattitude, persgame, perssignin, persidle, hid,
                                     useWork, useGroup, useDiscuss, useForm, useSurvey,
                                     useWeb, usePeer, useAutonomic, useLearn,
                                     useQuiz, useIdle, useAttitude, useSignin,
                                     useTyping, useGame);
            TermABCD();
        }

        public void UpdateAllScoreWithFilter(int perscore, int persquiz, int perstscore, int perattitude, int persgame, int perssignin, int persidle, int Rhid,
                                           bool useWork, bool useGroup, bool useDiscuss, bool useForm, bool useSurvey,
                                           bool useWeb, bool usePeer, bool useAutonomic, bool useLearn, bool useQuiz,
                                           bool useIdle, bool useAttitude, bool useSignin, bool useTyping, bool useGame2)
        {
            string getClassesSql = "SELECT DISTINCT Sgrade, Sclass FROM Students, Room WHERE Sgrade=Rgrade AND Sclass=Rclass AND Rhid=" + Rhid;
            DataSet classDs = DbHelperSQL.Query(getClassesSql);

            if (classDs.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow classRow in classDs.Tables[0].Rows)
                {
                    int grade = Convert.ToInt32(classRow["Sgrade"]);
                    int classNum = Convert.ToInt32(classRow["Sclass"]);

                    string currentTerm = LearnSite.Common.XmlHelp.GetTerm();
                    string maxSigninSql = "SELECT TOP 1 COUNT(DISTINCT Qdate) as cnt FROM Signin WHERE Qgrade=" + grade + " AND Qclass=" + classNum + " AND Qterm=" + currentTerm + " GROUP BY Qnum ORDER BY COUNT(DISTINCT Qdate) DESC";
                    DataSet maxDs = DbHelperSQL.Query(maxSigninSql);
                    int maxSignin = 1;
                    if (maxDs.Tables[0].Rows.Count > 0)
                    {
                        maxSignin = Convert.ToInt32(maxDs.Tables[0].Rows[0]["cnt"]);
                    }
                    if (maxSignin == 0) maxSignin = 1;

                    StringBuilder workScoreFormula = new StringBuilder();
                    if (useWork) workScoreFormula.Append("+ISNULL(Sscore,0)");
                    if (useGroup) workScoreFormula.Append("+ISNULL(Sgscore,0)");
                    if (useDiscuss) workScoreFormula.Append("+ISNULL(Spscore,0)");
                    if (useForm) workScoreFormula.Append("+ISNULL(Stxtform,0)");
                    if (useSurvey) workScoreFormula.Append("+ISNULL(Svscore,0)");
                    //「网页」列实际字段为 Swebstudy、「互评」列实际字段为 Speerevalscore（原 Swebscore / Speerscore 不存在，会导致整条折算报错）
                    if (useWeb) workScoreFormula.Append("+ISNULL(Swebstudy,0)");
                    if (usePeer) workScoreFormula.Append("+ISNULL(Speerevalscore,0)");
                    if (useAutonomic) workScoreFormula.Append("+ISNULL(ISNULL(Sautonomic,0),0)");
                    if (useLearn) workScoreFormula.Append("+ISNULL(ISNULL(Slearnscore,0),0)");

                    string workScoreExpr = workScoreFormula.Length > 0 ? workScoreFormula.ToString().Substring(1) : "0";

                    StringBuilder strSql = new StringBuilder();
                    strSql.Append("UPDATE Students SET Sallscore = ");
                    strSql.Append("CASE WHEN (" + workScoreExpr + ")>100 THEN 100 ELSE (" + workScoreExpr + ") END*@perscore/100.0 + ");
                    //「检测」权重作用于 Sdetect（examext 试卷每次准确率的累计），不再作用于「解答」Sidle
                    strSql.Append("ISNULL(CASE WHEN ISNULL(Sdetect,0)>100 THEN 100 ELSE ISNULL(Sdetect,0) END,0)*@persidle/100.0 + ");
                    strSql.Append("ISNULL(CASE WHEN ISNULL(Squiz,0)>100 THEN 100 ELSE ISNULL(Squiz,0) END,0)*@persquiz/100.0 + ");
                    strSql.Append("ISNULL(CASE WHEN ISNULL(Sattitude,0)>100 THEN 100 ELSE ISNULL(Sattitude,0) END,0)*@perattitude/100.0 + ");
                    strSql.Append("ISNULL(CASE WHEN (ISNULL(Stscore,0)+ISNULL(Sfscore,0)+ISNULL(Schinese,0))>100 THEN 100 ELSE (ISNULL(Stscore,0)+ISNULL(Sfscore,0)+ISNULL(Schinese,0)) END,0)*@perstscore/100.0 + ");
                    strSql.Append("ISNULL((SELECT CAST(COUNT(DISTINCT Qdate) AS FLOAT)*100.0/" + maxSignin + " * @perssignin/100.0 ");
                    strSql.Append("FROM Signin WHERE Qnum=Students.Snum AND Qgrade=Students.Sgrade AND Qclass=Students.Sclass AND Qterm=" + currentTerm + "), 0) + ");
                    strSql.Append("ISNULL(CASE WHEN ISNULL(Sgame,0)>100 THEN 100 ELSE ISNULL(Sgame,0) END,0)*@persgame/100.0 ");
                    strSql.Append("WHERE Sgrade=" + grade + " AND Sclass=" + classNum);

                    SqlParameter[] parameters = {
                        new SqlParameter("@perscore", SqlDbType.Int,4),
                        new SqlParameter("@persquiz", SqlDbType.Int,4),
                        new SqlParameter("@perstscore", SqlDbType.Int,4),
                        new SqlParameter("@perattitude", SqlDbType.Int,4),
                        new SqlParameter("@persgame", SqlDbType.Int,4),
                        new SqlParameter("@perssignin", SqlDbType.Int,4),
                        new SqlParameter("@persidle", SqlDbType.Int,4)
                    };

                    parameters[0].Value = perscore;
                    parameters[1].Value = persquiz;
                    parameters[2].Value = perstscore;
                    parameters[3].Value = perattitude;
                    parameters[4].Value = persgame;
                    parameters[5].Value = perssignin;
                    parameters[6].Value = persidle;

                    DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
                }
            }
        }

        /// <summary>
        public void UpdateStscore()
        {
            string mysql = @"UPDATE Students SET Stscore=ISNULL(pt.Pscore, 0) FROM Students 
                LEFT JOIN (SELECT Psid, MAX(Pscore) as Pscore FROM Ptyper GROUP BY Psid) pt 
                ON Students.Sid=pt.Psid";
            DbHelperSQL.ExecuteSql(mysql);
        }

        public int UpdateSfscore()
        {
            //Pfinger按学号Psnum记录(与allfinger英雄榜一致)，不能用Psid关联，否则英文成绩统计不到
            string mysql = @"UPDATE Students SET Sfscore=ISNULL(pf.MaxPspd, 0) FROM Students
                LEFT JOIN (SELECT Psnum, MAX(Pspd) as MaxPspd FROM Pfinger GROUP BY Psnum) pf
                ON Students.Snum=pf.Psnum";
            return DbHelperSQL.ExecuteSql(mysql);
        }

        public int UpdateSchinese()
        {
            string mysql = @"UPDATE Students SET Schinese=ISNULL(pc.Ptotal, 0) FROM Students 
                LEFT JOIN (SELECT Psid, MAX(Ptotal) as Ptotal FROM Pchinese GROUP BY Psid) pc 
                ON Students.Sid=pc.Psid";
            return DbHelperSQL.ExecuteSql(mysql);
        }

        public void UpdateStenscore()
        {
            string mysql = @"UPDATE Students SET Stenscore = ISNULL(ep.MaxScore, 0)
                             FROM Students
                             LEFT JOIN (
                                 SELECT p.Psid, MAX(p.Pscore) as MaxScore
                                 FROM Ptyper p
                                 INNER JOIN Typer t ON p.Ptid = t.Tid
                                 WHERE t.Ttype = 2
                                 GROUP BY p.Psid
                             ) ep ON Students.Sid = ep.Psid";
            DbHelperSQL.ExecuteSql(mysql);
        }

        public void UpdateSwscore()
        {
        }

        public void UpdateStuclass(int Sclass, string Snum)
        {
            string strSql = "update Students set Sclass=" + Sclass + " where Snum='" + Snum + "'";
            DbHelperSQL.ExecuteSql(strSql);
        }

        public DataSet TeacherSyearSclass(int hid)
        {
            string strSql = "select distinct Syear,Sclass from Students,Room where Students.Sgrade=Room.Rgrade and Students.Sclass=Room.Rclass and Room.Rhid=" + hid;
            return DbHelperSQL.Query(strSql);
        }

        public string SpwdToSpell(int hid, string Spwd)
        {
            return "";
        }

        public void InitSleader()
        {
            string mysql = "update Students set Sleader=0 where Sleader is null";
            DbHelperSQL.ExecuteSql(mysql);
        }

        public void AutoSleader(int Sgrade, int Sclass, int Leadnum, int groupmax)
        {
            string clearSql = "UPDATE Students SET Sgroup=0, Sleader=0 WHERE Sgrade=" + Sgrade + " AND Sclass=" + Sclass;
            DbHelperSQL.ExecuteSql(clearSql);

            string getStudentsSql = "SELECT Sid FROM Students WHERE Sgrade=" + Sgrade + " AND Sclass=" + Sclass + " ORDER BY Sscore DESC, Snum";
            DataTable students = DbHelperSQL.Query(getStudentsSql).Tables[0];
            if (students.Rows.Count == 0) return;

            int groupCount = Math.Min(Leadnum, students.Rows.Count);
            int[] groupMemberCounts = new int[groupCount];

            for (int i = 0; i < groupCount; i++)
            {
                int sid = Convert.ToInt32(students.Rows[i]["Sid"]);
                DbHelperSQL.ExecuteSql("UPDATE Students SET Sgroup=" + (i + 1) + ", Sleader=1 WHERE Sid=" + sid);
                groupMemberCounts[i] = 1;
            }

            for (int i = groupCount; i < students.Rows.Count; i++)
            {
                int minIdx = 0;
                for (int g = 1; g < groupCount; g++)
                    if (groupMemberCounts[g] < groupMemberCounts[minIdx]) minIdx = g;
                if (groupMemberCounts[minIdx] >= groupmax) break;

                int sid = Convert.ToInt32(students.Rows[i]["Sid"]);
                DbHelperSQL.ExecuteSql("UPDATE Students SET Sgroup=" + (minIdx + 1) + " WHERE Sid=" + sid);
                groupMemberCounts[minIdx]++;
            }
        }

        public void ChangeSleader(int Sid)
        {
            string strSql = "update Students set Sleader=1-Sleader where Sid=" + Sid;
            DbHelperSQL.ExecuteSql(strSql);
        }

        public int GetNextGroupNumber(int Sgrade, int Sclass)
        {
            string sql = "SELECT ISNULL(MAX(Sgroup), 0) + 1 FROM Students WHERE Sgrade=" + Sgrade + " AND Sclass=" + Sclass;
            object obj = DbHelperSQL.GetSingle(sql);
            return obj == null ? 1 : Convert.ToInt32(obj);
        }

        public void CreateGroupMember(int Sid, int Sgroup, bool isLeader)
        {
            int leader = isLeader ? 1 : 0;
            string sql = "UPDATE Students SET Sgroup=" + Sgroup + ", Sleader=" + leader + " WHERE Sid=" + Sid;
            DbHelperSQL.ExecuteSql(sql);
        }

        public void CreateOrToggleGroupLeader(int Sid, int Sgrade, int Sclass)
        {
            string getSql = "SELECT Sgroup, Sleader FROM Students WHERE Sid=" + Sid;
            DataTable dt = DbHelperSQL.Query(getSql).Tables[0];
            if (dt.Rows.Count == 0) return;

            int sgroup = dt.Rows[0]["Sgroup"] == DBNull.Value ? 0 : Convert.ToInt32(dt.Rows[0]["Sgroup"]);
            int sleader = dt.Rows[0]["Sleader"] == DBNull.Value ? 0 : Convert.ToInt32(dt.Rows[0]["Sleader"]);

            if (sleader == 1)
            {
                // 卸任组长，保留小组
                DbHelperSQL.ExecuteSql("UPDATE Students SET Sleader=0 WHERE Sid=" + Sid);
            }
            else if (sgroup > 0)
            {
                // 已有小组，升任组长
                DbHelperSQL.ExecuteSql("UPDATE Students SET Sleader=1 WHERE Sid=" + Sid);
            }
            else
            {
                // 无小组，创建新小组并设为组长
                string maxSql = "SELECT ISNULL(MAX(Sgroup), 0) + 1 FROM Students WHERE Sgrade=" + Sgrade + " AND Sclass=" + Sclass;
                object obj = DbHelperSQL.GetSingle(maxSql);
                int nextGroup = obj == null ? 1 : Convert.ToInt32(obj);
                DbHelperSQL.ExecuteSql("UPDATE Students SET Sgroup=" + nextGroup + ", Sleader=1 WHERE Sid=" + Sid);
            }
        }

        public DataSet ClassGroup(int Sgrade, int Sclass)
        {
            string strSql = "SELECT Sgroup AS Sid, Sname, ISNULL(Sgtitle, '') AS Sgtitle FROM Students WHERE Sgrade=" + Sgrade + " AND Sclass=" + Sclass + " AND Sleader=1 AND Sgroup>0 ORDER BY Sgroup";
            return DbHelperSQL.Query(strSql);
        }

        public string GroupMember(int Sgrade, int Sclass, int Sgroup)
        {
            string sql = "SELECT Sname FROM Students WHERE Sgrade=" + Sgrade + " AND Sclass=" + Sclass + " AND Sgroup=" + Sgroup + " AND Sleader=0 ORDER BY Snum";
            DataTable dt = DbHelperSQL.Query(sql).Tables[0];
            if (dt.Rows.Count == 0) return "";
            var names = new System.Collections.Generic.List<string>();
            foreach (DataRow row in dt.Rows)
                names.Add(row["Sname"].ToString());
            return string.Join(" ", names.ToArray());
        }

        public string FreeMember(int Sgrade, int Sclass)
        {
            string sql = "SELECT Sname FROM Students WHERE Sgrade=" + Sgrade + " AND Sclass=" + Sclass + " AND Sgroup=0 ORDER BY Snum";
            DataTable dt = DbHelperSQL.Query(sql).Tables[0];
            if (dt.Rows.Count == 0) return "";
            var names = new System.Collections.Generic.List<string>();
            foreach (DataRow row in dt.Rows)
                names.Add(row["Sname"].ToString());
            return string.Join(" ", names.ToArray());
        }

        public int AddThisGroup(string Snum, int Sgroup)
        {
            string strSql = "update Students set Sgroup=" + Sgroup + " where Snum='" + Snum + "'";
            return DbHelperSQL.ExecuteSql(strSql);
        }

        public int OutThisGroup(string Snum)
        {
            string strSql = "update Students set Sgroup=0 where Snum='" + Snum + "'";
            return DbHelperSQL.ExecuteSql(strSql);
        }

        public void AddThisGroup(int Sid, int Sgroup)
        {
            string strSql = "update Students set Sgroup=" + Sgroup + " where Sid=" + Sid;
            DbHelperSQL.ExecuteSql(strSql);
        }

        public int GetGroupCount(int Sgrade, int Sclass, int Sgroup)
        {
            string strSql = "select count(1) from Students where Sgrade=" + Sgrade + " and Sclass=" + Sclass + " and Sgroup=" + Sgroup;
            object obj = DbHelperSQL.GetSingle(strSql);
            if (obj == null) return 0;
            return int.Parse(obj.ToString());
        }

        public void QuitThitGroup(string Snum)
        {
            string strSql = "update Students set Sgroup=0 where Snum='" + Snum + "' and Sleader=0";
            DbHelperSQL.ExecuteSql(strSql);
        }

        public void QuitThitGroup(int Sid)
        {
            string strSql = "update Students set Sgroup=0 where Sid=" + Sid + " and Sleader=0";
            DbHelperSQL.ExecuteSql(strSql);
        }

        public bool IsLeader(string Snum)
        {
            string strSql = "select Sleader from Students where Snum='" + Snum.Replace("'", "''") + "'";
            object obj = DbHelperSQL.GetSingle(strSql);
            if (obj == null || obj == DBNull.Value) return false;
            return Convert.ToInt32(obj) == 1;
        }

        public bool IsLeaderSid(int Sid)
        {
            string strSql = "select Sleader from Students where Sid=" + Sid;
            object obj = DbHelperSQL.GetSingle(strSql);
            if (obj == null || obj == DBNull.Value) return false;
            return Convert.ToInt32(obj) == 1;
        }

        public string GetSgtitle(int Sgroup)
        {
            string sql = "SELECT TOP 1 ISNULL(Sgtitle, '') FROM Students WHERE Sgroup=" + Sgroup + " AND Sgtitle IS NOT NULL AND Sgtitle != ''";
            object obj = DbHelperSQL.GetSingle(sql);
            return obj == null ? "" : obj.ToString();
        }

        public int UpdateSgtitle(int Sid, string Sgtitle)
        {
            string sql = "UPDATE Students SET Sgtitle='" + Sgtitle.Replace("'", "''") + "' WHERE Sid=" + Sid;
            return DbHelperSQL.ExecuteSql(sql);
        }

        public int UpdateGroupSgtitle(int Sgroup, string Sgtitle)
        {
            string sql = "UPDATE Students SET Sgtitle='" + Sgtitle.Replace("'", "''") + "' WHERE Sgroup=" + Sgroup;
            return DbHelperSQL.ExecuteSql(sql);
        }

        public string GroupSnum(string Snum)
        {
            string strSql = "SELECT Snum FROM Students WHERE Sgroup > 0 AND Sgroup = (SELECT Sgroup FROM Students WHERE Snum='" + Snum.Replace("'", "''") + "') ORDER BY Sleader DESC, Snum";
            DataTable dt = DbHelperSQL.Query(strSql).Tables[0];
            var snums = new System.Collections.Generic.List<string>();
            foreach (DataRow row in dt.Rows)
            {
                snums.Add(row["Snum"].ToString());
            }
            return string.Join(",", snums.ToArray());
        }

        public int GetSgrade(string Snum)
        {
            string strSql = "select Sgrade from Students where Snum='" + Snum + "'";
            object obj = DbHelperSQL.GetSingle(strSql);
            if (obj == null) return 0;
            return int.Parse(obj.ToString());
        }

        public int ChangeSname(string Snum, string Sname)
        {
            string strSql = "update Students set Sname='" + Sname + "' where Snum='" + Snum + "'";
            return DbHelperSQL.ExecuteSql(strSql);
        }

        public int InitSfscore()
        {
            string mysql = "update Students set Sfscore=0 where Sfscore is null";
            return DbHelperSQL.ExecuteSql(mysql);
        }

        public int InitSvscore()
        {
            string mysql = "update Students set Svscore=0 where Svscore is null";
            return DbHelperSQL.ExecuteSql(mysql);
        }

        public int InitSidle()
        {
            string mysql = @"UPDATE Students SET Sidle = ISNULL(examScores.ExamMax, 0)
                             FROM Students
                             LEFT JOIN (
                                 SELECT StudentId, MAX(TotalScore) as ExamMax
                                 FROM ExamAnswer
                                 WHERE Status > 0
                                 GROUP BY StudentId
                             ) examScores ON CAST(Students.Sid AS NVARCHAR(50)) = examScores.StudentId";
            return DbHelperSQL.ExecuteSql(mysql);
        }

        /// <summary>
        /// 统计 examext 试卷（examid&gt;0）每一次准确率（xztstscore.testcj）的累计，写入 Students.Sdetect。
        /// 只统计当前学期：以签到表 Signin 中 Qterm=当前学期 的实际日期区间为边界；无签到数据时不按日期过滤。
        /// examext 未安装（无 xztstscore 表）时跳过。
        /// </summary>
        public int UpdateSdetect()
        {
            if (!DbHelperSQL.TabExists("xztstscore"))
            {
                return 0;
            }

            string dateFilter = "";
            int termNum;
            if (DbHelperSQL.ColumnExists("Signin", "Qterm")
                && int.TryParse(LearnSite.Common.XmlHelp.GetTerm(), out termNum))
            {
                DataSet rangeDs = DbHelperSQL.Query(
                    "SELECT MIN(Qdate) AS d1, MAX(Qdate) AS d2 FROM Signin WHERE Qterm=" + termNum);
                if (rangeDs.Tables[0].Rows.Count > 0)
                {
                    object d1 = rangeDs.Tables[0].Rows[0]["d1"];
                    object d2 = rangeDs.Tables[0].Rows[0]["d2"];
                    if (d1 != null && d1 != DBNull.Value && d2 != null && d2 != DBNull.Value)
                    {
                        dateFilter = " AND s.testdate >= '" + Convert.ToDateTime(d1).ToString("yyyy-MM-dd")
                                   + "' AND s.testdate < DATEADD(DAY, 1, '" + Convert.ToDateTime(d2).ToString("yyyy-MM-dd") + "')";
                    }
                }
            }

            string mysql = @"UPDATE Students SET Sdetect = ISNULL(ds.DetectSum, 0)
                             FROM Students
                             LEFT JOIN (
                                 SELECT s.stid, SUM(s.testcj) AS DetectSum
                                 FROM xztstscore s
                                 WHERE s.examid > 0" + dateFilter + @"
                                 GROUP BY s.stid
                             ) ds ON CAST(ds.stid AS NVARCHAR(50)) = Students.Snum";
            return DbHelperSQL.ExecuteSql(mysql);
        }

        public void ClearAllScores(int hid)
        {
            string strsql = "update Students set Sscore=0,Squiz=0,Sattitude=0,Sape='',Stenscore=0,Swscore=0,Stscore=0,Sallscore=0,Spscore=0,Sgscore=0,Sfscore=0,Svscore=0,Stxtform=0,Sidle=0 from Students,Room where Sgrade=Rgrade and Sclass=Rclass and Rhid=" + hid.ToString();
            DbHelperSQL.ExecuteSql(strsql);
        }

        public string GetLeader(int Sid)
        {
            return "";
        }

        public string GetMySgtitle(int Sid)
        {
            // 先查学生所在组的 Sgroup
            string getSgroupSql = "SELECT Sgroup FROM Students WHERE Sid=" + Sid;
            object sgroupObj = DbHelperSQL.GetSingle(getSgroupSql);
            if (sgroupObj == null || sgroupObj == DBNull.Value) return "";
            int sgroup = Convert.ToInt32(sgroupObj);
            if (sgroup == 0) return "";

            // 查该组的 Sgtitle（优先组长设置的名称）
            string getTitleSql = "SELECT TOP 1 ISNULL(Sgtitle, '') FROM Students WHERE Sgroup=" + sgroup + " AND Sgtitle IS NOT NULL AND Sgtitle != ''";
            object titleObj = DbHelperSQL.GetSingle(getTitleSql);
            return titleObj == null ? "" : titleObj.ToString();
        }

        public string GetLeaderByGroup(int Sgroup)
        {
            return "";
        }

        public int NoGroup(int Sgrade, int Sclass)
        {
            string strSql = "update Students set Sgroup=0,Sleader=0 where Sgrade=" + Sgrade + " and Sclass=" + Sclass;
            return DbHelperSQL.ExecuteSql(strSql);
        }

        public string ShowClassSnums(int Sgrade, int Sclass)
        {
            return "";
        }

        public string ShowClassSids(int Sgrade, int Sclass)
        {
            return "";
        }

        public string ShowGradeSids(int Sgrade)
        {
            return "";
        }

        public int CountClassMate(int Sgrade, int Sclass)
        {
            string strSql = "select count(1) from Students where Sgrade=" + Sgrade + " and Sclass=" + Sclass;
            object obj = DbHelperSQL.GetSingle(strSql);
            if (obj == null) return 0;
            return int.Parse(obj.ToString());
        }

        public int DeleteClassMate(int Sgrade, int Sclass)
        {
            string strSql = "delete from Students where Sgrade=" + Sgrade + " and Sclass=" + Sclass;
            return DbHelperSQL.ExecuteSql(strSql);
        }

        public DataTable groupscores(int Sgrade, int Sclass, DataTable dttotal, int Gcid)
        {
            return null;
        }

        public DataTable NoGroupStudents(int Sgrade, int Sclass, string sort)
        {
            string orderBy = sort == "1" ? "Snum" : "Sscore DESC, Snum";
            string strSql = "SELECT Sid, Snum, Sname, Sscore FROM Students WHERE Sgrade=" + Sgrade + " AND Sclass=" + Sclass + " AND (Sgroup IS NULL OR Sgroup=0) ORDER BY " + orderBy;
            return DbHelperSQL.Query(strSql).Tables[0];
        }

        /// <summary>
        /// 聊天页右侧的本小组成员列表，Snum 列返回 "stu"+学号，Avatar 列为头像地址
        /// </summary>
        public DataTable Teamer(int Sgrade, int Sclass, int Sgroup, string Snum, string Sname, string Sex)
        {
            string mysql = "select Snum,Sname,Sex from Students where Sgroup<>0 and Sgroup=" + Sgroup + " and Sgrade=" + Sgrade + " and Sclass=" + Sclass + " order by Sscore desc";
            if (Snum.IndexOf('s') > -1)
            {
                mysql = "select Snum,Sname,Sex from Students where Sleader=1 and Sgroup<>0 and Sgrade=" + Sgrade + " and Sclass=" + Sclass + " order by Sscore desc";
            }

            DataTable dt = DbHelperSQL.Query(mysql).Tables[0];
            dt.Columns.Add("Avatar", typeof(System.String));
            int dcount = dt.Rows.Count;
            if (dcount > 0)
            {
                for (int i = 0; i < dcount; i++)
                {
                    string snuma = dt.Rows[i][0].ToString();
                    string sex = dt.Rows[i][2].ToString();
                    string imgurl = LearnSite.Common.Photo.GetStudentPhotoUrl(snuma, sex).Replace("~", "..");
                    dt.Rows[i][0] = "stu" + snuma;
                    dt.Rows[i][3] = imgurl;
                }
            }
            else
            {
                DataRow dw = dt.NewRow();
                dw[0] = "stu" + Snum;
                dw[1] = Sname;
                dw[2] = Sex;
                dw[3] = LearnSite.Common.Photo.GetStudentPhotoUrl(Snum, Sex).Replace("~", "..");
                dt.Rows.Add(dw);
            }

            return dt;
        }

        /// <summary>
        /// 聊天表情图标
        /// </summary>
        public DataTable Emo()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Emo", typeof(string));
            for (int i = 1; i < 61; i++)
            {
                string num = i.ToString("D2");
                string emourl = "../code/imgchat/emo/emo_" + num + ".gif";
                DataRow row = dt.NewRow();
                row[0] = emourl;
                dt.Rows.Add(row);
            }
            return dt;
        }

        public string GroupTeam(int Sgrade, int Sclass, int Sgroup)
        {
            if (Sgroup == 0) return "";
            string sql = "SELECT Sname, Sleader FROM Students WHERE Sgrade=" + Sgrade + " AND Sclass=" + Sclass + " AND Sgroup=" + Sgroup + " ORDER BY Sleader DESC, Snum";
            DataTable dt = DbHelperSQL.Query(sql).Tables[0];
            if (dt.Rows.Count == 0) return "";
            var names = new System.Collections.Generic.List<string>();
            foreach (DataRow row in dt.Rows)
            {
                string name = row["Sname"].ToString();
                bool isLeader = row["Sleader"] != DBNull.Value && Convert.ToInt32(row["Sleader"]) == 1;
                names.Add(isLeader ? name + "（组长）" : name);
            }
            return string.Join(" ", names.ToArray());
        }

        public string GroupSnums(int Sgrade, int Sclass, int Sgroup)
        {
            return "";
        }

        public DataTable GroupMembers(int Sgrade, int Sclass, int Sgroup)
        {
            string strSql = "SELECT Sid, Snum, Sname FROM Students WHERE Sgrade=" + Sgrade + " AND Sclass=" + Sclass + " AND Sgroup=" + Sgroup + " ORDER BY Sleader DESC, Snum";
            return DbHelperSQL.Query(strSql).Tables[0];
        }

        public DataTable GroupDiskMembers(int Sgrade, int Sclass, int Sgroup)
        {
            return null;
        }

        public string MyGroupSscores(int Sgrade, int Sclass, int Sgroup)
        {
            return "";
        }

        public int InitSgtitle()
        {
            return 0;
        }

        public int GetSgroup(int Sid)
        {
            string strSql = "select Sgroup from Students where Sid=" + Sid;
            object obj = DbHelperSQL.GetSingle(strSql);
            if (obj == null) return 0;
            return int.Parse(obj.ToString());
        }

        public void UpdateKaoxu(string kaoxu, string Sname)
        {
        }

        public int UpdateStat(int Sgrade, int Classone, int Classtwo, DateTime Wdate)
        {
            return 0;
        }

        public int UpdateClass(int Sgrade, int Classone, int Classtwo, int Classset)
        {
            return 0;
        }

        public int UpdateClassNoSign(int Sgrade, int Classone, int Classtwo, int Classset)
        {
            return 0;
        }

        public DataTable GetListTeam(int Sgrade, int Sclass)
        {
            return null;
        }

        public void UpdateSidSteam(int Sid, int Steam)
        {
        }

        public DataTable GetStudentStats(int Sgrade, int Sclass, int term, int cid)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("SELECT ");
            strSql.Append("s.Snum, s.Sname, ISNULL(s.Sseat, '') AS Sseat, ");
            strSql.Append("ISNULL(si.ShouldCount, 0) AS ShouldCount, ");
            strSql.Append("ISNULL(si.SignCount, 0) AS SignCount, ");
            strSql.Append("ISNULL(w.WorkCount, 0) AS WorkCount, ");
            strSql.Append("ISNULL(w.WorkScore, 0) AS WorkScore, ");
            strSql.Append("ISNULL(s.Sscore, 0) AS Sscore, ");
            strSql.Append("ISNULL(s.Squiz, 0) AS Squiz, ");
            strSql.Append("ISNULL(si.AddCount, 0) AS AddCount, ");
            strSql.Append("ISNULL(si.SubCount, 0) AS SubCount, ");
            strSql.Append("ISNULL(si.TotalAddScore, 0) AS TotalAddScore, ");
            strSql.Append("ISNULL(si.TotalSubScore, 0) AS TotalSubScore, ");
            strSql.Append("ISNULL(s.Sattitude, 0) AS Sattitude, ");
            strSql.Append("ISNULL(si.AddReasons, '') AS AddReasons, ");
            strSql.Append("ISNULL(si.SubReasons, '') AS SubReasons, ");
            strSql.Append("ISNULL(s.Stenscore, 0) AS Stenscore ");
            strSql.Append("FROM Students s ");
            strSql.Append("LEFT JOIN ( ");
            strSql.Append("  SELECT Qnum, Qgrade, Qclass, ");
            strSql.Append("    COUNT(*) AS ShouldCount, ");
            strSql.Append("    SUM(CASE WHEN Qattitude IS NOT NULL AND Qattitude >= 0 THEN 1 ELSE 0 END) AS SignCount, ");
            strSql.Append("    SUM(CASE WHEN Qattitude > 0 THEN 1 ELSE 0 END) AS AddCount, ");
            strSql.Append("    SUM(CASE WHEN Qattitude < 0 THEN 1 ELSE 0 END) AS SubCount, ");
            strSql.Append("    SUM(CASE WHEN Qattitude > 0 THEN Qattitude ELSE 0 END) AS TotalAddScore, ");
            strSql.Append("    SUM(CASE WHEN Qattitude < 0 THEN ABS(Qattitude) ELSE 0 END) AS TotalSubScore, ");
            strSql.Append("    STUFF((SELECT '；' + ISNULL(si2.Qnote, '') FROM Signin si2 ");
            strSql.Append("      WHERE si2.Qnum = si1.Qnum AND si2.Qgrade = si1.Qgrade AND si2.Qclass = si1.Qclass ");
            strSql.Append("      AND si2.Qterm = " + term + " AND si2.Qattitude > 0 AND si2.Qnote IS NOT NULL AND si2.Qnote != '' ");
            strSql.Append("      FOR XML PATH('')), 1, 1, '') AS AddReasons, ");
            strSql.Append("    STUFF((SELECT '；' + ISNULL(si3.Qnote, '') FROM Signin si3 ");
            strSql.Append("      WHERE si3.Qnum = si1.Qnum AND si3.Qgrade = si1.Qgrade AND si3.Qclass = si1.Qclass ");
            strSql.Append("      AND si3.Qterm = " + term + " AND si3.Qattitude < 0 AND si3.Qnote IS NOT NULL AND si3.Qnote != '' ");
            strSql.Append("      FOR XML PATH('')), 1, 1, '') AS SubReasons ");
            strSql.Append("  FROM Signin si1 ");
            strSql.Append("  WHERE Qgrade = " + Sgrade + " AND Qclass = " + Sclass + " AND Qterm = " + term + " ");
            strSql.Append("  GROUP BY Qnum, Qgrade, Qclass ");
            strSql.Append(") si ON s.Snum = si.Qnum AND s.Sgrade = si.Qgrade AND s.Sclass = si.Qclass ");
            strSql.Append("LEFT JOIN ( ");
            strSql.Append("  SELECT Wnum, Wgrade, ");
            strSql.Append("    COUNT(*) AS WorkCount, ");
            strSql.Append("    SUM(ISNULL(Wscore, 0)) AS WorkScore ");
            strSql.Append("  FROM Works ");
            strSql.Append("  WHERE Wgrade = " + Sgrade + " ");
            if (cid > 0) {
                strSql.Append("    AND Wcid = " + cid + " ");
            }
            strSql.Append("  GROUP BY Wnum, Wgrade ");
            strSql.Append(") w ON s.Snum = w.Wnum AND s.Sgrade = w.Wgrade ");
            strSql.Append("WHERE s.Sgrade = " + Sgrade + " AND s.Sclass = " + Sclass + " ");
            strSql.Append("ORDER BY s.Snum");

            DataSet ds = DbHelperSQL.Query(strSql.ToString());
            if (ds != null && ds.Tables.Count > 0)
                return ds.Tables[0];
            return new DataTable();
        }

        public DataTable GetListByGradeClass(int Sgrade, int Sclass)
        {
            string strSql = "select * from Students where Sgrade=" + Sgrade + " and Sclass=" + Sclass;
            return DbHelperSQL.Query(strSql).Tables[0];
        }

        private LearnSite.Model.Students DataRowToModel(DataRow row)
        {
            LearnSite.Model.Students model = new LearnSite.Model.Students();
            if (row["Sid"] != DBNull.Value) model.Sid = int.Parse(row["Sid"].ToString());
            model.Snum = row["Snum"].ToString();
            if (row["Syear"] != DBNull.Value) model.Syear = int.Parse(row["Syear"].ToString());
            if (row["Sgrade"] != DBNull.Value) model.Sgrade = int.Parse(row["Sgrade"].ToString());
            if (row["Sclass"] != DBNull.Value) model.Sclass = int.Parse(row["Sclass"].ToString());
            model.Sname = row["Sname"].ToString();
            model.Spwd = row["Spwd"].ToString();
            // 2026-11-11：补 Sseat（机位名）映射。此前漏映射，导致所有经 Model 读取的 Sseat 恒为空：
            // ①「改机位名」弹窗当前机号永远显示"未设置"；②学生登录页"你的固定座位是：未设置"；
            // ③ IsLoginLock 班级每次登录都误判为空并重写 Sseat（固定座位被当前机位悄悄覆盖）。
            if (row.Table.Columns.Contains("Sseat")) model.Sseat = row["Sseat"].ToString();
            model.Sex = row["Sex"].ToString();
            model.Saddress = row["Saddress"].ToString();
            model.Sphone = row["Sphone"].ToString();
            model.Sparents = row["Sparents"].ToString();
            model.Sheadtheacher = row["Sheadtheacher"].ToString();
            if (row["Sscore"] != DBNull.Value) model.Sscore = int.Parse(row["Sscore"].ToString());
            if (row["Squiz"] != DBNull.Value) model.Squiz = int.Parse(row["Squiz"].ToString());
            if (row["Sattitude"] != DBNull.Value) model.Sattitude = int.Parse(row["Sattitude"].ToString());
            model.Sape = row["Sape"].ToString();
            if (row["Swscore"] != DBNull.Value) model.Swscore = int.Parse(row["Swscore"].ToString());
            if (row["Stscore"] != DBNull.Value) model.Stscore = int.Parse(row["Stscore"].ToString());
            if (row["Sallscore"] != DBNull.Value) model.Sallscore = int.Parse(row["Sallscore"].ToString());
            if (row["Spscore"] != DBNull.Value) model.Spscore = int.Parse(row["Spscore"].ToString());
            if (row["Sgroup"] != DBNull.Value) model.Sgroup = int.Parse(row["Sgroup"].ToString());
            if (row["Sleader"] != DBNull.Value) model.Sleader = (bool)row["Sleader"];
            if (row["Svote"] != DBNull.Value) model.Svote = int.Parse(row["Svote"].ToString());
            if (row["Sgscore"] != DBNull.Value) model.Sgscore = int.Parse(row["Sgscore"].ToString());
            return model;
        }

        #endregion
    }
}
