using System;
using System.Collections.Generic;
using System.Web;
using System.Data;
using Newtonsoft.Json;
using System.IO;
using System.Text;
using System.Globalization;
using System.Threading;

namespace LearnSite.Common
{
    /// <summary>
    ///chathistory 的摘要说明
    /// </summary>
    public class chathistory
    {
        private static readonly object _lock = new object();
        private static int _nextIndex = 0;
        //被禁言的分组隔离键（内存态，站点进程重启后失效）
        private static HashSet<string> _mutedScopes = new HashSet<string>(StringComparer.Ordinal);

        public class ChatRecord
        {
            public int index { get; set; }
            public string raw { get; set; }
            public string word { get; set; }
            public string snum { get; set; }
            public string sname { get; set; }
            public string txtform { get; set; }
            public string sgroup { get; set; }
            public string talktime { get; set; }
        }

        public class ChatAddResult
        {
            public bool ok { get; set; }
            public int count { get; set; }
            public int index { get; set; }
            /// <summary>
            /// 该小组已被老师禁言，消息被拒绝
            /// </summary>
            public bool muted { get; set; }
        }

        /// <summary>
        /// 一个小组聊天分组（隔离键）的汇总，供管理页展示
        /// </summary>
        public class ChatScopeSummary
        {
            public string scope { get; set; }
            public string grade { get; set; }
            public string classno { get; set; }
            public string group { get; set; }
            public string lesson { get; set; }
            public string lessonTitle { get; set; }
            public int count { get; set; }
            public bool muted { get; set; }
            public string lastTime { get; set; }
        }

        public class ChatPollItem
        {
            public int index { get; set; }
            public string word { get; set; }
            public string snum { get; set; }
            public string sname { get; set; }
            public string txtform { get; set; }
            public string sgroup { get; set; }
            public string talktime { get; set; }
        }

        public class ChatPollResult
        {
            public int lastIndex { get; set; }
            public List<ChatPollItem> items { get; set; }
        }

        public  chathistory()
        {
            //
            //TODO: 在此处添加构造函数逻辑
            //
        }
        static List<ChatRecord> list = new List<ChatRecord>();
        public static string chatDir = "~/Chatfile/";
        public static string chatUrl = "../Chatfile/";

        /// <summary>
        /// 获取聊天上传的物理路径，如果没有目录则创建
        /// </summary>
        /// <param name="Sid"></param>
        /// <returns></returns>
        public static string GetChatPath(string Sid)
        {
            string chatPath = HttpContext.Current.Server.MapPath(chatDir);
            if (!Directory.Exists(chatPath))
                Directory.CreateDirectory(chatPath);

            string SidPath = Flatform.Checkbdir(chatPath) + Sid;//学生id
            if (!Directory.Exists(SidPath))
                Directory.CreateDirectory(SidPath);

            return Flatform.Checkbdir(SidPath);
        }

        public class Fcupmsg {
            private int _status=0;
            private string _message="没有数据";
            private string _url = "";
            private string _file_index = "";

            public int status
            {
                get { return this._status; }
                set { this._status = value; }
            }
            public string message
            {
                get { return this._message; }
                set { this._message = value; }
            }
            public string url
            {
                get { return this._url; }
                set { this._url = value; }
            }
            public string file_index
            {
                get { return this._file_index; }
                set { this._file_index = value; }
            }
        }

        /// <summary>
        /// 返回上传的文件名
        /// </summary>
        /// <returns></returns>
        public static string UpChatFile()
        {
            Model.Cook cook = new Model.Cook();
            string sid = cook.Sid.ToString();
            string furl = chatUrl + sid;
            string fpath = GetChatPath(sid);

            Fcupmsg msg = new Fcupmsg();

            HttpPostedFile upfile = HttpContext.Current.Request.Files["file_data"];
            int flen = upfile.ContentLength;
            string fname = HttpContext.Current.Request.Form["file_name"];
            fname = LearnSite.Common.WordProcess.FilterSpecial(fname);
            string file_index = HttpContext.Current.Request.Form["file_index"];
            string file_total = HttpContext.Current.Request.Form["file_total"];
            furl = furl + "/" + fname;
            fpath = System.IO.Path.Combine(fpath, fname);
            if (flen > 0)
            {
                FileMode fMode = File.Exists(fpath) ? FileMode.Append : FileMode.Create;
                Byte[] fdata = new Byte[flen];
                Stream sr = upfile.InputStream;
                sr.Read(fdata, 0, flen);

                using (FileStream fs = new FileStream(fpath, fMode))
                {
                    fs.Position = fs.Length;
                    fs.Write(fdata, 0, fdata.Length);
                }

                msg.url = furl;
                msg.file_index = file_index;
                if (file_index == file_total)
                {
                    msg.status = 2;
                    msg.message = "上传成功";
                }
                else
                {
                    msg.status = 1;
                    msg.message = "正在上传";
                }

            }
            return JsonConvert.SerializeObject(msg);
        }



        public static ChatAddResult add(string dic)
        {
            if (dic == null)
            {
                dic = "";
            }

            lock (_lock)
            {
                int index = Interlocked.Increment(ref _nextIndex);
                list.Add(CreateRecord(dic, index));
                TrimHistoryIfNeeded();

                return new ChatAddResult
                {
                    ok = true,
                    count = list.Count,
                    index = index
                };
            }
        }

        /// <summary>
        /// 读取历史记录集
        /// </summary>
        /// <returns></returns>
        public static string get()
        {
            string jsonData = "";
            lock (_lock)
            {
                if (list.Count > 0)
                {
                    TrimHistoryIfNeeded();

                    List<string> rawList = new List<string>();
                    foreach (ChatRecord record in list)
                    {
                        rawList.Add(record.raw);
                    }

                    jsonData = JsonConvert.SerializeObject(rawList);//把List集合转换为json字符串
                }
            }
            return jsonData;
        }

        /// <summary>
        /// 只读取指定隔离键的历史记录集（仅聊天消息）。
        /// 每课隔离后页面只加载本班本节课本组的记录，其他班级/其他学案的内容不会进入页面。
        /// </summary>
        public static string get(string scope)
        {
            if (string.IsNullOrEmpty(scope))
            {
                return get();
            }

            string jsonData = "";
            lock (_lock)
            {
                TrimHistoryIfNeeded();

                List<string> rawList = new List<string>();
                foreach (ChatRecord record in list)
                {
                    if (record.txtform == "chat" && string.Equals(record.sgroup, scope, StringComparison.Ordinal))
                    {
                        rawList.Add(record.raw);
                    }
                }

                if (rawList.Count > 0)
                {
                    jsonData = JsonConvert.SerializeObject(rawList);
                }
            }
            return jsonData;
        }

        public static int GetLatestIndex()
        {
            lock (_lock)
            {
                if (list.Count == 0)
                {
                    return 0;
                }

                return list[list.Count - 1].index;
            }
        }

        /// <summary>
        /// 构造小组聊天的隔离键，格式：c{年级}-{班级}-g{组号}-{课次段}
        /// 课次段取当前上课学案（k{学案编号}），因此学案不同必定不串课；
        /// 项目化课程同一个学案会连着上多节课，记录自然跨课保留。
        /// 该班还没有上过课（班级房间没有学案）时，退回按天 d{yyyyMMdd}，避免全部记录挤在同一个桶里。
        /// </summary>
        public static string BuildScope(int sgrade, int sclass, int sgroup)
        {
            return BuildScope(sgrade, sclass, sgroup, GetCurrentCid(sgrade, sclass));
        }

        /// <summary>
        /// 按指定学案构造隔离键
        /// </summary>
        public static string BuildScope(int sgrade, int sclass, int sgroup, int cid)
        {
            string lesson = cid > 0 ? "k" + cid : "d" + DateTime.Now.ToString("yyyyMMdd");
            return "c" + sgrade + "-" + sclass + "-g" + sgroup + "-" + lesson;
        }

        /// <summary>
        /// 取该班级当前正在上课的学案编号（老师点“上课”时写入 Room.Rcid），未上过课返回0
        /// </summary>
        public static int GetCurrentCid(int sgrade, int sclass)
        {
            try
            {
                LearnSite.BLL.Room rbll = new LearnSite.BLL.Room();
                LearnSite.Model.Room room = rbll.GetModel(sgrade, sclass);
                if (room != null && room.Rcid.HasValue && room.Rcid.Value > 0)
                {
                    return room.Rcid.Value;
                }
            }
            catch
            {
            }
            return 0;
        }

        /// <summary>
        /// 从隔离键中取出小组组号（用于日志和告警展示，保持原有可读性）；
        /// 不是隔离键时原样返回。
        /// </summary>
        public static string ExtractDisplayGroup(string scope)
        {
            if (string.IsNullOrEmpty(scope))
            {
                return "";
            }

            //只处理小组聊天的隔离键；协作填表房间键（txtform-…）等原样保留
            if (!scope.StartsWith("c", StringComparison.Ordinal))
            {
                return scope;
            }

            int pos = scope.IndexOf("-g", StringComparison.Ordinal);
            if (pos < 0)
            {
                return scope;
            }

            int start = pos + 2;
            int end = scope.IndexOf('-', start);
            if (end < 0)
            {
                end = scope.Length;
            }

            string group = scope.Substring(start, end - start);
            return group.Length > 0 ? group : scope;
        }

        /// <summary>
        /// 按隔离键前缀清空聊天记录，例如 c1-2-g3- 清空某班某组、c1-2- 清空某班全部。
        /// 只删除记录、不重置自增序号，避免前端按 messageId 去重时错乱。
        /// </summary>
        public static int ClearByPrefix(string prefix)
        {
            if (string.IsNullOrEmpty(prefix))
            {
                return 0;
            }

            lock (_lock)
            {
                return list.RemoveAll(delegate(ChatRecord record)
                {
                    return record.sgroup != null && record.sgroup.StartsWith(prefix, StringComparison.Ordinal);
                });
            }
        }

        /// <summary>
        /// 清空某个班某节课（学案）的聊天记录，只影响该班该课次，不动其他班级和其他学案；
        /// 同时解除这节课的禁言，避免清完记录还残留禁言状态。
        /// </summary>
        public static int ClearByLesson(int sgrade, int sclass, int cid)
        {
            string prefix = "c" + sgrade + "-" + sclass + "-";
            string lesson = cid > 0 ? "k" + cid : "d" + DateTime.Now.ToString("yyyyMMdd");
            string suffix = "-" + lesson;

            lock (_lock)
            {
                _mutedScopes.RemoveWhere(delegate(string scope)
                {
                    return scope.StartsWith(prefix, StringComparison.Ordinal) && scope.EndsWith(suffix, StringComparison.Ordinal);
                });

                return list.RemoveAll(delegate(ChatRecord record)
                {
                    return record.sgroup != null
                        && record.sgroup.StartsWith(prefix, StringComparison.Ordinal)
                        && record.sgroup.EndsWith(suffix, StringComparison.Ordinal);
                });
            }
        }

        /// <summary>
        /// 清空全部聊天记录并解除全部禁言
        /// </summary>
        public static int ClearAll()
        {
            lock (_lock)
            {
                int removed = list.Count;
                list.Clear();
                _mutedScopes.Clear();
                return removed;
            }
        }

        /// <summary>
        /// 当前内存中存在的小组聊天分组汇总（含只被禁言、还没有记录的分组）
        /// </summary>
        public static List<ChatScopeSummary> GetScopeSummaries()
        {
            List<ChatScopeSummary> result = new List<ChatScopeSummary>();
            Dictionary<string, ChatScopeSummary> map = new Dictionary<string, ChatScopeSummary>(StringComparer.Ordinal);

            lock (_lock)
            {
                foreach (ChatRecord record in list)
                {
                    //只统计新的隔离键记录；旧格式（纯组号）属于历史残留，重启即消失，由“清空全部记录”统一处理
                    if (string.IsNullOrEmpty(record.sgroup) || !record.sgroup.StartsWith("c", StringComparison.Ordinal))
                    {
                        continue;
                    }

                    ChatScopeSummary item;
                    if (!map.TryGetValue(record.sgroup, out item))
                    {
                        item = CreateScopeSummary(record.sgroup);
                        map[record.sgroup] = item;
                        result.Add(item);
                    }

                    item.count++;
                    item.lastTime = record.talktime;
                }

                foreach (string scope in _mutedScopes)
                {
                    ChatScopeSummary item;
                    if (!map.TryGetValue(scope, out item))
                    {
                        item = CreateScopeSummary(scope);
                        map[scope] = item;
                        result.Add(item);
                    }
                    item.muted = true;
                }

                foreach (ChatScopeSummary item in result)
                {
                    if (!item.muted)
                    {
                        item.muted = _mutedScopes.Contains(item.scope);
                    }
                }
            }

            return result;
        }

        private static ChatScopeSummary CreateScopeSummary(string scope)
        {
            ChatScopeSummary item = new ChatScopeSummary
            {
                scope = scope,
                grade = "",
                classno = "",
                group = "",
                lesson = "",
                lessonTitle = "",
                count = 0,
                muted = false,
                lastTime = ""
            };

            //解析 c{年级}-{班级}-g{组号}-{课次段}
            string[] parts = scope.Split('-');
            if (parts.Length >= 4)
            {
                item.grade = parts[0].StartsWith("c", StringComparison.Ordinal) ? parts[0].Substring(1) : parts[0];
                item.classno = parts[1];
                item.group = parts[2].StartsWith("g", StringComparison.Ordinal) ? parts[2].Substring(1) : parts[2];

                string lesson = parts[3];
                if (lesson.StartsWith("k", StringComparison.Ordinal))
                {
                    int cid;
                    if (int.TryParse(lesson.Substring(1), out cid))
                    {
                        item.lesson = "学案编号 " + cid;
                        item.lessonTitle = GetCourseTitle(cid);
                    }
                    else
                    {
                        item.lesson = lesson;
                    }
                }
                else if (lesson.StartsWith("d", StringComparison.Ordinal))
                {
                    item.lesson = "按天（老师未点上课）";
                }
                else
                {
                    item.lesson = lesson;
                }
            }
            else
            {
                item.group = ExtractDisplayGroup(scope);
            }

            return item;
        }

        private static string GetCourseTitle(int cid)
        {
            try
            {
                LearnSite.Model.Courses course = new LearnSite.BLL.Courses().GetModel(cid);
                if (course != null && !string.IsNullOrEmpty(course.Ctitle))
                {
                    return course.Ctitle;
                }
            }
            catch
            {
            }
            return "";
        }

        /// <summary>
        /// 禁言某个分组隔离键
        /// </summary>
        public static void MuteScope(string scope)
        {
            if (string.IsNullOrEmpty(scope))
            {
                return;
            }

            lock (_lock)
            {
                _mutedScopes.Add(scope);
            }
        }

        /// <summary>
        /// 解除某个分组隔离键的禁言
        /// </summary>
        public static void UnmuteScope(string scope)
        {
            if (string.IsNullOrEmpty(scope))
            {
                return;
            }

            lock (_lock)
            {
                _mutedScopes.Remove(scope);
            }
        }

        /// <summary>
        /// 解除全部禁言
        /// </summary>
        public static void UnmuteAll()
        {
            lock (_lock)
            {
                _mutedScopes.Clear();
            }
        }

        /// <summary>
        /// 判断分组隔离键是否已被禁言
        /// </summary>
        public static bool IsMuted(string scope)
        {
            if (string.IsNullOrEmpty(scope))
            {
                return false;
            }

            lock (_lock)
            {
                return _mutedScopes.Contains(scope);
            }
        }

        public static ChatPollResult GetMessagesSince(int sinceIndex, string sgroup, int maxCount)
        {
            if (sinceIndex < 0)
            {
                sinceIndex = 0;
            }

            if (maxCount <= 0)
            {
                maxCount = 1;
            }

            if (maxCount > 100)
            {
                maxCount = 100;
            }

            lock (_lock)
            {
                ChatPollResult result = new ChatPollResult
                {
                    lastIndex = sinceIndex,
                    items = new List<ChatPollItem>()
                };

                int latestGlobalIndex = sinceIndex;
                foreach (ChatRecord record in list)
                {
                    if (record.index <= sinceIndex)
                    {
                        continue;
                    }

                    latestGlobalIndex = record.index;
                    if (record.txtform != "chat")
                    {
                        continue;
                    }

                    if (!string.Equals(record.sgroup, sgroup, StringComparison.Ordinal))
                    {
                        continue;
                    }

                    result.items.Add(new ChatPollItem
                    {
                        index = record.index,
                        word = record.word,
                        snum = record.snum,
                        sname = record.sname,
                        txtform = record.txtform,
                        sgroup = record.sgroup,
                        talktime = record.talktime
                    });

                    result.lastIndex = record.index;
                    if (result.items.Count >= maxCount)
                    {
                        return result;
                    }
                }

                result.lastIndex = latestGlobalIndex;
                return result;
            }
        }

        private static ChatRecord CreateRecord(string dic, int index)
        {
            ChatRecord record = new ChatRecord
            {
                index = index,
                raw = dic,
                word = "",
                snum = "",
                sname = "",
                txtform = "chat",
                sgroup = "",
                talktime = ""
            };

            try
            {
                List<string> data = JsonConvert.DeserializeObject<List<string>>(dic);
                if (data != null)
                {
                    if (data.Count > 1 && data[1] != null)
                    {
                        record.word = data[1];
                    }

                    if (data.Count > 2 && data[2] != null)
                    {
                        record.snum = data[2];
                    }

                    if (data.Count > 3 && data[3] != null)
                    {
                        record.sname = data[3];
                    }

                    if (data.Count > 4 && data[4] != null)
                    {
                        record.txtform = data[4];
                    }

                    if (data.Count > 5 && data[5] != null)
                    {
                        record.sgroup = data[5];
                    }

                    if (data.Count > 6 && data[6] != null)
                    {
                        record.talktime = data[6];
                    }
                }
            }
            catch
            {
                // 保持原始消息，兜底让历史列表仍可读。
            }

            return record;
        }

        private static void TrimHistoryIfNeeded()
        {
            if (list.Count > 200)
            {
                list.RemoveRange(0, 100); //如果记录数大于200，则移除一半
            }
        }

        /// <summary>
        /// 取扩展名（如jpg）不含点
        /// </summary>
        /// <param name="filename"></param>
        /// <returns></returns>
        private static string getextions(string filename)
        {
            string ext = Path.GetExtension(filename).ToLower();
            return ext.Replace(".", "");
        }


        public static string Substring(string str, int startIndex, int length)
        {
            if (string.IsNullOrEmpty(str))
            {
                return string.Empty;
            }

            if (startIndex < 0)
            {
                startIndex = Math.Max(StringInfo.ParseCombiningCharacters(str).Length + startIndex, 0);
            }

            if (length < 0)
            {
                length = Math.Max(StringInfo.ParseCombiningCharacters(str).Length + length - startIndex, 0);
            }

            return new StringInfo(str).SubstringByTextElements(startIndex, length);
        }

        /// <summary>
        /// 附件类
        /// </summary>
        public class DiskInfo
        {
            private DataView _dw = null;//文件列表
            private string _durl;//网盘虚拟目录
            private string _droot = chatUrl;//网盘虚拟目录 "../Chatfile/";
            private string _dpath;//网盘物理路径
            private int _dcount = 0;//文件数
            /// <summary>
            /// 网盘虚拟目录
            /// </summary>
            /// <param name="Sgroup"></param>
            /// <param name="Snum"></param>
            public DiskInfo(string Sid)
            {
                _durl = _droot + Sid + "/";
                _dpath = GetChatPath(Sid);
                string ftypes = "jpg,png,jpeg,gif";
                if (!string.IsNullOrEmpty(_durl))
                {
                    DataSet ds = new DataSet();
                    ds.Tables.Add();
                    ds.Tables[0].TableName = "disktable";
                    ds.Tables[0].Columns.Add("fname", typeof(String));
                    ds.Tables[0].Columns.Add("fsize", typeof(String));
                    ds.Tables[0].Columns.Add("furl", typeof(String));
                    ds.Tables[0].Columns.Add("fdate", typeof(DateTime));
                    ds.Tables[0].Columns.Add("ftype", typeof(String));
                    if (Directory.Exists(_dpath))
                    {
                        DirectoryInfo di = new DirectoryInfo(_dpath);
                        FileInfo[] fis = di.GetFiles();
                        float dsizes = 0;
                        foreach (FileInfo fi in fis)
                        {
                            DataRow row;
                            row = ds.Tables[0].NewRow();
                            string fname = fi.Name;
                            string[] farray = fname.Split('.');
                            string fext = getextions(fname);
                            if (!ftypes.Contains(fext))
                            {
                                string fshortname = farray[0];
                                if (fshortname.Length > 6)
                                {
                                    fshortname = Substring(fshortname, 0, 6);
                                }

                                row[0] = fshortname; //文件名
                                float fl = fi.Length;
                                dsizes = dsizes + fl;
                                row[1] = (fl / 1024).ToString("0") + "kb";//大小
                                row[2] = _durl + fname;//超连接
                                row[3] = fi.CreationTime;//创建日期
                                row[4] = "../images/FileType/" + fext + ".gif";//文件类型图标
                                ds.Tables[0].Rows.Add(row);
                                _dcount++;
                            }
                        }
                        ds.AcceptChanges();
                        _dw = ds.Tables[0].DefaultView;
                        _dw.Sort = "fdate desc";
                    }
                    ds.Dispose();
                }
            }
            /// <summary>
            /// 网盘虚拟目录
            /// </summary>
            public string Durl
            {
                set { _durl = value; }
                get { return _durl; }
            }
            /// <summary>
            /// 网盘根虚拟目录
            /// </summary>
            public string Droot
            {
                set { _droot = value; }
                get { return _droot; }
            }
            /// <summary>
            /// 网盘物理路径
            /// </summary>
            public string Dpath
            {
                set { _dpath = value; }
                get { return _dpath; }
            }
            /// <summary>
            /// 文件数
            /// </summary>
            public int Dcount
            {
                set { _dcount = value; }
                get { return _dcount; }
            }
            /// <summary>
            /// 网盘文件列表
            /// </summary>
            public DataView Dw
            {
                set { _dw = value; }
                get { return _dw; }
            }
        }



    }

}
