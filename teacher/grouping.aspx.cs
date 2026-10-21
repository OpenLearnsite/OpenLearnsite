using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Teacher_grouping : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        if (!IsPostBack)
        {
            Btnauto.Attributes.Add("onclick", "return   confirm('您确定要清空再重新自动分组吗？');");

            if (Request.Cookies[LearnSite.Common.CookieHelp.teaCookieNname] != null)
            {
                showStudents();
                showGroups();
                BindQuitLock();                
            }
        }
    }

    /// <summary>
    /// 按班级读取持久化的「锁定成员退组」标记，页面打开时回显真实状态
    /// </summary>
    private void BindQuitLock()
    {
        if (Request.QueryString["sgrade"] != null && Request.QueryString["sclass"] != null)
        {
            int sgrade = Int32.Parse(Request.QueryString["sgrade"].ToString());
            int sclass = Int32.Parse(Request.QueryString["sclass"].ToString());
            LearnSite.BLL.Room rbll = new LearnSite.BLL.Room();
            CkQuit.Checked = rbll.GetRquitlock(sgrade, sclass) == 1;
        }
    }

    /// <summary>
    /// 勾选/取消「锁定成员退组」时立即按班级持久化，避免离开页面后状态丢失
    /// </summary>
    protected void CkQuit_CheckedChanged(object sender, EventArgs e)
    {
        if (Request.QueryString["sgrade"] != null && Request.QueryString["sclass"] != null)
        {
            int sgrade = Int32.Parse(Request.QueryString["sgrade"].ToString());
            int sclass = Int32.Parse(Request.QueryString["sclass"].ToString());
            LearnSite.BLL.Room rbll = new LearnSite.BLL.Room();
            rbll.SetRquitlock(sgrade, sclass, CkQuit.Checked);
            LearnSite.Common.WordProcess.Alert(CkQuit.Checked ? "已锁定本班成员退组。" : "已允许本班成员自行退组。", Page);
        }
    }

    private void showStudents()
    {
        if (Request.QueryString["sgrade"] != null && Request.QueryString["sclass"] != null)
        {
            int sgrade = Int32.Parse(Request.QueryString["sgrade"].ToString());
            int sclass = Int32.Parse(Request.QueryString["sclass"].ToString());
            LearnSite.BLL.Students sbll = new LearnSite.BLL.Students();
            string sort = RBsort.SelectedValue;
            DLclass.DataSource = sbll.NoGroupStudents(sgrade, sclass, sort);
            DLclass.DataBind();
            labelclass.Text = sgrade.ToString() + "." + sclass.ToString() + "班(" + DLclass.Items.Count.ToString() + "位)";
        }
    }
    private void showGroups()
    {
        if (Request.QueryString["sgrade"] != null && Request.QueryString["sclass"] != null)
        {
            int sgrade = Int32.Parse(Request.QueryString["sgrade"].ToString());
            int sclass = Int32.Parse(Request.QueryString["sclass"].ToString());

            LearnSite.BLL.Students sbll = new LearnSite.BLL.Students();
            GVGroups.DataSource = sbll.ClassGroup(sgrade, sclass);
            GVGroups.DataBind();
        }
    }
    protected void GVGroups_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowIndex > -1)
        {
            int sid = Convert.ToInt32(GVGroups.DataKeys[e.Row.RowIndex].Value);
            int sgrade = Int32.Parse(Request.QueryString["sgrade"].ToString());
            int sclass = Int32.Parse(Request.QueryString["sclass"].ToString());
            DataList dl = (DataList)e.Row.Cells[3].FindControl("DLgstu");
            LearnSite.BLL.Students sbll = new LearnSite.BLL.Students();
            if (dl != null)
            {
                dl.DataSource = sbll.GroupMembers(sgrade, sclass, sid);
                dl.DataBind();
            }
            Label lb = (Label)e.Row.FindControl("LabelSscores");
            lb.Text = sbll.MyGroupSscores(sgrade, sclass, sid);
        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //当鼠标放上去的时候 先保存当前行的背景颜色 并给附一颜色 
            e.Row.Attributes.Add("onmouseover", "currentcolor=this.style.backgroundColor;this.style.backgroundColor='#E1E8E1',this.style.fontWeight='';");
            //当鼠标离开的时候 将背景颜色还原的以前的颜色 
            e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor=currentcolor,this.style.fontWeight='';");
            //单击行改变行背景颜色 
            e.Row.Attributes.Add("onclick", "this.style.backgroundColor='#D8E0D8'; this.style.color='buttontext';this.style.cursor='default';");
        }
    }
    protected void DLgstu_ItemCommand(object source, DataListCommandEventArgs e)
    {
        if (e.CommandName == "Q")
        {
            if (CkQuit.Checked)
            {
                LearnSite.Common.WordProcess.Alert("本班已锁定成员退组，请先取消「锁定成员退组」勾选后再尝试！", this.Page);
            }
            else
            {
                int sid = Int32.Parse(e.CommandArgument.ToString());
                LearnSite.BLL.Students sbll = new LearnSite.BLL.Students();
                if (sbll.IsLeaderSid(sid))
                {
                    LearnSite.Common.WordProcess.Alert("该同学是本组组长，不能直接退组，请先撤销其组长任命。", this.Page);
                }
                else
                {
                    sbll.QuitThitGroup(sid);
                    System.Threading.Thread.Sleep(300);
                    showStudents();
                    showGroups();
                    LearnSite.Common.WordProcess.Alert("已将该同学退组。", this.Page);
                }
            }
        }
    }
    protected void GVGroups_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName.Equals("A"))
        {
            int sgroup = Convert.ToInt32(e.CommandArgument);

            foreach (DataListItem item in this.DLclass.Items)
            {
                bool Rcheck = ((CheckBox)item.FindControl("SelectStu")).Checked;
                if (Rcheck)
                {
                    Label lb = (Label)item.FindControl("LabelSid");
                    int selectSid = Int32.Parse(lb.Text);
                    LearnSite.BLL.Students sbll = new LearnSite.BLL.Students();
                    sbll.AddThisGroup(selectSid, sgroup);
                }
            }
            System.Threading.Thread.Sleep(300);
            showStudents();
            showGroups();
        }
    }
    protected void RBsort_SelectedIndexChanged(object sender, EventArgs e)
    {
        showStudents();
    }
    protected void GVGroups_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        GVGroups.EditIndex = -1;
        showGroups();
    }
    protected void GVGroups_RowEditing(object sender, GridViewEditEventArgs e)
    {
        GVGroups.EditIndex = e.NewEditIndex;
        showGroups();
    }
    protected void GVGroups_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        string Sid = GVGroups.DataKeys[GVGroups.EditIndex][0].ToString();
        string Sgtitle = ((TextBox)(GVGroups.Rows[e.RowIndex].FindControl("TBoxSgtitle"))).Text.Trim();
        int tcount = Sgtitle.Length;
        if (tcount > 1 && tcount < 7)
        {
            LearnSite.BLL.Students sbll = new LearnSite.BLL.Students();
            sbll.UpdateGroupSgtitle(Int32.Parse(Sid), Sgtitle);
            GVGroups.EditIndex = -1;
            showGroups(); ;
        }
        else
        {
            LearnSite.Common.WordProcess.Alert("请输入2～6个汉字长度！", this.Page);
        }
    }
    protected void Btnauto_Click(object sender, EventArgs e)
    {
        if (!CkQuit.Checked)
        {
            if (Request.QueryString["sgrade"] != null && Request.QueryString["sclass"] != null)
            {
                int sgrade = Int32.Parse(Request.QueryString["sgrade"].ToString());
                int sclass = Int32.Parse(Request.QueryString["sclass"].ToString());
                LearnSite.BLL.Students sbll = new LearnSite.BLL.Students();
                int stucount = sbll.CountClassMate(sgrade, sclass);
                if (stucount == DLclass.Items.Count)
                {
                    LearnSite.BLL.Room rbll = new LearnSite.BLL.Room();
                    int groupmax = rbll.GetRgroupMax(sgrade, sclass);
                    if (groupmax == 0) groupmax = 4;
                    int leadnum = stucount / groupmax;
                    if (stucount % groupmax > 1)
                        leadnum++;

                    sbll.AutoSleader(sgrade, sclass, leadnum, groupmax);
                    System.Threading.Thread.Sleep(200);
                    showStudents();
                    showGroups();
                    CkQuit.Checked = true;
                    rbll.SetRquitlock(sgrade, sclass, true);
                }
                else
                {
                    LearnSite.Common.WordProcess.Alert("已经存在小组成员，无法自动分组！", this.Page);
                }
            }
        }
        else {
            LearnSite.Common.WordProcess.Alert("请锁定成员退组选项取消，才可以自动分组！", this.Page);
        }
    }
    protected void BtnNewGroup_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["sgrade"] != null && Request.QueryString["sclass"] != null)
        {
            int sgrade = Int32.Parse(Request.QueryString["sgrade"].ToString());
            int sclass = Int32.Parse(Request.QueryString["sclass"].ToString());
            LearnSite.BLL.Students sbll = new LearnSite.BLL.Students();

            // 收集选中学生
            var selectedSids = new System.Collections.Generic.List<int>();
            foreach (DataListItem item in DLclass.Items)
            {
                if (((CheckBox)item.FindControl("SelectStu")).Checked)
                {
                    int sid = Int32.Parse(((Label)item.FindControl("LabelSid")).Text);
                    selectedSids.Add(sid);
                }
            }

            if (selectedSids.Count == 0)
            {
                LearnSite.Common.WordProcess.Alert("请先勾选要加入新小组的学生！", Page);
                return;
            }

            // 获取下一个可用组号
            int nextGroup = sbll.GetNextGroupNumber(sgrade, sclass);

            // 更新选中学生：第一个为组长，其余为组员
            for (int i = 0; i < selectedSids.Count; i++)
            {
                sbll.CreateGroupMember(selectedSids[i], nextGroup, i == 0);
            }

            System.Threading.Thread.Sleep(300);
            showStudents();
            showGroups();
        }
    }

}