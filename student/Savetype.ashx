<%@ WebHandler Language="C#" Class="Savetype" %>

using System;
using System.Web;

public class Savetype : IHttpHandler {

    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentEncoding = System.Text.Encoding.UTF8;
        context.Response.Charset = "utf-8";
        context.Response.ContentType = "text/plain; charset=utf-8";
        string Ptid = context.Request.QueryString["Ptid"].ToString();
        string TypeScore = context.Request.Form["Ts"].ToString();

        LearnSite.BLL.Ptyper bll = new LearnSite.BLL.Ptyper();
        context.Response.Write(bll.Savemytype(Ptid, TypeScore));

        // 打字积分：文章打字按 Typer.Ttype 区分中英文，套用后台优秀速度线；
        // 同时顺带发每日首练、结算周榜（开关关闭或参数为 0 时自动跳过）
        try
        {
            int ptid, speed;
            if (Int32.TryParse(Ptid, out ptid) && Int32.TryParse(TypeScore, out speed))
            {
                LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
                if (cook.Sid > 0 && ptid > 0)
                {
                    LearnSite.Common.PointEngine.OnTypeArticle(cook.Sid, ptid, speed);
                }
            }
        }
        catch { }
    } 
        
    public bool IsReusable {
        get {
            return false;
        }
    }    

}
