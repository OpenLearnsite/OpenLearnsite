using System;

namespace LearnSite.Model
{
    /// <summary>
    /// 学生表现申请（对应表 AttitudeApply）。
    /// 学生在“申请表现”浮窗提交，教师在签到评价页确认后累加 Signin.Qattitude。
    /// </summary>
    public class AttitudeApply
    {
        private int _aaid;
        private int _aaqid;
        private int _aacid;
        private int _aasid;
        private string _aasnum = "";
        private string _aasname = "";
        private int _aagrade;
        private int _aaclass;
        private string _aatitle = "";
        private int _aascore;
        private DateTime _aatime = DateTime.Now;
        private int _aastatus;
        private int _aahid;
        private string _aahname = "";
        private DateTime? _aahandletime;

        public int Aaid { get { return _aaid; } set { _aaid = value; } }
        public int Aaqid { get { return _aaqid; } set { _aaqid = value; } }
        public int Aacid { get { return _aacid; } set { _aacid = value; } }
        public int Aasid { get { return _aasid; } set { _aasid = value; } }
        public string Aasnum { get { return _aasnum; } set { _aasnum = value; } }
        public string Aasname { get { return _aasname; } set { _aasname = value; } }
        public int Aagrade { get { return _aagrade; } set { _aagrade = value; } }
        public int Aaclass { get { return _aaclass; } set { _aaclass = value; } }
        public string Aatitle { get { return _aatitle; } set { _aatitle = value; } }
        public int Aascore { get { return _aascore; } set { _aascore = value; } }
        public DateTime Aatime { get { return _aatime; } set { _aatime = value; } }
        public int Aastatus { get { return _aastatus; } set { _aastatus = value; } }
        public int Aahid { get { return _aahid; } set { _aahid = value; } }
        public string Aahname { get { return _aahname; } set { _aahname = value; } }
        public DateTime? Aahandletime { get { return _aahandletime; } set { _aahandletime = value; } }
    }
}
