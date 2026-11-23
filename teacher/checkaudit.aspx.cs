using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Teacher_CheckAudit : System.Web.UI.Page
{
    LearnSite.Model.TeaCook tcook = new LearnSite.Model.TeaCook();
    private LearnSite.BLL.Check ckbll = new LearnSite.BLL.Check();

    private int CurGrade = 0;
    private int CurClass = 0;
    private string CurDate = "";
    private string CurSession = "";
    private int AuditId = 0;

    private static readonly string[] KEYS = LearnSite.BLL.Check.KEYS;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.Cookies[LearnSite.Common.CookieHelp.teaCookieNname] == null)
        {
            Response.Redirect("~/teacher/index.aspx", true);
            return;
        }
        Master.Page.Title = LearnSite.Common.CookieHelp.SetMainPageTitle() + "课前检查";

        if (!IsPostBack)
        {
            InitFilters();
            ResolveContext();
            BindAll();
        }
        else
        {
            ResolveContext();
            int n;
            if (int.TryParse(hidAuditId.Value, out n)) { AuditId = n; }
        }
    }

    private void InitFilters()
    {
        ddlClass.Items.Clear();
        ddlClass.Items.Add(new ListItem("全部班级", "0|0"));
        DataTable t = LearnSite.DBUtility.DbHelperSQL.Query(
            "select distinct Sgrade,Sclass from Students where Sgrade>0 order by Sgrade,Sclass").Tables[0];
        for (int i = 0; i < t.Rows.Count; i++)
        {
            string g = t.Rows[i]["Sgrade"].ToString();
            string c = t.Rows[i]["Sclass"].ToString();
            ddlClass.Items.Add(new ListItem(g + "年级" + c + "班", g + "|" + c));
        }

        // 节次不再参与筛选，保留控件只为兼容旧的回发路径
        ddlSession.Items.Clear();
        for (int i = 1; i <= 8; i++)
        {
            ddlSession.Items.Add(new ListItem("第 " + i.ToString() + " 节", "P" + i.ToString()));
        }

        // 日期：今天 + 最近有记录的日期（降序）
        ddlDate.Items.Clear();
        string today = LearnSite.Common.CheckSession.Today();
        ddlDate.Items.Add(new ListItem("今天（" + today + "）", today));
        try
        {
            DataTable d = ckbll.GetDates(30);
            for (int i = 0; i < d.Rows.Count; i++)
            {
                string dt = d.Rows[i]["Cdate"].ToString();
                if (dt == today) { continue; }
                ddlDate.Items.Add(new ListItem(dt, dt));
            }
        }
        catch { }
    }

    /// <summary>确定当前班级与节次：优先 URL 参数，其次正在上课的班级，最后第一项。</summary>
    private void ResolveContext()
    {
        string qd = Request.QueryString["d"];
        if (!string.IsNullOrEmpty(qd)) { CurDate = qd; }
        else if (!string.IsNullOrEmpty(ddlDate.SelectedValue)) { CurDate = ddlDate.SelectedValue; }
        else { CurDate = LearnSite.Common.CheckSession.Today(); }

        ListItem dl = ddlDate.Items.FindByValue(CurDate);
        if (dl != null) { ddlDate.ClearSelection(); dl.Selected = true; }

        CurGrade = 0; CurClass = 0;
        string qg = Request.QueryString["grade"];
        string qc = Request.QueryString["class"];

        if (!string.IsNullOrEmpty(qg) && !string.IsNullOrEmpty(qc))
        {
            int g, c;
            if (int.TryParse(qg, out g) && int.TryParse(qc, out c)) { CurGrade = g; CurClass = c; }
        }
        else
        {
            string v = ddlClass.SelectedValue;
            if (string.IsNullOrEmpty(v)) { v = "0|0"; }
            string[] parts = v.Split('|');
            if (parts.Length == 2)
            {
                int.TryParse(parts[0], out CurGrade);
                int.TryParse(parts[1], out CurClass);
            }
        }

        string key = CurGrade.ToString() + "|" + CurClass.ToString();
        ListItem li = ddlClass.Items.FindByValue(key);
        if (li != null) { ddlClass.ClearSelection(); li.Selected = true; }

        // 节次只服务「上节完成」，不再作为筛选条件
        CurSession = LearnSite.Common.CheckSession.ForClass(CurGrade, CurClass);

        string clsText = (CurGrade > 0 && CurClass > 0)
            ? (CurGrade.ToString() + "年级" + CurClass.ToString() + "班") : "全部班级";
        lblCtx.Text = CurDate + " · " + clsText;
    }

    private void BindAll()
    {
        BindRows();
        BindPrev();
        BindLedger();
    }

    // ==================== Tab1 本节 ====================

    private void BindRows()
    {
        DataTable src = ckbll.GetByDate(CurDate, CurGrade, CurClass);
        int should = 0;
        try
        {
            string w = (CurGrade > 0 && CurClass > 0)
                ? (" where Sgrade=" + CurGrade.ToString() + " and Sclass=" + CurClass.ToString())
                : "";
            DataTable st = LearnSite.DBUtility.DbHelperSQL.Query("select count(1) c from Students" + w).Tables[0];
            should = Convert.ToInt32(st.Rows[0]["c"]);
        }
        catch { }
        if (CurGrade <= 0 || CurClass <= 0) { should = -1; }   // 全部班级时「应提交」无意义

        DataTable dt = BuildRowTable(src);
        rptRows.DataSource = dt;
        rptRows.DataBind();

        if (dt.Rows.Count == 0)
        {
            LitEmptyRows.Text = "<div style=\"padding:26px;text-align:center;color:#64748b;font-size:13px\">本节课还没有提交记录。</div>";
        }

        lblShould.Text = should < 0 ? "—" : should.ToString();
        lblDone.Text = dt.Rows.Count.ToString();
        lblMiss.Text = should < 0 ? "—" : Math.Max(0, should - dt.Rows.Count).ToString();
        lblTab1.Text = "<span style=\"display:inline-block;margin-left:6px;padding:1px 6px;border-radius:999px;background:#dbeafe;color:#1d4ed8;font-size:10.5px;font-weight:800\">" + dt.Rows.Count.ToString() + "</span>";

        int auto = 0, wait = 0, audited = 0;
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            string tag = dt.Rows[i]["RawState"].ToString();
            if (tag == "1") { auto++; }
            else if (tag == "2" || tag == "3") { audited++; }
            else { wait++; }
        }
        lblAuto.Text = auto.ToString();
        lblWait.Text = wait.ToString();
        lblAudited.Text = audited.ToString();
    }

    private DataTable BuildRowTable(DataTable src)
    {
        DataTable dt = new DataTable();
        string[] cols = { "Id", "Sname", "Xuehao", "LeadBadge", "PcLabel", "PrevName", "PrevMeta", "StudentTags", "LeaderTags", "MatchTags", "StateTag", "RawState", "CanAudit", "RowClass", "DateText", "ClassName", "Course" };
        for (int i = 0; i < cols.Length; i++) { dt.Columns.Add(cols[i], typeof(string)); }

        for (int i = 0; i < src.Rows.Count; i++)
        {
            DataRow r = src.Rows[i];
            string selectedState = ddlState.SelectedValue;
            string rawState = r["Caudit"] == DBNull.Value ? "0" : r["Caudit"].ToString();
            if (!string.IsNullOrEmpty(selectedState) && rawState != selectedState) { continue; }
            int id = Convert.ToInt32(r["Id"]);
            string ip = r["IpAddress"] == DBNull.Value ? "" : r["IpAddress"].ToString();

            DataRow n = dt.NewRow();
            n["Id"] = id.ToString();
            n["Sname"] = r["sname"] == DBNull.Value ? "" : r["sname"].ToString();
            n["Xuehao"] = r["xuehao"] == DBNull.Value ? "" : r["xuehao"].ToString();
            n["LeadBadge"] = "";
            n["PcLabel"] = ShortPc(ip);

            string dtext = r["Cdate"] == DBNull.Value ? "" : r["Cdate"].ToString();
            try { dtext = dtext + " " + Convert.ToDateTime(r["SubmitTime"]).ToString("HH:mm"); }
            catch { }
            n["DateText"] = dtext;
            n["ClassName"] = r["ClassName"] == DBNull.Value ? "" : r["ClassName"].ToString();
            n["Course"] = r.Table.Columns.Contains("Ccourse") && r["Ccourse"] != DBNull.Value
                ? r["Ccourse"].ToString() : "";

            // 上节课使用者
            try
            {
                DataTable pu = LearnSite.DBUtility.DbHelperSQL.Query(
                    "select top 1 snid,sname,ClassName,SubmitTime from CheckRecords where IpAddress='" + ip.Replace("'", "''")
                    + "' and Crole=1 and snid<>" + r["snid"].ToString() + " order by Id desc").Tables[0];
                if (pu.Rows.Count > 0)
                {
                    n["PrevName"] = pu.Rows[0]["ClassName"].ToString() + " " + pu.Rows[0]["sname"].ToString();
                    n["PrevMeta"] = Convert.ToDateTime(pu.Rows[0]["SubmitTime"]).ToString("MM-dd HH:mm");
                }
                else
                {
                    n["PrevName"] = "首次使用";
                    n["PrevMeta"] = "";
                }
            }
            catch { n["PrevName"] = "—"; n["PrevMeta"] = ""; }

            n["StudentTags"] = TagsFromRow(r, true);

            // 组长最近一条课后记录
            DataTable lt = null;
            try { lt = ckbll.GetLatestLeader(ip); }
            catch { }
            if (lt != null && lt.Rows.Count > 0)
            {
                n["LeaderTags"] = TagsFromRow(lt.Rows[0], true);
            }
            else
            {
                n["LeaderTags"] = "<span class=\"tag gray\">组长未检查</span>";
            }

            string mj = r["CmatchJson"] == DBNull.Value ? "" : r["CmatchJson"].ToString();
            int linked = 0;
            try { linked = Convert.ToInt32(r["ClinkedId"]); } catch { linked = 0; }
            int diff = CountDiff(mj);
            if (linked <= 0)
            {
                n["MatchTags"] = "<span class=\"tag gray\">无对照</span>";
            }
            else if (diff == 0)
            {
                n["MatchTags"] = "<span class=\"tag green\">完全一致</span>";
            }
            else
            {
                n["MatchTags"] = "<span class=\"tag green\">一致 " + (8 - diff).ToString()
                    + "</span><span class=\"tag amber\">差异 " + diff.ToString() + "</span>";
            }

            int ca = 0;
            try { ca = Convert.ToInt32(r["Caudit"]); } catch { ca = 0; }
            n["RawState"] = ca.ToString();
            n["StateTag"] = StateTag(ca);

            bool can = (ca == 0);
            n["CanAudit"] = can ? "true" : "false";
            n["RowClass"] = "";
            if (CanAudit(ca)) { n["RowClass"] = ""; }
            dt.Rows.Add(n);
        }
        return dt;
    }

    private bool CanAudit(int ca) { return ca == 0; }

    private static string StateTag(int ca)
    {
        switch (ca)
        {
            case 1: return "<span class=\"st auto\">● 自动通过</span>";
            case 2: return "<span class=\"st ok\">● 已通过</span>";
            case 3: return "<span class=\"st rej\">● 已驳回</span>";
            default: return "<span class=\"st wait\">● 待审</span>";
        }
    }

    private static int CountDiff(string mj)
    {
        if (string.IsNullOrEmpty(mj)) { return 0; }
        int n = 0;
        int idx = 0;
        while (true)
        {
            idx = mj.IndexOf("\"k\":", idx);
            if (idx < 0) { break; }
            n++;
            idx += 4;
        }
        return n;
    }

    private static string TagsFromRow(DataRow r, bool skipEmpty)
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        for (int i = 0; i < KEYS.Length; i++)
        {
            if (!r.Table.Columns.Contains(KEYS[i])) { continue; }
            if (LearnSite.BLL.Check.B(r[KEYS[i]]) == 1)
            {
                sb.Append("<span class=\"tag red\">").Append(ShortLabel(i)).Append("</span>");
            }
        }
        if (sb.Length == 0) { return "<span class=\"tag gray\">无</span>"; }
        return sb.ToString();
    }

    private static string ShortLabel(int i)
    {
        string[] s = { "垃圾", "污渍", "键鼠乱", "椅子", "键鼠坏", "线被拔", "外设拔", "涂画" };
        return s[i];
    }

    private string ShortPc(string ip)
    {
        if (string.IsNullOrEmpty(ip)) { return "—"; }
        try
        {
            LearnSite.BLL.Computers cb = new LearnSite.BLL.Computers();
            LearnSite.Model.Computers c = cb.GetModelByIp(ip);
            if (c != null && !string.IsNullOrEmpty(c.Pmachine)) { return c.Pmachine; }
        }
        catch { }
        int p = ip.LastIndexOf('.');
        return p > 0 ? ip.Substring(p + 1) : ip;
    }

    // ==================== Tab2 上节 ====================

    private void BindPrev()
    {
        if (CurGrade <= 0 || CurClass <= 0)
        {
            lblPrevClass.Text = "全部班级";
            lblPrevDesc.Text = "请先在上方选择一个具体班级，这里会显示该班最近一次的检查情况。";
            rptPrev.DataSource = null;
            rptPrev.DataBind();
            LitEmptyPrev.Text = "";
            lblPrevDone.Text = "0";
            lblPrevIssues.Text = "0 项";
            lblPrevAuto.Text = "0";
            lblPrevWait.Text = "0";
            return;
        }

        lblPrevClass.Text = CurGrade.ToString() + "年级" + CurClass.ToString() + "班";
        string[] info = ckbll.GetPrevBatchInfo(CurGrade, CurClass, CurDate, CurSession);
        if (info[0].Length == 0)
        {
            lblPrevDesc.Text = "这个班还没有更早的检查记录。";
        }
        else
        {
            lblPrevDesc.Text = "上一批：" + info[0] + " · 第 "
                + LearnSite.Common.CheckSession.Number(info[1]).ToString() + " 节（同一机房）";
        }

        DataTable src = ckbll.GetPrevClassRows(CurGrade, CurClass, CurDate, CurSession);
        DataTable dt = new DataTable();
        string[] cols = { "Sname", "Xuehao", "PcLabel", "TimeText", "StudentTags", "LeaderTags", "MatchTags", "StateTag" };
        for (int i = 0; i < cols.Length; i++) { dt.Columns.Add(cols[i], typeof(string)); }

        int issues = 0, auto = 0, wait = 0;
        for (int i = 0; i < src.Rows.Count; i++)
        {
            DataRow r = src.Rows[i];
            string ip = r["IpAddress"] == DBNull.Value ? "" : r["IpAddress"].ToString();
            DataRow n = dt.NewRow();
            n["Sname"] = r["sname"].ToString();
            n["Xuehao"] = r["xuehao"].ToString();
            n["PcLabel"] = ShortPc(ip);
            try { n["TimeText"] = Convert.ToDateTime(r["SubmitTime"]).ToString("HH:mm"); }
            catch { n["TimeText"] = "—"; }
            n["StudentTags"] = TagsFromRow(r, true);

            DataTable lt = null;
            try { lt = ckbll.GetLatestLeader(ip); }
            catch { }
            if (lt != null && lt.Rows.Count > 0) { n["LeaderTags"] = TagsFromRow(lt.Rows[0], true); }
            else { n["LeaderTags"] = "<span class=\"tag gray\">组长未检查</span>"; }

            int ca = 0;
            try { ca = Convert.ToInt32(r["Caudit"]); } catch { ca = 0; }
            int linked = 0;
            try { linked = Convert.ToInt32(r["ClinkedId"]); } catch { linked = 0; }
            string mj = r["CmatchJson"] == DBNull.Value ? "" : r["CmatchJson"].ToString();
            int diff = CountDiff(mj);
            n["MatchTags"] = linked <= 0 ? "<span class=\"tag gray\">无对照</span>"
                : (diff == 0 ? "<span class=\"tag green\">完全一致</span>"
                : "<span class=\"tag green\">一致 " + (8 - diff).ToString() + "</span><span class=\"tag amber\">差异 " + diff.ToString() + "</span>");
            n["StateTag"] = StateTag(ca);

            if (ca == 1) { auto++; }
            else if (ca == 0) { wait++; }
            for (int k = 0; k < KEYS.Length; k++)
            {
                if (LearnSite.BLL.Check.B(r[KEYS[k]]) == 1) { issues++; }
            }
            dt.Rows.Add(n);
        }

        rptPrev.DataSource = dt;
        rptPrev.DataBind();
        if (dt.Rows.Count == 0)
        {
            LitEmptyPrev.Text = "<div style=\"padding:26px;text-align:center;color:#64748b;font-size:13px\">没有上节课的记录。</div>";
        }

        lblPrevDone.Text = dt.Rows.Count.ToString();
        lblPrevIssues.Text = issues.ToString() + " 项";
        lblPrevAuto.Text = auto.ToString();
        lblPrevWait.Text = wait.ToString();
    }

    // ==================== 审核 ====================

    protected void rptRows_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        int id;
        if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) { return; }

        if (e.CommandName == "del")
        {
            ckbll.Delete(id);
            pnlAudit.Visible = false;
            AuditId = 0;
            BindAll();
            return;
        }
        if (e.CommandName != "audit") { return; }
        AuditId = id;
        BindAudit(id);
    }

    private void BindAudit(int id)
    {
        DataTable t = LearnSite.DBUtility.DbHelperSQL.Query("select top 1 * from CheckRecords where Id=" + id.ToString()).Tables[0];
        if (t.Rows.Count == 0) { pnlAudit.Visible = false; return; }

        DataRow r = t.Rows[0];
        hidAuditId.Value = id.ToString();
        string ip = r["IpAddress"] == DBNull.Value ? "" : r["IpAddress"].ToString();
        string who = (r["ClassName"] == DBNull.Value ? "" : r["ClassName"].ToString()) + " " + r["sname"].ToString();
        lblAuWho.Text = Server.HtmlEncode(who) + " · 机位 " + ShortPc(ip);

        int subj = 0;
        try { subj = Convert.ToInt32(r["CsubjectSid"]); } catch { subj = 0; }
        string subjName = "（未匹配到上一位使用者）";
        if (subj > 0)
        {
            DataTable st = LearnSite.DBUtility.DbHelperSQL.Query(
                "select top 1 Sname,Snum,Sgrade,Sclass from Students where Sid=" + subj.ToString()).Tables[0];
            if (st.Rows.Count > 0)
            {
                subjName = st.Rows[0]["Sgrade"].ToString() + "年级" + st.Rows[0]["Sclass"].ToString()
                    + "班 " + st.Rows[0]["Sname"].ToString() + "（" + st.Rows[0]["Snum"].ToString() + "）";
            }
        }
        lblAuSubject.Text = Server.HtmlEncode(subjName);
        lblAuSubject2.Text = Server.HtmlEncode(subjName);

        DataTable lt = null;
        try { lt = ckbll.GetLatestLeader(ip); }
        catch { }

        string auditJson = r["CauditJson"] == DBNull.Value ? "" : r["CauditJson"].ToString();

        DataTable dt = new DataTable();
        string[] cols = { "Key", "Label", "LeaderCls", "LeaderMark", "StudentCls", "StudentMark", "VerdictCls", "Verdict", "Approved" };
        for (int i = 0; i < cols.Length; i++) { dt.Columns.Add(cols[i], typeof(string)); }

        for (int i = 0; i < KEYS.Length; i++)
        {
            int sv = LearnSite.BLL.Check.B(r[KEYS[i]]);
            int lv = 0;
            if (lt != null && lt.Rows.Count > 0) { lv = LearnSite.BLL.Check.B(lt.Rows[0][KEYS[i]]); }

            DataRow n = dt.NewRow();
            n["Key"] = KEYS[i];
            n["Label"] = LearnSite.BLL.Check.LABELS[i];
            n["LeaderCls"] = lv == 1 ? "mk y" : "mk n";
            n["LeaderMark"] = lv == 1 ? "✓" : "—";
            n["StudentCls"] = sv == 1 ? "mk y" : "mk n";
            n["StudentMark"] = sv == 1 ? "✓" : "—";

            if (lv == sv)
            {
                n["VerdictCls"] = "vd same";
                n["Verdict"] = lv == 1 ? "一致 · 双方均有" : "双方均无";
            }
            else
            {
                n["VerdictCls"] = "vd diff";
                n["Verdict"] = lv == 1 ? "仅组长标记" : "仅学生上报";
            }

            bool approved = false;
            if (auditJson.Length > 0)
            {
                approved = auditJson.IndexOf("\"" + KEYS[i] + "\":1", StringComparison.OrdinalIgnoreCase) >= 0;
            }
            else
            {
                approved = (lv == 1 && sv == 1);
            }
            n["Approved"] = approved ? "1" : "0";
            dt.Rows.Add(n);
        }

        rptAudit.DataSource = dt;
        rptAudit.DataBind();
        pnlAudit.Visible = true;
        UpdateAuditSum();
    }

    private void UpdateAuditSum()
    {
        int n = CountApproved();
        lblAuCount.Text = n.ToString();
        lblAuScore.Text = n.ToString();
    }

    private int CountApproved()
    {
        int n = 0;
        for (int i = 0; i < rptAudit.Items.Count; i++)
        {
            CheckBox ck = rptAudit.Items[i].FindControl("ckApprove") as CheckBox;
            if (ck != null && ck.Checked) { n++; }
        }
        return n;
    }

    protected void btnAllPass_Click(object sender, EventArgs e)
    {
        SetAll(true);
        UpdateAuditSum();
    }

    protected void btnAllReject_Click(object sender, EventArgs e)
    {
        SetAll(false);
        UpdateAuditSum();
    }

    private void SetAll(bool v)
    {
        for (int i = 0; i < rptAudit.Items.Count; i++)
        {
            CheckBox ck = rptAudit.Items[i].FindControl("ckApprove") as CheckBox;
            if (ck != null) { ck.Checked = v; }
        }
    }

    protected void btnSaveAudit_Click(object sender, EventArgs e)
    {
        if (AuditId <= 0) { return; }
        System.Text.StringBuilder sb = new System.Text.StringBuilder("{");
        for (int i = 0; i < rptAudit.Items.Count; i++)
        {
            HiddenField hk = rptAudit.Items[i].FindControl("hidKey") as HiddenField;
            CheckBox ck = rptAudit.Items[i].FindControl("ckApprove") as CheckBox;
            if (hk == null) { continue; }
            if (sb.Length > 1) { sb.Append(","); }
            sb.Append("\"").Append(hk.Value).Append("\":").Append(ck != null && ck.Checked ? "1" : "0");
        }
        sb.Append("}");

        string by = "";
        try { by = HttpUtility.UrlDecode(tcook.Hname); }
        catch { by = ""; }

        int n = ckbll.Audit(AuditId, sb.ToString(), by);
        pnlAudit.Visible = false;
        AuditId = 0;
        BindAll();
        Response.Write("<script>alert('已保存，认可 " + n.ToString() + " 项');</script>");
    }

    // ==================== 台账 ====================

    private void BindLedger()
    {
        DataTable src = LearnSite.DBUtility.DbHelperSQL.Query(
            @"select c.Pip, c.Pmachine, l.Lid, l.Lissue, l.Lstatus
from Computers c left join ComputerLedger l on l.Lip=c.Pip
order by c.Pmachine").Tables[0];

        DataTable dt = new DataTable();
        string[] cols = { "PcLabel", "PhotoText", "Issue", "StatusTag" };
        for (int i = 0; i < cols.Length; i++) { dt.Columns.Add(cols[i], typeof(string)); }

        for (int i = 0; i < src.Rows.Count; i++)
        {
            DataRow r = src.Rows[i];
            string ip = r["Pip"] == DBNull.Value ? "" : r["Pip"].ToString();
            string pc = r["Pmachine"] == DBNull.Value || r["Pmachine"].ToString().Length == 0 ? ShortPc(ip) : r["Pmachine"].ToString();
            int lid = r["Lid"] == DBNull.Value ? 0 : Convert.ToInt32(r["Lid"]);

            DataRow n = dt.NewRow();
            n["PcLabel"] = pc;

            string photoText = "<span class=\"tag gray\">无</span>";
            if (lid > 0)
            {
                try
                {
                    DataTable ph = ckbll.GetLedgerPhotos(lid);
                    if (ph.Rows.Count > 0)
                    {
                        photoText = "<a target=\"_blank\" href=\"../student/checkphoto.ashx?pid=" + ph.Rows[0]["Pid"].ToString() + "\">"
                            + ph.Rows.Count.ToString() + " 张</a>";
                    }
                }
                catch { }
            }
            n["PhotoText"] = photoText;

            string issue = r["Lissue"] == DBNull.Value ? "" : r["Lissue"].ToString();
            n["Issue"] = issue.Length > 0 ? Server.HtmlEncode(issue) : "<span style=\"color:#94a3b8\">无固有缺陷</span>";

            int st = r["Lstatus"] == DBNull.Value ? 0 : Convert.ToInt32(r["Lstatus"]);
            n["StatusTag"] = st == 1 ? "<span class=\"st wait\">● 待修</span>"
                : (st == 2 ? "<span class=\"st auto\">● 已修</span>" : "<span class=\"st ok\">● 正常</span>");

            dt.Rows.Add(n);
        }

        rptLedger.DataSource = dt;
        rptLedger.DataBind();
    }

    protected void rptLedger_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName != "edit") { return; }
        string pc = Convert.ToString(e.CommandArgument);
        DataTable t = LearnSite.DBUtility.DbHelperSQL.Query(
            "select top 1 c.Pip,c.Pmachine,l.Lid,l.Lissue,l.Lstatus from Computers c left join ComputerLedger l on l.Lip=c.Pip where c.Pmachine='"
            + pc.Replace("'", "''") + "'").Tables[0];
        if (t.Rows.Count == 0) { return; }

        lblLgPc.Text = Server.HtmlEncode(pc);
        hidLgIp.Value = t.Rows[0]["Pip"].ToString();
        txtIssue.Text = t.Rows[0]["Lissue"] == DBNull.Value ? "" : t.Rows[0]["Lissue"].ToString();
        string st = t.Rows[0]["Lstatus"] == DBNull.Value ? "0" : t.Rows[0]["Lstatus"].ToString();
        ListItem li = ddlLgStatus.Items.FindByValue(st);
        if (li != null) { ddlLgStatus.ClearSelection(); li.Selected = true; }
        pnlLedger.Visible = true;
    }

    protected void btnSaveLedger_Click(object sender, EventArgs e)
    {
        string ip = hidLgIp.Value;
        if (string.IsNullOrEmpty(ip)) { return; }
        int st;
        if (!int.TryParse(ddlLgStatus.SelectedValue, out st)) { st = 0; }
        string by = "";
        try { by = HttpUtility.UrlDecode(tcook.Hname); }
        catch { by = ""; }
        ckbll.SaveLedger(ip, lblLgPc.Text, txtIssue.Text.Trim(), st, by);
        pnlLedger.Visible = false;
        BindLedger();
    }

    protected void btnCancelLedger_Click(object sender, EventArgs e)
    {
        pnlLedger.Visible = false;
    }

    protected void btnUpload_Click(object sender, EventArgs e)
    {
        string ip = hidLgIp.Value;
        if (string.IsNullOrEmpty(ip) || !fuPhoto.HasFile) { return; }

        string ext = Path.GetExtension(fuPhoto.FileName).ToLower();
        if (ext != ".jpg" && ext != ".jpeg" && ext != ".png")
        {
            Response.Write("<script>alert('只支持 jpg / png');</script>");
            return;
        }
        if (fuPhoto.PostedFile.ContentLength > 3 * 1024 * 1024)
        {
            Response.Write("<script>alert('图片不能超过 3MB');</script>");
            return;
        }

        int lid = 0;
        try
        {
            string by = "";
            try { by = HttpUtility.UrlDecode(tcook.Hname); }
            catch { by = ""; }
            lid = ckbll.SaveLedger(ip, lblLgPc.Text, txtIssue.Text.Trim(), 0, by);

            string rel = "~/upload/ledger/" + DateTime.Now.ToString("yyyyMM");
            string dir = Server.MapPath(rel);
            if (!Directory.Exists(dir)) { Directory.CreateDirectory(dir); }
            string fn = Guid.NewGuid().ToString("N") + ext;
            fuPhoto.SaveAs(Path.Combine(dir, fn));

            ckbll.AddPhoto(lid, rel + "/" + fn, rel + "/" + fn, fuPhoto.PostedFile.ContentLength, by);
        }
        catch (Exception ex)
        {
            Response.Write("<script>alert('上传失败：" + ex.Message.Replace("'", "") + "');</script>");
            return;
        }

        BindLedger();
        Response.Write("<script>alert('已上传');</script>");
    }

    // ==================== 其他按钮 ====================

    protected void ddlClass_Changed(object sender, EventArgs e)
    {
        string v = ddlClass.SelectedValue;
        string[] p = v.Split('|');
        if (p.Length == 2)
        {
            int.TryParse(p[0], out CurGrade);
            int.TryParse(p[1], out CurClass);
        }
        CurSession = LearnSite.Common.CheckSession.ForClass(CurGrade, CurClass);
        BindAll();
    }

    protected void ddlDate_Changed(object sender, EventArgs e)
    {
        CurDate = ddlDate.SelectedValue;
        BindAll();
    }

    protected void ddlSession_Changed(object sender, EventArgs e)
    {
        CurSession = ddlSession.SelectedValue;
        BindAll();
    }

    protected void ddlState_Changed(object sender, EventArgs e)
    {
        BindAll();
    }

    protected void btnRefresh_Click(object sender, EventArgs e)
    {
        BindAll();
    }

    /// <summary>批量通过「完全一致且尚未处理」的记录（不扣分，只改状态）。</summary>
    protected void btnPassAll_Click(object sender, EventArgs e)
    {
        DataTable src = ckbll.GetByDate(CurDate, CurGrade, CurClass);
        int n = 0;
        for (int i = 0; i < src.Rows.Count; i++)
        {
            int ca = 0;
            try { ca = Convert.ToInt32(src.Rows[i]["Caudit"]); } catch { ca = 0; }
            int linked = 0;
            try { linked = Convert.ToInt32(src.Rows[i]["ClinkedId"]); } catch { linked = 0; }
            string mj = src.Rows[i]["CmatchJson"] == DBNull.Value ? "" : src.Rows[i]["CmatchJson"].ToString();
            if (ca == 0 && linked > 0 && CountDiff(mj) == 0)
            {
                int id = Convert.ToInt32(src.Rows[i]["Id"]);
                string by = "";
                try { by = HttpUtility.UrlDecode(tcook.Hname); }
                catch { by = ""; }
                ckbll.PassOnly(id, by);
                n++;
            }
        }
        BindAll();
        Response.Write("<script>alert('已通过 " + n.ToString() + " 条完全一致的记录');</script>");
    }
}
