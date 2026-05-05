using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace LearnSite.ChatServer
{
    /// <summary>
    /// Trie 敏感词过滤器，支持中文和英文
    /// </summary>
    public class SensitiveFilter
    {
        private TrieNode _root = new TrieNode();
        private readonly object _lock = new object();

        public int WordCount { get; private set; }

        /// <summary>
        /// 从文件加载敏感词列表（每行一个）
        /// </summary>
        public void LoadFromFile(string path)
        {
            if (!File.Exists(path)) return;
            lock (_lock)
            {
                foreach (var line in File.ReadAllLines(path, Encoding.UTF8))
                {
                    var word = line.Trim();
                    if (!string.IsNullOrEmpty(word) && !word.StartsWith("#"))
                        AddWord(word);
                }
            }
        }

        /// <summary>
        /// 添加一个敏感词
        /// </summary>
        public void AddWord(string word)
        {
            lock (_lock)
            {
                var node = _root;
                foreach (char c in word)
                {
                    if (!node.Children.ContainsKey(c))
                        node.Children[c] = new TrieNode();
                    node = node.Children[c];
                }
                node.IsEnd = true;
                node.Word = word;
                WordCount++;
            }
        }

        /// <summary>
        /// 检查文本是否包含敏感词
        /// </summary>
        public bool ContainsSensitive(string text)
        {
            return FindFirst(text) != null;
        }

        /// <summary>
        /// 返回第一个匹配的敏感词，无匹配返回 null
        /// </summary>
        public string FindFirst(string text)
        {
            if (string.IsNullOrEmpty(text)) return null;
            lock (_lock)
            {
                for (int i = 0; i < text.Length; i++)
                {
                    var node = _root;
                    for (int j = i; j < text.Length; j++)
                    {
                        if (!node.Children.TryGetValue(text[j], out node))
                            break;
                        if (node.IsEnd)
                            return node.Word;
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// 查找所有敏感词
        /// </summary>
        public List<string> FindAll(string text)
        {
            var result = new List<string>();
            if (string.IsNullOrEmpty(text)) return result;
            lock (_lock)
            {
                for (int i = 0; i < text.Length; i++)
                {
                    var node = _root;
                    for (int j = i; j < text.Length; j++)
                    {
                        if (!node.Children.TryGetValue(text[j], out node))
                            break;
                        if (node.IsEnd && !result.Contains(node.Word))
                            result.Add(node.Word);
                    }
                }
            }
            return result;
        }

        /// <summary>
        /// 将敏感词替换为 * 号
        /// </summary>
        public string Filter(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            lock (_lock)
            {
                var chars = text.ToCharArray();
                for (int i = 0; i < chars.Length; i++)
                {
                    var node = _root;
                    int matchEnd = -1;
                    for (int j = i; j < chars.Length; j++)
                    {
                        if (!node.Children.TryGetValue(chars[j], out node))
                            break;
                        if (node.IsEnd)
                            matchEnd = j;
                    }
                    if (matchEnd >= 0)
                    {
                        for (int k = i; k <= matchEnd; k++)
                            chars[k] = '*';
                        i = matchEnd;
                    }
                }
                return new string(chars);
            }
        }

        /// <summary>
        /// 返回过滤后的文本和命中的敏感词列表
        /// </summary>
        public FilterResult FilterWithResult(string text)
        {
            var hits = FindAll(text);
            var filtered = Filter(text);
            return new FilterResult { FilteredText = filtered, Hits = hits };
        }

        /// <summary>
        /// 获取所有已加载的敏感词
        /// </summary>
        public List<string> GetAllWords()
        {
            var words = new List<string>();
            lock (_lock)
            {
                CollectWords(_root, "", words);
            }
            words.Sort();
            return words;
        }

        private void CollectWords(TrieNode node, string prefix, List<string> result)
        {
            if (node.IsEnd) result.Add(prefix);
            foreach (var kv in node.Children)
                CollectWords(kv.Value, prefix + kv.Key, result);
        }

        /// <summary>
        /// 从 Trie 中移除一个敏感词（软删除）
        /// </summary>
        public bool RemoveWord(string word)
        {
            if (string.IsNullOrEmpty(word)) return false;
            lock (_lock)
            {
                var node = _root;
                foreach (char c in word)
                {
                    if (!node.Children.TryGetValue(c, out node))
                        return false;
                }
                if (node.IsEnd)
                {
                    node.IsEnd = false;
                    node.Word = null;
                    WordCount--;
                    return true;
                }
                return false;
            }
        }

        /// <summary>
        /// 清空所有敏感词并重新从文件加载
        /// </summary>
        public void ReloadFromFile(string path)
        {
            lock (_lock)
            {
                _root = new TrieNode();
                WordCount = 0;
            }
            LoadFromFile(path);
        }

        /// <summary>
        /// 将所有敏感词保存到文件（每行一个）
        /// </summary>
        public void SaveToFile(string path)
        {
            var words = GetAllWords();
            System.IO.File.WriteAllLines(path, words.ToArray(), System.Text.Encoding.UTF8);
        }

        class TrieNode
        {
            public Dictionary<char, TrieNode> Children = new Dictionary<char, TrieNode>();
            public bool IsEnd;
            public string Word;
        }

        public class FilterResult
        {
            public string FilteredText;
            public List<string> Hits;
        }
    }
}
