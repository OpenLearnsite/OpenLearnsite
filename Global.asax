<%@ Application Language="C#" %>

<script runat="server">
    private static readonly object AutoBackupCheckLock = new object();
    private static DateTime _lastAutoBackupCheck = DateTime.MinValue;

    void Application_Start(object sender, EventArgs e)
    {
        try
        {
            string logDir = Server.MapPath("~/log/chat");
            var server = new LearnSite.ChatServer.ChatServer(8188, logDir);
            server.Start();
            Application["LearnSite.ChatServer.Instance"] = server;
        }
        catch (Exception ex)
        {
            // 启动失败不阻止应用正常运行
            System.Diagnostics.Debug.WriteLine("ChatServer start failed: " + ex.Message);
        }
    }

    void Application_End(object sender, EventArgs e)
    {
        var server = Application["LearnSite.ChatServer.Instance"] as LearnSite.ChatServer.ChatServer;
        if (server != null)
        {
            try { server.Stop(); } catch { }
        }
    }

    void Application_BeginRequest(object sender, EventArgs e)
    {
        HttpContext context = HttpContext.Current;
        if (context == null)
        {
            return;
        }

        HttpResponse response = context.Response;
        response.ContentEncoding = System.Text.Encoding.UTF8;
        response.Charset = "utf-8";

        if (response.ContentType == "text/html" || string.IsNullOrEmpty(response.ContentType))
        {
            response.ContentType = "text/html";
        }

        TryMonthlyAutoBackup();
    }

    // 每月自动备份（访问触发）：以节流方式控制检查频率，到期后在后台线程执行备份，避免阻塞当前请求
    private static void TryMonthlyAutoBackup()
    {
        bool shouldCheck = false;
        lock (AutoBackupCheckLock)
        {
            if ((DateTime.Now - _lastAutoBackupCheck).TotalHours >= 6)
            {
                _lastAutoBackupCheck = DateTime.Now;
                shouldCheck = true;
            }
        }
        if (!shouldCheck)
        {
            return;
        }
        try
        {
            System.Threading.ThreadPool.QueueUserWorkItem(delegate
            {
                try
                {
                    LearnSite.DBUtility.DbBackup.RunMonthlyAutoBackupIfDue(1);
                }
                catch
                {
                }
            });
        }
        catch
        {
        }
    }
</script>
