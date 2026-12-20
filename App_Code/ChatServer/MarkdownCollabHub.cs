using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Threading;
using System.Web;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace LearnSite.ChatServer
{
    /// <summary>协作会话：由 HTTP join 校验 Cookie 与房间成员关系后签发</summary>
    public class MdSession
    {
        public string Token;
        public string RoomKey;
        public int Lid;
        public int Cid;
        public int Mid;
        public int Year;
        public int Grade;
        public int Sclass;
        public int Gid;
        public int Sid;
        public string Snum;
        public string Sname;
        public DateTime Expires;
    }

    public class MdMember
    {
        public int Sid;
        public string Snum;
        public string Sname;
        public bool Leader;
    }

    public class MdHistoryEntry
    {
        public int Rev;
        public List<MdOpPart> Op;
        public string Cid;
        public string Snum;
        public string Sname;
        public int BaseLength;
    }

    public class MdParticipant
    {
        public string Snum;
        public string Sname;
        public int Line;
        public int Ch;
        public bool HasCursor;
    }

    public class MdWsState
    {
        public string ClientId;
        public string RoomKey;
        public string Token;
        public string Snum;
        public string Sname;
    }

    public class MdRoom
    {
        public object SyncRoot = new object();
        public string RoomKey;
        public int Lid;
        public int Cid;
        public int Mid;
        public int Year;
        public int Grade;
        public int Sclass;
        public int Gid;
        public List<MdMember> Members = new List<MdMember>();
        public Dictionary<string, string> Roster = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        public string Doc = "";
        public string Title = "";
        public int Revision;
        public List<MdHistoryEntry> History = new List<MdHistoryEntry>();
        public Dictionary<string, MdHistoryEntry> AppliedCids = new Dictionary<string, MdHistoryEntry>();
        public Queue<string> AppliedCidOrder = new Queue<string>();

        public Dictionary<string, MdParticipant> WsClients = new Dictionary<string, MdParticipant>();
        public Dictionary<string, DateTime> HttpSeen = new Dictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);

        public bool Readonly;
        public DateTime ReadonlyCheckedAt = DateTime.MinValue;

        public string SaveLockSnum;
        public string SaveLockSname;
        public DateTime SaveLockAt;

        public string LastSnum = "";
        public string LastSname = "";
        public string LastTime = "";
        public string LastSaveSnum = "";
        public string LastSaveSname = "";
        public string LastSaveTime = "";

        public string DirPath;
        public string DocPath;
        public string MetaPath;

        public bool Dirty;
        public Timer PersistTimer;
    }

    public class MdApplyOutcome
    {
        public bool Ok;
        public string Code = "";
        public string Message = "";
        public MdHistoryEntry Entry;
        public List<MdHistoryEntry> OpsSinceBase;
    }

    public class MdSaveSnapshot
    {
        public string Doc;
        public string Title;
        public int Revision;
    }

    /// <summary>
    /// Markdown 小组协作服务：房间状态、OT 串行应用、令牌会话、光标/标题同步、
    /// 保存锁、只读判断与共享文档持久化。
    /// ChatServer 与 HTTP 处理器共享同一个 AppDomain 单例。
    /// </summary>
    public class MarkdownCollabHub : IMarkdownCollabHandler
    {
        public static readonly MarkdownCollabHub Instance = new MarkdownCollabHub();

        /// <summary>WS 推送通道：(roomKey, excludeClientId, message)，由 ChatServer 注册</summary>
        public Action<string, string, string> BroadcastSink { get; set; }

        private readonly object _roomsLock = new object();
        private readonly Dictionary<string, MdRoom> _rooms = new Dictionary<string, MdRoom>();
        private readonly object _sessionsLock = new object();
        private readonly Dictionary<string, MdSession> _sessions = new Dictionary<string, MdSession>();
        private readonly object _wsStatesLock = new object();
        private readonly Dictionary<string, MdWsState> _wsStates = new Dictionary<string, MdWsState>();

        private const int HistoryLimit = 300;
        private const int MaxCidEntries = 800;
        private static readonly TimeSpan SessionLife = TimeSpan.FromHours(8);
        private static readonly TimeSpan SaveLockTimeout = TimeSpan.FromSeconds(15);
        private static readonly TimeSpan PresenceTimeout = TimeSpan.FromSeconds(20);

        private MarkdownCollabHub()
        {
        }

        private static string PersistRoot
        {
            get
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                return Path.Combine(Path.Combine(baseDir, "markdown"), "coop");
            }
        }

        private static string NowStr()
        {
            return DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }

        private static string CleanTitle(string title)
        {
            if (title == null) return "";
            string t = title.Replace("\r", " ").Replace("\n", " ").Trim();
            if (t.Length > 200) t = t.Substring(0, 200);
            return t;
        }

        private static string BuildRoomKey(int lid, int grade, int sclass, int gid)
        {
            return "md-" + lid.ToString() + "-" + grade.ToString() + "-" + sclass.ToString() + "-g" + gid.ToString();
        }

        private static string ErrJson(string code, string message)
        {
            var o = new JObject();
            o["ok"] = false;
            o["code"] = code ?? "";
            o["message"] = message ?? "";
            return o.ToString(Formatting.None);
        }

        private static JObject BuildError(string code, string message)
        {
            var o = new JObject();
            o["t"] = "error";
            o["code"] = code ?? "";
            o["message"] = message ?? "";
            return o;
        }

        /* ------------------------------------------------------------------ 会话 */

        private MdSession FindSession(string token, string snum)
        {
            if (string.IsNullOrEmpty(token)) return null;
            MdSession session = null;
            lock (_sessionsLock)
            {
                _sessions.TryGetValue(token, out session);
            }
            if (session == null) return null;
            if (session.Expires < DateTime.UtcNow)
            {
                lock (_sessionsLock) { _sessions.Remove(token); }
                return null;
            }
            if (!string.IsNullOrEmpty(snum) &&
                !string.Equals((session.Snum ?? "").Trim(), snum.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }
            return session;
        }

        private MdSession CreateSession(MdRoom room, int sid, string snum, string sname)
        {
            DateTime now = DateTime.UtcNow;
            var session = new MdSession();
            session.Token = Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N").Substring(0, 12);
            session.RoomKey = room.RoomKey;
            session.Lid = room.Lid;
            session.Cid = room.Cid;
            session.Mid = room.Mid;
            session.Year = room.Year;
            session.Grade = room.Grade;
            session.Sclass = room.Sclass;
            session.Gid = room.Gid;
            session.Sid = sid;
            session.Snum = snum;
            session.Sname = sname;
            session.Expires = now.Add(SessionLife);
            lock (_sessionsLock)
            {
                _sessions[session.Token] = session;
                if (_sessions.Count > 4000) CleanupSessionsLocked(now);
            }
            return session;
        }

        private void CleanupSessionsLocked(DateTime now)
        {
            var expired = new List<string>();
            foreach (KeyValuePair<string, MdSession> kv in _sessions)
            {
                if (kv.Value == null || kv.Value.Expires < now) expired.Add(kv.Key);
            }
            for (int i = 0; i < expired.Count; i++) _sessions.Remove(expired[i]);
        }

        /* ------------------------------------------------------------------ 成员与房间 */

        private List<MdMember> LoadGroupMembers(int grade, int sclass, int gid)
        {
            var list = new List<MdMember>();
            DataTable dt = LearnSite.DBUtility.DbHelperSQL.Query(
                "select Sid,Snum,Sname,Sleader from Students where Sgrade=@Grade and Sclass=@Sclass and Sgroup=@Gid order by Sleader desc, Snum",
                new SqlParameter[]
                {
                    new SqlParameter("@Grade", grade),
                    new SqlParameter("@Sclass", sclass),
                    new SqlParameter("@Gid", gid)
                }).Tables[0];
            if (dt == null) return list;
            foreach (DataRow row in dt.Rows)
            {
                var m = new MdMember();
                m.Sid = row["Sid"] == DBNull.Value ? 0 : Convert.ToInt32(row["Sid"]);
                m.Snum = row["Snum"] == DBNull.Value ? "" : row["Snum"].ToString().Trim();
                m.Sname = row["Sname"] == DBNull.Value ? "" : row["Sname"].ToString();
                bool leader = false;
                if (dt.Columns.Contains("Sleader") && row["Sleader"] != DBNull.Value)
                {
                    string sv = row["Sleader"].ToString().Trim().ToLowerInvariant();
                    leader = sv == "1" || sv == "true";
                }
                m.Leader = leader;
                if (m.Snum.Length > 0) list.Add(m);
            }
            return list;
        }

        private static int ToInt(object value, int fallback)
        {
            if (value == null || value == DBNull.Value) return fallback;
            int n;
            if (int.TryParse(value.ToString().Trim(), out n)) return n;
            return fallback;
        }

        private MdRoom GetOrCreateRoom(int lid, int cid, int mid, int year, int grade, int sclass, int gid,
            List<MdMember> members, string defaultTitle)
        {
            string roomKey = BuildRoomKey(lid, grade, sclass, gid);
            bool created = false;
            MdRoom room;
            lock (_roomsLock)
            {
                if (!_rooms.TryGetValue(roomKey, out room))
                {
                    room = new MdRoom();
                    room.RoomKey = roomKey;
                    room.Lid = lid;
                    room.Cid = cid;
                    room.Mid = mid;
                    room.Year = year;
                    room.Grade = grade;
                    room.Sclass = sclass;
                    room.Gid = gid;
                    room.Members = members;
                    for (int i = 0; i < members.Count; i++) room.Roster[members[i].Snum] = members[i].Sname;
                    room.DirPath = Path.Combine(PersistRoot, year.ToString(), grade.ToString(), sclass.ToString(),
                        cid.ToString(), mid.ToString());
                    room.DocPath = Path.Combine(room.DirPath, "_g" + gid.ToString() + ".md");
                    room.MetaPath = Path.Combine(room.DirPath, "_g" + gid.ToString() + ".meta.json");
                    LoadRoomState(room, defaultTitle);
                    _rooms[roomKey] = room;
                    created = true;
                }
            }
            if (created) SchedulePersist(room);
            return room;
        }

        private void LoadRoomState(MdRoom room, string defaultTitle)
        {
            defaultTitle = CleanTitle(defaultTitle);
            room.Doc = "";
            room.Title = defaultTitle;
            room.Revision = 0;
            try
            {
                if (File.Exists(room.DocPath))
                {
                    room.Doc = File.ReadAllText(room.DocPath, Encoding.UTF8);
                    if (File.Exists(room.MetaPath))
                    {
                        JObject meta = JObject.Parse(File.ReadAllText(room.MetaPath, Encoding.UTF8));
                        room.Revision = Math.Max(0, ToInt((object)meta["revision"], 0));
                        string t = meta["title"] == null ? "" : meta["title"].ToString();
                        if (t.Length > 0 || meta["title"] != null) room.Title = CleanTitle(t);
                        room.LastSnum = meta["lastSnum"] == null ? "" : meta["lastSnum"].ToString();
                        room.LastSname = meta["lastSname"] == null ? "" : meta["lastSname"].ToString();
                        room.LastTime = meta["lastTime"] == null ? "" : meta["lastTime"].ToString();
                        room.LastSaveSnum = meta["lastSaveSnum"] == null ? "" : meta["lastSaveSnum"].ToString();
                        room.LastSaveSname = meta["lastSaveSname"] == null ? "" : meta["lastSaveSname"].ToString();
                        room.LastSaveTime = meta["lastSaveTime"] == null ? "" : meta["lastSaveTime"].ToString();
                    }
                    return;
                }
            }
            catch
            {
                // 文件损坏时回退到成员已有作品
            }

            // 共享文档尚未创建：用组内成员已有个人作品作为初始内容（首次小组保存会覆盖个人作品）
            for (int i = 0; i < room.Members.Count; i++)
            {
                MdMember m = room.Members[i];
                try
                {
                    DataTable dt = LearnSite.DBUtility.DbHelperSQL.Query(
                        "select top 1 Wcode,Wtitle from Works where Wmid=@Mid and Wnum=@Num",
                        new SqlParameter[]
                        {
                            new SqlParameter("@Mid", room.Mid),
                            new SqlParameter("@Num", m.Snum)
                        }).Tables[0];
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        string code = dt.Rows[0]["Wcode"] == DBNull.Value ? "" : dt.Rows[0]["Wcode"].ToString();
                        string title = dt.Rows[0]["Wtitle"] == DBNull.Value ? "" : dt.Rows[0]["Wtitle"].ToString();
                        if (!string.IsNullOrEmpty(code))
                        {
                            room.Doc = code;
                            if (!string.IsNullOrEmpty(title)) room.Title = CleanTitle(title);
                            break;
                        }
                    }
                }
                catch
                {
                }
            }

            // 组内还没有任何作品时：以老师提供的范例（半成品）作为共享文档初始内容
            if (string.IsNullOrEmpty(room.Doc))
            {
                string tpl = LearnSite.Common.MarkdownTemplate.GetTemplate(room.Mid);
                if (!string.IsNullOrEmpty(tpl)) room.Doc = tpl;
            }
        }

        /* ------------------------------------------------------------------ 持久化 */

        private void SchedulePersist(MdRoom room)
        {
            lock (room.SyncRoot)
            {
                room.Dirty = true;
                try
                {
                    if (room.PersistTimer == null)
                        room.PersistTimer = new Timer(PersistTimerCallback, room, 700, Timeout.Infinite);
                    else
                        room.PersistTimer.Change(700, Timeout.Infinite);
                }
                catch
                {
                }
            }
        }

        private void PersistTimerCallback(object state)
        {
            MdRoom room = state as MdRoom;
            if (room == null) return;
            lock (room.SyncRoot)
            {
                if (room.Dirty) PersistLocked(room);
            }
        }

        private void PersistLocked(MdRoom room)
        {
            try
            {
                if (!Directory.Exists(room.DirPath)) Directory.CreateDirectory(room.DirPath);
                byte[] docBytes = new UTF8Encoding(false).GetBytes(room.Doc ?? "");
                WriteFileAtomic(room.DocPath, docBytes);
                var meta = new JObject();
                meta["revision"] = room.Revision;
                meta["title"] = room.Title ?? "";
                meta["lastSnum"] = room.LastSnum ?? "";
                meta["lastSname"] = room.LastSname ?? "";
                meta["lastTime"] = room.LastTime ?? "";
                meta["lastSaveSnum"] = room.LastSaveSnum ?? "";
                meta["lastSaveSname"] = room.LastSaveSname ?? "";
                meta["lastSaveTime"] = room.LastSaveTime ?? "";
                WriteFileAtomic(room.MetaPath, new UTF8Encoding(false).GetBytes(meta.ToString(Formatting.None)));
                room.Dirty = false;
            }
            catch
            {
            }
        }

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
                try { if (File.Exists(temp)) File.Delete(temp); } catch { }
            }
        }

        /* ------------------------------------------------------------------ 只读与在线状态 */

        private bool IsRoomReadonlyLocked(MdRoom room, bool force)
        {
            if (!force && (DateTime.UtcNow - room.ReadonlyCheckedAt).TotalSeconds < 3) return room.Readonly;
            room.ReadonlyCheckedAt = DateTime.UtcNow;
            try
            {
                object obj = LearnSite.DBUtility.DbHelperSQL.GetSingle(
                    "select count(1) from Works where Wmid=@Mid and Wcheck=1 and Wnum in (select Snum from Students where Sgrade=@Grade and Sclass=@Sclass and Sgroup=@Gid)",
                    new SqlParameter[]
                    {
                        new SqlParameter("@Mid", room.Mid),
                        new SqlParameter("@Grade", room.Grade),
                        new SqlParameter("@Sclass", room.Sclass),
                        new SqlParameter("@Gid", room.Gid)
                    });
                room.Readonly = obj != null && obj != DBNull.Value && Convert.ToInt32(obj) > 0;
            }
            catch
            {
            }
            return room.Readonly;
        }

        public bool IsRoomReadonlyNow(MdRoom room)
        {
            lock (room.SyncRoot)
            {
                return IsRoomReadonlyLocked(room, true);
            }
        }

        private JArray BuildPresenceMembersLocked(MdRoom room)
        {
            DateTime now = DateTime.UtcNow;
            DateTime cutoff = now.Add(-PresenceTimeout);
            var online = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (KeyValuePair<string, MdParticipant> kv in room.WsClients)
            {
                MdParticipant p = kv.Value;
                if (p == null || string.IsNullOrEmpty(p.Snum)) continue;
                online[p.Snum] = string.IsNullOrEmpty(p.Sname) ? p.Snum : p.Sname;
            }
            var expired = new List<string>();
            foreach (KeyValuePair<string, DateTime> kv in room.HttpSeen)
            {
                if (kv.Value < cutoff)
                {
                    expired.Add(kv.Key);
                    continue;
                }
                if (!online.ContainsKey(kv.Key))
                {
                    string name = kv.Key;
                    string n2;
                    if (room.Roster.TryGetValue(kv.Key, out n2) && !string.IsNullOrEmpty(n2)) name = n2;
                    online[kv.Key] = name;
                }
            }
            for (int i = 0; i < expired.Count; i++) room.HttpSeen.Remove(expired[i]);

            var arr = new JArray();
            for (int i = 0; i < room.Members.Count; i++)
            {
                MdMember m = room.Members[i];
                if (!online.ContainsKey(m.Snum)) continue;
                var o = new JObject();
                o["snum"] = m.Snum;
                o["sname"] = string.IsNullOrEmpty(m.Sname) ? m.Snum : m.Sname;
                arr.Add(o);
                online.Remove(m.Snum);
            }
            foreach (KeyValuePair<string, string> kv in online)
            {
                var o = new JObject();
                o["snum"] = kv.Key;
                o["sname"] = kv.Value;
                arr.Add(o);
            }
            return arr;
        }

        private string BuildPresenceMessageLocked(MdRoom room)
        {
            var o = new JObject();
            o["t"] = "presence";
            o["members"] = BuildPresenceMembersLocked(room);
            return o.ToString(Formatting.None);
        }

        private void BroadcastPresence(MdRoom room, string excludeClientId)
        {
            string msg;
            lock (room.SyncRoot)
            {
                msg = BuildPresenceMessageLocked(room);
            }
            BroadcastRaw(room.RoomKey, excludeClientId, msg);
        }

        private void BroadcastRaw(string roomKey, string excludeClientId, string message)
        {
            Action<string, string, string> sink = BroadcastSink;
            if (sink == null || string.IsNullOrEmpty(roomKey) || string.IsNullOrEmpty(message)) return;
            try { sink(roomKey, excludeClientId, message); } catch { }
        }

        /* ------------------------------------------------------------------ HTTP 入口：join / poll */

        /// <summary>
        /// 学生进入协作：校验 Cookie 对应的学生与房间成员关系，返回初始快照与协作令牌
        /// </summary>
        public string Join(int lid, LearnSite.Model.Cook cook)
        {
            try
            {
                if (cook == null || cook.Sid <= 0 || string.IsNullOrEmpty(cook.Snum))
                    return ErrJson("auth", "请先登录学生账号");
                int sid = cook.Sid;
                string snum = cook.Snum.Trim();
                string sname = HttpUtility.UrlDecode(cook.Sname ?? "");

                LearnSite.Model.ListMenu lmodel = new LearnSite.BLL.ListMenu().GetModel(lid);
                if (lmodel == null || !lmodel.Lxid.HasValue)
                    return ErrJson("notfound", "活动不存在");
                int cid = Convert.ToInt32(lmodel.Lcid);
                int mid = lmodel.Lxid.Value;

                LearnSite.Model.Mission mission = new LearnSite.BLL.Mission().GetModel(mid);
                if (mission == null || mission.Mcategory != 33)
                    return ErrJson("notcoop", "该活动不是 Markdown 写作");
                if (!mission.Mgroup)
                    return ErrJson("notcoop", "该活动未开启小组协作");

                LearnSite.Model.Students stu = new LearnSite.BLL.Students().GetModel(sid);
                if (stu == null || string.IsNullOrEmpty(stu.Snum) ||
                    !string.Equals(stu.Snum.Trim(), snum, StringComparison.OrdinalIgnoreCase))
                    return ErrJson("auth", "学生信息校验失败，请重新登录");

                int gid = stu.Sgroup.HasValue ? stu.Sgroup.Value : 0;
                if (gid <= 0)
                    return ErrJson("nogroup", "本活动为小组协作，你还没有分组，请联系老师分组后再使用");

                int year = cook.Syear;
                if (year <= 0) year = stu.Syear.HasValue ? stu.Syear.Value : 0;
                int grade = cook.Sgrade;
                int sclass = cook.Sclass;

                List<MdMember> members = LoadGroupMembers(grade, sclass, gid);
                if (!ContainsMember(members, snum) && stu.Sgrade.HasValue && stu.Sclass.HasValue &&
                    (stu.Sgrade.Value != grade || stu.Sclass.Value != sclass))
                {
                    grade = stu.Sgrade.Value;
                    sclass = stu.Sclass.Value;
                    members = LoadGroupMembers(grade, sclass, gid);
                }
                if (!ContainsMember(members, snum))
                    return ErrJson("nogroup", "你不在当前活动的小组名单中，请联系老师确认分组");

                string defaultTitle = HttpUtility.HtmlDecode(mission.Mtitle ?? "");
                MdRoom room = GetOrCreateRoom(lid, cid, mid, year, grade, sclass, gid, members, defaultTitle);
                MdSession session = CreateSession(room, sid, snum, string.IsNullOrEmpty(sname) ? MemberName(members, snum) : sname);
                if (string.IsNullOrEmpty(session.Sname)) session.Sname = MemberName(members, snum);

                JObject res = new JObject();
                lock (room.SyncRoot)
                {
                    room.HttpSeen[snum] = DateTime.UtcNow;
                    for (int i = 0; i < members.Count; i++) room.Roster[members[i].Snum] = members[i].Sname;
                    res["ok"] = true;
                    res["token"] = session.Token;
                    res["room"] = room.RoomKey;
                    res["lid"] = lid;
                    res["cid"] = cid;
                    res["mid"] = mid;
                    res["revision"] = room.Revision;
                    res["content"] = room.Doc ?? "";
                    res["title"] = room.Title ?? "";
                    res["readonly"] = IsRoomReadonlyLocked(room, false);
                    res["members"] = BuildMembersJson(members);
                    res["online"] = BuildPresenceMembersLocked(room);
                    res["lastSave"] = BuildLastSaveJsonLocked(room);
                    res["serverTime"] = NowStr();
                }
                var self = new JObject();
                self["snum"] = session.Snum;
                self["sname"] = session.Sname;
                res["self"] = self;
                return res.ToString(Formatting.None);
            }
            catch (Exception ex)
            {
                return ErrJson("error", "进入协作失败：" + ex.Message);
            }
        }

        private static bool ContainsMember(List<MdMember> members, string snum)
        {
            for (int i = 0; i < members.Count; i++)
            {
                if (string.Equals(members[i].Snum, snum, StringComparison.OrdinalIgnoreCase)) return true;
            }
            return false;
        }

        private static string MemberName(List<MdMember> members, string snum)
        {
            for (int i = 0; i < members.Count; i++)
            {
                if (string.Equals(members[i].Snum, snum, StringComparison.OrdinalIgnoreCase)) return members[i].Sname;
            }
            return "";
        }

        private static JArray BuildMembersJson(List<MdMember> members)
        {
            var arr = new JArray();
            for (int i = 0; i < members.Count; i++)
            {
                var o = new JObject();
                o["snum"] = members[i].Snum;
                o["sname"] = members[i].Sname;
                o["leader"] = members[i].Leader;
                arr.Add(o);
            }
            return arr;
        }

        private static JToken BuildLastSaveJsonLocked(MdRoom room)
        {
            if (string.IsNullOrEmpty(room.LastSaveTime)) return JValue.CreateNull();
            var o = new JObject();
            o["snum"] = room.LastSaveSnum ?? "";
            o["sname"] = room.LastSaveSname ?? "";
            o["time"] = room.LastSaveTime ?? "";
            return o;
        }

        private static JToken BuildSaveLockJsonLocked(MdRoom room)
        {
            if (string.IsNullOrEmpty(room.SaveLockSnum)) return JValue.CreateNull();
            if ((DateTime.UtcNow - room.SaveLockAt) > SaveLockTimeout) return JValue.CreateNull();
            var o = new JObject();
            o["snum"] = room.SaveLockSnum ?? "";
            o["sname"] = room.SaveLockSname ?? "";
            return o;
        }

        private static JArray BuildOpsJson(List<MdHistoryEntry> entries)
        {
            var arr = new JArray();
            if (entries == null) return arr;
            for (int i = 0; i < entries.Count; i++)
            {
                MdHistoryEntry h = entries[i];
                var o = new JObject();
                o["rev"] = h.Rev;
                o["op"] = MarkdownOt.ToJson(h.Op);
                o["cid"] = h.Cid ?? "";
                o["snum"] = h.Snum ?? "";
                o["sname"] = h.Sname ?? "";
                arr.Add(o);
            }
            return arr;
        }

        /// <summary>HTTP 轮询：since 为客户端已同步版本，since &lt; 0 或历史不足时返回完整快照</summary>
        public string Poll(string token, string snum, int since)
        {
            MdSession session = FindSession(token, snum);
            if (session == null) return ErrJson("auth", "协作会话已过期，请刷新页面后重试");
            MdRoom room = GetRoomByKey(session.RoomKey);
            if (room == null) return ErrJson("auth", "协作房间不存在，请刷新页面后重试");

            JObject res = new JObject();
            res["ok"] = true;
            lock (room.SyncRoot)
            {
                room.HttpSeen[session.Snum] = DateTime.UtcNow;
                res["revision"] = room.Revision;
                res["title"] = room.Title ?? "";
                res["readonly"] = IsRoomReadonlyLocked(room, false);
                res["online"] = BuildPresenceMembersLocked(room);
                res["saveLock"] = BuildSaveLockJsonLocked(room);
                res["lastSave"] = BuildLastSaveJsonLocked(room);
                res["serverTime"] = NowStr();
                if (since < 0)
                {
                    res["snapshot"] = true;
                    res["content"] = room.Doc ?? "";
                }
                else if (since == room.Revision)
                {
                    res["ops"] = new JArray();
                }
                else
                {
                    List<MdHistoryEntry> ops = CollectOpsSinceLocked(room, since);
                    if (ops == null)
                    {
                        res["snapshot"] = true;
                        res["content"] = room.Doc ?? "";
                    }
                    else
                    {
                        res["ops"] = BuildOpsJson(ops);
                    }
                }
            }
            return res.ToString(Formatting.None);
        }

        /* ------------------------------------------------------------------ HTTP 入口：op / title */

        private MdRoom GetRoomByKey(string roomKey)
        {
            if (string.IsNullOrEmpty(roomKey)) return null;
            MdRoom room;
            lock (_roomsLock)
            {
                _rooms.TryGetValue(roomKey, out room);
            }
            return room;
        }

        public string ApplyOpHttp(string token, string snum, int baseRev, JArray opArray, string cid)
        {
            MdSession session = FindSession(token, snum);
            if (session == null) return ErrJson("auth", "协作会话已过期，请刷新页面后重试");
            MdRoom room = GetRoomByKey(session.RoomKey);
            if (room == null) return ErrJson("auth", "协作房间不存在，请刷新页面后重试");
            MdApplyOutcome outcome = ApplyOpCore(room, session, baseRev, opArray, cid);
            if (!outcome.Ok) return ErrJson(outcome.Code, outcome.Message);

            // 通过 HTTP 降级提交的操作同样实时推送给同房间的 WebSocket 成员
            var opMsg = new JObject();
            opMsg["t"] = "op";
            opMsg["rev"] = outcome.Entry.Rev;
            opMsg["op"] = MarkdownOt.ToJson(outcome.Entry.Op);
            opMsg["cid"] = outcome.Entry.Cid ?? "";
            opMsg["snum"] = outcome.Entry.Snum ?? "";
            opMsg["sname"] = outcome.Entry.Sname ?? "";
            BroadcastRaw(room.RoomKey, null, opMsg.ToString(Formatting.None));

            JObject res = new JObject();
            res["ok"] = true;
            res["rev"] = outcome.Entry.Rev;
            res["cid"] = outcome.Entry.Cid ?? "";
            if (outcome.OpsSinceBase == null)
            {
                res["resync"] = true;
            }
            else
            {
                res["ops"] = BuildOpsJson(outcome.OpsSinceBase);
            }
            return res.ToString(Formatting.None);
        }

        public string UpdateTitleHttp(string token, string snum, string title)
        {
            MdSession session = FindSession(token, snum);
            if (session == null) return ErrJson("auth", "协作会话已过期，请刷新页面后重试");
            MdRoom room = GetRoomByKey(session.RoomKey);
            if (room == null) return ErrJson("auth", "协作房间不存在，请刷新页面后重试");

            string clean = CleanTitle(title);
            bool changed = false;
            lock (room.SyncRoot)
            {
                if (IsRoomReadonlyLocked(room, false))
                    return ErrJson("readonly", "老师已评价本组作品，文档为只读状态");
                if (!string.Equals(room.Title, clean, StringComparison.Ordinal))
                {
                    room.Title = clean;
                    room.LastSnum = session.Snum;
                    room.LastSname = session.Sname;
                    room.LastTime = NowStr();
                    changed = true;
                }
            }
            if (changed)
            {
                SchedulePersist(room);
                var msg = new JObject();
                msg["t"] = "title";
                msg["title"] = clean;
                msg["snum"] = session.Snum;
                msg["sname"] = session.Sname;
                BroadcastRaw(room.RoomKey, null, msg.ToString(Formatting.None));
            }
            var res = new JObject();
            res["ok"] = true;
            res["title"] = clean;
            return res.ToString(Formatting.None);
        }

        /* ------------------------------------------------------------------ WebSocket 消息 */

        private MdWsState GetWsState(string clientId)
        {
            lock (_wsStatesLock)
            {
                MdWsState state;
                _wsStates.TryGetValue(clientId, out state);
                return state;
            }
        }

        private void RemoveWsState(string clientId)
        {
            lock (_wsStatesLock) { _wsStates.Remove(clientId); }
        }

        private bool BindWsState(string clientId, MdSession session, MdRoom room)
        {
            bool newly = false;
            MdWsState existing = GetWsState(clientId);
            if (existing == null || !string.Equals(existing.Token, session.Token, StringComparison.Ordinal))
            {
                if (existing != null)
                {
                    MdRoom oldRoom = GetRoomByKey(existing.RoomKey);
                    if (oldRoom != null)
                    {
                        lock (oldRoom.SyncRoot) { oldRoom.WsClients.Remove(clientId); }
                    }
                }
                var state = new MdWsState();
                state.ClientId = clientId;
                state.RoomKey = session.RoomKey;
                state.Token = session.Token;
                state.Snum = session.Snum;
                state.Sname = session.Sname;
                lock (_wsStatesLock) { _wsStates[clientId] = state; }
                lock (room.SyncRoot)
                {
                    var p = new MdParticipant();
                    p.Snum = session.Snum;
                    p.Sname = session.Sname;
                    room.WsClients[clientId] = p;
                    room.HttpSeen[session.Snum] = DateTime.UtcNow;
                }
                newly = true;
            }
            return newly;
        }

        /// <summary>ChatServer 收到以 { 开头的 JSON 消息时调用</summary>
        public MdWsReply HandleWsMessage(string clientId, string raw)
        {
            var reply = new MdWsReply();
            JObject msg;
            try
            {
                msg = JObject.Parse(raw);
            }
            catch
            {
                return reply;
            }

            string t = msg["t"] == null ? "" : msg["t"].ToString().Trim().ToLowerInvariant();
            if (t == "ping")
            {
                reply.Direct.Add("{\"t\":\"pong\"}");
                return reply;
            }

            string token = msg["token"] == null ? "" : msg["token"].ToString();
            MdSession session = FindSession(token, null);
            MdRoom room = session == null ? null : GetRoomByKey(session.RoomKey);
            if (session == null || room == null)
            {
                MdWsState old = GetWsState(clientId);
                if (old != null)
                {
                    reply.RoomKey = old.RoomKey;
                    RemoveWsState(clientId);
                    MdRoom oldRoom = GetRoomByKey(old.RoomKey);
                    if (oldRoom != null)
                    {
                        lock (oldRoom.SyncRoot) { oldRoom.WsClients.Remove(clientId); }
                    }
                }
                reply.Direct.Add(BuildError("auth", "协作会话已过期，请刷新页面后重试").ToString(Formatting.None));
                return reply;
            }

            bool newly = BindWsState(clientId, session, room);
            reply.RoomKey = session.RoomKey;

            if (t == "hello")
            {
                int since = -1;
                if (msg["since"] != null) int.TryParse(msg["since"].ToString(), out since);
                lock (room.SyncRoot)
                {
                    reply.Direct.Add(BuildPresenceMessageLocked(room));
                    if (since >= 0 && since != room.Revision)
                    {
                        List<MdHistoryEntry> ops = CollectOpsSinceLocked(room, since);
                        if (ops != null)
                        {
                            var syncOps = new JObject();
                            syncOps["t"] = "ops";
                            syncOps["ops"] = BuildOpsJson(ops);
                            syncOps["revision"] = room.Revision;
                            reply.Direct.Add(syncOps.ToString(Formatting.None));
                        }
                        else
                        {
                            var snap = new JObject();
                            snap["t"] = "snapshot";
                            snap["revision"] = room.Revision;
                            snap["content"] = room.Doc ?? "";
                            snap["title"] = room.Title ?? "";
                            snap["readonly"] = IsRoomReadonlyLocked(room, false);
                            snap["online"] = BuildPresenceMembersLocked(room);
                            snap["lastSave"] = BuildLastSaveJsonLocked(room);
                            reply.Direct.Add(snap.ToString(Formatting.None));
                        }
                    }
                }
                BroadcastPresence(room, clientId);
                return reply;
            }

            if (newly) BroadcastPresence(room, clientId);

            if (t == "op")
            {
                int baseRev = msg["baseRev"] == null ? 0 : ToInt((object)msg["baseRev"], 0);
                if (msg["baseRev"] != null)
                {
                    int parsed;
                    if (int.TryParse(msg["baseRev"].ToString(), out parsed)) baseRev = parsed;
                }
                JArray opArray = msg["op"] as JArray;
                string cid = msg["cid"] == null ? "" : msg["cid"].ToString();
                MdApplyOutcome outcome = ApplyOpCore(room, session, baseRev, opArray, cid);
                if (!outcome.Ok)
                {
                    reply.Direct.Add(BuildError(outcome.Code, outcome.Message).ToString(Formatting.None));
                    return reply;
                }
                var opMsg = new JObject();
                opMsg["t"] = "op";
                opMsg["rev"] = outcome.Entry.Rev;
                opMsg["op"] = MarkdownOt.ToJson(outcome.Entry.Op);
                opMsg["cid"] = outcome.Entry.Cid ?? "";
                opMsg["snum"] = outcome.Entry.Snum ?? "";
                opMsg["sname"] = outcome.Entry.Sname ?? "";
                string text = opMsg.ToString(Formatting.None);
                reply.Direct.Add(text);
                BroadcastRaw(room.RoomKey, clientId, text);
                return reply;
            }

            if (t == "title")
            {
                string clean = CleanTitle(msg["title"] == null ? "" : msg["title"].ToString());
                bool changed = false;
                lock (room.SyncRoot)
                {
                    if (IsRoomReadonlyLocked(room, false))
                    {
                        reply.Direct.Add(BuildError("readonly", "老师已评价本组作品，文档为只读状态").ToString(Formatting.None));
                        return reply;
                    }
                    if (!string.Equals(room.Title, clean, StringComparison.Ordinal))
                    {
                        room.Title = clean;
                        room.LastSnum = session.Snum;
                        room.LastSname = session.Sname;
                        room.LastTime = NowStr();
                        changed = true;
                    }
                }
                if (changed) SchedulePersist(room);
                var titleMsg = new JObject();
                titleMsg["t"] = "title";
                titleMsg["title"] = clean;
                titleMsg["snum"] = session.Snum;
                titleMsg["sname"] = session.Sname;
                string text = titleMsg.ToString(Formatting.None);
                var ack = (JObject)titleMsg.DeepClone();
                ack["self"] = true;
                reply.Direct.Add(ack.ToString(Formatting.None));
                if (changed) BroadcastRaw(room.RoomKey, clientId, text);
                return reply;
            }

            if (t == "cursor")
            {
                int line = 0;
                int ch = 0;
                if (msg["line"] != null) int.TryParse(msg["line"].ToString(), out line);
                if (msg["ch"] != null) int.TryParse(msg["ch"].ToString(), out ch);
                if (line < 0) line = 0;
                if (ch < 0) ch = 0;
                lock (room.SyncRoot)
                {
                    MdParticipant p;
                    if (room.WsClients.TryGetValue(clientId, out p))
                    {
                        p.Line = line;
                        p.Ch = ch;
                        p.HasCursor = true;
                    }
                }
                var cursorMsg = new JObject();
                cursorMsg["t"] = "cursor";
                cursorMsg["snum"] = session.Snum;
                cursorMsg["sname"] = session.Sname;
                cursorMsg["line"] = line;
                cursorMsg["ch"] = ch;
                BroadcastRaw(room.RoomKey, clientId, cursorMsg.ToString(Formatting.None));
                return reply;
            }

            return reply;
        }

        /// <summary>WS 客户端断开时清理在线状态并通知同房间</summary>
        public void OnClientDisconnect(string clientId)
        {
            if (string.IsNullOrEmpty(clientId)) return;
            MdWsState state = GetWsState(clientId);
            if (state == null) return;
            RemoveWsState(clientId);
            MdRoom room = GetRoomByKey(state.RoomKey);
            if (room == null) return;
            string presence;
            lock (room.SyncRoot)
            {
                room.WsClients.Remove(clientId);
                presence = BuildPresenceMessageLocked(room);
            }
            BroadcastRaw(room.RoomKey, null, presence);
        }

        /* ------------------------------------------------------------------ OT 应用核心 */

        private MdApplyOutcome ApplyOpCore(MdRoom room, MdSession session, int baseRev, JArray opArray, string cid)
        {
            var outcome = new MdApplyOutcome();
            if (baseRev < 0)
            {
                outcome.Code = "invalid";
                outcome.Message = "版本号不正确";
                return outcome;
            }
            string parseError;
            List<MdOpPart> parsed = MarkdownOt.Parse(opArray, out parseError);
            if (parsed == null)
            {
                outcome.Code = "invalid";
                outcome.Message = string.IsNullOrEmpty(parseError) ? "操作格式不正确" : parseError;
                return outcome;
            }
            cid = (cid ?? "").Trim();

            lock (room.SyncRoot)
            {
                if (IsRoomReadonlyLocked(room, false))
                {
                    outcome.Code = "readonly";
                    outcome.Message = "老师已评价本组作品，文档为只读状态";
                    return outcome;
                }

                if (cid.Length > 0)
                {
                    MdHistoryEntry dup;
                    if (room.AppliedCids.TryGetValue(cid, out dup))
                    {
                        outcome.Ok = true;
                        outcome.Entry = dup;
                        outcome.OpsSinceBase = CollectOpsSinceLocked(room, baseRev);
                        return outcome;
                    }
                }

                if (baseRev > room.Revision)
                {
                    outcome.Code = "resync";
                    outcome.Message = "协作文档版本已变化，正在重新同步";
                    return outcome;
                }

                int baseLength;
                if (!TryGetDocLengthAtRevLocked(room, baseRev, out baseLength))
                {
                    outcome.Code = "resync";
                    outcome.Message = "协作文档历史版本已过期，正在重新同步";
                    return outcome;
                }

                string normError;
                List<MdOpPart> op = MarkdownOt.Normalize(parsed, baseLength, out normError);
                if (op == null)
                {
                    outcome.Code = "invalid";
                    outcome.Message = string.IsNullOrEmpty(normError) ? "操作格式不正确" : normError;
                    return outcome;
                }

                for (int i = 0; i < room.History.Count; i++)
                {
                    MdHistoryEntry h = room.History[i];
                    if (h.Rev <= baseRev) continue;
                    op = MarkdownOt.Transform(op, h.Op)[0];
                }

                string newDoc;
                if (!MarkdownOt.TryApply(room.Doc, op, out newDoc))
                {
                    outcome.Code = "invalid";
                    outcome.Message = "操作无法应用到文档";
                    return outcome;
                }

                var entry = new MdHistoryEntry();
                entry.Rev = room.Revision + 1;
                entry.Op = op;
                entry.Cid = cid;
                entry.Snum = session.Snum;
                entry.Sname = session.Sname;
                entry.BaseLength = (room.Doc ?? "").Length;
                room.History.Add(entry);
                room.Doc = newDoc;
                room.Revision = entry.Rev;
                room.LastSnum = entry.Snum;
                room.LastSname = entry.Sname;
                room.LastTime = NowStr();

                if (cid.Length > 0)
                {
                    room.AppliedCids[cid] = entry;
                    room.AppliedCidOrder.Enqueue(cid);
                    while (room.AppliedCidOrder.Count > MaxCidEntries)
                    {
                        string oldCid = room.AppliedCidOrder.Dequeue();
                        room.AppliedCids.Remove(oldCid);
                    }
                }
                while (room.History.Count > HistoryLimit) room.History.RemoveAt(0);

                outcome.Ok = true;
                outcome.Entry = entry;
                outcome.OpsSinceBase = CollectOpsSinceLocked(room, baseRev);
            }

            SchedulePersist(room);
            return outcome;
        }

        private bool TryGetDocLengthAtRevLocked(MdRoom room, int rev, out int length)
        {
            length = 0;
            if (rev == room.Revision)
            {
                length = (room.Doc ?? "").Length;
                return true;
            }
            if (rev > room.Revision) return false;
            for (int i = 0; i < room.History.Count; i++)
            {
                MdHistoryEntry h = room.History[i];
                if (h.Rev == rev + 1)
                {
                    length = h.BaseLength;
                    return true;
                }
                if (h.Rev > rev + 1) break;
            }
            return false;
        }

        private List<MdHistoryEntry> CollectOpsSinceLocked(MdRoom room, int since)
        {
            if (since < 0) return null;
            if (since == room.Revision) return new List<MdHistoryEntry>();
            if (since > room.Revision) return null;
            int next = since + 1;
            var result = new List<MdHistoryEntry>();
            for (int i = 0; i < room.History.Count; i++)
            {
                MdHistoryEntry h = room.History[i];
                if (h.Rev < next) continue;
                if (h.Rev != next) return null;
                result.Add(h);
                next++;
            }
            if (next != room.Revision + 1) return null;
            return result;
        }

        /* ------------------------------------------------------------------ 保存锁与快照 */

        public bool TryGetSessionForSave(string token, string snum, out MdSession session, out MdRoom room)
        {
            session = FindSession(token, snum);
            room = session == null ? null : GetRoomByKey(session.RoomKey);
            return session != null && room != null;
        }

        public bool TryBeginSave(MdRoom room, string snum, string sname, out string message)
        {
            message = "";
            lock (room.SyncRoot)
            {
                DateTime now = DateTime.UtcNow;
                if (!string.IsNullOrEmpty(room.SaveLockSnum) && (now - room.SaveLockAt) < SaveLockTimeout)
                {
                    if (string.Equals(room.SaveLockSnum, snum, StringComparison.OrdinalIgnoreCase))
                        message = "正在保存中，请稍候再试";
                    else
                        message = "已有组员正在保存，请稍候再试";
                    return false;
                }
                room.SaveLockSnum = snum;
                room.SaveLockSname = sname;
                room.SaveLockAt = now;
                return true;
            }
        }

        public void EndSave(MdRoom room)
        {
            if (room == null) return;
            lock (room.SyncRoot)
            {
                room.SaveLockSnum = null;
                room.SaveLockSname = null;
                room.SaveLockAt = DateTime.MinValue;
            }
        }

        public MdSaveSnapshot SnapshotForSave(MdRoom room)
        {
            lock (room.SyncRoot)
            {
                var snap = new MdSaveSnapshot();
                snap.Doc = room.Doc ?? "";
                snap.Title = room.Title ?? "";
                snap.Revision = room.Revision;
                return snap;
            }
        }

        public void MarkSaved(MdRoom room, string snum, string sname, string time)
        {
            string savedTime = string.IsNullOrEmpty(time) ? NowStr() : time;
            lock (room.SyncRoot)
            {
                room.LastSaveSnum = snum ?? "";
                room.LastSaveSname = sname ?? "";
                room.LastSaveTime = savedTime;
                room.Dirty = true;
                PersistLocked(room);
            }
            var msg = new JObject();
            msg["t"] = "saved";
            msg["snum"] = snum ?? "";
            msg["sname"] = sname ?? "";
            msg["time"] = savedTime;
            BroadcastRaw(room.RoomKey, null, msg.ToString(Formatting.None));
        }
    }
}
