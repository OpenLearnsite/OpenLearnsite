<%@ WebHandler Language="C#" Class="FingerBankHandler" %>

using System;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using Newtonsoft.Json.Linq;

/// <summary>
/// 学生端英文词库跟打读取接口（myfinger.aspx 专用）。
///   GET ?action=lists        返回当前学生所在班级/教师/年级开放且启用的英文词库列表
///   GET ?action=words&id=xx  返回指定词表的单词（含中文释义，按词表顺序）
/// 身份只认学生 Cookie；只返回 TypeEnglishGradeLevel 按当前教师 + 年级开放级别内的词表。
/// </summary>
public class FingerBankHandler : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "application/json";
        context.Response.Charset = "utf-8";
        context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
        context.Response.Cache.SetNoStore();

        try
        {
            if (!LearnSite.Common.CookieHelp.IsStudentLogin())
            {
                Write(context, "{\"ok\":false,\"msg\":\"not login\"}");
                return;
            }
            LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
            int teacherHid = cook.Rhid;
            if (teacherHid <= 0)
            {
                string rhid = new LearnSite.BLL.Room().GetRoomRhid(cook.Sgrade, cook.Sclass);
                int.TryParse(rhid, out teacherHid);
            }
            string levelStr = LearnSite.Common.TypeEnglishLevels.ResolveFor(teacherHid, cook.Sgrade);
            string levelFilter = "";
            if (levelStr != "*")
            {
                string normalized = LearnSite.Common.TypeEnglishLevels.Normalize(levelStr);
                if (normalized.Length == 0) { levelFilter = " and 1=0"; }
                else levelFilter = " and l.Eglevel in (" + normalized + ")";
            }

            string action = (context.Request["action"] == null ? "" : context.Request["action"]).Trim().ToLower();
            if (action == "lists") Lists(context, levelFilter);
            else if (action == "words") Words(context, levelFilter);
            else Write(context, "{\"ok\":false,\"msg\":\"unknown action\"}");
        }
        catch (Exception ex)
        {
            Write(context, "{\"ok\":false,\"msg\":\"" + Escape(ex.Message) + "\"}");
        }
    }

    private static void Lists(HttpContext context, string levelFilter)
    {
        DataTable dt = Q(@"select l.Egid, l.Eglevel, l.Eglesson, l.Egtitle, isnull(lv.Eltitle,'') as Eltitle,
                (select count(1) from TypeEnglishWord w where w.Ewlist=l.Egid) as cnt
            from TypeEnglishList l left join TypeEnglishLevel lv on lv.Ellevel=l.Eglevel
            where l.Egstatus<>0 and exists(select 1 from TypeEnglishWord w2 where w2.Ewlist=l.Egid)"
            + levelFilter + " order by l.Eglevel, l.Eglesson, l.Egid");
        JArray arr = new JArray();
        foreach (DataRow row in dt.Rows)
        {
            JObject o = new JObject();
            o["id"] = ToInt(row["Egid"]);
            o["level"] = ToInt(row["Eglevel"]);
            o["levelTitle"] = row["Eltitle"] == DBNull.Value ? "" : row["Eltitle"].ToString();
            o["lesson"] = ToInt(row["Eglesson"]);
            o["title"] = row["Egtitle"] == DBNull.Value ? "" : row["Egtitle"].ToString();
            o["count"] = ToInt(row["cnt"]);
            arr.Add(o);
        }
        JObject res = new JObject();
        res["ok"] = true;
        res["lists"] = arr;
        Write(context, res.ToString());
    }

    private static void Words(HttpContext context, string levelFilter)
    {
        int id = ToInt(context.Request["id"]);
        if (id <= 0) { Write(context, "{\"ok\":false,\"msg\":\"bad id\"}"); return; }
        DataTable dt = Q(@"select top 1 l.Egid, l.Eglevel, l.Eglesson, l.Egtitle, isnull(lv.Eltitle,'') as Eltitle
            from TypeEnglishList l left join TypeEnglishLevel lv on lv.Ellevel=l.Eglevel
            where l.Egid=@id and l.Egstatus<>0" + levelFilter,
            new SqlParameter("@id", id));
        if (dt.Rows.Count == 0)
        {
            Write(context, "{\"ok\":false,\"msg\":\"词表不存在或老师未开放\"}");
            return;
        }
        DataRow lr = dt.Rows[0];
        DataTable words = Q("select Ewword,Ewmeaning from TypeEnglishWord where Ewlist=@id order by Ewsort,Ewid",
            new SqlParameter("@id", id));
        JArray arr = new JArray();
        foreach (DataRow row in words.Rows)
        {
            JObject o = new JObject();
            o["w"] = row["Ewword"] == DBNull.Value ? "" : row["Ewword"].ToString();
            o["m"] = row["Ewmeaning"] == DBNull.Value ? "" : row["Ewmeaning"].ToString();
            arr.Add(o);
        }
        JObject res = new JObject();
        res["ok"] = true;
        res["id"] = id;
        res["level"] = ToInt(lr["Eglevel"]);
        res["levelTitle"] = lr["Eltitle"] == DBNull.Value ? "" : lr["Eltitle"].ToString();
        res["lesson"] = ToInt(lr["Eglesson"]);
        res["title"] = lr["Egtitle"] == DBNull.Value ? "" : lr["Egtitle"].ToString();
        res["words"] = arr;
        Write(context, res.ToString());
    }

    private static DataTable Q(string sql, params SqlParameter[] ps)
    {
        return LearnSite.DBUtility.DbHelperSQL.Query(sql, ps).Tables[0];
    }

    private static int ToInt(object v)
    {
        if (v == null || v == DBNull.Value) return 0;
        if (v is int) return (int)v;
        int n;
        return int.TryParse(v.ToString(), out n) ? n : 0;
    }

    private static string Escape(string s)
    {
        return (s == null ? "" : s).Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", " ").Replace("\n", " ");
    }

    private static void Write(HttpContext context, string json)
    {
        context.Response.Write(json);
        context.Response.Flush();
    }

    public bool IsReusable
    {
        get { return false; }
    }
}
