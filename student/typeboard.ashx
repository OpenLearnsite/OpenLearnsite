<%@ WebHandler Language="C#" Class="typeboard" %>

using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

/// <summary>
/// 打字宝典英雄榜接口（学生端 mytype.aspx / mychinese.aspx 共用）。
///   GET ?mod=pinyin|type &amp; scope=class|grade|school &amp; metric=...
/// 各模块沿用原成绩表与口径，不做换算合并：
///   pinyin → Pchinese（苹果数 / 速度，按学期 ThisTerm 过滤）
///   type   → Ptyper（速度 字每分 / 完成次数，按学号聚合）
/// 班级 / 年级范围一律取服务端 Cookie，不信任前端传参。
/// 入门盲打榜依赖 TypeAloud，本环境未合入该模块，暂不提供。
/// </summary>
public class typeboard : IHttpHandler
{
    private class Row
    {
        public string Snum = "";
        public string Name = "";
        public int Grade = 0;
        public int Class = 0;
        public double Val = 0;
    }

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

        string mod = Get(context, "mod", "pinyin");
        string scope = Get(context, "scope", "school");
        string metric = Get(context, "metric", "");
        if (scope != "class" && scope != "grade") scope = "school";

        try
        {
            List<Row> rows;
            string unit;
            if (mod == "type")
            {
                rows = Type(cook, scope, metric, out unit);
            }
            else
            {
                mod = "pinyin";
                rows = Pinyin(cook, scope, metric, out unit);
            }

            rows.Sort(delegate (Row a, Row b) { return b.Val.CompareTo(a.Val); });
            if (rows.Count > 30) rows.RemoveRange(30, rows.Count - 30);

            JArray arr = new JArray();
            foreach (Row r in rows)
            {
                JObject o = new JObject();
                o["snum"] = r.Snum;
                o["name"] = r.Name;
                o["grade"] = r.Grade;
                o["class"] = r.Class;
                o["val"] = Math.Round(r.Val, 1);
                arr.Add(o);
            }
            JObject res = new JObject();
            res["ok"] = true;
            res["mod"] = mod;
            res["scope"] = scope;
            res["metric"] = metric;
            res["unit"] = unit;
            res["me"] = cook.Snum;
            res["list"] = arr;
            Write(context, res.ToString(Formatting.None));
        }
        catch (Exception ex)
        {
            Write(context, "{\"ok\":false,\"msg\":\"" + JsonEscape(ex.Message) + "\"}");
        }
    }

    /// <summary>拼音：Pchinese 苹果数 / 速度，按当前学期</summary>
    private List<Row> Pinyin(LearnSite.Model.Cook cook, string scope, string metric, out string unit)
    {
        bool bySpeed = (metric == "speed");
        unit = bySpeed ? "词/分" : "个";
        // Dal.ShowAllChineseApple 的 area：默认=全校，"2"=年级，"3"=班级
        string area = scope == "class" ? "3" : (scope == "grade" ? "2" : "1");
        LearnSite.BLL.Pchinese bll = new LearnSite.BLL.Pchinese();
        DataTable dt = bll.ShowAllChineseApple(area, cook.Sgrade, cook.Sclass, cook.ThisTerm);
        List<Row> list = new List<Row>();
        string col = bySpeed ? "Pspeed" : "Ptotal";
        foreach (DataRow dr in dt.Rows)
        {
            Row r = new Row();
            r.Snum = ToStr(dr["Psnum"]);
            r.Name = ToStr(dr["Sname"]);
            r.Grade = ToInt(dr["Sgrade"]);
            r.Class = ToInt(dr["Sclass"]);
            r.Val = ToDouble(dt.Columns.Contains(col) ? dr[col] : 0);
            list.Add(r);
        }
        return list;
    }

    /// <summary>中文文章：Ptyper 按学号聚合（一人多篇），速度取最好、次数取累计</summary>
    private List<Row> Type(LearnSite.Model.Cook cook, string scope, string metric, out string unit)
    {
        bool byCount = (metric == "count");
        unit = byCount ? "次" : "字/分";
        LearnSite.BLL.Ptyper bll = new LearnSite.BLL.Ptyper();
        DataSet ds;
        if (scope == "class") ds = bll.ShowClassTypeScore(cook.Sgrade, cook.Sclass);
        else if (scope == "grade") ds = bll.ShowAllTypeScore(cook.Sgrade);
        else ds = bll.ShowSchoolTypeScore();

        Dictionary<string, Row> map = new Dictionary<string, Row>();
        if (ds != null && ds.Tables.Count > 0)
        {
            DataTable dt = ds.Tables[0];
            foreach (DataRow dr in dt.Rows)
            {
                string num = ToStr(dr["Psnum"]);
                if (num == "") continue;
                Row r;
                if (!map.TryGetValue(num, out r))
                {
                    r = new Row();
                    r.Snum = num;
                    r.Name = ToStr(dr["Sname"]);
                    r.Grade = ToInt(dr["Sgrade"]);
                    r.Class = ToInt(dr["Sclass"]);
                    map[num] = r;
                }
                if (byCount) r.Val += 1;
                else
                {
                    double v = ToDouble(dr["Pscore"]);
                    if (v > r.Val) r.Val = v;
                }
            }
        }
        return new List<Row>(map.Values);
    }

    private static string Get(HttpContext c, string key, string def)
    {
        string v = c.Request[key];
        return string.IsNullOrEmpty(v) ? def : v.Trim().ToLower();
    }
    private static string ToStr(object o) { return o == null || o == DBNull.Value ? "" : o.ToString(); }
    private static int ToInt(object o)
    {
        int n = 0;
        if (o == null || o == DBNull.Value) return 0;
        if (o is bool) return ((bool)o) ? 1 : 0;
        int.TryParse(o.ToString(), out n);
        return n;
    }
    private static double ToDouble(object o)
    {
        double n = 0;
        if (o == null || o == DBNull.Value) return 0;
        double.TryParse(o.ToString(), out n);
        return n;
    }
    private static string JsonEscape(string s)
    {
        if (string.IsNullOrEmpty(s)) return "";
        return s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", " ").Replace("\n", " ");
    }
    private static void Write(HttpContext c, string json)
    {
        c.Response.Write(json);
        c.Response.Flush();
    }

    public bool IsReusable { get { return false; } }
}
