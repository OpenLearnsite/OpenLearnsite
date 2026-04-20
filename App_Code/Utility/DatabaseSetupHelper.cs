using System;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Data.SqlClient;
using System.Threading;

namespace LearnSite.DBUtility
{
    public class DatabaseConnectionSettings
    {
        public string Server { get; set; }
        public string Database { get; set; }
        public string User { get; set; }
        public string Password { get; set; }
    }

    public static class DatabaseSetupHelper
    {
        private const string DefaultAdminName = "admin";
        private const string DefaultAdminPassword = "12345";
        private const bool DefaultAdminPermission = true;
        private const string DefaultAdminNote = "管理员";

        public static string BuildTargetConnectionString(DatabaseConnectionSettings settings)
        {
            if (settings == null)
            {
                throw new ArgumentNullException("settings");
            }
            return String.Format("Data Source={0};Initial Catalog={1};uid={2};pwd={3};Connect Timeout=5;", settings.Server, settings.Database, settings.User, settings.Password);
        }

        public static string BuildMasterConnectionString(DatabaseConnectionSettings settings)
        {
            if (settings == null)
            {
                throw new ArgumentNullException("settings");
            }
            return String.Format("Data Source={0};Initial Catalog=master;uid={1};pwd={2};Connect Timeout=5;", settings.Server, settings.User, settings.Password);
        }

        public static bool TryGetCurrentConnectionSettings(out DatabaseConnectionSettings settings)
        {
            settings = null;
            try
            {
                string myconnstr = ConfigurationManager.ConnectionStrings["SqlServer"].ConnectionString;
                string[] constr = DbLinkEdit.ReadSqlConfig(myconnstr);
                if (constr != null && constr.Length > 3)
                {
                    DatabaseConnectionSettings current = new DatabaseConnectionSettings();
                    current.Server = constr[0];
                    current.Database = constr[1];
                    current.User = constr[2];
                    current.Password = constr[3];
                    if (current.Server != "" && current.Database != "" && current.User != "")
                    {
                        settings = current;
                        return true;
                    }
                }
            }
            catch
            {
            }
            return false;
        }

        public static bool MasterDbExist(DatabaseConnectionSettings settings)
        {
            if (settings == null)
            {
                return false;
            }
            string masterConnstring = BuildMasterConnectionString(settings);
            return DbLinkEdit.DatabaseExist(masterConnstring);
        }

        public static bool TargetDbExist(DatabaseConnectionSettings settings)
        {
            if (settings == null)
            {
                return false;
            }
            string masterConnstring = BuildMasterConnectionString(settings);
            using (SqlConnection conn = new SqlConnection(masterConnstring))
            {
                using (SqlCommand cmd = new SqlCommand("select count(1) from sys.databases where name=@dbname", conn))
                {
                    cmd.Parameters.AddWithValue("@dbname", settings.Database);
                    conn.Open();
                    object obj = cmd.ExecuteScalar();
                    return obj != null && Convert.ToInt32(obj) > 0;
                }
            }
        }

        public static void CreateDatabase(DatabaseConnectionSettings settings)
        {
            if (settings == null)
            {
                throw new ArgumentNullException("settings");
            }
            string safeDbName = settings.Database.Replace("]", "]]");
            string masterConnstring = BuildMasterConnectionString(settings);
            string sql = "if db_id(N'" + settings.Database.Replace("'", "''") + "') is null create database [" + safeDbName + "]";
            DbLinkEdit.CreatSql(masterConnstring, sql);
        }

        public static void WaitForTargetDatabaseReady(DatabaseConnectionSettings settings, int maxAttempts, int delayMilliseconds)
        {
            if (settings == null)
            {
                throw new ArgumentNullException("settings");
            }

            string connectionString = BuildTargetConnectionString(settings);
            Exception lastError = null;
            for (int i = 0; i < maxAttempts; i++)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        return;
                    }
                }
                catch (Exception ex)
                {
                    lastError = ex;
                    if (i < maxAttempts - 1)
                    {
                        Thread.Sleep(delayMilliseconds);
                    }
                }
            }

            if (lastError != null)
            {
                throw new Exception("数据库已创建，但系统暂时还不能连接到新库。请稍后重试。原始错误：" + lastError.Message, lastError);
            }
        }

        public static int CreateTableWithRetry(DatabaseConnectionSettings settings, int maxAttempts, int delayMilliseconds)
        {
            if (settings == null)
            {
                throw new ArgumentNullException("settings");
            }

            string connectionString = BuildTargetConnectionString(settings);
            Exception lastError = null;
            int affectedRows = 0;
            bool baseSchemaImported = false;
            for (int i = 0; i < maxAttempts; i++)
            {
                try
                {
                    if (!baseSchemaImported)
                    {
                        if (TargetHasUserTables(connectionString))
                        {
                            baseSchemaImported = true;
                        }
                        else
                        {
                            affectedRows = SqlHelper.CreateTable(connectionString);
                            baseSchemaImported = true;
                        }
                    }

                    EnsureDefaultAdminSeed(connectionString);
                    return affectedRows;
                }
                catch (Exception ex)
                {
                    lastError = ex;
                    if (i < maxAttempts - 1)
                    {
                        Thread.Sleep(delayMilliseconds);
                    }
                }
            }

            if (lastError != null)
            {
                throw new Exception("连接到目标数据库后导入基础表失败。请确认 SQL Server 已完全就绪，并检查网络/TCP 配置。原始错误：" + lastError.Message, lastError);
            }
            throw new Exception("连接到目标数据库后导入基础表失败。请确认 SQL Server 已完全就绪，并检查网络/TCP 配置。");
        }

        public static bool TargetHasUserTables(string connectionString)
        {
            if (String.IsNullOrEmpty(connectionString))
            {
                throw new ArgumentNullException("connectionString");
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("select count(1) from sys.objects where type in (N'U') and is_ms_shipped = 0", conn))
                {
                    object obj = cmd.ExecuteScalar();
                    return obj != null && Convert.ToInt32(obj) > 0;
                }
            }
        }

        public static void EnsureDefaultAdminSeed(DatabaseConnectionSettings settings)
        {
            if (settings == null)
            {
                throw new ArgumentNullException("settings");
            }

            EnsureDefaultAdminSeed(BuildTargetConnectionString(settings));
        }

        public static void EnsureDefaultAdminSeed(string connectionString)
        {
            if (String.IsNullOrEmpty(connectionString))
            {
                throw new ArgumentNullException("connectionString");
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                if (!TeacherTableExists(conn))
                {
                    return;
                }

                int adminCount = GetAdminCount(conn);
                if (adminCount > 1)
                {
                    Trace.WriteLine("DatabaseSetupHelper: duplicate admin rows detected in Teacher table.");
                }

                if (adminCount == 0)
                {
                    // admin 已由脚本与共享入口联合保护，后续初始化/迁移禁止再额外播种。
                    InsertDefaultAdmin(conn);
                }
            }
        }

        private static bool TeacherTableExists(SqlConnection connection)
        {
            using (SqlCommand cmd = new SqlCommand("select count(1) from sys.objects where object_id = object_id(N'[dbo].[Teacher]') and type in (N'U')", connection))
            {
                object obj = cmd.ExecuteScalar();
                return obj != null && Convert.ToInt32(obj) > 0;
            }
        }

        private static int GetAdminCount(SqlConnection connection)
        {
            using (SqlCommand cmd = new SqlCommand("select count(1) from Teacher where Hname=@Hname", connection))
            {
                cmd.Parameters.AddWithValue("@Hname", DefaultAdminName);
                object obj = cmd.ExecuteScalar();
                return obj == null ? 0 : Convert.ToInt32(obj);
            }
        }

        private static void InsertDefaultAdmin(SqlConnection connection)
        {
            using (SqlCommand cmd = new SqlCommand("insert into Teacher(Hname,Hpwd,Hpermiss,Hnote) values (@Hname,@Hpwd,@Hpermiss,@Hnote)", connection))
            {
                cmd.Parameters.AddWithValue("@Hname", DefaultAdminName);
                cmd.Parameters.AddWithValue("@Hpwd", DefaultAdminPassword);
                cmd.Parameters.Add("@Hpermiss", SqlDbType.Bit).Value = DefaultAdminPermission;
                cmd.Parameters.Add("@Hnote", SqlDbType.NText).Value = DefaultAdminNote;
                cmd.ExecuteNonQuery();
            }
        }
    }
}
