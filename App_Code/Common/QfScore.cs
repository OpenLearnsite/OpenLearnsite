using System;
using Newtonsoft.Json.Linq;

namespace LearnSite.Common
{
    /// <summary>
    /// 收集表（qf）分数的解析器：从学生提交的整包 JSON（<c>QfData.Ddata</c>）里把「得分 / 满分」抠出来。
    ///
    /// ── 为什么不让学生端多传两个参数，而是服务端解析 ──
    /// 支架（H5）本来就已经把判分结果写进 JSON 了。现行教学支架的形态（真库 qid=6/7/8 实测）：
    /// <code>
    /// { "lesson":"L05",
    ///   "student":{"sname":"程致宇","snum":"20220504",...},
    ///   "act1":{"answers":[true,true,true,false],"correct":3,"total":4},
    ///   "act2":{"pairs":{...},"correct":1,"total":4},
    ///   "act3":{"answers":["数值",...],"correct":2,"total":4},
    ///   "act4":{"discuss":[...],"discussCorrect":1,"correctB":false,"correctC":false},
    ///   "score":{"act1":3,"act2":1,"act3":2,"act4":1,"total":7},   ← 顶层 score.total 就是本次得分
    ///   "submitAt":"2026/9/29 13:59:03" }
    /// </code>
    /// ⇒ 服务端直接读 <c>score.total</c>，支架一行都不用改，也不必改 js/qf-client.js。
    ///
    /// ── 为什么不猜 ⚠️ ──
    /// 支架是老师自己上传的任意单文件 HTML，形态不保证一致：真库里 qid=1~5 用的是另一套扁平键
    /// （<c>a1_count</c> / <c>a2_match</c> / <c>a1_star1</c> …），压根没有 score 对象。
    /// 所以本类只做「能认出来就认，认不出返回 false」，**绝不猜分**：
    /// 认不出时 <c>Dscore</c> 保持 NULL，那张表也就不会参与计分。
    ///
    /// ── 满分为什么常常取不到 ──
    /// 现行支架的 <c>score</c> 里**只有得分、没有满分**（<c>act4</c> 连 <c>total</c> 都没有，
    /// 因为它由「讨论 + 两个排序」拼成）。满分由老师在收集表管理页填 <c>QfTask.Qfull</c>。
    /// 若支架日后在 score 里补了 <c>full</c>，本类会优先用它。
    /// </summary>
    public static class QfScore
    {
        /// <summary>
        /// 从提交的整包 JSON 里解析得分与满分。
        /// 返回 true 表示**认出了得分**；<paramref name="full"/> 为 0 表示支架没提供满分（交由 QfTask.Qfull 兜底）。
        /// 任何异常/认不出都返回 false，调用方据此把 Dscore 留空。
        /// </summary>
        public static bool TryParse(string ddata, out int got, out int full)
        {
            got = 0;
            full = 0;
            if (string.IsNullOrEmpty(ddata))
                return false;

            JObject obj;
            try
            {
                obj = JObject.Parse(ddata);
            }
            catch
            {
                return false;   // 不是对象（或坏了）=> 当作没有分
            }

            // ── ① 现行支架：顶层 score 是一个对象 ──
            JObject score = obj["score"] as JObject;
            if (score != null)
            {
                int g;
                if (TryPickInt(score, out g, "total", "got", "score", "right", "correct"))
                {
                    got = g;
                    int f;
                    if (TryPickInt(score, out f, "full", "max", "all", "qtotal", "fullscore"))
                        full = f;
                    return got >= 0;
                }
            }

            // ── ② 顶层 score 直接是数字（另一种常见写法） ──
            JToken bare = obj["score"];
            if (bare != null && bare.Type != JTokenType.Object && bare.Type != JTokenType.Null)
            {
                int g;
                if (TryToInt(bare, out g))
                {
                    got = g;
                    int f;
                    if (TryPickInt(obj, out f, "full", "max", "fullscore"))
                        full = f;
                    return got >= 0;
                }
            }

            // ── ③ 顶层 total / got（少数支架把总分放最外层） ──
            int t;
            if (TryPickInt(obj, out t, "got", "totalScore", "scoreTotal"))
            {
                got = t;
                int f2;
                if (TryPickInt(obj, out f2, "full", "max", "fullscore", "total"))
                    full = f2;
                return got >= 0;
            }

            // ── ④ 兜底：每个 actN 都同时带 correct 与 total，才敢逐项累加 ──
            //    （只认全带的行 —— 只要有一个环节缺 total 就整体放弃，避免把满分算小）
            int sumGot = 0, sumFull = 0, acts = 0;
            bool allHaveBoth = true;
            foreach (JProperty p in obj.Properties())
            {
                if (!p.Name.StartsWith("act", StringComparison.OrdinalIgnoreCase))
                    continue;
                JObject act = p.Value as JObject;
                if (act == null)
                    continue;
                int ac, at;
                if (TryPickInt(act, out ac, "correct", "right", "discussCorrect") && TryPickInt(act, out at, "total"))
                {
                    sumGot += ac;
                    sumFull += at;
                    acts++;
                }
                else
                {
                    allHaveBoth = false;
                    break;
                }
            }
            if (acts > 0 && allHaveBoth && sumFull > 0)
            {
                got = sumGot;
                full = sumFull;
                return true;
            }

            return false;
        }

        /// <summary>按候选键名依次找第一个「能转成整数」的值</summary>
        private static bool TryPickInt(JObject obj, out int value, params string[] keys)
        {
            value = 0;
            if (obj == null)
                return false;
            foreach (string key in keys)
            {
                JToken token = obj[key];
                if (token == null || token.Type == JTokenType.Null)
                    continue;
                if (TryToInt(token, out value))
                    return true;
            }
            return false;
        }

        /// <summary>宽松取整：数字直接转；字符串走 TryParse；bool 视为 0/1（有些支架用 true 表示答对）</summary>
        private static bool TryToInt(JToken token, out int value)
        {
            value = 0;
            if (token == null || token.Type == JTokenType.Null)
                return false;

            if (token.Type == JTokenType.Integer || token.Type == JTokenType.Float)
            {
                value = (int)Math.Round(token.Value<double>());
                return true;
            }
            if (token.Type == JTokenType.Boolean)
            {
                value = token.Value<bool>() ? 1 : 0;
                return true;
            }
            if (token.Type == JTokenType.String)
            {
                return int.TryParse(Convert.ToString(token), out value);
            }
            return false;
        }
    }
}
