using System;
using System.Data;
using LearnSite.Model;

namespace LearnSite.BLL
{
    /// <summary>
    /// 业务逻辑类:QfTask（数据收集表任务）
    /// </summary>
    public partial class QfTask
    {
        private readonly LearnSite.DAL.QfTask dal = new LearnSite.DAL.QfTask();

        public QfTask()
        {}

        #region  Method

        public int Add(LearnSite.Model.QfTask model)
        {
            return dal.Add(model);
        }

        public bool Update(LearnSite.Model.QfTask model)
        {
            return dal.Update(model);
        }

        public bool Delete(int Qid)
        {
            bool ok = dal.Delete(Qid);
            if (ok)
            {
                LearnSite.Common.QfCollabStore.DeleteDraftsByQid(Qid);
                try { LearnSite.ChatServer.QfCollabHub.Instance.ClearRoomsByQid(Qid); } catch { }
            }
            return ok;
        }

        public LearnSite.Model.QfTask GetModel(int Qid)
        {
            return dal.GetModel(Qid);
        }

        public DataSet GetListByCid(int Qcid)
        {
            return dal.GetListByCid(Qcid);
        }

        public DataSet GetListByOwner(int Qowner)
        {
            return dal.GetListByOwner(Qowner);
        }

        /// <summary>
        /// 按「教师 + 年级 + 学期」列出收集表（年级/学期由收集表绑定的学案推导）
        /// </summary>
        public DataSet GetListByGradeTerm(int Qowner, int Cobj, int Cterm)
        {
            return dal.GetListByGradeTerm(Qowner, Cobj, Cterm);
        }

        /// <summary>
        /// 已有收集表的学案编号（学案列表用来判断「数据收集表」按钮要不要置灰）
        /// </summary>
        public DataSet GetBoundCourseIds()
        {
            return dal.GetBoundCourseIds();
        }

        public bool IsOwner(int Qid, int Qowner)
        {
            return dal.Exists(Qid, Qowner);
        }

        /// <summary>
        /// 在学案下新建一个收集表，返回新收集表ID（0 表示失败）
        /// </summary>
        public int CreateForCourse(int Cid, int Hid, string title)
        {
            if (Cid <= 0 || Hid <= 0)
                return 0;

            LearnSite.Model.QfTask model = new LearnSite.Model.QfTask();
            model.Qcid = Cid;
            model.Qowner = Hid;
            model.Qtitle = string.IsNullOrEmpty(title) ? "未命名收集表" : title.Trim();
            model.Qschema = "";
            model.Qpublish = 0;
            model.Qdate = DateTime.Now;
            return dal.Add(model);
        }

        /// <summary>
        /// 新建一个不绑定学案的收集表（可独立发给其他老师/班级使用）
        /// </summary>
        public int CreateStandalone(int Hid, string title)
        {
            return CreateForCourse(0, Hid, title);
        }

        #endregion  Method
    }
}