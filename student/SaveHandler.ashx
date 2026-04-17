<%@ WebHandler Language="C#" Class="SaveHandler" %>
using System;
using System.Web;

public class SaveHandler : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "text/plain";
        try
        {
            string mspd = HttpContext.Current.Request.Form["mspd"];
            string lettercountStr = HttpContext.Current.Request.Form["lettercount"];
            string letterrightStr = HttpContext.Current.Request.Form["letterright"];
            string lastminuteStr = HttpContext.Current.Request.Form["lastminute"];
            string allminuteStr = HttpContext.Current.Request.Form["allminute"];
            
            string rstr = "0";
            
            if (!string.IsNullOrEmpty(mspd) && !string.IsNullOrEmpty(lettercountStr))
            {
                decimal speed = 0;
                int lettercount = 0;
                int letterright = 0;
                decimal lastminute = 0;
                int allminute = 0;
                
                decimal.TryParse(mspd, out speed);
                int.TryParse(lettercountStr, out lettercount);
                int.TryParse(letterrightStr, out letterright);
                decimal.TryParse(lastminuteStr, out lastminute);
                int.TryParse(allminuteStr, out allminute);
                
                if (allminute < 3)
                {
                    context.Response.Write("-1");
                    return;
                }
                
                if (lettercount < 210)
                {
                    context.Response.Write("-2");
                    return;
                }
                
                if (lettercount > 0)
                {
                    decimal accuracy = (decimal)letterright / lettercount * 100;
                    if (accuracy < 80)
                    {
                        context.Response.Write("-3");
                        return;
                    }
                }
                
                LearnSite.BLL.Pfinger pbll = new LearnSite.BLL.Pfinger();
                if (pbll.saveSpd(mspd, lettercount, letterright, lastminute))
                    rstr = "1";
            }
            context.Response.Write(rstr);
        }
        catch (Exception ex)
        {
            context.Response.StatusCode = 500;
            context.Response.Write("Error: " + ex.Message);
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