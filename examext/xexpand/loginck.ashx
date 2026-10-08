<%@ WebHandler Language="C#" Class="Loginck" %>
using System.Web;
//using System.Web.Script.Serialization;
//using System.Collections.Generic;

public class Loginck : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "text/plain";
        string mode = context.Request["mode"];  //查询模式
        string json = "{\"Stat\":\"nlogin\"}";  //默认未登录
        switch (mode) {
            case "cs"://学生在线测试
                if (LearnSite.Common.CookieHelp.IsStudentLogin())
                {
                    LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
                    //context.Response.Write(context.Server.UrlDecode(cook.Sname));           
                    //context.Response.Write(Sgrade + "." + Sclass + "班");
                    string mySnum = cook.Snum;  //学生登录账号
                    string Sgrade = cook.Sgrade.ToString().Trim();  //年级、班级、姓名
                    string Sclass = cook.Sclass.ToString().Trim();
                    string Sname = context.Server.UrlDecode(cook.Sname);
                    json = "{\"Stat\":\"slogin\",\"Snum\":\"" + mySnum+ "\",\"Sname\":\"" + Sname + "\"}";
                }
                break;
            case "gl"://教师在线管理    (LearnSite.Common.CookieHelp.IsManagerLogin())
                if  (LearnSite.Common.CookieHelp.IsTeacherLogin())
                {
                    LearnSite.Model.TeaCook tcook = new LearnSite.Model.TeaCook();
                    //int Rhid = tcook.Hid;context.Response.Write(Rhid);  //自增ID
                    //context.Response.Write(context.Server.UrlDecode(tcook.Hnick));  //姓名昵称
                    string hnick = context.Server.UrlDecode(tcook.Hnick);
                    json = "{\"Stat\":\"tlogin\",\"hnick\":\"" + hnick+ "\"}";
                }
                else if (LearnSite.Common.CookieHelp.IsManagerLogin())  //  Hpermiss??
                {
                    json = "{\"Stat\":\"tlogin\",\"hnick\":\"管理员\"}";
                }
                break;
            default:
                break;
        }
        context.Response.Write(json);
        //context.Response.End();
    }

    public bool IsReusable
    {
        get
        {
            return false;
        }
    }
}