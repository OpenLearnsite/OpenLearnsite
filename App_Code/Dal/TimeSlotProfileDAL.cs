using System;
using System.Data;
using System.Data.SqlClient;
using LearnSite.DBUtility;

namespace LearnSite.DAL
{
    /// <summary>
    /// 作息表档案（学段）数据访问层
    /// </summary>
    public class TimeSlotProfileDAL
    {
        public DataTable GetAllProfiles()
        {
            string sql = @"SELECT p.ProfileID, p.ProfileName, p.GradeFrom, p.GradeTo, p.DisplayOrder,
                                  (SELECT COUNT(1) FROM TimeSlots t WHERE t.ProfileID=p.ProfileID) AS SlotCount
                           FROM TimeSlotProfiles p
                           ORDER BY p.DisplayOrder, p.ProfileID";
            return DbHelperSQL.Query(sql).Tables[0];
        }

        public LearnSite.Model.TimeSlotProfile GetProfile(int profileId)
        {
            string sql = "SELECT ProfileID, ProfileName, GradeFrom, GradeTo, DisplayOrder FROM TimeSlotProfiles WHERE ProfileID=@ProfileID";
            SqlParameter[] parameters = { new SqlParameter("@ProfileID", SqlDbType.Int) };
            parameters[0].Value = profileId;

            DataSet ds = DbHelperSQL.Query(sql, parameters);
            if (ds.Tables[0].Rows.Count == 0)
                return null;

            DataRow row = ds.Tables[0].Rows[0];
            LearnSite.Model.TimeSlotProfile model = new LearnSite.Model.TimeSlotProfile();
            model.ProfileID = Convert.ToInt32(row["ProfileID"]);
            model.ProfileName = row["ProfileName"].ToString();
            model.GradeFrom = Convert.ToInt32(row["GradeFrom"]);
            model.GradeTo = Convert.ToInt32(row["GradeTo"]);
            model.DisplayOrder = Convert.ToInt32(row["DisplayOrder"]);
            return model;
        }

        public int Add(string profileName, int gradeFrom, int gradeTo, int displayOrder)
        {
            string sql = "INSERT INTO TimeSlotProfiles (ProfileName, GradeFrom, GradeTo, DisplayOrder) VALUES (@ProfileName, @GradeFrom, @GradeTo, @DisplayOrder)";
            SqlParameter[] parameters = {
                new SqlParameter("@ProfileName", SqlDbType.NVarChar, 50),
                new SqlParameter("@GradeFrom", SqlDbType.Int),
                new SqlParameter("@GradeTo", SqlDbType.Int),
                new SqlParameter("@DisplayOrder", SqlDbType.Int)
            };
            parameters[0].Value = profileName;
            parameters[1].Value = gradeFrom;
            parameters[2].Value = gradeTo;
            parameters[3].Value = displayOrder;
            return DbHelperSQL.ExecuteSql(sql, parameters);
        }

        public int Update(int profileId, string profileName, int gradeFrom, int gradeTo, int displayOrder)
        {
            string sql = "UPDATE TimeSlotProfiles SET ProfileName=@ProfileName, GradeFrom=@GradeFrom, GradeTo=@GradeTo, DisplayOrder=@DisplayOrder WHERE ProfileID=@ProfileID";
            SqlParameter[] parameters = {
                new SqlParameter("@ProfileName", SqlDbType.NVarChar, 50),
                new SqlParameter("@GradeFrom", SqlDbType.Int),
                new SqlParameter("@GradeTo", SqlDbType.Int),
                new SqlParameter("@DisplayOrder", SqlDbType.Int),
                new SqlParameter("@ProfileID", SqlDbType.Int)
            };
            parameters[0].Value = profileName;
            parameters[1].Value = gradeFrom;
            parameters[2].Value = gradeTo;
            parameters[3].Value = displayOrder;
            parameters[4].Value = profileId;
            return DbHelperSQL.ExecuteSql(sql, parameters);
        }

        public int Delete(int profileId)
        {
            string sql = "DELETE FROM TimeSlotProfiles WHERE ProfileID=@ProfileID";
            SqlParameter[] parameters = { new SqlParameter("@ProfileID", SqlDbType.Int) };
            parameters[0].Value = profileId;
            return DbHelperSQL.ExecuteSql(sql, parameters);
        }

        /// <summary>
        /// 该档案下是否已有节次数据
        /// </summary>
        public int CountSlots(int profileId)
        {
            string sql = "SELECT COUNT(1) FROM TimeSlots WHERE ProfileID=@ProfileID";
            SqlParameter[] parameters = { new SqlParameter("@ProfileID", SqlDbType.Int) };
            parameters[0].Value = profileId;
            object obj = DbHelperSQL.GetSingle(sql, parameters);
            return obj == null ? 0 : Convert.ToInt32(obj);
        }

        /// <summary>
        /// 是否存在与给定年级区间重叠的其他档案
        /// </summary>
        public bool ExistsOverlap(int gradeFrom, int gradeTo, int excludeProfileId)
        {
            string sql = "SELECT COUNT(1) FROM TimeSlotProfiles WHERE GradeFrom<=@GradeTo AND GradeTo>=@GradeFrom AND ProfileID<>@ProfileID";
            SqlParameter[] parameters = {
                new SqlParameter("@GradeFrom", SqlDbType.Int),
                new SqlParameter("@GradeTo", SqlDbType.Int),
                new SqlParameter("@ProfileID", SqlDbType.Int)
            };
            parameters[0].Value = gradeFrom;
            parameters[1].Value = gradeTo;
            parameters[2].Value = excludeProfileId;
            object obj = DbHelperSQL.GetSingle(sql, parameters);
            return obj != null && Convert.ToInt32(obj) > 0;
        }

        /// <summary>
        /// 按年级解析作息档案：命中区间最窄者，其次按 DisplayOrder；无命中的年级回退第一个档案
        /// </summary>
        public int ResolveProfileIdByGrade(int grade)
        {
            string sql = @"SELECT TOP 1 ProfileID FROM TimeSlotProfiles
                           WHERE GradeFrom<=@Grade AND GradeTo>=@Grade
                           ORDER BY (GradeTo-GradeFrom) ASC, DisplayOrder ASC, ProfileID ASC";
            SqlParameter[] parameters = { new SqlParameter("@Grade", SqlDbType.Int) };
            parameters[0].Value = grade;
            object obj = DbHelperSQL.GetSingle(sql, parameters);
            if (obj != null && obj != DBNull.Value)
                return Convert.ToInt32(obj);

            // 兜底：默认第一个档案
            object fallback = DbHelperSQL.GetSingle("SELECT TOP 1 ProfileID FROM TimeSlotProfiles ORDER BY DisplayOrder, ProfileID");
            return (fallback == null || fallback == DBNull.Value) ? 0 : Convert.ToInt32(fallback);
        }

        /// <summary>
        /// 获取默认档案 ID（第一个档案）
        /// </summary>
        public int GetDefaultProfileId()
        {
            object fallback = DbHelperSQL.GetSingle("SELECT TOP 1 ProfileID FROM TimeSlotProfiles ORDER BY DisplayOrder, ProfileID");
            return (fallback == null || fallback == DBNull.Value) ? 0 : Convert.ToInt32(fallback);
        }
    }
}
