using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

namespace LearnSite.Common
{
    /// <summary>
    /// 协作组文件版本号缓存（D4）：presence 每秒心跳原本都会读一次 _g{组号}.meta.json，
    /// 同组多人同时在线时读盘次数随人数线性增长；这里按 meta 文件路径缓存 2 秒，
    /// 保存 / 重置 / 回滚写 meta 后立即失效，保证版本提示仍然及时。
    /// </summary>
    public static class CoopVersionCache
    {
        public sealed class Snapshot
        {
            public int N;
            public int Size;
            public string LastSnum = "";
            public string LastSname = "";
            public string Time = "";
        }

        private const long TtlMs = 2000;
        private const int MaxEntries = 500;

        private sealed class Entry
        {
            public Snapshot Snap;
            public long At;
        }

        private static readonly object Sync = new object();
        private static readonly Dictionary<string, Entry> Map =
            new Dictionary<string, Entry>(StringComparer.OrdinalIgnoreCase);
        private static long _hits;
        private static long _misses;

        /// <summary>读取版本信息：命中缓存直接返回副本，未命中或已过期时读一次文件。</summary>
        public static Snapshot Get(string metaPath)
        {
            if (string.IsNullOrEmpty(metaPath)) return new Snapshot();
            long now = NowMs();
            lock (Sync)
            {
                Entry hit;
                if (Map.TryGetValue(metaPath, out hit) && now - hit.At <= TtlMs)
                {
                    _hits++;
                    return Clone(hit.Snap);
                }
            }

            Snapshot snap = ReadMetaFile(metaPath);
            lock (Sync)
            {
                _misses++;
                Entry e = new Entry();
                e.Snap = snap;
                e.At = NowMs();
                Map[metaPath] = e;
                if (Map.Count > MaxEntries) Prune(now);
                return Clone(snap);
            }
        }

        /// <summary>meta 文件被写入后调用，让下一次心跳立刻读到新版本号。</summary>
        public static void Invalidate(string metaPath)
        {
            if (string.IsNullOrEmpty(metaPath)) return;
            lock (Sync)
            {
                Map.Remove(metaPath);
            }
        }

        /// <summary>诊断统计：缓存条目数、命中次数、读盘次数。</summary>
        public static string StatsJson()
        {
            lock (Sync)
            {
                return "{\"size\":" + Map.Count + ",\"hits\":" + _hits + ",\"misses\":" + _misses + ",\"ttlMs\":" + TtlMs + "}";
            }
        }

        private static void Prune(long now)
        {
            List<string> dead = new List<string>();
            foreach (KeyValuePair<string, Entry> kv in Map)
            {
                if (now - kv.Value.At > 60000) dead.Add(kv.Key);
            }
            foreach (string key in dead) Map.Remove(key);
        }

        private static Snapshot Clone(Snapshot src)
        {
            Snapshot s = new Snapshot();
            if (src != null)
            {
                s.N = src.N;
                s.Size = src.Size;
                s.LastSnum = src.LastSnum;
                s.LastSname = src.LastSname;
                s.Time = src.Time;
            }
            return s;
        }

        private static Snapshot ReadMetaFile(string metaPath)
        {
            Snapshot s = new Snapshot();
            try
            {
                if (!File.Exists(metaPath)) return s;
                string text = File.ReadAllText(metaPath);
                Match m = Regex.Match(text, "\"version\"\\s*:\\s*(\\d+)");
                if (m.Success)
                {
                    int v;
                    if (int.TryParse(m.Groups[1].Value, out v)) s.N = v;
                }
                m = Regex.Match(text, "\"size\"\\s*:\\s*(\\d+)");
                if (m.Success)
                {
                    int sz;
                    if (int.TryParse(m.Groups[1].Value, out sz)) s.Size = sz;
                }
                s.LastSnum = JsonValueText(text, "lastSnum");
                s.LastSname = JsonValueText(text, "lastSname");
                s.Time = JsonValueText(text, "lastTime");
            }
            catch
            {
            }
            return s;
        }

        /// <summary>meta 是扁平 JSON，取一个字符串字段的文本值（兼容 \uXXXX 转义的中文）。</summary>
        private static string JsonValueText(string json, string key)
        {
            Match m = Regex.Match(json, "\"" + Regex.Escape(key) + "\"\\s*:\\s*\"((?:\\\\.|[^\"\\\\])*)\"");
            if (!m.Success) return "";
            string raw = m.Groups[1].Value;
            try
            {
                return Regex.Unescape(raw);
            }
            catch
            {
                return raw;
            }
        }

        private static long NowMs()
        {
            return (DateTime.UtcNow.Ticks - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).Ticks) / 10000L;
        }
    }
}
