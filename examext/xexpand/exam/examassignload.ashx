<%@ WebHandler Language="C#" Class="Examloadlist" %>
//using System;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Text;

public class Examloadlist : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        string json = "{\"Stat\":\"admin\"}";  //默认未登录
        string eid = context.Request["eid"];
        if (LearnSite.Common.CookieHelp.IsTeacherLogin() || LearnSite.Common.CookieHelp.IsManagerLogin())
        {
            string ConnString = ConfigurationManager.ConnectionStrings["SqlServer"].ConnectionString;
            SqlConnection conn = new SqlConnection(ConnString);
            conn.Open();
            string sqlstr = "SELECT exassign,exmaxtime ,exminpro ,exresub FROM  xztexam WHERE (examid =@eid)";
            SqlCommand sqlreadcmd = new SqlCommand(sqlstr, conn);
            sqlreadcmd.Parameters.Add("@eid", SqlDbType.Int);
            sqlreadcmd.Parameters["@eid"].Value = int.Parse(eid);

            try
            {
                SqlDataReader examda = sqlreadcmd.ExecuteReader();
                json = "{\"Stat\":\"zero\"}";

                while (examda.Read())
                {
                    json = "{\"Stat\":\"ok\",\"results\":\"" + examda["exassign"].ToString().Trim()
                            +"\",\"exmaxtime\":\""+examda["exmaxtime"].ToString().Trim()
                            +"\",\"exminpro\":\"" +examda["exminpro"].ToString().Trim()
                            + "\",\"exresub\":\""+examda["exresub"].ToString().Trim()+"\"}";
                }
            }
            catch //(Exception error)   //error.ToString()
            {
                json = "{\"Stat\":\"dberror\"}";    //context.Response.Write(error.ToString());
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