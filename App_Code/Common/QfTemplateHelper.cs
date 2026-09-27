using System;
using System.IO;
using System.Text;
using System.Web;

namespace LearnSite.Common
{
    /// <summary>
    /// 收集表模板辅助类：管理 App_Data/qftpl（汇总大屏模板）与 App_Data/qfh5（学生收集页）下的单文件 HTML。
    /// 两个目录都不在 web 可访问路径下，只能由服务端读取后经鉴权流式输出（大屏页/学生页）。
    /// </summary>
    public static class QfTemplateHelper
    {
        /// <summary>大屏模板里可选的注入标记；有它在就替换它，否则插到 &lt;/head&gt; 前</summary>
        public const string DashMarker = "<!--QF_DATA-->";

        /// <summary>上传单文件 HTML 的大小上限（2MB）</summary>
        public const int MaxHtmlBytes = 2 * 1024 * 1024;

        private const string DashRootName = "qftpl";
        private const string H5RootName = "qfh5";
        private const string DashFileName = "template.html";
        private const string H5FileName = "index.html";

        #region  路径

        /// <summary>
        /// App_Data 物理路径（与 KbHelper 相同的取法，容器与 IIS 下都可用）
        /// </summary>
        private static string AppDataRoot()
        {
            if (HttpContext.Current != null)
                return HttpContext.Current.Server.MapPath("~/App_Data");
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App_Data");
        }

        private static string FilePath(string rootName, int qid, string fileName)
        {
            return Path.Combine(Path.Combine(Path.Combine(AppDataRoot(), rootName), qid.ToString()), fileName);
        }

        public static string DashFile(int qid)
        {
            return FilePath(DashRootName, qid, DashFileName);
        }

        public static string H5File(int qid)
        {
            return FilePath(H5RootName, qid, H5FileName);
        }

        public static bool DashExists(int qid)
        {
            return qid > 0 && File.Exists(DashFile(qid));
        }

        public static bool H5Exists(int qid)
        {
            return qid > 0 && File.Exists(H5File(qid));
        }

        /// <summary>大屏模板最后上传时间（未上传返回空串）</summary>
        public static string DashSavedAt(int qid)
        {
            return SavedAt(DashFile(qid));
        }

        /// <summary>学生收集页最后上传时间（未上传返回空串）</summary>
        public static string H5SavedAt(int qid)
        {
            return SavedAt(H5File(qid));
        }

        private static string SavedAt(string path)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
                return "";
            try
            {
                return File.GetLastWriteTime(path).ToString("yyyy-MM-dd HH:mm");
            }
            catch
            {
                return "";
            }
        }

        #endregion  路径

        #region  读写

        public static string ReadDash(int qid)
        {
            return ReadFile(DashFile(qid));
        }

        public static string ReadH5(int qid)
        {
            return ReadFile(H5File(qid));
        }

        public static bool SaveDash(int qid, string html)
        {
            return WriteFile(DashFile(qid), html);
        }

        public static bool SaveH5(int qid, string html)
        {
            return WriteFile(H5File(qid), html);
        }

        public static bool DeleteDash(int qid)
        {
            return DeleteFile(DashFile(qid));
        }

        public static bool DeleteH5(int qid)
        {
            return DeleteFile(H5File(qid));
        }

        /// <summary>删除某收集表的两类文件（删除收集表时调用）</summary>
        public static void DeleteAll(int qid)
        {
            DeleteDash(qid);
            DeleteH5(qid);
        }

        private static string ReadFile(string path)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
                return "";
            try
            {
                return File.ReadAllText(path, new UTF8Encoding(false));
            }
            catch
            {
                return "";
            }
        }

        private static bool WriteFile(string path, string content)
        {
            if (string.IsNullOrEmpty(path))
                return false;
            try
            {
                string dir = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                    Directory.CreateDirectory(dir);
                File.WriteAllText(path, content ?? "", new UTF8Encoding(false));
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static bool DeleteFile(string path)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
                return false;
            try
            {
                File.Delete(path);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 只允许上传 .html / .htm 单文件
        /// </summary>
        public static bool IsAllowedHtmlName(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
                return false;
            string ext = Path.GetExtension(fileName).ToLowerInvariant();
            return ext == ".html" || ext == ".htm";
        }

        #endregion  读写

        #region  注入

        /// <summary>
        /// 把一段 &lt;script&gt; 注入模板：优先替换 &lt;!--QF_DATA--&gt; 标记，其次插到 &lt;/head&gt; 前，
        /// 再次插到 &lt;/body&gt; 前，都没有就追加到末尾。
        /// </summary>
        public static string InjectScript(string html, string scriptTag)
        {
            if (string.IsNullOrEmpty(html))
                html = "<!DOCTYPE html><html><head></head><body></body></html>";
            if (string.IsNullOrEmpty(scriptTag))
                return html;

            int pos = html.IndexOf(DashMarker, StringComparison.OrdinalIgnoreCase);
            if (pos >= 0)
                return html.Substring(0, pos) + scriptTag + html.Substring(pos + DashMarker.Length);

            return InsertBeforeTag(html, "</head>", scriptTag, "</body>");
        }

        private static string InsertBeforeTag(string html, string tag, string insert, string fallbackTag)
        {
            int pos = html.IndexOf(tag, StringComparison.OrdinalIgnoreCase);
            if (pos < 0)
            {
                pos = html.IndexOf(fallbackTag, StringComparison.OrdinalIgnoreCase);
            }
            if (pos < 0)
                return html + insert;

            return html.Substring(0, pos) + insert + html.Substring(pos);
        }

        #endregion  注入
    }
}