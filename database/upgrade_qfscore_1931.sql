-- ============================================================
-- 数据收集表（qf）计入课堂评价 —— 补列脚本
-- 目标库：learnsite2.0（与新旧版工程共用）
-- 说明：本批字段由 App_Code/Utility/DbMigration.cs 迁移项 1.9.3.1
--        调用 UpdateGrade.UpdateTable1931 自动补齐。
--        版本占用：1.9.3.0 = QfTask/QfData 建表；1.9.3.1 = 本批（必须高于 1.9.2.x 段）。
--        若手动执行本脚本，幂等，可安全重复运行。
--
-- 加的四列：
--   QfTask.Qaswork  这张表算不算「本学案的一件作品」
--                   默认 0 = 不算 ⇒ 升级后所有既有行为零变化（开关由老师在收集表管理页勾）
--   QfTask.Qfull    这张表的标准满分（老师填）
--                   支架（H5）提交的 JSON 里通常只有得分、没有满分：
--                   实测 qid=7/8 的 score 对象只有 total（得分），act4 连 total 都没有
--                   （它由 讨论 + sortB + sortC 拼成）⇒ 满分只能由老师提供
--   QfData.Dscore   该生本次得分（如 7）。NULL = 没上报 / 支架没判分 ⇒ 该件按 0% 计
--   QfData.Dfull    该生本次满分快照（如 18）
--                   每人存一份，而不是只在 QfTask 存一个
--                   ⇒ 老师日后修改满分**不会追改历史成绩**
--
-- 历史得分回填：
--   由 C# 侧的 UpdateGrade.BackfillQfScore() 完成（遍历 QfData、用 Newtonsoft 解析
--   Ddata 里的 score.total）。之所以不写在这个脚本里，是因为 JSON_VALUE 需要
--   SQL Server 2016+，而本库版本不确定；C# 解析在任意版本上都可用。
-- ============================================================
USE [learnsite2.0];
GO

-- ── QfTask ──
IF COL_LENGTH('dbo.QfTask', 'Qaswork') IS NULL
    ALTER TABLE [dbo].[QfTask] ADD [Qaswork] BIT NOT NULL CONSTRAINT [DF_QfTask_Qaswork] DEFAULT(0);
GO
IF COL_LENGTH('dbo.QfTask', 'Qfull') IS NULL
    ALTER TABLE [dbo].[QfTask] ADD [Qfull] INT NOT NULL CONSTRAINT [DF_QfTask_Qfull] DEFAULT(0);
GO

-- ── QfData ──
IF COL_LENGTH('dbo.QfData', 'Dscore') IS NULL
    ALTER TABLE [dbo].[QfData] ADD [Dscore] INT NULL;
GO
IF COL_LENGTH('dbo.QfData', 'Dfull') IS NULL
    ALTER TABLE [dbo].[QfData] ADD [Dfull] INT NOT NULL CONSTRAINT [DF_QfData_Dfull] DEFAULT(0);
GO

-- ── 可选：用 SQL 回填历史得分（仅 SQL Server 2016+ 可用；C# 迁移已自动做过一次） ──
-- UPDATE [dbo].[QfData]
--    SET [Dscore] = TRY_CAST(JSON_VALUE([Ddata], '$.score.total') AS INT)
--  WHERE [Dscore] IS NULL
--    AND JSON_VALUE([Ddata], '$.score.total') IS NOT NULL;
-- GO

-- ── 核对（执行后应当看到 4 行） ──
-- SELECT t.name AS 表名, c.name AS 列名, ty.name AS 类型, c.is_nullable AS 可空
--   FROM sys.columns c
--   JOIN sys.tables  t  ON t.object_id = c.object_id
--   JOIN sys.types   ty ON ty.user_type_id = c.user_type_id
--  WHERE (t.name = 'QfTask' AND c.name IN ('Qaswork','Qfull'))
--     OR (t.name = 'QfData' AND c.name IN ('Dscore','Dfull'));
