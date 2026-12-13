using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Newtonsoft.Json;
using NPOI.SS.UserModel;

public partial class Teacher_signinmanage : System.Web.UI.Page
{
    LearnSite.Model.TeaCook tcook = new LearnSite.Model.TeaCook();
    protected List<ScoreOption> AddOptions = new List<ScoreOption>();
    protected List<ScoreOption> SubOptions = new List<ScoreOption>();

    protected void Page_Load(object sender, EventArgs e)
        {
            LearnSite.Common.CookieHelp.JudgeTeacherCookies();
            if (Request.Cookies[LearnSite.Common.CookieHelp.teaCookieNname] != null)
            {
                string Hid = tcook.Hid.ToString();
                if (!IsPostBack)
                {
                    Master.Page.Title = LearnSite.Common.CookieHelp.SetMainPageTitle() + "签到评价";
                    GradeClass();
                    showhouse();
                    ShowSigin();
                    ShowNoSigin();
                    HowManyWork();
                    ShowAttitudeApply();
                    LoadScoreOptions();
                    BindScoreOptions();
                    lblLastScore.Text = LearnSite.Common.XmlHelp.GetUnSignScore().ToString();
                    txtAttitudeDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
                }
                else
                {
                    showhouse();
                    ShowSigin();
                    ShowNoSigin();
                    HowManyWork();
                    ShowAttitudeApply();
                    LoadScoreOptions();
                    BindScoreOptions();
                }
            }
        }

    private void LoadScoreOptions()
    {
        string optionsJson = new LearnSite.BLL.GaugeScoreOption().GetJson();
        if (string.IsNullOrEmpty(optionsJson) || optionsJson == "0")
        {
            InitDefaultOptions();
        }
        else
        {
            try
            {
                var options = JsonConvert.DeserializeObject<ScoreOptions>(optionsJson);
                AddOptions = options.add ?? new List<ScoreOption>();
                SubOptions = options.sub ?? new List<ScoreOption>();
            }
            catch
            {
                InitDefaultOptions();
            }
        }
    }

    private void InitDefaultOptions()
    {
        AddOptions = new List<ScoreOption>
        {
            new ScoreOption { name = "保持卫生", score = 5, icon = "✨" },
            new ScoreOption { name = "纪律良好", score = 5, icon = "⭐" },
            new ScoreOption { name = "积极表现", score = 5, icon = "🌟" },
            new ScoreOption { name = "主动提问", score = 5, icon = "❓" },
            new ScoreOption { name = "作业优秀", score = 5, icon = "🏆" },
            new ScoreOption { name = "帮助同学", score = 5, icon = "🤝" }
        };

        SubOptions = new List<ScoreOption>
        {
            new ScoreOption { name = "凳子未放", score = 5, icon = "🪑" },
            new ScoreOption { name = "乱扔垃圾", score = 5, icon = "🗑️" },
            new ScoreOption { name = "乱动电脑", score = 5, icon = "💻" },
            new ScoreOption { name = "迟到早退", score = 5, icon = "⏳" },
            new ScoreOption { name = "上课说话", score = 5, icon = "🔊" },
            new ScoreOption { name = "扰乱课堂", score = 5, icon = "😠" }
        };

        SaveScoreOptions();
    }

    private void SaveScoreOptions()
    {
        // 快捷评语已入库（GaugeScoreOption 结构表）：整表替换
        List<LearnSite.Model.GaugeScoreOption> rows = new List<LearnSite.Model.GaugeScoreOption>();
        foreach (ScoreOption o in AddOptions)
        {
            rows.Add(new LearnSite.Model.GaugeScoreOption
            {
                Okind = "add",
                Oname = o.name,
                Oscore = o.score,
                Oicon = o.icon
            });
        }
        foreach (ScoreOption o in SubOptions)
        {
            rows.Add(new LearnSite.Model.GaugeScoreOption
            {
                Okind = "sub",
                Oname = o.name,
                Oscore = o.score,
                Oicon = o.icon
            });
        }
        new LearnSite.BLL.GaugeScoreOption().SaveAll(rows);
    }

    private void BindScoreOptions()
    {
        rptAddOptions.DataSource = AddOptions;
        rptAddOptions.DataBind();
        rptSubOptions.DataSource = SubOptions;
        rptSubOptions.DataBind();
    }

    private void GradeClass()
        {
            LearnSite.BLL.Room rm = new LearnSite.BLL.Room();
            DataTable dtGrade = rm.GetGrade(tcook.Hid);
            DDLgrade.DataSource = dtGrade;
            DDLgrade.DataTextField = "Rgrade";
            DDLgrade.DataValueField = "Rgrade";
            DDLgrade.DataBind();

            if (DDLgrade.Items.Count > 0)
            {
                int Rgrade = Int32.Parse(DDLgrade.SelectedValue);
                DataTable dtClass = rm.GetLimitClass(Rgrade);
                DDLclass.DataSource = dtClass;
                DDLclass.DataTextField = "Rclass";
                DDLclass.DataValueField = "Rclass";
                DDLclass.DataBind();

                DataTable currentClass = rm.GetCurrentTeachingClass(tcook.Hid);
                if (currentClass != null && currentClass.Rows.Count > 0)
                {
                    int currentGrade = Convert.ToInt32(currentClass.Rows[0]["Rgrade"]);
                    int currentClassNum = Convert.ToInt32(currentClass.Rows[0]["Rclass"]);
                    if (DDLgrade.Items.FindByValue(currentGrade.ToString()) != null)
                    {
                        DDLgrade.SelectedValue = currentGrade.ToString();
                        DataTable dtClassUpdated = rm.GetLimitClass(currentGrade);
                        DDLclass.DataSource = dtClassUpdated;
                        DDLclass.DataTextField = "Rclass";
                        DDLclass.DataValueField = "Rclass";
                        DDLclass.DataBind();
                        if (DDLclass.Items.FindByValue(currentClassNum.ToString()) != null)
                        {
                            DDLclass.SelectedValue = currentClassNum.ToString();
                        }
                    }
                }
            }
        }

    private void showhouse()
    {
        string pcroom = tcook.Hroom;
        if (!LearnSite.Common.XmlHelp.GetHouseMode())
        {
            LearnSite.BLL.Computers cbll = new LearnSite.BLL.Computers();
            DDLhouse.DataSource = cbll.CmpRoom();
            DDLhouse.DataTextField = "Pm";
            DDLhouse.DataValueField = "Pm";
            DDLhouse.DataBind();
        }
        else
        {
            LearnSite.BLL.House hbll = new LearnSite.BLL.House();
            DDLhouse.DataSource = hbll.GetListHouse();
            DDLhouse.DataTextField = "Hname";
            DDLhouse.DataValueField = "Hid";
            DDLhouse.DataBind();
        }
        if (DDLhouse.Items.FindByValue(pcroom) != null)
        {
            DDLhouse.SelectedValue = pcroom;
        }
    }

    protected void DDLgrade_SelectedIndexChanged(object sender, EventArgs e)
    {
        LearnSite.BLL.Room rm = new LearnSite.BLL.Room();
        int Rgrade = Int32.Parse(DDLgrade.SelectedValue);
        DataTable dtClass = rm.GetLimitClass(Rgrade);
        DDLclass.DataSource = dtClass;
        DDLclass.DataTextField = "Rclass";
        DDLclass.DataValueField = "Rclass";
        DDLclass.DataBind();
        ShowSigin();
        ShowNoSigin();
        HowManyWork();
        ShowAttitudeApply();
    }

    protected void DDLclass_SelectedIndexChanged(object sender, EventArgs e)
    {
        ShowSigin();
        ShowNoSigin();
        HowManyWork();
        ShowAttitudeApply();
    }

    protected void DDLhouse_SelectedIndexChanged(object sender, EventArgs e)
    {
        ShowSigin();
        ShowNoSigin();
        HowManyWork();
        ShowAttitudeApply();
    }

    protected void RBsort_SelectedIndexChanged(object sender, EventArgs e)
    {
        ShowSigin();
    }

    private void ShowSigin()
    {
        if (DDLgrade.Items.Count > 0 && DDLclass.Items.Count > 0)
        {
            int Rgrade = Int32.Parse(DDLgrade.SelectedValue);
            int Rclass = Int32.Parse(DDLclass.SelectedValue);
            DateTime dt = DateTime.Now;
            int Qyear = dt.Year;
            int Qmonth = dt.Month;
            int Qday = dt.Day;
            string SignSort = RBsort.SelectedValue;
            LabelToday.Text = "服务器日期校准：" + Qyear.ToString() + "年" + Qmonth.ToString() + "月" + Qday.ToString() + "日";
            LearnSite.BLL.Signin sg = new LearnSite.BLL.Signin();
            string pcroom = DDLhouse.SelectedValue;

            if (SignSort.Equals("3"))
            {
                LearnSite.Model.SeatCollect sctm = sg.StartSignTable(Rgrade, Rclass, Qyear, Qmonth, Qday, pcroom);
                DLonline.DataSource = sctm.Dt;
                DLonline.DataBind();
                DLonline.RepeatColumns = sctm.Column;
                Labelsigin.Text = sctm.Online.ToString();
            }
            else
            {
                DLonline.DataSource = sg.StartSignClass(Rgrade, Rclass, Qyear, Qmonth, Qday, SignSort);
                DLonline.DataBind();
                DLonline.RepeatColumns = 8;
                Labelsigin.Text = DLonline.Items.Count.ToString();
            }
            lblNoData.Visible = (((DataTable)DLonline.DataSource).Rows.Count == 0);
        }
    }

    /// <summary>
    /// 学生表现申请：列出本班今天待确认的申请
    /// </summary>
    private void ShowAttitudeApply()
    {
        if (DDLgrade.Items.Count == 0 || DDLclass.Items.Count == 0)
        {
            return;
        }
        int Rgrade = Int32.Parse(DDLgrade.SelectedValue);
        int Rclass = Int32.Parse(DDLclass.SelectedValue);
        DataTable dt = new LearnSite.BLL.AttitudeApply().GetTodayPending(Rgrade, Rclass);
        rptAttitudeApply.DataSource = dt;
        rptAttitudeApply.DataBind();
        lblApplyCount.Text = dt.Rows.Count > 0 ? "（待确认 " + dt.Rows.Count + " 条）" : "";
        lblApplyEmpty.Visible = dt.Rows.Count == 0;
    }

    /// <summary>
    /// 同意加分 / 忽略
    /// </summary>
    protected void rptAttitudeApply_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        int aaid;
        if (!int.TryParse(Convert.ToString(e.CommandArgument), out aaid))
        {
            return;
        }

        LearnSite.BLL.AttitudeApply abll = new LearnSite.BLL.AttitudeApply();
        LearnSite.Model.AttitudeApply model = abll.GetModel(aaid);
        if (model == null)
        {
            lblApplyMsg.Text = "申请不存在。";
            ShowAttitudeApply();
            return;
        }
        if (model.Aastatus != 0)
        {
            lblApplyMsg.Text = "该申请已处理。";
            ShowAttitudeApply();
            return;
        }

        if (e.CommandName == "approve")
        {
            string applyName = Server.UrlDecode(model.Aasname ?? "");
            List<int> qids = new List<int>();
            qids.Add(model.Aaqid);
            int rows = new LearnSite.BLL.Signin().AddAttitudeScoreList(qids, model.Aascore, "+" + model.Aatitle, model.Aacid, "申请表现");
            if (rows > 0)
            {
                abll.Handle(aaid, 1, tcook.Hid, tcook.Hname);
                lblApplyMsg.Text = "已为 " + applyName + " 加 " + model.Aascore + " 分（" + model.Aatitle + "）";
                ShowSigin();
            }
            else
            {
                lblApplyMsg.Text = "对应的签到记录不存在，未能加分。";
            }
        }
        else if (e.CommandName == "ignore")
        {
            string applyName = Server.UrlDecode(model.Aasname ?? "");
            abll.Handle(aaid, 2, tcook.Hid, tcook.Hname);
            lblApplyMsg.Text = "已忽略 " + applyName + " 的申请。";
        }

        ShowAttitudeApply();
    }

    private void ShowNoSigin()
    {
        if (DDLgrade.Items.Count > 0 && DDLclass.Items.Count > 0)
        {
            int Rgrade = Int32.Parse(DDLgrade.SelectedValue);
            int Rclass = Int32.Parse(DDLclass.SelectedValue);
            DateTime dt = DateTime.Now;
            int Qyear = dt.Year;
            int Qmonth = dt.Month;
            int Qday = dt.Day;
            LearnSite.BLL.Students sbll = new LearnSite.BLL.Students();
            int Syear = sbll.GetYear(Rgrade, Rclass);
            LearnSite.BLL.Signin sg = new LearnSite.BLL.Signin();
            DLnotline.DataSource = sg.StartNoSignClass(Rgrade, Rclass, Syear, Qyear, Qmonth, Qday);
            DLnotline.DataBind();
            Labelsigno.Text = DLnotline.Items.Count.ToString();
        }
    }

    private void HowManyWork()
    {
        if (DDLgrade.Items.Count > 0 && DDLclass.Items.Count > 0)
        {
            int Rgrade = Int32.Parse(DDLgrade.SelectedValue);
            int Rclass = Int32.Parse(DDLclass.SelectedValue);
            LearnSite.BLL.Works wbll = new LearnSite.BLL.Works();
            int i = 0;
            foreach (DataListItem item in DLonline.Items)
            {
                Label lb = (Label)item.FindControl("Labelattitude");
                if (lb != null && lb.Text.Length > 0)
                {
                    int workcount = Convert.ToInt32(lb.Text);
                    if (workcount > 0)
                        i++;
                }
            }
            Labelcount.Text = "已经提交作品共" + i.ToString() + "位";
        }
    }

    protected void DLonline_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        Color cr = Color.Silver;
        Label hl = (Label)e.Item.FindControl("HyperSname");
        string qname = hl.Text.Trim();
        if (!string.IsNullOrEmpty(qname))
        {
            hl.ForeColor = Color.Blue;
        }
        else
        {
            hl.ForeColor = Color.Gray;
        }
    }

    protected void DLnotline_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        Label hl = (Label)e.Item.FindControl("lbQname");
        hl.ForeColor = Color.Red;
    }

    protected void Btnrefresh_Click(object sender, ImageClickEventArgs e)
    {
        ShowSigin();
        ShowNoSigin();
        HowManyWork();
        ShowAttitudeApply();
    }

    protected void CBSelectAll_CheckedChanged(object sender, EventArgs e)
    {
        foreach (DataListItem item in DLonline.Items)
        {
            CheckBox cb = (CheckBox)item.FindControl("CBSelect");
            if (cb != null)
            {
                cb.Checked = CBSelectAll.Checked;
            }
        }
    }

    private List<int> GetSelectedSigninIds()
    {
        List<int> selectedIds = new List<int>();
        string selectedIdsStr = hidSelectedIds.Value;
        if (!string.IsNullOrEmpty(selectedIdsStr))
        {
            string[] ids = selectedIdsStr.Split(',');
            foreach (string id in ids)
            {
                int qid;
                if (int.TryParse(id.Trim(), out qid))
                {
                    selectedIds.Add(qid);
                }
            }
        }
        return selectedIds;
    }

    protected void BtnApplyScore_Click(object sender, EventArgs e)
    {
        string reason = hidScoreReason.Value;
        int result;
        int score = int.TryParse(hidScoreValue.Value, out result) ? result : 0;

        if (string.IsNullOrEmpty(reason) || score == 0)
        {
            lblEvalMsg.Text = "请选择评分项！";
            return;
        }

        List<int> selectedIds = GetSelectedSigninIds();

        if (selectedIds.Count == 0)
        {
            lblEvalMsg.Text = "请先选择学生！";
            return;
        }

        string idsInClause = string.Join(",", selectedIds);
        string escapedReason = reason.Replace("'", "''");
        int count = 0;

        string sql = "";
        if (score > 0)
        {
            sql = "UPDATE Signin SET Qattitude = ISNULL(Qattitude, 0) + " + score.ToString() + ", Qnote = '+" + escapedReason + "' WHERE Qid IN (" + idsInClause + ")";
        }
        else
        {
            sql = "UPDATE Signin SET Qattitude = ISNULL(Qattitude, 0) - " + Math.Abs(score).ToString() + ", Qnote = '-" + escapedReason + "' WHERE Qid IN (" + idsInClause + ")";
        }

        try
        {
            using (System.Data.SqlClient.SqlConnection conn = new System.Data.SqlClient.SqlConnection(LearnSite.DBUtility.SqlHelper.connectionString))
            {
                conn.Open();
                System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql, conn);
                count = cmd.ExecuteNonQuery();
            }
        }
        catch (Exception ex)
        {
            lblEvalMsg.Text = "错误: " + ex.Message + " SQL: " + sql;
            return;
        }

        if (score > 0)
        {
            lblEvalMsg.Text = string.Format("成功为 {0} 位学生加了 {1} 分（{2}）", count, score, reason);
        }
        else
        {
            lblEvalMsg.Text = string.Format("成功为 {0} 位学生扣了 {1} 分（{2}）", count, Math.Abs(score), reason);
        }

        ShowSigin();
        lblUnSignMsg.Text = "";
    }

    protected void BtnCustomScore_Click(object sender, EventArgs e)
    {
        string reason = hidScoreReason.Value;
        int result;
        int score = int.TryParse(hidScoreValue.Value, out result) ? result : 0;

        if (string.IsNullOrEmpty(reason) || score == 0)
        {
            lblEvalMsg.Text = "请填写自定义理由和分值！";
            return;
        }

        List<int> selectedIds = GetSelectedSigninIds();

        if (selectedIds.Count == 0)
        {
            lblEvalMsg.Text = "请先选择学生！";
            return;
        }

        string idsInClause = string.Join(",", selectedIds);
        string escapedReason = reason.Replace("'", "''");
        int count = 0;

        string sql = "";
        if (score > 0)
        {
            sql = "UPDATE Signin SET Qattitude = ISNULL(Qattitude, 0) + " + score.ToString() + ", Qnote = '+" + escapedReason + "' WHERE Qid IN (" + idsInClause + ")";
        }
        else
        {
            sql = "UPDATE Signin SET Qattitude = ISNULL(Qattitude, 0) - " + Math.Abs(score).ToString() + ", Qnote = '-" + escapedReason + "' WHERE Qid IN (" + idsInClause + ")";
        }

        try
        {
            using (System.Data.SqlClient.SqlConnection conn = new System.Data.SqlClient.SqlConnection(LearnSite.DBUtility.SqlHelper.connectionString))
            {
                conn.Open();
                System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql, conn);
                count = cmd.ExecuteNonQuery();
            }
        }
        catch (Exception ex)
        {
            lblEvalMsg.Text = "错误: " + ex.Message;
            return;
        }

        if (score > 0)
        {
            lblEvalMsg.Text = string.Format("成功为 {0} 位学生加了 {1} 分（{2}）", count, score, reason);
        }
        else
        {
            lblEvalMsg.Text = string.Format("成功为 {0} 位学生扣了 {1} 分（{2}）", count, Math.Abs(score), reason);
        }

        ShowSigin();
        lblUnSignMsg.Text = "";
    }

    protected void BtnUnSignSub_Click(object sender, EventArgs e)
    {
        if (DDLgrade.Items.Count > 0 && DDLclass.Items.Count > 0)
        {
            int result;
            int score = int.TryParse(hidUnSignScore.Value, out result) ? result : 0;

            if (score <= 0)
            {
                score = LearnSite.Common.XmlHelp.GetUnSignScore();
            }
            else
            {
                LearnSite.Common.XmlHelp.SetUnSignScore(score.ToString());
            }

            int Sgrade = Int32.Parse(DDLgrade.SelectedValue);
            int Sclass = Int32.Parse(DDLclass.SelectedValue);
            LearnSite.BLL.Signin signinBll = new LearnSite.BLL.Signin();
            int count = signinBll.SubScoreToUnsignStudents(Sgrade, Sclass, score, "未签到扣分");
            lblUnSignMsg.Text = string.Format("成功为 {0} 位未签到学生扣了 {1} 分", count, score);
            lblEvalMsg.Text = "";
            lblLastScore.Text = score.ToString();
            ShowSigin();
            ShowNoSigin();
        }
    }

    protected void BtnReturn_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/teacher/teachermanage.aspx", false);
    }

    #region 名单导入本课表现分

    /// <summary>模板列：学号、姓名、表现分、自定义评语</summary>
    private static readonly string[] AttitudeTplColumns = new string[] { "学号", "姓名", "表现分", "自定义评语" };

    /// <summary>导出xls模板：本班全体学生名单（含未签到），表现分与评语留空；导入时未签到的自动跳过</summary>
    protected void BtnExportAttitudeTpl_Click(object sender, EventArgs e)
    {
        if (DDLgrade.Items.Count == 0 || DDLclass.Items.Count == 0)
        {
            lblImportMsg.Text = "请先选择年级和班级！";
            return;
        }
        int grade = Int32.Parse(DDLgrade.SelectedValue);
        int klass = Int32.Parse(DDLclass.SelectedValue);
        DateTime importDate = GetAttitudeImportDate();

        DataTable dt = new DataTable();
        for (int i = 0; i < AttitudeTplColumns.Length; i++)
        {
            dt.Columns.Add(AttitudeTplColumns[i], typeof(string));
        }

        DataTable stus = GetClassStudentsTable(grade, klass);
        if (stus.Rows.Count == 0)
        {
            lblImportMsg.Text = "该班没有学生名单，无法导出模板。";
            return;
        }
        for (int i = 0; i < stus.Rows.Count; i++)
        {
            DataRow r = dt.NewRow();
            r["学号"] = Convert.ToString(stus.Rows[i]["Snum"]).Trim();
            r["姓名"] = Convert.ToString(stus.Rows[i]["Sname"]).Trim();
            r["表现分"] = "";
            r["自定义评语"] = "";
            dt.Rows.Add(r);
        }

        // 所选日期已签到学号集合：导出时未签到学生的姓名加粗，便于区分
        HashSet<string> signedNums = new HashSet<string>();
        DataTable signins = GetSigninTable(grade, klass, importDate);
        for (int i = 0; i < signins.Rows.Count; i++)
        {
            signedNums.Add(Convert.ToString(signins.Rows[i]["Qnum"]).Trim());
        }

        string fileName = "表现分导入模板_" + grade.ToString() + "年级" + klass.ToString() + "班_"
            + importDate.ToString("yyyyMMdd") + ".xls";
        ExportAttitudeTemplateXls(dt,
            "本课班级表现分导入模板（" + importDate.ToString("yyyy-MM-dd") + "；姓名加粗＝该日期未签到，导入时自动跳过）",
            fileName, signedNums);
    }

    /// <summary>导入/导出使用的上课日期；未填或格式错误时按今天处理</summary>
    private DateTime GetAttitudeImportDate()
    {
        DateTime d;
        if (!string.IsNullOrEmpty(txtAttitudeDate.Text) && DateTime.TryParse(txtAttitudeDate.Text, out d))
        {
            return d.Date;
        }
        return DateTime.Now.Date;
    }

    /// <summary>
    /// 本模板专用 xls 导出（不改公共 ExcelHelper）：未签到学生的姓名单元格加粗，
    /// 其余列与公共导出保持一致；首行标题、第二行列名、第三行起为数据。
    /// </summary>
    private void ExportAttitudeTemplateXls(DataTable dt, string title, string fileName, HashSet<string> signedNums)
    {
        NPOI.HSSF.UserModel.HSSFWorkbook wb = new NPOI.HSSF.UserModel.HSSFWorkbook();
        ISheet sheet = wb.CreateSheet("sheet");

        ICellStyle titleStyle = wb.CreateCellStyle();
        IFont titleFont = wb.CreateFont();
        titleFont.Boldweight = 700;
        titleFont.FontHeightInPoints = 14;
        titleStyle.SetFont(titleFont);
        titleStyle.Alignment = HorizontalAlignment.Center;

        IRow titleRow = sheet.CreateRow(0);
        ICell titleCell = titleRow.CreateCell(0);
        titleCell.SetCellValue(title);
        titleCell.CellStyle = titleStyle;
        sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(0, 0, 0, dt.Columns.Count - 1));

        ICellStyle headStyle = wb.CreateCellStyle();
        IFont headFont = wb.CreateFont();
        headFont.Boldweight = 700;
        headStyle.SetFont(headFont);

        IRow headRow = sheet.CreateRow(1);
        for (int c = 0; c < dt.Columns.Count; c++)
        {
            ICell cell = headRow.CreateCell(c);
            cell.SetCellValue(dt.Columns[c].ColumnName);
            cell.CellStyle = headStyle;
        }

        ICellStyle boldStyle = wb.CreateCellStyle();
        IFont boldFont = wb.CreateFont();
        boldFont.Boldweight = 700;
        boldStyle.SetFont(boldFont);

        for (int r = 0; r < dt.Rows.Count; r++)
        {
            IRow row = sheet.CreateRow(r + 2);
            string num = Convert.ToString(dt.Rows[r]["学号"]).Trim();
            bool signed = signedNums != null && signedNums.Contains(num);
            for (int c = 0; c < dt.Columns.Count; c++)
            {
                ICell cell = row.CreateCell(c);
                cell.SetCellValue(Convert.ToString(dt.Rows[r][c]));
                if (!signed && dt.Columns[c].ColumnName == "姓名")
                {
                    cell.CellStyle = boldStyle;
                }
            }
        }

        sheet.SetColumnWidth(0, 14 * 256);
        sheet.SetColumnWidth(1, 16 * 256);
        sheet.SetColumnWidth(2, 10 * 256);
        sheet.SetColumnWidth(3, 40 * 256);

        MemoryStream ms = new MemoryStream();
        wb.Write(ms);
        ms.Position = 0;

        Response.ContentType = "application/vnd.ms-excel";
        Response.ContentEncoding = System.Text.Encoding.UTF8;
        Response.Charset = "";
        Response.AppendHeader("Content-Disposition",
            "attachment;filename=" + System.Web.HttpUtility.UrlEncode(fileName, System.Text.Encoding.UTF8));
        Response.BinaryWrite(ms.ToArray());
        Response.End();
    }

    /// <summary>本班全体学生：学号、姓名（按学号排序），含未签到</summary>
    private DataTable GetClassStudentsTable(int grade, int klass)
    {
        string sql = "select Snum, Sname from Students where Sgrade=@g and Sclass=@c order by Snum";
        return LearnSite.DBUtility.DbHelperSQL.Query(sql,
            new System.Data.SqlClient.SqlParameter("@g", grade),
            new System.Data.SqlClient.SqlParameter("@c", klass)).Tables[0];
    }

    /// <summary>指定日期已签到的本班学生：学号、姓名、该生当天最新一条签到记录 Qid（含当天学案 Qcid）</summary>
    private DataTable GetSigninTable(int grade, int klass, DateTime day)
    {
        string sql = "select s.Qnum, st.Sname, max(s.Qid) as Qid from Signin s "
            + "inner join Students st on st.Sid=s.Qsid "
            + "where st.Sgrade=@g and st.Sclass=@c and s.Qyear=@y and s.Qmonth=@m and s.Qday=@d "
            + "group by s.Qnum, st.Sname order by s.Qnum";
        return LearnSite.DBUtility.DbHelperSQL.Query(sql,
            new System.Data.SqlClient.SqlParameter("@g", grade),
            new System.Data.SqlClient.SqlParameter("@c", klass),
            new System.Data.SqlClient.SqlParameter("@y", day.Year),
            new System.Data.SqlClient.SqlParameter("@m", day.Month),
            new System.Data.SqlClient.SqlParameter("@d", day.Day)).Tables[0];
    }

    /// <summary>导入名单表现分：按学号匹配今天已签到的学生，逐人累加表现分并写评语</summary>
    protected void BtnImportAttitude_Click(object sender, EventArgs e)
    {
        if (DDLgrade.Items.Count == 0 || DDLclass.Items.Count == 0)
        {
            lblImportMsg.Text = "请先选择年级和班级！";
            return;
        }
        if (!FUAttitude.HasFile)
        {
            lblImportMsg.Text = "请先选择要导入的 xls / xlsx 文件！";
            return;
        }

        int grade = Int32.Parse(DDLgrade.SelectedValue);
        int klass = Int32.Parse(DDLclass.SelectedValue);
        DateTime importDate = GetAttitudeImportDate();

        DataTable signins = GetSigninTable(grade, klass, importDate);
        Dictionary<string, int> qidByNum = new Dictionary<string, int>();
        Dictionary<string, string> nameByNum = new Dictionary<string, string>();
        for (int i = 0; i < signins.Rows.Count; i++)
        {
            string num = Convert.ToString(signins.Rows[i]["Qnum"]).Trim();
            if (num == "" || qidByNum.ContainsKey(num)) { continue; }
            qidByNum[num] = Convert.ToInt32(signins.Rows[i]["Qid"]);
            nameByNum[num] = Convert.ToString(signins.Rows[i]["Sname"]).Trim();
        }

        if (qidByNum.Count == 0)
        {
            lblImportMsg.Text = "所选日期（" + importDate.ToString("yyyy-MM-dd") + "）该班没有签到记录，无法导入表现分。";
            return;
        }

        int okCount = 0;
        int skipCount = 0;
        List<string> skipped = new List<string>();
        LearnSite.BLL.Signin sbll = new LearnSite.BLL.Signin();

        try
        {
            using (Stream stream = FUAttitude.FileContent)
            {
                IWorkbook wb = WorkbookFactory.Create(stream);
                ISheet sheet = wb.GetSheetAt(0);
                int headerRowIndex = FindHeaderRow(sheet, "学号");
                if (headerRowIndex < 0)
                {
                    lblImportMsg.Text = "模板格式不正确：没有找到「学号」列，请先导出模板再填写。";
                    return;
                }

                int numCol = -1, nameCol = -1, scoreCol = -1, noteCol = -1;
                IRow headerRow = sheet.GetRow(headerRowIndex);
                for (int c = Math.Max(0, (int)headerRow.FirstCellNum); c < headerRow.LastCellNum; c++)
                {
                    string h = CellText(headerRow.GetCell(c)).Trim();
                    if (h == "学号") { numCol = c; }
                    else if (h == "姓名") { nameCol = c; }
                    else if (h == "表现分") { scoreCol = c; }
                    else if (h == "自定义评语" || h == "评语") { noteCol = c; }
                }
                if (numCol < 0 || scoreCol < 0)
                {
                    lblImportMsg.Text = "模板格式不正确：需要「学号」和「表现分」两列。";
                    return;
                }

                for (int r = headerRowIndex + 1; r <= sheet.LastRowNum; r++)
                {
                    IRow row = sheet.GetRow(r);
                    if (row == null) { continue; }

                    string num = CellText(row.GetCell(numCol)).Trim();
                    if (num == "") { continue; }

                    string name = nameCol >= 0 ? CellText(row.GetCell(nameCol)).Trim() : "";
                    string note = noteCol >= 0 ? CellText(row.GetCell(noteCol)).Trim() : "";
                    int score;
                    if (!int.TryParse(CellText(row.GetCell(scoreCol)).Trim(), out score) || score == 0)
                    {
                        skipCount++;
                        skipped.Add(num + "（分值为空或0）");
                        continue;
                    }
                    if (!qidByNum.ContainsKey(num))
                    {
                        skipCount++;
                        skipped.Add(num + "（该日期未签到）");
                        continue;
                    }
                    string dbName = nameByNum.ContainsKey(num) ? nameByNum[num] : "";
                    if (name != "" && dbName != "" && name != dbName)
                    {
                        skipCount++;
                        skipped.Add(num + "（姓名不匹配）");
                        continue;
                    }

                    // 隔天补录时在备注里带上上课日期，便于日后追溯
                    string dayPrefix = importDate == DateTime.Now.Date ? "" : importDate.ToString("MM-dd") + " ";
                    string addNote = "导入：" + dayPrefix + (score > 0 ? "+" : "-") + Math.Abs(score).ToString() + "分";
                    if (note != "") { addNote += "（" + note + "）"; }

                    List<int> qids = new List<int>();
                    qids.Add(qidByNum[num]);
                    int affected = sbll.AddAttitudeScoreList(qids, score, addNote, 0, "导入");
                    if (affected > 0) { okCount++; }
                    else { skipCount++; skipped.Add(num + "（写入失败）"); }
                }
            }
        }
        catch (Exception ex)
        {
            lblImportMsg.Text = "导入失败：" + ex.Message;
            return;
        }

        string msg = string.Format("导入完成：成功 {0} 人，跳过 {1} 人。", okCount, skipCount);
        if (skipped.Count > 0)
        {
            int show = Math.Min(skipped.Count, 8);
            msg += "跳过明细：" + string.Join("，", skipped.GetRange(0, show).ToArray());
            if (skipped.Count > show) { msg += " 等"; }
        }
        lblImportMsg.Text = msg;

        ShowSigin();
        ShowNoSigin();
        lblEvalMsg.Text = "";
        lblUnSignMsg.Text = "";
    }

    /// <summary>在前几行里找到包含指定表头的行号（导出模板第 1 行是标题，第 2 行才是列名）</summary>
    private static int FindHeaderRow(ISheet sheet, string requiredHeader)
    {
        int last = Math.Min(sheet.LastRowNum, 4);
        for (int r = 0; r <= last; r++)
        {
            IRow row = sheet.GetRow(r);
            if (row == null) { continue; }
            int first = Math.Max(0, (int)row.FirstCellNum);
            for (int c = first; c < row.LastCellNum; c++)
            {
                if (CellText(row.GetCell(c)).Trim() == requiredHeader) { return r; }
            }
        }
        return -1;
    }

    /// <summary>取单元格文本：数字型学号不带小数点，公式取计算结果</summary>
    private static string CellText(ICell cell)
    {
        if (cell == null) { return ""; }
        switch (cell.CellType)
        {
            case CellType.String:
                return cell.StringCellValue;
            case CellType.Numeric:
                double d = cell.NumericCellValue;
                if (d == Math.Floor(d) && Math.Abs(d) < 1000000000000000d)
                {
                    return ((long)d).ToString();
                }
                return d.ToString();
            case CellType.Boolean:
                return cell.BooleanCellValue ? "1" : "0";
            case CellType.Formula:
                try { return cell.StringCellValue; }
                catch
                {
                    try { return ((long)cell.NumericCellValue).ToString(); }
                    catch { return ""; }
                }
            default:
                return "";
        }
    }

    #endregion
}

public class ScoreOptions
{
    public List<ScoreOption> add { get; set; }
    public List<ScoreOption> sub { get; set; }
}

public class ScoreOption
{
    public string name { get; set; }
    public int score { get; set; }
    public string icon { get; set; }
}
