<%@ WebHandler Language="C#" Class="Teacher_ChatLogProxy" %>

using System;
using System.Linq;
using System.Web;
using LearnSite.ChatServer;
using Newtonsoft.Json;

public class Teacher_ChatLogProxy : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        string action = context.Request["action"] ?? "events";

        var server = context.Application["LearnSite.ChatServer.Instance"] as ChatServer;

        int n;
        if (!int.TryParse(context.Request["n"], out n))
            n = 50;

        switch (action)
        {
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

    public bool IsReusable { get { return false; } }
}
