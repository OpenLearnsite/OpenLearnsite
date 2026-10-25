using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Newtonsoft.Json;

public partial class Teacher_scoresettings : System.Web.UI.Page
{
    private List<ScoreOption> AddOptions = new List<ScoreOption>();
    private List<ScoreOption> SubOptions = new List<ScoreOption>();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadScoreOptions();
            BindScoreOptions();
        }
        else
        {
            LoadScoreOptions();
            HandleAction();
            // 保存后重新以库为准刷新列表，避免只显示内存状态而掩盖写库失败
            LoadScoreOptions();
            BindScoreOptions();
        }
    }

    private void LoadScoreOptions()
    {
        string json = new LearnSite.BLL.GaugeScoreOption().GetJson();
        if (!string.IsNullOrEmpty(json))
        {
            try
            {
                ScoreOptionsData data = JsonConvert.DeserializeObject<ScoreOptionsData>(json);
                AddOptions = data.add ?? new List<ScoreOption>();
                SubOptions = data.sub ?? new List<ScoreOption>();
            }
            catch
            {
                InitDefaultOptions();
            }
        }
        else
        {
            InitDefaultOptions();
        }
    }

    private void InitDefaultOptions()
    {
        AddOptions = new List<ScoreOption>
        {
            new ScoreOption { name = "卫生优秀", score = 20, icon = "" },
            new ScoreOption { name = "纪律良好", score = 10, icon = "" },
            new ScoreOption { name = "积极表现", score = 15, icon = "" },
            new ScoreOption { name = "主动提问", score = 15, icon = "" },
            new ScoreOption { name = "作业优秀", score = 25, icon = "" },
            new ScoreOption { name = "帮助同学", score = 10, icon = "" }
        };

        SubOptions = new List<ScoreOption>
        {
            new ScoreOption { name = "凳子未放", score = 20, icon = "" },
            new ScoreOption { name = "乱扔垃圾", score = 50, icon = "" },
            new ScoreOption { name = "乱动电脑", score = 50, icon = "" },
            new ScoreOption { name = "迟到早退", score = 30, icon = "" },
            new ScoreOption { name = "上课说话", score = 15, icon = "" },
            new ScoreOption { name = "扰乱课堂", score = 40, icon = "" }
        };

        SaveScoreOptions();
    }

    private bool SaveScoreOptions()
    {
        // 快捷评语已入库（GaugeScoreOption 结构表）：整表替换
        List<LearnSite.Model.GaugeScoreOption> rows = new List<LearnSite.Model.GaugeScoreOption>();
        foreach (ScoreOption o in AddOptions)
        {
            rows.Add(new LearnSite.Model.GaugeScoreOption
            {
                Okind = "add",
                Oname = o.name,
                Oscore = o.score,
                Oicon = o.icon
            });
        }
        foreach (ScoreOption o in SubOptions)
        {
            rows.Add(new LearnSite.Model.GaugeScoreOption
            {
                Okind = "sub",
                Oname = o.name,
                Oscore = o.score,
                Oicon = o.icon
            });
        }
        return new LearnSite.BLL.GaugeScoreOption().SaveAll(rows);
    }

    /// <summary>图标最多保留 8 个字符（约 4 个 emoji），不超过 Oicon 列长度。</summary>
    private static string ClampIcon(string value)
    {
        string icon = (value ?? "").Trim();
        if (icon.Length > 8)
        {
            icon = icon.Substring(0, 8);
        }
        return icon;
    }

    /// <summary>成功提示里带上当前条数，便于确认确实写库了。</summary>
    private string Summary(string prefix)
    {
        return prefix + string.Format("当前共 {0} 条（加分 {1} / 扣分 {2}）。刷新 teacher/start.aspx 后生效。",
            AddOptions.Count + SubOptions.Count, AddOptions.Count, SubOptions.Count);
    }

    private void BindScoreOptions()
    {
        rptAddOptions.DataSource = AddOptions;
        rptAddOptions.DataBind();
        rptSubOptions.DataSource = SubOptions;
        rptSubOptions.DataBind();
        BindOptionPickers();
    }

    /// <summary>修改/删除下拉框直接列出当前库里的快捷评语，值为「add|名称」或「sub|名称」。</summary>
    private void BindOptionPickers()
    {
        DDLEditOption.Items.Clear();
        DDLDelOption.Items.Clear();
        DDLEditOption.Items.Add(new ListItem("— 选择评语 —", ""));
        DDLDelOption.Items.Add(new ListItem("— 选择评语 —", ""));
        foreach (ScoreOption o in AddOptions)
        {
            AddPickerItem(o, "add");
        }
        foreach (ScoreOption o in SubOptions)
        {
            AddPickerItem(o, "sub");
        }
    }

    private void AddPickerItem(ScoreOption o, string kind)
    {
        // 加分项按录入值显示（可为负）；扣分项统一显示为负值
        int value = kind == "add" ? o.score : -Math.Abs(o.score);
        string text = (value >= 0 ? "+" : "") + value + "  "
            + (string.IsNullOrEmpty(o.icon) ? "" : o.icon + " ") + o.name;
        string picked = kind + "|" + o.name;
        ListItem editItem = new ListItem(text, picked);
        editItem.Attributes["data-icon"] = o.icon ?? "";
        DDLEditOption.Items.Add(editItem);
        DDLDelOption.Items.Add(new ListItem(text, picked));
    }

    private static bool SplitPickerValue(string picked, out string kind, out string name)
    {
        kind = "";
        name = "";
        if (string.IsNullOrEmpty(picked))
        {
            return false;
        }
        int bar = picked.IndexOf('|');
        if (bar <= 0)
        {
            return false;
        }
        kind = picked.Substring(0, bar);
        name = picked.Substring(bar + 1);
        return name.Length > 0;
    }

    /// <summary>优先读表单提交值（不依赖 ViewState），取不到再退回 SelectedValue。</summary>
    private string GetPicked(DropDownList ddl)
    {
        string posted = Request.Form[ddl.UniqueID];
        if (!string.IsNullOrEmpty(posted))
        {
            return posted;
        }
        return ddl.SelectedValue;
    }

    private void HandleAction()
    {
        string action = Request.Form["Action"];
        if (action == "AddScoreOption")
        {
            AddScoreOption();
        }
        else if (action == "EditScoreOption")
        {
            EditScoreOption();
        }
        else if (action == "DeleteScoreOption")
        {
            DeleteScoreOption();
        }
    }

    private void AddScoreOption()
    {
        string type = Request.Form["ddlAddType"];
        string name = Request.Form["txtAddName"];
        string scoreStr = Request.Form["txtAddScore"];

        if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(scoreStr))
        {
            lblAddMsg.Text = "请填写完整的评分项信息！";
            return;
        }

        int score;
        if (!int.TryParse(scoreStr, out score) || score == 0)
        {
            lblAddMsg.Text = "请输入有效的分值（不能为 0，可填负整数）！";
            return;
        }

        if (type == "add")
        {
            AddOptions.Add(new ScoreOption { name = name, score = score, icon = ClampIcon(Request.Form["txtAddIcon"]) });
        }
        else
        {
            SubOptions.Add(new ScoreOption { name = name, score = score, icon = ClampIcon(Request.Form["txtAddIcon"]) });
        }

        if (!SaveScoreOptions())
        {
            lblAddMsg.CssClass = "score-msg";
            lblAddMsg.Text = "保存失败：请确认数据库连接正常、迁移 1.9.4.22 已执行。";
            return;
        }
        lblAddMsg.CssClass = "score-msg ok";
        lblAddMsg.Text = Summary("评分项添加成功！");
        lblEditMsg.Text = "";
        lblDelMsg.Text = "";
    }

    private void EditScoreOption()
    {
        string kind, oldName;
        if (!SplitPickerValue(GetPicked(DDLEditOption), out kind, out oldName))
        {
            lblEditMsg.Text = "请选择要修改的评分项！";
            return;
        }

        string newName = Request.Form["txtEditNewName"];
        string scoreStr = Request.Form["txtEditScore"];

        List<ScoreOption> options = kind == "add" ? AddOptions : SubOptions;
        ScoreOption option = options.Find(o => o.name == oldName);

        if (option == null)
        {
            lblEditMsg.Text = "未找到该评分项！";
            return;
        }

        if (!string.IsNullOrEmpty(newName))
        {
            option.name = newName;
        }

        // 图标框已预填当前图标：留空即清除，填写即替换
        option.icon = ClampIcon(Request.Form["txtEditIcon"]);

        if (!string.IsNullOrEmpty(scoreStr))
        {
            int score;
            if (int.TryParse(scoreStr, out score) && score != 0)
            {
                option.score = score;
            }
            else
            {
                lblEditMsg.Text = "请输入有效的分值（不能为 0）！";
                return;
            }
        }

        if (!SaveScoreOptions())
        {
            lblEditMsg.CssClass = "score-msg";
            lblEditMsg.Text = "保存失败：请确认数据库连接正常、迁移 1.9.4.22 已执行。";
            return;
        }
        lblEditMsg.CssClass = "score-msg ok";
        lblEditMsg.Text = Summary("评分项修改成功！");
        lblAddMsg.Text = "";
        lblDelMsg.Text = "";
    }

    private void DeleteScoreOption()
    {
        string kind, name;
        if (!SplitPickerValue(GetPicked(DDLDelOption), out kind, out name))
        {
            lblDelMsg.Text = "请选择要删除的评分项！";
            return;
        }

        List<ScoreOption> options = kind == "add" ? AddOptions : SubOptions;
        ScoreOption option = options.Find(o => o.name == name);

        if (option == null)
        {
            lblDelMsg.Text = "未找到该评分项！";
            return;
        }

        options.Remove(option);
        if (!SaveScoreOptions())
        {
            lblDelMsg.CssClass = "score-msg";
            lblDelMsg.Text = "保存失败：请确认数据库连接正常、迁移 1.9.4.22 已执行。";
            return;
        }
        lblDelMsg.CssClass = "score-msg ok";
        lblDelMsg.Text = Summary("评分项删除成功！");
        lblAddMsg.Text = "";
        lblEditMsg.Text = "";
    }

    public class ScoreOption
    {
        public string name { get; set; }
        public int score { get; set; }
        public string icon { get; set; }
    }

    public class ScoreOptionsData
    {
        public List<ScoreOption> add { get; set; }
        public List<ScoreOption> sub { get; set; }
    }
}