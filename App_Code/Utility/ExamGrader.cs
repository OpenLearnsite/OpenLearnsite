using System;
using System.Collections.Generic;
using System.Linq;
using LearnSite.Model;
using Newtonsoft.Json;

namespace LearnSite.DBUtility
{
    /// <summary>
    /// examext 服务端判分器（客观题）。
    /// 覆盖题型：
    ///   1=单选  2=多选  3=判断  4=填空  9=多项填空  10=下拉选择
    /// 判分依据与平台题库 ExamQuestion 的 Options/Answer 存储格式保持一致，
    /// 学生作答由服务端统一比对，前端不再下发/参与答案比对。
    /// </summary>
    public static class ExamGrader
    {
        /// <summary>
        /// 是否为可自动判分的客观题题型。
        /// 5简答 6连线 7分类 8组合 11打分 12/13矩阵 14NPS 不在 v1 自动判分范围。
        /// 15 拖拽题按热区部分给分，同样纳入自动判分。
        /// </summary>
        public static bool IsAutoScoreType(int questionType)
        {
            return questionType == 1 || questionType == 2 || questionType == 3 ||
                   questionType == 4 || questionType == 9 || questionType == 10 ||
                   questionType == 15;
        }

        /// <summary>
        /// 判断学生作答是否正确。
        /// </summary>
        /// <param name="userAnswer">学生作答（多选为 "A,C"；填空/多项填空为 "值1|值2"）</param>
        /// <param name="correctAnswer">题库 Answer 字段（多项填空该字段仅存原文，真实答案在 optionsJson）</param>
        /// <param name="optionsJson">题库 Options 字段 JSON</param>
        /// <param name="questionType">题型编码</param>
        public static bool CheckAnswer(string userAnswer, string correctAnswer, string optionsJson, int questionType)
        {
            switch (questionType)
            {
                case 1:  // 单选
                case 10: // 下拉选择
                    return EqualsTrim(userAnswer, correctAnswer);

                case 2:  // 多选：忽略顺序与空白
                    return CompareMultiSelect(userAnswer, correctAnswer);

                case 3:  // 判断：归一化 T/F（兼容 对/错、1/0、A/B 等历史写法）
                    if (string.IsNullOrEmpty(userAnswer) || string.IsNullOrEmpty(correctAnswer)) return false;
                    return NormalizeJudge(userAnswer) == NormalizeJudge(correctAnswer);

                case 4:  // 填空：Answer 用 "|" 分隔多个空
                    return CompareBlanks(SplitBlanks(userAnswer), SplitBlanks(correctAnswer));

                case 9:  // 多项填空：正确答案在 Options.Blanks[].Answer
                    return CompareBlanks(SplitBlanks(userAnswer), GetMultipleBlankAnswers(optionsJson));

                case 15: // 拖拽题：全部热区匹配正确才算全对（部分得分见 GetScoreRatio）
                    return DragScoreRatio(userAnswer, optionsJson) >= 0.999;

                default:
                    return EqualsTrim(userAnswer, correctAnswer);
            }
        }

        /// <summary>
        /// 计算本题得分比例（0-1）。除拖拽题外，其余客观题仍为全对 1 / 全错 0，
        /// 与历史行为完全一致；拖拽题按热区分值比例给分。
        /// </summary>
        public static double GetScoreRatio(string userAnswer, string correctAnswer, string optionsJson, int questionType)
        {
            if (questionType == 15)
                return DragScoreRatio(userAnswer, optionsJson);
            return CheckAnswer(userAnswer, correctAnswer, optionsJson, questionType) ? 1.0 : 0.0;
        }

        // -----------------------------------------------------------------
        // 内部实现
        // -----------------------------------------------------------------

        private static bool EqualsTrim(string a, string b)
        {
            if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b)) return false;
            return string.Equals(a.Trim(), b.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        private static bool CompareMultiSelect(string userAnswer, string correctAnswer)
        {
            if (string.IsNullOrEmpty(userAnswer) || string.IsNullOrEmpty(correctAnswer)) return false;
            var u = userAnswer.Split(',')
                .Select(x => (x ?? "").Trim().ToUpperInvariant())
                .Where(x => x.Length > 0)
                .OrderBy(x => x, StringComparer.Ordinal)
                .ToArray();
            var c = correctAnswer.Split(',')
                .Select(x => (x ?? "").Trim().ToUpperInvariant())
                .Where(x => x.Length > 0)
                .OrderBy(x => x, StringComparer.Ordinal)
                .ToArray();
            return u.SequenceEqual(c);
        }

        /// <summary>
        /// 归一化判断题答案：统一为 "T" / "F"，无法识别时返回去空白大写的原值。
        /// </summary>
        private static string NormalizeJudge(string s)
        {
            var v = (s ?? "").Trim().ToUpperInvariant();
            switch (v)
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
                    return "T";
                case "F":
                case "FALSE":
                case "N":
                case "NO":
                case "0":
                case "错":
                case "否":
                case "错误":
                case "B":
                    return "F";
                default:
                    return v;
            }
        }

        private static string[] SplitBlanks(string answer)
        {
            if (string.IsNullOrEmpty(answer)) return new string[0];
            return answer.Split('|');
        }

        private static bool CompareBlanks(string[] userFills, string[] correctFills)
        {
            if (correctFills.Length == 0) return false;
            if (userFills.Length != correctFills.Length) return false;
            for (int i = 0; i < correctFills.Length; i++)
            {
                var u = (userFills[i] ?? "").Trim();
                var c = (correctFills[i] ?? "").Trim();
                if (!string.Equals(u, c, StringComparison.OrdinalIgnoreCase))
                    return false;
            }
            return true;
        }

        /// <summary>
        /// 从多项填空的 Options JSON 中取出各空正确答案（Blanks[].Answer）。
        /// </summary>
        private static string[] GetMultipleBlankAnswers(string optionsJson)
        {
            if (string.IsNullOrEmpty(optionsJson)) return new string[0];
            try
            {
                var cfg = JsonConvert.DeserializeObject<MultipleBlankConfig>(optionsJson);
                if (cfg == null || cfg.Blanks == null || cfg.Blanks.Count == 0)
                    return new string[0];
                return cfg.Blanks.Select(b => b == null ? "" : (b.Answer ?? "")).ToArray();
            }
            catch
            {
                return new string[0];
            }
        }

        /// <summary>
        /// 拖拽题得分比例：学生作答 "热区序号:素材下标;热区序号:素材下标"
        /// （热区序号从 1 开始，素材下标对应 Options.Items 的下标，从 0 开始）。
        /// 逐热区比对 Hotspots[i].Answer 与 Items[idx].Value，命中则累加该热区分值，
        /// 最后除以热区总分值。未作答或数据缺失返回 0。
        /// </summary>
        private static double DragScoreRatio(string userAnswer, string optionsJson)
        {
            DragConfig cfg = ParseDrag(optionsJson);
            if (cfg == null || cfg.Hotspots == null || cfg.Hotspots.Count == 0) return 0;
            var items = cfg.Items ?? new List<DragItemConfig>();

            double totalScore = 0;
            foreach (var h in cfg.Hotspots) totalScore += HotspotScore(h);
            if (totalScore <= 0) return 0;

            double got = 0;
            foreach (string pair in (userAnswer ?? "").Split(';'))
            {
                if (string.IsNullOrEmpty(pair)) continue;
                string[] p = pair.Split(':');
                if (p.Length != 2) continue;
                int hidx, iidx;
                if (!int.TryParse(p[0].Trim(), out hidx)) continue;
                if (!int.TryParse(p[1].Trim(), out iidx)) continue;
                if (hidx < 1 || hidx > cfg.Hotspots.Count) continue;
                if (iidx < 0 || iidx >= items.Count) continue;

                DragHotspotConfig hs = cfg.Hotspots[hidx - 1];
                if (hs == null) continue;
                string correct = (hs.Answer ?? "").Trim();
                string chosen = (items[iidx].Value ?? "").Trim();
                if (correct.Length > 0 && string.Equals(correct, chosen, StringComparison.OrdinalIgnoreCase))
                    got += HotspotScore(hs);
            }
            return got / totalScore;
        }

        /// <summary>热区分值归一：未设置或非法分值按 1 计算。</summary>
        private static double HotspotScore(DragHotspotConfig h)
        {
            if (h == null || h.Score <= 0) return 1;
            return h.Score;
        }

        /// <summary>解析拖拽题 Options JSON。</summary>
        private static DragConfig ParseDrag(string optionsJson)
        {
            if (string.IsNullOrEmpty(optionsJson)) return null;
            try { return JsonConvert.DeserializeObject<DragConfig>(optionsJson); }
            catch { return null; }
        }

        /// <summary>
        /// 判断该题是否具备可判分的答案数据（用于前端标记与提交前校验）。
        /// </summary>
        public static bool HasAnswerData(string correctAnswer, string optionsJson, int questionType)
        {
            if (questionType == 9)
                return GetMultipleBlankAnswers(optionsJson).Length > 0;
            if (questionType == 15)
            {
                DragConfig cfg = ParseDrag(optionsJson);
                if (cfg == null || cfg.Hotspots == null || cfg.Hotspots.Count == 0) return false;
                foreach (var h in cfg.Hotspots)
                {
                    if (h != null && !string.IsNullOrEmpty(h.Answer)) return true;
                }
                return false;
            }
            return !string.IsNullOrEmpty(correctAnswer);
        }
    }
}