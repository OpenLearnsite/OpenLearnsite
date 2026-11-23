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

        public DataTable GetAll()
        {
            return dal.GetAll();
        }

        public string Get(int grade)
        {
            return dal.Get(grade);
        }

        public void Save(int grade, string levels)
        {
            dal.Save(grade, levels);
        }
    }
}
