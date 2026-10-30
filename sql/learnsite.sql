/****** Object:  Table [dbo].[Autonomic]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Autonomic](
	[Aid] [int] IDENTITY(1,1) NOT NULL,
	[Asid] [int] NULL,
	[Anum] [nvarchar](50) NULL,
	[Aname] [nvarchar](50) NULL,
	[Ayid] [int] NULL,
	[Afid] [int] NULL,
	[Atype] [nvarchar](50) NULL,
	[Afilename] [nvarchar](50) NULL,
	[Aurl] [nvarchar](200) NULL,
	[Alength] [int] NULL,
	[Ascore] [int] NULL,
	[Adate] [datetime] NULL,
	[Aip] [nvarchar](50) NULL,
	[Avote] [int] NULL,
	[Aegg] [int] NULL,
	[Acheck] [bit] NULL,
	[Aself] [nvarchar](200) NULL,
	[Agood] [bit] NULL,
	[Ayear] [int] NULL,
	[Agrade] [int] NULL,
	[Aclass] [int] NULL,
	[Aterm] [int] NULL,
	[Ahit] [int] NULL,
	[Aoffice] [bit] NULL,
	[Aflash] [bit] NULL,
	[Aerror] [bit] NULL,
PRIMARY KEY CLUSTERED 
(
	[Aid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Chinese]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Chinese](
	[Nid] [int] IDENTITY(1,1) NOT NULL,
	[Ntitle] [nvarchar](50) NULL,
	[Ncontent] [ntext] NULL,
PRIMARY KEY CLUSTERED 
(
	[Nid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Computers]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Computers](
	[Pid] [int] IDENTITY(1,1) NOT NULL,
	[Pip] [nvarchar](50) NULL,
	[Pmachine] [nvarchar](50) NULL,
	[Plock] [bit] NULL,
	[Pdate] [datetime] NULL,
	[Px] [int] NULL,
	[Py] [int] NULL,
	[Pm] [nvarchar](50) NULL,
	[Pnum] [nvarchar](200) NULL,
	[Pon] [bit] NULL,
PRIMARY KEY CLUSTERED 
(
	[Pid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Consoles]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Consoles](
	[Nid] [int] IDENTITY(1,1) NOT NULL,
	[Nhid] [int] NULL,
	[Ncid] [int] NULL,
	[Ntitle] [nvarchar](50) NULL,
	[Ncontent] [ntext] NULL,
	[Npublish] [bit] NULL,
	[Ndate] [datetime] NULL,
	[Nbegin] [bit] NULL,
PRIMARY KEY CLUSTERED 
(
	[Nid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Courses]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Courses](
	[Cid] [int] IDENTITY(1,1) NOT NULL,
	[Ctitle] [nvarchar](50) NULL,
	[Cclass] [nvarchar](50) NULL,
	[Ccontent] [ntext] NULL,
	[Cdate] [datetime] NULL,
	[Chit] [int] NULL,
	[Cobj] [int] NULL,
	[Cterm] [int] NULL,
	[Cks] [int] NULL,
	[Cfiletype] [nvarchar](50) NULL,
	[Cupload] [bit] NULL,
	[Chid] [int] NULL,
	[Cpublish] [bit] NULL,
	[Cdelete] [bit] NULL,
	[Cgood] [bit] NULL,
	[Cold] [bit] NULL,
	[Cbanner] [nvarchar](50) NULL,
 CONSTRAINT [PK_Courses] PRIMARY KEY CLUSTERED 
(
	[Cid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[DelStudents]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DelStudents](
	[Did] [int] IDENTITY(1,1) NOT NULL,
	[Dnum] [nvarchar](50) NULL,
	[Dyear] [int] NULL,
	[Dgrade] [int] NULL,
	[Dclass] [int] NULL,
	[Dname] [nvarchar](50) NULL,
	[Dsex] [nvarchar](2) NULL,
	[Daddress] [nvarchar](200) NULL,
	[Dphone] [nvarchar](50) NULL,
	[Dparents] [nvarchar](50) NULL,
	[Dheadtheacher] [nvarchar](50) NULL,
PRIMARY KEY CLUSTERED 
(
	[Did] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[English]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[English](
	[Eid] [int] IDENTITY(1,1) NOT NULL,
	[Eword] [nvarchar](50) NULL,
	[Emeaning] [ntext] NULL,
	[Elevel] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[Eid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Files]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Files](
	[FileId] [int] IDENTITY(1,1) NOT NULL,
	[FolderId] [int] NOT NULL,
	[FileName] [nvarchar](255) NOT NULL,
	[FileSize] [bigint] NOT NULL,
	[CreateTime] [datetime] NULL,
	[UpdateTime] [datetime] NULL,
	[RelativePath] [nvarchar](1000) NOT NULL,
	[UserSnum] [nvarchar](50) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[FileId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Flection]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Flection](
	[Fid] [int] IDENTITY(1,1) NOT NULL,
	[Fcid] [int] NULL,
	[Fhid] [int] NULL,
	[Fcontent] [ntext] NULL,
	[Fdate] [datetime] NULL,
 CONSTRAINT [PK_Flection] PRIMARY KEY CLUSTERED 
(
	[Fid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Folders]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Folders](
	[FolderId] [int] IDENTITY(1,1) NOT NULL,
	[ParentFolderId] [int] NULL,
	[FolderName] [nvarchar](255) NOT NULL,
	[Path] [nvarchar](1000) NOT NULL,
	[UserSnum] [nvarchar](50) NOT NULL,
	[CreateTime] [datetime] NULL,
	[UpdateTime] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[FolderId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Game]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Game](
	[Gid] [int] IDENTITY(1,1) NOT NULL,
	[Gsid] [int] NULL,
	[Gsname] [nvarchar](50) NULL,
	[Gnum] [int] NULL,
	[Gtitle] [nvarchar](50) NULL,
	[Gsave] [int] NULL,
	[Gnote] [ntext] NULL,
	[Gscore] [int] NULL,
	[Gdate] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[Gid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Gauge]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Gauge](
	[Gid] [int] IDENTITY(1,1) NOT NULL,
	[Ghid] [int] NULL,
	[Gtype] [nvarchar](50) NULL,
	[Gtitle] [nvarchar](50) NULL,
	[Gcount] [int] NULL,
	[Gdate] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[Gid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GaugeFeedback]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GaugeFeedback](
	[Fid] [int] IDENTITY(1,1) NOT NULL,
	[Fnum] [nvarchar](50) NULL,
	[Fgrade] [int] NULL,
	[Fclass] [int] NULL,
	[Fcid] [int] NULL,
	[Fmid] [int] NULL,
	[Fwid] [int] NULL,
	[Fgid] [int] NULL,
	[Fselect] [nvarchar](50) NULL,
	[Fscore] [int] NULL,
	[Fgood] [bit] NULL,
	[Fdate] [datetime] NULL,
	[Fsid] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[Fid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GaugeItem]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GaugeItem](
	[Mid] [int] IDENTITY(1,1) NOT NULL,
	[Mgid] [int] NULL,
	[Mitem] [nvarchar](50) NULL,
	[Mscore] [int] NULL,
	[Msort] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[Mid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[GaugeTask]    Script Date: 2026/09/21 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GaugeTask](
	[Tid] [int] IDENTITY(1,1) NOT NULL,
	[Thid] [int] NULL,	-- 教师
	[Tterm] [int] NULL,	-- 学期
	[Tcid] [int] NULL,	-- 学案 Cid
	[Tlid] [int] NULL,	-- ListMenu.Lid，关联键
	[Tmid] [int] NULL,	-- 环节内容 id（ListMenu.Lxid）
	[Tltype] [int] NULL,	-- 环节类型，用于量规自动匹配
	[Tself] [bit] NULL DEFAULT(0),	-- 学生自评开关（默认关）
	[TselfGid] [int] NULL DEFAULT(0),	-- 自评引用的量规 Gid（0=不用模板）
	[TselfItems] [nvarchar](2000) NULL,	-- 自评自定义单项：描述|分值|描述|分值
	[Tpeer] [bit] NULL DEFAULT(0),	-- 组内互评开关（默认关）
	[TpeerGid] [int] NULL DEFAULT(0),
	[TpeerItems] [nvarchar](2000) NULL,
	[Tdate] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[Tid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
CREATE NONCLUSTERED INDEX [IX_GaugeTask_Tlid] ON [dbo].[GaugeTask]([Tlid] ASC)
GO
/****** Object:  Table [dbo].[GroupWork]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GroupWork](
	[Gid] [int] IDENTITY(1,1) NOT NULL,
	[Gnum] [nvarchar](50) NULL,
	[Gstudents] [nvarchar](200) NULL,
	[Gterm] [int] NULL,
	[Ggrade] [int] NULL,
	[Gclass] [int] NULL,
	[Gcid] [int] NULL,
	[Gmid] [int] NULL,
	[Gfilename] [nvarchar](50) NULL,
	[Gtype] [nvarchar](50) NULL,
	[Gurl] [nvarchar](200) NULL,
	[Glengh] [int] NULL,
	[Gscore] [int] NULL,
	[Gtime] [int] NULL,
	[Gvote] [int] NULL,
	[Gcheck] [bit] NULL,
	[Gnote] [ntext] NULL,
	[Grank] [int] NULL,
	[Ghit] [int] NULL,
	[Gip] [nvarchar](50) NULL,
	[Gdate] [datetime] NULL,
	[Ggroup] [int] NULL,
 CONSTRAINT [PK_GroupWork] PRIMARY KEY CLUSTERED 
(
	[Gid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[House]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[House](
	[Hid] [int] IDENTITY(1,1) NOT NULL,
	[Hname] [nvarchar](50) NULL,
	[Hseat] [ntext] NULL,
PRIMARY KEY CLUSTERED 
(
	[Hid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Ip]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Ip](
	[Iid] [int] IDENTITY(1,1) NOT NULL,
	[Ihid] [int] NULL,
	[Inum] [int] NULL,
	[Iip] [nvarchar](50) NULL,
PRIMARY KEY CLUSTERED 
(
	[Iid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[JudgeArg]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[JudgeArg](
	[Jid] [int] IDENTITY(1,1) NOT NULL,
	[Jhid] [int] NULL,
	[Jmid] [int] NULL,
	[Jsleep] [int] NULL,
	[Jinone] [nvarchar](50) NULL,
	[Jintwo] [nvarchar](50) NULL,
	[Jinthree] [nvarchar](50) NULL,
	[Joutone] [nvarchar](200) NULL,
	[Joutwo] [nvarchar](200) NULL,
	[Jouthree] [nvarchar](200) NULL,
	[Jright] [bit] NULL,
	[Jcode] [ntext] NULL,
	[Jcid] [int] NULL,
	[Jimg] [nvarchar](200) NULL,
	[Jthumb] [nvarchar](200) NULL,
PRIMARY KEY CLUSTERED 
(
	[Jid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ListMenu]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ListMenu](
	[Lid] [int] IDENTITY(1,1) NOT NULL,
	[Lcid] [int] NULL,
	[Lsort] [int] NULL,
	[Ltype] [int] NULL,
	[Lxid] [int] NULL,
	[Lshow] [bit] NULL,
	[Lhide] [bit] NOT NULL DEFAULT (0),
	[Ltitle] [nvarchar](50) NULL,
PRIMARY KEY CLUSTERED 
(
	[Lid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[MenuWorks]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[MenuWorks](
	[kid] [int] IDENTITY(1,1) NOT NULL,
	[ksid] [int] NULL,
	[klid] [int] NULL,
	[ktime] [int] NULL,
	[kseconds] [int] NULL,
	[kcheck] [bit] NULL,
	[kstar] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[kid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Mission]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Mission](
	[Mid] [int] IDENTITY(1,1) NOT NULL,
	[Mtitle] [nvarchar](50) NULL,
	[Mcid] [int] NULL,
	[Mcontent] [ntext] NULL,
	[Mdate] [datetime] NULL,
	[Mhit] [int] NULL,
	[Mfiletype] [nvarchar](50) NULL,
	[Mupload] [bit] NULL,
	[Msort] [int] NULL,
	[Mpublish] [bit] NULL,
	[Mgroup] [bit] NULL,
	[Mgid] [int] NULL,
	[Mdelete] [bit] NULL,
	[Mexample] [nvarchar](50) NULL,
	[Mcategory] [int] NULL,
	[Microworld] [bit] NULL,
	[Mback] [nvarchar](200) NULL,
	[Mhelp] [bit] NULL,
	[Mdatacollect] [bit] NULL,
	[Mcase] [ntext] NULL,
 CONSTRAINT [PK_Mission] PRIMARY KEY CLUSTERED 
(
	[Mid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[NotSign]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[NotSign](
	[Nid] [int] IDENTITY(1,1) NOT NULL,
	[Nnum] [nvarchar](50) NULL,
	[Ndate] [datetime] NULL,
	[Nyear] [int] NULL,
	[Nmonth] [int] NULL,
	[Nday] [int] NULL,
	[Nweek] [nvarchar](50) NULL,
	[Nnote] [ntext] NULL,
	[Ngrade] [int] NULL,
	[Nterm] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[Nid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Pchinese]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Pchinese](
	[Pid] [int] IDENTITY(1,1) NOT NULL,
	[Psid] [int] NULL,
	[Psnum] [nvarchar](50) NULL,
	[Papple] [int] NULL,
	[Ptotal] [int] NULL,
	[Pspeed] [int] NULL,
	[Pdegree] [int] NULL,
	[Pyear] [int] NULL,
	[Pgrade] [int] NULL,
	[Pclass] [int] NULL,
	[Pterm] [int] NULL,
	[Pdate] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[Pid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Pfinger]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Pfinger](
	[Pid] [int] IDENTITY(1,1) NOT NULL,
	[Psnum] [nvarchar](50) NULL,
	[Pspd] [decimal](18, 2) NULL,
	[Pyear] [int] NULL,
	[Pmonth] [int] NULL,
	[Pdate] [datetime] NULL,
	[Pdegree] [int] NULL,
	[Pgrade] [int] NULL,
	[Pterm] [int] NULL,
	[Psid] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[Pid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Problems]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Problems](
	[Pid] [int] IDENTITY(1,1) NOT NULL,
	[Phid] [int] NULL,
	[Pnid] [int] NULL,
	[Ptitle] [nvarchar](200) NULL,
	[Pcode] [nvarchar](200) NULL,
	[Pouput] [nvarchar](200) NULL,
	[Pscore] [int] NULL,
	[Pdate] [datetime] NULL,
	[Psort] [int] NULL,
	[Pcid] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[Pid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Ptyper]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Ptyper](
	[Pid] [int] IDENTITY(1,1) NOT NULL,
	[Ptid] [int] NULL,
	[Psnum] [nvarchar](50) NULL,
	[Pscore] [int] NULL,
	[Pdate] [datetime] NULL,
	[Pip] [nvarchar](50) NULL,
	[Ptype] [int] NULL,
	[Pdegree] [int] NULL,
	[Pgrade] [int] NULL,
	[Pterm] [int] NULL,
	[Psid] [int] NULL,
 CONSTRAINT [PK_Ptyper] PRIMARY KEY CLUSTERED 
(
	[Pid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Quiz]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Quiz](
	[Qid] [int] IDENTITY(1,1) NOT NULL,
	[Qtype] [int] NULL,
	[Question] [ntext] NULL,
	[Qanswer] [nvarchar](50) NULL,
	[Qanalyze] [nvarchar](50) NULL,
	[Qscore] [int] NULL,
	[Qclass] [nvarchar](50) NULL,
	[Qselect] [bit] NULL,
	[Qright] [int] NULL,
	[Qwrong] [int] NULL,
	[Qaccuracy] [int] NULL,
 CONSTRAINT [PK_Quiz] PRIMARY KEY CLUSTERED 
(
	[Qid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[QuizGrade]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[QuizGrade](
	[Qid] [int] IDENTITY(1,1) NOT NULL,
	[Qobj] [int] NULL,
	[Qclass] [ntext] NULL,
	[Qhid] [int] NULL,
	[Qonly] [int] NULL,
	[Qmore] [int] NULL,
	[Qjudge] [int] NULL,
	[Qopen] [bit] NULL,
	[Qanswer] [bit] NULL,
PRIMARY KEY CLUSTERED 
(
	[Qid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Research]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Research](
	[Rid] [int] IDENTITY(1,1) NOT NULL,
	[Rsid] [int] NULL,
	[Ryear] [int] NULL,
	[Rgrade] [int] NULL,
	[Rclass] [int] NULL,
	[Rterm] [int] NULL,
	[Rlearn] [smallmoney] NULL,
	[Rplay] [smallmoney] NULL,
	[Rsleep] [smallmoney] NULL,
	[Rfree] [smallmoney] NULL,
	[Rdate] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[Rid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Result]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Result](
	[Rid] [int] IDENTITY(1,1) NOT NULL,
	[Rnum] [nvarchar](50) NULL,
	[Rscore] [int] NULL,
	[Rdate] [datetime] NULL,
	[Rhistory] [ntext] NULL,
	[Rwrong] [ntext] NULL,
	[Rgrade] [int] NULL,
	[Rterm] [int] NULL,
	[Rsid] [int] NULL,
 CONSTRAINT [PK_Result] PRIMARY KEY CLUSTERED 
(
	[Rid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Room]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Room](
	[Rid] [int] IDENTITY(1,1) NOT NULL,
	[Rhid] [int] NULL,
	[Rgrade] [int] NULL,
	[Rclass] [int] NULL,
	[Rset] [bit] NULL,
	[Rpwd] [nvarchar](50) NULL,
	[Rlock] [bit] NULL,
	[Rip] [nvarchar](50) NULL,
	[Rgauge] [bit] NULL,
	[RgroupMax] [int] NULL,
	[Rquitlock] [bit] NULL,
	[Rclassedit] [bit] NULL,
	[Rphotoedit] [bit] NULL,
	[Rsexedit] [bit] NULL,
	[Rnameedit] [bit] NULL,
	[Rcid] [int] NULL,
	[Ropen] [bit] NULL,
	[Rseat] [int] NULL,
	[Rshare] [bit] NULL,
	[Rpwdsee] [bit] NULL,
	[Rgroupshare] [bit] NULL,
	[Rtyper] [nvarchar](200) NULL,
	[Rreg] [bit] NULL,
	[Rchinese] [nvarchar](200) NULL,
	[Rscratch] [bit] NULL,
	[RLogin] [bit] NULL,
	[Rpass] [bit] NULL,
	[Rtitle] [bit] NULL,
	[Rlevel] [bit] NULL,
 CONSTRAINT [PK_Room] PRIMARY KEY CLUSTERED 
(
	[Rid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ShareDisk]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ShareDisk](
	[Kid] [int] IDENTITY(1,1) NOT NULL,
	[Kown] [bit] NULL,
	[Kyear] [int] NULL,
	[Kgrade] [int] NULL,
	[Kclass] [int] NULL,
	[Kgroup] [int] NULL,
	[Knum] [nvarchar](50) NULL,
	[Kname] [nvarchar](50) NULL,
	[Kfilename] [nvarchar](50) NULL,
	[Kfsize] [int] NULL,
	[Kfurl] [nvarchar](200) NULL,
	[Kftpe] [nvarchar](50) NULL,
	[Kfdate] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[Kid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Signin]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Signin](
	[Qid] [int] IDENTITY(1,1) NOT NULL,
	[Qnum] [nvarchar](50) NULL,
	[Qattitude] [int] NULL,
	[Qdate] [datetime] NULL,
	[Qyear] [int] NULL,
	[Qmonth] [int] NULL,
	[Qday] [int] NULL,
	[Qweek] [nvarchar](50) NULL,
	[Qip] [nvarchar](50) NULL,
	[Qmachine] [nvarchar](50) NULL,
	[Qnote] [nvarchar](50) NULL,
	[Qwork] [int] NULL,
	[Qgrade] [int] NULL,
	[Qterm] [int] NULL,
	[Qgroup] [nvarchar](50) NULL,
	[Qgscore] [int] NULL,
	[Qsid] [int] NULL,
	[Qname] [nvarchar](50) NULL,
	[Qclass] [int] NULL,
	[Qsyear] [int] NULL,
	[Qcid] [int] NULL,
 CONSTRAINT [PK_Signin] PRIMARY KEY CLUSTERED 
(
	[Qid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Soft]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Soft](
	[Fid] [int] IDENTITY(1,1) NOT NULL,
	[Ftitle] [nvarchar](50) NULL,
	[Fcontent] [ntext] NULL,
	[Furl] [nvarchar](200) NULL,
	[Fhit] [int] NULL,
	[Fdate] [datetime] NULL,
	[Ffiletype] [nvarchar](50) NULL,
	[Fclass] [nvarchar](50) NULL,
	[Fhide] [bit] NULL,
	[Fopen] [int] NULL,
	[Fhid] [int] NULL,
	[Fyid] [int] NULL,
	[Fup] [bit] NULL,
 CONSTRAINT [PK_Soft] PRIMARY KEY CLUSTERED 
(
	[Fid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[SoftCategory]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[SoftCategory](
	[Yid] [int] IDENTITY(1,1) NOT NULL,
	[Ysort] [int] NULL,
	[Ytitle] [nvarchar](50) NULL,
	[Ycontent] [nvarchar](200) NULL,
	[Yopen] [bit] NULL,
PRIMARY KEY CLUSTERED 
(
	[Yid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Solves]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Solves](
	[Vid] [int] IDENTITY(1,1) NOT NULL,
	[Vpid] [int] NULL,
	[Vsid] [int] NULL,
	[Vanswer] [nvarchar](200) NULL,
	[Vright] [bit] NULL,
	[Vscore] [int] NULL,
	[Vdate] [datetime] NULL,
	[Vgrade] [int] NULL,
	[Vterm] [int] NULL,
	[Vyear] [nvarchar](200) NULL,
	[Vnid] [int] NULL,
	[Vcid] [int] NULL,
	[Vclass] [nvarchar](200) NULL,
	[Vlid] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[Vid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Students]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Students](
	[Sid] [int] IDENTITY(1,1) NOT NULL,
	[Snum] [nvarchar](50) NULL,
	[Syear] [int] NULL,
	[Sgrade] [int] NULL,
	[Sclass] [int] NULL,
	[Sname] [nvarchar](50) NULL,
	[Spwd] [nvarchar](50) NULL,
	[Sex] [nvarchar](2) NULL,
	[Saddress] [nvarchar](200) NULL,
	[Sphone] [nvarchar](50) NULL,
	[Sparents] [nvarchar](50) NULL,
	[Sheadtheacher] [nvarchar](50) NULL,
	[Sscore] [int] NULL,
	[Squiz] [int] NULL,
	[Sattitude] [int] NULL,
	[Sape] [nvarchar](10) NULL,
	[Swscore] [int] NULL,
	[Stscore] [int] NULL,
	[Sallscore] [int] NULL,
	[Spscore] [int] NULL,
	[Sgroup] [int] NULL,
	[Sleader] [bit] NULL,
	[Svote] [int] NULL,
	[Sgscore] [int] NULL,
	[Sfscore] [int] NULL,
	[Svscore] [int] NULL,
	[Sgtitle] [nvarchar](50) NULL,
	[Sascore] [int] NULL,
	[Skaoxu] [nvarchar](50) NULL,
	[Swdscore] [int] NULL,
	[Stxtform] [int] NULL,
	[Schinese] [int] NULL,
	[Stat] [bit] NULL,
	[Stenscore] [int] NULL,
	[Sidle] [int] NULL,
	[Sztype] [int] NULL,
	[SigninCount] [int] NULL,
	[Steam] [int] NULL,
	[Sfixedip] [nvarchar](50) NULL,
	[Sseat] [nvarchar](20) NULL,
	[Theme] [nvarchar](50) NULL,
	 CONSTRAINT [PK_Students] PRIMARY KEY CLUSTERED
(
	[Sid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[StudentsExcel]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[StudentsExcel](
	[Sid] [int] IDENTITY(1,1) NOT NULL,
	[Snum] [nvarchar](50) NULL,
	[Syear] [int] NULL,
	[Sgrade] [int] NULL,
	[Sclass] [int] NULL,
	[Sname] [nvarchar](50) NULL,
	[Spwd] [nvarchar](50) NULL,
	[Sex] [nvarchar](2) NULL,
	[Saddress] [nvarchar](200) NULL,
	[Sphone] [nvarchar](50) NOT NULL,
	[Sparents] [nvarchar](50) NULL,
	[Sheadtheacher] [nvarchar](50) NULL,
	[Sscore] [int] NULL,
	[Squiz] [int] NULL,
	[Sattitude] [int] NULL,
	[Sape] [nvarchar](1) NULL,
 CONSTRAINT [PK_StudentsExcel] PRIMARY KEY CLUSTERED 
(
	[Sid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Summary]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Summary](
	[Sid] [int] IDENTITY(1,1) NOT NULL,
	[Scid] [int] NULL,
	[Smid] [int] NULL,
	[Shid] [int] NULL,
	[Scontent] [ntext] NULL,
	[Sdate] [datetime] NULL,
	[Sgrade] [int] NULL,
	[Sclass] [int] NULL,
	[Syear] [int] NULL,
	[Sshow] [bit] NULL,
 CONSTRAINT [PK_Summary] PRIMARY KEY CLUSTERED 
(
	[Sid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Survey]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Survey](
	[Vid] [int] IDENTITY(1,1) NOT NULL,
	[Vcid] [int] NULL,
	[Vhid] [int] NULL,
	[Vtitle] [nvarchar](50) NULL,
	[Vcontent] [ntext] NULL,
	[Vtype] [int] NULL,
	[Vtotal] [int] NULL,
	[Vscore] [int] NULL,
	[Vaverage] [int] NULL,
	[Vclose] [bit] NULL,
	[Vpoint] [bit] NULL,
	[Vdate] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[Vid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[SurveyClass]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[SurveyClass](
	[Yid] [int] IDENTITY(1,1) NOT NULL,
	[Yyear] [int] NULL,
	[Ygrade] [int] NULL,
	[Yclass] [int] NULL,
	[Yterm] [int] NULL,
	[Ycid] [int] NULL,
	[Yvid] [int] NULL,
	[Yselect] [ntext] NULL,
	[Ycount] [ntext] NULL,
	[Yscore] [int] NULL,
	[Ydate] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[Yid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[SurveyFeedback]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[SurveyFeedback](
	[Fid] [int] IDENTITY(1,1) NOT NULL,
	[Fnum] [nvarchar](50) NULL,
	[Fyear] [int] NULL,
	[Fgrade] [int] NULL,
	[Fclass] [int] NULL,
	[Fterm] [int] NULL,
	[Fcid] [int] NULL,
	[Fvid] [int] NULL,
	[Fvtype] [int] NULL,
	[Fselect] [ntext] NULL,
	[Fscore] [int] NULL,
	[Fdate] [datetime] NULL,
	[Fsid] [int] NULL,
	[Flid] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[Fid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[SurveyItem]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[SurveyItem](
	[Mid] [int] IDENTITY(1,1) NOT NULL,
	[Mqid] [int] NULL,
	[Mvid] [int] NULL,
	[Mitem] [ntext] NULL,
	[Mscore] [int] NULL,
	[Mcount] [int] NULL,
	[Mcid] [int] NULL,
	[Mblack] [bit] NULL,
PRIMARY KEY CLUSTERED 
(
	[Mid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[SurveyQuestion]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[SurveyQuestion](
	[Qid] [int] IDENTITY(1,1) NOT NULL,
	[Qvid] [int] NULL,
	[Qcid] [int] NULL,
	[Qtitle] [ntext] NULL,
	[Qcount] [int] NULL,
	[Qblack] [bit] NULL,
PRIMARY KEY CLUSTERED 
(
	[Qid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Teacher]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Teacher](
	[Hid] [int] IDENTITY(1,1) NOT NULL,
	[Hname] [nvarchar](50) NULL,
	[Hpwd] [nvarchar](50) NULL,
	[Hpermiss] [bit] NULL,
	[Hnote] [ntext] NULL,
	[Hpath] [nvarchar](50) NULL,
	[Hdelete] [bit] NULL,
	[Hcount] [int] NULL,
	[Hnick] [nvarchar](50) NULL,
	[Hroom] [nvarchar](50) NULL,
 CONSTRAINT [PK_Teacher] PRIMARY KEY CLUSTERED 
(
	[Hid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TermTotal]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TermTotal](
	[Tid] [int] IDENTITY(1,1) NOT NULL,
	[Tnum] [nvarchar](50) NULL,
	[Tterm] [int] NULL,
	[Tgrade] [int] NULL,
	[Tscore] [int] NULL,
	[Tgscore] [int] NULL,
	[Tquiz] [int] NULL,
	[Tattitude] [int] NULL,
	[Twscore] [int] NULL,
	[Ttscore] [int] NULL,
	[Tpscore] [int] NULL,
	[Tallscore] [int] NULL,
	[Tape] [nvarchar](10) NULL,
	[Tfscore] [int] NULL,
	[Tvscore] [int] NULL,
	[Tsid] [int] NULL,
	[Tyear] [int] NULL,
	[Tclass] [int] NULL,
	[Tname] [nvarchar](50) NULL,
	[Ttxtform] [int] NULL,
	[Tchinese] [int] NULL,
 CONSTRAINT [PK_TermTotal] PRIMARY KEY CLUSTERED 
(
	[Tid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TopicDiscuss]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TopicDiscuss](
	[Tid] [int] IDENTITY(1,1) NOT NULL,
	[Tcid] [int] NULL,
	[Ttitle] [nvarchar](50) NULL,
	[Tcontent] [ntext] NULL,
	[Tcount] [int] NULL,
	[Tteacher] [int] NULL,
	[Tdate] [datetime] NULL,
	[Tclose] [bit] NULL,
	[Tresult] [ntext] NULL,
PRIMARY KEY CLUSTERED 
(
	[Tid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TopicReply]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TopicReply](
	[Rid] [int] IDENTITY(1,1) NOT NULL,
	[Rtid] [int] NULL,
	[Rsnum] [nvarchar](50) NULL,
	[Rwords] [ntext] NULL,
	[Rtime] [datetime] NULL,
	[Rip] [nvarchar](50) NULL,
	[Rscore] [int] NULL,
	[Rban] [bit] NULL,
	[Rgrade] [int] NULL,
	[Rterm] [int] NULL,
	[Rcid] [int] NULL,
	[Rclass] [int] NULL,
	[Rsid] [int] NULL,
	[Ryear] [int] NULL,
	[Redit] [bit] NULL,
	[Ragree] [int] NULL,
	[Rlid] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[Rid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Turtle]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Turtle](
	[Tid] [int] IDENTITY(1,1) NOT NULL,
	[Thid] [int] NULL,
	[Ttilte] [nvarchar](50) NULL,
	[Tcontent] [ntext] NULL,
	[Tdegree] [int] NULL,
	[Tsort] [int] NULL,
	[Tcode] [ntext] NULL,
	[Timg] [nvarchar](50) NULL,
	[Turl] [nvarchar](50) NULL,
	[Tout] [nvarchar](200) NULL,
	[Tdate] [datetime] NULL,
	[Tstudy] [bit] NULL,
	[Tsid] [int] NULL,
	[Tscore] [int] NULL,
	[Tip] [nvarchar](50) NULL,
PRIMARY KEY CLUSTERED 
(
	[Tid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TurtleAnswer]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TurtleAnswer](
	[Aid] [int] IDENTITY(1,1) NOT NULL,
	[Amid] [int] NULL,
	[Aqid] [int] NULL,
	[Acode] [ntext] NULL,
	[Aimg] [nvarchar](50) NULL,
	[Aurl] [nvarchar](50) NULL,
	[Aout] [nvarchar](200) NULL,
	[Ascore] [int] NULL,
	[Asid] [int] NULL,
	[Asname] [nvarchar](50) NULL,
	[Alock] [bit] NULL,
	[Adate] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[Aid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TurtleMatch]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TurtleMatch](
	[Mid] [int] IDENTITY(1,1) NOT NULL,
	[Mhid] [int] NULL,
	[Mtitle] [nvarchar](50) NULL,
	[Mcontent] [ntext] NULL,
	[Mbegin] [datetime] NULL,
	[Mend] [datetime] NULL,
	[Mpublish] [bit] NULL,
	[Mdate] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[Mid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TurtleQuestion]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TurtleQuestion](
	[Qid] [int] IDENTITY(1,1) NOT NULL,
	[Qmid] [int] NULL,
	[Qtitle] [nvarchar](50) NULL,
	[Qcontent] [ntext] NULL,
	[Qdegree] [int] NULL,
	[Qsort] [int] NULL,
	[Qcode] [ntext] NULL,
	[Qimg] [nvarchar](50) NULL,
	[Qurl] [nvarchar](50) NULL,
	[Qout] [nvarchar](200) NULL,
	[Qscore] [int] NULL,
	[Qdate] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[Qid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TxtForm]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TxtForm](
	[Mid] [int] IDENTITY(1,1) NOT NULL,
	[Mtitle] [nvarchar](50) NULL,
	[Mcid] [int] NULL,
	[Mcontent] [ntext] NULL,
	[Mdate] [datetime] NULL,
	[Mhit] [int] NULL,
	[Mpublish] [bit] NULL,
	[Mdelete] [bit] NULL,
	[Mcollabo] [bit] NULL,
PRIMARY KEY CLUSTERED 
(
	[Mid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TxtFormBack]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TxtFormBack](
	[Rid] [int] IDENTITY(1,1) NOT NULL,
	[Rmid] [int] NULL,
	[Rsnum] [nvarchar](50) NULL,
	[Rsid] [int] NULL,
	[Rwords] [ntext] NULL,
	[Rtime] [datetime] NULL,
	[Rip] [nvarchar](50) NULL,
	[Rscore] [int] NULL,
	[Ryear] [int] NULL,
	[Rterm] [int] NULL,
	[Rgrade] [int] NULL,
	[Rclass] [int] NULL,
	[Ragree] [int] NULL,
	[Rlid] [int] NULL,
	[Rcontent] [ntext] NULL,
PRIMARY KEY CLUSTERED 
(
	[Rid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Typer]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Typer](
	[Tid] [int] IDENTITY(1,1) NOT NULL,
	[Ttype] [smallint] NULL,
	[Tuse] [int] NULL,
	[Ttitle] [nvarchar](100) NULL,
	[Tcontent] [ntext] NULL,
 CONSTRAINT [PK_Typer] PRIMARY KEY CLUSTERED 
(
	[Tid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Works]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Works](
	[Wid] [int] IDENTITY(1,1) NOT NULL,
	[Wnum] [nvarchar](50) NULL,
	[Wcid] [int] NULL,
	[Wmid] [int] NULL,
	[Wmsort] [int] NULL,
	[Wfilename] [nvarchar](50) NULL,
	[Wurl] [nvarchar](200) NULL,
	[Wlength] [int] NULL,
	[Wscore] [int] NULL,
	[Wdate] [datetime] NULL,
	[Wip] [nvarchar](50) NULL,
	[Wtime] [nvarchar](50) NULL,
	[Wvote] [int] NULL,
	[Wegg] [smallint] NULL,
	[Wcheck] [bit] NULL,
	[Wself] [nvarchar](200) NULL,
	[Wcan] [bit] NULL,
	[Wgood] [bit] NULL,
	[Wtype] [nvarchar](50) NULL,
	[Wgrade] [int] NULL,
	[Wterm] [int] NULL,
	[Whit] [int] NULL,
	[Wlscore] [int] NULL,
	[Wlemotion] [int] NULL,
	[Woffice] [bit] NULL,
	[Wflash] [bit] NULL,
	[Werror] [bit] NULL,
	[Wfscore] [int] NULL,
	[Wclass] [int] NULL,
	[Wsid] [int] NULL,
	[Wname] [nvarchar](50) NULL,
	[Wyear] [int] NULL,
	[Wdscore] [int] NULL,
	[Wthumbnail] [nvarchar](200) NULL,
	[Wtitle] [nvarchar](200) NULL,
	[Weditday] [int] NULL,
	[Wdict] [ntext] NULL,
	[Wcode] [ntext] NULL,
	[Wpass] [bit] NULL,
	[Wlid] [int] NULL,
 CONSTRAINT [PK_Works] PRIMARY KEY CLUSTERED 
(
	[Wid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[WorksDiscuss]    Script Date: 2025/10/31 19:55:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[WorksDiscuss](
	[Did] [int] IDENTITY(1,1) NOT NULL,
	[Dwid] [int] NULL,
	[Dsnum] [nvarchar](50) NULL,
	[Dwords] [ntext] NULL,
	[Dtime] [datetime] NULL,
	[Dip] [nvarchar](50) NULL,
	[Dsid] [int] NULL,
 CONSTRAINT [PK_WorksDiscuss] PRIMARY KEY CLUSTERED 
(
	[Did] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]


GO
ALTER TABLE [dbo].[Autonomic] ADD  DEFAULT ((0)) FOR [Ascore]
GO
ALTER TABLE [dbo].[Autonomic] ADD  DEFAULT ((0)) FOR [Avote]
GO
ALTER TABLE [dbo].[Autonomic] ADD  DEFAULT ((0)) FOR [Aegg]
GO
ALTER TABLE [dbo].[Autonomic] ADD  DEFAULT ((0)) FOR [Acheck]
GO
ALTER TABLE [dbo].[Autonomic] ADD  DEFAULT ((0)) FOR [Agood]
GO
ALTER TABLE [dbo].[Autonomic] ADD  DEFAULT ((0)) FOR [Ahit]
GO
ALTER TABLE [dbo].[Autonomic] ADD  DEFAULT ((0)) FOR [Aoffice]
GO
ALTER TABLE [dbo].[Autonomic] ADD  DEFAULT ((0)) FOR [Aflash]
GO
ALTER TABLE [dbo].[Autonomic] ADD  DEFAULT ((0)) FOR [Aerror]
GO
ALTER TABLE [dbo].[Computers] ADD  DEFAULT ((0)) FOR [Plock]
GO
ALTER TABLE [dbo].[Computers] ADD  DEFAULT ((0)) FOR [Px]
GO
ALTER TABLE [dbo].[Computers] ADD  DEFAULT ((0)) FOR [Py]
GO
ALTER TABLE [dbo].[Computers] ADD  DEFAULT ((0)) FOR [Pon]
GO
ALTER TABLE [dbo].[Consoles] ADD  DEFAULT ((0)) FOR [Npublish]
GO
ALTER TABLE [dbo].[Consoles] ADD  DEFAULT ((0)) FOR [Nbegin]
GO
ALTER TABLE [dbo].[Courses] ADD  CONSTRAINT [DF_Courses_Chit]  DEFAULT ((0)) FOR [Chit]
GO
ALTER TABLE [dbo].[Courses] ADD  CONSTRAINT [DF_Courses_Cupload]  DEFAULT ((1)) FOR [Cupload]
GO
ALTER TABLE [dbo].[Courses] ADD  CONSTRAINT [DF_Courses_Cpublish]  DEFAULT ((1)) FOR [Cpublish]
GO
ALTER TABLE [dbo].[Courses] ADD  DEFAULT ((0)) FOR [Cdelete]
GO
ALTER TABLE [dbo].[Courses] ADD  DEFAULT ((1)) FOR [Cgood]
GO
ALTER TABLE [dbo].[Courses] ADD  DEFAULT ((0)) FOR [Cold]
GO
ALTER TABLE [dbo].[Files] ADD  DEFAULT (getdate()) FOR [CreateTime]
GO
ALTER TABLE [dbo].[Files] ADD  DEFAULT (getdate()) FOR [UpdateTime]
GO
ALTER TABLE [dbo].[Folders] ADD  DEFAULT (getdate()) FOR [CreateTime]
GO
ALTER TABLE [dbo].[Folders] ADD  DEFAULT (getdate()) FOR [UpdateTime]
GO
ALTER TABLE [dbo].[GaugeFeedback] ADD  DEFAULT ((0)) FOR [Fgood]
GO
ALTER TABLE [dbo].[GaugeFeedback] ADD  DEFAULT ((0)) FOR [Fsid]
GO
ALTER TABLE [dbo].[GroupWork] ADD  CONSTRAINT [DF_GroupWork_Gcheck]  DEFAULT ((0)) FOR [Gcheck]
GO
ALTER TABLE [dbo].[GroupWork] ADD  CONSTRAINT [DF_GroupWork_Ghit]  DEFAULT ((0)) FOR [Ghit]
GO
ALTER TABLE [dbo].[JudgeArg] ADD  DEFAULT ((1000)) FOR [Jsleep]
GO
ALTER TABLE [dbo].[JudgeArg] ADD  DEFAULT ((0)) FOR [Jright]
GO
ALTER TABLE [dbo].[ListMenu] ADD  DEFAULT ((0)) FOR [Lsort]
GO
ALTER TABLE [dbo].[ListMenu] ADD  DEFAULT ((1)) FOR [Lshow]
GO
ALTER TABLE [dbo].[MenuWorks] ADD  DEFAULT ((0)) FOR [kcheck]
GO
IF COL_LENGTH('dbo.MenuWorks', 'kseconds') IS NULL
BEGIN
    ALTER TABLE [dbo].[MenuWorks] ADD [kseconds] [int] NULL
END
GO
IF COL_LENGTH('dbo.MenuWorks', 'kaid') IS NULL
BEGIN
    ALTER TABLE [dbo].[MenuWorks] ADD [kaid] [int] NULL
END
GO
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = 'IX_MenuWorks_Klid_Ksid' AND object_id = OBJECT_ID('dbo.MenuWorks')
)
BEGIN
    CREATE NONCLUSTERED INDEX [IX_MenuWorks_Klid_Ksid]
    ON [dbo].[MenuWorks]([Klid] ASC, [Ksid] ASC)
    INCLUDE ([Ktime], [Kseconds], [Kcheck], [Kstar], [Kaid])
END
GO
-- 登录链高并发 CPU 优化：热点表补充索引（与 DbMigration 1.9.4.0 一致）
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = 'IX_Signin_Qsid_Date' AND object_id = OBJECT_ID('dbo.Signin')
)
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Signin_Qsid_Date]
    ON [dbo].[Signin]([Qsid] ASC, [Qyear] ASC, [Qmonth] ASC, [Qday] ASC)
END
GO
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = 'IX_Signin_Date' AND object_id = OBJECT_ID('dbo.Signin')
)
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Signin_Date]
    ON [dbo].[Signin]([Qyear] ASC, [Qmonth] ASC, [Qday] ASC)
    INCLUDE ([Qsid])
END
GO
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = 'IX_Signin_Qnum_Qdate' AND object_id = OBJECT_ID('dbo.Signin')
)
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Signin_Qnum_Qdate]
    ON [dbo].[Signin]([Qnum] ASC, [Qdate] ASC)
END
GO
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = 'IX_Students_Snum' AND object_id = OBJECT_ID('dbo.Students')
)
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Students_Snum]
    ON [dbo].[Students]([Snum] ASC)
END
GO
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = 'IX_Computers_Pip' AND object_id = OBJECT_ID('dbo.Computers')
)
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Computers_Pip]
    ON [dbo].[Computers]([Pip] ASC)
END
GO
ALTER TABLE [dbo].[Mission] ADD  CONSTRAINT [DF_Mission_Mhit]  DEFAULT ((0)) FOR [Mhit]
GO
ALTER TABLE [dbo].[Mission] ADD  CONSTRAINT [DF_Mission_Mupload]  DEFAULT ((0)) FOR [Mupload]
GO
ALTER TABLE [dbo].[Mission] ADD  CONSTRAINT [DF_Mission_Msort]  DEFAULT ((0)) FOR [Msort]
GO
ALTER TABLE [dbo].[Mission] ADD  CONSTRAINT [DF_Mission_Mpublish]  DEFAULT ((1)) FOR [Mpublish]
GO
ALTER TABLE [dbo].[Mission] ADD  DEFAULT ((0)) FOR [Mgroup]
GO
ALTER TABLE [dbo].[Mission] ADD  DEFAULT ((0)) FOR [Mgid]
GO
ALTER TABLE [dbo].[Mission] ADD  DEFAULT ((0)) FOR [Mdelete]
GO
ALTER TABLE [dbo].[Mission] ADD  DEFAULT ((0)) FOR [Mcategory]
GO
ALTER TABLE [dbo].[Mission] ADD  DEFAULT ((0)) FOR [Microworld]
GO
ALTER TABLE [dbo].[Mission] ADD  DEFAULT ((0)) FOR [Mhelp]
GO
ALTER TABLE [dbo].[Mission] ADD  DEFAULT ((0)) FOR [Mdatacollect]
GO
ALTER TABLE [dbo].[Pchinese] ADD  DEFAULT ((0)) FOR [Papple]
GO
ALTER TABLE [dbo].[Pchinese] ADD  DEFAULT ((0)) FOR [Ptotal]
GO
ALTER TABLE [dbo].[Pchinese] ADD  DEFAULT ((0)) FOR [Pspeed]
GO
ALTER TABLE [dbo].[Pfinger] ADD  DEFAULT ((0)) FOR [Pgrade]
GO
ALTER TABLE [dbo].[Pfinger] ADD  DEFAULT ((0)) FOR [Pterm]
GO
ALTER TABLE [dbo].[Pfinger] ADD  DEFAULT ((0)) FOR [Psid]
GO
ALTER TABLE [dbo].[Ptyper] ADD  CONSTRAINT [DF_Ptyper_Ptype]  DEFAULT ((1)) FOR [Ptype]
GO
ALTER TABLE [dbo].[Ptyper] ADD  CONSTRAINT [DF__Ptyper__Pdegree__0DAF0CB0]  DEFAULT ((0)) FOR [Pdegree]
GO
ALTER TABLE [dbo].[Ptyper] ADD  DEFAULT ((0)) FOR [Pgrade]
GO
ALTER TABLE [dbo].[Ptyper] ADD  DEFAULT ((0)) FOR [Pterm]
GO
ALTER TABLE [dbo].[Ptyper] ADD  DEFAULT ((0)) FOR [Psid]
GO
ALTER TABLE [dbo].[Quiz] ADD  CONSTRAINT [DF__Quiz__Qselect__0EA330E9]  DEFAULT ((0)) FOR [Qselect]
GO
ALTER TABLE [dbo].[Quiz] ADD  DEFAULT ((0)) FOR [Qright]
GO
ALTER TABLE [dbo].[Quiz] ADD  DEFAULT ((0)) FOR [Qwrong]
GO
ALTER TABLE [dbo].[Quiz] ADD  DEFAULT ((0)) FOR [Qaccuracy]
GO
ALTER TABLE [dbo].[QuizGrade] ADD  DEFAULT ((0)) FOR [Qobj]
GO
ALTER TABLE [dbo].[QuizGrade] ADD  CONSTRAINT [DF_QuizGrade_Qopen]  DEFAULT ((1)) FOR [Qopen]
GO
ALTER TABLE [dbo].[QuizGrade] ADD  DEFAULT ((1)) FOR [Qanswer]
GO
ALTER TABLE [dbo].[Result] ADD  DEFAULT ((0)) FOR [Rgrade]
GO
ALTER TABLE [dbo].[Result] ADD  DEFAULT ((0)) FOR [Rterm]
GO
ALTER TABLE [dbo].[Result] ADD  DEFAULT ((0)) FOR [Rsid]
GO
ALTER TABLE [dbo].[Room] ADD  CONSTRAINT [DF_Room_Rhid]  DEFAULT ((0)) FOR [Rhid]
GO
ALTER TABLE [dbo].[Room] ADD  CONSTRAINT [DF_Room_Rset]  DEFAULT ((0)) FOR [Rset]
GO
ALTER TABLE [dbo].[Room] ADD  DEFAULT ((0)) FOR [Rlock]
GO
ALTER TABLE [dbo].[Room] ADD  DEFAULT ((1)) FOR [Rgauge]
GO
ALTER TABLE [dbo].[Room] ADD  DEFAULT ((0)) FOR [RgroupMax]
GO
ALTER TABLE [dbo].[Room] ADD  DEFAULT ((1)) FOR [Rquitlock]
GO
ALTER TABLE [dbo].[Room] ADD  DEFAULT ((0)) FOR [Rclassedit]
GO
ALTER TABLE [dbo].[Room] ADD  DEFAULT ((0)) FOR [Rphotoedit]
GO
ALTER TABLE [dbo].[Room] ADD  DEFAULT ((0)) FOR [Rsexedit]
GO
ALTER TABLE [dbo].[Room] ADD  DEFAULT ((0)) FOR [Rnameedit]
GO
ALTER TABLE [dbo].[Room] ADD  DEFAULT ((0)) FOR [Ropen]
GO
ALTER TABLE [dbo].[Room] ADD  DEFAULT ((0)) FOR [Rseat]
GO
ALTER TABLE [dbo].[Room] ADD  DEFAULT ((0)) FOR [Rshare]
GO
ALTER TABLE [dbo].[Room] ADD  DEFAULT ((1)) FOR [Rpwdsee]
GO
ALTER TABLE [dbo].[Room] ADD  DEFAULT ((1)) FOR [Rgroupshare]
GO
ALTER TABLE [dbo].[Room] ADD  DEFAULT ((0)) FOR [Rreg]
GO
ALTER TABLE [dbo].[Room] ADD  DEFAULT ((0)) FOR [Rscratch]
GO
ALTER TABLE [dbo].[Room] ADD  DEFAULT ((0)) FOR [RLogin]
GO
ALTER TABLE [dbo].[Room] ADD  DEFAULT ((0)) FOR [Rpass]
GO
ALTER TABLE [dbo].[Room] ADD  DEFAULT ((0)) FOR [Rtitle]
GO
ALTER TABLE [dbo].[ShareDisk] ADD  DEFAULT ((0)) FOR [Kown]
GO
ALTER TABLE [dbo].[Signin] ADD  CONSTRAINT [DF_Signin_Qattitude]  DEFAULT ((0)) FOR [Qattitude]
GO
ALTER TABLE [dbo].[Signin] ADD  CONSTRAINT [DF_Signin_Qwork]  DEFAULT ((0)) FOR [Qwork]
GO
ALTER TABLE [dbo].[Signin] ADD  DEFAULT ((0)) FOR [Qgscore]
GO
ALTER TABLE [dbo].[Signin] ADD  DEFAULT ((0)) FOR [Qsid]
GO
ALTER TABLE [dbo].[Signin] ADD  DEFAULT ((0)) FOR [Qclass]
GO
ALTER TABLE [dbo].[Signin] ADD  DEFAULT ((0)) FOR [Qsyear]
GO
ALTER TABLE [dbo].[Soft] ADD  CONSTRAINT [DF_Soft_Fhit]  DEFAULT ((0)) FOR [Fhit]
GO
ALTER TABLE [dbo].[Soft] ADD  DEFAULT ((0)) FOR [Fhide]
GO
ALTER TABLE [dbo].[Soft] ADD  DEFAULT ((0)) FOR [Fopen]
GO
ALTER TABLE [dbo].[Soft] ADD  DEFAULT ((0)) FOR [Fhid]
GO
ALTER TABLE [dbo].[Soft] ADD  DEFAULT ((1)) FOR [Fyid]
GO
ALTER TABLE [dbo].[Soft] ADD  DEFAULT ((0)) FOR [Fup]
GO
ALTER TABLE [dbo].[SoftCategory] ADD  DEFAULT ((0)) FOR [Yopen]
GO
ALTER TABLE [dbo].[Solves] ADD  DEFAULT ((0)) FOR [Vright]
GO
ALTER TABLE [dbo].[Students] ADD  CONSTRAINT [DF_Students_Sscore]  DEFAULT ((0)) FOR [Sscore]
GO
ALTER TABLE [dbo].[Students] ADD  CONSTRAINT [DF_Students_Squiz]  DEFAULT ((0)) FOR [Squiz]
GO
ALTER TABLE [dbo].[Students] ADD  CONSTRAINT [DF_Students_Sattitude]  DEFAULT ((0)) FOR [Sattitude]
GO
ALTER TABLE [dbo].[Students] ADD  CONSTRAINT [DF__Students__Swscor__0AD2A005]  DEFAULT ((0)) FOR [Swscore]
GO
ALTER TABLE [dbo].[Students] ADD  CONSTRAINT [DF__Students__Stscor__0BC6C43E]  DEFAULT ((0)) FOR [Stscore]
GO
ALTER TABLE [dbo].[Students] ADD  CONSTRAINT [DF__Students__Sallsc__0CBAE877]  DEFAULT ((0)) FOR [Sallscore]
GO
ALTER TABLE [dbo].[Students] ADD  DEFAULT ((0)) FOR [Spscore]
GO
ALTER TABLE [dbo].[Students] ADD  DEFAULT ((0)) FOR [Sgroup]
GO
ALTER TABLE [dbo].[Students] ADD  DEFAULT ((0)) FOR [Sleader]
GO
ALTER TABLE [dbo].[Students] ADD  DEFAULT ((0)) FOR [Svote]
GO
ALTER TABLE [dbo].[Students] ADD  DEFAULT ((0)) FOR [Sfscore]
GO
ALTER TABLE [dbo].[Students] ADD  DEFAULT ((0)) FOR [Svscore]
GO
ALTER TABLE [dbo].[Students] ADD  DEFAULT ((0)) FOR [Sascore]
GO
ALTER TABLE [dbo].[Students] ADD  DEFAULT ((0)) FOR [Swdscore]
GO
ALTER TABLE [dbo].[Students] ADD  DEFAULT ((0)) FOR [Stxtform]
GO
ALTER TABLE [dbo].[Students] ADD  DEFAULT ((0)) FOR [Schinese]
GO
ALTER TABLE [dbo].[Students] ADD  DEFAULT ((0)) FOR [Stat]
GO
ALTER TABLE [dbo].[Students] ADD  DEFAULT ((0)) FOR [Stenscore]
GO
ALTER TABLE [dbo].[Students] ADD  DEFAULT ((0)) FOR [Sidle]
GO
ALTER TABLE [dbo].[Students] ADD  DEFAULT ((0)) FOR [Sztype]
GO
ALTER TABLE [dbo].[Students] ADD  DEFAULT ((0)) FOR [SigninCount]
GO
ALTER TABLE [dbo].[Students] ADD  DEFAULT ((0)) FOR [Steam]
GO
ALTER TABLE [dbo].[StudentsExcel] ADD  CONSTRAINT [DF_StudentsExcel_Sscore]  DEFAULT ((0)) FOR [Sscore]
GO
ALTER TABLE [dbo].[StudentsExcel] ADD  CONSTRAINT [DF_StudentsExcel_Squiz]  DEFAULT ((0)) FOR [Squiz]
GO
ALTER TABLE [dbo].[StudentsExcel] ADD  CONSTRAINT [DF_StudentsExcel_Sattitude]  DEFAULT ((0)) FOR [Sattitude]
GO
ALTER TABLE [dbo].[Summary] ADD  CONSTRAINT [DF_Summary_Sshow]  DEFAULT ((1)) FOR [Sshow]
GO
ALTER TABLE [dbo].[Survey] ADD  DEFAULT ((0)) FOR [Vtype]
GO
ALTER TABLE [dbo].[Survey] ADD  DEFAULT ((0)) FOR [Vtotal]
GO
ALTER TABLE [dbo].[Survey] ADD  DEFAULT ((0)) FOR [Vscore]
GO
ALTER TABLE [dbo].[Survey] ADD  DEFAULT ((0)) FOR [Vclose]
GO
ALTER TABLE [dbo].[Survey] ADD  DEFAULT ((0)) FOR [Vpoint]
GO
ALTER TABLE [dbo].[SurveyFeedback] ADD  DEFAULT ((0)) FOR [Fvtype]
GO
ALTER TABLE [dbo].[SurveyFeedback] ADD  DEFAULT ((0)) FOR [Fscore]
GO
ALTER TABLE [dbo].[SurveyFeedback] ADD  DEFAULT ((0)) FOR [Fsid]
GO
ALTER TABLE [dbo].[SurveyItem] ADD  DEFAULT ((0)) FOR [Mscore]
GO
ALTER TABLE [dbo].[SurveyItem] ADD  DEFAULT ((0)) FOR [Mcount]
GO
ALTER TABLE [dbo].[SurveyItem] ADD  DEFAULT ((0)) FOR [Mblack]
GO
ALTER TABLE [dbo].[SurveyQuestion] ADD  DEFAULT ((0)) FOR [Qcount]
GO
ALTER TABLE [dbo].[SurveyQuestion] ADD  DEFAULT ((0)) FOR [Qblack]
GO
ALTER TABLE [dbo].[Teacher] ADD  CONSTRAINT [DF_Teacher_Hpermiss]  DEFAULT ((0)) FOR [Hpermiss]
GO
ALTER TABLE [dbo].[Teacher] ADD  DEFAULT ((0)) FOR [Hdelete]
GO
ALTER TABLE [dbo].[Teacher] ADD  DEFAULT ((0)) FOR [Hcount]
GO
ALTER TABLE [dbo].[TermTotal] ADD  DEFAULT ((0)) FOR [Tfscore]
GO
ALTER TABLE [dbo].[TermTotal] ADD  DEFAULT ((0)) FOR [Tvscore]
GO
ALTER TABLE [dbo].[TermTotal] ADD  DEFAULT ((0)) FOR [Tsid]
GO
ALTER TABLE [dbo].[TermTotal] ADD  DEFAULT ((0)) FOR [Ttxtform]
GO
ALTER TABLE [dbo].[TermTotal] ADD  DEFAULT ((0)) FOR [Tchinese]
GO
ALTER TABLE [dbo].[TopicDiscuss] ADD  DEFAULT ((0)) FOR [Tcount]
GO
ALTER TABLE [dbo].[TopicDiscuss] ADD  DEFAULT ((0)) FOR [Tclose]
GO
ALTER TABLE [dbo].[TopicReply] ADD  DEFAULT ((0)) FOR [Rban]
GO
ALTER TABLE [dbo].[TopicReply] ADD  DEFAULT ((0)) FOR [Rcid]
GO
ALTER TABLE [dbo].[TopicReply] ADD  DEFAULT ((0)) FOR [Rclass]
GO
ALTER TABLE [dbo].[TopicReply] ADD  DEFAULT ((0)) FOR [Rsid]
GO
ALTER TABLE [dbo].[TopicReply] ADD  DEFAULT ((0)) FOR [Ryear]
GO
ALTER TABLE [dbo].[TopicReply] ADD  DEFAULT ((0)) FOR [Redit]
GO
ALTER TABLE [dbo].[TopicReply] ADD  DEFAULT ((0)) FOR [Ragree]
GO
ALTER TABLE [dbo].[Turtle] ADD  DEFAULT ((0)) FOR [Tstudy]
GO
ALTER TABLE [dbo].[TurtleAnswer] ADD  DEFAULT ((0)) FOR [Alock]
GO
ALTER TABLE [dbo].[TurtleMatch] ADD  DEFAULT ((0)) FOR [Mpublish]
GO
ALTER TABLE [dbo].[TxtForm] ADD  DEFAULT ((0)) FOR [Mpublish]
GO
ALTER TABLE [dbo].[TxtForm] ADD  DEFAULT ((0)) FOR [Mdelete]
GO
ALTER TABLE [dbo].[TxtForm] ADD  DEFAULT ((0)) FOR [Mcollabo]
GO
ALTER TABLE [dbo].[TxtFormBack] ADD  DEFAULT ((0)) FOR [Rscore]
GO
ALTER TABLE [dbo].[Works] ADD  CONSTRAINT [DF_Works_Wscore]  DEFAULT ((0)) FOR [Wscore]
GO
ALTER TABLE [dbo].[Works] ADD  CONSTRAINT [DF_Works_Wvote]  DEFAULT ((0)) FOR [Wvote]
GO
ALTER TABLE [dbo].[Works] ADD  CONSTRAINT [DF_Works_Wegg]  DEFAULT ((1)) FOR [Wegg]
GO
ALTER TABLE [dbo].[Works] ADD  CONSTRAINT [DF_Works_Wcheck]  DEFAULT ((0)) FOR [Wcheck]
GO
ALTER TABLE [dbo].[Works] ADD  CONSTRAINT [DF_Works_Wcan]  DEFAULT ((1)) FOR [Wcan]
GO
ALTER TABLE [dbo].[Works] ADD  CONSTRAINT [DF_Works_Wgood]  DEFAULT ((0)) FOR [Wgood]
GO
ALTER TABLE [dbo].[Works] ADD  DEFAULT ((0)) FOR [Whit]
GO
ALTER TABLE [dbo].[Works] ADD  DEFAULT ((0)) FOR [Wlscore]
GO
ALTER TABLE [dbo].[Works] ADD  DEFAULT ((0)) FOR [Wlemotion]
GO
ALTER TABLE [dbo].[Works] ADD  DEFAULT ((0)) FOR [Woffice]
GO
ALTER TABLE [dbo].[Works] ADD  DEFAULT ((0)) FOR [Wflash]
GO
ALTER TABLE [dbo].[Works] ADD  DEFAULT ((0)) FOR [Werror]
GO
ALTER TABLE [dbo].[Works] ADD  DEFAULT ((0)) FOR [Wfscore]
GO
ALTER TABLE [dbo].[Works] ADD  DEFAULT ((0)) FOR [Wclass]
GO
ALTER TABLE [dbo].[Works] ADD  DEFAULT ((0)) FOR [Wsid]
GO
ALTER TABLE [dbo].[Works] ADD  DEFAULT ((0)) FOR [Wyear]
GO
ALTER TABLE [dbo].[Works] ADD  DEFAULT ((0)) FOR [Wdscore]
GO
ALTER TABLE [dbo].[Works] ADD  DEFAULT ((0)) FOR [Weditday]
GO
ALTER TABLE [dbo].[Works] ADD  DEFAULT ((0)) FOR [Wpass]
GO
ALTER TABLE [dbo].[WorksDiscuss] ADD  DEFAULT ((0)) FOR [Dsid]
GO
CREATE TABLE [dbo].[AIProvider](

	[Id] [int] IDENTITY(1,1) NOT NULL,

	[DisplayName] [nvarchar](50) NULL,

	[ProviderName] [nvarchar](50) NULL,

	[ModelName] [nvarchar](50) NULL,

	[ApiKey] [nvarchar](200) NULL,

	[BaseUrl] [nvarchar](200) NULL,

	[IsDefault] [bit] DEFAULT ((0)) NULL,

	[Hid] [int] NULL,

PRIMARY KEY CLUSTERED 

(

	[Id] ASC

)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]

) ON [PRIMARY]

GO



IF NOT EXISTS (SELECT 1 FROM Teacher WHERE Hname='admin')
BEGIN
insert into Teacher(Hname,Hpwd,Hpermiss,Hnote)
values ('admin','12345','1','管理员')   
END

/****** Object:  Table [dbo].[CourseSchedule]    Script Date: 2026/04/27 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CourseSchedule](
	[ScheduleID] [int] IDENTITY(1,1) NOT NULL,
	[SchoolYear] [int] NOT NULL,
	[Term] [int] NOT NULL,
	[WeekDay] [int] NOT NULL,
	[TimeSlot] [int] NOT NULL,
	[ClassName] [nvarchar](50) NULL,
	[Subject] [nvarchar](50) NULL,
	[CreateTime] [datetime] NULL,
	[TeacherID] [int] DEFAULT ((0)) NOT NULL,
	[ProfileID] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[ScheduleID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[HonorBoardSettings]    Script Date: 2026/04/27 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[HonorBoardSettings](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[Syear] [nvarchar](10) NOT NULL,
	[Scope] [nvarchar](20) NOT NULL,
	[Sgrade] [int] NULL,
	[Sclass] [int] NULL,
	[CreateTime] [datetime] NULL,
	[UpdateTime] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[CheckRecords]    Script Date: 2026/04/27 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CheckRecords](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[PcName] [nvarchar](50) NULL,
	[IpAddress] [nvarchar](50) NULL,
	[ClassName] [nvarchar](20) NULL,
	[HasRubbish] [bit] NULL,
	[DrawerClean] [bit] NULL,
	[EquipmentArranged] [bit] NULL,
	[ChairAdjusted] [bit] NULL,
	[KeyboardMouseDamaged] [bit] NULL,
	[CableUnplugged] [bit] NULL,
	[PeripheralUnplugged] [bit] NULL,
	[ScreenMarked] [bit] NULL,
	[SubmitTime] [datetime] DEFAULT GETDATE() NULL,
	[snid] [int] NULL,
	[xuehao] [nvarchar](20) NULL,
	[sname] [nvarchar](20) NULL,
	[suser] [nvarchar](50) NULL,
	[Comment] [nvarchar](500) NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TimeSlots]    Script Date: 2026/04/27 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TimeSlots](
	[SlotID] [int] IDENTITY(1,1) NOT NULL,
	[SlotName] [nvarchar](100) NOT NULL,
	[StartTime] [time] NOT NULL,
	[EndTime] [time] NOT NULL,
	[ProfileID] [int] NULL,
	[DisplayOrder] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[SlotID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TimeSlotProfiles]    Script Date: 2026/04/27 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TimeSlotProfiles](
	[ProfileID] [int] IDENTITY(1,1) NOT NULL,
	[ProfileName] [nvarchar](50) NOT NULL,
	[GradeFrom] [int] NOT NULL DEFAULT ((1)),
	[GradeTo] [int] NOT NULL DEFAULT ((12)),
	[DisplayOrder] [int] NOT NULL DEFAULT ((0)),
PRIMARY KEY CLUSTERED 
(
	[ProfileID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT 1 FROM [dbo].[TimeSlotProfiles])
BEGIN
	INSERT INTO [dbo].[TimeSlotProfiles] ([ProfileName],[GradeFrom],[GradeTo],[DisplayOrder]) VALUES (N'默认作息',1,12,0)
END
GO
/****** Object:  Table [dbo].[BackupLogs]    Script Date: 2026/04/30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[BackupLogs](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[BackupFileName] [nvarchar](255) NOT NULL,
	[BackupPath] [nvarchar](500) NOT NULL,
	[FileSizeKB] [int] NOT NULL,
	[BackupTime] [datetime] NOT NULL DEFAULT GETDATE(),
	[BackupType] [nvarchar](50) NOT NULL,
	[Status] [nvarchar](50) NOT NULL,
	[Message] [nvarchar](1000) NULL,
	[Checksum] [nvarchar](64) NULL,
 CONSTRAINT [PK_BackupLogs] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[SurveyPaper]    Script Date: 2026/09/13 ******/
IF OBJECT_ID('dbo.SurveyPaper', 'U') IS NULL
BEGIN
CREATE TABLE [dbo].[SurveyPaper](
	[Sid] [int] IDENTITY(1,1) NOT NULL,
	[Stitle] [nvarchar](100) NULL,
	[Sdescription] [nvarchar](500) NULL,
	[Scid] [int] NULL,
	[Shid] [int] NULL,
	[Stime] [datetime] NULL,
	[Sclose] [bit] NULL,
	[Scount] [int] NULL,
	[Sdata] [ntext] NULL,
	[Sorder] [nvarchar](50) NULL,
 CONSTRAINT [PK_SurveyPaper] PRIMARY KEY CLUSTERED 
(
	[Sid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
END
GO
/****** Object:  Table [dbo].[SurveyResponse]    Script Date: 2026/09/13 ******/
IF OBJECT_ID('dbo.SurveyResponse', 'U') IS NULL
BEGIN
CREATE TABLE [dbo].[SurveyResponse](
	[Rid] [int] IDENTITY(1,1) NOT NULL,
	[Sid] [int] NULL,
	[Rsid] [int] NULL,
	[Rsnum] [nvarchar](50) NULL,
	[Rsname] [nvarchar](50) NULL,
	[Rsgrade] [int] NULL,
	[Rsclass] [int] NULL,
	[Rtime] [datetime] NULL,
	[Rdata] [ntext] NULL,
 CONSTRAINT [PK_SurveyResponse] PRIMARY KEY CLUSTERED 
(
	[Rid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
END
GO

-- === 迁移补齐（与 App_Code/Utility/UpdateGrade.cs 同步）===
-- 说明：以下为 DbMigration.cs 中尚未并入本建库脚本的迁移变更，按版本顺序追加，全部写成幂等语句，可重复执行不报错。
--       表/列定义、类型、主键、默认值、索引均严格照抄对应 UpdateGrade 静态方法中的真实 DDL。
-- 注意：Answers / Exams 等表由 UpdateGrade 旧升级分支创建；examext 附加表（xztunit/xztquesdb/xztimgdb/
--       xztexam/xztqutestrec/xztstscore/xztsysset/xztrandqu）自 1.9.4.13 起由本脚本末尾的迁移段直接建表
--       （不存在才建），不再依赖手工执行 examext 的外部脚本；对已存在的表仍只追加「加列/改列」并加
--       OBJECT_ID 存在性保护，避免报错。
GO

-- ----------------------------------------------------------------
-- 1.8.0  ← UpdateTable1800  新增 AISkill 表
-- ----------------------------------------------------------------
IF OBJECT_ID(N'[dbo].[AISkill]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AISkill] (
        [Id] INT IDENTITY(1,1) PRIMARY KEY,
        [SkillName] NVARCHAR(100) NULL,
        [PromptContent] NVARCHAR(MAX) NULL,
        [IsActive] BIT DEFAULT 1
    )
END
GO

-- ----------------------------------------------------------------
-- 1.8.0.1  ← UpdateTable1801  新增 ClassInfo 表
-- ----------------------------------------------------------------
IF OBJECT_ID(N'[dbo].[ClassInfo]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ClassInfo] (
        [ClassID] INT IDENTITY(1,1) PRIMARY KEY,
        [ClassName] NVARCHAR(50) NOT NULL,
        [Grade] INT NOT NULL,
        [Class] INT NOT NULL,
        [IsActive] BIT DEFAULT 1 NOT NULL
    )
END
GO

-- ----------------------------------------------------------------
-- 1.8.0.3  ← UpdateTable1803  新增 kechengbiao 表
-- ----------------------------------------------------------------
IF OBJECT_ID(N'[dbo].[kechengbiao]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[kechengbiao] (
        [Id] INT IDENTITY(1,1) PRIMARY KEY,
        [Year] INT NOT NULL,
        [Day1] NVARCHAR(255) NOT NULL,
        [Day2] NVARCHAR(255) NOT NULL,
        [Term] INT NOT NULL,
        [TeacherId] INT NOT NULL,
        [SubjectId] INT NOT NULL,
        [Day3] NVARCHAR(255) NOT NULL,
        [Day4] NVARCHAR(255) NOT NULL,
        [Day5] NVARCHAR(255) NOT NULL,
        [SlotNumber] INT NULL,
        [StartTime] TIME NULL,
        [EndTime] TIME NULL
    )
END
GO

-- ----------------------------------------------------------------
-- 1.8.0.4  ← UpdateTable1804  新增在线考试 Exam 主表
-- ----------------------------------------------------------------
IF OBJECT_ID(N'[dbo].[Exam]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Exam] (
        [ExamId] INT IDENTITY(1,1) PRIMARY KEY,
        [ExamCode] NVARCHAR(20) NOT NULL,
        [ExamName] NVARCHAR(200) NOT NULL,
        [PaperId] INT NOT NULL,
        [ExamType] INT DEFAULT 1,
        [StartTime] DATETIME NOT NULL,
        [EndTime] DATETIME NOT NULL,
        [Duration] INT DEFAULT 60,
        [LateMinutes] INT DEFAULT 0,
        [AllowRetake] INT DEFAULT 0,
        [ShowAnswer] INT DEFAULT 0,
        [ShowScore] INT DEFAULT 1,
        [ShowRank] INT DEFAULT 0,
        [AntiCheat] NVARCHAR(MAX) NULL,
        [Password] NVARCHAR(100) NULL,
        [IpWhitelist] NVARCHAR(MAX) NULL,
        [MaxParticipants] INT DEFAULT 0,
        [ParticipantType] INT DEFAULT 1,
        [Participants] NVARCHAR(MAX) NULL,
        [Status] INT DEFAULT 0,
        [PublishTime] DATETIME NULL,
        [CreateBy] NVARCHAR(50) NULL,
        [CreateTime] DATETIME DEFAULT GETDATE(),
        [UpdateBy] NVARCHAR(50) NULL,
        [UpdateTime] DATETIME NULL,
        [TimeMode] INT DEFAULT 1,
        [ValidDays] INT DEFAULT 0
    )
END
GO

-- ----------------------------------------------------------------
-- 1.8.0.5  ← UpdateTable1805  新增在线考试题库表 ExamQuestionBank
-- ----------------------------------------------------------------
IF OBJECT_ID(N'[dbo].[ExamQuestionBank]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ExamQuestionBank] (
        [BankId] INT IDENTITY(1,1) PRIMARY KEY,
        [BankCode] NVARCHAR(50) NOT NULL,
        [BankName] NVARCHAR(100) NOT NULL,
        [SubjectId] INT NULL,
        [GradeId] INT NULL,
        [Description] NVARCHAR(500) NULL,
        [QuestionCount] INT DEFAULT 0,
        [Status] INT DEFAULT 1,
        [CreateBy] NVARCHAR(50) NULL,
        [CreateTime] DATETIME DEFAULT GETDATE(),
        [UpdateBy] NVARCHAR(50) NULL,
        [UpdateTime] DATETIME NULL,
        [CourseId] INT NULL
    )
END
GO

-- ----------------------------------------------------------------
-- 1.8.0.6  ← UpdateTable1806  新增在线考试题目表 ExamQuestion
-- ----------------------------------------------------------------
IF OBJECT_ID(N'[dbo].[ExamQuestion]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ExamQuestion] (
        [QuestionId] BIGINT IDENTITY(1,1) PRIMARY KEY,
        [BankId] INT NOT NULL,
        [QuestionType] INT NOT NULL,
        [QuestionContent] NVARCHAR(MAX) NOT NULL,
        [QuestionText] NVARCHAR(1000) NOT NULL,
        [Options] NVARCHAR(MAX) NULL,
        [Answer] NVARCHAR(MAX) NULL,
        [QuestionConfig] NVARCHAR(MAX) NULL,
        [Analysis] NVARCHAR(MAX) NULL,
        [Score] DECIMAL(5,2) DEFAULT 2.00,
        [Difficulty] INT DEFAULT 1,
        [KnowledgePoint] NVARCHAR(200) NULL,
        [Tags] NVARCHAR(200) NULL,
        [Image] NVARCHAR(200) NULL,
        [Audio] NVARCHAR(200) NULL,
        [Video] NVARCHAR(200) NULL,
        [ParentId] BIGINT NULL,
        [SortOrder] INT DEFAULT 0,
        [Status] INT DEFAULT 1,
        [UseCount] INT DEFAULT 0,
        [CorrectRate] DECIMAL(5,2) DEFAULT 0.00,
        [CreateBy] NVARCHAR(50) NULL,
        [CreateTime] DATETIME DEFAULT GETDATE(),
        [UpdateBy] NVARCHAR(50) NULL,
        [UpdateTime] DATETIME NULL,
        [GradeId] INT NULL,
        [CourseId] INT NULL
    )
END
GO

-- ----------------------------------------------------------------
-- 1.8.0.7  ← UpdateTable1807  新增在线考试试卷表 ExamPaper
-- ----------------------------------------------------------------
IF OBJECT_ID(N'[dbo].[ExamPaper]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ExamPaper] (
        [PaperId] INT IDENTITY(1,1) PRIMARY KEY,
        [PaperCode] NVARCHAR(20) NOT NULL,
        [PaperName] NVARCHAR(200) NOT NULL,
        [PaperType] INT DEFAULT 1,
        [SubjectId] INT NULL,
        [GradeId] INT NULL,
        [TotalScore] DECIMAL(5,2) DEFAULT 100.00,
        [PassScore] DECIMAL(5,2) DEFAULT 60.00,
        [QuestionCount] INT DEFAULT 0,
        [Duration] INT DEFAULT 60,
        [Description] NVARCHAR(MAX) NULL,
        [Sections] NVARCHAR(MAX) NULL,
        [RandomConfig] NVARCHAR(MAX) NULL,
        [Status] INT DEFAULT 0,
        [CreateBy] NVARCHAR(50) NULL,
        [CreateTime] DATETIME DEFAULT GETDATE(),
        [UpdateBy] NVARCHAR(50) NULL,
        [UpdateTime] DATETIME NULL
    )
END
GO

-- ----------------------------------------------------------------
-- 1.8.0.8  ← UpdateTable1808  新增在线考试试卷题目关联表 ExamPaperQuestion
-- ----------------------------------------------------------------
IF OBJECT_ID(N'[dbo].[ExamPaperQuestion]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ExamPaperQuestion] (
        [Id] BIGINT IDENTITY(1,1) PRIMARY KEY,
        [PaperId] INT NOT NULL,
        [QuestionId] BIGINT NOT NULL,
        [SectionName] NVARCHAR(100) NULL,
        [Score] DECIMAL(5,2) NOT NULL,
        [SortOrder] INT DEFAULT 0
    )
END
GO

-- ----------------------------------------------------------------
-- 1.8.0.9  ← UpdateTable1809  新增在线考试答卷表 ExamAnswer
-- ----------------------------------------------------------------
IF OBJECT_ID(N'[dbo].[ExamAnswer]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ExamAnswer] (
        [AnswerId] BIGINT IDENTITY(1,1) PRIMARY KEY,
        [ExamId] INT NOT NULL,
        [PaperId] INT NOT NULL,
        [StudentId] NVARCHAR(50) NOT NULL,
        [StudentName] NVARCHAR(50) NULL,
        [ClassId] INT NULL,
        [Answers] NVARCHAR(MAX) NULL,
        [TempAnswers] NVARCHAR(MAX) NULL,
        [RandomQuestions] NVARCHAR(MAX) NULL,
        [StartTime] DATETIME NOT NULL,
        [SubmitTime] DATETIME NULL,
        [Duration] INT DEFAULT 0,
        [TotalScore] DECIMAL(5,2) DEFAULT 0,
        [ObjectiveScore] DECIMAL(5,2) DEFAULT 0,
        [SubjectiveScore] DECIMAL(5,2) DEFAULT 0,
        [ScoreDetails] NVARCHAR(MAX) NULL,
        [Status] INT DEFAULT 0,
        [IpAddress] NVARCHAR(50) NULL,
        [UserAgent] NVARCHAR(500) NULL,
        [MarkedBy] NVARCHAR(50) NULL,
        [MarkTime] DATETIME NULL,
        [Remark] NVARCHAR(500) NULL
    )
END
GO

-- ----------------------------------------------------------------
-- 1.8.1.0  ← UpdateTable1810  新增在线考试作答日志表 ExamAnswerLog
-- ----------------------------------------------------------------
IF OBJECT_ID(N'[dbo].[ExamAnswerLog]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ExamAnswerLog] (
        [LogId] BIGINT IDENTITY(1,1) PRIMARY KEY,
        [AnswerId] BIGINT NOT NULL,
        [EventType] INT NOT NULL,
        [EventData] NVARCHAR(MAX) NULL,
        [EventTime] DATETIME DEFAULT GETDATE()
    )
END
GO

-- ----------------------------------------------------------------
-- 1.8.1.1  ← UpdateTable1811  新增在线考试成绩表 ExamResult
-- ----------------------------------------------------------------
IF OBJECT_ID(N'[dbo].[ExamResult]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ExamResult] (
        [ResultId] BIGINT IDENTITY(1,1) PRIMARY KEY,
        [ExamId] INT NOT NULL,
        [AnswerId] BIGINT NOT NULL,
        [StudentId] NVARCHAR(50) NOT NULL,
        [StudentName] NVARCHAR(50) NULL,
        [ClassId] INT NULL,
        [TotalScore] DECIMAL(5,2) DEFAULT 0,
        [ObjectiveScore] DECIMAL(5,2) DEFAULT 0,
        [SubjectiveScore] DECIMAL(5,2) DEFAULT 0,
        [RankInClass] INT NULL,
        [RankInGrade] INT NULL,
        [CorrectCount] INT DEFAULT 0,
        [WrongCount] INT DEFAULT 0,
        [PartialCount] INT DEFAULT 0,
        [Duration] INT DEFAULT 0,
        [SubmitTime] DATETIME NULL,
        [Status] INT DEFAULT 1
    )
END
GO

-- ----------------------------------------------------------------
-- 1.8.1.2  ← UpdateTable1812  新增考试题型字典表 ExamDictQuestionType
-- ----------------------------------------------------------------
IF OBJECT_ID(N'[dbo].[ExamDictQuestionType]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ExamDictQuestionType] (
        [TypeId] INT NOT NULL PRIMARY KEY,
        [TypeName] NVARCHAR(50) NOT NULL,
        [TypeCode] NVARCHAR(20) NOT NULL,
        [HasOptions] INT DEFAULT 0,
        [AutoScore] INT DEFAULT 1,
        [SortOrder] INT DEFAULT 0,
        [Status] INT DEFAULT 1
    )
END
GO

-- ----------------------------------------------------------------
-- 1.8.1.3  ← UpdateTable1813  新增考试问卷表 ExamSurvey
-- ----------------------------------------------------------------
IF OBJECT_ID(N'[dbo].[ExamSurvey]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ExamSurvey] (
        [SurveyId] INT IDENTITY(1,1) PRIMARY KEY,
        [SurveyCode] NVARCHAR(20) NOT NULL,
        [SurveyName] NVARCHAR(200) NOT NULL,
        [SurveyType] INT DEFAULT 1,
        [Questions] NVARCHAR(MAX) NOT NULL,
        [Settings] NVARCHAR(MAX) NULL,
        [StartTime] DATETIME NULL,
        [EndTime] DATETIME NULL,
        [Anonymous] INT DEFAULT 0,
        [Status] INT DEFAULT 0,
        [CreateBy] NVARCHAR(50) NULL,
        [CreateTime] DATETIME DEFAULT GETDATE()
    )
END
GO

-- ----------------------------------------------------------------
-- 1.8.1.4  ← UpdateTable1814  新增考试问卷答卷表 ExamSurveyAnswer
-- ----------------------------------------------------------------
IF OBJECT_ID(N'[dbo].[ExamSurveyAnswer]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ExamSurveyAnswer] (
        [AnswerId] BIGINT IDENTITY(1,1) PRIMARY KEY,
        [SurveyId] INT NOT NULL,
        [UserId] NVARCHAR(50) NULL,
        [Answers] NVARCHAR(MAX) NOT NULL,
        [SubmitTime] DATETIME DEFAULT GETDATE(),
        [IpAddress] NVARCHAR(50) NULL
    )
END
GO

-- ----------------------------------------------------------------
-- 1.8.1.6  ← UpdateTable1816  新增荣誉配置表 HonorConfig
-- ----------------------------------------------------------------
IF OBJECT_ID(N'[dbo].[HonorConfig]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[HonorConfig] (
        [HonorCode] NVARCHAR(50) NOT NULL PRIMARY KEY,
        [HonorName] NVARCHAR(50) NOT NULL,
        [HonorType] NVARCHAR(50) NOT NULL,
        [IconClass] NVARCHAR(100) NULL,
        [IconEmoji] NVARCHAR(10) NULL,
        [Description] NVARCHAR(200) NULL,
        [IsActive] BIT DEFAULT 1,
        [SortOrder] INT NULL
    )
END
GO

-- ----------------------------------------------------------------
-- 1.8.1.7  ← UpdateTable1817  新增学生荣誉表 StudentHonors
-- ----------------------------------------------------------------
IF OBJECT_ID(N'[dbo].[StudentHonors]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[StudentHonors] (
        [ID] INT IDENTITY(1,1) PRIMARY KEY,
        [Snum] NVARCHAR(50) NOT NULL,
        [HonorCode] NVARCHAR(50) NOT NULL,
        [HonorLevel] INT DEFAULT 1 NOT NULL,
        [EarnDate] DATETIME DEFAULT GETDATE() NOT NULL,
        [EarnCount] INT DEFAULT 1 NOT NULL,
        [Continuous] INT DEFAULT 1 NOT NULL,
        [Term] NVARCHAR(20) NULL,
        [Remarks] NVARCHAR(500) NULL
    )
END
GO

-- ----------------------------------------------------------------
-- 1.8.1.8  ← UpdateTable1818  新增表现分数表 performance_score
-- ----------------------------------------------------------------
IF OBJECT_ID(N'[dbo].[performance_score]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[performance_score] (
        [Id] INT IDENTITY(1,1) PRIMARY KEY,
        [StudentId] NVARCHAR(50) NOT NULL,
        [StudentName] NVARCHAR(50) NOT NULL,
        [Score] INT NOT NULL,
        [Reason] NVARCHAR(255) NULL,
        [CreateTime] DATETIME DEFAULT GETDATE()
    )
END
GO

-- ----------------------------------------------------------------
-- 1.8.1.9  ← UpdateTable1819  新增授课记录表 Skdj
-- ----------------------------------------------------------------
IF OBJECT_ID(N'[dbo].[Skdj]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Skdj] (
        [Ssid] INT IDENTITY(1,1) PRIMARY KEY,
        [Sstid] INT NULL,
        [Ssdate] DATETIME NULL,
        [SSyear] INT NULL,
        [SSmonth] INT NULL,
        [SSday] INT NULL,
        [SSweek] NVARCHAR(50) NULL,
        [Ssession] NVARCHAR(20) NULL,
        [SSgrade] INT NULL,
        [SSclass] INT NULL,
        [Ssctitle] NVARCHAR(MAX) NULL,
        [Sstname] NVARCHAR(50) NULL,
        [Ssnotes] NVARCHAR(MAX) NULL
    )
END
GO

-- ----------------------------------------------------------------
-- 1.8.2.0  ← UpdateTable1820  新增学生成绩表 student_scores
-- ----------------------------------------------------------------
IF OBJECT_ID(N'[dbo].[student_scores]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[student_scores] (
        [ID] INT IDENTITY(1,1) PRIMARY KEY,
        [StudentID] NVARCHAR(20) NOT NULL,
        [Qattitude] DECIMAL(5,2) DEFAULT 0,
        [Wscore] DECIMAL(5,2) DEFAULT 0,
        [CreateDate] DATE DEFAULT GETDATE(),
        [CreatedAt] DATETIME DEFAULT GETDATE()
    )
END
GO

-- ----------------------------------------------------------------
-- 1.8.2.1  ← UpdateTable1821  新增讲师表 Teachers
-- ----------------------------------------------------------------
IF OBJECT_ID(N'[dbo].[Teachers]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Teachers] (
        [Tid] INT IDENTITY(1,1) PRIMARY KEY,
        [TeacherName] NVARCHAR(50) NULL,
        [TeacherPwd] NVARCHAR(50) NULL,
        [Theme] NVARCHAR(50) NULL,
        [Tdate] DATETIME NULL
    )
END
GO

-- ----------------------------------------------------------------
-- 1.8.2.2  ← UpdateTable1822  新增临时座位表 TempSeat
-- ----------------------------------------------------------------
IF OBJECT_ID(N'[dbo].[TempSeat]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TempSeat] (
        [Tid] INT IDENTITY(1,1) PRIMARY KEY,
        [Snum] NVARCHAR(50) NOT NULL,
        [TempIp] NVARCHAR(50) NULL,
        [TempSeat] NVARCHAR(50) NULL,
        [ExpireTime] DATETIME NOT NULL,
        [CreateTime] DATETIME NOT NULL
    )
END
GO

-- ----------------------------------------------------------------
-- 1.8.2.3  ← UpdateTable1823  新增主题设置表 ThemeSettings
-- ----------------------------------------------------------------
IF OBJECT_ID(N'[dbo].[ThemeSettings]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ThemeSettings] (
        [SettingId] INT IDENTITY(1,1) PRIMARY KEY,
        [SettingKey] NVARCHAR(50) NULL,
        [SettingValue] NVARCHAR(200) NULL,
        [SettingDesc] NVARCHAR(200) NULL,
        [CreatedDate] DATETIME NULL
    )
END
GO

-- ----------------------------------------------------------------
-- 1.9.0  ← UpdateTable1900  新增 AICustomSkill 表
-- （注：该方法在表不存在时还会用 C# 助手 AIGaugeSkillHelper / AIStudentExamSkillHelper
--   的返回值写入两条默认技能种子数据；种子内容由代码生成、非 SQL DDL，此处不固化，
--   运行时由应用侧 EnsureDefaultStudentExamSkill 等逻辑按需补齐。）
-- ----------------------------------------------------------------
IF OBJECT_ID(N'[dbo].[AICustomSkill]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AICustomSkill] (
        [Id] INT IDENTITY(1,1) PRIMARY KEY,
        [SkillName] NVARCHAR(100) NOT NULL,
        [PromptContent] NVARCHAR(MAX) NOT NULL,
        [SkillScope] NVARCHAR(200) NOT NULL DEFAULT '',
        [IsActive] BIT NOT NULL DEFAULT 1
    )
END
GO

-- ----------------------------------------------------------------
-- 1.9.1.1  ← UpdateTable1911  新增学生测验 AI 评估表 AIStudentExamAssessment
-- ----------------------------------------------------------------
IF OBJECT_ID(N'[dbo].[AIStudentExamAssessment]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AIStudentExamAssessment] (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [Fid] INT NULL,
        [Sid] INT NULL,
        [Snum] NVARCHAR(50) NULL,
        [Sname] NVARCHAR(50) NULL,
        [Cid] INT NULL,
        [Lid] INT NULL,
        [Vid] INT NULL,
        [ProviderName] NVARCHAR(100) NULL,
        [SkillName] NVARCHAR(100) NULL,
        [Summary] NVARCHAR(500) NULL,
        [AssessmentContent] NVARCHAR(MAX) NULL,
        [LearningLog] NVARCHAR(MAX) NULL,
        [AnswerLog] NVARCHAR(MAX) NULL,
        [Score] INT NULL,
        [QuestionCount] INT NULL,
        [IsFallback] BIT NOT NULL DEFAULT 0,
        [CreatedAt] DATETIME NOT NULL DEFAULT GETDATE()
    )
END
GO

-- ----------------------------------------------------------------
-- 1.9.1.2  ← UpdateTable1912  Survey 表新增 AI 评价开关字段 Venableai
-- ----------------------------------------------------------------
IF COL_LENGTH(N'[dbo].[Survey]', N'Venableai') IS NULL
    ALTER TABLE [dbo].[Survey] ADD [Venableai] BIT DEFAULT 0;
GO
UPDATE [dbo].[Survey] SET [Venableai] = 0 WHERE [Venableai] IS NULL;
GO

-- ----------------------------------------------------------------
-- 1.9.1.3  ← UpdateTable1913  新增课程活动计划单草案续写表 CourseActivityPlanDraft 及索引
-- ----------------------------------------------------------------
IF OBJECT_ID(N'[dbo].[CourseActivityPlanDraft]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[CourseActivityPlanDraft] (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [Cid] INT NOT NULL,
        [Hid] INT NOT NULL,
        [Topic] NVARCHAR(200) NOT NULL,
        [Grade] NVARCHAR(50) NULL,
        [Duration] NVARCHAR(50) NULL,
        [TeachingGoalsInput] NVARCHAR(500) NULL,
        [ExistingCourseContentSnapshot] NVARCHAR(MAX) NULL,
        [DraftJson] NVARCHAR(MAX) NOT NULL,
        [LinkedMissionId] INT NULL,
        [LinkedListMenuId] INT NULL,
        [CreatedAt] DATETIME NOT NULL DEFAULT GETDATE(),
        [UpdatedAt] DATETIME NOT NULL DEFAULT GETDATE()
    )
END
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_CourseActivityPlanDraft_Cid' AND object_id = OBJECT_ID(N'[dbo].[CourseActivityPlanDraft]'))
    CREATE UNIQUE NONCLUSTERED INDEX [UX_CourseActivityPlanDraft_Cid] ON [dbo].[CourseActivityPlanDraft] ([Cid] ASC) INCLUDE ([Hid], [UpdatedAt]);
GO

-- ----------------------------------------------------------------
-- 1.9.1.5  ← UpdateTable1915  Answers 表新增 Arev
-- （Answers 表由外部脚本创建，不在 learnsite.sql 中，加表存在性保护）
-- ----------------------------------------------------------------
IF OBJECT_ID(N'[dbo].[Answers]', N'U') IS NOT NULL AND COL_LENGTH(N'[dbo].[Answers]', N'Arev') IS NULL
    ALTER TABLE [dbo].[Answers] ADD [Arev] BIT;
GO

-- ----------------------------------------------------------------
-- 1.9.1.6  ← UpdateTable1916  Students 表补齐成绩字段
-- ----------------------------------------------------------------
IF COL_LENGTH(N'[dbo].[Students]', N'Slearnscore') IS NULL
    ALTER TABLE [dbo].[Students] ADD [Slearnscore] INT DEFAULT 0;
GO
IF COL_LENGTH(N'[dbo].[Students]', N'Speerevalscore') IS NULL
    ALTER TABLE [dbo].[Students] ADD [Speerevalscore] INT DEFAULT 0;
GO
IF COL_LENGTH(N'[dbo].[Students]', N'Swebstudy') IS NULL
    ALTER TABLE [dbo].[Students] ADD [Swebstudy] INT DEFAULT 0;
GO
IF COL_LENGTH(N'[dbo].[Students]', N'Sautonomic') IS NULL
    ALTER TABLE [dbo].[Students] ADD [Sautonomic] INT DEFAULT 0;
GO
IF COL_LENGTH(N'[dbo].[Students]', N'Sgame') IS NULL
    ALTER TABLE [dbo].[Students] ADD [Sgame] INT DEFAULT 0;
GO
IF COL_LENGTH(N'[dbo].[Students]', N'Sdetect') IS NULL
    ALTER TABLE [dbo].[Students] ADD [Sdetect] INT DEFAULT 0;
GO
IF COL_LENGTH(N'[dbo].[Students]', N'Ssignin') IS NULL
    ALTER TABLE [dbo].[Students] ADD [Ssignin] INT DEFAULT 0;
GO

-- ----------------------------------------------------------------
-- 1.9.1.7  ← UpdateTable1917  Soft 表新增免学分下载字段 Ffree
-- ----------------------------------------------------------------
IF COL_LENGTH(N'[dbo].[Soft]', N'Ffree') IS NULL
    ALTER TABLE [dbo].[Soft] ADD [Ffree] BIT DEFAULT 0;
GO

-- ----------------------------------------------------------------
-- 1.9.1.8  ← UpdateTable1918  Answers 新增 Acredit、Exams 新增 Eorder
-- （Answers / Exams 表由外部脚本创建，不在 learnsite.sql 中，加表存在性保护）
-- ----------------------------------------------------------------
IF OBJECT_ID(N'[dbo].[Answers]', N'U') IS NOT NULL AND COL_LENGTH(N'[dbo].[Answers]', N'Acredit') IS NULL
    ALTER TABLE [dbo].[Answers] ADD [Acredit] INT;
GO
IF OBJECT_ID(N'[dbo].[Exams]', N'U') IS NOT NULL AND COL_LENGTH(N'[dbo].[Exams]', N'Eorder') IS NULL
    ALTER TABLE [dbo].[Exams] ADD [Eorder] NVARCHAR(50);
GO

-- ----------------------------------------------------------------
-- 1.9.3.0  ← UpdateTable1930  新增数据收集表 QfTask 与数据表 QfData 及索引
-- ----------------------------------------------------------------
IF OBJECT_ID(N'[dbo].[QfTask]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[QfTask] (
        [Qid] INT IDENTITY(1,1) PRIMARY KEY,
        [Qtitle] NVARCHAR(200) NOT NULL DEFAULT '',
        [Qcid] INT NOT NULL DEFAULT 0,
        [Qschema] NVARCHAR(MAX) NULL,
        [Qowner] INT NOT NULL DEFAULT 0,
        [Qpublish] INT NOT NULL DEFAULT 0,
        [Qdate] DATETIME NOT NULL DEFAULT GETDATE()
    )
END
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_QfTask_Qcid' AND object_id = OBJECT_ID(N'[dbo].[QfTask]'))
    CREATE NONCLUSTERED INDEX [IX_QfTask_Qcid] ON [dbo].[QfTask] ([Qcid]);
GO
IF OBJECT_ID(N'[dbo].[QfData]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[QfData] (
        [Did] INT IDENTITY(1,1) PRIMARY KEY,
        [Qid] INT NOT NULL DEFAULT 0,
        [Dsid] INT NOT NULL DEFAULT 0,
        [Dsnum] NVARCHAR(50) NOT NULL DEFAULT '',
        [Dsname] NVARCHAR(50) NOT NULL DEFAULT '',
        [Dgrade] INT NOT NULL DEFAULT 0,
        [Dclass] INT NOT NULL DEFAULT 0,
        [Dgroup] INT NOT NULL DEFAULT 0,
        [Ddata] NVARCHAR(MAX) NULL,
        [Dtime] DATETIME NOT NULL DEFAULT GETDATE(),
        [Dip] NVARCHAR(50) NOT NULL DEFAULT '',
        CONSTRAINT [UQ_QfData_QidDsid] UNIQUE ([Qid], [Dsid])
    )
END
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_QfData_Qid' AND object_id = OBJECT_ID(N'[dbo].[QfData]'))
    CREATE NONCLUSTERED INDEX [IX_QfData_Qid] ON [dbo].[QfData] ([Qid]);
GO

-- ----------------------------------------------------------------
-- 1.9.3.1  ← UpdateTable1931  新增学案-知识库绑定表 CourseKB 及索引
-- ----------------------------------------------------------------
IF OBJECT_ID(N'[dbo].[CourseKB]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[CourseKB] (
        [Id] INT IDENTITY(1,1) PRIMARY KEY,
        [Cid] INT NOT NULL DEFAULT 0,
        [KbPath] NVARCHAR(255) NOT NULL DEFAULT '',
        [CreateTime] DATETIME NOT NULL DEFAULT GETDATE()
    )
END
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_CourseKB_Cid' AND object_id = OBJECT_ID(N'[dbo].[CourseKB]'))
    CREATE NONCLUSTERED INDEX [IX_CourseKB_Cid] ON [dbo].[CourseKB] ([Cid]);
GO

-- ----------------------------------------------------------------
-- 1.9.3.2  ← UpdateTable1932  新增学生 AI 对话记录表 AIChatLog 与管控表 AIChatGuard
-- ----------------------------------------------------------------
IF OBJECT_ID(N'[dbo].[AIChatLog]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AIChatLog] (
        [Id] INT IDENTITY(1,1) PRIMARY KEY,
        [Sid] INT NOT NULL DEFAULT 0,
        [Snum] NVARCHAR(50) NOT NULL DEFAULT '',
        [Sname] NVARCHAR(50) NOT NULL DEFAULT '',
        [Sgrade] INT NOT NULL DEFAULT 0,
        [Sclass] INT NOT NULL DEFAULT 0,
        [Cid] INT NOT NULL DEFAULT 0,
        [LogDate] DATETIME NOT NULL DEFAULT GETDATE(),
        [Content] NVARCHAR(MAX) NOT NULL DEFAULT '',
        [MsgCount] INT NOT NULL DEFAULT 0,
        [RiskScore] INT NOT NULL DEFAULT 0,
        [RiskEvents] NVARCHAR(MAX) NOT NULL DEFAULT '',
        [CreateTime] DATETIME NOT NULL DEFAULT GETDATE(),
        [UpdateTime] DATETIME NOT NULL DEFAULT GETDATE(),
        CONSTRAINT [UQ_AIChatLog_SidDate] UNIQUE ([Sid], [LogDate])
    )
END
GO
IF OBJECT_ID(N'[dbo].[AIChatGuard]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AIChatGuard] (
        [Id] INT IDENTITY(1,1) PRIMARY KEY,
        [Sid] INT NOT NULL DEFAULT 0,
        [Snum] NVARCHAR(50) NOT NULL DEFAULT '',
        [Sname] NVARCHAR(50) NOT NULL DEFAULT '',
        [Sgrade] INT NOT NULL DEFAULT 0,
        [Sclass] INT NOT NULL DEFAULT 0,
        [Status] INT NOT NULL DEFAULT 0,
        [WarnedAt] DATETIME NULL,
        [BlockedAt] DATETIME NULL,
        [AutoRecoverAt] DATETIME NULL,
        [ManualBlock] INT NOT NULL DEFAULT 0,
        [Reason] NVARCHAR(400) NOT NULL DEFAULT '',
        [FloodCount] INT NOT NULL DEFAULT 0,
        [FloodWindowStart] DATETIME NULL,
        [UpdateTime] DATETIME NOT NULL DEFAULT GETDATE(),
        CONSTRAINT [UQ_AIChatGuard_Sid] UNIQUE ([Sid])
    )
END
GO

-- ----------------------------------------------------------------
-- 1.9.3.3  ← UpdateTable1933  QfData 新增数据分字段 Dscore
-- ----------------------------------------------------------------
IF OBJECT_ID(N'[dbo].[QfData]', N'U') IS NOT NULL AND COL_LENGTH(N'[dbo].[QfData]', N'Dscore') IS NULL
    ALTER TABLE [dbo].[QfData] ADD [Dscore] INT NOT NULL DEFAULT -1;
GO

-- ----------------------------------------------------------------
-- 1.9.3.4  ← UpdateTable1934  QfData.Dscore 默认值改为 -1，并把历史 0 改为 -1
-- （默认约束名由系统动态生成，故按列名从 sys.default_constraints 查明后删除，再重加）
-- ----------------------------------------------------------------
IF OBJECT_ID(N'[dbo].[QfData]', N'U') IS NOT NULL AND COL_LENGTH(N'[dbo].[QfData]', N'Dscore') IS NOT NULL
BEGIN
    DECLARE @dfQfData sysname;
    SELECT @dfQfData = dc.name
    FROM sys.default_constraints dc
    JOIN sys.columns c ON c.default_object_id = dc.object_id
    WHERE dc.parent_object_id = OBJECT_ID(N'[dbo].[QfData]') AND c.name = N'Dscore';
    IF @dfQfData IS NOT NULL
        EXEC(N'ALTER TABLE [dbo].[QfData] DROP CONSTRAINT [' + @dfQfData + N']');
    ALTER TABLE [dbo].[QfData] ADD DEFAULT -1 FOR [Dscore];
    UPDATE [dbo].[QfData] SET [Dscore] = -1 WHERE [Dscore] = 0;
END
GO

-- ----------------------------------------------------------------
-- 1.9.3.5  ← UpdateTable1935  xztexam 新增 exsource、xztqutestrec 新增 optstats
-- （xztexam / xztqutestrec 表由 examext 外部脚本创建，不在 learnsite.sql 中，加表存在性保护）
-- ----------------------------------------------------------------
IF OBJECT_ID(N'[dbo].[xztexam]', N'U') IS NOT NULL AND COL_LENGTH(N'[dbo].[xztexam]', N'exsource') IS NULL
    ALTER TABLE [dbo].[xztexam] ADD [exsource] INT NOT NULL DEFAULT 0;
GO
IF OBJECT_ID(N'[dbo].[xztqutestrec]', N'U') IS NOT NULL AND COL_LENGTH(N'[dbo].[xztqutestrec]', N'optstats') IS NULL
    ALTER TABLE [dbo].[xztqutestrec] ADD [optstats] NVARCHAR(MAX) NULL;
GO

-- ----------------------------------------------------------------
-- 1.9.3.6  ← UpdateTable1936  新增 examext 随机练习题级选择表 xztrandqu
-- （xztrandqu 属 examext 附加表；与 UpdateGrade 一致，仅当安装 examext（存在 xztunit）时创建）
-- ----------------------------------------------------------------
IF OBJECT_ID(N'[dbo].[xztunit]', N'U') IS NOT NULL AND OBJECT_ID(N'[dbo].[xztrandqu]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[xztrandqu] (
        [bankid] INT NOT NULL,
        [qid] BIGINT NOT NULL,
        CONSTRAINT [PK_xztrandqu] PRIMARY KEY CLUSTERED ([bankid] ASC, [qid] ASC)
    )
END
GO

-- ----------------------------------------------------------------
-- 1.9.3.7  ← UpdateTable1937  加宽 xztstscore.examdata 至 nvarchar(4000)
-- （xztstscore 表由 examext 外部脚本创建，不在 learnsite.sql 中，加表存在性保护）
-- ----------------------------------------------------------------
IF OBJECT_ID(N'[dbo].[xztstscore]', N'U') IS NOT NULL
   AND EXISTS (SELECT 1 FROM sys.columns c WHERE c.object_id = OBJECT_ID(N'[dbo].[xztstscore]') AND c.name = N'examdata' AND c.max_length > 0 AND c.max_length < 8000)
    ALTER TABLE [dbo].[xztstscore] ALTER COLUMN [examdata] NVARCHAR(4000) NOT NULL;
GO

-- ----------------------------------------------------------------
-- 1.9.3.8  ← UpdateTable1938  ExamQuestionBank 新增单元字段 Unit
-- ----------------------------------------------------------------
IF OBJECT_ID(N'[dbo].[ExamQuestionBank]', N'U') IS NOT NULL AND COL_LENGTH(N'[dbo].[ExamQuestionBank]', N'Unit') IS NULL
    ALTER TABLE [dbo].[ExamQuestionBank] ADD [Unit] NVARCHAR(100) NULL;
GO

-- ----------------------------------------------------------------
-- 1.9.4.1  ← UpdateTable1941  Room 新增教师推送栏目标记 Rlid、Rpushtime
-- ----------------------------------------------------------------
IF OBJECT_ID(N'[dbo].[Room]', N'U') IS NOT NULL AND COL_LENGTH(N'[dbo].[Room]', N'Rlid') IS NULL
    ALTER TABLE [dbo].[Room] ADD [Rlid] INT NOT NULL DEFAULT 0;
GO
IF OBJECT_ID(N'[dbo].[Room]', N'U') IS NOT NULL AND COL_LENGTH(N'[dbo].[Room]', N'Rpushtime') IS NULL
    ALTER TABLE [dbo].[Room] ADD [Rpushtime] DATETIME NULL;
GO

-- ----------------------------------------------------------------
-- 1.9.4.2  ← UpdateTable1942  Room 新增学生导航栏目位置标记 Rnavpos
-- ----------------------------------------------------------------
IF OBJECT_ID(N'[dbo].[Room]', N'U') IS NOT NULL AND COL_LENGTH(N'[dbo].[Room]', N'Rnavpos') IS NULL
    ALTER TABLE [dbo].[Room] ADD [Rnavpos] INT NOT NULL DEFAULT 0;
GO

-- ----------------------------------------------------------------
-- 1.9.4.3  ← UpdateTable1825  Quiz 表补齐题库关联与配置字段
-- （原先只在旧库升级 Oldupdate() 分支中以运行时代码加列，未并入建库脚本，全新安装会缺失）
-- ----------------------------------------------------------------
IF COL_LENGTH(N'[dbo].[Quiz]', N'BankId') IS NULL
    ALTER TABLE [dbo].[Quiz] ADD [BankId] INT;
GO
IF COL_LENGTH(N'[dbo].[Quiz]', N'Difficulty') IS NULL
    ALTER TABLE [dbo].[Quiz] ADD [Difficulty] INT DEFAULT 1;
GO
IF COL_LENGTH(N'[dbo].[Quiz]', N'Tags') IS NULL
    ALTER TABLE [dbo].[Quiz] ADD [Tags] NVARCHAR(500);
GO
IF COL_LENGTH(N'[dbo].[Quiz]', N'OptionsJson') IS NULL
    ALTER TABLE [dbo].[Quiz] ADD [OptionsJson] NVARCHAR(MAX);
GO
IF COL_LENGTH(N'[dbo].[Quiz]', N'QuestionConfig') IS NULL
    ALTER TABLE [dbo].[Quiz] ADD [QuestionConfig] NVARCHAR(MAX);
GO
IF COL_LENGTH(N'[dbo].[Quiz]', N'KnowledgePoint') IS NULL
    ALTER TABLE [dbo].[Quiz] ADD [KnowledgePoint] NVARCHAR(200);
GO
IF COL_LENGTH(N'[dbo].[Quiz]', N'UseCount') IS NULL
    ALTER TABLE [dbo].[Quiz] ADD [UseCount] INT DEFAULT 0;
GO

-- ----------------------------------------------------------------
-- 1.9.4.4  ← UpdateTable1826  QuizGrade 表补齐按题型计分开关字段
-- ----------------------------------------------------------------
IF COL_LENGTH(N'[dbo].[QuizGrade]', N'Qfill') IS NULL
    ALTER TABLE [dbo].[QuizGrade] ADD [Qfill] INT DEFAULT 1;
GO
IF COL_LENGTH(N'[dbo].[QuizGrade]', N'Qmatch') IS NULL
    ALTER TABLE [dbo].[QuizGrade] ADD [Qmatch] INT DEFAULT 1;
GO
IF COL_LENGTH(N'[dbo].[QuizGrade]', N'Qcategory') IS NULL
    ALTER TABLE [dbo].[QuizGrade] ADD [Qcategory] INT DEFAULT 1;
GO
IF COL_LENGTH(N'[dbo].[QuizGrade]', N'Qessay') IS NULL
    ALTER TABLE [dbo].[QuizGrade] ADD [Qessay] INT DEFAULT 1;
GO
IF COL_LENGTH(N'[dbo].[QuizGrade]', N'Qnpfield') IS NULL
    ALTER TABLE [dbo].[QuizGrade] ADD [Qnpfield] INT DEFAULT 0;
GO
IF COL_LENGTH(N'[dbo].[QuizGrade]', N'Qselectfield') IS NULL
    ALTER TABLE [dbo].[QuizGrade] ADD [Qselectfield] INT DEFAULT 0;
GO
IF COL_LENGTH(N'[dbo].[QuizGrade]', N'Qscorefield') IS NULL
    ALTER TABLE [dbo].[QuizGrade] ADD [Qscorefield] INT DEFAULT 0;
GO
IF COL_LENGTH(N'[dbo].[QuizGrade]', N'Qmatrixfield') IS NULL
    ALTER TABLE [dbo].[QuizGrade] ADD [Qmatrixfield] INT DEFAULT 0;
GO
IF COL_LENGTH(N'[dbo].[QuizGrade]', N'Qmultiblankfield') IS NULL
    ALTER TABLE [dbo].[QuizGrade] ADD [Qmultiblankfield] INT DEFAULT 1;
GO

-- ----------------------------------------------------------------
-- 1.9.4.5  ← UpdateTable1827  Result 表补齐 Ranswer 主观题作答字段
-- ----------------------------------------------------------------
IF COL_LENGTH(N'[dbo].[Result]', N'Ranswer') IS NULL
    ALTER TABLE [dbo].[Result] ADD [Ranswer] NVARCHAR(MAX);
GO

-- ----------------------------------------------------------------
-- 1.9.4.6  ← UpdateTable1828  Room 表补齐班级名称/校区/联网标记字段
-- ----------------------------------------------------------------
IF COL_LENGTH(N'[dbo].[Room]', N'ClassName') IS NULL
    ALTER TABLE [dbo].[Room] ADD [ClassName] NVARCHAR(100);
GO
IF COL_LENGTH(N'[dbo].[Room]', N'Campus') IS NULL
    ALTER TABLE [dbo].[Room] ADD [Campus] NVARCHAR(100) DEFAULT '';
GO
IF COL_LENGTH(N'[dbo].[Room]', N'Rinternet') IS NULL
    ALTER TABLE [dbo].[Room] ADD [Rinternet] BIT DEFAULT 0;
GO

-- ----------------------------------------------------------------
-- 1.9.4.7  ← UpdateTable1829  Signin 表补齐随堂提问字段 Qtitle/Qsession/Qonline
-- ----------------------------------------------------------------
IF COL_LENGTH(N'[dbo].[Signin]', N'Qtitle') IS NULL
    ALTER TABLE [dbo].[Signin] ADD [Qtitle] NVARCHAR(MAX);
GO
IF COL_LENGTH(N'[dbo].[Signin]', N'Qsession') IS NULL
    ALTER TABLE [dbo].[Signin] ADD [Qsession] NVARCHAR(50);
GO
IF COL_LENGTH(N'[dbo].[Signin]', N'Qonline') IS NULL
    ALTER TABLE [dbo].[Signin] ADD [Qonline] BIT DEFAULT 0;
GO

-- ----------------------------------------------------------------
-- 1.9.4.8  ← UpdateTable1831  Survey 表补齐学生出题与问卷题型开关字段
-- ----------------------------------------------------------------
IF COL_LENGTH(N'[dbo].[Survey]', N'YunXuXueShengChuTi') IS NULL
    ALTER TABLE [dbo].[Survey] ADD [YunXuXueShengChuTi] BIT DEFAULT 0;
GO
IF COL_LENGTH(N'[dbo].[Survey]', N'Qscorefield') IS NULL
    ALTER TABLE [dbo].[Survey] ADD [Qscorefield] INT DEFAULT 0;
GO
IF COL_LENGTH(N'[dbo].[Survey]', N'Qnpfield') IS NULL
    ALTER TABLE [dbo].[Survey] ADD [Qnpfield] INT DEFAULT 0;
GO
IF COL_LENGTH(N'[dbo].[Survey]', N'Qmatrixfield') IS NULL
    ALTER TABLE [dbo].[Survey] ADD [Qmatrixfield] INT DEFAULT 0;
GO
IF COL_LENGTH(N'[dbo].[Survey]', N'Qselectfield') IS NULL
    ALTER TABLE [dbo].[Survey] ADD [Qselectfield] INT DEFAULT 0;
GO

-- ----------------------------------------------------------------
-- 1.9.4.9  ← UpdateTable1832  SurveyFeedback 表补齐填空/错题/次数字段
-- ----------------------------------------------------------------
IF COL_LENGTH(N'[dbo].[SurveyFeedback]', N'FBlanks') IS NULL
    ALTER TABLE [dbo].[SurveyFeedback] ADD [FBlanks] NVARCHAR(MAX);
GO
IF COL_LENGTH(N'[dbo].[SurveyFeedback]', N'FError') IS NULL
    ALTER TABLE [dbo].[SurveyFeedback] ADD [FError] NVARCHAR(MAX);
GO
IF COL_LENGTH(N'[dbo].[SurveyFeedback]', N'FCiShu') IS NULL
    ALTER TABLE [dbo].[SurveyFeedback] ADD [FCiShu] INT DEFAULT 0;
GO

-- ----------------------------------------------------------------
-- 1.9.4.10 ← UpdateTable1833  SurveyItem 表补齐图片与排序字段
-- ----------------------------------------------------------------
IF COL_LENGTH(N'[dbo].[SurveyItem]', N'Image') IS NULL
    ALTER TABLE [dbo].[SurveyItem] ADD [Image] NVARCHAR(500);
GO
IF COL_LENGTH(N'[dbo].[SurveyItem]', N'SortOrder') IS NULL
    ALTER TABLE [dbo].[SurveyItem] ADD [SortOrder] INT DEFAULT 0;
GO

-- ----------------------------------------------------------------
-- 1.9.4.11 ← UpdateTableSurveyQuestionFields  SurveyQuestion 表补齐出题人/状态/配置/长度等字段
-- ----------------------------------------------------------------
IF COL_LENGTH(N'[dbo].[SurveyQuestion]', N'ChuTiRen') IS NULL
    ALTER TABLE [dbo].[SurveyQuestion] ADD [ChuTiRen] NVARCHAR(50);
GO
IF COL_LENGTH(N'[dbo].[SurveyQuestion]', N'ChuTiRenID') IS NULL
    ALTER TABLE [dbo].[SurveyQuestion] ADD [ChuTiRenID] NVARCHAR(50);
GO
IF COL_LENGTH(N'[dbo].[SurveyQuestion]', N'ZhuangTai') IS NULL
    ALTER TABLE [dbo].[SurveyQuestion] ADD [ZhuangTai] INT DEFAULT 1;
GO
IF COL_LENGTH(N'[dbo].[SurveyQuestion]', N'DianZan') IS NULL
    ALTER TABLE [dbo].[SurveyQuestion] ADD [DianZan] NVARCHAR(MAX);
GO
IF COL_LENGTH(N'[dbo].[SurveyQuestion]', N'CanKaoYe') IS NULL
    ALTER TABLE [dbo].[SurveyQuestion] ADD [CanKaoYe] NVARCHAR(MAX);
GO
IF COL_LENGTH(N'[dbo].[SurveyQuestion]', N'Qtype') IS NULL
    ALTER TABLE [dbo].[SurveyQuestion] ADD [Qtype] INT DEFAULT 0;
GO
IF COL_LENGTH(N'[dbo].[SurveyQuestion]', N'QuestionConfig') IS NULL
    ALTER TABLE [dbo].[SurveyQuestion] ADD [QuestionConfig] NVARCHAR(MAX);
GO
IF COL_LENGTH(N'[dbo].[SurveyQuestion]', N'MinLength') IS NULL
    ALTER TABLE [dbo].[SurveyQuestion] ADD [MinLength] INT;
GO
IF COL_LENGTH(N'[dbo].[SurveyQuestion]', N'MaxLength') IS NULL
    ALTER TABLE [dbo].[SurveyQuestion] ADD [MaxLength] INT;
GO
IF COL_LENGTH(N'[dbo].[SurveyQuestion]', N'Required') IS NULL
    ALTER TABLE [dbo].[SurveyQuestion] ADD [Required] BIT DEFAULT 1;
GO
IF COL_LENGTH(N'[dbo].[SurveyQuestion]', N'SortOrder') IS NULL
    ALTER TABLE [dbo].[SurveyQuestion] ADD [SortOrder] INT DEFAULT 0;
GO

-- ----------------------------------------------------------------
-- 1.9.4.12 ← UpdateTable1943  Teacher 新增评分权重设置字段 Hscoreweight
-- ----------------------------------------------------------------
IF OBJECT_ID(N'[dbo].[Teacher]', N'U') IS NOT NULL AND COL_LENGTH(N'[dbo].[Teacher]', N'Hscoreweight') IS NULL
    ALTER TABLE [dbo].[Teacher] ADD [Hscoreweight] NVARCHAR(500) NULL;
GO

-- ----------------------------------------------------------------
-- 1.9.4.13 ← UpdateTable1944  把 examext 附加表纳入统一迁移，全新安装自动补建
-- （原先这些表需手工执行 examext/帮助说明/Createxztdb.sql；此处逐表「不存在才建」，幂等）
-- ----------------------------------------------------------------
IF OBJECT_ID(N'[dbo].[xztunit]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[xztunit] (
        [unitid] [int] NOT NULL,
        [unitname] [nchar](20) NOT NULL,
        [isrand] [int] NOT NULL DEFAULT ((0)),
        [isfree] [int] NOT NULL DEFAULT ((0)),
        [memo] [nchar](200) NULL,
        CONSTRAINT [PK_xztunit] PRIMARY KEY CLUSTERED ([unitid] ASC)
    )
END
GO
IF OBJECT_ID(N'[dbo].[xztquesdb]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[xztquesdb] (
        [xztid] [int] IDENTITY(1,1) NOT NULL,
        [unitid] [int] NOT NULL,
        [xztques] [nchar](520) NOT NULL DEFAULT (N'题目数据待添加编辑'),
        [xztqa] [nchar](100) NOT NULL DEFAULT (N'选项数据待编辑'),
        [xztqb] [nchar](100) NOT NULL DEFAULT (N'选项数据待编辑'),
        [xztqc] [nchar](100) NOT NULL DEFAULT (N'选项数据待编辑'),
        [xztqd] [nchar](100) NOT NULL DEFAULT (N'选项数据待编辑'),
        [xztansw] [nchar](4) NOT NULL DEFAULT (N'A'),
        [isrand] [int] NOT NULL DEFAULT ((0)),
        [isdel] [int] NOT NULL DEFAULT ((0)),
        [xztmode] [int] NOT NULL DEFAULT ((1)),
        [xztlayer] [int] NOT NULL DEFAULT ((1)),
        [xztcreat] [int] NOT NULL DEFAULT ((0))
    )
END
GO
IF OBJECT_ID(N'[dbo].[xztimgdb]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[xztimgdb] (
        [imgid] [int] IDENTITY(1,1) NOT NULL,
        [imgfile] [nchar](30) NOT NULL,
        [imgdate] [smalldatetime] NULL,
        [imguper] [nchar](10) NULL
    )
END
GO
IF OBJECT_ID(N'[dbo].[xztexam]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[xztexam] (
        [examid] [int] IDENTITY(1,1) NOT NULL,
        [title] [nchar](30) NOT NULL DEFAULT (N'untitle'),
        [examdata] [nchar](808) NULL DEFAULT (N'0'),
        [exassign] [nchar](400) NULL DEFAULT ((0)),
        [exmaxtime] [int] NOT NULL DEFAULT ((0)),
        [exminpro] [int] NOT NULL DEFAULT ((50)),
        [exresub] [int] NOT NULL DEFAULT ((0)),
        [exunit] [int] NOT NULL DEFAULT ((0)),
        [exrange] [int] NOT NULL DEFAULT ((1)),
        [exsort] [int] NOT NULL DEFAULT ((1)),
        [exoption] [int] NOT NULL DEFAULT ((1)),
        [exsource] [int] NOT NULL DEFAULT ((0)),
        [isdel] [int] NOT NULL DEFAULT ((0)),
        [excreator] [int] NOT NULL DEFAULT ((1)),
        [exdate] [smalldatetime] NULL
    )
END
GO
IF OBJECT_ID(N'[dbo].[xztqutestrec]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[xztqutestrec] (
        [stid] [int] NOT NULL,
        [xztquid] [int] NOT NULL DEFAULT ((0)),
        [oks] [int] NOT NULL DEFAULT ((0)),
        [ers] [int] NOT NULL DEFAULT ((0)),
        [asels] [int] NOT NULL DEFAULT ((0)),
        [bsels] [int] NOT NULL DEFAULT ((0)),
        [csels] [int] NOT NULL DEFAULT ((0)),
        [dsels] [int] NOT NULL DEFAULT ((0)),
        [optstats] [nvarchar](max) NULL
    )
END
GO
IF OBJECT_ID(N'[dbo].[xztstscore]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[xztstscore] (
        [stid] [int] NOT NULL,
        [examid] [int] NOT NULL,
        [testdate] [smalldatetime] NULL,
        [testcj] [int] NOT NULL DEFAULT ((0)),
        [examdata] [nvarchar](4000) NOT NULL,
        [testbh] [int] NOT NULL DEFAULT ((1))
    )
END
GO
IF OBJECT_ID(N'[dbo].[xztsysset]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[xztsysset] (
        [syssetid] [int] IDENTITY(1,1) NOT NULL,
        [setname] [nchar](20) NOT NULL,
        [setdata] [nchar](40) NOT NULL DEFAULT (N'-'),
        CONSTRAINT [PK_xztsysset] PRIMARY KEY CLUSTERED ([setname] ASC)
    )
END
GO
IF OBJECT_ID(N'[dbo].[xztrandqu]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[xztrandqu] (
        [bankid] [int] NOT NULL,
        [qid] [bigint] NOT NULL,
        CONSTRAINT [PK_xztrandqu] PRIMARY KEY CLUSTERED ([bankid] ASC, [qid] ASC)
    )
END
GO

-- ----------------------------------------------------------------
-- 1.9.4.16 ← UpdateTable1947  Room 新增成员退组锁定标记 Rquitlock
-- 默认 1（锁定）：学生在「我的小组」不能自行退组；教师端分组页取消勾选即放行
-- ----------------------------------------------------------------
IF OBJECT_ID(N'[dbo].[Room]', N'U') IS NOT NULL AND COL_LENGTH(N'[dbo].[Room]', N'Rquitlock') IS NULL
    ALTER TABLE [dbo].[Room] ADD [Rquitlock] BIT NOT NULL DEFAULT 1;
GO

-- === 迁移补齐结束 ===
