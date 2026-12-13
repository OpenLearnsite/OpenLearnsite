<%@ WebHandler Language="C#" Class="NoticeHandler" %>

using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using System.Web.SessionState;
using Newtonsoft.Json;

/// <summary>
/// 教师端学习通知接口：发送、已读统计、撤回、通知记录
/// </summary>
public class NoticeHandler : IHttpHandler, IRequiresSessionState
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

        LearnSite.Model.TeaCook tcook = new LearnSite.Model.TeaCook();
        string action = (context.Request["action"] ?? "").Trim().ToLower();

        switch (action)
        {
            case "send":
                Send(context, tcook);
                break;
            case "stats":
                Stats(context, tcook);
                break;
            case "revoke":
                Revoke(context, tcook);
                break;
            case "stopfloat":
                StopFloat(context, tcook);
                break;
            case "currentfloat":
                CurrentFloat(context, tcook);
                break;
            case "listteacher":
                ListTeacher(context, tcook);
                break;
            default:
                WriteJson(context, new { code = 0, msg = "无效请求" });
                break;
        }
    }

    /// <summary>
    /// 发送通知：content=正文，grade/class=当前班级，snums=学号逗号分隔，token=防重复提交令牌
    /// </summary>
    private void Send(HttpContext context, LearnSite.Model.TeaCook tcook)
    {
        int Hid = tcook.Hid;
        string token = context.Request["token"] ?? "";
        string last = context.Session[Hid + "noticeToken"] as string;
        if (string.IsNullOrEmpty(last) || token != last)
        {
            WriteJson(context, new { code = 0, msg = "页面已过期，请刷新后重试" });
            return;
        }

        string content = (context.Request["content"] ?? "").Trim();
        if (content.Length == 0)
        {
            WriteJson(context, new { code = 0, msg = "请输入通知内容" });
            return;
        }
        if (content.Length > 500)
            content = content.Substring(0, 500);

        // 标题选填；是否悬浮与悬浮位置（top/bottom，默认底部）
        string title = (context.Request["title"] ?? "").Trim();
        if (title.Length > 100)
            title = title.Substring(0, 100);
        bool isFloat = (context.Request["float"] ?? "0").Trim() == "1";
        string fpos = (context.Request["pos"] ?? "").Trim().ToLower();
        if (fpos != "top" && fpos != "bottom")
            fpos = "bottom";

        int grade, cls;
        if (!int.TryParse(context.Request["grade"], out grade) || grade <= 0
            || !int.TryParse(context.Request["class"], out cls) || cls <= 0)
        {
            WriteJson(context, new { code = 0, msg = "班级信息无效" });
            return;
        }

        // 级别（必选）：1=绿色任务、2=黄色提醒、3=红色警告
        int level;
        if (!int.TryParse(context.Request["level"], out level) || level < 1 || level > 3)
        {
            WriteJson(context, new { code = 0, msg = "请选择通知级别（绿色任务 / 黄色提醒 / 红色警告）" });
            return;
        }

        string[] snums = (context.Request["snums"] ?? "").Split(',');
        Dictionary<string, int> map = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        DataSet ds = new LearnSite.BLL.Students().GetStudentsSnumSidSname(grade, cls);
        if (ds != null && ds.Tables.Count > 0)
        {
            foreach (DataRow row in ds.Tables[0].Rows)
            {
                string sn = Convert.ToString(row["Snum"]).Trim();
                int sid = Convert.ToInt32(row["Sid"]);
                if (sn.Length > 0 && sid > 0 && !map.ContainsKey(sn))
                    map[sn] = sid;
            }
        }

        List<LearnSite.Model.NoticeTarget> targets = new List<LearnSite.Model.NoticeTarget>();
        HashSet<int> seen = new HashSet<int>();
        int skipped = 0;
        foreach (string raw in snums)
        {
            string sn = (raw ?? "").Trim();
            if (sn.Length == 0)
                continue;
            int sid;
            if (!map.TryGetValue(sn, out sid) || sid <= 0)
            {
                skipped++;
                continue;
            }
            if (!seen.Add(sid))
                continue;
            LearnSite.Model.NoticeTarget t = new LearnSite.Model.NoticeTarget();
            t.Nsid = sid;
            t.Snum = sn;
            targets.Add(t);
        }

        if (targets.Count == 0)
        {
            WriteJson(context, new { code = 0, msg = "没有找到可发送的学生，请重新勾选" });
            return;
        }

        int nid = new LearnSite.BLL.Notice().Publish(Hid, title, content, grade, cls, isFloat, fpos, level, targets);
        if (nid <= 0)
        {
            WriteJson(context, new { code = 0, msg = "通知发送失败，请稍后重试" });
            return;
        }

        string newToken = Guid.NewGuid().ToString("N");
        context.Session[Hid + "noticeToken"] = newToken;

        WriteJson(context, new
        {
            code = 1,
            nid = nid,
            total = targets.Count,
            skipped = skipped,
            token = newToken
        });
    }

    /// <summary>
    /// 单条通知的已读统计与未读名单
    /// </summary>
    private void Stats(HttpContext context, LearnSite.Model.TeaCook tcook)
    {
        int nid;
        if (!int.TryParse(context.Request["nid"], out nid) || nid <= 0)
        {
            WriteJson(context, new { code = 0, msg = "通知编号无效" });
            return;
        }

        LearnSite.BLL.Notice bll = new LearnSite.BLL.Notice();
        DataTable model = bll.GetModel(nid, tcook.Hid);
        if (model == null)
        {
            WriteJson(context, new { code = 0, msg = "通知不存在或无权查看" });
            return;
        }

        DataRow mr = model.Rows[0];
        int total = 0;
        int read = 0;
        List<object> unread = new List<object>();

        DataSet ds = bll.GetTargets(nid, tcook.Hid);
        if (ds != null && ds.Tables.Count > 0)
        {
            foreach (DataRow r in ds.Tables[0].Rows)
            {
                total++;
                if (Convert.ToBoolean(r["Tread"]))
                {
                    read++;
                }
                else
                {
                    unread.Add(new
                    {
                        snum = Convert.ToString(r["Snum"]),
                        sname = Convert.ToString(r["Sname"])
                    });
                }
            }
        }

        DateTime dt = Convert.ToDateTime(mr["Ndate"]);
        WriteJson(context, new
        {
            code = 1,
            nid = nid,
            content = Convert.ToString(mr["Ncontent"]),
            date = dt.ToString("yyyy-MM-dd"),
            time = dt.ToString("HH:mm"),
            total = total,
            read = read,
            revoked = Convert.ToBoolean(mr["Nrevoke"]),
            unread = unread
        });
    }

    /// <summary>
    /// 撤回通知（已读的也撤回）
    /// </summary>
    private void Revoke(HttpContext context, LearnSite.Model.TeaCook tcook)
    {
        int nid;
        if (!int.TryParse(context.Request["nid"], out nid) || nid <= 0)
        {
            WriteJson(context, new { code = 0, msg = "通知编号无效" });
            return;
        }

        bool ok = new LearnSite.BLL.Notice().Revoke(nid, tcook.Hid);
        if (ok)
            WriteJson(context, new { code = 1 });
        else
            WriteJson(context, new { code = 0, msg = "撤回失败，通知可能已撤回" });
    }

    /// <summary>
    /// 停止本班学生页面上正在悬浮的通知
    /// </summary>
    private void StopFloat(HttpContext context, LearnSite.Model.TeaCook tcook)
    {
        int grade, cls;
        if (!int.TryParse(context.Request["grade"], out grade) || grade <= 0
            || !int.TryParse(context.Request["class"], out cls) || cls <= 0)
        {
            WriteJson(context, new { code = 0, msg = "班级信息无效" });
            return;
        }

        int affected = new LearnSite.BLL.Notice().StopFloat(tcook.Hid, grade, cls);
        if (affected > 0)
            WriteJson(context, new { code = 1, stopped = affected });
        else
            WriteJson(context, new { code = 0, msg = "当前没有正在悬浮的通知" });
    }

    /// <summary>
    /// 本班当前正在悬浮的通知（发布弹窗回显用）
    /// </summary>
    private void CurrentFloat(HttpContext context, LearnSite.Model.TeaCook tcook)
    {
        int grade, cls;
        if (!int.TryParse(context.Request["grade"], out grade) || grade <= 0
            || !int.TryParse(context.Request["class"], out cls) || cls <= 0)
        {
            WriteJson(context, new { code = 0, msg = "班级信息无效" });
            return;
        }

        DataTable dt = new LearnSite.BLL.Notice().GetActiveFloat(tcook.Hid, grade, cls);
        if (dt == null || dt.Rows.Count == 0)
        {
            WriteJson(context, new { code = 1, has = false });
            return;
        }

        DataRow r = dt.Rows[0];
        string pos = Convert.ToString(r["Nfpos"]);
        if (pos != "top" && pos != "bottom")
            pos = "bottom";

        WriteJson(context, new
        {
            code = 1,
            has = true,
            nid = Convert.ToInt32(r["Nid"]),
            title = Convert.ToString(r["Ntitle"]),
            content = Convert.ToString(r["Ncontent"]),
            pos = pos,
            level = Convert.ToInt32(r["Ntype"])
        });
    }

    /// <summary>
    /// 本班通知记录（含已读统计）
    /// </summary>
    private void ListTeacher(HttpContext context, LearnSite.Model.TeaCook tcook)
    {
        int grade, cls;
        if (!int.TryParse(context.Request["grade"], out grade) || grade <= 0
            || !int.TryParse(context.Request["class"], out cls) || cls <= 0)
        {
            WriteJson(context, new { code = 0, msg = "班级信息无效" });
            return;
        }

        DataSet ds = new LearnSite.BLL.Notice().GetTeacherList(tcook.Hid, grade, cls, 20);
        List<object> list = new List<object>();
        if (ds != null && ds.Tables.Count > 0)
        {
            foreach (DataRow r in ds.Tables[0].Rows)
            {
                DateTime dt = Convert.ToDateTime(r["Ndate"]);
                list.Add(new
                {
                    nid = Convert.ToInt32(r["Nid"]),
                    content = Convert.ToString(r["Ncontent"]),
                    date = dt.ToString("yyyy-MM-dd"),
                    time = dt.ToString("HH:mm"),
                    total = Convert.ToInt32(r["Ttotal"]),
                    read = Convert.ToInt32(r["TreadCount"]),
                    revoked = Convert.ToBoolean(r["Nrevoke"])
                });
            }
        }

        WriteJson(context, new { code = 1, list = list });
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
