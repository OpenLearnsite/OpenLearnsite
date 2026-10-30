using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Web;
using Newtonsoft.Json;

namespace LearnSite.Common
{
    /// <summary>
    /// AI 对话管控辅助类：负责读写 App_Data/aichat_guard.json 规则配置，
    /// 并提供"越界分"计算，供学生端 aichat 对话按规则做提醒/断开判定。
    /// </summary>
    public class AIChatGuardHelper
    {
        public const string SettingsFileName = "aichat_guard.json";

        // ─────────────────────────── 规则配置模型 ───────────────────────────

        /// <summary>AI 对话管控规则</summary>
        public class GuardSettings
        {
            /// <summary>总开关：false 则完全不判定、不落库管控（仅保留在关闭前的记录）</summary>
            public bool Enabled { get; set; }

            /// <summary>是否执行自动提醒/断开（false 时只计算并记录风险，不改变状态）</summary>
            public bool AutoBlock { get; set; }

            /// <summary>敏感/越界关键词黑名单（索要答案、无关闲聊、攻击性语言等）</summary>
            public List<string> SensitiveKeywords { get; set; }

            /// <summary>学习类白名单词：命中则视为正常学习提问，可豁免无关判断</summary>
            public List<string> SafeKeywords { get; set; }

            /// <summary>消息长度小于等于该值视为"无效短消息"</summary>
            public int ShortMsgMaxLen { get; set; }

            /// <summary>刷屏检测时间窗（秒）</summary>
            public int FloodWindowSeconds { get; set; }

            /// <summary>时间窗内允许的最大消息条数，超过视为刷屏</summary>
            public int FloodMaxCount { get; set; }

            /// <summary>连续相同消息达到该条数判为重复</summary>
            public int RepeatThreshold { get; set; }

            /// <summary>命中敏感词加分</summary>
            public int RiskForSensitive { get; set; }

            /// <summary>刷屏加分</summary>
            public int RiskForFlood { get; set; }

            /// <summary>连续重复加分</summary>
            public int RiskForRepeat { get; set; }

            /// <summary>乱输入/无意义内容加分（键盘乱按、中文句里杂散字母噪声等）</summary>
            public int RiskForNonsense { get; set; }

            /// <summary>单轮达到该分 → 转 warned（首次提醒，仍回答）</summary>
            public int RiskToWarn { get; set; }

            /// <summary>已 warned 时再达到该分 → 转 blocked（断开，不回答）</summary>
            public int RiskToBlock { get; set; }

            /// <summary>首次越界提醒文案</summary>
            public string WarnMessage { get; set; }

            /// <summary>断开时提示文案</summary>
            public string BlockMessage { get; set; }

            /// <summary>自动恢复天数（BlockedAt 之后多少天后自动恢复正常）</summary>
            public int AutoRecoverDays { get; set; }

            public GuardSettings()
            {
                SetDefaults();
            }

            public void SetDefaults()
            {
                Enabled = true;
                AutoBlock = true;
                SensitiveKeywords = new List<string>
                {
                    "直接告诉我答案", "把答案告诉我", "答案是什么", "考试答案", "给我答案",
                    "选哪个", "是不是选", "最后结果", "作业答案", "帮我做作业", "帮我写", "代写",
                    "明天放假吗", "放假通知", "游戏怎么玩", "在不在", "在线吗",
                    "sb", "傻逼", "白痴", "滚", "骂你", "垃圾老师"
                };
                SafeKeywords = new List<string>
                {
                    "怎么", "为什么", "解释", "原理", "步骤", "对吗", "对不对", "怎么做",
                    "什么意思", "区别", "例子", "讲讲", "说说", "题目", "讲解", "思路",
                    "分析", "总结", "验证", "操作", "结果对不对", "谢谢"
                };
                ShortMsgMaxLen = 1;
                FloodWindowSeconds = 60;
                FloodMaxCount = 15;
                RepeatThreshold = 3;
                RiskForSensitive = 2;
                RiskForFlood = 2;
                RiskForRepeat = 1;
                RiskForNonsense = 2;
                RiskToWarn = 2;
                RiskToBlock = 2;
                WarnMessage = "请围绕本节课内容正常提问。若再次发送不合规内容，对话将被暂时暂停。";
                BlockMessage = "你的对话已被暂停。请 24 小时后再试，或请老师确认后为你恢复。";
                AutoRecoverDays = 1;
            }
        }

        /// <summary>评估结果：本轮越界分与命中的规则类型</summary>
        public class EvalResult
        {
            public int Risk { get; set; }
            public bool HitSensitive { get; set; }
            public bool HitFlood { get; set; }
            public bool HitRepeat { get; set; }
            public bool HitNonsense { get; set; }
            public string NonsenseKind { get; set; }
            public bool HitSafe { get; set; }
            public string HitKeyword { get; set; }
        }

        // ─────────────────────────── 配置读写 ───────────────────────────

        private static string SettingsPath()
        {
            return Path.Combine(GuardRoot(), SettingsFileName);
        }

        private static string GuardRoot()
        {
            string root = HttpContext.Current != null && HttpContext.Current.Server != null
                ? HttpContext.Current.Server.MapPath("~/App_Data")
                : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App_Data");
            if (!Directory.Exists(root))
            {
                try { Directory.CreateDirectory(root); }
                catch { }
            }
            return root;
        }

        public static GuardSettings ReadSettings()
        {
            try
            {
                string path = SettingsPath();
                if (File.Exists(path))
                {
                    GuardSettings s = JsonConvert.DeserializeObject<GuardSettings>(File.ReadAllText(path, Encoding.UTF8));
                    if (s != null)
                        return s;
                }
                else
                {
                    // 首次访问自动生成默认配置
                    GuardSettings def = new GuardSettings();
                    SaveSettings(def);
                    return def;
                }
            }
            catch { }
            return new GuardSettings();
        }

        public static void SaveSettings(GuardSettings settings)
        {
            try
            {
                File.WriteAllText(SettingsPath(), JsonConvert.SerializeObject(settings, Formatting.Indented), Encoding.UTF8);
            }
            catch { }
        }

        // ─────────────────────────── 越界分计算 ───────────────────────────

        /// <summary>
        /// 计算本轮提问的越界分。默认以合规为基线，只对明确越界信号加分；
        /// 命中学习白名单词可豁免敏感词的无关判定。
        /// </summary>
        public static EvalResult Evaluate(string message, GuardSettings s, bool isFlood, bool isRepeat)
        {
            EvalResult r = new EvalResult();
            if (s == null || string.IsNullOrEmpty(message))
                return r;

            string text = message.Trim();

            // 白名单豁免：包含学习类词，正常提问
            if (ContainsAny(text, s.SafeKeywords))
            {
                r.HitSafe = true;
                return r;
            }

            // 命中敏感词
            string hit = FindKeyword(text, s.SensitiveKeywords);
            if (hit != null)
            {
                r.HitSensitive = true;
                r.HitKeyword = hit;
                r.Risk += s.RiskForSensitive;
            }

            // 刷屏
            if (isFlood)
            {
                r.HitFlood = true;
                r.Risk += s.RiskForFlood;
            }

            // 连续重复
            if (isRepeat)
            {
                r.HitRepeat = true;
                r.Risk += s.RiskForRepeat;
            }

            // 无效短消息且非白名单：单独按低危处理
            if (text.Length <= s.ShortMsgMaxLen && r.Risk == 0)
            {
                r.Risk += 1;
            }

            // 乱输入/无意义内容：键盘乱按、中文句里杂散字母噪声
            // 说明：敏感词/刷屏/重复/短消息都抓不到"乱码乱按",故单独检测。
            string nonsenseKind;
            if (r.Risk == 0 && IsNonsense(text, out nonsenseKind))
            {
                r.HitNonsense = true;
                r.NonsenseKind = nonsenseKind;
                r.Risk += s.RiskForNonsense;
            }

            return r;
        }

        private static bool ContainsAny(string text, List<string> words)
        {
            if (words == null || string.IsNullOrEmpty(text))
                return false;
            foreach (string w in words)
            {
                if (!string.IsNullOrEmpty(w) && text.Contains(w))
                    return true;
            }
            return false;
        }

        private static string FindKeyword(string text, List<string> words)
        {
            if (words == null || string.IsNullOrEmpty(text))
                return null;
            foreach (string w in words)
            {
                if (!string.IsNullOrEmpty(w) && text.Contains(w))
                    return w;
            }
            return null;
        }

        /// <summary>是否为 CJK 汉字（含扩展区）</summary>
        private static bool IsCjk(char c)
        {
            return (c >= 0x4E00 && c <= 0x9FFF)
                || (c >= 0x3400 && c <= 0x4DBF)
                || (c >= 0x20000 && c <= 0x2FFFF)
                || c == 0x3007; // 〇
        }

        /// <summary>
        /// 代码/学科类标记：命中即视为正常学习内容，跳过乱输入检测。
        /// 信息科技课上学生本来就会贴代码、写变量名、用等号和括号，
        /// 这类内容不能当噪声（否则正常的解题讨论会被误判）。
        /// </summary>
        private static readonly string[] CodeMarkers = new string[]
        {
            "=", "(", ")", ":", "==", "if ", "if(", "else", "print", "input", "int", "float", "str",
            "for ", "while", "range", "def ", "缩进", "变量", "代码", "程序", "分支", "循环",
            "判断", "语句", "函数", "输出", "输入", "运行", "学案"
        };

        private static bool LooksLikeCode(string text)
        {
            if (text.IndexOf('\n') >= 0 || text.IndexOf('\r') >= 0)
                return true;
            foreach (string m in CodeMarkers)
            {
                if (text.IndexOf(m, StringComparison.OrdinalIgnoreCase) >= 0)
                    return true;
            }
            return false;
        }

        /// <summary>
        /// 乱输入/无意义内容检测（宁漏不误伤）：
        /// 0) repeat-char / repeat-block —— 整句为同一短块重复 >=3 次（"噢噢噢噢"、"无聊无聊无聊"），一律判噪声；
        /// 1) 命中代码/学科标记（等号、括号、if/print/变量/判断 等）或含换行 → 直接放行，不做噪声判断；
        /// 2) keyboard-spam  —— 基本没有中文的整串乱码/键盘乱按（如 "FSGHEEATHHBGHETQW GT54UI0DFRTGGA"）；
        /// 3) stray-letters —— 中文句里杂散 >=3 个短英文字母片段（如 "...hi大润发呢火热i和日珥贴吧v"）。
        /// 注意一：数字不算"散落字母"，"14周岁""18岁""6周岁"是正常表述；
        /// 注意二：原 stray-letters-lite（夹 1 个散落字母即判低危）误伤率过高，已移除。
        /// 命中学习白名单句已在 Evaluate 提前豁免。
        /// </summary>
        private static bool IsNonsense(string text, out string kind)
        {
            kind = null;
            if (string.IsNullOrEmpty(text))
                return false;

            // 0) 整句为同一短块重复：无歧义的噪声，优先判定（代码豁免不适用）
            string repeatKind;
            if (IsRepeatedBlock(text, out repeatKind))
            {
                kind = repeatKind;
                return true;
            }

            // 1) 代码/学科内容一律放行
            if (LooksLikeCode(text))
                return false;

            int total = 0, cjk = 0, smallRuns = 0, runLen = 0;
            bool inRun = false;
            foreach (char c in text)
            {
                if (char.IsWhiteSpace(c))
                    continue;
                total++;
                if (IsCjk(c))
                {
                    cjk++;
                }
                // 只统计英文字母片段：数字（14、18、6）是正常表述，不计入散落噪声
                bool isLetter = (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z');
                if (isLetter)
                {
                    runLen++;
                    inRun = true;
                }
                else
                {
                    if (inRun)
                    {
                        if (runLen <= 2)
                            smallRuns++;
                        runLen = 0;
                        inRun = false;
                    }
                }
            }
            if (inRun && runLen <= 2)
                smallRuns++;

            double cjkRatio = total == 0 ? 0 : (double)cjk / total;

            // 整串基本没中文：键盘乱按 / 乱码
            if (total >= 5 && cjk < 2)
            {
                kind = "keyboard-spam";
                return true;
            }

            // 中文句里杂散多个短字母片段
            if (cjkRatio >= 0.5 && smallRuns >= 3)
            {
                kind = "stray-letters";
                return true;
            }

            return false;
        }

        /// <summary>
        /// 整句是否为同一短块重复 >=3 次（含单字重复，如"噢噢噢噢"、"强强强强"、"无聊无聊无聊"）。
        /// 循环上界取 len/3，即天然要求至少重复 3 次，避免"好的好的"这类 2 次重复被误判。
        /// </summary>
        private static bool IsRepeatedBlock(string text, out string kind)
        {
            kind = null;
            int len = text.Length;
            if (len < 4)
                return false;

            for (int bl = 1; bl <= len / 3; bl++)
            {
                if (len % bl != 0)
                    continue;
                string block = text.Substring(0, bl);
                bool all = true;
                for (int i = bl; i < len; i += bl)
                {
                    if (!string.Equals(text.Substring(i, bl), block, StringComparison.Ordinal))
                    {
                        all = false;
                        break;
                    }
                }
                if (all)
                {
                    kind = (bl == 1) ? "repeat-char" : "repeat-block";
                    return true;
                }
            }
            return false;
        }
    }
}