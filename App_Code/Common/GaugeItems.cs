using System;
using System.Collections.Generic;
using System.Data;

namespace LearnSite.Common
{
    /// <summary>
    /// 环节评价 · 条目与档位的公共口径。
    ///
    /// 为什么必须共用这一份实现：
    ///   GaugeFeedback.Fselect 存的是「序号:档位」，形如 "1:3|2:2|3:1"，
    ///   其中「序号」= 条目在本环节自评列表中的第几条（从 1 起）。
    ///   学生端卡片（student/controls/GaugePanel.ascx.cs）与教师端查看页
    ///   （teacher/gaugeshow.aspx.cs）都要按**完全相同**的顺序重取条目，
    ///   否则序号会错位 —— 老师看到的档位就不是学生选的那一条。
    ///   所以取条目、解析明细这两个动作一律走这里，两边都不许自己实现。
    /// </summary>
    public static class GaugeItems
    {
        /// <summary>自评档位取值（分值高的在前，与界面顺序一致）</summary>
        public static readonly int[] LevelValues = new int[] { 3, 2, 1 };

        /// <summary>自评档位文案，与 <see cref="LevelValues"/> 一一对应</summary>
        public static readonly string[] LevelLabels = new string[] { "完全做到", "大部分做到", "需要加油" };

        /// <summary>单条最高档（满分 = 条目数 × 该值）</summary>
        public const int LevelMax = 3;

        /// <summary>
        /// 组内互评「建议」在 Fselect 里的片段前缀。
        ///
        /// 为什么塞进 Fselect 而不是新开一列：GaugeFeedback 表没有文本列，而 Fselect 的既有
        /// 约定就是「|」分隔的片段串。建议写成最后一个片段，形如：
        ///     1:3|2:2|3:1|N:你在画三角形时先试了边长，这个方法很聪明
        /// 解析端（<see cref="ParseSelect"/>）要求每个片段恰好一段「序号:档位」且档位在 1..3，
        /// 所以 "N:…" 天然被忽略，计分不受影响。档位片段在前、建议在后，
        /// 触到 500 字符上限时被截掉的是建议，不会破坏计分。
        /// </summary>
        public const string NotePrefix = "N:";

        /// <summary>
        /// 取某环节的**自评条目正文**（按显示顺序，已剥掉行首的【素养维度】前缀）。
        ///
        /// ⚠️ 显示侧一律用这个（学生端环节自评面板、整课评价填写页、教师端查看页、
        ///    教师端展开区）；要带维度前缀的原文请用 <see cref="LoadSelfItemsRaw"/>。
        ///    2026-09-29 修：v22 首版这里返回的是原文，导致学生端会把「【计算思维】…」
        ///    连同方括号一起显示出来（GaugeDim 里的注释曾错误地声称已剥过）。
        /// </summary>
        public static List<string> LoadSelfItems(LearnSite.Model.GaugeTask task)
        {
            return Plain(LoadSelfItemsRaw(task));
        }

        /// <summary>
        /// 取某环节的自评条目**原文**（保留行首的【素养维度】前缀）。
        /// 只有取数层（GaugeCidReport.AccumulateDims / AddPicks）解析维度时才该用这个。
        /// 优先取 GaugeTask.TselfGid 指向的量规库条目（GaugeItem.Mitem）；
        /// 没有量规时退回 GaugeTask.TselfItems（一行一条的自定义单项）。
        /// 读不到任何条目时返回空列表（调用方据此决定不渲染）。
        /// </summary>
        public static List<string> LoadSelfItemsRaw(LearnSite.Model.GaugeTask task)
        {
            return LoadItemsRaw(task == null ? 0 : (task.TselfGid.HasValue ? task.TselfGid.Value : 0),
                task == null ? null : task.TselfItems);
        }

        /// <summary>
        /// 取某环节的**组内互评条目正文**（已剥前缀）。
        /// 优先 TpeerGid 量规 → 其次 TpeerItems 自定义；两者都空时**沿用自评条目**
        /// —— 必须与取数层口径一致：GaugeCidReport 里也是
        /// 「PeerItemCount &lt;= 0 就取 SelfItemCount」，否则两端的折算满分会对不上。
        /// </summary>
        public static List<string> LoadPeerItems(LearnSite.Model.GaugeTask task)
        {
            if (task == null)
            {
                return new List<string>();
            }
            List<string> list = Plain(LoadPeerItemsRaw(task));
            if (list.Count == 0)
            {
                list = LoadSelfItems(task);
            }
            return list;
        }

        /// <summary>组内互评条目**原文**（保留【维度】前缀）。口径同 <see cref="LoadSelfItemsRaw"/>。</summary>
        public static List<string> LoadPeerItemsRaw(LearnSite.Model.GaugeTask task)
        {
            if (task == null)
            {
                return new List<string>();
            }
            List<string> list = LoadItemsRaw(
                task.TpeerGid.HasValue ? task.TpeerGid.Value : 0, task.TpeerItems);
            if (list.Count == 0)
            {
                list = LoadSelfItemsRaw(task);
            }
            return list;
        }

        /// <summary>
        /// 按「量规优先、自定义兜底」取条目**原文**（保留【维度】前缀）。
        /// 取数层（GaugeCidReport）也用这个 —— 全站只有这一份实现，避免口径漂移。
        /// </summary>
        public static List<string> LoadItemsRaw(int gid, string customItems)
        {
            List<string> list = new List<string>();

            if (gid > 0)
            {
                try
                {
                    DataSet ds = new LearnSite.BLL.GaugeItem().GetListMgid(gid.ToString());
                    if (ds != null && ds.Tables.Count > 0)
                    {
                        foreach (DataRow row in ds.Tables[0].Rows)
                        {
                            string mitem = row["Mitem"] == null ? string.Empty : row["Mitem"].ToString().Trim();
                            if (mitem.Length > 0)
                            {
                                list.Add(mitem);
                            }
                        }
                    }
                }
                catch
                {
                    // 量规读取失败则退回自定义单项
                }
            }

            if (list.Count == 0 && !string.IsNullOrEmpty(customItems))
            {
                foreach (string line in customItems.Replace("\r\n", "\n").Replace("\r", "\n").Split('\n'))
                {
                    string v = (line ?? string.Empty).Trim();
                    if (v.Length > 0)
                    {
                        list.Add(v);
                    }
                }
            }

            return list;
        }

        /// <summary>
        /// 逐条剥掉行首的【素养维度】前缀。
        /// 条目数不变（没有标记的行原样返回）—— 显示侧的「N 项 / 满分 = 条目数 × 3」靠这个对齐。
        /// </summary>
        private static List<string> Plain(List<string> raw)
        {
            List<string> list = new List<string>();
            if (raw == null)
            {
                return list;
            }
            foreach (string s in raw)
            {
                list.Add(GaugeDim.StripLine(s));
            }
            return list;
        }

        /// <summary>把「序号 → 档位」拼成 Fselect 片段串："1:3|2:2"（序号升序）</summary>
        public static string BuildSelect(Dictionary<int, int> picked)
        {
            if (picked == null || picked.Count == 0)
            {
                return string.Empty;
            }
            List<int> keys = new List<int>(picked.Keys);
            keys.Sort();
            List<string> parts = new List<string>();
            foreach (int k in keys)
            {
                int lv = picked[k];
                if (k > 0 && lv >= 1 && lv <= LevelMax)
                {
                    parts.Add(k.ToString() + ":" + lv.ToString());
                }
            }
            return string.Join("|", parts.ToArray());
        }

        /// <summary>
        /// 把建议文字作为 "N:…" 片段追加到 Fselect 末尾。
        /// 建议里的「|」会被换成全角「｜」，换行压成空格 —— 否则会破坏片段分隔。
        /// 文字为空时原样返回。
        /// </summary>
        public static string AppendNote(string fselect, string note)
        {
            string text = CleanNote(note);
            if (text.Length == 0)
            {
                return fselect == null ? string.Empty : fselect;
            }
            string basePart = fselect == null ? string.Empty : fselect.Trim();
            if (basePart.Length == 0)
            {
                return NotePrefix + text;
            }
            return basePart + "|" + NotePrefix + text;
        }

        /// <summary>
        /// 取回建议文字。片段以 "N:" 开头，其后全部算正文（不在冒号处再切，
        /// 这样建议里出现「3:2」之类的半角冒号也不会丢字）。没有则返回空串。
        /// </summary>
        public static string ParseNote(string fselect)
        {
            if (string.IsNullOrEmpty(fselect))
            {
                return string.Empty;
            }
            foreach (string part in fselect.Split('|'))
            {
                string s = (part ?? string.Empty).Trim();
                if (s.Length > NotePrefix.Length && s.StartsWith(NotePrefix, StringComparison.Ordinal))
                {
                    return s.Substring(NotePrefix.Length).Trim();
                }
            }
            return string.Empty;
        }

        /// <summary>
        /// 建议正文清洗：去换行、去首尾空白，「|」换全角，长度上限 400 字。
        /// 400 是给档位片段留足空间后取的安全值（Fselect 列宽 500）。
        /// </summary>
        public static string CleanNote(string note)
        {
            if (string.IsNullOrEmpty(note))
            {
                return string.Empty;
            }
            string s = note.Replace("\r", " ").Replace("\n", " ").Replace("|", "｜").Trim();
            if (s.Length > 400)
            {
                s = s.Substring(0, 400).Trim();
            }
            return s;
        }

        /// <summary>
        /// 解析 "1:3|2:2|3:1" 形式的自评明细为「序号 → 档位」。
        /// 非法片段直接跳过，不抛异常。
        /// </summary>
        public static Dictionary<int, int> ParseSelect(string fselect)
        {
            Dictionary<int, int> map = new Dictionary<int, int>();
            if (string.IsNullOrEmpty(fselect))
            {
                return map;
            }

            foreach (string part in fselect.Split('|'))
            {
                string s = (part ?? string.Empty).Trim();
                if (s.Length == 0)
                {
                    continue;
                }
                string[] kv = s.Split(':');
                if (kv.Length != 2)
                {
                    continue;
                }
                int idx;
                int lv;
                if (int.TryParse(kv[0], out idx) && int.TryParse(kv[1], out lv)
                    && idx > 0 && lv >= 1 && lv <= LevelMax)
                {
                    map[idx] = lv;
                }
            }
            return map;
        }

        /// <summary>Fselect 里所有「序号:档位」的档位合计（非法片段与 "N:建议" 都会被跳过）</summary>
        public static int SumSelect(string fselect)
        {
            int sum = 0;
            Dictionary<int, int> map = ParseSelect(fselect);
            foreach (KeyValuePair<int, int> kv in map)
            {
                sum += kv.Value;
            }
            return sum;
        }

        /// <summary>档位文案；未知档位返回空串</summary>
        public static string LevelLabel(int level)
        {
            for (int i = 0; i < LevelValues.Length; i++)
            {
                if (LevelValues[i] == level)
                {
                    return LevelLabels[i];
                }
            }
            return string.Empty;
        }

        /// <summary>档位对应的样式修饰名（lv3 / lv2 / lv1）；未知返回空串</summary>
        public static string LevelClass(int level)
        {
            if (level >= LevelMax)
            {
                return "lv3";
            }
            if (level == 2)
            {
                return "lv2";
            }
            if (level == 1)
            {
                return "lv1";
            }
            return string.Empty;
        }
    }
}
