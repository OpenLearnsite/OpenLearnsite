using System;
using System.Collections.Generic;
using System.Web;

namespace LearnSite.Common
{
    /// <summary>
    /// 教师端「全局类」开关（课前检查 / 游戏 / 小组讨论 / AI助手 / 学生面板 / 打字宝典 / 学习汇总 / 荣誉榜 / 组长检查）。
    /// <para>取值：只读本班 Room 列；取不到（无房间记录 / 列为空 / 未执行迁移）一律按"关闭"处理，
    /// 不再回落 website.xml，保证 20 个开关的默认状态都是关闭。</para>
    /// <para>写出：教师在 teacher/start.aspx 切换任一个开关，都会同步写入他所有任教班级的 Room 行（按 Rhid），
    /// 因此同一教师任意班级切换、他任教的所有班级一起生效。</para>
    /// </summary>
    public static class RoomSwitch
    {
        public const string ColPreClassCheck = "Rpreclasscheck";
        public const string ColGames = "Rgames";
        public const string ColGroupChat = "Rgroupchat";
        public const string ColAIChat = "Raichat";
        public const string ColStudentPanel = "Rstudentpanel";
        public const string ColTyping = "Rtyping";
        public const string ColSummary = "Rsummary";
        public const string ColHonors = "Rhonors";
        public const string ColLeaderCheck = "Rleadercheck";

        private const string CacheKeyPrefix = "LearnSite.RoomSwitch.";

        /// <summary>课前检查（默认关闭；关闭时不拦任何学生页）</summary>
        public static bool PreClassCheck(int grade, int klass)
        {
            return Get(ColPreClassCheck, grade, klass);
        }

        /// <summary>游戏中心（默认关闭）</summary>
        public static bool Games(int grade, int klass)
        {
            return Get(ColGames, grade, klass);
        }

        /// <summary>小组讨论（右下角在线聊天浮窗，默认关闭）</summary>
        public static bool GroupChat(int grade, int klass)
        {
            return Get(ColGroupChat, grade, klass);
        }

        /// <summary>学生端 AI 助手（默认关闭）</summary>
        public static bool AIChat(int grade, int klass)
        {
            return Get(ColAIChat, grade, klass);
        }

        /// <summary>学生操作面板（默认关闭）</summary>
        public static bool StudentPanel(int grade, int klass)
        {
            return Get(ColStudentPanel, grade, klass);
        }

        /// <summary>打字宝典（默认关闭）</summary>
        public static bool Typing(int grade, int klass)
        {
            return Get(ColTyping, grade, klass);
        }

        /// <summary>学习汇总（默认关闭）</summary>
        public static bool Summary(int grade, int klass)
        {
            return Get(ColSummary, grade, klass);
        }

        /// <summary>荣誉榜（默认关闭）</summary>
        public static bool Honors(int grade, int klass)
        {
            return Get(ColHonors, grade, klass);
        }

        /// <summary>组长检查（默认关闭；开启后学生导航显示组长检查入口，仅组长可填写）</summary>
        public static bool LeaderCheck(int grade, int klass)
        {
            return Get(ColLeaderCheck, grade, klass);
        }

        /// <summary>读本班 8 个开关（同一次请求同一班级只查一次数据库）</summary>
        private static Dictionary<string, bool?> Load(int grade, int klass)
        {
            Dictionary<string, bool?> map = null;
            string cacheKey = CacheKeyPrefix + grade + "_" + klass;
            HttpContext ctx = HttpContext.Current;
            if (ctx != null)
            {
                map = ctx.Items[cacheKey] as Dictionary<string, bool?>;
                if (map != null)
                {
                    return map;
                }
            }
            map = new Dictionary<string, bool?>();
            if (grade > 0 && klass > 0)
            {
                try
                {
                    Dictionary<string, bool?> db = new LearnSite.BLL.Room().GetGlobalSwitches(grade, klass);
                    if (db != null)
                    {
                        map = db;
                    }
                }
                catch
                {
                    // 读库失败按"未设置"处理，即关闭
                }
            }
            if (ctx != null)
            {
                ctx.Items[cacheKey] = map;
            }
            return map;
        }

        private static bool Get(string column, int grade, int klass)
        {
            bool? value;
            if (Load(grade, klass).TryGetValue(column, out value) && value.HasValue)
            {
                return value.Value;
            }
            return false;
        }
    }
}
