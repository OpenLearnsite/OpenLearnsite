using System;
using System.Data;

namespace LearnSite.BLL
{
    /// <summary>
    /// 业务逻辑类:StuAsk（学案「我有问题」学生提问与教师回复）
    /// </summary>
    public partial class StuAsk
    {
        private readonly LearnSite.DAL.StuAsk dal = new LearnSite.DAL.StuAsk();

        public StuAsk()
        {
        }

        #region  Method

        /// <summary>
        /// 学生提交一条提问，返回新记录ID（0 表示参数不合法或写入失败）
        /// </summary>
        public int Ask(int Sqcid, int Sqsid, string Sqsnum, string Sqsname, int Sqgrade, int Sqclass, string content)
        {
            if (Sqcid <= 0 || Sqsid <= 0)
                return 0;

            content = (content ?? "").Trim();
            if (content.Length == 0)
                return 0;
            if (content.Length > 1000)
                content = content.Substring(0, 1000);

            LearnSite.Model.StuAsk model = new LearnSite.Model.StuAsk();
            model.Sqcid = Sqcid;
            model.Sqsid = Sqsid;
            model.Sqsnum = Sqsnum ?? "";
            model.Sqsname = Sqsname ?? "";
            model.Sqgrade = Sqgrade;
            model.Sqclass = Sqclass;
            model.Sqcontent = content;
            model.Sqtime = DateTime.Now;

            return dal.Add(model);
        }

        /// <summary>
        /// 教师回复某条提问。回复内容为空返回 false。
        /// </summary>
        public bool Reply(int Sqid, int Sqhid, string Sqhname, string reply)
        {
            if (Sqid <= 0)
                return false;

            reply = (reply ?? "").Trim();
            if (reply.Length == 0)
                return false;
            if (reply.Length > 1000)
                reply = reply.Substring(0, 1000);

            return dal.Reply(Sqid, Sqhid, Sqhname, reply);
        }

        /// <summary>
        /// 取某学案、某班的全部提问（未回复优先）
        /// </summary>
        public DataSet GetListByClass(int Sqcid, int Sqgrade, int Sqclass)
        {
            return dal.GetListByClass(Sqcid, Sqgrade, Sqclass);
        }

        /// <summary>
        /// 取某学生在本学案的提问与回复
        /// </summary>
        public DataSet GetListByStudent(int Sqcid, int Sqsid)
        {
            return dal.GetListByStudent(Sqcid, Sqsid);
        }

        /// <summary>
        /// 某学案某班中尚未回复的提问条数
        /// </summary>
        public int CountUnanswered(int Sqcid, int Sqgrade, int Sqclass)
        {
            return dal.CountUnanswered(Sqcid, Sqgrade, Sqclass);
        }

        #endregion  Method
    }
}
