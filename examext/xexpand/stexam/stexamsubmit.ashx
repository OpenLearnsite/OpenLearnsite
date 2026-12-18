<%@ WebHandler Language="C#" Class="Qulistsaveone" %>
using System;
using System.Web;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public class Qulistsaveone : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        //题库试卷（exsource=1）：学生作答由服务端 ExamGrader 判分，与原旧试卷 T-SQL 判分逻辑分离
        if ((context.Request["mode"] ?? "") == "bank") { BankSubmit(context); return; }

        string json = "{\"Stat\":\"nlogin\"}";  //默认未登录
        if (LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
            string mySnum = cook.Snum;  //学生登录账号
            string stsum = context.Request["stsum"].ToString().Trim();
            if (mySnum.Trim() != stsum)
            {
                json = "{\"Stat\":\"invalidlogin\"}";
                context.Response.Write(json);
                return;
            }
            string ConnString = ConfigurationManager.ConnectionStrings["SqlServer"].ConnectionString;
            SqlConnection conn = new SqlConnection(ConnString);
            string examid = context.Request["examid"];
            string examcj = context.Request["cj"];
            //int testcj = Int16.Parse(examcj);  //成绩后台重批改？             
            string examansw = context.Request["examansw"]; // 1,A|2,B
                                                           //string[] examarr = examansw.Split('|');

            conn.Open();
            string sqlstr = "";
            //1、保存exam成绩（首次或重刷） 2、保存各题数据 //表附加在LS中，无法确保使用存储过程
            sqlstr = @"
    DECLARE @tball TABLE(stid int,xztquid int,oks int,ers int, asels int,bsels int,csels int,dsels int)
    DECLARE @temp varchar(10)
    DECLARE @nowid int
    DECLARE @okxz Nchar(4)  DECLARE @stxz Nchar(4)
    DECLARE @qus int        DECLARE @oks int    DECLARE @tcj int
    DECLARE @eca int        DECLARE @ecb int

    DECLARE @tmpansw Nchar(600)
    SET @tmpansw=@examansw
    WHILE charindex('|',@tmpansw)>0
    BEGIN
	    SET @temp=SUBSTRING(@tmpansw,1,CHARINDEX('|',@tmpansw)-1)
	    SET @nowid=SUBSTRING(@temp,1,CHARINDEX(',',@temp)-1)
	    SET @stxz=STUFF(@temp,1,CHARINDEX(',',@temp),'')
	    SELECT @okxz=xztansw FROM xztquesdb WHERE xztid=@nowid
	    INSERT INTO @tball (stid,xztquid,oks,ers,asels,bsels,csels,dsels) 
	    VALUES (@stid,@nowid, CASE @stxz WHEN @okxz THEN 1 ELSE 0 END,CASE @stxz WHEN @okxz THEN 0 ELSE 1 END,
		    CASE CHARINDEX('A', @stxz) WHEN 0 THEN 0 ELSE 1 END, CASE CHARINDEX('B', @stxz) WHEN 0 THEN 0 ELSE 1 END,
            CASE CHARINDEX('C', @stxz) WHEN 0 THEN 0 ELSE 1 END, CASE CHARINDEX('D', @stxz) WHEN 0 THEN 0 ELSE 1 END)
	    SET @tmpansw=STUFF(@tmpansw,1,charindex('|',@tmpansw),'')
    END
    --last or only one
    SET @temp=@tmpansw 
    SET @nowid=SUBSTRING(@temp,1,CHARINDEX(',',@temp)-1)
    SET @stxz=STUFF(@temp,1,CHARINDEX(',',@temp),'')
    SELECT @okxz=xztansw FROM xztquesdb WHERE xztid=@nowid
    INSERT INTO @tball (stid,xztquid,oks,ers,asels,bsels,csels,dsels)
    VALUES (@stid,@nowid, CASE @stxz WHEN @okxz THEN 1 ELSE 0 END,CASE @stxz WHEN @okxz THEN 0 ELSE 1 END,
    CASE CHARINDEX('A', @stxz) WHEN 0 THEN 0 ELSE 1 END,    CASE CHARINDEX('B', @stxz) WHEN 0 THEN 0 ELSE 1 END,
    CASE CHARINDEX('C', @stxz) WHEN 0 THEN 0 ELSE 1 END,    CASE CHARINDEX('D', @stxz) WHEN 0 THEN 0 ELSE 1 END)
    SELECT @oks=COUNT(*) FROM @tball WHERE oks>0
    SELECT @qus=COUNT(*) FROM @tball
    SET @tcj=@oks*100/@qus

    MERGE INTO xztqutestrec T USING @tball S ON (T.stid=S.stid AND T.xztquid=S.xztquid) 
    WHEN MATCHED THEN 
        UPDATE  SET T.oks=T.oks+S.oks,T.ers=T.ers+S.ers, T.asels=T.asels+S.asels,T.bsels=T.bsels+S.bsels,
	    T.csels=T.csels+S.csels,T.dsels=T.dsels+S.dsels
    WHEN NOT MATCHED THEN 
        INSERT (stid,xztquid,oks,ers,asels,bsels,csels,dsels) 
	    VALUES (S.stid,S.xztquid,S.oks,S.ers,S.asels,S.bsels,S.csels,S.dsels);
    ";
            if (examid == "0")
            {
                sqlstr += @"
    INSERT INTO xztstscore (stid, examid, examdata, testcj,testdate, testbh) VALUES (@stid,@examid,@examansw,@tcj,GETDATE(),1) 
    SET @result=1  ";
            }
            else
            {
                sqlstr += @"
    SELECT @eca=COUNT(*) FROM xztexam WHERE examid=@examid AND exresub=1
    SET @result=1
    IF @eca=0
    BEGIN
	  IF EXISTS (SELECT stid FROM xztstscore WHERE stid=@stid AND examid = @examid)
	    SET @result=-1
	  ELSE  
	    INSERT INTO xztstscore (stid,examid,examdata,testcj,testdate,testbh) 
        VALUES (@stid,@examid,@examansw,@oks*100/@qus,GETDATE(),1)
    END
    ELSE
    BEGIN
	  SELECT @ecb=COUNT(*) FROM xztstscore WHERE stid=@stid AND examid = @examid
	  IF @ecb=0 INSERT INTO xztstscore (stid,examid,examdata, testcj,testdate,testbh ) VALUES (@stid,@examid,@examansw,@tcj,GETDATE(),1)
	  ELSE IF @ecb=1 INSERT INTO xztstscore (stid, examid, examdata, testcj,testdate, testbh) VALUES (@stid,@examid,@examansw,@tcj,GETDATE(),2)
	  ELSE UPDATE xztstscore SET examdata=@examansw,testcj=@tcj,testdate=GETDATE() WHERE (stid=@stid AND examid = @examid AND testbh=2 )
    END";
            }
            SqlCommand sqlcmd = new SqlCommand(sqlstr, conn);
            sqlcmd.Parameters.Add("@stid", SqlDbType.Int);
            sqlcmd.Parameters.Add("@examid", SqlDbType.Int);
            sqlcmd.Parameters.Add("@examansw", SqlDbType.NChar, 560);
            sqlcmd.Parameters["@stid"].Value = Int32.Parse(stsum);
            sqlcmd.Parameters["@examid"].Value = Int32.Parse(examid);
            sqlcmd.Parameters["@examansw"].Value = examansw;
            sqlcmd.Parameters.Add("@result", SqlDbType.Int).Direction = ParameterDirection.Output;

            try
            {
                sqlcmd.ExecuteNonQuery();
                string result = sqlcmd.Parameters["@result"].Value.ToString().Trim();
                if (result == "1") { json = "{\"Stat\":\"ok\"}"; }
                else { json = "{\"Stat\":\"Resub\"}"; }
                conn.Close();
            }
            catch //(Exception error)   //error.ToString()
            {
                json = "{\"Stat\":\"dberror\"}";
                //context.Response.Write(error.ToString());
            }
        }

        context.Response.Write(json);
    }

    // ==========================================================================================
    // 题库试卷（exsource=1）服务端判分与记录
    // 判分：ExamGrader.CheckAnswer（1单选 2多选 3判断 4填空 9多项填空 10下拉选择）
    // 记录：xztstscore 成绩（沿用旧版 examid/exresub 语义）+ xztqutestrec 逐题统计与 optstats 选项分布
    // ==========================================================================================
    private void BankSubmit(HttpContext context)
    {
        string ConnString = ConfigurationManager.ConnectionStrings["SqlServer"].ConnectionString;
        try
        {
            if (!LearnSite.Common.CookieHelp.IsStudentLogin())
            {
                context.Response.Write("{\"Stat\":\"nlogin\"}");
                return;
            }
            LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
            string mySnum = cook.Snum;
            string stsum = (context.Request["stsum"] ?? "").Trim();
            if (mySnum.Trim() != stsum)
            {
                context.Response.Write("{\"Stat\":\"invalidlogin\"}");
                return;
            }

            int examid = 0; int.TryParse((context.Request["examid"] ?? "0").Trim(), out examid);
            //review=1：回看已提交的答卷（作答从 xztstscore 读取，不重新判分入库）
            bool review = ((context.Request["review"] ?? "").Trim() == "1");
            string ansJson = context.Request["ans"];
            if (!review && string.IsNullOrEmpty(ansJson))
            {
                context.Response.Write("{\"Stat\":\"zero\"}");
                return;
            }

            //ans=[{"id":"123","a":"A,C"}]
            List<Dictionary<string, string>> submitted = null;
            if (!review)
            {
                submitted = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Dictionary<string, string>>>(ansJson);
                if (submitted == null || submitted.Count == 0)
                {
                    context.Response.Write("{\"Stat\":\"zero\"}");
                    return;
                }
            }

            LearnSite.DAL.ExamQuestion dal = new LearnSite.DAL.ExamQuestion();

            //试卷配置：最低正确率、是否允许重做、题号清单、逐题分值、答案开关
            int minpro = 0; bool resub = false;
            bool showAnswer = true; bool allowReview = false;
            string examdata = ""; string quscoreJson = "";
            if (examid > 0)
            {
                bool hasQuscore = LearnSite.DBUtility.DbHelperSQL.ColumnExists("xztexam", "exquscore");
                bool hasAnswerCol = LearnSite.DBUtility.DbHelperSQL.ColumnExists("xztexam", "exshowanswer");
                bool hasReviewCol = LearnSite.DBUtility.DbHelperSQL.ColumnExists("xztexam", "exreview");
                string cfgSql = "SELECT top 1 exminpro,exresub,examdata"
                    + (hasQuscore ? ",ISNULL(exquscore,'') as exquscore" : "")
                    + (hasAnswerCol ? ",ISNULL(exshowanswer,1) as exshowanswer" : "")
                    + (hasReviewCol ? ",ISNULL(exreview,0) as exreview" : "")
                    + " FROM xztexam WHERE examid=@examid";
                using (SqlConnection conn = new SqlConnection(ConnString))
                using (SqlCommand cmd = new SqlCommand(cfgSql, conn))
                {
                    cmd.Parameters.AddWithValue("@examid", examid);
                    conn.Open();
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        if (rd.Read())
                        {
                            int raw = 0; int.TryParse(rd["exminpro"].ToString().Trim(), out raw);
                            minpro = raw % 100; if (minpro < 30) minpro = 30;
                            int rs = 0; int.TryParse(rd["exresub"].ToString().Trim(), out rs);
                            resub = (rs == 1);
                            examdata = rd["examdata"] == DBNull.Value ? "" : rd["examdata"].ToString().Trim();
                            if (hasQuscore) { quscoreJson = rd["exquscore"] == DBNull.Value ? "" : rd["exquscore"].ToString().Trim(); }
                            if (hasAnswerCol) { showAnswer = Convert.ToBoolean(rd["exshowanswer"]); }
                            if (hasReviewCol) { allowReview = Convert.ToBoolean(rd["exreview"]); }
                        }
                    }
                }
            }
            else
            {
                //随机练习（examid=0，无试卷记录）：最低正确率来自随机练习设置，未下发时按最低 40
                int reqMin = 0; int.TryParse((context.Request["minpro"] ?? "").Trim(), out reqMin);
                minpro = reqMin % 100; if (minpro < 30) minpro = 30;
            }

            //逐题分值：{"题号":分值}；未设置分值的题不计分，满分=已设置分值的题之和。
            //整卷都未设置分值时按每题等权兜底（保持历史百分比判分）。
            Dictionary<string, double> quscores = ParseQuscores(quscoreJson);
            double defaultScore = 0; double fullScore = 0;
            if (examid > 0)
            {
                List<string> deliveredIds = new List<string>();
                foreach (string pid in ParsePaperIds(examdata))
                {
                    long pqid = 0;
                    if (!long.TryParse(pid, out pqid)) continue;
                    LearnSite.Model.ExamQuestion pq = dal.GetQuestionById(pqid);
                    //与下发规则一致：仅可自动判分的客观题实际下发给学生
                    if (pq == null || !LearnSite.DBUtility.ExamGrader.IsAutoScoreType(pq.QuestionType)) continue;
                    deliveredIds.Add(pid);
                }
                bool anyScore = false;
                foreach (string pid in deliveredIds)
                {
                    double w = QuestionWeight(quscores, pid, 0);
                    if (w > 0) anyScore = true;
                    fullScore += w;
                }
                if (!anyScore)
                {
                    //整卷未设置分值：每题等权兜底，满分按 100 计
                    defaultScore = deliveredIds.Count > 0 ? 100.0 / deliveredIds.Count : 0;
                    fullScore = deliveredIds.Count * defaultScore;
                }
            }
            else
            {
                //随机练习（无试卷分值配置）：每题等权，满分=题数
                defaultScore = 1;
            }

            //回看答卷：校验试卷是否允许回看，作答取本人已保存的记录（不重新入库）
            if (review)
            {
                int stidRev = 0;
                if (examid <= 0 || !allowReview)
                {
                    context.Response.Write("{\"Stat\":\"noreview\"}");
                    return;
                }
                if (!int.TryParse(stsum, out stidRev) || stidRev <= 0)
                {
                    context.Response.Write("{\"Stat\":\"invalidlogin\"}");
                    return;
                }
                string storedAns = LoadStoredAnswer(ConnString, stidRev, examid);
                if (!string.IsNullOrEmpty(storedAns))
                {
                    try { submitted = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Dictionary<string, string>>>(storedAns); }
                    catch { submitted = null; }
                }
                if (submitted == null || submitted.Count == 0)
                {
                    context.Response.Write("{\"Stat\":\"noanswer\"}");
                    return;
                }
            }

            List<object> results = new List<object>();
            List<Dictionary<string, object>> graded = new List<Dictionary<string, object>>();
            int total = 0; int oks = 0; double sumScore = 0;
            foreach (Dictionary<string, string> item in submitted)
            {
                if (item == null) continue;
                string sid = item.ContainsKey("id") ? item["id"] : null;
                string ua = item.ContainsKey("a") ? (item["a"] ?? "") : "";
                long qid = 0;
                if (!long.TryParse((sid ?? "").Trim(), out qid)) continue;
                LearnSite.Model.ExamQuestion q = dal.GetQuestionById(qid);
                if (q == null) continue;
                bool ok = LearnSite.DBUtility.ExamGrader.CheckAnswer(ua, q.Answer, q.Options, q.QuestionType);
                //按得分比例加权累加：拖拽题等支持部分得分的题型按热区命中比例计分，其余题型为 0/1
                double ratio = LearnSite.DBUtility.ExamGrader.GetScoreRatio(ua, q.Answer, q.Options, q.QuestionType);
                sumScore += QuestionWeight(quscores, (sid ?? "").Trim(), defaultScore) * ratio;
                total++; if (ok) oks++;
                results.Add(new
                {
                    id = q.QuestionId.ToString(),
                    ok = ok,
                    ans = LearnSite.DBUtility.ExamQuestionRender.CorrectAnswerText(q.QuestionType, q.Options, q.Answer)
                });
                Dictionary<string, object> g = new Dictionary<string, object>();
                g["id"] = q.QuestionId; g["type"] = q.QuestionType; g["ok"] = ok; g["ua"] = ua;
                graded.Add(g);
            }
            if (total == 0)
            {
                context.Response.Write("{\"Stat\":\"zero\"}");
                return;
            }
            //随机练习无试卷分值配置：每题等权，满分=题数
            if (examid <= 0) { fullScore = total; }
            //正确率（取整截断，用于最低正确率判定与成绩记录，保持历史行为）+ 实得分/满分
            int tcj = fullScore > 0 ? (int)(sumScore * 100.0 / fullScore) : 0;
            double scoreVal = Math.Round(sumScore, 2);
            double fullVal = Math.Round(fullScore, 2);
            string resultsJson;
            if (review || showAnswer)
            {
                resultsJson = Newtonsoft.Json.JsonConvert.SerializeObject(results);
            }
            else
            {
                //交卷后不显示答案：只回传题号，不下发对错与正确答案
                List<object> idsOnly = new List<object>();
                foreach (Dictionary<string, object> g in graded) { idsOnly.Add(new { id = g["id"].ToString() }); }
                resultsJson = Newtonsoft.Json.JsonConvert.SerializeObject(idsOnly);
            }

            //回看答卷：直接回传逐题结果（含对错与参考答案）与学生作答，不写库、不做最低正确率拦截
            if (review)
            {
                List<object> ansList = new List<object>();
                foreach (Dictionary<string, string> it in submitted)
                {
                    if (it == null || !it.ContainsKey("id")) continue;
                    ansList.Add(new { id = it["id"], a = (it.ContainsKey("a") && it["a"] != null) ? it["a"] : "" });
                }
                context.Response.Write("{\"Stat\":\"ok\",\"review\":\"1\",\"ok\":\"" + oks + "\",\"total\":\"" + total
                    + "\",\"cj\":\"" + tcj + "\",\"min\":\"" + minpro
                    + "\",\"score\":\"" + scoreVal + "\",\"full\":\"" + fullVal
                    + "\",\"answers\":" + Newtonsoft.Json.JsonConvert.SerializeObject(ansList)
                    + ",\"results\":" + resultsJson + "}");
                return;
            }

            //未达最低正确率门槛：判定本次练习无效，不写库，回传逐题结果供前端复盘
            if (tcj < minpro)
            {
                context.Response.Write("{\"Stat\":\"low\",\"ok\":\"" + oks + "\",\"total\":\"" + total
                    + "\",\"cj\":\"" + tcj + "\",\"min\":\"" + minpro
                    + "\",\"score\":\"" + scoreVal + "\",\"full\":\"" + fullVal
                    + "\",\"showanswer\":\"" + (showAnswer ? "1" : "0")
                    + "\",\"results\":" + resultsJson + "}");
                return;
            }

            int stid = 0;
            if (!int.TryParse(stsum, out stid))
            {
                context.Response.Write("{\"Stat\":\"invalidlogin\"}");
                return;
            }
            bool hasOptstats = LearnSite.DBUtility.DbHelperSQL.ColumnExists("xztqutestrec", "optstats");
            string stat = "ok";

            using (SqlConnection conn = new SqlConnection(ConnString))
            {
                conn.Open();

                //1) 成绩记录：沿用旧版 examid=0 与 exresub 的处理语义
                //testscore/testfull：逐题分值加权后的实得分与满分（补丁 1960 新增）
                bool hasScoreCols = LearnSite.DBUtility.DbHelperSQL.ColumnExists("xztstscore", "testscore")
                    && LearnSite.DBUtility.DbHelperSQL.ColumnExists("xztstscore", "testfull");
                string scols = hasScoreCols ? ",testscore,testfull" : "";
                string svals = hasScoreCols ? ",@score,@full" : "";
                string supd = hasScoreCols ? ",testscore=@score,testfull=@full" : "";
                string scoreSql;
                if (examid == 0)
                {
                    scoreSql = "INSERT INTO xztstscore (stid, examid, examdata, testcj,testdate, testbh" + scols
                        + ") VALUES (@stid,@examid,@examdata,@tcj,GETDATE(),1" + svals + ")";
                }
                else if (!resub)
                {
                    scoreSql = @"IF EXISTS (SELECT stid FROM xztstscore WHERE stid=@stid AND examid = @examid)
                                   SET @result=-1
                                 ELSE
                                   INSERT INTO xztstscore (stid,examid,examdata,testcj,testdate,testbh" + scols
                        + @") VALUES (@stid,@examid,@examdata,@tcj,GETDATE(),1" + svals + ")";
                }
                else
                {
                    scoreSql = @"DECLARE @ecb int
                                 SELECT @ecb=COUNT(*) FROM xztstscore WHERE stid=@stid AND examid = @examid
                                 IF @ecb=0 INSERT INTO xztstscore (stid,examid,examdata,testcj,testdate,testbh" + scols
                        + @") VALUES (@stid,@examid,@examdata,@tcj,GETDATE(),1" + svals + @")
                                 ELSE IF @ecb=1 INSERT INTO xztstscore (stid,examid,examdata,testcj,testdate,testbh" + scols
                        + @") VALUES (@stid,@examid,@examdata,@tcj,GETDATE(),2" + svals + @")
                                 ELSE UPDATE xztstscore SET examdata=@examdata,testcj=@tcj,testdate=GETDATE()" + supd
                        + @" WHERE (stid=@stid AND examid = @examid AND testbh=2)";
                }

                using (SqlCommand cmd = new SqlCommand(scoreSql, conn))
                {
                    cmd.Parameters.Add("@stid", SqlDbType.Int).Value = stid;
                    cmd.Parameters.Add("@examid", SqlDbType.Int).Value = examid;
                    // 列已由补丁 1937 加宽为 nvarchar(4000)：题库试卷作答 JSON 较长，
                    // 原 nchar(808) 会在约 30 题处截断，导致逐题明细分析统计不全
                    cmd.Parameters.Add("@examdata", SqlDbType.NVarChar, 4000).Value =
                        (ansJson.Length > 4000 ? ansJson.Substring(0, 4000) : ansJson);
                    cmd.Parameters.Add("@tcj", SqlDbType.Int).Value = tcj;
                    if (hasScoreCols)
                    {
                        SqlParameter ps = cmd.Parameters.Add("@score", SqlDbType.Decimal);
                        ps.Precision = 18; ps.Scale = 2; ps.Value = (decimal)scoreVal;
                        SqlParameter pf = cmd.Parameters.Add("@full", SqlDbType.Decimal);
                        pf.Precision = 18; pf.Scale = 2; pf.Value = (decimal)fullVal;
                    }
                    if (examid > 0 && !resub)
                    {
                        SqlParameter pr = cmd.Parameters.Add("@result", SqlDbType.Int);
                        pr.Direction = ParameterDirection.Output;
                        cmd.ExecuteNonQuery();
                        if (pr.Value != null && pr.Value.ToString().Trim() == "-1") { stat = "Resub"; }
                    }
                    else
                    {
                        cmd.ExecuteNonQuery();
                    }
                }

                //2) 逐题统计 xztqutestrec（对/错次数、A-D 选项次数、optstats 选项分布）
                if (stat == "ok")
                {
                    foreach (Dictionary<string, object> g in graded)
                    {
                        int xztquid;
                        try { xztquid = checked((int)Convert.ToInt64(g["id"])); }
                        catch { continue; }   //xztqutestrec.xztquid 为 int，题号溢出时跳过统计
                        int qtype = Convert.ToInt32(g["type"]);
                        int okv = ((bool)g["ok"]) ? 1 : 0;
                        string ua = Convert.ToString(g["ua"]);

                        int a = 0, b = 0, c = 0, d = 0;
                        List<string> labels = new List<string>();
                        if (qtype == 1 || qtype == 10)
                        {
                            string v = (ua ?? "").Trim().ToUpperInvariant();
                            if (v.Length > 0) labels.Add(v);
                        }
                        else if (qtype == 2)
                        {
                            foreach (string s in (ua ?? "").Split(','))
                            {
                                string v2 = s.Trim().ToUpperInvariant();
                                if (v2.Length > 0) labels.Add(v2);
                            }
                        }
                        else if (qtype == 3)
                        {
                            string v3 = (ua ?? "").Trim();
                            if (v3.Length > 0) labels.Add(v3);
                        }
                        foreach (string lb in labels)
                        {
                            if (lb == "A") a = 1;
                            else if (lb == "B") b = 1;
                            else if (lb == "C") c = 1;
                            else if (lb == "D") d = 1;
                        }

                        string statSql = @"MERGE INTO xztqutestrec T USING (SELECT @stid AS stid, @qid AS xztquid) S
                            ON (T.stid=S.stid AND T.xztquid=S.xztquid)
                            WHEN MATCHED THEN UPDATE SET T.oks=T.oks+@ok,T.ers=T.ers+@er,
                                T.asels=T.asels+@a,T.bsels=T.bsels+@b,T.csels=T.csels+@c,T.dsels=T.dsels+@d
                            WHEN NOT MATCHED THEN INSERT (stid,xztquid,oks,ers,asels,bsels,csels,dsels)
                                VALUES (@stid,@qid,@ok,@er,@a,@b,@c,@d);";
                        using (SqlCommand sc = new SqlCommand(statSql, conn))
                        {
                            sc.Parameters.Add("@stid", SqlDbType.Int).Value = stid;
                            sc.Parameters.Add("@qid", SqlDbType.Int).Value = xztquid;
                            sc.Parameters.Add("@ok", SqlDbType.Int).Value = okv;
                            sc.Parameters.Add("@er", SqlDbType.Int).Value = (okv == 1 ? 0 : 1);
                            sc.Parameters.Add("@a", SqlDbType.Int).Value = a;
                            sc.Parameters.Add("@b", SqlDbType.Int).Value = b;
                            sc.Parameters.Add("@c", SqlDbType.Int).Value = c;
                            sc.Parameters.Add("@d", SqlDbType.Int).Value = d;
                            sc.ExecuteNonQuery();
                        }

                        //optstats：选项分布 JSON，支持多选与超过 4 个选项与判断题（对/错）
                        if (hasOptstats && labels.Count > 0)
                        {
                            Dictionary<string, int> dist = ReadOptStats(conn, stid, xztquid);
                            foreach (string lb in labels)
                            {
                                if (!dist.ContainsKey(lb)) dist[lb] = 0;
                                dist[lb] = dist[lb] + 1;
                            }
                            string optJson = Newtonsoft.Json.JsonConvert.SerializeObject(dist);
                            using (SqlCommand oc = new SqlCommand(
                                "UPDATE xztqutestrec SET optstats=@opt WHERE stid=@stid AND xztquid=@qid", conn))
                            {
                                oc.Parameters.Add("@opt", SqlDbType.NVarChar, -1).Value = optJson;
                                oc.Parameters.Add("@stid", SqlDbType.Int).Value = stid;
                                oc.Parameters.Add("@qid", SqlDbType.Int).Value = xztquid;
                                oc.ExecuteNonQuery();
                            }
                        }
                    }
                }
            }

            if (stat == "ok")
            {
                context.Response.Write("{\"Stat\":\"ok\",\"ok\":\"" + oks + "\",\"total\":\"" + total
                    + "\",\"cj\":\"" + tcj + "\",\"score\":\"" + scoreVal + "\",\"full\":\"" + fullVal
                    + "\",\"showanswer\":\"" + (showAnswer ? "1" : "0")
                    + "\",\"results\":" + resultsJson + "}");
            }
            else
            {
                context.Response.Write("{\"Stat\":\"Resub\"}");
            }
        }
        catch
        {
            context.Response.Write("{\"Stat\":\"dberror\"}");
        }
    }

    /// <summary>读取学生在本试卷已保存的作答 JSON（取最后一条记录，testbh=2 优先）。</summary>
    private static string LoadStoredAnswer(string connStr, int stid, int examid)
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT TOP 1 examdata FROM xztstscore WHERE stid=@stid AND examid=@examid ORDER BY testbh DESC", conn))
            {
                cmd.Parameters.AddWithValue("@stid", stid);
                cmd.Parameters.AddWithValue("@examid", examid);
                conn.Open();
                object o = cmd.ExecuteScalar();
                return (o == null || o == DBNull.Value) ? "" : o.ToString().Trim();
            }
        }
        catch { return ""; }
    }

    /// <summary>解析逐题分值 JSON（{"题号":分值}），异常时返回空字典（按均分处理）。</summary>
    private static Dictionary<string, double> ParseQuscores(string quscoreJson)
    {
        if (string.IsNullOrEmpty(quscoreJson)) return new Dictionary<string, double>();
        try
        {
            Dictionary<string, double> d =
                Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, double>>(quscoreJson);
            return d ?? new Dictionary<string, double>();
        }
        catch
        {
            return new Dictionary<string, double>();
        }
    }

    /// <summary>取试卷题号清单（examdata 格式 题号:序号-(单元)|...）。</summary>
    private static List<string> ParsePaperIds(string examdata)
    {
        List<string> ids = new List<string>();
        foreach (string item in (examdata ?? "").Split('|'))
        {
            if (string.IsNullOrEmpty(item)) continue;
            string sid = item.Split(':')[0].Trim();
            if (sid.Length > 0) ids.Add(sid);
        }
        return ids;
    }

    /// <summary>取某题分值：已设置则用设置值，未设置按默认均分。</summary>
    private static double QuestionWeight(Dictionary<string, double> quscores, string qid, double defaultScore)
    {
        double v = 0;
        if (quscores != null && !string.IsNullOrEmpty(qid) && quscores.TryGetValue(qid, out v) && v > 0)
            return v;
        return defaultScore;
    }

    /// <summary>读取并解析逐题 optstats 选项分布 JSON（无数据或解析失败时返回空字典）。</summary>
    private static Dictionary<string, int> ReadOptStats(SqlConnection conn, int stid, int qid)
    {
        Dictionary<string, int> dist = new Dictionary<string, int>();
        using (SqlCommand rc = new SqlCommand("SELECT optstats FROM xztqutestrec WHERE stid=@stid AND xztquid=@qid", conn))
        {
            rc.Parameters.Add("@stid", SqlDbType.Int).Value = stid;
            rc.Parameters.Add("@qid", SqlDbType.Int).Value = qid;
            object o = rc.ExecuteScalar();
            if (o != null && o != DBNull.Value)
            {
                try
                {
                    Dictionary<string, int> d =
                        Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, int>>(o.ToString());
                    if (d != null) dist = d;
                }
                catch { dist = new Dictionary<string, int>(); }
            }
        }
        return dist;
    }

    public bool IsReusable
    {
        get
        {
            return false;
        }
    }
}