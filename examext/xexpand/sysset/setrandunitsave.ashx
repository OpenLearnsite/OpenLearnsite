<%@ WebHandler Language="C#" Class="Setrandunitsave" %>
using System;
using System.Web;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Configuration;

/// <summary>
/// 随机练习设置：保存某题库（单元）中进入随机池的题目（题目级勾选）。
/// 写入 xztrandqu（bankid+qid），仅保留 ExamQuestion 中该题库的有效可自动判分题目。
/// 仅管理员可保存（与界面提示一致：教师仅查看）。
/// </summary>
public class Setrandunitsave : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        string json = "{\"Stat\":\"nlogin\"}";
        if (LearnSite.Common.CookieHelp.IsTeacherLogin())
        {
            json = "{\"Stat\":\"admin\"}";
        }
        if (LearnSite.Common.CookieHelp.IsManagerLogin())
        {
            if (!LearnSite.DBUtility.DbHelperSQL.TabExists("xztrandqu"))
            {
                context.Response.Write("{\"Stat\":\"dberror\"}");
                return;
            }
            int bankid = 0;
            if (!int.TryParse((context.Request["unit"] ?? "").Trim(), out bankid) || bankid <= 0)
            {
                context.Response.Write("{\"Stat\":\"invalid\"}");
                return;
            }
            //qulist 形如 “0,12,34”；0 为占位符，忽略
            List<long> ids = new List<long>();
            string qulist = context.Request["qulist"];
            if (!string.IsNullOrEmpty(qulist))
            {
                foreach (string one in qulist.Split(','))
                {
                    long qid = 0;
                    if (long.TryParse(one.Trim(), out qid) && qid > 0) { ids.Add(qid); }
                }
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["SqlServer"].ConnectionString))
                {
                    conn.Open();
                    //先清空该题库原有选择
                    using (SqlCommand del = new SqlCommand("DELETE FROM xztrandqu WHERE bankid = @bankid", conn))
                    {
                        del.Parameters.AddWithValue("@bankid", bankid);
                        del.ExecuteNonQuery();
                    }
                    if (ids.Count > 0)
                    {
                        List<string> ps = new List<string>();
                        using (SqlCommand ins = new SqlCommand("", conn))
                        {
                            ins.Parameters.AddWithValue("@bankid", bankid);
                            for (int i = 0; i < ids.Count; i++)
                            {
                                string p = "@q" + i.ToString();
                                ps.Add(p);
                                ins.Parameters.AddWithValue(p, ids[i]);
                            }
                            ins.CommandText = "INSERT INTO xztrandqu(bankid, qid) "
                                + "SELECT @bankid, QuestionId FROM ExamQuestion "
                                + "WHERE BankId = @bankid AND Status = 1 AND QuestionType IN (1,2,3,4,9,10) "
                                + "AND QuestionId IN (" + string.Join(",", ps.ToArray()) + ")";
                            ins.ExecuteNonQuery();
                        }
                    }
                }
                json = "{\"Stat\":\"ok\"}";
            }
            catch
            {
                json = "{\"Stat\":\"dberror\"}";
            }
        }
        context.Response.Write(json);
        return;
    }

    public bool IsReusable
    {
        get
        {
            return false;
        }
    }
}