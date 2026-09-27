using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Teacher_courseedit : System.Web.UI.Page
{
    protected string FeedbackMessage = string.Empty;
    protected string FeedbackType = "info";

    protected override void OnInit(EventArgs e)
    {
        base.OnInit(e);
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        if (!IsPostBack)
        {
            Master.Page.Title = LearnSite.Common.CookieHelp.SetMainPageTitle() + "学案编辑页面";
            if (Request.QueryString["cid"] != null)
            {
                ShowTypename();
                Grade();
                Showcourse();
            }
        }
    }

    protected string GetFeedbackMessage()
    {
        return HttpUtility.JavaScriptStringEncode(FeedbackMessage ?? string.Empty);
    }

    protected string GetFeedbackType()
    {
        return HttpUtility.JavaScriptStringEncode(FeedbackType ?? "info");
    }

    protected string myCid()
    {
        if (Request.QueryString["cid"] != null)
        {
            return Request.QueryString["cid"].ToString();
        }
        else
        {
            return "";
        }
    }
    protected void Btnedit_Click(object sender, EventArgs e)
    {
        string fckstr = LearnSite.Common.MarkdownContentGuard.NormalizeCodeFences(mcontent.Value);
            if (fckstr != null)
            {
                fckstr = fckstr.Trim();
                if (fckstr == "")
                {
                    FeedbackMessage = "学案内容不能为空！";
                    FeedbackType = "error";
                    return;
                }

                if (Request.Cookies[LearnSite.Common.CookieHelp.teaCookieNname] != null)
                {
                    string Mcidstr = Request.QueryString["cid"].ToString();                
                    int myCid = Int32.Parse(Mcidstr);
                    LearnSite.Model.Courses course = new LearnSite.Model.Courses();
                    course.Cid = myCid;
                    course.Ctitle = HttpUtility.HtmlEncode(Texttitle.Text.Trim());
                    course.Cclass = DDLclass.SelectedValue;
                    course.Ccontent = HttpUtility.HtmlEncode(fckstr);
                    course.Cdate = DateTime.Now;
                    course.Cks = Int32.Parse(DDLCks.SelectedValue);
                    course.Cobj = Int32.Parse(DDLcobj.SelectedValue);
                    course.Cterm = Int32.Parse(DDLCterm.SelectedValue);
                    LearnSite.Model.TeaCook tcook = new LearnSite.Model.TeaCook();
                    course.Chid = tcook.Hid;
                    course.Cpublish = CheckPublish.Checked;

                    string hiddenUrl = HiddenBannerUrl.Value;
                    course.Cbanner = !string.IsNullOrEmpty(hiddenUrl) ? hiddenUrl : HLbanner.NavigateUrl;

                    LearnSite.BLL.Courses coursebll = new LearnSite.BLL.Courses();
                    coursebll.UpdateCourse(course);

                    // 保存知识库绑定（空值=清除绑定，走自动匹配）
                    LearnSite.BLL.CourseKB kbbll = new LearnSite.BLL.CourseKB();
                    kbbll.SaveBinding(myCid, DDLkb.SelectedValue);

                    System.Threading.Thread.Sleep(500);
                    //保存成功后直接跳转到学案显示页面
                    string backUrl = "~/teacher/courseshow.aspx?cid=" + myCid;
                    Response.Redirect(backUrl, false);
                    return;
                }
           }

    }
    private void Showcourse()
    {
        int myCid = Int32.Parse(Request.QueryString["cid"].ToString());
        LearnSite.Model.Courses course = new LearnSite.Model.Courses();
        LearnSite.BLL.Courses cbll = new LearnSite.BLL.Courses();
        course = cbll.GetModel(myCid);
        Texttitle.Text = course.Ctitle;
        DDLclass.SelectedValue = course.Cclass;
        DDLcobj.SelectedValue = course.Cobj.ToString();
        DDLCterm.SelectedValue = course.Cterm.ToString();
        DDLCks.SelectedValue = course.Cks.ToString();
        mcontent.Value = HttpUtility.HtmlDecode(course.Ccontent);
        CheckPublish.Checked = course.Cpublish;
        LiteralBannerPreviewTitle.Text = course.Ctitle;
        HLbanner.NavigateUrl = course.Cbanner;
        HiddenBannerUrl.Value = course.Cbanner;
        HLbanner.Visible = !string.IsNullOrEmpty(course.Cbanner);
        BindKnowledgeBase(course);
        BindQfTasks(myCid);
    }

    /// <summary>
    /// 列出本学案的数据收集表（1 个学案可建多个），并顺带统计已收条数
    /// </summary>
    private void BindQfTasks(int cid)
    {
        RepeaterQf.DataSource = null;
        RepeaterQf.DataBind();
        LitQfEmpty.Text = string.Empty;

        if (cid <= 0)
            return;

        DataTable table = new DataTable();
        table.Columns.Add("Qid", typeof(int));
        table.Columns.Add("Qtitle", typeof(string));
        table.Columns.Add("Qpublish", typeof(int));
        table.Columns.Add("Qcount", typeof(int));

        try
        {
            LearnSite.BLL.QfTask qfBll = new LearnSite.BLL.QfTask();
            LearnSite.BLL.QfData qfDataBll = new LearnSite.BLL.QfData();
            DataSet ds = qfBll.GetListByCid(cid);
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    int qid = 0;
                    int.TryParse(Convert.ToString(row["Qid"]), out qid);
                    if (qid <= 0)
                        continue;

                    int publish = 0;
                    int.TryParse(Convert.ToString(row["Qpublish"]), out publish);

                    DataRow target = table.NewRow();
                    target["Qid"] = qid;
                    target["Qtitle"] = Convert.ToString(row["Qtitle"]);
                    target["Qpublish"] = publish;
                    target["Qcount"] = qfDataBll.CountByQid(qid);
                    table.Rows.Add(target);
                }
            }
        }
        catch
        {
            // 收集表查询失败不影响学案编辑
        }

        RepeaterQf.DataSource = table;
        RepeaterQf.DataBind();

        if (table.Rows.Count == 0)
        {
            LitQfEmpty.Text = "<div class=\"course-edit-qf-empty\">本学案还没有数据收集表。点“新建收集表”拿到 qid，再交给 AI 生成的 H5 使用。</div>";
        }
    }

    /// <summary>
    /// 新建收集表后跳到管理页，继续配置字段、上传学生页与大屏模板
    /// </summary>
    protected void BtnNewQf_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["cid"] == null)
            return;

        int cid = 0;
        if (!Int32.TryParse(Request.QueryString["cid"].ToString(), out cid) || cid <= 0)
            return;

        LearnSite.Model.TeaCook tcook = new LearnSite.Model.TeaCook();
        LearnSite.BLL.QfTask qfBll = new LearnSite.BLL.QfTask();
        int qid = qfBll.CreateForCourse(cid, tcook.Hid, "未命名收集表");
        if (qid > 0)
        {
            Response.Redirect("~/teacher/qfmanage.aspx?qid=" + qid, false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }

    /// <summary>
    /// 填充知识库下拉：按当前学案年级+学期定位册目录，列出课程 md；选中已有绑定
    /// </summary>
    private void BindKnowledgeBase(LearnSite.Model.Courses course)
    {
        DDLkb.Items.Clear();
        DDLkb.Items.Add(new ListItem("（自动匹配）", ""));

        if (course == null || !course.Cobj.HasValue || !course.Cterm.HasValue)
            return;

        string volume = LearnSite.Common.KbHelper.GradeToVolume(course.Cobj.Value, course.Cterm.Value);
        List<string> paths = LearnSite.Common.KbHelper.ListLessonPaths(volume);
        foreach (string p in paths)
        {
            string name = System.IO.Path.GetFileName(p.Replace('\\', '/'));
            DDLkb.Items.Add(new ListItem(volume + "/" + name, p));
        }

        try
        {
            LearnSite.BLL.CourseKB kbbll = new LearnSite.BLL.CourseKB();
            LearnSite.Model.CourseKB binding = kbbll.GetModelByCid(course.Cid);
            if (binding != null && !string.IsNullOrEmpty(binding.KbPath))
            {
                ListItem item = DDLkb.Items.FindByValue(binding.KbPath);
                if (item != null)
                    DDLkb.SelectedValue = binding.KbPath;
            }
        }
        catch
        {
            // 查询绑定失败时不影响学案编辑
        }
    }
    private void Grade()
    {
        LearnSite.BLL.Room room = new LearnSite.BLL.Room();
        DDLcobj.DataSource = room.GetAllGrade();
        DDLcobj.DataTextField = "Rgrade";
        DDLcobj.DataValueField = "Rgrade";
        DDLcobj.DataBind();
    }
    private void ShowTypename()
    {
        DDLclass.DataSource = LearnSite.Common.TypeNameList.CourseType();
        DDLclass.DataBind();
        DDLCks.DataSource = LearnSite.Common.TypeNameList.CoursePeriod();
        DDLCks.DataBind();
    }

    protected void Btnreturn_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["cid"] != null)
        {
            string Cid = Request.QueryString["cid"].ToString();
            string url = "~/teacher/courseshow.aspx?cid=" + Cid;
            Response.Redirect(url, false);
        }
    }
}
