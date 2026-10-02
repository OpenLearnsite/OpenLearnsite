<%@ webhandler language="C#" class="Setunitssave" %>
using System;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public class Setunitssave : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {

        if (LearnSite.Common.CookieHelp.IsManagerLogin())
        {
            LearnSite.Model.TeaCook tcook = new LearnSite.Model.TeaCook();
            string topicnum = context.Request["n"];
            string topictxt = System.Web.HttpUtility.UrlDecode(context.Request["t"]);
            string topiconum = context.Request["on"];   //更新时原序号，oldnum
            try { int i = Int32.Parse(topicnum); }
            catch { context.Response.Write("单元序号只能是数字"); return; }     

            string umode=context.Request["mode"];
            string ConnString = ConfigurationManager.ConnectionStrings["SqlServer"].ConnectionString;
            SqlConnection conn = new SqlConnection(ConnString);
            
            string sqlstr = "INSERT INTO xztunit  (unitid, unitname) VALUES (@topicid, @topictxt)";  
            if (umode=="E") 
            { 
                sqlstr = "UPDATE xztunit SET unitid = @topicid, unitname=@topictxt WHERE (unitid = @topicoid)";  
            }
            SqlCommand sqlcmd = new SqlCommand(sqlstr , conn);

            sqlcmd.Parameters.Add("@topicid", SqlDbType.Int);
            sqlcmd.Parameters.Add("@topictxt", SqlDbType.NChar, 20);

            sqlcmd.Parameters["@topicid"].Value = topicnum;
            sqlcmd.Parameters["@topictxt"].Value = topictxt;

            if (umode=="E") 
            { 
                sqlcmd.Parameters.Add("@topicoid", SqlDbType.Int);
                sqlcmd.Parameters["@topicoid"].Value = topiconum;
            }

            try
            {
              conn.Open();
              sqlcmd.ExecuteNonQuery();
              conn.Close();
              context.Response.Write("ok");
            }
            catch (Exception ee)
            {
                context.Response.Write(ee.ToString());//
                return;
            }
            finally { conn.Close(); }

        }
        else
        {
            context.Response.Write("admin");
        }
    }

    public bool IsReusable
    {
        get
        {
            return false;
        }
    }
}