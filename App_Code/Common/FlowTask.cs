using System;
using System.Data;
using System.Data.SqlClient;

namespace LearnSite.Common
{
    /// <summary>
    /// 流程图学案的两个扩展字段读写（迁移 1.9.4.26 加的 Mission.Mcode / Mission.Mflowgen）。
    ///
    /// 为什么单独写一个类、不走 Model.Mission / Dal.Mission：
    ///   Dal 的 GetModel 是一条固定列名的 SELECT，一旦把新列加进去，
    ///   补丁上了但迁移没跑（或没跑完）时**整个 Mission 读取都会失败**，
    ///   连带学案页全崩。这里全部走「单列按需读 + try/catch」，
    ///   列不存在时返回 null / 空串，业务退回默认值，绝不会把页面带崩。
    ///
    /// Mflowgen 语义：NULL = 跟随全局（website.xml 的 EnableFlowGen）；
    ///               0 = 流程图⇄代码都关；1 = 只允许「流程图 → 代码」；2 = 双向。
    /// Mcode    语义：教师写的代码实例，教师关掉「代码生成流程图」时给学生打底/参考。
    /// Mstyle   语义（迁移 1.9.4.27）：NULL / 0 = 标准画板（flowchart/index.html），1 = 卡通式画板（flowchart/cartoon.html）。
    /// </summary>
    public class FlowTask
    {
        private static readonly object _lock = new object();
        private static int _cols = 0;   // 0=还没查过 1=两列都在 2=缺列

        /// <summary>两列是否都已就位（缺列时教师端会给出提示，别让老师填了白填）</summary>
        public static bool ColumnsReady()
        {
            lock (_lock)
            {
                if (_cols == 0)
                {
                    try
                    {
                        bool a = LearnSite.DBUtility.DbHelperSQL.ColumnExists("Mission", "Mcode");
                        bool b = LearnSite.DBUtility.DbHelperSQL.ColumnExists("Mission", "Mflowgen");
                        _cols = (a && b) ? 1 : 2;
                    }
                    catch
                    {
                        _cols = 2;
                    }
                }
                return _cols == 1;
            }
        }

        /// <summary>手工让缓存失效（迁移跑完后不必回收应用池也能立刻用）</summary>
        public static void ResetCache()
        {
            lock (_lock) { _cols = 0; }
        }

        /// <summary>读学案级互转模式；NULL / 列不存在 都返回 null（= 跟随全局）</summary>
        public static int? GetFlowGen(int mid)
        {
            if (mid <= 0) { return null; }
            try
            {
                object o = LearnSite.DBUtility.DbHelperSQL.GetSingle(
                    "select Mflowgen from Mission where Mid=@mid",
                    new SqlParameter("@mid", mid));
                if (o == null || o == DBNull.Value) { return null; }
                return Convert.ToInt32(o);
            }
            catch { return null; }
        }

        /// <summary>读代码实例（列不存在 / 空 都返回 ""）</summary>
        public static string GetCode(int mid)
        {
            if (mid <= 0) { return ""; }
            try
            {
                object o = LearnSite.DBUtility.DbHelperSQL.GetSingle(
                    "select Mcode from Mission where Mid=@mid",
                    new SqlParameter("@mid", mid));
                if (o == null || o == DBNull.Value) { return ""; }
                return o.ToString();
            }
            catch { return ""; }
        }

        /// <summary>
        /// 保存。flowgen 传 null 表示「跟随全局」（写 NULL，不是 0）。
        /// 返回 false = 列不存在或数据库报错（教师端据此提示「需要先跑迁移」）。
        /// </summary>
        public static bool Save(int mid, string code, int? flowgen)
        {
            if (mid <= 0) { return false; }
            try
            {
                SqlParameter pCode = new SqlParameter("@Mcode", SqlDbType.NText);
                pCode.Value = string.IsNullOrEmpty(code) ? (object)DBNull.Value : code;

                SqlParameter pFlow = new SqlParameter("@Mflowgen", SqlDbType.Int);
                if (flowgen.HasValue) { pFlow.Value = flowgen.Value; }
                else { pFlow.Value = DBNull.Value; }

                SqlParameter pMid = new SqlParameter("@mid", SqlDbType.Int);
                pMid.Value = mid;

                LearnSite.DBUtility.DbHelperSQL.ExecuteSql(
                    "update Mission set Mcode=@Mcode, Mflowgen=@Mflowgen where Mid=@mid",
                    pCode, pFlow, pMid);
                ResetCache();
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>只改互转模式（不动代码）</summary>
        public static bool SaveFlowGen(int mid, int? flowgen)
        {
            if (mid <= 0) { return false; }
            try
            {
                SqlParameter pFlow = new SqlParameter("@Mflowgen", SqlDbType.Int);
                if (flowgen.HasValue) { pFlow.Value = flowgen.Value; }
                else { pFlow.Value = DBNull.Value; }

                SqlParameter pMid = new SqlParameter("@mid", SqlDbType.Int);
                pMid.Value = mid;

                LearnSite.DBUtility.DbHelperSQL.ExecuteSql(
                    "update Mission set Mflowgen=@Mflowgen where Mid=@mid",
                    pFlow, pMid);
                ResetCache();
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>模式 → 中文（页面提示用）</summary>
        public static string ModeName(int mode)
        {
            if (mode == 0) { return "流程图 ⇄ 代码 都关闭"; }
            if (mode == 1) { return "只能用「流程图 → 代码」"; }
            return "流程图 ⇄ 代码 双向";
        }

        /// <summary>
        /// 读学案级「画板样式」：0=标准画板（flowchart/index.html），1=卡通式画板（flowchart/cartoon.html）。
        /// 列不存在 / NULL 都按 0。
        /// </summary>
        public static int GetStyle(int mid)
        {
            if (mid <= 0) { return 0; }
            try
            {
                object o = LearnSite.DBUtility.DbHelperSQL.GetSingle(
                    "select Mstyle from Mission where Mid=@mid",
                    new SqlParameter("@mid", mid));
                if (o == null || o == DBNull.Value) { return 0; }
                return Convert.ToInt32(o) == 1 ? 1 : 0;
            }
            catch { return 0; }
        }

        /// <summary>Mission.Mstyle 是否已就位（缺列时教师端禁用「画板样式」并提示跑迁移）</summary>
        public static bool StyleReady()
        {
            try { return LearnSite.DBUtility.DbHelperSQL.ColumnExists("Mission", "Mstyle"); }
            catch { return false; }
        }

        /// <summary>保存画板样式；返回 false = 列不存在或数据库报错（教师端据此提示先跑迁移）</summary>
        public static bool SaveStyle(int mid, int style)
        {
            if (mid <= 0) { return false; }
            try
            {
                SqlParameter pStyle = new SqlParameter("@Mstyle", SqlDbType.Int);
                pStyle.Value = (style == 1) ? 1 : 0;

                SqlParameter pMid = new SqlParameter("@mid", SqlDbType.Int);
                pMid.Value = mid;

                LearnSite.DBUtility.DbHelperSQL.ExecuteSql(
                    "update Mission set Mstyle=@Mstyle where Mid=@mid",
                    pStyle, pMid);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
