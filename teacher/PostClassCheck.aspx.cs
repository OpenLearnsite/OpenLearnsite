using System;
using System.Data;
using System.Web;
using System.Data.SqlClient;
using System.Collections.Generic;
using LearnSite.Model;
using LearnSite.BLL;
using LearnSite.DAL;
using LearnSite.DBUtility;

public partial class Teacher_PostClassCheck : System.Web.UI.Page
{
    protected LearnSite.Model.TeaCook tcook = new LearnSite.Model.TeaCook();
    protected int CurrentGrade = 0;
    protected int CurrentClass = 0;
    protected bool HasCurrentClass = false;
    protected DataTable SeatTable = null;

    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        
        if (!IsPostBack)
        {
            LoadCurrentTeachingClass();
            LoadSeatTable();
        }
        else
        {
            if (Request.Form["action"] == "updateScore")
            {
                HandleScoreUpdate();
            }
        }
    }

    protected void LoadCurrentTeachingClass()
    {
        LearnSite.BLL.Room roomBll = new LearnSite.BLL.Room();
        DataTable dt = roomBll.GetCurrentTeachingClass(tcook.Hid);
        
        if (dt != null && dt.Rows.Count > 0)
        {
            CurrentGrade = Convert.ToInt32(dt.Rows[0]["Rgrade"]);
            CurrentClass = Convert.ToInt32(dt.Rows[0]["Rclass"]);
            HasCurrentClass = true;
        }
    }

    protected void LoadSeatTable()
    {
        if (!HasCurrentClass)
        {
            SeatTable = new DataTable();
            SeatTable.Columns.Add("Pmachine", typeof(string));
            SeatTable.Columns.Add("Snum", typeof(string));
            SeatTable.Columns.Add("Sname", typeof(string));
            SeatTable.Columns.Add("Qid", typeof(int));
            SeatTable.Columns.Add("Qattitude", typeof(int));
            return;
        }

        LearnSite.DAL.Signin signinDal = new LearnSite.DAL.Signin();

        DataTable signinDt = signinDal.GetList("Qgrade=" + CurrentGrade + " AND Qclass=" + CurrentClass + " AND Qdate >= CAST(GETDATE() AS DATE)").Tables[0];
        
        DataTable allComputers = new DataTable();
        allComputers.Columns.Add("Pmachine", typeof(string));

        for (int i = 1; i <= 40; i++)
        {
            DataRow row = allComputers.NewRow();
            row["Pmachine"] = i.ToString();
            allComputers.Rows.Add(row);
        }

        SeatTable = new DataTable();
        SeatTable.Columns.Add("Pmachine", typeof(string));
        SeatTable.Columns.Add("Snum", typeof(string));
        SeatTable.Columns.Add("Sname", typeof(string));
        SeatTable.Columns.Add("Qid", typeof(int));
        SeatTable.Columns.Add("Qattitude", typeof(int));

        foreach (DataRow compRow in allComputers.Rows)
        {
            string pmachine = compRow["Pmachine"].ToString();
            DataRow[] signinRows = signinDt.Select("Qmachine='" + pmachine + "'");
            
            DataRow seatRow = SeatTable.NewRow();
            seatRow["Pmachine"] = pmachine;
            
            if (signinRows.Length > 0)
            {
                seatRow["Snum"] = signinRows[0]["Qnum"].ToString();
                seatRow["Sname"] = signinRows[0]["Qname"].ToString();
                seatRow["Qid"] = Convert.ToInt32(signinRows[0]["Qid"]);
                seatRow["Qattitude"] = signinRows[0]["Qattitude"] != DBNull.Value ? Convert.ToInt32(signinRows[0]["Qattitude"]) : 0;
            }
            else
            {
                seatRow["Snum"] = "";
                seatRow["Sname"] = "";
                seatRow["Qid"] = 0;
                seatRow["Qattitude"] = 0;
            }
            
            SeatTable.Rows.Add(seatRow);
        }

        SeatTable.DefaultView.Sort = "Pmachine ASC";
        SeatTable = SeatTable.DefaultView.ToTable();
    }

    protected void HandleScoreUpdate()
    {
        string selectedSeats = Request.Form["selectedSeats"];
        string reason = Request.Form["reason"];
        string customReason = Request.Form["customReason"];
        
        string scoreStr = Request.Form["score"];
        int score = 0;
        if (!int.TryParse(scoreStr, out score))
        {
            Response.Write("<script>alert('请选择评分类型或输入分值！');window.location.href='PostClassCheck.aspx';</script>");
            Response.End();
            return;
        }
        
        string finalReason = string.IsNullOrEmpty(customReason) ? reason : customReason;
        
        if (string.IsNullOrEmpty(selectedSeats))
        {
            Response.Write("<script>alert('请选择学生！');window.location.href='PostClassCheck.aspx';</script>");
            Response.End();
            return;
        }
        
        if (string.IsNullOrEmpty(finalReason))
        {
            Response.Write("<script>alert('请填写理由！');window.location.href='PostClassCheck.aspx';</script>");
            Response.End();
            return;
        }
        
        if (score == 0)
        {
            Response.Write("<script>alert('分值不能为0！');window.location.href='PostClassCheck.aspx';</script>");
            Response.End();
            return;
        }

        string[] seatArray = selectedSeats.Split(',');
        List<int> qidList = new List<int>();
        
        foreach (string seat in seatArray)
        {
            string[] parts = seat.Split('|');
            if (parts.Length >= 3)
            {
                int qid = 0;
                if (int.TryParse(parts[2], out qid) && qid > 0)
                {
                    qidList.Add(qid);
                }
            }
        }

        if (qidList.Count == 0)
        {
            Response.Write("<script>alert('请选择学生！');window.location.href='PostClassCheck.aspx';</script>");
            Response.End();
            return;
        }

        int successCount = 0;
        LearnSite.BLL.Signin signinBll = new LearnSite.BLL.Signin();

        if (score > 0)
        {
            successCount = signinBll.SelectedAddAttitudeScore(qidList, score, finalReason);
        }
        else
        {
            successCount = signinBll.SelectedSubAttitudeScore(qidList, Math.Abs(score), finalReason);
        }

        int failCount = qidList.Count - successCount;
        string message = string.Format("操作完成！成功 {0} 人，失败 {1} 人。", successCount, failCount);
        Response.Write("<script>alert('" + message + "');window.location.href='PostClassCheck.aspx';</script>");
        Response.End();
    }
}