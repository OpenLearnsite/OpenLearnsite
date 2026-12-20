/* ============================================================
   18 英文词库（跟着词库打字）
   ------------------------------------------------------------
   · TypeEnglishLevel      英文级别/分类（默认内置 4 个：小学/中考/高考/编程）
   · TypeEnglishList       英文词表（挂在级别下，可按教师归属）
   · TypeEnglishWord       英文单词（属于某个词表，带中文释义与排序）
   · TypeEnglishGradeLevel 教师 + 年级的英文词库开放设置
   · 全部建表/数据写入均带存在性判断，可重复执行
   ============================================================ */

IF OBJECT_ID(N'[dbo].[TypeEnglishLevel]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TypeEnglishLevel](
        [Ellevel] [int] NOT NULL,
        [Eltitle] [nvarchar](50) NULL,
        [Elcustom] [bit] NOT NULL CONSTRAINT [DF_TypeEnglishLevel_Elcustom] DEFAULT(0),
        [Elupdated] [datetime] NULL,
        CONSTRAINT [PK_TypeEnglishLevel] PRIMARY KEY CLUSTERED ([Ellevel] ASC)
    )
END
GO

IF OBJECT_ID(N'[dbo].[TypeEnglishList]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TypeEnglishList](
        [Egid] [int] IDENTITY(1,1) NOT NULL,
        [Eglevel] [int] NOT NULL,
        [Eglesson] [int] NOT NULL,
        [Egtitle] [nvarchar](100) NULL,
        [Egstatus] [int] NOT NULL CONSTRAINT [DF_TypeEnglishList_Egstatus] DEFAULT(1),
        [Egcustom] [bit] NOT NULL CONSTRAINT [DF_TypeEnglishList_Egcustom] DEFAULT(0),
        [Egowner] [int] NOT NULL CONSTRAINT [DF_TypeEnglishList_Egowner] DEFAULT(0),
        [Egupdated] [datetime] NULL,
        CONSTRAINT [PK_TypeEnglishList] PRIMARY KEY CLUSTERED ([Egid] ASC)
    )
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_TypeEnglishList_Level' AND object_id = OBJECT_ID(N'[dbo].[TypeEnglishList]'))
    CREATE INDEX [IX_TypeEnglishList_Level] ON [dbo].[TypeEnglishList]([Eglevel], [Eglesson])
GO

IF OBJECT_ID(N'[dbo].[TypeEnglishWord]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TypeEnglishWord](
        [Ewid] [int] IDENTITY(1,1) NOT NULL,
        [Ewlist] [int] NOT NULL,
        [Ewsort] [int] NOT NULL CONSTRAINT [DF_TypeEnglishWord_Ewsort] DEFAULT(0),
        [Ewword] [nvarchar](100) NOT NULL,
        [Ewmeaning] [nvarchar](200) NULL,
        [Ewupdated] [datetime] NULL,
        CONSTRAINT [PK_TypeEnglishWord] PRIMARY KEY CLUSTERED ([Ewid] ASC)
    )
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_TypeEnglishWord_List' AND object_id = OBJECT_ID(N'[dbo].[TypeEnglishWord]'))
    CREATE INDEX [IX_TypeEnglishWord_List] ON [dbo].[TypeEnglishWord]([Ewlist], [Ewsort])
GO

IF OBJECT_ID(N'[dbo].[TypeEnglishGradeLevel]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TypeEnglishGradeLevel](
        [TeleHid] [int] NOT NULL,
        [TeleGrade] [int] NOT NULL,
        [TeleLevels] [nvarchar](100) NULL,
        [TeleUpdated] [datetime] NULL,
        CONSTRAINT [PK_TypeEnglishGradeLevel] PRIMARY KEY CLUSTERED ([TeleHid] ASC, [TeleGrade] ASC)
    )
END
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[TypeEnglishLevel] WHERE [Ellevel] = 1)
    INSERT INTO [dbo].[TypeEnglishLevel]([Ellevel], [Eltitle], [Elcustom], [Elupdated]) VALUES (1, N'小学英语', 0, GETDATE());
IF NOT EXISTS (SELECT 1 FROM [dbo].[TypeEnglishLevel] WHERE [Ellevel] = 2)
    INSERT INTO [dbo].[TypeEnglishLevel]([Ellevel], [Eltitle], [Elcustom], [Elupdated]) VALUES (2, N'中考英语', 0, GETDATE());
IF NOT EXISTS (SELECT 1 FROM [dbo].[TypeEnglishLevel] WHERE [Ellevel] = 3)
    INSERT INTO [dbo].[TypeEnglishLevel]([Ellevel], [Eltitle], [Elcustom], [Elupdated]) VALUES (3, N'高考英语', 0, GETDATE());
IF NOT EXISTS (SELECT 1 FROM [dbo].[TypeEnglishLevel] WHERE [Ellevel] = 4)
    INSERT INTO [dbo].[TypeEnglishLevel]([Ellevel], [Eltitle], [Elcustom], [Elupdated]) VALUES (4, N'编程英语', 0, GETDATE());
GO
