<%@ WebHandler Language="C#" Class="CtlPut" %>
// ============================================================================
// ctlput.ashx —— 课堂开关上传接口（放在 teacher 目录）
// 用途：教师数据大屏点「📡 一键下发」→ 本接口把开关状态写成 js 目录下的 qfctl.js
//       学生实验页每 30 秒自动拉取 js/qfctl.js，30 秒内全班生效，无需重传网页。
// 安全：仅限教师登录会话；qid/mask 严格白名单校验；文件名固定为 qfctl.js，
//       只写入站点 js 目录，不存在任意路径写入。
// 部署：本文件放到 teacher 目录即可（需 .NET 4.x 应用池，与现有 aspx 相同）。
//       部署前请完成下方唯一 TODO（接入平台已有的教师登录判断）。
// ============================================================================
using System;
using System.Web;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using LearnSite.Common;

public class CtlPut : IHttpHandler
{
    public void ProcessRequest(HttpContext ctx)
    {
        var req = ctx.Request;
        var res = ctx.Response;
        res.ContentType = "application/json; charset=utf-8";

        // ---------- 教师登录校验（唯一 TODO：按平台实际的会话/票据改这一行） ----------
        if (!IsTeacher(ctx))
        {
            res.Write("{\"success\":false,\"msg\":\"请先登录教师账号\"}");
            return;
        }

        if (!string.Equals(req.HttpMethod, "POST", StringComparison.OrdinalIgnoreCase))
        {
            res.Write("{\"success\":false,\"msg\":\"仅支持 POST\"}");
            return;
        }

        // ---------- 参数白名单校验 ----------
        string qid  = TrimVal(req["qid"]);
        string lid  = TrimVal(req["lid"]);
        string mask = TrimVal(req["mask"]);
        if (!Regex.IsMatch(qid, @"^\d{1,5}$") || !Regex.IsMatch(mask, @"^[01]{1,20}$"))
        {
            res.Write("{\"success\":false,\"msg\":\"参数不合法（qid 为数字、mask 为 1~20 位 0/1）\"}");
            return;
        }
        if (lid.Length > 0 && !Regex.IsMatch(lid, @"^\d{1,6}$"))
        {
            res.Write("{\"success\":false,\"msg\":\"lid 不合法\"}");
            return;
        }

        // ---------- 生成 js/qfctl.js（UTF-8 无 BOM） ----------
        var sb = new StringBuilder();
        sb.Append("window.QF_SERVER_CTL={");
        if (qid.Length > 0) sb.Append("qid:\"").Append(qid).Append("\",");
        if (lid.Length > 0) sb.Append("lid:\"").Append(lid).Append("\",");
        sb.Append("mask:\"").Append(mask).Append("\",");
        sb.Append("updated:\"").Append(DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")).Append("\"");
        sb.Append("};");

        string path = ctx.Server.MapPath("~/js/qfctl.js");
        File.WriteAllText(path, sb.ToString(), new UTF8Encoding(false));

        res.Write("{\"success\":true,\"file\":\"qfctl.js\"}");
    }

    private static bool IsTeacher(HttpContext ctx)
    {
        return CookieHelp.IsTeacherLogin();
    }

    private static string TrimVal(object v) { return v == null ? "" : v.ToString().Trim(); }

    public bool IsReusable { get { return false; } }
}
