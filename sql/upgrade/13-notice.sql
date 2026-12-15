/* ============================================================
   13 结构 · 学习通知（教师发布，学生查看）
   ------------------------------------------------------------
   · Notice       一条通知：教师、正文、发布时间、年级班级、撤回状态
   · NoticeTarget 通知的接收学生及已读状态（Tread=1 表示已读）
   · 撤回只写 Notice.Nrevoke=1/Nrevokedate，不改动 NoticeTarget.Tread，
     学生端所有查询统一过滤 Nrevoke=0。
   · 脚本幂等，可重复执行。
   ============================================================ */

IF OBJECT_ID('Notice', 'U') IS NULL
BEGIN
    CREATE TABLE Notice(
        Nid         INT              IDENTITY(1,1) NOT NULL CONSTRAINT PK_Notice PRIMARY KEY,
        Nhid        INT              NOT NULL,
        Ncontent    NVARCHAR(500)    NOT NULL,
        Ndate       DATETIME         NOT NULL CONSTRAINT DF_Notice_Ndate DEFAULT(GETDATE()),
        Ngrade      INT              NULL,
        Nclass      INT              NULL,
        Ntype       INT              NOT NULL CONSTRAINT DF_Notice_Ntype DEFAULT(0),
        Nrevoke     BIT              NOT NULL CONSTRAINT DF_Notice_Nrevoke DEFAULT(0),
        Nrevokedate DATETIME         NULL
    );
END
GO

IF OBJECT_ID('NoticeTarget', 'U') IS NULL
BEGIN
    CREATE TABLE NoticeTarget(
        Tid        INT           IDENTITY(1,1) NOT NULL CONSTRAINT PK_NoticeTarget PRIMARY KEY,
        Nid        INT           NOT NULL,
        Nsid       INT           NOT NULL,
        Snum       NVARCHAR(20)  NULL,
        Tread      BIT           NOT NULL CONSTRAINT DF_NoticeTarget_Tread DEFAULT(0),
        Treaddate  DATETIME      NULL
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_NoticeTarget_Nsid_Tread' AND object_id = OBJECT_ID('NoticeTarget'))
    CREATE INDEX IX_NoticeTarget_Nsid_Tread ON NoticeTarget(Nsid, Tread) INCLUDE(Nid);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Notice_Ndate' AND object_id = OBJECT_ID('Notice'))
    CREATE INDEX IX_Notice_Ndate ON Notice(Ndate DESC);
GO
