using System;

namespace LearnSite.Common
{
    /// <summary>
    /// 课前检查门禁：开关开启、学生已登录、本节课还没提交 → 任何学生页都先跳到 sub.aspx。
    /// 提交后（或开关关闭）放行。
    /// </summary>
    public static class CheckGate
    {
        public static bool Enabled()
        {
            try
            {
                string v = XmlHelp.GetTypeName("EnablePreClassCheck");
                if (string.IsNullOrEmpty(v)) { return false; }
                bool b;
                return bool.TryParse(v, out b) && b;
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
