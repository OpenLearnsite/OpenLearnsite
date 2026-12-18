using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Student_Stud : System.Web.UI.MasterPage
{
    protected string SiteTitle = "";
    private bool PointGameEnabled = false;
    private bool PointMineEnabled = false;

    /// <summary>
    /// 读取本班顶栏入口开关（Room.Rpointgame / Rpointmine），默认关闭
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
                }
            }
        }
        catch { }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
        LoadPointEntrySwitches(cook);
        if (!IsPostBack)
        {
            SiteTitle = LearnSite.Common.XmlHelp.SiteTitle();
            LiteralSiteTitle.Text = SiteTitle;

            // 课前检查门禁：开关开启且本节课未提交时，先完成检查再进入学生页（模拟学生不参与课前检查）
            if (cook.IsExist() && !cook.IsSimiStu() && LearnSite.Common.CheckGate.Enabled(cook.Sgrade, cook.Sclass)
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
        
        // 学习汇总 / 荣誉榜 / 打字宝典 / 小组讨论：按本班 Room 取值
        //（教师在任一班级切换，会同步到他所有任教班级），本班未设置（NULL）时回落 website.xml
        bool summaryEnabled = LearnSite.Common.RoomSwitch.Summary(cook.Sgrade, cook.Sclass);
        
        // 检查荣誉榜开关状态
        bool honorsEnabled = LearnSite.Common.RoomSwitch.Honors(cook.Sgrade, cook.Sclass);

        // 检查打字宝典开关状态
        bool typingEnabled = LearnSite.Common.RoomSwitch.Typing(cook.Sgrade, cook.Sclass);
        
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
        // 小组讨论开关：按本班 Room 取值，控制悬浮聊天按钮显示
        bool groupChatEnabled = LearnSite.Common.RoomSwitch.GroupChat(cook.Sgrade, cook.Sclass);
        if (divGroupChat != null)
        {
            divGroupChat.Visible = groupChatEnabled;
        }

        // 网盘总开关：本班未勾选「网盘开关」时，学生顶栏隐藏「我的网盘」入口
        bool shareEnabled = false;
        try
        {
            shareEnabled = cook.IsExist() && cook.Sgrade > 0 && cook.Sclass > 0
                && new LearnSite.BLL.Room().IsRshare(cook.Sgrade, cook.Sclass);
        }
        catch { }
        if (hlShare != null)
        {
            hlShare.Visible = shareEnabled;
        }
        if (hlShareMobile != null)
        {
            hlShareMobile.Visible = shareEnabled;
        }
    }

}
