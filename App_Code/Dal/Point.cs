using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using LearnSite.DBUtility;

namespace LearnSite.Dal
{
    /// <summary>
    /// 积分系统数据访问：纯参数化 SQL。
    /// 所有“发放 / 扣除 / 兑换”都在一个事务里完成，靠唯一索引兜并发重复。
    /// </summary>
    public class Point
    {
        private static SqlParameter P(string name, object value)
        {
            return new SqlParameter(name, value == null ? DBNull.Value : value);
        }

        private static string ConnStr
        {
            get { return SqlHelper.connectionString; }
        }

        #region 账户 / 流水

        public LearnSite.Model.PointAccountInfo GetAccount(int ssid)
        {
            LearnSite.Model.PointAccountInfo m = null;
            string sql = "SELECT Sid,Ssid,Snum,Balance,TotalEarned,Updated FROM PointAccount WHERE Ssid=@ssid";
            DataSet ds = DbHelperSQL.Query(sql, P("@ssid", ssid));
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                DataRow r = ds.Tables[0].Rows[0];
                m = new LearnSite.Model.PointAccountInfo();
                m.Sid = Convert.ToInt32(r["Sid"]);
                m.Ssid = Convert.ToInt32(r["Ssid"]);
                m.Snum = r["Snum"] == DBNull.Value ? "" : r["Snum"].ToString();
                m.Balance = Convert.ToInt32(r["Balance"]);
                m.TotalEarned = Convert.ToInt32(r["TotalEarned"]);
                m.Updated = r["Updated"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(r["Updated"]);
            }
            return m;
        }

        public int Balance(int ssid)
        {
            object o = DbHelperSQL.GetSingle("SELECT ISNULL(Balance,0) FROM PointAccount WHERE Ssid=@ssid", P("@ssid", ssid));
            return o == null || o == DBNull.Value ? 0 : Convert.ToInt32(o);
        }

        public int TotalEarned(int ssid)
        {
            object o = DbHelperSQL.GetSingle("SELECT ISNULL(SUM(Delta),0) FROM PointLedger WHERE Ssid=@ssid AND Delta>0 AND Day>=@day",
                P("@ssid", ssid), P("@day", StatStart()));
            return o == null || o == DBNull.Value ? 0 : Convert.ToInt32(o);
        }

        /// <summary>积分统计起算日：每年 9 月 1 日（新学年）</summary>
        private static string StatStart()
        {
            DateTime now = DateTime.Now;
            int y = now.Month >= 9 ? now.Year : now.Year - 1;
            return new DateTime(y, 9, 1).ToString("yyyy-MM-dd");
        }

        public int SumToday(int ssid)
        {
            object o = DbHelperSQL.GetSingle("SELECT ISNULL(SUM(Delta),0) FROM PointLedger WHERE Ssid=@ssid AND Day=@day AND Delta>0",
                P("@ssid", ssid), P("@day", DateTime.Now.ToString("yyyy-MM-dd")));
            return o == null || o == DBNull.Value ? 0 : Convert.ToInt32(o);
        }

        public int SumWeek(int ssid)
        {
            DateTime monday = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek + (DateTime.Today.DayOfWeek == DayOfWeek.Sunday ? -6 : 1));
            object o = DbHelperSQL.GetSingle("SELECT ISNULL(SUM(Delta),0) FROM PointLedger WHERE Ssid=@ssid AND Delta>0 AND Day>=@day",
                P("@ssid", ssid), P("@day", monday.ToString("yyyy-MM-dd")));
            return o == null || o == DBNull.Value ? 0 : Convert.ToInt32(o);
        }

        /// <summary>本周消费（扣除为正数）</summary>
        public int SumWeekSpent(int ssid)
        {
            DateTime today = DateTime.Today;
            DateTime monday = today.AddDays(-(int)today.DayOfWeek + (today.DayOfWeek == DayOfWeek.Sunday ? -6 : 1));
            object o = DbHelperSQL.GetSingle("SELECT ISNULL(SUM(-Delta),0) FROM PointLedger WHERE Ssid=@ssid AND Delta<0 AND Day>=@day",
                P("@ssid", ssid), P("@day", monday.ToString("yyyy-MM-dd")));
            return o == null || o == DBNull.Value ? 0 : Convert.ToInt32(o);
        }

        /// <summary>上周获得积分</summary>
        public int SumLastWeekEarned(int ssid)
        {
            DateTime today = DateTime.Today;
            DateTime monday = today.AddDays(-(int)today.DayOfWeek + (today.DayOfWeek == DayOfWeek.Sunday ? -6 : 1));
            DateTime lastMonday = monday.AddDays(-7);
            object o = DbHelperSQL.GetSingle("SELECT ISNULL(SUM(Delta),0) FROM PointLedger WHERE Ssid=@ssid AND Delta>0 AND Day>=@d1 AND Day<@d2",
                P("@ssid", ssid), P("@d1", lastMonday.ToString("yyyy-MM-dd")), P("@d2", monday.ToString("yyyy-MM-dd")));
            return o == null || o == DBNull.Value ? 0 : Convert.ToInt32(o);
        }

        /// <summary>连续签到天数（以最近一次签到为起点，最多回溯 60 天）</summary>
        public int SignStreak(int ssid)
        {
            DataSet ds = DbHelperSQL.Query("SELECT DISTINCT TOP 60 CONVERT(varchar(10), Qdate, 120) AS d FROM Signin WHERE Qsid=@ssid ORDER BY d DESC",
                P("@ssid", ssid));
            if (ds == null || ds.Tables[0].Rows.Count == 0) { return 0; }

            HashSet<string> days = new HashSet<string>();
            foreach (DataRow r in ds.Tables[0].Rows)
            {
                days.Add(Convert.ToDateTime(r["d"]).ToString("yyyy-MM-dd"));
            }

            DateTime start = DateTime.Today;
            if (!days.Contains(start.ToString("yyyy-MM-dd")))
            {
                start = start.AddDays(-1);
                if (!days.Contains(start.ToString("yyyy-MM-dd"))) { return 0; }
            }

            int streak = 0;
            while (days.Contains(start.ToString("yyyy-MM-dd")))
            {
                streak++;
                start = start.AddDays(-1);
            }
            return streak;
        }

        /// <summary>本月完成：学案环节数、作品评分数</summary>
        public void MonthTasks(int ssid, out int lessons, out int works)
        {
            lessons = 0;
            works = 0;
            string first = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).ToString("yyyy-MM-dd");
            DataSet ds = DbHelperSQL.Query("SELECT Source, COUNT(*) AS c FROM PointLedger WHERE Ssid=@ssid AND Delta>0 AND Day>=@day AND Source IN ('lesson','work') GROUP BY Source",
                P("@ssid", ssid), P("@day", first));
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow r in ds.Tables[0].Rows)
                {
                    if (r["Source"].ToString() == "lesson") { lessons = Convert.ToInt32(r["c"]); }
                    else { works = Convert.ToInt32(r["c"]); }
                }
            }
        }

        /// <summary>累计兑换次数</summary>
        public int CountExchanges(int ssid)
        {
            object o = DbHelperSQL.GetSingle("SELECT COUNT(*) FROM PointExchange WHERE Ssid=@ssid", P("@ssid", ssid));
            return o == null || o == DBNull.Value ? 0 : Convert.ToInt32(o);
        }

        /// <summary>班级积分排名（1 起），total 返回班级总人数</summary>
        public int ClassRank(int ssid, int grade, int klass, out int total)
        {
            total = 0;
            if (grade <= 0 || klass <= 0) { return 0; }
            object cnt = DbHelperSQL.GetSingle("SELECT COUNT(*) FROM Students WHERE Sgrade=@g AND Sclass=@c",
                P("@g", grade), P("@c", klass));
            total = cnt == null || cnt == DBNull.Value ? 0 : Convert.ToInt32(cnt);

            object bal = DbHelperSQL.GetSingle("SELECT ISNULL(Balance,0) FROM PointAccount WHERE Ssid=@ssid", P("@ssid", ssid));
            int myBalance = bal == null || bal == DBNull.Value ? 0 : Convert.ToInt32(bal);

            string sql = "SELECT COUNT(*)+1 FROM PointAccount a INNER JOIN Students s ON s.Sid=a.Ssid "
                       + "WHERE s.Sgrade=@g AND s.Sclass=@c AND a.Balance>@bal";
            object rank = DbHelperSQL.GetSingle(sql, P("@g", grade), P("@c", klass), P("@bal", myBalance));
            return rank == null || rank == DBNull.Value ? 0 : Convert.ToInt32(rank);
        }

        /// <summary>明细分页；group = all / earn / spend / deduct</summary>
        public List<LearnSite.Model.PointLedgerItem> GetLedger(int ssid, string group, int pageIndex, int pageSize, out int total)
        {
            total = 0;
            string where = " WHERE Ssid=@ssid";
            if (group == "earn") { where += " AND Delta>0"; }
            else if (group == "spend") { where += " AND Source IN ('shop','game')"; }
            else if (group == "deduct") { where += " AND Delta<0 AND Source NOT IN ('shop','game')"; }
            else if (group == "attitude") { where += " AND Source='attitude'"; }
            else if (group == "lesson") { where += " AND Source='lesson'"; }
            else if (group == "work") { where += " AND Source IN ('work','grade')"; }
            else if (group == "signin") { where += " AND Source='signin'"; }
            else if (group == "typing") { where += " AND Source IN ('typing','board')"; }

            object cnt = DbHelperSQL.GetSingle("SELECT COUNT(*) FROM PointLedger" + where, P("@ssid", ssid));
            total = cnt == null || cnt == DBNull.Value ? 0 : Convert.ToInt32(cnt);

            if (pageIndex < 0) { pageIndex = 0; }
            if (pageSize <= 0) { pageSize = 12; }

            string sql = "SELECT * FROM ("
                + " SELECT ROW_NUMBER() OVER (ORDER BY Id DESC) AS rn, Id,Ssid,Snum,Source,ObjId,Delta,Balance,Note,Day,Operator,Created"
                + " FROM PointLedger" + where + ") t WHERE rn BETWEEN @start AND @end ORDER BY rn";
            DataSet ds = DbHelperSQL.Query(sql, P("@ssid", ssid), P("@start", pageIndex * pageSize + 1), P("@end", (pageIndex + 1) * pageSize));

            List<LearnSite.Model.PointLedgerItem> list = new List<LearnSite.Model.PointLedgerItem>();
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow r in ds.Tables[0].Rows)
                {
                    LearnSite.Model.PointLedgerItem m = new LearnSite.Model.PointLedgerItem();
                    m.Id = Convert.ToInt32(r["Id"]);
                    m.Ssid = Convert.ToInt32(r["Ssid"]);
                    m.Snum = r["Snum"] == DBNull.Value ? "" : r["Snum"].ToString();
                    m.Source = r["Source"].ToString();
                    m.ObjId = r["ObjId"] == DBNull.Value ? "" : r["ObjId"].ToString();
                    m.Delta = Convert.ToInt32(r["Delta"]);
                    m.Balance = Convert.ToInt32(r["Balance"]);
                    m.Note = r["Note"] == DBNull.Value ? "" : r["Note"].ToString();
                    m.Day = r["Day"].ToString().Trim();
                    m.Operator = r["Operator"] == DBNull.Value ? "" : r["Operator"].ToString();
                    m.Created = Convert.ToDateTime(r["Created"]);
                    list.Add(m);
                }
            }
            return list;
        }

        public List<LearnSite.Model.PointLedgerItem> GetRecent(int ssid, int top)
        {
            List<LearnSite.Model.PointLedgerItem> list = new List<LearnSite.Model.PointLedgerItem>();
            string sql = "SELECT TOP " + (top <= 0 ? 6 : top) + " * FROM PointLedger WHERE Ssid=@ssid ORDER BY Id DESC";
            DataSet ds = DbHelperSQL.Query(sql, P("@ssid", ssid));
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow r in ds.Tables[0].Rows)
                {
                    LearnSite.Model.PointLedgerItem m = new LearnSite.Model.PointLedgerItem();
                    m.Id = Convert.ToInt32(r["Id"]);
                    m.Ssid = Convert.ToInt32(r["Ssid"]);
                    m.Source = r["Source"].ToString();
                    m.ObjId = r["ObjId"] == DBNull.Value ? "" : r["ObjId"].ToString();
                    m.Delta = Convert.ToInt32(r["Delta"]);
                    m.Balance = Convert.ToInt32(r["Balance"]);
                    m.Note = r["Note"] == DBNull.Value ? "" : r["Note"].ToString();
                    m.Day = r["Day"].ToString().Trim();
                    m.Created = Convert.ToDateTime(r["Created"]);
                    list.Add(m);
                }
            }
            return list;
        }

        /// <summary>来源分布（只统计获得，按分值倒序）</summary>
        public List<LearnSite.Model.PointSourceStat> GetSourceStats(int ssid)
        {
            List<LearnSite.Model.PointSourceStat> list = new List<LearnSite.Model.PointSourceStat>();
            string sql = "SELECT Source, SUM(Delta) AS Total FROM PointLedger WHERE Ssid=@ssid AND Delta>0 AND Day>=@day GROUP BY Source ORDER BY SUM(Delta) DESC";
            DataSet ds = DbHelperSQL.Query(sql, P("@ssid", ssid), P("@day", StatStart()));
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow r in ds.Tables[0].Rows)
                {
                    LearnSite.Model.PointSourceStat m = new LearnSite.Model.PointSourceStat();
                    m.Source = r["Source"].ToString();
                    m.Total = Convert.ToInt32(r["Total"]);
                    list.Add(m);
                }
            }
            return list;
        }

        #endregion

        #region 发放 / 扣除（事务）

        /// <summary>
        /// 发放积分（delta>0）或扣减（delta<0）。
        /// 返回实际入账分值；0 表示被开关 / 上限 / 幂等 / 余额下限拦下。
        /// </summary>
        public int Apply(int ssid, string source, string objId, int delta, string note, string op, int dailyCap, int floor, bool applyCap)
        {
            if (ssid <= 0 || delta == 0) { return 0; }
            string day = DateTime.Now.ToString("yyyy-MM-dd");
            SqlConnection conn = new SqlConnection(ConnStr);
            conn.Open();
            SqlTransaction tx = conn.BeginTransaction(IsolationLevel.ReadCommitted);
            try
            {
                string snum = EnsureAccount(conn, tx, ssid);
                if (snum == null)
                {
                    tx.Rollback();
                    return 0;
                }

                int balance;
                SqlCommand cmd = new SqlCommand("SELECT Balance FROM PointAccount WITH (UPDLOCK,ROWLOCK) WHERE Ssid=@ssid", conn, tx);
                cmd.Parameters.AddWithValue("@ssid", ssid);
                object o = cmd.ExecuteScalar();
                if (o == null || o == DBNull.Value)
                {
                    tx.Rollback();
                    return 0;
                }
                balance = Convert.ToInt32(o);

                int allow = delta;
                if (delta > 0)
                {
                    if (applyCap && dailyCap > 0)
                    {
                        SqlCommand c2 = new SqlCommand("SELECT ISNULL(SUM(Delta),0) FROM PointLedger WHERE Ssid=@ssid AND Day=@day AND Delta>0", conn, tx);
                        c2.Parameters.AddWithValue("@ssid", ssid);
                        c2.Parameters.AddWithValue("@day", day);
                        int todayEarn = Convert.ToInt32(c2.ExecuteScalar());
                        int room = dailyCap - todayEarn;
                        if (room <= 0) { tx.Rollback(); return 0; }
                        if (allow > room) { allow = room; }
                    }
                }
                else
                {
                    int room = balance - floor;
                    if (room <= 0) { tx.Rollback(); return 0; }
                    if (-allow > room) { allow = -room; }
                }

                int newBalance = balance + allow;

                SqlCommand ins = new SqlCommand("INSERT PointLedger(Ssid,Snum,Source,ObjId,Delta,Balance,Note,Day,Operator,Created) "
                    + "VALUES(@ssid,@snum,@source,@objid,@delta,@balance,@note,@day,@op,GETDATE())", conn, tx);
                ins.Parameters.AddWithValue("@ssid", ssid);
                ins.Parameters.AddWithValue("@snum", (object)snum ?? DBNull.Value);
                ins.Parameters.AddWithValue("@source", source == null ? "" : source);
                ins.Parameters.AddWithValue("@objid", string.IsNullOrEmpty(objId) ? (object)DBNull.Value : objId);
                ins.Parameters.AddWithValue("@delta", allow);
                ins.Parameters.AddWithValue("@balance", newBalance);
                ins.Parameters.AddWithValue("@note", note == null ? "" : note);
                ins.Parameters.AddWithValue("@day", day);
                ins.Parameters.AddWithValue("@op", string.IsNullOrEmpty(op) ? "system" : op);
                ins.ExecuteNonQuery();

                SqlCommand upd = new SqlCommand("UPDATE PointAccount SET Balance=@balance, "
                    + "TotalEarned=TotalEarned + CASE WHEN @delta>0 THEN @delta ELSE 0 END, Updated=GETDATE() WHERE Ssid=@ssid", conn, tx);
                upd.Parameters.AddWithValue("@balance", newBalance);
                upd.Parameters.AddWithValue("@delta", allow);
                upd.Parameters.AddWithValue("@ssid", ssid);
                upd.ExecuteNonQuery();

                tx.Commit();
                return allow;
            }
            catch (SqlException ex)
            {
                try { tx.Rollback(); } catch { }
                if (ex.Number == 2601 || ex.Number == 2627) { return 0; }
                throw;
            }
            catch
            {
                try { tx.Rollback(); } catch { }
                throw;
            }
            finally
            {
                conn.Close();
            }
        }

        /// <summary>建账户（若不存在），返回学号；学生不存在返回 null</summary>
        private string EnsureAccount(SqlConnection conn, SqlTransaction tx, int ssid)
        {
            SqlCommand c = new SqlCommand("SELECT Snum FROM Students WHERE Sid=@ssid", conn, tx);
            c.Parameters.AddWithValue("@ssid", ssid);
            object o = c.ExecuteScalar();
            if (o == null || o == DBNull.Value) { return null; }
            string snum = o.ToString();

            SqlCommand ins = new SqlCommand("IF NOT EXISTS(SELECT 1 FROM PointAccount WHERE Ssid=@ssid) "
                + "INSERT PointAccount(Ssid,Snum,Balance,TotalEarned,Updated) VALUES(@ssid,@snum,0,0,GETDATE())", conn, tx);
            ins.Parameters.AddWithValue("@ssid", ssid);
            ins.Parameters.AddWithValue("@snum", snum);
            ins.ExecuteNonQuery();
            return snum;
        }

        #endregion

        #region 商店 / 兑换

        public List<LearnSite.Model.PointItem> GetItems(bool onlyOnSale)
        {
            List<LearnSite.Model.PointItem> list = new List<LearnSite.Model.PointItem>();
            string sql = "SELECT * FROM PointShopItem" + (onlyOnSale ? " WHERE Status=1" : "") + " ORDER BY Sort,ItemId";
            DataSet ds = DbHelperSQL.Query(sql);
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow r in ds.Tables[0].Rows) { list.Add(ItemFromRow(r)); }
            }
            return list;
        }

        public LearnSite.Model.PointItem GetItem(int itemId)
        {
            DataSet ds = DbHelperSQL.Query("SELECT * FROM PointShopItem WHERE ItemId=@id", P("@id", itemId));
            if (ds != null && ds.Tables[0].Rows.Count > 0) { return ItemFromRow(ds.Tables[0].Rows[0]); }
            return null;
        }

        private LearnSite.Model.PointItem ItemFromRow(DataRow r)
        {
            LearnSite.Model.PointItem m = new LearnSite.Model.PointItem();
            m.ItemId = Convert.ToInt32(r["ItemId"]);
            m.ItemName = r["ItemName"].ToString();
            m.ItemType = r["ItemType"].ToString();
            m.Icon = r["Icon"] == DBNull.Value ? "" : r["Icon"].ToString();
            m.Descr = r["Descr"] == DBNull.Value ? "" : r["Descr"].ToString();
            m.Price = Convert.ToInt32(r["Price"]);
            m.Stock = r["Stock"] == DBNull.Value ? -1 : Convert.ToInt32(r["Stock"]);
            m.LimitPerSession = r["LimitPerSession"] == DBNull.Value ? 1 : Convert.ToInt32(r["LimitPerSession"]);
            m.Status = Convert.ToByte(r["Status"]);
            m.Sort = Convert.ToInt32(r["Sort"]);
            m.Meta = r["Meta"] == DBNull.Value ? "" : r["Meta"].ToString();
            m.Updated = r["Updated"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(r["Updated"]);
            return m;
        }

        /// <summary>
        /// 兑换：校验商品 / 库存 / 本节限次 / 余额 → 写兑换记录 + 扣分流水 + 游戏券，全在一个事务。
        /// 返回 ExId（&gt;0 成功），失败时 msg 返回原因。
        /// </summary>
        public int Exchange(int ssid, int itemId, string session, decimal priceFactor, bool physicalNeedAudit, int gamePerSession, out string msg)
        {
            msg = "";
            string day = DateTime.Now.ToString("yyyy-MM-dd");
            SqlConnection conn = new SqlConnection(ConnStr);
            conn.Open();
            SqlTransaction tx = conn.BeginTransaction(IsolationLevel.ReadCommitted);
            try
            {
                string snum = EnsureAccount(conn, tx, ssid);
                if (snum == null) { msg = "学生信息不存在"; tx.Rollback(); return 0; }

                SqlCommand ci = new SqlCommand("SELECT * FROM PointShopItem WITH (UPDLOCK,ROWLOCK) WHERE ItemId=@id", conn, tx);
                ci.Parameters.AddWithValue("@id", itemId);
                DataTable dt = new DataTable();
                using (SqlDataReader rd = ci.ExecuteReader()) { dt.Load(rd); }
                if (dt.Rows.Count == 0) { msg = "商品不存在"; tx.Rollback(); return 0; }
                LearnSite.Model.PointItem item = ItemFromRow(dt.Rows[0]);
                if (item.Status != 1) { msg = "商品已下架"; tx.Rollback(); return 0; }
                if (item.Stock >= 0 && item.Stock <= 0) { msg = "商品已兑完"; tx.Rollback(); return 0; }

                int price = (int)Math.Round(item.Price * priceFactor, 0);
                if (price < 0) { price = 0; }

                int limit = item.LimitPerSession > 0 ? item.LimitPerSession : gamePerSession;
                if (!item.IsGame) { limit = item.LimitPerSession; }
                if (limit > 0)
                {
                    SqlCommand cl = new SqlCommand("SELECT COUNT(*) FROM PointExchange WHERE Ssid=@ssid AND ItemId=@item AND Day=@day AND ISNULL(Session,'')=@ses AND Status<>2", conn, tx);
                    cl.Parameters.AddWithValue("@ssid", ssid);
                    cl.Parameters.AddWithValue("@item", itemId);
                    cl.Parameters.AddWithValue("@day", day);
                    cl.Parameters.AddWithValue("@ses", session == null ? "" : session);
                    int used = Convert.ToInt32(cl.ExecuteScalar());
                    if (used >= limit) { msg = "本节已达兑换上限"; tx.Rollback(); return 0; }
                }

                if (item.IsGame)
                {
                    SqlCommand ct = new SqlCommand("SELECT COUNT(*) FROM PointGameTicket WHERE Ssid=@ssid AND Status=1 AND EndAt>GETDATE()", conn, tx);
                    ct.Parameters.AddWithValue("@ssid", ssid);
                    if (Convert.ToInt32(ct.ExecuteScalar()) > 0) { msg = "还有未用完的游戏券"; tx.Rollback(); return 0; }
                }

                SqlCommand cb = new SqlCommand("SELECT Balance FROM PointAccount WITH (UPDLOCK,ROWLOCK) WHERE Ssid=@ssid", conn, tx);
                cb.Parameters.AddWithValue("@ssid", ssid);
                int balance = Convert.ToInt32(cb.ExecuteScalar());
                if (balance < price) { msg = "积分不足，还差 " + (price - balance).ToString() + " 分"; tx.Rollback(); return 0; }

                bool needAudit = physicalNeedAudit && string.Equals(item.ItemType, "physical", StringComparison.OrdinalIgnoreCase);
                byte status = (byte)(needAudit ? 0 : 1);

                SqlCommand ce = new SqlCommand("INSERT PointExchange(Ssid,ItemId,Cost,Status,NeedAudit,Day,Session,Memo,Created) "
                    + "VALUES(@ssid,@item,@cost,@status,@need,@day,@ses,@memo,GETDATE()); SELECT CAST(SCOPE_IDENTITY() AS int);", conn, tx);
                ce.Parameters.AddWithValue("@ssid", ssid);
                ce.Parameters.AddWithValue("@item", itemId);
                ce.Parameters.AddWithValue("@cost", price);
                ce.Parameters.AddWithValue("@status", status);
                ce.Parameters.AddWithValue("@need", needAudit ? 1 : 0);
                ce.Parameters.AddWithValue("@day", day);
                ce.Parameters.AddWithValue("@ses", session == null ? "" : session);
                ce.Parameters.AddWithValue("@memo", item.ItemName);
                int exId = Convert.ToInt32(ce.ExecuteScalar());

                if (item.IsGame && !needAudit)
                {
                    int minutes = ParseMinutes(item.Meta, 10);
                    SqlCommand ct = new SqlCommand("INSERT PointGameTicket(Ssid,GameId,StartAt,EndAt,Status,Day,Session,ExId,Created) "
                        + "VALUES(@ssid,'game',GETDATE(),DATEADD(minute,@min,GETDATE()),1,@day,@ses,@ex,GETDATE())", conn, tx);
                    ct.Parameters.AddWithValue("@ssid", ssid);
                    ct.Parameters.AddWithValue("@min", minutes);
                    ct.Parameters.AddWithValue("@day", day);
                    ct.Parameters.AddWithValue("@ses", session == null ? "" : session);
                    ct.Parameters.AddWithValue("@ex", exId);
                    ct.ExecuteNonQuery();
                }

                if (item.Stock >= 0)
                {
                    SqlCommand cs = new SqlCommand("UPDATE PointShopItem SET Stock=Stock-1, Updated=GETDATE() WHERE ItemId=@id AND Stock>0", conn, tx);
                    cs.Parameters.AddWithValue("@id", itemId);
                    cs.ExecuteNonQuery();
                }

                int newBalance = balance - price;
                SqlCommand clg = new SqlCommand("INSERT PointLedger(Ssid,Snum,Source,ObjId,Delta,Balance,Note,Day,Operator,Created) "
                    + "VALUES(@ssid,@snum,'shop',@objid,@delta,@balance,@note,@day,@op,GETDATE())", conn, tx);
                clg.Parameters.AddWithValue("@ssid", ssid);
                clg.Parameters.AddWithValue("@snum", snum);
                clg.Parameters.AddWithValue("@objid", "EX" + exId.ToString());
                clg.Parameters.AddWithValue("@delta", -price);
                clg.Parameters.AddWithValue("@balance", newBalance);
                clg.Parameters.AddWithValue("@note", "兑换：" + item.ItemName);
                clg.Parameters.AddWithValue("@day", day);
                clg.Parameters.AddWithValue("@op", snum);
                clg.ExecuteNonQuery();

                SqlCommand ca = new SqlCommand("UPDATE PointAccount SET Balance=@balance, Updated=GETDATE() WHERE Ssid=@ssid", conn, tx);
                ca.Parameters.AddWithValue("@balance", newBalance);
                ca.Parameters.AddWithValue("@ssid", ssid);
                ca.ExecuteNonQuery();

                tx.Commit();
                return exId;
            }
            catch (SqlException ex)
            {
                try { tx.Rollback(); } catch { }
                if (ex.Number == 2601 || ex.Number == 2627) { msg = "请勿重复提交"; return 0; }
                msg = "兑换失败：" + ex.Message;
                return 0;
            }
            catch (Exception ex)
            {
                try { tx.Rollback(); } catch { }
                msg = "兑换失败：" + ex.Message;
                return 0;
            }
            finally
            {
                conn.Close();
            }
        }

        private static int ParseMinutes(string meta, int def)
        {
            if (string.IsNullOrEmpty(meta)) { return def; }
            int idx = meta.IndexOf("minutes", StringComparison.OrdinalIgnoreCase);
            if (idx < 0) { return def; }
            int colon = meta.IndexOf(':', idx);
            if (colon < 0) { return def; }
            string num = "";
            for (int i = colon + 1; i < meta.Length; i++)
            {
                char c = meta[i];
                if (c >= '0' && c <= '9') { num += c; }
                else if (num.Length > 0) { break; }
            }
            int n;
            if (int.TryParse(num, out n) && n > 0 && n <= 180) { return n; }
            return def;
        }

        public List<LearnSite.Model.PointExchangeItem> GetExchanges(int ssid, int top)
        {
            string sql = "SELECT TOP " + (top <= 0 ? 20 : top) + " e.*, s.Snum, s.Sname, i.ItemName, i.Icon, i.ItemType "
                + "FROM PointExchange e LEFT JOIN Students s ON s.Sid=e.Ssid LEFT JOIN PointShopItem i ON i.ItemId=e.ItemId "
                + "WHERE e.Ssid=@ssid ORDER BY e.ExId DESC";
            return ExchangeList(sql, P("@ssid", ssid));
        }

        public List<LearnSite.Model.PointExchangeItem> GetPendingExchanges()
        {
            string sql = "SELECT e.*, s.Snum, s.Sname, i.ItemName, i.Icon, i.ItemType "
                + "FROM PointExchange e LEFT JOIN Students s ON s.Sid=e.Ssid LEFT JOIN PointShopItem i ON i.ItemId=e.ItemId "
                + "WHERE e.NeedAudit=1 AND e.Status=0 ORDER BY e.ExId DESC";
            return ExchangeList(sql);
        }

        public List<LearnSite.Model.PointExchangeItem> GetExchangesByDay(string day, int top)
        {
            string sql = "SELECT TOP " + (top <= 0 ? 50 : top) + " e.*, s.Snum, s.Sname, i.ItemName, i.Icon, i.ItemType "
                + "FROM PointExchange e LEFT JOIN Students s ON s.Sid=e.Ssid LEFT JOIN PointShopItem i ON i.ItemId=e.ItemId "
                + "WHERE e.Day=@day ORDER BY e.ExId DESC";
            return ExchangeList(sql, P("@day", day));
        }

        private List<LearnSite.Model.PointExchangeItem> ExchangeList(string sql, params SqlParameter[] ps)
        {
            List<LearnSite.Model.PointExchangeItem> list = new List<LearnSite.Model.PointExchangeItem>();
            DataSet ds = DbHelperSQL.Query(sql, ps);
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow r in ds.Tables[0].Rows)
                {
                    LearnSite.Model.PointExchangeItem m = new LearnSite.Model.PointExchangeItem();
                    m.ExId = Convert.ToInt32(r["ExId"]);
                    m.Ssid = Convert.ToInt32(r["Ssid"]);
                    m.Snum = r["Snum"] == DBNull.Value ? "" : r["Snum"].ToString();
                    m.Sname = r.Table.Columns.Contains("Sname") && r["Sname"] != DBNull.Value ? r["Sname"].ToString() : "";
                    m.ItemId = Convert.ToInt32(r["ItemId"]);
                    m.ItemName = r.Table.Columns.Contains("ItemName") && r["ItemName"] != DBNull.Value ? r["ItemName"].ToString() : ("#" + m.ItemId);
                    m.Icon = r.Table.Columns.Contains("Icon") && r["Icon"] != DBNull.Value ? r["Icon"].ToString() : "🎁";
                    m.ItemType = r.Table.Columns.Contains("ItemType") && r["ItemType"] != DBNull.Value ? r["ItemType"].ToString() : "";
                    m.Cost = Convert.ToInt32(r["Cost"]);
                    m.Status = Convert.ToByte(r["Status"]);
                    m.NeedAudit = Convert.ToBoolean(r["NeedAudit"]);
                    m.Auditor = r["Auditor"] == DBNull.Value ? "" : r["Auditor"].ToString();
                    m.Audited = r["Audited"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(r["Audited"]);
                    m.Day = r["Day"].ToString().Trim();
                    m.Session = r["Session"] == DBNull.Value ? "" : r["Session"].ToString();
                    m.Memo = r["Memo"] == DBNull.Value ? "" : r["Memo"].ToString();
                    m.Created = Convert.ToDateTime(r["Created"]);
                    list.Add(m);
                }
            }
            return list;
        }

        /// <summary>审核兑换：pass=true 通过（实物变已发放），false 取消并退款</summary>
        public bool AuditExchange(int exId, bool pass, string auditor, int floor)
        {
            string day = DateTime.Now.ToString("yyyy-MM-dd");
            SqlConnection conn = new SqlConnection(ConnStr);
            conn.Open();
            SqlTransaction tx = conn.BeginTransaction(IsolationLevel.ReadCommitted);
            try
            {
                SqlCommand c = new SqlCommand("SELECT e.Ssid,e.Cost,e.ItemId,e.Status,i.Stock,i.ItemName FROM PointExchange e "
                    + "LEFT JOIN PointShopItem i ON i.ItemId=e.ItemId WHERE e.ExId=@id", conn, tx);
                c.Parameters.AddWithValue("@id", exId);
                DataTable dt = new DataTable();
                using (SqlDataReader rd = c.ExecuteReader()) { dt.Load(rd); }
                if (dt.Rows.Count == 0) { tx.Rollback(); return false; }
                DataRow r = dt.Rows[0];
                int ssid = Convert.ToInt32(r["Ssid"]);
                int cost = Convert.ToInt32(r["Cost"]);
                int itemId = Convert.ToInt32(r["ItemId"]);
                byte status = Convert.ToByte(r["Status"]);
                if (status != 0) { tx.Rollback(); return false; }

                if (pass)
                {
                    SqlCommand up = new SqlCommand("UPDATE PointExchange SET Status=1, Auditor=@au, Audited=GETDATE() WHERE ExId=@id", conn, tx);
                    up.Parameters.AddWithValue("@au", auditor == null ? "" : auditor);
                    up.Parameters.AddWithValue("@id", exId);
                    up.ExecuteNonQuery();
                }
                else
                {
                    SqlCommand up = new SqlCommand("UPDATE PointExchange SET Status=2, Auditor=@au, Audited=GETDATE(), Memo=ISNULL(Memo,'')+'（已取消退款）' WHERE ExId=@id", conn, tx);
                    up.Parameters.AddWithValue("@au", auditor == null ? "" : auditor);
                    up.Parameters.AddWithValue("@id", exId);
                    up.ExecuteNonQuery();

                    // 退款（不占每日上限）
                    SqlCommand cb = new SqlCommand("SELECT Balance FROM PointAccount WITH (UPDLOCK,ROWLOCK) WHERE Ssid=@ssid", conn, tx);
                    cb.Parameters.AddWithValue("@ssid", ssid);
                    int balance = Convert.ToInt32(cb.ExecuteScalar());
                    int newBalance = balance + cost;
                    SqlCommand clg = new SqlCommand("INSERT PointLedger(Ssid,Snum,Source,ObjId,Delta,Balance,Note,Day,Operator,Created) "
                        + "VALUES(@ssid,(SELECT Snum FROM Students WHERE Sid=@ssid),'adjust',@objid,@delta,@balance,'兑换取消退款',@day,@op,GETDATE())", conn, tx);
                    clg.Parameters.AddWithValue("@ssid", ssid);
                    clg.Parameters.AddWithValue("@objid", "REF" + exId.ToString());
                    clg.Parameters.AddWithValue("@delta", cost);
                    clg.Parameters.AddWithValue("@balance", newBalance);
                    clg.Parameters.AddWithValue("@day", day);
                    clg.Parameters.AddWithValue("@op", auditor == null ? "system" : auditor);
                    clg.ExecuteNonQuery();

                    SqlCommand ca = new SqlCommand("UPDATE PointAccount SET Balance=@balance, TotalEarned=TotalEarned+@cost, Updated=GETDATE() WHERE Ssid=@ssid", conn, tx);
                    ca.Parameters.AddWithValue("@balance", newBalance);
                    ca.Parameters.AddWithValue("@cost", cost);
                    ca.Parameters.AddWithValue("@ssid", ssid);
                    ca.ExecuteNonQuery();

                    if (r["Stock"] != DBNull.Value && Convert.ToInt32(r["Stock"]) >= 0)
                    {
                        SqlCommand cs = new SqlCommand("UPDATE PointShopItem SET Stock=Stock+1 WHERE ItemId=@id", conn, tx);
                        cs.Parameters.AddWithValue("@id", itemId);
                        cs.ExecuteNonQuery();
                    }
                }

                tx.Commit();
                return true;
            }
            catch
            {
                try { tx.Rollback(); } catch { }
                return false;
            }
            finally
            {
                conn.Close();
            }
        }

        #endregion

        #region 游戏券

        public LearnSite.Model.PointTicket GetTicket(int gid)
        {
            DataSet ds = DbHelperSQL.Query("SELECT * FROM PointGameTicket WHERE Gid=@gid", P("@gid", gid));
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                DataRow r = ds.Tables[0].Rows[0];
                LearnSite.Model.PointTicket m = new LearnSite.Model.PointTicket();
                m.Gid = Convert.ToInt32(r["Gid"]);
                m.Ssid = Convert.ToInt32(r["Ssid"]);
                m.GameId = r["GameId"].ToString();
                m.StartAt = Convert.ToDateTime(r["StartAt"]);
                m.EndAt = Convert.ToDateTime(r["EndAt"]);
                m.Status = Convert.ToByte(r["Status"]);
                m.Day = r["Day"].ToString().Trim();
                m.Session = r["Session"] == DBNull.Value ? "" : r["Session"].ToString();
                m.ExId = r["ExId"] == DBNull.Value ? 0 : Convert.ToInt32(r["ExId"]);
                m.Created = Convert.ToDateTime(r["Created"]);
                return m;
            }
            return null;
        }

        public List<LearnSite.Model.PointTicket> GetActiveTickets(int ssid)
        {
            List<LearnSite.Model.PointTicket> list = new List<LearnSite.Model.PointTicket>();
            string sql = "SELECT * FROM PointGameTicket WHERE Ssid=@ssid AND Status=1 AND EndAt>GETDATE() ORDER BY EndAt";
            DataSet ds = DbHelperSQL.Query(sql, P("@ssid", ssid));
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow r in ds.Tables[0].Rows)
                {
                    LearnSite.Model.PointTicket m = new LearnSite.Model.PointTicket();
                    m.Gid = Convert.ToInt32(r["Gid"]);
                    m.Ssid = Convert.ToInt32(r["Ssid"]);
                    m.GameId = r["GameId"].ToString();
                    m.StartAt = Convert.ToDateTime(r["StartAt"]);
                    m.EndAt = Convert.ToDateTime(r["EndAt"]);
                    m.Status = Convert.ToByte(r["Status"]);
                    m.Day = r["Day"].ToString().Trim();
                    list.Add(m);
                }
            }
            return list;
        }

        public List<LearnSite.Model.PointTicket> GetTickets(int ssid, int top)
        {
            List<LearnSite.Model.PointTicket> list = new List<LearnSite.Model.PointTicket>();
            string sql = "SELECT TOP " + (top <= 0 ? 10 : top) + " * FROM PointGameTicket WHERE Ssid=@ssid ORDER BY Gid DESC";
            DataSet ds = DbHelperSQL.Query(sql, P("@ssid", ssid));
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow r in ds.Tables[0].Rows)
                {
                    list.Add(TicketFromRow(r));
                }
            }
            return list;
        }

        private LearnSite.Model.PointTicket TicketFromRow(DataRow r)
        {
            LearnSite.Model.PointTicket m = new LearnSite.Model.PointTicket();
            m.Gid = Convert.ToInt32(r["Gid"]);
            m.Ssid = Convert.ToInt32(r["Ssid"]);
            m.GameId = r["GameId"].ToString();
            m.StartAt = Convert.ToDateTime(r["StartAt"]);
            m.EndAt = Convert.ToDateTime(r["EndAt"]);
            m.Status = Convert.ToByte(r["Status"]);
            m.Day = r["Day"].ToString().Trim();
            m.Session = r["Session"] == DBNull.Value ? "" : r["Session"].ToString();
            m.ExId = r["ExId"] == DBNull.Value ? 0 : Convert.ToInt32(r["ExId"]);
            m.Created = Convert.ToDateTime(r["Created"]);
            return m;
        }

        public bool CloseTicket(int gid, int status)
        {
            string sql = "UPDATE PointGameTicket SET Status=@st WHERE Gid=@gid AND Status=1";
            return DbHelperSQL.ExecuteSql(sql, P("@st", status), P("@gid", gid)) > 0;
        }

        public DataTable GetTicketsByDay(string day)
        {
            string sql = "SELECT TOP 100 t.*, s.Sname, s.Snum FROM PointGameTicket t LEFT JOIN Students s ON s.Sid=t.Ssid "
                + "WHERE t.Day=@day ORDER BY t.Gid DESC";
            DataSet ds = DbHelperSQL.Query(sql, P("@day", day));
            return ds == null ? null : ds.Tables[0];
        }

        /// <summary>教师发放免积分券（不扣分、不占本节限次）</summary>
        public int GiveTicket(int ssid, int minutes, string session, string op)
        {
            string day = DateTime.Now.ToString("yyyy-MM-dd");
            string sql = "INSERT PointGameTicket(Ssid,GameId,StartAt,EndAt,Status,Day,Session,ExId,Created) "
                + "VALUES(@ssid,'free',GETDATE(),DATEADD(minute,@min,GETDATE()),1,@day,@ses,0,GETDATE()); SELECT CAST(SCOPE_IDENTITY() AS int);";
            object o = DbHelperSQL.GetSingle(sql, P("@ssid", ssid), P("@min", minutes), P("@day", day), P("@ses", session));
            return o == null || o == DBNull.Value ? 0 : Convert.ToInt32(o);
        }

        #endregion

        #region 参数 / 统计

        public DataTable GetAllConfig()
        {
            DataSet ds = DbHelperSQL.Query("SELECT CfgKey,CfgValue,CfgGroup,Memo,UpdatedBy,Updated FROM PointConfig ORDER BY CfgGroup,CfgKey");
            return ds == null ? null : ds.Tables[0];
        }

        public void SaveConfig(string key, string value, string op)
        {
            string sql = "IF EXISTS(SELECT 1 FROM PointConfig WHERE CfgKey=@k) "
                + "UPDATE PointConfig SET CfgValue=@v, Updated=GETDATE(), UpdatedBy=@op WHERE CfgKey=@k "
                + "ELSE INSERT PointConfig(CfgKey,CfgValue,CfgGroup,Memo,Updated,UpdatedBy) VALUES(@k,@v,'其他','',GETDATE(),@op)";
            DbHelperSQL.ExecuteSql(sql, P("@k", key), P("@v", value), P("@op", op));
        }

        public void SaveItem(LearnSite.Model.PointItem m)
        {
            if (m.ItemId > 0)
            {
                string sql = "UPDATE PointShopItem SET ItemName=@name,ItemType=@type,Icon=@icon,Descr=@descr,Price=@price,"
                    + "Stock=@stock,LimitPerSession=@limit,Status=@status,Sort=@sort,Meta=@meta,Updated=GETDATE() WHERE ItemId=@id";
                DbHelperSQL.ExecuteSql(sql, P("@name", m.ItemName), P("@type", m.ItemType), P("@icon", m.Icon), P("@descr", m.Descr),
                    P("@price", m.Price), P("@stock", m.Stock), P("@limit", m.LimitPerSession), P("@status", m.Status),
                    P("@sort", m.Sort), P("@meta", m.Meta), P("@id", m.ItemId));
            }
            else
            {
                string sql = "INSERT PointShopItem(ItemName,ItemType,Icon,Descr,Price,Stock,LimitPerSession,Status,Sort,Meta,Updated) "
                    + "VALUES(@name,@type,@icon,@descr,@price,@stock,@limit,@status,@sort,@meta,GETDATE())";
                DbHelperSQL.ExecuteSql(sql, P("@name", m.ItemName), P("@type", m.ItemType), P("@icon", m.Icon), P("@descr", m.Descr),
                    P("@price", m.Price), P("@stock", m.Stock), P("@limit", m.LimitPerSession), P("@status", m.Status),
                    P("@sort", m.Sort), P("@meta", m.Meta));
            }
        }

        public void DeleteItem(int itemId)
        {
            DbHelperSQL.ExecuteSql("DELETE FROM PointShopItem WHERE ItemId=@id AND NOT EXISTS(SELECT 1 FROM PointExchange WHERE ItemId=@id)", P("@id", itemId));
        }

        public int CountTodayLedger()
        {
            object o = DbHelperSQL.GetSingle("SELECT COUNT(*) FROM PointLedger WHERE Created>=CONVERT(datetime,CONVERT(varchar(10),GETDATE(),120))");
            return o == null ? 0 : Convert.ToInt32(o);
        }

        public int CountPending()
        {
            object o = DbHelperSQL.GetSingle("SELECT COUNT(*) FROM PointExchange WHERE NeedAudit=1 AND Status=0");
            return o == null ? 0 : Convert.ToInt32(o);
        }

        public int CountItems()
        {
            object o = DbHelperSQL.GetSingle("SELECT COUNT(*) FROM PointShopItem WHERE Status=1");
            return o == null ? 0 : Convert.ToInt32(o);
        }

        public int CountTicketsToday()
        {
            object o = DbHelperSQL.GetSingle("SELECT COUNT(*) FROM PointGameTicket WHERE Day=@day", P("@day", DateTime.Now.ToString("yyyy-MM-dd")));
            return o == null ? 0 : Convert.ToInt32(o);
        }

        public int SumTodayAll()
        {
            object o = DbHelperSQL.GetSingle("SELECT ISNULL(SUM(Delta),0) FROM PointLedger WHERE Day=@day AND Delta>0", P("@day", DateTime.Now.ToString("yyyy-MM-dd")));
            return o == null ? 0 : Convert.ToInt32(o);
        }

        public DataTable GetTopBoard(int top)
        {
            string sql = "SELECT TOP " + (top <= 0 ? 10 : top) + " s.Sname,s.Sgrade,s.Sclass,ISNULL(a.Balance,0) AS Balance,ISNULL(a.TotalEarned,0) AS TotalEarned "
                + "FROM PointAccount a INNER JOIN Students s ON s.Sid=a.Ssid ORDER BY a.Balance DESC,s.Snum";
            DataSet ds = DbHelperSQL.Query(sql);
            return ds == null ? null : ds.Tables[0];
        }

        public DataTable GetClassBoard(int grade, int klass, int top)
        {
            string sql = "SELECT TOP " + (top <= 0 ? 50 : top) + " s.Sid,s.Snum,s.Sname,ISNULL(a.Balance,0) AS Balance,ISNULL(a.TotalEarned,0) AS TotalEarned "
                + "FROM Students s LEFT JOIN PointAccount a ON a.Ssid=s.Sid WHERE s.Sgrade=@g AND s.Sclass=@c "
                + "ORDER BY ISNULL(a.Balance,0) DESC,s.Snum";
            DataSet ds = DbHelperSQL.Query(sql, P("@g", grade), P("@c", klass));
            return ds == null ? null : ds.Tables[0];
        }

        #endregion
    }
}
