<%@ WebHandler Language="C#" Class="Stfreesubmit" %>
using System;
using System.Web;
using System.Collections.Generic;

/// <summary>
/// 自主复习服务端判分（免登录，不写成绩库，与原自主复习“仅比对不记录”的行为一致）。
/// 1) mode=view & ids=1,2,3 ：返回各题正确答案（浏览复习模式展示用），不判分；
/// 2) ans=[{"id":"123","a":"A,C"}] ：按题号取题库原题，调用 ExamGrader.CheckAnswer 判分，
///    返回逐题对错与正确答案，供前端复盘展示。
/// </summary>
public class Stfreesubmit : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "text/plain";
        string json = "{\"Stat\":\"Error\"}";
        try
        {
            LearnSite.DAL.ExamQuestion dal = new LearnSite.DAL.ExamQuestion();
            List<object> results = new List<object>();

            if (context.Request["mode"] == "view")
            {
                string ids = context.Request["ids"];
                if (!string.IsNullOrEmpty(ids))
                {
                    foreach (string sid in ids.Split(','))
                    {
                        long qid = 0;
                        if (!long.TryParse(sid.Trim(), out qid)) continue;
                        LearnSite.Model.ExamQuestion q = dal.GetQuestionById(qid);
                        if (q == null) continue;
                        results.Add(new
                        {
                            id = q.QuestionId.ToString(),
                            ans = LearnSite.DBUtility.ExamQuestionRender.CorrectAnswerText(
                                q.QuestionType, q.Options, q.Answer)
                        });
                    }
                }
                json = Newtonsoft.Json.JsonConvert.SerializeObject(new { Stat = "ok", results = results });
            }
            else
            {
                string ansJson = context.Request["ans"];
                if (string.IsNullOrEmpty(ansJson)) { context.Response.Write("{\"Stat\":\"zero\"}"); return; }
                List<Dictionary<string, string>> submitted =
                    Newtonsoft.Json.JsonConvert.DeserializeObject<List<Dictionary<string, string>>>(ansJson);
                if (submitted != null)
                {
                    foreach (Dictionary<string, string> item in submitted)
                    {
                        if (item == null) continue;
                        string sid = item.ContainsKey("id") ? item["id"] : null;
                        string userAns = item.ContainsKey("a") ? item["a"] : "";
                        long qid = 0;
                        if (!long.TryParse((sid ?? "").Trim(), out qid)) continue;
                        LearnSite.Model.ExamQuestion q = dal.GetQuestionById(qid);
                        if (q == null) continue;
                        bool ok = LearnSite.DBUtility.ExamGrader.CheckAnswer(
                            userAns, q.Answer, q.Options, q.QuestionType);
                        results.Add(new
                        {
                            id = q.QuestionId.ToString(),
                            ok = ok,
                            ans = LearnSite.DBUtility.ExamQuestionRender.CorrectAnswerText(
                                q.QuestionType, q.Options, q.Answer)
                        });
                    }
                }
                json = Newtonsoft.Json.JsonConvert.SerializeObject(new { Stat = "ok", results = results });
            }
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