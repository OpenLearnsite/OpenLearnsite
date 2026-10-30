USE [LearnSite]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*** 1 单元/知识点表	CREATE xztunit  ***/
CREATE TABLE [dbo].[xztunit](
	[unitid] [int] NOT NULL,
	[unitname] [nchar](20) NOT NULL,
	[isrand] [int] NOT NULL,
	[isfree] [int] NOT NULL,
	[memo] [nchar](200) NULL,
 CONSTRAINT [PK_xztunit] PRIMARY KEY CLUSTERED 
(
	[unitid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

ALTER TABLE [dbo].[xztunit] ADD  CONSTRAINT [DF_xztunit_ifrand]  DEFAULT ((0)) FOR [isrand]
GO

ALTER TABLE [dbo].[xztunit] ADD  CONSTRAINT [DF_xztunit_isfree]  DEFAULT ((0)) FOR [isfree]
GO

/*** 2 习题库	CREATE xztquesdb	***/
CREATE TABLE [dbo].[xztquesdb](
	[xztid] [int] IDENTITY(1,1) NOT NULL,
	[unitid] [int] NOT NULL,
	[xztques] [nchar](520) NOT NULL,
	[xztqa] [nchar](100) NOT NULL,
	[xztqb] [nchar](100) NOT NULL,
	[xztqc] [nchar](100) NOT NULL,
	[xztqd] [nchar](100) NOT NULL,
	[xztansw] [nchar](4) NOT NULL,
	[isrand] [int] NOT NULL,
	[isdel] [int] NOT NULL,
	[xztmode] [int] NOT NULL,
	[xztlayer] [int] NOT NULL,
	[xztcreat] [int] NOT NULL
) ON [PRIMARY]

GO

ALTER TABLE [dbo].[xztquesdb] ADD  CONSTRAINT [DF_xztqubank_xztques]  DEFAULT (N'题目数据待添加编辑') FOR [xztques]
GO

ALTER TABLE [dbo].[xztquesdb] ADD  CONSTRAINT [DF_xztqubank_xztqa]  DEFAULT (N'选项数据待编辑') FOR [xztqa]
GO

ALTER TABLE [dbo].[xztquesdb] ADD  CONSTRAINT [DF_xztqubank_xztqb]  DEFAULT (N'选项数据待编辑') FOR [xztqb]
GO

ALTER TABLE [dbo].[xztquesdb] ADD  CONSTRAINT [DF_xztqubank_xztqc]  DEFAULT (N'选项数据待编辑') FOR [xztqc]
GO

ALTER TABLE [dbo].[xztquesdb] ADD  CONSTRAINT [DF_xztqubank_xztqd]  DEFAULT (N'选项数据待编辑') FOR [xztqd]
GO

ALTER TABLE [dbo].[xztquesdb] ADD  CONSTRAINT [DF_xztqubank_xztansw]  DEFAULT (N'A') FOR [xztansw]
GO

ALTER TABLE [dbo].[xztquesdb] ADD  CONSTRAINT [DF_xztquesdb_isrand]  DEFAULT ((0)) FOR [isrand]
GO

ALTER TABLE [dbo].[xztquesdb] ADD  CONSTRAINT [DF_xztqubank_isdel]  DEFAULT ((0)) FOR [isdel]
GO

ALTER TABLE [dbo].[xztquesdb] ADD  CONSTRAINT [DF_xztquesdb_xztmode]  DEFAULT ((1)) FOR [xztmode]
GO

ALTER TABLE [dbo].[xztquesdb] ADD  CONSTRAINT [DF_xztquesdb_xztlayer]  DEFAULT ((1)) FOR [xztlayer]
GO

ALTER TABLE [dbo].[xztquesdb] ADD  CONSTRAINT [DF_xztquesdb_xztcreat]  DEFAULT ((0)) FOR [xztcreat]
GO


/**** 3 图片库	CREATE ztimgdb****/
CREATE TABLE [dbo].[xztimgdb](
	[imgid] [int] IDENTITY(1,1) NOT NULL,
	[imgfile] [nchar](30) NOT NULL,
	[imgdate] [smalldatetime] NULL,
	[imguper] [nchar](10) NULL
) ON [PRIMARY]
GO

/*** 4 练习试卷	CREATE xztexam	***/
CREATE TABLE [dbo].[xztexam](
	[examid] [int] IDENTITY(1,1) NOT NULL,
	[title] [nchar](30) NOT NULL,
	[examdata] [nchar](808) NULL,
	[exassign] [nchar](400) NULL,
	[exmaxtime] [int] NOT NULL,
	[exminpro] [int] NOT NULL,
	[exresub] [int] NOT NULL,
	[exunit] [int] NOT NULL,
	[exrange] [int] NOT NULL,
	[exsort] [int] NOT NULL,
	[exoption] [int] NOT NULL,
	[exsource] [int] NOT NULL,
	[isdel] [int] NOT NULL,
	[excreator] [int] NOT NULL,
	[exdate] [smalldatetime] NULL
) ON [PRIMARY]

GO

ALTER TABLE [dbo].[xztexam] ADD  CONSTRAINT [DF_Table_1_examtitle]  DEFAULT (N'untitle') FOR [title]
GO

ALTER TABLE [dbo].[xztexam] ADD  CONSTRAINT [DF_xztexam_examdata]  DEFAULT (N'0') FOR [examdata]
GO

ALTER TABLE [dbo].[xztexam] ADD  CONSTRAINT [DF_xztexam_exassign]  DEFAULT ((0)) FOR [exassign]
GO

ALTER TABLE [dbo].[xztexam] ADD  CONSTRAINT [DF_xztexam_exmaxtime]  DEFAULT ((0)) FOR [exmaxtime]
GO

ALTER TABLE [dbo].[xztexam] ADD  CONSTRAINT [DF_xztexam_exminpro]  DEFAULT ((50)) FOR [exminpro]
GO

ALTER TABLE [dbo].[xztexam] ADD  CONSTRAINT [DF_xztexam_exresub]  DEFAULT ((0)) FOR [exresub]
GO

ALTER TABLE [dbo].[xztexam] ADD  CONSTRAINT [DF_xztexam_exunit]  DEFAULT ((0)) FOR [exunit]
GO

ALTER TABLE [dbo].[xztexam] ADD  CONSTRAINT [DF_xztexam_exrange]  DEFAULT ((1)) FOR [exrange]
GO

ALTER TABLE [dbo].[xztexam] ADD  CONSTRAINT [DF_xztexam_exsort]  DEFAULT ((1)) FOR [exsort]
GO

ALTER TABLE [dbo].[xztexam] ADD  CONSTRAINT [DF_xztexam_exoption]  DEFAULT ((1)) FOR [exoption]
GO

ALTER TABLE [dbo].[xztexam] ADD  CONSTRAINT [DF_xztexam_exsource]  DEFAULT ((0)) FOR [exsource]
GO

ALTER TABLE [dbo].[xztexam] ADD  CONSTRAINT [DF_xztexam_isdel]  DEFAULT ((0)) FOR [isdel]
GO

ALTER TABLE [dbo].[xztexam] ADD  CONSTRAINT [DF_xztexam_excreator]  DEFAULT ((1)) FOR [excreator]
GO

/*** 5 学生逐题作答记录表	CREATE xztqutestrec	***/
CREATE TABLE [dbo].[xztqutestrec](
	[stid] [int] NOT NULL,
	[xztquid] [int] NOT NULL,
	[oks] [int] NOT NULL,
	[ers] [int] NOT NULL,
	[asels] [int] NOT NULL,
	[bsels] [int] NOT NULL,
	[csels] [int] NOT NULL,
	[dsels] [int] NOT NULL,
	[optstats] [nvarchar](max) NULL
) ON [PRIMARY]

GO

ALTER TABLE [dbo].[xztqutestrec] ADD  CONSTRAINT [DF_xztqutestrec_xztquid]  DEFAULT ((0)) FOR [xztquid]
GO

ALTER TABLE [dbo].[xztqutestrec] ADD  CONSTRAINT [DF_xztqutestrec_oks]  DEFAULT ((0)) FOR [oks]
GO

ALTER TABLE [dbo].[xztqutestrec] ADD  CONSTRAINT [DF_xztqutestrec_ers]  DEFAULT ((0)) FOR [ers]
GO

ALTER TABLE [dbo].[xztqutestrec] ADD  CONSTRAINT [DF_xztqutestrec_asels]  DEFAULT ((0)) FOR [asels]
GO

ALTER TABLE [dbo].[xztqutestrec] ADD  CONSTRAINT [DF_xztqutestrec_bsels]  DEFAULT ((0)) FOR [bsels]
GO

ALTER TABLE [dbo].[xztqutestrec] ADD  CONSTRAINT [DF_xztqutestrec_csels]  DEFAULT ((0)) FOR [csels]
GO

ALTER TABLE [dbo].[xztqutestrec] ADD  CONSTRAINT [DF_xztqutestrec_dsels]  DEFAULT ((0)) FOR [dsels]
GO


/*** 6 学生练习成绩表	CREATE	xztstscore	***/
CREATE TABLE [dbo].[xztstscore](
	[stid] [int] NOT NULL,
	[examid] [int] NOT NULL,
	[testdate] [smalldatetime] NULL,
	[testcj] [int] NOT NULL,
	[examdata] [nvarchar](4000) NOT NULL,
	[testbh] [int] NOT NULL
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[xztstscore] ADD  CONSTRAINT [DF_xztscore_testcj]  DEFAULT ((0)) FOR [testcj]
GO
ALTER TABLE [dbo].[xztstscore] ADD  CONSTRAINT [DF_xztscore_testbh]  DEFAULT ((1)) FOR [testbh]
GO


/*** 7 系统设置表（随机练习等设置值）	CREATE	[xztsysset]	***/
CREATE TABLE [dbo].[xztsysset](
	[syssetid] [int] IDENTITY(1,1) NOT NULL,
	[setname] [nchar](20) NOT NULL,
	[setdata] [nchar](40) NOT NULL,
 CONSTRAINT [PK_xztsysset] PRIMARY KEY CLUSTERED 
(
	[setname] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
ALTER TABLE [dbo].[xztsysset] ADD  CONSTRAINT [DF_xztsysset_setdata]  DEFAULT (N'-') FOR [setdata]
GO

/*** 8 随机练习题级选择表	CREATE xztrandqu	***/
CREATE TABLE [dbo].[xztrandqu](
	[bankid] [int] NOT NULL,
	[qid] [bigint] NOT NULL,
 CONSTRAINT [PK_xztrandqu] PRIMARY KEY CLUSTERED 
(
	[bankid] ASC,
	[qid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

/***	End		***/