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

    // 不参与统一换底的页面：这些页面在弹层里内嵌显示，必须保持透明
    private static readonly string[] UITintSkipPages = { "studentadd.aspx" };

    void Application_PostMapRequestHandler(object sender, EventArgs e)
    {
        System.Web.UI.Page page = HttpContext.Current.Handler as System.Web.UI.Page;
        if (page != null)
        {
            page.PreRender += new EventHandler(InjectUITint);
        }
    }

    // 独立弹窗/工具页没有套用框架 master，无法通过 body 类名拿到护眼底色，
    // 这里在页面 head 末尾注入样式，使其与教师端、学生端底色保持一致
    private static void InjectUITint(object sender, EventArgs e)
    {
        System.Web.UI.Page page = sender as System.Web.UI.Page;
        if (page == null)
        {
            return;
        }
        string path = page.Request.AppRelativeCurrentExecutionFilePath;
        foreach (string skip in UITintSkipPages)
        {
            if (path != null && path.EndsWith(skip, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }
        }
        string style = "<style type=\"text/css\">" + LearnSite.Common.XmlHelp.GetUITintStyle() + "</style>";
        try
        {
            if (page.Header != null)
            {
                page.Header.Controls.Add(new System.Web.UI.LiteralControl(style));
                return;
            }
        }
        catch
        {
            // 部分老页面的 head 里含 <% %> 代码块，控制树不可修改，退化为直接输出到页面
        }
        try
        {
            page.ClientScript.RegisterClientScriptBlock(page.GetType(), "ls-uitint", style, false);
        }
        catch
        {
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
