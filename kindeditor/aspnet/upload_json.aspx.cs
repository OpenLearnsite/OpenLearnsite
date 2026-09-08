using System;
using System.Collections;
using System.Collections.Generic;
using System.Web;
using System.IO;
using System.Globalization;
using System.Text.RegularExpressions;
using LitJson;

public partial class kindeditor_aspnet_upload_json : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["Ty"] != null && Request.QueryString["Cid"] != null
            || Request.QueryString["ty"] != null && Request.QueryString["cid"] != null)
        {
            if (LearnSite.Common.XmlHelp.RightSite())
            {
                if (LearnSite.Common.CookieHelp.IsTeacher())
                {
                    UploadRequest();
                }
            }
            else
            {
                showError("请查看website.xml下参数HostName的值是否包含你的服务器IP或域名！");
            }
        }
        else
        {
            showError("没有传递参数的值，无法上传！");
        }
    }

    public void UploadRequest()
    {
        string ty = (Request.QueryString["Ty"] ?? Request.QueryString["ty"]).ToString();
        string cid = (Request.QueryString["Cid"] ?? Request.QueryString["cid"]).ToString();
        //文件保存目录路径
        string savePath = LearnSite.Store.CourseStore.GetSaveUrl(ty, cid);

        //文件保存目录URL
        string saveUrl = savePath.Replace("~", "..");
        string uploadType = "gif,jpg,jpeg,png,bmp,tif,tiff,svg,swf,flv,f4v,mp3,wav,wma,wmv,mid,avi,mpg,mp4,asf,rm,rmvb,doc,docx,xls,xlsx,ppt,pptx,htm,html,txt,zip,rar,7z,gz,bz2,flv,psd,fla,e,chm,mht,sb,sb2,pdf";
        string getxmluploadType = LearnSite.Common.XmlHelp.GetKindeditor();
        if (getxmluploadType != "0")
            uploadType = getxmluploadType;
        //定义允许上传的文件扩展名
        Hashtable extTable = new Hashtable();
        extTable.Add("image", "gif,jpg,jpeg,png,bmp,tif,tiff,svg");
        extTable.Add("flash", "swf");
        extTable.Add("flv", "flv,mp4,f4v");
        extTable.Add("scratch", "sb,sb2,sb3");
        extTable.Add("freemind", "mm");
        extTable.Add("media", "swf,flv,mp3,wav,wma,wmv,mid,avi,mpg,mp4,asf,rm,rmvb");
        extTable.Add("file", uploadType);

        //最大文件大小
        int maxSize = 524288000;//500MB

        String dirPath = Server.MapPath(savePath);

        String dirName = Request.QueryString["dir"];
        if (String.IsNullOrEmpty(dirName))
        {
            dirName = "image";
        }
        if (!extTable.ContainsKey(dirName))
        {
            showError("目录名不正确。");
        }

        //上传文件夹：可选相对子目录 rel，限本课程空间内，自动创建目录链
        String relPath = (Request.QueryString["rel"] ?? Request.QueryString["Rel"] ?? "").ToString();
        relPath = relPath.Replace("\\", "/").Trim('/');
        String relUrlPart = "";//web 相对目录部分（带尾部斜杠）
        String relPhysical = "";//物理相对目录部分（反斜杠）
        if (relPath != "")
        {
            if (!IsSafeRelPath(relPath))
            {
                showError("目录名不正确。");
            }
            relUrlPart = relPath + "/";
            relPhysical = relPath.Replace("/", "\\") + "\\";
            String fullDir = dirPath.TrimEnd('\\') + "\\" + relPhysical;
            try
            {
                Directory.CreateDirectory(fullDir);
            }
            catch
            {
                showError("无法创建上传目录。");
            }
        }

        // 检查是否为批量上传
        if (Request.Files.Count > 1)
        {
            // 批量上传处理
            List<Hashtable> files = new List<Hashtable>();
            for (int i = 0; i < Request.Files.Count; i++)
            {
                HttpPostedFile imgFile = Request.Files[i];
                if (imgFile == null || imgFile.ContentLength == 0)
                    continue;

                String fileName = imgFile.FileName;
                String fileExt = Path.GetExtension(fileName).ToLower();//包含点的后缀名 如 .jpg
                if (imgFile.InputStream == null || imgFile.InputStream.Length > maxSize)
                {
                    continue; // 跳过超过大小限制的文件
                }

                if (String.IsNullOrEmpty(fileExt) || Array.IndexOf(((String)extTable[dirName]).Split(','), fileExt.Substring(1).ToLower()) == -1)
                {
                    continue; // 跳过不允许的文件类型
                }

                //String newFileName = DateTime.Now.ToString("yyyyMMddHHmmss_ffff", DateTimeFormatInfo.InvariantInfo) + fileExt;
                String shortFileName = Path.GetFileName(fileName);
                String FilterFileName = LearnSite.Common.WordProcess.FilterFileName(shortFileName) + fileExt;
                
                if (ty == "Topic") {
                    String newFileName = DateTime.Now.ToString("yyyyMMddHHmmss_ffff", DateTimeFormatInfo.InvariantInfo) + fileExt;
                    FilterFileName = newFileName;
                }
                String filePath = dirPath + relPhysical + FilterFileName;

                imgFile.SaveAs(filePath);

                String fileUrl = saveUrl + relUrlPart + FilterFileName;
                Hashtable hash = new Hashtable();
                hash["error"] = 0;
                hash["url"] = fileUrl;
                files.Add(hash);
            }

            // 返回批量上传结果
            Hashtable result = new Hashtable();
            result["error"] = 0;
            result["files"] = files;
            Response.AddHeader("Content-Type", "text/html; charset=UTF-8");
            Response.Write(JsonMapper.ToJson(result));
            Response.End();
        }
        else
        {
            // 单个文件上传处理
            HttpPostedFile imgFile = Request.Files["imgFile"];
            if (imgFile == null)
            {
                showError("请选择文件。");
            }

            String fileName = imgFile.FileName;
            String fileExt = Path.GetExtension(fileName).ToLower();//包含点的后缀名 如 .jpg
            if (imgFile.InputStream == null || imgFile.InputStream.Length > maxSize)
            {
                showError("上传文件大小超过限制。");
            }

            if (String.IsNullOrEmpty(fileExt) || Array.IndexOf(((String)extTable[dirName]).Split(','), fileExt.Substring(1).ToLower()) == -1)
            {
                showError("上传文件扩展名是不允许的扩展名。\n只允许" + ((String)extTable[dirName]) + "格式。");
            }

            //String newFileName = DateTime.Now.ToString("yyyyMMddHHmmss_ffff", DateTimeFormatInfo.InvariantInfo) + fileExt;
            String shortFileName = Path.GetFileName(fileName);
            String FilterFileName = LearnSite.Common.WordProcess.FilterFileName(shortFileName) + fileExt;
            
            if (ty == "Topic") {
                String newFileName = DateTime.Now.ToString("yyyyMMddHHmmss_ffff", DateTimeFormatInfo.InvariantInfo) + fileExt;
                FilterFileName = newFileName;
            }
            String filePath = dirPath + relPhysical + FilterFileName;

            imgFile.SaveAs(filePath);

            String fileUrl = saveUrl + relUrlPart + FilterFileName;
            Hashtable hash = new Hashtable();
            hash["error"] = 0;
            hash["url"] = fileUrl;
            Response.AddHeader("Content-Type", "text/html; charset=UTF-8");
            Response.Write(JsonMapper.ToJson(hash));
            Response.End();
        }
    }

    private bool IsSafeRelPath(string rel)
    {
        if (String.IsNullOrEmpty(rel))
        {
            return false;
        }
        string[] segs = rel.Split(new char[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
        if (segs.Length == 0)
        {
            return false;
        }
        foreach (string seg in segs)
        {
            if (seg == "." || seg == "..")
            {
                return false;
            }
            if (seg.IndexOfAny(new char[] { ':', '*', '?', '"', '<', '>', '|' }) >= 0)
            {
                return false;
            }
            if (!Regex.IsMatch(seg, @"^[\w\u4e00-\u9fa5\-. ]+$"))
            {
                return false;
            }
        }
        return true;
    }

    private void showError(string message)
    {
        Hashtable hash = new Hashtable();
        hash["error"] = 1;
        hash["message"] = message;
        Response.AddHeader("Content-Type", "text/html; charset=UTF-8");
        Response.Write(JsonMapper.ToJson(hash));
        Response.End();
    }
}