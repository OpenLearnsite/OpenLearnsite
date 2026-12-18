<%@ WebHandler Language="C#" Class="Examloadthis" %>
using System;
using System.Web;
using System.Data.SqlClient;
using System.Configuration;

public class Examloadthis : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "text/plain";
        string json = "{\"Stat\":\"admin\"}";
        if (LearnSite.Common.CookieHelp.IsTeacherLogin() || LearnSite.Common.CookieHelp.IsManagerLogin())
        {
            LearnSite.Model.TeaCook tcook = new LearnSite.Model.TeaCook();

            string examtid = context.Request["id"];
            string ConnString = ConfigurationManager.ConnectionStrings["SqlServer"].ConnectionString;
            SqlConnection conn = new SqlConnection(ConnString);

            //exsource：0=旧数据(xztquesdb.xztid) 1=新数据(ExamQuestion.QuestionId)，未迁移时按 0 处理
            bool hasExsource = LearnSite.DBUtility.DbHelperSQL.ColumnExists("xztexam", "exsource");
            //exshowmode：0=学生端记准确率 1=学生端计分（每题等权，数值相同）
            bool hasShowmode = LearnSite.DBUtility.DbHelperSQL.ColumnExists("xztexam", "exshowmode");
            //exquscore：逐题分值 JSON（{"题号":分值}），未设置的题不计分
            bool hasQuscore = LearnSite.DBUtility.DbHelperSQL.ColumnExists("xztexam", "exquscore");
            //exshowanswer：1=交卷后显示答案与对错 0=只显示成绩；exreview：1=允许学生回看答卷
            bool hasShowanswer = LearnSite.DBUtility.DbHelperSQL.ColumnExists("xztexam", "exshowanswer");
            bool hasReview = LearnSite.DBUtility.DbHelperSQL.ColumnExists("xztexam", "exreview");
            string extraCols = (hasShowmode ? ",ISNULL(exshowmode,0) as exshowmode" : "")
                + (hasQuscore ? ",ISNULL(exquscore,'') as exquscore" : "")
                + (hasShowanswer ? ",ISNULL(exshowanswer,1) as exshowanswer" : "")
                + (hasReview ? ",ISNULL(exreview,0) as exreview" : "");
            string sqlcmd = hasExsource
                ? "SELECT examid,title,exunit,examdata,ISNULL(exsource,0) as exsource" + extraCols
                    + " FROM xztexam  WHERE isdel=0 and examid = " + examtid
                : "SELECT examid,title,exunit,examdata" + extraCols
                    + " FROM xztexam  WHERE isdel=0 and examid = " + examtid;

            SqlCommand sqlreadcmd = new SqlCommand(sqlcmd, conn);
            conn.Open();
            SqlDataReader readda = sqlreadcmd.ExecuteReader();
            json = "{\"Stat\":\"zero\"}";   //json = "{\"a\":\"aa\",\"b\":\"" + bbb+ "\",\"c\":\"" + ccc + "\"}";
            while (readda.Read())
            {
                json = "{\"Stat\":\"ok\"";
                json += ",\"title\":\"" + readda["title"].ToString().Trim().Replace("\"", "\\\"")
                        +"\",\"unit\":\"" + readda["exunit"].ToString().Trim()
                    + "\",\"examdata\":\"" + readda["examdata"].ToString().Trim() ;
                if (hasExsource)
                {
                    json += "\",\"exsource\":\"" + readda["exsource"].ToString().Trim();
                }
                if (hasShowmode)
                {
                    json += "\",\"showmode\":\"" + readda["exshowmode"].ToString().Trim();
                }
                if (hasQuscore)
                {
                    json += "\",\"quscore\":\"" + readda["exquscore"].ToString().Trim().Replace("\"", "\\\"");
                }
                if (hasShowanswer)
                {
                    json += "\",\"showanswer\":\"" + (Convert.ToBoolean(readda["exshowanswer"]) ? "1" : "0");
                }
                if (hasReview)
                {
                    json += "\",\"review\":\"" + (Convert.ToBoolean(readda["exreview"]) ? "1" : "0");
                }
                json += "\"}";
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