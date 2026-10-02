<%@ WebHandler Language="C#" Class="Setrandsaveset" %>
using System;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public class Setrandsaveset : IHttpHandler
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
            //LearnSite.Model.TeaCook tcook = new LearnSite.Model.TeaCook();
            string rnum = context.Request["rnum"];
            try { int i = Int32.Parse(rnum); }
            catch { context.Response.Write("{\"Stat\":\"invalid\"}"); return; }
            string rtime = context.Request["rtime"];
            try { int i = Int32.Parse(rtime); }
            catch { context.Response.Write("{\"Stat\":\"invalid\"}"); return; }
            string minpro = context.Request["minpro"];
            try { int i = Int32.Parse(minpro); }
            catch { context.Response.Write("{\"Stat\":\"invalid\"}"); return; }

            string ConnString = ConfigurationManager.ConnectionStrings["SqlServer"].ConnectionString;
            SqlConnection conn = new SqlConnection(ConnString);
            string sqlcmd = @"IF NOT EXISTs (SELECT * FROM xztsysset WHERE setname='XztRand')
                                    INSERT INTO xztsysset   (setname,setdata)  VALUES   ('XztRand','0|0|0') 
                              ELSE UPDATE xztsysset  SET setdata=@setdata  WHERE setname='XztRand'
                            ";
            SqlCommand sqlsetcmd = new SqlCommand(sqlcmd, conn);
            sqlsetcmd.Parameters.Add("@setdata", SqlDbType.NChar, 20);
            sqlsetcmd.Parameters["@setdata"].Value = rnum + "|" + rtime + "|" + minpro;
            conn.Open();
            try
            {
                sqlsetcmd.ExecuteNonQuery();
                json = "{\"Stat\":\"ok\"}";

            }
            catch  //(Exception ee)
            {
                json = "{\"Stat\":\"dberror\"}"; //context.Response.Write(ee.ToString());
                    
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