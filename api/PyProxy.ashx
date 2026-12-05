<%@ WebHandler Language="C#" Class="PyProxy" %>

using System;
using System.IO;
using System.Net;
using System.Text;
using System.Web;

/// <summary>
/// 学生端 Pyodide 的 requests 抓取代理：只允许访问白名单站点，避免浏览器 CORS 限制。
/// 与 flowchart/pyodide-loader.js 里的 PROXY_HOSTS 保持一致。
/// </summary>
public class PyProxy : IHttpHandler
{
    // 可按教学需要增删；子域名自动允许（如 www.baidu.com）
    private static readonly string[] Whitelist = new string[]
    {
        "baidu.com",
        "bing.com",
        "qq.com",
        "163.com",
        "sina.com.cn",
        "sohu.com",
        "w3school.com.cn",
        "example.com",
        "python.org"
    };

    private const int MaxBytes = 5 * 1024 * 1024;
    private const int MaxRedirects = 3;

    public void ProcessRequest(HttpContext context)
    {
        if (!LearnSite.Common.CookieHelp.IsStudentLogin() && !LearnSite.Common.CookieHelp.IsTeacherLogin())
        {
            WriteError(context, 403, "请先登录后再访问外站资源");
            return;
        }

        string target = context.Request["url"];
        Uri current;
        if (string.IsNullOrEmpty(target) ||
            !Uri.TryCreate(target, UriKind.Absolute, out current) ||
            (current.Scheme != Uri.UriSchemeHttp && current.Scheme != Uri.UriSchemeHttps))
        {
            WriteError(context, 400, "网址格式不正确");
            return;
        }

        try
        {
            for (int hop = 0; hop <= MaxRedirects; hop++)
            {
                if (!IsAllowed(current))
                {
                    WriteError(context, 403, "该网站不在允许访问的白名单内：" + current.Host);
                    return;
                }

                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(current);
                req.Method = "GET";
                req.Timeout = 10000;
                req.ReadWriteTimeout = 10000;
                req.AllowAutoRedirect = false;
                req.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/126.0.0.0 Safari/537.36";
                req.Accept = "text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8";
                req.Headers["Accept-Language"] = "zh-CN,zh;q=0.9";

                HttpWebResponse resp = null;
                try
                {
                    resp = (HttpWebResponse)req.GetResponse();
                }
                catch (WebException we)
                {
                    resp = we.Response as HttpWebResponse;
                    if (resp == null)
                    {
                        WriteError(context, 502, "访问外站失败：" + we.Message);
                        return;
                    }
                }

                using (resp)
                {
                    int code = (int)resp.StatusCode;
                    if (code >= 300 && code < 400 && !string.IsNullOrEmpty(resp.Headers["Location"]))
                    {
                        Uri next = new Uri(current, resp.Headers["Location"]);
                        if (!IsAllowed(next))
                        {
                            WriteError(context, 403, "跳转到了未授权的网站：" + next.Host);
                            return;
                        }
                        current = next;
                        continue;
                    }

                    context.Response.StatusCode = code;
                    context.Response.ContentType = string.IsNullOrEmpty(resp.ContentType)
                        ? "text/html; charset=utf-8"
                        : resp.ContentType;

                    using (Stream input = resp.GetResponseStream())
                    {
                        byte[] buffer = new byte[8192];
                        int total = 0, read;
                        while ((read = input.Read(buffer, 0, buffer.Length)) > 0)
                        {
                            total += read;
                            if (total > MaxBytes)
                            {
                                break;
                            }
                            context.Response.OutputStream.Write(buffer, 0, read);
                        }
                    }
                    return;
                }
            }

            WriteError(context, 502, "跳转次数过多");
        }
        catch (Exception ex)
        {
            WriteError(context, 502, "访问外站失败：" + ex.Message);
        }
    }

    private static bool IsAllowed(Uri uri)
    {
        if (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps) return false;
        if (uri.Port != 80 && uri.Port != 443) return false;

        string host = (uri.Host ?? "").ToLowerInvariant();
        foreach (string domain in Whitelist)
        {
            if (host == domain || host.EndsWith("." + domain, StringComparison.Ordinal))
                return true;
        }
        return false;
    }

    private static void WriteError(HttpContext context, int status, string message)
    {
        context.Response.TrySkipIisCustomErrors = true;
        context.Response.StatusCode = status;
        context.Response.ContentType = "text/plain; charset=utf-8";
        context.Response.Write(message);
    }

    public bool IsReusable
    {
        get { return false; }
    }
}
