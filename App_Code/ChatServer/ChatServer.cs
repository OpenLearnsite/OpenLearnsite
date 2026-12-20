using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace LearnSite.ChatServer
{
    /// <summary>Markdown 协作 WS 处理器返回给 ChatServer 的投递结果</summary>
    public class MdWsReply
    {
        public string RoomKey;
        public List<string> Direct = new List<string>();
    }

    /// <summary>
    /// Markdown 协作处理器接口：由 App_Code 中的 MarkdownCollabHub 实现，
    /// ChatServer 独立编译（websocket/build.sh）时无此实现，则忽略 JSON 消息。
    /// </summary>
    public interface IMarkdownCollabHandler
    {
        MdWsReply HandleWsMessage(string clientId, string raw);
        void OnClientDisconnect(string clientId);
        Action<string, string, string> BroadcastSink { get; set; }
    }

    /// <summary>数据收集网页「小组协作」WS 处理器返回给 ChatServer 的投递结果</summary>
    public class QfWsReply
    {
        public string RoomKey;
        public List<string> Direct = new List<string>();
    }

    /// <summary>
    /// 数据收集网页「小组协作」处理器接口：由 App_Code 中的 QfCollabHub 实现。
    /// </summary>
    public interface IQfCollabHandler
    {
        QfWsReply HandleWsMessage(string clientId, string raw);
        void OnClientDisconnect(string clientId);
        Action<string, string, string> BroadcastSink { get; set; }
    }

    /// <summary>
    /// 小组聊天 WebSocket 服务器
    /// </summary>
    public class ChatServer
    {
        private TcpListener _listener;
        private volatile bool _running;
        private Thread _acceptThread;
        private ConcurrentDictionary<string, ClientInfo> _clients = new ConcurrentDictionary<string, ClientInfo>();
        private SensitiveFilter _filter;
        private ChatLogger _logger;
        private string _logDir;
        private IMarkdownCollabHandler _mdHandler;
        private IQfCollabHandler _qfHandler;

        public int Port { get; private set; }
        public bool IsRunning { get { return _running && _listener != null; } }
        public int ClientCount { get { return _clients.Count; } }
        public DateTime StartTime { get; private set; }
        public TimeSpan Uptime { get { return IsRunning ? DateTime.UtcNow - StartTime : TimeSpan.Zero; } }
        public int SensitiveWordCount { get { return _filter != null ? _filter.WordCount : 0; } }
        public string LogDir { get { return _logDir; } }

        public List<string> GetRecentEvents(int maxLines = 100)
        {
            return _logger.GetRecentEvents(maxLines);
        }

        public List<string> GetRecentMessages(int maxLines = 100)
        {
            return _logger.GetRecentMessages(maxLines);
        }

        /// <summary>
        /// 供外部（如 savechat.ashx）调用的消息日志记录，确保轮询模式消息也能写入日志文件
        /// </summary>
        public void LogChatMessage(string group, string snum, string sname, string word)
        {
            try
            {
                group = LearnSite.Common.chathistory.ExtractDisplayGroup(group);
                var filterResult = _filter.FilterWithResult(word);
                _logger.LogMessage(group, snum, sname, word, filterResult.FilteredText, filterResult.Hits);

                if (filterResult.Hits != null && filterResult.Hits.Count > 0)
                {
                    SensitiveAlertStore.Add(new SensitiveAlertEntry
                    {
                        Time = DateTime.Now,
                        Group = group,
                        Snum = snum,
                        Sname = sname,
                        OriginalWord = word,
                        FilteredWord = filterResult.FilteredText,
                        Hits = filterResult.Hits
                    });
                }
            }
            catch { }
        }

        public List<string> GetSensitiveWords()
        {
            return _filter.GetAllWords();
        }

        public void AddSensitiveWord(string word)
        {
            _filter.AddWord(word);
        }

        public bool RemoveSensitiveWord(string word)
        {
            return _filter.RemoveWord(word);
        }

        public void SaveSensitiveWords(string path)
        {
            _filter.SaveToFile(path);
        }

        public void ReloadSensitiveWords()
        {
            var wordFile = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "websocket", "sensitive_words.txt");
            _filter.ReloadFromFile(wordFile);
        }

        public ChatServer(int port = 8188, string logDir = null)
        {
            Port = port;
            _logDir = logDir ?? "log";
            _filter = new SensitiveFilter();
            _logger = new ChatLogger(_logDir);

            // 加载敏感词文件
            var wordFile = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "websocket", "sensitive_words.txt");
            _filter.LoadFromFile(wordFile);

            _logger.LogEvent(string.Format("ChatServer 初始化完成，端口: {0}，已加载敏感词: {1}", Port, _filter.WordCount));
        }

        public void Start()
        {
            _running = true;
            StartTime = DateTime.UtcNow;
            _listener = new TcpListener(IPAddress.Any, Port);
            _listener.Start();
            _logger.LogEvent("ChatServer 已启动，监听端口 " + Port);

            AttachMarkdownHandler();
            AttachQfHandler();
            _acceptThread = new Thread(AcceptLoop) { IsBackground = true };
            _acceptThread.Start();
        }

        public void Stop()
        {
            _running = false;
            try { _listener.Stop(); } catch { }
            foreach (var c in _clients.Values)
                c.Context.Close();
            _clients.Clear();
            if (_mdHandler != null)
            {
                try { _mdHandler.BroadcastSink = null; } catch { }
                _mdHandler = null;
            }
            if (_qfHandler != null)
            {
                try { _qfHandler.BroadcastSink = null; } catch { }
                _qfHandler = null;
            }
            _logger.LogEvent("ChatServer 已停止");
        }

        /// <summary>
        /// 通过反射绑定 App_Code 中的 MarkdownCollabHub（独立编译时不包含该类型，保持为空）
        /// </summary>
        private void AttachMarkdownHandler()
        {
            try
            {
                Type hubType = Type.GetType("LearnSite.ChatServer.MarkdownCollabHub");
                if (hubType == null)
                {
                    Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
                    for (int i = 0; i < assemblies.Length; i++)
                    {
                        try
                        {
                            Type t = assemblies[i].GetType("LearnSite.ChatServer.MarkdownCollabHub", false);
                            if (t != null)
                            {
                                hubType = t;
                                break;
                            }
                        }
                        catch
                        {
                        }
                    }
                }
                if (hubType == null)
                {
                    _logger.LogEvent("Markdown 协作处理器未找到（独立编译模式）");
                    return;
                }
                FieldInfo field = hubType.GetField("Instance", BindingFlags.Public | BindingFlags.Static);
                if (field == null)
                {
                    _logger.LogEvent("Markdown 协作处理器缺少 Instance 字段");
                    return;
                }
                _mdHandler = field.GetValue(null) as IMarkdownCollabHandler;
                if (_mdHandler != null)
                {
                    _mdHandler.BroadcastSink = BroadcastMarkdown;
                    _logger.LogEvent("Markdown 协作处理器已挂载");
                }
            }
            catch (Exception ex)
            {
                _mdHandler = null;
                try { _logger.LogEvent("Markdown 协作处理器挂载失败: " + ex.Message); } catch { }
            }
        }

        /// <summary>
        /// 通过反射绑定 App_Code 中的 QfCollabHub（独立编译时不包含该类型，保持为空）
        /// </summary>
        private void AttachQfHandler()
        {
            try
            {
                Type hubType = Type.GetType("LearnSite.ChatServer.QfCollabHub");
                if (hubType == null)
                {
                    Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
                    for (int i = 0; i < assemblies.Length; i++)
                    {
                        try
                        {
                            Type t = assemblies[i].GetType("LearnSite.ChatServer.QfCollabHub", false);
                            if (t != null)
                            {
                                hubType = t;
                                break;
                            }
                        }
                        catch
                        {
                        }
                    }
                }
                if (hubType == null)
                {
                    _logger.LogEvent("数据收集协作处理器未找到（独立编译模式）");
                    return;
                }
                FieldInfo field = hubType.GetField("Instance", BindingFlags.Public | BindingFlags.Static);
                if (field == null)
                {
                    _logger.LogEvent("数据收集协作处理器缺少 Instance 字段");
                    return;
                }
                _qfHandler = field.GetValue(null) as IQfCollabHandler;
                if (_qfHandler != null)
                {
                    _qfHandler.BroadcastSink = BroadcastMarkdown;
                    _logger.LogEvent("数据收集协作处理器已挂载");
                }
            }
            catch (Exception ex)
            {
                _qfHandler = null;
                try { _logger.LogEvent("数据收集协作处理器挂载失败: " + ex.Message); } catch { }
            }
        }

        private bool HandleQfMessage(ClientInfo client, string message)
        {
            if (_qfHandler == null) return false;
            try
            {
                QfWsReply reply = _qfHandler.HandleWsMessage(client.Context.ClientId, message);
                if (reply == null) return false;
                if (!string.IsNullOrEmpty(reply.RoomKey)) client.RoomKey = reply.RoomKey;
                if (reply.Direct != null)
                {
                    for (int i = 0; i < reply.Direct.Count; i++)
                    {
                        try { client.Context.SendText(reply.Direct[i]); } catch { }
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                try { _logger.LogEvent(string.Format("[{0}] 数据收集协作消息处理异常: {1}", client.Context.ClientId, ex.Message)); } catch { }
                return false;
            }
        }

        private void BroadcastMarkdown(string roomKey, string excludeClientId, string message)
        {
            if (string.IsNullOrEmpty(roomKey) || string.IsNullOrEmpty(message)) return;
            foreach (var kv in _clients)
            {
                if (kv.Key == excludeClientId) continue;
                if (!string.Equals(kv.Value.RoomKey, roomKey, StringComparison.Ordinal)) continue;
                try { kv.Value.Context.SendText(message); } catch { }
            }
        }

        private void HandleMarkdownMessage(ClientInfo client, string message)
        {
            if (_mdHandler == null) return;
            try
            {
                MdWsReply reply = _mdHandler.HandleWsMessage(client.Context.ClientId, message);
                if (reply == null) return;
                if (!string.IsNullOrEmpty(reply.RoomKey)) client.RoomKey = reply.RoomKey;
                if (reply.Direct != null)
                {
                    for (int i = 0; i < reply.Direct.Count; i++)
                    {
                        try { client.Context.SendText(reply.Direct[i]); } catch { }
                    }
                }
            }
            catch (Exception ex)
            {
                try { _logger.LogEvent(string.Format("[{0}] Markdown 协作消息处理异常: {1}", client.Context.ClientId, ex.Message)); } catch { }
            }
        }

        private void AcceptLoop()
        {
            while (_running)
            {
                try
                {
                    var tcpClient = _listener.AcceptTcpClient();
                    var ctx = new WsContext(tcpClient);
                    ThreadPool.QueueUserWorkItem(_ => HandleClient(ctx));
                }
                catch
                {
                    if (_running) Thread.Sleep(100);
                }
            }
        }

        private void HandleClient(WsContext ctx)
        {
            if (!ctx.Handshake())
            {
                _logger.LogEvent(string.Format("[{0}] WebSocket 握手失败", ctx.ClientId));
                ctx.Close();
                return;
            }

            var client = new ClientInfo { Context = ctx, Group = "", Sname = "", Snum = "" };
            _clients[ctx.ClientId] = client;
            _logger.LogEvent(string.Format("[{0}] 客户端已连接", ctx.ClientId));

            try
            {
                while (_running && ctx.Connected)
                {
                    var message = ctx.ReadFrame();
                    if (message == null) break;

                    if (message == "ping")
                    {
                        try { ctx.SendText("pong"); } catch { break; }
                        continue;
                    }

                    // 协作使用独立 JSON 消息，避开聊天过滤/日志/禁言流程：
                    // 先尝试数据收集网页协作（scope=qf），不是则交给 Markdown 协作
                    if (message.Length > 0 && message.TrimStart().StartsWith("{"))
                    {
                        string trimmed = message.Trim();
                        if (HandleQfMessage(client, trimmed)) continue;
                        HandleMarkdownMessage(client, trimmed);
                        continue;
                    }

                    ProcessMessage(client, message);
                }
            }
            catch (Exception ex)
            {
                _logger.LogEvent(string.Format("[{0}] 异常: {1}", ctx.ClientId, ex.Message));
            }
            finally
            {
                ClientInfo removed;
                _clients.TryRemove(ctx.ClientId, out removed);
                _logger.LogEvent(string.Format("[{0}] 客户端已断开 (小组:{1} 姓名:{2})", ctx.ClientId, client.Group, client.Sname));

                // 协作填表：成员断开时通知同房间，便于其他人立即释放其持有的编辑锁
                if (!string.IsNullOrEmpty(client.Group) && client.Group.StartsWith("txtform-"))
                {
                    try
                    {
                        var leaveMsg = BuildMessage("", "", client.Snum, client.Sname, "txtform-leave", client.Group, DateTime.Now.ToString());
                        Broadcast(client.Group, leaveMsg, ctx.ClientId);
                    }
                    catch { }
                }

                // Markdown 小组协作：清理在线成员与光标并通知同组
                if (_mdHandler != null && !string.IsNullOrEmpty(client.RoomKey) && client.RoomKey.StartsWith("md-", StringComparison.Ordinal))
                {
                    try { _mdHandler.OnClientDisconnect(ctx.ClientId); } catch { }
                }

                // 数据收集网页小组协作：释放该连接持有的字段锁并通知同组
                if (_qfHandler != null && !string.IsNullOrEmpty(client.RoomKey) && client.RoomKey.StartsWith("qf-", StringComparison.Ordinal))
                {
                    try { _qfHandler.OnClientDisconnect(ctx.ClientId); } catch { }
                }

                ctx.Close();
            }
        }

        private void ProcessMessage(ClientInfo client, string message)
        {
            var msg = ParseMessage(message);
            if (msg == null) return;

            // 更新客户端信息
            client.Sname = msg.Sname;
            client.Snum = msg.Snum;
            client.Group = msg.Sgroup;

            // 敏感词过滤
            var filterResult = _filter.FilterWithResult(msg.Word);
            var filteredWord = filterResult.FilteredText;

            // 日志与告警里的“小组”仍按组号展示，隔离键只用于分组路由
            string displayGroup = LearnSite.Common.chathistory.ExtractDisplayGroup(msg.Sgroup);

            // 日志记录（仅记录有内容的聊天/协作消息；跳过锁/空消息，避免日志噪音）
            bool shouldLog = !string.IsNullOrEmpty(msg.Word) || msg.Txtform == "chat";
            if (shouldLog)
            {
                try
                {
                    _logger.LogMessage(displayGroup, msg.Snum, msg.Sname, msg.Word, filteredWord, filterResult.Hits);
                }
                catch (Exception ex)
                {
                    try { _logger.LogEvent(string.Format("[{0}] 聊天日志写入失败: {1}", client.Context.ClientId, ex.Message)); } catch { }
                }
            }

            // 敏感词告警推送
            if (filterResult.Hits != null && filterResult.Hits.Count > 0)
            {
                SensitiveAlertStore.Add(new SensitiveAlertEntry
                {
                    Time = DateTime.Now,
                    Group = displayGroup,
                    Snum = msg.Snum,
                    Sname = msg.Sname,
                    OriginalWord = msg.Word,
                    FilteredWord = filteredWord,
                    Hits = filterResult.Hits
                });
            }

            // 该小组已被老师禁言：只提示发送者本人，不广播给其他成员
            if (msg.Txtform == "chat" && LearnSite.Common.chathistory.IsMuted(msg.Sgroup))
            {
                try
                {
                    var muteNotice = BuildMessage("", "本组已被老师禁言，暂时不能发言。", msg.Snum, msg.Sname, "mute-notice", msg.Sgroup, DateTime.Now.ToString());
                    client.Context.SendText(muteNotice);
                }
                catch { }
                return;
            }

            // 构建广播消息（使用过滤后的内容）
            var broadcast = BuildMessage(
                msg.Head, filteredWord, msg.Snum, msg.Sname,
                msg.Txtform, msg.Sgroup, msg.Talktime);

            // 广播到同组成员（日志失败不影响广播）
            Broadcast(msg.Sgroup, broadcast, client.Context.ClientId);
        }

        /// <summary>
        /// 老师禁言/解禁后向该小组在线成员推送提示（不写入聊天记录）
        /// </summary>
        public void BroadcastMuteNotice(string scope, bool muted)
        {
            if (string.IsNullOrEmpty(scope)) return;

            try
            {
                string text = muted ? "本组已被老师禁言，暂时不能发言。" : "本组禁言已解除，可以继续发言。";
                var notice = BuildMessage("", text, "", "", "mute-notice", scope, DateTime.Now.ToString());
                Broadcast(scope, notice, null);
            }
            catch { }
        }

        /// <summary>
        /// 老师换学案上课或清空本课记录后，通知该班已打开聊天窗口的学生刷新页面，
        /// 让学生进入新的聊天分组，避免还停留在上一节的记录里。
        /// </summary>
        public void BroadcastClassReloadNotice(string classPrefix, string text)
        {
            if (string.IsNullOrEmpty(classPrefix)) return;

            try
            {
                var notice = BuildMessage("", text, "", "", "reload-notice", "", DateTime.Now.ToString());
                foreach (var kv in _clients)
                {
                    if (string.IsNullOrEmpty(kv.Value.Group)) continue;
                    if (!kv.Value.Group.StartsWith(classPrefix, StringComparison.Ordinal)) continue;
                    try { kv.Value.Context.SendText(notice); } catch { }
                }
            }
            catch { }
        }

        private ChatMessage ParseMessage(string raw)
        {
            try
            {
                // 解码 HTML 实体（客户端发送的内容可能包含编码后的 HTML）
                raw = System.Web.HttpUtility.HtmlDecode(raw);

                // 解析 JSON 数组: [head, word, snum, sname, txtform, sgroup, talktime]
                // 使用简单的 JSON 解析避免依赖外部库
                var parts = ParseJsonArray(raw);
                if (parts == null || parts.Length < 7) return null;

                return new ChatMessage
                {
                    Head = parts[0] ?? "",
                    Word = parts[1] ?? "",
                    Snum = parts[2] ?? "",
                    Sname = parts[3] ?? "",
                    Txtform = parts[4] ?? "chat",
                    Sgroup = parts[5] ?? "",
                    Talktime = parts[6] ?? DateTime.Now.ToString()
                };
            }
            catch { return null; }
        }

        /// <summary>
        /// 简单的 JSON 字符串数组解析（不依赖 Json.NET）
        /// </summary>
        private string[] ParseJsonArray(string raw)
        {
            raw = raw.Trim();
            if (!raw.StartsWith("[") || !raw.EndsWith("]")) return null;

            var inner = raw.Substring(1, raw.Length - 2);
            var result = new List<string>();
            int i = 0;
            while (i < inner.Length)
            {
                // 跳过空白
                while (i < inner.Length && (inner[i] == ' ' || inner[i] == '\t' || inner[i] == '\n' || inner[i] == '\r')) i++;
                if (i >= inner.Length) break;

                if (inner[i] == '"')
                {
                    // 处理转义的 JSON 字符串
                    i++; // skip opening quote
                    var sb = new StringBuilder();
                    while (i < inner.Length)
                    {
                        if (inner[i] == '\\' && i + 1 < inner.Length)
                        {
                            i++;
                            switch (inner[i])
                            {
                                case '"': sb.Append('"'); break;
                                case '\\': sb.Append('\\'); break;
                                case '/': sb.Append('/'); break;
                                case 'n': sb.Append('\n'); break;
                                case 'r': sb.Append('\r'); break;
                                case 't': sb.Append('\t'); break;
                                case 'u':
                                    if (i + 4 < inner.Length)
                                    {
                                        var hex = inner.Substring(i + 1, 4);
                                        sb.Append((char)Convert.ToInt32(hex, 16));
                                        i += 4;
                                    }
                                    break;
                                default: sb.Append(inner[i]); break;
                            }
                        }
                        else if (inner[i] == '"')
                        {
                            i++; // skip closing quote
                            break;
                        }
                        else
                        {
                            sb.Append(inner[i]);
                        }
                        i++;
                    }
                    result.Add(sb.ToString());
                }
                else
                {
                    // 非字符串值（数字、布尔等）
                    int start = i;
                    while (i < inner.Length && inner[i] != ',' && inner[i] != ']') i++;
                    result.Add(inner.Substring(start, i - start).Trim());
                }

                // 跳过逗号
                while (i < inner.Length && (inner[i] == ' ' || inner[i] == '\t')) i++;
                if (i < inner.Length && inner[i] == ',') i++;
            }
            return result.ToArray();
        }

        private string BuildMessage(string head, string word, string snum, string sname,
                                      string txtform, string sgroup, string talktime)
        {
            // 转义各字段为 JSON 字符串
            var parts = new string[]
            {
                EscapeJson(head),
                EscapeJson(word),
                EscapeJson(snum),
                EscapeJson(sname),
                EscapeJson(txtform),
                EscapeJson(sgroup),
                EscapeJson(talktime)
            };
            return "[" + string.Join(",", parts) + "]";
        }

        private string EscapeJson(string s)
        {
            if (string.IsNullOrEmpty(s)) return "\"\"";
            var sb = new StringBuilder("\"");
            foreach (char c in s)
            {
                switch (c)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    default: sb.Append(c); break;
                }
            }
            sb.Append('"');
            return sb.ToString();
        }

        private void Broadcast(string group, string message, string excludeClientId)
        {
            foreach (var kv in _clients)
            {
                if (kv.Key == excludeClientId) continue;
                if (kv.Value.Group != group) continue;
                try
                {
                    kv.Value.Context.SendText(message);
                }
                catch
                {
                    // 客户端可能已断开，下次清理
                }
            }
        }

        class ClientInfo
        {
            public WsContext Context;
            public string Group;
            public string Sname;
            public string Snum;
            public string RoomKey;
        }

        class ChatMessage
        {
            public string Head;
            public string Word;
            public string Snum;
            public string Sname;
            public string Txtform;
            public string Sgroup;
            public string Talktime;
        }
    }
}
