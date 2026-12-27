using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Student_mywork : System.Web.UI.Page
{
    LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
    private bool useLevel;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            LearnSite.Common.CookieHelp.KickStudent();
            if (!IsPostBack)
            { 
                ShowWorks();
                ShowWorksTop();
            }
        }
        else
        {
            LearnSite.Common.CookieHelp.JudgeStudentCookies();
        }
    }
    private void ShowWorksTop()
    {
        LearnSite.BLL.Works ws = new LearnSite.BLL.Works();
        Topwork.DataSource = ws.ShowBestWork(cook.Sgrade, cook.Syear, cook.ThisTerm);
        Topwork.DataBind();
    }

    private void ShowWorks()
    {
        string mysnum = cook.Snum;
        LearnSite.BLL.Room rbll = new LearnSite.BLL.Room();
        useLevel = rbll.GetRlevel(cook.Sgrade, cook.Sclass);
        LearnSite.BLL.Works ws = new LearnSite.BLL.Works();
        GridViewworks.DataSource = ws.ShowMywork(mysnum);
        GridViewworks.DataBind();
    }

    protected void GridViewworks_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridView theGrid = sender as GridView;  // refer to the GridView
        int newPageIndex = 0;

        if (-2 == e.NewPageIndex)
        { // when click the "GO" Button
            TextBox txtNewPageIndex = null;

            GridViewRow pagerRow = theGrid.BottomPagerRow;

            if (null != pagerRow)
            {
                txtNewPageIndex = pagerRow.FindControl("txtNewPageIndex") as TextBox;   // refer to the TextBox with the NewPageIndex value
            }

            if (null != txtNewPageIndex)
            {

                newPageIndex = int.Parse(txtNewPageIndex.Text) - 1; // get the NewPageIndex
            }
        }
        else
        {  // when click the first, last, previous and next Button
            newPageIndex = e.NewPageIndex;
        }

        // check to prevent form the NewPageIndex out of the range
        newPageIndex = newPageIndex < 0 ? 0 : newPageIndex;
        newPageIndex = newPageIndex >= theGrid.PageCount ? theGrid.PageCount - 1 : newPageIndex;
        theGrid.PageIndex = newPageIndex;
        ShowWorks();
    }
    private string ScoreToGrade(int score)
    {
        switch (score)
        {
            case 12: return "G";
            case 10: return "A";
            case 8:  return "B";
            case 6:  return "C";
            case 4:  return "D";
            case 2:  return "E";
            case 0:  return "O";
            default: return score.ToString();
        }
    }

    protected void GridViewworks_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (useLevel)
            {
                object val = DataBinder.Eval(e.Row.DataItem, "Wscore");
                if (val != null && val != DBNull.Value)
                {
                    int score;
                    if (int.TryParse(val.ToString(), out score))
                        e.Row.Cells[4].Text = ScoreToGrade(score);
                }
            }
            //当鼠标放上去的时候 先保存当前行的背景颜色 并给附一颜色 
            e.Row.Attributes.Add("onmouseover", "currentcolor=this.style.backgroundColor;this.style.backgroundColor='#E1E8E1',this.style.fontWeight='';");
            //当鼠标离开的时候 将背景颜色还原的以前的颜色 
            e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor=currentcolor,this.style.fontWeight='';");
            //单击行改变行背景颜色 
            e.Row.Attributes.Add("onclick", "this.style.backgroundColor='#D8E0D8'; this.style.color='buttontext';this.style.cursor='default';");
        }
    }

    protected void Topwork_RowDataBound(object sender, GridViewRowEventArgs e)
    {        
        if (e.Row.RowIndex > -1)
        {
            e.Row.Cells[0].Text = Convert.ToString(Topwork.PageIndex * Topwork.PageSize + e.Row.RowIndex + 1);
        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            // 兼容历史作品把作者姓名存成 URL 编码的情况（如 %e5%ad%a6...），显示时还原为中文
            if (e.Row.Cells.Count > 1)
            {
                string wname = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "Wname"));
                if (!string.IsNullOrEmpty(wname) && wname.IndexOf('%') >= 0)
                {
                    string decodedName = HttpUtility.UrlDecode(wname);
                    if (!string.IsNullOrEmpty(decodedName))
                        e.Row.Cells[1].Text = HttpUtility.HtmlEncode(decodedName);
                }
            }
            //当鼠标放上去的时候 先保存当前行的背景颜色 并给附一颜色 
            e.Row.Attributes.Add("onmouseover", "currentcolor=this.style.backgroundColor;this.style.backgroundColor='#E1E8E1',this.style.fontWeight='';");
            //当鼠标离开的时候 将背景颜色还原的以前的颜色 
            e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor=currentcolor,this.style.fontWeight='';");
            //单击行改变行背景颜色 
            e.Row.Attributes.Add("onclick", "this.style.backgroundColor='#D8E0D8'; this.style.color='buttontext';this.style.cursor='default';");
        }
    }
}
