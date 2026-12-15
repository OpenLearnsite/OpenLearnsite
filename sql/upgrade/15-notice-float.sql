/* ============================================================
   15 结构 · 学习通知悬浮显示（标题 / 悬浮开关 / 悬浮位置 / 停止）
   ------------------------------------------------------------
   · Ntitle 通知标题（选填，最多 100 字）
   · Nfloat 是否悬浮学生页面（1=悬浮，学生端显示顶部/底部中间的横幅）
   · Nfpos  悬浮位置：top=顶部中间、bottom=底部中间（默认 bottom）
   · Nstop  教师点击「停止悬浮」后置 1，学生端横幅消失
   · 脚本幂等，可重复执行。
   ============================================================ */

IF COL_LENGTH('Notice', 'Ntitle') IS NULL
    ALTER TABLE Notice ADD Ntitle NVARCHAR(100) NULL;
GO

IF COL_LENGTH('Notice', 'Nfloat') IS NULL
    ALTER TABLE Notice ADD Nfloat BIT NOT NULL CONSTRAINT DF_Notice_Nfloat DEFAULT(0);
GO

IF COL_LENGTH('Notice', 'Nfpos') IS NULL
    ALTER TABLE Notice ADD Nfpos NVARCHAR(10) NULL;
GO

IF COL_LENGTH('Notice', 'Nstop') IS NULL
    ALTER TABLE Notice ADD Nstop BIT NOT NULL CONSTRAINT DF_Notice_Nstop DEFAULT(0);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Notice_Float' AND object_id = OBJECT_ID('Notice'))
    CREATE INDEX IX_Notice_Float ON Notice(Ngrade, Nclass, Nfloat, Nstop, Nid DESC);
GO
