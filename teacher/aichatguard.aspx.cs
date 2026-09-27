using System;
using System.Collections.Generic;
using System.Web;
using LearnSite.Common;

public partial class Teacher_aichatguard : System.Web.UI.Page
{
    protected string FeedbackMessage = string.Empty;
    protected string FeedbackType = "info";

    protected void Page_Load(object sender, EventArgs e)
    {
        CookieHelp.JudgeTeacherCookies();
        if (!IsPostBack)
        {
            Master.Page.Title = CookieHelp.SetMainPageTitle() + "AI对话管控规则";
            LoadSettings();
        }
    }

    protected string GetFeedbackMessage()
    {
        return HttpUtility.JavaScriptStringEncode(FeedbackMessage ?? string.Empty);
    }

    protected string GetFeedbackType()
    {
        return HttpUtility.JavaScriptStringEncode(FeedbackType ?? "info");
    }

    private void SetFeedback(string msg, bool isError)
    {
        FeedbackMessage = msg;
        FeedbackType = isError ? "error" : "success";
    }

    private void LoadSettings()
    {
        AIChatGuardHelper.GuardSettings s = AIChatGuardHelper.ReadSettings();
        if (s == null)
        {
            s = new AIChatGuardHelper.GuardSettings();
        }
        ChkEnabled.Checked = s.Enabled;
        ChkAutoBlock.Checked = s.AutoBlock;
        TxtSensitive.Text = string.Join("\r\n", s.SensitiveKeywords ?? new List<string>());
        TxtSafe.Text = string.Join("\r\n", s.SafeKeywords ?? new List<string>());
        TxtShortMsgMaxLen.Text = s.ShortMsgMaxLen.ToString();
        TxtFloodWindowSeconds.Text = s.FloodWindowSeconds.ToString();
        TxtFloodMaxCount.Text = s.FloodMaxCount.ToString();
        TxtRepeatThreshold.Text = s.RepeatThreshold.ToString();
        TxtRiskForSensitive.Text = s.RiskForSensitive.ToString();
        TxtRiskForFlood.Text = s.RiskForFlood.ToString();
        TxtRiskForRepeat.Text = s.RiskForRepeat.ToString();
        TxtRiskForNonsense.Text = s.RiskForNonsense.ToString();
        TxtRiskToWarn.Text = s.RiskToWarn.ToString();
        TxtRiskToBlock.Text = s.RiskToBlock.ToString();
        TxtWarnMessage.Text = s.WarnMessage;
        TxtBlockMessage.Text = s.BlockMessage;
        TxtAutoRecoverDays.Text = s.AutoRecoverDays.ToString();
    }

    protected void BtnSave_Click(object sender, EventArgs e)
    {
        AIChatGuardHelper.GuardSettings s = new AIChatGuardHelper.GuardSettings();
        s.Enabled = ChkEnabled.Checked;
        s.AutoBlock = ChkAutoBlock.Checked;
        s.SensitiveKeywords = SplitLines(TxtSensitive.Text);
        s.SafeKeywords = SplitLines(TxtSafe.Text);
        s.ShortMsgMaxLen = GetInt(TxtShortMsgMaxLen.Text, s.ShortMsgMaxLen);
        s.FloodWindowSeconds = GetInt(TxtFloodWindowSeconds.Text, s.FloodWindowSeconds);
        s.FloodMaxCount = GetInt(TxtFloodMaxCount.Text, s.FloodMaxCount);
        s.RepeatThreshold = GetInt(TxtRepeatThreshold.Text, s.RepeatThreshold);
        s.RiskForSensitive = GetInt(TxtRiskForSensitive.Text, s.RiskForSensitive);
        s.RiskForFlood = GetInt(TxtRiskForFlood.Text, s.RiskForFlood);
        s.RiskForRepeat = GetInt(TxtRiskForRepeat.Text, s.RiskForRepeat);
        s.RiskForNonsense = GetInt(TxtRiskForNonsense.Text, s.RiskForNonsense);
        s.RiskToWarn = GetInt(TxtRiskToWarn.Text, s.RiskToWarn);
        s.RiskToBlock = GetInt(TxtRiskToBlock.Text, s.RiskToBlock);
        s.WarnMessage = TxtWarnMessage.Text.Trim();
        s.BlockMessage = TxtBlockMessage.Text.Trim();
        s.AutoRecoverDays = GetInt(TxtAutoRecoverDays.Text, s.AutoRecoverDays);
        if (s.AutoRecoverDays < 0)
        {
            s.AutoRecoverDays = 0;
        }

        AIChatGuardHelper.SaveSettings(s);
        SetFeedback("规则已保存到 App_Data/aichat_guard.json，立即生效。", false);
    }

    private List<string> SplitLines(string text)
    {
        List<string> result = new List<string>();
        if (string.IsNullOrEmpty(text))
        {
            return result;
        }
        string[] lines = text.Replace("\r\n", "\n").Split('\n');
        foreach (string line in lines)
        {
            string t = line.Trim();
            if (t.Length > 0)
            {
                result.Add(t);
            }
        }
        return result;
    }

    private int GetInt(string text, int fallback)
    {
        int v;
        return int.TryParse(text.Trim(), out v) ? v : fallback;
    }
}