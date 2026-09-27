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

        //被老师禁言的小组：不记录、不广播，只回一个提示给发送者
        string scope = ExtractScope(dic);
        if (LearnSite.Common.chathistory.IsMuted(scope))
        {
            var rejected = new LearnSite.Common.chathistory.ChatAddResult
            {
                ok = false,
                count = 0,
                index = 0,
                muted = true
            };
            context.Response.Write(JsonConvert.SerializeObject(rejected));
            return;
        }

        var result = LearnSite.Common.chathistory.add(dic);

        // 同步写入聊天日志文件，确保轮询模式下教师端也能查到消息
        LogToChatServer(context, dic);

        context.Response.Write(JsonConvert.SerializeObject(result));
    }

    /// <summary>
    /// 从消息 JSON 数组的第6个字段取分组隔离键（仅聊天消息）
    /// </summary>
    private static string ExtractScope(string dic)
    {
        if (string.IsNullOrEmpty(dic))
        {
            return "";
        }

        try
        {
            var data = JsonConvert.DeserializeObject<List<string>>(dic);
            if (data == null || data.Count < 6) return "";
            if (data[4] != "chat") return "";
            return data[5] ?? "";
        }
        catch
        {
            return "";
        }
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
