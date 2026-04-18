using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Teach : System.Web.UI.MasterPage
{
    protected string SiteTitle { get; private set; }

    protected void Page_Load(object sender, EventArgs e)
    {
        SiteTitle = LearnSite.Common.XmlHelp.SiteTitle();
        if (!IsPostBack)
        {
            LearnSite.Common.SiteBuildInfo buildInfo = LearnSite.Common.WordProcess.CurrentBuildInfo();

            LabelVer.Text = buildInfo.GetVersionLabel();
            LabelVer.ToolTip = LearnSite.Common.WordProcess.SysVerUpdate();
            LabelVer.Attributes["data-current-version"] = buildInfo.Version;
            LabelVer.Attributes["data-current-branch"] = buildInfo.Git.Branch;
            LabelVer.Attributes["data-current-commit"] = buildInfo.Git.CommitShort;
            LabelVer.Attributes["data-is-development-line"] = buildInfo.Git.IsDevelopmentLine() ? "true" : "false";

            LabelBuild.Text = buildInfo.GetBuildLabel();
            LabelBuild.Visible = buildInfo.Git.HasBuildMetadata;
            LabelBuild.ToolTip = buildInfo.Git.IsDevelopmentLine() ? "当前为开发分支构建，远端比较仅代表发布线版本。" : "当前实例构建摘要";
        }
        LogoutBtn.Visible = (Request.Cookies[LearnSite.Common.CookieHelp.teaCookieNname] != null);
        
        // 设置CSS和JS路径
        css1.Text = string.Format("<link rel='stylesheet' type='text/css' href='{0}' />", ResolveUrl("~/App_Themes/Teacher/StyleSheet.css"));
        css2.Text = string.Format("<link rel='stylesheet' type='text/css' href='{0}' />", ResolveUrl("~/App_Themes/Teacher/course-workspace.css"));
        css3.Text = string.Format("<link rel='stylesheet' type='text/css' href='{0}' />", ResolveUrl("~/App_Themes/Teacher/course-content-add.css"));
        css4.Text = string.Format("<link rel='stylesheet' type='text/css' href='{0}' />", ResolveUrl("~/js/css/tailwind-utilities-2.2.19.min.css"));
        
        js1.Text = string.Format("<script src='{0}' type='text/javascript'></script>", ResolveUrl("~/js/MenuCookie.js"));
        js2.Text = string.Format("<script src='{0}' type='text/javascript'></script>", ResolveUrl("~/js/jquery-1.8.2.min.js"));
        js3.Text = string.Format("<script src='{0}' type='text/javascript'></script>", ResolveUrl("~/kindeditor/plugins/code/prettify.js"));
        js4.Text = string.Format("<script src='{0}' type='text/javascript'></script>", ResolveUrl("~/js/ruffle.js"));
    }
}
