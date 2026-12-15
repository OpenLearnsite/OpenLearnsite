using System;
using System.Web;

/// <summary>
/// 学生端「我的资料」整页版：左侧标签、右侧 iframe 加载 profile/*.aspx 分项页面
/// </summary>
public partial class Student_myprofile : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            LearnSite.Common.CookieHelp.JudgeStudentCookies();
        }
    }
}
