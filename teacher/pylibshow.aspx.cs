using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;

/// <summary>
/// 教师端「Python 常用库」活动预览页（只读）。
/// 库清单存在 Mission.Mback，用逗号分隔。
/// </summary>
public partial class Teacher_pylibshow : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        if (!IsPostBack)
        {
            Master.Page.Title = LearnSite.Common.CookieHelp.SetMainPageTitle() + "Python常用库活动";
            if (Request.QueryString["mcid"] != null && Request.QueryString["mid"] != null)
            {
                showmission();
            }
            else
            {
                Response.Redirect("~/teacher/course.aspx", false);
            }
        }
    }

    private void showmission()
    {
        int mid;
        if (!Int32.TryParse(Request.QueryString["mid"], out mid) || mid <= 0)
        {
            Response.Redirect("~/teacher/course.aspx", false);
            return;
        }

        LearnSite.BLL.Mission mn = new LearnSite.BLL.Mission();
        LearnSite.Model.Mission model = mn.GetModel(mid);
        if (model == null) return;

        LabelMtitle.Text = model.Mtitle;
        LabelMdate.Text = model.Mdate.ToString();
        CheckPublish.Checked = model.Mpublish;
        Mcontent.InnerHtml = HttpUtility.HtmlDecode(model.Mcontent ?? "");

        int mgid = model.Mgid.HasValue ? model.Mgid.Value : 0;
        if (mgid != 0)
        {
            HLMgid.NavigateUrl = "~/teacher/gaugeitem.aspx?gid=" + mgid.ToString();
        }
        else
        {
            HLMgid.Visible = false;
        }

        LitLibs.Text = BuildLibChips(model.Mback);
    }

    private static string BuildLibChips(string csv)
    {
        if (string.IsNullOrEmpty(csv)) return "<span style='color:#94a3b8;'>未选择库</span>";

        List<string> names = new List<string>();
        foreach (string raw in csv.Split(','))
        {
            string n = (raw ?? "").Trim();
            if (n.Length > 0) names.Add(n);
        }
        if (names.Count == 0) return "<span style='color:#94a3b8;'>未选择库</span>";

        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        foreach (string n in names)
        {
            sb.Append("<span class=\"pylib-chip\">")
              .Append(HttpUtility.HtmlEncode(n))
              .Append("</span>");
        }
        return sb.ToString();
    }

    protected void BtnEdit_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["mcid"] != null && Request.QueryString["mid"] != null)
        {
            string url = "~/teacher/pylibedit.aspx?mcid=" + Request.QueryString["mcid"].ToString()
                       + "&mid=" + Request.QueryString["mid"].ToString();
            if (Request.QueryString["lid"] != null)
            {
                url += "&lid=" + Request.QueryString["lid"].ToString();
            }
            Response.Redirect(url, false);
        }
    }

    protected void BtnReturnSmall_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["mcid"] != null)
        {
            Response.Redirect("~/teacher/courseshow.aspx?cid=" + Request.QueryString["mcid"].ToString(), false);
        }
    }
}
