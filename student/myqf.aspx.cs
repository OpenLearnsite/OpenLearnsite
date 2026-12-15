using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

/// <summary>
/// 学生端「交互学习」：列出本人提交过的数据收集表（所属学案 / 相关活动 / 查看 / 学分 / 年级 / 学期）
/// </summary>
public partial class Student_myqf : System.Web.UI.Page
{
    LearnSite.Model.Cook cook = new LearnSite.Model.Cook();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            LearnSite.Common.CookieHelp.KickStudent();
            if (!IsPostBack)
            {
                ShowQf();
            }
        }
        else
        {
            LearnSite.Common.CookieHelp.JudgeStudentCookies();
        }
    }

    private void ShowQf()
    {
        LearnSite.BLL.QfData qbll = new LearnSite.BLL.QfData();
        System.Data.DataTable dt = qbll.GetListByStudent(cook.Snum);
        // 教师端「分数/等级」开关（Room.Rlevel）开启时，学分列用等第显示
        bool useLevel = new LearnSite.BLL.Room().GetRlevel(cook.Sgrade, cook.Sclass);
        GridViewqf.DataSource = useLevel ? LearnSite.BLL.QfData.ToGradeColumn(dt, "Dscore") : dt;
        GridViewqf.DataBind();
    }

    protected void GridViewqf_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridView theGrid = sender as GridView;
        int newPageIndex = e.NewPageIndex;
        newPageIndex = newPageIndex < 0 ? 0 : newPageIndex;
        newPageIndex = newPageIndex >= theGrid.PageCount ? theGrid.PageCount - 1 : newPageIndex;
        theGrid.PageIndex = newPageIndex;
        ShowQf();
    }

    protected void GridViewqf_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //当鼠标放上去的时候 先保存当前行的背景颜色 并给附一颜色
            e.Row.Attributes.Add("onmouseover", "currentcolor=this.style.backgroundColor;this.style.backgroundColor='#E1E8E1',this.style.fontWeight='';");
            //当鼠标离开的时候 将背景颜色还原的以前的颜色
            e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor=currentcolor,this.style.fontWeight='';");
            //单击行改变行背景颜色
            e.Row.Attributes.Add("onclick", "this.style.backgroundColor='#D8E0D8'; this.style.color='buttontext';this.style.cursor='default';");
        }
    }
}
