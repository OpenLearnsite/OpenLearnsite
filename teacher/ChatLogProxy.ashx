<%@ WebHandler Language="C#" Class="Teacher_ChatLogProxy" %>

using System;
using System.Web;
using LearnSite.ChatServer;

public class Teacher_ChatLogProxy : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "text/plain; charset=utf-8";

        var server = context.Application["LearnSite.ChatServer.Instance"] as ChatServer;
        if (server == null)
        {
            context.Response.Write("服务器未初始化。请刷新页面重试。");
            return;
        }

        int maxLines;
        if (!int.TryParse(context.Request["n"], out maxLines))
            maxLines = 50;

        var lines = server.GetRecentEvents(maxLines);
        context.Response.Write(string.Join("\n", lines));
    }

    public bool IsReusable { get { return false; } }
}
