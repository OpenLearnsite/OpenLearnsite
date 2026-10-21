using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

/// <summary>
/// 教师端 · 学生自评查看（环节维度）
///
/// 数据链路：
///   GaugeTask        —— 哪个环节开了自评、用的哪套条目（Tself / TselfGid / TselfItems）
///   GaugeFeedback    —— 学生提交的自评（Frole=0，Flid=环节，Fnum=学号，Fselect="序号:档位"，Fscore=合计）
///   Students         —— 当前年级班级的名单（用来算"应交人数"和"未填名单"）
///
/// 条目顺序与档位口径**统一走 LearnSite.Common.GaugeItems**，
/// 与学生端卡片（student/controls/GaugePanel.ascx.cs）是同一份实现 ——
/// 否则 Fselect 里的「序号」在两端会指向不同的条目。
///
/// 支持从别处带参进来：?lid= 直接定位环节；?cid= 定位该学案的第一个自评环节；
/// ?grade= / ?class= 预选班级。
/// </summary>
public partial class Teacher_gaugeshow : System.Web.UI.Page
{
    /// <summary>环节下拉的值 → 学案 Cid，用于 ?cid= 定位</summary>
    private readonly Dictionary<string, int> _lidToCid = new Dictionary<string, int>();

    /// <summary>一次渲染所需的全部数据</summary>
    private class GaugeContext
    {
        public int Lid;
        public string Title = string.Empty;
        public List<string> Items = new List<string>();
        public DataTable Roster;                                  // Snum / Sname
        public Dictionary<string, GaugeRecord> Records = new Dictionary<string, GaugeRecord>();
    }

    /// <summary>一个学生在一个环节的自评记录</summary>
    private class GaugeRecord
    {
        public int Fid;                                           // GaugeFeedback 主键 —— 撤销时按它精确删
        public int Score;
        public DateTime Date = DateTime.MinValue;
        public Dictionary<int, int> Picked = new Dictionary<int, int>();
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        if (!IsPostBack)
        {
            Master.Page.Title = LearnSite.Common.CookieHelp.SetMainPageTitle() + "学生自评查看";
            BindGrade();
            BindLid();
            ApplyQueryString();
            ApplyCurrentClass();
            ShowData();
        }
    }

    // ───────────────────────────── 下拉框绑定 ─────────────────────────────

    private void BindGrade()
    {
        DDLgrade.Items.Clear();
        try
        {
            // GetGrade 内部已按"我教的班级"过滤，老师没配任教班级时会退回全部年级
            DDLgrade.DataSource = new LearnSite.BLL.Room().GetGrade(TeacherHid());
            DDLgrade.DataTextField = "Rgrade";
            DDLgrade.DataValueField = "Rgrade";
            DDLgrade.DataBind();
        }
        catch
        {
            // 读不到年级就留空，后面的 ShowData 会给出提示
        }
        BindClass();
    }

    /// <summary>
    /// 当前教师编号。延迟构造 TeaCook：身份校验（JudgeTeacherCookies）在 Page_Load 里才做，
    /// 不能在建页阶段就去读 Cookie。
    /// </summary>
    private static int TeacherHid()
    {
        try
        {
            return new LearnSite.Model.TeaCook().Hid;
        }
        catch
        {
            return 0;
        }
    }

    private void BindClass()
    {
        DDLclass.Items.Clear();
        int grade = ToInt(DDLgrade.SelectedValue);
        if (grade <= 0)
        {
            return;
        }
        try
        {
            DDLclass.DataSource = new LearnSite.BLL.Room().GetLimitClass(grade);
            DDLclass.DataTextField = "Rclass";
            DDLclass.DataValueField = "Rclass";
            DDLclass.DataBind();
        }
        catch
        {
        }
    }

    /// <summary>
    /// 环节下拉只列「已开启学生自评」的环节（GaugeTask.Tself=1），
    /// 老师不必先按学年/学科去翻学案。
    /// </summary>
    private void BindLid()
    {
        DDLLid.Items.Clear();
        _lidToCid.Clear();

        DataTable dt = null;
        try
        {
            DataSet ds = new LearnSite.BLL.GaugeTask().GetSelfList();
            if (ds != null && ds.Tables.Count > 0)
            {
                dt = ds.Tables[0];
            }
        }
        catch
        {
            dt = null;
        }

        if (dt != null)
        {
            foreach (DataRow row in dt.Rows)
            {
                string lid = Cell(row, "Tlid");
                if (lid.Length == 0)
                {
                    continue;
                }
                string ctitle = Cell(row, "Ctitle");
                string ltitle = Cell(row, "Ltitle");
                if (ltitle.Length == 0)
                {
                    ltitle = "（未命名环节 #" + lid + "）";
                }
                DDLLid.Items.Add(new ListItem(ctitle.Length > 0 ? ctitle + " ▸ " + ltitle : ltitle, lid));
                _lidToCid[lid] = CellInt(row, "Tcid");
            }
        }

        if (DDLLid.Items.Count == 0)
        {
            DDLLid.Items.Add(new ListItem("（还没有任何环节开启学生自评）", "0"));
        }
    }

    /// <summary>从别处带参进来时预选下拉</summary>
    private void ApplyQueryString()
    {
        int grade = ToInt(Request.QueryString["grade"]);
        if (grade > 0 && SelectByValue(DDLgrade, grade.ToString()))
        {
            BindClass();
        }

        int klass = ToInt(Request.QueryString["class"]);
        if (klass > 0)
        {
            SelectByValue(DDLclass, klass.ToString());
        }

        int lid = ToInt(Request.QueryString["lid"]);
        if (lid > 0 && SelectByValue(DDLLid, lid.ToString()))
        {
            return;
        }

        int cid = ToInt(Request.QueryString["cid"]);
        if (cid > 0)
        {
            SelectFirstLidOfCourse(cid);
        }
    }

    /// <summary>
    /// 没带 ?grade= / ?class= 时，班级默认选中**当前正在上课的班级**
    /// （`Room.Rset=1`，取法与教师端其它页面一致：`new BLL.Room().GetCurrentTeachingClass(hid)`）。
    /// 找不到就维持下拉第一项，不改变原有行为。
    /// </summary>
    private void ApplyCurrentClass()
    {
        // 带了参数进来就尊重参数，不覆盖
        if (ToInt(Request.QueryString["grade"]) > 0 || ToInt(Request.QueryString["class"]) > 0)
        {
            return;
        }

        try
        {
            DataTable dt = new LearnSite.BLL.Room().GetCurrentTeachingClass(TeacherHid());
            if (dt == null || dt.Rows.Count == 0)
            {
                return;
            }

            int grade = ToInt(Convert.ToString(dt.Rows[0]["Rgrade"]));
            int klass = ToInt(Convert.ToString(dt.Rows[0]["Rclass"]));
            if (grade <= 0 || klass <= 0)
            {
                return;
            }

            if (SelectByValue(DDLgrade, grade.ToString()))
            {
                BindClass();          // 换了年级必须重绑班级，否则班级选不中
            }
            SelectByValue(DDLclass, klass.ToString());
        }
        catch
        {
            // 读不到当前上课班级就维持原样
        }
    }

    private static bool SelectByValue(ListControl ddl, string value)
    {
        ListItem item = ddl.Items.FindByValue(value);
        if (item == null)
        {
            return false;
        }
        ddl.ClearSelection();
        item.Selected = true;
        return true;
    }

    private bool SelectFirstLidOfCourse(int cid)
    {
        foreach (ListItem item in DDLLid.Items)
        {
            int c;
            if (_lidToCid.TryGetValue(item.Value, out c) && c == cid)
            {
                DDLLid.ClearSelection();
                item.Selected = true;
                return true;
            }
        }
        return false;
    }

    // ───────────────────────────── 事件 ─────────────────────────────

    protected void BtnShow_Click(object sender, EventArgs e)
    {
        ShowData();
    }

    protected void DDLLid_SelectedIndexChanged(object sender, EventArgs e)
    {
        ShowData();
    }

    protected void DDLgrade_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindClass();
        ShowData();
    }

    protected void GVGauge_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.DataRow)
        {
            return;
        }

        e.Row.Cells[0].Text = (e.Row.RowIndex + 1).ToString();

        DataRowView drv = e.Row.DataItem as DataRowView;
        if (drv == null)
        {
            return;
        }

        Literal litLevels = (Literal)e.Row.FindControl("LitLevels");
        if (litLevels != null)
        {
            litLevels.Text = drv["SelectText"] == null ? string.Empty : drv["SelectText"].ToString();
        }

        Literal litProgress = (Literal)e.Row.FindControl("LitProgress");
        if (litProgress != null)
        {
            int answered = ToInt(drv["Answered"].ToString());
            int total = ToInt(drv["ItemCount"].ToString());
            litProgress.Text = "<span class=\"gauge-show-prog" + (total > 0 && answered >= total ? " is-done" : "")
                + "\">" + answered + " / " + total + "</span>";
        }
    }

    /// <summary>
    /// 「撤销」：删掉某生在本环节的自评记录（`GaugeFeedback` 里 `Frole=0` 的那一行），
    /// 学生端随即回到「可填写」状态 —— 也就是让这名学生重新评价。
    ///
    /// ⚠️ 不用 `GaugeFeedback.DeleteByLid(lid, 0, snum, sid)`：那条 SQL 还带一个 `Fsid` 条件，
    ///    而 `Fsid` 存的是**学生 Sid**（见 `student/gauge-save.ashx`），本页手上只有学号、拿不到它，
    ///    硬猜一个值会 0 行、删不掉。改用记录自己的 `Fid` 主键精确删 —— 一次只删一行，
    ///    也不会误伤其他班同学号的记录。
    /// </summary>
    protected void GVGauge_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName != "undo")
        {
            return;
        }

        string snum = Convert.ToString(e.CommandArgument);
        int lid = ToInt(DDLLid.SelectedValue);
        if (snum.Length == 0 || lid <= 0)
        {
            return;
        }

        // 重新查一遍拿 Fid（不依赖页面上的绑定结果，避免回发后数据不同步）
        int fid = 0;
        try
        {
            DataSet fds = new LearnSite.BLL.GaugeFeedback().GetListByLidRole(lid, 0);
            if (fds != null && fds.Tables.Count > 0 && fds.Tables[0].Columns.Contains("Fnum"))
            {
                foreach (DataRow row in fds.Tables[0].Rows)
                {
                    if (Cell(row, "Fnum") != snum)
                    {
                        continue;
                    }
                    fid = CellInt(row, "Fid");
                    break;
                }
            }
        }
        catch
        {
            fid = 0;
        }

        bool ok = false;
        if (fid > 0)
        {
            try
            {
                ok = new LearnSite.BLL.GaugeFeedback().Delete(fid);
            }
            catch
            {
                ok = false;
            }
        }

        // ⚠️ 顺序不能反：ShowData 开头会 HidePanels() 把 Labelmsg 清空，
        //    所以必须先刷新数据、再写提示。
        ShowData();
        if (ok)
        {
            Labelmsg.Style["color"] = "#0f766e";
            Labelmsg.Text = "已撤销 " + HttpUtility.HtmlEncode(snum)
                + " 的自评记录，他（她）可以重新评价了。";
        }
        else
        {
            Labelmsg.Text = "撤销失败：没找到 " + HttpUtility.HtmlEncode(snum)
                + " 在本环节的自评记录（可能已经被撤销过了）。";
        }
    }

    // ───────────────────────────── 渲染 ─────────────────────────────

    private void ShowData()
    {
        HidePanels();

        GaugeContext ctx;
        string message;
        if (!TryBuildContext(out ctx, out message))
        {
            Labelmsg.Text = message;
            return;
        }

        RenderOverview(ctx);
        RenderItems(ctx);
        RenderDetail(ctx);
        RenderMissing(ctx);
    }

    private void HidePanels()
    {
        PanelOverview.Visible = false;
        PanelItems.Visible = false;
        PanelDetail.Visible = false;
        PanelMissing.Visible = false;
        Labelmsg.Text = string.Empty;
    }

    /// <summary>取齐一次渲染需要的全部数据；任何一环缺失都返回 false 并给出人话提示</summary>
    private bool TryBuildContext(out GaugeContext ctx, out string message)
    {
        ctx = null;
        message = string.Empty;

        int lid = ToInt(DDLLid.SelectedValue);
        if (lid <= 0)
        {
            message = "还没有任何环节开启「学生自评」。请先到该环节的创建页或编辑页打开自评开关，再回到这里查看。";
            return false;
        }

        LearnSite.Model.GaugeTask task = null;
        try
        {
            task = new LearnSite.BLL.GaugeTask().GetModelByLid(lid);
        }
        catch
        {
            task = null;
        }
        if (task == null || !(task.Tself.HasValue && task.Tself.Value))
        {
            message = "这个环节没有开启自评，或评价数据表尚未升级（请先运行一次 upgrade.aspx）。";
            return false;
        }

        List<string> items = LearnSite.Common.GaugeItems.LoadSelfItems(task);
        if (items.Count == 0)
        {
            message = "这个环节开启了自评，但没有取到任何评价条目。请到该环节的配置里选择量规模板，或填写自定义单项。";
            return false;
        }

        int grade = ToInt(DDLgrade.SelectedValue);
        int klass = ToInt(DDLclass.SelectedValue);
        if (grade <= 0 || klass <= 0)
        {
            message = "请先选择年级和班级。";
            return false;
        }

        ctx = new GaugeContext();
        ctx.Lid = lid;
        ctx.Items = items;
        ctx.Title = DDLLid.SelectedItem == null ? ("环节" + lid) : DDLLid.SelectedItem.Text.Trim();

        // 名单（应交人数的口径）
        DataTable roster = null;
        try
        {
            DataSet rds = new LearnSite.BLL.Students().GetStudentsSnumSname(grade, klass);
            if (rds != null && rds.Tables.Count > 0)
            {
                roster = rds.Tables[0];
            }
        }
        catch
        {
            roster = null;
        }
        ctx.Roster = roster == null ? new DataTable() : roster;

        // 自评记录：按学号索引。保存时是"先删该生该环节的旧记录再插新的"，所以一生一环节只有一行。
        try
        {
            DataSet fds = new LearnSite.BLL.GaugeFeedback().GetListByLidRole(lid, 0);
            if (fds != null && fds.Tables.Count > 0 && fds.Tables[0].Columns.Contains("Fnum"))
            {
                foreach (DataRow row in fds.Tables[0].Rows)
                {
                    string snum = Cell(row, "Fnum");
                    if (snum.Length == 0)
                    {
                        continue;
                    }
                    GaugeRecord rec = new GaugeRecord();
                    rec.Fid = CellInt(row, "Fid");
                    rec.Score = CellInt(row, "Fscore");
                    rec.Date = CellDate(row, "Fdate");
                    rec.Picked = LearnSite.Common.GaugeItems.ParseSelect(Cell(row, "Fselect"));
                    ctx.Records[snum] = rec;
                }
            }
        }
        catch
        {
            // 读不到记录就当作全班都没填，页面照样能出
        }

        return true;
    }

    private void RenderOverview(GaugeContext ctx)
    {
        int total = ctx.Roster.Rows.Count;
        int done = 0;
        int sum = 0;
        foreach (DataRow row in ctx.Roster.Rows)
        {
            string snum = Cell(row, "Snum");
            GaugeRecord rec;
            if (snum.Length == 0 || !ctx.Records.TryGetValue(snum, out rec))
            {
                continue;
            }
            done++;
            sum += rec.Score;
        }

        LabelTotal.Text = total.ToString();
        LabelDone.Text = done.ToString();
        LabelMissing.Text = Math.Max(0, total - done).ToString();
        LabelAvg.Text = done > 0 ? ((double)sum / done).ToString("0.#") : "—";
        LabelFull.Text = (ctx.Items.Count * LearnSite.Common.GaugeItems.LevelMax).ToString();

        PanelOverview.Visible = true;
    }

    private void RenderItems(GaugeContext ctx)
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("<ol class=\"gauge-show-items\">");
        for (int i = 0; i < ctx.Items.Count; i++)
        {
            sb.Append("<li><span class=\"gauge-show-items-no\">").Append(i + 1).Append("</span>")
              .Append(HttpUtility.HtmlEncode(ctx.Items[i])).Append("</li>");
        }
        sb.Append("</ol>");

        sb.Append("<p class=\"gauge-show-legend\">档位口径：");
        for (int i = 0; i < LearnSite.Common.GaugeItems.LevelValues.Length; i++)
        {
            if (i > 0)
            {
                sb.Append("<span class=\"gauge-show-legend-sep\">＞</span>");
            }
            int lv = LearnSite.Common.GaugeItems.LevelValues[i];
            sb.Append("<span class=\"gauge-show-chip gauge-show-chip--")
              .Append(LearnSite.Common.GaugeItems.LevelClass(lv)).Append("\">")
              .Append(HttpUtility.HtmlEncode(LearnSite.Common.GaugeItems.LevelLabel(lv)))
              .Append("（").Append(lv).Append(" 分）</span>");
        }
        sb.Append("<span class=\"gauge-show-legend-sep\">·</span>");
        sb.Append("<span class=\"gauge-show-chip gauge-show-chip--none\">—</span> 表示该条学生没选</p>");
        LitItems.Text = sb.ToString();

        PanelItems.Visible = true;
    }

    private void RenderDetail(GaugeContext ctx)
    {
        DataTable view = new DataTable();
        view.Columns.Add("Snum", typeof(string));
        view.Columns.Add("Sname", typeof(string));
        view.Columns.Add("Fscore", typeof(int));
        view.Columns.Add("FullScore", typeof(int));
        view.Columns.Add("Answered", typeof(int));
        view.Columns.Add("ItemCount", typeof(int));
        view.Columns.Add("Fdate", typeof(DateTime));
        view.Columns.Add("SelectText", typeof(string));

        int full = ctx.Items.Count * LearnSite.Common.GaugeItems.LevelMax;

        foreach (DataRow row in ctx.Roster.Rows)
        {
            string snum = Cell(row, "Snum");
            GaugeRecord rec;
            if (snum.Length == 0 || !ctx.Records.TryGetValue(snum, out rec))
            {
                continue;
            }

            string sname = Cell(row, "Sname");
            DataRow vr = view.NewRow();
            vr["Snum"] = snum;
            vr["Sname"] = sname.Length > 0 ? sname : "—";
            vr["Fscore"] = rec.Score;
            vr["FullScore"] = full;
            vr["Answered"] = rec.Picked.Count;
            vr["ItemCount"] = ctx.Items.Count;
            vr["Fdate"] = rec.Date == DateTime.MinValue ? (object)DBNull.Value : rec.Date;
            vr["SelectText"] = BuildChips(ctx, rec.Picked, true);
            view.Rows.Add(vr);
        }

        GVGauge.DataSource = view;
        GVGauge.DataBind();
        PanelDetail.Visible = true;
    }

    /// <summary>把「序号→档位」渲染成一排小色块，鼠标悬停显示条目原文与档位文案</summary>
    private static string BuildChips(GaugeContext ctx, Dictionary<int, int> picked, bool withTitle)
    {
        StringBuilder sb = new StringBuilder();
        for (int i = 1; i <= ctx.Items.Count; i++)
        {
            int lv;
            if (!picked.TryGetValue(i, out lv) || lv <= 0)
            {
                // 学生漏填这一条：用中性占位，不能默认成"需要加油"
                sb.Append("<span class=\"gauge-show-chip gauge-show-chip--none\">—</span>");
                continue;
            }

            sb.Append("<span class=\"gauge-show-chip gauge-show-chip--")
              .Append(LearnSite.Common.GaugeItems.LevelClass(lv)).Append("\"");
            if (withTitle)
            {
                string tip = i + ". " + ctx.Items[i - 1] + "：" + LearnSite.Common.GaugeItems.LevelLabel(lv);
                sb.Append(" title=\"").Append(HttpUtility.HtmlAttributeEncode(tip)).Append("\"");
            }
            sb.Append(">").Append(lv).Append("</span>");
        }
        return sb.ToString();
    }

    private void RenderMissing(GaugeContext ctx)
    {
        StringBuilder chips = new StringBuilder();
        int n = 0;
        foreach (DataRow row in ctx.Roster.Rows)
        {
            string snum = Cell(row, "Snum");
            if (snum.Length == 0 || ctx.Records.ContainsKey(snum))
            {
                continue;
            }
            n++;
            string sname = Cell(row, "Sname");
            chips.Append("<span class=\"gauge-show-miss\">").Append(HttpUtility.HtmlEncode(snum));
            if (sname.Length > 0)
            {
                chips.Append(" ").Append(HttpUtility.HtmlEncode(sname));
            }
            chips.Append("</span>");
        }

        LitMissing.Text = n == 0
            ? "<p class=\"gauge-show-legend gauge-show-legend--ok\">当前班级全部学生都已提交自评。</p>"
            : "<div class=\"gauge-show-miss-wrap\">" + chips.ToString() + "</div>";

        PanelMissing.Visible = true;
    }

    // ───────────────────────────── 导出 Excel ─────────────────────────────

    protected void BtnExcel_Click(object sender, EventArgs e)
    {
        GaugeContext ctx;
        string message;
        if (!TryBuildContext(out ctx, out message))
        {
            Labelmsg.Text = message;
            return;
        }

        DataTable dt = new DataTable();
        dt.Columns.Add("学号");
        dt.Columns.Add("姓名");
        // 每条评价项一列，表头就是条目原文（序号前缀保证列名唯一）
        for (int i = 0; i < ctx.Items.Count; i++)
        {
            dt.Columns.Add((i + 1) + "." + CleanHeader(ctx.Items[i]));
        }
        dt.Columns.Add("得分");
        dt.Columns.Add("满分");
        dt.Columns.Add("已填项数");
        dt.Columns.Add("提交时间");

        int full = ctx.Items.Count * LearnSite.Common.GaugeItems.LevelMax;
        int cScore = 2 + ctx.Items.Count;
        int cFull = cScore + 1;
        int cAnswered = cScore + 2;
        int cDate = cScore + 3;

        // 按名单顺序导出（含未填的），老师一眼就能看出谁没交
        foreach (DataRow row in ctx.Roster.Rows)
        {
            string snum = Cell(row, "Snum");
            if (snum.Length == 0)
            {
                continue;
            }
            GaugeRecord rec;
            bool has = ctx.Records.TryGetValue(snum, out rec);

            DataRow nr = dt.NewRow();
            nr[0] = snum;
            nr[1] = Cell(row, "Sname");

            for (int i = 0; i < ctx.Items.Count; i++)
            {
                string text = "未填";
                if (has)
                {
                    int lv;
                    text = (rec.Picked.TryGetValue(i + 1, out lv) && lv > 0)
                        ? LearnSite.Common.GaugeItems.LevelLabel(lv)
                        : "漏填";
                }
                nr[2 + i] = text;
            }

            nr[cScore] = has ? rec.Score.ToString() : string.Empty;
            nr[cFull] = full.ToString();
            nr[cAnswered] = (has ? rec.Picked.Count : 0) + " / " + ctx.Items.Count;
            nr[cDate] = (has && rec.Date != DateTime.MinValue) ? rec.Date.ToString("yyyy-MM-dd HH:mm") : string.Empty;
            dt.Rows.Add(nr);
        }

        DataSet ds = new DataSet();
        ds.Tables.Add(dt);

        string fileName = "学生自评-" + CleanFileName(ctx.Title)
            + "-" + LearnSite.Common.XmlHelp.GetTerm() + "学期-"
            + DateTime.Now.ToString("yyyyMMdd-HHmm");
        LearnSite.Common.DataExcel.DataSetToExcel(ds, fileName);
    }

    /// <summary>列名里不能带制表符/换行（导出用的是 tab 分隔），过长也不便于阅读</summary>
    private static string CleanHeader(string text)
    {
        string s = (text ?? string.Empty).Replace("\t", " ").Replace("\r", " ").Replace("\n", " ").Trim();
        if (s.Length > 60)
        {
            s = s.Substring(0, 60);
        }
        return s.Length == 0 ? "评价项" : s;
    }

    private static string CleanFileName(string text)
    {
        string s = (text ?? string.Empty).Trim();
        foreach (char c in System.IO.Path.GetInvalidFileNameChars())
        {
            s = s.Replace(c.ToString(), string.Empty);
        }
        s = s.Replace("▸", "-").Replace(" ", string.Empty).Replace("\t", string.Empty);
        if (s.Length > 40)
        {
            s = s.Substring(0, 40);
        }
        return s.Length == 0 ? "环节" : s;
    }

    // ───────────────────────────── 小工具 ─────────────────────────────

    private static string Cell(DataRow row, string name)
    {
        if (row == null || !row.Table.Columns.Contains(name))
        {
            return string.Empty;
        }
        object v = row[name];
        return (v == null || v == DBNull.Value) ? string.Empty : v.ToString().Trim();
    }

    private static int CellInt(DataRow row, string name)
    {
        if (row == null || !row.Table.Columns.Contains(name))
        {
            return 0;
        }
        object v = row[name];
        if (v == null || v == DBNull.Value)
        {
            return 0;
        }
        int n;
        return int.TryParse(v.ToString(), out n) ? n : 0;
    }

    private static DateTime CellDate(DataRow row, string name)
    {
        if (row == null || !row.Table.Columns.Contains(name))
        {
            return DateTime.MinValue;
        }
        object v = row[name];
        if (v == null || v == DBNull.Value)
        {
            return DateTime.MinValue;
        }
        if (v is DateTime)
        {
            return (DateTime)v;
        }
        DateTime d;
        return DateTime.TryParse(v.ToString(), out d) ? d : DateTime.MinValue;
    }

    private static int ToInt(string value)
    {
        int n;
        return int.TryParse(value, out n) ? n : 0;
    }
}
