using System;
using System.Web;
using System.Web.UI;

public partial class teacher_markdownedit : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        if (Request.QueryString["mcid"] != null && Request.QueryString["mid"] != null)
        {
            if (!IsPostBack)
            {
                Master.Page.Title = LearnSite.Common.CookieHelp.SetMainPageTitle() + "Markdown写作修改";
                ShowMgid();
                missionview();
                if (Request.QueryString["mcid"] != null && Request.QueryString["mid"] != null)
                {
                    ctlGauge.LoadByLxid(Int32.Parse(Request.QueryString["mcid"].ToString()), 33, Int32.Parse(Request.QueryString["mid"].ToString()));
                }
            }
        }
        else
        {
            Response.Redirect("~/teacher/course.aspx", false);
        }
    }

    protected string myCid()
    {
        if (Request.QueryString["mcid"] != null)
        {
            return Request.QueryString["mcid"].ToString();
        }
        return "";
    }

    protected void Btnedit_Click(object sender, EventArgs e)
    {
        string fckstr = LearnSite.Common.MarkdownContentGuard.NormalizeCodeFences(mcontent.Value.Trim());
        string tplContent = (TextTpl.Text ?? "").Trim();
        if (tplContent.Length > LearnSite.Common.MarkdownTemplate.MaxLength)
        {
            Labelmsg.Text = "范例内容过长，请控制在 500KB 以内！";
            return;
        }
        if (tplContent.Length > 0 && !LearnSite.Common.MarkdownTemplate.ColumnReady())
        {
            Labelmsg.Text = "数据库尚未执行迁移 1.9.4.26（Mission 缺少 Mcode 列），暂时无法保存范例，请先前往升级页执行迁移。";
            return;
        }
        if (CheckTemplateLock.Checked && tplContent.Length == 0)
        {
            Labelmsg.Text = "开启范例锁定时，请先填写范例（半成品）内容！";
            return;
        }
        if (Texttitle.Text.Trim() != "" && fckstr != "")
        {
            if (Request.QueryString["mcid"] != null && Request.QueryString["mid"] != null)
            {
                string Mcid = Request.QueryString["mcid"].ToString();
                string Mid = Request.QueryString["mid"].ToString();

                LearnSite.Model.Mission mission = new LearnSite.Model.Mission();
                mission.Mid = Int32.Parse(Mid);
                mission.Mtitle = HttpUtility.HtmlEncode(Texttitle.Text.Trim());
                mission.Mupload = true;
                mission.Mpublish = CheckPublish.Checked;
                mission.Mcontent = HttpUtility.HtmlEncode(fckstr);
                mission.Mcategory = 33;
                mission.Mfiletype = "markdown";
                mission.Mdate = DateTime.Now;
                mission.Mhit = 0;
                mission.Mgroup = CheckGroup.Checked;
                if (DDLMgid.SelectedValue != "")
                    mission.Mgid = Int32.Parse(DDLMgid.SelectedValue);
                else
                    mission.Mgid = 0;
                mission.Mexample = LearnSite.Common.MarkdownActivityOptions.BuildExample(CheckPreviewOnly.Checked, CheckTemplateLock.Checked);

                LearnSite.BLL.Mission missionbll = new LearnSite.BLL.Mission();
                missionbll.Update(mission);

                LearnSite.Model.ListMenu lmodel = new LearnSite.Model.ListMenu();
                LearnSite.BLL.ListMenu lbll = new LearnSite.BLL.ListMenu();
                lmodel.Lcid = Int32.Parse(Mcid);
                lmodel.Lxid = Int32.Parse(Mid);
                lmodel.Ltype = 33;
                lmodel.Lshow = CheckPublish.Checked;
                lmodel.Ltitle = Texttitle.Text.Trim();
                lbll.UpdateMenuThree(lmodel);
                ctlGauge.SaveByLxid(Int32.Parse(Mcid), 33, Int32.Parse(Mid));
                if (!LearnSite.Common.MarkdownTemplate.SaveTemplate(Int32.Parse(Mid), tplContent))
                {
                    Labelmsg.Text = "范例保存失败，请稍后重试。";
                    return;
                }
                System.Threading.Thread.Sleep(500);
                string url = "~/teacher/courseshow.aspx?cid=" + Mcid;
                Response.Redirect(url, false);
            }
            else
            {
                Labelmsg.Text = "取不到主题编号Mid！";
            }
        }
        else
        {
            Labelmsg.Text = "内容及标题不能为空！";
        }
    }

    private void ShowMgid()
    {
        LearnSite.Model.TeaCook tcook = new LearnSite.Model.TeaCook();
        int hid = tcook.Hid;

        LearnSite.BLL.Gauge gbll = new LearnSite.BLL.Gauge();
        DDLMgid.DataSource = gbll.GetListGauge(hid);
        DDLMgid.DataTextField = "Gtitle";
        DDLMgid.DataValueField = "Gid";
        DDLMgid.DataBind();
    }

    private void missionview()
    {
        if (Request.QueryString["mid"] != null)
        {
            int Mid = Int32.Parse(Request.QueryString["mid"].ToString());
            LearnSite.BLL.Mission missionbll = new LearnSite.BLL.Mission();
            LearnSite.Model.Mission mission = missionbll.GetModel(Mid);
            if (mission == null || mission.Mcategory != 33)
            {
                Response.Redirect("~/teacher/course.aspx", true);
                return;
            }
            CheckPublish.Checked = mission.Mpublish;
            CheckGroup.Checked = mission.Mgroup;
            CheckPreviewOnly.Checked = LearnSite.Common.MarkdownActivityOptions.IsPreviewOnly(mission.Mexample);
            CheckTemplateLock.Checked = LearnSite.Common.MarkdownActivityOptions.IsTemplateLocked(mission.Mexample);
            TextTpl.Text = LearnSite.Common.MarkdownTemplate.GetTemplate(Mid);
            Texttitle.Text = HttpUtility.HtmlDecode(mission.Mtitle);
            mcontent.Value = HttpUtility.HtmlDecode(mission.Mcontent);
            if (mission.Mgid.HasValue)
            {
                string mgid = mission.Mgid.Value.ToString();
                if (DDLMgid.Items.FindByValue(mgid) != null)
                    DDLMgid.SelectedValue = mgid;
            }
        }
    }

    protected void BtnCourse_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["mcid"] != null)
        {
            string Mcid = Request.QueryString["mcid"].ToString();
            string url = "~/teacher/courseshow.aspx?cid=" + Mcid;
            Response.Redirect(url, false);
        }
    }
}
