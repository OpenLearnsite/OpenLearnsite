using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using LearnSite.Model;
using LearnSite.BLL;

public partial class exam_question_banklist : System.Web.UI.Page
{
    protected TeaCook tcook = new TeaCook();
    protected bool IsSelectMode { get; set; }

    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        if (!tcook.IsExist())
        {
            Response.Redirect("~/index.aspx");
            return;
        }

        // 检查是否为选择模式
        IsSelectMode = Request.QueryString["select"] == "1";

        if (!IsPostBack)
        {
            BindDicts();
            if (IsSelectMode)
            {
                SetupSelectMode();
            }
            BindBankList();
        }
    }

    /// <summary>
    /// 绑定年级下拉（硬编码字典，见 LearnSite.Common.ExamDict）
    /// </summary>
    private void BindDicts()
    {
        BindDict(ddlGrade, LearnSite.Common.ExamDict.Grades, "未设置");
        BindDict(ddlFilterGrade, LearnSite.Common.ExamDict.Grades, "全部年级");
    }

    /// <summary>
    /// 单元筛选下拉：列出全部教师题库里已用过的单元（题库在教师之间共享）
    /// </summary>
    private void BindUnitFilter()
    {
        string selected = ddlFilterUnit.SelectedValue;

        ddlFilterUnit.Items.Clear();
        ddlFilterUnit.Items.Add(new ListItem("全部单元", ""));
        var bankBll = new LearnSite.BLL.ExamQuestionBank();
        foreach (string unit in bankBll.GetUnits(null))
        {
            ddlFilterUnit.Items.Add(new ListItem(unit, unit));
        }

        ListItem item = ddlFilterUnit.Items.FindByValue(selected ?? "");
        if (item != null)
        {
            ddlFilterUnit.ClearSelection();
            item.Selected = true;
        }
    }

    private void BindDict(DropDownList ddl, Dictionary<int, string> dict, string allText = null)
    {
        ddl.Items.Clear();
        if (allText != null)
        {
            ddl.Items.Add(new ListItem(allText, ""));
        }
        foreach (var item in dict)
        {
            ddl.Items.Add(new ListItem(item.Value, item.Key.ToString()));
        }
    }

    private static int? ToNullableInt(string value)
    {
        int result;
        return int.TryParse(value, out result) ? (int?)result : null;
    }

    /// <summary>
    /// 选中下拉框中的字典项（值为空时不选）
    /// </summary>
    private static void SelectDictValue(DropDownList ddl, int? value)
    {
        string text = value.HasValue ? value.Value.ToString() : "";
        ListItem item = ddl.Items.FindByValue(text);
        ddl.ClearSelection();
        if (item != null) { item.Selected = true; }
        else { ddl.SelectedIndex = -1; }
    }

    /// <summary>
    /// 题库卡片上的年级/单元标签
    /// </summary>
    protected string GetBankTags(object gradeId, object unit)
    {
        var sb = new System.Text.StringBuilder();
        string grade = LearnSite.Common.ExamDict.GetGradeName(ToNullableInt(Convert.ToString(gradeId)));
        string unitName = Convert.ToString(unit);
        if (!string.IsNullOrEmpty(grade)) sb.Append("<span class=\"bank-tag\">").Append(grade).Append("</span>");
        if (!string.IsNullOrEmpty(unitName)) sb.Append("<span class=\"bank-tag\">").Append(unitName).Append("</span>");
        return sb.ToString();
    }

    /// <summary>
    /// 卡片上显示的题库创建者
    /// </summary>
    protected string GetBankOwnerName(object createBy)
    {
        string owner = Convert.ToString(createBy);
        if (string.IsNullOrEmpty(owner)) return "未记录";

        if (owner == tcook.Hid.ToString()) return "我";

        int hid;
        if (int.TryParse(owner, out hid))
        {
            var teacher = new LearnSite.BLL.Teacher().GetModelByCache(hid);
            if (teacher != null)
            {
                if (!string.IsNullOrEmpty(teacher.Hnick)) return teacher.Hnick;
                if (!string.IsNullOrEmpty(teacher.Hname)) return teacher.Hname;
            }
        }
        return "其他教师";
    }

    protected void Filter_Changed(object sender, EventArgs e)
    {
        BindBankList();
    }

    protected void btnClearFilter_Click(object sender, EventArgs e)
    {
        ddlFilterGrade.SelectedValue = "";
        ddlFilterUnit.SelectedValue = "";
        BindBankList();
    }

    private void SetupSelectMode()
    {
        ltlPageTitle.Text = "选择题库";
        pnlNormalButtons.Visible = false;
        pnlSelectButtons.Visible = true;
        pnlSelectTip.Visible = true;
    }

    protected string GetCardClick(object bankId)
    {
        if (IsSelectMode)
        {
            return string.Format("location.href='questionlist.aspx?bankId={0}&select=1'", bankId);
        }
        else
        {
            return string.Format("location.href='questionlist.aspx?bankId={0}'", bankId);
        }
    }

    private void BindBankList()
    {
        BindUnitFilter();

        var bankBll = new LearnSite.BLL.ExamQuestionBank();
        // teacherId 传 null：题库在教师之间共享，所有教师的题库都可查看和使用
        var list = bankBll.GetBankList(
            null,
            null,
            ToNullableInt(ddlFilterGrade.SelectedValue),
            ddlFilterUnit.SelectedValue);

        rptBanks.DataSource = list;
        rptBanks.DataBind();

        pnlEmpty.Visible = list.Count == 0;
    }

    protected void rptBanks_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        int bankId = int.Parse(e.CommandArgument.ToString());

        if (e.CommandName == "Edit")
        {
            var bankBll = new LearnSite.BLL.ExamQuestionBank();
            var bank = bankBll.GetBankById(bankId);
            // 共享题库：任何教师都可以编辑
            if (bank != null)
            {
                ltlModalTitle.Text = "编辑题库";
                hfBankId.Value = bankId.ToString();
                txtBankName.Text = bank.BankName;
                txtBankCode.Text = bank.BankCode ?? "";
                txtDescription.Text = bank.Description ?? "";
                SelectDictValue(ddlGrade, bank.GradeId);
                txtUnit.Text = bank.Unit ?? "";
                ClientScript.RegisterStartupScript(this.GetType(), "showModal",
                    "document.getElementById('bankModal').classList.add('show');", true);
            }
        }
        else if (e.CommandName == "Delete")
        {
            var bankBll = new LearnSite.BLL.ExamQuestionBank();
            // 共享题库：任何教师都可以删除
            bankBll.DeleteBank(bankId);
            BindBankList();
        }
    }

    protected void rptBanks_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var pnlActions = e.Item.FindControl("pnlActions") as Panel;
            if (pnlActions != null)
            {
                pnlActions.Visible = !IsSelectMode;
            }
        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(txtBankName.Text.Trim()))
        {
            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('请输入题库名称！');", true);
            return;
        }

        var bankBll = new LearnSite.BLL.ExamQuestionBank();

        if (string.IsNullOrEmpty(hfBankId.Value))
        {
            // 新建
            var bank = new LearnSite.Model.ExamQuestionBank
            {
                BankName = txtBankName.Text.Trim(),
                BankCode = txtBankCode.Text.Trim(), // BLL 层会自动生成（如果为空）
                GradeId = ToNullableInt(ddlGrade.SelectedValue),
                Unit = txtUnit.Text.Trim(),
                Description = txtDescription.Text.Trim(),
                CreateBy = tcook.Hid.ToString()
            };
            bankBll.AddBank(bank);
        }
        else
        {
            // 编辑（共享题库：任何教师都可以修改）
            var bank = bankBll.GetBankById(int.Parse(hfBankId.Value));
            if (bank != null)
            {
                bank.BankName = txtBankName.Text.Trim();
                bank.BankCode = txtBankCode.Text.Trim();
                bank.GradeId = ToNullableInt(ddlGrade.SelectedValue);
                bank.Unit = txtUnit.Text.Trim();
                bank.Description = txtDescription.Text.Trim();
                bank.UpdateBy = tcook.Hid.ToString();
                bankBll.UpdateBank(bank);
            }
        }

        BindBankList();
        ClientScript.RegisterStartupScript(this.GetType(), "hideModal", "hideModal();", true);
    }
}
