using System;

namespace LearnSite.Model
{
    /// <summary>
    /// ActivityTimer：活动计时主表实体（按年级班级取最新一条）
    /// </summary>
    [Serializable]
    public class ActivityTimer
    {
        public ActivityTimer()
        {
        }

        #region Model
        private int _tid;
        private int _thid;
        private int _tgrade;
        private int _tclass;
        private string _ttitle;
        private int _tduration;
        private DateTime _tstart;
        private DateTime _tend;
        private int _tremain;
        private int _tstatus;
        private DateTime _tupdated;

        /// <summary>
        /// 计时编号
        /// </summary>
        public int Tid
        {
            set { _tid = value; }
            get { return _tid; }
        }

        /// <summary>
        /// 发起教师编号（Teacher.Hid）
        /// </summary>
        public int Thid
        {
            set { _thid = value; }
            get { return _thid; }
        }

        /// <summary>
        /// 年级
        /// </summary>
        public int Tgrade
        {
            set { _tgrade = value; }
            get { return _tgrade; }
        }

        /// <summary>
        /// 班级
        /// </summary>
        public int Tclass
        {
            set { _tclass = value; }
            get { return _tclass; }
        }

        /// <summary>
        /// 计时标题
        /// </summary>
        public string Ttitle
        {
            set { _ttitle = value; }
            get { return _ttitle; }
        }

        /// <summary>
        /// 原始时长（秒）
        /// </summary>
        public int Tduration
        {
            set { _tduration = value; }
            get { return _tduration; }
        }

        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime Tstart
        {
            set { _tstart = value; }
            get { return _tstart; }
        }

        /// <summary>
        /// 结束时间（运行中有效，暂停时为空）
        /// </summary>
        public DateTime Tend
        {
            set { _tend = value; }
            get { return _tend; }
        }

        /// <summary>
        /// 暂停时剩余秒数
        /// </summary>
        public int Tremain
        {
            set { _tremain = value; }
            get { return _tremain; }
        }

        /// <summary>
        /// 状态：0=已停止、1=运行中、2=已暂停
        /// </summary>
        public int Tstatus
        {
            set { _tstatus = value; }
            get { return _tstatus; }
        }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime Tupdated
        {
            set { _tupdated = value; }
            get { return _tupdated; }
        }
        #endregion Model
    }
}
