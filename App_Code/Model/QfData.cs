using System;

namespace LearnSite.Model
{
    /// <summary>
    /// QfData:收集数据实体类（一个收集表下，一个学生一条，重复提交为修改）
    /// </summary>
    [Serializable]
    public class QfData
    {
        public QfData()
        {}

        #region Model
        private int _did;
        private int _qid;
        private int _dsid;
        private string _dsnum;
        private string _dsname;
        private int _dgrade;
        private int _dclass;
        private int _dgroup;
        private string _ddata;
        private DateTime _dtime;
        private string _dip;
        private int? _dscore;
        private int _dfull;

        /// <summary>
        /// 记录ID
        /// </summary>
        public int Did
        {
            set { _did = value; }
            get { return _did; }
        }

        /// <summary>
        /// 收集表ID
        /// </summary>
        public int Qid
        {
            set { _qid = value; }
            get { return _qid; }
        }

        /// <summary>
        /// 学生ID（Sid）
        /// </summary>
        public int Dsid
        {
            set { _dsid = value; }
            get { return _dsid; }
        }

        /// <summary>
        /// 学号
        /// </summary>
        public string Dsnum
        {
            set { _dsnum = value; }
            get { return _dsnum; }
        }

        /// <summary>
        /// 姓名
        /// </summary>
        public string Dsname
        {
            set { _dsname = value; }
            get { return _dsname; }
        }

        /// <summary>
        /// 年级
        /// </summary>
        public int Dgrade
        {
            set { _dgrade = value; }
            get { return _dgrade; }
        }

        /// <summary>
        /// 班级
        /// </summary>
        public int Dclass
        {
            set { _dclass = value; }
            get { return _dclass; }
        }

        /// <summary>
        /// 小组
        /// </summary>
        public int Dgroup
        {
            set { _dgroup = value; }
            get { return _dgroup; }
        }

        /// <summary>
        /// 学生提交的整包 JSON
        /// </summary>
        public string Ddata
        {
            set { _ddata = value; }
            get { return _ddata; }
        }

        /// <summary>
        /// 提交（或最后修改）时间
        /// </summary>
        public DateTime Dtime
        {
            set { _dtime = value; }
            get { return _dtime; }
        }

        /// <summary>
        /// 提交来源 IP
        /// </summary>
        public string Dip
        {
            set { _dip = value; }
            get { return _dip; }
        }

        /// <summary>
        /// 数据分：本次支架/老师给出的得分（NULL = 没上报 / 支架没判分 ⇒ 该件记 0%）
        /// </summary>
        public int? Dscore
        {
            set { _dscore = value; }
            get { return _dscore; }
        }

        /// <summary>
        /// 本次满分快照（提交时的 QfTask.Qfull）。每人存一份 ⇒ 老师日后改满分不追改历史成绩。
        /// 0 = 未上报，读取时回退到 QfTask.Qfull。
        /// </summary>
        public int Dfull
        {
            set { _dfull = value; }
            get { return _dfull; }
        }
        #endregion Model
    }
}