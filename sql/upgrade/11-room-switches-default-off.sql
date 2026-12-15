/* ============================================================
   11 数据 · 20 个上课页开关默认全部关闭（写入 Room 表）
   ------------------------------------------------------------
   背景：teacher/start.aspx 上的 20 个开关（编程控制 … 我的积分，
   加课前检查/游戏/小组讨论/AI助手/学生面板/打字宝典/学习汇总/荣誉榜）
   统一以 Room 表为准，默认状态一律为「关闭」。

   本脚本做两件事：
   1) 把列为 NULL 的 8 个「全局类」开关补成 0（原先 NULL 会回落
      website.xml，本机里有几项是 true，等于默认开启）；
   2) 把 5 个「出厂默认为开」的列改成默认关，并把历史默认值 1 归零：
      Rgauge（作品互评）、Rpwdsee（班级密码）、Rstuask（问题提问）、
      Rpointgame（游戏中心）、Rpointmine（我的积分）；
      其余按班级开关本来默认就是 0，保留教师已设置的值不动。
   最后统一把上述 13 列的列默认约束设为 0，保证新建班级行也是关闭。
   幂等：可重复执行。
   ============================================================ */

-- 1) 8 个「全局类」开关：NULL → 0
UPDATE Room SET Rpreclasscheck = 0 WHERE Rpreclasscheck IS NULL;
UPDATE Room SET Rgames = 0 WHERE Rgames IS NULL;
UPDATE Room SET Rgroupchat = 0 WHERE Rgroupchat IS NULL;
UPDATE Room SET Raichat = 0 WHERE Raichat IS NULL;
UPDATE Room SET Rstudentpanel = 0 WHERE Rstudentpanel IS NULL;
UPDATE Room SET Rtyping = 0 WHERE Rtyping IS NULL;
UPDATE Room SET Rsummary = 0 WHERE Rsummary IS NULL;
UPDATE Room SET Rhonors = 0 WHERE Rhonors IS NULL;
GO

-- 2) 原「默认为开」的 5 列：历史默认值 1 归零（这些值来自列默认，不是教师逐班开启的）
UPDATE Room SET Rgauge = 0, Rpwdsee = 0, Rstuask = 0, Rpointgame = 0, Rpointmine = 0;
GO

-- 3) 13 个受本脚本管理的列：默认约束统一改成 0（先删旧约束，名字可能是自动生成的）
DECLARE @cols TABLE (name sysname);
INSERT INTO @cols(name) VALUES
    ('Rgauge'), ('Rpwdsee'), ('Rstuask'), ('Rpointgame'), ('Rpointmine'),
    ('Rpreclasscheck'), ('Rgames'), ('Rgroupchat'), ('Raichat'),
    ('Rstudentpanel'), ('Rtyping'), ('Rsummary'), ('Rhonors');

DECLARE @col sysname, @df sysname, @sql nvarchar(400);
DECLARE cur CURSOR FOR SELECT name FROM @cols;
OPEN cur;
FETCH NEXT FROM cur INTO @col;
WHILE @@FETCH_STATUS = 0
BEGIN
    SET @df = NULL;
    SELECT @df = d.name
      FROM sys.default_constraints d
      JOIN sys.columns c ON d.parent_object_id = c.object_id AND d.parent_column_id = c.column_id
     WHERE d.parent_object_id = OBJECT_ID('Room') AND c.name = @col;

    IF @df IS NOT NULL
    BEGIN
        SET @sql = 'ALTER TABLE Room DROP CONSTRAINT [' + @df + ']';
        EXEC(@sql);
    END

    SET @sql = 'ALTER TABLE Room ADD CONSTRAINT [DF_Room_' + @col + '] DEFAULT(0) FOR [' + @col + ']';
    EXEC(@sql);

    FETCH NEXT FROM cur INTO @col;
END
CLOSE cur;
DEALLOCATE cur;
GO
