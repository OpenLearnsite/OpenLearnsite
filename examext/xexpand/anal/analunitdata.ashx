<%@ WebHandler Language="C#" Class="Analunitdata" %>
using System;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Text;

//返回指定单元（平台题库）各题练习统计数据
//题目来源：ExamQuestion（单元=题库，unitid 即 BankId）
//统计来源：xztqutestrec（在线测试/随机练习提交时按 xztquid=ExamQuestion.QuestionId 落库）
//旧版以 xztquesdb 为题目来源，题库化后该表不再产生新题，导致统计恒为 0，故改为题库取数。
public class Analunitdata : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "text/plain";
        string json = "{\"Stat\":\"admin\"}";
        if (LearnSite.Common.CookieHelp.IsTeacherLogin() || LearnSite.Common.CookieHelp.IsManagerLogin())
        {
            int unitid = 0;
            if (!int.TryParse((context.Request["unitid"] ?? "").Trim(), out unitid))
            {
                context.Response.Write("{\"Stat\":\"zero\"}");
                return;
            }

            //xztqutestrec 为 examext 附加表，可能未创建（未执行建表脚本）：缺失时按无统计处理
            string statApply = LearnSite.DBUtility.DbHelperSQL.TabExists("xztqutestrec")
                ? @"OUTER APPLY (SELECT COUNT(*) AS rs, ISNULL(SUM(r.oks),0) AS ars, ISNULL(SUM(r.ers),0) AS aes,
                        ISNULL(SUM(r.asels),0) AS sa, ISNULL(SUM(r.bsels),0) AS sb,
                        ISNULL(SUM(r.csels),0) AS sc, ISNULL(SUM(r.dsels),0) AS sd
                    FROM xztqutestrec AS r WHERE r.xztquid = q.QuestionId) AS s"
                : @"OUTER APPLY (SELECT 0 AS rs, 0 AS ars, 0 AS aes, 0 AS sa, 0 AS sb, 0 AS sc, 0 AS sd) AS s";

            //q.Answer/q.Options 为 nvarchar(max)，不能参与 GROUP BY，故用 OUTER APPLY 挂聚合统计
            string sqlcmd = @"
                SELECT q.QuestionId, q.QuestionType, q.Answer, q.Options, q.Difficulty,
                    ISNULL(s.rs,0) AS rs, ISNULL(s.ars,0) AS ars, ISNULL(s.aes,0) AS aes,
                    ISNULL(s.sa,0) AS sa, ISNULL(s.sb,0) AS sb, ISNULL(s.sc,0) AS sc, ISNULL(s.sd,0) AS sd
                FROM ExamQuestion AS q " + statApply + @"
                WHERE q.BankId = @unitid AND q.Status = 1
                ORDER BY q.QuestionId";

            try
            {
                int qucount = 0;
                StringBuilder results = new StringBuilder();
                using (SqlDataReader unitda = LearnSite.DBUtility.SqlHelper.ExecuteReader(CommandType.Text, sqlcmd,
                    new SqlParameter("@unitid", unitid)))
                {
                    while (unitda.Read())
                    {
                        qucount++;
                        int qtype = Convert.ToInt32(unitda["QuestionType"]);
                        //前端按 xztlayer(1易/2中/3难) 取难度名，越界时归为“中”
                        int layer = Convert.ToInt32(unitda["Difficulty"]);
                        if (layer < 1 || layer > 3) { layer = 2; }
                        string answer = LearnSite.DBUtility.ExamQuestionRender.CorrectAnswerText(
                            qtype, Convert.ToString(unitda["Options"]), Convert.ToString(unitda["Answer"]));

                        //字段顺序与旧版保持一致：题号,题型名,人数,答案,正确数,错误数,A,B,C,D,难度
                        //旧版类型位为 1单/2复，题库化后题型更多，改为直接输出题型名（Index.js 原样显示）
                        results.Append(unitda["QuestionId"].ToString().Trim()).Append(',')
                            .Append(CellText(LearnSite.DBUtility.ExamQuestionRender.TypeName(qtype))).Append(',')
                            .Append(unitda["rs"].ToString().Trim()).Append(',')
                            .Append(CellText(answer)).Append(',')
                            .Append(unitda["ars"].ToString().Trim()).Append(',')
                            .Append(unitda["aes"].ToString().Trim()).Append(',')
                            .Append(unitda["sa"].ToString().Trim()).Append(',')
                            .Append(unitda["sb"].ToString().Trim()).Append(',')
                            .Append(unitda["sc"].ToString().Trim()).Append(',')
                            .Append(unitda["sd"].ToString().Trim()).Append(',')
                            .Append(layer.ToString()).Append('|');
                    }
                }
                if (qucount > 0)
                {
                    json = "{\"Stat\":\"ok\",\"results\":\"" + results.ToString(0, results.Length - 1) + "\"}";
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

    /// <summary>
    /// 答案文本进入“逗号分列、竖线分行”的统计串前转义：题库答案可能含逗号（多选）、
    /// 竖线（多项填空 CorrectAnswerText 以 | 连接）与双引号，直接输出会破坏前端解析。
    /// </summary>
    private static string CellText(string s)
    {
        if (string.IsNullOrEmpty(s)) { return ""; }
        s = s.Replace("\\", "＼").Replace("\"", "＂").Replace(",", "，").Replace("|", "／")
             .Replace("\r", " ").Replace("\n", " ");
        if (s.Length > 60) { s = s.Substring(0, 60); }
        return s;
    }

    public bool IsReusable
    {
        get
        {
            return false;
        }
    }
}