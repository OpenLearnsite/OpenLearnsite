using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;

public partial class webform_survey : System.Web.UI.Page
{
    public string Surveyjson = "";
    protected string Cid = "0";
    protected string Sid = "0";
    protected string Fpage = "#";
    protected string SorderValue = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        if (Request.QueryString["cid"] != null)
        {
            if (!IsPostBack)
            {
                Master.Page.Title = LearnSite.Common.CookieHelp.SetMainPageTitle() + "创建调查";
                showCidSid();
            }
        }
        else
        {
            Response.Redirect("~/teacher/course.aspx", false);
        }
    }
    protected void showCidSid()
    {
        if (Request.QueryString["cid"] != null)
        {
            Cid = Request.QueryString["cid"].ToString();
            Fpage = "../teacher/courseshow.aspx?cid=" + Cid;
        }
        if (Request.QueryString["sid"] != null)
        {
            Sid = Request.QueryString["sid"].ToString();
            LearnSite.Model.SurveyPaper smodel = new LearnSite.Model.SurveyPaper();
            LearnSite.BLL.SurveyPaper sbll = new LearnSite.BLL.SurveyPaper();
            smodel = sbll.GetModel(Int32.Parse(Sid));
            if (smodel != null)
            {
                Surveyjson = smodel.Sdata;
                SorderValue = smodel.Sorder ?? "";
            }
        }
    }
}
