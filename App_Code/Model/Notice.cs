using System;

namespace LearnSite.Model
{
    /// <summary>
    /// Notice：学习通知主表实体（一条通知对应多名接收学生）
    /// </summary>
    [Serializable]
    public class Notice
    {
        public Notice()
        {
        }

        #region Model
        private int _nid;
        private int _nhid;
        private string _ncontent;
        private string _ntitle;
        private DateTime _ndate;
        private int _ngrade;
        private int _nclass;
        private int _ntype;
        private bool _nrevoke;
        private DateTime _nrevokedate;
        private bool _nfloat;
        private string _nfpos;
        private bool _nstop;

        /// <summary>
        /// 通知编号
        /// </summary>
        public int Nid
        {
            set { _nid = value; }
            get { return _nid; }
        }

        /// <summary>
        /// 发布教师编号（Teacher.Hid）
        /// </summary>
        public int Nhid
        {
            set { _nhid = value; }
            get { return _nhid; }
        }

        /// <summary>
        /// 通知正文
        /// </summary>
        public string Ncontent
        {
            set { _ncontent = value; }
            get { return _ncontent; }
        }

        /// <summary>
        /// 通知标题（选填，最多 100 字）
        /// </summary>
        public string Ntitle
        {
            set { _ntitle = value; }
            get { return _ntitle; }
        }

        /// <summary>
        /// 是否悬浮显示在学生页面
        /// </summary>
        public bool Nfloat
        {
            set { _nfloat = value; }
            get { return _nfloat; }
        }

        /// <summary>
        /// 悬浮位置：top=顶部中间，bottom=底部中间（默认）
        /// </summary>
        public string Nfpos
        {
            set { _nfpos = value; }
            get { return _nfpos; }
        }

        /// <summary>
        /// 教师是否已点击「停止悬浮」
        /// </summary>
        public bool Nstop
        {
            set { _nstop = value; }
            get { return _nstop; }
        }

        /// <summary>
        /// 发布时间
        /// </summary>
        public DateTime Ndate
        {
            set { _ndate = value; }
            get { return _ndate; }
        }

        /// <summary>
        /// 年级
        /// </summary>
        public int Ngrade
        {
            set { _ngrade = value; }
            get { return _ngrade; }
        }

        /// <summary>
        /// 班级
        /// </summary>
        public int Nclass
        {
            set { _nclass = value; }
            get { return _nclass; }
        }

        /// <summary>
        /// 通知类型（0=普通通知，预留）
        /// </summary>
        public int Ntype
        {
            set { _ntype = value; }
            get { return _ntype; }
        }

        /// <summary>
        /// 是否已撤回
        /// </summary>
        public bool Nrevoke
        {
            set { _nrevoke = value; }
            get { return _nrevoke; }
        }

        /// <summary>
        /// 撤回时间（未撤回为 DateTime.MinValue）
        /// </summary>
        public DateTime Nrevokedate
        {
            set { _nrevokedate = value; }
            get { return _nrevokedate; }
        }
        #endregion Model
    }
}
