/* ============================================================
   21 数据收集网页小组协作：增加「允许他人编辑」开关与添加内容归属
   · QfTask.Qallowedit：小组协作时是否允许他人编辑/删除自己添加的内容（默认 0=不允许）
   · QfGroupDraft.Qowners：记录动态添加字段的创建者（JSON）
   · 所有语句带存在性判断，可重复执行
   ============================================================ */

IF COL_LENGTH('QfTask','Qallowedit') IS NULL
BEGIN
    ALTER TABLE QfTask ADD Qallowedit bit NOT NULL CONSTRAINT DF_QfTask_Qallowedit DEFAULT(0);
END
GO

IF COL_LENGTH('QfGroupDraft','Qowners') IS NULL
BEGIN
    ALTER TABLE QfGroupDraft ADD Qowners nvarchar(max) NULL;
END
GO
