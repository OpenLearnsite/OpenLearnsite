using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

/// <summary>
/// 整课评价配置页（Ltype=41）。
///
/// 为什么单独开一页，而不是复用 teacher/controls/GaugeSetup.ascx：
///   那个控件只配「学生自评」（Tself/TselfGid/TselfItems），而且被 20 多个环节编辑页引用，
///   改它等于同时改所有环节页的行为；组内互评（Tpeer/TpeerGid/TpeerItems）按设计
///   只属于整课评价，不该出现在环节页上。
///
/// 本页做三件事：
///   1) 还没有整课评价 →「创建本课评价」：ListMenu 加一条 Ltype=41 + 建 GaugeTask（带默认条目）
///   2) 已有 → 配置自评 / 组内互评的开关、量规模板、自定义条目
///   3) 删除整课评价（连同配置与学生已提交记录）
///
/// 保存用 GaugeTask.Update 而不是 Bll.SaveByLid：本页提交的是**完整状态**
/// （两个开关 + 两套条目都在表单里），而 SaveByLid 会在「新值为空」时保留旧值 ——
/// 那会导致老师清空条目后旧条目又回来。
/// </summary>
public partial class Teacher_gaugewhole : System.Web.UI.Page
{
    /// <summary>整课评价的 Ltype（与 App_Code/Bll/GaugeReport.cs 的 WholeLtype 一致）</summary>
    private const int WHOLE_LTYPE = 41;

    /// <summary>当前启用的素养维度轴（每次请求都读一次，回发时子控件的下拉要用）</summary>
    private List<string> _axes = new List<string>();
    private int _cid;
    private int _lid;
    private LearnSite.Model.ListMenu _menu;
    private LearnSite.Model.GaugeTask _task;

    /// <summary>
    /// 创建时预填的自评条目（取自批准的预览稿 s1–s6，老师可随意改）。
    /// </summary>
    private const string DEFAULT_SELF =
        "我提前准备好这节课要用的东西，上课能马上进入状态\n"
        + "我参与了小组活动，该我做的事都做了\n"
        + "这节课的知识点我基本都听懂了，能说出关键结论\n"
        + "课上要练的操作我都会做，可以自己独立完成任务\n"
        + "我能把今天学的方法用到没见过的新问题上去\n"
        + "我遵守机房规则；用别人的图片或文字时说明来源；没有公开同学的个人信息";

    /// <summary>创建时预填的组内互评条目（预览稿 p1–p3：协作表现）。</summary>
    private const string DEFAULT_PEER =
        "主动承担小组任务，不是只看着别人做\n"
        + "提出了有用的想法或建议，推着任务往前走\n"
        + "认真听完别人发言，没有打断，也没有嘲笑";

    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        _axes = LearnSite.Common.GaugeDim.Axes();
        if (!IsPostBack)
        {
            Master.Page.Title = LearnSite.Common.CookieHelp.SetMainPageTitle() + "整课评价配置";
            Show();
        }
    }

    // ══════════════ 载入 ══════════════

    private void Show()
    {
        if (!ReadCid()) { return; }

        BindCourseCard();
        _menu = FindWholeMenu(_cid);

        if (_menu == null)
        {
            PnlCreate.Visible = true;
            PnlConfig.Visible = false;
            return;
        }

        _lid = _menu.Lid;
        _task = LoadTask(_lid);

        if (_task == null)
        {
            // 导航行在、配置行丢了（比如手工删过 GaugeTask）→ 仍走创建流程，由创建时补回
            PnlCreate.Visible = true;
            PnlConfig.Visible = false;
            LitCreateMsg.Text = Msg("warn", "检测到导航里有「" + Title(_menu)
                + "」但没有评价配置，点下面的按钮会把配置补回来。");
            return;
        }

        PnlCreate.Visible = false;
        PnlConfig.Visible = true;
        BindConfig();
        BindLinks();
    }

    private bool ReadCid()
    {
        int cid;
        if (!int.TryParse(Request.QueryString["cid"], out cid) || cid <= 0)
        {
            PnlCreate.Visible = false;
            PnlConfig.Visible = false;
            LitCourse.Text = "<div class=\"gwz-empty\">地址里缺少学案编号（cid）。<br />请从学案详情页的「整课评价」卡片进入。</div>";
            return false;
        }
        _cid = cid;
        return true;
    }

    private void BindCourseCard()
    {
        string title = string.Empty;
        try
        {
            LearnSite.Model.Courses model = new LearnSite.BLL.Courses().GetModel(_cid);
            if (model != null) { title = model.Ctitle; }
        }
        catch
        {
            title = string.Empty;
        }
        LitCourse.Text = "<div class=\"gwz-card\"><div class=\"gwz-card-title\">当前学案</div>"
            + "<div class=\"gwz-card-sub\">" + Html(title.Length > 0 ? title : ("Cid = " + _cid.ToString()))
            + "</div></div>";
    }

    /// <summary>找该学案下 Ltype=41 的导航行（可能被手工建了多条，取 Lsort 最小的那条）</summary>
    private LearnSite.Model.ListMenu FindWholeMenu(int cid)
    {
        try
        {
            List<LearnSite.Model.ListMenu> list = new LearnSite.BLL.ListMenu()
                .GetModelList("Lcid=" + cid.ToString() + " and Ltype=" + WHOLE_LTYPE.ToString());
            if (list == null || list.Count == 0) { return null; }

            LearnSite.Model.ListMenu best = list[0];
            for (int i = 1; i < list.Count; i++)
            {
                int a = list[i].Lsort.HasValue ? list[i].Lsort.Value : 0;
                int b = best.Lsort.HasValue ? best.Lsort.Value : 0;
                if (a < b) { best = list[i]; }
            }
            return best;
        }
        catch
        {
            return null;
        }
    }

    private LearnSite.Model.GaugeTask LoadTask(int lid)
    {
        try
        {
            return new LearnSite.BLL.GaugeTask().GetModelByLid(lid);
        }
        catch
        {
            return null;
        }
    }

    private void BindConfig()
    {
        CbSelf.Checked = _task.Tself.HasValue && _task.Tself.Value;
        CbPeer.Checked = _task.Tpeer.HasValue && _task.Tpeer.Value;

        BindGaugeList(DDLSelfGid, _task.TselfGid.HasValue ? _task.TselfGid.Value : 0);
        BindGaugeList(DDLPeerGid, _task.TpeerGid.HasValue ? _task.TpeerGid.Value : 0);

        BindItemRows(RepSelf, _task.TselfItems, 6);
        BindItemRows(RepPeer, _task.TpeerItems, 3);
        RefreshPreviews();

        // 创建时就预填过默认条目，但若两边条目全空，给一句提示免得老师以为坏了
        if (LearnSite.Common.GaugeDim.Split(RowsText(RepSelf)).Count == 0 && SelGid(DDLSelfGid) == 0)
        {
            LitMsg.Text = Msg("warn", "自评还没有任何条目 —— 学生端就算开着自评也不会显示。请在「自定义条目」里填，或选一个量规模板。");
        }
    }

    /// <summary>绑定量规库（当前教师可见的模板）。第 0 项为「不用模板」。</summary>
    private void BindGaugeList(DropDownList ddl, int selectedGid)
    {
        ddl.Items.Clear();
        ddl.Items.Add(new ListItem("不用模板（只用下面的自定义条目）", "0"));

        int hid = TeacherHid();
        try
        {
            DataTable dt = new LearnSite.BLL.Gauge().GetListGauge(hid);
            if (dt != null)
            {
                foreach (DataRow row in dt.Rows)
                {
                    string gid = row["Gid"] == null ? string.Empty : row["Gid"].ToString();
                    string gtitle = row["Gtitle"] == null ? string.Empty : row["Gtitle"].ToString();
                    if (gid.Length == 0 || gid == "0") { continue; }
                    ddl.Items.Add(new ListItem(gtitle, gid));
                }
            }
        }
        catch
        {
            // 量规库读不到不影响自定义条目
        }

        ListItem hit = ddl.Items.FindByValue(selectedGid.ToString());
        if (hit != null)
        {
            ddl.ClearSelection();
            hit.Selected = true;
        }
    }

    private void BindLinks()
    {
        HlStudent.NavigateUrl = ResolveUrl("~/student/gauge.aspx?lid=" + _lid.ToString());
        HlSum.NavigateUrl = ResolveUrl("~/teacher/gaugesum.aspx?cid=" + _cid.ToString());
        HlShow.NavigateUrl = ResolveUrl("~/teacher/gaugeshow.aspx?cid=" + _cid.ToString());
    }

    // ══════════════ 创建 ══════════════

    protected void BtnCreate_Click(object sender, EventArgs e)
    {
        if (!ReadCid()) { return; }

        // 幂等：并发/重复点击时不重复建行
        LearnSite.Model.ListMenu exist = FindWholeMenu(_cid);
        if (exist != null)
        {
            Response.Redirect("~/teacher/gaugewhole.aspx?cid=" + _cid.ToString() + "&lid=" + exist.Lid.ToString(), false);
            return;
        }

        LearnSite.BLL.ListMenu lbll = new LearnSite.BLL.ListMenu();
        int lid;
        try
        {
            LearnSite.Model.ListMenu m = new LearnSite.Model.ListMenu();
            m.Lcid = _cid;
            m.Lsort = lbll.GetMaxLsort(_cid) + 1;
            m.Ltype = WHOLE_LTYPE;
            m.Lxid = 0;                 // 整课评价没有环节内容
            m.Lshow = true;
            m.Ltitle = "本课评价";
            lid = lbll.Add(m);
        }
        catch (Exception ex)
        {
            LitCreateMsg.Text = Msg("err", "创建失败：" + ex.Message);
            return;
        }

        if (lid <= 0)
        {
            LitCreateMsg.Text = Msg("err", "创建失败：导航行没有写进去，请重试。");
            return;
        }

        try
        {
            lbll.Lsortsncy(_cid);
        }
        catch
        {
            // 排序整理失败不影响功能
        }

        try
        {
            LearnSite.Model.GaugeTask task = new LearnSite.Model.GaugeTask();
            task.Tlid = lid;
            task.Tcid = _cid;
            task.Tmid = 0;
            task.Tltype = WHOLE_LTYPE;
            task.Thid = TeacherHid();
            task.Tterm = Term();
            task.Tself = true;
            task.TselfGid = 0;
            task.TselfItems = DEFAULT_SELF;
            task.Tpeer = true;
            task.TpeerGid = 0;
            task.TpeerItems = DEFAULT_PEER;
            new LearnSite.BLL.GaugeTask().SaveByLid(task);
        }
        catch (Exception ex)
        {
            LitCreateMsg.Text = Msg("warn", "导航行已建好（Lid=" + lid.ToString() + "），但评价配置没写成功："
                + ex.Message + "。请再点一次「创建本课评价」补回来。");
            return;
        }

        Response.Redirect("~/teacher/gaugewhole.aspx?cid=" + _cid.ToString() + "&lid=" + lid.ToString(), false);
    }

    // ══════════════ 保存 ══════════════

    protected void BtnSave_Click(object sender, EventArgs e)
    {
        if (!ReadCid()) { return; }

        _menu = FindWholeMenu(_cid);
        if (_menu == null)
        {
            PnlCreate.Visible = true;
            PnlConfig.Visible = false;
            LitCreateMsg.Text = Msg("err", "没有找到整课评价，请先点「创建本课评价」。");
            return;
        }

        _lid = _menu.Lid;
        _task = LoadTask(_lid);
        if (_task == null)
        {
            PnlCreate.Visible = true;
            PnlConfig.Visible = false;
            LitCreateMsg.Text = Msg("err", "评价配置行不见了，请重新点「创建本课评价」补回来。");
            return;
        }

        PnlCreate.Visible = false;
        PnlConfig.Visible = true;

        bool selfOn = CbSelf.Checked;
        bool peerOn = CbPeer.Checked;
        int selfGid = SelGid(DDLSelfGid);
        int peerGid = SelGid(DDLPeerGid);
        List<string> selfItems = ItemsOf(RowsText(RepSelf));
        List<string> peerItems = ItemsOf(RowsText(RepPeer));

        // 开着开关却没有条目 → 学生端只会看到空白，直接在保存时拦住
        if (selfOn && selfGid == 0 && selfItems.Count == 0)
        {
            BindConfig();
            BindLinks();
            LitMsg.Text = Msg("err", "请先给「我的自评」填至少一条条目，或选一个量规模板。");
            return;
        }
        if (peerOn && peerGid == 0 && peerItems.Count == 0)
        {
            BindConfig();
            BindLinks();
            LitMsg.Text = Msg("err", "请先给「组内互评」填至少一条条目，或选一个量规模板；"
                + "如果要沿用自评条目，两次都留空也可以（学生端会自动沿用自评）。");
            return;
        }

        _task.Tself = selfOn;
        _task.TselfGid = selfGid;
        _task.TselfItems = Join(selfItems);
        _task.Tpeer = peerOn;
        _task.TpeerGid = peerGid;
        _task.TpeerItems = Join(peerItems);
        _task.Tltype = WHOLE_LTYPE;
        if (!_task.Tcid.HasValue) { _task.Tcid = _cid; }
        if (!_task.Tmid.HasValue) { _task.Tmid = 0; }
        if (!_task.Thid.HasValue) { _task.Thid = TeacherHid(); }
        if (!_task.Tterm.HasValue) { _task.Tterm = Term(); }

        bool ok;
        try
        {
            ok = new LearnSite.BLL.GaugeTask().Update(_task);
        }
        catch (Exception ex)
        {
            BindConfig();
            BindLinks();
            LitMsg.Text = Msg("err", "保存失败：" + ex.Message);
            return;
        }

        BindConfig();
        BindLinks();

        if (!ok)
        {
            LitMsg.Text = Msg("err", "保存失败：没有写入任何记录（可能是评价数据表尚未创建，请先运行一次数据库升级）。");
            return;
        }
        if (!selfOn && !peerOn)
        {
            LitMsg.Text = Msg("warn", "已保存。两个开关都关着，学生端会显示「老师还没有开放本课评价」。");
            return;
        }
        LitMsg.Text = Msg("ok", "已保存。学生填完就能在「本学案评价汇总」里看到。");
    }

    // ══════════════ 删除 ══════════════

    protected void BtnDel_Click(object sender, EventArgs e)
    {
        if (!ReadCid()) { return; }

        _menu = FindWholeMenu(_cid);
        if (_menu == null)
        {
            Show();
            return;
        }
        _lid = _menu.Lid;

        string detail = string.Empty;
        try
        {
            new LearnSite.BLL.GaugeTask().DeleteByLid(_lid);
        }
        catch (Exception ex)
        {
            detail += "配置：" + ex.Message + "；";
        }
        try
        {
            new LearnSite.BLL.GaugeFeedback().DeleteByFlid(_lid);
        }
        catch (Exception ex)
        {
            detail += "学生记录：" + ex.Message + "；";
        }
        try
        {
            new LearnSite.BLL.ListMenu().Delete(_lid);
        }
        catch (Exception ex)
        {
            detail += "导航行：" + ex.Message + "；";
        }

        _menu = null;
        _task = null;
        _lid = 0;
        BindCourseCard();
        PnlConfig.Visible = false;
        PnlCreate.Visible = true;
        LitCreateMsg.Text = detail.Length == 0
            ? Msg("ok", "整课评价已删除（含配置与学生已提交的评价记录）。想重来可以再点「创建本课评价」。")
            : Msg("warn", "删除过程有异常：" + detail);
    }

    protected void BtnBack_Click(object sender, EventArgs e)
    {
        if (!ReadCid()) { return; }
        Response.Redirect("~/teacher/courseshow.aspx?cid=" + _cid.ToString(), false);
    }

    // ══════════════ 小工具 ══════════════

    private int TeacherHid()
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

    private int Term()
    {
        try
        {
            return LearnSite.Common.XmlHelp.GetIntTerm();
        }
        catch
        {
            return 0;
        }
    }

    private static int SelGid(DropDownList ddl)
    {
        int gid;
        if (int.TryParse(ddl.SelectedValue, out gid) && gid > 0) { return gid; }
        return 0;
    }

    /// <summary>
    /// 把配置里的条目文本绑定到 Repeater 行编辑器。
    /// 行数 = max(现有条数, minRows) + 2（留两个空行给老师补写）。
    /// </summary>
    private void BindItemRows(Repeater rep, string text, int minRows)
    {
        List<string[]> rows = LearnSite.Common.GaugeDim.SplitTagged(text);
        int want = rows.Count > minRows ? rows.Count + 2 : minRows + 2;
        while (rows.Count < want)
        {
            rows.Add(new string[] { string.Empty, string.Empty });
        }
        rep.DataSource = rows;
        rep.DataBind();
    }

    /// <summary>把行编辑器读成入库格式的多行文本（【维度】内容，空行丢掉）</summary>
    private static string RowsText(Repeater rep)
    {
        List<string[]> rows = new List<string[]>();
        foreach (RepeaterItem it in rep.Items)
        {
            TextBox tb = it.FindControl("TxtItem") as TextBox;
            if (tb == null) { continue; }
            string body = tb.Text == null ? string.Empty : tb.Text.Trim();
            if (body.Length == 0) { continue; }
            DropDownList ddl = it.FindControl("DDLDim") as DropDownList;
            string dim = (ddl == null || ddl.SelectedItem == null || ddl.SelectedValue == null)
                ? string.Empty : ddl.SelectedValue.Trim();
            rows.Add(new string[] { dim, body });
        }
        return LearnSite.Common.GaugeDim.ComposeLines(rows);
    }

    /// <summary>行编辑器：序号 + 维度下拉（只列当前启用的轴）+ 内容</summary>
    protected void RepItem_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
        {
            return;
        }
        string[] row = e.Item.DataItem as string[];
        if (row == null || row.Length < 2) { return; }

        Label lbl = e.Item.FindControl("LblNo") as Label;
        if (lbl != null) { lbl.Text = (e.Item.ItemIndex + 1).ToString(); }

        DropDownList ddl = e.Item.FindControl("DDLDim") as DropDownList;
        if (ddl != null)
        {
            ddl.Items.Clear();
            ddl.Items.Add(new ListItem("— 未归类 —", string.Empty));
            foreach (string ax in _axes)
            {
                ddl.Items.Add(new ListItem(ax, ax));
            }
            string dim = row[0] == null ? string.Empty : row[0].Trim();
            ListItem hit = ddl.Items.FindByValue(dim);
            if (hit != null)
            {
                ddl.SelectedIndex = ddl.Items.IndexOf(hit);
                ddl.CssClass = hit.Value.Length > 0 ? "gwz-msel" : "gwz-msel no-dim";
            }
            else
            {
                // 条目写的维度不在轴清单里（例如老师刚在设置页取消了勾选）→ 加进来并标黄，不静默丢掉
                ListItem extra = new ListItem(dim + "（不在轴清单）", dim);
                ddl.Items.Add(extra);
                ddl.SelectedIndex = ddl.Items.IndexOf(extra);
                ddl.CssClass = "gwz-msel no-dim";
            }
        }

        TextBox tb = e.Item.FindControl("TxtItem") as TextBox;
        if (tb != null) { tb.Text = row[1] == null ? string.Empty : row[1]; }

        // 行删除按钮：CommandArgument 用当前行号（回发时按行号删，其它行的输入由 CollectRows 保住）
        LinkButton del = e.Item.FindControl("LnkDel") as LinkButton;
        if (del != null) { del.CommandArgument = e.Item.ItemIndex.ToString(); }
    }

    /// <summary>
    /// 删除自定义条目的一行。
    /// 哪一侧由按钮的 CommandName 决定（delSelf / delPeer）—— 两个 Repeater 共用这个处理函数。
    /// </summary>
    protected void RepItem_Del(object sender, CommandEventArgs e)
    {
        bool isSelf = string.Equals(e.CommandName, "delSelf", StringComparison.OrdinalIgnoreCase);
        Repeater rep = isSelf ? RepSelf : RepPeer;
        Literal msg = isSelf ? LitSelfPickMsg : LitPeerPickMsg;

        int idx;
        if (!int.TryParse(Convert.ToString(e.CommandArgument), out idx)) { return; }

        // 必须先把当前页面上的输入读回来再删，否则其它行会被重新绑定冲掉
        List<string[]> rows = CollectRows(rep);
        if (idx >= 0 && idx < rows.Count) { rows.RemoveAt(idx); }
        if (rows.Count == 0) { rows.Add(new string[] { string.Empty, string.Empty }); }

        rep.DataSource = rows;
        rep.DataBind();

        if (msg != null)
        {
            msg.Text = Msg("ok", "已删除第 " + (idx + 1).ToString() + " 行。改完记得点下面的「保存配置」。");
        }
        RefreshPreviews();
    }

    /// <summary>
    /// 「选用该条量规」：把当前选中量规里的**全部**条目（连各自的素养维度）
    /// 批量追加到自定义条目，然后把模板下拉归零。
    ///
    /// 为什么必须归零：条目取数是「量规优先、自定义兜底」（GaugeItems.LoadItemsRaw），
    /// 只要 TselfGid &gt; 0，下面这些自定义条目就会被完全忽略 —— 不归零等于白追加。
    /// 代价是本学案与量规库**脱钩**（以后改量规库不影响它），这正是选用按钮的语义。
    /// </summary>
    protected void PickGauge_Click(object sender, EventArgs e)
    {
        bool isSelf = (sender == LnkPickSelf);
        DropDownList ddl = isSelf ? DDLSelfGid : DDLPeerGid;
        Repeater rep = isSelf ? RepSelf : RepPeer;
        Literal msg = isSelf ? LitSelfPickMsg : LitPeerPickMsg;

        int gid = SelGid(ddl);
        if (gid <= 0)
        {
            if (msg != null) { msg.Text = Msg("warn", "请先在左边选一个量规模板，再点「选用该条量规」。"); }
            RefreshPreviews();
            return;
        }

        List<string[]> tpl = TemplateItems(gid);
        if (tpl.Count == 0)
        {
            if (msg != null) { msg.Text = Msg("warn", "这个量规模板里没有任何条目。"); }
            RefreshPreviews();
            return;
        }

        List<string[]> rows = CollectRows(rep);
        int added = 0, skip = 0;
        foreach (string[] it in tpl)
        {
            if (FindRow(rows, it[0], it[1]) >= 0) { skip++; continue; }
            rows.Add(new string[] { it[0], it[1] });
            added++;
        }
        TrimEmptyTail(rows, 1);

        rep.DataSource = rows;
        rep.DataBind();

        ListItem noTpl = ddl.Items.FindByValue("0");
        if (noTpl != null) { ddl.ClearSelection(); noTpl.Selected = true; }

        if (msg != null)
        {
            msg.Text = Msg("ok", "已从量规模板追加 " + added.ToString() + " 条到自定义条目"
                + (skip > 0 ? "（" + skip.ToString() + " 条本来就在列表里，跳过）" : string.Empty)
                + "。「用量规模板」已重置为「不用模板」—— 条目以这里为准，多余的可以点 × 删掉。");
        }
        RefreshPreviews();
    }

    /// <summary>在行列表里找「维度 + 正文」完全相同的一行；没有返回 -1</summary>
    private static int FindRow(List<string[]> rows, string dim, string body)
    {
        for (int i = 0; i < rows.Count; i++)
        {
            if (rows[i][0] == dim && rows[i][1] == body) { return i; }
        }
        return -1;
    }

    /// <summary>去掉尾部多余的空行，至少留 keepEmpty 行空的（给老师补写）</summary>
    private static void TrimEmptyTail(List<string[]> rows, int keepEmpty)
    {
        int empties = 0;
        for (int i = rows.Count - 1; i >= 0; i--)
        {
            if (rows[i][1].Length > 0) { break; }
            empties++;
        }
        while (empties > keepEmpty && rows.Count > 0)
        {
            rows.RemoveAt(rows.Count - 1);
            empties--;
        }
    }

    /// <summary>
    /// 渲染模板预览块：
    ///   head = 「量规模板里的条目（N 条）—— …」那一行（后面紧跟「选用该条量规」按钮）
    ///   rows = 逐条列出模板条目（带维度标签 / 未归类标黄）
    ///   foot = 选用行为说明 + 「N 条没有素养类型」的提示
    /// gid=0（不用模板）或量规为空时整块隐藏。
    /// </summary>
    private static void BindGaugePreview(Panel pnl, Literal head, Literal rows, Literal foot, DropDownList ddl)
    {
        if (pnl == null || ddl == null) { return; }

        int gid = SelGid(ddl);
        List<string[]> list = TemplateItems(gid);
        if (gid <= 0 || list.Count == 0)
        {
            pnl.Visible = false;
            if (head != null) { head.Text = string.Empty; }
            if (rows != null) { rows.Text = string.Empty; }
            if (foot != null) { foot.Text = string.Empty; }
            return;
        }

        int noDim = 0;
        System.Text.StringBuilder rb = new System.Text.StringBuilder();
        foreach (string[] r in list)
        {
            if (r[0].Length > 0)
            {
                rb.Append("<div class=\"gwz-pv-row\"><span class=\"gwz-pv-dim ok\">")
                  .Append(Html(r[0]))
                  .Append("</span><span class=\"gwz-pv-text\">")
                  .Append(Html(r[1]))
                  .Append("</span></div>");
            }
            else
            {
                noDim++;
                rb.Append("<div class=\"gwz-pv-row\"><span class=\"gwz-pv-dim no\">请选择素养类型</span>")
                  .Append("<span class=\"gwz-pv-text\">")
                  .Append(Html(r[1]))
                  .Append("</span></div>");
            }
        }

        System.Text.StringBuilder fb = new System.Text.StringBuilder();
        fb.Append("<div class=\"gwz-pv-note\">点「选用该条量规」= 把这些条目<b>复制</b>到下面的自定义条目，")
          .Append("并把「用量规模板」重置为「不用模板」—— <b>复制之后与本量规脱钩</b>，")
          .Append("以后再改量规库不会影响本学案。不点则按「引用模板」，以模板为准、下面的自定义条目会被忽略。</div>");
        if (noDim > 0)
        {
            fb.Append("<div class=\"gwz-pv-foot\">其中 <b>")
              .Append(noDim.ToString())
              .Append("</b> 条没有素养类型 —— <b>不影响学生填写与计分</b>，只是不进雷达图。")
              .Append("可以在 <a href=\"gaugeitem.aspx?gid=")
              .Append(gid.ToString())
              .Append("\" target=\"_blank\">量规项管理</a> 里补上（选完保存即可）。</div>");
        }

        pnl.Visible = true;
        if (head != null)
        {
            head.Text = "量规模板里的条目（" + list.Count.ToString()
                + " 条）—— 不点右边按钮时以模板为准，下面的自定义条目会被忽略";
        }
        if (rows != null) { rows.Text = rb.ToString(); }
        if (foot != null) { foot.Text = fb.ToString(); }
    }

    /// <summary>读量规库条目（原文，保留【维度】前缀）→ 「维度 + 正文」序列</summary>
    private static List<string[]> TemplateItems(int gid)
    {
        List<string[]> list = new List<string[]>();
        if (gid <= 0) { return list; }
        try
        {
            DataSet ds = new LearnSite.BLL.GaugeItem().GetListMgid(gid.ToString());
            if (ds != null && ds.Tables.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    string mitem = row["Mitem"] == null ? string.Empty : row["Mitem"].ToString().Trim();
                    if (mitem.Length == 0) { continue; }
                    string body;
                    string dim = LearnSite.Common.GaugeDim.ParseTag(mitem, out body);
                    if (body.Length == 0) { continue; }
                    list.Add(new string[] { dim, body });
                }
            }
        }
        catch
        {
            // 量规读不到 → 当作空模板（预览隐藏、选用按钮不出现），不抛给页面
        }
        return list;
    }

    /// <summary>量规下拉变了 → 刷新对应的模板预览（AutoPostBack）</summary>
    protected void DDLGid_Changed(object sender, EventArgs e)
    {
        RefreshPreviews();
    }

    /// <summary>刷新两侧的模板预览（含「选用该条量规」按钮所在的整块）</summary>
    private void RefreshPreviews()
    {
        BindGaugePreview(PnlSelfPv, LitSelfPvHead, LitSelfPvRows, LitSelfPvFoot, DDLSelfGid);
        BindGaugePreview(PnlPeerPv, LitPeerPvHead, LitPeerPvRows, LitPeerPvFoot, DDLPeerGid);
    }

    /// <summary>回发时把当前页面上已填的行原样收集（含空行），免得重新绑定时丢输入</summary>
    private static List<string[]> CollectRows(Repeater rep)
    {
        List<string[]> rows = new List<string[]>();
        foreach (RepeaterItem it in rep.Items)
        {
            TextBox tb = it.FindControl("TxtItem") as TextBox;
            DropDownList ddl = it.FindControl("DDLDim") as DropDownList;
            string body = tb == null || tb.Text == null ? string.Empty : tb.Text.Trim();
            string dim = (ddl == null || ddl.SelectedItem == null || ddl.SelectedValue == null)
                ? string.Empty : ddl.SelectedValue.Trim();
            rows.Add(new string[] { dim, body });
        }
        return rows;
    }

    protected void BtnAddSelf_Click(object sender, EventArgs e)
    {
        List<string[]> rows = CollectRows(RepSelf);
        rows.Add(new string[] { string.Empty, string.Empty });
        RepSelf.DataSource = rows;
        RepSelf.DataBind();
        RefreshPreviews();
    }

    protected void BtnAddPeer_Click(object sender, EventArgs e)
    {
        List<string[]> rows = CollectRows(RepPeer);
        rows.Add(new string[] { string.Empty, string.Empty });
        RepPeer.DataSource = rows;
        RepPeer.DataBind();
        RefreshPreviews();
    }

    /// <summary>textarea → 条目列表（一行一条，去空行、压掉换行符）</summary>
    private static List<string> ItemsOf(string text)
    {
        List<string> list = new List<string>();
        if (string.IsNullOrEmpty(text)) { return list; }
        foreach (string line in text.Replace("\r\n", "\n").Replace("\r", "\n").Split('\n'))
        {
            string v = (line ?? string.Empty).Trim();
            if (v.Length > 0) { list.Add(v); }
        }
        return list;
    }

    /// <summary>条目列表 → 存库格式（\n 分隔，与 GaugeSetup/GaugeItems 的解析口径一致）</summary>
    private static string Join(List<string> list)
    {
        if (list == null || list.Count == 0) { return string.Empty; }
        return string.Join("\n", list.ToArray());
    }

    private static string Title(LearnSite.Model.ListMenu m)
    {
        if (m == null || m.Ltitle == null || m.Ltitle.Trim().Length == 0) { return "本课评价"; }
        return m.Ltitle.Trim();
    }

    private static string Msg(string kind, string text)
    {
        return "<div class=\"gwz-msg is-" + kind + "\">" + Html(text) + "</div>";
    }

    private static string Html(string s)
    {
        return s == null ? string.Empty : System.Web.HttpUtility.HtmlEncode(s);
    }
}
