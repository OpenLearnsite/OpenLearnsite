using System;
using System.Data;
using System.Web;

/// <summary>
/// 学生「同学作品」页（硬件模拟，Ltype=43）。
/// 只有教师在本环节打开「允许学生互看作品」（Mission.Mshare=1）才可访问；
/// 列表只取本班（当前登录学生的年级 + 班级）在这一环节保存的作品，
/// 展示保存时生成的工作区截图，点击进入只读预览。
/// </summary>
public partial class Student_mmakegallery : System.Web.UI.Page
{
    /// <summary>返回硬件模拟页的地址</summary>
    protected string BackUrl = "~/student/myinfo.aspx";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            LearnSite.Common.CookieHelp.JudgeStudentCookies();
            return;
        }
        if (Request.QueryString["lid"] == null)
        {
            Response.Redirect("~/student/myinfo.aspx", false);
            return;
        }

        int lid;
        if (!int.TryParse(Request.QueryString["lid"], out lid))
        {
            Response.Redirect("~/student/myinfo.aspx", false);
            return;
        }
        BackUrl = ResolveUrl("~/student/mmake.aspx") + "?lid=" + lid;

        LearnSite.Model.ListMenu lmodel = new LearnSite.BLL.ListMenu().GetModel(lid);
        if (lmodel == null || !lmodel.Lcid.HasValue || !lmodel.Lxid.HasValue)
        {
            Response.Redirect(BackUrl, false);
            return;
        }
        int mid = lmodel.Lxid.Value;

        // 教师没开「学生互看」就直接打回硬件模拟页，不给看
        if (LearnSite.Common.MmakeTask.GetShare(mid) != 1)
        {
            Response.Redirect(BackUrl, false);
            return;
        }

        if (!IsPostBack)
        {
            BindWorks(lid, mid);
        }
    }

    private void BindWorks(int lid, int mid)
    {
        LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
        LabelTitle.Text = "本班同学作品";

        LearnSite.BLL.Works wbll = new LearnSite.BLL.Works();
        DataTable dt = wbll.ShowClassWorksBySort(cook.Sgrade, cook.Sclass, mid, "1");
        if (dt != null)
        {
            dt.Columns.Add("ThumbUrl", typeof(string));
            dt.Columns.Add("ViewUrl", typeof(string));

            string placeholder = ResolveUrl("~/images/program.png");
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DataRow row = dt.Rows[i];
                string wid = row["Wid"].ToString();
                string thumb = "";
                try
                {
                    LearnSite.Model.Works wm = wbll.GetModel(Int32.Parse(wid));
                    if (wm != null) thumb = wm.Wthumbnail;
                }
                catch { }
                row["ThumbUrl"] = string.IsNullOrEmpty(thumb) ? placeholder : ResolveUrl(thumb);
                row["ViewUrl"] = ResolveUrl("~/student/mmakeview.aspx") + "?wid=" + wid + "&lid=" + lid;
            }
        }

        RptWorks.DataSource = dt;
        RptWorks.DataBind();

        int count = dt == null ? 0 : dt.Rows.Count;
        LabelCount.Text = count > 0 ? "共 " + count + " 件" : "";
        EmptyBox.Visible = count == 0;
    }
}
