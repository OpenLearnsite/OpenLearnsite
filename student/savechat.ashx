<%@ WebHandler Language="C#" Class="savechat" %>

using System;
using System.Web;
using Newtonsoft.Json;

public class savechat : IHttpHandler {
    
    public void ProcessRequest (HttpContext context) {
        context.Response.ContentEncoding = System.Text.Encoding.UTF8;
        context.Response.Charset = "utf-8";
        context.Response.ContentType = "application/json; charset=utf-8";

        string dic = HttpContext.Current.Request.Form["dic"];
        var result = LearnSite.Common.chathistory.add(dic);

        context.Response.Write(JsonConvert.SerializeObject(result));
    }
 
    public bool IsReusable {
        get {
            return false;
        }
    }

}
