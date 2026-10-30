<%@ WebHandler Language="C#" Class="Examzquloadall" %>
using System;
using System.Web;
using System.Data.SqlClient;
using System.Configuration;

//返回指定题号试题内容
//mode=bank 时读取平台题库 ExamQuestion（多题型），返回 {Stat:"ok",html:"...",qtype:n}
//未指定 mode 时保持原选择题（xztquesdb）行为，兼容旧试卷。
public class Examzquloadall : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "text/plain";
        string json = "{\"Stat\":\"admin\"}";
        if (LearnSite.Common.CookieHelp.IsTeacherLogin() || LearnSite.Common.CookieHelp.IsManagerLogin())
        {
            string xztid = context.Request["xztid"];

            if (context.Request["mode"] == "bank")
            {
                long qid = 0;
                long.TryParse(xztid, out qid);
                LearnSite.Model.ExamQuestion q = null;
                try { q = new LearnSite.DAL.ExamQuestion().GetQuestionById(qid); }
                catch { q = null; }

                if (q == null)
                {
                    context.Response.Write("{\"Stat\":\"zero\"}");
                    return;
                }
                string html = LearnSite.DBUtility.ExamQuestionRender.RenderPreviewHtml(
                    q.QuestionType, LearnSite.DBUtility.ExamQuestionRender.StemText(q), q.Options, q.Answer, true);
                context.Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(new
                {
                    Stat = "ok",
                    html = html,
                    qtype = q.QuestionType,
                    difficulty = q.Difficulty
                }));
                return;
            }

            LearnSite.Model.TeaCook tcook = new LearnSite.Model.TeaCook();

            string ConnString = ConfigurationManager.ConnectionStrings["SqlServer"].ConnectionString;
            SqlConnection conn = new SqlConnection(ConnString);
            string sqlcmd = "SELECT xztid, xztques, xztqa, xztqb, xztqc, xztqd, xztansw,xztmode  " +
                "FROM xztquesdb  WHERE isdel=0 and xztid = " + xztid;
            SqlCommand sqlreadcmd = new SqlCommand(sqlcmd, conn);
            conn.Open();
            SqlDataReader unitda = sqlreadcmd.ExecuteReader();
            json = "{\"Stat\":\"zero\"}";//json = "{\"a\":\"aa\",\"b\":\"" + bbb+ "\",\"c\":\"" + ccc + "\"}";
            while (unitda.Read())
            {
                json = "{\"Stat\":\"ok\"";
                json += ",  \"ques\":\"" + unitda["xztques"].ToString().Trim().Replace("\"", "\\\"")
                        + "\",\"qa\":\"" + unitda["xztqa"].ToString().Trim().Replace(  "\"", "\\\"")
                        + "\",\"qb\":\"" + unitda["xztqb"].ToString().Trim().Replace(  "\"", "\\\"")
                        + "\",\"qc\":\"" + unitda["xztqc"].ToString().Trim().Replace(  "\"", "\\\"")
                        + "\",\"qd\":\"" + unitda["xztqd"].ToString().Trim().Replace(  "\"", "\\\"")
                        + "\",\"qz\":\"" + unitda["xztansw"].ToString().Trim() 
                        + "\",\"qm\":\"" + unitda["xztmode"].ToString().Trim() ;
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