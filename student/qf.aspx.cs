using System;
using System.Text;
using System.Web;
using Newtonsoft.Json;

/// <summary>
/// 学生数据收集页：把老师上传的单文件 H5（App_Data/qfh5/{qid}/index.html）经鉴权后流式输出，
/// 并注入 window.QF_ID / window.QF_API / window.QF_ME，H5 不必写死收集表 id。
/// </summary>
public partial class Student_qf : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        // 学生登录校验；老师也允许打开（预览自己上传的收集页）
        bool isStudent = LearnSite.Common.CookieHelp.IsStudentLogin();
        bool isTeacher = LearnSite.Common.CookieHelp.IsTeacherLogin();
        if (!isStudent && !isTeacher)
        {
            LearnSite.Common.CookieHelp.JudgeStudentCookies();
            return;
        }
        if (isStudent)
            LearnSite.Common.CookieHelp.KickStudent();

        int qid = ParsePositiveInt(Request.QueryString["qid"]);
        if (qid <= 0 || !LearnSite.Common.QfTemplateHelper.H5Exists(qid))
        {
            OutputNotice(isTeacher, "老师还没有为这个收集表上传学生收集页（H5）。");
            return;
        }

        string html = LearnSite.Common.QfTemplateHelper.ReadH5(qid);
        if (string.IsNullOrEmpty(html))
        {
            OutputNotice(isTeacher, "收集页文件读取失败，请重新上传。");
            return;
        }

        html = LearnSite.Common.QfTemplateHelper.InjectScript(html, BuildInjectScript(qid, isStudent));

        Response.Clear();
        Response.ContentType = "text/html";
        Response.ContentEncoding = Encoding.UTF8;
        Response.Charset = "utf-8";
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        Response.Write(html);
        Response.End();
    }

    /// <summary>
    /// 注入脚本：qf-client.js 会读取这三个全局量，所以 H5 里不写死 qid 也能提交/回填。
    /// 老师预览时不注入 QF_ME（避免误以为自己是学生）。
    /// </summary>
    private string BuildInjectScript(int qid, bool isStudent)
    {
        string api = ResolveUrl("~/student/qfc.ashx");
        string me = "null";
        if (isStudent)
        {
            LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
            me = JsonConvert.SerializeObject(new
            {
                sid = cook.Sid,
                snum = Server.UrlDecode(cook.Snum ?? ""),
                sname = Server.UrlDecode(cook.Sname ?? ""),
                grade = cook.Sgrade,
                cls = cook.Sclass,
                group = cook.Sgroup
            });
        }

        StringBuilder sb = new StringBuilder();
        sb.Append("<script>window.QF_ID=");
        sb.Append(qid);
        sb.Append(";window.QF_API=");
        sb.Append(JsonConvert.SerializeObject(api));
        sb.Append(";window.QF_ME=");
        sb.Append(me);
        sb.Append(";</script>");
        return sb.ToString();
    }

    private void OutputNotice(bool isTeacher, string message)
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("<!DOCTYPE html><html><head><meta charset=\"utf-8\" />");
        sb.Append("<meta name=\"viewport\" content=\"width=device-width,initial-scale=1\" />");
        sb.Append("<title>数据收集</title></head>");
        sb.Append("<body style=\"margin:0;font-family:-apple-system,'Microsoft YaHei',sans-serif;background:#f8fafc;\">");
        sb.Append("<div style=\"max-width:520px;margin:12vh auto;padding:28px;background:#fff;border:1px solid #e2e8f0;border-radius:12px;text-align:center;\">");
        sb.Append("<div style=\"font-size:40px;line-height:1;margin-bottom:14px;\">&#128203;</div>");
        sb.Append("<div style=\"font-size:17px;color:#0f172a;margin-bottom:8px;\">数据收集表暂不可用</div>");
        sb.Append("<div style=\"font-size:14px;color:#64748b;line-height:1.7;\">");
        sb.Append(HttpUtility.HtmlEncode(message ?? ""));
        sb.Append("</div>");
        if (isTeacher)
        {
            sb.Append("<div style=\"font-size:13px;color:#94a3b8;margin-top:14px;\">请在「收集表管理」里上传学生收集页，或检查收集表 id 是否正确。</div>");
        }
        sb.Append("</div></body></html>");

        Response.Clear();
        Response.ContentType = "text/html";
        Response.ContentEncoding = Encoding.UTF8;
        Response.Charset = "utf-8";
        Response.Write(sb.ToString());
        Response.End();
    }

    private static int ParsePositiveInt(string value)
    {
        int parsed;
        return int.TryParse(value, out parsed) && parsed > 0 ? parsed : 0;
    }
}