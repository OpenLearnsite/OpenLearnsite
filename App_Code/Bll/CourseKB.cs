using System;
using System.Data;
using System.Collections.Generic;
using LearnSite.Model;

namespace LearnSite.BLL
{
    /// <summary>
    /// 业务逻辑类:CourseKB（学案-知识库绑定）
    /// </summary>
    public partial class CourseKB
    {
        private readonly LearnSite.DAL.CourseKB dal = new LearnSite.DAL.CourseKB();

        public CourseKB()
        {}

        #region  Method

        public int Add(LearnSite.Model.CourseKB model)
        {
            return dal.Add(model);
        }

        public bool Update(LearnSite.Model.CourseKB model)
        {
            return dal.Update(model);
        }

        public bool Delete(int Id)
        {
            return dal.Delete(Id);
        }

        public bool DeleteByCid(int Cid)
        {
            return dal.DeleteByCid(Cid);
        }

        public LearnSite.Model.CourseKB GetModel(int Id)
        {
            return dal.GetModel(Id);
        }

        public LearnSite.Model.CourseKB GetModelByCid(int Cid)
        {
            return dal.GetModelByCid(Cid);
        }

        public DataSet GetList(string strWhere)
        {
            return dal.GetList(strWhere);
        }

        /// <summary>
        /// 保存（或更新）某学案的知识库绑定；KbPath 为空时删除绑定
        /// </summary>
        public bool SaveBinding(int Cid, string KbPath)
        {
            if (string.IsNullOrEmpty(KbPath))
            {
                return dal.DeleteByCid(Cid);
            }

            LearnSite.Model.CourseKB model = dal.GetModelByCid(Cid);
            if (model == null)
            {
                model = new LearnSite.Model.CourseKB();
                model.Cid = Cid;
                model.KbPath = KbPath;
                model.CreateTime = DateTime.Now;
                return dal.Add(model) > 0;
            }
            else
            {
                model.KbPath = KbPath;
                return dal.Update(model);
            }
        }

        #endregion  Method
    }
}
