using System;
using System.Data;
using System.Text;
using System.Web;
using System.Collections;
using System.Data.SqlClient;
using LearnSite.DBUtility;//请先添加引用
namespace LearnSite.DAL
{
	/// <summary>
	/// 数据访问类Room。
	/// </summary>
	public class Room
	{
		public Room()
		{}
		#region  成员方法

		/// <summary>
		/// 得到最大ID
		/// </summary>
		public int GetMaxId()
		{
		return DbHelperSQL.GetMaxID("Rid", "Room"); 
		}

        public int GetMinRgrade()
        {
            return DbHelperSQL.GetMinField("Rgrade", "Room");
        }
        public int GetMaxRgrade()
        {
            return DbHelperSQL.GetMaxField("Rgrade", "Room");
        }
        public int GetMinRclass()
        {
            return DbHelperSQL.GetMinField("Rclass", "Room");
        }
        public int GetMaxRclass()
        {
            return DbHelperSQL.GetMaxField("Rclass", "Room");
        }
		/// <summary>
		/// 是否存在该记录
		/// </summary>
		public bool Exists(int Rid)
		{
			StringBuilder strSql=new StringBuilder();
			strSql.Append("select count(1) from Room");
			strSql.Append(" where Rid=@Rid ");
			SqlParameter[] parameters = {
					new SqlParameter("@Rid", SqlDbType.Int,4)};
			parameters[0].Value = Rid;

			return DbHelperSQL.Exists(strSql.ToString(),parameters);
		}
        /// <summary>
        /// 是否存在该班级
        /// </summary>
        public bool ExistsGC(int Rgrade, int Rclass)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) from Room");
            strSql.Append(" where Rgrade=@Rgrade and Rclass=@Rclass ");
            SqlParameter[] parameters = {
					new SqlParameter("@Rgrade", SqlDbType.Int,4),
					new SqlParameter("@Rclass", SqlDbType.Int,4)};
            parameters[0].Value = Rgrade;
            parameters[1].Value = Rclass;

            return DbHelperSQL.Exists(strSql.ToString(), parameters);
        }

		/// <summary>
		/// 增加一条数据
		/// </summary>
		public int Add(LearnSite.Model.Room model)
		{
            StringBuilder strSql = new StringBuilder();
            strSql.Append("insert into Room(");
            strSql.Append("Rhid,Rgrade,Rclass,Rset,Rpwd,Rlock)");
            strSql.Append(" values (");
            strSql.Append("@Rhid,@Rgrade,@Rclass,@Rset,@Rpwd,@Rlock)");
            strSql.Append(";select @@IDENTITY");
            SqlParameter[] parameters = {
					new SqlParameter("@Rhid", SqlDbType.Int,4),
					new SqlParameter("@Rgrade", SqlDbType.Int,4),
					new SqlParameter("@Rclass", SqlDbType.Int,4),
					new SqlParameter("@Rset", SqlDbType.Bit,1),
					new SqlParameter("@Rpwd", SqlDbType.NVarChar,50),
					new SqlParameter("@Rlock", SqlDbType.Bit,1)};
            parameters[0].Value = model.Rhid;
            parameters[1].Value = model.Rgrade;
            parameters[2].Value = model.Rclass;
            parameters[3].Value = model.Rset;
            parameters[4].Value = model.Rpwd;
            parameters[5].Value = model.Rlock;

            object obj = DbHelperSQL.GetSingle(strSql.ToString(), parameters);
            if (obj == null)
            {
                return 1;
            }
            else
            {
                return Convert.ToInt32(obj);
            }
		}

        /// <summary>
        /// 增加一条数据
        /// </summary>
        public void AddRoom(int Rgrade,int Rclass)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("insert into Room(");
            strSql.Append("Rgrade,Rclass,RgroupMax) ");
            strSql.Append(" values (");
            strSql.Append("@Rgrade,@Rclass,@RgroupMax)");
            SqlParameter[] parameters = {
					new SqlParameter("@Rgrade", SqlDbType.Int,4),
					new SqlParameter("@Rclass", SqlDbType.Int,4),
					new SqlParameter("@RgroupMax", SqlDbType.Int,4)};
            parameters[0].Value = Rgrade;
            parameters[1].Value = Rclass;
            parameters[2].Value = 6;//默认小组6人

            DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
        }

		/// <summary>
		/// 更新一条数据
		/// </summary>
		public bool Update(LearnSite.Model.Room model)
		{
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update Room set ");
            strSql.Append("Rhid=@Rhid,");
            strSql.Append("Rgrade=@Rgrade,");
            strSql.Append("Rclass=@Rclass,");
            strSql.Append("Rset=@Rset,");
            strSql.Append("Rpwd=@Rpwd,");
            strSql.Append("Rlock=@Rlock");
            strSql.Append(" where Rid=@Rid");
            SqlParameter[] parameters = {
					new SqlParameter("@Rid", SqlDbType.Int,4),
					new SqlParameter("@Rhid", SqlDbType.Int,4),
					new SqlParameter("@Rgrade", SqlDbType.Int,4),
					new SqlParameter("@Rclass", SqlDbType.Int,4),
					new SqlParameter("@Rset", SqlDbType.Bit,1),
					new SqlParameter("@Rpwd", SqlDbType.NVarChar,50),
					new SqlParameter("@Rlock", SqlDbType.Bit,1)};
            parameters[0].Value = model.Rid;
            parameters[1].Value = model.Rhid;
            parameters[2].Value = model.Rgrade;
            parameters[3].Value = model.Rclass;
            parameters[4].Value = model.Rset;
            parameters[5].Value = model.Rpwd;
            parameters[6].Value = model.Rlock;

            int rows = DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
            if (rows > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
		}
        /// <summary>
        /// 更新一条班级选择数据
        /// </summary>
        public void UpdateRhid(int Rid,int Rhid)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update Room set ");
            strSql.Append(" Rhid=@Rhid ");
            strSql.Append(" where Rid=@Rid ");
            SqlParameter[] parameters = {
					new SqlParameter("@Rid", SqlDbType.Int,4),
					new SqlParameter("@Rhid", SqlDbType.Int,4)};
            parameters[0].Value = Rid;
            parameters[1].Value = Rhid;

            DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
        }
        /// <summary>
        /// 清除所有班级选择
        /// </summary>
        public void UpdateRhidNone()
        {
            string strSql = "update Room set  Rhid=null,Rset=0,Rlock=0,Rpwd=null ";
            DbHelperSQL.ExecuteSql(strSql);
        }
        /// <summary>
        /// 清除该教师所有班级选择
        /// </summary>
        public void ClearRhid(int Rhid)
        {
            string strSql = "update Room set  Rhid=null,Rset=0,Rlock=0,Rpwd=null where Rhid= " + Rhid;
            DbHelperSQL.ExecuteSql(strSql);
        }
        /// <summary>
        /// 更新班级机房布置
        /// </summary>
        public void UpdateRseat(int Rgrade, int Rclass, int Houseid)
        {
            string strSql = "update Room set Rseat=" + Houseid + " where Rgrade=" + Rgrade + " and Rclass=" + Rclass;
            DbHelperSQL.ExecuteSql(strSql);
        }
        /// <summary>
        /// 更新班级密码显示方式：1显示；0隐藏
        /// </summary>
        public void UpdateRip(int Rgrade, int Rclass, bool isshow)
        {
            string rip = "0";
            if (isshow)
                rip = "1";//1显示；0隐藏
            string strSql = "update Room set Rip='" + rip + "' where Rgrade=" + Rgrade + " and Rclass=" + Rclass;
            DbHelperSQL.ExecuteSql(strSql);
        }
        /// <summary>
        /// 更新班级密码显示方式：1显示；0隐藏
        /// </summary>
        public bool GetRip(int Rgrade, int Rclass)
        {
            string strSql = "select count(1) from Room  where Rgrade=" + Rgrade + " and Rclass=" + Rclass + " and Rip<>'0'";
            return DbHelperSQL.Exists(strSql);
        }
		/// <summary>
		/// 删除一条数据
		/// </summary>
		public void Delete(int Rid)
		{

			StringBuilder strSql=new StringBuilder();
			strSql.Append("delete from Room ");
			strSql.Append(" where Rid=@Rid ");
			SqlParameter[] parameters = {
					new SqlParameter("@Rid", SqlDbType.Int,4)};
			parameters[0].Value = Rid;

			DbHelperSQL.ExecuteSql(strSql.ToString(),parameters);
		}

        /// <summary>
        /// 删除一条数据
        /// </summary>
        public void DeleteAll()
        {
            string strSql = "delete from Room ";
            DbHelperSQL.ExecuteSql(strSql);
        }

		/// <summary>
		/// 得到一个对象实体
		/// </summary>
		public LearnSite.Model.Room GetModel(int Rid)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select  top 1 Rid,Rhid,Rgrade,Rclass,Rset,Rpwd,Rlock,Rip,Rgauge,Rclassedit,Rphotoedit,Rsexedit,Rnameedit,Rcid,Ropen,Rseat,Rshare,Rpwdsee from Room ");
            strSql.Append(" where Rid=@Rid");
            SqlParameter[] parameters = {
					new SqlParameter("@Rid", SqlDbType.Int,4)};
            parameters[0].Value = Rid;

            LearnSite.Model.Room model = new LearnSite.Model.Room();
            DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters);
            if (ds.Tables[0].Rows.Count > 0)
            {
                if (ds.Tables[0].Rows[0]["Rid"].ToString() != "")
                {
                    model.Rid = int.Parse(ds.Tables[0].Rows[0]["Rid"].ToString());
                }
                if (ds.Tables[0].Rows[0]["Rhid"].ToString() != "")
                {
                    model.Rhid = int.Parse(ds.Tables[0].Rows[0]["Rhid"].ToString());
                }
                if (ds.Tables[0].Rows[0]["Rgrade"].ToString() != "")
                {
                    model.Rgrade = int.Parse(ds.Tables[0].Rows[0]["Rgrade"].ToString());
                }
                if (ds.Tables[0].Rows[0]["Rclass"].ToString() != "")
                {
                    model.Rclass = int.Parse(ds.Tables[0].Rows[0]["Rclass"].ToString());
                }
                if (ds.Tables[0].Rows[0]["Rset"].ToString() != "")
                {
                    if ((ds.Tables[0].Rows[0]["Rset"].ToString() == "1") || (ds.Tables[0].Rows[0]["Rset"].ToString().ToLower() == "true"))
                    {
                        model.Rset = true;
                    }
                    else
                    {
                        model.Rset = false;
                    }
                }
                model.Rpwd = ds.Tables[0].Rows[0]["Rpwd"].ToString();
                if (ds.Tables[0].Rows[0]["Rlock"].ToString() != "")
                {
                    if ((ds.Tables[0].Rows[0]["Rlock"].ToString() == "1") || (ds.Tables[0].Rows[0]["Rlock"].ToString().ToLower() == "true"))
                    {
                        model.Rlock = true;
                    }
                    else
                    {
                        model.Rlock = false;
                    }
                }
                model.Rip = ds.Tables[0].Rows[0]["Rip"].ToString();
                if (ds.Tables[0].Rows[0]["Rgauge"] != null && ds.Tables[0].Rows[0]["Rgauge"].ToString() != "")
                {
                    if ((ds.Tables[0].Rows[0]["Rgauge"].ToString() == "1") || (ds.Tables[0].Rows[0]["Rgauge"].ToString().ToLower() == "true"))
                    {
                        model.Rgauge = true;
                    }
                    else
                    {
                        model.Rgauge = false;
                    }
                }
                if (ds.Tables[0].Rows[0]["Rclassedit"] != null && ds.Tables[0].Rows[0]["Rclassedit"].ToString() != "")
                {
                    if ((ds.Tables[0].Rows[0]["Rclassedit"].ToString() == "1") || (ds.Tables[0].Rows[0]["Rclassedit"].ToString().ToLower() == "true"))
                    {
                        model.Rclassedit = true;
                    }
                    else
                    {
                        model.Rclassedit = false;
                    }
                }
                if (ds.Tables[0].Rows[0]["Rphotoedit"] != null && ds.Tables[0].Rows[0]["Rphotoedit"].ToString() != "")
                {
                    if ((ds.Tables[0].Rows[0]["Rphotoedit"].ToString() == "1") || (ds.Tables[0].Rows[0]["Rphotoedit"].ToString().ToLower() == "true"))
                    {
                        model.Rphotoedit = true;
                    }
                    else
                    {
                        model.Rphotoedit = false;
                    }
                }
                if (ds.Tables[0].Rows[0]["Rsexedit"] != null && ds.Tables[0].Rows[0]["Rsexedit"].ToString() != "")
                {
                    if ((ds.Tables[0].Rows[0]["Rsexedit"].ToString() == "1") || (ds.Tables[0].Rows[0]["Rsexedit"].ToString().ToLower() == "true"))
                    {
                        model.Rsexedit = true;
                    }
                    else
                    {
                        model.Rsexedit = false;
                    }
                }
                if (ds.Tables[0].Rows[0]["Rnameedit"] != null && ds.Tables[0].Rows[0]["Rnameedit"].ToString() != "")
                {
                    if ((ds.Tables[0].Rows[0]["Rnameedit"].ToString() == "1") || (ds.Tables[0].Rows[0]["Rnameedit"].ToString().ToLower() == "true"))
                    {
                        model.Rnameedit = true;
                    }
                    else
                    {
                        model.Rnameedit = false;
                    }
                }
                return model;
            }
            else
            {
                return null;
            }
        }
        /// <summary>
        /// 得到一个对象实体
        /// </summary>
        public LearnSite.Model.Room GetModel(int Rgrade,int Rclass)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select  top 1 Rid,Rhid,Rgrade,Rclass,Rset,Rpwd,Rlock,Rip,Rgauge,Rclassedit,Rphotoedit,Rsexedit,Rnameedit,Rcid,Ropen,Rseat,Rshare,Rpwdsee,Rgroupshare,Rreg,Rscratch,Rlogin,Rpass,Rlevel,Rpointgame,Rpointmine,Rpwdedit from Room ");
            strSql.Append(" where Rgrade=@Rgrade and Rclass=@Rclass");
            SqlParameter[] parameters = {
					new SqlParameter("@Rgrade", SqlDbType.Int,4),
					new SqlParameter("@Rclass", SqlDbType.Int,4)};
            parameters[0].Value = Rgrade;
            parameters[1].Value = Rclass;

            LearnSite.Model.Room model = new LearnSite.Model.Room();
            DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters);
            if (ds.Tables[0].Rows.Count > 0)
            {
                if (ds.Tables[0].Rows[0]["Rid"].ToString() != "")
                {
                    model.Rid = int.Parse(ds.Tables[0].Rows[0]["Rid"].ToString());
                }
                if (ds.Tables[0].Rows[0]["Rhid"].ToString() != "")
                {
                    model.Rhid = int.Parse(ds.Tables[0].Rows[0]["Rhid"].ToString());
                }
                if (ds.Tables[0].Rows[0]["Rgrade"].ToString() != "")
                {
                    model.Rgrade = int.Parse(ds.Tables[0].Rows[0]["Rgrade"].ToString());
                }
                if (ds.Tables[0].Rows[0]["Rclass"].ToString() != "")
                {
                    model.Rclass = int.Parse(ds.Tables[0].Rows[0]["Rclass"].ToString());
                }
                if (ds.Tables[0].Rows[0]["Rset"].ToString() != "")
                {
                    if ((ds.Tables[0].Rows[0]["Rset"].ToString() == "1") || (ds.Tables[0].Rows[0]["Rset"].ToString().ToLower() == "true"))
                    {
                        model.Rset = true;
                    }
                    else
                    {
                        model.Rset = false;
                    }
                }
                model.Rpwd = ds.Tables[0].Rows[0]["Rpwd"].ToString();
                if (ds.Tables[0].Rows[0]["Rlock"].ToString() != "")
                {
                    if ((ds.Tables[0].Rows[0]["Rlock"].ToString() == "1") || (ds.Tables[0].Rows[0]["Rlock"].ToString().ToLower() == "true"))
                    {
                        model.Rlock = true;
                    }
                    else
                    {
                        model.Rlock = false;
                    }
                }
                model.Rip = ds.Tables[0].Rows[0]["Rip"].ToString();
                if (ds.Tables[0].Rows[0]["Rgauge"] != null && ds.Tables[0].Rows[0]["Rgauge"].ToString() != "")
                {
                    if ((ds.Tables[0].Rows[0]["Rgauge"].ToString() == "1") || (ds.Tables[0].Rows[0]["Rgauge"].ToString().ToLower() == "true"))
                    {
                        model.Rgauge = true;
                    }
                    else
                    {
                        model.Rgauge = false;
                    }
                }
                if (ds.Tables[0].Rows[0]["Rclassedit"] != null && ds.Tables[0].Rows[0]["Rclassedit"].ToString() != "")
                {
                    if ((ds.Tables[0].Rows[0]["Rclassedit"].ToString() == "1") || (ds.Tables[0].Rows[0]["Rclassedit"].ToString().ToLower() == "true"))
                    {
                        model.Rclassedit = true;
                    }
                    else
                    {
                        model.Rclassedit = false;
                    }
                }
                if (ds.Tables[0].Rows[0]["Rphotoedit"] != null && ds.Tables[0].Rows[0]["Rphotoedit"].ToString() != "")
                {
                    if ((ds.Tables[0].Rows[0]["Rphotoedit"].ToString() == "1") || (ds.Tables[0].Rows[0]["Rphotoedit"].ToString().ToLower() == "true"))
                    {
                        model.Rphotoedit = true;
                    }
                    else
                    {
                        model.Rphotoedit = false;
                    }
                }
                if (ds.Tables[0].Rows[0]["Rsexedit"] != null && ds.Tables[0].Rows[0]["Rsexedit"].ToString() != "")
                {
                    if ((ds.Tables[0].Rows[0]["Rsexedit"].ToString() == "1") || (ds.Tables[0].Rows[0]["Rsexedit"].ToString().ToLower() == "true"))
                    {
                        model.Rsexedit = true;
                    }
                    else
                    {
                        model.Rsexedit = false;
                    }
                }
                if (ds.Tables[0].Rows[0]["Rnameedit"] != null && ds.Tables[0].Rows[0]["Rnameedit"].ToString() != "")
                {
                    if ((ds.Tables[0].Rows[0]["Rnameedit"].ToString() == "1") || (ds.Tables[0].Rows[0]["Rnameedit"].ToString().ToLower() == "true"))
                    {
                        model.Rnameedit = true;
                    }
                    else
                    {
                        model.Rnameedit = false;
                    }
                }
                if (ds.Tables[0].Rows[0]["Rcid"].ToString() != "")
                {
                    model.Rcid = int.Parse(ds.Tables[0].Rows[0]["Rcid"].ToString());
                }
                if (ds.Tables[0].Rows[0]["Ropen"] != null && ds.Tables[0].Rows[0]["Ropen"].ToString() != "")
                {
                    if ((ds.Tables[0].Rows[0]["Ropen"].ToString() == "1") || (ds.Tables[0].Rows[0]["Ropen"].ToString().ToLower() == "true"))
                    {
                        model.Ropen = true;
                    }
                    else
                    {
                        model.Ropen = false;
                    }
                }
                if (ds.Tables[0].Rows[0]["Rseat"].ToString() != "")
                {
                    model.Rseat = int.Parse(ds.Tables[0].Rows[0]["Rseat"].ToString());
                }
                if (ds.Tables[0].Rows[0]["Rshare"] != null && ds.Tables[0].Rows[0]["Rshare"].ToString() != "")
                {
                    if ((ds.Tables[0].Rows[0]["Rshare"].ToString() == "1") || (ds.Tables[0].Rows[0]["Rshare"].ToString().ToLower() == "true"))
                    {
                        model.Rshare = true;
                    }
                    else
                    {
                        model.Rshare = false;
                    }
                }
                if (ds.Tables[0].Rows[0]["Rpwdsee"] != null && ds.Tables[0].Rows[0]["Rpwdsee"].ToString() != "")
                {
                    if ((ds.Tables[0].Rows[0]["Rpwdsee"].ToString() == "1") || (ds.Tables[0].Rows[0]["Rpwdsee"].ToString().ToLower() == "true"))
                    {
                        model.Rpwdsee = true;
                    }
                    else
                    {
                        model.Rpwdsee = false;
                    }
                }
                if (ds.Tables[0].Rows[0]["Rgroupshare"] != null && ds.Tables[0].Rows[0]["Rgroupshare"].ToString() != "")
                {
                    if ((ds.Tables[0].Rows[0]["Rgroupshare"].ToString() == "1") || (ds.Tables[0].Rows[0]["Rgroupshare"].ToString().ToLower() == "true"))
                    {
                        model.Rgroupshare = true;
                    }
                    else
                    {
                        model.Rgroupshare = false;
                    }
                }

                if (ds.Tables[0].Rows[0]["Rreg"] != null && ds.Tables[0].Rows[0]["Rreg"].ToString() != "")
                {
                    if ((ds.Tables[0].Rows[0]["Rreg"].ToString() == "1") || (ds.Tables[0].Rows[0]["Rreg"].ToString().ToLower() == "true"))
                    {
                        model.Rreg = true;
                    }
                    else
                    {
                        model.Rreg = false;
                    }
                }

                if (ds.Tables[0].Rows[0]["Rscratch"] != null && ds.Tables[0].Rows[0]["Rscratch"].ToString() != "")
                {
                    if ((ds.Tables[0].Rows[0]["Rscratch"].ToString() == "1") || (ds.Tables[0].Rows[0]["Rscratch"].ToString().ToLower() == "true"))
                    {
                        model.Rscratch = true;
                    }
                    else
                    {
                        model.Rscratch = false;
                    }
                }

                if (ds.Tables[0].Rows[0]["Rlogin"] != null && ds.Tables[0].Rows[0]["Rlogin"].ToString() != "")
                {
                    if ((ds.Tables[0].Rows[0]["Rlogin"].ToString() == "1") || (ds.Tables[0].Rows[0]["Rlogin"].ToString().ToLower() == "true"))
                    {
                        model.Rlogin = true;
                    }
                    else
                    {
                        model.Rlogin = false;
                    }
                }
                if (ds.Tables[0].Rows[0]["Rpass"] != null && ds.Tables[0].Rows[0]["Rpass"].ToString() != "")
                {
                    if ((ds.Tables[0].Rows[0]["Rpass"].ToString() == "1") || (ds.Tables[0].Rows[0]["Rpass"].ToString().ToLower() == "true"))
                    {
                        model.Rpass = true;
                    }
                    else
                    {
                        model.Rpass = false;
                    }
                }
                if (ds.Tables[0].Rows[0]["Rlevel"] != null && ds.Tables[0].Rows[0]["Rlevel"].ToString() != "")
                {
                    if ((ds.Tables[0].Rows[0]["Rlevel"].ToString() == "1") || (ds.Tables[0].Rows[0]["Rlevel"].ToString().ToLower() == "true"))
                    {
                        model.Rlevel = true;
                    }
                    else
                    {
                        model.Rlevel = false;
                    }
                }
                if (ds.Tables[0].Rows[0]["Rpointgame"] != null && ds.Tables[0].Rows[0]["Rpointgame"].ToString() != "")
                {
                    model.Rpointgame = (ds.Tables[0].Rows[0]["Rpointgame"].ToString() == "1") || (ds.Tables[0].Rows[0]["Rpointgame"].ToString().ToLower() == "true");
                }
                if (ds.Tables[0].Rows[0]["Rpointmine"] != null && ds.Tables[0].Rows[0]["Rpointmine"].ToString() != "")
                {
                    model.Rpointmine = (ds.Tables[0].Rows[0]["Rpointmine"].ToString() == "1") || (ds.Tables[0].Rows[0]["Rpointmine"].ToString().ToLower() == "true");
                }
                if (ds.Tables[0].Rows[0]["Rpwdedit"] != null && ds.Tables[0].Rows[0]["Rpwdedit"].ToString() != "")
                {
                    model.Rpwdedit = (ds.Tables[0].Rows[0]["Rpwdedit"].ToString() == "1") || (ds.Tables[0].Rows[0]["Rpwdedit"].ToString().ToLower() == "true");
                }
                return model;
            }
            else
            {
                return null;
            }
        }

		/// <summary>
		/// 获得数据列表
		/// </summary>
		public DataSet GetList(string strWhere)
		{
			StringBuilder strSql=new StringBuilder();
            strSql.Append("select Rid,Rhid,Rgrade,Rclass,Rset,Rpwd,Rlock,Rip,Rgauge ");
			strSql.Append(" FROM Room order by Rgrade,Rclass");
			if(strWhere.Trim()!="")
			{
				strSql.Append(" where "+strWhere);
			}
            return DbHelperSQL.Query(strSql.ToString());
		}

        /// <summary>
        /// 获取闯关控制值
        /// </summary>
        /// <param name="Rgrade"></param>
        /// <param name="Rclass"></param>
        /// <returns></returns>
        public bool GetRpass(int Rgrade, int Rclass)
        {
            string mysql = "select Rpass from Room where Rgrade=" + Rgrade + " and Rclass=" + Rclass;
            string findstr = DbHelperSQL.FindString(mysql);
            if (findstr == "1" || findstr.ToLower() == "true")
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 更新闯关控制
        /// </summary>
        /// <param name="Rgrade"></param>
        /// <param name="Rclass"></param>
        /// <param name="RPass"></param>
        public void UpdateRpass(int Rgrade, int Rclass, bool Rpass)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update Room set ");
            strSql.Append("Rpass=@Rpass");
            strSql.Append(" where Rgrade=@Rgrade and Rclass=@Rclass");
            SqlParameter[] parameters = {
					new SqlParameter("@Rgrade", SqlDbType.Int,4),
					new SqlParameter("@Rclass", SqlDbType.Int,4),
					new SqlParameter("@Rpass", SqlDbType.Bit,1)};
            parameters[0].Value = Rgrade;
            parameters[1].Value = Rclass;
            parameters[2].Value = Rpass;

            DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
        }

        /// <summary>
        /// 按班级设置学生顶栏「游戏中心」入口开关
        /// </summary>
        public void UpdateRpointgame(int Rgrade, int Rclass, bool Rpointgame)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update Room set ");
            strSql.Append("Rpointgame=@Rpointgame");
            strSql.Append(" where Rgrade=@Rgrade and Rclass=@Rclass");
            SqlParameter[] parameters = {
					new SqlParameter("@Rgrade", SqlDbType.Int,4),
					new SqlParameter("@Rclass", SqlDbType.Int,4),
					new SqlParameter("@Rpointgame", SqlDbType.Bit,1)};
            parameters[0].Value = Rgrade;
            parameters[1].Value = Rclass;
            parameters[2].Value = Rpointgame;

            DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
        }

        /// <summary>
        /// 按班级设置学生顶栏「我的积分」入口开关
        /// </summary>
        public void UpdateRpointmine(int Rgrade, int Rclass, bool Rpointmine)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update Room set ");
            strSql.Append("Rpointmine=@Rpointmine");
            strSql.Append(" where Rgrade=@Rgrade and Rclass=@Rclass");
            SqlParameter[] parameters = {
					new SqlParameter("@Rgrade", SqlDbType.Int,4),
					new SqlParameter("@Rclass", SqlDbType.Int,4),
					new SqlParameter("@Rpointmine", SqlDbType.Bit,1)};
            parameters[0].Value = Rgrade;
            parameters[1].Value = Rclass;
            parameters[2].Value = Rpointmine;

            DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
        }

        /// <summary>
        /// 按教师同步班级开关：同一教师名下所有班级一起更新（当前班级行 Rhid 为空时也能更新到）
        /// 列名只允许白名单，避免拼接注入。
        /// </summary>
        public void UpdateSwitchByTeacher(string column, int Rhid, int Rgrade, int Rclass, bool value)
        {
            string[] allowColumns = new string[] {
                "Rscratch", "Rgauge", "Rlevel", "Rlock", "Rpass", "Ropen",
                "Rnavpos", "Rpwdsee", "Rlogin", "Rstuask", "Rpointgame", "Rpointmine",
                // 网盘总开关与小组网盘：按教师同步到所有任教班级
                "Rshare", "Rgroupshare",
                // 9 个「全局类」开关（原 website.xml，现按教师同步到所有任教班级）
                "Rpreclasscheck", "Rgames", "Rgroupchat", "Raichat",
                "Rstudentpanel", "Rtyping", "Rsummary", "Rhonors", "Rleadercheck",
                // 「已学显分」：myinfo 已学学案的学习进度列显示分值
                "Rshowscore"
            };
            if (Array.IndexOf(allowColumns, column) < 0)
                return;
            // 未执行迁移（列不存在）时直接返回，避免整个页面报 SQL 错误
            if (!DbHelperSQL.ColumnExists("Room", column))
                return;

            StringBuilder strSql = new StringBuilder();
            strSql.Append("update Room set " + column + "=@value");
            // Rhid<=0 时只更新当前班级，避免误伤 Rhid=0 的未分配班级
            strSql.Append(" where (@Rhid > 0 and Rhid=@Rhid) or (Rgrade=@Rgrade and Rclass=@Rclass)");
            SqlParameter[] parameters = {
					new SqlParameter("@Rhid", SqlDbType.Int,4),
					new SqlParameter("@Rgrade", SqlDbType.Int,4),
					new SqlParameter("@Rclass", SqlDbType.Int,4),
					new SqlParameter("@value", SqlDbType.Bit,1)};
            parameters[0].Value = Rhid;
            parameters[1].Value = Rgrade;
            parameters[2].Value = Rclass;
            parameters[3].Value = value;

            DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
        }

        /// <summary>
        /// 一次读取某班级的 8 个「全局类」开关。
        /// 返回字典中缺失的键（含整行为 NULL、无房间记录、未执行迁移）表示"本班未设置"，
        /// 由调用方回落 website.xml 的原全局值。
        /// </summary>
        public System.Collections.Generic.Dictionary<string, bool?> GetGlobalSwitches(int Rgrade, int Rclass)
        {
            System.Collections.Generic.Dictionary<string, bool?> result = new System.Collections.Generic.Dictionary<string, bool?>();
            string[] columns = new string[] {
                "Rpreclasscheck", "Rgames", "Rgroupchat", "Raichat",
                "Rstudentpanel", "Rtyping", "Rsummary", "Rhonors", "Rleadercheck"
            };
            try
            {
                if (!DbHelperSQL.ColumnExists("Room", columns[0]))
                {
                    return result;
                }
                StringBuilder strSql = new StringBuilder();
                strSql.Append("select top 1 " + string.Join(",", columns) + " from Room ");
                strSql.Append(" where Rgrade=@Rgrade and Rclass=@Rclass");
                SqlParameter[] parameters = {
						new SqlParameter("@Rgrade", SqlDbType.Int,4),
						new SqlParameter("@Rclass", SqlDbType.Int,4)};
                parameters[0].Value = Rgrade;
                parameters[1].Value = Rclass;

                DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters);
                if (ds.Tables[0].Rows.Count == 0)
                {
                    return result;
                }
                DataRow row = ds.Tables[0].Rows[0];
                for (int i = 0; i < columns.Length; i++)
                {
                    if (row[i] == null || row[i] == DBNull.Value)
                    {
                        continue;
                    }
                    result[columns[i]] = Convert.ToBoolean(row[i]);
                }
            }
            catch
            {
                // 读不到就按"未设置"处理，让调用方回落 website.xml
            }
            return result;
        }

        /// <summary>
        /// 更新Rstuask（学案页右下角「我有问题」浮窗开关，按班级）
        /// </summary>
        public void UpdateRstuask(int Rgrade, int Rclass, bool Rstuask)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update Room set ");
            strSql.Append("Rstuask=@Rstuask");
            strSql.Append(" where Rgrade=@Rgrade and Rclass=@Rclass");
            SqlParameter[] parameters = {
					new SqlParameter("@Rgrade", SqlDbType.Int,4),
					new SqlParameter("@Rclass", SqlDbType.Int,4),
					new SqlParameter("@Rstuask", SqlDbType.Bit,1)};
            parameters[0].Value = Rgrade;
            parameters[1].Value = Rclass;
            parameters[2].Value = Rstuask;

            DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
        }

        /// <summary>
        /// 某班级是否显示学案页「我有问题」浮窗（默认关闭：无房间记录或未设置时按关闭处理）
        /// </summary>
        public bool IsRstuask(int Rgrade, int Rclass)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select Rstuask from Room ");
            strSql.Append(" where Rgrade=@Rgrade and Rclass=@Rclass");
            SqlParameter[] parameters = {
					new SqlParameter("@Rgrade", SqlDbType.Int,4),
					new SqlParameter("@Rclass", SqlDbType.Int,4)};
            parameters[0].Value = Rgrade;
            parameters[1].Value = Rclass;

            object value = DbHelperSQL.GetSingle(strSql.ToString(), parameters);
            if (value == null || value == DBNull.Value)
            {
                return false;
            }
            return Convert.ToBoolean(value);
        }

        /// <summary>
        /// 某班级是否开启「已学显分」：myinfo 已学学案的学习进度列显示分值。
        /// 默认关闭（无房间记录、列为空或未迁移都按关闭处理）。
        /// </summary>
        public bool IsRshowscore(int Rgrade, int Rclass)
        {
            try
            {
                if (!DbHelperSQL.ColumnExists("Room", "Rshowscore"))
                {
                    return false;
                }
                StringBuilder strSql = new StringBuilder();
                strSql.Append("select Rshowscore from Room ");
                strSql.Append(" where Rgrade=@Rgrade and Rclass=@Rclass");
                SqlParameter[] parameters = {
						new SqlParameter("@Rgrade", SqlDbType.Int,4),
						new SqlParameter("@Rclass", SqlDbType.Int,4)};
                parameters[0].Value = Rgrade;
                parameters[1].Value = Rclass;

                object value = DbHelperSQL.GetSingle(strSql.ToString(), parameters);
                if (value == null || value == DBNull.Value)
                {
                    return false;
                }
                return Convert.ToBoolean(value);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 教师推送栏目给学生：记录栏目Id并刷新推送时间，学生端轮询比对"栏目Id@推送时间"是否为新一次推送
        /// </summary>
        public void UpdateRlid(int Rgrade, int Rclass, int Rlid)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update Room set ");
            strSql.Append("Rlid=@Rlid, Rpushtime=getdate() ");
            strSql.Append(" where Rgrade=@Rgrade and Rclass=@Rclass");
            SqlParameter[] parameters = {
					new SqlParameter("@Rgrade", SqlDbType.Int,4),
					new SqlParameter("@Rclass", SqlDbType.Int,4),
					new SqlParameter("@Rlid", SqlDbType.Int,4)};
            parameters[0].Value = Rgrade;
            parameters[1].Value = Rclass;
            parameters[2].Value = Rlid;

            DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
        }

        /// <summary>
        /// 读取本班推送状态：Rlid(推送栏目Id)、Rcid(本次课学案Id，为空表示未上课)、Rpushtime(推送时间)
        /// </summary>
        public DataSet GetRlidState(int Rgrade, int Rclass)
        {
            string mysql = "select top 1 Rlid,Rcid,Rpushtime from Room where Rgrade=" + Rgrade + " and Rclass=" + Rclass;
            return DbHelperSQL.Query(mysql);
        }

        /// <summary>
        /// 读取本班"学生导航栏目位置"：0=顶部（默认），1=左侧
        /// 未执行迁移（Rnavpos 列不存在）时按默认值 0 处理
        /// </summary>
        public int GetRnavpos(int Rgrade, int Rclass)
        {
            if (!DbHelperSQL.ColumnExists("Room", "Rnavpos"))
            {
                return 0;
            }
            string mysql = "select Rnavpos from Room where Rgrade=" + Rgrade + " and Rclass=" + Rclass;
            string findstr = DbHelperSQL.FindString(mysql);
            int navpos;
            if (int.TryParse(findstr, out navpos))
            {
                return navpos;
            }
            return 0;
        }

        /// <summary>
        /// 更新本班"学生导航栏目位置"：0=顶部，1=左侧
        /// </summary>
        public void UpdateRnavpos(int Rgrade, int Rclass, int Rnavpos)
        {
            if (!DbHelperSQL.ColumnExists("Room", "Rnavpos"))
            {
                return;
            }
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update Room set ");
            strSql.Append("Rnavpos=@Rnavpos ");
            strSql.Append(" where Rgrade=@Rgrade and Rclass=@Rclass");
            SqlParameter[] parameters = {
					new SqlParameter("@Rgrade", SqlDbType.Int,4),
					new SqlParameter("@Rclass", SqlDbType.Int,4),
					new SqlParameter("@Rnavpos", SqlDbType.Int,4)};
            parameters[0].Value = Rgrade;
            parameters[1].Value = Rclass;
            parameters[2].Value = Rnavpos;

            DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
        }
        /// <summary>
        /// 获取互评控制值
        /// </summary>
        /// <param name="Rgrade"></param>
        /// <param name="Rclass"></param>
        /// <returns></returns>
        public bool GetRgauge(int Rgrade, int Rclass)
        {
            string mysql = "select Rgauge from Room where Rgrade="+Rgrade+" and Rclass="+Rclass;
            string findstr = DbHelperSQL.FindString(mysql);
            if (findstr == "1" || findstr.ToLower() == "true")
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        /// <summary>
        /// 更新互评控制
        /// </summary>
        /// <param name="Rgrade"></param>
        /// <param name="Rclass"></param>
        /// <param name="Rgauge"></param>
        public void UpdateMyRgauge(int Rgrade, int Rclass, bool Rgauge)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update Room set ");
            strSql.Append("Rgauge=@Rgauge");
            strSql.Append(" where Rgrade=@Rgrade and Rclass=@Rclass");
            SqlParameter[] parameters = {
					new SqlParameter("@Rgrade", SqlDbType.Int,4),
					new SqlParameter("@Rclass", SqlDbType.Int,4),
					new SqlParameter("@Rgauge", SqlDbType.Bit,1)};
            parameters[0].Value = Rgrade;
            parameters[1].Value = Rclass;
            parameters[2].Value = Rgauge;

            DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
        }
        public void UpdateMyRlevel(int Rgrade, int Rclass, bool Rlevel)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update Room set ");
            strSql.Append("Rlevel=@Rlevel");
            strSql.Append(" where Rgrade=@Rgrade and Rclass=@Rclass");
            SqlParameter[] parameters = {
                new SqlParameter("@Rgrade", SqlDbType.Int,4),
                new SqlParameter("@Rclass", SqlDbType.Int,4),
                new SqlParameter("@Rlevel", SqlDbType.Bit,1)};
            parameters[0].Value = Rgrade;
            parameters[1].Value = Rclass;
            parameters[2].Value = Rlevel;
            DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
        }
        public bool GetRlevel(int Rgrade, int Rclass)
        {
            string mysql = "select Rlevel from Room where Rgrade=" + Rgrade + " and Rclass=" + Rclass;
            string findstr = DbHelperSQL.FindString(mysql);
            if (findstr == "1" || findstr.ToLower() == "true")
                return true;
            return false;
        }
        /// <summary>
        /// 班级编程控制开关
        /// </summary>
        /// <param name="Rgrade"></param>
        /// <param name="Rclass"></param>
        /// <param name="Rscratch"></param>
        public void UpdateMyRscratch(int Rgrade, int Rclass, bool Rscratch)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update Room set ");
            strSql.Append("Rscratch=@Rscratch");
            strSql.Append(" where Rgrade=@Rgrade and Rclass=@Rclass");
            SqlParameter[] parameters = {
					new SqlParameter("@Rgrade", SqlDbType.Int,4),
					new SqlParameter("@Rclass", SqlDbType.Int,4),
					new SqlParameter("@Rscratch", SqlDbType.Bit,1)};
            parameters[0].Value = Rgrade;
            parameters[1].Value = Rclass;
            parameters[2].Value = Rscratch;

            DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
        }        
        /// <summary>
        /// 允许本班单独个人模式登录开关
        /// </summary>
        /// <param name="Rgrade"></param>
        /// <param name="Rclass"></param>
        /// <param name="Rlogin"></param>
        public void UpdateMyRlogin(int Rgrade, int Rclass, bool Rlogin)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update Room set ");
            strSql.Append("Rlogin=@Rlogin");
            strSql.Append(" where Rgrade=@Rgrade and Rclass=@Rclass");
            SqlParameter[] parameters = {
					new SqlParameter("@Rgrade", SqlDbType.Int,4),
					new SqlParameter("@Rclass", SqlDbType.Int,4),
					new SqlParameter("@Rlogin", SqlDbType.Bit,1)};
            parameters[0].Value = Rgrade;
            parameters[1].Value = Rclass;
            parameters[2].Value = Rlogin;

            DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
        }

        /// <summary>
        /// 获得指定Rhid的班级数据列表(年级班级别名为Rgradeclass
        /// </summary>
        public DataSet GetMyClassList(int Rhid)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select Rid,Rhid,(STR(Rgrade)+'.'+STR(Rclass)) as Rgradeclass,Rset,Rpwd,Rlock,Rip,Rgauge,Rreg ");
            strSql.Append(" FROM Room ");
            strSql.Append(" where Rhid=@Rhid order by Rgrade,Rclass");
            SqlParameter[] parameters = {
					new SqlParameter("@Rhid", SqlDbType.Int,4)};
            parameters[0].Value = Rhid;

            return DbHelperSQL.Query(strSql.ToString(),parameters);
        }

        /// <summary>
        /// 获得指定Rhid的班级数据列表(Rgrade,Rclass
        /// </summary>
        public DataTable GetMyGradeClass(int Rhid)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select Rgrade,Rclass ");
            strSql.Append(" FROM Room ");
            strSql.Append(" where Rhid=@Rhid order by Rgrade,Rclass");
            SqlParameter[] parameters = {
					new SqlParameter("@Rhid", SqlDbType.Int,4)};
            parameters[0].Value = Rhid;

            return DbHelperSQL.Query(strSql.ToString(), parameters).Tables[0];
        }

        /// <summary>
        /// 获取当前教师正在上课的班级（Rset=1）
        /// </summary>
        /// <param name="Rhid">教师ID</param>
        /// <returns>返回年级和班级的DataTable</returns>
        public DataTable GetCurrentTeachingClass(int Rhid)
        {
            StringBuilder strSql = new StringBuilder();
            // v62 / T2：必须带出 Rcid（本班正在上的学案），否则 start.aspx 只能落回列表第一项，
            //           表现为「切页回来班级对、学案不对」。
            strSql.Append("select Rgrade,Rclass,Rcid ");
            strSql.Append(" FROM Room ");
            strSql.Append(" where Rhid=@Rhid and Rset=1 order by Rgrade,Rclass");
            SqlParameter[] parameters = {
					new SqlParameter("@Rhid", SqlDbType.Int,4)};
            parameters[0].Value = Rhid;

            return DbHelperSQL.Query(strSql.ToString(), parameters).Tables[0];
        }

        /// <summary>
        /// 查询是否有任教班级
        /// </summary>
        /// <param name="Rhid"></param>
        /// <returns></returns>
        public bool ExistMyClass(int Rhid)
        {
            string mysql = "select count(1) Rid from Room where Rhid="+Rhid;
            return DbHelperSQL.Exists(mysql);
        }
		/// <summary>
		/// 获得前几行数据
		/// </summary>
		public DataSet GetList(int Top,string strWhere,string filedOrder)
		{
			StringBuilder strSql=new StringBuilder();
			strSql.Append("select ");
			if(Top>0)
			{
				strSql.Append(" top "+Top.ToString());
			}
            strSql.Append(" Rid,Rhid,Rgrade,Rclass,Rset,Rpwd,Rlock,Rip,Rgauge ");
			strSql.Append(" FROM Room ");
			if(strWhere.Trim()!="")
			{
				strSql.Append(" where "+strWhere);
			}
			strSql.Append(" order by " + filedOrder);
            return DbHelperSQL.Query(strSql.ToString());
		}
        /// <summary>
        /// 从年级表中获得不重复的年级
        /// </summary>
        /// <returns></returns>
        public DataSet GetFindGrade()
        {
            string strSql = "select distinct Rgrade FROM Room Where Rset=1 order by Rgrade";            
            DataSet ds = DbHelperSQL.Query(strSql);
            int dscount = ds.Tables[0].Rows.Count;
            if (dscount == 0)
            {
                strSql = "select distinct Rgrade FROM Room  order by Rgrade";
                ds = DbHelperSQL.Query(strSql);
                dscount = ds.Tables[0].Rows.Count;
                if (dscount == 0)
                {
                    ds = NewGrade();
                }
            }
            return ds;
        }

        /// <summary>
        /// 从年级表中获得不重复的年级
        /// </summary>
        /// <returns></returns>
        public DataSet GetGrade(int Rhid)
        {
            string strSql = "select distinct Rgrade FROM Room order by Rgrade";

            string mysql = "select count(1) from Room where Rhid=" + Rhid;
            if (DbHelperSQL.Exists(mysql))
            {
                strSql = "select distinct Rgrade FROM Room where Rhid=" + Rhid + " order by Rgrade asc";
            }

            DataSet ds = DbHelperSQL.Query(strSql);
            int dscount = ds.Tables[0].Rows.Count;
            if (dscount == 0)
            {
                ds = NewGrade();
            }
            return ds;
        }
        /// <summary>
        /// 学案年级列表专用，显示教过的年级及当前班级列表中的年级
        /// </summary>
        /// <returns></returns>
        public DataTable GetAllCourseGrade()
        {
            string strSql = "select distinct Rgrade FROM Room order by Rgrade";
            DataSet ds = DbHelperSQL.Query(strSql);
            string mysql = "select distinct Cobj as Rgrade from Courses where Cdelete=0 order by Cobj";
            DataSet dscs = DbHelperSQL.Query(mysql);
            ds.Tables[0].Merge(dscs.Tables[0]);
            DataTable newdt = ds.Tables[0].DefaultView.ToTable(true, "Rgrade");
            newdt.DefaultView.Sort = "Rgrade asc";
            ds.Dispose();
            dscs.Dispose();
            int dscount = newdt.Rows.Count;
            if (dscount == 0)
            {
                newdt = NewGrade().Tables[0];
            }
            return newdt;
        }
        /// <summary>
        /// 从年级表中获得不重复的所有年级
        /// </summary>
        /// <returns></returns>
        public DataSet GetAllGrade()
        {
            string strSql = "select distinct Rgrade FROM Room order by Rgrade";
            DataSet ds = DbHelperSQL.Query(strSql);            
            int dscount = ds.Tables[0].Rows.Count;
            if (dscount == 0)
            {
                ds = NewGrade();
            }
            return ds;
        }

        /// <summary>
        /// 从年级表中获得不重复的所有可注册年级
        /// </summary>
        /// <returns></returns>
        public DataSet GetAllRegGrade()
        {
            string strSql = "select distinct Rgrade FROM Room Where Rreg=1 order by Rgrade";
            return DbHelperSQL.Query(strSql);
        }
        /// <summary>
        /// 从年级表中获得不重复的班级，限制所教班级
        /// </summary>
        /// <returns></returns>
        public DataSet GetFindClass()
        {
            string strSql = "select distinct Rclass FROM Room where Rset=1 order by Rclass";

            DataSet ds = DbHelperSQL.Query(strSql);
            int dscount = ds.Tables[0].Rows.Count;
            if (dscount == 0)
            {
                strSql = "select distinct Rclass FROM Room order by Rclass";
                ds = DbHelperSQL.Query(strSql);
                dscount = ds.Tables[0].Rows.Count;
                if (dscount == 0)
                {
                    ds = Newclass();
                }
            }
            return ds;
        }


        /// <summary>
        /// 从下拉列表框中选取年级后重新获得不重复的班级，限制所教班级
        /// </summary>
        /// <returns></returns>
        public DataSet GetLimitClass(int Rgrade)
        {
            string strSql = "select distinct Rclass FROM Room order by Rclass";

            if (HttpContext.Current.Request.Cookies[LearnSite.Common.CookieHelp.teaCookieNname] != null)
            {
                Model.TeaCook tcook = new Model.TeaCook();
                int Rhid = tcook.Hid;

                string mysql = "select count(1) from Room where Rhid=" + Rhid;
                if (DbHelperSQL.Exists(mysql))
                {
                    strSql = "select distinct Rclass FROM Room where Rhid=" + Rhid + " and Rgrade="+Rgrade+" order by Rclass asc ";
                }
            }

            DataSet ds = DbHelperSQL.Query(strSql);
            int dscount = ds.Tables[0].Rows.Count;
            if (dscount == 0)
            {
                ds = Newclass();
            }
            return ds;
        }

        /// <summary>
        /// 从下拉列表框中选取年级后重新获得不重复的所有班级，不限制
        /// </summary>
        /// <returns></returns>
        public DataSet GetAllClass()
        {
            string strSql = "select distinct Rclass FROM Room order by Rclass asc ";
            DataSet ds = DbHelperSQL.Query(strSql);
            int dscount = ds.Tables[0].Rows.Count;
            if (dscount == 0)
            {
                ds = Newclass();
            }
            return ds;
        }

        /// <summary>
        /// 从下拉列表框中选取年级后重新获得不重复的所有班级，不限制
        /// </summary>
        /// <returns></returns>
        public DataSet GetLimitAllClass(int Rgrade)
        {
            string strSql = "select distinct Rclass FROM Room where  Rgrade=" + Rgrade + " order by Rclass asc ";
            DataSet ds = DbHelperSQL.Query(strSql);
            int dscount = ds.Tables[0].Rows.Count;
            if (dscount == 0)
            {
                ds = Newclass();
            }
            return ds;
        }
        /// <summary>
        /// 获取可注册班级
        /// </summary>
        /// <returns></returns>
        public DataSet GetRegClass(int Rgrade)
        {
            string strSql = "select distinct Rclass FROM Room where  Rgrade=" + Rgrade + " and Rreg=1 order by Rclass asc ";
            return DbHelperSQL.Query(strSql);
        }
        /// <summary>
        /// 将要上课班级设置，方便学生查询账号，返回设置密码(3位)
        /// </summary>
        /// <param name="Rgrade"></param>
        /// <param name="Rclass"></param>
        public string TeachingRoomSet(int Rhid, int Rgrade, int Rclass, int pwdlen)
        {
            string Rpwd =LearnSite.Common.WordProcess.GenerateRandomNum(pwdlen);
            string mysql = "UPDATE Room SET Rset=0,Rpwd=''  WHERE Rhid="+Rhid;
            DbHelperSQL.ExecuteSql(mysql);
            System.Threading.Thread.Sleep(500);
            string sql = "UPDATE Room SET Rset=1,Rpwd='" + Rpwd +"', Rhid="+Rhid+" WHERE Rgrade=" + Rgrade + " and  Rclass=" + Rclass;
            DbHelperSQL.ExecuteSql(sql);
           // string strsql = "UPDATE Students SET Spwd='" + Rpwd + "'  WHERE Sgrade=" + Rgrade + " and  Sclass=" + Rclass;
           // DbHelperSQL.ExecuteSql(strsql);

            // 自动补签功能：为今天已签到但课程信息为空的学生补充课程信息
            AutoFillSigninCourseInfo(Rgrade, Rclass);

            return Rpwd;
        }

        /// <summary>
        /// 自动补签功能：为今天已签到但课程信息为空的学生补充课程信息
        /// 当教师点击"开始上课"后，自动将当前班级今天已签到但Qcid=0的学生补充课程信息
        /// </summary>
        /// <param name="Rgrade">年级</param>
        /// <param name="Rclass">班级</param>
        private void AutoFillSigninCourseInfo(int Rgrade, int Rclass)
        {
            try
            {
                DateTime today = DateTime.Now;
                int year = today.Year;
                int month = today.Month;
                int day = today.Day;

                // 获取当前班级的当前课程ID
                BLL.Room rbll = new BLL.Room();
                string cidStr = rbll.GetRcid(Rgrade, Rclass);

                if (!string.IsNullOrEmpty(cidStr))
                {
                    int cid = Int32.Parse(cidStr);

                    // 获取课程的标题
                    BLL.Courses cbll = new BLL.Courses();
                    Model.Courses courseModel = cbll.GetModel(cid);
                    string ctitle = courseModel != null ? courseModel.Ctitle : "";

                    // 获取当前时间对应的课时（节次，按班级年级对应的学段作息）
                    string csession = LearnSite.Common.TimeSlotHelper.GetCurrentTimeSlot(Rgrade);

                    // 查询今天已签到但Qcid=0的学生，并批量更新
                    // 注意：只更新今天还没有课程信息的签到记录（Qcid=0且Qtitle和Qsession为空）
                    string updateSql = string.Format(@"
                        UPDATE Signin
                        SET Qcid = {0}, Qtitle = '{1}', Qsession = '{2}'
                        WHERE Qgrade = {3} AND Qclass = {4}
                          AND Qyear = {5} AND Qmonth = {6} AND Qday = {7}
                          AND Qcid = 0
                          AND (Qtitle = '' OR Qtitle IS NULL)
                          AND (Qsession = '' OR Qsession IS NULL)",
                        cid,
                        ctitle.Replace("'", "''"), // 转义单引号
                        csession.Replace("'", "''"), // 转义单引号
                        Rgrade,
                        Rclass,
                        year,
                        month,
                        day);

                    DbHelperSQL.ExecuteSql(updateSql);
                }
            }
            catch (Exception ex)
            {
                // 记录错误日志但不影响主流程
                // LearnSite.Common.LogHelper.WriteLog("自动补签失败：" + ex.Message);
            }
        }
        /// <summary>
        /// 根据年级范围和班级最大值，循环生成所有班级数
        /// </summary>
        /// <param name="RgradeMin"></param>
        /// <param name="RgradeMax"></param>
        /// <param name="RclassMax"></param>
        public void CreateRoom(int RgradeMin, int RgradeMax, int RclassMax)
        {
            for (int i = RgradeMin; i < RgradeMax + 1; i++)
            {
                for (int j = 1; j < RclassMax + 1; j++)
                {
                    int Rgrade = i;
                    int Rclass = j;
                    AddRoom(Rgrade, Rclass);
                }            
            }        
        }
        /// <summary>
        /// 构建模拟年级dataset
        /// </summary>
        /// <returns></returns>
        private DataSet NewGrade()
        { 
            DataSet ds=new DataSet();
            ds.Tables.Add();
            ds.Tables[0].TableName = "gradetable";
            ds.Tables[0].Columns.Add("Rgrade");
            DataRow row;
            row = ds.Tables[0].NewRow();
            row[0] = 0;
            ds.Tables[0].Rows.Add(row);
            ds.AcceptChanges();
            return ds;
        }

        /// <summary>
        /// 构建模拟班级dataset
        /// </summary>
        /// <returns></returns>
        private DataSet Newclass()
        {
            DataSet ds = new DataSet();
            ds.Tables.Add();
            ds.Tables[0].TableName = "classtable";
            ds.Tables[0].Columns.Add("Rclass");
            DataRow row;
            row = ds.Tables[0].NewRow();
            row[0] = 0;
            ds.Tables[0].Rows.Add(row);
            ds.AcceptChanges();
            return ds;
        }
        /// <summary>
        /// 查询班级表中记录数
        /// </summary>
        /// <returns></returns>
        public int GradeCount()
        {
            return DbHelperSQL.TableCounts("Room");             
        }

        /// <summary>
        /// 根据年级和班级，获取密码
        /// </summary>
        /// <param name="Rgrade"></param>
        /// <param name="Rclass"></param>
        /// <returns></returns>
        public string GetRoomPwd(int Rgrade, int Rclass)
        {
            string mysql = "select Rpwd from Room where Rset=1 and Rgrade=" + Rgrade + " and Rclass=" + Rclass + " and Rpwdsee=1";
            return DbHelperSQL.FindString(mysql);
        }

        /// <summary>
        /// 根据年级和班级，获取教师Rhid
        /// </summary>
        /// <param name="Rgrade"></param>
        /// <param name="Rclass"></param>
        /// <returns></returns>
        public string GetRoomRhid(int Rgrade, int Rclass)
        {
            string mysql = "select Rhid from Room where Rgrade=" + Rgrade + " and Rclass=" + Rclass ;
            return DbHelperSQL.FindString(mysql);
        }

        /// <summary>
        /// 将所教的当前上课班级变为不上课
        /// </summary>
        /// <param name="Rhid"></param>
        public void UnlineClass(int Rhid)
        {
            string mysql = "UPDATE Room SET Rset=0,Rcid=null WHERE Rset=1 and Rhid=" + Rhid;
            DbHelperSQL.ExecuteSql(mysql);
        }
        /// <summary>
        /// 查询当前上课班级的所有学生学号
        /// </summary>
        /// <param name="Rhid"></param>
        /// <returns></returns>
        public ArrayList GetCurrentClassSnum(int Rhid)
        {
            string mysql = "select Snum from Students,Room where Sgrade=Rgrade and Sclass=Rclass and Rset=1 and Rhid="+Rhid;
            return DbHelperSQL.ExecuteSqlArrayList(mysql);
        }

        /// <summary>
        /// 查询该班级的所有学生学号
        /// </summary>
        /// <param name="Sgrade"></param>
        /// <param name="Sclass"></param>
        /// <returns></returns>
        public ArrayList GetGradeClassSnum(int Sgrade,int Sclass)
        {
            string mysql = "select Snum from Students where Sgrade="+Sgrade +" and Sclass="+Sclass;
            return DbHelperSQL.ExecuteSqlArrayList(mysql);
        }
        /// <summary>
        /// 更新班级的固定IP登录开关状态
        /// </summary>
        /// <param name="Rgrade">年级</param>
        /// <param name="Rclass">班级</param>
        /// <param name="Rlock">是否开启固定IP登录</param>
        public void UpdateLock(int Rgrade, int Rclass,bool Rlock)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update Room set ");
            strSql.Append("Rlock=@Rlock ");
            strSql.Append(" where Rgrade=@Rgrade and Rclass=@Rclass");
            SqlParameter[] parameters = {
					new SqlParameter("@Rgrade", SqlDbType.Int,4),
					new SqlParameter("@Rclass", SqlDbType.Int,4),
					new SqlParameter("@Rlock", SqlDbType.Bit,1)};
            parameters[0].Value = Rgrade;
            parameters[1].Value = Rclass;
            parameters[2].Value = Rlock;

            DbHelperSQL.ExecuteSql(strSql.ToString(),parameters);
        }
        /// <summary>
        /// 数据表字段更新时用
        /// </summary>
        public void InitLock()
        {
            string mysql = "update Room set Rlock=0 where Rlock is null  ";
            DbHelperSQL.ExecuteSql(mysql);
        }
        /// <summary>
        /// 判断该班级的固定IP登录模式是否开启
        /// </summary>
        /// <param name="Rgrade">年级</param>
        /// <param name="Rclass">班级</param>
        /// <returns>true:已开启固定IP登录; false:未开启</returns>
        public bool IsLoginLock(int Rgrade, int Rclass)
        {
            string mysql = "select count(1) from Room where Rlock=1 and Rgrade=@Rgrade and Rclass=@Rclass";
            SqlParameter[] parameters = {
					new SqlParameter("@Rgrade", SqlDbType.Int,4),
					new SqlParameter("@Rclass", SqlDbType.Int,4)};
            parameters[0].Value = Rgrade;
            parameters[1].Value = Rclass;
            return DbHelperSQL.Exists(mysql, parameters);
        }
        /// <summary>
        /// 初始化
        /// </summary>
        public void UpdateRgauge()
        {
            string mysql = "update Room set Rgauge=0 where Rgauge is null";
            DbHelperSQL.ExecuteSql(mysql);
        }

        /// <summary>
        /// 初始化
        /// </summary>
        public void UpdateRgroupMax()
        {
            int groupMax= Int32.Parse( LearnSite.Common.XmlHelp.GetGroupMax());
            string mysql = "update Room set RgroupMax="+groupMax+" where RgroupMax is null";
            DbHelperSQL.ExecuteSql(mysql);
        }
        public void SetRgroupMax(int Rgrade, int Rclass,int groupMax)
        {
            string mysql = "update Room set RgroupMax=" + groupMax + " where  Rgrade=" + Rgrade + " and Rclass=" + Rclass;
            DbHelperSQL.ExecuteSql(mysql);
        }
        public int GetRgroupMax(int Rgrade, int Rclass)
        {
            string mysql = "select top 1 RgroupMax from Room where  Rgrade=" + Rgrade + " and Rclass=" + Rclass;
            object obj = DbHelperSQL.GetSingle(mysql);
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
        /// 读取班级「锁定成员退组」标记：1=锁定（学生不能自行退组），0=允许退组
        /// 未配置教室记录的班级按 1（锁定）处理，与教师端分组页默认勾选保持一致
        /// </summary>
        public int GetRquitlock(int Rgrade, int Rclass)
        {
            string mysql = "select top 1 Rquitlock from Room where  Rgrade=" + Rgrade + " and Rclass=" + Rclass;
            object obj = DbHelperSQL.GetSingle(mysql);
            if (obj == null || obj == DBNull.Value)
            {
                return 1;
            }
            return Convert.ToInt32(obj) == 0 ? 0 : 1;
        }

        /// <summary>
        /// 保存班级「锁定成员退组」标记，按年级+班级持久化，
        /// 供教师端分组页与学生端「我的小组」退组校验共用。
        /// 若该班级尚无 Room 记录（正常流程不会出现，但历史数据可能缺行），
        /// 则补插一条，避免 UPDATE 影响 0 行导致「取消锁定」看似无效。
        /// </summary>
        public void SetRquitlock(int Rgrade, int Rclass, bool locked)
        {
            int val = locked ? 1 : 0;
            string mysql = "if not exists (select 1 from Room where Rgrade=" + Rgrade + " and Rclass=" + Rclass + ") "
                + "insert into Room(Rgrade,Rclass,RgroupMax,Rquitlock) values(" + Rgrade + "," + Rclass + ",6," + val + ") "
                + "else update Room set Rquitlock=" + val
                + " where Rgrade=" + Rgrade + " and Rclass=" + Rclass;
            DbHelperSQL.ExecuteSql(mysql);
        }
        public void SetRclassedit(int Rgrade, int Rclass,bool Rclassedit)
        {
            string mysql = "update Room set Rclassedit='" + Rclassedit + "' where  Rgrade=" + Rgrade + " and Rclass=" + Rclass;
            DbHelperSQL.ExecuteSql(mysql);
        }

        public void SetRphotoedit(int Rgrade, int Rclass, bool Rphotoedit)
        {
            string mysql = "update Room set Rphotoedit='" + Rphotoedit + "' where  Rgrade=" + Rgrade + " and Rclass=" + Rclass;
            DbHelperSQL.ExecuteSql(mysql);
        }


        public void SetRsexedit(int Rgrade, int Rclass, bool Rsexedit)
        {
            string mysql = "update Room set Rsexedit='" + Rsexedit + "' where  Rgrade=" + Rgrade + " and Rclass=" + Rclass;
            DbHelperSQL.ExecuteSql(mysql);
        }

        /// <summary>
        /// 设置本班学生自行修改密码权限
        /// </summary>
        public void SetRpwdedit(int Rgrade, int Rclass, bool Rpwdedit)
        {
            string mysql = "update Room set Rpwdedit='" + Rpwdedit + "' where  Rgrade=" + Rgrade + " and Rclass=" + Rclass;
            DbHelperSQL.ExecuteSql(mysql);
        }

        public void SetRreg(int Rgrade, int Rclass, bool Rreg)
        {
            string mysql = "update Room set Rreg='" + Rreg + "' where  Rgrade=" + Rgrade + " and Rclass=" + Rclass;
            DbHelperSQL.ExecuteSql(mysql);
        }

        public void SetRnameedit(int Rgrade, int Rclass, bool Rnameedit)
        {
            string mysql = "update Room set Rnameedit='" + Rnameedit + "' where  Rgrade=" + Rgrade + " and Rclass=" + Rclass;
            DbHelperSQL.ExecuteSql(mysql);
        }

        public bool GetRclassedit(int Rgrade, int Rclass)
        {
            string mysql = "select count(1) from Room  where Rclassedit=1 and Rgrade=" + Rgrade + " and Rclass=" + Rclass;
            return DbHelperSQL.Exists(mysql);
        }
        public bool GetRphotoedit(int Rgrade, int Rclass)
        {
            string mysql = "select count(1) from Room  where Rphotoedit=1 and Rgrade=" + Rgrade + " and Rclass=" + Rclass;
            return DbHelperSQL.Exists(mysql);
        }
        public bool GetRsexedit(int Rgrade, int Rclass)
        {
            string mysql = "select count(1) from Room  where Rsexedit=1 and Rgrade=" + Rgrade + " and Rclass=" + Rclass;
            return DbHelperSQL.Exists(mysql);
        }

        /// <summary>
        /// 本班学生是否允许自行修改密码
        /// </summary>
        public bool GetRpwdedit(int Rgrade, int Rclass)
        {
            string mysql = "select count(1) from Room  where Rpwdedit=1 and Rgrade=" + Rgrade + " and Rclass=" + Rclass;
            return DbHelperSQL.Exists(mysql);
        }
        public bool GetRnameedit(int Rgrade, int Rclass)
        {
            string mysql = "select count(1) from Room  where Rnameedit=1 and Rgrade=" + Rgrade + " and Rclass=" + Rclass;
            return DbHelperSQL.Exists(mysql);
        }
        /// <summary>
        /// 给班级设置上课的学案编号标志
        /// </summary>
        /// <param name="Rgrade"></param>
        /// <param name="Rclass"></param>
        /// <param name="Rcid"></param>
        public void UpdateRcid(int Rgrade, int Rclass, int Rcid)
        {
            string mysql = "update Room set Rcid=" + Rcid + " where Rgrade=" + Rgrade + " and Rclass=" + Rclass;
            DbHelperSQL.ExecuteSql(mysql);
        }
        /// <summary>
        /// 获取该班级当前上课学案的编号
        /// </summary>
        /// <param name="Rgrade"></param>
        /// <param name="Rclass"></param>
        /// <returns></returns>
        public string GetRcid(int Rgrade, int Rclass)
        {
            string mysql = "select Rcid from Room where Rset=1 and Rgrade=@Rgrade and Rclass=@Rclass";
            SqlParameter[] parameters = {
					new SqlParameter("@Rgrade", SqlDbType.Int,4),
					new SqlParameter("@Rclass", SqlDbType.Int,4)};
            parameters[0].Value = Rgrade;
            parameters[1].Value = Rclass;
            return DbHelperSQL.FindString(mysql, parameters);
        }

        /// <summary>
        /// 更新Ropen
        /// </summary>
        /// <param name="Rgrade"></param>
        /// <param name="Rclass"></param>
        /// <param name="Ropen"></param>
        public void UpdateRopen(int Rgrade, int Rclass,bool Ropen)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update Room set ");
            strSql.Append("Ropen=@Ropen ");
            strSql.Append(" where Rgrade=@Rgrade and Rclass=@Rclass");
            SqlParameter[] parameters = {
					new SqlParameter("@Rgrade", SqlDbType.Int,4),
					new SqlParameter("@Rclass", SqlDbType.Int,4),
					new SqlParameter("@Ropen", SqlDbType.Bit,1)};
            parameters[0].Value = Rgrade;
            parameters[1].Value = Rclass;
            parameters[2].Value = Ropen;

            DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
        }
        /// <summary>
        /// 判断是不是公开课模式
        /// </summary>
        /// <param name="Rgrade"></param>
        /// <param name="Rclass"></param>
        /// <returns></returns>
        public bool IsRopen(int Rgrade, int Rclass)
        {
            string mysql = "select Rid from Room where Ropen=1 and Rgrade=" + Rgrade + " and Rclass=" + Rclass;
            return DbHelperSQL.Exists(mysql);
        }
        /// <summary>
        /// 判断是不是公开课模式，返回Rcid，如果不是，返回""空字符
        /// </summary>
        /// <param name="Rgrade"></param>
        /// <param name="Rclass"></param>
        /// <returns></returns>
        public string IsRopenRcid(int Rgrade, int Rclass)
        {
            string mysql = "select Rcid from Room where Ropen=1 and Rgrade=@Rgrade and Rclass=@Rclass";
            SqlParameter[] parameters = {
					new SqlParameter("@Rgrade", SqlDbType.Int,4),
					new SqlParameter("@Rclass", SqlDbType.Int,4)};
            parameters[0].Value = Rgrade;
            parameters[1].Value = Rclass;
            return DbHelperSQL.FindString(mysql, parameters);
        }
        public int initRshare()
        {
            string mysql = "update Room set Rshare=0";
            return DbHelperSQL.ExecuteSql(mysql);
        }
        public int initRgroupshare()
        {
            string mysql = "update Room set Rgroupshare=0";
            return DbHelperSQL.ExecuteSql(mysql);
        }
        public void initRpwdsee()
        {
            string mysql = "update Room set Rpwdsee=1 where Rip='1'";
            DbHelperSQL.ExecuteSql(mysql);
            string sqlstr = "update Room set Rpwdsee=0 where Rip<>'1'";
            DbHelperSQL.ExecuteSql(sqlstr);
        }
        public bool IsRscratch(int Rgrade, int Rclass)
        {
            string mysql = "select Rid from Room where Rscratch=1 and Rgrade=" + Rgrade + " and Rclass=" + Rclass;
            return DbHelperSQL.Exists(mysql);
        }

        public void updateRscratch(int Rgrade, int Rclass,bool Rscratch)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update Room set ");
            strSql.Append("Rscratch=@Rscratch ");
            strSql.Append(" where Rgrade=@Rgrade and Rclass=@Rclass");
            SqlParameter[] parameters = {
					new SqlParameter("@Rgrade", SqlDbType.Int,4),
					new SqlParameter("@Rclass", SqlDbType.Int,4),
					new SqlParameter("@Rscratch", SqlDbType.Bit,1)};
            parameters[0].Value = Rgrade;
            parameters[1].Value = Rclass;
            parameters[2].Value = Rscratch;

            DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
        }
        /// <summary>
        /// 判断是否共享Rshare
        /// </summary>
        /// <param name="Rgrade"></param>
        /// <param name="Rclass"></param>
        public bool IsRshare(int Rgrade, int Rclass)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) from Room ");
            strSql.Append(" where Rshare=1 and Rgrade=@Rgrade and Rclass=@Rclass");
            SqlParameter[] parameters = {
					new SqlParameter("@Rgrade", SqlDbType.Int,4),
					new SqlParameter("@Rclass", SqlDbType.Int,4)};
            parameters[0].Value = Rgrade;
            parameters[1].Value = Rclass;

           return DbHelperSQL.Exists(strSql.ToString(), parameters);
        }
        /// <summary>
        /// 判断是否共享Rgroupshare
        /// </summary>
        /// <param name="Rgrade"></param>
        /// <param name="Rclass"></param>
        public bool IsRgroupshare(int Rgrade, int Rclass)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) from Room ");
            strSql.Append(" where Rgroupshare=1 and Rgrade=@Rgrade and Rclass=@Rclass");
            SqlParameter[] parameters = {
					new SqlParameter("@Rgrade", SqlDbType.Int,4),
					new SqlParameter("@Rclass", SqlDbType.Int,4)};
            parameters[0].Value = Rgrade;
            parameters[1].Value = Rclass;

            return DbHelperSQL.Exists(strSql.ToString(), parameters);
        }
        /// <summary>
        /// 更新Rpwdsee
        /// </summary>
        /// <param name="Rgrade"></param>
        /// <param name="Rclass"></param>
        /// <param name="Rpwdsee"></param>
        public void UpdateRpwdsee(int Rgrade, int Rclass, bool Rpwdsee)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update Room set ");
            strSql.Append("Rpwdsee=@Rpwdsee ");
            strSql.Append(" where Rgrade=@Rgrade and Rclass=@Rclass");
            SqlParameter[] parameters = {
					new SqlParameter("@Rgrade", SqlDbType.Int,4),
					new SqlParameter("@Rclass", SqlDbType.Int,4),
					new SqlParameter("@Rpwdsee", SqlDbType.Bit,1)};
            parameters[0].Value = Rgrade;
            parameters[1].Value = Rclass;
            parameters[2].Value = Rpwdsee;

            DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
        }
        /// <summary>
        /// 判断是否班级密码可查Rpwdsee
        /// </summary>
        /// <param name="Rgrade"></param>
        /// <param name="Rclass"></param>
        public bool IsRpwdsee(int Rgrade, int Rclass)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select count(1) from Room ");
            strSql.Append(" where Rpwdsee=1 and Rgrade=@Rgrade and Rclass=@Rclass");
            SqlParameter[] parameters = {
					new SqlParameter("@Rgrade", SqlDbType.Int,4),
					new SqlParameter("@Rclass", SqlDbType.Int,4)};
            parameters[0].Value = Rgrade;
            parameters[1].Value = Rclass;

            return DbHelperSQL.Exists(strSql.ToString(), parameters);
        }
        /// <summary>
        /// 获取年级拼音词语打字设置
        /// </summary>
        /// <param name="Rgrade"></param>
        /// <param name="Rhid"></param>
        /// <returns></returns>
        public string GetRchinese(int Rgrade, int Rhid)
        {
            string mysql = "select  Rchinese from Room where Rgrade=" + Rgrade + " and Rhid=" + Rhid;
            return DbHelperSQL.FindString(mysql);
        }
        /// <summary>
        /// 获取年级中文打字设置
        /// </summary>
        /// <param name="Rgrade"></param>
        /// <param name="Rhid"></param>
        /// <returns></returns>
        public string GetRtyper(int Rgrade, int Rhid)
        {
            string mysql = "select  Rtyper from Room where Rgrade=" + Rgrade + " and Rhid=" + Rhid;
            return DbHelperSQL.FindString(mysql);        
        }
        /// <summary>
        /// 获取班级拼音词语打字设置
        /// </summary>
        /// <param name="Rgrade"></param>
        /// <param name="Rclass"></param>
        /// <returns></returns>
        public string GetRchineseByClass(int Rgrade, int Rclass)
        {
            string mysql = "select  Rchinese from Room where Rgrade=" + Rgrade + " and Rclass=" + Rclass;
            return DbHelperSQL.FindString(mysql);
        }

        /// <summary>
        /// 获取Rid
        /// </summary>
        /// <param name="Rgrade"></param>
        /// <param name="Rclass"></param>
        /// <returns></returns>
        public int GetRidByGradeClass(int Rgrade, int Rclass)
        {
            string mysql = "select Rid from Room where Rgrade=" + Rgrade + " and Rclass=" + Rclass;
            return DbHelperSQL.FindNum(mysql);
        }

        /// <summary>
        /// 获取班级中文打字设置
        /// </summary>
        /// <param name="Rgrade"></param>
        /// <param name="Rclass"></param>
        /// <returns></returns>
        public string GetRtyperByClass(int Rgrade, int Rclass)
        {
            string mysql = "select  Rtyper from Room where Rgrade=" + Rgrade + " and Rclass=" + Rclass;
            return DbHelperSQL.FindString(mysql);
        }
        /// <summary>
        /// 设置所教年级拼音词语打字指定文章
        /// </summary>
        /// <param name="Rgrade"></param>
        /// <param name="Rchinese"></param>
        /// <param name="Rhid"></param>
        public void SetRchinese(int Rgrade, string Rchinese, int Rhid)
        {
            string mysql = "update Room  set Rchinese='" + Rchinese + "' where Rgrade=" + Rgrade + " and Rhid=" + Rhid;
            DbHelperSQL.ExecuteSql(mysql);
        }
        /// <summary>
        /// 设置所教年级中文打字指定文章
        /// </summary>
        /// <param name="Rgrade"></param>
        /// <param name="Rtyper"></param>
        /// <param name="Rhid"></param>
        public void SetRtyper(int Rgrade, string Rtyper,int Rhid)
        {
            string mysql = "update Room  set Rtyper='" + Rtyper + "' where Rgrade=" + Rgrade + " and Rhid=" + Rhid;
            DbHelperSQL.ExecuteSql(mysql);
        }

        public void initRreg()
        {
            string mysql = "update Room set Rreg=0 where Rreg is null";
            DbHelperSQL.ExecuteSql(mysql);
        }
        /*
        /// <summary>
        /// 分页获取数据列表
        /// </summary>
        public DataSet GetList(int PageSize,int PageIndex,string strWhere)
        {
            SqlParameter[] parameters = {
                    new SqlParameter("@tblName", SqlDbType.VarChar, 255),
                    new SqlParameter("@fldName", SqlDbType.VarChar, 255),
                    new SqlParameter("@PageSize", SqlDbType.Int),
                    new SqlParameter("@PageIndex", SqlDbType.Int),
                    new SqlParameter("@IsReCount", SqlDbType.Bit),
                    new SqlParameter("@OrderType", SqlDbType.Bit),
                    new SqlParameter("@strWhere", SqlDbType.VarChar,1000),
                    };
            parameters[0].Value = "Room";
            parameters[1].Value = "ID";
            parameters[2].Value = PageSize;
            parameters[3].Value = PageIndex;
            parameters[4].Value = 0;
            parameters[5].Value = 0;
            parameters[6].Value = strWhere;	
            return DbHelperSQL.RunProcedure("UP_GetRecordByPage",parameters,"ds");
        }*/

        #endregion  成员方法
    }
}

