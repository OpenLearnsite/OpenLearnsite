using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace LearnSite.Common
{
    /// <summary>
    /// 知识库辅助类：管理 App_Data/kb 目录下的教材 md 文件（按册分目录，每课一个 md）。
    /// 提供导航目录、读取、按标题分块、关键词检索、学案标题模糊匹配、注入方式设置等能力。
    /// </summary>
    public class KbHelper
    {
        // 目录名规则常量
        public const string SettingsFileName = "_settings.json";
        public const string IndexFileName = "索引.md";

        private static readonly string[] ChineseNums = { "一", "二", "三", "四", "五", "六", "七", "八", "九" };

        /// <summary>
        /// 知识库根目录物理路径（默认 ~/App_Data/kb）
        /// </summary>
        public static string KbRoot()
        {
            string root = HttpContext.Current != null && HttpContext.Current.Server != null
                ? HttpContext.Current.Server.MapPath("~/App_Data/kb")
                : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App_Data", "kb");
            if (!Directory.Exists(root))
            {
                try { Directory.CreateDirectory(root); }
                catch { }
            }
            return root;
        }

        /// <summary>
        /// 把年级数字和学期转成册目录名，如 3+1 → 三上，3+2 → 三下
        /// </summary>
        public static string GradeToVolume(int grade, int term)
        {
            string cn = grade >= 1 && grade <= ChineseNums.Length ? ChineseNums[grade - 1] : grade.ToString();
            return cn + (term == 1 ? "上" : "下");
        }

        /// <summary>
        /// 把册目录名解析为年级和学期，如 三上 → (3,1)
        /// </summary>
        public static bool TryVolumeToGrade(string volume, out int grade, out int term)
        {
            grade = 0;
            term = 0;
            if (string.IsNullOrEmpty(volume))
                return false;
            string v = volume.Trim();
            if (v.Length < 2)
                return false;
            string numPart = v.Substring(0, v.Length - 1);
            string halfPart = v.Substring(v.Length - 1, 1);
            int idx = Array.IndexOf(ChineseNums, numPart);
            if (idx < 0)
            {
                int n;
                if (int.TryParse(numPart, out n)) { grade = n; }
                else return false;
            }
            else
            {
                grade = idx + 1;
            }
            if (halfPart == "上")
                term = 1;
            else if (halfPart == "下")
                term = 2;
            else
                return false;
            return true;
        }

        /// <summary>
        /// 列出所有册目录（三上、三下…）
        /// </summary>
        public static List<string> ListVolumes()
        {
            string root = KbRoot();
            if (!Directory.Exists(root))
                return new List<string>();
            return Directory.GetDirectories(root)
                .Select(Path.GetFileName)
                .Where(n => !n.StartsWith(".") && !n.Equals(SettingsFileName, StringComparison.OrdinalIgnoreCase))
                .OrderBy(n => n)
                .ToList();
        }

        /// <summary>
        /// 列出某册下的课程 md 文件（不含索引），返回形如 三上/第1课.md 的相对路径
        /// </summary>
        public static List<string> ListLessonPaths(string volume)
        {
            List<string> result = new List<string>();
            string dir = Path.Combine(KbRoot(), SanitizeName(volume));
            if (!Directory.Exists(dir))
                return result;
            string[] files = Directory.GetFiles(dir, "*.md");
            foreach (string f in files)
            {
                string name = Path.GetFileName(f);
                if (name.Equals(IndexFileName, StringComparison.OrdinalIgnoreCase))
                    continue;
                result.Add(volume + "/" + name);
            }
            result.Sort();
            return result;
        }

        /// <summary>
        /// 读取某册索引文件内容（无则返回空）
        /// </summary>
        public static string ReadIndex(string volume)
        {
            string path = Path.Combine(KbRoot(), SanitizeName(volume), IndexFileName);
            if (File.Exists(path))
                return File.ReadAllText(path, Encoding.UTF8);
            return "";
        }

        /// <summary>
        /// 读取某个课程知识库 md 内容；相对路径必须形如 册名/文件名.md，防目录穿越
        /// </summary>
        public static string ReadLesson(string relPath)
        {
            string safe = SanitizeRelative(relPath);
            if (safe == null)
                return null;
            string path = Path.Combine(KbRoot(), safe);
            if (!File.Exists(path) || Path.GetExtension(path).ToLower() != ".md")
                return null;
            return File.ReadAllText(path, Encoding.UTF8);
        }

        /// <summary>
        /// 校验相对路径安全（不允许 .. 、绝对路径），返回清理后的相对路径
        /// </summary>
        public static string SanitizeRelative(string relPath)
        {
            if (string.IsNullOrEmpty(relPath))
                return null;
            relPath = relPath.Replace('\\', '/').TrimStart('/');
            if (relPath.StartsWith("..") || relPath.Contains(".."))
                return null;
            string[] parts = relPath.Split('/');
            if (parts.Length != 2)
                return null;
            foreach (string p in parts)
            {
                if (string.IsNullOrEmpty(p) || p == "." || p == ".." || p.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                    return null;
            }
            return parts[0] + "/" + parts[1];
        }

        private static string SanitizeName(string name)
        {
            if (string.IsNullOrEmpty(name))
                return "";
            name = name.Replace('\\', '_').Replace('/', '_');
            foreach (char c in Path.GetInvalidFileNameChars())
                name = name.Replace(c, '_');
            return name.Trim();
        }

        /// <summary>
        /// 校验某相对路径对应的文件是否属于某个册目录
        /// </summary>
        public static string BuildRelPath(string volume, string fileName)
        {
            string v = SanitizeName(volume);
            string f = SanitizeName(fileName);
            if (string.IsNullOrEmpty(v) || string.IsNullOrEmpty(f))
                return null;
            return v + "/" + f;
        }

        // ─────────────────────────── 注入方式设置（存 _settings.json）───────────────────────────

        public class KbSettings
        {
            /// <summary>默认注入方式：rag 分块检索 / whole 整课注入</summary>
            public string DefaultMode { get; set; }

            /// <summary>按相对路径覆盖的注入方式</summary>
            public Dictionary<string, string> FileModes { get; set; }

            public KbSettings()
            {
                DefaultMode = "rag";
                FileModes = new Dictionary<string, string>();
            }
        }

        private static string SettingsPath()
        {
            return Path.Combine(KbRoot(), SettingsFileName);
        }

        public static KbSettings ReadSettings()
        {
            try
            {
                string path = SettingsPath();
                if (File.Exists(path))
                {
                    KbSettings s = JsonConvert.DeserializeObject<KbSettings>(File.ReadAllText(path, Encoding.UTF8));
                    if (s != null)
                    {
                        if (s.DefaultMode != "whole")
                            s.DefaultMode = "rag";
                        if (s.FileModes == null)
                            s.FileModes = new Dictionary<string, string>();
                        return s;
                    }
                }
            }
            catch { }
            return new KbSettings();
        }

        public static void SaveSettings(KbSettings settings)
        {
            try
            {
                File.WriteAllText(SettingsPath(), JsonConvert.SerializeObject(settings), Encoding.UTF8);
            }
            catch { }
        }

        /// <summary>
        /// 获取某文件的注入方式：文件级覆盖优先，否则全局默认
        /// </summary>
        public static string GetFileMode(string relPath)
        {
            KbSettings s = ReadSettings();
            string safe = SanitizeRelative(relPath);
            if (safe != null && s.FileModes != null && s.FileModes.ContainsKey(safe))
            {
                string m = s.FileModes[safe];
                return m == "whole" ? "whole" : "rag";
            }
            return s.DefaultMode == "whole" ? "whole" : "rag";
        }

        /// <summary>
        /// 获取某文件的覆盖方式；未覆盖返回空串（表示跟随全局默认）
        /// </summary>
        public static string GetFileModeOverride(string relPath)
        {
            KbSettings s = ReadSettings();
            string safe = SanitizeRelative(relPath);
            if (safe != null && s.FileModes != null && s.FileModes.ContainsKey(safe))
            {
                string m = s.FileModes[safe];
                return m == "whole" ? "whole" : "rag";
            }
            return "";
        }

        /// <summary>
        /// 设置某文件注入方式（null 表示清除覆盖，回退到默认）
        /// </summary>
        public static void SetFileMode(string relPath, string mode)
        {
            string safe = SanitizeRelative(relPath);
            if (safe == null)
                return;
            KbSettings s = ReadSettings();
            if (string.IsNullOrEmpty(mode) || (mode != "whole" && mode != "rag"))
            {
                if (s.FileModes != null)
                    s.FileModes.Remove(safe);
            }
            else
            {
                if (s.FileModes == null)
                    s.FileModes = new Dictionary<string, string>();
                s.FileModes[safe] = mode;
            }
            SaveSettings(s);
        }

        // ─────────────────────────── 分块与检索 ────────────────────────────

        private class Chunk
        {
            public string Title;
            public StringBuilder Content = new StringBuilder();
            public int StartIndex;
        }

        /// <summary>
        /// 按 Markdown 标题分块，超长块再按段落切分，保证每块在适度大小内
        /// </summary>
        public static List<string> ChunkMarkdown(string content, int maxChunkChars = 900)
        {
            List<string> result = new List<string>();
            if (string.IsNullOrEmpty(content))
                return result;

            List<Chunk> chunks = new List<Chunk>();
            Chunk cur = null;
            string[] lines = content.Replace("\r\n", "\n").Replace("\r", "\n").Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];
                if (Regex.IsMatch(line.Trim(), @"^#{1,6}\s"))
                {
                    if (cur != null)
                        chunks.Add(cur);
                    cur = new Chunk { Title = line.Trim(), StartIndex = i };
                }
                else
                {
                    if (cur == null)
                        cur = new Chunk { Title = "", StartIndex = 0 };
                }
                if (cur != null)
                    cur.Content.AppendLine(line);
            }
            if (cur != null)
                chunks.Add(cur);

            // 无标题结构时整体作为一块
            if (chunks.Count == 0)
                chunks.Add(new Chunk { Title = "", StartIndex = 0 });

            foreach (Chunk c in chunks)
            {
                if (c.Content.Length <= maxChunkChars)
                {
                    string text = c.Content.ToString().Trim();
                    if (text.Length > 0)
                        result.Add(text);
                }
                else
                {
                    // 按空行段落切分超长块
                    string[] paras = c.Content.ToString().Split(new[] { "\n\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
                    StringBuilder seg = new StringBuilder();
                    foreach (string p in paras)
                    {
                        if (seg.Length + p.Length > maxChunkChars && seg.Length > 0)
                        {
                            result.Add(seg.ToString().Trim());
                            seg.Clear();
                        }
                        seg.AppendLine(p.Trim());
                    }
                    if (seg.Length > 0)
                        result.Add(seg.ToString().Trim());
                }
            }
            return result;
        }

        private static string NormalizeForScore(string text)
        {
            if (string.IsNullOrEmpty(text))
                return "";
            text = text.ToLowerInvariant();
            text = Regex.Replace(text, @"[^\p{L}\p{N}]+", " ");
            text = Regex.Replace(text, @"\s+", " ");
            return text.Trim();
        }

        private static List<string> ExtractTerms(string query)
        {
            List<string> terms = new List<string>();
            string nq = NormalizeForScore(query);
            if (nq.Length == 0)
                return terms;
            foreach (string t in nq.Split(' '))
            {
                if (t.Length >= 1)
                    terms.Add(t);
            }
            // 同时按连续中文片段补充关键词（去空格后逐字窗口不必要，直接整句也参与）
            string compact = Regex.Replace(query, @"[\s\p{P}\p{S}]+", "");
            if (compact.Length > 0)
                terms.Add(compact);
            return terms;
        }

        /// <summary>
        /// 关键词打分：统计查询词在块文本与标题中的命中次数，标题命中加权
        /// </summary>
        private static double ScoreChunk(string query, string chunk)
        {
            List<string> terms = ExtractTerms(query);
            if (terms.Count == 0)
                return 0;
            string body = NormalizeForScore(chunk);
            string headLine = chunk.Split('\n')[0].ToLowerInvariant();
            double score = 0;
            foreach (string t in terms)
            {
                int inBody = CountOccurrences(body, t);
                score += inBody;
                if (headLine.Contains(t))
                    score += inBody * 2 + 1;
            }
            return score;
        }

        private static int CountOccurrences(string text, string token)
        {
            if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(token))
                return 0;
            int count = 0;
            int idx = 0;
            while ((idx = text.IndexOf(token, idx, StringComparison.Ordinal)) >= 0)
            {
                count++;
                idx += token.Length;
            }
            return count;
        }

        /// <summary>
        /// 检索：取与提问最相关的 topN 块
        /// </summary>
        public static List<string> RetrieveTopChunks(string content, string query, int topN = 3)
        {
            List<string> chunks = ChunkMarkdown(content);
            if (chunks.Count == 0)
                return chunks;
            if (string.IsNullOrEmpty(query))
                return chunks.Take(Math.Min(topN, chunks.Count)).ToList();

            var scored = chunks.Select(c => new { Text = c, Score = ScoreChunk(query, c) })
                .OrderByDescending(x => x.Score)
                .ToList();
            return scored.Take(Math.Min(topN, scored.Count)).Select(x => x.Text).ToList();
        }

        /// <summary>
        /// 整课注入的截断保护，防止超出上下文
        /// </summary>
        public static string TruncateContent(string content, int maxChars = 6000)
        {
            if (string.IsNullOrEmpty(content))
                return content;
            if (content.Length <= maxChars)
                return content;
            return content.Substring(0, maxChars) + "\n\n（内容较长已截断）";
        }

        // ─────────────────────────── 学案标题 → 课程文件 模糊匹配 ────────────────────────────

        private static string NormalizeLessonName(string s)
        {
            if (string.IsNullOrEmpty(s))
                return "";
            s = s.ToLowerInvariant();
            s = Regex.Replace(s, @"[^\p{L}\p{N}]+", "");
            s = Regex.Replace(s, @"^第[一二三四五六七八九十\d]+课", "");
            return s.Trim();
        }

        /// <summary>
        /// 用学案标题模糊匹配某册下的课程文件；返回匹配到的相对路径，无则返回 null
        /// </summary>
        public static string MatchLessonByTitle(string volume, string title)
        {
            List<string> paths = ListLessonPaths(volume);
            if (paths.Count == 0 || string.IsNullOrEmpty(title))
                return null;

            string nt = NormalizeLessonName(title);
            if (nt.Length == 0)
                return null;

            string best = null;
            int bestScore = 0;
            foreach (string p in paths)
            {
                string baseName = Path.GetFileNameWithoutExtension(p.Replace('\\', '/').Split('/')[1]);
                string nf = NormalizeLessonName(baseName);
                if (nf.Length == 0)
                    continue;

                int score = 0;
                if (nt.Contains(nf) || nf.Contains(nt))
                    score = 100 + Math.Abs(nt.Length - nf.Length);
                else
                    score = BigramSimilarity(nt, nf);
                if (score > bestScore)
                {
                    bestScore = score;
                    best = p;
                }
            }
            // 低于阈值视为未命中
            return bestScore >= 12 ? best : null;
        }

        private static int BigramSimilarity(string a, string b)
        {
            if (a.Length < 2 || b.Length < 2)
                return 0;
            HashSet<string> setA = new HashSet<string>();
            for (int i = 0; i < a.Length - 1; i++)
                setA.Add(a.Substring(i, 2));
            int hit = 0;
            for (int i = 0; i < b.Length - 1; i++)
            {
                if (setA.Contains(b.Substring(i, 2)))
                    hit++;
            }
            double dice = (2.0 * hit) / (setA.Count + Math.Max(1, b.Length - 1));
            return (int)(dice * 100);
        }
    }
}
