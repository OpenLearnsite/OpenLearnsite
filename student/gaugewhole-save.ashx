<%@ WebHandler Language="C#" Class="gaugewhole_save" %>

using System;
using System.Collections.Generic;
using System.Data;
using System.Web;

/// <summary>
/// 整课评价（Ltype=41）· 学生提交接口。一次提交同时写「自评」与「组内互评」。
///
/// 前端（student/gauge.aspx 内联脚本）POST：
///   lid        整课评价那条 ListMenu.Lid
///   cid        学案 Cid
///   selfSel    自评明细 "1:3|2:2|3:1"（序号:档位），未开自评时留空
///   selfNote   自评末尾的「反思」（选填），留空则不写
///   peerCount  组内互评被评人数；未开组评时为 0
///   p{i}num    第 i 位被评组员的学号
///   p{i}sel    第 i 位的明细 "1:3|2:2|3:1"
///   p{i}note   第 i 位的建议正文（必填，≥10 字）
///
/// 写入口径（与「课程评价-页面预览图.html」第五节的表一致）：
///   自评      Frole=0 · Fnum=Fsid=当前学生 · Flid=本课评价 Lid
///   组内互评  Frole=1 · Fnum=被评组员   · Fsid=当前学生（评价人） · 同一个 Flid
///   两者 Fwid 一律写 0（作品互评才是 Fwid=Works.Wid>0，汇总侧靠这个区分）
///   建议正文作为最后一个片段 "N:…" 拼在 Fselect 尾部（见 Common.GaugeItems.NotePrefix）
///
/// 不可修改：提交过一次就不再收（页面端整页置只读只是不给控件，真正的门在这里）——
/// 查到我已写过自评或组评任一，直接返回 ok=false。
///
/// 落库：按 (Flid, Frole, Fnum, Fsid) 先删后插，同一评价人给不同组员的记录互不影响。
///
/// 返回：{"ok":true,"msg":"","selfScore":16,"peerCount":3} 或 {"ok":false,"msg":"…"}
/// </summary>
public class gaugewhole_save : IHttpHandler
{
    /// <summary>建议最少字数（预览稿：必填 · 至少 10 字）</summary>
    private const int NOTE_MIN = 10;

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
                WriteJson(context, false, "登录状态已失效，请重新登录后再提交。", 0, 0);
                return;
            }

            LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
            if (!cook.IsExist())
            {
                WriteJson(context, false, "登录状态已失效，请重新登录后再提交。", 0, 0);
                return;
            }
            if (cook.IsSimiStu() || cook.Sid <= 0)
            {
                // 教师用「模拟学生」进来时 Sid<=0，写进去会变成无主记录，污染汇总
                WriteJson(context, false, "当前是教师预览身份（模拟学生），不能提交真实评价。", 0, 0);
                return;
            }

            int lid = ToInt(context.Request.Form["lid"]);
            int cid = ToInt(context.Request.Form["cid"]);
            if (lid <= 0)
            {
                WriteJson(context, false, "参数不完整，无法提交。", 0, 0);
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
            if (task == null)
            {
                WriteJson(context, false, "本课评价还没有配置，请联系老师。", 0, 0);
                return;
            }

            bool selfOn = task.Tself.HasValue && task.Tself.Value;
            bool peerOn = task.Tpeer.HasValue && task.Tpeer.Value;
            if (!selfOn && !peerOn)
            {
                WriteJson(context, false, "本课评价当前未开放。", 0, 0);
                return;
            }
            if (cid <= 0 && task.Tcid.HasValue)
            {
                cid = task.Tcid.Value;
            }

            LearnSite.BLL.GaugeFeedback kbll = new LearnSite.BLL.GaugeFeedback();
            int term = LearnSite.Common.XmlHelp.GetIntTerm();

            // ── ⓪ 已提交就锁死（页面已置只读，这里再拦一道）─────────────────
            // 页面端 editable=false 只是不渲染控件，直接 POST 本接口仍能改分。
            // 判定与页面同一口径：我自己在这个环节写过自评、或给别人写过组评 → 拒收。
            bool already = false;
            try
            {
                string mine = "Flid=" + lid.ToString()
                    + " and (Fwid is null or Fwid = 0)"
                    + " and ((Frole=0 and Fnum='" + Esc(cook.Snum) + "')"
                    + " or (Frole=1 and Fsid=" + cook.Sid.ToString() + "))";
                DataSet done = kbll.GetList(mine);
                already = done != null && done.Tables.Count > 0 && done.Tables[0].Rows.Count > 0;
            }
            catch
            {
                // 查不动（老库结构异常）时不误拦，单纯靠页面端锁定兜底
                already = false;
            }
            if (already)
            {
                WriteJson(context, false, "本课评价已经提交过了，不能再修改。如需更正请联系老师。", 0, 0);
                return;
            }

            // ── ① 自评 ─────────────────────────────────────────────
            int selfScore = 0;
            if (selfOn)
            {
                List<string> selfItems = LearnSite.Common.GaugeItems.LoadSelfItems(task);
                if (selfItems.Count == 0)
                {
                    WriteJson(context, false, "本课评价的自评条目还没配置好，请联系老师。", 0, 0);
                    return;
                }

                string raw = (context.Request.Form["selfSel"] ?? string.Empty).Trim();
                Dictionary<int, int> picked = LearnSite.Common.GaugeItems.ParseSelect(raw);
                if (picked.Count < selfItems.Count)
                {
                    WriteJson(context, false, "自评还有 " + (selfItems.Count - picked.Count).ToString() + " 项没有选。", 0, 0);
                    return;
                }

                // 只保留落在条目范围内的序号，防止前端塞进多余的项刷分
                Dictionary<int, int> safe = new Dictionary<int, int>();
                for (int i = 1; i <= selfItems.Count; i++)
                {
                    int lv;
                    if (picked.TryGetValue(i, out lv))
                    {
                        safe[i] = lv;
                        selfScore += lv;
                    }
                }
                if (safe.Count < selfItems.Count)
                {
                    WriteJson(context, false, "自评还有 " + (selfItems.Count - safe.Count).ToString() + " 项没有选。", 0, 0);
                    return;
                }

                string fselect = LearnSite.Common.GaugeItems.BuildSelect(safe);
                if (fselect.Length == 0)
                {
                    WriteJson(context, false, "没有读到有效的自评选择。", 0, 0);
                    return;
                }

                // 自评末尾的「反思」是选填：有内容才拼成 "N:…" 片段（与组评建议同一个口径）
                string selfNote = LearnSite.Common.GaugeItems.CleanNote(
                    context.Request.Form["selfNote"] ?? string.Empty);
                if (selfNote.Length > 0)
                {
                    fselect = LearnSite.Common.GaugeItems.AppendNote(fselect, selfNote);
                    if (fselect.Length > 480)
                    {
                        fselect = fselect.Substring(0, 480);
                    }
                }

                SaveOne(kbll, lid, cid, cook, term, 0, cook.Snum, cook.Sid, fselect,
                    selfScore, GidOf(task.TselfGid), 0);
            }

            // ── ② 组内互评 ─────────────────────────────────────────
            int peerCount = 0;
            if (peerOn)
            {
                List<string> peerItems = LearnSite.Common.GaugeItems.LoadPeerItems(task);
                if (peerItems.Count == 0)
                {
                    WriteJson(context, false, "本课评价的组内互评条目还没配置好，请联系老师。", 0, 0);
                    return;
                }

                // 被评人白名单 = 本班同组同学，逐条核对，防止前端篡改学号给别组人打分
                Dictionary<string, int> mates = new Dictionary<string, int>();
                try
                {
                    DataTable tdt = LearnSite.BLL.GaugeReport.GetTeammates(
                        cook.Sgrade, cook.Sclass, cook.Sgroup, cook.Sid);
                    foreach (DataRow row in tdt.Rows)
                    {
                        string n = row["Snum"] == null ? string.Empty : row["Snum"].ToString().Trim();
                        if (n.Length > 0)
                        {
                            mates[n] = LearnSite.BLL.GaugeCidReport.ToInt(row["Sid"]);   // row[...] 是 object，本地 ToInt 只收 string
                        }
                    }
                }
                catch
                {
                    mates.Clear();
                }

                int cnt = ToInt(context.Request.Form["peerCount"]);
                if (cnt > 0 && mates.Count == 0)
                {
                    WriteJson(context, false, "你还不在任何小组里，组内互评暂不可用。", 0, 0);
                    return;
                }

                List<string> writtenNums = new List<string>();
                for (int i = 0; i < cnt; i++)
                {
                    string pnum = (context.Request.Form["p" + i + "num"] ?? string.Empty).Trim();
                    string psel = (context.Request.Form["p" + i + "sel"] ?? string.Empty).Trim();
                    string pnote = context.Request.Form["p" + i + "note"] ?? string.Empty;

                    if (pnum.Length == 0)
                    {
                        continue;
                    }
                    if (!mates.ContainsKey(pnum))
                    {
                        WriteJson(context, false, "提交内容里有一位同学不在你的小组内，请刷新页面后重试。", 0, 0);
                        return;
                    }
                    if (writtenNums.Contains(pnum))
                    {
                        continue;
                    }

                    Dictionary<int, int> picked = LearnSite.Common.GaugeItems.ParseSelect(psel);
                    Dictionary<int, int> safe = new Dictionary<int, int>();
                    int score = 0;
                    for (int k = 1; k <= peerItems.Count; k++)
                    {
                        int lv;
                        if (picked.TryGetValue(k, out lv))
                        {
                            safe[k] = lv;
                            score += lv;
                        }
                    }
                    if (safe.Count < peerItems.Count)
                    {
                        WriteJson(context, false, "给 " + pnum + " 的互评还有 "
                            + (peerItems.Count - safe.Count).ToString() + " 项没有选。", 0, 0);
                        return;
                    }

                    string note = LearnSite.Common.GaugeItems.CleanNote(pnote);
                    if (note.Length < NOTE_MIN)
                    {
                        WriteJson(context, false, "给 " + pnum + " 的建议至少写 " + NOTE_MIN.ToString() + " 个字。", 0, 0);
                        return;
                    }

                    string fselect = LearnSite.Common.GaugeItems.AppendNote(
                        LearnSite.Common.GaugeItems.BuildSelect(safe), note);
                    if (fselect.Length > 480)
                    {
                        fselect = fselect.Substring(0, 480);
                    }

                    // Fnum = 被评组员，Fsid = 当前学生（评价人）
                    SaveOne(kbll, lid, cid, cook, term, 1, pnum, cook.Sid, fselect,
                        score, GidOf(task.TpeerGid), 0);

                    writtenNums.Add(pnum);
                    peerCount++;
                }

                // 有没有漏评：名单与页面用的是同一个来源（GaugeReport.GetTeammates），
                // 页面已经先拦一次，这里再核一次，防止绕过前端只交一部分
                if (peerCount < mates.Count)
                {
                    WriteJson(context, false, "还有 " + (mates.Count - peerCount).ToString()
                        + " 位组员没有评，请把同组每位同学都评一遍再提交。", 0, 0);
                    return;
                }
            }

            // 补登课堂活动完成记录（含停留秒数），供 teacher/learnrate.aspx 统计
            try
            {
                new LearnSite.BLL.MenuWorks().MarkDone(cook.Sid, lid, cook.LoginTime);
            }
            catch
            {
                // 统计补登失败不影响提交结果
            }

            WriteJson(context, true, string.Empty, selfScore, peerCount);
        }
        catch (Exception ex)
        {
            WriteJson(context, false, "提交出错：" + ex.Message, 0, 0);
        }
    }

    /// <summary>
    /// 写一条评价（先按 (Flid, Frole, Fnum, Fsid) 删旧，再插新）。
    /// 自评：Fnum = Fsid = 本人；组内互评：Fnum = 被评人、Fsid = 评价人。
    /// </summary>
    private static void SaveOne(LearnSite.BLL.GaugeFeedback kbll, int lid, int cid,
        LearnSite.Model.Cook cook, int term, int role, string fnum, int fsid,
        string fselect, int score, int gid, int fmid)
    {
        try
        {
            kbll.DeleteByLid(lid, role, fnum, fsid);
        }
        catch
        {
            // 删除失败不阻断新增，最坏情况是多一条历史记录
        }

        LearnSite.Model.GaugeFeedback model = new LearnSite.Model.GaugeFeedback();
        model.Fcid = cid;
        model.Fmid = fmid;
        model.Fwid = 0;              // 0 = 非作品互评（汇总侧靠「Fwid 空或 0」识别）
        model.Fgid = gid;
        model.Fselect = fselect;
        model.Fscore = score;
        model.Fgood = false;
        model.Fdate = DateTime.Now;
        model.Fgrade = cook.Sgrade;
        model.Fclass = cook.Sclass;
        model.Fnum = fnum;
        model.Fsid = fsid;
        model.Frole = role;
        model.Fterm = term;
        model.Flid = lid;

        kbll.Add(model);
    }

    private static int GidOf(int? gid)
    {
        return gid.HasValue ? gid.Value : 0;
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

    /// <summary>学号进 where 串前的转义（单引号翻倍）——本文件只有「查已提交」这一处拼接</summary>
    private static string Esc(string s)
    {
        return (s ?? string.Empty).Replace("'", "''");
    }

    private static void WriteJson(HttpContext context, bool ok, string msg, int score, int count)
    {
        string json = "{\"ok\":" + (ok ? "true" : "false")
            + ",\"msg\":\"" + JsonEscape(msg) + "\""
            + ",\"selfScore\":" + score.ToString()
            + ",\"peerCount\":" + count.ToString() + "}";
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
