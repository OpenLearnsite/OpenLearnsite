<%@ WebHandler Language="C#" Class="Analbankqu" %>
using System;
using System.Text;
using System.Web;
using LearnSite.DBUtility;

/// <summary>
/// 题库试卷（exsource=1）逐题内容：按题号取平台题库原题，返回与旧版 analexamloadqu.ashx 同构的 div 片段，
/// 供试卷分析与班级分析共用（左侧题目内容区 + 右侧逐题统计行）。
/// 每个 div 携带：data-qumode(题型码) data-qum(题型名) data-qul(难度1-3，0表示未设置)
///              data-answ(判分比对串，如 1AC/0AB/1) data-ansd(答案显示文本，如 AC/对/答案文字)。
/// 选项与答案仅用于教师端分析展示，学生端取题不经过本处理器。
/// </summary>
public class Analbankqu : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "text/plain";
        string json = "{\"Stat\":\"admin\"}";
        if (LearnSite.Common.CookieHelp.IsTeacherLogin() || LearnSite.Common.CookieHelp.IsManagerLogin())
        {
            System.Collections.Generic.List<ExamBankAnalyzer.BankQuestion> qus =
                ExamBankAnalyzer.LoadQuestions(context.Request["examdata"]);
            if (qus.Count > 0)
            {
                StringBuilder results = new StringBuilder();
                foreach (ExamBankAnalyzer.BankQuestion q in qus) { results.Append(RenderQuestion(q)); }
                json = "{\"Stat\":\"ok\",\"results\":" + Newtonsoft.Json.JsonConvert.SerializeObject(results.ToString()) + "}";
            }
            else
            {
                json = "{\"Stat\":\"zero\"}";
            }
        }
        context.Response.Write(json);
    }

    /// <summary>单题 div：题干 + 选项/填空占位 + 答案；选项数量随题型变化，前端不再依赖固定子节点位置。</summary>
    private static string RenderQuestion(ExamBankAnalyzer.BankQuestion q)
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("<div id='divexamqu").Append(q.Id)
          .Append("' data-qumode='").Append(q.Type)
          .Append("' data-qum='").Append(Attr(q.TypeName))
          .Append("' data-qul='").Append(LevelCode(q.Difficulty))
          .Append("' data-answ='").Append(Attr(ExamBankAnalyzer.CorrectToken(q)))
          .Append("' data-ansd='").Append(Attr(ExamQuestionRender.CorrectAnswerText(q.Type, q.Options, q.Answer)))
          .Append("'><p>【").Append(Attr(q.TypeName)).Append("】(").Append(q.Id).Append(")：")
          .Append(q.Stem).Append("</p>");

        switch (q.Type)
        {
            case 1:
            case 2:
            case 10:
                {
                    System.Collections.Generic.List<LearnSite.Model.QuestionOption> opts =
                        ExamQuestionRender.ParseOptions(q.Options);
                    foreach (LearnSite.Model.QuestionOption o in opts)
                    {
                        if (o == null) { continue; }
                        sb.Append("<p>").Append(o.Label).Append("： ").Append(o.Content).Append("</p>");
                    }
                    if (opts.Count == 0) { sb.Append("<p>(无选项数据)</p>"); }
                    break;
                }
            case 3:
                sb.Append("<p>A： 对</p><p>B： 错</p>");
                break;
            case 4:
                {
                    int blanks = ExamQuestionRender.BlankCount(4, q.Options, q.Answer);
                    for (int i = 1; i <= blanks; i++) { sb.Append("<p>空").Append(i).Append("： ______</p>"); }
                    break;
                }
            case 9:
                {
                    LearnSite.Model.MultipleBlankConfig cfg = ExamQuestionRender.ParseMultipleBlank(q.Options);
                    if (cfg != null && cfg.Blanks != null && cfg.Blanks.Count > 0)
                    {
                        foreach (LearnSite.Model.BlankItem b in cfg.Blanks)
                        {
                            if (b == null) { continue; }
                            sb.Append("<p>").Append(string.IsNullOrEmpty(b.Label) ? "空" : b.Label)
                              .Append("： ").Append(string.IsNullOrEmpty(b.Placeholder) ? "______" : b.Placeholder)
                              .Append("</p>");
                        }
                    }
                    else { sb.Append("<p>(无填空配置数据)</p>"); }
                    break;
                }
            default:
                sb.Append("<p>该题型不参与自动判分，仅展示题干。</p>");
                break;
        }

        sb.Append("<p>答案：").Append(ExamQuestionRender.CorrectAnswerText(q.Type, q.Options, q.Answer))
          .Append("</p><hr></div>");
        return sb.ToString();
    }

    /// <summary>难度编码：题库 Difficulty 取值 1/2/3 时直接映射易/中/难，其余按未设置(0)处理。</summary>
    private static int LevelCode(int difficulty)
    {
        return (difficulty >= 1 && difficulty <= 3) ? difficulty : 0;
    }

    /// <summary>属性值转义（值内出现单引号会截断 div 的属性）。</summary>
    private static string Attr(string s)
    {
        if (string.IsNullOrEmpty(s)) { return ""; }
        return s.Replace("&", "&amp;").Replace("'", "&#39;").Replace("<", "&lt;").Replace(">", "&gt;");
    }

    public bool IsReusable
    {
        get
        {
            return false;
        }
    }
}