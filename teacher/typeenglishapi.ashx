<%@ WebHandler Language="C#" Class="typeenglishapi" %>

using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

/// <summary>
/// 英文词库「级别 → 词表 → 单词」教师端接口（与 typercourse.ashx / typechineseapi.ashx 同一套模式）。
///   GET  ?action=course       级定义 + 全部词表与单词（含当前教师是否可删除）
///   POST ?action=listsave     批量保存词表状态/标题/单词（JSON: {items:[...]}，id=0 表示新增）
///   POST ?action=listdel      删除自己添加的词表
///   POST ?action=leveladd     新增自定义级别
///   POST ?action=leveldel     删除自定义级别（仅当级别内没有内置词表或其他教师的词表）
/// 身份只认教师 Cookie。
/// </summary>
public class typeenglishapi : IHttpHandler
{
    private const int MAX_LEVEL = 50;
    private const int MAX_LESSON = 999;
    private const int MAX_WORDS = 500;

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
        int hid = tcook.Hid;
        try
        {
            if (action == "course") Course(context, hid);
            else if (action == "listsave") ListSave(context, hid);
            else if (action == "listdel") ListDel(context, hid);
            else if (action == "leveladd") LevelAdd(context);
            else if (action == "leveldel") LevelDel(context, hid);
            else Write(context, "{\"ok\":false,\"msg\":\"unknown action\"}");
        }
        catch (Exception ex)
        {
            Write(context, "{\"ok\":false,\"msg\":\"" + JsonEscape(ex.Message) + "\"}");
        }
    }

    private void Course(HttpContext context, int hid)
    {
        JArray levels = new JArray();
        DataTable dtLv = Q("select Ellevel,Eltitle,Elcustom from TypeEnglishLevel order by Ellevel");
        foreach (DataRow row in dtLv.Rows)
        {
            JObject o = new JObject();
            o["level"] = ToInt(row["Ellevel"]);
            o["title"] = ToStr(row["Eltitle"]);
            o["custom"] = ToInt(row["Elcustom"]);
            levels.Add(o);
        }

        // 一次性读出全部单词，按词表拼接成「word | 释义」文本供前端编辑
        Dictionary<int, List<string>> wordLines = new Dictionary<int, List<string>>();
        DataTable dtWords = Q("select Ewlist,Ewword,Ewmeaning from TypeEnglishWord order by Ewlist,Ewsort,Ewid");
        foreach (DataRow row in dtWords.Rows)
        {
            int lid = ToInt(row["Ewlist"]);
            string word = ToStr(row["Ewword"]);
            string meaning = ToStr(row["Ewmeaning"]).Replace("\r", " ").Replace("\n", " ");
            string line = string.IsNullOrEmpty(meaning) ? word : (word + " | " + meaning);
            if (!wordLines.ContainsKey(lid)) wordLines[lid] = new List<string>();
            wordLines[lid].Add(line);
        }

        JArray arr = new JArray();
        DataTable dt = Q("select Egid,Eglevel,Eglesson,Egtitle,Egstatus,Egcustom,Egowner from TypeEnglishList order by Eglevel,Eglesson,Egid");
        foreach (DataRow row in dt.Rows)
        {
            int id = ToInt(row["Egid"]);
            int custom = ToInt(row["Egcustom"]);
            int owner = ToInt(row["Egowner"]);
            List<string> lines = wordLines.ContainsKey(id) ? wordLines[id] : new List<string>();
            JObject o = new JObject();
            o["id"] = id;
            o["level"] = ToInt(row["Eglevel"]);
            o["lesson"] = ToInt(row["Eglesson"]);
            o["title"] = ToStr(row["Egtitle"]);
            o["status"] = ToInt(row["Egstatus"]);
            o["custom"] = custom;
            o["canDel"] = (custom == 1 && owner == hid);
            o["wordCount"] = lines.Count;
            o["wordsText"] = string.Join("\n", lines.ToArray());
            arr.Add(o);
        }

        JObject res = new JObject();
        res["ok"] = true;
        res["levels"] = levels;
        res["list"] = arr;
        Write(context, res.ToString(Formatting.None));
    }

    private void ListSave(HttpContext context, int hid)
    {
        if (!RequirePost(context)) return;
        string body = ReadBody(context);
        if (body.Length == 0 || body.Length > 800000) { Write(context, "{\"ok\":false,\"msg\":\"bad payload\"}"); return; }

        JObject obj = JObject.Parse(body);
        JArray items = obj["items"] as JArray;
        if (items == null || items.Count == 0) { Write(context, "{\"ok\":true,\"saved\":0,\"total\":0}"); return; }

        int ok = 0;
        StringBuilder err = new StringBuilder();
        foreach (JToken t in items)
        {
            int id = t.Value<int>("id");
            int level = t.Value<int>("level");
            int lesson = t.Value<int>("lesson");
            string title = t.Value<string>("title");
            int status = t.Value<int>("status");
            JToken wordsToken = t["wordsText"];
            string wordsText = (wordsToken == null || wordsToken.Type == JTokenType.Null) ? null : wordsToken.ToString();

            if (level < 1 || level > MAX_LEVEL) { err.Append("级别越界;"); continue; }
            if (lesson < 1 || lesson > MAX_LESSON) { err.Append("词表号越界;"); continue; }
            if (!LevelExists(level)) { err.Append("级别不存在;"); continue; }

            title = (title == null) ? "" : title.Trim();
            if (title.Length > 100) title = title.Substring(0, 100);
            if (title.Length == 0) title = "词表" + lesson;
            if (status != 0) status = 1;

            int existingCustom = -1;
            int existingOwner = 0;
            if (id > 0)
            {
                DataTable dtOld = Q("select Egcustom,Egowner from TypeEnglishList where Egid=@id", P("@id", id));
                if (dtOld.Rows.Count == 0) { err.Append("词表不存在;"); continue; }
                existingCustom = ToInt(dtOld.Rows[0]["Egcustom"]);
                existingOwner = ToInt(dtOld.Rows[0]["Egowner"]);
                if (existingCustom == 1 && existingOwner != hid) { err.Append("只能修改自己添加的词表;"); continue; }
            }

            DataTable dtDup = Q("select top 1 Egid from TypeEnglishList where Eglevel=@lv and Eglesson=@ls and Egid<>@id",
                P("@lv", level), P("@ls", lesson), P("@id", id));
            if (dtDup.Rows.Count > 0) { err.Append("第 " + level + " 级词表号 " + lesson + " 已存在;"); continue; }

            List<string[]> words = null;
            if (wordsText != null)
            {
                string parseErr;
                words = ParseWords(wordsText, out parseErr);
                if (parseErr.Length > 0) { err.Append(parseErr); continue; }
                if (words.Count == 0) { err.Append("词表内容不能为空，请按「单词 | 释义」每行一个填写;"); continue; }
            }
            else if (id <= 0)
            {
                err.Append("新增词表必须有单词内容;");
                continue;
            }

            int listId = id;
            if (id > 0)
            {
                LearnSite.DBUtility.DbHelperSQL.ExecuteSql(
                    "update TypeEnglishList set Eglevel=@lv,Eglesson=@ls,Egtitle=@ti,Egstatus=@st,Egupdated=getdate() where Egid=@id",
                    P("@lv", level), P("@ls", lesson), P("@ti", title), P("@st", status), P("@id", id));
            }
            else
            {
                LearnSite.DBUtility.DbHelperSQL.ExecuteSql(
                    "insert into TypeEnglishList(Eglevel,Eglesson,Egtitle,Egstatus,Egcustom,Egowner,Egupdated) values(@lv,@ls,@ti,@st,1,@hid,getdate())",
                    P("@lv", level), P("@ls", lesson), P("@ti", title), P("@st", status), P("@hid", hid));
                DataTable dtNew = Q("select top 1 Egid from TypeEnglishList where Eglevel=@lv and Eglesson=@ls order by Egid desc",
                    P("@lv", level), P("@ls", lesson));
                listId = dtNew.Rows.Count > 0 ? ToInt(dtNew.Rows[0]["Egid"]) : 0;
                if (listId <= 0) { err.Append("词表写入失败;"); continue; }
            }

            if (words != null && listId > 0)
            {
                LearnSite.DBUtility.DbHelperSQL.ExecuteSql("delete from TypeEnglishWord where Ewlist=@id", P("@id", listId));
                for (int i = 0; i < words.Count; i++)
                {
                    LearnSite.DBUtility.DbHelperSQL.ExecuteSql(
                        "insert into TypeEnglishWord(Ewlist,Ewsort,Ewword,Ewmeaning,Ewupdated) values(@lid,@so,@wd,@mn,getdate())",
                        P("@lid", listId), P("@so", i + 1), P("@wd", words[i][0]), P("@mn", words[i][1]));
                }
            }
            ok++;
        }

        JObject res = new JObject();
        res["ok"] = true;
        res["saved"] = ok;
        res["total"] = items.Count;
        if (err.Length > 0) res["err"] = err.ToString();
        Write(context, res.ToString(Formatting.None));
    }

    /// <summary>解析「word | 中文释义」多行文本：支持 |、Tab、＝、= 作为分隔；单词可含空格/撇号/连字符</summary>
    private static List<string[]> ParseWords(string text, out string error)
    {
        error = "";
        List<string[]> list = new List<string[]>();
        HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        string normalized = (text == null ? "" : text.Replace("\r\n", "\n").Replace("\r", "\n"));
        string[] lines = normalized.Split('\n');
        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            if (line.Length == 0) continue;
            string word = line;
            string meaning = "";
            int cut = -1;
            char[] seps = new char[] { '|', '\t', '＝', '=' };
            for (int k = 0; k < line.Length; k++)
            {
                if (Array.IndexOf(seps, line[k]) >= 0) { cut = k; break; }
            }
            if (cut >= 0)
            {
                word = line.Substring(0, cut).Trim();
                meaning = line.Substring(cut + 1).Trim();
            }
            word = Regex.Replace(word, @"\s+", " ");
            if (word.Length == 0 || word.Length > 100) { error = "第 " + (i + 1) + " 行单词长度需为 1~100 个字符;"; return list; }
            if (!IsValidWord(word)) { error = "第 " + (i + 1) + " 行单词「" + word + "」包含不支持的字符（仅支持英文字母、数字、空格、撇号、连字符和点）;"; return list; }
            meaning = Regex.Replace(meaning, @"\s+", " ").Trim();
            if (meaning.Length > 200) meaning = meaning.Substring(0, 200);
            if (!seen.Add(word)) continue;
            list.Add(new string[] { word, meaning });
            if (list.Count > MAX_WORDS) { error = "单词数超过上限 " + MAX_WORDS + " 个，请拆成多个词表;"; return list; }
        }
        return list;
    }

    private static bool IsValidWord(string word)
    {
        bool hasLetter = false;
        for (int i = 0; i < word.Length; i++)
        {
            char c = word[i];
            if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z')) { hasLetter = true; continue; }
            if ((c >= '0' && c <= '9') || c == ' ' || c == '\'' || c == '’' || c == '-' || c == '.') continue;
            return false;
        }
        return hasLetter;
    }

    private void ListDel(HttpContext context, int hid)
    {
        if (!RequirePost(context)) return;
        JObject obj = JObject.Parse(ReadBody(context));
        int id = obj.Value<int>("id");
        if (id <= 0) { Write(context, "{\"ok\":false,\"msg\":\"bad id\"}"); return; }
        DataTable dt = Q("select Egcustom,Egowner from TypeEnglishList where Egid=@id", P("@id", id));
        if (dt.Rows.Count == 0) { Write(context, "{\"ok\":false,\"msg\":\"词表不存在\"}"); return; }
        if (ToInt(dt.Rows[0]["Egcustom"]) != 1 || ToInt(dt.Rows[0]["Egowner"]) != hid)
        {
            Write(context, "{\"ok\":false,\"msg\":\"只能删除自己添加的词表\"}");
            return;
        }
        LearnSite.DBUtility.DbHelperSQL.ExecuteSql("delete from TypeEnglishWord where Ewlist=@id", P("@id", id));
        int n = LearnSite.DBUtility.DbHelperSQL.ExecuteSql("delete from TypeEnglishList where Egid=@id and Egcustom=1 and Egowner=@hid",
            P("@id", id), P("@hid", hid));
        Write(context, n > 0 ? "{\"ok\":true}" : "{\"ok\":false,\"msg\":\"删除失败\"}");
    }

    private void LevelAdd(HttpContext context)
    {
        if (!RequirePost(context)) return;
        JObject obj = JObject.Parse(ReadBody(context));
        string title = obj.Value<string>("title");
        title = (title == null) ? "" : title.Trim();
        if (title.Length == 0 || title.Length > 50) { Write(context, "{\"ok\":false,\"msg\":\"级别标题需 1~50 字\"}"); return; }

        int max = 0;
        DataTable dt = Q("select isnull(max(Ellevel),0) m from TypeEnglishLevel");
        if (dt.Rows.Count > 0) max = ToInt(dt.Rows[0]["m"]);
        int level = max + 1;
        if (level > MAX_LEVEL) { Write(context, "{\"ok\":false,\"msg\":\"级别数已达上限\"}"); return; }

        LearnSite.DBUtility.DbHelperSQL.ExecuteSql(
            "insert into TypeEnglishLevel(Ellevel,Eltitle,Elcustom,Elupdated) values(@lv,@ti,1,getdate())",
            P("@lv", level), P("@ti", title));
        Write(context, "{\"ok\":true,\"level\":" + level + "}");
    }

    private void LevelDel(HttpContext context, int hid)
    {
        if (!RequirePost(context)) return;
        JObject obj = JObject.Parse(ReadBody(context));
        int level = obj.Value<int>("level");
        if (level <= 0) { Write(context, "{\"ok\":false,\"msg\":\"bad level\"}"); return; }
        DataTable dtLv = Q("select Elcustom from TypeEnglishLevel where Ellevel=@lv", P("@lv", level));
        if (dtLv.Rows.Count == 0) { Write(context, "{\"ok\":false,\"msg\":\"级别不存在\"}"); return; }
        if (ToInt(dtLv.Rows[0]["Elcustom"]) != 1) { Write(context, "{\"ok\":false,\"msg\":\"内置级别不能删除\"}"); return; }

        int others = ToInt(Q("select count(1) from TypeEnglishList where Eglevel=@lv and (Egcustom=0 or isnull(Egowner,0)<>@hid)",
            P("@lv", level), P("@hid", hid)).Rows[0][0]);
        if (others > 0) { Write(context, "{\"ok\":false,\"msg\":\"该级别内还有内置词表或其他教师添加的词表，不能删除\"}"); return; }

        LearnSite.DBUtility.DbHelperSQL.ExecuteSql(
            "delete from TypeEnglishWord where Ewlist in (select Egid from TypeEnglishList where Eglevel=@lv and Egcustom=1 and Egowner=@hid)",
            P("@lv", level), P("@hid", hid));
        LearnSite.DBUtility.DbHelperSQL.ExecuteSql(
            "delete from TypeEnglishList where Eglevel=@lv and Egcustom=1 and Egowner=@hid",
            P("@lv", level), P("@hid", hid));
        int n = LearnSite.DBUtility.DbHelperSQL.ExecuteSql(
            "delete from TypeEnglishLevel where Ellevel=@lv and Elcustom=1", P("@lv", level));
        Write(context, n > 0 ? "{\"ok\":true}" : "{\"ok\":false}");
    }

    // ---------------- 工具 ----------------
    private static bool LevelExists(int level)
    {
        DataTable dt = Q("select count(1) from TypeEnglishLevel where Ellevel=@lv", P("@lv", level));
        return dt.Rows.Count > 0 && ToInt(dt.Rows[0][0]) > 0;
    }

    private static DataTable Q(string sql, params System.Data.SqlClient.SqlParameter[] ps)
    {
        return LearnSite.DBUtility.DbHelperSQL.Query(sql, ps).Tables[0];
    }

    private static System.Data.SqlClient.SqlParameter P(string name, object val)
    {
        System.Data.SqlClient.SqlParameter p;
        if (val is int) { p = new System.Data.SqlClient.SqlParameter(name, SqlDbType.Int); p.Value = val; }
        else if (val == null) { p = new System.Data.SqlClient.SqlParameter(name, SqlDbType.NVarChar, 4000); p.Value = DBNull.Value; }
        else { p = new System.Data.SqlClient.SqlParameter(name, SqlDbType.NVarChar, -1); p.Value = val.ToString(); }
        return p;
    }

    private static int ToInt(object v)
    {
        if (v == null || v == DBNull.Value) return 0;
        if (v is bool) return ((bool)v) ? 1 : 0;
        int n;
        if (v is int) return (int)v;
        return int.TryParse(v.ToString(), out n) ? n : 0;
    }

    private static string ToStr(object v)
    {
        return (v == null || v == DBNull.Value) ? "" : v.ToString();
    }

    private bool RequirePost(HttpContext context)
    {
        if (context.Request.HttpMethod.ToUpper() != "POST")
        {
            Write(context, "{\"ok\":false,\"msg\":\"post required\"}");
            return false;
        }
        return true;
    }

    private string ReadBody(HttpContext context)
    {
        using (StreamReader sr = new StreamReader(context.Request.InputStream, Encoding.UTF8))
        {
            return sr.ReadToEnd();
        }
    }

    private static void Write(HttpContext context, string json)
    {
        context.Response.Write(json);
        context.Response.Flush();
    }

    private static string JsonEscape(string s)
    {
        if (s == null) return "";
        return s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", " ").Replace("\n", " ");
    }

    public bool IsReusable
    {
        get { return false; }
    }
}
