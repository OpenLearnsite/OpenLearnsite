using System;
using System.Data;
using System.Web.UI;

public partial class Student_myquestion : System.Web.UI.Page
{
    LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
    private int _cid = 0;
    // 已学学案只展示历史问答，不再显示提交按钮
    protected bool AskReadOnly = false;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            LearnSite.Common.CookieHelp.JudgeStudentCookies();
            return;
        }

        LearnSite.Common.CookieHelp.KickStudent();

        // 回发时也要重新确定学案与是否已学，供提交入口使用
        LoadCourse();
        if (!IsPostBack)
        {
            BindMyAsk();
        }
    }

    /// <summary>
    /// 读取学案信息、判断是否已学，并控制提问表单的显示
    /// </summary>
    private void LoadCourse()
    {
        int cid = 0;
        int.TryParse(Request.QueryString["cid"], out cid);
        if (cid <= 0)
        {
            _cid = 0;
            LabelCtitle.Text = "";
            PanelAskForm.Visible = false;
            LabelAskClosed.Visible = true;
            LabelAskClosed.Text = "未指定学案，无法提问。";
            LabelMyAskEmpty.Visible = true;
            return;
        }

        _cid = cid;
        LearnSite.Model.Courses model = new LearnSite.BLL.Courses().GetModel(cid);
        if (model == null)
        {
            LabelCtitle.Text = "";
            PanelAskForm.Visible = false;
            LabelAskClosed.Visible = true;
            LabelAskClosed.Text = "此学案不存在，无法提问。";
            LabelMyAskEmpty.Visible = true;
            return;
        }

        LabelCtitle.Text = model.Ctitle;
        AskReadOnly = IsCourseDone(cid);
        PanelAskForm.Visible = !AskReadOnly;
        LabelAskClosed.Visible = AskReadOnly;
    }

    /// <summary>
    /// 提交「我有问题」：问题写入 StuAsk，老师回复后由 BindMyAsk 展示
    /// </summary>
    protected void BtnAsk_Click(object sender, EventArgs e)
    {
        if (!LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            LearnSite.Common.CookieHelp.JudgeStudentCookies();
            return;
        }

        // 已学学案不允许再提交（按钮已隐藏，这里兜底防止直接回发）
        if (AskReadOnly || _cid <= 0)
        {
            return;
        }

        string content = (TBAsk.Text ?? "").Trim();
        if (content.Length == 0)
        {
            LblAskMsg.Text = "请输入你的问题。";
            return;
        }
        if (content.Length > 500)
        {
            content = content.Substring(0, 500);
        }

        LearnSite.BLL.StuAsk bll = new LearnSite.BLL.StuAsk();
        // Cookie 中的学号/姓名是 UrlEncode 后的，入库前还原为明文
        int id = bll.Ask(_cid, cook.Sid, Server.UrlDecode(cook.Snum ?? ""), Server.UrlDecode(cook.Sname ?? ""), cook.Sgrade, cook.Sclass, content);
        if (id <= 0)
        {
            LblAskMsg.Text = "提交失败，请稍后重试。";
            return;
        }

        TBAsk.Text = "";
        LblAskMsg.Text = "问题已提交，老师回复后会显示在下面。";
        BindMyAsk();
    }

    /// <summary>
    /// 绑定当前学生在本学案的提问与老师回复
    /// </summary>
    private void BindMyAsk()
    {
        if (_cid <= 0 || cook.Sid <= 0)
        {
            RptMyAsk.DataSource = null;
            RptMyAsk.DataBind();
            LabelMyAskEmpty.Visible = true;
            return;
        }

        LearnSite.BLL.StuAsk bll = new LearnSite.BLL.StuAsk();
        DataSet ds = bll.GetListByStudent(_cid, cook.Sid);
        RptMyAsk.DataSource = ds;
        RptMyAsk.DataBind();

        int total = (ds != null && ds.Tables.Count > 0) ? ds.Tables[0].Rows.Count : 0;
        LabelMyAskEmpty.Visible = total == 0;
    }

    /// <summary>
    /// 是否为「已学学案」：口径与 myinfo.aspx / mycourse.aspx 的「已学学案」列表一致
    /// （作品 / 调查 / 讨论回复 / 填表 / python 测评 / 阅读任务 六路并集）。
    /// 当前班级正在上的这一课不算已学，避免课堂上完成一个活动后提问按钮就消失。
    /// </summary>
    private bool IsCourseDone(int cid)
    {
        if (cid <= 0 || cook.Sid <= 0)
        {
            return false;
        }

        try
        {
            LearnSite.BLL.Room rbll = new LearnSite.BLL.Room();
            string curCid = rbll.GetRcid(cook.Sgrade, cook.Sclass);
            if (!string.IsNullOrEmpty(curCid) && curCid == cid.ToString())
            {
                return false;
            }

            int cterm = cook.ThisTerm;
            int cgrade = cook.Sgrade;
            string mysnum = cook.Snum;
            string mySid = cook.Sid.ToString();

            string allcids = "";
            allcids += new LearnSite.BLL.SurveyFeedback().ShowStuFeedbackCids(mysnum, cterm, cgrade);
            allcids += new LearnSite.BLL.Works().ShowStuDoneWorkCids(mysnum, cterm, cgrade);
            allcids += new LearnSite.BLL.TopicReply().ShowStuDoneReplyCids(mysnum, cterm, cgrade);
            allcids += new LearnSite.BLL.TxtFormBack().ShowStuDoneBackCids(mysnum, cterm, cgrade);
            allcids += new LearnSite.BLL.Solves().ShowStuDoneSovleCids(mySid, cterm.ToString(), cgrade.ToString());

            string rrr = cook.Syear.ToString() + cook.Sgrade.ToString() + cook.Sclass.ToString();
            LearnSite.BLL.MenuWorks kbll = new LearnSite.BLL.MenuWorks();
            allcids += kbll.readCids(0 - Int32.Parse(rrr));
            allcids += kbll.readCids(Int32.Parse(mySid));

            allcids = LearnSite.Common.WordProcess.SimpleWordsNew(allcids);
            if (string.IsNullOrEmpty(allcids))
            {
                return false;
            }

            string target = cid.ToString();
            string[] arr = allcids.Split(',');
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i].Trim() == target)
                {
                    return true;
                }
            }
        }
        catch
        {
            // 统计失败时按未学处理，保证学生仍能提问
        }
        return false;
    }
}
