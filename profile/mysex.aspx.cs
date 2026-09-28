using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Profile_mysex : System.Web.UI.Page
{
    LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            if (!IsPostBack)
            {
                SetSex();//如果首次加载，则显示
                CanEdit();
            }            
        }
        else
        {
            LearnSite.Common.CookieHelp.JudgeStudentCookies();
        }
    }

    private void SetSex()
    {
        ListItem lim = new ListItem();
        lim.Text = "男";
        lim.Value = "男";
        DDLsex.Items.Add(lim);
        ListItem liw = new ListItem();
        liw.Text = "女";
        liw.Value = "女";
        DDLsex.Items.Add(liw);
        //选中当前性别，便于修改时看到真实值
        string curSex = Server.UrlDecode(cook.Sex);
        if (DDLsex.Items.FindByValue(curSex) != null)
        {
            DDLsex.SelectedValue = curSex;
        }
    }
    protected void Btnsex_Click(object sender, EventArgs e)
    {
        if (LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            string mynum = cook.Snum;
            string mysex = DDLsex.SelectedValue;
            LearnSite.BLL.Students bll = new LearnSite.BLL.Students();
            bll.UpdateSex(mynum, mysex);
            //更新当前登录会话cookie中的性别，使修改即时生效
            LearnSite.Common.CookieHelp.UpdateStudentCookiesItem("Sex", mysex);
            string msg = "修改性别成功！";
            LearnSite.Common.WordProcess.Alert(msg, this.Page);
        }
    }
    private void CanEdit()
    {
        int sclass = cook.Sclass;
        int sgrade = cook.Sgrade;
        LearnSite.BLL.Room rbll = new LearnSite.BLL.Room();
        if (rbll.GetRsexedit(sgrade, sclass))
        {
            Btnsex.Enabled = true;
        }
        else
        {
            Btnsex.Enabled = false;
            Labelstr.Text = "限制修改性别";
        }
    }
}