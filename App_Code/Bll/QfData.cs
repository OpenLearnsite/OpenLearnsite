using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using LearnSite.Model;
using Newtonsoft.Json.Linq;

namespace LearnSite.BLL
{
    /// <summary>
    /// 业务逻辑类:QfData（收集数据）
    /// </summary>
    public partial class QfData
    {
        private readonly LearnSite.DAL.QfData dal = new LearnSite.DAL.QfData();

        public QfData()
        {}

        #region  Method

        public LearnSite.Model.QfData GetModelByQidSid(int Qid, int Dsid)
        {
            return dal.GetModelByQidSid(Qid, Dsid);
        }

        public DataSet GetListByQid(int Qid, int grade, int classNum)
        {
            return dal.GetListByQid(Qid, grade, classNum);
        }

        /// <summary>取某学生已提交过的收集表 id 集合（学生端导航完成标识用）</summary>
        public DataSet GetSubmittedQidsBySid(int Dsid)
        {
            return dal.GetSubmittedQidsBySid(Dsid);
        }

        /// <summary>取某收集表最新的 N 条提交（按提交时间倒序）</summary>
        public DataSet GetLatestByQid(int Qid, int top)
        {
            return dal.GetLatestByQid(Qid, top);
        }

        /// <summary>学生端「交互学习」：某学生提交过的收集数据（带所属学案与年级学期）</summary>
        public DataTable GetListByStudent(string snum)
        {
            return dal.GetListByStudent(snum);
        }

        public int CountByQid(int Qid)
        {
            return dal.CountByQid(Qid);
        }

        /// <summary>某收集表里已打数据分的提交条数（用于列表里的「批阅数」）</summary>
        public int CountScoredByQid(int Qid)
        {
            return dal.CountScoredByQid(Qid);
        }

        public bool Delete(int Did)
        {
            return dal.Delete(Did);
        }

        public bool ClearByQid(int Qid)
        {
            bool ok = dal.ClearByQid(Qid);
            LearnSite.Common.QfCollabStore.DeleteDraftsByQid(Qid);
            try { LearnSite.ChatServer.QfCollabHub.Instance.ClearRoomsByQid(Qid); } catch { }
            return ok;
        }

        /// <summary>
        /// 小组协作批阅：按一条提交找到所属小组，整组同步 Dscore。返回受影响的成员 Dsid 列表。
        /// </summary>
        public List<int> UpdateGroupScoreByDid(int qid, int did, int score)
        {
            List<int> sids = new List<int>();
            if (qid <= 0 || did <= 0 || !IsValidScore(score)) return sids;
            try
            {
                DataTable dt = LearnSite.DBUtility.DbHelperSQL.Query(
                    "select top 1 Dgrade,Dclass,Dgroup from QfData where Did=@did and Qid=@qid",
                    new System.Data.SqlClient.SqlParameter("@did", did),
                    new System.Data.SqlClient.SqlParameter("@qid", qid)).Tables[0];
                if (dt.Rows.Count == 0) return sids;
                int grade = 0, cls = 0, group = 0;
                int.TryParse(dt.Rows[0]["Dgrade"].ToString(), out grade);
                int.TryParse(dt.Rows[0]["Dclass"].ToString(), out cls);
                int.TryParse(dt.Rows[0]["Dgroup"].ToString(), out group);
                if (grade <= 0 || cls <= 0 || group <= 0) return sids;
                sids = LearnSite.Common.QfCollabStore.UpdateGroupScore(qid, grade, cls, group, score);
            }
            catch { }
            return sids;
        }

        /// <summary>
        /// 只更新某条提交的数据内容（Ddata）。返回 false 表示该条已不存在。
        /// </summary>
        public bool UpdateDdata(int Did, string Ddata)
        {
            if (Did <= 0)
                return false;
            return dal.UpdateDdata(Did, Ddata ?? "");
        }

        /// <summary>
        /// 数据分是否合法：-1 未打分；0/2/4/6/8/10 对应 F/E/D/C/B/A（满分 10 分）
        /// </summary>
        public static bool IsValidScore(int score)
        {
            return score == -1 || score == 0 || score == 2 || score == 4 || score == 6 || score == 8 || score == 10;
        }

        /// <summary>
        /// 数据分的等级字母（10=A、8=B、6=C、4=D、2=E、0=F）；-1 未打分返回空串
        /// </summary>
        public static string ScoreGrade(int score)
        {
            switch (score)
            {
                case 10: return "A";
                case 8: return "B";
                case 6: return "C";
                case 4: return "D";
                case 2: return "E";
                case 0: return "F";
                default: return "";
            }
        }

        /// <summary>
        /// 学生端「分数/等级」开关开启时用的等第文本：
        /// 先按 <see cref="ScoreGrade"/> 取档；分值不是 10/8/6/4/2/0 时向下归到相邻档（如 7→C）；
        /// 仍无档位则原样返回数字。负分（未评）返回空串。
        /// </summary>
        public static string ScoreGradeText(int score)
        {
            if (score < 0)
            {
                return "";
            }
            string g = ScoreGrade(score);
            if (!string.IsNullOrEmpty(g))
            {
                return g;
            }
            g = ScoreGrade((score / 2) * 2);
            if (!string.IsNullOrEmpty(g))
            {
                return g;
            }
            return score.ToString();
        }

        /// <summary>
        /// 复制一份 DataTable，并把指定分值列换成等第文本列（学生端「分数/等级」开关使用）：
        /// -1 / 空 显示「未评」，其余用 <see cref="ScoreGradeText"/> 转等第。
        /// </summary>
        public static DataTable ToGradeColumn(DataTable source, string column)
        {
            if (source == null || !source.Columns.Contains(column))
            {
                return source;
            }
            DataTable copy = source.Clone();
            copy.Columns[column].DataType = typeof(string);
            foreach (DataRow row in source.Rows)
            {
                DataRow r = copy.NewRow();
                foreach (DataColumn c in source.Columns)
                {
                    if (c.ColumnName == column)
                    {
                        continue;
                    }
                    r[c.ColumnName] = row[c.ColumnName];
                }
                int score = -1;
                if (row[column] != DBNull.Value)
                {
                    decimal d;
                    if (decimal.TryParse(row[column].ToString(), out d))
                    {
                        score = (int)Math.Round(d);
                    }
                }
                r[column] = score < 0 ? "未评" : ScoreGradeText(score);
                copy.Rows.Add(r);
            }
            return copy;
        }

        /// <summary>
        /// 更新某条提交的数据分（-1 未打分 / 0,2,4,6,8,10 对应 F..A）。
        /// 返回 false 表示取值非法或该条已不存在。
        /// </summary>
        public bool UpdateScore(int Did, int Dscore)
        {
            if (Did <= 0)
                return false;
            if (!IsValidScore(Dscore))
                return false;
            return dal.UpdateScore(Did, Dscore);
        }

        /// <summary>
        /// 学生提交：同一收集表同一学生重复提交为修改。返回 true=本次是修改，false=首次新增。
        /// </summary>
        public bool Submit(int Qid, int Dsid, string Dsnum, string Dsname, int Dgrade, int Dclass, int Dgroup,
                           string Ddata, string Dip, out int Did)
        {
            Did = 0;
            if (Qid <= 0 || Dsid <= 0)
                return false;

            LearnSite.Model.QfData model = new LearnSite.Model.QfData();
            model.Qid = Qid;
            model.Dsid = Dsid;
            model.Dsnum = Dsnum ?? "";
            model.Dsname = Dsname ?? "";
            model.Dgrade = Dgrade;
            model.Dclass = Dclass;
            model.Dgroup = Dgroup;
            model.Ddata = Ddata ?? "";
            model.Dtime = DateTime.Now;
            model.Dip = Dip ?? "";

            // 现行教学支架会在 Ddata 里带 score.total / score.max，提交即解析成数据分；
            // 解析不出来（老支架 / 非支架问卷）保持 NULL = 未判分。
            int got, full;
            if (LearnSite.Common.QfScore.TryParse(model.Ddata, out got, out full) && got >= 0)
            {
                model.Dscore = got;
                model.Dfull = full > 0 ? full : 0;
            }

            return dal.Upsert(model, out Did);
        }

        /// <summary>
        /// 某学案下所有「计入课堂评价」收集表的逐生得分（课堂评价结算用）。
        /// </summary>
        public DataSet GetScoreByCid(int Qcid, int grade, int classNum)
        {
            return dal.GetScoreByCid(Qcid, grade, classNum);
        }

        /// <summary>某张收集表在本班的逐生得分（Snum / Score），供学习汇总 coursetotal 使用</summary>
        public DataTable GetClassScore(int Qid, int grade, int classNum)
        {
            return dal.GetClassScore(Qid, grade, classNum);
        }

        /// <summary>
        /// 老师改了某张表的满分后，把该表尚未记满分的历史行 Dfull 补上（不追改已有快照）。
        /// </summary>
        public int FillFullByQid(int Qid, int Qfull)
        {
            return dal.FillFullByQid(Qid, Qfull);
        }

        /// <summary>某收集表已解析出的最高得分（给管理页做「建议满分」）。</summary>
        public int MaxScoreByQid(int Qid)
        {
            return dal.MaxScoreByQid(Qid);
        }

        /// <summary>
        /// 解析字段声明文本（每行“键|显示名”，| 后可省略）。空文本返回空列表。
        /// </summary>
        public static List<KeyValuePair<string, string>> ParseSchema(string qschema)
        {
            List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
            if (string.IsNullOrEmpty(qschema))
                return list;

            string[] lines = qschema.Replace("\r\n", "\n").Replace("\r", "\n").Split('\n');
            List<string> used = new List<string>();
            foreach (string raw in lines)
            {
                string line = raw == null ? "" : raw.Trim();
                if (line.Length == 0)
                    continue;

                string key = line;
                string label = line;
                int pos = line.IndexOf('|');
                if (pos >= 0)
                {
                    key = line.Substring(0, pos).Trim();
                    label = line.Substring(pos + 1).Trim();
                    if (label.Length == 0)
                        label = key;
                }
                if (key.Length == 0)
                    continue;
                if (used.Contains(key))
                    continue;

                used.Add(key);
                list.Add(new KeyValuePair<string, string>(key, label));
            }
            return list;
        }

        /// <summary>
        /// 字段列表：优先用 Qschema，为空时按提交数据的顶层键并集（首次出现顺序）自动推断。
        /// </summary>
        public static List<KeyValuePair<string, string>> ResolveFields(string qschema, DataTable rows)
        {
            List<KeyValuePair<string, string>> fields = ParseSchema(qschema);
            if (fields.Count > 0)
                return fields;

            List<string> keys = new List<string>();
            if (rows != null)
            {
                foreach (DataRow row in rows.Rows)
                {
                    string raw = row["Ddata"] == null ? "" : row["Ddata"].ToString();
                    if (string.IsNullOrEmpty(raw))
                        continue;
                    try
                    {
                        JObject obj = JObject.Parse(raw);
                        foreach (JProperty p in obj.Properties())
                        {
                            if (!keys.Contains(p.Name))
                                keys.Add(p.Name);
                        }
                    }
                    catch
                    {
                        // 非对象 JSON（解析失败）不参与表头推断
                    }
                }
            }

            foreach (string key in keys)
                fields.Add(new KeyValuePair<string, string>(key, key));
            return fields;
        }

        /// <summary>
        /// 把 Ddata 字符串转成可序列化的对象（解析失败时原样返回字符串），与前端模板的容错保持一致
        /// </summary>
        public static object UnwrapData(string ddata)
        {
            if (string.IsNullOrEmpty(ddata))
                return new JObject();
            try
            {
                return JObject.Parse(ddata);
            }
            catch
            {
                return ddata;
            }
        }

        /// <summary>
        /// 取数据行里某个字段的值（顶层；不存在返回空字符串），供默认表格视图/CSV 用
        /// </summary>
        public static string PickValue(string ddata, string key)
        {
            if (string.IsNullOrEmpty(ddata) || string.IsNullOrEmpty(key))
                return "";
            try
            {
                JObject obj = JObject.Parse(ddata);
                JToken token = obj[key];
                if (token == null || token.Type == JTokenType.Null)
                    return "";
                if (token.Type == JTokenType.Object || token.Type == JTokenType.Array)
                    return token.ToString(Newtonsoft.Json.Formatting.None);
                return token.ToString();
            }
            catch
            {
                return "";
            }
        }

        #endregion  Method
    }
}