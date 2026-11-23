using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;

/// <summary>
/// 编辑「硬件模拟」主题（Ltype=43）。
/// 与添加页对应：正文明细、示例工程、发布状态、评价量规，外加两个课堂开关。
/// 更新时先读出原 Mission 再改字段，避免把没在本页编辑的列（如 Microworld/Mback）清空。
/// </summary>
public partial class Teacher_newhwedit : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        if (Request.QueryString["mcid"] != null && Request.QueryString["mid"] != null)
        {
            if (!IsPostBack)
            {
                Master.Page.Title = LearnSite.Common.CookieHelp.SetMainPageTitle() + "硬件模拟修改页面";
                ShowMgid();
                missionview();
                if (!LearnSite.Common.MmakeTask.Ready())
                {
                    CheckShare.Enabled = false;
                    CheckShow.Enabled = false;
                    Labelmsg.Text = "提示：数据库还没执行迁移 1.9.4.28（Mission 缺 Mshare / Mshow 列），"
                        + "两个课堂开关暂时用不了。";
                }
                ctlGauge.LoadByLxid(Int32.Parse(Request.QueryString["mcid"].ToString()), 43, Int32.Parse(Request.QueryString["mid"].ToString()));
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
        else
        {
            return "";
        }
    }

    protected void Btnedit_Click(object sender, EventArgs e)
    {
        string fckstr = LearnSite.Common.MarkdownContentGuard.NormalizeCodeFences(mcontent.Value);
        if (Texttitle.Text != "" && fckstr != "")
        {
            if (Request.QueryString["mcid"] != null && Request.QueryString["mid"] != null)
            {
                string Mcid = Request.QueryString["mcid"].ToString();
                string Mid = Request.QueryString["mid"].ToString();
                int mid = Int32.Parse(Mid);

                LearnSite.BLL.Mission missionbll = new LearnSite.BLL.Mission();
                LearnSite.Model.Mission mission = missionbll.GetModel(mid);
                if (mission == null)
                {
                    Labelmsg.Text = "取不到该主题，可能已被删除。";
                    return;
                }

                mission.Mtitle = HttpUtility.HtmlEncode(Texttitle.Text.Trim());
                mission.Mupload = true;
                mission.Mcategory = 43;//硬件模拟页面
                mission.Mpublish = CheckPublish.Checked;
                mission.Mcontent = HttpUtility.HtmlEncode(fckstr);
                mission.Mfiletype = "mmake";
                mission.Mdate = DateTime.Now;
                mission.Mhit = 0;
                mission.Mgroup = false;
                if (DDLMgid.SelectedValue != "")
                    mission.Mgid = Int32.Parse(DDLMgid.SelectedValue);
                else
                    mission.Mgid = 0;

                if (Fupload.HasFile)
                {
                    string xmlfilename = Fupload.FileName;
                    string savePath = LearnSite.Store.CourseStore.GetSaveUrl("Course", Mcid);
                    string shortFileName = Path.GetFileName(xmlfilename);
                    string savefilename = savePath + shortFileName;
                    string sbpath = this.Server.MapPath(savefilename);
                    Fupload.SaveAs(sbpath);
                    mission.Mexample = savefilename;//有上传才替换示例
                }

                missionbll.Update(mission);

                if (LearnSite.Common.MmakeTask.Ready())
                {
                    LearnSite.Common.MmakeTask.Save(mid, CheckShare.Checked, CheckShow.Checked);
                }

                LearnSite.Model.ListMenu lmodel = new LearnSite.Model.ListMenu();
                LearnSite.BLL.ListMenu lbll = new LearnSite.BLL.ListMenu();

                lmodel.Lcid = Int32.Parse(Mcid);
                lmodel.Lxid = mid;
                lmodel.Ltype = 43;//页面类型为43 硬件模拟
                lmodel.Lshow = CheckPublish.Checked;
                lmodel.Ltitle = Texttitle.Text.Trim();
                lbll.UpdateMenuThree(lmodel);
                ctlGauge.SaveByLxid(Int32.Parse(Mcid), lmodel.Ltype, mid);
                System.Threading.Thread.Sleep(500);
                string url = "~/teacher/newhwshow.aspx?mcid=" + Mcid + "&mid=" + Mid;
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
            if (mission == null) { return; }

            CheckPublish.Checked = mission.Mpublish;
            Texttitle.Text = mission.Mtitle;
            mcontent.Value = HttpUtility.HtmlDecode(mission.Mcontent);

            string mgid = mission.Mgid.ToString();
            if (DDLMgid.Items.FindByValue(mgid) != null)
                DDLMgid.SelectedValue = mgid;

            CheckShare.Checked = LearnSite.Common.MmakeTask.GetShare(Mid) == 1;
            CheckShow.Checked = LearnSite.Common.MmakeTask.GetShow(Mid) == 1;

            string examurl = mission.Mexample;
            if (!string.IsNullOrEmpty(examurl))
            {
                string filename = LearnSite.Common.WordProcess.getshortfname(examurl);
                HlExample.Text = filename;
                HlExample.NavigateUrl = examurl;
            }
            else
            {
                HlExample.Text = "";
            }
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
}
