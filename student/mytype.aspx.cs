using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Student_mytype : System.Web.UI.Page
{
    LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
    /// <summary>当前班级实际生效的级别串，形如 "5,6,13"；"*" 表示全部级别</summary>
    private string levelStr = "";
    /// <summary>本年级可练的范文清单（Tid 顺序 = 下拉框顺序 = 进度表顺序），只查一次</summary>
    private DataTable dtTid = null;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            LearnSite.Common.CookieHelp.KickStudent();
            Response.Buffer = true;
            Response.ExpiresAbsolute = DateTime.Now.AddSeconds(-1);
            Response.Expires = 0;
            Response.CacheControl = "no-cache";
            showlimittids();//先算级别，后面取随机范文和下拉框都要用
            if (!IsPostBack)
            {
                if (Request.QueryString["tid"] != null)
                {
                    showsimple();
                }
                else
                {
                    showfirstsimple();
                }
                showalltid();//要放在范文确定之后，下拉框才能标出当前选中项
                showtyper();
                showTcBoot();
            }
            else
            {
                System.Threading.Thread.Sleep(500);//重新加载，延时0.5秒，防止乱刷屏，导致数据库锁定
            }
        }
        else
        {
            LearnSite.Common.CookieHelp.JudgeStudentCookies();
        }
    }
    /// <summary>
    /// 文章打字计时秒数，0 表示不限时（打完文章即保存）
    /// </summary>
    protected string GetTypeLimitSeconds()
    {
        string setting = LearnSite.Common.XmlHelp.GetTypeName("ArticleTypeSeconds");
        int seconds = 0;
        if (int.TryParse(setting, out seconds) && seconds > 0)
        {
            return seconds.ToString();
        }
        return "0";
    }
    /// <summary>
    /// 取本班可练的级别（任教教师在 typerset.aspx 按教师个人设置的；没设置就是本年级上下册 + 经典短文）
    /// </summary>
    private void showlimittids()
    {
        int teacherHid = cook.Rhid;
        if (teacherHid <= 0)
        {
            string rhid = new LearnSite.BLL.Room().GetRoomRhid(cook.Sgrade, cook.Sclass);
            int.TryParse(rhid, out teacherHid);
        }
        levelStr = LearnSite.Common.TypeLevels.ResolveFor(teacherHid, cook.Sgrade);
        Labeltids.Text = levelStr;//留给排查用，页面上不显示
    }

    /// <summary>
    /// 按级别生成范文下拉（optgroup = 上/下册），课文名直接当选项文字
    /// </summary>
    private void showalltid()
    {
        LearnSite.BLL.Typer tp = new LearnSite.BLL.Typer();
        if (dtTid == null) dtTid = tp.ShowTidByLevels(levelStr);
        DataTable lv = tp.ShowAllLevels();
        string curTid = LTid.Text.Trim();

        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        int lastLv = -999;
        bool open = false;
        for (int i = 0; i < dtTid.Rows.Count; i++)
        {
            int lvNo;
            if (!int.TryParse(dtTid.Rows[i]["Tlevel"].ToString(), out lvNo)) lvNo = 0;
            if (lvNo != lastLv)
            {
                if (open) sb.Append("</optgroup>");
                sb.Append("<optgroup label=\"");
                sb.Append(HttpUtility.HtmlAttributeEncode(LearnSite.Common.TypeLevels.Title(lv, lvNo)));
                sb.Append("\">");
                open = true;
                lastLv = lvNo;
            }
            string tid = dtTid.Rows[i]["Tid"].ToString();
            string title = dtTid.Rows[i]["Ttitle"].ToString();
            int lesson;
            if (int.TryParse(dtTid.Rows[i]["Tlesson"].ToString(), out lesson) && lesson > 0)
            {
                title = lesson.ToString("00") + "　" + title;
            }
            sb.Append("<option value=\"mytype.aspx?Tid=");
            sb.Append(tid);
            sb.Append("\"");
            if (tid == curTid) sb.Append(" selected=\"selected\"");
            sb.Append(">");
            sb.Append(HttpUtility.HtmlEncode(title));
            sb.Append("</option>");
        }
        if (open) sb.Append("</optgroup>");
        LiteralTidOptions.Text = sb.ToString();
    }
    /// <summary>
    /// 未启用
    /// </summary>
    private void showTidtyper()
    {
        string Tid = LTid.Text;
        if (Tid != "" && LearnSite.Common.WordProcess.IsNum(Tid))
        {
            LearnSite.BLL.Ptyper pt = new LearnSite.BLL.Ptyper();
            GVTyper.DataSource = pt.ShowTypeScore(Int32.Parse(Tid));
            GVTyper.DataBind();
        }
    }
    private void showtyper()
    {
        int Sgrade = cook.Sgrade;
        int Sclass = cook.Sclass;
        LearnSite.BLL.Ptyper pt = new LearnSite.BLL.Ptyper();
        // 班级排行榜只显示全班前20位同学（按学号去重）
        GVTyper.DataSource = LimitByStudent(pt.ShowClassTypeScore(Sgrade, Sclass), 20);
        GVTyper.DataBind();

        string Tid = LTid.Text;
        string url = "~/student/typerclass.aspx?Tid=" + Tid;
        HyperLink2.NavigateUrl = url;
    }

    /// <summary>
    /// 默认范文 = 本年级第一课（不再随机）。
    /// 服务端不知道浏览器里的进度，前端 typecourse.js 会再纠正到「第一个未通过的课」。
    /// </summary>
    private void showfirstsimple()
    {
        LearnSite.BLL.Typer tp = new LearnSite.BLL.Typer();
        if (dtTid == null) dtTid = tp.ShowTidByLevels(levelStr);
        if (dtTid.Rows.Count == 0) return;

        LearnSite.Model.Typer tmodel = tp.GetModel(Int32.Parse(dtTid.Rows[0]["Tid"].ToString()));
        if (tmodel == null) return;

        LTid.Text = tmodel.Tid.ToString();
        Ttitle.Text = tmodel.Ttitle;
        Literal1.Text = Cut(tmodel.Tcontent);
    }

    /// <summary>
    /// 指定打字范文
    /// </summary>
    private void showsimple()
    {
        string Tid = Request.QueryString["tid"].ToString();
        if (LearnSite.Common.WordProcess.IsNum(Tid))
        {
            LearnSite.Model.Typer tmodel = new LearnSite.Model.Typer();
            LearnSite.BLL.Typer tp = new LearnSite.BLL.Typer();
            tmodel = tp.GetModel(Int32.Parse(Tid));
            if (tmodel == null) return;

            LTid.Text = Tid;
            Ttitle.Text = tmodel.Ttitle;
            Literal1.Text = Cut(tmodel.Tcontent);
        }
    }

    /// <summary>
    /// 文章长度截断（学生页只显示前 210 字，按原始字符串计）
    /// </summary>
    private static string Cut(string str)
    {
        if (str == null) return "";
        int lim = 210;
        return str.Length > lim ? str.Substring(0, lim) : str;
    }

    /// <summary>
    /// 输出 window.TC_BOOT：课程顺序 = 下拉框顺序，typecourse.js 用它算下一课 / 渲染进度表
    /// </summary>
    private void showTcBoot()
    {
        if (dtTid == null) dtTid = new LearnSite.BLL.Typer().ShowTidByLevels(levelStr);
        DataTable lv = new LearnSite.BLL.Typer().ShowAllLevels();
        string cur = LTid.Text.Trim();

        StringBuilder sb = new StringBuilder();
        sb.Append("{mod:\"cn\",stu:\"");
        sb.Append(J(cook.Snum));
        sb.Append("\",base:\"mytype.aspx\",param:\"Tid\",cur:\"");
        sb.Append(J(cur));
        sb.Append("\",courses:[");
        for (int i = 0; i < dtTid.Rows.Count; i++)
        {
            if (i > 0) sb.Append(",");
            int lvNo, ls;
            if (!int.TryParse(dtTid.Rows[i]["Tlevel"].ToString(), out lvNo)) lvNo = 0;
            if (!int.TryParse(dtTid.Rows[i]["Tlesson"].ToString(), out ls)) ls = 0;
            sb.Append("{id:\"").Append(J(dtTid.Rows[i]["Tid"].ToString())).Append("\"");
            sb.Append(",lv:").Append(lvNo);
            sb.Append(",lvt:\"").Append(J(LearnSite.Common.TypeLevels.Title(lv, lvNo))).Append("\"");
            sb.Append(",ls:").Append(ls);
            sb.Append(",t:\"").Append(J(dtTid.Rows[i]["Ttitle"].ToString())).Append("\"}");
        }
        sb.Append("]}");
        LiteralTcBoot.Text = "<script type=\"text/javascript\">window.TC_BOOT=" + sb.ToString() + ";</script>";
    }

    /// <summary>JS 字符串转义（含 &lt; 防 &lt;/script&gt; 截断）</summary>
    private static string J(string s)
    {
        if (s == null) return "";
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < s.Length; i++)
        {
            char c = s[i];
            switch (c)
            {
                case '\\': sb.Append("\\\\"); break;
                case '"': sb.Append("\\\""); break;
                case '\r': sb.Append("\\r"); break;
                case '\n': sb.Append("\\n"); break;
                case '\t': sb.Append("\\t"); break;
                case '<': sb.Append("\\u003c"); break;
                case '>': sb.Append("\\u003e"); break;
                case '&': sb.Append("\\u0026"); break;
                default:
                    if (c < ' ') sb.Append("\\u").Append(((int)c).ToString("x4"));
                    else sb.Append(c);
                    break;
            }
        }
        return sb.ToString();
    }

    /// <summary>按学号去重并截取前 top 位同学</summary>
    private static DataSet LimitByStudent(DataSet ds, int top)
    {
        if (ds == null || ds.Tables.Count == 0) return ds;
        DataTable src = ds.Tables[0];
        DataTable dst = src.Clone();
        HashSet<string> seen = new HashSet<string>();
        for (int i = 0; i < src.Rows.Count && seen.Count < top; i++)
        {
            string snum = src.Rows[i]["Psnum"] == DBNull.Value ? "" : src.Rows[i]["Psnum"].ToString().Trim();
            string key = snum == "" ? ("__row" + i) : snum;
            if (seen.Contains(key)) continue;
            seen.Add(key);
            dst.ImportRow(src.Rows[i]);
        }
        DataSet result = new DataSet();
        result.Tables.Add(dst);
        return result;
    }

    protected void GVTyper_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridView theGrid = sender as GridView;  
        int newPageIndex = 0;
        if (-2 == e.NewPageIndex)
        { 
            TextBox txtNewPageIndex = null;

            GridViewRow pagerRow = theGrid.BottomPagerRow;

            if (null != pagerRow)
            {
                txtNewPageIndex = pagerRow.FindControl("txtNewPageIndex") as TextBox;   
            }

            if (null != txtNewPageIndex)
            {

                newPageIndex = int.Parse(txtNewPageIndex.Text) - 1; 
            }
        }
        else
        {
            newPageIndex = e.NewPageIndex;
        }
        newPageIndex = newPageIndex < 0 ? 0 : newPageIndex;
        newPageIndex = newPageIndex >= theGrid.PageCount ? theGrid.PageCount - 1 : newPageIndex;
        theGrid.PageIndex = newPageIndex;
        showtyper(); 
    }
    protected void GVTyper_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowIndex > -1)
        {
            e.Row.Cells[0].Text = Convert.ToString(GVTyper.PageIndex * GVTyper.PageSize + e.Row.RowIndex + 1);
        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes.Add("onmouseover", "currentcolor=this.style.backgroundColor;this.style.backgroundColor='#E1E8E1',this.style.fontWeight='';");
            e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor=currentcolor,this.style.fontWeight='';");
            e.Row.Attributes.Add("onclick", "this.style.backgroundColor='#D8E0D8'; this.style.color='buttontext';this.style.cursor='default';");
        }
    }
}
