using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI;

public partial class Student_pointgame : System.Web.UI.Page
{
    private readonly LearnSite.Bll.Point pbll = new LearnSite.Bll.Point();
    private readonly LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
    private string flash = "";
    private bool flashOk = true;
    private bool isTeacher = false;

    protected void Page_Load(object sender, EventArgs e)
    {
        bool stuLogin = LearnSite.Common.CookieHelp.IsStudentLogin();
        bool teaLogin = LearnSite.Common.CookieHelp.IsTeacherLogin();
        string mode = (Request.QueryString["mode"] == null ? "" : Request.QueryString["mode"]).Trim().ToLower();
        string qsSnum = (Request.QueryString["snum"] == null ? "" : Request.QueryString["snum"]).Trim();

        // 同一浏览器可能同时登录教师和学生（教师身份常驻）。本页是学生游戏页，
        // 有学生身份时默认按学生进入，否则教师身份会把学生挡在核销界面外、玩不了游戏。
        // 教师核销请从积分后台带 mode=teacher 进入；带 snum 的链接也视为核销。
        isTeacher = teaLogin && (mode == "teacher" || mode == "check" || qsSnum.Length > 0 || !stuLogin);

        if (!isTeacher && !stuLogin)
        {
            Response.Redirect("~/index.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }

        if (isTeacher)
        {
            LitMode.Text = "教师核销模式";
            HlBack.NavigateUrl = "../teacher/pointadmin.aspx";
            HlBack.Text = "返回积分后台";
            PanelTeacher.Visible = true;
            PanelStudent.Visible = false;

            if (!IsPostBack) { HandleEnd(); }
            RenderTeacher();
        }
        else
        {
            LitMode.Text = "我的游戏券";
            PanelTeacher.Visible = false;
            PanelStudent.Visible = true;
            HlBack.NavigateUrl = "point.aspx";
            HlBack.Text = "返回积分中心";
            RenderStudent();
        }

        if (!string.IsNullOrEmpty(flash))
        {
            LitMsg.Text = "<div class=\"pg-msg " + (flashOk ? "ok" : "err") + "\">" + HttpUtility.HtmlEncode(flash) + "</div>";
        }
    }

    private void HandleEnd()
    {
        int gid;
        if (int.TryParse(Request.QueryString["end"], out gid) && gid > 0)
        {
            LearnSite.Model.PointTicket t = pbll.Ticket(gid);
            if (t != null && pbll.CloseTicket(gid, 2))
            {
                flash = "已结束本次游戏时长。";
                flashOk = true;
            }
            else { flash = "操作失败，可能已经结束。"; flashOk = false; }
        }
    }

    /// <summary>游戏键 → 实际页面路径；支持内置键，也支持任意"目录/入口文件"。</summary>
    private string GamePath(string key)
    {
        string k = (key == null ? "" : key).Trim().Replace('\\', '/').TrimStart('/');
        if (k.Length == 0 || k.IndexOf("..") >= 0) { return ""; }
        switch (k.ToLower())
        {
            case "sokoban": return "../sokoban/index.aspx";
            case "wuziqi": return "../wuziqi/index.aspx";
            case "ztype": return "../ztype/play.ashx";
            case "fruitninja": return "../fruitninja/play.ashx";
            case "typing": return "../typing/lobby.aspx";
            case "chess": return "../game/chess/index.html";
        }
        // 直接指向文件
        string lower = k.ToLower();
        if (lower.EndsWith(".html") || lower.EndsWith(".htm") || lower.EndsWith(".aspx") || lower.EndsWith(".ashx"))
        {
            return "../" + k;
        }
        // 指向目录：自动探测入口文件
        string entry = FindGameEntry(k);
        return entry.Length > 0 ? "../" + k + "/" + entry : "";
    }

    /// <summary>在指定相对目录下查找入口文件，返回文件名；没有则空串。</summary>
    private string FindGameEntry(string rel)
    {
        string[] names = new string[] { "index.html", "index.htm", "index.aspx", "default.html", "default.aspx", "play.ashx", "play.html" };
        try
        {
            string phys = Server.MapPath("~/" + rel);
            if (!Directory.Exists(phys)) { return ""; }
            foreach (string n in names)
            {
                if (File.Exists(Path.Combine(phys, n))) { return n; }
            }
        }
        catch { }
        return "";
    }

    private const string DefaultGameTypes = "动作类;益智类;射击类;休闲类;体育类;冒险类";
    private const string DefaultGameTypeMap = "sokoban=益智类;wuziqi=益智类;ztype=休闲类;fruitninja=休闲类;typing=休闲类;chess=益智类";

    /// <summary>游戏类型列表（与教师端配置同一份）。</summary>
    private static List<string> GameTypes()
    {
        List<string> list = new List<string>();
        string cfg = LearnSite.Common.PointConfig.Str("GameTypes", DefaultGameTypes);
        foreach (string part in (cfg == null ? "" : cfg).Split(';'))
        {
            string v = part.Trim();
            if (v.Length == 0) { continue; }
            bool dup = false;
            for (int i = 0; i < list.Count; i++) { if (list[i] == v) { dup = true; break; } }
            if (!dup) { list.Add(v); }
        }
        return list;
    }

    /// <summary>读取游戏的类型；未设置返回空串。</summary>
    private static string GameTypeOf(string cfg, string key)
    {
        if (cfg == null || cfg.Length == 0 || key == null) { return ""; }
        foreach (string part in cfg.Split(';'))
        {
            string[] kv = part.Split('=');
            if (kv.Length < 2) { continue; }
            if (!string.Equals(kv[0].Trim(), key.Trim(), StringComparison.OrdinalIgnoreCase)) { continue; }
            return string.Join("=", kv, 1, kv.Length - 1).Trim();
        }
        return "";
    }

    /// <summary>按 GameList 配置生成游戏切换按钮和类型筛选条；freeOnly 时只列出免积分游戏。</summary>
    private string GamesHtml(bool freeOnly, out string firstSrc, out string typeBar)
    {
        firstSrc = "";
        typeBar = "";
        string cfg = pbll.GetTicketGames();
        string typeMap = LearnSite.Common.PointConfig.Str("GameTypeMap", DefaultGameTypeMap);
        List<string> types = GameTypes();
        List<string> used = new List<string>();
        StringBuilder tabs = new StringBuilder();
        int n = 0;
        foreach (string part in (cfg == null ? "" : cfg).Split(';'))
        {
            if (part.Trim().Length == 0) { continue; }
            string[] kv = part.Split('|');
            string key = kv[0].Trim();
            string name = kv.Length > 1 ? kv[1].Trim() : key;
            if (LearnSite.Common.PointEngine.GameOff(key)) { continue; }
            if (freeOnly && !LearnSite.Common.PointEngine.GameFree(key)) { continue; }
            string url = GamePath(key);
            if (url.Length == 0) { continue; }
            string gtype = GameTypeOf(typeMap, key);
            if (n == 0) { firstSrc = url; }
            tabs.Append("<button type=\"button\" class=\"pg-tab").Append(n == 0 ? " active" : "")
                .Append("\" data-src=\"").Append(url).Append("\" data-gtype=\"").Append(HttpUtility.HtmlEncode(gtype)).Append("\">")
                .Append(HttpUtility.HtmlEncode(name)).Append("</button>");
            if (gtype.Length > 0)
            {
                bool has = false;
                for (int i = 0; i < used.Count; i++) { if (used[i] == gtype) { has = true; break; } }
                if (!has) { used.Add(gtype); }
            }
            n++;
        }

        if (n > 0)
        {
            StringBuilder tb = new StringBuilder();
            tb.Append("<button type=\"button\" class=\"pg-tchip on\" data-type=\"\">全部</button>");
            for (int i = 0; i < types.Count; i++)
            {
                bool has = false;
                for (int j = 0; j < used.Count; j++) { if (used[j] == types[i]) { has = true; break; } }
                if (!has) { continue; }
                tb.Append("<button type=\"button\" class=\"pg-tchip\" data-type=\"").Append(HttpUtility.HtmlEncode(types[i]))
                  .Append("\">").Append(HttpUtility.HtmlEncode(types[i])).Append("</button>");
            }
            typeBar = tb.ToString();
        }
        return tabs.ToString();
    }

    /// <summary>是否存在免积分开放的游戏。</summary>
    private bool HasFreeGame()
    {
        string cfg = pbll.GetTicketGames();
        foreach (string part in (cfg == null ? "" : cfg).Split(';'))
        {
            if (part.Trim().Length == 0) { continue; }
            string key = part.Split('|')[0].Trim();
            if (key.Length == 0) { continue; }
            if (LearnSite.Common.PointEngine.GameOff(key)) { continue; }
            if (LearnSite.Common.PointEngine.GameFree(key)) { return true; }
        }
        return false;
    }

    private void RenderStudent()
    {
        if (!cook.IsExist())
        {
            Response.Redirect("~/index.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }
        int sid = cook.Sid;
        List<LearnSite.Model.PointTicket> active = pbll.ActiveTickets(sid);
        List<LearnSite.Model.PointTicket> all = pbll.Tickets(sid, 8);

        // 卡券「使用」带 gid 进来：优先展示指定券
        int wantGid;
        if (int.TryParse(Request.QueryString["gid"], out wantGid) && wantGid > 0)
        {
            LearnSite.Model.PointTicket pick = null;
            foreach (LearnSite.Model.PointTicket t in active)
            {
                if (t.Gid == wantGid) { pick = t; break; }
            }
            if (pick != null)
            {
                active.Remove(pick);
                active.Insert(0, pick);
            }
            else { flash = "这张券已用完或已过期。"; flashOk = false; }
        }

        StringBuilder sb = new StringBuilder();
        if (active.Count > 0)
        {
            LearnSite.Model.PointTicket t = active[0];
            int totalSec = (int)Math.Max(1, Math.Round((t.EndAt - t.StartAt).TotalSeconds));
            int leftSec = (int)Math.Max(0, Math.Round((t.EndAt - DateTime.Now).TotalSeconds));

            sb.Append("<div class=\"pg-ticket\" id=\"ticket\">");
            sb.Append("<div class=\"lab\">⏳ 剩余可用时间</div>");
            sb.Append("<div class=\"time\" id=\"cd\">--:--</div>");
            sb.Append("<div class=\"sub\">到 ").Append(t.EndAt.ToString("HH:mm"))
              .Append(" 自动结束 · 兑换即生效，无需老师审核</div>");
            sb.Append("<div class=\"bar\"><i id=\"cdbar\" style=\"width:100%\"></i></div></div>");

            if (active.Count > 1)
            {
                sb.Append("<div style=\"margin:10px 0 0;font-size:12px;color:#64748b;font-weight:700;\">还有 ")
                  .Append((active.Count - 1).ToString()).Append(" 张券排队中</div>");
            }

            string firstSrc;
            string typeBar;
            string tabs = GamesHtml(false, out firstSrc, out typeBar);
            sb.Append("<div class=\"pg-card pg-game-card\" style=\"margin-top:12px;\">");
            sb.Append("<div class=\"pg-h\"><b><i style=\"background:#f59e0b\"></i>开始游戏</b>")
              .Append("<button type=\"button\" class=\"pg-btn blue\" id=\"gfs\" style=\"padding:6px 12px;font-size:11.5px;border:0;cursor:pointer;\">⛶ 全屏</button></div>");
            sb.Append("<div class=\"pg-types\" id=\"gtypes\">").Append(typeBar).Append("</div>");
            sb.Append("<div class=\"pg-tabs\" id=\"gtabs\">").Append(tabs).Append("</div>");
            sb.Append("<div class=\"pg-frame\" id=\"gwrap\"><iframe id=\"gframe\" src=\"").Append(firstSrc)
              .Append("\" allowfullscreen></iframe></div>");
            sb.Append("<div class=\"pg-only\">倒计时结束会自动锁定游戏；请在老师允许的课堂时间内使用。</div></div>");

            LitScript.Text = "<script>(function(){"
                + "var left=" + leftSec.ToString() + ",total=" + totalSec.ToString() + ";"
                + "var end=Date.now()+left*1000;var locked=false;"
                + "var el=document.getElementById('cd'),bar=document.getElementById('cdbar'),"
                + "tk=document.getElementById('ticket'),wrap=document.getElementById('gwrap'),f=document.getElementById('gframe');"
                + "function pad(n){return (n<10?'0':'')+n;}"
                + "function lock(){if(locked)return;locked=true;if(wrap)wrap.innerHTML='<div class=\"pg-lock\">⏰ 本次游戏时长已用完<br><a href=\"point.aspx?page=shop\">去积分商店兑换</a></div>';}"
                + "function tick(){var n=Math.round((end-Date.now())/1000);if(n<0)n=0;"
                + "if(el)el.textContent=Math.floor(n/60)+':'+pad(n%60);"
                + "if(bar)bar.style.width=Math.max(0,Math.min(100,n/total*100))+'%';"
                + "if(tk)tk.className=n<=60?'pg-ticket urgent':'pg-ticket';"
                + "if(n<=0){lock();clearInterval(timer);}}"
                + "var timer=null;tick();timer=setInterval(tick,1000);"
                + "var btns=document.querySelectorAll('#gtabs .pg-tab');"
                + "for(var i=0;i<btns.length;i++){btns[i].onclick=function(){if(locked)return;"
                + "for(var j=0;j<btns.length;j++)btns[j].className='pg-tab';"
                + "this.className='pg-tab active';var u=this.getAttribute('data-src');"
                + "if(f)f.src=u;};}"
                + "var chips=document.querySelectorAll('#gtypes .pg-tchip');"
                + "for(var c=0;c<chips.length;c++){chips[c].onclick=(function(chip){return function(){if(locked)return;"
                + "var t=chip.getAttribute('data-type')||'';"
                + "for(var q=0;q<chips.length;q++)chips[q].className='pg-tchip'+(chips[q]===chip?' on':'');"
                + "var first=null;"
                + "for(var j=0;j<btns.length;j++){var vis=(t===''||btns[j].getAttribute('data-gtype')===t);"
                + "btns[j].style.display=vis?'':'none';if(vis&&!first)first=btns[j];}"
                + "if(first){for(var k=0;k<btns.length;k++)btns[k].className='pg-tab';"
                + "first.className='pg-tab active';if(f)f.src=first.getAttribute('data-src');}"
                + "};})(chips[c]);}"
                + "var fs=document.getElementById('gfs');"
                + "if(fs)fs.onclick=function(){if(document.fullscreenElement){document.exitFullscreen();}"
                + "else if(wrap&&wrap.requestFullscreen){wrap.requestFullscreen();}};"
                // 锁定外层滚动：游戏内移动鼠标/点击不会带动外层滚动条
                + "document.documentElement.style.overflow='hidden';document.body.style.overflow='hidden';"
                + "function fit(){if(!wrap)return;"
                + "if(document.fullscreenElement===wrap){wrap.style.height='100vh';return;}"
                + "var t=wrap.getBoundingClientRect().top;var h=Math.max(320,window.innerHeight-t-10);wrap.style.height=h+'px';}"
                + "fit();window.addEventListener('resize',fit);"
                + "document.addEventListener('fullscreenchange',function(){setTimeout(fit,60);});"
                + "})();</script>";
        }
        else if (HasFreeGame())
        {
            string firstSrc;
            string typeBar;
            string tabs = GamesHtml(true, out firstSrc, out typeBar);
            sb.Append("<div class=\"pg-card pg-game-card\">");
            sb.Append("<div class=\"pg-h\"><b><i style=\"background:#22c55e\"></i>免积分游戏</b>")
              .Append("<button type=\"button\" class=\"pg-btn blue\" id=\"gfs\" style=\"padding:6px 12px;font-size:11.5px;border:0;cursor:pointer;\">⛶ 全屏</button></div>");
            sb.Append("<div class=\"pg-types\" id=\"gtypes\">").Append(typeBar).Append("</div>");
            sb.Append("<div class=\"pg-tabs\" id=\"gtabs\">").Append(tabs).Append("</div>");
            sb.Append("<div class=\"pg-frame\" id=\"gwrap\"><iframe id=\"gframe\" src=\"").Append(firstSrc)
              .Append("\" allowfullscreen></iframe></div>");
            sb.Append("<div class=\"pg-only\">这些游戏由老师设为免积分开放，无需兑换，不扣积分，也不占用游戏券时长。</div></div>");

            LitScript.Text = "<script>(function(){"
                + "var wrap=document.getElementById('gwrap'),f=document.getElementById('gframe');"
                + "var btns=document.querySelectorAll('#gtabs .pg-tab');"
                + "for(var i=0;i<btns.length;i++){btns[i].onclick=function(){"
                + "for(var j=0;j<btns.length;j++)btns[j].className='pg-tab';"
                + "this.className='pg-tab active';if(f)f.src=this.getAttribute('data-src');};}"
                + "var chips=document.querySelectorAll('#gtypes .pg-tchip');"
                + "for(var c=0;c<chips.length;c++){chips[c].onclick=(function(chip){return function(){"
                + "var t=chip.getAttribute('data-type')||'';"
                + "for(var q=0;q<chips.length;q++)chips[q].className='pg-tchip'+(chips[q]===chip?' on':'');"
                + "var first=null;"
                + "for(var j=0;j<btns.length;j++){var vis=(t===''||btns[j].getAttribute('data-gtype')===t);"
                + "btns[j].style.display=vis?'':'none';if(vis&&!first)first=btns[j];}"
                + "if(first){for(var k=0;k<btns.length;k++)btns[k].className='pg-tab';"
                + "first.className='pg-tab active';if(f)f.src=first.getAttribute('data-src');}"
                + "};})(chips[c]);}"
                + "var fs=document.getElementById('gfs');"
                + "if(fs)fs.onclick=function(){if(document.fullscreenElement){document.exitFullscreen();}"
                + "else if(wrap&&wrap.requestFullscreen){wrap.requestFullscreen();}};"
                + "document.documentElement.style.overflow='hidden';document.body.style.overflow='hidden';"
                + "function fit(){if(!wrap)return;"
                + "if(document.fullscreenElement===wrap){wrap.style.height='100vh';return;}"
                + "var t=wrap.getBoundingClientRect().top;var h=Math.max(320,window.innerHeight-t-10);wrap.style.height=h+'px';}"
                + "fit();window.addEventListener('resize',fit);"
                + "document.addEventListener('fullscreenchange',function(){setTimeout(fit,60);});"
                + "})();</script>";
        }
        else
        {
            sb.Append("<div class=\"pg-card\"><div class=\"pg-h\"><b><i></i>我的游戏券</b><span>当前没有可用的券</span></div>");
            sb.Append("<div class=\"pg-empty\">还没有游戏券，去积分商店用积分兑换一张吧</div>");
            sb.Append("<div style=\"text-align:center;padding-bottom:6px;\"><a class=\"pg-btn\" href=\"point.aspx?page=shop\">🛍️ 去积分商店</a></div>");
            sb.Append("<div class=\"pg-tip\" style=\"margin-top:14px;\">游戏时长券兑换后立即生效，无需老师审核；每节最多可兑 ")
              .Append(LearnSite.Common.PointEngine.IntCfg("GamePerSession", 2).ToString())
              .Append(" 次，单次 ").Append(LearnSite.Common.PointEngine.IntCfg("GameMinutes", 10).ToString())
              .Append(" 分钟。</div></div>");
        }

        // 有进行中的券时整页锁定为“全屏游戏”布局，不再显示记录，避免外层出现滚动条
        if (all.Count > 0 && active.Count == 0 && !HasFreeGame())
        {
            sb.Append("<div class=\"pg-card\"><div class=\"pg-h\"><b><i style=\"background:#f59e0b\"></i>使用记录</b><span>最近 8 条</span></div>");
            foreach (LearnSite.Model.PointTicket t in all)
            {
                string st = t.Status == 1 ? "使用中" : (t.Status == 2 ? "已结束" : "已作废");
                sb.Append("<div class=\"pg-row\"><span style=\"font-size:15px;\">🎮</span><span class=\"nm\">")
                  .Append(t.StartAt.ToString("MM-dd HH:mm")).Append(" - ").Append(t.EndAt.ToString("HH:mm"))
                  .Append("</span><span class=\"st").Append(t.Status == 1 ? "" : " off").Append("\">").Append(st)
                  .Append("</span></div>");
            }
            sb.Append("</div>");
        }

        LitStudent.Text = sb.ToString();
    }

    private void RenderTeacher()
    {
        string snum = (TxtSnum.Text == null ? "" : TxtSnum.Text.Trim());
        if (snum.Length == 0) { snum = (Request.QueryString["snum"] == null ? "" : Request.QueryString["snum"].Trim()); }

        StringBuilder sb = new StringBuilder();
        if (snum.Length == 0)
        {
            sb.Append("<div class=\"pg-card\"><div class=\"pg-empty\">输入学号后点「查询」，即可查看并核销该学生的游戏券</div></div>");
        }
        else
        {
            LearnSite.Model.Students stu = new LearnSite.BLL.Students().SnumGetModel(snum);
            if (stu == null)
            {
                sb.Append("<div class=\"pg-card\"><div class=\"pg-empty\">没有找到学号 ").Append(HttpUtility.HtmlEncode(snum)).Append(" 的学生</div></div>");
            }
            else
            {
                List<LearnSite.Model.PointTicket> active = pbll.ActiveTickets(stu.Sid);
                List<LearnSite.Model.PointTicket> all = pbll.Tickets(stu.Sid, 10);
                sb.Append("<div class=\"pg-card\"><div class=\"pg-h\"><b><i></i>")
                  .Append(HttpUtility.HtmlEncode(stu.Sname)).Append("</b><span>学号 ").Append(HttpUtility.HtmlEncode(stu.Snum))
                  .Append(" · ").Append(stu.Sgrade.GetValueOrDefault().ToString()).Append("年级")
                  .Append(stu.Sclass.GetValueOrDefault().ToString()).Append("班</span></div>");
                if (active.Count == 0)
                {
                    sb.Append("<div class=\"pg-empty\">当前没有使用中的游戏券</div>");
                }
                else
                {
                    foreach (LearnSite.Model.PointTicket t in active)
                    {
                        int left = (int)Math.Max(0, (t.EndAt - DateTime.Now).TotalMinutes);
                        sb.Append("<div class=\"pg-stu\"><span style=\"font-size:22px;\">🎮</span><div class=\"nm\"><b>游戏券 #")
                          .Append(t.Gid.ToString()).Append("</b><span>").Append(t.StartAt.ToString("HH:mm")).Append(" - ")
                          .Append(t.EndAt.ToString("HH:mm")).Append(" · 每节 ")
                          .Append(LearnSite.Common.PointEngine.IntCfg("GameMinutes", 10).ToString()).Append(" 分钟</span></div>")
                          .Append("<div class=\"tm\">剩 ").Append(left.ToString()).Append(" 分钟</div>")
                          .Append("<a class=\"pg-btn gray\" href=\"pointgame.aspx?snum=").Append(HttpUtility.UrlEncode(snum))
                          .Append("&end=").Append(t.Gid.ToString()).Append("\">结束使用</a></div>");
                    }
                }
                sb.Append("</div>");

                if (all.Count > 0)
                {
                    sb.Append("<div class=\"pg-card\"><div class=\"pg-h\"><b><i style=\"background:#f59e0b\"></i>最近券记录</b><span>最近 10 条</span></div>");
                    foreach (LearnSite.Model.PointTicket t in all)
                    {
                        string st = t.Status == 1 ? "使用中" : (t.Status == 2 ? "已结束" : "已作废");
                        sb.Append("<div class=\"pg-row\"><span style=\"font-size:15px;\">🎮</span><span class=\"nm\">")
                          .Append(t.StartAt.ToString("MM-dd HH:mm")).Append(" - ").Append(t.EndAt.ToString("HH:mm"))
                          .Append("</span><span class=\"st").Append(t.Status == 1 ? "" : " off").Append("\">").Append(st)
                          .Append("</span></div>");
                    }
                    sb.Append("</div>");
                }
            }
        }
        LitTeacherResult.Text = sb.ToString();
    }

    protected void BtnQuery_Click(object sender, EventArgs e)
    {
        string snum = (TxtSnum.Text == null ? "" : TxtSnum.Text.Trim());
        if (snum.Length == 0) { flash = "请输入学号"; flashOk = false; LitMsg.Text = "<div class=\"pg-msg err\">请输入学号</div>"; return; }
        TxtSnum.Text = snum;
        RenderTeacher();
    }

    protected void BtnGrant_Click(object sender, EventArgs e)
    {
        string snum = (TxtSnum.Text == null ? "" : TxtSnum.Text.Trim());
        if (snum.Length == 0) { flash = "请先输入学号"; flashOk = false; LitMsg.Text = "<div class=\"pg-msg err\">请先输入学号</div>"; return; }

        LearnSite.Model.Students stu = new LearnSite.BLL.Students().SnumGetModel(snum);
        if (stu == null) { flash = "没有找到该学号的学生"; flashOk = false; LitMsg.Text = "<div class=\"pg-msg err\">没有找到该学号的学生</div>"; return; }

        int minutes;
        if (!int.TryParse(TxtMinutes.Text, out minutes) || minutes <= 0 || minutes > 60) { minutes = 10; }

        int gid = pbll.GrantFreeTicket(stu.Sid, minutes,
            LearnSite.Common.CheckSession.ForClass(stu.Sgrade.GetValueOrDefault(), stu.Sclass.GetValueOrDefault()), "teacher");
        if (gid > 0)
        {
            flash = "已给 " + stu.Sname + " 补发 " + minutes.ToString() + " 分钟游戏券。";
            flashOk = true;
        }
        else { flash = "发放失败，请检查积分系统开关。"; flashOk = false; }
        LitMsg.Text = "<div class=\"pg-msg " + (flashOk ? "ok" : "err") + "\">" + HttpUtility.HtmlEncode(flash) + "</div>";
        TxtSnum.Text = snum;
        RenderTeacher();
    }
}
