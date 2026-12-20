using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json.Linq;

namespace LearnSite.ChatServer
{
    /// <summary>
    /// 文本操作片段：retain 保留原文，insert 插入文本，delete 删除原文
    /// </summary>
    public class MdOpPart
    {
        public const int KindRetain = 1;
        public const int KindInsert = 2;
        public const int KindDelete = 3;

        public int Kind;
        public int Count;
        public string Text;

        public static MdOpPart Retain(int count)
        {
            return new MdOpPart { Kind = KindRetain, Count = count };
        }

        public static MdOpPart Delete(int count)
        {
            return new MdOpPart { Kind = KindDelete, Count = count };
        }

        public static MdOpPart Insert(string text)
        {
            return new MdOpPart { Kind = KindInsert, Text = text == null ? "" : text };
        }
    }

    /// <summary>
    /// Markdown 小组协作文本 OT：
    /// 传输格式为 JSON 数组，正整数 = retain，负整数 = delete，字符串 = insert。
    /// 例如 [5,"abc",-2,3] 表示保留 5 个字符、插入 "abc"、删除 2 个字符、再保留 3 个字符。
    /// </summary>
    public static class MarkdownOt
    {
        /// <summary>解析传输格式；格式不合法时返回 null</summary>
        public static List<MdOpPart> Parse(JArray array, out string error)
        {
            error = "";
            var list = new List<MdOpPart>();
            if (array == null)
            {
                error = "缺少操作内容";
                return null;
            }
            foreach (JToken token in array)
            {
                if (token.Type == JTokenType.String)
                {
                    string text = (string)token ?? "";
                    if (text.Length > 0) list.Add(MdOpPart.Insert(text));
                }
                else if (token.Type == JTokenType.Integer)
                {
                    int n = (int)token;
                    if (n > 0) list.Add(MdOpPart.Retain(n));
                    else if (n < 0) list.Add(MdOpPart.Delete(-n));
                }
                else
                {
                    error = "存在无法识别的操作片段";
                    return null;
                }
            }
            return Normalize(list, -1, out error);
        }

        /// <summary>
        /// 合并相邻片段、校验数量，并在 baseLength &gt;= 0 时补齐末尾隐式保留。
        /// </summary>
        public static List<MdOpPart> Normalize(List<MdOpPart> op, int baseLength, out string error)
        {
            error = "";
            var result = new List<MdOpPart>();
            if (op == null) return result;

            int covered = 0;
            for (int i = 0; i < op.Count; i++)
            {
                MdOpPart p = op[i];
                if (p == null) continue;
                if (p.Kind == MdOpPart.KindInsert)
                {
                    if (string.IsNullOrEmpty(p.Text)) continue;
                    MdOpPart last = result.Count > 0 ? result[result.Count - 1] : null;
                    if (last != null && last.Kind == MdOpPart.KindInsert)
                    {
                        last.Text = last.Text + p.Text;
                    }
                    else
                    {
                        result.Add(MdOpPart.Insert(p.Text));
                    }
                }
                else if (p.Kind == MdOpPart.KindRetain || p.Kind == MdOpPart.KindDelete)
                {
                    if (p.Count < 0)
                    {
                        error = "操作片段长度不能为负数";
                        return null;
                    }
                    if (p.Count == 0) continue;
                    if (p.Kind == MdOpPart.KindRetain || p.Kind == MdOpPart.KindDelete) covered += p.Count;
                    if (baseLength >= 0 && covered > baseLength)
                    {
                        error = "操作超出文档长度";
                        return null;
                    }
                    MdOpPart last = result.Count > 0 ? result[result.Count - 1] : null;
                    if (last != null && last.Kind == p.Kind)
                    {
                        last.Count += p.Count;
                    }
                    else
                    {
                        result.Add(p.Kind == MdOpPart.KindRetain ? MdOpPart.Retain(p.Count) : MdOpPart.Delete(p.Count));
                    }
                }
                else
                {
                    error = "未知的操作片段";
                    return null;
                }
            }

            if (baseLength >= 0)
            {
                if (covered > baseLength)
                {
                    error = "操作超出文档长度";
                    return null;
                }
                if (covered < baseLength)
                {
                    int tail = baseLength - covered;
                    MdOpPart last = result.Count > 0 ? result[result.Count - 1] : null;
                    if (last != null && last.Kind == MdOpPart.KindRetain)
                    {
                        last.Count += tail;
                    }
                    else
                    {
                        result.Add(MdOpPart.Retain(tail));
                    }
                }
            }
            return result;
        }

        /// <summary>把操作应用到文档，失败返回 null</summary>
        public static string Apply(string doc, List<MdOpPart> op)
        {
            string result;
            if (!TryApply(doc, op, out result)) return null;
            return result;
        }

        public static bool TryApply(string doc, List<MdOpPart> op, out string result)
        {
            result = null;
            if (doc == null) doc = "";
            if (op == null)
            {
                result = doc;
                return true;
            }
            var sb = new StringBuilder(doc.Length + 32);
            int pos = 0;
            for (int i = 0; i < op.Count; i++)
            {
                MdOpPart p = op[i];
                if (p == null) continue;
                if (p.Kind == MdOpPart.KindInsert)
                {
                    sb.Append(p.Text);
                }
                else if (p.Kind == MdOpPart.KindRetain)
                {
                    if (p.Count < 0 || pos + p.Count > doc.Length) return false;
                    sb.Append(doc, pos, p.Count);
                    pos += p.Count;
                }
                else if (p.Kind == MdOpPart.KindDelete)
                {
                    if (p.Count < 0 || pos + p.Count > doc.Length) return false;
                    pos += p.Count;
                }
                else
                {
                    return false;
                }
            }
            if (pos < doc.Length)
            {
                // 未覆盖的尾部视为保留
                sb.Append(doc, pos, doc.Length - pos);
            }
            result = sb.ToString();
            return true;
        }

        /// <summary>
        /// 对两个基于同一文档的并发操作做变换，返回 [a', b']：
        /// a' 可应用到执行 b 之后的文档，b' 可应用到执行 a 之后的文档。
        /// </summary>
        public static List<List<MdOpPart>> Transform(List<MdOpPart> opA, List<MdOpPart> opB)
        {
            var workA = Clone(opA);
            var workB = Clone(opB);
            var outA = new List<MdOpPart>();
            var outB = new List<MdOpPart>();

            int guard = 0;
            while ((workA.Count > 0 || workB.Count > 0) && guard < 100000)
            {
                guard++;
                if (workA.Count > 0 && workA[0].Kind == MdOpPart.KindInsert)
                {
                    string txt = workA[0].Text ?? "";
                    AddInsert(outA, txt);
                    AddRetain(outB, txt.Length);
                    workA.RemoveAt(0);
                    continue;
                }
                if (workB.Count > 0 && workB[0].Kind == MdOpPart.KindInsert)
                {
                    string txt = workB[0].Text ?? "";
                    AddRetain(outA, txt.Length);
                    AddInsert(outB, txt);
                    workB.RemoveAt(0);
                    continue;
                }
                if (workA.Count == 0 || workB.Count == 0) break;

                MdOpPart pa = workA[0];
                MdOpPart pb = workB[0];
                bool delA = pa.Kind == MdOpPart.KindDelete;
                bool delB = pb.Kind == MdOpPart.KindDelete;
                int m = Math.Min(pa.Count, pb.Count);
                if (m <= 0)
                {
                    // 防御：避免零长度片段导致死循环
                    if (pa.Count <= 0) workA.RemoveAt(0);
                    if (pb.Count <= 0) workB.RemoveAt(0);
                    continue;
                }

                if (delA && delB)
                {
                    // 同一段文字被双方删除：重叠部分抵消，不再输出
                }
                else if (delA && !delB)
                {
                    // A 删除、B 保留：B 侧已删除的文字无需再保留
                    AddDelete(outA, m);
                }
                else if (!delA && delB)
                {
                    // A 保留、B 删除：A 侧已删除的文字无需再保留
                    AddDelete(outB, m);
                }
                else
                {
                    AddRetain(outA, m);
                    AddRetain(outB, m);
                }

                pa.Count -= m;
                pb.Count -= m;
                if (pa.Count <= 0) workA.RemoveAt(0);
                if (pb.Count <= 0) workB.RemoveAt(0);
            }

            var result = new List<List<MdOpPart>>();
            result.Add(outA);
            result.Add(outB);
            return result;
        }

        /// <summary>比较新旧文本，生成覆盖全文的操作</summary>
        public static List<MdOpPart> Diff(string oldText, string newText)
        {
            if (oldText == null) oldText = "";
            if (newText == null) newText = "";
            if (string.Equals(oldText, newText, StringComparison.Ordinal))
            {
                return new List<MdOpPart> { MdOpPart.Retain(oldText.Length) };
            }

            int oldLen = oldText.Length;
            int newLen = newText.Length;
            int prefix = 0;
            int maxPrefix = Math.Min(oldLen, newLen);
            while (prefix < maxPrefix && oldText[prefix] == newText[prefix]) prefix++;

            int suffix = 0;
            while (suffix < oldLen - prefix && suffix < newLen - prefix &&
                   oldText[oldLen - 1 - suffix] == newText[newLen - 1 - suffix])
            {
                suffix++;
            }

            int oldMid = oldLen - prefix - suffix;
            int newMid = newLen - prefix - suffix;

            var op = new List<MdOpPart>();
            if (prefix > 0) op.Add(MdOpPart.Retain(prefix));
            if (oldMid > 0) op.Add(MdOpPart.Delete(oldMid));
            if (newMid > 0) op.Add(MdOpPart.Insert(newText.Substring(prefix, newMid)));
            if (suffix > 0) op.Add(MdOpPart.Retain(suffix));
            return op;
        }

        /// <summary>序列化为传输用 JSON 数组</summary>
        public static JArray ToJson(List<MdOpPart> op)
        {
            var arr = new JArray();
            if (op == null) return arr;
            for (int i = 0; i < op.Count; i++)
            {
                MdOpPart p = op[i];
                if (p == null) continue;
                if (p.Kind == MdOpPart.KindInsert)
                {
                    if (!string.IsNullOrEmpty(p.Text)) arr.Add(p.Text);
                }
                else if (p.Kind == MdOpPart.KindRetain)
                {
                    if (p.Count > 0) arr.Add(p.Count);
                }
                else if (p.Kind == MdOpPart.KindDelete)
                {
                    if (p.Count > 0) arr.Add(-p.Count);
                }
            }
            return arr;
        }

        private static List<MdOpPart> Clone(List<MdOpPart> op)
        {
            var list = new List<MdOpPart>();
            if (op == null) return list;
            for (int i = 0; i < op.Count; i++)
            {
                MdOpPart p = op[i];
                if (p == null) continue;
                if (p.Kind == MdOpPart.KindInsert)
                {
                    if (!string.IsNullOrEmpty(p.Text)) list.Add(MdOpPart.Insert(p.Text));
                }
                else if (p.Count > 0)
                {
                    list.Add(p.Kind == MdOpPart.KindRetain ? MdOpPart.Retain(p.Count) : MdOpPart.Delete(p.Count));
                }
            }
            return list;
        }

        private static void AddInsert(List<MdOpPart> list, string text)
        {
            if (string.IsNullOrEmpty(text)) return;
            if (list.Count > 0 && list[list.Count - 1].Kind == MdOpPart.KindInsert)
            {
                list[list.Count - 1].Text += text;
            }
            else
            {
                list.Add(MdOpPart.Insert(text));
            }
        }

        private static void AddRetain(List<MdOpPart> list, int count)
        {
            if (count <= 0) return;
            if (list.Count > 0 && list[list.Count - 1].Kind == MdOpPart.KindRetain)
            {
                list[list.Count - 1].Count += count;
            }
            else
            {
                list.Add(MdOpPart.Retain(count));
            }
        }

        private static void AddDelete(List<MdOpPart> list, int count)
        {
            if (count <= 0) return;
            if (list.Count > 0 && list[list.Count - 1].Kind == MdOpPart.KindDelete)
            {
                list[list.Count - 1].Count += count;
            }
            else
            {
                list.Add(MdOpPart.Delete(count));
            }
        }
    }
}
