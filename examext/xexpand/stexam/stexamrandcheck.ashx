<%@ WebHandler Language="C#" Class="stexamrandcheck" %>
using System;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Text;

public class stexamrandcheck : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        string json = "{\"Stat\":\"stlogin\"}";  //学生登录
        if (LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            string ConnString = ConfigurationManager.ConnectionStrings["SqlServer"].ConnectionString;
            SqlConnection conn = new SqlConnection(ConnString);
            conn.Open();

            string sqlstr = @"IF NOT EXISTs (SELECT * FROM xztsysset WHERE setname='XztRand')
                                    INSERT INTO xztsysset   (setname,setdata)  VALUES   ('XztRand','0|0|0')
                              SELECT setdata FROM xztsysset WHERE setname='XztRand'
                            ";

            SqlCommand sqlreadcmd = new SqlCommand(sqlstr, conn);
            try
            {
                SqlDataReader syssetda = sqlreadcmd.ExecuteReader();
                while (syssetda.Read())
                {
                    json = "{\"Stat\":\"ok\",\"data\":\"" + syssetda["setdata"].ToString().Trim() + "\"}";
                }
                syssetda.Close();
                conn.Close();
            }
            catch (Exception error)   //error.ToString()
            {
                json = "{\"Stat\":\"dberror\"}"; context.Response.Write(error.ToString());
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