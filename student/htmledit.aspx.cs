using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class student_htmledit : System.Web.UI.Page
{
    protected string Id = " ";
    protected string Owner = " ";
    protected string Mcontents = " ";
    protected string Snum = " ";
    protected string Lid = " ";
    protected string MyPage = "index.html";
    protected string HtmlContent = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            if (Request.QueryString["lid"] != null)
            {
                LearnSite.Common.CookieHelp.KickStudent();
                if (!IsPostBack)
                {
                    ShowMission();
                }
            }
        }
        else
        {
            LearnSite.Common.CookieHelp.JudgeStudentCookies();
        }
    }

    private void ShowMission()
    {
        string Lid = Request.QueryString["lid"].ToString();
        this.Lid = Lid;
        if (LearnSite.Common.WordProcess.IsNum(Lid))
        {
            LearnSite.BLL.ListMenu lbll = new LearnSite.BLL.ListMenu();
            LearnSite.Model.ListMenu lmodel = new LearnSite.Model.ListMenu();
            lmodel = lbll.GetModel(Int32.Parse(Lid));

            string Cid = lmodel.Lcid.ToString();
            string Mid = lmodel.Lxid.ToString();
            Id = Cid + "-" + Mid + "-" + Lid;

            if (!string.IsNullOrEmpty(Request.QueryString["html"]))
            {
                try
                {
                    string raw = Request.QueryString["html"];
                    string decoded = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(raw));
                    decoded = HttpUtility.UrlDecode(decoded);
                    MyPage = System.IO.Path.GetFileName(decoded);
                }
                catch
                {
                    MyPage = "index.html";
                }
            }

            LearnSite.Model.Mission model = new LearnSite.Model.Mission();
            LearnSite.BLL.Mission mn = new LearnSite.BLL.Mission();
            model = mn.GetModel(Int32.Parse(Mid));
            if (model != null)
            {
                LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
                Mcontents = HttpUtility.HtmlDecode(model.Mcontent);
                Owner = HttpUtility.UrlDecode(cook.Sname);
                Snum = cook.Snum;

                string filePath = Server.MapPath("../website/" + Snum + "/" + MyPage);
                if (System.IO.File.Exists(filePath))
                {
                    string text = System.IO.File.ReadAllText(filePath, System.Text.Encoding.UTF8);
                    HtmlContent = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(text));
                }
            }
        }
    }
    /// <summary>
    /// 字符串转base64
    /// </summary>
    /// <param name="str"></param>
    /// <returns></returns>
    private string Base64(string str)
    {
        byte[] b = System.Text.Encoding.Default.GetBytes(str);
        //转成 Base64 形式的 System.String  
        str = Convert.ToBase64String(b);
        return str;

    }
}