using System;
using System.Collections.Generic;

namespace LearnSite.Model
{
    /// <summary>
    /// 教师账号登录日志（TeacherLoginLog 表）。
    /// </summary>
    public class TeacherLoginLog
    {
        public long LogId { get; set; }
        public int Hid { get; set; }
        public string Hname { get; set; }
        public DateTime LoginTime { get; set; }
        public string LoginIp { get; set; }
        public bool LoginResult { get; set; }
        public string FailReason { get; set; }
        public string UserAgent { get; set; }
        public string Browser { get; set; }
        public string OsName { get; set; }
        public string DeviceType { get; set; }
        public DateTime? LogoutTime { get; set; }
        public int? DurationSeconds { get; set; }

        /// <summary>
        /// 是否为当前页面所在的这次登录（仅用于页面高亮显示）。
        /// </summary>
        public bool IsCurrent { get; set; }

        public string LoginDateText
        {
            get { return LoginTime.ToString("yyyy-MM-dd"); }
        }

        public string LoginTimeText
        {
            get { return LoginTime.ToString("HH:mm:ss"); }
        }

        public string LoginIpText
        {
            get { return string.IsNullOrEmpty(LoginIp) ? "—" : LoginIp; }
        }

        public string ResultText
        {
            get { return LoginResult ? "成功" : "失败"; }
        }

        public string ResultCssClass
        {
            get
            {
                return LoginResult
                    ? "info-log-result info-log-result--success"
                    : "info-log-result info-log-result--fail";
            }
        }

        public string FailReasonText
        {
            get { return LoginResult ? "" : (FailReason ?? ""); }
        }

        public string DeviceInfo
        {
            get
            {
                List<string> parts = new List<string>();
                if (!string.IsNullOrWhiteSpace(DeviceType)) parts.Add(DeviceType.Trim());
                if (!string.IsNullOrWhiteSpace(Browser)) parts.Add(Browser.Trim());
                if (!string.IsNullOrWhiteSpace(OsName)) parts.Add(OsName.Trim());
                return parts.Count == 0 ? "未知" : string.Join(" · ", parts.ToArray());
            }
        }

        public string LogoutTimeText
        {
            get { return LogoutTime.HasValue ? LogoutTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "—"; }
        }

        public string DurationText
        {
            get
            {
                if (!DurationSeconds.HasValue || DurationSeconds.Value < 0) return "—";
                int seconds = DurationSeconds.Value;
                if (seconds < 60) return seconds + " 秒";
                int minutes = seconds / 60;
                if (minutes < 60) return minutes + " 分 " + (seconds % 60) + " 秒";
                int hours = minutes / 60;
                return hours + " 小时 " + (minutes % 60) + " 分";
            }
        }

        public string RowCssClass
        {
            get { return IsCurrent ? "info-log-row--current" : ""; }
        }

        public string CurrentTag
        {
            get { return IsCurrent ? "本次" : ""; }
        }
    }
}
