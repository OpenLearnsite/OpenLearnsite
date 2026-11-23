using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using Newtonsoft.Json;

public partial class Student_typing : System.Web.UI.Page
{
    /// <summary>下发给前端引擎的活动数据</summary>
    protected string TaskJson = "null";

    /// <summary>是否中文题型（决定是否加载拼音字典）</summary>
    protected bool NeedPinyin = false;

    /// <summary>教师说明（HTML）</summary>
    protected string MissionContent = "";

    protected string ActivityTitle = "打字练习";
    protected string ModeName = "打字练习";
    protected string ModeHint = "";

    /// <summary>上次成绩提示</summary>
    protected string LastScoreText = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            if (Request.QueryString["lid"] != null)
            {
                LearnSite.Common.CookieHelp.KickStudent();
                if (!IsPostBack)
                {
                    ShowTask();
                }
            }
            else
            {
                Response.Redirect("~/student/mycourse.aspx", false);
            }
        }
        else
        {
            LearnSite.Common.CookieHelp.JudgeStudentCookies();
        }
    }

    private void ShowTask()
    {
        string lidText = Request.QueryString["lid"].ToString();
        if (!LearnSite.Common.WordProcess.IsNum(lidText))
        {
            AlertBack("活动参数不正确。");
            return;
        }

        int lid = Int32.Parse(lidText);
        LearnSite.BLL.ListMenu lbll = new LearnSite.BLL.ListMenu();
        LearnSite.Model.ListMenu lmodel = lbll.GetModel(lid);
        if (lmodel == null)
        {
            AlertBack("此学案活动不存在！");
            return;
        }

        int ltype = lmodel.Ltype ?? 0;
        if (ltype != 99)//99 = 打字活动（原占40，上游40给了数据收集表，2026-10-28改99）
        {
            AlertBack("当前栏目不是打字活动，请返回学案重新进入。");
            return;
        }

        int cid = lmodel.Lcid ?? 0;
        int mid = lmodel.Lxid ?? 0;
        if (cid <= 0 || mid <= 0)
        {
            AlertBack("打字活动内容缺失，请让教师重新添加。");
            return;
        }

        LearnSite.BLL.Mission mbll = new LearnSite.BLL.Mission();
        LearnSite.Model.Mission mission = mbll.GetModel(mid);
        if (mission == null)
        {
            AlertBack("打字活动内容已被删除。");
            return;
        }

        LearnSite.Common.TypingActivityConfig config = LearnSite.Common.TypingActivityConfig.Parse(mission.Mcase);
        List<LearnSite.Common.TypingActivityItem> items = LearnSite.Common.TypingActivityContent.Resolve(config);
        if (items.Count == 0)
        {
            AlertBack("本次打字活动还没有内容，请联系任课教师补充。");
            return;
        }

        ActivityTitle = HttpUtility.HtmlEncode(HttpUtility.HtmlDecode(mission.Mtitle));
        MissionContent = HttpUtility.HtmlDecode(mission.Mcontent);
        ModeName = HttpUtility.HtmlEncode(LearnSite.Common.TypingActivityConfig.GetModeDisplayName(config.Mode));
        ModeHint = HttpUtility.HtmlEncode(LearnSite.Common.TypingActivityConfig.GetModeHint(config.Mode));
        NeedPinyin = LearnSite.Common.TypingActivityConfig.IsChineseMode(config.Mode);

        int totalChars = LearnSite.Common.TypingActivityContent.CountTargetChars(items);
        if (totalChars <= 0)
        {
            AlertBack("本次打字活动内容为空，请联系任课教师补充。");
            return;
        }

        string id = cid.ToString() + "-" + mid.ToString() + "-" + lid.ToString();
        bool isEnglish = LearnSite.Common.TypingActivityConfig.IsEnglishMode(config.Mode);
        bool isItemMode = config.Mode == LearnSite.Common.TypingActivityConfig.ModeEnWord
            || config.Mode == LearnSite.Common.TypingActivityConfig.ModeCnWord;

        LastScoreText = BuildLastScore(mid);

        // 转义 "<"，避免内容里出现 </script> 之类文本时破坏内联脚本
        TaskJson = JsonConvert.SerializeObject(new
        {
            id = id,
            mode = config.Mode,
            modeName = ModeName,
            isEnglish = isEnglish,
            isChinese = !isEnglish,
            itemMode = isItemMode,
            items = BuildItemPayload(items),
            totalChars = totalChars,
            seconds = config.Seconds,
            goalSpd = config.GoalSpd,
            autoScore = true, // 计分固定为点完成后按 0~10 学分写入
            syncRank = config.SyncRank,
            saveUrl = "typingSave.ashx",
            backUrl = "program.aspx?lid=" + lid.ToString()
        }).Replace("<", "\\u003c");
    }

    private static List<Dictionary<string, string>> BuildItemPayload(List<LearnSite.Common.TypingActivityItem> items)
    {
        List<Dictionary<string, string>> payload = new List<Dictionary<string, string>>();
        for (int i = 0; i < items.Count; i++)
        {
            LearnSite.Common.TypingActivityItem item = items[i];
            if (item == null || String.IsNullOrEmpty(item.Content))
            {
                continue;
            }

            Dictionary<string, string> one = new Dictionary<string, string>();
            one["c"] = item.Content;
            one["n"] = item.Note ?? String.Empty;
            payload.Add(one);
        }
        return payload;
    }

    private string BuildLastScore(int mid)
    {
        try
        {
            LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
            LearnSite.Model.Works work = LearnSite.BLL.TypingActivity.GetMyWork(mid, cook.Snum);
            if (work == null)
            {
                return String.Empty;
            }

            LearnSite.BLL.TypingWorkDetail detail = LearnSite.BLL.TypingActivity.ParseDetail(work.Wcode);
            if (detail == null)
            {
                return "上次成绩：" + (work.Wscore ?? 0).ToString() + " 学分。";
            }

            string scoreText = detail.Credit > 0
                ? detail.Credit.ToString() + " 学分（百分制 " + detail.Score.ToString() + " 分）"
                : detail.Score.ToString() + " 分";
            string lockedText = work.Wcheck ? "。教师已批阅，成绩已锁定" : String.Empty;

            return "上次成绩：" + scoreText + "，正确率 "
                + Math.Round(detail.Accuracy * 100, 1).ToString() + "%，速度 "
                + detail.Speed.ToString() + " 字/分" + lockedText + "。";
        }
        catch
        {
            return String.Empty;
        }
    }

    private void AlertBack(string message)
    {
        ActivityTitle = "打字练习";
        ModeName = "无法进入";
        ModeHint = message;
        TaskJson = "null";
    }
}
