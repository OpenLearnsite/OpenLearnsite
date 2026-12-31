using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;
using ICSharpCode.SharpZipLib.Zip;

namespace LearnSite.Common
{
    /// <summary>
    /// 文字文档（docx）三方合并（与表格 CoopMerge 对应）：
    /// 以 base 版本为基准，把客户端提交版相对 base 的改动合入服务器最新版。
    /// 合并粒度是正文块（段落、表格等）：
    /// - 双方改的是不同块：两边的改动都保留；
    /// - 双方各自新增段落：按各自位置插入，同一位置都新增时组员内容在前、我的内容在后；
    /// - 双方改了同一块：默认保留组员（服务器）版本并回报重叠位置，preferClient=true 时用我的版本；
    /// - 只修改 word/document.xml，其余 zip 条目原样保留，样式、页眉页脚、已有图片等不受影响。
    /// </summary>
    public static class CoopDocxMerge
    {
        private const string W_NS = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";
        private const string R_NS = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
        private const int MaxBlocks = 1500;

        public static bool TryMerge(string dir, int gid, int baseVersion, byte[] incoming, bool preferClient,
            out byte[] merged, out int applied, out List<string> overlaps, out string error)
        {
            merged = null;
            applied = 0;
            overlaps = new List<string>();
            error = null;

            if (incoming == null || incoming.Length == 0)
            {
                error = "没有收到要合并的文档内容。";
                return false;
            }
            string serverPath = Path.Combine(dir, "_g" + gid + ".docx");
            if (!File.Exists(serverPath))
            {
                error = "服务器上还没有这份文档，无法合并。";
                return false;
            }
            string basePath = Path.Combine(dir, "_g" + gid + ".v" + baseVersion + ".docx");
            bool hasBase = File.Exists(basePath);
            if (!hasBase && baseVersion > 0)
            {
                error = "缺少第 " + baseVersion + " 版的快照，无法比较改动。";
                return false;
            }

            try
            {
                ZipBag srvBag = ReadZip(File.ReadAllBytes(serverPath));
                ZipBag cliBag = ReadZip(incoming);

                byte[] srvDocBytes;
                byte[] cliDocBytes;
                if (!srvBag.TryGet("word/document.xml", out srvDocBytes)
                    || !cliBag.TryGet("word/document.xml", out cliDocBytes))
                {
                    error = "文档结构不完整，无法自动合并。";
                    return false;
                }

                XmlDocument srvDoc = LoadXml(srvDocBytes);
                XmlDocument cliDoc = LoadXml(cliDocBytes);
                XmlDocument basDoc;
                if (hasBase)
                {
                    byte[] basDocBytes;
                    ZipBag basBag = ReadZip(File.ReadAllBytes(basePath));
                    if (!basBag.TryGet("word/document.xml", out basDocBytes))
                    {
                        error = "文档结构不完整，无法自动合并。";
                        return false;
                    }
                    basDoc = LoadXml(basDocBytes);
                }
                else
                {
                    // 没有基准快照（首个版本保存前打开的页面）：按空文档处理，双方内容都作为新增块保留
                    basDoc = new XmlDocument();
                    XmlElement wRoot = basDoc.CreateElement("w", "document", W_NS);
                    XmlElement wBody = basDoc.CreateElement("w", "body", W_NS);
                    wRoot.AppendChild(wBody);
                    basDoc.AppendChild(wRoot);
                }

                XmlElement srvBody = FindBody(srvDoc);
                XmlElement cliBody = FindBody(cliDoc);
                XmlElement basBody = FindBody(basDoc);
                if (srvBody == null || cliBody == null || basBody == null)
                {
                    error = "文档结构不完整，无法自动合并。";
                    return false;
                }

                XmlElement srvSect;
                XmlElement cliSect;
                XmlElement basSect;
                List<XmlElement> srvBlocks = BodyBlocks(srvBody, out srvSect);
                List<XmlElement> cliBlocks = BodyBlocks(cliBody, out cliSect);
                List<XmlElement> basBlocks = BodyBlocks(basBody, out basSect);

                if (basBlocks.Count > MaxBlocks || srvBlocks.Count > MaxBlocks || cliBlocks.Count > MaxBlocks)
                {
                    error = "文档段落过多，暂不支持自动合并，请选择载入最新版或仍然覆盖。";
                    return false;
                }

                List<string> basSig = Signatures(basBlocks);
                List<string> srvSig = Signatures(srvBlocks);
                List<string> cliSig = Signatures(cliBlocks);

                List<int[]> srvPairs = LcsPairs(basSig, srvSig);
                List<int[]> cliPairs = LcsPairs(basSig, cliSig);

                List<Hunk> srvHunks = BuildHunks(basSig.Count, srvSig.Count, srvPairs);
                List<Hunk> cliHunks = BuildHunks(basSig.Count, cliSig.Count, cliPairs);

                int baseCount = basSig.Count;
                List<string> labels = BlockLabels(basBlocks);

                Hunk[] srvByBase = new Hunk[baseCount];
                Hunk[] cliByBase = new Hunk[baseCount];
                List<Hunk>[] srvIns = new List<Hunk>[baseCount + 1];
                List<Hunk>[] cliIns = new List<Hunk>[baseCount + 1];
                for (int i = 0; i <= baseCount; i++)
                {
                    srvIns[i] = new List<Hunk>();
                    cliIns[i] = new List<Hunk>();
                }
                foreach (Hunk h in srvHunks) PlaceHunk(h, srvByBase, srvIns);
                foreach (Hunk h in cliHunks) PlaceHunk(h, cliByBase, cliIns);

                int[] srvKept = new int[baseCount];
                for (int i = 0; i < baseCount; i++) srvKept[i] = -1;
                foreach (int[] p in srvPairs) srvKept[p[0]] = p[1];

                // 双方改到同一块：记录重叠位置，并按策略决定保留谁
                HashSet<string> seenOverlap = new HashSet<string>();
                foreach (Hunk c in cliHunks)
                {
                    if (c.IsInsert) continue;
                    bool conflict = false;
                    for (int i = c.BaseStart; i < c.BaseEnd; i++)
                    {
                        Hunk s = srvByBase[i];
                        if (s == null) continue;
                        if (SameHunkChange(c, s, cliSig, srvSig)) continue;
                        conflict = true;
                        string label = i < labels.Count ? labels[i] : ("第" + (i + 1) + "段");
                        if (seenOverlap.Add(label)) overlaps.Add(label);
                    }
                    if (!conflict) continue;
                    if (preferClient)
                    {
                        for (int i = c.BaseStart; i < c.BaseEnd; i++)
                        {
                            Hunk s = srvByBase[i];
                            if (s != null) s.Dropped = true;
                        }
                    }
                    else
                    {
                        c.Dropped = true;
                    }
                }

                // 按 base 顺序拼出合并结果
                List<MergeBlock> output = new List<MergeBlock>();
                for (int i = 0; i <= baseCount; i++)
                {
                    foreach (Hunk h in srvIns[i]) EmitHunk(h, false, srvBlocks, cliBlocks, output, ref applied);
                    foreach (Hunk h in cliIns[i]) EmitHunk(h, true, srvBlocks, cliBlocks, output, ref applied);

                    if (i == baseCount) break;

                    Hunk sH = srvByBase[i];
                    Hunk cH = cliByBase[i];
                    if (sH != null && !sH.Dropped)
                    {
                        if (sH.BaseStart == i) EmitHunk(sH, false, srvBlocks, cliBlocks, output, ref applied);
                    }
                    else if (cH != null && !cH.Dropped)
                    {
                        if (cH.BaseStart == i)
                        {
                            EmitHunk(cH, true, srvBlocks, cliBlocks, output, ref applied);
                            applied += cH.BaseEnd - cH.BaseStart;
                        }
                    }
                    else
                    {
                        int si = srvKept[i];
                        if (si >= 0) output.Add(new MergeBlock(srvBlocks[si], false));
                    }
                }

                // 重建服务器文档的 body：保留服务器的节属性 sectPr
                XmlNode serverSect = srvSect;
                while (srvBody.HasChildNodes) srvBody.RemoveChild(srvBody.FirstChild);
                foreach (MergeBlock mb in output)
                {
                    XmlNode node = mb.FromClient ? srvDoc.ImportNode(mb.Node, true) : mb.Node;
                    srvBody.AppendChild(node);
                }
                if (serverSect != null) srvBody.AppendChild(serverSect);
                else if (cliSect != null) srvBody.AppendChild(srvDoc.ImportNode(cliSect, true));

                srvBag.Map["word/document.xml"] = SaveXml(srvDoc);
                merged = WriteZip(srvBag);
                return true;
            }
            catch (MergeAbortException ex)
            {
                error = ex.Message;
                return false;
            }
            catch
            {
                error = "文字文档解析失败，无法自动合并，请选择载入最新版或仍然覆盖。";
                return false;
            }
        }

        /* ------------------------------------------------------------ 合并核心 */

        private sealed class Hunk
        {
            public int BaseStart;
            public int BaseEnd;
            public int OtherStart;
            public int OtherEnd;
            public bool Dropped;
            public bool IsInsert { get { return BaseStart == BaseEnd; } }
        }

        private sealed class MergeBlock
        {
            public XmlNode Node;
            public bool FromClient;
            public MergeBlock(XmlNode node, bool fromClient)
            {
                Node = node;
                FromClient = fromClient;
            }
        }

        private sealed class MergeAbortException : Exception
        {
            public MergeAbortException(string message) : base(message) { }
        }

        private static void PlaceHunk(Hunk h, Hunk[] byBase, List<Hunk>[] inserts)
        {
            if (h.IsInsert)
            {
                int at = h.BaseStart;
                if (at < 0) at = 0;
                if (at >= inserts.Length) at = inserts.Length - 1;
                inserts[at].Add(h);
            }
            else
            {
                for (int i = h.BaseStart; i < h.BaseEnd && i < byBase.Length; i++)
                {
                    if (i >= 0) byBase[i] = h;
                }
            }
        }

        private static void EmitHunk(Hunk h, bool fromClient, List<XmlElement> srvBlocks, List<XmlElement> cliBlocks,
            List<MergeBlock> output, ref int applied)
        {
            List<XmlElement> src = fromClient ? cliBlocks : srvBlocks;
            int changed = 0;
            for (int j = h.OtherStart; j < h.OtherEnd; j++)
            {
                if (j < 0 || j >= src.Count) continue;
                XmlElement el = src[j];
                if (fromClient && HasRelationshipRef(el))
                {
                    throw new MergeAbortException("合并内容包含图片、链接等对象，暂不支持自动合并，请选择载入最新版或仍然覆盖。");
                }
                output.Add(new MergeBlock(el, fromClient));
                changed++;
            }
            if (fromClient && h.IsInsert)
            {
                // 纯新增：按写出的块数计数；删除/替换由调用方按改到的 base 块数补充
                applied += changed;
            }
        }

        private static bool SameHunkChange(Hunk a, Hunk b, List<string> aSig, List<string> bSig)
        {
            if (a.BaseStart != b.BaseStart || a.BaseEnd != b.BaseEnd) return false;
            int alen = a.OtherEnd - a.OtherStart;
            int blen = b.OtherEnd - b.OtherStart;
            if (alen != blen) return false;
            for (int k = 0; k < alen; k++)
            {
                int ai = a.OtherStart + k;
                int bi = b.OtherStart + k;
                if (ai < 0 || ai >= aSig.Count || bi < 0 || bi >= bSig.Count) return false;
                if (!string.Equals(aSig[ai], bSig[bi], StringComparison.Ordinal)) return false;
            }
            return true;
        }

        private static List<Hunk> BuildHunks(int baseCount, int otherCount, List<int[]> pairs)
        {
            List<Hunk> hunks = new List<Hunk>();
            int pb = -1;
            int po = -1;
            for (int k = 0; k <= pairs.Count; k++)
            {
                int cb = (k < pairs.Count) ? pairs[k][0] : baseCount;
                int co = (k < pairs.Count) ? pairs[k][1] : otherCount;
                int bs = pb + 1;
                int be = cb;
                int os = po + 1;
                int oe = co;
                if (be > bs || oe > os)
                {
                    Hunk h = new Hunk();
                    h.BaseStart = bs;
                    h.BaseEnd = be;
                    h.OtherStart = os;
                    h.OtherEnd = oe;
                    hunks.Add(h);
                }
                if (k < pairs.Count)
                {
                    pb = cb;
                    po = co;
                }
            }
            return hunks;
        }

        /// <summary>最长公共子序列，返回 (base 下标, 另一版本下标) 配对。</summary>
        private static List<int[]> LcsPairs(List<string> a, List<string> b)
        {
            List<int[]> pairs = new List<int[]>();
            int m = a.Count;
            int n = b.Count;
            if (m == 0 || n == 0) return pairs;
            int[,] dp = new int[m + 1, n + 1];
            for (int i = m - 1; i >= 0; i--)
            {
                for (int j = n - 1; j >= 0; j--)
                {
                    if (string.Equals(a[i], b[j], StringComparison.Ordinal)) dp[i, j] = dp[i + 1, j + 1] + 1;
                    else dp[i, j] = Math.Max(dp[i + 1, j], dp[i, j + 1]);
                }
            }
            int x = 0;
            int y = 0;
            while (x < m && y < n)
            {
                if (string.Equals(a[x], b[y], StringComparison.Ordinal))
                {
                    pairs.Add(new int[] { x, y });
                    x++;
                    y++;
                }
                else if (dp[x + 1, y] >= dp[x, y + 1])
                {
                    x++;
                }
                else
                {
                    y++;
                }
            }
            return pairs;
        }

        /* ---------------------------------------------------------- XML 与文本 */

        private static XmlDocument LoadXml(byte[] bytes)
        {
            XmlDocument doc = new XmlDocument();
            doc.PreserveWhitespace = true;
            doc.XmlResolver = null;
            using (MemoryStream ms = new MemoryStream(bytes))
            {
                doc.Load(ms);
            }
            return doc;
        }

        private static byte[] SaveXml(XmlDocument doc)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                doc.Save(ms);
                return ms.ToArray();
            }
        }

        private static XmlElement FindBody(XmlDocument doc)
        {
            if (doc == null || doc.DocumentElement == null) return null;
            return FindBodyElement(doc.DocumentElement);
        }

        private static XmlElement FindBodyElement(XmlElement el)
        {
            if (el.LocalName == "body" && el.NamespaceURI == W_NS) return el;
            foreach (XmlNode child in el.ChildNodes)
            {
                XmlElement ce = child as XmlElement;
                if (ce == null) continue;
                XmlElement found = FindBodyElement(ce);
                if (found != null) return found;
            }
            return null;
        }

        private static List<XmlElement> BodyBlocks(XmlElement body, out XmlElement sectPr)
        {
            List<XmlElement> blocks = new List<XmlElement>();
            sectPr = null;
            foreach (XmlNode node in body.ChildNodes)
            {
                XmlElement el = node as XmlElement;
                if (el == null) continue;
                if (el.LocalName == "sectPr" && el.NamespaceURI == W_NS)
                {
                    sectPr = el;
                    continue;
                }
                blocks.Add(el);
            }
            return blocks;
        }

        private static List<string> Signatures(List<XmlElement> blocks)
        {
            List<string> sigs = new List<string>(blocks.Count);
            foreach (XmlElement el in blocks)
            {
                StringBuilder sb = new StringBuilder();
                AppendSignature(el, sb);
                sigs.Add(sb.ToString());
            }
            return sigs;
        }

        /// <summary>
        /// 把块元素转成稳定的签名字符串：忽略命名空间声明与 Word 易变的修订/段落标识属性，
        /// 属性按名称排序，元素递归展开并保留文本。内容相同的段落签名相同。
        /// </summary>
        private static void AppendSignature(XmlElement el, StringBuilder sb)
        {
            sb.Append('<').Append(el.LocalName).Append('|').Append(el.NamespaceURI).Append(' ');
            List<XmlAttribute> attrs = new List<XmlAttribute>();
            if (el.Attributes != null)
            {
                foreach (XmlAttribute a in el.Attributes)
                {
                    if (a.Prefix == "xmlns" || a.Name == "xmlns") continue;
                    if (IsVolatileAttr(a)) continue;
                    attrs.Add(a);
                }
            }
            attrs.Sort(delegate(XmlAttribute x, XmlAttribute y)
            {
                int c = string.CompareOrdinal(x.LocalName, y.LocalName);
                if (c != 0) return c;
                return string.CompareOrdinal(x.NamespaceURI, y.NamespaceURI);
            });
            foreach (XmlAttribute a in attrs)
            {
                sb.Append(a.LocalName).Append('=').Append(a.Value).Append(';');
            }
            sb.Append('>');
            foreach (XmlNode child in el.ChildNodes)
            {
                XmlElement ce = child as XmlElement;
                if (ce != null)
                {
                    AppendSignature(ce, sb);
                }
                else if (child.NodeType == XmlNodeType.Text || child.NodeType == XmlNodeType.CDATA)
                {
                    sb.Append('t').Append(child.Value);
                }
            }
            sb.Append("</>");
        }

        private static bool IsVolatileAttr(XmlAttribute a)
        {
            string ln = a.LocalName;
            if (ln.StartsWith("rsid", StringComparison.OrdinalIgnoreCase)) return true;
            return ln == "paraId" || ln == "textId" || ln == "anchorId" || ln == "editId";
        }

        private static bool HasRelationshipRef(XmlNode node)
        {
            if (node.Attributes != null)
            {
                foreach (XmlAttribute a in node.Attributes)
                {
                    if (a.NamespaceURI == R_NS && (a.LocalName == "embed" || a.LocalName == "link" || a.LocalName == "id"))
                    {
                        return true;
                    }
                }
            }
            foreach (XmlNode child in node.ChildNodes)
            {
                if (child.NodeType == XmlNodeType.Element && HasRelationshipRef(child)) return true;
            }
            return false;
        }

        private static List<string> BlockLabels(List<XmlElement> blocks)
        {
            List<string> labels = new List<string>(blocks.Count);
            int para = 0;
            int table = 0;
            for (int i = 0; i < blocks.Count; i++)
            {
                XmlElement el = blocks[i];
                if (el.LocalName == "p")
                {
                    para++;
                    string text = (el.InnerText == null ? "" : el.InnerText).Trim();
                    if (text.Length > 14) text = text.Substring(0, 14) + "…";
                    labels.Add(text.Length == 0 ? ("第" + para + "段") : ("第" + para + "段「" + text + "」"));
                }
                else if (el.LocalName == "tbl")
                {
                    table++;
                    labels.Add("第" + table + "个表格");
                }
                else
                {
                    labels.Add("第" + (i + 1) + "个块");
                }
            }
            return labels;
        }

        /* ------------------------------------------------------------ ZIP 读写 */

        private sealed class ZipBag
        {
            public readonly List<string> Order = new List<string>();
            public readonly Dictionary<string, byte[]> Map = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);

            public bool TryGet(string name, out byte[] data)
            {
                return Map.TryGetValue(name, out data);
            }
        }

        private static ZipBag ReadZip(byte[] zipBytes)
        {
            ZipBag bag = new ZipBag();
            using (MemoryStream ms = new MemoryStream(zipBytes))
            using (ZipInputStream zis = new ZipInputStream(ms))
            {
                ZipEntry entry;
                while ((entry = zis.GetNextEntry()) != null)
                {
                    string name = entry.Name == null ? "" : entry.Name.Replace('\\', '/');
                    if (name.Length == 0 || name.EndsWith("/")) continue;
                    using (MemoryStream item = new MemoryStream())
                    {
                        byte[] buf = new byte[8192];
                        int n;
                        while ((n = zis.Read(buf, 0, buf.Length)) > 0) item.Write(buf, 0, n);
                        if (!bag.Map.ContainsKey(name)) bag.Order.Add(name);
                        bag.Map[name] = item.ToArray();
                    }
                }
            }
            return bag;
        }

        private static byte[] WriteZip(ZipBag bag)
        {
            byte[] result;
            using (MemoryStream outMs = new MemoryStream())
            {
                using (ZipOutputStream zos = new ZipOutputStream(outMs))
                {
                    zos.SetLevel(6);
                    foreach (string name in bag.Order)
                    {
                        byte[] data;
                        if (!bag.Map.TryGetValue(name, out data)) continue;
                        ZipEntry ze = new ZipEntry(name);
                        ze.DateTime = DateTime.Now;
                        zos.PutNextEntry(ze);
                        zos.Write(data, 0, data.Length);
                        zos.CloseEntry();
                    }
                    zos.Finish();
                    result = outMs.ToArray();
                }
            }
            return result;
        }
    }
}
