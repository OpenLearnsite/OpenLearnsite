<%@ WebHandler Language="C#" Class="fruitninja_play" %>

using System;
using System.Web;

/// <summary>
/// 键盘水果忍者入口：先校验学生游戏券，再输出 index.html。
/// 直接收藏 /fruitninja/index.html 无法绕过积分。
/// </summary>
public class fruitninja_play : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        try
        {
            if (!LearnSite.Common.CookieHelp.IsTeacherLogin())
            {
                LearnSite.Model.Cook ck = new LearnSite.Model.Cook();
                if (!ck.IsExist() || !LearnSite.Common.CookieHelp.HasGameTicket("fruitninja"))
                {
                    context.Response.Redirect("../student/pointgame.aspx", false);
                    return;
                }
            }
        }
        catch
        {
            context.Response.Redirect("../student/pointgame.aspx", false);
            return;
        }

        context.Response.ContentType = "text/html";
        context.Response.ContentEncoding = System.Text.Encoding.UTF8;
        context.Response.WriteFile(context.Server.MapPath("~/fruitninja/index.html"));
    }

    public bool IsReusable
    {
        get { return false; }
    }
}
