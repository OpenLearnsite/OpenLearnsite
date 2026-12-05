using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using LearnSite.DBUtility;
public partial class Teacher_start : System.Web.UI.Page
{
    LearnSite.Model.TeaCook tcook = new LearnSite.Model.TeaCook();

    // v62 / T2：正在上课那个班当前挂着的学案编号（Room.Rcid），供 showCid() 精确选中
    private int _teachingRcid = 0;
    // v62 / T11：疑似换位置的学生姓名集合（ItemDataBound 里给卡片加 .warn）
    private System.Collections.Generic.HashSet<string> _warnQnums = new System.Collections.Generic.HashSet<string>();
    // v62 / T1：本次是否因"上课超时"被自动释放，用于给老师一句提示
    private bool _autoReleased = false;
    // v69：当前视图的列间距（长度 = 列数-1，单位 px），Page_PreRender 时据此生成列间距样式
    private int[] _colGaps = new int[0];
    // v69：列间距上限（px），与前端数字框 max 保持一致
    private const int MaxColGap = 60;

    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        if (Request.Cookies[LearnSite.Common.CookieHelp.teaCookieNname] != null)
        {
            string Hid = tcook.Hid.ToString();

            if (!IsPostBack)
            {
                // 批量评价防重复提交令牌（F5 会重放上一次 POST，同一令牌只认一次）
                HFbatchToken.Value = Guid.NewGuid().ToString();

                // 每次首次进入页面时清除上课状态的Session，实现点击导航链接后退出上课状态
                Session.Remove(Hid + "teaching");
                Session.Remove(Hid + "grade");
                Session.Remove(Hid + "class");
                Session.Remove(Hid + "StartTime");

                Master.Page.Title = LearnSite.Common.CookieHelp.SetMainPageTitle() + "上课开始页面";
                Btnstudent.Attributes.Add("onclick", "this.form.target='_blank'");
                Btnrefresh.Attributes.Add("onclick", "this.form.target='_self'");
                BtnaAllQuit.Attributes["OnClick"] = "return confirm('您确定要将当前上课班级学生全体下线吗？');";
                // v66：下课 = 结束本节课（取消上课状态 + 全班下线），二次确认
                BtnEndClass.Attributes["OnClick"] = "return confirm('确定下课？将结束本节课（取消「正在上课」状态）并让全班下线。');";
                // v62 / T9：恢复「未签到也排入名单」开关（存在 Session，切页回来不丢）
                ChkShowAbsent.Checked = (Session[Hid + "showAbsent"] != null && Session[Hid + "showAbsent"].ToString() == "1");
                // v70：恢复上次选择的签到视图（存在 Session，切页回来仍是同一个视图）
                RestoreSortView();

                GradeClass();

                // 初始化打字宝典开关状态
                LoadTypingEnabledStatus();
                // 初始化学习汇总开关状态
                LoadSummaryEnabledStatus();
                // 初始化荣誉榜开关状态
                LoadHonorsEnabledStatus();

                // 自动执行智能选择
                bool smartSelectionSuccess = TrySmartSelection();

                // v62 / T1：若刚因上课超时被自动释放，给一句明确提示（状态已在 TryTeachingClass 里清掉）
                if (_autoReleased)
                {
                    lblScheduleInfo.Text = "上次上课已超过 " + LearnSite.Common.XmlHelp.GetTeachingAutoReleaseMinutes().ToString()
                        + " 分钟未点「下课」，已自动结束上课状态，可重新选择班级上课。";
                }
                
                showCid();//放在签到显示前，以便绑定
                Showkc();
                showhouse();
                showWorkActivity();//绑定"活动名称"筛选下拉，放在签到显示前，以便按选中活动统计作品
                ShowSigin();
                ShowNoSigin();
                HowManyWork();
                showLock();
                showwtUrl();
                showMenu();
                
                // 如果智能选择失败，确保界面正常显示
                if (!smartSelectionSuccess)
                {
                    // 智能选择失败时的处理已经在各个show方法中完成
                }
            }
            else
            {
                // PostBack时检查上课状态并锁定控件
                if (Session[Hid + "teaching"] != null)
                {
                    // 已开始上课，锁定控件
                    Btnset.Enabled = false;
                    DDLgrade.Enabled = false;
                    DDLclass.Enabled = false;
                    DDLCid.Enabled = false;
                    Btnstudent.Enabled = true;
                    Btnrefresh.Enabled = true;

                    // 添加JavaScript确保客户端控件也被禁用
                    string disableScriptForPageLoad = @"setTimeout(function() {
                        var ddlgrade = document.getElementById('" + DDLgrade.ClientID + @"');
                        var ddlclass = document.getElementById('" + DDLclass.ClientID + @"');
                        var ddlcid = document.getElementById('" + DDLCid.ClientID + @"');
                        var ddlhouse = document.getElementById('" + DDLhouse.ClientID + @"');
                        if(ddlgrade) ddlgrade.disabled = true;
                        if(ddlclass) ddlclass.disabled = true;
                        if(ddlcid) ddlcid.disabled = true;
                        if(ddlhouse) ddlhouse.disabled = true;
                    }, 100);";
                    ClientScript.RegisterStartupScript(this.GetType(), "DisableControls", disableScriptForPageLoad, true);
                }
                else
                {
                    // 未开始上课，保持控件可用
                    Btnset.Enabled = true;
                    Btnstudent.Enabled = false;
                    Btnrefresh.Enabled = false;
                }
            }
        }
    }

    private string GetChineseDayOfWeek(DayOfWeek dayOfWeek)
    {
        switch (dayOfWeek)
        {
            case DayOfWeek.Sunday:
                return "星期日";
            case DayOfWeek.Monday:
                return "星期一";
            case DayOfWeek.Tuesday:
                return "星期二";
            case DayOfWeek.Wednesday:
                return "星期三";
            case DayOfWeek.Thursday:
                return "星期四";
            case DayOfWeek.Friday:
                return "星期五";
            case DayOfWeek.Saturday:
                return "星期六";
            default:
                return "未知";
        }
    }

    private void showhouse()
    {
        string pcroom = tcook.Hroom;
        if (!LearnSite.Common.XmlHelp.GetHouseMode())
        {
            LearnSite.BLL.Computers cbll = new LearnSite.BLL.Computers();
            DDLhouse.DataSource = cbll.CmpRoom();
            DDLhouse.DataTextField = "Pm";
            DDLhouse.DataValueField = "Pm";
            DDLhouse.DataBind();
            HyperLinkSeat.Visible = false;
        }
        else
        {
            HyperLinkSeat.Visible = true;
            LearnSite.BLL.House hbll = new LearnSite.BLL.House();
            DDLhouse.DataSource = hbll.GetListHouse();
            DDLhouse.DataTextField = "Hname";
            DDLhouse.DataValueField = "Hid";
            DDLhouse.DataBind();
        }
        if (DDLhouse.Items.FindByValue(pcroom) != null)
        {
            DDLhouse.SelectedValue = pcroom;
        }
    }
    private void showLock()
    {
        int Rgrade = Int32.Parse(DDLgrade.SelectedValue);
        int Rclass = Int32.Parse(DDLclass.SelectedValue);
        LearnSite.BLL.Room rm = new LearnSite.BLL.Room();
        LearnSite.Model.Room rmodel = new LearnSite.Model.Room();
        rmodel = rm.GetModel(Rgrade, Rclass);
        CheckBoxip.Checked = rmodel.Rlock;
        CheckBoxOpen.Checked = rmodel.Ropen;
        CheckBoxRgauge.Checked = rmodel.Rgauge;
        CheckBoxRlevel.Checked = rmodel.Rlevel;
        CheckBoxPwd.Checked = rmodel.Rpwdsee;
        CheckBoxShare.Checked = rmodel.Rshare;
        CheckBoxGroupShare.Checked = rmodel.Rgroupshare;
        CheckBoxScratch.Checked = rmodel.Rscratch;
        CheckBoxLogin.Checked = rmodel.Rlogin;
        CheckBoxPass.Checked = rmodel.Rpass;
        // 学生顶栏入口：按班级保存（Room.Rpointgame / Rpointmine）
        CheckBoxPointGame.Checked = rmodel.Rpointgame;
        CheckBoxPointMine.Checked = rmodel.Rpointmine;
        // 学案页右下角「我有问题」浮窗：按班级保存（Room.Rstuask）
        CheckBoxStuAsk.Checked = rm.IsRstuask(Rgrade, Rclass);
        // 学生导航栏目位置：1=左侧悬浮，0=顶部（列不存在时按 0 处理）
        CheckBoxNavPos.Checked = (rm.GetRnavpos(Rgrade, Rclass) == 1);

        // 初始化课前检查开关状态
        string preClassCheckSetting = LearnSite.Common.XmlHelp.GetTypeName("EnablePreClassCheck");
        if (!string.IsNullOrEmpty(preClassCheckSetting))
        {
            bool preClassCheck;
            if (bool.TryParse(preClassCheckSetting, out preClassCheck))
            {
                CheckBoxPreClassCheck.Checked = preClassCheck;
            }
            else
            {
                // 默认不启用课前检查
                CheckBoxPreClassCheck.Checked = false;
            }
        }
        else
        {
            // 默认不启用课前检查
            CheckBoxPreClassCheck.Checked = false;
        }

        // 初始化游戏开关状态
        string gamesSetting = LearnSite.Common.XmlHelp.GetTypeName("EnableGames");
        if (!string.IsNullOrEmpty(gamesSetting))
        {
            bool gamesEnabled;
            if (bool.TryParse(gamesSetting, out gamesEnabled))
            {
                CheckBoxGames.Checked = gamesEnabled;
            }
        }

        // 初始化小组讨论开关状态
        string groupChatSetting = LearnSite.Common.XmlHelp.GetTypeName("EnableGroupChat");
        if (!string.IsNullOrEmpty(groupChatSetting))
        {
            bool groupChatEnabled;
            if (bool.TryParse(groupChatSetting, out groupChatEnabled))
            {
                CheckBoxGroupChat.Checked = groupChatEnabled;
            }
        }

        // 初始化学生端 AI 助手开关状态（默认为开，保持旧版本行为）
        CheckBoxAIChat.Checked = LearnSite.Common.XmlHelp.GetAIChat();

        // 初始化登记开关状态
        string registerSetting = LearnSite.Common.XmlHelp.GetTypeName("EnableRegister");
        if (!string.IsNullOrEmpty(registerSetting))
        {
            bool registerEnabled;
            if (bool.TryParse(registerSetting, out registerEnabled))
            {
                CheckBoxRegister.Checked = registerEnabled;
            }
            else
            {
                // 默认不启用登记
                CheckBoxRegister.Checked = false;
            }
        }
        else
        {
            // 默认不启用登记
            CheckBoxRegister.Checked = false;
        }

        // 初始化学生面板(操作面板)开关状态
        CheckBoxStudentPanel.Checked = LearnSite.Common.XmlHelp.GetStudentPanel();

        string reat = rmodel.Rseat.Value.ToString();
        TBpwd.Text = rmodel.Rpwd;
        TBpwd.ToolTip = "班级模式：学生使用生成的班级密码登录";
        if (LearnSite.Common.XmlHelp.LoginMode() == 0) //如果是0，个人模式，1为班级模式
        {
            TBpwd.Text = "个人模式";
            CheckBoxLogin.Visible = false;
            TBpwd.ToolTip = "个人模式：学生使用个人密码登录";
        }

        /*
        if (LearnSite.Common.XmlHelp.GetSingleLogin())//如果是单点登录
        {
            BtnaAllQuit.Visible = true;
        }
         */

    }

    private void showCid()
    {
        int Chid = tcook.Hid;
        int Cobj = Int32.Parse(DDLgrade.SelectedValue);
        int Cterm = Int32.Parse(LearnSite.Common.XmlHelp.GetTerm());
        int Cclass = 0;
        if (!string.IsNullOrEmpty(DDLclass.SelectedValue))
        {
            int.TryParse(DDLclass.SelectedValue, out Cclass);
        }
        string courseId = Request.QueryString["courseid"];
        LearnSite.BLL.Courses cbll = new LearnSite.BLL.Courses();

        // v68：只有两种来源才保留「指定学案」：
        //   ① URL 上带了 courseid（从别处点进来）
        //   ② 本班正在上课，Room.Rcid 挂着那个学案（老师切页回来靠这条对上）
        // 其余情况一律按「已学最后一课的下一课」重算。
        // ⚠️ 原来这里还优先读 DDLCid.SelectedValue（想保持老师手选的），
        //    结果旧页面回发 / F5 重提时会把上一次自动选中的「最后一课」又带回来，
        //    默认值永远落在最新那门课上。
        string keepCid = courseId;
        if (string.IsNullOrEmpty(keepCid) && _teachingRcid > 0)
        {
            keepCid = _teachingRcid.ToString();
        }

        //加载数据前，先把要开始上课课程改为发布状态哈
        if (!string.IsNullOrEmpty(courseId))
        {
            cbll.UpdateCpublish(Convert.ToInt32(courseId), true);
        }
        DDLCid.DataSource = cbll.ShowCidCtitle(Chid, Cobj, Cterm);
        DDLCid.DataTextField = "Ctitle";
        DDLCid.DataValueField = "Cid";
        
        DDLCid.DataBind();

        // ═══ v66/v67：给每个学案打「已学 / 未学」标签（口径与页面底部两个列表完全一致） ═══
        //  老师以前每次选学案都要往下翻「未学学案」列表对照，现在下拉里直接看得出来。
        //  顺序保持原样（ShowCidCtitle 是 Cks DESC），标签放**标题后面**，只加后缀不动排序。
        HashSet<int> doneCids = ParseCids(GetAllDoneCids(Cobj, Cclass));
        bool[] learned = new bool[DDLCid.Items.Count];
        for (int i = 0; i < DDLCid.Items.Count; i++)
        {
            int cid = 0;
            int.TryParse(DDLCid.Items[i].Value, out cid);
            learned[i] = doneCids.Contains(cid);
            DDLCid.Items[i].Text = DDLCid.Items[i].Text + (learned[i] ? "【已学】" : "【未学】");
        }

        //绑定后，选中对应的课程id
        if (!string.IsNullOrEmpty(keepCid) && DDLCid.Items.FindByValue(keepCid) != null)
        {
            DDLCid.SelectedValue = keepCid;
        }
        else if (DDLCid.Items.Count > 0)
        {
            // v67：默认 = 「已学里课时最靠后的那一课」的下一课。
            //   下拉是 Cks 降序 ⇒ 「课时最靠后」= 下标最小的已学项，它的前一项就是下一课。
            //   例：1、2、4 已学 → 默认第 5 个；1、2、3 已学 → 默认第 4 个。
            //   一门都没学 / 全部学完 → 退回第一门未学，再没有就用第一项。
            int firstDone = -1;
            for (int i = 0; i < learned.Length; i++)
            {
                if (learned[i]) { firstDone = i; break; }
            }
            int pick = (firstDone > 0) ? firstDone - 1 : -1;
            if (pick < 0)
            {
                for (int i = 0; i < learned.Length; i++)
                {
                    if (!learned[i]) { pick = i; break; }
                }
            }
            if (pick < 0) { pick = 0; }
            DDLCid.ClearSelection();
            DDLCid.Items[pick].Selected = true;
        }
    }

    /// <summary>v66：把 "1,2,3" 这种编号串拆成集合（SimpleWords 出来的首尾可能带逗号）。</summary>
    private static HashSet<int> ParseCids(string csv)
    {
        HashSet<int> set = new HashSet<int>();
        if (string.IsNullOrEmpty(csv)) { return set; }
        string[] arr = csv.Split(new char[] { ',', '，', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries);
        for (int i = 0; i < arr.Length; i++)
        {
            int n;
            if (int.TryParse(arr[i].Trim(), out n)) { set.Add(n); }
        }
        return set;
    }

    /// <summary>v66：下拉项带了【已学】/【未学】后缀，取纯课题名（写 Skdj / 评语时要干净的）。</summary>
    private string CidTitle()
    {
        if (DDLCid.SelectedItem == null) { return ""; }
        return DDLCid.SelectedItem.Text.Replace("【已学】", "").Replace("【未学】", "").Trim();
    }

    // v66：本班「已学」学案编号串，按请求缓存（showCid 与 Showkc 各要一次，别查两遍）
    private string _doneCidsCache;
    private string _doneCidsKey;

    /// <summary>
    /// 本班已学学案的编号串（作品 / 讨论回复 / 调查测验 / python 测评 / 阅读任务 / 填表六路并集）。
    /// 与 Showkc 完全同源 —— 页面底部「已学学案」列表用的就是它。
    /// </summary>
    private string GetAllDoneCids(int Rgrade, int Rclass)
    {
        string key = Rgrade.ToString() + "_" + Rclass.ToString();
        if (_doneCidsCache != null && _doneCidsKey == key) { return _doneCidsCache; }

        LearnSite.BLL.Students sbll = new LearnSite.BLL.Students();
        int Syear = sbll.GetYear(Rgrade, Rclass);
        LearnSite.BLL.Works wbll = new LearnSite.BLL.Works();
        int Wterm = Int32.Parse(LearnSite.Common.XmlHelp.GetTerm());
        string Wcids = wbll.ShowDoneWorkCids(Rgrade, Rclass, Wterm, Syear);//作品
        LearnSite.BLL.TopicReply Tbll = new LearnSite.BLL.TopicReply();
        string Tcids = Tbll.ShowDoneReplyCids(Rgrade, Rclass, Wterm, Syear);//讨论回复
        LearnSite.BLL.SurveyFeedback fbll = new LearnSite.BLL.SurveyFeedback();
        string Fcids = fbll.ShowFeedbackCids(Rgrade, Rclass, Wterm, Syear);//调查测验
        LearnSite.BLL.Solves vbll = new LearnSite.BLL.Solves();
        string vcids = vbll.ShowDoneSovleCids(Rgrade.ToString(), Rclass.ToString(), Wterm.ToString(), Syear.ToString());//python测评

        string rrr = Syear.ToString() + Rgrade.ToString() + Rclass.ToString();
        int simiSid = 0 - Int32.Parse(rrr);//将入学年度和班级号作为模拟学生的ID
        LearnSite.BLL.MenuWorks kbll = new LearnSite.BLL.MenuWorks();
        string kcids = kbll.readCids(simiSid);//阅读任务

        LearnSite.BLL.TxtFormBack txbll = new LearnSite.BLL.TxtFormBack();
        string txcids = txbll.ShowDoneBackCids(Rgrade, Rclass, Wterm, Syear);//填表

        string allCids = Wcids + Tcids + Fcids + vcids + kcids + txcids;
        allCids = LearnSite.Common.WordProcess.SimpleWords(allCids);
        _doneCidsCache = allCids;
        _doneCidsKey = key;
        return allCids;
    }

    /// <summary>
    /// 显示本班级已学和未学学案
    /// </summary>
    private void Showkc()
    {
        int Rhid = tcook.Hid;
        int Rgrade = Int32.Parse(DDLgrade.SelectedValue);
        int Rclass = Int32.Parse(DDLclass.SelectedValue);
        string allCids = GetAllDoneCids(Rgrade, Rclass);

        LearnSite.BLL.Courses cs = new LearnSite.BLL.Courses();
        DLdonekc.DataSource = cs.ShowClassDoneCourse(Rgrade, Rhid, allCids);
        DLdonekc.DataBind();
        DLnewkc.DataSource = cs.ShowClassnewCourse(Rgrade, Rhid, allCids);
        DLnewkc.DataBind();
    }

    /// <summary>
    /// 清空本班本次课（当前上课学案）的小组聊天记录，避免上一节内容串到本节；
    /// 只清当前班级当前学案，其他班级和其他学案不受影响
    /// </summary>
    protected void BtnClearChat_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(DDLgrade.SelectedValue) || string.IsNullOrEmpty(DDLclass.SelectedValue))
        {
            LearnSite.Common.WordProcess.Alert("请先选择上课年级和班级。", this.Page);
            return;
        }

        int Rgrade = Int32.Parse(DDLgrade.SelectedValue);
        int Rclass = Int32.Parse(DDLclass.SelectedValue);
        int cid = LearnSite.Common.chathistory.GetCurrentCid(Rgrade, Rclass);
        int removed = LearnSite.Common.chathistory.ClearByLesson(Rgrade, Rclass, cid);

        LearnSite.Common.WordProcess.Alert(
            string.Format("已清空 {0}年级{1}班 本次课{2}的小组聊天记录，共 {3} 条。已打开聊天窗口的学生会自动刷新。",
                Rgrade, Rclass, GetLessonTitle(cid), removed),
            this.Page);

        NotifyClassChatReload(Rgrade, Rclass, "老师已清空本次课的小组聊天记录，聊天窗口将自动刷新。");
    }

    /// <summary>
    /// 取学案标题，用于提示老师本次清理的是哪一课
    /// </summary>
    private static string GetLessonTitle(int cid)
    {
        if (cid <= 0)
        {
            return "（按今天）";
        }

        try
        {
            LearnSite.Model.Courses course = new LearnSite.BLL.Courses().GetModel(cid);
            if (course != null)
            {
                return string.IsNullOrEmpty(course.Ctitle) ? "（学案编号 " + cid + "）" : "《" + course.Ctitle + "》";
            }
        }
        catch { }
        return "（学案编号 " + cid + "）";
    }

    /// <summary>
    /// 渲染前刷新“清空本课聊天记录”按钮的提示，明确会清空哪个班级、哪个学案，避免误清上一节
    /// </summary>
    protected void Page_PreRender(object sender, EventArgs e)
    {
        // v69：列间距（机房/环境视图）——补读配置，并生成对应列的 padding-right 样式
        EnsureColGaps();
        LitGapCss.Text = BuildGapCss(DLonline.RepeatColumns, _colGaps);

        if (string.IsNullOrEmpty(DDLgrade.SelectedValue) || string.IsNullOrEmpty(DDLclass.SelectedValue))
        {
            return;
        }

        try
        {
            int Rgrade = Int32.Parse(DDLgrade.SelectedValue);
            int Rclass = Int32.Parse(DDLclass.SelectedValue);
            int cid = LearnSite.Common.chathistory.GetCurrentCid(Rgrade, Rclass);

            BtnClearChat.ToolTip = string.Format(
                "将清空 {0}年级{1}班 本次课{2}的小组聊天记录。{3}",
                Rgrade, Rclass, GetLessonTitle(cid),
                cid > 0 ? "本次课以老师点“上课”时选中的学案为准。" : "该班还没有点过“上课”，将按今天清空。");
        }
        catch { }
    }

    /// <summary>
    /// 通知该班已打开聊天窗口的学生刷新页面，让他们进入新的聊天分组（防止串课）
    /// </summary>
    private void NotifyClassChatReload(int Rgrade, int Rclass, string text)
    {
        try
        {
            LearnSite.ChatServer.ChatServer server =
                Application["LearnSite.ChatServer.Instance"] as LearnSite.ChatServer.ChatServer;
            if (server != null)
            {
                server.BroadcastClassReloadNotice("c" + Rgrade + "-" + Rclass + "-", text);
            }
        }
        catch { }
    }

    protected void Btnset_Click(object sender, EventArgs e)
    {
        if (Request.Cookies[LearnSite.Common.CookieHelp.teaCookieNname] != null)
        {
            string Hid =  tcook.Hid.ToString();
            int Rhid = Int32.Parse(Hid);//教师编号
            int Rgrade = Int32.Parse(DDLgrade.SelectedValue);
            int Rclass = Int32.Parse(DDLclass.SelectedValue);

            // 检查当前年级是否已创建学案，避免Int32.Parse空值引发异常
            if (string.IsNullOrEmpty(DDLCid.SelectedValue) || DDLCid.SelectedItem == null)
            {
                LearnSite.Common.WordProcess.Alert("本年级还没有创建学案或创建的学案所在学期与后台默认当前学期不一致，请先在备课页面建立或观察填写的学期与当前学期是否一致。", this.Page);
                return;
            }

            // 检查确认状态
            string confirmValue = Request.Form["confirmRegistration"] ?? "";

            // 检查登记开关状态（直接使用页面上的控件）
            bool showConfirmDialog = CheckBoxRegister.Checked;

            if (confirmValue == "cancelled")
            {
                // 用户点击了取消，但仍然要进入上课状态，锁定按钮
                // 执行与确认相同的上课逻辑，但不记录到Skdj表
                LearnSite.BLL.Room rm_cancel = new LearnSite.BLL.Room();
                string cid_cancel = DDLCid.SelectedValue;
                if (!string.IsNullOrEmpty(cid_cancel))
                    rm_cancel.UpdateRcid(Rgrade, Rclass, Int32.Parse(cid_cancel));
                //学案可能已切换，通知已打开聊天窗口的学生刷新进入本次课的分组
                NotifyClassChatReload(Rgrade, Rclass, "老师已开始上课，聊天窗口将自动刷新到本次课。");
                if (LearnSite.Common.XmlHelp.LoginMode() == 1) //如果是0，个人模式，1为班级模式
                {
                    int pwdlen = 3;
                    TBpwd.Text = rm_cancel.TeachingRoomSet(Rhid, Rgrade, Rclass, pwdlen);//返回班级密码
                    TBpwd.ToolTip = "班级模式下学生登录的密码！";
                }
                else
                {
                    TBpwd.Text = "个人模式";
                    int pwdlen = 6;
                    rm_cancel.TeachingRoomSet(Rhid, Rgrade, Rclass, pwdlen);//设置一下配合黄池祥老师的管理软件
                    TBpwd.ToolTip = "学生登录请使用自己的个人密码！";
                }
                Session[Hid + "grade"] = DDLgrade.SelectedValue;
                Session[Hid + "class"] = DDLclass.SelectedValue;
                Application["MyNumGrade"] = DDLgrade.SelectedValue;//学生选择学号页面MyNum.aspx，自动呈现上课班级
                Application[Application["MyNumGrade"] + "MyNumClass"] = DDLclass.SelectedValue;//学生选择学号页面MyNum.aspx，自动呈现上课班级
                Session[Hid + "StartTime"] = DateTime.Now.ToString();
                Session[Hid + "teaching"] = "1";
                // v62 / T1：同时记下"本次点上课"的时间 —— 走「取消登记」分支时不写 Skdj，
                //            没有这个会话内时间戳会被超时逻辑误判成"早该下课了"
                Session[Hid + "teachingSince"] = DateTime.Now.ToString();

                // 锁定控件，进入上课状态
                Btnset.Enabled = false;
                DDLgrade.Enabled = false;
                DDLclass.Enabled = false;
                DDLhouse.Enabled = false;
                Btnstudent.Enabled = true;
                Btnrefresh.Enabled = true;
                LearnSite.BLL.Students stu_cancel = new LearnSite.BLL.Students();
                stu_cancel.ThisClassTeamScoresNew(Rgrade, Rclass);//批量更新group新方法
                ShowNoSigin();
                DDLCid.Enabled = false;

                // 添加JavaScript确保客户端控件也被禁用（解决Jexus环境下锁定失效问题）
                string disableScriptForCancel = @"setTimeout(function() {
                    var ddlgrade = document.getElementById('" + DDLgrade.ClientID + @"');
                    var ddlclass = document.getElementById('" + DDLclass.ClientID + @"');
                    var ddlcid = document.getElementById('" + DDLCid.ClientID + @"');
                    var ddlhouse = document.getElementById('" + DDLhouse.ClientID + @"');
                    if(ddlgrade) ddlgrade.disabled = true;
                    if(ddlclass) ddlclass.disabled = true;
                    if(ddlcid) ddlcid.disabled = true;
                    if(ddlhouse) ddlhouse.disabled = true;
                }, 100);";
                ClientScript.RegisterStartupScript(this.GetType(), "DisableControls", disableScriptForCancel, true);
                return;
            }

            // 检查是否需要显示确认对话框
            if (showConfirmDialog && confirmValue != "confirmed")
            {
                // 登记开关开启且是第一次点击，显示确认弹窗
                // 注意：不在服务器端锁定控件，避免JavaScript解锁失效的问题

                string script = @"
                setTimeout(function() {
                    var msg = '教师：' + '" + HttpUtility.UrlDecode(tcook.Hname) + @"' + String.fromCharCode(10) +
                              '班级：' + '" + DDLgrade.SelectedValue + @"年级' + '" + DDLclass.SelectedValue + @"班' + String.fromCharCode(10) +
                              '课程：' + '" + CidTitle() + @"' + String.fromCharCode(10) +
                              '节次：' + '" + GetCurrentTimeSlot(Int32.Parse(DDLgrade.SelectedValue)) + @"节' + String.fromCharCode(10) + String.fromCharCode(10) +
                              '确认要登记本次上课信息吗？';
                    if(confirm(msg)) {
                        // 创建隐藏字段并设置为confirmed，然后重新提交表单
                        var hiddenField = document.createElement('input');
                        hiddenField.type = 'hidden';
                        hiddenField.name = 'confirmRegistration';
                        hiddenField.value = 'confirmed';
                        document.forms[0].appendChild(hiddenField);
                        // 使用__doPostBack重新提交，确保事件被触发
                        __doPostBack('" + Btnset.UniqueID + @"', '');
                    } else {
                        // 创建隐藏字段并设置为cancelled，然后重新提交表单
                        var hiddenField = document.createElement('input');
                        hiddenField.type = 'hidden';
                        hiddenField.name = 'confirmRegistration';
                        hiddenField.value = 'cancelled';
                        document.forms[0].appendChild(hiddenField);
                        // 使用__doPostBack重新提交，确保事件被触发
                        __doPostBack('" + Btnset.UniqueID + @"', '');
                    }
                }, 100);";
                ClientScript.RegisterStartupScript(this.GetType(), "ConfirmRegistration", script, true);
                return; // 直接返回，不执行后续代码
            }

            // 用户确认后执行的代码
            LearnSite.BLL.Room rm = new LearnSite.BLL.Room();
            string cid = DDLCid.SelectedValue;
            if (!string.IsNullOrEmpty(cid))
                rm.UpdateRcid(Rgrade, Rclass, Int32.Parse(cid));
            //学案可能已切换，通知已打开聊天窗口的学生刷新进入本次课的分组
            NotifyClassChatReload(Rgrade, Rclass, "老师已开始上课，聊天窗口将自动刷新到本次课。");
            if (LearnSite.Common.XmlHelp.LoginMode() == 1) //如果是0，个人模式，1为班级模式
            {
                int pwdlen = 3;
                TBpwd.Text = rm.TeachingRoomSet(Rhid, Rgrade, Rclass, pwdlen);//返回班级密码
                TBpwd.ToolTip = "班级模式下学生登录的密码！";
            }
            else
            {
                TBpwd.Text = "个人模式";
                int pwdlen = 6;
                rm.TeachingRoomSet(Rhid, Rgrade, Rclass, pwdlen);//设置一下配合黄池祥老师的管理软件
                TBpwd.ToolTip = "学生登录请使用自己的个人密码！";
            }
            Session[Hid + "grade"] = DDLgrade.SelectedValue;
            Session[Hid + "class"] = DDLclass.SelectedValue;
            Application["MyNumGrade"] = DDLgrade.SelectedValue;//学生选择学号页面MyNum.aspx，自动呈现上课班级
            Application[Application["MyNumGrade"] + "MyNumClass"] = DDLclass.SelectedValue;//学生选择学号页面MyNum.aspx，自动呈现上课班级
            Session[Hid + "StartTime"] = DateTime.Now.ToString();
            Session[Hid + "teaching"] = "1";
            Btnset.Enabled = false;
            DDLgrade.Enabled = false;
            DDLclass.Enabled = false;
            DDLhouse.Enabled = false;
            DDLCid.Enabled = false;
            Btnstudent.Enabled = true;
            Btnrefresh.Enabled = true;

            // 添加JavaScript确保客户端控件也被禁用（解决Jexus环境下锁定失效问题）
            string disableScriptForConfirm = @"setTimeout(function() {
                var ddlgrade = document.getElementById('" + DDLgrade.ClientID + @"');
                var ddlclass = document.getElementById('" + DDLclass.ClientID + @"');
                var ddlcid = document.getElementById('" + DDLCid.ClientID + @"');
                var ddlhouse = document.getElementById('" + DDLhouse.ClientID + @"');
                if(ddlgrade) ddlgrade.disabled = true;
                if(ddlclass) ddlclass.disabled = true;
                if(ddlcid) ddlcid.disabled = true;
                if(ddlhouse) ddlhouse.disabled = true;
            }, 100);";
            ClientScript.RegisterStartupScript(this.GetType(), "DisableControls", disableScriptForConfirm, true);
            LearnSite.BLL.Students stu = new LearnSite.BLL.Students();
            stu.ThisClassTeamScoresNew(Rgrade, Rclass);//批量更新group新方法
            ShowNoSigin();
            //LearnSite.BLL.Survey vbll = new LearnSite.BLL.Survey();
            //vbll.SetClose(Rhid);//开始上课时，先将测验处于关闭状态
            
            // 获取当前节次（按班级年级对应的学段作息）
            string currentSlot = GetCurrentTimeSlot(Rgrade);

            // 检查是否已存在相同记录（现在只检查当天记录）
            if (!IsRecordExists(Rgrade, Rclass, cid, currentSlot))
            {
                // 获取课程标题
                LearnSite.Model.Courses model = new LearnSite.Model.Courses();
                LearnSite.BLL.Courses cs = new LearnSite.BLL.Courses();
                model = cs.GetModel(Int32.Parse(cid));
                string Ssctitle = model.Ctitle;

                // 获取当前时间信息
                DateTime dt = DateTime.Now;
                int Ssyear = dt.Year;
                int Ssmonth = dt.Month;
                int Ssday = dt.Day;
                string dayOfWeek = GetChineseDayOfWeek(dt.DayOfWeek);
                string Ssweek = dayOfWeek;
                string Sstname = HttpUtility.UrlDecode(tcook.Hname);
                int Sstid = Int32.Parse(Hid);

                // 登记上课信息
                LearnSite.BLL.Skdj gbll = new LearnSite.BLL.Skdj();
                gbll.addskdj(Sstid, dt, Rgrade, Rclass, Ssctitle, Ssyear, Ssmonth, Ssday, Ssweek, currentSlot, "正常", Sstname);
            }
        }
    }

    private void ShowSigin()
    {
        if (Request.Cookies[LearnSite.Common.CookieHelp.teaCookieNname] != null)
        {
            string Hid =  tcook.Hid.ToString();
            int Rgrade = Int32.Parse(DDLgrade.SelectedValue);
            int Rclass = Int32.Parse(DDLclass.SelectedValue);
            DateTime dt = DateTime.Now;
            int Qyear = dt.Year;
            int Qmonth = dt.Month;
            int Qday = dt.Day;
            string SignSort = RBsort.SelectedValue;//获取上课页面签到排序方法
            LabelToday.Text = " 服务器日期校准：" + Qyear.ToString() + "年" + Qmonth.ToString() + "月" + Qday.ToString() + "日";
            LearnSite.BLL.Signin sg = new LearnSite.BLL.Signin();
            string pcroom = DDLhouse.SelectedValue;

            // v62 / T9：学号排序（RBsort=1）= 简洁视图；勾了「未签到也排入名单」就把未签到一并查出来
            bool miniMode = SignSort.Equals("1");
            bool withAbsent = miniMode && ChkShowAbsent.Checked;
            gridWrap.Attributes["class"] = miniMode ? "scc-wrap mini" : "scc-wrap";

            DataTable dtSign;
            int envCols = 0;
            //环境视图：按自定义座位布局（SeatLayout/SeatLayoutItem）排布
            if (SignSort.Equals("4"))
            {
                dtSign = BuildEnvironmentTable(Rgrade, Rclass, Qyear, Qmonth, Qday, out envCols);
                DLonline.RepeatColumns = envCols > 0 ? envCols : 8;
            }
            //机房视图
            else if (SignSort.Equals("3"))
            {
                LearnSite.Model.SeatCollect sctm;
                if (LearnSite.Common.XmlHelp.GetHouseMode())
                {
                    //HouseMode：下拉值是 House.Hid，走机房布置（House+Ip）体系，
                    //后台机房怎么布置，这里就怎么排；pcroom 不再当电脑室名称用
                    int houseHid;
                    int.TryParse(pcroom, out houseHid);
                    sctm = sg.StartSignTableHouse(Rgrade, Rclass, Qyear, Qmonth, Qday, houseHid);
                }
                else
                {
                    sctm = sg.StartSignTable(Rgrade, Rclass, Qyear, Qmonth, Qday, pcroom);
                }
                dtSign = sctm.Dt;
                DLonline.RepeatColumns = sctm.Column;   // 列数由服务端给，绝不写死
            }
            //学号排序：简洁视图，一行 10 人
            else if (miniMode)
            {
                dtSign = sg.StartSignSimple(Rgrade, Rclass, Qyear, Qmonth, Qday, withAbsent);
                DLonline.RepeatColumns = 10;
            }
            //其他的视图
            else
            {
                dtSign = sg.StartSignClass(Rgrade, Rclass, Qyear, Qmonth, Qday, SignSort);
                DLonline.RepeatColumns = 8;
            }

            // v63：机房视图用「横向填充」——每行 = 同一排 6 个机位（配合 Bll 里 Py 优先排序）。
            //      好处：机位表还是 6 列 × 8 行；万一有没绑定机位的学生，只会在末尾多出一行，
            //      不会像原来那样把第一格挤掉、整列错位。
            // v64：学号简洁视图也必须「横向填充」——原来是 Vertical（列优先），
            //      10 列 30 人时第一行显示成 1、4、7…，老师要的第一行是 1-10 号。
            DLonline.RepeatDirection = (SignSort.Equals("3") || SignSort.Equals("4") || miniMode)
                ? RepeatDirection.Horizontal : RepeatDirection.Vertical;

            // v69：列间距只对机房视图(3) / 环境视图(4) 生效，按「班级 + 视图」存 SeatColGap
            int gapView = GapViewId(SignSort);
            bool hasCards = dtSign != null && dtSign.Rows.Count > 0;
            bool canGap = gapView > 0 && hasCards && DLonline.RepeatColumns > 1;
            gapBtnBox.Visible = canGap;
            gapPanelBox.Visible = canGap;
            _colGaps = canGap ? LoadColGaps(Rgrade, Rclass, gapView, DLonline.RepeatColumns) : new int[0];
            if (canGap)
            {
                BuildGapPanel(DLonline.RepeatColumns, _colGaps);
            }
            else
            {
                LitGapInputs.Text = "";
                HFcolGaps.Value = "";
                LabelgapMsg.Text = "";
            }

            // v64：机房视图 → 每列上方生成一个「全选」复选框（列数 = sctm.Column，与表格同宽对齐）
            //      没有卡片时（未上课 / 没人签到）不显示，避免出现一排空的全选框
            BuildColPick((SignSort.Equals("3") && hasCards) ? DLonline.RepeatColumns : 0);

            // v62 / T11：必须在 DataBind 之前算出「疑似换位置」，ItemDataBound 才有得高亮
            // 2026-11-05：判据改为「签到机位 vs 固定座位」，需要班级号才能取座位表
            BuildSeatWarn(dtSign, Rgrade, Rclass);

            DLonline.DataSource = dtSign;
            DLonline.DataBind();

            // v62 / T6：已签到人数排除「手动评价」造出来的行，也不含未签到灰卡
            Labelsigin.Text = CountRealOnline().ToString();
            LabelminiOn.Text = Labelsigin.Text;   // v62 / T9 说明行
            lblNoData.Visible = (dtSign == null || dtSign.Rows.Count == 0);

            UpdatePickCount();
        }
    }

    /// <summary>
    /// v68：环境视图（RBsort=4）——按「自定义座位」保存的布局排布当天签到学生。
    /// 布局格内没有学生的位置生成空位行（QmachineShort="空位"），布局之外的学生追加到末尾；
    /// 尚未保存过布局时回退为按学号排序的普通列表（8 列）。
    /// </summary>
    private DataTable BuildEnvironmentTable(int Sgrade, int Sclass, int Qyear, int Qmonth, int Qday, out int envCols)
    {
        envCols = 8;
        LearnSite.BLL.Signin sg = new LearnSite.BLL.Signin();
        DataTable src = sg.StartSignClass(Sgrade, Sclass, Qyear, Qmonth, Qday, "1");

        int rows = 0;
        int cols = 0;
        DataTable items = null;
        try
        {
            DataTable lt = DbHelperSQL.Query("SELECT TOP 1 Slrows,Slcols FROM SeatLayout WHERE Sgrade="
                + Sgrade + " AND Sclass=" + Sclass).Tables[0];
            if (lt.Rows.Count > 0)
            {
                rows = Convert.ToInt32(lt.Rows[0]["Slrows"]);
                cols = Convert.ToInt32(lt.Rows[0]["Slcols"]);
            }
            if (rows > 0 && cols > 0)
            {
                items = DbHelperSQL.Query("SELECT Sid,Snum,Sname,Px,Py FROM SeatLayoutItem WHERE Sgrade="
                    + Sgrade + " AND Sclass=" + Sclass + " ORDER BY Py ASC, Px ASC").Tables[0];
            }
        }
        catch
        {
            rows = 0;
            cols = 0;
            items = null;
        }

        if (rows <= 0 || cols <= 0 || items == null)
        {
            return src;   // 尚未自定义座位：普通学号列表
        }
        envCols = cols;

        // 当天签到学生按学号索引
        Dictionary<string, DataRow> byNum = new Dictionary<string, DataRow>(StringComparer.OrdinalIgnoreCase);
        foreach (DataRow r in src.Rows)
        {
            string num = Convert.ToString(r["Qnum"]).Trim();
            if (num != "" && !byNum.ContainsKey(num))
            {
                byNum[num] = r;
            }
        }

        // 布局项：坐标 -> 学号
        Dictionary<string, string> cellNum = new Dictionary<string, string>();
        foreach (DataRow r in items.Rows)
        {
            int px = Convert.ToInt32(r["Px"]);
            int py = Convert.ToInt32(r["Py"]);
            string num = Convert.ToString(r["Snum"]).Trim();
            if (num == "" || px < 1 || px > cols || py < 1 || py > rows)
            {
                continue;
            }
            cellNum[py + "_" + px] = num;
        }

        DataTable result = src.Clone();
        HashSet<string> usedNum = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        for (int py = 1; py <= rows; py++)
        {
            for (int px = 1; px <= cols; px++)
            {
                string num;
                DataRow match;
                if (cellNum.TryGetValue(py + "_" + px, out num)
                    && byNum.TryGetValue(num, out match)
                    && !usedNum.Contains(num))
                {
                    DataRow copy = result.NewRow();
                    copy.ItemArray = match.ItemArray;
                    // 自定义座位不是机房机位，清空座位号，避免「疑似换位置」误报
                    copy["QmachineShort"] = "";
                    result.Rows.Add(copy);
                    usedNum.Add(num);
                }
                else
                {
                    result.Rows.Add(EmptySeatRow(result, "空位"));
                }
            }
        }

        // 布局之外的学生（未排座 / 新转入）追加到末尾，保证不漏人
        foreach (DataRow r in src.Rows)
        {
            string num = Convert.ToString(r["Qnum"]).Trim();
            if (num != "" && usedNum.Contains(num))
            {
                continue;
            }
            DataRow copy = result.NewRow();
            copy.ItemArray = r.ItemArray;
            copy["QmachineShort"] = "";
            result.Rows.Add(copy);
            if (num != "")
            {
                usedNum.Add(num);
            }
        }

        return result;
    }

    /// <summary>生成一个空位行；各列按数据类型给默认值，避免绑定/ItemDataBound 出错</summary>
    private static DataRow EmptySeatRow(DataTable dt, string seatText)
    {
        DataRow dr = dt.NewRow();
        foreach (DataColumn c in dt.Columns)
        {
            if (c.DataType == typeof(string))
            {
                dr[c] = "";
            }
            else if (c.DataType == typeof(bool))
            {
                dr[c] = false;
            }
            else
            {
                dr[c] = Activator.CreateInstance(c.DataType);
            }
        }
        if (dt.Columns.Contains("QmachineShort"))
        {
            dr["QmachineShort"] = seatText;
        }
        return dr;
    }

    /// <summary>
    /// 绑定"活动名称"筛选下拉：可选"全部活动"或当前学案的某个具体栏目，
    /// 选定具体栏目后签到名单只统计该活动的学生作品完成情况
    /// </summary>
    private void showWorkActivity()
    {
        DDLWorkActivity.Items.Clear();
        DDLWorkActivity.Items.Add(new ListItem("全部活动", ""));
        string cid = DDLCid.SelectedValue;
        if (!String.IsNullOrEmpty(cid))
        {
            LearnSite.BLL.ListMenu lbll = new LearnSite.BLL.ListMenu();
            System.Data.DataTable dt = lbll.GetShowedMenu(Int32.Parse(cid)).Tables[0];
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DDLWorkActivity.Items.Add(new ListItem(dt.Rows[i]["Ltitle"].ToString(), dt.Rows[i]["Lid"].ToString()));
            }
        }
    }

    protected void DDLWorkActivity_SelectedIndexChanged(object sender, EventArgs e)
    {
        ShowSigin();
        HowManyWork();
    }
    /// <summary>
    /// 设置作品展示和汇总表、座位表 链接
    /// </summary>
    private void showwtUrl()
    {
        string Rgrade = DDLgrade.SelectedValue;
        string Rclass = DDLclass.SelectedValue;
        string Rcid = DDLCid.SelectedValue;
        string Houseid = DDLhouse.SelectedValue;
        // 自定义座位入口：始终按当前年级/班级生成，不依赖是否已选学案
        if (!string.IsNullOrEmpty(Rgrade) && !string.IsNullOrEmpty(Rclass))
        {
            HLzuowei.NavigateUrl = "~/teacher/zuowei.aspx?wgrade=" + Rgrade + "&wclass=" + Rclass;
        }
        if (!string.IsNullOrEmpty(Rcid))
        {
            HylkDiskGroup.NavigateUrl = "~/teacher/sharegview.aspx?wgrade=" + Rgrade + "&wclass=" + Rclass;
            HylkDiskstu.NavigateUrl = "~/teacher/shareview.aspx?wgrade=" + Rgrade + "&wclass=" + Rclass;
            HLworkshow.NavigateUrl = "~/teacher/workshow.aspx?wgrade=" + Rgrade + "&wclass=" + Rclass + "&wcid=" + Rcid;
            HLtotal.NavigateUrl = "~/teacher/coursetotal.aspx?wgrade=" + Rgrade + "&wclass=" + Rclass + "&wcid=" + Rcid;
            HLgauge.NavigateUrl = "~/teacher/gaugesum.aspx?wgrade=" + Rgrade + "&wclass=" + Rclass + "&wcid=" + Rcid;
            HLrate.NavigateUrl = "~/teacher/learnrate.aspx?wgrade=" + Rgrade + "&wclass=" + Rclass + "&wcid=" + Rcid;
            HLStuAsk.NavigateUrl = "~/teacher/answer.aspx?wgrade=" + Rgrade + "&wclass=" + Rclass + "&wcid=" + Rcid;


            if (Houseid != "")
                HyperLinkSeat.NavigateUrl = "~/Seat/seatshow.aspx?hid=" + Houseid + "&sgrade=" + Rgrade + "&sclass=" + Rclass;
        }
    }
    private void ShowNoSigin()
    {
        int Rgrade = Int32.Parse(DDLgrade.SelectedValue);
        int Rclass = Int32.Parse(DDLclass.SelectedValue);
        LearnSite.BLL.Students sbll = new LearnSite.BLL.Students();
        int Syear = sbll.GetYear(Rgrade, Rclass);
        DateTime dt = DateTime.Now;
        int Qyear = dt.Year;
        int Qmonth = dt.Month;
        int Qday = dt.Day;
        LearnSite.BLL.Signin sg = new LearnSite.BLL.Signin();
        DLnotline.DataSource = sg.StartNoSignClassTwo(Rgrade, Rclass, Syear, Qyear, Qmonth, Qday);
        DLnotline.DataBind();
        Labelsigno.Text = DLnotline.Items.Count.ToString();
        LabelminiOff.Text = DLnotline.Items.Count.ToString();   // v62 / T9 说明行
    }

    private void GradeClass()
    {
        if (Request.Cookies[LearnSite.Common.CookieHelp.teaCookieNname] != null)
        {
            LearnSite.BLL.Room room = new LearnSite.BLL.Room();

            string Hid = tcook.Hid.ToString();
            string grad = Request.QueryString["grade"];
            string classCode = Request.QueryString["class"];
            
            // 首先尝试智能选择
            bool smartSelected = TrySmartSelection();
            
            if (!smartSelected)
            {
                // 如果智能选择失败，使用原有逻辑
                DDLgrade.DataSource = room.GetGrade(Int32.Parse(Hid));
                DDLgrade.DataTextField = "Rgrade";
                DDLgrade.DataValueField = "Rgrade";
                DDLgrade.DataBind();
                if (!string.IsNullOrEmpty(grad))
                {
                    Session[Hid + "grade"] = grad;
                }
                if (Session[Hid + "grade"] != null)
                    DDLgrade.SelectedValue = Session[Hid + "grade"].ToString();

                int Rgrade = Int32.Parse(DDLgrade.SelectedValue);
                LearnSite.BLL.Room rm = new LearnSite.BLL.Room();
                DDLclass.DataSource = rm.GetLimitClass(Rgrade);
                DDLclass.DataTextField = "Rclass";
                DDLclass.DataValueField = "Rclass";
                DDLclass.DataBind();
                if (!string.IsNullOrEmpty(classCode))
                {
                    Session[Hid + "class"] = classCode;
                }
                if (Session[Hid + "class"] != null)
                    DDLclass.SelectedValue = Session[Hid + "class"].ToString();
            }
        }
    }

    private Dictionary<string, int> _qfCounts;
    private bool _qfCountsLoaded;
    private Dictionary<string, int> _wkCounts;
    private bool _wkCountsLoaded;
    private HashSet<string> _wholeNums;
    private bool _wholeNumsLoaded;

    /// <summary>
    /// 当前学案「整课评价」（ListMenu.Ltype=41）已提交的学生学号：
    /// 提交写在 GaugeFeedback，自评行按 Fnum 归属，组内互评行按评价人 Fsid 归属。
    /// 每次请求只查一次；表或数据缺失时返回 null，不影响原有作品统计。
    /// </summary>
    private HashSet<string> WholeSubmittedNums()
    {
        if (_wholeNumsLoaded) return _wholeNums;
        _wholeNumsLoaded = true;
        try
        {
            string cid = DDLCid.SelectedValue;
            if (string.IsNullOrEmpty(cid)) return _wholeNums;
            int c = Int32.Parse(cid);
            _wholeNums = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            DataTable self = DbHelperSQL.Query(
                "SELECT DISTINCT f.Fnum AS num FROM GaugeFeedback f INNER JOIN ListMenu m ON m.Lid=f.Flid"
                + " WHERE f.Fcid=" + c + " AND m.Lcid=" + c + " AND m.Ltype=41"
                + " AND (f.Fwid IS NULL OR f.Fwid=0) AND f.Frole=0").Tables[0];
            foreach (DataRow row in self.Rows)
            {
                string num = Convert.ToString(row["num"]).Trim();
                if (num != "") _wholeNums.Add(num);
            }

            DataTable peer = DbHelperSQL.Query(
                "SELECT DISTINCT s.Snum AS num FROM GaugeFeedback f INNER JOIN ListMenu m ON m.Lid=f.Flid"
                + " INNER JOIN Students s ON s.Sid=f.Fsid"
                + " WHERE f.Fcid=" + c + " AND m.Lcid=" + c + " AND m.Ltype=41"
                + " AND (f.Fwid IS NULL OR f.Fwid=0) AND f.Frole=1").Tables[0];
            foreach (DataRow row in peer.Rows)
            {
                string num = Convert.ToString(row["num"]).Trim();
                if (num != "") _wholeNums.Add(num);
            }
        }
        catch
        {
            _wholeNums = null;
        }
        return _wholeNums;
    }

    /// <summary>
    /// 当前学案下每个学生提交的数据收集表条数（「全部活动」时与作品数累加）。
    /// 每次请求只查一次；表或数据缺失时返回 null，不影响原有作品统计。
    /// </summary>
    private Dictionary<string, int> QfCounts()
    {
        if (_qfCountsLoaded) return _qfCounts;
        _qfCountsLoaded = true;
        try
        {
            string cid = DDLCid.SelectedValue;
            if (string.IsNullOrEmpty(cid)) return _qfCounts;
            DataTable dt = DbHelperSQL.Query(
                "SELECT d.Dsnum, COUNT(*) AS c FROM QfData d INNER JOIN QfTask t ON t.Qid=d.Qid WHERE t.Qcid=" + Int32.Parse(cid) + " GROUP BY d.Dsnum").Tables[0];
            _qfCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (DataRow row in dt.Rows)
            {
                string num = Convert.ToString(row["Dsnum"]).Trim();
                if (num != "") _qfCounts[num] = Convert.ToInt32(row["c"]);
            }
        }
        catch
        {
            _qfCounts = null;
        }
        return _qfCounts;
    }

    /// <summary>
    /// 当前学案下每个学生提交的作品条数（「全部活动」时按学案累计，而不是只看签到行里单个活动的 Qwork）。
    /// </summary>
    private Dictionary<string, int> WorkCounts()
    {
        if (_wkCountsLoaded) return _wkCounts;
        _wkCountsLoaded = true;
        try
        {
            string cid = DDLCid.SelectedValue;
            if (string.IsNullOrEmpty(cid)) return _wkCounts;
            DataTable dt = DbHelperSQL.Query(
                "SELECT Wnum, COUNT(*) AS c FROM Works WHERE Wcid=" + Int32.Parse(cid) + " GROUP BY Wnum").Tables[0];
            _wkCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (DataRow row in dt.Rows)
            {
                string num = Convert.ToString(row["Wnum"]).Trim();
                if (num != "") _wkCounts[num] = Convert.ToInt32(row["c"]);
            }
        }
        catch
        {
            _wkCounts = null;
        }
        return _wkCounts;
    }

    private void HowManyWork()
    {
        int i = 0;
        foreach (DataListItem item in this.DLonline.Items)
        {
            if (Int32.Parse(((Label)item.FindControl("Labelwork")).Text) > 0)
            {
                i++;
            }
        }
        Labelcount.Text = "已经提交作品共" + i.ToString() + "位";
    }

    // 座位卡「作业得分」的定位范围：当前选中课程 + 当前活动（ListMenu.Lxid），每次请求只解析一次
    private int _seatScopeCid = -1;
    private int _seatScopeMid = -1;
    private int _seatScopeLtype = -1;

    private void ResolveSeatScope()
    {
        if (_seatScopeCid >= 0)
        {
            return;
        }
        _seatScopeCid = 0;
        _seatScopeMid = 0;
        _seatScopeLtype = 0;
        Int32.TryParse(DDLCid.SelectedValue, out _seatScopeCid);
        if (DDLWorkActivity != null && !string.IsNullOrEmpty(DDLWorkActivity.SelectedValue))
        {
            int lidSel;
            if (Int32.TryParse(DDLWorkActivity.SelectedValue, out lidSel) && lidSel > 0)
            {
                DataTable dtScope = LearnSite.DBUtility.DbHelperSQL.Query(
                    "SELECT TOP 1 Lxid,Ltype FROM ListMenu WHERE Lid=" + lidSel).Tables[0];
                if (dtScope.Rows.Count > 0)
                {
                    if (!DBNull.Value.Equals(dtScope.Rows[0]["Lxid"]))
                    {
                        _seatScopeMid = Convert.ToInt32(dtScope.Rows[0]["Lxid"]);
                    }
                    if (!DBNull.Value.Equals(dtScope.Rows[0]["Ltype"]))
                    {
                        _seatScopeLtype = Convert.ToInt32(dtScope.Rows[0]["Ltype"]);
                    }
                }
            }
        }
    }

    protected void DLonline_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        Color cr = Color.Silver;
        Label hl = new Label();
        hl = (Label)e.Item.FindControl("HyperSname");
        HyperLink lk = (HyperLink)e.Item.FindControl("Groupflag");
        LinkButton lbunlock = (LinkButton)e.Item.FindControl("Lunlock");
        if (!string.IsNullOrEmpty(hl.Text))
        {
            Label lb = new Label();
            lb = (Label)e.Item.FindControl("Labelwork");
            int Qwork = Int32.Parse((lb.Text));
            
            // 获取学生学号，用于查询作业得分
            Label lbqnum = (Label)e.Item.FindControl("Labelqnum");
            string myqnum = lbqnum.Text;
            
            // 查询作业得分：按当前选中的学案（课程）与活动定位，
            // 保证座位卡显示的分数和点击跳转的页面都属于教师当前正在上的这节课
            ResolveSeatScope();
            int Wscore = 0;
            string scoreJumpUrl = "";
            if (_seatScopeLtype == 40 && _seatScopeMid > 0)
            {
                // 数据收集环节（Ltype=40）：提交记录在 QfData，点击打开该生的详细收集页
                string qfSql = "SELECT TOP 1 Did,Dscore FROM QfData WHERE Qid=" + _seatScopeMid
                    + " AND Dsnum='" + myqnum + "' ORDER BY Did DESC";
                DataTable dtQf = LearnSite.DBUtility.DbHelperSQL.Query(qfSql).Tables[0];
                if (dtQf.Rows.Count > 0)
                {
                    DataRow rowQf = dtQf.Rows[0];
                    if (!DBNull.Value.Equals(rowQf["Dscore"]) && Convert.ToInt32(rowQf["Dscore"]) > 0)
                    {
                        Wscore = Convert.ToInt32(rowQf["Dscore"]);
                    }
                    scoreJumpUrl = ResolveUrl("~/teacher/qfdetail.aspx")
                        + "?qid=" + _seatScopeMid + "&did=" + Convert.ToInt32(rowQf["Did"]);
                }
            }
            else
            {
                string sql;
                if (_seatScopeCid > 0 && _seatScopeMid > 0)
                {
                    sql = "SELECT TOP 1 Wid,Wscore,Wcid,Wmid,Wtype FROM Works WHERE Wnum = '" + myqnum
                        + "' AND Wcid = " + _seatScopeCid + " AND Wmid = " + _seatScopeMid + " ORDER BY Wid DESC";
                }
                else if (_seatScopeCid > 0)
                {
                    sql = "SELECT TOP 1 Wid,Wscore,Wcid,Wmid,Wtype FROM Works WHERE Wnum = '" + myqnum
                        + "' AND Wcid = " + _seatScopeCid + " ORDER BY Wid DESC";
                }
                else
                {
                    sql = "SELECT TOP 1 Wid,Wscore,Wcid,Wmid,Wtype FROM Works WHERE Wnum = '" + myqnum
                        + "' ORDER BY Wid DESC";
                }
                DataTable dtScore = LearnSite.DBUtility.DbHelperSQL.Query(sql).Tables[0];
                if (dtScore.Rows.Count > 0)
                {
                    DataRow rowScore = dtScore.Rows[0];
                    Wscore = Convert.ToInt32(rowScore["Wscore"]);
                    int jWcid = DBNull.Value.Equals(rowScore["Wcid"]) ? 0 : Convert.ToInt32(rowScore["Wcid"]);
                    int jWmid = DBNull.Value.Equals(rowScore["Wmid"]) ? 0 : Convert.ToInt32(rowScore["Wmid"]);
                    int jWgrade;
                    int jWclass;
                    if (!Int32.TryParse(DDLgrade.SelectedValue, out jWgrade)) { jWgrade = 0; }
                    if (!Int32.TryParse(DDLclass.SelectedValue, out jWclass)) { jWclass = 0; }
                    scoreJumpUrl = ResolveUrl("~/teacher/circleshow.aspx")
                        + "?sg=" + jWgrade + "&sc=" + jWclass + "&ci=" + jWcid + "&mi=" + jWmid
                        + "&ty=" + Server.UrlEncode(Convert.ToString(rowScore["Wtype"]))
                        + "&wid=" + Convert.ToString(rowScore["Wid"]);
                }
            }
            
            // 设置作业得分显示
            Label lbwscore = (Label)e.Item.FindControl("LabelWscore");
            if (lbwscore != null)
            {
                // v60：显示为「铅笔图标 + 分数」（\U0001F58A 转义，.cs 无 BOM 直写 emoji 会乱码）
                // 颜色交给 css/theme/teacher/start-card.css：>0 深红(.ws) / 0 与未评 淡灰(.ws.z)
                lbwscore.Text = "\U0001F58A" + Wscore.ToString();
                lbwscore.CssClass = (Wscore > 0) ? "ws" : "ws z";
                // 当前课程/活动下有作品时，点击得分直接打开该生这篇作品的展播页
                if (scoreJumpUrl != "")
                {
                    lbwscore.CssClass = (Wscore > 0) ? "ws jump" : "ws z jump";
                    lbwscore.ToolTip = (_seatScopeLtype == 40)
                        ? "数据收集得分 " + Wscore + " 分，点击查看收集内容"
                        : "作业得分 " + Wscore + " 分，点击查看这篇作品";
                    // 另开新页面查看作品，保留当前座位布局页面不跳走
                    lbwscore.Attributes["onclick"] = "event.stopPropagation();window.open('"
                        + scoreJumpUrl + "','_blank');";
                }
            }
            
            // 查询当前选中学案的最新作品评价状态
            CheckBox cbgrade = (CheckBox)e.Item.FindControl("CBgrade");
            if (cbgrade != null && !string.IsNullOrEmpty(DDLCid.SelectedValue))
            {
                int Wcid = Int32.Parse(DDLCid.SelectedValue);
                string checkSql = "SELECT TOP 1 Wcheck FROM Works WHERE Wnum = '" + myqnum + "' AND Wcid = " + Wcid + " ORDER BY Wid DESC";
                bool isChecked = LearnSite.DBUtility.DbHelperSQL.FindNum(checkSql) > 0;
                cbgrade.Checked = isChecked;
            }
            
            // 若教师选择了具体活动，作品完成情况只统计该活动（栏目 Lxid 对应）的提交数量
            if (DDLWorkActivity != null && !string.IsNullOrEmpty(DDLWorkActivity.SelectedValue)
                && !string.IsNullOrEmpty(DDLCid.SelectedValue))
            {
                int lidVal;
                if (int.TryParse(DDLWorkActivity.SelectedValue, out lidVal) && lidVal > 0)
                {
                    int ltype = LearnSite.DBUtility.DbHelperSQL.FindNum("SELECT TOP 1 Ltype FROM ListMenu WHERE Lid=" + lidVal);
                    int lxid = LearnSite.DBUtility.DbHelperSQL.FindNum("SELECT Lxid FROM ListMenu WHERE Lid=" + lidVal);
                    if (lxid > 0 && ltype == 40)
                    {
                        // 数据收集环节（Ltype=40）：提交写的是 QfData，不是 Works
                        string qfSql = "SELECT COUNT(*) FROM QfData WHERE Qid=" + lxid + " AND Dsnum='" + myqnum + "'";
                        Qwork = LearnSite.DBUtility.DbHelperSQL.FindNum(qfSql);
                    }
                    else if (ltype == 41)
                    {
                        // 整课评价（Ltype=41，Lxid=0）：提交写在 GaugeFeedback，自评按 Fnum、组内互评按评价人 Fsid 归属
                        string wholeSql = "SELECT CASE WHEN EXISTS(SELECT 1 FROM GaugeFeedback f WHERE f.Flid=" + lidVal
                            + " AND (f.Fwid IS NULL OR f.Fwid=0) AND ((f.Frole=0 AND f.Fnum='" + myqnum
                            + "') OR (f.Frole=1 AND f.Fsid=(SELECT TOP 1 Sid FROM Students WHERE Snum='" + myqnum + "')))) THEN 1 ELSE 0 END";
                        Qwork = LearnSite.DBUtility.DbHelperSQL.FindNum(wholeSql);
                    }
                    else if (lxid > 0)
                    {
                        string workSql = "SELECT COUNT(*) FROM Works WHERE Wnum='" + myqnum + "' AND Wcid=" + DDLCid.SelectedValue + " AND Wmid=" + lxid;
                        Qwork = LearnSite.DBUtility.DbHelperSQL.FindNum(workSql);
                    }
                    else
                    {
                        Qwork = 0;
                    }
                    lb.Text = Qwork.ToString();
                }
            }
            else if (myqnum != "" && !string.IsNullOrEmpty(DDLCid.SelectedValue))
            {
                // 「全部活动」：累计当前学案下所有活动的提交（作品 + 数据收集 + 整课评价），
                // 不再只依赖签到行 Signin.Qwork（它只在最近一次上传时按单个活动 Wcid 重算）
                int total = 0;
                int n;
                Dictionary<string, int> wkCounts = WorkCounts();
                if (wkCounts != null && wkCounts.TryGetValue(myqnum, out n)) total += n;
                Dictionary<string, int> qfCounts = QfCounts();
                if (qfCounts != null && qfCounts.TryGetValue(myqnum, out n)) total += n;
                HashSet<string> wholeNums = WholeSubmittedNums();
                if (wholeNums != null && wholeNums.Contains(myqnum)) total += 1;
                if (total > Qwork)
                {
                    Qwork = total;
                    lb.Text = Qwork.ToString();
                }
            }
            
            // 作品数量颜色：取图例 Label 的色值，同时给「姓名前的色块」和「卡片左侧色条」上色
            Color wkColor = Labelnocolor.BackColor;// 0 个作品 = 图例中的灰色
            if (Qwork == 1) wkColor = Labelone.BackColor;
            else if (Qwork == 2) wkColor = Labeltwo.BackColor;
            else if (Qwork == 3) wkColor = Labelthree.BackColor;
            else if (Qwork == 4) wkColor = Labelfour.BackColor;
            else if (Qwork > 4) wkColor = Labelmore.BackColor;

            Label lwk = (Label)e.Item.FindControl("Labelwk");
            if (lwk != null)
            {
                lwk.BackColor = wkColor;
                lwk.ToolTip = Qwork > 0 ? ("已提交作品 " + Qwork + " 个") : "没有作品";
            }
            // v60：完成度颜色同时写到卡片根节点 --wk，供左侧 4px 色条使用
            System.Web.UI.HtmlControls.HtmlGenericControl cardBox0 =
                (System.Web.UI.HtmlControls.HtmlGenericControl)e.Item.FindControl("cardBox");
            if (cardBox0 != null && Qwork > 0)
            {
                cardBox0.Attributes["style"] = "--wk:" + ColorTranslator.ToHtml(wkColor) + ";";
            }

            // v62 / T9：未签到并入名单的卡（有姓名但 Qid=0）—— 灰显、座位显示「—」、不挂评价弹窗
            bool isAbsent = (this.DLonline.DataKeys[e.Item.ItemIndex].ToString() == "0");
            bool isWarn = (cardBox0 != null && _warnQnums != null && _warnQnums.Contains(hl.Text));
            if (isAbsent)
            {
                if (cardBox0 != null)
                {
                    cardBox0.Attributes["class"] = isWarn ? "divonline absent warn" : "divonline absent";
                }
                ((Label)e.Item.FindControl("LabelQmachine")).Text = "—";
                ((Label)e.Item.FindControl("Labelcolor")).Visible = false;
                lbunlock.Visible = false;
                hl.ToolTip = "今天未签到：勾选后扣分会自动补一条签到记录，学生迟到登录后标记自动消失、分数保留";
            }
            else
            {
                // v63：这台电脑的 IP 不在机房座位表里 → 座位号显示「未绑定机位」
                //      （这类学生已被挪到名单末尾，不再占用第一行第一列）
                Label lseat = (Label)e.Item.FindControl("LabelQmachine");
                if (lseat != null && lseat.Text.Trim() == "" && !RBsort.SelectedValue.Equals("4"))
                {
                    lseat.Text = "未绑定机位";
                    lseat.ToolTip = "这台电脑的 IP 不在机房座位表里，已排到名单末尾";
                }
                if (isWarn && cardBox0 != null)
                {
                    // v62 / T11：疑似换位置 → 橙色高亮（只提示，不改数据）
                    cardBox0.Attributes["class"] = "divonline warn";
                }
            }

            // v65：整张卡片可点 = 勾选/取消勾选（小方框太难点）；
            //      姓名、组图标、踢下线按钮会在各自 onclick 里 stopPropagation，不冲突。
            if (cardBox0 != null && hl.Text != "")
            {
                cardBox0.Attributes["onclick"] = "sccToggleCard(this, event);";
            }

            string sleader = ((Label)e.Item.FindControl("LabelSleader")).Text.ToLower();
            string sgroup = ((Label)e.Item.FindControl("LabelSgroup")).Text;
            string sgtitle = ((Label)e.Item.FindControl("LabelSgtitle")).Text;
            string vpath = "~/images/gcard.gif";
            string Qid = this.DLonline.DataKeys[e.Item.ItemIndex].ToString();
            string curCid = DDLCid.SelectedValue;
            if (sgroup == "" || sgroup == "0")
            {
                lk.ToolTip = "未分组";
                vpath = "~/images/ncard.gif";//如果未分组,换图标
            }
            else
            {
                int sgp = Int32.Parse(sgroup);
                ((Label)e.Item.FindControl("Labelcolor")).ForeColor = LearnSite.Common.ColorDeel.GroupColor(sgp);//设置组颜色标志，以便签到页面查找

                if (sleader == "true" && sgp > 0)
                {
                    vpath = "~/images/gflag.gif";//如果是组长的话,换图标
                    lk.ToolTip = sgroup + "小组组长";
                    if (sgtitle != "")
                        lk.ToolTip = sgtitle + "组长";
                    if (curCid != "")
                    {
                        string jslk = "event.stopPropagation();attitudegroup('" + sgroup + "', '" + hl.Text + "', '" + Qid + "', '" + curCid + "');";
                        lk.Attributes.Add("onclick", jslk);
                    }
                }
                else
                {
                    vpath = "~/images/gcard.gif";//小组成员图标
                    lk.ToolTip = sgroup + "小组成员";
                    if (sgtitle != "")
                        lk.ToolTip = sgtitle + "小组成员";
                }
            }
            lk.ImageUrl = vpath + "?temp=" + DateTime.Now.Millisecond.ToString();
            int Qattitude = Int32.Parse(((Label)e.Item.FindControl("Labelattitude")).Text);
            string Qnote = ((Label)e.Item.FindControl("Labelnote")).Text;
            // v60：表现分胶囊（正=绿、负=红、0=灰）
            Label latt = (Label)e.Item.FindControl("Labelattitude");
            if (latt != null)
            {
                latt.CssClass = (Qattitude > 0) ? "att p" : ((Qattitude < 0) ? "att n" : "att z");
                latt.Text = (Qattitude > 0 ? "+" : "") + Qattitude.ToString();
                // v64：表现分胶囊 hover 显示本课评价内容（Qnote 是 "; " 拼接的累加评语）
                latt.ToolTip = string.IsNullOrEmpty(Qnote)
                    ? "本课暂无评价"
                    : "本课评价：" + Qnote.Replace("; ", "\n");
            }
            // v60：小组分显示成「组N」
            Label lgc = (Label)e.Item.FindControl("Labelcolor");
            if (lgc != null && lgc.Text.Length > 0)
            {
                lgc.Text = "组" + lgc.Text;
            }
            if (curCid != "" && !isAbsent)
            {
                // 修改点击事件，先显示评价内容，然后再打开attitude.aspx页面
                // v65：点姓名只开评价弹窗，不再顺带勾选卡片 ⇒ 先阻止冒泡到 cardBox 的 onclick
                string jsstr = "event.stopPropagation();setTimeout(function() { attitude('" + Qid + "', '" + Server.UrlEncode(hl.Text) + "', '" + Qattitude + "', '" + curCid + "'); }, 0);";
                hl.Attributes.Add("onclick", jsstr);
            }
            string pp = LearnSite.Common.Photo.ExistStuPhoto(myqnum);
            if (pp != "none")
            {
                lbqnum.Attributes.Add("class", "tooltip");
                lbqnum.ToolTip = pp;
                lbqnum.BackColor = Color.Bisque;
            }
            if (Qattitude != 0)
            {
                hl.ToolTip = "学习表现：" + Qnote + "\n评价得分：  " + Qattitude;
            }
            else
            {
                hl.ToolTip = "点击评价学习表现";
            }
            if (!LearnSite.Common.App.IsLogin(myqnum))
            {
                lbunlock.Visible = false;
            }
            else
            {
                lbunlock.Attributes.Add("onclick", "event.stopPropagation();return   confirm('您确定要将该生踢下线吗？');");
            }
        }
        else
        {
            lbunlock.Visible = false;
            lk.ImageUrl = "~/images/nocomputer.gif" + "?temp=" + DateTime.Now.Millisecond.ToString();
            ((Label)e.Item.FindControl("Labelcolor")).Visible = false;
            ((Label)e.Item.FindControl("HyperSname")).Visible = false;
            ((Label)e.Item.FindControl("Labelqnum")).Visible = false;
            // v60：空位卡样式（虚线框、只显示座位号）
            System.Web.UI.HtmlControls.HtmlGenericControl cardBox1 =
                (System.Web.UI.HtmlControls.HtmlGenericControl)e.Item.FindControl("cardBox");
            if (cardBox1 != null)
            {
                cardBox1.Attributes["class"] = "divonline empty";
            }

        }
    }

    protected void DDLgrade_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (Request.Cookies[LearnSite.Common.CookieHelp.teaCookieNname] != null)
        {
            if (DDLgrade.SelectedValue != null)
            {
                int Rgrade = Int32.Parse(DDLgrade.SelectedValue);
                LearnSite.BLL.Room rm = new LearnSite.BLL.Room();
                DDLclass.DataSource = rm.GetLimitClass(Rgrade);
                DDLclass.DataBind();
                Showkc();
                ShowSigin();
                ShowNoSigin();
                HowManyWork();
                string Hid = tcook.Hid.ToString();
                Session[Hid + "grade"] = DDLgrade.SelectedValue;
                Session[Hid + "class"] = DDLclass.SelectedValue;
                BtnaAllQuit.Enabled = true;
                showLock();
                // v67：换年级同样要清掉旧学案选中，否则会沿用上一个年级的课程
                DDLCid.ClearSelection();
                DDLCid.SelectedIndex = -1;
                showCid();
                showwtUrl();
                showMenu();
            }
        }
    }
    protected void Btnstudent_Click(object sender, EventArgs e)
    {
        int Rgrade = Int32.Parse(DDLgrade.SelectedValue);
        int Rclass = Int32.Parse(DDLclass.SelectedValue);
        LearnSite.Common.CookieHelp.SimulationStudentCookies(Rgrade, Rclass);//模拟该班级学生登录cookies设置
        System.Threading.Thread.Sleep(200);
        Response.Redirect("~/index.aspx", true);
    }
    protected void DDLclass_SelectedIndexChanged(object sender, EventArgs e)
    {
            if (DDLclass.SelectedValue != null)
        {
            string Hid = tcook.Hid.ToString();
            Session[Hid + "class"] = DDLclass.SelectedValue;
            // v67：换班必须重新绑学案下拉 —— 每个班进度不同，标签和默认值都要跟着变。
            //      原来这里漏了 showCid()，下拉的【已学】/【未学】一直停留在上一个班。
            DDLCid.ClearSelection();
            DDLCid.SelectedIndex = -1;
            showCid();
            Showkc();
            ShowSigin();
            ShowNoSigin();
            HowManyWork();
            BtnaAllQuit.Enabled = true;
            showLock();
            showwtUrl();
            showMenu();
        }
    }
    protected void DLdonekc_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        int Wcid = Int32.Parse(DLdonekc.DataKeys[e.Item.ItemIndex].ToString());
        LearnSite.BLL.Works bll = new LearnSite.BLL.Works();
        int Rgrade = Int32.Parse(DDLgrade.SelectedValue);
        int Rclass = Int32.Parse(DDLclass.SelectedValue);
        ((Label)e.Item.FindControl("wk")).Text = bll.HowCourseWorks(Wcid, Rgrade, Rclass);
    }
    protected void DLnotline_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        Label hl = new Label();
        hl = (Label)e.Item.FindControl("lbQname");
        Label lb = new Label();
        lb = (Label)e.Item.FindControl("LabelNnum");
        string jsstr = "notsg('" + lb.Text + "', '" + DDLgrade.SelectedValue + "', '" + Server.UrlEncode(hl.Text) + "');";
        hl.Attributes.Add("onclick", jsstr);

        string pp = LearnSite.Common.Photo.ExistStuPhoto(lb.Text);
        if (pp != "none")
        {
            lb.Attributes.Add("class", "tooltip");
            lb.ToolTip = pp;
            lb.BackColor = Color.Bisque;
        }

        LearnSite.BLL.NotSign bll = new LearnSite.BLL.NotSign();
        string getnote = bll.GetNoteToday(lb.Text);
        if (getnote.Trim() != "")
            hl.ToolTip = getnote;
        else
            hl.ToolTip = "点击请给未签到备注";
    }
    protected void DLnewkc_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        CheckBox cb = new CheckBox();
        cb = (CheckBox)e.Item.FindControl("Ck");
        ImageButton imgbtn = new ImageButton();
        imgbtn = (ImageButton)e.Item.FindControl("PubSet");
        if (cb.Checked)
        {
            cb.ToolTip = "已发布";
            imgbtn.ToolTip = "点击隐藏";
        }
        else
        {
            cb.ToolTip = "已隐藏";
            imgbtn.ToolTip = "点击发布";
        }
    }
    protected void DLonline_ItemCommand(object source, DataListCommandEventArgs e)
    {
        string myqnum = ((Label)e.Item.FindControl("Labelqnum")).Text;
        if (e.CommandName == "UnLock")
        {
            LearnSite.Common.App.AppUserRemove(myqnum);//在线列表中踢除
            LearnSite.Common.App.AppKickUserAdd(myqnum);//踢除列表中增加
            ((LinkButton)e.Item.FindControl("Lunlock")).Enabled = false;
            System.Threading.Thread.Sleep(500);
        }
        ShowSigin();
    }
    protected void BtnaAllQuit_Click(object sender, EventArgs e)
    {
        if (Request.Cookies[LearnSite.Common.CookieHelp.teaCookieNname] != null)
        {
            int sgrade = 0;
            int sclass = 0;
            if (DDLclass.SelectedValue != "")
                sclass = Int32.Parse(DDLclass.SelectedValue);
            if (DDLgrade.SelectedValue != "")
                sgrade = Int32.Parse(DDLgrade.SelectedValue);
            LearnSite.Common.App.GradeClassRemove(sgrade, sclass);
            BtnaAllQuit.Enabled = false;
            ShowSigin();
        }
    }
    /// <summary>
    /// v66：「下课」= 结束本节课 —— 学生全部下线 **并且**取消「正在上课」状态。
    /// 原来只有「全班下线」，它只清学生在线状态，Room.Rset 仍是 1，
    /// 机房一直显示这个班在上课（要等 60 分钟超时才释放）。
    /// </summary>
    protected void BtnEndClass_Click(object sender, EventArgs e)
    {
        if (Request.Cookies[LearnSite.Common.CookieHelp.teaCookieNname] != null)
        {
            int sgrade = 0;
            int sclass = 0;
            if (DDLclass.SelectedValue != "")
                sclass = Int32.Parse(DDLclass.SelectedValue);
            if (DDLgrade.SelectedValue != "")
                sgrade = Int32.Parse(DDLgrade.SelectedValue);

            LearnSite.Common.App.GradeClassRemove(sgrade, sclass);   // ① 学生下线
            ReleaseTeaching();                                        // ② 取消上课状态（Room.Rset=0 + 清 Session）

            BtnaAllQuit.Enabled = false;
            BtnEndClass.Enabled = false;
            ShowSigin();
            // 控件锁定状态是 Page_Load 里按「上课中」设的，重载一次回到未上课的样子
            Page.ClientScript.RegisterStartupScript(this.GetType(), "endclassReload",
                "setTimeout(function(){location.href=location.pathname+location.search;},400);", true);
        }
    }
    /// <summary>v70：恢复上次选择的签到视图——Session 优先，其次教师库内偏好（Teacher.Hsignsort），都没有时默认机房视图</summary>
    private void RestoreSortView()
    {
        string Hid = tcook.Hid.ToString();
        string v = Convert.ToString(Session[Hid + "signsort"]);
        if (string.IsNullOrEmpty(v))
        {
            int dbView = 3;
            try
            {
                dbView = new LearnSite.BLL.Teacher().GetSignSort(tcook.Hid);
            }
            catch
            {
                dbView = 3;
            }
            v = dbView.ToString();
            Session[Hid + "signsort"] = v;
        }
        ListItem it = RBsort.Items.FindByValue(v);
        if (it == null)
        {
            return;
        }
        RBsort.ClearSelection();
        it.Selected = true;
    }
    protected void RBsort_SelectedIndexChanged(object sender, EventArgs e)
    {
        // v70：记住当前视图，切到其他页面再回来仍显示该视图；同时写入教师偏好，退出再登录也保持
        string Hid = tcook.Hid.ToString();
        Session[Hid + "signsort"] = RBsort.SelectedValue;
        int view;
        if (int.TryParse(RBsort.SelectedValue, out view))
        {
            try
            {
                new LearnSite.BLL.Teacher().SetSignSort(tcook.Hid, view);
            }
            catch
            {
                // 迁移未执行或数据库异常时不影响本页切换
            }
        }
        ShowSigin();
    }
    protected void CheckBoxip_CheckedChanged(object sender, EventArgs e)
    {
        int Rgrade = Int32.Parse(DDLgrade.SelectedValue);
        int Rclass = Int32.Parse(DDLclass.SelectedValue);
        LearnSite.BLL.Room rm = new LearnSite.BLL.Room();
        bool rlock = CheckBoxip.Checked;
        rm.UpdateLock(Rgrade, Rclass, rlock);
    }
    protected void CheckBoxFace_CheckedChanged(object sender, EventArgs e)
    {
        ShowSigin();
        ShowNoSigin();
    }
    protected void DLnewkc_ItemCommand(object source, DataListCommandEventArgs e)
    {
        int Cid = Int32.Parse(DLnewkc.DataKeys[e.Item.ItemIndex].ToString());
        if (e.CommandName == "P" && Btnset.Enabled)
        {
            LearnSite.BLL.Courses cbll = new LearnSite.BLL.Courses();
            cbll.UpdateCpublish(Cid);
            System.Threading.Thread.Sleep(200);
            Showkc();
            showCid(); 
            showMenu();
        }
    }
    protected void CheckBoxOpen_CheckedChanged(object sender, EventArgs e)
    {
        int Rgrade = Int32.Parse(DDLgrade.SelectedValue);
        int Rclass = Int32.Parse(DDLclass.SelectedValue);
        LearnSite.BLL.Room rm = new LearnSite.BLL.Room();
        bool ropen = CheckBoxOpen.Checked;
        rm.UpdateRopen(Rgrade, Rclass, ropen);

        // 勾选快速模式时，同步固化"当前所选学案"到 Rcid。
        // 否则 Rcid 只由"开始上课"写入：从未上课的班级 Rcid 为空，学生登录后只会进入
        // "我的课程"而进不了具体学案；残留旧值时则会进入上一次上课的旧学案。
        if (ropen)
        {
            string cid = DDLCid.SelectedValue;
            int cidValue;
            if (!string.IsNullOrEmpty(cid) && int.TryParse(cid, out cidValue) && cidValue > 0)
            {
                // 仅在校验学案仍存在时写入（DDLCid 列表本身已过滤未发布/已删除的学案）
                LearnSite.BLL.Courses cbll = new LearnSite.BLL.Courses();
                if (cbll.Exists(cidValue))
                {
                    rm.UpdateRcid(Rgrade, Rclass, cidValue);
                }
            }
        }
    }
    /// <summary>
    /// 学生导航栏目位置：顶部 / 左侧悬浮 切换（按班级保存到 Room.Rnavpos）
    /// </summary>
    protected void CheckBoxNavPos_CheckedChanged(object sender, EventArgs e)
    {
        int Rgrade = Int32.Parse(DDLgrade.SelectedValue);
        int Rclass = Int32.Parse(DDLclass.SelectedValue);
        LearnSite.BLL.Room rm = new LearnSite.BLL.Room();
        rm.UpdateRnavpos(Rgrade, Rclass, CheckBoxNavPos.Checked ? 1 : 0);
    }
    protected void Btnrefresh_Click(object sender, ImageClickEventArgs e)
    {
        if (Request.Cookies[LearnSite.Common.CookieHelp.teaCookieNname] != null)
        {
            if (!Btnset.Enabled)
            {
                string Hid = tcook.Hid.ToString();
                Btnset.Enabled = false;
                DDLgrade.Enabled = false;
                DDLclass.Enabled = false;
                DDLhouse.Enabled = false;
                DDLCid.Enabled = false;
                Btnstudent.Enabled = true;
                ShowSigin();
                ShowNoSigin();
                HowManyWork();

                // 添加JavaScript确保客户端控件也被禁用
                string disableScriptForRefresh = @"setTimeout(function() {
                    var ddlgrade = document.getElementById('" + DDLgrade.ClientID + @"');
                    var ddlclass = document.getElementById('" + DDLclass.ClientID + @"');
                    var ddlcid = document.getElementById('" + DDLCid.ClientID + @"');
                    var ddlhouse = document.getElementById('" + DDLhouse.ClientID + @"');
                    if(ddlgrade) ddlgrade.disabled = true;
                    if(ddlclass) ddlclass.disabled = true;
                    if(ddlcid) ddlcid.disabled = true;
                    if(ddlhouse) ddlhouse.disabled = true;
                }, 100);";
                ClientScript.RegisterStartupScript(this.GetType(), "DisableControls", disableScriptForRefresh, true);
                //if (Session[Hid + "StartTime"] != null)
                //{         注释掉是因为某些服务器时间转换出错
                //    DateTime oldtime = DateTime.Parse(Session[Hid + "StartTime"].ToString()); 
                //    DateTime nowtime = DateTime.Now;
                //    Labelfresh.Text = "上课时间已经过去：" + LearnSite.Common.Computer.DatagoneMinute(oldtime, nowtime) + "分钟";
                //}
            }
        }
    }

    protected void CheckBoxRgauge_CheckedChanged(object sender, EventArgs e)
    {
        LearnSite.BLL.Room rbll = new LearnSite.BLL.Room();
        bool isgauge = CheckBoxRgauge.Checked;
        int Rgrade = Int32.Parse(DDLgrade.SelectedValue);
        int Rclass = Int32.Parse(DDLclass.SelectedValue);
        rbll.UpdateMyRgauge(Rgrade, Rclass, isgauge);//选择班级上课时，默认将互评自动设置为关，方便适当使用
    }
    protected void CheckBoxRlevel_CheckedChanged(object sender, EventArgs e)
    {
        LearnSite.BLL.Room rbll = new LearnSite.BLL.Room();
        bool islevel = CheckBoxRlevel.Checked;
        int Rgrade = Int32.Parse(DDLgrade.SelectedValue);
        int Rclass = Int32.Parse(DDLclass.SelectedValue);
        rbll.UpdateMyRlevel(Rgrade, Rclass, islevel);
    }
    protected void CheckBoxPwd_CheckedChanged(object sender, EventArgs e)
    {
        LearnSite.BLL.Room rbll = new LearnSite.BLL.Room();
        int Rgrade = Int32.Parse(DDLgrade.SelectedValue);
        int Rclass = Int32.Parse(DDLclass.SelectedValue);
        bool ispwdsee = CheckBoxPwd.Checked;
        rbll.UpdateRpwdsee(Rgrade, Rclass, ispwdsee);
    }
    protected void DDLCid_SelectedIndexChanged(object sender, EventArgs e)
    {
        string Rgrade = DDLgrade.SelectedValue;
        string Rclass = DDLclass.SelectedValue;
        string Rcid = DDLCid.SelectedValue;
        if (Rcid != "")
        {
            HLworkshow.NavigateUrl = "~/teacher/workshow.aspx?wgrade=" + Rgrade + "&wclass=" + Rclass + "&wcid=" + Rcid;
            HLtotal.NavigateUrl = "~/teacher/coursetotal.aspx?wgrade=" + Rgrade + "&wclass=" + Rclass + "&wcid=" + Rcid;
            HLgauge.NavigateUrl = "~/teacher/gaugesum.aspx?wgrade=" + Rgrade + "&wclass=" + Rclass + "&wcid=" + Rcid;
            HLrate.NavigateUrl = "~/teacher/learnrate.aspx?wgrade=" + Rgrade + "&wclass=" + Rclass + "&wcid=" + Rcid;
            HLStuAsk.NavigateUrl = "~/teacher/answer.aspx?wgrade=" + Rgrade + "&wclass=" + Rclass + "&wcid=" + Rcid;
            showWorkActivity();//换学案后重新绑定活动筛选下拉，重置为"全部活动"
            ShowSigin();
            showMenu();

            // 快速模式已勾选时，换学案需同步更新 Rcid，
            // 否则快速模式虽已开启，学生登录后仍会进入上一个旧学案
            if (CheckBoxOpen.Checked)
            {
                int cidValue;
                if (int.TryParse(Rcid, out cidValue) && cidValue > 0)
                {
                    LearnSite.BLL.Courses cbll = new LearnSite.BLL.Courses();
                    if (cbll.Exists(cidValue))
                    {
                        LearnSite.BLL.Room rm = new LearnSite.BLL.Room();
                        rm.UpdateRcid(Int32.Parse(Rgrade), Int32.Parse(Rclass), cidValue);
                    }
                }
            }
        }
    }
    protected void DDLhouse_SelectedIndexChanged(object sender, EventArgs e)
    {
        ShowSigin();
        string pcroom = DDLhouse.SelectedValue;
        if (Request.Cookies[LearnSite.Common.CookieHelp.teaCookieNname] != null && pcroom != "")
        {
            string Hid =  tcook.Hid.ToString();
            LearnSite.BLL.Teacher tbll = new LearnSite.BLL.Teacher();
            tbll.updateHroom(Int32.Parse(Hid), pcroom);//记录上课的电脑室名称
        }
    }
    protected void CheckBoxShare_CheckedChanged(object sender, EventArgs e)
    {
        LearnSite.BLL.Room rbll = new LearnSite.BLL.Room();
        int Rgrade = Int32.Parse(DDLgrade.SelectedValue);
        int Rclass = Int32.Parse(DDLclass.SelectedValue);
        bool isshare = CheckBoxShare.Checked;
        rbll.UpdateRshare(Rgrade, Rclass, isshare);
        if (!isshare)
        {
            if (CheckBoxGroupShare.Checked)
            {
                CheckBoxGroupShare.Checked = false;
                rbll.UpdateRgroupshare(Rgrade, Rclass, isshare);//网盘总开关，同步一下小组网盘
            }
        }
    }
    protected void CheckBoxGroupShare_CheckedChanged(object sender, EventArgs e)
    {
        bool isshare = CheckBoxShare.Checked;
        if (isshare)
        {
            bool isgroupshare = CheckBoxGroupShare.Checked;
            LearnSite.BLL.Room rbll = new LearnSite.BLL.Room();
            int Rgrade = Int32.Parse(DDLgrade.SelectedValue);
            int Rclass = Int32.Parse(DDLclass.SelectedValue);
            rbll.UpdateRgroupshare(Rgrade, Rclass, isgroupshare);
        }
        else
        {
            CheckBoxGroupShare.Checked = false;
            LearnSite.Common.WordProcess.Alert("请先选中前面的网盘开关，启用网盘系统！", this.Page);
        }
    }
    protected void CheckBoxScratch_CheckedChanged(object sender, EventArgs e)
    {
        LearnSite.BLL.Room rbll = new LearnSite.BLL.Room();
        bool isScratch = CheckBoxScratch.Checked;
        int Rgrade = Int32.Parse(DDLgrade.SelectedValue);
        int Rclass = Int32.Parse(DDLclass.SelectedValue);
        rbll.UpdateMyRscratch(Rgrade, Rclass, isScratch);//可以在上课页面控制编程开始或暂停，不用进入模拟学生
    }
    protected void CheckBoxLogin_CheckedChanged(object sender, EventArgs e)
    {
        LearnSite.BLL.Room rbll = new LearnSite.BLL.Room();
        bool isLogin = CheckBoxLogin.Checked;
        int Rgrade = Int32.Parse(DDLgrade.SelectedValue);
        int Rclass = Int32.Parse(DDLclass.SelectedValue);
        rbll.UpdateMyRlogin(Rgrade, Rclass, isLogin);//可以在上课页面控制编程开始或暂停，不用进入模拟学生

    }

    protected void CBgrade_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox chk = sender as CheckBox;
        //取得当前被选中项的索引  
        int index = (chk.NamingContainer as DataListItem).ItemIndex;
        //取得当前选中项中的学号
        Label lbqnum = this.DLonline.Items[index].FindControl("Labelqnum") as Label;
        string myqnum = lbqnum.Text;
        
        //确保当前选中学案
        if (!string.IsNullOrEmpty(DDLCid.SelectedValue))
        {
            int Wcid = Int32.Parse(DDLCid.SelectedValue);
            
            //更新Works表的Wcheck字段
            LearnSite.BLL.Works wbll = new LearnSite.BLL.Works();
            //获取作品Wid（最新的作品）
            string getWidSql = "SELECT TOP 1 Wid FROM Works WHERE Wnum = '" + myqnum + "' AND Wcid = " + Wcid + " ORDER BY Wid DESC";
            string WidStr = LearnSite.DBUtility.DbHelperSQL.FindString(getWidSql);
            if (!string.IsNullOrEmpty(WidStr))
            {
                int Wid = Int32.Parse(WidStr);
                wbll.CancleScoreWork(Wid, chk.Checked);
            }
            System.Threading.Thread.Sleep(200);
            ShowSigin();
        }
    }
    



    private void showMenu()
    {
        string cid = DDLCid.SelectedValue;
        if (!String.IsNullOrEmpty(cid))
        {
            LearnSite.BLL.ListMenu lbll = new LearnSite.BLL.ListMenu();
            // 只列出已发布(Lshow=1)的栏目：未发布的栏目在 courseshow.aspx 里控制，不在上课页出现
            System.Data.DataTable dt = lbll.GetShowedMenu(Int32.Parse(cid)).Tables[0];
            dt.Columns.Add("Limgurl");
            // 迁移 1.9.3.9 尚未执行时给出兜底列，避免页面报错（此时全部按"已显示"处理）
            if (!dt.Columns.Contains("Lhide"))
            {
                dt.Columns.Add("Lhide", typeof(bool));
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    dt.Rows[i]["Lhide"] = false;
                }
            }
            int dcount = dt.Rows.Count;
            // 当前本班正在推送的栏目（教师点击"推送"后学生端统一跳转）；迁移未执行时按未推送处理
            dt.Columns.Add("Lpushed", typeof(bool));
            int pushedLid = 0;
            if (DbHelperSQL.ColumnExists("Room", "Rlid"))
            {
                try
                {
                    LearnSite.BLL.Room rbll = new LearnSite.BLL.Room();
                    System.Data.DataSet dsPush = rbll.GetRlidState(Int32.Parse(DDLgrade.SelectedValue), Int32.Parse(DDLclass.SelectedValue));
                    if (dsPush != null && dsPush.Tables[0].Rows.Count > 0 && dsPush.Tables[0].Rows[0]["Rlid"].ToString() != "")
                    {
                        Int32.TryParse(dsPush.Tables[0].Rows[0]["Rlid"].ToString(), out pushedLid);
                    }
                }
                catch { pushedLid = 0; }
            }
            if (dcount > 0)
            {
                for (int i = 0; i < dcount; i++)
                {
                    string Ltype = dt.Rows[i]["Ltype"].ToString();
                    string imgurl = "";
                    switch (Ltype)
                    {
                        case "1"://活动
                            imgurl = "~/images/mission.png";
                            break;
                        case "2"://调查
                            imgurl = "~/images/survey.png";
                            break;
                        case "3"://讨论
                            imgurl = "~/images/topic.png";
                            break;
                        case "4"://表单
                            imgurl = "~/images/inquiry.png";
                            break;
                        case "5"://编程
                            imgurl = "~/images/program.png";
                            break;
                        case "6"://描述
                            imgurl = "~/images/description.png";
                            break;
                        case "8"://编程
                            imgurl = "~/images/python.png";
                            break;
                        case "9"://交互式python测评
                            imgurl = "~/images/console.png";
                            break;
                        case "10"://流程图
                            imgurl = "~/images/mxgraph.png";
                            break;
                        case "42"://新流程图
                            imgurl = "~/images/mxgraph.png";
                            break;
                        case "43"://硬件模拟
                            imgurl = "~/images/program.png";
                            break;
                        case "11"://像素画
                            imgurl = "~/images/pixel.png";
                            break;
                        case "99"://打字活动
                            imgurl = "~/images/typing.png";
                            break;
                        case "12"://单网页
                            imgurl = "~/images/html.png";
                            break;
                        case "13"://拼图
                            imgurl = "~/images/pythonblock.png";
                            break;
                        case "14"://积木
                            imgurl = "~/images/blockpy.png";
                            break;
                        case "15"://导图
                            imgurl = "~/images/kitymind.png";
                            break;
                        case "16"://表格处理
                            imgurl = "~/images/sheet.png";
                            break;
                        case "17"://二维码
                            imgurl = "~/images/qrcode.png";
                            break;
                        case "18"://在线文档
                            imgurl = "~/images/word.png";
                            break;
                        case "19"://在线演示文稿
                            imgurl = "~/images/pptist.png";
                            break;
                        case "20"://在线海报设计
                            imgurl = "~/images/poster.png";
                            break;
                        case "21"://风格迁移
                            imgurl = "~/images/style.png";
                            break;
                        case "22"://图像分类
                            imgurl = "~/images/mlimg.png";
                            break;
                        case "23"://人脸识别
                            imgurl = "~/images/face.png";
                            break;
                        case "24"://物联网
                            imgurl = "~/images/mqtt.png";
                            break;
                        case "25"://手绘画布
                            imgurl = "~/images/excalidraw.png";
                            break;
                        case "26"://推箱子地图
                            imgurl = "~/images/sokoban.png";
                            break;
                        case "27"://人工智能对话
                            imgurl = "~/images/ai.png";
                            break;
                        case "28"://人工智能对话
                            imgurl = "~/images/speek.png";
                            break;
                        case "29"://文字识别
                            imgurl = "~/images/ocr.png";
                            break;
                        case "30"://声音分析
                            imgurl = "~/images/sound.png";
                            break;
                        case "31"://井字棋
                            imgurl = "~/images/tic-tac-toe.png";
                            break;
                        case "32"://手写数字识别
                            imgurl = "~/images/handnum.png";
                            break;
                        case "33"://Markdown写作
                            imgurl = "~/images/markdown.png";
                            break;
                        case "34"://iframe嵌入网页
                            imgurl = "~/images/iframe.png";
                            break;
                        case "35"://文生图
                            imgurl = "~/images/text-to-image.png";
                            break;
                        case "36"://素材库
                            imgurl = "~/images/web.png";
                            break;
                        case "37"://网站设计
                            imgurl = "~/images/website.png";
                            break;

                        default://默认
                            imgurl = "~/images/lesson.png";
                            break;
                    }
                    // 已隐藏的栏目换成锁图标，教师点击后能立刻看出状态变化（与学生端一致）
                    if (dt.Rows[i]["Lhide"] != null && dt.Rows[i]["Lhide"].ToString() != ""
                        && (dt.Rows[i]["Lhide"].ToString() == "True" || dt.Rows[i]["Lhide"].ToString() == "1"))
                    {
                        imgurl = "~/images/locker.png";
                    }
                    dt.Rows[i]["Limgurl"] = imgurl;
                    dt.Rows[i]["Lpushed"] = (pushedLid != 0 && dt.Rows[i]["Lid"].ToString() == pushedLid.ToString());
                }
            }
            DataListMenu.DataSource = dt;
            DataListMenu.DataBind();
            DataListMenu.Visible = true;
        }
        else
        {
            DataListMenu.Visible = false;
        }
    }

    protected void DataListMenu_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        CheckBox cb = new CheckBox();
        cb = (CheckBox)e.Item.FindControl("CheckBoxHide");
        ImageButton imgbtn = new ImageButton();
        imgbtn = (ImageButton)e.Item.FindControl("imgBtn");
        Label lt = new Label();
            lt = (Label)e.Item.FindControl("lableTitle");
            // 推送按钮：已推送的栏目用绿色区分，方便教师一眼看出当前推送给学生的是哪一个
            LinkButton lnkPush = (LinkButton)e.Item.FindControl("lnkPush");
            if (lnkPush != null)
            {
                System.Data.DataRowView drv = e.Item.DataItem as System.Data.DataRowView;
                bool pushed = drv != null && drv["Lpushed"] != DBNull.Value && Convert.ToBoolean(drv["Lpushed"]);
                lnkPush.ForeColor = pushed ? Color.FromArgb(21, 128, 61) : Color.FromArgb(29, 78, 216);
            }
        // CheckBoxHide 绑定的是隐藏标记 Lhide：勾选=已隐藏（学生看得到名称但点不进去）
        if (cb.Checked)
        {
            imgbtn.ToolTip = "点击显示";
            lt.ToolTip = "已隐藏（学生看得到名称，但点不进去）";
            lt.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
        }
        else
        {
            imgbtn.ToolTip = "点击隐藏";
            lt.ToolTip = "已显示（学生可以进入）";
            lt.ForeColor = System.Drawing.Color.Black;
        }
    }
    protected void DataListMenu_ItemCommand(object source, DataListCommandEventArgs e)
    {
        int Lid = Int32.Parse(DataListMenu.DataKeys[e.Item.ItemIndex].ToString());
        if (e.CommandName == "H")
        {
            // 切换隐藏/显示：只影响学生能否进入，不改变发布状态
            // 旧库尚未执行迁移 1.9.3.9 时自动补齐 Lhide 列，否则下面会静默失败、表现为"点击没反应"
            if (!DbHelperSQL.ColumnExists("ListMenu", "Lhide"))
            {
                UpdateGrade.UpdateTable1939();
            }
            LearnSite.BLL.ListMenu lbll = new LearnSite.BLL.ListMenu();
            lbll.UpdateLhide(Lid);
            System.Threading.Thread.Sleep(200);
            showMenu();
        }
        else if (e.CommandName == "P")
        {
            // 教师推送栏目给本班学生：写入 Room.Rlid 并刷新推送时间，学生端轮询后统一跳转到该栏目
            // 旧库尚未执行迁移 1.9.4.1 时自动补齐列，否则下面会静默失败
            if (!DbHelperSQL.ColumnExists("Room", "Rlid"))
            {
                UpdateGrade.UpdateTable1941();
            }
            int Rgrade = Int32.Parse(DDLgrade.SelectedValue);
            int Rclass = Int32.Parse(DDLclass.SelectedValue);
            LearnSite.BLL.Room rbll = new LearnSite.BLL.Room();
            rbll.UpdateRlid(Rgrade, Rclass, Lid);
            System.Threading.Thread.Sleep(200);
            showMenu();
        }
    }
    protected void CheckBoxPass_CheckedChanged(object sender, EventArgs e)
    {
        int Rgrade = Int32.Parse(DDLgrade.SelectedValue);
        int Rclass = Int32.Parse(DDLclass.SelectedValue);
        LearnSite.BLL.Room rm = new LearnSite.BLL.Room();
        bool rpass = CheckBoxPass.Checked;
        rm.UpdateRpass(Rgrade, Rclass, rpass);
    }
    /// <summary>
    /// 展开/收起「学生提问」面板
    /// </summary>
    protected void BtnStuAsk_Click(object sender, EventArgs e)
    {
        PanelStuAsk.Visible = !PanelStuAsk.Visible;
        LabelStuAskMsg.Text = "";
        if (PanelStuAsk.Visible)
        {
            BindStuAsk();
        }
    }

    /// <summary>
    /// 手动刷新「学生提问」列表（不参与页面 120 秒自动刷新，避免打断老师正在输入的回复）
    /// </summary>
    protected void LnkStuAskRefresh_Click(object sender, EventArgs e)
    {
        LabelStuAskMsg.Text = "";
        BindStuAsk();
    }

    /// <summary>
    /// 绑定当前学案 + 当前班级的学生提问（未回复优先）
    /// </summary>
    private void BindStuAsk()
    {
        int cid = 0, grade = 0, cls = 0;
        int.TryParse(DDLCid.SelectedValue, out cid);
        int.TryParse(DDLgrade.SelectedValue, out grade);
        int.TryParse(DDLclass.SelectedValue, out cls);

        if (cid <= 0 || grade <= 0 || cls <= 0)
        {
            RptStuAsk.DataSource = null;
            RptStuAsk.DataBind();
            LabelStuAskCount.Text = "共 0 条，待回复 0 条";
            LabelStuAskEmpty.Visible = true;
            return;
        }

        LearnSite.BLL.StuAsk bll = new LearnSite.BLL.StuAsk();
        DataSet ds = bll.GetListByClass(cid, grade, cls);
        RptStuAsk.DataSource = ds;
        RptStuAsk.DataBind();

        int total = (ds != null && ds.Tables.Count > 0) ? ds.Tables[0].Rows.Count : 0;
        int pending = bll.CountUnanswered(cid, grade, cls);
        LabelStuAskCount.Text = "共 " + total + " 条，待回复 " + pending + " 条";
        LabelStuAskEmpty.Visible = total == 0;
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
            LabelStuAskMsg.Text = "回复内容不能为空。";
            return;
        }

        new LearnSite.BLL.StuAsk().Reply(sqid, tcook.Hid, tcook.Hname, reply);
        BindStuAsk();
        LabelStuAskMsg.Text = "回复已保存。";
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        if (Request.Cookies[LearnSite.Common.CookieHelp.teaCookieNname] != null)
        {
            string Hid = tcook.Hid.ToString();
            int Rhid = Int32.Parse(Hid);//教师编号
            int Rgrade = Int32.Parse(DDLgrade.SelectedValue);
            int Rclass = Int32.Parse(DDLclass.SelectedValue);
            string script = @"
            setTimeout(function() {
                var msg = '教师：' + '" + HttpUtility.UrlDecode(tcook.Hname) + @"' + String.fromCharCode(10) +
                          '班级：' + '" + DDLgrade.SelectedValue + @"年级' + '" + DDLclass.SelectedValue + @"班' + String.fromCharCode(10) + 
                          '课程：' + '" + CidTitle() + @"' + String.fromCharCode(10) + 
                          '节次：' + '" + GetCurrentTimeSlot(Rgrade) + @"节' + String.fromCharCode(10) + String.fromCharCode(10) + 
                          '确认要登记本次上课信息吗？';
                if(confirm(msg)) {
                    document.getElementById('" + Button1.ClientID + @"').click();
                }
            }, 1000);";
            string Ssession = GetCurrentTimeSlot(Rgrade);  // 自动获取当前节次（按班级年级对应的学段作息）
            // string Ssnotes = Textbeizhu.Text.Trim();  // 备注功能已移除
            string Sstname = HttpUtility.UrlDecode(tcook.Hname); // 获取当前登录教师姓名
            LearnSite.BLL.Room rm = new LearnSite.BLL.Room();
            string cid = DDLCid.SelectedValue;
            int Sstid = Int32.Parse(Hid);
            int Ssgrade = Int32.Parse(DDLgrade.SelectedValue);
            int Ssclass = Int32.Parse(DDLclass.SelectedValue);
            //string Ssctitle = DDLCid.SelectedValue;
            //根据Cid获取课程标题
            LearnSite.Model.Courses model = new LearnSite.Model.Courses();
            LearnSite.BLL.Courses cs = new LearnSite.BLL.Courses();
            model = cs.GetModel(Int32.Parse(cid));
            string Ssctitle = model.Ctitle;
            //DDLCid.DataValueField = "Cid";
            //DDLCid.DataBind();
            //获取当前时间，转换成年、月、日、星期
            DateTime dt = DateTime.Now; //获取当前系统日期和时间，并将其存储在dt变量中
            int Ssyear = dt.Year;//Qyear 被赋值为 dt 的年份部分。
            int Ssmonth = dt.Month;//Qmonth 被赋值为 dt 的月份部分。
            int Ssday = dt.Day;//Qday 被赋值为 dt 的日期部分。
            DateTime Ssdate = DateTime.Now;
            string dayOfWeek = GetChineseDayOfWeek(dt.DayOfWeek);//把当前时间转换成星期
            string Ssweek = dayOfWeek;//把当前时间转换成星期
            //string Qweek = Qdate.DayOfWeek.ToString();
            //int NewSid = stubll.AddStudent(student);//
            LearnSite.BLL.Skdj gbll = new LearnSite.BLL.Skdj();
            gbll.addskdj(Sstid, Ssdate, Ssgrade, Ssclass, Ssctitle, Ssyear, Ssmonth, Ssday, Ssweek, Ssession, "正常", Sstname);//教师上课内容登记
            if (!string.IsNullOrEmpty(cid))
                rm.UpdateRcid(Rgrade, Rclass, Int32.Parse(cid));
        }
    }

//以下新增为自动判断上课节次 罗启斌
    private string GetCurrentTimeSlot()
    {
        // 使用统一的节次判断方法
        return LearnSite.Common.TimeSlotHelper.GetCurrentTimeSlot();
    }

    private string GetCurrentTimeSlot(int grade)
    {
        // 按班级年级选择对应学段的作息表
        return LearnSite.Common.TimeSlotHelper.GetCurrentTimeSlot(grade);
    }

    private bool IsRecordExists(int grade, int classNum, string cid, string slot)
    {
        if (string.IsNullOrEmpty(cid) || string.IsNullOrEmpty(slot))
            return false;

        try
        {
            DateTime today = DateTime.Today;
            string sql = @"SELECT COUNT(*) FROM Skdj 
                        WHERE Ssgrade=@Grade AND Ssclass=@Class 
                        AND Ssctitle=@Ctitle 
                        AND Ssession=@Session
                        AND CONVERT(date,Ssdate)=@Today";
            object result = LearnSite.DBUtility.DbHelperSQL.GetSingle(sql,
                new System.Data.SqlClient.SqlParameter("@Grade", grade),
                new System.Data.SqlClient.SqlParameter("@Class", classNum),
                new System.Data.SqlClient.SqlParameter("@Ctitle", GetCourseTitle(cid)),
                new System.Data.SqlClient.SqlParameter("@Session", slot),
                new System.Data.SqlClient.SqlParameter("@Today", today));

            return Convert.ToInt32(result) > 0;
        }
        catch (Exception ex)
        {
            // 记录错误日志
            // LearnSite.Common.LogHelper.WriteLog("检查重复记录出错：" + ex.Message);
            return false;
        }
    }

    private string GetCourseTitle(string cid)
    {
        LearnSite.Model.Courses model = new LearnSite.Model.Courses();
        LearnSite.BLL.Courses cs = new LearnSite.BLL.Courses();
        model = cs.GetModel(Int32.Parse(cid));
        return model.Ctitle;
    }
//新增自动判断上课时间结束 罗启斌

    /// <summary>
    /// 尝试根据课程表智能选择班级
    /// </summary>
    /// <returns>是否成功智能选择</returns>
    private bool TrySmartSelection()
    {
        try
        {
            // ① 已经在上的课优先。
            //    Room.Rset=1 是系统里「确实正在教室上课」的唯一权威标记（上/下课按钮就是改它），
            //    比按 kechengbiao 推时间可靠得多 —— 调课、连堂、提前进班都覆盖不到。
            //    不看它的话，上课中途打开本页会被推去「课表上此刻该上的班」，
            //    跟实际正在上的班对不上，老师还得手动切回来。
            //    用户原话：「gaugesum.aspx打开的时候如果是上课中，那就直接显示上课的班级 不需要手动切换。
            //              start.aspx页面这bug也一并修改了。」
            int rgrade, rclass;
            if (TryTeachingClass(out rgrade, out rclass))
            {
                SetGradeAndClass(rgrade.ToString(), rclass.ToString(), "上课中");
                lblScheduleInfo.Text = string.Format("正在上课：{0}年级{1}班", rgrade, rclass);
                return true;
            }

            DateTime now = DateTime.Now;
            TimeSpan currentTime = now.TimeOfDay;
            int dayOfWeek = GetDayOfWeekNumber(now.DayOfWeek);

            // 只在周一到周五（1-5）进行智能选择
            if (dayOfWeek >= 1 && dayOfWeek <= 5)
            {
                LearnSite.BLL.Courses courseBll = new LearnSite.BLL.Courses();
                int teacherId = tcook.Hid;

                // 首先查找当前时间段的课程
                DataTable currentSchedule = courseBll.GetCurrentSchedule(teacherId, currentTime, dayOfWeek);

                if (currentSchedule.Rows.Count > 0)
                {
                    // 找到当前时间段的课程
                    DataRow row = currentSchedule.Rows[0];
                    string grade = row["Grade"].ToString();
                    string classNum = row["Class"].ToString();

                    SetGradeAndClass(grade, classNum, "当前课程");
                    lblScheduleInfo.Text = string.Format("当前时间 {0:HH:mm} 正在上课：{1}年级{2}班", now, grade, classNum);
                    return true;
                }
                else
                {
                    // 查找下一节课
                    DataTable nextSchedule = courseBll.GetNextSchedule(teacherId, currentTime, dayOfWeek);

                    if (nextSchedule.Rows.Count > 0)
                    {
                        DataRow row = nextSchedule.Rows[0];
                        string grade = row["Grade"].ToString();
                        string classNum = row["Class"].ToString();
                        TimeSpan startTime = (TimeSpan)row["StartTime"];

                        SetGradeAndClass(grade, classNum, "下节课程");
                        lblScheduleInfo.Text = string.Format("下节课 {0:hh\\:mm} 开始：{1}年级{2}班", startTime, grade, classNum);
                        return true;
                    }
                    else
                    {
                        lblScheduleInfo.Text = "今天没有更多课程安排";
                        return false;
                    }
                }
            }
            else
            {
                // 周末显示选择框，提示用户选择按哪一天的课表
                string chineseDay = GetChineseDayOfWeek(now.DayOfWeek);
                lblScheduleInfo.Text = string.Format("今天是{0}，请选择按哪一天的课表上课", chineseDay);

                // 使用JavaScript显示周末选择框
                ClientScript.RegisterStartupScript(this.GetType(), "ShowWeekendSelector",
                    @"<script type='text/javascript'>document.getElementById('weekendSelector').style.display = 'block';</script>", false);

                return false;
            }
        }
        catch (Exception ex)
        {
            lblScheduleInfo.Text = "智能选择失败：" + ex.Message;
            return false;
        }
    }

    /// <summary>
    /// 周末选择确定按钮点击事件
    /// </summary>
    protected void BtnWeekendSelect_Click(object sender, EventArgs e)
    {
        try
        {
            int selectedDay = Int32.Parse(DDLWeekendDay.SelectedValue);
            DateTime now = DateTime.Now;
            TimeSpan currentTime = now.TimeOfDay;
            LearnSite.BLL.Courses courseBll = new LearnSite.BLL.Courses();
            int teacherId = tcook.Hid;

            // 首先查询所选日是否有课程安排（不考虑时间）
            string dayColumn = "Day" + selectedDay;
            string checkSql = string.Format(@"
                SELECT COUNT(*) FROM kechengbiao
                WHERE TeacherId = @TeacherId
                  AND Year = @Year
                  AND Term = @Term
                  AND {0} != ''", dayColumn);

            System.Data.SqlClient.SqlParameter[] checkParams = new System.Data.SqlClient.SqlParameter[]
            {
                new System.Data.SqlClient.SqlParameter("@TeacherId", System.Data.SqlDbType.Int),
                new System.Data.SqlClient.SqlParameter("@Year", System.Data.SqlDbType.Int),
                new System.Data.SqlClient.SqlParameter("@Term", System.Data.SqlDbType.Int)
            };
            checkParams[0].Value = teacherId;
            checkParams[1].Value = now.Year;
            checkParams[2].Value = LearnSite.Common.XmlHelp.GetIntTerm();

            object countResult = LearnSite.DBUtility.DbHelperSQL.GetSingle(checkSql, checkParams);
            int courseCount = countResult != null ? Convert.ToInt32(countResult) : 0;

            if (courseCount == 0)
            {
                // 所选日没有课程安排，显示所有有课程的日期
                string allDaysSql = @"
                    SELECT DISTINCT
                        CASE
                            WHEN Day1 != '' THEN 1
                            WHEN Day2 != '' THEN 2
                            WHEN Day3 != '' THEN 3
                            WHEN Day4 != '' THEN 4
                            WHEN Day5 != '' THEN 5
                        END as DayNum
                    FROM kechengbiao
                    WHERE TeacherId = @TeacherId
                      AND Year = @Year
                      AND Term = @Term";

                DataTable daysTable = LearnSite.DBUtility.DbHelperSQL.Query(allDaysSql, checkParams).Tables[0];

                string dayNames = "";
                foreach (DataRow row in daysTable.Rows)
                {
                    int dayNum = Convert.ToInt32(row["DayNum"]);
                    if (!string.IsNullOrEmpty(dayNames)) dayNames += "、";
                    dayNames += GetChineseDayName(dayNum);
                }

                if (string.IsNullOrEmpty(dayNames))
                {
                    lblScheduleInfo.Text = "您还没有设置任何课程安排";
                }
                else
                {
                    lblScheduleInfo.Text = string.Format("您在{0}没有课程，有课程的日期是：{1}",
                        GetChineseDayName(selectedDay), dayNames);
                }
                return;
            }

            // 查找当前时间段的课程
            DataTable currentSchedule = courseBll.GetCurrentSchedule(teacherId, currentTime, selectedDay);

            if (currentSchedule.Rows.Count > 0)
            {
                // 找到当前时间段的课程
                DataRow row = currentSchedule.Rows[0];
                string grade = row["Grade"].ToString();
                string classNum = row["Class"].ToString();

                SetGradeAndClass(grade, classNum, "周末课程");
                string dayName = GetChineseDayName(selectedDay);
                lblScheduleInfo.Text = string.Format("按{0}课表，当前时间 {1:HH:mm} 正在上课：{2}年级{3}班", dayName, now, grade, classNum);

                // 隐藏周末选择框
                ClientScript.RegisterStartupScript(this.GetType(), "HideWeekendSelector",
                    @"<script type='text/javascript'>document.getElementById('weekendSelector').style.display = 'none';</script>", false);
            }
            else
            {
                // 查找所有该日的课程（不考虑时间）
                string allCoursesSql = string.Format(@"
                    SELECT TOP 1 k.*,
                           PARSENAME(REPLACE({0}, '.', '.'), 2) as Grade,
                           PARSENAME(REPLACE({0}, '.', '.'), 1) as Class,
                           k.StartTime
                    FROM kechengbiao k
                    WHERE k.TeacherId = @TeacherId
                      AND k.Year = @Year
                      AND k.Term = @Term
                      AND {0} != ''
                    ORDER BY k.StartTime", dayColumn);

                System.Data.SqlClient.SqlParameter[] courseParams = new System.Data.SqlClient.SqlParameter[]
                {
                    new System.Data.SqlClient.SqlParameter("@TeacherId", System.Data.SqlDbType.Int),
                    new System.Data.SqlClient.SqlParameter("@Year", System.Data.SqlDbType.Int),
                    new System.Data.SqlClient.SqlParameter("@Term", System.Data.SqlDbType.Int)
                };
                courseParams[0].Value = teacherId;
                courseParams[1].Value = now.Year;
                courseParams[2].Value = LearnSite.Common.XmlHelp.GetIntTerm();

                DataTable allCourses = LearnSite.DBUtility.DbHelperSQL.Query(allCoursesSql, courseParams).Tables[0];

                if (allCourses.Rows.Count > 0)
                {
                    DataRow row = allCourses.Rows[0];
                    string grade = row["Grade"].ToString();
                    string classNum = row["Class"].ToString();
                    TimeSpan startTime = (TimeSpan)row["StartTime"];

                    SetGradeAndClass(grade, classNum, "周末课程");
                    string dayName = GetChineseDayName(selectedDay);

                    if (currentTime < startTime)
                    {
                        lblScheduleInfo.Text = string.Format("按{0}课表，还未到上课时间。第一节课 {1:hh\\:mm} 开始：{2}年级{3}班", dayName, startTime, grade, classNum);
                    }
                    else
                    {
                        // 找最后一节课
                        DataTable lastCourse = LearnSite.DBUtility.DbHelperSQL.Query(
                            allCoursesSql.Replace("TOP 1", "TOP 1"), courseParams).Tables[0];
                        if (lastCourse.Rows.Count > 0)
                        {
                            lblScheduleInfo.Text = string.Format("按{0}课表，当前时间 {1:HH:mm} 已过所有上课时间。已为您选择：{2}年级{3}班", dayName, now, grade, classNum);
                        }
                    }

                    // 隐藏周末选择框
                    ClientScript.RegisterStartupScript(this.GetType(), "HideWeekendSelector",
                        @"<script type='text/javascript'>document.getElementById('weekendSelector').style.display = 'none';</script>", false);
                }
                else
                {
                    lblScheduleInfo.Text = "所选日没有课程安排";
                }
            }
        }
        catch (Exception ex)
        {
            lblScheduleInfo.Text = "周末选择失败：" + ex.Message;
        }
    }

    /// <summary>
    /// 获取星期几的中文名称（数字转中文）
    /// </summary>
    private string GetChineseDayName(int dayOfWeek)
    {
        switch (dayOfWeek)
        {
            case 1: return "星期一";
            case 2: return "星期二";
            case 3: return "星期三";
            case 4: return "星期四";
            case 5: return "星期五";
            default: return "";
        }
    }

    /// <summary>
    /// 该教师当前是否有班级正在上课（Room.Rset=1），命中就带回年级与班级。
    /// 一位老师同一时刻只会有一个 Rset=1（Dal.Room 的 SetClass 会先 UPDATE ... Rset=0）。
    /// </summary>
    private bool TryTeachingClass(out int grade, out int classNum)
    {
        grade = 0;
        classNum = 0;
        try
        {
            System.Data.DataTable dt = new LearnSite.BLL.Room().GetCurrentTeachingClass(tcook.Hid);
            if (dt == null || dt.Rows.Count == 0) { return false; }
            grade = Convert.ToInt32(dt.Rows[0]["Rgrade"]);
            classNum = Convert.ToInt32(dt.Rows[0]["Rclass"]);

            // v62 / T2：把"本班正在上的学案"一并带出来，供 showCid() 精确选中
            if (dt.Columns.Contains("Rcid") && dt.Rows[0]["Rcid"] != DBNull.Value)
            {
                string rc = dt.Rows[0]["Rcid"].ToString();
                if (rc != "")
                {
                    _teachingRcid = Convert.ToInt32(rc);
                }
            }

            // v62 / T1：上课超时自动释放（Room.Rset 只有点「下课」才清，跨天会一直挂着）
            if (IsTeachingExpired())
            {
                ReleaseTeaching();
                grade = 0;
                classNum = 0;
                return false;
            }

            return grade > 0 && classNum > 0;
        }
        catch
        {
            return false;   // 查不到（老库缺 Rset 等）就当没在上课，走原逻辑
        }
    }

    /// <summary>
    /// v62 / T1：当前"正在上课"是否已超时。
    /// 时间源优先取本会话点课时间（覆盖「取消登记」不写 Skdj 的情况），
    /// 其次取该教师最近一次上课登记 MAX(Skdj.Ssdate)（含昨天的，跨天残留就靠它判掉）。
    /// 阈值 = website.xml 的 TeachingAutoReleaseMinutes；0 或缺失 ⇒ 不释放（维持旧行为）。
    /// </summary>
    private bool IsTeachingExpired()
    {
        int minutes = LearnSite.Common.XmlHelp.GetTeachingAutoReleaseMinutes();
        if (minutes <= 0) { return false; }

        object since = Session[tcook.Hid + "teachingSince"];
        if (since != null)
        {
            DateTime st;
            if (DateTime.TryParse(since.ToString(), out st))
            {
                return (DateTime.Now - st).TotalMinutes > minutes;
            }
        }

        DateTime last;
        if (new LearnSite.BLL.Skdj().GetLastDate(tcook.Hid, out last))
        {
            return (DateTime.Now - last).TotalMinutes > minutes;
        }
        return false;   // 从没登记过 → 不动它
    }

    /// <summary>v62 / T1：释放上课状态（等价于点「下课」）</summary>
    private void ReleaseTeaching()
    {
        new LearnSite.BLL.Room().UnlineClass(tcook.Hid);
        Session.Remove(tcook.Hid + "teaching");
        Session.Remove(tcook.Hid + "grade");
        Session.Remove(tcook.Hid + "class");
        Session.Remove(tcook.Hid + "StartTime");
        Session.Remove(tcook.Hid + "teachingSince");
        _teachingRcid = 0;
        _autoReleased = true;
    }

    /// <summary>
    /// 设置年级和班级下拉列表
    /// </summary>
    private void SetGradeAndClass(string grade, string classNum, string source)
    {
        try
        {
            LearnSite.BLL.Room room = new LearnSite.BLL.Room();
            string Hid = tcook.Hid.ToString();

            // 填充年级下拉列表
            DDLgrade.DataSource = room.GetGrade(Int32.Parse(Hid));
            DDLgrade.DataTextField = "Rgrade";
            DDLgrade.DataValueField = "Rgrade";
            DDLgrade.DataBind();

            // 设置选中的年级
            if (DDLgrade.Items.FindByValue(grade) != null)
            {
                DDLgrade.SelectedValue = grade;
                Session[Hid + "grade"] = grade;

                // 填充班级下拉列表
                int Rgrade = Int32.Parse(grade);
                LearnSite.BLL.Room rm = new LearnSite.BLL.Room();
                DDLclass.DataSource = rm.GetLimitClass(Rgrade);
                DDLclass.DataTextField = "Rclass";
                DDLclass.DataValueField = "Rclass";
                DDLclass.DataBind();

                // 处理班级格式转换：课程表返回"02"，但下拉列表可能是"2"
                string targetClass = classNum;
                bool matchFound = false;
                
                // 尝试直接匹配
                if (DDLclass.Items.FindByValue(classNum) != null)
                {
                    DDLclass.SelectedValue = classNum;
                    Session[Hid + "class"] = classNum;
                    targetClass = classNum;
                    matchFound = true;
                }
                else
                {
                    // 如果直接匹配失败，尝试去掉前导零
                    string classWithoutZero = classNum.TrimStart('0');
                    if (!string.IsNullOrEmpty(classWithoutZero) && DDLclass.Items.FindByValue(classWithoutZero) != null)
                    {
                        DDLclass.SelectedValue = classWithoutZero;
                        Session[Hid + "class"] = classWithoutZero;
                        targetClass = classWithoutZero;
                        matchFound = true;
                    }
                    else
                    {
                        // 如果还是匹配失败，尝试添加前导零
                        string classWithZero = classNum.PadLeft(2, '0');
                        if (DDLclass.Items.FindByValue(classWithZero) != null)
                        {
                            DDLclass.SelectedValue = classWithZero;
                            Session[Hid + "class"] = classWithZero;
                            targetClass = classWithZero;
                            matchFound = true;
                        }
                    }
                }
                
                // 更新课程列表
                showCid();
                
                // 更新显示信息
                if (matchFound)
                {
                    // 成功匹配，更新显示文本
                    lblScheduleInfo.Text = lblScheduleInfo.Text.Replace("：" + grade + "年级" + classNum + "班", 
                        "：" + grade + "年级" + targetClass + "班");
                }
                else
                {
                    // 匹配失败，添加调试信息
                    lblScheduleInfo.Text = lblScheduleInfo.Text + " (班级匹配失败: " + classNum + ")";
                }
            }
            else
            {
                lblScheduleInfo.Text = "年级匹配失败：" + grade;
            }
        }
        catch (Exception ex)
        {
            lblScheduleInfo.Text = "设置班级失败：" + ex.Message;
        }
    }

    /// <summary>
    /// 课前检查开关状态改变事件
    /// </summary>
    protected void CheckBoxPreClassCheck_CheckedChanged(object sender, EventArgs e)
    {
        // 更新website.xml中的课前检查开关状态
        bool isPreClassCheck = CheckBoxPreClassCheck.Checked;
        LearnSite.Common.XmlHelp.SetPreClassCheck(isPreClassCheck.ToString().ToLower());
    }

    /// <summary>
    /// 游戏开关状态改变事件
    /// </summary>
    protected void CheckBoxGames_CheckedChanged(object sender, EventArgs e)
    {
        // 更新website.xml中的游戏功能开关状态
        bool isGamesEnabled = CheckBoxGames.Checked;
        LearnSite.Common.XmlHelp.SetGames(isGamesEnabled.ToString().ToLower());
    }

    /// <summary>
    /// 学生提问开关状态改变事件
    /// </summary>
    protected void CheckBoxStuAsk_CheckedChanged(object sender, EventArgs e)
    {
        int Rgrade = Int32.Parse(DDLgrade.SelectedValue);
        int Rclass = Int32.Parse(DDLclass.SelectedValue);
        new LearnSite.BLL.Room().UpdateRstuask(Rgrade, Rclass, CheckBoxStuAsk.Checked);
    }

    /// <summary>
    /// 小组讨论开关状态改变事件
    /// </summary>
    protected void CheckBoxGroupChat_CheckedChanged(object sender, EventArgs e)
    {
        // 保存小组讨论启用状态到Application和Session，以便所有学生页面实时获取
        Application["GroupChatEnabled"] = CheckBoxGroupChat.Checked;
        Session["GroupChatEnabled"] = CheckBoxGroupChat.Checked;
        // 更新website.xml中的小组讨论开关状态
        bool isGroupChatEnabled = CheckBoxGroupChat.Checked;
        LearnSite.Common.XmlHelp.SetGroupChat(isGroupChatEnabled.ToString().ToLower());
    }

    /// <summary>
    /// 学生端 AI 助手开关状态改变事件
    /// </summary>
    protected void CheckBoxAIChat_CheckedChanged(object sender, EventArgs e)
    {
        // 保存 AI 助手启用状态到Application和Session，以便所有学生页面实时获取
        Application["AIChatEnabled"] = CheckBoxAIChat.Checked;
        Session["AIChatEnabled"] = CheckBoxAIChat.Checked;
        // 更新website.xml中的 AI 助手开关状态
        bool isAIChatEnabled = CheckBoxAIChat.Checked;
        LearnSite.Common.XmlHelp.SetAIChat(isAIChatEnabled.ToString().ToLower());
    }

    /// <summary>
    /// 登记开关状态改变事件
    /// </summary>
    protected void CheckBoxRegister_CheckedChanged(object sender, EventArgs e)
    {
        // 更新website.xml中的登记开关状态，供其他页面使用
        bool isRegisterEnabled = CheckBoxRegister.Checked;
        LearnSite.Common.XmlHelp.SetRegister(isRegisterEnabled.ToString().ToLower());
    }

    /// <summary>
    /// 学生面板(操作面板)开关状态改变事件
    /// </summary>
    protected void CheckBoxStudentPanel_CheckedChanged(object sender, EventArgs e)
    {
        // 更新website.xml中的学生面板开关状态，供学生操作页面使用
        bool isStudentPanelEnabled = CheckBoxStudentPanel.Checked;
        LearnSite.Common.XmlHelp.SetStudentPanel(isStudentPanelEnabled.ToString().ToLower());
    }

    /// <summary>
    /// 学生顶栏「游戏中心」入口开关
    /// </summary>
    protected void CheckBoxPointGame_CheckedChanged(object sender, EventArgs e)
    {
        int Rgrade = Int32.Parse(DDLgrade.SelectedValue);
        int Rclass = Int32.Parse(DDLclass.SelectedValue);
        new LearnSite.BLL.Room().UpdateRpointgame(Rgrade, Rclass, CheckBoxPointGame.Checked);
    }

    /// <summary>
    /// 学生顶栏「我的积分」入口开关
    /// </summary>
    protected void CheckBoxPointMine_CheckedChanged(object sender, EventArgs e)
    {
        int Rgrade = Int32.Parse(DDLgrade.SelectedValue);
        int Rclass = Int32.Parse(DDLclass.SelectedValue);
        new LearnSite.BLL.Room().UpdateRpointmine(Rgrade, Rclass, CheckBoxPointMine.Checked);
    }

    /// <summary>
    /// 加载打字宝典启用状态
    /// </summary>
    private void LoadTypingEnabledStatus()
    {
        try
        {
            // 从website.xml中获取打字宝典启用状态
            string typingSetting = LearnSite.Common.XmlHelp.GetTypeName("EnableTyping");
            if (!string.IsNullOrEmpty(typingSetting))
            {
                chkTypingEnabled.Checked = bool.Parse(typingSetting);
            }
            else
            {
                // 默认关闭打字宝典
                chkTypingEnabled.Checked = false;
                LearnSite.Common.XmlHelp.SetTyping("false");
            }
        }
        catch (Exception ex)
        {
            // 出错时默认关闭
            chkTypingEnabled.Checked = false;
        }
    }

    /// <summary>
    /// 加载学习汇总启用状态
    /// </summary>
    private void LoadSummaryEnabledStatus()
    {
        try
        {
            // 从website.xml中获取学习汇总启用状态
            string summarySetting = LearnSite.Common.XmlHelp.GetTypeName("EnableSummary");
            if (!string.IsNullOrEmpty(summarySetting))
            {
                chkSummaryEnabled.Checked = bool.Parse(summarySetting);
            }
            else
            {
                // 默认关闭学习汇总
                chkSummaryEnabled.Checked = false;
                LearnSite.Common.XmlHelp.SetSummary("false");
            }
        }
        catch (Exception ex)
        {
            // 出错时默认关闭
            chkSummaryEnabled.Checked = false;
        }
    }

    /// <summary>
    /// 加载荣誉榜启用状态
    /// </summary>
    private void LoadHonorsEnabledStatus()
    {
        try
        {
            // 从website.xml中获取荣誉榜启用状态
            string honorsSetting = LearnSite.Common.XmlHelp.GetTypeName("EnableHonors");
            if (!string.IsNullOrEmpty(honorsSetting))
            {
                chkHonorsEnabled.Checked = bool.Parse(honorsSetting);
            }
            else
            {
                // 默认关闭荣誉榜
                chkHonorsEnabled.Checked = false;
                LearnSite.Common.XmlHelp.SetHonors("false");
            }
        }
        catch (Exception ex)
        {
            // 出错时默认关闭
            chkHonorsEnabled.Checked = false;
        }
    }

    /// <summary>
    /// 打字宝典开关状态改变事件
    /// </summary>
    protected void chkTypingEnabled_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            // 保存打字宝典启用状态到Application对象，以便所有用户共享
            Application["TypingEnabled"] = chkTypingEnabled.Checked;

            // 同时保存到Session中，保持兼容性
            Session["TypingEnabled"] = chkTypingEnabled.Checked;

            // 保存打字宝典启用状态到XML配置文件
            LearnSite.Common.XmlHelp.SetTyping(chkTypingEnabled.Checked.ToString().ToLower());

            // 可以在这里添加其他处理逻辑，比如记录日志
            string status = chkTypingEnabled.Checked ? "启用" : "禁用";
            // LearnSite.Common.LogHelper.WriteLog("教师 " + tcook.Hnick + " " + status + "了打字宝典功能");
        }
        catch (Exception ex)
        {
            // 处理异常
            // LearnSite.Common.LogHelper.WriteLog("设置打字宝典状态失败：" + ex.Message);
        }
    }

    /// <summary>
    /// 学习汇总开关状态改变事件
    /// </summary>
    protected void chkSummaryEnabled_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                // 保存学习汇总启用状态到Application对象，以便所有用户共享
                Application["SummaryEnabled"] = chkSummaryEnabled.Checked;

                // 同时保存到Session中，保持兼容性
                Session["SummaryEnabled"] = chkSummaryEnabled.Checked;

                // 保存到XML配置文件
                LearnSite.Common.XmlHelp.SetSummary(chkSummaryEnabled.Checked.ToString().ToLower());

                // 可以在这里添加其他处理逻辑，比如记录日志
                string status = chkSummaryEnabled.Checked ? "启用" : "禁用";
                // LearnSite.Common.LogHelper.WriteLog("教师 " + tcook.Hnick + " " + status + "了学习汇总功能");
            }
            catch (Exception ex)
            {
                // 处理异常
                // LearnSite.Common.LogHelper.WriteLog("设置学习汇总状态失败：" + ex.Message);
            }
        }

    /// <summary>
    /// 荣誉榜开关状态改变事件
    /// </summary>
    protected void chkHonorsEnabled_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                // 保存荣誉榜启用状态到Application对象，以便所有用户共享
                Application["HonorsEnabled"] = chkHonorsEnabled.Checked;

                // 同时保存到Session中，保持兼容性
                Session["HonorsEnabled"] = chkHonorsEnabled.Checked;

                // 保存到XML配置文件
                LearnSite.Common.XmlHelp.SetHonors(chkHonorsEnabled.Checked.ToString().ToLower());

                // 可以在这里添加其他处理逻辑，比如记录日志
                string status = chkHonorsEnabled.Checked ? "启用" : "禁用";
                // LearnSite.Common.LogHelper.WriteLog("教师 " + tcook.Hnick + " " + status + "了荣誉榜功能");
            }
        catch (Exception ex)
        {
            // 处理异常
            // LearnSite.Common.LogHelper.WriteLog("设置荣誉榜状态失败：" + ex.Message);
        }
    }

    // ════════════════════════════════════════════════════════════════
    //  v62 / T5 + T7：批量评价工具条（勾选 → 快捷评语 → 分值 → 累加）
    // ════════════════════════════════════════════════════════════════

    /// <summary>快捷评语下拉绑定。⚠️ 必须放 Page_Init：放 Page_Load 会丢回发选中值。</summary>
    protected void Page_Init(object sender, EventArgs e)
    {
        LoadQuickOptions();
    }

    private void LoadQuickOptions()
    {
        DDLquick.Items.Clear();
        DDLquick.Items.Add(new ListItem("— 选择快捷评语 —", ""));
        try
        {
            string json = new LearnSite.BLL.GaugeScoreOption().GetJson();
            QkOptions data = null;
            if (!string.IsNullOrEmpty(json) && json != "0")
            {
                try
                {
                    data = JsonConvert.DeserializeObject<QkOptions>(json);
                }
                catch
                {
                    data = null;
                }
            }
            if (data != null)
            {
                AppendQuick(data.add, false);
                AppendQuick(data.sub, true);
            }
        }
        catch
        {
            // 读配置异常走兜底
        }
        if (DDLquick.Items.Count == 1)
        {
            // 与 attitude.aspx 一致的兜底 6 条
            DDLquick.Items.Add(new ListItem("乐于助人", "2|乐于助人"));
            DDLquick.Items.Add(new ListItem("表现优秀", "1|表现优秀"));
            DDLquick.Items.Add(new ListItem("有开小差", "-1|有开小差"));
            DDLquick.Items.Add(new ListItem("乱扔垃圾", "-2|乱扔垃圾"));
            DDLquick.Items.Add(new ListItem("上课迟到", "-3|上课迟到"));
            DDLquick.Items.Add(new ListItem("损坏公物", "-4|损坏公物"));
        }
    }

    private void AppendQuick(List<QkOption> opts, bool forceNegative)
    {
        if (opts == null) return;
        foreach (QkOption o in opts)
        {
            if (o == null || string.IsNullOrEmpty(o.name)) continue;
            string text = (string.IsNullOrEmpty(o.icon) ? "" : o.icon + " ") + o.name;
            // 加分项按录入值（可为负）；扣分项统一为负值
            int value = forceNegative ? -Math.Abs(o.score) : o.score;
            // 值里带上名称：仅用分值作 value 时，多条分值相同的评语在回发时
            // 会被 LoadPostData 匹配到同值的第一个选项，导致记录成别的评语
            DDLquick.Items.Add(new ListItem(text, value + "|" + o.name));
        }
    }

    protected void BtnBatchApply_Click(object sender, EventArgs e)
    {
        string Hid = tcook.Hid.ToString();
        string token = HFbatchToken.Value;
        string lastToken = Session[Hid + "batchToken"] as string;

        // 同一表单重复提交（按 F5 重放上一次 POST）：不重复加分，只回显上次结果
        if (!string.IsNullOrEmpty(token) && token == lastToken)
        {
            LabelbatchMsg.Text = (Session[Hid + "batchMsg"] as string) ?? "";
            // 跳过重复提交后也要换新令牌，否则页面仍带着旧令牌，下一次正常提交会被误判为重复
            HFbatchToken.Value = Guid.NewGuid().ToString();
            ShowSigin();
            return;
        }

        string msg = BatchApply();
        Session[Hid + "batchToken"] = token;
        Session[Hid + "batchMsg"] = msg;
        LabelbatchMsg.Text = msg;
        // 换新令牌，页面不重载也能再次提交
        HFbatchToken.Value = Guid.NewGuid().ToString();
        ShowSigin();
    }

    /// <summary>
    /// 把勾选的学生按「分值框」的值**累加**一次，返回给老师看的提示。
    /// ⚠️ 未签到学生（Qid=0）先走 T6 造行；造出来的行 Qmachine='手动评价'，
    ///    学生迟到登录时 SigninToday 的 else 分支会把标记覆盖成真实机器名、分数保留。
    /// </summary>
    private string BatchApply()
    {
        int delta;
        if (!int.TryParse(TBquickScore.Text.Trim(), out delta))
        {
            return "分值请填整数（如 1、2、-1）";
        }
        if (delta == 0)
        {
            return "分值不能为 0";
        }
        if (string.IsNullOrEmpty(DDLquick.SelectedValue))
        {
            return "请先选一条快捷评语";
        }
        // 选项值已带名称（唯一），回发能精确命中选中项；记录文字保留 emoji 前缀
        string reason = DDLquick.SelectedItem.Text;

        int Rgrade = Int32.Parse(DDLgrade.SelectedValue);
        int Rclass = Int32.Parse(DDLclass.SelectedValue);
        int Syear = new LearnSite.BLL.Students().GetYear(Rgrade, Rclass);
        int Cterm = Int32.Parse(LearnSite.Common.XmlHelp.GetTerm());
        string Qtitle = DDLCid.SelectedItem == null ? "" : CidTitle();   // v66：去掉【已学】前缀
        string Qsession = GetCurrentTimeSlot();
        int qcid = 0;
        if (!string.IsNullOrEmpty(DDLCid.SelectedValue))
        {
            qcid = Int32.Parse(DDLCid.SelectedValue);
        }
        LearnSite.BLL.Signin sg = new LearnSite.BLL.Signin();

        List<int> qids = new List<int>();
        List<int> created = new List<int>();
        foreach (DataListItem it in DLonline.Items)
        {
            CheckBox cb = (CheckBox)it.FindControl("CbPick");
            if (cb == null || !cb.Checked) continue;
            int qid = Int32.Parse(DLonline.DataKeys[it.ItemIndex].ToString());
            if (qid <= 0)
            {
                // v62 / T6：未签到 → 造一条签到记录再计分
                string num = ((Label)it.FindControl("Labelqnum")).Text;
                string nm = ((Label)it.FindControl("HyperSname")).Text;
                qid = sg.EnsureManualSignin(num, nm, Rgrade, Rclass, Syear, Cterm, Qtitle, Qsession);
                if (qid > 0) { created.Add(qid); }
            }
            if (qid > 0) { qids.Add(qid); }
        }
        if (qids.Count == 0)
        {
            return "请先勾选学生（卡片左上角的勾选框）";
        }

        // undo 栈：记下每人操作前的 Qnote，撤销时原样恢复
        List<string> undo = new List<string>();
        foreach (int q in qids)
        {
            LearnSite.Model.Signin m = sg.GetModel(q);
            string orig = (m == null || m.Qnote == null) ? "" : m.Qnote;
            undo.Add(q.ToString() + "\u0001" + delta.ToString() + "\u0001" + (created.Contains(q) ? "1" : "0") + "\u0001" + orig);
        }

        string note = (delta > 0 ? "+" : "") + delta.ToString() + " " + reason;
        int n = sg.AddAttitudeScoreList(qids, delta, note, qcid, "批量");
        Session[tcook.Hid + "undoAtt"] = undo;

        string msg = "已给 " + n.ToString() + " 人" + (delta > 0 ? "加 " : "扣 ") + Math.Abs(delta).ToString() + " 分";
        if (created.Count > 0)
        {
            msg = msg + "（其中 " + created.Count.ToString() + " 人今天未签到，已自动补签到记录）";
        }
        return msg;
    }

    protected void BtnBatchUndo_Click(object sender, EventArgs e)
    {
        string Hid = tcook.Hid.ToString();
        List<string> undo = Session[Hid + "undoAtt"] as List<string>;
        if (undo == null || undo.Count == 0)
        {
            LabelbatchMsg.Text = "没有可撤销的操作";
            return;
        }
        LearnSite.BLL.Signin sg = new LearnSite.BLL.Signin();
        int n = 0;
        foreach (string one in undo)
        {
            string[] p = one.Split(new string[] { "\u0001" }, StringSplitOptions.None);
            if (p.Length < 3) continue;
            int qid = Int32.Parse(p[0]);
            int delta = Int32.Parse(p[1]);
            if (p[2] == "1")
            {
                sg.Delete(qid);   // 造出来的行：整条删掉
            }
            else
            {
                sg.UndoAttitudeScore(qid, delta, p.Length > 3 ? p[3] : "");
            }
            n++;
        }
        Session.Remove(Hid + "undoAtt");
        LabelbatchMsg.Text = "已撤销上一次操作（" + n.ToString() + " 人）";
        ShowSigin();
    }

    protected void BtnBatchClear_Click(object sender, EventArgs e)
    {
        foreach (DataListItem it in DLonline.Items)
        {
            CheckBox cb = (CheckBox)it.FindControl("CbPick");
            if (cb != null) { cb.Checked = false; }
        }
        UpdatePickCount();
        LabelbatchMsg.Text = "已清空选择";
    }

    protected void ChkShowAbsent_CheckedChanged(object sender, EventArgs e)
    {
        Session[tcook.Hid + "showAbsent"] = ChkShowAbsent.Checked ? "1" : "0";
        ShowSigin();
    }

    /// <summary>已签到人数：排除空座位、未签到灰卡、以及「手动评价」造出来的行</summary>
    private int CountRealOnline()
    {
        int n = 0;
        foreach (DataListItem it in DLonline.Items)
        {
            Label nm = (Label)it.FindControl("HyperSname");
            if (nm == null || nm.Text == "") { continue; }
            System.Web.UI.HtmlControls.HtmlGenericControl cbx =
                (System.Web.UI.HtmlControls.HtmlGenericControl)it.FindControl("cardBox");
            if (cbx != null && cbx.Attributes["class"] != null && cbx.Attributes["class"].IndexOf("absent") >= 0) { continue; }
            Label mq = (Label)it.FindControl("LabelQmachine");
            if (mq != null && mq.Text == "手动评价") { continue; }
            n++;
        }
        return n;
    }

    private void UpdatePickCount()
    {
        int n = 0;
        foreach (DataListItem it in DLonline.Items)
        {
            CheckBox cb = (CheckBox)it.FindControl("CbPick");
            if (cb != null && cb.Checked) { n++; }
        }
        LabelpickCount.Text = n.ToString();
    }

    // ════════════════════════════════════════════════════════════════
    //  2026-11-05：疑似换位置
    //  判据改为「今天签到机位 ≠ 该生的实际座位」——实际座位 = 有效期内的临时座位
    //  优先，否则固定座位 Students.Sseat（语义与 Bll.GetActualSeat 一致）。
    //  ⚠ 旧判据「机位尾数 == 学号末两位」只在「座位按学号顺序编排」的学校成立；
    //    在按身高/视力排座的学校会把全班判成换位置（实测 49/49 全报）。
    //  仍然只提示、不改数据。
    // ════════════════════════════════════════════════════════════════

    /// <summary>取名字尾部数字（wj040→40、纯数字 40→40）；取不到返回 -1（跳过，不猜）</summary>
    private static int SeatTailNo(string name)
    {
        if (string.IsNullOrEmpty(name)) { return -1; }
        Match m = Regex.Match(name.Trim(), @"([0-9]+)\s*\z");
        int n;
        return (m.Success && int.TryParse(m.Groups[1].Value, out n)) ? n : -1;
    }

    /// <summary>
    /// 必须在 DataBind 之前调用：① 填 _warnQnums 供 ItemDataBound 高亮；② 渲染下方警示区。
    /// </summary>
    private void BuildSeatWarn(DataTable dt, int Sgrade, int Sclass)
    {
        _warnQnums = new System.Collections.Generic.HashSet<string>();
        PanelSeatWarn.CssClass = "scc-warn";
        if (dt == null || dt.Rows.Count == 0 || !dt.Columns.Contains("QmachineShort"))
        {
            PanelSeatWarn.Visible = false;
            return;
        }

        // ① 本班实际座位表：学号 → 座位名（有效期内的临时座位优先，其次固定座位）
        System.Collections.Generic.Dictionary<string, string> seatMap =
            new System.Collections.Generic.Dictionary<string, string>();
        try
        {
            DataTable dtSeat = new LearnSite.BLL.Students().GetSeatMap(Sgrade, Sclass);
            if (dtSeat != null)
            {
                foreach (DataRow sr in dtSeat.Rows)
                {
                    string sn0 = sr["Snum"].ToString();
                    string temp = sr["TempSeat"].ToString();
                    string st = temp != "" ? temp : sr["Sseat"].ToString();
                    if (sn0 != "" && st != "") { seatMap[sn0] = st; }
                }
            }
        }
        catch
        {
            // 取座位表失败（如旧库缺 TempSeat 表）→ 当作没数据，整块隐藏，绝不误报
            seatMap.Clear();
        }

        // ② 全班都没有座位数据（固定与临时均为空）→ 整块隐藏，未启用该功能的学校零打扰
        if (seatMap.Count == 0)
        {
            PanelSeatWarn.Visible = false;
            return;
        }

        // ③ 此刻坐在某座位上的学生姓名（用于显示「该座现在是 谁」）
        System.Collections.Generic.Dictionary<int, string> seated =
            new System.Collections.Generic.Dictionary<int, string>();
        foreach (DataRow r in dt.Rows)
        {
            string nm0 = r["Qname"].ToString();
            if (nm0 == "") { continue; }
            int seatNo0 = SeatTailNo(r["QmachineShort"].ToString());
            if (seatNo0 >= 0) { seated[seatNo0] = nm0; }
        }

        StringBuilder sb = new StringBuilder();
        int n = 0;      // 疑似换位置人数
        int m = 0;      // 参与比对人数
        foreach (DataRow r in dt.Rows)
        {
            string nm = r["Qname"].ToString();
            string sn = r["Qnum"].ToString();
            if (nm == "") { continue; }

            string fixedSeat;
            if (!seatMap.TryGetValue(sn, out fixedSeat)) { continue; }   // 该生没设座位 → 跳过

            string seat = r["QmachineShort"].ToString();
            int seatNo = SeatTailNo(seat);
            int fixedNo = SeatTailNo(fixedSeat);
            if (seatNo < 0 || fixedNo < 0) { continue; }                 // 任一侧无数字 → 跳过
            m++;
            if (seatNo == fixedNo) { continue; }                         // 坐在自己的座位上

            // 该生应坐的那个座位，今天实际是谁（常常正是另一个换位的学生，也可能空着）
            string ownerTxt = "（该座今天空着）";
            if (seated.ContainsKey(fixedNo) && seated[fixedNo] != nm)
            {
                ownerTxt = "（该座现在是 " + seated[fixedNo] + "）";
            }
            _warnQnums.Add(nm);
            n++;
            sb.Append("<span class=\"w-row\">" + nm + " · " + sn + " · 现坐 " + seat
                + " → <span class=\"w-to\">固定座位 " + fixedSeat + "</span> <span class=\"w-owner\">"
                + ownerTxt + "</span></span>");
        }

        // ④ 没有任何可比对的学生 → 不显示（避免出现「已比对 0 人」的无意义提示）
        if (m == 0)
        {
            PanelSeatWarn.Visible = false;
            return;
        }

        PanelSeatWarn.Visible = true;
        if (n == 0)
        {
            PanelSeatWarn.CssClass = "scc-warn scc-warn-ok";
            LabelwarnTitle.Text = "座位与固定座位一致，无换位置（已比对 " + m.ToString() + " 人）";
            Litwarn.Text = "";
        }
        else
        {
            LabelwarnTitle.Text = "⚠ 疑似换位置 " + n.ToString() + " 人 · 判据：签到机位 ≠ 固定座位（已比对 "
                + m.ToString() + " 人）· 只提示不改数据";
            Litwarn.Text = sb.ToString();
        }
    }

    // ════════════════════════════════════════════════════════════════
    //  v64：机房视图「每列全选」
    //  列数来自 sctm.Column（大机房 6 列），服务端生成 6 个复选框，
    //  用 grid 按 1fr 平分 + 左右各 8px 内边距，与 DLonline 表
    //  （width:100% / table-layout:fixed / border-spacing:8px）严格对齐；
    //  点击走 JS sccPickCol(列号, 列数, this)，只勾学生卡、不勾空位卡。
    // ════════════════════════════════════════════════════════════════
    private void BuildColPick(int cols)
    {
        if (cols <= 0)
        {
            colPickBar.Visible = false;
            LitColPick.Text = "";
            return;
        }
        colPickBar.Visible = true;
        // grid-template-columns 决定列宽；gap 与外层内边距和表格 border-spacing 一致
        colPickBar.Attributes["style"] = "grid-template-columns:repeat(" + cols.ToString()
            + ",1fr);gap:8px;";
        // v65：列数留给前端（全选后要按列回算半选态，不能每次都从 onclick 里传）
        colPickBar.Attributes["data-cols"] = cols.ToString();

        StringBuilder sb = new StringBuilder();
        for (int c = 0; c < cols; c++)
        {
            string tip = "全选第 " + (c + 1).ToString() + " 列（本列学生全部勾上，再点取消）";
            sb.Append("<label class=\"colpick\" title=\"" + tip + "\">");
            sb.Append("<input type=\"checkbox\" onclick=\"sccPickCol(" + c.ToString() + ","
                + cols.ToString() + ",this)\" />");
            sb.Append("全选</label>");
        }
        LitColPick.Text = sb.ToString();
    }

    // ════════════════════════════════════════════════════════════════
    // v69：列间距（机房视图 / 环境视图）
    //   · 数据存 SeatColGap：按「班级 + 视图」一行，Sgaps 为 N-1 个 0-60 的像素值（CSV）
    //   · 渲染：Page_PreRender 时生成对应列 td 的 padding-right 样式（见 BuildGapCss）
    //   · 保存：数字输入 → HFcolGaps(CSV) → BtnSaveGaps_Click 校验后写库
    // ════════════════════════════════════════════════════════════════
    private static int GapViewId(string signSort)
    {
        if (signSort != null && signSort.Equals("3")) { return 3; }
        if (signSort != null && signSort.Equals("4")) { return 4; }
        return 0;
    }

    private static int ClampGap(int v)
    {
        if (v < 0) { return 0; }
        if (v > MaxColGap) { return MaxColGap; }
        return v;
    }

    /// <summary>读取某班级某视图的列间距；数量不足补 0、超出截断，迁移未执行时全部按 0</summary>
    private int[] LoadColGaps(int grade, int clazz, int view, int cols)
    {
        int n = cols > 1 ? cols - 1 : 0;
        int[] arr = new int[n];
        if (n <= 0 || view <= 0) { return arr; }
        try
        {
            DataTable dt = DbHelperSQL.Query("SELECT TOP 1 Sgaps FROM SeatColGap WHERE Sgrade="
                + grade + " AND Sclass=" + clazz + " AND Sview=" + view).Tables[0];
            if (dt.Rows.Count > 0)
            {
                string[] parts = Convert.ToString(dt.Rows[0]["Sgaps"]).Split(',');
                for (int i = 0; i < n; i++)
                {
                    int v = 0;
                    if (i < parts.Length) { int.TryParse(parts[i].Trim(), out v); }
                    arr[i] = ClampGap(v);
                }
            }
        }
        catch
        {
            // 表尚未创建（迁移未执行）时按全部 0 处理，不影响签到页
        }
        return arr;
    }

    private static string JoinGaps(int[] gaps, int n)
    {
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < n; i++)
        {
            if (i > 0) { sb.Append(','); }
            sb.Append((gaps != null && i < gaps.Length) ? ClampGap(gaps[i]) : 0);
        }
        return sb.ToString();
    }

    /// <summary>生成数字输入框（第 1↔2 列 … 第 N-1↔N 列），并把当前值写进 HFcolGaps</summary>
    private void BuildGapPanel(int cols, int[] gaps)
    {
        if (cols <= 1)
        {
            LitGapInputs.Text = "";
            HFcolGaps.Value = "";
            return;
        }
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < cols - 1; i++)
        {
            int v = (gaps != null && i < gaps.Length) ? ClampGap(gaps[i]) : 0;
            sb.Append("<label class=\"scc-gapitem\">列 " + (i + 1).ToString() + " ↔ " + (i + 2).ToString());
            sb.Append(" <input type=\"number\" class=\"scc-gapinput\" name=\"scgap" + i.ToString()
                + "\" min=\"0\" max=\"" + MaxColGap.ToString()
                + "\" step=\"2\" value=\"" + v.ToString() + "\" /></label>");
        }
        LitGapInputs.Text = sb.ToString();
        HFcolGaps.Value = JoinGaps(gaps, cols - 1);
    }

    /// <summary>保存列间距：按当前班级 + 视图 upsert 一行，然后刷新面板 / 列头，PreRender 重新排版</summary>
    protected void BtnSaveGaps_Click(object sender, EventArgs e)
    {
        int grade = 0, clazz = 0;
        int.TryParse(DDLgrade.SelectedValue, out grade);
        int.TryParse(DDLclass.SelectedValue, out clazz);
        int view = GapViewId(RBsort.SelectedValue);
        int cols = DLonline.RepeatColumns;
        int n = cols > 1 ? cols - 1 : 0;
        if (grade <= 0 || clazz <= 0 || view <= 0 || n <= 0)
        {
            LabelgapMsg.Text = "当前视图不支持列间距";
            return;
        }

        // 以表单里数字框的实际值为准（name=scgap0…），HFcolGaps 仅作兜底：
        // 这样即使前端脚本没执行，也不会把老师刚输入的值丢掉
        string[] parts = (HFcolGaps.Value ?? "").Split(',');
        int[] gaps = new int[n];
        for (int i = 0; i < n; i++)
        {
            int v = 0;
            string fv = Request.Form["scgap" + i.ToString()];
            if (string.IsNullOrEmpty(fv) || !int.TryParse(fv, out v))
            {
                v = 0;
                if (i < parts.Length) { int.TryParse(parts[i].Trim(), out v); }
            }
            gaps[i] = ClampGap(v);
        }
        string csv = JoinGaps(gaps, n);

        try
        {
            DataTable dt = DbHelperSQL.Query("SELECT TOP 1 Gid FROM SeatColGap WHERE Sgrade="
                + grade + " AND Sclass=" + clazz + " AND Sview=" + view).Tables[0];
            if (dt.Rows.Count > 0)
            {
                DbHelperSQL.ExecuteSql("UPDATE SeatColGap SET Sgaps='" + csv + "', Supdate=GETDATE() WHERE Sgrade="
                    + grade + " AND Sclass=" + clazz + " AND Sview=" + view);
            }
            else
            {
                DbHelperSQL.ExecuteSql("INSERT INTO SeatColGap(Sgrade,Sclass,Sview,Sgaps,Supdate) VALUES("
                    + grade + "," + clazz + "," + view + ",'" + csv + "',GETDATE())");
            }
            _colGaps = gaps;
            // v69：保存后必须重新绑定 DataList——PostBack 时 Page_Load 不会再跑 ShowSigin，
            //      只靠 Page_PreRender 可能取不到 DataList 生成的 Table，导致看不到效果。
            ShowSigin();
            // 保存后保持面板展开，方便连续调整
            gapPanelBox.Attributes["style"] = "display:block;";
            LabelgapMsg.Text = "列间距已保存：" + csv;
        }
        catch (Exception ex)
        {
            LabelgapMsg.Text = "保存失败：" + ex.Message;
        }
    }

    /// <summary>
    /// 生成列间距样式：给每行第 c+1 个 td 加 padding-right，卡片（width:auto）随之变窄，
    /// 空出的位置就形成该列与下一列之间的留白。表格总体仍是 width:100%，不会被撑开。
    /// </summary>
    private string BuildGapCss(int cols, int[] gaps)
    {
        if (cols <= 1 || gaps == null || gaps.Length == 0) { return ""; }
        StringBuilder sb = new StringBuilder();
        int n = 0;
        for (int c = 0; c < cols - 1 && c < gaps.Length; c++)
        {
            int g = ClampGap(gaps[c]);
            if (g <= 0) { continue; }
            sb.Append("table[id*=DLonline] tr>td:nth-child(" + (c + 1).ToString() + "){padding-right:"
                + g.ToString() + "px !important;}");
            n++;
        }
        if (n == 0) { return ""; }
        return "<style type=\"text/css\">" + sb.ToString() + "</style>";
    }

    /// <summary>
    /// 非首次进入（PostBack）时 Page_Load 不会重跑 ShowSigin，这里补读一次列间距，
    /// 保证批量评价等回发后列间留白仍然存在。
    /// </summary>
    private void EnsureColGaps()
    {
        if (_colGaps != null && _colGaps.Length > 0) { return; }
        int view = GapViewId(RBsort.SelectedValue);
        int cols = DLonline.RepeatColumns;
        if (view <= 0 || cols <= 1) { return; }
        int grade = 0, clazz = 0;
        int.TryParse(DDLgrade.SelectedValue, out grade);
        int.TryParse(DDLclass.SelectedValue, out clazz);
        if (grade <= 0 || clazz <= 0) { return; }
        _colGaps = LoadColGaps(grade, clazz, view, cols);
    }

    // ScoreOptions 的 JSON 结构（与 attitude.aspx 一致）
    public class QkOption
    {
        public string name { get; set; }
        public int score { get; set; }
        public string icon { get; set; }
    }

    public class QkOptions
    {
        public List<QkOption> add { get; set; }
        public List<QkOption> sub { get; set; }
    }

    /// <summary>
    /// 获取星期几的数字表示(1-7)  —— v62 补回：上一版替换文件尾部时被误删，TrySmartSelection 依赖它
    /// </summary>
    private int GetDayOfWeekNumber(DayOfWeek dayOfWeek)
    {
        switch (dayOfWeek)
        {
            case DayOfWeek.Monday: return 1;
            case DayOfWeek.Tuesday: return 2;
            case DayOfWeek.Wednesday: return 3;
            case DayOfWeek.Thursday: return 4;
            case DayOfWeek.Friday: return 5;
            case DayOfWeek.Saturday: return 6;
            case DayOfWeek.Sunday: return 7;
            default: return 0;
        }
    }
}