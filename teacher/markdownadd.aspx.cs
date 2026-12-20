using System;
using System.Web;
using System.Web.UI;

public partial class teacher_markdownadd : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        if (Request.QueryString["mcid"] != null)
        {
            if (!IsPostBack)
            {
                Master.Page.Title = LearnSite.Common.CookieHelp.SetMainPageTitle() + "Markdown写作添加";
                ShowMgid();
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

    protected void Btnadd_Click(object sender, EventArgs e)
    {
        string rawContent = Request.Form["textareaItem"] ?? "";
        string fckstr = LearnSite.Common.MarkdownContentGuard.NormalizeCodeFences(rawContent.Trim());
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
            if (Request.QueryString["mcid"] != null)
            {
                int Mcid = Int32.Parse(Request.QueryString["mcid"].ToString());
                LearnSite.BLL.Mission missionbll = new LearnSite.BLL.Mission();
                LearnSite.BLL.ListMenu lbll = new LearnSite.BLL.ListMenu();
                int maxSort = lbll.GetMaxLsort(Mcid) + 1;

                LearnSite.Model.Mission mission = new LearnSite.Model.Mission();
                mission.Mcid = Mcid;
                mission.Mtitle = HttpUtility.HtmlEncode(Texttitle.Text.Trim());
                mission.Msort = maxSort;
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

                int mid = missionbll.Add(mission);
                if (tplContent.Length > 0 && !LearnSite.Common.MarkdownTemplate.SaveTemplate(mid, tplContent))
                {
                    Labelmsg.Text = "活动已创建，但范例保存失败，请进入编辑页重新保存范例。";
                    return;
                }
                LearnSite.Model.ListMenu lmodel = new LearnSite.Model.ListMenu();
                lmodel.Lcid = Mcid;
                lmodel.Lshow = CheckPublish.Checked;
                lmodel.Lsort = maxSort;
                lmodel.Ltitle = Texttitle.Text.Trim();
                lmodel.Ltype = 33;
                lmodel.Lxid = mid;
                int newLid = lbll.Add(lmodel);
                ctlGauge.SaveTo(newLid, Mcid, lmodel.Ltype, mid);
                System.Threading.Thread.Sleep(500);
                string url = "~/teacher/courseshow.aspx?cid=" + Mcid.ToString();
                Response.Redirect(url, false);
            }
        }
        else
        {
            Labelmsg.Text = "请填写主题和完整的主题说明！";
        }
    }

    protected void BtnCourse_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["mcid"] != null)
        {
            string Cid = Request.QueryString["mcid"].ToString();
            string url = "~/teacher/courseshow.aspx?cid=" + Cid;
            Response.Redirect(url, false);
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
}
