using System;

namespace LearnSite.Model
{
    /// <summary>
    /// StuAsk：学案「我有问题」学生提问实体（一条提问对应一条教师回复）
    /// </summary>
    [Serializable]
    public class StuAsk
    {
        public StuAsk()
        {
        }

        #region Model
        private int _sqid;
        private int _sqcid;
        private int _sqsid;
        private string _sqsnum;
        private string _sqsname;
        private int _sqgrade;
        private int _sqclass;
        private string _sqcontent;
        private DateTime _sqtime;
        private string _sqreply;
        private DateTime _sqreplytime;
        private int _sqhid;
        private string _sqhname;

        /// <summary>
        /// 提问记录ID
        /// </summary>
        public int Sqid
        {
            set { _sqid = value; }
            get { return _sqid; }
        }

        /// <summary>
        /// 学案编号（Courses.Cid）
        /// </summary>
        public int Sqcid
        {
            set { _sqcid = value; }
            get { return _sqcid; }
        }

        /// <summary>
        /// 学生编号（Students.Sid）
        /// </summary>
        public int Sqsid
        {
            set { _sqsid = value; }
            get { return _sqsid; }
        }

        /// <summary>
        /// 学号
        /// </summary>
        public string Sqsnum
        {
            set { _sqsnum = value; }
            get { return _sqsnum; }
        }

        /// <summary>
        /// 姓名
        /// </summary>
        public string Sqsname
        {
            set { _sqsname = value; }
            get { return _sqsname; }
        }

        /// <summary>
        /// 年级
        /// </summary>
        public int Sqgrade
        {
            set { _sqgrade = value; }
            get { return _sqgrade; }
        }

        /// <summary>
        /// 班级
        /// </summary>
        public int Sqclass
        {
            set { _sqclass = value; }
            get { return _sqclass; }
        }

        /// <summary>
        /// 学生问题内容
        /// </summary>
        public string Sqcontent
        {
            set { _sqcontent = value; }
            get { return _sqcontent; }
        }

        /// <summary>
        /// 提问时间
        /// </summary>
        public DateTime Sqtime
        {
            set { _sqtime = value; }
            get { return _sqtime; }
        }

        /// <summary>
        /// 老师回复（NULL/空 = 未回复）
        /// </summary>
        public string Sqreply
        {
            set { _sqreply = value; }
            get { return _sqreply; }
        }

        /// <summary>
        /// 回复时间
        /// </summary>
        public DateTime Sqreplytime
        {
            set { _sqreplytime = value; }
            get { return _sqreplytime; }
        }

        /// <summary>
        /// 回复教师编号（Teacher.Hid）
        /// </summary>
        public int Sqhid
        {
            set { _sqhid = value; }
            get { return _sqhid; }
        }

        /// <summary>
        /// 回复教师姓名
        /// </summary>
        public string Sqhname
        {
            set { _sqhname = value; }
            get { return _sqhname; }
        }
        #endregion Model
    }
}
