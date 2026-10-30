using System;
using System.Collections.Generic;
using System.Text;

namespace LearnSite.Common
{
    /// <summary>
    /// 素养维度 · 解析 / 剥离 / 组合（学生端、教师端、取数层共用这一份）。
    ///
    /// 约定：维度写在条目正文最前面，用方括号包住 ——
    ///     【计算思维】我能说清自己是怎么想、怎么做的。
    ///   规则：只认**行首**；【】与 [] 都认；标签 1~12 字；一条只取第一个标签；
    ///        没有标记 = 未归类（不进雷达图，但**不影响学生填写与计分**）。
    ///
    /// 为什么用文本前缀而不是给表加列：
    ///   整课评价的条目存在 GaugeTask.TselfItems / TpeerItems（自由文本，TselfGid=0），
    ///   量规库条目存在 GaugeItem.Mitem —— 三个字段本来就存在，加前缀即可一次覆盖
    ///   两条来源，**零表结构改动**。（原方案「给 GaugeItem 加 Mdim」覆盖不到主线，已作废。）
    ///
    /// 显示侧一律先 Strip 再渲染：学生端与教师端看到的还是正文，不会有方括号。
    /// </summary>
    public static class GaugeDim
    {
        /// <summary>维度名最长字数，超出按未归类处理</summary>
        public const int MaxNameLen = 12;

        /// <summary>
        /// 候选维度：{ 名称, 类别, 释义 }。设置页的多选框按这个渲染。
        /// 「核心素养」= 信息科技四大核心素养；「课堂表现」= 浙江综合评价里其余几项。
        /// </summary>
        public static readonly string[][] Catalog = new string[][]
        {
            new string[] { "信息意识", "核心素养", "能判断信息可不可靠、知道该去哪儿找" },
            new string[] { "计算思维", "核心素养", "能把问题拆开，说清自己的思路和步骤" },
            new string[] { "数字化学习与创新", "核心素养", "会用工具做出东西，愿意改出新做法" },
            new string[] { "信息社会责任", "核心素养", "守规则、尊重他人作品与隐私" },
            new string[] { "学习态度", "课堂表现", "准备充分、进入状态快、认真听完" },
            new string[] { "小组参与程度", "课堂表现", "承担任务、提出想法、配合他人" },
            new string[] { "知识掌握", "课堂表现", "说得清关键概念与结论" },
            new string[] { "技能熟练", "课堂表现", "操作能独立完成、动作到位" },
            new string[] { "认知发展", "课堂表现", "能把方法迁移到没见过的题上" }
        };

        /// <summary>读配置里的轴清单（已清洗：去掉空项与超长项、去重、保持原顺序）</summary>
        public static List<string> Axes()
        {
            return SplitAxes(LearnSite.Common.GaugeConfig.RadarAxes);
        }

        /// <summary>把「逗号分隔的轴清单」拆成列表（兼容中英文逗号 / 分号 / 竖线）</summary>
        public static List<string> SplitAxes(string raw)
        {
            List<string> list = new List<string>();
            if (string.IsNullOrEmpty(raw))
            {
                return list;
            }
            string[] parts = raw.Split(new char[] { ',', '，', ';', '；', '|' });
            foreach (string p in parts)
            {
                string v = p == null ? string.Empty : p.Trim();
                if (v.Length == 0 || v.Length > MaxNameLen)
                {
                    continue;
                }
                if (!list.Contains(v))
                {
                    list.Add(v);
                }
            }
            return list;
        }

        /// <summary>把轴清单列表拼回配置字符串</summary>
        public static string JoinAxes(List<string> axes)
        {
            if (axes == null || axes.Count == 0)
            {
                return string.Empty;
            }
            return string.Join(",", axes.ToArray());
        }

        /// <summary>该维度名是否在启用的轴清单里</summary>
        public static bool InAxes(string dim, List<string> axes)
        {
            if (string.IsNullOrEmpty(dim) || axes == null)
            {
                return false;
            }
            return axes.Contains(dim.Trim());
        }

        /// <summary>
        /// 解析一行文本的维度标记。
        /// 返回维度名；没有合法标记时返回空串。
        /// <paramref name="body"/> 输出剥掉前缀后的正文（无标记时原样返回）。
        /// </summary>
        public static string ParseTag(string line, out string body)
        {
            string s = line == null ? string.Empty : line.Trim();
            body = s;
            if (s.Length < 3)
            {
                return string.Empty;
            }

            char close;
            if (s[0] == '【')
            {
                close = '】';
            }
            else if (s[0] == '[')
            {
                close = ']';
            }
            else
            {
                return string.Empty;
            }

            int i = s.IndexOf(close, 1);
            if (i < 2)
            {
                return string.Empty;
            }
            string dim = s.Substring(1, i - 1).Trim();
            if (dim.Length == 0 || dim.Length > MaxNameLen)
            {
                return string.Empty;
            }
            string rest = s.Substring(i + 1).Trim();
            if (rest.Length == 0)
            {
                // 只有标签没有正文 → 当作未归类，避免把空条目录进雷达
                return string.Empty;
            }
            body = rest;
            return dim;
        }

        /// <summary>只取维度名（不需要正文时用）</summary>
        public static string TagOf(string line)
        {
            string body;
            return ParseTag(line, out body);
        }

        /// <summary>剥掉一行的维度前缀</summary>
        public static string StripLine(string line)
        {
            string body;
            ParseTag(line, out body);
            return body;
        }

        /// <summary>
        /// 剥掉多行文本里每行的维度前缀（空行丢弃，换行统一成 \n）。
        /// ⚠️ GaugeItems.LoadSelfItems / LoadPeerItems 的返回值**已经剥过**（v23 起），
        ///    显示侧直接拿去渲染即可；只有直接读原始字段（GaugeTask.TselfItems /
        ///    GaugeItem.Mitem / GaugeFeedback 里的文本）时才需要显式调用。
        ///    要带前缀的原文用 GaugeItems.LoadSelfItemsRaw / LoadPeerItemsRaw / LoadItemsRaw。
        /// </summary>
        public static string Strip(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return string.Empty;
            }
            string[] lines = text.Replace("\r\n", "\n").Replace("\r", "\n").Split('\n');
            StringBuilder sb = new StringBuilder();
            foreach (string line in lines)
            {
                string v = StripLine(line);
                if (v.Length == 0)
                {
                    continue;
                }
                if (sb.Length > 0)
                {
                    sb.Append("\n");
                }
                sb.Append(v);
            }
            return sb.ToString();
        }

        /// <summary>把多行文本拆成条目列表（每行剥前缀、去空行）</summary>
        public static List<string> Split(string text)
        {
            List<string> list = new List<string>();
            if (string.IsNullOrEmpty(text))
            {
                return list;
            }
            string[] lines = text.Replace("\r\n", "\n").Replace("\r", "\n").Split('\n');
            foreach (string line in lines)
            {
                string v = StripLine(line);
                if (v.Length > 0)
                {
                    list.Add(v);
                }
            }
            return list;
        }

        /// <summary>把多行文本拆成「维度 + 正文」序列（维度为空串表示未归类）</summary>
        public static List<string[]> SplitTagged(string text)
        {
            List<string[]> list = new List<string[]>();
            if (string.IsNullOrEmpty(text))
            {
                return list;
            }
            string[] lines = text.Replace("\r\n", "\n").Replace("\r", "\n").Split('\n');
            foreach (string line in lines)
            {
                string body;
                string dim = ParseTag(line, out body);
                if (body.Length == 0)
                {
                    continue;
                }
                list.Add(new string[] { dim, body });
            }
            return list;
        }

        /// <summary>拼一行：维度为空则只返回正文（未归类）</summary>
        public static string Compose(string dim, string body)
        {
            string b = body == null ? string.Empty : body.Trim();
            string d = dim == null ? string.Empty : dim.Trim();
            if (d.Length == 0)
            {
                return b;
            }
            return "【" + d + "】" + b;
        }

        /// <summary>把「维度 + 正文」序列拼成多行文本（跳过正文为空的行）</summary>
        public static string ComposeLines(List<string[]> items)
        {
            if (items == null || items.Count == 0)
            {
                return string.Empty;
            }
            StringBuilder sb = new StringBuilder();
            foreach (string[] it in items)
            {
                if (it == null || it.Length < 2)
                {
                    continue;
                }
                string b = it[1] == null ? string.Empty : it[1].Trim();
                if (b.Length == 0)
                {
                    continue;
                }
                if (sb.Length > 0)
                {
                    sb.Append("\n");
                }
                sb.Append(Compose(it[0], b));
            }
            return sb.ToString();
        }

        /// <summary>候选维度的释义（未收录的返回空串）</summary>
        public static string Desc(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return string.Empty;
            }
            string n = name.Trim();
            foreach (string[] row in Catalog)
            {
                if (row[0] == n)
                {
                    return row[2];
                }
            }
            return string.Empty;
        }

        /// <summary>候选维度的类别（未收录的返回「自定义」）</summary>
        public static string Category(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return "自定义";
            }
            string n = name.Trim();
            foreach (string[] row in Catalog)
            {
                if (row[0] == n)
                {
                    return row[1];
                }
            }
            return "自定义";
        }
    }
}
