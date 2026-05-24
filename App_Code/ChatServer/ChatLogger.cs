using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;

namespace LearnSite.ChatServer
{
    /// <summary>
    /// 聊天消息文件日志，按天分文件
    /// </summary>
    public class ChatLogger
    {
        public const string ChatLogPrefix = "chat-";
        public const string ChatLogExtension = ".log";

        private string _logDir;
        private string _currentDate;
        private readonly object _lock = new object();

        public ChatLogger(string logDir)
        {
            _logDir = logDir;
            if (!Directory.Exists(_logDir))
                Directory.CreateDirectory(_logDir);
            _currentDate = DateTime.Now.ToString("yyyy-MM-dd");
        }

        /// <summary>
        /// 记录聊天消息
        /// </summary>
        public void LogMessage(string group, string snum, string sname, string original, string filtered, List<string> hits)
        {
            var today = DateTime.Now.ToString("yyyy-MM-dd");
            if (today != _currentDate)
            {
                lock (_lock) { _currentDate = today; }
            }

            var logFile = Path.Combine(_logDir, ChatLogPrefix + today + ChatLogExtension);
            var timestamp = DateTime.Now.ToString("HH:mm:ss");
            var sb = new StringBuilder();
            sb.AppendFormat("[{0}] [小组:{1}] {2}({3}): {4}", timestamp, group, sname, snum, filtered);
            if (hits != null && hits.Count > 0)
            {
                sb.AppendFormat(" [敏感词命中: {0}]", string.Join(", ", hits));
                sb.AppendFormat(" [原文: {0}]", original);
            }
            sb.AppendLine();

            lock (_lock)
            {
                File.AppendAllText(logFile, sb.ToString(), Encoding.UTF8);
            }
        }

        /// <summary>
        /// 记录系统事件
        /// </summary>
        public void LogEvent(string message)
        {
            var today = DateTime.Now.ToString("yyyy-MM-dd");
            var logFile = Path.Combine(_logDir, "chat-event-" + today + ".log");
            var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            var line = string.Format("[{0}] {1}", timestamp, message) + Environment.NewLine;

            lock (_lock)
            {
                File.AppendAllText(logFile, line, Encoding.UTF8);
            }
        }

        /// <summary>
        /// 读取今天事件日志的最后 N 行
        /// </summary>
        public List<string> GetRecentEvents(int maxLines = 100)
        {
            var today = DateTime.Now.ToString("yyyy-MM-dd");
            var logFile = Path.Combine(_logDir, "chat-event-" + today + ".log");
            return ReadLastLines(logFile, maxLines);
        }

        /// <summary>
        /// 读取今天聊天消息日志的最后 N 行
        /// </summary>
        public List<string> GetRecentMessages(int maxLines = 100)
        {
            var today = DateTime.Now.ToString("yyyy-MM-dd");
            var logFile = Path.Combine(_logDir, ChatLogPrefix + today + ChatLogExtension);
            return ReadLastLines(logFile, maxLines);
        }

        private List<string> ReadLastLines(string path, int maxLines)
        {
            var result = new List<string>();
            if (!File.Exists(path)) return result;
            lock (_lock)
            {
                var lines = File.ReadAllLines(path, Encoding.UTF8);
                int start = Math.Max(0, lines.Length - maxLines);
                for (int i = start; i < lines.Length; i++)
                    result.Add(lines[i]);
            }
            return result;
        }
    }
}
