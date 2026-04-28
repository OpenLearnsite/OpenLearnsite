<%@ WebHandler Language="C#" Class="SiteStats" %>

using System;
using System.Data;
using System.Web;
using Newtonsoft.Json;

public class SiteStats : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "application/json";
        context.Response.Charset = "utf-8";
        context.Response.Cache.SetCacheability(HttpCacheability.NoCache);

        var stats = new
        {
            courses   = LearnSite.DBUtility.DbHelperSQL.TableCounts("Courses"),
            students  = LearnSite.DBUtility.DbHelperSQL.TableCounts("Students"),
            works     = LearnSite.DBUtility.DbHelperSQL.TableCounts("Works"),
            uptime    = LearnSite.Common.Computer.GetServerTickCount(),
            startTime = LearnSite.Common.Computer.GetServerProcessStartTime(),
            memoryMB  = LearnSite.Common.Computer.GetServerAspNetWorkingSet(),
            dbSize    = GetDbSize()
        };

        context.Response.Write(JsonConvert.SerializeObject(stats));
    }

    private static string GetDbSize()
    {
        try
        {
            DataSet ds = LearnSite.DBUtility.DbHelperSQL.Query("EXEC sp_spaceused");
            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                return ds.Tables[0].Rows[0]["database_size"].ToString().Trim();
        }
        catch { }
        return "";
    }

    public bool IsReusable { get { return false; } }
}
