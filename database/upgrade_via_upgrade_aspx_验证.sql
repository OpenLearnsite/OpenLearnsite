-- ============================================================
-- AI 三张表 —— 「走 /upgrade.aspx 代码迁移」方案
--
-- 【方案说明】
-- 主程序不手工建表，而是由站点运行 /upgrade.aspx 时，
-- 逐项执行 App_Code/Utility/DbMigration.cs 里注册的迁移：
--
--   Version   1.9.2.1  → CourseKB    建表   （Apply: UpdateGrade.UpdateTable1921）
--   Version   1.9.2.2  → AIChatLog + AIChatGuard 建表（Apply: UpdateGrade.UpdateTable1922）
--
--   （1.9.2.0/UpdateTable1920 已被 gitee 新版 SurveyPaper/SurveyResponse 占用，本批顺延）
--
-- 使用步骤：
--   1) 部署改动的源代码（含 DbMigration.cs / UpdateGrade.cs 及 BLL/DAL/Model）。
--   2) 浏览器访问站点根路径的升级页：http://站点/upgrade.aspx
--      —— 系统会自动顺序执行缺失的迁移，三张表随之创建，无需人工写 SQL。
--   3) 若需在其它环境用同一套代码迁移，只要该环境能连接到目标库、连接串
--      指向 learnsite2.0，同样访问一次 /upgrade.aspx 即可。
--
-- 【本脚本作用】仅用于【迁移之后】在校验库中确认三张表是否已正确创建，
--     不负责建表（建表交给 code 迁移）。单条 SELECT 即可看出结果。
-- ============================================================

USE [learnsite2.0];
GO

PRINT N'===== AI 表迁移校验（走 /upgrade.aspx 后执行） =====';

-- 1) 三张表是否已存在
PRINT N'--- 表是否存在 ---';
SELECT name AS TableName,
       CASE WHEN OBJECT_ID('dbo.' + name, N'U') IS NULL THEN N'×未创建'
            ELSE N'√已创建' END AS Created
FROM (VALUES ('CourseKB'), ('AIChatLog'), ('AIChatGuard')) AS t(name);

-- 2) 每个表的行数概览（便于确认是否有数据写入）
PRINT N'--- 各行数概览 ---';
SELECT 'CourseKB'  AS TableName, COUNT_BIG(*) AS RowCount FROM dbo.CourseKB
UNION ALL
SELECT 'AIChatLog' , COUNT_BIG(*) FROM dbo.AIChatLog
UNION ALL
SELECT 'AIChatGuard', COUNT_BIG(*) FROM dbo.AIChatGuard;

-- 3) 关键约束/索引是否就位（唯一索引用于核心业务约定）
PRINT N'--- 关键唯一约束/索引 ---';
SELECT OBJECT_NAME(i.object_id) AS TableName,
       i.name AS IndexName,
       i.is_unique AS IsUnique
FROM sys.indexes i
WHERE i.object_id IN (OBJECT_ID('CourseKB'), OBJECT_ID('AIChatLog'), OBJECT_ID('AIChatGuard'))
  AND (i.name IN ('UQ_AIChatLog_SidDate', 'UQ_AIChatGuard_Sid', 'IX_CourseKB_Cid') OR i.is_primary_key = 1)
ORDER BY TableName, IndexName;
GO