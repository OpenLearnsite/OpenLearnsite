using System;
using System.Data;
using System.Collections.Generic;
using LearnSite.Common;
using LearnSite.Model;
namespace LearnSite.BLL
{
	/// <summary>
	/// GaugeFeedback
	/// </summary>
	public partial class GaugeFeedback
	{
		private readonly LearnSite.DAL.GaugeFeedback dal=new LearnSite.DAL.GaugeFeedback();
		public GaugeFeedback()
		{}
		#region  Method

		/// <summary>
		/// 得到最大ID
		/// </summary>
		public int GetMaxId()
		{
			return dal.GetMaxId();
		}

		/// <summary>
		/// 是否存在该记录
		/// </summary>
		public bool Exists(int Fid)
		{
			return dal.Exists(Fid);
		}                
        /// <summary>
        /// 是否存在该记录
        /// </summary>
        public bool ExistsFnum(int Fwid, int Fsid)
        {
            return dal.ExistsFnum(Fwid, Fsid);
        }
                
        /// <summary>
        /// 是否存在该记录
        /// </summary>
        /// <param name="Fgid">评价标准ID</param>
        /// <param name="Fselect">评价选项Mid</param>
        /// <returns></returns>
        public bool ExistsFselect(int Fgid, string Fselect)
        {
            return dal.ExistsFselect(Fgid, Fselect);
        }
                
        /// <summary>
        /// 求某个作品互评的平均分
        /// </summary>
        /// <param name="Fwid"></param>
        /// <returns></returns>
        public int AvgFwid(int Fwid)
        {
            return dal.AvgFwid(Fwid);
        }
		/// <summary>
		/// 增加一条数据
		/// </summary>
		public int  Add(LearnSite.Model.GaugeFeedback model)
		{
			return dal.Add(model);
		}

		/// <summary>
		/// 更新一条数据
		/// </summary>
		public bool Update(LearnSite.Model.GaugeFeedback model)
		{
			return dal.Update(model);
		}

		/// <summary>
		/// 删除一条数据
		/// </summary>
		public bool Delete(int Fid)
		{
			
			return dal.Delete(Fid);
		}
		/// <summary>
		/// 删除一条数据
		/// </summary>
		public bool DeleteList(string Fidlist )
		{
			return dal.DeleteList(Fidlist );
		}

		/// <summary>
		/// 删除某环节下同一评价人对同一被评人的评价（自评/互评重交时先删后插）
		/// </summary>
		public bool DeleteByLid(int Flid, int Frole, string Fnum, int Fsid)
		{
			return dal.DeleteByLid(Flid, Frole, Fnum, Fsid);
		}

		/// <summary>
		/// 删除某环节（含整课评价 Lid）下的全部评价记录。
		/// 只在「删除整课评价 / 删除环节」这类整体清理时使用。
		/// </summary>
		public bool DeleteByFlid(int Flid)
		{
			return dal.DeleteByFlid(Flid);
		}

		/// <summary>
		/// 某环节某角色下的全部评价记录
		/// </summary>
		public DataSet GetListByLidRole(int Flid, int Frole)
		{
			return dal.GetListByLidRole(Flid, Frole);
		}

		/// <summary>
		/// 某学生某学期收到/给出的评价记录
		/// </summary>
		public DataSet GetListByNum(string Fnum, int Fterm, int Frole)
		{
			return dal.GetListByNum(Fnum, Fterm, Frole);
		}

		/// <summary>
		/// 得到一个对象实体
		/// </summary>
		public LearnSite.Model.GaugeFeedback GetModel(int Fid)
		{
			
			return dal.GetModel(Fid);
		}

		/// <summary>
		/// 得到一个对象实体，从缓存中
		/// </summary>
		public LearnSite.Model.GaugeFeedback GetModelByCache(int Fid)
		{
			
			string CacheKey = "GaugeFeedbackModel-" + Fid;
			object objModel = DataCache.GetCache(CacheKey);
			if (objModel == null)
			{
				try
				{
					objModel = dal.GetModel(Fid);
					if (objModel != null)
					{
						int ModelCache = ConfigHelper.GetConfigInt("ModelCache");
						DataCache.SetCache(CacheKey, objModel, DateTime.Now.AddMinutes(ModelCache), TimeSpan.Zero);
					}
				}
				catch{}
			}
			return (LearnSite.Model.GaugeFeedback)objModel;
		}

		/// <summary>
		/// 获得数据列表
		/// </summary>
		public DataSet GetList(string strWhere)
		{
			return dal.GetList(strWhere);
		}        
        /// <summary>
        /// 返回本作品的所有互评选项
        /// </summary>
        /// <param name="Fwid"></param>
        /// <returns></returns>
        public string GetWorkFeedback(int Fwid)
        {
            return dal.GetWorkFeedback(Fwid);
        }
            
        /// <summary>
        /// 返回自己的评价
        /// </summary>
        /// <param name="Fwid"></param>
        /// <param name="Fnum"></param>
        /// <returns></returns>
        public string GetMyFeedback(int Fwid, string Fnum)
        {
            return dal.GetMyFeedback(Fwid, Fnum);
        }
		/// <summary>
		/// 获得前几行数据
		/// </summary>
		public DataSet GetList(int Top,string strWhere,string filedOrder)
		{
			return dal.GetList(Top,strWhere,filedOrder);
		}
		/// <summary>
		/// 获得数据列表
		/// </summary>
		public List<LearnSite.Model.GaugeFeedback> GetModelList(string strWhere)
		{
			DataSet ds = dal.GetList(strWhere);
			return DataTableToList(ds.Tables[0]);
		}
		/// <summary>
		/// 获得数据列表
		/// </summary>
		public List<LearnSite.Model.GaugeFeedback> DataTableToList(DataTable dt)
		{
			return BllDataTableMappers.MapGaugeFeedbackList(dt);
		}

		/// <summary>
		/// 获得数据列表
		/// </summary>
		public DataSet GetAllList()
		{
			return GetList("");
		}

		/// <summary>
		/// 分页获取数据列表
		/// </summary>
		public int GetRecordCount(string strWhere)
		{
			return dal.GetRecordCount(strWhere);
		}
		/// <summary>
		/// 分页获取数据列表
		/// </summary>
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return dal.GetListByPage( strWhere,  orderby,  startIndex,  endIndex);
		}
		/// <summary>
		/// 分页获取数据列表
		/// </summary>
		//public DataSet GetList(int PageSize,int PageIndex,string strWhere)
		//{
			//return dal.GetList(PageSize,PageIndex,strWhere);
		//}

		#endregion  Method
	}
}
