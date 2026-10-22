using System;
using System.Data;
using System.Text;
using System.Data.SqlClient;
using LearnSite.DBUtility;
namespace LearnSite.DAL
{
	/// <summary>
	/// 数据访问类:GaugeTask（环节评价配置）
	/// </summary>
	public partial class GaugeTask
	{
		public GaugeTask()
		{}

		#region  表可用性守卫

		private static bool _tableReady;
		private static DateTime _tableCheckedAt = DateTime.MinValue;

		/// <summary>
		/// GaugeTask 表是否已就绪。
		/// 该表由 upgrade.aspx 执行 1.9.2.3 迁移时创建，未升级的数据库里没有这张表。
		/// 表缺失时所有方法安全降级（查询返回空、写入直接跳过），避免页面抛出
		/// “对象名 'GaugeTask' 无效”而白屏。
		/// 未就绪的结果只缓存 10 秒，用户跑完 upgrade.aspx 后无需重启站点即可生效。
		/// </summary>
		public static bool TableReady
		{
			get
			{
				if (_tableReady)
				{
					return true;
				}
				if (_tableCheckedAt != DateTime.MinValue
					&& (DateTime.Now - _tableCheckedAt).TotalSeconds < 10)
				{
					return false;
				}
				_tableCheckedAt = DateTime.Now;
				try
				{
					_tableReady = DbHelperSQL.TabExists("GaugeTask");
				}
				catch
				{
					_tableReady = false;
				}
				return _tableReady;
			}
		}

		#endregion

		#region  Method

		/// <summary>
		/// 得到最大ID
		/// </summary>
		public int GetMaxId()
		{
			if (!TableReady)
			{
				return 0;
			}
			return DbHelperSQL.GetMaxID("Tid", "GaugeTask");
		}

		/// <summary>
		/// 是否存在该记录
		/// </summary>
		public bool Exists(int Tid)
		{
			if (!TableReady)
			{
				return false;
			}
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) from GaugeTask");
			strSql.Append(" where Tid=@Tid");
			SqlParameter[] parameters = {
					new SqlParameter("@Tid", SqlDbType.Int,4)
			};
			parameters[0].Value = Tid;

			return DbHelperSQL.Exists(strSql.ToString(), parameters);
		}

		/// <summary>
		/// 该环节是否已配置评价
		/// </summary>
		public bool ExistsByLid(int Tlid)
		{
			if (!TableReady)
			{
				return false;
			}
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) from GaugeTask");
			strSql.Append(" where Tlid=@Tlid");
			SqlParameter[] parameters = {
					new SqlParameter("@Tlid", SqlDbType.Int,4)
			};
			parameters[0].Value = Tlid;

			return DbHelperSQL.Exists(strSql.ToString(), parameters);
		}

		/// <summary>
		/// 增加一条数据
		/// </summary>
		public int Add(LearnSite.Model.GaugeTask model)
		{
			if (!TableReady)
			{
				return 0;
			}
			StringBuilder strSql = new StringBuilder();
			strSql.Append("insert into GaugeTask(");
			strSql.Append("Thid,Tterm,Tcid,Tlid,Tmid,Tltype,Tself,TselfGid,TselfItems,Tpeer,TpeerGid,TpeerItems,Tdate)");
			strSql.Append(" values (");
			strSql.Append("@Thid,@Tterm,@Tcid,@Tlid,@Tmid,@Tltype,@Tself,@TselfGid,@TselfItems,@Tpeer,@TpeerGid,@TpeerItems,@Tdate)");
			strSql.Append(";select @@IDENTITY");
			SqlParameter[] parameters = {
					new SqlParameter("@Thid", SqlDbType.Int,4),
					new SqlParameter("@Tterm", SqlDbType.Int,4),
					new SqlParameter("@Tcid", SqlDbType.Int,4),
					new SqlParameter("@Tlid", SqlDbType.Int,4),
					new SqlParameter("@Tmid", SqlDbType.Int,4),
					new SqlParameter("@Tltype", SqlDbType.Int,4),
					new SqlParameter("@Tself", SqlDbType.Bit,1),
					new SqlParameter("@TselfGid", SqlDbType.Int,4),
					new SqlParameter("@TselfItems", SqlDbType.NVarChar,2000),
					new SqlParameter("@Tpeer", SqlDbType.Bit,1),
					new SqlParameter("@TpeerGid", SqlDbType.Int,4),
					new SqlParameter("@TpeerItems", SqlDbType.NVarChar,2000),
					new SqlParameter("@Tdate", SqlDbType.DateTime)};
			parameters[0].Value = (object)model.Thid ?? DBNull.Value;
			parameters[1].Value = (object)model.Tterm ?? DBNull.Value;
			parameters[2].Value = (object)model.Tcid ?? DBNull.Value;
			parameters[3].Value = (object)model.Tlid ?? DBNull.Value;
			parameters[4].Value = (object)model.Tmid ?? DBNull.Value;
			parameters[5].Value = (object)model.Tltype ?? DBNull.Value;
			parameters[6].Value = (object)model.Tself ?? DBNull.Value;
			parameters[7].Value = (object)model.TselfGid ?? DBNull.Value;
			parameters[8].Value = (object)model.TselfItems ?? DBNull.Value;
			parameters[9].Value = (object)model.Tpeer ?? DBNull.Value;
			parameters[10].Value = (object)model.TpeerGid ?? DBNull.Value;
			parameters[11].Value = (object)model.TpeerItems ?? DBNull.Value;
			parameters[12].Value = (object)model.Tdate ?? DBNull.Value;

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
		public bool Update(LearnSite.Model.GaugeTask model)
		{
			if (!TableReady)
			{
				return false;
			}
			StringBuilder strSql = new StringBuilder();
			strSql.Append("update GaugeTask set ");
			strSql.Append("Thid=@Thid,");
			strSql.Append("Tterm=@Tterm,");
			strSql.Append("Tcid=@Tcid,");
			strSql.Append("Tlid=@Tlid,");
			strSql.Append("Tmid=@Tmid,");
			strSql.Append("Tltype=@Tltype,");
			strSql.Append("Tself=@Tself,");
			strSql.Append("TselfGid=@TselfGid,");
			strSql.Append("TselfItems=@TselfItems,");
			strSql.Append("Tpeer=@Tpeer,");
			strSql.Append("TpeerGid=@TpeerGid,");
			strSql.Append("TpeerItems=@TpeerItems,");
			strSql.Append("Tdate=@Tdate");
			strSql.Append(" where Tid=@Tid");
			SqlParameter[] parameters = {
					new SqlParameter("@Thid", SqlDbType.Int,4),
					new SqlParameter("@Tterm", SqlDbType.Int,4),
					new SqlParameter("@Tcid", SqlDbType.Int,4),
					new SqlParameter("@Tlid", SqlDbType.Int,4),
					new SqlParameter("@Tmid", SqlDbType.Int,4),
					new SqlParameter("@Tltype", SqlDbType.Int,4),
					new SqlParameter("@Tself", SqlDbType.Bit,1),
					new SqlParameter("@TselfGid", SqlDbType.Int,4),
					new SqlParameter("@TselfItems", SqlDbType.NVarChar,2000),
					new SqlParameter("@Tpeer", SqlDbType.Bit,1),
					new SqlParameter("@TpeerGid", SqlDbType.Int,4),
					new SqlParameter("@TpeerItems", SqlDbType.NVarChar,2000),
					new SqlParameter("@Tdate", SqlDbType.DateTime),
					new SqlParameter("@Tid", SqlDbType.Int,4)};
			parameters[0].Value = (object)model.Thid ?? DBNull.Value;
			parameters[1].Value = (object)model.Tterm ?? DBNull.Value;
			parameters[2].Value = (object)model.Tcid ?? DBNull.Value;
			parameters[3].Value = (object)model.Tlid ?? DBNull.Value;
			parameters[4].Value = (object)model.Tmid ?? DBNull.Value;
			parameters[5].Value = (object)model.Tltype ?? DBNull.Value;
			parameters[6].Value = (object)model.Tself ?? DBNull.Value;
			parameters[7].Value = (object)model.TselfGid ?? DBNull.Value;
			parameters[8].Value = (object)model.TselfItems ?? DBNull.Value;
			parameters[9].Value = (object)model.Tpeer ?? DBNull.Value;
			parameters[10].Value = (object)model.TpeerGid ?? DBNull.Value;
			parameters[11].Value = (object)model.TpeerItems ?? DBNull.Value;
			parameters[12].Value = (object)model.Tdate ?? DBNull.Value;
			parameters[13].Value = model.Tid;

			int rows = DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
			return rows > 0;
		}

		/// <summary>
		/// 删除一条数据
		/// </summary>
		public bool Delete(int Tid)
		{
			if (!TableReady)
			{
				return false;
			}
			StringBuilder strSql = new StringBuilder();
			strSql.Append("delete from GaugeTask ");
			strSql.Append(" where Tid=@Tid");
			SqlParameter[] parameters = {
					new SqlParameter("@Tid", SqlDbType.Int,4)
			};
			parameters[0].Value = Tid;

			int rows = DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
			return rows > 0;
		}

		/// <summary>
		/// 按环节删除（环节被删除时清理配置）
		/// </summary>
		public bool DeleteByLid(int Tlid)
		{
			if (!TableReady)
			{
				return false;
			}
			StringBuilder strSql = new StringBuilder();
			strSql.Append("delete from GaugeTask ");
			strSql.Append(" where Tlid=@Tlid");
			SqlParameter[] parameters = {
					new SqlParameter("@Tlid", SqlDbType.Int,4)
			};
			parameters[0].Value = Tlid;

			int rows = DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
			return rows > 0;
		}

		/// <summary>
		/// 按学案删除
		/// </summary>
		public bool DeleteByCid(int Tcid)
		{
			if (!TableReady)
			{
				return false;
			}
			StringBuilder strSql = new StringBuilder();
			strSql.Append("delete from GaugeTask ");
			strSql.Append(" where Tcid=@Tcid");
			SqlParameter[] parameters = {
					new SqlParameter("@Tcid", SqlDbType.Int,4)
			};
			parameters[0].Value = Tcid;

			int rows = DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
			return rows > 0;
		}

		/// <summary>
		/// 得到一个对象实体
		/// </summary>
		public LearnSite.Model.GaugeTask GetModel(int Tid)
		{
			if (!TableReady)
			{
				return null;
			}
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select  top 1 Tid,Thid,Tterm,Tcid,Tlid,Tmid,Tltype,Tself,TselfGid,TselfItems,Tpeer,TpeerGid,TpeerItems,Tdate from GaugeTask ");
			strSql.Append(" where Tid=@Tid");
			SqlParameter[] parameters = {
					new SqlParameter("@Tid", SqlDbType.Int,4)
			};
			parameters[0].Value = Tid;

			DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters);
			if (ds.Tables[0].Rows.Count > 0)
			{
				return DataRowToModel(ds.Tables[0].Rows[0]);
			}
			else
			{
				return null;
			}
		}

        /// <summary>
        /// 按环节取配置（每个环节只应有一条）。
        /// ⚠️ IX_GaugeTask_Tlid 是非唯一索引，理论上一个 Lid 可能存多行；
        /// 「top 1」必须带 order by Tid asc，才能和汇总侧（GaugeReport 里取 min(Tid)）
        /// 指向同一行 —— 否则读写两侧会各看一行，改配置像"没生效"。
        /// </summary>
        public LearnSite.Model.GaugeTask GetModelByLid(int Tlid)
        {
            if (!TableReady)
            {
                return null;
            }
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select  top 1 Tid,Thid,Tterm,Tcid,Tlid,Tmid,Tltype,Tself,TselfGid,TselfItems,Tpeer,TpeerGid,TpeerItems,Tdate from GaugeTask ");
            strSql.Append(" where Tlid=@Tlid order by Tid asc");
			SqlParameter[] parameters = {
					new SqlParameter("@Tlid", SqlDbType.Int,4)
			};
			parameters[0].Value = Tlid;

			DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters);
			if (ds.Tables[0].Rows.Count > 0)
			{
				return DataRowToModel(ds.Tables[0].Rows[0]);
			}
			else
			{
				return null;
			}
		}

		/// <summary>
		/// 行转实体
		/// </summary>
		public LearnSite.Model.GaugeTask DataRowToModel(DataRow row)
		{
			LearnSite.Model.GaugeTask model = new LearnSite.Model.GaugeTask();
			if (row != null)
			{
				if (row["Tid"] != null && row["Tid"].ToString() != "")
				{
					model.Tid = int.Parse(row["Tid"].ToString());
				}
				if (row["Thid"] != null && row["Thid"].ToString() != "")
				{
					model.Thid = int.Parse(row["Thid"].ToString());
				}
				if (row["Tterm"] != null && row["Tterm"].ToString() != "")
				{
					model.Tterm = int.Parse(row["Tterm"].ToString());
				}
				if (row["Tcid"] != null && row["Tcid"].ToString() != "")
				{
					model.Tcid = int.Parse(row["Tcid"].ToString());
				}
				if (row["Tlid"] != null && row["Tlid"].ToString() != "")
				{
					model.Tlid = int.Parse(row["Tlid"].ToString());
				}
				if (row["Tmid"] != null && row["Tmid"].ToString() != "")
				{
					model.Tmid = int.Parse(row["Tmid"].ToString());
				}
				if (row["Tltype"] != null && row["Tltype"].ToString() != "")
				{
					model.Tltype = int.Parse(row["Tltype"].ToString());
				}
				if (row["Tself"] != null && row["Tself"].ToString() != "")
				{
					model.Tself = (row["Tself"].ToString() == "1") || (row["Tself"].ToString().ToLower() == "true");
				}
				if (row["TselfGid"] != null && row["TselfGid"].ToString() != "")
				{
					model.TselfGid = int.Parse(row["TselfGid"].ToString());
				}
				if (row["TselfItems"] != null)
				{
					model.TselfItems = row["TselfItems"].ToString();
				}
				if (row["Tpeer"] != null && row["Tpeer"].ToString() != "")
				{
					model.Tpeer = (row["Tpeer"].ToString() == "1") || (row["Tpeer"].ToString().ToLower() == "true");
				}
				if (row["TpeerGid"] != null && row["TpeerGid"].ToString() != "")
				{
					model.TpeerGid = int.Parse(row["TpeerGid"].ToString());
				}
				if (row["TpeerItems"] != null)
				{
					model.TpeerItems = row["TpeerItems"].ToString();
				}
				if (row["Tdate"] != null && row["Tdate"].ToString() != "")
				{
					model.Tdate = DateTime.Parse(row["Tdate"].ToString());
				}
			}
			return model;
		}

		/// <summary>
		/// 获得数据列表
		/// </summary>
		public DataSet GetList(string strWhere)
		{
			if (!TableReady)
			{
				// 返回带一张空表的 DataSet，保证调用方 ds.Tables[0] 不会空引用
				DataSet empty = new DataSet();
				empty.Tables.Add(new DataTable());
				return empty;
			}
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select Tid,Thid,Tterm,Tcid,Tlid,Tmid,Tltype,Tself,TselfGid,TselfItems,Tpeer,TpeerGid,TpeerItems,Tdate ");
			strSql.Append(" FROM GaugeTask ");
			if (strWhere.Trim() != "")
			{
				strSql.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(strSql.ToString());
		}

		/// <summary>
		/// 列出所有「已开启学生自评」的环节，带上学案标题与环节标题。
		/// 供教师端「学生自评查看」页（teacher/gaugeshow.aspx）的下拉框使用：
		/// 老师只需要从「开启了自评的环节」里挑一个，不必先按学年/学科翻学案。
		/// 返回值列：Tlid, Tcid, Tmid, Tltype, TselfGid, TselfItems, Ctitle, Ltitle
		/// </summary>
		public DataSet GetSelfList()
		{
			if (!TableReady)
			{
				DataSet empty = new DataSet();
				empty.Tables.Add(new DataTable());
				return empty;
			}
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select t.Tlid, t.Tcid, t.Tmid, t.Tltype, t.TselfGid, t.TselfItems, ");
			strSql.Append("isnull(c.Ctitle,'') as Ctitle, isnull(l.Ltitle,'') as Ltitle ");
			strSql.Append("from GaugeTask t ");
			strSql.Append("left join ListMenu l on l.Lid = t.Tlid ");
			strSql.Append("left join Courses c on c.Cid = t.Tcid ");
			strSql.Append("where t.Tself = 1 and t.Tlid is not null ");
			strSql.Append("order by t.Tcid desc, l.Lsort asc");
			return DbHelperSQL.Query(strSql.ToString());
		}

		/// <summary>
		/// 获取记录总数
		/// </summary>
		public int GetRecordCount(string strWhere)
		{
			if (!TableReady)
			{
				return 0;
			}
			StringBuilder strSql = new StringBuilder();
			strSql.Append("select count(1) FROM GaugeTask ");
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

		#endregion  Method
	}
}
