<%@ WebHandler Language="C#" Class="typersetapi" %>

using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using Newtonsoft.Json.Linq;

/// <summary>
/// 中文打字「按级别」设置接口（teacher/typerset.aspx 专用）。
///   GET  ?action=get&grade=3   → 当前教师该年级实际生效的级别 + 可选级别清单（含每级课数）
///   POST ?action=save          → 保存（JSON: {grade:3, levels:"5,6,13"}；levels="*" 表示全部开放）
///   POST ?action=reset         → 恢复默认（删掉当前教师该年级配置行）
/// 设置按教师个人 + 年级存储，同一教师所教班级共用；级别口径统一走 LearnSite.Common.TypeLevels。
/// 身份只认教师 Cookie。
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
            if (action == "get") Get(context, tcook.Hid);
            else if (action == "save") Save(context, tcook.Hid);
            else if (action == "reset") Reset(context, tcook.Hid);
            else if (action == "englishget") EnglishGet(context, tcook.Hid);
            else if (action == "englishsave") EnglishSave(context, tcook.Hid);
            else if (action == "englishreset") EnglishReset(context, tcook.Hid);
            else Write(context, "{\"ok\":false,\"msg\":\"unknown action\"}");
        }
        catch (Exception ex)
        {
            Write(context, "{\"ok\":false,\"msg\":\"" + JsonEscape(ex.Message) + "\"}");
        }
    }

    private void Get(HttpContext context, int hid)
    {
        int grade = ToInt(context.Request["grade"]);
        if (grade < 1 || grade > 9) grade = 1;

        string levels = LearnSite.Common.TypeLevels.ResolveFor(hid, grade);
        JObject res = new JObject();
        res["ok"] = true;
        res["grade"] = grade;
        res["levels"] = levels;
        res["isDefault"] = IsDefaultRow(hid, grade);
        res["all"] = (levels == "*");
        res["items"] = BuildItems(grade, levels);
        Write(context, res.ToString());
    }

    private void Save(HttpContext context, int hid)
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
                Reset(context, hid);
                return;
            }
        }

        LearnSite.BLL.TypeGradeLevel bl = new LearnSite.BLL.TypeGradeLevel();
        bl.Save(hid, grade, levels);

        JObject res = new JObject();
        res["ok"] = true;
        res["grade"] = grade;
        res["levels"] = levels;
        res["isDefault"] = false;
        res["all"] = (levels == "*");
        res["items"] = BuildItems(grade, levels);
        Write(context, res.ToString());
    }

    private void Reset(HttpContext context, int hid)
    {
        int grade = ToInt(context.Request["grade"]);
        if (grade < 1 || grade > 6)
        {
            try { grade = JObject.Parse(ReadBody(context)).Value<int>("grade"); }
            catch { grade = 0; }
        }
        if (grade < 1 || grade > 9) { Write(context, "{\"ok\":false,\"msg\":\"bad grade\"}"); return; }

        LearnSite.DBUtility.DbHelperSQL.ExecuteSql("delete from TypeGradeLevel where TgHid=" + hid + " and TgGrade=" + grade);

        string levels = LearnSite.Common.TypeLevels.ResolveFor(hid, grade);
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
    /// 该年级可选级别：按题库 TypeTyperLevel 动态列出全部级别，并标记默认推荐级别
    /// （本年级上下册 + 经典短文；7~9 年级默认六年级上下册 + 经典短文）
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
        List<int> recommended = new List<int>();
        if (grade >= 7 && grade <= 9) recommended.AddRange(new int[] { 11, 12, extra });
        else recommended.AddRange(new int[] { LearnSite.Common.TypeLevels.FirstLevel(grade), LearnSite.Common.TypeLevels.SecondLevel(grade), extra });

        JArray arr = new JArray();
        foreach (DataRow r in dtLv.Rows)
        {
            int lv = ToInt(r["Tllevel"]);
            if (lv <= 0) continue;
            JObject o = new JObject();
            o["level"] = lv;
            o["title"] = r["Tltitle"] == DBNull.Value ? "" : r["Tltitle"].ToString();
            o["short"] = LearnSite.Common.TypeLevels.ShortName(lv);
            o["count"] = cnt.ContainsKey(lv) ? cnt[lv] : 0;
            o["on"] = (levels == "*") || LearnSite.Common.TypeLevels.Has(levels, lv);
            o["recommended"] = recommended.Contains(lv);
            arr.Add(o);
        }
        return arr;
    }

    private static bool IsDefaultRow(int hid, int grade)
    {
        try
        {
            string v = new LearnSite.BLL.TypeGradeLevel().Get(hid, grade);
            return (v == null || v.Trim() == "");
        }
        catch { return true; }
    }

    // ---------------- 英文词库开放设置（与中文文章级别设置同一口径，按教师 + 年级） ----------------

    private void EnglishGet(HttpContext context, int hid)
    {
        int grade = ToInt(context.Request["grade"]);
        if (grade < 1 || grade > 9) grade = 1;
        string levels = LearnSite.Common.TypeEnglishLevels.ResolveFor(hid, grade);
        JObject res = BuildEnglishResponse(hid, grade, levels, IsEnglishDefaultRow(hid, grade));
        Write(context, res.ToString());
    }

    private void EnglishSave(HttpContext context, int hid)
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
            levels = LearnSite.Common.TypeEnglishLevels.Normalize(levels);
            if (levels == "")
            {
                // 一个级别都不选 = 退回默认，避免学生端出现空白（此处请求体已读，直接按 grade 清空）
                LearnSite.DBUtility.DbHelperSQL.ExecuteSql("delete from TypeEnglishGradeLevel where TeleHid=" + hid + " and TeleGrade=" + grade);
                string defLevels = LearnSite.Common.TypeEnglishLevels.ResolveFor(hid, grade);
                Write(context, BuildEnglishResponse(hid, grade, defLevels, true).ToString());
                return;
            }
        }

        int exists = ToInt(Q("select count(1) from TypeEnglishGradeLevel where TeleHid=" + hid + " and TeleGrade=" + grade).Rows[0][0]);
        if (exists > 0)
        {
            LearnSite.DBUtility.DbHelperSQL.ExecuteSql(
                "update TypeEnglishGradeLevel set TeleLevels='" + levels + "',TeleUpdated=getdate() where TeleHid=" + hid + " and TeleGrade=" + grade);
        }
        else
        {
            LearnSite.DBUtility.DbHelperSQL.ExecuteSql(
                "insert into TypeEnglishGradeLevel(TeleHid,TeleGrade,TeleLevels,TeleUpdated) values(" + hid + "," + grade + ",'" + levels + "',getdate())");
        }

        JObject res = BuildEnglishResponse(hid, grade, levels, false);
        Write(context, res.ToString());
    }

    private void EnglishReset(HttpContext context, int hid)
    {
        int grade = ToInt(context.Request["grade"]);
        if (grade < 1 || grade > 9)
        {
            try { grade = JObject.Parse(ReadBody(context)).Value<int>("grade"); }
            catch { grade = 0; }
        }
        if (grade < 1 || grade > 9) { Write(context, "{\"ok\":false,\"msg\":\"bad grade\"}"); return; }

        LearnSite.DBUtility.DbHelperSQL.ExecuteSql("delete from TypeEnglishGradeLevel where TeleHid=" + hid + " and TeleGrade=" + grade);
        string levels = LearnSite.Common.TypeEnglishLevels.ResolveFor(hid, grade);
        JObject res = BuildEnglishResponse(hid, grade, levels, true);
        Write(context, res.ToString());
    }

    private static bool IsEnglishDefaultRow(int hid, int grade)
    {
        try
        {
            DataTable dt = Q("select top 1 TeleLevels from TypeEnglishGradeLevel where TeleHid=" + hid + " and TeleGrade=" + grade);
            if (dt.Rows.Count == 0) return true;
            string v = dt.Rows[0]["TeleLevels"] == null || dt.Rows[0]["TeleLevels"] == DBNull.Value ? "" : dt.Rows[0]["TeleLevels"].ToString();
            return v.Trim() == "";
        }
        catch { return true; }
    }

    private JObject BuildEnglishResponse(int hid, int grade, string levels, bool isDefault)
    {
        JObject res = new JObject();
        res["ok"] = true;
        res["grade"] = grade;
        res["levels"] = levels;
        res["isDefault"] = isDefault;
        res["all"] = (levels == "*");
        res["items"] = BuildEnglishItems(levels);
        return res;
    }

    private JArray BuildEnglishItems(string levels)
    {
        DataTable dt = Q(@"select lv.Ellevel, lv.Eltitle, lv.Elcustom,
                (select count(1) from TypeEnglishList l where l.Eglevel=lv.Ellevel and l.Egstatus<>0) as onLists,
                (select count(1) from TypeEnglishList l where l.Eglevel=lv.Ellevel) as totalLists,
                (select count(1) from TypeEnglishWord w inner join TypeEnglishList l on w.Ewlist=l.Egid
                    where l.Eglevel=lv.Ellevel and l.Egstatus<>0) as onWords
            from TypeEnglishLevel lv order by lv.Ellevel");
        JArray arr = new JArray();
        foreach (DataRow r in dt.Rows)
        {
            int lv = ToInt(r["Ellevel"]);
            if (lv <= 0) continue;
            int custom = ToInt(r["Elcustom"]);
            JObject o = new JObject();
            o["level"] = lv;
            o["title"] = r["Eltitle"] == DBNull.Value ? "" : r["Eltitle"].ToString();
            o["short"] = custom == 0 ? "内置" : "自定义";
            o["count"] = ToInt(r["onWords"]);
            o["lists"] = ToInt(r["onLists"]);
            o["totalLists"] = ToInt(r["totalLists"]);
            o["on"] = (levels == "*") || LearnSite.Common.TypeEnglishLevels.Has(levels, lv);
            o["recommended"] = (custom == 0);
            arr.Add(o);
        }
        return arr;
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
