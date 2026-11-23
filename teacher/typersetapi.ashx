<%@ WebHandler Language="C#" Class="typersetapi" %>

using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using Newtonsoft.Json.Linq;

/// <summary>
/// 中文打字「按级别」设置接口（teacher/typerset.aspx 专用）。
///   GET  ?action=get&grade=3   → 该年级实际生效的级别 + 可选级别清单（含每级课数）
///   POST ?action=save          → 保存（JSON: {grade:3, levels:"5,6,13"}；levels="*" 表示全部开放）
///   POST ?action=reset         → 恢复默认（删掉该年级配置行）
/// 级别口径统一走 LearnSite.Common.TypeLevels，身份只认教师 Cookie。
/// </summary>
public class typersetapi : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "application/json";
        context.Response.Charset = "utf-8";
        context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
        context.Response.Cache.SetNoStore();

        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        LearnSite.Model.TeaCook tcook = new LearnSite.Model.TeaCook();
        if (tcook.Hid <= 0) { Write(context, "{\"ok\":false,\"msg\":\"not login\"}"); return; }

        string action = (context.Request["action"] == null ? "" : context.Request["action"]).Trim().ToLower();
        try
        {
            if (action == "get") Get(context);
            else if (action == "save") Save(context);
            else if (action == "reset") Reset(context);
            else Write(context, "{\"ok\":false,\"msg\":\"unknown action\"}");
        }
        catch (Exception ex)
        {
            Write(context, "{\"ok\":false,\"msg\":\"" + JsonEscape(ex.Message) + "\"}");
        }
    }

    private void Get(HttpContext context)
    {
        int grade = ToInt(context.Request["grade"]);
        if (grade < 1 || grade > 9) grade = 1;

        string levels = LearnSite.Common.TypeLevels.ResolveFor(grade);
        JObject res = new JObject();
        res["ok"] = true;
        res["grade"] = grade;
        res["levels"] = levels;
        res["isDefault"] = IsDefaultRow(grade);
        res["all"] = (levels == "*");
        res["items"] = BuildItems(grade, levels);
        Write(context, res.ToString());
    }

    private void Save(HttpContext context)
    {
        JObject obj = JObject.Parse(ReadBody(context));
        int grade = obj.Value<int>("grade");
        string levels = obj.Value<string>("levels");
        if (grade < 1 || grade > 9) { Write(context, "{\"ok\":false,\"msg\":\"bad grade\"}"); return; }

        levels = (levels == null ? "" : levels.Trim());
        if (levels == "*")
        {
            // 全部开放
        }
        else
        {
            levels = LearnSite.Common.TypeLevels.Normalize(levels);
            if (levels == "")
            {
                // 一个级别都不选 = 退回默认，避免学生端出现空白
                Reset(context);
                return;
            }
        }

        LearnSite.BLL.TypeGradeLevel bl = new LearnSite.BLL.TypeGradeLevel();
        bl.Save(grade, levels);

        JObject res = new JObject();
        res["ok"] = true;
        res["grade"] = grade;
        res["levels"] = levels;
        res["isDefault"] = false;
        res["all"] = (levels == "*");
        res["items"] = BuildItems(grade, levels);
        Write(context, res.ToString());
    }

    private void Reset(HttpContext context)
    {
        int grade = ToInt(context.Request["grade"]);
        if (grade < 1 || grade > 6)
        {
            try { grade = JObject.Parse(ReadBody(context)).Value<int>("grade"); }
            catch { grade = 0; }
        }
        if (grade < 1 || grade > 9) { Write(context, "{\"ok\":false,\"msg\":\"bad grade\"}"); return; }

        LearnSite.DBUtility.DbHelperSQL.ExecuteSql("delete from TypeGradeLevel where TgGrade=" + grade);

        string levels = LearnSite.Common.TypeLevels.ResolveFor(grade);
        JObject res = new JObject();
        res["ok"] = true;
        res["grade"] = grade;
        res["levels"] = levels;
        res["isDefault"] = true;
        res["all"] = false;
        res["items"] = BuildItems(grade, levels);
        Write(context, res.ToString());
    }

    /// <summary>
    /// 该年级可选级别：上册 / 下册 / 经典短文（库里已经删掉的级别不出现）
    /// </summary>
    private JArray BuildItems(int grade, string levels)
    {
        DataTable dtLv = Q("select Tllevel,Tltitle from TypeTyperLevel order by Tllevel");
        DataTable dtCnt = Q("select Tlevel,count(*) as n from Typer group by Tlevel");
        Dictionary<int, int> cnt = new Dictionary<int, int>();
        foreach (DataRow r in dtCnt.Rows)
        {
            int lv = ToInt(r["Tlevel"]);
            int n = ToInt(r["n"]);
            if (!cnt.ContainsKey(lv)) cnt.Add(lv, n);
        }

        int extra = LearnSite.Common.TypeLevels.EXTRA_LEVEL;

        // 7~9 年级（初中）默认复习六年级上下册 + 经典短文
        JArray arr = new JArray();
        int[] want;
        if (grade >= 7 && grade <= 9) want = new int[] { 11, 12, extra };
        else want = new int[] { LearnSite.Common.TypeLevels.FirstLevel(grade), LearnSite.Common.TypeLevels.SecondLevel(grade), extra };
        for (int i = 0; i < want.Length; i++)
        {
            int lv = want[i];
            string title = FindTitle(dtLv, lv);
            if (title == null) continue;              // 该级别已被删除
            JObject o = new JObject();
            o["level"] = lv;
            o["title"] = title;
            o["short"] = LearnSite.Common.TypeLevels.ShortName(lv);
            o["count"] = cnt.ContainsKey(lv) ? cnt[lv] : 0;
            o["on"] = (levels == "*") || LearnSite.Common.TypeLevels.Has(levels, lv);
            arr.Add(o);
        }
        return arr;
    }

    private static string FindTitle(DataTable dtLv, int level)
    {
        foreach (DataRow r in dtLv.Rows)
        {
            if (ToInt(r["Tllevel"]) == level) return r["Tltitle"].ToString();
        }
        return null;
    }

    private static bool IsDefaultRow(int grade)
    {
        try
        {
            string v = new LearnSite.BLL.TypeGradeLevel().Get(grade);
            return (v == null || v.Trim() == "");
        }
        catch { return true; }
    }

    // ---------------- 工具 ----------------

    private static DataTable Q(string sql)
    {
        return LearnSite.DBUtility.DbHelperSQL.Query(sql).Tables[0];
    }

    private static int ToInt(object v)
    {
        if (v == null || v == DBNull.Value) return 0;
        if (v is bool) return ((bool)v) ? 1 : 0;
        string s = v.ToString().Trim();
        if (s.Equals("true", StringComparison.OrdinalIgnoreCase)) return 1;
        if (s.Equals("false", StringComparison.OrdinalIgnoreCase)) return 0;
        int r;
        return int.TryParse(s, out r) ? r : 0;
    }

    private static string ReadBody(HttpContext context)
    {
        context.Request.InputStream.Position = 0;
        using (System.IO.StreamReader sr = new System.IO.StreamReader(context.Request.InputStream, Encoding.UTF8))
        {
            return sr.ReadToEnd();
        }
    }

    private static string JsonEscape(string s)
    {
        if (s == null) return "";
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < s.Length; i++)
        {
            char c = s[i];
            if (c == '"' || c == '\\') { sb.Append('\\'); sb.Append(c); }
            else if (c == '\r') { sb.Append("\\r"); }
            else if (c == '\n') { sb.Append("\\n"); }
            else sb.Append(c);
        }
        return sb.ToString();
    }

    private static void Write(HttpContext context, string json)
    {
        context.Response.Write(json);
        context.Response.Flush();
        // 不要用 Response.End()：它抛 ThreadAbortException，会被外层 catch 再写一遍 JSON
        context.ApplicationInstance.CompleteRequest();
    }

    public bool IsReusable
    {
        get { return false; }
    }
}
