<%@ WebHandler Language="C#" Class="VersionCheckProxy" %>

using System;
using System.Net;
using System.Text;
using System.Web;

public class VersionCheckProxy : IHttpHandler
{
    private const string ReleaseLogUrl = "https://gitee.com/nylon26/openlearnsite/raw/master/release.log";
    private const string UpdateJsonUrl  = "https://gitee.com/nylon26/openlearnsite/raw/master/update.json";

    public void ProcessRequest(HttpContext context)
    {
        string type = context.Request["type"] ?? "log";
        string targetUrl = type == "json" ? UpdateJsonUrl : ReleaseLogUrl;

        context.Response.Charset = "utf-8";
        context.Response.Cache.SetCacheability(HttpCacheability.NoCache);

        try
        {
            using (WebClient wc = new WebClient())
            {
                wc.Encoding = Encoding.UTF8;
                wc.Headers[HttpRequestHeader.UserAgent] = "LearnSite-VersionCheck/1.0";
                string content = wc.DownloadString(targetUrl);
                context.Response.ContentType = type == "json" ? "application/json" : "text/plain";
                context.Response.Write(content);
            }
        }
        catch (Exception ex)
        {
            context.Response.StatusCode = 502;
            context.Response.ContentType = "text/plain";
            context.Response.Write("proxy error: " + ex.Message);
        }
    }

    public bool IsReusable { get { return false; } }
}
