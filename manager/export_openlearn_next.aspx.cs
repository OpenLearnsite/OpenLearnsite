using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using ICSharpCode.SharpZipLib.Zip;
using Newtonsoft.Json;

/// <summary>
/// 导出到 OpenLearn-Next：打包 Room/Students/Courses 为迁移插件可读取的 ZIP
/// （legacy-export.json + resources/ 目录，课程 HTML 内本站资源链接自动改写收集）
/// </summary>
public partial class Manager_export_openlearn_next : System.Web.UI.Page
{
    // 属性链接：src="..." / href="..."
    private static readonly Regex AttrRegex = new Regex(
        "(?i)(src|href)\\s*=\\s*(?:\"([^\"]*)\"|'([^']*)')", RegexOptions.Compiled);
    // 内联样式 url(...)
    private static readonly Regex CssUrlRegex = new Regex(
        "(?i)url\\(\\s*['\"]?([^'\")]+)", RegexOptions.Compiled);
    // 站点内页面链接（无法迁移，仅统计）
    private static readonly Regex PageLinkRegex = new Regex(
        "(?i)\\.aspx?(\\?|#|$|\"|')", RegexOptions.Compiled);

    // 可迁移的静态资源扩展名
    private static readonly HashSet<string> AssetExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    { ".png", ".jpg", ".jpeg", ".gif", ".webp", ".bmp", ".svg", ".ico", ".mp3", ".mp4", ".wav", ".ogg",
      ".mid", ".doc", ".docx", ".xls", ".xlsx", ".ppt", ".pptx", ".pdf", ".zip", ".rar", ".txt", ".swf" };

    private const long MaxFileBytes = 30L * 1024 * 1024;   // 单文件上限 30MB
    private const long MaxTotalBytes = 500L * 1024 * 1024; // 资源总量上限 500MB
    private const int MaxFiles = 20000;

    // Windows 文件名非法字符：路径含这些字符时 zip 条目在 Windows 上无法解压
    private static readonly char[] WindowsInvalidPathChars = { '<', '>', ':', '"', '|', '?', '*' };

    private class ResourceItem
    {
        public string Ref;        // 改写后的相对引用 resources/xxx
        public string OrigPath;   // 原始站点根相对路径 /images/xxx
        public string PhysPath;   // 服务器物理路径
        public long Bytes;
        public bool Missing;
        public string Reason;     // 缺失/超限原因
    }

    private class CourseExport
    {
        public string SourceId, Title, ClassScope;
        public int Term;
        public bool Published;
        public string Html;
        public List<ResourceItem> Resources = new List<ResourceItem>();
        public int ResourceCount, MissingCount, PageLinkCount, ExternalCount;
    }

    private class ExportReport
    {
        public int ClassCount, StudentCount, CourseCount, DuplicateStudentCount;
        public int ResourceRefs, ResourceFiles, MissingRefs, PageLinks, ExternalLinks, SkippedOversize, UnportableRefs;
        public long TotalResourceBytes;
        public bool Truncated;
        public List<string> Warnings = new List<string>();
        public List<string> MissingSamples = new List<string>();
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeIsAdmin();
        if (!IsPostBack)
        {
            Master.Page.Title = LearnSite.Common.CookieHelp.SetMainPageTitle() + "导出到OpenLearn-Next";
        }
    }

    protected void BtnPreview_Click(object sender, EventArgs e)
    {
        BuildExport(false);
    }

    protected void BtnExport_Click(object sender, EventArgs e)
    {
        BuildExport(true);
    }

    // ── 数据读取 ──────────────────────────────────────────────

    private System.Data.DataSet Query(string sql)
    {
        return LearnSite.DBUtility.DbHelperSQL.Query(sql);
    }

    private static string Col(System.Data.DataRow row, string name)
    {
        if (!row.Table.Columns.Contains(name)) return "";
        object v = row[name];
        return v == null || v == DBNull.Value ? "" : v.ToString();
    }

    // ── 主流程 ────────────────────────────────────────────────

    private void BuildExport(bool download)
    {
        var report = new ExportReport();
        // 跨平台：Linux/Mono 分隔符为 '/'，Windows 为 '\'，统一规范化后再追加目录分隔符
        string siteRoot = Path.GetFullPath(Request.PhysicalApplicationPath);
        string sep = Path.DirectorySeparatorChar.ToString();
        if (!siteRoot.EndsWith(sep)) siteRoot += sep;
        var collected = new Dictionary<string, ResourceItem>(StringComparer.OrdinalIgnoreCase); // ref -> item

        try
        {
            // 1. 班级（Room）
            var classes = new List<object>();
            System.Data.DataSet dsRoom = Query("select Rid,Rgrade,Rclass,Rpwd from Room order by Rgrade,Rclass");
            if (dsRoom != null && dsRoom.Tables.Count > 0)
            {
                foreach (System.Data.DataRow r in dsRoom.Tables[0].Rows)
                {
                    string grade = Col(r, "Rgrade"), classNo = Col(r, "Rclass");
                    classes.Add(new
                    {
                        name = grade + "." + classNo,   // 与旧站管理页展示惯例一致
                        grade = grade,
                        classNo = classNo,
                        passcode = Col(r, "Rpwd")
                    });
                }
            }
            report.ClassCount = classes.Count;

            // 2. 学生（Students）
            var students = new List<object>();
            var numSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            System.Data.DataSet dsStu = Query("select Snum,Sname,Spwd,Syear,Sgrade,Sclass,Sex,Sgroup,Sleader,Stat from Students");
            if (dsStu != null && dsStu.Tables.Count > 0)
            {
                foreach (System.Data.DataRow r in dsStu.Tables[0].Rows)
                {
                    string snum = Col(r, "Snum");
                    if (!string.IsNullOrEmpty(snum) && !numSet.Add(snum)) report.DuplicateStudentCount++;
                    int stat;
                    if (!int.TryParse(Col(r, "Stat"), out stat)) stat = 1;
                    int g, leader;
                    students.Add(new
                    {
                        studentNumber = snum,
                        name = Col(r, "Sname"),
                        password = Col(r, "Spwd"),
                        grade = Col(r, "Sgrade"),
                        classNo = Col(r, "Sclass"),
                        sex = Col(r, "Sex"),
                        groupName = int.TryParse(Col(r, "Sgroup"), out g) ? g : 0,
                        leader = int.TryParse(Col(r, "Sleader"), out leader) ? leader == 1 : false,
                        enrollmentYear = Col(r, "Syear"),
                        status = stat == 0 ? 0 : 1
                    });
                }
            }
            report.StudentCount = students.Count;

            // 3. 课程（Courses，未删除；可选仅已发布）
            var courses = new List<CourseExport>();
            System.Data.DataSet dsCourse = Query("select Cid,Ctitle,Ccontent,Cterm,Cclass,Cpublish,Cdelete from Courses");
            bool publishedOnly = CheckPublishedOnly.Checked;
            if (dsCourse != null && dsCourse.Tables.Count > 0)
            {
                foreach (System.Data.DataRow r in dsCourse.Tables[0].Rows)
                {
                    bool deleted = Col(r, "Cdelete").Equals("1") || Col(r, "Cdelete").Equals("True", StringComparison.OrdinalIgnoreCase);
                    if (deleted) continue;
                    bool published = Col(r, "Cpublish").Equals("1") || Col(r, "Cpublish").Equals("True", StringComparison.OrdinalIgnoreCase);
                    if (publishedOnly && !published) continue;

                    var ce = new CourseExport();
                    ce.SourceId = Col(r, "Cid");
                    ce.Title = Col(r, "Ctitle");
                    ce.Term = ParseInt(Col(r, "Cterm"));
                    ce.ClassScope = Col(r, "Cclass");
                    ce.Published = published;
                    int pageLinksBefore = report.PageLinks, externalBefore = report.ExternalLinks;
                    ce.Html = RewriteCourseHtml(Server.HtmlDecode(Col(r, "Ccontent")), collected, report, siteRoot);
                    ce.PageLinkCount = report.PageLinks - pageLinksBefore;
                    ce.ExternalCount = report.ExternalLinks - externalBefore;
                    ce.ResourceCount = ce.Resources.FindAll(x => !x.Missing).Count;
                    ce.MissingCount = ce.Resources.FindAll(x => x.Missing).Count;
                    courses.Add(ce);
                }
            }
            report.CourseCount = courses.Count;

            // 资源汇总（去重后）
            foreach (var item in collected.Values)
            {
                report.ResourceRefs++;
                if (item.Missing) { report.MissingRefs++; continue; }
                report.ResourceFiles++;
                report.TotalResourceBytes += item.Bytes;
            }

            // 4. 组装 JSON
            var pkg = new
            {
                schemaVersion = 1,
                source = "learnsite",
                generator = "export_openlearn_next v1",
                exportedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                stats = new
                {
                    classes = report.ClassCount,
                    students = report.StudentCount,
                    courses = report.CourseCount,
                    resourceFiles = report.ResourceFiles,
                    missingResources = report.MissingRefs
                },
                classes,
                students,
                courses = courses.ConvertAll(c => (object)new
                {
                    sourceId = c.SourceId,
                    title = c.Title,
                    term = c.Term,
                    classScope = c.ClassScope,
                    published = c.Published,
                    html = c.Html,
                    resources = c.Resources.ConvertAll(x => (object)new { @ref = x.Ref, bytes = x.Bytes, missing = x.Missing }),
                    missingCount = c.MissingCount,
                    pageLinkCount = c.PageLinkCount,
                    externalCount = c.ExternalCount
                })
            };
            string json = JsonConvert.SerializeObject(pkg, Formatting.Indented);

            if (!download)
            {
                ShowReport(report);
                return;
            }

            // 5. 打 ZIP：legacy-export.json + resources/
            byte[] zipBytes = BuildZip(json, collected);
            string filename = "learnsite_to_openlearn_next_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".zip";
            Response.Clear();
            Response.ContentType = "application/zip";
            Response.ContentEncoding = Encoding.UTF8;
            Response.Charset = "";
            Response.AppendHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode(filename, Encoding.UTF8));
            Response.BinaryWrite(zipBytes);
            Response.Flush();
            Context.ApplicationInstance.CompleteRequest();
        }
        catch (Exception ex)
        {
            LearnSite.Common.Log.Addlog("导出到OpenLearn-Next失败", ex.ToString());
            LearnSite.Common.WordProcess.Alert("导出失败：" + HttpUtility.HtmlEncode(ex.Message), this.Page);
        }
    }

    // ── 课程 HTML 资源链接改写 ────────────────────────────────

    private string RewriteCourseHtml(string html, Dictionary<string, ResourceItem> collected, ExportReport report, string siteRoot)
    {
        if (string.IsNullOrEmpty(html)) return "";
        string rewritten = AttrRegex.Replace(html, delegate(Match m)
        {
            string attr = m.Groups[1].Value;
            string value = m.Groups[2].Success ? m.Groups[2].Value : m.Groups[3].Value;
            string replaced;
            if (TryMapResource(value, collected, report, siteRoot, out replaced))
            {
                return attr + "=\"" + HttpUtility.HtmlEncode(replaced) + "\"";
            }
            return m.Value; // 非资源或缺失，保持原样
        });
        rewritten = CssUrlRegex.Replace(rewritten, delegate(Match m)
        {
            string value = m.Groups[1].Value;
            string replaced;
            if (TryMapResource(value, collected, report, siteRoot, out replaced))
            {
                return "url(" + replaced + ")";
            }
            return m.Value;
        });
        return rewritten;
    }

    /// <summary>
    /// 尝试把一个 URL 映射为 resources/ 相对引用。
    /// 成功收集返回 true（replaced = resources/xxx）；判定为外部/页面/缺失返回 false，原样保留并计数。
    /// </summary>
    private bool TryMapResource(string raw, Dictionary<string, ResourceItem> collected, ExportReport report, string siteRoot, out string replaced)
    {
        replaced = null;
        if (string.IsNullOrWhiteSpace(raw)) return false;
        string v = raw.Trim();
        if (v.Length < 3) return false;

        string lower = v.ToLowerInvariant();
        if (lower.StartsWith("javascript:") || lower.StartsWith("data:") || lower.StartsWith("mailto:") ||
            lower.StartsWith("vbscript:") || lower.StartsWith("#")) return false;

        // 站点内 .aspx 页面链接：统计不迁移
        if (PageLinkRegex.IsMatch(lower)) { report.PageLinks++; return false; }

        // 去查询串与锚点
        int cut = v.IndexOfAny(new[] { '?', '#' });
        if (cut >= 0) v = v.Substring(0, cut);
        if (v.Length == 0) return false;

        // 绝对 URL（本站域名）→ 站点根相对；外部域名 → 跳过
        Match abs = Regex.Match(v, "(?i)^https?://[^/]+(/.*)$");
        if (abs.Success)
        {
            string host = Regex.Match(v, "(?i)^https?://([^/]+)").Groups[1].Value;
            string reqHost = Request.Url.Authority;
            if (!host.Equals(reqHost, StringComparison.OrdinalIgnoreCase))
            {
                report.ExternalLinks++;
                return false;
            }
            v = abs.Groups[1].Value;
        }
        else if (lower.StartsWith("//"))
        {
            report.ExternalLinks++;
            return false;
        }

        if (v.StartsWith("~/")) v = v.Substring(1);

        // 候选站点根相对路径（相对链接按根目录与 /student/ 两种基准尝试）
        List<string> candidates = new List<string>();
        if (v.StartsWith("/"))
        {
            candidates.Add(v);
        }
        else
        {
            candidates.Add("/" + v);
            candidates.Add("/student/" + v);
        }

        foreach (string cand in candidates)
        {
            // 跨平台可移植性：路径含 Windows 非法字符的文件跳过收集（zip 条目在 Windows 上无法解压）
            if (cand.IndexOfAny(WindowsInvalidPathChars) >= 0)
            {
                report.UnportableRefs++;
                AddMissingSample(report, cand + "（文件名含 Windows 非法字符，已跳过）");
                return false;
            }
            string phys;
            if (!TryMapPhysical(cand, siteRoot, out phys)) continue;
            string ext = Path.GetExtension(phys);
            if (!AssetExtensions.Contains(ext)) continue;

            string normPath = cand.TrimStart('/');
            string refKey = "resources/" + normPath;

            ResourceItem item;
            if (!collected.TryGetValue(refKey, out item))
            {
                if (!File.Exists(phys))
                {
                    item = new ResourceItem { Ref = refKey, OrigPath = cand, Missing = true, Reason = "文件不存在" };
                    collected[refKey] = item;
                    AddMissingSample(report, refKey);
                    return false;
                }
                long bytes = new FileInfo(phys).Length;
                if (bytes > MaxFileBytes)
                {
                    item = new ResourceItem { Ref = refKey, OrigPath = cand, Missing = true, Reason = "超过单文件上限" };
                    collected[refKey] = item;
                    report.SkippedOversize++;
                    AddMissingSample(report, refKey + "（超过30MB）");
                    return false;
                }
                if (report.TotalResourceBytes + bytes > MaxTotalBytes || collected.Count >= MaxFiles)
                {
                    report.Truncated = true;
                    item = new ResourceItem { Ref = refKey, OrigPath = cand, Missing = true, Reason = "超出导出总量上限" };
                    collected[refKey] = item;
                    return false;
                }
                item = new ResourceItem { Ref = refKey, OrigPath = cand, PhysPath = phys, Bytes = bytes };
                collected[refKey] = item;
            }
            if (item.Missing) return false;
            replaced = item.Ref;
            return true;
        }
        return false;
    }

    private bool TryMapPhysical(string rootRelative, string siteRoot, out string physPath)
    {
        physPath = null;
        try
        {
            string mapped = Path.GetFullPath(Server.MapPath("~" + (rootRelative.StartsWith("/") ? rootRelative : "/" + rootRelative)));
            if (!mapped.StartsWith(siteRoot, StringComparison.OrdinalIgnoreCase)) return false;
            physPath = mapped;
            return true;
        }
        catch { return false; }
    }

    private static void AddMissingSample(ExportReport report, string text)
    {
        if (report.MissingSamples.Count < 20) report.MissingSamples.Add(text);
    }

    private static int ParseInt(string s)
    {
        int v; return int.TryParse(s, out v) ? v : 0;
    }

    // ── ZIP 打包 ──────────────────────────────────────────────

    private byte[] BuildZip(string json, Dictionary<string, ResourceItem> collected)
    {
        try { ZipConstants.DefaultCodePage = 65001; } catch { } // 中文文件名按 UTF-8
        using (var ms = new MemoryStream())
        {
            using (var zip = new ZipOutputStream(ms))
            {
                zip.SetLevel(6);
                PutEntry(zip, "legacy-export.json", Encoding.UTF8.GetBytes(json));
                foreach (var item in collected.Values)
                {
                    if (item.Missing || string.IsNullOrEmpty(item.PhysPath)) continue;
                    PutEntry(zip, item.Ref, File.ReadAllBytes(item.PhysPath));
                }
                zip.Finish();
            }
            return ms.ToArray();
        }
    }

    private static void PutEntry(ZipOutputStream zip, string name, byte[] bytes)
    {
        // IsUnicodeText 置位 EFS 标志：JSZip/Windows/Linux 解压工具才能按 UTF-8 读取中文条目名
        var entry = new ZipEntry(name) { DateTime = DateTime.Now, IsUnicodeText = true };
        zip.PutNextEntry(entry);
        zip.Write(bytes, 0, bytes.Length);
        zip.CloseEntry();
    }

    // ── 预览报告 ──────────────────────────────────────────────

    private void ShowReport(ExportReport report)
    {
        var sb = new StringBuilder();
        sb.Append("<div class='mgr-report'>");
        sb.Append("<h3>统计结果</h3>");
        sb.Append("<table><tr><th>项目</th><th>数量</th></tr>");
        sb.AppendFormat("<tr><td>班级（Room）</td><td>{0}</td></tr>", report.ClassCount);
        sb.AppendFormat("<tr><td>学生（Students）</td><td>{0}</td></tr>", report.StudentCount);
        sb.AppendFormat("<tr><td>课程（Courses，按当前筛选）</td><td>{0}</td></tr>", report.CourseCount);
        sb.AppendFormat("<tr><td>可迁移资源文件（去重）</td><td class='ok'>{0}（合计 {1:F1} MB）</td></tr>",
            report.ResourceFiles, report.TotalResourceBytes / 1024.0 / 1024.0);
        sb.AppendFormat("<tr><td>学号重复</td><td class='{1}'>{0}</td></tr>", report.DuplicateStudentCount,
            report.DuplicateStudentCount > 0 ? "warn" : "ok");
        sb.AppendFormat("<tr><td>课程内指向旧站 .aspx 页面的链接（不迁移）</td><td>{0}</td></tr>", report.PageLinks);
        sb.AppendFormat("<tr><td>外部网站链接（不迁移）</td><td>{0}</td></tr>", report.ExternalLinks);
        sb.AppendFormat("<tr><td>缺失/超限资源引用</td><td class='{1}'>{0}</td></tr>", report.MissingRefs,
            report.MissingRefs > 0 ? "warn" : "ok");
        sb.AppendFormat("<tr><td>含 Windows 非法字符的路径（跨平台跳过）</td><td>{0}</td></tr>", report.UnportableRefs);
        sb.Append("</table>");
        if (report.MissingSamples.Count > 0)
        {
            sb.Append("<h3>缺失/超限样例（最多20条）</h3><ul>");
            foreach (string s in report.MissingSamples) sb.Append("<li>").Append(HttpUtility.HtmlEncode(s)).Append("</li>");
            sb.Append("</ul>");
        }
        if (report.Truncated) sb.Append("<p class='warn'>资源总量超出上限，导出包将不完整，请联系管理员调整上限。</p>");
        sb.Append("<p>确认无误后点击「导出 ZIP 包」下载，然后到新平台插件中心上传导入。</p></div>");
        LiteralReport.Text = sb.ToString();
    }
}
