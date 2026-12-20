using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

/// <summary>
/// 学生详细收集页：把某学生在收集表里填写的具体内容，按学生收集页模板原样回显，
/// 支持按班级 / 学号 / 姓名三个下拉筛选、上一个 / 下一个切换学生，
/// 并可为该学生打「数据分」（A–E 五个等级按钮，A 最高、E 最低，满分 10 分），
/// 打错了可以「取消打分」退回未打分状态（学生随之解除锁定、可以重新提交）。
/// 只允许收集表的创建老师使用。
/// </summary>
public partial class Teacher_qfdetail : System.Web.UI.Page
{
    /// <summary>数据分各等级的字母，与 ScoreOptions 一一对应（不含 F，最低只到 E）</summary>
    private static readonly string[] ScoreLetters = { "A", "B", "C", "D", "E" };

    /// <summary>数据分各等级对应的分值，与 ScoreLetters 一一对应（满分 10 分）</summary>
    private static readonly int[] ScoreOptions = { 10, 8, 6, 4, 2 };

    /// <summary>
    /// 等级按钮共用的表单字段名：同名按钮浏览器只提交被点击的那个，
    /// 提交值就是字母，因此识别点击不依赖 ViewState。
    /// </summary>
    private const string ScoreFieldName = "qfdScore";

    /// <summary>
    /// 「取消打分」按钮的表单字段名：与等级按钮同理，点击时浏览器会带上这个字段，
    /// 服务端据此把数据分改回 -1（未打分）。
    /// </summary>
    private const string UnscoreFieldName = "qfdUnscore";

    private readonly LearnSite.BLL.QfTask taskBll = new LearnSite.BLL.QfTask();
    private readonly LearnSite.BLL.QfData dataBll = new LearnSite.BLL.QfData();

    private LearnSite.Model.QfTask currentTask = null;
    private int currentQid = 0;
    private DataTable rows = null;

    /// <summary>当前查看的提交记录（Did），跨回发保存在 ViewState</summary>
    private int CurrentDid
    {
        get
        {
            object value = ViewState["qfdDid"];
            return value == null ? 0 : (int)value;
        }
        set { ViewState["qfdDid"] = value; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        Master.Page.Title = LearnSite.Common.CookieHelp.SetMainPageTitle() + "学生详细收集页";

        currentQid = GetQueryInt("qid");
        if (currentQid <= 0)
        {
            ShowFeedback("缺少收集表 id。", true);
            return;
        }

        currentTask = taskBll.GetModel(currentQid);
        if (currentTask == null)
        {
            ShowFeedback("收集表不存在或已被删除。", true);
            return;
        }
        if (!taskBll.IsOwner(currentQid, new LearnSite.Model.TeaCook().Hid))
        {
            ShowFeedback("该收集表不属于当前教师账号，无法查看。", true);
            return;
        }

        PanelDetail.Visible = true;
        // 「显示学号」控制下方一行的学号下拉是否显示
        SpanSnum.Visible = ChkShowSnum.Checked;
        HLBack.NavigateUrl = "qfmanage.aspx?qid=" + currentQid;
        HLstudent.NavigateUrl = ResolveUrl("~/student/qf.aspx") + "?qid=" + currentQid;

        rows = dataBll.GetListByQid(currentQid, 0, 0).Tables[0];
        SortRows();

        if (!IsPostBack)
        {
            CurrentDid = GetQueryInt("did");
        }
        else
        {
            // 三个筛选下拉切换时，直接读回传的表单值定位学生（不依赖 ViewState 与 SelectedIndexChanged）
            int navigated = ResolvePickerDid();
            if (navigated > 0)
                CurrentDid = navigated;
        }

        if (rows.Rows.Count == 0)
        {
            BindEmpty();
            return;
        }

        int index = IndexOfDid(CurrentDid);
        if (index < 0)
            index = 0;

        DataRow row = rows.Rows[index];
        CurrentDid = ToInt(row["Did"]);

        int score = ToScore(row["Dscore"]);
        bool graded = false;
        if (IsPostBack)
            score = ApplyScoreClick(row, score, out graded);

        // 打完分自动切到下一个学生，方便连续批阅；已经是最后一个就停在本页
        if (graded && index < rows.Rows.Count - 1)
        {
            index++;
            row = rows.Rows[index];
            CurrentDid = ToInt(row["Did"]);
            score = ToScore(row["Dscore"]);
        }

        BindBar(row, index);
        BindMeta(row);
        BindFrame(row);
        BindScore(score);
        BindMissing(row);
    }

    /// <summary>「显示未上交名单」勾选状态变化：AutoPostBack 后由 Page_Load 重新绑定，无需额外处理</summary>
    protected void ChkMissing_CheckedChanged(object sender, EventArgs e)
    {
    }

    /// <summary>「显示姓名」勾选状态变化：AutoPostBack 后由 Page_Load 重新构建姓名下拉，无需额外处理</summary>
    protected void ChkShowName_CheckedChanged(object sender, EventArgs e)
    {
    }

    /// <summary>排序方式变化：AutoPostBack 后由 Page_Load 重新排序并绑定，无需额外处理</summary>
    protected void DDLSort_SelectedIndexChanged(object sender, EventArgs e)
    {
    }

    /// <summary>「显示学号」勾选变化：AutoPostBack 后由 Page_Load 控制学号下拉显示，无需额外处理</summary>
    protected void ChkShowSnum_CheckedChanged(object sender, EventArgs e)
    {
    }

    #region  渲染

    /// <summary>没有提交数据时的占位</summary>
    private void BindEmpty()
    {
        LitScoreBtns.Text = "";
        LitScoreTip.Text = "";
        LitMeta.Text = "<span class=\"qfd-empty\">暂时还没有学生提交，无法查看详情。</span>";
        LitFrame.Text = "";
        DDLClass.Enabled = false;
        DDLSnum.Enabled = false;
        DDLName.Enabled = false;
        BtnPrev.Enabled = false;
        BtnNext.Enabled = false;
        BtnDelete.Enabled = false;
        ChkMissing.Enabled = false;
        ChkShowName.Enabled = false;
        PanelMissing.Visible = false;
        LitMissingHead.Text = "";
        LitMissing.Text = "";
    }

    /// <summary>
    /// 班级 / 学号 / 姓名三个下拉与上一个 / 下一个按钮。
    /// 下拉每次加载都重建：回发后 ViewState 里的选中项可能与实际要展示的学生不一致。
    /// </summary>
    private void BindBar(DataRow current, int index)
    {
        BuildPicker(current);

        DDLClass.Enabled = DDLClass.Items.Count > 1;
        DDLSnum.Enabled = DDLSnum.Items.Count > 1;
        DDLName.Enabled = DDLName.Items.Count > 1;

        BtnPrev.Enabled = index > 0;
        BtnNext.Enabled = index < rows.Rows.Count - 1;
        // 显式复位：上一轮若是空列表（BindEmpty 把它置灰）会被 ViewState 带过来
        BtnDelete.Enabled = true;
        ChkMissing.Enabled = true;
        ChkShowName.Enabled = true;
    }

    /// <summary>构建三个筛选下拉，并把它们都定位到当前学生</summary>
    private void BuildPicker(DataRow current)
    {
        int currentClass = ToInt(current["Dclass"]);
        string currentDid = ToInt(current["Did"]).ToString();

        // 班级：去重后升序
        List<int> classes = new List<int>();
        foreach (DataRow row in rows.Rows)
        {
            int cls = ToInt(row["Dclass"]);
            if (!classes.Contains(cls))
                classes.Add(cls);
        }
        classes.Sort();

        DDLClass.Items.Clear();
        foreach (int cls in classes)
            DDLClass.Items.Add(new ListItem(cls > 0 ? cls + "班" : "未填班级", cls.ToString()));
        SelectByValue(DDLClass, currentClass.ToString());

        // 学号 / 姓名：只列当前班级的学生（没有班级信息时列全部），值都是该条提交的 Did
        bool showName = ChkShowName.Checked;
        DDLSnum.Items.Clear();
        DDLName.Items.Clear();
        int shown = 0;
        foreach (DataRow row in rows.Rows)
        {
            if (currentClass > 0 && ToInt(row["Dclass"]) != currentClass)
                continue;

            string did = ToInt(row["Did"]).ToString();
            DDLSnum.Items.Add(new ListItem(Str(row["Dsnum"]), did));

            shown++;
            string name;
            if (!showName)
            {
                // 不显示姓名：用「作品1、作品2…」代替，便于盲评
                name = "作品" + shown;
            }
            else
            {
                name = Str(row["Dsname"]);
            }
            // 姓名 / 作品序号下拉里都给学生已打数据分（批阅过）的加 ✔ 标识
            if (ToScore(row["Dscore"]) >= 0)
                name += " ✔";
            DDLName.Items.Add(new ListItem(name, did));
        }
        SelectByValue(DDLSnum, currentDid);
        SelectByValue(DDLName, currentDid);
    }

    /// <summary>把下拉定位到指定值，值不存在时保持第一项</summary>
    private static void SelectByValue(DropDownList list, string value)
    {
        ListItem item = list.Items.FindByValue(value);
        if (item != null)
            item.Selected = true;
    }

    /// <summary>
    /// 按「排序」下拉重排提交列表：0 时间 / 1 学号 / 2 IP / 3 小组 / 4 机号。
    /// DataTable.Rows 不跟随 DefaultView.Sort，因此排序后重新生成 DataTable。
    /// </summary>
    private void SortRows()
    {
        if (rows == null || rows.Rows.Count <= 1)
            return;

        string order;
        switch (DDLSort.SelectedValue)
        {
            case "0":
                order = "Dclass ASC, Dtime ASC, Did ASC";
                break;
            case "2":
                order = "Dclass ASC, Dip ASC, Did ASC";
                break;
            case "3":
                order = "Dclass ASC, Dgroup ASC, Dsnum ASC";
                break;
            case "4":
                AddSeatColumn();
                order = "Dclass ASC, SeatNo ASC, Dsnum ASC";
                break;
            default:
                order = "Dclass ASC, Dsnum ASC";
                break;
        }

        rows.DefaultView.Sort = order;
        rows = rows.DefaultView.ToTable();
    }

    /// <summary>按 Students.Sseat 补充机号列（数字自然序，空机号排最后），用于机号排序</summary>
    private void AddSeatColumn()
    {
        if (!rows.Columns.Contains("SeatNo"))
            rows.Columns.Add("SeatNo", typeof(int));

        List<string> sidList = new List<string>();
        foreach (DataRow r in rows.Rows)
        {
            int sid = ToInt(r["Dsid"]);
            if (sid > 0)
                sidList.Add(sid.ToString());
        }
        if (sidList.Count == 0)
            return;

        DataTable dtSeat = LearnSite.DBUtility.DbHelperSQL.Query(
            "SELECT Sid,Sseat FROM Students WHERE Sid IN (" + string.Join(",", sidList.ToArray()) + ")").Tables[0];
        Dictionary<int, int> seats = new Dictionary<int, int>();
        foreach (DataRow r in dtSeat.Rows)
        {
            string seat = DBNull.Value.Equals(r["Sseat"]) ? "" : Convert.ToString(r["Sseat"]).Trim();
            int no;
            if (!Int32.TryParse(seat, out no))
                no = Int32.MaxValue;
            seats[ToInt(r["Sid"])] = no;
        }

        foreach (DataRow r in rows.Rows)
        {
            int no;
            if (!seats.TryGetValue(ToInt(r["Dsid"]), out no))
                no = Int32.MaxValue;
            r["SeatNo"] = no;
        }
    }

    /// <summary>某个班级里第一条提交的 Did（按列表顺序），没有返回 0</summary>
    private int FirstDidInClass(int cls)
    {
        if (rows == null)
            return 0;

        foreach (DataRow row in rows.Rows)
        {
            if (ToInt(row["Dclass"]) == cls)
                return ToInt(row["Did"]);
        }
        return 0;
    }

    /// <summary>这次打分归属的学案/年级/学期（「正在查看：姓名 学号 班级 提交时间」这一行已按需求去除）</summary>
    private void BindMeta(DataRow row)
    {
        StringBuilder sb = new StringBuilder();

        // 收集表本身没有年级/学期，打分归属的学期由它绑定的学案决定（pingjia 的 H5 分按学案学期累加）
        if (currentTask.Qcid > 0)
        {
            LearnSite.Model.Courses course = new LearnSite.BLL.Courses().GetModel(currentTask.Qcid);
            sb.Append("所属学案：");
            if (course == null)
            {
                sb.Append("学案 ").Append(currentTask.Qcid).Append("（已删除，本次打分不计入学期 H5 分）");
            }
            else
            {
                sb.Append(Html(course.Ctitle));
                sb.Append("　").Append(ToInt(course.Cobj)).Append("年级·")
                  .Append(ToInt(course.Cterm) == 2 ? "第二学期" : "第一学期");
                sb.Append("<span class=\"qfd-note\">本次打分计入该学案所在学期的 H5 分</span>");
            }
        }
        else
        {
            sb.Append("所属学案：未绑定<span class=\"qfd-note\">本次打分不计入学期 H5 分</span>");
        }
        LitMeta.Text = sb.ToString();
    }

    /// <summary>用学生收集页模板回显该学生的提交（带 sid 预览模式）</summary>
    private void BindFrame(DataRow row)
    {
        string url = ResolveUrl("~/student/qf.aspx")
            + "?qid=" + currentQid
            + "&sid=" + ToInt(row["Dsid"])
            + "&_=" + DateTime.Now.Ticks;

        LitFrame.Text = "<iframe class=\"qfd-frame\" src=\"" + HttpUtility.HtmlEncode(url)
            + "\" scrolling=\"auto\"></iframe>";
    }

    /// <summary>数据分的等级按钮、取消打分按钮与提示（只显示等级字母，不显示分值）</summary>
    private void BindScore(int score)
    {
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < ScoreLetters.Length; i++)
        {
            sb.Append("<button type=\"submit\" class=\"qfd-btn qfd-score-btn");
            if (ScoreOptions[i] == score)
                sb.Append(" qfd-score-btn--on");
            sb.Append("\" name=\"").Append(ScoreFieldName)
                .Append("\" value=\"").Append(ScoreLetters[i])
                .Append("\">").Append(ScoreLetters[i]).Append("</button>");
        }

        // 已打分才显示「取消打分」：清空数据分后学生会解除锁定、可以重新提交
        if (score >= 0)
        {
            sb.Append("<button type=\"submit\" class=\"qfd-btn qfd-score-btn\" name=\"")
              .Append(UnscoreFieldName)
              .Append("\" value=\"1\" title=\"清空数据分，学生可以重新提交\"")
              .Append(" onclick=\"return confirm('确定取消这名学生的数据分吗？\\n取消后学生可以重新提交，可能覆盖现在的内容。');\"")
              .Append(">取消打分</button>");
        }
        LitScoreBtns.Text = sb.ToString();

        LitScoreTip.Text = score >= 0
            ? "当前：" + LearnSite.BLL.QfData.ScoreGrade(score) + "（学生已锁定，不能重新提交）"
            : "尚未打分（学生可以重新提交）";
    }

    /// <summary>
    /// 勾选「显示未上交名单」后，列出本班今天还没有提交该收集表的学生：
    /// 红底＝今天已签到但未提交，灰底＝今天未签到（口径与 webform/Analysis.aspx 的未测验学生名单一致）。
    /// </summary>
    private void BindMissing(DataRow row)
    {
        bool show = ChkMissing.Checked;
        PanelMissing.Visible = show;
        if (!show)
        {
            LitMissingHead.Text = "";
            LitMissing.Text = "";
            return;
        }

        int grade = ToInt(row["Dgrade"]);
        int cls = ToInt(row["Dclass"]);
        string head = "本班未上交名单";
        if (cls <= 0)
        {
            LitMissingHead.Text = head;
            LitMissing.Text = "<span class=\"qfd-no-missing\">当前提交没有班级信息，无法统计本班名单。</span>";
            return;
        }

        DataTable dt;
        try
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("SELECT s.Snum, s.Sname, ");
            sql.Append("CASE WHEN EXISTS(SELECT 1 FROM Signin q WHERE q.Qsid=s.Sid");
            sql.Append(" AND q.Qyear=YEAR(GETDATE()) AND q.Qmonth=MONTH(GETDATE()) AND q.Qday=DAY(GETDATE()))");
            sql.Append(" THEN 1 ELSE 0 END AS IsSigned ");
            sql.Append("FROM Students s ");
            sql.Append("WHERE NOT EXISTS(SELECT 1 FROM QfData d WHERE d.Qid=").Append(currentQid).Append(" AND d.Dsid=s.Sid)");
            sql.Append(" AND s.Sclass=").Append(cls);
            if (grade > 0)
                sql.Append(" AND s.Sgrade=").Append(grade);
            sql.Append(" ORDER BY s.Snum");

            dt = LearnSite.DBUtility.DbHelperSQL.Query(sql.ToString()).Tables[0];
        }
        catch
        {
            LitMissingHead.Text = head;
            LitMissing.Text = "<span class=\"qfd-no-missing\">读取学生名单失败。</span>";
            return;
        }

        if (dt.Rows.Count == 0)
        {
            LitMissingHead.Text = head + "（0 人）";
            LitMissing.Text = "<span class=\"qfd-no-missing\">本班学生都已提交。</span>";
            return;
        }

        int signedNo = 0;
        StringBuilder tags = new StringBuilder();
        tags.Append("<div class=\"qfd-error-list\">");
        foreach (DataRow r in dt.Rows)
        {
            bool signed = ToInt(r["IsSigned"]) > 0;
            if (signed)
                signedNo++;
            tags.Append("<span class=\"qfd-error-tag").Append(signed ? "" : " not-signed")
                .Append("\" title=\"").Append(signed ? "已签到，未提交" : "今天未签到").Append("\">")
                .Append(Html(LastTwo(r["Snum"]))).Append(' ').Append(Html(r["Sname"]))
                .Append("</span>");
        }
        tags.Append("</div>");

        int unsignedNo = dt.Rows.Count - signedNo;
        LitMissingHead.Text = head + "（" + dt.Rows.Count + " 人）"
            + "<span class=\"qfd-missing-legend\">红底＝已签到未上交（" + signedNo + " 人）　灰底＝今天未签到（" + unsignedNo + " 人）</span>";
        LitMissing.Text = tags.ToString();
    }

    #endregion  渲染

    #region  交互

    protected void BtnPrev_Click(object sender, EventArgs e)
    {
        Move(-1);
    }

    protected void BtnNext_Click(object sender, EventArgs e)
    {
        Move(1);
    }

    /// <summary>删除当前学生的提交信息，然后原位显示剩下的（索引自然落到后一位）</summary>
    protected void BtnDelete_Click(object sender, EventArgs e)
    {
        if (CurrentDid <= 0)
        {
            ShowFeedback("无法确定要删除的学生，未删除。", true);
            return;
        }

        if (!dataBll.Delete(CurrentDid))
        {
            ShowFeedback("删除失败，该条提交可能已被删除。", true);
            return;
        }

        ShowFeedback("已删除该学生的提交信息。", false);
        ReloadRows();
    }

    /// <summary>删除后重新取提交列表并按原来的位置重绘</summary>
    private void ReloadRows()
    {
        int index = IndexOfDid(CurrentDid);
        rows = dataBll.GetListByQid(currentQid, 0, 0).Tables[0];
        SortRows();

        if (rows.Rows.Count == 0)
        {
            CurrentDid = 0;
            BindEmpty();
            return;
        }

        if (index >= rows.Rows.Count)
            index = rows.Rows.Count - 1;
        if (index < 0)
            index = 0;

        DataRow row = rows.Rows[index];
        CurrentDid = ToInt(row["Did"]);

        BindBar(row, index);
        BindMeta(row);
        BindFrame(row);
        BindScore(ToScore(row["Dscore"]));
        BindMissing(row);
    }

    /// <summary>
    /// 回发者是三个筛选下拉之一时，从回传的表单值定位要查看的学生。
    /// 不依赖 ViewState 还原与 SelectedIndexChanged，所以即使下拉选项没被还原也能正常切换。
    /// 班号下拉回传班级号（跳到该班第一条提交），学号 / 姓名下拉回传的是该条提交的 Did。
    /// 其它回发（例如保存数据分）返回 0，表示沿用当前查看的学生。
    /// </summary>
    private int ResolvePickerDid()
    {
        string target = Request.Form["__EVENTTARGET"];
        if (string.IsNullOrEmpty(target))
            return 0;

        if (target == DDLClass.UniqueID)
            return FirstDidInClass(ParseInt(Request.Form[DDLClass.UniqueID]));

        if (target == DDLSnum.UniqueID)
            return ParseInt(Request.Form[DDLSnum.UniqueID]);

        if (target == DDLName.UniqueID)
            return ParseInt(Request.Form[DDLName.UniqueID]);

        return 0;
    }

    /// <summary>
    /// 点击某个等级按钮时落库。各等级按钮同名（ScoreFieldName），浏览器只提交被点击那个的字母，
    /// 所以无需 ViewState 就能识别。无法识别的字母（例如旧页面残留的 F）一律忽略，不落库。
    /// 「取消打分」按钮同理，带的是 UnscoreFieldName，点击后把分数改回 -1。
    /// 落库后同步改掉内存里的 DataRow，后续 BindBar 才能立刻刷新姓名下拉的 ✔ 与等级高亮。
    /// graded 为 true 表示本次确实点了等级按钮并保存成功（调用方据此自动切到下一个学生）；
    /// 取消打分不算「评分」，不会触发自动跳转。
    /// 返回本次要显示的分数；没点任何按钮则原样返回 current。
    /// </summary>
    private int ApplyScoreClick(DataRow row, int current, out bool graded)
    {
        graded = false;
        int did = row == null ? 0 : ToInt(row["Did"]);
        if (did <= 0)
            return current;

        int grade = ToInt(row["Dgrade"]);
        int cls = ToInt(row["Dclass"]);
        int group = ToInt(row["Dgroup"]);
        bool collabGroup = currentTask != null && currentTask.Qcollab == 1 && group > 0;

        // 取消打分：数据分退回 -1（未打分），学生解除锁定、可以重新提交
        if (Request.Form[UnscoreFieldName] != null)
        {
            if (collabGroup)
            {
                List<int> affected = dataBll.UpdateGroupScoreByDid(currentQid, did, -1);
                if (affected.Count == 0)
                {
                    ShowFeedback("取消打分失败，该条提交可能已被删除。", true);
                    return current;
                }
                for (int i = 0; i < affected.Count; i++)
                    LearnSite.Common.PointEngine.SyncQfWorkScore(currentQid, affected[i]);
                SyncGroupScoreRows(grade, cls, group, -1);
                NotifyCollabReadonly(grade, cls, group, false, "");
                ShowFeedback("已取消打分，该小组学生可以重新提交。", false);
                return -1;
            }

            if (!dataBll.UpdateScore(did, -1))
            {
                ShowFeedback("取消打分失败，该条提交可能已被删除。", true);
                return current;
            }

            row["Dscore"] = -1;
            LearnSite.Common.PointEngine.SyncQfWorkScore(currentQid, ToInt(row["Dsid"]));
            ShowFeedback("已取消打分，该学生可以重新提交。", false);
            return -1;
        }

        int score = ScoreFromLetter(Request.Form[ScoreFieldName]);
        if (score < 0)
            return current;

        if (collabGroup)
        {
            List<int> affected = dataBll.UpdateGroupScoreByDid(currentQid, did, score);
            if (affected.Count == 0)
            {
                ShowFeedback("保存失败，该条提交可能已被删除。", true);
                return current;
            }
            for (int i = 0; i < affected.Count; i++)
                LearnSite.Common.PointEngine.SyncQfWorkScore(currentQid, affected[i]);
            SyncGroupScoreRows(grade, cls, group, score);
            NotifyCollabReadonly(grade, cls, group, true, "老师已批阅，本组答案已锁定。");
            graded = true;
            ShowFeedback("数据分已保存并同步全组：" + LearnSite.BLL.QfData.ScoreGrade(score) + "。", false);
            return score;
        }

        if (!dataBll.UpdateScore(did, score))
        {
            ShowFeedback("保存失败，该条提交可能已被删除。", true);
            return current;
        }

        row["Dscore"] = score;
        graded = true;
        LearnSite.Common.PointEngine.SyncQfWorkScore(currentQid, ToInt(row["Dsid"]));
        ShowFeedback("数据分已保存：" + LearnSite.BLL.QfData.ScoreGrade(score) + "。", false);
        return score;
    }

    /// <summary>小组协作：整组同步内存中的数据分，便于批阅后本页立即刷新组员状态</summary>
    private void SyncGroupScoreRows(int grade, int cls, int group, int score)
    {
        if (rows == null) return;
        foreach (DataRow r in rows.Rows)
        {
            if (ToInt(r["Dgrade"]) == grade && ToInt(r["Dclass"]) == cls && ToInt(r["Dgroup"]) == group)
                r["Dscore"] = score;
        }
    }

    /// <summary>小组协作：批阅/取消批阅后通知在线组员切换只读或解除锁定</summary>
    private void NotifyCollabReadonly(int grade, int cls, int group, bool readonlyFlag, string message)
    {
        try
        {
            LearnSite.ChatServer.QfCollabHub.Instance.NotifyReadonly(currentQid, grade, cls, group, readonlyFlag, message);
        }
        catch { }
    }

    /// <summary>按当前顺序移动到上一个 / 下一个学生</summary>
    private void Move(int delta)
    {
        if (rows == null || rows.Rows.Count == 0)
            return;

        int index = IndexOfDid(CurrentDid);
        if (index < 0)
            index = 0;

        int target = index + delta;
        if (target < 0 || target >= rows.Rows.Count)
            return;

        ApplySelection(target);
    }

    /// <summary>就地切换到指定下标的学生并重绘（不做页面跳转）</summary>
    private void ApplySelection(int index)
    {
        if (rows == null || index < 0 || index >= rows.Rows.Count)
            return;

        LitFeedback.Text = "";

        DataRow row = rows.Rows[index];
        CurrentDid = ToInt(row["Did"]);

        BindBar(row, index);
        BindMeta(row);
        BindFrame(row);
        BindScore(ToScore(row["Dscore"]));
        BindMissing(row);
    }

    /// <summary>在结果集里定位某条提交，找不到返回 -1</summary>
    private int IndexOfDid(int did)
    {
        if (did <= 0 || rows == null)
            return -1;

        for (int i = 0; i < rows.Rows.Count; i++)
        {
            if (ToInt(rows.Rows[i]["Did"]) == did)
                return i;
        }
        return -1;
    }

    #endregion  交互

    #region  小工具

    private void ShowFeedback(string message, bool isError)
    {
        LitFeedback.Text = "<div class=\"qfd-msg " + (isError ? "qfd-msg--error" : "qfd-msg--info")
            + "\">" + Html(message) + "</div>";
    }

    private int GetQueryInt(string name)
    {
        return ParseInt(Request.QueryString[name]);
    }

    private static int ParseInt(string value)
    {
        int parsed;
        return int.TryParse(value, out parsed) ? parsed : 0;
    }

    private static int ToInt(object value)
    {
        if (value == null)
            return 0;
        int parsed;
        return int.TryParse(value.ToString(), out parsed) ? parsed : 0;
    }

    /// <summary>等级字母换分值：A=10、B=8、C=6、D=4、E=2；不是 A–E 返回 -1（表示没点等级按钮）</summary>
    private static int ScoreFromLetter(string letter)
    {
        if (string.IsNullOrEmpty(letter))
            return -1;

        int index = Array.IndexOf(ScoreLetters, letter.Trim().ToUpperInvariant());
        return index < 0 ? -1 : ScoreOptions[index];
    }

    /// <summary>
    /// 数据分：-1 表示未打分。不能复用 ToInt，否则 DBNull 会变成 0（即 F）而误判。
    /// </summary>
    private static int ToScore(object value)
    {
        if (value == null || value == DBNull.Value)
            return -1;

        string raw = value.ToString().Trim();
        if (raw.Length == 0)
            return -1;

        int parsed;
        return int.TryParse(raw, out parsed) ? parsed : -1;
    }

    private static string Str(object value)
    {
        return value == null ? "" : value.ToString();
    }

    private static string Html(object value)
    {
        return HttpUtility.HtmlEncode(value == null ? "" : value.ToString());
    }

    /// <summary>学号只显示后两位，和 webform/Analysis.aspx 的未测验学生名单一致</summary>
    private static string LastTwo(object value)
    {
        string num = Str(value).Trim();
        return num.Length <= 2 ? num : num.Substring(num.Length - 2);
    }

    #endregion  小工具
}