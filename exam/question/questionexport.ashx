<%@ WebHandler Language="C#" Class="QuestionExport" %>
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using ICSharpCode.SharpZipLib.Zip;
using Newtonsoft.Json;
using LearnSite.Model;

/// <summary>
/// 题库题目批量导出，按“批量导入”的文本格式输出，导出内容可直接粘回导入页。
///   - qids 有值：只导出这些题目（勾选优先），按传入顺序；
///   - qids 为空：导出当前筛选条件下的全部题目（题型/难度/关键词/知识点/标签/年级，bankId=0 表示所有题库）；
///   - format=zip：额外把题目用到的本地图片/音视频打包进 images/，并把文本里的 {img:标识} 改写成打包后的文件名，
///     解压后把 images/ 内的目录结构原样复制到目标站点 /webform/uploads/（含子目录）即可直接显示，无需手工对齐文件名；
///   - 缺省为纯文本：图片只以 {img:标识} 引用，文件需手工拷贝，故在文件头部以 # 注释列出清单。
/// 图片文件不在题目数据里，位于站点 /webform/uploads/ 目录。
/// </summary>
public class QuestionExport : IHttpHandler
{
    /// <summary>未勾选时最多导出多少题，避免一次导出过大。</summary>
    private const int MaxExportCount = 5000;

    /// <summary>题干/选项/解析里的图片引用，形如 {img:标识}。</summary>
    private static readonly Regex ImageToken = new Regex(@"\{img:([^}]+)\}", RegexOptions.IgnoreCase);

    /// <summary>文本里直接写出的站内图片路径，如富文本编辑器插图后留下的 /webform/uploads/xxx.png。</summary>
    private static readonly Regex UploadPathToken = new Regex(@"/webform/uploads/([^""'\s<>)]+)", RegexOptions.IgnoreCase);

    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentEncoding = Encoding.UTF8;

        if (!LearnSite.Common.CookieHelp.IsTeacherLogin() && !LearnSite.Common.CookieHelp.IsManagerLogin())
        {
            context.Response.ContentType = "text/plain";
            context.Response.StatusCode = 403;
            context.Response.Write("请先登录教师账号后再导出");
            return;
        }

        int bankId = ToInt(context.Request["bankId"]);
        int? questionType = ToNullableInt(context.Request["type"]);
        int? difficulty = ToNullableInt(context.Request["difficulty"]);
        string keyword = (context.Request["keyword"] ?? "").Trim();
        string tag = (context.Request["tag"] ?? "").Trim();
        string knowledgePoint = (context.Request["kp"] ?? "").Trim();
        int? gradeId = ToNullableInt(context.Request["grade"]);
        string qids = (context.Request["qids"] ?? "").Trim();
        bool asZip = "zip".Equals((context.Request["format"] ?? "").Trim(), StringComparison.OrdinalIgnoreCase);

        var dal = new LearnSite.DAL.ExamQuestion();
        var list = new List<ExamQuestion>();

        if (!string.IsNullOrEmpty(qids))
        {
            // 勾选的题目：按勾选顺序逐条取，避免 IN 拼接与长度限制
            foreach (string item in qids.Split(','))
            {
                long questionId;
                if (!long.TryParse(item.Trim(), out questionId)) { continue; }
                ExamQuestion q = dal.GetQuestionById(questionId);
                if (q != null) { list.Add(q); }
            }
        }
        else
        {
            list = dal.GetQuestionList(bankId, 1, MaxExportCount, questionType, difficulty, keyword, gradeId, null, knowledgePoint, tag).Item1;
        }

        if (list.Count == 0)
        {
            context.Response.ContentType = "text/plain";
            context.Response.Write("没有符合条件的题目可导出");
            return;
        }

        // 先构建正文，构建过程中登记用到的图片（ZIP 模式下引用会被改写成打包后的文件名）
        var refs = new ImageRefs(context.Server, asZip);
        int questionMediaCount = 0;
        var body = new StringBuilder();
        foreach (ExamQuestion q in list)
        {
            if (!string.IsNullOrEmpty(q.Image) || !string.IsNullOrEmpty(q.Audio) || !string.IsNullOrEmpty(q.Video))
            {
                questionMediaCount++;
                refs.Include(q.Image);
                refs.Include(q.Audio);
                refs.Include(q.Video);
            }
            body.Append(BuildLine(q, refs)).Append("\r\n");
        }

        string text = BuildHeader(bankId, list.Count, refs, questionMediaCount, asZip) + "\r\n" + body;
        string baseName = string.Format("exam_questions_{0}_{1}", bankId, DateTime.Now.ToString("yyyyMMddHHmm"));

        if (asZip)
        {
            WriteZip(context, baseName + ".zip", text, refs);
        }
        else
        {
            WriteText(context, baseName + ".txt", text);
        }
    }

    // -----------------------------------------------------------------
    // 输出
    // -----------------------------------------------------------------

    private static void WriteText(HttpContext context, string fileName, string text)
    {
        context.Response.ContentType = "text/plain";
        context.Response.AddHeader("Content-Disposition", "attachment; filename=" + fileName);
        context.Response.Write("\uFEFF"); // BOM：避免用记事本/Excel 打开时中文乱码
        context.Response.Write(text);
    }

    private static void WriteZip(HttpContext context, string fileName, string text, ImageRefs refs)
    {
        byte[] bom = Encoding.UTF8.GetPreamble();
        byte[] content = Encoding.UTF8.GetBytes(text);
        byte[] textBytes = new byte[bom.Length + content.Length];
        Buffer.BlockCopy(bom, 0, textBytes, 0, bom.Length);
        Buffer.BlockCopy(content, 0, textBytes, bom.Length, content.Length);

        context.Response.ContentType = "application/zip";
        context.Response.AddHeader("Content-Disposition", "attachment; filename=" + fileName);

        try { ZipConstants.DefaultCodePage = 65001; } catch { } // 中文文件名按 UTF-8
        using (var ms = new MemoryStream())
        {
            using (var zip = new ZipOutputStream(ms))
            {
                zip.SetLevel(6);
                PutEntry(zip, "questions.txt", textBytes);
                foreach (ImageRefs.ImageFile item in refs.Entries)
                {
                    PutEntry(zip, "images/" + item.EntryName, item.Bytes);
                }
                zip.Finish();
            }
            byte[] bytes = ms.ToArray();
            context.Response.OutputStream.Write(bytes, 0, bytes.Length);
        }
    }

    private static void PutEntry(ZipOutputStream zip, string name, byte[] bytes)
    {
        // IsUnicodeText 置位 EFS 标志：各解压工具才能按 UTF-8 读取中文条目名
        var entry = new ZipEntry(name) { DateTime = DateTime.Now, IsUnicodeText = true };
        zip.PutNextEntry(entry);
        zip.Write(bytes, 0, bytes.Length);
        zip.CloseEntry();
    }

    // -----------------------------------------------------------------
    // 文本构建
    // -----------------------------------------------------------------

    private static string BuildHeader(int bankId, int count, ImageRefs refs, int questionMediaCount, bool asZip)
    {
        var sb = new StringBuilder();
        sb.Append("# 题库题目导出").Append(asZip ? "（ZIP：questions.txt + images/）" : "（纯文本）").Append("\r\n");
        sb.Append("# 题库：").Append(GetBankName(bankId)).Append("\r\n");
        sb.Append("# 导出时间：").Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm")).Append("\r\n");
        sb.Append("# 题目数量：").Append(count).Append("\r\n");
        sb.Append("# 字段格式：题型|题目内容|选项|答案|解析|分值|难度|知识点\r\n");
        sb.Append("# 说明：填空、多项填空的多个答案用 @@ 分隔；字段内容中的竖线已替换为全角｜；换行已替换为空格\r\n");
        sb.Append("# 拖拽题(15)：选项=背景图##随机顺序(R=1打乱/R=0不打乱,可附 S=0.6 指定背景图显示比例)##素材…（I:{img:文件名} 图片素材、T:文字素材）\r\n");
        sb.Append("#   第2段的 S 为背景图宽度相对原图的比例（0.1~3）；不写 S 表示适应宽度（小图 1:1、大图缩到容器宽）\r\n");
        sb.Append("#   答案=各热区用 ## 分隔，每个热区为 X,Y,W,H,分值,答案；图片素材的答案写 {img:文件名}\r\n");
        sb.Append("#   素材文字、文字答案里原本就有的 ## 已自动换成全角＃＃，重新导入时会自动还原\r\n");

        if (asZip)
        {
            sb.Append("# 图片：本包 images/ 中共 ").Append(refs.EntryCount).Append(" 个文件，文本引用已改写为 {img:/webform/uploads/相对路径}\r\n");
            sb.Append("# 导入方法：先解压，把 images/ 内的目录结构原样复制到目标站点 /webform/uploads/（子目录要一起建），再把 questions.txt 内容粘贴到批量导入页\r\n");
        }
        else if (refs.All.Count > 0)
        {
            sb.Append("# 图片：题目用到的图片以 {img:标识} 引用，文件位于本机站点 /webform/uploads/ 目录（标识即该目录下的相对路径）。\r\n");
            sb.Append("# 跨站点导入前，请先把下列 ").Append(refs.All.Count).Append(" 个文件按标识的相对路径拷贝到目标站点的 /webform/uploads/：\r\n");
            foreach (string img in refs.All)
            {
                sb.Append("#   ").Append(DescribeImage(img)).Append("\r\n");
            }
        }

        if (refs.Missing.Count > 0)
        {
            sb.Append("# 以下 ").Append(refs.Missing.Count).Append(" 个引用无法打包，需手工处理：\r\n");
            sb.Append("#   （外链 http(s) 地址无法下载；形如 img001 的是批量导入页上传时生成的页面临时代码，")
              .Append("未与真实文件名关联，请在题目编辑页重新上传该图片）\r\n");
            foreach (string img in refs.Missing)
            {
                sb.Append("#   ").Append(DescribeImage(img)).Append("\r\n");
            }
        }

        if (questionMediaCount > 0)
        {
            sb.Append("# 注意：有 ").Append(questionMediaCount).Append(" 道题含题目级图片/音视频，文本字段无法携带，文件已打包时请导出后在题目编辑页重新设置\r\n");
        }
        return sb.ToString();
    }

    /// <summary>拼一行题目文本，顺带登记该题用到的题干/选项图片。</summary>
    private static string BuildLine(ExamQuestion q, ImageRefs refs)
    {
        // 题干里的 {img:...} 也要登记，否则只打包选项图片时会漏图
        string questionContent = Safe(MapImages(q.QuestionContent, refs));
        if (questionContent.Length == 0) { questionContent = Safe(MapImages(q.QuestionText, refs)); }

        string[] fields = new string[]
        {
            q.QuestionType.ToString(),
            questionContent,
            Safe(BuildOptions(q, refs)),
            Safe(BuildAnswer(q, refs)),
            Safe(MapImages(q.Analysis, refs)),
            q.Score.ToString("0.##"),
            (q.Difficulty >= 1 && q.Difficulty <= 3) ? q.Difficulty.ToString() : "1",
            Safe(q.KnowledgePoint)
        };
        return string.Join("|", fields);
    }

    /// <summary>选项字段：按题型还原成导入时认识的写法。</summary>
    private static string BuildOptions(ExamQuestion q, ImageRefs refs)
    {
        switch (q.QuestionType)
        {
            case 9: // 多项填空：选项为各空占位提示，用 ## 分隔
                MultipleBlankConfig blanks = Parse<MultipleBlankConfig>(q.Options);
                if (blanks == null || blanks.Blanks == null || blanks.Blanks.Count == 0) { return ""; }
                return string.Join("##", blanks.Blanks.Select(b => b == null ? "" : MapImages(b.Placeholder, refs)).ToArray());

            case 11: // 打分题：最小值##最大值
                ScoreConfig scoreCfg = Parse<ScoreConfig>(q.Options);
                return scoreCfg == null ? "" : scoreCfg.Min + "##" + scoreCfg.Max;

            case 12:
            case 13: // 矩阵题：行,行##列,列
                MatrixConfig matrix = Parse<MatrixConfig>(q.Options);
                if (matrix == null) { return ""; }
                string rows = matrix.Rows == null ? "" : string.Join(",", matrix.Rows.ToArray());
                string cols = matrix.Cols == null ? "" : string.Join(",", matrix.Cols.ToArray());
                return rows + "##" + cols;

            case 3:  // 判断：无选项
            case 4:  // 填空：无选项
            case 14: // NPS：无选项
                return "";

            case 15: // 拖拽题：背景图##随机顺序(R=1/R=0)##素材…（I:{img:文件名} 图片 / T:文字）
                DragConfig drag = Parse<DragConfig>(q.Options);
                if (drag == null) { return ""; }
                var segs = new List<string>();
                segs.Add(string.IsNullOrEmpty(drag.TargetImage) ? "" : "{img:" + refs.Use(drag.TargetImage) + "}");
                // 第2段：随机顺序，可附背景图显示比例 S=0.6（省略表示适应宽度）
                string randomSeg = drag.RandomOrder ? "R=1" : "R=0";
                if (drag.TargetScale.HasValue && drag.TargetScale.Value > 0)
                {
                    randomSeg += ",S=" + FormatNum(drag.TargetScale.Value);
                }
                segs.Add(randomSeg);
                if (drag.Items != null)
                {
                    foreach (DragItemConfig it in drag.Items)
                    {
                        if (it == null) { continue; }
                        if (string.Equals(it.Type, "image", StringComparison.OrdinalIgnoreCase))
                        {
                            segs.Add("I:{img:" + refs.Use(it.Value) + "}");
                        }
                        else
                        {
                            // 文字素材里的字面量 ## 是选项分段符，导出时换成全角＃＃，导入时自动还原
                            segs.Add("T:" + EscapeSubsep(it.Value));
                        }
                    }
                }
                return string.Join("##", segs.ToArray());

            default: // 1单选 2多选 10下拉 及 5/6/7/8：选项 JSON 数组
                List<QuestionOption> opts = Parse<List<QuestionOption>>(q.Options);
                if (opts == null || opts.Count == 0) { return ""; }
                return string.Join("##", opts.Select((o, i) =>
                {
                    string text = "";
                    string imageId = "";
                    if (o != null)
                    {
                        text = MapImages(o.Content, refs);
                        imageId = o.Image ?? "";
                    }
                    // 选项自带图片字段（编辑页上传后存的是 /webform/uploads/文件名）也一并带上
                    string img = imageId.Length == 0 ? "" : "{img:" + refs.Use(imageId) + "}";
                    return ((char)('A' + i)) + ". " + text + img;
                }).ToArray());
        }
    }

    /// <summary>答案字段：填空、多项填空的多个答案还原成 @@ 分隔（导入时再转回 |）。</summary>
    private static string BuildAnswer(ExamQuestion q, ImageRefs refs)
    {
        if (q.QuestionType == 4)
        {
            return (q.Answer ?? "").Replace("|", "@@");
        }
        if (q.QuestionType == 9)
        {
            MultipleBlankConfig blanks = Parse<MultipleBlankConfig>(q.Options);
            if (blanks != null && blanks.Blanks != null && blanks.Blanks.Count > 0)
            {
                return string.Join("@@", blanks.Blanks.Select(b => b == null ? "" : (b.Answer ?? "")).ToArray());
            }
            return (q.Answer ?? "").Replace("|", "@@");
        }
        if (q.QuestionType == 15)
        {
            // 拖拽题：各热区用 ## 分隔，每个热区为 X,Y,W,H,分值,答案（图片答案写 {img:文件名}）
            DragConfig drag = Parse<DragConfig>(q.Options);
            if (drag == null || drag.Hotspots == null || drag.Hotspots.Count == 0) { return ""; }
            var hsSegs = new List<string>();
            foreach (DragHotspotConfig h in drag.Hotspots)
            {
                if (h == null) { continue; }
                string ans = h.Answer ?? "";
                if (IsDragImageValue(drag, ans)) { ans = "{img:" + refs.Use(ans) + "}"; }
                else { ans = EscapeSubsep(ans); } // 文字答案里的字面量 ## 换成全角＃＃，导入时自动还原
                hsSegs.Add(FormatNum(h.X) + "," + FormatNum(h.Y) + "," + FormatNum(h.W) + "," +
                           FormatNum(h.H) + "," + FormatNum(h.Score <= 0 ? 1 : h.Score) + "," + ans);
            }
            return string.Join("##", hsSegs.ToArray());
        }
        return q.Answer ?? "";
    }

    /// <summary>该答案是否对应拖拽题里的图片素材（图片答案导出时要写成 {img:文件名} 以便随包改写）。</summary>
    private static bool IsDragImageValue(DragConfig drag, string value)
    {
        if (drag == null || drag.Items == null || string.IsNullOrEmpty(value)) { return false; }
        foreach (DragItemConfig it in drag.Items)
        {
            if (it != null && string.Equals(it.Type, "image", StringComparison.OrdinalIgnoreCase) &&
                string.Equals(it.Value, value, StringComparison.Ordinal))
            {
                return true;
            }
        }
        return false;
    }

    /// <summary>数字按不变文化输出，避免在部分区域设置下写成小数逗号而破坏逗号分隔的字段。</summary>
    private static string FormatNum(double v)
    {
        return v.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// 拖拽题的素材文字、文字答案里若含字面量 ##，会被当成选项/热区的分段符而拆分错误，
    /// 导出时统一换成全角＃＃（与竖线换成全角｜同一套做法），导入时再由 UnescapeSubsep 还原。
    /// </summary>
    private static string EscapeSubsep(string text)
    {
        return string.IsNullOrEmpty(text) ? text : text.Replace("##", "＃＃");
    }

    /// <summary>
    /// 单行化处理：换行会破坏“每行一题”，竖线是字段分隔符，都必须替换掉。
    /// 竖线统一换成全角｜，导入时再手工改回即可，避免整行字段错位。
    /// </summary>
    private static string Safe(string text)
    {
        if (string.IsNullOrEmpty(text)) { return ""; }
        return text.Replace("\r\n", " ").Replace("\r", " ").Replace("\n", " ").Replace("|", "｜").Trim();
    }

    /// <summary>把文本中的图片引用登记为待打包图片，并返回改写后的文本（ZIP 模式下 {img:标识} 指向打包文件）。</summary>
    private static string MapImages(string text, ImageRefs refs)
    {
        if (string.IsNullOrEmpty(text)) { return text; }

        // 富文本题干里直接写的 /webform/uploads/xxx.png：登记打包即可，路径本身不用改写，
        // 解压后把文件拷回目标站点的同一目录就能显示
        foreach (Match m in UploadPathToken.Matches(text))
        {
            refs.Include(m.Groups[1].Value);
        }

        if (text.IndexOf("{img:", StringComparison.OrdinalIgnoreCase) < 0) { return text; }
        return ImageToken.Replace(text, m => "{img:" + refs.Use(m.Groups[1].Value) + "}");
    }

    private static T Parse<T>(string json) where T : class
    {
        if (string.IsNullOrEmpty(json)) { return null; }
        try { return JsonConvert.DeserializeObject<T>(json); }
        catch { return null; }
    }

    /// <summary>把图片标识转成“可拷贝的文件名”，标识本身是代码无法定位文件时如实说明。</summary>
    private static string DescribeImage(string image)
    {
        if (image.IndexOf('/') >= 0)
        {
            int pos = image.LastIndexOf('/');
            return image.Substring(pos + 1) + "（标识 " + image + "）";
        }
        return image + "（不是文件路径；若形如 img001，是批量导入页的页面临时代码，需在题目编辑页重新上传）";
    }

    private static string GetBankName(int bankId)
    {
        if (bankId <= 0) { return "所有题库"; }
        try
        {
            var bank = new LearnSite.BLL.ExamQuestionBank().GetBankById(bankId);
            if (bank != null && !string.IsNullOrEmpty(bank.BankName)) { return bank.BankName; }
        }
        catch { }
        return "题库 " + bankId;
    }

    private static int ToInt(string value)
    {
        int result;
        return int.TryParse(value, out result) ? result : 0;
    }

    private static int? ToNullableInt(string value)
    {
        int result;
        return int.TryParse(value, out result) ? (int?)result : null;
    }

    public bool IsReusable
    {
        get { return false; }
    }

    // -----------------------------------------------------------------
    // 图片引用处理
    // -----------------------------------------------------------------

    /// <summary>
    /// 收集题目引用到的图片：登记去重；
    /// ZIP 模式下把能定位到物理文件的标识解析成打包条目名（裸文件名），
    /// 解压后把 images/ 内文件放进目标站点 /webform/uploads/ 即可直接显示。
    /// </summary>
    private sealed class ImageRefs
    {
        private readonly HttpServerUtility _server;
        private readonly bool _pack;
        private readonly List<string> _all = new List<string>();
        private readonly List<string> _missing = new List<string>();
        private readonly List<ImageFile> _files = new List<ImageFile>();                                                  // 可打包文件
        private readonly Dictionary<string, int> _indexOf = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase); // 标识 -> _files 下标

        public ImageRefs(HttpServerUtility server, bool pack)
        {
            _server = server;
            _pack = pack;
        }

        /// <summary>出现过的标识（去重、保序）。</summary>
        public IList<string> All { get { return _all; } }

        /// <summary>找不到文件、无法打包的标识。</summary>
        public IList<string> Missing { get { return _missing; } }

        /// <summary>可打包文件数。</summary>
        public int EntryCount { get { return _files.Count; } }

        /// <summary>可打包文件（打包前已读入内存，避免打包阶段再次失败）。</summary>
        public IList<ImageFile> Entries { get { return _files; } }

        /// <summary>
        /// 选项/题干里的图片引用：登记并返回写入文本用的引用。
        /// ZIP 模式下返回打包后的完整路径 /webform/uploads/{文件名}（与题目编辑页存储的写法一致），
        /// 解压后把 images/ 内文件放进目标站点 /webform/uploads/ 即可显示。
        /// </summary>
        public string Use(string image)
        {
            string entryName;
            if (TryRegister(image, out entryName)) { return "/webform/uploads/" + entryName; }
            return (image ?? "").Trim(); // 纯文本模式或无法打包：保留原标识
        }

        /// <summary>题图/音视频：只登记打包，不参与文本引用改写。</summary>
        public void Include(string image)
        {
            string entryName;
            TryRegister(image, out entryName);
        }

        /// <summary>登记图片标识；可打包时返回 true 并给出条目文件名。</summary>
        private bool TryRegister(string image, out string entryName)
        {
            entryName = "";
            string value = (image ?? "").Trim();
            if (value.Length == 0) { return false; }
            if (!_all.Contains(value)) { _all.Add(value); }
            if (!_pack) { return false; }

            int index;
            if (_indexOf.TryGetValue(value, out index))
            {
                entryName = _files[index].EntryName;
                return true;
            }

            string fileName;
            string physical;
            byte[] bytes;
            if (!TryResolve(value, out fileName, out physical) || !TryRead(physical, out bytes))
            {
                if (!_missing.Contains(value)) { _missing.Add(value); }
                return false;
            }

            _indexOf[value] = _files.Count;
            _files.Add(new ImageFile { EntryName = fileName, Bytes = bytes });
            entryName = fileName;
            return true;
        }

        /// <summary>读取文件内容；读不到时按“无法打包”处理，不去打断整次导出。</summary>
        private static bool TryRead(string physicalPath, out byte[] bytes)
        {
            bytes = null;
            try
            {
                bytes = File.ReadAllBytes(physicalPath);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>一个待打包的图片文件。</summary>
        public sealed class ImageFile
        {
            public string EntryName;
            public byte[] Bytes;
        }

        /// <summary>
        /// 取 ZIP 条目名：uploads 下的相对路径（保留 业务域/年/月 等子目录），
        /// 解压时按同样结构放进目标站点 /webform/uploads/ 就能对上文本里的引用。
        /// 其它站内绝对路径按老规则退回裸文件名；条目名里不接受 . 与 .. 段。
        /// </summary>
        private static string ResolveEntryName(string value)
        {
            const string uploadsPrefix = "/webform/uploads/";
            string v = (value ?? "").Trim().Replace('\\', '/');

            int pos = v.IndexOf(uploadsPrefix, StringComparison.OrdinalIgnoreCase);
            if (pos >= 0)
            {
                v = v.Substring(pos + uploadsPrefix.Length);
            }
            else if (v.StartsWith("/"))
            {
                return Path.GetFileName(v);
            }

            var segs = new List<string>();
            foreach (string seg in v.Split('/'))
            {
                string s = seg.Trim();
                if (s.Length == 0 || s == "." || s == "..") { continue; }
                segs.Add(s);
            }
            return segs.Count == 0 ? "" : string.Join("/", segs.ToArray());
        }

        /// <summary>把存储的图片标识解析成 /webform/uploads/ 下的真实文件（外链与找不到的文件返回 false）。</summary>
        private bool TryResolve(string value, out string fileName, out string physicalPath)
        {
            fileName = null;
            physicalPath = null;

            string lower = value.ToLowerInvariant();
            if (lower.StartsWith("http://") || lower.StartsWith("https://")) { return false; } // 外链，无法打包

            // 与 questionadd.aspx.cs 的 GetImageUrl 保持同一套解析规则：
            // 以 / 开头的按站点绝对路径，其余一律按 /webform/uploads/{值}
            string relative = value.StartsWith("/") || value.StartsWith("\\")
                ? "~" + value
                : "~/webform/uploads/" + value;

            string physical;
            try { physical = _server.MapPath(relative); }
            catch { return false; }
            if (string.IsNullOrEmpty(physical) || !File.Exists(physical)) { return false; }

            fileName = ResolveEntryName(value);
            if (fileName.Length == 0) { return false; }
            physicalPath = physical;
            return true;
        }
    }
}