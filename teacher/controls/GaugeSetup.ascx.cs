using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

/// <summary>
/// 环节评价配置控件（学生自评）
/// 用 ListMenu.Lid 作为关联键写入 GaugeTask，因此任何环节类型都适用。
/// 用法：
///   1) 页首注册  <%@ Register Src="~/teacher/controls/GaugeSetup.ascx" TagName="GaugeSetup" TagPrefix="ucGauge" %>
///   2) 放到「评价标准」之后  <ucGauge:GaugeSetup ID="ctlGauge" runat="server" />
///   3) 建好 ListMenu 拿到 Lid 后  ctlGauge.SaveTo(lid, mcid, ltype, mid);
/// </summary>
public partial class teacher_controls_GaugeSetup : System.Web.UI.UserControl
{
    private const string VS_ITEMS = "gsItems";
    private const int DEFAULT_ROWS = 3;

    /// <summary>
    /// 待回填的环节 Lid。
    /// 页面 Page_Load 先于用户控件 Page_Load 执行，而量规下拉要到控件 Page_Load
    /// 才绑定，所以 LoadFrom 只登记 lid，真正的回填延后到控件 Page_Load 里做，
    /// 否则会被紧随其后的「初始化 3 个空行 / 重建下拉」覆盖掉。
    /// </summary>
    private int _pendingLoadLid;
    private bool _hasPendingLoad;

    /// <summary>开关是否开启（供标记里的内联表达式输出初始状态）</summary>
    protected bool SelfOnNow
    {
        get { return CheckSelf.Checked; }
    }

    /// <summary>
    /// 数据库尚未升级时的引导提示（内联表达式输出）。
    /// GaugeTask 表由 upgrade.aspx 的 1.9.2.3 迁移创建；缺表时保存会被静默跳过，
    /// 这里明确提示并提供升级入口，避免用户以为是功能坏了。
    /// </summary>
    protected string UpgradeHintHtml
    {
        get
        {
            if (LearnSite.DAL.GaugeTask.TableReady)
            {
                return string.Empty;
            }
            return "<div class=\"gauge-setup-upgrade\">"
                 + "<span class=\"gauge-setup-upgrade__tag\">待升级</span>"
                 + "<span>评价数据表 <code>GaugeTask</code> 尚未创建，这里的配置暂时无法保存。"
                 + "请先运行一次 <a href=\"../upgrade.aspx\" target=\"_blank\">数据库升级</a>。</span>"
                 + "</div>";
        }
    }

    private List<string> ItemList
    {
        get
        {
            if (ViewState[VS_ITEMS] == null)
            {
                ViewState[VS_ITEMS] = new List<string>();
            }
            return (List<string>)ViewState[VS_ITEMS];
        }
        set { ViewState[VS_ITEMS] = value; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindGauge();
            if (!_hasPendingLoad)
            {
                // 没有外部回填时才铺默认空行；有回填则由 ApplyLoadFromDb 决定行数
                List<string> init = new List<string>();
                for (int i = 0; i < DEFAULT_ROWS; i++)
                {
                    init.Add(string.Empty);
                }
                ItemList = init;
            }
        }

        if (_hasPendingLoad)
        {
            ApplyLoadFromDb(_pendingLoadLid);
            _hasPendingLoad = false;
        }

        RebuildItems();
    }

    /// <summary>绑定量规库（项目模板）。第 0 项为「不用模板」。</summary>
    private void BindGauge()
    {
        DDLSelfGid.Items.Clear();
        DDLSelfGid.Items.Add(new ListItem("不用模板（只用下面的自定义单项）", "0"));

        int hid = new LearnSite.Model.TeaCook().Hid;
        try
        {
            LearnSite.BLL.Gauge gbll = new LearnSite.BLL.Gauge();
            DataTable dt = gbll.GetListGauge(hid);
            if (dt != null)
            {
                foreach (DataRow row in dt.Rows)
                {
                    string gid = row["Gid"] == null ? string.Empty : row["Gid"].ToString();
                    string gtitle = row["Gtitle"] == null ? string.Empty : row["Gtitle"].ToString();
                    if (gid == string.Empty || gid == "0")
                    {
                        continue;
                    }
                    DDLSelfGid.Items.Add(new ListItem(gtitle, gid));
                }
            }
        }
        catch
        {
            // 量规库读取失败不影响环节保存，退化为「不用模板」
        }
    }

    /// <summary>
    /// 把当前行编辑器里的内容读回成「维度 + 正文」序列。
    /// 正文里的换行会被压成空格（一条一行，不能带换行）。
    /// </summary>
    private List<string[]> ReadRows()
    {
        List<string[]> list = new List<string[]>();
        foreach (Control row in PhItems.Controls)
        {
            TextBox tb = null;
            DropDownList dd = null;
            foreach (Control child in row.Controls)
            {
                if (child is TextBox) { tb = (TextBox)child; }
                else if (child is DropDownList) { dd = (DropDownList)child; }
            }
            string body = tb == null ? string.Empty
                : (tb.Text ?? string.Empty).Replace("\r", " ").Replace("\n", " ").Trim();
            string dim = (dd == null || dd.SelectedValue == null) ? string.Empty : dd.SelectedValue.Trim();
            list.Add(new string[] { dim, body });
        }
        return list;
    }

    /// <summary>
    /// 「维度 + 正文」序列 → ItemList 用的合成行（【维度】正文）。
    /// 空行保留为空串 —— 行数不能变，否则回发时控件对不上。
    /// </summary>
    private static List<string> RowsToLines(List<string[]> rows)
    {
        List<string> lines = new List<string>();
        foreach (string[] r in rows)
        {
            if (r[1].Length > 0)
            {
                lines.Add(LearnSite.Common.GaugeDim.Compose(r[0], r[1]));
            }
            else
            {
                lines.Add(string.Empty);
            }
        }
        return lines;
    }

    /// <summary>读量规库条目（原文，保留【维度】前缀）→「维度 + 正文」序列</summary>
    private static List<string[]> TemplateRows(int gid)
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
            // 量规读不到 → 当作空模板
        }
        return list;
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

    private static string Msg(string kind, string text)
    {
        string s = text == null ? string.Empty : System.Web.HttpUtility.HtmlEncode(text);
        return "<div class=\"gauge-setup-msg is-" + kind + "\">" + s + "</div>";
    }

    /// <summary>
    /// 按 ItemList 重建输入行（每次请求都要建，行数一致才能保住输入）。
    /// 每行 = 序号 + 素养维度下拉 + 正文输入框 + 删除按钮；
    /// 维度从合成行的【…】前缀里拆出来，正文不含前缀 —— 与整课评价配置页同一套结构。
    /// </summary>
    private void RebuildItems()
    {
        PhItems.Controls.Clear();
        List<string> list = ItemList;
        List<string> axes = LearnSite.Common.GaugeDim.Axes();

        for (int i = 0; i < list.Count; i++)
        {
            string body;
            string dim = LearnSite.Common.GaugeDim.ParseTag(list[i], out body);

            Panel row = new Panel();
            row.CssClass = "gauge-item-row";

            Literal no = new Literal();
            no.Text = "<span class=\"gauge-item-no\">" + (i + 1) + ".</span>";
            row.Controls.Add(no);

            DropDownList dd = new DropDownList();
            dd.ID = "gsDim" + i;
            dd.CssClass = "gauge-item-dim";
            dd.Items.Add(new ListItem("— 未归类 —", string.Empty));
            for (int k = 0; k < axes.Count; k++)
            {
                dd.Items.Add(new ListItem(axes[k], axes[k]));
            }
            ListItem hit = dd.Items.FindByValue(dim);
            if (hit != null)
            {
                dd.SelectedIndex = dd.Items.IndexOf(hit);
            }
            else if (dim.Length > 0)
            {
                // 条目写的维度不在轴清单里（老师刚在设置页取消了勾选）→ 加进来并标黄，不静默丢掉
                ListItem extra = new ListItem(dim + "（不在轴清单）", dim);
                dd.Items.Add(extra);
                dd.SelectedIndex = dd.Items.IndexOf(extra);
                dd.CssClass = "gauge-item-dim no-dim";
            }
            row.Controls.Add(dd);

            TextBox tb = new TextBox();
            tb.ID = "gsItem" + i;
            tb.CssClass = "gauge-item-input";
            tb.MaxLength = 100;
            tb.Attributes["placeholder"] = "例如：能对照流程图讲清自己的算法";
            tb.Text = body;
            row.Controls.Add(tb);

            LinkButton del = new LinkButton();
            del.ID = "gsDel" + i;
            del.CssClass = "gauge-item-del";
            del.Text = "×";
            del.ToolTip = "删除这一项";
            del.CausesValidation = false;
            del.CommandArgument = i.ToString();
            del.Command += new CommandEventHandler(ItemDel_Command);
            row.Controls.Add(del);

            PhItems.Controls.Add(row);
        }
    }

    protected void BtnAddItem_Click(object sender, EventArgs e)
    {
        List<string[]> rows = ReadRows();
        rows.Add(new string[] { string.Empty, string.Empty });
        ItemList = RowsToLines(rows);
        RebuildItems();
        LitPickMsg.Text = string.Empty;
    }

    protected void ItemDel_Command(object sender, CommandEventArgs e)
    {
        int idx;
        if (!int.TryParse(Convert.ToString(e.CommandArgument), out idx))
        {
            return;
        }
        List<string[]> rows = ReadRows();
        if (idx >= 0 && idx < rows.Count)
        {
            rows.RemoveAt(idx);
        }
        if (rows.Count == 0)
        {
            rows.Add(new string[] { string.Empty, string.Empty });
        }
        ItemList = RowsToLines(rows);
        RebuildItems();
    }

    /// <summary>
    /// 「选用该条量规」：把选中量规里的**全部**条目（连各自的素养维度）批量追加到自定义单项，
    /// 然后把模板下拉归零。
    ///
    /// 为什么必须归零：条目取数是「量规优先、自定义兜底」（GaugeItems.LoadItemsRaw），
    /// 只要 TselfGid &gt; 0，下面这些自定义单项就会被完全忽略 —— 不归零等于白追加。
    /// 代价是本环节与量规库**脱钩**（以后改量规库不影响它），这正是选用按钮的语义。
    /// </summary>
    protected void PickGauge_Click(object sender, EventArgs e)
    {
        int gid = SelfGid;
        if (gid <= 0)
        {
            LitPickMsg.Text = Msg("warn", "请先在左边选一个量规模板，再点「选用该条量规」。");
            return;
        }

        List<string[]> tpl = TemplateRows(gid);
        if (tpl.Count == 0)
        {
            LitPickMsg.Text = Msg("warn", "这个量规模板里没有任何条目。");
            return;
        }

        List<string[]> rows = ReadRows();
        int added = 0, skip = 0;
        foreach (string[] it in tpl)
        {
            if (FindRow(rows, it[0], it[1]) >= 0) { skip++; continue; }
            rows.Add(new string[] { it[0], it[1] });
            added++;
        }
        TrimEmptyTail(rows, 1);
        ItemList = RowsToLines(rows);

        ListItem noTpl = DDLSelfGid.Items.FindByValue("0");
        if (noTpl != null)
        {
            DDLSelfGid.ClearSelection();
            noTpl.Selected = true;
        }

        RebuildItems();
        LitPickMsg.Text = Msg("ok", "已从量规模板追加 " + added.ToString() + " 条到自定义单项"
            + (skip > 0 ? "（" + skip.ToString() + " 条本来就在列表里，跳过）" : string.Empty)
            + "。「自评标准」已重置为「不用模板」—— 条目以这里为准，多余的可以点 × 删掉。");
    }

    #region 对外接口

    /// <summary>自评开关是否开启</summary>
    public bool SelfOn
    {
        get { return CheckSelf.Checked; }
    }

    /// <summary>自评引用的量规 Gid，0 表示不用模板</summary>
    public int SelfGid
    {
        get
        {
            int gid;
            if (int.TryParse(DDLSelfGid.SelectedValue, out gid))
            {
                return gid;
            }
            return 0;
        }
    }

    /// <summary>
    /// 自定义单项，一行一条（已去掉空行、剔除换行符，并拼上素养维度前缀）。
    /// v23 起写库存的是「【维度】正文」—— 与整课评价配置页格式完全一致，
    /// 取数层（GaugeCidReport）据此把环节自评也算进素养雷达图。
    /// </summary>
    public string SelfItems
    {
        get { return LearnSite.Common.GaugeDim.ComposeLines(ReadRows()); }
    }

    /// <summary>
    /// 保存自评配置。lid 必须已经生成（先 ListMenu.Add 再调用）。
    /// 开关关闭时不写库，改为删除该环节已有配置。
    /// </summary>
    /// <summary>
    /// 可空 int 归一化（ListMenu 的 Lcid / Ltype / Lxid 在模型里都是 int?，
    /// 调用页直接传进来，故这里统一用 int? 接收，null 视为 0）
    /// </summary>
    private static int Nz(int? v)
    {
        return v.HasValue ? v.Value : 0;
    }

    /// <summary>
    /// 保存自评配置。lid 必须已经生成（先 ListMenu.Add 再调用）。
    /// 开关关闭时不写库，改为删除该环节已有配置。
    /// 参数用 int? 接收，兼容页面里 ListMenu.Ltype 等可空字段。
    /// </summary>
    public void SaveTo(int? lid, int? cid, int? ltype, int? mid)
    {
        SaveTo(lid, cid, ltype, mid, 0);
    }

    public void SaveTo(int? lid, int? cid, int? ltype, int? mid, int? hid)
    {
        int lidV = Nz(lid);
        if (lidV <= 0)
        {
            return;
        }

        LearnSite.BLL.GaugeTask tbll = new LearnSite.BLL.GaugeTask();

        if (!SelfOn)
        {
            // 关掉即视为不评价；清掉该环节配置，避免残留旧设置
            tbll.DeleteByLid(lidV);
            return;
        }

        int hidV = Nz(hid);
        if (hidV <= 0)
        {
            try
            {
                hidV = new LearnSite.Model.TeaCook().Hid;
            }
            catch
            {
                hidV = 0;
            }
        }

        int term = 0;
        try
        {
            int.TryParse(LearnSite.Common.XmlHelp.GetTerm(), out term);
        }
        catch
        {
            term = 0;
        }

        LearnSite.Model.GaugeTask model = new LearnSite.Model.GaugeTask();
        model.Tlid = lidV;
        model.Tcid = Nz(cid);
        model.Tltype = Nz(ltype);
        model.Tmid = Nz(mid);
        model.Thid = hidV;
        model.Tterm = term;
        model.Tself = true;
        model.TselfGid = SelfGid;
        model.TselfItems = SelfItems;
        tbll.SaveByLid(model);
    }

    /// <summary>
    /// 编辑页回填（按环节 Lid 取配置）。
    /// 只登记待回填的 lid；真正读取延后到控件 Page_Load，
    /// 因为调用方页面此刻还不能保证量规下拉已绑定。
    /// </summary>
    public void LoadFrom(int? lid)
    {
        int lidV = Nz(lid);
        if (lidV <= 0)
        {
            return;
        }
        _pendingLoadLid = lidV;
        _hasPendingLoad = true;
    }

    /// <summary>
    /// 从数据库把配置填进控件（在控件 Page_Load 末尾调用，此时量规下拉已绑定）。
    /// GaugeTask 表缺失时 DAL 会返回 null，这里直接跳过，页面不报错。
    /// </summary>
    private void ApplyLoadFromDb(int lidV)
    {
        LearnSite.Model.GaugeTask model = new LearnSite.BLL.GaugeTask().GetModelByLid(lidV);
        if (model == null)
        {
            return;
        }

        CheckSelf.Checked = model.Tself.HasValue && model.Tself.Value;

        int gid = model.TselfGid.HasValue ? model.TselfGid.Value : 0;
        ListItem hit = DDLSelfGid.Items.FindByValue(gid.ToString());
        if (hit != null)
        {
            DDLSelfGid.ClearSelection();
            hit.Selected = true;
        }

        List<string> list = new List<string>();
        string raw = model.TselfItems ?? string.Empty;
        foreach (string line in raw.Split('\n'))
        {
            string v = (line ?? string.Empty).Replace("\r", string.Empty).Trim();
            if (v.Length > 0)
            {
                list.Add(v);
            }
        }
        if (list.Count == 0)
        {
            list.Add(string.Empty);
        }
        ItemList = list;
    }

    /// <summary>
    /// 由 学案 Cid + 环节类型 + 环节内容 id 反查 ListMenu.Lid。
    /// 编辑页大多只带 mcid/mid，用它才能定位到同一环节的评价配置。
    /// </summary>
    public int ResolveLid(int? cid, int? ltype, int? lxid)
    {
        int cidV = Nz(cid);
        int ltypeV = Nz(ltype);
        int lxidV = Nz(lxid);
        if (cidV <= 0 || ltypeV <= 0)
        {
            return 0;
        }
        try
        {
            List<LearnSite.Model.ListMenu> list = new LearnSite.BLL.ListMenu()
                .GetModelList("Lcid=" + cidV + " and Ltype=" + ltypeV + " and Lxid=" + lxidV);
            if (list != null && list.Count > 0)
            {
                return list[0].Lid;
            }
        }
        catch
        {
            // 查不到就当作未配置
        }
        return 0;
    }

    /// <summary>编辑页保存（无 lid 参数时用学案 + 环节反查）</summary>
    public void SaveByLxid(int? cid, int? ltype, int? lxid)
    {
        SaveTo(ResolveLid(cid, ltype, lxid), cid, ltype, lxid);
    }

    /// <summary>编辑页回填（无 lid 参数时用学案 + 环节反查）</summary>
    public void LoadByLxid(int? cid, int? ltype, int? lxid)
    {
        LoadFrom(ResolveLid(cid, ltype, lxid));
    }

    #endregion
}
