using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Student_allchinese : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            if (!IsPostBack)
            {
                ShowChinese();
            }
        }
        else
        {
            LearnSite.Common.CookieHelp.JudgeStudentCookies();
        }
    }
    private void ShowChinese()
    {
        LearnSite.Model.Cook cook = new LearnSite.Model.Cook();

        LearnSite.BLL.Pchinese pcbll = new LearnSite.BLL.Pchinese();
        string sestr = DDLselect.SelectedValue;
        bool gradeScope = (sestr == "2");
        // 校级榜已隐藏：只保留年级（前50）/班级（前20）；历史值 "1" 也按本班处理
        string area = gradeScope ? "2" : "3";
        int top = gradeScope ? 50 : 20;
        DataTable dt = pcbll.ShowAllChineseApple(area, cook.Sgrade, cook.Sclass, cook.ThisTerm);
        GVFinger.DataSource = LimitByStudent(dt, top);
        GVFinger.DataBind();
    }

    /// <summary>按学号去重并截取前 top 位同学</summary>
    private static DataTable LimitByStudent(DataTable src, int top)
    {
        if (src == null) return null;
        DataTable dst = src.Clone();
        HashSet<string> seen = new HashSet<string>();
        for (int i = 0; i < src.Rows.Count && seen.Count < top; i++)
        {
            string snum = src.Rows[i]["Psnum"] == DBNull.Value ? "" : src.Rows[i]["Psnum"].ToString().Trim();
            string key = snum == "" ? ("__row" + i) : snum;
            if (seen.Contains(key)) continue;
            seen.Add(key);
            dst.ImportRow(src.Rows[i]);
        }
        return dst;
    }

    protected void GVFinger_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowIndex > -1)
        {
            e.Row.Cells[0].Text = Convert.ToString(GVFinger.PageIndex * GVFinger.PageSize + e.Row.RowIndex + 1);
            string typedate = e.Row.Cells[6].Text;
            if (LearnSite.Common.Computer.IsToday(typedate))
                e.Row.Cells[2].ForeColor = System.Drawing.Color.SeaGreen;
        }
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
    protected void GVFinger_PageIndexChanging(object sender, GridViewPageEventArgs e)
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
        ShowChinese();
    }
    protected void DDLselect_SelectedIndexChanged(object sender, EventArgs e)
    {
        GVFinger.PageIndex = 0;
        ShowChinese();
    }
}