<%@ WebHandler Language="C#" Class="Examloadthis" %>
using System;
using System.Web;
using System.Data.SqlClient;
using System.Configuration;

public class Examloadthis : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "text/plain";
        string json = "{\"Stat\":\"admin\"}";
        if (LearnSite.Common.CookieHelp.IsTeacherLogin() || LearnSite.Common.CookieHelp.IsManagerLogin())
        {
            LearnSite.Model.TeaCook tcook = new LearnSite.Model.TeaCook();

            string examtid = context.Request["id"];
            string ConnString = ConfigurationManager.ConnectionStrings["SqlServer"].ConnectionString;
            SqlConnection conn = new SqlConnection(ConnString);

            //exsource：0=旧数据(xztquesdb.xztid) 1=新数据(ExamQuestion.QuestionId)，未迁移时按 0 处理
            bool hasExsource = LearnSite.DBUtility.DbHelperSQL.ColumnExists("xztexam", "exsource");
            string sqlcmd = hasExsource
                ? "SELECT examid,title,exunit,examdata,ISNULL(exsource,0) as exsource FROM xztexam  WHERE isdel=0 and examid = " + examtid
                : "SELECT examid,title,exunit,examdata FROM xztexam  WHERE isdel=0 and examid = " + examtid;

            SqlCommand sqlreadcmd = new SqlCommand(sqlcmd, conn);
            conn.Open();
            SqlDataReader readda = sqlreadcmd.ExecuteReader();
            json = "{\"Stat\":\"zero\"}";   //json = "{\"a\":\"aa\",\"b\":\"" + bbb+ "\",\"c\":\"" + ccc + "\"}";
            while (readda.Read())
            {
                json = "{\"Stat\":\"ok\"";
                json += ",\"title\":\"" + readda["title"].ToString().Trim().Replace("\"", "\\\"")
                        +"\",\"unit\":\"" + readda["exunit"].ToString().Trim()
                    + "\",\"examdata\":\"" + readda["examdata"].ToString().Trim() ;
                if (hasExsource)
                {
                    json += "\",\"exsource\":\"" + readda["exsource"].ToString().Trim();
                }
                json += "\"}";
            }
            conn.Close();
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