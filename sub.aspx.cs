using System;
using System.Web.UI;

public partial class SubmitForm : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadStudentInfo();
        }
    }

    private void LoadStudentInfo()
    {
        try
        {
            string pcName = Environment.MachineName;
            lblPcNameValue.Text = pcName;
        }
        catch
        {
            lblPcNameValue.Text = "未知";
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/index.aspx");
    }

    protected void btnjump_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/index.aspx");
    }

    protected void BtnExit_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/index.aspx");
    }
}