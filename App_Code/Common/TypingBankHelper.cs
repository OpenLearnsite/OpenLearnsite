using System;
using System.Collections.Generic;
using System.Data;

namespace LearnSite.Common
{
    /// <summary>题库里的一条候选项</summary>
    public sealed class TypingBankRow
    {
        public TypingBankRow()
        {
            Display = String.Empty;
            Note = String.Empty;
            Content = String.Empty;
        }

        public int Id { get; set; }
        /// <summary>列表显示用（英文单词 / 词语 / 文章标题）</summary>
        public string Display { get; set; }
        /// <summary>提示信息（汉语意思 / 拼音）</summary>
        public string Note { get; set; }
        /// <summary>要照打的正文</summary>
        public string Content { get; set; }
        /// <summary>条数（英文词表行使用：词表内单词数）</summary>
        public int Count { get; set; }
    }

    /// <summary>
    /// 打字活动选题辅助：读取平台已有的三张题库表供教师挑选。
    /// 英文单词 → English，中文词语 → Chinese，中文短文 → Typer。
    /// </summary>
    public static class TypingBankHelper
    {
        /// <summary>列表最多展示多少条，避免页面过大</summary>
        public const int MaxCandidates = 300;

        /// <summary>英文单词库级别：0 小学 1 中考 2 高考 3 编程</summary>
        public static string GetLevelName(int level)
        {
            switch (level)
            {
                case 0:
                    return "小学英语";
                case 1:
                    return "中考英语";
                case 2:
                    return "高考英语";
                case 3:
                    return "编程英语";
                default:
                    return "全部级别";
            }
        }

        public static string GetBankTitle(string mode)
        {
            switch (TypingActivityConfig.NormalizeMode(mode))
            {
                case TypingActivityConfig.ModeEnWord:
                    return "英文词库（English 表）";
                case TypingActivityConfig.ModeCnWord:
                    return "中文词语库（Chinese 表）";
                case TypingActivityConfig.ModeCnText:
                    return "打字文章库（Typer 表）";
                default:
                    return "本题型暂无题库，请使用本课自拟";
            }
        }

        /// <summary>该题型是否支持从题库挑选</summary>
        public static bool SupportsBank(string mode)
        {
            return TypingActivityConfig.HasBank(mode);
        }

        /// <summary>按题型 + 级别 + 关键词读取候选内容</summary>
        public static List<TypingBankRow> Load(string mode, int level, string keyword, int maxCount)
        {
            string normalized = TypingActivityConfig.NormalizeMode(mode);
            if (!SupportsBank(normalized))
            {
                return new List<TypingBankRow>();
            }

            string kw = (keyword ?? String.Empty).Trim().Replace("'", "''");
            string where = "1=1";

            if (normalized == TypingActivityConfig.ModeEnWord)
            {
                if (level >= 0)
                {
                    where += " and Elevel=" + level.ToString();
                }
                if (kw.Length > 0)
                {
                    where += " and (Eword like '%" + kw + "%' or Emeaning like '%" + kw + "%')";
                }
            }
            else if (normalized == TypingActivityConfig.ModeCnWord)
            {
                if (kw.Length > 0)
                {
                    where += " and (Ntitle like '%" + kw + "%' or Ncontent like '%" + kw + "%')";
                }
            }
            else if (normalized == TypingActivityConfig.ModeCnText)
            {
                if (kw.Length > 0)
                {
                    where += " and (Ttitle like '%" + kw + "%' or Tcontent like '%" + kw + "%')";
                }
            }

            return QueryAndMap(normalized, maxCount, where);
        }

        /// <summary>按已保存的 ID 列表读取题库内容（用于编辑页回显，不受筛选条件限制）</summary>
        public static List<TypingBankRow> LoadByIds(string mode, string ids)
        {
            string normalized = TypingActivityConfig.NormalizeMode(mode);
            if (!SupportsBank(normalized))
            {
                return new List<TypingBankRow>();
            }

            int[] idArray = ParseIds(ids);
            if (idArray.Length == 0)
            {
                return new List<TypingBankRow>();
            }

            string column = "Eid";
            if (normalized == TypingActivityConfig.ModeCnWord)
            {
                column = "Nid";
            }
            else if (normalized == TypingActivityConfig.ModeCnText)
            {
                column = "Tid";
            }

            return QueryAndMap(normalized, 0, BuildInWhere(column, idArray));
        }

        /// <summary>从候选中随机抽取指定条数（count 为 0 时原样返回）</summary>
        public static List<TypingBankRow> PickRandom(List<TypingBankRow> rows, int count)
        {
            if (rows == null || count <= 0 || rows.Count <= count)
            {
                return rows;
            }

            List<TypingBankRow> copy = new List<TypingBankRow>(rows);
            List<TypingBankRow> picked = new List<TypingBankRow>();
            Random rnd = new Random(Guid.NewGuid().GetHashCode());
            for (int i = 0; i < count && copy.Count > 0; i++)
            {
                int index = rnd.Next(copy.Count);
                picked.Add(copy[index]);
                copy.RemoveAt(index);
            }
            return picked;
        }

        /// <summary>按 ID 从候选中筛出勾选项（保持候选中原顺序）</summary>
        public static List<TypingBankRow> FilterByIds(List<TypingBankRow> rows, IList<string> ids)
        {
            List<TypingBankRow> result = new List<TypingBankRow>();
            if (rows == null || ids == null || ids.Count == 0)
            {
                return result;
            }

            Dictionary<int, bool> wanted = new Dictionary<int, bool>();
            for (int i = 0; i < ids.Count; i++)
            {
                int id;
                if (Int32.TryParse(ids[i], out id))
                {
                    wanted[id] = true;
                }
            }

            for (int i = 0; i < rows.Count; i++)
            {
                if (wanted.ContainsKey(rows[i].Id))
                {
                    result.Add(rows[i]);
                }
            }
            return result;
        }

        public static int[] ParseIds(string ids)
        {
            List<int> list = new List<int>();
            if (String.IsNullOrEmpty(ids))
            {
                return list.ToArray();
            }

            string[] parts = ids.Split(new char[] { ',', '，', '|', ' ' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < parts.Length; i++)
            {
                int id;
                if (Int32.TryParse(parts[i].Trim(), out id) && id > 0 && !list.Contains(id))
                {
                    list.Add(id);
                }
            }
            return list.ToArray();
        }

        /// <summary>
        /// 读取 teacher/typeenglish.aspx 英文单词里的词表列表（Id=词表 Egid，Content=词表标题，Note=级别标题，Count=单词数）。
        /// includeDisabled=false 时只返回启用的词表；只返回有单词的词表。
        /// </summary>
        public static List<TypingBankRow> LoadEnglishWordLists(bool includeDisabled)
        {
            List<TypingBankRow> rows = new List<TypingBankRow>();
            try
            {
                string where = includeDisabled ? String.Empty : " and l.Egstatus<>0";
                DataSet ds = LearnSite.DBUtility.DbHelperSQL.Query(@"
                    select l.Egid, l.Eglevel, l.Eglesson, l.Egtitle, l.Egstatus, isnull(lv.Eltitle,'') as Eltitle,
                        (select count(1) from TypeEnglishWord w where w.Ewlist=l.Egid) as cnt
                    from TypeEnglishList l
                    left join TypeEnglishLevel lv on lv.Ellevel=l.Eglevel
                    where exists(select 1 from TypeEnglishWord w2 where w2.Ewlist=l.Egid)" + where + @"
                    order by l.Eglevel, l.Eglesson, l.Egid");
                if (ds != null && ds.Tables.Count > 0)
                {
                    DataTable dt = ds.Tables[0];
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        TypingBankRow row = MapWordBankListRow(dt.Rows[i]);
                        if (row != null) rows.Add(row);
                    }
                }
            }
            catch
            {
                rows = new List<TypingBankRow>();
            }
            return rows;
        }

        /// <summary>按词表 ID 读取单个英文词表（含已停用，供编辑页回显已引用词表）</summary>
        public static TypingBankRow LoadEnglishWordListById(int id)
        {
            if (id <= 0) return null;
            try
            {
                DataSet ds = LearnSite.DBUtility.DbHelperSQL.Query(@"
                    select l.Egid, l.Eglevel, l.Eglesson, l.Egtitle, l.Egstatus, isnull(lv.Eltitle,'') as Eltitle,
                        (select count(1) from TypeEnglishWord w where w.Ewlist=l.Egid) as cnt
                    from TypeEnglishList l
                    left join TypeEnglishLevel lv on lv.Ellevel=l.Eglevel
                    where l.Egid=" + id.ToString());
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    return MapWordBankListRow(ds.Tables[0].Rows[0]);
                }
            }
            catch { }
            return null;
        }

        private static TypingBankRow MapWordBankListRow(DataRow r)
        {
            if (r == null) return null;
            int id = ToInt(r["Egid"]);
            int level = ToInt(r["Eglevel"]);
            int count = ToInt(r["cnt"]);
            if (id <= 0 || count <= 0) return null;
            string title = ToText(r["Egtitle"]).Trim();
            if (title.Length == 0) title = "词表" + ToInt(r["Eglesson"]);
            string levelTitle = ToText(r["Eltitle"]).Trim();
            if (levelTitle.Length == 0) levelTitle = "第" + level.ToString() + "级";
            bool disabled = ToInt(r["Egstatus"]) == 0;

            TypingBankRow row = new TypingBankRow();
            row.Id = id;
            row.Content = title;
            row.Note = levelTitle;
            row.Count = count;
            row.Display = "第 " + level.ToString() + " 级 " + levelTitle + " · " + title
                + "（" + count.ToString() + " 个单词）" + (disabled ? "（已停用）" : "");
            return row;
        }

        /// <summary>
        /// 读取英文词表里的单词（按词表顺序），用于「词库跟打」内容解析与设置页预览。
        /// 只读取启用词表；传入多个词表 ID 时按传入顺序拼接。
        /// </summary>
        public static List<TypingBankRow> LoadEnglishWordBankWords(string listIds)
        {
            List<TypingBankRow> result = new List<TypingBankRow>();
            int[] ids = ParseIds(listIds);
            if (ids.Length == 0) return result;
            try
            {
                DataSet ds = LearnSite.DBUtility.DbHelperSQL.Query(@"
                    select w.Ewlist, w.Ewword, w.Ewmeaning
                    from TypeEnglishList l
                    inner join TypeEnglishWord w on w.Ewlist=l.Egid
                    where l.Egstatus<>0 and l.Egid in (" + JoinInts(ids) + @")
                    order by w.Ewsort, w.Ewid");
                if (ds == null || ds.Tables.Count == 0) return result;
                Dictionary<int, List<TypingBankRow>> map = new Dictionary<int, List<TypingBankRow>>();
                DataTable dt = ds.Tables[0];
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    int lid = ToInt(dt.Rows[i]["Ewlist"]);
                    string word = TypingActivityConfig.ToPlainContent(ToText(dt.Rows[i]["Ewword"])).Trim();
                    if (word.Length == 0) continue;
                    string meaning = TypingActivityConfig.ToPlainNote(ToText(dt.Rows[i]["Ewmeaning"])).Trim();
                    TypingBankRow row = new TypingBankRow();
                    row.Id = 0;
                    row.Content = word;
                    row.Note = meaning;
                    row.Display = meaning.Length == 0 ? word : (word + " —— " + TypingActivityConfig.Flatten(meaning));
                    if (!map.ContainsKey(lid)) map[lid] = new List<TypingBankRow>();
                    map[lid].Add(row);
                }
                for (int i = 0; i < ids.Length; i++)
                {
                    List<TypingBankRow> one;
                    if (map.TryGetValue(ids[i], out one) && one != null) result.AddRange(one);
                }
            }
            catch
            {
                result = new List<TypingBankRow>();
            }
            return result;
        }

        private static string JoinInts(int[] ids)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            for (int i = 0; i < ids.Length; i++)
            {
                if (i > 0) sb.Append(",");
                sb.Append(ids[i].ToString());
            }
            return sb.ToString();
        }

        private static string BuildInWhere(string column, int[] ids)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append(column);
            sb.Append(" in (");
            for (int i = 0; i < ids.Length; i++)
            {
                if (i > 0)
                {
                    sb.Append(",");
                }
                sb.Append(ids[i].ToString());
            }
            sb.Append(")");
            return sb.ToString();
        }

        private static List<TypingBankRow> QueryAndMap(string mode, int top, string where)
        {
            List<TypingBankRow> rows = new List<TypingBankRow>();
            if (top <= 0 || top > MaxCandidates)
            {
                top = MaxCandidates;
            }

            try
            {
                DataSet ds = null;
                if (mode == TypingActivityConfig.ModeEnWord)
                {
                    LearnSite.BLL.English bll = new LearnSite.BLL.English();
                    ds = bll.GetList(top, where, "Eid");
                    if (ds != null && ds.Tables.Count > 0)
                    {
                        DataTable dt = ds.Tables[0];
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            TypingBankRow row = new TypingBankRow();
                            row.Id = ToInt(dt.Rows[i]["Eid"]);
                            row.Content = TypingActivityConfig.ToPlainContent(ToText(dt.Rows[i]["Eword"]));
                            row.Note = TypingActivityConfig.ToPlainNote(ToText(dt.Rows[i]["Emeaning"]));
                            row.Display = row.Content + "  ——  " + TypingActivityConfig.Flatten(row.Note)
                                + "（" + GetLevelName(ToInt(dt.Rows[i]["Elevel"])) + "）";
                            rows.Add(row);
                        }
                    }
                }
                else if (mode == TypingActivityConfig.ModeCnWord)
                {
                    LearnSite.BLL.Chinese bll = new LearnSite.BLL.Chinese();
                    ds = bll.GetList(top, where, "Nid");
                    if (ds != null && ds.Tables.Count > 0)
                    {
                        DataTable dt = ds.Tables[0];
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            TypingBankRow row = new TypingBankRow();
                            row.Id = ToInt(dt.Rows[i]["Nid"]);
                            row.Content = TypingActivityConfig.ToPlainContent(ToText(dt.Rows[i]["Ntitle"]));
                            row.Note = TypingActivityConfig.ToPlainNote(ToText(dt.Rows[i]["Ncontent"]));
                            row.Display = row.Content + "  ——  " + TypingActivityConfig.Flatten(row.Note);
                            rows.Add(row);
                        }
                    }
                }
                else if (mode == TypingActivityConfig.ModeCnText)
                {
                    LearnSite.BLL.Typer bll = new LearnSite.BLL.Typer();
                    ds = bll.GetList(top, where, "Tid");
                    if (ds != null && ds.Tables.Count > 0)
                    {
                        DataTable dt = ds.Tables[0];
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            TypingBankRow row = new TypingBankRow();
                            row.Id = ToInt(dt.Rows[i]["Tid"]);
                            row.Content = TypingActivityConfig.ToPlainContent(ToText(dt.Rows[i]["Tcontent"]));
                            row.Note = String.Empty;
                            string title = ToText(dt.Rows[i]["Ttitle"]);
                            string preview = row.Content;
                            if (preview.Length > 24)
                            {
                                preview = preview.Substring(0, 24) + "…";
                            }
                            row.Display = (title.Length > 0 ? title + "：" : String.Empty) + preview
                                + "（" + TypingActivityContent.CountChars(row.Content).ToString() + " 字）";
                            rows.Add(row);
                        }
                    }
                }
            }
            catch
            {
                rows = new List<TypingBankRow>();
            }

            return rows;
        }

        private static int ToInt(object value)
        {
            int result;
            if (value != null && Int32.TryParse(value.ToString(), out result))
            {
                return result;
            }
            return 0;
        }

        private static string ToText(object value)
        {
            return value == null || value == DBNull.Value ? String.Empty : value.ToString();
        }
    }
}
