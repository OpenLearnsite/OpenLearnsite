using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI;
using Newtonsoft.Json.Linq;

/// <summary>
/// 组长区间分工接口（D2）：
/// - GET  ?lid=活动编号：读取本组分工（所有成员可读，组长可写）；
/// - POST ?lid=活动编号：只有组长可以设置分工，body 为 {"ranges":{"学号":"A1:C10, E1:G10"}} 或 {"clear":true}。
/// 分工保存在活动目录下的 _g{组号}.assign.json；保存文档时由 save.aspx 按分工过滤区域外的改动。
/// </summary>
public partial class vibeoffice_api_assign : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Response.ContentType = "application/json";
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        Response.Cache.SetNoStore();
        try
        {
            Handle();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.WriteLine("vibeoffice/api/assign.aspx error: " + ex);
            WriteJson("{\"ok\":false,\"message\":" + JsonString("分工操作失败：" + ex.Message) + "}");
        }
    }

    private void Handle()
    {
        if (!LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            WriteJson("{\"ok\":false,\"code\":\"auth\",\"message\":" + JsonString("请先登录学生账号") + "}");
            return;
        }
        int lid = ParseInt(Request.QueryString["lid"]);
        if (lid <= 0)
        {
            WriteJson("{\"ok\":false,\"code\":\"bad\",\"message\":" + JsonString("活动参数错误") + "}");
            return;
        }

        LearnSite.Model.ListMenu lmodel = new LearnSite.BLL.ListMenu().GetModel(lid);
        if (lmodel == null || !lmodel.Lxid.HasValue)
        {
            WriteJson("{\"ok\":false,\"code\":\"bad\",\"message\":" + JsonString("活动不存在") + "}");
            return;
        }
        int lxid = lmodel.Lxid.Value;
        int cid = Convert.ToInt32(lmodel.Lcid);

        LearnSite.Model.Mission mission = null;
        try
        {
            mission = new LearnSite.BLL.Mission().GetModel(lxid);
        }
        catch
        {
        }
        if (mission == null || !IsCoop(mission.Mexample))
        {
            WriteJson("{\"ok\":false,\"code\":\"notcoop\",\"message\":" + JsonString("该活动未开启协作文档") + "}");
            return;
        }

        LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
        string snum = cook.Snum == null ? "" : cook.Snum.Trim();
        if (snum.Length == 0)
        {
            WriteJson("{\"ok\":false,\"code\":\"auth\",\"message\":" + JsonString("读取学生信息失败，请重新登录") + "}");
            return;
        }

        int gid = 0;
        bool leader = false;
        try
        {
            LearnSite.Model.Students stu = new LearnSite.BLL.Students().GetModel(cook.Sid);
            if (stu != null)
            {
                if (stu.Sgroup.HasValue) gid = stu.Sgroup.Value;
                leader = stu.Sleader;
            }
        }
        catch
        {
        }
        if (gid <= 0)
        {
            WriteJson("{\"ok\":false,\"code\":\"nogroup\",\"message\":" + JsonString("你还没有分组，暂时无法使用分工") + "}");
            return;
        }

        string dir = Path.Combine(Server.MapPath("~/vibeoffice/data"),
            cook.Syear.ToString(), cook.Sgrade.ToString(), cook.Sclass.ToString(),
            cid.ToString(), lxid.ToString());

        bool isPost = string.Equals(Request.HttpMethod, "POST", StringComparison.OrdinalIgnoreCase);
        bool saved = false;
        if (isPost)
        {
            if (!leader)
            {
                WriteJson("{\"ok\":false,\"code\":\"notleader\",\"message\":" + JsonString("只有组长可以设置分工") + "}");
                return;
            }
            string body = ReadBody();
            JObject jo = null;
            try
            {
                jo = JObject.Parse(body);
            }
            catch
            {
                WriteJson("{\"ok\":false,\"message\":" + JsonString("分工数据格式错误") + "}");
                return;
            }

            bool clear = false;
            JToken clearToken = jo["clear"];
            if (clearToken != null)
            {
                bool b;
                clear = clearToken.Type == JTokenType.Boolean ? (bool)clearToken : bool.TryParse(clearToken.ToString(), out b) && b;
            }

            Dictionary<string, List<LearnSite.Common.CoopAssign.CellRange>> parsed =
                new Dictionary<string, List<LearnSite.Common.CoopAssign.CellRange>>(StringComparer.OrdinalIgnoreCase);
            if (!clear)
            {
                JObject ranges = jo["ranges"] as JObject;
                if (ranges == null)
                {
                    WriteJson("{\"ok\":false,\"message\":" + JsonString("没有收到分工内容") + "}");
                    return;
                }
                foreach (JProperty p in ranges.Properties())
                {
                    string mnum = (p.Name ?? "").Trim();
                    if (mnum.Length == 0) continue;
                    string text = p.Value == null ? "" : p.Value.ToString();
                    List<LearnSite.Common.CoopAssign.CellRange> list;
                    string err;
                    if (!LearnSite.Common.CoopAssign.TryParseList(text, out list, out err))
                    {
                        WriteJson("{\"ok\":false,\"message\":" + JsonString("学号 " + mnum + "：" + err) + "}");
                        return;
                    }
                    if (list.Count > 0) parsed[mnum] = list;
                }
            }

            string error;
            string byName = HttpUtility.UrlDecode(cook.Sname == null ? "" : cook.Sname);
            if (!LearnSite.Common.CoopAssign.Save(dir, gid, parsed, snum, byName, out error))
            {
                WriteJson("{\"ok\":false,\"message\":" + JsonString(error) + "}");
                return;
            }
            saved = true;
        }

        WriteState(dir, gid, snum, leader, saved, lid, lxid, cook);
    }

    private void WriteState(string dir, int gid, string snum, bool leader, bool saved, int lid, int lxid, LearnSite.Model.Cook cook)
    {
        DataTable roster = QueryRoster(cook.Sgrade, cook.Sclass, gid);
        LearnSite.Common.CoopAssign.Assignment assignment = LearnSite.Common.CoopAssign.Read(dir, gid);

        List<string[]> members = new List<string[]>();
        Dictionary<string, bool> seen = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
        if (roster != null)
        {
            foreach (DataRow row in roster.Rows)
            {
                string mnum = row["Snum"] == DBNull.Value ? "" : row["Snum"].ToString().Trim();
                if (mnum.Length == 0) continue;
                string mname = row["Sname"] == DBNull.Value ? "" : row["Sname"].ToString();
                bool mleader = row["Sleader"] != DBNull.Value && Convert.ToBoolean(row["Sleader"]);
                members.Add(new string[] { mnum, mname, mleader ? "1" : "0" });
                seen[mnum] = true;
            }
        }
        if (!seen.ContainsKey(snum))
        {
            string myName = HttpUtility.UrlDecode(cook.Sname == null ? "" : cook.Sname);
            members.Add(new string[] { snum, myName, leader ? "1" : "0" });
        }

        StringBuilder sb = new StringBuilder();
        sb.Append("{\"ok\":true,\"lid\":").Append(lid);
        sb.Append(",\"lxid\":").Append(lxid);
        sb.Append(",\"gid\":").Append(gid);
        sb.Append(",\"snum\":").Append(JsonString(snum));
        sb.Append(",\"leader\":").Append(leader ? "true" : "false");
        sb.Append(",\"saved\":").Append(saved ? "true" : "false");
        if (assignment != null)
        {
            sb.Append(",\"assign\":{\"by\":").Append(JsonString(assignment.By));
            sb.Append(",\"byName\":").Append(JsonString(assignment.ByName));
            sb.Append(",\"time\":").Append(JsonString(assignment.Time)).Append("}");
        }
        else
        {
            sb.Append(",\"assign\":null");
        }
        sb.Append(",\"members\":[");
        for (int i = 0; i < members.Count; i++)
        {
            if (i > 0) sb.Append(",");
            string mnum = members[i][0];
            string mname = members[i][1];
            bool mleader = members[i][2] == "1";
            List<LearnSite.Common.CoopAssign.CellRange> mine = null;
            if (assignment != null)
            {
                foreach (KeyValuePair<string, List<LearnSite.Common.CoopAssign.CellRange>> kv in assignment.Ranges)
                {
                    if (string.Equals(kv.Key, mnum, StringComparison.OrdinalIgnoreCase))
                    {
                        mine = kv.Value;
                        break;
                    }
                }
            }
            List<string> labels = LearnSite.Common.CoopAssign.Labels(mine);
            sb.Append("{\"snum\":").Append(JsonString(mnum));
            sb.Append(",\"sname\":").Append(JsonString(mname));
            sb.Append(",\"leader\":").Append(mleader ? "true" : "false");
            sb.Append(",\"isMe\":").Append(string.Equals(mnum, snum, StringComparison.OrdinalIgnoreCase) ? "true" : "false");
            sb.Append(",\"ranges\":[");
            for (int j = 0; j < labels.Count; j++)
            {
                if (j > 0) sb.Append(",");
                sb.Append(JsonString(labels[j]));
            }
            sb.Append("],\"text\":").Append(JsonString(string.Join(", ", labels.ToArray()))).Append("}");
        }
        sb.Append("]}");
        WriteJson(sb.ToString());
    }

    private static DataTable QueryRoster(int grade, int classNum, int group)
    {
        try
        {
            string sql = "SELECT Sid, Snum, Sname, Sleader FROM Students WHERE Sgrade=@g AND Sclass=@c AND Sgroup=@gid ORDER BY Sleader DESC, Snum";
            SqlParameter[] ps = new SqlParameter[] {
                new SqlParameter("@g", grade),
                new SqlParameter("@c", classNum),
                new SqlParameter("@gid", group)
            };
            DataSet ds = LearnSite.DBUtility.DbHelperSQL.Query(sql, ps);
            if (ds != null && ds.Tables.Count > 0) return ds.Tables[0];
        }
        catch
        {
        }
        return null;
    }

    private string ReadBody()
    {
        try
        {
            if (Request.ContentLength <= 0 || Request.ContentLength > 16384) return "";
            Stream input = Request.InputStream;
            try { input.Position = 0; }
            catch { }
            using (StreamReader reader = new StreamReader(input, Encoding.UTF8))
            {
                return reader.ReadToEnd();
            }
        }
        catch
        {
            return "";
        }
    }

    private static bool IsCoop(string mexample)
    {
        if (string.IsNullOrEmpty(mexample)) return false;
        string v = QueryValue(mexample, "coop").Trim().ToLowerInvariant();
        return v == "1" || v == "true" || v == "yes";
    }

    private static string QueryValue(string url, string key)
    {
        if (string.IsNullOrEmpty(url)) return "";
        int index = url.IndexOf('?');
        if (index < 0 || index == url.Length - 1) return "";
        System.Collections.Specialized.NameValueCollection nv = HttpUtility.ParseQueryString(url.Substring(index));
        return nv[key] == null ? "" : nv[key];
    }

    private static int ParseInt(string value)
    {
        int result;
        if (!string.IsNullOrEmpty(value) && int.TryParse(value.Trim(), out result) && result > 0) return result;
        return 0;
    }

    private static string JsonString(string value)
    {
        return "\"" + HttpUtility.JavaScriptStringEncode(value == null ? "" : value) + "\"";
    }

    private void WriteJson(string json)
    {
        Response.Write(json);
    }
}
