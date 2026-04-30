/****** Object:  Table [dbo].[BackupLogs]    Script Date: 2026/04/30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[BackupLogs]') AND type in (N'U'))
BEGIN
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
END
GO
