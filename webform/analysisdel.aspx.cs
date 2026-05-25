using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class webform_analysisdel : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.KickStudent();
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        
        if (!IsPostBack)
        {
            if (Request.QueryString["aid"] != null)
            {
                int Aid = Int32.Parse(Request.QueryString["aid"].ToString());
                LearnSite.BLL.Answers abll = new LearnSite.BLL.Answers();
                LearnSite.Model.Answers amodel = abll.GetModel(Aid);
                if (amodel != null)
                {
                    LabelSname.Text = HttpUtility.UrlDecode(amodel.Asname.ToString());
                    LabelSnum.Text = amodel.Asnum;
                    LabelScore.Text = amodel.Ascore + "分";
                }
                else
                {
                    Response.Redirect("~/webform/Analysis.aspx?eid=" + Request.QueryString["eid"], false);
                }
            }
            else
            {
                Response.Redirect("~/webform/Analysis.aspx?eid=" + Request.QueryString["eid"], false);
            }
        }
    }

    



    protected void LinkBtnDel_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["aid"] != null && Request.QueryString["sid"] != null && Request.QueryString["eid"] != null)
        {
            int Aid = Int32.Parse(Request.QueryString["aid"].ToString());
            int Sid = Int32.Parse(Request.QueryString["sid"].ToString());
            int Eid = Int32.Parse(Request.QueryString["eid"].ToString());
            
            LearnSite.BLL.Answers abll = new LearnSite.BLL.Answers();
            LearnSite.Model.Answers amodel = abll.GetModel(Aid);
            
            if (amodel != null)
            {
                // 1. 删除Answers表中的记录
                abll.Delete(Aid);
                
                // 2. 删除MenuWorks表中相关的记录
                LearnSite.BLL.MenuWorks mbll = new LearnSite.BLL.MenuWorks();
                // 使用现有的DeleteMenuWork方法，或者直接执行SQL删除
                // 这里假设DeleteMenuWork方法可以根据sid和aid删除记录
                // 如果DeleteMenuWork方法不支持，我们可以使用SQL直接删除
                string deleteSql = "DELETE FROM MenuWorks WHERE Ksid = " + Sid + " AND Kaid = " + Aid;
                LearnSite.DBUtility.DbHelperSQL.ExecuteSql(deleteSql);
                
                // 3. 删除AIStudentExamAssessment表中相关的记录
                // 使用直接执行SQL语句的方式，条件是fid=aid且sid=sid
                try
                {
                    string deleteAiSql = "DELETE FROM AIStudentExamAssessment WHERE Fid = " + Aid + " AND Sid = " + Sid;
                    LearnSite.DBUtility.DbHelperSQL.ExecuteSql(deleteAiSql);
                }
                catch (Exception ex)
                {
                    // 记录异常但不阻止删除操作
                    System.Diagnostics.Trace.WriteLine("删除AI评估记录时出错：" + ex.Message);
                }
            }
            
            System.Threading.Thread.Sleep(500);
            string url = "~/webform/Analysis.aspx?eid=" + Request.QueryString["eid"];
            Response.Redirect(url, false);
        }
    }
    protected void LinkBtnCancel_Click(object sender, EventArgs e)
    {
        string url = "~/webform/Analysis.aspx?eid=" + Request.QueryString["eid"];
        Response.Redirect(url, false);
    }
}