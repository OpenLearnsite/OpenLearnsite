using System;
namespace LearnSite.Model
{
    /// <summary>
    /// SurveyResponse:调查答卷实体类
    /// </summary>
    [Serializable]
    public partial class SurveyResponse
    {
        public SurveyResponse()
        { }
        #region Model
        private int _rid;
        private int? _sid;
        private int? _rsid;
        private string _rsnum;
        private string _rsname;
        private int? _rsgrade;
        private int? _rsclass;
        private DateTime? _rtime;
        private string _rdata;
        /// <summary>
        /// 答卷编号
        /// </summary>
        public int Rid
        {
            set { _rid = value; }
            get { return _rid; }
        }
        /// <summary>
        /// 调查编号 SurveyPaper.Sid
        /// </summary>
        public int? Sid
        {
            set { _sid = value; }
            get { return _sid; }
        }
        /// <summary>
        /// 学生编号
        /// </summary>
        public int? Rsid
        {
            set { _rsid = value; }
            get { return _rsid; }
        }
        /// <summary>
        /// 学号
        /// </summary>
        public string Rsnum
        {
            set { _rsnum = value; }
            get { return _rsnum; }
        }
        /// <summary>
        /// 姓名
        /// </summary>
        public string Rsname
        {
            set { _rsname = value; }
            get { return _rsname; }
        }
        /// <summary>
        /// 年级
        /// </summary>
        public int? Rsgrade
        {
            set { _rsgrade = value; }
            get { return _rsgrade; }
        }
        /// <summary>
        /// 班级
        /// </summary>
        public int? Rsclass
        {
            set { _rsclass = value; }
            get { return _rsclass; }
        }
        /// <summary>
        /// 提交时间
        /// </summary>
        public DateTime? Rtime
        {
            set { _rtime = value; }
            get { return _rtime; }
        }
        /// <summary>
        /// 回答 JSON
        /// </summary>
        public string Rdata
        {
            set { _rdata = value; }
            get { return _rdata; }
        }
        #endregion Model
    }
}
