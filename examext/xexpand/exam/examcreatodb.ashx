<%@ WebHandler Language="C#" Class="Examcreatodb" %>
using System;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public class Examcreatodb : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        string json = "{\"Stat\":\"admin\"}";  //默认未登录
        if (LearnSite.Common.CookieHelp.IsTeacherLogin() || LearnSite.Common.CookieHelp.IsManagerLogin())
        {
            string ConnString = ConfigurationManager.ConnectionStrings["SqlServer"].ConnectionString;
            SqlConnection conn = new SqlConnection(ConnString);
            conn.Open();

            //teacook.Hid = tcmodel.Hid;mngcook.Hid = tcmodel.Hid; 
            int hid = -1;
            if (LearnSite.Common.CookieHelp.IsManagerLogin())
            {
                LearnSite.Model.MngCook mcook = new LearnSite.Model.MngCook();
                hid = mcook.Hid;
            }
            else if (LearnSite.Common.CookieHelp.IsTeacherLogin())
            {
                LearnSite.Model.TeaCook tcook = new LearnSite.Model.TeaCook();
                hid = tcook.Hid;      //teacher
            }

            //data: { title: $title, fl: $exfl, rang: $exrang, exsource }
            string etitle = context.Request["etitle"];
            string unit = context.Request["unit"];
            string rang = context.Request["rang"];

            //exsource：0=旧数据（examdata 存 xztquesdb.xztid） 1=新数据（examdata 存 ExamQuestion.QuestionId）
            int exsource = 0;
            try { exsource = int.Parse(context.Request["exsource"]); }
            catch { exsource = 0; }

            //列存在性守卫：未执行 1.9.3.5 迁移时保持旧插入语句，避免新增试卷失败
            bool hasExsource = LearnSite.DBUtility.DbHelperSQL.ColumnExists("xztexam", "exsource");

            string sqlstr = hasExsource
                ? "INSERT INTO xztexam (title,excreator,exunit,exrange,exsource,exdate) VALUES (@title, @hid,@unit, @rang, @exsource, GETDATE()) set @neweid= @@IDENTITY "
                : "INSERT INTO xztexam (title,excreator,exunit,exrange,exdate) VALUES (@title, @hid,@unit, @rang, GETDATE()) set @neweid= @@IDENTITY ";
            SqlCommand sqlcmd = new SqlCommand(sqlstr, conn);

            sqlcmd.Parameters.Add("@title", SqlDbType.NChar, 28);
            sqlcmd.Parameters.Add("@hid", SqlDbType.Int);
            sqlcmd.Parameters.Add("@unit", SqlDbType.Int);
            sqlcmd.Parameters.Add("@rang", SqlDbType.Int);


            sqlcmd.Parameters["@title"].Value = etitle;
            sqlcmd.Parameters["@hid"].Value = hid;
            sqlcmd.Parameters["@unit"].Value = int.Parse(unit);
            sqlcmd.Parameters["@rang"].Value = int.Parse(rang);

            if (hasExsource)
            {
                sqlcmd.Parameters.Add("@exsource", SqlDbType.Int);
                sqlcmd.Parameters["@exsource"].Value = exsource;
            }

            sqlcmd.Parameters.Add("@neweid", SqlDbType.Int);
            sqlcmd.Parameters["@neweid"].Direction = ParameterDirection.Output;

            try
            {
                int runrow = sqlcmd.ExecuteNonQuery();
                string outValue = sqlcmd.Parameters["@neweid"].Value.ToString();
                if (runrow == 1) json = "{\"Stat\":\"ok\",\"NewID\":\"" + outValue + "\"}";
                conn.Close();
            }
            catch (Exception error)
            {
                //诊断：把真实数据库错误回传前端，便于定位新增试卷失败原因
                json = "{\"Stat\":\"dberror\",\"msg\":\"" + HttpUtility.JavaScriptStringEncode(error.Message) + "\"}";
            }
        }
        context.Response.Write(json);
    }

    public bool IsReusable
    {
        get
        {
            return false;
        }
    }
}