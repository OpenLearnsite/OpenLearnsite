using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using Newtonsoft.Json;

namespace LearnSite.BLL
{
    /// <summary>打字活动提交结果</summary>
    public sealed class TypingSubmitResult
    {
        public TypingSubmitResult()
        {
            Message = String.Empty;
            WorkUrl = String.Empty;
            RankMessage = String.Empty;
        }

        public bool Success { get; set; }
        public string Message { get; set; }
        public int Score { get; set; }
        /// <summary>写入 Works.Wscore 的学分（0~10，由 Score 折算）</summary>
        public int CreditScore { get; set; }
        /// <summary>教师已批阅（Wcheck=1），本次成绩锁定不计入</summary>
        public bool ScoreLocked { get; set; }
        public int Speed { get; set; }
        public double Accuracy { get; set; }
        public double Completion { get; set; }
        public int TotalChars { get; set; }
        public int TypedChars { get; set; }
        public int CorrectChars { get; set; }
        public int WrongChars { get; set; }
        public int Seconds { get; set; }
        public bool Passed { get; set; }
        public bool Scored { get; set; }
        public bool RankSynced { get; set; }
        public string RankMessage { get; set; }
        public string WorkUrl { get; set; }
    }

    /// <summary>
    /// 课堂打字活动。
    /// 成绩去向：Works（作品成绩，学生点完成后按 0~10 学分计分，教师批阅后锁定）+ MenuWorks（课堂活动完成记录），
    /// 并按配置可选同步到平台原有的打字排行榜（Pfinger / Pchinese / Ptyper）。
    /// </summary>
    public sealed class TypingActivity
    {
        /// <summary>低于该用时且低于最少字数时，本次不记录（沿用平台原有防作弊口径）</summary>
        public const int MinSeconds = 10;
        public const int MinChars = 10;
        /// <summary>正确率低于该值时按不合格处理（记 0 分但留痕）</summary>
        public const double MinAccuracy = 0.5;
        /// <summary>未设置目标速度时，达到该分数视为通过</summary>
        public const int PassScore = 60;
        /// <summary>Works.Wmsort 里打字活动的固定序号</summary>
        public const int WorkSort = 40;
        /// <summary>写入 Works.Wscore 的学分制上限（与教师评分 A=10 同一量纲）</summary>
        public const int CreditMax = 10;

        /// <summary>
        /// 提交打字成绩。
        /// </summary>
        /// <param name="id">活动定位串，格式 cid-mid-lid</param>
        /// <param name="config">活动配置</param>
        /// <param name="totalChars">范文总字符数</param>
        /// <param name="typedChars">已输入有效字符数</param>
        /// <param name="correctChars">正确字符数</param>
        /// <param name="wrongChars">错误字符数</param>
        /// <param name="seconds">用时秒数</param>
        public static TypingSubmitResult Submit(string id, LearnSite.Common.TypingActivityConfig config,
            int totalChars, int typedChars, int correctChars, int wrongChars, int seconds)
        {
            TypingSubmitResult result = new TypingSubmitResult();

            if (String.IsNullOrEmpty(id))
            {
                result.Message = "活动参数缺失，请从学案页面重新进入。";
                return result;
            }

            string[] parts = id.Split('-');
            if (parts.Length < 3)
            {
                result.Message = "活动参数格式不正确。";
                return result;
            }

            int cid;
            int mid;
            int lid;
            if (!Int32.TryParse(parts[0].Trim(), out cid)
                || !Int32.TryParse(parts[1].Trim(), out mid)
                || !Int32.TryParse(parts[2].Trim(), out lid)
                || cid <= 0 || mid <= 0 || lid <= 0)
            {
                result.Message = "活动参数不合法。";
                return result;
            }

            if (HttpContext.Current.Request.Cookies[LearnSite.Common.CookieHelp.stuCookieNname] == null)
            {
                result.Message = "登录状态已失效，请重新登录。";
                return result;
            }

            if (config == null)
            {
                config = LearnSite.Common.TypingActivityConfig.CreateDefault();
            }

            // 归一化统计值，避免前端传入越界数据
            totalChars = Clamp(totalChars, 1, 100000);
            typedChars = Clamp(typedChars, 0, totalChars);
            correctChars = Clamp(correctChars, 0, typedChars);
            wrongChars = Clamp(wrongChars, 0, typedChars - correctChars);
            seconds = Clamp(seconds, 0, 36000);

            double completion = (double)typedChars / (double)totalChars;
            if (completion > 1)
            {
                completion = 1;
            }
            double accuracy = typedChars > 0 ? (double)correctChars / (double)typedChars : 0;
            int speed = seconds > 0 ? (int)Math.Round(correctChars * 60.0 / seconds) : 0;

            // 计分：完成率开方后再乘正确率，未打完只折减、不清零
            int rawScore = (int)Math.Round(Math.Sqrt(completion) * accuracy * 100.0);

            result.TotalChars = totalChars;
            result.TypedChars = typedChars;
            result.CorrectChars = correctChars;
            result.WrongChars = wrongChars;
            result.Seconds = seconds;
            result.Completion = Math.Round(completion, 4);
            result.Accuracy = Math.Round(accuracy, 4);
            result.Speed = speed;

            if (seconds < MinSeconds && typedChars < MinChars)
            {
                result.Success = false;
                result.Score = 0;
                result.Message = "打字时间和字数太少，本次不记录成绩。请先练习一会儿再点完成。";
                return result;
            }

            bool tooFarOff = accuracy < MinAccuracy;
            int score = tooFarOff ? 0 : rawScore;
            bool passed = tooFarOff
                ? false
                : (config.GoalSpd > 0 ? speed >= config.GoalSpd : score >= PassScore);

            result.Score = score;
            result.Passed = passed;
            // 学分（0~10）：与教师评分 A=10 同一量纲，原学分制按 Works 求和时不会被撑爆
            result.CreditScore = ToCredit(score);
            result.Scored = true;

            // ---------------- 写入作品成绩（Works） ----------------
            LearnSite.Model.Works saved = SaveWork(id, config, cid, mid, lid, result);
            if (saved == null)
            {
                result.Success = false;
                result.Message = "成绩保存失败，请稍后重试或联系教师。";
                return result;
            }

            result.WorkUrl = saved.Wurl;
            result.Success = true;

            if (result.ScoreLocked)
            {
                result.Message = "教师已批阅本任务，成绩已锁定为 " + result.CreditScore.ToString()
                    + " 学分，本次练习成绩不再更新。";
            }
            else if (tooFarOff)
            {
                result.Message = "正确率低于 50%，本次按不合格记录，不计分。";
            }
            else if (config.GoalSpd > 0 && !passed)
            {
                result.Message = "已保存成绩，速度 " + speed.ToString() + " 字/分，未达到目标 "
                    + config.GoalSpd.ToString() + " 字/分。本次计 " + result.CreditScore.ToString() + " 学分。";
            }
            else
            {
                result.Message = "成绩已保存，计 " + result.CreditScore.ToString()
                    + " 学分（百分制 " + score.ToString() + " 分）。";
            }

            // ---------------- 同步原有打字排行榜（可选，失败不影响成绩） ----------------
            if (config.SyncRank)
            {
                string rankMessage;
                result.RankSynced = TrySyncRank(config, cid, mid, lid, result, out rankMessage);
                result.RankMessage = rankMessage;
            }

            return result;
        }

        /// <summary>取出某学生在该活动上的已有作品（用于学生页回显）</summary>
        public static LearnSite.Model.Works GetMyWork(int mid, string snum)
        {
            if (mid <= 0 || String.IsNullOrEmpty(snum))
            {
                return null;
            }

            try
            {
                LearnSite.BLL.Works wbll = new LearnSite.BLL.Works();
                return wbll.GetModelByStu(mid, snum);
            }
            catch
            {
                return null;
            }
        }

        /// <summary>读取作品里保存的明细 JSON（失败返回 null）</summary>
        public static TypingWorkDetail ParseDetail(string wcode)
        {
            if (String.IsNullOrWhiteSpace(wcode))
            {
                return null;
            }

            try
            {
                return JsonConvert.DeserializeObject<TypingWorkDetail>(wcode);
            }
            catch
            {
                return null;
            }
        }

        private static int Clamp(int value, int min, int max)
        {
            if (value < min)
            {
                return min;
            }
            if (value > max)
            {
                return max;
            }
            return value;
        }

        /// <summary>百分制得分折算为 0~10 学分（四舍五入，如 85 分折 9 学分）</summary>
        private static int ToCredit(int score)
        {
            int credit = (int)Math.Round(score / 10.0, MidpointRounding.AwayFromZero);
            return Clamp(credit, 0, CreditMax);
        }

        private static LearnSite.Model.Works SaveWork(string id, LearnSite.Common.TypingActivityConfig config,
            int cid, int mid, int lid, TypingSubmitResult result)
        {
            try
            {
                LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
                int wsid = cook.Sid;
                string wnum = cook.Snum;
                string wname = cook.Sname;
                int wgrade = cook.Sgrade;
                int wclass = cook.Sclass;
                int wyear = cook.Syear;
                int wterm = cook.ThisTerm;
                string wip = cook.LoginIp;
                string wtime = cook.LoginTime;
                DateTime wdate = DateTime.Now;

                LearnSite.BLL.Works wbll = new LearnSite.BLL.Works();
                LearnSite.Model.Works existing = wbll.GetModelByStu(mid, wnum);

                // 教师已批阅（Wcheck=1）：成绩锁定，不覆盖作品与得分，
                // 防止学生反复打字刷高学分影响原学分制的资源访问门槛
                if (existing != null && existing.Wcheck)
                {
                    result.ScoreLocked = true;
                    result.CreditScore = existing.Wscore ?? result.CreditScore;
                    return existing;
                }

                // 明细文本落到作品目录，便于教师在作品页查看
                string savePath = LearnSite.Common.WorkUpload.GetWurl(wyear.ToString(), wgrade.ToString(), wclass.ToString(), cid.ToString(), mid.ToString());
                string rnd = LearnSite.Common.Computer.Datagone(String.IsNullOrEmpty(wtime) ? wdate : DateTime.Parse(wtime), wdate);
                string fileName = wnum + "_" + cid.ToString() + "_" + mid.ToString() + "_" + rnd + ".txt";
                string wurl = savePath + "/" + fileName;

                TypingWorkDetail detail = new TypingWorkDetail();
                detail.Mode = LearnSite.Common.TypingActivityConfig.NormalizeMode(config.Mode);
                detail.ModeName = LearnSite.Common.TypingActivityConfig.GetModeDisplayName(detail.Mode);
                detail.Seconds = result.Seconds;
                detail.TotalChars = result.TotalChars;
                detail.TypedChars = result.TypedChars;
                detail.CorrectChars = result.CorrectChars;
                detail.WrongChars = result.WrongChars;
                detail.Completion = result.Completion;
                detail.Accuracy = result.Accuracy;
                detail.Speed = result.Speed;
                detail.Score = result.Score;
                detail.Credit = result.CreditScore;
                detail.GoalSpd = config.GoalSpd;
                detail.Passed = result.Passed;
                detail.SubmitTime = wdate.ToString("yyyy-MM-dd HH:mm:ss");
                detail.Source = LearnSite.Common.TypingActivityConfig.NormalizeSource(config.Source);

                string json = JsonConvert.SerializeObject(detail);
                string readable = BuildReadableDetail(detail);

                try
                {
                    File.WriteAllText(HttpContext.Current.Server.MapPath(wurl), readable, Encoding.UTF8);
                }
                catch
                {
                    // 文件写入失败不影响成绩入库
                }

                int wlength = LearnSite.Common.TypingActivityContent.CountChars(readable);

                if (existing != null)
                {
                    UpdateTypingWork(existing.Wid, result.CreditScore, wlength, wurl, fileName, json, wdate);
                    // 达标时补写“已通过”标记；教师已批阅过（Wcheck=1）已在上面提前返回，不会走到这里
                    if (result.Passed)
                    {
                        MarkWorkPassed(existing.Wid);
                    }
                    existing.Wscore = result.CreditScore;
                    existing.Wurl = wurl;
                    existing.Wfilename = fileName;
                    existing.Wlength = wlength;
                    existing.Wcode = json;
                    existing.Wdate = wdate;
                    existing.Wtype = "typing";
                }
                else
                {
                    LearnSite.Model.Works model = new LearnSite.Model.Works();
                    model.Wnum = wnum;
                    model.Wcid = cid;
                    model.Wmid = mid;
                    model.Wmsort = WorkSort;
                    model.Wfilename = fileName;
                    model.Wtype = "typing";
                    model.Wurl = wurl;
                    model.Wlength = wlength;
                    model.Wdate = wdate;
                    model.Wip = wip;
                    model.Wtime = wtime;
                    model.Wcan = true;
                    model.Wcheck = false;
                    model.Wegg = 0;
                    model.Whit = 0;
                    model.Wgrade = wgrade;
                    model.Wterm = wterm;
                    model.Woffice = false;
                    model.Wsid = wsid;
                    model.Wclass = wclass;
                    model.Wname = HttpUtility.UrlDecode(wname);
                    model.Wyear = wyear;
                    model.Wflash = false;
                    model.Werror = false;
                    model.Wtitle = result.CreditScore.ToString() + "学分";
                    model.Wcode = json;
                    model.Wdict = String.Empty;
                    model.Wlid = lid;
                    model.Wscore = result.CreditScore;
                    model.Wthumbnail = String.Empty;
                    model.Wself = String.Empty;
                    model.Wgood = false;
                    model.Wvote = 0;

                    // 注意：Dal.AddWorkUp 不包含 Wpass 列，达标标记需单独补写
                    int newWid = wbll.AddWorkUp(model);
                    if (newWid > 0 && result.Passed)
                    {
                        MarkWorkPassed(newWid);
                    }

                    LearnSite.BLL.Signin sn = new LearnSite.BLL.Signin();
                    sn.UpdateQwork(wsid, cid);

                    LearnSite.BLL.MenuWorks kbll = new LearnSite.BLL.MenuWorks();
                    if (!kbll.Exists(wsid, lid))
                    {
                        LearnSite.Model.MenuWorks kmodel = new LearnSite.Model.MenuWorks();
                        kmodel.Ksid = wsid;
                        kmodel.Klid = lid;
                        kmodel.Ktime = LearnSite.Common.Computer.GoneMinute(String.IsNullOrEmpty(wtime) ? wdate : DateTime.Parse(wtime), wdate);
                        kmodel.Kseconds = Int32.Parse(LearnSite.Common.Computer.Datagone(String.IsNullOrEmpty(wtime) ? wdate : DateTime.Parse(wtime), wdate));
                        kmodel.Kcheck = false;
                        kbll.Add(kmodel);
                    }
                }

                return existing != null ? existing : BuildResultWork(wurl, fileName, wlength, result);
            }
            catch (Exception ex)
            {
                LearnSite.Common.Log.Addlog("打字活动成绩保存失败", ex.StackTrace);
                return null;
            }
        }

        private static LearnSite.Model.Works BuildResultWork(string wurl, string fileName, int wlength, TypingSubmitResult result)
        {
            LearnSite.Model.Works model = new LearnSite.Model.Works();
            model.Wurl = wurl;
            model.Wfilename = fileName;
            model.Wlength = wlength;
            model.Wscore = result.CreditScore;
            model.Wpass = result.Passed;
            model.Wtype = "typing";
            return model;
        }

        private static void UpdateTypingWork(int wid, int credit, int length, string wurl, string fileName,
            string json, DateTime date)
        {
            // 写入的是 0~10 学分（credit）；不覆盖 Wpass / Wcheck：通过标记由 MarkWorkPassed 处理，评价状态交给教师
            string sql = "update Works set Wscore=@Wscore,Wlength=@Wlength,Wurl=@Wurl,Wfilename=@Wfilename,"
                + "Wcode=@Wcode,Wtype='typing',Wmsort=" + WorkSort.ToString() + ",Wdate=@Wdate where Wid=@Wid";
            System.Data.SqlClient.SqlParameter[] parms = new System.Data.SqlClient.SqlParameter[] {
                new System.Data.SqlClient.SqlParameter("@Wscore", credit),
                new System.Data.SqlClient.SqlParameter("@Wlength", length),
                new System.Data.SqlClient.SqlParameter("@Wurl", wurl),
                new System.Data.SqlClient.SqlParameter("@Wfilename", fileName),
                new System.Data.SqlClient.SqlParameter("@Wcode", json),
                new System.Data.SqlClient.SqlParameter("@Wdate", date),
                new System.Data.SqlClient.SqlParameter("@Wid", wid)
            };
            LearnSite.DBUtility.DbHelperSQL.ExecuteSql(sql, parms);
        }

        /// <summary>
        /// 补写“已通过”标记（Works.Wpass 不在 AddWorkUp 的字段列表里，需要单独更新）。
        /// 教师已批阅过（Wcheck=1）的作品不覆盖其评价状态。
        /// </summary>
        private static void MarkWorkPassed(int wid)
        {
            try
            {
                string sql = "update Works set Wpass=1 where Wid=@Wid and Wcheck=0";
                System.Data.SqlClient.SqlParameter[] parms = new System.Data.SqlClient.SqlParameter[] {
                    new System.Data.SqlClient.SqlParameter("@Wid", wid)
                };
                LearnSite.DBUtility.DbHelperSQL.ExecuteSql(sql, parms);
            }
            catch (Exception ex)
            {
                LearnSite.Common.Log.Addlog("打字活动补写通过标记失败", ex.StackTrace);
            }
        }

        /// <summary>
        /// 按题库顺序推算“完整打对的条数”（单词/词语）。
        /// 学生端是逐条命中后才进入下一条，因此用累计有效字符数顺序扣减即可还原条数。
        /// </summary>
        private static int CountCompletedItems(LearnSite.Common.TypingActivityConfig config, int typedChars)
        {
            if (typedChars <= 0)
            {
                return 0;
            }

            List<LearnSite.Common.TypingActivityItem> items;
            try
            {
                items = LearnSite.Common.TypingActivityContent.Resolve(config);
            }
            catch
            {
                return 0;
            }

            int count = 0;
            int remaining = typedChars;
            for (int i = 0; i < items.Count; i++)
            {
                int len = LearnSite.Common.TypingActivityContent.CountChars(
                    items[i] == null ? String.Empty : items[i].Content);
                if (len <= 0)
                {
                    continue;
                }
                if (remaining >= len)
                {
                    remaining -= len;
                    count++;
                }
                else
                {
                    break;
                }
            }
            return count;
        }

        private static string BuildReadableDetail(TypingWorkDetail detail)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("打字活动成绩单");
            sb.AppendLine("题型：" + detail.ModeName);
            sb.AppendLine("提交时间：" + detail.SubmitTime);
            sb.AppendLine("用时：" + detail.Seconds.ToString() + " 秒");
            sb.AppendLine("进度：" + detail.TypedChars.ToString() + " / " + detail.TotalChars.ToString() + " 字（完成率 "
                + Math.Round(detail.Completion * 100, 1).ToString() + "%）");
            sb.AppendLine("正确：" + detail.CorrectChars.ToString() + " 字，错误：" + detail.WrongChars.ToString() + " 字");
            sb.AppendLine("正确率：" + Math.Round(detail.Accuracy * 100, 1).ToString() + "%");
            sb.AppendLine("速度：" + detail.Speed.ToString() + " 字/分"
                + (detail.GoalSpd > 0 ? "（目标 " + detail.GoalSpd.ToString() + " 字/分）" : String.Empty));
            sb.AppendLine("得分：" + detail.Score.ToString() + " 分（计 " + detail.Credit.ToString() + " 学分）");
            sb.AppendLine("是否达标：" + (detail.Passed ? "是" : "否"));
            return sb.ToString();
        }

        private static bool TrySyncRank(LearnSite.Common.TypingActivityConfig config, int cid, int mid, int lid,
            TypingSubmitResult result, out string message)
        {
            message = String.Empty;
            string mode = LearnSite.Common.TypingActivityConfig.NormalizeMode(config.Mode);

            try
            {
                if (mode == LearnSite.Common.TypingActivityConfig.ModeEnWord)
                {
                    if (result.Speed <= 0 || result.Seconds <= 0)
                    {
                        message = "无速度数据，未同步英雄榜。";
                        return false;
                    }

                    // 平台指法英雄榜（Pfinger.Pspd）的单位是“单词/分”，
                    // 平台还规定超过 50 单词/分视为作弊。这里必须把字符速度换算成单词速度，
                    // 否则字符/分（通常 60~200）会被判为异常而拒绝入库。
                    int words = CountCompletedItems(config, result.TypedChars);
                    if (words <= 0)
                    {
                        message = "没有完整打对的单词，未同步英雄榜。";
                        return false;
                    }

                    decimal lastMinute = (decimal)result.Seconds / 60m;
                    int wpm = (int)Math.Round(words / (double)lastMinute);
                    if (wpm <= 0)
                    {
                        message = "用时过短，未同步英雄榜。";
                        return false;
                    }

                    LearnSite.BLL.Pfinger pbll = new LearnSite.BLL.Pfinger();
                    bool ok = pbll.saveSpd(wpm.ToString(), result.TypedChars, result.CorrectChars, lastMinute);
                    message = ok
                        ? ("已同步英文指法英雄榜（" + wpm.ToString() + " 单词/分）。")
                        : ("本次单词速度 " + wpm.ToString() + " 单词/分，未超过历史最好成绩或超出平台 50 单词/分的上限，未更新英雄榜。");
                    return ok;
                }

                if (mode == LearnSite.Common.TypingActivityConfig.ModeCnWord)
                {
                    if (result.CorrectChars <= 0)
                    {
                        message = "无有效字数，未同步。";
                        return false;
                    }

                    LearnSite.BLL.Pchinese pbll = new LearnSite.BLL.Pchinese();
                    int total = pbll.UpdateChineseType(result.CorrectChars, result.Speed);
                    message = total > 0 ? "已同步拼音打字累计成绩。" : "同步拼音打字成绩失败。";
                    return total > 0;
                }

                if (mode == LearnSite.Common.TypingActivityConfig.ModeCnText)
                {
                    // 文章打字排行榜按“文章”统计，只有引用题库文章时才有对应记录
                    int[] ids = config.GetIdArray();
                    if (LearnSite.Common.TypingActivityConfig.NormalizeSource(config.Source) != LearnSite.Common.TypingActivityConfig.SourceBank
                        || ids.Length == 0)
                    {
                        message = "本课自拟短文没有对应的文章记录，未同步文章打字榜。";
                        return false;
                    }

                    // Ptyper.Pscore 的平台语义是“打字速度（字/分）”（经典打字 Typer.js 传 myspeed，
                    // 榜单 alltyper.aspx 把该列显示为“速度”）。此前误传百分制得分（0~100），
                    // 导致全对的学生在英雄榜显示“速度 100 字/分”，看起来不真实。改传整场平均速度。
                    if (result.Speed <= 0 || result.Seconds <= 0)
                    {
                        message = "无速度数据，未同步文章打字榜。";
                        return false;
                    }

                    LearnSite.BLL.Ptyper pbll = new LearnSite.BLL.Ptyper();
                    string res = pbll.Savemytype(ids[0].ToString(), result.Speed.ToString());
                    if (res == "1")
                    {
                        message = "已同步中文文章打字成绩（速度 " + result.Speed.ToString() + " 字/分）。";
                        return true;
                    }

                    message = res == "-2" ? "同班只能使用一个账号在本电脑上打字，本次未同步。" : "同步文章打字成绩失败。";
                    return false;
                }

                message = "该题型暂无对应的打字排行榜。";
                return false;
            }
            catch (Exception ex)
            {
                LearnSite.Common.Log.Addlog("打字活动同步排行榜失败", ex.StackTrace);
                message = "同步排行榜失败，成绩已正常记录。";
                return false;
            }
        }
    }

    /// <summary>打字成绩明细（序列化后存入 Works.Wcode）</summary>
    public sealed class TypingWorkDetail
    {
        public TypingWorkDetail()
        {
            Mode = String.Empty;
            ModeName = String.Empty;
            Source = String.Empty;
            SubmitTime = String.Empty;
        }

        public string Mode { get; set; }
        public string ModeName { get; set; }
        public string Source { get; set; }
        public string SubmitTime { get; set; }
        public int Seconds { get; set; }
        public int TotalChars { get; set; }
        public int TypedChars { get; set; }
        public int CorrectChars { get; set; }
        public int WrongChars { get; set; }
        public double Completion { get; set; }
        public double Accuracy { get; set; }
        public int Speed { get; set; }
        public int Score { get; set; }
        /// <summary>折算后的学分（0~10），旧记录可能没有该字段（反序列化为 0）</summary>
        public int Credit { get; set; }
        public int GoalSpd { get; set; }
        public bool Passed { get; set; }
    }
}
