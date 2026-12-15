using System;
using System.Data;
using System.Data.SqlClient;
using LearnSite.DBUtility;
using LearnSite.Model;

namespace LearnSite.DAL
{
    /// <summary>
    /// 课前 / 课后设备检查的数据访问。全部参数化，统一走 DbHelperSQL。
    /// </summary>
    public class Check
    {
        private static SqlParameter P(string name, object value)
        {
            return new SqlParameter(name, value == null ? DBNull.Value : value);
        }

        /// <summary>学生本节课是否已提交（Crole=1）。</summary>
        public DataTable GetStudentRecord(int sid, string date, string session)
        {
            string sql = "select top 1 * from CheckRecords where snid=@sid and Cdate=@d and Csession=@s and Crole=1 order by Id desc";
            SqlParameter[] ps = { P("@sid", sid), P("@d", date), P("@s", session) };
            return DbHelperSQL.Query(sql, ps).Tables[0];
        }

        /// <summary>按 Id 取一条记录。</summary>
        public DataTable GetById(int id)
        {
            string sql = "select top 1 * from CheckRecords where Id=@id";
            SqlParameter[] ps = { P("@id", id) };
            return DbHelperSQL.Query(sql, ps).Tables[0];
        }

        /// <summary>某机位某节次某角色的记录。</summary>
        public DataTable GetByIpRole(string ip, string date, string session, int role)
        {
            string sql = "select top 1 * from CheckRecords where IpAddress=@ip and Cdate=@d and Csession=@s and Crole=@r order by Id desc";
            SqlParameter[] ps = { P("@ip", ip), P("@d", date), P("@s", session), P("@r", role) };
            return DbHelperSQL.Query(sql, ps).Tables[0];
        }

        /// <summary>该机位最近一条组长课后记录（不限日期，取 Id 更小的）。</summary>
        public DataTable GetLatestLeaderBefore(string ip, int beforeId)
        {
            string sql = "select top 1 * from CheckRecords where IpAddress=@ip and Crole=2 and Id<@id order by Id desc";
            SqlParameter[] ps = { P("@ip", ip), P("@id", beforeId) };
            return DbHelperSQL.Query(sql, ps).Tables[0];
        }

        /// <summary>该机位上一节课的使用者（不同学生、Crole=1）。</summary>
        public DataTable GetPrevUser(string ip, int currentSid)
        {
            string sql = "select top 1 * from CheckRecords where IpAddress=@ip and Crole=1 and snid<>@sid order by Id desc";
            SqlParameter[] ps = { P("@ip", ip), P("@sid", currentSid) };
            return DbHelperSQL.Query(sql, ps).Tables[0];
        }

        /// <summary>按日期取学生课前记录（不分节次，grade/klass 为 0 表示全部班级）。</summary>
        public DataTable GetByDate(string date, int grade, int klass)
        {
            string sql = @"select r.*, s.Snum as CurNum, s.Sname as CurName
from CheckRecords r
left join Students s on s.Sid=r.snid
where r.Cdate=@d and r.Crole=1
  and (@g=0 or r.snid in (select Sid from Students where Sgrade=@g and Sclass=@c))
order by r.Id desc";
            SqlParameter[] ps = { P("@d", date), P("@g", grade), P("@c", klass) };
            return DbHelperSQL.Query(sql, ps).Tables[0];
        }

        /// <summary>最近若干个有检查记录的日期（降序）。</summary>
        public DataTable GetDates(int topN)
        {
            string sql = "select distinct top 30 Cdate from CheckRecords where Cdate is not null and Cdate<>'' order by Cdate desc";
            return DbHelperSQL.Query(sql).Tables[0];
        }

        /// <summary>删除一条检查记录。</summary>
        public int Delete(int id)
        {
            string sql = "delete from CheckRecords where Id=@id";
            SqlParameter[] ps = { P("@id", id) };
            return DbHelperSQL.ExecuteSql(sql, ps);
        }

        /// <summary>某班某节次的学生课前记录。</summary>
        public DataTable GetClassRows(int grade, int klass, string date, string session)
        {
            string sql = @"select r.*, s.Snum as CurNum, s.Sname as CurName
from CheckRecords r
left join Students s on s.Sid=r.snid
where r.Cdate=@d and r.Csession=@s and r.Crole=1
  and r.snid in (select Sid from Students where Sgrade=@g and Sclass=@c)
order by r.xuehao";
            SqlParameter[] ps = { P("@d", date), P("@s", session), P("@g", grade), P("@c", klass) };
            return DbHelperSQL.Query(sql, ps).Tables[0];
        }

        /// <summary>某班的上一批课前记录（最近一次早于当前节次的 Cdate/Csession）。</summary>
        public DataTable GetPrevClassRows(int grade, int klass, string date, string session)
        {
            string probe = @"select top 1 Cdate,Csession from CheckRecords
where Crole=1 and Cdate is not null
  and snid in (select Sid from Students where Sgrade=@g and Sclass=@c)
  and (Cdate<@d or (Cdate=@d and Csession<>@s))
order by Cdate desc, Csession desc";
            SqlParameter[] ps = { P("@g", grade), P("@c", klass), P("@d", date), P("@s", session) };
            DataTable t = DbHelperSQL.Query(probe, ps).Tables[0];
            if (t.Rows.Count == 0) { return t; }

            string pdate = t.Rows[0]["Cdate"].ToString();
            string psess = t.Rows[0]["Csession"].ToString();
            string sql = @"select r.*, s.Snum as CurNum, s.Sname as CurName
from CheckRecords r
left join Students s on s.Sid=r.snid
where r.Cdate=@d and r.Csession=@s and r.Crole=1
  and r.snid in (select Sid from Students where Sgrade=@g and Sclass=@c)
order by r.xuehao";
            SqlParameter[] ps2 = { P("@d", pdate), P("@s", psess), P("@g", grade), P("@c", klass) };
            return DbHelperSQL.Query(sql, ps2).Tables[0];
        }

        /// <summary>某班上一批的日期与节次，供页面显示。</summary>
        public string[] GetPrevBatchInfo(int grade, int klass, string date, string session)
        {
            string probe = @"select top 1 Cdate,Csession from CheckRecords
where Crole=1 and Cdate is not null
  and snid in (select Sid from Students where Sgrade=@g and Sclass=@c)
  and (Cdate<@d or (Cdate=@d and Csession<>@s))
order by Cdate desc, Csession desc";
            SqlParameter[] ps = { P("@g", grade), P("@c", klass), P("@d", date), P("@s", session) };
            DataTable t = DbHelperSQL.Query(probe, ps).Tables[0];
            if (t.Rows.Count == 0) { return new string[] { "", "" }; }
            return new string[] { t.Rows[0]["Cdate"].ToString(), t.Rows[0]["Csession"].ToString() };
        }

        /// <summary>插入一条检查记录，返回 Id（撞唯一索引时返回 -1）。</summary>
        public int Insert(CheckRecord m)
        {
            string sql = @"insert into CheckRecords
(PcName,IpAddress,ClassName,HasRubbish,DrawerClean,EquipmentArranged,ChairAdjusted,KeyboardMouseDamaged,CableUnplugged,PeripheralUnplugged,ScreenMarked,
 snid,xuehao,sname,sclass,Suser,Comment,SubmitTime,
 Cdate,Csession,Crole,CgroupId,Cnormal,Caudit,CauditJson,CauditBy,CauditTime,CscoreApplied,CsubjectSid,CoperatorSid,ClinkedId,CmatchJson,Ccourse)
values
(@PcName,@Ip,@Cls,@Rub,@Drawer,@Arr,@Chair,@Km,@Cable,@Peri,@Screen,
 @Sid,@Num,@Name,@Scls,@Suser,@Comment,getdate(),
 @Cdate,@Csess,@Crole,@Gid,@Normal,@Audit,@Ajson,@Aby,@Atime,@Applied,@Subj,@Oper,@Link,@Mjson,@Ccourse);
select scope_identity() as Id;";
            SqlParameter[] ps = {
                P("@PcName", m.PcName), P("@Ip", m.IpAddress), P("@Cls", m.ClassName),
                P("@Rub", m.HasRubbish), P("@Drawer", m.DrawerClean), P("@Arr", m.EquipmentArranged), P("@Chair", m.ChairAdjusted),
                P("@Km", m.KeyboardMouseDamaged), P("@Cable", m.CableUnplugged), P("@Peri", m.PeripheralUnplugged), P("@Screen", m.ScreenMarked),
                P("@Sid", m.Snid), P("@Num", m.Xuehao), P("@Name", m.Sname), P("@Scls", m.Sclass), P("@Suser", m.Suser),
                P("@Comment", m.Comment), P("@Cdate", m.Cdate), P("@Csess", m.Csession), P("@Crole", m.Crole),
                P("@Gid", m.CgroupId), P("@Normal", m.Cnormal), P("@Audit", m.Caudit), P("@Ajson", m.CauditJson),
                P("@Aby", m.Suser), P("@Atime", DBNull.Value), P("@Applied", false),
                P("@Subj", m.CsubjectSid), P("@Oper", m.CoperatorSid), P("@Link", 0), P("@Mjson", m.CmatchJson),
                P("@Ccourse", m.Ccourse)
            };
            try
            {
                DataTable t = DbHelperSQL.Query(sql, ps).Tables[0];
                if (t.Rows.Count > 0)
                {
                    int id;
                    if (int.TryParse(t.Rows[0]["Id"].ToString(), out id)) { return id; }
                }
                return 0;
            }
            catch (SqlException ex)
            {
                // 2601/2627 = 唯一索引冲突（重复提交）
                if (ex.Number == 2601 || ex.Number == 2627) { return -1; }
                throw;
            }
        }

        /// <summary>写比对结果（一致/差异、责任学生、对侧记录）。</summary>
        public int SaveMatch(int id, string matchJson, int audit, int subjectSid, int linkedId)
        {
            string sql = "update CheckRecords set CmatchJson=@mj, Caudit=@a, CsubjectSid=@subj, ClinkedId=@link where Id=@id";
            SqlParameter[] ps = {
                P("@mj", matchJson), P("@a", audit), P("@subj", subjectSid), P("@link", linkedId), P("@id", id)
            };
            return DbHelperSQL.ExecuteSql(sql, ps);
        }

        /// <summary>保存逐项审核结果。</summary>
        public int SaveAudit(int id, string auditJson, string by, int subjectSid, int audit)
        {
            string sql = @"update CheckRecords set CauditJson=@j, CauditBy=@by, CauditTime=getdate(),
Caudit=@a, CsubjectSid=@subj where Id=@id";
            SqlParameter[] ps = {
                P("@j", auditJson), P("@by", by), P("@a", audit), P("@subj", subjectSid), P("@id", id)
            };
            return DbHelperSQL.ExecuteSql(sql, ps);
        }

        /// <summary>抢占扣分权（幂等）：只有第一次返回 1。</summary>
        public int ClaimScore(int id)
        {
            string sql = "update CheckRecords set CscoreApplied=1 where Id=@id and isnull(CscoreApplied,0)=0";
            SqlParameter[] ps = { P("@id", id) };
            return DbHelperSQL.ExecuteSql(sql, ps);
        }

        /// <summary>只把状态改成已通过，不动分数（批量处理完全一致的记录）。</summary>
        public int PassOnly(int id, string by)
        {
            string sql = "update CheckRecords set Caudit=2, CauditBy=@by, CauditTime=getdate() where Id=@id";
            SqlParameter[] ps = { P("@by", by == null ? "" : by), P("@id", id) };
            return DbHelperSQL.ExecuteSql(sql, ps);
        }

        /// <summary>反查一条记录的学生信息（学号/姓名/班级）。</summary>
        public DataTable GetStudentInfo(int sid)
        {
            string sql = "select top 1 Sid,Snum,Sname,Sgrade,Sclass from Students where Sid=@sid";
            SqlParameter[] ps = { P("@sid", sid) };
            return DbHelperSQL.Query(sql, ps).Tables[0];
        }

        /// <summary>组长当天该节次是否已提交过。</summary>
        public bool LeaderSubmitted(int operatorSid, string date, string session)
        {
            string sql = "select count(1) c from CheckRecords where CoperatorSid=@op and Cdate=@d and Csession=@s and Crole=2";
            SqlParameter[] ps = { P("@op", operatorSid), P("@d", date), P("@s", session) };
            DataTable t = DbHelperSQL.Query(sql, ps).Tables[0];
            if (t.Rows.Count == 0) { return false; }
            return Convert.ToInt32(t.Rows[0]["c"]) > 0;
        }

        /// <summary>某机位的设备台账（含首张缩略图）。</summary>
        public DataTable GetLedger(string ip)
        {
            string sql = @"select l.*,
(select top 1 Pthumb from ComputerPhoto where Lid=l.Lid and isnull(Pdeleted,0)=0 order by Pid) as FirstThumb,
(select count(1) from ComputerPhoto where Lid=l.Lid and isnull(Pdeleted,0)=0) as PhotoCount
from ComputerLedger l where l.Lip=@ip";
            SqlParameter[] ps = { P("@ip", ip) };
            return DbHelperSQL.Query(sql, ps).Tables[0];
        }

        public DataTable GetLedgerPhotos(int lid)
        {
            string sql = "select * from ComputerPhoto where Lid=@lid and isnull(Pdeleted,0)=0 order by Pid";
            SqlParameter[] ps = { P("@lid", lid) };
            return DbHelperSQL.Query(sql, ps).Tables[0];
        }

        /// <summary>单张照片（鉴权由 ashx 层做）。</summary>
        public DataTable GetPhoto(int pid)
        {
            string sql = "select * from ComputerPhoto where Pid=@pid and isnull(Pdeleted,0)=0";
            SqlParameter[] ps = { P("@pid", pid) };
            return DbHelperSQL.Query(sql, ps).Tables[0];
        }

        /// <summary>某机位台账 Id（没有返回 0）。</summary>
        public int GetLedgerId(string ip)
        {
            string sql = "select top 1 Lid from ComputerLedger where Lip=@ip";
            SqlParameter[] ps = { P("@ip", ip) };
            DataTable t = DbHelperSQL.Query(sql, ps).Tables[0];
            if (t.Rows.Count == 0) { return 0; }
            return Convert.ToInt32(t.Rows[0]["Lid"]);
        }

        /// <summary>某机位台账的首张照片与照片数（组长端「查看」用）。</summary>
        public DataTable GetLedgerFirstPhoto(string ip)
        {
            string sql = @"select top 1 p.Pid,
(select count(1) from ComputerPhoto p2 inner join ComputerLedger l2 on l2.Lid=p2.Lid
 where l2.Lip=@ip and isnull(p2.Pdeleted,0)=0) as Cnt
from ComputerPhoto p inner join ComputerLedger l on l.Lid=p.Lid
where l.Lip=@ip and isnull(p.Pdeleted,0)=0 order by p.Pid";
            SqlParameter[] ps = { P("@ip", ip) };
            return DbHelperSQL.Query(sql, ps).Tables[0];
        }

        /// <summary>本班组员（兼容 Sgroup 两种语义）。</summary>
        public DataTable GetGroupMembers(int sid, int grade, int klass, int sgroup)
        {
            string where;
            SqlParameter[] ps;
            if (sgroup >= 1000)
            {
                where = "(Sgroup=@g or Sid=@g) and Sgrade=@gr and Sclass=@cl";
                ps = new SqlParameter[] { P("@g", sgroup), P("@gr", grade), P("@cl", klass) };
            }
            else if (sgroup > 0)
            {
                where = "(Sgroup=@g or Sid=@sid) and Sgrade=@gr and Sclass=@cl";
                ps = new SqlParameter[] { P("@g", sgroup), P("@sid", sid), P("@gr", grade), P("@cl", klass) };
            }
            else
            {
                where = "(Sgroup=@sid or Sid=@sid) and Sgrade=@gr and Sclass=@cl";
                ps = new SqlParameter[] { P("@sid", sid), P("@gr", grade), P("@cl", klass) };
            }
            string sql = "select Sid,Snum,Sname,Sgroup,Sleader from Students where " + where + " order by Snum";
            DataTable t = DbHelperSQL.Query(sql, ps).Tables[0];
            // 兜底：一个都没取到（组号未维护）时，至少把组长自己放进来
            if (t.Rows.Count == 0)
            {
                string sql2 = "select Sid,Snum,Sname,Sgroup,Sleader from Students where Sid=@sid";
                t = DbHelperSQL.Query(sql2, new SqlParameter[] { P("@sid", sid) }).Tables[0];
            }
            return t;
        }

        /// <summary>台账不存在则建，存在则更新缺陷描述。</summary>
        public int SaveLedger(string ip, string machine, string issue, int status, string by)
        {
            string find = "select top 1 Lid from ComputerLedger where Lip=@ip";
            SqlParameter[] ps0 = { P("@ip", ip) };
            DataTable t = DbHelperSQL.Query(find, ps0).Tables[0];
            if (t.Rows.Count > 0)
            {
                int lid = Convert.ToInt32(t.Rows[0]["Lid"]);
                string upd = "update ComputerLedger set Lissue=@issue, Lstatus=@st, Lby=@by, Lupdated=getdate(), Lmachine=@m where Lid=@lid";
                SqlParameter[] ps = { P("@issue", issue), P("@st", status), P("@by", by), P("@m", machine), P("@lid", lid) };
                DbHelperSQL.ExecuteSql(upd, ps);
                return lid;
            }
            string ins = @"insert into ComputerLedger(Lip,Lmachine,Lissue,Lstatus,Lby,Lupdated)
values(@ip,@m,@issue,@st,@by,getdate()); select scope_identity() as Id;";
            SqlParameter[] ps2 = { P("@ip", ip), P("@m", machine), P("@issue", issue), P("@st", status), P("@by", by) };
            DataTable r = DbHelperSQL.Query(ins, ps2).Tables[0];
            if (r.Rows.Count == 0) { return 0; }
            return Convert.ToInt32(r.Rows[0]["Id"]);
        }

        public int AddPhoto(int lid, string path, string thumb, int size, string uploader)
        {
            string sql = @"insert into ComputerPhoto(Lid,Ppath,Pthumb,Psize,Puploader,Pdate,Pdeleted)
values(@lid,@p,@t,@s,@u,getdate(),0)";
            SqlParameter[] ps = { P("@lid", lid), P("@p", path), P("@t", thumb), P("@s", size), P("@u", uploader) };
            return DbHelperSQL.ExecuteSql(sql, ps);
        }

        public int DeletePhoto(int pid)
        {
            string sql = "update ComputerPhoto set Pdeleted=1 where Pid=@pid";
            SqlParameter[] ps = { P("@pid", pid) };
            return DbHelperSQL.ExecuteSql(sql, ps);
        }

        /// <summary>全班学生（按学号），供组长端建表。</summary>
        public DataTable GetClassStudents(int grade, int klass)
        {
            string sql = "select Sid,Snum,Sname,Sgroup,Sleader from Students where Sgrade=@g and Sclass=@c order by Snum";
            SqlParameter[] ps = { P("@g", grade), P("@c", klass) };
            return DbHelperSQL.Query(sql, ps).Tables[0];
        }
    }
}
