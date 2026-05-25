using System;
using System.Threading;

namespace LearnSite.ChatServer
{
    class Program
    {
        static void Main(string[] args)
        {
            int port = 8188;
            string logDir = null;

            for (int i = 0; i < args.Length; i++)
            {
                if (args[i] == "--port" && i + 1 < args.Length)
                    port = int.Parse(args[++i]);
                else if (args[i] == "--logdir" && i + 1 < args.Length)
                    logDir = args[++i];
            }

            var server = new ChatServer(port, logDir ?? "log");
            server.Start();

            Console.WriteLine("ChatServer running on port " + port + ". Press Ctrl+C to stop.");

            var exitEvent = new ManualResetEvent(false);
            Console.CancelKeyPress += (s, e) =>
            {
                e.Cancel = true;
                exitEvent.Set();
            };
            exitEvent.WaitOne();

            server.Stop();
            Console.WriteLine("ChatServer stopped.");
        }
    }
}
