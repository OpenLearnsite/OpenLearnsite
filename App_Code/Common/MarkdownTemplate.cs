using System;
using System.Data;
using System.Data.SqlClient;

namespace LearnSite.Common
{
    /// <summary>
    /// Markdown 写作活动的教师范例（半成品）读写。
    /// 内容存放在 Mission.Mcode（NTEXT，迁移 1.9.4.26 新增），无需新增字段。
    /// </summary>
    public static class MarkdownTemplate
    {
        public const int MaxLength = 500000;

        private static readonly object _lock = new object();
        private static int _colState; // 0=未检测 1=可用 2=缺少列

        /// <summary>Mission.Mcode 列是否可用（缺列时教师端给出迁移提示）</summary>
        public static bool ColumnReady()
        {
            lock (_lock)
            {
                if (_colState == 0)
                {
                    try
                    {
                        _colState = LearnSite.DBUtility.DbHelperSQL.ColumnExists("Mission", "Mcode") ? 1 : 2;
                    }
                    catch
                    {
                        _colState = 2;
                    }
                }
                return _colState == 1;
            }
        }

        public static void ResetCache()
        {
            lock (_lock) { _colState = 0; }
        }

        /// <summary>读取范例（列不存在、空或读取失败都返回空串）</summary>
        public static string GetTemplate(int mid)
        {
            if (mid <= 0) return "";
            try
            {
                object obj = LearnSite.DBUtility.DbHelperSQL.GetSingle(
                    "select Mcode from Mission where Mid=@Mid",
                    new SqlParameter("@Mid", mid));
                if (obj == null || obj == DBNull.Value) return "";
                return obj.ToString();
            }
            catch
            {
                return "";
            }
        }

        /// <summary>保存范例；传入空内容表示清除范例。返回 false 表示列不存在或写入失败</summary>
        public static bool SaveTemplate(int mid, string content)
        {
            if (mid <= 0) return false;
            try
            {
                SqlParameter pCode = new SqlParameter("@Mcode", SqlDbType.NText);
                pCode.Value = string.IsNullOrEmpty(content) ? (object)DBNull.Value : content;

                SqlParameter pMid = new SqlParameter("@Mid", SqlDbType.Int);
                pMid.Value = mid;

                LearnSite.DBUtility.DbHelperSQL.ExecuteSql(
                    "update Mission set Mcode=@Mcode where Mid=@Mid",
                    pCode, pMid);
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
