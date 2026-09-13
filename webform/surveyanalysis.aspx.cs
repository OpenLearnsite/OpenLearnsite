using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using Newtonsoft.Json.Linq;

public partial class webform_surveyanalysis : System.Web.UI.Page
{
    protected string SelectedGrade = "";
    protected string SelectedClass = "";
    protected string SelectedSid = "";
    protected string PageStatus = "";

    LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
    protected bool IsTeacher { get; set; }

    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.KickStudent();
        IsTeacher = LearnSite.Common.CookieHelp.IsTeacherLogin();
        InitDropdownData();
        if (!IsPostBack)
        {
            showAnalysis();
        }
    }

    private void InitDropdownData()
    {
        SelectedSid = Request.QueryString["sid"];
        if (!string.IsNullOrEmpty(Request.Form["ddlGrade"])) SelectedGrade = Request.Form["ddlGrade"];
        if (!string.IsNullOrEmpty(Request.Form["ddlClass"])) SelectedClass = Request.Form["ddlClass"];
        if (!string.IsNullOrEmpty(Request.Form["ddlSid"])) SelectedSid = Request.Form["ddlSid"];

        LearnSite.Model.TeaCook tcook = new LearnSite.Model.TeaCook();
        LearnSite.BLL.Room room = new LearnSite.BLL.Room();

        // 年级列表
        var grades = new List<string>();
        try
        {
            DataTable dtGrade = room.GetGrade(tcook.Hid);
            foreach (DataRow row in dtGrade.Rows) grades.Add(row["Rgrade"].ToString());
        }
        catch { }
        if (string.IsNullOrEmpty(SelectedGrade))
        {
            SelectedGrade = cook.Sgrade > 0 ? cook.Sgrade.ToString() : (grades.Count > 0 ? grades[0] : "");
        }

        // 班级列表
        var classes = new List<string>();
        try
        {
            int g = 0; int.TryParse(SelectedGrade, out g);
            DataTable dtClass = room.GetLimitClass(g);
            foreach (DataRow row in dtClass.Rows) classes.Add(row["Rclass"].ToString());
        }
        catch { }
        if (string.IsNullOrEmpty(SelectedClass))
        {
            SelectedClass = cook.Sclass > 0 ? cook.Sclass.ToString() : (classes.Count > 0 ? classes[0] : "");
        }

        // 调查列表：按当前调查所属课程 Scid 过滤
        var sbll = new LearnSite.BLL.SurveyPaper();
        int scid = 0;
        int sidTmp = 0;
        if (!string.IsNullOrEmpty(SelectedSid) && int.TryParse(SelectedSid, out sidTmp))
        {
            LearnSite.Model.SurveyPaper cur = sbll.GetModel(sidTmp);
            if (cur != null && cur.Scid.HasValue) scid = cur.Scid.Value;
        }
        List<LearnSite.Model.SurveyPaper> surveys = scid > 0
            ? sbll.GetModelList("Scid=" + scid + " order by Sid desc")
            : sbll.GetModelList("1=1 order by Sid desc");
        if (string.IsNullOrEmpty(SelectedSid) && surveys.Count > 0)
        {
            SelectedSid = surveys[0].Sid.ToString();
        }

        // 生成下拉项
        StringBuilder gsb = new StringBuilder();
        foreach (string g in grades)
            gsb.AppendFormat("<option value=\"{0}\"{1}>{0}年级</option>", g, g == SelectedGrade ? " selected" : "");
        LitGradeOptions.Text = gsb.ToString();

        StringBuilder csb = new StringBuilder();
        foreach (string c in classes)
            csb.AppendFormat("<option value=\"{0}\"{1}>{0}班</option>", c, c == SelectedClass ? " selected" : "");
        LitClassOptions.Text = csb.ToString();

        StringBuilder ssb = new StringBuilder();
        foreach (LearnSite.Model.SurveyPaper s in surveys)
            ssb.AppendFormat("<option value=\"{0}\"{1}>{2}</option>", s.Sid, s.Sid.ToString() == SelectedSid ? " selected" : "", HttpUtility.HtmlEncode(s.Stitle));
        LitSurveyOptions.Text = ssb.ToString();
    }

    private void showAnalysis()
    {
        if (string.IsNullOrEmpty(SelectedSid))
        {
            LitContent.Text = "<div class='section'><p class='no-data'>暂无可统计的调查。</p></div>";
            return;
        }
        int sid = 0;
        if (!int.TryParse(SelectedSid, out sid))
        {
            LitContent.Text = "<div class='section'><p class='no-data'>调查参数错误。</p></div>";
            return;
        }

        LearnSite.BLL.SurveyPaper sbll = new LearnSite.BLL.SurveyPaper();
        LearnSite.Model.SurveyPaper survey = sbll.GetModel(sid);
        if (survey == null)
        {
            LitContent.Text = "<div class='section'><p class='no-data'>调查不存在。</p></div>";
            return;
        }

        int grade = 0, classNum = 0;
        int.TryParse(SelectedGrade, out grade);
        int.TryParse(SelectedClass, out classNum);

        LearnSite.BLL.SurveyResponse rbll = new LearnSite.BLL.SurveyResponse();
        DataTable dt = rbll.GetListClass(sid, grade, classNum);
        DataTable dtNo = rbll.GetListClassSname(sid, grade, classNum);

        // 解析问卷题目
        JArray questions = null;
        try
        {
            JObject surveyObj = JObject.Parse(DecodeSurveyData(survey.Sdata));
            questions = surveyObj["questions"] as JArray;
        }
        catch { }

        // 解析答卷
        List<JObject> responses = new List<JObject>();
        List<string> responseNames = new List<string>();
        List<string> responseNums = new List<string>();
        List<string> responseTimes = new List<string>();
        List<string> responseRids = new List<string>();
        foreach (DataRow row in dt.Rows)
        {
            JObject ro = null;
            try { ro = JObject.Parse(row["Rdata"].ToString()); } catch { }
            responses.Add(ro);
            responseNames.Add(HttpUtility.UrlDecode(row["Rsname"].ToString()));
            responseNums.Add(row["Rsnum"].ToString());
            responseTimes.Add(row["Rtime"] != null && row["Rtime"].ToString() != "" ? DateTime.Parse(row["Rtime"].ToString()).ToString("yyyy-MM-dd HH:mm") : "");
            responseRids.Add(row["Rid"].ToString());
        }

        StringBuilder sb = new StringBuilder();
        int totalStudents = dt.Rows.Count + dtNo.Rows.Count;
        int answered = dt.Rows.Count;
        int notAnswered = dtNo.Rows.Count;

        // 概览
        sb.Append("<div class='section'>");
        sb.AppendFormat("<h3 class='section-title'>填写概览：{0}</h3>", HttpUtility.HtmlEncode(survey.Stitle));
        sb.Append("<div class='stats-row'>");
        sb.AppendFormat("<div class='stat-card'><h3>{0}人</h3><p>班级总人数</p></div>", totalStudents);
        sb.AppendFormat("<div class='stat-card'><h3>{0}人</h3><p>已填写</p></div>", answered);
        sb.AppendFormat("<div class='stat-card'><h3>{0}人</h3><p>未填写</p></div>", notAnswered);
        sb.Append("</div>");

        sb.Append("</div>");

        // 未填写名单（区分 未登录 / 登录未填写，风格与 Analysis.aspx 一致）
        sb.Append("<div class='section'>");
        sb.AppendFormat("<h3 class='section-title'>未填写名单（{0}人）</h3>", notAnswered);
        sb.Append("<div class='error-list'>");
        if (dtNo.Rows.Count == 0)
        {
            sb.Append("<span class='no-student'>全部学生已填写</span>");
        }
        else
        {
            foreach (DataRow row in dtNo.Rows)
            {
                bool isSigned = row["IsSigned"] != null && row["IsSigned"].ToString() != "" && Convert.ToBoolean(row["IsSigned"]);
                sb.AppendFormat("<span class='error-tag {0}'>{1} {2}</span>",
                    isSigned ? "" : "not-signed",
                    GetSnumLastTwo(row["Snum"]),
                    HttpUtility.HtmlEncode(row["Sname"].ToString()));
            }
        }
        sb.Append("</div></div>");

        // 逐题统计
        if (questions == null || questions.Count == 0)
        {
            sb.Append("<div class='section'><p class='no-data'>该调查暂无题目。</p></div>");
        }
        else
        {
            sb.Append("<div class='section'><h3 class='section-title'>逐题统计</h3>");
            int qIndex = 0;
            foreach (JToken q in questions)
            {
                qIndex++;
                string qid = q["id"] != null ? q["id"].ToString() : "";
                string qtype = q["type"] != null ? q["type"].ToString() : "";
                string qtitle = q["title"] != null ? q["title"].ToString() : "";
                sb.Append("<div class='q-block'>");
                sb.AppendFormat("<div class='q-title'>{0}. {1}<span class='q-type'>{2}</span></div>",
                    qIndex, FormatQuestionTitle(qtitle), GetTypeText(qtype));
                sb.Append(RenderQuestionStats(q, responses, responseNames, responseNums));
                sb.Append("</div>");
            }
            sb.Append("</div>");
        }

        // 按学生明细
        sb.Append("<div class='section'><h3 class='section-title'>按学生明细</h3>");
        if (dt.Rows.Count == 0)
        {
            sb.Append("<p class='no-data'>暂无学生提交。</p>");
        }
        else
        {
            sb.Append("<table class='score-table'><thead><tr><th>学号</th><th>姓名</th><th>提交时间</th><th>已答题数</th><th>操作</th></tr></thead><tbody>");
            for (int i = 0; i < responses.Count; i++)
            {
                int answeredCount = 0;
                if (responses[i] != null && responses[i]["answers"] is JArray)
                {
                    answeredCount = ((JArray)responses[i]["answers"]).Count;
                }
                sb.Append("<tr>");
                sb.AppendFormat("<td>{0}</td>", HttpUtility.HtmlEncode(responseNums[i]));
                sb.AppendFormat("<td><a href=\"javascript:void(0);\" class=\"stu-name-link\" onclick=\"toggleStuRow('stu_row_{0}')\">{1}</a></td>",
                    i, HttpUtility.HtmlEncode(responseNames[i]));
                sb.AppendFormat("<td>{0}</td>", responseTimes[i]);
                sb.AppendFormat("<td>{0}</td>", answeredCount);
                sb.AppendFormat("<td><a class='del-link' href='surveyanalysisdel.aspx?rid={0}&sid={1}' onclick=\"return confirm('确定删除该学生的答卷吗？');\">删除</a></td>",
                    responseRids[i], sid);
                sb.Append("</tr>");

                // 该学生的填写内容（点击姓名展开）
                sb.AppendFormat("<tr id='stu_row_{0}' style='display:none;'><td colspan='5'><div class='stu-detail-body'>", i);
                sb.Append(RenderStudentAnswers(responses[i]));
                sb.Append("</div></td></tr>");
            }
            sb.Append("</tbody></table>");
            sb.Append("<script>function toggleStuRow(id){var el=document.getElementById(id);if(!el)return;el.style.display=(el.style.display==='none'||el.style.display==='')?'table-row':'none';}</script>");
        }
        sb.Append("</div>");

        LitContent.Text = sb.ToString();
    }

    /// <summary>
    /// 渲染某学生的全部填写内容
    /// </summary>
    private string RenderStudentAnswers(JObject response)
    {
        if (response == null || !(response["answers"] is JArray))
        {
            return "<p class='no-data'>无回答内容</p>";
        }
        JArray answers = (JArray)response["answers"];
        if (answers.Count == 0)
        {
            return "<p class='no-data'>无回答内容</p>";
        }
        StringBuilder sb = new StringBuilder();
        int idx = 0;
        foreach (JToken a in answers)
        {
            idx++;
            string qtitle = a["questionTitle"] != null ? a["questionTitle"].ToString() : "";
            string utext = a["userAnswerText"] != null ? a["userAnswerText"].ToString() : "";
            sb.Append("<div class='q-a'>");
            sb.AppendFormat("<div class='q-a-q'>{0}. {1}</div>", idx, FormatQuestionTitle(qtitle));
            sb.AppendFormat("<div class='q-a-a'>{0}</div>", FormatAnswerText(utext));
            sb.Append("</div>");
        }
        return sb.ToString();
    }

    private string GetSnumLastTwo(object snum)
    {
        if (snum == null || snum == DBNull.Value) return "--";
        string s = snum.ToString();
        return s.Length >= 2 ? s.Substring(s.Length - 2) : s;
    }

    /// <summary>
    /// 渲染某题的统计
    /// </summary>
    private string RenderQuestionStats(JToken question, List<JObject> responses, List<string> names, List<string> nums)
    {
        string qid = question["id"] != null ? question["id"].ToString() : "";
        string qtype = question["type"] != null ? question["type"].ToString() : "";
        JArray options = question["options"] as JArray;

        // 收集该题每个学生的回答
        List<string> studentNames = new List<string>();
        List<JToken> userAnswers = new List<JToken>();
        List<string> userTexts = new List<string>();
        for (int i = 0; i < responses.Count; i++)
        {
            if (responses[i] == null) continue;
            JArray answers = responses[i]["answers"] as JArray;
            if (answers == null) continue;
            foreach (JToken a in answers)
            {
                if (a["questionId"] != null && a["questionId"].ToString() == qid)
                {
                    studentNames.Add(names[i]);
                    userAnswers.Add(a["userAnswer"]);
                    userTexts.Add(a["userAnswerText"] != null ? a["userAnswerText"].ToString() : "");
                    break;
                }
            }
        }

        StringBuilder sb = new StringBuilder();
        if (qtype == "single_choice" || qtype == "multiple_choice")
        {
            int optCount = options != null ? options.Count : 0;
            int[] counts = new int[optCount];
            int totalPick = 0;
            foreach (JToken ua in userAnswers)
            {
                if (ua == null || ua.Type == JTokenType.Null) continue;
                if (qtype == "single_choice")
                {
                    int idx = ToInt(ua);
                    if (idx >= 0 && idx < optCount) { counts[idx]++; totalPick++; }
                }
                else
                {
                    if (ua is JArray)
                    {
                        foreach (JToken v in (JArray)ua)
                        {
                            int idx = ToInt(v);
                            if (idx >= 0 && idx < optCount) { counts[idx]++; totalPick++; }
                        }
                    }
                }
            }
            for (int i = 0; i < optCount; i++)
            {
                int pct = totalPick > 0 ? (int)Math.Round(counts[i] * 100.0 / totalPick) : 0;
                sb.Append("<div class='survey-bar'>");
                sb.AppendFormat("<div class='label'>{0}</div>", OptionLabel(options[i], i));
                sb.Append("<div class='track'>");
                sb.AppendFormat("<div class='fill' style='width:{0}%;'></div>", pct);
                sb.Append("</div>");
                sb.AppendFormat("<div class='count'>{0} 人（{1}%）</div>", counts[i], pct);
                sb.Append("</div>");
            }
            if (totalPick == 0)
            {
                sb.Append("<p class='no-data'>暂无回答</p>");
            }
        }
        else if (qtype == "true_false")
        {
            int t = 0, f = 0;
            foreach (JToken ua in userAnswers)
            {
                if (ua == null || ua.Type == JTokenType.Null) continue;
                if (ua.Type == JTokenType.Boolean) { if (ua.Value<bool>()) t++; else f++; }
                else { string s = ua.ToString().ToLower(); if (s == "true" || s == "对" || s == "正确") t++; else if (s == "false" || s == "错" || s == "错误") f++; }
            }
            int total = t + f;
            sb.Append(BarHtml("正确", t, total));
            sb.Append(BarHtml("错误", f, total));
            if (total == 0) sb.Append("<p class='no-data'>暂无回答</p>");
        }
        else
        {
            // 其它题型：列出各学生回答（默认折叠，点击展开）
            if (studentNames.Count == 0)
            {
                sb.Append("<p class='no-data'>暂无回答</p>");
            }
            else
            {
                sb.AppendFormat("<details class='answer-details'><summary>查看 {0} 位同学的回答</summary>", studentNames.Count);
                sb.Append("<ul class='answer-list'>");
                for (int i = 0; i < studentNames.Count; i++)
                {
                    sb.AppendFormat("<li><span class='answer-name'>{0}</span>{1}</li>",
                        HttpUtility.HtmlEncode(studentNames[i]), FormatAnswerText(userTexts[i]));
                }
                sb.Append("</ul></details>");
            }
        }
        return sb.ToString();
    }

    private string BarHtml(string label, int count, int total)
    {
        int pct = total > 0 ? (int)Math.Round(count * 100.0 / total) : 0;
        StringBuilder sb = new StringBuilder();
        sb.Append("<div class='survey-bar'>");
        sb.AppendFormat("<div class='label'>{0}</div>", label);
        sb.Append("<div class='track'>");
        sb.AppendFormat("<div class='fill' style='width:{0}%;'></div>", pct);
        sb.Append("</div>");
        sb.AppendFormat("<div class='count'>{0} 人（{1}%）</div>", count, pct);
        sb.Append("</div>");
        return sb.ToString();
    }

    private int ToInt(JToken t)
    {
        if (t == null || t.Type == JTokenType.Null) return -1;
        int v;
        if (int.TryParse(t.ToString(), out v)) return v;
        return -1;
    }

    private string OptionLabel(JToken opt, int index)
    {
        string letter = ((char)('A' + index)).ToString();
        string text = "";
        if (opt != null)
        {
            string raw = opt.ToString();
            if (raw.TrimStart().StartsWith("{"))
            {
                try { JObject o = JObject.Parse(raw); text = o["text"] != null ? o["text"].ToString() : ""; }
                catch { text = raw; }
            }
            else
            {
                text = raw;
            }
        }
        return letter + ". " + HttpUtility.HtmlEncode(text);
    }

    private string FormatQuestionTitle(string html)
    {
        if (string.IsNullOrEmpty(html)) return "";
        // 简单处理：段落转空格，去掉标签
        string s = html.Replace("</p>", " ").Replace("<br>", " ").Replace("<br/>", " ").Replace("<br />", " ");
        s = System.Text.RegularExpressions.Regex.Replace(s, "<[^>]+>", "");
        return HttpUtility.HtmlEncode(s);
    }

    private string FormatAnswerText(string text)
    {
        if (string.IsNullOrEmpty(text)) return "<span class='no-data'>（空）</span>";
        return HttpUtility.HtmlEncode(text);
    }

    private string GetTypeText(string type)
    {
        switch (type)
        {
            case "single_choice": return "单选题";
            case "multiple_choice": return "多选题";
            case "true_false": return "判断题";
            case "fill_blank": return "填空题";
            case "matching": return "连线题";
            case "sort_question": return "排序题";
            case "table_question": return "表格题";
            case "short_answer": return "简答题";
            default: return "题目";
        }
    }

    private string DecodeSurveyData(string s)
    {
        if (string.IsNullOrEmpty(s)) return "";
        try
        {
            byte[] bytes = Convert.FromBase64String(s);
            string encoded = Encoding.ASCII.GetString(bytes);
            return Uri.UnescapeDataString(encoded);
        }
        catch
        {
            return s;
        }
    }
}
