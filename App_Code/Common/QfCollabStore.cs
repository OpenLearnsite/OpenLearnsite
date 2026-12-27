using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using LearnSite.DBUtility;

namespace LearnSite.Common
{
    public class QfGroupMember
    {
        public int Sid;
        public string Snum = "";
        public string Sname = "";
        public int Grade;
        public int ClassNum;
        public int Group;
    }

    public class QfDraftInfo
    {
        public bool Exists;
        public string FieldsJson = "{}";
        public string OwnersJson = "{}";
        public string DataJson = "";
        public int Version;
        public bool Submitted;
        public DateTime? SubmittedAt;
        public int LastSid;
        public string LastSnum = "";
        public string LastSname = "";
        public DateTime? Updated;
    }

    /// <summary>
    /// 数据收集网页「小组协作」的数据访问：
    ///   QfGroupDraft 按 (Qid, 年级, 班级, 小组) 保存实时字段快照(Qfields)与共享提交数据(Qdata)；
    ///   组员来自 Students 表，提交按组共享并通过 QfData 逐生投影兼容现有大屏/批阅/评价。
    /// </summary>
    public static class QfCollabStore
    {
        public static string RoomKey(int qid, int grade, int classNum, int group)
        {
            return "qf-" + qid + "-" + grade + "-" + classNum + "-" + group;
        }

        public static List<QfGroupMember> GetMembers(int grade, int classNum, int group)
        {
            List<QfGroupMember> list = new List<QfGroupMember>();
            try
            {
                DataTable dt = Q("select Sid,Snum,Sname,Sgrade,Sclass,Sgroup from Students where Sgrade=@g and Sclass=@c and Sgroup=@grp order by Snum",
                    P("@g", grade), P("@c", classNum), P("@grp", group));
                foreach (DataRow r in dt.Rows)
                {
                    QfGroupMember m = new QfGroupMember();
                    m.Sid = ToInt(r["Sid"]);
                    m.Snum = ToStr(r["Snum"]);
                    m.Sname = ToStr(r["Sname"]);
                    m.Grade = ToInt(r["Sgrade"]);
                    m.ClassNum = ToInt(r["Sclass"]);
                    m.Group = ToInt(r["Sgroup"]);
                    if (m.Sid > 0) list.Add(m);
                }
            }
            catch { }
            return list;
        }

        public static QfDraftInfo LoadDraft(int qid, int grade, int classNum, int group)
        {
            QfDraftInfo info = new QfDraftInfo();
            try
            {
                DataTable dt = Q(@"select top 1 Qfields,Qowners,Qdata,Qversion,Qsubmitted,QsubmittedAt,Qsid,Qsnum,Qsname,Qupdated
                    from QfGroupDraft where Qid=@q and Qgrade=@g and Qclass=@c and Qgroup=@grp",
                    P("@q", qid), P("@g", grade), P("@c", classNum), P("@grp", group));
                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];
                    info.Exists = true;
                    info.FieldsJson = string.IsNullOrEmpty(ToStr(r["Qfields"])) ? "{}" : ToStr(r["Qfields"]);
                    info.OwnersJson = string.IsNullOrEmpty(ToStr(r["Qowners"])) ? "{}" : ToStr(r["Qowners"]);
                    info.DataJson = ToStr(r["Qdata"]);
                    info.Version = ToInt(r["Qversion"]);
                    info.Submitted = ToBool(r["Qsubmitted"]);
                    if (r["QsubmittedAt"] != DBNull.Value) info.SubmittedAt = Convert.ToDateTime(r["QsubmittedAt"]);
                    info.LastSid = ToInt(r["Qsid"]);
                    info.LastSnum = ToStr(r["Qsnum"]);
                    info.LastSname = ToStr(r["Qsname"]);
                    if (r["Qupdated"] != DBNull.Value) info.Updated = Convert.ToDateTime(r["Qupdated"]);
                    return info;
                }
                // 草稿表尚无记录但已有历史提交（如老数据/清理后）：取最新一条共享数据
                DataTable hist = Q(@"select top 1 Ddata,Dsid,Dsnum,Dsname,Dtime from QfData
                    where Qid=@q and Dgrade=@g and Dclass=@c and Dgroup=@grp order by Dtime desc",
                    P("@q", qid), P("@g", grade), P("@c", classNum), P("@grp", group));
                if (hist.Rows.Count > 0 && !string.IsNullOrEmpty(ToStr(hist.Rows[0]["Ddata"])))
                {
                    DataRow h = hist.Rows[0];
                    info.Exists = false;
                    info.DataJson = ToStr(h["Ddata"]);
                    info.Submitted = true;
                    info.LastSid = ToInt(h["Dsid"]);
                    info.LastSnum = ToStr(h["Dsnum"]);
                    info.LastSname = ToStr(h["Dsname"]);
                    if (h["Dtime"] != DBNull.Value)
                    {
                        DateTime t = Convert.ToDateTime(h["Dtime"]);
                        info.SubmittedAt = t;
                        info.Updated = t;
                    }
                }
            }
            catch { }
            return info;
        }

        public static void SaveFields(int qid, int grade, int classNum, int group, string fieldsJson, string ownersJson, int sid, string snum, string sname)
        {
            if (qid <= 0 || grade <= 0 || classNum <= 0 || group <= 0) return;
            try
            {
                int exists = ToInt(Q("select count(1) from QfGroupDraft where Qid=@q and Qgrade=@g and Qclass=@c and Qgroup=@grp",
                    P("@q", qid), P("@g", grade), P("@c", classNum), P("@grp", group)).Rows[0][0]);
                if (exists > 0)
                {
                    DbHelperSQL.ExecuteSql(@"update QfGroupDraft set Qfields=@f,Qowners=@o,Qversion=Qversion+1,
                        Qupdated=getdate(),Qsid=@sid,Qsnum=@snum,Qsname=@sname
                        where Qid=@q and Qgrade=@g and Qclass=@c and Qgroup=@grp",
                        P("@f", fieldsJson ?? "{}"), P("@o", ownersJson ?? "{}"), P("@sid", sid), P("@snum", snum ?? ""), P("@sname", sname ?? ""),
                        P("@q", qid), P("@g", grade), P("@c", classNum), P("@grp", group));
                }
                else
                {
                    DbHelperSQL.ExecuteSql(@"insert into QfGroupDraft(Qid,Qgrade,Qclass,Qgroup,Qfields,Qowners,Qversion,Qsubmitted,Qsid,Qsnum,Qsname,Qupdated)
                        values(@q,@g,@c,@grp,@f,@o,1,0,@sid,@snum,@sname,getdate())",
                        P("@q", qid), P("@g", grade), P("@c", classNum), P("@grp", group),
                        P("@f", fieldsJson ?? "{}"), P("@o", ownersJson ?? "{}"), P("@sid", sid), P("@snum", snum ?? ""), P("@sname", sname ?? ""));
                }
            }
            catch { }
        }

        public static void SaveSubmission(int qid, int grade, int classNum, int group, string dataJson, string fieldsJson, int sid, string snum, string sname)
        {
            if (qid <= 0 || grade <= 0 || classNum <= 0 || group <= 0) return;
            try
            {
                int exists = ToInt(Q("select count(1) from QfGroupDraft where Qid=@q and Qgrade=@g and Qclass=@c and Qgroup=@grp",
                    P("@q", qid), P("@g", grade), P("@c", classNum), P("@grp", group)).Rows[0][0]);
                if (exists > 0)
                {
                    DbHelperSQL.ExecuteSql(@"update QfGroupDraft set Qdata=@d,
                        Qfields=case when @f is null then Qfields else @f end,
                        Qsubmitted=1,QsubmittedAt=getdate(),Qversion=Qversion+1,
                        Qupdated=getdate(),Qsid=@sid,Qsnum=@snum,Qsname=@sname
                        where Qid=@q and Qgrade=@g and Qclass=@c and Qgroup=@grp",
                        P("@d", dataJson ?? ""), P("@f", fieldsJson), P("@sid", sid), P("@snum", snum ?? ""), P("@sname", sname ?? ""),
                        P("@q", qid), P("@g", grade), P("@c", classNum), P("@grp", group));
                }
                else
                {
                    DbHelperSQL.ExecuteSql(@"insert into QfGroupDraft(Qid,Qgrade,Qclass,Qgroup,Qfields,Qdata,Qversion,Qsubmitted,QsubmittedAt,Qsid,Qsnum,Qsname,Qupdated)
                        values(@q,@g,@c,@grp,@f,@d,1,1,getdate(),@sid,@snum,@sname,getdate())",
                        P("@q", qid), P("@g", grade), P("@c", classNum), P("@grp", group),
                        P("@f", fieldsJson), P("@d", dataJson ?? ""), P("@sid", sid), P("@snum", snum ?? ""), P("@sname", sname ?? ""));
                }
            }
            catch { }
        }

        /// <summary>该小组是否已有任何一个成员被打过数据分（占位/锁定判断）</summary>
        public static bool IsGroupGraded(int qid, int grade, int classNum, int group)
        {
            try
            {
                DataTable dt = Q(@"select top 1 Did from QfData
                    where Qid=@q and Dgrade=@g and Dclass=@c and Dgroup=@grp
                      and Dscore is not null and Dscore >= 0",
                    P("@q", qid), P("@g", grade), P("@c", classNum), P("@grp", group));
                return dt.Rows.Count > 0;
            }
            catch { return false; }
        }

        /// <summary>整组同步批阅/取消批阅：更新该组全部成员的 Dscore，返回受影响的成员 Dsid 列表</summary>
        public static List<int> UpdateGroupScore(int qid, int grade, int classNum, int group, int score)
        {
            List<int> sids = new List<int>();
            try
            {
                DataTable dt = Q("select Dsid from QfData where Qid=@q and Dgrade=@g and Dclass=@c and Dgroup=@grp",
                    P("@q", qid), P("@g", grade), P("@c", classNum), P("@grp", group));
                foreach (DataRow r in dt.Rows)
                {
                    int sid = ToInt(r["Dsid"]);
                    if (sid > 0) sids.Add(sid);
                }
                // 与 DAL.QfData.UpdateScore 口径一致：负分（取消打分）写 NULL，保持“未打分”语义
                DbHelperSQL.ExecuteSql(@"update QfData set Dscore=case when @sc < 0 then NULL else @sc end
                    where Qid=@q and Dgrade=@g and Dclass=@c and Dgroup=@grp",
                    P("@sc", score), P("@q", qid), P("@g", grade), P("@c", classNum), P("@grp", group));
            }
            catch { }
            return sids;
        }

        public static void DeleteDraftsByQid(int qid)
        {
            if (qid <= 0) return;
            try { DbHelperSQL.ExecuteSql("delete from QfGroupDraft where Qid=@q", P("@q", qid)); } catch { }
        }

        private static DataTable Q(string sql, params SqlParameter[] ps)
        {
            return DbHelperSQL.Query(sql, ps).Tables[0];
        }

        private static SqlParameter P(string name, object val)
        {
            SqlParameter p;
            if (val is int) { p = new SqlParameter(name, SqlDbType.Int); p.Value = val; }
            else if (val == null) { p = new SqlParameter(name, SqlDbType.NVarChar, -1); p.Value = DBNull.Value; }
            else { p = new SqlParameter(name, SqlDbType.NVarChar, -1); p.Value = val.ToString(); }
            return p;
        }

        private static int ToInt(object v)
        {
            if (v == null || v == DBNull.Value) return 0;
            if (v is bool) return ((bool)v) ? 1 : 0;
            int n;
            return int.TryParse(v.ToString(), out n) ? n : 0;
        }

        private static string ToStr(object v)
        {
            return (v == null || v == DBNull.Value) ? "" : v.ToString();
        }

        private static bool ToBool(object v)
        {
            if (v == null || v == DBNull.Value) return false;
            if (v is bool) return (bool)v;
            return ToInt(v) == 1;
        }
    }
}
