using System;
using System.Data;
using System.Data.SqlClient;

namespace LearnSite.Common
{
    /// <summary>
    /// 硬件模拟学案（Ltype=43）的两个课堂开关（迁移 1.9.4.28 加的 Mission.Mshare / Mission.Mshow）。
    ///
    /// 为什么单独写一个类、不走 Model.Mission / Dal.Mission：
    ///   Dal 的 GetModel 是一条固定列名的 SELECT，新列一旦写进去而迁移没跑，
    ///   整条 Mission 读取都会失败，连带学案页全崩。这里全部走「单列按需读 + try/catch」，
    ///   列不存在时返回 0，业务退回默认值，不会把页面带崩。
    ///
    /// Mshare 语义：1 = 允许学生互看本环节作品；0 / NULL = 不给看。
    /// Mshow  语义：1 = 允许教师把作品投到大屏；0 / NULL = 不开放。
    /// </summary>
    public class MmakeTask
    {
        private static readonly object _lock = new object();
        private static int _cols = 0;   // 0=还没查过 1=两列都在 2=缺列

        /// <summary>两列是否都已就位（缺列时教师端提示跑迁移，别让老师填了白填）</summary>
        public static bool Ready()
        {
            lock (_lock)
            {
                if (_cols == 0)
                {
                    try
                    {
                        bool a = LearnSite.DBUtility.DbHelperSQL.ColumnExists("Mission", "Mshare");
                        bool b = LearnSite.DBUtility.DbHelperSQL.ColumnExists("Mission", "Mshow");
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

        /// <summary>读「允许学生互看作品」；列不存在 / NULL 都返回 0</summary>
        public static int GetShare(int mid)
        {
            return GetFlag(mid, "Mshare");
        }

        /// <summary>读「允许大屏展示」；列不存在 / NULL 都返回 0</summary>
        public static int GetShow(int mid)
        {
            return GetFlag(mid, "Mshow");
        }

        /// <summary>只改「允许学生互看作品」</summary>
        public static bool SaveShare(int mid, bool open)
        {
            return SaveFlag(mid, "Mshare", open);
        }

        /// <summary>只改「允许大屏展示」</summary>
        public static bool SaveShow(int mid, bool open)
        {
            return SaveFlag(mid, "Mshow", open);
        }

        /// <summary>两个开关一起存（教师端一次提交）</summary>
        public static bool Save(int mid, bool share, bool show)
        {
            if (mid <= 0) { return false; }
            try
            {
                SqlParameter pShare = new SqlParameter("@Mshare", SqlDbType.Int);
                pShare.Value = share ? 1 : 0;
                SqlParameter pShow = new SqlParameter("@Mshow", SqlDbType.Int);
                pShow.Value = show ? 1 : 0;
                SqlParameter pMid = new SqlParameter("@mid", SqlDbType.Int);
                pMid.Value = mid;

                LearnSite.DBUtility.DbHelperSQL.ExecuteSql(
                    "update Mission set Mshare=@Mshare, Mshow=@Mshow where Mid=@mid",
                    pShare, pShow, pMid);
                ResetCache();
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static int GetFlag(int mid, string column)
        {
            if (mid <= 0) { return 0; }
            try
            {
                object o = LearnSite.DBUtility.DbHelperSQL.GetSingle(
                    "select " + column + " from Mission where Mid=@mid",
                    new SqlParameter("@mid", mid));
                if (o == null || o == DBNull.Value) { return 0; }
                return Convert.ToInt32(o) == 1 ? 1 : 0;
            }
            catch { return 0; }
        }

        private static bool SaveFlag(int mid, string column, bool open)
        {
            if (mid <= 0) { return false; }
            try
            {
                SqlParameter pVal = new SqlParameter("@" + column, SqlDbType.Int);
                pVal.Value = open ? 1 : 0;
                SqlParameter pMid = new SqlParameter("@mid", SqlDbType.Int);
                pMid.Value = mid;

                LearnSite.DBUtility.DbHelperSQL.ExecuteSql(
                    "update Mission set " + column + "=@" + column + " where Mid=@mid",
                    pVal, pMid);
                ResetCache();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
