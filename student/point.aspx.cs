using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Student_point : System.Web.UI.Page
{
    private readonly LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
    private readonly LearnSite.Bll.Point pbll = new LearnSite.Bll.Point();
    private string flash = "";
    private bool flashOk = true;

    private string PageKey
    {
        get
        {
            string p = (Request.QueryString["page"] == null ? "" : Request.QueryString["page"]).Trim().ToLower();
            if (p != "detail" && p != "shop") { p = "main"; }
            return p;
        }
    }

    private string SessionName
    {
        get { return LearnSite.Common.CheckSession.ForClass(cook.Sgrade, cook.Sclass); }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            Response.Redirect("~/index.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }
        if (!cook.IsExist())
        {
            Response.Redirect("~/index.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }
        if (!IsPostBack)
        {
            BindAll();
        }
    }

    private void BindAll()
    {
        try
        {
            if (!LearnSite.Common.PointEngine.BoolCfg("EnablePoints", true))
            {
                LitMsg.Text = "<div class=\"msg err\">积分系统暂未开放。</div>";
                TabMain.Visible = false;
                TabDetail.Visible = false;
                TabShop.Visible = false;
                PanelMain.Visible = false;
                PanelDetail.Visible = false;
                PanelShop.Visible = false;
                LitHead.Visible = false;
                return;
            }

            RenderTabs();
            RenderHeader();

            string key = PageKey;
            PanelMain.CssClass = key == "main" ? "page active" : "page";
            PanelDetail.CssClass = key == "detail" ? "page active" : "page";
            PanelShop.CssClass = key == "shop" ? "page active" : "page";
            PanelMain.Visible = key == "main";
            PanelDetail.Visible = key == "detail";
            PanelShop.Visible = key == "shop";

            if (key == "main") { RenderMain(); }
            else if (key == "detail") { RenderDetail(); }
            else { RenderShop(); }
        }
        catch (Exception ex)
        {
            LitMsg.Text = "<div class=\"msg err\">页面加载失败：" + HttpUtility.HtmlEncode(ex.Message) + "</div>";
        }

        if (!string.IsNullOrEmpty(flash))
        {
            LitMsg.Text = "<div class=\"msg " + (flashOk ? "ok" : "err") + "\">" + HttpUtility.HtmlEncode(flash) + "</div>";
        }
    }

    private void RenderTabs()
    {
        string key = PageKey;
        TabMain.CssClass = key == "main" ? "tab active" : "tab";
        TabDetail.CssClass = key == "detail" ? "tab active" : "tab";
        TabShop.CssClass = key == "shop" ? "tab active" : "tab";
    }

    // ───────────────────────── 顶部账户头 ─────────────────────────

    private void RenderHeader()
    {
        int sid = cook.Sid;
        int balance = pbll.Balance(sid);
        int total = pbll.TotalEarned(sid);
        int week = pbll.WeekEarned(sid);
        bool showRank = LearnSite.Common.PointEngine.BoolCfg("EnableClassRank", true);
        int totalStudents = 0;
        int rank = 0;
        if (showRank) { rank = pbll.ClassRank(sid, cook.Sgrade, cook.Sclass, out totalStudents); }

        LearnSite.Model.PointLevel lv = LearnSite.Model.PointLevel.Of(total);
        int percent = LearnSite.Model.PointLevel.Percent(total, lv);

        string name = HttpUtility.HtmlDecode(Server.UrlDecode(cook.Sname));
        if (string.IsNullOrEmpty(name)) { name = cook.Snum; }

        StringBuilder sb = new StringBuilder();
        sb.Append("<div class=\"acct\">");
        sb.Append("<div class=\"acct-top\"><span class=\"d\"></span>我的积分账户 · ")
          .Append(HttpUtility.HtmlEncode(name))
          .Append("<a class=\"acct-back\" href=\"myinfo.aspx\">← 返回学案</a></div>");
        sb.Append("<div class=\"acct-main\"><div class=\"acct-left\">");
        sb.Append("<div class=\"acct-num\">").Append(FormatNum(balance)).Append("<small>可用积分</small></div>");
        sb.Append("<span class=\"acct-lv\">").Append(lv.Icon).Append(" Lv.").Append(lv.Index.ToString())
          .Append(" ").Append(HttpUtility.HtmlEncode(lv.Name)).Append("</span>");
        sb.Append("</div><div class=\"acct-stats\">");
        sb.Append("<div>累计获得<b>").Append(FormatNum(total)).Append("</b></div>");
        sb.Append("<div>本周获得<b>+").Append(week.ToString()).Append("</b></div>");
        if (showRank)
        {
            sb.Append("<div>班级排名<b>").Append(rank > 0 ? "No." + rank.ToString() : "-").Append("</b></div>");
        }
        sb.Append("</div></div>");
        sb.Append("<div class=\"acct-bar\"><i style=\"width:").Append(percent.ToString()).Append("%\"></i></div>");
        sb.Append("<div class=\"acct-foot\">");
        if (lv.Next > 0)
        {
            sb.Append("<span>再得 ").Append((lv.Next - total).ToString()).Append(" 分解锁「")
              .Append(HttpUtility.HtmlEncode(lv.NextName)).Append("」</span>");
            sb.Append("<span>").Append(FormatNum(total)).Append(" / ").Append(FormatNum(lv.Next)).Append("</span>");
        }
        else
        {
            sb.Append("<span>已达最高等级，继续保持！</span><span>").Append(FormatNum(total)).Append("</span>");
        }
        sb.Append("</div></div>");
        LitHead.Text = sb.ToString();
    }

    // ───────────────────────── 我的积分 ─────────────────────────

    private void RenderMain()
    {
        int sid = cook.Sid;
        int balance = pbll.Balance(sid);
        int total = pbll.TotalEarned(sid);
        int week = pbll.WeekEarned(sid);
        int lastWeek = pbll.LastWeekEarned(sid);
        int spent = total - balance;
        if (spent < 0) { spent = 0; }
        bool showRank = LearnSite.Common.PointEngine.BoolCfg("EnableClassRank", true);
        int totalStudents = 0;
        int rank = 0;
        if (showRank) { rank = pbll.ClassRank(sid, cook.Sgrade, cook.Sclass, out totalStudents); }
        int streak = pbll.SignStreak(sid);
        int lessons, works;
        pbll.MonthTasks(sid, out lessons, out works);
        int exCount = pbll.ExchangeCount(sid);

        int diff = week - lastWeek;
        string trendCls = diff > 0 ? "up" : (diff < 0 ? "down" : "muted");
        string trendTxt = diff > 0 ? "↑ 比上周多 " + diff.ToString() + " 分"
            : (diff < 0 ? "↓ 比上周少 " + (-diff).ToString() + " 分" : "与上周持平");

        StringBuilder sb = new StringBuilder();

        // 一行统计卡；关闭班级排名时少一张，用 5 列布局
        sb.Append("<div class=\"grid ").Append(showRank ? "g6" : "g5").Append("\" style=\"margin-bottom:16px\">");
        sb.Append("<div class=\"card stat\"><div class=\"k\"><span class=\"ico-box ib-gold\">✨</span>本周获得</div>");
        sb.Append("<div class=\"v up\">+").Append(week.ToString()).Append("<small>分</small></div>");
        sb.Append("<div class=\"trend ").Append(trendCls).Append("\">").Append(trendTxt).Append("</div></div>");

        if (showRank)
        {
            sb.Append("<div class=\"card stat\"><div class=\"k\"><span class=\"ico-box ib-violet\">🏆</span>班级排名</div>");
            sb.Append("<div class=\"v\">第 ").Append(rank > 0 ? rank.ToString() : "-").Append("<small>名</small></div>");
            sb.Append("<div class=\"trend muted\">共 ").Append(totalStudents.ToString()).Append(" 人</div></div>");
        }

        sb.Append("<div class=\"card stat\"><div class=\"k\"><span class=\"ico-box ib-sky\">📅</span>连续签到</div>");
        sb.Append("<div class=\"v\">").Append(streak.ToString()).Append("<small>天</small></div>");
        sb.Append("<div class=\"trend ").Append(streak > 0 ? "up" : "muted").Append("\">")
          .Append(streak > 0 ? "🔥 保持中" : "今天还没签到").Append("</div></div>");

        sb.Append("<div class=\"card stat\"><div class=\"k\"><span class=\"ico-box ib-green\">✅</span>本月完成</div>");
        sb.Append("<div class=\"v\">").Append((lessons + works).ToString()).Append("<small>项</small></div>");
        sb.Append("<div class=\"trend muted\">学案 ").Append(lessons.ToString())
          .Append(" · 作品 ").Append(works.ToString()).Append("</div></div>");

        sb.Append("<div class=\"card stat\"><div class=\"k\"><span class=\"ico-box ib-gold\">💰</span>累计获得</div>");
        sb.Append("<div class=\"v\">").Append(FormatNum(total)).Append("<small>分</small></div>");
        sb.Append("<div class=\"trend muted\">已消费 ").Append(FormatNum(spent)).Append("</div></div>");

        List<LearnSite.Model.PointExchangeItem> lastEx = pbll.Exchanges(sid, 1);
        sb.Append("<div class=\"card stat\"><div class=\"k\"><span class=\"ico-box ib-violet\">🎁</span>已兑换</div>");
        sb.Append("<div class=\"v\">").Append(exCount.ToString()).Append("<small>件</small></div>");
        sb.Append("<div class=\"trend muted\">")
          .Append(lastEx.Count > 0 ? "最近：" + HttpUtility.HtmlEncode(lastEx[0].ItemName) : "还没有兑换记录")
          .Append("</div></div>");
        sb.Append("</div>");

        // 第三行：来源分布 + 最近获得
        sb.Append("<div class=\"grid g2\">");
        sb.Append(RenderSourceCard());
        sb.Append(RenderRecentCard());
        sb.Append("</div>");

        // 第四行：等级阶梯
        sb.Append(RenderLadder(total));
        LitMain.Text = sb.ToString();
    }

    private string RenderSourceCard()
    {
        List<LearnSite.Model.PointSourceStat> stats = pbll.SourceStats(cook.Sid);
        int max = 1;
        int sum = 0;
        foreach (LearnSite.Model.PointSourceStat s in stats)
        {
            if (s.Total > max) { max = s.Total; }
            sum += s.Total;
        }

        StringBuilder sb = new StringBuilder();
        sb.Append("<div class=\"card\"><h3><span class=\"dot\" style=\"background:#22c55e\"></span>积分来源分布</h3>");
        if (stats.Count == 0)
        {
            sb.Append("<div class=\"empty\">还没有获得记录，先去签到或完成学案吧</div></div>");
            return sb.ToString();
        }
        foreach (LearnSite.Model.PointSourceStat s in stats)
        {
            int w = (int)Math.Round(s.Total * 100.0 / max);
            string c1, c2;
            BarColor(s.Source, out c1, out c2);
            sb.Append("<div class=\"bar-row\"><span>").Append(HttpUtility.HtmlEncode(BarLabel(s.Source)))
              .Append("</span><div class=\"bar-track\"><i class=\"bar-fill\" style=\"width:").Append(w.ToString())
              .Append("%;background:linear-gradient(90deg,").Append(c1).Append(",").Append(c2).Append(");\"></i></div>")
              .Append("<span class=\"bar-val\">+").Append(s.Total.ToString()).Append("</span></div>");
        }
        sb.Append("<div class=\"foot-note\" style=\"text-align:left;\">共获得 ").Append(FormatNum(sum)).Append(" 分</div>");
        sb.Append("</div>");
        return sb.ToString();
    }

    private string RenderRecentCard()
    {
        List<LearnSite.Model.PointLedgerItem> list = pbll.Recent(cook.Sid, 8);
        List<LearnSite.Model.PointLedgerItem> earn = new List<LearnSite.Model.PointLedgerItem>();
        foreach (LearnSite.Model.PointLedgerItem m in list)
        {
            if (m.Delta > 0) { earn.Add(m); }
            if (earn.Count >= 5) { break; }
        }

        StringBuilder sb = new StringBuilder();
        sb.Append("<div class=\"card\"><h3><span class=\"dot\" style=\"background:#f59e0b\"></span>最近获得</h3>");
        if (earn.Count == 0)
        {
            sb.Append("<div class=\"empty\">还没有获得记录</div></div>");
            return sb.ToString();
        }
        sb.Append("<ul class=\"tl\">");
        foreach (LearnSite.Model.PointLedgerItem m in earn)
        {
            string title = string.IsNullOrEmpty(m.Note) ? m.SourceName : m.Note;
            sb.Append("<li><div class=\"t-title\">").Append(HttpUtility.HtmlEncode(title)).Append("</div>")
              .Append("<div class=\"t-meta\">").Append(m.Created.ToString("MM-dd HH:mm")).Append(" · ")
              .Append(HttpUtility.HtmlEncode(m.SourceName)).Append("</div>")
              .Append("<div class=\"t-delta\">+").Append(m.Delta.ToString()).Append("</div></li>");
        }
        sb.Append("</ul></div>");
        return sb.ToString();
    }

    private string RenderLadder(int total)
    {
        string[] bg = new string[] { "#dcfce7", "#d9f99d", "#fbcfe8", "#a7f3d0", "#bbf7d0", "#fde68a" };
        LearnSite.Model.PointLevel cur = LearnSite.Model.PointLevel.Of(total);

        StringBuilder sb = new StringBuilder();
        sb.Append("<div class=\"card\" style=\"margin-top:16px;\"><h3><span class=\"dot\" style=\"background:#8b5cf6\"></span>等级阶梯</h3>");
        sb.Append("<div class=\"ladder\">");
        for (int i = 0; i < LearnSite.Model.PointLevel.All.Length; i++)
        {
            LearnSite.Model.PointLevel lv = LearnSite.Model.PointLevel.All[i];
            int h = 26 + i * 15;
            if (h > 100) { h = 100; }
            sb.Append("<div class=\"step").Append(lv.Index == cur.Index ? " cur" : "").Append("\" style=\"height:")
              .Append(h.ToString()).Append("%;background:").Append(bg[i % bg.Length]).Append(";\">")
              .Append("<span class=\"need\">").Append(lv.Min.ToString()).Append("</span>")
              .Append("<span class=\"em\">").Append(lv.Icon).Append("</span>")
              .Append(HttpUtility.HtmlEncode(lv.Name)).Append("</div>");
        }
        sb.Append("</div>");
        sb.Append("<div class=\"foot-note\">当前累计 ").Append(FormatNum(total))
          .Append(" 分 · 等级按累计获得计算，消费不会掉级</div></div>");
        return sb.ToString();
    }

    // ───────────────────────── 积分明细 ─────────────────────────

    private void RenderDetail()
    {
        int sid = cook.Sid;
        string group = (Request.QueryString["f"] == null ? "all" : Request.QueryString["f"]).Trim().ToLower();
        string[] valid = new string[] { "all", "attitude", "lesson", "work", "signin", "typing" };
        if (Array.IndexOf(valid, group) < 0) { group = "all"; }

        int pageIndex = 0;
        int.TryParse(Request.QueryString["p"], out pageIndex);
        if (pageIndex < 0) { pageIndex = 0; }

        int total;
        int pageSize = 15;
        List<LearnSite.Model.PointLedgerItem> list = pbll.Ledger(sid, group == "all" ? "" : group, pageIndex, pageSize, out total);

        int week = pbll.WeekEarned(sid);
        int spentWeek = pbll.WeekSpent(sid);

        StringBuilder sb = new StringBuilder();
        sb.Append("<div class=\"toolbar\">");
        sb.Append(FilterLink("全部", "all", group));
        sb.Append(FilterLink("课堂表现", "attitude", group));
        sb.Append(FilterLink("学案学习", "lesson", group));
        sb.Append(FilterLink("作品测评", "work", group));
        sb.Append(FilterLink("签到打卡", "signin", group));
        sb.Append(FilterLink("打字荣誉", "typing", group));
        sb.Append("<span class=\"tb-r sub\">本周：获得 <b class=\"plus\">+").Append(week.ToString())
          .Append("</b> · 消费 <b class=\"minus\">-").Append(spentWeek.ToString()).Append("</b></span>");
        sb.Append("</div>");

        sb.Append("<table><thead><tr><th>时间</th><th>来源类别</th><th>说明</th><th class=\"num\">变动</th><th class=\"num\">余额</th><th>状态</th></tr></thead><tbody>");
        if (list.Count == 0)
        {
            sb.Append("<tr><td colspan=\"6\"><div class=\"empty\">没有符合条件的记录</div></td></tr>");
        }
        else
        {
            foreach (LearnSite.Model.PointLedgerItem m in list)
            {
                sb.Append("<tr><td class=\"sub\">").Append(m.Created.ToString("MM-dd HH:mm")).Append("</td>");
                sb.Append("<td><span class=\"badge ").Append(BadgeClass(m.Source)).Append("\">")
                  .Append(HttpUtility.HtmlEncode(BarLabel(m.Source))).Append("</span></td>");
                sb.Append("<td>").Append(HttpUtility.HtmlEncode(m.Note)).Append("</td>");
                sb.Append("<td class=\"num ").Append(m.Delta >= 0 ? "plus" : "minus").Append("\">")
                  .Append(m.Delta > 0 ? "+" : "").Append(m.Delta.ToString()).Append("</td>");
                sb.Append("<td class=\"num\">").Append(m.Balance.ToString()).Append("</td>");
                sb.Append("<td><span class=\"badge ").Append(m.Delta >= 0 ? "b-green" : "b-gray").Append("\">")
                  .Append(m.Delta >= 0 ? "已入账" : "已消费").Append("</span></td></tr>");
            }
        }
        sb.Append("</tbody></table>");

        int pages = (int)Math.Ceiling(total / (double)pageSize);
        if (pages > 1)
        {
            sb.Append("<div class=\"pager\">");
            if (pageIndex > 0)
            {
                sb.Append("<a href=\"point.aspx?page=detail&f=").Append(group).Append("&p=")
                  .Append((pageIndex - 1).ToString()).Append("\">上一页</a>");
            }
            for (int i = 0; i < pages && i < 8; i++)
            {
                if (i == pageIndex) { sb.Append("<span class=\"on\">").Append((i + 1).ToString()).Append("</span>"); }
                else
                {
                    sb.Append("<a href=\"point.aspx?page=detail&f=").Append(group).Append("&p=")
                      .Append(i.ToString()).Append("\">").Append((i + 1).ToString()).Append("</a>");
                }
            }
            if (pageIndex < pages - 1)
            {
                sb.Append("<a href=\"point.aspx?page=detail&f=").Append(group).Append("&p=")
                  .Append((pageIndex + 1).ToString()).Append("\">下一页</a>");
            }
            sb.Append("</div>");
        }

        sb.Append("<div class=\"foot-note\">积分采用幂等写入：同一来源 + 对象 + 自然日只记一次，重复操作不会重复加分。<br/>")
          .Append("共 ").Append(total.ToString()).Append(" 条记录 · 单日获得上限 ")
          .Append(LearnSite.Common.PointEngine.IntCfg("DailyEarnCap", 50).ToString()).Append(" 分</div>");

        LitDetail.Text = sb.ToString();
    }

    private string FilterLink(string text, string key, string current)
    {
        return "<a href=\"point.aspx?page=detail&f=" + key + "\" class=\"filter" + (key == current ? " active" : "") + "\">" + text + "</a>";
    }

    // ───────────────────────── 积分商店 ─────────────────────────

    private void RenderShop()
    {
        int sid = cook.Sid;
        int balance = pbll.Balance(sid);
        string type = (Request.QueryString["t"] == null ? "" : Request.QueryString["t"]).Trim().ToLower();

        List<LearnSite.Model.PointItem> all = pbll.Items(true);
        List<LearnSite.Model.PointItem> items = new List<LearnSite.Model.PointItem>();
        foreach (LearnSite.Model.PointItem it in all)
        {
            if (type.Length == 0 || string.Equals(it.ItemType, type, StringComparison.OrdinalIgnoreCase)) { items.Add(it); }
        }

        List<LearnSite.Model.PointTicket> tickets = pbll.ActiveTickets(sid);

        LitWallet.Text = FormatNum(balance);
        LitTicketHint.Text = tickets.Count > 0
            ? "<a class=\"tk\" href=\"pointgame.aspx\">🎮 " + tickets.Count.ToString() + " 张游戏券可用 ›</a>"
            : (HasFreeGame() ? "<a class=\"tk\" href=\"pointgame.aspx\">🎮 免积分游戏开放中，去玩 ›</a>" : "");
        LitCoupons.Text = CouponsHtml(tickets);

        StringBuilder chips = new StringBuilder();
        chips.Append(Chip("全部商品", "", type));
        chips.Append(Chip("特权卡", "privilege", type));
        chips.Append(Chip("荣誉装扮", "cosmetic", type));
        chips.Append(Chip("实物奖励", "physical", type));
        chips.Append(Chip("游戏时长", "game_time", type));
        LitChips.Text = chips.ToString();

        DataTable dt = new DataTable();
        dt.Columns.Add("ItemId", typeof(int));
        dt.Columns.Add("Icon", typeof(string));
        dt.Columns.Add("ItemName", typeof(string));
        dt.Columns.Add("Descr", typeof(string));
        dt.Columns.Add("Price", typeof(int));
        dt.Columns.Add("Tag", typeof(string));
        dt.Columns.Add("TagClass", typeof(string));
        dt.Columns.Add("ThumbBg", typeof(string));
        dt.Columns.Add("BtnText", typeof(string));
        dt.Columns.Add("Tip", typeof(string));
        dt.Columns.Add("OffClass", typeof(string));
        dt.Columns.Add("CanBuy", typeof(bool));

        foreach (LearnSite.Model.PointItem it in items)
        {
            int price = pbll.PriceOf(it);
            string btn = "立即兑换";
            string tip = "";
            bool can = true;
            if (it.Stock == 0) { btn = "已兑完"; can = false; tip = "该商品已兑完，等待老师补货"; }
            else if (it.IsGame && tickets.Count > 0) { btn = "已有游戏券"; can = false; tip = "你已有一张未使用的游戏券"; }
            else if (balance < price) { btn = "还差 " + (price - balance).ToString() + " 分"; can = false; tip = "当前可用 " + balance.ToString() + " 分，兑换需 " + price.ToString() + " 分"; }

            DataRow r = dt.NewRow();
            r["ItemId"] = it.ItemId;
            r["Icon"] = string.IsNullOrEmpty(it.Icon) ? "🎁" : it.Icon;
            r["ItemName"] = it.ItemName;
            r["Descr"] = string.IsNullOrEmpty(it.Descr) ? it.TypeName : it.Descr;
            r["Price"] = price;
            r["Tag"] = TypeLabel(it.ItemType, it.TypeName);
            r["TagClass"] = TypeClass(it.ItemType);
            r["ThumbBg"] = TypeBg(it.ItemType);
            r["BtnText"] = btn;
            r["Tip"] = tip;
            r["OffClass"] = can ? "" : " off";
            r["CanBuy"] = can;
            dt.Rows.Add(r);
        }

        RptItems.DataSource = dt;
        RptItems.DataBind();

        LitNoItem.Text = dt.Rows.Count == 0 ? "<div class=\"empty\" style=\"grid-column:1/-1;\">该分类下暂时没有商品</div>" : "";

        List<LearnSite.Model.PointExchangeItem> hist = pbll.Exchanges(sid, 8);
        StringBuilder foot = new StringBuilder();
        if (hist.Count == 0)
        {
            foot.Append("<div class=\"empty\">还没有兑换记录</div>");
        }
        else
        {
            foreach (LearnSite.Model.PointExchangeItem m in hist)
            {
                foot.Append("<div class=\"r\"><span>").Append(HttpUtility.HtmlEncode(m.Icon)).Append("</span>")
                    .Append("<span class=\"nm\">").Append(HttpUtility.HtmlEncode(m.ItemName)).Append("</span>")
                    .Append("<span class=\"sub\">").Append(HttpUtility.HtmlEncode(m.Day)).Append("</span>")
                    .Append("<span class=\"badge b-green\">").Append(HttpUtility.HtmlEncode(m.StatusName)).Append("</span>")
                    .Append("<span class=\"num minus\">-").Append(m.Cost.ToString()).Append("</span></div>");
            }
        }
        LitShopFoot.Text = foot.ToString();
    }

    /// <summary>「我的卡券」：当前可用的游戏时长券，前端只做倒计时展示。</summary>
    /// <summary>是否有免积分开放的游戏，用于给没有券的学生提供入口。</summary>
    private bool HasFreeGame()
    {
        foreach (string part in pbll.GetTicketGames().Split(';'))
        {
            if (part.Trim().Length == 0) { continue; }
            string key = part.Split('|')[0].Trim();
            if (key.Length == 0) { continue; }
            if (LearnSite.Common.PointEngine.GameOff(key)) { continue; }
            if (LearnSite.Common.PointEngine.GameFree(key)) { return true; }
        }
        return false;
    }

    private string CouponsHtml(List<LearnSite.Model.PointTicket> tickets)
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("<div class=\"coupon-head\"><b><span class=\"dot\"></span>我的卡券</b><span>")
          .Append(tickets.Count.ToString()).Append(" 张可用</span></div>");
        if (tickets.Count == 0)
        {
            sb.Append("<div class=\"coupon-empty\">暂时没有可用卡券，去下面挑一件兑换吧</div>");
            return sb.ToString();
        }

        sb.Append("<div class=\"coupon-list\">");
        foreach (LearnSite.Model.PointTicket t in tickets)
        {
            int total = (int)Math.Max(1, Math.Round((t.EndAt - t.StartAt).TotalSeconds));
            int left = (int)Math.Max(0, Math.Round((t.EndAt - DateTime.Now).TotalSeconds));
            sb.Append("<div class=\"coupon\" data-left=\"").Append(left.ToString())
              .Append("\" data-total=\"").Append(total.ToString()).Append("\">");
            sb.Append("<span class=\"ic\">🎮</span>");
            sb.Append("<div class=\"info\"><div class=\"tt\">游戏 ").Append((total / 60).ToString()).Append(" 分钟</div>");
            sb.Append("<div class=\"ss\">剩余 <b class=\"cd\">")
              .Append((left / 60).ToString()).Append(":").Append((left % 60).ToString("00"))
              .Append("</b> · 今天有效</div></div>");
            sb.Append("<a class=\"use\" href=\"pointgame.aspx?gid=").Append(t.Gid.ToString()).Append("\">使用</a></div>");
        }
        sb.Append("</div>");

        sb.Append("<script>(function(){var s=document.querySelectorAll('.pts .coupon[data-left]');if(!s.length)return;")
          .Append("var t0=Date.now();function pad(n){return (n<10?'0':'')+n;}")
          .Append("function tick(){var el=Math.floor((Date.now()-t0)/1000);")
          .Append("for(var i=0;i<s.length;i++){var n=parseInt(s[i].getAttribute('data-left'),10)-el;if(n<0)n=0;")
          .Append("var b=s[i].querySelector('.cd');if(b)b.textContent=Math.floor(n/60)+':'+pad(n%60);}}")
          .Append("tick();setInterval(tick,1000);})();</script>");
        return sb.ToString();
    }

    private string Chip(string text, string key, string current)
    {
        return "<a href=\"point.aspx?page=shop" + (key.Length > 0 ? "&t=" + key : "") + "\" class=\"filter"
            + (key == current ? " active" : "") + "\">" + text + "</a>";
    }

    protected void RptItems_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem) { return; }
        LinkButton btn = e.Item.FindControl("BtnBuy") as LinkButton;
        if (btn == null) { return; }
        object can = DataBinder.Eval(e.Item.DataItem, "CanBuy");
        bool buyable = can != null && Convert.ToBoolean(can);
        btn.Enabled = buyable;
        if (!buyable)
        {
            btn.CssClass = "btn btn-off";
            btn.Attributes["aria-disabled"] = "true";
            btn.ToolTip = Convert.ToString(DataBinder.Eval(e.Item.DataItem, "Tip"));
        }
    }

    protected void RptItems_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName != "buy") { return; }
        int itemId;
        if (!int.TryParse(Convert.ToString(e.CommandArgument), out itemId)) { flash = "商品参数错误"; flashOk = false; return; }

        string msg;
        int exId = pbll.Exchange(cook.Sid, itemId, SessionName, cook.Snum, out msg);
        if (exId > 0)
        {
            LearnSite.Model.PointItem item = pbll.Item(itemId);
            if (item != null && item.IsGame)
            {
                List<LearnSite.Model.PointTicket> ts = pbll.ActiveTickets(cook.Sid);
                if (ts.Count > 0)
                {
                    // 兑换即生效：直接进入游戏页，无需老师审核
                    Response.Redirect("pointgame.aspx?gid=" + ts[0].Gid.ToString(), false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }
                flash = "兑换成功！";
            }
            else if (item != null && string.Equals(item.ItemType, "physical", StringComparison.OrdinalIgnoreCase))
            {
                flash = "兑换成功！实物奖励已提交，等老师发放。";
            }
            else { flash = "兑换成功！"; }
            flashOk = true;
        }
        else
        {
            flash = string.IsNullOrEmpty(msg) ? "兑换失败，请稍后重试" : msg;
            flashOk = false;
        }
        BindAll();
    }

    // ───────────────────────── 公共 ─────────────────────────

    private static string FormatNum(int n)
    {
        return n.ToString("#,##0");
    }

    private static string BadgeClass(string source)
    {
        switch ((source == null ? "" : source).ToLower())
        {
            case "signin": return "b-green";
            case "attitude": return "b-sky";
            case "lesson": return "b-gold";
            case "work": return "b-rose";
            case "grade": return "b-rose";
            case "typing": return "b-rose";
            case "board": return "b-gold";
            case "shop": return "b-violet";
            case "game": return "b-violet";
            default: return "b-gray";
        }
    }

    private static string BarLabel(string source)
    {
        switch ((source == null ? "" : source).ToLower())
        {
            case "signin": return "签到打卡";
            case "attitude": return "课堂表现";
            case "lesson": return "学案学习";
            case "work": return "作品评分";
            case "grade": return "作品测评";
            case "typing": return "键盘打字";
            case "board": return "打字周榜";
            case "shop": return "积分商店";
            case "game": return "游戏时长";
            case "adjust": return "教师调整";
            default: return "其他积分";
        }
    }

    private static void BarColor(string source, out string c1, out string c2)
    {
        switch ((source == null ? "" : source).ToLower())
        {
            case "signin": c1 = "#fde68a"; c2 = "#f59e0b"; break;
            case "attitude": c1 = "#c7d2fe"; c2 = "#4f46e5"; break;
            case "lesson": c1 = "#bae6fd"; c2 = "#0ea5e9"; break;
            case "work": c1 = "#a7f3d0"; c2 = "#10b981"; break;
            case "grade": c1 = "#fecdd3"; c2 = "#f43f5e"; break;
            case "typing": c1 = "#fbcfe8"; c2 = "#ec4899"; break;
            case "board": c1 = "#fde68a"; c2 = "#d97706"; break;
            default: c1 = "#ddd6fe"; c2 = "#8b5cf6"; break;
        }
    }

    private static string TypeLabel(string type, string fallback)
    {
        switch ((type == null ? "" : type).ToLower())
        {
            case "privilege": return "特权卡";
            case "cosmetic": return "荣誉装扮";
            case "physical": return "实物奖励";
            case "game_time": return "游戏时长";
            default: return string.IsNullOrEmpty(fallback) ? "商品" : fallback;
        }
    }

    private static string TypeClass(string type)
    {
        switch ((type == null ? "" : type).ToLower())
        {
            case "privilege": return "b-violet";
            case "cosmetic": return "b-green";
            case "physical": return "b-sky";
            case "game_time": return "b-gold";
            default: return "b-gray";
        }
    }

    private static string TypeBg(string type)
    {
        switch ((type == null ? "" : type).ToLower())
        {
            case "privilege": return "#eef2ff";
            case "cosmetic": return "#d1fae5";
            case "physical": return "#e0f2fe";
            case "game_time": return "#ecfeff";
            default: return "#fef3c7";
        }
    }
}
