using System;
namespace LearnSite.Model
{
    /// <summary>
    /// SurveyPaper:调查问卷实体类
    /// </summary>
    [Serializable]
    public partial class SurveyPaper
    {
        public SurveyPaper()
        { }
        #region Model
        private int _sid;
        private string _stitle;
        private string _sdescription;
        private int? _scid;
        private int? _shid;
        private DateTime? _stime;
        private bool _sclose = true;
        private int? _scount = 0;
        private string _sdata;
        private string _sorder;
        /// <summary>
        /// 调查编号
        /// </summary>
        public int Sid
        {
            set { _sid = value; }
            get { return _sid; }
        }
        /// <summary>
        /// 调查标题
        /// </summary>
        public string Stitle
        {
            set { _stitle = value; }
            get { return _stitle; }
        }
        /// <summary>
        /// 调查描述
        /// </summary>
        public string Sdescription
        {
            set { _sdescription = value; }
            get { return _sdescription; }
        }
        /// <summary>
        /// 所属课程 Cid
        /// </summary>
        public int? Scid
        {
            set { _scid = value; }
            get { return _scid; }
        }
        /// <summary>
        /// 教师 Hid
        /// </summary>
        public int? Shid
        {
            set { _shid = value; }
            get { return _shid; }
        }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? Stime
        {
            set { _stime = value; }
            get { return _stime; }
        }
        /// <summary>
        /// 是否关闭
        /// </summary>
        public bool Sclose
        {
            set { _sclose = value; }
            get { return _sclose; }
        }
        /// <summary>
        /// 题目数
        /// </summary>
        public int? Scount
        {
            set { _scount = value; }
            get { return _scount; }
        }
        /// <summary>
        /// 题目 JSON
        /// </summary>
        public string Sdata
        {
            set { _sdata = value; }
            get { return _sdata; }
        }
        /// <summary>
        /// 乱序设置：json格式 {"sq":true,"so":true}
        /// </summary>
        public string Sorder
        {
            set { _sorder = value; }
            get { return _sorder; }
        }
        #endregion Model
    }
}
