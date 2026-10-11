using System;
using System.Data;
using System.Collections.Generic;
using LearnSite.Model;
namespace LearnSite.BLL
{
    /// <summary>
    /// AIProvider
    /// </summary>
    public partial class AIProvider
    {
        private readonly LearnSite.DAL.AIProvider dal=new LearnSite.DAL.AIProvider();
        public AIProvider()
        {}
        #region  Method

        /// <summary>
        /// 增加一条数据
        /// </summary>
        public int Add(LearnSite.Model.AIProvider model)
        {
            return dal.Add(model);
        }

        /// <summary>
        /// 更新一条数据
        /// </summary>
        public bool Update(LearnSite.Model.AIProvider model)
        {
            return dal.Update(model);
        }

        /// <summary>
        /// 删除一条数据
        /// </summary>
        public bool Delete(int Id)
        {
            return dal.Delete(Id);
        }

        /// <summary>
        /// 得到一个对象实体
        /// </summary>
        public LearnSite.Model.AIProvider GetModel(int Id)
        {
            return dal.GetModel(Id);
        }

        /// <summary>
        /// 获得数据列表
        /// </summary>
        public DataSet GetList(string strWhere)
        {
            return dal.GetList(strWhere);
        }
        
        /// <summary>
        /// 设置默认模型（仅在该教师账号的配置范围内重置默认标记）
        /// </summary>
        public bool SetDefault(int Id, int hid)
        {
            return dal.SetDefault(Id, hid);
        }
        
        /// <summary>
        /// 获得指定教师账号下的配置列表
        /// </summary>
        public List<LearnSite.Model.AIProvider> GetModelListByHid(int hid)
        {
            return GetModelList("Hid=" + hid);
        }

        /// <summary>
        /// 取指定教师账号下的默认 Provider（无默认则取第一条）；该教师无配置时返回 null。
        /// </summary>
        public LearnSite.Model.AIProvider GetDefaultProviderByHid(int hid)
        {
            if (hid <= 0)
            {
                return null;
            }
            List<LearnSite.Model.AIProvider> list = GetModelListByHid(hid);
            if (list == null || list.Count == 0)
            {
                return null;
            }
            LearnSite.Model.AIProvider provider = list.Find(p => p.IsDefault);
            return provider ?? list[0];
        }
        
        /// <summary>
        /// 获得数据列表
        /// </summary>
        public List<LearnSite.Model.AIProvider> GetModelList(string strWhere)
        {
            DataSet ds = dal.GetList(strWhere);
            return DataTableToList(ds.Tables[0]);
        }
        
        /// <summary>
        /// 获得数据列表
        /// </summary>
        public List<LearnSite.Model.AIProvider> DataTableToList(DataTable dt)
        {
            return BllDataTableMappers.MapAIProviderList(dt);
        }

        #endregion  Method
    }
}
