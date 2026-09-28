using System;
using System.Collections.Generic;
using System.Web;
using System.IO;
using System.Data;
using System.Web.UI.WebControls;
using System.Text.RegularExpressions;
namespace LearnSite.Store
{
    /// <summary>
    ///ImportCourse 的摘要说明
    /// </summary>
    public class ImportCourse
    {
        private static List<string> _progressLog = new List<string>();

        /// <summary>
        /// 获取导入进度日志
        /// </summary>
        public static string GetProgressLog()
        {
            return string.Join("<br/>", _progressLog.ToArray());
        }

        /// <summary>
        /// 保存上传学案包，获得保存文件名及物理路径
        /// </summary>
        /// <param name="fudpackage"></param>
        /// <returns></returns>
        public static int PackageUpload(FileUpload fudpackage, int cobj, int Hid)
        {
            int msg = -1;
            string saveFile = "";
            _progressLog.Clear();
            try
            {
                string uploadfile = fudpackage.PostedFile.FileName;
                if (uploadfile != "")
                {
                    string fileName = System.IO.Path.GetFileName(uploadfile);
                    string fileType = fileName.Substring(fileName.LastIndexOf(".") + 1);
                    string ftl = fileType.ToLower();
                    if (ftl == "rar" || ftl == "zip")
                    {
                        string rnd = DateTime.Now.Millisecond.ToString();
                        string savePath = CreateTempPath();//保存物理路径
                        saveFile = Common.Flatform.Checkbdir(savePath) + "file_" + rnd + "." + ftl;//保存文件名物理路径
                        fudpackage.SaveAs(saveFile);//按随机文件名保存
                        _progressLog.Add("✓ 学案包已上传到服务器");

                        if (LearnSite.Store.SharpZip.UnpackFilesXml(saveFile, savePath)) //将上传的学案包中的xml文件解压到当前文件夹下
                        {
                            _progressLog.Add("✓ 已从压缩包中提取 Course.xml");
                            msg = -2;
                            Dictionary<int, int> qfIdMap = new Dictionary<int, int>();
                            int newCid = ImportXml(savePath, cobj, Hid, out qfIdMap); //从当前文件夹读取 xml文件，将学案导入到数据库中（自动修改学案内容的链接地址）
                            if (newCid != -1)    //再创建新Cid文件夹，再学案包再解压到新Cid文件夹中。
                            {
                                _progressLog.Add("✓ 学案数据已导入数据库，新学案编号: " + newCid);
                                string newCidPath = HttpContext.Current.Server.MapPath(LearnSite.Store.CourseStore.CreateStore(newCid));
                                _progressLog.Add("✓ 已创建学案存储目录");

                                // 智能提取媒体文件：解析Course.xml中的img src，匹配ZIP中的文件
                                int imageCount = ExtractMediaFiles(saveFile, savePath, newCidPath, newCid);
                                _progressLog.Add("✓ 已复制 " + imageCount + " 个媒体文件到存储目录");

                                // 仍用UnpackFiles提取剩余非图片文件
                                LearnSite.Store.SharpZip.UnpackFiles(saveFile, newCidPath);
                                DelOtherFiles(newCidPath);//递归调用自己，直接删除目录及子目录下后缀为asp|aspx|exe的非法文件

                                // 收集表模板文件在包里的名字带的是旧 Qid，这里改成新 Qid（必须在文件解压之后）
                                RenameQfTemplates(newCidPath, qfIdMap);

                                _progressLog.Add("✓ 导入完成！");
                                msg = newCid;//导入成功则返回学案自动编号
                            }
                            else
                            {
                                _progressLog.Add("✗ 学案数据导入失败：学案包无内容");
                                msg = -3;
                            }
                        }
                        else
                        {
                            _progressLog.Add("✗ 不是LearnSite平台导出的学案包");
                            msg = -4;
                        }
                        System.Threading.Thread.Sleep(200);
                        Directory.Delete(savePath, true);//最后删除临时文件夹
                    }
                    else
                    {
                        _progressLog.Add("✗ 学案包不是rar或zip文件格式");
                        msg = -5;
                    }
                }
                else
                {
                    _progressLog.Add("✗ 无上传学案包");
                    msg = -6;
                }
            }
            catch( Exception ex)
            {
                _progressLog.Add("✗ 导入异常: " + ex.Message);
                LearnSite.Common.Log.Addlog("学案导入失败信息：", ex.ToString());
            }

            return msg;
        }
        /// <summary>
        /// 返回生成的临时解包文件夹
        /// </summary>
        /// <returns></returns>
        private static string CreateTempPath()
        {
            string tempPath = "~/tempcs" + "/";
            string tempRealPath = HttpContext.Current.Server.MapPath(tempPath);
            if (Directory.Exists(tempRealPath))
            {
                Directory.Delete(tempRealPath,true);
            }
            Directory.CreateDirectory(tempRealPath);
            return tempRealPath;
        }
        /// <summary>
        /// 从Course.xml中解析img src引用，匹配ZIP中的文件并复制到新存储目录
        /// </summary>
        private static int ExtractMediaFiles(string zipFile, string xmlDir, string destPath, int newCid)
        {
            int copied = 0;
            string xmlFile = Common.Flatform.Checkbdir(xmlDir) + "Course.xml";
            if (!File.Exists(xmlFile))
                return 0;

            // 解析Course.xml中所有img src引用，提取文件名→目标路径映射
            string xmlContent = File.ReadAllText(xmlFile, System.Text.Encoding.UTF8);
            Dictionary<string, string> imageMap = new Dictionary<string, string>();
            // 匹配 img src="/store/xxx/filename.jpg"（支持XML编码的&lt;img和原始<img）
            MatchCollection imgMatches = Regex.Matches(xmlContent,
                @"(?:<img|&lt;img)[^>]*src\s*=\s*(?:&quot;|[""'])/?((?:store/)?\d+/([^""'&]+?\.(?:jpg|jpeg|png|gif|bmp|webp|svg|ico)))(?:&quot;|[""'])",
                RegexOptions.IgnoreCase);

            foreach (Match m in imgMatches)
            {
                string oldPath = m.Groups[1].Value;  // store/9484/语音合成.jpg
                string filename = m.Groups[2].Value;  // 语音合成.jpg
                // 新路径：store/{newCid}/filename
                string newRelativePath = "store/" + newCid + "/" + filename;
                if (!imageMap.ContainsKey(filename))
                {
                    imageMap[filename] = newRelativePath;
                }
            }

            if (imageMap.Count == 0)
            {
                _progressLog.Add("  (未找到图片引用)");
                return 0;
            }

            _progressLog.Add("  正在处理 " + imageMap.Count + " 个图片文件...");

            // 遍历ZIP条目，匹配并复制图片
            using (ICSharpCode.SharpZipLib.Zip.ZipInputStream s =
                new ICSharpCode.SharpZipLib.Zip.ZipInputStream(File.OpenRead(zipFile)))
            {
                ICSharpCode.SharpZipLib.Zip.ZipEntry theEntry;
                while ((theEntry = s.GetNextEntry()) != null)
                {
                    string entryName = theEntry.Name;
                    string entryFileName = Path.GetFileName(entryName);
                    string ext = Path.GetExtension(entryFileName).ToLower();

                    // 仅处理图片文件
                    string[] imageExts = { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp", ".svg", ".ico" };
                    bool isImage = false;
                    foreach (string imgExt in imageExts)
                    {
                        if (ext == imgExt) { isImage = true; break; }
                    }
                    if (!isImage) continue;

                    if (imageMap.ContainsKey(entryFileName))
                    {
                        string relativePath = imageMap[entryFileName];
                        string physicalPath = HttpContext.Current.Server.MapPath("~/" + relativePath);
                        string physicalDir = Path.GetDirectoryName(physicalPath);
                        if (!Directory.Exists(physicalDir))
                            Directory.CreateDirectory(physicalDir);

                        byte[] data = new byte[4096];
                        using (FileStream sw = File.Create(physicalPath))
                        {
                            int size;
                            while ((size = s.Read(data, 0, data.Length)) > 0)
                            {
                                sw.Write(data, 0, size);
                            }
                        }
                        copied++;
                        _progressLog.Add("    ✓ " + entryFileName + " → /" + relativePath);
                    }
                }
            }

            return copied;
        }

        private static int ImportXml(string xmlPath, int cobj, int Hid, out Dictionary<int, int> qfIdMap)
        {
            qfIdMap = new Dictionary<int, int>();
            int newCid = -1;
            string xmlFile = Common.Flatform.Checkbdir(xmlPath) + "Course.xml";
            if (File.Exists(xmlFile))
            {
                DataSet ds = new DataSet();
                DataTable dtCourse = new DataTable();
                DataTable dtMission = new DataTable();
                DataTable dtTopicDicuss = new DataTable();
                DataTable dtExam = new DataTable();
                DataTable dtSurvey = new DataTable();
                DataTable dtSurveyQuestion = new DataTable();
                DataTable dtSurveyItem = new DataTable();
                DataTable dtTxtForm = new DataTable();
                DataTable dtListMenu = new DataTable();
                DataTable dtConsole = new DataTable();
                DataTable dtProblem = new DataTable();
                DataTable dtJudgeArg = new DataTable();
                DataTable dtQfTask = new DataTable();
                DataTable dtCourseKB = new DataTable();

                ds.ReadXml(xmlFile);//读取xml文件到ds
                if (ds.Tables.Contains("Course"))
                    dtCourse = ds.Tables["Course"];//获得学案表course
                if (ds.Tables.Contains("Mission"))
                    dtMission = ds.Tables["Mission"];//获得活动表mission 
                if (ds.Tables.Contains("TopicDiscuss"))
                    dtTopicDicuss = ds.Tables["TopicDiscuss"];//获得讨论表
                if (ds.Tables.Contains("Exams"))
                    dtExam = ds.Tables["Exams"];//获得测验表
                if (ds.Tables.Contains("Survey"))
                    dtSurvey = ds.Tables["Survey"];
                if (ds.Tables.Contains("SurveyQuestion"))
                    dtSurveyQuestion = ds.Tables["SurveyQuestion"];
                if (ds.Tables.Contains("SurveyItem"))
                    dtSurveyItem = ds.Tables["SurveyItem"];
                if (ds.Tables.Contains("TxtForm"))
                    dtTxtForm = ds.Tables["TxtForm"];
                if (ds.Tables.Contains("ListMenu"))
                    dtListMenu = ds.Tables["ListMenu"];//获得学案导航表
                if (ds.Tables.Contains("Console"))
                    dtConsole = ds.Tables["Console"];//获得测评表
                if (ds.Tables.Contains("Problem"))
                    dtProblem = ds.Tables["Problem"];//获得测评试题表
                if (ds.Tables.Contains("JudgeArg"))
                    dtJudgeArg = ds.Tables["JudgeArg"];//获得自动批改表
                if (ds.Tables.Contains("QfTask"))
                    dtQfTask = ds.Tables["QfTask"];//获得数据收集表（老包没有此节点，留空即可）
                if (ds.Tables.Contains("CourseKB"))
                    dtCourseKB = ds.Tables["CourseKB"];//获得学案-知识库绑定（老包没有此节点，留空即可）

                
                if (dtCourse != null && dtMission != null)
                {
                    newCid = CreateCourse(dtCourse, cobj, Hid);//创建新学案，返回学案编号
                    CreateMission(dtMission, dtJudgeArg, newCid, Hid);//将活动添加到新学案下，循环解决两张表编号关联
                    if (dtTopicDicuss != null)
                        CreateTopicDiscuss(dtTopicDicuss, newCid, Hid);
                    if (dtExam != null)
                        CreateExam(dtExam, newCid, Hid);//循环解决三张表编号关联
                    if (dtSurvey != null && dtSurvey.Rows.Count > 0)
                        CreateSurveyImport(dtSurvey, dtSurveyQuestion, dtSurveyItem, newCid, Hid);
                    if (dtTxtForm != null)
                        CreateTxtForm(dtTxtForm, newCid);
                    if (dtConsole != null)
                        CreateConsole(dtConsole, dtProblem, newCid, Hid);//循环解决两张表编号关联

                    //数据收集表：新 Qid 由库里自增生成，映射交给 PackageUpload 改模板文件名
                    ImportQfTask(dtQfTask, newCid, Hid, qfIdMap);

                    //学案-知识库绑定：绑定到新学案编号
                    ImportCourseKB(dtCourseKB, newCid);

                    //要重建导航内编号
                    LearnSite.BLL.ListMenu lbll = new BLL.ListMenu();
                    lbll.importmenu(newCid);
                    if (dtListMenu != null)
                        lbll.importupsort(dtListMenu, newCid);
                }
                dtCourse.Dispose();
                dtMission.Dispose();
                dtTopicDicuss.Dispose();
                dtExam.Dispose();
                dtSurvey.Dispose();
                dtSurveyQuestion.Dispose();
                dtSurveyItem.Dispose();
                dtTxtForm.Dispose();
                dtListMenu.Dispose();
                ds.Dispose();
                dtConsole.Dispose();
                dtProblem.Dispose();
                dtJudgeArg.Dispose();
                dtQfTask.Dispose();
                dtCourseKB.Dispose();

                //File.Delete(xmlFile);
            }
            return newCid;
        }

        /// <summary>
        /// 导入数据收集表：Qid 由新库自增生成，Qcid 换成新学案编号，Qowner 换成当前导入教师，
        /// 收集状态重置为开放（0）。旧 Qid → 新 Qid 的映射回传给调用方，用于给模板文件改名。
        /// 只导入收集表定义，不导入学生提交数据。
        /// </summary>
        private static void ImportQfTask(DataTable qdt, int Cid, int Hid, Dictionary<int, int> map)
        {
            if (qdt == null || qdt.Rows.Count == 0)
                return;

            LearnSite.BLL.QfTask bll = new LearnSite.BLL.QfTask();
            int ok = 0;
            for (int i = 0; i < qdt.Rows.Count; i++)
            {
                DataRow row = qdt.Rows[i];
                LearnSite.Model.QfTask model = new LearnSite.Model.QfTask();
                model.Qtitle = row["Qtitle"] == DBNull.Value ? "未命名收集表" : row["Qtitle"].ToString();
                model.Qcid = Cid;
                model.Qschema = row["Qschema"] == DBNull.Value ? "" : row["Qschema"].ToString();
                model.Qowner = Hid;
                model.Qpublish = 0;
                model.Qdate = DateTime.Now;

                int oldQid = row["Qid"] == DBNull.Value ? 0 : Convert.ToInt32(row["Qid"]);
                int newQid = bll.Add(model);
                if (newQid > 0)
                {
                    ok++;
                    if (oldQid > 0)
                        map[oldQid] = newQid;
                }
            }
            _progressLog.Add("✓ 已导入 " + ok + " 个数据收集表");
        }

        /// <summary>
        /// 收集表模板文件在包里的名字带的是旧 Qid（store/{学案}/qf{旧Qid}.html、qftpl{旧Qid}.html），
        /// 而导入后收集表拿到的是新 Qid，这里把文件名改成新 Qid，运行时才找得到模板。
        /// 必须在压缩包剩余文件解压到新学案目录之后调用。
        /// </summary>
        private static void RenameQfTemplates(string storeDir, Dictionary<int, int> map)
        {
            if (map == null || map.Count == 0 || string.IsNullOrEmpty(storeDir) || !Directory.Exists(storeDir))
                return;

            int renamed = 0;
            foreach (KeyValuePair<int, int> pair in map)
            {
                if (pair.Key == pair.Value)
                    continue;
                if (RenameOneFile(storeDir,
                    LearnSite.Common.QfTemplateHelper.StoreH5FileName(pair.Key),
                    LearnSite.Common.QfTemplateHelper.StoreH5FileName(pair.Value)))
                    renamed++;
                if (RenameOneFile(storeDir,
                    LearnSite.Common.QfTemplateHelper.StoreDashFileName(pair.Key),
                    LearnSite.Common.QfTemplateHelper.StoreDashFileName(pair.Value)))
                    renamed++;
            }
            if (renamed > 0)
                _progressLog.Add("✓ 已为新收集表改名 " + renamed + " 个模板文件");
        }

        /// <summary>同目录改名；源文件不存在或目标已存在时返回 false</summary>
        private static bool RenameOneFile(string dir, string oldName, string newName)
        {
            string src = Path.Combine(dir, oldName);
            string dst = Path.Combine(dir, newName);
            if (oldName == newName || !File.Exists(src) || File.Exists(dst))
                return false;
            File.Move(src, dst);
            return true;
        }

        /// <summary>
        /// 导入学案-知识库绑定：Cid 换成新学案编号。原本按学案一对一保存，
        /// 这里用 SaveBinding 语义，重复绑定只保留最后一条。
        /// </summary>
        private static void ImportCourseKB(DataTable kdt, int Cid)
        {
            if (kdt == null || kdt.Rows.Count == 0)
                return;

            LearnSite.BLL.CourseKB bll = new LearnSite.BLL.CourseKB();
            int ok = 0;
            for (int i = 0; i < kdt.Rows.Count; i++)
            {
                DataRow row = kdt.Rows[i];
                string kbPath = row["KbPath"] == DBNull.Value ? "" : row["KbPath"].ToString();
                if (string.IsNullOrEmpty(kbPath))
                    continue;
                if (bll.SaveBinding(Cid, kbPath))
                    ok++;
            }
            if (ok > 0)
                _progressLog.Add("✓ 已导入 " + ok + " 条学案知识库绑定");
        }

        /// <summary>
        /// 添加测评
        /// </summary>
        /// <param name="cdt"></param>
        /// <param name="pdt"></param>
        /// <param name="Cid"></param>
        /// <param name="Hid"></param>
        private static void CreateConsole(DataTable cdt, DataTable pdt, int Cid, int Hid)
        {
            int dCount = cdt.Rows.Count;
            LearnSite.BLL.Consoles bll = new LearnSite.BLL.Consoles();
            for (int i = 0; i < dCount; i++)
            {
                LearnSite.Model.Consoles model = new LearnSite.Model.Consoles();
                model = bll.GetModel(cdt, i);
                int oldMcid = model.Ncid.Value;
                string thisMcontent = model.Ncontent;
                model.Ncid = Cid;//更换成新学案编号
                model.Nhid = Hid;//换成导入老师
                string oldstr = "store/" + oldMcid.ToString();
                string newstr = "store/" + Cid.ToString();
                model.Ncontent = CaseInsenstiveReplace(thisMcontent, oldstr, newstr);//替换链接地址
                int oldNid = model.Nid;
                int newNid = bll.Add(model);//增加测评
                if (pdt != null)
                {
                    DataView dv = new DataView(pdt);
                    dv.RowFilter = "Pnid=" + oldNid.ToString();//直接过滤得到该旧测评的试题
                    CreateProblem(dv.ToTable(), newNid, Hid, Cid);
                }
            }
        }


        /// <summary>
        /// 添加测评试题
        /// </summary>
        /// <param name="dtTopicDiscuss"></param>
        /// <param name="Cid"></param>
        private static void CreateProblem(DataTable dt, int Nid, int Hid,int Cid)
        {
            int dCount = dt.Rows.Count;
            LearnSite.BLL.Problems bll = new LearnSite.BLL.Problems();
            for (int i = 0; i < dCount; i++)
            {
                LearnSite.Model.Problems model = new LearnSite.Model.Problems();
                model = bll.GetModel(dt,i);
                model.Pnid = Nid;//更换成测评试题编号
                model.Phid = Hid;//换成导入老师
                model.Pcid = Cid;
                bll.Add(model);//增加测评试题
            }
        }
       /// <summary>
        /// 添加学案调查ok
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="Cid"></param>
        private static void CreateExam(DataTable dt, int Cid, int Hid)
        {
            int dCount = dt.Rows.Count;
            LearnSite.BLL.Exams bll = new LearnSite.BLL.Exams();
            for (int i = 0; i < dCount; i++)
            {
                LearnSite.Model.Exams model = new LearnSite.Model.Exams();
                model = bll.GetModelDataRow(dt, i);
                model.Cid = Cid;//更换成新学案编号
                model.Hid = Hid;//换成导入老师
                int newvid = bll.Add(model);//增加学案调查
            }
        }
        /// <summary>
        /// 从旧版学案导入Survey调查测验（Vtype=1 测验、Vtype=0 调查都导入）
        /// </summary>
        private static void CreateSurveyImport(DataTable sdt, DataTable qdt, DataTable idt, int Cid, int Hid)
        {
            int sCount = sdt.Rows.Count;
            LearnSite.BLL.Survey surveyBll = new LearnSite.BLL.Survey();
            for (int i = 0; i < sCount; i++)
            {
                LearnSite.Model.Survey model = surveyBll.GetModel(sdt, i);
                int oldCid = model.Vcid ?? 0;
                int oldVid = model.Vid;
                model.Vcid = Cid;
                model.Vhid = Hid;
                model.Vdate = DateTime.Now;
                if (!model.Vtype.HasValue)
                    model.Vtype = 0;//老数据可能没写 Vtype，按调查处理
                int newVid = surveyBll.Add(model);

                if (qdt != null && newVid > 0)
                {
                    DataView qdv = new DataView(qdt);
                    if (qdv.Table.Columns.Contains("Qvid"))
                    {
                        qdv.RowFilter = "Qvid=" + oldVid.ToString();
                        CreateSurveyQuestion(qdv.ToTable(), newVid, Cid, idt, oldCid);
                    }
                }

                // 更新题目总数和总分
                surveyBll.Updatevtotal(newVid);
                surveyBll.Updatevscore(newVid);
            }
        }

        /// <summary>
        /// 添加SurveyQuestion调查题目
        /// </summary>
        private static void CreateSurveyQuestion(DataTable qdt, int newVid, int Cid, DataTable idt, int oldCid)
        {
            int qCount = qdt.Rows.Count;
            LearnSite.BLL.SurveyQuestion questionBll = new LearnSite.BLL.SurveyQuestion();
            for (int i = 0; i < qCount; i++)
            {
                LearnSite.Model.SurveyQuestion qmodel = questionBll.GetModel(qdt, i);
                int oldQid = qmodel.Qid;
                qmodel.Qvid = newVid;
                qmodel.Qcid = Cid;

                // 替换Qtitle中的store路径
                if (oldCid > 0 && !string.IsNullOrEmpty(qmodel.Qtitle))
                {
                    string oldstr = "store/" + oldCid.ToString();
                    string newstr = "store/" + Cid.ToString();
                    qmodel.Qtitle = CaseInsenstiveReplace(qmodel.Qtitle, oldstr, newstr);
                }

                int newQid = questionBll.Add(qmodel);

                if (idt != null && newQid > 0)
                {
                    DataView idv = new DataView(idt);
                    if (idv.Table.Columns.Contains("Mqid"))
                    {
                        idv.RowFilter = "Mqid=" + oldQid.ToString();
                        CreateSurveyItem(idv.ToTable(), newQid, newVid, Cid);
                    }
                }
            }
        }

        /// <summary>
        /// 添加SurveyItem调查选项
        /// </summary>
        private static void CreateSurveyItem(DataTable idt, int newQid, int newVid, int Cid)
        {
            int iCount = idt.Rows.Count;
            LearnSite.BLL.SurveyItem itemBll = new LearnSite.BLL.SurveyItem();
            for (int i = 0; i < iCount; i++)
            {
                LearnSite.Model.SurveyItem imodel = itemBll.GetModel(idt, i);
                imodel.Mqid = newQid;
                imodel.Mvid = newVid;
                imodel.Mcid = Cid;
                itemBll.Add(imodel);
            }
        }

        /// <summary>
        /// 添加表单
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="Cid"></param>
        /// <param name="Hid"></param>
        private static void CreateTxtForm(DataTable dt, int Cid)
        {
            int dCount = dt.Rows.Count;
            LearnSite.BLL.TxtForm bll = new BLL.TxtForm();
            for (int i = 0; i < dCount; i++)
            {
                LearnSite.Model.TxtForm model = new Model.TxtForm();
                model = bll.DataRowToModel(dt.Rows[i]);
                int oldMcid = model.Mcid.Value;
                string thisMcontent = model.Mcontent;
                model.Mcid = Cid;
                string oldstr = "store/" + oldMcid.ToString();
                string newstr = "store/" + Cid.ToString();
                model.Mcontent = CaseInsenstiveReplace(thisMcontent, oldstr, newstr);//替换链接地址
                bll.Add(model);
            }        
        }

        /// <summary>
        /// 添加学案讨论ok
        /// </summary>
        /// <param name="dtTopicDiscuss"></param>
        /// <param name="Cid"></param>
        private static void CreateTopicDiscuss(DataTable dt, int Cid, int Hid)
        {
            int dCount = dt.Rows.Count;
            LearnSite.BLL.TopicDiscuss bll = new LearnSite.BLL.TopicDiscuss();
           for (int i = 0; i < dCount; i++)
            {
                LearnSite.Model.TopicDiscuss model = new LearnSite.Model.TopicDiscuss();
                model = bll.GetModel(dt, i);
                int oldMcid = model.Tcid.Value;
                string thisMcontent = model.Tcontent;
                model.Tcid = Cid;//更换成新学案编号
                model.Tteacher = Hid;//换成导入老师
                string oldstr = "store/" + oldMcid.ToString();
                string newstr = "store/" + Cid.ToString();
                model.Tcontent = CaseInsenstiveReplace(thisMcontent, oldstr, newstr);//替换链接地址
                bll.Add(model);//增加学案讨论
            }
        }
        /// <summary>
        /// 添加学案活动
        /// </summary>
        /// <param name="dtMission"></param>
        /// <param name="dtJudgeArg"></param>
        /// <param name="Cid"></param>
        /// <param name="Hid"></param>
        private static void CreateMission(DataTable dtMission, DataTable dtJudgeArg, int Cid,int Hid)
        {
            int mCount = dtMission.Rows.Count;
            LearnSite.BLL.Mission bll = new LearnSite.BLL.Mission();
            for (int i = 0; i < mCount; i++)
            {
                LearnSite.Model.Mission ms = new LearnSite.Model.Mission();
                ms = bll.GetTableModel(dtMission, i);
                int oldMcid = ms.Mcid.Value;
                string thisMcontent = ms.Mcontent;
                ms.Mcid = Cid;//更换成新学案编号
                string oldstr = "store/" + oldMcid.ToString();
                string newstr = "store/" + Cid.ToString();
                ms.Mcontent = CaseInsenstiveReplace(thisMcontent, oldstr, newstr);//替换链接地址
                string thisMexample = ms.Mexample;
                ms.Mexample = thisMexample.Replace(oldstr, newstr);
                ms.Mgroup = false;
                int oldMid = ms.Mid;
                int newMid= bll.Add(ms);//增加学案活动

                if (dtJudgeArg != null)
                {
                    DataView dv = new DataView(dtJudgeArg);
                    if (dv.Table.Columns.Contains("Jmid"))
                    {
                        dv.RowFilter = "Jmid=" + oldMid.ToString();//直接过滤得到该旧测评的试题
                        CreateJudgeArg(dv.ToTable(), newMid, Hid, Cid);
                    }
                }
            }        
        }

        /// <summary>
        /// 添加测评试题
        /// </summary>
        /// <param name="dtTopicDiscuss"></param>
        /// <param name="Cid"></param>
        private static void CreateJudgeArg(DataTable dt, int Mid, int Hid, int Cid)
        {
            int dCount = dt.Rows.Count;
            LearnSite.BLL.JudgeArg bll = new LearnSite.BLL.JudgeArg();
            for (int i = 0; i < dCount; i++)
            {
                LearnSite.Model.JudgeArg model = new LearnSite.Model.JudgeArg();
                model = bll.GetModel(dt, i);
                model.Jmid = Mid;//更换成测评试题编号
                model.Jhid = Hid;//换成导入老师
                string oldcidstr = "/" + model.Jcid.ToString() + "/";
                string newcidstr = "/" + Cid.ToString() + "/";
                model.Jthumb = model.Jthumb.Replace(oldcidstr, newcidstr);
                model.Jcid = Cid;
                bll.Add(model);//增加测评试题
            }
        }
        
        /// <summary>
        /// 新建学案，返回学案编号
        /// </summary>
        /// <param name="dtCourse"></param>
        /// <returns></returns>
        private static int CreateCourse(DataTable dtCourse, int cobj, int Hid)
        {
            int newCid = 0;
            LearnSite.Model.Courses cs = new LearnSite.Model.Courses();
            LearnSite.BLL.Courses bll = new LearnSite.BLL.Courses();
            cs = bll.GetTableModel(dtCourse);//获得学案的model
            int thisCid = cs.Cid;
            string thisCcontent = cs.Ccontent;
            cs.Cterm = Int32.Parse(LearnSite.Common.XmlHelp.GetTerm());//替换成当前学期
            cs.Cdate = DateTime.Now;
            cs.Cobj = cobj;//替换成当前年级
            cs.Cks = bll.CksMaxValue(cs.Cterm.Value, cs.Cobj.Value, Hid);//替换成当前年级的最新课节
            cs.Chid = Hid;
            cs.Cfiletype = "txt";
            newCid = bll.Add(cs);//获得新增学案的Cid

            string oldstr = "store/" + thisCid.ToString();
            string newstr = "store/" + newCid.ToString();
            string newCcontent =CaseInsenstiveReplace(thisCcontent,oldstr, newstr);//替换链接地址
            string newCbanner = cs.Cbanner.Replace(thisCid.ToString(), newCid.ToString());
            bll.UpdateCcontent(newCid, newCcontent,newCbanner);//更新内容

            return newCid;
        }

        /// <summary>
        /// 递归调用自己，直接删除目录下后缀为asp|aspx的非法文件
        /// </summary>
        /// <param name="strDir">物理目录地址</param>
        private static void DelOtherFiles (string strDir)
        {
            if (Directory.Exists(strDir))
            {
                string[] strDirs = Directory.GetDirectories(strDir);
                string[] strFiles = Directory.GetFiles(strDir);
                foreach (string strFile in strFiles)
                {
                    bool isdel = false;
                    string[] strType = GetFileType();
                    foreach (string myType in strType)
                    {
                        if (myType == GetSingleFileType(strFile))
                        {
                            isdel = true;
                        }
                    }
                    if (isdel)
                    {
                        File.Delete(strFile);
                    }
                }

                foreach (string strdir in strDirs)
                {
                    DelOtherFiles(strdir);                       
                }

            }

        }


        /// <summary>
        /// 获取非法文件的后缀名的集合
        /// </summary>
        /// <returns></returns>
        private static string[] GetFileType()
        {
            string AllFileType = "asp|aspx";
            string[] GetFileTypes = AllFileType.Split(new char[] { '|' });
            return GetFileTypes;
        }

        /// <summary>
        /// 获取文件名后缀
        /// </summary>
        /// <param name="myfile"></param>
        /// <returns></returns>
        private static string GetSingleFileType(string myfile)
        {
            return myfile.Substring(myfile.LastIndexOf(".") + 1).ToLower();
        }

        static string CaseInsenstiveReplace(string originalString, string oldValue, string newValue)
        {
            Regex regEx = new Regex(oldValue,RegexOptions.IgnoreCase | RegexOptions.Multiline);
            return regEx.Replace(originalString, newValue);
        }
    }
}