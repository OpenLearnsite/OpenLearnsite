using System;
using System.Web;

namespace LearnSite.ChatServer
{
    /// <summary>
    /// ChatServer 静态管理辅助类，封装 Application[] 状态存取与启停逻辑
    /// </summary>
    public static class ChatServerManager
    {
        private const string AppKey = "LearnSite.ChatServer.Instance";

        public static ChatServer Instance
        {
            get { return HttpContext.Current.Application[AppKey] as ChatServer; }
            set { HttpContext.Current.Application[AppKey] = value; }
        }

        public static bool Exists
        {
            get { return Instance != null; }
        }

        public static bool IsRunning
        {
            get { return Exists && Instance.IsRunning; }
        }

        public static string StartNew(int port, string logDir)
        {
            if (IsRunning) return "ChatServer 已在运行中。";

            var server = new ChatServer(port, logDir ?? "log");
            server.Start();
            Instance = server;
            return null; // success
        }

        public static string StopCurrent()
        {
            if (!Exists) return "ChatServer 实例不存在。";
            if (!Instance.IsRunning) return "ChatServer 未在运行。";

            Instance.Stop();
            return null;
        }

        public static string Restart(int port, string logDir)
        {
            var stopErr = StopCurrent();
            if (stopErr != null && !stopErr.Contains("未在运行"))
                return "停止失败: " + stopErr;

            Instance = null;
            return StartNew(port, logDir);
        }
    }
}
