using System;

namespace LearnSite.Model
{
    /// <summary>
    /// 课堂评价 · 快捷评语条目（对应表 GaugeScoreOption）。
    /// Okind：add=加分项 / sub=减分项。
    /// </summary>
    public class GaugeScoreOption
    {
        private int _oid;
        private string _okind = "";
        private string _oname = "";
        private int _oscore;
        private string _oicon = "";
        private int _osort;
        private bool _oenabled = true;

        public int Oid { get { return _oid; } set { _oid = value; } }
        public string Okind { get { return _okind; } set { _okind = value; } }
        public string Oname { get { return _oname; } set { _oname = value; } }
        public int Oscore { get { return _oscore; } set { _oscore = value; } }
        public string Oicon { get { return _oicon; } set { _oicon = value; } }
        public int Osort { get { return _osort; } set { _osort = value; } }
        public bool Oenabled { get { return _oenabled; } set { _oenabled = value; } }
    }
}
