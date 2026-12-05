using System;
using System.IO;
using System.Text;
using System.Web;

/// <summary>
/// 教师端流程图预览：当作品的缩略图文件缺失时，从 Works.Wcode 里的流程图 XML 直接渲染。
/// 复用 flowchart/index.html 与 flowchart/cartoon.html，只在 &lt;!--FC-CFG--&gt; 处注入只读配置。
/// </summary>
public partial class Teacher_flowview : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();

        int wid;
        if (!Int32.TryParse(Request.QueryString["wid"], out wid))
        {
            WriteMsg("缺少作品编号");
            return;
        }

        LearnSite.Model.Works w = new LearnSite.BLL.Works().GetModel(wid);
        if (w == null)
        {
            WriteMsg("作品不存在");
            return;
        }

        string xml = "";
        if (!string.IsNullOrEmpty(w.Wcode))
        {
            xml = HttpUtility.UrlDecode(w.Wcode);
        }
        if (string.IsNullOrEmpty(xml) && !string.IsNullOrEmpty(w.Wurl) &&
            w.Wurl.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
        {
            try { xml = File.ReadAllText(Server.MapPath(w.Wurl), Encoding.UTF8); }
            catch { }
        }
        if (string.IsNullOrEmpty(xml))
        {
            WriteMsg("该作品没有可预览的流程图数据");
            return;
        }

        // 卡通式画板存档为 <fcModel>，标准画板为 mxGraph
        string board = xml.IndexOf("fcModel", StringComparison.Ordinal) >= 0 ? "cartoon.html" : "index.html";
        string tpl;
        try
        {
            tpl = File.ReadAllText(Server.MapPath("~/flowchart/" + board), Encoding.UTF8);
        }
        catch
        {
            WriteMsg("找不到画板文件 /flowchart/" + board);
            return;
        }

        // 新流程图（index.html，与学生 newflowchart 同款）默认显示完整界面：图形库 + 画布 + Python 代码
        bool isFull = Request.QueryString["full"] == "1" || board == "index.html";
        string code = "";
        if (isFull && !string.IsNullOrEmpty(w.Wdict))
        {
            string d = HttpUtility.UrlDecode(w.Wdict);
            // 老数据的 Wdict 是绘图指令（以 < 开头），不是学生代码
            if (d.Length > 0 && d.TrimStart()[0] != '<') code = d;
        }

        string cfg = "<script>window.__FC_CFG={genMode:" + (isFull ? 2 : 0) + ",showImport:false,showExport:false," +
            "saveUrl:'',backUrl:'',caseTitle:'',caseHtml:'',xml:" + Js(xml) + ",code:" + Js(code) + "};</script>";
        // 只保留画布：隐藏学生操作界面里的工具栏、图形库、代码区和运行面板
        string viewCss = isFull ? "" : "<style id='fc-view-only'>" +
            ".topbar,.sidebar,.code-panel,.format-bar,.run-panel,.zoom-controls,.empty-hint,.ask-mask,.eval-mask{display:none!important;}" +
            "html,body{overflow:hidden!important;background:#fff!important;}" +
            ".app{height:100vh!important;}" +
            ".main{display:block!important;height:100vh!important;padding:0!important;margin:0!important;}" +
            ".canvas-wrap{width:100%!important;height:100vh!important;margin:0!important;border:0!important;border-radius:0!important;}" +
            "</style>";
        // 窄屏下收窄两侧面板，保证中间的流程图画布不被挤成 0 宽
        string fullCss = isFull ? "<style id='fc-full-layout'>" +
            "@media (max-width:1100px){.sidebar{width:150px!important;}" +
            ".code-panel{width:38%!important;min-width:240px!important;}" +
            ".canvas-wrap{min-width:140px!important;}}" +
            "</style>" : "";
        tpl = tpl.Replace("<!--FC-CFG-->", cfg + viewCss + fullCss);
        // 页面从 /teacher/ 输出，用 base 让画板的相对资源仍指向 /flowchart/
        tpl = tpl.Replace("<head>", "<head>\r\n<base href=\"" + ResolveUrl("~/flowchart/") + "\" />");
        // 布局稳定后再适应画布，避免 iframe 首次加载时按旧尺寸缩放导致图形被裁切
        string fitScript = "<script>(function(){function f(){try{var b=document.getElementById('zoomFit');if(b)b.click();}catch(e){}}" +
            "window.addEventListener('load',function(){setTimeout(f,50);setTimeout(f,400);setTimeout(f,1200);});" +
            "window.addEventListener('resize',function(){setTimeout(f,200);});})();</script>";
        tpl = tpl.Replace("</body>", fitScript + "</body>");

        Response.ContentType = "text/html";
        Response.ContentEncoding = Encoding.UTF8;
        Response.Write(tpl);
        Response.End();
    }

    private void WriteMsg(string message)
    {
        Response.ContentType = "text/html";
        Response.ContentEncoding = Encoding.UTF8;
        Response.Write("<div style='padding:40px;font:16px/1.8 sans-serif;color:#475569'>" + message + "</div>");
        Response.End();
    }

    /// <summary>转成 JS 字符串字面量，避免 &lt;/script&gt; 提前闭合。</summary>
    private string Js(string s)
    {
        if (s == null) s = "";
        StringBuilder sb = new StringBuilder("\"");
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
        sb.Append("\"");
        return sb.ToString();
    }
}
