using System;
using System.Collections.Generic;
using System.Web;
using System.Xml;
using System.IO;

namespace LearnSite.Common
{
    /// <summary>
    ///XmlHelp 的摘要说明
    /// </summary>
    public class XmlHelp
    {
        public XmlHelp()
        {
            //
            //TODO: 在此处添加构造函数逻辑
            //
        }
        public static bool GetOfficePng()
        {
            string res = GetTypeName("OfficePng");
            if (res.Equals("0"))
                return false;
            else
                return bool.Parse(res);
        }
        public static bool GetHideName()
        {
            string res = GetTypeName("HideName");
            if (res.Equals("0"))
                return false;
            else
                return bool.Parse(res);
        }
        public static bool GetHouseMode()
        {
            string res = GetTypeName("HouseMode");
            if (res.Equals("0"))
                return false;
            else
                return bool.Parse(res);
        }
        public static bool RightSite()
        {
            string oldorg = "www.learnsite.cn";
            string host = HttpContext.Current.Request.Url.Host;
            string sethost = GetHostName();
            if (sethost != "0")
            {
                if (sethost.Contains(host))
                    return true;
                if (sethost.Contains(oldorg))
                    return true;
                else
                    return false;
            }
            else
                return true;
        }

        public static string GetHostName()
        {
            return GetTypeName("HostName");
        }

        private static string FieldStr = "value";
        public static int ShareDiskLimit()
        {
            int dd = Int32.Parse(GetTypeName("ShareDiskLimit"));
            if (dd == 0)
                dd = 60;
            return dd;
        }

        //TeacherRepeatLogin
        public static bool GetRepeatLogin()
        {
            string res = GetTypeName("TeacherRepeatLogin");
            if (res.Equals("0"))
                return true;
            else
                return bool.Parse(res);
        }

        public static bool GetLogin()
        {
            string res = GetTypeName("TeacherLogin");
            if (res.Equals("0"))
                return true;
            else
                return bool.Parse(res);
        }
        public static string GetKindeditor()
        {
            return GetTypeName("Kindeditor");
        }
        public static string GetFtpPort()
        {
            return GetTypeName("FtpPort");
        }
        public static string GetUploadMode()
        {
            return GetTypeName("UploadMode");
        }
        public static string GetGroupMax()
        {
            return GetTypeName("GroupMax");
        }
        public static string GetCookiesFix()
        {
            return GetTypeName("CookiesFix");
        }
        public static string GetNameEdit()
        {
            return GetTypeName("NameEdit");
        }
        public static bool GetAutoHostName()
        {
            return bool.Parse(GetTypeName("AutoHostName"));
        }
        public static string GetSignSort()
        {
            return GetTypeName("SignSort");
        }
        public static bool GetSingleLogin()
        {
            return bool.Parse(GetTypeName("SingleLogin"));
        }
        public static string GetSexEdit()
        {
            return GetTypeName("SexEdit");
        }
        public static string GetPhotoEdit()
        {
            return GetTypeName("PhotoEdit");
        }
        public static string GetClassMax()
        {
            return GetTypeName("ClassMax");
        }
        public static string GetClassEdit()
        {
            return GetTypeName("ClassEdit");
        }
        public static string GetStudentCookiesPeriod()
        {
            return GetTypeName("StudentCookiesPeriod");
        }
        public static bool GetWorkIpLimit()
        {
            return bool.Parse(GetTypeName("WorkIpLimit"));
        }
        public static string GetWorkDowntime()
        {
            return GetTypeName("WorkDowntime");
        }
        public static string GetTypeName(string typename)
        {
            return GetValue(typename, FieldStr);
        }

        /// <summary>
        /// 学生端「未学学案」是否要求「本班点过上课」才显示（v24）。
        ///
        /// ⚠️ key 缺失时 GetTypeName 返回字符串 "0"（GetValue 的兜底），
        ///    bool.TryParse("0") 失败 → 返回 false = **不启用**，保持旧行为。
        ///    所以老库即使没这个 key 也安全；要启用必须把 key 显式写进 website.xml。
        /// </summary>
        public static bool GetUnlearnNeedClassStart()
        {
            string s = GetTypeName("EnableUnlearnNeedClassStart");
            if (string.IsNullOrEmpty(s)) { return false; }
            s = s.Trim();
            bool r;
            if (bool.TryParse(s, out r)) { return r; }
            return s == "1";
        }

        /// <summary>设置「未学学案」门禁开关（key 必须已存在于 website.xml，SetValue 不新建）</summary>
        public static bool SetUnlearnNeedClassStart(string v)
        {
            return SetValue("EnableUnlearnNeedClassStart", FieldStr, v);
        }
        /// <summary>
        /// 上课状态自动释放阈值（分钟）。v62 / T1。
        /// 判据：start.aspx 打开时若 Room.Rset=1，且「最近一次上课登记」已超过该分钟数，则自动下课。
        ///
        /// ⚠️ key 缺失时 GetTypeName 返回 "0"（GetValue 的兜底）⇒ 这里返回 0 = **不自动释放**（保持旧行为）。
        ///    要启用必须把 key 显式写进 website.xml（本次随包发的是 60）。
        /// </summary>
        public static int GetTeachingAutoReleaseMinutes()
        {
            string s = GetTypeName("TeachingAutoReleaseMinutes");
            if (string.IsNullOrEmpty(s)) { return 0; }
            s = s.Trim();
            int m;
            if (int.TryParse(s, out m)) { return m; }
            return 0;
        }

        public static string WeatherLimit()
        {
            return GetTypeName("WeatherLimit");
        }
        public static int LoginMode()
        {
            return Int32.Parse(GetTypeName("LoginMode"));
        }

        public static string SiteTitle()
        {
            return GetTypeName("SiteTitle");
        }
        public static bool WebVote_Limit()
        {
            return bool.Parse(GetTypeName("WebVote_Limit"));
        }
        public static string AllowFileType()
        {
            return GetTypeName("AllowFileType");
        }
        public static string AllowDir()
        {
            return GetTypeName("AllowDir");
        }

        /* =====================设置代码=====================*/
        public static bool SetHouseMode(string HouseModeStr)
        {
            return SetValue("HouseMode", FieldStr, HouseModeStr);
        }
        public static bool SetRepeatLogin(string repeat)
        {
            return SetValue("TeacherRepeatLogin", FieldStr, repeat);
        }
        public static bool SetLogin(string LoginStr)
        {
            return SetValue("TeacherLogin", FieldStr, LoginStr);
        }
        public static bool SetFtpPort(string FtpPortStr)
        {
            return SetValue("FtpPort", FieldStr, FtpPortStr);
        }
        public static bool SetUploadMode(string UploadModeStr)
        {
            return SetValue("UploadMode", FieldStr, UploadModeStr);
        }
        public static bool SetGroupMax(string GroupMaxStr)
        {
            return SetValue("GroupMax", FieldStr, GroupMaxStr);
        }
        public static bool SetCookiesFix(string CookiesFixStr)
        {
            return SetValue("CookiesFix", FieldStr, CookiesFixStr);
        }
        public static bool SetNameEdit(string NameEditStr)
        {
            return SetValue("NameEdit", FieldStr, NameEditStr);
        }
        public static bool SetAutoHostName(string AutoHostName)
        {
            return SetValue("AutoHostName", FieldStr, AutoHostName);
        }
        public static bool SetSignSort(string SignSort)
        {
            return SetValue("SignSort", FieldStr, SignSort);
        }

        public static bool SetSingleLogin(string SingleLogin)
        {
            return SetValue("SingleLogin", FieldStr, SingleLogin);
        }
        public static bool SetSexEdit(string SexEditLimit)
        {
            return SetValue("SexEdit", FieldStr, SexEditLimit);
        }
        public static bool SetPhotoEdit(string PhotoEditLimit)
        {
            return SetValue("PhotoEdit", FieldStr, PhotoEditLimit);
        }

        public static bool SetClassEdit(string ClassEditLimit)
        {
            return SetValue("ClassEdit", FieldStr, ClassEditLimit);
        }

        public static bool SetStudentCookiesPeriod(string cookiestr)
        {
            return SetValue("StudentCookiesPeriod", FieldStr, cookiestr);
        }
        public static bool SetWorkIpLimit(bool workiplimitstr)
        {
            return SetValue("WorkIpLimit", FieldStr, workiplimitstr.ToString());
        }
        public static bool SetWorkDowntime(string days)
        {
            return SetValue("WorkDowntime", FieldStr, days);
        }
        public static bool SetWeatherLimit(string weatherstr)
        {
            return SetValue("WeatherLimit", FieldStr, weatherstr);
        }
        public static bool SetSiteTitle(string sitestr)
        {
            return SetValue("SiteTitle", FieldStr, sitestr);
        }
        public static bool SetWebVote_Limit(bool IsLimit)
        {
            return SetValue("WebVote_Limit", FieldStr, IsLimit.ToString());
        }
        public static bool SetAllowFileType(string allowtype)
        {
            return SetValue("AllowFileType", FieldStr, allowtype);
        }
        public static bool SetAllowDir(string allowdir)
        {
            return SetValue("AllowDir", FieldStr, allowdir);
        }
        public static bool SetLoginMode(string lmode)
        {
            return SetValue("LoginMode", FieldStr, lmode);
        }
        public static int GetUnSignScore()
        {
            string scoreStr = GetTypeName("UnSignScore");
            int score = 30;
            if (LearnSite.Common.WordProcess.IsNum(scoreStr))
            {
                score = Int32.Parse(scoreStr);
            }
            return score;
        }
        public static bool SetUnSignScore(string scoreStr)
        {
            return SetValue("UnSignScore", FieldStr, scoreStr);
        }
        public static string GetScoreOptions()
        {
            return GetTypeName("ScoreOptions");
        }
        public static bool SetScoreOptions(string optionsStr)
        {
            return SetValue("ScoreOptions", FieldStr, optionsStr);
        }
        /// <summary>
        /// 设置课前检查开关
        /// </summary>
        /// <param name="preClassCheckStr"></param>
        /// <returns></returns>
        public static bool SetPreClassCheck(string preClassCheckStr)
        {
            return SetValue("EnablePreClassCheck", FieldStr, preClassCheckStr);
        }

        /// <summary>
        /// 设置游戏开关
        /// </summary>
        /// <param name="gamesStr"></param>
        /// <returns></returns>
        public static bool SetGames(string gamesStr)
        {
            return SetValue("EnableGames", FieldStr, gamesStr);
        }

        /// <summary>
        /// 设置小组讨论开关
        /// </summary>
        /// <param name="groupChatStr"></param>
        /// <returns></returns>
        public static bool SetGroupChat(string groupChatStr)
        {
            return SetValue("EnableGroupChat", FieldStr, groupChatStr);
        }

        /// <summary>
        /// 设置学生端 AI 助手开关
        /// </summary>
        /// <param name="aiChatStr"></param>
        /// <returns></returns>
        public static bool SetAIChat(string aiChatStr)
        {
            return SetValue("EnableAIChat", FieldStr, aiChatStr);
        }

        /// <summary>
        /// 获取学生端 AI 助手开关状态，默认开启（兼容旧版本没有该配置的情况）
        /// </summary>
        /// <returns></returns>
        public static bool GetAIChat()
        {
            string res = GetTypeName("EnableAIChat");
            if (string.IsNullOrEmpty(res))
                return true;
            bool enabled;
            if (bool.TryParse(res, out enabled))
                return enabled;
            return true;
        }

        /// <summary>
        /// 设置登记开关
        /// </summary>
        /// <param name="registerStr"></param>
        /// <returns></returns>
        public static bool SetRegister(string registerStr)
        {
            return SetValue("EnableRegister", FieldStr, registerStr);
        }

        /// <summary>
        /// 获取学生面板(操作面板)开关状态，默认关闭
        /// </summary>
        /// <returns></returns>
        public static bool GetStudentPanel()
        {
            string res = GetTypeName("EnableStudentPanel");
            if (string.IsNullOrEmpty(res) || res.Equals("0"))
                return false;
            bool enabled;
            if (bool.TryParse(res, out enabled))
                return enabled;
            return false;
        }

        /// <summary>
        /// 设置学生面板(操作面板)开关
        /// </summary>
        /// <param name="studentPanelStr"></param>
        /// <returns></returns>
        public static bool SetStudentPanel(string studentPanelStr)
        {
            return SetValue("EnableStudentPanel", FieldStr, studentPanelStr);
        }

        /// <summary>
        /// 获取学生端「游戏中心」入口开关，默认开启
        /// </summary>
        public static bool GetPointGame()
        {
            string res = GetTypeName("EnablePointGame");
            if (string.IsNullOrEmpty(res))
                return true;
            bool enabled;
            if (bool.TryParse(res, out enabled))
                return enabled;
            return true;
        }

        /// <summary>
        /// 获取学生端「我的积分」入口开关，默认开启
        /// </summary>
        public static bool GetPointMine()
        {
            string res = GetTypeName("EnablePointMine");
            if (string.IsNullOrEmpty(res))
                return true;
            bool enabled;
            if (bool.TryParse(res, out enabled))
                return enabled;
            return true;
        }

        /// <summary>
        /// 设置学习汇总开关
        /// </summary>
        /// <param name="summaryStr"></param>
        /// <returns></returns>
        public static bool SetSummary(string summaryStr)
        {
            return SetValue("EnableSummary", FieldStr, summaryStr);
        }

        /// <summary>
        /// 设置荣誉榜开关
        /// </summary>
        /// <param name="honorsStr"></param>
        /// <returns></returns>
        public static bool SetHonors(string honorsStr)
        {
            return SetValue("EnableHonors", FieldStr, honorsStr);
        }

        /// <summary>
        /// 获取荣誉榜显示范围
        /// </summary>
        /// <returns></returns>
        public static string GetHonorDisplayScope()
        {
            return GetTypeName("HonorDisplayScope");
        }

        /// <summary>
        /// 设置荣誉榜显示范围
        /// </summary>
        /// <param name="scopeStr"></param>
        /// <returns></returns>
        public static bool SetHonorDisplayScope(string scopeStr)
        {
            return SetValue("HonorDisplayScope", FieldStr, scopeStr);
        }

        /// <summary>
        /// 设置打字宝典开关
        /// </summary>
        /// <param name="typingStr"></param>
        /// <returns></returns>
        public static bool SetTyping(string typingStr)
        {
            return SetValue("EnableTyping", FieldStr, typingStr);
        }

        /// <summary>
        /// 流程图互转模式（全局开关）：
        ///   2 = 双向（默认）、1 = 只允许「流程图 → 代码」、0 = 两个都关。
        /// website.xml 里 key 缺失 ⇒ 2（老库不用改也能用）。
        /// </summary>
        public static int GetFlowGenMode()
        {
            if (!HasKey("EnableFlowGen")) { return 2; }
            string s = GetValue("EnableFlowGen", FieldStr);
            if (string.IsNullOrEmpty(s)) { return 2; }
            s = s.Trim().ToLower();
            if (s == "true" || s == "both" || s == "2") { return 2; }
            if (s == "tocode" || s == "1") { return 1; }
            return 0;
        }

        /// <summary>
        /// 设置流程图互转模式。
        /// 与 SetValue 不同：key 不存在时会**自动补上**（SetValue 只改已存在的 key，
        /// 漏同步 website.xml 时设置会静默失败）。
        /// </summary>
        public static bool SetFlowGenMode(int mode)
        {
            if (mode < 0) { mode = 0; }
            if (mode > 2) { mode = 2; }
            EnsureKey("EnableFlowGen", mode.ToString());
            return SetValue("EnableFlowGen", FieldStr, mode.ToString());
        }

        /// <summary>
        /// 获取平台护眼底色主题：green（淡豆沙绿）、warm（米杏暖白）、cool（浅灰蓝），默认 green
        /// </summary>
        /// <returns></returns>
        public static string GetUITheme()
        {
            string res = GetTypeName("UITheme");
            if (res == "warm" || res == "cool")
                return res;
            return "green";
        }

        /// <summary>
        /// 生成护眼底色样式片段，供 Global.asax 注入到独立弹窗/工具页（这些页面没有套用框架 master）
        /// 色值与 css/theme/shared/shadcn-b38ovusq4-baseline.css 中的 body.ui-tint-* 保持一致，两处需同步修改
        /// </summary>
        /// <returns></returns>
        public static string GetUITintStyle()
        {
            string background, surface, muted, border;
            string theme = GetUITheme();
            if (theme == "warm")
            {
                background = "#f7f3ea";
                surface = "#fdfbf5";
                muted = "#efe9dc";
                border = "#e6decb";
            }
            else if (theme == "cool")
            {
                background = "#edf2f7";
                surface = "#f7fafc";
                muted = "#e3eaf2";
                border = "#d6e1ec";
            }
            else
            {
                background = "#eaf3ec";
                surface = "#f5faf6";
                muted = "#e2efe5";
                border = "#d5e5da";
            }
            return ":root{--ui-background:" + background
                + ";--ui-surface:" + surface
                + ";--ui-surface-muted:" + muted
                + ";--ui-border:" + border
                + ";--ui-muted-foreground:#5b6b7d;}"
                + "html>body{background:var(--ui-background);}";
        }

        /// <summary>
        /// 设置平台护眼底色主题
        /// </summary>
        /// <param name="theme"></param>
        /// <returns></returns>
        public static bool SetUITheme(string theme)
        {
            if (theme != "green" && theme != "warm" && theme != "cool")
                theme = "green";
            if (SetValue("UITheme", FieldStr, theme))
                return true;
            // 兼容旧站点：website.xml 中还没有 UITheme 节点时补充写入
            try
            {
                XmlDocument xmlDoc = siteXml();
                XmlElement xe = xmlDoc.CreateElement("add");
                xe.SetAttribute("key", "UITheme");
                xe.SetAttribute(FieldStr, theme);
                xmlDoc.SelectSingleNode("/LearnSite/website").AppendChild(xe);
                xmlDoc.Save(xmlFile());
                return true;
            }
            catch
            {
                LearnSite.Common.WordProcess.jsdialog("网站根目录下website.xml文件为只读，无法修改系统配置！");
                return false;
            }
        }

        /// <summary>
        /// 设置游戏自动模式
        /// </summary>
        /// <param name="autoModeStr"></param>
        /// <returns></returns>
        public static bool SetTypeName(string key, string value)
        {
            return SetValue(key, FieldStr, value);
        }

        /// <summary>
        /// 获得多少时间后下载
        /// </summary>
        /// <returns></returns>
        public static int GetDowntime()
        {
            int Downtime = 60;
            string Downtimestr = GetValue("Downtime", FieldStr);
            if (LearnSite.Common.WordProcess.IsNum(Downtimestr))
                Downtime = Int32.Parse(Downtimestr);
            return Downtime;
        }
        /// <summary>
        /// 设置多少时间后下载
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static bool SetDowntime(string strminute)
        {
            return SetValue("Downtime", FieldStr, strminute);
        }
        /// <summary>
        /// 获取下载限制，返回真假
        /// </summary>
        /// <returns></returns>
        public static bool DowncanIs()
        {
            return bool.Parse(GetTypeName("Downcan"));
        }
        /// <summary>
        /// 设置下载限制
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static bool SetDowncan(bool check)
        {
            return SetValue("Downcan", FieldStr, check.ToString());
        }

        /// <summary>
        /// 读取学期
        /// </summary>
        /// <returns></returns>
        public static string GetTerm()
        {
            return GetTypeName("Term");
        }
        /// <summary>
        /// 获取当前学期，如果无返回0，判断是否数字
        /// </summary>
        /// <returns></returns>
        public static int GetIntTerm()
        {
            int Cterm = 0;
            string strTerm = GetTerm();
            if (LearnSite.Common.WordProcess.IsNum(strTerm))
            {
                Cterm = Int32.Parse(strTerm);
            }
            return Cterm;
        }
        /// <summary>
        /// 设置学期
        /// </summary>
        /// <param name="term"></param>
        /// <returns></returns>
        public static bool SetTerm(string term)
        {
            return SetValue("Term", FieldStr, term);
        }

        #region  读取写入基本信息

        private static string xmlFile()
        {
            string xmlFileName = Path.Combine(Flatform.Checkbdir(HttpContext.Current.Server.MapPath("~/")), "website.xml");
            return xmlFileName;
        }
        /// <summary>
        /// 获取xml文件到XmlDocument
        /// </summary>
        /// <returns></returns>
        /// 
        private static XmlDocument siteXml()
        {
            XmlDocument doc = new XmlDocument();
            doc.Load(xmlFile());
            return doc;
        }
        /// <summary>
        /// 读取xml文档内容
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        public static string xmlRead(string url)
        {
            string path = HttpContext.Current.Server.MapPath(url);
            if (File.Exists(path))
            {
                XmlDocument doc = new XmlDocument();
                doc.Load(path);
                return doc.InnerXml;
            }
            else
                return "";
        }
        public static string ReadJsonFile(string url)
        {
            string path = HttpContext.Current.Server.MapPath(url);
            if (File.Exists(path))
            {
                string jsonContent = File.ReadAllText(path);
                // 如果你想反序列化，可以使用：
                // var obj = JsonConvert.DeserializeObject(jsonContent);
                return jsonContent;
            }
            return "";
        }
        /// <summary>website.xml 里是否存在该 key（GetValue 对缺失 key 返回 "0"，靠它区分「没配」和「配了 0」）</summary>
        private static bool HasKey(string key)
        {
            try
            {
                XmlDocument xmlDoc = siteXml();
                XmlNode root = xmlDoc.SelectSingleNode("/LearnSite/website");
                if (root == null) { return false; }
                foreach (XmlNode xn in root.ChildNodes)
                {
                    if (xn.NodeType != XmlNodeType.Element) { continue; }
                    if (((XmlElement)xn).GetAttribute("key") == key) { return true; }
                }
            }
            catch
            {
                return false;
            }
            return false;
        }

        /// <summary>key 不存在就追加一条（存在则不动）。返回 true = 现在一定存在</summary>
        private static bool EnsureKey(string key, string value)
        {
            if (HasKey(key)) { return true; }
            try
            {
                XmlDocument xmlDoc = siteXml();
                XmlNode root = xmlDoc.SelectSingleNode("/LearnSite/website");
                if (root == null) { return false; }
                XmlElement xe = xmlDoc.CreateElement("add");
                xe.SetAttribute("key", key);
                xe.SetAttribute(FieldStr, value);
                root.AppendChild(xe);
                xmlDoc.Save(xmlFile());
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 读取
        /// </summary>
        /// <param name="key">元素</param>
        /// <param name="atb">属性</param>
        /// <returns></returns>
        private static string GetValue(string key, string atb)
        {
            string mystr = "0";
            XmlDocument xmlDoc = siteXml();
            XmlNodeList nodeList = xmlDoc.SelectSingleNode("/LearnSite/website").ChildNodes;//获取/LearnSite/mysite节点的所有子节点
            foreach (XmlNode xn in nodeList)//遍历所有子节点 
            {
                if (xn.NodeType != XmlNodeType.Element) continue;//跳过注释等非元素节点，否则强转会抛 XmlComment
                XmlElement xe = (XmlElement)xn;//将子节点类型转换为XmlElement类型 
                if (xe.GetAttribute("key") == key)//如果genre属性值为“张三” 
                {
                    mystr = xe.GetAttribute(atb);
                    break;
                }
            }

            return mystr.Trim();
        }
        /// <summary>
        /// 写入
        /// </summary>
        /// <param name="key">元素</param>
        /// <param name="atb">属性</param>
        /// <param name="str">值</param>
        /// <returns></returns>
        private static bool SetValue(string key, string atb, string str)
        {
            bool isSet = false;
            XmlDocument xmlDoc = siteXml();
            XmlNodeList nodeList = xmlDoc.SelectSingleNode("/LearnSite/website").ChildNodes;//获取/LearnSite/website节点的所有子节点
            foreach (XmlNode xn in nodeList)//遍历所有子节点 
            {
                if (xn.NodeType != XmlNodeType.Element) continue;//跳过注释等非元素节点，否则强转会抛 XmlComment
                XmlElement xe = (XmlElement)xn;//将子节点类型转换为XmlElement类型 
                if (xe.GetAttribute("key") == key)//如果key属性值为传递参数key的值 
                {
                    xe.SetAttribute(atb, str);//则修改value属性为传递参数value的值
                    isSet = true;
                    try
                    {
                        xmlDoc.Save(xmlFile());
                    }
                    catch
                    {
                        string msg = "网站根目录下website.xml文件为只读，无法修改系统配置！";
                        LearnSite.Common.WordProcess.jsdialog(msg);
                    }
                    break;
                }
            }
            return isSet;
        }


        #endregion
    }
}
