using System;
using System.Collections.Generic;

namespace LearnSite.Common
{
    /// <summary>
    /// Markdown 写作活动在 Mission.Mexample 中的开关配置（无需新增数据库字段）。
    /// previewonly=1 表示「仅预览模式」，tpllock=1 表示「范例锁定（只能补充纯文本内容）」。
    /// </summary>
    public static class MarkdownActivityOptions
    {
        private const string PreviewOnlyKey = "previewonly";
        private const string TemplateLockKey = "tpllock";

        private static string GetValue(string mexample, string key)
        {
            if (string.IsNullOrEmpty(mexample)) return null;
            string text = mexample.Trim();
            if (text.StartsWith("?", StringComparison.Ordinal)) text = text.Substring(1);
            string[] parts = text.Split('&');
            for (int i = 0; i < parts.Length; i++)
            {
                string part = parts[i];
                if (string.IsNullOrEmpty(part)) continue;
                int eq = part.IndexOf('=');
                string k = eq >= 0 ? part.Substring(0, eq) : part;
                if (string.Equals(k.Trim(), key, StringComparison.OrdinalIgnoreCase))
                {
                    return eq >= 0 ? part.Substring(eq + 1).Trim() : "";
                }
            }
            return null;
        }

        private static bool IsTrue(string value)
        {
            if (value == null) return false;
            string v = value.Trim().ToLowerInvariant();
            return v == "1" || v == "true" || v == "yes";
        }

        public static bool IsPreviewOnly(string mexample)
        {
            return IsTrue(GetValue(mexample, PreviewOnlyKey));
        }

        public static bool IsTemplateLocked(string mexample)
        {
            return IsTrue(GetValue(mexample, TemplateLockKey));
        }

        public static string BuildExample(bool previewOnly)
        {
            return BuildExample(previewOnly, false);
        }

        public static string BuildExample(bool previewOnly, bool templateLocked)
        {
            List<string> parts = new List<string>();
            if (previewOnly) parts.Add(PreviewOnlyKey + "=1");
            if (templateLocked) parts.Add(TemplateLockKey + "=1");
            return string.Join("&", parts.ToArray());
        }
    }
}
