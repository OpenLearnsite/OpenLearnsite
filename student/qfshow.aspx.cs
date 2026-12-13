using System;
using System.Collections.Generic;
using System.Text;
using System.Web;

/// <summary>
/// 学案「数据收集表」环节页（学生端）：套 student/Scm.master（学案导航 + 顶栏），
/// 正文 iframe 承载 student/qf.aspx 的整页输出。
///
/// 环节自评（右侧边栏）的出现条件 = 「本环节开启了自评」**且**「本人已提交本收集表」：
///   ① 老师在本环节开启了自评 —— GaugeTask.Tself（教师端 GaugeSetup 配置的那个开关）；
///   ② 本人已提交 —— QfData 里有 (Qid, Sid) 这一行。
/// 收集表的提交证据写在 QfData，**不写 MenuWorks**，所以不能沿用 GaugePanel 自带的
/// requireSubmit 判断（它查的是 MenuWorks）；这里自己判、判完调 BindReady。
/// 两个条件都满足之前，右侧边栏整块不渲染，正文占满整宽，页面上没有任何说明文字。
///
/// ⚠️ 本页只给学生用，门禁与 ware.aspx 完全一致。
/// 教师端对应的页面是 teacher/qfshow.aspx —— 教师身份绝不能进这里：
/// 套 Scm.master 时它会按学生 Cookie 取值，教师没有学生 Cookie →
/// 母版 Computer.TimePassed() 收到 null 会抛 ArgumentNullException。
/// 这里的 JudgeStudentCookies() 是 Response.Redirect(..., true)，会终止请求，
/// 母版因此不会执行，所以教师身份会被干净地弹回首页而不是报错。
/// </summary>
public partial class Student_qfshow : System.Web.UI.Page
{
    /// <summary>收集表在 ListMenu 里的类型编码（Lxid 存 qid），与 qfmanage / 教师端 qfshow 一致</summary>
    private const int QfLtype = 40;

    /// <summary>右侧边栏出现时正文的栅格跨度（与 ware.aspx 同构）</summary>
    private const string MainSpanNarrow = "lg:col-span-4 flex flex-col gap-6";

    /// <summary>右侧边栏不存在时正文占满整宽</summary>
    private const string MainSpanFull = "lg:col-span-5 flex flex-col gap-6";

    private readonly LearnSite.BLL.QfTask taskBll = new LearnSite.BLL.QfTask();

    private int Lid = 0;
    private int Cid = 0;
    private int Qid = 0;

    protected void Page_Load(object sender, EventArgs e)
    {
        // 默认没有自评栏：正文占满整宽（markup 里的初始 CssClass 与这里一致）
        ApplySideLayout(false);

        // ① 门禁：非学生身份回首页（判据与 ware.aspx 同）
        if (!LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            LearnSite.Common.CookieHelp.JudgeStudentCookies();
            return;
        }
        LearnSite.Common.CookieHelp.KickStudent();

        if (IsPostBack)
        {
            return;
        }

        // ② 参数：qid 优先，只有环节 lid 时按 Ltype=40 反查；反之补出 lid（环节绑定）
        Qid = ParsePositiveInt(Request.QueryString["qid"]);
        Lid = ParsePositiveInt(Request.QueryString["lid"]);
        if (Qid <= 0 && Lid > 0)
        {
            Qid = ResolveQidFromLid(Lid);
        }
        else if (Qid > 0 && Lid <= 0)
        {
            Lid = ResolveLidFromQid(Qid);
        }

        LearnSite.Model.QfTask task = Qid > 0 ? SafeGetTask(Qid) : null;
        if (task == null)
        {
            ShowNotice("收集表不存在或已被删除。");
            return;
        }

        // 「本次得分」：标题栏删掉后改成浮在收集表右上角的胶囊（没交过 / 支架没判分时不渲染）
        BindScore(task);

        // ③ 环节自评：开了自评 + 本人已提交，两个条件都满足才渲染右栏
        BindGauge();

        // ④ 学生收集页
        if (!LearnSite.Common.QfTemplateHelper.H5Exists(Qid, task.Qcid))
        {
            ShowNotice("老师还没有为这个收集表上传学生收集页，请稍后再试。");
            return;
        }

        string url = ResolveUrl("~/student/qf.aspx") + "?qid=" + Qid;
        // 高度先给 CSS 兜底值（顶栏 56 + 导航条 52 + 导航条下摘要条 10），
        // 页面底部那段脚本再按实测位置覆盖成精确值（见 qfshow.aspx）。
        LitFrame.Text = "<iframe id=\"qfframe\" src=\"" + HttpUtility.HtmlAttributeEncode(url)
            + "\" title=\"数据收集\" style=\"width:100%;height:calc(100vh - 118px);min-height:420px;border:none;display:block;\"></iframe>";
        PhFrame.Visible = true;
        PhNotice.Visible = false;
    }

    /// <summary>
    /// 环节自评右侧边栏。
    ///
    /// 只有「本环节开启了自评」且「本人已提交本收集表」同时成立才渲染。
    /// 教师用「模拟学生」预览时不受提交条件限制（与 GaugePanel 的既有惯例一致，
    /// 否则教师永远看不到这一块的效果）。
    ///
    /// 已提交判断只认 QfData —— 收集表不写 MenuWorks，控件自带的那套判断在这里永远为假。
    /// 开了自评但还没交的学生挂一段轮询：交完自动整页重载，右栏随之出现。
    /// </summary>
    private void BindGauge()
    {
        if (Lid <= 0)
        {
            return;
        }

        // ① 老师在本环节开启了自评吗
        if (!IsSelfGaugeOn(Lid))
        {
            return;
        }

        bool preview = ctlGauge.IsPreviewStudent;
        if (!preview && !HasSubmitted())
        {
            LitPoll.Text = BuildPollScript();
            return;
        }

        Cid = ResolveCid(Lid);
        ctlGauge.BindReady(Lid, Cid, Qid);
        ApplySideLayout(true);
    }

    /// <summary>右栏显隐 + 正文栅格跨度一起切</summary>
    private void ApplySideLayout(bool visible)
    {
        PanelSide.Visible = visible;
        PanelMain.CssClass = visible ? MainSpanNarrow : MainSpanFull;
    }

    /// <summary>本环节是否在教师端开启了「学生自评」（GaugeTask.Tself）</summary>
    private static bool IsSelfGaugeOn(int lid)
    {
        try
        {
            LearnSite.Model.GaugeTask task = new LearnSite.BLL.GaugeTask().GetModelByLid(lid);
            return task != null && task.Tself.HasValue && task.Tself.Value;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>本人是否已提交本收集表（QfData 有该生该收集表的记录）</summary>
    private bool HasSubmitted()
    {
        if (Qid <= 0)
        {
            return false;
        }

        try
        {
            LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
            if (!cook.IsExist() || cook.Sid <= 0)
            {
                return false;
            }
            return new LearnSite.BLL.QfData().GetModelByQidSid(Qid, cook.Sid) != null;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// 「本次得分」胶囊。
    ///
    /// v40 起标题栏已删，这里输出的是一枚**绝对定位的浮点胶囊**，浮在收集表右上角
    /// （样式在 qfshow.aspx 的 HeadContent 里，`pointer-events:none` 所以不挡表单按钮）。
    ///
    /// 分数不是支架额外传给我们的，而是**提交时服务端自己从支架的 JSON 里解析出来的**
    /// （现行支架顶层带 score.total，见 <see cref="LearnSite.Common.QfScore"/>），
    /// 落库在 QfData.Dscore / Dfull。所以这里只读库，不再解析一遍。
    ///
    /// 没提交过、或支架没判分（Dscore 为 NULL —— 老支架是扁平键、压根没有 score 对象）
    /// ⇒ 整块不输出，页面上不留空位。满分：本人快照优先（老师日后改满分不追改历史），
    /// 没有就退回表级配置（由 Page_Load 把已验证过的 task 传进来，不额外查库）。
    /// </summary>
    private void BindScore(LearnSite.Model.QfTask task)
    {
        LitScore.Text = "";
        if (Qid <= 0)
        {
            return;
        }

        try
        {
            LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
            if (!cook.IsExist() || cook.Sid <= 0)
            {
                return;
            }

            LearnSite.Model.QfData mine = new LearnSite.BLL.QfData().GetModelByQidSid(Qid, cook.Sid);
            if (mine == null || !mine.Dscore.HasValue)
            {
                return;
            }

            int full = mine.Dfull;
            if (full <= 0 && task != null)
            {
                full = task.Qfull;
            }

            StringBuilder sb = new StringBuilder();
            sb.Append("<div class=\"qf-score-float\">");
            sb.Append("<span class=\"k\">本次得分</span>");
            // 教师端「分数/等级」开关（Room.Rlevel）开启时用等第显示，否则显示原始分值
            bool useLevel = new LearnSite.BLL.Room().GetRlevel(cook.Sgrade, cook.Sclass);
            if (useLevel)
            {
                sb.Append("<b>").Append(LearnSite.BLL.QfData.ScoreGradeText(mine.Dscore.Value)).Append("</b>");
            }
            else
            {
                sb.Append("<b>").Append(mine.Dscore.Value).Append("</b>");
                if (full > 0)
                {
                    sb.Append("<i>/ ").Append(full).Append("</i>");
                }
            }
            sb.Append("</div>");
            LitScore.Text = sb.ToString();
        }
        catch
        {
            LitScore.Text = "";
        }
    }

    /// <summary>环节所在的学案 Cid（自评记录要带这个）</summary>
    private static int ResolveCid(int lid)
    {
        try
        {
            LearnSite.Model.ListMenu menu = new LearnSite.BLL.ListMenu().GetModel(lid);
            return menu == null || !menu.Lcid.HasValue ? 0 : menu.Lcid.Value;
        }
        catch
        {
            return 0;
        }
    }

    /// <summary>
    /// 提交后自动把自评栏带出来：学生是在 iframe 里提交的，父页收不到任何通知。
    /// 这里轮询 qfc.ashx?scope=mine（同源 XHR 自带 Cookie），一旦出现提交记录就整页重载。
    ///
    /// 之所以不用事件钩子（postMessage / 包装 QF.post）：学生收集页是老师自己上传的任意
    /// HTML，可以完全不引 js/qf-client.js 而自己写 fetch —— 只有轮询不依赖它。
    /// 标签页切到后台时不轮询，切回来立刻补一次。
    /// </summary>
    private string BuildPollScript()
    {
        string url = ResolveUrl("~/student/qfc.ashx") + "?qid=" + Qid + "&scope=mine";
        StringBuilder sb = new StringBuilder();
        sb.Append("<script type=\"text/javascript\">\n");
        sb.Append("(function () {\n");
        sb.Append("  var url = \"").Append(url).Append("\";\n");
        sb.Append("  var busy = false;\n");
        sb.Append("  function ask() {\n");
        sb.Append("    if (busy) { return; }\n");
        sb.Append("    busy = true;\n");
        sb.Append("    var xhr = new XMLHttpRequest();\n");
        sb.Append("    xhr.open(\"GET\", url, true);\n");
        sb.Append("    xhr.onreadystatechange = function () {\n");
        sb.Append("      if (xhr.readyState !== 4) { return; }\n");
        sb.Append("      busy = false;\n");
        sb.Append("      if (xhr.status < 200 || xhr.status >= 300) { return; }\n");
        sb.Append("      var res = null;\n");
        sb.Append("      try { res = JSON.parse(xhr.responseText || \"\"); } catch (e) { return; }\n");
        sb.Append("      if (res && res.success && res.mine) { window.location.reload(); }\n");
        sb.Append("    };\n");
        sb.Append("    try { xhr.send(null); } catch (e) { busy = false; }\n");
        sb.Append("  }\n");
        sb.Append("  setInterval(function () { if (!document.hidden) { ask(); } }, 4000);\n");
        sb.Append("  document.addEventListener(\"visibilitychange\", function () { if (!document.hidden) { ask(); } });\n");
        sb.Append("})();\n");
        sb.Append("</script>\n");
        return sb.ToString();
    }

    private void ShowNotice(string message)
    {
        PhFrame.Visible = false;
        PhNotice.Visible = true;
        LabelNotice.Text = HttpUtility.HtmlEncode(message);
    }

    /// <summary>环节链接只带 lid 时，从 ListMenu.Lxid 取收集表 id</summary>
    private int ResolveQidFromLid(int lid)
    {
        if (lid <= 0)
        {
            return 0;
        }

        try
        {
            LearnSite.Model.ListMenu menu = new LearnSite.BLL.ListMenu().GetModel(lid);
            return menu == null ? 0 : (menu.Lxid ?? 0);
        }
        catch
        {
            return 0;
        }
    }

    /// <summary>
    /// 只有 qid 时按「收集表绑定的学案 + Ltype=40 + qid」反查环节 Lid，
    /// 口径与 GaugeSetup.ResolveLid 相同。查不到就不显示自评卡片（页面本身照常）。
    /// </summary>
    private int ResolveLidFromQid(int qid)
    {
        LearnSite.Model.QfTask task = SafeGetTask(qid);
        if (task == null || task.Qcid <= 0)
        {
            return 0;
        }

        try
        {
            List<LearnSite.Model.ListMenu> list = new LearnSite.BLL.ListMenu()
                .GetModelList("Lcid=" + task.Qcid + " and Ltype=" + QfLtype + " and Lxid=" + qid);
            if (list != null && list.Count > 0)
            {
                return list[0].Lid;
            }
        }
        catch
        {
            // 查不到就当作未绑定环节
        }
        return 0;
    }

    private LearnSite.Model.QfTask SafeGetTask(int qid)
    {
        try
        {
            return taskBll.GetModel(qid);
        }
        catch
        {
            return null;
        }
    }

    private static int ParsePositiveInt(string value)
    {
        int parsed;
        return int.TryParse(value, out parsed) && parsed > 0 ? parsed : 0;
    }
}
