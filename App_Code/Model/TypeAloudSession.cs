using System;

namespace LearnSite.Model
{
    /// <summary>
    /// 打字宝典「入门」模块（TypeAloud）—— 练习流水。
    /// 完成一课记一条，供排行榜取最佳速度/正确率。
    /// </summary>
    [Serializable]
    public class TypeAloudSession
    {
        public TypeAloudSession()
        { }

        private int _sid;
        private int _ssid;
        private string _snum;
        private int _slevel;
        private int _slesson;
        private int _swpm;
        private int _sacc;
        private int _sperfect;
        private int _srows;
        private int _sseconds;
        private DateTime _sdate;

        public int Sid
        {
            set { _sid = value; }
            get { return _sid; }
        }
        public int Ssid
        {
            set { _ssid = value; }
            get { return _ssid; }
        }
        public string Snum
        {
            set { _snum = value; }
            get { return _snum; }
        }
        public int Slevel
        {
            set { _slevel = value; }
            get { return _slevel; }
        }
        public int Slesson
        {
            set { _slesson = value; }
            get { return _slesson; }
        }
        /// <summary>英文词/分（不是中文字/分，不可与 Ptyper 混排）</summary>
        public int Swpm
        {
            set { _swpm = value; }
            get { return _swpm; }
        }
        public int Sacc
        {
            set { _sacc = value; }
            get { return _sacc; }
        }
        public int Sperfect
        {
            set { _sperfect = value; }
            get { return _sperfect; }
        }
        public int Srows
        {
            set { _srows = value; }
            get { return _srows; }
        }
        public int Sseconds
        {
            set { _sseconds = value; }
            get { return _sseconds; }
        }
        public DateTime Sdate
        {
            set { _sdate = value; }
            get { return _sdate; }
        }

        /// <summary>本次练习的聚合统计（手指/错误类型/易错键），JSON 字符串；供进步分析</summary>
        public string Smeta { get; set; }
    }
}
