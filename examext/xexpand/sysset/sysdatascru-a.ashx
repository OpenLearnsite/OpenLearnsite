<%@ webhandler language="C#" class="Sysdatascru" %>
using System;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public class Sysdatascru : IHttpHandler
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
            string val = context.Request["val"];
            string ConnString = ConfigurationManager.ConnectionStrings["SqlServer"].ConnectionString;
            SqlConnection conn = new SqlConnection(ConnString);
            string sqlcmd = "";
            switch (val)
                {  case "sqd":
                   case "srd":
                   case "qul":
                      json = "{\"Stat\":\"ok\"}"; 
                      break;
                   case "sed":
                   case "exp":
                        sqlcmd="SELECT examid, title FROM xztexam ORDER BY examid DESC";
                        SqlCommand sqlreadcmd = new SqlCommand(sqlcmd, conn);
                        conn.Open();
                        SqlDataReader examsda = sqlreadcmd.ExecuteReader();
                        try
                        {
                            string examstr = "";
                            string tmpstr = "";
                            int icount = 0;
                            while (examsda.Read())
                            {
                                tmpstr += examsda["examid"].ToString().Trim() + "," + examsda["title"].ToString().Trim();
                                examstr += tmpstr + "|";
                                tmpstr = "";
                                icount++;
                            }
                            examsda.Close();
                            conn.Close();
                            if (icount > 0)
                            {
                                json = "{ \"Stat\":\"ok\",\"examcount\":\"" + icount.ToString()
                                        + "\",\"examdata\":\"" + examstr.Remove(examstr.Length - 1, 1) + "\"}";
                            }
                            else { json =  "{\"Stat\":\"ok\",\"examcount\":\" 0 \"}"; }

                        }
                        catch  //(Exception ee)
                        {
                            json = "{\"Stat\":\"dberror\"}"; //context.Response.Write(ee.ToString());
                    
                        }
                        conn.Close();
                        break;
                   case "pic": 
                        sqlcmd="SELECT imgid, imgfile FROM xztimgdb ORDER BY imgdate DESC";
                        SqlCommand sqlreadcmdb = new SqlCommand(sqlcmd, conn);
                        conn.Open();
                        SqlDataReader picsda = sqlreadcmdb.ExecuteReader();
                        try
                        {
                            string picstr = "";
                            string ptmpstr = "";
                            int imgcount = 0;
                            while (picsda.Read())
                            {
                                ptmpstr += picsda["imgid"].ToString().Trim() + "," + picsda["imgfile"].ToString().Trim();
                                picstr += ptmpstr + "|";
                                ptmpstr = "";
                                imgcount++;
                            }
                            picsda.Close();
                            conn.Close();
                            if (imgcount > 0)
                            {
                                json = "{ \"Stat\":\"ok\",\"imgcount\":\"" + imgcount.ToString()
                                        + "\",\"imgdata\":\"" + picstr.Remove(picstr.Length - 1, 1) + "\"}";
                            }
                            else { json = "{\"Stat\":\"ok\",\"imgcount\":\" 0 \"}"; }

                        }
                        catch  //(Exception ee)
                        {
                            json = "{\"Stat\":\"dberror\"}"; //context.Response.Write(ee.ToString());
                    
                        }
                        break;
                   default: json = "{\"Stat\":\"Error\"}";break;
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