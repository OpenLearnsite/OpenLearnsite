using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI;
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

    private void SaveScoreOptions()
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
        new LearnSite.BLL.GaugeScoreOption().SaveAll(rows);
    }

    private void BindScoreOptions()
    {
        rptAddOptions.DataSource = AddOptions;
        rptAddOptions.DataBind();
        rptSubOptions.DataSource = SubOptions;
        rptSubOptions.DataBind();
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
        if (!int.TryParse(scoreStr, out score) || score <= 0)
        {
            lblAddMsg.Text = "请输入有效的分值（1-100）！";
            return;
        }

        if (type == "add")
        {
            AddOptions.Add(new ScoreOption { name = name, score = score, icon = "" });
        }
        else
        {
            SubOptions.Add(new ScoreOption { name = name, score = score, icon = "" });
        }

        SaveScoreOptions();
        lblAddMsg.Text = "评分项添加成功！";
        lblEditMsg.Text = "";
        lblDelMsg.Text = "";
    }

    private void EditScoreOption()
    {
        string type = Request.Form["ddlEditType"];
        string oldName = Request.Form["txtEditOldName"];
        string newName = Request.Form["txtEditNewName"];
        string scoreStr = Request.Form["txtEditScore"];

        if (string.IsNullOrEmpty(oldName))
        {
            lblEditMsg.Text = "请输入原名称！";
            return;
        }

        List<ScoreOption> options = type == "add" ? AddOptions : SubOptions;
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

        if (!string.IsNullOrEmpty(scoreStr))
        {
            int score;
            if (int.TryParse(scoreStr, out score) && score > 0)
            {
                option.score = score;
            }
            else
            {
                lblEditMsg.Text = "请输入有效的分值！";
                return;
            }
        }

        SaveScoreOptions();
        lblEditMsg.Text = "评分项修改成功！";
        lblAddMsg.Text = "";
        lblDelMsg.Text = "";
    }

    private void DeleteScoreOption()
    {
        string type = Request.Form["ddlDelType"];
        string name = Request.Form["txtDelName"];

        if (string.IsNullOrEmpty(name))
        {
            lblDelMsg.Text = "请输入要删除的名称！";
            return;
        }

        List<ScoreOption> options = type == "add" ? AddOptions : SubOptions;
        ScoreOption option = options.Find(o => o.name == name);

        if (option == null)
        {
            lblDelMsg.Text = "未找到该评分项！";
            return;
        }

        options.Remove(option);
        SaveScoreOptions();
        lblDelMsg.Text = "评分项删除成功！";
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