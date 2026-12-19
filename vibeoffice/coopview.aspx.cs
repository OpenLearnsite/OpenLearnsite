using System;
using System.Web;
using System.Web.UI;

/// <summary>
/// 教师「全班协作观察页」：按组展示在线/离线成员、编辑位置、未保存状态与文件版本；
/// 页面只读，数据由 api/presence.aspx?all=1 每 2 秒拉取。
/// </summary>
public partial class vibeoffice_coopview : System.Web.UI.Page
{
    protected string ActivityTitle = "";
    protected string EditUrl = "#";
    protected int Lid = 0;
    protected bool IsCoop = false;

    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        Lid = ParseInt(Request.QueryString["lid"]);
        if (Lid <= 0)
        {
            ActivityTitle = "参数错误";
            return;
        }

        LearnSite.Model.ListMenu lmodel = new LearnSite.BLL.ListMenu().GetModel(Lid);
        if (lmodel == null || !lmodel.Lxid.HasValue)
        {
            ActivityTitle = "活动不存在";
            return;
        }

        LearnSite.Model.Mission mission = null;
        try
        {
            mission = new LearnSite.BLL.Mission().GetModel(lmodel.Lxid.Value);
        }
        catch
        {
        }
        ActivityTitle = mission == null ? (lmodel.Ltitle == null ? "" : lmodel.Ltitle) : (mission.Mtitle == null ? "" : mission.Mtitle);
        IsCoop = mission != null && IsCoopUrl(mission.Mexample);

        int mcid = lmodel.Lcid.HasValue ? lmodel.Lcid.Value : 0;
        EditUrl = "activityedit.aspx?lid=" + Lid + "&mid=" + lmodel.Lxid.Value + "&mcid=" + mcid;
    }

    private static bool IsCoopUrl(string url)
    {
        if (string.IsNullOrEmpty(url)) return false;
        int index = url.IndexOf('?');
        if (index < 0 || index == url.Length - 1) return false;
        System.Collections.Specialized.NameValueCollection nv = HttpUtility.ParseQueryString(url.Substring(index));
        string v = (nv["coop"] == null ? "" : nv["coop"]).Trim().ToLowerInvariant();
        return v == "1" || v == "true" || v == "yes";
    }

    private static int ParseInt(string value)
    {
        int result;
        if (!string.IsNullOrEmpty(value) && int.TryParse(value.Trim(), out result) && result > 0) return result;
        return 0;
    }
}
