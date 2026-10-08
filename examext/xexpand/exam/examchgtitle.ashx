<%@ WebHandler Language="C#" Class="Examchgtitle" %>
using System;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public class Examchgtitle : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        string json = "{\"Stat\":\"admin\"}";  //默认未登录
        if (LearnSite.Common.CookieHelp.IsTeacherLogin() || LearnSite.Common.CookieHelp.IsManagerLogin())
        {
            string ConnString = ConfigurationManager.ConnectionStrings["SqlServer"].ConnectionString;
            SqlConnection conn = new SqlConnection(ConnString);
            conn.Open();

            string etitle = context.Request["etitle"];
            string eid = context.Request["eid"];

            string sqlstr = "UPDATE xztexam  SET title = @title WHERE examid = @eid";
            SqlCommand sqlcmd = new SqlCommand(sqlstr, conn);

            sqlcmd.Parameters.Add("@title", SqlDbType.NChar, 28);
            sqlcmd.Parameters.Add("@eid", SqlDbType.Int);
            sqlcmd.Parameters["@title"].Value = etitle;
            sqlcmd.Parameters["@eid"].Value = eid;

            try
            {
                int runrow = sqlcmd.ExecuteNonQuery();
                if (runrow == 1) {json = "{\"Stat\":\"ok\"}";}
                else { json = "{\"Stat\":\"zero\"}"; }
                conn.Close();
            }
            catch //(Exception error)   //error.ToString()
            {
                json = "{\"Stat\":\"dberror\"}";//  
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