using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using LearnSite.DBUtility;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public partial class Teacher_zuowei : System.Web.UI.Page
{
    private const int MaxRows = 15;
    private const int MaxCols = 8;

    private int _grade = 0;
    private int _class = 0;
    private int _rows = 6;
    private int _cols = 8;
    private DataTable _students = null;
    private List<SeatItem> _items = new List<SeatItem>();

    /// <summary>座位项：Px=列、Py=行（均从 1 开始）</summary>
    private class SeatItem
    {
        public int sid { get; set; }
        public string snum { get; set; }
        public string name { get; set; }
        public int px { get; set; }
        public int py { get; set; }
    }

    /// <summary>给前端初始化的 JSON（HFseatData 的内容）</summary>
    public string ZwJson
    {
        get
        {
            string v = HFseatData.Value;
            if (!string.IsNullOrEmpty(v))
            {
                try
                {
                    JToken t = JToken.Parse(v);
                    return JsonConvert.SerializeObject(t, new JsonSerializerSettings
                    {
                        StringEscapeHandling = StringEscapeHandling.EscapeHtml
                    });
                }
                catch { }
            }
            return "{\"rows\":6,\"cols\":8,\"students\":[],\"items\":[]}";
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        if (!ResolveClass())
        {
            return;
        }
        LblClass.Text = _grade + " 年级 " + _class + " 班";
        if (!IsPostBack)
        {
            LoadData();
            BindSizeSelectors();
            BindPayload();
        }
    }

    /// <summary>从查询串或 Session 解析当前班级，取不到时回到上课页</summary>
    private bool ResolveClass()
    {
        int g = 0, c = 0;
        int.TryParse(Request.QueryString["wgrade"], out g);
        int.TryParse(Request.QueryString["wclass"], out c);
        if (g <= 0 || c <= 0)
        {
            LearnSite.Model.TeaCook tcook = new LearnSite.Model.TeaCook();
            string Hid = tcook.Hid.ToString();
            int.TryParse(Convert.ToString(Session[Hid + "grade"]), out g);
            int.TryParse(Convert.ToString(Session[Hid + "class"]), out c);
        }
        if (g <= 0 || c <= 0)
        {
            Response.Redirect("~/teacher/start.aspx", true);
            return false;
        }
        _grade = g;
        _class = c;
        return true;
    }

    private DataTable LoadStudents()
    {
        LearnSite.BLL.Students sbll = new LearnSite.BLL.Students();
        return sbll.GetStudentsSnumSidSname(_grade, _class).Tables[0];
    }

    /// <summary>读取已保存的行/列与座位项；迁移未执行时保持默认值，不阻塞页面</summary>
    private void LoadData()
    {
        _students = LoadStudents();
        try
        {
            DataTable lt = DbHelperSQL.Query("SELECT TOP 1 Slrows,Slcols FROM SeatLayout WHERE Sgrade="
                + _grade + " AND Sclass=" + _class).Tables[0];
            if (lt.Rows.Count > 0)
            {
                _rows = Clamp(ToInt(lt.Rows[0]["Slrows"]), 1, MaxRows);
                _cols = Clamp(ToInt(lt.Rows[0]["Slcols"]), 1, MaxCols);
            }

            DataTable di = DbHelperSQL.Query("SELECT Sid,Snum,Sname,Px,Py FROM SeatLayoutItem WHERE Sgrade="
                + _grade + " AND Sclass=" + _class + " ORDER BY Py ASC, Px ASC").Tables[0];
            foreach (DataRow r in di.Rows)
            {
                _items.Add(new SeatItem
                {
                    sid = ToInt(r["Sid"]),
                    snum = Convert.ToString(r["Snum"]),
                    name = Convert.ToString(r["Sname"]),
                    px = ToInt(r["Px"]),
                    py = ToInt(r["Py"])
                });
            }
        }
        catch
        {
            // 表尚未创建（迁移未执行）时按默认 6×8 打开
        }
    }

    private void BindSizeSelectors()
    {
        DDLRows.Items.Clear();
        for (int i = 1; i <= MaxRows; i++)
        {
            DDLRows.Items.Add(new ListItem(i.ToString(), i.ToString()));
        }
        DDLCols.Items.Clear();
        for (int i = 1; i <= MaxCols; i++)
        {
            DDLCols.Items.Add(new ListItem(i.ToString(), i.ToString()));
        }
        DDLRows.SelectedValue = _rows.ToString();
        DDLCols.SelectedValue = _cols.ToString();
    }

    private void BindPayload()
    {
        HFseatData.Value = SerializePayload(_rows, _cols, StudentList(_students), _items);
    }

    private static List<object> StudentList(DataTable dt)
    {
        List<object> list = new List<object>();
        if (dt != null)
        {
            foreach (DataRow r in dt.Rows)
            {
                list.Add(new
                {
                    sid = ToInt(r["Sid"]),
                    snum = Convert.ToString(r["Snum"]),
                    name = Convert.ToString(r["Sname"])
                });
            }
        }
        return list;
    }

    private static string SerializePayload(int rows, int cols, List<object> students, List<SeatItem> items)
    {
        var payload = new { rows = rows, cols = cols, students = students, items = items };
        return JsonConvert.SerializeObject(payload, new JsonSerializerSettings
        {
            StringEscapeHandling = StringEscapeHandling.EscapeHtml
        });
    }

    protected void BtnSave_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable students = LoadStudents();
            Dictionary<string, DataRow> map = new Dictionary<string, DataRow>(StringComparer.OrdinalIgnoreCase);
            foreach (DataRow r in students.Rows)
            {
                string num = Convert.ToString(r["Snum"]).Trim();
                if (num != "" && !map.ContainsKey(num))
                {
                    map[num] = r;
                }
            }

            JObject jo = JObject.Parse(HFseatData.Value);
            int rows = Clamp(ToInt(jo["rows"]), 1, MaxRows);
            int cols = Clamp(ToInt(jo["cols"]), 1, MaxCols);

            List<SeatItem> items = new List<SeatItem>();
            HashSet<string> usedCell = new HashSet<string>();
            HashSet<string> usedNum = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            JArray arr = jo["items"] as JArray;
            if (arr != null)
            {
                foreach (JToken t in arr)
                {
                    string snum = Convert.ToString(t["snum"]).Trim();
                    int px = ToInt(t["px"]);
                    int py = ToInt(t["py"]);
                    if (snum == "" || px < 1 || px > cols || py < 1 || py > rows)
                    {
                        continue;
                    }
                    DataRow sr;
                    if (!map.TryGetValue(snum, out sr))
                    {
                        continue;
                    }
                    string key = px + "_" + py;
                    if (usedCell.Contains(key) || usedNum.Contains(snum))
                    {
                        continue;
                    }
                    usedCell.Add(key);
                    usedNum.Add(snum);
                    items.Add(new SeatItem
                    {
                        sid = ToInt(sr["Sid"]),
                        snum = snum,
                        name = Convert.ToString(sr["Sname"]),
                        px = px,
                        py = py
                    });
                }
            }

            SaveLayout(rows, cols, items);

            _students = students;
            _rows = rows;
            _cols = cols;
            HFseatData.Value = SerializePayload(rows, cols, StudentList(students), items);
            LblMsg.CssClass = "zw-msg-ok";
            LblMsg.Text = "座位布局已保存（" + rows + " 行 × " + cols + " 列，已入座 " + items.Count + " 人）";
        }
        catch (Exception ex)
        {
            LblMsg.CssClass = "zw-msg-err";
            LblMsg.Text = "保存失败：" + ex.Message;
        }
    }

    private void SaveLayout(int rows, int cols, List<SeatItem> items)
    {
        int exist = DbHelperSQL.FindNum("SELECT COUNT(*) FROM SeatLayout WHERE Sgrade="
            + _grade + " AND Sclass=" + _class);
        if (exist > 0)
        {
            DbHelperSQL.ExecuteSql("UPDATE SeatLayout SET Slrows=" + rows + ",Slcols=" + cols
                + ",Slupdate=GETDATE() WHERE Sgrade=" + _grade + " AND Sclass=" + _class);
        }
        else
        {
            DbHelperSQL.ExecuteSql("INSERT INTO SeatLayout (Sgrade,Sclass,Slrows,Slcols,Slupdate) VALUES ("
                + _grade + "," + _class + "," + rows + "," + cols + ",GETDATE())");
        }

        DbHelperSQL.ExecuteSql("DELETE FROM SeatLayoutItem WHERE Sgrade=" + _grade + " AND Sclass=" + _class);
        foreach (SeatItem it in items)
        {
            string sid = it.sid > 0 ? it.sid.ToString() : "NULL";
            string snum = SqlText(it.snum, 50);
            string name = SqlText(it.name, 50);
            DbHelperSQL.ExecuteSql("INSERT INTO SeatLayoutItem (Sgrade,Sclass,Sid,Snum,Sname,Px,Py) VALUES ("
                + _grade + "," + _class + "," + sid + ",N'" + snum + "',N'" + name + "',"
                + it.px + "," + it.py + ")");
        }
    }

    private static string SqlText(string s, int maxLen)
    {
        if (s == null) return "";
        s = s.Trim();
        if (s.Length > maxLen) s = s.Substring(0, maxLen);
        return s.Replace("'", "''");
    }

    private static int Clamp(int v, int min, int max)
    {
        if (v < min) return min;
        if (v > max) return max;
        return v;
    }

    private static int ToInt(object v)
    {
        if (v == null || v == DBNull.Value) return 0;
        int n;
        return int.TryParse(Convert.ToString(v), out n) ? n : 0;
    }
}
