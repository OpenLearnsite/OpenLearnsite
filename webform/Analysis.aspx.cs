using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Data;
using System.Text;
using System.Linq;

public partial class webform_Analysis : System.Web.UI.Page
{
    
    protected int TotalStudents = 0;
    protected int Persons = 0;
    protected int avgScore = 0;
    protected int avgSpent = 0;
    protected int NoPersons = 0;
    protected int ExcellentCount = 0;
    protected int GoodCount = 0;
    protected int PassCount = 0;
    protected int FailCount = 0;
    protected string PageStatus = string.Empty;
    protected string StudentJsonData = "[]";

    LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
    
    protected bool IsTeacher { get; set; }

    protected string SelectedGrade { get; set; }
    protected string SelectedClass { get; set; }
    protected string SelectedEid { get; set; }
    protected List<string> Grades { get; set; }
    protected List<string> Classes { get; set; }
    protected List<LearnSite.Model.Exams> Exams { get; set; }
    protected int CurrentExamScore { get; set; }

    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.KickStudent();
        //bool isSimulatedStudent = cook.IsSimiStu();
        IsTeacher = LearnSite.Common.CookieHelp.IsTeacherLogin();
        
        // 初始化下拉框数据
        InitDropdownData();
        
        if (!IsPostBack)
        {
            showAnswers();
        }
    }
    
    private void InitDropdownData()
    {
        SelectedEid = Request.QueryString["eid"];

        // 从表单获取选择值（PostBack 时优先）
        if (!string.IsNullOrEmpty(Request.Form["ddlGrade"]))
        {
            SelectedGrade = Request.Form["ddlGrade"];
        }
        if (!string.IsNullOrEmpty(Request.Form["ddlClass"]))
        {
            SelectedClass = Request.Form["ddlClass"];
        }
        if (!string.IsNullOrEmpty(Request.Form["ddlEid"]))
        {
            SelectedEid = Request.Form["ddlEid"];
        }

        // 首次加载时确定默认年级/班级
        if (string.IsNullOrEmpty(Request.Form["ddlGrade"]))
        {
            // 优先使用学生 Cookie（模拟学生时由 SimulationStudentCookies 写入正确值）
            SelectedGrade = cook.Sgrade.ToString();
            SelectedClass = cook.Sclass.ToString();

            // 教师直接访问时学生 Cookie 为 0，回退到 Session/Room
            if (IsTeacher && (SelectedGrade == "0" || SelectedClass == "0"))
            {
                LearnSite.Model.TeaCook tcook = new LearnSite.Model.TeaCook();
                string hid = tcook.Hid.ToString();

                if (Session[hid + "grade"] != null && Session[hid + "class"] != null)
                {
                    SelectedGrade = Session[hid + "grade"].ToString();
                    SelectedClass = Session[hid + "class"].ToString();
                }
                else
                {
                    LearnSite.BLL.Room rbll = new LearnSite.BLL.Room();
                    DataTable dtRoom = rbll.GetCurrentTeachingClass(tcook.Hid);
                    if (dtRoom != null && dtRoom.Rows.Count > 0)
                    {
                        SelectedGrade = dtRoom.Rows[0]["Rgrade"].ToString();
                        SelectedClass = dtRoom.Rows[0]["Rclass"].ToString();
                    }
                }
            }
        }

        // 初始化年级/班级列表（教师查看自己任教班级，学生/模拟学生用通用列表）
        if (IsTeacher)
        {
            LearnSite.Model.TeaCook tcook = new LearnSite.Model.TeaCook();
            LearnSite.BLL.Room room = new LearnSite.BLL.Room();
            DataTable dtGrade = room.GetGrade(tcook.Hid);
            Grades = new List<string>();
            foreach (DataRow row in dtGrade.Rows)
                Grades.Add(row["Rgrade"].ToString());

            int grade;
            int.TryParse(SelectedGrade, out grade);
            DataTable dtClass = room.GetLimitClass(grade);
            Classes = new List<string>();
            foreach (DataRow row in dtClass.Rows)
                Classes.Add(row["Rclass"].ToString());
        }
        else
        {
            Grades = new List<string> { "1", "2", "3", "4", "5", "6" };
            Classes = new List<string> { "1", "2", "3", "4", "5", "6", "7", "8" };
        }

        // 初始化答卷列表：仅显示当前学案（课程）下的测验活动
        LearnSite.BLL.Exams ebll = new LearnSite.BLL.Exams();
        int currentCid = 0;
        int currentEid = 0;
        if (!string.IsNullOrEmpty(SelectedEid) && int.TryParse(SelectedEid, out currentEid))
        {
            LearnSite.Model.Exams currentExam = ebll.GetModel(currentEid);
            if (currentExam != null)
            {
                currentCid = currentExam.Cid;
            }
        }
        if (currentCid > 0)
        {
            Exams = ebll.GetModelList("Cid=" + currentCid + " order by Eid desc");
        }
        else
        {
            Exams = ebll.GetModelList("1=1 order by Eid desc");
        }
    }
    
    protected void BtnFilter_Click(object sender, EventArgs e)
    {
        // 保存选择的年级和班级到cookie
        if (IsTeacher)
        {
            int grade = 0;
            int classNum = 0;
            if (int.TryParse(SelectedGrade, out grade))
            {
                cook.Sgrade = grade;
            }
            if (int.TryParse(SelectedClass, out classNum))
            {
                cook.Sclass = classNum;
            }
        }
        showAnswers();
    }

    protected void BtnRefresh_Click(object sender, EventArgs e)
    {
        showAnswers();
    }

    protected void showAnswers()
    {
        int Eid = 1;
        if (!string.IsNullOrEmpty(SelectedEid))
        {
            Eid = Int32.Parse(SelectedEid);
        }
        else if (Request.QueryString["eid"] != null)
        {
            Eid = Int32.Parse(Request.QueryString["eid"].ToString());
        }

        int grade = 0;
        int classNum = 0;
        int.TryParse(SelectedGrade, out grade);
        int.TryParse(SelectedClass, out classNum);

        LearnSite.BLL.Answers abll = new LearnSite.BLL.Answers();
        System.Data.DataTable dt = abll.GetListClassScore(Eid, grade, classNum);

        LearnSite.BLL.Exams ebll = new LearnSite.BLL.Exams();
        var examModel = ebll.GetModel(Eid);
        CurrentExamScore = examModel != null && examModel.Escore.HasValue ? examModel.Escore.Value : 100;

        DataTable dtNo = abll.GetListClassSname(Eid, grade, classNum);
        RepeaterNo.DataSource = dtNo;
        RepeaterNo.DataBind();
        NoPersons = dtNo.Rows.Count;

        TotalStudents = dt.Rows.Count + NoPersons;
        Persons = dt.Rows.Count;

        DataTable dtStudentList = CreateStudentListTable();
        Dictionary<string, QuestionStats> questionStatsDict = new Dictionary<string, QuestionStats>();
        List<object> studentJsonList = new List<object>();

        if (Persons > 0)
        {
            int allscore = 0;
            int allspent = 0;

            for (int i = 0; i < Persons; i++)
            {
                int score = int.Parse(dt.Rows[i]["Ascore"].ToString());
                int spent = int.Parse(dt.Rows[i]["Aspent"].ToString());
                string name = HttpUtility.UrlDecode(dt.Rows[i]["Asname"].ToString());
                string num = dt.Rows[i]["Asnum"].ToString();
                string adata = dt.Rows[i]["Adata"].ToString();

                allscore += score;
                allspent += spent;

                int wrongCount = 0;
                List<object> answerDetails = new List<object>();
                int totalQuestions = 0;
                int correctQuestions = 0;

                if (!string.IsNullOrEmpty(adata))
                {
                    try
                    {
                        JObject jsonObj = JObject.Parse(adata);
                        JArray answersArray = (JArray)jsonObj["answers"];

                        if (answersArray != null)
                        {
                            foreach (JObject answer in answersArray)
                            {
                                totalQuestions++;
                                string questionId = answer["questionId"].ToString();
                                string questionTitle = answer["questionTitle"] != null ? answer["questionTitle"].ToString() : "";
                                string questionType = answer["questionType"] != null ? answer["questionType"].ToString() : "";
                                bool isCorrect = GetIsCorrect(answer);

                                if (!isCorrect) wrongCount++;

                                string studentAnswer = GetStudentAnswer(answer, questionType);
                                string correctAnswer = GetCorrectAnswer(answer, questionType);

                                answerDetails.Add(new
                                {
                                    questionId = questionId,
                                    title = StripHtml(questionTitle),
                                    typeText = GetQuestionTypeText(questionType),
                                    isCorrect = isCorrect,
                                    studentAnswer = studentAnswer,
                                    correctAnswer = correctAnswer
                                });

                                if (isCorrect) correctQuestions++;

                                if (!questionStatsDict.ContainsKey(questionId))
                                {
                                    questionStatsDict[questionId] = new QuestionStats
                                    {
                                        QuestionId = questionId,
                                        QuestionTitle = questionTitle,
                                        QuestionType = questionType,
                                        QuestionTypeText = GetQuestionTypeText(questionType),
                                        CorrectCount = 0,
                                        TotalAttempts = 0,
                                        WrongAnswers = new List<string>(),
                                        OptionDistribution = new Dictionary<string, int>(),
                                        OptionTexts = new Dictionary<string, string>()
                                    };
                                }

                                var stats = questionStatsDict[questionId];
                                // 收集正确答案选项（单选题/多选题）
                                if (string.IsNullOrEmpty(stats.CorrectOption) && (questionType == "single_choice" || questionType == "multiple_choice"))
                                {
                                    JToken rawCorrect = answer["correctAnswer"] ?? answer["answer"];
                                    if (rawCorrect != null && questionType == "single_choice")
                                    {
                                        int idx;
                                        if (int.TryParse(rawCorrect.ToString(), out idx))
                                        {
                                            stats.CorrectOption = ((char)(65 + idx)).ToString();
                                        }
                                    }
                                    else if (rawCorrect != null && questionType == "multiple_choice" && rawCorrect.Type == JTokenType.Array)
                                    {
                                        var correctKeys = new List<string>();
                                        foreach (var item in rawCorrect)
                                        {
                                            int idx;
                                            if (int.TryParse(item.ToString(), out idx))
                                            {
                                                correctKeys.Add(((char)(65 + idx)).ToString());
                                            }
                                        }
                                        stats.CorrectOption = string.Join(",", correctKeys);
                                    }
                                }
                                stats.TotalAttempts++;
                                if (isCorrect)
                                {
                                    stats.CorrectCount++;
                                }
                                else
                                {
                                    if (!string.IsNullOrEmpty(studentAnswer))
                                    {
                                        stats.WrongAnswers.Add(studentAnswer);
                                    }
                                }

                                // 收集选项分布数据
                                CollectOptionDistribution(stats, answer, questionType);

                                // 提取选项文本（只需提取一次）
                                if (stats.OptionTexts.Count == 0)
                                {
                                    CollectOptionTexts(stats, answer);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // 记录异常信息
                        System.Diagnostics.Trace.WriteLine("Error parsing adata: " + ex.Message);
                    }
                }

                DataRow row = dtStudentList.NewRow();
                // 添加Aid值
                row["Aid"] = dt.Rows[i].Table.Columns.Contains("Aid") && dt.Rows[i]["Aid"] != DBNull.Value ? dt.Rows[i]["Aid"] : DBNull.Value;
                // 添加Asid值
                row["Asid"] = dt.Rows[i].Table.Columns.Contains("Asid") && dt.Rows[i]["Asid"] != DBNull.Value ? dt.Rows[i]["Asid"] : DBNull.Value;
                row["Asname"] = name;
                row["Asnum"] = num;
                row["Ascore"] = score;
                row["Aspent"] = spent;
                row["WrongCount"] = wrongCount;
                // 添加Lid值
                row["Lid"] = dt.Rows[i].Table.Columns.Contains("Lid") && dt.Rows[i]["Lid"] != DBNull.Value ? dt.Rows[i]["Lid"] : DBNull.Value;
                // 添加Arev值
                row["Arev"] = dt.Rows[i].Table.Columns.Contains("Arev") && dt.Rows[i]["Arev"] != DBNull.Value ? Convert.ToBoolean(dt.Rows[i]["Arev"]) : false;
                dtStudentList.Rows.Add(row);

                string level = GetScoreLevel(score, CurrentExamScore);
                double accuracy = totalQuestions > 0 ? Math.Round((double)correctQuestions / totalQuestions * 100, 1) : 0;

                studentJsonList.Add(new
                {
                    name = name,
                    num = num,
                    score = score,
                    spent = spent,
                    level = level,
                    accuracy = accuracy,
                    wrongCount = wrongCount,
                    answers = answerDetails
                });

                double scoreRatio = CurrentExamScore > 0 ? (double)score / CurrentExamScore * 100 : 0;
                if (scoreRatio >= 90) ExcellentCount++;
                else if (scoreRatio >= 80) GoodCount++;
                else if (scoreRatio >= 60) PassCount++;
                else FailCount++;
            }

            avgScore = Persons > 0 ? allscore / Persons : 0;
            avgSpent = Persons > 0 ? allspent / Persons : 0;
        }

        RepeaterList.DataSource = dtStudentList;
        RepeaterList.DataBind();

        DataTable dtAnalysis = CreateAnalysisTable();
        DataTable dtHighError = CreateHighErrorTable();
        bool hasHighError = false;

        foreach (var stats in questionStatsDict.Values)
        {
            double accuracy = stats.TotalAttempts > 0 ? Math.Round((double)stats.CorrectCount / stats.TotalAttempts * 100, 2) : 0;
            double errorRate = Math.Round(100 - accuracy, 2);
            int wrongCount = stats.TotalAttempts - stats.CorrectCount;

            DataRow row = dtAnalysis.NewRow();
            row["QuestionId"] = stats.QuestionId;
            row["QuestionTitle"] = StripHtml(stats.QuestionTitle);
            row["QuestionType"] = stats.QuestionType;
            row["QuestionTypeText"] = stats.QuestionTypeText;
            row["CorrectCount"] = stats.CorrectCount;
            row["WrongCount"] = wrongCount;
            row["TotalAttempts"] = stats.TotalAttempts;
            row["Accuracy"] = accuracy;
            row["ErrorRate"] = errorRate;
            dtAnalysis.Rows.Add(row);

            if (errorRate >= 50)
            {
                hasHighError = true;
                string commonWrong = GetMostCommonWrongAnswer(stats.WrongAnswers);
                DataRow highRow = dtHighError.NewRow();
                highRow["QuestionTypeText"] = stats.QuestionTypeText;
                highRow["QuestionTitle"] = StripHtml(stats.QuestionTitle);
                highRow["ErrorRate"] = errorRate;
                highRow["CommonWrongAnswer"] = commonWrong;
                dtHighError.Rows.Add(highRow);
            }
        }

        dtAnalysis.DefaultView.Sort = "ErrorRate DESC";
        RepeaterAnalysis.DataSource = dtAnalysis.DefaultView.ToTable();
        RepeaterAnalysis.DataBind();

        dtHighError.DefaultView.Sort = "ErrorRate DESC";
        RepeaterHighError.DataSource = dtHighError.DefaultView.ToTable();
        RepeaterHighError.DataBind();

        LabelNoHighError.Visible = !hasHighError;
        LabelNoAbsent.Visible = (NoPersons == 0);

        // 为每个题目添加选项分布数据
        List<object> questionStatsList = new List<object>();
        
        // 按照错误率从高到低排序，与前端显示顺序一致
        var sortedStats = questionStatsDict.Values.OrderByDescending(s => CalculateErrorRate(s)).ToList();
        
        foreach (var stats in sortedStats)
        {
            // 确保所有选项都有数据（A, B, C, D）
            var optionData = new Dictionary<string, int> { { "A", 0 }, { "B", 0 }, { "C", 0 }, { "D", 0 } };
            
            // 更新实际数据
            foreach (var kvp in stats.OptionDistribution)
            {
                if (optionData.ContainsKey(kvp.Key))
                {
                    optionData[kvp.Key] = kvp.Value;
                }
            }
            
            questionStatsList.Add(new
            {
                questionId = stats.QuestionId,
                optionDistribution = optionData,
                optionTexts = stats.OptionTexts ?? new Dictionary<string, string>(),
                correctOption = stats.CorrectOption ?? ""
            });
        }
        
        // 将选项分布数据添加到学生JSON数据中
        StudentJsonData = JsonConvert.SerializeObject(new
        {
            students = studentJsonList,
            questionStats = questionStatsList
        });

        PageStatus = string.Format("最近刷新：{0}，班级共 {1} 人，已参与 {2} 人，未参与 {3} 人", 
            DateTime.Now.ToString("HH:mm:ss"), TotalStudents, Persons, NoPersons);
    }

    private void CollectOptionDistribution(QuestionStats stats, JObject answer, string questionType)
    {
        JToken userAnswer = answer["userAnswer"];
        if (userAnswer == null) return;

        if (questionType == "single_choice")
        {
            // 单选题
            int index = 0;
            if (int.TryParse(userAnswer.ToString(), out index))
            {
                string optionKey = ((char)(65 + index)).ToString();
                stats.OptionDistribution[optionKey] = stats.OptionDistribution.ContainsKey(optionKey) ? stats.OptionDistribution[optionKey] + 1 : 1;
            }
        }
        else if (questionType == "multiple_choice")
        {
            // 多选题
            if (userAnswer.Type == JTokenType.Array)
            {
                foreach (var item in userAnswer)
                {
                    int index = 0;
                    if (int.TryParse(item.ToString(), out index))
                    {
                        string optionKey = ((char)(65 + index)).ToString();
                        stats.OptionDistribution[optionKey] = stats.OptionDistribution.ContainsKey(optionKey) ? stats.OptionDistribution[optionKey] + 1 : 1;
                    }
                }
            }
        }
    }

    private void CollectOptionTexts(QuestionStats stats, JObject answer)
    {
        JToken options = answer["options"];
        if (options == null || options.Type != JTokenType.Array) return;

        JArray optionsArray = (JArray)options;
        for (int i = 0; i < optionsArray.Count; i++)
        {
            string optionKey = ((char)(65 + i)).ToString();
            string optionText = optionsArray[i] != null ? optionsArray[i].ToString() : "";
            stats.OptionTexts[optionKey] = optionText;
        }
    }

    private double CalculateErrorRate(QuestionStats stats)
    {
        return stats.TotalAttempts > 0 ? 100 - (double)stats.CorrectCount / stats.TotalAttempts * 100 : 0;
    }

    private DataTable CreateStudentListTable()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("Aid", typeof(int));
        dt.Columns.Add("Asid", typeof(int));
        dt.Columns.Add("Asname", typeof(string));
        dt.Columns.Add("Asnum", typeof(string));
        dt.Columns.Add("Ascore", typeof(int));
        dt.Columns.Add("Aspent", typeof(int));
        dt.Columns.Add("WrongCount", typeof(int));
        dt.Columns.Add("Lid", typeof(int));
        dt.Columns.Add("Arev", typeof(bool));
        return dt;
    }

    private DataTable CreateAnalysisTable()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("QuestionId", typeof(string));
        dt.Columns.Add("QuestionTitle", typeof(string));
        dt.Columns.Add("QuestionType", typeof(string));
        dt.Columns.Add("QuestionTypeText", typeof(string));
        dt.Columns.Add("CorrectCount", typeof(int));
        dt.Columns.Add("WrongCount", typeof(int));
        dt.Columns.Add("TotalAttempts", typeof(int));
        dt.Columns.Add("Accuracy", typeof(double));
        dt.Columns.Add("ErrorRate", typeof(double));
        return dt;
    }

    private DataTable CreateHighErrorTable()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("QuestionTypeText", typeof(string));
        dt.Columns.Add("QuestionTitle", typeof(string));
        dt.Columns.Add("ErrorRate", typeof(double));
        dt.Columns.Add("CommonWrongAnswer", typeof(string));
        return dt;
    }

    private bool GetIsCorrect(JObject answer)
    {
        JToken isCorrectToken = answer["isCorrect"];
        if (isCorrectToken == null) return false;

        if (isCorrectToken.Type == JTokenType.Boolean)
        {
            return (bool)isCorrectToken;
        }
        else if (isCorrectToken.ToString() != "")
        {
            bool result;
            bool.TryParse(isCorrectToken.ToString(), out result);
            return result;
        }
        return false;
    }

    private string GetStudentAnswer(JObject answer, string questionType)
    {
        try
        {
            JToken userAnswerText = answer["userAnswerText"];
            if (userAnswerText != null && !string.IsNullOrEmpty(userAnswerText.ToString()))
            {
                return userAnswerText.ToString();
            }

            JToken userAnswer = answer["userAnswer"];
            if (userAnswer == null) return "";

            switch (questionType)
            {
                case "single_choice":
                    return GetSingleChoiceAnswer(userAnswer, answer);
                case "multiple_choice":
                    return GetMultipleChoiceAnswer(userAnswer, answer);
                case "true_false":
                    return userAnswer.ToString().ToLower() == "true" ? "正确" : "错误";
                case "fill_blank":
                    return userAnswer.Type == JTokenType.Array ? string.Join(" | ", userAnswer.ToObject<string[]>()) : userAnswer.ToString();
                case "matching":
                    return "连线题";
                case "sort_question":
                    return "排序题";
                default:
                    return userAnswer.ToString();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.WriteLine("Error getting student answer: " + ex.Message);
            return "";
        }
    }

    private string GetCorrectAnswer(JObject answer, string questionType)
    {
        try
        {
            JToken correctAnswerText = answer["correctAnswerText"];
            if (correctAnswerText != null && !string.IsNullOrEmpty(correctAnswerText.ToString()))
            {
                return correctAnswerText.ToString();
            }

            JToken correctAns = answer["correctAnswer"] ?? answer["answer"];
            if (correctAns == null) return "";

            switch (questionType)
            {
                case "single_choice":
                    return GetSingleChoiceAnswer(correctAns, answer);
                case "multiple_choice":
                    return GetMultipleChoiceAnswer(correctAns, answer);
                case "true_false":
                    return correctAns.ToString().ToLower() == "true" ? "正确" : "错误";
                default:
                    return correctAns.ToString();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.WriteLine("Error getting correct answer: " + ex.Message);
            return "";
        }
    }

    private string GetSingleChoiceAnswer(JToken answerToken, JObject answer)
    {
        int index = 0;
        if (int.TryParse(answerToken.ToString(), out index))
        {
            JToken options = answer["options"];
            if (options != null && options.Type == JTokenType.Array && ((JArray)options).Count > index)
            {
                string option = options[index].ToString();
                return string.Format("{0}. {1}", ((char)(65 + index)), option);
            }
            return string.Format("{0}", ((char)(65 + index)));
        }
        return answerToken.ToString();
    }

    private string GetMultipleChoiceAnswer(JToken answerToken, JObject answer)
    {
        if (answerToken.Type != JTokenType.Array) return answerToken.ToString();

        JToken options = answer["options"];
        List<string> formattedAnswers = new List<string>();
        foreach (var item in answerToken)
        {
            int index = 0;
            if (int.TryParse(item.ToString(), out index))
            {
                if (options != null && options.Type == JTokenType.Array && ((JArray)options).Count > index)
                {
                    string option = options[index].ToString();
                    formattedAnswers.Add(string.Format("{0}. {1}", ((char)(65 + index)), option));
                }
                else
                {
                    formattedAnswers.Add(string.Format("{0}", ((char)(65 + index))));
                }
            }
            else
            {
                formattedAnswers.Add(item.ToString());
            }
        }
        return string.Join("、", formattedAnswers);
    }

    private string GetMostCommonWrongAnswer(List<string> wrongAnswers)
    {
        if (wrongAnswers == null || wrongAnswers.Count == 0)
            return "-";

        Dictionary<string, int> counts = new Dictionary<string, int>();
        foreach (var ans in wrongAnswers)
        {
            if (string.IsNullOrEmpty(ans)) continue;
            string key = ans.Length > 30 ? ans.Substring(0, 30) + "..." : ans;
            if (counts.ContainsKey(key))
                counts[key]++;
            else
                counts[key] = 1;
        }

        string mostCommon = "";
        int maxCount = 0;
        foreach (var kvp in counts)
        {
            if (kvp.Value > maxCount)
            {
                maxCount = kvp.Value;
                mostCommon = kvp.Key;
            }
        }

        return string.IsNullOrEmpty(mostCommon) ? "-" : mostCommon + " (" + maxCount + "人)";
    }

    private string StripHtml(string html)
    {
        if (string.IsNullOrEmpty(html)) return "";
        string result = System.Text.RegularExpressions.Regex.Replace(html, "<.*?>", "");
        result = System.Text.RegularExpressions.Regex.Replace(result, "&nbsp;", " ");
        result = System.Text.RegularExpressions.Regex.Replace(result, "&lt;", "<");
        result = System.Text.RegularExpressions.Regex.Replace(result, "&gt;", ">");
        result = System.Text.RegularExpressions.Regex.Replace(result, "&amp;", "&");
        if (result.Length > 80)
            result = result.Substring(0, 80) + "...";
        return result.Trim();
    }

    protected string GetShortTitle(string title)
    {
        if (string.IsNullOrEmpty(title)) return "";
        string result = StripHtml(title);
        if (result.Length > 60)
            return result.Substring(0, 60) + "...";
        return result;
    }

    protected string GetScoreClass(object scoreObj, int totalScore)
    {
        int score = 0;
        int.TryParse(scoreObj.ToString(), out score);
        double ratio = totalScore > 0 ? (double)score / totalScore * 100 : 0;
        if (ratio >= 90) return "excellent";
        if (ratio >= 80) return "good";
        if (ratio >= 60) return "pass";
        return "fail";
    }

    protected string GetScoreLevel(object scoreObj, int totalScore)
    {
        int score = 0;
        int.TryParse(scoreObj.ToString(), out score);
        double ratio = totalScore > 0 ? (double)score / totalScore * 100 : 0;
        if (ratio >= 90) return "优秀";
        if (ratio >= 80) return "良好";
        if (ratio >= 60) return "及格";
        return "不及格";
    }

    protected string GetAccuracyClass(object accuracyObj)
    {
        double accuracy = 0;
        double.TryParse(accuracyObj.ToString(), out accuracy);
        if (accuracy >= 70) return "high";
        if (accuracy >= 40) return "medium";
        return "low";
    }

    protected string GetBarHeight(int count)
    {
        if (Persons == 0) return "0";
        int height = (int)Math.Round((double)count / Persons * 100);
        return Math.Max(height, 5).ToString();
    }

    private string GetQuestionTypeText(string type)
    {
        if (string.IsNullOrEmpty(type)) return "未知题型";

        switch (type.ToLower())
        {
            case "single_choice":
                return "单选题";
            case "multiple_choice":
                return "多选题";
            case "fill_blank":
                return "填空题";
            case "true_false":
                return "判断题";
            case "matching":
                return "连线题";
            case "sort_question":
                return "排序题";
            case "table_question":
                return "表格题";
            case "short_answer":
                return "简答题";
            default:
                return "未知题型";
        }
    }

    protected string GetSnumLastTwo(object snum)
    {
        if (snum == null || snum == DBNull.Value) return "--";
        string s = snum.ToString();
        if (s.Length >= 2)
            return s.Substring(s.Length - 2);
        return s;
    }

    private class QuestionStats
    {
        public string QuestionId { get; set; }
        public string QuestionTitle { get; set; }
        public string QuestionType { get; set; }
        public string QuestionTypeText { get; set; }
        public int CorrectCount { get; set; }
        public int TotalAttempts { get; set; }
        public List<string> WrongAnswers { get; set; }
        public Dictionary<string, int> OptionDistribution { get; set; }
        public Dictionary<string, string> OptionTexts { get; set; }
        public string CorrectOption { get; set; }
    }
    protected string ShowDeleteLink(object aid, object eid, object asid)
    {
        bool isTeacher = LearnSite.Common.CookieHelp.IsTeacherLogin();
        if (!isTeacher)
        {
            return "";
        }
        else
        {
            int aidInt = Convert.ToInt32(aid);
            int eidInt = !string.IsNullOrEmpty(SelectedEid) ? Int32.Parse(SelectedEid) : Convert.ToInt32(eid);
            int asidInt = Convert.ToInt32(asid);
            return string.Format("<a href=\"analysisdel.aspx?aid={0}&eid={1}&sid={2}\" class=\"view-detail\" style=\"color: #ef4444;\" onclick=\"return confirm('确定要删除这条答题记录吗？');\">删除</a>", aidInt, eidInt, asidInt);
        }
    }
}