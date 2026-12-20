using System;
using System.Data;
using System.Data.SqlClient;
using LearnSite.DBUtility;

namespace LearnSite.DAL
{
    /// <summary>
    /// 教师 + 年级 → 打字文章级别配置（表 TypeGradeLevel）
    /// 一行 = 一位教师某个年级的配置，TgLevels 存级别号列表，形如 "5,6,13"；
    /// 无行 / 空值 = 默认（本年级上册 + 下册 + 经典短文）；"*" = 全部级别。
    /// </summary>
    public class TypeGradeLevel
    {
        public TypeGradeLevel()
        { }

        /// <summary>
        /// 取某位教师的全部年级配置
        /// </summary>
        public DataTable GetAll(int hid)
        {
            string mysql = "select TgHid,TgGrade,TgLevels from TypeGradeLevel where TgHid=" + hid + " order by TgGrade";
            return DbHelperSQL.Query(mysql).Tables[0];
        }

        /// <summary>
        /// 取某教师某年级的级别串，没有配置时返回空串（由调用方走默认）
        /// </summary>
        public string Get(int hid, int grade)
        {
            string mysql = "select top 1 TgLevels from TypeGradeLevel where TgHid=" + hid + " and TgGrade=" + grade;
            return DbHelperSQL.FindString(mysql);
        }

        /// <summary>
        /// 保存某教师某年级的级别串（有则更新，无则插入）
        /// </summary>
        public void Save(int hid, int grade, string levels)
        {
            if (levels == null) levels = "";
            string exists = "select count(1) from TypeGradeLevel where TgHid=" + hid + " and TgGrade=" + grade;
            string mysql;
            if (DbHelperSQL.Exists(exists))
            {
                mysql = "update TypeGradeLevel set TgLevels=@lv,TgUpdated=getdate() where TgHid=" + hid + " and TgGrade=" + grade;
            }
            else
            {
                mysql = "insert into TypeGradeLevel(TgHid,TgGrade,TgLevels,TgUpdated) values(" + hid + "," + grade + ",@lv,getdate())";
            }
            SqlParameter[] ps = new SqlParameter[] { new SqlParameter("@lv", levels) };
            DbHelperSQL.ExecuteSql(mysql, ps);
        }
    }
}
