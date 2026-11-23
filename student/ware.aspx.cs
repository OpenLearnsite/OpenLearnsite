using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Student_ware : System.Web.UI.Page
{
    LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
    protected string WareUrl = "";
    protected string Id = "";

    // 积分：网页课件学习达标上报（令牌一次性，阈值由 PointConfig 控制）
    protected string LidVal = "0";
    protected string PageToken = "";
    protected int WareNeedSeconds = 180;
    protected int WareNeedOps = 10;

    /// <summary>完成方式是否为「数据收集」（课件 Mdatacollect=1）</summary>
    protected bool IsCollectMode = false;
    /// <summary>数据收集模式下该学生是否已在收集页提交</summary>
    protected bool HasSubmitted = false;
    /// <summary>数据收集模式下绑定的收集页地址</summary>
    protected string CollectPageUrl = "";
    /// <summary>数据收集模式下给学生的状态提示</summary>
    protected string CollectTip = "";


    protected void Page_Load(object sender, EventArgs e)
    {
        if (LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            if (Request.QueryString["lid"] != null)
            {
                LearnSite.Common.CookieHelp.KickStudent();
                if (!IsPostBack)
                {
                    ShowMission();
                }
            }
        }
        else
        {
            LearnSite.Common.CookieHelp.JudgeStudentCookies();
        }
    }

    private void ShowMission()
    {
        string Lid = Request.QueryString["lid"].ToString();
        if (LearnSite.Common.WordProcess.IsNum(Lid))
        {
            LearnSite.BLL.ListMenu lbll = new LearnSite.BLL.ListMenu();
            LearnSite.Model.ListMenu lmodel = new LearnSite.Model.ListMenu();
            lmodel = lbll.GetModel(Int32.Parse(Lid));

            string Cid = lmodel.Lcid.ToString();
            string Mid = lmodel.Lxid.ToString();
            int Lidnum = Int32.Parse(Lid);
            Id = Cid + "-" + Mid + "-" + Lid;
            LidVal = Lid;
            PageToken = Guid.NewGuid().ToString("N");
            WareNeedSeconds = LearnSite.Common.PointEngine.IntCfg("WareStudySeconds", 180);
            WareNeedOps = LearnSite.Common.PointEngine.IntCfg("WareStudyOps", 10);
            if (Session != null) { Session["PointWare_" + PageToken] = DateTime.Now; }
            int mill = DateTime.Now.Millisecond;
            LearnSite.Model.Mission model = new LearnSite.Model.Mission();
            LearnSite.BLL.Mission mn = new LearnSite.BLL.Mission();
            model = mn.GetModel(Int32.Parse(Mid));
            if (model != null)
            {
                LabelMtitle.Text = model.Mtitle;
                if (!String.IsNullOrEmpty(model.Mback))
                {
                    WareUrl = AppendRuntimeLocator(model.Mback, Lid, Mid);
                    // Mback 指向本学案收集表的学生收集页（~/store/{学案id}/qf{qid}.html）时，
                    // 必须改走 qf.aspx：直接打开静态文件不会注入 QF_ID/QF_ME，
                    // H5 里的 qf-client.js 拿不到收集表 id 和学生信息（表现为“信息缺失”）。
                    WareUrl = RouteQfCollectionPage(WareUrl, Cid);
                }

                // 数据收集模式：不点「保存」，以在收集页提交数据作为完成课堂活动任务
                if (model.Mdatacollect)
                {
                    IsCollectMode = true;
                    HandleDataCollectMode(model, Cid, Lidnum);
                }
            }
            LearnSite.BLL.Works bll = new LearnSite.BLL.Works();
            LearnSite.Model.Works work = new LearnSite.Model.Works();
            string Snum = cook.Snum;
            work = bll.GetModelByStu(Int32.Parse(Mid), Snum);
            if (work != null)
            {
                string Wthumbnail = work.Wthumbnail;
                if (!string.IsNullOrEmpty(Wthumbnail))
                {
                    Thumbnail.ImageUrl = Wthumbnail + "?temp=" + DateTime.Now.Millisecond.ToString();
                }
                else
                {
                    Thumbnail.ImageUrl = "~/images/finished.png";
                }
            }

            // 环节自评：保存作品后（MenuWorks 有记录）才在右边栏出现
            if (LearnSite.Common.WordProcess.IsNum(Lid)
                && LearnSite.Common.WordProcess.IsNum(Cid)
                && LearnSite.Common.WordProcess.IsNum(Mid))
            {
                ctlGauge.Bind(Int32.Parse(Lid), Int32.Parse(Cid), Int32.Parse(Mid), true);
            }

        }
    }

    /// <summary>
    /// 识别 url 是否为本学案某张收集表的学生收集页（文件名固定为 qf{qid}.html，
    /// 由 QfTemplateHelper 保存在 ~/store/{学案id}/ 下）。是则返回 qf.aspx 地址，
    /// 由该页完成鉴权与 QF_ID/QF_ME 注入；不是则原样返回。
    /// 仅当数据库里确有该收集表且绑定的就是本学案才改写，避免误伤同名普通课件。
    /// </summary>
    private string RouteQfCollectionPage(string url, string cid)
    {
        int qid = ResolveCollectQid(url, cid);
        if (qid <= 0)
            return url;

        return ResolveUrl("~/student/qf.aspx") + "?qid=" + qid;
    }

    /// <summary>
    /// 从课件首页地址里识别绑定的收集表 id：文件名须为 qf{qid}.html，
    /// 且该收集表确实存在并绑定到本学案（避免误伤同名普通课件）。识别不到返回 0。
    /// </summary>
    private int ResolveCollectQid(string url, string cid)
    {
        if (string.IsNullOrEmpty(url))
            return 0;

        Match m = Regex.Match(url, @"(^|[\\/])qf(\d+)\.html($|[?#])", RegexOptions.IgnoreCase);
        if (!m.Success)
            return 0;

        int qid;
        if (!int.TryParse(m.Groups[2].Value, out qid) || qid <= 0)
            return 0;

        LearnSite.Model.QfTask task = new LearnSite.BLL.QfTask().GetModel(qid);
        if (task == null || task.Qcid <= 0 || task.Qcid.ToString() != cid)
            return 0;

        return qid;
    }

    /// <summary>
    /// 数据收集模式：课件首页绑定收集页 qf{qid}.html 时，学生在收集页提交数据即算完成课堂活动任务。
    /// 本页不再需要点「保存」；此处检测是否已提交，已提交则补齐课堂活动完成记录（MenuWorks），
    /// 使学生导航显示为「已完成」，并给出状态提示。
    /// </summary>
    private void HandleDataCollectMode(LearnSite.Model.Mission model, string cid, int lid)
    {
        int qid = ResolveCollectQid(model.Mback, cid);
        if (qid <= 0)
        {
            CollectTip = "本课件为数据收集模式，但未识别到绑定的收集页（课件首页应为 qf收集表编号.html）。";
            return;
        }

        CollectPageUrl = ResolveUrl("~/student/qf.aspx") + "?qid=" + qid;

        LearnSite.Model.QfData mine = new LearnSite.BLL.QfData().GetModelByQidSid(qid, cook.Sid);
        if (mine == null)
        {
            CollectTip = "尚未提交：请在上方收集页填写并提交，提交后即算完成本活动。";
            return;
        }

        HasSubmitted = true;
        CollectTip = mine.Dtime == DateTime.MinValue
            ? "已提交，完成课堂活动任务。"
            : "已提交，完成课堂活动任务（" + mine.Dtime.ToString("yyyy-MM-dd HH:mm:ss") + "）。";

        // 登记课堂活动完成记录，使导航显示「已完成」（与普通模式点「保存」后一致）
        LearnSite.BLL.MenuWorks kbll = new LearnSite.BLL.MenuWorks();
        if (cook.Sid > 0 && lid > 0 && !kbll.Exists(cook.Sid, lid))
        {
            DateTime loginTime;
            if (!DateTime.TryParse(cook.LoginTime, out loginTime))
                loginTime = DateTime.Now;

            LearnSite.Model.MenuWorks kmodel = new LearnSite.Model.MenuWorks();
            kmodel.Ksid = cook.Sid;
            kmodel.Klid = lid;
            kmodel.Ktime = LearnSite.Common.Computer.GoneMinute(loginTime, DateTime.Now);
            kmodel.Kseconds = Int32.Parse(LearnSite.Common.Computer.Datagone(loginTime, DateTime.Now));
            kmodel.Kcheck = false;
            kbll.EnsureCompletion(kmodel);
        }
    }

    private static string AppendRuntimeLocator(string url, string lid, string mid)
    {
        if (string.IsNullOrEmpty(url))
        {
            return string.Empty;
        }

        string result = url;
        if (result.IndexOf("lid=", StringComparison.OrdinalIgnoreCase) < 0 && !string.IsNullOrEmpty(lid))
        {
            result += (result.Contains("?") ? "&" : "?") + "lid=" + HttpUtility.UrlEncode(lid);
        }

        if (result.IndexOf("mid=", StringComparison.OrdinalIgnoreCase) < 0 && !string.IsNullOrEmpty(mid))
        {
            result += (result.Contains("?") ? "&" : "?") + "mid=" + HttpUtility.UrlEncode(mid);
        }

        return result;
    }

}
