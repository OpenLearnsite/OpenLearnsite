using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Newtonsoft.Json.Linq;

namespace LearnSite.Common
{
    /// <summary>
    /// 组长区间分工（D2）：在活动目录下用 _g{组号}.assign.json 记录每位组员负责的表格区域，
    /// 保存时只接受本人分工区域内的改动，区域外保留服务器上的最新内容。
    /// 文件格式：{"by":"学号","byName":"姓名","time":"...","ranges":{"学号":[{"sheet":"Sheet1","r":0,"c":0,"r2":9,"c2":3}]}}
    /// 坐标为 0 基的单元格下标。
    /// </summary>
    public static class CoopAssign
    {
        public const string DefaultSheet = "Sheet1";
        private const int MaxRangesPerMember = 50;

        public sealed class CellRange
        {
            public string Sheet = DefaultSheet;
            public int R;
            public int C;
            public int R2;
            public int C2;

            public bool SameSheet(string sheet)
            {
                return string.Equals(Sheet, sheet ?? "", StringComparison.OrdinalIgnoreCase);
            }

            public bool ContainsCell(int r, int c)
            {
                return r >= R && r <= R2 && c >= C && c <= C2;
            }

            public bool ContainsRow(int r)
            {
                return r >= R && r <= R2;
            }

            public bool ContainsCol(int c)
            {
                return c >= C && c <= C2;
            }

            public bool ContainsRegion(int r1, int c1, int r2, int c2)
            {
                return r1 >= R && r2 <= R2 && c1 >= C && c2 <= C2;
            }
        }

        public sealed class Assignment
        {
            public string By = "";
            public string ByName = "";
            public string Time = "";
            public Dictionary<string, List<CellRange>> Ranges =
                new Dictionary<string, List<CellRange>>(StringComparer.OrdinalIgnoreCase);
        }

        public static string PathFor(string dir, int gid)
        {
            return Path.Combine(dir, "_g" + gid + ".assign.json");
        }

        /// <summary>读取分工配置；没有配置或内容损坏时返回 null。</summary>
        public static Assignment Read(string dir, int gid)
        {
            try
            {
                string path = PathFor(dir, gid);
                if (!File.Exists(path)) return null;
                string json = File.ReadAllText(path, Encoding.UTF8);
                if (string.IsNullOrEmpty(json)) return null;
                JObject jo = JObject.Parse(json);
                Assignment a = new Assignment();
                a.By = Str(jo["by"]);
                a.ByName = Str(jo["byName"]);
                a.Time = Str(jo["time"]);
                JObject ranges = jo["ranges"] as JObject;
                if (ranges != null)
                {
                    foreach (JProperty p in ranges.Properties())
                    {
                        JArray arr = p.Value as JArray;
                        if (arr == null) continue;
                        List<CellRange> list = new List<CellRange>();
                        foreach (JToken t in arr)
                        {
                            JObject ro = t as JObject;
                            if (ro == null) continue;
                            CellRange cr = new CellRange();
                            string sheet = Str(ro["sheet"]).Trim();
                            cr.Sheet = sheet.Length > 0 ? sheet : DefaultSheet;
                            cr.R = IntOf(ro["r"]);
                            cr.C = IntOf(ro["c"]);
                            cr.R2 = IntOf(ro["r2"]);
                            cr.C2 = IntOf(ro["c2"]);
                            if (cr.R < 0 || cr.C < 0) continue;
                            if (cr.R2 < cr.R) cr.R2 = cr.R;
                            if (cr.C2 < cr.C) cr.C2 = cr.C;
                            list.Add(cr);
                        }
                        if (list.Count > 0) a.Ranges[p.Name] = list;
                    }
                }
                return a;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>取某位组员的负责区域；没有分工或该成员未被分配时返回 null（表示不限制）。</summary>
        public static List<CellRange> RangesFor(string dir, int gid, string snum)
        {
            if (string.IsNullOrEmpty(snum)) return null;
            Assignment a = Read(dir, gid);
            if (a == null) return null;
            foreach (KeyValuePair<string, List<CellRange>> kv in a.Ranges)
            {
                if (string.Equals(kv.Key, snum.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    return kv.Value != null && kv.Value.Count > 0 ? kv.Value : null;
                }
            }
            return null;
        }

        /// <summary>保存分工；全部为空时删除分工文件（等价于清除分工）。</summary>
        public static bool Save(string dir, int gid, Dictionary<string, List<CellRange>> ranges,
            string by, string byName, out string error)
        {
            error = null;
            try
            {
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                string path = PathFor(dir, gid);
                bool any = false;
                JObject rs = new JObject();
                if (ranges != null)
                {
                    foreach (KeyValuePair<string, List<CellRange>> kv in ranges)
                    {
                        string snum = (kv.Key ?? "").Trim();
                        if (snum.Length == 0 || kv.Value == null || kv.Value.Count == 0) continue;
                        JArray arr = new JArray();
                        foreach (CellRange cr in kv.Value)
                        {
                            JObject o = new JObject();
                            o["sheet"] = string.IsNullOrEmpty(cr.Sheet) ? DefaultSheet : cr.Sheet;
                            o["r"] = cr.R;
                            o["c"] = cr.C;
                            o["r2"] = cr.R2;
                            o["c2"] = cr.C2;
                            arr.Add(o);
                        }
                        rs[snum] = arr;
                        any = true;
                    }
                }
                if (!any)
                {
                    if (File.Exists(path)) File.Delete(path);
                    return true;
                }
                JObject jo = new JObject();
                jo["by"] = by ?? "";
                jo["byName"] = byName ?? "";
                jo["time"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                jo["ranges"] = rs;
                byte[] bytes = Encoding.UTF8.GetBytes(jo.ToString(Newtonsoft.Json.Formatting.None));
                string temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
                File.WriteAllBytes(temp, bytes);
                if (File.Exists(path)) File.Delete(path);
                File.Move(temp, path);
                return true;
            }
            catch (Exception ex)
            {
                error = "保存分工失败：" + ex.Message;
                return false;
            }
        }

        /// <summary>把区域列表转成便于展示的文本，如 ["Sheet1!A1:C10", "Sheet1!E1:F5"]。</summary>
        public static List<string> Labels(List<CellRange> ranges)
        {
            List<string> labels = new List<string>();
            if (ranges == null) return labels;
            foreach (CellRange cr in ranges) labels.Add(Label(cr));
            return labels;
        }

        public static string Label(CellRange cr)
        {
            string body = ColumnName(cr.C) + (cr.R + 1);
            if (cr.R != cr.R2 || cr.C != cr.C2)
            {
                body += ":" + ColumnName(cr.C2) + (cr.R2 + 1);
            }
            return (string.IsNullOrEmpty(cr.Sheet) ? DefaultSheet : cr.Sheet) + "!" + body;
        }

        /// <summary>解析一组区域文本：支持 A1:C10、Sheet1!A1:C10，多个用逗号/分号/换行分隔。</summary>
        public static bool TryParseList(string text, out List<CellRange> ranges, out string error)
        {
            ranges = new List<CellRange>();
            error = null;
            if (text == null || text.Trim().Length == 0) return true;

            string normalized = text
                .Replace('，', ',').Replace('；', ',').Replace(';', ',')
                .Replace('、', ',').Replace('\r', ',').Replace('\n', ',');
            string[] parts = normalized.Split(',');
            foreach (string raw in parts)
            {
                string token = raw == null ? "" : raw.Trim();
                if (token.Length == 0) continue;
                if (ranges.Count >= MaxRangesPerMember)
                {
                    error = "区域数量过多，最多填写 " + MaxRangesPerMember + " 个";
                    return false;
                }
                CellRange cr;
                if (!TryParseOne(token, out cr, out error)) return false;
                ranges.Add(cr);
            }
            return true;
        }

        private static bool TryParseOne(string token, out CellRange range, out string error)
        {
            range = null;
            error = null;
            string body = token;
            string sheet = DefaultSheet;
            int bang = body.LastIndexOf('!');
            if (bang >= 0)
            {
                sheet = body.Substring(0, bang).Trim().Trim('\'');
                if (sheet.Length == 0) sheet = DefaultSheet;
                body = body.Substring(bang + 1).Trim();
            }
            if (body.Length == 0)
            {
                error = "区域格式不正确：" + token + "（示例：A1:C10 或 Sheet1!A1:C10）";
                return false;
            }
            string[] ends = body.Split(':');
            if (ends.Length > 2)
            {
                error = "区域格式不正确：" + token + "（示例：A1:C10 或 Sheet1!A1:C10）";
                return false;
            }
            int r1, c1, r2, c2;
            if (!TryParseCell(ends[0], out r1, out c1))
            {
                error = "区域格式不正确：" + token + "（示例：A1:C10 或 Sheet1!A1:C10）";
                return false;
            }
            if (ends.Length == 2)
            {
                if (!TryParseCell(ends[1], out r2, out c2))
                {
                    error = "区域格式不正确：" + token + "（示例：A1:C10 或 Sheet1!A1:C10）";
                    return false;
                }
            }
            else
            {
                r2 = r1;
                c2 = c1;
            }
            CellRange cr = new CellRange();
            cr.Sheet = sheet;
            cr.R = Math.Min(r1, r2);
            cr.R2 = Math.Max(r1, r2);
            cr.C = Math.Min(c1, c2);
            cr.C2 = Math.Max(c1, c2);
            range = cr;
            return true;
        }

        private static bool TryParseCell(string text, out int rowIndex, out int colIndex)
        {
            rowIndex = 0;
            colIndex = 0;
            string s = (text ?? "").Trim();
            if (s.Length < 2 || s.Length > 10) return false;
            int i = 0;
            while (i < s.Length && char.IsLetter(s[i])) i++;
            if (i == 0 || i == s.Length) return false;
            string letters = s.Substring(0, i);
            string digits = s.Substring(i);
            int col;
            if (!TryColIndex(letters, out col)) return false;
            int row;
            if (!int.TryParse(digits, out row)) return false;
            if (row < 1 || row > 1048576) return false;
            rowIndex = row - 1;
            colIndex = col;
            return true;
        }

        private static bool TryColIndex(string letters, out int index)
        {
            index = 0;
            if (string.IsNullOrEmpty(letters) || letters.Length > 3) return false;
            foreach (char raw in letters.ToUpperInvariant())
            {
                if (raw < 'A' || raw > 'Z') return false;
                index = index * 26 + (raw - 'A' + 1);
                if (index > 16384) return false;
            }
            index -= 1;
            return index >= 0;
        }

        private static string ColumnName(int colIndex)
        {
            string col = "";
            int c = colIndex + 1;
            while (c > 0)
            {
                int m = (c - 1) % 26;
                col = (char)('A' + m) + col;
                c = (c - 1) / 26;
            }
            return col;
        }

        private static string Str(JToken token)
        {
            if (token == null) return "";
            return token.Type == JTokenType.String ? (string)token : token.ToString();
        }

        private static int IntOf(JToken token)
        {
            if (token == null) return 0;
            int v;
            if (int.TryParse(token.ToString(), out v)) return v;
            return 0;
        }
    }
}
