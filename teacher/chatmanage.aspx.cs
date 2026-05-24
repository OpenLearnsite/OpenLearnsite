using System;
using System.Web.UI;
using LearnSite.ChatServer;

public partial class Teacher_chatmanage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();

        txtHistoryDate.Attributes["max"] = DateTime.Today.ToString("yyyy-MM-dd");

        // 处理 __doPostBack 自定义事件
        if (IsPostBack)
        {
            string eventTarget = Request.Form["__EVENTTARGET"];
            string eventArg = Request.Form["__EVENTARGUMENT"];
            if (eventTarget == "AddWord" && !string.IsNullOrEmpty(eventArg))
            {
                HandleAddWord(eventArg);
            }
            else if (eventTarget == "DelWord" && !string.IsNullOrEmpty(eventArg))
            {
                HandleDelWord(eventArg);
            }
        }

        if (!IsPostBack)
        {
            Master.Page.Title = LearnSite.Common.CookieHelp.SetMainPageTitle() + "聊天服务器管理";
            txtHistoryDate.Value = DateTime.Today.ToString("yyyy-MM-dd");
            SensitiveAlertStore.MarkAllRead();
            RefreshAll();
            RefreshWordList();
        }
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
