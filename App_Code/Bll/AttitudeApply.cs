using System.Data;

namespace LearnSite.BLL
{
    /// <summary>
    /// 业务逻辑类:AttitudeApply（学生表现申请）
    /// </summary>
    public class AttitudeApply
    {
        private readonly LearnSite.DAL.AttitudeApply dal = new LearnSite.DAL.AttitudeApply();

        public int Add(LearnSite.Model.AttitudeApply model)
        {
            return dal.Add(model);
        }

        public LearnSite.Model.AttitudeApply GetModel(int Aaid)
        {
            return dal.GetModel(Aaid);
        }

        public DataTable GetTodayPending(int Aagrade, int Aaclass)
        {
            return dal.GetTodayPending(Aagrade, Aaclass);
        }

        public DataTable GetTodayBySnum(string Aasnum)
        {
            return dal.GetTodayBySnum(Aasnum);
        }

        public int Handle(int Aaid, int Aastatus, int Aahid, string Aahname)
        {
            return dal.Handle(Aaid, Aastatus, Aahid, Aahname);
        }
    }
}
