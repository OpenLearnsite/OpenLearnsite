using System;
using System.Web;
using System.Web.UI;

/// <summary>
/// 教师端「数据收集表」环节页：在学案详情里点收集表环节进来。
/// 与其它环节的显示页（wareshow.aspx / txtformshow.aspx …）同一套结构：
///   hero 标题 + 信息面板 + 内容预览，
/// 另外把「环节自评」（GaugeSetup 控件）搬进来 —— 收集表环节此前没有任何自评配置入口，
/// 学生端也就没有可填的自评卡片。
///
/// 参数：mcid=学案 Cid，mid=qid（ListMenu.Lxid），lid=ListMenu.Lid（可选，优先使用）；
///       兼容直接传 qid。
///
/// ⚠️ 本页是教师页，绝不能套学生母版（student/Scm.master）：
/// 那一支把教师身份当学生读，会在母版 Computer.TimePassed() 上抛
/// ArgumentNullException（学生 Cookie 不存在 → LoginTime 为 null）。
/// 学生端对应页面是 student/qfshow.aspx，两者不要互相跳转。
/// </summary>
public partial class teacher_qfshow : System.Web.UI.Page
{
    /// <summary>收集表在 ListMenu 里的类型编码（Lxid 存 qid），与 qfmanage / courseshow 一致</summary>
    private const int QfLtype = 40;

    /// <summary>iframe 预览地址（学生收集页整页版 student/qf.aspx）</summary>
    protected string FrameUrl = "";

    private readonly LearnSite.BLL.QfTask taskBll = new LearnSite.BLL.QfTask();

    private int Cid = 0;
    private int Qid = 0;

    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        Master.Page.Title = LearnSite.Common.CookieHelp.SetMainPageTitle() + "数据收集表";

        Cid = ParsePositiveInt(Request.QueryString["mcid"]);
        Qid = ParsePositiveInt(Request.QueryString["mid"]);
        if (Qid <= 0)
        {
            Qid = ParsePositiveInt(Request.QueryString["qid"]);
        }

        if (!IsPostBack)
        {
            if (Cid <= 0 || Qid <= 0)
            {
                Response.Redirect("~/teacher/course.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            ShowQf();
        }
    }

    /// <summary>填标题、信息面板、自评控件与预览 iframe</summary>
    private void ShowQf()
    {
        LearnSite.Model.QfTask task = null;
        try
        {
            task = taskBll.GetModel(Qid);
        }
        catch
        {
            task = null;
        }

        bool owned = false;
        try
        {
            owned = task != null && taskBll.IsOwner(Qid, new LearnSite.Model.TeaCook().Hid);
        }
        catch
        {
            owned = false;
        }

        if (!owned)
        {
            // 与 qfmanage.aspx 同一口径：不是自己的收集表就不给看
            LabelQtitle.Text = "收集表不可用";
            PanelGauge.Visible = false;
            LabelNotice.Text = task == null
                ? "收集表不存在或已被删除。"
                : "该收集表不属于当前教师账号，无法查看。";
            PhFrame.Visible = false;
            PhNotice.Visible = true;
            return;
        }

        LabelQtitle.Text = HttpUtility.HtmlEncode(
            string.IsNullOrEmpty(task.Qtitle) ? "未命名收集表" : task.Qtitle);
        LabelQdate.Text = task.Qdate.ToString("yyyy-MM-dd HH:mm");
        LabelQstate.Text = task.Qpublish == 1 ? "已停止收集" : "开放收集";
        LabelH5.Text = LearnSite.Common.QfTemplateHelper.H5Exists(Qid, task.Qcid) ? "已上传" : "未上传";
        LabelDash.Text = LearnSite.Common.QfTemplateHelper.DashExists(Qid, task.Qcid) ? "已上传" : "未上传";

        // 环节绑定：没挂进学案导航（没有 ListMenu 行）时，自评配置没有可写入的 Lid
        int lid = ResolveLid();
        LabelBind.Text = lid > 0 ? "已加入学案环节" : "未加入学案环节";
        if (lid > 0)
        {
            ctlGauge.LoadFrom(lid);
        }
        else
        {
            BtnSaveGauge.Enabled = false;
            LitGaugeMsg.Text = "<span class=\"qf-show-msg is-warn\">这个收集表还没有作为环节加入学案，"
                + "自评设置无法保存。请先在「学案编辑」里把它添加为环节。</span>";
        }

        // 与其它环节显示页一致：跳「学生自评查看」汇总页
        LinkGauge.NavigateUrl = ResolveUrl("~/teacher/gaugeshow.aspx?cid=" + Cid);

        if (LearnSite.Common.QfTemplateHelper.H5Exists(Qid, task.Qcid))
        {
            FrameUrl = HttpUtility.HtmlAttributeEncode(ResolveUrl("~/student/qf.aspx") + "?qid=" + Qid);
            PhFrame.Visible = true;
            PhNotice.Visible = false;
        }
        else
        {
            PhFrame.Visible = false;
            PhNotice.Visible = true;
            LabelNotice.Text = "老师还没有为这个收集表上传学生收集页，先在「编辑收集表」里上传后再预览。";
        }
    }

    /// <summary>
    /// 定位本环节在 ListMenu 里的 Lid：
    /// 优先用 URL 里的 lid（courseshow.aspx 会带过来），
    /// 没有再按「学案 + Ltype=40 + qid」反查 —— 与 GaugeSetup.ResolveLid 同一口径。
    /// </summary>
    private int ResolveLid()
    {
        int lid = ParsePositiveInt(Request.QueryString["lid"]);
        if (lid > 0)
        {
            return lid;
        }
        return ctlGauge.ResolveLid(Cid, QfLtype, Qid);
    }

    protected void BtnSaveGauge_Click(object sender, EventArgs e)
    {
        int lid = ResolveLid();
        if (lid <= 0)
        {
            LitGaugeMsg.Text = "<span class=\"qf-show-msg is-warn\">这个收集表还没有作为环节加入学案，自评设置无法保存。</span>";
            return;
        }

        ctlGauge.SaveTo(lid, Cid, QfLtype, Qid);
        LitGaugeMsg.Text = ctlGauge.SelfOn
            ? "<span class=\"qf-show-msg is-ok\">自评设置已保存（已开启）。</span>"
            : "<span class=\"qf-show-msg is-ok\">自评设置已保存（已关闭，本环节不再出现自评卡片）。</span>";
    }

    protected void BtnEdit_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/teacher/qfmanage.aspx?qid=" + Qid, false);
        Context.ApplicationInstance.CompleteRequest();
    }

    protected void BtnReturnSmall_Click(object sender, EventArgs e)
    {
        string url = "~/teacher/courseshow.aspx?cid=" + Cid;
        if (Request.QueryString["cold"] != null)
        {
            url = url + "&cold=T";
        }
        Response.Redirect(url, false);
        Context.ApplicationInstance.CompleteRequest();
    }

    private static int ParsePositiveInt(string value)
    {
        int parsed;
        return int.TryParse(value, out parsed) && parsed > 0 ? parsed : 0;
    }
}
