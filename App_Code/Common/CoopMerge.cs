using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.XSSF.UserModel;

namespace LearnSite.Common
{
    /// <summary>
    /// 协作文档的表格三方合并与历史快照。
    ///
    /// 合并口径：以组员上一次编辑的版本为 base，比较「服务器当前版」与「我提交的版本」。
    /// 只有我改动的单元格（值或样式）、行高、列宽、合并区域写进服务器版本；
    /// 两人都改且结果不同的，保留组员（服务器）的值，并把位置回报给前端提示，避免静默覆盖。
    /// 快照：每次保存前把被替换的版本留成 _g{组号}.v{版本}.{扩展名}，只保留最近 10 版，
    /// 既用于三方合并取 base，也为后续「历史版本/回滚」留出数据。
    /// </summary>
    public static class CoopMerge
    {
        private const int KeepSnapshots = 10;
        private const int MaxRows = 5000;
        private const int MaxCols = 200;
        private const int MaxCells = 300000;
        private const int MaxStyleCopies = 5000;

        /// <summary>保存前备份当前版本为 _g{组号}.v{版本}.{扩展名}，并清理过旧快照。</summary>
        public static void SnapshotVersion(string dir, int gid, string ext, int version, string targetPath)
        {
            if (version <= 0 || !File.Exists(targetPath)) return;
            try
            {
                string snap = Path.Combine(dir, "_g" + gid + ".v" + version + "." + ext);
                if (!File.Exists(snap)) File.Copy(targetPath, snap, true);

                // 同步备份当时的 meta，历史版本页才能显示保存者与保存时间
                string meta = Path.Combine(dir, "_g" + gid + ".meta.json");
                string snapMeta = Path.Combine(dir, "_g" + gid + ".v" + version + ".meta.json");
                if (File.Exists(meta) && !File.Exists(snapMeta)) File.Copy(meta, snapMeta, true);

                PruneSnapshots(dir, gid, ext);
            }
            catch
            {
            }
        }

        /// <summary>
        /// 三方合并。preferClient=true 时，两人都改过的单元格采用「我的版本」；默认保留组员版本。
        /// 失败时 error 说明原因（前端据此提示改用载入/覆盖）。
        /// </summary>
        public static bool TryMerge(string dir, int gid, string ext, int baseVersion, byte[] incoming, bool preferClient,
            out byte[] merged, out int applied, out List<string> overlaps, out string error)
        {
            merged = null;
            applied = 0;
            overlaps = new List<string>();
            error = null;

            ext = (ext == null ? "" : ext.Trim().ToLowerInvariant());
            if (ext != "xlsx")
            {
                error = "只有表格（xlsx）、文字（docx）和演示（pptx）文档支持自动合并，请选择载入最新版或仍然覆盖。";
                return false;
            }
            if (incoming == null || incoming.Length == 0)
            {
                error = "没有收到要合并的文档内容。";
                return false;
            }

            string serverPath = Path.Combine(dir, "_g" + gid + "." + ext);
            if (!File.Exists(serverPath))
            {
                error = "服务器上还没有这份文档，无法合并。";
                return false;
            }

            IWorkbook srv = null;
            IWorkbook cli = null;
            IWorkbook bas = null;
            try
            {
                srv = new XSSFWorkbook(new MemoryStream(File.ReadAllBytes(serverPath)));
                cli = new XSSFWorkbook(new MemoryStream(incoming));
                if (baseVersion > 0)
                {
                    string basePath = Path.Combine(dir, "_g" + gid + ".v" + baseVersion + "." + ext);
                    if (!File.Exists(basePath))
                    {
                        error = "缺少第 " + baseVersion + " 版的快照，无法比较改动。";
                        return false;
                    }
                    bas = new XSSFWorkbook(new MemoryStream(File.ReadAllBytes(basePath)));
                }

                // 工作表被增删时不自动合并，避免把新增内容合丢
                if (!SameSheetNames(srv, cli) || (bas != null && !SameSheetNames(srv, bas)))
                {
                    error = "表格的工作表结构已变化，无法自动合并。";
                    return false;
                }

                MergeStats stats = new MergeStats();
                for (int i = 0; i < srv.NumberOfSheets; i++)
                {
                    string name = srv.GetSheetName(i);
                    ISheet sSheet = srv.GetSheetAt(i);
                    ISheet cSheet = cli.GetSheet(name);
                    ISheet bSheet = bas == null ? null : bas.GetSheet(name);
                    if (sSheet == null || cSheet == null) continue;

                    if (!MergeSheet(name, sSheet, cSheet, bSheet, srv, cli, bas, preferClient, stats, overlaps, null))
                        return false;
                }

                applied = stats.Applied;
                using (MemoryStream ms = new MemoryStream())
                {
                    srv.Write(ms);
                    merged = ms.ToArray();
                }
                return merged != null && merged.Length > 0;
            }
            catch (MergeLimitException mex)
            {
                error = mex.Message;
                return false;
            }
            catch (Exception ex)
            {
                error = "自动合并失败：" + ex.Message;
                return false;
            }
        }

        /// <summary>
        /// 按分工区域合并（D2）：只接受 allowed 区域内的改动（值/样式、行高、列宽、合并区域），
        /// 区域外的改动不写入并计入 ignored；区域内若与组员最新版冲突，仍按 preferClient 决定归属。
        /// 没有对应版本的快照时，以服务器当前内容作为 base（客户端与服务器的差异即本次改动）。
        /// </summary>
        public static bool TryMergeAssigned(string dir, int gid, string ext, int baseVersion, byte[] incoming,
            List<CoopAssign.CellRange> allowed, bool preferClient,
            out byte[] merged, out int applied, out int ignored, out List<string> ignoredLabels,
            out List<string> overlaps, out string error)
        {
            merged = null;
            applied = 0;
            ignored = 0;
            ignoredLabels = new List<string>();
            overlaps = new List<string>();
            error = null;

            ext = (ext == null ? "" : ext.Trim().ToLowerInvariant());
            if (ext != "xlsx")
            {
                error = "分工保存只支持表格文档。";
                return false;
            }
            if (incoming == null || incoming.Length == 0)
            {
                error = "没有收到要保存的文档内容。";
                return false;
            }
            if (allowed == null || allowed.Count == 0)
            {
                error = "没有可用的分工区域。";
                return false;
            }

            string serverPath = Path.Combine(dir, "_g" + gid + "." + ext);
            if (!File.Exists(serverPath))
            {
                error = "服务器上还没有这份文档，无法按分工保存。";
                return false;
            }

            IWorkbook srv = null;
            IWorkbook cli = null;
            IWorkbook bas = null;
            try
            {
                srv = new XSSFWorkbook(new MemoryStream(File.ReadAllBytes(serverPath)));
                cli = new XSSFWorkbook(new MemoryStream(incoming));
                if (baseVersion > 0)
                {
                    string basePath = Path.Combine(dir, "_g" + gid + ".v" + baseVersion + "." + ext);
                    if (File.Exists(basePath))
                    {
                        bas = new XSSFWorkbook(new MemoryStream(File.ReadAllBytes(basePath)));
                    }
                }
                if (bas == null)
                {
                    bas = new XSSFWorkbook(new MemoryStream(File.ReadAllBytes(serverPath)));
                }

                if (!SameSheetNames(srv, cli))
                {
                    error = "表格的工作表结构已变化，无法按分工保存，请载入最新版后重试。";
                    return false;
                }

                // 分工里至少要有一个区域对应到当前工作簿的工作表，否则说明区域填错
                bool anySheet = false;
                for (int i = 0; i < srv.NumberOfSheets && !anySheet; i++)
                {
                    string n = srv.GetSheetName(i);
                    foreach (CoopAssign.CellRange ar in allowed)
                    {
                        if (ar.SameSheet(n)) { anySheet = true; break; }
                    }
                }
                if (!anySheet)
                {
                    error = "分工里填写的区域与表格的工作表名称不一致，请联系组长检查分工。";
                    return false;
                }

                MergeStats stats = new MergeStats();
                stats.IgnoredLabels = ignoredLabels;
                for (int i = 0; i < srv.NumberOfSheets; i++)
                {
                    string name = srv.GetSheetName(i);
                    ISheet sSheet = srv.GetSheetAt(i);
                    ISheet cSheet = cli.GetSheet(name);
                    ISheet bSheet = bas.GetSheet(name);
                    if (sSheet == null || cSheet == null) continue;

                    if (!MergeSheet(name, sSheet, cSheet, bSheet, srv, cli, bas, preferClient, stats, overlaps, allowed))
                        return false;
                }

                applied = stats.Applied;
                ignored = stats.Ignored;
                using (MemoryStream ms = new MemoryStream())
                {
                    srv.Write(ms);
                    merged = ms.ToArray();
                }
                return merged != null && merged.Length > 0;
            }
            catch (MergeLimitException mex)
            {
                error = mex.Message;
                return false;
            }
            catch (Exception ex)
            {
                error = "按分工保存失败：" + ex.Message;
                return false;
            }
        }

        private sealed class MergeStats
        {
            public int Applied;
            public int Ignored;
            public List<string> IgnoredLabels;
            public long Cells;
            public int StyleCopies;

            public void AddIgnored(string label)
            {
                Ignored++;
                if (IgnoredLabels != null && IgnoredLabels.Count < 20) IgnoredLabels.Add(label);
            }
        }

        /// <summary>
        /// 合并一张工作表：单元格、行高、列宽、合并区域。
        /// allowed 为 null 表示不限制；否则只有落在允许区域内的改动（按工作表名匹配）才写入。
        /// </summary>
        private static bool MergeSheet(string name, ISheet sSheet, ISheet cSheet, ISheet bSheet,
            IWorkbook srv, IWorkbook cli, IWorkbook bas, bool preferClient, MergeStats stats, List<string> overlaps,
            List<CoopAssign.CellRange> allowed)
        {
            List<CoopAssign.CellRange> sheetRanges = null;
            if (allowed != null)
            {
                sheetRanges = new List<CoopAssign.CellRange>();
                foreach (CoopAssign.CellRange ar in allowed)
                {
                    if (ar.SameSheet(name)) sheetRanges.Add(ar);
                }
            }

            int rows = Math.Max(sSheet.LastRowNum, cSheet.LastRowNum);
            if (bSheet != null) rows = Math.Max(rows, bSheet.LastRowNum);
            if (rows > MaxRows)
                throw new MergeLimitException("表格行数过多，请手动选择载入最新版或覆盖。");

            MergeColumnWidths(name, sSheet, cSheet, bSheet, stats, overlaps, sheetRanges);

            for (int r = 0; r <= rows; r++)
            {
                IRow sRow = sSheet.GetRow(r);
                IRow cRow = cSheet.GetRow(r);
                IRow bRow = bSheet == null ? null : bSheet.GetRow(r);

                MergeRowHeight(name, sSheet, cSheet, bSheet, r, sRow, cRow, bRow, stats, overlaps, sheetRanges);

                int cols = Math.Max(RowWidth(sRow), Math.Max(RowWidth(cRow), RowWidth(bRow)));
                if (cols > MaxCols)
                    throw new MergeLimitException("表格列数过多，请手动选择载入最新版或覆盖。");

                for (int c = 0; c < cols; c++)
                {
                    if (++stats.Cells > MaxCells)
                        throw new MergeLimitException("表格内容过多，请手动选择载入最新版或覆盖。");

                    ICell sCell = sRow == null ? null : sRow.GetCell(c);
                    ICell cCell = cRow == null ? null : cRow.GetCell(c);
                    ICell bCell = bRow == null ? null : bRow.GetCell(c);

                    string bv = CellSignature(bas, bCell);
                    string sv = CellSignature(srv, sCell);
                    string cv = CellSignature(cli, cCell);

                    bool serverChanged = !string.Equals(sv, bv, StringComparison.Ordinal);
                    bool clientChanged = !string.Equals(cv, bv, StringComparison.Ordinal);
                    if (!clientChanged) continue;

                    if (sheetRanges != null && !CellAllowed(sheetRanges, r, c))
                    {
                        // 分工区域外的改动不保存
                        stats.AddIgnored(name + "!" + CellLabel(r, c));
                        continue;
                    }

                    if (!serverChanged)
                    {
                        // 只有我改过（值或样式）：写进服务器版本
                        if (ApplyCell(sSheet, r, c, cCell, cli, srv, stats)) stats.Applied++;
                    }
                    else if (!string.Equals(cv, sv, StringComparison.Ordinal))
                    {
                        // 两人都改且结果不同：默认保留组员版本，记录位置
                        overlaps.Add(name + "!" + CellLabel(r, c));
                        if (preferClient && ApplyCell(sSheet, r, c, cCell, cli, srv, stats)) stats.Applied++;
                    }
                }
            }

            MergeRegions(name, sSheet, cSheet, bSheet, stats, overlaps, sheetRanges);
            return true;
        }

        private static bool CellAllowed(List<CoopAssign.CellRange> ranges, int r, int c)
        {
            for (int i = 0; i < ranges.Count; i++)
            {
                if (ranges[i].ContainsCell(r, c)) return true;
            }
            return false;
        }

        private static bool RowAllowed(List<CoopAssign.CellRange> ranges, int r)
        {
            for (int i = 0; i < ranges.Count; i++)
            {
                if (ranges[i].ContainsRow(r)) return true;
            }
            return false;
        }

        private static bool ColAllowed(List<CoopAssign.CellRange> ranges, int c)
        {
            for (int i = 0; i < ranges.Count; i++)
            {
                if (ranges[i].ContainsCol(c)) return true;
            }
            return false;
        }

        private static bool RegionAllowed(List<CoopAssign.CellRange> ranges, CellRangeAddress region)
        {
            for (int i = 0; i < ranges.Count; i++)
            {
                if (ranges[i].ContainsRegion(region.FirstRow, region.FirstColumn, region.LastRow, region.LastColumn)) return true;
            }
            return false;
        }

        /// <summary>行高 / 隐藏行：只在我改过且组员没改时套用到服务器版本。</summary>
        private static void MergeRowHeight(string name, ISheet sSheet, ISheet cSheet, ISheet bSheet, int rowIndex,
            IRow sRow, IRow cRow, IRow bRow, MergeStats stats, List<string> overlaps,
            List<CoopAssign.CellRange> sheetRanges)
        {
            string b = RowSignature(bSheet, bRow);
            string s = RowSignature(sSheet, sRow);
            string c = RowSignature(cSheet, cRow);
            if (string.Equals(c, b, StringComparison.Ordinal)) return;

            if (sheetRanges != null && !RowAllowed(sheetRanges, rowIndex))
            {
                stats.AddIgnored(name + "!第" + (rowIndex + 1) + "行高");
                return;
            }

            if (string.Equals(s, b, StringComparison.Ordinal))
            {
                try
                {
                    IRow target = sRow;
                    if (target == null) target = sSheet.CreateRow(rowIndex);
                    target.Height = cRow.Height;
                    target.ZeroHeight = cRow.ZeroHeight;
                    stats.Applied++;
                }
                catch
                {
                }
            }
            else if (!string.Equals(c, s, StringComparison.Ordinal))
            {
                overlaps.Add(name + "!第" + (rowIndex + 1) + "行高");
            }
        }

        /// <summary>列宽 / 隐藏列：逐列比较，只合并我单方面改动的列。</summary>
        private static void MergeColumnWidths(string name, ISheet sSheet, ISheet cSheet, ISheet bSheet,
            MergeStats stats, List<string> overlaps, List<CoopAssign.CellRange> sheetRanges)
        {
            for (int c = 0; c < MaxCols; c++)
            {
                string b = ColSignature(bSheet, c);
                string s = ColSignature(sSheet, c);
                string v = ColSignature(cSheet, c);
                if (string.Equals(v, b, StringComparison.Ordinal)) continue;

                if (sheetRanges != null && !ColAllowed(sheetRanges, c))
                {
                    stats.AddIgnored(name + "!" + ColumnLabel(c) + "列宽");
                    continue;
                }

                if (string.Equals(s, b, StringComparison.Ordinal))
                {
                    try
                    {
                        sSheet.SetColumnWidth(c, cSheet.GetColumnWidth(c));
                        sSheet.SetColumnHidden(c, cSheet.IsColumnHidden(c));
                        stats.Applied++;
                    }
                    catch
                    {
                    }
                }
                else if (!string.Equals(v, s, StringComparison.Ordinal))
                {
                    overlaps.Add(name + "!" + ColumnLabel(c) + "列宽");
                }
            }
        }

        /// <summary>合并单元格区域：我新增的区域加入服务器版本，我取消的区域同步取消。</summary>
        private static void MergeRegions(string name, ISheet sSheet, ISheet cSheet, ISheet bSheet,
            MergeStats stats, List<string> overlaps, List<CoopAssign.CellRange> sheetRanges)
        {
            List<CellRangeAddress> baseList = Regions(bSheet);
            List<CellRangeAddress> srvList = Regions(sSheet);
            List<CellRangeAddress> cliList = Regions(cSheet);

            foreach (CellRangeAddress region in cliList)
            {
                string key = RegionKey(region);
                if (ContainsRegion(baseList, key)) continue;   // 这一块我没动
                if (ContainsRegion(srvList, key)) continue;    // 两人加了同一个区域

                if (sheetRanges != null && !RegionAllowed(sheetRanges, region))
                {
                    stats.AddIgnored(name + "!合并区域" + region.FormatAsString());
                    continue;
                }

                bool clash = false;
                for (int i = 0; i < srvList.Count; i++)
                {
                    if (Overlaps(srvList[i], region)) { clash = true; break; }
                }
                if (clash)
                {
                    overlaps.Add(name + "!合并区域" + region.FormatAsString());
                    continue;
                }
                try
                {
                    sSheet.AddMergedRegion(new CellRangeAddress(region.FirstRow, region.LastRow, region.FirstColumn, region.LastColumn));
                    stats.Applied++;
                }
                catch
                {
                }
            }

            foreach (CellRangeAddress region in baseList)
            {
                string key = RegionKey(region);
                if (ContainsRegion(cliList, key)) continue;    // 我没有取消
                if (!ContainsRegion(srvList, key)) continue;   // 组员已经处理过

                if (sheetRanges != null && !RegionAllowed(sheetRanges, region))
                {
                    stats.AddIgnored(name + "!合并区域" + region.FormatAsString());
                    continue;
                }

                try
                {
                    for (int i = 0; i < RegionCount(sSheet); i++)
                    {
                        if (RegionKey(sSheet.GetMergedRegion(i)) == key)
                        {
                            sSheet.RemoveMergedRegion(i);
                            stats.Applied++;
                            break;
                        }
                    }
                }
                catch
                {
                }
            }
        }

        // 记录 base 工作簿（仅用于签名比较时取字体）
        private static bool SameSheetNames(IWorkbook a, IWorkbook b)
        {
            if (a == null || b == null) return false;
            if (a.NumberOfSheets != b.NumberOfSheets) return false;
            for (int i = 0; i < a.NumberOfSheets; i++)
            {
                string name = a.GetSheetName(i);
                if (b.GetSheet(name) == null) return false;
            }
            return true;
        }

        private static int RowWidth(IRow row)
        {
            if (row == null) return 0;
            int last = row.LastCellNum;
            return last <= 0 ? 0 : last;
        }

        /// <summary>
        /// 行签名：不存在的行按工作表默认行高处理，避免“只是往新行写了个单元格”被误判为改了行高。
        /// </summary>
        private static string RowSignature(ISheet sheet, IRow row)
        {
            if (row == null)
            {
                int defaultHeight = 0;
                try
                {
                    if (sheet != null) defaultHeight = sheet.DefaultRowHeight;
                }
                catch
                {
                }
                return defaultHeight.ToString(CultureInfo.InvariantCulture) + "|0";
            }
            try
            {
                return row.Height.ToString(CultureInfo.InvariantCulture) + "|" + (row.ZeroHeight ? "1" : "0");
            }
            catch
            {
                return "";
            }
        }

        private static string ColSignature(ISheet sheet, int col)
        {
            if (sheet == null) return "";
            try
            {
                return sheet.GetColumnWidth(col).ToString(CultureInfo.InvariantCulture)
                    + "|" + (sheet.IsColumnHidden(col) ? "1" : "0");
            }
            catch
            {
                return "";
            }
        }

        /// <summary>单元格签名 = 值 + 样式，值不变但格式改了也算改动。</summary>
        private static string CellSignature(IWorkbook workbook, ICell cell)
        {
            if (cell == null) return "";
            return CellText(cell) + "\u0001" + StyleSignature(workbook, cell);
        }

        private static string StyleSignature(IWorkbook workbook, ICell cell)
        {
            try
            {
                ICellStyle st = cell.CellStyle;
                if (st == null) return "";
                IFont f = null;
                try
                {
                    if (workbook != null) f = workbook.GetFontAt(st.FontIndex);
                }
                catch
                {
                }
                return string.Join("|", new string[]
                {
                    st.DataFormat.ToString(),
                    ((int)st.FillPattern).ToString(),
                    st.FillForegroundColor.ToString(),
                    st.FillBackgroundColor.ToString(),
                    ((int)st.BorderTop).ToString(),
                    ((int)st.BorderBottom).ToString(),
                    ((int)st.BorderLeft).ToString(),
                    ((int)st.BorderRight).ToString(),
                    ((int)st.Alignment).ToString(),
                    ((int)st.VerticalAlignment).ToString(),
                    st.WrapText ? "1" : "0",
                    st.Indention.ToString(),
                    st.Rotation.ToString(),
                    f == null ? "" : (
                        f.Boldweight.ToString() + ","
                        + (f.IsItalic ? "1" : "0") + ","
                        + ((int)f.Underline).ToString() + ","
                        + f.FontHeight.ToString("R", CultureInfo.InvariantCulture) + ","
                        + f.Color.ToString() + ","
                        + (f.FontName == null ? "" : f.FontName) + ","
                        + (f.IsStrikeout ? "1" : "0") + ","
                        + ((int)f.TypeOffset).ToString())
                });
            }
            catch
            {
                return "";
            }
        }

        /// <summary>单元格值归一化成字符串用于比较；公式按公式文本比较。</summary>
        private static string CellText(ICell cell)
        {
            if (cell == null) return "";
            try
            {
                switch (cell.CellType)
                {
                    case CellType.Blank:
                        return "";
                    case CellType.String:
                        return cell.StringCellValue == null ? "" : cell.StringCellValue;
                    case CellType.Numeric:
                        if (DateUtil.IsCellDateFormatted(cell))
                            return cell.DateCellValue.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
                        return cell.NumericCellValue.ToString("R", CultureInfo.InvariantCulture);
                    case CellType.Boolean:
                        return cell.BooleanCellValue ? "TRUE" : "FALSE";
                    case CellType.Formula:
                        return "=" + (cell.CellFormula == null ? "" : cell.CellFormula);
                    case CellType.Error:
                        return "#ERR:" + cell.ErrorCellValue;
                    default:
                        return "";
                }
            }
            catch
            {
                return "";
            }
        }

        /// <summary>把客户端单元格（值 + 样式）写到服务器工作簿。</summary>
        private static bool ApplyCell(ISheet sheet, int rowIndex, int colIndex, ICell source,
            IWorkbook sourceWorkbook, IWorkbook targetWorkbook, MergeStats stats)
        {
            try
            {
                IRow row = sheet.GetRow(rowIndex);
                if (row == null) row = sheet.CreateRow(rowIndex);
                ICell target = row.GetCell(colIndex);

                if (source == null)
                {
                    if (target == null) return false;
                    target.SetCellType(CellType.Blank);
                    return true;
                }

                if (target == null) target = row.CreateCell(colIndex);
                switch (source.CellType)
                {
                    case CellType.String:
                        target.SetCellValue(source.StringCellValue);
                        break;
                    case CellType.Numeric:
                        target.SetCellValue(source.NumericCellValue);
                        break;
                    case CellType.Boolean:
                        target.SetCellValue(source.BooleanCellValue);
                        break;
                    case CellType.Formula:
                        target.SetCellFormula(source.CellFormula);
                        break;
                    case CellType.Error:
                        target.SetCellErrorValue(source.ErrorCellValue);
                        break;
                    case CellType.Blank:
                        target.SetCellType(CellType.Blank);
                        break;
                }

                if (stats.StyleCopies < MaxStyleCopies)
                {
                    try
                    {
                        target.CellStyle = CloneStyle(sourceWorkbook, source.CellStyle, targetWorkbook);
                        stats.StyleCopies++;
                    }
                    catch
                    {
                    }
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>跨工作簿复制样式：逐项赋值，并在目标工作簿重建字体，避免资源共享失败。</summary>
        private static ICellStyle CloneStyle(IWorkbook sourceWorkbook, ICellStyle source, IWorkbook targetWorkbook)
        {
            ICellStyle target = targetWorkbook.CreateCellStyle();
            target.Alignment = source.Alignment;
            target.VerticalAlignment = source.VerticalAlignment;
            target.WrapText = source.WrapText;
            target.Indention = source.Indention;
            target.Rotation = source.Rotation;
            target.FillPattern = source.FillPattern;
            target.FillForegroundColor = source.FillForegroundColor;
            target.FillBackgroundColor = source.FillBackgroundColor;
            target.BorderTop = source.BorderTop;
            target.BorderBottom = source.BorderBottom;
            target.BorderLeft = source.BorderLeft;
            target.BorderRight = source.BorderRight;
            target.DataFormat = source.DataFormat;

            IFont srcFont = null;
            try
            {
                if (sourceWorkbook != null) srcFont = sourceWorkbook.GetFontAt(source.FontIndex);
            }
            catch
            {
            }
            if (srcFont != null)
            {
                IFont font = targetWorkbook.CreateFont();
                font.Boldweight = srcFont.Boldweight;
                font.IsItalic = srcFont.IsItalic;
                // 注意：NPOI 的 FontHeight 读出来是 twips（11 号字 = 220），直接赋给目标字体会被当成 220 号字写进 xlsx；
                // 这里改用 FontHeightInPoints（单位：磅）复制字号；下划线为 None 时不赋值，避免写出无效的 <u val="5"/>。
                if (srcFont.Underline != FontUnderlineType.None) font.Underline = srcFont.Underline;
                font.FontHeightInPoints = srcFont.FontHeightInPoints;
                font.Color = srcFont.Color;
                if (!string.IsNullOrEmpty(srcFont.FontName)) font.FontName = srcFont.FontName;
                font.IsStrikeout = srcFont.IsStrikeout;
                font.TypeOffset = srcFont.TypeOffset;
                target.SetFont(font);
            }
            return target;
        }

        private static List<CellRangeAddress> Regions(ISheet sheet)
        {
            List<CellRangeAddress> list = new List<CellRangeAddress>();
            if (sheet == null) return list;
            try
            {
                int count = RegionCount(sheet);
                for (int i = 0; i < count; i++)
                {
                    list.Add(sheet.GetMergedRegion(i));
                }
            }
            catch
            {
            }
            return list;
        }

        private static int RegionCount(ISheet sheet)
        {
            XSSFSheet x = sheet as XSSFSheet;
            return x == null ? 0 : x.NumMergedRegions;
        }

        private static string RegionKey(CellRangeAddress region)
        {
            return region.FirstRow + ":" + region.FirstColumn + ":" + region.LastRow + ":" + region.LastColumn;
        }

        private static bool ContainsRegion(List<CellRangeAddress> list, string key)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (RegionKey(list[i]) == key) return true;
            }
            return false;
        }

        private static bool Overlaps(CellRangeAddress a, CellRangeAddress b)
        {
            bool rows = a.FirstRow <= b.LastRow && b.FirstRow <= a.LastRow;
            bool cols = a.FirstColumn <= b.LastColumn && b.FirstColumn <= a.LastColumn;
            return rows && cols;
        }

        private static string CellLabel(int rowIndex, int colIndex)
        {
            return ColumnLabel(colIndex) + (rowIndex + 1);
        }

        private static string ColumnLabel(int colIndex)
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

        /// <summary>只保留最近 KeepSnapshots 个版本快照。</summary>
        private static void PruneSnapshots(string dir, int gid, string ext)
        {
            try
            {
                string pattern = "_g" + gid + ".v*." + ext;
                List<KeyValuePair<int, string>> list = new List<KeyValuePair<int, string>>();
                foreach (string file in Directory.GetFiles(dir, pattern))
                {
                    string name = Path.GetFileName(file);
                    string mid = name.Substring(("_g" + gid + ".v").Length);
                    int dot = mid.IndexOf('.');
                    if (dot <= 0) continue;
                    int ver;
                    if (!int.TryParse(mid.Substring(0, dot), out ver)) continue;
                    list.Add(new KeyValuePair<int, string>(ver, file));
                }
                if (list.Count <= KeepSnapshots) return;
                list.Sort(delegate (KeyValuePair<int, string> a, KeyValuePair<int, string> b) { return a.Key.CompareTo(b.Key); });
                int remove = list.Count - KeepSnapshots;
                for (int i = 0; i < remove; i++)
                {
                    try { File.Delete(list[i].Value); }
                    catch { }
                    try { File.Delete(Path.Combine(dir, "_g" + gid + ".v" + list[i].Key + ".meta.json")); }
                    catch { }
                }
            }
            catch
            {
            }
        }

        private sealed class MergeLimitException : Exception
        {
            public MergeLimitException(string message) : base(message) { }
        }
    }
}
