using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using LearnSite.BLL;
using LearnSite.Model;

public partial class exam_examdashboard : System.Web.UI.Page
{
    public string ExamTrendData { get; set; }
    public string ScoreDistributionData { get; set; }
    protected TeaCook tcook = new TeaCook();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadStatistics();
            BindRecentExams();
            BindRealtimeAnswers();
            LoadChartsData();
        }
    }

    private void LoadStatistics()
    {
        var examBll = new LearnSite.BLL.Exam();
        var answerBll = new LearnSite.BLL.ExamAnswer();

        var exams = examBll.GetExamList(tcook.Hid.ToString(), -1);
        var answers = answerBll.GetAllAnswers();

        int totalExams = exams.Count;
        int completedExams = exams.Count(e => e.Status == 3 || e.Status == 4);
        int activeExams = exams.Count(e => e.Status == 2);

        ltlTotalExams.Text = totalExams.ToString();
        ltlCompletedExams.Text = completedExams.ToString();
        ltlActiveExams.Text = activeExams.ToString();

        int totalStudents = answers.Select(a => a.StudentId).Distinct().Count();
        ltlTotalStudents.Text = totalStudents.ToString();

        var scoredAnswers = answers.Where(a => a.Status > 0 && a.TotalScore > 0).ToList();
        if (scoredAnswers.Count > 0)
        {
            decimal avgScore = Math.Round(scoredAnswers.Average(a => a.TotalScore), 1);
            int passedCount = scoredAnswers.Count(a => a.TotalScore >= 60);
            decimal passRate = Math.Round((decimal)passedCount / scoredAnswers.Count * 100, 1);

            ltlAvgScore.Text = avgScore.ToString();
            ltlPassRate.Text = passRate.ToString();
        }
        else
        {
            ltlAvgScore.Text = "0";
            ltlPassRate.Text = "0";
        }
    }

    private void BindRecentExams()
    {
        var examBll = new LearnSite.BLL.Exam();
        var answerBll = new LearnSite.BLL.ExamAnswer();

        var exams = examBll.GetExamList(tcook.Hid.ToString(), -1);
        exams.Sort((a, b) => b.StartTime.CompareTo(a.StartTime));

        var recentExams = exams.Take(10).Select(e => new
        {
            ExamId = e.ExamId,
            ExamName = e.ExamName,
            StartTime = e.StartTime,
            Status = e.Status,
            ParticipantCount = answerBll.GetAnswerList(e.ExamId).Count,
            AvgScore = CalculateExamAvgScore(e.ExamId)
        }).ToList();

        rptRecentExams.DataSource = recentExams;
        rptRecentExams.DataBind();
    }

    private decimal CalculateExamAvgScore(int examId)
    {
        var answerBll = new LearnSite.BLL.ExamAnswer();
        var answers = answerBll.GetAnswerList(examId);
        var scoredAnswers = answers.Where(a => a.Status > 0 && a.TotalScore > 0).ToList();
        
        if (scoredAnswers.Count > 0)
        {
            return Math.Round(scoredAnswers.Average(a => a.TotalScore), 1);
        }
        return 0;
    }

    private void BindRealtimeAnswers()
    {
        var answerBll = new LearnSite.BLL.ExamAnswer();
        var examBll = new LearnSite.BLL.Exam();

        var answers = answerBll.GetAllAnswers();
        var recentAnswers = answers
            .Where(a => a.Status <= 1)
            .OrderByDescending(a => a.StartTime)
            .Take(10)
            .Select(a =>
            {
                var exam = examBll.GetExamById(a.ExamId);
                int progress = CalculateProgress(a.Answers);
                string examName = exam != null ? exam.ExamName : "-";
                string className = string.IsNullOrEmpty(a.ClassName) ? "-" : a.ClassName;
                return new
                {
                    StudentName = a.StudentName,
                    ClassName = className,
                    ExamName = examName,
                    Progress = progress,
                    Duration = a.Duration,
                    Status = a.Status
                };
            })
            .ToList();

        rptRealtimeAnswers.DataSource = recentAnswers;
        rptRealtimeAnswers.DataBind();
    }

    private int CalculateProgress(string answerJson)
    {
        if (string.IsNullOrEmpty(answerJson)) return 0;
        try
        {
            dynamic json = new System.Web.Script.Serialization.JavaScriptSerializer().DeserializeObject(answerJson);
            if (json is Dictionary<string, object>)
            {
                var dict = json as Dictionary<string, object>;
                int answered = dict.Count;
                return answered > 0 ? Math.Min(100, answered * 20) : 0;
            }
        }
        catch { }
        return 0;
    }

    private void LoadChartsData()
    {
        var answerBll = new LearnSite.BLL.ExamAnswer();
        var answers = answerBll.GetAllAnswers();

        var last7Days = Enumerable.Range(0, 7)
            .Select(i => DateTime.Now.Date.AddDays(-i))
            .Reverse()
            .ToList();

        var examTrend = last7Days.Select(date =>
        {
            return answers.Count(a => a.StartTime.Date == date);
        }).ToList();
        ExamTrendData = string.Join(",", examTrend);

        var scoredAnswers = answers.Where(a => a.Status > 0 && a.TotalScore > 0).ToList();
        var scoreRanges = new[] { 0, 60, 70, 80, 90, 101 };
        var scoreDistribution = new List<int>();

        for (int i = 0; i < scoreRanges.Length - 1; i++)
        {
            int min = scoreRanges[i];
            int max = scoreRanges[i + 1];
            int count = scoredAnswers.Count(a => a.TotalScore >= min && a.TotalScore < max);
            scoreDistribution.Add(count);
        }
        ScoreDistributionData = string.Join(",", scoreDistribution);
    }

    protected string GetStatusText(object status)
    {
        switch ((int)status)
        {
            case 0: return "未发布";
            case 1: return "已发布";
            case 2: return "进行中";
            case 3: return "已结束";
            case 4: return "已归档";
            default: return "未知";
        }
    }

    protected string FormatDuration(object duration)
    {
        int minutes = Convert.ToInt32(duration);
        int hours = minutes / 60;
        int mins = minutes % 60;
        if (hours > 0)
        {
            return string.Format("{0}小时{1}分钟", hours, mins);
        }
        return string.Format("{0}分钟", mins);
    }
}
