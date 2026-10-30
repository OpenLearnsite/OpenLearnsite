using System;
using System.Collections.Generic;
using System.Data;
using Newtonsoft.Json;

namespace LearnSite.BLL
{
    /// <summary>
    /// 课堂评价 · 快捷评语（原 website.xml 的 ScoreOptions 整段 JSON）。
    ///
    /// v1.9.4.22 起改存结构表 GaugeScoreOption：
    ///   - 读：GetJson() 输出与旧 JSON 完全相同的结构（{ add:[], sub:[] }），
    ///     前端与各读取页无需改解析逻辑；
    ///   - 写：SaveAll() 整表替换（与旧「整段 JSON 覆盖写」语义一致）。
    ///
    /// 兼容：
    ///   表不存在（未执行迁移）→ 直接返回 website.xml 里的旧 JSON；
    ///   表存在但为空 → 首次读取时把旧 JSON 拆行导入一次。
    /// </summary>
    public class GaugeScoreOption
    {
        private static readonly object _seedLock = new object();
        private static bool _seeded = false;

        public DataTable GetTable()
        {
            EnsureSeeded();
            return LearnSite.DAL.GaugeScoreOption.GetTable();
        }

        /// <summary>按旧 JSON 结构输出（add / sub，各含 name / score / icon）。</summary>
        public string GetJson()
        {
            EnsureSeeded();
            DataTable dt = LearnSite.DAL.GaugeScoreOption.GetTable();
            if (dt == null)
            {
                // 未迁移站点：保持升级前的行为
                return LearnSite.Common.XmlHelp.GetScoreOptions();
            }

            // 表为空时返回空串：让各调用页沿用原有的「内置默认项」兜底分支
            if (dt.Rows.Count == 0) return "";

            List<OptionJson> add = new List<OptionJson>();
            List<OptionJson> sub = new List<OptionJson>();
            foreach (DataRow row in dt.Rows)
            {
                OptionJson item = new OptionJson();
                item.name = row["Oname"] == null ? "" : row["Oname"].ToString();
                item.score = row["Oscore"] == null ? 0 : Convert.ToInt32(row["Oscore"]);
                item.icon = row["Oicon"] == null ? "" : row["Oicon"].ToString();
                if (string.Equals(row["Okind"].ToString(), "sub", StringComparison.OrdinalIgnoreCase))
                    sub.Add(item);
                else
                    add.Add(item);
            }
            return JsonConvert.SerializeObject(new { add = add, sub = sub });
        }

        /// <summary>整表替换（对应旧版重写整段 JSON）。</summary>
        public bool SaveAll(IList<LearnSite.Model.GaugeScoreOption> rows)
        {
            if (!LearnSite.DAL.GaugeScoreOption.TableReady())
            {
                // 未执行迁移（表不存在）：维持升级前的行为，仍整段 JSON 写回 website.xml
                List<OptionJson> legacyAdd = new List<OptionJson>();
                List<OptionJson> legacySub = new List<OptionJson>();
                if (rows != null)
                {
                    foreach (LearnSite.Model.GaugeScoreOption row in rows)
                    {
                        OptionJson item = new OptionJson();
                        item.name = row.Oname ?? "";
                        item.score = row.Oscore;
                        item.icon = row.Oicon ?? "";
                        if (string.Equals(row.Okind, "sub", StringComparison.OrdinalIgnoreCase))
                            legacySub.Add(item);
                        else
                            legacyAdd.Add(item);
                    }
                }
                return LearnSite.Common.XmlHelp.SetScoreOptions(
                    JsonConvert.SerializeObject(new { add = legacyAdd, sub = legacySub }));
            }
            LearnSite.DAL.GaugeScoreOption.DeleteAll();
            if (rows == null) return true;
            int sort = 0;
            foreach (LearnSite.Model.GaugeScoreOption row in rows)
            {
                if (LearnSite.DAL.GaugeScoreOption.Insert(
                    row.Okind, row.Oname, row.Oscore, row.Oicon, sort++) <= 0)
                {
                    // 底层 SqlHelper 会吞掉 SQL 异常并返回 0，这里必须显式失败，
                    // 否则页面会显示“保存成功”但实际没写进库
                    return false;
                }
            }
            _seeded = true;
            return true;
        }

        /// <summary>
        /// 首次启用（表刚建好且为空）时，把 website.xml 里的 ScoreOptions 导入。
        /// 表还不存在时直接返回，等迁移执行后的下一次访问再试。
        /// </summary>
        private static void EnsureSeeded()
        {
            if (!LearnSite.DAL.GaugeScoreOption.TableReady()) return;
            lock (_seedLock)
            {
                if (_seeded) return;
                try
                {
                    if (LearnSite.DAL.GaugeScoreOption.Count() > 0)
                    {
                        _seeded = true;
                        return;
                    }
                    string json = LearnSite.Common.XmlHelp.GetScoreOptions();
                    if (string.IsNullOrEmpty(json) || json == "0")
                    {
                        _seeded = true;
                        return;
                    }
                    LegacyOptions data = JsonConvert.DeserializeObject<LegacyOptions>(json);
                    if (data == null)
                    {
                        _seeded = true;
                        return;
                    }
                    int sort = 0;
                    if (data.add != null)
                    {
                        foreach (LegacyOption o in data.add)
                            LearnSite.DAL.GaugeScoreOption.Insert("add", o.name, o.score, o.icon, sort++);
                    }
                    sort = 0;
                    if (data.sub != null)
                    {
                        foreach (LegacyOption o in data.sub)
                            LearnSite.DAL.GaugeScoreOption.Insert("sub", o.name, o.score, o.icon, sort++);
                    }
                    _seeded = true;
                }
                catch
                {
                    // 导入失败不阻塞：页面侧仍有内置默认值兜底
                }
            }
        }

        private class OptionJson
        {
            public string name { get; set; }
            public int score { get; set; }
            public string icon { get; set; }
        }

        private class LegacyOption
        {
            public string name { get; set; }
            public int score { get; set; }
            public string icon { get; set; }
        }

        private class LegacyOptions
        {
            public List<LegacyOption> add { get; set; }
            public List<LegacyOption> sub { get; set; }
        }
    }
}
