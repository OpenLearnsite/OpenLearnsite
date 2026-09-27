using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

/// <summary>
/// 数据收集表管理页：?cid=x 列出学案下的收集表，?qid=5 管理单个收集表
/// （标题/字段/开放状态、上传学生收集页与大屏模板、查看与清理提交数据、导出 CSV）。
/// 只允许收集表的创建老师操作。
/// </summary>
public partial class Teacher_qfmanage : System.Web.UI.Page
{
    private readonly LearnSite.BLL.QfTask taskBll = new LearnSite.BLL.QfTask();
    private readonly LearnSite.BLL.QfData dataBll = new LearnSite.BLL.QfData();

    private LearnSite.Model.QfTask currentTask = null;
    private int currentHid = 0;

    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        Master.Page.Title = LearnSite.Common.CookieHelp.SetMainPageTitle() + "数据收集表";
        currentHid = new LearnSite.Model.TeaCook().Hid;

        int qid = GetInt("qid");

        if (!IsPostBack)
        {
            string msg = Request.QueryString["msg"];
            if (!string.IsNullOrEmpty(msg))
                ShowFeedback(msg, false);

            if (qid > 0 && ExportIfRequested(qid))
                return;

            if (HandleGetAction())
                return;
        }

        if (qid > 0)
        {
            currentTask = taskBll.GetModel(qid);
            if (currentTask == null)
            {
                ShowFeedback("收集表不存在或已被删除。", true);
                BindListPanel();
                return;
            }
            if (!taskBll.IsOwner(qid, currentHid))
            {
                ShowFeedback("该收集表不属于当前教师账号，无法管理。", true);
                BindListPanel();
                return;
            }

            PanelEdit.Visible = true;
            if (!IsPostBack)
                BindEdit();
        }
        else
        {
            if (!IsPostBack)
                BindListPanel();
        }
    }

    #region  列表模式

    private void BindListPanel()
    {
        PanelList.Visible = true;

        int cid = GetInt("cid");
        DataSet ds = cid > 0 ? taskBll.GetListByCid(cid) : taskBll.GetListByOwner(currentHid);
        DataTable dt = ds == null ? null : ds.Tables[0];

        BtnNew.Visible = true;

        if (dt == null || dt.Rows.Count == 0)
        {
            LitList.Text = "<div class=\"qf-empty\">还没有收集表，点右上角「新建收集表」开始。</div>";
            return;
        }

        StringBuilder sb = new StringBuilder();
        sb.Append("<table class=\"qf-table\"><thead><tr>");
        sb.Append("<th>标题</th><th>qid</th><th>绑定学案</th><th>提交数</th><th>状态</th><th>操作</th>");
        sb.Append("</tr></thead><tbody>");

        foreach (DataRow row in dt.Rows)
        {
            int qid = ToInt(row["Qid"]);
            int rowCid = ToInt(row["Qcid"]);
            bool closed = ToInt(row["Qpublish"]) == 1;

            sb.Append("<tr>");
            sb.Append("<td>").Append(Html(row["Qtitle"])).Append("</td>");
            sb.Append("<td>").Append(qid).Append("</td>");
            sb.Append("<td>");
            if (rowCid > 0)
                sb.Append("<a href=\"qfmanage.aspx?cid=").Append(rowCid).Append("\" title=\"只看这个学案的收集表\">").Append(rowCid).Append("</a>");
            else
                sb.Append("未绑定");
            sb.Append("</td>");
            sb.Append("<td>").Append(dataBll.CountByQid(qid)).Append("</td>");
            sb.Append("<td>").Append(closed
                ? "<span class=\"qf-chip qf-chip--off\">已停止收集</span>"
                : "<span class=\"qf-chip\">开放收集</span>").Append("</td>");
            sb.Append("<td class=\"nowrap\">");
            sb.Append("<a href=\"qfmanage.aspx?qid=").Append(qid).Append("\">管理</a>");
            sb.Append("<a href=\"qfdash.aspx?qid=").Append(qid).Append("\" target=\"_blank\">大屏</a>");
            sb.Append("<a href=\"").Append(ResolveUrl("~/student/qf.aspx")).Append("?qid=").Append(qid).Append("\" target=\"_blank\">学生页</a>");
            if (rowCid > 0)
                sb.Append("<a href=\"courseedit.aspx?cid=").Append(rowCid).Append("\">学案</a>");
            sb.Append("<a href=\"qfmanage.aspx?delqid=").Append(qid)
              .Append("\" onclick=\"return confirm('确定删除该收集表吗？\\n学生提交的数据和上传的页面/模板都会一起删除。');\">删除</a>");
            sb.Append("</td></tr>");
        }

        sb.Append("</tbody></table>");
        LitList.Text = sb.ToString();
    }

    protected void BtnNew_Click(object sender, EventArgs e)
    {
        int cid = GetInt("cid");
        int newQid = cid > 0
            ? taskBll.CreateForCourse(cid, currentHid, "未命名收集表")
            : taskBll.CreateStandalone(currentHid, "未命名收集表");

        if (newQid > 0)
        {
            RedirectTo("已新建收集表，请填写标题并上传学生收集页。", "qid=" + newQid);
        }
        else
        {
            ShowFeedback("新建失败，请重试。", true);
            BindListPanel();
        }
    }

    #endregion  列表模式

    #region  单表模式

    private void BindEdit()
    {
        LearnSite.Model.QfTask task = currentTask;

        LitQid.Text = task.Qid.ToString();
        LitQidAttr.Text = task.Qid.ToString();
        TBtitle.Text = task.Qtitle;
        TBschema.Text = task.Qschema ?? "";
        ChkClosed.Checked = task.Qpublish == 1;
        LitClientJs.Text = Html(ResolveUrl("~/js/qf-client.js"));

        LitH5State.Text = LearnSite.Common.QfTemplateHelper.H5Exists(task.Qid)
            ? "已上传（" + Html(LearnSite.Common.QfTemplateHelper.H5SavedAt(task.Qid)) + "）"
            : "尚未上传：学生打开 <code>/student/qf.aspx?qid=" + task.Qid + "</code> 会看到提示页。";
        LitTplState.Text = LearnSite.Common.QfTemplateHelper.DashExists(task.Qid)
            ? "已上传（" + Html(LearnSite.Common.QfTemplateHelper.DashSavedAt(task.Qid)) + "）：大屏将渲染该模板。"
            : "尚未上传：大屏使用内置表格视图（可直接用 AI 生成的 HTML 作为模板）。";

        HLcsv.NavigateUrl = "qfmanage.aspx?qid=" + task.Qid + "&export=csv";
        HLdash.NavigateUrl = ResolveUrl("~/teacher/qfdash.aspx") + "?qid=" + task.Qid;
        HLstudent.NavigateUrl = ResolveUrl("~/student/qf.aspx") + "?qid=" + task.Qid;

        BindDataTable(task);
        BindAccessInfo(task);
    }

    private void BindDataTable(LearnSite.Model.QfTask task)
    {
        DataTable dt = dataBll.GetListByQid(task.Qid, 0, 0).Tables[0];
        List<KeyValuePair<string, string>> fields = LearnSite.BLL.QfData.ResolveFields(task.Qschema, dt);

        LitCount.Text = "共 <b>" + dt.Rows.Count + "</b> 条提交";

        if (dt.Rows.Count == 0)
        {
            LitData.Text = "<div class=\"qf-empty\">暂时还没有学生提交。</div>";
            return;
        }

        StringBuilder sb = new StringBuilder();
        sb.Append("<table class=\"qf-table\"><thead><tr>");
        sb.Append("<th>学号</th><th>姓名</th><th>班级</th><th>小组</th><th>提交时间</th>");
        foreach (KeyValuePair<string, string> f in fields)
            sb.Append("<th>").Append(Html(f.Value)).Append("</th>");
        sb.Append("<th>操作</th></tr></thead><tbody>");

        foreach (DataRow row in dt.Rows)
        {
            int did = ToInt(row["Did"]);
            string ddata = Str(row["Ddata"]);

            sb.Append("<tr>");
            sb.Append("<td>").Append(Html(row["Dsnum"])).Append("</td>");
            sb.Append("<td>").Append(Html(row["Dsname"])).Append("</td>");
            sb.Append("<td>").Append(ToInt(row["Dclass"])).Append("</td>");
            sb.Append("<td>").Append(ToInt(row["Dgroup"])).Append("</td>");
            sb.Append("<td class=\"nowrap\">").Append(Html(row["Dtime"])).Append("</td>");
            foreach (KeyValuePair<string, string> f in fields)
                sb.Append("<td>").Append(Html(LearnSite.BLL.QfData.PickValue(ddata, f.Key))).Append("</td>");
            sb.Append("<td class=\"nowrap\"><a href=\"qfmanage.aspx?qid=").Append(task.Qid).Append("&deldid=").Append(did)
              .Append("\" onclick=\"return confirm('确定删除这条提交吗？');\">删除</a></td>");
            sb.Append("</tr>");
        }

        sb.Append("</tbody></table>");
        LitData.Text = sb.ToString();
    }

    private void BindAccessInfo(LearnSite.Model.QfTask task)
    {
        string api = ResolveUrl("~/student/qfc.ashx") + "?qid=" + task.Qid;
        string studentPage = ResolveUrl("~/student/qf.aspx") + "?qid=" + task.Qid;
        string dashPage = ResolveUrl("~/teacher/qfdash.aspx") + "?qid=" + task.Qid;
        string clientJs = ResolveUrl("~/js/qf-client.js");

        StringBuilder sb = new StringBuilder();
        sb.Append("<table class=\"qf-table\"><tbody>");
        sb.Append("<tr><th style=\"width:150px;\">接口地址</th><td><code>").Append(Html(api)).Append("</code>（学生 POST 提交 / 老师 GET 全量，需 scope=all）</td></tr>");
        sb.Append("<tr><th>学生收集页</th><td><code>").Append(Html(studentPage)).Append("</code></td></tr>");
        sb.Append("<tr><th>汇总大屏</th><td><code>").Append(Html(dashPage)).Append("</code></td></tr>");
        sb.Append("</tbody></table>");

        sb.Append("<p class=\"qf-note\">学生收集页（H5）里加这一行，就能用 <code>QF.load()</code> 回填、<code>QF.post(data)</code> 提交：<br />");
        sb.Append("<span class=\"qf-code\">&lt;script src=\"").Append(Html(clientJs)).Append("\" data-qf=\"").Append(task.Qid).Append("\"&gt;&lt;/script&gt;</span></p>");

        sb.Append("<p class=\"qf-note\">不想引 js 也可以直接调用接口：<br />");
        sb.Append("<span class=\"qf-code\">POST ").Append(Html(api)).Append("\n");
        sb.Append("Content-Type: application/json\n");
        sb.Append("{\"action\":\"submit\",\"data\":{\"q1\":\"我的答案\"}}");
        sb.Append("</span></p>");

        sb.Append("<p class=\"qf-note\">大屏模板里读 <code>window.QF_DATA</code>：<code>{ qid, title, cid, publish, count, fields:[{key,label}], rows:[{snum,sname,grade,cls,group,time,data}] }</code>。");
        sb.Append("模板可放 <code>&lt;!--QF_DATA--&gt;</code> 标记指定注入位置，不放就插到 <code>&lt;/head&gt;</code> 前。</p>");

        LitAccess.Text = sb.ToString();
    }

    protected void BtnSave_Click(object sender, EventArgs e)
    {
        currentTask.Qtitle = (TBtitle.Text ?? "").Trim();
        if (currentTask.Qtitle.Length == 0)
            currentTask.Qtitle = "未命名收集表";
        currentTask.Qschema = TBschema.Text ?? "";
        currentTask.Qpublish = ChkClosed.Checked ? 1 : 0;

        if (taskBll.Update(currentTask))
            ShowFeedback("设置已保存。", false);
        else
            ShowFeedback("保存失败，请重试。", true);

        BindEdit();
    }

    protected void BtnUpH5_Click(object sender, EventArgs e)
    {
        string html;
        string err;
        if (!TryReadUpload(FUh5, out html, out err))
        {
            ShowFeedback(err, true);
        }
        else if (LearnSite.Common.QfTemplateHelper.SaveH5(currentTask.Qid, html))
        {
            ShowFeedback("学生收集页已保存。", false);
        }
        else
        {
            ShowFeedback("保存失败，请检查 App_Data 目录是否可写。", true);
        }

        BindEdit();
    }

    protected void BtnDelH5_Click(object sender, EventArgs e)
    {
        LearnSite.Common.QfTemplateHelper.DeleteH5(currentTask.Qid);
        ShowFeedback("学生收集页已删除。", false);
        BindEdit();
    }

    protected void BtnUpTpl_Click(object sender, EventArgs e)
    {
        string html;
        string err;
        if (!TryReadUpload(FUtpl, out html, out err))
        {
            ShowFeedback(err, true);
        }
        else if (LearnSite.Common.QfTemplateHelper.SaveDash(currentTask.Qid, html))
        {
            ShowFeedback("大屏模板已保存。", false);
        }
        else
        {
            ShowFeedback("保存失败，请检查 App_Data 目录是否可写。", true);
        }

        BindEdit();
    }

    protected void BtnDelTpl_Click(object sender, EventArgs e)
    {
        LearnSite.Common.QfTemplateHelper.DeleteDash(currentTask.Qid);
        ShowFeedback("大屏模板已删除，大屏回到内置表格视图。", false);
        BindEdit();
    }

    protected void BtnClear_Click(object sender, EventArgs e)
    {
        dataBll.ClearByQid(currentTask.Qid);
        ShowFeedback("本收集表的学生提交已清空。", false);
        BindEdit();
    }

    #endregion  单表模式

    #region  GET 动作（删除类，走链接，带 confirm）

    /// <summary>处理 delqid / deldid / delh5 / deltpl，返回 true 表示已重定向</summary>
    private bool HandleGetAction()
    {
        int delQid = GetInt("delqid");
        if (delQid > 0)
        {
            LearnSite.Model.QfTask task = taskBll.GetModel(delQid);
            if (task == null || !taskBll.IsOwner(delQid, currentHid))
            {
                ShowFeedback("无权删除该收集表。", true);
                return false;
            }

            dataBll.ClearByQid(delQid);
            LearnSite.Common.QfTemplateHelper.DeleteAll(delQid);
            taskBll.Delete(delQid);

            string query = task.Qcid > 0 ? "cid=" + task.Qcid : "";
            RedirectTo("收集表已删除。", query);
            return true;
        }

        int qid = GetInt("qid");
        if (qid <= 0)
            return false;

        LearnSite.Model.QfTask current = taskBll.GetModel(qid);
        if (current == null || !taskBll.IsOwner(qid, currentHid))
            return false;

        int delDid = GetInt("deldid");
        if (delDid > 0)
        {
            dataBll.Delete(delDid);
            RedirectTo("已删除该条提交。", "qid=" + qid);
            return true;
        }

        if ("1".Equals(Request.QueryString["delh5"]))
        {
            LearnSite.Common.QfTemplateHelper.DeleteH5(qid);
            RedirectTo("学生收集页已删除。", "qid=" + qid);
            return true;
        }

        if ("1".Equals(Request.QueryString["deltpl"]))
        {
            LearnSite.Common.QfTemplateHelper.DeleteDash(qid);
            RedirectTo("大屏模板已删除。", "qid=" + qid);
            return true;
        }

        return false;
    }

    #endregion  GET 动作

    #region  CSV 导出

    private bool ExportIfRequested(int qid)
    {
        if (!"csv".Equals(Request.QueryString["export"], StringComparison.OrdinalIgnoreCase))
            return false;

        LearnSite.Model.QfTask task = taskBll.GetModel(qid);
        if (task == null || !taskBll.IsOwner(qid, currentHid))
        {
            ShowFeedback("无权导出该收集表。", true);
            BindListPanel();
            return true;
        }

        DataTable dt = dataBll.GetListByQid(qid, 0, 0).Tables[0];
        List<KeyValuePair<string, string>> fields = LearnSite.BLL.QfData.ResolveFields(task.Qschema, dt);

        StringBuilder csv = new StringBuilder();
        csv.Append("学号,姓名,年级,班级,小组,提交时间");
        foreach (KeyValuePair<string, string> f in fields)
            csv.Append(',').Append(CsvCell(f.Value));
        csv.Append("\r\n");

        foreach (DataRow row in dt.Rows)
        {
            string ddata = Str(row["Ddata"]);
            csv.Append(CsvCell(Str(row["Dsnum"]))).Append(',')
               .Append(CsvCell(Str(row["Dsname"]))).Append(',')
               .Append(ToInt(row["Dgrade"])).Append(',')
               .Append(ToInt(row["Dclass"])).Append(',')
               .Append(ToInt(row["Dgroup"])).Append(',')
               .Append(CsvCell(Str(row["Dtime"])));
            foreach (KeyValuePair<string, string> f in fields)
                csv.Append(',').Append(CsvCell(LearnSite.BLL.QfData.PickValue(ddata, f.Key)));
            csv.Append("\r\n");
        }

        Response.Clear();
        Response.ContentType = "text/csv";
        Response.ContentEncoding = Encoding.UTF8;
        Response.Charset = "utf-8";
        Response.AddHeader("Content-Disposition", "attachment; filename=qf_" + qid + ".csv");
        Response.Write("\uFEFF" + csv.ToString());
        Response.End();
        return true;
    }

    private static string CsvCell(string value)
    {
        string text = value ?? "";
        if (text.IndexOf('"') >= 0)
            text = text.Replace("\"", "\"\"");
        if (text.IndexOf(',') >= 0 || text.IndexOf('"') >= 0 || text.IndexOf('\n') >= 0 || text.IndexOf('\r') >= 0)
            text = "\"" + text + "\"";
        return text;
    }

    #endregion  CSV 导出

    #region  小工具

    private bool TryReadUpload(FileUpload upload, out string html, out string err)
    {
        html = "";
        err = "";

        if (upload == null || !upload.HasFile)
        {
            err = "请先选择要上传的 HTML 文件。";
            return false;
        }
        if (!LearnSite.Common.QfTemplateHelper.IsAllowedHtmlName(upload.FileName))
        {
            err = "只允许上传 .html / .htm 文件。";
            return false;
        }
        if (upload.PostedFile != null && upload.PostedFile.ContentLength > LearnSite.Common.QfTemplateHelper.MaxHtmlBytes)
        {
            err = "文件超过 2MB 上限。";
            return false;
        }

        try
        {
            using (StreamReader reader = new StreamReader(upload.FileContent, Encoding.UTF8))
            {
                html = reader.ReadToEnd();
            }
        }
        catch (Exception ex)
        {
            err = "读取文件失败：" + ex.Message;
            return false;
        }

        if (string.IsNullOrEmpty(html))
        {
            err = "文件内容为空。";
            return false;
        }
        return true;
    }

    private void ShowFeedback(string message, bool isError)
    {
        LitFeedback.Text = "<div class=\"qf-msg " + (isError ? "qf-msg--error" : "qf-msg--info") + "\">"
            + Html(message) + "</div>";
    }

    private void RedirectTo(string message, string query)
    {
        string url = "qfmanage.aspx";
        if (!string.IsNullOrEmpty(query))
            url += "?" + query + "&";
        else
            url += "?";
        url += "msg=" + HttpUtility.UrlEncode(message ?? "");

        Response.Redirect(url, false);
        Context.ApplicationInstance.CompleteRequest();
    }

    private int GetInt(string name)
    {
        int parsed;
        return int.TryParse(Request.QueryString[name], out parsed) ? parsed : 0;
    }

    private static int ToInt(object value)
    {
        if (value == null)
            return 0;
        int parsed;
        return int.TryParse(value.ToString(), out parsed) ? parsed : 0;
    }

    private static string Str(object value)
    {
        return value == null ? "" : value.ToString();
    }

    private static string Html(object value)
    {
        return HttpUtility.HtmlEncode(value == null ? "" : value.ToString());
    }

    #endregion  小工具
}