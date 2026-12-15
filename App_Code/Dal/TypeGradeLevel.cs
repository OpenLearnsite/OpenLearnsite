using System;
using System.Data;
using System.Data.SqlClient;
using LearnSite.DBUtility;

namespace LearnSite.DAL
{
    /// <summary>
    /// 年级 → 打字文章级别配置（表 TypeGradeLevel）
    /// 一行 = 一个年级，TgLevels 存级别号列表，形如 ",5,6,13,"；
    /// 无行 / 空值 = 默认（本年级上册 + 下册 + 经典短文）；"*" = 全部级别。
    /// </summary>
    public class TypeGradeLevel
    {
        public TypeGradeLevel()
        { }

        /// <summary>
        /// 取全部年级配置，供设置页一次读全
        /// </summary>
        public DataTable GetAll()
        {
            string mysql = "select TgGrade,TgLevels from TypeGradeLevel order by TgGrade";
            return DbHelperSQL.Query(mysql).Tables[0];
        }

        /// <summary>
        /// 取某年级的级别串，没有配置时返回空串（由调用方走默认）
        /// </summary>
        public string Get(int grade)
        {
            string mysql = "select top 1 TgLevels from TypeGradeLevel where TgGrade=" + grade;
            return DbHelperSQL.FindString(mysql);
        }

        /// <summary>
        /// 保存某年级的级别串（有则更新，无则插入）
        /// </summary>
        public void Save(int grade, string levels)
        {
            if (levels == null) levels = "";
            string exists = "select count(1) from TypeGradeLevel where TgGrade=" + grade;
            string mysql;
            if (DbHelperSQL.Exists(exists))
            {
                mysql = "update TypeGradeLevel set TgLevels=@lv,TgUpdated=getdate() where TgGrade=" + grade;
            }
            else
            {
                mysql = "insert into TypeGradeLevel(TgGrade,TgLevels,TgUpdated) values(" + grade + ",@lv,getdate())";
            }
            SqlParameter[] ps = new SqlParameter[] { new SqlParameter("@lv", levels) };
            DbHelperSQL.ExecuteSql(mysql, ps);
        }
    }
}
