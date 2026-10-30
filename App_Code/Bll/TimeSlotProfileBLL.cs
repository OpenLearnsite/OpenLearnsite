using System;
using System.Data;
using LearnSite.DAL;

namespace LearnSite.BLL
{
    /// <summary>
    /// 作息表档案（学段）业务逻辑层
    /// </summary>
    public class TimeSlotProfileBLL
    {
        private readonly TimeSlotProfileDAL dal = new TimeSlotProfileDAL();

        public DataTable GetAllProfiles()
        {
            return dal.GetAllProfiles();
        }

        public LearnSite.Model.TimeSlotProfile GetProfile(int profileId)
        {
            return dal.GetProfile(profileId);
        }

        public int Add(string profileName, int gradeFrom, int gradeTo, int displayOrder)
        {
            return dal.Add(profileName, gradeFrom, gradeTo, displayOrder);
        }

        public int Update(int profileId, string profileName, int gradeFrom, int gradeTo, int displayOrder)
        {
            return dal.Update(profileId, profileName, gradeFrom, gradeTo, displayOrder);
        }

        public int Delete(int profileId)
        {
            return dal.Delete(profileId);
        }

        public int CountSlots(int profileId)
        {
            return dal.CountSlots(profileId);
        }

        public bool ExistsOverlap(int gradeFrom, int gradeTo, int excludeProfileId)
        {
            return dal.ExistsOverlap(gradeFrom, gradeTo, excludeProfileId);
        }

        public int ResolveProfileIdByGrade(int grade)
        {
            return dal.ResolveProfileIdByGrade(grade);
        }

        public int GetDefaultProfileId()
        {
            return dal.GetDefaultProfileId();
        }
    }
}
