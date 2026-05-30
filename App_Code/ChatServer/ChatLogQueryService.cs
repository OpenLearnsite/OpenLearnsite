using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace LearnSite.ChatServer
{
    /// <summary>
    /// 提供按日期读取聊天日志并做基础筛选的查询服务。
    /// </summary>
    public class ChatLogQueryService
    {
        private static readonly Regex ChatLineRegex = new Regex(
            @"^\[(?<time>[^\]]+)\]\s+\[小组:(?<group>[^\]]*)\]\s+(?<sname>.+?)\((?<snum>[^\)]*)\):\s+(?<message>.+)$",
            RegexOptions.Compiled);

        private readonly string _logDir;

        public ChatLogQueryService(string logDir)
        {
            _logDir = logDir ?? string.Empty;
        }

        public IEnumerable<ChatLogEntry> Query(DateTime date, string keyword, string group, int maxCount)
        {
            if (maxCount <= 0)
            {
                yield break;
            }

            string path = Path.Combine(_logDir, ChatLogger.ChatLogPrefix + date.ToString("yyyy-MM-dd") + ChatLogger.ChatLogExtension);
            if (!File.Exists(path))
            {
                yield break;
            }

            string keywordFilter = (keyword ?? string.Empty).Trim();
            string groupFilter = (group ?? string.Empty).Trim();
            var matched = new List<ChatLogEntry>();

            string[] lines = ReadAllLinesWithRetry(path);
            if (lines == null)
            {
                yield break;
            }

            foreach (string line in lines)
            {
                ChatLogEntry entry;
                if (!TryParseLine(line, out entry))
                {
                    continue;
                }

                if (!MatchesGroup(entry, groupFilter))
                {
                    continue;
                }

                if (!MatchesKeyword(entry, keywordFilter))
                {
                    continue;
                }

                matched.Add(entry);
            }

            int start = Math.Max(0, matched.Count - maxCount);
            for (int i = start; i < matched.Count; i++)
            {
                yield return matched[i];
            }
        }

        private static string[] ReadAllLinesWithRetry(string path)
        {
            for (int i = 0; i < 3; i++)
            {
                try
                {
                    return File.ReadAllLines(path, Encoding.UTF8);
                }
                catch (IOException)
                {
                    if (i == 2) return null;
                    Thread.Sleep(20);
                }
            }
            return null;
        }

        private static bool MatchesGroup(ChatLogEntry entry, string groupFilter)
        {
            if (string.IsNullOrEmpty(groupFilter))
            {
                return true;
            }

            return string.Equals(entry.Group, groupFilter, StringComparison.OrdinalIgnoreCase);
        }

        private static bool MatchesKeyword(ChatLogEntry entry, string keywordFilter)
        {
            if (string.IsNullOrEmpty(keywordFilter))
            {
                return true;
            }

            return ContainsIgnoreCase(entry.Sname, keywordFilter)
                || ContainsIgnoreCase(entry.Snum, keywordFilter)
                || ContainsIgnoreCase(entry.Message, keywordFilter);
        }

        private static bool ContainsIgnoreCase(string source, string keyword)
        {
            if (string.IsNullOrEmpty(source))
            {
                return false;
            }

            return source.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static bool TryParseLine(string line, out ChatLogEntry entry)
        {
            entry = null;
            if (string.IsNullOrWhiteSpace(line))
            {
                return false;
            }

            var trimmed = line.Trim().TrimStart('﻿');
            Match match = ChatLineRegex.Match(trimmed);
            if (!match.Success)
            {
                return false;
            }

            string message = match.Groups["message"].Value.Trim();
            int sensitiveIndex = message.IndexOf(" [敏感词命中:", StringComparison.Ordinal);
            if (sensitiveIndex >= 0)
            {
                message = message.Substring(0, sensitiveIndex).TrimEnd();
            }

            entry = new ChatLogEntry
            {
                Time = match.Groups["time"].Value.Trim(),
                Group = match.Groups["group"].Value.Trim(),
                Sname = match.Groups["sname"].Value.Trim(),
                Snum = match.Groups["snum"].Value.Trim(),
                Message = message
            };
            return true;
        }
    }

    public class ChatLogEntry
    {
        public string Time { get; set; }
        public string Group { get; set; }
        public string Sname { get; set; }
        public string Snum { get; set; }
        public string Message { get; set; }
    }
}
