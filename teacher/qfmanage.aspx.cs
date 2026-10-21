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
/// （标题/字段/开放状态、上传学生收集页与大屏模板）。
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

            if (HandleGetAction())
                return;

            InitFilter();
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
            // 年级/学期下拉是 AutoPostBack 的，切换后要重新列表（服务端控件自带 ViewState，取当前选中值即可）
            if (!IsPostBack || IsFilterPostback())
                BindListPanel();
        }
    }

    #region  列表模式

    /// <summary>首次进入；年级沿用该教师上次选过的（与「学案」页面同一份 Session 约定），默认学期取后台当前学期</summary>
    private void InitFilter()
    {
        LearnSite.BLL.Room room = new LearnSite.BLL.Room();
        DDLgrade.DataSource = room.GetAllCourseGrade();
        DDLgrade.DataTextField = "Rgrade";
        DDLgrade.DataValueField = "Rgrade";
        DDLgrade.DataBind();

        // 年级沿用该教师上次选过的（与 teacher/course.aspx 用同一个 Session 键，两个页面保持一致）
        string hidKey = new LearnSite.Model.TeaCook().Hid + "grade";
        if (Session[hidKey] != null)
        {
            ListItem item = DDLgrade.Items.FindByValue(Session[hidKey].ToString());
            if (item != null)
                DDLgrade.SelectedValue = item.Value;
        }

        string term = LearnSite.Common.XmlHelp.GetTerm();
        ListItem termItem = DDLterm.Items.FindByValue(term);
        if (termItem != null)
            DDLterm.SelectedValue = termItem.Value;
    }

    /// <summary>本次回发是不是在切换年级/学期下拉</summary>
    private bool IsFilterPostback()
    {
        string target = Request.Form["__EVENTTARGET"];
        return target == DDLgrade.UniqueID || target == DDLterm.UniqueID;
    }

    protected void DDLgrade_SelectedIndexChanged(object sender, EventArgs e)
    {
        Session[new LearnSite.Model.TeaCook().Hid + "grade"] = DDLgrade.SelectedValue;
    }

    protected void DDLterm_SelectedIndexChanged(object sender, EventArgs e)
    {
        // 学期只影响筛选，不改后台默认学期设置（与「学案」页面的说明一致）
    }

    private void BindListPanel()
    {
        PanelList.Visible = true;

        int cid = GetInt("cid");
        FilterRow.Visible = cid <= 0;

        DataSet ds;
        if (cid > 0)
            ds = taskBll.GetListByCid(cid);
        else
            ds = taskBll.GetListByGradeTerm(currentHid, ToInt(DDLgrade.SelectedValue), ToInt(DDLterm.SelectedValue));

        DataTable dt = ds == null ? null : ds.Tables[0];

        BtnNew.Visible = true;

        if (dt == null || dt.Rows.Count == 0)
        {
            LitList.Text = "<div class=\"qf-empty\">该年级/学期下的学案还没有收集表，点右上角「新建收集表」开始。</div>";
            return;
        }

        bool hasCourse = dt.Columns.Contains("Ctitle");

        StringBuilder sb = new StringBuilder();
        sb.Append("<table class=\"qf-table\"><thead><tr>");
        sb.Append("<th>标题</th><th>qid</th><th>绑定学案</th><th>提交数</th><th>批阅数</th><th>状态</th><th>操作</th>");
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
            {
                string ctitle = hasCourse && row["Ctitle"] != DBNull.Value ? row["Ctitle"].ToString() : "";
                sb.Append("<a href=\"qfmanage.aspx?cid=").Append(rowCid).Append("\" title=\"只看这个学案的收集表\">")
                  .Append(string.IsNullOrEmpty(ctitle) ? rowCid.ToString() : Html(ctitle)).Append("</a>");
                if (hasCourse)
                    sb.Append("<span class=\"qf-term\">").Append(CourseGradeTerm(row)).Append("</span>");
            }
            else
                sb.Append("未绑定");
            sb.Append("</td>");
            sb.Append("<td>").Append(dataBll.CountByQid(qid)).Append("</td>");
            sb.Append("<td>").Append(dataBll.CountScoredByQid(qid)).Append("</td>");
            sb.Append("<td>").Append(closed
                ? "<span class=\"qf-chip qf-chip--off\">已停止收集</span>"
                : "<span class=\"qf-chip\">开放收集</span>").Append("</td>");
            sb.Append("<td class=\"nowrap\">");
            sb.Append("<a href=\"qfmanage.aspx?qid=").Append(qid).Append("\">管理</a>");
            sb.Append("<a href=\"qfdash.aspx?qid=").Append(qid).Append("\" target=\"_blank\">大屏</a>");
            sb.Append("<a href=\"").Append(ResolveUrl("~/student/qf.aspx")).Append("?qid=").Append(qid).Append("\" target=\"_blank\">学生页</a>");
            // 批阅：进详细收集页逐个看学生填的内容并打数据分
            sb.Append("<a href=\"qfdetail.aspx?qid=").Append(qid).Append("\" target=\"_blank\">批阅</a>");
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
            ShowFeedback("新建失败，请到相应的学案内的数据收集表中去新建", true);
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

        LitH5State.Text = LearnSite.Common.QfTemplateHelper.H5Exists(task.Qid, task.Qcid)
            ? "已上传（" + Html(LearnSite.Common.QfTemplateHelper.H5SavedAt(task.Qid, task.Qcid)) + "）"
            : "尚未上传：学生打开 <code>/student/qf.aspx?qid=" + task.Qid + "</code> 会看到提示页。";
        LitTplState.Text = LearnSite.Common.QfTemplateHelper.DashExists(task.Qid, task.Qcid)
            ? "已上传（" + Html(LearnSite.Common.QfTemplateHelper.DashSavedAt(task.Qid, task.Qcid)) + "）：大屏将渲染该模板。"
            : "尚未上传：大屏使用内置表格视图（可直接用 AI 生成的 HTML 作为模板）。";

        LitClientJs.Text = Html(ResolveUrl("~/js/qf-client.js"));

        BindAccessInfo(task);
        BindRecentSubmits(task.Qid);
    }

    /// <summary>展示该收集表最新提交的 3 条记录：序号 / json内容 / 时间</summary>
    private void BindRecentSubmits(int qid)
    {
        DataSet ds = dataBll.GetLatestByQid(qid, 3);
        DataTable dt = ds == null ? null : ds.Tables[0];

        if (dt == null || dt.Rows.Count == 0)
        {
            LitRecentSubmits.Text = "<div class=\"qf-empty\">还没有学生提交记录。</div>";
            return;
        }

        StringBuilder sb = new StringBuilder();
        sb.Append("<table class=\"qf-table\"><thead><tr>");
        sb.Append("<th style=\"width:60px;\">序号</th><th>json内容</th><th style=\"width:170px;\">时间</th>");
        sb.Append("</tr></thead><tbody>");

        int index = 1;
        foreach (DataRow row in dt.Rows)
        {
            string ddata = row["Ddata"] == null ? "" : row["Ddata"].ToString();
            string time = row["Dtime"] == DBNull.Value
                ? ""
                : Convert.ToDateTime(row["Dtime"]).ToString("yyyy-MM-dd HH:mm:ss");

            sb.Append("<tr>");
            sb.Append("<td>").Append(index).Append("</td>");
            sb.Append("<td><span class=\"qf-json\">").Append(Html(ddata)).Append("</span></td>");
            sb.Append("<td>").Append(Html(time)).Append("</td>");
            sb.Append("</tr>");
            index++;
        }

        sb.Append("</tbody></table>");
        LitRecentSubmits.Text = sb.ToString();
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

        sb.Append("<p class=\"qf-note\"><span class=\"qf-red\">学生收集页生成提示词如下（同时上传交互式网页）：创建完页面后，不要写死提交地址：引入 <code>&lt;script src=\"/js/qf-client.js\"&gt;&lt;/script&gt;</code>，提交调用 <code>QF.post(表单数据对象)</code>，打开时 <code>QF.load(function(e,r){ 用 r &amp;&amp; r.mine &amp;&amp; r.mine.data 回填表单 })</code>，学生信息用 <code>window.QF_ME</code>（含 sname/snum/grade/cls/group，不要让学生自己填姓名学号）。</span></p>");

        sb.Append("<p class=\"qf-note\"><span class=\"qf-red\">大屏模板页面生成提示词如下（同时上传交互式网页）：单独做一个数据看板，大屏模板里读 <code>window.QF_DATA</code>：<code>{ qid, title, cid, publish, count, fields:[{key,label}], rows:[{snum,sname,grade,cls,group,time,data}] }</code>。");
        sb.Append("模板可放 <code>&lt;!--QF_DATA--&gt;</code> 标记指定注入位置，不放就插到 <code>&lt;/head&gt;</code> 前。</span></p>");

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
        else if (LearnSite.Common.QfTemplateHelper.SaveH5(currentTask.Qid, currentTask.Qcid, html))
        {
            ShowFeedback("学生收集页已保存。", false);
        }
        else
        {
            ShowFeedback("保存失败，请检查学案空间 store 目录（未绑定学案时为 App_Data）是否可写。", true);
        }

        BindEdit();
    }

    protected void BtnDelH5_Click(object sender, EventArgs e)
    {
        LearnSite.Common.QfTemplateHelper.DeleteH5(currentTask.Qid, currentTask.Qcid);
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
        else if (LearnSite.Common.QfTemplateHelper.SaveDash(currentTask.Qid, currentTask.Qcid, html))
        {
            ShowFeedback("大屏模板已保存。", false);
        }
        else
        {
            ShowFeedback("保存失败，请检查学案空间 store 目录（未绑定学案时为 App_Data）是否可写。", true);
        }

        BindEdit();
    }

    protected void BtnDelTpl_Click(object sender, EventArgs e)
    {
        LearnSite.Common.QfTemplateHelper.DeleteDash(currentTask.Qid, currentTask.Qcid);
        ShowFeedback("大屏模板已删除，大屏回到内置表格视图。", false);
        BindEdit();
    }

    #endregion  单表模式

    #region  GET 动作（删除类，走链接，带 confirm）

    /// <summary>处理 delqid / delh5 / deltpl，返回 true 表示已重定向</summary>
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
            LearnSite.Common.QfTemplateHelper.DeleteAll(delQid, task.Qcid);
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

        if ("1".Equals(Request.QueryString["delh5"]))
        {
            LearnSite.Common.QfTemplateHelper.DeleteH5(qid, current.Qcid);
            RedirectTo("学生收集页已删除。", "qid=" + qid);
            return true;
        }

        if ("1".Equals(Request.QueryString["deltpl"]))
        {
            LearnSite.Common.QfTemplateHelper.DeleteDash(qid, current.Qcid);
            RedirectTo("大屏模板已删除。", "qid=" + qid);
            return true;
        }

        return false;
    }

    #endregion  GET 动作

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

    /// <summary>收集表所属学案的「3年级·第一学期」；学案没填年级/学期时返回空串</summary>
    private static string CourseGradeTerm(DataRow row)
    {
        string text = "";
        if (row["Cobj"] != DBNull.Value)
            text += ToInt(row["Cobj"]) + "年级";
        if (row["Cterm"] != DBNull.Value)
        {
            if (text.Length > 0)
                text += "·";
            text += ToInt(row["Cterm"]) == 2 ? "第二学期" : "第一学期";
        }
        return text;
    }

    private static int ToInt(object value)
    {
        if (value == null)
            return 0;
        int parsed;
        return int.TryParse(value.ToString(), out parsed) ? parsed : 0;
    }

    private static string Html(object value)
    {
        return HttpUtility.HtmlEncode(value == null ? "" : value.ToString());
    }

    #endregion  小工具
}