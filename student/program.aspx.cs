using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Student_program : System.Web.UI.Page
{
    LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            if (Request.QueryString["lid"] != null)
            {
                if (!IsPostBack)
                {
                    ShowMission();
                    ShowIpWorkDone();
                    // 环节自评：提交作品后（MenuWorks 有记录）才在右边栏出现
                    if (LearnSite.Common.WordProcess.IsNum(LabelLid.Text)
                        && LearnSite.Common.WordProcess.IsNum(LabelMcid.Text)
                        && LearnSite.Common.WordProcess.IsNum(LabelMid.Text))
                    {
                        ctlGauge.Bind(Int32.Parse(LabelLid.Text), Int32.Parse(LabelMcid.Text), Int32.Parse(LabelMid.Text), true);
                    }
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
        if (Request.QueryString["lid"] != null)
        {
            string Lid = Request.QueryString["lid"].ToString();
            LabelLid.Text = Lid;
            if (LearnSite.Common.WordProcess.IsNum(Lid))
            {
                LearnSite.BLL.ListMenu lbll = new LearnSite.BLL.ListMenu();
                LearnSite.Model.ListMenu lmodel = new LearnSite.Model.ListMenu();
                lmodel = lbll.GetModel(Int32.Parse(Lid));
                if (lmodel != null)
                {
                    LabelMcid.Text = lmodel.Lcid.ToString();
                    LabelMid.Text = lmodel.Lxid.ToString();
                    LabelLtype.Text = lmodel.Ltype.ToString();//类型编号

                    LearnSite.Model.Mission model = new LearnSite.Model.Mission();
                    LearnSite.BLL.Mission mn = new LearnSite.BLL.Mission();

                    model = mn.GetModel(lmodel.Lxid.Value);
                    if (model != null)
                    {
                        LabelMtitle.Text = model.Mtitle;
                        Mcontent.InnerHtml = HttpUtility.HtmlDecode(model.Mcontent);
                        LabelUploadType.Text = model.Mfiletype;
                        CheckBack.Checked = model.Microworld;
                        if (model.Mcategory == 13)
                        {
                            CheckBlock.Checked = true;//python拼图编程
                        }
                        if (model.Mcategory == 14)
                        {
                            CheckBlockpy.Checked = true;//python积木编程
                        }
                    }
                }
                else
                {
                    Mcontent.InnerHtml = "此学案活动不存在！" + Lid;
                }
            }
        }
    }

    /// <summary>
    /// 开始按钮的文案随活动类型变化。
    /// 打字活动（Ltype=99）复用了像素创作的入口页，默认的“创作”说法不贴切，单独区分。
    /// </summary>
    private string StartButtonText(string scene)
    {
        bool isTyping = LabelLtype.Text == "99";
        switch (scene)
        {
            case "continue":
                return isTyping ? "继续打字" : "继续创作";
            case "view":
                return isTyping ? "查看成绩" : "查看作品";
            default:
                return isTyping ? "开始打字" : "开始创作";
        }
    }

    private void ShowIpWorkDone()
    {
        string Sname = cook.Sname;
        string Snum = cook.Snum;
        VoteLink.NavigateUrl = "~/student/myevaluate.aspx?mid=" + LabelMid.Text + "&cid=" + LabelMcid.Text;

        bool isTyping = LabelLtype.Text == "99";//打字活动（继承自像素创作卡片，文案需区分）

        LearnSite.BLL.Works bll = new LearnSite.BLL.Works();
        LearnSite.Model.Works work = new LearnSite.Model.Works();
        work = bll.GetModelByStu(Int32.Parse(LabelMid.Text), Snum);
        BtnScratch.Text = StartButtonText("start");
        Thumbnail.ImageUrl = "~/images/thumbnail.png";//finished.png
        if (work != null)
        {

            string Wurl = work.Wurl;
            string Wthumbnail = work.Wthumbnail;
            if (!string.IsNullOrEmpty(Wthumbnail))
            {
                Thumbnail.ImageUrl = Wthumbnail + "?temp=" + DateTime.Now.Millisecond.ToString();
                Wtitle.Text = HttpUtility.HtmlDecode(work.Wtitle);
            }
            else {
                Thumbnail.ImageUrl = "~/images/finished.png";
            }
            bool IsCheck = work.Wcheck;
            if (IsCheck)
            {
                Labelmsg.Text = isTyping ? "你的成绩已批阅！" : "你的作品已评分！";
                BtnScratch.Text = StartButtonText("view");
                //BtnScratch.Visible = false;
            }
            else
            {
                Labelmsg.Text = isTyping
                    ? "本次成绩还未批阅！<br/>可以再练一次并重新提交！"
                    : "您的作品还未评分!<br/>可以继续修改提交！";
                BtnScratch.Text = StartButtonText("continue");
            }
            if (work.Wpass)
            {
                ImagePass.Visible = true;
            }

        }
        if (Snum.StartsWith("s") && cook.Sid < 0)
        {
            BtnBegin.Visible = true;
            ButtonClear.Visible = true;
            BtnScratch.Visible = true;

            LearnSite.BLL.Room roomBll = new LearnSite.BLL.Room();
            bool isBegin = roomBll.IsRscratch(cook.Sgrade, cook.Sclass);
            Labelscratch.Text = isBegin ? "编程已开始!" : "编程未开始!";
            Labelscratch.Style["color"] = isBegin ? "green" : "red";
        }
        else
        {
            BtnBegin.Visible = false;
            ButtonClear.Visible = false;
        }
    }
    protected void BtnScratch_Click(object sender, EventArgs e)
    {
        int Qgrade = cook.Sgrade;
        int Qclass = cook.Sclass;
        string url = "";
        string ext = LabelUploadType.Text;
        string Lid = LabelLid.Text;
        string Ltype = LabelLtype.Text;
        switch (Ltype)
        {
            case "8":
                url = "~/student/python.aspx?lid=" + Lid;
                if (CheckBack.Checked)
                {
                    url = "~/student/turtleidle.aspx?lid=" + Lid;               
                }
                break;
            case "13":
                    url = "~/student/pythonblock.aspx?lid=" + Lid;

                    break;
            case "14":
                    url = "~/student/pythonblockly.aspx?lid=" + Lid;   
         
                break;
            case "5":
                url = "~/student/coding.aspx?lid=" + Lid;
                break;
            case "10":
                url = "~/student/mxgraph.aspx?lid=" + Lid;
                break;
            case "42":
                url = "~/student/newflowchart.aspx?lid=" + Lid;
                break;
            case "44"://Python常用库：Pyodide 在线编程页（按教师选择加载库）
                url = "~/student/pythonlib.aspx?lid=" + Lid;
                break;
            case "45"://在线Office（vibeoffice）
                url = "~/vibeoffice/open.aspx?lid=" + Lid;
                break;
            case "43":
                url = "~/student/mmake.aspx?lid=" + Lid;
                break;
            case "11":
                url = LearnSite.Common.CustomActivityCatalog.GetStudentEntryUrlByLid(Ltype, Lid);
                break;
            case "12":
                url = "~/student/htmleditor.aspx?lid=" + Lid;
                break;
            case "15":
                url = "~/student/kitymind.aspx?lid=" + Lid;
                break;
            case "16":
                url = "~/student/excel.aspx?lid=" + Lid;
                break;
            case "17":
            case "18":
            case "19":
            case "20":
            case "21":
            case "22":
            case "23":
            case "24":
            case "25":
            case "26":
            case "27":
            case "28":
            case "29":
            case "30":
            case "31":
            case "32":
            case "33":
            case "34":
            case "35":
            case "36":
            case "37":
                url = LearnSite.Common.CustomActivityCatalog.GetStudentEntryUrlByLid(Ltype, Lid);
                break;
            case "99"://打字活动
                url = "~/student/typing.aspx?lid=" + Lid;
                break;
            default:
                url = "#";
                break;
        }

        string Snum = cook.Snum;

        if (Snum.StartsWith("s"))
            Response.Redirect(url);
        else
        {
            LearnSite.BLL.Room bll = new LearnSite.BLL.Room();
            bool isBegin = bll.IsRscratch(Qgrade, Qclass);
            if (isBegin)
                Response.Redirect(url);
            else
                LearnSite.Common.WordProcess.Alert("活动还未开始，请任课教师在上课页面上方点击模拟学生，进入此活动页面点击开关指令按钮操作。", this.Page);
        }
    }

    protected void BtnBegin_Click(object sender, EventArgs e)
    {
        int Qgrade = cook.Sgrade;
        int Qclass = cook.Sclass;
        LearnSite.BLL.Room bll = new LearnSite.BLL.Room();
        bool isBegin = bll.IsRscratch(Qgrade, Qclass);
        if (isBegin)
        {
            bll.updateRscratch(Qgrade, Qclass, false);
            Labelscratch.Text = "编程未开始!";
            Labelscratch.Style["color"] = "red";
        }
        else
        {
            Labelscratch.Text = "编程已开始!";
            Labelscratch.Style["color"] = "green";
            bll.updateRscratch(Qgrade, Qclass, true);
        }
    }
    protected void ButtonClear_Click(object sender, EventArgs e)
    {
        // 仅允许教师模拟学生账号清除当前登录学生自己的提交记录
        if (!(cook.Snum.StartsWith("s") && cook.Sid < 0))
        {
            return;
        }

        if (Request.QueryString["lid"] != null)
        {
            string Lid = Request.QueryString["lid"].ToString();
            if (!LearnSite.Common.WordProcess.IsNum(Lid) || !LearnSite.Common.WordProcess.IsNum(LabelMid.Text))
            {
                return;
            }

            LearnSite.BLL.Works wbll = new LearnSite.BLL.Works();
            string Snum = cook.Snum;
            int wmid = Int32.Parse(LabelMid.Text);
            LearnSite.Model.Works mywork = wbll.GetModelByStu(wmid, Snum);
            if (mywork != null)
            {
                wbll.Delmywork(wmid, Snum);
            }

            LearnSite.BLL.MenuWorks kbll = new LearnSite.BLL.MenuWorks();
            kbll.DeleteMenuWork(cook.Sid, Int32.Parse(Lid));

            System.Threading.Thread.Sleep(200);
            ShowIpWorkDone();
        }
    }
}
