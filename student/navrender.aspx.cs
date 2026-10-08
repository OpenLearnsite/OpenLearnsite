using System;
using System.IO;
using System.Web;
using System.Web.UI;

public partial class Student_navrender : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        // 仅学生登录后可访问，用于学生端导航同步取回最新导航片段
        if (!LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            LearnSite.Common.CookieHelp.JudgeStudentCookies();
        }
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        Response.Cache.SetNoStore();
    }

    /// <summary>
    /// 只把母版渲染结果中的 &lt;nav id="scm-lessonav"&gt;…&lt;/nav&gt; 片段写回响应，
    /// 避免把整页 HTML（含母版内联样式/脚本）都传给轮询方。
    /// </summary>
    protected override void Render(HtmlTextWriter writer)
    {
        string fullHtml;
        using (StringWriter sw = new StringWriter())
        {
            using (HtmlTextWriter hw = new HtmlTextWriter(sw))
            {
                base.Render(hw);
            }
            fullHtml = sw.ToString();
        }
        writer.Write(ExtractLessonNav(fullHtml));
    }

    /// <summary>
    /// 从完整页面 HTML 中截取学案导航条片段（含 &lt;nav&gt; 外壳，客户端按其 innerHTML 替换）。
    /// </summary>
    private static string ExtractLessonNav(string html)
    {
        const string marker = "id=\"scm-lessonav\"";
        int idIndex = html.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
        if (idIndex < 0)
        {
            return "";
        }
        // 向前回退到最近的 <nav 起始标签
        int navStart = html.LastIndexOf("<nav", idIndex, StringComparison.OrdinalIgnoreCase);
        if (navStart < 0)
        {
            navStart = idIndex;
        }
        int navEnd = html.IndexOf("</nav>", idIndex, StringComparison.OrdinalIgnoreCase);
        if (navEnd < 0)
        {
            return "";
        }
        navEnd += "</nav>".Length;
        return html.Substring(navStart, navEnd - navStart);
    }
}