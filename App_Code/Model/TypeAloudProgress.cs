using System;

namespace LearnSite.Model
{
    /// <summary>
    /// 打字宝典「入门」模块（TypeAloud）—— 学生每课进度。
    /// 一课一行，Pwords 存该课 words 的 JSON 快照，唯一键 (Psid,Plevel,Plesson)。
    /// </summary>
    [Serializable]
    public class TypeAloudProgress
    {
        public TypeAloudProgress()
        { }

        private int _pid;
        private int _psid;
        private string _psnum;
        private int _plevel;
        private int _plesson;
        private string _pwords;
        private int _pmastered;
        private int _ptotal;
        private int _prows;
        private int _pbestWpm;
        private int _pbestAcc;
        private DateTime _pupdated;

        public int Pid
        {
            set { _pid = value; }
            get { return _pid; }
        }
        public int Psid
        {
            set { _psid = value; }
            get { return _psid; }
        }
        public string Psnum
        {
            set { _psnum = value; }
            get { return _psnum; }
        }
        public int Plevel
        {
            set { _plevel = value; }
            get { return _plevel; }
        }
        public int Plesson
        {
            set { _plesson = value; }
            get { return _plesson; }
        }
        /// <summary>该课 words 的 JSON：{"cat":{"cleanStreak":2,"mastered":true,"attempts":3}}</summary>
        public string Pwords
        {
            set { _pwords = value; }
            get { return _pwords; }
        }
        public int Pmastered
        {
            set { _pmastered = value; }
            get { return _pmastered; }
        }
        public int Ptotal
        {
            set { _ptotal = value; }
            get { return _ptotal; }
        }
        /// <summary>本课已完成的行数（用于「完成 ≥3 行」的正确率门槛）</summary>
        public int Prows
        {
            set { _prows = value; }
            get { return _prows; }
        }
        public int PbestWpm
        {
            set { _pbestWpm = value; }
            get { return _pbestWpm; }
        }
        public int PbestAcc
        {
            set { _pbestAcc = value; }
            get { return _pbestAcc; }
        }
        public DateTime Pupdated
        {
            set { _pupdated = value; }
            get { return _pupdated; }
        }
    }
}
