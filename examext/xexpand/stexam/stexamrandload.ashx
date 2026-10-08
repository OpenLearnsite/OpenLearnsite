<%@ WebHandler Language="C#" Class="stexamrandload" %>
using System;
using System.Web;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

/// <summary>
/// 学生在线随机练习取题（平台题库版）。
/// 抽题池为 xztrandqu（教师逐题勾选）与 ExamQuestion 的交集，
/// 与旧版一致：按单元（此处为平台题库 BankId）分组，每组取 @rnum 题，
/// 组内按“作答次数少优先、次数相同准确率低优先、否则随机”排序，使学生逐步遍历并优先练习错题。
/// 题目内容按题库试卷格式下发（不含答案），判分统一在 stexamsubmit.ashx 服务端完成。
/// </summary>
public class stexamrandload : IHttpHandler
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

        int rnum = 0;
        if (!int.TryParse((context.Request["rnum"] ?? "").Trim(), out rnum) || rnum <= 0)
        {
            context.Response.Write("{\"Stat\":\"Lessten\"}");
            return;
        }
        if (!LearnSite.DBUtility.DbHelperSQL.TabExists("xztrandqu")
            || !LearnSite.DBUtility.DbHelperSQL.TabExists("ExamQuestion"))
        {
            context.Response.Write("{\"Stat\":\"Lessten\"}");
            return;
        }

        int stid = -1;
        int.TryParse(mySnum == null ? "" : mySnum.Trim(), out stid);

        //抽题：按题库分组取前 rnum 题；掌握度排序复用旧版 xztqutestrec（xztquid 为 int，需与 bigint 题号转换比较）
        string sqlstr = @"
            SELECT * FROM (
              SELECT ROW_NUMBER() OVER( PARTITION BY z.bankid ORDER BY z.bankid, r.oks, r.oksb, NEWID() ) as rowid,
                     z.bankid, z.qid
              FROM xztrandqu z
              INNER JOIN ExamQuestion q ON q.QuestionId = z.qid AND q.Status = 1 AND q.QuestionType IN (1,2,3,4,9,10)
              LEFT OUTER JOIN ( SELECT xztquid, oks, oks*1.0/(oks+ers) as oksb
                                FROM xztqutestrec WHERE stid = @snum ) r
                   ON CONVERT(bigint, r.xztquid) = z.qid
            ) AS t
            WHERE rowid <= @rnum";

        StringBuilder examdata = new StringBuilder();
        int qulen = 0;
        try
        {
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["SqlServer"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sqlstr, conn))
            {
                cmd.Parameters.Add("@snum", SqlDbType.Int).Value = stid;
                cmd.Parameters.Add("@rnum", SqlDbType.Int).Value = rnum;
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        examdata.Append(rd["qid"].ToString().Trim()).Append("|");
                        qulen++;
                    }
                }
            }
        }
        catch
        {
            context.Response.Write("{\"Stat\":\"dberror\"}");
            return;
        }

        if (qulen < 10 || qulen > 30)
        {
            context.Response.Write("{\"Stat\":\"Lessten\"}");
            return;
        }
        string exdata = examdata.ToString();
        exdata = exdata.Substring(0, exdata.Length - 1);

        json = "{\"Stat\":\"ok\",\"mysum\":\"" + mySnum.Trim() + "\""
            + ",\"title\":\"随机练习\",\"unit\":\"-1\""
            + ",\"examdata\":\"" + exdata + "\",\"extime\":\"0\",\"exminrpo\":\"0\""
            + ",\"exsort\":\"1\",\"exoption\":\"1\",\"exsource\":\"1\""
            + ",\"results\":" + LoadBankResults(exdata) + "}";

        context.Response.Write(json);
    }

    /// <summary>
    /// 题库取题（ExamQuestion）：仅下发可自动判分的客观题，剥离正确答案。
    /// </summary>
    private static string LoadBankResults(string examdata)
    {
        LearnSite.DAL.ExamQuestion dal = new LearnSite.DAL.ExamQuestion();
        string results = "";
        int qucount = 0;
        foreach (string sid in examdata.Split('|'))
        {
            long qid = 0;
            if (!long.TryParse(sid.Trim(), out qid)) continue;
            LearnSite.Model.ExamQuestion q = dal.GetQuestionById(qid);
            if (q == null) continue;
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