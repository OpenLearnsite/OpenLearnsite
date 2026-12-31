using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using ICSharpCode.SharpZipLib.Zip;

namespace LearnSite.Common
{
    /// <summary>
    /// 演示文稿（pptx）三方合并（与表格 CoopMerge、文字 CoopDocxMerge 对应）：
    /// 以 base 版本为基准，把客户端提交版相对 base 的改动合入服务器最新版。
    /// - 幻灯片序列按页做三方合并：双方各自新增/删除/修改不同页都能合并，同一位置都新增时组员页在前、我的页在后；
    /// - 双方改同一页时先尝试页内形状级合并（例如一人改标题、另一人改正文），改到不同形状则都保留；
    /// - 页内形状或整页格式冲突时，默认保留组员版本并回报重叠页码，preferClient=true 时用我的版本；
    /// - 组员新增的页用服务器包内原部件；我的页按需复制到服务器包并重排 presentation.xml 的页序与关系，
    ///   同时复制该页引用到的图片/音视频等媒体资源；图表、备注、内部页链接等复杂对象暂不支持自动合并，会提示选择载入最新版或仍然覆盖。
    /// </summary>
    public static class CoopPptxMerge
    {
        private const string P_NS = "http://schemas.openxmlformats.org/presentationml/2006/main";
        private const string A_NS = "http://schemas.openxmlformats.org/drawingml/2006/main";
        private const string R_NS = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
        private const string REL_NS = "http://schemas.openxmlformats.org/package/2006/relationships";
        private const string CT_NS = "http://schemas.openxmlformats.org/package/2006/content-types";
        private const string SLIDE_CT = "application/vnd.openxmlformats-officedocument.presentationml.slide+xml";
        private const int MaxSlides = 500;

        public static bool TryMerge(string dir, int gid, int baseVersion, byte[] incoming, bool preferClient,
            out byte[] merged, out int applied, out List<string> overlaps, out string error)
        {
            merged = null;
            applied = 0;
            overlaps = new List<string>();
            error = null;

            if (incoming == null || incoming.Length == 0)
            {
                error = "没有收到要合并的演示文稿内容。";
                return false;
            }
            string serverPath = Path.Combine(dir, "_g" + gid + ".pptx");
            if (!File.Exists(serverPath))
            {
                error = "服务器上还没有这份演示文稿，无法合并。";
                return false;
            }
            string basePath = Path.Combine(dir, "_g" + gid + ".v" + baseVersion + ".pptx");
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

                XmlDocument srvPresDoc, srvRelsDoc, cliPresDoc, cliRelsDoc;
                XmlElement srvSldIdLst, cliSldIdLst;
                List<SlideInfo> srvSlides = ParseSlides(srvBag, out srvPresDoc, out srvRelsDoc, out srvSldIdLst);
                List<SlideInfo> cliSlides = ParseSlides(cliBag, out cliPresDoc, out cliRelsDoc, out cliSldIdLst);
                List<SlideInfo> basSlides;
                if (hasBase)
                {
                    ZipBag basBag = ReadZip(File.ReadAllBytes(basePath));
                    XmlDocument basPresDoc, basRelsDoc;
                    XmlElement basSldIdLst;
                    basSlides = ParseSlides(basBag, out basPresDoc, out basRelsDoc, out basSldIdLst);
                }
                else
                {
                    // 没有基准快照（首个版本保存前打开的页面）：按空演示文稿处理，双方页面都作为新增页保留
                    basSlides = new List<SlideInfo>();
                }

                if (basSlides.Count > MaxSlides || srvSlides.Count > MaxSlides || cliSlides.Count > MaxSlides)
                {
                    error = "演示文稿页数过多，暂不支持自动合并，请选择载入最新版或仍然覆盖。";
                    return false;
                }

                List<string> basSig = Signatures(basSlides);
                List<string> srvSig = Signatures(srvSlides);
                List<string> cliSig = Signatures(cliSlides);

                List<int[]> srvPairs = LcsPairs(basSig, srvSig);
                List<int[]> cliPairs = LcsPairs(basSig, cliSig);
                List<Hunk> srvHunks = BuildHunks(basSig.Count, srvSig.Count, srvPairs);
                List<Hunk> cliHunks = BuildHunks(basSig.Count, cliSig.Count, cliPairs);

                int baseCount = basSig.Count;
                List<string> labels = SlideLabels(basSlides);

                Hunk[] srvByBase = new Hunk[baseCount];
                Hunk[] cliByBase = new Hunk[baseCount];
                List<Hunk>[] srvIns = NewHunkLists(baseCount);
                List<Hunk>[] cliIns = NewHunkLists(baseCount);
                foreach (Hunk h in srvHunks) PlaceHunk(h, srvByBase, srvIns);
                foreach (Hunk h in cliHunks) PlaceHunk(h, cliByBase, cliIns);

                int[] srvKept = new int[baseCount];
                for (int i = 0; i < baseCount; i++) srvKept[i] = -1;
                foreach (int[] p in srvPairs) srvKept[p[0]] = p[1];

                // 页内形状级合并结果（按 base 页下标）
                bool[] specialOk = new bool[baseCount];
                XmlDocument[] specialDoc = new XmlDocument[baseCount];
                int[] specialSrvIdx = new int[baseCount];
                bool[] specialApplied = new bool[baseCount];
                for (int i = 0; i < baseCount; i++) specialSrvIdx[i] = -1;

                HashSet<string> seenOverlap = new HashSet<string>();
                foreach (Hunk c in cliHunks)
                {
                    if (c.IsInsert) continue;
                    bool hasConflict = false;
                    for (int i = c.BaseStart; i < c.BaseEnd; i++)
                    {
                        Hunk s = srvByBase[i];
                        if (s == null) continue;
                        if (SameHunkChange(c, s, cliSig, srvSig)) continue;
                        hasConflict = true;
                        break;
                    }
                    if (!hasConflict) continue;

                    // 双方都只改了同一页：先尝试页内形状级合并
                    Hunk sOne = (c.BaseStart >= 0 && c.BaseStart < baseCount) ? srvByBase[c.BaseStart] : null;
                    if ((c.BaseEnd - c.BaseStart) == 1 && (c.OtherEnd - c.OtherStart) == 1
                        && sOne != null && sOne.BaseStart == c.BaseStart && sOne.BaseEnd == c.BaseEnd
                        && (sOne.OtherEnd - sOne.OtherStart) == 1)
                    {
                        XmlDocument shapeDoc;
                        bool shapeClientApplied;
                        if (TryMergeSameSlide(basSlides[c.BaseStart], srvSlides[sOne.OtherStart], cliSlides[c.OtherStart],
                            out shapeDoc, out shapeClientApplied))
                        {
                            specialOk[c.BaseStart] = true;
                            specialDoc[c.BaseStart] = shapeDoc;
                            specialSrvIdx[c.BaseStart] = sOne.OtherStart;
                            specialApplied[c.BaseStart] = shapeClientApplied;
                            sOne.Handled = true;
                            c.Handled = true;
                            continue;
                        }
                    }

                    // 无法自动合并的部分：记录重叠页并按策略处理
                    for (int i = c.BaseStart; i < c.BaseEnd; i++)
                    {
                        Hunk s = srvByBase[i];
                        if (s == null) continue;
                        if (SameHunkChange(c, s, cliSig, srvSig)) continue;
                        string label = i < labels.Count ? labels[i] : ("第" + (i + 1) + "页");
                        if (seenOverlap.Add(label)) overlaps.Add(label);
                    }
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

                // 按 base 顺序拼出合并后的页序列
                List<OutSlide> outs = new List<OutSlide>();
                for (int i = 0; i <= baseCount; i++)
                {
                    foreach (Hunk h in srvIns[i])
                    {
                        for (int j = h.OtherStart; j < h.OtherEnd; j++)
                        {
                            if (j >= 0 && j < srvSlides.Count)
                            {
                                outs.Add(new OutSlide(false, j, j, null));
                            }
                        }
                    }
                    foreach (Hunk h in cliIns[i])
                    {
                        for (int j = h.OtherStart; j < h.OtherEnd; j++)
                        {
                            if (j >= 0 && j < cliSlides.Count)
                            {
                                outs.Add(new OutSlide(true, j, -1, null));
                                applied++;
                            }
                        }
                    }

                    if (i == baseCount) break;

                    if (specialOk[i])
                    {
                        outs.Add(new OutSlide(false, specialSrvIdx[i], specialSrvIdx[i], specialDoc[i]));
                        if (specialApplied[i]) applied++;
                        continue;
                    }

                    Hunk sH = srvByBase[i];
                    Hunk cH = cliByBase[i];
                    if (sH != null && !sH.Dropped && !sH.Handled)
                    {
                        if (sH.BaseStart == i)
                        {
                            for (int j = sH.OtherStart; j < sH.OtherEnd; j++)
                            {
                                if (j >= 0 && j < srvSlides.Count)
                                {
                                    outs.Add(new OutSlide(false, j, j, null));
                                }
                            }
                        }
                    }
                    else if (cH != null && !cH.Dropped && !cH.Handled)
                    {
                        if (cH.BaseStart == i)
                        {
                            for (int j = cH.OtherStart; j < cH.OtherEnd; j++)
                            {
                                if (j < 0 || j >= cliSlides.Count) continue;
                                int identity = -1;
                                int off = j - cH.OtherStart;
                                int baseIdx = cH.BaseStart + off;
                                if (baseIdx < cH.BaseEnd && baseIdx >= 0 && baseIdx < baseCount && srvKept[baseIdx] >= 0)
                                {
                                    identity = srvKept[baseIdx];
                                }
                                else if (off == 0 && sH != null && sH.OtherStart >= 0 && sH.OtherStart < srvSlides.Count)
                                {
                                    identity = sH.OtherStart;
                                }
                                outs.Add(new OutSlide(true, j, identity, null));
                                applied++;
                            }
                            if (cH.OtherEnd <= cH.OtherStart)
                            {
                                applied += cH.BaseEnd - cH.BaseStart;
                            }
                        }
                    }
                    else
                    {
                        int si = srvKept[i];
                        if (si >= 0 && si < srvSlides.Count)
                        {
                            outs.Add(new OutSlide(false, si, si, null));
                        }
                    }
                }

                // 组装服务器包：按合并后的页序重写 presentation.xml 与关系、按需导入客户端的页和媒体
                byte[] ctBytes;
                if (!srvBag.TryGet("[Content_Types].xml", out ctBytes))
                {
                    error = "演示文稿结构不完整，无法自动合并。";
                    return false;
                }
                XmlDocument ctDoc = LoadXml(ctBytes);
                XmlDocument cliCtDoc = null;
                byte[] cliCtBytes;
                if (cliBag.TryGet("[Content_Types].xml", out cliCtBytes)) cliCtDoc = LoadXml(cliCtBytes);

                int maxSlideNum = MaxSlideNumber(srvBag);
                int maxRidNum = MaxRelationshipNumber(srvRelsDoc);
                long maxSldId = MaxSldIdValue(srvRelsDoc, srvSlides, srvSldIdLst);
                HashSet<string> usedSldIds = new HashSet<string>();
                HashSet<string> usedRids = new HashSet<string>();

                List<SldRef> finalRefs = new List<SldRef>();
                foreach (OutSlide outSlide in outs)
                {
                    if (outSlide.FromClient)
                    {
                        SlideInfo cliSlide = cliSlides[outSlide.Index];
                        string partPath;
                        string rid;
                        string sldId;
                        if (outSlide.Identity >= 0 && outSlide.Identity < srvSlides.Count)
                        {
                            SlideInfo sid = srvSlides[outSlide.Identity];
                            partPath = sid.PartPath;
                            rid = sid.Rid;
                            sldId = sid.SldId;
                        }
                        else
                        {
                            maxSlideNum++;
                            partPath = "ppt/slides/slide" + maxSlideNum + ".xml";
                            maxRidNum++;
                            rid = "rId" + maxRidNum;
                            maxSldId++;
                            sldId = maxSldId.ToString();
                            AddSlideRelationship(srvRelsDoc, rid, "slides/slide" + maxSlideNum + ".xml");
                            EnsureSlideOverride(ctDoc, cliCtDoc, "/" + partPath, cliSlide.PartPath);
                        }
                        if (string.IsNullOrEmpty(rid) || usedRids.Contains(rid)) continue;
                        if (string.IsNullOrEmpty(sldId) || usedSldIds.Contains(sldId))
                        {
                            maxSldId++;
                            sldId = maxSldId.ToString();
                        }
                        usedRids.Add(rid);
                        usedSldIds.Add(sldId);
                        ImportClientSlide(srvBag, cliBag, ctDoc, cliCtDoc, cliSlide, partPath);
                        finalRefs.Add(new SldRef(rid, sldId));
                    }
                    else
                    {
                        SlideInfo sid = srvSlides[outSlide.Index];
                        if (outSlide.MergedDoc != null)
                        {
                            srvBag.Set(sid.PartPath, SaveXml(outSlide.MergedDoc));
                        }
                        string rid = sid.Rid;
                        string sldId = sid.SldId;
                        if (string.IsNullOrEmpty(rid)) continue;
                        if (string.IsNullOrEmpty(sldId) || usedSldIds.Contains(sldId))
                        {
                            maxSldId++;
                            sldId = maxSldId.ToString();
                        }
                        usedSldIds.Add(sldId);
                        usedRids.Add(rid);
                        finalRefs.Add(new SldRef(rid, sldId));
                    }
                }

                RebuildSldIdLst(srvPresDoc, srvSldIdLst, finalRefs);
                srvBag.Set("ppt/presentation.xml", SaveXml(srvPresDoc));
                srvBag.Set("ppt/_rels/presentation.xml.rels", SaveXml(srvRelsDoc));
                srvBag.Set("[Content_Types].xml", SaveXml(ctDoc));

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
                error = "演示文稿解析失败，无法自动合并，请选择载入最新版或仍然覆盖。";
                return false;
            }
        }

        /* ------------------------------------------------------------ 基础结构 */

        private sealed class SlideInfo
        {
            public string PartPath;
            public string RelPath;
            public string Rid;
            public string SldId;
            public byte[] XmlBytes;
            public XmlDocument Doc;
            public string Sig;
        }

        private sealed class SldRef
        {
            public string Rid;
            public string SldId;
            public SldRef(string rid, string sldId)
            {
                Rid = rid;
                SldId = sldId;
            }
        }

        private sealed class OutSlide
        {
            public bool FromClient;
            public int Index;
            public int Identity;
            public XmlDocument MergedDoc;
            public OutSlide(bool fromClient, int index, int identity, XmlDocument mergedDoc)
            {
                FromClient = fromClient;
                Index = index;
                Identity = identity;
                MergedDoc = mergedDoc;
            }
        }

        private sealed class Hunk
        {
            public int BaseStart;
            public int BaseEnd;
            public int OtherStart;
            public int OtherEnd;
            public bool Dropped;
            public bool Handled;
            public bool IsInsert { get { return BaseStart == BaseEnd; } }
        }

        private sealed class MergeAbortException : Exception
        {
            public MergeAbortException(string message) : base(message) { }
        }

        private static List<Hunk>[] NewHunkLists(int baseCount)
        {
            List<Hunk>[] lists = new List<Hunk>[baseCount + 1];
            for (int i = 0; i <= baseCount; i++) lists[i] = new List<Hunk>();
            return lists;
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
                else if (dp[x + 1, y] >= dp[x, y + 1]) x++;
                else y++;
            }
            return pairs;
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

        /* ------------------------------------------------------------ 页内形状合并 */

        /// <summary>
        /// 同一页被双方修改时，尝试在 p:spTree 的形状序列上做三方合并。
        /// 客户端改了页面级属性（背景/版式等）、改到同一形状、或客户端形状引用了图片/链接等关系对象时返回 false。
        /// </summary>
        private static bool TryMergeSameSlide(SlideInfo baseSlide, SlideInfo srvSlide, SlideInfo cliSlide,
            out XmlDocument mergedDoc, out bool clientApplied)
        {
            mergedDoc = null;
            clientApplied = false;
            try
            {
                // 客户端只改形状内容（不改页面级结构），否则交给整页冲突流程处理
                if (!string.Equals(FrameSignature(cliSlide.Doc), FrameSignature(baseSlide.Doc), StringComparison.Ordinal))
                {
                    return false;
                }

                List<XmlElement> bTreeList = FindSpTree(baseSlide.Doc);
                XmlDocument srvClone = CloneDoc(srvSlide.Doc);
                List<XmlElement> sTreeList = FindSpTree(srvClone);
                List<XmlElement> cTreeList = FindSpTree(cliSlide.Doc);
                if (bTreeList.Count != 1 || sTreeList.Count != 1 || cTreeList.Count != 1) return false;
                XmlElement bTree = bTreeList[0];
                XmlElement sTree = sTreeList[0];
                XmlElement cTree = cTreeList[0];

                List<XmlElement> bShapes = TreeShapes(bTree);
                List<XmlElement> sShapes = TreeShapes(sTree);
                List<XmlElement> cShapes = TreeShapes(cTree);

                List<string> bSig = ElementSignatures(bShapes);
                List<string> sSig = ElementSignatures(sShapes);
                List<string> cSig = ElementSignatures(cShapes);

                List<int[]> sPairs = LcsPairs(bSig, sSig);
                List<int[]> cPairs = LcsPairs(bSig, cSig);
                List<Hunk> sHunks = BuildHunks(bSig.Count, sSig.Count, sPairs);
                List<Hunk> cHunks = BuildHunks(bSig.Count, cSig.Count, cPairs);

                int baseCount = bSig.Count;
                Hunk[] sByBase = new Hunk[baseCount];
                Hunk[] cByBase = new Hunk[baseCount];
                List<Hunk>[] sIns = NewHunkLists(baseCount);
                List<Hunk>[] cIns = NewHunkLists(baseCount);
                foreach (Hunk h in sHunks) PlaceHunk(h, sByBase, sIns);
                foreach (Hunk h in cHunks) PlaceHunk(h, cByBase, cIns);

                int[] sKept = new int[baseCount];
                for (int i = 0; i < baseCount; i++) sKept[i] = -1;
                foreach (int[] p in sPairs) sKept[p[0]] = p[1];

                // 重叠的形状改动视为冲突，整体退回整页冲突
                foreach (Hunk c in cHunks)
                {
                    if (c.IsInsert) continue;
                    for (int i = c.BaseStart; i < c.BaseEnd; i++)
                    {
                        Hunk s = sByBase[i];
                        if (s == null) continue;
                        if (SameHunkChange(c, s, cSig, sSig)) continue;
                        return false;
                    }
                }

                List<MergeShape> resultShapes = new List<MergeShape>();
                bool usedClient = false;
                for (int i = 0; i <= baseCount; i++)
                {
                    foreach (Hunk h in sIns[i])
                    {
                        for (int j = h.OtherStart; j < h.OtherEnd; j++)
                        {
                            if (j >= 0 && j < sShapes.Count) resultShapes.Add(new MergeShape(sShapes[j], false));
                        }
                    }
                    foreach (Hunk h in cIns[i])
                    {
                        for (int j = h.OtherStart; j < h.OtherEnd; j++)
                        {
                            if (j < 0 || j >= cShapes.Count) continue;
                            if (HasRelationshipRef(cShapes[j])) return false;
                            resultShapes.Add(new MergeShape(cShapes[j], true));
                            usedClient = true;
                        }
                    }
                    if (i == baseCount) break;

                    Hunk sH = sByBase[i];
                    Hunk cH = cByBase[i];
                    if (sH != null && !sH.Dropped)
                    {
                        if (sH.BaseStart == i)
                        {
                            for (int j = sH.OtherStart; j < sH.OtherEnd; j++)
                            {
                                if (j >= 0 && j < sShapes.Count) resultShapes.Add(new MergeShape(sShapes[j], false));
                            }
                        }
                    }
                    else if (cH != null && !cH.Dropped)
                    {
                        if (cH.BaseStart == i)
                        {
                            // 即使客户端只是删除形状（Other 为空），也属于需要应用的改动
                            usedClient = true;
                            for (int j = cH.OtherStart; j < cH.OtherEnd; j++)
                            {
                                if (j < 0 || j >= cShapes.Count) continue;
                                if (HasRelationshipRef(cShapes[j])) return false;
                                resultShapes.Add(new MergeShape(cShapes[j], true));
                            }
                        }
                    }
                    else
                    {
                        int si = sKept[i];
                        if (si >= 0 && si < sShapes.Count) resultShapes.Add(new MergeShape(sShapes[si], false));
                    }
                }

                if (!usedClient) return false;

                // 重建形状列表：保留 spTree 的固定子节点（nvGrpSpPr、grpSpPr），按合并结果重排形状
                for (int k = sTree.ChildNodes.Count - 1; k >= 0; k--)
                {
                    XmlElement ce = sTree.ChildNodes[k] as XmlElement;
                    if (ce == null) continue;
                    if (IsStaticSpTreeChild(ce)) continue;
                    sTree.RemoveChild(ce);
                }
                foreach (MergeShape ms in resultShapes)
                {
                    XmlNode node = ms.FromClient ? srvClone.ImportNode(ms.Node, true) : ms.Node;
                    sTree.AppendChild(node);
                }

                mergedDoc = srvClone;
                clientApplied = true;
                return true;
            }
            catch
            {
                return false;
            }
        }

        private sealed class MergeShape
        {
            public XmlElement Node;
            public bool FromClient;
            public MergeShape(XmlElement node, bool fromClient)
            {
                Node = node;
                FromClient = fromClient;
            }
        }

        private static List<XmlElement> FindSpTree(XmlDocument doc)
        {
            List<XmlElement> found = new List<XmlElement>();
            if (doc == null || doc.DocumentElement == null) return found;
            FindElements(doc.DocumentElement, "spTree", P_NS, found, 2);
            return found;
        }

        private static void FindElements(XmlElement el, string localName, string ns, List<XmlElement> found, int depth)
        {
            if (el.LocalName == localName && el.NamespaceURI == ns)
            {
                found.Add(el);
                return;
            }
            if (depth <= 0) return;
            foreach (XmlNode child in el.ChildNodes)
            {
                XmlElement ce = child as XmlElement;
                if (ce != null) FindElements(ce, localName, ns, found, depth - 1);
            }
        }

        private static List<XmlElement> TreeShapes(XmlElement spTree)
        {
            List<XmlElement> list = new List<XmlElement>();
            foreach (XmlNode n in spTree.ChildNodes)
            {
                XmlElement el = n as XmlElement;
                if (el == null) continue;
                if (IsStaticSpTreeChild(el)) continue;
                list.Add(el);
            }
            return list;
        }

        private static bool IsStaticSpTreeChild(XmlElement el)
        {
            return el.NamespaceURI == P_NS && (el.LocalName == "nvGrpSpPr" || el.LocalName == "grpSpPr");
        }

        private static List<string> ElementSignatures(List<XmlElement> els)
        {
            List<string> sigs = new List<string>(els.Count);
            foreach (XmlElement el in els)
            {
                StringBuilder sb = new StringBuilder();
                AppendSignature(el, sb);
                sigs.Add(sb.ToString());
            }
            return sigs;
        }

        private static string FrameSignature(XmlDocument doc)
        {
            if (doc == null || doc.DocumentElement == null) return "";
            StringBuilder sb = new StringBuilder();
            AppendFrame(doc.DocumentElement, sb);
            return sb.ToString();
        }

        private static void AppendFrame(XmlElement el, StringBuilder sb)
        {
            AppendOpenTag(el, sb);
            bool isTree = el.LocalName == "spTree" && el.NamespaceURI == P_NS;
            foreach (XmlNode child in el.ChildNodes)
            {
                XmlElement ce = child as XmlElement;
                if (ce == null) continue;
                if (isTree && !IsStaticSpTreeChild(ce))
                {
                    sb.Append("<shapes/>");
                    continue;
                }
                AppendFrame(ce, sb);
            }
            sb.Append("</>");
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

        /* ---------------------------------------------------------- 幻灯片解析 */

        private static List<SlideInfo> ParseSlides(ZipBag bag, out XmlDocument presDoc, out XmlDocument relsDoc, out XmlElement sldIdLst)
        {
            byte[] presBytes;
            byte[] relsBytes;
            presDoc = null;
            relsDoc = null;
            sldIdLst = null;
            if (!bag.TryGet("ppt/presentation.xml", out presBytes)
                || !bag.TryGet("ppt/_rels/presentation.xml.rels", out relsBytes))
            {
                throw new MergeAbortException("演示文稿结构不完整，无法自动合并。");
            }
            presDoc = LoadXml(presBytes);
            relsDoc = LoadXml(relsBytes);
            XmlElement presRoot = FindRootElement(presDoc, "presentation", P_NS);
            if (presRoot == null) throw new MergeAbortException("演示文稿结构不完整，无法自动合并。");
            sldIdLst = FindDirectChild(presRoot, "sldIdLst", P_NS);

            Dictionary<string, string> relMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (XmlNode node in relsDoc.DocumentElement.ChildNodes)
            {
                XmlElement el = node as XmlElement;
                if (el == null || el.LocalName != "Relationship") continue;
                string id = el.GetAttribute("Id");
                string target = el.GetAttribute("Target");
                if (id.Length > 0) relMap[id] = target;
            }

            List<SlideInfo> list = new List<SlideInfo>();
            if (sldIdLst == null) return list;
            foreach (XmlNode node in sldIdLst.ChildNodes)
            {
                XmlElement el = node as XmlElement;
                if (el == null || el.LocalName != "sldId") continue;
                string rid = "";
                if (el.Attributes != null)
                {
                    foreach (XmlAttribute a in el.Attributes)
                    {
                        if (a.LocalName == "id" && a.NamespaceURI == R_NS) rid = a.Value;
                    }
                }
                string target;
                if (rid.Length == 0 || !relMap.TryGetValue(rid, out target)) continue;
                string partPath = ResolveTarget("ppt", target);
                byte[] xmlBytes;
                if (!bag.TryGet(partPath, out xmlBytes)) continue;
                SlideInfo si = new SlideInfo();
                si.Rid = rid;
                si.SldId = el.GetAttribute("id");
                si.PartPath = partPath;
                si.RelPath = RelsPath(partPath);
                si.XmlBytes = xmlBytes;
                si.Doc = LoadXml(xmlBytes);
                StringBuilder sb = new StringBuilder();
                AppendSignature(si.Doc.DocumentElement, sb);
                si.Sig = sb.ToString();
                list.Add(si);
            }
            return list;
        }

        private static XmlElement FindRootElement(XmlDocument doc, string localName, string ns)
        {
            if (doc == null || doc.DocumentElement == null) return null;
            if (doc.DocumentElement.LocalName == localName && doc.DocumentElement.NamespaceURI == ns) return doc.DocumentElement;
            return null;
        }

        private static XmlElement FindDirectChild(XmlElement parent, string localName, string ns)
        {
            if (parent == null) return null;
            foreach (XmlNode node in parent.ChildNodes)
            {
                XmlElement el = node as XmlElement;
                if (el != null && el.LocalName == localName && el.NamespaceURI == ns) return el;
            }
            return null;
        }

        private static List<string> Signatures(List<SlideInfo> slides)
        {
            List<string> sigs = new List<string>(slides.Count);
            foreach (SlideInfo s in slides) sigs.Add(s.Sig);
            return sigs;
        }

        private static List<string> SlideLabels(List<SlideInfo> slides)
        {
            List<string> labels = new List<string>(slides.Count);
            for (int i = 0; i < slides.Count; i++)
            {
                string text = FirstSlideText(slides[i].Doc);
                if (text.Length > 12) text = text.Substring(0, 12) + "…";
                labels.Add(text.Length == 0 ? ("第" + (i + 1) + "页") : ("第" + (i + 1) + "页「" + text + "」"));
            }
            return labels;
        }

        private static string FirstSlideText(XmlDocument doc)
        {
            if (doc == null || doc.DocumentElement == null) return "";
            string found = FindFirstText(doc.DocumentElement);
            if (found == null) return "";
            return found.Trim();
        }

        private static string FindFirstText(XmlElement el)
        {
            if (el.LocalName == "t" && el.NamespaceURI == A_NS)
            {
                string v = el.InnerText == null ? "" : el.InnerText.Trim();
                if (v.Length > 0) return v;
            }
            foreach (XmlNode child in el.ChildNodes)
            {
                XmlElement ce = child as XmlElement;
                if (ce == null) continue;
                string v = FindFirstText(ce);
                if (!string.IsNullOrEmpty(v)) return v;
            }
            return null;
        }

        /* ----------------------------------------------------------- XML 工具 */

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

        private static XmlDocument CloneDoc(XmlDocument src)
        {
            return LoadXml(SaveXml(src));
        }

        private static void AppendOpenTag(XmlElement el, StringBuilder sb)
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
        }

        private static void AppendSignature(XmlElement el, StringBuilder sb)
        {
            AppendOpenTag(el, sb);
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

        /* -------------------------------------------------------- 包与关系处理 */

        private static string PartDir(string partPath)
        {
            int slash = partPath.LastIndexOf('/');
            return slash >= 0 ? partPath.Substring(0, slash) : "";
        }

        private static string RelsPath(string partPath)
        {
            string dir = PartDir(partPath);
            string file = dir.Length > 0 ? partPath.Substring(dir.Length + 1) : partPath;
            return (dir.Length > 0 ? dir + "/_rels/" : "_rels/") + file + ".rels";
        }

        private static string ResolveTarget(string baseDir, string target)
        {
            if (target == null) target = "";
            if (target.StartsWith("/")) return NormalizePath(target.TrimStart('/'));
            return NormalizePath((baseDir.Length > 0 ? baseDir + "/" : "") + target);
        }

        private static string RelativePath(string fromDir, string targetPart)
        {
            string[] a = fromDir.Length == 0 ? new string[0] : fromDir.Split('/');
            string[] b = targetPart.Split('/');
            int common = 0;
            while (common < a.Length && common < b.Length && string.Equals(a[common], b[common], StringComparison.OrdinalIgnoreCase)) common++;
            StringBuilder sb = new StringBuilder();
            for (int i = common; i < a.Length; i++) sb.Append("../");
            for (int i = common; i < b.Length; i++)
            {
                if (sb.Length > 0 && sb[sb.Length - 1] != '/') sb.Append('/');
                sb.Append(b[i]);
            }
            return sb.ToString();
        }

        private static string NormalizePath(string path)
        {
            string[] parts = path.Replace('\\', '/').Split('/');
            List<string> stack = new List<string>();
            foreach (string p in parts)
            {
                if (p.Length == 0 || p == ".") continue;
                if (p == "..")
                {
                    if (stack.Count > 0) stack.RemoveAt(stack.Count - 1);
                }
                else
                {
                    stack.Add(p);
                }
            }
            return string.Join("/", stack.ToArray());
        }

        private static int MaxSlideNumber(ZipBag bag)
        {
            int max = 0;
            Regex re = new Regex("^ppt/slides/slide(\\d+)\\.xml$", RegexOptions.IgnoreCase);
            foreach (string name in bag.Map.Keys)
            {
                Match m = re.Match(name);
                if (!m.Success) continue;
                int n;
                if (int.TryParse(m.Groups[1].Value, out n) && n > max) max = n;
            }
            return max;
        }

        private static int MaxRelationshipNumber(XmlDocument relsDoc)
        {
            int max = 0;
            if (relsDoc == null || relsDoc.DocumentElement == null) return 0;
            foreach (XmlNode node in relsDoc.DocumentElement.ChildNodes)
            {
                XmlElement el = node as XmlElement;
                if (el == null || el.LocalName != "Relationship") continue;
                string id = el.GetAttribute("Id");
                if (id == null || !id.StartsWith("rId")) continue;
                int n;
                if (int.TryParse(id.Substring(3), out n) && n > max) max = n;
            }
            return max;
        }

        private static long MaxSldIdValue(XmlDocument relsDoc, List<SlideInfo> slides, XmlElement sldIdLst)
        {
            long max = 255;
            foreach (SlideInfo s in slides)
            {
                long v;
                if (!string.IsNullOrEmpty(s.SldId) && long.TryParse(s.SldId, out v) && v > max) max = v;
            }
            if (sldIdLst != null)
            {
                foreach (XmlNode node in sldIdLst.ChildNodes)
                {
                    XmlElement el = node as XmlElement;
                    if (el == null || el.LocalName != "sldId") continue;
                    long v;
                    if (long.TryParse(el.GetAttribute("id"), out v) && v > max) max = v;
                }
            }
            return max;
        }

        private static void AddSlideRelationship(XmlDocument relsDoc, string rid, string target)
        {
            XmlElement root = relsDoc.DocumentElement;
            XmlElement rel = relsDoc.CreateElement("Relationship", REL_NS);
            rel.SetAttribute("Id", rid);
            rel.SetAttribute("Type", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/slide");
            rel.SetAttribute("Target", target);
            root.AppendChild(rel);
        }

        private static void RebuildSldIdLst(XmlDocument presDoc, XmlElement sldIdLst, List<SldRef> refs)
        {
            XmlElement presRoot = presDoc.DocumentElement;
            if (sldIdLst == null)
            {
                sldIdLst = presDoc.CreateElement("p", "sldIdLst", P_NS);
                XmlElement sldSz = FindDirectChild(presRoot, "sldSz", P_NS);
                if (sldSz != null) presRoot.InsertBefore(sldIdLst, sldSz);
                else presRoot.AppendChild(sldIdLst);
            }
            else
            {
                while (sldIdLst.HasChildNodes) sldIdLst.RemoveChild(sldIdLst.FirstChild);
            }
            foreach (SldRef r in refs)
            {
                XmlElement el = presDoc.CreateElement("p", "sldId", P_NS);
                el.SetAttribute("id", r.SldId);
                XmlAttribute ra = presDoc.CreateAttribute("r", "id", R_NS);
                ra.Value = r.Rid;
                el.Attributes.Append(ra);
                sldIdLst.AppendChild(el);
            }
        }

        private static void EnsureSlideOverride(XmlDocument ctDoc, XmlDocument cliCtDoc, string partName, string cliPartPath)
        {
            if (ctDoc == null || ctDoc.DocumentElement == null) return;
            foreach (XmlNode node in ctDoc.DocumentElement.ChildNodes)
            {
                XmlElement el = node as XmlElement;
                if (el == null || el.LocalName != "Override") continue;
                if (string.Equals(el.GetAttribute("PartName"), partName, StringComparison.OrdinalIgnoreCase)) return;
            }
            string ct = SLIDE_CT;
            if (cliCtDoc != null && cliCtDoc.DocumentElement != null)
            {
                string cliPartName = cliPartPath.StartsWith("/") ? cliPartPath : "/" + cliPartPath;
                foreach (XmlNode node in cliCtDoc.DocumentElement.ChildNodes)
                {
                    XmlElement el = node as XmlElement;
                    if (el == null || el.LocalName != "Override") continue;
                    if (string.Equals(el.GetAttribute("PartName"), cliPartName, StringComparison.OrdinalIgnoreCase))
                    {
                        string v = el.GetAttribute("ContentType");
                        if (!string.IsNullOrEmpty(v)) ct = v;
                        break;
                    }
                }
            }
            XmlElement ov = ctDoc.CreateElement("Override", CT_NS);
            ov.SetAttribute("PartName", partName);
            ov.SetAttribute("ContentType", ct);
            ctDoc.DocumentElement.AppendChild(ov);
        }

        private static void EnsureDefaultType(XmlDocument ctDoc, XmlDocument cliCtDoc, string ext)
        {
            if (ctDoc == null || ctDoc.DocumentElement == null || string.IsNullOrEmpty(ext)) return;
            foreach (XmlNode node in ctDoc.DocumentElement.ChildNodes)
            {
                XmlElement el = node as XmlElement;
                if (el == null || el.LocalName != "Default") continue;
                if (string.Equals(el.GetAttribute("Extension"), ext, StringComparison.OrdinalIgnoreCase)) return;
            }
            string contentType = null;
            if (cliCtDoc != null && cliCtDoc.DocumentElement != null)
            {
                foreach (XmlNode node in cliCtDoc.DocumentElement.ChildNodes)
                {
                    XmlElement el = node as XmlElement;
                    if (el == null || el.LocalName != "Default") continue;
                    if (string.Equals(el.GetAttribute("Extension"), ext, StringComparison.OrdinalIgnoreCase))
                    {
                        contentType = el.GetAttribute("ContentType");
                        break;
                    }
                }
            }
            if (string.IsNullOrEmpty(contentType))
            {
                string low = ext.ToLowerInvariant();
                if (low == "png") contentType = "image/png";
                else if (low == "jpg" || low == "jpeg") contentType = "image/jpeg";
                else if (low == "gif") contentType = "image/gif";
                else if (low == "svg") contentType = "image/svg+xml";
                else if (low == "emf") contentType = "image/x-emf";
                else if (low == "wmf") contentType = "image/x-wmf";
                else if (low == "mp4") contentType = "video/mp4";
                else if (low == "mp3") contentType = "audio/mpeg";
                else if (low == "wav") contentType = "audio/wav";
                else contentType = "application/octet-stream";
            }
            XmlElement def = ctDoc.CreateElement("Default", CT_NS);
            def.SetAttribute("Extension", ext);
            def.SetAttribute("ContentType", contentType);
            ctDoc.DocumentElement.InsertBefore(def, ctDoc.DocumentElement.FirstChild);
        }

        private static void AddPackageRelationship(XmlDocument relsDoc, string rid, string type, string target, bool external)
        {
            XmlElement rel = relsDoc.CreateElement("Relationship", REL_NS);
            rel.SetAttribute("Id", rid);
            rel.SetAttribute("Type", type);
            rel.SetAttribute("Target", target);
            if (external) rel.SetAttribute("TargetMode", "External");
            relsDoc.DocumentElement.AppendChild(rel);
        }

        /// <summary>
        /// 把客户端的一页复制进服务器包：复制页面 XML、改编其关系文件（保留版式与外部链接，
        /// 复制图片/音视频等媒体文件），图表/备注/内部页链接等暂不支持并抛错中止合并。
        /// </summary>
        private static void ImportClientSlide(ZipBag srvBag, ZipBag cliBag, XmlDocument ctDoc, XmlDocument cliCtDoc,
            SlideInfo cliSlide, string targetPartPath)
        {
            XmlDocument newRels = new XmlDocument();
            newRels.PreserveWhitespace = true;
            newRels.XmlResolver = null;
            newRels.LoadXml("<Relationships xmlns=\"" + REL_NS + "\"/>");

            byte[] relsBytes;
            if (cliBag.TryGet(cliSlide.RelPath, out relsBytes))
            {
                XmlDocument cliRels = LoadXml(relsBytes);
                string cliDir = PartDir(cliSlide.PartPath);
                string targetDir = PartDir(targetPartPath);
                if (cliRels.DocumentElement != null)
                {
                    foreach (XmlNode node in cliRels.DocumentElement.ChildNodes)
                    {
                        XmlElement el = node as XmlElement;
                        if (el == null || el.LocalName != "Relationship") continue;
                        string id = el.GetAttribute("Id");
                        string type = el.GetAttribute("Type");
                        string target = el.GetAttribute("Target");
                        string mode = el.GetAttribute("TargetMode");
                        if (id.Length == 0 || type.Length == 0) continue;
                        bool external = string.Equals(mode, "External", StringComparison.OrdinalIgnoreCase);
                        if (external)
                        {
                            AddPackageRelationship(newRels, id, type, target, true);
                            continue;
                        }
                        string resolved = ResolveTarget(cliDir, target);
                        if (type.EndsWith("/slideLayout", StringComparison.OrdinalIgnoreCase))
                        {
                            if (!srvBag.Has(resolved))
                            {
                                throw new MergeAbortException("演示文稿的版式或母版已变化，暂不支持自动合并，请选择载入最新版或仍然覆盖。");
                            }
                            AddPackageRelationship(newRels, id, type, RelativePath(targetDir, resolved), false);
                        }
                        else if (resolved.StartsWith("ppt/media/", StringComparison.OrdinalIgnoreCase))
                        {
                            byte[] media;
                            if (!cliBag.TryGet(resolved, out media))
                            {
                                throw new MergeAbortException("演示文稿内嵌媒体文件缺失，无法自动合并，请选择载入最新版或仍然覆盖。");
                            }
                            string dest = resolved;
                            if (srvBag.Has(dest) && !BytesEqual(srvBag.Get(dest), media))
                            {
                                dest = UniqueMediaPath(srvBag, resolved);
                            }
                            srvBag.Set(dest, media);
                            EnsureDefaultType(ctDoc, cliCtDoc, ExtensionOf(dest));
                            AddPackageRelationship(newRels, id, type, RelativePath(targetDir, dest), false);
                        }
                        else if (type.EndsWith("/tags", StringComparison.OrdinalIgnoreCase)
                            && resolved.StartsWith("ppt/tags/", StringComparison.OrdinalIgnoreCase))
                        {
                            // 标记（tags）是 WPS 等工具写在页上的附属 XML，随页一起复制即可
                            byte[] tagBytes;
                            if (!cliBag.TryGet(resolved, out tagBytes))
                            {
                                throw new MergeAbortException("演示文稿的页标记文件缺失，无法自动合并，请选择载入最新版或仍然覆盖。");
                            }
                            string dest = resolved;
                            if (srvBag.Has(dest) && !BytesEqual(srvBag.Get(dest), tagBytes))
                            {
                                dest = UniqueMediaPath(srvBag, resolved);
                            }
                            srvBag.Set(dest, tagBytes);
                            EnsureSlideOverride(ctDoc, cliCtDoc, "/" + dest, "/" + resolved);
                            AddPackageRelationship(newRels, id, type, RelativePath(targetDir, dest), false);
                        }
                        else
                        {
                            throw new MergeAbortException("合并内容包含图表、备注、内部链接等对象，暂不支持自动合并，请选择载入最新版或仍然覆盖。");
                        }
                    }
                }
            }

            srvBag.Set(targetPartPath, cliSlide.XmlBytes);
            string targetRelPath = RelsPath(targetPartPath);
            if (newRels.DocumentElement != null && newRels.DocumentElement.HasChildNodes)
            {
                srvBag.Set(targetRelPath, SaveXml(newRels));
            }
            else
            {
                srvBag.Remove(targetRelPath);
            }
        }

        private static string ExtensionOf(string path)
        {
            int dot = path.LastIndexOf('.');
            return dot >= 0 ? path.Substring(dot + 1) : "";
        }

        private static string UniqueMediaPath(ZipBag bag, string original)
        {
            int slash = original.LastIndexOf('/');
            string dir = slash >= 0 ? original.Substring(0, slash + 1) : "";
            string file = slash >= 0 ? original.Substring(slash + 1) : original;
            int dot = file.LastIndexOf('.');
            string stem = dot >= 0 ? file.Substring(0, dot) : file;
            string ext = dot >= 0 ? file.Substring(dot) : "";
            for (int n = 1; n < 10000; n++)
            {
                string candidate = dir + stem + "_vo" + n + ext;
                if (!bag.Has(candidate)) return candidate;
            }
            return dir + stem + "_vo" + Guid.NewGuid().ToString("N") + ext;
        }

        private static bool BytesEqual(byte[] a, byte[] b)
        {
            if (a == null || b == null) return false;
            if (a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] != b[i]) return false;
            }
            return true;
        }

        /* ------------------------------------------------------------ ZIP 读写 */

        private sealed class ZipBag
        {
            public readonly List<string> Order = new List<string>();
            public readonly Dictionary<string, byte[]> Map = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);

            public bool Has(string name)
            {
                return Map.ContainsKey(name);
            }

            public bool TryGet(string name, out byte[] data)
            {
                return Map.TryGetValue(name, out data);
            }

            public byte[] Get(string name)
            {
                byte[] data;
                return Map.TryGetValue(name, out data) ? data : null;
            }

            public void Set(string name, byte[] data)
            {
                if (!Map.ContainsKey(name)) Order.Add(name);
                Map[name] = data;
            }

            public void Remove(string name)
            {
                if (Map.Remove(name)) Order.Remove(name);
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
