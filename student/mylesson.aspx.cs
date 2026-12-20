using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Student_mylesson : System.Web.UI.Page
{
    LearnSite.Model.Cook cook = new LearnSite.Model.Cook();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            LearnSite.Common.CookieHelp.KickStudent();
            if (!IsPostBack)
            {
                ShowLessons();
            }
        }
        else
        {
            LearnSite.Common.CookieHelp.JudgeStudentCookies();
        }
    }

    /// <summary>
    /// 列出已学学案：每个课堂活动一行（学案名称按学案合并单元格）
    /// </summary>
    private void ShowLessons()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("Cid", typeof(int));
        dt.Columns.Add("Ctitle", typeof(string));
        dt.Columns.Add("Ltitle", typeof(string));
        dt.Columns.Add("TypeName", typeof(string));
        dt.Columns.Add("ViewUrl", typeof(string));
        dt.Columns.Add("CreditHtml", typeof(string));

        string cids = GetDoneCids();
        if (cids != "")
        {
            LearnSite.BLL.Courses cs = new LearnSite.BLL.Courses();
            DataTable src = cs.ShowDoneCourseNew(cids);
            if (src != null)
            {
                foreach (DataRow crow in src.Rows)
                {
                    int cid = Convert.ToInt32(crow["Cid"]);
                    string ctitle = crow["Ctitle"].ToString();

                    // 本学案内该生各活动得分（按 Lid 索引）
                    Hashtable records = new Hashtable();
                    DataTable scoreTable = cs.WorkrecordDetail(cid.ToString());
                    foreach (DataRow rr in scoreTable.Rows)
                    {
                        records[rr["Lid"].ToString()] = rr;
                    }

                    DataTable acts = cs.GetActivities(cid);
                    foreach (DataRow act in acts.Rows)
                    {
                        int lid = Convert.ToInt32(act["Lid"]);
                        string ltype = act["Ltype"].ToString();
                        string lxid = act["Lxid"] == DBNull.Value ? "0" : act["Lxid"].ToString();

                        DataRow nr = dt.NewRow();
                        nr["Cid"] = cid;
                        nr["Ctitle"] = ctitle;
                        nr["Ltitle"] = act["Ltitle"].ToString();
                        nr["TypeName"] = GetActivityTypeName(ltype);
                        nr["ViewUrl"] = GetActivityUrl(lid, ltype, lxid);

                        DataRow rec = records[lid.ToString()] as DataRow;
                        if (rec == null)
                        {
                            nr["CreditHtml"] = BuildCreditBlock(false, false, null, 0, ltype);
                        }
                        else
                        {
                            bool submitted = Convert.ToInt32(rec["Submitted"]) == 1;
                            bool done = Convert.ToInt32(rec["Done"]) == 1;
                            int full = rec["FullScore"] == DBNull.Value ? 0 : Convert.ToInt32(rec["FullScore"]);
                            object score = rec["Score"];
                            nr["CreditHtml"] = BuildCreditBlock(submitted, done, score, full, ltype);
                        }
                        dt.Rows.Add(nr);
                    }
                }
            }
        }

        // 类型筛选：下拉项来自全部数据，筛选后仍保留分页
        string selectedType = DDLtypeFilter.SelectedValue;
        BindTypeFilter(dt, selectedType);

        DataView dv = dt.DefaultView;
        if (!string.IsNullOrEmpty(selectedType))
        {
            dv.RowFilter = "TypeName = '" + selectedType.Replace("'", "''") + "'";
        }
        GridViewlessons.DataSource = dv;
        GridViewlessons.DataBind();
    }

    /// <summary>
    /// 填充“类型”筛选下拉：只列出当前数据中实际存在的类型，保留原选中项。
    /// </summary>
    private void BindTypeFilter(DataTable dt, string selected)
    {
        DDLtypeFilter.Items.Clear();
        DDLtypeFilter.Items.Add(new ListItem("全部类型", ""));

        HashSet<string> seen = new HashSet<string>();
        foreach (DataRow row in dt.Rows)
        {
            // 只统计“课堂内容”已经呈现的行，避免下拉出现空内容对应的类型
            string ltitle = row["Ltitle"] == DBNull.Value ? "" : row["Ltitle"].ToString().Trim();
            if (ltitle == "") { continue; }

            string typeName = row["TypeName"] == DBNull.Value ? "" : row["TypeName"].ToString();
            if (typeName != "" && seen.Add(typeName))
            {
                DDLtypeFilter.Items.Add(new ListItem(typeName, typeName));
            }
        }

        if (!string.IsNullOrEmpty(selected) && DDLtypeFilter.Items.FindByValue(selected) != null)
        {
            DDLtypeFilter.SelectedValue = selected;
        }
    }

    /// <summary>
    /// 类型筛选切换：回到第一页后按新类型重新绑定。
    /// </summary>
    protected void DDLtypeFilter_SelectedIndexChanged(object sender, EventArgs e)
    {
        GridViewlessons.PageIndex = 0;
        ShowLessons();
    }

    /// <summary>
    /// 课堂内容的类型名称：数据收集（Ltype=40）显示为“交互学习”，其余按活动形态归类。
    /// </summary>
    private string GetActivityTypeName(string ltype)
    {
        switch (ltype)
        {
            case "1": return "作品活动";
            case "2": return "调查";
            case "3": return "讨论";
            case "4": return "表单";
            case "5": return "Scratch编程";
            case "6": return "阅读";
            case "8": return "Python编程";
            case "9": return "控制台";
            case "10":
            case "42": return "流程图";
            case "11": return "像素画";
            case "12": return "网页制作";
            case "13": return "Python积木";
            case "14": return "积木编程";
            case "15": return "思维导图";
            case "16": return "表格处理";
            case "17": return "二维码";
            case "18": return "在线文档";
            case "19": return "演示文稿";
            case "20": return "海报设计";
            case "21": return "风格迁移";
            case "22": return "图像分类";
            case "23": return "人脸识别";
            case "24": return "物联网";
            case "25": return "手绘画布";
            case "26": return "推箱子";
            case "27": return "AI对话";
            case "28": return "语音合成";
            case "29": return "文字识别";
            case "30": return "声音分析";
            case "31": return "井字棋";
            case "32": return "手写数字识别";
            case "33": return "Markdown写作";
            case "34": return "网页嵌入";
            case "45": return "在线Office";
            case "35": return "文生图";
            case "36": return "素材库";
            case "37": return "网站设计";
            case "38": return "网页课件";
            case "39": return "在线测验";
            case "40": return "交互学习";
            case "41": return "课堂评价";
            case "43": return "硬件模拟";
            case "44": return "Python常用库";
            case "99": return "打字";
            default: return "其他活动";
        }
    }

    /// <summary>
    /// 学分色块（与「我的资料」页已学学案的学习进度同口径）：
    /// 灰=未提交，绿=已提交未评分，蓝=已评分，紫=收藏(12)或数据收集满分
    /// </summary>
    private string BuildCreditBlock(bool submitted, bool done, object scoreObj, int full, string ltype)
    {
        string baseStyle = "display:inline-block;min-width:34px;padding:2px 8px;border-radius:6px;font-size:12px;font-weight:600;text-align:center;";
        string gray = baseStyle + "background:#E8E8E8;color:#94A3B8;";
        string green = baseStyle + "background:#B4E7B4;color:#1E6B39;";
        string blue = baseStyle + "background:#5EA2EC;color:#FFFFFF;";
        string purple = baseStyle + "background:#A894DC;color:#FFFFFF;";

        if (!submitted)
        {
            if (done)
            {
                // 已完成但无提交内容，不标记 0，与未提交一样显示「—」，保留已完成绿色
                return "<span style=\"" + green + "\" title=\"已完成，无提交内容\">—</span>";
            }
            return "<span style=\"" + gray + "\" title=\"未提交\">—</span>";
        }

        bool noScore = scoreObj == null || scoreObj == DBNull.Value;
        int score = noScore ? 0 : Convert.ToInt32(scoreObj);
        // 已提交未评分：作品分 0（Wscore 默认 0），数据收集为 -1（QfData.Dscore 的 0 已是 F 等第）
        bool ungraded = noScore || ((ltype == "40") ? (score < 0) : (score <= 0));
        if (ungraded)
        {
            // 标记与未提交一样为「—」，但保留「已提交未评分」原有的绿色
            return "<span style=\"" + green + "\" title=\"已提交未评分\">—</span>";
        }

        if (score == 12)
        {
            return "<span style=\"" + purple + "\" title=\"收藏（12 分）\">" + score + "</span>";
        }
        if (ltype == "40" && full > 0 && score >= full)
        {
            return "<span style=\"" + purple + "\" title=\"数据收集 " + score + " 分（满分 " + full + "）\">" + score + "</span>";
        }
        return "<span style=\"" + blue + "\" title=\"" + score + " 分\">" + score + "</span>";
    }

    /// <summary>
    /// 活动的进入地址（与学生端学案导航的 Ltype 对应关系一致）
    /// </summary>
    private string GetActivityUrl(int Lid, string ltype, string Lxid)
    {
        switch (ltype)
        {
            case "1":
                return "showmission.aspx?lid=" + Lid;
            case "2":
                return "../webform/surveypreview.aspx?lid=" + Lid;
            case "3":
                return "topicdiscuss.aspx?lid=" + Lid;
            case "4":
                return "txtform.aspx?lid=" + Lid;
            case "6":
                return "description.aspx?lid=" + Lid;
            case "9":
                return "console.aspx?lid=" + Lid;
            case "38":
                return "ware.aspx?lid=" + Lid;
            case "39":
                return "../webform/preview.aspx?lid=" + Lid;
            case "40":
                return "qfshow.aspx?qid=" + Lxid + "&lid=" + Lid;
            case "41":
                return "gauge.aspx?lid=" + Lid;
            default:
                // 5/8/10~37/42~44/99 等编程与作品类活动统一走 program.aspx
                return "program.aspx?lid=" + Lid;
        }
    }

    /// <summary>
    /// 收集本学期本生已完成过的学案编号（与本生「学习首页」的已学学案口径一致）
    /// </summary>
    private string GetDoneCids()
    {
        int Cterm = cook.ThisTerm;
        int Cgrade = cook.Sgrade;
        string mysnum = cook.Snum;
        string mySid = cook.Sid.ToString();

        LearnSite.BLL.SurveyFeedback fbll = new LearnSite.BLL.SurveyFeedback();
        string fcids = fbll.ShowStuFeedbackCids(mysnum, Cterm, Cgrade);
        LearnSite.BLL.Works wbll = new LearnSite.BLL.Works();
        string wcids = wbll.ShowStuDoneWorkCids(mysnum, Cterm, Cgrade);
        LearnSite.BLL.TopicReply tbll = new LearnSite.BLL.TopicReply();
        string tcids = tbll.ShowStuDoneReplyCids(mysnum, Cterm, Cgrade);
        LearnSite.BLL.TxtFormBack mbll = new LearnSite.BLL.TxtFormBack();
        string mcids = mbll.ShowStuDoneBackCids(mysnum, Cterm, Cgrade);
        LearnSite.BLL.Solves vbll = new LearnSite.BLL.Solves();
        string vcids = vbll.ShowStuDoneSovleCids(mySid, Cterm.ToString(), Cgrade.ToString());

        string rrr = cook.Syear.ToString() + cook.Sgrade.ToString() + cook.Sclass.ToString();
        int simiSid = 0 - Int32.Parse(rrr);//将入学年度和班级号作为模拟学生的ID
        LearnSite.BLL.MenuWorks kbll = new LearnSite.BLL.MenuWorks();
        string kcids = kbll.readCids(simiSid);
        string rcids = kbll.readCids(Int32.Parse(mySid));//当前学生完成的阅读任务

        string allcids = "";
        if (wcids != "")
            allcids = allcids + wcids;
        if (fcids != "")
            allcids = allcids + fcids;
        if (tcids != "")
            allcids = allcids + tcids;
        if (mcids != "")
            allcids = allcids + mcids;
        if (vcids != "")
            allcids = allcids + vcids;
        if (kcids != "")
            allcids = allcids + kcids;
        if (rcids != "")
            allcids = allcids + rcids;

        return LearnSite.Common.WordProcess.SimpleWordsNew(allcids);
    }

    /// <summary>
    /// 合并同一学案的「学案名称」单元格（按当前页内连续行计算，分页切断也不会错位）
    /// </summary>
    protected void GridViewlessons_DataBound(object sender, EventArgs e)
    {
        int total = GridViewlessons.Rows.Count;
        int i = 0;
        while (i < total)
        {
            int j = i;
            string cid = GridViewlessons.DataKeys[i].Value.ToString();
            while (j + 1 < total && GridViewlessons.DataKeys[j + 1].Value.ToString() == cid)
            {
                j++;
            }
            GridViewlessons.Rows[i].Cells[0].RowSpan = j - i + 1;
            for (int k = i + 1; k <= j; k++)
            {
                GridViewlessons.Rows[k].Cells[0].Visible = false;
            }
            i = j + 1;
        }
    }

    protected void GridViewlessons_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridView theGrid = sender as GridView;
        int newPageIndex = 0;

        if (-2 == e.NewPageIndex)
        { // when click the "GO" Button
            TextBox txtNewPageIndex = null;
            GridViewRow pagerRow = theGrid.BottomPagerRow;
            if (null != pagerRow)
            {
                txtNewPageIndex = pagerRow.FindControl("txtNewPageIndex") as TextBox;
            }
            if (null != txtNewPageIndex)
            {
                newPageIndex = int.Parse(txtNewPageIndex.Text) - 1;
            }
        }
        else
        {  // when click the first, last, previous and next Button
            newPageIndex = e.NewPageIndex;
        }

        newPageIndex = newPageIndex < 0 ? 0 : newPageIndex;
        newPageIndex = newPageIndex >= theGrid.PageCount ? theGrid.PageCount - 1 : newPageIndex;
        theGrid.PageIndex = newPageIndex;
        ShowLessons();
    }
}
