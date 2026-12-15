/* ============================================================
   14 结构 · 活动计时（教师发起，全班学生显示倒计时）
   ------------------------------------------------------------
   · 一条记录代表一次活动计时，按 (Tgrade,Tclass) 取最新一条
   · Tstatus：0=已停止、1=运行中、2=已暂停
   · 运行中由 Tend 记录绝对结束时间，学生端据此本地计算剩余时间
   · 暂停时 Tend 置空，Tremain 记录暂停瞬间的剩余秒数
   · 脚本幂等，可重复执行。
   ============================================================ */

IF OBJECT_ID('ActivityTimer', 'U') IS NULL
BEGIN
    CREATE TABLE ActivityTimer(
        Tid        INT           IDENTITY(1,1) NOT NULL CONSTRAINT PK_ActivityTimer PRIMARY KEY,
        Thid       INT           NOT NULL,
        Tgrade     INT           NOT NULL,
        Tclass     INT           NOT NULL,
        Ttitle     NVARCHAR(50)  NULL,
        Tduration  INT           NOT NULL,
        Tstart     DATETIME      NOT NULL CONSTRAINT DF_ActivityTimer_Tstart DEFAULT(GETDATE()),
        Tend       DATETIME      NULL,
        Tremain    INT           NULL,
        Tstatus    TINYINT       NOT NULL CONSTRAINT DF_ActivityTimer_Tstatus DEFAULT(1),
        Tupdated   DATETIME      NOT NULL CONSTRAINT DF_ActivityTimer_Tupdated DEFAULT(GETDATE())
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_ActivityTimer_Class' AND object_id = OBJECT_ID('ActivityTimer'))
    CREATE INDEX IX_ActivityTimer_Class ON ActivityTimer(Tgrade, Tclass, Tid DESC);
GO
