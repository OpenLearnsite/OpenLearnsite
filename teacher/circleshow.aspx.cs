using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
public partial class Teacher_circleshow : System.Web.UI.Page
{
    protected string url = "";
    private LearnSite.Model.Mission _mission;
    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        Btnflash.Attributes.Add("onclick", "this.form.target='_self'");
        ImageBtnDel.Attributes["OnClick"] = "return confirm('您确定要删除该作品吗？');";
        // 每次请求都加载当前活动，翻页回发时也要能判断是否为 Ltype=44
        ReadMtitle();
        if (!IsPostBack)
        {
            Readwork();
            showflash();
        }
    }
    private void showflash()
    {
        DDLname.SelectedIndex = 0;
        RBLselect.ClearSelection();
        int icn = DDLstore.Items.Count;
        if (icn > 0)
        {
            string Wid = DDLstore.SelectedValue;
            if (!string.IsNullOrEmpty(Wid))
            {
                LearnSite.BLL.Works wbll = new LearnSite.BLL.Works();
                LearnSite.Model.Works wmodel = new LearnSite.Model.Works();
                wmodel = wbll.GetModel(Int32.Parse(Wid));

                url = Server.UrlEncode(wmodel.Wurl);
                string ext = wmodel.Wtype;
                int cur = DDLstore.SelectedIndex + 1;
                Labelnum.Text = cur.ToString() + "/" + icn.ToString();

                string Wnum = wmodel.Wnum;
                Labelnum.ToolTip = Wnum;
                
                Labelname.Text = Server.UrlDecode(wmodel.Wname);

                GetScore(Wnum);

                Literal1.Text = GetWorkHtml(Wid, ext, url, wmodel);

            }
            else
            {
                Literal1.Text = "";
            }
        }
        else
        {
            Literal1.Text = "";
        }
    }

    /// <summary>
    /// 生成作品预览 HTML。Ltype=44（Python 常用库）的作品改用 Pyodide 真实运行，
    /// 用 iframe 隔离，避免把 Pyodide 运行时加载进展播页本身。
    /// </summary>
    private string GetWorkHtml(string Wid, string ext, string url, LearnSite.Model.Works wmodel)
    {
        // 在线 Office 作品：Wurl 指向 vibeoffice 的文件接口，直接只读预览
        if (!string.IsNullOrEmpty(wmodel.Wurl) && wmodel.Wurl.IndexOf("/vibeoffice/api/file.aspx", StringComparison.OrdinalIgnoreCase) >= 0)
        {
            string vlid = "";
            string vnum = "";
            string vgid = "";
            int q = wmodel.Wurl.IndexOf('?');
            if (q > 0)
            {
                System.Collections.Specialized.NameValueCollection nv = HttpUtility.ParseQueryString(wmodel.Wurl.Substring(q));
                vlid = nv["lid"] == null ? "" : nv["lid"].Trim();
                vnum = nv["num"] == null ? "" : nv["num"].Trim();
                vgid = nv["gid"] == null ? "" : nv["gid"].Trim();
            }
            if (vlid.Length > 0 && vnum.Length > 0)
            {
                return "<iframe src='../vibeoffice/open.aspx?lid=" + HttpUtility.UrlEncode(vlid)
                    + "&num=" + HttpUtility.UrlEncode(vnum)
                    + "' style='width:100%;height:72vh;min-height:520px;border:1px solid #cbd5e1;border-radius:12px;background:#fff;'></iframe>";
            }
            if (vlid.Length > 0 && vgid.Length > 0)
            {
                return "<iframe src='../vibeoffice/open.aspx?lid=" + HttpUtility.UrlEncode(vlid)
                    + "&gid=" + HttpUtility.UrlEncode(vgid) + "&score=1"
                    + "' style='width:100%;height:72vh;min-height:520px;border:1px solid #cbd5e1;border-radius:12px;background:#fff;'></iframe>";
            }
        }

        if (ext == "py" && _mission != null && _mission.Mcategory == 44)
        {
            return "<iframe src='pyworkrun.aspx?wid=" + Wid +
                "' style='width:100%;height:72vh;min-height:520px;border:1px solid #cbd5e1;border-radius:12px;background:#0f172a;'></iframe>";
        }
        // 新流程图作品：统一从作品里的 XML 渲染（画板类型由 flowview 自动判断）
        if (ext == "xml" && !string.IsNullOrEmpty(wmodel.Wcode))
        {
            return "<iframe src='flowview.aspx?wid=" + Wid +
                "' style='width:100%;height:72vh;min-height:520px;border:1px solid #cbd5e1;border-radius:12px;background:#fff;'></iframe>";
        }
        return LearnSite.Common.ViewPage.SelectWritePlugin(Wid, ext, url, wmodel.Wcode, wmodel.Wthumbnail, false, true, wmodel.Wnum);
    }

    private void Readwork()
    {
        if (Request.QueryString["sg"] != null && Request.QueryString["sc"] != null && Request.QueryString["ci"] != null && Request.QueryString["mi"] != null)
        {
            int Sgrade = Int32.Parse(Request.QueryString["sg"].ToString());
            int Sclass = Int32.Parse(Request.QueryString["sc"].ToString());
            int Cid = Int32.Parse(Request.QueryString["ci"].ToString());
            int Mid = Int32.Parse(Request.QueryString["mi"].ToString());
            int Wscore = 0;
            bool Wnone = false;
            if (CkselectG.Checked)
            {
                Wscore = 12;
            }
            if (CheckselectA.Checked)
            {
                Wscore = 10;
            }
            if (CheckBoxW.Checked)
            {
                Wnone = true;
            }
            LearnSite.BLL.Works ws = new LearnSite.BLL.Works();
            string sort = string.IsNullOrEmpty(DDLsort.SelectedValue) ? "0" : DDLsort.SelectedValue;
            DataTable dt = ws.ShowCircleWorksSelect(Sgrade, Sclass, Cid, Mid, Wscore, Wnone, sort);
            int n = dt.Rows.Count;
            int curindex = Int32.Parse(lbcurindex.Text);
            DDLname.Items.Clear(); 
            DDLstore.Items.Clear();
            if (n > 0)
            {
                ListItem[] lmname = new ListItem[n + 1];
                ListItem[] lmnone = new ListItem[n];
                lmname[0] = new ListItem("", "");
                bool showName = ChkShowName.Checked;
                for (int i = 0; i < n; i++)
                {
                    bool wcheck = bool.Parse(dt.Rows[i]["Wcheck"].ToString());
                    string sname = dt.Rows[i]["Sname"].ToString();
                    string wid = dt.Rows[i]["Wid"].ToString();
                    // 不勾选「显示姓名」时用「作品N」代替，便于盲评
                    string baseName = showName ? sname : "作品";
                    lmname[i + 1] = new ListItem(showName ? sname : baseName + (i + 1).ToString(), wid);

                    sname = baseName + (i + 1).ToString();
                    if (wcheck)
                        sname = sname + "√";
                    lmnone[i] = new ListItem(sname, wid);
                }
                DDLname.Items.AddRange(lmname);
                DDLstore.Items.AddRange(lmnone);

                int allindex = n - 1;
                if (curindex == allindex)
                    lbcurindex.Text = "0";
                if (curindex < allindex)
                    DDLstore.SelectedIndex = curindex;
            }
            else {
                ListItem noneitem = new ListItem("", "");
                DDLname.Items.Add(noneitem);
                DDLstore.Items.Add(noneitem);    
            }

            // 从座位卡点击「作业得分」跳转进来时带 wid：直接定位到该生这篇作品
            if (!IsPostBack && Request.QueryString["wid"] != null)
            {
                int jumpWid;
                if (Int32.TryParse(Request.QueryString["wid"], out jumpWid))
                {
                    ListItem jumpItem = DDLstore.Items.FindByValue(jumpWid.ToString());
                    if (jumpItem != null)
                    {
                        DDLstore.ClearSelection();
                        jumpItem.Selected = true;
                        lbcurindex.Text = DDLstore.SelectedIndex.ToString();
                    }
                }
            }
        }
    }
    /// <summary>切换姓名下拉排序：时间 / 学号 / IP / 小组 / 投票 / 机号</summary>
    protected void DDLsort_SelectedIndexChanged(object sender, EventArgs e)
    {
        lbcurindex.Text = "0";
        Readwork();
        showflash();
    }

    private void ReadMtitle()
    {
        _mission = null;
        if (Request.QueryString["mi"] != null)
        {
            int Mid;
            if (Int32.TryParse(Request.QueryString["mi"], out Mid))
            {
                LearnSite.BLL.Mission mbll = new LearnSite.BLL.Mission();
                _mission = mbll.GetModel(Mid);
                if (_mission != null)
                    LabeMtitle.Text = "〖" + _mission.Mtitle + "〗";
            }
        }
    }
    protected void Btnflash_Click(object sender, EventArgs e)
    {
        int mc = DDLstore.Items.Count;
        if (mc > 0)
        {
            int curindex = DDLstore.SelectedIndex;//保存当前索引位置
            lbcurindex.Text = curindex.ToString();
            Readwork();
            if (curindex < DDLstore.Items.Count-1)
            {
                DDLstore.SelectedIndex = curindex;//未评筛选完成后刷新，会出错
            }
            showflash();
        }
    }
    protected void Btnrestart_Click(object sender, EventArgs e)
    {
        if (DDLstore.Items.Count > 0)
        {
            lbcurindex.Text = "0";
            Readwork();
            showflash();
        }
    }
    protected void DDLstore_SelectedIndexChanged(object sender, EventArgs e)
    {
        showflash();
    }
    protected void ImgBtnLeft_Click(object sender, EventArgs e)
    {
        int sdx = DDLstore.SelectedIndex;
        if (sdx > 0)
        {
            DDLstore.SelectedIndex = sdx - 1;
        }
        showflash();
    }
    protected void ImgBtnright_Click(object sender, EventArgs e)
    {
        int sdx = DDLstore.SelectedIndex;
        if (sdx < DDLstore.Items.Count - 1)
        {
            DDLstore.SelectedIndex = sdx + 1;
        }
        showflash();
    }
    protected void Btnstop_Click(object sender, EventArgs e)
    {
        if (Btnstop.Text == "暂停")
        {
            Btnstop.Text = "继续";
        }
        else
        {
            Btnstop.Text = "暂停";
        }
        showflash();
    }
    private void GetScore(string mySnum)
    {
        if (Request.QueryString["mi"] != null)
        {
            int Mid = Int32.Parse(Request.QueryString["mi"].ToString());
            LearnSite.BLL.Works ws = new LearnSite.BLL.Works();
            string[] myscoreself = ws.GetmyScoreWself(Mid, mySnum);
            string myscore = myscoreself[0].ToString();
            TextBoxWself.Text = HttpUtility.HtmlDecode(myscoreself[1].ToString());
            TextBoxWdsocre.Text = myscoreself[2].ToString();
            string mycheck = myscoreself[3].ToString();
            if (myscore != "")
            {
                int ascore = Int32.Parse(myscore);
                switch (ascore)
                {
                    case 12:
                        RBLselect.SelectedValue = "G";
                        break;
                    case 10:
                        RBLselect.SelectedValue = "A";
                        break;
                    case 8:
                        RBLselect.SelectedValue = "B";
                        break;
                    case 6:
                        RBLselect.SelectedValue = "C";
                        break;
                    case 4:
                        RBLselect.SelectedValue = "D";
                        break;
                    case 2:
                        RBLselect.SelectedValue = "E";
                        break;
                    case 0:
                        if(mycheck=="1"||mycheck.ToLower()=="true")
                            RBLselect.SelectedValue = "O";
                        break;
                }
            }
        }
    }
    protected void RBLselect_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (Request.QueryString["mi"] != null)
        {
            int Mid = Int32.Parse(Request.QueryString["mi"].ToString());
            string Wnum = Labelnum.ToolTip;
            if (Wnum != "")
            {
                string selectStr = RBLselect.SelectedValue;
                int myscore = 0;
                switch (selectStr)
                {
                    case "G":
                        myscore = 12;
                        break;
                    case "A":
                        myscore = 10;
                        break;
                    case "B":
                        myscore = 8;
                        break;
                    case "C":
                        myscore = 6;
                        break;
                    case "D":
                        myscore = 4;
                        break;
                    case "E":
                        myscore = 2;
                        break;
                    case "O":
                        myscore = 0;
                        break;
                }
                string teaself = TextBoxWself.Text.Trim();
                string wself = HttpUtility.HtmlEncode(teaself);
                LearnSite.BLL.Works ws = new LearnSite.BLL.Works();
                if (wself == "")
                {
                    switch (myscore)
                    {
                        case 12:
                            wself = "作品已收藏";
                            break;
                        case 10:
                            wself = "作品很优秀";
                            break;
                        case 8:
                            wself = "作品良好";
                            break;
                        case 6:
                            wself = "作品一般";
                            break;
                        case 4:
                            wself = "有待改进";
                            break;
                        case 2:
                            wself = "作品不完整";
                            break;
                    }
                }
                string wdscorestr = TextBoxWdsocre.Text;
                int wdscore = 0;
                if (LearnSite.Common.WordProcess.IsNum(wdscorestr))
                    wdscore = Int32.Parse(wdscorestr);
                ws.Updatemscoreself(Mid, Wnum, myscore, wself, wdscore);//打分并评语
                LearnSite.Common.CoopScore.ScoreByWork(Mid, Wnum, myscore);
                if (DDLstore.Items.Count > 0)
                {
                    int sindex = DDLstore.SelectedIndex;
                    if (sindex < DDLstore.Items.Count - 1)
                    {
                        int curindex = sindex + 1;
                        DDLstore.SelectedIndex = curindex;//保存当前索引位置
                        lbcurindex.Text = curindex.ToString();
                        showflash();
                    }
                }
            }
        }
    }

    protected void ImgBtn_Click(object sender, EventArgs e)
    {
        int mc = DDLstore.Items.Count;
        if (mc > 0)
        {
            int curindex = DDLstore.SelectedIndex;//保存当前索引位置
            curindex = curindex + 1;
            lbcurindex.Text = curindex.ToString();
            if (curindex < mc)
            {
                DDLstore.SelectedIndex = curindex;
                showflash();
            }
            else
            {
                Readwork();
                showflash();
            }
        }
    }

    protected void ImageBtnDel_Click(object sender, EventArgs e)
    {
        int Mid = Int32.Parse(Request.QueryString["mi"].ToString());
        string Wnum = Labelnum.ToolTip;
        if (Wnum != "")
        {
            LearnSite.BLL.Works wbll = new LearnSite.BLL.Works();
            string wid = wbll.GetWidold(Mid.ToString(), Wnum);

            if (!string.IsNullOrEmpty(wid))
                wbll.Delete(Int32.Parse(wid));

            Readwork();
            showflash();
        }
    }
    protected void ImgBtnTextbox_Click(object sender, EventArgs e)
    {
        string flag = ImgBtnTextbox.CommandName;
        switch (flag)
        {
            case "v":
                ImgBtnTextbox.CommandName = "h";
                ImgBtnTextbox.Text = "显示评语";
                TextBoxWself.Visible = false;
                break;
            default:
                ImgBtnTextbox.CommandName = "v";
                ImgBtnTextbox.Text = "隐藏评语";
                TextBoxWself.Visible = true;
                break;
        }
    }

    protected void CkselectG_CheckedChanged(object sender, EventArgs e)
    {
        lbcurindex.Text = "0";
        Readwork();
        showflash();
        CheckselectA.Checked = false;
        CheckBoxW.Checked = false;
    }
    protected void CheckselectA_CheckedChanged(object sender, EventArgs e)
    {
        lbcurindex.Text = "0";
        Readwork();
        showflash();
        CheckBoxW.Checked = false;
        CkselectG.Checked = false;
    }
    protected void BtnCheck_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["mi"] != null)
        {
            int Mid = Int32.Parse(Request.QueryString["mi"].ToString());
            string Wnum = Labelnum.ToolTip;
            if (Wnum != "")
            {
                LearnSite.BLL.Works ws = new LearnSite.BLL.Works();
                ws.UpdateWcheck(Mid, Wnum);//打分并评语
                LearnSite.Common.CoopScore.CheckByWork(Mid, Wnum);
                if (DDLstore.Items.Count > 0)
                {
                    int sindex = DDLstore.SelectedIndex;
                    if (sindex < DDLstore.Items.Count - 1)
                    {
                        int curindex = sindex + 1;
                        DDLstore.SelectedIndex = curindex;//保存当前索引位置
                        lbcurindex.Text = curindex.ToString();
                        showflash();
                    }
                }
            }
        }
    }

    /// <summary>「显示姓名」勾选变化：重建姓名下拉（勾选显示真实姓名，不勾选用作品序号）</summary>
    protected void ChkShowName_CheckedChanged(object sender, EventArgs e)
    {
        Readwork();
        showflash();
    }

    protected void DDLname_SelectedIndexChanged(object sender, EventArgs e)
    {
        int i = DDLname.SelectedIndex;
        if (i > 0)
        {
            int curindex = i-1;
            DDLstore.SelectedIndex = curindex;//保存当前索引位置
            lbcurindex.Text = curindex.ToString();
            showflash();
        }
    }
    protected void CheckBoxW_CheckedChanged(object sender, EventArgs e)
    {
        lbcurindex.Text = "0";
        Readwork();
        showflash();
        CheckselectA.Checked = false;
        CkselectG.Checked = false;
    }
}
