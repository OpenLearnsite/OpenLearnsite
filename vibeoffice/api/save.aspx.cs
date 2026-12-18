using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using System.Web.UI;

/// <summary>
/// 在线 Office 保存接口：把学生文件写到 vibeoffice/data，并同步一条作品记录
/// 说明：不改动平台核心代码，只沿用现有 Works / MenuWorks / Signin 的数据约定，
/// 因此保存后的分数会照常出现在「学习汇总」与闯关状态里。
/// </summary>
public partial class vibeoffice_api_save : System.Web.UI.Page
{
    private const int MaxBytes = 40 * 1024 * 1024; // 单次保存上限 40MB

    private static readonly string[] DocExts = { "docx", "docm", "dotx", "dotm", "xlsx", "xlsm", "xltx", "xltm", "pptx", "pptm", "ppsx", "ppsm", "potx", "potm", "rtf", "txt", "md", "html", "htm", "csv" };

    private bool _written;

    protected void Page_Load(object sender, EventArgs e)
    {
        Response.ContentType = "application/json";
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        try
        {
            Handle();
        }
        catch (Exception ex)
        {
            WriteJson("{\"ok\":false,\"message\":" + JsonString("保存失败：" + ex.Message) + "}");
        }
    }

    private void Handle()
    {
        if (!LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            WriteJson("{\"ok\":false,\"message\":" + JsonString("请先登录学生账号") + "}");
            return;
        }

        int lid = ParseInt(Request.QueryString["lid"]);
        if (lid <= 0)
        {
            WriteJson("{\"ok\":false,\"message\":" + JsonString("活动参数错误") + "}");
            return;
        }

        LearnSite.BLL.ListMenu lbll = new LearnSite.BLL.ListMenu();
        LearnSite.Model.ListMenu lmodel = lbll.GetModel(lid);
        if (lmodel == null || !lmodel.Lxid.HasValue)
        {
            WriteJson("{\"ok\":false,\"message\":" + JsonString("活动不存在") + "}");
            return;
        }

        LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
        string snum = cook.Snum == null ? "" : cook.Snum.Trim();
        if (!IsSafeNum(snum))
        {
            WriteJson("{\"ok\":false,\"message\":" + JsonString("读取学生信息失败，请重新登录") + "}");
            return;
        }

        string name = Request.QueryString["name"];
        string ext = ExtOf(name);
        if (!IsDocExt(ext))
        {
            WriteJson("{\"ok\":false,\"message\":" + JsonString("不支持保存这种文件类型：" + ext) + "}");
            return;
        }

        byte[] data = ReadBody();
        if (data == null)
        {
            WriteJson("{\"ok\":false,\"message\":" + JsonString("没有收到文件内容") + "}");
            return;
        }
        if (data.Length == 0)
        {
            WriteJson("{\"ok\":false,\"message\":" + JsonString("文件内容为空") + "}");
            return;
        }
        if (data.Length > MaxBytes)
        {
            WriteJson("{\"ok\":false,\"message\":" + JsonString("文件超过 40MB，无法保存") + "}");
            return;
        }

        int lxid = lmodel.Lxid.Value;
        int cid = Convert.ToInt32(lmodel.Lcid);

        // 与平台作品目录一致：data/学年/年级/班级/课程/活动，只把根目录换成 data
        string dir = Path.Combine(Server.MapPath("~/vibeoffice/data"),
            cook.Syear.ToString(), cook.Sgrade.ToString(), cook.Sclass.ToString(),
            cid.ToString(), lxid.ToString());
        if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

        LearnSite.BLL.Works wbll = new LearnSite.BLL.Works();
        LearnSite.Model.Works exist = wbll.GetModelByStu(lmodel.Lxid.Value, snum);
        if (exist != null && exist.Wcheck)
        {
            // 老师已评价过就不再覆盖：先拦下来，避免留下改了却提交不了的文件
            WriteJson("{\"ok\":false,\"message\":" + JsonString("老师已评价本次作品，不能再提交；如需修改请联系老师") + "}");
            return;
        }

        // 同名文件可能被别的窗口刚改过：baseline 不一致时让前端确认覆盖
        string target = Path.Combine(dir, snum + "." + ext);
        bool force = Request.QueryString["force"] == "1";
        string baseline = Request.QueryString["base"];
        if (!force)
        {
            long currentTicks = File.Exists(target) ? File.GetLastWriteTimeUtc(target).Ticks : 0;
            if (string.IsNullOrEmpty(baseline) && currentTicks != 0)
            {
                WriteConflict();
                return;
            }
            if (!string.IsNullOrEmpty(baseline) && baseline != currentTicks.ToString())
            {
                WriteConflict();
                return;
            }
        }

        WriteFile(target, data);

        // 同一学生同一活动只保留一份文档，换编辑器类型时清掉旧扩展名
        CleanOtherExt(dir, snum, ext);

        // 兼容期清理：早期扁平目录 data/{活动编号}/ 里的同一学生文件不再使用，删掉避免两份并存
        string flatDir = Server.MapPath("~/vibeoffice/data/" + lid);
        if (!string.Equals(flatDir, dir, StringComparison.OrdinalIgnoreCase))
        {
            CleanOtherExt(flatDir, snum, "");
        }

        int score = 0;

        string title = "";
        try
        {
            LearnSite.Model.Mission mmodel = new LearnSite.BLL.Mission().GetModel(lxid);
            if (mmodel != null) title = mmodel.Mtitle;
        }
        catch
        {
        }
        if (string.IsNullOrEmpty(title)) title = lmodel.Ltitle;

        string relUrl = "/vibeoffice/api/file.aspx?lid=" + lid + "&num=" + HttpUtility.UrlEncode(snum);
        string wfile = snum + "." + ext;
        string wtitle = (title == null ? "" : title);
        if (wtitle.Length > 200) wtitle = wtitle.Substring(0, 200);

        DateTime now = DateTime.Now;
        int wid = 0;
        if (exist != null)
        {
            wid = exist.Wid;
            // 跨天提交沿用平台的“编辑天数”统计
            bool sameDay = exist.Wdate.HasValue && exist.Wdate.Value.DayOfYear == now.DayOfYear && exist.Wdate.Value.Year == now.Year;
            if (sameDay)
            {
                wbll.UpdateWorkUp(wid, relUrl, wfile, data.Length, now, true, "", wtitle);
            }
            else
            {
                wbll.UpdateWorkUpday(wid, relUrl, wfile, data.Length, now, true, "", wtitle);
            }
        }
        else
        {
            LearnSite.Model.Works m = new LearnSite.Model.Works();
            m.Wnum = snum;
            m.Wcid = cid;
            m.Wmid = lxid;
            m.Wmsort = lmodel.Lsort.HasValue ? lmodel.Lsort.Value : 0;
            m.Wfilename = wfile;
            m.Wtype = "34";
            m.Wurl = relUrl;
            m.Wlength = data.Length;
            m.Wdate = now;
            m.Wip = cook.LoginIp;
            m.Wtime = LearnSite.Common.Computer.TimePassed().ToString();
            m.Wcan = true;
            m.Wcheck = false;
            m.Wegg = 12;
            m.Whit = 0;
            m.Wgrade = cook.Sgrade;
            m.Wterm = cook.ThisTerm;
            m.Wsid = cook.Sid;
            m.Wclass = cook.Sclass;
            m.Wname = cook.Sname;
            m.Wyear = cook.Syear;
            m.Wlid = lid;
            m.Wthumbnail = "";
            m.Wtitle = wtitle;
            m.Woffice = false;
            m.Wflash = false;
            m.Werror = false;
            m.Wscore = score;
            wid = wbll.AddWorkUp(m);
        }

        // 学生保存只记“已提交”，分数由教师在 workcheck / circleshow 里评
        LearnSite.DBUtility.DbHelperSQL.ExecuteSql(
            "update Works set Wpass=1 where Wid=@Wid",
            new SqlParameter[] { new SqlParameter("@Wid", wid) });

        try
        {
            // 活动完成记录：与上传类活动一致，重复保存仍只保留一条
            wbll.EnsureMenuWorksCompletion(cook.Sid, lid, DateTime.Parse(cook.LoginTime), now);
        }
        catch
        {
        }
        try
        {
            new LearnSite.BLL.Signin().UpdateQwork(cook.Sid, cid);
        }
        catch
        {
        }

        string mtime = File.GetLastWriteTimeUtc(target).Ticks.ToString();
        WriteJson("{\"ok\":true,\"score\":" + score + ",\"size\":" + data.Length
            + ",\"mtime\":" + JsonString(mtime)
            + ",\"time\":" + JsonString(now.ToString("HH:mm:ss")) + "}");
    }

    private byte[] ReadBody()
    {
        if (Request.ContentLength <= 0) return null;
        if (Request.ContentLength > MaxBytes + 1024) return null;

        Stream input = Request.InputStream;
        try { input.Position = 0; }
        catch { }
        using (MemoryStream ms = new MemoryStream())
        {
            input.CopyTo(ms);
            return ms.ToArray();
        }
    }

    private static void WriteFile(string path, byte[] data)
    {
        string temp = path + ".tmp";
        using (FileStream fs = new FileStream(temp, FileMode.Create, FileAccess.Write, FileShare.None))
        {
            fs.Write(data, 0, data.Length);
            fs.Flush();
        }
        if (File.Exists(path)) File.Delete(path);
        File.Move(temp, path);
    }

    private static void CleanOtherExt(string dir, string snum, string keepExt)
    {
        if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return;
        string[] files = Directory.GetFiles(dir, snum + ".*");
        foreach (string f in files)
        {
            string ext = ExtOf(f);
            if (ext == keepExt) continue;
            if (!IsDocExt(ext)) continue;
            try { File.Delete(f); }
            catch { }
        }
    }

    private void WriteConflict()
    {
        WriteJson("{\"ok\":false,\"conflict\":true,\"message\":" + JsonString("该文件已被其他窗口保存过") + "}");
    }

    private void WriteJson(string json)
    {
        if (_written) return;
        _written = true;
        Response.Write(json);
    }

    private static string ExtOf(string name)
    {
        if (string.IsNullOrEmpty(name)) return "";
        int index = name.LastIndexOf('.');
        if (index < 0 || index == name.Length - 1) return "";
        return name.Substring(index + 1).Trim().ToLowerInvariant();
    }

    private static bool IsDocExt(string ext)
    {
        if (string.IsNullOrEmpty(ext)) return false;
        return Array.IndexOf(DocExts, ext) >= 0;
    }

    /// <summary>
    /// 学号直接用作文件名，只允许字母、数字、连字符和下划线
    /// </summary>
    private static bool IsSafeNum(string num)
    {
        if (string.IsNullOrEmpty(num) || num.Length > 30) return false;
        foreach (char c in num)
        {
            if (!(char.IsLetterOrDigit(c) || c == '-' || c == '_')) return false;
        }
        return true;
    }

    private static int ParseInt(string value)
    {
        int result;
        if (!string.IsNullOrEmpty(value) && int.TryParse(value.Trim(), out result) && result > 0) return result;
        return 0;
    }

    private static string JsonString(string value)
    {
        return "\"" + HttpUtility.JavaScriptStringEncode(value == null ? "" : value) + "\"";
    }
}
