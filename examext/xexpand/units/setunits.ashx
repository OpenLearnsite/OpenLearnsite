<%@ WebHandler Language="C#" Class="Setunits" %>
using System;
using System.Web;
using System.Collections.Generic;

/// <summary>
/// 单元（题库）设置：直接引用模式下 examext 的“单元”即平台题库，
/// 题库的增删改在平台“题库管理”中完成，此处仅只读展示题库列表，
/// 供教师确认编号与题量（编号即 xztexam.exunit 与试卷入卷时使用的 unitid）。
/// </summary>
public class Setunits : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        if (LearnSite.Common.CookieHelp.IsTeacherLogin() || LearnSite.Common.CookieHelp.IsManagerLogin())
        {
            List<LearnSite.Model.ExamQuestionBank> banks = new List<LearnSite.Model.ExamQuestionBank>();
            try { banks = new LearnSite.DAL.ExamQuestionBank().GetBankList(); }
            catch { banks = new List<LearnSite.Model.ExamQuestionBank>(); }

            context.Response.Write("<div class='d-flex flex-row' style='width:1200px;min-height:80vh; margin:5px auto; padding:5px;border:1px #17A2B8 solid;'>");
            //左侧列表区
            context.Response.Write("<div style='flex:1;max-height:85vh;padding:15px;overflow-y:auto;'>"
                + "<table id='unittable' class='table-bordered table-hover table-condensed'"
                + " style='width:95%;margin:3px auto; text-align:center;' >"
                + "<thead style='font-size:12px;'><th style='height:18px;'>题库编号</th>"
                + "<th style='min-width:200px;text-align:left;padding-left:20px;' >题库名称（单元=题库，知识点分类）</th>"
                + "<th>题目数量</th><th>题库维护</th></thead>");

            foreach (LearnSite.Model.ExamQuestionBank b in banks)
            {
                if (b == null) continue;
                context.Response.Write("<tr><td>" + b.BankId.ToString()
                    + "</td><td style='text-align:left;padding-left:20px;'>" + HttpUtility.HtmlEncode((b.BankName ?? "").Trim())
                    + "</td><td>" + b.QuestionCount.ToString()
                    + "</td><td>平台题库管理</td></tr>");
            }
            context.Response.Write("</table></div>");

            //右侧说明区（只读）
            context.Response.Write("<div id='topicarea' style='width:400px; padding:10px 30px;"
                + "border-left:solid 1px #ffd800;'>"
                + "<span id='unitinfo'>&nbsp;</span><hr/>"
                + "<p style='font-size:13px;line-height:1.9;'>"
                + "examext 已改为直接引用平台题库：<br/>"
                + "此处“单元编号/单元标题”即平台题库的题库编号与题库名称。<br/><br/>"
                + "题库的新增、编辑、删除请在平台“题库管理”中操作；<br/>"
                + "开放自主复习的勾选请使用“自主复习设置”。</p>"
                + "<hr/><span id='topictip' style='font-size:12px;color:red;'></span></div>");
            context.Response.Write("</div>");
        }
        else
        {
            context.Response.Write("当前操作要求管理员或教师身份登录！");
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