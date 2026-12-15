using System;
using System.Text;
using System.Web;

/// <summary>
/// 学生端「新流程图」—— 薄壳页：
/// 把 /flowchart/index.html 原样输出，只在 &lt;!--FC-CFG--&gt; 处注入本课的配置
/// （是否允许代码⇄流程图、教师实例 xml、代码实例、学案正文、保存地址、返回地址）。
/// 页面不带母版，是纯 HTML，不会吃到主题样式。
/// </summary>
public partial class Student_newflowchart : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            LearnSite.Common.CookieHelp.JudgeStudentCookies();
            return;
        }
        if (Request.QueryString["lid"] == null)
        {
            Response.Write("<script>alert('缺少学案参数');history.back();</script>");
            Response.End();
            return;
        }
        LearnSite.Common.CookieHelp.KickStudent();

        string lidStr = Request.QueryString["lid"].ToString();
        int lid;
        if (!int.TryParse(lidStr, out lid))
        {
            Response.Write("<script>alert('学案参数不对');history.back();</script>");
            Response.End();
            return;
        }

        Response.Clear();
        Response.ContentType = "text/html";
        Response.ContentEncoding = Encoding.UTF8;
        Response.Charset = "utf-8";
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        Response.Cache.SetNoStore();

        string tpl = "";
        // 学案级「画板样式」：0/缺列 = 标准画板 interop，1 = 卡通式画板
        string boardFile = "~/flowchart/index.html";
        try
        {
            LearnSite.Model.ListMenu lm = new LearnSite.BLL.ListMenu().GetModel(lid);
            if (lm != null && lm.Lxid.HasValue && LearnSite.Common.FlowTask.GetStyle(lm.Lxid.Value) == 1)
            {
                boardFile = "~/flowchart/cartoon.html";
            }
        }
        catch { }
        try
        {
            tpl = System.IO.File.ReadAllText(Server.MapPath(boardFile), Encoding.UTF8);
        }
        catch
        {
            Response.Write("<div style='padding:40px;font:16px/1.8 sans-serif'>找不到画板文件 <code>" + boardFile + "</code>，请确认站点已部署该目录。</div>");
            Response.End();
            return;
        }

        tpl = tpl.Replace("<!--FC-CFG-->", BuildConfig(lid));
        Response.Write(tpl);
        Response.End();
    }

    /// <summary>拼出 window.__FC_CFG = {...}</summary>
    private string BuildConfig(int lid)
    {
        string backUrl = ResolveUrl("~/student/program.aspx") + "?lid=" + lid;
        string saveUrl = ResolveUrl("~/student/uploadgraph.ashx");
        string caseTitle = "";
        string caseHtml = "";
        string xml = "";
        string exampleXml = "";
        string mcode = "";
        string id = "";
        int genMode = LearnSite.Common.XmlHelp.GetFlowGenMode();
        bool loadLibs = false;
        string pyLibs = "";
        bool isSim = false;

        try
        {
            LearnSite.Model.Cook cook0 = new LearnSite.Model.Cook();
            isSim = cook0.Sid < 0;                     // 负数是“模拟学生”（教师预览）
        }
        catch { }

        try
        {
            LearnSite.BLL.ListMenu lbll = new LearnSite.BLL.ListMenu();
            LearnSite.Model.ListMenu lmodel = lbll.GetModel(lid);
            if (lmodel != null)
            {
                int cid = lmodel.Lcid.HasValue ? lmodel.Lcid.Value : 0;
                int mid = lmodel.Lxid.HasValue ? lmodel.Lxid.Value : 0;
                id = cid + "-" + mid + "-" + lid;

                LearnSite.Model.Mission model = new LearnSite.BLL.Mission().GetModel(mid);
                if (model != null)
                {
                    caseTitle = model.Mtitle;
                    caseHtml = HttpUtility.HtmlDecode(model.Mcontent);
                    if (!string.IsNullOrEmpty(model.Mexample))
                    {
                        try
                        {
                            exampleXml = LearnSite.Common.XmlHelp.xmlRead(model.Mexample);
                            xml = exampleXml;   // 没有学生存档时先显示教师范例
                        }
                        catch { }
                    }
                }

                // Ltype=44「Python 常用库」：库清单存在 Mission.Mback（逗号分隔），
                // 强制双向并预加载教师勾选的库；Mflowgen 不参与。
                if ((lmodel.Ltype ?? 0) == 44)
                {
                    genMode = 2;
                    loadLibs = true;
                    if (model != null) pyLibs = model.Mback;
                }

                // 学案级开关 / 代码实例（列不存在时 FlowTask 内部吞掉，等迁移跑完）
                int? flow = LearnSite.Common.FlowTask.GetFlowGen(mid);
                if (flow.HasValue)
                {
                    genMode = flow.Value;   // 0=都关 1=只流程图→代码 2=双向
                    if (genMode >= 3)       // 3=双向 + 首次运行自动加载扩展库
                    {
                        genMode = 2;
                        loadLibs = true;
                    }
                }
                mcode = LearnSite.Common.FlowTask.GetCode(mid);

                // 学生上次保存的流程图优先
                try
                {
                    LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
                    LearnSite.Model.Works wmodel = new LearnSite.BLL.Works().GetModelByStu(mid, cook.Snum);
                    if (wmodel != null)
                    {
                        if (!string.IsNullOrEmpty(wmodel.Wcode))
                            xml = HttpUtility.UrlDecode(wmodel.Wcode);

                        // 学生自己写的代码存在 Wdict 里（关掉互转时尤其重要，否则回来就丢）。
                        // 老数据 Wdict 是 mxGraph 的绘制指令（以 < 开头），跳过。
                        string wdict = wmodel.Wdict;
                        if (!string.IsNullOrEmpty(wdict))
                        {
                            wdict = HttpUtility.UrlDecode(wdict);
                            if (wdict.Length > 0 && wdict.TrimStart()[0] != '<')
                                mcode = wdict;
                        }
                    }
                }
                catch { }
            }
        }
        catch { }

        StringBuilder sb = new StringBuilder();
        sb.Append("<script>window.__FC_CFG={");
        sb.Append("genMode:").Append(genMode).Append(",");
        sb.Append("showImport:").Append(isSim ? "true" : "false").Append(",");
        sb.Append("showExport:").Append(isSim ? "true" : "false").Append(",");
        sb.Append("saveUrl:").Append(JsonStr(saveUrl + "?id=" + id)).Append(",");
        sb.Append("backUrl:").Append(JsonStr(backUrl)).Append(",");
        sb.Append("caseTitle:").Append(JsonStr(caseTitle)).Append(",");
        sb.Append("caseHtml:").Append(JsonStr(caseHtml)).Append(",");
        sb.Append("xml:").Append(JsonStr(xml)).Append(",");
        sb.Append("exampleXml:").Append(JsonStr(exampleXml)).Append(",");
        sb.Append("code:").Append(JsonStr(mcode));
        if (loadLibs)
            sb.Append(",pyPackages:").Append(BuildPyPackages(pyLibs)).Append(",pyPreload:true");
        sb.Append("};</script>");
        return sb.ToString();
    }

    /// <summary>转成 JS 字符串字面量（顺带把 &lt; &gt; &amp; 转义，防止 &lt;/script&gt; 提前闭合）</summary>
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

    /// <summary>
    /// 把 Mission.Mback 里的逗号分隔库名转成 JSON 数组。
    /// 只接受包名字符，避免把任意文本注入到页面配置；为空时回退到默认四库。
    /// </summary>
    private static string BuildPyPackages(string csv)
    {
        StringBuilder sb = new StringBuilder();
        int count = 0;
        if (!string.IsNullOrEmpty(csv))
        {
            foreach (string raw in csv.Split(','))
            {
                string n = (raw ?? "").Trim();
                if (n.Length == 0) continue;
                if (!System.Text.RegularExpressions.Regex.IsMatch(n, "^[A-Za-z0-9._-]+$")) continue;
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
