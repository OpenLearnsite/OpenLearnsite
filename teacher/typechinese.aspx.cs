using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Teacher_typechinese : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        if (!IsPostBack)
        {
            Master.Page.Title = LearnSite.Common.CookieHelp.SetMainPageTitle() + "拼音词语浏览页面";
            // 词语列表改由 teacher/typechineseapi.ashx 按「级-课程」异步加载
        }
    }

    protected void BtnAdd_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/teacher/typechineseadd.aspx", false);
    }

    protected void BtnTypeSet_Click(object sender, EventArgs e)
    {
        // 1.9.3.18 起拼音词语与中文文章共用「按级别开放」，统一在打字设置页里点卡片
        Response.Redirect("~/teacher/typerset.aspx", false);
    }
}
