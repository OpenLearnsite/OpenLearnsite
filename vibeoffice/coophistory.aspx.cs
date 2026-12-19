using System;
using System.Collections.Generic;
using System.Text;
using System.Web;
using System.Web.UI.WebControls;

/// <summary>
/// 教师查看某组历史版本：列出版本、下载、回滚。
/// 快照由协作保存时自动生成，保留最近 10 版；回滚会生成新的当前版本，不覆盖历史。
/// </summary>
public partial class vibeoffice_coophistory : System.Web.UI.Page
{
    protected string ActivityTitle = "";
    protected string GroupTitle = "";
    protected string BackUrl = "coopview.aspx";
    protected string EditUrl = "#";
    protected string Message = "";
    protected string DenyReason = "";
    protected string ResetUrl = "";
    protected bool Allowed = false;
    protected bool HasRows = false;

    private int _lid;
    private int _gid;
    private int _mid;
    private int _cid;
    private string _dir = "";
    private string _ext = "docx";

    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();

        _lid = ParseInt(Request.QueryString["lid"]);
        _gid = ParseInt(Request.QueryString["gid"]);
        Message = HttpUtility.UrlDecode(Request.QueryString["msg"] ?? "");
        BackUrl = "coopview.aspx?lid=" + _lid;
        if (_lid <= 0 || _gid <= 0)
        {
            DenyReason = "参数错误。";
            return;
        }

        LearnSite.Model.ListMenu lmodel = new LearnSite.BLL.ListMenu().GetModel(_lid);
        if (lmodel == null || !lmodel.Lxid.HasValue || !lmodel.Ltype.HasValue || lmodel.Ltype.Value != 45)
        {
            DenyReason = "活动不存在或不是在线 Office 活动。";
            return;
        }
        _mid = lmodel.Lxid.Value;
        _cid = lmodel.Lcid.HasValue ? lmodel.Lcid.Value : 0;
        EditUrl = "activityedit.aspx?lid=" + _lid + "&mid=" + _mid + "&mcid=" + _cid;

        int hid = 0;
        try
        {
            hid = new LearnSite.Model.TeaCook().Hid;
        }
        catch
        {
        }
        LearnSite.Model.Courses course = null;
        try
        {
            course = new LearnSite.BLL.Courses().GetModel(_cid);
        }
        catch
        {
        }
        if (course == null)
        {
            DenyReason = "课程不存在。";
            return;
        }
        if (course.Chid.HasValue && course.Chid.Value > 0 && course.Chid.Value != hid)
        {
            DenyReason = "没有权限查看该课程的历史版本。";
            return;
        }

        LearnSite.Model.Mission mission = null;
        try
        {
            mission = new LearnSite.BLL.Mission().GetModel(_mid);
        }
        catch
        {
        }
        if (mission == null)
        {
            DenyReason = "活动不存在。";
            return;
        }
        ActivityTitle = mission.Mtitle == null ? (lmodel.Ltitle ?? "") : HttpUtility.HtmlDecode(mission.Mtitle);
        GroupTitle = "第 " + _gid + " 组";
        _ext = LearnSite.Common.CoopHistory.ExtForMission(mission);

        _dir = LearnSite.Common.CoopHistory.FindGroupDir(Server.MapPath("~/vibeoffice/data"), _cid, _mid, _gid);
        Allowed = true;
        if (string.IsNullOrEmpty(_dir))
        {
            HasRows = false;
            return;
        }

        ResetUrl = "api/history.aspx?lid=" + _lid + "&gid=" + _gid + "&action=reset&redirect=1";
        Bind();
    }

    private void Bind()
    {
        List<LearnSite.Common.CoopHistory.VersionInfo> list = LearnSite.Common.CoopHistory.List(_dir, _gid, _ext);
        List<VersionRow> rows = new List<VersionRow>();
        for (int i = 0; i < list.Count; i++)
        {
            LearnSite.Common.CoopHistory.VersionInfo v = list[i];
            VersionRow r = new VersionRow();
            r.Version = v.Version;
            r.VersionText = v.IsCurrent ? ("第 " + v.Version + " 版（当前）") : ("第 " + v.Version + " 版");
            r.RowClass = v.IsCurrent ? "is-current" : "";
            r.Time = v.Time;
            r.Saver = v.Saver;
            r.Pos = v.Pos;
            r.SizeText = SizeText(v.Size);
            r.ActionsHtml = BuildActions(v, r.DownloadUrl = "api/history.aspx?lid=" + _lid + "&gid=" + _gid
                + "&action=download&ver=" + (v.IsCurrent ? 0 : v.Version));
            rows.Add(r);
        }
        RepVersions.DataSource = rows;
        RepVersions.DataBind();
        HasRows = rows.Count > 0;
    }

    /// <summary>操作列：下载地址直接用 API 直链；回滚走带 confirm 的直链，避免 WebForms 回发。</summary>
    private string BuildActions(LearnSite.Common.CoopHistory.VersionInfo v, string downloadUrl)
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("<a class=\"adm-btn\" href=\"").Append(HttpUtility.HtmlAttributeEncode(downloadUrl)).Append("\">下载</a>");
        if (!v.IsCurrent && v.Version > 0)
        {
            string rollbackUrl = "api/history.aspx?lid=" + _lid + "&gid=" + _gid
                + "&action=rollback&redirect=1&ver=" + v.Version;
            sb.Append(" <a class=\"adm-btn\" href=\"").Append(HttpUtility.HtmlAttributeEncode(rollbackUrl))
              .Append("\" onclick=\"return confirm('确定把这一版回滚为当前版本吗？会生成一个新版本，历史版本不会被覆盖。');\">回滚到此版</a>");
        }
        return sb.ToString();
    }

    private static string SizeText(long bytes)
    {
        if (bytes <= 0) return "";
        if (bytes < 1024) return bytes + " B";
        return Math.Max(1, (int)Math.Round(bytes / 1024.0)) + " KB";
    }

    private static int ParseInt(string value)
    {
        int result;
        if (!string.IsNullOrEmpty(value) && int.TryParse(value.Trim(), out result) && result > 0) return result;
        return 0;
    }

    public sealed class VersionRow
    {
        public int Version { get; set; }
        public string VersionText { get; set; }
        public string RowClass { get; set; }
        public string Time { get; set; }
        public string Saver { get; set; }
        public string Pos { get; set; }
        public string SizeText { get; set; }
        public string DownloadUrl { get; set; }
        public string ActionsHtml { get; set; }
    }
}
