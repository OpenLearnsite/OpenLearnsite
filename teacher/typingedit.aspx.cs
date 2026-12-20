using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Teacher_typingedit : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        if (Request.QueryString["mcid"] != null && Request.QueryString["mid"] != null)
        {
            if (!IsPostBack)
            {
                Master.Page.Title = LearnSite.Common.CookieHelp.SetMainPageTitle() + "打字活动编辑页面";
                ShowMgid();
                missionview();
                SyncPanels();
                BindBankList();
                BindWordBankList(CurrentSource == LearnSite.Common.TypingActivityConfig.SourceWordBank ? CurrentConfigIds : "");
                SyncModeHint();
            }
            else
            {
                BindWordBankList(Request.Form[DDLWordBank.UniqueID] ?? DDLWordBank.SelectedValue ?? "");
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

    /// <summary>供 textarea 回显的活动说明（已解码后再编码，防 XSS）</summary>
    protected string EditorHtml
    {
        get
        {
            if (ViewState["EditorHtml"] == null)
            {
                return "";
            }
            return ViewState["EditorHtml"].ToString();
        }
        set { ViewState["EditorHtml"] = value; }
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
        bool isEnWord = CurrentMode == LearnSite.Common.TypingActivityConfig.ModeEnWord;
        bool supportsBank = LearnSite.Common.TypingBankHelper.SupportsBank(CurrentMode);
        PanelLevel.Visible = isEnWord;

        ListItem bankItem = DDLSource.Items.FindByValue(LearnSite.Common.TypingActivityConfig.SourceBank);
        if (bankItem != null)
        {
            bankItem.Enabled = supportsBank;
        }
        ListItem wordBankItem = DDLSource.Items.FindByValue(LearnSite.Common.TypingActivityConfig.SourceWordBank);
        if (wordBankItem != null)
        {
            wordBankItem.Enabled = isEnWord;
        }
        if (!supportsBank)
        {
            DDLSource.SelectedValue = LearnSite.Common.TypingActivityConfig.SourceCustom;
        }
        else if (CurrentSource == LearnSite.Common.TypingActivityConfig.SourceWordBank && !isEnWord)
        {
            DDLSource.SelectedValue = LearnSite.Common.TypingActivityConfig.SourceBank;
        }

        bool useBank = supportsBank && CurrentSource == LearnSite.Common.TypingActivityConfig.SourceBank;
        bool useWordBank = isEnWord && CurrentSource == LearnSite.Common.TypingActivityConfig.SourceWordBank;
        PanelBank.Visible = useBank;
        PanelWordBank.Visible = useWordBank;
        PanelCustom.Visible = !useBank && !useWordBank;
    }

    /// <summary>绑定「词库跟打」可选的英文词表（来自 teacher/typeenglish.aspx）</summary>
    private void BindWordBankList(string desiredId)
    {
        string prev = (desiredId ?? "").Trim();
        if (prev.Length == 0 && DDLWordBank.Items.Count > 0) prev = DDLWordBank.SelectedValue;

        DDLWordBank.Items.Clear();
        List<LearnSite.Common.TypingBankRow> lists = LearnSite.Common.TypingBankHelper.LoadEnglishWordLists(false);
        bool found = false;
        for (int i = 0; i < lists.Count; i++)
        {
            ListItem item = new ListItem(lists[i].Display, lists[i].Id.ToString());
            if (item.Value == prev) { item.Selected = true; found = true; }
            DDLWordBank.Items.Add(item);
        }
        if (!found && prev.Length > 0)
        {
            int oldId;
            if (Int32.TryParse(prev, out oldId) && oldId > 0)
            {
                LearnSite.Common.TypingBankRow oldRow = LearnSite.Common.TypingBankHelper.LoadEnglishWordListById(oldId);
                if (oldRow != null)
                {
                    ListItem oldItem = new ListItem(oldRow.Display, oldRow.Id.ToString());
                    oldItem.Selected = true;
                    DDLWordBank.Items.Insert(0, oldItem);
                }
            }
        }
        if (DDLWordBank.Items.Count > 0 && DDLWordBank.SelectedIndex < 0) DDLWordBank.SelectedIndex = 0;
        DDLWordBank.Enabled = DDLWordBank.Items.Count > 0;
        SyncWordBankInfo();
    }

    private void SyncWordBankInfo()
    {
        if (DDLWordBank.Items.Count == 0)
        {
            LabelWordBankInfo.Text = "当前还没有可用的英文词表，请先到「英文单词」页面新增词表、录入单词并启用词表。";
            return;
        }
        int id;
        if (!Int32.TryParse(DDLWordBank.SelectedValue, out id) || id <= 0)
        {
            LabelWordBankInfo.Text = "请选择要跟打的英文词表。";
            return;
        }
        List<LearnSite.Common.TypingBankRow> words = LearnSite.Common.TypingBankHelper.LoadEnglishWordBankWords(id.ToString());
        if (words.Count == 0)
        {
            LabelWordBankInfo.Text = "所选词表没有启用的单词，请到「英文单词」页面检查词表是否启用以及是否已录入单词。";
            return;
        }
        List<string> preview = new List<string>();
        for (int i = 0; i < words.Count && i < 8; i++)
        {
            string one = words[i].Content;
            if (!String.IsNullOrEmpty(words[i].Note)) one += "（" + words[i].Note + "）";
            preview.Add(one);
        }
        LabelWordBankInfo.Text = "共 " + words.Count.ToString() + " 个单词，学生将按以下顺序逐个跟打："
            + String.Join("、", preview.ToArray()) + (words.Count > 8 ? " …" : "");
    }

    protected void DDLWordBank_SelectedIndexChanged(object sender, EventArgs e)
    {
        SyncWordBankInfo();
    }

    private void SyncModeHint()
    {
        string mode = CurrentMode;
        pModeHint.InnerText = LearnSite.Common.TypingActivityConfig.GetModeHint(mode);

        if (CurrentSource == LearnSite.Common.TypingActivityConfig.SourceWordBank && mode == LearnSite.Common.TypingActivityConfig.ModeEnWord)
        {
            LabelBankInfo.Text = "当前来源：词库跟打（使用 teacher/typeenglish.aspx「英文单词」中的词表内容）。";
        }
        else
        {
            LabelBankInfo.Text = LearnSite.Common.TypingBankHelper.SupportsBank(mode)
                ? "当前题库：" + LearnSite.Common.TypingBankHelper.GetBankTitle(mode) + "。"
                : "本题型暂无题库，请使用本课自拟内容。";
        }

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

    /// <summary>
    /// 刷新题库候选列表。默认（未筛选时）显示本活动已引用的内容并保持勾选；
    /// 教师调整级别/关键词后改走普通查询，并尽量保留当前勾选项。
    /// </summary>
    private void BindBankList()
    {
        List<string> selected = GetCheckedIds();

        CBLBank.Items.Clear();
        if (!LearnSite.Common.TypingBankHelper.SupportsBank(CurrentMode))
        {
            bankEmpty.Visible = false;
            return;
        }

        bool isFiltered = CurrentLevel >= 0 || (TxtKeyword.Text ?? "").Trim().Length > 0;
        bool preloadReferenced = false;
        List<LearnSite.Common.TypingBankRow> rows;
        if (!isFiltered && selected.Count == 0)
        {
            // 首次进入且还没有勾选：显示已引用的题库内容，并默认全部勾选（保持原配置不变）
            rows = LearnSite.Common.TypingBankHelper.LoadByIds(CurrentMode, CurrentConfigIds);
            preloadReferenced = true;
        }
        else
        {
            rows = LearnSite.Common.TypingBankHelper.Load(
                CurrentMode, CurrentLevel, TxtKeyword.Text, LearnSite.Common.TypingBankHelper.MaxCandidates);
        }

        for (int i = 0; i < rows.Count; i++)
        {
            ListItem item = new ListItem(rows[i].Display, rows[i].Id.ToString());
            item.Selected = preloadReferenced || selected.Contains(rows[i].Id.ToString());
            CBLBank.Items.Add(item);
        }

        bankEmpty.Visible = rows.Count == 0;
    }

    private string CurrentConfigIds
    {
        get
        {
            if (ViewState["TypingIds"] == null)
            {
                return "";
            }
            return ViewState["TypingIds"].ToString();
        }
        set { ViewState["TypingIds"] = value; }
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

    /// <summary>读取活动配置并回填表单</summary>
    private void missionview()
    {
        int mid;
        if (!Int32.TryParse(Request.QueryString["mid"].ToString(), out mid))
        {
            AlertBack("活动编号不正确。");
            return;
        }

        LearnSite.BLL.Mission missionbll = new LearnSite.BLL.Mission();
        LearnSite.Model.Mission mission = missionbll.GetModel(mid);
        if (mission == null || mission.Mfiletype != "typing")
        {
            AlertBack("没有找到对应的打字活动。");
            return;
        }

        string mcid = Request.QueryString["mcid"].ToString();
        int cidNum;
        if (!Int32.TryParse(mcid, out cidNum) || mission.Mcid != cidNum)
        {
            AlertBack("活动与学案不匹配。");
            return;
        }

        LearnSite.Common.TypingActivityConfig config = LearnSite.Common.TypingActivityConfig.Parse(mission.Mcase);

        Texttitle.Text = HttpUtility.HtmlDecode(mission.Mtitle);
        CheckPublish.Checked = mission.Mpublish;
        EditorHtml = HttpUtility.HtmlEncode(HttpUtility.HtmlDecode(mission.Mcontent));

        DDLMode.SelectedValue = config.Mode;
        if (DDLSource.Items.FindByValue(config.Source) != null)
        {
            DDLSource.SelectedValue = config.Source;
        }
        TxtSeconds.Text = config.Seconds.ToString();
        TxtGoalSpd.Text = config.GoalSpd.ToString();
        // AutoScore 开关已移除：计分固定为点完成后按 0~10 学分写入
        CheckSyncRank.Checked = config.SyncRank;
        TextCustom.Text = config.Text ?? "";
        CurrentConfigIds = config.Ids ?? "";

        if (mission.Mgid > 0 && DDLMgid.Items.FindByValue(mission.Mgid.ToString()) != null)
        {
            DDLMgid.SelectedValue = mission.Mgid.ToString();
        }
    }

    private void AlertBack(string message)
    {
        Labelmsg.Text = message;
    }

    protected void DDLMode_SelectedIndexChanged(object sender, EventArgs e)
    {
        // 切换题型后题库完全不同，清空旧勾选，避免不同题库 ID 撞车造成误勾选
        ClearBankSelection();
        SyncPanels();
        BindBankList();
        BindWordBankList(DDLWordBank.SelectedValue);
        SyncModeHint();
    }

    protected void DDLSource_SelectedIndexChanged(object sender, EventArgs e)
    {
        SyncPanels();
        BindBankList();
        BindWordBankList(DDLWordBank.SelectedValue);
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

    private void ClearBankSelection()
    {
        foreach (ListItem item in CBLBank.Items)
        {
            item.Selected = false;
        }
    }

    protected void BtnSave_Click(object sender, EventArgs e)
    {
        int mid;
        if (!Int32.TryParse(Request.QueryString["mid"].ToString(), out mid))
        {
            Labelmsg.Text = "活动编号不正确。";
            return;
        }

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
            int randomCount;
            Int32.TryParse(TxtRandom.Text.Trim(), out randomCount);

            bool noFilter = CurrentLevel < 0 && (TxtKeyword.Text ?? "").Trim().Length == 0;
            List<string> checkedIds = GetCheckedIds();

            List<LearnSite.Common.TypingBankRow> picked;
            if (randomCount > 0)
            {
                List<LearnSite.Common.TypingBankRow> candidates = LearnSite.Common.TypingBankHelper.Load(
                    config.Mode, CurrentLevel, TxtKeyword.Text, LearnSite.Common.TypingBankHelper.MaxCandidates);
                picked = LearnSite.Common.TypingBankHelper.PickRandom(candidates, randomCount);
            }
            else if (noFilter)
            {
                // 未筛选时按勾选 ID 精确取数，不受候选列表条数上限影响
                picked = LearnSite.Common.TypingBankHelper.LoadByIds(config.Mode, string.Join(",", checkedIds.ToArray()));
            }
            else
            {
                List<LearnSite.Common.TypingBankRow> candidates = LearnSite.Common.TypingBankHelper.Load(
                    config.Mode, CurrentLevel, TxtKeyword.Text, LearnSite.Common.TypingBankHelper.MaxCandidates);
                picked = LearnSite.Common.TypingBankHelper.FilterByIds(candidates, checkedIds);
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
        else if (config.Source == LearnSite.Common.TypingActivityConfig.SourceWordBank)
        {
            int wordBankId;
            if (config.Mode != LearnSite.Common.TypingActivityConfig.ModeEnWord
                || !Int32.TryParse(DDLWordBank.SelectedValue, out wordBankId) || wordBankId <= 0)
            {
                Labelmsg.Text = "请选择要跟打的英文词表（只能用于「英文单词」打字类型）。";
                return;
            }
            List<LearnSite.Common.TypingBankRow> bankWords = LearnSite.Common.TypingBankHelper.LoadEnglishWordBankWords(wordBankId.ToString());
            if (bankWords.Count == 0)
            {
                Labelmsg.Text = "所选英文词表没有启用的单词，请到「英文单词」页面添加单词并启用词表。";
                return;
            }
            config.Ids = wordBankId.ToString();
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

        // 先取原模型再更新，避免 Update 覆盖时丢掉未在表单里的字段
        LearnSite.BLL.Mission missionbll = new LearnSite.BLL.Mission();
        LearnSite.Model.Mission mission = missionbll.GetModel(mid);
        if (mission == null || mission.Mfiletype != "typing")
        {
            Labelmsg.Text = "没有找到对应的打字活动。";
            return;
        }

        mission.Mtitle = HttpUtility.HtmlEncode(title);
        mission.Mcontent = HttpUtility.HtmlEncode(content);
        mission.Mdate = DateTime.Now;
        mission.Mpublish = CheckPublish.Checked;
        mission.Mfiletype = "typing";
        mission.Mcategory = 40;
        mission.Mcase = config.ToJson();
        if (DDLMgid.SelectedValue != "")
        {
            mission.Mgid = Int32.Parse(DDLMgid.SelectedValue);
        }
        else
        {
            mission.Mgid = 0;
        }
        missionbll.Update(mission);

        string mcid = Request.QueryString["mcid"].ToString();
        int cidNum;
        Int32.TryParse(mcid, out cidNum);

        LearnSite.BLL.ListMenu lbll = new LearnSite.BLL.ListMenu();
        LearnSite.Model.ListMenu lmodel = new LearnSite.Model.ListMenu();
        lmodel.Lcid = cidNum;
        lmodel.Lxid = mid;
        lmodel.Ltype = 99;//99 = 打字活动（避开上游 Ltype=40 数据收集表 / 41 整课评价）
        lmodel.Lshow = CheckPublish.Checked;
        lmodel.Ltitle = title;
        lbll.UpdateMenuThree(lmodel);

        System.Threading.Thread.Sleep(300);
        Response.Redirect("~/teacher/courseshow.aspx?cid=" + mcid, false);
    }
}
