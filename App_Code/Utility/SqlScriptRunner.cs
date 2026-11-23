using System;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Hosting;

namespace LearnSite.DBUtility
{
    /// <summary>
    /// 执行 sql/upgrade 下的升级脚本。
    /// 脚本按 GO 分批执行（当前脚本无 GO，整段一次执行），供 DbMigration 的迁移条目调用。
    /// </summary>
    public static class SqlScriptRunner
    {
        private static readonly Regex GoLine = new Regex(@"^\s*GO\s*(--.*)?$", RegexOptions.IgnoreCase | RegexOptions.Multiline);

        /// <summary>
        /// 读取并执行指定相对路径的 SQL 脚本。
        /// 文件不存在时抛出异常，由 DbMigration.ApplyMigration 统一记录为迁移失败。
        /// </summary>
        public static void Run(string relativePath)
        {
            if (string.IsNullOrEmpty(relativePath))
            {
                throw new ArgumentException("升级脚本路径不能为空", "relativePath");
            }

            string path = ResolvePath(relativePath);
            if (!File.Exists(path))
            {
                throw new FileNotFoundException("升级脚本缺失：" + relativePath, path);
            }

            string script = File.ReadAllText(path, Encoding.UTF8);
            if (script == null || script.Trim().Length == 0)
            {
                return;
            }

            foreach (string batch in GoLine.Split(script))
            {
                if (batch == null || batch.Trim().Length == 0)
                {
                    continue;
                }

                using (SqlConnection conn = new SqlConnection(SqlHelper.connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(batch, conn))
                    {
                        cmd.CommandTimeout = 0;
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }

        private static string ResolvePath(string relativePath)
        {
            string mapped = null;
            try
            {
                mapped = HostingEnvironment.MapPath("~/" + relativePath);
            }
            catch
            {
                mapped = null;
            }

            if (!string.IsNullOrEmpty(mapped))
            {
                return mapped;
            }

            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath.Replace('/', Path.DirectorySeparatorChar));
        }
    }
}
