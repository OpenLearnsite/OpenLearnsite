using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Web;

/// <summary>
/// 协作文档历史版本接口（教师专用）：
///   action=list     列出版本清单 JSON
///   action=download 下载指定版本（ver=版本号，缺省为当前版本）
///   action=rollback 回滚到指定版本（ver=版本号），成功返回新的当前版本号
/// 权限：教师登录 + 活动 Ltype=45 + 本课程任课教师。
/// </summary>
public partial class vibeoffice_api_history : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();

        int lid = ParseInt(Request.QueryString["lid"]);
        int gid = ParseInt(Request.QueryString["gid"]);
        string action = (Request.QueryString["action"] ?? "list").Trim().ToLowerInvariant();
        if (lid <= 0 || gid <= 0)
        {
            Fail("参数错误。");
            return;
        }

        LearnSite.Model.ListMenu lmodel = new LearnSite.BLL.ListMenu().GetModel(lid);
        if (lmodel == null || !lmodel.Lxid.HasValue || !lmodel.Ltype.HasValue || lmodel.Ltype.Value != 45)
        {
            Fail("活动不存在或不是在线 Office 活动。");
            return;
        }
        int mid = lmodel.Lxid.Value;
        int cid = lmodel.Lcid.HasValue ? lmodel.Lcid.Value : 0;

        if (!CanManage(cid))
        {
            Fail("没有权限查看该课程的历史版本。");
            return;
        }

        LearnSite.Model.Mission mission = null;
        try
        {
            mission = new LearnSite.BLL.Mission().GetModel(mid);
        }
        catch
        {
        }
        if (mission == null)
        {
            Fail("活动不存在。");
            return;
        }
        string ext = LearnSite.Common.CoopHistory.ExtForMission(mission);

        string root = Server.MapPath("~/vibeoffice/data");
        string dir = LearnSite.Common.CoopHistory.FindGroupDir(root, cid, mid, gid);
        if (string.IsNullOrEmpty(dir))
        {
            Fail("该组还没有保存过文档。");
            return;
        }

        if (action == "rollback")
        {
            Rollback(dir, gid, ext, lid);
            return;
        }
        if (action == "reset")
        {
            Reset(dir, gid, ext, lid, mid);
            return;
        }
        if (action == "download")
        {
            Download(dir, gid, ext, lid);
            return;
        }
        ListVersions(dir, gid, ext);
    }

    private void ListVersions(string dir, int gid, string ext)
    {
        List<LearnSite.Common.CoopHistory.VersionInfo> list = LearnSite.Common.CoopHistory.List(dir, gid, ext);
        StringBuilder sb = new StringBuilder();
        sb.Append("{\"ok\":true,\"versions\":[");
        for (int i = 0; i < list.Count; i++)
        {
            if (i > 0) sb.Append(',');
            LearnSite.Common.CoopHistory.VersionInfo v = list[i];
            sb.Append("{\"version\":").Append(v.Version);
            sb.Append(",\"time\":").Append(JsonString(v.Time));
            sb.Append(",\"saver\":").Append(JsonString(v.Saver));
            sb.Append(",\"pos\":").Append(JsonString(v.Pos));
            sb.Append(",\"size\":").Append(v.Size);
            sb.Append(",\"current\":").Append(v.IsCurrent ? "true" : "false");
            sb.Append('}');
        }
        sb.Append("]}");
        WriteJson(sb.ToString());
    }

    private void Download(string dir, int gid, string ext, int lid)
    {
        int version = ParseInt(Request.QueryString["ver"]);
        string path = version > 0
            ? LearnSite.Common.CoopHistory.SnapshotPath(dir, gid, version, ext)
            : LearnSite.Common.CoopHistory.TargetPath(dir, gid, ext);
        if (!File.Exists(path))
        {
            Fail("该版本文件不存在。");
            return;
        }

        string downloadName = "第" + lid + "号活动_第" + gid + "组"
            + (version > 0 ? "_第" + version + "版" : "_当前版") + "." + ext;
        byte[] data = File.ReadAllBytes(path);
        Response.Clear();
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        Response.Cache.SetNoStore();
        Response.Cache.SetExpires(DateTime.UtcNow.AddMinutes(-1));
        Response.ContentType = "application/octet-stream";
        Response.AddHeader("Content-Disposition", "attachment; filename*=UTF-8''" + HttpUtility.UrlEncode(downloadName));
        Response.BinaryWrite(data);
        Response.End();
    }

    private void Rollback(string dir, int gid, string ext, int lid)
    {
        int version = ParseInt(Request.QueryString["ver"]);
        if (version <= 0)
        {
            RollbackDone(lid, gid, false, "请选择要回滚的版本。", 0);
            return;
        }

        string operatorName = TeacherName() + "（回滚）";

        int newVersion;
        string error;
        if (!LearnSite.Common.CoopHistory.Rollback(dir, gid, ext, version, operatorName, out newVersion, out error))
        {
            RollbackDone(lid, gid, false, string.IsNullOrEmpty(error) ? "回滚失败。" : error, 0);
            return;
        }
        RollbackDone(lid, gid, true, "已回滚到第 " + version + " 版，当前为第 " + newVersion + " 版。", newVersion);
    }

    /// <summary>redirect=1 时回到历史版本页并提示结果，否则返回 JSON（供脚本调用）。</summary>
    private void RollbackDone(int lid, int gid, bool ok, string message, int newVersion)
    {
        if (Request.QueryString["redirect"] == "1")
        {
            Response.Redirect(ResolveUrl("~/vibeoffice/coophistory.aspx") + "?lid=" + lid + "&gid=" + gid
                + "&msg=" + HttpUtility.UrlEncode(message), false);
            return;
        }
        if (ok) WriteJson("{\"ok\":true,\"version\":" + newVersion + "}");
        else Fail(message);
    }

    /// <summary>重置：用活动范例（表格无范例时生成空白工作簿）产生新版本，历史版本保留。</summary>
    private void Reset(string dir, int gid, string ext, int lid, int mid)
    {
        string template = null;
        try
        {
            string tplDir = Server.MapPath("~/vibeoffice/data/_tpl");
            string candidate = Path.Combine(tplDir, mid + "." + ext);
            if (File.Exists(candidate)) template = candidate;
        }
        catch
        {
        }

        string operatorName = TeacherName() + "（重置）";
        int newVersion;
        string error;
        if (!LearnSite.Common.CoopHistory.Reset(dir, gid, ext, template, operatorName, out newVersion, out error))
        {
            RollbackDone(lid, gid, false, string.IsNullOrEmpty(error) ? "重置失败。" : error, 0);
            return;
        }
        string source = template != null ? "范例" : "空白文档";
        RollbackDone(lid, gid, true, "已重置为" + source + "，当前为第 " + newVersion + " 版。", newVersion);
    }

    private string TeacherName()
    {
        try
        {
            LearnSite.Model.TeaCook tea = new LearnSite.Model.TeaCook();
            string name = string.IsNullOrEmpty(tea.Hnick) ? tea.Hname : tea.Hnick;
            return HttpUtility.UrlDecode(name == null ? "" : name);
        }
        catch
        {
            return "教师";
        }
    }

    /* ------------------------------------------------------------ 权限与路径 */

    private bool CanManage(int cid)
    {
        int hid = 0;
        try
        {
            hid = new LearnSite.Model.TeaCook().Hid;
        }
        catch
        {
        }
        LearnSite.Model.Courses course = null;
        try
        {
            course = new LearnSite.BLL.Courses().GetModel(cid);
        }
        catch
        {
        }
        if (course == null) return false;
        return !course.Chid.HasValue || course.Chid.Value <= 0 || course.Chid.Value == hid;
    }

    /* ------------------------------------------------------------ JSON 工具 */

    private void Fail(string message)
    {
        WriteJson("{\"ok\":false,\"message\":" + JsonString(message) + "}");
    }

    private void WriteJson(string json)
    {
        Response.Clear();
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        Response.Cache.SetNoStore();
        Response.ContentType = "application/json";
        Response.ContentEncoding = Encoding.UTF8;
        Response.Write(json);
        Response.End();
    }

    private static string JsonString(string value)
    {
        if (value == null) return "\"\"";
        StringBuilder sb = new StringBuilder("\"");
        foreach (char ch in value)
        {
            switch (ch)
            {
                case '"': sb.Append("\\\""); break;
                case '\\': sb.Append("\\\\"); break;
                case '\r': sb.Append("\\r"); break;
                case '\n': sb.Append("\\n"); break;
                case '\t': sb.Append("\\t"); break;
                default:
                    if (ch < ' ') sb.Append(' ');
                    else sb.Append(ch);
                    break;
            }
        }
        return sb.Append('"').ToString();
    }

    private static int ParseInt(string value)
    {
        int result;
        if (!string.IsNullOrEmpty(value) && int.TryParse(value.Trim(), out result) && result > 0) return result;
        return 0;
    }
}
