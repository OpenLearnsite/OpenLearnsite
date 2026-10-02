<%@ WebHandler Language="C#" Class="Setrandquall" %>
using System;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Text;

/// <summary>
/// 随机练习设置：加载平台题库（ExamQuestion）中可自动判分的题目，并标记教师已勾选进入随机池的题。
/// 输出与原实现保持一致的格式：“-1|bankid,qid,sel|...”，其中 unit 语义为平台题库 BankId。
/// 每题库最多返回 500 题（与 qubankqus.ashx 一致）。
/// </summary>
public class Setrandquall : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        string json = "{\"Stat\":\"admin\",\"data\":\"dataarr\",\"counts\":\"0\"}";
        if (LearnSite.Common.CookieHelp.IsTeacherLogin() || LearnSite.Common.CookieHelp.IsManagerLogin())
        {
            if (!LearnSite.DBUtility.DbHelperSQL.TabExists("ExamQuestion"))
            {
                context.Response.Write("{\"Stat\":\"ok\",\"data\":\"-1\",\"counts\":\"0\"}");
                return;
            }
            try
            {
                //xztrandqu 为迁移 1.9.3.6 新增；未建表时全部按未勾选处理
                bool hasRand = LearnSite.DBUtility.DbHelperSQL.TabExists("xztrandqu");
                string selExpr = hasRand ? "CASE WHEN r.qid IS NULL THEN 0 ELSE 1 END" : "0";
                string joinSql = hasRand ? " LEFT JOIN xztrandqu r ON r.bankid = q.BankId AND r.qid = q.QuestionId " : "";
                string sql = "SELECT BankId, QuestionId, sel FROM ("
                    + " SELECT q.BankId, q.QuestionId, " + selExpr + " AS sel,"
                    + " ROW_NUMBER() OVER (PARTITION BY q.BankId ORDER BY q.CreateTime DESC, q.QuestionId DESC) AS rn"
                    + " FROM ExamQuestion q" + joinSql
                    + " WHERE q.Status = 1 AND q.QuestionType IN (1,2,3,4,9,10)"
                    + " ) t WHERE rn <= 500 ORDER BY BankId, rn";

                StringBuilder xstr = new StringBuilder("-1");
                int qucount = 0;
                using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["SqlServer"].ConnectionString))
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            qucount++;
                            xstr.Append("|").Append(rd["BankId"].ToString()).Append(",")
                                .Append(rd["QuestionId"].ToString()).Append(",")
                                .Append(rd["sel"].ToString());
                        }
                    }
                }
                json = "{\"Stat\":\"ok\",\"data\":\"" + xstr.ToString() + "\",\"counts\":\"" + qucount.ToString() + "\"}";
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