<%@ Application Language="C#" %>

<script runat="server">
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
    }
</script>
