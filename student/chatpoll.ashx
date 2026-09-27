<%@ WebHandler Language="C#" Class="chatpoll" %>

using System;
using System.Web;
using Newtonsoft.Json;

public class chatpoll : IHttpHandler, System.Web.SessionState.IRequiresSessionState
{
    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentEncoding = System.Text.Encoding.UTF8;
        context.Response.Charset = "utf-8";
        context.Response.ContentType = "application/json; charset=utf-8";
        context.Response.Cache.SetCacheability(HttpCacheability.NoCache);

        var empty = new LearnSite.Common.chathistory.ChatPollResult
        {
            lastIndex = 0,
            items = new System.Collections.Generic.List<LearnSite.Common.chathistory.ChatPollItem>()
        };

        if (!LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            context.Response.Write(JsonConvert.SerializeObject(empty));
            return;
        }

        int since = 0;
        int max = 30;
        int.TryParse(context.Request["since"], out since);
        if (since < 0)
        {
            since = 0;
        }

        if (!string.IsNullOrEmpty(context.Request["max"]))
        {
            int.TryParse(context.Request["max"], out max);
        }

        if (max <= 0)
        {
            max = 30;
        }

        if (max > 100)
        {
            max = 100;
        }

        try
        {
            LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
            LearnSite.BLL.Students dbll = new LearnSite.BLL.Students();
            int sgroup = dbll.GetSgroup(cook.Sid);
            //与 chat.aspx 使用同一套隔离键，保证轮询拉取的是本班本节课本组的消息
            string scope = LearnSite.Common.chathistory.BuildScope(cook.Sgrade, cook.Sclass, sgroup);
            var result = LearnSite.Common.chathistory.GetMessagesSince(since, scope, max);
            context.Response.Write(JsonConvert.SerializeObject(result));
        }
        catch
        {
            context.Response.Write(JsonConvert.SerializeObject(empty));
        }
    }

    public bool IsReusable
    {
        get
        {
            return false;
        }
    }
}
