using System;
using System.Collections.Generic;

namespace LearnSite.Model
{
    /// <summary>积分账户（PointAccount）</summary>
    public class PointAccountInfo
    {
        public int Sid { get; set; }
        public int Ssid { get; set; }
        public string Snum { get; set; }
        public int Balance { get; set; }
        public int TotalEarned { get; set; }
        public DateTime Updated { get; set; }
    }

    /// <summary>积分流水（PointLedger）</summary>
    public class PointLedgerItem
    {
        public int Id { get; set; }
        public int Ssid { get; set; }
        public string Snum { get; set; }
        public string Source { get; set; }
        public string ObjId { get; set; }
        public int Delta { get; set; }
        public int Balance { get; set; }
        public string Note { get; set; }
        public string Day { get; set; }
        public string Operator { get; set; }
        public DateTime Created { get; set; }

        /// <summary>来源中文名</summary>
        public string SourceName
        {
            get { return PointSource.Name(Source); }
        }
    }

    /// <summary>积分来源字典</summary>
    public static class PointSource
    {
        public static string Name(string source)
        {
            switch ((source == null ? "" : source).ToLower())
            {
                case "signin": return "每日签到";
                case "attitude": return "课堂表现";
                case "lesson": return "学案环节";
                case "work": return "作品评分";
                case "grade": return "总评等第";
                case "typing": return "键盘打字";
                case "board": return "周榜奖励";
                case "shop": return "商店兑换";
                case "game": return "游戏时长";
                case "adjust": return "教师调整";
                default: return source == null ? "其他" : source;
            }
        }

        /// <summary>明细筛选分组：earn / spend / deduct / all</summary>
        public static string Group(string source)
        {
            switch ((source == null ? "" : source).ToLower())
            {
                case "shop":
                case "game":
                    return "spend";
                case "attitude":
                    return "deduct";
                default:
                    return "earn";
            }
        }
    }

    /// <summary>积分商店商品（PointShopItem）</summary>
    public class PointItem
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string ItemType { get; set; }
        public string Icon { get; set; }
        public string Descr { get; set; }
        public int Price { get; set; }
        public int Stock { get; set; }
        public int LimitPerSession { get; set; }
        public byte Status { get; set; }
        public int Sort { get; set; }
        public string Meta { get; set; }
        public DateTime Updated { get; set; }

        public bool IsGame
        {
            get { return string.Equals(ItemType, "game_time", StringComparison.OrdinalIgnoreCase); }
        }

        public bool OnSale
        {
            get { return Status == 1; }
        }

        public string TypeName
        {
            get
            {
                switch ((ItemType == null ? "" : ItemType).ToLower())
                {
                    case "game_time": return "游戏时长";
                    case "privilege": return "特权卡";
                    case "cosmetic": return "荣誉装扮";
                    case "physical": return "实物奖励";
                    default: return ItemType;
                }
            }
        }
    }

    /// <summary>兑换记录（PointExchange）</summary>
    public class PointExchangeItem
    {
        public int ExId { get; set; }
        public int Ssid { get; set; }
        public string Snum { get; set; }
        public string Sname { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string Icon { get; set; }
        public string ItemType { get; set; }
        public int Cost { get; set; }
        public byte Status { get; set; }
        public bool NeedAudit { get; set; }
        public string Auditor { get; set; }
        public DateTime Audited { get; set; }
        public string Day { get; set; }
        public string Session { get; set; }
        public string Memo { get; set; }
        public DateTime Created { get; set; }

        public string StatusName
        {
            get
            {
                if (Status == 1) return "已完成";
                if (Status == 2) return "已取消";
                return NeedAudit ? "待审核" : "待发放";
            }
        }
    }

    /// <summary>游戏时长券（PointGameTicket）</summary>
    public class PointTicket
    {
        public int Gid { get; set; }
        public int Ssid { get; set; }
        public string GameId { get; set; }
        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; }
        public byte Status { get; set; }
        public string Day { get; set; }
        public string Session { get; set; }
        public int ExId { get; set; }
        public DateTime Created { get; set; }
    }

    /// <summary>等级定义（按累计获得计算，只升不降）</summary>
    public class PointLevel
    {
        public int Index { get; set; }
        public string Name { get; set; }
        public string Icon { get; set; }
        public int Min { get; set; }
        public int Next { get; set; }
        public string NextName { get; set; }

        public int Need
        {
            get { return Next > 0 ? Next - Min : 0; }
        }

        public static readonly PointLevel[] All = new PointLevel[]
        {
            new PointLevel { Index = 1, Name = "幼苗", Icon = "🌱", Min = 0,    Next = 100,  NextName = "新芽" },
            new PointLevel { Index = 2, Name = "新芽", Icon = "🌿", Min = 100,  Next = 300,  NextName = "小花" },
            new PointLevel { Index = 3, Name = "小花", Icon = "🌸", Min = 300,  Next = 600,  NextName = "小树" },
            new PointLevel { Index = 4, Name = "小树", Icon = "🌳", Min = 600,  Next = 1000, NextName = "大树" },
            new PointLevel { Index = 5, Name = "大树", Icon = "🌲", Min = 1000, Next = 1500, NextName = "森林之王" },
            new PointLevel { Index = 6, Name = "森林之王", Icon = "👑", Min = 1500, Next = 0, NextName = "" }
        };

        public static PointLevel Of(int totalEarned)
        {
            PointLevel hit = All[0];
            for (int i = 0; i < All.Length; i++)
            {
                if (totalEarned >= All[i].Min) { hit = All[i]; }
            }
            return hit;
        }

        /// <summary>到下一等级的进度百分比（0~100）</summary>
        public static int Percent(int totalEarned, PointLevel lv)
        {
            if (lv == null || lv.Next <= 0) { return 100; }
            int span = lv.Next - lv.Min;
            if (span <= 0) { return 100; }
            int done = totalEarned - lv.Min;
            if (done < 0) { done = 0; }
            if (done > span) { done = span; }
            return (int)Math.Round(done * 100.0 / span);
        }
    }

    /// <summary>来源分布（统计用）</summary>
    public class PointSourceStat
    {
        public string Source { get; set; }
        public int Total { get; set; }
        public string Name
        {
            get { return PointSource.Name(Source); }
        }
    }
}
