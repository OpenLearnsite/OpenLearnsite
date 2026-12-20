using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class student_markdown : System.Web.UI.Page
{
    protected string Id = " ";
    protected string Owner = " ";
    protected string Fpage = "#";
    protected string Mcontents = " ";
    protected string Mtitle = " ";
    protected string codefile = "";
    protected string Snum = " ";
    protected string Mypage = "";
    protected string Mytitle = "新文档";
    protected string CollabMode = "personal";
    protected string CollabLid = "";
    protected string CollabSname = "";
    protected string CollabSnum = "";
    protected string TplContent = "";
    protected string PreviewOnly = "0";
    protected string TemplateLocked = "0";

    protected string JsEsc(string value)
    {
        return HttpUtility.JavaScriptStringEncode(value == null ? "" : value);
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            if (Request.QueryString["lid"] != null)
            {
                LearnSite.Common.CookieHelp.KickStudent();
                if (!IsPostBack)
                {
                    ShowMission();
                }
            }
        }
        else
        {
            LearnSite.Common.CookieHelp.JudgeStudentCookies();
        }
    }

    private void ShowMission()
    {
        string Lid = Request.QueryString["lid"].ToString();
        if (LearnSite.Common.WordProcess.IsNum(Lid))
        {
            LearnSite.BLL.ListMenu lbll = new LearnSite.BLL.ListMenu();
            LearnSite.Model.ListMenu lmodel = new LearnSite.Model.ListMenu();
            lmodel = lbll.GetModel(Int32.Parse(Lid));

            string Cid = lmodel.Lcid.ToString();
            string Mid = lmodel.Lxid.ToString();
            Id = Cid + "-" + Mid + "-" + Lid;
            CollabLid = Lid;
            int mill = DateTime.Now.Millisecond;
            Fpage = "../student/program.aspx?lid=" + Lid + "&mill=" + mill;
            LearnSite.Model.Mission model = new LearnSite.Model.Mission();
            LearnSite.BLL.Mission mn = new LearnSite.BLL.Mission();
            model = mn.GetModel(Int32.Parse(Mid));
            if (model != null)
            {
                PreviewOnly = LearnSite.Common.MarkdownActivityOptions.IsPreviewOnly(model.Mexample) ? "1" : "0";
                TemplateLocked = LearnSite.Common.MarkdownActivityOptions.IsTemplateLocked(model.Mexample) ? "1" : "0";
                LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
                string Sname = cook.Sname;
                Snum = cook.Snum;
                CollabSnum = (Snum ?? "").Trim();

                Mcontents = HttpUtility.HtmlDecode(model.Mcontent);
                Mtitle = model.Mtitle;
                Owner = HttpUtility.UrlDecode(Sname);
                CollabSname = Owner;
                TplContent = LearnSite.Common.MarkdownTemplate.GetTemplate(Int32.Parse(Mid));
                if (model.Mgroup)
                {
                    // 小组协作：组号以数据库 Students 记录为准，Cookie 中的组号可能过期
                    int gid = 0;
                    if (cook.Sid > 0)
                    {
                        LearnSite.Model.Students stu = new LearnSite.BLL.Students().GetModel(cook.Sid);
                        if (stu != null && stu.Sgroup.HasValue) gid = stu.Sgroup.Value;
                    }
                    if (gid > 0)
                    {
                        CollabMode = "collab";
                        codefile = "";
                        Mytitle = "加载中…";
                    }
                    else
                    {
                        CollabMode = "nogroup";
                        codefile = "";
                        Mytitle = "Markdown写作";
                    }
                }
                else
                {
                    LearnSite.BLL.Works wbll = new LearnSite.BLL.Works();
                    LearnSite.Model.Works wmodel = new LearnSite.Model.Works();
                    wmodel = wbll.GetModelByStu(Int32.Parse(Mid), Snum);
                    if (wmodel != null)
                    {
                        Mytitle = wmodel.Wtitle;
                        codefile = wmodel.Wcode;//如果不为空，则获取原来的作品链接
                    }
                    else if (!string.IsNullOrEmpty(TplContent))
                    {
                        // 首次进入且没有历史作品：以老师提供的范例（半成品）作为初始内容
                        codefile = TplContent;
                    }
                }
            }
        }
    }
}