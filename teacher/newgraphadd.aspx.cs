using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;

public partial class Teacher_newgraphadd : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        if (Request.QueryString["mcid"] != null)
        {
            if (!IsPostBack)
            {
                Master.Page.Title = LearnSite.Common.CookieHelp.SetMainPageTitle() + "新流程图主题添加";
                ShowMgid();
                // 代码实例 / 学案级互转开关依赖 Mission.Mcode、Mission.Mflowgen（迁移 1.9.4.26）
                if (!LearnSite.Common.FlowTask.ColumnsReady())
                {
                    TextCode.Enabled = false;
                    FuploadPy.Enabled = false;
                    DDLFlowgen.Enabled = false;
                    Labelmsg.Text = "提示：数据库还没执行迁移 1.9.4.26（Mission 缺 Mcode / Mflowgen 列），"
                        + "下面的「代码实例」「本课代码⇄流程图」暂时用不了；主题本身仍能正常添加。";
                }
                // 画板样式依赖 Mission.Mstyle（迁移 1.9.4.27）
                if (!LearnSite.Common.FlowTask.StyleReady())
                {
                    DDLFlowgen.Items.Remove(DDLFlowgen.Items.FindByValue("cartoon"));
                    Labelmsg.Text += " 提示：数据库还没执行迁移 1.9.4.27（Mission 缺 Mstyle 列），"
                        + "暂时只能保存为标准流程图，下拉里的「通用步骤」已隐藏。";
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
        else
        {
            return "";
        }
    }
    protected void Btnadd_Click(object sender, EventArgs e)
    {
        string fckstr = LearnSite.Common.MarkdownContentGuard.NormalizeCodeFences(Request.Form["textareaItem"].Trim());
        if (Texttitle.Text != "" && fckstr != "")
        {
            if (Request.QueryString["mcid"] != null)
            {
                string Mcidstr = Request.QueryString["mcid"].ToString();
                int Mcid = Int32.Parse(Mcidstr);
                LearnSite.BLL.Mission missionbll = new LearnSite.BLL.Mission();
                LearnSite.BLL.ListMenu lbll = new LearnSite.BLL.ListMenu();
                int maxSort = lbll.GetMaxLsort(Mcid) + 1;

                LearnSite.Model.Mission mission = new LearnSite.Model.Mission();
                mission.Mcid = Mcid;
                mission.Mtitle = HttpUtility.HtmlEncode(Texttitle.Text.Trim());
                mission.Msort = maxSort;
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
                    string savePath = LearnSite.Store.CourseStore.GetSaveUrl("Course", Mcidstr);
                    string shortFileName = Path.GetFileName(xmlfilename);
                    string savefilename = savePath + shortFileName;
                    string sbpath = this.Server.MapPath(savefilename);
                    Fupload.SaveAs(sbpath);
                    exampleurl = savefilename;
                }
                mission.Mexample = exampleurl;//编程实例

                int mid = missionbll.Add(mission);

                // 代码实例 + 学案级「代码⇄流程图」/画板样式（同一个下拉：cartoon = 卡通画板）
                if (mid > 0)
                {
                    string sel = DDLFlowgen.SelectedValue;
                    LearnSite.Common.FlowTask.Save(mid, ReadCodeText(), ParseFlowgen(sel));
                    LearnSite.Common.FlowTask.SaveStyle(mid, ParseStyle(sel));
                }
                LearnSite.Model.ListMenu lmodel = new LearnSite.Model.ListMenu();
                lmodel.Lcid = Mcid;
                lmodel.Lshow = CheckPublish.Checked;
                lmodel.Lsort = maxSort;
                lmodel.Ltitle = Texttitle.Text.Trim();
                lmodel.Ltype = 42;//页面类型为42 新流程图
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
            Labelmsg.Text = "请填写主题！";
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

    /// <summary>取代码实例：优先 .py 上传内容，其次手工粘贴（统一成 \n 换行，Python 才不会因 \r 报错）</summary>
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

    /// <summary>下拉值 → 学案级模式；空串 / cartoon = 跟随全局（存 NULL，不是 0）；3 = 双向 + 自动加载扩展库</summary>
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

    /// <summary>下拉值 → 画板样式：cartoon=卡通式（1），其余按标准（0）</summary>
    private static int ParseStyle(string v)
    {
        return ((v == null ? "" : v.Trim().ToLowerInvariant()) == "cartoon") ? 1 : 0;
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
