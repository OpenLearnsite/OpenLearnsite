<%@ WebHandler Language="C#" Class="gauge_save" %>

using System;
using System.Collections.Generic;
using System.Web;

/// <summary>
/// 环节评价 · 学生自评保存接口
/// 前端（js/gauge-panel.js）POST：
///   lid  环节 ListMenu.Lid
///   cid  学案 Cid
///   mid  环节内容 id（ListMenu.Lxid）
///   gid  引用的量规 Gid（0 表示自定义单项）
///   sel  自评明细，形如 "1:3|2:2|3:1"（序号:档位，档位 3/2/1）
/// 行为：校验学生登录 → 先删该生在该环节的旧自评 → 写入新的 GaugeFeedback（Frole=0）
/// 返回：{"ok":true,"score":8,"count":3} 或 {"ok":false,"msg":"..."}
/// </summary>
public class gauge_save : IHttpHandler
{
    public bool IsReusable
    {
        get { return false; }
    }

    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentEncoding = System.Text.Encoding.UTF8;
        context.Response.Charset = "utf-8";
        context.Response.ContentType = "application/json; charset=utf-8";
        context.Response.AddHeader("Cache-Control", "no-cache, no-store");

        try
        {
            if (!LearnSite.Common.CookieHelp.IsStudentLogin())
            {
                WriteJson(context, false, "登录状态已失效，请重新登录后再保存。", 0, 0);
                return;
            }

            LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
            if (!cook.IsExist())
            {
                WriteJson(context, false, "登录状态已失效，请重新登录后再保存。", 0, 0);
                return;
            }

            int lid = ToInt(context.Request.Form["lid"]);
            int cid = ToInt(context.Request.Form["cid"]);
            int mid = ToInt(context.Request.Form["mid"]);
            int gid = ToInt(context.Request.Form["gid"]);
            string sel = (context.Request.Form["sel"] ?? string.Empty).Trim();

            if (lid <= 0 || sel.Length == 0)
            {
                WriteJson(context, false, "参数不完整，无法保存。", 0, 0);
                return;
            }

            LearnSite.Model.GaugeTask task = null;
            try
            {
                task = new LearnSite.BLL.GaugeTask().GetModelByLid(lid);
            }
            catch
            {
                task = null;
            }
            if (task == null || !(task.Tself.HasValue && task.Tself.Value))
            {
                WriteJson(context, false, "该环节没有开启自评。", 0, 0);
                return;
            }

            // 清洗 "序号:档位"
            List<string> clean = new List<string>();
            int score = 0;
            foreach (string part in sel.Split('|'))
            {
                string s = (part ?? string.Empty).Trim();
                if (s.Length == 0)
                {
                    continue;
                }
                string[] kv = s.Split(':');
                if (kv.Length != 2)
                {
                    continue;
                }
                int idx;
                int lv;
                if (!int.TryParse(kv[0], out idx) || !int.TryParse(kv[1], out lv))
                {
                    continue;
                }
                if (idx <= 0 || idx > 200 || lv < 1 || lv > 3)
                {
                    continue;
                }
                clean.Add(idx.ToString() + ":" + lv.ToString());
                score += lv;
            }
            if (clean.Count == 0)
            {
                WriteJson(context, false, "没有读到有效的选择。", 0, 0);
                return;
            }

            string fselect = string.Join("|", clean.ToArray());
            if (fselect.Length > 480)
            {
                fselect = fselect.Substring(0, 480);
            }

            int role = 0; // 0 = 自评
            int term = LearnSite.Common.XmlHelp.GetIntTerm();

            LearnSite.BLL.GaugeFeedback kbll = new LearnSite.BLL.GaugeFeedback();

            // 重新保存：先删掉该生在该环节的旧自评，避免重复累计
            try
            {
                kbll.DeleteByLid(lid, role, cook.Snum, cook.Sid);
            }
            catch
            {
                // 删除失败不阻断新增，最坏情况是多一条历史记录
            }

            LearnSite.Model.GaugeFeedback model = new LearnSite.Model.GaugeFeedback();
            model.Fcid = cid;
            model.Fmid = mid;
            model.Fwid = 0;
            model.Fgid = gid;
            model.Fselect = fselect;
            model.Fscore = score;
            model.Fgood = false;
            model.Fdate = DateTime.Now;
            model.Fgrade = cook.Sgrade;
            model.Fclass = cook.Sclass;
            model.Fnum = cook.Snum;
            model.Fsid = cook.Sid;
            model.Frole = role;
            model.Fterm = term;
            model.Flid = lid;

            kbll.Add(model);

            // 补登课堂活动完成记录（含停留秒数），供 teacher/learnrate.aspx 统计
            try
            {
                new LearnSite.BLL.MenuWorks().MarkDone(cook.Sid, lid, cook.LoginTime);
            }
            catch
            {
                // 统计补登失败不影响保存结果
            }

            WriteJson(context, true, string.Empty, score, clean.Count);
        }
        catch (Exception ex)
        {
            WriteJson(context, false, "保存出错：" + ex.Message, 0, 0);
        }
    }

    private static int ToInt(string value)
    {
        int n;
        if (int.TryParse(value, out n))
        {
            return n;
        }
        return 0;
    }

    private static void WriteJson(HttpContext context, bool ok, string msg, int score, int count)
    {
        string json = "{\"ok\":" + (ok ? "true" : "false")
            + ",\"msg\":\"" + JsonEscape(msg) + "\""
            + ",\"score\":" + score.ToString()
            + ",\"count\":" + count.ToString() + "}";
        context.Response.Write(json);
    }

    private static string JsonEscape(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return string.Empty;
        }
        return text.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", " ").Replace("\n", " ");
    }
}
