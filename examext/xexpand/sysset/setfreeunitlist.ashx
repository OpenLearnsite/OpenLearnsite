<%@ WebHandler Language="C#" Class="Setfreeunitlist" %>
using System;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

/// <summary>
/// 自主复习（免登录）开放设置：以平台题库（ExamQuestionBank）为单位列出可开放复习的题库。
/// 直接引用模式下 examext 的“单元”即平台题库，约定 xztunit.unitid = ExamQuestionBank.BankId，
/// 开放标记 isfree 仍存放于 xztunit，无需改表结构（首次加载时按题库快照补齐 xztunit 行）。
/// </summary>
public class Setfreeunitlist : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        string json = "{\"Stat\":\"admin\"}";
        if (LearnSite.Common.CookieHelp.IsTeacherLogin() || LearnSite.Common.CookieHelp.IsManagerLogin())
        {
            int tlayer = 0;
            if (LearnSite.Common.CookieHelp.IsManagerLogin()) { tlayer = 1; }
            try
            {
                List<LearnSite.Model.ExamQuestionBank> banks = new LearnSite.DAL.ExamQuestionBank().GetBankList();
                bool hasUnit = LearnSite.DBUtility.DbHelperSQL.TabExists("xztunit");
                Dictionary<int, string> freeMap = new Dictionary<int, string>();

                if (hasUnit)
                {
                    //按题库快照补齐/刷新 xztunit 行（unitid=BankId，unitname=题库名快照）
                    foreach (LearnSite.Model.ExamQuestionBank b in banks)
                    {
                        if (b == null) continue;
                        //xztunit.unitname 为 nchar(20)，此处仅作为题库名称快照，超长需截断避免插入失败；
                        //界面显示仍以 ExamQuestionBank.BankName 为准。
                        string snap = (b.BankName ?? "").Trim();
                        if (snap.Length > 20) snap = snap.Substring(0, 20);
                        LearnSite.DBUtility.DbHelperSQL.ExecuteSql(
                            "IF NOT EXISTS (SELECT 1 FROM xztunit WHERE unitid=@uid) "
                            + "INSERT INTO xztunit (unitid,unitname,isrand,isfree) VALUES (@uid,@uname,0,0) "
                            + "ELSE UPDATE xztunit SET unitname=@uname WHERE unitid=@uid",
                            new SqlParameter("@uid", b.BankId),
                            new SqlParameter("@uname", snap));
                    }
                    using (SqlDataReader rd = LearnSite.DBUtility.SqlHelper.ExecuteReader(CommandType.Text,
                        "SELECT unitid, isfree FROM xztunit", null))
                    {
                        while (rd.Read())
                        {
                            int uid = Convert.ToInt32(rd["unitid"]);
                            string f = rd["isfree"] != DBNull.Value ? rd["isfree"].ToString().Trim() : "0";
                            freeMap[uid] = f;
                        }
                    }
                }

                List<object> results = new List<object>();
                foreach (LearnSite.Model.ExamQuestionBank b in banks)
                {
                    if (b == null) continue;
                    string isfree = (freeMap.ContainsKey(b.BankId) && freeMap[b.BankId] == "1") ? "1" : "0";
                    string unitinfo = b.BankId.ToString() + "-" + (b.BankName ?? "").Trim()
                        + "(" + b.QuestionCount.ToString() + "题)";
                    results.Add(new { isfree = isfree, unitid = b.BankId.ToString(), unitinfo = unitinfo });
                }

                if (results.Count > 0)
                {
                    json = Newtonsoft.Json.JsonConvert.SerializeObject(new
                    {
                        Stat = "ok",
                        Layer = tlayer.ToString(),
                        results = results
                    });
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

    public bool IsReusable
    {
        get
        {
            return false;
        }
    }
}