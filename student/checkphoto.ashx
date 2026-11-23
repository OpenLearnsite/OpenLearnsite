<%@ WebHandler Language="C#" Class="checkphoto" %>

using System;
using System.Data;
using System.IO;
using System.Web;

/// <summary>
/// 设备台账照片（只读）。学生、组长、教师都可以看，但不能上传或删除。
/// 路径只允许落在 ~/upload/ledger/ 下，避免用 pid 猜出别的文件。
/// </summary>
public class checkphoto : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        bool student = LearnSite.Common.CookieHelp.IsStudentLogin();
        bool teacher = context.Request.Cookies[LearnSite.Common.CookieHelp.teaCookieNname] != null;
        if (!student && !teacher)
        {
            context.Response.StatusCode = 403;
            context.Response.End();
            return;
        }

        int pid;
        if (!int.TryParse(context.Request.QueryString["pid"], out pid) || pid <= 0)
        {
            context.Response.StatusCode = 404;
            context.Response.End();
            return;
        }

        LearnSite.BLL.Check bll = new LearnSite.BLL.Check();
        DataTable t = bll.GetPhoto(pid);
        if (t.Rows.Count == 0)
        {
            context.Response.StatusCode = 404;
            context.Response.End();
            return;
        }

        string rel = t.Rows[0]["Ppath"] == DBNull.Value ? "" : t.Rows[0]["Ppath"].ToString();
        if (rel.IndexOf("~/upload/ledger/", StringComparison.OrdinalIgnoreCase) != 0)
        {
            context.Response.StatusCode = 403;
            context.Response.End();
            return;
        }

        string full;
        try { full = context.Server.MapPath(rel); }
        catch { context.Response.StatusCode = 404; context.Response.End(); return; }

        if (!File.Exists(full))
        {
            context.Response.StatusCode = 404;
            context.Response.End();
            return;
        }

        string ext = Path.GetExtension(full).ToLower();
        if (ext == ".png") { context.Response.ContentType = "image/png"; }
        else if (ext == ".gif") { context.Response.ContentType = "image/gif"; }
        else { context.Response.ContentType = "image/jpeg"; }

        context.Response.AddHeader("Cache-Control", "private, max-age=600");
        context.Response.WriteFile(full);
    }

    public bool IsReusable
    {
        get { return true; }
    }
}
