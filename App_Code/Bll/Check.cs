using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using LearnSite.Model;

namespace LearnSite.BLL
{
    /// <summary>
    /// 课前 / 课后检查的业务逻辑。
    /// 核心规则：组长课后记录 ∩ 学生课前记录 → 一致的项自动通过并按项扣分（1 项 1 分），
    /// 只有一方标记的项进教师待审，由教师逐项认可。
    /// </summary>
    public class Check
    {
        private readonly LearnSite.DAL.Check dal = new LearnSite.DAL.Check();

        /// <summary>8 个检查位，顺序与页面一致。</summary>
        public static readonly string[] KEYS = {
            "HasRubbish", "DrawerClean", "EquipmentArranged", "ChairAdjusted",
            "KeyboardMouseDamaged", "CableUnplugged", "PeripheralUnplugged", "ScreenMarked"
        };

        public static readonly string[] LABELS = {
            "包干区有垃圾", "地面有污渍", "键盘鼠标未摆放整齐", "椅子未归位",
            "键盘或鼠标损坏", "电源线或网线被拔掉", "鼠标键盘被拔掉", "乱涂乱画屏幕桌面键鼠"
        };

        /// <summary>bit 列容错：bool / "True" / 1 / "1" 都能读成 1。</summary>
        public static int B(object v)
        {
            if (v == null || v == DBNull.Value) { return 0; }
            if (v is bool) { return ((bool)v) ? 1 : 0; }
            string s = v.ToString().Trim().ToLower();
            if (s == "true" || s == "1") { return 1; }
            int n;
            if (int.TryParse(s, out n)) { return n > 0 ? 1 : 0; }
            return 0;
        }

        // ==================== 学生端 ====================

        public DataTable GetStudentRecord(int sid, string date, string session)
        {
            return dal.GetStudentRecord(sid, date, session);
        }

        /// <summary>
        /// 提交学生课前检查。已提交返回 -1（调用方直接跳转，不报错）。
        /// 插入成功后立刻做一次比对。
        /// </summary>
        public int SubmitStudent(CheckRecord m)
        {
            if (m == null || m.Snid <= 0) { return 0; }
            if (m.Cdate == null || m.Cdate.Length == 0) { m.Cdate = LearnSite.Common.CheckSession.Today(); }
            if (m.Csession == null || m.Csession.Length == 0) { m.Csession = LearnSite.Common.CheckSession.TimeSlot(); }
            m.Crole = 1;

            DataTable exists = dal.GetStudentRecord(m.Snid, m.Cdate, m.Csession);
            if (exists.Rows.Count > 0) { return -1; }

            int id = dal.Insert(m);
            if (id == -1) { return -1; }
            if (id <= 0) { return 0; }

            Match(m, id);
            return id;
        }

        /// <summary>比对：找该机位最近一条组长课后记录，逐项对照。</summary>
        private void Match(CheckRecord m, int id)
        {
            int subjectSid = 0;
            DataTable pu = dal.GetPrevUser(m.IpAddress, m.Snid);
            if (pu.Rows.Count > 0) { subjectSid = Convert.ToInt32(pu.Rows[0]["snid"]); }

            DataTable lt = dal.GetLatestLeaderBefore(m.IpAddress, id);
            string matchJson = "{\"same\":[],\"diff\":[]}";
            int audit = 0;
            int linkedId = 0;
            int autoCount = 0;

            if (lt.Rows.Count > 0)
            {
                DataRow lr = lt.Rows[0];
                linkedId = Convert.ToInt32(lr["Id"]);
                StringBuilder same = new StringBuilder();
                StringBuilder diff = new StringBuilder();

                for (int i = 0; i < KEYS.Length; i++)
                {
                    int l = B(lr[KEYS[i]]);
                    int s = B(GetField(m, KEYS[i]));
                    if (l == s)
                    {
                        if (same.Length > 0) { same.Append(","); }
                        same.Append("\"").Append(KEYS[i]).Append("\"");
                        if (l == 1) { autoCount++; }
                    }
                    else
                    {
                        if (diff.Length > 0) { diff.Append(","); }
                        diff.Append("{\"k\":\"").Append(KEYS[i]).Append("\",\"l\":").Append(l)
                            .Append(",\"s\":").Append(s).Append("}");
                    }
                }
                matchJson = "{\"same\":[" + same.ToString() + "],\"diff\":[" + diff.ToString() + "]}";
                if (diff.Length == 0) { audit = 1; }
            }

            dal.SaveMatch(id, matchJson, audit, subjectSid, linkedId);

            // 全部一致 → 自动通过，按「双方都标了问题」的项数扣责任学生的分
            if (audit == 1 && autoCount > 0 && subjectSid > 0)
            {
                if (dal.ClaimScore(id) > 0)
                {
                    ApplyScore(subjectSid, autoCount, "课前检查自动通过 " + autoCount.ToString() + " 项", m.Csession);
                }
            }
        }

        private static object GetField(CheckRecord m, string key)
        {
            switch (key)
            {
                case "HasRubbish": return m.HasRubbish;
                case "DrawerClean": return m.DrawerClean;
                case "EquipmentArranged": return m.EquipmentArranged;
                case "ChairAdjusted": return m.ChairAdjusted;
                case "KeyboardMouseDamaged": return m.KeyboardMouseDamaged;
                case "CableUnplugged": return m.CableUnplugged;
                case "PeripheralUnplugged": return m.PeripheralUnplugged;
                case "ScreenMarked": return m.ScreenMarked;
            }
            return false;
        }

        // ==================== 组长端 ====================

        public bool LeaderSubmitted(int operatorSid, string date, string session)
        {
            return dal.LeaderSubmitted(operatorSid, date, session);
        }

        public DataTable GetClassStudents(int grade, int klass)
        {
            return dal.GetClassStudents(grade, klass);
        }

        /// <summary>本班组员（兼容 Sgroup 两种语义）。</summary>
        public DataTable GetGroupMembers(int sid, int grade, int klass, int sgroup)
        {
            return dal.GetGroupMembers(sid, grade, klass, sgroup);
        }

        /// <summary>某机位台账首张照片（组长端「查看」）。</summary>
        public DataTable GetLedgerFirstPhoto(string ip)
        {
            return dal.GetLedgerFirstPhoto(ip);
        }

        /// <summary>组长整组提交：一次落库多行（含无问题的行）。</summary>
        public int SubmitLeader(List<CheckRecord> rows)
        {
            if (rows == null || rows.Count == 0) { return 0; }
            int ok = 0;
            for (int i = 0; i < rows.Count; i++)
            {
                CheckRecord m = rows[i];
                if (m == null || m.Snid <= 0) { continue; }
                m.Crole = 2;
                if (dal.GetByIpRole(m.IpAddress, m.Cdate, m.Csession, 2).Rows.Count > 0) { continue; }
                if (dal.Insert(m) > 0) { ok++; }
            }
            return ok;
        }

        // ==================== 教师端 ====================

        public DataTable GetClassRows(int grade, int klass, string date, string session)
        {
            return dal.GetClassRows(grade, klass, date, session);
        }

        /// <summary>按日期取记录（不分节次）。</summary>
        public DataTable GetByDate(string date, int grade, int klass)
        {
            return dal.GetByDate(date, grade, klass);
        }

        public DataTable GetDates(int topN)
        {
            return dal.GetDates(topN);
        }

        public int Delete(int id)
        {
            return dal.Delete(id);
        }

        public DataTable GetPrevClassRows(int grade, int klass, string date, string session)
        {
            return dal.GetPrevClassRows(grade, klass, date, session);
        }

        public string[] GetPrevBatchInfo(int grade, int klass, string date, string session)
        {
            return dal.GetPrevBatchInfo(grade, klass, date, session);
        }

        /// <summary>
        /// 逐项审核。approvedJson 形如 {"HasRubbish":1,"ScreenMarked":0}，
        /// 只对值为 1 的项计分。返回实际扣分数（0 表示没有认可项）。
        /// </summary>
        public int Audit(int id, string approvedJson, string by)
        {
            DataTable t = dal.GetById(id);
            if (t.Rows.Count == 0) { return 0; }
            DataRow r = t.Rows[0];

            int count = 0;
            StringBuilder json = new StringBuilder("{");
            StringBuilder note = new StringBuilder();
            for (int i = 0; i < KEYS.Length; i++)
            {
                bool ok = HasKey(approvedJson, KEYS[i]);
                if (ok)
                {
                    count++;
                    if (note.Length > 0) { note.Append("、"); }
                    note.Append(LABELS[i]);
                }
                if (json.Length > 1) { json.Append(","); }
                json.Append("\"").Append(KEYS[i]).Append("\":").Append(ok ? "1" : "0");
            }
            json.Append("}");

            int subjectSid = 0;
            try { subjectSid = Convert.ToInt32(r["CsubjectSid"]); }
            catch { subjectSid = 0; }

            int audit = count > 0 ? 2 : 3;
            dal.SaveAudit(id, json.ToString(), by == null ? "" : by, subjectSid, audit);

            if (count > 0 && subjectSid > 0)
            {
                if (dal.ClaimScore(id) > 0)
                {
                    string sess = r["Csession"] == DBNull.Value ? "" : r["Csession"].ToString();
                    ApplyScore(subjectSid, count, "课前检查：" + note.ToString(), sess);
                }
            }
            return count;
        }

        /// <summary>只把状态改通过，不扣分（批量处理完全一致的记录）。</summary>
        public int PassOnly(int id, string by)
        {
            return dal.PassOnly(id, by);
        }

        /// <summary>approvedJson 里是否把某个键标成了 1。</summary>
        private static bool HasKey(string json, string key)
        {
            if (json == null || json.Length == 0) { return false; }
            string a = "\"" + key + "\":1";
            string b = "\"" + key + "\":true";
            return json.IndexOf(a, StringComparison.OrdinalIgnoreCase) >= 0
                || json.IndexOf(b, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        /// <summary>按项扣分：走全站唯一的累加入口 AddAttitudeScoreList。</summary>
        private int ApplyScore(int sid, int count, string note, string session)
        {
            if (sid <= 0 || count <= 0) { return 0; }
            DataTable t = dal.GetStudentInfo(sid);
            if (t.Rows.Count == 0) { return 0; }

            string num = t.Rows[0]["Snum"].ToString();
            string name = t.Rows[0]["Sname"].ToString();
            int grade = Convert.ToInt32(t.Rows[0]["Sgrade"]);
            int klass = Convert.ToInt32(t.Rows[0]["Sclass"]);

            try
            {
                int syear = new LearnSite.BLL.Students().GetYear(grade, klass);
                LearnSite.BLL.Signin sg = new LearnSite.BLL.Signin();
                int qid = sg.EnsureManualSignin(num, name, grade, klass, syear, 1, "课前检查", session);
                if (qid <= 0) { return 0; }
                List<int> ids = new List<int>();
                ids.Add(qid);
                return sg.AddAttitudeScoreList(ids, -count, note, 0, "课前检查");
            }
            catch
            {
                return 0;
            }
        }

        // ==================== 设备台账 ====================

        public DataTable GetLedger(string ip)
        {
            return dal.GetLedger(ip);
        }

        public DataTable GetLedgerPhotos(int lid)
        {
            return dal.GetLedgerPhotos(lid);
        }

        public DataTable GetPhoto(int pid)
        {
            return dal.GetPhoto(pid);
        }

        public int SaveLedger(string ip, string machine, string issue, int status, string by)
        {
            return dal.SaveLedger(ip, machine, issue, status, by);
        }

        public int AddPhoto(int lid, string path, string thumb, int size, string uploader)
        {
            return dal.AddPhoto(lid, path, thumb, size, uploader);
        }

        public int DeletePhoto(int pid)
        {
            return dal.DeletePhoto(pid);
        }

        /// <summary>该机位最近一条组长课后记录（学生端只读展示用）。</summary>
        public DataTable GetLatestLeader(string ip)
        {
            string sql = "select top 1 * from CheckRecords where IpAddress='" + ip.Replace("'", "''") + "' and Crole=2 order by Id desc";
            return LearnSite.DBUtility.DbHelperSQL.Query(sql).Tables[0];
        }
    }
}
