<%@ WebHandler Language="C#" Class="Stexamloadthis" %>
using System;
using System.Web;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

/// <summary>
/// 学生在线测试取题。
/// exsource=0（旧）：examdata 存 xztquesdb.xztid，返回 4 个选项与混淆答案（前端按旧规则比对，行为保持不变）。
/// exsource=1（题库）：examdata 存 ExamQuestion.QuestionId，按题号取平台题库原题并剥离正确答案后下发，
///                     返回题型码 qm、去答案选项 JSON qo、空数 qb，判分统一在 stexamsubmit.ashx 服务端完成。
/// </summary>
public class Stexamloadthis : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "text/plain";
        string json = "{\"Stat\":\"stlogin\"}";
        if (!LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            context.Response.Write(json);
            return;
        }

        LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
        string mySnum = cook.Snum;  //返回学生登录账号，防止测试过程中多开页面换号登录
        int examid = 0;
        if (!int.TryParse((context.Request["id"] ?? "").Trim(), out examid))
        {
            context.Response.Write("{\"Stat\":\"Zero\"}");
            return;
        }

        //exsource 列存在性守卫：未执行 1.9.3.5 迁移时按旧试卷（exsource=0）处理
        bool hasExsource = LearnSite.DBUtility.DbHelperSQL.ColumnExists("xztexam", "exsource");
        //exshowmode 列存在性守卫：0=学生端记准确率 1=学生端计分（每题等权，数值相同）
        bool hasShowmode = LearnSite.DBUtility.DbHelperSQL.ColumnExists("xztexam", "exshowmode");
        //exshowanswer：1=交卷后显示答案与对错 0=只显示成绩；exreview：1=允许回看答卷
        bool hasShowanswer = LearnSite.DBUtility.DbHelperSQL.ColumnExists("xztexam", "exshowanswer");
        bool hasReview = LearnSite.DBUtility.DbHelperSQL.ColumnExists("xztexam", "exreview");
        string headSql = "SELECT top 1 examid,title,exunit,examdata,exmaxtime,exminpro,exsort,exoption"
            + (hasExsource ? ",exsource" : "") + (hasShowmode ? ",ISNULL(exshowmode,0) as exshowmode" : "")
            + (hasShowanswer ? ",ISNULL(exshowanswer,1) as exshowanswer" : "")
            + (hasReview ? ",ISNULL(exreview,0) as exreview" : "")
            + " FROM xztexam WHERE isdel=0 and examid=@examid";

        string examdata = "";
        int exsource = 0;
        int showmode = 0;
        int showanswer = 1;
        int review = 0;
        string head = "";
        try
        {
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["SqlServer"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand(headSql, conn))
            {
                cmd.Parameters.AddWithValue("@examid", examid);
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    if (!rd.Read())
                    {
                        context.Response.Write("{\"Stat\":\"Zero\"}");
                        return;
                    }
                    examdata = rd["examdata"].ToString().Trim();
                    if (hasExsource) { int.TryParse(rd["exsource"].ToString().Trim(), out exsource); }
                    if (hasShowmode) { int.TryParse(rd["exshowmode"].ToString().Trim(), out showmode); }
                    if (hasShowanswer) { showanswer = Convert.ToBoolean(rd["exshowanswer"]) ? 1 : 0; }
                    if (hasReview) { review = Convert.ToBoolean(rd["exreview"]) ? 1 : 0; }
                    head = "{\"Stat\":\"ok\",\"mysum\":\"" + mySnum.Trim() + "\""
                        + ",\"title\":\"" + rd["title"].ToString().Trim().Replace("\"", "\\\"") + "\""
                        + ",\"unit\":\"" + rd["exunit"].ToString().Trim() + "\""
                        + ",\"examdata\":\"" + examdata + "\""
                        + ",\"extime\":\"" + rd["exmaxtime"].ToString().Trim() + "\""
                        + ",\"exminrpo\":\"" + rd["exminpro"].ToString().Trim() + "\""
                        + ",\"exsort\":\"" + rd["exsort"].ToString().Trim() + "\""
                        + ",\"exoption\":\"" + rd["exoption"].ToString().Trim() + "\""
                        + ",\"showmode\":\"" + (showmode == 1 ? "1" : "0") + "\""
                        + ",\"showanswer\":\"" + (showanswer == 0 ? "0" : "1") + "\""
                        + ",\"review\":\"" + (review == 1 ? "1" : "0") + "\""
                        + ",\"exsource\":\"" + (exsource == 1 ? "1" : "0") + "\"";
                }
            }

            //数据处理 9:1-(1)|1013:2-?|... 取题号
            List<string> idList = new List<string>();
            foreach (string quinfo in examdata.Split('|'))
            {
                if (string.IsNullOrEmpty(quinfo)) continue;
                string sid = quinfo.Split(':')[0].Trim();
                if (sid.Length > 0) idList.Add(sid);
            }

            string results;
            if (exsource == 1) { results = LoadBankResults(idList); }
            else { results = LoadLegacyResults(idList); }

            json = head + ",\"results\":" + results + "}";
        }
        catch
        {
            context.Response.Write("{\"Stat\":\"dberror\"}");
            return;
        }
        context.Response.Write(json);
    }

    /// <summary>
    /// 旧试卷取题（xztquesdb）：保持原有 4 选项 + 混淆答案格式。
    /// </summary>
    private string LoadLegacyResults(List<string> idList)
    {
        if (idList.Count == 0) return "\"zero\"";
        string ids = string.Join(",", idList.ToArray());
        string sqlqucmd = "SELECT xztid, xztques, xztqa, xztqb, xztqc, xztqd, xztansw,xztmode  "
                + "FROM xztquesdb  WHERE isdel=0 and xztid in (" + ids + ")";
        string results = "";
        int qucount = 0; int answ = 0; int anjm = 0;
        Random rnum = new Random();
        string stransw = "";
        using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["SqlServer"].ConnectionString))
        using (SqlCommand cmd = new SqlCommand(sqlqucmd, conn))
        {
            conn.Open();
            using (SqlDataReader quda = cmd.ExecuteReader())
            {
                while (quda.Read())
                {
                    qucount++;
                    stransw = quda["xztansw"].ToString().Trim().Replace("A", "1").Replace("B", "2").Replace("C", "3").Replace("D", "4");
                    anjm = rnum.Next(3, 9); answ = int.Parse(stransw) * anjm + 67;
                    stransw = answ.ToString() + anjm.ToString();
                    results += "{\"id\":\"" + quda["xztid"].ToString().Trim()
                            + "\",\"qm\":\"" + quda["xztmode"].ToString().Trim()
                            + "\",\"qz\":\"" + stransw
                            + "\",\"qu\":\"" + (quda["xztmode"].ToString().Trim() == "1" ? "【单选】" : "【复选】")
                            + quda["xztques"].ToString().Trim().Replace("\"", "'")
                            + "\",\"qa\":\"" + quda["xztqa"].ToString().Trim().Replace("\"", "'")
                            + "\",\"qb\":\"" + quda["xztqb"].ToString().Trim().Replace("\"", "'")
                            + "\",\"qc\":\"" + quda["xztqc"].ToString().Trim().Replace("\"", "'")
                            + "\",\"qd\":\"" + quda["xztqd"].ToString().Trim().Replace("\"", "'")
                            + "\"},";
                }
            }
        }
        if (qucount > 0) { results = "[" + results.Substring(0, results.Length - 1) + "]"; }
        else { results = "\"zero\""; }
        return results;
    }

    /// <summary>
    /// 题库试卷取题（ExamQuestion）：仅下发可自动判分的客观题，剥离正确答案。
    /// </summary>
    private string LoadBankResults(List<string> idList)
    {
        if (idList.Count == 0) return "\"zero\"";
        LearnSite.DAL.ExamQuestion dal = new LearnSite.DAL.ExamQuestion();
        string results = "";
        int qucount = 0;
        foreach (string sid in idList)
        {
            long qid = 0;
            if (!long.TryParse(sid, out qid)) continue;
            LearnSite.Model.ExamQuestion q = dal.GetQuestionById(qid);
            if (q == null) continue;
            //v1 仅下发可自动判分的客观题
            if (!LearnSite.DBUtility.ExamGrader.IsAutoScoreType(q.QuestionType)) continue;
            qucount++;
            results += "{\"id\":\"" + q.QuestionId
                    + "\",\"qm\":\"" + q.QuestionType
                    + "\",\"qo\":" + JsonString(LearnSite.DBUtility.ExamQuestionRender.StudentOptionsJson(q.QuestionType, q.Options))
                    + ",\"qb\":\"" + LearnSite.DBUtility.ExamQuestionRender.BlankCount(q.QuestionType, q.Options, q.Answer)
                    + "\",\"qu\":" + JsonString("【" + LearnSite.DBUtility.ExamQuestionRender.TypeName(q.QuestionType) + "】"
                        + LearnSite.DBUtility.ExamQuestionRender.StemText(q))
                    + "},";
        }
        if (qucount > 0) { results = "[" + results.Substring(0, results.Length - 1) + "]"; }
        else { results = "\"zero\""; }
        return results;
    }

    /// <summary>安全 JSON 字符串字面量（防题干/选项中的引号破坏 JSON）。</summary>
    private static string JsonString(string s)
    {
        return Newtonsoft.Json.JsonConvert.SerializeObject(s == null ? "" : s);
    }

    public bool IsReusable
    {
        get
        {
            return false;
        }
    }
}