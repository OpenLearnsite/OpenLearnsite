<%@ WebHandler Language="C#" Class="Analrandgcdatapur" %>
using System;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

//清理指定班级随机N天前练习数据
public class Analrandgcdatapur : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "text/plain";
        string json = "{\"Stat\":\"admin\"}";
        if (LearnSite.Common.CookieHelp.IsTeacherLogin() || LearnSite.Common.CookieHelp.IsManagerLogin())
        {
            string days = context.Request["days"];
            string stlist = context.Request["stlist"];
            string gc = context.Request["gc"];

            stlist = stlist.Replace("|", ",");
            string sgrade = gc.Substring(0, gc.IndexOf("."));
            string sclass = gc.Substring(gc.IndexOf(".") + 1);

            string ConnString = ConfigurationManager.ConnectionStrings["SqlServer"].ConnectionString;
            SqlConnection conn = new SqlConnection(ConnString);
            string sqlstr = "DELETE FROM xztstscore " +
                " WHERE  stid IN (" + stlist + ")  AND examid = 0 AND testdate < GETDATE() - " + days;

            if (LearnSite.Common.CookieHelp.IsTeacherLogin())
            {
                LearnSite.Model.TeaCook tcook = new LearnSite.Model.TeaCook();
                int Rhid = tcook.Hid; //context.Response.Write(Rhid);  //自增ID
                sqlstr = "if  exists (select *  FROM Room where Rgrade= "+sgrade +" and Rclass= "+sclass 
                        +" and rhid= "+ Rhid.ToString() + " )   begin   " 
                        + sqlstr + " end";
            }

            SqlCommand sqlcmd = new SqlCommand(sqlstr, conn);
            try
            {
                conn.Open();
                sqlcmd.ExecuteNonQuery();
                conn.Close();
                json = "{\"Stat\":\"ok\"}";
            }
            catch (Exception ee) //
            {
                json = "{\"Stat\":\"dberror\"}";
                //context.Response.Write(ee.ToString());//
                return;
            }
            finally { conn.Close(); }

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