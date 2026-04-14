using System;
namespace LearnSite.Model
{
    [Serializable]
    public class ScoreWeightConfig
    {
        public ScoreWeightConfig()
        { }

        private int _scid;
        private string _scname;
        private decimal _attitudeweight;
        private decimal _workweight;
        private decimal _examweight;
        private decimal _signinweight;
        private string _calculatetype;
        private DateTime _screatetime;
        private DateTime _supdatetime;

        public int SCid
        {
            set { _scid = value; }
            get { return _scid; }
        }

        public string SCname
        {
            set { _scname = value; }
            get { return _scname; }
        }

        public decimal AttitudeWeight
        {
            set { _attitudeweight = value; }
            get { return _attitudeweight; }
        }

        public decimal WorkWeight
        {
            set { _workweight = value; }
            get { return _workweight; }
        }

        public decimal ExamWeight
        {
            set { _examweight = value; }
            get { return _examweight; }
        }

        public decimal SignInWeight
        {
            set { _signinweight = value; }
            get { return _signinweight; }
        }

        public DateTime SCreatetime
        {
            set { _screatetime = value; }
            get { return _screatetime; }
        }

        public DateTime SUpdatetime
        {
            set { _supdatetime = value; }
            get { return _supdatetime; }
        }

        public string CalculateType
        {
            set { _calculatetype = value; }
            get { return _calculatetype; }
        }
    }
}