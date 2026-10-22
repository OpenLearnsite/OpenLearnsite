using System;
using System.Collections.Generic;

namespace LearnSite.Common
{
    /// <summary>
    /// 课堂评价 · 计分引擎（纯计算，不碰数据库）。
    ///
    /// 定稿口径（v6，2026-09-23）：
    ///   总评分 = 自评×(3/W) + 组评×(1/W) + 作品师评×(3/W) + 测评×(3/W)
    ///   合计   = min( 总评分 + 附加分 , 100 )，下限 0
    ///   附加分 = 作品 G 的溢出（Wscore−10） + 教师手填加分 Wdscore
    ///            + 表单 Stxtform + 讨论 Spscore + 行为习惯 Sattitude
    ///
    /// 缺项处理（关键，最容易算错的一处）：
    ///   · 缺作品 → 作品的 3 份份额**转给测评**（测评 = 6 份），W 仍为 10
    ///   · 缺测验 → 测评的 3 份份额**转给作品**（作品 = 6 份），W 仍为 10
    ///   · 缺组评 → 归一化，W 缩到 9（本轮定稿：组评只有 1 份，不做转移）
    ///   · 其他缺项 → 一律归一化（分母只算「有数据主体」的权重之和）
    ///   为什么不做「全部归一化」：缺了低分项反而分数变高（情况2 +3.8 分），
    ///   横向不可比。份额转移把四种情况收进 87.7 ~ 88.7 的窄带。
    ///
    /// 本类只接受「已经折好的得分率（0~100）」与「null = 无数据」，
    /// 数据库取数由 GaugeData 负责，便于单独验证算法。
    /// </summary>
    public static class GaugeScore
    {
        // ══════════════ 折算 ══════════════

        /// <summary>
        /// 作品等级分 → 得分率。基准是 A = 10 分 = 100%（不是满分 12）。
        /// G(12) 溢出的 2 分不进率（率封顶 100），单独进附加分。
        /// </summary>
        public static double WorkRate(int wscore)
        {
            int b = GaugeConfig.WorkBase;
            if (b <= 0) b = 10;
            double rate = wscore * 100.0 / b;
            if (rate > 100) rate = 100;
            if (rate < 0) rate = 0;
            return rate;
        }

        /// <summary>作品分超出基准的部分（仅 G 级会产生），单位是「分」，进附加分</summary>
        public static double WorkOverflow(int wscore)
        {
            int b = GaugeConfig.WorkBase;
            if (b <= 0) b = 10;
            int over = wscore - b;
            return over > 0 ? over : 0;
        }

        /// <summary>
        /// 作品率的可空版本：<paramref name="wchecked"/> = false 且分数为 0 视为「未评」→ 无数据。
        /// 已勾选「已评」但给 0 分是有效的 0%（少交/不合格），不能当作无数据。
        /// </summary>
        public static double? WorkRate(int? wscore, bool wchecked)
        {
            if (!wscore.HasValue) return null;
            int v = wscore.Value;
            if (v <= 0 && !wchecked) return null;
            return WorkRate(v);
        }

        /// <summary>小组作品：Gscore 12~20 → 12=60% / 20=100%（每档 5%）</summary>
        public static double GroupRate(int gscore)
        {
            int b = GaugeConfig.GroupBase;
            if (b <= 0) b = 20;
            double rate = gscore * 100.0 / b;
            if (rate > 100) rate = 100;
            if (rate < 0) rate = 0;
            return rate;
        }

        /// <summary>作品等级字母（12=G / 10=A / 8=B / 6=C / 4=D / 2=E / 0=O）</summary>
        public static string WorkLevelLabel(int wscore)
        {
            switch (wscore)
            {
                case 12: return "G";
                case 10: return "A";
                case 8: return "B";
                case 6: return "C";
                case 4: return "D";
                case 2: return "E";
                default: return wscore <= 0 ? "O" : "";
            }
        }

        /// <summary>得分率 → 等第（与 GaugeConfig.GradeOf 同一处口径）</summary>
        public static string GradeOf(double score)
        {
            return GaugeConfig.GradeOf(score);
        }

        // ══════════════ 合成 ══════════════

        /// <summary>
        /// 单单元得分率：按四主体权重合成，缺项归一化（不转移）。
        /// 用于环节行 / 学案行的「这一环节得几分」展示。
        /// 四主体全无数据时返回 null。
        /// </summary>
        public static double? UnitRate(double? self, double? peer, double? work, double? survey)
        {
            double s = GaugeConfig.SelfShare;
            double p = GaugeConfig.PeerShare;
            double w = GaugeConfig.WorkShare;
            double u = GaugeConfig.SurveyShare;

            double ws = self.HasValue ? s : 0;
            double wp = peer.HasValue ? p : 0;
            double ww = work.HasValue ? w : 0;
            double wu = survey.HasValue ? u : 0;
            double W = ws + wp + ww + wu;
            if (W <= 0) return null;

            double sum = 0;
            if (self.HasValue) sum += self.Value * ws;
            if (peer.HasValue) sum += peer.Value * wp;
            if (work.HasValue) sum += work.Value * ww;
            if (survey.HasValue) sum += survey.Value * wu;
            return sum / W;
        }

        /// <summary>
        /// 本课总评：四主体率 + 附加分，带缺项份额转移。
        /// </summary>
        public static GaugeResult Compose(double? self, double? peer, double? work, double? survey, double bonus)
        {
            GaugeResult r = new GaugeResult();
            r.Bonus = bonus;

            double s = GaugeConfig.SelfShare;
            double p = GaugeConfig.PeerShare;
            double w = GaugeConfig.WorkShare;
            double u = GaugeConfig.SurveyShare;

            bool hs = self.HasValue;
            bool hp = peer.HasValue;
            bool hw = work.HasValue;
            bool hu = survey.HasValue;

            double ws = hs ? s : 0;
            double wp = hp ? p : 0;
            double ww = hw ? w : 0;
            double wu = hu ? u : 0;

            string rule = GaugeConfig.MissingRule;
            if (rule == "shift")
            {
                // 作品缺 → 其份额转给测评；测验缺 → 其份额转给作品（二者互斥）
                if (!hw && hu) { wu += w; r.ShiftedToSurvey = true; }
                else if (!hu && hw) { ww += u; r.ShiftedToWork = true; }
                // 组评缺失不转移（定稿：归一化）
            }

            r.W = ws + wp + ww + wu;
            r.WSelf = ws;
            r.WPeer = wp;
            r.WWork = ww;
            r.WSurvey = wu;

            if (r.W <= 0 || (!hs && !hp && !hw && !hu))
            {
                r.HasData = false;
                r.Score = null;
                r.Total = 0;
                r.Grade = "";
                r.Steps.Add("本课没有可参与计分的评价数据（自评 / 组评 / 作品 / 测评 全缺）。");
                return r;
            }

            double sum = 0;
            if (hs) sum += self.Value * ws;
            if (hp) sum += peer.Value * wp;
            if (hw) sum += work.Value * ww;
            if (hu) sum += survey.Value * wu;

            double score = sum / r.W;
            r.HasData = true;
            r.Score = score;

            int cap = GaugeConfig.BonusCap;
            if (cap <= 0) cap = 100;
            double total = score + bonus;
            if (total > cap) total = cap;
            if (total < 0) total = 0;
            r.Total = total;
            r.Capped = (score + bonus) > cap;
            r.Floored = (score + bonus) < 0;
            r.Grade = GaugeConfig.GradeOf(total);

            // ── 逐步算式（供「算法验证」与教师端展开区展示）──
            r.Steps.Add(string.Format("有效份额 W = {0}（自评 {1} / 组评 {2} / 作品 {3} / 测评 {4}）",
                Trim(r.W), Trim(ws), Trim(wp), Trim(ww), Trim(wu)));
            if (r.ShiftedToSurvey)
                r.Steps.Add("缺作品 → 作品的份额转给测评，测评按 6 份计（W 仍为 10）");
            if (r.ShiftedToWork)
                r.Steps.Add("缺测验 → 测评的份额转给作品，作品按 6 份计（W 仍为 10）");
            if (!hp && rule == "shift")
                r.Steps.Add("缺组评 → 不转移，按剩余主体归一化");
            if (hs) r.Steps.Add(string.Format("自评 {0:0.##} × {1}/{2} = {3:0.###}",
                self.Value, Trim(ws), Trim(r.W), self.Value * ws / r.W));
            if (hp) r.Steps.Add(string.Format("组评 {0:0.##} × {1}/{2} = {3:0.###}",
                peer.Value, Trim(wp), Trim(r.W), peer.Value * wp / r.W));
            if (hw) r.Steps.Add(string.Format("作品 {0:0.##} × {1}/{2} = {3:0.###}",
                work.Value, Trim(ww), Trim(r.W), work.Value * ww / r.W));
            if (hu) r.Steps.Add(string.Format("测评 {0:0.##} × {1}/{2} = {3:0.###}",
                survey.Value, Trim(wu), Trim(r.W), survey.Value * wu / r.W));
            r.Steps.Add(string.Format("总评分 = {0:0.##}", score));
            if (bonus != 0)
                r.Steps.Add(string.Format("附加分 = {0:+0.##;-0.##;0}", bonus));
            r.Steps.Add(string.Format("合计 = {0:0.##}{1} → {2}", total,
                r.Capped ? "（已达上限 100，截断）" : (r.Floored ? "（最低 0）" : ""), r.Grade));

            return r;
        }

        private static string Trim(double v)
        {
            return v == Math.Floor(v) ? ((long)v).ToString() : v.ToString("0.##");
        }

        /// <summary>把「累加」形式的原始分折成率；分母为 0 返回 null</summary>
        public static double? Rate(double got, double max)
        {
            if (max <= 0) return null;
            double r = got * 100.0 / max;
            if (r < 0) r = 0;
            if (r > 100) r = 100;
            return r;
        }
    }

    /// <summary>本课总评的计算结果</summary>
    public class GaugeResult
    {
        /// <summary>是否有可参与计分的数据</summary>
        public bool HasData;

        /// <summary>总评分（未加附加分），无数据时为 null</summary>
        public double? Score;

        /// <summary>实际参与计算的份额和 W</summary>
        public double W;

        /// <summary>各主体实际份额（缺项转移后的值，用于展示）</summary>
        public double WSelf, WPeer, WWork, WSurvey;

        /// <summary>附加分（可为负）</summary>
        public double Bonus;

        /// <summary>合计 = min(总评分 + 附加分, 上限)，下限 0</summary>
        public double Total;

        /// <summary>是否触顶 / 触底</summary>
        public bool Capped, Floored;

        /// <summary>是否发生了份额转移</summary>
        public bool ShiftedToSurvey, ShiftedToWork;

        /// <summary>等第：优秀 / 良好 / 合格 / 待努力</summary>
        public string Grade = "";

        /// <summary>逐步算式（教师端展示用）</summary>
        public List<string> Steps = new List<string>();
    }
}
