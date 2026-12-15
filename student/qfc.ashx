<%@ WebHandler Language="C#" Class="qfc" %>

using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

/// <summary>
/// 数据收集表接口：POST 提交（同一学生重复提交为修改）/ GET 回填自己的 / GET scope=all 给老师大屏。
/// 学生身份一律取 cookie，忽略前端传的 sid/姓名/班级/小组；老师读全量必须是自己创建的收集表。
/// </summary>
public class qfc : IHttpHandler
{
    /// <summary>单次提交 JSON 的长度上限（字符）</summary>
    private const int MaxDataChars = 256 * 1024;

    /// <summary>已被老师批阅（打过数据分）的提交不允许学生再改时给出的提示</summary>
    private const string GradedMessage = "此文件已被老师批阅，无法重新提交。";

    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentEncoding = Encoding.UTF8;
        context.Response.Charset = "utf-8";
        context.Response.ContentType = "application/json; charset=utf-8";
        context.Response.Cache.SetCacheability(HttpCacheability.NoCache);

        int qid = ParsePositiveInt(context.Request["qid"]);
        if (qid <= 0)
        {
            WriteJson(context, new { success = false, code = "notfound", msg = "缺少收集表 id" });
            return;
        }

        try
        {
            LearnSite.BLL.QfTask taskBll = new LearnSite.BLL.QfTask();
            LearnSite.Model.QfTask task = taskBll.GetModel(qid);
            if (task == null)
            {
                WriteJson(context, new { success = false, code = "notfound", msg = "收集表不存在" });
                return;
            }

            if ("POST".Equals(context.Request.HttpMethod, StringComparison.OrdinalIgnoreCase))
                Submit(context, task);
            else
                Read(context, task);
        }
        catch (Exception ex)
        {
            WriteJson(context, new { success = false, code = "error", msg = Sanitize(ex.Message) });
        }
    }

    public bool IsReusable
    {
        get { return false; }
    }

    #region  学生提交

    private void Submit(HttpContext context, LearnSite.Model.QfTask task)
    {
        if (!LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            WriteJson(context, new { success = false, code = "unauthorized", msg = "请先登录学生账号" });
            return;
        }

        if (task.Qpublish == 1)
        {
            WriteJson(context, new { success = false, code = "closed", msg = "该收集表已停止收集" });
            return;
        }

        string raw = ReadSubmittedData(context);
        if (string.IsNullOrEmpty(raw))
        {
            WriteJson(context, new { success = false, code = "bad_data", msg = "没有收到 data 内容" });
            return;
        }
        if (raw.Length > MaxDataChars)
        {
            WriteJson(context, new { success = false, code = "too_large", msg = "提交内容过大" });
            return;
        }

        JObject obj;
        try
        {
            obj = JObject.Parse(raw);
        }
        catch
        {
            WriteJson(context, new { success = false, code = "bad_data", msg = "data 必须是 JSON 对象" });
            return;
        }

        LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
        int sid = cook.Sid;
        if (sid <= 0)
        {
            WriteJson(context, new { success = false, code = "unauthorized", msg = "无法识别学生身份" });
            return;
        }

        string snum = context.Server.UrlDecode(cook.Snum ?? "");
        string sname = context.Server.UrlDecode(cook.Sname ?? "");

        LearnSite.BLL.QfData dataBll = new LearnSite.BLL.QfData();

        // 老师已在「详细收集页」给这份提交打了数据分（Dscore>=0）：锁定，学生不能再改
        LearnSite.Model.QfData exist = dataBll.GetModelByQidSid(task.Qid, sid);
        if (exist != null && exist.Dscore >= 0)
        {
            WriteJson(context, new { success = false, code = "graded", msg = GradedMessage });
            return;
        }

        int did = 0;
        bool updated;
        try
        {
            updated = dataBll.Submit(task.Qid, sid, snum, sname, cook.Sgrade, cook.Sclass, cook.Sgroup,
                obj.ToString(Formatting.None), context.Request.UserHostAddress, out did);
        }
        catch (Exception ex)
        {
            // 唯一约束兜底：后端重试也失败时报错，避免前端误以为成功
            WriteJson(context, new { success = false, code = "error", msg = Sanitize(ex.Message) });
            return;
        }

        // 积分：计分表（Qaswork=1）按得分折作品分（10 分制，最高 4 分）；不计分表发学案环节分
        try
        {
            int qfGot = 0, qfFull = 0;
            bool hasQfScore = LearnSite.Common.QfScore.TryParse(obj.ToString(Formatting.None), out qfGot, out qfFull);
            LearnSite.Common.PointEngine.OnQfSubmitted(sid, task.Qcid, task.Qid, task.Qaswork == 1,
                hasQfScore ? qfGot : -1, qfFull > 0 ? qfFull : task.Qfull);
        }
        catch { }

        // 补登课堂活动完成记录（含停留秒数），供 teacher/learnrate.aspx 统计
        try
        {
            int lid = FindLidByQid(task.Qid, task.Qcid);
            new LearnSite.BLL.MenuWorks().MarkDone(cook.Sid, lid, cook.LoginTime);
        }
        catch
        {
            // 统计补登失败不影响提交结果
        }

        // 计入 start.aspx 的「已经提交作品」：收集表不写 Works，单独更新今天签到行的 Qwork
        try
        {
            new LearnSite.BLL.Signin().UpdateQworkByQf(cook.Sid, task.Qid);
        }
        catch
        {
            // 计数失败不影响提交结果
        }

        // 回显用（落库由 Bll 完成）：让支架能立刻显示"你得了 7 / 18"，
        // 认不出分时不回带 score 字段，支架据此不显示即可。
        int got = 0, full = 0;
        bool hasScore = LearnSite.Common.QfScore.TryParse(obj.ToString(Formatting.None), out got, out full);
        int showFull = full > 0 ? full : (task.Qfull > 0 ? task.Qfull : 0);

        WriteJson(context, new
        {
            success = true,
            did = did,
            updated = updated,
            graded = hasScore,
            score = hasScore ? (int?)got : null,
            full = showFull,
            time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        });
    }

    /// <summary>
    /// 取提交内容：支持 {action:"submit",data:{...}} 包装体，也支持直接提交数据对象
    /// </summary>
    private static string ReadSubmittedData(HttpContext context)
    {
        string raw = context.Request.Form["data"];
        if (string.IsNullOrEmpty(raw))
        {
            try
            {
                using (StreamReader reader = new StreamReader(context.Request.InputStream, Encoding.UTF8))
                {
                    raw = reader.ReadToEnd();
                }
            }
            catch
            {
                raw = "";
            }
        }

        if (string.IsNullOrEmpty(raw))
            return "";

        try
        {
            JObject wrapper = JObject.Parse(raw);
            JToken data = wrapper["data"];
            if (data != null && wrapper["action"] != null)
            {
                if (data.Type == JTokenType.Object)
                    return data.ToString(Formatting.None);
                return "";
            }
            return wrapper.ToString(Formatting.None);
        }
        catch
        {
            return raw;
        }
    }

    #endregion  学生提交

    #region  读取

    private void Read(HttpContext context, LearnSite.Model.QfTask task)
    {
        string scope = (context.Request["scope"] ?? "mine").Trim().ToLowerInvariant();
        if (scope == "all")
            ReadAll(context, task);
        else
            ReadMine(context, task);
    }

    /// <summary>
    /// 学生读自己：用于 H5 打开时回填上次提交
    /// </summary>
    private void ReadMine(HttpContext context, LearnSite.Model.QfTask task)
    {
        // 同一浏览器同时有教师和学生 cookie 时，显式带 sid 说明是教师端「详细收集页」
        // 在读取上方选中的学生：必须走教师预览，否则会按学生 cookie 返回同浏览器登录的那个学生。
        // ReadForTeacherPreview 内部会再次校验教师身份、sid 与收集表归属，学生无法用 sid 越权。
        if (ParsePositiveInt(context.Request["sid"]) > 0 && LearnSite.Common.CookieHelp.IsTeacherLogin())
        {
            ReadForTeacherPreview(context, task);
            return;
        }

        if (!LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            ReadForTeacherPreview(context, task);
            return;
        }

        LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
        LearnSite.Model.QfData mine = new LearnSite.BLL.QfData().GetModelByQidSid(task.Qid, cook.Sid);

        object mineObj = null;
        if (mine != null)
        {
            mineObj = new
            {
                did = mine.Did,
                // 支架回填时能顺手显示"上次得分"：score 为 null 表示这张表没判分
                score = mine.Dscore,
                full = mine.Dfull,
                time = mine.Dtime.ToString("yyyy-MM-dd HH:mm:ss"),
                data = LearnSite.BLL.QfData.UnwrapData(mine.Ddata)
            };
        }

        WriteJson(context, new
        {
            success = true,
            task = TaskJson(task),
            // 已批阅（Dscore>=0）时学生收集页要显示提示并禁止再提交
            graded = mine != null && mine.Dscore >= 0,
            gradedMsg = GradedMessage,
            me = new
            {
                sid = cook.Sid,
                snum = context.Server.UrlDecode(cook.Snum ?? ""),
                sname = context.Server.UrlDecode(cook.Sname ?? ""),
                grade = cook.Sgrade,
                cls = cook.Sclass,
                group = cook.Sgroup
            },
            mine = mineObj
        });
    }

    /// <summary>
    /// 老师按 sid 读某个学生的提交：教师端「详细收集页」用它把学生填的内容回填到收集页模板里。
    /// 只允许收集表的创建老师读，且必须显式传 sid。
    /// </summary>
    private void ReadForTeacherPreview(HttpContext context, LearnSite.Model.QfTask task)
    {
        if (!LearnSite.Common.CookieHelp.IsTeacherLogin())
        {
            WriteJson(context, new { success = false, code = "unauthorized", msg = "请先登录学生账号" });
            return;
        }

        int sid = ParsePositiveInt(context.Request["sid"]);
        if (sid <= 0)
        {
            WriteJson(context, new { success = false, code = "bad_request", msg = "缺少学生 id" });
            return;
        }

        int hid = new LearnSite.Model.TeaCook().Hid;
        if (!new LearnSite.BLL.QfTask().IsOwner(task.Qid, hid))
        {
            WriteJson(context, new { success = false, code = "forbidden", msg = "该收集表不属于当前教师" });
            return;
        }

        LearnSite.Model.QfData submission = new LearnSite.BLL.QfData().GetModelByQidSid(task.Qid, sid);

        object mineObj = null;
        object meObj = null;
        if (submission != null)
        {
            mineObj = new
            {
                did = submission.Did,
                time = submission.Dtime.ToString("yyyy-MM-dd HH:mm:ss"),
                data = LearnSite.BLL.QfData.UnwrapData(submission.Ddata)
            };
            meObj = new
            {
                sid = submission.Dsid,
                snum = submission.Dsnum ?? "",
                sname = submission.Dsname ?? "",
                grade = submission.Dgrade,
                cls = submission.Dclass,
                group = submission.Dgroup
            };
        }

        WriteJson(context, new
        {
            success = true,
            preview = true,
            task = TaskJson(task),
            graded = submission != null && submission.Dscore >= 0,
            gradedMsg = GradedMessage,
            me = meObj,
            mine = mineObj
        });
    }

    /// <summary>
    /// 老师读全量：只允许读自己创建的收集表
    /// </summary>
    private void ReadAll(HttpContext context, LearnSite.Model.QfTask task)
    {
        if (!LearnSite.Common.CookieHelp.IsTeacherLogin())
        {
            WriteJson(context, new { success = false, code = "unauthorized", msg = "请先登录教师账号" });
            return;
        }

        int hid = new LearnSite.Model.TeaCook().Hid;
        LearnSite.BLL.QfTask taskBll = new LearnSite.BLL.QfTask();
        if (!taskBll.IsOwner(task.Qid, hid))
        {
            WriteJson(context, new { success = false, code = "forbidden", msg = "该收集表不属于当前教师" });
            return;
        }

        int grade = ParsePositiveInt(context.Request["grade"]);
        int classNum = ParsePositiveInt(context.Request["class"]);

        LearnSite.BLL.QfData dataBll = new LearnSite.BLL.QfData();
        DataSet ds = dataBll.GetListByQid(task.Qid, grade, classNum);
        DataTable dt = ds == null ? null : ds.Tables[0];

        List<KeyValuePair<string, string>> fields = LearnSite.BLL.QfData.ResolveFields(task.Qschema, dt);
        List<object> fieldList = new List<object>();
        foreach (KeyValuePair<string, string> f in fields)
            fieldList.Add(new { key = f.Key, label = f.Value });

        List<object> submissions = new List<object>();
        if (dt != null)
        {
            foreach (DataRow row in dt.Rows)
            {
                submissions.Add(new
                {
                    did = ToInt(row["Did"]),
                    sid = ToInt(row["Dsid"]),
                    snum = Str(row["Dsnum"]),
                    sname = Str(row["Dsname"]),
                    grade = ToInt(row["Dgrade"]),
                    cls = ToInt(row["Dclass"]),
                    group = ToInt(row["Dgroup"]),
                    // score = 服务端从 data 里解析的得分（null = 没判分），full = 本人快照/表级满分
                    score = (row["Dscore"] == DBNull.Value ? (int?)null : Convert.ToInt32(row["Dscore"])),
                    full = ToInt(row["Dfull"]),
                    time = Str(row["Dtime"]),
                    data = LearnSite.BLL.QfData.UnwrapData(Str(row["Ddata"]))
                });
            }
        }

        WriteJson(context, new
        {
            success = true,
            task = TaskJson(task),
            fields = fieldList,
            total = submissions.Count,
            submissions = submissions
        });
    }

    private static object TaskJson(LearnSite.Model.QfTask task)
    {
        return new
        {
            qid = task.Qid,
            title = task.Qtitle,
            cid = task.Qcid,
            publish = task.Qpublish
        };
    }

    #endregion  读取

    #region  小工具

    /// <summary>数据收集表对应的导航栏目 Lid（ListMenu.Ltype=40 且 Lxid=收集表 id）</summary>
    private static int FindLidByQid(int qid, int cid)
    {
        string sql = "select top 1 Lid from ListMenu where Ltype=40 and Lxid="
            + qid.ToString()
            + (cid > 0 ? " and Lcid=" + cid.ToString() : "")
            + " order by Lid desc";
        DataTable dt = LearnSite.DBUtility.DbHelperSQL.Query(sql).Tables[0];
        return dt != null && dt.Rows.Count > 0 ? ToInt(dt.Rows[0][0]) : 0;
    }

    private static int ParsePositiveInt(string value)
    {
        int parsed;
        return int.TryParse(value, out parsed) && parsed > 0 ? parsed : 0;
    }

    private static int ToInt(object value)
    {
        if (value == null)
            return 0;
        int parsed;
        return int.TryParse(value.ToString(), out parsed) ? parsed : 0;
    }

    private static string Str(object value)
    {
        return value == null ? "" : value.ToString();
    }

    private static string Sanitize(string message)
    {
        return (message ?? "").Replace("\"", "'").Replace("\r", " ").Replace("\n", " ");
    }

    private static void WriteJson(HttpContext context, object payload)
    {
        context.Response.Write(JsonConvert.SerializeObject(payload));
    }

    #endregion  小工具
}