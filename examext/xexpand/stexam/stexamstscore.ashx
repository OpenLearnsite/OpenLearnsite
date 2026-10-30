<%@ WebHandler Language="C#" Class="stexamstscore" %>
using System;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Text;

public class stexamstscore : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        string json = "{\"Stat\":\"stlogin\"}";  //学生登录
        if (LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            string ConnString = ConfigurationManager.ConnectionStrings["SqlServer"].ConnectionString;
            SqlConnection conn = new SqlConnection(ConnString);
            conn.Open();

            LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
            string mySnum = cook.Snum;  //学生登录账号、班级
            string mygc = cook.Sgrade.ToString().Trim() + "." + cook.Sclass.ToString().Trim();

            string sqlstr = @"
                select title, testcj, examid, testbh, ISNULL(testdate,'N') as testdate ,examdata,exminpro  from 
                (   SELECT ISNULL(e.title,'-') as title, s.testcj, s.examid, s.testbh, 
                        CONVERT(varchar(100), s.testdate, 20) as testdate ,s.examdata,e.exminpro
                    FROM  xztstscore AS s LEFT OUTER JOIN xztexam AS e ON s.examid = e.examid 
                    WHERE   s.stid = " + mySnum + @"  
                 union
                   SELECT  title, s.testcj, s.examid, s.testbh, 
                            CONVERT(varchar(100), s.testdate, 20) as testdate ,s.examdata,e.exminpro
                    FROM   (select * from  xztexam where exassign LIKE '%" + mygc + @"%' ) AS e  left  OUTER JOIN
                        (select * from  xztstscore WHERE  stid = " + mySnum + @" )  AS s ON  e.examid =s.examid 
	            ) allcj	    ORDER BY  testdate DESC,examid, testbh ";

            SqlCommand sqlreadcmd = new SqlCommand(sqlstr, conn);
            SqlDataReader esda = sqlreadcmd.ExecuteReader();
            try
            {
                string examstr = "";
                string tmpstr = "";
                int escount = 0;//int qucount = 0;
                while (esda.Read())
                {
                    tmpstr += esda["title"].ToString().Trim() + ","
                            + esda["testcj"].ToString().Trim() + "," + esda["examid"].ToString() + ","
                             + esda["testbh"].ToString().Trim() + "," + esda["testdate"].ToString() + ","
                             + esda["examdata"].ToString().Replace(",", ":").Replace("|", ",").Trim() + ","
                             + esda["exminpro"].ToString().Trim();
                    examstr += tmpstr + "|";
                    tmpstr = "";
                    escount++;
                }
                esda.Close();

                conn.Close();
                if (escount > 0)
                {
                    json = "{ \"Stat\":\"ok\",\"escount\":\"" + escount.ToString()
                            + "\",\"esdata\":\"" + examstr.Remove(examstr.Length - 1, 1) + "\"}";
                }
                else { json = "{\"Stat\":\"zero\"}"; }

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