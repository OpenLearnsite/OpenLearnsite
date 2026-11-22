using System;
using Newtonsoft.Json.Linq;

/// <summary>
/// 教师端「讯飞 AI 技能设置」：把 APPID 与三套 APIKey/APISecret 存到 Teacher.Txfyun。
/// 学生进入该教师的硬件模拟学案时，由 student/mmake.aspx.cs 读出并注入页面。
/// </summary>
public partial class Teacher_xfyun : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        Master.Page.Title = LearnSite.Common.CookieHelp.SetMainPageTitle() + "讯飞 AI 技能设置";

        if (!IsPostBack)
        {
            if (!LearnSite.Common.XfyunTask.Ready())
            {
                PanelWarn.Visible = true;
                PanelWarn.Controls.Add(new System.Web.UI.LiteralControl("提示：数据库还没执行迁移 1.9.4.29（Teacher 缺 Txfyun 列），"
                    + "现在保存不了。请先在「系统升级」里完成数据库迁移，再回来填写。"));
                BtnSave.Enabled = false;
                BtnClear.Enabled = false;
            }
            LoadCreds();
        }
    }

    private int CurrentHid()
    {
        try
        {
            LearnSite.Model.TeaCook cook = new LearnSite.Model.TeaCook();
            return cook.Hid;
        }
        catch { return 0; }
    }

    private void LoadCreds()
    {
        int hid = CurrentHid();
        string json = LearnSite.Common.XfyunTask.Get(hid);
        if (string.IsNullOrEmpty(json)) { return; }

        try
        {
            JObject o = JObject.Parse(json);
            TxtAppId.Text = (string)o["appId"] ?? "";
            TxtSpeechKey.Text = (string)o.SelectToken("speech.apiKey") ?? "";
            TxtSpeechSecret.Text = (string)o.SelectToken("speech.apiSecret") ?? "";
            TxtTextKey.Text = (string)o.SelectToken("text.apiKey") ?? "";
            TxtTextSecret.Text = (string)o.SelectToken("text.apiSecret") ?? "";
            TxtImageKey.Text = (string)o.SelectToken("image.apiKey") ?? "";
            TxtImageSecret.Text = (string)o.SelectToken("image.apiSecret") ?? "";
        }
        catch
        {
            Labelmsg.Text = "已保存的凭据格式有误，请重新填写后保存。";
        }
    }

    protected void BtnSave_Click(object sender, EventArgs e)
    {
        int hid = CurrentHid();
        if (hid <= 0)
        {
            Labelmsg.Text = "没有取到当前教师账号，请重新登录后再试。";
            return;
        }

        string appId = TxtAppId.Text.Trim();
        string speechKey = TxtSpeechKey.Text.Trim();
        string speechSecret = TxtSpeechSecret.Text.Trim();
        string textKey = TxtTextKey.Text.Trim();
        string textSecret = TxtTextSecret.Text.Trim();
        string imageKey = TxtImageKey.Text.Trim();
        string imageSecret = TxtImageSecret.Text.Trim();

        bool anyKey = speechKey.Length > 0 || textKey.Length > 0 || imageKey.Length > 0;
        if (anyKey && appId.Length == 0)
        {
            Labelmsg.Text = "填了 APIKey 就必须同时填写 APPID。";
            return;
        }

        JObject o = new JObject();
        o["appId"] = appId;
        o["speech"] = Group(speechKey, speechSecret);
        o["text"] = Group(textKey, textSecret);
        o["image"] = Group(imageKey, imageSecret);

        if (LearnSite.Common.XfyunTask.Save(hid, o.ToString(Newtonsoft.Json.Formatting.None)))
        {
            Labelmsg.Text = "已保存。学生进入你的硬件模拟学案时就会使用这套凭据。";
            Labelmsg.CssClass = "xfyun-msg ok";
        }
        else
        {
            Labelmsg.Text = "保存失败，请确认数据库迁移已执行后再试。";
            Labelmsg.CssClass = "xfyun-msg";
        }
    }

    protected void BtnClear_Click(object sender, EventArgs e)
    {
        int hid = CurrentHid();
        if (hid <= 0)
        {
            Labelmsg.Text = "没有取到当前教师账号，请重新登录后再试。";
            return;
        }

        if (LearnSite.Common.XfyunTask.Clear(hid))
        {
            TxtAppId.Text = "";
            TxtSpeechKey.Text = "";
            TxtSpeechSecret.Text = "";
            TxtTextKey.Text = "";
            TxtTextSecret.Text = "";
            TxtImageKey.Text = "";
            TxtImageSecret.Text = "";
            Labelmsg.Text = "已清空本账号的讯飞凭据，AI 能力将退回模拟演示。";
            Labelmsg.CssClass = "xfyun-msg ok";
        }
        else
        {
            Labelmsg.Text = "清空失败，请稍后再试。";
            Labelmsg.CssClass = "xfyun-msg";
        }
    }

    private static JObject Group(string apiKey, string apiSecret)
    {
        JObject g = new JObject();
        g["apiKey"] = apiKey;
        g["apiSecret"] = apiSecret;
        return g;
    }
}
