using System;
using System.Collections.Generic;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Newtonsoft.Json.Linq;

/// <summary>
/// 教师端「Python 常用库」活动添加页。
/// 从 ~/pyodide/pyodide-lock.json 与目录下实际存在的 wheel 动态得出可勾选的库，
/// 保存到 Mission.Mback（逗号分隔），Ltype=44 交给学生端新流程图页面加载。
/// </summary>
public partial class Teacher_pylibadd : System.Web.UI.Page
{
    /// <summary>Python常用库活动的 ListMenu.Ltype / Mission.Mcategory</summary>
    public const int PyLibLtype = 44;

    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        if (Request.QueryString["mcid"] == null)
        {
            Response.Redirect("~/teacher/course.aspx", false);
            return;
        }
        if (!IsPostBack)
        {
            Master.Page.Title = LearnSite.Common.CookieHelp.SetMainPageTitle() + "Python常用库添加";
            ShowMgid();
        }
        // 动态 CheckBox 必须在每次请求（含回发）都重建，否则回发时找不到控件、取不到勾选值。
        BindLibs();
    }

    private void ShowMgid()
    {
        LearnSite.Model.TeaCook tcook = new LearnSite.Model.TeaCook();
        int hid = tcook.Hid;

        LearnSite.BLL.Gauge gbll = new LearnSite.BLL.Gauge();
        DDLMgid.DataSource = gbll.GetListGauge(hid);
        DDLMgid.DataTextField = "Gtitle";
        DDLMgid.DataValueField = "Gid";
        DDLMgid.DataBind();
    }

    /// <summary>
    /// 扫描 pyodide 目录：只取本地已有 wheel、且不被其他本地包依赖的“顶层库”。
    /// 这样 mathplotlib/pandas 的依赖（pillow、pytz 等）不会出现在勾选列表里；
    /// 以后新增一个独立库的 wheel，会自动出现在这里。
    /// </summary>
    private void BindLibs()
    {
        try
        {
            string dir = Server.MapPath("~/pyodide/");
            string lockPath = Path.Combine(dir, "pyodide-lock.json");
            if (!File.Exists(lockPath))
            {
                LabelLibMsg.Text = "未找到 pyodide/pyodide-lock.json，暂时无法列出可用库。";
                return;
            }

            JObject root = JObject.Parse(File.ReadAllText(lockPath));
            JObject packages = root["packages"] as JObject;
            if (packages == null)
            {
                LabelLibMsg.Text = "pyodide-lock.json 格式异常，未找到 packages。";
                return;
            }

            Dictionary<string, JToken> local = new Dictionary<string, JToken>(StringComparer.OrdinalIgnoreCase);
            foreach (JProperty p in packages.Properties())
            {
                JToken v = p.Value;
                string file = (string)v["file_name"];
                if (string.IsNullOrEmpty(file)) continue;
                if (!file.EndsWith(".whl", StringComparison.OrdinalIgnoreCase)) continue;
                if (!File.Exists(Path.Combine(dir, file))) continue;
                local[p.Name] = v;
            }

            if (local.Count == 0)
            {
                LabelLibMsg.Text = "pyodide 目录下没有可用的 wheel 文件。";
                return;
            }

            HashSet<string> deps = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (KeyValuePair<string, JToken> kv in local)
            {
                JArray dep = kv.Value["depends"] as JArray;
                if (dep == null) continue;
                foreach (JToken d in dep)
                {
                    string dn = (string)d;
                    if (!string.IsNullOrEmpty(dn)) deps.Add(dn);
                }
            }

            // 主库即使被其他库依赖也要出现（例如 numpy 是 pandas/matplotlib 的依赖）；
            // 其他包只保留“不被本地包依赖”的顶层库，避免把 pillow/pytz/six 这类纯依赖列出来。
            HashSet<string> featured = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            featured.Add("numpy");
            featured.Add("pandas");
            featured.Add("matplotlib");
            featured.Add("opencv-python");

            List<string> names = new List<string>();
            foreach (string n in local.Keys)
            {
                if (!featured.Contains(n) && deps.Contains(n)) continue;
                if (n.EndsWith("-tests", StringComparison.OrdinalIgnoreCase)) continue;
                names.Add(n);
            }

            names.Sort(CompareLib);

            foreach (string name in names)
            {
                CheckBox cb = new CheckBox();
                cb.ID = "chk_" + name.Replace("-", "_").Replace(".", "_");
                cb.Text = DisplayName(name);
                cb.CssClass = "pylib-cell";
                cb.Attributes["data-pkg"] = name;
                cb.ToolTip = name;
                PhLibs.Controls.Add(cb);
            }
        }
        catch (Exception ex)
        {
            LabelLibMsg.Text = "读取库列表失败：" + HttpUtility.HtmlEncode(ex.Message);
        }
    }

    /// <summary>主库按固定顺序在前，其余按名称排序</summary>
    private static int CompareLib(string a, string b)
    {
        int ia = LibOrder(a), ib = LibOrder(b);
        if (ia != ib) return ia.CompareTo(ib);
        return string.Compare(a, b, StringComparison.OrdinalIgnoreCase);
    }

    private static int LibOrder(string name)
    {
        switch ((name ?? "").ToLowerInvariant())
        {
            case "numpy": return 0;
            case "pandas": return 1;
            case "matplotlib": return 2;
            case "opencv-python": return 3;
            default: return 100;
        }
    }

    private static string DisplayName(string name)
    {
        switch ((name ?? "").ToLowerInvariant())
        {
            case "numpy": return "numpy（数值计算）";
            case "pandas": return "pandas（数据处理）";
            case "matplotlib": return "matplotlib（绘图）";
            case "opencv-python": return "opencv-python（图像处理）";
            default: return name;
        }
    }

    protected void Btnadd_Click(object sender, EventArgs e)
    {
        string title = Texttitle.Text.Trim();
        if (title.Length == 0)
        {
            Labelmsg.Text = "请填写活动标题！";
            return;
        }

        List<string> libs = new List<string>();
        foreach (Control c in PhLibs.Controls)
        {
            CheckBox cb = c as CheckBox;
            if (cb == null) continue;
            if (!cb.Checked) continue;
            string pkg = cb.Attributes["data-pkg"];
            if (!string.IsNullOrEmpty(pkg)) libs.Add(pkg);
        }
        if (libs.Count == 0)
        {
            Labelmsg.Text = "请至少选择一个要加载的库！";
            return;
        }

        if (Request.QueryString["mcid"] == null) return;

        string mcidstr = Request.QueryString["mcid"].ToString();
        int mcid = Int32.Parse(mcidstr);

        LearnSite.BLL.Mission missionbll = new LearnSite.BLL.Mission();
        LearnSite.BLL.ListMenu lbll = new LearnSite.BLL.ListMenu();
        int maxSort = lbll.GetMaxLsort(mcid) + 1;

        LearnSite.Model.Mission mission = new LearnSite.Model.Mission();
        mission.Mcid = mcid;
        mission.Mtitle = HttpUtility.HtmlEncode(title);
        mission.Msort = maxSort;
        mission.Mupload = true;
        mission.Mcategory = PyLibLtype;
        mission.Mpublish = CheckPublish.Checked;
        string fckstr = LearnSite.Common.MarkdownContentGuard.NormalizeCodeFences(mcontent.Value);
        mission.Mcontent = HttpUtility.HtmlEncode(fckstr);
        mission.Mfiletype = "py";
        mission.Mdate = DateTime.Now;
        mission.Mhit = 0;
        mission.Mgroup = false;
        mission.Mgid = DDLMgid.SelectedValue == "" ? 0 : Int32.Parse(DDLMgid.SelectedValue);

        // 起始代码：上传 .py 后既保存路径（示例文件），也把内容写入 Mcode，
        // 学生端画板的代码面板打开即显示这段代码。
        string starterCode = null;
        if (Fupload.HasFile)
        {
            string pyfilename = Fupload.FileName;
            string savePath = LearnSite.Store.CourseStore.GetSaveUrl("Course", mcidstr);
            string shortFileName = Path.GetFileName(pyfilename);
            string savefilename = savePath + shortFileName;
            string pypath = Server.MapPath(savefilename);
            Fupload.SaveAs(pypath);
            mission.Mexample = savefilename;
            try { starterCode = File.ReadAllText(pypath); }
            catch { starterCode = null; }
        }

        // Mback 复用于本活动类型：逗号分隔的库名清单（nvarchar(200)）
        string libstr = string.Join(",", libs.ToArray());
        while (libstr.Length > 200 && libs.Count > 1)
        {
            libs.RemoveAt(libs.Count - 1);
            libstr = string.Join(",", libs.ToArray());
        }
        if (libstr.Length > 200) libstr = libstr.Substring(0, 200);
        mission.Mback = libstr;

        int mid = missionbll.Add(mission);
        // Mission.Add 的插入列不含 Mcode，起始代码需在拿到 Mid 后单独写入
        if (!string.IsNullOrEmpty(starterCode))
        {
            try { LearnSite.Common.FlowTask.Save(mid, starterCode, null); }
            catch { }
        }

        LearnSite.Model.ListMenu lmodel = new LearnSite.Model.ListMenu();
        lmodel.Lcid = mcid;
        lmodel.Lshow = CheckPublish.Checked;
        lmodel.Lsort = maxSort;
        lmodel.Ltitle = title;
        lmodel.Ltype = PyLibLtype;
        lmodel.Lxid = mid;
        int newLid = lbll.Add(lmodel);
        ctlGauge.SaveTo(newLid, mcid, PyLibLtype, mid);

        System.Threading.Thread.Sleep(300);
        Response.Redirect("~/teacher/courseshow.aspx?cid=" + mcid.ToString(), false);
    }

    protected string myCid()
    {
        return Request.QueryString["mcid"] != null ? Request.QueryString["mcid"].ToString() : "";
    }

    protected void BtnCourse_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["mcid"] != null)
        {
            string cid = Request.QueryString["mcid"].ToString();
            Response.Redirect("~/teacher/courseshow.aspx?cid=" + cid, false);
        }
    }
}
