<%@ WebHandler Language="C#" Class="ztype_play" %>

using System;
using System.Web;

/// <summary>
/// 打字游戏入口：先校验学生游戏券，再输出 index.html。
/// 这样直接收藏 /ztype/index.html 也拿不到券后游戏，避免绕过积分。
/// </summary>
public class ztype_play : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        try
        {
            if (!LearnSite.Common.CookieHelp.IsTeacherLogin())
            {
                LearnSite.Model.Cook ck = new LearnSite.Model.Cook();
                if (!ck.IsExist() || !LearnSite.Common.CookieHelp.HasGameTicket("ztype"))
                {
                    context.Response.Redirect("../student/pointgame.aspx", false);
                    return;
                }
            }
        }
        catch
        {
            // 校验异常时按无券处理，避免绕过
            context.Response.Redirect("../student/pointgame.aspx", false);
            return;
        }

        context.Response.ContentType = "text/html";
        context.Response.ContentEncoding = System.Text.Encoding.UTF8;
        context.Response.WriteFile(context.Server.MapPath("~/ztype/index.html"));
    }

    public bool IsReusable
    {
        get { return false; }
    }
}
