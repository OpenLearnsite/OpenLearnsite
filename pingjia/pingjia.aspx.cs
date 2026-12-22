using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class pingjia_pingjia : System.Web.UI.Page
{
    LearnSite.Model.TeaCook tcook = new LearnSite.Model.TeaCook();
    // 本班本学期最多签到天数（总分计算里签到项的除数），showstudents 时算出
    private int _maxSignin = 1;

    protected void Page_Load(object sender, EventArgs e)
        {
            LearnSite.Common.CookieHelp.JudgeTeacherCookies();
            if (!IsPostBack)
            {
                Master.Page.Title = LearnSite.Common.CookieHelp.SetMainPageTitle() + "学生评价";
                Lbterm.Text = LearnSite.Common.XmlHelp.GetTerm();
                Grade();
                DDLgrade.SelectedIndex = 0;
                Getclass();
                DDLclass.SelectedIndex = 0;
                ApplySavedSettings();
                RefreshStudentScores();
                showstudents();
                UpdateWeightSumLabel();
            }
        }

        private void RefreshStudentScores()
        {
            try
            {
                LearnSite.BLL.Students stu = new LearnSite.BLL.Students();
                stu.CalculateAllScores(
                    tcook.Hid,
                    int.Parse(DDLwork.SelectedValue),
                    int.Parse(DDLquiz.SelectedValue),
                    int.Parse(DDLtyper.SelectedValue),
                    int.Parse(DDLattitude.SelectedValue),
                    int.Parse(DDLsignin.SelectedValue),
                    int.Parse(DDLidle.SelectedValue),
                    int.Parse(DDLgame.SelectedValue),
                    ChkWork.Checked,
                    ChkGroup.Checked,
                    ChkDiscuss.Checked,
                    ChkForm.Checked,
                    ChkSurvey.Checked,
                    ChkWeb.Checked,
                    ChkPeer.Checked,
                    ChkAutonomic.Checked,
                    ChkLearn.Checked,
                    ChkQuiz.Checked,
                    ChkIdle.Checked,
                    ChkAttitude.Checked,
                    ChkSignin.Checked,
                    ChkTyping.Checked,
                    ChkGame2.Checked);
            }
            catch (Exception ex)
            {
                Labelmsg.Text = "数据更新异常：" + ex.Message;
            }
        }

        /// <summary>
        /// 评分权重设置的存储顺序（逗号分隔，共 23 项）：
        /// 7 项权重 work,quiz,idle,attitude,signin,typer,game；
        /// 16 个勾选 work,group,discuss,form,survey,web,peer,autonomic,solve,learn,quiz,idle,attitude,signin,typing,game2
        /// </summary>
        private const int ScoreSettingCount = 23;

        /// <summary>
        /// 进入页面时套用该教师上次保存的权重与勾选；未保存过则保持页面默认值
        /// </summary>
        private void ApplySavedSettings()
        {
            try
            {
                LearnSite.BLL.Teacher tbll = new LearnSite.BLL.Teacher();
                string saved = tbll.GetScoreWeight(tcook.Hid);
                if (string.IsNullOrEmpty(saved)) { return; }
                string[] p = saved.Split(',');
                if (p.Length < ScoreSettingCount) { return; }

                SetDDL(DDLwork, p[0]);
                SetDDL(DDLquiz, p[1]);
                SetDDL(DDLidle, p[2]);
                SetDDL(DDLattitude, p[3]);
                SetDDL(DDLsignin, p[4]);
                SetDDL(DDLtyper, p[5]);
                SetDDL(DDLgame, p[6]);

                ChkWork.Checked = p[7] == "1";
                ChkGroup.Checked = p[8] == "1";
                ChkDiscuss.Checked = p[9] == "1";
                ChkForm.Checked = p[10] == "1";
                ChkSurvey.Checked = p[11] == "1";
                ChkWeb.Checked = p[12] == "1";
                ChkPeer.Checked = p[13] == "1";
                ChkAutonomic.Checked = p[14] == "1";
                ChkSolve.Checked = p[15] == "1";
                ChkLearn.Checked = p[16] == "1";
                ChkQuiz.Checked = p[17] == "1";
                ChkIdle.Checked = p[18] == "1";
                ChkAttitude.Checked = p[19] == "1";
                ChkSignin.Checked = p[20] == "1";
                ChkTyping.Checked = p[21] == "1";
                ChkGame2.Checked = p[22] == "1";
            }
            catch (Exception ex)
            {
                Labelmsg.Text = "读取权重设置失败：" + ex.Message;
            }
        }

        /// <summary>
        /// 保存当前权重与勾选到该教师（改动即存，跨设备生效）
        /// </summary>
        private void SaveScoreSettings()
        {
            try
            {
                LearnSite.BLL.Teacher tbll = new LearnSite.BLL.Teacher();
                tbll.SetScoreWeight(tcook.Hid, BuildSettingsString());
            }
            catch (Exception ex)
            {
                Labelmsg.Text = "权重设置保存失败：" + ex.Message;
            }
        }

        private string BuildSettingsString()
        {
            string[] v = new string[] {
                DDLwork.SelectedValue, DDLquiz.SelectedValue, DDLidle.SelectedValue,
                DDLattitude.SelectedValue, DDLsignin.SelectedValue, DDLtyper.SelectedValue, DDLgame.SelectedValue,
                Flag(ChkWork), Flag(ChkGroup), Flag(ChkDiscuss), Flag(ChkForm), Flag(ChkSurvey),
                Flag(ChkWeb), Flag(ChkPeer), Flag(ChkAutonomic), Flag(ChkSolve), Flag(ChkLearn),
                Flag(ChkQuiz), Flag(ChkIdle), Flag(ChkAttitude), Flag(ChkSignin), Flag(ChkTyping), Flag(ChkGame2)
            };
            return string.Join(",", v);
        }

        private static string Flag(CheckBox chk)
        {
            return chk.Checked ? "1" : "0";
        }

        private static void SetDDL(DropDownList ddl, string value)
        {
            if (string.IsNullOrEmpty(value)) { return; }
            ListItem item = ddl.Items.FindByValue(value);
            if (item != null) { ddl.SelectedValue = value; }
        }

    /// <summary>
    /// 更新权重总和显示标签
    /// </summary>
    private void UpdateWeightSumLabel()
    {
        int perscore = int.Parse(DDLwork.SelectedValue);
        int persquiz = int.Parse(DDLquiz.SelectedValue);
        int perstscore = int.Parse(DDLtyper.SelectedValue);
        int perattitude = int.Parse(DDLattitude.SelectedValue);
        int perssignin = int.Parse(DDLsignin.SelectedValue);
        int persidle = int.Parse(DDLidle.SelectedValue);
        int persgame = int.Parse(DDLgame.SelectedValue);

        int workGroupCount = 0;
        if (ChkWork.Checked) workGroupCount++;
        if (ChkGroup.Checked) workGroupCount++;
        if (ChkDiscuss.Checked) workGroupCount++;
        if (ChkForm.Checked) workGroupCount++;
        if (ChkSurvey.Checked) workGroupCount++;
        if (ChkWeb.Checked) workGroupCount++;
        if (ChkPeer.Checked) workGroupCount++;
        if (ChkAutonomic.Checked) workGroupCount++;
        if (ChkSolve.Checked) workGroupCount++;
        if (ChkLearn.Checked) workGroupCount++;

        int totalWeight = perscore + persquiz + perstscore + perattitude + perssignin + persidle + persgame;

        if (totalWeight == 100)
        {
            LabelWeightSum.Text = "(当前总和: " + totalWeight + "%)";
            LabelWeightSum.ForeColor = System.Drawing.Color.Green;
        }
        else
        {
            LabelWeightSum.Text = "(当前总和: " + totalWeight + "%) ⚠ 必须为100%";
            LabelWeightSum.ForeColor = System.Drawing.Color.Red;
        }
    }

    protected void BtnScoresNo_Click(object sender, EventArgs e)
    {
        LearnSite.BLL.Works works = new LearnSite.BLL.Works();
        works.WorkNoScoreSetP(tcook.Hid);
        Labelmsg.Text = "所教班级未评作品已经被评为C即6分！";
        System.Threading.Thread.Sleep(500);
        showstudents();
    }

    protected void BtnScore_Click(object sender, EventArgs e)
    {
        CalculateScores(isFinalEvaluation: false);
    }

    protected void Btnape_Click(object sender, EventArgs e)
    {
        CalculateScores(isFinalEvaluation: true);
    }

    private void CalculateScores(bool isFinalEvaluation)
    {
        int perscore = int.Parse(DDLwork.SelectedValue);
        int persquiz = int.Parse(DDLquiz.SelectedValue);
        int perstscore = int.Parse(DDLtyper.SelectedValue);
        int perattitude = int.Parse(DDLattitude.SelectedValue);
        int perssignin = int.Parse(DDLsignin.SelectedValue);
        int persidle = int.Parse(DDLidle.SelectedValue);
        int persgame = int.Parse(DDLgame.SelectedValue);

        int totalWeight = perscore + persquiz + perstscore + perattitude + perssignin + persidle + persgame;

        if (totalWeight != 100)
        {
            Labelmsg.Text = "<span style='color: red;'>错误：权重总和必须为100%，当前总和为" + totalWeight + "%！请调整各项权重设置。</span>";
            return;
        }

        DateTime nowtime1 = DateTime.Now;
        try
        {
            LearnSite.BLL.Students stu = new LearnSite.BLL.Students();
            stu.CalculateAllScores(
                tcook.Hid,
                perscore, persquiz, perstscore, perattitude, perssignin, persidle, persgame,
                ChkWork.Checked, ChkGroup.Checked, ChkDiscuss.Checked, ChkForm.Checked, ChkSurvey.Checked,
                ChkWeb.Checked, ChkPeer.Checked, ChkAutonomic.Checked, ChkLearn.Checked,
                ChkQuiz.Checked, ChkIdle.Checked, ChkAttitude.Checked, ChkSignin.Checked,
                ChkTyping.Checked, ChkGame2.Checked);

            DateTime nowtime2 = DateTime.Now;
            string message = isFinalEvaluation
                ? "自动评价用时：" + LearnSite.Common.Computer.DatagoneMilliseconds(nowtime1, nowtime2) + "毫秒，本学期成绩自动存档成功！"
                : "统计用时：" + LearnSite.Common.Computer.DatagoneMilliseconds(nowtime1, nowtime2) + "毫秒 (权重总和:" + totalWeight + "%)";

            Labelmsg.Text = message;
            System.Threading.Thread.Sleep(isFinalEvaluation ? 1000 : 200);

            if (isFinalEvaluation)
            {
                LearnSite.BLL.TermTotal mbll = new LearnSite.BLL.TermTotal();
                mbll.TermScore();
            }
        }
        catch (Exception ex)
        {
            Labelmsg.Text = "<span style='color: red;'>评分计算失败：" + ex.Message + "</span>";
        }

        showstudents();
    }

    protected void BtnExcel_Click(object sender, EventArgs e)
    {
        ExportToExcel();
    }

    protected void Btntermview_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/teacher/termview.aspx", false);
    }

    /// <summary>学期汇总（teacher/gaugeterm.aspx），带上当前年级、班级</summary>
    protected void BtnGaugeTerm_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/teacher/gaugeterm.aspx?grade=" + DDLgrade.SelectedValue
            + "&class=" + DDLclass.SelectedValue, false);
    }

    private void showstudents()
    {
        int Sgrade = Int32.Parse(DDLgrade.SelectedValue.ToString());
        int Sclass = Int32.Parse(DDLclass.SelectedValue.ToString());
        LearnSite.BLL.Students stus = new LearnSite.BLL.Students();
        DataSet ds = stus.GetListTerm(Sgrade, Sclass);
        
        if (ds != null && ds.Tables.Count > 0)
        {
            DataTable dt = ds.Tables[0];
            AddCumulativeScoreColumn(dt);
            AddTypingSkillColumn(dt);
            // 记录本班本学期最多签到天数，供「总分」悬停说明使用（与后端计算口径一致）
            _maxSignin = 1;
            foreach (DataRow row in dt.Rows)
            {
                int cnt = GetIntValue(row["Ssignin"]);
                if (cnt > _maxSignin)
                {
                    _maxSignin = cnt;
                }
            }
            GVStudents.DataSource = dt;
        }
        else
        {
            GVStudents.DataSource = ds;
        }
        
        GVStudents.DataBind();
        Btnape.ToolTip = "开始自动评价汇总，并保存当前学期成绩表";
    }

    private void AddCumulativeScoreColumn(DataTable dt)
        {
            if (!dt.Columns.Contains("Ssumscore"))
            {
                dt.Columns.Add("Ssumscore", typeof(int));
            }

            foreach (DataRow row in dt.Rows)
            {
                int total = 0;
                
                total += GetIntValue(row["Sscore"]);
                total += GetIntValue(row["Spscore"]);
                total += GetIntValue(row["Sgscore"]);
                total += GetIntValue(row["Svscore"]);
                total += GetIntValue(row["Stxtform"]);
                total += GetIntValue(row["Squiz"]);
                total += GetIntValue(row["Slearnscore"]);
                total += GetIntValue(row["Speerevalscore"]);
                total += GetIntValue(row["Swscore"]);
                total += GetIntValue(row["Sautonomic"]);
                total += GetIntValue(row["Sidle"]);
                total += GetIntValue(row["Sgame"]);
                total += GetIntValue(row["Sdetect"]);
                
                row["Ssumscore"] = total;
            }
        }

    private void AddTypingSkillColumn(DataTable dt)
        {
            if (!dt.Columns.Contains("Stypingskill"))
            {
                dt.Columns.Add("Stypingskill", typeof(int));
            }

            foreach (DataRow row in dt.Rows)
            {
                int total = 0;
                total += GetIntValue(row["Stscore"]);
                total += GetIntValue(row["Sfscore"]);
                total += GetIntValue(row["Schinese"]);
                row["Stypingskill"] = total;
            }
        }

    private int GetIntValue(object obj)
    {
        int result = 0;
        if (obj != null && obj != DBNull.Value)
        {
            int.TryParse(obj.ToString(), out result);
        }
        return result;
    }

    private static readonly string[] ExportColumns = new string[]
    {
        "Snum",
        "Sgradeclass",
        "Sname",
        "Sscore",
        "Spscore",
        "Sgscore",
        "Svscore",
        "Squiz",
        "Sdetect",
        "Stxtform",
        "Slearnscore",
        "Speerevalscore",
        "Swebstudy",
        "Sautonomic",
        "Sidle",
        "Stscore",
        "Sfscore",
        "Schinese",
        "Sgame",
        "Sattitude",
        "Ssignin",
        "Ssumscore",
        "Sallscore",
        "Sape",
    };

    private void ExportToExcel()
    {
        try
        {
            int Sgrade = Int32.Parse(DDLgrade.SelectedValue.ToString());
            int Sclass = Int32.Parse(DDLclass.SelectedValue.ToString());

            LearnSite.BLL.Students stus = new LearnSite.BLL.Students();
            DataSet ds = stus.GetListTerm(Sgrade, Sclass);
            DataTable dt = ds.Tables[0];
            AddCumulativeScoreColumn(dt);
            AddTypingSkillColumn(dt);

            Response.Buffer = true;
            Response.Clear();
            Response.ClearContent();
            Response.ClearHeaders();
            Response.Charset = "GB2312";
            Response.ContentEncoding = System.Text.Encoding.GetEncoding("GB2312");
            Response.AppendHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("学生评价_" + Sgrade + "年" + Sclass + "班.xls"));
            Response.ContentType = "application/vnd.ms-excel";

            string[] headerNames = new string[]
            {
                "学号", "班级", "姓名", "作品", "讨论", "小组", "H5", "测验", "检测",
                "表单", "阅读", "互评", "网页", "自主", "解答", "中文", "英文",
                "拼音", "游戏", "表现", "签到", "学分", "总分", "评定",
            };

            Response.Write("<meta http-equiv=\"Content-Type\" content=\"text/html; charset=GB2312\">");
            Response.Write("<table border='1'><tr><td><b>编号</b></td>");
            for (int i = 0; i < ExportColumns.Length; i++)
            {
                Response.Write("<td><b>" + headerNames[i] + "</b></td>");
            }
            Response.Write("</tr>");
            int rowNum = 1;
            foreach (DataRow row in dt.Rows)
            {
                Response.Write("<tr><td>" + rowNum.ToString() + "</td>");
                for (int i = 0; i < ExportColumns.Length; i++)
                {
                    Response.Write("<td>" + row[ExportColumns[i]] + "</td>");
                }
                Response.Write("</tr>");
                rowNum++;
            }
            Response.Write("</table>");
            Response.End();
        }
        catch (Exception ex)
        {
            Labelmsg.Text = "导出失败：" + ex.Message;
        }
    }

    protected void GVStudents_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowIndex > -1)
        {
            e.Row.Cells[0].Text = Convert.ToString(e.Row.RowIndex + 1);
        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            // 学分、总分单元格悬停显示计算过程
            DataRowView drv = e.Row.DataItem as DataRowView;
            if (drv != null)
            {
                SetCellTip(e.Row, "Ssumscore", BuildCreditTip(drv.Row));
                SetCellTip(e.Row, "Sallscore", BuildTotalTip(drv.Row));
            }
            //当鼠标放上去的时候 先保存当前行的背景颜色 并给附一颜色
            e.Row.Attributes.Add("onmouseover", "currentcolor=this.style.backgroundColor;this.style.backgroundColor='#E1E8E1',this.style.fontWeight='';");
            //当鼠标离开的时候 将背景颜色还原的以前的颜色
            e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor=currentcolor,this.style.fontWeight='';");
            //单击行改变行背景颜色
            e.Row.Attributes.Add("onclick", "this.style.backgroundColor='#D8E0D8'; this.style.color='buttontext';this.style.cursor='default';");
        }
    }

    /// <summary>
    /// 给指定数据列（可见列）的单元格加悬停提示
    /// </summary>
    private void SetCellTip(GridViewRow row, string dataField, string tip)
    {
        int index = GetColumnIndex(dataField);
        if (index < 0 || index >= row.Cells.Count)
        {
            return;
        }
        row.Cells[index].ToolTip = tip;
        row.Cells[index].Attributes["style"] = "cursor:help";
    }

    /// <summary>
    /// 按 BoundField.DataField 找该列在 Row.Cells 里的下标。
    /// 注意：Visible=false 的列不渲染，但仍占用 Cells 下标，所以这里不能跳过隐藏列。
    /// </summary>
    private int GetColumnIndex(string dataField)
    {
        int index = 0;
        foreach (DataControlField field in GVStudents.Columns)
        {
            BoundField bf = field as BoundField;
            if (bf != null && bf.DataField == dataField)
            {
                return index;
            }
            index++;
        }
        return -1;
    }

    /// <summary>学分计算说明：各分项直接相加（不含表现、签到）</summary>
    private string BuildCreditTip(DataRow row)
    {
        string[] names = { "作品", "讨论", "小组", "H5", "表单", "测验", "阅读", "互评", "网页", "自主", "解答", "游戏", "检测" };
        string[] fields = { "Sscore", "Spscore", "Sgscore", "Svscore", "Stxtform", "Squiz", "Slearnscore", "Speerevalscore", "Swscore", "Sautonomic", "Sidle", "Sgame", "Sdetect" };
        string parts = "";
        int total = 0;
        for (int i = 0; i < fields.Length; i++)
        {
            if (!row.Table.Columns.Contains(fields[i]))
            {
                continue;
            }
            int v = GetIntValue(row[fields[i]]);
            total += v;
            if (v != 0)
            {
                parts = parts.Length == 0 ? names[i] + " " + v : parts + " + " + names[i] + " " + v;
            }
        }
        if (parts.Length == 0)
        {
            parts = "0";
        }
        return "学分 = " + parts + " = " + total + "\r\n（学分不含表现、签到）";
    }

    /// <summary>总分计算说明：按当前权重与勾选逐项列出贡献，最后给出取整结果</summary>
    private string BuildTotalTip(DataRow row)
    {
        int perscore = Int32.Parse(DDLwork.SelectedValue);
        int persquiz = Int32.Parse(DDLquiz.SelectedValue);
        int persidle = Int32.Parse(DDLidle.SelectedValue);
        int perattitude = Int32.Parse(DDLattitude.SelectedValue);
        int perssignin = Int32.Parse(DDLsignin.SelectedValue);
        int perstscore = Int32.Parse(DDLtyper.SelectedValue);
        int persgame = Int32.Parse(DDLgame.SelectedValue);

        string tip = "总分计算（当前权重：作品" + perscore + "% 测验" + persquiz + "% 检测" + persidle
            + "% 表现" + perattitude + "% 签到" + perssignin + "% 打字" + perstscore + "% 游戏" + persgame + "%）";

        // 作品类小计：只算已勾选项，超过 100 按 100（与后端计算口径一致）
        string[] wnames = { "作品", "小组", "讨论", "表单", "H5", "网页", "互评", "自主", "阅读" };
        string[] wfields = { "Sscore", "Sgscore", "Spscore", "Stxtform", "Svscore", "Swebstudy", "Speerevalscore", "Sautonomic", "Slearnscore" };
        bool[] wchecked = { ChkWork.Checked, ChkGroup.Checked, ChkDiscuss.Checked, ChkForm.Checked, ChkSurvey.Checked, ChkWeb.Checked, ChkPeer.Checked, ChkAutonomic.Checked, ChkLearn.Checked };

        int workSum = 0;
        string wdesc = "";
        for (int i = 0; i < wfields.Length; i++)
        {
            if (!wchecked[i] || !row.Table.Columns.Contains(wfields[i]))
            {
                continue;
            }
            int v = GetIntValue(row[wfields[i]]);
            workSum += v;
            if (v != 0)
            {
                wdesc = wdesc.Length == 0 ? wnames[i] + " " + v : wdesc + " + " + wnames[i] + " " + v;
            }
        }
        if (wdesc.Length == 0)
        {
            wdesc = "0";
        }
        int workCapped = Math.Min(workSum, 100);
        decimal sum = workCapped * perscore / 100m;
        tip += "\r\n作品类：" + wdesc + " = " + workSum + (workSum > 100 ? "（按100计）" : "") + " × " + perscore + "% = " + sum.ToString("0.00");

        int quiz = Math.Min(GetIntValue(row["Squiz"]), 100);
        decimal quizPart = quiz * persquiz / 100m;
        sum += quizPart;
        if (persquiz > 0)
        {
            tip += "\r\n测验：" + quiz + " × " + persquiz + "% = " + quizPart.ToString("0.00");
        }

        int detect = Math.Min(GetIntValue(row["Sdetect"]), 100);
        decimal detectPart = detect * persidle / 100m;
        sum += detectPart;
        if (persidle > 0)
        {
            tip += "\r\n检测：" + detect + " × " + persidle + "% = " + detectPart.ToString("0.00");
        }

        int att = Math.Min(GetIntValue(row["Sattitude"]), 100);
        decimal attPart = att * perattitude / 100m;
        sum += attPart;
        if (perattitude > 0)
        {
            tip += "\r\n表现：" + att + " × " + perattitude + "% = " + attPart.ToString("0.00");
        }

        int days = GetIntValue(row["Ssignin"]);
        decimal rate = days * 100m / _maxSignin;
        decimal signPart = rate * perssignin / 100m;
        sum += signPart;
        if (perssignin > 0)
        {
            tip += "\r\n签到：" + days + "/" + _maxSignin + "天(" + rate.ToString("0.0") + "%) × " + perssignin + "% = " + signPart.ToString("0.00");
        }

        int typing = Math.Min(GetIntValue(row["Stscore"]) + GetIntValue(row["Sfscore"]) + GetIntValue(row["Schinese"]), 100);
        decimal typPart = typing * perstscore / 100m;
        sum += typPart;
        if (perstscore > 0)
        {
            tip += "\r\n打字：" + typing + " × " + perstscore + "% = " + typPart.ToString("0.00");
        }

        int game = Math.Min(GetIntValue(row["Sgame"]), 100);
        decimal gamePart = game * persgame / 100m;
        sum += gamePart;
        if (persgame > 0)
        {
            tip += "\r\n游戏：" + game + " × " + persgame + "% = " + gamePart.ToString("0.00");
        }

        tip += "\r\n合计 " + sum.ToString("0.00") + " → 取整 " + ((int)sum);
        return tip;
    }

    private void Grade()
    {
        LearnSite.BLL.Room room = new LearnSite.BLL.Room();
        DDLgrade.DataSource = room.GetGrade(tcook.Hid);
        DDLgrade.DataTextField = "Rgrade";
        DDLgrade.DataValueField = "Rgrade";
        DDLgrade.DataBind();
    }

    private void Getclass()
    {
        LearnSite.BLL.Room room = new LearnSite.BLL.Room();
        DDLclass.DataSource = room.GetLimitClass(Int32.Parse(DDLgrade.SelectedValue));
        DDLclass.DataTextField = "Rclass";
        DDLclass.DataValueField = "Rclass";
        DDLclass.DataBind();
    }

    protected void Btnback_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/teacher/teachermanage.aspx", false);
    }

    protected void DDLgrade_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(DDLgrade.SelectedValue))
        {
            LearnSite.BLL.Room room = new LearnSite.BLL.Room();
            DDLclass.DataSource = room.GetLimitClass(Int32.Parse(DDLgrade.SelectedValue));
            DDLclass.DataTextField = "Rclass";
            DDLclass.DataValueField = "Rclass";
            DDLclass.DataBind();
            showstudents();
        }
    }

    protected void DDLclass_SelectedIndexChanged(object sender, EventArgs e)
    {
        showstudents();
        Labelmsg.Text = "";
    }

    protected void DDLwork_SelectedIndexChanged(object sender, EventArgs e)
    {
        UpdateWeightSumLabel();
        SaveScoreSettings();
    }

    protected void DDLquiz_SelectedIndexChanged(object sender, EventArgs e)
    {
        UpdateWeightSumLabel();
        SaveScoreSettings();
    }

    protected void DDLidle_SelectedIndexChanged(object sender, EventArgs e)
    {
        UpdateWeightSumLabel();
        SaveScoreSettings();
    }

    protected void DDLtyper_SelectedIndexChanged(object sender, EventArgs e)
    {
        UpdateWeightSumLabel();
        SaveScoreSettings();
    }

    protected void DDLattitude_SelectedIndexChanged(object sender, EventArgs e)
    {
        UpdateWeightSumLabel();
        SaveScoreSettings();
    }

    protected void DDLsignin_SelectedIndexChanged(object sender, EventArgs e)
    {
        UpdateWeightSumLabel();
        SaveScoreSettings();
    }

    protected void DDLgame_SelectedIndexChanged(object sender, EventArgs e)
    {
        UpdateWeightSumLabel();
        SaveScoreSettings();
    }

    protected void Chk_CheckedChanged(object sender, EventArgs e)
    {
        UpdateWeightSumLabel();
        SaveScoreSettings();
    }
}