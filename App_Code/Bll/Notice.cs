using System;
using System.Collections.Generic;
using System.Data;

namespace LearnSite.BLL
{
    /// <summary>
    /// 业务逻辑类:Notice（学习通知发布、查询、撤回）
    /// </summary>
    public partial class Notice
    {
        private readonly LearnSite.DAL.Notice dal = new LearnSite.DAL.Notice();

        public Notice()
        {
        }

        #region  Method

        /// <summary>
        /// 发布一条学习通知给指定学生，返回通知编号（0 表示参数不合法或写入失败）
        /// </summary>
        public int Publish(int Nhid, string Ntitle, string content, int Ngrade, int Nclass, bool isFloat, string fpos, int level, IList<LearnSite.Model.NoticeTarget> targets)
        {
            if (Nhid <= 0 || targets == null || targets.Count == 0)
                return 0;

            content = (content ?? "").Trim();
            if (content.Length == 0)
                return 0;
            if (content.Length > 500)
                content = content.Substring(0, 500);

            // 通知级别（必选）：1=绿色任务、2=黄色提醒、3=红色警告
            if (level < 1 || level > 3)
                level = 1;

            Ntitle = (Ntitle ?? "").Trim();
            if (Ntitle.Length > 100)
                Ntitle = Ntitle.Substring(0, 100);

            fpos = (fpos ?? "").Trim().ToLower();
            if (fpos != "top" && fpos != "bottom")
                fpos = "bottom";

            // 去重并丢弃无效学生，避免同一条通知给同一学生写入多条明细
            List<LearnSite.Model.NoticeTarget> valid = new List<LearnSite.Model.NoticeTarget>();
            HashSet<int> seen = new HashSet<int>();
            foreach (LearnSite.Model.NoticeTarget t in targets)
            {
                if (t == null || t.Nsid <= 0 || seen.Contains(t.Nsid))
                    continue;
                t.Nid = 0;
                t.Snum = (t.Snum ?? "").Trim();
                t.Tread = false;
                seen.Add(t.Nsid);
                valid.Add(t);
            }
            if (valid.Count == 0)
                return 0;

            LearnSite.Model.Notice model = new LearnSite.Model.Notice();
            model.Nhid = Nhid;
            model.Ncontent = content;
            model.Ntitle = Ntitle;
            model.Ndate = DateTime.Now;
            model.Ngrade = Ngrade;
            model.Nclass = Nclass;
            model.Ntype = level;
            model.Nrevoke = false;
            model.Nfloat = isFloat;
            model.Nfpos = fpos;

            return dal.Add(model, valid);
        }

        /// <summary>
        /// 学生当前应显示的悬浮通知（无则返回 null）
        /// </summary>
        public DataTable GetFloat(int Nsid)
        {
            if (Nsid <= 0)
                return null;
            return dal.GetFloat(Nsid);
        }

        /// <summary>
        /// 教师本班当前正在悬浮的通知（无则返回 null）
        /// </summary>
        public DataTable GetActiveFloat(int Nhid, int Ngrade, int Nclass)
        {
            if (Nhid <= 0 || Ngrade <= 0 || Nclass <= 0)
                return null;
            return dal.GetActiveFloat(Nhid, Ngrade, Nclass);
        }

        /// <summary>
        /// 停止本班正在悬浮的通知，返回受影响条数
        /// </summary>
        public int StopFloat(int Nhid, int Ngrade, int Nclass)
        {
            if (Nhid <= 0 || Ngrade <= 0 || Nclass <= 0)
                return 0;
            return dal.StopFloat(Nhid, Ngrade, Nclass);
        }

        /// <summary>
        /// 教师端通知记录（含已读统计）
        /// </summary>
        public DataSet GetTeacherList(int Nhid, int Ngrade, int Nclass, int top)
        {
            return dal.GetTeacherList(Nhid, Ngrade, Nclass, top);
        }

        /// <summary>
        /// 教师端查看单条通知
        /// </summary>
        public DataTable GetModel(int Nid, int Nhid)
        {
            return dal.GetModel(Nid, Nhid);
        }

        /// <summary>
        /// 某条通知的接收学生与已读状态
        /// </summary>
        public DataSet GetTargets(int Nid, int Nhid)
        {
            return dal.GetTargets(Nid, Nhid);
        }

        /// <summary>
        /// 学生未读通知数
        /// </summary>
        public int CountUnread(int Nsid)
        {
            if (Nsid <= 0)
                return 0;
            return dal.CountUnread(Nsid);
        }

        /// <summary>
        /// 学生端通知列表
        /// </summary>
        public DataSet GetStudentList(int Nsid, int top)
        {
            if (Nsid <= 0)
                return null;
            return dal.GetStudentList(Nsid, top);
        }

        /// <summary>
        /// 学生端未读通知列表（供自动弹窗逐条提醒）
        /// </summary>
        public DataSet GetUnreadList(int Nsid, int top)
        {
            if (Nsid <= 0)
                return null;
            return dal.GetUnreadList(Nsid, top);
        }

        /// <summary>
        /// 学生确认已读某一条通知
        /// </summary>
        public bool MarkRead(int Nsid, int Nid)
        {
            if (Nsid <= 0 || Nid <= 0)
                return false;
            return dal.MarkRead(Nsid, Nid);
        }

        /// <summary>
        /// 撤回通知（已读的也可以撤回）
        /// </summary>
        public bool Revoke(int Nid, int Nhid)
        {
            if (Nid <= 0 || Nhid <= 0)
                return false;
            return dal.Revoke(Nid, Nhid);
        }

        #endregion  Method
    }
}
