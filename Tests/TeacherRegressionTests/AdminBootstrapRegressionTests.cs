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
        var seed = new AdminSeedContract(true, 1);

        var result = SimulateCurrentBootstrap(seed);

        Assert.Equal(1, result.AdminCount);
    }

    [Fact(DisplayName = "AdminBootstrap_ScriptSeed_ShouldBeGuardedByIfNotExists")]
    public void AdminBootstrap_ScriptSeed_ShouldBeGuardedByIfNotExists()
    {
        var sqlText = File.ReadAllText(_sqlScriptPath);

        Assert.DoesNotContain("insert into Teacher(Hname,Hpwd,Hpermiss,Hnote) values ('admin','12345','1','管理员')", sqlText, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("if not exists", sqlText, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("hname='admin'", sqlText.Replace(" ", string.Empty), StringComparison.OrdinalIgnoreCase);
    }

    [Fact(DisplayName = "AdminBootstrap_UpgradeEntry_ShouldRemainIdempotent_WhenBootstrapRunsTwice")]
    public void AdminBootstrap_UpgradeEntry_ShouldRemainIdempotent_WhenBootstrapRunsTwice()
    {
        var seed = new AdminSeedContract(false, 0);

        var afterFirstBootstrap = SimulateCurrentBootstrap(seed);
        var afterSecondBootstrap = SimulateCurrentBootstrap(afterFirstBootstrap);

        Assert.Equal(1, afterSecondBootstrap.AdminCount);
    }

    private static AdminSeedContract SimulateCurrentBootstrap(AdminSeedContract seed)
    {
        var adminCount = seed.InsertedAdmins;
        if (seed.HasAdmin)
        {
            adminCount += 1;
        }
        else
        {
            adminCount += 1;
        }

        return new AdminSeedContract(adminCount > 0, adminCount);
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

    private sealed class AdminSeedContract
    {
        public AdminSeedContract(bool hasAdmin, int insertedAdmins)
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
