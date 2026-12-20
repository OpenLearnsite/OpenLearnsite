using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Manage : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LiteralSiteTitle.Text = LearnSite.Common.XmlHelp.SiteTitle();
            LearnSite.Common.SiteBuildInfo buildInfo = LearnSite.Common.WordProcess.CurrentBuildInfo();

            LabelVer.Text = buildInfo.GetVersionLabel();
            LabelVer.Attributes["data-current-version"] = buildInfo.Version;
            LabelVer.Attributes["data-current-branch"] = buildInfo.Git.Branch;
            LabelVer.Attributes["data-current-commit"] = buildInfo.Git.CommitShort;
            LabelVer.Attributes["data-is-development-line"] = buildInfo.Git.IsDevelopmentLine() ? "true" : "false";

            LabelBuild.Text = buildInfo.GetBuildLabel();
            LabelBuild.Visible = buildInfo.Git.HasBuildMetadata;
            LabelBuild.ToolTip = buildInfo.Git.IsDevelopmentLine() ? "当前为开发分支构建，远端比较仅代表发布线版本。" : "当前实例构建摘要";
        }
    }

    protected void BtnHeaderLogout_Click(object sender, EventArgs e)
    {
        if (Request.Cookies[LearnSite.Common.CookieHelp.mngCookieNname] != null)
        {
            LearnSite.BLL.TeacherLoginLog loginLog = new LearnSite.BLL.TeacherLoginLog();
            loginLog.MarkSessionLogout(Session);
            LearnSite.Common.CookieHelp.ClearManagerCookies();
            LearnSite.Common.Others.ClearClientPageCache();
        }
        System.Threading.Thread.Sleep(300);
        Response.Redirect("~/teacher/index.aspx", false);
    }
}
