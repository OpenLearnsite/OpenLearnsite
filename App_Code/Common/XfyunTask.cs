using System;
using System.Data;
using System.Data.SqlClient;

namespace LearnSite.Common
{
    /// <summary>
    /// 硬件模拟（Ltype=43）的「讯飞 AI 技能」凭据，按教师账号存（迁移 1.9.4.29 加的 Teacher.Txfyun）。
    ///
    /// 为什么单独写一个类、不走 Model.Teacher / Dal.Teacher：
    ///   Dal 的 GetModel 是固定列名的 SELECT，新列写进去而迁移没跑就会整条 Teacher 读取失败。
    ///   这里全部走「单列按需读 + try/catch」，列不存在时安全降级（Ready()=false、Get()=""），
    ///   页面照常能用，只是 AI 能力退回模拟。
    ///
    /// 存储格式（JSON 文本，由教师端 teacher/xfyun.aspx 写入）：
    ///   {"appId":"…","speech":{"apiKey":"…","apiSecret":"…"},
    ///    "text":{"apiKey":"…","apiSecret":"…"},
    ///    "image":{"apiKey":"…","apiSecret":"…"}}
    /// </summary>
    public class XfyunTask
    {
        private static readonly object _lock = new object();
        private static int _ok = 0;   // 0=还没查过 1=列在 2=缺列

        /// <summary>Teacher.Txfyun 列是否已就位（缺列时教师端提示跑迁移，别让老师填了白填）</summary>
        public static bool Ready()
        {
            lock (_lock)
            {
                if (_ok == 0)
                {
                    try { _ok = LearnSite.DBUtility.DbHelperSQL.ColumnExists("Teacher", "Txfyun") ? 1 : 2; }
                    catch { _ok = 2; }
                }
                return _ok == 1;
            }
        }

        /// <summary>手工让缓存失效（迁移跑完后不必回收应用池也能立刻用）</summary>
        public static void ResetCache()
        {
            lock (_lock) { _ok = 0; }
        }

        /// <summary>读某位教师的凭据 JSON；列不存在 / NULL / 空串都返回 ""</summary>
        public static string Get(int hid)
        {
            if (hid <= 0) { return ""; }
            try
            {
                object o = LearnSite.DBUtility.DbHelperSQL.GetSingle(
                    "select Txfyun from Teacher where Hid=@hid",
                    new SqlParameter("@hid", hid));
                if (o == null || o == DBNull.Value) { return ""; }
                return o.ToString().Trim();
            }
            catch { return ""; }
        }

        /// <summary>保存凭据 JSON（空串按清空处理）</summary>
        public static bool Save(int hid, string json)
        {
            if (hid <= 0) { return false; }
            try
            {
                SqlParameter pVal = new SqlParameter("@Txfyun", SqlDbType.NVarChar, -1);
                pVal.Value = string.IsNullOrEmpty(json) ? (object)DBNull.Value : json;
                SqlParameter pHid = new SqlParameter("@hid", SqlDbType.Int);
                pHid.Value = hid;

                LearnSite.DBUtility.DbHelperSQL.ExecuteSql(
                    "update Teacher set Txfyun=@Txfyun where Hid=@hid", pVal, pHid);
                ResetCache();
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>清空某位教师的凭据</summary>
        public static bool Clear(int hid)
        {
            return Save(hid, null);
        }
    }
}
