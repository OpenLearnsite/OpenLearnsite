using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

public partial class Student_myinfo : System.Web.UI.Page
{
    LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
    // 「已学显分」：教师端开关控制已学学案的学习进度列显示作品分值（默认显示彩色进度块）
    private bool ShowScoreInProgress = false;
    // 「分数/等级」：开启时已学显分用等第（A/B/C…）代替分值
    private bool UseLevel = false;
    protected void Page_Load(object sender, EventArgs e)
    {
        // Handle logout action
        if (Request.QueryString["action"] == "logout")
        {
            if (LearnSite.Common.CookieHelp.IsStudentLogin())
            {
                string mysnum = cook.Snum;
                LearnSite.Common.App.AppUserRemove(mysnum);
            }
            LearnSite.Common.CookieHelp.ClearStudentCookies();
            Session.Abandon();
            Session.Clear();
            Response.Redirect("~/index.aspx", false);
            return;
        }

        if (LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            LearnSite.Common.CookieHelp.KickStudent();
            try
            {
                LearnSite.BLL.Room rbll = new LearnSite.BLL.Room();
                ShowScoreInProgress = rbll.IsRshowscore(cook.Sgrade, cook.Sclass);
                // 教师端「分数/等级」开关：已学显分时用等第代替分值
                UseLevel = rbll.GetRlevel(cook.Sgrade, cook.Sclass);
            }
            catch
            {
                ShowScoreInProgress = false;
                UseLevel = false;
            }
            if (!IsPostBack)
            {
                ShowStudent();
                ShowOnline();
                getoldCids();
                shownew();
                showold();
            }
        }
        else
        {
            LearnSite.Common.CookieHelp.JudgeStudentCookies();
        }
    }
    private void getoldCids()
    {
        int Cterm = cook.ThisTerm;
        int Cgrade = cook.Sgrade;
        string mysnum = cook.Snum;
        string mySid = cook.Sid.ToString();
        LearnSite.BLL.SurveyFeedback fbll = new LearnSite.BLL.SurveyFeedback();
        string fcids = fbll.ShowStuFeedbackCids(mysnum, Cterm, Cgrade);
        LearnSite.BLL.Works wbll = new LearnSite.BLL.Works();
        string wcids = wbll.ShowStuDoneWorkCids(mysnum, Cterm, Cgrade);
        LearnSite.BLL.TopicReply tbll = new LearnSite.BLL.TopicReply();
        string tcids = tbll.ShowStuDoneReplyCids(mysnum, Cterm, Cgrade);
        LearnSite.BLL.TxtFormBack mbll = new LearnSite.BLL.TxtFormBack();
        string mcids = mbll.ShowStuDoneBackCids(mysnum, Cterm, Cgrade);
        LearnSite.BLL.Solves vbll = new LearnSite.BLL.Solves();
        string vcids = vbll.ShowStuDoneSovleCids(mySid, Cterm.ToString(), Cgrade.ToString());

        string rrr = cook.Syear.ToString() + cook.Sgrade.ToString() + cook.Sclass.ToString();
        int simiSid = 0 - Int32.Parse(rrr);//将入学年度和班级号作为模拟学生的ID
        LearnSite.BLL.MenuWorks kbll = new LearnSite.BLL.MenuWorks();
        string kcids = kbll.readCids(simiSid);
        string rcids = kbll.readCids(Int32.Parse(mySid));//当前学生完成的阅读任务

        string allcids = "";
        if (wcids != "")
            allcids = allcids + wcids;
        if (fcids != "")
            allcids = allcids + fcids;
        if (tcids != "")
            allcids = allcids + tcids;
        if (mcids != "")
            allcids = allcids + mcids;
        if (vcids != "")
            allcids = allcids + vcids;
        if (kcids != "")
            allcids = allcids + kcids;
        if (rcids != "")
            allcids = allcids + rcids;


        LabelCids.Text = LearnSite.Common.WordProcess.SimpleWordsNew(allcids);
    }
    /// <summary>表现分值显示：正数带「+」号</summary>
    protected string FormatAttitude(object value)
    {
        if (value == null || value == DBNull.Value)
        {
            return "0";
        }
        int v = Convert.ToInt32(value);
        return v > 0 ? "+" + v : v.ToString();
    }

    /// <summary>表现分值颜色：非负为绿，负数为红</summary>
    protected string AttitudeCss(object value)
    {
        int v = (value == null || value == DBNull.Value) ? 0 : Convert.ToInt32(value);
        return v >= 0 ? "text-emerald-600" : "text-rose-500";
    }

    private void shownew()
    {
        int Cterm = Int32.Parse(LearnSite.Common.XmlHelp.GetTerm());
        string Cnum = cook.Snum;
        int Cgrade = cook.Sgrade;
        int Chid = cook.Rhid;
        LearnSite.BLL.Courses cs = new LearnSite.BLL.Courses();
        GridViewnewkc.DataSource = cs.ShowNewCourseNew(Cgrade, Cterm, Chid, LabelCids.Text);
        GridViewnewkc.DataBind();
    }
    private void showold()
    {
        if (LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            LearnSite.BLL.Courses cs = new LearnSite.BLL.Courses();
            GridViewdonekc.DataSource = cs.ShowDoneCourseNew(LabelCids.Text);
            GridViewdonekc.DataBind();
            BindComposedCourseSummary();
        }
    }
    protected void GridViewnewkc_RowDataBound(object sender, GridViewRowEventArgs e)
    {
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

    protected void GridViewnewkc_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridView theGrid = sender as GridView;  // refer to the GridView
        int newPageIndex = 0;

        if (-2 == e.NewPageIndex)
        { // when click the "GO" Button
            TextBox txtNewPageIndex = null;

            GridViewRow pagerRow = theGrid.BottomPagerRow;

            if (null != pagerRow)
            {
                txtNewPageIndex = pagerRow.FindControl("txtNewPageIndex") as TextBox;   // refer to the TextBox with the NewPageIndex value
            }

            if (null != txtNewPageIndex)
            {

                newPageIndex = int.Parse(txtNewPageIndex.Text) - 1; // get the NewPageIndex
            }
        }
        else
        {  // when click the first, last, previous and next Button
            newPageIndex = e.NewPageIndex;
        }

        // check to prevent form the NewPageIndex out of the range
        newPageIndex = newPageIndex < 0 ? 0 : newPageIndex;
        newPageIndex = newPageIndex >= theGrid.PageCount ? theGrid.PageCount - 1 : newPageIndex;
        theGrid.PageIndex = newPageIndex;
        shownew();
    }
    protected void GridViewdonekc_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridView theGrid = sender as GridView;  // refer to the GridView
        int newPageIndex = 0;

        if (-2 == e.NewPageIndex)
        { // when click the "GO" Button
            TextBox txtNewPageIndex = null;

            GridViewRow pagerRow = theGrid.BottomPagerRow;

            if (null != pagerRow)
            {
                txtNewPageIndex = pagerRow.FindControl("txtNewPageIndex") as TextBox;   // refer to the TextBox with the NewPageIndex value
            }

            if (null != txtNewPageIndex)
            {

                newPageIndex = int.Parse(txtNewPageIndex.Text) - 1; // get the NewPageIndex
            }
        }
        else
        {  // when click the first, last, previous and next Button
            newPageIndex = e.NewPageIndex;
        }

        // check to prevent form the NewPageIndex out of the range
        newPageIndex = newPageIndex < 0 ? 0 : newPageIndex;
        newPageIndex = newPageIndex >= theGrid.PageCount ? theGrid.PageCount - 1 : newPageIndex;
        theGrid.PageIndex = newPageIndex;
        showold();
    }
    protected void GridViewdonekc_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowIndex > -1)
        {
            DataKey datakey = GridViewdonekc.DataKeys[e.Row.RowIndex];
            string myCid = datakey[0].ToString();
            Literal ps = (Literal)e.Row.FindControl("Process");
            LearnSite.BLL.Courses cbll = new LearnSite.BLL.Courses();

            if (!String.IsNullOrEmpty(myCid))
            {
                AppendComposedProgress(ps, myCid);
                // 学习进度明细：数据收集（Ltype=40）取 QfData.Dscore，其它活动取 Works.Wscore
                DataTable dtProgress = cbll.WorkrecordDetail(myCid);
                int count = dtProgress.Rows.Count;
                if (count > 0)
                {
                    string psstr = "";
                    for (int i = 0; i < count; i++)
                    {
                        DataRow row = dtProgress.Rows[i];
                        int ltype = row["Ltype"] == DBNull.Value ? 0 : Convert.ToInt32(row["Ltype"]);
                        int full = row["FullScore"] == DBNull.Value ? 0 : Convert.ToInt32(row["FullScore"]);
                        bool submitted = (row["Submitted"] != DBNull.Value && Convert.ToInt32(row["Submitted"]) == 1)
                            || (row["Done"] != DBNull.Value && Convert.ToInt32(row["Done"]) == 1);
                        int s = -1;
                        bool ungraded = false;
                        if (submitted)
                        {
                            bool noScore = row["Score"] == DBNull.Value;
                            s = noScore ? 0 : Convert.ToInt32(row["Score"]);
                            // 已提交未评分：作品分 0（Wscore 默认 0），数据收集为 -1（QfData.Dscore 的 0 已是 F 等第）
                            ungraded = noScore || ((ltype == 40) ? (s < 0) : (s <= 0));
                        }

                        // 颜色口径：灰=未提交，绿=已提交未评分，蓝=已评分/优秀，紫=收藏或数据收集满分
                        string bg = "#E8E8E8";
                        string tip = "未提交";
                        if (submitted)
                        {
                            bg = "#B4E7B4";
                            tip = "已提交未评分";
                            if (!ungraded)
                            {
                                if (ltype == 40)
                                {
                                    // 数据收集：分值来自 QfData.Dscore，满分取 QfTask.Qfull
                                    if (s > 0)
                                    {
                                        bg = (full > 0 && s >= full) ? "#A894DC" : "#5EA2EC";
                                        tip = "数据收集 " + s + " 分" + (full > 0 ? "（满分 " + full + "）" : "");
                                    }
                                }
                                else if (s == 12)
                                {
                                    bg = "#A894DC";
                                    tip = "收藏";
                                }
                                else if (s == 10)
                                {
                                    bg = "#5EA2EC";
                                    tip = "优秀";
                                }
                                else if (s > 0)
                                {
                                    bg = "#5EA2EC";
                                    tip = "已完成 " + s + " 分";
                                }
                            }
                        }

                        // 已学显分：块内直接显示分值（未提交和已提交未评分均显示「—」，但保留各自背景色）；教师端「分数/等级」开启时改用等第
                        string text = "";
                        if (ShowScoreInProgress)
                        {
                            if (!submitted || ungraded)
                            {
                                text = "—";
                            }
                            else if (UseLevel)
                            {
                                text = ltype == 40 ? LearnSite.BLL.QfData.ScoreGradeText(s) : WorkScoreToGrade(s);
                            }
                            else
                            {
                                text = s.ToString();
                            }
                        }
                        psstr = psstr + "<span style='display:inline-block;background-color:" + bg
                            + ";height:20px;min-width:20px;padding:0 4px;line-height:20px;margin:1px;text-align:center;border-radius:999px;font-size:12px;font-weight:700;color:#334155;' title='"
                            + HttpUtility.HtmlEncode(tip) + "'>" + text + "</span>";
                    }
                    ps.Text = ps.Text + psstr;
                }
            }
        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //当鼠标放上去的时候 先保存当前行的背景颜色 并给附一颜色 
            e.Row.Attributes.Add("onmouseover", "currentcolor=this.style.backgroundColor;this.style.backgroundColor='transparent',this.style.fontWeight='';");
            //当鼠标离开的时候 将背景颜色还原的以前的颜色 
            e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor=currentcolor,this.style.fontWeight='';");
        }
    }

    /// <summary>
    /// 作品得分转等第（与 student/mywork.aspx 口径一致）：
    /// 12=G、10=A、8=B、6=C、4=D、2=E、0=O，其它分值原样显示
    /// </summary>
    private static string WorkScoreToGrade(int score)
    {
        switch (score)
        {
            case 12: return "G";
            case 10: return "A";
            case 8: return "B";
            case 6: return "C";
            case 4: return "D";
            case 2: return "E";
            case 0: return "O";
            default: return score.ToString();
        }
    }

    private void AppendComposedProgress(Literal target, string cidText)
    {
        int cid;
        if (target == null || !Int32.TryParse(cidText, out cid))
        {
            return;
        }

        List<LearnSite.Common.AIActivityPlanComposedRuntimeBlockSummary> summaries = LoadComposedSummaries(cid);
        if (summaries == null || summaries.Count == 0)
        {
            return;
        }

        List<string> items = new List<string>();
        for (int i = 0; i < summaries.Count; i++)
        {
            LearnSite.Common.AIActivityPlanComposedRuntimeBlockSummary summary = summaries[i];
            string color = "#E8E8E8";
            string title = "待发布";
            if (summary.CompletionState == "completed")
            {
                color = "#B4E7B4";
                title = "已完成";
            }
            else if (summary.CompletionState == "incomplete")
            {
                color = "#FDE68A";
                title = "待完成";
            }

            items.Add("<span style='display:inline-block;background-color:" + color + ";height:20px;min-width:28px;padding:0 4px;line-height:20px;margin:1px;text-align:center;border-radius:999px;' title='整课第" + summary.Sort.ToString() + "环 " + HttpUtility.HtmlEncode(summary.Title ?? string.Empty) + " " + title + "'>" + summary.Sort.ToString() + "</span>");
        }

        target.Text = "<div style='margin-bottom:6px;color:#475569;font-size:12px;font-weight:700;'>整课环节</div>" + string.Join(string.Empty, items.ToArray());
    }

    private void BindComposedCourseSummary()
    {
        if (!LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            PanelComposedCourseSummary.Visible = false;
            LiteralComposedCourseSummary.Text = string.Empty;
            return;
        }

        LearnSite.BLL.Courses cbll = new LearnSite.BLL.Courses();
        System.Text.StringBuilder html = new System.Text.StringBuilder();
        for (int i = 0; i < GridViewdonekc.Rows.Count; i++)
        {
            DataKey key = GridViewdonekc.DataKeys[i];
            if (key == null)
            {
                continue;
            }

            int cid;
            if (!Int32.TryParse(key[0].ToString(), out cid))
            {
                continue;
            }

            LearnSite.Model.Courses course = cbll.GetModel(cid);
            List<LearnSite.Common.AIActivityPlanComposedRuntimeBlockSummary> summaries = LoadComposedSummaries(cid);
            if (course == null || summaries == null || summaries.Count == 0)
            {
                continue;
            }

            int completed = 0;
            for (int j = 0; j < summaries.Count; j++)
            {
                if (summaries[j] != null && summaries[j].CompletionState == "completed")
                {
                    completed++;
                }
            }

            html.Append("<div style='margin-bottom:8px;'><strong>");
            html.Append(HttpUtility.HtmlEncode(course.Ctitle));
            html.Append("</strong>：已完成 ");
            html.Append(completed.ToString());
            html.Append("/");
            html.Append(summaries.Count.ToString());
            html.Append(" 个整课环节</div>");
        }

        PanelComposedCourseSummary.Visible = html.Length > 0;
        LiteralComposedCourseSummary.Text = html.ToString();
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
        int sid = cook.Sid;
        return LearnSite.Common.AIActivityPlanComposedRuntimeHelper.LoadPublishedCourseSummaries(
            cid,
            courseModel.Chid.Value,
            lid => lbll.GetModel(lid),
            lid => kbll.GetModelme(sid, lid),
            missionId => wbll.WorkPass(sid, missionId));
    }
    private void ShowOnline()
    {
        DateTime today=DateTime.Now;
        int Qyear=today.Year;
        int Qmonth=today.Month;
        int Qday=today.Day;

        LearnSite.BLL.Signin sg = new LearnSite.BLL.Signin();
        DataListonline.DataSource = sg.OnlineToday(cook.Sgrade, cook.Sclass, Qyear, Qmonth, Qday);
        DataListonline.DataBind();
    }

    private void ShowStudent()
    {
        string mysnum = cook.Snum;
        int mySid = cook.Sid;
        snum.Text = mysnum;
        string Sgrade = cook.Sgrade.ToString();
        string Sclass = cook.Sclass.ToString();
        sclass.Text = Sgrade + "." + Sclass + "班";
        sname.Text = Server.UrlDecode(cook.Sname);

        // 获取当天表现分
        LearnSite.BLL.Signin sgll = new LearnSite.BLL.Signin();
        int todayAttitude = sgll.GetTodayAttitudeBySnum(mysnum);
        lblTodayAttitude.Text = todayAttitude.ToString();

        // 积分：仅当积分系统开放且本班教师在上课页开启「我的积分」时显示
        bool showPoint = false;
        int pointBalance = 0;
        try
        {
            if (LearnSite.Common.PointEngine.BoolCfg("EnablePoints", true))
            {
                LearnSite.Model.Room room = new LearnSite.BLL.Room().GetModel(cook.Sgrade, cook.Sclass);
                if (room != null && room.Rpointmine)
                {
                    pointBalance = LearnSite.Common.PointEngine.Balance(cook.Sid);
                    showPoint = true;
                }
            }
        }
        catch
        {
            showPoint = false;
        }
        PlacePoint.Visible = showPoint;
        lblPoint.Text = pointBalance.ToString();

        // 获取最近五条表现评语（评语、分值、日期、时间，按时间倒序）
        DataTable noteTable = sgll.GetLatestAttitudeNotes(mysnum, 5);
        // 导入类评语只显示导入表里的「评语名称」；没有评语名称时统一显示「老师统一评价」
        foreach (DataRow noteRow in noteTable.Rows)
        {
            if (noteRow["Source"] != DBNull.Value && noteRow["Source"].ToString() == "导入")
            {
                string rawNote = noteRow["Note"].ToString();
                int lp = rawNote.IndexOf('（');
                int rp = rawNote.LastIndexOf('）');
                string reason = (lp >= 0 && rp > lp) ? rawNote.Substring(lp + 1, rp - lp - 1).Trim() : "";
                noteRow["Note"] = reason == "" ? "老师统一评价" : reason;
            }
        }
        RptAttitudeNotes.DataSource = noteTable;
        RptAttitudeNotes.DataBind();
        PanelNoAttitudeNote.Visible = noteTable.Rows.Count == 0;

        // 从数据库实时获取最新学分和表现分
        int creditScore = 0;//学分等级提示按 13 项原始分之和（GetCreditTotal 的 Credit）除以 3 计算
        LearnSite.BLL.Students dbll = new LearnSite.BLL.Students();
        DataSet ds = dbll.GetList("Sid=" + mySid);
        if (ds != null && ds.Tables[0].Rows.Count > 0)
        {
            DataRow dr = ds.Tables[0].Rows[0];
            int dbSscore = dr["Sscore"] != DBNull.Value ? Convert.ToInt32(dr["Sscore"]) : 0;
            int dbSattitude = dr["Sattitude"] != DBNull.Value ? Convert.ToInt32(dr["Sattitude"]) : 0;

            // 学分、总分与 pingjia/pingjia.aspx 保持一致：
            // 学分 = 13 项原始分之和（不含表现、签到），总分 = Sallscore（教师权重折算的百分制）
            DataTable dtCredit = dbll.GetCreditTotal(mySid);
            if (dtCredit != null && dtCredit.Rows.Count > 0)
            {
                creditScore = Convert.ToInt32(dtCredit.Rows[0]["Credit"]);
                sscore.Text = creditScore.ToString();
                lblTotalScore.Text = Convert.ToInt32(dtCredit.Rows[0]["Total"]).ToString();
            }
            else
            {
                creditScore = dbSscore;
                sscore.Text = dbSscore.ToString();
                lblTotalScore.Text = "0";
            }
            sattitude.Text = dbSattitude.ToString();

            // 更新Cook对象中的分数并重新写入Cookie
            cook.Sscore = dbSscore;
            cook.Sattitude = dbSattitude;

            // 重新写入Cookie
            System.Web.HttpCookie StuCookie = new System.Web.HttpCookie(LearnSite.Common.CookieHelp.stuCookieNname);
            StuCookie.Value = cook.ToStr();
            string str = LearnSite.Common.XmlHelp.GetStudentCookiesPeriod();
            if (str == "1")
            {
                StuCookie.Expires = DateTime.Now.AddHours(1);
            }
            else if (str == "2")
            {
                StuCookie.Expires = DateTime.Now.AddHours(2);
            }
            else if (str == "3")
            {
                StuCookie.Expires = DateTime.Now.AddHours(3);
            }
            else if (str == "4")
            {
                StuCookie.Expires = DateTime.Now.AddHours(12);
            }
            else if (str == "5")
            {
                StuCookie.Expires = DateTime.Now.AddDays(1);
            }
            StuCookie.Path = "/";
            StuCookie.HttpOnly = true;
            StuCookie.Secure = Request.IsSecureConnection;
            Response.AppendCookie(StuCookie);
        }
        else
        {
            // 如果数据库查询失败，使用Cookie中的值
            creditScore = cook.Sscore;
            sscore.Text = cook.Sscore.ToString();
            sattitude.Text = cook.Sattitude.ToString();
        }

        string ssex = Server.UrlDecode(cook.Sex);
        int Sterm = cook.ThisTerm;
        LearnSite.BLL.Works wbll = new LearnSite.BLL.Works();
        string[] tem = wbll.ShowLastWorkSelf(mySid);//2012-12-14修
        string mywid = tem[0];
        string myself = tem[1];
        if (mywid != "" && myself != "")
        {
            LabelWself.Text = HttpUtility.HtmlDecode(myself);
            Hlwork.NavigateUrl = "javascript:showWorkModal('" + mywid + "');";
            Hlwork.Visible = true;
        }
        else
        {
            Hlwork.Visible = false;
        }
        int Sgroup = dbll.GetSgroup(mySid);
        string Sgtitle = dbll.GetMySgtitle(mySid);//根据自己的组号，获取小组名称
        Labelteam.Text = dbll.GroupTeam(cook.Sgrade, cook.Sclass, Sgroup);

        // 获取学生座位信息
        string mySeat = dbll.GetActualSeat(cook.Snum);
        if (string.IsNullOrEmpty(mySeat))
        {
            // 如果没有固定座位，尝试获取当天签到机号
            mySeat = dbll.GetTodayMachine(cook.Snum);
        }
        Labelseat.Text = mySeat;

        if (Sgtitle != "")
        {
            HLgroup.Text = Server.UrlDecode(Sgtitle);
            HLgroup.NavigateUrl = "javascript:showGroupModal();";
        }
        else
        {
            HLgroup.Text = "申请组队";
            HLgroup.NavigateUrl = "javascript:showGroupModal();";
        }
        string murl = LearnSite.Common.Photo.GetStudentPhotoUrl(snum.Text, ssex);
        Imageface.ImageUrl = murl + "?temp=" + DateTime.Now.Millisecond.ToString();

        LearnSite.BLL.GroupWork gwbll = new LearnSite.BLL.GroupWork();
        int groupscore = gwbll.GetGscoreAll(Sgroup, Int32.Parse(Sgrade), Int32.Parse(Sclass), Sterm);
        string myrank = Server.UrlDecode(cook.RankImage);
        string grouprank = LearnSite.Common.Rank.RankImage(groupscore, false);
        LabelRank.Text = myrank + "<br/>" + grouprank;
        string mytip = "你的学分等级为：" + creditScore / 3 + "级";
        string grouptip = "你的小组等级为：" + groupscore / 3 + "级";
        LabelRank.ToolTip = mytip + " \r " + grouptip;//tooltip换行原来是\r
    }
    protected void DataListonline_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        string sleader = ((Label)e.Item.FindControl("LabelSleader")).Text.ToLower();
        string sgroup = ((Label)e.Item.FindControl("LabelSgroup")).Text;
        string qnum = ((Label)e.Item.FindControl("LabelQnum")).Text;
        HyperLink hl = (HyperLink)e.Item.FindControl("HyperQname");
        hl.NavigateUrl = "javascript:showPortfolioModal('" + qnum + "');"; //本学期作品浏览 Modal 
        string vpath = "~/images/gcard.gif";
        Image imga = new Image();
        imga = (Image)e.Item.FindControl("Imageflag");
        if (sleader == "true")
        {
            vpath = "~/images/gflag.gif";//如果是组长的话,换图标
            imga.ToolTip = sgroup + "小组组长";
        }
        else
        {
            if (sgroup == "")
            {
                imga.ToolTip = "未分组";
                vpath = "~/images/ncard.gif";//如果未分组,换图标
            }
            else
            {
                imga.ToolTip = sgroup + "小组成员";
            }
        }
        imga.ImageUrl = vpath + "?temp=" + DateTime.Now.Millisecond.ToString();
    }
}
