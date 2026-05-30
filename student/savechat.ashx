<%@ WebHandler Language="C#" Class="savechat" %>

using System;
using System.Collections.Generic;
using System.Web;
using Newtonsoft.Json;

public class savechat : IHttpHandler {

    public void ProcessRequest (HttpContext context) {
        context.Response.ContentEncoding = System.Text.Encoding.UTF8;
        context.Response.Charset = "utf-8";
        context.Response.ContentType = "application/json; charset=utf-8";

        string dic = HttpContext.Current.Request.Form["dic"];
        var result = LearnSite.Common.chathistory.add(dic);

        // 同步写入聊天日志文件，确保轮询模式下教师端也能查到消息
        LogToChatServer(context, dic);

        context.Response.Write(JsonConvert.SerializeObject(result));
    }

    private static void LogToChatServer(HttpContext context, string dic)
    {
        if (string.IsNullOrEmpty(dic)) return;

        try
        {
            var data = JsonConvert.DeserializeObject<List<string>>(dic);
            if (data == null || data.Count < 6) return;
            if (data[4] != "chat") return; // 仅记录聊天消息，跳过上下线通知

            var server = context.Application["LearnSite.ChatServer.Instance"] as LearnSite.ChatServer.ChatServer;
            if (server != null)
            {
                server.LogChatMessage(data[5] ?? "", data[2] ?? "", data[3] ?? "", data[1] ?? "");
            }
        }
        catch { }
    }

    public bool IsReusable {
        get {
            return false;
        }
    }

}
