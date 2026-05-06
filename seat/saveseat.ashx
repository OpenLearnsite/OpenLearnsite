﻿<%@ WebHandler Language="C#" Class="saveseat" %>

using System;
using System.Web;

public class saveseat : IHttpHandler {
    
    public void ProcessRequest (HttpContext context) {
        context.Response.ContentType = "text/plain";
        string myhid = context.Request["Hid"];
        string mycollects = context.Request["Collects"];
        string rstr = "0";
        bool isok = false;
        if (!string.IsNullOrEmpty(myhid) && !string.IsNullOrEmpty(mycollects))
        {
            if (HttpContext.Current.Request.Cookies[LearnSite.Common.CookieHelp.mngCookieNname] != null)
            {
                isok = savehouse(myhid, mycollects);
            }
        }
        if (isok)
        {
            rstr = "1";
        }
        context.Response.Write(rstr);
    }
 
    public bool IsReusable {
        get {
            return false;
        }
    }

    private bool savehouse(string hid,string hseat)
    {
        LearnSite.BLL.House bll = new LearnSite.BLL.House();
        return bll.UpdateHseat(Int32.Parse(hid), hseat);
    }
}