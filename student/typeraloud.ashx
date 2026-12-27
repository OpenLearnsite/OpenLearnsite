<%@ WebHandler Language="C#" Class="typeraloud" %>

using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

/// <summary>
/// 打字宝典「入门」模块（TypeAloud）接口。
///   GET  ?action=load    取本人全部进度
///   POST ?action=save    保存一课进度（JSON body）
///   POST ?action=reset   清空本人进度
///   GET  ?action=board   排行榜（scope=class|grade，metric=progress|speed|acc；班级前20、年级前50，校级已隐藏）
/// 身份只认服务端学生 Cookie；前端传来的学号一律忽略，避免冒名。
/// </summary>
public class typeraloud : IHttpHandler
{
    private const int MaxWordsChars = 20000;

    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "application/json";
        context.Response.Charset = "utf-8";
        context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
        context.Response.Cache.SetNoStore();

        if (!LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            Write(context, "{\"ok\":false,\"msg\":\"not login\"}");
            return;
        }

        LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
        if (!cook.IsExist())
        {
            Write(context, "{\"ok\":false,\"msg\":\"not login\"}");
            return;
        }

        string action = (context.Request["action"] == null ? "" : context.Request["action"]).Trim().ToLower();
        LearnSite.BLL.TypeAloud bll = new LearnSite.BLL.TypeAloud();

        try
        {
            if (action == "load")
            {
                Load(context, bll, cook);
            }
            else if (action == "save")
            {
                Save(context, bll, cook);
            }
            else if (action == "reset")
            {
                bool ok = cook.Sid > 0 && bll.Reset(cook.Sid);
                Write(context, "{\"ok\":" + (ok ? "true" : "false") + "}");
            }
            else if (action == "board")
            {
                Board(context, bll, cook);
            }
            else if (action == "course")
            {
                Course(context, bll);
            }
            else if (action == "keystats")
            {
                KeyStats(context, bll, cook);
            }
            else if (action == "wordmap")
            {
                WordMap(context, bll);
            }
            else if (action == "day")
            {
                Day(context, bll, cook);
            }
            else if (action == "session")
            {
                Session(context, bll, cook);
            }
            else if (action == "history")
            {
                History(context, bll, cook);
            }
            else
            {
                Write(context, "{\"ok\":false,\"msg\":\"unknown action\"}");
            }
        }
        catch (Exception ex)
        {
            Write(context, "{\"ok\":false,\"msg\":\"" + JsonEscape(ex.Message) + "\"}");
        }
    }

    /// <summary>取本人进度：返回 { "level:lesson": { words:{...}, sessions:[...] } }</summary>
    private void Load(HttpContext context, LearnSite.BLL.TypeAloud bll, LearnSite.Model.Cook cook)
    {
        if (cook.Sid <= 0)
        {
            Write(context, "{\"ok\":true,\"progress\":{},\"day\":null,\"history\":[]}");
            return;
        }

        DataTable dt = bll.GetProgress(cook.Sid);
        JObject progress = new JObject();
        foreach (DataRow row in dt.Rows)
        {
            int lv = ToInt(row["Plevel"]);
            int ls = ToInt(row["Plesson"]);
            JObject entry = new JObject();

            JObject words = new JObject();
            string w = ToStr(row["Pwords"]);
            if (w.Length > 0)
            {
                try { words = JObject.Parse(w); }
                catch { words = new JObject(); }
            }
            entry["words"] = words;

            int bestWpm = ToInt(row["PbestWpm"]);
            int bestAcc = ToInt(row["PbestAcc"]);
            // 无条件给 sessions：前端 renderDashboard 直接 .forEach，
            // 缺这个字段会 TypeError（换设备/清缓存时必现）。
            JArray sessions = new JArray();
            if (bestWpm > 0 || bestAcc > 0)
            {
                JObject s = new JObject();
                s["wpm"] = bestWpm;
                s["accuracy"] = bestAcc;
                s["date"] = 0;
                sessions.Add(s);
            }
            entry["sessions"] = sessions;
            progress[lv.ToString() + ":" + ls.ToString()] = entry;
        }

        JObject res = new JObject();
        res["ok"] = true;
        res["progress"] = progress;
        res["day"] = BuildDay(bll, cook);
        res["history"] = BuildHistory(bll, cook, 30);
        Write(context, res.ToString(Formatting.None));
    }

    /// <summary>保存一课进度（upsert，唯一键在数据库层兜底）</summary>
    private void Save(HttpContext context, LearnSite.BLL.TypeAloud bll, LearnSite.Model.Cook cook)
    {
        if (cook.Sid <= 0)
        {
            Write(context, "{\"ok\":false,\"msg\":\"simulated student cannot save\"}");
            return;
        }

        string body = ReadBody(context);
        if (body.Length > MaxWordsChars + 2000)
        {
            Write(context, "{\"ok\":false,\"msg\":\"payload too large\"}");
            return;
        }

        JObject obj = JObject.Parse(body);
        string words = obj.Value<string>("words");
        if (words != null && words.Length > MaxWordsChars)
        {
            words = words.Substring(0, MaxWordsChars);
        }

        LearnSite.Model.TypeAloudProgress m = new LearnSite.Model.TypeAloudProgress();
        m.Psid = cook.Sid;
        m.Psnum = context.Server.UrlDecode(cook.Snum == null ? "" : cook.Snum);
        m.Plevel = obj.Value<int>("level");
        m.Plesson = obj.Value<int>("lesson");
        m.Pwords = words == null ? "" : words;
        m.Pmastered = obj.Value<int>("mastered");
        m.Ptotal = obj.Value<int>("total");
        m.Prows = obj.Value<int>("rows");
        m.PbestWpm = obj.Value<int>("wpm");
        m.PbestAcc = obj.Value<int>("acc");
        m.Pupdated = DateTime.Now;

        bool ok = bll.SaveProgress(m);
        Write(context, "{\"ok\":" + (ok ? "true" : "false") + "}");
    }

    /// <summary>排行榜：班级/年级一律用服务端 Cookie 的当前值，不信任前端传参；校级榜已隐藏</summary>
    private void Board(HttpContext context, LearnSite.BLL.TypeAloud bll, LearnSite.Model.Cook cook)
    {
        string scope = (context.Request["scope"] == null ? "class" : context.Request["scope"]).Trim().ToLower();
        string metric = (context.Request["metric"] == null ? "progress" : context.Request["metric"]).Trim().ToLower();
        // 校级榜隐藏，其它未知范围按班级处理；班级榜前20名，年级榜前50名
        if (scope != "class" && scope != "grade") scope = "class";
        int topN = scope == "class" ? 20 : 50;

        DataTable dt = bll.GetBoard(scope, cook.Sgrade, cook.Sclass, metric, topN);
        JArray arr = new JArray();
        foreach (DataRow row in dt.Rows)
        {
            JObject o = new JObject();
            o["snum"] = ToStr(row["Snum"]);
            o["name"] = ToStr(row["Sname"]);
            o["grade"] = ToInt(row["Sgrade"]);
            o["class"] = ToInt(row["Sclass"]);
            o["lessons"] = ToInt(row["LessonsDone"]);
            o["words"] = ToInt(row["WordsMastered"]);
            o["wpm"] = ToInt(row["BestWpm"]);
            o["acc"] = ToInt(row["AvgAcc"]);
            o["rows"] = ToInt(row["RowsDone"]);
            arr.Add(o);
        }

        JObject res = new JObject();
        res["ok"] = true;
        res["list"] = arr;
        Write(context, res.ToString(Formatting.None));
    }

    /// <summary>
    /// 课程配置：只返回「与内置 240 课不同」的部分，由前端合并。
    /// 这样内置课程文件（curriculum-data.js）保持零改动，随时能恢复原版。
    /// </summary>
    private void Course(HttpContext context, LearnSite.BLL.TypeAloud bll)
    {
        DataTable dt = bll.GetLessonConfigs();
        JArray arr = new JArray();
        foreach (DataRow row in dt.Rows)
        {
            JObject o = new JObject();
            o["level"] = ToInt(row["Llevel"]);
            o["lesson"] = ToInt(row["Llesson"]);
            o["title"] = ToStr(row["Ltitle"]);
            o["words"] = ToStr(row["Lwords"]);
            o["status"] = ToInt(row["Lstatus"]);
            o["custom"] = ToInt(row["Lcustom"]);
            arr.Add(o);
        }

        JObject res = new JObject();
        res["ok"] = true;
        res["active"] = bll.GetActiveLessonCount();
        res["list"] = arr;
        Write(context, res.ToString(Formatting.None));
    }

    /// <summary>
    /// 词库查询：POST {keys:["able","add",...]}（≤100 个）→ {ok, map:{词:{ph,tr}}}
    /// 查不到的词不在 map 里，前端降级显示。
    /// </summary>
    private void WordMap(HttpContext context, LearnSite.BLL.TypeAloud bll)
    {
        if (context.Request.HttpMethod.ToUpper() != "POST")
        {
            Write(context, "{\"ok\":false,\"msg\":\"post required\"}");
            return;
        }

        string body = ReadBody(context);
        if (body.Length == 0 || body.Length > 30000)
        {
            Write(context, "{\"ok\":false,\"msg\":\"bad payload\"}");
            return;
        }

        JObject obj = JObject.Parse(body);
        JArray keys = obj["keys"] as JArray;
        if (keys == null || keys.Count == 0)
        {
            Write(context, "{\"ok\":true,\"map\":{}}");
            return;
        }

        System.Collections.Generic.List<string> list = new System.Collections.Generic.List<string>();
        foreach (JToken t in keys)
        {
            string k = (t == null ? "" : t.ToString()).Trim();
            if (k.Length > 0 && k.Length <= 200) list.Add(k);
        }

        DataTable dt = bll.GetWordMap(list);
        JObject map = new JObject();
        foreach (DataRow row in dt.Rows)
        {
            JObject w = new JObject();
            w["ph"] = ToStr(row["Wphonetic"]);
            w["tr"] = ToStr(row["Wtrans"]);
            map[ToStr(row["Wword"])] = w;
        }

        JObject res = new JObject();
        res["ok"] = true;
        res["map"] = map;
        Write(context, res.ToString(Formatting.None));
    }

    /// <summary>
    /// 学生键位统计：GET 取本人，POST 保存本人。
    /// 教师端「易错键 / 各手指正确率」依赖这份数据，之前只存在浏览器 localStorage。
    /// </summary>
    private void KeyStats(HttpContext context, LearnSite.BLL.TypeAloud bll, LearnSite.Model.Cook cook)
    {
        string method = context.Request.HttpMethod.ToUpper();
        if (method != "POST")
        {
            string json = bll.GetKeyStatJson(cook.Sid);
            JObject res0 = new JObject();
            res0["ok"] = true;
            res0["json"] = json;
            Write(context, res0.ToString(Formatting.None));
            return;
        }

        if (cook.Sid <= 0)
        {
            Write(context, "{\"ok\":false,\"msg\":\"simulated student cannot save\"}");
            return;
        }

        string body = ReadBody(context);
        if (body.Length > MaxWordsChars)
        {
            Write(context, "{\"ok\":false,\"msg\":\"payload too large\"}");
            return;
        }

        JObject obj = JObject.Parse(body);
        string stats = obj.Value<string>("stats");
        if (stats == null) stats = "";
        int total = obj.Value<int>("total");

        bool ok = bll.SaveKeyStat(cook.Sid, stats, total);
        Write(context, "{\"ok\":" + (ok ? "true" : "false") + "}");
    }

    /// <summary>
    /// 今日统计：GET 取本人今天；POST 保存本人今天。
    /// 日期一律由服务端生成，不信任前端传值（防跨天伪造）。
    /// </summary>
    private void Day(HttpContext context, LearnSite.BLL.TypeAloud bll, LearnSite.Model.Cook cook)
    {
        string today = DateTime.Now.ToString("yyyy-MM-dd");
        if (context.Request.HttpMethod.ToUpper() != "POST")
        {
            JObject one = new JObject();
            one["ok"] = true;
            one["date"] = today;
            one["json"] = cook.Sid > 0 ? bll.GetDayStatJson(cook.Sid, today) : "";
            Write(context, one.ToString(Formatting.None));
            return;
        }

        if (cook.Sid <= 0)
        {
            Write(context, "{\"ok\":false,\"msg\":\"simulated student cannot save\"}");
            return;
        }

        string body = ReadBody(context);
        if (body.Length > MaxWordsChars)
        {
            Write(context, "{\"ok\":false,\"msg\":\"payload too large\"}");
            return;
        }

        JObject obj = JObject.Parse(body);
        string stats = obj.Value<string>("stats");
        if (stats == null) stats = "";
        int total = obj.Value<int>("total");
        bool ok = bll.SaveDayStat(cook.Sid, today, stats, total);

        JObject res = new JObject();
        res["ok"] = ok;
        res["date"] = today;
        Write(context, res.ToString(Formatting.None));
    }

    /// <summary>记一条练习流水（完成一课一条），带手指/错误类型/易错键聚合</summary>
    private void Session(HttpContext context, LearnSite.BLL.TypeAloud bll, LearnSite.Model.Cook cook)
    {
        if (context.Request.HttpMethod.ToUpper() != "POST")
        {
            Write(context, "{\"ok\":false,\"msg\":\"post required\"}");
            return;
        }
        if (cook.Sid <= 0)
        {
            Write(context, "{\"ok\":false,\"msg\":\"simulated student cannot save\"}");
            return;
        }

        string body = ReadBody(context);
        if (body.Length == 0 || body.Length > MaxWordsChars)
        {
            Write(context, "{\"ok\":false,\"msg\":\"bad payload\"}");
            return;
        }

        JObject obj = JObject.Parse(body);
        LearnSite.Model.TypeAloudSession m = new LearnSite.Model.TypeAloudSession();
        m.Ssid = cook.Sid;
        m.Snum = context.Server.UrlDecode(cook.Snum == null ? "" : cook.Snum);
        m.Slevel = obj.Value<int>("level");
        m.Slesson = obj.Value<int>("lesson");
        m.Swpm = obj.Value<int>("wpm");
        m.Sacc = obj.Value<int>("acc");
        m.Sperfect = obj.Value<int>("perfect");
        m.Srows = obj.Value<int>("rows");
        m.Sseconds = obj.Value<int>("seconds");
        m.Smeta = obj.Value<string>("meta");
        m.Sdate = DateTime.Now;

        if (m.Slevel < 1 || m.Slevel > 50 || m.Slesson < 1 || m.Slesson > 99)
        {
            Write(context, "{\"ok\":false,\"msg\":\"bad level or lesson\"}");
            return;
        }

        bool ok = bll.AddSession(m);
        if (ok)
        {
            // 入门打字：完成一节 +2；速度与正确率都达标算优秀 +3（同一课同一天只入账一次）
            bool excellent = m.Swpm >= LearnSite.Common.PointEngine.IntCfg("TypeWpmLearn", 15) && m.Sacc >= 95;
            string objId = m.Slevel.ToString() + ":" + m.Slesson.ToString() + ":" + DateTime.Now.ToString("yyyy-MM-dd");
            LearnSite.Common.PointEngine.OnTyping(cook.Sid, objId, excellent,
                excellent ? "入门打字完成·优秀" : "入门打字完成一节");
        }
        Write(context, "{\"ok\":" + (ok ? "true" : "false") + "}");
    }

    /// <summary>最近 N 条练习流水（进步分析用）</summary>
    private void History(HttpContext context, LearnSite.BLL.TypeAloud bll, LearnSite.Model.Cook cook)
    {
        int limit = 30;
        int.TryParse(context.Request["limit"], out limit);
        if (limit <= 0) limit = 30;
        if (limit > 100) limit = 100;

        JArray arr = cook.Sid > 0 ? BuildHistory(bll, cook, limit) : new JArray();
        JObject res = new JObject();
        res["ok"] = true;
        res["list"] = arr;
        Write(context, res.ToString(Formatting.None));
    }

    /// <summary>本人今日统计（Load 里复用）</summary>
    private JObject BuildDay(LearnSite.BLL.TypeAloud bll, LearnSite.Model.Cook cook)
    {
        if (cook.Sid <= 0) return null;
        string today = DateTime.Now.ToString("yyyy-MM-dd");
        string json = bll.GetDayStatJson(cook.Sid, today);
        JObject o = new JObject();
        o["date"] = today;
        o["json"] = json;
        return o;
    }

    /// <summary>最近练习流水（新→旧）</summary>
    private JArray BuildHistory(LearnSite.BLL.TypeAloud bll, LearnSite.Model.Cook cook, int limit)
    {
        JArray arr = new JArray();
        if (cook.Sid <= 0) return arr;
        DataTable dt = bll.GetRecentSessions(cook.Sid, limit);
        foreach (DataRow row in dt.Rows)
        {
            DateTime d = DateTime.MinValue;
            if (row["Sdate"] != DBNull.Value)
            {
                DateTime.TryParse(row["Sdate"].ToString(), out d);
            }
            JObject o = new JObject();
            o["date"] = d == DateTime.MinValue ? "" : d.ToString("yyyy-MM-dd HH:mm");
            o["level"] = ToInt(row["Slevel"]);
            o["lesson"] = ToInt(row["Slesson"]);
            o["wpm"] = ToInt(row["Swpm"]);
            o["acc"] = ToInt(row["Sacc"]);
            o["perfect"] = ToInt(row["Sperfect"]);
            o["rows"] = ToInt(row["Srows"]);
            o["seconds"] = ToInt(row["Sseconds"]);
            o["meta"] = ToStr(row["Smeta"]);
            arr.Add(o);
        }
        return arr;
    }

    private string ReadBody(HttpContext context)
    {
        using (StreamReader sr = new StreamReader(context.Request.InputStream, Encoding.UTF8))
        {
            return sr.ReadToEnd();
        }
    }

    private static string ToStr(object v)
    {
        return (v == null || v == DBNull.Value) ? "" : v.ToString();
    }

    private static int ToInt(object v)
    {
        if (v == null || v == DBNull.Value) return 0;
        int r;
        return int.TryParse(v.ToString(), out r) ? r : 0;
    }

    private static string JsonEscape(string s)
    {
        if (string.IsNullOrEmpty(s)) return "";
        return s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", " ").Replace("\n", " ");
    }

    private static void Write(HttpContext context, string text)
    {
        context.Response.Write(text);
    }

    public bool IsReusable
    {
        get { return true; }
    }
}
