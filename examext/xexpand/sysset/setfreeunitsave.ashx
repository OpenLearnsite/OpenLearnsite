<%@ WebHandler Language="C#" Class="Setfreeunitsave" %>
using System;
using System.Web;
using System.Data.SqlClient;
using System.Configuration;

public class Setfreeunitsave : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        string json = "{\"Stat\":\"nlogin\"}";
        if (LearnSite.Common.CookieHelp.IsTeacherLogin())
        {
            json = "{\"Stat\":\"admin\"}";
        }
        if (LearnSite.Common.CookieHelp.IsManagerLogin())
        {
            LearnSite.Model.TeaCook tcook = new LearnSite.Model.TeaCook();
            string unit = context.Request["unit"];

            string ConnString = ConfigurationManager.ConnectionStrings["SqlServer"].ConnectionString;
            SqlConnection conn = new SqlConnection(ConnString);

            string sqlstr = @"UPDATE xztunit SET isfree = 0  
                              UPDATE xztunit SET isfree = 1  WHERE unitid in ( @unit ) ";
            sqlstr = sqlstr.Replace("@unit", unit);
            SqlCommand sqlcmd = new SqlCommand(sqlstr, conn);
            try
            {
                conn.Open();
                sqlcmd.ExecuteNonQuery();
                conn.Close();
                json = "{\"Stat\":\"ok\"}";
            }
            catch //(Exception ee)
            {
                json = "{\"Stat\":\"dberror\"}";
                //context.Response.Write(ee.ToString());
            }
            finally { conn.Close(); }

        }
        context.Response.Write(json);
        return;
    }

    public bool IsReusable
    {
        get
        {
            return false;
        }
    }
}