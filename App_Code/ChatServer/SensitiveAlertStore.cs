using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace LearnSite.ChatServer
{
    /// <summary>
    /// 敏感词告警条目
    /// </summary>
    public class SensitiveAlertEntry
    {
        public DateTime Time { get; set; }
        public string Group { get; set; }
        public string Snum { get; set; }
        public string Sname { get; set; }
        public string OriginalWord { get; set; }
        public string FilteredWord { get; set; }
        public List<string> Hits { get; set; }
    }

    /// <summary>
    /// 静态环形缓冲区，存储最近 200 条敏感词告警
    /// </summary>
    public static class SensitiveAlertStore
    {
        private static readonly ConcurrentQueue<SensitiveAlertEntry> _alerts = new ConcurrentQueue<SensitiveAlertEntry>();
        private static int _totalCount = 0;
        private static int _readCount = 0;
        private static readonly object _lock = new object();
        private const int MaxEntries = 200;

        public static int TotalCount { get { lock (_lock) { return _totalCount; } } }
        public static int UnreadCount { get { lock (_lock) { return _totalCount - _readCount; } } }

        public static void Add(SensitiveAlertEntry entry)
        {
            _alerts.Enqueue(entry);
            lock (_lock)
            {
                _totalCount++;
            }
            // 保持队列不超过 MaxEntries
            while (_alerts.Count > MaxEntries)
            {
                SensitiveAlertEntry discarded;
                _alerts.TryDequeue(out discarded);
            }
        }

        public static List<SensitiveAlertEntry> GetRecent(int maxCount = 50)
        {
            return _alerts.Reverse().Take(maxCount).Reverse().ToList();
        }

        public static void MarkAllRead()
        {
            lock (_lock)
            {
                _readCount = _totalCount;
            }
        }
    }
}
