-- ============================================================
-- AI 功能三张表合并建表脚本（可迁移用于其他环境手工建库）
-- 生成日期：2026-09-06
--
-- 涉及表：
--   1. CourseKB    —— 学案-知识库绑定（AI 知识库功能）
--   2. AIChatLog   —— 学生 AI 对话记录（按学生+天一天一条）
--   3. AIChatGuard —— 学生 AI 对话管控状态（按学生一条）
--
-- 说明：
--   · 生产/测试库默认由站点访问 /upgrade.aspx 时通过代码迁移自动创建：
--       CourseKB        → DbMigration 1.9.2.1 / UpdateGrade.UpdateTable1921
--       AIChatLog+Guard → DbMigration 1.9.2.2 / UpdateGrade.UpdateTable1922
--   · 注意：gitee 新版已占用 1.9.2.0（SurveyPaper/SurveyResponse = UpdateTable1920），
--     故本批迁移号顺延为 1.9.2.1 / 1.9.2.2。若上游又有新增，请重新核对号段后再注册。
--   · 若需在其它数据库手工建表，可执行本脚本（幂等，可安全重复运行）。
--   · 库名请按实际修改下方 USE 语句。
-- ============================================================

USE [learnsite2.0];
GO

-- ------------------------------------------------------------
-- 表 1：CourseKB —— 学案-知识库绑定
-- ------------------------------------------------------------
IF OBJECT_ID(N'dbo.CourseKB', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[CourseKB] (
        [Id]         INT IDENTITY(1,1) PRIMARY KEY,
        [Cid]        INT             NOT NULL DEFAULT 0,
        [KbPath]     NVARCHAR(255)   NOT NULL DEFAULT N'',
        [CreateTime] DATETIME        NOT NULL DEFAULT GETDATE()
    );

    -- 常用查询：按学案定位绑定记录
    CREATE NONCLUSTERED INDEX [IX_CourseKB_Cid] ON [dbo].[CourseKB]([Cid]);
END
GO

-- ------------------------------------------------------------
-- 表 2：AIChatLog —— 学生 AI 对话记录
--     UQ_AIChatLog_SidDate：同一天同一学生仅一条，支持追加
-- ------------------------------------------------------------
IF OBJECT_ID(N'dbo.AIChatLog', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AIChatLog] (
        [Id]         INT IDENTITY(1,1) PRIMARY KEY,
        [Sid]        INT             NOT NULL DEFAULT 0,
        [Snum]       NVARCHAR(50)    NOT NULL DEFAULT '',
        [Sname]      NVARCHAR(50)    NOT NULL DEFAULT '',
        [Sgrade]     INT             NOT NULL DEFAULT 0,
        [Sclass]     INT             NOT NULL DEFAULT 0,
        [Cid]        INT             NOT NULL DEFAULT 0,
        [LogDate]    DATETIME        NOT NULL DEFAULT GETDATE(),
        [Content]    NVARCHAR(MAX)   NOT NULL DEFAULT '',
        [MsgCount]   INT             NOT NULL DEFAULT 0,
        [RiskScore]  INT             NOT NULL DEFAULT 0,
        [RiskEvents] NVARCHAR(MAX)   NOT NULL DEFAULT '',
        [CreateTime] DATETIME        NOT NULL DEFAULT GETDATE(),
        [UpdateTime] DATETIME        NOT NULL DEFAULT GETDATE(),
        CONSTRAINT [UQ_AIChatLog_SidDate] UNIQUE([Sid],[LogDate])
    );
END
GO

-- ------------------------------------------------------------
-- 表 3：AIChatGuard —— 学生 AI 对话管控状态（按学生一条）
--  Status：0=正常 1=已提醒 2=已断开
-- ------------------------------------------------------------
IF OBJECT_ID(N'dbo.AIChatGuard', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AIChatGuard] (
        [Id]              INT IDENTITY(1,1) PRIMARY KEY,
        [Sid]             INT             NOT NULL DEFAULT 0,
        [Snum]            NVARCHAR(50)    NOT NULL DEFAULT '',
        [Sname]           NVARCHAR(50)    NOT NULL DEFAULT '',
        [Sgrade]          INT             NOT NULL DEFAULT 0,
        [Sclass]          INT             NOT NULL DEFAULT 0,
        [Status]          INT             NOT NULL DEFAULT 0,
        [WarnedAt]        DATETIME        NULL,
        [BlockedAt]       DATETIME        NULL,
        [AutoRecoverAt]   DATETIME        NULL,
        [ManualBlock]     INT             NOT NULL DEFAULT 0,
        [Reason]          NVARCHAR(400)   NOT NULL DEFAULT '',
        [FloodCount]      INT             NOT NULL DEFAULT 0,
        [FloodWindowStart] DATETIME       NULL,
        [UpdateTime]      DATETIME        NOT NULL DEFAULT GETDATE(),
        CONSTRAINT [UQ_AIChatGuard_Sid] UNIQUE([Sid])
    );
END
GO