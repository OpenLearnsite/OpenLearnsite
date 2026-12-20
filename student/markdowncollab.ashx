<%@ WebHandler Language="C#" Class="markdowncollab" %>

using System;
using System.IO;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using LearnSite.ChatServer;

/// <summary>
/// Markdown 小组协作 HTTP 入口：
/// join（校验 Cookie 与学生所在小组后签发协作令牌）、poll（轮询/降级同步）、
/// op（降级提交文本操作）、title（同步标题）、save（保存作品到全组）。
/// </summary>
public class markdowncollab : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "application/json; charset=utf-8";
        context.Response.ContentEncoding = Encoding.UTF8;
        context.Response.Charset = "utf-8";
        context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
        context.Response.Cache.SetNoStore();
        try
        {
            if (!LearnSite.Common.CookieHelp.IsStudentLogin())
            {
                context.Response.Write(Err("auth", "请先登录学生账号"));
                return;
            }
            LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
            if (cook.Sid <= 0 || string.IsNullOrEmpty(cook.Snum))
            {
                context.Response.Write(Err("auth", "请先登录学生账号"));
                return;
            }
            string snum = cook.Snum.Trim();
            string sname = HttpUtility.UrlDecode(cook.Sname ?? "");
            string action = (context.Request.QueryString["action"] ?? "").Trim().ToLowerInvariant();

            if (action == "join")
            {
                int lid;
                int.TryParse((context.Request.QueryString["lid"] ?? "").Trim(), out lid);
                context.Response.Write(MarkdownCollabHub.Instance.Join(lid, cook));
                return;
            }

            if (action == "poll")
            {
                string token = (context.Request.QueryString["token"] ?? "").Trim();
                int since = -1;
                string sinceStr = (context.Request.QueryString["since"] ?? "").Trim();
                if (!int.TryParse(sinceStr, out since)) since = -1;
                context.Response.Write(MarkdownCollabHub.Instance.Poll(token, snum, since));
                return;
            }

            if (action == "op")
            {
                JObject body = ReadJsonBody(context);
                if (body == null)
                {
                    context.Response.Write(Err("invalid", "缺少请求内容"));
                    return;
                }
                string token = body["token"] == null ? "" : body["token"].ToString();
                int baseRev = 0;
                if (body["baseRev"] != null) int.TryParse(body["baseRev"].ToString(), out baseRev);
                JArray op = body["op"] as JArray;
                string cid = body["cid"] == null ? "" : body["cid"].ToString();
                context.Response.Write(MarkdownCollabHub.Instance.ApplyOpHttp(token, snum, baseRev, op, cid));
                return;
            }

            if (action == "title")
            {
                JObject body = ReadJsonBody(context);
                if (body == null)
                {
                    context.Response.Write(Err("invalid", "缺少请求内容"));
                    return;
                }
                string token = body["token"] == null ? "" : body["token"].ToString();
                string title = body["title"] == null ? "" : body["title"].ToString();
                context.Response.Write(MarkdownCollabHub.Instance.UpdateTitleHttp(token, snum, title));
                return;
            }

            if (action == "save")
            {
                context.Response.Write(MarkdownCollabSave.Save(context, cook, sname));
                return;
            }

            context.Response.Write(Err("invalid", "未知操作"));
        }
        catch (Exception ex)
        {
            context.Response.Write(Err("error", ex.Message));
        }
    }

    private static JObject ReadJsonBody(HttpContext context)
    {
        try
        {
            if (context.Request.InputStream != null && context.Request.InputStream.CanSeek)
                context.Request.InputStream.Position = 0;
            using (StreamReader reader = new StreamReader(context.Request.InputStream, Encoding.UTF8))
            {
                string raw = reader.ReadToEnd();
                if (string.IsNullOrEmpty(raw)) return null;
                return JObject.Parse(raw);
            }
        }
        catch
        {
            return null;
        }
    }

    private static string Err(string code, string message)
    {
        var o = new JObject();
        o["ok"] = false;
        o["code"] = code ?? "";
        o["message"] = message ?? "";
        return o.ToString(Formatting.None);
    }

    public bool IsReusable
    {
        get { return false; }
    }
}
