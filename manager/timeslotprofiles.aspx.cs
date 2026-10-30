using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Manager_timeslotprofiles : System.Web.UI.Page
{
    private readonly LearnSite.BLL.TimeSlotProfileBLL bll = new LearnSite.BLL.TimeSlotProfileBLL();

    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeIsAdmin();
        if (!IsPostBack)
        {
            BindProfiles();
        }
    }

    private void BindProfiles()
    {
        try
        {
            GVProfiles.DataSource = bll.GetAllProfiles();
            GVProfiles.DataBind();
        }
        catch (Exception ex)
        {
            ShowMessage("加载作息表档案失败：" + ex.Message, false);
        }
    }

    protected void BtnAdd_Click(object sender, EventArgs e)
    {
        string name = (TextBoxName.Text ?? string.Empty).Trim();
        int gradeFrom;
        int gradeTo;
        int order;

        if (name.Length == 0)
        {
            ShowMessage("请填写学段名称。", false);
            return;
        }
        if (!int.TryParse(TextBoxGradeFrom.Text.Trim(), out gradeFrom) ||
            !int.TryParse(TextBoxGradeTo.Text.Trim(), out gradeTo))
        {
            ShowMessage("年级必须是数字。", false);
            return;
        }
        if (gradeFrom > gradeTo)
        {
            ShowMessage("起始年级不能大于结束年级。", false);
            return;
        }
        if (!int.TryParse(TextBoxOrder.Text.Trim(), out order))
        {
            order = 0;
        }

        try
        {
            bll.Add(name, gradeFrom, gradeTo, order);
            TextBoxName.Text = string.Empty;
            TextBoxGradeFrom.Text = string.Empty;
            TextBoxGradeTo.Text = string.Empty;
            TextBoxOrder.Text = "0";
            BindProfiles();

            if (bll.ExistsOverlap(gradeFrom, gradeTo, 0))
            {
                ShowMessage("添加成功。注意：该年级区间与其他学段有重叠，重叠年级将按较窄的区间匹配。", true);
            }
            else
            {
                ShowMessage("添加成功。", true);
            }
        }
        catch (Exception ex)
        {
            ShowMessage("添加失败：" + ex.Message, false);
        }
    }

    protected void GVProfiles_RowEditing(object sender, GridViewEditEventArgs e)
    {
        GVProfiles.EditIndex = e.NewEditIndex;
        BindProfiles();
    }

    protected void GVProfiles_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        GVProfiles.EditIndex = -1;
        BindProfiles();
    }

    protected void GVProfiles_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        try
        {
            GridViewRow row = GVProfiles.Rows[e.RowIndex];
            int profileId = Convert.ToInt32(GVProfiles.DataKeys[e.RowIndex].Value);
            string name = ((TextBox)row.Cells[1].Controls[0]).Text.Trim();
            int gradeFrom;
            int gradeTo;
            int order;

            if (name.Length == 0)
            {
                ShowMessage("学段名称不能为空。", false);
                return;
            }
            if (!int.TryParse(((TextBox)row.Cells[2].Controls[0]).Text.Trim(), out gradeFrom) ||
                !int.TryParse(((TextBox)row.Cells[3].Controls[0]).Text.Trim(), out gradeTo))
            {
                ShowMessage("年级必须是数字。", false);
                return;
            }
            if (gradeFrom > gradeTo)
            {
                ShowMessage("起始年级不能大于结束年级。", false);
                return;
            }
            if (!int.TryParse(((TextBox)row.Cells[4].Controls[0]).Text.Trim(), out order))
            {
                order = 0;
            }

            bll.Update(profileId, name, gradeFrom, gradeTo, order);
            GVProfiles.EditIndex = -1;
            BindProfiles();

            if (bll.ExistsOverlap(gradeFrom, gradeTo, profileId))
            {
                ShowMessage("修改成功。注意：该年级区间与其他学段有重叠，重叠年级将按较窄的区间匹配。", true);
            }
            else
            {
                ShowMessage("修改成功。", true);
            }
        }
        catch (Exception ex)
        {
            ShowMessage("修改失败：" + ex.Message, false);
        }
    }

    protected void GVProfiles_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        try
        {
            int profileId = Convert.ToInt32(GVProfiles.DataKeys[e.RowIndex].Value);
            int slotCount = bll.CountSlots(profileId);
            if (slotCount > 0)
            {
                ShowMessage("该学段下还有 " + slotCount + " 个节次，请先在「课表管理 - 作息时间」中清理后再删除。", false);
                return;
            }

            object countObj = LearnSite.DBUtility.DbHelperSQL.GetSingle("SELECT COUNT(1) FROM TimeSlotProfiles");
            int count = countObj != null ? Convert.ToInt32(countObj) : 0;
            if (count <= 1)
            {
                ShowMessage("至少需要保留一个作息表档案。", false);
                return;
            }

            bll.Delete(profileId);
            GVProfiles.EditIndex = -1;
            BindProfiles();
            ShowMessage("删除成功。", true);
        }
        catch (Exception ex)
        {
            ShowMessage("删除失败：" + ex.Message, false);
        }
    }

    private void ShowMessage(string message, bool success)
    {
        lblMessage.Text = message;
        lblMessage.Visible = true;
        lblMessage.ForeColor = success ? System.Drawing.ColorTranslator.FromHtml("#047857") : System.Drawing.ColorTranslator.FromHtml("#b91c1c");
        lblMessage.BackColor = success ? System.Drawing.ColorTranslator.FromHtml("#ecfdf5") : System.Drawing.ColorTranslator.FromHtml("#fef2f2");
    }
}
