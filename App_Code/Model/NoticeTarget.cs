using System;

namespace LearnSite.Model
{
    /// <summary>
    /// NoticeTarget：学习通知的接收学生与已读状态
    /// </summary>
    [Serializable]
    public class NoticeTarget
    {
        public NoticeTarget()
        {
        }

        #region Model
        private int _tid;
        private int _nid;
        private int _nsid;
        private string _snum;
        private bool _tread;
        private DateTime _treaddate;

        /// <summary>
        /// 明细编号
        /// </summary>
        public int Tid
        {
            set { _tid = value; }
            get { return _tid; }
        }

        /// <summary>
        /// 通知编号（Notice.Nid）
        /// </summary>
        public int Nid
        {
            set { _nid = value; }
            get { return _nid; }
        }

        /// <summary>
        /// 接收学生编号（Students.Sid）
        /// </summary>
        public int Nsid
        {
            set { _nsid = value; }
            get { return _nsid; }
        }

        /// <summary>
        /// 学号
        /// </summary>
        public string Snum
        {
            set { _snum = value; }
            get { return _snum; }
        }

        /// <summary>
        /// 是否已读
        /// </summary>
        public bool Tread
        {
            set { _tread = value; }
            get { return _tread; }
        }

        /// <summary>
        /// 阅读时间（未读为 DateTime.MinValue）
        /// </summary>
        public DateTime Treaddate
        {
            set { _treaddate = value; }
            get { return _treaddate; }
        }
        #endregion Model
    }
}
