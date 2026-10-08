<%@ WebHandler Language="C#" Class="Examloadgrad" %>
using System;
using System.Web;
using System.Data.SqlClient;
using System.Configuration;

public class Examloadgrad : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "text/plain";
        string json = "{\"Stat\":\"admin\"}";
        if (LearnSite.Common.CookieHelp.IsTeacherLogin() || LearnSite.Common.CookieHelp.IsManagerLogin())
        {
            int layer = 0; int rhid = 0;
            if (LearnSite.Common.CookieHelp.IsManagerLogin())
            {
                layer = 1;
            }
            else if (LearnSite.Common.CookieHelp.IsTeacherLogin())
            {
                LearnSite.Model.TeaCook tcook = new LearnSite.Model.TeaCook();
                rhid = tcook.Hid;layer = 0;
            }

            string examtid = context.Request["id"];
            string ConnString = ConfigurationManager.ConnectionStrings["SqlServer"].ConnectionString;
            SqlConnection conn = new SqlConnection(ConnString);
            //班级ID、教师ID、年级、班级
            string sqlcmd = "SELECT Rid,Rhid,Rgrade,Rclass FROM Room ORDER BY Rgrade, Rclass";
            SqlCommand sqlreadcmd = new SqlCommand(sqlcmd, conn);
            conn.Open();
            SqlDataReader readda = sqlreadcmd.ExecuteReader();
            json = "{\"Stat\":\"zero\"}";
            int gccounts = 0;
            string gcstr = "";
            while (readda.Read())
            {
                gcstr += readda["Rid"].ToString().Trim() + "," + readda["Rhid"].ToString().Trim() + ","
                        + readda["Rgrade"].ToString().Trim() + "," + readda["Rclass"].ToString().Trim()
                        + "," + (readda["Rhid"].ToString().Trim() == rhid.ToString() ? 1 : 0) + "|";
                gccounts++;
            }
            if (gccounts > 0)
            {
                json = "{\"Stat\":\"ok\",\"Layer\":\"" + layer + "\",\"results\":\"" + gcstr.Substring(0, gcstr.Length - 1) + "\"}";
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