using System;

namespace LearnSite.Common
{
    /// <summary>
    /// 课前检查门禁：开关开启、学生已登录、本节课还没提交 → 任何学生页都先跳到 sub.aspx。
    /// 提交后（或开关关闭）放行。
    /// </summary>
    public static class CheckGate
    {
        /// <summary>
        /// 本班是否开启课前检查：取该班 Room 值，未设置时回落 website.xml（RoomSwitch 内部处理）
        /// </summary>
        public static bool Enabled(int grade, int klass)
        {
            try
            {
                return RoomSwitch.PreClassCheck(grade, klass);
            }
            catch { return false; }
        }

        public static bool NeedSubmit(int sid, int grade, int klass)
        {
            if (sid <= 0) { return false; }
            try
            {
                LearnSite.BLL.Check bll = new LearnSite.BLL.Check();
                string d = CheckSession.Today();
                string s = CheckSession.ForClass(grade, klass);
                return bll.GetStudentRecord(sid, d, s).Rows.Count == 0;
            }
            catch { return false; }
        }

        /// <summary>当前请求是否应该被拦到 sub.aspx（当前页本身是 sub 时返回 false）。</summary>
        public static bool ShouldRedirect(string currentPath)
        {
            string p = (currentPath == null ? "" : currentPath).ToLower();
            return !p.EndsWith("/sub.aspx");
        }
    }
}
