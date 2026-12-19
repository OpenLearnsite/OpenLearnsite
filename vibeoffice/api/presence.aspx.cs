using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI;
using Newtonsoft.Json.Linq;

/// <summary>
/// 在线协作感知接口（阶段 B）：
/// - 学生：POST 心跳，上报当前位置与未保存状态，同时取回本组在线成员、编辑位置与当前文件版本；
/// - 教师：GET ?all=1，只读拉取本活动全部小组的在线/离线成员与位置（供 coopview.aspx 使用）。
/// 在线表放在 Application 内存里，按活动隔离，8 秒无心跳即视为离线；不写数据库。
/// </summary>
public partial class vibeoffice_api_presence : System.Web.UI.Page
{
    private const int TtlMs = 8000;
    private const int MaxEntriesPerActivity = 200;
    private const long KickTtlMs = 5 * 60 * 1000;   // 教师强制下线后，5 分钟内拒绝该学生心跳

    private class PresenceEntry
    {
        public int Sid;
        public string Snum = "";
        public string Sname = "";
        public bool Leader;
        public int Sgrade;
        public int Sclass;
        public int Sgroup;
        public string TabId = "";
        public string App = "";
        public bool Dirty;
        public int Version;
        public string PosType = "none";
        public string PosLabel = "";
        public string PosSheet = "";
        public int R;
        public int C;
        public int R2;
        public int C2;
        public int Para;
        public int Slide;
        public long LastSeen;

        public PresenceEntry Clone()
        {
            PresenceEntry e = new PresenceEntry();
            e.Sid = Sid;
            e.Snum = Snum;
            e.Sname = Sname;
            e.Leader = Leader;
            e.Sgrade = Sgrade;
            e.Sclass = Sclass;
            e.Sgroup = Sgroup;
            e.TabId = TabId;
            e.App = App;
            e.Dirty = Dirty;
            e.Version = Version;
            e.PosType = PosType;
            e.PosLabel = PosLabel;
            e.PosSheet = PosSheet;
            e.R = R;
            e.C = C;
            e.R2 = R2;
            e.C2 = C2;
            e.Para = Para;
            e.Slide = Slide;
            e.LastSeen = LastSeen;
            return e;
        }
    }

    private class VersionMeta
    {
        public int N;
        public int Size;
        public string LastSnum = "";
        public string LastSname = "";
        public string Time = "";
    }

    private class GroupCard
    {
        public int Sgrade;
        public int Sclass;
        public int Sgroup;
        public List<GroupMemberRow> Members = new List<GroupMemberRow>();
        public VersionMeta Version = new VersionMeta();
    }

    private class GroupMemberRow
    {
        public string Snum = "";
        public string Sname = "";
        public bool Leader;
        public bool Online;
        public PresenceEntry Entry;
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        Response.ContentType = "application/json";
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        Response.Cache.SetNoStore();
        try
        {
            Handle();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.WriteLine("vibeoffice/presence.aspx error: " + ex);
            WriteJson("{\"ok\":false,\"code\":\"error\",\"message\":" + JsonString("协作信息暂时不可用") + "}");
        }
    }

    private void Handle()
    {
        int lid = ParseInt(Request.QueryString["lid"]);
        if (lid <= 0)
        {
            WriteJson("{\"ok\":false,\"code\":\"bad\"}");
            return;
        }

        LearnSite.Model.ListMenu lmodel = new LearnSite.BLL.ListMenu().GetModel(lid);
        if (lmodel == null || !lmodel.Lxid.HasValue)
        {
            WriteJson("{\"ok\":false,\"code\":\"bad\"}");
            return;
        }
        int lxid = lmodel.Lxid.Value;
        LearnSite.Model.Mission mission = null;
        try
        {
            mission = new LearnSite.BLL.Mission().GetModel(lxid);
        }
        catch
        {
        }

        bool isStu = LearnSite.Common.CookieHelp.IsStudentLogin();
        bool isTea = LearnSite.Common.CookieHelp.IsTeacherLogin();
        if (!isStu && !isTea)
        {
            WriteJson("{\"ok\":false,\"code\":\"auth\"}");
            return;
        }

        bool coop = mission != null && IsCoop(mission.Mexample);
        if (!coop)
        {
            WriteJson("{\"ok\":false,\"code\":\"notcoop\",\"message\":" + JsonString("该活动未开启协作文档") + "}");
            return;
        }

        if (Request.QueryString["all"] == "1" && isTea)
        {
            HandleTeacher(lid, lmodel, mission);
            return;
        }
        if (isTea && Request.QueryString["stats"] == "1")
        {
            HandleStats(lid);
            return;
        }
        if (isTea && !string.IsNullOrEmpty(Request.QueryString["kick"]))
        {
            HandleKick(lid);
            return;
        }
        if (isStu)
        {
            HandleStudent(lid, lmodel, mission);
            return;
        }
        WriteJson("{\"ok\":false,\"code\":\"auth\"}");
    }

    /* ------------------------------------------------------------ 学生心跳 */

    private void HandleStudent(int lid, LearnSite.Model.ListMenu lmodel, LearnSite.Model.Mission mission)
    {
        int lxid = lmodel.Lxid.Value;
        int cid = Convert.ToInt32(lmodel.Lcid);

        LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
        string snum = cook.Snum == null ? "" : cook.Snum.Trim();
        if (snum.Length == 0)
        {
            WriteJson("{\"ok\":false,\"code\":\"auth\"}");
            return;
        }

        // 被教师强制下线的学生：在有效期内直接拒绝心跳，离开页面通知除外
        if (Request.QueryString["bye"] != "1" && IsKicked(lid, snum))
        {
            WriteJson("{\"ok\":false,\"code\":\"kicked\",\"message\":" + JsonString("你已被老师暂时下线，请稍后再试") + "}");
            return;
        }

        int gid = 0;
        bool leader = false;
        int sgrade = cook.Sgrade;
        int sclass = cook.Sclass;
        try
        {
            LearnSite.Model.Students stu = new LearnSite.BLL.Students().GetModel(cook.Sid);
            if (stu != null)
            {
                if (stu.Sgroup.HasValue) gid = stu.Sgroup.Value;
                leader = stu.Sleader;
                if (stu.Sgrade.HasValue && stu.Sgrade.Value > 0) sgrade = stu.Sgrade.Value;
                if (stu.Sclass.HasValue && stu.Sclass.Value > 0) sclass = stu.Sclass.Value;
            }
        }
        catch
        {
        }
        if (gid <= 0)
        {
            WriteJson("{\"ok\":false,\"code\":\"nogroup\",\"message\":" + JsonString("你还没有分组，暂时无法协作") + "}");
            return;
        }

        // 离开通知：直接把这个学生的在线记录删掉
        if (Request.QueryString["bye"] == "1")
        {
            Application.Lock();
            try
            {
                Dictionary<string, PresenceEntry> store = GetStore(lid, false);
                if (store != null) store.Remove(snum);
            }
            finally
            {
                Application.UnLock();
            }
            WriteJson("{\"ok\":true,\"bye\":true}");
            return;
        }

        PresenceEntry incoming = new PresenceEntry();
        incoming.Sid = cook.Sid;
        incoming.Snum = snum;
        incoming.Sname = HttpUtility.UrlDecode(cook.Sname == null ? "" : cook.Sname);
        incoming.Leader = leader;
        incoming.Sgrade = sgrade;
        incoming.Sclass = sclass;
        incoming.Sgroup = gid;
        incoming.LastSeen = NowMs();

        if (Request.HttpMethod == "POST")
        {
            string body = ReadBody();
            if (body.Length > 0)
            {
                try
                {
                    JObject jo = JObject.Parse(body);
                    incoming.TabId = Truncate(Str(jo["tabId"]), 40);
                    incoming.App = Truncate(Str(jo["app"]), 16);
                    incoming.Dirty = Bool(jo["dirty"]);
                    incoming.Version = ClampInt(Int(jo["version"]), 0, 100000000);
                    JObject pos = jo["pos"] as JObject;
                    if (pos != null)
                    {
                        string pt = Truncate(Str(pos["type"]).ToLowerInvariant(), 8);
                        if (pt == "cell" || pt == "para" || pt == "slide") incoming.PosType = pt;
                        incoming.PosLabel = Truncate(Str(pos["label"]), 64);
                        incoming.PosSheet = Truncate(Str(pos["sheet"]), 64);
                        incoming.R = ClampInt(Int(pos["r"]), 0, 1048576);
                        incoming.C = ClampInt(Int(pos["c"]), 0, 1048576);
                        incoming.R2 = ClampInt(Int(pos["r2"]), 0, 1048576);
                        incoming.C2 = ClampInt(Int(pos["c2"]), 0, 1048576);
                        incoming.Para = ClampInt(Int(pos["para"]), 0, 1048576);
                        incoming.Slide = ClampInt(Int(pos["slide"]), 0, 1048576);
                    }
                }
                catch
                {
                    // 心跳内容异常时仍视为在线，只是位置为空
                }
            }
        }

        long now = NowMs();
        List<PresenceEntry> peers = new List<PresenceEntry>();

        Application.Lock();
        try
        {
            Dictionary<string, PresenceEntry> store = GetStore(lid, true);
            PurgeExpired(store, now);
            if (Request.HttpMethod == "POST")
            {
                if (!store.ContainsKey(snum) && store.Count >= MaxEntriesPerActivity)
                {
                    EvictOldest(store);
                }
                store[snum] = incoming;
            }
            foreach (PresenceEntry e in store.Values)
            {
                if (e.Sgrade == sgrade && e.Sclass == sclass && e.Sgroup == gid)
                {
                    peers.Add(e.Clone());
                }
            }
        }
        finally
        {
            Application.UnLock();
        }

        // 当前组文件版本（与 save.aspx 相同目录口径：学生 Cookie 的学年/年级/班级）
        VersionMeta ver = new VersionMeta();
        try
        {
            string dir = Path.Combine(Server.MapPath("~/vibeoffice/data"),
                cook.Syear.ToString(), cook.Sgrade.ToString(), cook.Sclass.ToString(),
                cid.ToString(), lxid.ToString());
            ver = ReadMeta(Path.Combine(dir, "_g" + gid + ".meta.json"));
        }
        catch
        {
        }

        StringBuilder sb = new StringBuilder();
        sb.Append("{\"ok\":true,\"now\":").Append(now);
        sb.Append(",\"coop\":true,\"groupId\":").Append(gid);
        sb.Append(",\"leader\":").Append(leader ? "true" : "false");
        sb.Append(",\"version\":").Append(VersionJson(ver));
        sb.Append(",\"members\":[");
        peers.Sort(delegate (PresenceEntry a, PresenceEntry b)
        {
            if (a.Snum == snum && b.Snum != snum) return -1;
            if (b.Snum == snum && a.Snum != snum) return 1;
            if (a.Leader != b.Leader) return a.Leader ? -1 : 1;
            return string.CompareOrdinal(a.Snum, b.Snum);
        });
        for (int i = 0; i < peers.Count; i++)
        {
            if (i > 0) sb.Append(",");
            PresenceEntry e = peers[i];
            sb.Append("{\"snum\":").Append(JsonString(e.Snum));
            sb.Append(",\"sname\":").Append(JsonString(e.Sname));
            sb.Append(",\"leader\":").Append(e.Leader ? "true" : "false");
            sb.Append(",\"tabId\":").Append(JsonString(e.TabId));
            sb.Append(",\"app\":").Append(JsonString(e.App));
            sb.Append(",\"dirty\":").Append(e.Dirty ? "true" : "false");
            sb.Append(",\"age\":").Append(Math.Max(0, now - e.LastSeen));
            sb.Append(",\"version\":").Append(e.Version);
            sb.Append(",\"pos\":").Append(PosJson(e));
            sb.Append("}");
        }
        sb.Append("]}");
        WriteJson(sb.ToString());
    }

    /* ------------------------------------------------------------ 教师观察 */

    private void HandleTeacher(int lid, LearnSite.Model.ListMenu lmodel, LearnSite.Model.Mission mission)
    {
        int lxid = lmodel.Lxid.Value;
        int cid = Convert.ToInt32(lmodel.Lcid);
        long now = NowMs();

        List<PresenceEntry> snapshot = new List<PresenceEntry>();
        Application.Lock();
        try
        {
            Dictionary<string, PresenceEntry> store = GetStore(lid, false);
            if (store != null)
            {
                PurgeExpired(store, now);
                foreach (PresenceEntry e in store.Values) snapshot.Add(e.Clone());
            }
        }
        finally
        {
            Application.UnLock();
        }

        // 当前上课班级（老师点过「开始上课」才有）
        List<int[]> classPairs = new List<int[]>();
        string notice = "";
        int hid = 0;
        try
        {
            hid = new LearnSite.Model.TeaCook().Hid;
        }
        catch
        {
        }
        if (hid > 0)
        {
            try
            {
                DataTable dt = new LearnSite.BLL.Room().GetCurrentTeachingClass(hid);
                if (dt != null && dt.Rows.Count > 0)
                {
                    int g = Convert.ToInt32(dt.Rows[0]["Rgrade"]);
                    int c = Convert.ToInt32(dt.Rows[0]["Rclass"]);
                    if (g > 0 && c > 0) classPairs.Add(new int[] { g, c });
                }
            }
            catch
            {
            }
        }
        if (classPairs.Count == 0)
        {
            Dictionary<string, int[]> seen = new Dictionary<string, int[]>();
            foreach (PresenceEntry e in snapshot)
            {
                string k = e.Sgrade + "|" + e.Sclass;
                if (e.Sgrade > 0 && e.Sclass > 0 && !seen.ContainsKey(k))
                {
                    seen[k] = new int[] { e.Sgrade, e.Sclass };
                    classPairs.Add(seen[k]);
                }
            }
            if (snapshot.Count > 0)
            {
                notice = "未检测到当前正在上课的班级，下面只列出在线成员所在的班级；离线同学暂未列出。";
            }
            else
            {
                notice = "未检测到当前正在上课的班级，且目前没有学生在线。";
            }
        }

        List<GroupCard> groups = new List<GroupCard>();

        // 1) 先按班级名单铺开（含离线成员）
        foreach (int[] pair in classPairs)
        {
            DataTable roster = QueryRoster(pair[0], pair[1]);
            if (roster == null) continue;
            Dictionary<int, GroupCard> byGroup = new Dictionary<int, GroupCard>();
            foreach (DataRow row in roster.Rows)
            {
                int sgid = row["Sgroup"] == DBNull.Value ? 0 : Convert.ToInt32(row["Sgroup"]);
                GroupCard card;
                if (!byGroup.TryGetValue(sgid, out card))
                {
                    card = new GroupCard();
                    card.Sgrade = pair[0];
                    card.Sclass = pair[1];
                    card.Sgroup = sgid;
                    byGroup[sgid] = card;
                    groups.Add(card);
                }
                GroupMemberRow m = new GroupMemberRow();
                m.Snum = row["Snum"] == DBNull.Value ? "" : row["Snum"].ToString().Trim();
                m.Sname = row["Sname"] == DBNull.Value ? "" : row["Sname"].ToString();
                m.Leader = row["Sleader"] != DBNull.Value && Convert.ToBoolean(row["Sleader"]);
                card.Members.Add(m);
            }
        }

        // 2) 把在线记录并入分组；名单里没有的（例如未开始上课/未分组）也建卡片，保证在线可见
        foreach (PresenceEntry e in snapshot)
        {
            GroupCard target = null;
            foreach (GroupCard g in groups)
            {
                if (g.Sgrade == e.Sgrade && g.Sclass == e.Sclass && g.Sgroup == e.Sgroup)
                {
                    target = g;
                    break;
                }
            }
            GroupMemberRow hit = null;
            if (target != null)
            {
                foreach (GroupMemberRow m in target.Members)
                {
                    if (string.Equals(m.Snum, e.Snum, StringComparison.OrdinalIgnoreCase))
                    {
                        hit = m;
                        break;
                    }
                }
            }
            if (hit == null)
            {
                if (target == null)
                {
                    target = new GroupCard();
                    target.Sgrade = e.Sgrade;
                    target.Sclass = e.Sclass;
                    target.Sgroup = e.Sgroup;
                    groups.Add(target);
                }
                hit = new GroupMemberRow();
                hit.Snum = e.Snum;
                hit.Sname = e.Sname;
                hit.Leader = e.Leader;
                target.Members.Add(hit);
            }
            hit.Online = true;
            hit.Entry = e;
            hit.Leader = hit.Leader || e.Leader;
        }

        // 3) 每个组读一下版本（找不到文件时 n=0）
        foreach (GroupCard g in groups)
        {
            try
            {
                string dir = FindGroupDir(Server.MapPath("~/vibeoffice/data"), cid, lxid, g.Sgroup);
                if (dir.Length > 0) g.Version = ReadMeta(Path.Combine(dir, "_g" + g.Sgroup + ".meta.json"));
            }
            catch
            {
            }
        }

        // 排序：有在线成员的组靠前，组号升序
        groups.Sort(delegate (GroupCard a, GroupCard b)
        {
            int ca = OnlineCount(a);
            int cb = OnlineCount(b);
            if (ca != cb) return cb - ca;
            if (a.Sgrade != b.Sgrade) return a.Sgrade - b.Sgrade;
            if (a.Sclass != b.Sclass) return a.Sclass - b.Sclass;
            return a.Sgroup - b.Sgroup;
        });

        StringBuilder sb = new StringBuilder();
        sb.Append("{\"ok\":true,\"coop\":true,\"now\":").Append(now);
        sb.Append(",\"notice\":").Append(JsonString(notice));
        sb.Append(",\"version\":").Append(groups.Count > 0 ? VersionJson(groups[0].Version) : VersionJson(new VersionMeta()));
        sb.Append(",\"groups\":[");
        for (int i = 0; i < groups.Count; i++)
        {
            if (i > 0) sb.Append(",");
            GroupCard g = groups[i];
            sb.Append("{\"sgrade\":").Append(g.Sgrade);
            sb.Append(",\"sclass\":").Append(g.Sclass);
            sb.Append(",\"sgroup\":").Append(g.Sgroup);
            sb.Append(",\"groupTitle\":").Append(JsonString(g.Sgroup > 0 ? ("第 " + g.Sgroup + " 组") : "未分组"));
            sb.Append(",\"onlineCount\":").Append(OnlineCount(g));
            sb.Append(",\"memberCount\":").Append(g.Members.Count);
            sb.Append(",\"version\":").Append(VersionJson(g.Version));
            sb.Append(",\"members\":[");
            // 在线在前、组长在前
            List<GroupMemberRow> ms = new List<GroupMemberRow>(g.Members);
            ms.Sort(delegate (GroupMemberRow a, GroupMemberRow b)
            {
                if (a.Online != b.Online) return a.Online ? -1 : 1;
                if (a.Leader != b.Leader) return a.Leader ? -1 : 1;
                return string.CompareOrdinal(a.Snum, b.Snum);
            });
            for (int j = 0; j < ms.Count; j++)
            {
                if (j > 0) sb.Append(",");
                GroupMemberRow m = ms[j];
                sb.Append("{\"snum\":").Append(JsonString(m.Snum));
                sb.Append(",\"sname\":").Append(JsonString(m.Sname));
                sb.Append(",\"leader\":").Append(m.Leader ? "true" : "false");
                sb.Append(",\"online\":").Append(m.Online ? "true" : "false");
                if (m.Online && m.Entry != null)
                {
                    PresenceEntry e = m.Entry;
                    sb.Append(",\"tabId\":").Append(JsonString(e.TabId));
                    sb.Append(",\"app\":").Append(JsonString(e.App));
                    sb.Append(",\"dirty\":").Append(e.Dirty ? "true" : "false");
                    sb.Append(",\"age\":").Append(Math.Max(0, now - e.LastSeen));
                    sb.Append(",\"version\":").Append(e.Version);
                    sb.Append(",\"pos\":").Append(PosJson(e));
                }
                sb.Append("}");
            }
            sb.Append("]}");
        }
        sb.Append("]}");
        WriteJson(sb.ToString());
    }

    private static int OnlineCount(GroupCard g)
    {
        int n = 0;
        foreach (GroupMemberRow m in g.Members)
        {
            if (m.Online) n++;
        }
        return n;
    }

    private static DataTable QueryRoster(int grade, int classNum)
    {
        try
        {
            string sql = "SELECT Sid, Snum, Sname, Sgroup, Sleader FROM Students WHERE Sgrade=@g AND Sclass=@c ORDER BY Sgroup, Sleader DESC, Snum";
            SqlParameter[] ps = new SqlParameter[] {
                new SqlParameter("@g", grade),
                new SqlParameter("@c", classNum)
            };
            DataSet ds = LearnSite.DBUtility.DbHelperSQL.Query(sql, ps);
            if (ds != null && ds.Tables.Count > 0) return ds.Tables[0];
        }
        catch
        {
        }
        return null;
    }

    /* ------------------------------------------------------------ 强制下线 */

    /// <summary>教师把某个学生从在线表移除，并在 KickTtlMs 内拒绝其心跳。</summary>
    private void HandleKick(int lid)
    {
        string snum = (Request.QueryString["kick"] ?? "").Trim();
        if (snum.Length == 0)
        {
            WriteJson("{\"ok\":false,\"code\":\"bad\"}");
            return;
        }
        long now = NowMs();
        Application.Lock();
        try
        {
            Dictionary<string, PresenceEntry> store = GetStore(lid, false);
            if (store != null) store.Remove(snum);

            string key = "vo_kick_" + lid;
            Dictionary<string, long> kicks = Application[key] as Dictionary<string, long>;
            if (kicks == null)
            {
                kicks = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
                Application[key] = kicks;
            }
            PurgeKicks(kicks, now);
            kicks[snum] = now + KickTtlMs;
        }
        finally
        {
            Application.UnLock();
        }
        WriteJson("{\"ok\":true,\"kicked\":" + JsonString(snum) + ",\"until\":" + KickTtlMs / 1000 + "}");
    }

    private bool IsKicked(int lid, string snum)
    {
        Application.Lock();
        try
        {
            Dictionary<string, long> kicks = Application["vo_kick_" + lid] as Dictionary<string, long>;
            if (kicks == null) return false;
            PurgeKicks(kicks, NowMs());
            return kicks.ContainsKey(snum);
        }
        finally
        {
            Application.UnLock();
        }
    }

    private static void PurgeKicks(Dictionary<string, long> kicks, long now)
    {
        if (kicks == null) return;
        List<string> dead = new List<string>();
        foreach (KeyValuePair<string, long> kv in kicks)
        {
            if (kv.Value <= now) dead.Add(kv.Key);
        }
        foreach (string k in dead) kicks.Remove(k);
    }

    /* ------------------------------------------------------------ 在线表存储 */

    private Dictionary<string, PresenceEntry> GetStore(int lid, bool create)
    {
        string key = "vo_presence_" + lid;
        Dictionary<string, PresenceEntry> store = Application[key] as Dictionary<string, PresenceEntry>;
        if (store == null && create)
        {
            store = new Dictionary<string, PresenceEntry>(StringComparer.OrdinalIgnoreCase);
            Application[key] = store;
        }
        return store;
    }

    private static void PurgeExpired(Dictionary<string, PresenceEntry> store, long now)
    {
        List<string> dead = new List<string>();
        foreach (KeyValuePair<string, PresenceEntry> kv in store)
        {
            if (now - kv.Value.LastSeen > TtlMs) dead.Add(kv.Key);
        }
        foreach (string k in dead) store.Remove(k);
    }

    private static void EvictOldest(Dictionary<string, PresenceEntry> store)
    {        string oldestKey = null;
        long oldest = long.MaxValue;
        foreach (KeyValuePair<string, PresenceEntry> kv in store)
        {
            if (kv.Value.LastSeen < oldest)
            {
                oldest = kv.Value.LastSeen;
                oldestKey = kv.Key;
            }
        }
        if (oldestKey != null) store.Remove(oldestKey);
    }

    /* ------------------------------------------------------- 诊断统计（D4） */

    /// <summary>
    /// 教师诊断接口：presence.aspx?lid=活动&amp;stats=1，返回当前在线人数和版本缓存命中情况，
    /// 用于验证心跳降频与缓存减少读盘的效果。
    /// </summary>
    private void HandleStats(int lid)
    {
        int online = 0;
        long now = NowMs();
        Application.Lock();
        try
        {
            Dictionary<string, PresenceEntry> store = GetStore(lid, false);
            if (store != null)
            {
                PurgeExpired(store, now);
                online = store.Count;
            }
        }
        finally
        {
            Application.UnLock();
        }
        string cache = LearnSite.Common.CoopVersionCache.StatsJson();
        WriteJson("{\"ok\":true,\"lid\":" + lid + ",\"online\":" + online
            + ",\"ttlMs\":" + TtlMs + ",\"cache\":" + cache + "}");
    }

    /* ------------------------------------------------------------ 版本与路径 */

    /// <summary>版本 meta：经 CoopVersionCache 缓存 2 秒，避免每次心跳都读盘（写 meta 时会失效）。</summary>
    private static VersionMeta ReadMeta(string metaPath)
    {
        VersionMeta m = new VersionMeta();
        try
        {
            LearnSite.Common.CoopVersionCache.Snapshot s = LearnSite.Common.CoopVersionCache.Get(metaPath);
            m.N = s.N;
            m.Size = s.Size;
            m.LastSnum = s.LastSnum;
            m.LastSname = s.LastSname;
            m.Time = s.Time;
        }
        catch
        {
        }
        return m;
    }

    private static string FindGroupDir(string root, int cid, int lxid, int gid)
    {
        if (!Directory.Exists(root)) return "";
        foreach (string y in Directory.GetDirectories(root))
        {
            if (Path.GetFileName(y).StartsWith("_")) continue;
            foreach (string g in Directory.GetDirectories(y))
            {
                foreach (string c in Directory.GetDirectories(g))
                {
                    string dir = Path.Combine(c, cid.ToString(), lxid.ToString());
                    if (!Directory.Exists(dir)) continue;
                    if (File.Exists(Path.Combine(dir, "_g" + gid + ".meta.json"))) return dir;
                    if (Directory.GetFiles(dir, "_g" + gid + ".*").Length > 0) return dir;
                }
            }
        }
        return "";
    }

    /* ------------------------------------------------------------ JSON 工具 */

    private static string PosJson(PresenceEntry e)
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("{\"type\":").Append(JsonString(e.PosType));
        sb.Append(",\"label\":").Append(JsonString(e.PosLabel));
        sb.Append(",\"sheet\":").Append(JsonString(e.PosSheet));
        sb.Append(",\"r\":").Append(e.R);
        sb.Append(",\"c\":").Append(e.C);
        sb.Append(",\"r2\":").Append(e.R2);
        sb.Append(",\"c2\":").Append(e.C2);
        sb.Append(",\"para\":").Append(e.Para);
        sb.Append(",\"slide\":").Append(e.Slide);
        sb.Append("}");
        return sb.ToString();
    }

    private static string VersionJson(VersionMeta m)
    {
        if (m == null) m = new VersionMeta();
        return "{\"n\":" + m.N
            + ",\"lastSnum\":" + JsonString(m.LastSnum)
            + ",\"lastSname\":" + JsonString(m.LastSname)
            + ",\"time\":" + JsonString(m.Time)
            + ",\"size\":" + m.Size + "}";
    }

    private static string JsonString(string value)
    {
        return "\"" + HttpUtility.JavaScriptStringEncode(value == null ? "" : value) + "\"";
    }

    private void WriteJson(string json)
    {
        Response.Write(json);
    }

    private string ReadBody()
    {
        try
        {
            if (Request.ContentLength <= 0 || Request.ContentLength > 8192) return "";
            Stream input = Request.InputStream;
            try { input.Position = 0; }
            catch { }
            using (StreamReader reader = new StreamReader(input, Encoding.UTF8))
            {
                return reader.ReadToEnd();
            }
        }
        catch
        {
            return "";
        }
    }

    private static bool IsCoop(string mexample)
    {
        if (string.IsNullOrEmpty(mexample)) return false;
        string v = QueryValue(mexample, "coop").Trim().ToLowerInvariant();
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

    private static string Str(JToken token)
    {
        if (token == null) return "";
        return token.Type == JTokenType.String ? (string)token : token.ToString();
    }

    private static bool Bool(JToken token)
    {
        if (token == null) return false;
        try
        {
            bool b;
            if (bool.TryParse(token.ToString(), out b)) return b;
            return Int(token) != 0;
        }
        catch
        {
            return false;
        }
    }

    private static int Int(JToken token)
    {
        if (token == null) return 0;
        try
        {
            int v;
            if (int.TryParse(token.ToString(), out v)) return v;
            return 0;
        }
        catch
        {
            return 0;
        }
    }

    private static int ClampInt(int value, int min, int max)
    {
        if (value < min) return min;
        if (value > max) return max;
        return value;
    }

    private static string Truncate(string value, int max)
    {
        value = value == null ? "" : value;
        return value.Length <= max ? value : value.Substring(0, max);
    }

    private static int ParseInt(string value)
    {
        int result;
        if (!string.IsNullOrEmpty(value) && int.TryParse(value.Trim(), out result) && result > 0) return result;
        return 0;
    }

    private static long NowMs()
    {
        return (long)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalMilliseconds;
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
}
