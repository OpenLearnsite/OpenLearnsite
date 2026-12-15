using System;
using System.Collections.Generic;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Newtonsoft.Json.Linq;

/// <summary>
/// 教师端「Python 常用库」活动编辑页。
/// 与 pylibadd 相同的界面，额外回填已选库、当前起始代码与说明内容。
/// </summary>
public partial class Teacher_pylibedit : System.Web.UI.Page
{
    public const int PyLibLtype = 44;

    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        if (Request.QueryString["mcid"] == null || Request.QueryString["mid"] == null)
        {
            Response.Redirect("~/teacher/course.aspx", false);
            return;
        }

        if (!IsPostBack)
        {
            Master.Page.Title = LearnSite.Common.CookieHelp.SetMainPageTitle() + "Python常用库编辑";
            ShowMgid();
            missionview();
        }
        else
        {
            // 动态 CheckBox 必须在回发时重建，才能取到勾选值
            BindLibs(null);
        }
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

    private void missionview()
    {
        int mid = Int32.Parse(Request.QueryString["mid"].ToString());
        LearnSite.Model.Mission model = new LearnSite.BLL.Mission().GetModel(mid);
        if (model == null) return;

        Texttitle.Text = model.Mtitle;
        CheckPublish.Checked = model.Mpublish;
        mcontent.Value = HttpUtility.HtmlDecode(model.Mcontent ?? "");

        string mgid = model.Mgid.HasValue ? model.Mgid.Value.ToString() : "0";
        if (DDLMgid.Items.FindByValue(mgid) != null)
            DDLMgid.SelectedValue = mgid;

        if (!string.IsNullOrEmpty(model.Mexample))
        {
            HlExample.NavigateUrl = model.Mexample;
            HlExample.Text = "查看当前起始代码";
            HlExample.Visible = true;
        }
        else
        {
            HlExample.Visible = false;
        }

        BindLibs(ParseLibs(model.Mback));
    }

    private static HashSet<string> ParseLibs(string csv)
    {
        HashSet<string> set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (string.IsNullOrEmpty(csv)) return set;
        foreach (string raw in csv.Split(','))
        {
            string n = (raw ?? "").Trim();
            if (n.Length > 0) set.Add(n);
        }
        return set;
    }

    /// <summary>
    /// 扫描 pyodide 目录：主库始终可选，其余只保留不被本地包依赖的顶层库。
    /// selected 为 null 时不设置勾选（回发时由表单值恢复）。
    /// </summary>
    private void BindLibs(HashSet<string> selected)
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
                if (selected != null) cb.Checked = selected.Contains(name);
                PhLibs.Controls.Add(cb);
            }
        }
        catch (Exception ex)
        {
            LabelLibMsg.Text = "读取库列表失败：" + HttpUtility.HtmlEncode(ex.Message);
        }
    }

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

    protected void Btnedit_Click(object sender, EventArgs e)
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
            if (cb == null || !cb.Checked) continue;
            string pkg = cb.Attributes["data-pkg"];
            if (!string.IsNullOrEmpty(pkg)) libs.Add(pkg);
        }
        if (libs.Count == 0)
        {
            Labelmsg.Text = "请至少选择一个要加载的库！";
            return;
        }

        if (Request.QueryString["mcid"] == null || Request.QueryString["mid"] == null) return;

        string mcidstr = Request.QueryString["mcid"].ToString();
        int mcid = Int32.Parse(mcidstr);
        int mid = Int32.Parse(Request.QueryString["mid"].ToString());

        LearnSite.BLL.Mission missionbll = new LearnSite.BLL.Mission();
        LearnSite.Model.Mission old = missionbll.GetModel(mid);

        LearnSite.Model.Mission mission = new LearnSite.Model.Mission();
        mission.Mid = mid;
        mission.Mtitle = HttpUtility.HtmlEncode(title);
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

        // 未上传新文件时保留原起始代码路径
        mission.Mexample = old != null ? old.Mexample : "";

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

        string libstr = string.Join(",", libs.ToArray());
        while (libstr.Length > 200 && libs.Count > 1)
        {
            libs.RemoveAt(libs.Count - 1);
            libstr = string.Join(",", libs.ToArray());
        }
        if (libstr.Length > 200) libstr = libstr.Substring(0, 200);
        mission.Mback = libstr;

        missionbll.Update(mission);
        if (!string.IsNullOrEmpty(starterCode))
        {
            try { LearnSite.Common.FlowTask.Save(mid, starterCode, null); }
            catch { }
        }

        LearnSite.BLL.ListMenu lbll = new LearnSite.BLL.ListMenu();
        LearnSite.Model.ListMenu lmodel = new LearnSite.Model.ListMenu();
        lmodel.Lcid = mcid;
        lmodel.Lxid = mid;
        lmodel.Ltype = PyLibLtype;
        lmodel.Lshow = CheckPublish.Checked;
        lmodel.Ltitle = title;
        lbll.UpdateMenuThree(lmodel, PyLibLtype);
        ctlGauge.SaveByLxid(mcid, PyLibLtype, mid);

        System.Threading.Thread.Sleep(300);
        string lid = Request.QueryString["lid"] != null ? Request.QueryString["lid"].ToString() : "";
        if (lid != "")
        {
            Response.Redirect("~/teacher/pylibshow.aspx?mcid=" + mcid + "&mid=" + mid + "&lid=" + lid, false);
        }
        else
        {
            Response.Redirect("~/teacher/courseshow.aspx?cid=" + mcid, false);
        }
    }

    protected string myCid()
    {
        return Request.QueryString["mcid"] != null ? Request.QueryString["mcid"].ToString() : "";
    }

    protected void BtnCourse_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["mcid"] != null)
        {
            Response.Redirect("~/teacher/courseshow.aspx?cid=" + Request.QueryString["mcid"].ToString(), false);
        }
    }
}
