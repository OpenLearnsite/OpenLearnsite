/* ============================================================
   02 结构 · 课前检查（检查记录 + 电脑台账 + 照片）
   ------------------------------------------------------------
   · 只做「建表 / 加字段 / 建索引」，不含任何 DELETE、备份表、清空动作
   · 每段都有存在性判断，重复执行安全
   · 建议执行顺序：01 打字 -> 02 课前检查 -> 03 积分 -> 04 字库数据
   ============================================================ */

-- ---------- CheckRecords ----------
IF OBJECT_ID(N'[dbo].[CheckRecords]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[CheckRecords](
        [Id] [int] IDENTITY(1,1) NOT NULL,
        [PcName] [nvarchar](50) NULL,
        [IpAddress] [nvarchar](50) NULL,
        [ClassName] [nvarchar](20) NULL,
        [HasRubbish] [bit] NULL,
        [DrawerClean] [bit] NULL,
        [EquipmentArranged] [bit] NULL,
        [ChairAdjusted] [bit] NULL,
        [SubmitTime] [datetime] NULL DEFAULT((getdate())),
        [snid] [int] NULL,
        [xuehao] [nvarchar](20) NULL,
        [sname] [nvarchar](20) NULL,
        [sclass] [nvarchar](20) NULL,
        [KeyboardMouseDamaged] [bit] NULL,
        [CableUnplugged] [bit] NULL,
        [PeripheralUnplugged] [bit] NULL,
        [ScreenMarked] [bit] NULL,
        [Suser] [nvarchar](20) NULL,
        [Comment] [nvarchar](500) NULL,
        [Cdate] [char](10) NULL,
        [Csession] [nvarchar](20) NULL,
        [Crole] [tinyint] NULL,
        [CgroupId] [int] NULL,
        [Cnormal] [bit] NULL,
        [Caudit] [tinyint] NULL,
        [CauditJson] [ntext] NULL,
        [CauditBy] [nvarchar](50) NULL,
        [CauditTime] [datetime] NULL,
        [CscoreApplied] [bit] NULL,
        [CsubjectSid] [int] NULL,
        [CoperatorSid] [int] NULL,
        [ClinkedId] [int] NULL,
        [CmatchJson] [ntext] NULL,
        [Ccourse] [nvarchar](200) NULL
    CONSTRAINT [PK__CheckRec__3214EC07548E7E93] PRIMARY KEY CLUSTERED ([Id] ASC)
    )
END

-- ---------- ComputerLedger ----------
IF OBJECT_ID(N'[dbo].[ComputerLedger]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ComputerLedger](
        [Lid] [int] IDENTITY(1,1) NOT NULL,
        [Lip] [nvarchar](100) NULL,
        [Lmachine] [nvarchar](100) NULL,
        [Lissue] [nvarchar](500) NULL,
        [Lstatus] [tinyint] NOT NULL DEFAULT(((0))),
        [Lby] [nvarchar](50) NULL,
        [Lupdated] [datetime] NULL
    CONSTRAINT [PK__Computer__C6505B39D68DAC2E] PRIMARY KEY CLUSTERED ([Lid] ASC)
    )
END

-- ---------- ComputerPhoto ----------
IF OBJECT_ID(N'[dbo].[ComputerPhoto]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ComputerPhoto](
        [Pid] [int] IDENTITY(1,1) NOT NULL,
        [Lid] [int] NOT NULL,
        [Ppath] [nvarchar](300) NOT NULL,
        [Pthumb] [nvarchar](300) NULL,
        [Psize] [int] NOT NULL DEFAULT(((0))),
        [Puploader] [nvarchar](50) NULL,
        [Pdate] [datetime] NULL,
        [Pdeleted] [bit] NOT NULL DEFAULT(((0)))
    CONSTRAINT [PK__Computer__C57059388C446BAE] PRIMARY KEY CLUSTERED ([Pid] ASC)
    )
END

-- ---------- CheckRecords 老库补列（新库建表时已含，重复执行安全） ----------
IF COL_LENGTH('CheckRecords','PcName') IS NULL ALTER TABLE CheckRecords ADD [PcName] nvarchar(50) NULL
IF COL_LENGTH('CheckRecords','IpAddress') IS NULL ALTER TABLE CheckRecords ADD [IpAddress] nvarchar(50) NULL
IF COL_LENGTH('CheckRecords','ClassName') IS NULL ALTER TABLE CheckRecords ADD [ClassName] nvarchar(20) NULL
IF COL_LENGTH('CheckRecords','HasRubbish') IS NULL ALTER TABLE CheckRecords ADD [HasRubbish] bit NULL
IF COL_LENGTH('CheckRecords','DrawerClean') IS NULL ALTER TABLE CheckRecords ADD [DrawerClean] bit NULL
IF COL_LENGTH('CheckRecords','EquipmentArranged') IS NULL ALTER TABLE CheckRecords ADD [EquipmentArranged] bit NULL
IF COL_LENGTH('CheckRecords','ChairAdjusted') IS NULL ALTER TABLE CheckRecords ADD [ChairAdjusted] bit NULL
IF COL_LENGTH('CheckRecords','SubmitTime') IS NULL ALTER TABLE CheckRecords ADD [SubmitTime] datetime NULL
IF COL_LENGTH('CheckRecords','snid') IS NULL ALTER TABLE CheckRecords ADD [snid] int NULL
IF COL_LENGTH('CheckRecords','xuehao') IS NULL ALTER TABLE CheckRecords ADD [xuehao] nvarchar(20) NULL
IF COL_LENGTH('CheckRecords','sname') IS NULL ALTER TABLE CheckRecords ADD [sname] nvarchar(20) NULL
IF COL_LENGTH('CheckRecords','sclass') IS NULL ALTER TABLE CheckRecords ADD [sclass] nvarchar(20) NULL
IF COL_LENGTH('CheckRecords','KeyboardMouseDamaged') IS NULL ALTER TABLE CheckRecords ADD [KeyboardMouseDamaged] bit NULL
IF COL_LENGTH('CheckRecords','CableUnplugged') IS NULL ALTER TABLE CheckRecords ADD [CableUnplugged] bit NULL
IF COL_LENGTH('CheckRecords','PeripheralUnplugged') IS NULL ALTER TABLE CheckRecords ADD [PeripheralUnplugged] bit NULL
IF COL_LENGTH('CheckRecords','ScreenMarked') IS NULL ALTER TABLE CheckRecords ADD [ScreenMarked] bit NULL
IF COL_LENGTH('CheckRecords','Suser') IS NULL ALTER TABLE CheckRecords ADD [Suser] nvarchar(20) NULL
IF COL_LENGTH('CheckRecords','Comment') IS NULL ALTER TABLE CheckRecords ADD [Comment] nvarchar(500) NULL
IF COL_LENGTH('CheckRecords','Cdate') IS NULL ALTER TABLE CheckRecords ADD [Cdate] char(10) NULL
IF COL_LENGTH('CheckRecords','Csession') IS NULL ALTER TABLE CheckRecords ADD [Csession] nvarchar(20) NULL
IF COL_LENGTH('CheckRecords','Crole') IS NULL ALTER TABLE CheckRecords ADD [Crole] tinyint NULL
IF COL_LENGTH('CheckRecords','CgroupId') IS NULL ALTER TABLE CheckRecords ADD [CgroupId] int NULL
IF COL_LENGTH('CheckRecords','Cnormal') IS NULL ALTER TABLE CheckRecords ADD [Cnormal] bit NULL
IF COL_LENGTH('CheckRecords','Caudit') IS NULL ALTER TABLE CheckRecords ADD [Caudit] tinyint NULL
IF COL_LENGTH('CheckRecords','CauditJson') IS NULL ALTER TABLE CheckRecords ADD [CauditJson] ntext NULL
IF COL_LENGTH('CheckRecords','CauditBy') IS NULL ALTER TABLE CheckRecords ADD [CauditBy] nvarchar(50) NULL
IF COL_LENGTH('CheckRecords','CauditTime') IS NULL ALTER TABLE CheckRecords ADD [CauditTime] datetime NULL
IF COL_LENGTH('CheckRecords','CscoreApplied') IS NULL ALTER TABLE CheckRecords ADD [CscoreApplied] bit NULL
IF COL_LENGTH('CheckRecords','CsubjectSid') IS NULL ALTER TABLE CheckRecords ADD [CsubjectSid] int NULL
IF COL_LENGTH('CheckRecords','CoperatorSid') IS NULL ALTER TABLE CheckRecords ADD [CoperatorSid] int NULL
IF COL_LENGTH('CheckRecords','ClinkedId') IS NULL ALTER TABLE CheckRecords ADD [ClinkedId] int NULL
IF COL_LENGTH('CheckRecords','CmatchJson') IS NULL ALTER TABLE CheckRecords ADD [CmatchJson] ntext NULL
IF COL_LENGTH('CheckRecords','Ccourse') IS NULL ALTER TABLE CheckRecords ADD [Ccourse] nvarchar(200) NULL
