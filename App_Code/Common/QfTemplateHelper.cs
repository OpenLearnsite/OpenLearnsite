using System;
using System.IO;
using System.Text;
using System.Web;

namespace LearnSite.Common
{
    /// <summary>
    /// 收集表模板辅助类：管理学生收集页（H5）与汇总大屏模板的单文件 HTML。
    /// 收集表绑定了学案（QfTask.Qcid&gt;0）时，文件放在该学案的文件空间里：~/store/{学案id}/qf{收集表id}.html
    /// 与 ~/store/{学案id}/qftpl{收集表id}.html；未绑定学案时沿用旧的全局目录
    /// App_Data/qfh5/{收集表id}/index.html 与 App_Data/qftpl/{收集表id}/template.html。
    /// 读取时学案空间优先、旧目录兜底（兼容历史上传文件）；写入一律去学案空间（未绑定才写旧目录）；
    /// 删除时两处都清。
    /// </summary>
    public static class QfTemplateHelper
    {
        /// <summary>大屏模板里可选的注入标记；有它在就替换它，否则插到 &lt;/head&gt; 前</summary>
        public const string DashMarker = "<!--QF_DATA-->";

        /// <summary>上传单文件 HTML 的大小上限（10MB）</summary>
        public const int MaxHtmlBytes = 10 * 1024 * 1024;

        private const string DashRootName = "qftpl";
        private const string H5RootName = "qfh5";
        private const string DashFileName = "template.html";
        private const string H5FileName = "index.html";

        /// <summary>学案文件空间的根目录名（与 CourseStore 的 ~/store/ 保持一致）</summary>
        private const string StoreRootName = "store";

        /// <summary>学案空间里的文件名前缀：学生收集页 qf12.html、大屏模板 qftpl12.html</summary>
        private const string H5StorePrefix = "qf";
        private const string DashStorePrefix = "qftpl";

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

        /// <summary>站点根目录物理路径（容器与 IIS 下都可用）</summary>
        private static string WebRoot()
        {
            if (HttpContext.Current != null)
                return HttpContext.Current.Server.MapPath("~/");
            return AppDomain.CurrentDomain.BaseDirectory;
        }

        /// <summary>旧的全局目录里的文件物理路径</summary>
        private static string FilePath(string rootName, int qid, string fileName)
        {
            return Path.Combine(AppDataRoot(), rootName, qid.ToString(), fileName);
        }

        /// <summary>
        /// 学案空间里的文件物理路径：~/store/{学案id}/{前缀}{收集表id}.html。
        /// 未绑定学案（qcid&lt;=0）返回空串。
        /// </summary>
        private static string StorePath(int qcid, int qid, string prefix)
        {
            if (qcid <= 0 || qid <= 0)
                return "";
            return Path.Combine(WebRoot(), StoreRootName, qcid.ToString(), prefix + qid.ToString() + ".html");
        }

        /// <summary>学案空间里学生收集页的文件名：qf12.html（学案包导入改名时也要用）</summary>
        public static string StoreH5FileName(int qid)
        {
            return H5StorePrefix + qid.ToString() + ".html";
        }

        /// <summary>学案空间里大屏模板的文件名：qftpl12.html（学案包导入改名时也要用）</summary>
        public static string StoreDashFileName(int qid)
        {
            return DashStorePrefix + qid.ToString() + ".html";
        }

        /// <summary>读取位置：学案空间优先，其次旧的全局目录</summary>
        private static string ReadHit(int qid, int qcid, string prefix, string rootName, string fileName)
        {
            string store = StorePath(qcid, qid, prefix);
            if (!string.IsNullOrEmpty(store) && File.Exists(store))
                return store;
            return FilePath(rootName, qid, fileName);
        }

        /// <summary>写入位置：绑定了学案就写学案空间，否则写旧的全局目录</summary>
        private static string WriteHit(int qid, int qcid, string prefix, string rootName, string fileName)
        {
            string store = StorePath(qcid, qid, prefix);
            return string.IsNullOrEmpty(store) ? FilePath(rootName, qid, fileName) : store;
        }

        public static bool DashExists(int qid, int qcid)
        {
            return qid > 0 && File.Exists(ReadHit(qid, qcid, DashStorePrefix, DashRootName, DashFileName));
        }

        public static bool H5Exists(int qid, int qcid)
        {
            return qid > 0 && File.Exists(ReadHit(qid, qcid, H5StorePrefix, H5RootName, H5FileName));
        }

        /// <summary>大屏模板最后上传时间（未上传返回空串）</summary>
        public static string DashSavedAt(int qid, int qcid)
        {
            return SavedAt(ReadHit(qid, qcid, DashStorePrefix, DashRootName, DashFileName));
        }

        /// <summary>学生收集页最后上传时间（未上传返回空串）</summary>
        public static string H5SavedAt(int qid, int qcid)
        {
            return SavedAt(ReadHit(qid, qcid, H5StorePrefix, H5RootName, H5FileName));
        }

        /// <summary>学生收集页的文件相对路径（如 store/12/qf5.html），未上传返回空串</summary>
        public static string H5RelativePath(int qid, int qcid)
        {
            if (!H5Exists(qid, qcid))
                return "";
            return WebRelativePath(ReadHit(qid, qcid, H5StorePrefix, H5RootName, H5FileName));
        }

        /// <summary>大屏模板的文件相对路径（如 store/12/qftpl5.html），未上传返回空串</summary>
        public static string DashRelativePath(int qid, int qcid)
        {
            if (!DashExists(qid, qcid))
                return "";
            return WebRelativePath(ReadHit(qid, qcid, DashStorePrefix, DashRootName, DashFileName));
        }

        /// <summary>物理路径转站点相对路径，用于页面显示</summary>
        private static string WebRelativePath(string physicalPath)
        {
            string root = WebRoot();
            if (!root.EndsWith("\\") && !root.EndsWith("/"))
                root += "\\";
            if (physicalPath.StartsWith(root, StringComparison.OrdinalIgnoreCase))
                return physicalPath.Substring(root.Length).Replace('\\', '/');
            return physicalPath.Replace('\\', '/');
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

        public static string ReadDash(int qid, int qcid)
        {
            return ReadFile(ReadHit(qid, qcid, DashStorePrefix, DashRootName, DashFileName));
        }

        public static string ReadH5(int qid, int qcid)
        {
            return ReadFile(ReadHit(qid, qcid, H5StorePrefix, H5RootName, H5FileName));
        }

        public static bool SaveDash(int qid, int qcid, string html)
        {
            return WriteFile(WriteHit(qid, qcid, DashStorePrefix, DashRootName, DashFileName), html);
        }

        public static bool SaveH5(int qid, int qcid, string html)
        {
            return WriteFile(WriteHit(qid, qcid, H5StorePrefix, H5RootName, H5FileName), html);
        }

        /// <summary>删除学生收集页：学案空间与旧全局目录都清，避免换绑学案后留下旧文件</summary>
        public static void DeleteH5(int qid, int qcid)
        {
            DeleteFile(FilePath(H5RootName, qid, H5FileName));
            DeleteFile(StorePath(qcid, qid, H5StorePrefix));
        }

        /// <summary>删除大屏模板：学案空间与旧全局目录都清</summary>
        public static void DeleteDash(int qid, int qcid)
        {
            DeleteFile(FilePath(DashRootName, qid, DashFileName));
            DeleteFile(StorePath(qcid, qid, DashStorePrefix));
        }

        /// <summary>删除某收集表的两类文件（删除收集表时调用）</summary>
        public static void DeleteAll(int qid, int qcid)
        {
            DeleteDash(qid, qcid);
            DeleteH5(qid, qcid);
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
        /// 把一段 &lt;script&gt; 注入模板：优先替换 &lt;!--QF_DATA--&gt; 标记，
        /// 其次插到 &lt;head&gt; 开标签之后（必须早于模板自己的脚本，否则 qf-client.js 读不到 QF_SID），
        /// 再次插到 &lt;/head&gt; 前、&lt;/body&gt; 前，都没有就追加到末尾。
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

            int headPos = FindHeadOpenEnd(html);
            if (headPos >= 0)
                return html.Substring(0, headPos) + scriptTag + html.Substring(headPos);

            return InsertBeforeTag(html, "</head>", scriptTag, "</body>");
        }

        /// <summary>找 &lt;head ...&gt; 开标签结束的下标（&gt; 之后），找不到返回 -1</summary>
        private static int FindHeadOpenEnd(string html)
        {
            int start = html.IndexOf("<head", StringComparison.OrdinalIgnoreCase);
            if (start < 0)
                return -1;

            // 排除 <header> 之类同样以 <head 开头的标签
            int next = start + 5;
            if (next < html.Length && html[next] != '>' && !char.IsWhiteSpace(html[next]))
                return -1;

            int end = html.IndexOf('>', start);
            return end < 0 ? -1 : end + 1;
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