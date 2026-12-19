using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Teacher_workshow : System.Web.UI.Page
{
    LearnSite.Model.TeaCook tcook = new LearnSite.Model.TeaCook();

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

    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        if (!IsPostBack)
        {
            BtnWp.Attributes["OnClick"] = "return confirm('您确定要将本活动作品一键设置为未评吗？');";
            if (Request.Cookies[LearnSite.Common.CookieHelp.teaCookieNname] != null)
            {
                if (Request.QueryString["wgrade"] != null && Request.QueryString["wclass"] != null && Request.QueryString["wcid"] != null)
                {
                    ShowCid();
                    ShowWorks();
                }
            }
        }
    }

    private void ShowCid()
    {
        string Hid = tcook.Hid.ToString();
        Labelshow.Text = Request.QueryString["wgrade"].ToString() + "年级" + Request.QueryString["wclass"].ToString() + "班---作品展示";
        int Sgrade = Int32.Parse(Request.QueryString["wgrade"].ToString());
        int Sclass = Int32.Parse(Request.QueryString["wclass"].ToString());
        string myCid = Request.QueryString["wcid"].ToString();//直接url传递
        string cterm = LearnSite.Common.XmlHelp.GetTerm();

        LearnSite.BLL.Courses cbll = new LearnSite.BLL.Courses();
        DDLCid.DataSource = cbll.ShowCidCtitle(Int32.Parse(Hid), Sgrade, Int32.Parse(cterm));
        DDLCid.DataTextField = "Ctitle";
        DDLCid.DataValueField = "Cid";
        DDLCid.DataBind();
        if (myCid != "")
        {
            DDLCid.SelectedValue = myCid;//设置为自动获取的今天本班学案Cid
        }
        ShowUploadMsort();
    }
    private void ShowUploadMsort()
    {
        string dcid = DDLCid.SelectedValue;
        if (dcid != "")
        {
            LearnSite.BLL.Mission bll = new LearnSite.BLL.Mission();
            DDLmid.DataSource = bll.GetUploadMidMtitle(Int32.Parse(dcid));
            DDLmid.DataTextField = "Mstitle";
            DDLmid.DataValueField = "Mid";
            DDLmid.DataBind();
            AppendQfTasks(Int32.Parse(dcid));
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

        int Sgrade = Int32.Parse(Request.QueryString["wgrade"].ToString());
        int Sclass = Int32.Parse(Request.QueryString["wclass"].ToString());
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
    /// 分开是为了不让学案Cid重取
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

        string Hid = tcook.Hid.ToString();
        if (Request.QueryString["wgrade"] != null && Request.QueryString["wclass"] != null)
        {
            int Sgrade = Int32.Parse(Request.QueryString["wgrade"].ToString());
            int Sclass = Int32.Parse(Request.QueryString["wclass"].ToString());
            LearnSite.BLL.Students sbll = new LearnSite.BLL.Students();
            int Syear = sbll.GetYear(Sgrade, Sclass);
            string myCid = DDLCid.SelectedValue;
            if (myCid != "" && DDLCid.Items.Count > 0)
            {
                if (DDLmid.SelectedValue != "" && DDLmid.Items.Count > 0)
                {
                    ShowDoneWorks(); //独立出来方便刷新 
                    int Wmid = Int32.Parse(DDLmid.SelectedValue);
                    LearnSite.BLL.Works wbll = new LearnSite.BLL.Works();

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
                        if (Mfiletype == "py" || Mfiletype == "ware")
                        {
                            BtnCheck.Visible = true;
                        }
                        else {
                            BtnCheck.Visible = false;
                        }
                    }
                }                 
                else
                {
                    DataListworks.DataSource = null;
                    DataListworks.DataBind();
                    DataListNoworks.DataSource = null;
                    DataListNoworks.DataBind();
                    showGroup();//显示小组作品

                    ImageType.Visible = false;
                    HLautoplay.Visible = false;
                    HLgroupplay.Visible = false;
                }
            }
            else
            {
                Labelmsg.Text = "没找到发布的学案和活动！";
                ImageType.Visible = false;
            }
        }
    }
    protected void DataListworks_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        HyperLink hl = new HyperLink();
        hl = (HyperLink)e.Item.FindControl("HyperLink1");
        string Wurl = ((Label)e.Item.FindControl("Labelurl")).Text;
        hl.NavigateUrl = "~/student/download.aspx?id=" + LearnSite.Common.EnDeCode.Encrypt(Wurl, "ls");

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
            ((LinkButton)e.Item.FindControl("LE")).CssClass = "wscored grade-E";
        if (Wscore == 4 || Wscore == 3)
            ((LinkButton)e.Item.FindControl("LD")).CssClass = "wscored grade-D";
        if (Wscore == 6 || Wscore == 5)
            ((LinkButton)e.Item.FindControl("LC")).CssClass = "wscored grade-C";
        if (Wscore == 8 || Wscore == 7)
            ((LinkButton)e.Item.FindControl("LB")).CssClass = "wscored grade-B";
        if (Wscore == 10 || Wscore == 9)
            ((LinkButton)e.Item.FindControl("LA")).CssClass = "wscored grade-A";
        if (Wscore == 12)
            ((LinkButton)e.Item.FindControl("LG")).CssClass = "wscored grade-G";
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

        if (Request.QueryString["wgrade"] != null && Request.QueryString["wclass"] != null)
        {
            if (DDLCid.SelectedValue != "")
            {
                if (DDLmid.SelectedValue != "")
                {
                    int Sgrade = Int32.Parse(Request.QueryString["wgrade"].ToString());
                    int Sclass = Int32.Parse(Request.QueryString["wclass"].ToString());
                    int Wcid = Int32.Parse(DDLCid.SelectedValue);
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
        string rstr = "等级分布：G " + gc.ToString() + " .  A " + ac.ToString() + " .  B " + bc.ToString() + " .  C " + cc.ToString() + " .  D " + dc.ToString() + " .  E " + ec.ToString();
        return rstr;
    }
    protected void DataListgroup_ItemCommand(object source, DataListCommandEventArgs e)
    {
        int Ggrade = Int32.Parse(Request.QueryString["wgrade"].ToString());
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
        hl.NavigateUrl = "~/student/download.aspx?id=" + LearnSite.Common.EnDeCode.Encrypt(gurl, "ls");
        Label ls = new Label();
        ls = (Label)e.Item.FindControl("Labelgscore");
        int Gscore = Int32.Parse(ls.Text);
        if (Gscore > 2)
        {
            string cn = "L" + ls.Text;
            ((LinkButton)e.Item.FindControl(cn)).BackColor = Labelscore.BackColor;
        }
    }
    private void showGroup()
    {
        if (SelectedQfQid > 0)
        {
            HLgroupplay.Visible = false;
            return;
        }

        int Ggrade = Int32.Parse(Request.QueryString["wgrade"].ToString());
        int Gclass = Int32.Parse(Request.QueryString["wclass"].ToString());

        if (DDLmid.SelectedValue != "")
        {
            string myCid = DDLCid.SelectedValue;
            int Gmid = Int32.Parse(DDLmid.SelectedValue);
            LearnSite.BLL.GroupWork gbll = new LearnSite.BLL.GroupWork();
            DataListgroup.DataSource = gbll.GetMissionGroup(Ggrade, Gclass, Gmid);
            DataListgroup.DataBind();
            if (DataListgroup.Items.Count > 0)
            {
                string urlstr = Ggrade.ToString() + "&sc=" + Gclass.ToString() + "&ci=" + myCid + "&mi=" + Gmid.ToString();
                HLgroupplay.Visible = true;
                HLgroupplay.NavigateUrl = "~/teacher/circlegroups.aspx?sg=" + urlstr;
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

        int Sgrade = Int32.Parse(Request.QueryString["wgrade"].ToString());
        int Sclass = Int32.Parse(Request.QueryString["wclass"].ToString());
        string myCid = DDLCid.SelectedValue;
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
        ShowDoneWorks();
    }
    protected void BtnCk_Click(object sender, EventArgs e)
    {
        QuickSetScore("K");
        ShowDoneWorks();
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
    // workshow 里直接给出每生的 A–E 按钮；点姓名在新窗口打开 qfdetail 预览并按 A–E 打分。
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
        Int32.TryParse(Request.QueryString["wgrade"], out grade);
        Int32.TryParse(Request.QueryString["wclass"], out cls);

        DataTable dt;
        try
        {
            dt = new LearnSite.BLL.QfData().GetListByQid(qid, grade, cls).Tables[0];
        }
        catch
        {
            dt = new DataTable();
        }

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
        ImgBtnFlasherror.Visible = false;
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
        ImgBtnFlasherror.Visible = true;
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
            string grade = LearnSite.BLL.QfData.ScoreGrade(score);
            ls.Text = score >= 0
                ? (grade.Length > 0 ? grade : score.ToString()) + " · " + score + " 分"
                : "未打分";
            if (score < 0)
                ls.CssClass += " none";
        }

        string on = "";
        string gradeCls = "";
        if (score >= 9) { on = "LqfA"; gradeCls = "grade-A"; }
        else if (score >= 7) { on = "LqfB"; gradeCls = "grade-B"; }
        else if (score >= 5) { on = "LqfC"; gradeCls = "grade-C"; }
        else if (score >= 3) { on = "LqfD"; gradeCls = "grade-D"; }
        else if (score >= 1) { on = "LqfE"; gradeCls = "grade-E"; }

        if (on.Length > 0)
        {
            LinkButton lb = e.Item.FindControl(on) as LinkButton;
            if (lb != null)
                lb.CssClass += " " + gradeCls;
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
        Int32.TryParse(Request.QueryString["wgrade"], out grade);
        Int32.TryParse(Request.QueryString["wclass"], out cls);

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
        Int32.TryParse(Request.QueryString["wgrade"], out grade);
        Int32.TryParse(Request.QueryString["wclass"], out cls);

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
