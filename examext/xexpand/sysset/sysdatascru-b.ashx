<%@ WebHandler Language="C#" Class="Sysdatascrux" %>
using System;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Text.RegularExpressions;
using System.IO;

public class Sysdatascrux : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        string json = "{\"Stat\":\"nlogin\"}";
        if (LearnSite.Common.CookieHelp.IsTeacherLogin())
        {
            json = "{\"Stat\":\"admin\"}";
        }
        if (LearnSite.Common.CookieHelp.IsManagerLogin())
        {
            string mode = context.Request["mode"];
            string clsdata = context.Request["clsdata"];
            string ConnString = ConfigurationManager.ConnectionStrings["SqlServer"].ConnectionString;
            SqlConnection conn = new SqlConnection(ConnString);
            string sqlcmd = "";
            switch (mode)
            {
                case "sqd":
                    sqlcmd = "DELETE FROM xztqutestrec";  //学生答题习题各题数据，清空
                    break;
                case "srd":
                    sqlcmd = "DELETE FROM xztstscore WHERE examid = 0";  //练习成绩，随机成绩数据，id=0 ，id非0为练习卷成绩
                    break;
                case "qul":
                    //清理被删除习题，答题数据表中仅试题号，需关联试题删除标记关联删除
                    sqlcmd = "DELETE FROM r FROM xztquesdb AS q INNER JOIN xztqutestrec AS r ON q.xztid = r.xztquid WHERE q.isdel = 1";
                    sqlcmd += "  DELETE FROM xztquesdb WHERE isdel = 1";   //已删除习题答题数据及试题, isdel=1
                    break;
                case "sed":
                    sqlcmd = " DELETE FROM xztstscore WHERE examid = " + clsdata;  //指定练习卷数据 ,examid=x  
                    break;
                case "exp":
                    sqlcmd = "  DELETE FROM xztstscore WHERE examid = " + clsdata;   // exp  包括学生成绩数据
                    sqlcmd += "  DELETE FROM xztexam WHERE examid = " + clsdata;  //指定练习卷数据  
                    break;
                case "pic":
                    string[] sArray = Regex.Split(clsdata, ",", RegexOptions.IgnoreCase);
                    string tmpdata = "";
                    for (int i = 1; i < sArray.Length; i++)
                    {
                        //文件先清理后清理数据库
                        //防止程序目录改名：用户不一定使用xzt文件夹名称，同上传文件处理。
                        //当前程序路径： 根目录/程序目录/xexpand/sysset/.ashx，     ?\xzt\xexpand\sysset\sysdatascru-b.ashx
                        //上传目录位置： 根目录/程序目录/images/                  ?\xzt\images\
                        string thispath = context.Request.PhysicalPath.ToString();
                        string imagepath = thispath.Replace("xexpand\\sysset\\sysdatascru-b.ashx", "images\\");
                        imagepath = imagepath + sArray[i];
                        //DirectoryInfo imagepath = new DirectoryInfo(imagepath);
                        System.IO.FileInfo file = new System.IO.FileInfo(imagepath);
                        if (file.Exists) { file.Delete(); }

                        tmpdata += "'" + sArray[i] + "',";
                    }
                    //  foreach (string i in sArray) { clsdata += "'"+i.ToString()  +"'"; }                      
                    sqlcmd = "DELETE FROM xztimgdb  WHERE  imgfile IN (" + tmpdata.Substring(0, tmpdata.Length - 1) + ")";
                    break;
                default: json = "{\"Stat\":\"Error\"}"; break;
            }
            SqlCommand sqlExecutecmd = new SqlCommand(sqlcmd, conn);
            conn.Open();
            sqlExecutecmd.ExecuteNonQuery();
            try
            {
                json = "{\"Stat\":\"ok\"}";
            }
            catch  //(Exception ee)
            {
                json = "{\"Stat\":\"dberror\"}"; //context.Response.Write(ee.ToString());

            }
            finally
            {
                conn.Close();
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