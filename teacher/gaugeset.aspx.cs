using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

/// <summary>
/// 课堂评价设置（teacher/gaugeset.aspx）——全局，写 website.xml。
///
/// 这里只定两件事：
///   ① 素养维度轴（雷达图画哪几个边）
///   ② 默认评价条目（新建学案的整课评价预填什么；条目带【维度】前缀）
///
/// 计分规则仍在「学期汇总中心 → 计分设置」里改（GaugeConfig.Save），本页不碰。
/// 之所以单独开一页而不是塞进 gaugeterm：这一页的受众是「备课前配置」，与「看成绩」不是同一个场景，
/// 且条目编辑器有一定高度，混在一起会让计分面板太长。
/// </summary>
public partial class Teacher_gaugeset : System.Web.UI.Page
{
    /// <summary>当前启用的轴清单（页面生命周期内缓存；保存后会刷新）</summary>
    private List<string> _axes;

    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        if (!IsPostBack)
        {
            Master.Page.Title = LearnSite.Common.CookieHelp.SetMainPageTitle() + "课堂评价设置";
            _axes = LearnSite.Common.GaugeDim.Axes();
            BindAll();
        }
    }

    // ══════════════ 绑定 ══════════════

    private void BindAll()
    {
        BindAxes();
        RepSelf.DataSource = LoadItems(LearnSite.Common.GaugeConfig.DefaultSelfItems, 6);
        RepSelf.DataBind();
        RepPeer.DataSource = LoadItems(LearnSite.Common.GaugeConfig.DefaultPeerItems, 3);
        RepPeer.DataBind();
        TxtCustomAxes.Text = string.Empty;
    }

    private void BindAxes()
    {
        List<string[]> rows = new List<string[]>();
        foreach (string[] c in LearnSite.Common.GaugeDim.Catalog)
        {
            rows.Add(c);
        }
        // 自定义轴（不在候选清单里的）也要显示成一行，否则重新打开页面时会被静默丢掉
        foreach (string ax in _axes)
        {
            if (!InCatalog(ax))
            {
                rows.Add(new string[] { ax, "自定义", "自己加的维度" });
            }
        }
        RepAxes.DataSource = rows;
        RepAxes.DataBind();
    }

    /// <summary>把配置里的条目文本拆成「维度 + 正文」，并补足到至少 minRows + 2 行（留两个空行给老师补写）</summary>
    private static List<string[]> LoadItems(string text, int minRows)
    {
        List<string[]> rows = LearnSite.Common.GaugeDim.SplitTagged(text);
        int want = rows.Count > minRows ? rows.Count + 2 : minRows + 2;
        while (rows.Count < want)
        {
            rows.Add(new string[] { string.Empty, string.Empty });
        }
        return rows;
    }

    protected void RepAxes_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
        {
            return;
        }
        string[] row = e.Item.DataItem as string[];
        if (row == null || row.Length < 3)
        {
            return;
        }

        CheckBox cb = e.Item.FindControl("CbAxis") as CheckBox;
        if (cb != null)
        {
            // CheckBox.Text 会被 HTML 编码，所以这里只放纯名称，标签/释义走两边的 Literal
            cb.Text = row[0];
            cb.Checked = _axes.Contains(row[0]);
        }

        Literal lt = e.Item.FindControl("LitTag") as Literal;
        if (lt != null)
        {
            string css = row[1] == "核心素养" ? "core" : (row[1] == "课堂表现" ? "perf" : "own");
            lt.Text = "<span class=\"gs2-tag " + css + "\">" + HttpUtility.HtmlEncode(row[1]) + "</span>";
        }

        Literal ld = e.Item.FindControl("LitDesc") as Literal;
        if (ld != null)
        {
            ld.Text = "<span class=\"gs2-ax-desc\">" + HttpUtility.HtmlEncode(row[2]) + "</span>";
        }
    }

    protected void RepItem_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
        {
            return;
        }
        string[] row = e.Item.DataItem as string[];
        if (row == null || row.Length < 2)
        {
            return;
        }

        Label lbl = e.Item.FindControl("LblNo") as Label;
        if (lbl != null)
        {
            lbl.Text = (e.Item.ItemIndex + 1).ToString();
        }

        DropDownList ddl = e.Item.FindControl("DDLDim") as DropDownList;
        if (ddl != null)
        {
            ddl.Items.Clear();
            ddl.Items.Add(new ListItem("— 未归类 —", string.Empty));
            // 只列「当前勾选的轴」——这样轴清单与条目维度天然一致，不会选出画不出来的维度
            foreach (string ax in _axes)
            {
                ddl.Items.Add(new ListItem(ax, ax));
            }
            string dim = row[0] == null ? string.Empty : row[0].Trim();
            ListItem hit = ddl.Items.FindByValue(dim);
            if (hit != null)
            {
                ddl.SelectedIndex = ddl.Items.IndexOf(hit);
                ddl.CssClass = hit.Value.Length > 0 ? "gs2-sel" : "gs2-sel no-dim";
            }
            else
            {
                // 条目写的维度不在轴清单里（例如老师刚取消勾选）→ 加进来并标黄，免得静默丢掉
                ListItem extra = new ListItem(dim + "（不在轴清单）", dim);
                ddl.Items.Add(extra);
                ddl.SelectedIndex = ddl.Items.IndexOf(extra);
                ddl.CssClass = "gs2-sel no-dim";
            }
        }

        TextBox tb = e.Item.FindControl("TxtItem") as TextBox;
        if (tb != null)
        {
            tb.Text = row[1] == null ? string.Empty : row[1];
        }
    }

    // ══════════════ 保存 ══════════════

    protected void BtnSave_Click(object sender, EventArgs e)
    {
        List<string> axes = CollectAxes();
        if (axes.Count < 3)
        {
            Msg("err", "至少要有 3 个素养维度 —— 雷达图少于 3 个边画不出来。请再勾选几个，或在自定义框里补上。");
            ReloadAll(axes);
            return;
        }

        string self = CollectItems(RepSelf);
        string peer = CollectItems(RepPeer);

        if (!LearnSite.Common.GaugeConfig.SaveDim(LearnSite.Common.GaugeDim.JoinAxes(axes), self, peer))
        {
            Msg("err", "保存失败：写 website.xml 出错，请检查站点根目录的写权限。");
            ReloadAll(axes);
            return;
        }

        int selfN = LearnSite.Common.GaugeDim.Split(self).Count;
        int peerN = LearnSite.Common.GaugeDim.Split(peer).Count;
        int orphan = CountOrphan(self + "\n" + peer, axes);

        string text = "已保存：" + axes.Count + " 个维度、" + selfN + " 条自评条目、" + peerN + " 条互评条目。";
        if (selfN == 0)
        {
            text = text + "　⚠️ 自评一条都没有，学生端就算开着自评也不会显示。";
        }
        if (orphan > 0)
        {
            text = text + "　⚠️ 另有 " + orphan + " 条条目的维度不在当前轴清单里，"
                + "它们在雷达图上会算作「未归类」（不影响学生填写与计分）。";
        }
        Msg("ok", text);
        ReloadAll(LearnSite.Common.GaugeDim.Axes());
    }

    protected void BtnReset_Click(object sender, EventArgs e)
    {
        if (!LearnSite.Common.GaugeConfig.ResetToDefault())
        {
            Msg("err", "恢复默认失败：写 website.xml 出错。");
            ReloadAll(LearnSite.Common.GaugeDim.Axes());
            return;
        }
        Msg("ok", "已恢复内置默认：维度轴与两套默认条目都还原了（计分规则也一并还原）。");
        ReloadAll(LearnSite.Common.GaugeDim.Axes());
    }

    // ══════════════ 取值 ══════════════

    /// <summary>① 勾选的维度（按候选清单顺序）+ 自定义框里追加的</summary>
    private List<string> CollectAxes()
    {
        List<string> list = new List<string>();
        foreach (RepeaterItem it in RepAxes.Items)
        {
            CheckBox cb = it.FindControl("CbAxis") as CheckBox;
            if (cb == null || !cb.Checked)
            {
                continue;
            }
            string name = cb.Text == null ? string.Empty : cb.Text.Trim();
            if (name.Length == 0 || name.Length > LearnSite.Common.GaugeDim.MaxNameLen)
            {
                continue;
            }
            if (!list.Contains(name))
            {
                list.Add(name);
            }
        }

        string custom = TxtCustomAxes.Text == null ? string.Empty : TxtCustomAxes.Text;
        string[] lines = custom.Replace("\r\n", "\n").Replace("\r", "\n").Split('\n');
        foreach (string line in lines)
        {
            string v = line == null ? string.Empty : line.Trim();
            if (v.Length == 0 || v.Length > LearnSite.Common.GaugeDim.MaxNameLen)
            {
                continue;
            }
            if (!list.Contains(v))
            {
                list.Add(v);
            }
        }
        return list;
    }

    /// <summary>把行列表拼成「【维度】内容」的多行文本（正文为空的行丢掉）</summary>
    private static string CollectItems(Repeater rep)
    {
        List<string[]> rows = new List<string[]>();
        foreach (RepeaterItem it in rep.Items)
        {
            TextBox tb = it.FindControl("TxtItem") as TextBox;
            if (tb == null)
            {
                continue;
            }
            string body = tb.Text == null ? string.Empty : tb.Text.Trim();
            if (body.Length == 0)
            {
                continue;
            }
            DropDownList ddl = it.FindControl("DDLDim") as DropDownList;
            string dim = (ddl == null || ddl.SelectedItem == null)
                ? string.Empty : (ddl.SelectedValue == null ? string.Empty : ddl.SelectedValue.Trim());
            rows.Add(new string[] { dim, body });
        }
        return LearnSite.Common.GaugeDim.ComposeLines(rows);
    }

    /// <summary>统计「写了维度但该维度不在轴清单里」的条目数（保存后提示老师）</summary>
    private static int CountOrphan(string text, List<string> axes)
    {
        int n = 0;
        foreach (string[] it in LearnSite.Common.GaugeDim.SplitTagged(text))
        {
            if (it[0].Length > 0 && !axes.Contains(it[0]))
            {
                n++;
            }
        }
        return n;
    }

    private static bool InCatalog(string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            return false;
        }
        foreach (string[] c in LearnSite.Common.GaugeDim.Catalog)
        {
            if (c[0] == name)
            {
                return true;
            }
        }
        return false;
    }

    private void ReloadAll(List<string> axes)
    {
        _axes = axes == null ? LearnSite.Common.GaugeDim.Axes() : axes;
        BindAll();
    }

    private void Msg(string kind, string text)
    {
        LitMsg.Text = "<div class=\"gs2-msg " + kind + "\">" + HttpUtility.HtmlEncode(text) + "</div>";
    }
}
