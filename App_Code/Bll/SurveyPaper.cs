using System;
using System.Data;
using System.Collections.Generic;
using LearnSite.Common;
using LearnSite.Model;
namespace LearnSite.BLL
{
    /// <summary>
    /// SurveyPaper
    /// </summary>
    public partial class SurveyPaper
    {
        private readonly LearnSite.DAL.SurveyPaper dal = new LearnSite.DAL.SurveyPaper();
        public SurveyPaper()
        { }
        #region  BasicMethod

        /// <summary>
        /// 增加一条数据
        /// </summary>
        public int Add(LearnSite.Model.SurveyPaper model)
        {
            return dal.Add(model);
        }

        /// <summary>
        /// 更新一条数据
        /// </summary>
        public bool Update(LearnSite.Model.SurveyPaper model)
        {
            return dal.Update(model);
        }

        /// <summary>
        /// 删除一条数据
        /// </summary>
        public bool Delete(int Sid)
        {
            return dal.Delete(Sid);
        }

        /// <summary>
        /// 得到一个对象实体
        /// </summary>
        public LearnSite.Model.SurveyPaper GetModel(int Sid)
        {
            return dal.GetModel(Sid);
        }

        /// <summary>
        /// 获得数据列表
        /// </summary>
        public DataSet GetList(string strWhere)
        {
            return dal.GetList(strWhere);
        }

        /// <summary>
        /// 获得数据列表
        /// </summary>
        public List<LearnSite.Model.SurveyPaper> GetModelList(string strWhere)
        {
            return dal.GetModelList(strWhere);
        }

        #endregion  BasicMethod
    }
}
