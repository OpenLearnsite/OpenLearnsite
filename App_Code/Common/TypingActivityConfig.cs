using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Web;
using Newtonsoft.Json;

namespace LearnSite.Common
{
    /// <summary>
    /// 打字活动配置。
    /// 存放位置：Mission.Mcase（NVARCHAR(MAX)，历史遗留字段，全项目未使用）。
    /// 设计原则：题库内容只存引用 ID，不复制内容；自拟内容直接存纯文本。
    /// </summary>
    public sealed class TypingActivityConfig
    {
        public const string ModeEnWord = "en-word";   // 英文单词（带汉语意思，题库 English）
        public const string ModeEnText = "en-text";   // 英文短文（题库暂无，走自拟）
        public const string ModeCnWord = "cn-word";   // 中文词语（带拼音，题库 Chinese）
        public const string ModeCnText = "cn-text";   // 中文短文（题库 Typer）

        public const string SourceBank = "bank";          // 从题库挑选
        public const string SourceWordBank = "wordbank";  // 词库跟打（teacher/typeenglish.aspx 英文词表）
        public const string SourceCustom = "custom";      // 本课自拟

        public TypingActivityConfig()
        {
            Mode = ModeEnWord;
            Source = SourceBank;
            Ids = String.Empty;
            Text = String.Empty;
            Seconds = 0;
            GoalSpd = 0;
            AutoScore = true;
            SyncRank = true;
        }

        /// <summary>题型：en-word / en-text / cn-word / cn-text</summary>
        public string Mode { get; set; }

        /// <summary>内容来源：bank / wordbank / custom</summary>
        public string Source { get; set; }

        /// <summary>题库引用 ID（逗号分隔）；词库跟打时存英文词表 Egid</summary>
        public string Ids { get; set; }

        /// <summary>自拟内容（每行一条，格式：内容|注释）</summary>
        public string Text { get; set; }

        /// <summary>限时秒数，0 表示不限时</summary>
        public int Seconds { get; set; }

        /// <summary>目标速度（字/分），0 表示不要求</summary>
        public int GoalSpd { get; set; }

        /// <summary>是否自动计分并写入作品成绩</summary>
        public bool AutoScore { get; set; }

        /// <summary>是否同步到原有打字排行榜（Pfinger / Pchinese / Ptyper）</summary>
        public bool SyncRank { get; set; }

        public static TypingActivityConfig CreateDefault()
        {
            return new TypingActivityConfig();
        }

        /// <summary>
        /// 解析配置 JSON，任何异常都回退为默认配置，保证教师端页面不会因脏数据崩掉。
        /// </summary>
        public static TypingActivityConfig Parse(string json)
        {
            if (String.IsNullOrWhiteSpace(json))
            {
                return CreateDefault();
            }

            try
            {
                TypingActivityConfig config = JsonConvert.DeserializeObject<TypingActivityConfig>(json);
                if (config == null)
                {
                    return CreateDefault();
                }
                config.Mode = NormalizeMode(config.Mode);
                config.Source = NormalizeSource(config.Source);
                config.Ids = config.Ids == null ? String.Empty : config.Ids.Trim();
                config.Text = config.Text == null ? String.Empty : config.Text;
                if (config.Seconds < 0)
                {
                    config.Seconds = 0;
                }
                if (config.GoalSpd < 0)
                {
                    config.GoalSpd = 0;
                }
                return config;
            }
            catch
            {
                return CreateDefault();
            }
        }

        public string ToJson()
        {
            return JsonConvert.SerializeObject(this);
        }

        public static string NormalizeMode(string mode)
        {
            string value = (mode ?? String.Empty).Trim().ToLowerInvariant();
            switch (value)
            {
                case ModeEnWord:
                case ModeEnText:
                case ModeCnWord:
                case ModeCnText:
                    return value;
                default:
                    return ModeEnWord;
            }
        }

        public static string NormalizeSource(string source)
        {
            string value = (source ?? String.Empty).Trim().ToLowerInvariant();
            if (value == SourceCustom) return SourceCustom;
            if (value == SourceWordBank) return SourceWordBank;
            return SourceBank;
        }

        public static string GetModeDisplayName(string mode)
        {
            switch (NormalizeMode(mode))
            {
                case ModeEnWord:
                    return "英文单词";
                case ModeEnText:
                    return "英文短文";
                case ModeCnWord:
                    return "中文词语";
                case ModeCnText:
                    return "中文短文";
                default:
                    return "打字练习";
            }
        }

        public static string GetModeHint(string mode)
        {
            switch (NormalizeMode(mode))
            {
                case ModeEnWord:
                    return "照着英文单词打字，屏幕同步显示汉语意思。内容可从英文词库（按级别）挑选、从「英文单词」词库跟打，也可本课自拟。";
                case ModeEnText:
                    return "照着英文句子或段落打字，题库暂无英文短文，请在本课自拟或在题库录入后引用。";
                case ModeCnWord:
                    return "用中文输入法照打词语，显示拼音提示，要求按序号选字。内容取自中文词语库。";
                case ModeCnText:
                    return "用中文输入法照打整段短文，逐字给出拼音提示。内容取自打字文章库（每篇不超过210个汉字）。";
                default:
                    return String.Empty;
            }
        }

        /// <summary>英文题型（键盘指法，按字符比对）</summary>
        public static bool IsEnglishMode(string mode)
        {
            string value = NormalizeMode(mode);
            return value == ModeEnWord || value == ModeEnText;
        }

        /// <summary>中文题型（输入法选字）</summary>
        public static bool IsChineseMode(string mode)
        {
            string value = NormalizeMode(mode);
            return value == ModeCnWord || value == ModeCnText;
        }

        /// <summary>该题型是否有可用题库</summary>
        public static bool HasBank(string mode)
        {
            return NormalizeMode(mode) != ModeEnText;
        }

        public static string GetBankTableName(string mode)
        {
            switch (NormalizeMode(mode))
            {
                case ModeEnWord:
                    return "English（英文词库）";
                case ModeCnWord:
                    return "Chinese（中文词语库）";
                case ModeCnText:
                    return "Typer（打字文章库）";
                default:
                    return String.Empty;
            }
        }

        public int[] GetIdArray()
        {
            List<int> result = new List<int>();
            if (String.IsNullOrEmpty(Ids))
            {
                return result.ToArray();
            }

            string[] parts = Ids.Split(new char[] { ',', '，', '|', ' ' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < parts.Length; i++)
            {
                int id;
                if (Int32.TryParse(parts[i].Trim(), out id) && id > 0 && !result.Contains(id))
                {
                    result.Add(id);
                }
            }
            return result.ToArray();
        }

        public static string JoinIds(IEnumerable<int> ids)
        {
            if (ids == null)
            {
                return String.Empty;
            }

            List<string> parts = new List<string>();
            foreach (int id in ids)
            {
                if (id > 0 && !parts.Contains(id.ToString()))
                {
                    parts.Add(id.ToString());
                }
            }
            return String.Join(",", parts.ToArray());
        }

        // ---------------- 题库文本清理 ----------------
        // 平台英文词库的 Emeaning 大量用 <br /> 分隔多条释义（实测 1519 条含标签），
        // 直接展示会露出标签本身，因此在读取题库时统一转成纯文本。
        // 注意处理顺序：实体形式（&lt;br/&gt;）必须与真实标签同时处理，
        // 否则 AnyTagRegex 先跑、HtmlDecode 后跑，会把 &lt;br/&gt; 解码成字面量 <br/> 露给学生。
        private static readonly Regex EscapedBrTagRegex =
            new Regex(@"(?:&lt;|&#0*60;|&#x0*3c;)\s*br\s*/?\s*(?:&gt;|&#0*62;|&#x0*3e;)", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex BrTagRegex =
            new Regex(@"<\s*br\b[^>]*>", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex BlockEndTagRegex =
            new Regex(@"<\s*/\s*(p|div|li|tr|h[1-6]|ul|ol|table)\s*>", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        // 只把"像 HTML 标签"的尖括号当标签：< 后必须是 ASCII 字母或 !（注释/doctype）。
        // 否则形如 <俚>、<表示同意或允许> 的中文夹注会被整段删掉
        // （实测 English.Eid=2015 okay、Eid=2903 suck 两条）。
        private static readonly Regex AnyTagRegex =
            new Regex(@"</?[a-zA-Z!][^>]*>", RegexOptions.Compiled);
        private static readonly Regex InlineSpaceRegex =
            new Regex(@"[ \t\u00A0\u3000]+", RegexOptions.Compiled);

        /// <summary>
        /// 清理题库备注（汉语意思 / 拼音）：把换行标签（含 &amp;lt;br/&amp;gt; 转义形式）转成换行，
        /// 去掉其余标签，还原 HTML 实体，并逐行去掉空白与空行。
        /// </summary>
        public static string ToPlainNote(string html)
        {
            if (String.IsNullOrEmpty(html))
            {
                return String.Empty;
            }

            string text = EscapedBrTagRegex.Replace(html, "\n");
            text = BrTagRegex.Replace(text, "\n");
            text = AnyTagRegex.Replace(text, " ");
            text = HttpUtility.HtmlDecode(text);
            return NormalizeLines(text);
        }

        /// <summary>清理题库正文（要照打的内容）：与备注相同的清理规则</summary>
        public static string ToPlainContent(string html)
        {
            if (String.IsNullOrEmpty(html))
            {
                return String.Empty;
            }

            string text = EscapedBrTagRegex.Replace(html, "\n");
            text = BrTagRegex.Replace(text, "\n");
            text = BlockEndTagRegex.Replace(text, "\n");
            text = AnyTagRegex.Replace(text, String.Empty);
            text = HttpUtility.HtmlDecode(text);
            return NormalizeLines(text);
        }

        /// <summary>逐行去首尾空白、合并行内连续空白，并丢掉空行</summary>
        public static string NormalizeLines(string text)
        {
            if (String.IsNullOrEmpty(text))
            {
                return String.Empty;
            }

            string normalized = text.Replace("\r\n", "\n").Replace("\r", "\n");
            string[] lines = normalized.Split('\n');
            List<string> kept = new List<string>();
            for (int i = 0; i < lines.Length; i++)
            {
                string line = InlineSpaceRegex.Replace(lines[i] ?? String.Empty, " ").Trim();
                if (line.Length > 0)
                {
                    kept.Add(line);
                }
            }
            return String.Join("\n", kept.ToArray());
        }

        /// <summary>把多行文本压成单行（供列表、下拉等单行场景显示）</summary>
        public static string Flatten(string text)
        {
            if (String.IsNullOrEmpty(text))
            {
                return String.Empty;
            }
            return NormalizeLines(text).Replace("\n", " / ");
        }

        /// <summary>
        /// 解析自拟文本：每行一条，支持 "内容|注释" 形式（英文单词的行为 单词|汉语意思，
        /// 中文词语的行为 词语|拼音）。注释可省略。
        /// </summary>
        public static List<TypingActivityItem> ParseCustomText(string text)
        {
            List<TypingActivityItem> items = new List<TypingActivityItem>();
            if (String.IsNullOrEmpty(text))
            {
                return items;
            }

            string normalized = text.Replace("\r\n", "\n").Replace("\r", "\n");
            string[] lines = normalized.Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                string line = (lines[i] ?? String.Empty).Trim();
                if (line.Length == 0)
                {
                    continue;
                }

                string content = line;
                string note = String.Empty;
                int sep = line.IndexOf('|');
                if (sep < 0)
                {
                    sep = line.IndexOf('｜');
                }
                if (sep >= 0)
                {
                    content = line.Substring(0, sep).Trim();
                    note = line.Substring(sep + 1).Trim();
                }

                if (content.Length == 0)
                {
                    continue;
                }

                items.Add(new TypingActivityItem(content, note));
            }
            return items;
        }
    }

    /// <summary>一条打字内容（单词 / 词语 / 短文段落）</summary>
    public sealed class TypingActivityItem
    {
        public TypingActivityItem()
        {
            Content = String.Empty;
            Note = String.Empty;
        }

        public TypingActivityItem(string content, string note)
        {
            Content = content ?? String.Empty;
            Note = note ?? String.Empty;
        }

        /// <summary>要照打的内容</summary>
        public string Content { get; set; }

        /// <summary>提示信息：英文为汉语意思，中文为拼音（可为空，中文由前端注音）</summary>
        public string Note { get; set; }
    }
}
