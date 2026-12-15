using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;

/// <summary>
/// 教师展播用的 Python 作品运行页（Pyodide）。
/// 供 circleshow 在 Ltype=44 活动时以 iframe 嵌入，自动加载作品的库并运行。
/// </summary>
public partial class Teacher_pyworkrun : System.Web.UI.Page
{
    protected string Titles = "";
    protected string StudentName = "";
    protected string StarterCode = "";
    protected string PackagesJson = "[]";

    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        if (!IsPostBack)
        {
            ShowWork();
        }
    }

    private void ShowWork()
    {
        int wid;
        if (!Int32.TryParse(Request.QueryString["wid"], out wid) || wid <= 0) return;

        LearnSite.Model.Works w = new LearnSite.BLL.Works().GetModel(wid);
        if (w == null) return;

        StudentName = HttpUtility.UrlDecode(w.Wname ?? "");
        StarterCode = DecodeSavedCode(w.Wcode);

        LearnSite.Model.Mission mission = new LearnSite.BLL.Mission().GetModel(w.Wmid ?? 0);
        if (mission != null)
        {
            Titles = mission.Mtitle;
            PackagesJson = BuildPackages(mission.Mback);
        }
        else
        {
            PackagesJson = BuildPackages("");
        }

        // 历史作品可能只保存了 .py 文件
        if (string.IsNullOrEmpty(StarterCode) && !string.IsNullOrEmpty(w.Wurl)
            && w.Wurl.EndsWith(".py", StringComparison.OrdinalIgnoreCase))
        {
            try
            {
                string path = Server.MapPath(w.Wurl);
                if (File.Exists(path))
                {
                    StarterCode = File.ReadAllText(path);
                }
            }
            catch { }
        }

        Page.Title = StudentName + " " + Titles;
    }

    protected static string H(string s)
    {
        return HttpUtility.HtmlEncode(s ?? "");
    }

    /// <summary>在线保存的 Wcode 是 Base64(UrlEncode(代码))，与 Skulpt 预览模板的解码方式一致</summary>
    private static string DecodeSavedCode(string wcode)
    {
        if (string.IsNullOrEmpty(wcode)) return "";
        try
        {
            string s = Encoding.Default.GetString(Convert.FromBase64String(wcode));
            return HttpUtility.UrlDecode(s);
        }
        catch
        {
            return wcode;
        }
    }

    protected static string Js(string s)
    {
        return HttpUtility.JavaScriptStringEncode(s ?? "");
    }

    /// <summary>Mission.Mback（逗号分隔库名）→ JSON 数组；为空时回退到四个主库</summary>
    private static string BuildPackages(string csv)
    {
        StringBuilder sb = new StringBuilder();
        int count = 0;
        if (!string.IsNullOrEmpty(csv))
        {
            foreach (string raw in csv.Split(','))
            {
                string n = (raw ?? "").Trim();
                if (n.Length == 0) continue;
                if (!Regex.IsMatch(n, "^[A-Za-z0-9._-]+$")) continue;
                if (count > 0) sb.Append(',');
                sb.Append('"').Append(n).Append('"');
                count++;
            }
        }
        if (count == 0)
            return "[\"numpy\",\"pandas\",\"matplotlib\",\"opencv-python\"]";
        return "[" + sb.ToString() + "]";
    }
}
