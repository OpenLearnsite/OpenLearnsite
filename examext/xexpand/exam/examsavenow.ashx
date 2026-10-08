<%@ WebHandler Language="C#" Class="Examsavenow" %>
using System;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public class Examsavenow : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {

        string json = "{\"Stat\":\"admin\"}";  //默认未登录
        if (LearnSite.Common.CookieHelp.IsTeacherLogin() || LearnSite.Common.CookieHelp.IsManagerLogin())
        {
            string ConnString = ConfigurationManager.ConnectionStrings["SqlServer"].ConnectionString;
            SqlConnection conn = new SqlConnection(ConnString);
            conn.Open();

            //data: { title: $title, fl: $exfl, rang: $exrang }
            string examdata = context.Request["examdata"];
            string examid = context.Request["eid"];

            string sqlstr = "UPDATE xztexam SET examdata = @examdata  WHERE (examid =@examid)";
            SqlCommand sqlcmd = new SqlCommand(sqlstr, conn);

            //xztexam.examdata 列宽为 nchar(808)，此处参数尺寸与之对齐，避免多题时被截断
            sqlcmd.Parameters.Add("@examdata", SqlDbType.NChar, 808);
            sqlcmd.Parameters.Add("@examid", SqlDbType.Int);

            sqlcmd.Parameters["@examdata"].Value = examdata;
            sqlcmd.Parameters["@examid"].Value = int.Parse(examid);

            try
            {
                int runrow = sqlcmd.ExecuteNonQuery();
                if (runrow == 1) json = "{\"Stat\":\"ok\"}";
                else json = "{\"Stat\":\"Zero\"}";
                conn.Close();
            }
            catch //(Exception error)   //error.ToString()
            {
                json = "{\"Stat\":\"dberror\"}";
                //context.Response.Write(error.ToString());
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