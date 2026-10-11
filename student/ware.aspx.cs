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
            Id = Cid + "-" + Mid + "-" + Lid;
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
        if (string.IsNullOrEmpty(url))
            return url;

        Match m = Regex.Match(url, @"(^|[\\/])qf(\d+)\.html($|[?#])", RegexOptions.IgnoreCase);
        if (!m.Success)
            return url;

        int qid;
        if (!int.TryParse(m.Groups[2].Value, out qid) || qid <= 0)
            return url;

        LearnSite.Model.QfTask task = new LearnSite.BLL.QfTask().GetModel(qid);
        if (task == null || task.Qcid <= 0 || task.Qcid.ToString() != cid)
            return url;

        return ResolveUrl("~/student/qf.aspx") + "?qid=" + qid;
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
