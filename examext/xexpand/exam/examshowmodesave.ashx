<%@ WebHandler Language="C#" Class="Examshowmodesave" %>
using System;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

/// <summary>
/// 保存试卷的学生端开关。
/// 参数（eid 必填，其余按需传）：
///   mode=0|1       学生结果展示方式：0=记准确率 1=计分
///   showanswer=0|1 交卷后是否显示答案与对错（1=显示）
///   review=0|1     是否允许学生回看答卷（1=允许）
/// 教师只能设置自己创建的试卷，管理员可设置全部。
/// </summary>
public class Examshowmodesave : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "text/plain";
        string json = "{\"Stat\":\"admin\"}";
        if (LearnSite.Common.CookieHelp.IsTeacherLogin() || LearnSite.Common.CookieHelp.IsManagerLogin())
        {
            int examid = 0;
            if (!int.TryParse((context.Request["eid"] ?? "").Trim(), out examid))
            {
                context.Response.Write("{\"Stat\":\"zero\"}");
                return;
            }

            string sqlstr = "UPDATE xztexam SET ";
            int mode = 0, showanswer = 0, review = 0;
            bool hasMode = int.TryParse((context.Request["mode"] ?? "").Trim(), out mode);
            bool hasAnswer = int.TryParse((context.Request["showanswer"] ?? "").Trim(), out showanswer);
            bool hasReview = int.TryParse((context.Request["review"] ?? "").Trim(), out review);
            if (!hasMode && !hasAnswer && !hasReview)
            {
                context.Response.Write("{\"Stat\":\"zero\"}");
                return;
            }

            //未执行对应迁移时提示先升级，避免 SQL 报错
            if ((hasMode && !LearnSite.DBUtility.DbHelperSQL.ColumnExists("xztexam", "exshowmode"))
                || (hasAnswer && !LearnSite.DBUtility.DbHelperSQL.ColumnExists("xztexam", "exshowanswer"))
                || (hasReview && !LearnSite.DBUtility.DbHelperSQL.ColumnExists("xztexam", "exreview")))
            {
                context.Response.Write("{\"Stat\":\"nocolumn\"}");
                return;
            }

            if (hasMode) { sqlstr += "exshowmode=@mode,"; }
            if (hasAnswer) { sqlstr += "exshowanswer=@showanswer,"; }
            if (hasReview) { sqlstr += "exreview=@review,"; }
            sqlstr = sqlstr.Substring(0, sqlstr.Length - 1) + " WHERE examid=@examid";
            if (!LearnSite.Common.CookieHelp.IsManagerLogin())
            {
                LearnSite.Model.TeaCook tcook = new LearnSite.Model.TeaCook();
                sqlstr += " AND excreator=" + tcook.Hid;   //教师仅能修改自己的试卷
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["SqlServer"].ConnectionString))
                using (SqlCommand sqlcmd = new SqlCommand(sqlstr, conn))
                {
                    if (hasMode) { sqlcmd.Parameters.Add("@mode", SqlDbType.Int).Value = (mode == 1 ? 1 : 0); }
                    if (hasAnswer) { sqlcmd.Parameters.Add("@showanswer", SqlDbType.Int).Value = (showanswer == 1 ? 1 : 0); }
                    if (hasReview) { sqlcmd.Parameters.Add("@review", SqlDbType.Int).Value = (review == 1 ? 1 : 0); }
                    sqlcmd.Parameters.Add("@examid", SqlDbType.Int).Value = examid;
                    conn.Open();
                    json = sqlcmd.ExecuteNonQuery() > 0 ? "{\"Stat\":\"ok\"}" : "{\"Stat\":\"zero\"}";
                }
            }
            catch
            {
                json = "{\"Stat\":\"dberror\"}";
            }
        }
        context.Response.Write(json);
    }

    public bool IsReusable
    {
        get
        {
            return false;
        }
    }
}
