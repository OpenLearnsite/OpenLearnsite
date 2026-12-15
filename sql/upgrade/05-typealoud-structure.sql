/* ============================================================
   05 结构 · 打字宝典「入门」（TypeAloud）
   ------------------------------------------------------------
   · 01 脚本已建 TypeAloudProgress / TypeAloudLesson / TypeAloudWord
   · 本脚本补齐练习流水、键位统计、今日统计、自定义级别与唯一索引
   · 每段都有存在性判断，重复执行安全
   ============================================================ */

-- ---------- TypeAloudSession（练习流水） ----------
IF OBJECT_ID(N'[dbo].[TypeAloudSession]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TypeAloudSession](
        [Sid] [int] IDENTITY(1,1) NOT NULL,
        [Ssid] [int] NOT NULL,
        [Snum] [nvarchar](50) NOT NULL,
        [Slevel] [int] NOT NULL,
        [Slesson] [int] NOT NULL,
        [Swpm] [int] NOT NULL DEFAULT(((0))),
        [Sacc] [int] NOT NULL DEFAULT(((0))),
        [Sperfect] [int] NOT NULL DEFAULT(((0))),
        [Srows] [int] NOT NULL DEFAULT(((0))),
        [Sseconds] [int] NOT NULL DEFAULT(((0))),
        [Sdate] [datetime] NOT NULL,
        [Smeta] [ntext] NULL
    CONSTRAINT [PK_TypeAloudSession] PRIMARY KEY CLUSTERED ([Sid] ASC)
    )
END

IF COL_LENGTH('TypeAloudSession','Smeta') IS NULL
    ALTER TABLE [dbo].[TypeAloudSession] ADD [Smeta] [ntext] NULL

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IX_TypeAloudSession_Ssid' AND object_id=OBJECT_ID(N'[dbo].[TypeAloudSession]'))
    CREATE INDEX [IX_TypeAloudSession_Ssid] ON [dbo].[TypeAloudSession]([Ssid] ASC, [Sdate] DESC)

-- ---------- TypeAloudKeyStat（键位统计） ----------
IF OBJECT_ID(N'[dbo].[TypeAloudKeyStat]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TypeAloudKeyStat](
        [Ksid] [int] NOT NULL,
        [Kjson] [ntext] NULL,
        [Ktotal] [int] NOT NULL DEFAULT(((0))),
        [Kupdated] [datetime] NULL
    CONSTRAINT [PK_TypeAloudKeyStat] PRIMARY KEY CLUSTERED ([Ksid] ASC)
    )
END

-- ---------- TypeAloudDayStat（今日统计，一人一天一行） ----------
IF OBJECT_ID(N'[dbo].[TypeAloudDayStat]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TypeAloudDayStat](
        [Ksid] [int] NOT NULL,
        [Kdate] [char](10) NOT NULL,
        [Kjson] [ntext] NULL,
        [Ktotal] [int] NOT NULL DEFAULT(((0))),
        [Kupdated] [datetime] NULL
    CONSTRAINT [PK_TypeAloudDayStat] PRIMARY KEY CLUSTERED ([Ksid] ASC, [Kdate] ASC)
    )
END

-- ---------- TypeAloudLevel（自定义级别） ----------
IF OBJECT_ID(N'[dbo].[TypeAloudLevel]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TypeAloudLevel](
        [Lid] [int] IDENTITY(1,1) NOT NULL,
        [Llevel] [int] NOT NULL,
        [Ltitle] [nvarchar](50) NOT NULL,
        [Lcustom] [bit] NOT NULL DEFAULT(((1))),
        [Lupdated] [datetime] NULL
    CONSTRAINT [PK_TypeAloudLevel] PRIMARY KEY CLUSTERED ([Lid] ASC)
    )
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='UX_TypeAloudLevel' AND object_id=OBJECT_ID(N'[dbo].[TypeAloudLevel]'))
    CREATE UNIQUE INDEX [UX_TypeAloudLevel] ON [dbo].[TypeAloudLevel]([Llevel] ASC)

-- ---------- 唯一索引（保证 upsert 幂等） ----------
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='UQ_TypeAloudProgress' AND object_id=OBJECT_ID(N'[dbo].[TypeAloudProgress]'))
    CREATE UNIQUE INDEX [UQ_TypeAloudProgress] ON [dbo].[TypeAloudProgress]([Psid] ASC, [Plevel] ASC, [Plesson] ASC)

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='UX_TypeAloudLesson' AND object_id=OBJECT_ID(N'[dbo].[TypeAloudLesson]'))
    CREATE UNIQUE INDEX [UX_TypeAloudLesson] ON [dbo].[TypeAloudLesson]([Llevel] ASC, [Llesson] ASC)

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='UX_TypeAloudWord' AND object_id=OBJECT_ID(N'[dbo].[TypeAloudWord]'))
    CREATE UNIQUE INDEX [UX_TypeAloudWord] ON [dbo].[TypeAloudWord]([Wword] ASC)
