<%@ WebHandler Language="C#" Class="typechineseapi" %>

using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

/// <summary>
/// 拼音词语「级-课程」教师端接口（与 typercourse.ashx 同一套前端模式）。
///   GET  ?action=course      级定义 + 全部词语（含当前教师是否可删除）
///   POST ?action=coursesave  批量保存（JSON: {items:[...]}，items[].tid 为 0 表示新增）
///   POST ?action=leveladd    新增级别
///   POST ?action=leveldel    删除自定义级别（仅当级别内没有内置课或其他教师的课时）
/// 新增的课所有教师共用，但删除仅允许创建教师本人操作。
/// 身份只认教师 Cookie。
/// </summary>
public class typechineseapi : IHttpHandler
{
    private const int MAX_LEVEL = 30;
    private const int MAX_LESSON = 999;
    private const int MAX_CHARS = 400;   // 词语列表：约 40 个四字词语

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
            else if (action == "coursesave") CourseSave(context, hid);
            else if (action == "coursedel") CourseDel(context, hid);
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
        DataTable dtLv = Q("select Nllevel,Nltitle,Nlcustom from TypeChineseLevel order by Nllevel");
        foreach (DataRow row in dtLv.Rows)
        {
            JObject o = new JObject();
            o["level"] = ToInt(row["Nllevel"]);
            o["title"] = ToStr(row["Nltitle"]);
            o["custom"] = ToInt(row["Nlcustom"]);
            levels.Add(o);
        }

        JArray arr = new JArray();
        DataTable dt = Q("select Nid,Nlevel,Nlesson,Ntitle,cast(Ncontent as nvarchar(max)) Ncontent,Nstatus,Ncustom,Nowner from Chinese where Nlevel is not null order by Nlevel,Nlesson");
        foreach (DataRow row in dt.Rows)
        {
            int custom = ToInt(row["Ncustom"]);
            int owner = ToInt(row["Nowner"]);
            JObject o = new JObject();
            o["tid"] = ToInt(row["Nid"]);
            o["level"] = ToInt(row["Nlevel"]);
            o["lesson"] = ToInt(row["Nlesson"]);
            o["title"] = ToStr(row["Ntitle"]);
            o["content"] = ToStr(row["Ncontent"]);
            o["status"] = ToInt(row["Nstatus"]);
            o["custom"] = custom;
            o["canDel"] = (custom == 1 && owner == hid);
            arr.Add(o);
        }

        JObject res = new JObject();
        res["ok"] = true;
        res["levels"] = levels;
        res["list"] = arr;
        Write(context, res.ToString(Formatting.None));
    }

    private void CourseSave(HttpContext context, int hid)
    {
        if (!RequirePost(context)) return;
        string body = ReadBody(context);
        if (body.Length == 0 || body.Length > 400000) { Write(context, "{\"ok\":false,\"msg\":\"bad payload\"}"); return; }

        JObject obj = JObject.Parse(body);
        JArray items = obj["items"] as JArray;
        if (items == null || items.Count == 0) { Write(context, "{\"ok\":true,\"saved\":0,\"total\":0}"); return; }

        int ok = 0;
        StringBuilder err = new StringBuilder();
        foreach (JToken t in items)
        {
            int tid = t.Value<int>("tid");
            int level = t.Value<int>("level");
            int lesson = t.Value<int>("lesson");
            string title = t.Value<string>("title");
            string content = t.Value<string>("content");
            int status = t.Value<int>("status");
            int custom = t.Value<int>("custom");

            if (level < 1 || level > MAX_LEVEL) { err.Append("级别越界;"); continue; }
            if (lesson < 1 || lesson > MAX_LESSON) { err.Append("课号越界;"); continue; }

            title = (title == null) ? null : title.Trim();
            content = (content == null) ? null : content.Replace("\r\n", "\n").Trim();
            if (title != null && title.Length > 100) title = title.Substring(0, 100);
            if (title != null && title.Length == 0) title = null;

            // 字数与前端一致：不数空白（换行/空格）
            if (content != null && CharCount(content) > MAX_CHARS)
            {
                err.Append("第 " + level + "-" + lesson + " 课词语 " + CharCount(content) + " 字超 " + MAX_CHARS + ";");
                continue;
            }
            if (status != 0) status = 1;

            int rows;
            if (tid > 0)
            {
                // 不修改 Ncustom/Nowner，保留原课程归属
                rows = LearnSite.DBUtility.DbHelperSQL.ExecuteSql(
                    "update Chinese set Nlevel=@lv,Nlesson=@ls,Ntitle=isnull(@ti,Ntitle),Ncontent=isnull(@ct,Ncontent),Nstatus=@st where Nid=@tid",
                    P("@lv", level), P("@ls", lesson), P("@ti", title), P("@ct", content),
                    P("@st", status), P("@tid", tid));
            }
            else
            {
                if (string.IsNullOrEmpty(content)) { err.Append("新增课必须有词语内容;"); continue; }
                rows = LearnSite.DBUtility.DbHelperSQL.ExecuteSql(
                    "insert into Chinese(Ntitle,Ncontent,Nlevel,Nlesson,Nstatus,Ncustom,Nowner) values(@ti,@ct,@lv,@ls,@st,1,@hid)",
                    P("@ti", title), P("@ct", content), P("@lv", level), P("@ls", lesson), P("@st", status), P("@hid", hid));
            }
            if (rows > 0) ok++;
            else err.Append("第 " + level + "-" + lesson + " 课未写入;");
        }

        JObject res = new JObject();
        res["ok"] = true;
        res["saved"] = ok;
        res["total"] = items.Count;
        if (err.Length > 0) res["err"] = err.ToString();
        Write(context, res.ToString(Formatting.None));
    }

    private void CourseDel(HttpContext context, int hid)
    {
        if (!RequirePost(context)) return;
        JObject obj = JObject.Parse(ReadBody(context));
        int tid = obj.Value<int>("tid");
        if (tid <= 0)
        {
            int level = obj.Value<int>("level");
            int lesson = obj.Value<int>("lesson");
            DataTable dt = Q("select top 1 Nid from Chinese where Nlevel=@lv and Nlesson=@ls and Ncustom=1 and Nowner=@hid",
                P("@lv", level), P("@ls", lesson), P("@hid", hid));
            if (dt.Rows.Count > 0) tid = ToInt(dt.Rows[0]["Nid"]);
        }
        if (tid <= 0) { Write(context, "{\"ok\":false,\"msg\":\"只能删除自己添加的课\"}"); return; }
        int n = LearnSite.DBUtility.DbHelperSQL.ExecuteSql(
            "delete from Chinese where Nid=@tid and Ncustom=1 and Nowner=@hid", P("@tid", tid), P("@hid", hid));
        if (n > 0) Write(context, "{\"ok\":true}");
        else Write(context, "{\"ok\":false,\"msg\":\"只能删除自己添加的课\"}");
    }

    private void LevelAdd(HttpContext context)
    {
        if (!RequirePost(context)) return;
        JObject obj = JObject.Parse(ReadBody(context));
        string title = obj.Value<string>("title");
        title = (title == null) ? "" : title.Trim();
        if (title.Length == 0 || title.Length > 50) { Write(context, "{\"ok\":false,\"msg\":\"级别标题需 1~50 字\"}"); return; }

        int max = 0;
        DataTable dt = Q("select isnull(max(Nllevel),0) m from TypeChineseLevel");
        if (dt.Rows.Count > 0) max = ToInt(dt.Rows[0]["m"]);
        int level = max + 1;
        if (level > MAX_LEVEL) { Write(context, "{\"ok\":false,\"msg\":\"级别数已达上限\"}"); return; }

        LearnSite.DBUtility.DbHelperSQL.ExecuteSql(
            "insert into TypeChineseLevel(Nllevel,Nltitle,Nlcustom,Nlupdated) values(@lv,@ti,1,getdate())",
            P("@lv", level), P("@ti", title));
        Write(context, "{\"ok\":true,\"level\":" + level + "}");
    }

    private void LevelDel(HttpContext context, int hid)
    {
        if (!RequirePost(context)) return;
        JObject obj = JObject.Parse(ReadBody(context));
        int level = obj.Value<int>("level");
        if (level <= 0) { Write(context, "{\"ok\":false,\"msg\":\"bad level\"}"); return; }
        DataTable dtLv = Q("select Nlcustom from TypeChineseLevel where Nllevel=@lv", P("@lv", level));
        if (dtLv.Rows.Count == 0) { Write(context, "{\"ok\":false,\"msg\":\"级别不存在\"}"); return; }
        if (ToInt(dtLv.Rows[0]["Nlcustom"]) != 1) { Write(context, "{\"ok\":false,\"msg\":\"内置级别不能删除\"}"); return; }
        int others = ToInt(Q("select count(1) from Chinese where Nlevel=@lv and (Ncustom=0 or isnull(Nowner,0)<>@hid)",
            P("@lv", level), P("@hid", hid)).Rows[0][0]);
        if (others > 0) { Write(context, "{\"ok\":false,\"msg\":\"该级别内还有内置课或其他教师添加的课，不能删除\"}"); return; }
        LearnSite.DBUtility.DbHelperSQL.ExecuteSql("delete from Chinese where Nlevel=@lv and Ncustom=1 and Nowner=@hid",
            P("@lv", level), P("@hid", hid));
        int n = LearnSite.DBUtility.DbHelperSQL.ExecuteSql("delete from TypeChineseLevel where Nllevel=@lv and Nlcustom=1", P("@lv", level));
        Write(context, "{\"ok\":" + (n > 0 ? "true" : "false") + "}");
    }

    // ---------------- 工具 ----------------
    /// <summary>DbHelperSQL.Query 返回 DataSet，这里收口成 DataTable</summary>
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

    private static int CharCount(string s)
    {
        int n = 0;
        for (int i = 0; i < s.Length; i++) { if (!char.IsWhiteSpace(s[i])) n++; }
        return n;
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

    private static int ToInt(object v)
    {
        if (v == null || v == DBNull.Value) return 0;
        // bit 列装箱成 bool，ToString() 是 "True"/"False"，直接 int.TryParse 会返 0
        if (v is bool) return ((bool)v) ? 1 : 0;
        string s = v.ToString().Trim();
        if (s.Equals("true", StringComparison.OrdinalIgnoreCase)) return 1;
        if (s.Equals("false", StringComparison.OrdinalIgnoreCase)) return 0;
        int r;
        return int.TryParse(s, out r) ? r : 0;
    }

    private static string ToStr(object v)
    {
        return (v == null || v == DBNull.Value) ? "" : v.ToString();
    }

    private static string JsonEscape(string s)
    {
        if (string.IsNullOrEmpty(s)) return "";
        StringBuilder sb = new StringBuilder(s.Length + 8);
        for (int i = 0; i < s.Length; i++)
        {
            char c = s[i];
            switch (c)
            {
                case '\\': sb.Append("\\\\"); break;
                case '"': sb.Append("\\\""); break;
                case '\r': sb.Append("\\r"); break;
                case '\n': sb.Append("\\n"); break;
                case '\t': sb.Append("\\t"); break;
                default: sb.Append(c); break;
            }
        }
        return sb.ToString();
    }

    public bool IsReusable { get { return false; } }
}
