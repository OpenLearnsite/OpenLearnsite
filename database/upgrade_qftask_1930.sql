-- ============================================================
-- 数据收集表 QfTask / 收集数据表 QfData 建表脚本
-- 目标库：learnsite2.0（与新旧版工程共用）
-- 说明：本表由 App_Code/Utility/DbMigration.cs 迁移项 1.9.3.0
--        调用 UpdateGrade.UpdateTable1930 自动创建。
--        版本占用情况：1.9.2.0 SurveyPaper、1.9.2.1 CourseKB、
--        1.9.2.2 AIChatLog+AIChatGuard；
--        本批最初用 1.9.2.3，因该号在目标库已被占/被“补齐”标成已应用
--        而被静默跳过，故改号为 1.9.3.0（明显高于 1.9.2.x 段）。
--        若手动执行本脚本，幂等，可安全重复运行。
-- 用途：老师建“收集表”拿一个自增 qid → 交给 AI 生成的 H5 收集页
--        （/student/qf.aspx?qid=5）→ 学生提交入库 → 老师用
--        /teacher/qfdash.aspx?qid=5 看汇总大屏。
--        同一 qid 同一学生重复提交为“修改”，靠 UQ_QfData_QidDsid 保证不新增。
-- ============================================================
USE [learnsite2.0];
GO

IF OBJECT_ID(N'dbo.QfTask', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[QfTask] (
        [Qid]      INT IDENTITY(1,1) PRIMARY KEY,
        [Qtitle]   NVARCHAR(200) NOT NULL DEFAULT '',
        [Qcid]     INT           NOT NULL DEFAULT 0,   -- 绑定学案（0=独立使用，不挂学案）
        [Qschema]  NVARCHAR(MAX) NULL,                 -- 字段声明文本，每行“键|显示名”；空=按提交数据自动推断
        [Qowner]   INT           NOT NULL DEFAULT 0,   -- 创建老师 Hid（越权校验用）
        [Qpublish] INT           NOT NULL DEFAULT 0,   -- 0=开放收集 1=停止收集
        [Qdate]    DATETIME      NOT NULL DEFAULT GETDATE()
    );

    -- 常用查询：按学案列出收集表（teacher/courseedit.aspx 与 qfmanage.aspx?cid=）
    CREATE NONCLUSTERED INDEX [IX_QfTask_Qcid] ON [dbo].[QfTask]([Qcid]);
END
GO

IF OBJECT_ID(N'dbo.QfData', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[QfData] (
        [Did]    INT IDENTITY(1,1) PRIMARY KEY,
        [Qid]    INT           NOT NULL DEFAULT 0,
        [Dsid]   INT           NOT NULL DEFAULT 0,     -- 学生 Sid（身份只取 cookie，不信前端传值）
        [Dsnum]  NVARCHAR(50)  NOT NULL DEFAULT '',
        [Dsname] NVARCHAR(50)  NOT NULL DEFAULT '',
        [Dgrade] INT           NOT NULL DEFAULT 0,
        [Dclass] INT           NOT NULL DEFAULT 0,
        [Dgroup] INT           NOT NULL DEFAULT 0,     -- 小组
        [Ddata]  NVARCHAR(MAX) NULL,                   -- 学生整包 JSON
        [Dtime]  DATETIME      NOT NULL DEFAULT GETDATE(),
        [Dip]    NVARCHAR(50)  NOT NULL DEFAULT '',

        -- “重复提交=修改”的唯一键：Dal/QfData.Upsert 先 UPDATE 后 INSERT
        CONSTRAINT [UQ_QfData_QidDsid] UNIQUE([Qid],[Dsid])
    );

    -- 常用查询：按收集表列出全部提交（大屏与导出）
    CREATE NONCLUSTERED INDEX [IX_QfData_Qid] ON [dbo].[QfData]([Qid]);
END
GO