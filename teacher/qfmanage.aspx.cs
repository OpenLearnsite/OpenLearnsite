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
    private readonly LearnSite.BLL.Courses courseBll = new LearnSite.BLL.Courses();

    /// <summary>收集表在学案导航表 ListMenu 里的类型编码（Lxid 存 qid）</summary>
    private const int QfLtype = 40;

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
        sb.Append("<th>标题</th><th>qid</th><th>绑定学案</th><th>提交数</th><th>批阅数</th><th>状态</th><th>计入评价</th><th>操作</th>");
        sb.Append("</tr></thead><tbody>");

        foreach (DataRow row in dt.Rows)
        {
            int qid = ToInt(row["Qid"]);
            int rowCid = ToInt(row["Qcid"]);
            bool closed = ToInt(row["Qpublish"]) == 1;
            bool asWork = ToBitValue(row["Qaswork"]) == 1;
            int qfull = ToInt(row["Qfull"]);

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
            sb.Append("<td>").Append(dataBll.CountScoredByQid(qid)).Append("</td>");
            bool collab = ToBitValue(row["Qcollab"]) == 1;
            bool allowEdit = ToBitValue(row["Qallowedit"]) == 1;
            sb.Append("<td>").Append(closed
                ? "<span class=\"qf-chip qf-chip--off\">已停止收集</span>"
                : "<span class=\"qf-chip\">开放收集</span>")
                .Append(collab ? " <span class=\"qf-chip\" title=\"同组学生共同编辑填空框并共享一份提交\">小组协作</span>" : "")
                .Append(collab && allowEdit ? " <span class=\"qf-chip\" title=\"小组协作时允许其他组员修改或删除自己先添加的内容\">允许他人编辑</span>" : "")
                .Append("</td>");
            // 计入评价：勾了但没填满分 = 白勾（不参与计分），所以单独标成"缺满分"提醒老师
            sb.Append("<td>");
            if (!asWork)
                sb.Append("<span style=\"color:#94a3b8;\">不计入</span>");
            else if (qfull <= 0)
                sb.Append("<a href=\"qfmanage.aspx?qid=").Append(qid).Append("\" style=\"color:#dc2626;\">缺满分</a>");
            else
                sb.Append("<span class=\"qf-chip\">算作品 ").Append(qfull).Append(" 分</span>");
            sb.Append("</td>");
            sb.Append("<td class=\"nowrap\">");
            sb.Append("<a href=\"qfmanage.aspx?qid=").Append(qid).Append("\">管理</a>");
            sb.Append("<a href=\"qfdash.aspx?qid=").Append(qid).Append("\" target=\"_blank\">大屏</a>");
            sb.Append("<a href=\"").Append(ResolveUrl("~/student/qf.aspx")).Append("?qid=").Append(qid).Append("\" target=\"_blank\">学生页</a>");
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
            ShowFeedback("要在学案编辑中添加收集表", true);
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
        ChkAsWork.Checked = task.Qaswork == 1;
        ChkCollab.Checked = task.Qcollab == 1;
        ChkAllowEdit.Checked = task.Qallowedit == 1;
        PnlAllowEdit.Style["display"] = task.Qcollab == 1 ? "" : "none";
        TBfull.Text = task.Qfull > 0 ? task.Qfull.ToString() : "";
        BindFullHint(task.Qid);
        BindCourseSelect(task.Qcid);
        ChkInMenu.Checked = FindMenu(task.Qid) != null;
        LitClientJs.Text = Html(ResolveUrl("~/js/qf-client.js"));

        if (LearnSite.Common.QfTemplateHelper.H5Exists(task.Qid, task.Qcid))
        {
            string h5Path = LearnSite.Common.QfTemplateHelper.H5RelativePath(task.Qid, task.Qcid);
            LitH5State.Text = "已上传（" + Html(LearnSite.Common.QfTemplateHelper.H5SavedAt(task.Qid, task.Qcid)) + "）"
                + "<br/>位置：" + Html(h5Path);
        }
        else
        {
            LitH5State.Text = "尚未上传：学生打开 <code>/student/qf.aspx?qid=" + task.Qid + "</code> 会看到提示页。";
        }

        if (LearnSite.Common.QfTemplateHelper.DashExists(task.Qid, task.Qcid))
        {
            string tplPath = LearnSite.Common.QfTemplateHelper.DashRelativePath(task.Qid, task.Qcid);
            LitTplState.Text = "已上传（" + Html(LearnSite.Common.QfTemplateHelper.DashSavedAt(task.Qid, task.Qcid)) + "）：大屏将渲染该模板。"
                + "<br/>位置：" + Html(tplPath);
        }
        else
        {
            LitTplState.Text = "尚未上传：大屏使用内置表格视图（可直接用 AI 生成的 HTML 作为模板）。";
        }

        BindRecentSubmits(task.Qid);
        BindAccessInfo(task);
    }

    /// <summary>
    /// 满分提示：给老师一个"建议满分"。
    /// 支架提交的 JSON 里只有得分、没有满分，所以满分只能手工填；这里拿"该表已解析出的最高得分"
    /// 作参考（假设全班最高分就是满分）。⚠️ 全班都没做全对时这个建议会偏低 ⇒ 页面上必须写"请核对"。
    /// </summary>
    private void BindFullHint(int qid)
    {
        int suggest = dataBll.MaxScoreByQid(qid);
        if (suggest > 0)
            LitFullHint.Text = "<span style=\"font-size:13px;color:#94a3b8;\">该表已解析出的最高得分 "
                + suggest + "（按全班最高分推算，请核对）</span>";
        else
            LitFullHint.Text = "<span style=\"font-size:13px;color:#94a3b8;\">该表还没有可解析的得分</span>";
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

        LitAccess.Text = sb.ToString();
    }

    protected void BtnSave_Click(object sender, EventArgs e)
    {
        currentTask.Qtitle = (TBtitle.Text ?? "").Trim();
        if (currentTask.Qtitle.Length == 0)
            currentTask.Qtitle = "未命名收集表";
        currentTask.Qschema = TBschema.Text ?? "";
        currentTask.Qpublish = ChkClosed.Checked ? 1 : 0;

        // 「计入评价」开关 + 标准满分。两者缺一不可：勾了但没满分 ⇒ 这张表不参与计分
        // （宁可不算，也不能拿一个错误的满分把全班分数算歪）。
        currentTask.Qaswork = ChkAsWork.Checked ? 1 : 0;
        currentTask.Qcollab = ChkCollab.Checked ? 1 : 0;
        // 「允许他人编辑」只在小组协作开启时生效；未开启协作时强制记为 0
        currentTask.Qallowedit = (ChkCollab.Checked && ChkAllowEdit.Checked) ? 1 : 0;
        int oldFull = currentTask.Qfull;   // Page_Load 里刚 GetModel 出来的旧值
        int newFull;
        if (!int.TryParse((TBfull.Text ?? "").Trim(), out newFull))
            newFull = 0;
        if (newFull < 0)
            newFull = 0;
        if (newFull > 100000)
            newFull = 100000;
        currentTask.Qfull = newFull;

        int targetCid = ToInt(DDLcourse.SelectedValue);
        if (ChkInMenu.Checked && targetCid <= 0)
        {
            ShowFeedback("要添加到学案导航，请先在上方选择学案。", true);
            BindEdit();
            return;
        }

        currentTask.Qcid = targetCid;

        if (taskBll.Update(currentTask))
        {
            SyncMenu(currentTask.Qid, currentTask.Qtitle, targetCid, ChkInMenu.Checked, ChkClosed.Checked);

            // 满分第一次填上（或改了）⇒ 把该表还没记满分的历史提交补齐；
            // 已经有 Dfull 的行不动 —— 保证「改满分不追改历史成绩」，新提交各自记快照。
            int filled = 0;
            if (newFull > 0 && newFull != oldFull)
                filled = dataBll.FillFullByQid(currentTask.Qid, newFull);

            if (currentTask.Qaswork == 1 && newFull <= 0)
            {
                ShowFeedback("设置已保存。⚠️ 已勾选「计入课堂评价」，但满分没填 ⇒ 本表暂时不参与计分，填上满分后才生效。", true);
            }
            else if (currentTask.Qaswork == 1)
            {
                ShowFeedback("设置已保存：本表将按「一件作品」计入课堂评价，满分 " + newFull + " 分"
                    + (filled > 0 ? "，已为 " + filled + " 条历史提交补齐满分。" : "。"), false);
            }
            else
            {
                ShowFeedback(ChkInMenu.Checked
                    ? "设置已保存，该收集表已加入所选学案的「导航栏目」。"
                    : "设置已保存。", false);
            }
        }
        else
        {
            ShowFeedback("保存失败，请重试。", true);
        }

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
            ShowFeedback("保存失败，请检查 App_Data 目录是否可写。", true);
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
            ShowFeedback("保存失败，请检查 App_Data 目录是否可写。", true);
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

    #region  学案导航联动（ListMenu, Ltype=40, Lxid=qid）

    /// <summary>绑定学案下拉：列出当前老师的学案，并选中已绑定的学案</summary>
    private void BindCourseSelect(int selectedCid)
    {
        DDLcourse.Items.Clear();
        DDLcourse.Items.Add(new ListItem("（不绑定学案）", "0"));

        DataSet ds = courseBll.GetList("Chid=" + currentHid + " order by Cid desc");
        DataTable dt = ds == null ? null : ds.Tables[0];
        if (dt != null)
        {
            foreach (DataRow row in dt.Rows)
            {
                int cid = ToInt(row["Cid"]);
                if (cid > 0)
                    DDLcourse.Items.Add(new ListItem("[" + cid + "] " + Str(row["Ctitle"]), cid.ToString()));
            }
        }

        if (selectedCid <= 0)
            return;

        // 已绑定的学案可能不在当前老师的列表里（例如导入的学案），补一条以免保存时被清空
        ListItem item = DDLcourse.Items.FindByValue(selectedCid.ToString());
        if (item == null)
        {
            LearnSite.Model.Courses course = courseBll.GetModel(selectedCid);
            item = new ListItem("[" + selectedCid + "] " + (course == null ? "" : Str(course.Ctitle)), selectedCid.ToString());
            DDLcourse.Items.Add(item);
        }
        item.Selected = true;
    }

    /// <summary>取该收集表在导航表里的行，没有返回 null</summary>
    private LearnSite.Model.ListMenu FindMenu(int qid)
    {
        if (qid <= 0)
            return null;

        LearnSite.BLL.ListMenu lbll = new LearnSite.BLL.ListMenu();
        DataSet ds = lbll.GetList("Ltype=" + QfLtype + " and Lxid=" + qid);
        DataTable dt = ds == null ? null : ds.Tables[0];
        if (dt == null || dt.Rows.Count == 0)
            return null;

        return lbll.GetModel(ToInt(dt.Rows[0]["Lid"]));
    }

    /// <summary>移除该收集表的导航行（删除收集表、取消勾选时调用）</summary>
    private void RemoveMenu(int qid)
    {
        LearnSite.Model.ListMenu menu = FindMenu(qid);
        if (menu != null)
            new LearnSite.BLL.ListMenu().Delete(menu.Lid);
    }

    /// <summary>
    /// 按勾选状态同步导航栏目行：新增、改标题/发布状态、换学案、移除。
    /// Lshow 跟随「停止收集」，避免学生看到已关闭的收集入口。
    /// </summary>
    private void SyncMenu(int qid, string title, int targetCid, bool inMenu, bool closed)
    {
        LearnSite.BLL.ListMenu lbll = new LearnSite.BLL.ListMenu();
        LearnSite.Model.ListMenu existing = FindMenu(qid);

        if (!inMenu || targetCid <= 0)
        {
            if (existing != null)
                lbll.Delete(existing.Lid);
            return;
        }

        if (existing != null && existing.Lcid == targetCid)
        {
            existing.Ltitle = title;
            existing.Ltype = QfLtype;
            existing.Lshow = !closed;
            // 只更新 Lshow/Ltitle/Ltype，不会联动 Mission 表
            lbll.UpdateMenuMission(existing);
            return;
        }

        if (existing != null)
            lbll.Delete(existing.Lid);

        LearnSite.Model.ListMenu model = new LearnSite.Model.ListMenu();
        model.Lcid = targetCid;
        model.Lsort = lbll.GetMaxLsort(targetCid) + 1;
        model.Ltype = QfLtype;
        model.Lxid = qid;
        model.Lshow = !closed;
        model.Ltitle = title;
        lbll.Add(model);
    }

    #endregion  学案导航联动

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
            LearnSite.Common.QfTemplateHelper.DeleteAll(delQid, task.Qcid);
            taskBll.Delete(delQid);
            RemoveMenu(delQid);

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
            err = "文件超过 10MB 上限。";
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

    /// <summary>
    /// 读 bit 列（Qaswork），返回 0/1。
    /// ⚠️ 不能直接用上面的 ToInt：bit 列从 DataRow 里取出来是装箱的 System.Boolean，
    ///    ToString() 得到 "True"，int.TryParse 失败会**静默返回 0** ——
    ///    表现就是"老师明明勾了、保存了，列表里还是显示不计入"。
    ///    也不能只判 == "1"：那样 "True" 也匹配不上，恒为 false。
    ///    正解是两种写法都认（全库 150+ 处都是这么写的）。
    /// </summary>
    private static int ToBitValue(object value)
    {
        if (value == null || value == DBNull.Value)
            return 0;
        string s = value.ToString().Trim();
        if (s.Length == 0)
            return 0;
        if (s == "1" || s.Equals("true", StringComparison.OrdinalIgnoreCase))
            return 1;
        int parsed;
        return int.TryParse(s, out parsed) && parsed == 1 ? 1 : 0;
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
