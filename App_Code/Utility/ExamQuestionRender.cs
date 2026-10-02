using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using LearnSite.Model;
using Newtonsoft.Json;

namespace LearnSite.DBUtility
{
    /// <summary>
    /// examext 题库题目（ExamQuestion）展示助手。
    /// 仅负责“教师端预览/组卷”所需的题型名称、难度名称与题目 HTML 片段渲染，
    /// 与判分器 ExamGrader 分离，避免影响学生端取题（学生端必须去答案）。
    /// </summary>
    public static class ExamQuestionRender
    {
        /// <summary>
        /// 题型名称。
        /// </summary>
        public static string TypeName(int questionType)
        {
            switch (questionType)
            {
                case 1: return "单选";
                case 2: return "多选";
                case 3: return "判断";
                case 4: return "填空";
                case 5: return "简答";
                case 6: return "连线";
                case 7: return "分类";
                case 8: return "组合";
                case 9: return "多项填空";
                case 10: return "下拉选择";
                case 11: return "打分";
                case 12: return "矩阵单选";
                case 13: return "矩阵多选";
                case 14: return "NPS评分";
                case 15: return "拖拽题";
                default: return "客观题";
            }
        }

        /// <summary>
        /// 取题干文本：优先 QuestionContent（可能含富文本），为空时退回 QuestionText。
        /// </summary>
        public static string StemText(Model.ExamQuestion q)
        {
            if (q == null) return "";
            if (!string.IsNullOrEmpty(q.QuestionContent)) return q.QuestionContent;
            return q.QuestionText ?? "";
        }

        /// <summary>
        /// 解析选项 JSON（单选/多选/下拉）。
        /// </summary>
        public static List<QuestionOption> ParseOptions(string optionsJson)
        {
            if (string.IsNullOrEmpty(optionsJson)) return new List<QuestionOption>();
            try
            {
                var list = JsonConvert.DeserializeObject<List<QuestionOption>>(optionsJson);
                return list ?? new List<QuestionOption>();
            }
            catch
            {
                return new List<QuestionOption>();
            }
        }

        /// <summary>
        /// 解析多项填空配置。
        /// </summary>
        public static MultipleBlankConfig ParseMultipleBlank(string optionsJson)
        {
            if (string.IsNullOrEmpty(optionsJson)) return null;
            try { return JsonConvert.DeserializeObject<MultipleBlankConfig>(optionsJson); }
            catch { return null; }
        }

        /// <summary>
        /// 解析拖拽题配置（题库题型 15）。
        /// </summary>
        public static DragConfig ParseDrag(string optionsJson)
        {
            if (string.IsNullOrEmpty(optionsJson)) return null;
            try { return JsonConvert.DeserializeObject<DragConfig>(optionsJson); }
            catch { return null; }
        }

        /// <summary>
        /// 生成“去答案”的选项 JSON（学生端专用）：
        /// 剥离选择题选项的 IsCorrect 与多项填空 Blanks[].Answer，仅保留渲染所需字段。
        /// 非选项型题型返回 "[]"。
        /// </summary>
        public static string StudentOptionsJson(int questionType, string optionsJson)
        {
            if (questionType == 9)
            {
                var cfg = ParseMultipleBlank(optionsJson);
                var arr = new List<object>();
                if (cfg != null && cfg.Blanks != null)
                {
                    foreach (var b in cfg.Blanks)
                    {
                        if (b == null) continue;
                        arr.Add(new { Label = b.Label ?? "", Placeholder = b.Placeholder ?? "", Required = b.Required });
                    }
                }
                return JsonConvert.SerializeObject(new { Blanks = arr });
            }
            if (questionType == 1 || questionType == 2 || questionType == 10)
            {
                var opts = ParseOptions(optionsJson);
                var arr = new List<object>();
                foreach (var o in opts)
                {
                    if (o == null) continue;
                    arr.Add(new { Label = o.Label ?? "", Content = o.Content ?? "", Image = o.Image ?? "" });
                }
                return JsonConvert.SerializeObject(arr);
            }
            if (questionType == 15)
            {
                // 拖拽题：剥离 Hotspots[].Answer，绝不把正确答案下发给学生
                var cfg = ParseDrag(optionsJson);
                var items = new List<object>();
                if (cfg != null && cfg.Items != null)
                {
                    foreach (var it in cfg.Items)
                    {
                        if (it == null) continue;
                        items.Add(new { Type = it.Type ?? "text", Value = it.Value ?? "" });
                    }
                }
                var spots = new List<object>();
                if (cfg != null && cfg.Hotspots != null)
                {
                    foreach (var h in cfg.Hotspots)
                    {
                        if (h == null) continue;
                        spots.Add(new { X = h.X, Y = h.Y, W = h.W, H = h.H, Score = h.Score });
                    }
                }
                return JsonConvert.SerializeObject(new
                {
                    TargetImage = cfg == null ? "" : (cfg.TargetImage ?? ""),
                    RandomOrder = cfg == null ? true : cfg.RandomOrder,
                    // 教师端设置的背景图显示比例（null = 作答端按适应宽度自适应）
                    TargetScale = cfg == null ? (double?)null : cfg.TargetScale,
                    Items = items,
                    Hotspots = spots
                });
            }
            return "[]";
        }

        /// <summary>
        /// 该题的空格数量（用于学生端生成填空输入框）。
        /// 4填空按 Answer 的 '|' 分空；9多项填空按 Blanks 数量。
        /// </summary>
        public static int BlankCount(int questionType, string optionsJson, string answer)
        {
            if (questionType == 9)
            {
                var cfg = ParseMultipleBlank(optionsJson);
                if (cfg != null && cfg.Blanks != null && cfg.Blanks.Count > 0) return cfg.Blanks.Count;
                return 1;
            }
            if (questionType == 4)
            {
                if (string.IsNullOrEmpty(answer)) return 1;
                return answer.Split('|').Length;
            }
            return 0;
        }

        /// <summary>
        /// 渲染教师端题目预览 HTML 片段（不含外层 div id 容器）。
        /// 与 examext 原选择题预览风格保持一致（p + hr）。
        /// </summary>
        /// <param name="questionType">题型编码</param>
        /// <param name="stem">题干</param>
        /// <param name="optionsJson">Options 字段 JSON</param>
        /// <param name="answer">Answer 字段</param>
        /// <param name="showAnswer">是否显示正确答案（教师端 true）</param>
        public static string RenderPreviewHtml(int questionType, string stem, string optionsJson, string answer, bool showAnswer)
        {
            var sb = new StringBuilder();
            sb.Append("<p>【").Append(TypeName(questionType)).Append("】").Append(stem ?? "").Append("</p><hr>");

            switch (questionType)
            {
                case 1:
                case 2:
                case 10:
                    {
                        var opts = ParseOptions(optionsJson);
                        foreach (var o in opts)
                        {
                            if (o == null) continue;
                            sb.Append("<p>").Append(o.Label ?? "").Append("： ").Append(o.Content ?? "").Append("</p>");
                        }
                        if (opts.Count == 0) sb.Append("<p>(无选项数据)</p>");
                        break;
                    }
                case 3:
                    {
                        sb.Append("<p>A： 对</p><p>B： 错</p>");
                        break;
                    }
                case 4:
                    {
                        int blanks = BlankCount(4, optionsJson, answer);
                        for (int i = 1; i <= blanks; i++)
                            sb.Append("<p>").Append("空").Append(i).Append("： ______</p>");
                        break;
                    }
                case 9:
                    {
                        var cfg = ParseMultipleBlank(optionsJson);
                        if (cfg != null && cfg.Blanks != null && cfg.Blanks.Count > 0)
                        {
                            foreach (var b in cfg.Blanks)
                            {
                                if (b == null) continue;
                                string label = string.IsNullOrEmpty(b.Label) ? "空" : b.Label;
                                string ph = string.IsNullOrEmpty(b.Placeholder) ? "______" : b.Placeholder;
                                sb.Append("<p>").Append(label).Append("： ").Append(ph).Append("</p>");
                            }
                        }
                        else sb.Append("<p>(无填空配置数据)</p>");
                        break;
                    }
                case 15:
                    {
                        var cfg = ParseDrag(optionsJson);
                        if (cfg == null)
                        {
                            sb.Append("<p>(无拖拽配置数据)</p>");
                            break;
                        }
                        if (!string.IsNullOrEmpty(cfg.TargetImage))
                            sb.Append("<p><img src=\"").Append(ResolveImageSrc(cfg.TargetImage))
                              .Append("\" style=\"max-width:100%;border-radius:8px;\" /></p>");
                        else
                            sb.Append("<p>(未设置背景图)</p>");
                        int itemCount = cfg.Items == null ? 0 : cfg.Items.Count;
                        int spotCount = cfg.Hotspots == null ? 0 : cfg.Hotspots.Count;
                        sb.Append("<p>可拖拽素材 ").Append(itemCount).Append(" 个，热区 ").Append(spotCount).Append(" 个</p>");
                        break;
                    }
                default:
                    {
                        sb.Append("<p>").Append("该题型暂未提供组卷预览。").Append("</p>");
                        break;
                    }
            }

            if (showAnswer)
            {
                sb.Append("<hr>答案：").Append(CorrectAnswerText(questionType, optionsJson, answer));
            }
            return sb.ToString();
        }

        /// <summary>
        /// 归一化展示“正确答案”文本（多项填空的答案在 Options.Blanks[].Answer）。
        /// </summary>
        public static string CorrectAnswerText(int questionType, string optionsJson, string answer)
        {
            if (questionType == 15)
            {
                var cfg = ParseDrag(optionsJson);
                if (cfg == null || cfg.Hotspots == null || cfg.Hotspots.Count == 0) return answer ?? "";
                var parts = new List<string>();
                for (int i = 0; i < cfg.Hotspots.Count; i++)
                {
                    DragHotspotConfig h = cfg.Hotspots[i];
                    string val = (h == null || string.IsNullOrEmpty(h.Answer)) ? "（未设置）" : h.Answer;
                    parts.Add("热区" + (i + 1) + "：" + val);
                }
                return string.Join("；", parts.ToArray());
            }
            if (questionType == 9)
            {
                var cfg = ParseMultipleBlank(optionsJson);
                if (cfg != null && cfg.Blanks != null && cfg.Blanks.Count > 0)
                    return string.Join("|", cfg.Blanks.Select(b => b == null ? "" : (b.Answer ?? "")).ToArray());
            }
            if (questionType == 3)
            {
                // 判断题答案归一为 对/错 展示
                var v = (answer ?? "").Trim().ToUpperInvariant();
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
                        return "对";
                    case "F":
                    case "FALSE":
                    case "N":
                    case "NO":
                    case "0":
                    case "错":
                    case "否":
                    case "错误":
                    case "B":
                        return "错";
                    default:
                        return answer ?? "";
                }
            }
            return answer ?? "";
        }

        /// <summary>
        /// 归一化图片地址：已是绝对地址或 /webform/uploads/ 前缀时原样返回，
        /// 否则补上 /webform/uploads/ 前缀（拖拽题配置里只存文件名）。
        /// </summary>
        private static string ResolveImageSrc(string imageValue)
        {
            if (string.IsNullOrEmpty(imageValue)) return "";
            if (imageValue.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                imageValue.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                return imageValue;
            if (imageValue.StartsWith("/webform/uploads/", StringComparison.OrdinalIgnoreCase))
                return imageValue;
            return "/webform/uploads/" + imageValue;
        }
    }
}