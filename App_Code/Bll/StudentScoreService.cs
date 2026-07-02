using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using LearnSite.DBUtility;

namespace LearnSite.BLL
{
    public class StudentScoreService
    {
        public LearnSite.Model.ScoreWeightConfig GetCurrentWeightConfig()
        {
            try
            {
                ScoreConfig scoreConfigBll = new ScoreConfig();
                return scoreConfigBll.GetCurrentConfig();
            }
            catch
            {
                LearnSite.Model.ScoreWeightConfig defaultConfig = new LearnSite.Model.ScoreWeightConfig();
                defaultConfig.AttitudeWeight = 0.3m;
                defaultConfig.WorkWeight = 0.4m;
                defaultConfig.ExamWeight = 0.2m;
                defaultConfig.SignInWeight = 0.1m;
                return defaultConfig;
            }
        }

        public int GetComprehensiveScore(string studentNum)
        {
            try
            {
                double attitudeScore = GetAttitudeScore(studentNum);
                double workScore = GetWorkScore(studentNum);
                double examScore = GetExamScore(studentNum);
                double signInScore = GetSignInScore(studentNum);

                LearnSite.Model.ScoreWeightConfig config = GetCurrentWeightConfig();
                
                double comprehensiveScore = 0;
                
                if (config.CalculateType == "cumulative")
                {
                    comprehensiveScore = attitudeScore + workScore + examScore + signInScore;
                }
                else
                {
                    comprehensiveScore = attitudeScore * (double)config.AttitudeWeight + 
                                       workScore * (double)config.WorkWeight + 
                                       examScore * (double)config.ExamWeight + 
                                       signInScore * (double)config.SignInWeight;
                }
                
                return (int)Math.Round(comprehensiveScore);
            }
            catch (Exception ex)
            {
                Console.WriteLine("计算综合得分时出错: " + ex.Message);
                return 0;
            }
        }
        
        public double GetAttitudeScore(string studentNum)
        {
            try
            {
                string sql = @"SELECT ISNULL(AVG(CAST(Qattitude AS DECIMAL(10,2))), 0) AS AvgAttitude
                               FROM Signin 
                               WHERE Qnum = @StudentNum 
                               AND Qdate >= DATEADD(DAY, -30, GETDATE())";
                
                SqlParameter[] parameters = {
                    new SqlParameter("@StudentNum", SqlDbType.NVarChar, 50)
                };
                parameters[0].Value = studentNum;
                
                object result = DbHelperSQL.GetSingle(sql, parameters);
                if (result != null && result != DBNull.Value)
                {
                    double avgAttitude = Convert.ToDouble(result);
                    return avgAttitude;
                }
                return 50;
            }
            catch (Exception ex)
            {
                Console.WriteLine("获取表现分时出错: " + ex.Message);
                return 50;
            }
        }
        
        public double GetWorkScore(string studentNum)
        {
            try
            {
                string sql = @"SELECT ISNULL(AVG(CAST(Wscore AS DECIMAL(10,2))), 0) AS AvgWorkScore
                               FROM Works 
                               WHERE Wnum = @StudentNum 
                               AND Wdate >= DATEADD(DAY, -30, GETDATE())
                               AND Wscore > 0";
                
                SqlParameter[] parameters = {
                    new SqlParameter("@StudentNum", SqlDbType.NVarChar, 50)
                };
                parameters[0].Value = studentNum;
                
                object result = DbHelperSQL.GetSingle(sql, parameters);
                if (result != null && result != DBNull.Value)
                {
                    return Convert.ToDouble(result);
                }
                return 50;
            }
            catch (Exception ex)
            {
                Console.WriteLine("获取作业分时出错: " + ex.Message);
                return 50;
            }
        }
        
        public double GetExamScore(string studentNum)
        {
            try
            {
                string sql = @"SELECT ISNULL(AVG(CAST(TotalScore AS DECIMAL(10,2))), 0) AS AvgExamScore
                               FROM ExamResult
                               WHERE StudentId = @StudentNum
                               AND SubmitTime >= DATEADD(DAY, -30, GETDATE())
                               AND TotalScore > 0";
                
                SqlParameter[] parameters = {
                    new SqlParameter("@StudentNum", SqlDbType.NVarChar, 50)
                };
                parameters[0].Value = studentNum;
                
                object result = DbHelperSQL.GetSingle(sql, parameters);
                if (result != null && result != DBNull.Value)
                {
                    return Convert.ToDouble(result);
                }
                return 50;
            }
            catch (Exception ex)
            {
                Console.WriteLine("获取测验分时出错: " + ex.Message);
                return 50;
            }
        }
        
        public double GetSignInScore(string studentNum)
        {
            try
            {
                string sql = @"SELECT 
                                COUNT(*) AS TotalDays,
                                ISNULL(SUM(CASE WHEN s.Qnum IS NOT NULL THEN 1 ELSE 0 END), 0) AS SignInDays
                               FROM (
                                   SELECT DISTINCT CAST(Qdate AS DATE) AS Qdate
                                   FROM Signin 
                                   WHERE Qgrade = (SELECT Sgrade FROM Students WHERE Snum = @StudentNum)
                                   AND Qclass = (SELECT Sclass FROM Students WHERE Snum = @StudentNum)
                                   AND Qdate >= DATEADD(DAY, -30, GETDATE())
                               ) AS Dates
                               LEFT JOIN Signin s ON CAST(s.Qdate AS DATE) = Dates.Qdate AND s.Qnum = @StudentNum";
                
                SqlParameter[] parameters = {
                    new SqlParameter("@StudentNum", SqlDbType.NVarChar, 50)
                };
                parameters[0].Value = studentNum;
                
                DataSet ds = DbHelperSQL.Query(sql, parameters);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    object totalObj = ds.Tables[0].Rows[0]["TotalDays"];
                    object signObj = ds.Tables[0].Rows[0]["SignInDays"];
                    int totalDays = (totalObj == DBNull.Value || totalObj == null) ? 0 : Convert.ToInt32(totalObj);
                    int signInDays = (signObj == DBNull.Value || signObj == null) ? 0 : Convert.ToInt32(signObj);
                    
                    if (totalDays > 0)
                    {
                        return (double)signInDays / totalDays * 100;
                    }
                }
                return 50;
            }
            catch (Exception ex)
            {
                Console.WriteLine("获取签到分时出错: " + ex.Message);
                return 50;
            }
        }
        
        public Dictionary<string, double> GetScoreDetails(string studentNum)
        {
            Dictionary<string, double> details = new Dictionary<string, double>();
            
            details["AttitudeScore"] = GetAttitudeScore(studentNum);
            details["WorkScore"] = GetWorkScore(studentNum);
            details["ExamScore"] = GetExamScore(studentNum);
            details["SignInScore"] = GetSignInScore(studentNum);
            details["ComprehensiveScore"] = GetComprehensiveScore(studentNum);
            
            return details;
        }
        
        public bool CanAccessResource(string studentNum, int requiredScore)
        {
            int comprehensiveScore = GetComprehensiveScore(studentNum);
            return comprehensiveScore >= requiredScore;
        }
    }
}