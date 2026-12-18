using System;
using System.IO;
using System.Web;
using System.Web.UI;

/// <summary>
/// 在线 Office 文件读取接口：data 目录被目录级封禁，学生的文档只能从这里取
/// 学生只能读自己的文件，教师可读本活动下任意学生的文件
/// </summary>
public partial class vibeoffice_api_file : System.Web.UI.Page
{
    private static readonly string[] DocExts = { "docx", "docm", "dotx", "dotm", "xlsx", "xlsm", "xltx", "xltm", "pptx", "pptm", "ppsx", "ppsm", "potx", "potm", "rtf", "txt", "md", "html", "htm", "csv" };

    protected void Page_Load(object sender, EventArgs e)
    {
        int lid = ParseInt(Request.QueryString["lid"]);
        string num = Request.QueryString["num"];
        bool meta = Request.QueryString["meta"] == "1";

        bool isStu = LearnSite.Common.CookieHelp.IsStudentLogin();
        bool isTea = LearnSite.Common.CookieHelp.IsTeacherLogin();
        if (!isStu && !isTea)
        {
            Deny("请先登录");
            return;
        }

        // 范例文件：登录用户都可以取，用于学生首次进入或点“重新载入”时恢复
        if (Request.QueryString["tpl"] == "1")
        {
            ServeTemplate();
            return;
        }

        if (lid <= 0 || !IsSafeNum(num))
        {
            Deny("参数错误");
            return;
        }
        num = num.Trim();

        if (!isTea)
        {
            LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
            string mine = cook.Snum == null ? "" : cook.Snum.Trim();
            if (mine.Length == 0 || mine != num)
            {
                Deny("只能查看自己的文档");
                return;
            }
        }

        LearnSite.Model.ListMenu lmodel = new LearnSite.BLL.ListMenu().GetModel(lid);
        if (lmodel == null || !lmodel.Lxid.HasValue)
        {
            Deny("活动不存在");
            return;
        }
        int lxid = lmodel.Lxid.Value;
        int cid = Convert.ToInt32(lmodel.Lcid);

        // 作品目录与平台一致：data/学年/年级/班级/课程/活动
        // 学生保存时用的是自己 Cookie 里的学年/年级/班级，读取必须保持同一口径
        int year = 0;
        int grade = 0;
        int cls = 0;
        if (isStu)
        {
            LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
            year = cook.Syear;
            grade = cook.Sgrade;
            cls = cook.Sclass;
        }
        else
        {
            LearnSite.Model.Works wmodel = new LearnSite.BLL.Works().GetModelByStu(lxid, num);
            if (wmodel != null)
            {
                year = wmodel.Wyear.HasValue ? wmodel.Wyear.Value : 0;
                grade = wmodel.Wgrade.HasValue ? wmodel.Wgrade.Value : 0;
                cls = wmodel.Wclass.HasValue ? wmodel.Wclass.Value : 0;
            }
        }

        string root = Server.MapPath("~/vibeoffice/data");
        string path = null;
        if (year > 0 && grade > 0 && cls > 0)
        {
            path = FindFile(Path.Combine(root, year.ToString(), grade.ToString(), cls.ToString(),
                cid.ToString(), lxid.ToString()), num);
        }

        // 学生升年级后旧文件仍在原目录，或记录与目录不一致时，按作品记录里的年/级/班再试一次
        if (path == null)
        {
            LearnSite.Model.Works wmodel2 = new LearnSite.BLL.Works().GetModelByStu(lxid, num);
            if (wmodel2 != null && wmodel2.Wyear.HasValue && wmodel2.Wgrade.HasValue && wmodel2.Wclass.HasValue
                && (wmodel2.Wyear.Value != year || wmodel2.Wgrade.Value != grade || wmodel2.Wclass.Value != cls))
            {
                path = FindFile(Path.Combine(root, wmodel2.Wyear.Value.ToString(), wmodel2.Wgrade.Value.ToString(),
                    wmodel2.Wclass.Value.ToString(), cid.ToString(), lxid.ToString()), num);
            }
        }

        if (path == null)
        {
            // 兼容早期扁平结构：data/{活动编号}/{学号}.ext
            path = FindFile(Path.Combine(root, lid.ToString()), num);
        }

        // 教师预览：作品记录里没写学年/年级/班级时，直接按目录结构在本科目+活动下找
        if (path == null && isTea)
        {
            string[] yearDirs = Directory.GetDirectories(root);
            foreach (string y in yearDirs)
            {
                if (path != null) break;
                if (Path.GetFileName(y).StartsWith("_")) continue;
                foreach (string g in Directory.GetDirectories(y))
                {
                    if (path != null) break;
                    foreach (string c in Directory.GetDirectories(g))
                    {
                        string dir = Path.Combine(c, cid.ToString(), lxid.ToString());
                        if (Directory.Exists(dir)) path = FindFile(dir, num);
                        if (path != null) break;
                    }
                }
            }
        }

        if (meta)
        {
            Response.ContentType = "application/json";
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            if (path == null)
            {
                Response.Write("{\"exists\":false}");
            }
            else
            {
                FileInfo info = new FileInfo(path);
                Response.Write("{\"exists\":true,\"size\":" + info.Length
                    + ",\"mtime\":\"" + info.LastWriteTimeUtc.Ticks + "\",\"name\":"
                    + "\"" + HttpUtility.JavaScriptStringEncode(Path.GetFileName(path)) + "\"}");
            }
            Response.End();
            return;
        }

        if (path == null)
        {
            Response.StatusCode = 404;
            if (isTea)
            {
                // 教师端给出定位信息，便于排查作品到底存在哪个目录
                string tried = year > 0
                    ? (year + "/" + grade + "/" + cls + "/" + cid + "/" + lxid)
                    : "（无作品记录，按扁平目录 " + lid + " 查找）";
                Response.Write("文档还没有保存过。查找位置：data/" + tried);
            }
            else
            {
                Response.Write("文档还没有保存过");
            }
            Response.End();
            return;
        }

        byte[] data = File.ReadAllBytes(path);
        string fileName = Path.GetFileName(path);
        Response.Clear();
        Response.ContentType = MimeOf(Path.GetExtension(path).TrimStart('.').ToLowerInvariant());
        Response.AddHeader("Content-Disposition", "attachment; filename*=UTF-8''" + HttpUtility.UrlEncode(fileName));
        Response.BinaryWrite(data);
        Response.End();
    }

    /// <summary>
    /// 老师提供的范例文件（data/_tpl/{活动编号}.{扩展名}）
    /// </summary>
    private void ServeTemplate()
    {
        int mid = ParseInt(Request.QueryString["mid"]);
        if (mid <= 0)
        {
            Deny("范例参数错误");
            return;
        }

        string dir = Server.MapPath("~/vibeoffice/data/_tpl");
        string path = FindFile(dir, mid.ToString());
        if (path == null)
        {
            Response.StatusCode = 404;
            Response.Write("老师还没有提供范例文件");
            Response.End();
            return;
        }

        byte[] data = File.ReadAllBytes(path);
        Response.Clear();
        Response.ContentType = MimeOf(Path.GetExtension(path).TrimStart('.').ToLowerInvariant());
        Response.BinaryWrite(data);
        Response.End();
    }

    private static bool IsSafeNum(string num)
    {
        if (string.IsNullOrEmpty(num) || num.Length > 30) return false;
        foreach (char c in num)
        {
            if (!(char.IsLetterOrDigit(c) || c == '-' || c == '_')) return false;
        }
        return true;
    }

    private static string FindFile(string dir, string num)
    {
        if (!Directory.Exists(dir)) return null;
        string[] files = Directory.GetFiles(dir, num + ".*");
        foreach (string f in files)
        {
            string ext = Path.GetExtension(f).TrimStart('.').ToLowerInvariant();
            if (Array.IndexOf(DocExts, ext) >= 0) return f;
        }
        return null;
    }

    private static string MimeOf(string ext)
    {
        switch (ext)
        {
            case "docx":
            case "docm":
            case "dotx":
            case "dotm":
                return "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
            case "xlsx":
            case "xlsm":
            case "xltx":
            case "xltm":
                return "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            case "pptx":
            case "pptm":
            case "ppsx":
            case "ppsm":
            case "potx":
            case "potm":
                return "application/vnd.openxmlformats-officedocument.presentationml.presentation";
            case "txt":
            case "md":
            case "csv":
                return "text/plain; charset=utf-8";
            case "htm":
            case "html":
                return "text/html; charset=utf-8";
            case "rtf":
                return "application/rtf";
            default:
                return "application/octet-stream";
        }
    }

    private void Deny(string message)
    {
        Response.StatusCode = 403;
        Response.ContentType = "text/plain; charset=utf-8";
        Response.Write(message);
        Response.End();
    }

    private static int ParseInt(string value)
    {
        int result;
        if (!string.IsNullOrEmpty(value) && int.TryParse(value.Trim(), out result) && result > 0) return result;
        return 0;
    }
}
