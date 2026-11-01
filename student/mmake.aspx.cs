using System;
using System.Text;
using System.Web;

/// <summary>
/// 学生端「硬件模拟」薄壳页：
/// 把 /mmake/index.html 原样输出，只在 &lt;!--MMAKE-CFG--&gt; 处注入本课配置
/// （保存地址、返回地址、学案说明、已有工程 xml、自动保存间隔等）。
/// 页面不带母版，是纯 HTML，不会吃到主题样式。
/// </summary>
public partial class Student_mmake : System.Web.UI.Page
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

        int lid;
        if (!int.TryParse(Request.QueryString["lid"], out lid))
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

        tpl = tpl.Replace("<!--MMAKE-CFG-->", BuildConfig(lid));
        Response.Write(tpl);
        Response.End();
    }

    /// <summary>拼出 &lt;base&gt; + window.__MMAKE_CFG = {...}</summary>
    private string BuildConfig(int lid)
    {
        string backUrl = ResolveUrl("~/student/program.aspx") + "?lid=" + lid;
        string saveUrl = ResolveUrl("~/student/uploadmmake.ashx");
        string caseTitle = "";
        string caseHtml = "";
        string xml = "";
        string exampleXml = "";
        string exampleName = "";
        string id = "";
        string galleryUrl = "";
        string xfyunJson = "";
        string userKey = "";
        bool isTeacherPreview = false;

        try
        {
            LearnSite.Model.Cook cook0 = new LearnSite.Model.Cook();
            isTeacherPreview = cook0.Sid < 0;
            // 浏览器缓存按「身份 + 学案」隔离，换账号登录不再看到上一位同学的作品
            userKey = (isTeacherPreview ? "t" : "s") + cook0.Snum + "-" + lid;
        }
        catch { }

        try
        {
            LearnSite.Model.ListMenu lmodel = new LearnSite.BLL.ListMenu().GetModel(lid);
            if (lmodel != null && lmodel.Lcid.HasValue && lmodel.Lxid.HasValue)
            {
                int cid = lmodel.Lcid.Value;
                int mid = lmodel.Lxid.Value;
                id = cid + "-" + mid + "-" + lid;

                LearnSite.Model.Mission model = new LearnSite.BLL.Mission().GetModel(mid);
                if (model != null)
                {
                    caseTitle = model.Mtitle;
                    caseHtml = HttpUtility.HtmlDecode(model.Mcontent);

                    // 教师上传的示例工程：xmlRead 顺带剥掉 mxml 里的 meta 注释，
                    // 学生可从顶部「示例」菜单一键打开
                    if (!string.IsNullOrEmpty(model.Mexample))
                    {
                        try
                        {
                            exampleXml = LearnSite.Common.XmlHelp.xmlRead(model.Mexample);
                            exampleName = LearnSite.Common.WordProcess.getshortfname(model.Mexample);
                        }
                        catch { }
                    }
                }

                // 讯飞 AI 凭据按「授课教师账号」取：课程 → Chid → Teacher.Txfyun
                // 学生端不填 Key，服务端注入后前端直接使用（迁移未跑时为空，AI 退回模拟）
                try
                {
                    LearnSite.Model.Courses cmodel = new LearnSite.BLL.Courses().GetModel(cid);
                    if (cmodel != null && cmodel.Chid.HasValue && cmodel.Chid.Value > 0)
                    {
                        xfyunJson = LearnSite.Common.XfyunTask.Get(cmodel.Chid.Value);
                    }
                }
                catch { }

                // 学生端暂不放出「同学作品」入口（galleryUrl 保持为空，host-bridge 不创建按钮）

                try
                {
                    LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
                    LearnSite.Model.Works wmodel = new LearnSite.BLL.Works().GetModelByStu(mid, cook.Snum);
                    if (wmodel != null)
                    {
                        string dict = wmodel.Wdict;
                        string code = wmodel.Wcode;
                        if (LooksLikeXml(dict)) xml = dict;
                        else if (LooksLikeXml(code)) xml = code;
                    }
                }
                catch { }
            }
        }
        catch { }

        StringBuilder sb = new StringBuilder();
        sb.Append("<base href=\"").Append(ResolveUrl("~/mmake/")).Append("\">");
        sb.Append("<script>window.__MMAKE_CFG={");
        sb.Append("mode:'student',");
        sb.Append("title:").Append(JsonStr(caseTitle)).Append(",");
        sb.Append("saveUrl:").Append(JsonStr(saveUrl + "?id=" + id)).Append(",");
        sb.Append("backUrl:").Append(JsonStr(backUrl)).Append(",");
        sb.Append("caseTitle:").Append(JsonStr(caseTitle)).Append(",");
        sb.Append("caseHtml:").Append(JsonStr(caseHtml)).Append(",");
        sb.Append("xml:").Append(JsonStr(xml)).Append(",");
        sb.Append("exampleXml:").Append(JsonStr(exampleXml)).Append(",");
        sb.Append("exampleName:").Append(JsonStr(exampleName)).Append(",");
        sb.Append("galleryUrl:").Append(JsonStr(galleryUrl)).Append(",");
        sb.Append("userKey:").Append(JsonStr(userKey)).Append(",");
        sb.Append("autosaveSeconds:60,");
        sb.Append("xfyun:").Append(JsonStr(xfyunJson)).Append(",");
        sb.Append("allowDevice:true,");
        // 能力总开关：有教师凭据时 AI 积木可直接调用真实接口；
        // 学生不显示「⚙ AI 设置」（凭据由服务端注入，学生不该也不能改）
        sb.Append("allowAI:true,");
        sb.Append("allowAIConfig:false,");
        // 学生端不显示「示例」与「教材」两个入口（教师上传的示例也不注入）
        sb.Append("allowExamples:false,");
        sb.Append("allowOpenFile:true,");
        sb.Append("allowSaveFile:true,");
        sb.Append("readonly:false,");
        sb.Append("isTeacherPreview:").Append(isTeacherPreview ? "true" : "false");
        sb.Append("};</script>");
        return sb.ToString();
    }

    /// <summary>Wdict / Wcode 里是否是一份 Blockly 工程（而不是纯 Python 代码）</summary>
    private bool LooksLikeXml(string s)
    {
        if (string.IsNullOrEmpty(s)) return false;
        s = s.TrimStart();
        return s.StartsWith("<") || s.IndexOf("mPythonType") >= 0;
    }

    /// <summary>转成 JS 字符串字面量（顺带转义 &lt; &gt; &amp;，防止 &lt;/script&gt; 提前闭合）</summary>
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
