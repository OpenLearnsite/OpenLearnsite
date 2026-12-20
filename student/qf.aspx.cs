using System;
using System.Text;
using System.Web;
using Newtonsoft.Json;

/// <summary>
/// 学生数据收集页：把老师上传的单文件 H5（绑定学案时在 ~/store/{学案id}/qf{收集表id}.html，
/// 未绑定时在 App_Data/qfh5/{qid}/index.html）经鉴权后流式输出，
/// 并注入 window.QF_ID / window.QF_API / window.QF_ME，H5 不必写死收集表 id。
/// 老师带 ?sid= 打开时按该学生身份注入（教师端「详细收集页」只读回显用）。
/// </summary>
public partial class Student_qf : System.Web.UI.Page
{
    /// <summary>
    /// 教师批阅预览时屏蔽本机存储。收集页模板通常把整份表单草稿存在 localStorage 里，
    /// 键名由模板固定、不区分学生，而回填又是「合并」进这份草稿，所以不屏蔽的话，
    /// 切到下一个学生会看到上一个学生留下的内容。预览是只读的，直接让它不读写即可。
    /// </summary>
    private const string PreviewStorageShim =
        "(function(){try{var f={getItem:function(){return null;},setItem:function(){},removeItem:function(){},"
        + "clear:function(){},key:function(){return null;},length:0};"
        + "Object.defineProperty(window,'localStorage',{value:f,writable:true,configurable:true});}catch(e){}})();";

    /// <summary>
    /// 学生端本机存储隔离：收集页模板通常把表单草稿存在 localStorage/sessionStorage 里，
    /// 键名由模板固定、不区分学生，同一浏览器换一个学生登录就会读到上一个学生的草稿。
    /// 这里把读写键自动加上「qf{收集表id}_{学生id}:」前缀，各学生草稿互不可见，
    /// 同时保留本学生刷新页面后的草稿能力（教师预览仍用 PreviewStorageShim 全屏蔽）。
    /// 与 PreviewStorageShim 一样在注入块最前面执行，早于模板自己的脚本。
    /// </summary>
    private static string BuildStudentStorageShim(int qid, int sid)
    {
        const string shim =
            "(function(){try{var p='QF_PREFIX';"
            + "function wrap(s){if(!s){return s;}if(s.__qfRaw){s=s.__qfRaw;}"
            + "function keys(){var a=[];for(var i=0;i<s.length;i++){var k=s.key(i);if(k&&k.indexOf(p)===0){a.push(k);}}return a;}"
            + "return{getItem:function(k){return s.getItem(p+k);},"
            + "setItem:function(k,v){s.setItem(p+k,v);},"
            + "removeItem:function(k){s.removeItem(p+k);},"
            + "clear:function(){var a=keys();for(var i=0;i<a.length;i++){s.removeItem(a[i]);}},"
            + "key:function(i){var a=keys();return i>=0&&i<a.length?a[i].substring(p.length):null;},"
            + "get length(){return keys().length;},__qfRaw:s};}"
            + "Object.defineProperty(window,'localStorage',{value:wrap(window.localStorage),writable:true,configurable:true});"
            + "Object.defineProperty(window,'sessionStorage',{value:wrap(window.sessionStorage),writable:true,configurable:true});"
            + "}catch(e){}})();";
        return shim.Replace("QF_PREFIX", "qf" + qid + "_" + sid + ":");
    }

    /// <summary>已被老师批阅（打过数据分）时收集页上的提示文案</summary>
    private const string GradedMessage = "此文件已被老师批阅，无法重新提交。";

    /// <summary>当前收集表（供注入脚本判断小组协作开关）</summary>
    private LearnSite.Model.QfTask currentTask = null;

    /// <summary>
    /// 已批阅时在收集页底部压一条细提示（可关闭，关闭后本会话不再出现）。
    /// 收集页模板千差万别，用固定定位最稳妥；放底部是为了不遮挡模板自己的顶部导航与标题。
    /// 不依赖模板结构、也不依赖模板是否引入 qf-client.js（注入脚本在 &lt;head&gt; 里，此时还没有 body，故等 DOM 就绪）。
    /// </summary>
    private const string GradedTipScript =
        "(function(){var K='qfGradedTipClosed';function show(){try{"
        + "if(sessionStorage.getItem(K)==='1'){return;}"
        + "var d=document.createElement('div');d.id='qfGradedTip';"
        + "d.style.cssText='position:fixed;left:0;right:0;bottom:0;z-index:2147483647;"
        + "padding:8px 40px 8px 16px;background:#fef2f2;color:#dc2626;border-top:1px solid #fecaca;"
        + "text-align:center;font:600 13px/1.6 \"Microsoft YaHei\",-apple-system,sans-serif;';"
        + "d.textContent=window.QF_GRADED_MSG;"
        + "var b=document.createElement('button');b.type='button';b.textContent='\\u00d7';b.title='关闭提示';"
        + "b.style.cssText='position:absolute;right:8px;top:50%;transform:translateY(-50%);border:0;"
        + "background:transparent;color:inherit;font-size:18px;line-height:1;cursor:pointer;padding:4px 8px;';"
        + "b.onclick=function(){try{sessionStorage.setItem(K,'1');}catch(e){}"
        + "if(d.parentNode){d.parentNode.removeChild(d);}document.body.style.paddingBottom='';};"
        + "d.appendChild(b);"
        + "document.body.style.paddingBottom='38px';"
        + "document.body.insertBefore(d,document.body.firstChild);"
        + "}catch(e){}}"
        + "if(document.body){show();}else if(document.addEventListener){document.addEventListener('DOMContentLoaded',show);}})();";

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
        // 收集页模板位置取决于是否绑定学案（绑定时在 ~/store/{学案id}/ 下）
        int qcid = 0;
        if (qid > 0)
        {
            LearnSite.Model.QfTask qfTask = new LearnSite.BLL.QfTask().GetModel(qid);
            currentTask = qfTask;
            if (qfTask != null)
                qcid = qfTask.Qcid;
        }

        if (qid <= 0 || !LearnSite.Common.QfTemplateHelper.H5Exists(qid, qcid))
        {
            OutputNotice(isTeacher, "老师还没有为这个收集表上传学生收集页（H5）。");
            return;
        }

        // 同一浏览器里同时存在教师和学生 cookie 时：显式带 sid 且当前教师是该收集表创建者，
        // 说明是教师端「详细收集页」在预览上方选中的学生——必须按教师预览注入，
        // 否则会误用学生 cookie 的身份（QF_ME 变成同浏览器登录的那个学生，而不是选中的学生）。
        bool teacherPreview = isTeacher
            && ParsePositiveInt(Request.QueryString["sid"]) > 0
            && new LearnSite.BLL.QfTask().IsOwner(qid, new LearnSite.Model.TeaCook().Hid);

        string html = LearnSite.Common.QfTemplateHelper.ReadH5(qid, qcid);
        if (string.IsNullOrEmpty(html))
        {
            OutputNotice(isTeacher, "收集页文件读取失败，请重新上传。");
            return;
        }

        html = LearnSite.Common.QfTemplateHelper.InjectScript(html, BuildInjectScript(qid, isStudent && !teacherPreview));

        Response.Clear();
        Response.ContentType = "text/html";
        Response.ContentEncoding = Encoding.UTF8;
        Response.Charset = "utf-8";
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        Response.Write(html);
        Response.End();
    }

    /// <summary>
    /// 注入脚本：qf-client.js 会读取这几个全局量，所以 H5 里不写死 qid 也能提交/回填。
    /// 老师预览时不注入 QF_ME（避免误以为自己是学生）；
    /// 老师带 ?sid= 打开时注入该学生身份与 QF_SID，用于「详细收集页」回显某个学生的提交。
    /// </summary>
    private string BuildInjectScript(int qid, bool isStudent)
    {
        string api = ResolveUrl("~/student/qfc.ashx");
        string me = "null";
        int previewSid = 0;
        int studentSid = 0;
        int collabGroup = 0;
        bool collabOn = false;
        bool graded = false;

        if (isStudent)
        {
            LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
            studentSid = cook.Sid;
            collabOn = currentTask != null && currentTask.Qcollab == 1;
            if (collabOn)
                collabGroup = cook.Sgroup;
            me = JsonConvert.SerializeObject(new
            {
                sid = cook.Sid,
                snum = Server.UrlDecode(cook.Snum ?? ""),
                sname = Server.UrlDecode(cook.Sname ?? ""),
                grade = cook.Sgrade,
                cls = cook.Sclass,
                group = cook.Sgroup
            });

            // 老师已批阅（Dscore>=0）时锁定：页面顶提示，前端与服务端都不再接受提交
            // 小组协作时按整组判断（任一成员被打分即整组锁定）
            if (collabOn && cook.Sgroup > 0)
            {
                graded = LearnSite.Common.QfCollabStore.IsGroupGraded(qid, cook.Sgrade, cook.Sclass, cook.Sgroup);
            }
            else
            {
                LearnSite.Model.QfData mine = new LearnSite.BLL.QfData().GetModelByQidSid(qid, cook.Sid);
                graded = mine != null && mine.Dscore >= 0;
            }
        }
        else
        {
            int sid = ParsePositiveInt(Request.QueryString["sid"]);
            if (sid > 0)
            {
                // 只允许收集表的创建老师查看，且该学生确实提交过
                int hid = new LearnSite.Model.TeaCook().Hid;
                if (new LearnSite.BLL.QfTask().IsOwner(qid, hid))
                {
                    LearnSite.Model.QfData submission = new LearnSite.BLL.QfData().GetModelByQidSid(qid, sid);
                    if (submission != null)
                    {
                        previewSid = submission.Dsid;
                        me = JsonConvert.SerializeObject(new
                        {
                            sid = submission.Dsid,
                            snum = submission.Dsnum ?? "",
                            sname = submission.Dsname ?? "",
                            grade = submission.Dgrade,
                            cls = submission.Dclass,
                            group = submission.Dgroup
                        });
                    }
                }
            }
        }

        StringBuilder sb = new StringBuilder();
        sb.Append("<script>");
        // 教师批阅预览时屏蔽本机存储，必须早于模板自己的脚本执行
        if (previewSid > 0)
            sb.Append(PreviewStorageShim);
        // 学生本人打开时给本机存储加「收集表+学生」前缀：同浏览器换学生登录后，
        // 模板固定键名的草稿互不可见，避免回填合并进上一个学生留下的内容
        else if (studentSid > 0)
            sb.Append(BuildStudentStorageShim(qid, studentSid));
        sb.Append("window.QF_ID=");
        sb.Append(qid);
        sb.Append(";window.QF_API=");
        // 教师预览某个学生时把 sid 挂到接口地址上：模板自己用 QF_API 拼 URL 也会带上 sid，
        // 否则它们拼出的 qfc.ashx?qid=x 没有 sid，服务端认不出要看哪个学生，回填会拿不到数据。
        sb.Append(JsonConvert.SerializeObject(previewSid > 0 ? api + "?sid=" + previewSid : api));
        sb.Append(";window.QF_ME=");
        sb.Append(me);
        sb.Append(";window.QF_SID=");
        sb.Append(previewSid);
        sb.Append(";window.QF_GRADED=");
        sb.Append(graded ? "true" : "false");
        sb.Append(";window.QF_GRADED_MSG=");
        sb.Append(JsonConvert.SerializeObject(GradedMessage));
        sb.Append(";window.QF_COLLAB=");
        sb.Append(collabOn ? "true" : "false");
        sb.Append(";window.QF_COLLAB_GROUP=");
        sb.Append(collabGroup);
        sb.Append(";");
        if (graded)
            sb.Append(GradedTipScript);
        sb.Append("</script>");
        // 小组协作层：开启小组协作时加载（未分组学生由脚本内部回退个人模式）
        if (collabOn)
        {
            sb.Append("<script src=\"");
            sb.Append(HttpUtility.HtmlAttributeEncode(ResolveUrl("~/js/qf-collab.js")));
            sb.Append("\"></script>");
        }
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