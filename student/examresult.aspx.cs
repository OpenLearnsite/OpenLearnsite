using System;
using LearnSite.Model;
using LearnSite.BLL;

public partial class student_examresult : System.Web.UI.Page
{
    protected Cook cook = new Cook();
    protected int ExamId { get; set; }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!cook.IsExist())
        {
            Response.Redirect("~/index.aspx");
            return;
        }

        int examId;
        if (!int.TryParse(Request.QueryString["examId"], out examId))
        {
            Response.Redirect("~/student/examlist.aspx");
            return;
        }

        ExamId = examId;

        if (!IsPostBack)
        {
            LoadResult(examId);
        }
    }

    private void LoadResult(int examId)
    {
        // 获取答卷
        var answerBll = new LearnSite.BLL.ExamAnswer();
        var answer = answerBll.GetAnswerByExamAndStudent(examId, cook.Sid.ToString());

        if (answer == null || answer.Status == 0)
        {
            Response.Redirect("~/student/examlist.aspx");
            return;
        }

        // 获取考试信息
        var examBll = new LearnSite.BLL.Exam();
        var exam = examBll.GetExamById(examId);
        if (exam != null)
        {
            ltlExamName.Text = exam.ExamName;
        }

        // 获取试卷信息
        var paperBll = new LearnSite.BLL.ExamPaper();
        var paper = paperBll.GetPaperById(answer.PaperId);
        decimal totalScore = 100;
        decimal passScore = 60;
        if (paper != null)
        {
            totalScore = paper.TotalScore;
            passScore = paper.PassScore;
        }

        ltlTotalScore.Text = totalScore.ToString();
        ltlScore.Text = answer.TotalScore.ToString("0.0");

        // 及格状态
        bool isPassed = answer.TotalScore >= passScore;
        scoreDiv.Attributes["class"] = "score " + (isPassed ? "pass" : "fail");
        lblStatus.Text = isPassed ? "及格" : "不及格";
        lblStatus.CssClass = "status " + (isPassed ? "pass" : "fail");

        // 统计
        ltlObjectiveScore.Text = answer.ObjectiveScore.ToString("0.0");
        ltlSubjectiveScore.Text = (answer.SubjectiveScore ?? 0).ToString("0.0");
        ltlDuration.Text = FormatDuration(answer.Duration);
        ltlSubmitTime.Text = answer.SubmitTime != null ? string.Format("{0:yyyy-MM-dd HH:mm:ss}", answer.SubmitTime) : "-";

        // 统计正确/错误
        int correct = 0, wrong = 0;
        if (!string.IsNullOrEmpty(answer.ScoreDetails))
        {
            var details = Newtonsoft.Json.JsonConvert.DeserializeObject<System.Collections.Generic.List<ScoreDetail>>(answer.ScoreDetails);
            foreach (var d in details)
            {
                if (d.Score >= d.MaxScore) correct++;
                else if (d.Score == 0) wrong++;
            }
        }
        ltlCorrect.Text = correct.ToString();
        ltlWrong.Text = wrong.ToString();

        // 排名 - 仅教师模拟学生可见
        bool isSimiStu = cook.IsSimiStu();
        if (isSimiStu)
        {
            var resultBll = new LearnSite.DAL.ExamResult();
            var results = resultBll.GetResultList(examId);
            int rank = 1;
            foreach (var r in results)
            {
                if (r.StudentId == cook.Sid.ToString())
                {
                    ltlRank.Text = rank.ToString();
                    break;
                }
                rank++;
            }
            pnlRank.Visible = true;
            pnlClassStats.Visible = true;
            
            var classStats = GetClassStats(examId, answer.TotalScore);
            ltlClassAvg.Text = classStats.AvgScore.ToString("0.0");
            ltlClassMax.Text = classStats.MaxScore.ToString("0.0");
            ltlClassMin.Text = classStats.MinScore.ToString("0.0");
            ltlClassCount.Text = classStats.TotalCount.ToString();
        }
        else
        {
            pnlRank.Visible = false;
            pnlClassStats.Visible = false;
            ltlRank.Text = "-";
        }
    }

    private string FormatDuration(int seconds)
    {
        int mins = seconds / 60;
        int secs = seconds % 60;
        return string.Format("{0}分{1}秒", mins, secs);
    }

    private ClassStats GetClassStats(int examId, decimal myScore)
    {
        var resultBll = new LearnSite.DAL.ExamResult();
        var results = resultBll.GetResultList(examId);
        
        if (results == null || results.Count == 0)
            return new ClassStats { AvgScore = myScore, MaxScore = myScore, MinScore = myScore, TotalCount = 1 };
        
        decimal total = 0;
        decimal max = decimal.MinValue;
        decimal min = decimal.MaxValue;
        
        foreach (var r in results)
        {
            total += r.TotalScore;
            if (r.TotalScore > max) max = r.TotalScore;
            if (r.TotalScore < min) min = r.TotalScore;
        }
        
        return new ClassStats
        {
            AvgScore = total / results.Count,
            MaxScore = max,
            MinScore = min,
            TotalCount = results.Count
        };
    }

    private class ClassStats
    {
        public decimal AvgScore { get; set; }
        public decimal MaxScore { get; set; }
        public decimal MinScore { get; set; }
        public int TotalCount { get; set; }
    }
}
