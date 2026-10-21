using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace LearnSite.Common
{
    /// <summary>
    /// 素养雷达图 / 成长折线图的 SVG 生成（服务端直出）。
    ///
    /// 为什么手写 SVG 而不引前端图表库：
    ///   本项目是老式 ASP.NET Web Site，引库要多带静态资源、还要考虑离线与 CDN 可用性；
    ///   而这两张图的形状是固定的（等分轴 + 折线），几十行就能画完，且打印/导出都不走样。
    /// 配色与「教师端-学案评价汇总-实现效果.html」的样板一致（靛蓝 #4f46e5，学生端用青 #0d9488）。
    ///
    /// ⚠️ 所有数字一律用 InvariantCulture 格式化 —— 中文系统下虽然小数点也是「.」，
    ///    但只要有一台机器把小数分隔符配成逗号，SVG 里的坐标就会全部失效。
    /// </summary>
    public static class GaugeRadar
    {
        public const string Pri = "#4f46e5";
        public const string PriFill = "rgba(79,70,229,.18)";
        public const string Teal = "#0d9488";
        public const string TealFill = "rgba(13,148,136,.16)";
        public const string Orange = "#d97706";

        private const string Grid = "#e3e8f0";
        private const string GridSoft = "#eef2f8";
        private const string Axis = "#cbd5e1";
        private const string Ink = "#0f172a";

        private static string F(double v)
        {
            return v.ToString("0.0", CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// 雷达图。axes 与 vals 一一对应；vals 里的 null 表示该维度没数据（画空心点、不画多边形顶点）。
        /// 轴少于 3 个时返回一句提示（画不出多边形）。
        /// </summary>
        public static string Radar(List<string> axes, List<double?> vals, string color, string fill)
        {
            int n = axes == null ? 0 : axes.Count;
            if (n < 3)
            {
                return "<div class=\"gr-empty\">至少需要 3 个素养维度才能画雷达图（现在 " + n + " 个）。"
                    + "到「课堂评价设置」里再勾几个。</div>";
            }

            double cx = 235, cy = 192, R = 122;
            int rings = 3;

            double[] px = new double[n];
            double[] py = new double[n];
            for (int i = 0; i < n; i++)
            {
                double a = (-90.0 + i * 360.0 / n) * Math.PI / 180.0;
                px[i] = cx + R * Math.Cos(a);
                py[i] = cy + R * Math.Sin(a);
            }

            StringBuilder s = new StringBuilder();
            s.Append("<svg viewBox=\"0 0 470 400\" style=\"width:100%;display:block\" role=\"img\">");

            // 同心网格（从外往内画，最外圈填浅底）
            for (int r = rings; r >= 1; r--)
            {
                double k = (double)r / rings;
                s.Append("<polygon points=\"");
                for (int i = 0; i < n; i++)
                {
                    if (i > 0) s.Append(" ");
                    s.Append(F(cx + (px[i] - cx) * k)).Append(",").Append(F(cy + (py[i] - cy) * k));
                }
                s.Append("\" fill=\"").Append(r == rings ? "#fbfcfe" : "none")
                 .Append("\" stroke=\"").Append(r == rings ? Grid : GridSoft).Append("\"/>");
            }
            // 轴线
            for (int i = 0; i < n; i++)
            {
                s.Append("<line x1=\"").Append(F(cx)).Append("\" y1=\"").Append(F(cy))
                 .Append("\" x2=\"").Append(F(px[i])).Append("\" y2=\"").Append(F(py[i]))
                 .Append("\" stroke=\"").Append(Grid).Append("\"/>");
            }

            // 数据多边形（所有轴都有值才画面）
            bool allHas = vals != null && vals.Count == n;
            if (allHas)
            {
                for (int i = 0; i < n; i++)
                {
                    if (!vals[i].HasValue) { allHas = false; break; }
                }
            }
            if (allHas)
            {
                s.Append("<polygon points=\"");
                for (int i = 0; i < n; i++)
                {
                    double k = Clamp(vals[i].Value) / 100.0;
                    if (i > 0) s.Append(" ");
                    s.Append(F(cx + (px[i] - cx) * k)).Append(",").Append(F(cy + (py[i] - cy) * k));
                }
                s.Append("\" fill=\"").Append(fill).Append("\" stroke=\"").Append(color)
                 .Append("\" stroke-width=\"2\" stroke-linejoin=\"round\"/>");
            }

            // 顶点
            if (vals != null)
            {
                for (int i = 0; i < n && i < vals.Count; i++)
                {
                    if (!vals[i].HasValue)
                    {
                        s.Append("<circle cx=\"").Append(F(px[i])).Append("\" cy=\"").Append(F(py[i]))
                         .Append("\" r=\"3.5\" fill=\"#fff\" stroke=\"").Append(Axis).Append("\" stroke-width=\"1.5\"/>");
                    }
                    else
                    {
                        double k = Clamp(vals[i].Value) / 100.0;
                        s.Append("<circle cx=\"").Append(F(cx + (px[i] - cx) * k))
                         .Append("\" cy=\"").Append(F(cy + (py[i] - cy) * k))
                         .Append("\" r=\"4\" fill=\"").Append(color).Append("\"/>");
                    }
                }
            }

            // 轴标签
            for (int i = 0; i < n; i++)
            {
                double a = (-90.0 + i * 360.0 / n) * Math.PI / 180.0;
                double lx = cx + (R + 16) * Math.Cos(a);
                double ly = cy + (R + 16) * Math.Sin(a);
                double ca = Math.Cos(a);
                string anchor = "middle";
                if (ca > 0.25) anchor = "start";
                else if (ca < -0.25) anchor = "end";
                double sa = Math.Sin(a);
                double dy = 4;
                if (sa < -0.8) dy = -3;
                else if (sa > 0.8) dy = 12;

                s.Append("<text x=\"").Append(F(lx)).Append("\" y=\"").Append(F(ly + dy))
                 .Append("\" text-anchor=\"").Append(anchor)
                 .Append("\" font-size=\"11.5\" font-weight=\"700\" fill=\"").Append(Ink).Append("\">")
                 .Append(Html(axes[i])).Append("</text>");
            }

            s.Append("</svg>");
            return s.ToString();
        }

        /// <summary>
        /// 折线图。series 的每一项是一条线（长度应与 labels 相同；null 表示该点无数据 → 断开不连）。
        /// 纵轴固定 0~100 的百分制。
        /// </summary>
        public static string Line(int w, int h, List<string> labels,
            List<string> colors, List<List<double?>> series, List<bool> dashed)
        {
            return Line(w, h, labels, colors, series, dashed, false);
        }

        /// <summary>
        /// 折线图（v43：可带数值标签）。
        /// showValue = true 时在每个点上标出分数，且**多条线的标签一上一下分开摆**
        /// （第 1 条标在点上方、第 2 条标在点下方）—— 否则两条线的数字会叠在一起看不清。
        /// 原 6 参数版本转调本方法（showValue = false），教师端 `gaugeterm.aspx` 不受影响。
        /// </summary>
        public static string Line(int w, int h, List<string> labels,
            List<string> colors, List<List<double?>> series, List<bool> dashed, bool showValue)
        {
            if (labels == null || labels.Count == 0 || series == null || series.Count == 0)
            {
                return "<div class=\"gr-empty\">还没有可以画的评价数据。</div>";
            }

            int pl = 46, pr = 20, pt = 26, pb = 34;
            double iw = w - pl - pr;
            double ih = h - pt - pb;
            int n = labels.Count;

            StringBuilder s = new StringBuilder();
            s.Append("<svg viewBox=\"0 0 ").Append(w.ToString(CultureInfo.InvariantCulture))
             .Append(" ").Append(h.ToString(CultureInfo.InvariantCulture))
             .Append("\" style=\"width:100%;display:block\" role=\"img\">");

            // 横向网格
            int[] gv = new int[] { 0, 20, 40, 60, 80, 100 };
            for (int gi = 0; gi < gv.Length; gi++)
            {
                double y = pt + ih - gv[gi] / 100.0 * ih;
                s.Append("<line x1=\"").Append(pl).Append("\" y1=\"").Append(F(y))
                 .Append("\" x2=\"").Append(w - pr).Append("\" y2=\"").Append(F(y))
                 .Append("\" stroke=\"").Append(gv[gi] == 0 ? Grid : "#f1f5f9").Append("\"/>");
                s.Append("<text x=\"").Append(pl - 7).Append("\" y=\"").Append(F(y + 3.5))
                 .Append("\" text-anchor=\"end\" font-size=\"10\" fill=\"#94a3b8\">")
                 .Append(gv[gi].ToString(CultureInfo.InvariantCulture)).Append("</text>");
            }

            // 横轴标签
            double[] xs = new double[n];
            for (int i = 0; i < n; i++)
            {
                xs[i] = n > 1 ? pl + iw * i / (n - 1.0) : pl + iw / 2.0;
                s.Append("<text x=\"").Append(F(xs[i])).Append("\" y=\"")
                 .Append((h - pb + 15).ToString(CultureInfo.InvariantCulture))
                 .Append("\" text-anchor=\"middle\" font-size=\"10\" fill=\"#94a3b8\">")
                 .Append(Html(labels[i])).Append("</text>");
            }

            // 折线 + 点
            for (int si = 0; si < series.Count; si++)
            {
                List<double?> vals = series[si];
                string color = si < colors.Count ? colors[si] : Pri;
                bool dash = dashed != null && si < dashed.Count && dashed[si];

                List<string> run = new List<string>();
                for (int i = 0; i < n; i++)
                {
                    double? v = (vals != null && i < vals.Count) ? vals[i] : null;
                    if (!v.HasValue)
                    {
                        AppendRun(s, run, color, dash);
                        run.Clear();
                        continue;
                    }
                    double y = pt + ih - Clamp(v.Value) / 100.0 * ih;
                    run.Add(F(xs[i]) + "," + F(y));
                }
                AppendRun(s, run, color, dash);

                for (int i = 0; i < n; i++)
                {
                    double? v = (vals != null && i < vals.Count) ? vals[i] : null;
                    if (!v.HasValue) continue;
                    double y = pt + ih - Clamp(v.Value) / 100.0 * ih;
                    s.Append("<circle cx=\"").Append(F(xs[i])).Append("\" cy=\"").Append(F(y))
                     .Append("\" r=\"4\" fill=\"#fff\" stroke=\"").Append(color).Append("\" stroke-width=\"2.5\"/>");
                }
            }

            // 数值标签（v43）—— 两条线的标签**一上一下**，不叠在一起：
            //   第 1 条（si=0）标在点上方（基线 y-8），第 2 条（si=1）标在点下方（基线 y+16）。
            //   首点 / 末点分别用 start / end 收边，免得半截字被 viewBox 切掉。
            //   ⚠️ 必须在**所有线都画完**之后再标，否则后画的线会盖住先画的标签。
            if (showValue)
            {
                for (int si = 0; si < series.Count; si++)
                {
                    List<double?> svals = series[si];
                    string sc = si < colors.Count ? colors[si] : Pri;
                    double dy = si % 2 == 0 ? -8 : 16;

                    for (int i = 0; i < n; i++)
                    {
                        double? v = (svals != null && i < svals.Count) ? svals[i] : null;
                        if (!v.HasValue) continue;

                        double y = pt + ih - Clamp(v.Value) / 100.0 * ih;
                        string anchor = "middle";
                        if (n > 1 && i == 0) { anchor = "start"; }
                        else if (n > 1 && i == n - 1) { anchor = "end"; }

                        s.Append("<text x=\"").Append(F(xs[i])).Append("\" y=\"").Append(F(y + dy))
                         .Append("\" text-anchor=\"").Append(anchor)
                         .Append("\" font-size=\"10\" font-weight=\"700\" fill=\"").Append(sc).Append("\">")
                         .Append(Math.Round(Clamp(v.Value)).ToString("0", CultureInfo.InvariantCulture))
                         .Append("</text>");
                    }
                }
            }

            s.Append("</svg>");
            return s.ToString();
        }

        private static void AppendRun(StringBuilder s, List<string> run, string color, bool dash)
        {
            if (run.Count < 2) return;
            s.Append("<polyline points=\"").Append(string.Join(" ", run.ToArray()))
             .Append("\" fill=\"none\" stroke=\"").Append(color)
             .Append("\" stroke-width=\"2.5\" stroke-linejoin=\"round\" stroke-linecap=\"round\"");
            if (dash) s.Append(" stroke-dasharray=\"6 4\"");
            s.Append("/>");
        }

        private static double Clamp(double v)
        {
            if (v < 0) return 0;
            if (v > 100) return 100;
            return v;
        }

        private static string Html(string s)
        {
            if (string.IsNullOrEmpty(s)) return string.Empty;
            return s.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");
        }
    }
}
