using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net;

public partial class SubmitForm : System.Web.UI.Page
{
    private LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
    private LearnSite.BLL.Check ckbll = new LearnSite.BLL.Check();

    /// <summary>本节课节次（P3 形式），提交时写库。</summary>
    private string CurSession = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            LearnSite.Common.CookieHelp.JudgeStudentCookies();
            return;
        }

        // 模拟学生（Sid<0）不参与课前检查：不渲染检查表，直接返回原页面或首页
        if (!IsPostBack && cook.IsExist() && cook.Sid <= 0)
        {
            string back = Request.QueryString["url"];
            if (string.IsNullOrEmpty(back) || back.IndexOf("sub.aspx", StringComparison.OrdinalIgnoreCase) >= 0
                || back.StartsWith("http", StringComparison.OrdinalIgnoreCase))
            {
                back = "~/index.aspx";
            }
            Response.Redirect(back, false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }

        if (!IsPostBack)
        {
            try
            {
                InitializePageData();
                LoadStudentInfo();
                if (string.IsNullOrEmpty(snum.Text)) { return; }

                CurSession = LearnSite.Common.CheckSession.ForClass(cook.Sgrade, cook.Sclass);

                // 本节课已经交过 → 直接放行，不渲染表单（没有「已提交页面」）
                RedirectIfSubmitted();

                BindLastUserData();
                BindDeviceStatus();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Page_Load错误: " + ex.Message);
            }
        }
        else
        {
            CurSession = LearnSite.Common.CheckSession.ForClass(cook.Sgrade, cook.Sclass);
        }

        int sn = LearnSite.Common.CheckSession.Number(CurSession);
        lblPeriod.Text = sn > 0 ? ("第 " + sn.ToString() + " 节") : "本 节";
    }

    // 初始化基础数据
    private void InitializePageData()
    {
        string ip = LearnSite.Common.Computer.MyIp();
        lblIpAddressValue.Text = ip;
        lblPcNameValue.Text = GetHostName(ip);
        lblPcBox.Text = lblPcNameValue.Text;
    }

    // 加载学生信息
    private void LoadStudentInfo()
    {
        if (!LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            Response.Redirect("~/index.aspx");
            return;
        }

        snum.Text = cook.Snum;
        sid.Text = cook.Sid.ToString();
        sname.Text = Server.UrlDecode(cook.Sname);
        sclass.Text = string.Format("{0}年级{1}班", cook.Sgrade, cook.Sclass);
        lblSnumShow.Text = cook.Snum;

        string nm = sname.Text;
        lblAvatar.Text = nm.Length > 0 ? nm.Substring(0, 1) : "学";
    }

    // 获取主机名
    private string GetHostName(string ip)
    {
        try
        {
            LearnSite.BLL.Computers cbll = new LearnSite.BLL.Computers();
            LearnSite.Model.Computers cmodel = cbll.GetModelByIp(ip);
            return (cmodel != null) ? cmodel.Pmachine : "未知主机";
        }
        catch
        {
            return "未知主机";
        }
    }

    // 本节课已提交 → 直接按原逻辑跳转
    private void RedirectIfSubmitted()
    {
        int sid2;
        if (!int.TryParse(sid.Text, out sid2) || sid2 <= 0) { return; }
        DataTable t = ckbll.GetStudentRecord(sid2, LearnSite.Common.CheckSession.Today(), CurSession);
        if (t.Rows.Count > 0) { SafeRedirect(); }
    }

    /// <summary>当前班正在上的学案名（没点上课则为空）。</summary>
    private string GetCourseName()
    {
        try
        {
            string sql = "select top 1 Ctitle from Courses where Cid=("
                + "select top 1 Rcid from Room where Rgrade=" + cook.Sgrade.ToString()
                + " and Rclass=" + cook.Sclass.ToString() + " and Rset=1 and Rcid>0)";
            DataTable t = LearnSite.DBUtility.DbHelperSQL.Query(sql).Tables[0];
            if (t.Rows.Count > 0) { return t.Rows[0]["Ctitle"].ToString(); }
        }
        catch { }
        return "";
    }

    // 绑定上一次使用记录
    private void BindLastUserData()
    {
        string ip = lblIpAddressValue.Text;
        int currentSid = 0;

        if (!int.TryParse(sid.Text, out currentSid))
        {
            lname.Text = "信息异常";
            return;
        }

        try
        {
            bool foundRecord = false;

            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["SqlServer"].ConnectionString))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT TOP 1 xuehao, sname, ClassName FROM CheckRecords
                      WHERE IpAddress=@Ip AND snid<>@CurrentSid AND Crole=1
                      ORDER BY Id DESC", conn))
                {
                    cmd.Parameters.AddWithValue("@Ip", ip);
                    cmd.Parameters.AddWithValue("@CurrentSid", currentSid);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lname.Text = string.Format("{0} {1}", reader["ClassName"], reader["sname"]);
                            foundRecord = true;
                        }
                    }
                }

                if (!foundRecord)
                {
                    using (SqlCommand cmd = new SqlCommand(
                        @"SELECT TOP 1 qgrade, qclass, qname FROM Signin
                          WHERE qip=@Ip AND (qsid IS NULL OR qsid<>@CurrentSid)
                          ORDER BY qdate DESC", conn))
                    {
                        cmd.Parameters.AddWithValue("@Ip", ip);
                        cmd.Parameters.AddWithValue("@CurrentSid", currentSid);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lname.Text = string.Format("{0}年级{1}班 {2}",
                                    reader["qgrade"], reader["qclass"], reader["qname"]);
                                foundRecord = true;
                            }
                        }
                    }
                }
            }

            if (!foundRecord)
            {
                lname.Text = "本机首次使用";
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("BindLastUserData错误: " + ex.Message);
            lname.Text = "查询失败";
        }
    }

    /// <summary>设备现状：教师台账（只读照片 + 固有缺陷）+ 上一节组长勾的问题。</summary>
    private void BindDeviceStatus()
    {
        string ip = lblIpAddressValue.Text;
        System.Text.StringBuilder sb = new System.Text.StringBuilder();

        string baseIssue = "";
        int lid = 0;
        DataTable photos = null;

        try
        {
            DataTable lg = ckbll.GetLedger(ip);
            if (lg.Rows.Count > 0)
            {
                baseIssue = lg.Rows[0]["Lissue"] == DBNull.Value ? "" : lg.Rows[0]["Lissue"].ToString().Trim();
                lid = Convert.ToInt32(lg.Rows[0]["Lid"]);
            }
        }
        catch { }

        if (lid > 0)
        {
            try { photos = ckbll.GetLedgerPhotos(lid); }
            catch { }
        }

        // 照片（只读，点开原图）
        if (photos != null && photos.Rows.Count > 0)
        {
            sb.Append("<div class=\"photos\">");
            for (int i = 0; i < photos.Rows.Count && i < 6; i++)
            {
                string pid = photos.Rows[i]["Pid"].ToString();
                sb.Append("<a class=\"photo\" target=\"_blank\" href=\"student/checkphoto.ashx?pid=").Append(pid).Append("\">");
                sb.Append("<img src=\"student/checkphoto.ashx?pid=").Append(pid).Append("\" alt=\"设备照片\" /></a>");
            }
            sb.Append("</div>");
        }
        else
        {
            sb.Append("<div class=\"photos\"><div style=\"width:130px;height:90px;border:1px dashed #cbd5e1;border-radius:11px;display:flex;align-items:center;justify-content:center;color:#94a3b8;font-size:11px\">本机暂无照片</div></div>");
        }

        // 标签
        sb.Append("<div class=\"tags\">");
        if (baseIssue.Length > 0)
        {
            sb.Append("<span class=\"tag tag-base\">原视台账 ").Append(Server.HtmlEncode(baseIssue)).Append("</span>");
        }

        string leaderName = "";
        string leaderTime = "";
        int leaderIssues = 0;
        try
        {
            DataTable lt = ckbll.GetLatestLeader(ip);
            if (lt.Rows.Count > 0)
            {
                DataRow lr = lt.Rows[0];
                leaderName = lr["sname"] == DBNull.Value ? "" : lr["sname"].ToString();
                leaderTime = lr["SubmitTime"] == DBNull.Value ? "" : Convert.ToDateTime(lr["SubmitTime"]).ToString("MM-dd HH:mm");

                string[] keys = LearnSite.BLL.Check.KEYS;
                string[] labels = LearnSite.BLL.Check.LABELS;
                for (int i = 0; i < keys.Length; i++)
                {
                    if (LearnSite.BLL.Check.B(lr[keys[i]]) == 1)
                    {
                        leaderIssues++;
                        sb.Append("<span class=\"tag tag-new\">上节 · ").Append(labels[i]).Append("</span>");
                    }
                }
            }
        }
        catch { }

        if (baseIssue.Length == 0 && leaderIssues == 0)
        {
            sb.Append("<span class=\"tag tag-none\">✓ 本机暂无设备问题记录</span>");
        }
        sb.Append("</div>");

        sb.Append("<div class=\"device-foot\">");
        sb.Append("<span>原视台账 <b>").Append(baseIssue.Length > 0 ? "有记录" : "无").Append("</b></span>");
        if (leaderName.Length > 0)
        {
            sb.Append("<span>上一节检查 <b>").Append(Server.HtmlEncode(leaderName)).Append("（").Append(leaderTime).Append("）</b></span>");
        }
        else
        {
            sb.Append("<span>上一节检查 <b>无记录</b></span>");
        }
        sb.Append("<span>问题 <b>").Append(leaderIssues.ToString()).Append(" 项</b></span>");
        sb.Append("</div>");

        LitDevice.Text = sb.ToString();
        lblDevCount.Text = (baseIssue.Length > 0 ? "1" : "0") + " 项台账 / " + leaderIssues.ToString() + " 项上节";
    }

    // 表单提交
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        int result = SaveFormData();
        if (result == 1 || result == -1)
        {
            SetSubmissionCookie();
            SafeRedirect();
        }
        else
        {
            Response.Write("<script>alert('提交失败，请重试！')</script>");
        }
    }

    // 检查是否有任何问题项被选中
    private bool HasAnyIssues()
    {
        return CheckListSelected(cblHygiene) ||
               CheckListSelected(cblEquipmentArrangement) ||
               CheckListSelected(cblDeviceIssues);
    }

    private bool CheckListSelected(CheckBoxList list)
    {
        foreach (ListItem item in list.Items)
        {
            if (item.Selected) return true;
        }
        return false;
    }

    /// <summary>1=成功，-1=已提交（直接放行），0=失败。</summary>
    private int SaveFormData()
    {
        int sid2;
        if (!int.TryParse(sid.Text, out sid2) || sid2 <= 0)
        {
            Response.Write("<script>alert('学生信息不完整，请重新登录！')</script>");
            return 0;
        }

        LearnSite.Model.CheckRecord m = new LearnSite.Model.CheckRecord();
        m.PcName = lblPcNameValue.Text;
        m.IpAddress = lblIpAddressValue.Text;
        m.ClassName = sclass.Text;

        m.HasRubbish = cblHygiene.Items[0].Selected;
        m.DrawerClean = cblHygiene.Items[1].Selected;
        m.EquipmentArranged = cblEquipmentArrangement.Items[0].Selected;
        m.ChairAdjusted = cblEquipmentArrangement.Items[1].Selected;
        m.KeyboardMouseDamaged = cblDeviceIssues.Items[0].Selected;
        m.CableUnplugged = cblDeviceIssues.Items[1].Selected;
        m.PeripheralUnplugged = cblDeviceIssues.Items[2].Selected;
        m.ScreenMarked = cblDeviceIssues.Items[3].Selected;

        m.Snid = sid2;
        m.Xuehao = snum.Text;
        m.Sname = sname.Text;
        m.Sclass = sclass.Text;

        // Suser 保留原语义：上机位的上一位使用者
        m.Suser = lname.Text;
        if (m.Suser.IndexOf("本机首次使用") >= 0 || m.Suser.IndexOf("无上机记录") >= 0)
        {
            m.Suser = "";
        }

        m.Comment = "";
        m.Cdate = LearnSite.Common.CheckSession.Today();
        m.Csession = CurSession;
        m.Cnormal = !HasAnyIssues();
        m.Ccourse = GetCourseName();

        try
        {
            int r = ckbll.SubmitStudent(m);
            if (r < 0) { return -1; }      // 已提交 → 直接放行
            return r > 0 ? 1 : 0;          // 记录 Id 归一成「成功」
        }
        catch (SqlException sqlEx)
        {
            System.Diagnostics.Debug.WriteLine("SQL错误: " + sqlEx.Message);
            System.Diagnostics.Debug.WriteLine("错误号: " + sqlEx.Number);

            string errorMsg = "提交失败";
            if (sqlEx.Number == 208) // 表或视图不存在
            {
                errorMsg = "系统表不存在，请联系管理员";
            }
            else if (sqlEx.Number == 207) // 列名无效
            {
                errorMsg = "数据库结构异常，请联系管理员";
            }
            else if (sqlEx.Number == 547) // 外键约束
            {
                errorMsg = "数据关联错误，请重试";
            }

            Response.Write("<script>alert('" + errorMsg + "！')</script>");
            return 0;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("提交检查失败: " + ex.Message);
            Response.Write("<script>alert('提交失败，请重试！')</script>");
            return 0;
        }
    }

    // 安全跳转：有 url 回原页；快速模式进当前学案；否则学生首页
    private void SafeRedirect()
    {
        string targetUrl = GetSafeRedirectUrl();
        if (!string.IsNullOrEmpty(targetUrl))
        {
            Response.Redirect(targetUrl, true);
            return;
        }

        try
        {
            LearnSite.BLL.Room rm = new LearnSite.BLL.Room();
            if (rm.IsRopen(cook.Sgrade, cook.Sclass))
            {
                string cid = rm.IsRopenRcid(cook.Sgrade, cook.Sclass);
                if (!string.IsNullOrEmpty(cid))
                {
                    Response.Redirect("~/student/showcourse.aspx?Cid=" + cid, true);
                    return;
                }
            }
        }
        catch { }

        Response.Redirect("~/student/myinfo.aspx", true);
    }

    // 获取安全URL
    private string GetSafeRedirectUrl()
    {
        string encodedUrl = Request.QueryString["url"];
        if (string.IsNullOrEmpty(encodedUrl)) return null;

        string decodedUrl = HttpUtility.UrlDecode(encodedUrl);
        return IsValidLocalUrl(decodedUrl) ? decodedUrl : null;
    }

    // 验证本地URL
    private bool IsValidLocalUrl(string url)
    {
        if (Uri.IsWellFormedUriString(url, UriKind.Relative)) return true;

        Uri absoluteUri;
        if (Uri.TryCreate(url, UriKind.Absolute, out absoluteUri))
        {
            return string.Equals(
                absoluteUri.Authority,
                Request.Url.Authority,
                StringComparison.OrdinalIgnoreCase
            );
        }
        return false;
    }

    // 设置提交Cookie（仅前端提示用，判重以数据库为准）
    private void SetSubmissionCookie()
    {
        HttpCookie cookie = new HttpCookie("HasSubmittedForm", DateTime.Now.ToString());
        cookie.Expires = DateTime.Now.AddDays(1);
        Response.Cookies.Add(cookie);
    }

    protected void BtnExit_Click(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.ClearStudentCookies();
        Session.Abandon();
        Response.Redirect("~/index.aspx", true);
    }
}
