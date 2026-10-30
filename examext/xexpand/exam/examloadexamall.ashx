<%@ WebHandler Language="C#" Class="Examloadexamall" %>
using System;
using System.Web;
using System.Data.SqlClient;
using System.Configuration;
using System.Text;

//返回指定题号试题内容（试卷预览区批量渲染）
//mode=bank 时读取平台题库 ExamQuestion（多题型），按题号顺序渲染为 div#divexamqu{id}
//未指定 mode 时保持原选择题（xztquesdb）行为，兼容旧试卷。
public class Examloadexamall : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "text/plain";
        string json = "{\"Stat\":\"admin\"}";
        if (LearnSite.Common.CookieHelp.IsTeacherLogin() || LearnSite.Common.CookieHelp.IsManagerLogin())
        {
            string examdata = context.Request["examdata"];

            if (context.Request["mode"] == "bank")
            {
                StringBuilder results = new StringBuilder();
                int qucount = 0;
                string[] idarr = (examdata ?? "").Split(',');
                foreach (string sid in idarr)
                {
                    long qid = 0;
                    if (!long.TryParse(sid.Trim(), out qid) || qid <= 0) continue;
                    LearnSite.Model.ExamQuestion q = null;
                    try { q = new LearnSite.DAL.ExamQuestion().GetQuestionById(qid); }
                    catch { q = null; }
                    if (q == null) continue;
                    qucount++;
                    results.Append("<div id='divexamqu").Append(qid.ToString()).Append("'>")
                        .Append(LearnSite.DBUtility.ExamQuestionRender.RenderPreviewHtml(
                            q.QuestionType, LearnSite.DBUtility.ExamQuestionRender.StemText(q), q.Options, q.Answer, true))
                        .Append("</div>");
                }
                if (qucount > 0)
                {
                    context.Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(new
                    {
                        Stat = "ok",
                        results = results.ToString()
                    }));
                }
                else
                {
                    context.Response.Write("{\"Stat\":\"zero\"}");
                }
                return;
            }

            LearnSite.Model.TeaCook tcook = new LearnSite.Model.TeaCook();

            json = "{\"Stat\":\"ok\",\"results\":\"" + examdata + "\"}";
            string ConnString = ConfigurationManager.ConnectionStrings["SqlServer"].ConnectionString;
            SqlConnection conn = new SqlConnection(ConnString);
            string sqlcmd = "SELECT xztid, xztques, xztqa, xztqb, xztqc, xztqd, xztansw,xztmode  " +
                "FROM xztquesdb  WHERE isdel=0 and xztid in (" + examdata + ")";
            SqlCommand sqlreadcmd = new SqlCommand(sqlcmd, conn);
            conn.Open();
            SqlDataReader unitda = sqlreadcmd.ExecuteReader();
            int qucount2 = 0;
            string results2 = "";
            json = "{\"Stat\":\"ok\"";
            //json = "{\"a\":\"aa\",\"b\":\"" + bbb+ "\",\"c\":\"" + ccc + "\"}";
            while (unitda.Read())
            {   
                qucount2++;
                results2 += "<div id='divexamqu" + unitda["xztid"].ToString().Trim() + "'><p>" 
                        + (unitda["xztmode"].ToString().Trim()=="1"?"【单选】" : "【复选】")+ unitda["xztques"].ToString().Trim()
                    + "<p>A：" + unitda["xztqa"].ToString().Trim() + "<p>B：" + unitda["xztqb"].ToString().Trim()
                    + "<p>C：" + unitda["xztqc"].ToString().Trim() + "<p>D：" + unitda["xztqd"].ToString().Trim()
                    + "</div>";
            }
            conn.Close();
            results2 = results2.ToString().Trim().Replace("\"", "'");   //有bug需处理，后台html代码与习题内容中出现双引号？？？
            if (qucount2 > 0) { json += ",\"results\":\"" + results2.Substring(0, results2.Length - 1) + "\"}"; }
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