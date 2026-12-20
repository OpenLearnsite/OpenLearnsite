using System;
using System.Collections.Generic;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Manager_login_log : System.Web.UI.Page
{
    private const int PageSize = 20;

    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeIsAdmin();
        if (!IsPostBack)
        {
            Master.Page.Title = LearnSite.Common.CookieHelp.SetMainPageTitle() + "登录日志";
            ShowLoginLogs();
        }
    }

    /// <summary>
    /// 只显示当前登录管理员自己的登录日志，支持简单分页。
    /// </summary>
    private void ShowLoginLogs()
    {
        try
        {
            LearnSite.Model.MngCook mcook = new LearnSite.Model.MngCook();
            int hid = mcook.Hid;
            if (hid <= 0)
            {
                PnlLogTable.Visible = false;
                PnlNoLogs.Visible = true;
                LblNoLogs.Text = "暂无登录日志";
                return;
            }

            int pageIndex = 1;
            int.TryParse(Request.QueryString["page"], out pageIndex);
            if (pageIndex < 1) pageIndex = 1;

            int total = 0;
            LearnSite.BLL.TeacherLoginLog bll = new LearnSite.BLL.TeacherLoginLog();
            List<LearnSite.Model.TeacherLoginLog> list = bll.GetPaged(hid, pageIndex, PageSize, out total);
            int totalPages = total <= 0 ? 1 : (total + PageSize - 1) / PageSize;
            if (pageIndex > totalPages)
            {
                pageIndex = totalPages;
                list = bll.GetPaged(hid, pageIndex, PageSize, out total);
                totalPages = total <= 0 ? 1 : (total + PageSize - 1) / PageSize;
            }

            long currentLogId = 0;
            object logObj = Session[LearnSite.BLL.TeacherLoginLog.SessionLogIdKey];
            if (logObj != null)
                long.TryParse(logObj.ToString(), out currentLogId);
            foreach (LearnSite.Model.TeacherLoginLog item in list)
                item.IsCurrent = currentLogId > 0 && item.LogId == currentLogId;

            RptLoginLogs.DataSource = list;
            RptLoginLogs.DataBind();
            bool hasLogs = list.Count > 0;
            PnlLogTable.Visible = hasLogs;
            PnlNoLogs.Visible = !hasLogs;
            LblNoLogs.Text = "暂无登录日志";
            if (hasLogs)
            {
                LblTotal.Text = total.ToString();
                LblPageInfo.Text = pageIndex + " / " + totalPages;
                LtlPager.Text = BuildPager(pageIndex, totalPages);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.WriteLine("Manager_login_log.ShowLoginLogs: " + ex.Message);
            PnlLogTable.Visible = false;
            PnlNoLogs.Visible = true;
            LblNoLogs.Text = "登录日志加载失败，请确认已执行数据库升级（1.9.4.50）";
        }
    }

    /// <summary>
    /// 生成上一页 / 页码 / 下一页链接，页码只输出数字。
    /// </summary>
    private string BuildPager(int pageIndex, int totalPages)
    {
        if (totalPages <= 1) return "";
        string baseUrl = ResolveUrl("~/manager/login_log.aspx");
        StringBuilder sb = new StringBuilder();

        if (pageIndex > 1)
            AppendPageLink(sb, baseUrl, pageIndex - 1, "上一页");
        int start = Math.Max(1, pageIndex - 2);
        int end = Math.Min(totalPages, pageIndex + 2);
        for (int i = start; i <= end; i++)
        {
            if (i == pageIndex)
                sb.AppendFormat("<span class=\"mgr-log-page-current\">{0}</span>", i);
            else
                AppendPageLink(sb, baseUrl, i, i.ToString());
        }
        if (pageIndex < totalPages)
            AppendPageLink(sb, baseUrl, pageIndex + 1, "下一页");

        return sb.ToString();
    }

    private static void AppendPageLink(StringBuilder sb, string baseUrl, int page, string text)
    {
        sb.AppendFormat("<a class=\"mgr-log-page-link\" href=\"{0}?page={1}\">{2}</a>", baseUrl, page, text);
    }
}
