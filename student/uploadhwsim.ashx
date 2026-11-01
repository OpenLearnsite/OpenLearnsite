<%@ WebHandler Language="C#" Class="uploadhwsim" %>

using System;
using System.IO;
using System.Text;
using System.Web;
using Newtonsoft.Json.Linq;

/// <summary>
/// 学生端「硬件模拟」作品保存接口。
/// 请求体：{ xml: mxml 文本, code: MicroPython 代码, png: 工作区截图 dataURL, auto: bool }
/// 返回：成功 "OK"，失败 "FAIL"。
/// </summary>
public class uploadhwsim : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "text/plain; charset=utf-8";
        context.Response.ContentEncoding = Encoding.UTF8;
        context.Response.Charset = "utf-8";

        string id = context.Request.QueryString["id"];
        if (string.IsNullOrEmpty(id) || id.Split('-').Length < 3)
        {
            context.Response.Write("FAIL");
            return;
        }

        if (!LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            context.Response.Write("FAIL");
            return;
        }

        string body;
        using (StreamReader reader = new StreamReader(context.Request.InputStream, Encoding.UTF8))
        {
            body = reader.ReadToEnd();
        }
        if (string.IsNullOrEmpty(body))
        {
            context.Response.Write("FAIL");
            return;
        }

        try
        {
            JObject jo = JObject.Parse(body);
            string xml = jo["xml"] == null ? "" : jo["xml"].ToString();
            string code = jo["code"] == null ? "" : jo["code"].ToString();
            string png = jo["png"] == null ? "" : jo["png"].ToString();

            LearnSite.BLL.Works bll = new LearnSite.BLL.Works();
            bll.SaveHwsim(id, xml, code, png);
            context.Response.Write("OK");
        }
        catch
        {
            context.Response.Write("FAIL");
        }
    }

    public bool IsReusable
    {
        get { return false; }
    }
}
