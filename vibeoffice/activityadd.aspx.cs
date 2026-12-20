using System;
using System.Web;
using System.Web.UI;

/// <summary>
/// 新增「在线 Office」活动（Ltype=45）：建一条 Mission + 一条 ListMenu
/// 不改平台核心流程，只是新增一种活动类型，学生端由 program.aspx 打开 vibeoffice/open.aspx
/// </summary>
public partial class vibeoffice_activityadd : System.Web.UI.Page
{
    protected string InitialContent = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        if (Master != null)
        {
            Master.Page.Title = LearnSite.Common.CookieHelp.SetMainPageTitle() + "新增在线 Office 活动";
        }
        if (IsPostBack)
        {
            InitialContent = GetPostedContent();
            if (InitialContent.Length > 0) TextContent.Text = InitialContent;
            return;
        }

        int mcid = GetMcid();
        if (mcid <= 0)
        {
            ShowMsg("缺少学案编号，请从学案显示页的「在线Office」进入。");
            BtnSave.Enabled = false;
            return;
        }
        LinkCancel.NavigateUrl = "~/teacher/courseshow.aspx?cid=" + mcid;
        if (string.IsNullOrEmpty(TextTitle.Text)) TextTitle.Text = "在线文档";
    }

    protected string myCid()
    {
        int mcid = GetMcid();
        return mcid > 0 ? mcid.ToString() : "";
    }

    protected void BtnSave_Click(object sender, EventArgs e)
    {
        int mcid = GetMcid();
        if (mcid <= 0)
        {
            ShowMsg("缺少学案编号。");
            return;
        }

        string title = (TextTitle.Text ?? "").Trim();
        if (title.Length == 0)
        {
            ShowMsg("活动标题不能为空。");
            return;
        }

        string app = NormalizeApp(DDLApp.SelectedValue);

        // 活动说明来自富文本编辑器（KindEditor / WangEditor / Vditor），由 syncContent 同步到 editorContentPayload
        string content = GetPostedContent().Trim();
        InitialContent = content;
        string html = HttpUtility.HtmlEncode(content);

        try
        {
            LearnSite.BLL.ListMenu lbll = new LearnSite.BLL.ListMenu();
            int maxSort = lbll.GetMaxLsort(mcid) + 1;

            LearnSite.Model.Mission mission = new LearnSite.Model.Mission();
            mission.Mcid = mcid;
            mission.Mtitle = HttpUtility.HtmlEncode(title);
            mission.Msort = maxSort;
            mission.Mupload = false;
            mission.Mcategory = 1; // 无作业提交
            mission.Mexample = "/vibeoffice/open.aspx?app=" + app;
            mission.Microworld = false;
            mission.Mpublish = CheckPublish.Checked;
            mission.Mcontent = html;
            mission.Mfiletype = app;
            mission.Mdate = DateTime.Now;
            mission.Mhit = 0;
            mission.Mgroup = false;
            mission.Mgid = 0;
            int mid = new LearnSite.BLL.Mission().Add(mission);

            LearnSite.Model.ListMenu lmodel = new LearnSite.Model.ListMenu();
            lmodel.Lcid = mcid;
            lmodel.Lshow = CheckPublish.Checked;
            lmodel.Lsort = maxSort;
            lmodel.Ltitle = title;
            lmodel.Ltype = 45;
            lmodel.Lxid = mid;
            lbll.Add(lmodel);

            Response.Redirect("~/teacher/courseshow.aspx?cid=" + mcid, false);
        }
        catch (Exception ex)
        {
            ShowMsg("创建失败：" + ex.Message);
        }
    }

    private int GetMcid()
    {
        int id;
        if (Request.QueryString["mcid"] != null && int.TryParse(Request.QueryString["mcid"].Trim(), out id) && id > 0) return id;
        return 0;
    }

    private string GetPostedContent()
    {
        string payload = Request.Form["editorContentPayload"];
        if (!string.IsNullOrWhiteSpace(payload)) return payload;
        string textarea = Request.Form["textareaItem"];
        if (!string.IsNullOrEmpty(textarea)) return textarea;
        return TextContent.Text ?? "";
    }

    private void ShowMsg(string message)
    {
        LabelMsg.Visible = true;
        LabelMsg.Text = HttpUtility.HtmlEncode(message);
        string toastMessage = HttpUtility.JavaScriptStringEncode(message);
        string toastScript = "window.setTimeout(function(){if(window.showToast){window.showToast('" + toastMessage + "', 'error');}}, 0);";
        ClientScript.RegisterStartupScript(GetType(), "vibeoffice-add-msg", toastScript, true);
    }

    private static string NormalizeApp(string value)
    {
        switch ((value == null ? "" : value.Trim().ToLowerInvariant()))
        {
            case "ledger":
                return "ledger";
            case "lectern":
                return "lectern";
            default:
                return "quire";
        }
    }

    private static int ParseInt(string value)
    {
        int result;
        if (!string.IsNullOrEmpty(value) && int.TryParse(value.Trim(), out result) && result > 0) return result;
        return 0;
    }
}
