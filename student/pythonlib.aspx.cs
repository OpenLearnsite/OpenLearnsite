using System;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;

/// <summary>
/// 学生端「Python 常用库」在线编程页。
/// 布局与 student/python.aspx 一致，运行时换成 Pyodide（真实 CPython / WASM），
/// 并按活动里保存的库（Mission.Mback）自动预加载。
/// </summary>
public partial class Student_pythonlib : System.Web.UI.Page
{
    protected string Id = "";
    protected string Titles = "";
    protected string Mcontents = "";
    protected string SaveUrl = "";
    protected string BackUrl = "";
    protected string StarterCode = "";
    protected string PackagesJson = "[]";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            if (Request.QueryString["lid"] != null)
            {
                LearnSite.Common.CookieHelp.KickStudent();
                if (!IsPostBack)
                {
                    ShowMission();
                }
            }
            else
            {
                Response.Redirect("~/student/myinfo.aspx", false);
            }
        }
        else
        {
            LearnSite.Common.CookieHelp.JudgeStudentCookies();
        }
    }

    private void ShowMission()
    {
        int lid;
        if (!Int32.TryParse(Request.QueryString["lid"], out lid) || lid <= 0)
        {
            Response.Redirect("~/student/myinfo.aspx", false);
            return;
        }

        LearnSite.BLL.ListMenu lbll = new LearnSite.BLL.ListMenu();
        LearnSite.Model.ListMenu lmodel = lbll.GetModel(lid);
        if (lmodel == null)
        {
            Response.Redirect("~/student/myinfo.aspx", false);
            return;
        }

        int mid = lmodel.Lxid ?? 0;
        string cid = (lmodel.Lcid ?? 0).ToString();
        Id = cid + "-" + mid + "-" + lid;
        SaveUrl = "uploadpython.ashx?id=" + Id;
        BackUrl = "program.aspx?lid=" + lid;

        LearnSite.BLL.Mission mn = new LearnSite.BLL.Mission();
        LearnSite.Model.Mission model = mn.GetModel(mid);
        if (model == null) return;

        Titles = model.Mtitle;
        Mcontents = HttpUtility.HtmlDecode(model.Mcontent ?? "");
        StarterCode = LearnSite.Common.FlowTask.GetCode(mid) ?? "";
        PackagesJson = BuildPackages(model.Mback);

        LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
        string snum = cook.Snum;

        // 学生已保存过作品且在同一台机器，优先恢复上次的代码
        try
        {
            LearnSite.BLL.Works wbll = new LearnSite.BLL.Works();
            LearnSite.Model.Works wmodel = wbll.GetModelByStu(mid, snum);
            if (wmodel != null && wmodel.Wip == cook.LoginIp && !string.IsNullOrEmpty(wmodel.Wcode))
            {
                StarterCode = DecodeSavedCode(wmodel.Wcode);
            }
        }
        catch { }

        Page.Title = HttpUtility.UrlDecode(cook.Sname) + " " + snum + " " + model.Mtitle;
    }

    /// <summary>输出到 JS 字符串字面量</summary>
    protected static string Js(string s)
    {
        return HttpUtility.JavaScriptStringEncode(s ?? "");
    }

    /// <summary>在线保存的 Wcode 是 Base64(UrlEncode(代码))，与 Skulpt 预览的解码方式一致</summary>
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
