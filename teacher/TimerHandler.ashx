<%@ WebHandler Language="C#" Class="TimerHandler" %>

using System;
using System.Data;
using System.Text;
using System.Web;
using Newtonsoft.Json;

/// <summary>
/// 教师端活动计时接口：开始、暂停、继续、停止、查询当前状态
/// </summary>
public class TimerHandler : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "application/json";
        context.Response.ContentEncoding = Encoding.UTF8;

        if (!LearnSite.Common.CookieHelp.IsTeacherLogin())
        {
            WriteJson(context, new { code = 0, msg = "请先登录教师账号" });
            return;
        }

        string action = (context.Request["action"] ?? "state").Trim().ToLower();
        switch (action)
        {
            case "start":
                Start(context);
                break;
            case "pause":
                Control(context, "pause");
                break;
            case "resume":
                Control(context, "resume");
                break;
            case "stop":
                Control(context, "stop");
                break;
            case "state":
            default:
                WriteCurrent(context);
                break;
        }
    }

    /// <summary>
    /// 开始计时：duration=秒，title=标题，grade/class=当前班级
    /// </summary>
    private void Start(HttpContext context)
    {
        int grade, classId, duration;
        if (!int.TryParse(context.Request["grade"], out grade) || grade <= 0
            || !int.TryParse(context.Request["class"], out classId) || classId <= 0
            || !int.TryParse(context.Request["duration"], out duration) || duration <= 0)
        {
            WriteJson(context, new { code = 0, msg = "计时参数无效" });
            return;
        }

        LearnSite.Model.TeaCook tcook = new LearnSite.Model.TeaCook();
        string title = context.Request["title"] ?? "活动计时";
        int tid = new LearnSite.BLL.ActivityTimer().Start(tcook.Hid, grade, classId, title, duration);
        if (tid <= 0)
        {
            WriteJson(context, new { code = 0, msg = "计时开始失败，请稍后重试" });
            return;
        }

        WriteCurrent(context, grade, classId);
    }

    /// <summary>
    /// 暂停 / 继续 / 停止
    /// </summary>
    private void Control(HttpContext context, string action)
    {
        int grade, classId, tid;
        if (!int.TryParse(context.Request["grade"], out grade) || grade <= 0
            || !int.TryParse(context.Request["class"], out classId) || classId <= 0
            || !int.TryParse(context.Request["tid"], out tid) || tid <= 0)
        {
            WriteJson(context, new { code = 0, msg = "计时参数无效" });
            return;
        }

        LearnSite.BLL.ActivityTimer bll = new LearnSite.BLL.ActivityTimer();
        bool ok;
        if (action == "pause") { ok = bll.Pause(tid, grade, classId); }
        else if (action == "resume") { ok = bll.Resume(tid, grade, classId); }
        else { ok = bll.Stop(tid, grade, classId); }

        if (!ok)
        {
            WriteJson(context, new { code = 0, msg = "操作失败，计时可能已结束" });
            return;
        }

        WriteCurrent(context, grade, classId);
    }

    /// <summary>
    /// 按请求中的年级班级返回当前计时状态
    /// </summary>
    private void WriteCurrent(HttpContext context)
    {
        int grade, classId;
        if (!int.TryParse(context.Request["grade"], out grade) || grade <= 0
            || !int.TryParse(context.Request["class"], out classId) || classId <= 0)
        {
            WriteJson(context, new { code = 0, msg = "班级信息无效" });
            return;
        }
        WriteCurrent(context, grade, classId);
    }

    private void WriteCurrent(HttpContext context, int grade, int classId)
    {
        DataTable dt = new LearnSite.BLL.ActivityTimer().GetCurrent(grade, classId);
        WriteJson(context, BuildState(dt));
    }

    /// <summary>
    /// 把计时记录转换为前端需要的绝对时间状态
    /// </summary>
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
        // 数据库中的时间由本应用写入，按服务器本地时区转换为 Unix 毫秒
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
