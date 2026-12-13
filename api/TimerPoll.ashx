<%@ WebHandler Language="C#" Class="TimerPoll" %>

using System;
using System.Data;
using System.Text;
using System.Web;
using Newtonsoft.Json;

/// <summary>
/// 学生端活动计时接口：返回本班当前倒计时的绝对结束时间
/// </summary>
public class TimerPoll : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "application/json";
        context.Response.ContentEncoding = Encoding.UTF8;

        if (!LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            WriteJson(context, new { code = 0, msg = "请先登录学生账号" });
            return;
        }

        LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
        if (cook.Sgrade <= 0 || cook.Sclass <= 0)
        {
            WriteJson(context, new { code = 1, active = false });
            return;
        }

        DataTable dt = new LearnSite.BLL.ActivityTimer().GetCurrent(cook.Sgrade, cook.Sclass);
        WriteJson(context, BuildState(dt));
    }

    private static object BuildState(DataTable dt)
    {
        if (dt == null || dt.Rows.Count == 0)
            return new { code = 1, active = false };

        DataRow r = dt.Rows[0];
        int status = Convert.ToInt32(r["Tstatus"]);
        long endTimeMs = 0;
        long remainMs = 0;

        if (status == 2)
        {
            int remain = r["Tremain"] == DBNull.Value ? 0 : Convert.ToInt32(r["Tremain"]);
            if (remain < 0) { remain = 0; }
            remainMs = remain * 1000L;
        }
        else if (status == 1 && r["Tend"] != DBNull.Value)
        {
            endTimeMs = ToUnixMs(Convert.ToDateTime(r["Tend"]));
        }

        return new
        {
            code = 1,
            active = true,
            tid = Convert.ToInt32(r["Tid"]),
            status = status,
            title = Convert.ToString(r["Ttitle"]),
            duration = Convert.ToInt32(r["Tduration"]),
            startMs = ToUnixMs(Convert.ToDateTime(r["Tstart"])),
            endTimeMs = endTimeMs,
            remainMs = remainMs,
            serverNowMs = DateTimeOffset.Now.ToUnixTimeMilliseconds()
        };
    }

    private static long ToUnixMs(DateTime dt)
    {
        return new DateTimeOffset(DateTime.SpecifyKind(dt, DateTimeKind.Local)).ToUnixTimeMilliseconds();
    }

    private static void WriteJson(HttpContext context, object data)
    {
        context.Response.Write(JsonConvert.SerializeObject(data));
    }

    public bool IsReusable
    {
        get { return false; }
    }
}
