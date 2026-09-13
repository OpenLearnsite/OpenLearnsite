using System;
using System.Data;
using System.Collections.Generic;
using LearnSite.Common;
using LearnSite.Model;
namespace LearnSite.BLL
{
    /// <summary>
    /// SurveyResponse
    /// </summary>
    public partial class SurveyResponse
    {
        private readonly LearnSite.DAL.SurveyResponse dal = new LearnSite.DAL.SurveyResponse();
        public SurveyResponse()
        { }
        #region  BasicMethod

        /// <summary>
        /// 增加一条数据
        /// </summary>
        public int Add(LearnSite.Model.SurveyResponse model)
        {
            return dal.Add(model);
        }

        /// <summary>
        /// 更新一条数据
        /// </summary>
        public bool Update(LearnSite.Model.SurveyResponse model)
        {
            return dal.Update(model);
        }

        /// <summary>
        /// 删除一条数据
        /// </summary>
        public bool Delete(int Rid)
        {
            return dal.Delete(Rid);
        }

        /// <summary>
        /// 删除某调查的全部答卷
        /// </summary>
        public bool DeleteBySid(int Sid)
        {
            return dal.DeleteBySid(Sid);
        }

        /// <summary>
        /// 得到一个对象实体
        /// </summary>
        public LearnSite.Model.SurveyResponse GetModel(int Rid)
        {
            return dal.GetModel(Rid);
        }

        /// <summary>
        /// 得到某学生某调查的答卷
        /// </summary>
        public LearnSite.Model.SurveyResponse GetModelme(int Sid, int Rsid)
        {
            return dal.GetModelme(Sid, Rsid);
        }

        /// <summary>
        /// 获得班级已填答卷列表
        /// </summary>
        public DataTable GetListClass(int Sid, int Rsgrade, int Rsclass)
        {
            return dal.GetListClass(Sid, Rsgrade, Rsclass);
        }

        /// <summary>
        /// 获得未填写调查的学生列表
        /// </summary>
        public DataTable GetListClassSname(int Sid, int Rsgrade, int Rsclass)
        {
            return dal.GetListClassSname(Sid, Rsgrade, Rsclass);
        }

        /// <summary>
        /// 获得数据列表
        /// </summary>
        public DataSet GetList(string strWhere)
        {
            return dal.GetList(strWhere);
        }

        #endregion  BasicMethod
    }
}
