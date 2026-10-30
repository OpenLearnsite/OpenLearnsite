using System;
using System.Collections.Generic;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Newtonsoft.Json;

/// <summary>
/// 课堂表现评分弹窗（单人）。
///
/// 界面保持原样（评分下拉 5~-5 + 3 列快捷评语单选 + 自定义评语 + 确定），
/// v63 只改一件事：**保存方式由「覆盖」改为「累加」**
///   原来：SET Qattitude = 本次分值, Qnote = 本次评语      ← 后一次把前一次顶掉
///   现在：Qattitude = 原分 + 本次分值, Qnote = 原评语 + '; ' + 本次评语
/// 写入走 Dal.Signin.AddAttitudeScoreList（与 start.aspx 批量工具条同一个 SQL），
/// 全站只有「累加」一种颗粒度，老师不用再猜这次是覆盖还是追加。
///
/// ⚠️ Qnote 列宽：迁移 1.9.3.2 扩到 200 字符；没跑迁移时 SQL 里的 LEFT(...,@MaxLen)
///    会按当前列宽截断，不会报 8152。
/// </summary>
public partial class Teacher_attitude : System.Web.UI.Page
{
    /// <summary>ScoreOptions 读不到时的兜底（与改造前一致，保证功能不空）</summary>
    private static readonly string[,] Fallback = new string[,]
    {
        { "2", "乐于助人" }, { "1", "表现优秀" }, { "-1", "有开小差" },
        { "-2", "乱扔垃圾" }, { "-3", "上课迟到" }, { "-4", "损坏公物" }
    };

    protected void Page_Load(object sender, EventArgs e)
    {
        // v65：这个弹窗永远要显示**当下**的评价明细，禁止浏览器缓存
        //      （否则刚加的分 / 刚删的记录要手动刷新才看得到）
        Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
        Response.Cache.SetNoStore();
        Response.Expires = -1;

        if (!IsPostBack)
        {
            if (Request.Cookies[LearnSite.Common.CookieHelp.teaCookieNname] != null)
            {
                showAttitude();
            }
        }
    }

    /// <summary>快捷评语 = 计分设置里的加分项 + 减分项（与签到评价页同源）</summary>
    private void LoadQuickNotes()
    {
        RBLattitude.Items.Clear();
        try
        {
            string json = new LearnSite.BLL.GaugeScoreOption().GetJson();
            ScoreOptionsData data = null;
            if (!string.IsNullOrEmpty(json) && json != "0")
            {
                try
                {
                    data = JsonConvert.DeserializeObject<ScoreOptionsData>(json);
                }
                catch
                {
                    data = null;
                }
            }

            if (data != null)
            {
                AppendOptions(data.add, false);
                AppendOptions(data.sub, true);
            }
        }
        catch
        {
            // 读配置异常则走兜底
        }

        if (RBLattitude.Items.Count == 0)
        {
            for (int i = 0; i < Fallback.GetLength(0); i++)
            {
                RBLattitude.Items.Add(new ListItem(Fallback[i, 1], Fallback[i, 0]));
            }
        }
    }

    private void AppendOptions(List<ScoreOption> options, bool forceNegative)
    {
        if (options == null) return;
        foreach (ScoreOption o in options)
        {
            if (o == null || string.IsNullOrEmpty(o.name)) continue;
            // 加分项按录入值（可为负）；扣分项统一为负值
            int value = forceNegative ? -Math.Abs(o.score) : o.score;
            string text = string.IsNullOrEmpty(o.icon) ? o.name : o.icon + " " + o.name;
            // v66：value 必须唯一！分值只有 1 / -1 两种，12 条评语全同值
            //      ⇒ RadioButtonList 回发时按值找项，永远命中第一条，选别的等于没选。
            //      这里拼上序号（"1#0"），取值时再用 ParseScoreValue 还原分值。
            RBLattitude.Items.Add(new ListItem(text, value.ToString() + "#" + RBLattitude.Items.Count.ToString()));
        }
    }

    /// <summary>v66：从 "1#3" 这种唯一值里取回分值。</summary>
    private static int ParseScoreValue(string v)
    {
        if (string.IsNullOrEmpty(v)) { return 0; }
        int pos = v.IndexOf('#');
        string num = pos >= 0 ? v.Substring(0, pos) : v;
        int n;
        if (int.TryParse(num, out n)) { return n; }
        return 0;
    }

    private void showAttitude()
    {
        LoadQuickNotes();

        if (Request.QueryString["qname"] != null)
            Labelname.Text = Server.UrlDecode(Request.QueryString["qname"].ToString());

        // 评分下拉预置成该生当前分值（超出 ±5 就落到最近的一档，只是预置，不是上限）
        int att = 0;
        if (Request.QueryString["qattitude"] != null)
            int.TryParse(Request.QueryString["qattitude"], out att);
        if (att > 5) att = 5;
        if (att < -5) att = -5;
        ListItem cur = DDLatt.Items.FindByValue(att.ToString());
        if (cur != null)
        {
            DDLatt.ClearSelection();
            cur.Selected = true;
        }

        BindHistory();
    }

    // ════════════════════════════════════════════════════════════════
    //  v64：本课表现分明细
    //  数据源 = SigninScore（迁移 1.9.3.3），一条明细 = 一次加/扣分。
    //  × 删除：明细删掉 + Qattitude 退回 + Qnote 去掉这一条（见 Dal.Signin.DeleteScoreDetail）。
    // ════════════════════════════════════════════════════════════════
    private int CurQid()
    {
        int qid = 0;
        if (Request.QueryString["qid"] != null)
        {
            int.TryParse(Request.QueryString["qid"].ToString(), out qid);
        }
        return qid;
    }

    private void BindHistory()
    {
        int qid = CurQid();
        LearnSite.BLL.Signin sg = new LearnSite.BLL.Signin();
        System.Data.DataTable dt = qid > 0 ? sg.GetScoreDetails(qid) : new System.Data.DataTable();
        RptScore.DataSource = dt;
        RptScore.DataBind();
        LabelNoHist.Visible = (dt == null || dt.Rows.Count == 0);

        // 合计取 Signin.Qattitude（含 v64 之前累加的历史分），不是明细之和
        int total = 0;
        if (qid > 0)
        {
            LearnSite.Model.Signin m = sg.GetModel(qid);
            if (m != null && m.Qattitude.HasValue) { total = m.Qattitude.Value; }
        }
        LabelhistTotal.Text = (total > 0 ? "+" : "") + total.ToString();
    }

    protected void RptScore_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "Del")
        {
            int scid = 0;
            int.TryParse(Convert.ToString(e.CommandArgument), out scid);
            if (scid > 0)
            {
                new LearnSite.BLL.Signin().DeleteScoreDetail(scid);
                Labelmsg.Text = "已删除一条，分值已退回";
            }
        }
        BindHistory();
    }

    /// <summary>点快捷评语 → 分值同步到下拉框（评语文字在确定时一并写入）</summary>
    protected void RBLattitude_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (RBLattitude.SelectedItem == null) return;
        // v66：选区值带 "#序号"，先还原成真实分值再去下拉框里找
        int v = ParseScoreValue(RBLattitude.SelectedValue);
        ListItem score = DDLatt.Items.FindByValue(v.ToString());
        if (score != null)
        {
            DDLatt.ClearSelection();
            score.Selected = true;
        }
    }

    protected void Btnattitude_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["qid"] == null) return;

        int Qid = Int32.Parse(Request.QueryString["qid"].ToString());
        int qcid = 0;
        if (Request.QueryString["qcid"] != null)
        {
            int.TryParse(Request.QueryString["qcid"].ToString(), out qcid);
        }

        int delta = 0;
        int.TryParse(DDLatt.SelectedValue, out delta);

        string quick = (RBLattitude.SelectedItem == null) ? "" : RBLattitude.SelectedItem.Text.Trim();
        string custom = TextBox2.Text.Trim();

        if (delta == 0 && quick == "" && custom == "")
        {
            Labelmsg.Text = "请选择评分或填写评语";
            return;
        }

        // 评语：快捷评语 + 自定义，拼成一条；只有自定义就只写自定义
        StringBuilder sb = new StringBuilder();
        if (quick != "") sb.Append(quick);
        if (custom != "")
        {
            if (sb.Length > 0) sb.Append(" ");
            sb.Append(custom);
        }
        if (sb.Length == 0) sb.Append("手工评分");

        LearnSite.BLL.Signin sg = new LearnSite.BLL.Signin();
        sg.AddAttitudeScoreList(new List<int>(new int[] { Qid }), delta, sb.ToString(), qcid);
        BindHistory();   // v64：明细列表与合计立刻刷新

        Labelmsg.Text = "已累加 " + (delta > 0 ? "+" : "") + delta.ToString() + " 分，正在刷新…";
        Page.ClientScript.RegisterStartupScript(this.GetType(), "closemodal",
            "(function(){var p=window.parent;if(typeof p.notifyTeacherAttitudeModalSuccess==='function'){p.notifyTeacherAttitudeModalSuccess(true);}else if(typeof p['notifyLessonModalSuccess']==='function'){p['notifyLessonModalSuccess'](true);}})();", true);
    }

    public class ScoreOption
    {
        public string name { get; set; }
        public int score { get; set; }
        public string icon { get; set; }
    }

    public class ScoreOptionsData
    {
        public List<ScoreOption> add { get; set; }
        public List<ScoreOption> sub { get; set; }
    }
}
