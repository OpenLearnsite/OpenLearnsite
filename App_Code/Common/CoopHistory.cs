using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web;

namespace LearnSite.Common
{
    /// <summary>
    /// 协作文档历史版本：列出版本清单、读取版本信息、回滚到指定版本。
    /// 快照文件由 CoopMerge.SnapshotVersion 在每次保存前生成：_g{组号}.v{版本}.{扩展名}，
    /// 同时备份当时的 meta 为 _g{组号}.v{版本}.meta.json，用来显示保存者与保存时间。
    /// </summary>
    public static class CoopHistory
    {
        public sealed class VersionInfo
        {
            public int Version;
            public string Time = "";
            public string Saver = "";
            public string Pos = "";
            public long Size;
            public bool IsCurrent;
        }

        public static string TargetPath(string dir, int gid, string ext)
        {
            return Path.Combine(dir, "_g" + gid + "." + ext);
        }

        public static string MetaPath(string dir, int gid)
        {
            return Path.Combine(dir, "_g" + gid + ".meta.json");
        }

        public static string SnapshotPath(string dir, int gid, int version, string ext)
        {
            return Path.Combine(dir, "_g" + gid + ".v" + version + "." + ext);
        }

        /// <summary>按课程+活动+组号定位 data/学年/年级/班级/课程/活动 目录。</summary>
        public static string FindGroupDir(string root, int cid, int lxid, int gid)
        {
            if (!Directory.Exists(root)) return "";
            try
            {
                foreach (string year in Directory.GetDirectories(root))
                {
                    if (Path.GetFileName(year).StartsWith("_")) continue;
                    foreach (string grade in Directory.GetDirectories(year))
                    {
                        foreach (string klass in Directory.GetDirectories(grade))
                        {
                            string dir = Path.Combine(klass, cid.ToString(), lxid.ToString());
                            if (!Directory.Exists(dir)) continue;
                            if (File.Exists(Path.Combine(dir, "_g" + gid + ".meta.json"))) return dir;
                            if (Directory.GetFiles(dir, "_g" + gid + ".*").Length > 0) return dir;
                        }
                    }
                }
            }
            catch
            {
            }
            return "";
        }

        /// <summary>活动对应文档扩展名：文字 docx / 表格 xlsx / 演示 pptx。</summary>
        public static string ExtForMission(LearnSite.Model.Mission mission)
        {
            return mission == null ? "docx" : ExtFor(mission.Mfiletype, mission.Mexample);
        }

        public static string ExtFor(string mfiletype, string mexample)
        {
            string app = (mfiletype ?? "").Trim().ToLowerInvariant();
            if (app != "ledger" && app != "lectern" && app != "quire")
            {
                string url = mexample ?? "";
                int index = url.IndexOf('?');
                app = "";
                if (index >= 0 && index < url.Length - 1)
                {
                    System.Collections.Specialized.NameValueCollection nv = HttpUtility.ParseQueryString(url.Substring(index));
                    app = (nv["app"] ?? "").Trim().ToLowerInvariant();
                }
            }
            switch (app)
            {
                case "ledger":
                    return "xlsx";
                case "lectern":
                    return "pptx";
                default:
                    return "docx";
            }
        }

        /// <summary>教师评分时冻结一份当前版本：_g{组号}.score.v{版本}.{扩展名}，同一版本只留一份。</summary>
        public static void CaptureScoreSnapshot(string dir, int gid, string ext)
        {
            try
            {
                if (!Directory.Exists(dir) || gid <= 0) return;
                string target = TargetPath(dir, gid, ext);
                if (!File.Exists(target)) return;
                int version = IntOf(ReadMeta(MetaPath(dir, gid)), "version");
                if (version <= 0) return;
                string snapshot = Path.Combine(dir, "_g" + gid + ".score.v" + version + "." + ext);
                if (!File.Exists(snapshot)) File.Copy(target, snapshot, true);
            }
            catch
            {
            }
        }

        /// <summary>取最近一次评分快照，供教师评阅预览；没有则返回 null。</summary>
        public static string LatestScorePath(string dir, int gid, string ext, out int version)
        {
            version = 0;
            try
            {
                if (!Directory.Exists(dir) || gid <= 0) return null;
                string best = null;
                foreach (string file in Directory.GetFiles(dir, "_g" + gid + ".score.v*." + ext))
                {
                    string name = Path.GetFileName(file);
                    string mid = name.Substring(("_g" + gid + ".score.v").Length);
                    int dot = mid.IndexOf('.');
                    if (dot <= 0) continue;
                    int ver;
                    if (!int.TryParse(mid.Substring(0, dot), out ver)) continue;
                    if (best == null || ver > version)
                    {
                        best = file;
                        version = ver;
                    }
                }
                return best;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// 重置组文件：用活动范例（没有范例时表格生成空白工作簿）作为新内容，
        /// 当前版本先留快照，版本号继续加一，历史版本全部保留。
        /// </summary>
        public static bool Reset(string dir, int gid, string ext, string templatePath, string operatorName,
            out int newVersion, out string error)
        {
            newVersion = 0;
            error = null;
            if (!Directory.Exists(dir))
            {
                error = "活动目录不存在。";
                return false;
            }

            byte[] fresh;
            string source;
            try
            {
                if (!string.IsNullOrEmpty(templatePath) && File.Exists(templatePath))
                {
                    fresh = File.ReadAllBytes(templatePath);
                    source = "范例";
                }
                else if (ext == "xlsx")
                {
                    NPOI.XSSF.UserModel.XSSFWorkbook wb = new NPOI.XSSF.UserModel.XSSFWorkbook();
                    wb.CreateSheet("Sheet1");
                    using (MemoryStream ms = new MemoryStream())
                    {
                        wb.Write(ms);
                        fresh = ms.ToArray();
                    }
                    source = "空白文档";
                }
                else
                {
                    error = "该活动没有范例文件，无法重置为空白，请先在活动编辑页上传范例文件。";
                    return false;
                }
            }
            catch (Exception ex)
            {
                error = "准备重置内容失败：" + ex.Message;
                return false;
            }

            string target = TargetPath(dir, gid, ext);
            string metaPath = MetaPath(dir, gid);
            HttpApplicationState app = HttpContext.Current == null ? null : HttpContext.Current.Application;
            if (app != null) app.Lock();
            try
            {
                int current = IntOf(ReadMeta(metaPath), "version");
                if (File.Exists(target)) CoopMerge.SnapshotVersion(dir, gid, ext, current, target);

                WriteFileAtomic(target, fresh);
                newVersion = current + 1;
                WriteMeta(metaPath, newVersion, fresh.Length, "重置为" + source,
                    string.IsNullOrEmpty(operatorName) ? "教师" : operatorName);
                return true;
            }
            catch (Exception ex)
            {
                error = "重置失败：" + ex.Message;
                return false;
            }
            finally
            {
                if (app != null) app.UnLock();
            }
        }

        /// <summary>按版本号倒序列出：当前版本 + 历史快照。</summary>
        public static List<VersionInfo> List(string dir, int gid, string ext)
        {
            List<VersionInfo> list = new List<VersionInfo>();
            if (!Directory.Exists(dir) || gid <= 0) return list;

            string target = TargetPath(dir, gid, ext);
            int current = 0;
            if (File.Exists(target))
            {
                Dictionary<string, string> meta = ReadMeta(MetaPath(dir, gid));
                current = IntOf(meta, "version");
                VersionInfo now = new VersionInfo();
                now.Version = current;
                now.IsCurrent = true;
                now.Size = new FileInfo(target).Length;
                now.Time = MetaText(meta, "lastTime", File.GetLastWriteTime(target));
                now.Saver = MetaText(meta, "lastSname", null);
                now.Pos = MetaText(meta, "lastPos", null);
                if (current > 0) list.Add(now);
            }

            try
            {
                foreach (string file in Directory.GetFiles(dir, "_g" + gid + ".v*." + ext))
                {
                    string name = Path.GetFileName(file);
                    string mid = name.Substring(("_g" + gid + ".v").Length);
                    int dot = mid.IndexOf('.');
                    if (dot <= 0) continue;
                    int version;
                    if (!int.TryParse(mid.Substring(0, dot), out version)) continue;
                    if (version <= 0) continue;   // v0 是合并基准快照，不作为历史版本展示
                    if (version == current) continue;

                    Dictionary<string, string> meta = ReadMeta(Path.Combine(dir, "_g" + gid + ".v" + version + ".meta.json"));
                    VersionInfo v = new VersionInfo();
                    v.Version = version;
                    v.Size = new FileInfo(file).Length;
                    v.Time = MetaText(meta, "lastTime", File.GetLastWriteTime(file));
                    v.Saver = MetaText(meta, "lastSname", null);
                    v.Pos = MetaText(meta, "lastPos", null);
                    list.Add(v);
                }
            }
            catch
            {
            }

            list.Sort(delegate (VersionInfo a, VersionInfo b) { return b.Version.CompareTo(a.Version); });
            return list;
        }

        /// <summary>
        /// 回滚：先把当前版本留成快照，再用历史版本覆盖当前文件，版本号继续加一。
        /// 返回 false 时 error 给出原因。
        /// </summary>
        public static bool Rollback(string dir, int gid, string ext, int version, string operatorName,
            out int newVersion, out string error)
        {
            newVersion = 0;
            error = null;
            if (!Directory.Exists(dir))
            {
                error = "活动目录不存在。";
                return false;
            }
            string snapshot = SnapshotPath(dir, gid, version, ext);
            if (version <= 0 || !File.Exists(snapshot))
            {
                error = "第 " + version + " 版快照不存在，可能已被清理。";
                return false;
            }

            string target = TargetPath(dir, gid, ext);
            string metaPath = MetaPath(dir, gid);
            HttpApplicationState app = HttpContext.Current == null ? null : HttpContext.Current.Application;
            if (app != null) app.Lock();
            try
            {
                int current = IntOf(ReadMeta(metaPath), "version");
                if (File.Exists(target))
                {
                    CoopMerge.SnapshotVersion(dir, gid, ext, current, target);
                }

                File.Copy(snapshot, target, true);
                newVersion = current + 1;
                long size = new FileInfo(target).Length;
                WriteMeta(metaPath, newVersion, size, "回滚到第 " + version + " 版",
                    string.IsNullOrEmpty(operatorName) ? "教师" : operatorName);
                return true;
            }
            catch (Exception ex)
            {
                error = "回滚失败：" + ex.Message;
                return false;
            }
            finally
            {
                if (app != null) app.UnLock();
            }
        }

        private static string MetaText(Dictionary<string, string> meta, string key, DateTime? fileTime)
        {
            string value;
            if (meta.TryGetValue(key, out value) && !string.IsNullOrEmpty(value)) return value;
            if (fileTime.HasValue) return fileTime.Value.ToString("yyyy-MM-dd HH:mm:ss");
            return "";
        }

        private static int IntOf(Dictionary<string, string> meta, string key)
        {
            string value;
            int result;
            if (meta.TryGetValue(key, out value) && int.TryParse(value, out result)) return result;
            return 0;
        }

        /* -------------------------------------------------- meta 读写 */

        private static readonly string[] MetaKeys = new string[]
        {
            "version", "size", "mtimeUtcTicks", "lastSnum", "lastSname", "lastPos", "lastTime"
        };

        private static Dictionary<string, string> ReadMeta(string path)
        {
            Dictionary<string, string> result = new Dictionary<string, string>();
            try
            {
                if (!File.Exists(path)) return result;
                string json = File.ReadAllText(path, Encoding.UTF8);
                foreach (string key in MetaKeys)
                {
                    string value = JsonValue(json, key);
                    if (value != null) result[key] = value;
                }
            }
            catch
            {
            }
            return result;
        }

        /// <summary>从扁平 JSON 中取一个字段的原始文本（字符串去引号、数字保持文本）。</summary>
        private static string JsonValue(string json, string key)
        {
            if (string.IsNullOrEmpty(json)) return null;
            string token = "\"" + key + "\"";
            int at = json.IndexOf(token, StringComparison.Ordinal);
            if (at < 0) return null;
            int i = at + token.Length;
            while (i < json.Length && (json[i] == ' ' || json[i] == '\t' || json[i] == '\r' || json[i] == '\n')) i++;
            if (i >= json.Length || json[i] != ':') return null;
            i++;
            while (i < json.Length && (json[i] == ' ' || json[i] == '\t' || json[i] == '\r' || json[i] == '\n')) i++;
            if (i >= json.Length) return null;

            if (json[i] == '"')
            {
                i++;
                StringBuilder sb = new StringBuilder();
                while (i < json.Length)
                {
                    char ch = json[i];
                    if (ch == '\\' && i + 1 < json.Length)
                    {
                        char next = json[i + 1];
                        switch (next)
                        {
                            case '"': sb.Append('"'); break;
                            case '\\': sb.Append('\\'); break;
                            case '/': sb.Append('/'); break;
                            case 'n': sb.Append('\n'); break;
                            case 'r': sb.Append('\r'); break;
                            case 't': sb.Append('\t'); break;
                            default: sb.Append(next); break;
                        }
                        i += 2;
                        continue;
                    }
                    if (ch == '"') break;
                    sb.Append(ch);
                    i++;
                }
                return sb.ToString();
            }

            int start = i;
            while (i < json.Length && json[i] != ',' && json[i] != '}') i++;
            return json.Substring(start, i - start).Trim();
        }

        private static void WriteMeta(string metaPath, int version, long size, string pos, string saver)
        {
            string json = "{\"version\":" + version
                + ",\"size\":" + size
                + ",\"mtimeUtcTicks\":" + JStr("")
                + ",\"lastSnum\":" + JStr("")
                + ",\"lastSname\":" + JStr(saver)
                + ",\"lastPos\":" + JStr(pos)
                + ",\"lastTime\":" + JStr(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))
                + "}";
            WriteFileAtomic(metaPath, Encoding.UTF8.GetBytes(json));
            // 让心跳读取的版本缓存立刻失效，组员下一个心跳就能看到新版本号
            CoopVersionCache.Invalidate(metaPath);
        }

        private static string JStr(string value)
        {
            if (value == null) return "\"\"";
            StringBuilder sb = new StringBuilder("\"");
            foreach (char ch in value)
            {
                switch (ch)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\t': sb.Append("\\t"); break;
                    default:
                        if (ch < ' ') sb.Append(' ');
                        else sb.Append(ch);
                        break;
                }
            }
            return sb.Append('"').ToString();
        }

        private static void WriteFileAtomic(string path, byte[] data)
        {
            string dir = Path.GetDirectoryName(path);
            string temp = Path.Combine(string.IsNullOrEmpty(dir) ? "." : dir,
                Path.GetFileName(path) + "." + Guid.NewGuid().ToString("N") + ".tmp");
            try
            {
                File.WriteAllBytes(temp, data);
                if (File.Exists(path)) File.Delete(path);
                File.Move(temp, path);
            }
            finally
            {
                try { if (File.Exists(temp)) File.Delete(temp); }
                catch { }
            }
        }
    }
}
