using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Teacher_gaugeitem : System.Web.UI.Page
{
    /// <summary>当前启用的素养维度轴</summary>
    private System.Collections.Generic.List<string> _axes = new System.Collections.Generic.List<string>();

    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        _axes = LearnSite.Common.GaugeDim.Axes();
        if (!IsPostBack)
        {
            Master.Page.Title = LearnSite.Common.CookieHelp.SetMainPageTitle() + "自定义评价描述页面";
            BindDimList(DDLDim, string.Empty);
            ShowAIGeneratedNotice();
            showGauge();
            showGaugeItem();
        }
    }

    /// <summary>填充维度下拉：第 0 项为「未归类」，其余为当前启用的轴；指定维度不在清单里时补进去</summary>
    private void BindDimList(DropDownList ddl, string selected)
    {
        if (ddl == null) { return; }
        ddl.Items.Clear();
        ddl.Items.Add(new ListItem("— 未归类 —", string.Empty));
        foreach (string ax in _axes)
        {
            ddl.Items.Add(new ListItem(ax, ax));
        }
        string dim = selected == null ? string.Empty : selected.Trim();
        ListItem hit = ddl.Items.FindByValue(dim);
        if (hit != null)
        {
            ddl.SelectedIndex = ddl.Items.IndexOf(hit);
        }
        else if (dim.Length > 0)
        {
            ListItem extra = new ListItem(dim + "（不在轴清单）", dim);
            ddl.Items.Add(extra);
            ddl.SelectedIndex = ddl.Items.IndexOf(extra);
        }
    }

    private void ShowAIGeneratedNotice()
    {
        string message = Request.QueryString["aimsg"];
        string items = Request.QueryString["aiitems"];
        string provider = Request.QueryString["provider"];
        bool isFallback = Request.QueryString["aifallback"] == "1";
        LabelProviderName.Text = "当前 AI Provider：" + (string.IsNullOrEmpty(provider) ? LearnSite.BLL.AIGaugeGenerator.GetDefaultProviderDisplayName() : HttpUtility.UrlDecode(provider));
        if (string.IsNullOrEmpty(message) && string.IsNullOrEmpty(items))
        {
            PanelAIGenerated.Visible = false;
            return;
        }

        PanelAIGenerated.Visible = true;
        LabelAIGeneratedTitle.Text = isFallback ? "已创建量规，并套用默认推荐模板" : "AI 已为当前量规生成评价项";
        if (isFallback)
        {
            PanelAIGenerated.CssClass = "gauge-ai-notice gauge-ai-notice--fallback";
        }
        LabelAIGeneratedMsg.Text = HttpUtility.HtmlEncode(message ?? string.Empty);
        BulletedListAIItems.Items.Clear();
        if (!string.IsNullOrEmpty(items))
        {
            string[] previewItems = HttpUtility.UrlDecode(items).Split(new[] { '|' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string previewItem in previewItems)
            {
                BulletedListAIItems.Items.Add(HttpUtility.HtmlEncode(previewItem));
            }
        }
    }

    private void showGaugeItem()
    {
        if (Request.QueryString["gid"] != null)
        {
            string Mgid = Request.QueryString["gid"].ToString();
            LearnSite.BLL.GaugeItem mbll = new LearnSite.BLL.GaugeItem();
            GVGaugeItem.DataSource = mbll.GetListMgid(Mgid);
            GVGaugeItem.DataBind();
            int currentMsort = GVGaugeItem.Rows.Count + 1;
            DDLsort.SelectedValue = currentMsort.ToString();
        }
    }
    private void showGauge()
    {
        if (Request.QueryString["gid"] != null)
        {
            string Mgid = Request.QueryString["gid"].ToString();
            LearnSite.BLL.Gauge gbll = new LearnSite.BLL.Gauge();
            LabelGtitle.Text = gbll.GetGtitle(Int32.Parse(Mgid));
        }
    }

    protected void Btnadd_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["gid"] != null)
        {
            string Mgid = Request.QueryString["gid"].ToString();
            string Mitem = HttpUtility.HtmlEncode(TextBoxMitem.Text.Trim());
            if (!string.IsNullOrEmpty(Mitem))
            {
                LearnSite.Model.GaugeItem mmodel = new LearnSite.Model.GaugeItem();
                mmodel.Mgid = Int32.Parse(Mgid);
                // 素养类型写成行首方括号；选「未归类」就只存正文（与老数据一致）
                mmodel.Mitem = LearnSite.Common.GaugeDim.Compose(
                    DDLDim.SelectedItem == null ? string.Empty : DDLDim.SelectedValue, Mitem);
                mmodel.Mscore = Int32.Parse(DDLscore.SelectedValue);
                mmodel.Msort = Int32.Parse(DDLsort.SelectedValue);
                LearnSite.BLL.GaugeItem mbll = new LearnSite.BLL.GaugeItem();
                mbll.Add(mmodel);
                System.Threading.Thread.Sleep(200);
                showGaugeItem();
                TextBoxMitem.Text = "";
            }
            else
            {
                LearnSite.Common.WordProcess.Alert("请输入评价描述！", this.Page);
            }
        }
    }
    protected void GVGaugeItem_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Del")
        {
            string Mid = e.CommandArgument.ToString();
            LearnSite.BLL.GaugeItem mbll = new LearnSite.BLL.GaugeItem();
            mbll.Delete(Int32.Parse(Mid));
            System.Threading.Thread.Sleep(200);
            showGaugeItem();
        }
    }
    protected void GVGaugeItem_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowIndex > -1)
        {
            string strjs = "if(confirm('您确定要删除该评价描述吗?'))return true;else return false; ";
            LinkButton deleteButton = (LinkButton)e.Row.FindControl("BtnDel");
            if (deleteButton != null)
            {
                deleteButton.OnClientClick = strjs;
            }

            ConfigureGridRowActionButton(e.Row, "Edit", "gaugeitem-row-action gaugeitem-row-action--edit");
            ConfigureGridRowActionButton(e.Row, "Update", "gaugeitem-row-action gaugeitem-row-action--save");
            ConfigureGridRowActionButton(e.Row, "Cancel", "gaugeitem-row-action gaugeitem-row-action--cancel");

            string mitem = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "Mitem"));
            string dim = LearnSite.Common.GaugeDim.TagOf(mitem);

            // 只读行：显示维度标签（老量规没标 → 橙色提示）
            Literal lit = e.Row.FindControl("LitDim") as Literal;
            if (lit != null)
            {
                lit.Text = dim.Length > 0
                    ? "<span class=\"gaugeitem-dim ok\">" + HttpUtility.HtmlEncode(dim) + "</span>"
                    : "<span class=\"gaugeitem-dim no\">请选择素养类型</span>";
            }

            // 编辑行：维度下拉（选项 = 当前启用的轴）
            DropDownList ddl = e.Row.FindControl("DDLDim") as DropDownList;
            if (ddl != null) { BindDimList(ddl, dim); }
        }
    }

    private void ConfigureGridRowActionButton(GridViewRow row, string commandName, string cssClass)
    {
        foreach (TableCell cell in row.Cells)
        {
            foreach (Control control in cell.Controls)
            {
                LinkButton linkButton = control as LinkButton;
                if (linkButton != null && string.Equals(linkButton.CommandName, commandName, StringComparison.OrdinalIgnoreCase))
                {
                    linkButton.CssClass = cssClass;
                }
            }
        }
    }
    protected void Btnreturn_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/teacher/gauge.aspx");
    }
    protected void GVGaugeItem_RowEditing(object sender, GridViewEditEventArgs e)
    {
        GVGaugeItem.EditIndex = e.NewEditIndex;
        showGaugeItem();
    }
    protected void GVGaugeItem_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        GVGaugeItem.EditIndex = -1;
        showGaugeItem();
    }
    protected void GVGaugeItem_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        string mid = GVGaugeItem.DataKeys[GVGaugeItem.EditIndex][0].ToString();
        string item = ((TextBox)(GVGaugeItem.Rows[e.RowIndex].FindControl("TextBoxMitem"))).Text.Trim();
        string score = ((TextBox)(GVGaugeItem.Rows[e.RowIndex].FindControl("TextBoxMscore"))).Text.Trim();
        DropDownList eddl = GVGaugeItem.Rows[e.RowIndex].FindControl("DDLDim") as DropDownList;
        string edim = (eddl == null || eddl.SelectedItem == null) ? string.Empty : eddl.SelectedValue.Trim();
        if (LearnSite.Common.WordProcess.IsIntNum(score))
        {
            LearnSite.Model.GaugeItem gmodel = new LearnSite.Model.GaugeItem();
            gmodel.Mid = Int32.Parse(mid);
            gmodel.Mitem = LearnSite.Common.GaugeDim.Compose(edim, item);
            gmodel.Mscore = Int32.Parse(score);
            LearnSite.BLL.GaugeItem gbll = new LearnSite.BLL.GaugeItem();
            if (gbll.UpdateMitem(gmodel))//更新修改
            {
                GVGaugeItem.EditIndex = -1;
                showGaugeItem();
            }
        }
        else
        {
            LearnSite.Common.WordProcess.Alert("分值请输入数字！", this.Page);
        }
    }
}
