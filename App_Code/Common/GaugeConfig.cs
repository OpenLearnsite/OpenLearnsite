using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using System.Xml;
using LearnSite.DBUtility;

namespace LearnSite.Common
{
    /// <summary>
    /// 课堂评价 · 计分设置（全局）。
    ///
    /// 存储位置（v1.9.4.22 起）：
    ///   主存储为数据库表 GaugeConfig（Gkey/Gvalue 键值，全校统一）。
    ///   website.xml 仅作兼容兜底：迁移未执行、表不存在时仍按旧的
    ///   /LearnSite/website/add 节点读写，行为与升级前一致。
    ///   首次读到空表时，自动把 XML 里已调好的 Gauge* 值导入，
    ///   避免升级后用户参数被默认值覆盖。
    ///
    /// 为什么自己实现读写而不用 XmlHelp.SetTypeName：
    ///   XmlHelp.SetValue 只改「已存在」的节点，没有 CreateElement
    ///   （见 XmlHelp.cs:578），漏写 key 就会静默失败 —— 这正是
    ///   ScoreOptions / UnSignScore 曾一直存不下来的原因。
    ///   所以本类自己实现读写：能新建节点、能区分「缺 key」与「值为 0」、
    ///   并且一次取全部（XmlHelp 每读一个 key 就重新解析一遍文件）。
    ///
    /// 兜底策略：任何读取失败（表缺失、XML 缺失或损坏）都退回内置默认值，
    ///   保证计分页不会因为存储问题白屏。
    ///
    /// 注：ScoreOptions（快捷评语）已拆分到结构表 GaugeScoreOption；
    ///     UnSignScore 不属于课堂评价，仍留在 website.xml。
    /// </summary>
    public static class GaugeConfig
    {
        // ── key 名集中在此，避免各页面写错字符串 ──
        private const string K_Self = "GaugeSelfShare";
        private const string K_Peer = "GaugePeerShare";
        private const string K_Work = "GaugeWorkShare";
        private const string K_Survey = "GaugeSurveyShare";
        private const string K_Mode = "GaugeMode";
        private const string K_WorkBase = "GaugeWorkBase";
        private const string K_WorkPending = "GaugeWorkPendingScore";
        private const string K_GroupBase = "GaugeGroupBase";
        private const string K_BonusForm = "GaugeBonusForm";
        private const string K_BonusDiscuss = "GaugeBonusDiscuss";
        private const string K_BonusAttitude = "GaugeBonusAttitude";
        private const string K_Cap = "GaugeBonusCap";
        private const string K_Missing = "GaugeMissingRule";
        // v18（学期汇总中心）：① 超限截断开关 ② 等第阈值可配
        private const string K_Truncate = "GaugeBonusTruncate";
        private const string K_GradeExcellent = "GaugeGradeExcellent";
        private const string K_GradeGood = "GaugeGradeGood";
        private const string K_GradePass = "GaugeGradePass";
        // v22（素养维度与成长档案）：轴清单 + 两套默认条目
        private const string K_RadarAxes = "GaugeRadarAxes";
        private const string K_DefSelf = "GaugeDefSelfItems";
        private const string K_DefPeer = "GaugeDefPeerItems";

        // ── v22 默认值 ──
        // 轴清单默认给「与内置默认条目一一对应的六个」：内置那 6 条自评文本本来就是
        // 浙江综合评价五维（学习态度/参与程度/知识掌握/技能熟练/认知发展）+ 信息社会责任。
        // 想换成「四大核心素养」，在设置页改勾选、并把条目文本改成对应措辞即可。
        private const string D_Axes =
            "学习态度,小组参与程度,知识掌握,技能熟练,认知发展,信息社会责任";

        /// <summary>默认自评条目（一行一条，带【维度】前缀）</summary>
        private const string D_DefSelf =
            "【学习态度】我提前准备好这节课要用的东西，上课能马上进入状态\n"
            + "【小组参与程度】我参与了小组活动，该我做的事都做了\n"
            + "【知识掌握】这节课的知识点我基本都听懂了，能说出关键结论\n"
            + "【技能熟练】课上要练的操作我都会做，可以自己独立完成任务\n"
            + "【认知发展】我能把今天学的方法用到没见过的新问题上去\n"
            + "【信息社会责任】我遵守机房规则；用别人的图片或文字时说明来源；没有公开同学的个人信息";

        /// <summary>默认组内互评条目</summary>
        private const string D_DefPeer =
            "【小组参与程度】主动承担小组任务，不是只看着别人做\n"
            + "【认知发展】提出了有用的想法或建议，推着任务往前走\n"
            + "【信息社会责任】认真听完别人发言，没有打断，也没有嘲笑";

        /// <summary>默认值表：既用于读取兜底，也用于首次访问时补齐 website.xml 缺失的 key。</summary>
        private static readonly KeyValuePair<string, string>[] Defaults = new KeyValuePair<string, string>[]
        {
            new KeyValuePair<string, string>(K_Self, "3"),
            new KeyValuePair<string, string>(K_Peer, "1"),
            new KeyValuePair<string, string>(K_Work, "3"),
            new KeyValuePair<string, string>(K_Survey, "3"),
            new KeyValuePair<string, string>(K_Mode, "C"),
            new KeyValuePair<string, string>(K_WorkBase, "10"),
            // 「交了作业但老师还没批」的默认分（与 WorkBase 同一把尺：7 分 → 70%）。
            // 不给默认分的话这类学生会因为「作品无数据」被归一化掉份额，反而比交了作业的人分高 —— v15 修的正是这个。
            new KeyValuePair<string, string>(K_WorkPending, "7"),
            new KeyValuePair<string, string>(K_GroupBase, "20"),
            new KeyValuePair<string, string>(K_BonusForm, "1"),
            new KeyValuePair<string, string>(K_BonusDiscuss, "1"),
            new KeyValuePair<string, string>(K_BonusAttitude, "1"),
            new KeyValuePair<string, string>(K_Cap, "100"),
            new KeyValuePair<string, string>(K_Missing, "shift"),
            new KeyValuePair<string, string>(K_Truncate, "1"),
            new KeyValuePair<string, string>(K_GradeExcellent, "90"),
            new KeyValuePair<string, string>(K_GradeGood, "75"),
            new KeyValuePair<string, string>(K_GradePass, "60"),
            // v22：素养维度轴 + 两套默认条目（设置页可改）
            new KeyValuePair<string, string>(K_RadarAxes, D_Axes),
            new KeyValuePair<string, string>(K_DefSelf, D_DefSelf),
            new KeyValuePair<string, string>(K_DefPeer, D_DefPeer),
            // 存量 repair：这两个 key 原文件的 key 列表里没有，导致自定义加减分项永远存不下来
            new KeyValuePair<string, string>("ScoreOptions", ""),
            new KeyValuePair<string, string>("UnSignScore", "30")
        };

        private static readonly object _lock = new object();
        private static readonly TimeSpan CacheSpan = TimeSpan.FromSeconds(30);
        private static Dictionary<string, string> _map;
        private static DateTime _mapTime = DateTime.MinValue;
        private static bool _ensured = false;

        // ══════════════ 读取 ══════════════

        /// <summary>自评权重（默认 3）</summary>
        public static int SelfShare { get { return GetInt(K_Self, 3); } }
        /// <summary>组内互评权重（默认 1）</summary>
        public static int PeerShare { get { return GetInt(K_Peer, 1); } }
        /// <summary>作品（师评）权重（默认 3）</summary>
        public static int WorkShare { get { return GetInt(K_Work, 3); } }
        /// <summary>测评权重（默认 3）</summary>
        public static int SurveyShare { get { return GetInt(K_Survey, 3); } }

        /// <summary>环节与整课同时存在时的合成方式：A=等权 / B=整课×2 / C=整课优先 / D=自定义</summary>
        public static string Mode
        {
            get
            {
                string v = Get(K_Mode, "C").Trim().ToUpper();
                if (v.Length != 1 || "ABCD".IndexOf(v) < 0) v = "C";
                return v;
            }
        }

        /// <summary>作品折算基准分：A=10 记为 100%，高于基准的差额进附加分（默认 10）</summary>
        public static int WorkBase { get { return GetInt(K_WorkBase, 10); } }
        /// <summary>
        /// 「已提交作业但老师还没批」时该作品的默认分（默认 7，与 <see cref="WorkBase"/> 同一把尺 → 70%）。
        /// 只在「本学案确实有作业」时有意义 —— 此时作品主体的权重人人一致，不能因为某人没评就变 0。
        /// </summary>
        public static int WorkPendingScore { get { return GetInt(K_WorkPending, 7); } }
        /// <summary>小组作品折算基准分（默认 20）</summary>
        public static int GroupBase { get { return GetInt(K_GroupBase, 20); } }
        /// <summary>
        /// 合计分上限（默认 100）。
        ///
        /// ⚠️ 关闭「超限截断」时这里返回 <see cref="Int32.MaxValue"/>（哨兵值）。
        ///   原因：封顶代码在 gaugesum / gaugeterm / GaugeScore 三处都写成
        ///   <c>if (v &gt; cap) v = cap;</c> —— 给一个到不了的上限，这三处**自动全部失效**，
        ///   不必逐个去改，三页口径天然一致。
        ///   面板要显示「用户填的数字」请用 <see cref="BonusCapRaw"/>。
        /// </summary>
        public static int BonusCap
        {
            get
            {
                int cap = BonusCapRaw;
                return Truncate ? cap : Int32.MaxValue;
            }
        }

        /// <summary>用户在面板里填的上限原值（不受「超限截断」开关影响）</summary>
        public static int BonusCapRaw
        {
            get
            {
                int cap = GetInt(K_Cap, 100);
                return cap <= 0 ? 100 : cap;
            }
        }

        /// <summary>合计超过上限时是否截断（默认 true，与历史行为一致）</summary>
        public static bool Truncate { get { return GetBool(K_Truncate, true); } }

        /// <summary>等第阈值：优秀 ≥（默认 90）</summary>
        public static int GradeExcellent { get { return GetInt(K_GradeExcellent, 90); } }
        /// <summary>等第阈值：良好 ≥（默认 75）</summary>
        public static int GradeGood { get { return GetInt(K_GradeGood, 75); } }
        /// <summary>等第阈值：合格 ≥（默认 60）</summary>
        public static int GradePass { get { return GetInt(K_GradePass, 60); } }

        /// <summary>表单分是否计入附加分</summary>
        public static bool BonusForm { get { return GetBool(K_BonusForm, true); } }
        /// <summary>讨论分是否计入附加分</summary>
        public static bool BonusDiscuss { get { return GetBool(K_BonusDiscuss, true); } }
        /// <summary>行为习惯分是否计入附加分</summary>
        public static bool BonusAttitude { get { return GetBool(K_BonusAttitude, true); } }

        /// <summary>缺项规则：shift=份额转移（缺作品→测评加倍、缺测验→作品加倍）/ norm=全部归一化</summary>
        public static string MissingRule
        {
            get
            {
                string v = Get(K_Missing, "shift").Trim().ToLower();
                return v == "norm" ? "norm" : "shift";
            }
        }

        /// <summary>雷达图 / 成长档案的素养维度轴（逗号分隔，顺序即轴顺序）</summary>
        public static string RadarAxes { get { return Get(K_RadarAxes, D_Axes); } }
        /// <summary>新建整课评价时预填的自评条目（一行一条，可带【维度】前缀）</summary>
        public static string DefaultSelfItems { get { return Get(K_DefSelf, D_DefSelf); } }
        /// <summary>新建整课评价时预填的组内互评条目</summary>
        public static string DefaultPeerItems { get { return Get(K_DefPeer, D_DefPeer); } }

        /// <summary>
        /// 得分率 / 折算分 → 等第。
        /// 阈值自 v18 起可在「学期汇总中心」的计分设置里改（默认仍 90 / 75 / 60），
        /// 全站统一走这里 —— <c>gaugesum</c> / <c>gaugesum</c> 导出 / <c>GaugeScore</c> / 学生端都由此继承。
        /// </summary>
        public static string GradeOf(double score)
        {
            if (score >= GradeExcellent) return "优秀";
            if (score >= GradeGood) return "良好";
            if (score >= GradePass) return "合格";
            return "待努力";
        }

        // ══════════════ 写入 ══════════════

        /// <summary>
        /// 保存全局计分设置（一次写盘）。任何一项写失败返回 false。
        /// </summary>
        public static bool Save(int selfShare, int peerShare, int workShare, int surveyShare,
            string mode, int workBase, int groupBase,
            bool bonusForm, bool bonusDiscuss, bool bonusAttitude,
            int cap, string missingRule)
        {
            // 兼容旧调用：新项一律沿用当前值（等价于「只改这 12 项」）
            return Save(selfShare, peerShare, workShare, surveyShare, mode,
                workBase, WorkPendingScore, groupBase,
                bonusForm, bonusDiscuss, bonusAttitude, cap, missingRule,
                Truncate, GradeExcellent, GradeGood, GradePass);
        }

        /// <summary>
        /// 保存全局计分设置（一次写盘，v18 起含「逾期默认分 / 超限截断 / 三档等第阈值」）。
        /// 任何一项写失败返回 false。
        /// </summary>
        public static bool Save(int selfShare, int peerShare, int workShare, int surveyShare,
            string mode, int workBase, int workPending, int groupBase,
            bool bonusForm, bool bonusDiscuss, bool bonusAttitude,
            int cap, string missingRule,
            bool truncate, int gradeExcellent, int gradeGood, int gradePass)
        {
            Dictionary<string, string> values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            values[K_Self] = selfShare.ToString();
            values[K_Peer] = peerShare.ToString();
            values[K_Work] = workShare.ToString();
            values[K_Survey] = surveyShare.ToString();
            values[K_Mode] = (mode ?? "C").Trim().ToUpper();
            values[K_WorkBase] = workBase.ToString();
            values[K_WorkPending] = workPending.ToString();
            values[K_GroupBase] = groupBase.ToString();
            values[K_BonusForm] = bonusForm ? "1" : "0";
            values[K_BonusDiscuss] = bonusDiscuss ? "1" : "0";
            values[K_BonusAttitude] = bonusAttitude ? "1" : "0";
            values[K_Cap] = cap.ToString();
            values[K_Missing] = (missingRule == "norm") ? "norm" : "shift";
            values[K_Truncate] = truncate ? "1" : "0";
            values[K_GradeExcellent] = gradeExcellent.ToString();
            values[K_GradeGood] = gradeGood.ToString();
            values[K_GradePass] = gradePass.ToString();
            return WriteAll(values);
        }

        /// <summary>
        /// 保存「素养维度轴 + 两套默认条目」（设置页专用；与计分设置分开，
        /// 避免把 Save 的参数表再撑长）。任意一项写失败返回 false。
        /// </summary>
        public static bool SaveDim(string radarAxes, string defSelfItems, string defPeerItems)
        {
            Dictionary<string, string> values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            values[K_RadarAxes] = radarAxes == null ? D_Axes : radarAxes.Trim();
            values[K_DefSelf] = defSelfItems == null ? string.Empty : defSelfItems;
            values[K_DefPeer] = defPeerItems == null ? string.Empty : defPeerItems;
            return WriteAll(values);
        }

        /// <summary>
        /// 把默认项恢复成内置值（保留 ScoreOptions / UnSignScore 不动）。
        /// 同时把轴清单与默认条目也恢复内置值。
        /// </summary>
        public static bool ResetToDefault()
        {
            Dictionary<string, string> values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (KeyValuePair<string, string> kv in Defaults)
            {
                if (kv.Key == "ScoreOptions" || kv.Key == "UnSignScore") continue;
                values[kv.Key] = kv.Value;
            }
            return WriteAll(values);
        }

        /// <summary>
        /// 首次访问时补齐全套 key（幂等）。
        /// 目的：补丁包覆盖到旧站点时，存储里可能还是旧版（缺 key 或未迁移），
        /// 缺 key 会让「保存设置」失效。这里自动补齐，用户无需手工改表 / xml。
        /// 数据库模式下只补 Gauge* 键；ScoreOptions / UnSignScore 仍在 website.xml。
        /// 每个应用程序生命周期只尝试一次，失败不阻塞页面。
        /// </summary>
        public static void EnsureKeys()
        {
            lock (_lock)
            {
                if (_ensured) return;
                _ensured = true;
                try
                {
                    bool dbMode = DbReady();
                    Dictionary<string, string> values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    bool need = false;
                    Dictionary<string, string> map = Map();
                    foreach (KeyValuePair<string, string> kv in Defaults)
                    {
                        if (dbMode && !IsGaugeKey(kv.Key)) continue;
                        if (!map.ContainsKey(kv.Key))
                        {
                            values[kv.Key] = kv.Value;
                            need = true;
                        }
                    }
                    if (need) WriteAll(values);
                }
                catch
                {
                    // 补齐失败不阻塞：读取侧一律有默认值兜底
                }
            }
        }

        // ══════════════ 内部实现 ══════════════

        private static string Get(string key, string def)
        {
            string v;
            if (Map().TryGetValue(key, out v) && v != null && v.Trim().Length > 0)
            {
                return v.Trim();
            }
            return def;
        }

        private static int GetInt(string key, int def)
        {
            int r;
            return Int32.TryParse(Get(key, def.ToString()), out r) ? r : def;
        }

        private static bool GetBool(string key, bool def)
        {
            string v = Get(key, def ? "1" : "0").Trim().ToLower();
            if (v == "1" || v == "true" || v == "yes") return true;
            if (v == "0" || v == "false" || v == "no") return false;
            return def;
        }

        private static string XmlPath()
        {
            try
            {
                if (HttpContext.Current != null && HttpContext.Current.Server != null)
                {
                    return HttpContext.Current.Server.MapPath("~/website.xml");
                }
            }
            catch
            {
            }
            try
            {
                return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "website.xml");
            }
            catch
            {
                return null;
            }
        }

        /// <summary>读全部 key（带 30 秒内存缓存；数据库优先，表缺失时回落 XML）</summary>
        private static Dictionary<string, string> Map()
        {
            if (_map != null && (DateTime.Now - _mapTime) < CacheSpan) return _map;
            Dictionary<string, string> map = null;
            try
            {
                map = LoadFromDb();
            }
            catch
            {
                map = null;
            }
            if (map == null) map = LoadFromXml();
            _map = map;
            _mapTime = DateTime.Now;
            return map;
        }

        /// <summary>GaugeConfig 表是否可用（未执行 1.9.4.22 迁移时为 false，走 XML 兼容路径）</summary>
        private static bool DbReady()
        {
            try
            {
                return DbHelperSQL.TabExists("GaugeConfig");
            }
            catch
            {
                return false;
            }
        }

        private static bool IsGaugeKey(string key)
        {
            return !string.IsNullOrEmpty(key)
                && key.StartsWith("Gauge", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 从数据库读全部配置。表存在但为空时，把 website.xml 中现有的 Gauge* 值
        /// 导入一次（升级兼容），然后再读。
        /// </summary>
        private static Dictionary<string, string> LoadFromDb()
        {
            if (!DbReady()) return null;
            Dictionary<string, string> map = QueryDb();
            if (map.Count == 0)
            {
                Dictionary<string, string> xml = LoadFromXml();
                Dictionary<string, string> seed = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (KeyValuePair<string, string> kv in xml)
                {
                    if (IsGaugeKey(kv.Key) && !string.IsNullOrEmpty(kv.Value)) seed[kv.Key] = kv.Value;
                }
                if (seed.Count > 0)
                {
                    WriteToDb(seed);
                    map = QueryDb();
                }
            }
            return map;
        }

        private static Dictionary<string, string> QueryDb()
        {
            Dictionary<string, string> map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            DataSet ds = DbHelperSQL.Query("SELECT [Gkey], [Gvalue] FROM [dbo].[GaugeConfig]");
            if (ds != null && ds.Tables.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    string k = row["Gkey"] == null ? "" : row["Gkey"].ToString();
                    if (string.IsNullOrEmpty(k)) continue;
                    map[k] = row["Gvalue"] == null ? "" : row["Gvalue"].ToString();
                }
            }
            return map;
        }

        /// <summary>读 website.xml（兼容路径；ScoreOptions / UnSignScore 仍从这里读）</summary>
        private static Dictionary<string, string> LoadFromXml()
        {
            Dictionary<string, string> map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                string path = XmlPath();
                if (path != null && File.Exists(path))
                {
                    XmlDocument doc = new XmlDocument();
                    doc.Load(path);
                    XmlNodeList nodes = doc.SelectNodes("/LearnSite/website/add");
                    if (nodes != null)
                    {
                        foreach (XmlNode n in nodes)
                        {
                            XmlElement el = n as XmlElement;
                            if (el == null) continue;
                            string k = el.GetAttribute("key");
                            if (string.IsNullOrEmpty(k)) continue;
                            map[k] = el.GetAttribute("value");
                        }
                    }
                }
            }
            catch
            {
            }
            return map;
        }

        /// <summary>
        /// 写入若干 key：数据库可用时走 UPSERT（一次连接逐条更新/插入），
        /// 否则回落 website.xml（老路径，保证未升级站点仍可保存）。
        /// </summary>
        private static bool WriteAll(Dictionary<string, string> values)
        {
            if (values == null || values.Count == 0) return false;
            if (DbReady())
            {
                try
                {
                    Dictionary<string, string> dbValues = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    foreach (KeyValuePair<string, string> kv in values)
                    {
                        if (IsGaugeKey(kv.Key)) dbValues[kv.Key] = kv.Value ?? "";
                    }
                    if (dbValues.Count > 0) WriteToDb(dbValues);
                    _map = null;   // 立即失效缓存
                    return true;
                }
                catch
                {
                    return false;
                }
            }
            return WriteAllXml(values);
        }

        /// <summary>数据库 UPSERT：先 UPDATE，影响行数为 0 再 INSERT。</summary>
        private static void WriteToDb(Dictionary<string, string> values)
        {
            foreach (KeyValuePair<string, string> kv in values)
            {
                int n = DbHelperSQL.ExecuteSql(
                    "UPDATE [dbo].[GaugeConfig] SET [Gvalue]=@v, [Gupdate]=GETDATE() WHERE [Gkey]=@k",
                    new SqlParameter("@v", kv.Value ?? ""),
                    new SqlParameter("@k", kv.Key));
                if (n <= 0)
                {
                    DbHelperSQL.ExecuteSql(
                        "INSERT INTO [dbo].[GaugeConfig] ([Gkey],[Gvalue],[Gupdate]) VALUES (@k,@v,GETDATE())",
                        new SqlParameter("@k", kv.Key),
                        new SqlParameter("@v", kv.Value ?? ""));
                }
            }
        }

        /// <summary>写入 website.xml：存在则改 value，不存在则新建节点。一次写盘。</summary>
        private static bool WriteAllXml(Dictionary<string, string> values)
        {
            try
            {
                string path = XmlPath();
                if (path == null || !File.Exists(path) || values == null || values.Count == 0) return false;
                XmlDocument doc = new XmlDocument();
                doc.Load(path);
                XmlNode website = doc.SelectSingleNode("/LearnSite/website");
                if (website == null) return false;

                foreach (KeyValuePair<string, string> kv in values)
                {
                    XmlElement el = FindElement(doc, kv.Key);
                    if (el == null)
                    {
                        el = doc.CreateElement("add");
                        el.SetAttribute("key", kv.Key);
                        el.SetAttribute("value", kv.Value);
                        website.AppendChild(el);
                    }
                    else
                    {
                        el.SetAttribute("value", kv.Value);
                    }
                }
                doc.Save(path);
                _map = null;   // 立即失效缓存
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static XmlElement FindElement(XmlDocument doc, string key)
        {
            XmlNodeList nodes = doc.SelectNodes("/LearnSite/website/add");
            if (nodes == null) return null;
            foreach (XmlNode n in nodes)
            {
                XmlElement el = n as XmlElement;
                if (el != null && string.Equals(el.GetAttribute("key"), key, StringComparison.OrdinalIgnoreCase))
                {
                    return el;
                }
            }
            return null;
        }
    }
}
