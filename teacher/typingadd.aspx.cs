using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Teacher_typingadd : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        if (Request.QueryString["mcid"] != null)
        {
            if (!IsPostBack)
            {
                Master.Page.Title = LearnSite.Common.CookieHelp.SetMainPageTitle() + "打字活动添加页面";
                ShowMgid();
                SyncPanels();
                BindBankList();
                SyncModeHint();
            }
        }
        else
        {
            Response.Redirect("~/teacher/course.aspx", false);
        }
    }

    protected string myCid()
    {
        if (Request.QueryString["mcid"] != null)
        {
            return Request.QueryString["mcid"].ToString();
        }
        return "";
    }

    private void ShowMgid()
    {
        LearnSite.Model.TeaCook tcook = new LearnSite.Model.TeaCook();
        LearnSite.BLL.Gauge gbll = new LearnSite.BLL.Gauge();
        DDLMgid.DataSource = gbll.GetListGauge(tcook.Hid);
        DDLMgid.DataTextField = "Gtitle";
        DDLMgid.DataValueField = "Gid";
        DDLMgid.DataBind();
    }

    private string CurrentMode
    {
        get { return LearnSite.Common.TypingActivityConfig.NormalizeMode(DDLMode.SelectedValue); }
    }

    private string CurrentSource
    {
        get { return LearnSite.Common.TypingActivityConfig.NormalizeSource(DDLSource.SelectedValue); }
    }

    private int CurrentLevel
    {
        get
        {
            int level;
            if (Int32.TryParse(DDLlevel.SelectedValue, out level))
            {
                return level;
            }
            return -1;
        }
    }

    /// <summary>按题型决定题库/自拟面板的显隐，并处理“英文短文暂无题库”的情况</summary>
    private void SyncPanels()
    {
        bool supportsBank = LearnSite.Common.TypingBankHelper.SupportsBank(CurrentMode);
        PanelLevel.Visible = CurrentMode == LearnSite.Common.TypingActivityConfig.ModeEnWord;

        ListItem bankItem = DDLSource.Items.FindByValue(LearnSite.Common.TypingActivityConfig.SourceBank);
        if (bankItem != null)
        {
            bankItem.Enabled = supportsBank;
        }
        if (!supportsBank)
        {
            DDLSource.SelectedValue = LearnSite.Common.TypingActivityConfig.SourceCustom;
        }

        bool useBank = supportsBank && CurrentSource == LearnSite.Common.TypingActivityConfig.SourceBank;
        PanelBank.Visible = useBank;
        PanelCustom.Visible = !useBank;
    }

    private void SyncModeHint()
    {
        string mode = CurrentMode;
        pModeHint.InnerText = LearnSite.Common.TypingActivityConfig.GetModeHint(mode);

        LabelBankInfo.Text = LearnSite.Common.TypingBankHelper.SupportsBank(mode)
            ? "当前题库：" + LearnSite.Common.TypingBankHelper.GetBankTitle(mode) + "。"
            : "本题型暂无题库，请使用本课自拟内容。";

        switch (mode)
        {
            case LearnSite.Common.TypingActivityConfig.ModeEnWord:
                LabelCustomHint.Text = "每行一条，格式：单词|汉语意思，例如 apple|苹果。也可以只写单词，汉语意思留空。";
                break;
            case LearnSite.Common.TypingActivityConfig.ModeEnText:
                LabelCustomHint.Text = "直接粘贴英文句子或段落，可以有多个自然段。";
                break;
            case LearnSite.Common.TypingActivityConfig.ModeCnWord:
                LabelCustomHint.Text = "每行一条，格式：词语|拼音，例如 苹果|ping guo。拼音留空时由系统自动注音。";
                break;
            default:
                LabelCustomHint.Text = "直接粘贴中文短文，可以有多个自然段（题库文章每篇限制 210 个汉字）。";
                break;
        }
    }

    /// <summary>按当前题型 / 级别 / 关键词刷新候选题库列表，并尽量保留已勾选项</summary>
    private void BindBankList()
    {
        List<string> selected = GetCheckedIds();

        CBLBank.Items.Clear();
        if (!LearnSite.Common.TypingBankHelper.SupportsBank(CurrentMode))
        {
            bankEmpty.Visible = false;
            return;
        }

        List<LearnSite.Common.TypingBankRow> rows = LearnSite.Common.TypingBankHelper.Load(
            CurrentMode, CurrentLevel, TxtKeyword.Text, LearnSite.Common.TypingBankHelper.MaxCandidates);

        for (int i = 0; i < rows.Count; i++)
        {
            ListItem item = new ListItem(rows[i].Display, rows[i].Id.ToString());
            item.Selected = selected.Contains(rows[i].Id.ToString());
            CBLBank.Items.Add(item);
        }

        bankEmpty.Visible = rows.Count == 0;
    }

    private List<string> GetCheckedIds()
    {
        List<string> ids = new List<string>();
        foreach (ListItem item in CBLBank.Items)
        {
            if (item.Selected)
            {
                ids.Add(item.Value);
            }
        }
        return ids;
    }

    protected void DDLMode_SelectedIndexChanged(object sender, EventArgs e)
    {
        // 切换题型后题库完全不同，清空旧勾选，避免不同题库 ID 撞车造成误勾选
        foreach (ListItem item in CBLBank.Items)
        {
            item.Selected = false;
        }
        SyncPanels();
        BindBankList();
        SyncModeHint();
    }

    protected void DDLSource_SelectedIndexChanged(object sender, EventArgs e)
    {
        SyncPanels();
        BindBankList();
        SyncModeHint();
    }

    protected void DDLlevel_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindBankList();
    }

    protected void BtnSearchBank_Click(object sender, EventArgs e)
    {
        BindBankList();
    }

    protected void BtnCourse_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["mcid"] != null)
        {
            Response.Redirect("~/teacher/courseshow.aspx?cid=" + Request.QueryString["mcid"].ToString(), false);
        }
    }

    protected void Btnadd_Click(object sender, EventArgs e)
    {
        string title = (Request.Form[Texttitle.UniqueID] ?? Texttitle.Text ?? "").Trim();
        if (title.Length == 0)
        {
            Labelmsg.Text = "请填写活动名称！";
            return;
        }

        string editorContent = Request.Form["textareaItem"] ?? "";
        string content = LearnSite.Common.MarkdownContentGuard.NormalizeCodeFences(editorContent.Trim());
        if (content.Length == 0)
        {
            Labelmsg.Text = "请填写活动说明！";
            return;
        }

        int seconds;
        if (!Int32.TryParse(TxtSeconds.Text.Trim(), out seconds) || seconds < 0)
        {
            Labelmsg.Text = "限时请填写 0 或正整数（秒）。";
            return;
        }

        int goalSpd;
        if (!Int32.TryParse(TxtGoalSpd.Text.Trim(), out goalSpd) || goalSpd < 0)
        {
            Labelmsg.Text = "目标速度请填写 0 或正整数（字/分）。";
            return;
        }

        LearnSite.Common.TypingActivityConfig config = new LearnSite.Common.TypingActivityConfig();
        config.Mode = CurrentMode;
        config.Source = CurrentSource;
        config.Seconds = seconds;
        config.GoalSpd = goalSpd;
        // 计分固定为“点完成后按 0~10 学分写入”，不再提供自动计分开关
        config.AutoScore = true;
        config.SyncRank = CheckSyncRank.Checked;

        if (config.Source == LearnSite.Common.TypingActivityConfig.SourceBank)
        {
            List<LearnSite.Common.TypingBankRow> candidates = LearnSite.Common.TypingBankHelper.Load(
                config.Mode, CurrentLevel, TxtKeyword.Text, LearnSite.Common.TypingBankHelper.MaxCandidates);

            int randomCount;
            Int32.TryParse(TxtRandom.Text.Trim(), out randomCount);

            List<LearnSite.Common.TypingBankRow> picked;
            if (randomCount > 0)
            {
                picked = LearnSite.Common.TypingBankHelper.PickRandom(candidates, randomCount);
            }
            else
            {
                picked = LearnSite.Common.TypingBankHelper.FilterByIds(candidates, GetCheckedIds());
            }

            if (picked.Count == 0)
            {
                Labelmsg.Text = "请勾选要练习的题库内容，或在“随机抽取条数”里填写数量（如 10）。";
                return;
            }

            List<int> ids = new List<int>();
            for (int i = 0; i < picked.Count; i++)
            {
                ids.Add(picked[i].Id);
            }
            config.Ids = LearnSite.Common.TypingActivityConfig.JoinIds(ids);
            config.Text = String.Empty;
        }
        else
        {
            config.Text = (TextCustom.Text ?? "").Trim();
            if (config.Text.Length == 0)
            {
                Labelmsg.Text = "请填写自拟的打字内容！";
                return;
            }
            config.Ids = String.Empty;
        }

        List<LearnSite.Common.TypingActivityItem> items = LearnSite.Common.TypingActivityContent.Resolve(config);
        if (items.Count == 0 || LearnSite.Common.TypingActivityContent.CountTargetChars(items) <= 0)
        {
            Labelmsg.Text = "解析后没有可用的打字内容，请检查题库选择或自拟内容格式。";
            return;
        }

        if (Request.QueryString["mcid"] == null)
        {
            return;
        }

        int mcid;
        if (!Int32.TryParse(Request.QueryString["mcid"].ToString(), out mcid))
        {
            Labelmsg.Text = "学案编号不正确。";
            return;
        }

        LearnSite.BLL.Mission missionbll = new LearnSite.BLL.Mission();
        LearnSite.BLL.ListMenu lbll = new LearnSite.BLL.ListMenu();
        int maxSort = lbll.GetMaxLsort(mcid) + 1;

        LearnSite.Model.Mission mission = new LearnSite.Model.Mission();
        mission.Mcid = mcid;
        mission.Mtitle = HttpUtility.HtmlEncode(title);
        mission.Msort = maxSort;
        mission.Mupload = false;
        mission.Mpublish = CheckPublish.Checked;
        mission.Mcontent = HttpUtility.HtmlEncode(content);
        mission.Mfiletype = "typing";
        mission.Mcategory = 40;
        mission.Mexample = String.Empty;
        mission.Mdate = DateTime.Now;
        mission.Mhit = 0;
        mission.Mgroup = false;
        mission.Microworld = false;
        mission.Mhelp = false;
        mission.Mback = String.Empty;
        mission.Mcase = config.ToJson();
        if (DDLMgid.SelectedValue != "")
        {
            mission.Mgid = Int32.Parse(DDLMgid.SelectedValue);
        }
        else
        {
            mission.Mgid = 0;
        }

        int mid = missionbll.Add(mission);

        LearnSite.Model.ListMenu lmodel = new LearnSite.Model.ListMenu();
        lmodel.Lcid = mcid;
        lmodel.Lshow = CheckPublish.Checked;
        lmodel.Lsort = maxSort;
        lmodel.Ltitle = title;
        lmodel.Ltype = 99;//99 = 打字活动（避开上游 Ltype=40 数据收集表 / 41 整课评价，选高位段防再撞）
        lmodel.Lxid = mid;
        lbll.Add(lmodel);

        System.Threading.Thread.Sleep(300);
        Response.Redirect("~/teacher/courseshow.aspx?cid=" + mcid.ToString(), false);
    }
}
