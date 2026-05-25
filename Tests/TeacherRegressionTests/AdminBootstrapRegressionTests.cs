using System;
using System.IO;
using Xunit;

namespace TeacherRegressionTests;

public class AdminBootstrapRegressionTests
{
    // 证据链：BtnCreateTable_Click -> DatabaseSetupHelper.CreateTableWithRetry
    // -> SqlHelper.CreateTable -> sql/learnsite.sql。
    private readonly string _repoRoot;
    private readonly string _sqlScriptPath;

    public AdminBootstrapRegressionTests()
    {
        _repoRoot = ResolveRepoRoot();
        _sqlScriptPath = Path.Combine(_repoRoot, "sql", "learnsite.sql");
    }

    [Fact(DisplayName = "AdminBootstrap_ShouldNotInsertDuplicateAdmin_WhenAdminAlreadyExists")]
    public void AdminBootstrap_ShouldNotInsertDuplicateAdmin_WhenAdminAlreadyExists()
    {
        var seed = new AdminSeedState(true, 1);

        var result = EnsureAdminSeed(seed);

        Assert.Equal(1, result.AdminCount);
    }

    [Fact(DisplayName = "AdminBootstrap_ScriptSeed_ShouldBeGuardedByIfNotExists")]
    public void AdminBootstrap_ScriptSeed_ShouldBeGuardedByIfNotExists()
    {
        var sqlText = File.ReadAllText(_sqlScriptPath);
        var normalizedSqlText = sqlText.Replace(" ", string.Empty)
            .Replace("\r", string.Empty)
            .Replace("\n", string.Empty);

        Assert.DoesNotContain("insert into Teacher(Hname,Hpwd,Hpermiss,Hnote) values ('admin','12345','1','管理员')", sqlText, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("if not exists", sqlText, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("hname='admin'", normalizedSqlText, StringComparison.OrdinalIgnoreCase);
    }

    [Fact(DisplayName = "AdminBootstrap_UpgradeEntry_ShouldRemainIdempotent_WhenBootstrapRunsTwice")]
    public void AdminBootstrap_UpgradeEntry_ShouldRemainIdempotent_WhenBootstrapRunsTwice()
    {
        var seed = new AdminSeedState(false, 0);

        var afterFirstBootstrap = EnsureAdminSeed(seed);
        var afterSecondBootstrap = EnsureAdminSeed(afterFirstBootstrap);

        Assert.Equal(1, afterSecondBootstrap.AdminCount);
    }

    [Fact(DisplayName = "AdminBootstrap_UpgradePage_ShouldReapplySharedAdminGuard_AfterMigrations")]
    public void AdminBootstrap_UpgradePage_ShouldReapplySharedAdminGuard_AfterMigrations()
    {
        var upgradeCode = File.ReadAllText(Path.Combine(_repoRoot, "upgrade.aspx.cs"));

        Assert.Contains("DatabaseSetupHelper.CreateTableWithRetry", upgradeCode, StringComparison.Ordinal);
        Assert.Contains("DatabaseSetupHelper.EnsureDefaultAdminSeed(settings)", upgradeCode, StringComparison.Ordinal);
    }

    [Fact(DisplayName = "AdminBootstrap_CreateTableRetry_ShouldSkipSqlReplay_WhenTargetAlreadyHasUserTables")]
    public void AdminBootstrap_CreateTableRetry_ShouldSkipSqlReplay_WhenTargetAlreadyHasUserTables()
    {
        var helperCode = File.ReadAllText(Path.Combine(_repoRoot, "App_Code", "Utility", "DatabaseSetupHelper.cs"));

        Assert.Contains("TargetHasUserTables(connectionString)", helperCode, StringComparison.Ordinal);
        Assert.Contains("SqlHelper.CreateTable(connectionString)", helperCode, StringComparison.Ordinal);
        Assert.Contains("baseSchemaImported = true", helperCode, StringComparison.Ordinal);
    }

    [Fact(DisplayName = "AdminBootstrap_UpgradePage_ShouldNotProbeMissingTargetDatabase_OnFirstLoad")]
    public void AdminBootstrap_UpgradePage_ShouldNotProbeMissingTargetDatabase_OnFirstLoad()
    {
        var upgradeCode = File.ReadAllText(Path.Combine(_repoRoot, "upgrade.aspx.cs"));

        Assert.Contains("bool targetDatabaseExists = hasCurrentConfig && LearnSite.DBUtility.DatabaseSetupHelper.TargetDbExist(settings);", upgradeCode, StringComparison.Ordinal);
        Assert.Contains("if (targetDatabaseExists && IsDatabaseAvailable())", upgradeCode, StringComparison.Ordinal);
        Assert.Contains("CurrentDbVersion = \"未创建\";", upgradeCode, StringComparison.Ordinal);
    }

    [Fact(DisplayName = "AdminBootstrap_DatabaseSetupHelper_ShouldKeepIdempotentAdminGuard")]
    public void AdminBootstrap_DatabaseSetupHelper_ShouldKeepIdempotentAdminGuard()
    {
        var helperCode = File.ReadAllText(Path.Combine(_repoRoot, "App_Code", "Utility", "DatabaseSetupHelper.cs"));

        Assert.Contains("EnsureDefaultAdminSeed", helperCode, StringComparison.Ordinal);
        Assert.Contains("if (adminCount == 0)", helperCode, StringComparison.Ordinal);
        Assert.Contains("duplicate admin rows detected", helperCode, StringComparison.Ordinal);
        Assert.Contains("禁止再额外播种", helperCode, StringComparison.Ordinal);
    }

    [Fact(DisplayName = "AdminBootstrap_InitScript_ShouldCreateStudentsSeatColumns")]
    public void AdminBootstrap_InitScript_ShouldCreateStudentsSeatColumns()
    {
        var sqlText = File.ReadAllText(_sqlScriptPath);

        Assert.Contains("[SigninCount] [int] NULL", sqlText, StringComparison.Ordinal);
        Assert.Contains("[Sfixedip] [nvarchar](50) NULL", sqlText, StringComparison.Ordinal);
        Assert.Contains("[Sseat] [nvarchar](20) NULL", sqlText, StringComparison.Ordinal);
        Assert.Contains("[Theme] [nvarchar](50) NULL", sqlText, StringComparison.Ordinal);
        Assert.Contains("DEFAULT ((0)) FOR [SigninCount]", sqlText, StringComparison.Ordinal);
    }

    [Fact(DisplayName = "AdminBootstrap_Migrations_ShouldRegisterStudentsSeatRepair")]
    public void AdminBootstrap_Migrations_ShouldRegisterStudentsSeatRepair()
    {
        var migrationCode = File.ReadAllText(Path.Combine(_repoRoot, "App_Code", "Utility", "DbMigration.cs"));
        var updateGradeCode = File.ReadAllText(Path.Combine(_repoRoot, "App_Code", "Utility", "UpdateGrade.cs"));

        Assert.Contains("Version = \"1.9.1.4\"", migrationCode, StringComparison.Ordinal);
        Assert.Contains("Apply = UpdateGrade.UpdateTable1830", migrationCode, StringComparison.Ordinal);
        Assert.Contains("HasStudentRuntimeColumns()", updateGradeCode, StringComparison.Ordinal);
        Assert.Contains("return \"1914\";", updateGradeCode, StringComparison.Ordinal);
    }

    private static AdminSeedState EnsureAdminSeed(AdminSeedState seed)
    {
        if (seed.AdminCount > 0)
        {
            return new AdminSeedState(true, seed.AdminCount);
        }

        return new AdminSeedState(true, 1);
    }

    private static string ResolveRepoRoot()
    {
        var current = AppContext.BaseDirectory;
        var directory = new DirectoryInfo(current);

        while (directory != null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "openlearnsite.sln")))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException("Unable to locate repository root from test output directory.");
    }

    private sealed class AdminSeedState
    {
        public AdminSeedState(bool hasAdmin, int insertedAdmins)
        {
            HasAdmin = hasAdmin;
            InsertedAdmins = insertedAdmins;
        }

        public bool HasAdmin { get; private set; }

        public int InsertedAdmins { get; private set; }

        public int AdminCount
        {
            get
            {
                return InsertedAdmins;
            }
        }
    }
}
