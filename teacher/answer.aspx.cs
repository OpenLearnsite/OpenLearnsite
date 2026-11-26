using System;
using System.Data;
using System.Web.UI.WebControls;

public partial class teacher_answer : System.Web.UI.Page
{
    LearnSite.Model.TeaCook tcook = new LearnSite.Model.TeaCook();
    private int _grade;
    private int _class;
    private int _cid;

    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        if (Request.Cookies[LearnSite.Common.CookieHelp.teaCookieNname] == null)
        {
            return;
        }

        ReadParams();

        LabelGradeClass.Text = (_grade > 0 && _class > 0) ? (_grade + "年级" + _class + "班") : "";
        if (_cid > 0)
        {
            LearnSite.Model.Courses model = new LearnSite.BLL.Courses().GetModel(_cid);
            LabelCtitle.Text = model == null ? "" : ("　学案：" + model.Ctitle);
        }
        else
        {
            LabelCtitle.Text = "　未指定学案";
        }

        if (_cid <= 0)
        {
            LabelNotice.Text = "未指定学案，无法查看本节课的学生提问。";
            LabelNotice.Visible = true;
            LabelCount.Text = "共 0 条，待回复 0 条";
            LabelEmpty.Visible = true;
            return;
        }

        if (!IsPostBack)
        {
            BindStuAsk();
        }
    }

    private void ReadParams()
    {
        int.TryParse(Convert.ToString(Request.QueryString["wgrade"]), out _grade);
        int.TryParse(Convert.ToString(Request.QueryString["wclass"]), out _class);
        int.TryParse(Convert.ToString(Request.QueryString["wcid"]), out _cid);
    }

    /// <summary>
    /// 绑定当前学案 + 当前班级的学生提问（未回复优先）
    /// </summary>
    private void BindStuAsk()
    {
        if (_cid <= 0 || _grade <= 0 || _class <= 0)
        {
            RptStuAsk.DataSource = null;
            RptStuAsk.DataBind();
            LabelCount.Text = "共 0 条，待回复 0 条";
            LabelEmpty.Visible = true;
            return;
        }

        LearnSite.BLL.StuAsk bll = new LearnSite.BLL.StuAsk();
        DataSet ds = bll.GetListByClass(_cid, _grade, _class);
        RptStuAsk.DataSource = ds;
        RptStuAsk.DataBind();

        int total = (ds != null && ds.Tables.Count > 0) ? ds.Tables[0].Rows.Count : 0;
        int pending = bll.CountUnanswered(_cid, _grade, _class);
        LabelCount.Text = "共 " + total + " 条，待回复 " + pending + " 条";
        LabelEmpty.Visible = total == 0;
    }

    protected void LnkRefresh_Click(object sender, EventArgs e)
    {
        LabelMsg.Text = "";
        BindStuAsk();
    }

    /// <summary>
    /// 老师回复某条学生提问
    /// </summary>
    protected void RptStuAsk_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName != "Reply")
        {
            return;
        }

        int sqid = 0;
        if (!int.TryParse(Convert.ToString(e.CommandArgument), out sqid) || sqid <= 0)
        {
            return;
        }

        TextBox tb = e.Item.FindControl("TBReply") as TextBox;
        string reply = tb == null ? "" : (tb.Text ?? "").Trim();
        if (reply.Length == 0)
        {
            BindStuAsk();
            LabelMsg.Text = "回复内容不能为空。";
            return;
        }

        new LearnSite.BLL.StuAsk().Reply(sqid, tcook.Hid, Server.UrlDecode(tcook.Hname ?? ""), reply);
        BindStuAsk();
        LabelMsg.Text = "回复已保存。";
    }
}
