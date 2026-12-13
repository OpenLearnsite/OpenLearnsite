using System;
using System.Data;

namespace LearnSite.BLL
{
    /// <summary>
    /// 业务逻辑类:ActivityTimer（活动计时开始、暂停、继续、停止）
    /// </summary>
    public partial class ActivityTimer
    {
        private readonly LearnSite.DAL.ActivityTimer dal = new LearnSite.DAL.ActivityTimer();

        public ActivityTimer()
        {
        }

        #region  Method

        /// <summary>
        /// 开始一次计时，返回计时编号（0 表示参数不合法或写入失败）
        /// </summary>
        public int Start(int Thid, int grade, int classId, string title, int duration)
        {
            if (Thid <= 0 || grade <= 0 || classId <= 0)
                return 0;

            if (duration < 5) { duration = 5; }
            if (duration > 7200) { duration = 7200; }

            title = (title ?? "").Trim();
            if (title.Length == 0) { title = "活动计时"; }
            if (title.Length > 50) { title = title.Substring(0, 50); }

            DateTime start = DateTime.Now;
            return dal.Start(Thid, grade, classId, title, duration, start, start.AddSeconds(duration));
        }

        /// <summary>
        /// 本班当前计时
        /// </summary>
        public DataTable GetCurrent(int grade, int classId)
        {
            if (grade <= 0 || classId <= 0)
                return null;
            return dal.GetCurrent(grade, classId);
        }

        /// <summary>
        /// 按编号取本班某条计时
        /// </summary>
        public DataTable GetByTid(int Tid, int grade, int classId)
        {
            if (Tid <= 0 || grade <= 0 || classId <= 0)
                return null;
            return dal.GetByTid(Tid, grade, classId);
        }

        /// <summary>
        /// 暂停计时，返回是否成功
        /// </summary>
        public bool Pause(int Tid, int grade, int classId)
        {
            DataTable dt = GetByTid(Tid, grade, classId);
            if (dt == null)
                return false;

            DataRow row = dt.Rows[0];
            if (Convert.ToInt32(row["Tstatus"]) != 1)
                return false;

            int remain = 0;
            if (row["Tend"] != DBNull.Value)
            {
                DateTime end = Convert.ToDateTime(row["Tend"]);
                double seconds = (end - DateTime.Now).TotalSeconds;
                if (seconds > 0)
                    remain = (int)Math.Ceiling(seconds);
            }
            if (remain < 0) { remain = 0; }

            return dal.Pause(Tid, grade, classId, remain, DateTime.Now);
        }

        /// <summary>
        /// 继续计时，返回是否成功
        /// </summary>
        public bool Resume(int Tid, int grade, int classId)
        {
            DataTable dt = GetByTid(Tid, grade, classId);
            if (dt == null)
                return false;

            DataRow row = dt.Rows[0];
            if (Convert.ToInt32(row["Tstatus"]) != 2)
                return false;

            int remain = 0;
            if (row["Tremain"] != DBNull.Value)
                remain = Convert.ToInt32(row["Tremain"]);
            if (remain < 0) { remain = 0; }

            DateTime now = DateTime.Now;
            return dal.Resume(Tid, grade, classId, now.AddSeconds(remain), now);
        }

        /// <summary>
        /// 停止计时
        /// </summary>
        public bool Stop(int Tid, int grade, int classId)
        {
            if (Tid <= 0 || grade <= 0 || classId <= 0)
                return false;
            return dal.Stop(Tid, grade, classId, DateTime.Now);
        }

        #endregion  Method
    }
}
