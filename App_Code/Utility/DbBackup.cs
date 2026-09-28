using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Hosting;
using System.IO;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;

namespace LearnSite.DBUtility
{
    public class DbBackup
    {
        public DbBackup()
        {
        }
        
        static string savedir = "~/backupdb";
        static string backupPathKey = "DbBackupPhysicalPath";
        
        private const int RETENTION_DAYS = 30;
        private const int MAX_BACKUPS = 50;

        private static string GetWebBackupDirectory()
        {
            if (HttpContext.Current != null)
            {
                return HttpContext.Current.Server.MapPath(savedir);
            }
            return HostingEnvironment.MapPath(savedir);
        }

        private static string GetConfiguredBackupDirectory()
        {
            string configPath = ConfigurationManager.AppSettings[backupPathKey];
            if (string.IsNullOrWhiteSpace(configPath))
            {
                return string.Empty;
            }
            return configPath.Trim();
        }

        private static void AddDirectory(ArrayList dirs, string dir)
        {
            if (string.IsNullOrWhiteSpace(dir))
            {
                return;
            }
            foreach (string item in dirs)
            {
                if (string.Equals(item, dir, StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }
            }
            dirs.Add(dir);
        }

        private static string GetSqlBackupDirectory(SqlConnection con)
        {
            string configuredDir = GetConfiguredBackupDirectory();
            if (!string.IsNullOrEmpty(configuredDir))
            {
                return configuredDir;
            }

            string sql = "select convert(nvarchar(4000), serverproperty('InstanceDefaultBackupPath'))";
            object result = new SqlCommand(sql, con).ExecuteScalar();
            if (result == null || result == DBNull.Value)
            {
                return string.Empty;
            }
            return result.ToString().Trim();
        }

        private static ArrayList GetBackupDirectories()
        {
            ArrayList dirs = new ArrayList();
            AddDirectory(dirs, GetConfiguredBackupDirectory());
            AddDirectory(dirs, GetWebBackupDirectory());

            string connstr = SqlHelper.connectionString;
            using (SqlConnection con = new SqlConnection(connstr))
            {
                try
                {
                    con.Open();
                    AddDirectory(dirs, GetSqlBackupDirectory(con));
                }
                catch
                {
                }
            }

            return dirs;
        }

        private static ArrayList GetPreferredBackupDirectories(SqlConnection con)
        {
            ArrayList dirs = new ArrayList();
            AddDirectory(dirs, GetConfiguredBackupDirectory());
            AddDirectory(dirs, GetWebBackupDirectory());
            AddDirectory(dirs, GetSqlBackupDirectory(con));
            return dirs;
        }

        private static bool CanEnsureDirectory(string dir)
        {
            if (string.IsNullOrEmpty(dir))
            {
                return false;
            }

            string configuredDir = GetConfiguredBackupDirectory();
            if (!string.IsNullOrEmpty(configuredDir) && string.Equals(dir, configuredDir, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            return string.Equals(dir, GetWebBackupDirectory(), StringComparison.OrdinalIgnoreCase);
        }

        private static ArrayList GetBackupFiles()
        {
            ArrayList fileList = new ArrayList();
            Hashtable exists = new Hashtable(StringComparer.OrdinalIgnoreCase);
            ArrayList dirs = GetBackupDirectories();
            foreach (string dir in dirs)
            {
                if (string.IsNullOrEmpty(dir))
                {
                    continue;
                }
                try
                {
                    if (!Directory.Exists(dir))
                    {
                        continue;
                    }
                    DirectoryInfo di = new DirectoryInfo(dir);
                    FileInfo[] fis = di.GetFiles("*.bak");
                    foreach (FileInfo fi in fis)
                    {
                        if (exists.ContainsKey(fi.FullName))
                        {
                            continue;
                        }
                        exists.Add(fi.FullName, true);
                        fileList.Add(fi);
                    }
                }
                catch (UnauthorizedAccessException)
                {
                    continue;
                }
                catch (Exception)
                {
                    continue;
                }
            }
            return fileList;
        }

        private static string ResolveBackupFilePath(string dbFileUrl)
        {
            if (Path.IsPathRooted(dbFileUrl))
            {
                return dbFileUrl;
            }
            return HttpContext.Current.Server.MapPath(dbFileUrl);
        }

        private static string CombineBackupPath(string dir, string fileName)
        {
            if (string.IsNullOrEmpty(dir))
            {
                return fileName;
            }
            if (dir.EndsWith("\\") || dir.EndsWith("/"))
            {
                return dir + fileName;
            }
            if (dir.IndexOf('\\') >= 0 && dir.IndexOf('/') < 0)
            {
                return dir + "\\" + fileName;
            }
            return dir + "/" + fileName;
        }

        private static string EscapeSqlString(string value)
        {
            return value.Replace("'", "''");
        }

        private static string EscapeSqlIdentifier(string value)
        {
            return "[" + value.Replace("]", "]]") + "]";
        }

        private static void EnsureWebBackupDirectory()
        {
            string webBackupDir = GetWebBackupDirectory();
            if (!Directory.Exists(webBackupDir))
            {
                Directory.CreateDirectory(webBackupDir);
            }
        }

        private static string TryCopyBackupToWebDirectory(string sourceFile)
        {
            if (string.IsNullOrEmpty(sourceFile) || !File.Exists(sourceFile))
            {
                return string.Empty;
            }

            string webBackupDir = GetWebBackupDirectory();
            string webBackupFile = Path.Combine(webBackupDir, Path.GetFileName(sourceFile));
            if (string.Equals(sourceFile, webBackupFile, StringComparison.OrdinalIgnoreCase))
            {
                return string.Empty;
            }

            try
            {
                EnsureWebBackupDirectory();
                File.Copy(sourceFile, webBackupFile, true);
                return webBackupFile;
            }
            catch
            {
                return string.Empty;
            }
        }

        private static DataView BuildBackupFileView(ArrayList files)
        {
            DataView dv = new DataView();
            DataSet ds = new DataSet();
            ds.Tables.Add();
            ds.Tables[0].TableName = "filetable";
            ds.Tables[0].Columns.Add("fid", typeof(Int32));
            ds.Tables[0].Columns.Add("fname", typeof(String));
            ds.Tables[0].Columns.Add("fsize", typeof(String));
            ds.Tables[0].Columns.Add("furl", typeof(String));
            ds.Tables[0].Columns.Add("fread", typeof(String));
            ds.Tables[0].Columns.Add("fdate", typeof(DateTime));

            int i = 0;
            foreach (FileInfo fi in files)
            {
                DataRow row = ds.Tables[0].NewRow();
                i++;
                row[0] = i;
                row[1] = fi.Name;
                row[2] = (fi.Length / 1024).ToString() + "kb";
                row[3] = fi.FullName;
                row[4] = fi.IsReadOnly.ToString().Substring(0, 1);
                row[5] = fi.CreationTime;
                ds.Tables[0].Rows.Add(row);
            }
            ds.AcceptChanges();
            dv = ds.Tables[0].DefaultView;
            dv.Sort = "fdate desc";
            ds.Dispose();
            return dv;
        }
        /// <summary>
        /// 备份列表
        /// </summary>
        /// <returns></returns>
        public static ArrayList Dblist()
        {
            ArrayList arl = new ArrayList();
            ArrayList files = GetBackupFiles();
            foreach (FileInfo fi in files)
            {
                arl.Add(fi.Name);
            }
            return arl;
        }

        /// <summary>
        /// 判断今天有无备份
        /// </summary>
        /// <returns></returns>
        public static bool IsTodayBackUp()
        {
            bool isright = false;
            DateTime dt = DateTime.Now;

            ArrayList files = GetBackupFiles();
            foreach (FileInfo fi in files)
            {
                if (dt.Day == fi.LastWriteTime.Day && dt.Month == fi.LastWriteTime.Month)
                {
                    isright = true;
                    break;
                }
            }
            return isright;
        }

        /// <summary>
        /// 判断每周有无备份：返回真则有备份
        /// </summary>
        /// <returns></returns>
        public static bool IsWeeksBackUp()
        {
            bool isright = false;
            DateTime dt1 = DateTime.Now.AddDays(-6);
            DateTime dtlimit = DateTime.Now.AddMonths(-6);

            ArrayList files = GetBackupFiles();
            int fc = files.Count;
            foreach (FileInfo fi in files)
            {
                DateTime fctime=fi.CreationTime;
                if (DateTime.Compare(fctime, dt1) > 0)
                {
                    isright = true;//如果备份日期大于上周日期，说明有备份
                    if (fc > 3)
                    {
                        if (DateTime.Compare(fctime, dtlimit) < 0)
                        {
                            fi.Delete();//如果备份数大于3个，且存在6个月前的数据库，则自动删除
                        }
                    }
                }
            }
            return isright;
        }
        /// <summary>
        /// 获取当前目录下的文件列表
        /// </summary>
        /// <returns></returns>
        public static DataView BackUpFileList()
        {
            return BuildBackupFileView(GetBackupFiles());
        }
        /// <summary>
        /// 获取子目录中日期最新的这个
        /// </summary>
        /// <param name="dir"></param>
        /// <returns></returns>
        public static string GetLastDir(string dir)
        {
            string result = "";
            if (Directory.Exists(dir))
            {
                DirectoryInfo di = new DirectoryInfo(dir);
                DirectoryInfo[] dilist = di.GetDirectories();
                DateTime newdt = DateTime.Parse("2002-01-01");
                foreach (DirectoryInfo d in dilist)
                {
                    DateTime dirdate = d.LastWriteTime;
                    if (DateTime.Compare(dirdate, newdt) > 0)
                    {
                        result = d.Name;
                        newdt = dirdate;
                    }
                }
            }
            return result;
        }

        /// <summary>
        /// 获取当前目录下的文件列表，返回ds数据集，包含fid,fname,fsize,furl四个字段
        /// </summary>
        /// <param name="strdir">虚拟路径</param>
        /// <returns></returns>
        public static DataView FileList(string strdir)
        {
            if (string.Equals(strdir, savedir, StringComparison.OrdinalIgnoreCase))
            {
                return BuildBackupFileView(GetBackupFiles());
            }
            if (!string.IsNullOrEmpty(strdir) && !string.Equals(strdir, savedir, StringComparison.OrdinalIgnoreCase))
            {
                string saverealpath = HttpContext.Current.Server.MapPath(strdir);
                DataView dv = new DataView();
                DataSet ds = new DataSet();
                ds.Tables.Add();
                ds.Tables[0].TableName = "filetable";
                ds.Tables[0].Columns.Add("fid", typeof(Int32));
                ds.Tables[0].Columns.Add("fname", typeof(String));
                ds.Tables[0].Columns.Add("fsize", typeof(String));
                ds.Tables[0].Columns.Add("furl", typeof(String));
                ds.Tables[0].Columns.Add("fread", typeof(String));
                ds.Tables[0].Columns.Add("fdate", typeof(DateTime));

                if (Directory.Exists(saverealpath))
                {
                    DirectoryInfo di = new DirectoryInfo(saverealpath);
                    FileInfo[] fis = di.GetFiles();
                    int i = 0;
                    if (!strdir.EndsWith("/"))
                        strdir += "/";
                    foreach (FileInfo fi in fis)
                    {
                        DataRow row;
                        row = ds.Tables[0].NewRow();
                        i++;
                        row[1] = fi.Name;
                        row[2] = (fi.Length / 1024).ToString() + "kb";
                        row[3] = strdir + fi.Name;
                        row[4] = fi.IsReadOnly.ToString().Substring(0, 1);
                        row[5] = fi.CreationTime;
                        ds.Tables[0].Rows.Add(row);
                    }
                    ds.AcceptChanges();
                    dv = ds.Tables[0].DefaultView;
                    dv.Sort = "fdate desc";
                }
                ds.Dispose();
                return dv;
            }

            else
            {
                return null;
            }
        }
                
        /// <summary>
        /// 获取备份数据库名称
        /// </summary>
        /// <returns></returns>
        public static string GetMyDbName()
        {
            string connstr = SqlHelper.connectionString;
            string[] spstr = connstr.Split(';');
            string[] dbname = spstr[1].Split('=');
            return dbname[1].Trim();
        }
        /// <summary>
        ///以当前日期为文件名，数据库备份
        /// </summary>
        /// <returns></returns>
        public static string BakupMyDb()
        {
            string connstr = SqlHelper.connectionString;
            string saverealpath = HttpContext.Current.Server.MapPath(savedir);
            if (!Directory.Exists(saverealpath))
            {
                Directory.CreateDirectory(saverealpath);
            }
            string OldDbName = GetMyDbName();
            DateTime dt = DateTime.Now;
            string fname = string.Format("{0:yyyyMMddHHmmss}", dt);
            using (SqlConnection con = new SqlConnection(connstr))
            {
                Exception lastError = null;
                try
                {
                    con.Open();
                    ArrayList backupDirs = GetPreferredBackupDirectories(con);
                    foreach (string backupDir in backupDirs)
                    {
                        try
                        {
                            if (CanEnsureDirectory(backupDir) && !Directory.Exists(backupDir))
                            {
                                Directory.CreateDirectory(backupDir);
                            }
                            string BackDbNamePath = CombineBackupPath(backupDir, fname + ".bak");
                            string SqlBackStr = "backup database " + EscapeSqlIdentifier(OldDbName) + " to disk = N'" + EscapeSqlString(BackDbNamePath) + "' with init";
                            SqlCommand com = new SqlCommand(SqlBackStr, con);
                            com.ExecuteNonQuery();
                            string copiedPath = TryCopyBackupToWebDirectory(BackDbNamePath);
                            if (!string.IsNullOrEmpty(copiedPath) || string.Equals(backupDir, saverealpath, StringComparison.OrdinalIgnoreCase))
                            {
                                return "数据库备份成功！";
                            }
                            return "数据库备份成功！备份文件位置：" + BackDbNamePath;
                        }
                        catch (Exception error)
                        {
                            lastError = error;
                        }
                    }
                    if (lastError != null)
                    {
                        return "数据库备份失败！" + lastError.Message;
                    }
                    return "数据库备份失败！未找到可用的备份目录。";
                }
                catch (Exception error)
                {
                    con.Close();
                    return "数据库备份失败！" + error.Message;
                }
                finally
                {
                    con.Close();
                }
            }
        }
        /// <summary>   
        /// 第一种还原数据库文件方法，测试成功！
        /// </summary>   
        /// <param name="dbFile">数据库备份文件（含路径）</param>   
        /// <returns></returns>   
        public static string RestoreMyDb(string dbFileUrl)
        {
            string msg = "无信息";
            string dbFile = ResolveBackupFilePath(dbFileUrl);
            if (File.Exists(dbFile))
            {
                //sql数据库名   
                string dbName = GetMyDbName();
                //创建连接对象   
                string connstr = SqlHelper.connectionString;
                using (SqlConnection conn = new SqlConnection(connstr))
                {
                    //还原指定的数据库文件   
                    string sql = string.Format("use master ;declare @s varchar(8000);select @s=isnull(@s,'')+' kill '+rtrim(spID) from master..sysprocesses where dbid=db_id('{0}');select @s;exec(@s) ;RESTORE DATABASE {1} FROM DISK = N'{2}' with replace", EscapeSqlString(dbName), EscapeSqlIdentifier(dbName), EscapeSqlString(dbFile));
                    SqlCommand sqlcmd = new SqlCommand(sql, conn);
                    sqlcmd.CommandType = CommandType.Text;
                    try
                    {
                        conn.Open();
                        sqlcmd.ExecuteNonQuery();
                        msg = "数据库恢复成功！";
                    }
                    catch
                    {
                        msg = "数据库恢复失败！";
                    }
                }
            }
            else
            {
                msg = "备份文件不存在！";
            }

            return msg;
        }
        /// <summary>
        /// 第二种数据库还原方法
        /// </summary>
        /// <param name="dbFileUrl"></param>
        /// <returns></returns>
        public static string RestoreDb(string dbFileUrl)
        {
            string msg = "无信息";
            string dbFile = ResolveBackupFilePath(dbFileUrl);
            if (File.Exists(dbFile))
            {
                string connstr = SqlHelper.connectionString;
                string DBName = GetMyDbName();
                //使远程数据库转入单用户模式，断开所有已连接数据库的用户的连接并回退它们的事务。
                string RecoveryStr = string.Format("Alter DATABASE {0} set single_user with rollback immediate use master RESTORE DATABASE {1} from disk = N'{2}' with replace", EscapeSqlIdentifier(DBName), EscapeSqlIdentifier(DBName), EscapeSqlString(dbFile));
                using (SqlConnection conn = new SqlConnection(connstr))
                {
                    try
                    {
                        conn.Open();
                        SqlCommand comm1 = new SqlCommand(RecoveryStr, conn);
                        comm1.ExecuteNonQuery(); //执行远程数据库恢复命令 

                        msg = "数据库还原成功!";
                        RecoveryStr = "Alter DATABASE " + EscapeSqlIdentifier(DBName) + " set multi_user";
                        SqlCommand comm2 = new SqlCommand(RecoveryStr, conn);
                        comm2.ExecuteNonQuery();
                        //使远程数据库转入多用户模式 
                    }
                    catch
                    {
                        RecoveryStr = "Alter DATABASE " + EscapeSqlIdentifier(DBName) + " set multi_user";
                        SqlCommand comm2 = new SqlCommand(RecoveryStr, conn);
                        comm2.ExecuteNonQuery();
                        msg = "数据库还原失败!数据库的平台版本不一致.";
                    }
                }
            }
            return msg;
        }

        #region 现代化备份功能

        private static string CalculateFileHash(string filePath)
        {
            using (var sha256 = SHA256.Create())
            {
                using (var stream = File.OpenRead(filePath))
                {
                    byte[] hashBytes = sha256.ComputeHash(stream);
                    return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
                }
            }
        }

        private static void EnsureBackupLogsTable(SqlConnection conn)
        {
            try
            {
                string checkSql = "SELECT CASE WHEN EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[BackupLogs]') AND type in (N'U')) THEN 1 ELSE 0 END";
                using (SqlCommand cmd = new SqlCommand(checkSql, conn))
                {
                    int exists = (int)cmd.ExecuteScalar();
                    if (exists == 0)
                    {
                        string createSql = @"
                            CREATE TABLE [dbo].[BackupLogs](
                                [Id] [int] IDENTITY(1,1) NOT NULL,
                                [BackupFileName] [nvarchar](255) NOT NULL,
                                [BackupPath] [nvarchar](500) NOT NULL,
                                [FileSizeKB] [int] NOT NULL,
                                [BackupTime] [datetime] NOT NULL DEFAULT GETDATE(),
                                [BackupType] [nvarchar](50) NOT NULL,
                                [Status] [nvarchar](50) NOT NULL,
                                [Message] [nvarchar](1000) NULL,
                                [Checksum] [nvarchar](64) NULL,
                                CONSTRAINT [PK_BackupLogs] PRIMARY KEY CLUSTERED ([Id] ASC)
                            )";
                        using (SqlCommand createCmd = new SqlCommand(createSql, conn))
                        {
                            createCmd.ExecuteNonQuery();
                        }
                    }
                }
            }
            catch
            {
            }
        }

        private static void LogBackupResult(string fileName, string filePath, long fileSize, string backupType, string status, string message, string checksum = null)
        {
            string connstr = SqlHelper.connectionString;
            using (SqlConnection conn = new SqlConnection(connstr))
            {
                try
                {
                    conn.Open();
                    EnsureBackupLogsTable(conn);
                    string sql = @"
                        INSERT INTO BackupLogs (BackupFileName, BackupPath, FileSizeKB, BackupType, Status, Message, Checksum)
                        VALUES (@FileName, @FilePath, @FileSizeKB, @BackupType, @Status, @Message, @Checksum)";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@FileName", fileName);
                        cmd.Parameters.AddWithValue("@FilePath", filePath);
                        cmd.Parameters.AddWithValue("@FileSizeKB", fileSize / 1024);
                        cmd.Parameters.AddWithValue("@BackupType", backupType);
                        cmd.Parameters.AddWithValue("@Status", status);
                        cmd.Parameters.AddWithValue("@Message", message ?? string.Empty);
                        cmd.Parameters.AddWithValue("@Checksum", checksum ?? (object)DBNull.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
                catch
                {
                }
            }
        }

        private static void CleanupOldBackups()
        {
            try
            {
                string webBackupDir = GetWebBackupDirectory();
                if (!Directory.Exists(webBackupDir))
                    return;

                DirectoryInfo di = new DirectoryInfo(webBackupDir);
                FileInfo[] fis = di.GetFiles("*.bak");
                
                Array.Sort(fis, (a, b) => b.CreationTime.CompareTo(a.CreationTime));
                
                for (int i = MAX_BACKUPS; i < fis.Length; i++)
                {
                    try
                    {
                        fis[i].Delete();
                    }
                    catch
                    {
                    }
                }

                DateTime cutoffDate = DateTime.Now.AddDays(-RETENTION_DAYS);
                foreach (FileInfo fi in fis)
                {
                    if (fi.CreationTime < cutoffDate)
                    {
                        try
                        {
                            fi.Delete();
                        }
                        catch
                        {
                        }
                    }
                }
            }
            catch
            {
            }
        }

        public static DataView GetBackupLogs(int topN = 100)
        {
            string connstr = SqlHelper.connectionString;
            DataSet ds = new DataSet();
            
            using (SqlConnection conn = new SqlConnection(connstr))
            {
                try
                {
                    conn.Open();
                    EnsureBackupLogsTable(conn);
                    string sql = string.Format("SELECT TOP {0} * FROM BackupLogs ORDER BY BackupTime DESC", topN);
                    using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                    {
                        da.Fill(ds);
                    }
                }
                catch
                {
                }
            }
            
            if (ds.Tables.Count > 0)
            {
                return ds.Tables[0].DefaultView;
            }
            return null;
        }

        public static string ModernBackup(string backupType = "manual")
        {
            string connstr = SqlHelper.connectionString;
            string webBackupDir = GetWebBackupDirectory();
            
            if (!Directory.Exists(webBackupDir))
            {
                Directory.CreateDirectory(webBackupDir);
            }

            CleanupOldBackups();

            string dbName = GetMyDbName();
            DateTime dt = DateTime.Now;
            string fname = string.Format("{0:yyyyMMddHHmmss}", dt) + ".bak";

            // Docker 混合部署场景说明：
            // Web 应用运行在宿主机，SQL Server 运行在 Docker 容器中。
            // docker-compose.yml 将宿主机的 ./backupdb 挂载到容器的 /app/backupdb。
            // - SQL Server 视角的路径（用于 BACKUP DATABASE 命令）：/app/backupdb/xxx.bak
            // - Web 应用视角的路径（用于文件读取和下载）：./backupdb/xxx.bak
            // DbBackupPhysicalPath 配置的是 SQL Server 视角的路径。

            string configuredDir = GetConfiguredBackupDirectory();
            // SQL 命令中使用的路径（SQL Server 能访问的路径）
            string sqlBackupPath;
            // Web 应用读取文件的路径（宿主机能访问的路径）
            string localFilePath = Path.Combine(webBackupDir, fname);

            if (!string.IsNullOrEmpty(configuredDir))
            {
                // 有配置路径时：SQL 命令用配置路径（容器内），文件操作用 Web 目录（宿主机）
                sqlBackupPath = CombineBackupPath(configuredDir, fname);
            }
            else
            {
                // 无配置路径：两者相同（非 Docker 部署或同机部署）
                sqlBackupPath = localFilePath;
            }

            using (SqlConnection con = new SqlConnection(connstr))
            {
                try
                {
                    con.Open();

                    // 先尝试带压缩备份，SQL Server Express 不支持 compression 会抛异常
                    try
                    {
                        string sql = "backup database " + EscapeSqlIdentifier(dbName) + " to disk = N'" + EscapeSqlString(sqlBackupPath) + "' with init, compression";
                        new SqlCommand(sql, con).ExecuteNonQuery();
                    }
                    catch (SqlException)
                    {
                        // compression 不被支持时回退到无压缩备份
                        string sql = "backup database " + EscapeSqlIdentifier(dbName) + " to disk = N'" + EscapeSqlString(sqlBackupPath) + "' with init";
                        new SqlCommand(sql, con).ExecuteNonQuery();
                    }

                    // 备份 SQL 已成功执行，尝试从宿主机读取文件信息
                    long fileSize = 0;
                    string checksum = null;

                    if (File.Exists(localFilePath))
                    {
                        fileSize = new FileInfo(localFilePath).Length;
                        checksum = CalculateFileHash(localFilePath);
                    }

                    LogBackupResult(fname, sqlBackupPath, fileSize, backupType, "success", "备份成功", checksum);
                    if (fileSize > 0)
                    {
                        return string.Format("数据库备份成功！文件大小：{0:F2} MB", (fileSize / 1024.0 / 1024.0));
                    }
                    return "数据库备份成功！";
                }
                catch (Exception ex)
                {
                    // 配置路径备份失败时，依次回退尝试：SQL Server默认目录 → web应用备份目录
                    if (!string.IsNullOrEmpty(configuredDir))
                    {
                        try
                        {
                            string fallbackDir = GetSqlBackupDirectory(con);
                            if (!string.IsNullOrEmpty(fallbackDir))
                            {
                                string fallbackPath = CombineBackupPath(fallbackDir, fname);
                                string sql = "backup database " + EscapeSqlIdentifier(dbName) + " to disk = N'" + EscapeSqlString(fallbackPath) + "' with init";
                                new SqlCommand(sql, con).ExecuteNonQuery();

                                LogBackupResult(fname, fallbackPath, 0, backupType, "success", "备份成功（使用SQL Server默认目录）");
                                return "数据库备份成功！备份文件位置：" + fallbackPath;
                            }
                        }
                        catch
                        {
                        }
                    }

                    try
                    {
                        if (!Directory.Exists(webBackupDir))
                        {
                            Directory.CreateDirectory(webBackupDir);
                        }
                        string sql = "backup database " + EscapeSqlIdentifier(dbName) + " to disk = N'" + EscapeSqlString(localFilePath) + "' with init";
                        new SqlCommand(sql, con).ExecuteNonQuery();

                        long fileSize = new FileInfo(localFilePath).Length;
                        string checksum = CalculateFileHash(localFilePath);
                        LogBackupResult(fname, localFilePath, fileSize, backupType, "success", "备份成功（使用Web应用备份目录）", checksum);
                        return string.Format("数据库备份成功！文件大小：{0:F2} MB", (fileSize / 1024.0 / 1024.0));
                    }
                    catch (Exception fallbackEx)
                    {
                        LogBackupResult(fname, localFilePath, 0, backupType, "failed", ex.Message + " | " + fallbackEx.Message);
                        return "数据库备份失败！" + ex.Message + " | " + fallbackEx.Message;
                    }
                }
            }
        }

        private static readonly object AutoBackupLock = new object();

        /// <summary>
        /// 获取最近一次自动备份时间；无任何自动备份记录或查询失败时返回 null。
        /// </summary>
        public static DateTime? GetLastAutoBackupTime()
        {
            string connstr = SqlHelper.connectionString;
            try
            {
                using (SqlConnection conn = new SqlConnection(connstr))
                {
                    conn.Open();
                    EnsureBackupLogsTable(conn);
                    string sql = "SELECT MAX(BackupTime) FROM BackupLogs WHERE BackupType = @BackupType";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@BackupType", "auto");
                        object result = cmd.ExecuteScalar();
                        if (result == null || result == DBNull.Value)
                        {
                            return null;
                        }
                        return Convert.ToDateTime(result);
                    }
                }
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// 判断是否到了自动备份时间（距最近一次自动备份已满 months 个月）。
        /// 无自动备份记录时视为到期（首次访问即备份一次）。
        /// </summary>
        public static bool IsMonthlyAutoBackupDue(int months = 1)
        {
            DateTime? lastAuto = GetLastAutoBackupTime();
            if (lastAuto == null)
            {
                return true;
            }
            return lastAuto.Value.AddMonths(months) <= DateTime.Now;
        }

        /// <summary>
        /// 若到自动备份时间则执行一次自动备份（backupType=auto），未到期返回空字符串。
        /// 使用进程内锁 + 双检防止并发请求重复触发。
        /// </summary>
        public static string RunMonthlyAutoBackupIfDue(int months = 1)
        {
            if (!IsMonthlyAutoBackupDue(months))
            {
                return string.Empty;
            }
            lock (AutoBackupLock)
            {
                if (!IsMonthlyAutoBackupDue(months))
                {
                    return string.Empty;
                }
                return ModernBackup("auto");
            }
        }

        public static bool VerifyBackup(string backupFilePath)
        {
            if (!File.Exists(backupFilePath))
                return false;

            string connstr = SqlHelper.connectionString;
            using (SqlConnection conn = new SqlConnection(connstr))
            {
                try
                {
                    conn.Open();
                    string sql = "RESTORE VERIFYONLY FROM DISK = N'" + EscapeSqlString(backupFilePath) + "'";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }

        #endregion
    }
}
