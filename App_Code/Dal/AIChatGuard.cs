using System;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using LearnSite.DBUtility;

namespace LearnSite.DAL
{
    /// <summary>
    /// 数据访问类:AIChatGuard（学生AI对话管控状态）
    /// </summary>
    public partial class AIChatGuard
    {
        public AIChatGuard()
        {}

        /// <summary>按学生ID获取管控状态；不存在返回 null</summary>
        public LearnSite.Model.AIChatGuard GetBySid(int sid)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select top 1 Id,Sid,Snum,Sname,Sgrade,Sclass,Status,WarnedAt,BlockedAt,AutoRecoverAt,ManualBlock,Reason,FloodCount,FloodWindowStart,UpdateTime ");
            strSql.Append(" from AIChatGuard where Sid=@sid");
            SqlParameter[] parameters = { new SqlParameter("@sid", SqlDbType.Int, 4) };
            parameters[0].Value = sid;
            DataSet ds = DbHelperSQL.Query(strSql.ToString(), parameters);
            if (ds.Tables[0].Rows.Count > 0)
                return DataRowToModel(ds.Tables[0].Rows[0]);
            return null;
        }

        /// <summary>不存在时插入一行基础状态（status=normal），保证后续可 UPDATE 追加</summary>
        public void EnsureExists(LearnSite.Model.AIChatGuard model)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("if not exists(select 1 from AIChatGuard where Sid=@sid) ");
            strSql.Append("insert into AIChatGuard(Sid,Snum,Sname,Sgrade,Sclass,Status) ");
            strSql.Append("values(@sid,@snum,@sname,@sgrade,@sclass,0)");
            SqlParameter[] parameters = {
                new SqlParameter("@sid", SqlDbType.Int, 4),
                new SqlParameter("@snum", SqlDbType.NVarChar, 50),
                new SqlParameter("@sname", SqlDbType.NVarChar, 50),
                new SqlParameter("@sgrade", SqlDbType.Int, 4),
                new SqlParameter("@sclass", SqlDbType.Int, 4)
            };
            parameters[0].Value = model.Sid;
            parameters[1].Value = model.Snum == null ? "" : model.Snum;
            parameters[2].Value = model.Sname == null ? "" : model.Sname;
            parameters[3].Value = model.Sgrade;
            parameters[4].Value = model.Sclass;
            DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
        }

        /// <summary>设置状态（提醒/断开/恢复均走此方法）</summary>
        public void SetStatus(int sid, int status, string reason, int manualBlock, DateTime? warnedAt, DateTime? blockedAt, DateTime? autoRecoverAt)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update AIChatGuard set Status=@status, Reason=@reason, ManualBlock=@manualBlock, ");
            strSql.Append("WarnedAt=@warnedAt, BlockedAt=@blockedAt, AutoRecoverAt=@autoRecover, UpdateTime=GETDATE() ");
            strSql.Append("where Sid=@sid");
            SqlParameter[] parameters = {
                new SqlParameter("@status", SqlDbType.Int, 4),
                new SqlParameter("@reason", SqlDbType.NVarChar, 400),
                new SqlParameter("@manualBlock", SqlDbType.Int, 4),
                new SqlParameter("@warnedAt", SqlDbType.DateTime),
                new SqlParameter("@blockedAt", SqlDbType.DateTime),
                new SqlParameter("@autoRecover", SqlDbType.DateTime),
                new SqlParameter("@sid", SqlDbType.Int, 4)
            };
            parameters[0].Value = status;
            parameters[1].Value = reason == null ? "" : reason;
            parameters[2].Value = manualBlock;
            parameters[3].Value = warnedAt.HasValue ? (object)warnedAt.Value : DBNull.Value;
            parameters[4].Value = blockedAt.HasValue ? (object)blockedAt.Value : DBNull.Value;
            parameters[5].Value = autoRecoverAt.HasValue ? (object)autoRecoverAt.Value : DBNull.Value;
            parameters[6].Value = sid;
            DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
        }

        /// <summary>更新刷屏计数的滑动窗口</summary>
        public void UpdateFlood(int sid, int floodCount, DateTime? floodWindowStart)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update AIChatGuard set FloodCount=@count, FloodWindowStart=@start, UpdateTime=GETDATE() where Sid=@sid");
            SqlParameter[] parameters = {
                new SqlParameter("@count", SqlDbType.Int, 4),
                new SqlParameter("@start", SqlDbType.DateTime),
                new SqlParameter("@sid", SqlDbType.Int, 4)
            };
            parameters[0].Value = floodCount;
            parameters[1].Value = floodWindowStart.HasValue ? (object)floodWindowStart.Value : DBNull.Value;
            parameters[2].Value = sid;
            DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
        }

        /// <summary>对多个学生批量设置状态（教师主动断开/恢复）</summary>
        public int BatchSetStatus(int[] sids, int status, int manualBlock, string reason)
        {
            if (sids == null || sids.Length == 0) return 0;
            StringBuilder strSql = new StringBuilder();
            strSql.Append("update AIChatGuard set Status=@status, Reason=@reason, ManualBlock=@manualBlock, ");
            strSql.Append("AutoRecoverAt=NULL, UpdateTime=GETDATE() where Sid in (");
            SqlParameter[] parameters = new SqlParameter[sids.Length + 3];
            parameters[0] = new SqlParameter("@status", SqlDbType.Int, 4);
            parameters[1] = new SqlParameter("@reason", SqlDbType.NVarChar, 400);
            parameters[2] = new SqlParameter("@manualBlock", SqlDbType.Int, 4);
            parameters[0].Value = status;
            parameters[1].Value = reason == null ? "" : reason;
            parameters[2].Value = manualBlock;
            for (int i = 0; i < sids.Length; i++)
            {
                if (i > 0) strSql.Append(",");
                strSql.Append("@sid" + i.ToString());
                parameters[i + 3] = new SqlParameter("@sid" + i.ToString(), SqlDbType.Int, 4);
                parameters[i + 3].Value = sids[i];
            }
            strSql.Append(")");
            return DbHelperSQL.ExecuteSql(strSql.ToString(), parameters);
        }

        /// <summary>DataRow 转实体</summary>
        public LearnSite.Model.AIChatGuard DataRowToModel(DataRow row)
        {
            LearnSite.Model.AIChatGuard model = new LearnSite.Model.AIChatGuard();
            if (row == null) return model;
            if (row["Id"] != null && row["Id"].ToString() != "") model.Id = int.Parse(row["Id"].ToString());
            if (row["Sid"] != null && row["Sid"].ToString() != "") model.Sid = int.Parse(row["Sid"].ToString());
            if (row["Snum"] != null) model.Snum = row["Snum"].ToString();
            if (row["Sname"] != null) model.Sname = row["Sname"].ToString();
            if (row["Sgrade"] != null && row["Sgrade"].ToString() != "") model.Sgrade = int.Parse(row["Sgrade"].ToString());
            if (row["Sclass"] != null && row["Sclass"].ToString() != "") model.Sclass = int.Parse(row["Sclass"].ToString());
            if (row["Status"] != null && row["Status"].ToString() != "") model.Status = int.Parse(row["Status"].ToString());
            if (row["WarnedAt"] != null && row["WarnedAt"].ToString() != "") model.WarnedAt = (DateTime)row["WarnedAt"];
            if (row["BlockedAt"] != null && row["BlockedAt"].ToString() != "") model.BlockedAt = (DateTime)row["BlockedAt"];
            if (row["AutoRecoverAt"] != null && row["AutoRecoverAt"].ToString() != "") model.AutoRecoverAt = (DateTime)row["AutoRecoverAt"];
            if (row["ManualBlock"] != null && row["ManualBlock"].ToString() != "") model.ManualBlock = int.Parse(row["ManualBlock"].ToString());
            if (row["Reason"] != null) model.Reason = row["Reason"].ToString();
            if (row["FloodCount"] != null && row["FloodCount"].ToString() != "") model.FloodCount = int.Parse(row["FloodCount"].ToString());
            if (row["FloodWindowStart"] != null && row["FloodWindowStart"].ToString() != "") model.FloodWindowStart = (DateTime)row["FloodWindowStart"];
            if (row["UpdateTime"] != null && row["UpdateTime"].ToString() != "") model.UpdateTime = (DateTime)row["UpdateTime"];
            return model;
        }
    }
}