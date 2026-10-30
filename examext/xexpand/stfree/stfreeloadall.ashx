<%@ WebHandler Language="C#" Class="Stfreeloadall" %>
using System;
using System.Web;
using System.Data;
using System.Collections.Generic;

/// <summary>
/// 自主复习取题：读取“开放自主复习”的题库（xztunit.isfree=1，unitid = ExamQuestionBank.BankId），
/// 加载其中的客观题（1单选/2多选/3判断/4填空/9多项填空/10下拉选择），
/// 并剥离正确答案后下发，判分统一在 stfreesubmit.ashx 服务端完成。
/// </summary>
public class Stfreeloadall : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "text/plain";
        string json = "{\"Stat\":\"Error\"}";
        try
        {
            List<int> bankIds = new List<int>();
            if (LearnSite.DBUtility.DbHelperSQL.TabExists("xztunit"))
            {
                using (System.Data.SqlClient.SqlDataReader rd = LearnSite.DBUtility.SqlHelper.ExecuteReader(
                    CommandType.Text, "SELECT unitid FROM xztunit WHERE isfree=1", null))
                {
                    while (rd.Read()) bankIds.Add(Convert.ToInt32(rd["unitid"]));
                }
            }

            LearnSite.DAL.ExamQuestion dal = new LearnSite.DAL.ExamQuestion();
            List<object> results = new List<object>();
            foreach (int bankId in bankIds)
            {
                Tuple<List<LearnSite.Model.ExamQuestion>, int> page =
                    dal.GetQuestionList(bankId, 1, 500, null, null, null, null, null);
                foreach (LearnSite.Model.ExamQuestion q in page.Item1)
                {
                    if (q == null) continue;
                    //v1 仅下发可自动判分的客观题，其余题型暂不支持自主复习
                    if (!LearnSite.DBUtility.ExamGrader.IsAutoScoreType(q.QuestionType)) continue;
                    string stem = LearnSite.DBUtility.ExamQuestionRender.StemText(q);
                    results.Add(new
                    {
                        id = q.QuestionId.ToString(),
                        qm = q.QuestionType.ToString(),
                        qd = q.Difficulty.ToString(),
                        qu = "【" + LearnSite.DBUtility.ExamQuestionRender.TypeName(q.QuestionType) + "】" + stem,
                        qo = LearnSite.DBUtility.ExamQuestionRender.StudentOptionsJson(q.QuestionType, q.Options),
                        qb = LearnSite.DBUtility.ExamQuestionRender.BlankCount(q.QuestionType, q.Options, q.Answer).ToString()
                    });
                }
            }

            if (results.Count > 0)
            {
                json = Newtonsoft.Json.JsonConvert.SerializeObject(new { Stat = "ok", results = results });
            }
            else { json = "{\"Stat\":\"ok\",\"results\":\"zero\"}"; }
        }
        catch
        {
            json = "{\"Stat\":\"dberror\"}";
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