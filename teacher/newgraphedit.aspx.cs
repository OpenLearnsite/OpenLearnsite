using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;

public partial class Teacher_newgraphedit : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        if (Request.QueryString["mcid"] != null && Request.QueryString["mid"] != null)
        {
            if (!IsPostBack)
            {
                Master.Page.Title = LearnSite.Common.CookieHelp.SetMainPageTitle() + "新流程图修改页面";
                ShowMgid();
                missionview();
                if (!LearnSite.Common.FlowTask.ColumnsReady())
                {
                    TextCode.Enabled = false;
                    FuploadPy.Enabled = false;
                    DDLFlowgen.Enabled = false;
                    Labelmsg.Text = "提示：数据库还没执行迁移 1.9.4.26（Mission 缺 Mcode / Mflowgen 列），"
                        + "代码实例与本课互转开关暂时用不了。";
                }
                // 卡通画板依赖 Mission.Mstyle（迁移 1.9.4.27）
                if (!LearnSite.Common.FlowTask.StyleReady())
                {
                    DDLFlowgen.Items.Remove(DDLFlowgen.Items.FindByValue("cartoon"));
                    Labelmsg.Text += " 提示：数据库还没执行迁移 1.9.4.27（Mission 缺 Mstyle 列），"
                        + "暂时只能保存为标准流程图，下拉里的「通用步骤」已隐藏。";
                }
                ctlGauge.LoadByLxid(Int32.Parse(Request.QueryString["mcid"].ToString()), 42, Int32.Parse(Request.QueryString["mid"].ToString()));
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

                LearnSite.Model.Mission mission = new LearnSite.Model.Mission();
                mission.Mid = Int32.Parse(Mid);
                mission.Mtitle = HttpUtility.HtmlEncode(Texttitle.Text.Trim());
                mission.Mupload = true;
                mission.Mcategory = 42;//新流程图页面
                mission.Mpublish = CheckPublish.Checked;
                mission.Mcontent = HttpUtility.HtmlEncode(fckstr);
                mission.Mfiletype = "xml";
                mission.Mdate = DateTime.Now;
                mission.Mhit = 0;
                mission.Mgroup = false;
                if (DDLMgid.SelectedValue != "")
                    mission.Mgid = Int32.Parse(DDLMgid.SelectedValue);
                else
                    mission.Mgid = 0;

                string exampleurl = "";//实例路径
                if (Fupload.HasFile)
                {
                    string xmlfilename = Fupload.FileName;
                    string savePath = LearnSite.Store.CourseStore.GetSaveUrl("Course", Mcid);
                    string shortFileName = Path.GetFileName(xmlfilename);
                    string savefilename = savePath + shortFileName;
                    string sbpath = this.Server.MapPath(savefilename);
                    Fupload.SaveAs(sbpath);
                    exampleurl = savefilename;
                    mission.Mexample = exampleurl;//如何有上传，则修改编程实例
                }

                LearnSite.BLL.Mission missionbll = new LearnSite.BLL.Mission();
                missionbll.Update(mission);

                // 代码实例 + 学案级「代码⇄流程图」/画板样式（同一个下拉：cartoon = 卡通画板）
                string sel = DDLFlowgen.SelectedValue;
                LearnSite.Common.FlowTask.Save(Int32.Parse(Mid), ReadCodeText(), ParseFlowgen(sel));
                // 学案级画板样式（列不存在时 FlowTask 内部吞掉）
                LearnSite.Common.FlowTask.SaveStyle(Int32.Parse(Mid), ParseStyle(sel));

                LearnSite.Model.ListMenu lmodel = new LearnSite.Model.ListMenu();
                LearnSite.BLL.ListMenu lbll = new LearnSite.BLL.ListMenu();

                lmodel.Lcid = Int32.Parse(Mcid);
                lmodel.Lxid = Int32.Parse(Mid);
                lmodel.Ltype = 42;//页面类型为42 新流程图
                lmodel.Lshow = CheckPublish.Checked;
                lmodel.Ltitle = Texttitle.Text.Trim();
                lbll.UpdateMenuThree(lmodel);
                ctlGauge.SaveByLxid(Int32.Parse(Mcid), lmodel.Ltype, Int32.Parse(Mid));
                System.Threading.Thread.Sleep(500);
                string url = "~/teacher/newgraphshow.aspx?mcid=" + Mcid + "&mid=" + Mid;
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
    /// <summary>取代码实例：优先 .py 上传内容，其次手工粘贴（统一成 \n 换行）</summary>
    private string ReadCodeText()
    {
        string txt = "";
        try
        {
            if (FuploadPy != null && FuploadPy.HasFile)
            {
                using (StreamReader sr = new StreamReader(FuploadPy.FileContent, System.Text.Encoding.UTF8, true))
                {
                    txt = sr.ReadToEnd();
                }
            }
        }
        catch { txt = ""; }

        if (string.IsNullOrEmpty(txt) && TextCode != null)
        {
            txt = TextCode.Text;
        }
        if (txt == null) { return ""; }
        return txt.Replace("\r\n", "\n").Replace("\r", "\n").TrimEnd();
    }

    /// <summary>下拉值 → 画板样式：cartoon=卡通式（1），其余按标准（0）</summary>
    private static int ParseStyle(string v)
    {
        return ((v == null ? "" : v.Trim().ToLowerInvariant()) == "cartoon") ? 1 : 0;
    }

    /// <summary>下拉值 → 学案级模式；空串 / cartoon = 跟随全局（存 NULL）；3 = 双向 + 自动加载扩展库</summary>
    private static int? ParseFlowgen(string v)
    {
        v = (v == null ? "" : v.Trim().ToLowerInvariant());
        if (v == "" || v == "cartoon") { return null; }
        int m;
        if (!int.TryParse(v, out m)) { return null; }
        if (m < 0) { m = 0; }
        if (m > 3) { m = 3; }
        return m;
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
            LearnSite.Model.Mission mission = new LearnSite.Model.Mission();
            LearnSite.BLL.Mission missionbll = new LearnSite.BLL.Mission();
            mission = missionbll.GetModel(Mid);
            CheckPublish.Checked = mission.Mpublish;
            Texttitle.Text = mission.Mtitle;
            mcontent.Value = HttpUtility.HtmlDecode(mission.Mcontent);
            
            string mgid = mission.Mgid.ToString();
            if (DDLMgid.Items.FindByValue(mgid) != null)
                DDLMgid.SelectedValue = mgid;

            // 回显代码实例与学案级互转模式/画板样式（列不存在时 FlowTask 返回空 / null）
            TextCode.Text = LearnSite.Common.FlowTask.GetCode(Mid);
            int? flow = LearnSite.Common.FlowTask.GetFlowGen(Mid);
            int style = LearnSite.Common.FlowTask.GetStyle(Mid);
            DDLFlowgen.SelectedValue = (style == 1) ? "cartoon" : (flow.HasValue ? flow.Value.ToString() : "");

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
