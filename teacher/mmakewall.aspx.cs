using System;
using System.Data;
using System.Web;

/// <summary>
/// 教师「大屏展示」页（硬件模拟，Ltype=43）。
/// 只有本环节打开了「允许大屏展示」（Mission.Mshow=1）才可访问；
/// 网格显示本班在这一环节保存的作品截图，默认 15 秒自动刷新。
/// 班级默认取教师当前正在上课的班级，也可用 wgrade / wclass 指定。
/// </summary>
public partial class Teacher_mmakewall : System.Web.UI.Page
{
    protected string BackUrl = "~/teacher/course.aspx";

    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();

        int mcid, mid;
        if (!TryGet("mcid", out mcid) || !TryGet("mid", out mid))
        {
            Response.Write("<div style='padding:40px;font:16px/1.8 sans-serif'>缺少学案或主题参数，无法打开大屏。</div>");
            Response.End();
            return;
        }
        BackUrl = ResolveUrl("~/teacher/newhwshow.aspx") + "?mcid=" + mcid + "&mid=" + mid;

        if (LearnSite.Common.MmakeTask.GetShow(mid) != 1)
        {
            Response.Write("<div style='padding:40px;font:16px/1.8 sans-serif;color:#b91c1c'>"
                + "本环节还没有打开「允许大屏展示」，请先到活动编辑页打开该开关。</div>");
            Response.End();
            return;
        }

        LearnSite.Model.TeaCook tcook = new LearnSite.Model.TeaCook();
        int sgrade, sclass;
        if (!TryGet("wgrade", out sgrade) || !TryGet("wclass", out sclass))
        {
            DataTable cur = new LearnSite.BLL.Room().GetCurrentTeachingClass(tcook.Hid);
            if (cur == null || cur.Rows.Count == 0)
            {
                Response.Write("<div style='padding:40px;font:16px/1.8 sans-serif'>取不到当前上课班级，"
                    + "请在地址后加 <code>wgrade</code> 与 <code>wclass</code> 参数，或先在教师首页开始上课。</div>");
                Response.End();
                return;
            }
            sgrade = Convert.ToInt32(cur.Rows[0]["Rgrade"]);
            sclass = Convert.ToInt32(cur.Rows[0]["Rclass"]);
        }

        if (!IsPostBack)
        {
            BindWorks(mcid, mid, sgrade, sclass);
        }
    }

    private void BindWorks(int mcid, int mid, int sgrade, int sclass)
    {
        LearnSite.Model.Mission mission = new LearnSite.BLL.Mission().GetModel(mid);
        LabelTitle.Text = mission == null ? "硬件模拟 · 大屏展示" : mission.Mtitle;
        LabelSub.Text = sgrade + " 年级 " + sclass + " 班";

        LearnSite.BLL.Works wbll = new LearnSite.BLL.Works();
        DataTable dt = wbll.ShowClassWorksBySort(sgrade, sclass, mid, "1");
        if (dt != null)
        {
            dt.Columns.Add("ThumbUrl", typeof(string));
            string placeholder = ResolveUrl("~/images/program.png");
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DataRow row = dt.Rows[i];
                string thumb = "";
                try
                {
                    LearnSite.Model.Works wm = wbll.GetModel(Convert.ToInt32(row["Wid"]));
                    if (wm != null) thumb = wm.Wthumbnail;
                }
                catch { }
                row["ThumbUrl"] = string.IsNullOrEmpty(thumb) ? placeholder : ResolveUrl(thumb);
            }
        }

        RptWorks.DataSource = dt;
        RptWorks.DataBind();
        EmptyBox.Visible = (dt == null || dt.Rows.Count == 0);
    }

    private bool TryGet(string key, out int value)
    {
        value = 0;
        if (Request.QueryString[key] == null) return false;
        return int.TryParse(Request.QueryString[key], out value);
    }
}
