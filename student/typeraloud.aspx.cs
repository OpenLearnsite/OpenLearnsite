using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

/// <summary>
/// 打字宝典「入门」—— 挂学生母版，TypeAloud 内容直出（不用 iframe）。
/// 读 student/typeraloud/index.html，取出 body 内部 HTML（剥掉原 script），
/// 由页面在母版里显式引入 CSS/JS，并注入学生身份。
/// </summary>
public partial class Student_typeraloud : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            LearnSite.Common.CookieHelp.JudgeStudentCookies();
            return;
        }
        LearnSite.Common.CookieHelp.KickStudent();

        LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
        if (!cook.IsExist())
        {
            Response.Redirect("~/index.aspx", true);
            return;
        }

        string path = Server.MapPath("~/student/typeraloud/index.html");
        if (!File.Exists(path))
        {
            LitBody.Text = "<div style=\"padding:20px;color:#b91c1c\">入门课程文件缺失，请联系管理员。</div>";
            return;
        }

        string html = File.ReadAllText(path, Encoding.UTF8);
        LitBody.Text = ExtractBody(html);

        // 课程配置在服务端一次注入，前端零请求、零闪烁；内置 curriculum-data.js 保持零改动。
        int activeLessons = 240;
        string courseJson = BuildCourseJson(out activeLessons);
        string levelJson = BuildLevelsJson();

        LitConfig.Text = "<script>window.LS_STUDENT=" + BuildStudentJson(cook)
            + ";window.LS_ASHX='" + ResolveUrl("~/student/typeraloud.ashx") + "';"
            + "window.LS_COURSE=" + courseJson + ";"
            + "window.LS_LEVELS=" + levelJson + ";"
            + "window.LS_ACTIVE_LESSONS=" + activeLessons + ";</script>";

        if (!IsPostBack)
        {
            Master.Page.Title = LearnSite.Common.CookieHelp.SetMainPageTitle() + "打字入门";
        }
    }

    /// <summary>取出 body 内部 HTML，并剥掉原页面的 script（脚本由母版页显式引入）</summary>
    private string ExtractBody(string html)
    {
        int s = html.IndexOf("<body", StringComparison.OrdinalIgnoreCase);
        int sEnd = (s >= 0) ? html.IndexOf(">", s) : -1;
        int e = html.LastIndexOf("</body>", StringComparison.OrdinalIgnoreCase);

        string body;
        if (s >= 0 && sEnd > 0 && e > sEnd)
        {
            body = html.Substring(sEnd + 1, e - sEnd - 1);
        }
        else
        {
            body = html;
        }

        body = Regex.Replace(body, "<script[\\s\\S]*?</script>", "", RegexOptions.IgnoreCase);
        return body;
    }

    /// <summary>
    /// 课程覆盖配置 → JS 数组。只含与内置 240 课不同的部分（停用/改标题/改词表/新增），
    /// 前端 app.js 用它原地合并进 LEVELS。查库失败一律返回空数组，退化成原版课程。
    /// </summary>
    private string BuildCourseJson(out int activeLessons)
    {
        activeLessons = 240;
        StringBuilder sb = new StringBuilder();
        sb.Append("[");
        try
        {
            LearnSite.BLL.TypeAloud bll = new LearnSite.BLL.TypeAloud();
            System.Data.DataTable dt = bll.GetLessonConfigs();
            activeLessons = bll.GetActiveLessonCount();

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                System.Data.DataRow r = dt.Rows[i];
                if (i > 0) sb.Append(",");
                sb.Append("{");
                sb.Append("\"level\":" + ToInt(r["Llevel"]) + ",");
                sb.Append("\"lesson\":" + ToInt(r["Llesson"]) + ",");
                sb.Append("\"title\":\"" + JsEscape(ToStr(r["Ltitle"])) + "\",");
                sb.Append("\"words\":\"" + JsEscape(ToStr(r["Lwords"])) + "\",");
                sb.Append("\"status\":" + ToInt(r["Lstatus"]) + ",");
                sb.Append("\"custom\":" + ToInt(r["Lcustom"]));
                sb.Append("}");
            }
        }
        catch
        {
            sb.Length = 0;
            sb.Append("[");
            activeLessons = 240;
        }
        sb.Append("]");
        return sb.ToString();
    }

    /// <summary>
    /// 自定义级别定义（内置 1~10 级不存库，只有教师新增的第 11 级起才在这里）。
    /// 查库失败一律返回空数组，退化成原版课程。
    /// </summary>
    private string BuildLevelsJson()
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("[");
        try
        {
            LearnSite.BLL.TypeAloud bll = new LearnSite.BLL.TypeAloud();
            System.Data.DataTable dt = bll.GetLevelConfigs();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                System.Data.DataRow r = dt.Rows[i];
                if (i > 0) sb.Append(",");
                sb.Append("{");
                sb.Append("\"level\":" + ToInt(r["Llevel"]) + ",");
                sb.Append("\"title\":\"" + JsEscape(ToStr(r["Ltitle"])) + "\"");
                sb.Append("}");
            }
        }
        catch
        {
            sb.Length = 0;
            sb.Append("[");
        }
        sb.Append("]");
        return sb.ToString();
    }

    private static int ToInt(object v)
    {
        if (v == null || v == DBNull.Value) return 0;
        int r;
        return int.TryParse(v.ToString(), out r) ? r : 0;
    }

    private static string ToStr(object v)
    {
        return (v == null || v == DBNull.Value) ? "" : v.ToString();
    }

    /// <summary>把学生身份拼成 JS 字面量。字段来自加密 Cookie，前端只读不写。</summary>
    private string BuildStudentJson(LearnSite.Model.Cook cook)
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("{");
        sb.Append("\"sid\":" + cook.Sid + ",");
        sb.Append("\"snum\":\"" + JsEscape(Decode(cook.Snum)) + "\",");
        sb.Append("\"sname\":\"" + JsEscape(Decode(cook.Sname)) + "\",");
        sb.Append("\"grade\":" + cook.Sgrade + ",");
        sb.Append("\"class\":" + cook.Sclass + ",");
        sb.Append("\"term\":" + cook.ThisTerm);
        sb.Append("}");
        return sb.ToString();
    }

    private string Decode(string s)
    {
        if (string.IsNullOrEmpty(s)) return "";
        try
        {
            return Server.UrlDecode(s);
        }
        catch
        {
            return s;
        }
    }

    /// <summary>转义为可安全嵌入 &lt;script&gt; 的字符串（含尖括号转义，防 XSS）</summary>
    private string JsEscape(string s)
    {
        if (string.IsNullOrEmpty(s)) return "";
        StringBuilder sb = new StringBuilder(s.Length + 8);
        for (int i = 0; i < s.Length; i++)
        {
            char c = s[i];
            switch (c)
            {
                case '\\': sb.Append("\\\\"); break;
                case '"': sb.Append("\\\""); break;
                case '\r': break;
                case '\n': break;
                case '\t': sb.Append("\\t"); break;
                case '<': sb.Append("\\u003c"); break;
                case '>': sb.Append("\\u003e"); break;
                case '&': sb.Append("\\u0026"); break;
                default: sb.Append(c); break;
            }
        }
        return sb.ToString();
    }
}
