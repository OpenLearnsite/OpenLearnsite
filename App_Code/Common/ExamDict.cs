using System.Collections.Generic;

namespace LearnSite.Common
{
    /// <summary>
    /// 题库分类字典（年级）
    /// 说明：系统目前没有年级字典表，这里沿用硬编码列表；
    ///       年级编号与 exam/GetGradeList.ashx 保持一致（1-10 对应一年级-十年级）。
    /// </summary>
    public static class ExamDict
    {
        private static readonly Dictionary<int, string> _grades = new Dictionary<int, string>
        {
            { 1, "一年级" }, { 2, "二年级" }, { 3, "三年级" },
            { 4, "四年级" }, { 5, "五年级" }, { 6, "六年级" },
            { 7, "七年级" }, { 8, "八年级" }, { 9, "九年级" },
            { 10, "十年级" }
        };

        /// <summary>年级字典（编号 -> 名称）</summary>
        public static Dictionary<int, string> Grades { get { return _grades; } }

        public static string GetGradeName(int? gradeId)
        {
            string name;
            return gradeId.HasValue && _grades.TryGetValue(gradeId.Value, out name) ? name : "";
        }
    }
}