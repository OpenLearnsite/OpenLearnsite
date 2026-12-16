<%@ WebHandler Language="C#" Class="Examquscoresave" %>
using System;
using System.Collections.Generic;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using Newtonsoft.Json;

/// <summary>
/// 保存试卷逐题分值（xztexam.exquscore，JSON：{"题号":分值}）。
/// 参数：
///   eid=试卷ID
///   qids + score：设置若干题的分值（qids 逗号分隔，兼容单个 qid；分值范围 0.01~1000，保留两位小数）
///   mode=even：全部均分（把试卷内每题写为 100/题数）
/// 未设置分值的题不计分，满分=已设置分值的题之和。
/// 返回：Stat=ok 时附带最新 quscore（JSON 字符串）。
/// 教师只能设置自己创建的试卷，管理员可设置全部。
/// </summary>
public class Examquscoresave : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "text/plain";
        string json = "{\"Stat\":\"admin\"}";
        if (!(LearnSite.Common.CookieHelp.IsTeacherLogin() || LearnSite.Common.CookieHelp.IsManagerLogin()))
        {
            context.Response.Write(json);
            return;
        }

        int examid = 0;
        if (!int.TryParse((context.Request["eid"] ?? "").Trim(), out examid))
        {
            context.Response.Write("{\"Stat\":\"zero\"}");
            return;
        }

        //未执行 1.9.4.48 迁移时提示先升级，避免 SQL 报错
        if (!LearnSite.DBUtility.DbHelperSQL.ColumnExists("xztexam", "exquscore"))
        {
            context.Response.Write("{\"Stat\":\"nocolumn\"}");
            return;
        }

        string sqlstr = "SELECT examdata,exquscore FROM xztexam WHERE isdel=0 AND examid=@examid";
        if (!LearnSite.Common.CookieHelp.IsManagerLogin())
        {
            LearnSite.Model.TeaCook tcook = new LearnSite.Model.TeaCook();
            sqlstr += " AND excreator=" + tcook.Hid;   //教师仅能修改自己的试卷
        }

        string examdata = "";
        string quscoreJson = "";
        try
        {
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["SqlServer"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sqlstr, conn))
            {
                cmd.Parameters.Add("@examid", SqlDbType.Int).Value = examid;
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    if (!rd.Read())
                    {
                        context.Response.Write("{\"Stat\":\"zero\"}");
                        return;
                    }
                    examdata = rd["examdata"] == DBNull.Value ? "" : rd["examdata"].ToString().Trim();
                    quscoreJson = rd["exquscore"] == DBNull.Value ? "" : rd["exquscore"].ToString().Trim();
                }
            }
        }
        catch
        {
            context.Response.Write("{\"Stat\":\"dberror\"}");
            return;
        }

        Dictionary<string, decimal> scores = ParseScores(quscoreJson);

        if ((context.Request["mode"] ?? "") == "even")
        {
            //全部均分：把试卷内每题都写成 100/题数（显式分值）
            List<string> ids = ParsePaperIds(examdata);
            if (ids.Count == 0)
            {
                context.Response.Write("{\"Stat\":\"noqu\"}");
                return;
            }
            decimal per = Math.Round(100m / ids.Count, 2);
            scores = new Dictionary<string, decimal>();
            foreach (string id in ids)
            {
                scores[id] = per;
            }
        }
        else
        {
            //支持 qids 多题批量设置（逗号分隔），兼容单个 qid
            string qidsRaw = (context.Request["qids"] ?? "").Trim();
            if (qidsRaw.Length == 0) { qidsRaw = (context.Request["qid"] ?? "").Trim(); }
            List<string> qids = new List<string>();
            foreach (string one in qidsRaw.Split(','))
            {
                string sid = one.Trim();
                if (sid.Length == 0) continue;
                if (!PaperContains(examdata, sid))
                {
                    context.Response.Write("{\"Stat\":\"noqu\"}");
                    return;
                }
                qids.Add(sid);
            }
            if (qids.Count == 0)
            {
                context.Response.Write("{\"Stat\":\"noqu\"}");
                return;
            }
            decimal score = 0;
            if (!decimal.TryParse((context.Request["score"] ?? "").Trim(), out score) || score <= 0 || score > 1000)
            {
                context.Response.Write("{\"Stat\":\"badscore\"}");
                return;
            }
            foreach (string sid in qids)
            {
                scores[sid] = Math.Round(score, 2);
            }
        }

        string newJson = scores.Count == 0 ? "" : JsonConvert.SerializeObject(scores);
        try
        {
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["SqlServer"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand("UPDATE xztexam SET exquscore=@quscore WHERE examid=@examid", conn))
            {
                cmd.Parameters.Add("@quscore", SqlDbType.NVarChar, -1).Value =
                    string.IsNullOrEmpty(newJson) ? (object)DBNull.Value : newJson;
                cmd.Parameters.Add("@examid", SqlDbType.Int).Value = examid;
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        catch
        {
            context.Response.Write("{\"Stat\":\"dberror\"}");
            return;
        }

        context.Response.Write("{\"Stat\":\"ok\",\"quscore\":" + JsonConvert.SerializeObject(scores.Count == 0 ? "" : newJson) + "}");
    }

    /// <summary>解析逐题分值 JSON，异常时返回空字典（按均分处理）。</summary>
    private static Dictionary<string, decimal> ParseScores(string quscoreJson)
    {
        if (string.IsNullOrEmpty(quscoreJson)) return new Dictionary<string, decimal>();
        try
        {
            Dictionary<string, decimal> d = JsonConvert.DeserializeObject<Dictionary<string, decimal>>(quscoreJson);
            return d ?? new Dictionary<string, decimal>();
        }
        catch
        {
            return new Dictionary<string, decimal>();
        }
    }

    /// <summary>判断题号是否在当前试卷 examdata（格式 题号:序号-(单元)|...）中。</summary>
    private static bool PaperContains(string examdata, string qid)
    {
        foreach (string item in (examdata ?? "").Split('|'))
        {
            if (string.IsNullOrEmpty(item)) continue;
            if (item.Split(':')[0].Trim() == qid) return true;
        }
        return false;
    }

    /// <summary>取试卷题号清单（examdata 格式 题号:序号-(单元)|...）。</summary>
    private static List<string> ParsePaperIds(string examdata)
    {
        List<string> ids = new List<string>();
        foreach (string item in (examdata ?? "").Split('|'))
        {
            if (string.IsNullOrEmpty(item)) continue;
            string sid = item.Split(':')[0].Trim();
            if (sid.Length > 0) ids.Add(sid);
        }
        return ids;
    }

    public bool IsReusable
    {
        get
        {
            return false;
        }
    }
}
