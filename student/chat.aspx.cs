using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

public partial class student_chat : System.Web.UI.Page
{
    protected string Head = "";
    protected string Sname = "";
    protected string Snum = "";
    protected string Sgtitle = "";
    protected int Sgroup = 0;
    /// <summary>
    /// 小组聊天的隔离键：c{年级}-{班级}-g{组号}-{课次段}，按当前上课学案隔离，避免跨班跨课互相串聊
    /// </summary>
    protected string ChatScope = "";
    protected string serverIp = "";
    protected string ChatTransportMode = "websocket";
    protected string ChatPollUrl = "chatpoll.ashx";
    protected int ChatPollIntervalMs = 3000;
    protected string ChatWebSocketUrl = "";
    protected string ChatTransportHint = "正在连接服务器...";
    protected string ChatInitialStatusText = "正在连接服务器...";
    protected int ChatHistoryIndex = 0;

    protected string History = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (LearnSite.Common.CookieHelp.IsStudentLogin())
        {
                LearnSite.Common.CookieHelp.KickStudent();
                if (!IsPostBack)
                {
                    showInfo();
                }
        }
        else
        {
            LearnSite.Common.CookieHelp.JudgeStudentCookies();
        }
    }


    private void showInfo() {
        LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
        Sname = Server.UrlDecode(cook.Sname);
        Snum = cook.Snum;
        string Sex = Server.UrlDecode(cook.Sex);
        string imgurl = LearnSite.Common.Photo.GetStudentPhotoUrl(Snum, Sex);
        Head = imgurl.Replace("~", "..");
        LearnSite.BLL.Students dbll = new LearnSite.BLL.Students();
        Sgroup = dbll.GetSgroup(cook.Sid);
        Sgtitle = dbll.GetMySgtitle(cook.Sid);//根据自己的组号获取小组名称
        if (Sgtitle == "" && Sgroup > 0)
        {
            Sgtitle = "第" + Sgroup + "组";//未设置小组名称时给出默认名称，避免成员栏标题空白
        }
        ChatScope = LearnSite.Common.chathistory.BuildScope(cook.Sgrade, cook.Sclass, Sgroup);
        Rpteam.DataSource = dbll.Teamer(cook.Sgrade, cook.Sclass,Sgroup, Snum, Sname, Sex);
        Rpteam.DataBind();

        Rpemo.DataSource = dbll.Emo();
        Rpemo.DataBind();

        LearnSite.Common.chathistory.DiskInfo df = new LearnSite.Common.chathistory.DiskInfo(cook.Sid.ToString());
        Rpfile.DataSource = df.Dw;
        Rpfile.DataBind();

        History = LearnSite.Common.chathistory.get(ChatScope);//只加载本班本节课本组的记录
        if (History != "")
        {
            History = HttpUtility.UrlEncode(History).Replace("+", "%20");
        }

        ChatHistoryIndex = LearnSite.Common.chathistory.GetLatestIndex();
        serverIp = "";

        string chatHost = serverIp;
        if (string.IsNullOrEmpty(chatHost) && Request.Url != null)
        {
            chatHost = Request.Url.Host;
        }

        bool usePollingFallback = Request.IsSecureConnection;
        ChatTransportMode = usePollingFallback ? "polling" : "websocket";
        ChatPollUrl = ResolveUrl("~/student/chatpoll.ashx");
        ChatPollIntervalMs = 3000;
        ChatWebSocketUrl = usePollingFallback ? "" : "ws://" + chatHost + ":8188/";
        ChatTransportHint = usePollingFallback
            ? "当前为 HTTPS 访问，已启用兼容模式并自动刷新消息。"
            : "正在连接服务器...";
        ChatInitialStatusText = usePollingFallback
            ? "当前为 HTTPS 访问，正在切换兼容模式..."
            : "正在连接服务器...";
    }
}
