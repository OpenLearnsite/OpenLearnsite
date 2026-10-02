using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Newtonsoft.Json;

namespace LearnSite.DBUtility
{
    /// <summary>
    /// examext 题库试卷（exsource=1）逐题明细分析助手。
    /// 旧版试卷分析以“题号-选项字母”串做比对统计（只有单选/多选），题库试卷题型更多，
    /// 且判分统一在服务端完成，因此这里把题库作答转换为与旧版同构的比对串：
    ///     题号-正确标记(1/0)+选项字母（填空类无选项字母，如 1013-1）
    /// 前端沿用旧版的行/列与人数统计逻辑，判断、填空等题型也能给出正确率与个体对错，
    /// 且对错判定与 stexamsubmit.ashx 的 ExamGrader 完全一致。
    /// </summary>
    public static class ExamBankAnalyzer
    {
        /// <summary>题库题目在分析中所需的字段快照。</summary>
        public class BankQuestion
        {
            public long Id { get; set; }
            public int Type { get; set; }
            public string Options { get; set; }
            public string Answer { get; set; }
            public string Stem { get; set; }
            public string TypeName { get; set; }
            public int Difficulty { get; set; }
        }

        /// <summary>
        /// 按题号（逗号分隔，保持传入顺序）载入题库题目，不存在的题号跳过。
        /// </summary>
        public static List<BankQuestion> LoadQuestions(string idsCsv)
        {
            List<BankQuestion> list = new List<BankQuestion>();
            if (string.IsNullOrEmpty(idsCsv)) { return list; }
            LearnSite.DAL.ExamQuestion dal = new LearnSite.DAL.ExamQuestion();
            foreach (string raw in idsCsv.Split(','))
            {
                long id = 0;
                if (!long.TryParse((raw ?? "").Trim(), out id)) { continue; }
                LearnSite.Model.ExamQuestion q = dal.GetQuestionById(id);
                if (q == null) { continue; }
                list.Add(new BankQuestion
                {
                    Id = q.QuestionId,
                    Type = q.QuestionType,
                    Options = q.Options,
                    Answer = q.Answer,
                    Stem = ExamQuestionRender.StemText(q),
                    TypeName = ExamQuestionRender.TypeName(q.QuestionType),
                    Difficulty = q.Difficulty
                });
            }
            return list;
        }

        /// <summary>按题号建索引，供学生逐题作答转换时查题目。</summary>
        public static Dictionary<long, BankQuestion> ToMap(List<BankQuestion> list)
        {
            Dictionary<long, BankQuestion> map = new Dictionary<long, BankQuestion>();
            if (list == null) { return map; }
            foreach (BankQuestion q in list)
            {
                if (q != null && !map.ContainsKey(q.Id)) { map[q.Id] = q; }
            }
            return map;
        }

        /// <summary>
        /// 取试卷 xztexam.examdata 中的题号列表（形如 1013:2-?|1014:1-?），返回逗号分隔题号。
        /// </summary>
        public static string QuestionIdsCsv(string examdata)
        {
            if (string.IsNullOrEmpty(examdata)) { return ""; }
            StringBuilder sb = new StringBuilder();
            foreach (string quinfo in examdata.Split('|'))
            {
                if (string.IsNullOrEmpty(quinfo)) { continue; }
                string sid = quinfo.Split(':')[0].Trim();
                if (sid.Length > 0) { sb.Append(sid).Append(','); }
            }
            if (sb.Length == 0) { return ""; }
            return sb.ToString(0, sb.Length - 1);
        }

        /// <summary>
        /// 标准化后的“正确答案”比对串：1 + 选项字母。
        /// 前端以“答案格（data-comp）== 学生比对串”判定对错，故两者必须用同一套归一化规则。
        /// </summary>
        public static string CorrectToken(BankQuestion q)
        {
            if (q == null) { return "1"; }
            return "1" + Letters(q.Type, q.Answer, q.Options);
        }

        /// <summary>
        /// 学生逐题作答（xztstscore.examdata，形如 [{"id":"1013","a":"A,C"}]）转换为
        /// “题号-比对串”串（多题以 | 分隔）。无法解析或题目已不存在时跳过；
        /// 返回空串表示该次作答无可用逐题明细。
        /// </summary>
        public static string StudentTokens(string storedAnswerJson, IDictionary<long, BankQuestion> map)
        {
            if (string.IsNullOrEmpty(storedAnswerJson) || map == null || map.Count == 0) { return ""; }
            StringBuilder sb = new StringBuilder();
            foreach (KeyValuePair<string, string> item in ParseAnswers(storedAnswerJson))
            {
                long id = 0;
                if (!long.TryParse((item.Key ?? "").Trim(), out id)) { continue; }
                BankQuestion q = null;
                if (!map.TryGetValue(id, out q) || q == null) { continue; }
                string userAnswer = item.Value ?? "";
                bool ok = ExamGrader.CheckAnswer(userAnswer, q.Answer, q.Options, q.Type);
                sb.Append(id).Append('-').Append(ok ? "1" : "0")
                  .Append(Letters(q.Type, userAnswer, q.Options)).Append('|');
            }
            if (sb.Length == 0) { return ""; }
            return sb.ToString(0, sb.Length - 1);
        }

        /// <summary>
        /// 把作答归一为选项字母串：单选/下拉取字母；多选排序去重；判断 对=A/错=B；填空类无选项字母。
        /// </summary>
        public static string Letters(int questionType, string answer, string optionsJson)
        {
            switch (questionType)
            {
                case 1:
                case 10:
                    return OnlyLetters(answer);
                case 2:
                    if (string.IsNullOrEmpty(answer)) { return ""; }
                    var parts = answer.Split(',')
                        .Select(x => OnlyLetters(x))
                        .Where(x => x.Length > 0)
                        .Distinct()
                        .OrderBy(x => x, StringComparer.Ordinal);
                    return string.Concat(parts);
                case 3:
                    return JudgeLetter(answer);
                default:
                    return "";
            }
        }

        // -----------------------------------------------------------------
        // 内部实现
        // -----------------------------------------------------------------

        /// <summary>判断题对错归一为 A(对)/B(错)，与 ExamGrader.NormalizeJudge 的判定范围保持一致。</summary>
        private static string JudgeLetter(string answer)
        {
            switch ((answer ?? "").Trim().ToUpperInvariant())
            {
                case "T":
                case "TRUE":
                case "Y":
                case "YES":
                case "1":
                case "对":
                case "是":
                case "正确":
                case "A":
                    return "A";
                case "F":
                case "FALSE":
                case "N":
                case "NO":
                case "0":
                case "错":
                case "否":
                case "错误":
                case "B":
                    return "B";
                default:
                    return "";
            }
        }

        private static string OnlyLetters(string s)
        {
            if (string.IsNullOrEmpty(s)) { return ""; }
            StringBuilder sb = new StringBuilder();
            foreach (char c in s.Trim().ToUpperInvariant())
            {
                if (c >= 'A' && c <= 'Z') { sb.Append(c); }
            }
            return sb.ToString();
        }

        /// <summary>
        /// 解析学生作答 JSON；作答数据超出列宽被截断导致 JSON 不完整时，按完整项正则兜底。
        /// </summary>
        private static List<KeyValuePair<string, string>> ParseAnswers(string json)
        {
            List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
            if (string.IsNullOrEmpty(json)) { return list; }
            try
            {
                List<Dictionary<string, string>> arr =
                    JsonConvert.DeserializeObject<List<Dictionary<string, string>>>(json);
                if (arr != null)
                {
                    foreach (Dictionary<string, string> d in arr)
                    {
                        if (d == null) { continue; }
                        string id = d.ContainsKey("id") ? d["id"] : null;
                        if (string.IsNullOrEmpty(id)) { continue; }
                        list.Add(new KeyValuePair<string, string>(id, (d.ContainsKey("a") ? d["a"] : "") ?? ""));
                    }
                }
            }
            catch { list.Clear(); }
            if (list.Count > 0) { return list; }

            foreach (Match m in Regex.Matches(json, "\"id\"\\s*:\\s*\"?(\\d+)\"?\\s*,\\s*\"a\"\\s*:\\s*\"([^\"]*)\""))
            {
                list.Add(new KeyValuePair<string, string>(m.Groups[1].Value, m.Groups[2].Value));
            }
            return list;
        }
    }
}