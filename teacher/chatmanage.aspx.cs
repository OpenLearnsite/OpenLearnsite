using System;
using System.Web.UI;
using LearnSite.ChatServer;

public partial class Teacher_chatmanage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();

        // 处理自定义动作事件：优先用 __EVENTTARGET，页面脚本提交时走 chatAction 字段
        if (IsPostBack)
        {
            string eventTarget = Request.Form["__EVENTTARGET"];
            string eventArg = Request.Form["__EVENTARGUMENT"];
            if (string.IsNullOrEmpty(eventTarget))
            {
                eventTarget = Request.Form["chatAction"];
                eventArg = Request.Form["chatArg"];
            }
            if (eventTarget == "AddWord" && !string.IsNullOrEmpty(eventArg))
            {
                HandleAddWord(eventArg);
            }
            else if (eventTarget == "DelWord" && !string.IsNullOrEmpty(eventArg))
            {
                HandleDelWord(eventArg);
            }
            else if (eventTarget == "ClearScope" && !string.IsNullOrEmpty(eventArg))
            {
                int removed = LearnSite.Common.chathistory.ClearByPrefix(eventArg);
                LitScopeMsg.Text = string.Format("<div class=\"chat-msg chat-msg--info\">已清空该小组聊天记录，共 {0} 条。</div>", removed);
            }
            else if (eventTarget == "MuteScope" && !string.IsNullOrEmpty(eventArg))
            {
                LearnSite.Common.chathistory.MuteScope(eventArg);
                BroadcastMuteNotice(eventArg, true);
                LitScopeMsg.Text = "<div class=\"chat-msg chat-msg--info\">已禁言该小组，该组学生暂时不能发言。</div>";
            }
            else if (eventTarget == "UnmuteScope" && !string.IsNullOrEmpty(eventArg))
            {
                LearnSite.Common.chathistory.UnmuteScope(eventArg);
                BroadcastMuteNotice(eventArg, false);
                LitScopeMsg.Text = "<div class=\"chat-msg chat-msg--info\">已解除该小组禁言。</div>";
            }
            else if (eventTarget == "ClearAllChat")
            {
                int removed = LearnSite.Common.chathistory.ClearAll();
                LitScopeMsg.Text = string.Format("<div class=\"chat-msg chat-msg--info\">已清空全部小组聊天记录，共 {0} 条，并解除全部禁言。</div>", removed);
            }

            //自定义 __doPostBack 不会进入下面的 !IsPostBack 分支，这里补齐状态与列表刷新
            RefreshAll();
            RefreshWordList();
            RefreshScopeList();
        }

        if (!IsPostBack)
        {
            Master.Page.Title = LearnSite.Common.CookieHelp.SetMainPageTitle() + "聊天服务器管理";
            SensitiveAlertStore.MarkAllRead();
            RefreshAll();
            RefreshWordList();
            RefreshScopeList();
        }
    }

    /// <summary>
    /// 禁言/解禁后向该小组在线成员推送提示
    /// </summary>
    private void BroadcastMuteNotice(string scope, bool muted)
    {
        var server = ChatServerManager.Instance;
        if (server != null)
        {
            server.BroadcastMuteNotice(scope, muted);
        }
    }

    /// <summary>
    /// 渲染当前内存中的小组聊天分组列表，供老师按组清空或禁言
    /// </summary>
    private void RefreshScopeList()
    {
        var scopes = LearnSite.Common.chathistory.GetScopeSummaries();
        if (scopes.Count == 0)
        {
            LitScopeList.Text = "<div class=\"chat-history-empty\">当前没有小组聊天记录。学生打开聊天窗口并发言后，这里会按班级、小组、学案分别列出。</div>";
            return;
        }

        scopes.Sort(delegate(LearnSite.Common.chathistory.ChatScopeSummary a, LearnSite.Common.chathistory.ChatScopeSummary b)
        {
            return string.Compare(a.scope, b.scope, StringComparison.Ordinal);
        });

        var html = new System.Text.StringBuilder();
        html.Append("<table class=\"chat-history-table\"><thead><tr>");
        html.Append("<th>年级</th><th>班级</th><th>小组</th><th>本次课（学案）</th><th>记录数</th><th>状态</th><th>操作</th>");
        html.Append("</tr></thead><tbody>");

        foreach (var item in scopes)
        {
            string scopeArg = System.Web.HttpUtility.HtmlEncode(item.scope);
            string lessonText = System.Web.HttpUtility.HtmlEncode(item.lesson);
            if (!string.IsNullOrEmpty(item.lessonTitle))
            {
                lessonText = lessonText + "：" + System.Web.HttpUtility.HtmlEncode(item.lessonTitle);
            }

            html.Append("<tr>");
            html.AppendFormat("<td>{0}</td>", System.Web.HttpUtility.HtmlEncode(item.grade));
            html.AppendFormat("<td>{0}</td>", System.Web.HttpUtility.HtmlEncode(item.classno));
            html.AppendFormat("<td>第 {0} 组</td>", System.Web.HttpUtility.HtmlEncode(item.group));
            html.AppendFormat("<td>{0}</td>", lessonText);
            html.AppendFormat("<td>{0}</td>", item.count);
            html.AppendFormat("<td>{0}</td>", item.muted
                ? "<span style=\"color:#dc2626;font-weight:700;\">已禁言</span>"
                : "<span style=\"color:#059669;\">正常</span>");

            html.Append("<td>");
            html.AppendFormat("<button type=\"button\" class=\"btn-sm btn-sm--slate\" onclick=\"clearScope('{0}');return false;\">清空</button> ", scopeArg);
            if (item.muted)
            {
                html.AppendFormat("<button type=\"button\" class=\"btn-sm btn-sm--green\" onclick=\"unmuteScope('{0}');return false;\">解除禁言</button>", scopeArg);
            }
            else
            {
                html.AppendFormat("<button type=\"button\" class=\"btn-sm btn-sm--blue\" onclick=\"muteScope('{0}');return false;\">禁言</button>", scopeArg);
            }
            html.Append("</td>");

            html.Append("</tr>");
        }

        html.Append("</tbody></table>");
        LitScopeList.Text = html.ToString();
    }

    protected void BtnRefreshScopes_Click(object sender, EventArgs e)
    {
        RefreshScopeList();
        LitScopeMsg.Text = "<div class=\"chat-msg chat-msg--info\">分组列表已刷新。</div>";
    }

    protected void BtnUnmuteAll_Click(object sender, EventArgs e)
    {
        LearnSite.Common.chathistory.UnmuteAll();
        RefreshScopeList();
        LitScopeMsg.Text = "<div class=\"chat-msg chat-msg--info\">已解除全部小组禁言。已打开的聊天窗口需刷新后才能看到状态恢复提示。</div>";
    }

    private void RefreshAll()
    {
        RefreshStatus();
        RefreshButtons();
        RefreshProtocolHint();
    }

    private void RefreshStatus()
    {
        var server = ChatServerManager.Instance;

        if (server == null || !server.IsRunning)
        {
            LitStatus.Text = "<span class=\"chat-stat-item__value chat-stat-item__value--red\">已停止</span>";
            LitClientCount.Text = "<span class=\"chat-stat-item__value\">0</span>";
            LitUptime.Text = "<span class=\"chat-stat-item__value\">--</span>";
            LitSensitiveCount.Text = "<span class=\"chat-stat-item__value\">--</span>";
        }
        else
        {
            LitStatus.Text = "<span class=\"chat-stat-item__value chat-stat-item__value--green\">运行中</span>";
            LitClientCount.Text = string.Format("<span class=\"chat-stat-item__value\">{0}</span>", server.ClientCount);
            LitUptime.Text = string.Format("<span class=\"chat-stat-item__value\">{0}</span>", FormatUptime(server.Uptime));
            LitSensitiveCount.Text = string.Format("<span class=\"chat-stat-item__value\">{0}</span>", server.SensitiveWordCount);
        }

        int port = server != null ? server.Port : 8188;
        LitPort.Text = string.Format("<span class=\"chat-stat-item__value\">{0}</span>", port);
        LitPortChip.Text = port.ToString();
        LitLogDir.Text = string.Format("<span class=\"chat-stat-item__value\" style=\"font-size:12px\">{0}</span>",
            Server.MapPath("~/log/chat"));
    }

    private void RefreshButtons()
    {
        bool running = ChatServerManager.IsRunning;
        BtnStart.Enabled = !running;
        BtnStop.Enabled = running;
        BtnRestart.Enabled = running;
    }

    private void RefreshProtocolHint()
    {
        if (IsPostBack && !string.IsNullOrEmpty(LitMsg.Text))
        {
            return;
        }

        if (ChatServerManager.IsRunning)
        {
            LitMsg.Text = "<div class=\"chat-msg chat-msg--info\">当前聊天服务监听的是站点进程内的明文 8188 端口。HTTP 页面会优先走原生 WebSocket；HTTPS 学生页若无法建立 `wss://`，会自动切换到兼容模式继续轮询消息。</div>";
        }
        else if (!IsPostBack)
        {
            LitMsg.Text = "<div class=\"chat-msg chat-msg--info\">当前聊天服务未运行。若学生页通过 HTTPS 访问，会进入兼容模式，但只有在服务启动后才能继续收到新的实时聊天内容。</div>";
        }
    }

    private void RefreshWordList()
    {
        var server = ChatServerManager.Instance;
        if (server == null)
        {
            LitWordTags.Text = "<span style=\"color:#94a3b8\">服务器未运行，无法管理敏感词。</span>";
            LitWordCount.Text = "0";
            return;
        }

        var words = server.GetSensitiveWords();
        LitWordCount.Text = words.Count.ToString();

        if (words.Count == 0)
        {
            LitWordTags.Text = "<span style=\"color:#94a3b8\">暂无敏感词。</span>";
            return;
        }

        var html = new System.Text.StringBuilder();
        foreach (var w in words)
        {
            html.AppendFormat(
                "<span class=\"word-tag\">{0}<span class=\"word-tag__del\" onclick=\"delWord('{1}');return false;\" title=\"删除\">&times;</span></span>",
                System.Web.HttpUtility.HtmlEncode(w),
                System.Web.HttpUtility.HtmlEncode(w.Replace("'", "\\'")));
        }
        LitWordTags.Text = html.ToString();
    }

    private void HandleAddWord(string word)
    {
        var server = ChatServerManager.Instance;
        if (server == null) return;

        server.AddSensitiveWord(word);
        LitWordMsg.Text = string.Format("<div class=\"chat-msg chat-msg--info\">已添加敏感词：{0}</div>", word);
        RefreshWordList();
    }

    private void HandleDelWord(string word)
    {
        var server = ChatServerManager.Instance;
        if (server == null) return;

        server.RemoveSensitiveWord(word);
        LitWordMsg.Text = string.Format("<div class=\"chat-msg chat-msg--info\">已删除敏感词：{0}</div>", word);
        RefreshWordList();
    }

    protected void BtnStart_Click(object sender, EventArgs e)
    {
        string logDir = Server.MapPath("~/log/chat");
        string error = ChatServerManager.StartNew(8188, logDir);
        if (error != null)
            LitMsg.Text = string.Format("<div class=\"chat-msg chat-msg--error\">{0}</div>", error);
        else
            LitMsg.Text = "<div class=\"chat-msg chat-msg--info\">服务器已启动。</div>";
        RefreshAll();
        RefreshWordList();
    }

    protected void BtnStop_Click(object sender, EventArgs e)
    {
        string error = ChatServerManager.StopCurrent();
        if (error != null)
            LitMsg.Text = string.Format("<div class=\"chat-msg chat-msg--error\">{0}</div>", error);
        else
            LitMsg.Text = "<div class=\"chat-msg chat-msg--info\">服务器已停止。</div>";
        RefreshAll();
        RefreshWordList();
    }

    protected void BtnRestart_Click(object sender, EventArgs e)
    {
        string logDir = Server.MapPath("~/log/chat");
        string error = ChatServerManager.Restart(8188, logDir);
        if (error != null)
            LitMsg.Text = string.Format("<div class=\"chat-msg chat-msg--error\">{0}</div>", error);
        else
            LitMsg.Text = "<div class=\"chat-msg chat-msg--info\">服务器已重启。</div>";
        RefreshAll();
        RefreshWordList();
    }

    protected void BtnSaveWords_Click(object sender, EventArgs e)
    {
        var server = ChatServerManager.Instance;
        if (server == null) return;

        string path = Server.MapPath("~/websocket/sensitive_words.txt");
        server.SaveSensitiveWords(path);
        LitWordMsg.Text = "<div class=\"chat-msg chat-msg--info\">敏感词已保存到文件。</div>";
        RefreshWordList();
    }

    protected void BtnReloadWords_Click(object sender, EventArgs e)
    {
        var server = ChatServerManager.Instance;
        if (server == null) return;

        server.ReloadSensitiveWords();
        LitWordMsg.Text = "<div class=\"chat-msg chat-msg--info\">已从文件重新加载敏感词。</div>";
        RefreshStatus();
        RefreshWordList();
    }

    private static string FormatUptime(TimeSpan ts)
    {
        if (ts.TotalDays >= 1)
            return string.Format("{0}天 {1:D2}:{2:D2}:{3:D2}",
                (int)ts.TotalDays, ts.Hours, ts.Minutes, ts.Seconds);
        return string.Format("{0:D2}:{1:D2}:{2:D2}",
            (int)ts.TotalHours, ts.Minutes, ts.Seconds);
    }
}
