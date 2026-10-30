<%@ WebHandler Language="C#" Class="Analclassexamlist" %>
using System;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Text;

public class Analclassexamlist : IHttpHandler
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
            string strgc = context.Request["gc"];
            string strg = strgc.Substring(0, strgc.IndexOf("."));
            string strc = strgc.Substring(strgc.IndexOf(".") + 1);

            LearnSite.Model.MngCook mcook = new LearnSite.Model.MngCook();
            hid = mcook.Hid;
            //examid, title ,exassign  指派试卷+已有成绩试卷，union自动拼接去重
            sqlstr = @" SELECT examid, title ,exassign FROM  xztexam WHERE ( exassign LIKE '%" + strgc + ",%') AND (isdel=0) ";
            sqlstr += @" union SELECT examid, title, exassign 
                            FROM (SELECT e.examid, s.stid, s.testcj, e.title, e.exassign
                                      FROM xztstscore AS s 
                                            INNER JOIN xztexam AS e ON s.examid = e.examid 
                                            INNER JOIN Students AS t ON s.stid = t.Snum
                                      WHERE  t.Sgrade = " + strg + " AND t.Sclass = " + strc + @") AS z
                            ORDER BY examid ";

            SqlCommand sqlreadcmd = new SqlCommand(sqlstr, conn);
            SqlDataReader examsda = sqlreadcmd.ExecuteReader();
            try
            {
                string examstr = "";
                string tmpstr = "";
                int examcount = 0;
                while (examsda.Read())
                {
                    tmpstr += examsda["examid"].ToString().Trim() + "," + examsda["title"].ToString().Trim() + ",";
                    tmpstr += examsda["exassign"].ToString().Trim().Replace(",", "-");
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
            catch  //(Exception error)   //error.ToString()
            {
                json = "{\"Stat\":\"dberror\"}"; //context.Response.Write(error.ToString());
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