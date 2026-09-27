using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ICSharpCode.SharpZipLib.Zip;
using LearnSite.Common;

public partial class Teacher_kbmanage : System.Web.UI.Page
{
    protected string FeedbackMessage = string.Empty;
    protected string FeedbackType = "info";

    protected void Page_Load(object sender, EventArgs e)
    {
        LearnSite.Common.CookieHelp.JudgeTeacherCookies();
        if (!IsPostBack)
        {
            Master.Page.Title = LearnSite.Common.CookieHelp.SetMainPageTitle() + "教材知识库管理";
            BindVolumes();
            BindDefaultMode();
            BindFiles();
        }
    }

    protected string GetFeedbackMessage()
    {
        return HttpUtility.JavaScriptStringEncode(FeedbackMessage ?? string.Empty);
    }

    protected string GetFeedbackType()
    {
        return HttpUtility.JavaScriptStringEncode(FeedbackType ?? "info");
    }

    private void SetFeedback(string msg, bool isError)
    {
        FeedbackMessage = msg;
        FeedbackType = isError ? "error" : "success";
    }

    private void BindVolumes()
    {
        DDLvolume.Items.Clear();
        DDLvolume.Items.Add(new ListItem("（zip 上传忽略此项）", ""));
        List<string> vols = KbHelper.ListVolumes();
        foreach (string v in vols)
        {
            DDLvolume.Items.Add(new ListItem(v, v));
        }
    }

    private void BindDefaultMode()
    {
        KbHelper.KbSettings s = KbHelper.ReadSettings();
        if (DDLdefaultMode.Items.FindByValue(s.DefaultMode) != null)
            DDLdefaultMode.SelectedValue = s.DefaultMode;
    }

    private void BindFiles()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("Volume");
        dt.Columns.Add("Name");
        dt.Columns.Add("RelPath");

        List<string> vols = KbHelper.ListVolumes();
        foreach (string v in vols)
        {
            List<string> paths = KbHelper.ListLessonPaths(v);
            foreach (string p in paths)
            {
                DataRow row = dt.NewRow();
                row["Volume"] = v;
                row["Name"] = Path.GetFileName(p.Replace('\\', '/'));
                row["RelPath"] = p;
                dt.Rows.Add(row);
            }
        }

        GVFiles.DataSource = dt;
        GVFiles.DataBind();
    }

    protected void GVFiles_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.DataRow)
            return;
        DropDownList ddl = (DropDownList)e.Row.FindControl("DDLrowMode");
        if (ddl == null)
            return;
        DataKey key = GVFiles.DataKeys[e.Row.RowIndex];
        if (key == null)
            return;
        string relPath = key.Value == null ? "" : key.Value.ToString();
        string mode = KbHelper.GetFileModeOverride(relPath);
        ListItem item = ddl.Items.FindByValue(mode);
        if (item != null)
            ddl.SelectedValue = mode;
    }

    protected void DDLrowMode_Changed(object sender, EventArgs e)
    {
        DropDownList ddl = (DropDownList)sender;
        GridViewRow row = (GridViewRow)ddl.NamingContainer;
        DataKey key = GVFiles.DataKeys[row.RowIndex];
        if (key == null)
            return;
        string relPath = key.Value == null ? "" : key.Value.ToString();
        KbHelper.SetFileMode(relPath, ddl.SelectedValue);
        SetFeedback("已更新注入方式：" + relPath, false);
        BindFiles();
    }

    protected void GVFiles_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Del" && e.CommandArgument != null)
        {
            string relPath = e.CommandArgument.ToString();
            string safe = KbHelper.SanitizeRelative(relPath);
            if (safe == null)
            {
                SetFeedback("非法的文件路径。", true);
                return;
            }
            string full = Path.Combine(KbHelper.KbRoot(), safe);
            try
            {
                if (File.Exists(full))
                    File.Delete(full);
                // 同步清除注入方式覆盖
                KbHelper.SetFileMode(safe, "");
                SetFeedback("已删除：" + safe, false);
            }
            catch (Exception ex)
            {
                SetFeedback("删除失败：" + ex.Message, true);
            }
            BindFiles();
        }
    }

    protected void BtnSaveMode_Click(object sender, EventArgs e)
    {
        KbHelper.KbSettings s = KbHelper.ReadSettings();
        s.DefaultMode = DDLdefaultMode.SelectedValue == "whole" ? "whole" : "rag";
        KbHelper.SaveSettings(s);
        SetFeedback("已保存全局默认注入方式：" + s.DefaultMode, false);
    }

    protected void BtnNewVolume_Click(object sender, EventArgs e)
    {
        string name = (TxtNewVolume.Text ?? "").Trim();
        if (name.Length == 0)
        {
            SetFeedback("请输入册目录名，如：四上。", true);
            return;
        }
        if (Regex.IsMatch(name, @"[\\/:*?""<>|]"))
        {
            SetFeedback("册目录名包含非法字符。", true);
            return;
        }
        try
        {
            Directory.CreateDirectory(Path.Combine(KbHelper.KbRoot(), name));
            SetFeedback("已新建册目录：" + name, false);
            TxtNewVolume.Text = "";
        }
        catch (Exception ex)
        {
            SetFeedback("新建失败：" + ex.Message, true);
        }
        BindVolumes();
        BindFiles();
    }

    protected void BtnUpload_Click(object sender, EventArgs e)
    {
        int fileCount = 0;
        int zipCount = 0;

        if (FudFiles.HasFile)
        {
            HttpFileCollection files = Request.Files;
            for (int i = 0; i < files.Count; i++)
            {
                HttpPostedFile file = files[i];
                if (file == null || file.ContentLength <= 0)
                    continue;
                string ext = Path.GetExtension(file.FileName);
                if (string.IsNullOrEmpty(ext))
                    continue;
                ext = ext.ToLowerInvariant();

                if (ext == ".zip")
                {
                    if (UnpackZipToKb(file))
                        zipCount++;
                }
                else if (ext == ".md")
                {
                    if (SaveMdFile(file))
                        fileCount++;
                }
            }
        }

        int total = fileCount + zipCount;
        if (total == 0)
        {
            SetFeedback("没有成功上传任何文件，请确认选择的是 .md 或 .zip 文件。", true);
        }
        else
        {
            SetFeedback(string.Format("上传完成：共 {0} 个文件，其中 md {1} 个、zip {2} 个。", total, fileCount, zipCount), false);
        }
        BindVolumes();
        BindFiles();
    }

    /// <summary>
    /// 保存单个 md 文件到所选册目录
    /// </summary>
    private bool SaveMdFile(HttpPostedFile file)
    {
        string vol = DDLvolume.SelectedValue ?? "";
        if (string.IsNullOrEmpty(vol))
        {
            SetFeedback("上传单个 .md 文件时必须选择目标册。", true);
            return false;
        }
        string safeName = SanitizeFileName(Path.GetFileName(file.FileName));
        if (string.IsNullOrEmpty(safeName))
            return false;

        string dir = Path.Combine(KbHelper.KbRoot(), vol);
        if (!Directory.Exists(dir))
            Directory.CreateDirectory(dir);
        file.SaveAs(Path.Combine(dir, safeName));
        return true;
    }

    /// <summary>
    /// 解压 zip：只保留 .md，按压缩包内目录结构写入知识库根目录；自动去除包裹根目录
    /// </summary>
    private bool UnpackZipToKb(HttpPostedFile file)
    {
        string tempZip = Path.Combine(Path.GetTempPath(), "kb_" + Guid.NewGuid().ToString("N") + ".zip");
        try
        {
            file.SaveAs(tempZip);
            string root = KbHelper.KbRoot();
            var written = new List<string>();

            using (ZipInputStream zis = new ZipInputStream(File.OpenRead(tempZip)))
            {
                ZipEntry entry;
                while ((entry = zis.GetNextEntry()) != null)
                {
                    if (entry.IsDirectory)
                        continue;
                    string name = entry.Name.Replace('\\', '/');
                    if (string.IsNullOrEmpty(name))
                        continue;
                    if (!name.EndsWith(".md", StringComparison.OrdinalIgnoreCase))
                        continue;

                    string[] parts = name.Split('/');
                    string volume;
                    string fileName;
                    if (parts.Length == 1)
                    {
                        // 压缩包根目录下的文件 → 放入所选册（或"未分类"）
                        volume = string.IsNullOrEmpty(DDLvolume.SelectedValue) ? "未分类" : DDLvolume.SelectedValue;
                        fileName = parts[0];
                    }
                    else if (parts.Length == 2)
                    {
                        volume = parts[0];
                        fileName = parts[1];
                    }
                    else
                    {
                        // 多级目录 → 去掉第一层包裹目录后，若为 册/文件 则采纳
                        volume = parts[parts.Length - 2];
                        fileName = parts[parts.Length - 1];
                    }

                    volume = SanitizeFileName(volume);
                    fileName = SanitizeFileName(fileName);
                    if (string.IsNullOrEmpty(volume) || string.IsNullOrEmpty(fileName))
                        continue;

                    string dir = Path.Combine(root, volume);
                    if (!Directory.Exists(dir))
                        Directory.CreateDirectory(dir);
                    string target = Path.Combine(dir, fileName);
                    using (FileStream fs = File.Create(target))
                    {
                        byte[] buffer = new byte[4096];
                        int read;
                        while ((read = zis.Read(buffer, 0, buffer.Length)) > 0)
                            fs.Write(buffer, 0, read);
                    }
                    written.Add(volume + "/" + fileName);
                }
            }

            return written.Count > 0;
        }
        catch (Exception ex)
        {
            SetFeedback("zip 解压失败：" + ex.Message, true);
            return false;
        }
        finally
        {
            try { if (File.Exists(tempZip)) File.Delete(tempZip); }
            catch { }
        }
    }

    private string SanitizeFileName(string name)
    {
        if (string.IsNullOrEmpty(name))
            return "";
        name = Path.GetFileName(name.Replace('\\', '/'));
        foreach (char c in Path.GetInvalidFileNameChars())
            name = name.Replace(c, '_');
        return name.Trim();
    }
}
