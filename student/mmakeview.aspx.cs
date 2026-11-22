using System;
using System.Text;
using System.Web;

/// <summary>
/// 学生「只读预览」薄壳页：把某件硬件模拟作品（另一名同学保存的）以只读方式打开。
/// 复用 /mmake/index.html，注入 readonly 配置，积木不可编辑、不能保存、不能连真机。
/// 只给同班同学看，且要求本环节教师已打开「允许学生互看作品」。
/// </summary>
public partial class Student_mmakeview : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            LearnSite.Common.CookieHelp.JudgeStudentCookies();
            return;
        }

        int wid, lid = 0;
        if (Request.QueryString["wid"] == null || !int.TryParse(Request.QueryString["wid"], out wid))
        {
            Response.Redirect("~/student/myinfo.aspx", false);
            return;
        }
        if (Request.QueryString["lid"] != null) { int.TryParse(Request.QueryString["lid"], out lid); }

        LearnSite.BLL.Works wbll = new LearnSite.BLL.Works();
        LearnSite.Model.Works wmodel = wbll.GetModel(wid);
        if (wmodel == null)
        {
            Response.Write("<div style='padding:40px;font:16px/1.8 sans-serif'>找不到这件作品。</div>");
            Response.End();
            return;
        }

        LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
        if (wmodel.Wgrade != cook.Sgrade || wmodel.Wclass != cook.Sclass)
        {
            Response.Write("<div style='padding:40px;font:16px/1.8 sans-serif'>这件作品不属于本班，不能查看。</div>");
            Response.End();
            return;
        }

        // 没开「学生互看」就退回列表页
        if (LearnSite.Common.MmakeTask.GetShare(wmodel.Wmid ?? 0) != 1)
        {
            Response.Redirect(ResolveUrl("~/student/mmakegallery.aspx") + "?lid=" + lid, false);
            return;
        }

        Response.Clear();
        Response.ContentType = "text/html";
        Response.ContentEncoding = Encoding.UTF8;
        Response.Charset = "utf-8";
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        Response.Cache.SetNoStore();

        string tpl;
        try
        {
            tpl = System.IO.File.ReadAllText(Server.MapPath("~/mmake/index.html"), Encoding.UTF8);
        }
        catch
        {
            Response.Write("<div style='padding:40px;font:16px/1.8 sans-serif'>找不到页面文件 <code>mmake/index.html</code>，请确认站点已部署该目录。</div>");
            Response.End();
            return;
        }

        tpl = tpl.Replace("<!--MMAKE-CFG-->", BuildConfig(wmodel, lid));
        Response.Write(tpl);
        Response.End();
    }

    private string BuildConfig(LearnSite.Model.Works wmodel, int lid)
    {
        string title = (wmodel.Wname ?? "") + " 的硬件模拟作品";
        string xml = LooksLikeXml(wmodel.Wdict) ? wmodel.Wdict : (LooksLikeXml(wmodel.Wcode) ? wmodel.Wcode : "");
        string backUrl = lid > 0
            ? ResolveUrl("~/student/mmakegallery.aspx") + "?lid=" + lid
            : ResolveUrl("~/student/myinfo.aspx");

        string userKey = "";
        try
        {
            LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
            userKey = "s" + cook.Snum + "-v" + wmodel.Wid;
        }
        catch { }

        StringBuilder sb = new StringBuilder();
        sb.Append("<base href=\"").Append(ResolveUrl("~/mmake/")).Append("\">");
        sb.Append("<script>window.__MMAKE_CFG={");
        sb.Append("mode:'view',");
        sb.Append("userKey:").Append(JsonStr(userKey)).Append(",");
        sb.Append("title:").Append(JsonStr(title)).Append(",");
        sb.Append("saveUrl:'',");
        sb.Append("backUrl:").Append(JsonStr(backUrl)).Append(",");
        sb.Append("caseTitle:'',");
        sb.Append("xml:").Append(JsonStr(xml)).Append(",");
        sb.Append("autosaveSeconds:0,");
        sb.Append("allowDevice:false,");
        sb.Append("allowAI:false,");
        sb.Append("allowExamples:false,");
        sb.Append("allowOpenFile:false,");
        sb.Append("allowSaveFile:false,");
        sb.Append("readonly:true");
        sb.Append("};</script>");
        return sb.ToString();
    }

    private bool LooksLikeXml(string s)
    {
        if (string.IsNullOrEmpty(s)) return false;
        s = s.TrimStart();
        return s.StartsWith("<") || s.IndexOf("mPythonType") >= 0;
    }

    private string JsonStr(string s)
    {
        if (s == null) s = "";
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < s.Length; i++)
        {
            char c = s[i];
            switch (c)
            {
                case '"': sb.Append("\\\""); break;
                case '\\': sb.Append("\\\\"); break;
                case '\r': break;
                case '\n': sb.Append("\\n"); break;
                case '\t': sb.Append("\\t"); break;
                case '<': sb.Append("\\u003c"); break;
                case '>': sb.Append("\\u003e"); break;
                case '&': sb.Append("\\u0026"); break;
                default:
                    if (c < 32) sb.Append(' ');
                    else sb.Append(c);
                    break;
            }
        }
        return "\"" + sb.ToString() + "\"";
    }
}
