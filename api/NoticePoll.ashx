<%@ WebHandler Language="C#" Class="NoticePoll" %>

using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using Newtonsoft.Json;

/// <summary>
/// 学生端学习通知接口：未读数轮询、未读提醒、通知列表、确认已读
/// </summary>
public class NoticePoll : IHttpHandler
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
        if (cook.Sid <= 0)
        {
            WriteJson(context, new { code = 0, msg = "请先登录学生账号" });
            return;
        }

        string action = (context.Request["action"] ?? "unread").Trim().ToLower();
        switch (action)
        {
            case "list":
                List(context, cook);
                break;
            case "pending":
                Pending(context, cook);
                break;
            case "ack":
                Ack(context, cook);
                break;
            case "unread":
            default:
                Unread(context, cook);
                break;
        }
    }

    /// <summary>
    /// 未读通知数（供学生导航红点轮询）
    /// </summary>
    private void Unread(HttpContext context, LearnSite.Model.Cook cook)
    {
        int count = new LearnSite.BLL.Notice().CountUnread(cook.Sid);
        WriteJson(context, new { code = 1, count = count });
    }

    /// <summary>
    /// 未读提醒：返回未读通知内容（不改变已读状态，等学生点「知道了」再确认）
    /// </summary>
    private void Pending(HttpContext context, LearnSite.Model.Cook cook)
    {
        WriteJson(context, BuildPending(cook));
    }

    /// <summary>
    /// 学生点击「知道了」：把指定通知标记为已读，并返回剩余未读数
    /// </summary>
    private void Ack(HttpContext context, LearnSite.Model.Cook cook)
    {
        int nid;
        if (!int.TryParse(context.Request["nid"], out nid) || nid <= 0)
        {
            WriteJson(context, new { code = 0, msg = "通知编号无效" });
            return;
        }

        LearnSite.BLL.Notice bll = new LearnSite.BLL.Notice();
        bll.MarkRead(cook.Sid, nid);
        int count = bll.CountUnread(cook.Sid);
        WriteJson(context, new { code = 1, count = count });
    }

    /// <summary>
    /// 通知列表（不改变已读状态，由学生点「知道了」逐条确认）
    /// </summary>
    private void List(HttpContext context, LearnSite.Model.Cook cook)
    {
        LearnSite.BLL.Notice bll = new LearnSite.BLL.Notice();
        DataSet ds = bll.GetStudentList(cook.Sid, 100);
        List<object> list = new List<object>();

        if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
        {
            foreach (DataRow r in ds.Tables[0].Rows)
            {
                DateTime dt = Convert.ToDateTime(r["Ndate"]);
                list.Add(new
                {
                    nid = Convert.ToInt32(r["Nid"]),
                    content = Convert.ToString(r["Ncontent"]),
                    title = Convert.ToString(r["Ntitle"]),
                    isFloat = Convert.ToBoolean(r["Nfloat"]),
                    level = Convert.ToInt32(r["Ntype"]),
                    date = dt.ToString("yyyy-MM-dd"),
                    time = dt.ToString("HH:mm"),
                    hname = Convert.ToString(r["Hname"]),
                    isNew = !Convert.ToBoolean(r["Tread"])
                });
            }
        }

        WriteJson(context, new { code = 1, list = list });
    }

    /// <summary>
    /// 构造未读提醒数据
    /// </summary>
    private object BuildPending(LearnSite.Model.Cook cook)
    {
        LearnSite.BLL.Notice bll = new LearnSite.BLL.Notice();
        DataSet ds = bll.GetUnreadList(cook.Sid, 20);
        List<object> list = new List<object>();

        if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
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
                    hname = Convert.ToString(r["Hname"]),
                    level = Convert.ToInt32(r["Ntype"])
                });
            }
        }

        return new { code = 1, count = bll.CountUnread(cook.Sid), list = list, @float = BuildFloat(bll, cook.Sid) };
    }

    /// <summary>
    /// 当前应悬浮显示的通知（教师未点停止前一直显示）
    /// </summary>
    private object BuildFloat(LearnSite.BLL.Notice bll, int Nsid)
    {
        DataTable dt = bll.GetFloat(Nsid);
        if (dt == null || dt.Rows.Count == 0)
            return null;

        DataRow r = dt.Rows[0];
        string pos = Convert.ToString(r["Nfpos"]);
        if (pos != "top" && pos != "bottom")
            pos = "bottom";

        return new
        {
            nid = Convert.ToInt32(r["Nid"]),
            title = Convert.ToString(r["Ntitle"]),
            content = Convert.ToString(r["Ncontent"]),
            pos = pos,
            level = Convert.ToInt32(r["Ntype"]),
            hname = Convert.ToString(r["Hname"])
        };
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
