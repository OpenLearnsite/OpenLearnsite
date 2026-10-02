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
            string ansJson = context.Request["ans"];
            if (string.IsNullOrEmpty(ansJson))
            {
                context.Response.Write("{\"Stat\":\"zero\"}");
                return;
            }

            //ans=[{"id":"123","a":"A,C"}]
            List<Dictionary<string, string>> submitted =
                Newtonsoft.Json.JsonConvert.DeserializeObject<List<Dictionary<string, string>>>(ansJson);
            if (submitted == null || submitted.Count == 0)
            {
                context.Response.Write("{\"Stat\":\"zero\"}");
                return;
            }

            LearnSite.DAL.ExamQuestion dal = new LearnSite.DAL.ExamQuestion();
            List<object> results = new List<object>();
            List<Dictionary<string, object>> graded = new List<Dictionary<string, object>>();
            int total = 0; int oks = 0; double sumRatio = 0;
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
                //按得分比例累加：拖拽题等支持部分得分的题型按热区命中比例计分，其余题型为 0/1
                sumRatio += LearnSite.DBUtility.ExamGrader.GetScoreRatio(ua, q.Answer, q.Options, q.QuestionType);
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
            //总分按得分比例求和（取整截断，保持非拖拽题型的原有取整行为不变）
            int tcj = (int)(sumRatio * 100 / total);
            string resultsJson = Newtonsoft.Json.JsonConvert.SerializeObject(results);

            //试卷最低正确率（试卷取 exminpro 后两位，随机练习取设置下发值，最低 40，与旧版前端判定一致）与是否允许重做
            int minpro = 0; bool resub = false;
            if (examid > 0)
            {
                using (SqlConnection conn = new SqlConnection(ConnString))
                using (SqlCommand cmd = new SqlCommand("SELECT top 1 exminpro,exresub FROM xztexam WHERE examid=@examid", conn))
                {
                    cmd.Parameters.AddWithValue("@examid", examid);
                    conn.Open();
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        if (rd.Read())
                        {
                            int raw = 0; int.TryParse(rd["exminpro"].ToString().Trim(), out raw);
                            minpro = raw % 100; if (minpro < 40) minpro = 40;
                            int rs = 0; int.TryParse(rd["exresub"].ToString().Trim(), out rs);
                            resub = (rs == 1);
                        }
                    }
                }
            }
            else
            {
                //随机练习（examid=0，无试卷记录）：最低正确率来自随机练习设置，未下发时按最低 40
                int reqMin = 0; int.TryParse((context.Request["minpro"] ?? "").Trim(), out reqMin);
                minpro = reqMin % 100; if (minpro < 40) minpro = 40;
            }

            //未达最低正确率门槛：判定本次练习无效，不写库，回传逐题结果供前端复盘
            if (tcj < minpro)
            {
                context.Response.Write("{\"Stat\":\"low\",\"ok\":\"" + oks + "\",\"total\":\"" + total
                    + "\",\"cj\":\"" + tcj + "\",\"min\":\"" + minpro + "\",\"results\":" + resultsJson + "}");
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
                string scoreSql;
                if (examid == 0)
                {
                    scoreSql = "INSERT INTO xztstscore (stid, examid, examdata, testcj,testdate, testbh) VALUES (@stid,@examid,@examdata,@tcj,GETDATE(),1)";
                }
                else if (!resub)
                {
                    scoreSql = @"IF EXISTS (SELECT stid FROM xztstscore WHERE stid=@stid AND examid = @examid)
                                   SET @result=-1
                                 ELSE
                                   INSERT INTO xztstscore (stid,examid,examdata,testcj,testdate,testbh) VALUES (@stid,@examid,@examdata,@tcj,GETDATE(),1)";
                }
                else
                {
                    scoreSql = @"DECLARE @ecb int
                                 SELECT @ecb=COUNT(*) FROM xztstscore WHERE stid=@stid AND examid = @examid
                                 IF @ecb=0 INSERT INTO xztstscore (stid,examid,examdata,testcj,testdate,testbh) VALUES (@stid,@examid,@examdata,@tcj,GETDATE(),1)
                                 ELSE IF @ecb=1 INSERT INTO xztstscore (stid,examid,examdata,testcj,testdate,testbh) VALUES (@stid,@examid,@examdata,@tcj,GETDATE(),2)
                                 ELSE UPDATE xztstscore SET examdata=@examdata,testcj=@tcj,testdate=GETDATE() WHERE (stid=@stid AND examid = @examid AND testbh=2)";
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
                    + "\",\"cj\":\"" + tcj + "\",\"results\":" + resultsJson + "}");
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