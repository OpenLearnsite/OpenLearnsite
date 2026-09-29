using System;
using System.Collections.Generic;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using LearnSite.Common;

public partial class Teacher_aichatlog : System.Web.UI.Page
{
    protected string FeedbackMessage = string.Empty;
    protected string FeedbackType = "info";
    protected string DetailHtml = "";
    protected string DetailEvents = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        CookieHelp.JudgeTeacherCookies();
        if (!IsPostBack)
        {
            Master.Page.Title = CookieHelp.SetMainPageTitle() + "学生AI对话审查";
            TxtDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            BindGrid();
        }
    }

    protected string GetFeedbackMessage()
    {
        return HttpUtility.JavaScriptStringEncode(FeedbackMessage ?? string.Empty);
    }

    protected string GetFeedbackType()
    {
        return HttpUtility.JavaScriptStringEncode(FeedbackType ?? "info");
    }

    private void SetFeedback(string msg, bool isError)
    {
        FeedbackMessage = msg;
        FeedbackType = isError ? "error" : "success";
    }

    private void BindGrid()
    {
        StringBuilder where = new StringBuilder("1=1");
        // 日期留空则显示全部；否则只看该天
        string dateStr = TxtDate.Text;
        DateTime dt;
        if (dateStr != null && dateStr.Trim().Length > 0 && DateTime.TryParse(dateStr, out dt))
        {
            where.Append(" AND LogDate >= CONVERT(datetime, '" + dt.ToString("yyyy-MM-dd") + "')");
            where.Append(" AND LogDate < DATEADD(day,1,CONVERT(datetime, '" + dt.ToString("yyyy-MM-dd") + "'))");
        }
        string snum = TxtSnum.Text.Trim();
        if (!string.IsNullOrEmpty(snum))
        {
            where.Append(" AND Snum LIKE '%" + snum.Replace("'", "''") + "%'");
        }
        string keyword = TxtKeyword.Text.Trim();
        if (!string.IsNullOrEmpty(keyword))
        {
            where.Append(" AND Content LIKE '%" + keyword.Replace("'", "''") + "%'");
        }
        // 仅看违规：越界分大于 0 的记录
        if (ChkRiskOnly.Checked)
        {
            where.Append(" AND RiskScore > 0");
        }

        LearnSite.BLL.AIChatLog logBll = new LearnSite.BLL.AIChatLog();
        List<LearnSite.Model.AIChatLog> list = logBll.GetModelList(where.ToString());

        // 兼容历史编码数据：姓名/学号统一按 URL 解码后展示
        if (list != null)
        {
            for (int i = 0; i < list.Count; i++)
            {
                list[i].Sname = HttpUtility.UrlDecode(list[i].Sname ?? "");
                list[i].Snum = HttpUtility.UrlDecode(list[i].Snum ?? "");
            }
        }

        GVLogs.DataSource = list;
        GVLogs.DataBind();
    }

    /// <summary>行绑定：附带显示该学生当前管控状态</summary>
    protected void GVLogs_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.DataRow)
        {
            return;
        }
        int sid = 0;
        object sidObj = DataBinder.Eval(e.Row.DataItem, "Sid");
        if (sidObj != null)
        {
            int.TryParse(sidObj.ToString(), out sid);
        }
        try
        {
            LearnSite.BLL.AIChatGuard guardBll = new LearnSite.BLL.AIChatGuard();
            LearnSite.Model.AIChatGuard guard = sid > 0 ? guardBll.GetBySid(sid) : null;
            System.Web.UI.HtmlControls.HtmlGenericControl badge =
                (System.Web.UI.HtmlControls.HtmlGenericControl)e.Row.FindControl("GuardBadge");
            if (badge != null)
            {
                if (guard == null || guard.Status == 0)
                {
                    badge.InnerText = "正常";
                }
                else if (guard.Status == 1)
                {
                    badge.Attributes["class"] = "kb-badge is-warn";
                    badge.InnerText = "已提醒";
                }
                else
                {
                    badge.Attributes["class"] = "kb-badge is-block";
                    badge.InnerText = "已断开";
                }
            }
        }
        catch
        {
        }
    }

    /// <summary>查看当天完整对话与风险事件</summary>
    protected void GVLogs_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Detail")
        {
            string arg = e.CommandArgument == null ? "" : e.CommandArgument.ToString();
            string[] parts = arg.Split('|');
            if (parts.Length == 2)
            {
                int sid = 0;
                int.TryParse(parts[0], out sid);
                DateTime logDate;
                DateTime.TryParse(parts[1], out logDate);

                string where = "Sid=" + sid
                    + " AND LogDate >= CONVERT(datetime, '" + logDate.ToString("yyyy-MM-dd") + "')"
                    + " AND LogDate < DATEADD(day,1,CONVERT(datetime, '" + logDate.ToString("yyyy-MM-dd") + "'))";
                LearnSite.BLL.AIChatLog logBll = new LearnSite.BLL.AIChatLog();
                List<LearnSite.Model.AIChatLog> list = logBll.GetModelList(where);
                if (list != null && list.Count > 0)
                {
                    LearnSite.Model.AIChatLog model = list[0];
                    DetailHtml = HttpUtility.HtmlEncode(model.Content ?? "");
                    DetailHtml = DetailHtml.Replace("\r\n", "<br />").Replace("\n", "<br />");
                    DetailEvents = RenderRiskEvents(model.RiskEvents);
                    if (string.IsNullOrEmpty(DetailEvents))
                    {
                        DetailEvents = "无（该日对话均合规）";
                    }
                }
                else
                {
                    SetFeedback("未找到该日对话记录。", true);
                }
            }
            BindGrid();
        }
    }

    /// <summary>把 RiskEvents JSON 数组渲染成可读文本</summary>
    private string RenderRiskEvents(string riskEvents)
    {
        if (string.IsNullOrEmpty(riskEvents))
        {
            return "";
        }
        StringBuilder sb = new StringBuilder();
        try
        {
            var arr = Newtonsoft.Json.Linq.JArray.Parse("[" + riskEvents + "]");
            foreach (var item in arr)
            {
                sb.Append(item["t"]).Append(" 越界分").Append(item["risk"])
                  .Append("（").Append(item["types"]).Append("）：")
                  .Append(item["msg"]).Append("； ");
            }
        }
        catch
        {
        }
        return HttpUtility.HtmlEncode(sb.ToString());
    }

    protected void BtnQuery_Click(object sender, EventArgs e)
    {
        BindGrid();
    }

    /// <summary>批量主动断开</summary>
    protected void BtnBlock_Click(object sender, EventArgs e)
    {
        List<LearnSite.Model.AIChatGuard> selected = GetSelectedGuards();
        if (selected.Count == 0)
        {
            SetFeedback("请先勾选需要断开的记录。", true);
            return;
        }
        LearnSite.BLL.AIChatGuard guardBll = new LearnSite.BLL.AIChatGuard();
        int[] sids = EnsureGuardRows(guardBll, selected);
        int rows = guardBll.BatchSetStatus(sids, 2, "教师手动断开");
        SetFeedback("已主动断开 " + rows + " 名学生，学生端将立即锁定。", false);
        BindGrid();
    }

    /// <summary>批量恢复</summary>
    protected void BtnRestore_Click(object sender, EventArgs e)
    {
        List<LearnSite.Model.AIChatGuard> selected = GetSelectedGuards();
        if (selected.Count == 0)
        {
            SetFeedback("请先勾选需要恢复的记录。", true);
            return;
        }
        LearnSite.BLL.AIChatGuard guardBll = new LearnSite.BLL.AIChatGuard();
        int[] sids = EnsureGuardRows(guardBll, selected);
        int rows = guardBll.BatchSetStatus(sids, 0, "教师手动恢复");
        SetFeedback("已恢复 " + rows + " 名学生的 AI 对话。", false);
        BindGrid();
    }

    /// <summary>先为学生建档（不存在时插入基础状态），保证批量 UPDATE 能命中记录</summary>
    private int[] EnsureGuardRows(LearnSite.BLL.AIChatGuard guardBll, List<LearnSite.Model.AIChatGuard> list)
    {
        int[] sids = new int[list.Count];
        for (int i = 0; i < list.Count; i++)
        {
            sids[i] = list[i].Sid;
            try { guardBll.EnsureExists(list[i]); }
            catch { }
        }
        return sids;
    }

    /// <summary>收集当前页勾选行的学生管控信息（含学号/姓名/年级/班级，供建档用）</summary>
    private List<LearnSite.Model.AIChatGuard> GetSelectedGuards()
    {
        List<LearnSite.Model.AIChatGuard> list = new List<LearnSite.Model.AIChatGuard>();
        foreach (GridViewRow row in GVLogs.Rows)
        {
            CheckBox chk = (CheckBox)row.FindControl("ChkRow");
            if (chk != null && chk.Checked)
            {
                int sid = 0;
                object sidObj = GVLogs.DataKeys[row.RowIndex].Values["Sid"];
                if (sidObj != null)
                {
                    int.TryParse(sidObj.ToString(), out sid);
                }
                if (sid > 0)
                {
                    LearnSite.Model.AIChatGuard m = new LearnSite.Model.AIChatGuard();
                    m.Sid = sid;
                    object v = DataBinder.Eval(row.DataItem, "Snum");
                    m.Snum = v == null ? "" : v.ToString();
                    v = DataBinder.Eval(row.DataItem, "Sname");
                    m.Sname = v == null ? "" : v.ToString();
                    v = DataBinder.Eval(row.DataItem, "Sgrade");
                    int grade = 0;
                    if (v != null) int.TryParse(v.ToString(), out grade);
                    m.Sgrade = grade;
                    v = DataBinder.Eval(row.DataItem, "Sclass");
                    int cls = 0;
                    if (v != null) int.TryParse(v.ToString(), out cls);
                    m.Sclass = cls;
                    list.Add(m);
                }
            }
        }
        return list;
    }
}