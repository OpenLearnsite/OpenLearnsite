using System;
using System.Collections.Generic;
using System.Net;
using System.Web;
using System.Web.SessionState;

namespace LearnSite.BLL
{
    /// <summary>
    /// 教师账号登录日志业务类：记录登录/退出、解析客户端 IP 与设备信息。
    /// </summary>
    public class TeacherLoginLog
    {
        /// <summary>
        /// 当前会话对应的登录日志主键在 Session 中的键名。
        /// </summary>
        public const string SessionLogIdKey = "teacherloginlogid";

        private readonly LearnSite.DAL.TeacherLoginLog dal = new LearnSite.DAL.TeacherLoginLog();

        /// <summary>
        /// 写入一条登录记录，返回日志主键；任何异常都不影响登录主流程。
        /// </summary>
        public long LogLogin(int hid, string hname, bool success, string failReason)
        {
            try
            {
                HttpContext ctx = HttpContext.Current;
                string userAgent = (ctx != null && ctx.Request != null) ? (ctx.Request.UserAgent ?? "") : "";
                string deviceType, browser, osName;
                ParseUserAgent(userAgent, out deviceType, out browser, out osName);

                if (hid <= 0 && !string.IsNullOrWhiteSpace(hname))
                    hid = dal.GetTeacherIdByName(hname);

                LearnSite.Model.TeacherLoginLog model = new LearnSite.Model.TeacherLoginLog();
                model.Hid = hid;
                model.Hname = Truncate(hname, 50);
                model.LoginTime = DateTime.Now;
                model.LoginIp = GetClientIp(ctx);
                model.LoginResult = success;
                model.FailReason = success ? "" : Truncate(failReason, 100);
                model.UserAgent = Truncate(userAgent, 500);
                model.DeviceType = Truncate(deviceType, 20);
                model.Browser = Truncate(browser, 50);
                model.OsName = Truncate(osName, 50);
                return dal.Add(model);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine("TeacherLoginLog.LogLogin: " + ex.Message);
                return 0;
            }
        }

        /// <summary>
        /// 退出登录时回填退出时间与在线时长。
        /// </summary>
        public void MarkLogout(long logId)
        {
            if (logId <= 0) return;
            try
            {
                dal.MarkLogout(logId, DateTime.Now);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine("TeacherLoginLog.MarkLogout: " + ex.Message);
            }
        }

        /// <summary>
        /// 从当前 Session 取出本次登录日志主键并回填退出信息（调用方清除 Session 之前执行）。
        /// </summary>
        public void MarkSessionLogout(HttpSessionState session)
        {
            if (session == null) return;
            try
            {
                object obj = session[SessionLogIdKey];
                long logId = 0;
                if (obj != null && long.TryParse(obj.ToString(), out logId))
                {
                    session.Remove(SessionLogIdKey);
                    MarkLogout(logId);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine("TeacherLoginLog.MarkSessionLogout: " + ex.Message);
            }
        }

        /// <summary>
        /// 读取该教师最近的登录记录；表不存在或查询异常时返回空列表。
        /// </summary>
        public List<LearnSite.Model.TeacherLoginLog> GetRecent(int hid, int topN)
        {
            try
            {
                return dal.GetRecent(hid, topN);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine("TeacherLoginLog.GetRecent: " + ex.Message);
                return new List<LearnSite.Model.TeacherLoginLog>();
            }
        }

        /// <summary>
        /// 分页读取指定教师的登录记录；表不存在或查询异常时返回空列表且总数为 0。
        /// </summary>
        public List<LearnSite.Model.TeacherLoginLog> GetPaged(int hid, int pageIndex, int pageSize, out int total)
        {
            total = 0;
            try
            {
                return dal.GetPagedByHid(hid, pageIndex, pageSize, out total);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine("TeacherLoginLog.GetPaged: " + ex.Message);
                total = 0;
                return new List<LearnSite.Model.TeacherLoginLog>();
            }
        }

        /// <summary>
        /// 取真实客户端 IP：优先 X-Forwarded-For 中首个合法地址，兼容代理与 IPv6。
        /// </summary>
        public static string GetClientIp(HttpContext ctx)
        {
            string raw = "";
            try
            {
                raw = LearnSite.Common.Computer.GetGuestIP() ?? "";
            }
            catch
            {
                raw = "";
            }
            if (string.IsNullOrWhiteSpace(raw) && ctx != null && ctx.Request != null)
            {
                raw = ctx.Request.UserHostAddress ?? "";
            }

            string[] parts = raw.Split(',');
            foreach (string part in parts)
            {
                string candidate = part.Trim();
                if (candidate.Length == 0) continue;
                if (candidate.StartsWith("["))
                {
                    int endBracket = candidate.IndexOf(']');
                    if (endBracket > 1) candidate = candidate.Substring(1, endBracket - 1);
                }
                else
                {
                    int firstColon = candidate.IndexOf(':');
                    int lastColon = candidate.LastIndexOf(':');
                    // 只有一个冒号视为 IPv4:端口，去掉端口；多个冒号视为 IPv6 保留原样
                    if (firstColon > 0 && firstColon == lastColon)
                        candidate = candidate.Substring(0, firstColon);
                }
                IPAddress address;
                if (IPAddress.TryParse(candidate, out address))
                    return Truncate(candidate, 45);
            }

            return Truncate(raw.Trim(), 45);
        }

        /// <summary>
        /// 从 User-Agent 粗略解析设备类型、浏览器与操作系统，仅用于日志展示。
        /// </summary>
        public static void ParseUserAgent(string userAgent, out string deviceType, out string browser, out string osName)
        {
            string ua = userAgent ?? "";
            if (ua.Trim().Length == 0)
            {
                deviceType = "未知";
                browser = "";
                osName = "";
                return;
            }
            string lower = ua.ToLowerInvariant();

            bool isTablet = lower.Contains("ipad") || lower.Contains("tablet") || lower.Contains("playbook")
                || (lower.Contains("android") && !lower.Contains("mobile"));
            bool isPhone = lower.Contains("mobile") || lower.Contains("iphone") || lower.Contains("ipod")
                || lower.Contains("windows phone") || lower.Contains("harmonyos");
            if (isTablet)
                deviceType = "平板";
            else if (isPhone)
                deviceType = "手机";
            else
                deviceType = "电脑";

            if (lower.Contains("micromessenger"))
                browser = "微信";
            else if (lower.Contains("qqbrowser/"))
                browser = WithVersion("QQ浏览器", ExtractVersion(ua, "QQBrowser/"));
            else if (lower.Contains("edg/") || lower.Contains("edge/"))
                browser = WithVersion("Edge", ExtractVersion(ua, lower.Contains("edg/") ? "Edg/" : "Edge/"));
            else if (lower.Contains("opr/"))
                browser = WithVersion("Opera", ExtractVersion(ua, "OPR/"));
            else if (lower.Contains("chrome/"))
                browser = WithVersion("Chrome", ExtractVersion(ua, "Chrome/"));
            else if (lower.Contains("firefox/"))
                browser = WithVersion("Firefox", ExtractVersion(ua, "Firefox/"));
            else if (lower.Contains("msie "))
                browser = WithVersion("IE", ExtractVersion(ua, "MSIE "));
            else if (lower.Contains("trident/"))
                browser = "IE";
            else if (lower.Contains("crios/"))
                browser = WithVersion("Chrome", ExtractVersion(ua, "CriOS/"));
            else if (lower.Contains("fxios/"))
                browser = WithVersion("Firefox", ExtractVersion(ua, "FxiOS/"));
            else if (lower.Contains("safari/"))
            {
                string safariVer = ExtractVersion(ua, "Version/");
                if (string.IsNullOrEmpty(safariVer)) safariVer = ExtractVersion(ua, "Safari/");
                browser = WithVersion("Safari", safariVer);
            }
            else
                browser = "其他";

            if (lower.Contains("windows nt 10.0"))
                osName = "Windows 10/11";
            else if (lower.Contains("windows nt 6.3"))
                osName = "Windows 8.1";
            else if (lower.Contains("windows nt 6.2"))
                osName = "Windows 8";
            else if (lower.Contains("windows nt 6.1"))
                osName = "Windows 7";
            else if (lower.Contains("windows nt 6.0"))
                osName = "Windows Vista";
            else if (lower.Contains("windows nt 5.1"))
                osName = "Windows XP";
            else if (lower.Contains("windows"))
                osName = "Windows";
            else if (lower.Contains("android"))
                osName = WithVersion("Android", ExtractVersion(ua, "Android "));
            else if (lower.Contains("iphone") || lower.Contains("ipad") || lower.Contains("ipod"))
                osName = WithVersion("iOS", ExtractVersion(ua, "OS "));
            else if (lower.Contains("mac os x"))
                osName = "macOS";
            else if (lower.Contains("linux"))
                osName = "Linux";
            else
                osName = "其他";
        }

        private static string WithVersion(string name, string version)
        {
            return string.IsNullOrEmpty(version) ? name : name + " " + version;
        }

        private static string ExtractVersion(string ua, string token)
        {
            if (string.IsNullOrEmpty(ua) || string.IsNullOrEmpty(token)) return "";
            int idx = ua.IndexOf(token, StringComparison.OrdinalIgnoreCase);
            if (idx < 0) return "";
            int start = idx + token.Length;
            int end = start;
            while (end < ua.Length && ua[end] >= '0' && ua[end] <= '9') end++;
            if (end == start) return "";
            return ua.Substring(start, end - start);
        }

        private static string Truncate(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return "";
            string trimmed = value.Trim();
            if (maxLength <= 0 || trimmed.Length <= maxLength) return trimmed;
            return trimmed.Substring(0, maxLength);
        }
    }
}
