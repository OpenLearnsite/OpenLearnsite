using System;
using System.Collections.Generic;
using System.Text;
using System.Web;
using System.Web.UI.WebControls;
using LearnSite.Model;
using LearnSite.BLL;

public partial class exam_question_questionlist : System.Web.UI.Page
{
    protected TeaCook tcook = new TeaCook();
    protected int BankId { get; set; }
    protected bool IsSelectMode { get; set; }
    private const int PageSize = 20;

    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        if (!tcook.IsExist())
        {
            Response.Redirect("~/index.aspx");
            return;
        }

        int bankId;
        if (!int.TryParse(Request.QueryString["bankId"], out bankId))
        {
            // 如果没有指定题库，显示所有题库的题目供选择
            bankId = 0;
        }

        BankId = bankId;
        
        // 检查是否为选择模式
        IsSelectMode = Request.QueryString["select"] == "1";

        if (!IsPostBack)
        {
            LoadBankInfo();
            BindGradeFilter();
            BindKnowledgePoints();
            LoadFiltersFromQuery();

            int pageIndex = 1;
            if (!int.TryParse(Request.QueryString["page"], out pageIndex) || pageIndex < 1)
                pageIndex = 1;
            BindQuestions(pageIndex);
            
            if (IsSelectMode)
            {
                SetupSelectMode();
            }
        }
    }

    /// <summary>
    /// 年级筛选下拉（硬编码字典，见 LearnSite.Common.ExamDict）
    /// </summary>
    private void BindGradeFilter()
    {
        ddlGrade.Items.Clear();
        ddlGrade.Items.Add(new ListItem("全部年级", ""));
        foreach (var item in LearnSite.Common.ExamDict.Grades)
        {
            ddlGrade.Items.Add(new ListItem(item.Value, item.Key.ToString()));
        }
    }

    /// <summary>
    /// 知识点筛选下拉：只列出当前题库里已用到的知识点
    /// </summary>
    private void BindKnowledgePoints()
    {
        ddlKnowledgePoint.Items.Clear();
        ddlKnowledgePoint.Items.Add(new ListItem("全部知识点", ""));

        var questionBll = new LearnSite.BLL.ExamQuestion();
        foreach (string knowledgePoint in questionBll.GetKnowledgePoints(BankId))
        {
            ddlKnowledgePoint.Items.Add(new ListItem(knowledgePoint, knowledgePoint));
        }
    }

    /// <summary>
    /// 把 URL 上的筛选条件回填到控件（分页链接只携带查询串，不带 ViewState）
    /// </summary>
    private void LoadFiltersFromQuery()
    {
        SetDropDownValue(ddlType, Request.QueryString["type"]);
        SetDropDownValue(ddlDifficulty, Request.QueryString["difficulty"]);
        SetDropDownValue(ddlGrade, Request.QueryString["grade"]);
        SetDropDownValue(ddlKnowledgePoint, Request.QueryString["kp"]);
        txtKeyword.Text = Request.QueryString["keyword"] ?? "";
        txtTag.Text = Request.QueryString["tag"] ?? "";
    }

    private static void SetDropDownValue(DropDownList ddl, string value)
    {
        if (string.IsNullOrEmpty(value)) return;

        ListItem item = ddl.Items.FindByValue(value);
        if (item != null)
        {
            ddl.ClearSelection();
            item.Selected = true;
        }
    }

    private static int? ToNullableInt(string value)
    {
        int result;
        return int.TryParse(value, out result) ? (int?)result : null;
    }

    /// <summary>
    /// 当前筛选条件拼成查询串，供分页链接与导出复用
    /// </summary>
    private string BuildFilterQuery()
    {
        var sb = new StringBuilder();
        AppendQuery(sb, "type", ddlType.SelectedValue);
        AppendQuery(sb, "difficulty", ddlDifficulty.SelectedValue);
        AppendQuery(sb, "grade", ddlGrade.SelectedValue);
        AppendQuery(sb, "kp", ddlKnowledgePoint.SelectedValue);
        AppendQuery(sb, "keyword", txtKeyword.Text.Trim());
        AppendQuery(sb, "tag", txtTag.Text.Trim());
        return sb.ToString();
    }

    private static void AppendQuery(StringBuilder sb, string name, string value)
    {
        if (string.IsNullOrEmpty(value)) return;
        sb.Append('&').Append(name).Append('=').Append(HttpUtility.UrlEncode(value));
    }

    private void SetupSelectMode()
    {
        pnlNormalButtons.Visible = false;
        pnlSelectButtons.Visible = true;
        pnlSelectBar.Visible = true;
    }

    private void LoadBankInfo()
    {
        if (BankId > 0)
        {
            var bankBll = new LearnSite.BLL.ExamQuestionBank();
            var bank = bankBll.GetBankById(BankId);
            if (bank != null)
            {
                ltlBankName.Text = bank.BankName;
            }
        }
        else
        {
            ltlBankName.Text = "所有题库";
        }
    }

    private void BindQuestions(int pageIndex)
    {
        string knowledgePoint = ddlKnowledgePoint.SelectedValue;

        var questionBll = new LearnSite.BLL.ExamQuestion();
        var result = questionBll.GetQuestionList(
            BankId,
            pageIndex,
            PageSize,
            questionType: ToNullableInt(ddlType.SelectedValue),
            difficulty: ToNullableInt(ddlDifficulty.SelectedValue),
            keyword: txtKeyword.Text.Trim(),
            gradeId: ToNullableInt(ddlGrade.SelectedValue),
            knowledgePoint: string.IsNullOrEmpty(knowledgePoint) ? null : knowledgePoint,
            tag: txtTag.Text.Trim());
        var list = result.Item1;
        var total = result.Item2;
        rptQuestions.DataSource = list;
        rptQuestions.DataBind();

        // 分页（携带当前筛选条件）
        int totalPages = (total + PageSize - 1) / PageSize;
        string extraParams = BuildFilterQuery() + (IsSelectMode ? "&select=1" : "");
        ltlPagination.Text = BuildPagination(pageIndex, totalPages, extraParams);
    }

    private string BuildPagination(int currentPage, int totalPages, string extraParams = "")
    {
        if (totalPages <= 1) return "";

        var sb = new StringBuilder();

        if (currentPage > 1)
        {
            sb.Append(string.Format("<a href=\"?bankId={0}&page={1}{2}\">上一页</a>", BankId, currentPage - 1, extraParams));
        }

        int start = Math.Max(1, currentPage - 2);
        int end = Math.Min(totalPages, currentPage + 2);

        if (start > 1)
        {
            sb.Append(string.Format("<a href=\"?bankId={0}&page=1{1}\">1</a>", BankId, extraParams));
            if (start > 2) sb.Append("<span>...</span>");
        }

        for (int i = start; i <= end; i++)
        {
            if (i == currentPage)
            {
                sb.Append(string.Format("<span class=\"current\">{0}</span>", i));
            }
            else
            {
                sb.Append(string.Format("<a href=\"?bankId={0}&page={1}{2}\">{1}</a>", BankId, i, extraParams));
            }
        }

        if (end < totalPages)
        {
            if (end < totalPages - 1) sb.Append("<span>...</span>");
            sb.Append(string.Format("<a href=\"?bankId={0}&page={1}{2}\">{3}</a>", BankId, totalPages, extraParams, totalPages));
        }

        if (currentPage < totalPages)
        {
            sb.Append(string.Format("<a href=\"?bankId={0}&page={1}{2}\">下一页</a>", BankId, currentPage + 1, extraParams));
        }

        return sb.ToString();
    }

    protected void Filter_Changed(object sender, EventArgs e)
    {
        BindQuestions(1);
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        BindQuestions(1);
    }

    protected void rptQuestions_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "Delete")
        {
            long questionId = long.Parse(e.CommandArgument.ToString());
            var questionBll = new LearnSite.BLL.ExamQuestion();
            questionBll.DeleteQuestion(questionId);

            // 更新题库题目数量
            var bankBll = new LearnSite.BLL.ExamQuestionBank();
            bankBll.UpdateQuestionCount(BankId);

            BindQuestions(1);
        }
    }

    protected void rptQuestions_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        // 表头勾选框：仅普通模式（非试卷选题）下提供批量导出用的全选
        if (e.Item.ItemType == ListItemType.Header)
        {
            var ltlSelectHeader = e.Item.FindControl("ltlSelectHeader") as Literal;
            if (ltlSelectHeader != null && !IsSelectMode)
            {
                ltlSelectHeader.Text = "<input type=\"checkbox\" id=\"checkAllQuestions\" class=\"qu-check-all\" onclick=\"toggleAllQuestions(this)\" title=\"全选/全不选\" />";
            }
            return;
        }

        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            var question = e.Item.DataItem as LearnSite.Model.ExamQuestion;
            if (question != null)
            {
                var pnlNormalActions = e.Item.FindControl("pnlNormalActions") as Panel;
                var pnlSelectActions = e.Item.FindControl("pnlSelectActions") as Panel;
                
                if (pnlNormalActions != null && pnlSelectActions != null)
                {
                    pnlNormalActions.Visible = !IsSelectMode;
                    pnlSelectActions.Visible = IsSelectMode;
                }

                // 勾选框：供批量导出选择部分题目
                var ltlCheckbox = e.Item.FindControl("ltlCheckbox") as Literal;
                if (ltlCheckbox != null && !IsSelectMode)
                {
                    ltlCheckbox.Text = string.Format(
                        "<input type=\"checkbox\" class=\"qu-check\" value=\"{0}\" onclick=\"updateExportCount()\" />",
                        question.QuestionId);
                }
            }
        }
    }

    protected void btnConfirmSelect_Click(object sender, EventArgs e)
    {
        string selectedQuestionIds = selectedIds.Value;
        if (!string.IsNullOrEmpty(selectedQuestionIds))
        {
            Response.Redirect(string.Format("../paper/paperadd.aspx?qids={0}", selectedQuestionIds));
        }
        else
        {
            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('请至少选择一道题目！');", true);
        }
    }

    protected string GetTypeName(object type)
    {
        switch ((int)type)
        {
            case 1: return "单选";
            case 2: return "多选";
            case 3: return "判断";
            case 4: return "填空";
            case 5: return "简答";
            case 6: return "连线";
            case 7: return "分类";
            case 8: return "组合";
            case 9: return "多填空";
            case 10: return "下拉";
            case 11: return "打分";
            case 12: return "矩阵单选";
            case 13: return "矩阵多选";
            case 14: return "NPS";
            case 15: return "拖拽题";
            default: return "未知";
        }
    }

    protected string GetDifficultyName(object difficulty)
    {
        switch ((int)difficulty)
        {
            case 1: return "简单";
            case 2: return "中等";
            case 3: return "困难";
            default: return "未知";
        }
    }
}
