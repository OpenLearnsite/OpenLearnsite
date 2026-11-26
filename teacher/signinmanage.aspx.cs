using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Newtonsoft.Json;

public partial class Teacher_signinmanage : System.Web.UI.Page
{
    LearnSite.Model.TeaCook tcook = new LearnSite.Model.TeaCook();
    protected List<ScoreOption> AddOptions = new List<ScoreOption>();
    protected List<ScoreOption> SubOptions = new List<ScoreOption>();

    protected void Page_Load(object sender, EventArgs e)
        {
            LearnSite.Common.CookieHelp.JudgeTeacherCookies();
            if (Request.Cookies[LearnSite.Common.CookieHelp.teaCookieNname] != null)
            {
                string Hid = tcook.Hid.ToString();
                if (!IsPostBack)
                {
                    Master.Page.Title = LearnSite.Common.CookieHelp.SetMainPageTitle() + "签到评价";
                    GradeClass();
                    showhouse();
                    ShowSigin();
                    ShowNoSigin();
                    HowManyWork();
                    ShowAttitudeApply();
                    LoadScoreOptions();
                    BindScoreOptions();
                    lblLastScore.Text = LearnSite.Common.XmlHelp.GetUnSignScore().ToString();
                }
                else
                {
                    showhouse();
                    ShowSigin();
                    ShowNoSigin();
                    HowManyWork();
                    ShowAttitudeApply();
                    LoadScoreOptions();
                    BindScoreOptions();
                }
            }
        }

    private void LoadScoreOptions()
    {
        string optionsJson = new LearnSite.BLL.GaugeScoreOption().GetJson();
        if (string.IsNullOrEmpty(optionsJson) || optionsJson == "0")
        {
            InitDefaultOptions();
        }
        else
        {
            try
            {
                var options = JsonConvert.DeserializeObject<ScoreOptions>(optionsJson);
                AddOptions = options.add ?? new List<ScoreOption>();
                SubOptions = options.sub ?? new List<ScoreOption>();
            }
            catch
            {
                InitDefaultOptions();
            }
        }
    }

    private void InitDefaultOptions()
    {
        AddOptions = new List<ScoreOption>
        {
            new ScoreOption { name = "保持卫生", score = 5, icon = "✨" },
            new ScoreOption { name = "纪律良好", score = 5, icon = "⭐" },
            new ScoreOption { name = "积极表现", score = 5, icon = "🌟" },
            new ScoreOption { name = "主动提问", score = 5, icon = "❓" },
            new ScoreOption { name = "作业优秀", score = 5, icon = "🏆" },
            new ScoreOption { name = "帮助同学", score = 5, icon = "🤝" }
        };

        SubOptions = new List<ScoreOption>
        {
            new ScoreOption { name = "凳子未放", score = 5, icon = "🪑" },
            new ScoreOption { name = "乱扔垃圾", score = 5, icon = "🗑️" },
            new ScoreOption { name = "乱动电脑", score = 5, icon = "💻" },
            new ScoreOption { name = "迟到早退", score = 5, icon = "⏳" },
            new ScoreOption { name = "上课说话", score = 5, icon = "🔊" },
            new ScoreOption { name = "扰乱课堂", score = 5, icon = "😠" }
        };

        SaveScoreOptions();
    }

    private void SaveScoreOptions()
    {
        // 快捷评语已入库（GaugeScoreOption 结构表）：整表替换
        List<LearnSite.Model.GaugeScoreOption> rows = new List<LearnSite.Model.GaugeScoreOption>();
        foreach (ScoreOption o in AddOptions)
        {
            rows.Add(new LearnSite.Model.GaugeScoreOption
            {
                Okind = "add",
                Oname = o.name,
                Oscore = o.score,
                Oicon = o.icon
            });
        }
        foreach (ScoreOption o in SubOptions)
        {
            rows.Add(new LearnSite.Model.GaugeScoreOption
            {
                Okind = "sub",
                Oname = o.name,
                Oscore = o.score,
                Oicon = o.icon
            });
        }
        new LearnSite.BLL.GaugeScoreOption().SaveAll(rows);
    }

    private void BindScoreOptions()
    {
        rptAddOptions.DataSource = AddOptions;
        rptAddOptions.DataBind();
        rptSubOptions.DataSource = SubOptions;
        rptSubOptions.DataBind();
    }

    private void GradeClass()
        {
            LearnSite.BLL.Room rm = new LearnSite.BLL.Room();
            DataTable dtGrade = rm.GetGrade(tcook.Hid);
            DDLgrade.DataSource = dtGrade;
            DDLgrade.DataTextField = "Rgrade";
            DDLgrade.DataValueField = "Rgrade";
            DDLgrade.DataBind();

            if (DDLgrade.Items.Count > 0)
            {
                int Rgrade = Int32.Parse(DDLgrade.SelectedValue);
                DataTable dtClass = rm.GetLimitClass(Rgrade);
                DDLclass.DataSource = dtClass;
                DDLclass.DataTextField = "Rclass";
                DDLclass.DataValueField = "Rclass";
                DDLclass.DataBind();

                DataTable currentClass = rm.GetCurrentTeachingClass(tcook.Hid);
                if (currentClass != null && currentClass.Rows.Count > 0)
                {
                    int currentGrade = Convert.ToInt32(currentClass.Rows[0]["Rgrade"]);
                    int currentClassNum = Convert.ToInt32(currentClass.Rows[0]["Rclass"]);
                    if (DDLgrade.Items.FindByValue(currentGrade.ToString()) != null)
                    {
                        DDLgrade.SelectedValue = currentGrade.ToString();
                        DataTable dtClassUpdated = rm.GetLimitClass(currentGrade);
                        DDLclass.DataSource = dtClassUpdated;
                        DDLclass.DataTextField = "Rclass";
                        DDLclass.DataValueField = "Rclass";
                        DDLclass.DataBind();
                        if (DDLclass.Items.FindByValue(currentClassNum.ToString()) != null)
                        {
                            DDLclass.SelectedValue = currentClassNum.ToString();
                        }
                    }
                }
            }
        }

    private void showhouse()
    {
        string pcroom = tcook.Hroom;
        if (!LearnSite.Common.XmlHelp.GetHouseMode())
        {
            LearnSite.BLL.Computers cbll = new LearnSite.BLL.Computers();
            DDLhouse.DataSource = cbll.CmpRoom();
            DDLhouse.DataTextField = "Pm";
            DDLhouse.DataValueField = "Pm";
            DDLhouse.DataBind();
        }
        else
        {
            LearnSite.BLL.House hbll = new LearnSite.BLL.House();
            DDLhouse.DataSource = hbll.GetListHouse();
            DDLhouse.DataTextField = "Hname";
            DDLhouse.DataValueField = "Hid";
            DDLhouse.DataBind();
        }
        if (DDLhouse.Items.FindByValue(pcroom) != null)
        {
            DDLhouse.SelectedValue = pcroom;
        }
    }

    protected void DDLgrade_SelectedIndexChanged(object sender, EventArgs e)
    {
        LearnSite.BLL.Room rm = new LearnSite.BLL.Room();
        int Rgrade = Int32.Parse(DDLgrade.SelectedValue);
        DataTable dtClass = rm.GetLimitClass(Rgrade);
        DDLclass.DataSource = dtClass;
        DDLclass.DataTextField = "Rclass";
        DDLclass.DataValueField = "Rclass";
        DDLclass.DataBind();
        ShowSigin();
        ShowNoSigin();
        HowManyWork();
        ShowAttitudeApply();
    }

    protected void DDLclass_SelectedIndexChanged(object sender, EventArgs e)
    {
        ShowSigin();
        ShowNoSigin();
        HowManyWork();
        ShowAttitudeApply();
    }

    protected void DDLhouse_SelectedIndexChanged(object sender, EventArgs e)
    {
        ShowSigin();
        ShowNoSigin();
        HowManyWork();
        ShowAttitudeApply();
    }

    protected void RBsort_SelectedIndexChanged(object sender, EventArgs e)
    {
        ShowSigin();
    }

    private void ShowSigin()
    {
        if (DDLgrade.Items.Count > 0 && DDLclass.Items.Count > 0)
        {
            int Rgrade = Int32.Parse(DDLgrade.SelectedValue);
            int Rclass = Int32.Parse(DDLclass.SelectedValue);
            DateTime dt = DateTime.Now;
            int Qyear = dt.Year;
            int Qmonth = dt.Month;
            int Qday = dt.Day;
            string SignSort = RBsort.SelectedValue;
            LabelToday.Text = "服务器日期校准：" + Qyear.ToString() + "年" + Qmonth.ToString() + "月" + Qday.ToString() + "日";
            LearnSite.BLL.Signin sg = new LearnSite.BLL.Signin();
            string pcroom = DDLhouse.SelectedValue;

            if (SignSort.Equals("3"))
            {
                LearnSite.Model.SeatCollect sctm = sg.StartSignTable(Rgrade, Rclass, Qyear, Qmonth, Qday, pcroom);
                DLonline.DataSource = sctm.Dt;
                DLonline.DataBind();
                DLonline.RepeatColumns = sctm.Column;
                Labelsigin.Text = sctm.Online.ToString();
            }
            else
            {
                DLonline.DataSource = sg.StartSignClass(Rgrade, Rclass, Qyear, Qmonth, Qday, SignSort);
                DLonline.DataBind();
                DLonline.RepeatColumns = 8;
                Labelsigin.Text = DLonline.Items.Count.ToString();
            }
            lblNoData.Visible = (((DataTable)DLonline.DataSource).Rows.Count == 0);
        }
    }

    /// <summary>
    /// 学生表现申请：列出本班今天待确认的申请
    /// </summary>
    private void ShowAttitudeApply()
    {
        if (DDLgrade.Items.Count == 0 || DDLclass.Items.Count == 0)
        {
            return;
        }
        int Rgrade = Int32.Parse(DDLgrade.SelectedValue);
        int Rclass = Int32.Parse(DDLclass.SelectedValue);
        DataTable dt = new LearnSite.BLL.AttitudeApply().GetTodayPending(Rgrade, Rclass);
        rptAttitudeApply.DataSource = dt;
        rptAttitudeApply.DataBind();
        lblApplyCount.Text = dt.Rows.Count > 0 ? "（待确认 " + dt.Rows.Count + " 条）" : "";
        lblApplyEmpty.Visible = dt.Rows.Count == 0;
    }

    /// <summary>
    /// 同意加分 / 忽略
    /// </summary>
    protected void rptAttitudeApply_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        int aaid;
        if (!int.TryParse(Convert.ToString(e.CommandArgument), out aaid))
        {
            return;
        }

        LearnSite.BLL.AttitudeApply abll = new LearnSite.BLL.AttitudeApply();
        LearnSite.Model.AttitudeApply model = abll.GetModel(aaid);
        if (model == null)
        {
            lblApplyMsg.Text = "申请不存在。";
            ShowAttitudeApply();
            return;
        }
        if (model.Aastatus != 0)
        {
            lblApplyMsg.Text = "该申请已处理。";
            ShowAttitudeApply();
            return;
        }

        if (e.CommandName == "approve")
        {
            string applyName = Server.UrlDecode(model.Aasname ?? "");
            List<int> qids = new List<int>();
            qids.Add(model.Aaqid);
            int rows = new LearnSite.BLL.Signin().AddAttitudeScoreList(qids, model.Aascore, "+" + model.Aatitle, model.Aacid, "申请表现");
            if (rows > 0)
            {
                abll.Handle(aaid, 1, tcook.Hid, tcook.Hname);
                lblApplyMsg.Text = "已为 " + applyName + " 加 " + model.Aascore + " 分（" + model.Aatitle + "）";
                ShowSigin();
            }
            else
            {
                lblApplyMsg.Text = "对应的签到记录不存在，未能加分。";
            }
        }
        else if (e.CommandName == "ignore")
        {
            string applyName = Server.UrlDecode(model.Aasname ?? "");
            abll.Handle(aaid, 2, tcook.Hid, tcook.Hname);
            lblApplyMsg.Text = "已忽略 " + applyName + " 的申请。";
        }

        ShowAttitudeApply();
    }

    private void ShowNoSigin()
    {
        if (DDLgrade.Items.Count > 0 && DDLclass.Items.Count > 0)
        {
            int Rgrade = Int32.Parse(DDLgrade.SelectedValue);
            int Rclass = Int32.Parse(DDLclass.SelectedValue);
            DateTime dt = DateTime.Now;
            int Qyear = dt.Year;
            int Qmonth = dt.Month;
            int Qday = dt.Day;
            LearnSite.BLL.Students sbll = new LearnSite.BLL.Students();
            int Syear = sbll.GetYear(Rgrade, Rclass);
            LearnSite.BLL.Signin sg = new LearnSite.BLL.Signin();
            DLnotline.DataSource = sg.StartNoSignClass(Rgrade, Rclass, Syear, Qyear, Qmonth, Qday);
            DLnotline.DataBind();
            Labelsigno.Text = DLnotline.Items.Count.ToString();
        }
    }

    private void HowManyWork()
    {
        if (DDLgrade.Items.Count > 0 && DDLclass.Items.Count > 0)
        {
            int Rgrade = Int32.Parse(DDLgrade.SelectedValue);
            int Rclass = Int32.Parse(DDLclass.SelectedValue);
            LearnSite.BLL.Works wbll = new LearnSite.BLL.Works();
            int i = 0;
            foreach (DataListItem item in DLonline.Items)
            {
                Label lb = (Label)item.FindControl("Labelattitude");
                if (lb != null && lb.Text.Length > 0)
                {
                    int workcount = Convert.ToInt32(lb.Text);
                    if (workcount > 0)
                        i++;
                }
            }
            Labelcount.Text = "已经提交作品共" + i.ToString() + "位";
        }
    }

    protected void DLonline_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        Color cr = Color.Silver;
        Label hl = (Label)e.Item.FindControl("HyperSname");
        string qname = hl.Text.Trim();
        if (!string.IsNullOrEmpty(qname))
        {
            hl.ForeColor = Color.Blue;
        }
        else
        {
            hl.ForeColor = Color.Gray;
        }
    }

    protected void DLnotline_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        Label hl = (Label)e.Item.FindControl("lbQname");
        hl.ForeColor = Color.Red;
    }

    protected void Btnrefresh_Click(object sender, ImageClickEventArgs e)
    {
        ShowSigin();
        ShowNoSigin();
        HowManyWork();
        ShowAttitudeApply();
    }

    protected void CBSelectAll_CheckedChanged(object sender, EventArgs e)
    {
        foreach (DataListItem item in DLonline.Items)
        {
            CheckBox cb = (CheckBox)item.FindControl("CBSelect");
            if (cb != null)
            {
                cb.Checked = CBSelectAll.Checked;
            }
        }
    }

    private List<int> GetSelectedSigninIds()
    {
        List<int> selectedIds = new List<int>();
        string selectedIdsStr = hidSelectedIds.Value;
        if (!string.IsNullOrEmpty(selectedIdsStr))
        {
            string[] ids = selectedIdsStr.Split(',');
            foreach (string id in ids)
            {
                int qid;
                if (int.TryParse(id.Trim(), out qid))
                {
                    selectedIds.Add(qid);
                }
            }
        }
        return selectedIds;
    }

    protected void BtnApplyScore_Click(object sender, EventArgs e)
    {
        string reason = hidScoreReason.Value;
        int result;
        int score = int.TryParse(hidScoreValue.Value, out result) ? result : 0;

        if (string.IsNullOrEmpty(reason) || score == 0)
        {
            lblEvalMsg.Text = "请选择评分项！";
            return;
        }

        List<int> selectedIds = GetSelectedSigninIds();

        if (selectedIds.Count == 0)
        {
            lblEvalMsg.Text = "请先选择学生！";
            return;
        }

        string idsInClause = string.Join(",", selectedIds);
        string escapedReason = reason.Replace("'", "''");
        int count = 0;

        string sql = "";
        if (score > 0)
        {
            sql = "UPDATE Signin SET Qattitude = ISNULL(Qattitude, 0) + " + score.ToString() + ", Qnote = '+" + escapedReason + "' WHERE Qid IN (" + idsInClause + ")";
        }
        else
        {
            sql = "UPDATE Signin SET Qattitude = ISNULL(Qattitude, 0) - " + Math.Abs(score).ToString() + ", Qnote = '-" + escapedReason + "' WHERE Qid IN (" + idsInClause + ")";
        }

        try
        {
            using (System.Data.SqlClient.SqlConnection conn = new System.Data.SqlClient.SqlConnection(LearnSite.DBUtility.SqlHelper.connectionString))
            {
                conn.Open();
                System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql, conn);
                count = cmd.ExecuteNonQuery();
            }
        }
        catch (Exception ex)
        {
            lblEvalMsg.Text = "错误: " + ex.Message + " SQL: " + sql;
            return;
        }

        if (score > 0)
        {
            lblEvalMsg.Text = string.Format("成功为 {0} 位学生加了 {1} 分（{2}）", count, score, reason);
        }
        else
        {
            lblEvalMsg.Text = string.Format("成功为 {0} 位学生扣了 {1} 分（{2}）", count, Math.Abs(score), reason);
        }

        ShowSigin();
        lblUnSignMsg.Text = "";
    }

    protected void BtnCustomScore_Click(object sender, EventArgs e)
    {
        string reason = hidScoreReason.Value;
        int result;
        int score = int.TryParse(hidScoreValue.Value, out result) ? result : 0;

        if (string.IsNullOrEmpty(reason) || score == 0)
        {
            lblEvalMsg.Text = "请填写自定义理由和分值！";
            return;
        }

        List<int> selectedIds = GetSelectedSigninIds();

        if (selectedIds.Count == 0)
        {
            lblEvalMsg.Text = "请先选择学生！";
            return;
        }

        string idsInClause = string.Join(",", selectedIds);
        string escapedReason = reason.Replace("'", "''");
        int count = 0;

        string sql = "";
        if (score > 0)
        {
            sql = "UPDATE Signin SET Qattitude = ISNULL(Qattitude, 0) + " + score.ToString() + ", Qnote = '+" + escapedReason + "' WHERE Qid IN (" + idsInClause + ")";
        }
        else
        {
            sql = "UPDATE Signin SET Qattitude = ISNULL(Qattitude, 0) - " + Math.Abs(score).ToString() + ", Qnote = '-" + escapedReason + "' WHERE Qid IN (" + idsInClause + ")";
        }

        try
        {
            using (System.Data.SqlClient.SqlConnection conn = new System.Data.SqlClient.SqlConnection(LearnSite.DBUtility.SqlHelper.connectionString))
            {
                conn.Open();
                System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql, conn);
                count = cmd.ExecuteNonQuery();
            }
        }
        catch (Exception ex)
        {
            lblEvalMsg.Text = "错误: " + ex.Message;
            return;
        }

        if (score > 0)
        {
            lblEvalMsg.Text = string.Format("成功为 {0} 位学生加了 {1} 分（{2}）", count, score, reason);
        }
        else
        {
            lblEvalMsg.Text = string.Format("成功为 {0} 位学生扣了 {1} 分（{2}）", count, Math.Abs(score), reason);
        }

        ShowSigin();
        lblUnSignMsg.Text = "";
    }

    protected void BtnUnSignSub_Click(object sender, EventArgs e)
    {
        if (DDLgrade.Items.Count > 0 && DDLclass.Items.Count > 0)
        {
            int result;
            int score = int.TryParse(hidUnSignScore.Value, out result) ? result : 0;

            if (score <= 0)
            {
                score = LearnSite.Common.XmlHelp.GetUnSignScore();
            }
            else
            {
                LearnSite.Common.XmlHelp.SetUnSignScore(score.ToString());
            }

            int Sgrade = Int32.Parse(DDLgrade.SelectedValue);
            int Sclass = Int32.Parse(DDLclass.SelectedValue);
            LearnSite.BLL.Signin signinBll = new LearnSite.BLL.Signin();
            int count = signinBll.SubScoreToUnsignStudents(Sgrade, Sclass, score, "未签到扣分");
            lblUnSignMsg.Text = string.Format("成功为 {0} 位未签到学生扣了 {1} 分", count, score);
            lblEvalMsg.Text = "";
            lblLastScore.Text = score.ToString();
            ShowSigin();
            ShowNoSigin();
        }
    }

    protected void BtnReturn_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/teacher/teachermanage.aspx", false);
    }
}

public class ScoreOptions
{
    public List<ScoreOption> add { get; set; }
    public List<ScoreOption> sub { get; set; }
}

public class ScoreOption
{
    public string name { get; set; }
    public int score { get; set; }
    public string icon { get; set; }
}
