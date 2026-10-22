using System;
using System.Data;
using System.Collections.Generic;
using LearnSite.Common;
using LearnSite.Model;
namespace LearnSite.BLL
{
	/// <summary>
	/// GaugeTask（环节评价配置）
	/// </summary>
	public partial class GaugeTask
	{
		private readonly LearnSite.DAL.GaugeTask dal = new LearnSite.DAL.GaugeTask();
		public GaugeTask()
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
		public bool Exists(int Tid)
		{
			return dal.Exists(Tid);
		}

		/// <summary>
		/// 该环节是否已配置评价
		/// </summary>
		public bool ExistsByLid(int Tlid)
		{
			return dal.ExistsByLid(Tlid);
		}

		/// <summary>
		/// 增加一条数据
		/// </summary>
		public int Add(LearnSite.Model.GaugeTask model)
		{
			return dal.Add(model);
		}

		/// <summary>
		/// 更新一条数据
		/// </summary>
		public bool Update(LearnSite.Model.GaugeTask model)
		{
			return dal.Update(model);
		}

		/// <summary>
		/// 删除一条数据
		/// </summary>
		public bool Delete(int Tid)
		{
			return dal.Delete(Tid);
		}

		/// <summary>
		/// 按环节删除
		/// </summary>
		public bool DeleteByLid(int Tlid)
		{
			return dal.DeleteByLid(Tlid);
		}

		/// <summary>
		/// 按学案删除
		/// </summary>
		public bool DeleteByCid(int Tcid)
		{
			return dal.DeleteByCid(Tcid);
		}

		/// <summary>
		/// 得到一个对象实体
		/// </summary>
		public LearnSite.Model.GaugeTask GetModel(int Tid)
		{
			return dal.GetModel(Tid);
		}

		/// <summary>
		/// 按环节取配置
		/// </summary>
		public LearnSite.Model.GaugeTask GetModelByLid(int Tlid)
		{
			return dal.GetModelByLid(Tlid);
		}

		/// <summary>
		/// 获得数据列表
		/// </summary>
		public DataSet GetList(string strWhere)
		{
			return dal.GetList(strWhere);
		}

		/// <summary>
		/// 列出所有「已开启学生自评」的环节（带学案标题与环节标题）。
		/// 教师端「学生自评查看」页的下拉框数据源。
		/// </summary>
		public DataSet GetSelfList()
		{
			return dal.GetSelfList();
		}

		/// <summary>
		/// 获取记录总数
		/// </summary>
		public int GetRecordCount(string strWhere)
		{
			return dal.GetRecordCount(strWhere);
		}

		/// <summary>
		/// 按环节保存（有则更新，无则新增），返回配置 Tid。
		/// 环节创建页保存后调用，Lid 必须已经生成。
		/// </summary>
		public int SaveByLid(LearnSite.Model.GaugeTask model)
		{
			if (model == null || !model.Tlid.HasValue || model.Tlid.Value <= 0)
			{
				return 0;
			}

			model.Tdate = DateTime.Now;
			LearnSite.Model.GaugeTask old = dal.GetModelByLid(model.Tlid.Value);
			if (old != null)
			{
				model.Tid = old.Tid;
				if (model.Tself == null)
				{
					model.Tself = old.Tself;
				}
				if (model.Tpeer == null)
				{
					model.Tpeer = old.Tpeer;
				}
				if (model.Tterm == null)
				{
					model.Tterm = old.Tterm;
				}
				if (string.IsNullOrEmpty(model.TselfItems) && old.TselfItems != null)
				{
					model.TselfItems = old.TselfItems;
				}
				if (string.IsNullOrEmpty(model.TpeerItems) && old.TpeerItems != null)
				{
					model.TpeerItems = old.TpeerItems;
				}
				dal.Update(model);
				return old.Tid;
			}

			return dal.Add(model);
		}

		/// <summary>
		/// 该环节是否开启了评价（自评或组内互评任一开启）
		/// </summary>
		public bool IsGaugeOn(int Tlid)
		{
			LearnSite.Model.GaugeTask model = dal.GetModelByLid(Tlid);
			if (model == null)
			{
				return false;
			}
			return (model.Tself.HasValue && model.Tself.Value) || (model.Tpeer.HasValue && model.Tpeer.Value);
		}

		#endregion  Method
	}
}
