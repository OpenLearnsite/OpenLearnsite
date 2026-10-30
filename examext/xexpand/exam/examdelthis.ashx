<%@ WebHandler Language="C#" Class="Examdelthis" %>
using System;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public class Examdelthis : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "text/plain";
        string json = "{\"Stat\":\"admin\"}";
        if (LearnSite.Common.CookieHelp.IsTeacherLogin() || LearnSite.Common.CookieHelp.IsManagerLogin())
        {
            string examtid = context.Request["eid"];
            string ConnString = ConfigurationManager.ConnectionStrings["SqlServer"].ConnectionString;
            SqlConnection conn = new SqlConnection(ConnString);
            conn.Open();

            int hid = -1;
            string sqlstr = "";
            if (LearnSite.Common.CookieHelp.IsManagerLogin())
            {
                LearnSite.Model.MngCook mcook = new LearnSite.Model.MngCook();
                hid = mcook.Hid;
                sqlstr = "UPDATE  xztexam SET isdel = 1  WHERE (examid = @examid)";
                //"DELETE FROM xztexam WHERE (examid = @examid)";

            }
            else if (LearnSite.Common.CookieHelp.IsTeacherLogin())
            {
                LearnSite.Model.TeaCook tcook = new LearnSite.Model.TeaCook();
                hid = tcook.Hid;      //teacher
                sqlstr = "UPDATE  xztexam SET isdel = 1  WHERE examid = @examid AND excreator = " + hid;
            }

            string examid = context.Request["eid"];
            SqlCommand sqlcmd = new SqlCommand(sqlstr, conn);

            sqlcmd.Parameters.Add("@examid", SqlDbType.Int);
            sqlcmd.Parameters["@examid"].Value = int.Parse(examid);

            //sqlcmd.Parameters.Add("@hid", SqlDbType.Int);
            //sqlcmd.Parameters["@hid"].Value = hid;

            json = "{\"Stat\":\"zero\"}";
            try
            {
                int runrow = sqlcmd.ExecuteNonQuery();
                if (runrow == 1) json = "{\"Stat\":\"ok\"}";
                conn.Close();
            }
            catch (Exception error)   //error.ToString()
            {
                json = "{\"Stat\":\"dberror\"}";//  
                context.Response.Write(error.ToString());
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