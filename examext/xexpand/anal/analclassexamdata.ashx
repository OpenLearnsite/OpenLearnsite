<%@ WebHandler Language="C#" Class="Analclassexamdata" %>
using System;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using LearnSite.DBUtility;

public class Analclassexamdata : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "text/plain";
        string json = "{\"Stat\":\"admin\"}";
        if (LearnSite.Common.CookieHelp.IsTeacherLogin() || LearnSite.Common.CookieHelp.IsManagerLogin())
        {
            string examtid = context.Request["eid"];
            string gc = context.Request["gc"];
            string strg = gc.Substring(0, gc.IndexOf("."));
            string strc = gc.Substring(gc.IndexOf(".") + 1);
            string ConnString = ConfigurationManager.ConnectionStrings["SqlServer"].ConnectionString;
            SqlConnection conn = new SqlConnection(ConnString);
            //exsource 列存在性守卫：未执行 1.9.3.5 迁移时按旧试卷处理
            bool hasExsource = LearnSite.DBUtility.DbHelperSQL.ColumnExists("xztexam", "exsource");
            //取试卷信息与测试成绩，相关习题信息答案另取
            string sqlcmd = @"SELECT title, examdata,exassign,exmaxtime,exminpro,exresub" + (hasExsource ? ",exsource" : "") + @" 
                                  FROM xztexam  WHERE examid = @examtid  
                              SELECT  gc.Snum, gc.Sname, ISNULL(s.testcj, -1) AS testcj, 
                                      ISNULL(s.testbh, -1) AS testbh, ISNULL(s.examdata, '-') AS examdata                                    
                                  FROM Students AS gc LEFT OUTER JOIN
                                    (SELECT stid, examid, testdate, testcj, examdata, testbh
                                        FROM xztstscore AS t WHERE examid = @examtid ) AS s ON gc.Snum = s.stid
                                  WHERE   (gc.Sgrade = @g) AND (gc.Sclass = @c)
                              ORDER BY gc.Snum,testbh ";
            SqlCommand sqlreadcmd = new SqlCommand(sqlcmd, conn);
            sqlreadcmd.Parameters.Add("@examtid", SqlDbType.Int);
            sqlreadcmd.Parameters["@examtid"].Value = int.Parse(examtid);
            sqlreadcmd.Parameters.Add("@g", SqlDbType.Int);
            sqlreadcmd.Parameters["@g"].Value = int.Parse(strg);
            sqlreadcmd.Parameters.Add("@c", SqlDbType.Int);
            sqlreadcmd.Parameters["@c"].Value = int.Parse(strc);
            conn.Open();
            int gccounts = 0;
            int exsource = 0;
            string examQuIds = "";
            string examinfo = "\"examdata\":\"Zero\",";
            string gcstr = "";
            try
            {
                SqlDataReader readda = sqlreadcmd.ExecuteReader();
                while (readda.Read())
                {
                    //字符串值必须转义后再拼 JSON：试卷标题/试卷数据/学生姓名等都可能含引号等字符
                    examinfo = "\"examtitle\":\"" + Esc(readda["title"])
                            + "\",\"examdata\":\"" + Esc(readda["examdata"])
                            + "\",\"exassign\":\"" + Esc(readda["exassign"])
                            + "\",\"exmaxtime\":\"" + Esc(readda["exmaxtime"])
                            + "\",\"exminpro\":\"" + Esc(readda["exminpro"])
                            + "\",\"exresub\":\"" + Esc(readda["exresub"])
                            + "\",\"exsource\":\"" + (hasExsource ? Esc(readda["exsource"]) : "0") + "\",";
                    if (hasExsource) { int.TryParse(readda["exsource"].ToString().Trim(), out exsource); }
                    examQuIds = ExamBankAnalyzer.QuestionIdsCsv(readda["examdata"].ToString().Trim());
                }

                //题库试卷：学生作答存 JSON，需转换为与旧版同构的“题号-比对串”再做逐题统计
                System.Collections.Generic.Dictionary<long, ExamBankAnalyzer.BankQuestion> qmap = null;
                if (exsource == 1)
                {
                    qmap = ExamBankAnalyzer.ToMap(ExamBankAnalyzer.LoadQuestions(examQuIds));
                }

                if (readda.NextResult())
                {
                    while (readda.Read())
                    {
                        string storedExamdata = readda["examdata"].ToString().Trim();
                        string answData = (qmap == null) ? storedExamdata : ExamBankAnalyzer.StudentTokens(storedExamdata, qmap);
                        gcstr += "{\"Snum\":\"" + Esc(readda["Snum"])
                                + "\",\"Sname\":\"" + Esc(readda["Sname"])
                                + "\",\"cj\":\"" + Esc(readda["testcj"])
                                + "\",\"bh\":\"" + Esc(readda["testbh"])
                                + "\",\"examdata\":\"" + Esc(answData).Replace(",", "-")
                                + "\"},";
                        gccounts++;
                    }
                }
                if (gccounts > 0)
                {
                    json = "{\"Stat\":\"ok\"," + examinfo + "\"results\":[" + gcstr.Substring(0, gcstr.Length - 1) + "]}";
                }
                else
                {
                    json = "{\"Stat\":\"ok\"," + examinfo + "\"results\":\"Zero\"}";
                }

                conn.Close();
            }
            catch (Exception error)
            {
                //诊断：把真实数据库错误回传前端，便于定位班级分析无数据的原因
                json = "{\"Stat\":\"dberror\",\"msg\":\"" + HttpUtility.JavaScriptStringEncode(error.Message) + "\"}";
            }
        }
        context.Response.Write(json);
    }

    /// <summary>
    /// 取数据库字段值并转义，使其可安全嵌入 JSON 字符串（Null/空值返回空串）。
    /// 试卷标题、试卷数据、学生姓名等来源于用户输入，直接拼接会截断 JSON 造成前端解析失败。
    /// </summary>
    private static string Esc(object dbValue)
    {
        if (dbValue == null || dbValue == DBNull.Value) { return ""; }
        return HttpUtility.JavaScriptStringEncode(dbValue.ToString().Trim());
    }

    public bool IsReusable
    {
        get
        {
            return false;
        }
    }
}