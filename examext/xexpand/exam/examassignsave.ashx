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
            // eid: $eid, maxtime: $exammaxtime, minpro: $examminpro, resub: $resubmit,
            //assigner: $assigner, r: $rnt
            string assigner = context.Request["assigner"];
            string examid = context.Request["eid"];
            string exmaxtime = context.Request["maxtime"];
            string exminpro = context.Request["minpro"];
            string exresub = context.Request["resub"];

            string sqlstr = "UPDATE xztexam SET exassign=@assigner,exmaxtime=@exmaxtime,exminpro=@exminpro,exresub=@exresub WHERE (examid =@examid)";
            SqlCommand sqlcmd = new SqlCommand(sqlstr, conn);

            sqlcmd.Parameters.Add("@assigner", SqlDbType.NChar, 800);
            sqlcmd.Parameters.Add("@examid", SqlDbType.Int);
            sqlcmd.Parameters.Add("@exmaxtime", SqlDbType.Int);
            sqlcmd.Parameters.Add("@exminpro", SqlDbType.Int);
            sqlcmd.Parameters.Add("@exresub", SqlDbType.Int);

            sqlcmd.Parameters["@assigner"].Value = assigner;
            sqlcmd.Parameters["@examid"].Value = int.Parse(examid);
            sqlcmd.Parameters["@exmaxtime"].Value = int.Parse(exmaxtime);
            sqlcmd.Parameters["@exminpro"].Value = (int.Parse(exminpro) < 50 ? 50 : int.Parse(exminpro));
            sqlcmd.Parameters["@exresub"].Value = (int.Parse(exresub) > 1 ? 1 : int.Parse(exresub));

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