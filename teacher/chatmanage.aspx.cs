using System;
using System.Web.UI;
using LearnSite.ChatServer;

public partial class Teacher_chatmanage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        if (!IsPostBack)
        {
            Master.Page.Title = LearnSite.Common.CookieHelp.SetMainPageTitle() + "聊天服务器管理";
            RefreshAll();
        }
    }

    private void RefreshAll()
    {
        RefreshStatus();
        RefreshButtons();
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

    protected void BtnStart_Click(object sender, EventArgs e)
    {
        string logDir = Server.MapPath("~/log/chat");
        string error = ChatServerManager.StartNew(8188, logDir);
        if (error != null)
            LitMsg.Text = string.Format("<div class=\"chat-msg chat-msg--error\">{0}</div>", error);
        else
            LitMsg.Text = "<div class=\"chat-msg chat-msg--info\">服务器已启动。</div>";
        RefreshAll();
    }

    protected void BtnStop_Click(object sender, EventArgs e)
    {
        string error = ChatServerManager.StopCurrent();
        if (error != null)
            LitMsg.Text = string.Format("<div class=\"chat-msg chat-msg--error\">{0}</div>", error);
        else
            LitMsg.Text = "<div class=\"chat-msg chat-msg--info\">服务器已停止。</div>";
        RefreshAll();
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
