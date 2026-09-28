<%@ WebHandler Language="C#" Class="LabLoginApi" %>

using System;
using System.Web;
using System.Data;
using System.Text;
using System.Collections.Generic;

public class LabLoginApi : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "application/json";
        context.Response.Charset = "utf-8";
        
        string action = context.Request["action"] ?? "";
        string result = "";
        
        try
        {
            switch (action)
            {
                case "getclassinfo":
                    result = GetClassInfo(context);
                    break;
                case "getstudents":
                    result = GetStudents(context);
                    break;
                case "login":
                    result = StudentLogin(context);
                    break;
                case "checkteacher":
                    result = CheckTeacherControl(context);
                    break;
                default:
                    result = "{\"code\":-1,\"msg\":\"未知操作\"}";
                    break;
            }
        }
        catch (Exception ex)
        {
            result = "{\"code\":-1,\"msg\":\"" + ex.Message.Replace("\"", "\\\"") + "\"}";
        }
        
        context.Response.Write(result);
    }
    
    private string GetClassInfo(HttpContext context)
    {
        LearnSite.BLL.Room rbll = new LearnSite.BLL.Room();
        DataTable dt = rbll.GetCurrentTeachingClass(GetCurrentTeacherHid(context));
        
        if (dt == null || dt.Rows.Count == 0)
        {
            return "{\"code\":0,\"msg\":\"当前没有上课班级\",\"data\":null}";
        }
        
        int grade = Convert.ToInt32(dt.Rows[0]["Rgrade"]);
        int classNum = Convert.ToInt32(dt.Rows[0]["Rclass"]);
        
        LearnSite.BLL.Courses cbll = new LearnSite.BLL.Courses();
        string cid = rbll.IsRopenRcid(grade, classNum);
        string courseTitle = "";
        
        if (!string.IsNullOrEmpty(cid))
        {
            LearnSite.Model.Courses course = cbll.GetModel(int.Parse(cid));
            if (course != null)
            {
                courseTitle = course.Ctitle;
            }
        }
        
        StringBuilder sb = new StringBuilder();
        sb.Append("{");
        sb.Append("\"code\":1,");
        sb.Append("\"msg\":\"成功\",");
        sb.Append("\"data\":{");
        sb.Append("\"grade\":" + grade + ",");
        sb.Append("\"class\":" + classNum + ",");
        sb.Append("\"course\":\"" + courseTitle + "\",");
        sb.Append("\"term\":" + LearnSite.Common.XmlHelp.GetIntTerm());
        sb.Append("}}");
        
        return sb.ToString();
    }
    
    private string GetStudents(HttpContext context)
    {
        int grade = 0, classNum = 0;
        int.TryParse(context.Request["grade"], out grade);
        int.TryParse(context.Request["class"], out classNum);
        
        if (grade == 0 || classNum == 0)
        {
            return "{\"code\":0,\"msg\":\"参数错误\"}";
        }
        
        string ip = GetClientIP(context);
        LearnSite.BLL.Computers cbll = new LearnSite.BLL.Computers();
        string machineName = cbll.GetmachineByIp(ip);
        
        LearnSite.BLL.Students sbll = new LearnSite.BLL.Students();
        DataTable dt = sbll.GetListByGradeClass(grade, classNum);
        
        if (dt == null || dt.Rows.Count == 0)
        {
            return "{\"code\":0,\"msg\":\"没有学生数据\"}";
        }
        
        StringBuilder sb = new StringBuilder();
        sb.Append("{\"code\":1,");
        sb.Append("\"machine\":\"" + machineName + "\",");
        sb.Append("\"ip\":\"" + ip + "\",");
        sb.Append("\"students\":[");
        
        bool first = true;
        foreach (DataRow row in dt.Rows)
        {
            if (!first) sb.Append(",");
            first = false;
            
            string snum = row["Snum"].ToString();
            string sname = row["Sname"].ToString();
            string sseat = row["Sseat"] != null ? row["Sseat"].ToString() : "";
            
            sb.Append("{");
            sb.Append("\"snum\":\"" + snum + "\",");
            sb.Append("\"sname\":\"" + sname + "\",");
            sb.Append("\"sseat\":\"" + sseat + "\"");
            sb.Append("}");
        }
        
        sb.Append("]}");
        return sb.ToString();
    }
    
    private string StudentLogin(HttpContext context)
    {
        string snum = context.Request["snum"] ?? "";
        string password = context.Request["password"] ?? "";
        string ip = GetClientIP(context);
        int grade = 0, classNum = 0;
        int.TryParse(context.Request["grade"], out grade);
        int.TryParse(context.Request["class"], out classNum);
        
        if (string.IsNullOrEmpty(snum) || string.IsNullOrEmpty(password))
        {
            return "{\"code\":0,\"msg\":\"学号和密码不能为空\"}";
        }
        
        LearnSite.BLL.Students sbll = new LearnSite.BLL.Students();
        LearnSite.Model.Students model = null;
        
        int loginMode = LearnSite.Common.XmlHelp.LoginMode();
        if (loginMode == 1)
        {
            if (sbll.ExistsLogin(snum, password))
            {
                model = sbll.SnumGetModel(snum);
            }
            else if (sbll.isRlogin(snum))
            {
                model = sbll.GetStudentModel(snum, password);
            }
        }
        else
        {
            model = sbll.GetStudentModel(snum, password);
        }
        
        if (model == null)
        {
            return "{\"code\":0,\"msg\":\"学号或密码错误\"}";
        }
        
        int Qgrade = model.Sgrade.Value;
        int Qclass = model.Sclass.Value;
        int Qsid = model.Sid;
        string Qname = model.Sname;
        int Qsyear = model.Syear.Value;
        int Qterm = LearnSite.Common.XmlHelp.GetIntTerm();
        string Qsession = LearnSite.Common.TimeSlotHelper.GetCurrentTimeSlot(Qgrade);
        
        LearnSite.BLL.Room rm = new LearnSite.BLL.Room();
        
        // 获取课程标题（多种方式获取，确保有值）
        string Qtitle = string.Empty;
        
        // 方法1：优先从Room表获取（教师点击开始上课后设置的课程）
        string cid = rm.IsRopenRcid(Qgrade, Qclass);
        if (!string.IsNullOrEmpty(cid))
        {
            LearnSite.BLL.Courses cs = new LearnSite.BLL.Courses();
            LearnSite.Model.Courses courseModel = cs.GetModel(int.Parse(cid));
            if (courseModel != null)
            {
                Qtitle = courseModel.Ctitle;
            }
        }
        
        // 方法2：从课程表获取（用于常规课程，根据时间自动匹配）
        if (string.IsNullOrEmpty(Qtitle))
        {
            Qtitle = GetCourseTitleFromSchedule(Qgrade, Qclass);
        }
        
        // 方法3：如果以上都没有获取到，使用默认课程标题
        if (string.IsNullOrEmpty(Qtitle))
        {
            Qtitle = "信息科技"; // 默认课程标题
        }
        
        LearnSite.BLL.Signin gbll = new LearnSite.BLL.Signin();
        gbll.SigninToday(snum, DateTime.Now, ip, Qgrade, Qterm, Qsid, Qname, Qclass, Qsyear, Qtitle, Qsession);
        
        LearnSite.BLL.Computers cbll = new LearnSite.BLL.Computers();
        string machineName = cbll.GetmachineByIp(ip);
        
        if (rm.IsLoginLock(Qgrade, Qclass) && string.IsNullOrEmpty(model.Sseat))
        {
            sbll.UpdateFixedSeat(snum, machineName);
        }
        
        string baseUrl = GetBaseUrl(context);
        string redirectUrl = baseUrl + "student/showcourse.aspx?Cid=" + cid;
        if (string.IsNullOrEmpty(cid))
        {
            redirectUrl = baseUrl + "student/myinfo.aspx";
        }
        
        StringBuilder sb = new StringBuilder();
        sb.Append("{");
        sb.Append("\"code\":1,");
        sb.Append("\"msg\":\"登录成功\",");
        sb.Append("\"data\":{");
        sb.Append("\"sid\":" + Qsid + ",");
        sb.Append("\"snum\":\"" + snum + "\",");
        sb.Append("\"sname\":\"" + Qname + "\",");
        sb.Append("\"grade\":" + Qgrade + ",");
        sb.Append("\"class\":" + Qclass + ",");
        sb.Append("\"redirect\":\"" + redirectUrl + "\"");
        sb.Append("}}");
        
        return sb.ToString();
    }
    
    private string CheckTeacherControl(HttpContext context)
    {
        string ip = GetClientIP(context);
        string allowKey = "LabLoginAllow_" + ip;
        
        if (HttpContext.Current.Application[allowKey] != null)
        {
            bool allow = (bool)HttpContext.Current.Application[allowKey];
            if (allow)
            {
                HttpContext.Current.Application.Remove(allowKey);
                return "{\"code\":1,\"allow\":true}";
            }
        }
        
        return "{\"code\":1,\"allow\":false}";
    }
    
    private int GetCurrentTeacherHid(HttpContext context)
    {
        if (context.Request.Cookies[LearnSite.Common.CookieHelp.teaCookieNname] != null)
        {
            HttpCookie cookie = context.Request.Cookies[LearnSite.Common.CookieHelp.teaCookieNname];
            if (cookie["Hid"] != null)
            {
                return int.Parse(cookie["Hid"]);
            }
        }
        return 0;
    }
    
    private string GetClientIP(HttpContext context)
    {
        string ip = context.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
        if (string.IsNullOrEmpty(ip))
        {
            ip = context.Request.ServerVariables["REMOTE_ADDR"];
        }
        return ip;
    }
    
    private string GetBaseUrl(HttpContext context)
    {
        string scheme = context.Request.Url.Scheme;
        string host = context.Request.Url.Host;
        int port = context.Request.Url.Port;
        
        string baseUrl = scheme + "://" + host;
        if (port != 80 && port != 443)
        {
            baseUrl += ":" + port;
        }
        baseUrl += context.Request.ApplicationPath;
        if (!baseUrl.EndsWith("/"))
        {
            baseUrl += "/";
        }
        return baseUrl;
    }

    /// <summary>
    /// 从课程表获取当前课程的标题
    /// 优先从CourseSchedule表获取，找不到则返回空
    /// </summary>
    /// <param name="grade">年级</param>
    /// <param name="classNum">班级号</param>
    /// <returns>课程标题，找不到则返回空字符串</returns>
    private string GetCourseTitleFromSchedule(int grade, int classNum)
    {
        try
        {
            int currentYear = DateTime.Now.Year;
            int currentMonth = DateTime.Now.Month;
            int currentDay = DateTime.Now.Day;

            // 计算当前学年
            int schoolYear;
            if (currentMonth >= 9)
            {
                schoolYear = currentYear;
            }
            else if (currentMonth == 1 || (currentMonth == 2 && currentDay <= 10))
            {
                schoolYear = currentYear - 1;
            }
            else if (currentMonth == 2 && currentDay > 10)
            {
                schoolYear = currentYear;
            }
            else if (currentMonth >= 3 && currentMonth <= 8)
            {
                schoolYear = currentYear;
            }
            else
            {
                schoolYear = currentYear;
            }

            // 计算学期
            int term = (currentMonth >= 2 && currentMonth <= 7) ? 2 : 1;

            // 获取当前星期几
            int weekDay = (int)DateTime.Now.DayOfWeek;
            if (weekDay == 0) weekDay = 7; // 周日转换为7

            // 获取当前节次（使用统一的节次判断方法，按年级对应的学段作息）
            string timeSlot = LearnSite.Common.TimeSlotHelper.GetCurrentTimeSlot(grade);
            int slotNumber = 0;
            if (!string.IsNullOrEmpty(timeSlot) && timeSlot != "其他")
            {
                // 尝试从节次名称中提取数字（如"第1节" → 1）
                System.Text.RegularExpressions.Match match = System.Text.RegularExpressions.Regex.Match(timeSlot, @"\d+");
                if (match.Success)
                {
                    int.TryParse(match.Value, out slotNumber);
                }
            }

            if (slotNumber == 0)
            {
                return string.Empty; // 无法获取节次，直接返回
            }

            // 构建班级名称（格式：年级-班级，如"1-1"）
            string className = grade + "-" + classNum;

            // 从CourseSchedule表查询课程信息
            string sql = @"
                SELECT DISTINCT
                    cs.Subject AS Subject
                FROM CourseSchedule cs
                WHERE cs.SchoolYear = @SchoolYear
                  AND cs.Term = @Term
                  AND cs.WeekDay = @WeekDay
                  AND cs.TimeSlot = @TimeSlot
                  AND cs.ClassName = @ClassName";

            System.Collections.Generic.List<System.Data.SqlClient.SqlParameter> parameters =
                new System.Collections.Generic.List<System.Data.SqlClient.SqlParameter>();
            parameters.Add(new System.Data.SqlClient.SqlParameter("@SchoolYear", schoolYear));
            parameters.Add(new System.Data.SqlClient.SqlParameter("@Term", term));
            parameters.Add(new System.Data.SqlClient.SqlParameter("@WeekDay", weekDay));
            parameters.Add(new System.Data.SqlClient.SqlParameter("@TimeSlot", slotNumber));
            parameters.Add(new System.Data.SqlClient.SqlParameter("@ClassName", className));

            object result = LearnSite.DBUtility.DbHelperSQL.GetSingle(sql, parameters.ToArray());

            if (result != null && result != DBNull.Value)
            {
                return result.ToString();
            }

            return string.Empty;
        }
        catch (Exception ex)
        {
            // 出错时返回空，使用备用方法
            return string.Empty;
        }
    }
    
    public bool IsReusable
    {
        get { return false; }
    }
}
