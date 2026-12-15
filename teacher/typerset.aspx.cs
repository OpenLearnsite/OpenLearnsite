using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

/// <summary>
/// 中文打字设置：按「年级 + 上/下册」开放级别，取代原来逐篇勾选 Tid。
/// 页面本身只负责把老师所教年级喂给前端，级别读写全部走 typersetapi.ashx。
/// </summary>
public partial class Teacher_typerset : System.Web.UI.Page
{
    LearnSite.Model.TeaCook tcook = new LearnSite.Model.TeaCook();

    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        if (!IsPostBack)
        {
            Master.Page.Title = LearnSite.Common.CookieHelp.SetMainPageTitle() + "中文打字设置";
            Grade();
        }
    }

    /// <summary>
    /// 老师所教年级（没有班级记录时 GetGrade 会兜底给全部年级），写成 [1,2,3] 给前端
    /// </summary>
    private void Grade()
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("[");
        try
        {
            LearnSite.BLL.Room room = new LearnSite.BLL.Room();
            DataTable dt = room.GetGrade(tcook.Hid);//BLL 已收口成 DataTable
            if (dt != null)
            {
                bool first = true;
                foreach (DataRow row in dt.Rows)
                {
                    int g;
                    if (!int.TryParse(row["Rgrade"].ToString(), out g)) continue;
                    if (g < 1 || g > 9) continue;
                    if (!first) sb.Append(",");
                    sb.Append(g);
                    first = false;
                }
            }
        }
        catch
        {
            // 取不到年级不影响页面打开，前端会退回 1~9 年级
        }
        sb.Append("]");
        HidGrades.Value = sb.ToString();
    }
}
