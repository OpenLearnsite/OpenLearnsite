<%@ WebHandler Language="C#" Class="Analloadexamqu" %>
using System;
using System.Web;
using System.Data.SqlClient;
using System.Configuration;

//返回指定题号选择题内容
public class Analloadexamqu : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "text/plain";
        string json = "{\"Stat\":\"admin\"}";
        if (LearnSite.Common.CookieHelp.IsTeacherLogin() || LearnSite.Common.CookieHelp.IsManagerLogin())
        {
            //LearnSite.Model.TeaCook tcook = new LearnSite.Model.TeaCook();

            string examdata = context.Request["examdata"];
            json = "{\"Stat\":\"ok\",\"results\":\"" + examdata + "\"}";
            string ConnString = ConfigurationManager.ConnectionStrings["SqlServer"].ConnectionString;
            SqlConnection conn = new SqlConnection(ConnString);
            string sqlcmd = "SELECT xztid, xztques, xztqa, xztqb, xztqc, xztqd, xztansw ,xztmode,xztlayer " +
                "FROM xztquesdb  WHERE  xztid in (" + examdata + ") Order By unitid, xztid";
            SqlCommand sqlreadcmd = new SqlCommand(sqlcmd, conn);
            conn.Open();
            SqlDataReader unitda = sqlreadcmd.ExecuteReader();
            int qucount = 0;
            string results = "";
            json = "{\"Stat\":\"ok\"";
            //json = "{\"a\":\"aa\",\"b\":\"" + bbb+ "\",\"c\":\"" + ccc + "\"}";
            while (unitda.Read())
            {
                qucount++;
                results += "<div id='divexamqu" + unitda["xztid"].ToString().Trim() + "' data-qumode='"
                        + unitda["xztmode"].ToString().Trim() + "'  data-qul='"
                        + unitda["xztlayer"].ToString().Trim() + "'><p>【"
                        + (unitda["xztmode"].ToString().Trim() == "1" ? "单选" : "复选")+"】("
                        + unitda["xztid"].ToString().Trim() + ")："
                        + unitda["xztques"].ToString().Trim()
                    + "<p>A：" + unitda["xztqa"].ToString().Trim() + "<p>B：" + unitda["xztqb"].ToString().Trim()
                    + "<p>C：" + unitda["xztqc"].ToString().Trim() + "<p>D：" + unitda["xztqd"].ToString().Trim()
                    + "<p>答案：" + unitda["xztansw"].ToString().Trim() + "<hr></div>";
            }
            conn.Close();
            results = results.ToString().Trim().Replace("\"", "\\\"");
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