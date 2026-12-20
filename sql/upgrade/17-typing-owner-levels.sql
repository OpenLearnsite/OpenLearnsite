/* ============================================================
   17 打字设置按教师个人生效 + 自定义课程记录创建教师
   ------------------------------------------------------------
   · TypeGradeLevel 增加 TgHid，主键改为 (TgHid, TgGrade)
   · 原按年级的全局配置复制给当前任教该年级的教师（旧行 TgHid=0 清理）
   · Typer 增加 Towner、Chinese 增加 Nowner（创建教师 Hid；历史数据默认 0）
   · 全部判断可重复执行
   ============================================================ */

IF COL_LENGTH('TypeGradeLevel', 'TgHid') IS NULL
    ALTER TABLE TypeGradeLevel ADD TgHid int NOT NULL CONSTRAINT DF_TypeGradeLevel_TgHid DEFAULT(0);
GO

-- 旧主键只有 TgGrade：先改为 (TgHid, TgGrade)，才能为同一 grade 存多位教师的配置
DECLARE @pkName sysname;
DECLARE @dropSql nvarchar(400);
DECLARE @isOldPk bit;
SET @isOldPk = 0;

IF EXISTS (
    SELECT 1
    FROM sys.key_constraints kc
    INNER JOIN sys.index_columns ic
        ON kc.parent_object_id = ic.object_id AND kc.unique_index_id = ic.index_id
    WHERE kc.parent_object_id = OBJECT_ID(N'dbo.TypeGradeLevel')
      AND kc.type = 'PK'
    GROUP BY kc.name
    HAVING COUNT(*) = 1
)
    SET @isOldPk = 1;

IF @isOldPk = 1
BEGIN
    SELECT @pkName = kc.name
    FROM sys.key_constraints kc
    WHERE kc.parent_object_id = OBJECT_ID(N'dbo.TypeGradeLevel')
      AND kc.type = 'PK';
    IF @pkName IS NOT NULL
    BEGIN
        SET @dropSql = N'ALTER TABLE dbo.TypeGradeLevel DROP CONSTRAINT ' + QUOTENAME(@pkName);
        EXEC(@dropSql);
    END;
END;

IF NOT EXISTS (
    SELECT 1 FROM sys.key_constraints
    WHERE parent_object_id = OBJECT_ID(N'dbo.TypeGradeLevel') AND type = 'PK'
)
BEGIN
    ALTER TABLE dbo.TypeGradeLevel ADD CONSTRAINT PK_TypeGradeLevel PRIMARY KEY CLUSTERED (TgHid ASC, TgGrade ASC);
END;
GO

-- 把原有全局配置迁移给当前任教该年级的教师，尽量保留既有设置
IF EXISTS (SELECT 1 FROM TypeGradeLevel WHERE TgHid = 0)
BEGIN
    INSERT INTO TypeGradeLevel(TgHid, TgGrade, TgLevels, TgUpdated)
    SELECT DISTINCT R.Rhid, G.TgGrade, G.TgLevels, G.TgUpdated
    FROM TypeGradeLevel G
    INNER JOIN Room R ON R.Rgrade = G.TgGrade
    WHERE G.TgHid = 0
      AND R.Rhid IS NOT NULL
      AND R.Rhid > 0
      AND NOT EXISTS (
          SELECT 1 FROM TypeGradeLevel X
          WHERE X.TgHid = R.Rhid AND X.TgGrade = G.TgGrade
      );

    DELETE FROM TypeGradeLevel WHERE TgHid = 0;
END;
GO

IF COL_LENGTH('Typer', 'Towner') IS NULL
    ALTER TABLE Typer ADD Towner int NOT NULL CONSTRAINT DF_Typer_Towner DEFAULT(0);

IF COL_LENGTH('Chinese', 'Nowner') IS NULL
    ALTER TABLE Chinese ADD Nowner int NOT NULL CONSTRAINT DF_Chinese_Nowner DEFAULT(0);
GO
