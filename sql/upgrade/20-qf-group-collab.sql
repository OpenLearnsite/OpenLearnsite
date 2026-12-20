/* ============================================================
   20 数据收集网页「小组协作」：
   · QfTask.Qcollab：收集表开关（0=个人填写，1=同组学生共同编辑/共享一份提交）
   · QfGroupDraft：按 收集表 + 年级 + 班级 + 小组 保存共享实时字段与最近一次共享提交
   · 所有语句带存在性判断，可重复执行
   ============================================================ */

IF COL_LENGTH('QfTask','Qcollab') IS NULL
BEGIN
    ALTER TABLE QfTask ADD Qcollab bit NOT NULL CONSTRAINT DF_QfTask_Qcollab DEFAULT(0);
END
GO

IF OBJECT_ID(N'[dbo].[QfGroupDraft]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[QfGroupDraft](
        [Qid] [int] NOT NULL,
        [Qgrade] [int] NOT NULL,
        [Qclass] [int] NOT NULL,
        [Qgroup] [int] NOT NULL,
        [Qfields] [nvarchar](max) NULL,
        [Qdata] [nvarchar](max) NULL,
        [Qversion] [int] NOT NULL CONSTRAINT [DF_QfGroupDraft_Qversion] DEFAULT(0),
        [Qsubmitted] [bit] NOT NULL CONSTRAINT [DF_QfGroupDraft_Qsubmitted] DEFAULT(0),
        [QsubmittedAt] [datetime] NULL,
        [Qsid] [int] NULL,
        [Qsnum] [nvarchar](50) NULL,
        [Qsname] [nvarchar](50) NULL,
        [Qupdated] [datetime] NULL,
        CONSTRAINT [PK_QfGroupDraft] PRIMARY KEY CLUSTERED ([Qid] ASC, [Qgrade] ASC, [Qclass] ASC, [Qgroup] ASC)
    )
END
GO
