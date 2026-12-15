/* ============================================================
   03 结构 · 积分系统（账户 / 流水 / 配置 / 商品 / 兑换 / 游戏券）
   ------------------------------------------------------------
   · 只做「建表 / 加字段 / 建索引」，不含任何 DELETE、备份表、清空动作
   · 每段都有存在性判断，重复执行安全
   · 建议执行顺序：01 打字 -> 02 课前检查 -> 03 积分 -> 04 字库数据
   ============================================================ */

-- ---------- PointAccount ----------
IF OBJECT_ID(N'[dbo].[PointAccount]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[PointAccount](
        [Sid] [int] IDENTITY(1,1) NOT NULL,
        [Ssid] [int] NOT NULL,
        [Snum] [nvarchar](50) NULL,
        [Balance] [int] NOT NULL DEFAULT(((0))),
        [TotalEarned] [int] NOT NULL DEFAULT(((0))),
        [Updated] [datetime] NULL
    CONSTRAINT [PK__PointAcc__CA1E5D78FBCBF59C] PRIMARY KEY CLUSTERED ([Sid] ASC)
    )
END

-- ---------- PointLedger ----------
IF OBJECT_ID(N'[dbo].[PointLedger]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[PointLedger](
        [Id] [int] IDENTITY(1,1) NOT NULL,
        [Ssid] [int] NOT NULL,
        [Snum] [nvarchar](50) NULL,
        [Source] [nvarchar](40) NOT NULL,
        [ObjId] [nvarchar](80) NULL,
        [Delta] [int] NOT NULL,
        [Balance] [int] NOT NULL,
        [Note] [nvarchar](300) NULL,
        [Day] [char](10) NOT NULL,
        [Operator] [nvarchar](50) NULL,
        [Created] [datetime] NOT NULL DEFAULT((getdate()))
    CONSTRAINT [PK__PointLed__3214EC0759E22120] PRIMARY KEY CLUSTERED ([Id] ASC)
    )
END

-- ---------- PointConfig ----------
IF OBJECT_ID(N'[dbo].[PointConfig]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[PointConfig](
        [CfgKey] [nvarchar](80) NOT NULL,
        [CfgValue] [nvarchar](200) NULL,
        [CfgGroup] [nvarchar](40) NULL,
        [Memo] [nvarchar](200) NULL,
        [UpdatedBy] [nvarchar](50) NULL,
        [Updated] [datetime] NULL
    CONSTRAINT [PK__PointCon__DD0B118FE92DD36F] PRIMARY KEY CLUSTERED ([CfgKey] ASC)
    )
END

-- ---------- PointShopItem ----------
IF OBJECT_ID(N'[dbo].[PointShopItem]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[PointShopItem](
        [ItemId] [int] IDENTITY(1,1) NOT NULL,
        [ItemName] [nvarchar](100) NOT NULL,
        [ItemType] [nvarchar](30) NOT NULL,
        [Icon] [nvarchar](100) NULL,
        [Descr] [nvarchar](300) NULL,
        [Price] [int] NOT NULL,
        [Stock] [int] NULL,
        [LimitPerSession] [int] NULL,
        [Status] [tinyint] NOT NULL DEFAULT(((1))),
        [Sort] [int] NOT NULL DEFAULT(((0))),
        [Meta] [nvarchar](500) NULL,
        [Updated] [datetime] NULL
    CONSTRAINT [PK__PointSho__727E838BFAB192EC] PRIMARY KEY CLUSTERED ([ItemId] ASC)
    )
END

-- ---------- PointExchange ----------
IF OBJECT_ID(N'[dbo].[PointExchange]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[PointExchange](
        [ExId] [int] IDENTITY(1,1) NOT NULL,
        [Ssid] [int] NOT NULL,
        [ItemId] [int] NOT NULL,
        [Cost] [int] NOT NULL,
        [Status] [tinyint] NOT NULL DEFAULT(((0))),
        [NeedAudit] [bit] NOT NULL DEFAULT(((0))),
        [Auditor] [nvarchar](50) NULL,
        [Audited] [datetime] NULL,
        [Day] [char](10) NOT NULL,
        [Session] [nvarchar](20) NULL,
        [Memo] [nvarchar](300) NULL,
        [Created] [datetime] NOT NULL DEFAULT((getdate()))
    CONSTRAINT [PK__PointExc__36733FED275A71A0] PRIMARY KEY CLUSTERED ([ExId] ASC)
    )
END

-- ---------- PointGameTicket ----------
IF OBJECT_ID(N'[dbo].[PointGameTicket]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[PointGameTicket](
        [Gid] [int] IDENTITY(1,1) NOT NULL,
        [Ssid] [int] NOT NULL,
        [GameId] [nvarchar](50) NOT NULL,
        [StartAt] [datetime] NOT NULL,
        [EndAt] [datetime] NOT NULL,
        [Status] [tinyint] NOT NULL DEFAULT(((1))),
        [Day] [char](10) NOT NULL,
        [Session] [nvarchar](20) NULL,
        [ExId] [int] NULL,
        [Created] [datetime] NOT NULL DEFAULT((getdate()))
    CONSTRAINT [PK__PointGam__C51E1336388A043F] PRIMARY KEY CLUSTERED ([Gid] ASC)
    )
END
