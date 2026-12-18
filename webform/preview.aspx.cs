using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;

public partial class webform_preview : System.Web.UI.Page
{
    LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
    public int Cid = 0;
    public int Eid = 0;
    public int Lid = 0;
    public string Examjson = "";
    public int Done = 0;
    public string Score = "";
    public string StudentAnswers = "";
    public bool IsRev = false;
    public int AnswerAid = 0;
    public string StudentName = "";
    public string StudentNum = "";
    public int StudentGrade = 0;
    public int StudentClass = 0;
    public string Eorder = "";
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
                    showExam();
                }
            }
            
            if (Request.HttpMethod == "POST" && Request.Form["action"] == "updateArev")
            {
                UpdateArev();
                Response.Write("{\"success\":true}");
                Response.End();
            }
        }
        else
        {
            LearnSite.Common.CookieHelp.JudgeStudentCookies();
        }

    }
    
    private void UpdateArev()
    {
        string aidStr = Request.Form["aid"];
        int aid;
        if (!string.IsNullOrEmpty(aidStr) && Int32.TryParse(aidStr, out aid))
        {
            LearnSite.BLL.Answers abll = new LearnSite.BLL.Answers();
            abll.UpdateArev(aid, true);
        }
    }

    private void showExam()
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
                Eid = lmodel.Lxid.Value;
                LearnSite.Model.Exams emodel = new LearnSite.Model.Exams();
                LearnSite.BLL.Exams ebll = new LearnSite.BLL.Exams();
                emodel = ebll.GetModel(Eid);
                Examjson = emodel.Edata;
                Eorder = emodel.Eorder ?? "";

                LearnSite.BLL.Answers abll = new LearnSite.BLL.Answers();
                LearnSite.Model.Answers amodel = new LearnSite.Model.Answers();
                amodel = abll.GetModelme(Eid, cook.Sid);
                HyperLinkAnalysis.Visible = false;
                bool isSimulatedStudent = cook.IsSimiStu();
                //仅「模拟学生」会话显示教师工具（题目乱序/选项乱序/显示答案/查看统计），
                //避免浏览器同时存在教师登录状态时，真实学生页面被误判为教师视图
                if (isSimulatedStudent)
                    {
                        IsTeacherView = true;
                        HyperLinkAnalysis.Visible = true;
                        HyperLinkAnalysis.NavigateUrl = "Analysis.aspx?eid=" + Eid.ToString();
                    }
                if (amodel != null)
                {
                    Done = 1;
                    Score = amodel.Ascore.ToString();
                    IsRev = amodel.Arev;
                    AnswerAid = amodel.Aid;
                    //HyperLinkAnalysis.Visible = true;
                    //HyperLinkAnalysis.NavigateUrl = "Analysis.aspx?eid=" + Eid.ToString();
                    StudentAnswers = amodel.Adata;
                   
                }
                else
                {
                    Done = 0;
                    /* if (isSimulatedStudent)
                    {
                        HyperLinkAnalysis.Visible = true;
                        HyperLinkAnalysis.NavigateUrl = "Analysis.aspx?eid=" + Eid.ToString();
                    }
                    else
                    {
                        HyperLinkAnalysis.Visible = false;
                    } */
                }
            }
        }
    }
}
