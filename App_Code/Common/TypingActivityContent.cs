using System;
using System.Collections.Generic;
using System.Text;

namespace LearnSite.Common
{
    /// <summary>
    /// 打字活动内容解析：把配置（题库引用或自拟文本）解析为可直接下发给学生页的条目列表。
    /// 题库直接复用平台已有的三张表，不复制内容：
    ///   英文单词 → English(Eword / Emeaning)
    ///   中文词语 → Chinese(Ntitle / Ncontent 拼音)
    ///   中文短文 → Typer(Ttitle / Tcontent)
    /// </summary>
    public static class TypingActivityContent
    {
        public static List<TypingActivityItem> Resolve(TypingActivityConfig config)
        {
            if (config == null)
            {
                return new List<TypingActivityItem>();
            }

            List<TypingActivityItem> items = new List<TypingActivityItem>();
            if (TypingActivityConfig.NormalizeSource(config.Source) == TypingActivityConfig.SourceBank)
            {
                items = LoadFromBank(config);
            }

            if (items.Count == 0)
            {
                items = TypingActivityConfig.ParseCustomText(config.Text);
            }

            return items;
        }

        /// <summary>要照打的总字符数（英文不含空格与换行，中文按字计）</summary>
        public static int CountTargetChars(List<TypingActivityItem> items)
        {
            int total = 0;
            if (items == null)
            {
                return total;
            }

            for (int i = 0; i < items.Count; i++)
            {
                total += CountChars(items[i] == null ? String.Empty : items[i].Content);
            }
            return total;
        }

        public static int CountChars(string content)
        {
            if (String.IsNullOrEmpty(content))
            {
                return 0;
            }

            int count = 0;
            for (int i = 0; i < content.Length; i++)
            {
                char c = content[i];
                if (c == ' ' || c == '\r' || c == '\n' || c == '\t' || c == '\u3000')
                {
                    continue;
                }
                count++;
            }
            return count;
        }

        public static string BuildPreviewText(List<TypingActivityItem> items, int maxItems, int maxChars)
        {
            if (items == null || items.Count == 0)
            {
                return String.Empty;
            }

            StringBuilder sb = new StringBuilder();
            int used = 0;
            for (int i = 0; i < items.Count && i < maxItems; i++)
            {
                TypingActivityItem item = items[i];
                if (item == null)
                {
                    continue;
                }

                string line = item.Content;
                if (!String.IsNullOrEmpty(item.Note))
                {
                    line = line + "（" + item.Note + "）";
                }

                if (used > 0 && used + line.Length > maxChars)
                {
                    sb.Append(" …");
                    break;
                }

                if (sb.Length > 0)
                {
                    sb.Append("、");
                }
                sb.Append(line);
                used += line.Length;
            }

            if (items.Count > maxItems && !sb.ToString().EndsWith("…"))
            {
                sb.Append(" …");
            }
            return sb.ToString();
        }

        private static List<TypingActivityItem> LoadFromBank(TypingActivityConfig config)
        {
            List<TypingActivityItem> items = new List<TypingActivityItem>();
            int[] ids = config.GetIdArray();
            if (ids.Length == 0)
            {
                return items;
            }

            string mode = TypingActivityConfig.NormalizeMode(config.Mode);

            try
            {
                if (mode == TypingActivityConfig.ModeEnWord)
                {
                    LearnSite.BLL.English bll = new LearnSite.BLL.English();
                    List<LearnSite.Model.English> list = bll.GetModelList(BuildInWhere("Eid", ids));
                    Dictionary<int, string> map = new Dictionary<int, string>();
                    for (int i = 0; i < list.Count; i++)
                    {
                        if (list[i] != null)
                        {
                            map[list[i].Eid] = TypingActivityConfig.ToPlainContent(list[i].Eword)
                                + "|" + TypingActivityConfig.ToPlainNote(list[i].Emeaning);
                        }
                    }
                    items = ToItems(map, ids);
                }
                else if (mode == TypingActivityConfig.ModeCnWord)
                {
                    LearnSite.BLL.Chinese bll = new LearnSite.BLL.Chinese();
                    List<LearnSite.Model.Chinese> list = bll.GetModelList(BuildInWhere("Nid", ids));
                    Dictionary<int, string> map = new Dictionary<int, string>();
                    for (int i = 0; i < list.Count; i++)
                    {
                        if (list[i] != null)
                        {
                            map[list[i].Nid] = TypingActivityConfig.ToPlainContent(list[i].Ntitle)
                                + "|" + TypingActivityConfig.ToPlainNote(list[i].Ncontent);
                        }
                    }
                    items = ToItems(map, ids);
                }
                else if (mode == TypingActivityConfig.ModeCnText)
                {
                    LearnSite.BLL.Typer bll = new LearnSite.BLL.Typer();
                    List<LearnSite.Model.Typer> list = bll.GetModelList(BuildInWhere("Tid", ids));
                    Dictionary<int, string> map = new Dictionary<int, string>();
                    for (int i = 0; i < list.Count; i++)
                    {
                        if (list[i] != null)
                        {
                            map[list[i].Tid] = TypingActivityConfig.ToPlainContent(list[i].Tcontent) + "|";
                        }
                    }
                    items = ToItems(map, ids);
                }
            }
            catch
            {
                items = new List<TypingActivityItem>();
            }

            return items;
        }

        private static string BuildInWhere(string column, int[] ids)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(column);
            sb.Append(" in (");
            for (int i = 0; i < ids.Length; i++)
            {
                if (i > 0)
                {
                    sb.Append(",");
                }
                sb.Append(ids[i].ToString());
            }
            sb.Append(")");
            return sb.ToString();
        }

        private static List<TypingActivityItem> ToItems(Dictionary<int, string> map, int[] ids)
        {
            List<TypingActivityItem> items = new List<TypingActivityItem>();
            for (int i = 0; i < ids.Length; i++)
            {
                string value;
                if (!map.TryGetValue(ids[i], out value))
                {
                    continue;
                }

                List<TypingActivityItem> one = TypingActivityConfig.ParseCustomText(value);
                if (one.Count > 0)
                {
                    items.Add(one[0]);
                }
            }
            return items;
        }
    }
}
