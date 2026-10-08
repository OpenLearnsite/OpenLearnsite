<%@ WebHandler Language="C#" Class="Setrandloadset" %>
using System.Web;
using System.Data.SqlClient;
using System.Configuration;

public class Setrandloadset : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        string json = "{\"Stat\":\"nlogin\"}";
        if (LearnSite.Common.CookieHelp.IsTeacherLogin() || LearnSite.Common.CookieHelp.IsManagerLogin())
        {
            //LearnSite.Model.TeaCook tcook = new LearnSite.Model.TeaCook();
            string layer = "0";
            if (LearnSite.Common.CookieHelp.IsManagerLogin())
            {
                layer = "1";  //管理员权限
            }

            string ConnString = ConfigurationManager.ConnectionStrings["SqlServer"].ConnectionString;
            SqlConnection conn = new SqlConnection(ConnString);
            string sqlcmd = @"IF NOT EXISTs (SELECT * FROM xztsysset WHERE setname='XztRand')
                                    INSERT INTO xztsysset   (setname,setdata)  VALUES   ('XztRand','0|0|0')
                                SELECT setdata FROM xztsysset WHERE setname='XztRand' ";
            SqlCommand sqlreadcmd = new SqlCommand(sqlcmd, conn);
            conn.Open();
            try
            {
                SqlDataReader syssetda = sqlreadcmd.ExecuteReader();
                while (syssetda.Read())
                {
                    json = "{\"Stat\":\"ok\",\"data\":\"" + syssetda["setdata"].ToString().Trim() 
                            + "\",\"layer\":\"" +layer + "\"}";
                }
            }
            catch
            {
                json = "{\"Stat\":\"dberror\"}";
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