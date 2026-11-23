/* ============================================================
   01 结构 · 打字模块（中文文章 / 拼音词语 / 入门 240 课 / 课程进度）
   ------------------------------------------------------------
   · 只做「建表 / 加字段 / 建索引」，不含任何 DELETE、备份表、清空动作
   · 每段都有存在性判断，重复执行安全
   · 建议执行顺序：01 打字 -> 02 课前检查 -> 03 积分 -> 04 字库数据
   ============================================================ */

-- ---------- TypeTyperLevel ----------
IF OBJECT_ID(N'[dbo].[TypeTyperLevel]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TypeTyperLevel](
        [Tllevel] [int] NOT NULL,
        [Tltitle] [nvarchar](50) NULL,
        [Tlcustom] [bit] NOT NULL DEFAULT(((1))),
        [Tlupdated] [datetime] NULL
    CONSTRAINT [PK__TypeType__BF1A62435CF34F9D] PRIMARY KEY CLUSTERED ([Tllevel] ASC)
    )
END

-- ---------- TypeChineseLevel ----------
IF OBJECT_ID(N'[dbo].[TypeChineseLevel]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TypeChineseLevel](
        [Nllevel] [int] NOT NULL,
        [Nltitle] [nvarchar](50) NULL,
        [Nlcustom] [bit] NOT NULL DEFAULT(((0))),
        [Nlupdated] [datetime] NULL
    CONSTRAINT [PK__TypeChin__ECBB71B0B437E5FC] PRIMARY KEY CLUSTERED ([Nllevel] ASC)
    )
END

-- ---------- TypeGradeLevel ----------
IF OBJECT_ID(N'[dbo].[TypeGradeLevel]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TypeGradeLevel](
        [TgGrade] [int] NOT NULL,
        [TgLevels] [nvarchar](100) NULL,
        [TgUpdated] [datetime] NULL
    CONSTRAINT [PK__TypeGrad__53DC53EB10EE9E58] PRIMARY KEY CLUSTERED ([TgGrade] ASC)
    )
END

-- ---------- TypeCourseProgress ----------
IF OBJECT_ID(N'[dbo].[TypeCourseProgress]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TypeCourseProgress](
        [TcSnum] [nvarchar](20) NOT NULL,
        [TcSid] [int] NOT NULL DEFAULT(((0))),
        [TcMod] [varchar](4) NOT NULL,
        [TcCid] [int] NOT NULL,
        [TcDone] [bit] NOT NULL DEFAULT(((0))),
        [TcPos] [int] NOT NULL DEFAULT(((0))),
        [TcBest] [int] NOT NULL DEFAULT(((0))),
        [TcDate] [datetime] NOT NULL DEFAULT((getdate()))
    CONSTRAINT [PK_TypeCourseProgress] PRIMARY KEY CLUSTERED ([TcSnum] ASC,[TcMod] ASC,[TcCid] ASC)
    )
END

-- ---------- TypeAloudProgress ----------
IF OBJECT_ID(N'[dbo].[TypeAloudProgress]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TypeAloudProgress](
        [Pid] [int] IDENTITY(1,1) NOT NULL,
        [Psid] [int] NOT NULL,
        [Psnum] [nvarchar](50) NOT NULL,
        [Plevel] [int] NOT NULL,
        [Plesson] [int] NOT NULL,
        [Pwords] [ntext] NULL,
        [Pmastered] [int] NOT NULL DEFAULT(((0))),
        [Ptotal] [int] NOT NULL DEFAULT(((0))),
        [Prows] [int] NOT NULL DEFAULT(((0))),
        [PbestWpm] [int] NOT NULL DEFAULT(((0))),
        [PbestAcc] [int] NOT NULL DEFAULT(((0))),
        [Pupdated] [datetime] NOT NULL
    CONSTRAINT [PK_TypeAloudProgress] PRIMARY KEY CLUSTERED ([Pid] ASC)
    )
END

-- ---------- TypeAloudLesson ----------
IF OBJECT_ID(N'[dbo].[TypeAloudLesson]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TypeAloudLesson](
        [Lid] [int] IDENTITY(1,1) NOT NULL,
        [Llevel] [int] NOT NULL,
        [Llesson] [int] NOT NULL,
        [Ltitle] [nvarchar](50) NULL,
        [Lwords] [nvarchar](2000) NULL,
        [Lstatus] [int] NOT NULL DEFAULT(((1))),
        [Lcustom] [bit] NOT NULL DEFAULT(((0))),
        [Lupdated] [datetime] NULL
    CONSTRAINT [PK_TypeAloudLesson] PRIMARY KEY CLUSTERED ([Lid] ASC)
    )
END

-- ---------- TypeAloudWord ----------
IF OBJECT_ID(N'[dbo].[TypeAloudWord]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TypeAloudWord](
        [Wid] [int] IDENTITY(1,1) NOT NULL,
        [Wword] [nvarchar](200) NOT NULL,
        [Wphonetic] [nvarchar](120) NULL,
        [Wtrans] [nvarchar](2000) NULL,
        [Wupdated] [datetime] NULL
    CONSTRAINT [PK_TypeAloudWord] PRIMARY KEY CLUSTERED ([Wid] ASC)
    )
END

-- ---------- Typer 新增 4 列（老库升级时需要；新库上一步已随建表带上） ----------
IF COL_LENGTH('Typer','Tlevel')  IS NULL ALTER TABLE Typer ADD Tlevel  int NULL
IF COL_LENGTH('Typer','Tlesson') IS NULL ALTER TABLE Typer ADD Tlesson int NULL
IF COL_LENGTH('Typer','Tstatus') IS NULL ALTER TABLE Typer ADD Tstatus int NOT NULL DEFAULT(1)
IF COL_LENGTH('Typer','Tcustom') IS NULL ALTER TABLE Typer ADD Tcustom bit NOT NULL DEFAULT(0)
IF NOT EXISTS(select 1 from sys.indexes where name='IX_Typer_Level')
    CREATE INDEX IX_Typer_Level ON Typer(Tlevel,Tlesson)

-- ---------- Chinese 新增 4 列 ----------
IF COL_LENGTH('Chinese','Nlevel')  IS NULL ALTER TABLE Chinese ADD Nlevel  int NULL
IF COL_LENGTH('Chinese','Nlesson') IS NULL ALTER TABLE Chinese ADD Nlesson int NULL
IF COL_LENGTH('Chinese','Nstatus') IS NULL ALTER TABLE Chinese ADD Nstatus int NOT NULL DEFAULT(1)
IF COL_LENGTH('Chinese','Ncustom') IS NULL ALTER TABLE Chinese ADD Ncustom bit NOT NULL DEFAULT(0)
IF NOT EXISTS(select 1 from sys.indexes where name='IX_Chinese_Level')
    CREATE INDEX IX_Chinese_Level ON Chinese(Nlevel,Nlesson)
