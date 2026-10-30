<%@ WebHandler Language="C#" Class="aichat" %>

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.SessionState;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public class aichat : IHttpHandler, IRequiresSessionState
{
    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentEncoding = Encoding.UTF8;
        context.Response.Charset = "utf-8";
        context.Response.ContentType = "application/json; charset=utf-8";
        context.Response.Cache.SetCacheability(HttpCacheability.NoCache);

        // 学生登录校验
        if (!LearnSite.Common.CookieHelp.IsStudentLogin())
        {
            WriteJson(context, new { success = false, msg = "Unauthorized" });
            return;
        }

        string action = context.Request["action"];
        try
        {
            switch (action)
            {
                case "status":
                    Status(context);
                    break;
                case "send":
                    Send(context);
                    break;
                case "kbVolumes":
                    KbVolumes(context);
                    break;
                case "kbLessons":
                    KbLessons(context);
                    break;
                case "kbIndex":
                    KbIndex(context);
                    break;
                case "kbCurrent":
                    KbCurrent(context);
                    break;
                default:
                    WriteJson(context, new { success = false, msg = "Unknown action" });
                    break;
            }
        }
        catch (Exception ex)
        {
            WriteJson(context, new { success = false, msg = Sanitize(ex.Message) });
        }
    }

    /// <summary>
    /// 返回学生助手是否可用：已配置默认 AI Provider 即可用（有 chat 场景技能则用其提示词，否则用内置默认提示词）。
    /// </summary>
    private void Status(HttpContext context)
    {
        // 老师在“上课开始页面”的 AI 助手开关关闭时，学生端不显示助手入口
        if (!IsAIChatEnabled(context))
        {
            WriteJson(context, new { success = true, enabled = false, skillName = "", providerReady = false });
            return;
        }

        // 先取学生信息（含年级/班级），据此定位其归属教师账号下的 AI 配置
        string studentName = "";
        string studentNum = "";
        int studentSid = 0;
        int studentGrade = 0;
        int studentClass = 0;
        try
        {
            LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
            // Cookie 中姓名/学号为 URL 编码，返回前端前需解码，否则欢迎语等处显示编码
            studentName = context.Server.UrlDecode(cook.Sname ?? "");
            studentNum = context.Server.UrlDecode(cook.Snum ?? "");
            studentSid = cook.Sid;
            studentGrade = cook.Sgrade;
            studentClass = cook.Sclass;
        }
        catch
        {
        }

        bool providerReady = GetProviderForStudent(studentGrade, studentClass) != null;
        LearnSite.Model.AICustomSkill skill = GetChatSkill();
        // 只要学生所属教师账号配置了 AI Provider 就允许使用学生助手；未单独创建 chat 场景技能时使用内置默认提示词。
        if (skill == null && !providerReady)
        {
            WriteJson(context, new { success = true, enabled = false, skillName = "", providerReady = providerReady });
            return;
        }
        string skillName = skill != null && !string.IsNullOrEmpty(skill.SkillName) ? skill.SkillName : "AI 助手";

        // 读取管控状态：normal / warned / blocked（blocked 时附带原因与恢复时间）
        string access = "normal";
        string accessReason = "";
        DateTime? autoRecover = null;
        try
        {
            LearnSite.BLL.AIChatGuard guardBll = new LearnSite.BLL.AIChatGuard();
            LearnSite.Model.AIChatGuard guard = studentSid > 0 ? guardBll.GetBySid(studentSid) : null;
            if (guard != null && guard.Status == 2)
            {
                access = "blocked";
                accessReason = guard.Reason ?? "";
                autoRecover = guard.AutoRecoverAt;
            }
            else if (guard != null && guard.Status == 1)
            {
                access = "warned";
                accessReason = guard.Reason ?? "";
            }
        }
        catch
        {
        }

        WriteJson(context, new
        {
            success = true,
            enabled = true,
            skillName = skillName,
            providerReady = providerReady,
            studentName = studentName,
            studentNum = studentNum,
            studentSid = studentSid,
            access = access,
            accessReason = accessReason,
            autoRecover = autoRecover
        });
    }

    /// <summary>
    /// 接收多轮对话（含历史），配合 chat 技能提示词调用默认 AI Provider。
    /// </summary>
    private void Send(HttpContext context)
    {
        context.Server.ScriptTimeout = 180;

        // 老师关闭 AI 助手后，即使面板已打开也不允许继续提问
        if (!IsAIChatEnabled(context))
        {
            WriteJson(context, new { success = false, msg = "AI 助手已被老师关闭，暂时无法使用。", blocked = true });
            return;
        }

        string messagesRaw = context.Request["messages"];
        if (string.IsNullOrEmpty(messagesRaw))
        {
            WriteJson(context, new { success = false, msg = "messages is required." });
            return;
        }

        // ── 学生信息（用于按「班级→教师账号」定位 AI 配置，并用于落库/管控）──
        int sid = 0;
        string snum = "";
        string sname = "";
        int sgrade = 0;
        int sclass = 0;
        try
        {
            LearnSite.Model.Cook cook = new LearnSite.Model.Cook();
            sid = cook.Sid;
            snum = context.Server.UrlDecode(cook.Snum ?? "");
            sname = context.Server.UrlDecode(cook.Sname ?? "");
            sgrade = cook.Sgrade;
            sclass = cook.Sclass;
        }
        catch
        {
        }

        // API Key 与「教师账号 + 班级」绑定：按学生年级/班级找到归属教师，再取该教师的默认 Provider
        LearnSite.Model.AIProvider provider = GetProviderForStudent(sgrade, sclass);
        if (provider == null || string.IsNullOrEmpty(provider.BaseUrl) || string.IsNullOrEmpty(provider.ModelName))
        {
            WriteJson(context, new { success = false, msg = "No AI provider configured. Please configure it in teacher AI config center." });
            return;
        }

        LearnSite.Model.AICustomSkill skill = GetChatSkill();
        string systemPrompt = skill != null && !string.IsNullOrEmpty(skill.PromptContent)
            ? skill.PromptContent
            : "你是一名乐于助人的 AI 助手，请用简洁、清晰、友好的中文回答学生提出的问题。";

        // 知识库注入：优先使用前端指定的 kbPath；未指定且带 cid 时自动解析当前学案绑定的知识库
        string kbContext = BuildKnowledgeContext(context);
        if (!string.IsNullOrEmpty(kbContext))
        {
            systemPrompt += "\n\n【本节课教材知识库】\n" + kbContext;
        }

        List<Dictionary<string, string>> history;
        try
        {
            JArray arr = JArray.Parse(messagesRaw);
            history = new List<Dictionary<string, string>>();
            int count = 0;
            for (int i = arr.Count - 1; i >= 0; i--)
            {
                JToken item = arr[i];
                string role = item["role"] != null ? item["role"].ToString() : "";
                string content = item["content"] != null ? item["content"].ToString() : "";
                if ((role == "user" || role == "assistant") && !string.IsNullOrEmpty(content))
                {
                    // 限制历史消息条数，避免超出模型上下文
                    if (count >= MaxHistoryMessages)
                    {
                        continue;
                    }
                    history.Add(new Dictionary<string, string> { { "role", role }, { "content", content } });
                    count++;
                }
            }
            history.Reverse();
        }
        catch
        {
            WriteJson(context, new { success = false, msg = "Invalid messages format." });
            return;
        }

        if (history.Count == 0)
        {
            WriteJson(context, new { success = false, msg = "Empty conversation." });
            return;
        }

        // ── 管控判定（自动判断：提醒→断开；全部兜底，不影响 AI 回答流程）──
        string access = "normal";
        string warnMessage = "";
        string blockMessage = "";
        string riskEventJson = "";
        int thisRisk = 0;
        int logMsgDelta = 2;          // 正常回答：user + assistant 各一条
        LearnSite.Common.AIChatGuardHelper.GuardSettings guardSettings = LearnSite.Common.AIChatGuardHelper.ReadSettings();
        LearnSite.BLL.AIChatGuard guardBll = new LearnSite.BLL.AIChatGuard();

        if (guardSettings != null && guardSettings.Enabled && sid > 0)
        {
            // 首次对话自动建档，保证后续 SetStatus/UpdateFlood 的 UPDATE 能命中记录（否则提醒/断开不生效）
            try
            {
                guardBll.EnsureExists(new LearnSite.Model.AIChatGuard
                {
                    Sid = sid,
                    Snum = snum,
                    Sname = sname,
                    Sgrade = sgrade,
                    Sclass = sclass
                });
            }
            catch { }

            // 本轮最新一条 user 提问
            string thisMsg = "";
            for (int i = history.Count - 1; i >= 0; i--)
            {
                if (history[i]["role"] == "user")
                {
                    thisMsg = history[i]["content"] ?? "";
                    break;
                }
            }

            // 1) 状态检查与次日自动恢复
            LearnSite.Model.AIChatGuard guard = null;
            try { guard = guardBll.GetBySid(sid); }
            catch { }
            if (guard != null && guard.Status == 2 && guard.AutoRecoverAt.HasValue && DateTime.Now >= guard.AutoRecoverAt.Value)
            {
                try { guardBll.SetStatus(sid, 0, "次日自动恢复", 0, null, null, null); }
                catch { }
                guard = null;
            }

            if (guard != null && guard.Status == 2)
            {
                // 已断开且未到自动恢复：直接拒绝回答
                blockMessage = guardSettings.BlockMessage ?? "你的对话已被暂停。";
                if (guard.AutoRecoverAt.HasValue)
                {
                    blockMessage += " 预计 " + guard.AutoRecoverAt.Value.ToString("MM-dd HH:mm") + " 后自动恢复。";
                }
                // 断开期间的提问也留痕，便于教师审查
                AppendLog(sid, snum, sname, sgrade, sclass, context, thisMsg, "[已暂停，未回答]", 1, 0, "");
                WriteJson(context, new { success = false, msg = blockMessage, access = "blocked", blocked = true });
                return;
            }

            // 2) 刷屏滑动窗口计数
            bool isFlood = false;
            int floodCount = 0;
            DateTime? windowStart = null;
            if (guard != null && guardSettings.FloodWindowSeconds > 0 && guardSettings.FloodMaxCount > 0)
            {
                floodCount = guard.FloodCount;
                windowStart = guard.FloodWindowStart;
                // 窗口未开始（FloodWindowStart 为 NULL）或已过期，都要从当前这条重新起窗。
                // 原逻辑只处理"已过期"，NULL 窗口永远起不来，计数只增不减，
                // 学生当天累计到阈值后，之后每条消息都会被误判为刷屏。
                if (!windowStart.HasValue || (DateTime.Now - windowStart.Value).TotalSeconds > guardSettings.FloodWindowSeconds)
                {
                    floodCount = 0;
                    windowStart = DateTime.Now;
                }
                floodCount++;
                if (floodCount > guardSettings.FloodMaxCount)
                    isFlood = true;
            }

            // 3) 连续重复检测
            bool isRepeat = false;
            if (guardSettings.RepeatThreshold > 1 && !string.IsNullOrEmpty(thisMsg))
            {
                int repeatCnt = 1;
                for (int i = history.Count - 2; i >= 0; i--)
                {
                    if (history[i]["role"] == "user" && history[i]["content"] == thisMsg)
                    {
                        repeatCnt++;
                    }
                    else
                    {
                        break;
                    }
                }
                if (repeatCnt >= guardSettings.RepeatThreshold)
                    isRepeat = true;
            }

            // 4) 越界分计算（敏感词/刷屏/重复 + 白名单豁免）
            LearnSite.Common.AIChatGuardHelper.EvalResult eval = LearnSite.Common.AIChatGuardHelper.Evaluate(thisMsg, guardSettings, isFlood, isRepeat);
            thisRisk = eval.Risk;

            // 5) 状态转移
            if (guardSettings.AutoBlock)
            {
                if (guard != null && guard.Status == 1 && eval.Risk >= guardSettings.RiskToBlock)
                {
                    // 已提醒过，再次违规 → 断开
                    DateTime now = DateTime.Now;
                    DateTime recoverAt = now.AddDays(Math.Max(1, guardSettings.AutoRecoverDays));
                    try { guardBll.SetStatus(sid, 2, "自动断开：" + DescribeEval(eval), 0, null, now, recoverAt); }
                    catch { }
                    blockMessage = guardSettings.BlockMessage ?? "你的对话已被暂停。";
                    if (guardSettings.AutoRecoverDays > 1)
                    {
                        blockMessage += " 预计 " + recoverAt.ToString("MM-dd HH:mm") + " 后自动恢复。";
                    }
                    AppendLog(sid, snum, sname, sgrade, sclass, context, thisMsg, "[已断开，未回答]", 1, eval.Risk, BuildRiskEvent(thisMsg, eval));
                    WriteJson(context, new { success = false, msg = blockMessage, access = "blocked", blocked = true });
                    return;
                }
                if ((guard == null || guard.Status == 0) && eval.Risk >= guardSettings.RiskToWarn)
                {
                    // 首次违规 → 提醒，本次仍回答
                    try { guardBll.SetStatus(sid, 1, "首次提醒：" + DescribeEval(eval), 0, DateTime.Now, null, null); }
                    catch { }
                    access = "warned";
                    warnMessage = guardSettings.WarnMessage ?? "";
                }
            }
            else if (eval.Risk > 0)
            {
                access = "warned";
                warnMessage = "已记录一条风险内容。";
            }

            // 6) 更新刷屏滑动窗口
            if (guardSettings.FloodWindowSeconds > 0)
            {
                try { guardBll.UpdateFlood(sid, floodCount, windowStart); }
                catch { }
            }

            // 7) 组装风险事件（供教师后台人工审核）
            if (eval.Risk > 0)
            {
                riskEventJson = BuildRiskEvent(thisMsg, eval);
            }
        }

        try
        {
            // 调试信息：本次实际发送给 DeepSeek 的请求内容（system 提示词 + 历史消息 + 模型参数）
            // 同时附带 cid 与知识库解析结果，便于确认知识库是否注入成功
            string debugKbPath = context.Request["kbPath"];
            string debugKbMode = "";
            if (string.IsNullOrEmpty(debugKbPath))
            {
                int debugCid;
                if (int.TryParse(context.Request["cid"], out debugCid))
                {
                    string debugMatchedBy;
                    debugKbPath = ResolveKbByCid(debugCid, out debugMatchedBy);
                }
            }
            if (!string.IsNullOrEmpty(debugKbPath))
            {
                debugKbMode = LearnSite.Common.KbHelper.GetFileMode(debugKbPath);
            }

            var debugPayload = new
            {
                model = provider.ModelName,
                temperature = 0.7,
                max_tokens = 1200,
                system = systemPrompt,
                messages = history,
                cid = context.Request["cid"],
                kbPath = debugKbPath,
                kbMode = debugKbMode
            };
            string reply = CallProvider(provider, systemPrompt, history);

            // 落库：本轮 user 提问 + AI 回答，追加到该学生当天记录
            if (sid > 0 && logMsgDelta > 0)
            {
                try
                {
                    string thisMsg = "";
                    for (int i = history.Count - 1; i >= 0; i--)
                    {
                        if (history[i]["role"] == "user")
                        {
                            thisMsg = history[i]["content"] ?? "";
                            break;
                        }
                    }
                    AppendLog(sid, snum, sname, sgrade, sclass, context, thisMsg, reply, logMsgDelta, thisRisk, riskEventJson);
                }
                catch
                {
                }
            }

            WriteJson(context, new
            {
                success = true,
                data = reply,
                skillName = skill != null ? skill.SkillName : "",
                access = access,
                warnMessage = warnMessage,
                debug = debugPayload
            });
        }
        catch (WebException wex)
        {
            string err = wex.Message;
            if (wex.Response != null)
            {
                using (HttpWebResponse er = (HttpWebResponse)wex.Response)
                {
                    using (Stream rs = er.GetResponseStream())
                    {
                        if (rs != null)
                        {
                            using (StreamReader reader = new StreamReader(rs))
                            {
                                err += " Details: " + reader.ReadToEnd();
                            }
                        }
                    }
                }
            }
            WriteJson(context, new { success = false, msg = "Connection failed: " + Sanitize(err) });
        }
        catch (Exception ex)
        {
            WriteJson(context, new { success = false, msg = Sanitize(ex.Message) });
        }
    }

    // 历史最多保留的 user/assistant 消息条数
    private const int MaxHistoryMessages = 20;

    /// <summary>
    /// 把一轮对话追加到该学生当天记录（同一天同一学生仅一条，存在即追加）。
    /// assistantReply 传 "[已暂停，未回答]" 等占位文本表示未正常回答。
    /// </summary>
    private void AppendLog(int sid, string snum, string sname, int sgrade, int sclass, HttpContext context,
                           string userMsg, string assistantReply, int msgDelta, int riskScore, string riskEventJson)
    {
        int cid = 0;
        int.TryParse(context.Request["cid"], out cid);
        string now = DateTime.Now.ToString("HH:mm:ss");
        string appendText = "[" + now + "] user: " + userMsg + "\n[" + now + "] assistant: " + assistantReply + "\n";
        string riskAppend = "";
        if (!string.IsNullOrEmpty(riskEventJson))
        {
            riskAppend = "," + riskEventJson;
        }
        LearnSite.BLL.AIChatLog logBll = new LearnSite.BLL.AIChatLog();
        logBll.Append(sid, snum, sname, sgrade, sclass, cid, DateTime.Today, appendText, msgDelta, riskScore, riskAppend);
    }

    /// <summary>把越界分评估结果转成人类可读的命中描述（用于 Reason / 事件）</summary>
    private string DescribeEval(LearnSite.Common.AIChatGuardHelper.EvalResult eval)
    {
        List<string> parts = new List<string>();
        if (eval.HitSensitive)
        {
            parts.Add("敏感词[" + (eval.HitKeyword ?? "") + "]");
        }
        if (eval.HitFlood)
        {
            parts.Add("刷屏");
        }
        if (eval.HitRepeat)
        {
            parts.Add("重复消息");
        }
        if (eval.HitNonsense)
        {
            parts.Add("乱输入[" + (eval.NonsenseKind ?? "") + "]");
        }
        if (parts.Count == 0)
        {
            parts.Add("无效短消息");
        }
        return string.Join("/", parts.ToArray());
    }

    /// <summary>构建风险事件 JSON（供教师后台人工审核）</summary>
    private string BuildRiskEvent(string msg, LearnSite.Common.AIChatGuardHelper.EvalResult eval)
    {
        string shortMsg = msg;
        if (shortMsg != null && shortMsg.Length > 60)
        {
            shortMsg = shortMsg.Substring(0, 60) + "...";
        }
        string json = JsonConvert.SerializeObject(new
        {
            t = DateTime.Now.ToString("HH:mm:ss"),
            risk = eval.Risk,
            types = DescribeEval(eval),
            msg = shortMsg
        });
        return json;
    }

    // ─────────────────────────── 知识库相关 ───────────────────────────

    /// <summary>
    /// 列出所有册目录（三上、三下…），用于前端导航
    /// </summary>
    private void KbVolumes(HttpContext context)
    {
        WriteJson(context, new
        {
            success = true,
            volumes = LearnSite.Common.KbHelper.ListVolumes()
        });
    }

    /// <summary>
    /// 列出某册下的课程文件
    /// </summary>
    private void KbLessons(HttpContext context)
    {
        string volume = context.Request["volume"];
        List<string> paths = LearnSite.Common.KbHelper.ListLessonPaths(volume);
        var lessons = paths.Select(p => new
        {
            relPath = p,
            name = System.IO.Path.GetFileNameWithoutExtension(p.Replace('\\', '/'))
        }).ToList();
        WriteJson(context, new { success = true, lessons = lessons });
    }

    /// <summary>
    /// 读取某册索引文件（整本教材目录，导航用）
    /// </summary>
    private void KbIndex(HttpContext context)
    {
        string volume = context.Request["volume"];
        string content = LearnSite.Common.KbHelper.ReadIndex(volume);
        WriteJson(context, new { success = true, content = content });
    }

    /// <summary>
    /// 返回当前学案绑定的知识库：优先 CourseKB 绑定，否则按年级/学期 + 标题自动匹配
    /// </summary>
    private void KbCurrent(HttpContext context)
    {
        int cid;
        if (!int.TryParse(context.Request["cid"], out cid))
        {
            WriteJson(context, new { success = false, msg = "cid is required." });
            return;
        }

        string matchedBy;
        string relPath = ResolveKbByCid(cid, out matchedBy);
        if (string.IsNullOrEmpty(relPath))
        {
            WriteJson(context, new
            {
                success = true,
                bound = false,
                matchedBy = matchedBy,
                relPath = "",
                volume = "",
                lesson = "",
                mode = ""
            });
            return;
        }

        string mode = LearnSite.Common.KbHelper.GetFileMode(relPath);
        string volume = relPath.Split('/')[0];
        string lesson = System.IO.Path.GetFileNameWithoutExtension(relPath.Replace('\\', '/'));

        WriteJson(context, new
        {
            success = true,
            bound = true,
            matchedBy = matchedBy,
            relPath = relPath,
            volume = volume,
            lesson = lesson,
            mode = mode
        });
    }

    /// <summary>
    /// 解析某学案对应的知识库相对路径：CourseKB 绑定优先，其次按年级学期+标题自动匹配
    /// </summary>
    private string ResolveKbByCid(int cid, out string matchedBy)
    {
        matchedBy = "none";
        try
        {
            // 1. 人工绑定
            LearnSite.BLL.CourseKB kbBll = new LearnSite.BLL.CourseKB();
            LearnSite.Model.CourseKB binding = kbBll.GetModelByCid(cid);
            if (binding != null && !string.IsNullOrEmpty(binding.KbPath))
            {
                if (LearnSite.Common.KbHelper.ReadLesson(binding.KbPath) != null)
                {
                    matchedBy = "manual";
                    return binding.KbPath;
                }
            }

            // 2. 自动匹配：年级+学期 → 册目录 → 标题模糊匹配
            LearnSite.BLL.Courses courseBll = new LearnSite.BLL.Courses();
            LearnSite.Model.Courses course = courseBll.GetModel(cid);
            if (course != null && course.Cobj.HasValue && course.Cterm.HasValue)
            {
                string volume = LearnSite.Common.KbHelper.GradeToVolume(course.Cobj.Value, course.Cterm.Value);
                string match = LearnSite.Common.KbHelper.MatchLessonByTitle(volume, course.Ctitle);
                if (match != null)
                {
                    matchedBy = "auto";
                    return match;
                }
            }
        }
        catch
        {
        }
        return null;
    }

    /// <summary>
    /// 构建知识库注入文本：优先 kbPath 参数，否则按 cid 自动解析；按注入方式注入
    /// </summary>
    private string BuildKnowledgeContext(HttpContext context)
    {
        string kbPath = context.Request["kbPath"];
        string resolvedBy = "param";
        if (string.IsNullOrEmpty(kbPath))
        {
            int cid;
            if (int.TryParse(context.Request["cid"], out cid))
            {
                kbPath = ResolveKbByCid(cid, out resolvedBy);
            }
        }

        if (string.IsNullOrEmpty(kbPath))
            return "";

        string content = LearnSite.Common.KbHelper.ReadLesson(kbPath);
        if (content == null)
            return "";

        string mode = context.Request["kbMode"];
        if (mode != "whole" && mode != "rag")
            mode = LearnSite.Common.KbHelper.GetFileMode(kbPath);

        if (mode == "whole")
        {
            return LearnSite.Common.KbHelper.TruncateContent(content);
        }

        string query = context.Request["messages"];
        List<string> chunks = LearnSite.Common.KbHelper.RetrieveTopChunks(content, query, 3);
        return string.Join("\n\n---\n\n", chunks);
    }

    /// <summary>
    /// 调用 OpenAI 兼容 /chat/completions，system 提示词 + 多轮历史。
    /// </summary>
    private string CallProvider(LearnSite.Model.AIProvider provider, string systemPrompt, List<Dictionary<string, string>> history)
    {
        string chatUrl = provider.BaseUrl.TrimEnd('/') + "/chat/completions";

        var messages = new List<object>();
        messages.Add(new { role = "system", content = systemPrompt });
        foreach (var h in history)
        {
            messages.Add(new { role = h["role"], content = h["content"] });
        }

        var requestBody = new
        {
            model = provider.ModelName,
            temperature = 0.7,
            max_tokens = 1200,
            messages = messages
        };

        string payload = JsonConvert.SerializeObject(requestBody);
        HttpWebRequest request = (HttpWebRequest)WebRequest.Create(chatUrl);
        request.Method = "POST";
        request.ContentType = "application/json";
        request.Timeout = 120000;
        request.ReadWriteTimeout = 120000;
        if (!string.IsNullOrEmpty(provider.ApiKey))
        {
            request.Headers.Add("Authorization", "Bearer " + provider.ApiKey);
        }

        byte[] body = Encoding.UTF8.GetBytes(payload);
        request.ContentLength = body.Length;
        using (Stream requestStream = request.GetRequestStream())
        {
            requestStream.Write(body, 0, body.Length);
        }

        using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
        {
            using (Stream responseStream = response.GetResponseStream())
            {
                using (StreamReader reader = new StreamReader(responseStream))
                {
                    string responseText = reader.ReadToEnd();
                    JObject jsonResp = JsonConvert.DeserializeObject<JObject>(responseText);
                    if (jsonResp == null || jsonResp["choices"] == null || ((JArray)jsonResp["choices"]).Count == 0)
                    {
                        throw new Exception("AI returned invalid response.");
                    }
                    JToken content = jsonResp["choices"][0]["message"]["content"];
                    return content == null ? string.Empty : content.ToString();
                }
            }
        }
    }

    /// <summary>
    /// 获取启用的 chat 场景自定义技能。
    /// </summary>
    private LearnSite.Model.AICustomSkill GetChatSkill()
    {
        try
        {
            LearnSite.BLL.AICustomSkill skillBll = new LearnSite.BLL.AICustomSkill();
            List<LearnSite.Model.AICustomSkill> skills = skillBll.GetModelList("IsActive=1 and SkillScope like '%chat%'");
            if (skills == null || skills.Count == 0)
            {
                return null;
            }
            return skills[0];
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// 学生端 Provider 解析：按学生年级/班级找到归属教师账号（Room.Rhid），
    /// 再取该教师名下的默认 Provider；教师未配置时返回 null（学生端不可用）。
    /// </summary>
    private LearnSite.Model.AIProvider GetProviderForStudent(int sgrade, int sclass)
    {
        int hid = 0;
        try
        {
            string rhid = new LearnSite.BLL.Room().GetRoomRhid(sgrade, sclass);
            int.TryParse(rhid, out hid);
        }
        catch
        {
            hid = 0;
        }
        if (hid <= 0)
        {
            return null;
        }

        LearnSite.BLL.AIProvider providerBll = new LearnSite.BLL.AIProvider();
        List<LearnSite.Model.AIProvider> providers = providerBll.GetModelList("Hid=" + hid);
        if (providers == null || providers.Count == 0)
        {
            return null;
        }
        LearnSite.Model.AIProvider provider = providers.FirstOrDefault(p => p.IsDefault);
        return provider ?? providers[0];
    }

    /// <summary>
    /// 读取学生端 AI 助手开关：优先 Application（老师实时切换），其次 Session，最后 website.xml（默认开启）。
    /// </summary>
    private bool IsAIChatEnabled(HttpContext context)
    {
        try
        {
            if (context.Application["AIChatEnabled"] != null)
            {
                return Convert.ToBoolean(context.Application["AIChatEnabled"]);
            }
        }
        catch
        {
        }
        try
        {
            if (context.Session != null && context.Session["AIChatEnabled"] != null)
            {
                return Convert.ToBoolean(context.Session["AIChatEnabled"]);
            }
        }
        catch
        {
        }
        return LearnSite.Common.XmlHelp.GetAIChat();
    }

    private void WriteJson(HttpContext context, object data)
    {
        context.Response.Write(JsonConvert.SerializeObject(data));
    }

    private string Sanitize(string message)
    {
        if (string.IsNullOrEmpty(message))
        {
            return string.Empty;
        }
        return message.Replace("\r", " ").Replace("\n", " ").Replace("\"", "'");
    }

    public bool IsReusable
    {
        get { return false; }
    }
}