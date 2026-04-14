using System;

public partial class Teacher_scoresettings : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        if (!IsPostBack)
        {
            Master.Page.Title = LearnSite.Common.CookieHelp.SetMainPageTitle() + "综合得分比例设置";
            LoadConfig();
        }
    }

    private void LoadConfig()
    {
        LearnSite.BLL.ScoreConfig configBll = new LearnSite.BLL.ScoreConfig();
        LearnSite.Model.ScoreWeightConfig config = configBll.GetCurrentConfig();

        txtAttitude.Text = (config.AttitudeWeight * 100).ToString("F1");
        txtWork.Text = (config.WorkWeight * 100).ToString("F1");
        txtExam.Text = (config.ExamWeight * 100).ToString("F1");
        txtSignIn.Text = (config.SignInWeight * 100).ToString("F1");
        
        if (config.CalculateType == "cumulative")
        {
            rdoCumulative.Checked = true;
            rdoProportion.Checked = false;
        }
        else
        {
            rdoProportion.Checked = true;
            rdoCumulative.Checked = false;
        }

        UpdateTotal();
        UpdateFormulaLabels();
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            decimal attitude = decimal.Parse(txtAttitude.Text) / 100;
            decimal work = decimal.Parse(txtWork.Text) / 100;
            decimal exam = decimal.Parse(txtExam.Text) / 100;
            decimal signIn = decimal.Parse(txtSignIn.Text) / 100;

            decimal total = attitude + work + exam + signIn;
            if (Math.Abs((double)(total - 1m)) > 0.001)
            {
                ShowMessage("各项比例之和必须等于100%", "error");
                return;
            }

            LearnSite.BLL.ScoreConfig configBll = new LearnSite.BLL.ScoreConfig();
            LearnSite.Model.ScoreWeightConfig config = configBll.GetCurrentConfig();

            config.AttitudeWeight = attitude;
            config.WorkWeight = work;
            config.ExamWeight = exam;
            config.SignInWeight = signIn;
            config.CalculateType = rdoCumulative.Checked ? "cumulative" : "proportion";
            config.SUpdatetime = DateTime.Now;

            bool success = configBll.SaveConfig(config);

            if (success)
            {
                ShowMessage("设置保存成功！", "success");
                UpdateFormulaLabels();
            }
            else
            {
                ShowMessage("保存失败，请重试", "error");
            }
        }
        catch (FormatException)
        {
            ShowMessage("请输入有效的数字", "error");
        }
        catch (Exception ex)
        {
            ShowMessage("保存时发生错误: " + ex.Message, "error");
        }
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        LearnSite.BLL.ScoreConfig configBll = new LearnSite.BLL.ScoreConfig();
        bool success = configBll.ResetToDefault();

        if (success)
        {
            LoadConfig();
            ShowMessage("已恢复默认设置（表现30% + 作业40% + 测验20% + 签到10%）", "success");
        }
        else
        {
            ShowMessage("恢复失败，请重试", "error");
        }
    }

    private void UpdateTotal()
    {
        try
        {
            decimal attitude = decimal.Parse(txtAttitude.Text);
            decimal work = decimal.Parse(txtWork.Text);
            decimal exam = decimal.Parse(txtExam.Text);
            decimal signIn = decimal.Parse(txtSignIn.Text);

            decimal total = attitude + work + exam + signIn;
            lblTotal.Text = total.ToString("F1");

            if (Math.Abs((double)(total - 100)) > 0.001)
            {
                lblTotal.CssClass = "text-xl font-bold text-red-600";
            }
            else
            {
                lblTotal.CssClass = "text-xl font-bold text-green-600";
            }
        }
        catch
        {
            lblTotal.Text = "0";
            lblTotal.CssClass = "text-xl font-bold text-red-600";
        }
    }

    private void UpdateFormulaLabels()
    {
        lblAttitudeFormula.Text = txtAttitude.Text + "%";
        lblWorkFormula.Text = txtWork.Text + "%";
        lblExamFormula.Text = txtExam.Text + "%";
        lblSignInFormula.Text = txtSignIn.Text + "%";
    }

    private void ShowMessage(string message, string type)
    {
        lblMessage.Visible = true;
        lblMessage.Text = message;

        if (type == "success")
        {
            lblMessage.CssClass = "mt-4 block px-4 py-3 rounded-lg bg-green-100 text-green-800";
        }
        else
        {
            lblMessage.CssClass = "mt-4 block px-4 py-3 rounded-lg bg-red-100 text-red-800";
        }

        System.Threading.Thread.Sleep(2000);
    }

    protected void txtAttitude_TextChanged(object sender, EventArgs e)
    {
        UpdateTotal();
        UpdateFormulaLabels();
    }

    protected void txtWork_TextChanged(object sender, EventArgs e)
    {
        UpdateTotal();
        UpdateFormulaLabels();
    }

    protected void txtExam_TextChanged(object sender, EventArgs e)
    {
        UpdateTotal();
        UpdateFormulaLabels();
    }

    protected void txtSignIn_TextChanged(object sender, EventArgs e)
    {
        UpdateTotal();
        UpdateFormulaLabels();
    }
}