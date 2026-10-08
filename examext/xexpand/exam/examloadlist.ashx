<%@ WebHandler Language="C#" Class="Examloadlist" %>
using System;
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
        if (LearnSite.Common.CookieHelp.IsTeacherLogin() || LearnSite.Common.CookieHelp.IsManagerLogin())
        {
            string ConnString = ConfigurationManager.ConnectionStrings["SqlServer"].ConnectionString;
            SqlConnection conn = new SqlConnection(ConnString);
            conn.Open();
            string sqlstr = "";

            int hid = -1;
            if (LearnSite.Common.CookieHelp.IsManagerLogin())
            {
                LearnSite.Model.MngCook mcook = new LearnSite.Model.MngCook();
                hid = mcook.Hid;
                sqlstr = "SELECT examid,title,CONVERT(varchar(10),exdate,111) as edate,exunit,exrange,exassign FROM xztexam WHERE (isdel = 0)  ORDER BY examid DESC";

            }
            else if (LearnSite.Common.CookieHelp.IsTeacherLogin())
            {
                LearnSite.Model.TeaCook tcook = new LearnSite.Model.TeaCook();
                hid = tcook.Hid;         //teacher,仅编辑处理自己的试卷
                sqlstr = "SELECT examid,title,CONVERT(varchar(10),exdate,111) as edate,exunit,exrange,exassign FROM xztexam WHERE ((excreator="
                        + hid + ") OR (exrange = 0 )) AND (isdel = 0)  ORDER BY exunit";
            }

            SqlCommand sqlreadcmd = new SqlCommand(sqlstr, conn);
            //sqlreadcmd.Parameters.Add("@hid", SqlDbType.Int);
            //sqlreadcmd.Parameters["@hid"].Value = hid;


            SqlDataReader examsda = sqlreadcmd.ExecuteReader();
            try
            {
                string examstr = "";
                string tmpstr = "";
                int examcount = 0;
                while (examsda.Read())
                {
                    tmpstr += examsda["examid"].ToString().Trim() + "," + examsda["title"].ToString().Trim() + ",";
                    tmpstr += examsda["edate"].ToString() + "," + examsda["exunit"].ToString().Trim() + ",";
                    tmpstr += examsda["exrange"].ToString().Trim() + "," + examsda["exassign"].ToString().Trim().Replace(",", "-");

                    examstr += tmpstr + "|";
                    tmpstr = "";
                    examcount++;
                }
                examsda.Close();
                conn.Close();
                if (examcount == 0) { json = "{ \"Stat\":\"zero\" }"; }
                else
                {
                    json = "{ \"Stat\":\"ok\",\"examcount\":\"" + examcount.ToString()
                      + "\",\"examdata\":\"" + examstr.Remove(examstr.Length - 1, 1) + "\"}";
                }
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