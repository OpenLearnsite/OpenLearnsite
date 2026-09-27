using System;
using System.Collections.Generic;
using LearnSite.Model;
namespace LearnSite.BLL
{
    /// <summary>
    /// AIChatLog 业务类（学生AI对话记录）
    /// </summary>
    public partial class AIChatLog
    {
        private readonly LearnSite.DAL.AIChatLog dal = new LearnSite.DAL.AIChatLog();
        public AIChatLog()
        { }

        /// <summary>追加一轮对话到某学生当天记录</summary>
        public bool Append(int sid, string snum, string sname, int sgrade, int sclass, int cid,
                            DateTime logDate, string appendText, int msgDelta, int riskScore, string riskEventsAppend)
        {
            return dal.Append(sid, snum, sname, sgrade, sclass, cid, logDate, appendText, msgDelta, riskScore, riskEventsAppend);
        }

        /// <summary>按条件获取记录列表</summary>
        public List<LearnSite.Model.AIChatLog> GetModelList(string strWhere)
        {
            return dal.DataTableToList(dal.GetList(strWhere).Tables[0]);
        }
    }
}