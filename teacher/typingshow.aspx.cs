using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Teacher_typingshow : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        if (!IsPostBack)
        {
            Master.Page.Title = LearnSite.Common.CookieHelp.SetMainPageTitle() + "打字活动查看页面";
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
        if (model == null || model.Mfiletype != "typing")
        {
            Response.Redirect("~/teacher/courseshow.aspx?cid=" + Mcid, false);
            return;
        }

        LabelMtitle.Text = HttpUtility.HtmlEncode(HttpUtility.HtmlDecode(model.Mtitle));
        Mcontent.InnerHtml = HttpUtility.HtmlDecode(model.Mcontent);
        LabelMfiletype.Text = model.Mfiletype;
        LabelMdate.Text = model.Mdate.ToString();
        CheckPublish.Checked = model.Mpublish;
        ImageType.ImageUrl = "~/images/filetype/" + LabelMfiletype.Text.ToLower() + ".gif";

        int Mgid = 0;
        if (model.Mgid.HasValue)
        {
            Mgid = model.Mgid.Value;
        }
        if (Mgid != 0)
        {
            HLMgid.NavigateUrl = "~/teacher/gaugeitem.aspx?gid=" + Mgid.ToString();
        }

        LearnSite.Common.TypingActivityConfig config = LearnSite.Common.TypingActivityConfig.Parse(model.Mcase);
        LabelModeName.Text = LearnSite.Common.TypingActivityConfig.GetModeDisplayName(config.Mode);
        LabelModeHint.Text = LearnSite.Common.TypingActivityConfig.GetModeHint(config.Mode);

        List<LearnSite.Common.TypingActivityItem> items = LearnSite.Common.TypingActivityContent.Resolve(config);
        int totalChars = LearnSite.Common.TypingActivityContent.CountTargetChars(items);

        if (config.Source == LearnSite.Common.TypingActivityConfig.SourceBank)
        {
            string bankTitle = LearnSite.Common.TypingActivityConfig.GetBankTableName(config.Mode);
            LabelSource.Text = "题库挑选：" + bankTitle + "，共 " + items.Count.ToString() + " 条（约 " + totalChars.ToString() + " 字）";
        }
        else if (config.Source == LearnSite.Common.TypingActivityConfig.SourceWordBank)
        {
            LabelSource.Text = "词库跟打：英文单词词表，共 " + items.Count.ToString() + " 条（约 " + totalChars.ToString() + " 字）";
        }
        else
        {
            LabelSource.Text = "本课自拟，共 " + items.Count.ToString() + " 条（约 " + totalChars.ToString() + " 字）";
        }

        LabelLimits.Text = config.Seconds > 0
            ? "限时 " + config.Seconds.ToString() + " 秒；目标速度 " + (config.GoalSpd > 0 ? config.GoalSpd.ToString() + " 字/分" : "不作要求")
            : "不限时；目标速度 " + (config.GoalSpd > 0 ? config.GoalSpd.ToString() + " 字/分" : "不作要求");

        string scoreText = "学生点完成后按 完成率×正确率 折算为 0~10 学分写入作品成绩；教师批阅（评分）后成绩锁定";
        if (config.SyncRank)
        {
            scoreText += "；同步到打字排行榜";
        }
        LabelScore.Text = scoreText;

        if (items.Count > 0)
        {
            PanelPreview.Visible = true;
            LitPreview.Text = HttpUtility.HtmlEncode(
                LearnSite.Common.TypingActivityContent.BuildPreviewText(items, 20, 600));
        }
    }

    protected void BtnReturnSmall_Click(object sender, EventArgs e)
    {
        ReturnToCourse();
    }

    protected void LinkBtn_Click(object sender, EventArgs e)
    {
        ReturnToCourse();
    }

    private void ReturnToCourse()
    {
        if (Request.QueryString["mcid"] != null)
        {
            string Cid = Request.QueryString["mcid"].ToString();
            string url = "~/teacher/courseshow.aspx?cid=" + Cid;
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
            string Mcid = Request.QueryString["mcid"].ToString();
            string Mid = Request.QueryString["mid"].ToString();
            string url = "~/teacher/typingedit.aspx?mcid=" + Mcid + "&mid=" + Mid;
            Response.Redirect(url, false);
        }
    }
}
