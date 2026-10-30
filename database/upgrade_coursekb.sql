-- ============================================================
-- 学案-知识库绑定表 CourseKB 建表脚本
-- 目标库：learnsite2.0（10.199.16.252，新旧版工程共用）
-- 说明：本表由 App_Code/Utility/DbMigration.cs 迁移项 1.9.2.1
--        调用 UpdateGrade.UpdateTable1921 自动创建。
--        （1.9.2.0/UpdateTable1920 已被 gitee 新版 SurveyPaper 占用，故顺延）
--        若手动执行本脚本，幂等，可安全重复运行。
-- 用途：AI 对话（student/aichat.ashx）按当前学案 cid 查询绑定，
--        将对应教材知识库 md 注入 system 提示词，使 AI 回答贴合教材。
-- ============================================================
USE [learnsite2.0];
GO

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