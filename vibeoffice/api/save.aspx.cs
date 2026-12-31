using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using System.Web.UI;

/// <summary>
/// 在线 Office 保存接口：把学生文件写到 vibeoffice/data，并同步一条作品记录
/// 说明：不改动平台核心代码，只沿用现有 Works / MenuWorks / Signin 的数据约定，
/// 因此保存后的分数会照常出现在「学习汇总」与闯关状态里。
/// </summary>
public partial class vibeoffice_api_save : System.Web.UI.Page
{
    private const int MaxBytes = 40 * 1024 * 1024; // 单次保存上限 40MB

    private static readonly string[] DocExts = { "docx", "docm", "dotx", "dotm", "xlsx", "xlsm", "xltx", "xltm", "pptx", "pptm", "ppsx", "ppsm", "potx", "potm", "rtf", "txt", "md", "html", "htm", "csv" };

    private bool _written;

    protected void Page_Load(object sender, EventArgs e)
    {
        Response.ContentType = "application/json";
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        try
        {
            Handle();
        }
        catch (Exception ex)
        {
            WriteJson("{\"ok\":false,\"message\":" + JsonString("保存失败：" + ex.Message) + "}");
        }
    }

    private void Handle()
    {
        if (!LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            WriteJson("{\"ok\":false,\"message\":" + JsonString("请先登录学生账号") + "}");
            return;
        }

        int lid = ParseInt(Request.QueryString["lid"]);
        if (lid <= 0)
        {
            WriteJson("{\"ok\":false,\"message\":" + JsonString("活动参数错误") + "}");
            return;
        }

        LearnSite.BLL.ListMenu lbll = new LearnSite.BLL.ListMenu();
        LearnSite.Model.ListMenu lmodel = lbll.GetModel(lid);
        if (lmodel == null || !lmodel.Lxid.HasValue)
        {
            WriteJson("{\"ok\":false,\"message\":" + JsonString("活动不存在") + "}");
            return;
        }

        LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
        string snum = cook.Snum == null ? "" : cook.Snum.Trim();
        if (!IsSafeNum(snum))
        {
            WriteJson("{\"ok\":false,\"message\":" + JsonString("读取学生信息失败，请重新登录") + "}");
            return;
        }

        string name = Request.QueryString["name"];
        string ext = ExtOf(name);
        if (!IsDocExt(ext))
        {
            WriteJson("{\"ok\":false,\"message\":" + JsonString("不支持保存这种文件类型：" + ext) + "}");
            return;
        }

        byte[] data = ReadBody();
        if (data == null)
        {
            WriteJson("{\"ok\":false,\"message\":" + JsonString("没有收到文件内容") + "}");
            return;
        }
        if (data.Length == 0)
        {
            WriteJson("{\"ok\":false,\"message\":" + JsonString("文件内容为空") + "}");
            return;
        }
        if (data.Length > MaxBytes)
        {
            WriteJson("{\"ok\":false,\"message\":" + JsonString("文件超过 40MB，无法保存") + "}");
            return;
        }

        int lxid = lmodel.Lxid.Value;
        int cid = Convert.ToInt32(lmodel.Lcid);

        LearnSite.Model.Mission mmodel = null;
        try
        {
            mmodel = new LearnSite.BLL.Mission().GetModel(lxid);
        }
        catch
        {
        }
        string title = mmodel == null ? "" : mmodel.Mtitle;
        if (string.IsNullOrEmpty(title)) title = lmodel.Ltitle;

        // 协作文档（活动地址带 coop=1）：整组共用 _g{组号}.{扩展名}，按版本号校验冲突
        if (IsCoop(mmodel))
        {
            SaveCoop(lid, lmodel, cook, snum, ext, data, title);
            return;
        }

        // 与平台作品目录一致：data/学年/年级/班级/课程/活动，只把根目录换成 data
        string dir = Path.Combine(Server.MapPath("~/vibeoffice/data"),
            cook.Syear.ToString(), cook.Sgrade.ToString(), cook.Sclass.ToString(),
            cid.ToString(), lxid.ToString());
        if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

        LearnSite.BLL.Works wbll = new LearnSite.BLL.Works();
        LearnSite.Model.Works exist = wbll.GetModelByStu(lmodel.Lxid.Value, snum);
        if (exist != null && exist.Wcheck)
        {
            // 老师已评价过就不再覆盖：先拦下来，避免留下改了却提交不了的文件
            WriteJson("{\"ok\":false,\"message\":" + JsonString("老师已评价本次作品，不能再提交；如需修改请联系老师") + "}");
            return;
        }

        // 同名文件可能被别的窗口刚改过：baseline 不一致时让前端确认覆盖
        string target = Path.Combine(dir, snum + "." + ext);
        bool force = Request.QueryString["force"] == "1";
        string baseline = Request.QueryString["base"];
        if (!force)
        {
            long currentTicks = File.Exists(target) ? File.GetLastWriteTimeUtc(target).Ticks : 0;
            if (string.IsNullOrEmpty(baseline) && currentTicks != 0)
            {
                WriteConflict();
                return;
            }
            if (!string.IsNullOrEmpty(baseline) && baseline != currentTicks.ToString())
            {
                WriteConflict();
                return;
            }
        }

        WriteFile(target, data);

        // 同一学生同一活动只保留一份文档，换编辑器类型时清掉旧扩展名
        CleanOtherExt(dir, snum, ext);

        // 兼容期清理：早期扁平目录 data/{活动编号}/ 里的同一学生文件不再使用，删掉避免两份并存
        string flatDir = Server.MapPath("~/vibeoffice/data/" + lid);
        if (!string.Equals(flatDir, dir, StringComparison.OrdinalIgnoreCase))
        {
            CleanOtherExt(flatDir, snum, "");
        }

        int score = 0;

        string relUrl = "/vibeoffice/api/file.aspx?lid=" + lid + "&num=" + HttpUtility.UrlEncode(snum);
        string wfile = snum + "." + ext;
        string wtitle = (title == null ? "" : title);
        if (wtitle.Length > 200) wtitle = wtitle.Substring(0, 200);

        DateTime now = DateTime.Now;
        int wid = 0;
        if (exist != null)
        {
            wid = exist.Wid;
            // 跨天提交沿用平台的“编辑天数”统计
            bool sameDay = exist.Wdate.HasValue && exist.Wdate.Value.DayOfYear == now.DayOfYear && exist.Wdate.Value.Year == now.Year;
            if (sameDay)
            {
                wbll.UpdateWorkUp(wid, relUrl, wfile, data.Length, now, true, "", wtitle);
            }
            else
            {
                wbll.UpdateWorkUpday(wid, relUrl, wfile, data.Length, now, true, "", wtitle);
            }
        }
        else
        {
            LearnSite.Model.Works m = new LearnSite.Model.Works();
            m.Wnum = snum;
            m.Wcid = cid;
            m.Wmid = lxid;
            m.Wmsort = lmodel.Lsort.HasValue ? lmodel.Lsort.Value : 0;
            m.Wfilename = wfile;
            m.Wtype = "34";
            m.Wurl = relUrl;
            m.Wlength = data.Length;
            m.Wdate = now;
            m.Wip = cook.LoginIp;
            m.Wtime = LearnSite.Common.Computer.TimePassed().ToString();
            m.Wcan = true;
            m.Wcheck = false;
            m.Wegg = 12;
            m.Whit = 0;
            m.Wgrade = cook.Sgrade;
            m.Wterm = cook.ThisTerm;
            m.Wsid = cook.Sid;
            m.Wclass = cook.Sclass;
            m.Wname = HttpUtility.UrlDecode(cook.Sname == null ? "" : cook.Sname);
            m.Wyear = cook.Syear;
            m.Wlid = lid;
            m.Wthumbnail = "";
            m.Wtitle = wtitle;
            m.Woffice = false;
            m.Wflash = false;
            m.Werror = false;
            m.Wscore = score;
            wid = wbll.AddWorkUp(m);
        }

        // 学生保存只记“已提交”，分数由教师在 workcheck / circleshow 里评
        LearnSite.DBUtility.DbHelperSQL.ExecuteSql(
            "update Works set Wpass=1 where Wid=@Wid",
            new SqlParameter[] { new SqlParameter("@Wid", wid) });

        try
        {
            // 活动完成记录：与上传类活动一致，重复保存仍只保留一条
            wbll.EnsureMenuWorksCompletion(cook.Sid, lid, DateTime.Parse(cook.LoginTime), now);
        }
        catch
        {
        }
        try
        {
            new LearnSite.BLL.Signin().UpdateQwork(cook.Sid, cid);
        }
        catch
        {
        }

        string mtime = File.GetLastWriteTimeUtc(target).Ticks.ToString();
        WriteJson("{\"ok\":true,\"score\":" + score + ",\"size\":" + data.Length
            + ",\"mtime\":" + JsonString(mtime)
            + ",\"time\":" + JsonString(now.ToString("HH:mm:ss")) + "}");
    }

    private static bool IsCoop(LearnSite.Model.Mission mission)
    {
        if (mission == null || string.IsNullOrEmpty(mission.Mexample)) return false;
        string v = QueryValue(mission.Mexample, "coop").Trim().ToLowerInvariant();
        return v == "1" || v == "true" || v == "yes";
    }

    private static string QueryValue(string url, string key)
    {
        if (string.IsNullOrEmpty(url)) return "";
        int index = url.IndexOf('?');
        if (index < 0 || index == url.Length - 1) return "";
        System.Collections.Specialized.NameValueCollection nv = HttpUtility.ParseQueryString(url.Substring(index));
        return nv[key] == null ? "" : nv[key];
    }

    private class MetaInfo
    {
        public int Version;
        public int Size;
        public string LastSnum = "";
        public string LastSname = "";
        public string LastTime = "";
        public string LastPos = "";
        public string MtimeTicks = "";
    }

    /// <summary>
    /// 协作保存：写入小组共享文件并按版本号校验冲突；成功后为组内每位成员各写一条 Works（保存者写完成记录）
    /// </summary>
    private void SaveCoop(int lid, LearnSite.Model.ListMenu lmodel, LearnSite.Model.Cook cook,
        string snum, string ext, byte[] data, string title)
    {
        int lxid = lmodel.Lxid.Value;
        int cid = Convert.ToInt32(lmodel.Lcid);

        int gid = 0;
        try
        {
            LearnSite.Model.Students stu = new LearnSite.BLL.Students().GetModel(cook.Sid);
            if (stu != null && stu.Sgroup.HasValue) gid = stu.Sgroup.Value;
        }
        catch
        {
        }
        if (gid <= 0)
        {
            WriteJson("{\"ok\":false,\"code\":\"nogroup\",\"message\":" + JsonString("本活动为小组协作，你还没有分组，请联系老师分组后再保存") + "}");
            return;
        }

        LearnSite.BLL.Works wbll = new LearnSite.BLL.Works();
        LearnSite.Model.Works saverExist = wbll.GetModelByStu(lxid, snum);
        if (saverExist != null && saverExist.Wcheck)
        {
            WriteJson("{\"ok\":false,\"message\":" + JsonString("老师已评价本次作品，不能再提交；如需修改请联系老师") + "}");
            return;
        }

        string dir = Path.Combine(Server.MapPath("~/vibeoffice/data"),
            cook.Syear.ToString(), cook.Sgrade.ToString(), cook.Sclass.ToString(),
            cid.ToString(), lxid.ToString());
        if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

        string target = Path.Combine(dir, "_g" + gid + "." + ext);
        string metaPath = Path.Combine(dir, "_g" + gid + ".meta.json");
        string tplPath = Path.Combine(Server.MapPath("~/vibeoffice/data/_tpl"), lxid + "." + ext);
        int baseVersion = ParseNonNegative(Request.QueryString["baseVersion"]);
        bool mergeRequested = Request.QueryString["merge"] == "1";
        bool preferMine = string.Equals(Request.QueryString["prefer"], "client", StringComparison.OrdinalIgnoreCase);
        DateTime now = DateTime.Now;

        int newVersion = 0;
        MetaInfo conflictMeta = null;
        bool conflict = false;
        bool mergeFailed = false;
        string mergeError = null;
        int mergeApplied = 0;
        List<string> mergeOverlaps = null;
        bool assignedSave = false;
        bool assignedUsed = false;
        bool assignedUnchanged = false;
        bool assignedStale = false;
        int assignedIgnored = 0;
        List<string> assignedIgnoredLabels = null;
        List<string> assignedAllowed = null;

        // 版本比较、三方合并、写盘、写 meta 放在同一把锁里，防止并发保存互相覆盖
        Application.Lock();
        try
        {
            MetaInfo cur = ReadMeta(metaPath);

            // 留一份初始基准快照 v0：组员在首个版本保存前就打开页面（baseVersion=0）时，
            // 保存冲突后才能以同一份初始内容（范例/早期组文件）为 base 做三方合并。
            EnsureBaseSnapshot(dir, gid, ext, cur.Version, target, tplPath);

            // 组长区间分工（D2）：表格文档且本人被分配了区域时，只接受分工区域内的改动
            List<LearnSite.Common.CoopAssign.CellRange> myRanges = null;
            if (string.Equals(ext, "xlsx", StringComparison.OrdinalIgnoreCase) && cur.Version > 0 && File.Exists(target))
            {
                myRanges = LearnSite.Common.CoopAssign.RangesFor(dir, gid, snum);
            }
            assignedSave = myRanges != null && myRanges.Count > 0;

            if (assignedSave)
            {
                byte[] merged;
                List<string> overlaps;
                string error;
                int applied;
                int ignored;
                List<string> ignoredLabels;
                if (LearnSite.Common.CoopMerge.TryMergeAssigned(dir, gid, ext, baseVersion, data, myRanges, preferMine,
                    out merged, out applied, out ignored, out ignoredLabels, out overlaps, out error))
                {
                    data = merged;
                    assignedUsed = true;
                    assignedStale = baseVersion != cur.Version;
                    mergeApplied = applied;
                    mergeOverlaps = overlaps;
                    assignedIgnored = ignored;
                    assignedIgnoredLabels = ignoredLabels;
                    assignedAllowed = LearnSite.Common.CoopAssign.Labels(myRanges);
                    if (applied == 0)
                    {
                        // 区域内没有写入任何改动：不生成新版本，避免无意义的版本递增
                        assignedUnchanged = true;
                        newVersion = cur.Version;
                    }
                }
                else
                {
                    mergeFailed = true;
                    mergeError = error;
                }
            }
            else if (cur.Version > 0 && baseVersion != cur.Version)
            {
                if (mergeRequested)
                {
                    // 三方合并：把我的改动合进组员的最新版本（表格 xlsx / 文字处理 docx / 演示 pptx）
                    byte[] merged;
                    List<string> overlaps;
                    string error;
                    int applied;
                    bool mergeOk;
                    if (string.Equals(ext, "docx", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(ext, "docm", StringComparison.OrdinalIgnoreCase))
                    {
                        mergeOk = LearnSite.Common.CoopDocxMerge.TryMerge(dir, gid, baseVersion, data, preferMine,
                            out merged, out applied, out overlaps, out error);
                    }
                    else if (string.Equals(ext, "pptx", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(ext, "pptm", StringComparison.OrdinalIgnoreCase))
                    {
                        mergeOk = LearnSite.Common.CoopPptxMerge.TryMerge(dir, gid, baseVersion, data, preferMine,
                            out merged, out applied, out overlaps, out error);
                    }
                    else
                    {
                        mergeOk = LearnSite.Common.CoopMerge.TryMerge(dir, gid, ext, baseVersion, data, preferMine,
                            out merged, out applied, out overlaps, out error);
                    }
                    if (mergeOk)
                    {
                        data = merged;
                        mergeApplied = applied;
                        mergeOverlaps = overlaps;
                    }
                    else
                    {
                        mergeFailed = true;
                        mergeError = error;
                    }
                }
                else
                {
                    conflict = true;
                    conflictMeta = cur;
                }
            }

            if (!conflict && !mergeFailed && !assignedUnchanged)
            {
                // 覆盖前先留快照：既做三方合并的 base，也为历史版本留数据
                LearnSite.Common.CoopMerge.SnapshotVersion(dir, gid, ext, cur.Version, target);

                WriteFileAtomic(target, data);
                CleanOtherExt(dir, "_g" + gid, ext);
                newVersion = cur.Version + 1;
                MetaInfo next = new MetaInfo();
                next.Version = newVersion;
                next.Size = data.Length;
                next.LastSnum = snum;
                next.LastSname = HttpUtility.UrlDecode(cook.Sname == null ? "" : cook.Sname);
                next.LastTime = now.ToString("yyyy-MM-dd HH:mm:ss");
                string savePos = Request.QueryString["pos"];
                savePos = (savePos == null ? "" : savePos.Trim());
                if (savePos.Length > 64) savePos = savePos.Substring(0, 64);
                next.LastPos = savePos;
                next.MtimeTicks = File.Exists(target) ? File.GetLastWriteTimeUtc(target).Ticks.ToString() : "";
                WriteMetaAtomic(metaPath, next);
                LearnSite.Common.CoopVersionCache.Invalidate(metaPath);
            }
        }
        finally
        {
            Application.UnLock();
        }

        if (mergeFailed)
        {
            string failCode = assignedSave ? "assigned_failed" : "merge_unsupported";
            string failMsg = assignedSave
                ? (string.IsNullOrEmpty(mergeError) ? "按分工保存失败，请载入最新版后重试。" : mergeError)
                : (string.IsNullOrEmpty(mergeError) ? "无法自动合并，请选择载入最新版或仍然覆盖。" : mergeError);
            WriteJson("{\"ok\":false,\"code\":\"" + failCode + "\",\"message\":" + JsonString(failMsg) + "}");
            return;
        }

        if (conflict)
        {
            string who = string.IsNullOrEmpty(conflictMeta.LastSname) ? "其他组员" : conflictMeta.LastSname;
            string clock = conflictMeta.LastTime == null ? "" : conflictMeta.LastTime;
            if (clock.Length >= 16) clock = clock.Substring(11, 5);
            string msg = who + " 在 " + clock + " 保存了更新的版本";
            if (!string.IsNullOrEmpty(conflictMeta.LastPos)) msg += "（他当时的位置：" + conflictMeta.LastPos + "）";
            if (baseVersion > 0) msg += "，你在第 " + baseVersion + " 版";
            WriteJson("{\"ok\":false,\"code\":\"conflict\",\"message\":" + JsonString(msg)
                + ",\"current\":{\"version\":" + conflictMeta.Version
                + ",\"lastSnum\":" + JsonString(conflictMeta.LastSnum)
                + ",\"lastSname\":" + JsonString(conflictMeta.LastSname)
                + ",\"time\":" + JsonString(conflictMeta.LastTime)
                + ",\"lastPos\":" + JsonString(conflictMeta.LastPos)
                + ",\"size\":" + conflictMeta.Size + "}}");
            return;
        }

        string relUrl = "/vibeoffice/api/file.aspx?lid=" + lid + "&gid=" + gid;
        string wfile = "_g" + gid + "." + ext;
        string wtitle = (title == null ? "" : title);
        if (wtitle.Length > 200) wtitle = wtitle.Substring(0, 200);

        // 组内全员各写一条 Works（已确认口径）；新记录 Wscore=0，已有分数不覆盖
        DataTable members = null;
        try
        {
            members = new LearnSite.BLL.Students().GroupMembers(cook.Sgrade, cook.Sclass, gid);
        }
        catch
        {
        }

        bool saverHandled = false;
        if (members != null && members.Rows.Count > 0)
        {
            foreach (DataRow row in members.Rows)
            {
                string msnum = row["Snum"] == DBNull.Value ? "" : row["Snum"].ToString().Trim();
                if (msnum.Length == 0) continue;
                int msid = row["Sid"] == DBNull.Value ? 0 : Convert.ToInt32(row["Sid"]);
                string mname = row["Sname"] == DBNull.Value ? "" : row["Sname"].ToString();
                bool isSaver = string.Equals(msnum, snum, StringComparison.OrdinalIgnoreCase);
                LearnSite.Model.Works existing = isSaver ? saverExist : wbll.GetModelByStu(lxid, msnum);
                int wid = UpsertGroupWork(wbll, existing, lid, lxid, cid, lmodel, cook, msnum, msid, mname,
                    relUrl, wfile, wtitle, data.Length, now, isSaver);
                MarkSubmitted(wid);
                if (isSaver) saverHandled = true;
            }
        }
        if (!saverHandled)
        {
            int wid = UpsertGroupWork(wbll, saverExist, lid, lxid, cid, lmodel, cook, snum, cook.Sid,
                HttpUtility.UrlDecode(cook.Sname == null ? "" : cook.Sname), relUrl, wfile, wtitle, data.Length, now, true);
            MarkSubmitted(wid);
        }

        try
        {
            // 完成记录：按已确认口径只给保存者写一条
            wbll.EnsureMenuWorksCompletion(cook.Sid, lid, DateTime.Parse(cook.LoginTime), now);
        }
        catch
        {
        }
        try
        {
            new LearnSite.BLL.Signin().UpdateQwork(cook.Sid, cid);
        }
        catch
        {
        }

        string mtime = File.GetLastWriteTimeUtc(target).Ticks.ToString();
        string mergeInfo = "";
        if (assignedUsed)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append(",\"assigned\":true,\"applied\":").Append(mergeApplied);
            sb.Append(",\"ignored\":").Append(assignedIgnored);
            sb.Append(",\"stale\":").Append(assignedStale ? "true" : "false");
            sb.Append(",\"unchanged\":").Append(assignedUnchanged ? "true" : "false");
            sb.Append(",\"allowed\":[");
            if (assignedAllowed != null)
            {
                for (int i = 0; i < assignedAllowed.Count; i++)
                {
                    if (i > 0) sb.Append(',');
                    sb.Append(JsonString(assignedAllowed[i]));
                }
            }
            sb.Append("],\"ignoredLabels\":[");
            if (assignedIgnoredLabels != null)
            {
                for (int i = 0; i < assignedIgnoredLabels.Count; i++)
                {
                    if (i > 0) sb.Append(',');
                    sb.Append(JsonString(assignedIgnoredLabels[i]));
                }
            }
            sb.Append("],\"overlaps\":[");
            if (mergeOverlaps != null)
            {
                for (int i = 0; i < mergeOverlaps.Count; i++)
                {
                    if (i > 0) sb.Append(',');
                    sb.Append(JsonString(mergeOverlaps[i]));
                }
            }
            sb.Append(']');
            mergeInfo = sb.ToString();
        }
        else if (mergeOverlaps != null)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append(",\"merged\":true,\"applied\":").Append(mergeApplied).Append(",\"overlaps\":[");
            for (int i = 0; i < mergeOverlaps.Count; i++)
            {
                if (i > 0) sb.Append(',');
                sb.Append(JsonString(mergeOverlaps[i]));
            }
            sb.Append(']');
            mergeInfo = sb.ToString();
        }
        WriteJson("{\"ok\":true,\"score\":0,\"size\":" + data.Length
            + ",\"version\":" + newVersion
            + ",\"mtime\":" + JsonString(mtime)
            + ",\"time\":" + JsonString(now.ToString("HH:mm:ss")) + mergeInfo + "}");
    }

    private static int UpsertGroupWork(LearnSite.BLL.Works wbll, LearnSite.Model.Works existing,
        int lid, int lxid, int cid, LearnSite.Model.ListMenu lmodel, LearnSite.Model.Cook cook,
        string msnum, int msid, string mname, string relUrl, string wfile, string wtitle,
        int dataLength, DateTime now, bool isSaver)
    {
        if (existing != null)
        {
            int wid = existing.Wid;
            if (isSaver)
            {
                bool sameDay = existing.Wdate.HasValue && existing.Wdate.Value.DayOfYear == now.DayOfYear && existing.Wdate.Value.Year == now.Year;
                if (sameDay)
                {
                    wbll.UpdateWorkUp(wid, relUrl, wfile, dataLength, now, true, "", wtitle);
                }
                else
                {
                    wbll.UpdateWorkUpday(wid, relUrl, wfile, dataLength, now, true, "", wtitle);
                }
            }
            else
            {
                wbll.UpdateWorkUp(wid, relUrl, wfile, dataLength, now, true, "", wtitle);
            }
            return wid;
        }

        LearnSite.Model.Works m = new LearnSite.Model.Works();
        m.Wnum = msnum;
        m.Wcid = cid;
        m.Wmid = lxid;
        m.Wmsort = lmodel.Lsort.HasValue ? lmodel.Lsort.Value : 0;
        m.Wfilename = wfile;
        m.Wtype = "34";
        m.Wurl = relUrl;
        m.Wlength = dataLength;
        m.Wdate = now;
        m.Wip = cook.LoginIp;
        m.Wtime = LearnSite.Common.Computer.TimePassed().ToString();
        m.Wcan = true;
        m.Wcheck = false;
        m.Wegg = 12;
        m.Whit = 0;
        m.Wgrade = cook.Sgrade;
        m.Wterm = cook.ThisTerm;
        m.Wsid = msid;
        m.Wclass = cook.Sclass;
        m.Wname = mname;
        m.Wyear = cook.Syear;
        m.Wlid = lid;
        m.Wthumbnail = "";
        m.Wtitle = wtitle;
        m.Woffice = false;
        m.Wflash = false;
        m.Werror = false;
        m.Wscore = 0;
        return wbll.AddWorkUp(m);
    }

    private static void MarkSubmitted(int wid)
    {
        if (wid <= 0) return;
        LearnSite.DBUtility.DbHelperSQL.ExecuteSql(
            "update Works set Wpass=1 where Wid=@Wid",
            new SqlParameter[] { new SqlParameter("@Wid", wid) });
    }

    /// <summary>
    /// 记录协作基准快照 _g{组号}.v0.{扩展名}：首个版本保存前优先复制已有组文件（兼容早期没有 meta 的文档），
    /// 否则复制活动范例；已有 v0 时不再改动。失败不影响正常保存。
    /// </summary>
    private static void EnsureBaseSnapshot(string dir, int gid, string ext, int curVersion, string target, string tplPath)
    {
        try
        {
            string snap = Path.Combine(dir, "_g" + gid + ".v0." + ext);
            if (File.Exists(snap)) return;
            if (curVersion == 0 && File.Exists(target))
            {
                File.Copy(target, snap, true);
                return;
            }
            if (!string.IsNullOrEmpty(tplPath) && File.Exists(tplPath))
            {
                File.Copy(tplPath, snap, true);
            }
        }
        catch
        {
        }
    }

    private static MetaInfo ReadMeta(string metaPath)
    {
        MetaInfo info = new MetaInfo();
        try
        {
            if (!File.Exists(metaPath)) return info;
            string json = File.ReadAllText(metaPath);
            info.Version = MatchInt(json, "version");
            info.Size = MatchInt(json, "size");
            info.LastSnum = MatchString(json, "lastSnum");
            info.LastSname = MatchString(json, "lastSname");
            info.LastTime = MatchString(json, "lastTime");
            info.LastPos = MatchString(json, "lastPos");
            info.MtimeTicks = MatchString(json, "mtimeUtcTicks");
        }
        catch
        {
        }
        return info;
    }

    private static int MatchInt(string json, string key)
    {
        System.Text.RegularExpressions.Match m = System.Text.RegularExpressions.Regex.Match(
            json == null ? "" : json,
            "\"" + System.Text.RegularExpressions.Regex.Escape(key) + "\"\\s*:\\s*(\\d+)");
        int v;
        if (m.Success && int.TryParse(m.Groups[1].Value, out v)) return v;
        return 0;
    }

    private static string MatchString(string json, string key)
    {
        System.Text.RegularExpressions.Match m = System.Text.RegularExpressions.Regex.Match(
            json == null ? "" : json,
            "\"" + System.Text.RegularExpressions.Regex.Escape(key) + "\"\\s*:\\s*\"([^\"]*)\"");
        return m.Success ? m.Groups[1].Value : "";
    }

    private static void WriteMetaAtomic(string metaPath, MetaInfo info)
    {
        string json = "{\"version\":" + info.Version
            + ",\"size\":" + info.Size
            + ",\"mtimeUtcTicks\":" + JsonString(info.MtimeTicks)
            + ",\"lastSnum\":" + JsonString(info.LastSnum)
            + ",\"lastSname\":" + JsonString(info.LastSname)
            + ",\"lastPos\":" + JsonString(info.LastPos)
            + ",\"lastTime\":" + JsonString(info.LastTime)
            + "}";
        WriteFileAtomic(metaPath, System.Text.Encoding.UTF8.GetBytes(json));
    }

    /// <summary>
    /// 先写临时文件再原子替换，避免并发或中断留下半包
    /// </summary>
    private static void WriteFileAtomic(string path, byte[] data)
    {
        string dir = Path.GetDirectoryName(path);
        string temp = Path.Combine(string.IsNullOrEmpty(dir) ? "." : dir,
            Path.GetFileName(path) + "." + Guid.NewGuid().ToString("N") + ".tmp");
        try
        {
            using (FileStream fs = new FileStream(temp, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                fs.Write(data, 0, data.Length);
                fs.Flush();
            }
            if (File.Exists(path)) File.Replace(temp, path, null);
            else File.Move(temp, path);
        }
        finally
        {
            try { if (File.Exists(temp)) File.Delete(temp); }
            catch { }
        }
    }

    private static int ParseNonNegative(string value)
    {
        int result;
        if (!string.IsNullOrEmpty(value) && int.TryParse(value.Trim(), out result) && result >= 0) return result;
        return 0;
    }

    private byte[] ReadBody()
    {
        if (Request.ContentLength <= 0) return null;
        if (Request.ContentLength > MaxBytes + 1024) return null;

        Stream input = Request.InputStream;
        try { input.Position = 0; }
        catch { }
        using (MemoryStream ms = new MemoryStream())
        {
            input.CopyTo(ms);
            return ms.ToArray();
        }
    }

    private static void WriteFile(string path, byte[] data)
    {
        string temp = path + ".tmp";
        using (FileStream fs = new FileStream(temp, FileMode.Create, FileAccess.Write, FileShare.None))
        {
            fs.Write(data, 0, data.Length);
            fs.Flush();
        }
        if (File.Exists(path)) File.Delete(path);
        File.Move(temp, path);
    }

    private static void CleanOtherExt(string dir, string snum, string keepExt)
    {
        if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return;
        string[] files = Directory.GetFiles(dir, snum + ".*");
        foreach (string f in files)
        {
            // 跳过 _g{组号}.v{版本}.{扩展名} 历史快照，清理只针对文档本体
            if (Path.GetFileNameWithoutExtension(f) != snum) continue;
            string ext = ExtOf(f);
            if (ext == keepExt) continue;
            if (!IsDocExt(ext)) continue;
            try { File.Delete(f); }
            catch { }
        }
    }

    private void WriteConflict()
    {
        WriteJson("{\"ok\":false,\"conflict\":true,\"message\":" + JsonString("该文件已被其他窗口保存过") + "}");
    }

    private void WriteJson(string json)
    {
        if (_written) return;
        _written = true;
        Response.Write(json);
    }

    private static string ExtOf(string name)
    {
        if (string.IsNullOrEmpty(name)) return "";
        int index = name.LastIndexOf('.');
        if (index < 0 || index == name.Length - 1) return "";
        return name.Substring(index + 1).Trim().ToLowerInvariant();
    }

    private static bool IsDocExt(string ext)
    {
        if (string.IsNullOrEmpty(ext)) return false;
        return Array.IndexOf(DocExts, ext) >= 0;
    }

    /// <summary>
    /// 学号直接用作文件名，只允许字母、数字、连字符和下划线
    /// </summary>
    private static bool IsSafeNum(string num)
    {
        if (string.IsNullOrEmpty(num) || num.Length > 30) return false;
        foreach (char c in num)
        {
            if (!(char.IsLetterOrDigit(c) || c == '-' || c == '_')) return false;
        }
        return true;
    }

    private static int ParseInt(string value)
    {
        int result;
        if (!string.IsNullOrEmpty(value) && int.TryParse(value.Trim(), out result) && result > 0) return result;
        return 0;
    }

    private static string JsonString(string value)
    {
        return "\"" + HttpUtility.JavaScriptStringEncode(value == null ? "" : value) + "\"";
    }
}
