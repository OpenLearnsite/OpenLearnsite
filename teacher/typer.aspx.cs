using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Teacher_typer : System.Web.UI.Page
{
    LearnSite.Model.TeaCook tcook = new LearnSite.Model.TeaCook();
    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        if (!IsPostBack)
        {
            Master.Page.Title = LearnSite.Common.CookieHelp.SetMainPageTitle() + "打字文章浏览页面";
            if (Request.Cookies[LearnSite.Common.CookieHelp.teaCookieNname] != null)
            {
                // 文章列表改由 teacher/typercourse.ashx 按「级-课程」异步加载，这里只读设置
                LoadTypeSecondsSetting();
            }
            ButtonClearFinger.Attributes["OnClick"] = "return confirm('您确定删除英文指法成绩吗？');";
            ButtonClearType.Attributes["OnClick"] = "return confirm('您确定删除中文指法成绩吗？');";
            ButtonClearThis.Attributes["OnClick"] = "return confirm('您确定删除此速度以上的中文指法成绩吗？');";
        }
    }

    protected void ButtonClearType_Click(object sender, EventArgs e)
    {
        string Hid = tcook.Hid.ToString(); 
        if (!string.IsNullOrEmpty(Hid))
        {
            int rhid = Int32.Parse(Hid);
            LearnSite.BLL.Ptyper pbll = new LearnSite.BLL.Ptyper();
            pbll.DeleteMyAll(rhid);

            ButtonClearType.Enabled = false;
            labelmsg.Text = "清除所教班级学生中文打字成绩成功!";
        }
    }
    protected void ButtonClearThis_Click(object sender, EventArgs e)
    {
        string Hid = tcook.Hid.ToString(); 
        if (!string.IsNullOrEmpty(Hid))
        {
            int rhid = Int32.Parse(Hid);
            int OverPscore = int.Parse(DDLpscore.SelectedValue);
            LearnSite.BLL.Ptyper pbll = new LearnSite.BLL.Ptyper();
            pbll.DeleteOverScore(OverPscore,rhid);
            ButtonClearThis.Enabled = false;
            labelmsg.Text = "清除所教班级学生超过指定速度的打字成绩成功!";
        }
    }
    protected void ButtonClearFinger_Click(object sender, EventArgs e)
    {
        string Hid = tcook.Hid.ToString(); 
        if (!string.IsNullOrEmpty(Hid))
        {
            int rhid = Int32.Parse(Hid);

            LearnSite.BLL.Pfinger fbll = new LearnSite.BLL.Pfinger();
            fbll.ClearMyTb(rhid);

            ButtonClearType.Enabled = false;
            labelmsg.Text = "清除所教班级学生指法打字成绩成功!";
        }
    }
    protected void BtnTypeSet_Click(object sender, EventArgs e)
    {
        string url = "~/teacher/typerset.aspx";
        Response.Redirect(url, false);
    }

    /// <summary>
    /// 读取文章打字计时设置
    /// </summary>
    private void LoadTypeSecondsSetting()
    {
        string setting = LearnSite.Common.XmlHelp.GetTypeName("ArticleTypeSeconds");
        int seconds = 0;
        if (int.TryParse(setting, out seconds) && seconds > 0)
        {
            TxtTypeSeconds.Text = seconds.ToString();
        }
        else
        {
            TxtTypeSeconds.Text = "0";
        }
    }

    /// <summary>
    /// 保存文章打字计时设置
    /// </summary>
    protected void BtnSaveTypeSeconds_Click(object sender, EventArgs e)
    {
        int seconds = 0;
        if (!int.TryParse(TxtTypeSeconds.Text.Trim(), out seconds) || seconds < 0)
        {
            labelmsg.Text = "请输入合法的秒数（0 表示不限时）！";
            return;
        }
        if (seconds > 3600)
        {
            labelmsg.Text = "设置的时间不能超过3600秒！";
            return;
        }
        bool ok = LearnSite.Common.XmlHelp.SetTypeName("ArticleTypeSeconds", seconds.ToString());
        labelmsg.Text = ok
            ? "文章打字计时设置已保存：" + seconds + " 秒！"
            : "保存失败，请确认website.xml可写！";
    }
}
