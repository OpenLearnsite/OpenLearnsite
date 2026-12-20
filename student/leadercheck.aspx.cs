using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using System.Web.UI;

/// <summary>
/// 组长课后设备检查。用组长自己的学生会话填写，不需要登录组员账号。
/// 只勾问题、写备注；照片只读（教师台账）。
/// </summary>
public partial class Student_leadercheck : System.Web.UI.Page
{
    private LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
    private LearnSite.BLL.Check ckbll = new LearnSite.BLL.Check();

    private string CurDate = "";
    private string CurSession = "";
    private int MySid = 0;
    private int MyGroup = 0;
    private int MyGrade = 0;
    private int MyClass = 0;
    private bool IsLeader = false;
    private bool LeaderEnabled = false;
    private bool Submitted = false;

    private static readonly string[] KEYS = LearnSite.BLL.Check.KEYS;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            LearnSite.Common.CookieHelp.JudgeStudentCookies();
            return;
        }

        MySid = cook.Sid;
        DataTable me = LearnSite.DBUtility.DbHelperSQL.Query(
            "select top 1 Sid,Snum,Sname,Sgrade,Sclass,Sgroup,Sleader from Students where Sid=" + MySid.ToString()).Tables[0];

        if (me.Rows.Count == 0)
        {
            Response.Redirect("~/student/myinfo.aspx", true);
            return;
        }

        DataRow mr = me.Rows[0];
        MyGrade = Convert.ToInt32(mr["Sgrade"]);
        MyClass = Convert.ToInt32(mr["Sclass"]);
        try { MyGroup = Convert.ToInt32(mr["Sgroup"]); }
        catch { MyGroup = 0; }
        IsLeader = LearnSite.BLL.Check.B(mr["Sleader"]) == 1;

        string name = mr["Sname"].ToString();
        lblMe.Text = MyGrade.ToString() + "年级" + MyClass.ToString() + "班 · " + name;
        lblMeSub.Text = mr["Snum"].ToString() + (IsLeader ? " · 组长" : "");
        lblAvatar.Text = name.Length > 0 ? name.Substring(0, 1) : "组";

        // 教师上课页面「组长检查」开关控制：关闭时不允许填写或提交
        LeaderEnabled = LearnSite.Common.RoomSwitch.LeaderCheck(MyGrade, MyClass);
        if (!LeaderEnabled)
        {
            LitMsg.Text = "<div class=\"msg-warn\">老师未开启「组长检查」功能，请先在教师端上课页面打开「组长检查」开关后再使用。</div>";
            rptMembers.Visible = false;
            btnSubmit.Visible = false;
            return;
        }

        if (!IsLeader)
        {
            LitMsg.Text = "<div class=\"msg-warn\">只有组长可以填写本页。如果你是本组组长，请联系老师把你的账号设为组长。</div>";
            rptMembers.Visible = false;
            btnSubmit.Visible = false;
            return;
        }

        CurDate = LearnSite.Common.CheckSession.Today();
        CurSession = LearnSite.Common.CheckSession.ForClass(MyGrade, MyClass);
        Submitted = ckbll.LeaderSubmitted(MySid, CurDate, CurSession);

        lblSession.Text = "第 " + LearnSite.Common.CheckSession.Number(CurSession).ToString() + " 节 · " + CurDate;

        string saved = Request.QueryString["saved"];
        if (!string.IsNullOrEmpty(saved))
        {
            LitMsg.Text = "<div class=\"msg-ok\">✓ 本组检查已提交（" + Server.HtmlEncode(saved) + " 台），提交后不可修改；需要更正请联系老师。</div>";
        }
        else if (Submitted)
        {
            LitMsg.Text = "<div class=\"msg-ok\">✓ 本节课你已经提交过本组检查，下面是提交内容（只读）。</div>";
        }

        if (Submitted) { btnSubmit.Visible = false; }

        if (!IsPostBack) { Bind(); }
    }

    private void Bind()
    {
        DataTable members = ckbll.GetGroupMembers(MySid, MyGrade, MyClass, MyGroup);
        DataTable classRows = ckbll.GetClassRows(MyGrade, MyClass, CurDate, CurSession);
        DataTable mine = null;
        if (Submitted)
        {
            mine = ckbll.GetClassRows(MyGrade, MyClass, CurDate, CurSession);
        }

        DataTable dt = BuildTable(members, classRows);
        rptMembers.DataSource = dt;
        rptMembers.DataBind();

        int n = dt.Rows.Count;
        LitTotal.Text = n.ToString();
        lblCount.Text = n.ToString() + " 人（按学号）";
        lblProg.Text = Submitted ? ("已提交 " + n.ToString() + " 台") : ("已看 0 / " + n.ToString() + " 台");
        if (Submitted)
        {
            barIn.Style["width"] = "100%";
            lblSeen.Text = n.ToString() + " / " + n.ToString() + " 台";
        }
        else
        {
            lblSeen.Text = "0 / " + n.ToString() + " 台";
        }

        // 机位范围
        string firstPc = "", lastPc = "";
        int issueCount = 0;
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            string pc = dt.Rows[i]["PcLabel"].ToString();
            if (pc != "—")
            {
                if (firstPc.Length == 0) { firstPc = pc; }
                lastPc = pc;
            }
            if (dt.Rows[i]["HasIssue"].ToString() == "1") { issueCount++; }
        }
        lblPcs.Text = firstPc.Length == 0 ? "—" : (firstPc == lastPc ? firstPc : firstPc + " ~ " + lastPc);
        lblIssues.Text = issueCount.ToString() + " 项";

        if (dt.Rows.Count == 0)
        {
            rptMembers.Visible = false;
            LitEmpty.Text = "<div class=\"empty\">没有找到本组的组员，请联系老师检查分组设置。</div>";
        }
    }

    /// <summary>把组员 + 本节课学生机位 + 已提交内容合成 Repeater 用的表。</summary>
    private DataTable BuildTable(DataTable members, DataTable classRows)
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("Sid", typeof(int));
        dt.Columns.Add("Snum", typeof(string));
        dt.Columns.Add("Sname", typeof(string));
        dt.Columns.Add("LeadBadge", typeof(string));
        dt.Columns.Add("PcLabel", typeof(string));
        dt.Columns.Add("PhotoHtml", typeof(string));
        dt.Columns.Add("Note", typeof(string));
        dt.Columns.Add("HasIssue", typeof(string));
        for (int k = 0; k < KEYS.Length; k++) { dt.Columns.Add("Ck_" + KEYS[k], typeof(string)); }

        DataTable mineRows = null;
        if (Submitted) { mineRows = ckbll.GetClassRows(MyGrade, MyClass, CurDate, CurSession); }

        // 学生本节课的机位（课前检查里拿，最准）
        Dictionary<int, string> ipBySid = new Dictionary<int, string>();
        Dictionary<int, int> recordIdBySid = new Dictionary<int, int>();
        if (classRows != null)
        {
            for (int i = 0; i < classRows.Rows.Count; i++)
            {
                int s;
                if (int.TryParse(classRows.Rows[i]["snid"].ToString(), out s))
                {
                    ipBySid[s] = classRows.Rows[i]["IpAddress"] == DBNull.Value ? "" : classRows.Rows[i]["IpAddress"].ToString();
                    recordIdBySid[s] = Convert.ToInt32(classRows.Rows[i]["Id"]);
                }
            }
        }

        // 已提交的组长记录（按 IpAddress 找）
        Dictionary<string, DataRow> leaderByIp = new Dictionary<string, DataRow>();
        if (mineRows != null)
        {
            LearnSite.DAL.Check dal = new LearnSite.DAL.Check();
            for (int i = 0; i < members.Rows.Count; i++)
            {
                int s = Convert.ToInt32(members.Rows[i]["Sid"]);
                string ip = ipBySid.ContainsKey(s) ? ipBySid[s] : "";
                string key = ip.Length > 0 ? ip : ("SID:" + s.ToString());
                DataTable lr = dal.GetByIpRole(key, CurDate, CurSession, 2);
                if (lr.Rows.Count > 0) { leaderByIp[key] = lr.Rows[0]; }
            }
        }

        for (int i = 0; i < members.Rows.Count; i++)
        {
            DataRow m = members.Rows[i];
            int sid = Convert.ToInt32(m["Sid"]);
            string ip = ipBySid.ContainsKey(sid) ? ipBySid[sid] : "";
            string key = ip.Length > 0 ? ip : ("SID:" + sid.ToString());

            DataRow r = dt.NewRow();
            r["Sid"] = sid;
            r["Snum"] = m["Snum"].ToString();
            r["Sname"] = m["Sname"].ToString();
            r["LeadBadge"] = LearnSite.BLL.Check.B(m["Sleader"]) == 1 ? "<span class=\"lead\">组长</span>" : "";
            r["PcLabel"] = ip.Length > 0 ? ShortPc(ip) : "—";

            // 照片：只看不改
            string photoHtml = "<span class=\"vnone\">无照片</span>";
            if (ip.Length > 0)
            {
                try
                {
                    DataTable ph = ckbll.GetLedgerFirstPhoto(ip);
                    if (ph.Rows.Count > 0)
                    {
                        photoHtml = "<a class=\"vbtn\" target=\"_blank\" href=\"checkphoto.ashx?pid="
                            + ph.Rows[0]["Pid"].ToString() + "\">查看 " + ph.Rows[0]["Cnt"].ToString() + " 张</a>";
                    }
                }
                catch { }
            }
            r["PhotoHtml"] = photoHtml;

            string note = "";
            bool hasIssue = false;
            string[] vals = new string[KEYS.Length];
            for (int k = 0; k < KEYS.Length; k++) { vals[k] = ""; }

            if (leaderByIp.ContainsKey(key))
            {
                DataRow lr = leaderByIp[key];
                for (int k = 0; k < KEYS.Length; k++)
                {
                    if (LearnSite.BLL.Check.B(lr[KEYS[k]]) == 1)
                    {
                        vals[k] = "checked disabled";
                        hasIssue = true;
                    }
                    else
                    {
                        vals[k] = "disabled";
                    }
                }
                note = lr["Comment"] == DBNull.Value ? "" : lr["Comment"].ToString();
            }

            for (int k = 0; k < KEYS.Length; k++) { r["Ck_" + KEYS[k]] = vals[k]; }
            r["Note"] = Server.HtmlEncode(note);
            r["HasIssue"] = hasIssue ? "1" : "0";
            dt.Rows.Add(r);
        }
        return dt;
    }

    /// <summary>IP 转成机位号：优先用 Computers 表的主机名，否则取 IP 末段。</summary>
    private string ShortPc(string ip)
    {
        try
        {
            LearnSite.BLL.Computers cbll = new LearnSite.BLL.Computers();
            LearnSite.Model.Computers c = cbll.GetModelByIp(ip);
            if (c != null && !string.IsNullOrEmpty(c.Pmachine)) { return c.Pmachine; }
        }
        catch { }
        int p = ip.LastIndexOf('.');
        return p > 0 ? ip.Substring(p + 1) : ip;
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (!LeaderEnabled || !IsLeader) { return; }
        if (Submitted)
        {
            Response.Redirect(Request.RawUrl, true);
            return;
        }

        DataTable members = ckbll.GetGroupMembers(MySid, MyGrade, MyClass, MyGroup);
        DataTable classRows = ckbll.GetClassRows(MyGrade, MyClass, CurDate, CurSession);

        Dictionary<int, string> ipBySid = new Dictionary<int, string>();
        for (int i = 0; i < classRows.Rows.Count; i++)
        {
            int s;
            if (int.TryParse(classRows.Rows[i]["snid"].ToString(), out s))
            {
                ipBySid[s] = classRows.Rows[i]["IpAddress"] == DBNull.Value ? "" : classRows.Rows[i]["IpAddress"].ToString();
            }
        }

        string cls = MyGrade.ToString() + "年级" + MyClass.ToString() + "班";
        List<LearnSite.Model.CheckRecord> rows = new List<LearnSite.Model.CheckRecord>();

        for (int i = 0; i < members.Rows.Count; i++)
        {
            DataRow m0 = members.Rows[i];
            int sid = Convert.ToInt32(m0["Sid"]);
            string ip = ipBySid.ContainsKey(sid) ? ipBySid[sid] : "";

            LearnSite.Model.CheckRecord m = new LearnSite.Model.CheckRecord();
            m.IpAddress = ip.Length > 0 ? ip : ("SID:" + sid.ToString());
            m.PcName = ip.Length > 0 ? ShortPc(ip) : "—";
            m.ClassName = cls;

            m.HasRubbish = Req(sid, "HasRubbish");
            m.DrawerClean = Req(sid, "DrawerClean");
            m.EquipmentArranged = Req(sid, "EquipmentArranged");
            m.ChairAdjusted = Req(sid, "ChairAdjusted");
            m.KeyboardMouseDamaged = Req(sid, "KeyboardMouseDamaged");
            m.CableUnplugged = Req(sid, "CableUnplugged");
            m.PeripheralUnplugged = Req(sid, "PeripheralUnplugged");
            m.ScreenMarked = Req(sid, "ScreenMarked");

            bool any = m.HasRubbish || m.DrawerClean || m.EquipmentArranged || m.ChairAdjusted
                || m.KeyboardMouseDamaged || m.CableUnplugged || m.PeripheralUnplugged || m.ScreenMarked;

            m.Snid = sid;
            m.Xuehao = m0["Snum"].ToString();
            m.Sname = m0["Sname"].ToString();
            m.Sclass = cls;
            m.Suser = cls + " " + m.Sname;

            string note = Request.Form["n_" + sid.ToString()];
            if (note == null) { note = ""; }
            note = note.Trim();
            if (note.Length > 100) { note = note.Substring(0, 100); }
            m.Comment = note;

            m.Cdate = CurDate;
            m.Csession = CurSession;
            m.Crole = 2;
            m.CgroupId = MyGroup;
            m.Cnormal = !any;
            m.CoperatorSid = MySid;
            m.CsubjectSid = sid;

            rows.Add(m);
        }

        int ok = ckbll.SubmitLeader(rows);
        Response.Redirect("leadercheck.aspx?saved=" + ok.ToString(), true);
    }

    private bool Req(int sid, string key)
    {
        return Request.Form["k_" + sid.ToString() + "_" + key] == "1";
    }
}
