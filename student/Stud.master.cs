using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Student_Stud : System.Web.UI.MasterPage
{
    protected string SiteTitle = "";
    private bool PointGameEnabled = true;
    private bool PointMineEnabled = true;

    /// <summary>
    /// 读取本班顶栏入口开关（Room.Rpointgame / Rpointmine），无班级数据时回落到 website.xml
    /// </summary>
    private void LoadPointEntrySwitches(LearnSite.Model.Cook cook)
    {
        try
        {
            if (cook.IsExist() && cook.Sgrade > 0 && cook.Sclass > 0)
            {
                LearnSite.Model.Room room = new LearnSite.BLL.Room().GetModel(cook.Sgrade, cook.Sclass);
                if (room != null)
                {
                    PointGameEnabled = room.Rpointgame;
                    PointMineEnabled = room.Rpointmine;
                    return;
                }
            }
        }
        catch { }

        PointGameEnabled = LearnSite.Common.XmlHelp.GetPointGame();
        PointMineEnabled = LearnSite.Common.XmlHelp.GetPointMine();
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
        LoadPointEntrySwitches(cook);
        if (!IsPostBack)
        {
            SiteTitle = LearnSite.Common.XmlHelp.SiteTitle();
            LiteralSiteTitle.Text = SiteTitle;

            // 课前检查门禁：开关开启且本节课未提交时，先完成检查再进入学生页
            if (cook.IsExist() && LearnSite.Common.CheckGate.Enabled()
                && LearnSite.Common.CheckGate.NeedSubmit(cook.Sid, cook.Sgrade, cook.Sclass)
                && LearnSite.Common.CheckGate.ShouldRedirect(Request.AppRelativeCurrentExecutionFilePath))
            {
                Response.Redirect("~/sub.aspx?url=" + HttpUtility.UrlEncode(Request.RawUrl), false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (cook.IsExist())
            {
                int timepass = LearnSite.Common.Computer.TimePassed();
                this.Page.Title = HttpUtility.UrlDecode(cook.Sname) + " " + cook.Snum+" ("+timepass+")";

                // 仅组长显示课后检查入口
                try
                {
                    System.Data.DataTable t = LearnSite.DBUtility.DbHelperSQL.Query(
                        "select top 1 Sleader from Students where Sid=" + cook.Sid.ToString()).Tables[0];
                    bool isLeader = t.Rows.Count > 0 && LearnSite.BLL.Check.B(t.Rows[0]["Sleader"]) == 1;
                    hlLeader.Visible = isLeader;
                    hlLeaderMobile.Visible = isLeader;
                }
                catch { }

                // 顶栏积分胶囊（积分系统开关或「我的积分」入口关闭时不显示）
                try
                {
                    if (LearnSite.Common.PointEngine.BoolCfg("EnablePoints", true)
                        && PointMineEnabled)
                    {
                        int balance = LearnSite.Common.PointEngine.Balance(cook.Sid);
                        LitPointCapsule.Text = "<a href=\"../student/point.aspx\" class=\"stud-coin\" title=\"我的积分\">"
                            + "<span class=\"ico\"><svg width=\"14\" height=\"14\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\"><circle cx=\"12\" cy=\"12\" r=\"9\"></circle><path d=\"M9 9h6M9 12h6M12 9v7\"></path></svg></span>"
                            + "<span>" + balance.ToString() + "</span></a>";
                        LitPointCapsuleMobile.Text = "<a href=\"../student/point.aspx\" class=\"stud-mobile-link stud-coin-mobile\">"
                            + "<span>我的积分</span><strong>" + balance.ToString() + "</strong></a>";
                    }
                }
                catch { }
            }
        }
        
        // 检查学习汇总开关状态
        bool summaryEnabled = false;
        if (Application["SummaryEnabled"] != null)
        {
            summaryEnabled = Convert.ToBoolean(Application["SummaryEnabled"]);
        }
        else if (Session["SummaryEnabled"] != null)
        {
            summaryEnabled = Convert.ToBoolean(Session["SummaryEnabled"]);
        }
        else
        {
            // 从XML配置文件读取
            string summarySetting = LearnSite.Common.XmlHelp.GetTypeName("EnableSummary");
            if (!string.IsNullOrEmpty(summarySetting))
            {
                summaryEnabled = Convert.ToBoolean(summarySetting);
            }
        }
        
        // 检查荣誉榜开关状态
        bool honorsEnabled = false;
        if (Application["HonorsEnabled"] != null)
        {
            honorsEnabled = Convert.ToBoolean(Application["HonorsEnabled"]);
        }
        else if (Session["HonorsEnabled"] != null)
        {
            honorsEnabled = Convert.ToBoolean(Session["HonorsEnabled"]);
        }
        else
        {
            // 从XML配置文件读取
            string honorsSetting = LearnSite.Common.XmlHelp.GetTypeName("EnableHonors");
            if (!string.IsNullOrEmpty(honorsSetting))
            {
                honorsEnabled = Convert.ToBoolean(honorsSetting);
            }
        }

        // 检查打字宝典开关状态
        bool typingEnabled = false;
        if (Application["TypingEnabled"] != null)
        {
            typingEnabled = Convert.ToBoolean(Application["TypingEnabled"]);
        }
        else if (Session["TypingEnabled"] != null)
        {
            typingEnabled = Convert.ToBoolean(Session["TypingEnabled"]);
        }
        else
        {
            // 从XML配置文件读取
            string typingSetting = LearnSite.Common.XmlHelp.GetTypeName("EnableTyping");
            if (!string.IsNullOrEmpty(typingSetting))
            {
                typingEnabled = Convert.ToBoolean(typingSetting);
            }
        }
        
        // 学生顶栏「游戏中心」「我的积分」入口开关
        bool pointGameEnabled = PointGameEnabled;
        if (hlPointGame != null)
        {
            hlPointGame.Visible = pointGameEnabled;
        }
        if (hlPointGameMobile != null)
        {
            hlPointGameMobile.Visible = pointGameEnabled;
        }

        // 根据开关状态控制链接显示
        if (hlTyping != null)
        {
            hlTyping.Visible = typingEnabled;
        }
        if (hlTypingMobile != null)
        {
            hlTypingMobile.Visible = typingEnabled;
        }
        if (hlSummary != null)
        {
            hlSummary.Visible = summaryEnabled;
        }
        if (hlSummaryMobile != null)
        {
            hlSummaryMobile.Visible = summaryEnabled;
        }
        if (hlHonors != null)
        {
            hlHonors.Visible = honorsEnabled;
        }
        if (hlHonorsMobile != null)
        {
            hlHonorsMobile.Visible = honorsEnabled;
        }
        // 检查小组讨论开关状态，控制悬浮聊天按钮显示
        bool groupChatEnabled = false;
        if (Application["GroupChatEnabled"] != null)
        {
            groupChatEnabled = Convert.ToBoolean(Application["GroupChatEnabled"]);
        }
        else if (Session["GroupChatEnabled"] != null)
        {
            groupChatEnabled = Convert.ToBoolean(Session["GroupChatEnabled"]);
        }
        else
        {
            // 从XML配置文件读取
            string groupChatSetting = LearnSite.Common.XmlHelp.GetTypeName("EnableGroupChat");
            if (!string.IsNullOrEmpty(groupChatSetting))
            {
                groupChatEnabled = Convert.ToBoolean(groupChatSetting);
            }
        }
        if (divGroupChat != null)
        {
            divGroupChat.Visible = groupChatEnabled;
        }
    }

}
