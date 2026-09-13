using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;

public partial class webform_surveypreview : System.Web.UI.Page
{
    LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
    public int Cid = 0;
    public int Sid = 0;
    public int Lid = 0;
    public string Surveyjson = "";
    public int Done = 0;
    public string StudentAnswers = "";
    public string StudentName = "";
    public string StudentNum = "";
    public int StudentGrade = 0;
    public int StudentClass = 0;
    public string Sorder = "";
    public bool IsTeacherView = false;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            if (Request.QueryString["lid"] != null)
            {
                LearnSite.Common.CookieHelp.KickStudent();
                if (!IsPostBack)
                {
                    showSurvey();
                }
            }
        }
        else
        {
            LearnSite.Common.CookieHelp.JudgeStudentCookies();
        }
    }

    private void showSurvey()
    {
        if (Request.QueryString["lid"] != null)
        {
            string Lidstr = Request.QueryString["lid"].ToString();
            if (LearnSite.Common.WordProcess.IsNum(Lidstr))
            {
                Lid = Int32.Parse(Lidstr);
                StudentName = HttpUtility.UrlDecode(cook.Sname);
                StudentNum = cook.Snum;
                StudentGrade = cook.Sgrade;
                StudentClass = cook.Sclass;
                LearnSite.BLL.ListMenu lbll = new LearnSite.BLL.ListMenu();
                LearnSite.Model.ListMenu lmodel = new LearnSite.Model.ListMenu();
                lmodel = lbll.GetModel(Lid);
                Cid = lmodel.Lcid.Value;
                Sid = lmodel.Lxid.Value;
                LearnSite.Model.SurveyPaper smodel = new LearnSite.Model.SurveyPaper();
                LearnSite.BLL.SurveyPaper sbll = new LearnSite.BLL.SurveyPaper();
                smodel = sbll.GetModel(Sid);
                if (smodel != null)
                {
                    Surveyjson = smodel.Sdata;
                    Sorder = smodel.Sorder ?? "";
                }

                LearnSite.BLL.SurveyResponse rbll = new LearnSite.BLL.SurveyResponse();
                LearnSite.Model.SurveyResponse rmodel = rbll.GetModelme(Sid, cook.Sid);
                HyperLinkAnalysis.Visible = false;
                bool IsTeacher = LearnSite.Common.CookieHelp.IsTeacherLogin();
                if (IsTeacher)
                {
                    IsTeacherView = true;
                    HyperLinkAnalysis.Visible = true;
                    HyperLinkAnalysis.NavigateUrl = "surveyanalysis.aspx?sid=" + Sid.ToString();
                }
                if (rmodel != null)
                {
                    Done = 1;
                    StudentAnswers = rmodel.Rdata;
                }
                else
                {
                    Done = 0;
                }
            }
        }
    }
}
