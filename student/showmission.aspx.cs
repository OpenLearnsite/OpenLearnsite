using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Data;

public partial class Student_showmission : System.Web.UI.Page
{
    LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
    private List<LearnSite.Common.AIActivityPlanComposedRuntimeBlockSummary> _composedSummaries;

    protected void Page_Load(object sender, EventArgs e)
    {
        //操作面板中的三个渲染开关（交互式内容渲染/Markdown渲染/Reveal演示文稿）仅由教师端“学生面板”开关控制，默认隐藏
        //开关按本班 Room 取值（教师在任一班级切换会同步到他所有任教班级），未设置时回落 website.xml
        PanelRenderToggles.Visible = LearnSite.Common.RoomSwitch.StudentPanel(cook.Sgrade, cook.Sclass);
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

        if (LearnSite.Common.WordProcess.IsNum(Lid))
        {

            LearnSite.BLL.ListMenu lbll = new LearnSite.BLL.ListMenu();
            LearnSite.Model.ListMenu lmodel = new LearnSite.Model.ListMenu();
            lmodel = lbll.GetModel(Int32.Parse(Lid));
            if (lmodel == null || !lmodel.Lcid.HasValue || !lmodel.Lxid.HasValue)
            {
                ShowMissionNotFound();
                return;
            }

            LearnSite.Model.Mission model = new LearnSite.Model.Mission();
            LearnSite.BLL.Mission mn = new LearnSite.BLL.Mission();

            model = mn.GetModel(lmodel.Lxid.Value);
            if (model != null)
            {
                _composedSummaries = LoadComposedSummaries(lmodel.Lcid.Value);
                BindComposedRuntimeContext(Int32.Parse(Lid));
                int sSyear = cook.Syear;
                int sSclass = cook.Sclass;
                string sSnum = cook.Snum;
                string sLoginIp = cook.LoginIp;

                string sWcid = model.Mcid.ToString();
                string sWmsort = model.Msort.ToString();
                string sWfiletype = model.Mfiletype;
                LabelMtitle.Text = model.Mtitle;
                LabelMcid.Text = model.Mcid.ToString();
                string decodedContent = HttpUtility.HtmlDecode(model.Mcontent);
                HiddenMissionRaw.Value = decodedContent;
                Mcontent.InnerHtml = decodedContent;
                LearnSite.Common.ActivityPlanMissionGuideView guide = LearnSite.Common.AIActivityPlanMissionViewHelper.BuildActivityGuideView(model.Mcontent);
                PanelActivityGuide.Visible = guide != null;
                if (guide != null)
                {
                    LiteralActivityGuideNotice.Text = "<p>请先阅读活动主题与任务步骤，再按顺序完成学习任务，最后在右侧作品提交区上传结果。</p>";
                    LiteralActivityGuideGoal.Text = guide.GoalHtml;
                    LiteralActivityGuideInstructions.Text = guide.InstructionsHtml;
                    LiteralActivityGuideSteps.Text = guide.StepsHtml;
                }
                else
                {
                    LiteralActivityGuideNotice.Text = string.Empty;
                    LiteralActivityGuideGoal.Text = string.Empty;
                    LiteralActivityGuideInstructions.Text = string.Empty;
                    LiteralActivityGuideSteps.Text = string.Empty;
                }
                LabelSnum.Text = sSnum;
                LabelMfiletype.Text = sWfiletype;
                bool isupload = model.Mupload;
                CkMupload.Checked = isupload;
                if (isupload)
                    VoteLink.Visible = true;
                else
                    VoteLink.Visible = false;
                CkMgroup.Checked = model.Mgroup;
                LabelMsort.Text = sWmsort;
                LabelMid.Text = lmodel.Lxid.ToString();
                LabelLid.Text = Lid;
                SetWorkStatus("待提交", "完成任务后即可在这里上传作品。", "is-info");
                SetGroupStatus("小组协作", "组长可在这里查看组员作品并提交小组成果。", "is-neutral");
                upFileTypeGroup.ImageUrl = "~/images/filetype/" + LabelMfiletype.Text.ToLower() + ".gif";
                upFileUrlGroup.Text = "小组作品";
                switch (sWfiletype)
                {
                    case "doc":
                        LabelUploadType.Text = "*.doc;*.docx";
                        break;
                    case "ppt":
                        LabelUploadType.Text = "*.ppt;*.pptx";
                        break;
                    case "xls":
                        LabelUploadType.Text = "*.xls;*.xlsx";
                        break;
                    case "office":
                        LabelUploadType.Text = "*.doc;*.docx;*.ppt;*.pptx;*.xls;*.xlsx";
                        break;
                    case "sb":
                        LabelUploadType.Text = "*.sb;*.sb2";
                        break;
                    case "flash":
                        LabelUploadType.Text = "*.swf;*.fla";
                        break;
                    case "png":
                    case "jpg":
                        LabelUploadType.Text = "*.png;*.jpg;*.jpeg;*.gif";
                        break;
                    default:
                        LabelUploadType.Text = "*." + sWfiletype;
                        break;
                }
                if (model.Mgroup)
                {
                    LearnSite.BLL.GroupWork gbll = new LearnSite.BLL.GroupWork();
                    string gurl = gbll.DoneGroupWorkUrl(sSnum, lmodel.Lxid.Value);
                    upFileTypeGroup.Visible = true;
                    upFileUrlGroup.Visible = true;
                    PanelGroupSubmittedWork.Visible = true;
                    upFileUrlGroup.NavigateUrl = "~/student/download.aspx?id=" + LearnSite.Common.EnDeCode.Encrypt(gurl, "ls");
                    LearnSite.BLL.Students sbll = new LearnSite.BLL.Students();
                    if (sbll.IsLeader(sSnum))//如果是组长则显示小组面板
                    {
                        Panelgroup.Visible = true;
                        showgroupWork();
                        if (gurl != "")
                        {
                            if (gbll.CheckGroupWork(sSnum, lmodel.Lxid.Value))
                            {
                                PanelGroupUp.Visible = false;
                                SetGroupStatus("已锁定", "小组作品已评！<br/>不可再重新提交！", "is-muted");
                            }
                            else
                            {
                                SetGroupStatus("已提交", "小组作品未评！<br/>可修改后重新提交！", "is-success");
                            }
                        }
                        else
                        {
                            upFileTypeGroup.Visible = false;
                            upFileUrlGroup.Visible = false;
                            PanelGroupSubmittedWork.Visible = false;
                            SetGroupStatus("待提交", "当前还没有小组作品，组长可准备后再上传。", "is-info");
                        }
                    }
                    else
                    {
                        Panelgroup.Visible = false;
                        upFileTypeGroup.Visible = false;
                        PanelGroupSubmittedWork.Visible = false;
                    }
                }
                else
                {
                    Panelgroup.Visible = false;
                    upFileTypeGroup.Visible = false;
                    PanelGroupSubmittedWork.Visible = false;
                }

                if (!CkMupload.Checked)
                {
                    Panelworks.Visible = false;
                }

                ImageType.ImageUrl = "~/images/filetype/" + LabelMfiletype.Text.ToLower() + ".gif";
                ctlGauge.Bind(Int32.Parse(Lid), lmodel.Lcid.Value, lmodel.Lxid.Value, isupload);
                ShowIpWorkDone();
            }
            else
            {
                ShowMissionNotFound();
            }

        }
        else
        {
            ShowMissionNotFound();
        }

    }

    private List<LearnSite.Common.AIActivityPlanComposedRuntimeBlockSummary> LoadComposedSummaries(int cid)
    {
        LearnSite.BLL.Courses cbll = new LearnSite.BLL.Courses();
        LearnSite.Model.Courses courseModel = cbll.GetModel(cid);
        if (courseModel == null || !courseModel.Chid.HasValue)
        {
            return null;
        }

        LearnSite.BLL.ListMenu lbll = new LearnSite.BLL.ListMenu();
        LearnSite.BLL.MenuWorks kbll = new LearnSite.BLL.MenuWorks();
        LearnSite.BLL.Works wbll = new LearnSite.BLL.Works();
        return LearnSite.Common.AIActivityPlanComposedRuntimeHelper.LoadPublishedCourseSummaries(
            cid,
            courseModel.Chid.Value,
            lid => lbll.GetModel(lid),
            lid => kbll.GetModelme(cook.Sid, lid),
            missionId => wbll.WorkPass(cook.Sid, missionId));
    }

    private void BindComposedRuntimeContext(int lid)
    {
        LearnSite.Common.AIActivityPlanComposedRuntimeBlockSummary current = LearnSite.Common.AIActivityPlanComposedRuntimeHelper.FindSummaryByListMenuId(_composedSummaries, lid);
        if (current == null)
        {
            PanelComposedRuntime.Visible = false;
            LiteralComposedRuntime.Text = string.Empty;
            return;
        }

        PanelComposedRuntime.Visible = true;
        LiteralComposedRuntime.Text = BuildComposedRuntimeHtml(current);
    }

    private string BuildComposedRuntimeHtml(LearnSite.Common.AIActivityPlanComposedRuntimeBlockSummary current)
    {
        string currentTitle = HttpUtility.HtmlEncode(current.Title ?? string.Empty);
        string currentState = HttpUtility.HtmlEncode(GetCompletionText(current));
        List<string> items = new List<string>();
        if (_composedSummaries != null)
        {
            for (int i = 0; i < _composedSummaries.Count; i++)
            {
                LearnSite.Common.AIActivityPlanComposedRuntimeBlockSummary summary = _composedSummaries[i];
                if (summary == null)
                {
                    continue;
                }

                string style = "display:inline-block;margin:0 8px 8px 0;padding:4px 10px;border-radius:999px;border:1px solid #bfdbfe;background:#eff6ff;color:#1d4ed8;font-size:12px;font-weight:600;";
                if (summary.ListMenuId == current.ListMenuId)
                {
                    style = "display:inline-block;margin:0 8px 8px 0;padding:4px 10px;border-radius:999px;border:1px solid #93c5fd;background:#dbeafe;color:#1e3a8a;font-size:12px;font-weight:700;";
                }

                items.Add("<span style='" + style + "'>第" + summary.Sort.ToString() + "环 " + HttpUtility.HtmlEncode(summary.Title ?? string.Empty) + " · " + HttpUtility.HtmlEncode(GetCompletionText(summary)) + "</span>");
            }
        }

        return "<p>当前处于整课第 <strong>" + current.Sort.ToString() + "</strong> 环：<strong>" + currentTitle + "</strong>，状态：<strong>" + currentState + "</strong>。</p>" + string.Join(string.Empty, items.ToArray());
    }

    private string GetCompletionText(LearnSite.Common.AIActivityPlanComposedRuntimeBlockSummary summary)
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

    private void ShowMissionNotFound()
    {
        HiddenMissionRaw.Value = string.Empty;
        PanelActivityGuide.Visible = false;
        LiteralActivityGuideNotice.Text = string.Empty;
        LiteralActivityGuideGoal.Text = string.Empty;
        LiteralActivityGuideInstructions.Text = string.Empty;
        LiteralActivityGuideSteps.Text = string.Empty;
        Mcontent.InnerHtml = "此学案活动不存在！";
        Panelworks.Visible = false;
        Panelgroup.Visible = false;
    }

    private void SetWorkStatus(string title, string message, string cssClass)
    {
        LabelWorkStatusTitle.Text = title;
        Labelmsg.Text = message;
        PanelWorkStatus.CssClass = "prog-upload-status " + cssClass;
    }

    private void SetGroupStatus(string title, string message, string cssClass)
    {
        LabelGroupStatusTitle.Text = title;
        Labelgroupmsg.Text = message;
        PanelGroupStatus.CssClass = "prog-upload-status " + cssClass;
    }
    private bool isTeacher(string Wid, string Snum)
    {
        if (Wid != "" && Snum.StartsWith("s"))
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    private void ShowReadyToSubmitState()
    {
        DateTime dt = DateTime.Now;
        string today = dt.Year.ToString() + "-" + dt.Month.ToString() + "-" + dt.Day;
        SetWorkStatus("待提交", today + "<br/>今天还没有提交作品，可先完成任务后上传结果！", "is-info");
        Panelswfupload.Visible = true;
    }

    private void ShowResubmitState()
    {
        SetWorkStatus("已提交", "你已经提交过该活动作品，可修改后重新提交！", "is-success");
        Panelswfupload.Visible = true;
    }

    private void ShowLockedSubmissionState()
    {
        SetWorkStatus("已锁定", "该活动作品已被老师评价，当前不能重新提交！", "is-muted");
        Panelswfupload.Visible = false;
    }

    private void ShowIpBlockedState(string SnumDone)
    {
        Panelswfupload.Visible = false;
        if (LabelMfiletype.Text != "htm")
            SetWorkStatus("暂不可提交", SnumDone + "学号<br/>已在该IP提交作品！", "is-warning");
        else
            SetWorkStatus("暂不可提交", "当前设备已提交过该作品，暂不能再次上传。", "is-warning");
    }

    private void ShowPreviousWorkRequiredState()
    {
        Panelswfupload.Visible = false;
        SetWorkStatus("等待前序任务", "请先提交前面作品！", "is-warning");
    }

    private void ShowIpWorkDone()
    {
        string Sname = cook.Sname;
        int Sgrade = cook.Sgrade;
        int Sclass = cook.Sclass;
        string Snum = cook.Snum;
        string Wip = cook.LoginIp;

        string Wcid = LabelMcid.Text;
        string Wmid = LabelMid.Text;

        // Guard: if labels were not populated (e.g. model was null), bail out early to avoid FormatException
        if (!LearnSite.Common.WordProcess.IsNum(Wcid) || !LearnSite.Common.WordProcess.IsNum(Wmid))
            return;

        LearnSite.BLL.Works ws = new LearnSite.BLL.Works();
        string Wid = ws.WorkDone(Snum, Int32.Parse(Wcid), Int32.Parse(Wmid));//返回空字符表示不存在该记录
        string SnumDone = ws.IpWorkDoneSnum(Sgrade, Sclass, Int32.Parse(Wcid), Int32.Parse(Wmid), Wip);
        string retureUrl = ws.WorkUrl(Snum, Int32.Parse(Wmid));
        VoteLink.NavigateUrl = "~/student/myevaluate.aspx?mid=" + Wmid + "&cid=" + Wcid;
        if (LearnSite.Common.XmlHelp.GetWorkIpLimit())//判断有无进行IP限制
        {
            if (Snum == SnumDone || isTeacher(Wid, Snum))
            {
                if (retureUrl != "")
                {
                    upFileUrl.Visible = true;
                    upFileType.Visible = true;
                    PanelSubmittedWork.Visible = true;
                    upFileType.ImageUrl = "~/images/filetype/" + LabelMfiletype.Text.ToLower() + ".gif";
                    upFileUrl.Text = Server.UrlDecode(Sname);
                    upFileUrl.NavigateUrl = "~/student/download.aspx?id=" + LearnSite.Common.EnDeCode.Encrypt(retureUrl, "ls");
                }
            }
        }
        else
        {
            if (retureUrl != "")
            {
                upFileUrl.Visible = true;
                upFileType.Visible = true;
                PanelSubmittedWork.Visible = true;
                upFileType.ImageUrl = "~/images/filetype/" + LabelMfiletype.Text.ToLower() + ".gif";
                upFileUrl.Text = Server.UrlDecode(Sname);
                upFileUrl.NavigateUrl = "~/student/download.aspx?id=" + LearnSite.Common.EnDeCode.Encrypt(retureUrl, "ls");
            }
        }
        if (Wid != "")//判断有无作品提交
        {
            bool ischeck = ws.IsChecked(Int32.Parse(Wid));
            if (ischeck)//判断作品有无评价
            {
                ShowLockedSubmissionState();
            }
            else
            {
                if (LearnSite.Common.XmlHelp.GetWorkIpLimit())//判断有无进行IP限制
                {
                    if (Snum == SnumDone || isTeacher(Wid, Snum))
                    {
                        ShowResubmitState();
                    }
                    else
                    {
                        ShowIpBlockedState(SnumDone);
                    }
                }
                else
                {
                    ShowResubmitState();
                }
            }
        }
        else
        {
            LearnSite.BLL.Mission mbll = new LearnSite.BLL.Mission();
            string Wmsort = LabelMsort.Text;
            if (!LearnSite.Common.WordProcess.IsNum(Wmsort))
                return;

            // 只有闯关模式下才检查前序任务是否完成
            LearnSite.BLL.Room rbll = new LearnSite.BLL.Room();
            bool isPassMode = rbll.GetRpass(cook.Sgrade, cook.Sclass);

            bool canSubmit = true;
            if (isPassMode)
            {
                int minMsort = mbll.GetLastMaxMsort(Int32.Parse(Wcid), Int32.Parse(Wmsort));
                bool isExitFirstWork = ws.ExistsMyFirstWork(Int32.Parse(Wcid), Snum, minMsort);
                canSubmit = isExitFirstWork || minMsort == 0;
            }

            if (LearnSite.Common.XmlHelp.GetWorkIpLimit())//判断有无进行IP限制
            {
                if (SnumDone == "")
                {
                    if (canSubmit)
                    {
                        ShowReadyToSubmitState();
                    }
                    else
                    {
                        ShowPreviousWorkRequiredState();
                    }
                }
                else
                {
                    ShowIpBlockedState(SnumDone);
                }
            }
            else
            {
                if (canSubmit)
                {
                    ShowReadyToSubmitState();
                }
                else
                {
                    ShowPreviousWorkRequiredState();
                }
            }
        }
    }

    protected void GVgwork_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowIndex > -1)
        {
            HyperLink hl = (HyperLink)e.Row.FindControl("HyperLinkWurl");
            hl.NavigateUrl = "~/student/download.aspx?id=" + LearnSite.Common.EnDeCode.Encrypt(hl.ToolTip, "ls");
        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //当鼠标放上去的时候 先保存当前行的背景颜色 并给附一颜色 
            e.Row.Attributes.Add("onmouseover", "currentcolor=this.style.backgroundColor;this.style.backgroundColor='#E1E8E1',this.style.fontWeight='';");
            //当鼠标离开的时候 将背景颜色还原的以前的颜色 
            e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor=currentcolor,this.style.fontWeight='';");
            //单击行改变行背景颜色 
            e.Row.Attributes.Add("onclick", "this.style.backgroundColor='#D8E0D8'; this.style.color='buttontext';this.style.cursor='default';");
        }
    }
    protected void GVgwork_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string Wid = e.CommandArgument.ToString();
        int Wlscore = 0;
        if (e.CommandName == "A")
        {
            Wlscore = 10;
            updatelscore(Wid, Wlscore);
        }
        if (e.CommandName == "P")
        {
            Wlscore = 6;
            updatelscore(Wid, Wlscore);
        }
        if (e.CommandName == "E")
        {
            Wlscore = 2;
            updatelscore(Wid, Wlscore);
        }
    }

    private void updatelscore(string Wid, int Wlscore)
    {
        LearnSite.BLL.Works wbll = new LearnSite.BLL.Works();
        wbll.Updatelscore(Int32.Parse(Wid), Wlscore);
        System.Threading.Thread.Sleep(200);
        showgroupWork();
    }
    private void showgroupWork()
    {
        if (LabelMid.Text != "")
        {
            // 第 1 参传的是**该生自己的 Sid**（不是组号）。
            // Dal.Works.GetGroupWorks 会用这个 Sid 反查所属 Sgroup 值与该生的 Sgrade/Sclass，
            // 再做「Sgrade + Sclass + Sgroup」三收口：
            //   · 对老数据（Sgroup 存的是组长 Sid）成立
            //   · 对新数据（Sgroup 存的是组号 1..n）也成立
            // 早先 Dal 拿这个值直接去匹配 Sgroup 列，恒不相等 ⇒ 组长一个组员都看不到。
            int aaSid = cook.Sid;
            LearnSite.BLL.Works wbll = new LearnSite.BLL.Works();
            GVgwork.DataSource = wbll.GetGroupWorks(aaSid, Int32.Parse(LabelMid.Text));
            GVgwork.DataBind();
        }
    }
}
