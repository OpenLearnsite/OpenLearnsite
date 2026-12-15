using System;
using System.Collections.Generic;
using System.Data;
using LearnSite.Common;
using LearnSite.Dal;
using LearnSite.Model;

namespace LearnSite.Bll
{
    /// <summary>积分业务门面：页面只调这里，校验与事务都下沉到 Dal。</summary>
    public class Point
    {
        private readonly LearnSite.Dal.Point dal = new LearnSite.Dal.Point();

        // ---------- 读 ----------

        public PointAccountInfo Account(int ssid) { return dal.GetAccount(ssid); }
        public int Balance(int ssid) { return dal.Balance(ssid); }
        public int TotalEarned(int ssid) { return dal.TotalEarned(ssid); }
        public int TodayEarned(int ssid) { return dal.SumToday(ssid); }
        public int WeekEarned(int ssid) { return dal.SumWeek(ssid); }
        public int WeekSpent(int ssid) { return dal.SumWeekSpent(ssid); }
        public int LastWeekEarned(int ssid) { return dal.SumLastWeekEarned(ssid); }
        public int SignStreak(int ssid) { return dal.SignStreak(ssid); }
        public void MonthTasks(int ssid, out int lessons, out int works) { dal.MonthTasks(ssid, out lessons, out works); }
        public int ExchangeCount(int ssid) { return dal.CountExchanges(ssid); }
        public int TodayEarnedAll() { return dal.SumTodayAll(); }
        public int ClassRank(int ssid, int grade, int klass, out int total) { return dal.ClassRank(ssid, grade, klass, out total); }

        public List<PointLedgerItem> Ledger(int ssid, string group, int pageIndex, int pageSize, out int total)
        {
            return dal.GetLedger(ssid, group, pageIndex, pageSize, out total);
        }

        public List<PointLedgerItem> Recent(int ssid, int top) { return dal.GetRecent(ssid, top); }
        public List<PointSourceStat> SourceStats(int ssid) { return dal.GetSourceStats(ssid); }

        public List<PointItem> Items(bool onlyOnSale) { return dal.GetItems(onlyOnSale); }
        public PointItem Item(int itemId) { return dal.GetItem(itemId); }

        public int PriceOf(PointItem item)
        {
            if (item == null) { return 0; }
            decimal factor = PointEngine.DecimalCfg("ShopPriceFactor", 1.0m);
            int p = (int)Math.Round(item.Price * factor, 0);
            return p < 0 ? 0 : p;
        }

        public List<PointExchangeItem> Exchanges(int ssid, int top) { return dal.GetExchanges(ssid, top); }
        public List<PointExchangeItem> PendingExchanges() { return dal.GetPendingExchanges(); }
        public List<PointExchangeItem> ExchangesOfDay(string day) { return dal.GetExchangesByDay(day, 50); }
        public List<PointTicket> ActiveTickets(int ssid) { return dal.GetActiveTickets(ssid); }
        public List<PointTicket> Tickets(int ssid, int top) { return dal.GetTickets(ssid, top); }
        public PointTicket Ticket(int gid) { return dal.GetTicket(gid); }
        public DataTable ConfigTable() { return dal.GetAllConfig(); }
        public DataTable ClassBoard(int grade, int klass, int top) { return dal.GetClassBoard(grade, klass, top); }
        public DataTable TopBoard(int top) { return dal.GetTopBoard(top); }

        public int StatTodayLedger() { return dal.CountTodayLedger(); }
        public int StatPending() { return dal.CountPending(); }
        public int StatItems() { return dal.CountItems(); }
        public int StatTicketsToday() { return dal.CountTicketsToday(); }
        public DataTable TicketsOfDay(string day) { return dal.GetTicketsByDay(day); }

        // ---------- 兑换 ----------

        /// <summary>学生兑换商品；返回 ExId，失败时 msg 带原因。</summary>
        public int Exchange(int ssid, int itemId, string session, string operatorName, out string msg)
        {
            msg = "";
            if (!PointEngine.BoolCfg("EnableShop", true)) { msg = "积分商店暂未开放"; return 0; }
            PointItem item = Item(itemId);
            if (item == null || !item.OnSale) { msg = "商品不存在或已下架"; return 0; }

            int exId = dal.Exchange(ssid, itemId, session,
                PointEngine.DecimalCfg("ShopPriceFactor", 1.0m),
                PointEngine.BoolCfg("PhysicalNeedAudit", true),
                PointEngine.IntCfg("GamePerSession", 2), out msg);
            return exId;
        }

        /// <summary>免积分模式发放游戏券（不扣分、不占本节限次）</summary>
        public int GrantFreeTicket(int ssid, int minutes, string session, string operatorName)
        {
            if (!PointEngine.BoolCfg("EnableShop", true)) { return 0; }
            if (minutes <= 0) { minutes = PointEngine.IntCfg("GameMinutes", 10); }
            return dal.GiveTicket(ssid, minutes, session, operatorName);
        }

        public bool CloseTicket(int gid, int status)
        {
            if (status <= 0) { status = 3; }
            return dal.CloseTicket(gid, status);
        }

        public bool Audit(int exId, bool pass, string auditor)
        {
            return dal.AuditExchange(exId, pass, auditor, PointEngine.IntCfg("DailyFloor", 0));
        }

        // ---------- 教师 ----------

        public int Adjust(int ssid, int delta, string note, string operatorName)
        {
            return PointEngine.Adjust(ssid, delta, note, operatorName);
        }

        public void SaveConfig(string key, string value, string operatorName)
        {
            dal.SaveConfig(key, value, operatorName);
            PointConfig.ClearCache();
        }

        public void SaveItem(PointItem item)
        {
            dal.SaveItem(item);
        }

        public void DeleteItem(int itemId)
        {
            dal.DeleteItem(itemId);
        }

        public string GetTicketGames()
        {
            return PointConfig.Str("GameList", "sokoban|推箱子;wuziqi|五子棋;ztype|打字游戏;fruitninja|键盘水果忍者;typing|打字PK;chess|象棋");
        }
    }
}
