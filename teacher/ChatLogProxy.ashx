<%@ WebHandler Language="C#" Class="Teacher_ChatLogProxy" %>

using System;
using System.Linq;
using System.Globalization;
using System.Web;
using LearnSite.ChatServer;
using Newtonsoft.Json;

public class Teacher_ChatLogProxy : IHttpHandler
{
    private const int DefaultHistoryCount = 50;
    private const int MaxHistoryCount = 200;

    public void ProcessRequest(HttpContext context)
    {
        string action = context.Request["action"] ?? "events";

        var server = context.Application["LearnSite.ChatServer.Instance"] as ChatServer;

        int n;
        if (!int.TryParse(context.Request["n"], out n))
            n = DefaultHistoryCount;

        if (n < 1)
            n = DefaultHistoryCount;

        if (n > MaxHistoryCount)
            n = MaxHistoryCount;

        switch (action)
        {
            case "history":
                HandleHistory(context, n, server);
                break;

            case "alerts":
                context.Response.ContentType = "application/json; charset=utf-8";
                var alerts = SensitiveAlertStore.GetRecent(n);
                var data = alerts.Select(a => new
                {
                    time = a.Time.ToString("HH:mm:ss"),
                    group = a.Group,
                    sname = a.Sname,
                    snum = a.Snum,
                    filtered = a.FilteredWord,
                    original = a.OriginalWord,
                    hits = a.Hits
                }).ToList();
                context.Response.Write(JsonConvert.SerializeObject(data));
                break;

            case "alertcount":
                context.Response.ContentType = "text/plain; charset=utf-8";
                context.Response.Write(SensitiveAlertStore.UnreadCount.ToString());
                break;

            case "markread":
                SensitiveAlertStore.MarkAllRead();
                context.Response.ContentType = "text/plain; charset=utf-8";
                context.Response.Write("ok");
                break;

            case "messages":
                context.Response.ContentType = "text/plain; charset=utf-8";
                if (server == null)
                {
                    context.Response.Write("服务器未初始化。");
                    return;
                }
                var messages = server.GetRecentMessages(n);
                context.Response.Write(string.Join("\n", messages));
                break;

            default: // events
                context.Response.ContentType = "text/plain; charset=utf-8";
                if (server == null)
                {
                    context.Response.Write("服务器未初始化。请刷新页面重试。");
                    return;
                }
                var events = server.GetRecentEvents(n);
                context.Response.Write(string.Join("\n", events));
                break;
        }
    }

    private static void HandleHistory(HttpContext context, int n, ChatServer server)
    {
        context.Response.ContentType = "application/json; charset=utf-8";

        if (!IsTeacherAuthorized(context))
        {
            context.Response.StatusCode = 401;
            context.Response.Write("{\"success\":false,\"msg\":\"Unauthorized\"}");
            return;
        }

        DateTime date;
        string dateText = (context.Request["date"] ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(dateText))
        {
            date = DateTime.Today;
        }
        else if (!DateTime.TryParseExact(dateText, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
        {
            context.Response.StatusCode = 400;
            context.Response.Write("{\"success\":false,\"msg\":\"Invalid date\"}");
            return;
        }

        string keyword = NormalizeFilter(context.Request["keyword"], 40);
        string group = NormalizeFilter(context.Request["group"], 20);
        string logDir = server != null ? server.LogDir : context.Server.MapPath("~/log/chat");
        var service = new ChatLogQueryService(logDir);
        var history = service.Query(date, keyword, group, n)
            .Select(item => new
            {
                time = item.Time,
                group = item.Group,
                sname = item.Sname,
                snum = item.Snum,
                message = item.Message
            })
            .ToList();

        context.Response.Write(JsonConvert.SerializeObject(new
        {
            success = true,
            date = date.ToString("yyyy-MM-dd"),
            keyword = keyword,
            group = group,
            count = history.Count,
            items = history
        }));
    }

    private static string NormalizeFilter(string value, int maxLength)
    {
        string text = (value ?? string.Empty).Trim();
        if (text.Length > maxLength)
            text = text.Substring(0, maxLength);
        return text;
    }

    private static bool IsTeacherAuthorized(HttpContext context)
    {
        try
        {
            if (context.Request.Cookies[LearnSite.Common.CookieHelp.teaCookieNname] == null)
                return false;

            LearnSite.Model.TeaCook teaCook = new LearnSite.Model.TeaCook();
            return teaCook != null && teaCook.Ss == LearnSite.Common.CookieHelp.teaCookieNname && teaCook.IsExist();
        }
        catch
        {
            return false;
        }
    }

    public bool IsReusable { get { return false; } }
}
