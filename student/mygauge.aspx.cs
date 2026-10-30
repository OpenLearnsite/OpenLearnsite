using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

/// <summary>
/// 学生端「学习评价」列表页。
///
/// 一行 = 一个课时（学案）：课时 / 课时学案 / 本课总评 / 等第 / 作品。
/// 「课时学案」点进去是 student/mycoursegauge.aspx?cid=，看该课的评价细目。
///
/// 口径与 mycoursegauge 的成长曲线保持一致：
///   · 本课总评 = GaugeCidReport.Calc + WorkBonus，封顶 GaugeConfig.BonusCap；
///   · 等第 = GaugeConfig.GradeOf(总评)；
///   · 作品 = GaugeCidReport.WorkRateEff（老师批改的作品得分率），没布置作品显示「无作业」。
/// 列表范围 = 本班本学期点过上课的学案 + 该生有评价/作品的学案。
/// </summary>
public partial class Student_mygauge : System.Web.UI.Page
{
    private readonly LearnSite.Model.Cook cook = new LearnSite.Model.Cook();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            LearnSite.Common.CookieHelp.KickStudent();
            Master.Page.Title = LearnSite.Common.CookieHelp.SetMainPageTitle() + "学习评价";
            if (!IsPostBack)
            {
                BindList();
            }
        }
        else
        {
            LearnSite.Common.CookieHelp.JudgeStudentCookies();
        }
    }

    private void BindList()
    {
        GridViewGauge.DataSource = BuildRows();
        GridViewGauge.DataBind();
    }

    private DataTable BuildRows()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("Cid", typeof(int));
        dt.Columns.Add("Cks", typeof(string));
        dt.Columns.Add("Ctitle", typeof(string));
        dt.Columns.Add("Total", typeof(string));
        dt.Columns.Add("Grade", typeof(string));
        dt.Columns.Add("Work", typeof(string));

        string snum = cook.Snum == null ? "" : cook.Snum.Trim();
        if (snum.Length == 0)
        {
            return dt;
        }

        // 只列「有评价记录」的学案：GaugeFeedback 里有该生（Fnum）的记录即收录。
        // 只有作品、没有评价记录的学案不显示；也不按年级/学期过滤，往期评价同样可查。
        string sql = @"
select distinct c.Cid, c.Ctitle, ISNULL(c.Cks,0) as Cks
from Courses c
where c.Cdelete = 0 and c.Cold = 0
  and c.Cid in (
        select Fcid from GaugeFeedback
        where Fnum = @N and Fcid is not null and Fcid > 0 and (Fwid is null or Fwid = 0))
order by ISNULL(c.Cks,0) asc, c.Cid asc";

        SqlParameter[] ps = {
            new SqlParameter("@N", SqlDbType.NVarChar, 50) { Value = snum }
        };

        DataTable src;
        try
        {
            src = LearnSite.DBUtility.DbHelperSQL.Query(sql, ps).Tables[0];
        }
        catch
        {
            return dt;
        }

        foreach (DataRow row in src.Rows)
        {
            int cid = ToInt(row["Cid"]);
            if (cid <= 0)
            {
                continue;
            }
            string title = row["Ctitle"] == DBNull.Value ? "" : row["Ctitle"].ToString().Trim();
            int cks = ToInt(row["Cks"]);

            string total = "—";
            string grade = "—";
            string work = "—";
            try
            {
                LearnSite.BLL.GaugeCidReport rep = LearnSite.BLL.GaugeCidReport.Load(cid, cook.Sgrade, cook.Sclass);
                if (rep != null)
                {
                    LearnSite.Common.GaugeResult res = rep.Calc(snum);
                    if (res != null && res.HasData && res.Score.HasValue)
                    {
                        double v = res.Score.Value + rep.WorkBonus(snum);
                        if (v < 0) { v = 0; }
                        int cap = LearnSite.Common.GaugeConfig.BonusCap;
                        if (v > cap) { v = cap; }
                        total = v.ToString("0.0") + "%";
                        grade = LearnSite.Common.GaugeConfig.GradeOf(v);
                    }

                    double? w = rep.WorkRateEff(snum);
                    if (w.HasValue)
                    {
                        work = w.Value.ToString("0.0") + "%";
                    }
                    else
                    {
                        work = rep.HasWork ? "待批" : "无作业";
                    }
                }
            }
            catch
            {
                // 单课评价数据异常不影响整张列表
            }

            DataRow nr = dt.NewRow();
            nr["Cid"] = cid;
            nr["Cks"] = cks > 0 ? "第 " + cks.ToString() + " 课" : "—";
            nr["Ctitle"] = title;
            nr["Total"] = total;
            nr["Grade"] = grade;
            nr["Work"] = work;
            dt.Rows.Add(nr);
        }

        return dt;
    }

    protected void GridViewGauge_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridView theGrid = sender as GridView;
        int newPageIndex = 0;

        if (-2 == e.NewPageIndex)
        {
            TextBox txtNewPageIndex = null;
            GridViewRow pagerRow = theGrid.BottomPagerRow;
            if (null != pagerRow)
            {
                txtNewPageIndex = pagerRow.FindControl("txtNewPageIndex") as TextBox;
            }
            if (null != txtNewPageIndex)
            {
                newPageIndex = int.Parse(txtNewPageIndex.Text) - 1;
            }
        }
        else
        {
            newPageIndex = e.NewPageIndex;
        }

        newPageIndex = newPageIndex < 0 ? 0 : newPageIndex;
        newPageIndex = newPageIndex >= theGrid.PageCount ? theGrid.PageCount - 1 : newPageIndex;
        theGrid.PageIndex = newPageIndex;
        BindList();
    }

    protected void GridViewGauge_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //当鼠标放上去的时候 先保存当前行的背景颜色 并给附一颜色
            e.Row.Attributes.Add("onmouseover", "currentcolor=this.style.backgroundColor;this.style.backgroundColor='#E1E8E1',this.style.fontWeight='';");
            //当鼠标离开的时候 将背景颜色还原的以前的颜色
            e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor=currentcolor,this.style.fontWeight='';");
        }
    }

    private static int ToInt(object v)
    {
        int r;
        return v != null && int.TryParse(v.ToString(), out r) ? r : 0;
    }
}
