using System;
using System.IO;
using System.Web;
using System.Web.UI;

public partial class vibeoffice_open : System.Web.UI.Page
{
    protected bool ShowShell = false;
    protected string ConfigJson = "null";
    protected string AppLabel = "";
    protected string ModeText = "";
    protected string ModeClass = "";
    protected string AppUrl = "";
    protected string Look = "paper2016";
    protected string HintText = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        int lid = ResolveLid();
        if (lid <= 0)
        {
            HintText = "没有识别到活动编号。请从学案进入本活动，或在本页地址后面带上 ?lid=活动编号。";
            return;
        }

        LearnSite.BLL.ListMenu lbll = new LearnSite.BLL.ListMenu();
        LearnSite.Model.ListMenu lmodel = lbll.GetModel(lid);
        if (lmodel == null || !lmodel.Lxid.HasValue)
        {
            HintText = "该活动不存在，可能已被删除。";
            return;
        }

        bool isStu = LearnSite.Common.CookieHelp.IsStudentLogin();
        bool isTea = LearnSite.Common.CookieHelp.IsTeacherLogin();
        if (!isStu && !isTea)
        {
            HintText = "请先在平台登录学生或教师账号，再从学案进入该活动。";
            return;
        }

        int lxid = lmodel.Lxid.Value;
        int cid = Convert.ToInt32(lmodel.Lcid);

        LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
        string snum = isStu ? (cook.Snum == null ? "" : cook.Snum.Trim()) : "";
        if (isStu && snum.Length == 0)
        {
            HintText = "读取学生信息失败，请退出后重新登录。";
            return;
        }

        bool viewing = false;
        if (!isStu && LearnSite.Common.CookieHelp.IsTeacherLogin())
        {
            // 教师查看指定学生的作品：workcheck 的在线预览入口
            string viewNum = Request.QueryString["num"];
            if (viewNum != null && IsSafeNum(viewNum))
            {
                snum = viewNum.Trim();
                viewing = true;
            }
        }

        string title = "";
        string help = "";
        LearnSite.Model.Mission mmodel = null;
        try
        {
            mmodel = new LearnSite.BLL.Mission().GetModel(lxid);
            if (mmodel != null)
            {
                title = mmodel.Mtitle;
                help = HttpUtility.HtmlDecode(mmodel.Mcontent == null ? "" : mmodel.Mcontent);
            }
        }
        catch
        {
        }
        if (string.IsNullOrEmpty(title)) title = lmodel.Ltitle;

        // 活动地址没带参数时用活动配置兜底：Mfiletype 存编辑器类型，Mexample 里存 look / coop（旧数据可能带 app）
        string appQuery = Request.QueryString["app"];
        string app = NormalizeApp(appQuery == null ? ResolveAppFromMission(mmodel) : appQuery);
        // 界面主题：经典 / 纸张 / 纸张2016，同样由活动配置兜底
        string lookQuery = Request.QueryString["look"];
        Look = NormalizeLook(lookQuery == null || lookQuery.Trim().Length == 0
            ? (mmodel == null ? "" : QueryValue(mmodel.Mexample, "look"))
            : lookQuery);

        string defExt = DefaultExt(app);
        string curExt = defExt;
        string mtime = "";
        bool hasDoc = false;
        int gid = 0;
        bool leader = false;
        int version = 0;
        string root = Server.MapPath("~/vibeoffice/data");

        // 协作模式：活动参数 coop=1；同组学生共用 _g{组号}.{扩展名}，组号实时取 Students.Sgroup
        string coopQuery = Request.QueryString["coop"];
        bool coop = NormalizeCoop(coopQuery == null || coopQuery.Trim().Length == 0
            ? (mmodel == null ? "" : QueryValue(mmodel.Mexample, "coop"))
            : coopQuery);

        // 范例锁定：仅 Word 活动可用，学生只能在范例中补充纯文本
        string lockQuery = Request.QueryString["lock"];
        bool tplLock = NormalizeCoop(lockQuery == null || lockQuery.Trim().Length == 0
            ? (mmodel == null ? "" : QueryValue(mmodel.Mexample, "lock"))
            : lockQuery) && app == "quire";

        if (isStu && coop)
        {
            try
            {
                LearnSite.Model.Students stu = new LearnSite.BLL.Students().GetModel(cook.Sid);
                if (stu != null && stu.Sgroup.HasValue && stu.Sgroup.Value > 0)
                {
                    gid = stu.Sgroup.Value;
                    leader = stu.Sleader;
                }
            }
            catch
            {
            }
            if (gid <= 0)
            {
                HintText = "本活动为小组协作，你还没有分组。请联系老师完成分组后再进入。";
                return;
            }
        }
        else if (isTea && coop)
        {
            // 教师只读查看某组（workcheck / circleshow 的组文件预览入口）
            int viewGid = ParseInt(Request.QueryString["gid"]);
            if (viewGid > 0)
            {
                gid = viewGid;
                viewing = true;
            }
        }

        bool groupMode = coop && gid > 0;
        string groupDir = "";

        if (groupMode)
        {
            if (isStu)
            {
                groupDir = Path.Combine(root, cook.Syear.ToString(), cook.Sgrade.ToString(),
                    cook.Sclass.ToString(), cid.ToString(), lxid.ToString());
                string foundExt;
                string foundTime;
                if (TryFindDoc(groupDir, "_g" + gid, app, out foundExt, out foundTime))
                {
                    hasDoc = true;
                    curExt = foundExt;
                    mtime = foundTime;
                }
            }
            else
            {
                string foundExt;
                string foundTime;
                string foundDir;
                if (FindGroupDoc(root, cid, lxid, gid, app, out foundExt, out foundTime, out foundDir))
                {
                    hasDoc = true;
                    curExt = foundExt;
                    mtime = foundTime;
                    groupDir = foundDir;
                }
            }
            if (groupDir.Length > 0) version = ReadMetaVersion(groupDir, gid);
        }
        else
        {
            int dirYear = cook.Syear;
            int dirGrade = cook.Sgrade;
            int dirClass = cook.Sclass;
            if (viewing)
            {
                // 教师查看时按该学生作品记录里的学年/年级/班级定位
                LearnSite.Model.Works wm = new LearnSite.BLL.Works().GetModelByStu(lxid, snum);
                if (wm != null)
                {
                    dirYear = wm.Wyear.HasValue ? wm.Wyear.Value : 0;
                    dirGrade = wm.Wgrade.HasValue ? wm.Wgrade.Value : 0;
                    dirClass = wm.Wclass.HasValue ? wm.Wclass.Value : 0;
                }
            }

            if (snum.Length > 0)
            {
                // 主路径与平台作品目录一致：data/学年/年级/班级/课程/活动
                string layered = Path.Combine(root, dirYear.ToString(), dirGrade.ToString(),
                    dirClass.ToString(), cid.ToString(), lxid.ToString());
                string foundExt;
                string foundTime;
                if (TryFindDoc(layered, snum, app, out foundExt, out foundTime))
                {
                    hasDoc = true;
                    curExt = foundExt;
                    mtime = foundTime;
                }
                else if (TryFindDoc(Path.Combine(root, lid.ToString()), snum, app, out foundExt, out foundTime))
                {
                    // 兼容早期扁平结构：data/{活动编号}/{学号}.ext
                    hasDoc = true;
                    curExt = foundExt;
                    mtime = foundTime;
                }
            }
        }

        ShowShell = true;
        AppLabel = AppLabelOf(app);
        AppUrl = "app/" + app + "/index.html?new";
        if (isStu)
        {
            ModeText = coop ? "小组协作" : "学生编辑";
            ModeClass = "is-edit";
        }
        else
        {
            ModeText = "教师预览";
            ModeClass = "is-preview";
            if (viewing)
            {
                ModeText = groupMode ? "查看小组作品" : "查看学生作品";
            }
        }

        // 老师提供的范例文件：data/_tpl/{活动编号}.{扩展名}，学生还没有作品时先打开它
        string tplExt = "";
        string tplTime = "";
        bool hasTpl = TryFindDoc(Server.MapPath("~/vibeoffice/data/_tpl"), lxid.ToString(), app, out tplExt, out tplTime);
        string tplUrl = hasTpl ? ("api/file.aspx?tpl=1&mid=" + lxid) : "";
        string tplName = hasTpl ? (SafeName(title) + "." + tplExt) : "";

        string fileName = SafeName(title) + "." + curExt;
        string fileUrl = groupMode
            ? ("api/file.aspx?lid=" + lid + "&gid=" + gid
                + (viewing && Request.QueryString["score"] == "1" ? "&score=1" : ""))
            : ("api/file.aspx?lid=" + lid + "&num=" + HttpUtility.UrlEncode(snum));
        string saveUrl = "api/save.aspx?lid=" + lid;
        string returnUrl = "../student/program.aspx?lid=" + lid;

        ConfigJson = "{"
            + "lid:" + lid + ","
            + "lxid:" + lxid + ","
            + "cid:" + cid + ","
            + "app:" + JsonString(app) + ","
            + "mode:" + JsonString(isStu ? "edit" : "preview") + ","
            + "coop:" + (coop ? "true" : "false") + ","
            + "tplLock:" + (tplLock ? "true" : "false") + ","
            + "gid:" + gid + ","
            + "leader:" + (leader ? "true" : "false") + ","
            + "version:" + version + ","
            + "score:0,"
            + "snum:" + JsonString(snum) + ","
            + "hasDoc:" + (hasDoc ? "true" : "false") + ","
            + "mtime:" + JsonString(mtime) + ","
            + "fileName:" + JsonString(fileName) + ","
            + "title:" + JsonString(title) + ","
            + "help:" + JsonString(help) + ","
            + "fileUrl:" + JsonString(fileUrl) + ","
            + "presenceUrl:" + JsonString("api/presence.aspx?lid=" + lid) + ","
            + "assignUrl:" + JsonString("api/assign.aspx?lid=" + lid) + ","
            + "tplUrl:" + JsonString(tplUrl) + ","
            + "tplName:" + JsonString(tplName) + ","
            + "saveUrl:" + JsonString(saveUrl) + ","
            + "appUrl:" + JsonString(AppUrl) + ","
            + "returnUrl:" + JsonString(returnUrl)
            + "}";
    }

    /// <summary>
    /// 活动编号：优先取地址参数，其次从嵌入页的来路（student/iframe.aspx?lid=）里取
    /// </summary>
    private int ResolveLid()
    {
        int lid = ParseInt(Request.QueryString["lid"]);
        if (lid > 0) return lid;

        Uri referrer = Request.UrlReferrer;
        if (referrer != null && !string.IsNullOrEmpty(referrer.Query))
        {
            System.Collections.Specialized.NameValueCollection q = HttpUtility.ParseQueryString(referrer.Query);
            lid = ParseInt(q["lid"]);
        }
        return lid;
    }

    private static int ParseInt(string value)
    {
        int result;
        if (!string.IsNullOrEmpty(value) && int.TryParse(value.Trim(), out result) && result > 0) return result;
        return 0;
    }

    private static string QueryValue(string url, string key)
    {
        if (string.IsNullOrEmpty(url)) return "";
        int index = url.IndexOf('?');
        if (index < 0 || index == url.Length - 1) return "";
        System.Collections.Specialized.NameValueCollection nv = HttpUtility.ParseQueryString(url.Substring(index));
        return nv[key] == null ? "" : nv[key];
    }

    private static string ResolveAppFromMission(LearnSite.Model.Mission mmodel)
    {
        if (mmodel == null) return "";
        string ft = (mmodel.Mfiletype == null ? "" : mmodel.Mfiletype.Trim().ToLowerInvariant());
        if (ft == "quire" || ft == "ledger" || ft == "lectern") return ft;
        return QueryValue(mmodel.Mexample, "app");
    }

    private static string NormalizeApp(string value)
    {
        string app = (value == null ? "" : value.Trim().ToLowerInvariant());
        switch (app)
        {
            case "ledger":
            case "sheet":
            case "excel":
                return "ledger";
            case "lectern":
            case "slide":
            case "slides":
            case "ppt":
                return "lectern";
            case "quire":
            case "doc":
            case "word":
            case "text":
                return "quire";
            default:
                return "quire";
        }
    }

    private static bool IsSafeNum(string num)
    {
        if (string.IsNullOrEmpty(num) || num.Trim().Length == 0 || num.Length > 30) return false;
        foreach (char c in num.Trim())
        {
            if (!(char.IsLetterOrDigit(c) || c == '-' || c == '_')) return false;
        }
        return true;
    }

    private static bool NormalizeCoop(string value)
    {
        string v = (value == null ? "" : value.Trim().ToLowerInvariant());
        return v == "1" || v == "true" || v == "yes";
    }

    /// <summary>
    /// 教师查看小组文档：在 data/{学年}/{年级}/{班级}/{课程}/{活动}/ 下找 _g{组号}.{ext}
    /// </summary>
    private static bool FindGroupDoc(string root, int cid, int lxid, int gid, string app,
        out string ext, out string mtime, out string dirFound)
    {
        ext = "";
        mtime = "";
        dirFound = "";
        if (!Directory.Exists(root)) return false;

        string[] years = Directory.GetDirectories(root);
        foreach (string y in years)
        {
            if (Path.GetFileName(y).StartsWith("_")) continue;
            foreach (string g in Directory.GetDirectories(y))
            {
                foreach (string c in Directory.GetDirectories(g))
                {
                    string dir = Path.Combine(c, cid.ToString(), lxid.ToString());
                    string foundExt;
                    string foundTime;
                    if (TryFindDoc(dir, "_g" + gid, app, out foundExt, out foundTime))
                    {
                        ext = foundExt;
                        mtime = foundTime;
                        dirFound = dir;
                        return true;
                    }
                }
            }
        }
        return false;
    }

    /// <summary>
    /// 读取协作版本号：_g{组号}.meta.json 里的 version
    /// </summary>
    private static int ReadMetaVersion(string dir, int gid)
    {
        if (string.IsNullOrEmpty(dir)) return 0;
        string metaPath = Path.Combine(dir, "_g" + gid + ".meta.json");
        if (!File.Exists(metaPath)) return 0;
        try
        {
            string json = File.ReadAllText(metaPath);
            System.Text.RegularExpressions.Match m = System.Text.RegularExpressions.Regex.Match(
                json, "\"version\"\\s*:\\s*(\\d+)");
            int v;
            if (m.Success && int.TryParse(m.Groups[1].Value, out v) && v > 0) return v;
        }
        catch
        {
        }
        return 0;
    }

    private static string NormalizeLook(string value)
    {
        string look = (value == null ? "" : value.Trim().ToLowerInvariant());
        if (look == "classic" || look == "paper") return look;
        // 未配置时默认“纸张2016”
        return "paper2016";
    }

    private static string AppLabelOf(string app)
    {
        switch (app)
        {
            case "ledger":
                return "电子表格";
            case "lectern":
                return "演示文稿";
            default:
                return "文字处理";
        }
    }

    private static string DefaultExt(string app)
    {
        switch (app)
        {
            case "ledger":
                return "xlsx";
            case "lectern":
                return "pptx";
            default:
                return "docx";
        }
    }

    /// <summary>
    /// 扩展名对应的编辑器：只有同一编辑器的文档才会自动打开
    /// </summary>
    private static bool TryFindDoc(string dir, string snum, string app, out string ext, out string mtime)
    {
        ext = "";
        mtime = "";
        if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return false;

        string[] files = Directory.GetFiles(dir, snum + ".*");
        foreach (string f in files)
        {
            // 跳过 _g{组号}.v{版本}.xlsx 这类历史快照，只认文档本体
            if (Path.GetFileName(f).Substring(snum.Length + 1).IndexOf('.') >= 0) continue;
            string e = Path.GetExtension(f).TrimStart('.').ToLowerInvariant();
            // 换了编辑器类型时，旧格式的文档不再打开，避免把 xlsx 喂给文字编辑器
            if (FamilyOfExt(e) != app) continue;
            ext = e;
            mtime = File.GetLastWriteTimeUtc(f).Ticks.ToString();
            return true;
        }
        return false;
    }

    private static string FamilyOfExt(string ext)
    {
        switch ((ext == null ? "" : ext).ToLowerInvariant())
        {
            case "docx":
            case "docm":
            case "dotx":
            case "dotm":
            case "rtf":
            case "txt":
            case "md":
            case "html":
            case "htm":
                return "quire";
            case "xlsx":
            case "xlsm":
            case "xltx":
            case "xltm":
            case "csv":
                return "ledger";
            case "pptx":
            case "pptm":
            case "ppsx":
            case "ppsm":
            case "potx":
            case "potm":
                return "lectern";
            default:
                return "";
        }
    }

    /// <summary>
    /// 文件名只留安全的字符，避免出现路径分隔符
    /// </summary>
    private static string SafeName(string name)
    {
        string value = (name == null ? "" : name.Trim());
        char[] invalid = Path.GetInvalidFileNameChars();
        for (int i = 0; i < invalid.Length; i++)
        {
            value = value.Replace(invalid[i].ToString(), "");
        }
        value = value.Replace("/", "").Replace("\\", "").Replace(":", "").Replace("*", "").Replace("?", "")
            .Replace("\"", "").Replace("<", "").Replace(">", "").Replace("|", "").Replace(".", "").Trim();
        if (value.Length > 40) value = value.Substring(0, 40);
        if (value.Length == 0) value = "我的文档";
        return value;
    }

    private static string JsonString(string value)
    {
        // 页面内容会内联进 <script>，把 < 转义掉，避免正文里的 </script> 截断脚本
        string encoded = HttpUtility.JavaScriptStringEncode(value == null ? "" : value);
        encoded = encoded.Replace("<", "\\u003c").Replace("\u2028", "\\u2028").Replace("\u2029", "\\u2029");
        return "\"" + encoded + "\"";
    }
}
