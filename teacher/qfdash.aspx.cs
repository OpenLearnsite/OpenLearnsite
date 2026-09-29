using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using Newtonsoft.Json;

/// <summary>
/// 收集数据汇总大屏：有上传模板（绑定学案时在 ~/store/{学案id}/qftpl{收集表id}.html，
/// 未绑定时在 App_Data/qftpl/{qid}/template.html）就渲染模板并把数据以
/// window.QF_DATA 注入；没模板就用内置表格视图（10 秒自动刷新）。
/// 只允许收集表的创建老师查看。
/// </summary>
public partial class Teacher_qfdash : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();

        int qid = ParsePositiveInt(Request.QueryString["qid"]);
        if (qid <= 0)
        {
            OutputNotice("缺少收集表 id。");
            return;
        }

        LearnSite.BLL.QfTask taskBll = new LearnSite.BLL.QfTask();
        LearnSite.Model.QfTask task = taskBll.GetModel(qid);
        if (task == null)
        {
            OutputNotice("收集表不存在或已被删除。");
            return;
        }

        int hid = new LearnSite.Model.TeaCook().Hid;
        if (!taskBll.IsOwner(qid, hid))
        {
            OutputNotice("该收集表不属于当前教师账号。");
            return;
        }

        LearnSite.BLL.QfData dataBll = new LearnSite.BLL.QfData();
        DataTable dt = dataBll.GetListByQid(qid, 0, 0).Tables[0];
        List<KeyValuePair<string, string>> fields = LearnSite.BLL.QfData.ResolveFields(task.Qschema, dt);

        List<object> fieldList = new List<object>();
        foreach (KeyValuePair<string, string> f in fields)
            fieldList.Add(new { key = f.Key, label = f.Value });

        List<object> rows = new List<object>();
        foreach (DataRow row in dt.Rows)
        {
            rows.Add(new
            {
                did = ToInt(row["Did"]),
                snum = Str(row["Dsnum"]),
                sname = Str(row["Dsname"]),
                grade = ToInt(row["Dgrade"]),
                cls = ToInt(row["Dclass"]),
                group = ToInt(row["Dgroup"]),
                time = Str(row["Dtime"]),
                data = LearnSite.BLL.QfData.UnwrapData(Str(row["Ddata"]))
            });
        }

        string api = ResolveUrl("~/student/qfc.ashx");
        string studentPage = ResolveUrl("~/student/qf.aspx") + "?qid=" + qid;
        string managePage = ResolveUrl("~/teacher/qfmanage.aspx") + "?qid=" + qid;

        string qfData = JsonConvert.SerializeObject(new
        {
            qid = task.Qid,
            title = task.Qtitle,
            cid = task.Qcid,
            publish = task.Qpublish,
            count = rows.Count,
            fields = fieldList,
            rows = rows
        });

        string inject = "<script>window.QF_ID=" + qid
            + ";window.QF_API=" + JsonConvert.SerializeObject(api)
            + ";window.QF_STUDENT=" + JsonConvert.SerializeObject(studentPage)
            + ";window.QF_DATA=" + qfData + ";</script>";

        string html;
        if (LearnSite.Common.QfTemplateHelper.DashExists(qid, task.Qcid))
        {
            html = LearnSite.Common.QfTemplateHelper.InjectScript(LearnSite.Common.QfTemplateHelper.ReadDash(qid, task.Qcid), inject);
            if (string.IsNullOrEmpty(html))
                html = BuildDefaultView(task, managePage, studentPage, inject);
        }
        else
        {
            html = BuildDefaultView(task, managePage, studentPage, inject);
        }

        Response.Clear();
        Response.ContentType = "text/html";
        Response.ContentEncoding = Encoding.UTF8;
        Response.Charset = "utf-8";
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        Response.Write(html);
        Response.End();
    }

    /// <summary>
    /// 内置视图：没有上传模板时的兜底大屏，直接从 window.QF_DATA 渲染，每 10 秒拉一次接口刷新。
    /// 所有学生内容都用 textContent 写入，避免存储型 XSS。
    /// </summary>
    private string BuildDefaultView(LearnSite.Model.QfTask task, string managePage, string studentPage, string inject)
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("<!DOCTYPE html><html><head><meta charset=\"utf-8\" />");
        sb.Append("<meta name=\"viewport\" content=\"width=device-width,initial-scale=1\" />");
        sb.Append("<title>");
        sb.Append(HttpUtility.HtmlEncode(task.Qtitle ?? "数据收集"));
        sb.Append(" - 汇总大屏</title><style>");
        sb.Append("body{margin:0;background:#f1f5f9;font-family:-apple-system,'Microsoft YaHei',sans-serif;color:#0f172a;}");
        sb.Append(".wrap{padding:18px 22px;}");
        sb.Append(".bar{display:flex;flex-wrap:wrap;align-items:center;gap:12px;margin-bottom:14px;}");
        sb.Append(".bar h1{font-size:19px;margin:0;}");
        sb.Append(".bar .muted{color:#64748b;font-size:13px;}");
        sb.Append(".bar a{font-size:13px;color:#2563eb;text-decoration:none;}");
        sb.Append(".bar a:hover{text-decoration:underline;}");
        sb.Append("select{padding:5px 9px;border:1px solid #cbd5e1;border-radius:6px;font-size:13px;background:#fff;}");
        sb.Append(".box{background:#fff;border:1px solid #e2e8f0;border-radius:10px;overflow:auto;max-height:78vh;}");
        sb.Append("table{border-collapse:collapse;width:100%;font-size:14px;}");
        sb.Append("th,td{border-bottom:1px solid #eef2f7;padding:8px 12px;text-align:left;white-space:nowrap;}");
        sb.Append("th{position:sticky;top:0;background:#f8fafc;font-weight:600;font-size:13px;color:#475569;}");
        sb.Append("tbody tr:hover{background:#f8fbff;}");
        sb.Append(".empty{padding:40px;text-align:center;color:#94a3b8;font-size:14px;}");
        sb.Append("</style></head><body><div class=\"wrap\">");
        sb.Append("<div class=\"bar\"><h1>");
        sb.Append(HttpUtility.HtmlEncode(task.Qtitle ?? "数据收集"));
        sb.Append("</h1><span class=\"muted\">收集表 id：<b>");
        sb.Append(task.Qid);
        sb.Append("</b>　已提交：<b id=\"qfcnt\">0</b> 人</span>");
        sb.Append("<span class=\"muted\">年级 <select id=\"qfg\"><option value=\"\">全部</option></select> 班级 <select id=\"qfc\"><option value=\"\">全部</option></select></span>");
        sb.Append("<span style=\"flex:1\"></span>");
        sb.Append("<a href=\"");
        sb.Append(HttpUtility.HtmlEncode(managePage));
        sb.Append("\">收集表管理</a><a href=\"");
        sb.Append(HttpUtility.HtmlEncode(studentPage));
        sb.Append("\" target=\"_blank\">学生收集页</a></div>");
        sb.Append("<div class=\"box\"><table><thead><tr id=\"qfhead\"></tr></thead><tbody id=\"qfbody\"></tbody></table>");
        sb.Append("<div class=\"empty\" id=\"qfempty\" style=\"display:none;\">暂时还没有学生提交</div></div></div>");
        sb.Append(inject);
        sb.Append(DefaultViewScript);
        sb.Append("</body></html>");
        return sb.ToString();
    }

    /// <summary>
    /// 内置视图前端脚本：渲染 window.QF_DATA、按年级/班级本地筛选、每 10 秒拉接口刷新
    /// </summary>
    private const string DefaultViewScript = @"
<script>
(function () {
  var all = (window.QF_DATA && window.QF_DATA.rows) || [];
  var fields = (window.QF_DATA && window.QF_DATA.fields) || [];
  var fixed = ['学号', '姓名', '班级', '小组', '提交时间'];

  function cell(text) {
    var td = document.createElement('td');
    td.textContent = text === null || text === undefined ? '' : String(text);
    return td;
  }

  function cellValue(row, key) {
    var v = row.data && row.data[key];
    if (v === null || v === undefined) return '';
    if (typeof v === 'object') return JSON.stringify(v);
    return v;
  }

  function head() {
    var tr = document.getElementById('qfhead');
    tr.innerHTML = '';
    fixed.forEach(function (t) {
      var th = document.createElement('th');
      th.textContent = t;
      tr.appendChild(th);
    });
    fields.forEach(function (f) {
      var th = document.createElement('th');
      th.textContent = f.label || f.key;
      tr.appendChild(th);
    });
  }

  function gradeOptions() {
    var g = {}, c = {};
    all.forEach(function (r) {
      if (r.grade) g[r.grade] = 1;
      if (r.cls) c[r.grade + '-' + r.cls] = 1;
    });
    var selG = document.getElementById('qfg');
    Object.keys(g).sort().forEach(function (k) {
      var o = document.createElement('option'); o.value = k; o.textContent = k + '年级'; selG.appendChild(o);
    });
    var selC = document.getElementById('qfc');
    Object.keys(c).sort().forEach(function (k) {
      var p = k.split('-');
      var o = document.createElement('option'); o.value = k; o.textContent = p[1] + '班'; selC.appendChild(o);
    });
  }

  function render() {
    var g = document.getElementById('qfg').value;
    var c = document.getElementById('qfc').value;
    var list = all.filter(function (r) {
      if (g && String(r.grade) !== g) return false;
      if (c && (r.grade + '-' + r.cls) !== c) return false;
      return true;
    });
    var tbody = document.getElementById('qfbody');
    tbody.innerHTML = '';
    list.forEach(function (r) {
      var tr = document.createElement('tr');
      tr.appendChild(cell(r.snum));
      tr.appendChild(cell(r.sname));
      tr.appendChild(cell(r.cls ? r.cls + '班' : ''));
      tr.appendChild(cell(r.group ? r.group + '组' : ''));
      tr.appendChild(cell(r.time));
      fields.forEach(function (f) { tr.appendChild(cell(cellValue(r, f.key))); });
      tbody.appendChild(tr);
    });
    document.getElementById('qfcnt').textContent = list.length;
    document.getElementById('qfempty').style.display = list.length ? 'none' : 'block';
  }

  function refresh() {
    var url = (window.QF_API || '/student/qfc.ashx') + '?qid=' + window.QF_ID + '&scope=all&_=' + new Date().getTime();
    fetch(url, { credentials: 'same-origin' })
      .then(function (r) { return r.json(); })
      .then(function (d) {
        if (!d || !d.success) return;
        all = d.submissions || [];
        fields = d.fields || [];
        head();
        render();
      })
      .catch(function () { });
  }

  document.getElementById('qfg').addEventListener('change', render);
  document.getElementById('qfc').addEventListener('change', render);

  gradeOptions();
  head();
  render();
  setInterval(refresh, 10000);
})();
</script>";

    private void OutputNotice(string message)
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("<!DOCTYPE html><html><head><meta charset=\"utf-8\" /><title>汇总大屏</title></head>");
        sb.Append("<body style=\"margin:0;font-family:-apple-system,'Microsoft YaHei',sans-serif;background:#f8fafc;\">");
        sb.Append("<div style=\"max-width:520px;margin:16vh auto;padding:28px;background:#fff;border:1px solid #e2e8f0;border-radius:12px;text-align:center;\">");
        sb.Append("<div style=\"font-size:17px;color:#0f172a;margin-bottom:8px;\">无法打开汇总大屏</div>");
        sb.Append("<div style=\"font-size:14px;color:#64748b;line-height:1.7;\">");
        sb.Append(HttpUtility.HtmlEncode(message ?? ""));
        sb.Append("</div></div></body></html>");

        Response.Clear();
        Response.ContentType = "text/html";
        Response.ContentEncoding = Encoding.UTF8;
        Response.Charset = "utf-8";
        Response.Write(sb.ToString());
        Response.End();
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
}