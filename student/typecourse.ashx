<%@ WebHandler Language="C#" Class="TypeCourse" %>

using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web;
using LearnSite.DBUtility;

/// <summary>
/// 打字课程进度接口（学生端 typecourse.js 专用）
///   GET  ?action=get&mod=py|cn   → {"ok":true,"stu":"20210101","items":[{"cid":1123,"done":1,"pos":15,"best":0}, ...]}
///   POST ?action=save             body {"mod":"py","items":[{"cid":1123,"done":1,"pos":15,"best":0}, ...]}
///                                 → {"ok":true,"saved":3}
/// 学号一律取自 Cookie（Cook），前端传什么学号都不认，避免互相覆盖。
/// </summary>
public class TypeCourse : IHttpHandler
{
    public void ProcessRequest(HttpContext ctx)
    {
        ctx.Response.ContentEncoding = Encoding.UTF8;
        ctx.Response.Charset = "utf-8";
        ctx.Response.ContentType = "application/json; charset=utf-8";
        ctx.Response.Cache.SetCacheability(HttpCacheability.NoCache);
        ctx.Response.Cache.SetNoStore();

        LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
        string snum = cook.Snum == null ? "" : cook.Snum.Trim();
        int sid = cook.Sid;
        if (snum == "" || sid <= 0)
        {
            Write(ctx, "{\"ok\":false,\"msg\":\"not login\"}");
            return;
        }

        string action = (ctx.Request.QueryString["action"] + "").Trim().ToLower();
        if (action == "save")
        {
            Save(ctx, snum, sid);
            return;
        }
        Get(ctx, snum, ctx.Request.QueryString["mod"]);
    }

    /// <summary>取该生的进度（可按模块过滤）</summary>
    private void Get(HttpContext ctx, string snum, string mod)
    {
        mod = NormMod(mod);
        StringBuilder sql = new StringBuilder();
        sql.Append("SELECT TcMod,TcCid,TcDone,TcPos,TcBest FROM TypeCourseProgress WHERE TcSnum=@s");
        if (mod != "") sql.Append(" AND TcMod=@m");

        SqlParameter[] ps = mod == ""
            ? new SqlParameter[] { new SqlParameter("@s", snum) }
            : new SqlParameter[] { new SqlParameter("@s", snum), new SqlParameter("@m", mod) };

        DataSet ds = DbHelperSQL.Query(sql.ToString(), ps);
        StringBuilder sb = new StringBuilder();
        sb.Append("{\"ok\":true,\"stu\":\"").Append(J(snum)).Append("\",\"items\":[");
        DataTable dt = ds.Tables[0];
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            if (i > 0) sb.Append(",");
            sb.Append("{\"mod\":\"").Append(J(dt.Rows[i]["TcMod"].ToString())).Append("\"");
            sb.Append(",\"cid\":").Append(ToInt(dt.Rows[i]["TcCid"]));
            sb.Append(",\"done\":").Append(ToBool(dt.Rows[i]["TcDone"]) ? 1 : 0);
            sb.Append(",\"pos\":").Append(ToInt(dt.Rows[i]["TcPos"]));
            sb.Append(",\"best\":").Append(ToInt(dt.Rows[i]["TcBest"]));
            sb.Append("}");
        }
        sb.Append("]}");
        Write(ctx, sb.ToString());
    }

    /// <summary>批量写入（有则更新、无则插入）</summary>
    private void Save(HttpContext ctx, string snum, int sid)
    {
        string body;
        using (System.IO.StreamReader sr = new System.IO.StreamReader(ctx.Request.InputStream, Encoding.UTF8))
        {
            body = sr.ReadToEnd();
        }
        if (string.IsNullOrEmpty(body))
        {
            Write(ctx, "{\"ok\":false,\"msg\":\"empty body\"}");
            return;
        }

        string mod = "";
        // 极简解析：不引 JSON 库，直接按 items 数组逐条抠 cid/done/pos/best
        // 前端只发这一种固定结构，够用且不受老 .NET 序列化版本影响。
        int mi = body.IndexOf("\"mod\"");
        if (mi >= 0)
        {
            int q1 = body.IndexOf('"', body.IndexOf(':', mi) + 1);
            int q2 = q1 >= 0 ? body.IndexOf('"', q1 + 1) : -1;
            if (q1 >= 0 && q2 > q1) mod = body.Substring(q1 + 1, q2 - q1 - 1);
        }
        mod = NormMod(mod);
        if (mod == "")
        {
            Write(ctx, "{\"ok\":false,\"msg\":\"bad mod\"}");
            return;
        }

        int saved = 0;
        int start = body.IndexOf("\"items\"");
        if (start >= 0)
        {
            start = body.IndexOf('[', start);
            int end = body.LastIndexOf(']');
            if (start > 0 && end > start)
            {
                string arr = body.Substring(start + 1, end - start - 1);
                string[] objs = arr.Split(new char[] { '}' }, StringSplitOptions.RemoveEmptyEntries);
                for (int i = 0; i < objs.Length; i++)
                {
                    string o = objs[i];
                    int cid = (int)Num(o, "cid", 0);
                    if (cid <= 0) continue;
                    int done = (int)Num(o, "done", 0);
                    int pos = (int)Num(o, "pos", 0);
                    int best = (int)Num(o, "best", 0);
                    if (done < 0) done = 0;
                    if (done > 1) done = 1;
                    if (pos < 0) pos = 0;
                    if (best < 0) best = 0;
                    if (best > 100) best = 100;

                    string sql =
                        "UPDATE TypeCourseProgress SET TcDone=@d,TcPos=@p,TcBest=@b,TcSid=@sid,TcDate=GETDATE() " +
                        " WHERE TcSnum=@s AND TcMod=@m AND TcCid=@c; " +
                        "IF @@ROWCOUNT=0 " +
                        "INSERT INTO TypeCourseProgress (TcSnum,TcSid,TcMod,TcCid,TcDone,TcPos,TcBest,TcDate) " +
                        "VALUES (@s,@sid,@m,@c,@d,@p,@b,GETDATE());";
                    SqlParameter[] ps = new SqlParameter[] {
                        new SqlParameter("@s", snum),
                        new SqlParameter("@sid", sid),
                        new SqlParameter("@m", mod),
                        new SqlParameter("@c", cid),
                        new SqlParameter("@d", done),
                        new SqlParameter("@p", pos),
                        new SqlParameter("@b", best)
                    };
                    DbHelperSQL.ExecuteSql(sql, ps);
                    saved++;
                }
            }
        }
        Write(ctx, "{\"ok\":true,\"saved\":" + saved + "}");
    }

    /// <summary>从一段对象文本里取数字字段（如 "cid":1123）</summary>
    private static double Num(string obj, string key, double def)
    {
        int i = obj.IndexOf("\"" + key + "\"");
        if (i < 0) return def;
        int c = obj.IndexOf(':', i + key.Length + 2);
        if (c < 0) return def;
        int j = c + 1;
        while (j < obj.Length && (obj[j] == ' ' || obj[j] == '\t')) j++;
        int k = j;
        while (k < obj.Length && (char.IsDigit(obj[k]) || obj[k] == '-' || obj[k] == '.')) k++;
        if (k <= j) return def;
        double v;
        if (double.TryParse(obj.Substring(j, k - j), out v)) return v;
        return def;
    }

    private static string NormMod(string mod)
    {
        mod = (mod == null ? "" : mod.Trim().ToLower());
        if (mod == "py" || mod == "cn" || mod == "en") return mod;
        return "";
    }

    /// <summary>bit 列可能是 bool 也可能是 "True"/"1"，两种都要认</summary>
    private static bool ToBool(object v)
    {
        if (v == null || v == DBNull.Value) return false;
        if (v is bool) return (bool)v;
        string s = v.ToString().Trim().ToLower();
        return s == "1" || s == "true";
    }

    private static int ToInt(object v)
    {
        if (v == null || v == DBNull.Value) return 0;
        if (v is int) return (int)v;
        int n;
        if (int.TryParse(v.ToString(), out n)) return n;
        return 0;
    }

    private static string J(string s)
    {
        if (s == null) return "";
        StringBuilder sb = new StringBuilder();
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
                case '<': sb.Append("\\u003c"); break;
                case '>': sb.Append("\\u003e"); break;
                case '&': sb.Append("\\u0026"); break;
                default:
                    if (c < ' ') sb.Append("\\u").Append(((int)c).ToString("x4"));
                    else sb.Append(c);
                    break;
            }
        }
        return sb.ToString();
    }

    private static void Write(HttpContext ctx, string json)
    {
        ctx.Response.Write(json);
        ctx.Response.Flush();
        // 不要 Response.End()：抛 ThreadAbort 会被外层 catch 再接一遍（会吐两段 JSON）
        ctx.ApplicationInstance.CompleteRequest();
    }

    public bool IsReusable
    {
        get { return false; }
    }
}
