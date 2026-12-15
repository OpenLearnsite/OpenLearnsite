using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI.WebControls;
using Newtonsoft.Json;

public partial class Student_applyattitude : System.Web.UI.Page
{
    LearnSite.Model.Cook cook = new LearnSite.Model.Cook();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            LearnSite.Common.CookieHelp.JudgeStudentCookies();
            return;
        }

        LearnSite.Common.CookieHelp.KickStudent();

        if (!IsPostBack)
        {
            BindPage();
        }
    }

    /// <summary>
    /// 绑定可加分的表现项、今日签到状态与本人今天的申请记录
    /// </summary>
    private void BindPage()
    {
        BindOptions();

        DataTable signin = new LearnSite.BLL.Signin().GetTodaySignin(cook.Snum);
        bool signed = signin != null && signin.Rows.Count > 0;
        bool hasOptions = RBLGauge.Items.Count > 0;

        if (!signed)
        {
            PanelForm.Visible = false;
            lblNotice.Text = "今天还未签到，签到后才能申请表现。";
            lblNotice.Visible = true;
        }
        else if (!hasOptions)
        {
            PanelForm.Visible = false;
            lblNotice.Text = "老师还未配置可加分的表现项。";
            lblNotice.Visible = true;
        }
        else
        {
            PanelForm.Visible = true;
            lblNotice.Visible = false;
            int attitude = signin.Rows[0]["Qattitude"] == DBNull.Value ? 0 : Convert.ToInt32(signin.Rows[0]["Qattitude"]);
            lblToday.Text = "今日表现：" + attitude + " 分";
            lblToday.Visible = true;
        }

        BindHistory();
    }

    /// <summary>
    /// 读取“加分”类表现项；库表未迁移或为空时沿用教师端的默认加分项
    /// </summary>
    private void BindOptions()
    {
        List<ApplyOption> list = LoadAddOptions();
        RBLGauge.Items.Clear();
        for (int i = 0; i < list.Count; i++)
        {
            RBLGauge.Items.Add(new ListItem(list[i].name + "  +" + list[i].score, i.ToString()));
        }
    }

    private List<ApplyOption> LoadAddOptions()
    {
        List<ApplyOption> list = new List<ApplyOption>();
        string json = new LearnSite.BLL.GaugeScoreOption().GetJson();
        if (!string.IsNullOrEmpty(json) && json != "0")
        {
            try
            {
                ScoreOptions data = JsonConvert.DeserializeObject<ScoreOptions>(json);
                if (data != null && data.add != null)
                {
                    foreach (ScoreOption o in data.add)
                    {
                        if (o != null && o.score > 0)
                        {
                            list.Add(new ApplyOption { name = o.name ?? "", score = o.score });
                        }
                    }
                }
            }
            catch
            {
                list.Clear();
            }
        }

        if (list.Count == 0)
        {
            list.Add(new ApplyOption { name = "保持卫生", score = 5 });
            list.Add(new ApplyOption { name = "纪律良好", score = 5 });
            list.Add(new ApplyOption { name = "积极表现", score = 5 });
            list.Add(new ApplyOption { name = "主动提问", score = 5 });
            list.Add(new ApplyOption { name = "作业优秀", score = 5 });
            list.Add(new ApplyOption { name = "帮助同学", score = 5 });
        }
        return list;
    }

    private void BindHistory()
    {
        DataTable dt = new LearnSite.BLL.AttitudeApply().GetTodayBySnum(cook.Snum);
        rptMy.DataSource = dt;
        rptMy.DataBind();
        lblNoHist.Visible = dt == null || dt.Rows.Count == 0;
    }

    protected void BtnSubmit_Click(object sender, EventArgs e)
    {
        int idx;
        if (!int.TryParse(RBLGauge.SelectedValue, out idx))
        {
            lblMsg.Text = "请选择一项表现。";
            return;
        }

        List<ApplyOption> list = LoadAddOptions();
        if (idx < 0 || idx >= list.Count)
        {
            lblMsg.Text = "请选择一项表现。";
            return;
        }

        DataTable signin = new LearnSite.BLL.Signin().GetTodaySignin(cook.Snum);
        if (signin == null || signin.Rows.Count == 0)
        {
            lblMsg.Text = "今天还未签到，无法申请。";
            return;
        }

        ApplyOption option = list[idx];
        LearnSite.Model.AttitudeApply model = new LearnSite.Model.AttitudeApply();
        model.Aaqid = Convert.ToInt32(signin.Rows[0]["Qid"]);
        model.Aacid = Convert.ToInt32(signin.Rows[0]["Qcid"]);
        model.Aasid = cook.Sid;
        // Cookie 里的学号/姓名是 UrlEncode 后的，入库前还原为明文
        model.Aasnum = Server.UrlDecode(cook.Snum ?? "");
        model.Aasname = Server.UrlDecode(cook.Sname ?? "");
        model.Aagrade = cook.Sgrade;
        model.Aaclass = cook.Sclass;
        model.Aatitle = option.name;
        model.Aascore = option.score;
        model.Aatime = DateTime.Now;
        model.Aastatus = 0;

        int newId = new LearnSite.BLL.AttitudeApply().Add(model);
        if (newId > 0)
        {
            lblMsg.Text = "已提交，等待老师确认。";
            RBLGauge.ClearSelection();
            BindHistory();
        }
        else
        {
            lblMsg.Text = "提交失败，请稍后重试。";
        }
    }

    protected string GetStatusText(object status)
    {
        int s = 0;
        int.TryParse(Convert.ToString(status), out s);
        if (s == 1) { return "已加分"; }
        if (s == 2) { return "已忽略"; }
        return "待确认";
    }

    protected string GetStatusCss(object status)
    {
        int s = 0;
        int.TryParse(Convert.ToString(status), out s);
        if (s == 1) { return "st1"; }
        if (s == 2) { return "st2"; }
        return "st0";
    }

    private class ApplyOption
    {
        public string name { get; set; }
        public int score { get; set; }
    }

    private class ScoreOptions
    {
        public List<ScoreOption> add { get; set; }
        public List<ScoreOption> sub { get; set; }
    }

    private class ScoreOption
    {
        public string name { get; set; }
        public int score { get; set; }
        public string icon { get; set; }
    }
}
