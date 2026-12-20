using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
public partial class Student_Scm : System.Web.UI.MasterPage
{
    protected string Cbanner = "";
    protected string SiteTitle = "";
    protected string ComposedLessonSummaryHtml = "";
    // 已完成活动的栏目 id 数组（JSON），供前端给对应导航按钮加绿色底色
    protected string ScmDoneLids = "[]";
    // 其中属于本课评价（Ltype=41）的栏目 id 数组（JSON），完成勾渲染成琥珀色
    protected string ScmGaugeLids = "[]";
    // 学生导航栏目位置：top=顶部（默认），left=活动内容左侧悬浮固定
    protected string ScmNavPos = "top";
    // 学习状态上报所需的学生信息
    protected string LsSnum = "";
    protected string LsSname = "";
    protected string LsSgrade = "0";
    protected string LsSclass = "0";
    protected string LsSid = "0";
    protected string LsCid = "0";
    protected string LsLid = "0";
    protected string LsLtitle = "";
    protected string LsLtype = "";
    // 当前学案号，供右下角「我有问题」浮窗使用（0 表示不在学案页）
    protected string AskCid = "0";
    LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
    protected void Page_Load(object sender, EventArgs e)
        {
            SiteTitle = LearnSite.Common.XmlHelp.SiteTitle();

            // 课前检查门禁：开关开启且本节课未提交时，先完成检查再进入学案（模拟学生不参与课前检查）
            if (!IsPostBack && cook.IsExist() && !cook.IsSimiStu() && LearnSite.Common.CheckGate.Enabled(cook.Sgrade, cook.Sclass)
                && LearnSite.Common.CheckGate.NeedSubmit(cook.Sid, cook.Sgrade, cook.Sclass)
                && LearnSite.Common.CheckGate.ShouldRedirect(Request.AppRelativeCurrentExecutionFilePath))
            {
                Response.Redirect("~/sub.aspx?url=" + HttpUtility.UrlEncode(Request.RawUrl), false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            LiteralSiteTitle1.Text = SiteTitle;
            LiteralSiteTitle2.Text = SiteTitle;
            
            // 初始化学生学习状态上报信息
            if (cook.IsExist())
            {
                LsSnum = cook.Snum;
                LsSname = cook.Sname;
                LsSgrade = cook.Sgrade.ToString();
                LsSclass = cook.Sclass.ToString();
                LsSid = cook.Sid.ToString();

                // 本班导航栏目位置由教师端"导航栏目"开关决定（Room.Rnavpos）
                LearnSite.BLL.Room rnavbll = new LearnSite.BLL.Room();
                ScmNavPos = (rnavbll.GetRnavpos(cook.Sgrade, cook.Sclass) == 1) ? "left" : "top";
            }
        if (!IsPostBack)
        {
            ShowListMenu();
        }
        // 小组讨论开关：按本班 Room 取值（教师端在任一班级切换会同步到他所有任教班级），
        // 本班未设置（NULL）时回落 website.xml；开启时才显示右下角"小组在线聊天"浮窗
        bool groupChatEnabled = LearnSite.Common.RoomSwitch.GroupChat(cook.Sgrade, cook.Sclass);
        // 用 FindControl 取控件，而不是直接引用 markup 自动生成的 divGroupChat 字段：
        // 同目录若存在重复的母版副本（同样声明 CodeFile="Scm.master.cs"），本文件会被二次编译，
        // 与那份旧 markup 合并时没有该字段，直接引用会报 CS0103。
        System.Web.UI.Control chatIcon = FindControl("divGroupChat");
        if (chatIcon != null)
        {
            chatIcon.Visible = groupChatEnabled;
        }

        // 右下角「我有问题」浮窗：处于某个学案（cid/lid）且本班开启「问题提问」开关（Room.Rstuask）时才显示
        AskCid = ResolveAskCid();
        bool stuAskEnabled = false;
        if (cook.IsExist())
        {
            try
            {
                stuAskEnabled = new LearnSite.BLL.Room().IsRstuask(cook.Sgrade, cook.Sclass);
            }
            catch
            {
                stuAskEnabled = false;
            }
        }
        System.Web.UI.Control askIcon = FindControl("divAsk");
        if (askIcon != null)
        {
            askIcon.Visible = (AskCid != "0") && stuAskEnabled;
        }
    }

    /// <summary>
    /// 解析当前学案号：优先 cid，其次由 lid 反查所属学案；不在学案页返回 "0"
    /// </summary>
    private string ResolveAskCid()
    {
        string cid = Request.QueryString["cid"];
        if (!string.IsNullOrEmpty(cid) && LearnSite.Common.WordProcess.IsNum(cid))
        {
            return cid;
        }
        string lid = Request.QueryString["lid"];
        if (!string.IsNullOrEmpty(lid) && LearnSite.Common.WordProcess.IsNum(lid))
        {
            LearnSite.Model.ListMenu lmodel = new LearnSite.BLL.ListMenu().GetModel(Int32.Parse(lid));
            if (lmodel != null)
            {
                return lmodel.Lcid.ToString();
            }
        }
        return "0";
    }

    private void AddLessonFirst(string CurWay, string Cid, string Ctitle)
    {
        MenuItem mic = new MenuItem();
        mic.Text = Ctitle;
        mic.ImageUrl = "~/images/home.gif";
        mic.SeparatorImageUrl = "../images/separate.gif";
        mic.NavigateUrl = "~/student/showcourse.aspx?cid=" + Cid;
        Menuact.Items.Add(mic);//添加本课导学菜单
    }

    private void AddReturn()
    {
        MenuItem ms = new MenuItem();
        ms.Text = "返回";
        ms.ImageUrl = "~/images/return.png";
        ms.NavigateUrl = "~/student/myinfo.aspx";
        Menuact.Items.Add(ms);
    }

    /// <summary>组长才显示课后检查入口。</summary>
    private void AddLeaderEntryIfNeeded()
    {
        if (cook.Sid <= 0) { return; }
        // 只有当教师在 teacher/start.aspx 上课页面开启「组长检查」开关后，学生导航才显示该入口
        if (!LearnSite.Common.RoomSwitch.LeaderCheck(cook.Sgrade, cook.Sclass)) { return; }
        try
        {
            DataTable t = LearnSite.DBUtility.DbHelperSQL.Query(
                "select top 1 Sleader from Students where Sid=" + cook.Sid.ToString()).Tables[0];
            if (t.Rows.Count == 0) { return; }
            if (LearnSite.BLL.Check.B(t.Rows[0]["Sleader"]) != 1) { return; }

            MenuItem mi = new MenuItem();
            mi.Text = "组长检查";
            mi.ImageUrl = "~/images/inquiry.png";
            mi.SeparatorImageUrl = "../images/separate.gif";
            mi.NavigateUrl = "~/student/leadercheck.aspx";
            Menuact.Items.Add(mi);
        }
        catch { }
    }

    private void ShowListMenu()
    {
        string myCid = "";
        string Lidstr = "";
        if (Request.QueryString["cid"] != null)
        {
            myCid = Request.QueryString["cid"].ToString();
        }
        else
        {
            if (Request.QueryString["lid"] != null)
            {
                Lidstr = Request.QueryString["lid"].ToString();
                if (LearnSite.Common.WordProcess.IsNum(Lidstr))
                {
                    LearnSite.Model.ListMenu lmodel = new LearnSite.Model.ListMenu();
                    LearnSite.BLL.ListMenu lbll = new LearnSite.BLL.ListMenu();
                    lmodel = lbll.GetModel(Int32.Parse(Lidstr));
                    if (lmodel != null)
                    {
                        myCid = lmodel.Lcid.ToString();
                    }
                }
            }
        }
        if (LearnSite.Common.WordProcess.IsNum(myCid))
        {
            int courseId = Int32.Parse(myCid);
            // 设置当前课程ID，供学习状态上报使用
            LsCid = myCid;

            string Uploadmode = LearnSite.Common.XmlHelp.GetUploadMode();
            string mUrl;
            switch (Uploadmode)
            {
                case "0":
                    mUrl = "mission";
                    break;
                case "1":
                    mUrl = "task";
                    break;
                default:
                    mUrl = "task";
                    break;
            }

            string CurWay = "";
            LearnSite.BLL.Courses cbll = new LearnSite.BLL.Courses();
            LearnSite.Model.Courses cmodel = cbll.GetModel(courseId);
            Cbanner = cbll.GetBanner(courseId).Replace("~", "../..");
            List<LearnSite.Common.AIActivityPlanComposedRuntimeBlockSummary> composedSummaries = LoadComposedRuntimeSummaries(cmodel, courseId);
            string Ctitle = " 首页 "; 
            AddLessonFirst(CurWay, myCid.ToString(), Ctitle);
            LearnSite.BLL.ListMenu lbll = new LearnSite.BLL.ListMenu();
            DataTable dt = lbll.GetShowedMenu(courseId).Tables[0];
            int dcount = dt.Rows.Count;

            if (dcount > 0)
            {
                string sepUrl = "../images/separate.gif";
                string urlarrow = "~/images/arrow.png";
                string urllocker = "~/images/locker.png";
                string urlfinish = "~/images/finish.png";
                LearnSite.BLL.Works wbll = new LearnSite.BLL.Works();
                LearnSite.BLL.MenuWorks kbll = new LearnSite.BLL.MenuWorks();
                bool ispass = false;
                LearnSite.BLL.Room rbll = new LearnSite.BLL.Room();
                ispass = rbll.GetRpass(cook.Sgrade, cook.Sclass);
                int lcount = dcount;
                if (ispass)
                {
                    string lidall = "";
                    for (int i = 0; i < dcount; i++)
                    {
                        string Lid = dt.Rows[i]["lid"].ToString();
                        lidall = lidall + "'" + Lid + "'";
                        if (i < dcount - 1)
                            lidall = lidall + ",";
                    }
                    lcount = kbll.GetMyLidCount(cook.Sid, lidall);
                }

                // 已完成活动的栏目 id 集合：MenuWorks 存在该生该栏目的记录即视为已完成，
                // 用于学生导航按钮的绿色底色（与闯关模式无关，普通模式同样生效）
                HashSet<int> doneLids = new HashSet<int>();
                // 其中「本课评价」与「带自评的活动」完成标识用琥珀色勾，与作品上交的绿勾区分
                HashSet<int> gaugeDoneLids = new HashSet<int>();
                // 该生已完成自评（GaugeFeedback.Frole=0）的栏目 id
                HashSet<int> selfEvalLids = new HashSet<int>();
                // 该生已提交过的收集表 id（QfData.Qid）
                HashSet<int> submittedQids = new HashSet<int>();
                if (cook.Sid > 0)
                {
                    System.Collections.ArrayList myLids = kbll.GetMyListLid(cook.Sid);
                    foreach (object myLid in myLids)
                    {
                        int lidValue;
                        if (int.TryParse(Convert.ToString(myLid), out lidValue))
                        {
                            doneLids.Add(lidValue);
                        }
                    }

                    // 本课评价（Ltype=41）与环节自评：该生在 GaugeFeedback 里写过该栏目的评价记录
                    // （自评 Frole=0、组内互评 Frole=1，两者 Fsid 均为本人；Fwid 空或 0 表示非作品互评）
                    // 即视为该栏目已完成，与"作品上交"同样并入完成集合，导航上显示绿色完成标识。
                    try
                    {
                        LearnSite.BLL.GaugeFeedback fbll = new LearnSite.BLL.GaugeFeedback();
                        DataSet fbds = fbll.GetList("Fsid=" + cook.Sid.ToString()
                            + " and (Fwid is null or Fwid = 0)");
                        if (fbds != null && fbds.Tables.Count > 0 && fbds.Tables[0].Columns.Contains("Flid"))
                        {
                            bool hasRole = fbds.Tables[0].Columns.Contains("Frole");
                            foreach (DataRow frow in fbds.Tables[0].Rows)
                            {
                                int flidValue;
                                if (int.TryParse(Convert.ToString(frow["Flid"]), out flidValue) && flidValue > 0)
                                {
                                    doneLids.Add(flidValue);
                                    // Frole=0 是自评（学生自己在环节上完成的评价），用于判定"自评已完成"
                                    if (hasRole)
                                    {
                                        int roleValue;
                                        if (int.TryParse(Convert.ToString(frow["Frole"]), out roleValue) && roleValue == 0)
                                        {
                                            selfEvalLids.Add(flidValue);
                                        }
                                    }
                                }
                            }
                        }
                    }
                    catch
                    {
                        // 评价数据异常时不阻断导航的其它完成标识
                    }

                    // 收集表（Ltype=40）的提交证据写在 QfData，不写 MenuWorks；
                    // 该生交过哪张收集表就视为对应栏目已完成，并入完成集合（绿色完成标识）。
                    try
                    {
                        DataSet qfds = new LearnSite.BLL.QfData().GetSubmittedQidsBySid(cook.Sid);
                        if (qfds != null && qfds.Tables.Count > 0 && qfds.Tables[0].Columns.Contains("Qid"))
                        {
                            foreach (DataRow qfrow in qfds.Tables[0].Rows)
                            {
                                int qidValue;
                                if (int.TryParse(Convert.ToString(qfrow["Qid"]), out qidValue))
                                {
                                    submittedQids.Add(qidValue);
                                }
                            }
                        }
                    }
                    catch
                    {
                        // 收集表数据异常时不阻断导航的其它完成标识
                    }
                }
                for (int i = 0; i < dcount; i++)
                {
                    string Lid = dt.Rows[i]["lid"].ToString();
                    string Lsort = dt.Rows[i]["Lsort"].ToString();
                    string Ltype = dt.Rows[i]["Ltype"].ToString();
                    string Lxidstr = dt.Rows[i]["Lxid"].ToString();
                    string Ltitlestr = dt.Rows[i]["Ltitle"].ToString();
                    // 收集表（Ltype=40）：本人已提交（QfData 有 Qid+Sid）即视为已完成
                    if (Ltype == "40")
                    {
                        int qidOfLid, lidOfQf;
                        if (int.TryParse(Lxidstr, out qidOfLid) && submittedQids.Contains(qidOfLid)
                            && int.TryParse(Lid, out lidOfQf))
                        {
                            doneLids.Add(lidOfQf);
                        }
                    }
                    // 本课评价（Ltype=41），或带自评且该生自评已完成的活动：导航完成勾用琥珀色
                    int gaugeLidValue;
                    // 收集表（Ltype=40）按你的要求固定用绿色勾，不参与自评黄色勾
                    if (int.TryParse(Lid, out gaugeLidValue) && doneLids.Contains(gaugeLidValue)
                        && (Ltype == "41" || (Ltype != "40" && selfEvalLids.Contains(gaugeLidValue))))
                    {
                        gaugeDoneLids.Add(gaugeLidValue);
                    }
                    // 隐藏标记：发布但被教师隐藏的栏目，学生看得到名称却点不进去
                    bool lidHidden = false;
                    if (dt.Columns.Contains("Lhide"))
                    {
                        string hideStr = dt.Rows[i]["Lhide"].ToString();
                        lidHidden = (hideStr == "1") || (hideStr.ToLower() == "true");
                    }

                    MenuItem ma = new MenuItem();
                    ma.Text = BuildMenuTitle(Lid, Ltitlestr, composedSummaries);
                    ma.SeparatorImageUrl = sepUrl;
                    ma.ImageUrl = urlarrow;

                    switch (Ltype)
                    {
                        case "1":
                            ma.ImageUrl = "~/images/mission.png";
                            ma.NavigateUrl = "~/student/showmission.aspx?lid=" + Lid;
                            break;
                        case "2":
                            ma.ImageUrl = "~/images/survey.png";
                            ma.NavigateUrl = "~/webform/surveypreview.aspx?lid=" + Lid;
                            break;
                        case "3":
                            ma.ImageUrl = "~/images/topic.png";
                            ma.NavigateUrl = "~/student/topicdiscuss.aspx?lid=" + Lid;
                            break;
                        case "4":
                            ma.ImageUrl = "~/images/inquiry.png";
                            ma.NavigateUrl = "~/student/txtform.aspx?lid=" + Lid;
                            break;
                        case "5":
                            ma.ImageUrl = "~/images/program.png";
                            ma.NavigateUrl = "~/student/program.aspx?lid=" + Lid;
                            break;
                        case "6":
                            ma.ImageUrl = "~/images/description.png";
                            ma.NavigateUrl = "~/student/description.aspx?lid=" + Lid;
                            break;
                        case "8":
                            ma.ImageUrl = "~/images/python.png";
                            ma.NavigateUrl = "~/student/program.aspx?lid=" + Lid;
                            break;
                        case "9":
                            ma.ImageUrl = "~/images/console.png";
                            ma.NavigateUrl = "~/student/console.aspx?lid=" + Lid;
                            break;
                        case "10":
                            ma.ImageUrl = "~/images/mxgraph.png";
                            ma.NavigateUrl = "~/student/program.aspx?lid=" + Lid;
                            break;
                        case "42"://新流程图
                            ma.ImageUrl = "~/images/mxgraph.png";
                            ma.NavigateUrl = "~/student/program.aspx?lid=" + Lid;
                            break;
                        case "43"://硬件模拟
                            ma.ImageUrl = "~/images/program.png";
                            ma.NavigateUrl = "~/student/program.aspx?lid=" + Lid;
                            break;
                        case "11"://像素画
                            ApplyCustomActivityVisual(ma, "11");
                            ma.NavigateUrl = "~/student/program.aspx?lid=" + Lid;
                            break;
                        case "12":
                            ma.ImageUrl = "~/images/html.png";
                            ma.NavigateUrl = "~/student/program.aspx?lid=" + Lid;
                            break;
                        case "13":
                            ma.ImageUrl = "~/images/pythonblock.png";
                            ma.NavigateUrl = "~/student/program.aspx?lid=" + Lid;
                            break;
                        case "14":
                            ma.ImageUrl = "~/images/blockpy.png";
                            ma.NavigateUrl = "~/student/program.aspx?lid=" + Lid;
                            break;
                        case "15":
                            ma.ImageUrl = "~/images/kitymind.png";
                            ma.NavigateUrl = "~/student/program.aspx?lid=" + Lid;
                            break;
                        case "16":
                            ma.ImageUrl = "~/images/sheet.png";
                            ma.NavigateUrl = "~/student/program.aspx?lid=" + Lid;
                            break;
                        case "17"://二维码
                            ApplyCustomActivityVisual(ma, "17");
                            ma.NavigateUrl = "~/student/program.aspx?lid=" + Lid;
                            break;
                        case "18"://在线文档
                            ApplyCustomActivityVisual(ma, "18");
                            ma.NavigateUrl = "~/student/program.aspx?lid=" + Lid;
                            break;
                        case "19"://演示文稿
                            ApplyCustomActivityVisual(ma, "19");
                            ma.NavigateUrl = "~/student/program.aspx?lid=" + Lid;
                            break;
                        case "20"://海报设计
                            ApplyCustomActivityVisual(ma, "20");
                            ma.NavigateUrl = "~/student/program.aspx?lid=" + Lid;
                            break;
                        case "21"://风格迁移
                            ApplyCustomActivityVisual(ma, "21");
                            ma.NavigateUrl = "~/student/program.aspx?lid=" + Lid;
                            break;
                        case "22"://图像分类
                            ApplyCustomActivityVisual(ma, "22");
                            ma.NavigateUrl = "~/student/program.aspx?lid=" + Lid;
                            break;
                        case "23"://人脸识别
                            ApplyCustomActivityVisual(ma, "23");
                            ma.NavigateUrl = "~/student/program.aspx?lid=" + Lid;
                            break;
                        case "24"://物联网mqtt
                            ApplyCustomActivityVisual(ma, "24");
                            ma.NavigateUrl = "~/student/program.aspx?lid=" + Lid;
                            break;
                        case "25"://手绘画布
                            ApplyCustomActivityVisual(ma, "25");
                            ma.NavigateUrl = "~/student/program.aspx?lid=" + Lid;
                            break;
                        case "26"://推箱子地图
                            ApplyCustomActivityVisual(ma, "26");
                            ma.NavigateUrl = "~/student/program.aspx?lid=" + Lid;
                            break;
                        case "27"://人工智能对话
                            ApplyCustomActivityVisual(ma, "27");
                            ma.NavigateUrl = "~/student/program.aspx?lid=" + Lid;
                            break;
                        case "28"://语音合成
                            ApplyCustomActivityVisual(ma, "28");
                            ma.NavigateUrl = "~/student/program.aspx?lid=" + Lid;
                            break;
                        case "29"://文字识别
                            ApplyCustomActivityVisual(ma, "29");
                            ma.NavigateUrl = "~/student/program.aspx?lid=" + Lid;
                            break;
                        case "30"://声音分析
                            ApplyCustomActivityVisual(ma, "30");
                            ma.NavigateUrl = "~/student/program.aspx?lid=" + Lid;
                            break;
                        case "31"://井字棋
                            ApplyCustomActivityVisual(ma, "31");
                            ma.NavigateUrl = "~/student/program.aspx?lid=" + Lid;
                            break;
                        case "32"://手写数字识别
                            ApplyCustomActivityVisual(ma, "32");
                            ma.NavigateUrl = "~/student/program.aspx?lid=" + Lid;
                            break;
                        case "33"://Markdown写作
                            ApplyCustomActivityVisual(ma, "33");
                            ma.NavigateUrl = "~/student/program.aspx?lid=" + Lid;
                            break;
                        case "34"://iframe嵌入网页
                            ApplyCustomActivityVisual(ma, "34");
                            ma.NavigateUrl = "~/student/program.aspx?lid=" + Lid;
                            break;
                        case "45"://在线Office（vibeoffice）
                            ApplyVibeOfficeVisual(ma, Lxidstr);
                            ma.NavigateUrl = "~/student/program.aspx?lid=" + Lid;
                            break;
                        case "35"://文生图
                            ApplyCustomActivityVisual(ma, "35");
                            ma.NavigateUrl = "~/student/program.aspx?lid=" + Lid;
                            break;
                        case "36"://素材库
                            ApplyCustomActivityVisual(ma, "36");
                            ma.NavigateUrl = "~/student/program.aspx?lid=" + Lid;
                            break;
                        case "37"://网站设计
                            ApplyCustomActivityVisual(ma, "37");
                            ma.NavigateUrl = "~/student/program.aspx?lid=" + Lid;
                            break;
                        case "38":
                            ma.ImageUrl = "~/images/ware.png";
                            ma.NavigateUrl = "~/student/ware.aspx?lid=" + Lid;
                            break;
                        case "39":
                            ma.ImageUrl = "~/images/wvote.png";
                            ma.NavigateUrl = "~/webform/preview.aspx?lid=" + Lid;
                            break;
                        case "40"://数据收集表：在学案导航框架内打开（同其他环节），不弹新窗口
                            ma.ImageUrl = "~/images/inquiry.png";
                            ma.NavigateUrl = "~/student/qfshow.aspx?qid=" + Lxidstr + "&lid=" + Lid;
                            break;
                        case "41"://整课评价：学生自评 + 组内互评同屏（一条独立栏目，绑整课 Lid）
                            ma.ImageUrl = "~/images/gaugeon.png";
                            ma.NavigateUrl = "~/student/gauge.aspx?lid=" + Lid;
                            break;
                        case "44"://Python常用库（按教师选择的库自动加载）
                            ma.ImageUrl = "~/images/python.png";
                            ma.NavigateUrl = "~/student/program.aspx?lid=" + Lid;
                            break;
                        case "99"://打字活动
                            ma.ImageUrl = "~/images/typing.png";
                            ma.NavigateUrl = "~/student/program.aspx?lid=" + Lid;
                            break;
                    }
                    if (ispass)
                    {
                        if (i < lcount)
                        {
                            if (LearnSite.Common.WordProcess.IsNum(Lxidstr))
                            {
                                bool codepass = wbll.WorkPass(cook.Sid, Int32.Parse(Lxidstr));
                                if(codepass)
                                    ma.ImageUrl = urlfinish;
                            }
                        }
                        if (i > lcount)
                        {
                            ma.ImageUrl = urllocker;
                            if (cook.Sid > 0)
                            {
                                ma.NavigateUrl = "#";
                                // 闯关模式：未解锁的环节提示"请先完成前一环节"
                                ma.ToolTip = "请先完成前一环节";
                            }
                        }
                    }

                    ApplyComposedProgressVisual(ma, Lid, urlfinish, composedSummaries);

                    // 被隐藏的栏目：保留名称，改为锁图标且不可点击（灰色由 a[href="#"] 样式呈现）
                    if (lidHidden)
                    {
                        ma.ImageUrl = urllocker;
                        ma.NavigateUrl = "#";
                        // 被老师在 start.aspx 隐藏的栏目：提示"等待老师开启活动"
                        ma.ToolTip = "等待老师开启活动";
                    }

                    if (Lidstr == Lid)
                    {
                        CurWay = Ltitlestr;
                        ma.Selected = true;
                        // 设置当前学案环节信息，供学习状态上报使用
                        LsCid = myCid;
                        LsLid = Lid;
                        LsLtitle = Ltitlestr;
                        LsLtype = Ltype;
                    }
                    Menuact.Items.Add(ma);
                }

                // 整课活动计划中标记为"已完成"的环节，同样纳入绿色底色集合
                if (composedSummaries != null)
                {
                    for (int s = 0; s < composedSummaries.Count; s++)
                    {
                        LearnSite.Common.AIActivityPlanComposedRuntimeBlockSummary composedSummary = composedSummaries[s];
                        if (composedSummary != null && composedSummary.CompletionState == "completed" && composedSummary.ListMenuId > 0)
                        {
                            doneLids.Add(composedSummary.ListMenuId);
                        }
                    }
                }

                List<string> doneLidTexts = new List<string>();
                foreach (int doneLid in doneLids)
                {
                    doneLidTexts.Add(doneLid.ToString());
                }
                ScmDoneLids = "[" + string.Join(",", doneLidTexts.ToArray()) + "]";

                List<string> gaugeLidTexts = new List<string>();
                foreach (int gaugeLid in gaugeDoneLids)
                {
                    gaugeLidTexts.Add(gaugeLid.ToString());
                }
                ScmGaugeLids = "[" + string.Join(",", gaugeLidTexts.ToArray()) + "]";
            }
            dt.Dispose();
            AddReturn();
            AddLeaderEntryIfNeeded();
            
            // 添加学习汇总和荣誉榜菜单项
            AddSummaryAndHonorsMenuItems();
            
            int timepass = LearnSite.Common.Computer.TimePassed();
            this.Page.Title = HttpUtility.UrlDecode(cook.Sname) + " " + cook.Snum + " (" + timepass + "分钟)";
        }
    }

    private List<LearnSite.Common.AIActivityPlanComposedRuntimeBlockSummary> LoadComposedRuntimeSummaries(LearnSite.Model.Courses courseModel, int courseId)
    {
        if (courseModel == null || !courseModel.Chid.HasValue)
        {
            return null;
        }

        LearnSite.BLL.ListMenu lbll = new LearnSite.BLL.ListMenu();
        LearnSite.BLL.MenuWorks kbll = new LearnSite.BLL.MenuWorks();
        LearnSite.BLL.Works wbll = new LearnSite.BLL.Works();
        List<LearnSite.Common.AIActivityPlanComposedRuntimeBlockSummary> summaries = LearnSite.Common.AIActivityPlanComposedRuntimeHelper.LoadPublishedCourseSummaries(
            courseId,
            courseModel.Chid.Value,
            lid => lbll.GetModel(lid),
            lid => kbll.GetModelme(cook.Sid, lid),
            missionId => wbll.WorkPass(cook.Sid, missionId));

        ComposedLessonSummaryHtml = BuildComposedLessonSummaryHtml(summaries);
        return summaries;
    }

    private string BuildMenuTitle(string lid, string title, IList<LearnSite.Common.AIActivityPlanComposedRuntimeBlockSummary> summaries)
    {
        if (!LearnSite.Common.WordProcess.IsNum(lid))
        {
            return title;
        }

        LearnSite.Common.AIActivityPlanComposedRuntimeBlockSummary summary = LearnSite.Common.AIActivityPlanComposedRuntimeHelper.FindSummaryByListMenuId(summaries, Int32.Parse(lid));
        if (summary == null)
        {
            return title;
        }

        return "第" + summary.Sort.ToString() + "环 " + title;
    }

    private void ApplyComposedProgressVisual(MenuItem menuItem, string lid, string urlfinish, IList<LearnSite.Common.AIActivityPlanComposedRuntimeBlockSummary> summaries)
    {
        if (menuItem == null || !LearnSite.Common.WordProcess.IsNum(lid))
        {
            return;
        }

        LearnSite.Common.AIActivityPlanComposedRuntimeBlockSummary summary = LearnSite.Common.AIActivityPlanComposedRuntimeHelper.FindSummaryByListMenuId(summaries, Int32.Parse(lid));
        if (summary == null)
        {
            return;
        }

        if (summary.CompletionState == "completed")
        {
            menuItem.ImageUrl = urlfinish;
        }

        string progressText = GetComposedProgressText(summary);
        if (!string.IsNullOrEmpty(progressText))
        {
            menuItem.ToolTip = progressText;
        }
    }

    private string BuildComposedLessonSummaryHtml(IList<LearnSite.Common.AIActivityPlanComposedRuntimeBlockSummary> summaries)
    {
        if (summaries == null || summaries.Count == 0)
        {
            return string.Empty;
        }

        List<string> items = new List<string>();
        for (int i = 0; i < summaries.Count; i++)
        {
            LearnSite.Common.AIActivityPlanComposedRuntimeBlockSummary summary = summaries[i];
            if (summary == null)
            {
                continue;
            }

            string title = HttpUtility.HtmlEncode(summary.Title ?? string.Empty);
            string progressText = HttpUtility.HtmlEncode(GetComposedProgressText(summary));
            items.Add("<span style='display:inline-block;margin:0 8px 8px 0;padding:6px 10px;border-radius:999px;background:#eff6ff;color:#1d4ed8;border:1px solid #bfdbfe;font-size:12px;font-weight:600;'>第" + summary.Sort.ToString() + "环 " + title + " · " + progressText + "</span>");
        }

        if (items.Count == 0)
        {
            return string.Empty;
        }

        return "<div style='padding:10px 0 2px 0;white-space:normal;'><div style='font-size:12px;font-weight:700;color:#475569;margin-bottom:8px;'>整课活动进度</div>" + string.Join(string.Empty, items.ToArray()) + "</div>";
    }

    private string GetComposedProgressText(LearnSite.Common.AIActivityPlanComposedRuntimeBlockSummary summary)
    {
        if (summary == null)
        {
            return string.Empty;
        }

        switch (summary.CompletionState)
        {
            case "completed":
                return "已完成";
            case "incomplete":
                return "待完成";
            default:
                return summary.IsRuntimeReady ? "待进入" : "待发布";
        }
    }
    
    /// <summary>
    /// 添加学习汇总和荣誉榜菜单项
    /// </summary>
    private void AddSummaryAndHonorsMenuItems()
    {
        // 学习汇总 / 荣誉榜：按本班 Room 取值（教师端在任一班级切换会同步到他所有任教班级），
        // 本班未设置（NULL）时回落 website.xml
        bool summaryEnabled = LearnSite.Common.RoomSwitch.Summary(cook.Sgrade, cook.Sclass);
        
        // 检查荣誉榜开关状态
        bool honorsEnabled = LearnSite.Common.RoomSwitch.Honors(cook.Sgrade, cook.Sclass);
        
        // 添加学习汇总菜单项
        if (summaryEnabled)
        {
            MenuItem summaryItem = new MenuItem();
            summaryItem.Text = "学习汇总";
            summaryItem.ImageUrl = "~/images/summary.png";
            summaryItem.SeparatorImageUrl = "../images/separate.gif";
            summaryItem.NavigateUrl = "~/student/mytotal.aspx";
            Menuact.Items.Add(summaryItem);
        }
        
        // 添加荣誉榜菜单项
        if (honorsEnabled)
        {
            MenuItem honorsItem = new MenuItem();
            honorsItem.Text = "荣誉榜";
            // 与 honorboard.aspx 标题一致的奖杯图标（内联 SVG，避免依赖不存在的 images/honors.png）
            honorsItem.ImageUrl = "data:image/svg+xml;charset=utf-8,%3Csvg%20xmlns=%22http://www.w3.org/2000/svg%22%20viewBox=%220%200%20100%20100%22%3E%3Ctext%20x=%2250%22%20y=%2282%22%20font-size=%2280%22%20text-anchor=%22middle%22%3E%F0%9F%8F%86%3C/text%3E%3C/svg%3E";
            honorsItem.SeparatorImageUrl = "../images/separate.gif";
            honorsItem.NavigateUrl = "~/student/honorboard.aspx";
            Menuact.Items.Add(honorsItem);
        }
    }

    private void ApplyCustomActivityVisual(MenuItem menuItem, string category)
    {
        LearnSite.Common.CustomActivityMeta meta = LearnSite.Common.CustomActivityCatalog.GetMeta(category);
        menuItem.ImageUrl = meta.IconUrl;
    }

    // 在线Office（vibeoffice）导航图标：使用 vibeoffice 自带的 Word / Excel / PPT 图标
    private void ApplyVibeOfficeVisual(MenuItem menuItem, string lxid)
    {
        menuItem.ImageUrl = BuildVibeOfficeIconUrl(ResolveVibeOfficeApp(lxid));
    }

    private static string ResolveVibeOfficeApp(string lxid)
    {
        int mid;
        if (!int.TryParse(lxid, out mid) || mid <= 0) return "quire";
        try
        {
            LearnSite.Model.Mission mission = new LearnSite.BLL.Mission().GetModel(mid);
            if (mission == null) return "quire";
            string ft = (mission.Mfiletype == null ? "" : mission.Mfiletype.Trim().ToLowerInvariant());
            if (ft == "quire" || ft == "ledger" || ft == "lectern") return ft;
            string app = VibeOfficeQueryValue(mission.Mexample, "app");
            switch (app)
            {
                case "ledger":
                case "sheet":
                case "excel":
                    return "ledger";
                case "lectern":
                case "slide":
                case "slides":
                case "ppt":
                    return "lectern";
                default:
                    return "quire";
            }
        }
        catch
        {
            return "quire";
        }
    }

    private static string VibeOfficeQueryValue(string url, string key)
    {
        if (string.IsNullOrEmpty(url)) return "";
        int index = url.IndexOf('?');
        if (index < 0 || index == url.Length - 1) return "";
        System.Collections.Specialized.NameValueCollection query = HttpUtility.ParseQueryString(url.Substring(index));
        string value = query[key];
        return value == null ? "" : value.Trim().ToLowerInvariant();
    }

    private static string BuildVibeOfficeIconUrl(string app)
    {
        // 与 vibeoffice/app/start.js 的 picture(app) 保持同一套 SVG 图标：Word=蓝、Excel=绿、PPT=橙
        string color;
        string art;
        if (app == "ledger")
        {
            color = "#1f8a4c";
            art = "<rect x=\"14\" y=\"22\" width=\"52\" height=\"54\" fill=\"#fff\" stroke=\"" + color + "\"/>"
                + "<path d=\"M14 31h52M14 40h52M14 49h52M14 58h52M14 67h52M30 22v54M48 22v54\" stroke=\"" + color + "\" stroke-opacity=\".55\"/>"
                + "<rect x=\"14\" y=\"22\" width=\"52\" height=\"9\" fill=\"" + color + "\" fill-opacity=\".25\"/>";
        }
        else if (app == "lectern")
        {
            color = "#e0682d";
            art = "<rect x=\"12\" y=\"28\" width=\"56\" height=\"40\" rx=\"2\" fill=\"" + color + "\" fill-opacity=\".14\" stroke=\"" + color + "\"/>"
                + "<rect x=\"18\" y=\"34\" width=\"44\" height=\"8\" fill=\"" + color + "\"/>"
                + "<path d=\"M20 50h40M20 57h30\" stroke=\"" + color + "\" stroke-width=\"3\" stroke-linecap=\"round\" stroke-opacity=\".6\"/>";
        }
        else
        {
            color = "#2a64c8";
            art = "<path d=\"M18 26h44M18 34h44M18 42h44M18 50h44M18 58h30\" stroke=\"" + color + "\" stroke-width=\"3\" stroke-linecap=\"round\"/>";
        }
        string svg = "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 80 100\" width=\"24\" height=\"30\" aria-hidden=\"true\">"
            + "<path d=\"M4 2h54l18 18v76H4z\" fill=\"#fff\" stroke=\"#8ea3c4\"/>"
            + "<path d=\"M58 2v18h18\" fill=\"#e3ebf8\" stroke=\"#8ea3c4\"/>"
            + art
            + "</svg>";
        return "data:image/svg+xml;charset=utf-8," + Uri.EscapeDataString(svg);
    }
}
