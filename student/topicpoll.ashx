<%@ WebHandler Language="C#" Class="TopicPoll" %>

using System;
using System.Web;

public class TopicPoll : IHttpHandler, System.Web.SessionState.IRequiresSessionState
{
    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "application/json";
        context.Response.Charset = "utf-8";
        context.Response.Cache.SetCacheability(HttpCacheability.NoCache);

        if (!LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            context.Response.Write("{\"count\":-1}");
            return;
        }

        string lidStr = context.Request["lid"] ?? "";
        if (!LearnSite.Common.WordProcess.IsNum(lidStr))
        {
            context.Response.Write("{\"count\":-1}");
            return;
        }

        try
        {
            LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
            int lid = int.Parse(lidStr);
            LearnSite.BLL.ListMenu lbll = new LearnSite.BLL.ListMenu();
            LearnSite.Model.ListMenu lmodel = lbll.GetModel(lid);
            if (lmodel == null || !lmodel.Lxid.HasValue)
            {
                context.Response.Write("{\"count\":-1}");
                return;
            }
            int tid = lmodel.Lxid.Value;
            LearnSite.BLL.TopicReply rbll = new LearnSite.BLL.TopicReply();
            int count = rbll.GetReplyCount(cook.Sgrade, cook.Sclass, tid);
            context.Response.Write("{\"count\":" + count + "}");
        }
        catch
        {
            context.Response.Write("{\"count\":-1}");
        }
    }

    public bool IsReusable { get { return false; } }
}
