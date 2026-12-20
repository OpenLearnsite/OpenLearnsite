using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Student_mychinese : System.Web.UI.Page
{
    /// <summary>当前班级实际生效的级别串，形如 "5,6,13"；"*" 表示全部级别</summary>
    private string levelStr = "";
    /// <summary>当前词库（Nid），支持 ?Nid= 直接定位到某一课</summary>
    private string curNid = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            if (!IsPostBack)
            {
                showChinese();
            }
        }
        else
        {
            LearnSite.Common.CookieHelp.JudgeStudentCookies();
        }
    }

    /// <summary>
    /// 按级别取词库（与中文文章同一套口径：本年级上册 + 下册 + 拓展）
    /// </summary>
    private void showChinese()
    {
        LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
        int teacherHid = cook.Rhid;
        if (teacherHid <= 0)
        {
            string rhid = new LearnSite.BLL.Room().GetRoomRhid(cook.Sgrade, cook.Sclass);
            int.TryParse(rhid, out teacherHid);
        }
        levelStr = LearnSite.Common.TypeLevels.ResolveFor(teacherHid, cook.Sgrade);

        LearnSite.BLL.Chinese cbll = new LearnSite.BLL.Chinese();
        DataTable dt = cbll.ShowByLevels(levelStr);
        DataTable lv = cbll.ShowAllLevels();

        curNid = PickNid(dt);

        StringBuilder sb = new StringBuilder();
        int lastLv = -999;
        bool open = false;
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            int lvNo;
            if (!int.TryParse(dt.Rows[i]["Nlevel"].ToString(), out lvNo)) lvNo = 0;
            if (lvNo != lastLv)
            {
                if (open) sb.Append("</optgroup>");
                sb.Append("<optgroup label=\"");
                sb.Append(HttpUtility.HtmlAttributeEncode(LevelTitle(lv, lvNo)));
                sb.Append("\">");
                open = true;
                lastLv = lvNo;
            }
            string nid = dt.Rows[i]["Nid"].ToString();
            string title = dt.Rows[i]["Ntitle"].ToString();
            int lesson;
            if (int.TryParse(dt.Rows[i]["Nlesson"].ToString(), out lesson) && lesson > 0)
            {
                // 标题本身已带课号（"1 大青树下的小学"）时不再重复加
                if (!title.StartsWith(lesson.ToString())) title = lesson.ToString("00") + "　" + title;
            }
            sb.Append("<option value=\"");
            sb.Append(nid);
            sb.Append("\"");
            if (nid == curNid) sb.Append(" selected=\"selected\"");
            sb.Append(">");
            sb.Append(HttpUtility.HtmlEncode(title));
            sb.Append("</option>");
        }
        if (open) sb.Append("</optgroup>");
        LiteralNidOptions.Text = sb.ToString();

        if (curNid != "") Lbnid.Text = curNid;
        else if (dt.Rows.Count > 0) Lbnid.Text = dt.Rows[0]["Nid"].ToString();

        LiteralTcBoot.Text = "<script type=\"text/javascript\">window.TC_BOOT="
            + BuildBoot(dt, lv, curNid, cook) + ";</script>";
    }

    /// <summary>
    /// 当前课：优先 ?Nid=（必须在本书级别范围内，越界就退回第一课）；
    /// 没带参数时给第一课 —— 浏览器里的真实进度由 typecourse.js 再纠正到「第一个未通过的课」。
    /// </summary>
    private string PickNid(DataTable dt)
    {
        string q = Request.QueryString["nid"];
        if (!string.IsNullOrEmpty(q))
        {
            q = q.Trim();
            if (LearnSite.Common.WordProcess.IsNum(q))
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (dt.Rows[i]["Nid"].ToString() == q) return q;
                }
            }
        }
        return dt.Rows.Count > 0 ? dt.Rows[0]["Nid"].ToString() : "";
    }

    /// <summary>
    /// 输出 window.TC_BOOT（课程顺序 = 下拉框顺序，typecourse.js 用它算下一课/进度表）
    /// </summary>
    private string BuildBoot(DataTable dt, DataTable lv, string cur, LearnSite.Model.Cook cook)
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("{mod:\"py\",stu:\"");
        sb.Append(J(cook.Snum));
        sb.Append("\",base:\"mychinese.aspx\",param:\"Nid\",cur:\"");
        sb.Append(J(cur));
        sb.Append("\",courses:[");
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            if (i > 0) sb.Append(",");
            int lvNo, ls;
            if (!int.TryParse(dt.Rows[i]["Nlevel"].ToString(), out lvNo)) lvNo = 0;
            if (!int.TryParse(dt.Rows[i]["Nlesson"].ToString(), out ls)) ls = 0;
            sb.Append("{id:\"").Append(J(dt.Rows[i]["Nid"].ToString())).Append("\"");
            sb.Append(",lv:").Append(lvNo);
            sb.Append(",lvt:\"").Append(J(LevelTitle(lv, lvNo))).Append("\"");
            sb.Append(",ls:").Append(ls);
            sb.Append(",t:\"").Append(J(dt.Rows[i]["Ntitle"].ToString())).Append("\"}");
        }
        sb.Append("]}");
        return sb.ToString();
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

    private static string LevelTitle(DataTable levels, int level)
    {
        if (levels != null)
        {
            for (int i = 0; i < levels.Rows.Count; i++)
            {
                int lv;
                if (int.TryParse(levels.Rows[i]["Nllevel"].ToString(), out lv) && lv == level)
                    return levels.Rows[i]["Nltitle"].ToString();
            }
        }
        return "第" + level + "级";
    }
}
