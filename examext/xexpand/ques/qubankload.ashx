<%@ WebHandler Language="C#" Class="Qubankload" %>
using System;
using System.Web;
using System.Collections.Generic;

/// <summary>
/// 试卷组卷：加载平台题库（ExamQuestionBank）为“单元/知识点”下拉列表。
/// 输出结构与原 quunitsload.ashx 保持一致（select#unitlist + span#eunitinfo），
/// 以便试卷管理界面复用同一套交互脚本。
/// </summary>
public class Qubankload : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        if (LearnSite.Common.CookieHelp.IsTeacherLogin() || LearnSite.Common.CookieHelp.IsManagerLogin())
        {
            string selected = context.Request["sel"];
            List<LearnSite.Model.ExamQuestionBank> banks = new List<LearnSite.Model.ExamQuestionBank>();
            try { banks = new LearnSite.DAL.ExamQuestionBank().GetBankList(); }
            catch { banks = new List<LearnSite.Model.ExamQuestionBank>(); }

            context.Response.Write("<div><select class='form-control custom-select' id='unitlist'><option value='0'>请选择题库</option>");
            foreach (LearnSite.Model.ExamQuestionBank b in banks)
            {
                if (b == null) continue;
                string selAttr = (selected != null && selected == b.BankId.ToString()) ? " selected" : "";
                context.Response.Write("<option value='" + b.BankId.ToString() + "'" + selAttr + ">"
                    + b.BankId.ToString() + "-" + HttpUtility.HtmlEncode((b.BankName ?? "").Trim())
                    + "（" + b.QuestionCount.ToString() + "题）</option>");
            }
            context.Response.Write("</select></div><span id='eunitinfo' class='badge badge-light'>请选择题库加载习题列表</span>");
        }
        else
        {
            context.Response.Write("<div style='padding:30px;'>当前操作要求教师或管理员身份登录！</div>");
        }
    }

    public bool IsReusable
    {
        get
        {
            return false;
        }
    }
}