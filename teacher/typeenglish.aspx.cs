using System;
using System.Web;
using System.Web.UI;

public partial class Teacher_typeenglish : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        if (!IsPostBack)
        {
            Master.Page.Title = LearnSite.Common.CookieHelp.SetMainPageTitle() + "英文单词浏览页面";
            // 英文词库由 teacher/typeenglishapi.ashx 按「级别 - 词表 - 单词」异步加载
        }
    }
}
