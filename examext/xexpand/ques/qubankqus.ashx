<%@ WebHandler Language="C#" Class="Qubankqus" %>
using System;
using System.Web;
using System.Collections.Generic;

/// <summary>
/// 试卷组卷：按题库加载题目编号列表。
/// 输出格式与原 qulistloadall.ashx 保持一致：“-1|题目ID-难度|题目ID-难度|...”，
/// 其中难度取值 1简单 2中等 3较难，供前端按难度显隐筛选。
/// 参数：n=bankid，type=题型(可选)，diff=难度(可选)，kw=关键词(可选)。
/// 注意：本接口不返回答案，答案仅在服务端判分时使用。
/// </summary>
public class Qubankqus : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        string json = "{\"Stat\":\"admin\",\"data\":\"dataarr\",\"counts\":\"0\"}";
        if (LearnSite.Common.CookieHelp.IsTeacherLogin() || LearnSite.Common.CookieHelp.IsManagerLogin())
        {
            int bankid = 0;
            try { bankid = int.Parse(context.Request["n"]); }
            catch { bankid = 0; }

            int? qtype = null;
            int tmpType;
            if (int.TryParse(context.Request["type"], out tmpType) && tmpType > 0) { qtype = tmpType; }

            int? diff = null;
            int tmpDiff;
            if (int.TryParse(context.Request["diff"], out tmpDiff) && tmpDiff > 0) { diff = tmpDiff; }

            string keyword = context.Request["kw"];
            if (keyword != null) { keyword = keyword.Trim(); if (keyword.Length == 0) keyword = null; }

            try
            {
                Tuple<List<LearnSite.Model.ExamQuestion>, int> result =
                    new LearnSite.DAL.ExamQuestion().GetQuestionList(bankid, 1, 500, qtype, diff, keyword);

                string xstr = "-1";
                int qucount = 0;
                foreach (LearnSite.Model.ExamQuestion q in result.Item1)
                {
                    if (q == null) continue;
                    qucount++;
                    xstr += "|" + q.QuestionId.ToString() + "-" + q.Difficulty.ToString();
                }
                json = "{\"Stat\":\"ok\",\"data\":\"" + xstr + "\",\"counts\":\"" + qucount.ToString()
                    + "\",\"total\":\"" + result.Item2.ToString() + "\"}";
            }
            catch
            {
                json = "{\"Stat\":\"dberror\"}";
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