<%@ WebHandler Language="C#" Class="navpush" %>

using System;
using System.Data;
using System.Web;
using LearnSite.DBUtility;

/// <summary>
/// 学生端轮询接口：返回本班教师当前推送的栏目（Rlid）及推送时间（Rpushtime.Ticks）。
/// 仅在"上课中"（Room.Rcid 有值，下课会被清空）才下发，避免下课后学生打开页面被拉走。
/// </summary>
public class navpush : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentEncoding = System.Text.Encoding.UTF8;
        context.Response.Charset = "utf-8";
        context.Response.ContentType = "application/json; charset=utf-8";
        context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
        context.Response.Cache.SetNoStore();

        int lid = 0;
        string ms = "";

        if (LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            try
            {
                // 旧库尚未执行迁移 1.9.4.1 时先补齐列，否则查询会直接报错导致功能失效
                if (!DbHelperSQL.ColumnExists("Room", "Rlid"))
                {
                    UpdateGrade.UpdateTable1941();
                }

                LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
                LearnSite.BLL.Room rbll = new LearnSite.BLL.Room();
                DataSet ds = rbll.GetRlidState(cook.Sgrade, cook.Sclass);
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    DataRow row = ds.Tables[0].Rows[0];
                    string rcid = row["Rcid"].ToString();
                    if (!string.IsNullOrEmpty(rcid) && rcid != "0")
                    {
                        if (row["Rlid"] != null && row["Rlid"].ToString() != "")
                        {
                            int.TryParse(row["Rlid"].ToString(), out lid);
                        }
                        if (row["Rpushtime"] != null && row["Rpushtime"].ToString() != "")
                        {
                            ms = Convert.ToDateTime(row["Rpushtime"]).Ticks.ToString();
                        }
                    }
                }
            }
            catch
            {
                lid = 0;
                ms = "";
            }
        }

        context.Response.Write("{\"lid\":" + lid + ",\"ms\":\"" + ms + "\"}");
    }

    public bool IsReusable
    {
        get { return false; }
    }
}