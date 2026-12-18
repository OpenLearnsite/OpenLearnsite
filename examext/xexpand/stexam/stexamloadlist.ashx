<%@ WebHandler Language="C#" Class="stexamloadlist" %>
using System;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Text;

public class stexamloadlist : IHttpHandler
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
            string Sgrade = cook.Sgrade.ToString().Trim();  //年级、班级、姓名
            string Sclass = cook.Sclass.ToString().Trim();
            string strgc = Sgrade + "." + Sclass + ",";     //年级.班级，是否被指派可练习
            string mySnum = cook.Snum;  //学生登录账号，学号应该唯一，平台可能重新导入学生，自增hid会变and testbh=1
            //exreview：1=允许回看答卷（未执行迁移时按 0 处理）
            bool hasReview = LearnSite.DBUtility.DbHelperSQL.ColumnExists("xztexam", "exreview");
            string sqlstr = "SELECT a.examid, a.title,a.exunit,a.exresub,b.testcj,b.testbh,"
                    + (hasReview ? "ISNULL(a.exreview,0) as exreview " : "0 as exreview ")
                    + "FROM xztexam AS a LEFT OUTER JOIN "
                    + "  (select examid,testcj,testbh,testdate FROM xztstscore where stid=" + mySnum + "  ) AS b  "
                    + "  ON  a.examid = b.examid  "
                    + "WHERE (a.exassign LIKE '%" + strgc + "%') AND (isdel=0) ORDER BY exunit,examid,testbh";

            SqlCommand sqlreadcmd = new SqlCommand(sqlstr, conn);
            SqlDataReader examsda = sqlreadcmd.ExecuteReader();
            try
            {
                string examstr = "";
                string tmpstr = "";
                int imgcount = 0;
                while (examsda.Read())
                {
                    tmpstr += examsda["examid"].ToString().Trim() + "," + examsda["title"].ToString().Trim() + ","
                            + examsda["exunit"].ToString().Trim() + "," + examsda["exresub"].ToString() + ","
                             + examsda["testcj"].ToString().Trim() + "," + examsda["testbh"].ToString().Trim() + ","
                             + (Convert.ToBoolean(examsda["exreview"]) ? "1" : "0");
                    examstr += tmpstr + "|";
                    tmpstr = "";
                    imgcount++;
                }
                examsda.Close();

                conn.Close();
                if (imgcount > 0)
                {
                    json = "{ \"Stat\":\"ok\",\"examcount\":\"" + imgcount.ToString()
                            + "\",\"examdata\":\"" + examstr.Remove(examstr.Length - 1, 1) + "\"}";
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