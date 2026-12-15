using System;
using System.Data;
using LearnSite.Model;

namespace LearnSite.BLL
{
    /// <summary>
    /// 打字宝典「入门」模块（TypeAloud）业务逻辑。
    /// 只负责参数校验与转发，口径集中在 DAL 的 SQL 里，便于和旧模块隔离。
    /// </summary>
    public class TypeAloud
    {
        private readonly LearnSite.DAL.TypeAloud dal = new LearnSite.DAL.TypeAloud();

        public TypeAloud()
        { }

        /// <summary>取某学生全部课程进度</summary>
        public DataTable GetProgress(int psid)
        {
            return dal.GetProgress(psid);
        }

        /// <summary>
        /// 保存一课进度。level 1~50、lesson 1~99（课程可在后台增删，范围放宽），
        /// 超出范围直接拒绝，避免脏数据进榜。
        /// </summary>
        public bool SaveProgress(TypeAloudProgress model)
        {
            if (model == null) return false;
            if (model.Psid <= 0) return false;
            if (model.Plevel < 1 || model.Plevel > 50) return false;
            if (model.Plesson < 1 || model.Plesson > 99) return false;
            if (model.Ptotal < 0) model.Ptotal = 0;
            if (model.Pmastered < 0) model.Pmastered = 0;
            if (model.Pmastered > model.Ptotal) model.Pmastered = model.Ptotal;
            if (model.Prows < 0) model.Prows = 0;
            if (model.PbestWpm < 0) model.PbestWpm = 0;
            if (model.PbestAcc < 0) model.PbestAcc = 0;
            if (model.PbestAcc > 100) model.PbestAcc = 100;
            if (model.Pupdated == DateTime.MinValue) model.Pupdated = DateTime.Now;
            return dal.UpsertProgress(model) > 0;
        }

        /// <summary>记一条练习流水</summary>
        public bool AddSession(TypeAloudSession model)
        {
            if (model == null) return false;
            if (model.Ssid <= 0) return false;
            if (model.Swpm < 0) model.Swpm = 0;
            if (model.Sacc < 0) model.Sacc = 0;
            if (model.Sacc > 100) model.Sacc = 100;
            if (model.Srows < 0) model.Srows = 0;
            if (model.Sseconds < 0) model.Sseconds = 0;
            if (model.Sdate == DateTime.MinValue) model.Sdate = DateTime.Now;
            if (model.Smeta != null && model.Smeta.Length > 4000) model.Smeta = model.Smeta.Substring(0, 4000);
            return dal.AddSession(model) > 0;
        }

        /// <summary>清空本人进度与流水</summary>
        public bool Reset(int psid)
        {
            if (psid <= 0) return false;
            return dal.Reset(psid) > 0;
        }

        /// <summary>排行榜：scope=class|grade|school，metric=progress|speed|acc</summary>
        public DataTable GetBoard(string scope, int grade, int klass, string metric, int topN)
        {
            if (scope != "class" && scope != "grade") scope = "school";
            return dal.GetBoard(scope, grade, klass, metric, topN);
        }

        /// <summary>教师端班级总览</summary>
        public DataTable GetOverview(int grade, int klass)
        {
            if (grade <= 0 || klass <= 0) return new DataTable();
            return dal.GetOverview(grade, klass);
        }

        // ==================== 课程覆盖配置 ====================

        /// <summary>全部课程配置（只含与内置 240 课不同的部分）</summary>
        public DataTable GetLessonConfigs()
        {
            return dal.GetLessonConfigs();
        }

        /// <summary>启用课程总数 = 240 - 停用 + 自定义新增，进度分母用</summary>
        public int GetActiveLessonCount()
        {
            return dal.GetActiveLessonCount(240);
        }

        /// <summary>
        /// 保存一条课程配置。custom=1 表示后台新增，必须带词表；
        /// 内置课改标题/词表时 custom=0，清空字段表示「恢复内置值」。
        /// </summary>
        public bool SaveLessonConfig(int level, int lesson, string title, string words, int status, bool custom)
        {
            if (level < 1 || level > 50) return false;
            if (lesson < 1 || lesson > 99) return false;
            if (status != 0) status = 1;

            title = (title == null) ? null : title.Trim();
            words = (words == null) ? null : words.Trim();

            if (title != null)
            {
                if (title.Length > 50) title = title.Substring(0, 50);
                if (title.Length == 0) title = null;
            }
            if (words != null)
            {
                // TypeAloudLesson.Lwords 是 nvarchar(2000)：以前这里截到 1000，
                // 导致教材课（词表 1700~1800 字）只要保存一次就被砍半。
                if (words.Length > 2000) words = words.Substring(0, 2000);
                if (words.Length == 0) words = null;
            }

            // 新增课没有内置词表可依，必须自己给
            if (custom && string.IsNullOrEmpty(words)) return false;

            return dal.UpsertLessonConfig(level, lesson, title, words, status, custom) > 0;
        }

        /// <summary>删除一条配置（只允许删自定义课）</summary>
        public bool DeleteLessonConfig(int level, int lesson)
        {
            if (level < 1 || level > 50) return false;
            if (lesson < 1 || lesson > 99) return false;
            return dal.DeleteLessonConfig(level, lesson) > 0;
        }

        // ==================== 学生键位统计 ====================

        /// <summary>某学生的键位统计 JSON（没有则返回空串）</summary>
        public string GetKeyStatJson(int sid)
        {
            if (sid <= 0) return "";
            DataTable dt = dal.GetKeyStat(sid);
            if (dt == null || dt.Rows.Count == 0) return "";
            object v = dt.Rows[0]["Kjson"];
            return (v == null || v == DBNull.Value) ? "" : v.ToString();
        }

        /// <summary>保存某学生的键位统计（JSON 上限 40000 字符）</summary>
        public bool SaveKeyStat(int sid, string json, int total)
        {
            if (sid <= 0) return false;
            if (json == null) json = "";
            if (json.Length > 40000) json = json.Substring(0, 40000);
            if (total < 0) total = 0;
            return dal.SaveKeyStat(sid, json, total) > 0;
        }

        /// <summary>整班键位统计（展开全部用）</summary>
        public DataTable GetKeyStatsByClass(int grade, int klass)
        {
            if (grade <= 0 || klass <= 0) return new DataTable();
            return dal.GetKeyStatsByClass(grade, klass);
        }

        // ==================== 今日统计 / 练习流水 ====================

        /// <summary>某学生某天的今日统计 JSON（date=yyyy-MM-dd，没有则空串）</summary>
        public string GetDayStatJson(int sid, string date)
        {
            if (sid <= 0) return "";
            if (date == null) return "";
            if (date.Length != 10) return "";
            DataTable dt = dal.GetDayStat(sid, date);
            if (dt == null || dt.Rows.Count == 0) return "";
            object v = dt.Rows[0]["Kjson"];
            return (v == null || v == DBNull.Value) ? "" : v.ToString();
        }

        /// <summary>保存某学生某天的今日统计（JSON 上限 40000 字符）</summary>
        public bool SaveDayStat(int sid, string date, string json, int total)
        {
            if (sid <= 0) return false;
            if (date == null) return false;
            if (date.Length != 10) return false;
            if (json == null) json = "";
            if (json.Length > 40000) json = json.Substring(0, 40000);
            if (total < 0) total = 0;
            return dal.SaveDayStat(sid, date, json, total) > 0;
        }

        /// <summary>最近 N 条练习流水（进步分析 / 教师端趋势）</summary>
        public DataTable GetRecentSessions(int sid, int limit)
        {
            if (sid <= 0) return new DataTable();
            return dal.GetRecentSessions(sid, limit);
        }

        // ==================== 自定义级别定义 ====================

        /// <summary>全部自定义级别（内置 1~10 不在此表）</summary>
        public DataTable GetLevelConfigs()
        {
            return dal.GetLevelConfigs();
        }

        /// <summary>新增一个级别：level 传 0 表示自动取下一个号（内置 10 之后）</summary>
        public bool AddLevel(int level, string title, out int realLevel)
        {
            realLevel = 0;
            if (title == null) return false;
            title = title.Trim();
            if (title.Length == 0) return false;
            if (title.Length > 50) title = title.Substring(0, 50);

            if (level <= 0) level = dal.GetMaxLevel(10) + 1;
            if (level < 1 || level > 50) return false;
            if (level <= 10) return false;   // 内置 1~10 级不允许重复定义

            realLevel = level;
            return dal.UpsertLevelConfig(level, title, true) > 0;
        }

        /// <summary>删除自定义级别（连同该级全部课程配置）；内置级拒绝</summary>
        public bool DeleteLevel(int level)
        {
            if (level <= 10) return false;
            return dal.DeleteLevelConfig(level) > 0;
        }

        // ==================== 全局词库字典 ====================

        /// <summary>
        /// 按词条键批量取词库（去重、每键 ≤200 字符、总数 ≤100）。
        /// 返回表列：Wword / Wphonetic / Wtrans
        /// </summary>
        public DataTable GetWordMap(System.Collections.Generic.List<string> keys)
        {
            if (keys == null || keys.Count == 0) return new DataTable();
            System.Collections.Generic.List<string> clean = new System.Collections.Generic.List<string>();
            System.Collections.Generic.Dictionary<string, object> seen = new System.Collections.Generic.Dictionary<string, object>();
            foreach (string k in keys)
            {
                string key = (k == null) ? "" : k.Trim();
                if (key.Length == 0 || key.Length > 200) continue;
                if (seen.ContainsKey(key)) continue;
                seen[key] = null;
                clean.Add(key);
                if (clean.Count >= 100) break;
            }
            if (clean.Count == 0) return new DataTable();
            return dal.GetWordsByKeys(clean);
        }

        /// <summary>词库分页搜索</summary>
        public DataTable SearchWords(string like, int pageIndex, int pageSize)
        {
            if (pageIndex < 1) pageIndex = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 20;
            like = (like == null) ? "" : like.Trim();
            if (like.Length > 100) like = like.Substring(0, 100);
            return dal.SearchWords(like, pageIndex, pageSize);
        }

        public int CountWords(string like)
        {
            like = (like == null) ? "" : like.Trim();
            if (like.Length > 100) like = like.Substring(0, 100);
            return dal.CountWords(like);
        }

        /// <summary>
        /// 保存词条：word 必填 ≤200；phonetic ≤120；trans ≤2000（纯文本，如「v. 问；请求」）。
        /// 两者都空 = 清空该词条的音标/翻译（保留词条本身）。
        /// </summary>
        public bool SaveWord(string word, string phonetic, string trans)
        {
            if (word == null) return false;
            word = word.Trim();
            if (word.Length == 0 || word.Length > 200) return false;
            phonetic = (phonetic == null) ? null : phonetic.Trim();
            trans = (trans == null) ? null : trans.Trim();
            if (phonetic != null && phonetic.Length > 120) phonetic = phonetic.Substring(0, 120);
            if (trans != null && trans.Length > 2000) trans = trans.Substring(0, 2000);
            return dal.UpsertWord(word, phonetic, trans) > 0;
        }

        /// <summary>删除词条</summary>
        public bool DeleteWord(string word)
        {
            if (word == null) return false;
            word = word.Trim();
            if (word.Length == 0 || word.Length > 200) return false;
            return dal.DeleteWord(word) > 0;
        }
    }
}
