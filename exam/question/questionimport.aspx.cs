using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using LearnSite.Model;

public partial class exam_question_questionimport : System.Web.UI.Page
{
    protected TeaCook tcook = new TeaCook();
    protected int BankId { get; set; }

    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        if (!tcook.IsExist())
        {
            Response.Redirect("~/index.aspx");
            return;
        }

        int bankId;
        if (!int.TryParse(Request.QueryString["bankId"], out bankId) || bankId <= 0)
        {
            Response.Redirect("banklist.aspx");
            return;
        }

        BankId = bankId;

        if (!IsPostBack)
        {
            LoadBankInfo();
        }
    }

    private void LoadBankInfo()
    {
        var bankBll = new LearnSite.BLL.ExamQuestionBank();
        var bank = bankBll.GetBankById(BankId);
        if (bank != null)
        {
            ltlBankName.Text = bank.BankName + " - 批量导入题目";
            Page.Title = bank.BankName + " - 批量导入题目";
        }
    }

    protected void btnImport_Click(object sender, EventArgs e)
    {
        string content = txtContent.Text.Trim();
        if (string.IsNullOrEmpty(content))
        {
            ShowError("请输入题目内容");
            return;
        }

        // 页面上传得到的只是 img001 之类的临时代码，真实文件名只存在浏览器里；
        // 先按前端提交的映射还原成 uploads 下的真实相对路径，再走后续解析
        content = ResolveUploadedImageCodes(content, hfImageMap.Value);

        var lines = content.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);
        var questions = new List<ExamQuestion>();
        var errors = new List<string>();

        int lineNumber = 0;
        int dataLineCount = 0;
        foreach (var line in lines)
        {
            lineNumber++;
            string trimmedLine = line.Trim();
            if (string.IsNullOrEmpty(trimmedLine)) continue;
            // 以 # 开头的是说明性注释行（批量导出的文件头部会写入题库名、图片清单等），直接跳过
            if (trimmedLine.StartsWith("#")) continue;

            dataLineCount++;
            try
            {
                var question = ParseQuestion(trimmedLine, lineNumber);
                if (question != null)
                {
                    questions.Add(question);
                }
            }
            catch (Exception ex)
            {
                errors.Add(string.Format("第{0}行: {1}", lineNumber, ex.Message));
            }
        }

        if (questions.Count == 0)
        {
            ShowError("没有有效的题目可导入");
            if (errors.Count > 0)
            {
                ShowErrorDetails(errors);
            }
            return;
        }

        // 执行导入
        var questionBll = new LearnSite.BLL.ExamQuestion();
        int successCount = questionBll.ImportQuestions(BankId, questions, tcook.Hid.ToString());

        int failedCount = questions.Count - successCount + errors.Count;

        // 显示结果
        pnlImport.Visible = false;
        pnlResult.Visible = true;

        ltlTotal.Text = dataLineCount.ToString();
        ltlSuccess.Text = successCount.ToString();
        ltlFailed.Text = failedCount.ToString();

        if (successCount > 0 && failedCount == 0)
        {
            resultBox.Attributes["class"] = "result-box result-success";
            ltlResult.Text = "导入成功！";
        }
        else if (successCount > 0)
        {
            resultBox.Attributes["class"] = "result-box result-warning";
            ltlResult.Text = "部分导入成功，请检查错误详情。";
        }
        else
        {
            resultBox.Attributes["class"] = "result-box result-error";
            ltlResult.Text = "导入失败，请检查题目格式。";
        }

        if (errors.Count > 0)
        {
            ShowErrorDetails(errors);
        }
    }

    private ExamQuestion ParseQuestion(string line, int lineNumber)
    {
        var parts = line.Split('|');
        if (parts.Length < 4)
        {
            throw new Exception("格式错误，至少需要题型、题目内容、选项、答案四个字段");
        }

        // 本行固定 8 个字段，字段内容里再出现竖线会挤占后面的字段
        //（如填空题两个空的答案写成“短|通信”，会把“通信”当成解析），故直接报错而不是导入出错误题目
        if (parts.Length > 8)
        {
            throw new Exception("字段过多（应为8个），字段内容中不能使用竖线 |；多个空请用 @@ 分隔，同一空的多个答案请用 ## 分隔，如 3##三@@5");
        }

        int questionType;
        if (!int.TryParse(parts[0].Trim(), out questionType) || questionType < 1 || questionType > 15)
        {
            throw new Exception("题型必须是1-15之间的数字");
        }

        string questionContent = parts[1].Trim();
        if (string.IsNullOrEmpty(questionContent))
        {
            throw new Exception("题目内容不能为空");
        }

        string options = parts.Length > 2 ? parts[2].Trim() : "";
        string answer = parts.Length > 3 ? parts[3].Trim() : "";
        string analysis = parts.Length > 4 ? parts[4].Trim() : "";

        // 填空题、多项填空：多个空在导入文本中用 @@ 分隔（竖线 | 已用作字段分隔符），
        // 填空题同一空内多个答案用 ## 分隔；入库统一转成 |，与题库存储格式及服务端判分（ExamGrader）保持一致
        if (questionType == 4)
        {
            answer = NormalizeImportedFillBlankAnswer(answer);
        }
        else if (questionType == 9)
        {
            answer = answer.Replace("@@", "|");
        }
        
        decimal score = 2;
        if (parts.Length > 5 && !string.IsNullOrEmpty(parts[5].Trim()))
        {
            if (!decimal.TryParse(parts[5].Trim(), out score) || score <= 0)
            {
                score = 2;
            }
        }

        int difficulty = 1;
        if (parts.Length > 6 && !string.IsNullOrEmpty(parts[6].Trim()))
        {
            if (!int.TryParse(parts[6].Trim(), out difficulty) || difficulty < 1 || difficulty > 3)
            {
                difficulty = 1;
            }
        }

        string knowledgePoint = parts.Length > 7 ? parts[7].Trim() : "";

        // 验证必填项
        if (questionType <= 3 && string.IsNullOrEmpty(answer))
        {
            throw new Exception("选择题、判断题的答案不能为空");
        }
        
        // 填空题和多项填空题的答案验证
        if ((questionType == 4 || questionType == 9) && string.IsNullOrEmpty(answer))
        {
            throw new Exception("填空题的答案不能为空");
        }

        // 转换选项格式
        string optionsJson = ConvertOptionsToJson(options, questionType, answer);

        // 拖拽题：真实答案在 Options.Hotspots 里，Answer 只存热区数量摘要（供 HasAnswerData 判定）
        if (questionType == 15)
        {
            var dragCfg = Newtonsoft.Json.JsonConvert.DeserializeObject<LearnSite.Model.DragConfig>(optionsJson);
            if (dragCfg != null && dragCfg.Hotspots != null)
            {
                answer = dragCfg.Hotspots.Count.ToString();
            }
        }

        var question = new ExamQuestion
        {
            BankId = BankId,
            QuestionType = questionType,
            QuestionContent = questionContent,
            QuestionText = StripHtml(questionContent),
            Options = optionsJson,
            Answer = answer,
            Analysis = analysis,
            Score = score,
            Difficulty = difficulty,
            KnowledgePoint = knowledgePoint,
            CreateBy = tcook.Hid.ToString()
        };

        return question;
    }

    /// <summary>
    /// 解析并规范化导入的填空题答案：导入文本用 @@ 分隔不同空、## 分隔同一空的多个答案；
    /// 入库格式为 | 分隔不同空、## 分隔同一空多个答案。
    /// 规则：每空至少1个答案、最多10个、同一空内不能重复（忽略大小写和首尾空格），不同空之间允许相同。
    /// </summary>
    private string NormalizeImportedFillBlankAnswer(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            throw new Exception("填空题的答案不能为空");
        }

        string[] blanks = raw.Split(new[] { "@@" }, StringSplitOptions.None);
        var normalizedBlanks = new List<string>();
        for (int i = 0; i < blanks.Length; i++)
        {
            string[] answers = blanks[i].Split(new[] { "##" }, StringSplitOptions.None);
            if (answers.Length > 10)
            {
                throw new Exception(string.Format("填空题第{0}空最多允许填写10个答案", i + 1));
            }

            var trimmedAnswers = new List<string>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string answer in answers)
            {
                string trimmed = answer.Trim();
                if (string.IsNullOrEmpty(trimmed))
                {
                    throw new Exception(string.Format("填空题第{0}空至少需要填写1个答案，且不能包含空答案", i + 1));
                }
                if (!seen.Add(trimmed))
                {
                    throw new Exception(string.Format("填空题第{0}空的答案「{1}」重复了", i + 1, trimmed));
                }
                trimmedAnswers.Add(trimmed);
            }
            normalizedBlanks.Add(string.Join("##", trimmedAnswers.ToArray()));
        }

        return string.Join("|", normalizedBlanks.ToArray());
    }

    private string ConvertOptionsToJson(string options, int questionType, string answer)
    {
        // 多项填空：正确答案存于 Blanks[].Answer（判分读取此处），选项只作每空占位提示，可省略
        if (questionType == 9)
        {
            return BuildMultipleBlankJson(options, answer);
        }

        // 拖拽题：选项=背景图/随机顺序/素材，答案=各热区坐标与分值
        if (questionType == 15)
        {
            return BuildDragJson(options, answer);
        }

        if (string.IsNullOrEmpty(options))
        {
            return "";
        }

        if (questionType == 11)
        {
            var scoreConfig = new LearnSite.Model.ScoreConfig();
            var parts = options.Split(new[] { "##" }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 2)
            {
                int min, max;
                if (int.TryParse(parts[0].Trim(), out min)) scoreConfig.Min = min;
                if (int.TryParse(parts[parts.Length - 1].Trim(), out max)) scoreConfig.Max = max;
            }
            return Newtonsoft.Json.JsonConvert.SerializeObject(scoreConfig);
        }

        if (questionType == 14)
        {
            var npsConfig = new LearnSite.Model.NpsConfig();
            return Newtonsoft.Json.JsonConvert.SerializeObject(npsConfig);
        }

        if (questionType == 12 || questionType == 13)
        {
            var matrixConfig = new LearnSite.Model.MatrixConfig();
            var parts = options.Split(new[] { "##" }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 2)
            {
                matrixConfig.Rows = parts[0].Split(',').Select(x => x.Trim()).ToList();
                matrixConfig.Cols = parts[1].Split(',').Select(x => x.Trim()).ToList();
                matrixConfig.AllowMultiple = (questionType == 13);
            }
            return Newtonsoft.Json.JsonConvert.SerializeObject(matrixConfig);
        }

        var optionList = new List<QuestionOption>();
        var optParts = options.Split(new[] { "##" }, StringSplitOptions.RemoveEmptyEntries);

        for (int i = 0; i < optParts.Length; i++)
        {
            string opt = optParts[i].Trim();
            string label = ((char)('A' + i)).ToString();
            string content = opt;
            string image = null;

            if (opt.Length > 2 && (opt[1] == '.' || opt[1] == '、' || opt[1] == ':'))
            {
                label = opt[0].ToString().ToUpper();
                content = opt.Substring(2).Trim();
            }

            var imageMatch = System.Text.RegularExpressions.Regex.Match(content, @"\{img:([^}]+)\}");
            if (imageMatch.Success)
            {
                string imageCode = imageMatch.Groups[1].Value;
                image = imageCode;
                content = content.Replace(imageMatch.Value, "").Trim();
            }

            optionList.Add(new QuestionOption
            {
                Label = label,
                Content = content,
                Image = image,
                IsCorrect = false
            });
        }

        return Newtonsoft.Json.JsonConvert.SerializeObject(optionList);
    }

    /// <summary>
    /// 组装多项填空的选项 JSON：每空一个 BlankItem，答案取自答案字段（已按 | 分空）。
    /// 选项字段可选，用 ## 分隔各空占位提示，缺省时空数由答案个数决定。
    /// </summary>
    private string BuildMultipleBlankJson(string options, string answer)
    {
        var blankConfig = new LearnSite.Model.MultipleBlankConfig
        {
            Blanks = new List<LearnSite.Model.BlankItem>()
        };
        var placeholders = string.IsNullOrEmpty(options)
            ? new string[0]
            : options.Split(new[] { "##" }, StringSplitOptions.RemoveEmptyEntries);
        var answers = string.IsNullOrEmpty(answer) ? new string[0] : answer.Split('|');
        int blankCount = Math.Max(placeholders.Length, answers.Length);
        for (int i = 0; i < blankCount; i++)
        {
            blankConfig.Blanks.Add(new LearnSite.Model.BlankItem
            {
                Label = "空" + (i + 1),
                Placeholder = i < placeholders.Length ? placeholders[i].Trim() : "",
                Answer = i < answers.Length ? answers[i].Trim() : ""
            });
        }
        return Newtonsoft.Json.JsonConvert.SerializeObject(blankConfig);
    }

    /// <summary>
    /// 组装拖拽题的选项 JSON（DragConfig）。
    /// 选项字段：背景图 ## 随机顺序 ## 素材…，各段用 ## 分隔
    ///   - 第1段 背景图：{img:文件名}
    ///   - 第2段 随机顺序：R=1 打乱 / R=0 不打乱（省略按打乱），可附 S=0.6 指定背景图显示比例（0.1~3，省略 = 适应宽度）
    ///   - 第3段起 素材：I:{img:文件名} 为图片素材，T:文字 为文字素材（不带前缀按文字处理）
    /// 答案字段：各热区用 ## 分隔，每个热区为 X,Y,W,H,分值,答案
    ///   - 图片素材的答案写 {img:文件名}；文字素材的答案直接写文字
    /// 说明：字段里的竖线 | 会被导出替换成全角｜；素材文字、文字答案里原本就有的 ## 会换成全角＃＃，导入时自动还原。
    /// </summary>
    private string BuildDragJson(string options, string answer)
    {
        var cfg = new LearnSite.Model.DragConfig
        {
            RandomOrder = true,
            Items = new List<LearnSite.Model.DragItemConfig>(),
            Hotspots = new List<LearnSite.Model.DragHotspotConfig>()
        };

        // SplitOptions.None：保留空段，便于按固定位置读取背景图与随机顺序
        var optParts = string.IsNullOrEmpty(options)
            ? new string[0]
            : options.Split(new[] { "##" }, StringSplitOptions.None);

        if (optParts.Length > 0) { cfg.TargetImage = NormalizeImageRef(optParts[0]); }
        if (optParts.Length > 1)
        {
            // 第2段可写多项，逗号/分号分隔：R=1 打乱、R=0 不打乱，S=0.6 表示背景图显示比例（省略 = 适应宽度）
            foreach (string tok in optParts[1].Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string t = tok.Trim();
                if (t.Length == 0) { continue; }

                if (t.StartsWith("R", StringComparison.OrdinalIgnoreCase))
                {
                    cfg.RandomOrder = !(t.Substring(1).TrimStart('=', ':') == "0");
                }
                else if (t.StartsWith("S", StringComparison.OrdinalIgnoreCase))
                {
                    double scale;
                    if (TryParseDouble(t.Substring(1).TrimStart('=', ':'), out scale) && scale > 0)
                    {
                        // 与编辑端工具条一致的取值范围，保留两位小数
                        cfg.TargetScale = Math.Round(Math.Min(3, Math.Max(0.1, scale)), 2);
                    }
                }
                else
                {
                    // 兼容旧格式：第2段直接写 0 / 1
                    cfg.RandomOrder = !(t == "0");
                }
            }
        }
        for (int i = 2; i < optParts.Length; i++)
        {
            string seg = optParts[i].Trim();
            if (seg.Length == 0) { continue; }
            if (seg.StartsWith("I:", StringComparison.OrdinalIgnoreCase))
            {
                string img = NormalizeImageRef(seg.Substring(2));
                if (img.Length > 0) { cfg.Items.Add(new LearnSite.Model.DragItemConfig { Type = "image", Value = img }); }
            }
            else if (seg.StartsWith("T:", StringComparison.OrdinalIgnoreCase))
            {
                cfg.Items.Add(new LearnSite.Model.DragItemConfig { Type = "text", Value = UnescapeSubsep(seg.Substring(2)) });
            }
            else
            {
                cfg.Items.Add(new LearnSite.Model.DragItemConfig { Type = "text", Value = UnescapeSubsep(seg) });
            }
        }

        if (string.IsNullOrEmpty(cfg.TargetImage))
        {
            throw new Exception("拖拽题必须提供背景图：选项字段第1段写 {img:文件名}，如 {img:map.png}##R=1##I:{img:a.png}##T:文字");
        }
        if (cfg.Items.Count == 0)
        {
            throw new Exception("拖拽题必须至少提供一个素材：选项字段第3段起用 I:{img:文件名} 或 T:文字");
        }

        var ansParts = string.IsNullOrEmpty(answer)
            ? new string[0]
            : answer.Split(new[] { "##" }, StringSplitOptions.RemoveEmptyEntries);
        if (ansParts.Length == 0)
        {
            throw new Exception("拖拽题的答案不能为空：格式 X,Y,W,H,分值,答案，多个热区用 ## 分隔");
        }

        bool hasAnswer = false;
        foreach (string seg in ansParts)
        {
            string[] f = seg.Split(',');
            if (f.Length < 6)
            {
                throw new Exception("拖拽题热区格式错误，应为 X,Y,W,H,分值,答案：" + seg);
            }
            double x, y, w, h, sc;
            if (!TryParseDouble(f[0], out x) || !TryParseDouble(f[1], out y) ||
                !TryParseDouble(f[2], out w) || !TryParseDouble(f[3], out h))
            {
                throw new Exception("拖拽题热区坐标必须是数字：" + seg);
            }
            if (!TryParseDouble(f[4], out sc) || sc <= 0) { sc = 1; }
            if (w <= 0 || h <= 0) { throw new Exception("拖拽题热区宽高必须大于0：" + seg); }

            // 文字素材的答案里可能含逗号，第6段起重新拼回；导出时 ## 已换成全角＃＃，这里先还原
            string ansRaw = string.Join(",", f.Skip(5).ToArray()).Trim();
            ansRaw = UnescapeSubsep(ansRaw);
            string resolved = ansRaw.Length == 0 ? "" : ResolveDragAnswer(ansRaw, cfg.Items);
            if (ansRaw.Length > 0 && resolved == null)
            {
                throw new Exception("拖拽题热区答案未在素材中找到：" + ansRaw);
            }
            if (resolved != null && resolved.Length > 0) { hasAnswer = true; }

            cfg.Hotspots.Add(new LearnSite.Model.DragHotspotConfig
            {
                X = ClampPercent(x), Y = ClampPercent(y), W = ClampPercent(w), H = ClampPercent(h),
                Score = sc,
                Answer = resolved ?? ""
            });
        }
        if (!hasAnswer)
        {
            throw new Exception("拖拽题请至少为一个热区指定正确答案");
        }

        return Newtonsoft.Json.JsonConvert.SerializeObject(cfg);
    }

    /// <summary>
    /// 还原导出时被替换成全角＃＃的字面量 ##（素材文字、文字答案里原本就有的 ##）。
    /// 与 questionexport.ashx 的 EscapeSubsep 互为逆操作，保证含 ## 的文字能原样往返。
    /// 注意：必须在按 ## 拆分选项/热区之后再还原，否则会与分段符混淆。
    /// </summary>
    private static string UnescapeSubsep(string text)
    {
        return string.IsNullOrEmpty(text) ? text : text.Replace("＃＃", "##");
    }

    /// <summary>
    /// 把前端提交的「临时代码 → uploads 相对路径」映射应用到导入文本：
    /// {img:img001} 还原为 {img:question/2026/10/xxx.png}；未登记的代码原样保留。
    /// </summary>
    private static string ResolveUploadedImageCodes(string content, string mapJson)
    {
        if (string.IsNullOrEmpty(content) || string.IsNullOrEmpty(mapJson)) { return content; }

        Dictionary<string, string> map;
        try { map = Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, string>>(mapJson); }
        catch { return content; }
        if (map == null || map.Count == 0) { return content; }

        foreach (var kv in map)
        {
            if (string.IsNullOrEmpty(kv.Key) || string.IsNullOrEmpty(kv.Value)) { continue; }
            content = content.Replace("{img:" + kv.Key + "}", "{img:" + kv.Value + "}");
        }
        return content;
    }

    /// <summary>
    /// 把 {img:标识} 或站内路径统一成题库存储用的相对路径（与题目编辑页保存格式一致）。
    /// uploads 下的引用保留 业务域/年/月 等子目录，一律截成裸文件名会让图片找不到；
    /// 外链与其它站内绝对路径仍按老规则取文件名。
    /// </summary>
    private static string NormalizeImageRef(string raw)
    {
        if (string.IsNullOrEmpty(raw)) { return ""; }
        string v = raw.Trim();
        var m = System.Text.RegularExpressions.Regex.Match(v, @"\{img:([^}]+)\}");
        if (m.Success) { v = m.Groups[1].Value.Trim(); }

        const string uploadsPrefix = "/webform/uploads/";
        int up = v.IndexOf(uploadsPrefix, StringComparison.OrdinalIgnoreCase);
        if (up >= 0) { return v.Substring(up + uploadsPrefix.Length).Trim(); }

        // 外链或其它站内绝对路径：按老规则取裸文件名
        if (v.StartsWith("/") ||
            v.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            v.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
        {
            int pos = v.LastIndexOf('/');
            return (pos >= 0 ? v.Substring(pos + 1) : v).Trim();
        }

        // 本身就是 uploads 下的相对路径（可能是 业务域/年/月/文件名），原样保留
        return v.Trim();
    }

    /// <summary>按热区答案找出对应素材，返回素材的 Value（保证与判分比较用的值完全一致）；找不到返回 null。</summary>
    private static string ResolveDragAnswer(string raw, List<LearnSite.Model.DragItemConfig> items)
    {
        string v = (raw ?? "").Trim();
        if (v.Length == 0) { return ""; }
        bool isImage = v.IndexOf("{img:", StringComparison.OrdinalIgnoreCase) >= 0;
        string norm = NormalizeImageRef(v);
        foreach (var it in items)
        {
            if (it == null) { continue; }
            if (isImage)
            {
                if (string.Equals(it.Type, "image", StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(it.Value, norm, StringComparison.OrdinalIgnoreCase))
                {
                    return it.Value;
                }
            }
            else if (!string.Equals(it.Type, "image", StringComparison.OrdinalIgnoreCase) && it.Value == v)
            {
                return it.Value;
            }
        }
        return null;
    }

    private static bool TryParseDouble(string s, out double v)
    {
        return double.TryParse((s ?? "").Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out v);
    }

    private static double ClampPercent(double v)
    {
        if (v < 0) { return 0; }
        if (v > 100) { return 100; }
        return v;
    }

    private string StripHtml(string html)
    {
        if (string.IsNullOrEmpty(html)) return "";
        return System.Text.RegularExpressions.Regex.Replace(html, "<[^>]+>", "");
    }

    private void ShowError(string message)
    {
        pnlImport.Visible = true;
        pnlResult.Visible = true;
        resultBox.Attributes["class"] = "result-box result-error";
        ltlResult.Text = message;
        statsBox.Visible = false;
    }

    private void ShowErrorDetails(List<string> errors)
    {
        pnlErrorDetails.Visible = true;
        var sb = new StringBuilder();
        sb.Append("<div style='background:#fff;padding:10px;border-radius:4px;max-height:300px;overflow-y:auto;'>");
        foreach (var error in errors)
        {
            sb.Append(string.Format("<div style='color:#ff4d4f;margin:5px 0;'>{0}</div>", HttpUtility.HtmlEncode(error)));
        }
        sb.Append("</div>");
        ltlErrorDetails.Text = sb.ToString();
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        txtContent.Text = "";
    }

    protected void btnContinue_Click(object sender, EventArgs e)
    {
        pnlImport.Visible = true;
        pnlResult.Visible = false;
        txtContent.Text = "";
        pnlErrorDetails.Visible = false;
    }
}
