using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Teacher_workcheck : System.Web.UI.Page
{
    /// <summary>当前正在批阅的数据收集表 Qid（0 表示当前活动不是收集表）</summary>
    private int _qfQid;

    /// <summary>活动下拉里收集表项的取值前缀，例如 qf:12</summary>
    private const string QfValuePrefix = "qf:";

    /// <summary>当前选中的是不是数据收集表；是则返回其 Qid，否则返回 0</summary>
    private int SelectedQfQid
    {
        get
        {
            string value = DDLmid.SelectedValue;
            if (string.IsNullOrEmpty(value) || !value.StartsWith(QfValuePrefix, StringComparison.OrdinalIgnoreCase))
                return 0;
            int qid;
            return int.TryParse(value.Substring(QfValuePrefix.Length), out qid) ? qid : 0;
        }
    }

    /// <summary>当前选中的普通活动 Mid；收集表或无效值返回 0</summary>
    private int SelectedMid
    {
        get
        {
            int mid;
            return int.TryParse(DDLmid.SelectedValue, out mid) ? mid : 0;
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        if (!IsPostBack)
        {
            BtnWp.Attributes["OnClick"] = "return confirm('您确定要将本活动作品一键设置为未评吗？');";
            Btnreturn.Attributes.Add("onclick", "window.opener=null;window.open('','_self'); window.close()");
            if (Request.Cookies[LearnSite.Common.CookieHelp.teaCookieNname] != null)
            {
                if (Request.QueryString["grade"] != null  && Request.QueryString["cid"] != null)
                {
                    ShowCid();
                    ShowWorks();
                }
            }
        }
    }

    private void ShowCid()
    {
        Labelshow.Text = Request.QueryString["grade"].ToString() + "年级";
        Labeltxt.Text = "班---作品展示";
        int Sgrade = Int32.Parse(Request.QueryString["grade"].ToString());
        string myCid = Request.QueryString["cid"].ToString();//直接url传递
        string cterm = LearnSite.Common.XmlHelp.GetTerm();

        LearnSite.BLL.Room rm = new LearnSite.BLL.Room();
        DDLclass.DataSource = rm.GetLimitClass(Sgrade);
        DDLclass.DataTextField = "Rclass";
        DDLclass.DataValueField = "Rclass";
        DDLclass.DataBind();

        LearnSite.BLL.Courses cbll = new LearnSite.BLL.Courses();
        Labeltitle.Text = cbll.GetTitle(Int32.Parse(myCid));
        ShowUploadMsort();
    }
    private void ShowUploadMsort()
    {
        string dcid = Request.QueryString["cid"].ToString();//直接url传递
        if (dcid != "")
        {
            int cid = Int32.Parse(dcid);
            LearnSite.BLL.Mission bll = new LearnSite.BLL.Mission();
            DDLmid.DataSource = bll.GetUploadMidMtitle(cid);
            DDLmid.DataTextField = "Mstitle";
            DDLmid.DataValueField = "Mid";
            DDLmid.DataBind();
            AppendQfTasks(cid);
        }
    }

    /// <summary>
    /// 把本学案的数据收集表追加到「活动选择」末尾，取值形如 qf:12。
    /// 收集表不是 Mission（ListMenu.Ltype=40，Lxid=Qid），所以单独追加，不能混进 Mid。
    /// </summary>
    private void AppendQfTasks(int cid)
    {
        try
        {
            DataSet ds = new LearnSite.BLL.QfTask().GetListByCid(cid);
            if (ds == null || ds.Tables.Count == 0)
                return;

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                int qid;
                if (!int.TryParse(Convert.ToString(row["Qid"]), out qid) || qid <= 0)
                    continue;

                string value = QfValuePrefix + qid;
                bool exists = false;
                foreach (ListItem item in DDLmid.Items)
                {
                    if (string.Equals(item.Value, value, StringComparison.OrdinalIgnoreCase))
                    {
                        exists = true;
                        break;
                    }
                }
                if (exists)
                    continue;

                DDLmid.Items.Add(new ListItem(
                    "📋 " + Convert.ToString(row["Qtitle"]) + "（数据收集表）", value));
            }
        }
        catch
        {
            // 老库没有 QfTask 表时忽略，不影响作品批改
        }
    }

    private void ShowDoneWorks()
    {
        if (SelectedQfQid > 0)
            return;

        int Sgrade = Int32.Parse(Request.QueryString["grade"].ToString());
        int Sclass = Int32.Parse(DDLclass.SelectedValue);
        int Wmid = Int32.Parse(DDLmid.SelectedValue);
        string mySort = RBsort.SelectedValue;
        LearnSite.BLL.Works wbll = new LearnSite.BLL.Works();
        DataTable dt = wbll.ShowClassWorksBySort(Sgrade, Sclass, Wmid, mySort);

        // 优先从 Signin 表获取当天签到的机号，没有签到记录则使用 Students 表中的 Sseat 字段
        if (dt != null && dt.Columns.Count > 0 && dt.Rows.Count > 0)
        {
            LearnSite.BLL.Students sbll = new LearnSite.BLL.Students();
            foreach (DataRow row in dt.Rows)
            {
                string snum = row["Wnum"].ToString();
                // 优先从 Signin 表获取当天签到的机号
                string todayMachine = sbll.GetTodayMachine(snum);
                if (!string.IsNullOrEmpty(todayMachine) && todayMachine != "-")
                {
                    // 使用当天签到的机号（可能已换座位）
                    row["Sseat"] = todayMachine;
    }
                // 如果没有签到记录，保持 Students 表中的 Sseat 字段不变
            }
        }

        DataListworks.DataSource = dt;
        DataListworks.DataBind();//Wid,Sname,Wurl,Wvote,Wscore,Qwork,Wcheck,Sseat
    }
    /// <summary>
    /// 
    /// </summary>
    private void ShowWorks()
    {
        // 数据收集表走独立的分支：作品表里没有它的提交记录
        int qid = SelectedQfQid;
        if (qid > 0)
        {
            ShowQfWorks(qid);
            return;
        }
        ResetWorksMode();

        if (Request.QueryString["grade"] != null )
        {
            int Sgrade = Int32.Parse(Request.QueryString["grade"].ToString());
            int Sclass = Int32.Parse(DDLclass.SelectedValue);
            LearnSite.BLL.Students sbll = new LearnSite.BLL.Students();
            int Syear = sbll.GetYear(Sgrade, Sclass);
            string myCid = Request.QueryString["cid"].ToString();//直接url传递
            if (myCid != "" )
            {
                if (SelectedMid > 0 && DDLmid.Items.Count > 0)
                {
                    int Wmid = SelectedMid;
                    LearnSite.BLL.Works wbll = new LearnSite.BLL.Works();
                    ShowDoneWorks(); //独立出来方便刷新                   
                    Labelcounts.Text = DataListworks.Items.Count.ToString();

                    // 获取未提交作品的学生列表
                    DataSet dsNoworks = wbll.ShowTodayNotWorks(Syear, Sgrade, Sclass, Wmid);

                    // 优先从 Signin 表获取当天签到的机号，没有签到记录则使用 Students 表中的 Sseat 字段
                    if (dsNoworks != null && dsNoworks.Tables.Count > 0 && dsNoworks.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow row in dsNoworks.Tables[0].Rows)
                        {
                            string snum = row["Snum"].ToString();
                            // 优先从 Signin 表获取当天签到的机号
                            string todayMachine = sbll.GetTodayMachine(snum);
                            if (!string.IsNullOrEmpty(todayMachine) && todayMachine != "-")
                            {
                                // 使用当天签到的机号（可能已换座位）
                                row["Sseat"] = todayMachine;
                            }
                            // 如果没有签到记录，保持 Students 表中的 Sseat 字段不变
                        }
                    }

                    DataListNoworks.DataSource = dsNoworks;
                    DataListNoworks.DataBind();

                    Labelmsg.Text = CalculateScores();
                    LearnSite.BLL.Mission mbll = new LearnSite.BLL.Mission();
                    string Mfiletype = mbll.GetMfiletype(Wmid).ToLower();
                    showGroup();//显示小组作品
                    HLautoplay.Visible = false;
                    if (!string.IsNullOrEmpty(Mfiletype))
                    {
                        ImageType.Visible = true;
                        ImageType.ImageUrl = "~/images/filetype/" + Mfiletype + ".gif";
                        string urlstr = Sgrade.ToString() + "&sc=" + Sclass.ToString() + "&ci=" + myCid + "&mi=" + Wmid.ToString() + "&ty=" + Mfiletype;
                        HLautoplay.Visible = true;
                        HLautoplay.NavigateUrl = "~/teacher/circleshow.aspx?sg=" + urlstr;
                        HLautoplay.ImageUrl = "~/images/flashauto.png";
                        if (Mfiletype == "py" || Mfiletype == "ware")
                        {
                            BtnCheck.Visible = true;
                        }
                        else
                        {
                            BtnCheck.Visible = false;
                        }
                    }
                    else
                    {
                        HLautoplay.Visible = false;
                        HLgroupplay.Visible = false;
                    }
                }
            }
            else
            {
                Labelmsg.Text = "没找到发布的学案和活动！";
                ImageType.Visible = false;
            }
        }
    }
    // ══════════════ v50：个人卡片上的「环节自评分」 ══════════════
    //
    // 卡片上原来只有三个数：票数 / 互评 / 组评。用户要求再增加一项**环节自评分**，
    // 但**按 B 方案**：只在「本环节确实开了自评」时才显示 ——
    // 作品环节大多没配自评（如六6班「变式挑战」`GaugeTask` 里压根没有这一行），
    // 无条件加第 4 个数会得到一整片「—」，纯噪声。
    //
    // 自评的口径与 gaugesum 完全一致，所以直接复用 GaugeCidReport：
    //   自评 = GaugeFeedback(Frole=0, Flid=环节, Fnum=学号)，满分 = 条目数 × 3
    //   → UnitSubjectRate(Self, 学号, 环节Lid) 就是那个百分数。
    // 活动（Mission.Mid）↔ 学案环节（ListMenu.Lid）的对应关系看 `ListMenu.Lxid`，
    // 已由 GaugeUnitInfo.Lxid 带出来，不用另外查库。

    /// <summary>本页评价数据快照（懒加载：一次请求只取一次，不管卡片渲染多少轮）</summary>
    private LearnSite.BLL.GaugeCidReport _rep;
    private bool _repTried;

    /// <summary>当前活动对应的环节 Lid；-1 = 还没算过，0 = 算过但没找到</summary>
    private int _unitLid = -1;

    private LearnSite.BLL.GaugeCidReport Rep
    {
        get
        {
            if (!_repTried)
            {
                _repTried = true;
                int cid, grade, klass;
                Int32.TryParse(Request.QueryString["cid"], out cid);
                Int32.TryParse(Request.QueryString["grade"], out grade);
                Int32.TryParse(DDLclass.SelectedValue, out klass);
                if (cid > 0)
                {
                    try { _rep = LearnSite.BLL.GaugeCidReport.Load(cid, grade, klass); }
                    catch { _rep = null; }   // 老库缺列等异常一律降级为"不显示自评"，别把批改页整个搞崩
                }
            }
            return _rep;
        }
    }

    /// <summary>当前活动（DDLmid）对应的学案环节；对应不上返回 null</summary>
    private LearnSite.BLL.GaugeUnitInfo CurrentUnit()
    {
        LearnSite.BLL.GaugeCidReport r = Rep;
        if (r == null) { return null; }
        if (_unitLid < 0)
        {
            _unitLid = 0;
            int mid;
            Int32.TryParse(DDLmid.SelectedValue, out mid);
            if (mid > 0)
            {
                foreach (LearnSite.BLL.GaugeUnitInfo u in r.UnitList)
                {
                    if (u.Lxid == mid) { _unitLid = u.Lid; break; }
                }
            }
        }
        return _unitLid > 0 ? r.FindUnit(_unitLid) : null;
    }

    protected void DataListworks_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        HyperLink hl = new HyperLink();
        hl = (HyperLink)e.Item.FindControl("HyperLink1");
        string Wurl = ((Label)e.Item.FindControl("Labelurl")).Text;
        hl.NavigateUrl = "~/student/download.aspx?id=" + LearnSite.Common.EnDeCode.Encrypt(Wurl , "ls");

        // 在线 Office 作品：点学生名字直接进只读预览，而不是下载
        if (Wurl != null && Wurl.IndexOf("/vibeoffice/api/file.aspx", StringComparison.OrdinalIgnoreCase) >= 0)
        {
            int q = Wurl.IndexOf('?');
            if (q > 0)
            {
                System.Collections.Specialized.NameValueCollection nv = System.Web.HttpUtility.ParseQueryString(Wurl.Substring(q));
                string vlid = nv["lid"];
                string vnum = nv["num"];
                string vgid = nv["gid"];
                if (!string.IsNullOrEmpty(vlid) && !string.IsNullOrEmpty(vnum))
                {
                    hl.NavigateUrl = "~/vibeoffice/open.aspx?lid=" + System.Web.HttpUtility.UrlEncode(vlid)
                        + "&num=" + System.Web.HttpUtility.UrlEncode(vnum);
                    hl.ToolTip = "在线预览该学生的 Office 作品";
                }
                else if (!string.IsNullOrEmpty(vlid) && !string.IsNullOrEmpty(vgid))
                {
                    hl.NavigateUrl = "~/vibeoffice/open.aspx?lid=" + System.Web.HttpUtility.UrlEncode(vlid)
                        + "&gid=" + System.Web.HttpUtility.UrlEncode(vgid) + "&score=1";
                    hl.ToolTip = "在线预览该小组评分时的作品版本";
                }
            }
        }

        bool gflash = ((CheckBox)e.Item.FindControl("Checkwflash")).Checked;
        bool gerror = ((CheckBox)e.Item.FindControl("Checkwerror")).Checked;
        string gemotion = ((Label)e.Item.FindControl("Labelwlemotion")).Text;
        if (gemotion == "1")
        {
            hl.BackColor = System.Drawing.Color.DarkSeaGreen;
            hl.ForeColor = System.Drawing.Color.White;
        }
        HyperLink hlf = new HyperLink();
        hlf = (HyperLink)e.Item.FindControl("Hlflash");
        if (gflash)//有转换，显示
        {
            string furl = LearnSite.Common.WordProcess.SwfName(Wurl);
            hlf.NavigateUrl = "~/student/download.aspx?id=" + LearnSite.Common.EnDeCode.Encrypt(furl + "&True", "ls");
            hlf.Visible = true;
            if (gerror)
            {
                hlf.Enabled = false;
                hlf.ImageUrl = "~/images/flasherror.png";
                hlf.ToolTip = "文档转换异常！";
            }
        }
        else
        {
            hlf.Visible = false;
        }

        Label ls = new Label();
        ls = (Label)e.Item.FindControl("Labelscore");
        int Wscore = Int32.Parse(ls.Text);
        if (Wscore == 2 || Wscore == 1)
            ((LinkButton)e.Item.FindControl("LE")).CssClass += " wscored-active";
        if (Wscore == 4 || Wscore == 3)
            ((LinkButton)e.Item.FindControl("LD")).CssClass += " wscored-active";
        if (Wscore == 6 || Wscore == 5)
            ((LinkButton)e.Item.FindControl("LC")).CssClass += " wscored-active";
        if (Wscore == 8 || Wscore == 7)
            ((LinkButton)e.Item.FindControl("LB")).CssClass += " wscored-active";
        if (Wscore == 10 || Wscore == 9)
            ((LinkButton)e.Item.FindControl("LA")).CssClass += " wscored-active";
        if (Wscore == 12)
            ((LinkButton)e.Item.FindControl("LG")).CssClass += " wscored-active";

        // v50：第 4 个数 = 环节自评分。**只在开了自评的环节才显示**（B 方案）。
        //   环节没开自评 → 整块不显示（连「—」都不给，避免一排噪声）。
        //   开了自评但该生没填 → 显示「自评 —」，这是有意义的信息（就是没做）。
        Label lse = (Label)e.Item.FindControl("Labelself");
        if (lse != null)
        {
            LearnSite.BLL.GaugeUnitInfo su = CurrentUnit();
            DataRowView drv = e.Item.DataItem as DataRowView;
            string snum = drv == null ? "" : Convert.ToString(drv["Wnum"]).Trim();
            if (su != null && su.Tself)
            {
                lse.Visible = true;
                double? sr = Rep == null ? null : Rep.UnitSubjectRate(Rep.Self, snum, su.Lid);
                if (sr.HasValue)
                {
                    lse.Text = "自评 " + sr.Value.ToString("0") + "%";
                    lse.ToolTip = "环节自评分：该生在本环节的自评折算率 "
                        + sr.Value.ToString("0.0") + "%（满分 = " + su.SelfItemCount + " 条 × "
                        + LearnSite.Common.GaugeItems.LevelMax + " = "
                        + (su.SelfItemCount * LearnSite.Common.GaugeItems.LevelMax) + " 分）";
                }
                else
                {
                    lse.Text = "自评 —";
                    lse.ToolTip = "本环节开了自评，但该生还没提交";
                }
            }
        }
    }
    protected void DataListworks_ItemCommand(object source, DataListCommandEventArgs e)
    {
        int Wscore = 0;
        int Wid = Int32.Parse(DataListworks.DataKeys[e.Item.ItemIndex].ToString());
        LearnSite.BLL.Works ws = new LearnSite.BLL.Works();
        if (e.CommandName == "G")
        {
            Wscore = 12;
        }
        if (e.CommandName == "A")
        {
            Wscore = 10;
        }
        if (e.CommandName == "B")
        {
            Wscore = 8;
        }
        if (e.CommandName == "C")
        {
            Wscore = 6;
        }
        if (e.CommandName == "D")
        {
            Wscore = 4;
        }
        if (e.CommandName == "E")
        {
            Wscore = 2;
        }
        ws.ScoreWork(Wid, Wscore);
        LearnSite.Common.CoopScore.ScoreByWid(Wid, Wscore);
        System.Threading.Thread.Sleep(200);
        ShowDoneWorks();
    }
    protected void BtnA_Click(object sender, EventArgs e)
    {
        QuickSetScore("A");
        ShowDoneWorks();
    }
    protected void BtnB_Click(object sender, EventArgs e)
    {
        QuickSetScore("B");
        ShowDoneWorks();
    }
    private void QuickSetScore(string ape)
    {
        if (SelectedQfQid > 0)
            return;

        if (Request.QueryString["grade"] != null )
        {
            if (Request.QueryString["cid"] != "")
            {
                if (DDLmid.SelectedValue != "")
                {
                    int Sgrade = Int32.Parse(Request.QueryString["grade"].ToString());
                    int Sclass = Int32.Parse(DDLclass.SelectedValue);
                    int Wcid = Int32.Parse(Request.QueryString["cid"].ToString());//直接url传递);
                    int Wmid = Int32.Parse(DDLmid.SelectedValue);
                    LearnSite.BLL.Works wbll = new LearnSite.BLL.Works();
                    switch (ape)
                    {
                        case "A":
                            wbll.WorkSetScore(Wcid, Sgrade, Sclass, Wmid, 10);//将本班该活动未评作品全评为A
                            break;
                        case "B":
                            wbll.WorkSetScore(Wcid, Sgrade, Sclass, Wmid, 8);//将本班该活动未评作品全评为B
                            break;
                        case "K":
                            wbll.WorkSetScore(Wcid, Sgrade, Sclass, Wmid, 0);//将本班该活动未评作品全评为0
                            break;
                        case "Check":
                            wbll.WorkSetWcheckClass(Wmid, Sgrade, Sclass);//将该活动已得分标志全评
                            break;
                        case "W":
                            wbll.WorkSetNoneWcheck(Wcid, Sgrade, Sclass, Wmid);//将本班该活动为未评作品
                            break;   
                    }
                }
            }
        }
    }

    protected void DDLmid_SelectedIndexChanged(object sender, EventArgs e)
    {
        ShowWorks();
    }
    protected void CB_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox chk = sender as CheckBox;
        //取得当前被选中项的索引  
        int index = (chk.NamingContainer as DataListItem).ItemIndex;
        //取得当前选中项中的某个值，最好找ID。
        Label lbl = this.DataListworks.Items[index].FindControl("Labelwid") as Label;
        LearnSite.BLL.Works wbll = new LearnSite.BLL.Works();
        int wid = Int32.Parse(lbl.Text);
        wbll.CancleScoreWork(wid, chk.Checked);
        LearnSite.Common.CoopScore.CancelByWid(wid, chk.Checked);
        System.Threading.Thread.Sleep(200);
        ShowDoneWorks();
    }
    /// <summary>
    /// 等级分布统计，返回分布值
    /// </summary>
    private string CalculateScores()
    {
        int gc = 0;
        int ac = 0;
        int bc = 0;
        int cc = 0;
        int dc = 0;
        int ec = 0;
        int score = 0;
        foreach (DataListItem item in this.DataListworks.Items)
        {
            string thisscore = ((Label)item.FindControl("Labelscore")).Text;
            if (thisscore != "")
            {
                score = Int32.Parse(thisscore);
                switch (score)
                {
                    case 12:
                        gc++;
                        break;
                    case 10:
                    case 9:
                        ac++;
                        break;
                    case 8:
                    case 7:
                        bc++;
                        break;
                    case 6:
                    case 5:
                        cc++;
                        break;
                    case 4:
                    case 3:
                        dc++;
                        break;
                    case 2:
                    case 1:
                        ec++;
                        break;
                }
            }
        }
        int total = gc + ac + bc + cc + dc + ec;
        string rstr = "等级分布：G " + gc.ToString() + " .  A " + ac.ToString() + " .  B " + bc.ToString() + " .  C " + cc.ToString() + " .  D " + dc.ToString() + " .  E " + ec.ToString();
        string json = "{\"g\":" + gc + ",\"a\":" + ac + ",\"b\":" + bc + ",\"c\":" + cc + ",\"d\":" + dc + ",\"e\":" + ec + ",\"total\":" + total + "}";
        HttpContext.Current.Session["ScoreDist"] = json;
        return rstr;
    }
    protected void DataListgroup_ItemCommand(object source, DataListCommandEventArgs e)
    {
        int Ggrade = Int32.Parse(Request.QueryString["grade"].ToString());
        int Cterm = Int32.Parse(LearnSite.Common.XmlHelp.GetTerm());
        int Gscore = 0;
        int Gid = Int32.Parse(DataListgroup.DataKeys[e.Item.ItemIndex].ToString());
        LearnSite.BLL.GroupWork gbll = new LearnSite.BLL.GroupWork();
        string cdme = e.CommandName;
        Gscore = Int32.Parse(cdme);
        gbll.UpdateGscore(Gid, Gscore, Ggrade, Cterm); //评分
        System.Threading.Thread.Sleep(500);
        showGroup();
    }
    protected void DataListgroup_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        HyperLink hl = new HyperLink();
        hl = (HyperLink)e.Item.FindControl("HyperLinkg1");
        string gurl = ((Label)e.Item.FindControl("Labelgurl")).Text;
        hl.NavigateUrl = "~/student/download.aspx?id=" + LearnSite.Common.EnDeCode.Encrypt(gurl , "ls");
        Label ls = new Label();
        ls = (Label)e.Item.FindControl("Labelgscore");
        int Gscore = Int32.Parse(ls.Text);
        if (Gscore > 2)
        {
            string cn = "L" + ls.Text;
            ((LinkButton)e.Item.FindControl(cn)).CssClass += " wscored-active";
        }
    }
    private void showGroup()
    {
        if (SelectedQfQid > 0)
        {
            HLgroupplay.Visible = false;
            return;
        }

        int Ggrade = Int32.Parse(Request.QueryString["grade"].ToString());
        int Gclass = Int32.Parse(DDLclass.SelectedValue);

        if (DDLmid.SelectedValue != "")
        {
            string myCid = Request.QueryString["cid"].ToString();//直接url传递
            int Gmid = Int32.Parse(DDLmid.SelectedValue);
            LearnSite.BLL.GroupWork gbll = new LearnSite.BLL.GroupWork();
            DataListgroup.DataSource = gbll.GetMissionGroup(Ggrade, Gclass, Gmid);
            DataListgroup.DataBind();
            if (DataListgroup.Items.Count > 0)
            {
                string urlstr = Ggrade.ToString() + "&sc=" + Gclass.ToString() + "&ci=" + myCid + "&mi=" + Gmid.ToString();
                HLgroupplay.Visible = true;
                HLgroupplay.NavigateUrl = "~/teacher/circlegroups.aspx?sg=" + urlstr;
                HLgroupplay.ImageUrl = "~/images/weboffice.png";
            }
            else
            {
                HLgroupplay.Visible = false;
            }
        }
    }
    protected void DDLCid_SelectedIndexChanged(object sender, EventArgs e)
    {
        ShowUploadMsort();
        ShowWorks();
    }
    protected void ImgBtnFlasherror_Click(object sender, EventArgs e)
    {
        if (SelectedQfQid > 0)
            return;

        int Sgrade = Int32.Parse(Request.QueryString["grade"].ToString());
        int Sclass = Int32.Parse(DDLclass.SelectedValue);
        string myCid = Request.QueryString["cid"].ToString();//直接url传递
        if (DDLmid.SelectedValue != "")
        {
            int Wmid = Int32.Parse(DDLmid.SelectedValue);
            LearnSite.BLL.Works wbll = new LearnSite.BLL.Works();
            wbll.ClearWflasherror(Sgrade, Sclass, Wmid, Int32.Parse(myCid));
        }
        System.Threading.Thread.Sleep(200);
        ShowDoneWorks();
    }
    protected void CBg_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox chg = sender as CheckBox;
        //取得当前被选中项的索引  
        int index = (chg.NamingContainer as DataListItem).ItemIndex;
        //取得当前选中项中的某个值，最好找ID。
        Label lblg = this.DataListgroup.Items[index].FindControl("Labelgid") as Label;
        LearnSite.BLL.GroupWork gbll = new LearnSite.BLL.GroupWork();
        gbll.CancelGscore(Int32.Parse(lblg.Text), chg.Checked);
        System.Threading.Thread.Sleep(200);
        showGroup();
    }
    protected void Btnreflash_Click(object sender, EventArgs e)
    {
        ShowWorks();
    }
    protected void RBsort_SelectedIndexChanged(object sender, EventArgs e)
    {
        // 收集表走独立列表，不能只刷新作品区，否则排序点了没有任何变化
        int qid = SelectedQfQid;
        if (qid > 0)
            ShowQfWorks(qid);
        else
            ShowDoneWorks();
    }
    protected void BtnCk_Click(object sender, EventArgs e)
    {
        QuickSetScore("K");
        ShowDoneWorks();
    }
    protected void DDLclass_SelectedIndexChanged(object sender, EventArgs e)
    {
        ShowDoneWorks();
        ShowWorks();
    }
    protected void BtnCheck_Click(object sender, EventArgs e)
    {
        QuickSetScore("Check");
        ShowDoneWorks();
    }
    protected void BtnWp_Click(object sender, EventArgs e)
    {
        QuickSetScore("W");
        ShowDoneWorks();
    }

    // ══════════════ 数据收集表批阅 ══════════════
    //
    // 收集表的每份提交存在 QfData（Did 唯一），数据分口径与 qfdetail.aspx 完全一致：
    //   A=10、B=8、C=6、D=4、E=2，-1 表示未打分。
    // workcheck 里直接给出每生的 A–E 按钮；点姓名在新窗口打开 qfdetail 预览并按 A–E 打分。
    // 「一键评A/B」只作用于本班尚未打分（Dscore 为空或 -1）的提交，已打分的不动。

    /// <summary>切换到收集表批阅：列出本班该表的提交卡片</summary>
    private void ShowQfWorks(int qid)
    {
        _qfQid = qid;

        LearnSite.Model.QfTask task = null;
        try
        {
            task = new LearnSite.BLL.QfTask().GetModel(qid);
        }
        catch
        {
            task = null;
        }

        if (task == null)
        {
            PanelWorks.Visible = false;
            PanelQf.Visible = false;
            Labelmsg.Text = "收集表不存在或已被删除。";
            return;
        }

        int grade = 0;
        int cls = 0;
        Int32.TryParse(Request.QueryString["grade"], out grade);
        Int32.TryParse(DDLclass.SelectedValue, out cls);

        DataTable dt;
        try
        {
            dt = new LearnSite.BLL.QfData().GetListByQid(qid, grade, cls).Tables[0];
        }
        catch
        {
            dt = new DataTable();
        }

        dt = SortQfRows(dt, RBsort.SelectedValue);

        DataListQf.DataSource = dt;
        DataListQf.DataBind();

        PanelWorks.Visible = false;
        PanelQf.Visible = true;
        LitQfMsg.Text = "";

        int scored = 0;
        foreach (DataRow row in dt.Rows)
        {
            if (ToQfScore(row["Dscore"]) >= 0)
                scored++;
        }

        LitQfHead.Text = "收集表：<b>" + HttpUtility.HtmlEncode(task.Qtitle) + "</b>　本班已提交 <b>"
            + dt.Rows.Count + "</b> 条，已打分 <b>" + scored + "</b> 条"
            + "<span class=\"ws-qf-note\">　点姓名在新窗口预览并按 A–E 打分；一键评A/B 只作用于本班未打分的提交。</span>";

        Labelcounts.Text = dt.Rows.Count.ToString();
        Labelmsg.Text = "等级分布：数据收集表按 A–E 打分（A=10、B=8、C=6、D=4、E=2）";

        BtnCheck.Visible = false;
        BtnA.Visible = false;
        BtnB.Visible = false;
        BtnCk.Visible = false;
        BtnWp.Visible = false;
        BtnQfA.Visible = true;
        BtnQfB.Visible = true;
        BtnQfCk.Visible = true;
        BtnQfWp.Visible = true;
        if (dt.Rows.Count > 0)
        {
            HLqfshow.Visible = true;
            HLqfshow.NavigateUrl = "qfdetail.aspx?qid=" + qid + "&did=" + ToQfInt(dt.Rows[0]["Did"]);
        }
        else
        {
            HLqfshow.Visible = false;
        }
        BindQfMissing(qid, grade, cls);
        HLautoplay.Visible = false;
        HLgroupplay.Visible = false;
        ImageType.Visible = false;
        gradeDistContainer.Visible = false;
        Session["ScoreDist"] = null;
    }

    /// <summary>
    /// 按「排序」选项整理收集表提交：0 时间（Did 升序）、1 学号、2 IP、3 小组、4 投票。
    /// 收集表没有投票字段，选「投票排序」时退化为学号排序，避免点了没有任何反应。
    /// </summary>
    private static DataTable SortQfRows(DataTable dt, string sort)
    {
        if (dt == null || dt.Rows.Count < 2)
            return dt;

        List<DataRow> rows = new List<DataRow>();
        foreach (DataRow row in dt.Rows)
            rows.Add(row);

        rows.Sort(delegate(DataRow a, DataRow b)
        {
            int result;
            switch (sort)
            {
                case "1":
                case "4":
                    result = CompareQfSnum(a, b);
                    break;
                case "2":
                    result = string.Compare(Convert.ToString(a["Dip"]), Convert.ToString(b["Dip"]),
                        StringComparison.OrdinalIgnoreCase);
                    break;
                case "3":
                    result = ToQfInt(a["Dgroup"]).CompareTo(ToQfInt(b["Dgroup"]));
                    if (result == 0)
                        result = CompareQfSnum(a, b);
                    break;
                default:
                    result = ToQfInt(a["Did"]).CompareTo(ToQfInt(b["Did"]));
                    break;
            }
            return result;
        });

        DataTable sorted = dt.Clone();
        foreach (DataRow row in rows)
            sorted.ImportRow(row);
        return sorted;
    }

    /// <summary>学号按数值比较，避免「10」排在「9」前面；非纯数字学号排在后面按字符串比较</summary>
    private static int CompareQfSnum(DataRow a, DataRow b)
    {
        string sa = Convert.ToString(a["Dsnum"]).Trim();
        string sb = Convert.ToString(b["Dsnum"]).Trim();
        long na, nb;
        bool okA = long.TryParse(sa, out na);
        bool okB = long.TryParse(sb, out nb);
        if (okA && okB)
            return na.CompareTo(nb);
        if (okA != okB)
            return okA ? -1 : 1;
        return string.Compare(sa, sb, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>切回普通作品批阅时恢复作品区与按钮</summary>
    private void ResetWorksMode()
    {
        PanelWorks.Visible = true;
        PanelQf.Visible = false;
        BtnQfA.Visible = false;
        BtnQfB.Visible = false;
        BtnQfCk.Visible = false;
        BtnQfWp.Visible = false;
        HLqfshow.Visible = false;
        BtnCheck.Visible = true;
        BtnA.Visible = true;
        BtnB.Visible = true;
        BtnCk.Visible = true;
        BtnWp.Visible = true;
        gradeDistContainer.Visible = true;
        ImageType.Visible = true;
    }

    /// <summary>收集表提交卡片：姓名链接到 qfdetail 预览页，并把当前等级点亮</summary>
    protected void DataListQf_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
            return;

        DataRowView drv = e.Item.DataItem as DataRowView;
        if (drv == null)
            return;

        int did = ToQfInt(drv["Did"]);
        HyperLink hl = e.Item.FindControl("HLqf") as HyperLink;
        if (hl != null)
        {
            hl.NavigateUrl = "qfdetail.aspx?qid=" + _qfQid + "&did=" + did;
        }

        int score = ToQfScore(drv["Dscore"]);
        Label ls = e.Item.FindControl("LqfScore") as Label;
        if (ls != null)
        {
            ls.Text = score >= 0
                ? LearnSite.BLL.QfData.ScoreGrade(score) + " · " + score + " 分"
                : "未打分";
            if (score < 0)
                ls.CssClass += " none";
        }

        string on = "";
        if (score == 10) on = "LqfA";
        else if (score == 8) on = "LqfB";
        else if (score == 6) on = "LqfC";
        else if (score == 4) on = "LqfD";
        else if (score == 2) on = "LqfE";

        if (on.Length > 0)
        {
            LinkButton lb = e.Item.FindControl(on) as LinkButton;
            if (lb != null)
                lb.CssClass += " wscored-active";
        }
    }

    /// <summary>单份提交打 A–E</summary>
    protected void DataListQf_ItemCommand(object source, DataListCommandEventArgs e)
    {
        int qid = _qfQid > 0 ? _qfQid : SelectedQfQid;
        int did = 0;
        if (e.Item.ItemIndex >= 0 && e.Item.ItemIndex < DataListQf.DataKeys.Count)
            Int32.TryParse(Convert.ToString(DataListQf.DataKeys[e.Item.ItemIndex]), out did);

        int score;
        switch (e.CommandName)
        {
            case "A": score = 10; break;
            case "B": score = 8; break;
            case "C": score = 6; break;
            case "D": score = 4; break;
            case "E": score = 2; break;
            default: return;
        }

        if (did > 0 && new LearnSite.BLL.QfData().UpdateScore(did, score))
        {
            int dsid = 0;
            Label l = e.Item.FindControl("LqfDsid") as Label;
            if (l != null)
                Int32.TryParse(l.Text, out dsid);
            if (dsid > 0)
                LearnSite.Common.PointEngine.SyncQfWorkScore(qid, dsid);
        }

        ShowQfWorks(qid);
    }

    protected void BtnQfA_Click(object sender, EventArgs e)
    {
        QuickSetQfScore(10);
    }

    protected void BtnQfB_Click(object sender, EventArgs e)
    {
        QuickSetQfScore(8);
    }

    protected void BtnQfCk_Click(object sender, EventArgs e)
    {
        QuickSetQfScore(0);
    }

    protected void BtnQfWp_Click(object sender, EventArgs e)
    {
        QuickClearQfScore();
    }

    /// <summary>把本班未打分的提交批量评为指定分数</summary>
    private void QuickSetQfScore(int score)
    {
        int qid = SelectedQfQid;
        if (qid <= 0)
            return;

        int grade = 0;
        int cls = 0;
        Int32.TryParse(Request.QueryString["grade"], out grade);
        Int32.TryParse(DDLclass.SelectedValue, out cls);

        DataTable dt;
        try
        {
            dt = new LearnSite.BLL.QfData().GetListByQid(qid, grade, cls).Tables[0];
        }
        catch
        {
            return;
        }

        LearnSite.BLL.QfData bll = new LearnSite.BLL.QfData();
        int changed = 0;
        foreach (DataRow row in dt.Rows)
        {
            int did = ToQfInt(row["Did"]);
            int dsid = ToQfInt(row["Dsid"]);
            if (did <= 0 || ToQfScore(row["Dscore"]) >= 0)
                continue;

            if (bll.UpdateScore(did, score))
            {
                changed++;
                if (dsid > 0)
                    LearnSite.Common.PointEngine.SyncQfWorkScore(qid, dsid);
            }
        }

        ShowQfWorks(qid);
        LitQfMsg.Text = "<div class=\"ws-qf-msg\">已把本班 " + changed + " 条未打分提交评为 "
            + LearnSite.BLL.QfData.ScoreGrade(score) + "。</div>";
    }

    /// <summary>把本班该收集表的所有提交退回未打分（Dscore 置空）</summary>
    private void QuickClearQfScore()
    {
        int qid = SelectedQfQid;
        if (qid <= 0)
            return;

        int grade = 0;
        int cls = 0;
        Int32.TryParse(Request.QueryString["grade"], out grade);
        Int32.TryParse(DDLclass.SelectedValue, out cls);

        DataTable dt;
        try
        {
            dt = new LearnSite.BLL.QfData().GetListByQid(qid, grade, cls).Tables[0];
        }
        catch
        {
            return;
        }

        LearnSite.BLL.QfData bll = new LearnSite.BLL.QfData();
        int changed = 0;
        foreach (DataRow row in dt.Rows)
        {
            if (ToQfScore(row["Dscore"]) < 0)
                continue;

            int did = ToQfInt(row["Did"]);
            int dsid = ToQfInt(row["Dsid"]);
            if (did > 0 && bll.UpdateScore(did, -1))
            {
                changed++;
                if (dsid > 0)
                    LearnSite.Common.PointEngine.SyncQfWorkScore(qid, dsid);
            }
        }

        ShowQfWorks(qid);
        LitQfMsg.Text = "<div class=\"ws-qf-msg\">已把本班 " + changed + " 条提交退回未打分。</div>";
    }

    /// <summary>列出本班尚未提交该收集表的学生（黄底＝已签到未交，灰底＝今天未签到）</summary>
    private void BindQfMissing(int qid, int grade, int cls)
    {
        LitQfMissing.Text = "";
        if (cls <= 0)
            return;

        DataTable dt;
        try
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("SELECT s.Snum, s.Sname, ");
            sql.Append("CASE WHEN EXISTS(SELECT 1 FROM Signin q WHERE q.Qsid=s.Sid");
            sql.Append(" AND q.Qyear=YEAR(GETDATE()) AND q.Qmonth=MONTH(GETDATE()) AND q.Qday=DAY(GETDATE()))");
            sql.Append(" THEN 1 ELSE 0 END AS IsSigned ");
            sql.Append("FROM Students s ");
            sql.Append("WHERE NOT EXISTS(SELECT 1 FROM QfData d WHERE d.Qid=@qid AND d.Dsid=s.Sid) ");
            sql.Append(" AND s.Sclass=@cls");
            if (grade > 0)
                sql.Append(" AND s.Sgrade=@grade");
            sql.Append(" ORDER BY s.Snum");

            SqlParameter[] ps;
            if (grade > 0)
            {
                ps = new SqlParameter[] {
                    new SqlParameter("@qid", qid),
                    new SqlParameter("@cls", cls),
                    new SqlParameter("@grade", grade) };
            }
            else
            {
                ps = new SqlParameter[] {
                    new SqlParameter("@qid", qid),
                    new SqlParameter("@cls", cls) };
            }
            dt = LearnSite.DBUtility.DbHelperSQL.Query(sql.ToString(), ps).Tables[0];
        }
        catch
        {
            return;
        }

        StringBuilder html = new StringBuilder();
        html.Append("<div class=\"ws-nowork-section\">");
        html.Append("<div class=\"ws-nowork-title\">未提交学生列表（").Append(dt.Rows.Count).Append(" 人）</div>");
        html.Append("<div class=\"ws-nowork-grid\">");
        if (dt.Rows.Count == 0)
        {
            html.Append("<span style=\"color:#94a3b8;font-size:12px;\">本班学生都已提交。</span>");
        }
        else
        {
            foreach (DataRow r in dt.Rows)
            {
                bool signed = ToQfInt(r["IsSigned"]) > 0;
                html.Append("<span style=\"display:inline-block;border-radius:6px;padding:2px 8px;font-size:0.8rem;margin:2px;")
                    .Append(signed ? "background:#fef3c7;border:1px solid #fde68a;color:#92400e;" : "background:#f1f5f9;border:1px solid #e2e8f0;color:#94a3b8;")
                    .Append("\" title=\"").Append(signed ? "已签到，未提交" : "今天未签到").Append("\">")
                    .Append(HttpUtility.HtmlEncode(Convert.ToString(r["Snum"]))).Append(' ')
                    .Append(HttpUtility.HtmlEncode(Convert.ToString(r["Sname"])))
                    .Append("</span>");
            }
        }
        html.Append("</div></div>");
        LitQfMissing.Text = html.ToString();
    }

    /// <summary>数据分：-1 表示未打分（不能复用 Int32.Parse，DBNull 会变 0 而误判成 F）</summary>
    private static int ToQfScore(object value)
    {
        if (value == null || value == DBNull.Value)
            return -1;

        string raw = value.ToString().Trim();
        if (raw.Length == 0)
            return -1;

        int parsed;
        return int.TryParse(raw, out parsed) ? parsed : -1;
    }

    private static int ToQfInt(object value)
    {
        if (value == null)
            return 0;
        int parsed;
        return int.TryParse(value.ToString(), out parsed) ? parsed : 0;
    }
}
