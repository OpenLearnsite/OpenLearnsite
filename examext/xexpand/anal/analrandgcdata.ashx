<%@ WebHandler Language="C#" Class="Analrandgcdata" %>
//using System;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

//返回指定班级随机练习数据
public class Analrandgcdata : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "text/plain";
        string json = "{\"Stat\":\"admin\"}";
        if (LearnSite.Common.CookieHelp.IsTeacherLogin() || LearnSite.Common.CookieHelp.IsManagerLogin())
        {
            string gc = context.Request["gc"];
            string sgrade = gc.Substring(0, gc.IndexOf("."));
            string sclass = gc.Substring(gc.IndexOf(".") + 1);
            string tjs = context.Request["rs"];
            if (tjs == "3" || tjs == "5" || tjs == "10") {; }
            else { tjs = "99999"; }
            //context.Response.Write(sgrade);//context.Response.Write(sclass);
            //json = "{\"Stat\":\"ok\",\"results\":\"" + gc + "\"}";
            string ConnString = ConfigurationManager.ConnectionStrings["SqlServer"].ConnectionString;
            SqlConnection conn = new SqlConnection(ConnString);
            string sqlcmd = @"
                SELECT s.Snum,Sname, x.testcj, x.examdata FROM Students AS s LEFT OUTER JOIN
                   (SELECT   stid, examid, testdate, testcj, examdata ,
                       ROW_NUMBER() OVER( PARTITION  BY stid ORDER BY testdate desc ) as rowid 
                    FROM xztstscore WHERE examid = 0 ) AS x   
                ON s.Snum = x.stid 
                WHERE s.Sgrade = @sgrade AND s.Sclass = @sclass AND  ( rowid <=@tjs OR rowid is null)
                ORDER BY Snum, x.testdate DESC";

            if (gc=="0.0")
            {
              sqlcmd = @"
                SELECT s.rgrade,s.rclass, Snum,Sname, testcj, examdata FROM 
	                (SELECT   r.Rgrade, r.Rclass,x.Snum,  x.Sname FROM      Students AS x 
		            LEFT OUTER JOIN Room AS r ON x.Sgrade = r.Rgrade AND x.Sclass = r.Rclass) AS s 
                LEFT OUTER JOIN
	                (SELECT stid, testdate, testcj, examdata ,
			                ROW_NUMBER() OVER( PARTITION  BY stid ORDER BY testdate desc ) as rowid 
		                FROM xztstscore WHERE examid = 0 ) AS y   
                ON Snum = y.stid    WHERE s.Rgrade is null  ORDER BY Snum";
            }
            SqlCommand sqlreadcmd = new SqlCommand(sqlcmd, conn);
            sqlreadcmd.Parameters.Add("@sgrade", SqlDbType.Int);
            sqlreadcmd.Parameters["@sgrade"].Value = int.Parse(sgrade);
            sqlreadcmd.Parameters.Add("@sclass", SqlDbType.Int);
            sqlreadcmd.Parameters["@sclass"].Value = int.Parse(sclass);
            sqlreadcmd.Parameters.Add("@tjs", SqlDbType.Int);
            sqlreadcmd.Parameters["@tjs"].Value = int.Parse(tjs);
            conn.Open();
            SqlDataReader randda = sqlreadcmd.ExecuteReader();
            int qucount = 0;
            string results = "";
            json = "{\"Stat\":\"ok\"";
            //json = "{\"a\":\"aa\",\"b\":\"" + bbb+ "\",\"c\":\"" + ccc + "\"}";
            while (randda.Read())
            {
                qucount++;
                results += randda["Snum"].ToString().Trim() + "," + randda["Sname"].ToString().Trim() + "," + randda["testcj"].ToString().Trim()
                    + "," + randda["examdata"].ToString().Trim().Replace("|", "-") + "|";
            }
            conn.Close();
            if (qucount > 0) { json += ",\"results\":\"" + results.Substring(0, results.Length - 1) + "\"}"; }
            else { json = "{\"Stat\":\"zero\"}"; };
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