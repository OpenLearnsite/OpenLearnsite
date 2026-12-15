using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Teacher_pointadmin : System.Web.UI.Page
{
    private readonly LearnSite.Bll.Point pbll = new LearnSite.Bll.Point();
    private string flash = "";
    private bool flashOk = true;

    private string Tab
    {
        get
        {
            string t = (Request.QueryString["tab"] == null ? "" : Request.QueryString["tab"]).Trim().ToLower();
            if (t != "config" && t != "goods" && t != "game" && t != "tickets") { t = "overview"; }
            return t;
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!LearnSite.Common.CookieHelp.IsTeacherLogin())
        {
            Response.Redirect("~/index.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }

        // 「编辑游戏」面板默认隐藏；回发时要先恢复可见，否则按钮事件不会触发
        if (!string.IsNullOrEmpty(Request.QueryString["edit"]))
        {
            PanelEditGame.Visible = true;
        }
        // 「添加游戏」面板默认隐藏；回发时要先恢复可见，否则按钮事件不会触发
        if (string.Equals(Request.QueryString["add"], "1", StringComparison.Ordinal))
        {
            PanelAddGame.Visible = true;
            PanelAddForm.Visible = true;
        }

        if (!IsPostBack)
        {
            HandleActions();
            Render();
        }
    }

    private void HandleActions()
    {
        string del = Request.QueryString["del"];
        string toggle = Request.QueryString["toggle"];
        string pass = Request.QueryString["pass"];
        string reject = Request.QueryString["reject"];

        if (!string.IsNullOrEmpty(del))
        {
            int id;
            if (int.TryParse(del, out id) && id > 0)
            {
                pbll.DeleteItem(id);
                flash = "已删除商品（有兑换记录的商品会保留）。";
            }
        }
        if (!string.IsNullOrEmpty(toggle))
        {
            int id, to;
            int.TryParse(toggle, out id);
            int.TryParse(Request.QueryString["to"], out to);
            LearnSite.Model.PointItem item = pbll.Item(id);
            if (item != null)
            {
                item.Status = (byte)(to == 1 ? 1 : 0);
                pbll.SaveItem(item);
                flash = to == 1 ? "商品已上架。" : "商品已下架。";
            }
        }
        if (!string.IsNullOrEmpty(pass) || !string.IsNullOrEmpty(reject))
        {
            int exId;
            bool ok = int.TryParse(string.IsNullOrEmpty(pass) ? reject : pass, out exId) && exId > 0;
            if (ok)
            {
                bool isPass = !string.IsNullOrEmpty(pass);
                if (pbll.Audit(exId, isPass, "teacher"))
                {
                    flash = isPass ? "已通过并标记为已发放。" : "已取消兑换并原路退回积分。";
                }
                else { flash = "审核失败，记录可能已被处理。"; flashOk = false; }
            }
        }
    }

    private void Render()
    {
        string tab = Tab;
        TabOverview.CssClass = tab == "overview" ? "on" : "";
        TabConfig.CssClass = tab == "config" ? "on" : "";
        TabGoods.CssClass = tab == "goods" ? "on" : "";
        TabGame.CssClass = tab == "game" ? "on" : "";
        TabTickets.CssClass = tab == "tickets" ? "on" : "";

        PanelOverview.Visible = tab == "overview";
        PanelConfig.Visible = tab == "config";
        PanelGoods.Visible = tab == "goods";
        PanelGame.Visible = tab == "game";
        PanelTickets.Visible = tab == "tickets";

        try
        {
            BindKpi();
            if (tab == "overview") { BindOverview(); }
            else if (tab == "config") { BindConfig(); }
            else if (tab == "goods") { BindGoods(); }
            else if (tab == "game") { BindGame(); }
            else { BindTickets(); }
        }
        catch (Exception ex)
        {
            flash = "加载失败：" + ex.Message;
            flashOk = false;
        }

        if (flash.Length > 0)
        {
            LitMsg.Text = "<div class=\"pa-msg " + (flashOk ? "ok" : "err") + "\">" + HttpUtility.HtmlEncode(flash) + "</div>";
        }
    }

    // ─────────── 顶部 KPI ───────────

    private void BindKpi()
    {
        DataTable cfg = pbll.ConfigTable();
        DateTime last = DateTime.MinValue;
        if (cfg != null)
        {
            foreach (DataRow r in cfg.Rows)
            {
                if (r["Updated"] != DBNull.Value)
                {
                    DateTime d = Convert.ToDateTime(r["Updated"]);
                    if (d > last) { last = d; }
                }
            }
        }

        LitKpiVer.Text = "v2.0";
        LitKpiVerTime.Text = (last == DateTime.MinValue ? "尚无修改记录" : last.ToString("MM-dd HH:mm") + " 更新");

        LitKpiEarn.Text = pbll.TodayEarnedAll().ToString();
        LitKpiRows.Text = pbll.StatTodayLedger().ToString() + " 笔流水";

        int items = pbll.StatItems();
        LitKpiItems.Text = items.ToString() + " <small>件</small>";
        int gameItems = 0;
        List<LearnSite.Model.PointItem> all = pbll.Items(false);
        foreach (LearnSite.Model.PointItem m in all) { if (m.ItemType == "game_time") { gameItems++; } }
        LitKpiItemsNote.Text = "游戏类 " + gameItems.ToString() + " 件";

        int tickets = pbll.StatTicketsToday();
        LitKpiTickets.Text = tickets.ToString() + " <small>次</small>";
        LitKpiTicketNote.Text = "每节上限 " + LearnSite.Common.PointEngine.IntCfg("GamePerSession", 2).ToString() + " 次";
    }

    // ─────────── 概览 ───────────

    private void BindOverview()
    {
        DataTable dt = pbll.TopBoard(8);
        StringBuilder sb = new StringBuilder();
        if (dt == null || dt.Rows.Count == 0)
        {
            sb.Append("<div class=\"pa-empty\">还没有学生积分数据。</div>");
        }
        else
        {
            int i = 1;
            foreach (DataRow r in dt.Rows)
            {
                string cls = i == 1 ? " g1" : (i == 2 ? " g2" : (i == 3 ? " g3" : ""));
                sb.Append("<div class=\"pa-rank\"><span class=\"no").Append(cls).Append("\">").Append(i.ToString())
                  .Append("</span><span class=\"nm\">").Append(HttpUtility.HtmlEncode(Convert.ToString(r["Sname"])))
                  .Append("<small>").Append(Convert.ToString(r["Sgrade"])).Append(" 年 ").Append(Convert.ToString(r["Sclass"]))
                  .Append(" 班</small></span><b>").Append(Convert.ToString(r["Balance"])).Append("</b></div>");
                i++;
            }
        }
        LitBoard.Text = sb.ToString();

        // 规则开关摘要
        StringBuilder sw = new StringBuilder();
        AppendSwitch(sw, "启用积分系统", CfgBool("EnablePoints", true));
        AppendSwitch(sw, "积分商店", CfgBool("EnableShop", true));
        AppendSwitch(sw, "课堂扣分", CfgBool("EnableDeduct", true));
        AppendSwitch(sw, "班级排名", CfgBool("EnableClassRank", true));
        AppendSwitch(sw, "周排行榜奖励", CfgBool("BoardReward"));
        sw.Append("<div class=\"pa-mini\"><span>每日获得上限</span><b>")
          .Append(LearnSite.Common.PointEngine.IntCfg("DailyEarnCap", 50).ToString()).Append(" 分</b></div>");
        sw.Append("<div class=\"pa-mini\"><span>等级 / 来源分值</span><span class=\"pa-badge sky\">可配置</span></div>");
        LitSwitchSummary.Text = sw.ToString();

        // 兑换审核（最多 6 条）
        List<LearnSite.Model.PointExchangeItem> list = pbll.PendingExchanges();
        StringBuilder au = new StringBuilder();
        if (list.Count == 0)
        {
            au.Append("<div class=\"pa-empty\">没有待审核的兑换。</div>");
        }
        else
        {
            int n = 0;
            foreach (LearnSite.Model.PointExchangeItem m in list)
            {
                au.Append("<div class=\"pa-audit\"><span class=\"ic\">").Append(string.IsNullOrEmpty(m.Icon) ? "🎁" : m.Icon)
                  .Append("</span><div class=\"info\"><b>").Append(HttpUtility.HtmlEncode(m.ItemName)).Append("</b><small>")
                  .Append(HttpUtility.HtmlEncode(m.Sname)).Append(" · ").Append(m.Cost.ToString()).Append(" 积分</small></div>")
                  .Append("<a class=\"pa-btn sm green\" href=\"pointadmin.aspx?tab=overview&pass=").Append(m.ExId.ToString()).Append("\">通过</a>")
                  .Append("<a class=\"pa-btn sm gray\" href=\"pointadmin.aspx?tab=overview&reject=").Append(m.ExId.ToString())
                  .Append("\" onclick=\"return confirm('取消兑换并退回积分？');\">取消</a></div>");
                n++;
            }
            if (n > 0)
            {
                au.Append("<div class=\"foot-note\">共 ").Append(n.ToString()).Append(" 条待处理</div>");
            }
        }
        LitAuditMini.Text = au.ToString();
    }

    private void AppendSwitch(StringBuilder sb, string label, bool on)
    {
        sb.Append("<div class=\"pa-mini\"><span>").Append(label).Append("</span><span class=\"pa-badge")
          .Append(on ? "" : " off").Append("\">").Append(on ? "已开启" : "已关闭").Append("</span></div>");
    }

    private bool CfgBool(string key)
    {
        return CfgBool(key, false);
    }

    private bool CfgBool(string key, bool defaultValue)
    {
        string v = CfgValue(key);
        if (v.Length == 0) { return defaultValue; }
        return v == "1" || string.Equals(v, "true", StringComparison.OrdinalIgnoreCase);
    }

    private string CfgValue(string key)
    {
        DataTable cfg = pbll.ConfigTable();
        if (cfg != null)
        {
            foreach (DataRow r in cfg.Rows)
            {
                if (Convert.ToString(r["CfgKey"]) == key) { return Convert.ToString(r["CfgValue"]); }
            }
        }
        return "";
    }

    // ─────────── 规则参数 ───────────

    /// <summary>一行里的一个分值格：一个参数 = 一个输入框或开关。</summary>
    private class CfgCell
    {
        public string Label;
        public string Key;
        public string Hint;
        public bool IsSw;
        public string Unit;
    }

    /// <summary>按来源合并的一行：来源 / 行为（多个） / 分值（多个） / 上限。</summary>
    private class CfgRow
    {
        public string Group;
        public string Hint;
        public List<CfgCell> Cells = new List<CfgCell>();
    }

    private static CfgCell Num(string label, string key, string unit, string hint)
    {
        CfgCell c = new CfgCell();
        c.Label = label;
        c.Key = key;
        c.Hint = hint;
        c.IsSw = false;
        c.Unit = unit;
        return c;
    }

    private static CfgCell Sw(string label, string key, string hint)
    {
        CfgCell c = new CfgCell();
        c.Label = label;
        c.Key = key;
        c.Hint = hint;
        c.IsSw = true;
        c.Unit = "";
        return c;
    }

    private static CfgRow Row(string group, string hint, params CfgCell[] cells)
    {
        CfgRow r = new CfgRow();
        r.Group = group;
        r.Hint = hint;
        r.Cells.AddRange(cells);
        return r;
    }

    private static List<CfgRow> TopRows()
    {
        List<CfgRow> l = new List<CfgRow>();
        l.Add(Row("总开关", "任一关闭立即生效，不回算历史",
            Sw("启用积分系统", "EnablePoints", "1 开 / 0 关，关掉后不再产生流水且商店隐藏"),
            Sw("启用积分商店", "EnableShop", "只关商店，不影响获得"),
            Sw("启用课堂扣分", "EnableDeduct", "课堂违纪是否扣积分"),
            Sw("启用班级排名", "EnableClassRank", "关闭后学生积分页隐藏班级排名")));
        l.Add(Row("上限", "超出不再入账；下限避免出现负分",
            Num("单日获得上限", "DailyEarnCap", "分", "学生每天最多获得多少分"),
            Num("扣分后余额下限", "DailyFloor", "分", "扣到下限就不再扣，避免负分")));
        return l;
    }

    private static List<CfgRow> EarnRows()
    {
        List<CfgRow> l = new List<CfgRow>();
        l.Add(Row("课堂表现", "每日最多计入 10 次",
            Num("抽问答对", "AttitudeCorrect", "分", ""), Num("答得不错", "AttitudeGood", "分", ""), Num("有思路", "AttitudeIdea", "分", "")));
        l.Add(Row("学案环节", "每环节只发 1 次，作品类环节不发",
            Num("完成 1 个环节", "LessonStep", "分", ""), Num("整课完成", "LessonDone", "分", "")));
        l.Add(Row("总评分", "每课只取最高一档",
            Num("优秀", "GradeExcellent", "分", ""), Num("良好", "GradeGood", "分", ""), Num("合格", "GradePass", "分", "")));
        l.Add(Row("作品档位", "E 档与未批改不发分",
            Num("G", "WorkG", "分", ""), Num("A", "WorkA", "分", ""), Num("B", "WorkB", "分", ""),
            Num("C", "WorkC", "分", ""), Num("D", "WorkD", "分", ""), Num("E", "WorkE", "分", "")));
        l.Add(Row("打字", "同一课只取高的一项",
            Num("完成课程", "TypeLessonDone", "分", ""), Num("课程优秀", "TypeExcellent", "分", ""), Num("每日首练", "TypeFirst", "分", "")));
        l.Add(Row("签到", "按自然日只发 1 次", Num("每日签到", "SignIn", "分", "")));
        l.Add(Row("课件学习", "停留时长与操作次数同时达标，才算有效学习",
            Num("有效停留", "WareStudySeconds", "秒", "页面可见且持续有操作"),
            Num("有效操作", "WareStudyOps", "次", "鼠标 / 键盘 / 滚动")));
        l.Add(Row("排行榜", "每周全班排名：前 10 名 5 分，11~20 名 3 分，其余打过字的 1 分", Sw("周打字榜奖励", "BoardReward", "")));
        return l;
    }

    private static List<CfgRow> TypeRows()
    {
        List<CfgRow> l = new List<CfgRow>();
        l.Add(Row("优秀线", "", Num("英文优秀速度线", "TypeWpmEn", "WPM", "达到后判定该课为课程优秀"),
            Num("拼音优秀速度线", "TypeWpmZh", "字/分", "达到后判定该课为课程优秀"),
            Num("入门优秀速度线", "TypeWpmLearn", "WPM", "朗读课 / 入门课的优秀线")));
        return l;
    }

    private static List<CfgRow> ShopRows()
    {
        List<CfgRow> l = new List<CfgRow>();
        l.Add(Row("商店", "", Num("全局价格系数", "ShopPriceFactor", "倍", "实付 = 原价 × 系数，一键调价"),
            Sw("实物兑换需审核", "PhysicalNeedAudit", "关闭则实物兑换即完成，不进入审核")));
        l.Add(Row("游戏", "", Num("单次游戏时长", "GameMinutes", "分钟", "商品可单独覆盖"),
            Num("每节课兑换次数", "GamePerSession", "次", "按班级 + 节次计")));
        return l;
    }

    private void BindConfig()
    {
        DataTable cfg = pbll.ConfigTable();
        LitCfgTop.Text = RenderRows(TopRows(), cfg, false);
        LitCfgEarn.Text = RenderRows(EarnRows(), cfg, true);
        LitCfgType.Text = RenderRows(TypeRows(), cfg, false);
        LitCfgShop.Text = RenderRows(ShopRows(), cfg, false);
    }

    private static string CfgVal(DataTable cfg, string key)
    {
        if (cfg != null && cfg.Rows.Count > 0)
        {
            foreach (DataRow r in cfg.Rows)
            {
                if (Convert.ToString(r["CfgKey"]) == key) { return Convert.ToString(r["CfgValue"]); }
            }
        }
        return "";
    }

    private string RenderRows(List<CfgRow> rows, DataTable cfg, bool merge)
    {
        StringBuilder sb = new StringBuilder();
        foreach (CfgRow row in rows)
        {
            if (!merge)
            {
                foreach (CfgCell c in row.Cells)
                {
                    sb.Append("<tr><td class=\"grp\">").Append(HttpUtility.HtmlEncode(row.Group)).Append("</td><td><b>")
                      .Append(HttpUtility.HtmlEncode(c.Label)).Append("</b></td><td>");
                    AppendCell(sb, c, cfg, false);
                    sb.Append("</td><td class=\"muted\">")
                      .Append(HttpUtility.HtmlEncode(c.Hint.Length > 0 ? c.Hint : row.Hint))
                      .Append("</td></tr>");
                }
                continue;
            }

            sb.Append("<tr><td class=\"grp\">").Append(HttpUtility.HtmlEncode(row.Group)).Append("</td><td class=\"beh\">");
            for (int i = 0; i < row.Cells.Count; i++)
            {
                if (i > 0) { sb.Append(" / "); }
                sb.Append(HttpUtility.HtmlEncode(row.Cells[i].Label));
            }
            sb.Append("</td><td class=\"vals\">");

            // 多个分值单位相同时只在末尾标一次，避免「2 分 / 1 分 / 1 分」
            bool sameUnit = row.Cells.Count > 1;
            string u0 = row.Cells[0].IsSw ? "" : row.Cells[0].Unit;
            if (sameUnit)
            {
                for (int i = 0; i < row.Cells.Count; i++)
                {
                    if (row.Cells[i].IsSw || row.Cells[i].Unit != u0) { sameUnit = false; break; }
                }
            }

            for (int i = 0; i < row.Cells.Count; i++)
            {
                if (i > 0) { sb.Append("<span class=\"pa-sep\">/</span>"); }
                AppendCell(sb, row.Cells[i], cfg,
                    sameUnit && i < row.Cells.Count - 1 && row.Cells[i].Unit.Length > 0);
            }

            sb.Append("</td><td class=\"muted\">").Append(HttpUtility.HtmlEncode(row.Hint)).Append("</td></tr>");
        }
        return sb.ToString();
    }

    /// <summary>输出一个参数控件；hideUnit=true 时省略单位（合并行统一在末尾标注）。</summary>
    private void AppendCell(StringBuilder sb, CfgCell c, DataTable cfg, bool hideUnit)
    {
        string val = CfgVal(cfg, c.Key);
        if (val.Length == 0)
        {
            // 未配置时按生效默认值展示，避免把兜底 0 当成真实值展示与保存
            if (c.IsSw) { val = SwitchDefault(c.Key) ? "1" : "0"; }
            else if (c.Key == "ShopPriceFactor") { val = "1.0"; }
            else if (c.Key == "WareStudySeconds") { val = "180"; }
            else if (c.Key == "WareStudyOps") { val = "10"; }
            else { val = "0"; }
        }

        if (c.IsSw)
        {
            bool on = val == "1" || string.Equals(val, "true", StringComparison.OrdinalIgnoreCase);
            sb.Append("<label class=\"pa-sw").Append(on ? " on" : "").Append("\" title=\"")
              .Append(HttpUtility.HtmlAttributeEncode(c.Label)).Append("\"><input type=\"checkbox\" name=\"cfg_")
              .Append(c.Key).Append("\" value=\"1\"").Append(on ? " checked" : "")
              .Append(" onchange=\"this.parentNode.classList.toggle('on',this.checked)\" /><i></i></label>");
        }
        else
        {
            sb.Append("<input class=\"pa-in num\" type=\"text\" name=\"cfg_").Append(c.Key).Append("\" value=\"")
              .Append(HttpUtility.HtmlAttributeEncode(val)).Append("\" />");
            if (c.Unit.Length > 0 && !hideUnit)
            {
                sb.Append("<span class=\"pa-unit\">").Append(HttpUtility.HtmlEncode(c.Unit)).Append("</span>");
            }
        }
    }

    /// <summary>开关未配置时的生效默认值，须与 PointEngine / Point 里 BoolCfg 的兜底保持一致。</summary>
    private static bool SwitchDefault(string key)
    {
        switch (key)
        {
            case "EnablePoints":
            case "EnableShop":
            case "EnableDeduct":
            case "EnableClassRank":
            case "PhysicalNeedAudit":
                return true;
            default:
                return false;
        }
    }

    protected void BtnSaveConfig_Click(object sender, EventArgs e)
    {
        List<CfgRow> all = new List<CfgRow>();
        all.AddRange(TopRows());
        all.AddRange(EarnRows());
        all.AddRange(TypeRows());
        all.AddRange(ShopRows());

        DataTable cfgNow = pbll.ConfigTable();
        int n = 0;
        foreach (CfgRow row in all)
        {
            foreach (CfgCell c in row.Cells)
            {
                string val;
                if (c.IsSw)
                {
                    val = Request.Form["cfg_" + c.Key] != null ? "1" : "0";
                    // 未配置过且仍停在默认状态的开关不落库，避免首次保存把默认开启项写成关闭
                    if (CfgVal(cfgNow, c.Key).Length == 0 && val == (SwitchDefault(c.Key) ? "1" : "0")) { continue; }
                }
                else
                {
                    val = Request.Form["cfg_" + c.Key];
                    if (val == null) { continue; }
                    val = val.Trim();
                    if (val.Length == 0) { continue; }
                    // 未配置过的数值项展示的是兜底 0，没改过就不写库，否则会覆盖代码默认值
                    if (val == "0" && CfgVal(cfgNow, c.Key).Length == 0) { continue; }
                }
                pbll.SaveConfig(c.Key, val, "teacher");
                n++;
            }
        }
        flash = "已保存 " + n.ToString() + " 项参数，新请求立即生效，历史流水不回算。";
        flashOk = true;
        Render();
    }

    // ─────────── 商品 ───────────

    private void BindGoods()
    {
        string edit = Request.QueryString["edit"];
        PanelEdit.Visible = edit != null;

        if (edit != null)
        {
            int id;
            int.TryParse(edit, out id);
            if (id > 0)
            {
                LearnSite.Model.PointItem m = pbll.Item(id);
                if (m != null)
                {
                    HfItemId.Value = m.ItemId.ToString();
                    TxtItemName.Text = m.ItemName;
                    SetDropDown(DdlItemType, m.ItemType, "game_time");
                    TxtIcon.Text = m.Icon;
                    TxtPrice.Text = m.Price.ToString();
                    TxtStock.Text = m.Stock.ToString();
                    TxtLimit.Text = m.LimitPerSession.ToString();
                    TxtSort.Text = m.Sort.ToString();
                    DdlStatus.SelectedValue = m.Status.ToString();
                    TxtDescr.Text = m.Descr;
                    TxtMeta.Text = m.Meta;
                    LitEditTitle.Text = "编辑商品 #" + m.ItemId.ToString();
                }
                else
                {
                    PanelEdit.Visible = false;
                    flash = "商品不存在，可能已被删除。"; flashOk = false;
                }
            }
            else
            {
                HfItemId.Value = "0";
                TxtItemName.Text = "";
                DdlItemType.SelectedValue = "game_time";
                TxtIcon.Text = "🎁";
                TxtPrice.Text = "20";
                TxtStock.Text = "-1";
                TxtLimit.Text = "1";
                TxtSort.Text = "10";
                DdlStatus.SelectedValue = "1";
                TxtDescr.Text = "";
                TxtMeta.Text = "{\"minutes\":10}";
                LitEditTitle.Text = "上架新商品";
            }
        }

        DataTable src = ToTable(pbll.Items(false));
        RptGoods.DataSource = src;
        RptGoods.DataBind();
        LitNoGoods.Text = (src == null || src.Rows.Count == 0) ? "<div class=\"pa-empty\">还没有商品，点右上角新增</div>" : "";
    }

    private static void SetDropDown(DropDownList ddl, string value, string def)
    {
        try { ddl.SelectedValue = value; }
        catch { ddl.SelectedValue = def; }
    }

    private DataTable ToTable(List<LearnSite.Model.PointItem> items)
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("ItemId", typeof(int));
        dt.Columns.Add("Icon");
        dt.Columns.Add("ItemName");
        dt.Columns.Add("Descr");
        dt.Columns.Add("TypeName");
        dt.Columns.Add("Price", typeof(int));
        dt.Columns.Add("StockText");
        dt.Columns.Add("LimitText");
        dt.Columns.Add("StatusText");
        dt.Columns.Add("StatusClass");
        dt.Columns.Add("ToggleText");
        dt.Columns.Add("ToStatus", typeof(int));

        foreach (LearnSite.Model.PointItem m in items)
        {
            DataRow r = dt.NewRow();
            r["ItemId"] = m.ItemId;
            r["Icon"] = string.IsNullOrEmpty(m.Icon) ? "🎁" : m.Icon;
            r["ItemName"] = m.ItemName;
            r["Descr"] = m.Descr;
            r["TypeName"] = m.TypeName;
            r["Price"] = m.Price;
            r["StockText"] = m.Stock < 0 ? "不限" : m.Stock.ToString();
            r["LimitText"] = m.LimitPerSession <= 0 ? "不限" : (m.LimitPerSession.ToString() + " 次/节");
            r["StatusText"] = m.Status == 1 ? "上架" : "已下架";
            r["StatusClass"] = m.Status == 1 ? "" : " off";
            r["ToggleText"] = m.Status == 1 ? "下架" : "上架";
            r["ToStatus"] = m.Status == 1 ? 0 : 1;
            dt.Rows.Add(r);
        }
        return dt;
    }

    protected void BtnSaveItem_Click(object sender, EventArgs e)
    {
        int id, price, stock, limit, sort;
        int.TryParse(HfItemId.Value, out id);
        if (!int.TryParse(TxtPrice.Text.Trim(), out price) || price < 0) { flash = "价格必须是不小于 0 的整数"; flashOk = false; return; }
        if (!int.TryParse(TxtStock.Text.Trim(), out stock)) { stock = -1; }
        if (!int.TryParse(TxtLimit.Text.Trim(), out limit) || limit < 0) { limit = 1; }
        int.TryParse(TxtSort.Text.Trim(), out sort);

        string name = (TxtItemName.Text == null ? "" : TxtItemName.Text.Trim());
        if (name.Length == 0) { flash = "商品名称不能为空"; flashOk = false; return; }

        LearnSite.Model.PointItem m = new LearnSite.Model.PointItem();
        m.ItemId = id;
        m.ItemName = name;
        m.ItemType = DdlItemType.SelectedValue;
        m.Icon = TxtIcon.Text.Trim();
        m.Descr = TxtDescr.Text.Trim();
        m.Price = price;
        m.Stock = stock;
        m.LimitPerSession = limit;
        m.Sort = sort;
        m.Status = (byte)(DdlStatus.SelectedValue == "1" ? 1 : 0);
        m.Meta = TxtMeta.Text.Trim();

        pbll.SaveItem(m);
        flash = "商品已保存。";
        flashOk = true;
        if (id > 0) { Render(); }
        else
        {
            Response.Redirect("pointadmin.aspx?tab=goods", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }

    // ─────────── 游戏库 ───────────

    private const string DefaultGameTypes = "动作类;益智类;射击类;休闲类;体育类;冒险类";
    private const string DefaultGameTypeMap = "sokoban=益智类;wuziqi=益智类;ztype=休闲类;fruitninja=休闲类;typing=休闲类;chess=益智类";

    /// <summary>游戏类型列表（分号分隔，去重去空）。</summary>
    private static List<string> GameTypeList()
    {
        List<string> list = new List<string>();
        string cfg = LearnSite.Common.PointConfig.Str("GameTypes", DefaultGameTypes);
        if (cfg == null || cfg.Trim().Length == 0) { cfg = DefaultGameTypes; }
        foreach (string part in cfg.Split(';'))
        {
            string v = (part == null ? "" : part).Trim().Replace("=", "");
            if (v.Length == 0) { continue; }
            bool dup = false;
            for (int i = 0; i < list.Count; i++) { if (list[i] == v) { dup = true; break; } }
            if (!dup) { list.Add(v); }
            if (list.Count >= 20) { break; }
        }
        if (list.Count == 0) { list.Add("动作类"); }
        return list;
    }

    /// <summary>读取某个游戏单独保存的类型；未设置为空串。</summary>
    private static string RawGameType(string cfg, string key)
    {
        if (cfg == null || cfg.Length == 0 || key == null) { return ""; }
        foreach (string part in cfg.Split(';'))
        {
            string[] kv = part.Split('=');
            if (kv.Length < 2) { continue; }
            if (!string.Equals(kv[0].Trim(), key.Trim(), StringComparison.OrdinalIgnoreCase)) { continue; }
            string t = string.Join("=", kv, 1, kv.Length - 1).Trim();
            if (t.Length > 0) { return t; }
        }
        return "";
    }

    /// <summary>重建 GameType 配置：移除 removeKey，必要时写入 setKey=type（type 为空表示未分类）。</summary>
    private static string RebuildGameType(string cfg, string removeKey, string setKey, string type)
    {
        List<string> parts = new List<string>();
        foreach (string part in (cfg == null ? "" : cfg).Split(';'))
        {
            if (part.Trim().Length == 0) { continue; }
            string[] kv = part.Split('=');
            string k = kv[0].Trim();
            if (k.Length == 0) { continue; }
            if (removeKey != null && string.Equals(k, removeKey, StringComparison.OrdinalIgnoreCase)) { continue; }
            if (setKey != null && string.Equals(k, setKey, StringComparison.OrdinalIgnoreCase)) { continue; }
            string v = kv.Length > 1 ? string.Join("=", kv, 1, kv.Length - 1).Trim() : "";
            if (v.Length > 0) { parts.Add(k + "=" + v); }
        }
        if (setKey != null && type != null && type.Trim().Length > 0)
        {
            parts.Add(setKey + "=" + type.Trim());
        }
        return string.Join(";", parts.ToArray());
    }

    /// <summary>只保留游戏列表里仍存在的键。</summary>
    private static string PruneTypeMapByKeys(string cfg, List<string> keys)
    {
        List<string> parts = new List<string>();
        foreach (string part in (cfg == null ? "" : cfg).Split(';'))
        {
            string[] kv = part.Split('=');
            if (kv.Length < 2) { continue; }
            string k = kv[0].Trim();
            string v = string.Join("=", kv, 1, kv.Length - 1).Trim();
            if (k.Length == 0 || v.Length == 0) { continue; }
            for (int i = 0; i < keys.Count; i++)
            {
                if (string.Equals(keys[i], k, StringComparison.OrdinalIgnoreCase)) { parts.Add(k + "=" + v); break; }
            }
        }
        return string.Join(";", parts.ToArray());
    }

    /// <summary>只保留仍存在的类型（类型被删除后，对应游戏的类型回到未分类）。</summary>
    private static string PruneTypeMapByTypes(string cfg, List<string> types)
    {
        List<string> parts = new List<string>();
        foreach (string part in (cfg == null ? "" : cfg).Split(';'))
        {
            string[] kv = part.Split('=');
            if (kv.Length < 2) { continue; }
            string k = kv[0].Trim();
            string v = string.Join("=", kv, 1, kv.Length - 1).Trim();
            if (k.Length == 0 || v.Length == 0) { continue; }
            for (int i = 0; i < types.Count; i++)
            {
                if (types[i] == v) { parts.Add(k + "=" + v); break; }
            }
        }
        return string.Join(";", parts.ToArray());
    }

    private void BindGame()
    {
        bool free = LearnSite.Common.PointEngine.IntCfg("GameFreeMode", 0) == 1;
        LitModeBox.Text = "<label class=\"" + (free ? "" : "on") + "\"><input type=\"radio\" name=\"GameFreeModeMode\" value=\"0\""
            + (free ? "" : " checked") + " onchange=\"var p=this.parentNode.parentNode;var ls=p.getElementsByTagName('label');for(var i=0;i<ls.length;i++)ls[i].className=ls[i].getElementsByTagName('input')[0].checked?'on':'';\" />积分兑换模式</label>"
            + "<label class=\"" + (free ? "on" : "") + "\"><input type=\"radio\" name=\"GameFreeModeMode\" value=\"1\""
            + (free ? " checked" : "") + " onchange=\"var p=this.parentNode.parentNode;var ls=p.getElementsByTagName('label');for(var i=0;i<ls.length;i++)ls[i].className=ls[i].getElementsByTagName('input')[0].checked?'on':'';\" />免积分模式</label>";

        LitModePer.Text = LearnSite.Common.PointEngine.IntCfg("GamePerSession", 2).ToString();

        string cfg = LearnSite.Common.PointConfig.Str("GameList", "sokoban|推箱子;wuziqi|五子棋;ztype|打字游戏;fruitninja|键盘水果忍者;typing|打字PK;chess|象棋");
        TxtGameList.Text = cfg;

        int minutes = LearnSite.Common.PointEngine.IntCfg("GameMinutes", 10);
        int per = LearnSite.Common.PointEngine.IntCfg("GamePerSession", 2);
        string rawModes = LearnSite.Common.PointConfig.Str("GameMode", "");
        string rawTypes = LearnSite.Common.PointConfig.Str("GameTypeMap", DefaultGameTypeMap);

        List<string> typeList = GameTypeList();
        TxtGameTypes.Text = string.Join(";", typeList.ToArray());
        StringBuilder typeBar = new StringBuilder();
        typeBar.Append("<button type=\"button\" class=\"on\" data-type=\"\">全部</button>");
        foreach (string t in typeList)
        {
            typeBar.Append("<button type=\"button\" data-type=\"").Append(HttpUtility.HtmlEncode(t)).Append("\">")
                   .Append(HttpUtility.HtmlEncode(t)).Append("</button>");
        }
        LitTypeBar.Text = typeBar.ToString();

        StringBuilder sb = new StringBuilder();
        int gameIndex = 0;
        foreach (string part in cfg.Split(';'))
        {
            if (part.Trim().Length == 0) { continue; }
            string[] kv = part.Split('|');
            string key = kv[0].Trim();
            string name = kv.Length > 1 ? kv[1].Trim() : key;
            string icon = GameIcon(key);
            string path = ResolveGamePath(key);
            if (path.Length == 0) { path = "/" + key; }

            string own = RawGameMode(rawModes, key);
            string mode = own.Length > 0 ? own : (free ? "free" : "points");
            string badgeCls = mode == "free" ? "" : (mode == "off" ? " off" : " sky");
            string badgeTxt = mode == "free" ? "免积分" : (mode == "off" ? "已关闭" : "需兑换");
            string gtype = RawGameType(rawTypes, key);
            gameIndex++;

            sb.Append("<div class=\"pa-card\" style=\"margin-bottom:0;\" data-gtype=\"").Append(HttpUtility.HtmlEncode(gtype))
              .Append("\" data-key=\"").Append(HttpUtility.HtmlEncode(key))
              .Append("\" data-name=\"").Append(HttpUtility.HtmlEncode(name))
              .Append("\" data-sort=\"").Append(gameIndex.ToString())
              .Append("\" data-mode=\"").Append(own.Length > 0 ? own : "auto")
              .Append("\" data-type=\"").Append(HttpUtility.HtmlEncode(gtype)).Append("\">");
            sb.Append("<div class=\"pa-game\"><span class=\"ic\">").Append(icon).Append("</span><div class=\"info\"><b>")
              .Append(HttpUtility.HtmlEncode(name)).Append("</b><small>").Append(HttpUtility.HtmlEncode(path))
              .Append("</small></div><span class=\"pa-badge").Append(badgeCls).Append("\">")
              .Append(badgeTxt).Append("</span></div>");
            sb.Append("<div class=\"pa-mini\"><span>默认时长</span><b>").Append(minutes.ToString()).Append(" 分钟</b></div>");
            sb.Append("<div class=\"pa-mini\"><span>每节限次</span><b>").Append(per.ToString()).Append(" 次</b></div>");
            sb.Append("<div class=\"pa-type-row\">");
            sb.Append("<span class=\"pa-type-tag").Append(gtype.Length == 0 ? " none" : "").Append("\">类型：")
              .Append(HttpUtility.HtmlEncode(gtype.Length == 0 ? "未分类" : gtype)).Append("</span>");
            sb.Append("<div class=\"mode-box cosy\" style=\"margin-top:0;\">")
              .Append(GameModeRadio(key, "auto", "跟随全局", own.Length == 0))
              .Append(GameModeRadio(key, "points", "积分兑换", own == "points"))
              .Append(GameModeRadio(key, "free", "免积分", own == "free"))
              .Append(GameModeRadio(key, "off", "关闭", own == "off"))
              .Append("</div></div>");
            sb.Append("<div class=\"pa-actions\" style=\"justify-content:flex-start;margin-top:10px;\">")
              .Append("<a class=\"pa-btn sm gray\" href=\"javascript:;\" onclick=\"openGameEdit(this);return false;\">编辑各项信息</a></div>");
            sb.Append("</div>");
        }
        LitGameCards.Text = sb.Length == 0 ? "<div class=\"pa-card\"><div class=\"pa-empty\">还没有配置游戏</div></div>" : sb.ToString();

        BindEditGame();
        BindAddGameModal();
        BindAddGame();
    }

    // ─────────── 编辑游戏（名称 / 路径 / 模式 / 排序 / 删除） ───────────

    private const string DefaultGameList = "sokoban|推箱子;wuziqi|五子棋;ztype|打字游戏;fruitninja|键盘水果忍者;typing|打字PK;chess|象棋";

    private static List<string> GameListParts()
    {
        List<string> parts = new List<string>();
        string cfg = LearnSite.Common.PointConfig.Str("GameList", DefaultGameList);
        foreach (string part in cfg.Split(';'))
        {
            if (part.Trim().Length == 0) { continue; }
            parts.Add(part.Trim());
        }
        return parts;
    }

    /// <summary>路径是否可用：内置键、存在的站内文件，或含入口文件的目录。</summary>
    private bool ValidGameKey(string key)
    {
        string k = NormRel(key);
        if (k.Length == 0 || k.IndexOf("..") >= 0) { return false; }
        switch (k.ToLower())
        {
            case "sokoban":
            case "wuziqi":
            case "ztype":
            case "fruitninja":
            case "typing":
            case "chess":
                return true;
        }
        if (HasGameExt(k)) { return File.Exists(Server.MapPath("~/" + k)); }
        return FindEntry(k).Length > 0;
    }

    /// <summary>重建 GameMode 配置：移除 removeKey，必要时写入 setKey=mode（mode 为空表示跟随全局）。</summary>
    private static string RebuildGameMode(string cfg, string removeKey, string setKey, string mode)
    {
        List<string> parts = new List<string>();
        foreach (string part in (cfg == null ? "" : cfg).Split(';'))
        {
            if (part.Trim().Length == 0) { continue; }
            string[] kv = part.Split('=');
            if (kv.Length < 2) { continue; }
            string k = kv[0].Trim();
            if (k.Length == 0) { continue; }
            if (removeKey != null && string.Equals(k, removeKey, StringComparison.OrdinalIgnoreCase)) { continue; }
            if (setKey != null && string.Equals(k, setKey, StringComparison.OrdinalIgnoreCase)) { continue; }
            parts.Add(k + "=" + kv[1].Trim().ToLower());
        }
        if (setKey != null && (mode == "points" || mode == "free" || mode == "off"))
        {
            parts.Add(setKey + "=" + mode);
        }
        return string.Join(";", parts.ToArray());
    }

    /// <summary>编辑弹窗：绑定游戏类型下拉，并按需在回发校验失败后重新打开。</summary>
    private bool reopenEdit = false;
    private bool reopenAdd = false;

    private void BindAddGameModal()
    {
        PanelAddGameModal.Visible = true;
        PanelAddGameModal.CssClass = "pa-modal-mask" + (reopenAdd ? " show" : "");

        DdlAddType.Items.Clear();
        DdlAddType.Items.Add(new ListItem("未分类", ""));
        foreach (string t in GameTypeList())
        {
            DdlAddType.Items.Add(new ListItem(t, t));
        }

        // 未指定目录时默认从 game 目录开始，与「游戏列表」里的添加游戏一致
        string cur = HfAddDirModal.Value == null ? "" : NormRel(HfAddDirModal.Value);
        if (cur.Length == 0)
        {
            cur = Directory.Exists(Server.MapPath("~/game")) ? "game" : "";
        }
        HfAddDirModal.Value = cur;
        string curEntry = cur.Length == 0 ? "" : FindEntry(cur);

        StringBuilder sb = new StringBuilder();
        sb.Append("<div class=\"pa-crumb\">");
        sb.Append(cur.Length == 0
            ? "<b>网站根目录</b>"
            : "<a href=\"javascript:;\" data-dir=\"\" onclick=\"paAddGotoDir(this.getAttribute('data-dir'))\">网站根目录</a>");
        if (cur.Length > 0)
        {
            string[] segs = cur.Split('/');
            string acc = "";
            for (int i = 0; i < segs.Length; i++)
            {
                acc = acc.Length == 0 ? segs[i] : acc + "/" + segs[i];
                sb.Append(" <span>/</span> ");
                if (i == segs.Length - 1)
                {
                    sb.Append("<b>").Append(HttpUtility.HtmlEncode(segs[i])).Append("</b>");
                }
                else
                {
                    sb.Append("<a href=\"javascript:;\" data-dir=\"").Append(HttpUtility.HtmlEncode(acc))
                      .Append("\" onclick=\"paAddGotoDir(this.getAttribute('data-dir'))\">")
                      .Append(HttpUtility.HtmlEncode(segs[i])).Append("</a>");
                }
            }
        }
        sb.Append("</div>");

        if (curEntry.Length > 0)
        {
            PanelAddFormModal.Visible = true;
            // 切换到新目录时自动带出目录名；用户改过的名称保持不变
            string lastName = HfAddNameDir.Value == null ? "" : HfAddNameDir.Value;
            if (string.IsNullOrEmpty(TxtAddName.Text) || lastName != cur)
            {
                int pos = cur.LastIndexOf('/');
                TxtAddName.Text = pos >= 0 ? cur.Substring(pos + 1) : (cur.Length == 0 ? "新游戏" : cur);
                HfAddNameDir.Value = cur;
            }
            sb.Append("<div class=\"pa-okline\">当前目录可作为游戏：<code>/")
              .Append(HttpUtility.HtmlEncode(cur.Length == 0 ? curEntry : cur + "/" + curEntry))
              .Append("</code></div>");
        }
        else
        {
            PanelAddFormModal.Visible = false;
            sb.Append("<div class=\"foot-note\">当前目录没有入口文件（index.html / index.aspx / play.ashx 等）。请进入包含入口文件的游戏目录。</div>");
        }

        List<string> dirs = new List<string>();
        try
        {
            string phys = Server.MapPath("~/" + cur);
            if (Directory.Exists(phys))
            {
                foreach (string d in Directory.GetDirectories(phys))
                {
                    string name = Path.GetFileName(d);
                    if (name.StartsWith(".")) { continue; }
                    if (cur.Length == 0 && IsRootSkipped(name)) { continue; }
                    dirs.Add(name);
                }
            }
        }
        catch { }
        dirs.Sort(StringComparer.OrdinalIgnoreCase);

        sb.Append("<div class=\"pa-browse\">");
        if (cur.Length > 0)
        {
            string parent = cur.Contains("/") ? cur.Substring(0, cur.LastIndexOf('/')) : "";
            sb.Append("<a class=\"pa-dir up\" href=\"javascript:;\" data-dir=\"").Append(HttpUtility.HtmlEncode(parent))
              .Append("\" onclick=\"paAddGotoDir(this.getAttribute('data-dir'))\">↑ 上一级</a>");
        }
        foreach (string name in dirs)
        {
            string sub = cur.Length == 0 ? name : cur + "/" + name;
            bool ok = FindEntry(sub).Length > 0;
            sb.Append("<a class=\"pa-dir").Append(ok ? " ok" : "").Append("\" href=\"javascript:;\" data-dir=\"")
              .Append(HttpUtility.HtmlEncode(sub)).Append("\" onclick=\"paAddGotoDir(this.getAttribute('data-dir'))\">")
              .Append(HttpUtility.HtmlEncode(name))
              .Append(ok ? "<span class=\"tag\">可添加</span>" : "")
              .Append("</a>");
        }
        if (dirs.Count == 0)
        {
            sb.Append("<div class=\"pa-empty\">没有子目录</div>");
        }
        sb.Append("</div>");

        LitBrowseModal.Text = sb.ToString();
    }

    /// <summary>弹窗内切换游戏目录后回发，保持弹窗打开。</summary>
    protected void BtnAddDirPost_Click(object sender, EventArgs e)
    {
        reopenAdd = true;
        Render();
    }

    private void BindEditGame()
    {
        PanelEditGame.Visible = true;
        PanelEditGame.CssClass = "pa-modal-mask" + (reopenEdit ? " show" : "");
        LitEditHead.Text = "";

        DdlEditType.Items.Clear();
        DdlEditType.Items.Add(new ListItem("未分类", ""));
        foreach (string t in GameTypeList())
        {
            DdlEditType.Items.Add(new ListItem(t, t));
        }
    }

    /// <summary>保存游戏类型：支持修改名称、追加新类型；被删除的类型会从游戏上解除。</summary>
    protected void BtnSaveGameTypes_Click(object sender, EventArgs e)
    {
        List<string> types = new List<string>();
        foreach (string part in (TxtGameTypes.Text == null ? "" : TxtGameTypes.Text).Split(';'))
        {
            string v = part.Trim().Replace("=", "");
            if (v.Length == 0) { continue; }
            if (v.Length > 20) { v = v.Substring(0, 20); }
            bool dup = false;
            for (int i = 0; i < types.Count; i++) { if (types[i] == v) { dup = true; break; } }
            if (!dup) { types.Add(v); }
            if (types.Count >= 20) { break; }
        }

        if (types.Count == 0)
        {
            flash = "至少保留一个游戏类型（多个类型用英文分号分隔）。";
            flashOk = false;
            Render();
            TxtGameTypes.Text = TxtGameTypes.Text;
            return;
        }

        pbll.SaveConfig("GameTypes", string.Join(";", types.ToArray()), "teacher");
        pbll.SaveConfig("GameTypeMap",
            PruneTypeMapByTypes(LearnSite.Common.PointConfig.Str("GameTypeMap", DefaultGameTypeMap), types), "teacher");

        flash = "游戏类型已保存，共 " + types.Count.ToString() + " 个。";
        flashOk = true;
        Render();
    }

    /// <summary>只保存运行模式（全局模式 + 各游戏单独模式），不修改游戏列表。</summary>
    protected void BtnSaveGameMode_Click(object sender, EventArgs e)
    {
        bool globalFree = Request.Form["GameFreeModeMode"] == "1";
        pbll.SaveConfig("GameFreeMode", globalFree ? "1" : "0", "teacher");

        StringBuilder gm = new StringBuilder();
        foreach (string part in GameListParts())
        {
            string key = part.Split('|')[0].Trim();
            if (key.Length == 0) { continue; }
            string m = Request.Form["gm_" + key];
            if (m != "free" && m != "points" && m != "off") { continue; }
            if (gm.Length > 0) { gm.Append(";"); }
            gm.Append(key).Append("=").Append(m);
        }
        pbll.SaveConfig("GameMode", gm.ToString(), "teacher");

        flash = "运行模式已保存，学生端立即生效。";
        flashOk = true;
        Render();
    }

    /// <summary>弹窗添加游戏：从当前浏览目录添加，名称与类型可调。</summary>
    protected void BtnAddGameByModal_Click(object sender, EventArgs e)
    {
        string dir = NormRel(HfAddDirModal.Value);
        string entry = dir.Length == 0 ? "" : FindEntry(dir);
        string name = TxtAddName.Text == null ? "" : TxtAddName.Text.Trim();
        string gtype = DdlAddType.SelectedValue == null ? "" : DdlAddType.SelectedValue.Trim();

        string err = "";
        if (entry.Length == 0)
        {
            err = "请先进入包含 index.html / index.aspx / play.ashx 等入口文件的游戏目录。";
        }

        List<string> parts = GameListParts();
        if (err.Length == 0)
        {
            string newPath = ResolveGamePath(dir);
            for (int i = 0; i < parts.Count; i++)
            {
                string k = parts[i].Split('|')[0].Trim();
                if (k.Length == 0) { continue; }
                if (string.Equals(ResolveGamePath(k), newPath, StringComparison.OrdinalIgnoreCase))
                {
                    string otherName = parts[i].Split('|').Length > 1 ? parts[i].Split('|')[1].Trim() : k;
                    err = "这个路径已经被「" + otherName + "」占用。";
                    break;
                }
            }
        }

        if (err.Length > 0)
        {
            flash = err;
            flashOk = false;
            reopenAdd = true;
            Render();
            TxtAddName.Text = name;
            SetDropDown(DdlAddType, gtype, "");
            return;
        }

        if (name.Length == 0)
        {
            int pos = dir.LastIndexOf('/');
            name = pos >= 0 ? dir.Substring(pos + 1) : dir;
        }

        parts.Add(dir + "|" + name);
        pbll.SaveConfig("GameList", string.Join(";", parts.ToArray()), "teacher");
        pbll.SaveConfig("GameTypeMap", RebuildGameType(LearnSite.Common.PointConfig.Str("GameTypeMap", DefaultGameTypeMap), null, dir, gtype), "teacher");

        flash = "已添加游戏：" + name + "（" + ResolveGamePath(dir) + "）";
        flashOk = true;
        Render();
    }

    protected void BtnEditGame_Click(object sender, EventArgs e)
    {
        string oldKey = NormRel(HfEditKey.Value);
        string pathText = TxtEditPath.Text.Trim();
        string newKey = NormRel(pathText);
        string name = TxtEditName.Text.Trim();
        string mode = DdlEditMode.SelectedValue;
        string gtype = DdlEditType.SelectedValue == null ? "" : DdlEditType.SelectedValue.Trim();
        int sort;
        if (!int.TryParse(TxtEditSort.Text.Trim(), out sort) || sort < 1) { sort = 1; }

        string err = "";
        if (oldKey.Length == 0) { err = "要编辑的游戏不存在，请返回游戏列表重新选择。"; }
        else if (newKey.Length == 0) { err = "游戏路径不能为空。"; }
        else if (!ValidGameKey(newKey)) { err = "路径无效：请填写站内文件，或包含 index.html / index.aspx / play.ashx 等入口文件的目录。"; }

        List<string> parts = GameListParts();
        int oldIdx = -1;
        for (int i = 0; i < parts.Count; i++)
        {
            if (string.Equals(parts[i].Split('|')[0].Trim(), oldKey, StringComparison.OrdinalIgnoreCase)) { oldIdx = i; break; }
        }
        if (err.Length == 0 && oldIdx < 0) { err = "游戏列表里没有找到这个游戏，可能已被删除。"; }

        if (err.Length == 0)
        {
            string newPath = ResolveGamePath(newKey);
            for (int i = 0; i < parts.Count; i++)
            {
                if (i == oldIdx) { continue; }
                string k = parts[i].Split('|')[0].Trim();
                if (k.Length == 0) { continue; }
                if (string.Equals(ResolveGamePath(k), newPath, StringComparison.OrdinalIgnoreCase))
                {
                    string otherName = parts[i].Split('|').Length > 1 ? parts[i].Split('|')[1].Trim() : k;
                    err = "这个路径已经被「" + otherName + "」占用。";
                    break;
                }
            }
        }

        if (err.Length > 0)
        {
            flash = err;
            flashOk = false;
            reopenEdit = true;
            Render();
            // Render 会按库里的值回填，这里恢复用户刚提交的内容，方便继续修改
            TxtEditName.Text = name;
            TxtEditPath.Text = pathText;
            SetDropDown(DdlEditMode, mode, "auto");
            SetDropDown(DdlEditType, gtype, "");
            TxtEditSort.Text = sort.ToString();
            return;
        }

        if (name.Length == 0)
        {
            int pos = newKey.LastIndexOf('/');
            name = pos >= 0 ? newKey.Substring(pos + 1) : newKey;
        }

        parts.RemoveAt(oldIdx);
        int at = Math.Min(Math.Max(sort - 1, 0), parts.Count);
        parts.Insert(at, newKey + "|" + name);

        pbll.SaveConfig("GameList", string.Join(";", parts.ToArray()), "teacher");
        pbll.SaveConfig("GameMode", RebuildGameMode(LearnSite.Common.PointConfig.Str("GameMode", ""), oldKey, newKey, mode), "teacher");
        pbll.SaveConfig("GameTypeMap", RebuildGameType(LearnSite.Common.PointConfig.Str("GameTypeMap", DefaultGameTypeMap), oldKey, newKey, gtype), "teacher");

        HfEditKey.Value = newKey;
        TxtEditPath.Text = newKey;
        flash = "已保存游戏：" + name + "（" + ResolveGamePath(newKey) + "）";
        flashOk = true;
        Render();
    }

    protected void BtnDeleteGame_Click(object sender, EventArgs e)
    {
        string key = NormRel(HfEditKey.Value);
        if (key.Length == 0)
        {
            Response.Redirect("pointadmin.aspx?tab=game", false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }

        List<string> keep = new List<string>();
        string name = key;
        foreach (string part in GameListParts())
        {
            string k = part.Split('|')[0].Trim();
            if (string.Equals(k, key, StringComparison.OrdinalIgnoreCase))
            {
                if (part.Split('|').Length > 1) { name = part.Split('|')[1].Trim(); }
                continue;
            }
            keep.Add(part);
        }

        pbll.SaveConfig("GameList", string.Join(";", keep.ToArray()), "teacher");
        pbll.SaveConfig("GameMode", RebuildGameMode(LearnSite.Common.PointConfig.Str("GameMode", ""), key, null, ""), "teacher");
        pbll.SaveConfig("GameTypeMap", RebuildGameType(LearnSite.Common.PointConfig.Str("GameTypeMap", DefaultGameTypeMap), key, null, ""), "teacher");

        Response.Redirect("pointadmin.aspx?tab=game", false);
        Context.ApplicationInstance.CompleteRequest();
    }

    // ─────────── 添加游戏（选择服务器目录） ───────────

    private static readonly string[] GameEntryFiles = new string[] { "index.html", "index.htm", "index.aspx", "default.html", "default.aspx", "play.ashx", "play.html" };

    // 根目录下不展示的系统/非游戏目录
    private static readonly string[] RootSkipDirs = new string[] {
        "app_code", "app_data", "app_browsers", "app_themes", "app_globalresources", "app_localresources", "app_webreferences",
        "bin", "obj", "api", "js", "css", "images", "img", "teacher", "student", "manager", "webform", "kindeditor", "plugins",
        "fix", "tests", "node_modules", "packages", ".git", ".vs", ".vscode", ".idea", ".trae", "properties"
    };

    private static string NormRel(string p)
    {
        if (string.IsNullOrEmpty(p)) { return ""; }
        p = p.Trim().Replace('\\', '/');
        while (p.StartsWith("/")) { p = p.Substring(1); }
        while (p.EndsWith("/")) { p = p.Substring(0, p.Length - 1); }
        string[] segs = p.Split('/');
        List<string> ok = new List<string>();
        foreach (string s in segs)
        {
            if (s.Length == 0 || s == ".") { continue; }
            if (s == "..") { return ""; }
            ok.Add(s);
        }
        return string.Join("/", ok.ToArray());
    }

    private static bool IsRootSkipped(string name)
    {
        string n = (name == null ? "" : name).Trim().ToLower();
        foreach (string s in RootSkipDirs)
        {
            if (n == s) { return true; }
        }
        return false;
    }

    private static bool HasGameExt(string p)
    {
        string s = (p == null ? "" : p).ToLower();
        return s.EndsWith(".html") || s.EndsWith(".htm") || s.EndsWith(".aspx") || s.EndsWith(".ashx");
    }

    /// <summary>在指定相对目录下查找入口文件，返回文件名；没有则空串。</summary>
    private string FindEntry(string rel)
    {
        try
        {
            string phys = Server.MapPath("~/" + rel);
            if (!Directory.Exists(phys)) { return ""; }
            foreach (string f in GameEntryFiles)
            {
                if (File.Exists(Path.Combine(phys, f))) { return f; }
            }
        }
        catch { }
        return "";
    }

    /// <summary>把游戏键解析为站内绝对路径；无法识别返回空串。</summary>
    private string ResolveGamePath(string key)
    {
        string k = (key == null ? "" : key).Trim().Replace('\\', '/').TrimStart('/');
        if (k.Length == 0 || k.IndexOf("..") >= 0) { return ""; }
        switch (k.ToLower())
        {
            case "sokoban": return "/sokoban/index.aspx";
            case "wuziqi": return "/wuziqi/index.aspx";
            case "ztype": return "/ztype/play.ashx";
            case "fruitninja": return "/fruitninja/play.ashx";
            case "typing": return "/typing/lobby.aspx";
            case "chess": return "/game/chess/index.html";
        }
        if (HasGameExt(k)) { return "/" + k; }
        string entry = FindEntry(k);
        return entry.Length > 0 ? "/" + k + "/" + entry : "";
    }

    private static string GameIcon(string key)
    {
        switch ((key == null ? "" : key).Trim().ToLower())
        {
            case "sokoban": return "📦";
            case "wuziqi": return "⚫";
            case "ztype": return "⌨️";
            case "fruitninja": return "🍉";
            case "typing": return "⌨️";
            case "chess": return "♟️";
            default: return "🎮";
        }
    }

    private void BindAddGame()
    {
        bool show = string.Equals(Request.QueryString["add"], "1", StringComparison.Ordinal);
        PanelAddGame.Visible = show;
        if (!show) { return; }

        // 未指定目录时默认从 game 目录开始浏览
        string rawDir = Request.QueryString["dir"];
        string cur;
        if (rawDir == null)
        {
            cur = Directory.Exists(Server.MapPath("~/game")) ? "game" : "";
        }
        else
        {
            cur = NormRel(rawDir);
        }
        // 网站根目录不作为游戏本身，只能进入其子目录
        string curEntry = cur.Length == 0 ? "" : FindEntry(cur);

        StringBuilder sb = new StringBuilder();
        // 面包屑
        sb.Append("<div class=\"pa-crumb\">");
        sb.Append(cur.Length == 0 ? "<b>网站根目录</b>" : "<a href=\"pointadmin.aspx?tab=game&add=1\">网站根目录</a>");
        if (cur.Length > 0)
        {
            string[] segs = cur.Split('/');
            string acc = "";
            for (int i = 0; i < segs.Length; i++)
            {
                acc = acc.Length == 0 ? segs[i] : acc + "/" + segs[i];
                sb.Append(" <span>/</span> ");
                if (i == segs.Length - 1) { sb.Append("<b>").Append(HttpUtility.HtmlEncode(segs[i])).Append("</b>"); }
                else
                {
                    sb.Append("<a href=\"pointadmin.aspx?tab=game&add=1&dir=")
                      .Append(HttpUtility.UrlEncode(acc)).Append("\">")
                      .Append(HttpUtility.HtmlEncode(segs[i])).Append("</a>");
                }
            }
        }
        sb.Append("</div>");

        // 当前目录是否可添加
        if (curEntry.Length > 0)
        {
            HfGameDir.Value = cur;
            if (string.IsNullOrEmpty(TxtNewGameName.Text))
            {
                int pos = cur.LastIndexOf('/');
                TxtNewGameName.Text = pos >= 0 ? cur.Substring(pos + 1) : (cur.Length == 0 ? "新游戏" : cur);
            }
            PanelAddForm.Visible = true;
            sb.Append("<div class=\"pa-okline\">当前目录可作为游戏：<code>/")
              .Append(HttpUtility.HtmlEncode(cur.Length == 0 ? curEntry : cur + "/" + curEntry))
              .Append("</code></div>");
        }
        else
        {
            HfGameDir.Value = "";
            PanelAddForm.Visible = false;
            sb.Append("<div class=\"foot-note\">当前目录没有入口文件（index.html / index.aspx / play.ashx 等）。请进入包含入口文件的游戏目录。</div>");
        }

        // 子目录列表
        List<string> dirs = new List<string>();
        try
        {
            string phys = Server.MapPath("~/" + cur);
            if (Directory.Exists(phys))
            {
                foreach (string d in Directory.GetDirectories(phys))
                {
                    string name = Path.GetFileName(d);
                    if (name.StartsWith(".")) { continue; }
                    if (cur.Length == 0 && IsRootSkipped(name)) { continue; }
                    dirs.Add(name);
                }
            }
        }
        catch { }
        dirs.Sort(StringComparer.OrdinalIgnoreCase);

        sb.Append("<div class=\"pa-browse\">");
        if (cur.Length > 0)
        {
            string parent = cur.Contains("/") ? cur.Substring(0, cur.LastIndexOf('/')) : "";
            sb.Append("<a class=\"pa-dir up\" href=\"pointadmin.aspx?tab=game&add=1&dir=")
              .Append(HttpUtility.UrlEncode(parent)).Append("\">↑ 上一级</a>");
        }
        foreach (string name in dirs)
        {
            string sub = cur.Length == 0 ? name : cur + "/" + name;
            bool ok = FindEntry(sub).Length > 0;
            sb.Append("<a class=\"pa-dir").Append(ok ? " ok" : "").Append("\" href=\"pointadmin.aspx?tab=game&add=1&dir=")
              .Append(HttpUtility.UrlEncode(sub)).Append("\">")
              .Append(HttpUtility.HtmlEncode(name))
              .Append(ok ? "<span class=\"tag\">可添加</span>" : "")
              .Append("</a>");
        }
        if (dirs.Count == 0)
        {
            sb.Append("<div class=\"pa-empty\">没有子目录</div>");
        }
        sb.Append("</div>");

        LitBrowse.Text = sb.ToString();
    }

    protected void BtnAddGame_Click(object sender, EventArgs e)
    {
        string dir = NormRel(HfGameDir.Value);
        string entry = FindEntry(dir);
        if (entry.Length == 0)
        {
            flash = "请先进入包含 index.html / index.aspx / play.ashx 等入口文件的游戏目录。";
            flashOk = false;
            Render();
            return;
        }

        string name = (TxtNewGameName.Text == null ? "" : TxtNewGameName.Text).Trim();
        if (name.Length == 0)
        {
            int pos = dir.LastIndexOf('/');
            name = pos >= 0 ? dir.Substring(pos + 1) : dir;
        }

        string key = dir + "/" + entry;
        string newPath = "/" + key;

        string cfg = LearnSite.Common.PointConfig.Str("GameList", "sokoban|推箱子;wuziqi|五子棋;ztype|打字游戏;fruitninja|键盘水果忍者;typing|打字PK;chess|象棋");
        List<string> parts = new List<string>();
        bool exists = false;
        foreach (string part in cfg.Split(';'))
        {
            if (part.Trim().Length == 0) { continue; }
            string k = part.Split('|')[0].Trim();
            if (string.Equals(ResolveGamePath(k), newPath, StringComparison.OrdinalIgnoreCase)) { exists = true; }
            parts.Add(part.Trim());
        }

        if (exists)
        {
            flash = "这个游戏已经在游戏列表里了。";
            flashOk = false;
        }
        else
        {
            parts.Add(key + "|" + name);
            pbll.SaveConfig("GameList", string.Join(";", parts.ToArray()), "teacher");
            flash = "已添加游戏：" + name + "（" + newPath + "）";
            flashOk = true;
        }
        Render();
    }

    /// <summary>读取某个游戏单独保存的模式；未单独设置为空串。</summary>
    private static string RawGameMode(string cfg, string key)
    {
        if (cfg == null || cfg.Length == 0) { return ""; }
        foreach (string part in cfg.Split(';'))
        {
            string[] kv = part.Split('=');
            if (kv.Length < 2) { continue; }
            if (kv[0].Trim().ToLower() != key.ToLower()) { continue; }
            string m = kv[1].Trim().ToLower();
            if (m == "free" || m == "points" || m == "off") { return m; }
        }
        return "";
    }

    private static string GameModeRadio(string key, string value, string label, bool on)
    {
        return "<label class=\"" + (on ? "on" : "") + "\"><input type=\"radio\" name=\"gm_" + key + "\" value=\"" + value + "\""
            + (on ? " checked" : "")
            + " onchange=\"var p=this.parentNode.parentNode;var ls=p.getElementsByTagName('label');for(var i=0;i<ls.length;i++)ls[i].className=ls[i].getElementsByTagName('input')[0].checked?'on':'';\" />"
            + HttpUtility.HtmlEncode(label) + "</label>";
    }

    protected void BtnSaveGame_Click(object sender, EventArgs e)
    {
        string mode = Request.Form["GameFreeModeMode"];
        bool globalFree = mode == "1";
        pbll.SaveConfig("GameFreeMode", globalFree ? "1" : "0", "teacher");
        pbll.SaveConfig("GameList", TxtGameList.Text.Trim(), "teacher");

        // 只有显式选择的模式才单独保存，「跟随全局」不落库
        StringBuilder gm = new StringBuilder();
        List<string> keys = new List<string>();
        foreach (string part in TxtGameList.Text.Trim().Split(';'))
        {
            if (part.Trim().Length == 0) { continue; }
            string key = part.Split('|')[0].Trim();
            if (key.Length == 0) { continue; }
            keys.Add(key);
            string m = Request.Form["gm_" + key];
            if (m != "free" && m != "points" && m != "off") { continue; }
            if (gm.Length > 0) { gm.Append(";"); }
            gm.Append(key).Append("=").Append(m);
        }
        pbll.SaveConfig("GameMode", gm.ToString(), "teacher");
        // 游戏被移除后，其游戏类型设置一并清理
        pbll.SaveConfig("GameTypeMap",
            PruneTypeMapByKeys(LearnSite.Common.PointConfig.Str("GameTypeMap", DefaultGameTypeMap), keys), "teacher");

        flash = "游戏设置已保存，学生端立即按新设置生效。";
        flashOk = true;
        Render();
    }

    // ─────────── 游戏券 ───────────

    private void BindTickets()
    {
        DataTable dt = pbll.TicketsOfDay(DateTime.Now.ToString("yyyy-MM-dd"));
        StringBuilder sb = new StringBuilder();
        if (dt == null || dt.Rows.Count == 0)
        {
            sb.Append("<div class=\"pa-empty\">今天还没有游戏券记录。</div>");
        }
        else
        {
            sb.Append("<table class=\"pa-table\"><tr><th>学生</th><th>开始</th><th>结束</th><th>状态</th><th>来源</th><th>操作</th></tr>");
            foreach (DataRow r in dt.Rows)
            {
                byte st = Convert.ToByte(r["Status"]);
                string stName = st == 1 ? "使用中" : (st == 2 ? "已结束" : "已作废");
                string src = Convert.ToString(r["GameId"]) == "free" ? "教师补发" : "积分兑换";
                sb.Append("<tr><td><b>").Append(HttpUtility.HtmlEncode(Convert.ToString(r["Sname"]))).Append("</b><div class=\"muted\">")
                  .Append(HttpUtility.HtmlEncode(Convert.ToString(r["Snum"]))).Append("</div></td><td>")
                  .Append(Convert.ToDateTime(r["StartAt"]).ToString("HH:mm")).Append("</td><td>")
                  .Append(Convert.ToDateTime(r["EndAt"]).ToString("HH:mm")).Append("</td><td><span class=\"pa-badge")
                  .Append(st == 1 ? "" : " off").Append("\">").Append(stName).Append("</span></td><td class=\"muted\">").Append(src)
                  .Append("</td><td>");
                if (st == 1)
                {
                    sb.Append("<a class=\"pa-btn sm gray\" href=\"../student/pointgame.aspx?snum=")
                      .Append(HttpUtility.UrlEncode(Convert.ToString(r["Snum"]))).Append("&end=").Append(Convert.ToString(r["Gid"]))
                      .Append("\">结束使用</a>");
                }
                sb.Append("</td></tr>");
            }
            sb.Append("</table>");
        }
        LitTickets.Text = sb.ToString();
    }

    protected void BtnGrant_Click(object sender, EventArgs e)
    {
        string snum = (TxtSnum.Text == null ? "" : TxtSnum.Text.Trim());
        if (snum.Length == 0) { flash = "请输入学生学号"; flashOk = false; return; }
        LearnSite.Model.Students stu = new LearnSite.BLL.Students().SnumGetModel(snum);
        if (stu == null) { flash = "没有找到该学号的学生"; flashOk = false; return; }

        int minutes;
        if (!int.TryParse(TxtMinutes.Text.Trim(), out minutes) || minutes <= 0 || minutes > 60) { minutes = 10; }

        int gid = pbll.GrantFreeTicket(stu.Sid, minutes,
            LearnSite.Common.CheckSession.ForClass(stu.Sgrade.GetValueOrDefault(), stu.Sclass.GetValueOrDefault()), "teacher");
        if (gid > 0)
        {
            flash = "已给 " + stu.Sname + " 补发 " + minutes.ToString() + " 分钟游戏券（券号 #" + gid.ToString() + "）。";
            flashOk = true;
        }
        else { flash = "发放失败。"; flashOk = false; }
        Render();
    }
}
