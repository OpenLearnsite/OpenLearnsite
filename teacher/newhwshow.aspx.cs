using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

/// <summary>
/// 「硬件模拟」主题预览页（Ltype=43）。
/// 显示标题、日期、示例工程、发布状态、两个课堂开关与任务说明；
/// 顶部给一个「进入学生页预览」入口，教师可直接以学生视角看效果。
/// </summary>
public partial class Teacher_newhwshow : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        if (Request.QueryString["mcid"] != null)
            LinkGauge.NavigateUrl = "~/teacher/gaugeshow.aspx?cid=" + Request.QueryString["mcid"].ToString();
        if (!IsPostBack)
        {
            Master.Page.Title = LearnSite.Common.CookieHelp.SetMainPageTitle() + "硬件模拟主题页面";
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
        string Mcid = Request.QueryString["mcid"].ToString();
        string Mid = Request.QueryString["mid"].ToString();

        LearnSite.BLL.Mission mn = new LearnSite.BLL.Mission();
        LearnSite.Model.Mission model = mn.GetModel(Int32.Parse(Mid));
        if (model == null) { return; }

        LabelMfiletype.Text = model.Mfiletype;
        LabelMtitle.Text = model.Mtitle;
        Mcontent.InnerHtml = HttpUtility.HtmlDecode(model.Mcontent);

        CheckPublish.Checked = model.Mpublish;
        LabelMdate.Text = model.Mdate.ToString();

        int mid = Int32.Parse(Mid);
        CheckShare.Checked = LearnSite.Common.MmakeTask.GetShare(mid) == 1;
        CheckShow.Checked = LearnSite.Common.MmakeTask.GetShow(mid) == 1;

        int Mgid = model.Mgid.Value;
        if (Mgid != 0)
            HLMgid.NavigateUrl = "~/teacher/gaugeitem.aspx?gid=" + Mgid.ToString();

        string examurl = model.Mexample;
        if (!string.IsNullOrEmpty(examurl))
        {
            string filename = LearnSite.Common.WordProcess.getshortfname(examurl);
            Hlexample.Visible = true;
            Hlexample.Text = filename;
            Hlexample.NavigateUrl = examurl;
        }
        else
        {
            Hlexample.Visible = false;
        }

        int lid = FindLid(Int32.Parse(Mcid), mid);
        if (lid > 0)
        {
            LinkPreview.NavigateUrl = "~/student/mmake.aspx?lid=" + lid.ToString();
            LinkPreview.Visible = true;
        }
        else
        {
            LinkPreview.Visible = false;
        }

        if (CheckShow.Checked)
        {
            LinkWall.NavigateUrl = "~/teacher/mmakewall.aspx?mcid=" + Mcid + "&mid=" + Mid
                + (lid > 0 ? "&lid=" + lid.ToString() : "");
            LinkWall.Visible = true;
        }
        else
        {
            LinkWall.Visible = false;
        }
    }

    /// <summary>按 学案 + 主题 + 类型 找到这个环节在菜单里的 Lid（找不到返回 0）</summary>
    private int FindLid(int cid, int mid)
    {
        try
        {
            List<LearnSite.Model.ListMenu> list = new LearnSite.BLL.ListMenu().GetModelList(
                "Lcid=" + cid + " and Lxid=" + mid + " and Ltype=43");
            if (list != null && list.Count > 0) { return list[0].Lid; }
        }
        catch { }
        return 0;
    }

    protected void BtnReturnSmall_Click(object sender, EventArgs e)
    {
        GoBack();
    }

    protected void LinkBtn_Click(object sender, EventArgs e)
    {
        GoBack();
    }

    private void GoBack()
    {
        if (Request.QueryString["mcid"] != null)
        {
            string url = "~/teacher/courseshow.aspx?cid=" + Request.QueryString["mcid"].ToString();
            if (Request.QueryString["cold"] != null)
            {
                url = url + "&cold=T";
            }
            Response.Redirect(url, false);
        }
    }

    protected void BtnEdit_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["mcid"] != null && Request.QueryString["mid"] != null)
        {
            string url = "~/teacher/newhwedit.aspx?mcid=" + Request.QueryString["mcid"].ToString()
                + "&mid=" + Request.QueryString["mid"].ToString();
            Response.Redirect(url, false);
        }
    }
}
