using System;
using System.Data;

namespace LearnSite.BLL
{
    /// <summary>
    /// 年级 → 打字文章级别配置
    /// </summary>
    public class TypeGradeLevel
    {
        private readonly LearnSite.DAL.TypeGradeLevel dal = new LearnSite.DAL.TypeGradeLevel();

        public TypeGradeLevel()
        { }

        public DataTable GetAll(int hid)
        {
            return dal.GetAll(hid);
        }

        public string Get(int hid, int grade)
        {
            return dal.Get(hid, grade);
        }

        public void Save(int hid, int grade, string levels)
        {
            dal.Save(hid, grade, levels);
        }
    }
}
