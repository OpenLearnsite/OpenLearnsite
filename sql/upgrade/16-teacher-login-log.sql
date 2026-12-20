/* ============================================================
   16 结构 · 教师账号登录日志
   ------------------------------------------------------------
   · TeacherLoginLog 记录教师/管理员每次登录的时间、IP、结果与设备信息，
     退出登录时回填退出时间与在线时长。
   · 仅追加写入，不保存密码、Cookie 或 Session 令牌；脚本幂等，可重复执行。
   ============================================================ */

IF OBJECT_ID('TeacherLoginLog', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TeacherLoginLog](
        [LogId]           BIGINT         IDENTITY(1,1) NOT NULL CONSTRAINT PK_TeacherLoginLog PRIMARY KEY,
        [Hid]             INT            NOT NULL CONSTRAINT DF_TeacherLoginLog_Hid DEFAULT(0),
        [Hname]           NVARCHAR(50)   NOT NULL CONSTRAINT DF_TeacherLoginLog_Hname DEFAULT(''),
        [LoginTime]       DATETIME       NOT NULL CONSTRAINT DF_TeacherLoginLog_LoginTime DEFAULT(GETDATE()),
        [LoginIp]         VARCHAR(45)    NULL,
        [LoginResult]     BIT            NOT NULL CONSTRAINT DF_TeacherLoginLog_LoginResult DEFAULT(1),
        [FailReason]      NVARCHAR(100)  NULL,
        [UserAgent]       NVARCHAR(500)  NULL,
        [Browser]         NVARCHAR(50)   NULL,
        [OsName]          NVARCHAR(50)   NULL,
        [DeviceType]      NVARCHAR(20)   NULL,
        [LogoutTime]      DATETIME       NULL,
        [DurationSeconds] INT            NULL
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_TeacherLoginLog_Hid_LoginTime' AND object_id = OBJECT_ID('TeacherLoginLog'))
    CREATE INDEX IX_TeacherLoginLog_Hid_LoginTime ON TeacherLoginLog(Hid, LoginTime DESC, LogId DESC);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_TeacherLoginLog_LoginTime' AND object_id = OBJECT_ID('TeacherLoginLog'))
    CREATE INDEX IX_TeacherLoginLog_LoginTime ON TeacherLoginLog(LoginTime DESC);
GO
