using System;
using System.Web;
using System.Web.UI;

/// <summary>
/// 编辑「在线 Office」活动（Ltype=45）：更新 Mission 的标题/说明/编辑器类型/主题/协作开关
/// </summary>
public partial class vibeoffice_activityedit : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        if (!IsPostBack)
        {
            if (Lid <= 0 || Mid <= 0)
            {
                ShowMsg("缺少活动参数。");
                BtnSave.Enabled = false;
                return;
            }

            LearnSite.Model.ListMenu lmodel = new LearnSite.BLL.ListMenu().GetModel(Lid);
            if (lmodel == null || !lmodel.Ltype.HasValue || lmodel.Ltype.Value != 45)
            {
                ShowMsg("这不是在线 Office 活动。");
                BtnSave.Enabled = false;
                return;
            }

            int cid = Mcid > 0 ? Mcid : Convert.ToInt32(lmodel.Lcid);
            LinkCancel.NavigateUrl = "~/teacher/courseshow.aspx?cid=" + cid;

            LearnSite.Model.Mission mission = new LearnSite.BLL.Mission().GetModel(Mid);
            if (mission == null)
            {
                ShowMsg("活动不存在。");
                BtnSave.Enabled = false;
                return;
            }

            TextTitle.Text = HttpUtility.HtmlDecode(mission.Mtitle == null ? "" : mission.Mtitle);
            string content = HttpUtility.HtmlDecode(mission.Mcontent == null ? "" : mission.Mcontent);
            content = content.Replace("<br/>", "\n").Replace("<br />", "\n").Replace("<br>", "\n");
            TextContent.Text = content.Trim();
            SelectApp(ResolveApp(mission));
            SelectTheme(ResolveTheme(mission));
            CheckCoop.Checked = QueryValue(mission.Mexample, "coop") == "1";
            CheckPublish.Checked = mission.Mpublish;
            ShowTpl();
        }

        LinkCoopView.Visible = CheckCoop.Checked;
        if (Lid > 0) LinkCoopView.NavigateUrl = "coopview.aspx?lid=" + Lid;
    }

    protected void BtnSave_Click(object sender, EventArgs e)
    {
        if (Lid <= 0 || Mid <= 0)
        {
            ShowMsg("缺少活动参数。");
            return;
        }

        string title = (TextTitle.Text ?? "").Trim();
        if (title.Length == 0)
        {
            ShowMsg("活动标题不能为空。");
            return;
        }

        string app = NormalizeApp(DDLApp.SelectedValue);
        string look = NormalizeTheme(DDLTheme.SelectedValue);
        bool coop = CheckCoop.Checked;
        string content = (TextContent.Text ?? "").Trim();
        string html = HttpUtility.HtmlEncode(content).Replace("\r\n", "\n").Replace("\n", "<br/>");

        try
        {
            LearnSite.BLL.Mission mbll = new LearnSite.BLL.Mission();
            LearnSite.Model.Mission mission = mbll.GetModel(Mid);
            if (mission == null)
            {
                ShowMsg("活动不存在。");
                return;
            }

            mission.Mtitle = HttpUtility.HtmlEncode(title);
            mission.Mcontent = html;
            mission.Mfiletype = app;
            // Mission.Mexample 只有 nvarchar(50)：编辑器类型已存 Mfiletype，这里只放主题与协作开关
            mission.Mexample = "/vibeoffice/open.aspx?look=" + look + (coop ? "&coop=1" : "");
            mission.Mpublish = CheckPublish.Checked;
            mbll.Update(mission);

            LearnSite.Model.ListMenu lmodel = new LearnSite.Model.ListMenu();
            lmodel.Lid = Lid;
            lmodel.Ltype = 45;
            lmodel.Lshow = CheckPublish.Checked;
            lmodel.Ltitle = title;
            new LearnSite.BLL.ListMenu().UpdateMenuMission(lmodel);

            int cid = Mcid > 0 ? Mcid : Convert.ToInt32(mission.Mcid);
            Response.Redirect("~/teacher/courseshow.aspx?cid=" + cid, false);
        }
        catch (Exception ex)
        {
            ShowMsg("保存失败：" + ex.Message);
        }
    }

    private int Lid { get { return ParseInt(Request.QueryString["lid"]); } }

    private int Mid { get { return ParseInt(Request.QueryString["mid"]); } }

    private int Mcid { get { return ParseInt(Request.QueryString["mcid"]); } }

    private static int ParseInt(string value)
    {
        int result;
        if (!string.IsNullOrEmpty(value) && int.TryParse(value.Trim(), out result) && result > 0) return result;
        return 0;
    }

    private void ShowMsg(string message)
    {
        LabelMsg.Visible = true;
        LabelMsg.Text = HttpUtility.HtmlEncode(message);
    }

    private void SelectApp(string app)
    {
        for (int i = 0; i < DDLApp.Items.Count; i++)
        {
            if (DDLApp.Items[i].Value == app)
            {
                DDLApp.SelectedIndex = i;
                return;
            }
        }
    }

    /// <summary>
    /// 上传 / 替换老师提供的范例文件，存放于 data/_tpl/{活动编号}.{扩展名}
    /// </summary>
    protected void BtnTpl_Click(object sender, EventArgs e)
    {
        if (Mid <= 0)
        {
            ShowMsg("缺少活动参数，无法上传范例。");
            return;
        }
        if (!FileTpl.HasFile)
        {
            ShowMsg("请先选择一个范例文件再上传。");
            return;
        }

        string app = NormalizeApp(DDLApp.SelectedValue);
        string ext = (System.IO.Path.GetExtension(FileTpl.FileName) ?? "").TrimStart('.').ToLowerInvariant();
        if (!IsTplExt(app, ext))
        {
            ShowMsg("范例文件格式与编辑器类型不一致，请上传 " + TplExtTip(app) + " 格式。");
            return;
        }
        if (FileTpl.PostedFile.ContentLength > 20 * 1024 * 1024)
        {
            ShowMsg("范例文件不能超过 20MB。");
            return;
        }

        try
        {
            string dir = Server.MapPath("~/vibeoffice/data/_tpl");
            if (!System.IO.Directory.Exists(dir)) System.IO.Directory.CreateDirectory(dir);

            // 一个活动只保留一个范例，替换时先清掉其它格式的旧文件
            foreach (string old in System.IO.Directory.GetFiles(dir, Mid + ".*"))
            {
                try { System.IO.File.Delete(old); }
                catch { }
            }

            FileTpl.SaveAs(System.IO.Path.Combine(dir, Mid + "." + ext));
            Response.Redirect(Request.RawUrl, false);
        }
        catch (Exception ex)
        {
            ShowMsg("上传范例失败：" + ex.Message);
        }
    }

    /// <summary>
    /// 显示当前范例文件信息
    /// </summary>
    private void ShowTpl()
    {
        string found = null;
        string dir = Server.MapPath("~/vibeoffice/data/_tpl");
        if (System.IO.Directory.Exists(dir))
        {
            string[] files = System.IO.Directory.GetFiles(dir, Mid + ".*");
            if (files.Length > 0) found = files[0];
        }

        if (found == null)
        {
            LabelTpl.Text = "当前没有范例文件：学生进入后是空白文档。";
            return;
        }

        System.IO.FileInfo info = new System.IO.FileInfo(found);
        LabelTpl.Text = "当前范例：" + HttpUtility.HtmlEncode(info.Name)
            + "（" + Math.Max(1, (int)Math.Round(info.Length / 1024.0)) + " KB，"
            + info.LastWriteTime.ToString("yyyy-MM-dd HH:mm") + "）";
    }

    private static bool IsTplExt(string app, string ext)
    {
        switch (app)
        {
            case "ledger":
                return ext == "xlsx" || ext == "xlsm" || ext == "xltx" || ext == "xltm" || ext == "csv";
            case "lectern":
                return ext == "pptx" || ext == "pptm" || ext == "ppsx" || ext == "ppsm" || ext == "potx" || ext == "potm";
            default:
                return ext == "docx" || ext == "docm" || ext == "dotx" || ext == "dotm" || ext == "rtf" || ext == "txt" || ext == "md";
        }
    }

    private static string TplExtTip(string app)
    {
        switch (app)
        {
            case "ledger":
                return "xlsx / xlsm / csv";
            case "lectern":
                return "pptx / pptm / ppsx";
            default:
                return "docx / docm / rtf / txt";
        }
    }

    private void SelectTheme(string look)
    {
        for (int i = 0; i < DDLTheme.Items.Count; i++)
        {
            if (DDLTheme.Items[i].Value == look)
            {
                DDLTheme.SelectedIndex = i;
                return;
            }
        }
    }

    private static string ResolveTheme(LearnSite.Model.Mission mission)
    {
        return NormalizeTheme(QueryValue(mission.Mexample, "look"));
    }

    private static string NormalizeTheme(string value)
    {
        string look = (value == null ? "" : value.Trim().ToLowerInvariant());
        if (look == "classic" || look == "paper") return look;
        // 未配置时默认“纸张2016”
        return "paper2016";
    }

    private static string ResolveApp(LearnSite.Model.Mission mission)
    {
        string app = NormalizeApp(mission.Mfiletype);
        if (!string.IsNullOrEmpty(mission.Mfiletype) && IsApp(mission.Mfiletype.Trim().ToLowerInvariant())) return app;
        string fromUrl = QueryValue(mission.Mexample, "app");
        if (!string.IsNullOrEmpty(fromUrl)) return NormalizeApp(fromUrl);
        return app;
    }

    private static string QueryValue(string url, string key)
    {
        if (string.IsNullOrEmpty(url)) return "";
        int index = url.IndexOf('?');
        if (index < 0 || index == url.Length - 1) return "";
        System.Collections.Specialized.NameValueCollection nv = HttpUtility.ParseQueryString(url.Substring(index));
        return nv[key] == null ? "" : nv[key];
    }

    private static bool IsApp(string app)
    {
        return app == "quire" || app == "ledger" || app == "lectern";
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
}
