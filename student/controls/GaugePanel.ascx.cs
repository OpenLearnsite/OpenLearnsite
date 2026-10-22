using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;

/// <summary>
/// 环节评价 · 学生自评卡片
/// 宿主页面用法：
///   markup：  <ucGaugePanel:GaugePanel ID="ctlGauge" runat="server" />
///   code ：  Page_Load 里  ctlGauge.Bind(lid, cid, mid, requireSubmit);
/// 显示规则：
///   1) 该环节在 GaugeTask 里 Tself=1（教师端环节创建/编辑页开启自评）
///   2) 本环节不需要交作业，或学生已有该环节的完成记录（MenuWorks）
///   3) 例外：模拟学生（教师预览，Sid<=0）不受第 2 条限制，直接显示
/// 评价内容：
///   优先取 GaugeTask.TselfGid 指向的量规库条目（GaugeItem.Mitem）；
///   没有量规时取 TselfItems（一行一条的自定义单项）。
/// 档位：完全做到=3、大部分做到=2、需要加油=1。
/// 提交：POST 到 ~/student/gauge-save.ashx，写 GaugeFeedback（Frole=0 自评）。
/// </summary>
public partial class student_controls_GaugePanel : System.Web.UI.UserControl
{
    /// <summary>
    /// 自评档位口径一律来自 LearnSite.Common.GaugeItems。
    /// 教师端「学生自评查看」页（teacher/gaugeshow.aspx.cs）读的是同一份实现，
    /// 这样 GaugeFeedback.Fselect 里的「序号」在两端才指向同一条评价项。
    /// </summary>
    private static readonly int[] LEVEL_VALUES = LearnSite.Common.GaugeItems.LevelValues;
    private static readonly string[] LEVEL_LABELS = LearnSite.Common.GaugeItems.LevelLabels;
    private const int LEVEL_MAX = LearnSite.Common.GaugeItems.LevelMax;

    protected void Page_Load(object sender, EventArgs e)
    {
    }

    /// <summary>
    /// 渲染自评卡片。条件不满足时输出空字符串（页面上什么都看不到）。
    /// </summary>
    /// <param name="lid">ListMenu.Lid，环节关联键</param>
    /// <param name="cid">学案 Cid</param>
    /// <param name="mid">环节内容 id（ListMenu.Lxid）</param>
    /// <param name="requireSubmit">本环节是否需要提交作业</param>
    public void Bind(int lid, int cid, int mid, bool requireSubmit)
    {
        BindCore(lid, cid, mid, requireSubmit, false);
    }

    /// <summary>
    /// 宿主页面已经自行判断"可以显示"（例如填表页按 TxtFormBack 判断已提交）时使用。
    /// 只检查该环节是否开启自评，不再做提交状态判断。
    /// </summary>
    public void BindReady(int lid, int cid, int mid)
    {
        BindCore(lid, cid, mid, false, true);
    }

    /// <summary>
    /// 当前访问者是否为「模拟学生」（教师预览身份，Sid&lt;=0）。
    /// 宿主页面若在调用本控件之前自行做了提交判断（如填表页的 Done），
    /// 应当把条件写成「已提交 || IsPreviewStudent」，才能与 BindCore 的门控口径一致，
    /// 否则教师用模拟学生预览时依旧看不到卡片。
    /// </summary>
    public bool IsPreviewStudent
    {
        get
        {
            try
            {
                return new LearnSite.Model.Cook().IsSimiStu();
            }
            catch
            {
                return false;
            }
        }
    }

    private void BindCore(int lid, int cid, int mid, bool requireSubmit, bool assumeSubmitted)
    {
        LitPanel.Text = string.Empty;
        if (lid <= 0)
        {
            return;
        }

        LearnSite.Model.GaugeTask task = null;
        try
        {
            task = new LearnSite.BLL.GaugeTask().GetModelByLid(lid);
        }
        catch
        {
            task = null;
        }
        if (task == null || !(task.Tself.HasValue && task.Tself.Value))
        {
            return;
        }

        LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
        if (!cook.IsExist())
        {
            return;
        }

        if (!assumeSubmitted && requireSubmit && !cook.IsSimiStu())
        {
            // 模拟学生是教师预览身份（Sid<=0），按本产品既有惯例不受提交门控限制
            // （参见「说明必读」旧开发记录：模拟学生不用提交作品即可进入作品互评）。
            // 否则教师点「模拟学生」进学生端时，自评卡片永远不出现，无法预览效果。
            bool done = false;
            try
            {
                done = new LearnSite.BLL.MenuWorks().Exists(cook.Sid, lid);
            }
            catch
            {
                done = false;
            }
            if (!done)
            {
                return;
            }
        }

        List<string> items = LoadItems(task);
        if (items.Count == 0)
        {
            return;
        }

        int gid = task.TselfGid.HasValue ? task.TselfGid.Value : 0;
        Dictionary<int, int> picked = LoadPicked(lid, cook.Snum);

        LitPanel.Text = BuildHtml(lid, cid, mid, gid, items, picked);
    }

    /// <summary>
    /// 取评价条目：优先量规库，其次自定义单项。
    /// 实现统一放在 LearnSite.Common.GaugeItems，教师端查看页用的是同一个方法。
    /// </summary>
    private List<string> LoadItems(LearnSite.Model.GaugeTask task)
    {
        return LearnSite.Common.GaugeItems.LoadSelfItems(task);
    }

    /// <summary>取当前学生在这个环节已保存的自评（序号→档位）</summary>
    private Dictionary<int, int> LoadPicked(int lid, string snum)
    {
        Dictionary<int, int> map = new Dictionary<int, int>();
        try
        {
            DataSet ds = new LearnSite.BLL.GaugeFeedback().GetListByLidRole(lid, 0);
            if (ds == null || ds.Tables.Count == 0)
            {
                return map;
            }
            foreach (DataRow row in ds.Tables[0].Rows)
            {
                if (!ds.Tables[0].Columns.Contains("Fnum"))
                {
                    break;
                }
                string fnum = row["Fnum"] == null ? string.Empty : row["Fnum"].ToString();
                if (!string.Equals(fnum, snum, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }
                string fselect = (row["Fselect"] == null ? string.Empty : row["Fselect"].ToString());
                foreach (KeyValuePair<int, int> kv in LearnSite.Common.GaugeItems.ParseSelect(fselect))
                {
                    map[kv.Key] = kv.Value;
                }
            }
        }
        catch
        {
            // 读不到就当作未填写
        }
        return map;
    }

    private string BuildHtml(int lid, int cid, int mid, int gid, List<string> items, Dictionary<int, int> picked)
    {
        StringBuilder sb = new StringBuilder();
        string cssUrl = ResolveUrl("~/css/theme/student/gauge-panel.css");
        string jsUrl = ResolveUrl("~/js/gauge-panel.js");
        string postUrl = ResolveUrl("~/student/gauge-save.ashx");

        int answered = 0;
        int score = 0;
        for (int i = 1; i <= items.Count; i++)
        {
            int lv;
            if (picked.TryGetValue(i, out lv))
            {
                answered++;
                score += lv;
            }
        }
        int full = items.Count * LEVEL_MAX;
        bool allDone = answered >= items.Count;

        sb.Append("<link href=\"").Append(cssUrl).Append("\" rel=\"stylesheet\" />\n");
        sb.Append("<div class=\"gauge-panel\" data-lid=\"").Append(lid)
          .Append("\" data-cid=\"").Append(cid)
          .Append("\" data-mid=\"").Append(mid)
          .Append("\" data-gid=\"").Append(gid)
          .Append("\" data-count=\"").Append(items.Count)
          .Append("\" data-full=\"").Append(full)
          .Append("\" data-url=\"").Append(postUrl).Append("\">\n");

        sb.Append("  <div class=\"gauge-panel-head\">");
        sb.Append("<span class=\"gauge-panel-title\">我的自评</span>");
        if (allDone)
        {
            sb.Append("<span class=\"gauge-panel-state is-done\">已保存 ").Append(score).Append("/").Append(full).Append("</span>");
        }
        else
        {
            sb.Append("<span class=\"gauge-panel-state\">未填写</span>");
        }
        sb.Append("</div>\n");

        sb.Append("  <div class=\"gauge-panel-sub\">对照每一条，选择最符合自己的档位。教师端也为学生课堂自评预留了这个环节。</div>\n");
        sb.Append("  <ul class=\"gauge-list\">\n");

        for (int i = 0; i < items.Count; i++)
        {
            int idx = i + 1;
            int lv;
            picked.TryGetValue(idx, out lv);

            sb.Append("    <li class=\"gauge-item\" data-idx=\"").Append(idx).Append("\">");
            sb.Append("<div class=\"gauge-item-text\"><span class=\"gauge-item-no\">").Append(idx).Append(".</span>")
              .Append(HttpUtility.HtmlEncode(items[i])).Append("</div>");
            sb.Append("<div class=\"gauge-levels\">");
            for (int k = 0; k < LEVEL_VALUES.Length; k++)
            {
                AppendLevel(sb, idx, LEVEL_VALUES[k], LEVEL_LABELS[k], lv);
            }
            sb.Append("</div></li>\n");
        }
        sb.Append("  </ul>\n");

        sb.Append("  <div class=\"gauge-panel-foot\">");
        sb.Append("<span class=\"gauge-panel-tip\">已选择 <b class=\"gauge-panel-count\">").Append(answered)
          .Append("</b>/").Append(items.Count).Append(" 项</span>");
        sb.Append("<button type=\"button\" class=\"gauge-panel-submit\">");
        sb.Append(allDone ? "重新保存" : "保存自评");
        sb.Append("</button></div>\n");
        sb.Append("  <div class=\"gauge-panel-msg\"></div>\n");
        sb.Append("</div>\n");
        sb.Append("<script type=\"text/javascript\" src=\"").Append(jsUrl).Append("\"></script>\n");
        return sb.ToString();
    }

    private static void AppendLevel(StringBuilder sb, int idx, int value, string label, int picked)
    {
        bool on = (picked == value);
        sb.Append("<label class=\"gauge-level").Append(on ? " is-on" : string.Empty).Append("\">");
        sb.Append("<input type=\"radio\" name=\"gaugeItem").Append(idx).Append("\" value=\"").Append(value).Append("\"");
        if (on)
        {
            sb.Append(" checked=\"checked\"");
        }
        sb.Append(" /><span>").Append(label).Append("</span></label>");
    }
}
