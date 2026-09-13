using System;
using System.Web.UI;

public partial class webform_surveyanalysisdel : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        string ridStr = Request.QueryString["rid"];
        string sid = Request.QueryString["sid"];
        if (!string.IsNullOrEmpty(ridStr))
        {
            int rid;
            if (int.TryParse(ridStr, out rid))
            {
                new LearnSite.BLL.SurveyResponse().Delete(rid);
            }
        }
        Response.Redirect("surveyanalysis.aspx?sid=" + (sid ?? ""), false);
    }
}
