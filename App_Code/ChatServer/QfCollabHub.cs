using System;
using System.Collections.Generic;
using System.Threading;
using Newtonsoft.Json.Linq;

namespace LearnSite.ChatServer
{
    public class QfCollabSession
    {
        public string Token;
        public string RoomKey;
        public int Qid;
        public int Grade;
        public int ClassNum;
        public int Group;
        public int Sid;
        public string Snum;
        public string Sname;
        public DateTime Expires;
        public bool Readonly;
        public string ReadonlyMsg;
    }

    public class QfFieldLock
    {
        public string Snum;
        public string Sname;
        public DateTime At;
    }

    public class QfFieldOwner
    {
        public string Snum;
        public string Sname;
        public DateTime At;
    }

    public class QfWsClient
    {
        public string ClientId;
        public string Snum;
        public string Sname;
    }

    public class QfRoom
    {
        public object SyncRoot = new object();
        public string RoomKey;
        public int Qid;
        public int Grade;
        public int ClassNum;
        public int Group;
        public Dictionary<string, string> Fields = new Dictionary<string, string>();
        public Dictionary<string, QfFieldOwner> Owners = new Dictionary<string, QfFieldOwner>();
        public Dictionary<string, QfFieldLock> Locks = new Dictionary<string, QfFieldLock>();
        public bool AllowOtherEdit = false;
        public Dictionary<string, QfWsClient> Clients = new Dictionary<string, QfWsClient>();
        public int Version;
        public bool Submitted;
        public string SubmittedBySnum = "";
        public string SubmittedByName = "";
        public string SubmittedAt = "";
        public bool Readonly;
        public string ReadonlyMsg = "";
        public bool DirtyFields;
        public int LastSid;
        public string LastSnum = "";
        public string LastSname = "";
        public Timer PersistTimer;
    }

    /// <summary>
    /// 数据收集网页「小组协作」房间服务（与 HTTP qfc.ashx 共享单例）：
    ///   · 按 收集表 + 年级 + 班级 + 小组 隔离；
    ///   · 字段级占用锁（15 秒无续锁自动释放，失焦/断线释放）；
    ///   · 字段值实时同步，共享草稿落库 QfGroupDraft；
    ///   · 共享提交与批阅只读状态广播。
    /// 消息格式：{"scope":"qf","action":"qf_join|qf_lock|qf_unlock|qf_edit|qf_leave",...}
    /// </summary>
    public class QfCollabHub : IQfCollabHandler
    {
        public static readonly QfCollabHub Instance = new QfCollabHub();
        public Action<string, string, string> BroadcastSink { get; set; }

        private const int LockTimeoutMs = 15000;
        private const int MaxFieldValueChars = 20000;
        private const int MaxFields = 800;

        private readonly object _sync = new object();
        private readonly Dictionary<string, QfRoom> _rooms = new Dictionary<string, QfRoom>();
        private readonly Dictionary<string, QfCollabSession> _sessions = new Dictionary<string, QfCollabSession>();
        private readonly Dictionary<string, QfCollabSession> _wsClients = new Dictionary<string, QfCollabSession>();

        private QfCollabHub() { }

        public void ClearAll()
        {
            lock (_sync)
            {
                foreach (var r in _rooms.Values)
                {
                    try { if (r.PersistTimer != null) r.PersistTimer.Dispose(); } catch { }
                }
                _rooms.Clear();
                _sessions.Clear();
                _wsClients.Clear();
            }
        }

        /// <summary>收集表数据被清空/删除时，释放该收集表的所有内存房间与会话</summary>
        public void ClearRoomsByQid(int qid)
        {
            List<QfRoom> removed = new List<QfRoom>();
            lock (_sync)
            {
                List<string> roomKeys = new List<string>();
                foreach (var kv in _rooms)
                {
                    if (kv.Value != null && kv.Value.Qid == qid) roomKeys.Add(kv.Key);
                }
                for (int i = 0; i < roomKeys.Count; i++)
                {
                    removed.Add(_rooms[roomKeys[i]]);
                    _rooms.Remove(roomKeys[i]);
                }
                List<string> sessionTokens = new List<string>();
                List<string> clientIds = new List<string>();
                foreach (var kv in _sessions)
                {
                    if (kv.Value != null && kv.Value.Qid == qid) sessionTokens.Add(kv.Key);
                }
                for (int i = 0; i < sessionTokens.Count; i++) _sessions.Remove(sessionTokens[i]);
                foreach (var kv in _wsClients)
                {
                    if (kv.Value != null && kv.Value.Qid == qid) clientIds.Add(kv.Key);
                }
                for (int i = 0; i < clientIds.Count; i++) _wsClients.Remove(clientIds[i]);
            }
            for (int i = 0; i < removed.Count; i++)
            {
                try { if (removed[i].PersistTimer != null) removed[i].PersistTimer.Dispose(); } catch { }
            }
        }

        public QfCollabSession CreateSession(int qid, int grade, int classNum, int group, int sid, string snum, string sname, bool readonlyFlag, string readonlyMsg)
        {
            QfCollabSession s = new QfCollabSession();
            s.Token = Guid.NewGuid().ToString("N");
            s.Qid = qid;
            s.Grade = grade;
            s.ClassNum = classNum;
            s.Group = group;
            s.RoomKey = LearnSite.Common.QfCollabStore.RoomKey(qid, grade, classNum, group);
            s.Sid = sid;
            s.Snum = snum ?? "";
            s.Sname = sname ?? "";
            s.Expires = DateTime.UtcNow.AddHours(8);
            s.Readonly = readonlyFlag;
            s.ReadonlyMsg = readonlyMsg ?? "";
            lock (_sync) { _sessions[s.Token] = s; }
            return s;
        }

        /// <summary>HTTP collabjoin 用：签发令牌并返回当前快照（创建/加载房间）</summary>
        public JObject CollabJoinState(int qid, int grade, int classNum, int group, int sid, string snum, string sname, bool readonlyFlag, string readonlyMsg, bool allowOtherEdit, out string token)
        {
            QfCollabSession s = CreateSession(qid, grade, classNum, group, sid, snum, sname, readonlyFlag, readonlyMsg);
            token = s.Token;
            QfRoom room = GetOrLoadRoom(s);
            lock (room.SyncRoot)
            {
                room.Readonly = s.Readonly;
                room.ReadonlyMsg = s.ReadonlyMsg;
                room.AllowOtherEdit = allowOtherEdit;
                if (room.Readonly) room.Locks.Clear();
                CleanupExpiredLocks(room);
                return BuildState(room);
            }
        }

        public JObject GetSnapshot(int qid, int grade, int classNum, int group)
        {
            string key = LearnSite.Common.QfCollabStore.RoomKey(qid, grade, classNum, group);
            QfRoom room;
            lock (_sync) { _rooms.TryGetValue(key, out room); }
            if (room == null)
            {
                room = BuildRoomFromStore(qid, grade, classNum, group, key);
                lock (_sync)
                {
                    QfRoom existing;
                    if (_rooms.TryGetValue(key, out existing)) room = existing;
                    else _rooms[key] = room;
                }
            }
            lock (room.SyncRoot)
            {
                CleanupExpiredLocks(room);
                return BuildState(room);
            }
        }

        private QfRoom GetOrLoadRoom(QfCollabSession s)
        {
            QfRoom room;
            lock (_sync) { _rooms.TryGetValue(s.RoomKey, out room); }
            if (room != null) return room;
            room = BuildRoomFromStore(s.Qid, s.Grade, s.ClassNum, s.Group, s.RoomKey);
            lock (_sync)
            {
                QfRoom existing;
                if (_rooms.TryGetValue(s.RoomKey, out existing)) return existing;
                _rooms[s.RoomKey] = room;
            }
            return room;
        }

        private QfRoom BuildRoomFromStore(int qid, int grade, int classNum, int group, string roomKey)
        {
            QfRoom room = new QfRoom();
            room.RoomKey = roomKey;
            room.Qid = qid; room.Grade = grade; room.ClassNum = classNum; room.Group = group;
            LearnSite.Common.QfDraftInfo info = LearnSite.Common.QfCollabStore.LoadDraft(qid, grade, classNum, group);
            room.Version = info.Version;
            room.Submitted = info.Submitted;
            room.SubmittedBySnum = info.LastSnum ?? "";
            room.SubmittedByName = info.LastSname ?? "";
            if (info.SubmittedAt.HasValue) room.SubmittedAt = info.SubmittedAt.Value.ToString("yyyy-MM-dd HH:mm:ss");
            room.LastSid = info.LastSid;
            room.LastSnum = info.LastSnum ?? "";
            room.LastSname = info.LastSname ?? "";
            try
            {
                if (!string.IsNullOrEmpty(info.FieldsJson))
                {
                    JObject f = JObject.Parse(info.FieldsJson);
                    foreach (JProperty p in f.Properties())
                    {
                        if (p.Value == null || p.Value.Type == JTokenType.Null) continue;
                        room.Fields[p.Name] = p.Value.ToString();
                    }
                }
                if (!string.IsNullOrEmpty(info.OwnersJson))
                {
                    JObject o = JObject.Parse(info.OwnersJson);
                    foreach (JProperty p in o.Properties())
                    {
                        JObject ov = p.Value as JObject;
                        if (ov == null) continue;
                        string snum = ov.Value<string>("snum") ?? "";
                        string sname = ov.Value<string>("sname") ?? "";
                        if (snum.Length == 0) continue;
                        room.Owners[p.Name] = new QfFieldOwner { Snum = snum, Sname = sname, At = DateTime.UtcNow };
                    }
                }
            }
            catch { }
            room.PersistTimer = new Timer(PersistTimerCallback, room, 500, 900);
            return room;
        }

        private void PersistTimerCallback(object state)
        {
            QfRoom room = state as QfRoom;
            if (room == null) return;
            string json = null;
            lock (room.SyncRoot)
            {
                if (!room.DirtyFields) return;
                json = BuildFieldsJson(room);
                room.DirtyFields = false;
            }
            if (json != null) PersistFields(room, json);
        }

        private void PersistFields(QfRoom room, string json)
        {
            try
            {
                int sid; string snum; string sname; string ownersJson;
                lock (room.SyncRoot)
                {
                    sid = room.LastSid;
                    snum = room.LastSnum;
                    sname = room.LastSname;
                    ownersJson = BuildOwnersJson(room);
                }
                LearnSite.Common.QfCollabStore.SaveFields(room.Qid, room.Grade, room.ClassNum, room.Group, json, ownersJson, sid, snum, sname);
            }
            catch { }
        }

        public QfWsReply HandleWsMessage(string clientId, string raw)
        {
            JObject obj;
            try { obj = JObject.Parse(raw); }
            catch { return null; }
            string scope = obj.Value<string>("scope") ?? "";
            if (scope != "qf") return null; // 不是数据收集协作消息，交给 Markdown 处理器

            string action = (obj.Value<string>("action") ?? "").Trim().ToLowerInvariant();
            QfWsReply reply = new QfWsReply();

            if (action == "qf_join")
            {
                string token = obj.Value<string>("token") ?? "";
                QfCollabSession s;
                lock (_sync) { _sessions.TryGetValue(token, out s); }
                if (s == null || s.Expires < DateTime.UtcNow)
                {
                    reply.Direct.Add(MakeError("session_expired", "协作会话已过期，请刷新页面重试"));
                    return reply;
                }
                QfRoom room = GetOrLoadRoom(s);
                reply.RoomKey = room.RoomKey;
                lock (_sync) { _wsClients[clientId] = s; }
                string stateJson;
                string membersJson;
                lock (room.SyncRoot)
                {
                    room.Readonly = s.Readonly;
                    room.ReadonlyMsg = s.ReadonlyMsg;
                    if (room.Readonly) room.Locks.Clear();
                    room.Clients[clientId] = new QfWsClient { ClientId = clientId, Snum = s.Snum, Sname = s.Sname };
                    CleanupExpiredLocks(room);
                    stateJson = BuildState(room).ToString(Newtonsoft.Json.Formatting.None);
                    membersJson = BuildMembersMessage(room).ToString(Newtonsoft.Json.Formatting.None);
                }
                reply.Direct.Add(stateJson);
                Broadcast(room.RoomKey, clientId, membersJson);
                return reply;
            }

            QfCollabSession ws;
            lock (_sync) { _wsClients.TryGetValue(clientId, out ws); }
            if (ws == null) { reply.Direct.Add(MakeError("not_joined", "尚未加入协作房间")); return reply; }
            QfRoom r;
            lock (_sync) { _rooms.TryGetValue(ws.RoomKey, out r); }
            if (r == null) { reply.Direct.Add(MakeError("no_room", "协作房间不存在")); return reply; }
            reply.RoomKey = r.RoomKey;

            if (action == "qf_leave")
            {
                LeaveClient(clientId, ws);
                reply.RoomKey = "";
                return reply;
            }

            if (action == "qf_claim")
            {
                string field = obj.Value<string>("field") ?? "";
                if (field.Length == 0) return reply;
                if (field.Length > 120) field = field.Substring(0, 120);
                string direct = null;
                string msg = null;
                lock (r.SyncRoot)
                {
                    if (r.Readonly)
                    {
                        direct = BuildError("readonly", r.ReadonlyMsg.Length > 0 ? r.ReadonlyMsg : "当前已锁定，无法编辑").ToString(Newtonsoft.Json.Formatting.None);
                    }
                    else
                    {
                        QfFieldOwner curOwner;
                        if (!r.Owners.TryGetValue(field, out curOwner) || curOwner == null || string.IsNullOrEmpty(curOwner.Snum))
                        {
                            // 动态新增字段首次登记：记录创建者，后续按「允许他人编辑」决定是否允许其他组员修改/删除
                            curOwner = new QfFieldOwner { Snum = ws.Snum ?? "", Sname = ws.Sname ?? "", At = DateTime.UtcNow };
                            r.Owners[field] = curOwner;
                            r.DirtyFields = true;
                            r.LastSid = ws.Sid;
                            r.LastSnum = ws.Snum;
                            r.LastSname = ws.Sname;
                            msg = BuildOwnerMessage(field, curOwner).ToString(Newtonsoft.Json.Formatting.None);
                        }
                        else if (!string.Equals(curOwner.Snum, ws.Snum, StringComparison.OrdinalIgnoreCase))
                        {
                            // 已有其他创建者：直接回传归属信息，让本端按规则锁定
                            direct = BuildOwnerMessage(field, curOwner).ToString(Newtonsoft.Json.Formatting.None);
                        }
                    }
                }
                if (direct != null) reply.Direct.Add(direct);
                else if (msg != null) Broadcast(r.RoomKey, clientId, msg);
                return reply;
            }

            if (action == "qf_lock")
            {
                string field = obj.Value<string>("field") ?? "";
                if (field.Length == 0) return reply;
                string denied = null;
                string msg = null;
                lock (r.SyncRoot)
                {
                    CleanupExpiredLocks(r);
                    QfFieldLock cur;
                    QfFieldOwner fieldOwner;
                    if (r.Owners.TryGetValue(field, out fieldOwner) && IsOwnedByOther(r, fieldOwner, ws.Snum))
                    {
                        denied = BuildOwnerDenied(field, fieldOwner, r).ToString(Newtonsoft.Json.Formatting.None);
                    }
                    else if (r.Locks.TryGetValue(field, out cur) && cur != null && !string.Equals(cur.Snum, ws.Snum, StringComparison.OrdinalIgnoreCase))
                    {
                        denied = BuildLockDenied(field, cur, r).ToString(Newtonsoft.Json.Formatting.None);
                    }
                    else
                    {
                        if (r.Readonly)
                        {
                            // 已批阅/停止收集时不再授予新锁
                            denied = BuildError("readonly", r.ReadonlyMsg.Length > 0 ? r.ReadonlyMsg : "当前已锁定，无法编辑").ToString(Newtonsoft.Json.Formatting.None);
                        }
                        else
                        {
                            r.Locks[field] = new QfFieldLock { Snum = ws.Snum, Sname = ws.Sname, At = DateTime.UtcNow };
                            msg = BuildLockMessage(field, ws.Snum, ws.Sname).ToString(Newtonsoft.Json.Formatting.None);
                        }
                    }
                }
                if (denied != null) reply.Direct.Add(denied);
                else if (msg != null) Broadcast(r.RoomKey, clientId, msg);
                return reply;
            }

            if (action == "qf_unlock")
            {
                string field = obj.Value<string>("field") ?? "";
                string msg = null;
                lock (r.SyncRoot)
                {
                    QfFieldLock cur;
                    if (r.Locks.TryGetValue(field, out cur) && cur != null && string.Equals(cur.Snum, ws.Snum, StringComparison.OrdinalIgnoreCase))
                    {
                        r.Locks.Remove(field);
                        msg = BuildLockMessage(field, "", "").ToString(Newtonsoft.Json.Formatting.None);
                    }
                }
                if (msg != null) Broadcast(r.RoomKey, clientId, msg);
                return reply;
            }

            if (action == "qf_edit")
            {
                string field = obj.Value<string>("field") ?? "";
                string value = obj.Value<string>("value") ?? "";
                if (field.Length == 0) return reply;
                if (field.Length > 120) field = field.Substring(0, 120);
                if (value.Length > MaxFieldValueChars) value = value.Substring(0, MaxFieldValueChars);
                string denied = null;
                string msg = null;
                lock (r.SyncRoot)
                {
                    CleanupExpiredLocks(r);
                    if (r.Readonly)
                    {
                        denied = BuildError("readonly", r.ReadonlyMsg.Length > 0 ? r.ReadonlyMsg : "当前已锁定，无法编辑").ToString(Newtonsoft.Json.Formatting.None);
                    }
                    else
                    {
                        QfFieldLock cur;
                        QfFieldOwner fieldOwner;
                        if (r.Owners.TryGetValue(field, out fieldOwner) && IsOwnedByOther(r, fieldOwner, ws.Snum))
                        {
                            denied = BuildOwnerDenied(field, fieldOwner, r).ToString(Newtonsoft.Json.Formatting.None);
                        }
                        else if (r.Locks.TryGetValue(field, out cur) && cur != null && !string.Equals(cur.Snum, ws.Snum, StringComparison.OrdinalIgnoreCase))
                        {
                            denied = BuildLockDenied(field, cur, r).ToString(Newtonsoft.Json.Formatting.None);
                        }
                        else
                        {
                            if (!r.Fields.ContainsKey(field) && r.Fields.Count >= MaxFields)
                            {
                                denied = MakeError("too_many_fields", "表单字段过多");
                            }
                            else
                            {
                                r.Fields[field] = value;
                                r.Version++;
                                r.DirtyFields = true;
                                r.LastSid = ws.Sid;
                                r.LastSnum = ws.Snum;
                                r.LastSname = ws.Sname;
                                JObject m = new JObject();
                                m["scope"] = "qf";
                                m["action"] = "qf_change";
                                m["field"] = field;
                                m["value"] = value;
                                m["version"] = r.Version;
                                m["snum"] = ws.Snum;
                                m["sname"] = ws.Sname;
                                msg = m.ToString(Newtonsoft.Json.Formatting.None);
                            }
                        }
                    }
                }
                if (denied != null) reply.Direct.Add(denied);
                else if (msg != null) Broadcast(r.RoomKey, clientId, msg);
                return reply;
            }

            return reply;
        }

        public void OnClientDisconnect(string clientId)
        {
            QfCollabSession ws;
            lock (_sync) { _wsClients.TryGetValue(clientId, out ws); }
            if (ws != null) LeaveClient(clientId, ws);
        }

        private void LeaveClient(string clientId, QfCollabSession ws)
        {
            QfRoom room;
            lock (_sync)
            {
                _wsClients.Remove(clientId);
                _rooms.TryGetValue(ws.RoomKey, out room);
            }
            if (room == null) return;
            string membersMsg = null;
            string fieldsJson = null;
            List<string> unlockMsgs = new List<string>();
            lock (room.SyncRoot)
            {
                room.Clients.Remove(clientId);
                bool sameStillOnline = false;
                foreach (var c in room.Clients.Values)
                {
                    if (string.Equals(c.Snum, ws.Snum, StringComparison.OrdinalIgnoreCase)) { sameStillOnline = true; break; }
                }
                if (!sameStillOnline)
                {
                    List<string> released = new List<string>();
                    foreach (var kv in room.Locks)
                    {
                        if (kv.Value != null && string.Equals(kv.Value.Snum, ws.Snum, StringComparison.OrdinalIgnoreCase)) released.Add(kv.Key);
                    }
                    for (int i = 0; i < released.Count; i++)
                    {
                        room.Locks.Remove(released[i]);
                        unlockMsgs.Add(BuildLockMessage(released[i], "", "").ToString(Newtonsoft.Json.Formatting.None));
                    }
                }
                if (room.DirtyFields)
                {
                    fieldsJson = BuildFieldsJson(room);
                    room.DirtyFields = false;
                }
                membersMsg = BuildMembersMessage(room).ToString(Newtonsoft.Json.Formatting.None);
            }
            if (fieldsJson != null) PersistFields(room, fieldsJson);
            for (int i = 0; i < unlockMsgs.Count; i++) Broadcast(room.RoomKey, null, unlockMsgs[i]);
            if (membersMsg != null) Broadcast(room.RoomKey, null, membersMsg);
        }

        public void NotifySubmitted(int qid, int grade, int classNum, int group, string snum, string sname)
        {
            QfRoom room = FindRoom(qid, grade, classNum, group);
            if (room == null) return;
            string msg;
            lock (room.SyncRoot)
            {
                room.Submitted = true;
                room.SubmittedBySnum = snum ?? "";
                room.SubmittedByName = sname ?? "";
                room.SubmittedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                JObject m = new JObject();
                m["scope"] = "qf"; m["action"] = "qf_submitted";
                m["snum"] = room.SubmittedBySnum; m["sname"] = room.SubmittedByName; m["time"] = room.SubmittedAt;
                msg = m.ToString(Newtonsoft.Json.Formatting.None);
            }
            Broadcast(room.RoomKey, null, msg);
        }

        public void NotifyReadonly(int qid, int grade, int classNum, int group, bool readonlyFlag, string message)
        {
            QfRoom room = FindRoom(qid, grade, classNum, group);
            if (room == null) return;
            string msg;
            lock (room.SyncRoot)
            {
                room.Readonly = readonlyFlag;
                room.ReadonlyMsg = message ?? "";
                if (readonlyFlag) room.Locks.Clear();
                JObject m = new JObject();
                m["scope"] = "qf"; m["action"] = "qf_readonly";
                m["readonly"] = readonlyFlag; m["msg"] = room.ReadonlyMsg;
                msg = m.ToString(Newtonsoft.Json.Formatting.None);
            }
            Broadcast(room.RoomKey, null, msg);
        }

        private QfRoom FindRoom(int qid, int grade, int classNum, int group)
        {
            string key = LearnSite.Common.QfCollabStore.RoomKey(qid, grade, classNum, group);
            lock (_sync)
            {
                QfRoom r;
                _rooms.TryGetValue(key, out r);
                return r;
            }
        }

        private JObject BuildState(QfRoom room)
        {
            JObject o = new JObject();
            o["scope"] = "qf";
            o["action"] = "qf_state";
            o["room"] = room.RoomKey;
            o["qid"] = room.Qid;
            o["grade"] = room.Grade;
            o["class"] = room.ClassNum;
            o["group"] = room.Group;
            o["version"] = room.Version;
            JObject fields = new JObject();
            foreach (var kv in room.Fields) fields[kv.Key] = kv.Value;
            o["fields"] = fields;
            JObject locks = new JObject();
            foreach (var kv in room.Locks)
            {
                if (kv.Value == null) continue;
                JObject l = new JObject();
                l["snum"] = kv.Value.Snum; l["sname"] = kv.Value.Sname;
                locks[kv.Key] = l;
            }
            o["locks"] = locks;
            o["allowEdit"] = room.AllowOtherEdit;
            JObject owners = new JObject();
            foreach (var kv in room.Owners)
            {
                if (kv.Value == null || string.IsNullOrEmpty(kv.Value.Snum)) continue;
                JObject ow = new JObject();
                ow["snum"] = kv.Value.Snum; ow["sname"] = kv.Value.Sname;
                owners[kv.Key] = ow;
            }
            o["owners"] = owners;
            o["members"] = BuildMembersArray(room);
            o["submitted"] = room.Submitted;
            o["submittedBySnum"] = room.SubmittedBySnum;
            o["submittedByName"] = room.SubmittedByName;
            o["submittedAt"] = room.SubmittedAt;
            o["readonly"] = room.Readonly;
            o["readonlyMsg"] = room.ReadonlyMsg;
            return o;
        }

        private JArray BuildMembersArray(QfRoom room)
        {
            JArray arr = new JArray();
            Dictionary<string, QfWsClient> seen = new Dictionary<string, QfWsClient>(StringComparer.OrdinalIgnoreCase);
            foreach (var c in room.Clients.Values)
            {
                if (c == null || string.IsNullOrEmpty(c.Snum)) continue;
                if (seen.ContainsKey(c.Snum)) continue;
                seen[c.Snum] = c;
                JObject m = new JObject();
                m["snum"] = c.Snum; m["sname"] = c.Sname;
                arr.Add(m);
            }
            return arr;
        }

        private JObject BuildMembersMessage(QfRoom room)
        {
            JObject m = new JObject();
            m["scope"] = "qf"; m["action"] = "qf_members";
            m["members"] = BuildMembersArray(room);
            return m;
        }

        private JObject BuildLockMessage(string field, string snum, string sname)
        {
            JObject m = new JObject();
            m["scope"] = "qf"; m["action"] = "qf_lock_state";
            m["field"] = field;
            if (string.IsNullOrEmpty(snum)) m["owner"] = null;
            else
            {
                JObject owner = new JObject();
                owner["snum"] = snum; owner["sname"] = sname;
                m["owner"] = owner;
            }
            return m;
        }

        private JObject BuildLockDenied(string field, QfFieldLock owner, QfRoom room)
        {
            JObject m = new JObject();
            m["scope"] = "qf"; m["action"] = "qf_lock_denied";
            m["field"] = field;
            if (owner != null)
            {
                JObject o = new JObject();
                o["snum"] = owner.Snum; o["sname"] = owner.Sname;
                m["owner"] = o;
            }
            string curValue = "";
            if (room != null)
            {
                try { if (room.Fields.TryGetValue(field, out curValue) && curValue == null) curValue = ""; }
                catch { curValue = ""; }
            }
            m["value"] = curValue ?? "";
            return m;
        }

        private static bool IsOwnedByOther(QfRoom room, QfFieldOwner owner, string snum)
        {
            if (room == null || room.AllowOtherEdit) return false;
            if (owner == null || string.IsNullOrEmpty(owner.Snum)) return false;
            return !string.Equals(owner.Snum, snum ?? "", StringComparison.OrdinalIgnoreCase);
        }

        private JObject BuildOwnerMessage(string field, QfFieldOwner owner)
        {
            JObject m = new JObject();
            m["scope"] = "qf"; m["action"] = "qf_owner";
            m["field"] = field;
            if (owner == null || string.IsNullOrEmpty(owner.Snum)) m["owner"] = null;
            else
            {
                JObject o = new JObject();
                o["snum"] = owner.Snum; o["sname"] = owner.Sname;
                m["owner"] = o;
            }
            return m;
        }

        private JObject BuildOwnerDenied(string field, QfFieldOwner owner, QfRoom room)
        {
            JObject m = new JObject();
            m["scope"] = "qf"; m["action"] = "qf_owner_denied";
            m["field"] = field;
            if (owner != null)
            {
                JObject o = new JObject();
                o["snum"] = owner.Snum; o["sname"] = owner.Sname;
                m["owner"] = o;
            }
            string curValue = "";
            if (room != null)
            {
                try { if (room.Fields.TryGetValue(field, out curValue) && curValue == null) curValue = ""; }
                catch { curValue = ""; }
            }
            m["value"] = curValue ?? "";
            return m;
        }

        private void CleanupExpiredLocks(QfRoom room)
        {
            List<string> expired = null;
            DateTime now = DateTime.UtcNow;
            foreach (var kv in room.Locks)
            {
                if (kv.Value == null || (now - kv.Value.At).TotalMilliseconds > LockTimeoutMs)
                {
                    if (expired == null) expired = new List<string>();
                    expired.Add(kv.Key);
                }
            }
            if (expired != null)
            {
                for (int i = 0; i < expired.Count; i++) room.Locks.Remove(expired[i]);
            }
        }

        private string BuildFieldsJson(QfRoom room)
        {
            JObject o = new JObject();
            foreach (var kv in room.Fields) o[kv.Key] = kv.Value;
            return o.ToString(Newtonsoft.Json.Formatting.None);
        }

        private string BuildOwnersJson(QfRoom room)
        {
            JObject o = new JObject();
            foreach (var kv in room.Owners)
            {
                if (kv.Value == null || string.IsNullOrEmpty(kv.Value.Snum)) continue;
                JObject ow = new JObject();
                ow["snum"] = kv.Value.Snum; ow["sname"] = kv.Value.Sname;
                o[kv.Key] = ow;
            }
            return o.ToString(Newtonsoft.Json.Formatting.None);
        }

        private void Broadcast(string roomKey, string excludeClientId, string message)
        {
            if (string.IsNullOrEmpty(roomKey) || string.IsNullOrEmpty(message)) return;
            Action<string, string, string> sink = BroadcastSink;
            if (sink != null)
            {
                try { sink(roomKey, excludeClientId, message); } catch { }
            }
        }

        private static string MakeError(string code, string msg)
        {
            JObject o = new JObject();
            o["scope"] = "qf"; o["action"] = "qf_error";
            o["code"] = code; o["msg"] = msg;
            return o.ToString(Newtonsoft.Json.Formatting.None);
        }

        private static JObject BuildError(string code, string msg)
        {
            JObject o = new JObject();
            o["scope"] = "qf"; o["action"] = "qf_error";
            o["code"] = code; o["msg"] = msg;
            return o;
        }
    }
}
