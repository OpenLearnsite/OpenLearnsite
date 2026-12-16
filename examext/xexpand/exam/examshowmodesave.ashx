<%@ WebHandler Language="C#" Class="Examshowmodesave" %>
using System;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

/// <summary>
/// 保存试卷「学生结果展示方式」：0=记准确率（百分比） 1=计分（百分制）。
/// 判分规则不变（每题等权、满分 100），两种方式数值相同，仅学生端展示单位不同。
/// 参数：eid=试卷ID，mode=0|1。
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
            int mode = 0;
            if (!int.TryParse((context.Request["eid"] ?? "").Trim(), out examid) ||
                !int.TryParse((context.Request["mode"] ?? "").Trim(), out mode))
            {
                context.Response.Write("{\"Stat\":\"zero\"}");
                return;
            }
            mode = (mode == 1) ? 1 : 0;

            //未执行 1.9.4.47 迁移时提示先升级，避免 SQL 报错
            if (!LearnSite.DBUtility.DbHelperSQL.ColumnExists("xztexam", "exshowmode"))
            {
                context.Response.Write("{\"Stat\":\"nocolumn\"}");
                return;
            }

            string sqlstr = "UPDATE xztexam SET exshowmode=@mode WHERE examid=@examid";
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
                    sqlcmd.Parameters.Add("@mode", SqlDbType.Int).Value = mode;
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
