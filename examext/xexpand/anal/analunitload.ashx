<%@ WebHandler Language="C#" Class="Analunitload" %>
using System;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Text;

//返回单元（平台题库）列表及题量
//直接引用模式下 examext 的“单元”即平台题库（xztunit.unitid = ExamQuestionBank.BankId），
//题目已不再存放于旧自建表 xztquesdb，故题量必须按 ExamQuestion 实时统计，否则单元列表恒显示 0。
public class Analunitload : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        string json = "{\"Stat\":\"admin\"}";
        if (LearnSite.Common.CookieHelp.IsTeacherLogin() || LearnSite.Common.CookieHelp.IsManagerLogin())
        {
            string sqlcmd = @"
                SELECT b.BankId, b.BankName,
                    SUM(CASE WHEN q.QuestionId IS NOT NULL AND q.Status = 1 THEN 1 ELSE 0 END) AS xtsum,
                    SUM(CASE WHEN q.QuestionId IS NOT NULL AND q.Status = 0 THEN 1 ELSE 0 END) AS dsum
                FROM ExamQuestionBank AS b LEFT OUTER JOIN ExamQuestion AS q ON b.BankId = q.BankId
                WHERE b.Status = 1
                GROUP BY b.BankId, b.BankName
                ORDER BY b.BankId";
            try
            {
                int units = 0;
                StringBuilder unitstr = new StringBuilder();
                using (SqlDataReader unitda = LearnSite.DBUtility.SqlHelper.ExecuteReader(CommandType.Text, sqlcmd, null))
                {
                    while (unitda.Read())
                    {
                        unitstr.Append(unitda["BankId"].ToString()).Append('-')
                            .Append(Esc(unitda["BankName"].ToString().Trim()))
                            .Append('(').Append(unitda["xtsum"].ToString().Trim())
                            .Append('-').Append(unitda["dsum"].ToString().Trim()).Append(")|");
                        units++;
                    }
                }
                if (units > 0)
                {
                    json = "{\"Stat\":\"ok\",\"results\":\"" + unitstr.ToString(0, unitstr.Length - 1) + "\"}";
                }
                else
                {
                    json = "{\"Stat\":\"zero\"}";
                }
            }
            catch
            {
                json = "{\"Stat\":\"dberror\"}";
            }
        }
        context.Response.Write(json);
    }

    /// <summary>题库名进入 JSON 字符串前转义反斜线与双引号（题库名由用户录入）。</summary>
    private static string Esc(string s)
    {
        if (string.IsNullOrEmpty(s)) { return ""; }
        return s.Replace("\\", "＼").Replace("\"", "＂").Replace("\r", " ").Replace("\n", " ");
    }

    public bool IsReusable
    {
        get
        {
            return false;
        }
    }
}