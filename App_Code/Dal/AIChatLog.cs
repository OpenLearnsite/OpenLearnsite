using System;
using System.Data;
using System.Text;
using System.Data.SqlClient;
using LearnSite.DBUtility;

namespace LearnSite.DAL
{
    /// <summary>
    /// 数据访问类:AIChatLog（学生AI对话记录）
    /// </summary>
    public partial class AIChatLog
    {
        public AIChatLog()
        {}

        /// <summary>
        /// 把一段新对话追加进某学生当天记录；当天无记录则新建一行（同一天同一学生仅一条）。
        /// riskEventsAppend 形如 ",{json}"（含前置逗号的JSON片段），用于累积风险事件。
        /// </summary>
        public bool Append(int sid, string snum, string sname, int sgrade, int sclass, int cid,
                            DateTime logDate, string appendText, int msgDelta, int riskScore, string riskEventsAppend)
        {
            if (appendText == null) appendText = "";
            if (riskEventsAppend == null) riskEventsAppend = "";

            StringBuilder up = new StringBuilder();
            up.Append("UPDATE AIChatLog SET Content=Content+@append, MsgCount=MsgCount+@delta, Cid=@cid, ");
            up.Append("RiskScore=RiskScore+@risk, UpdateTime=GETDATE(), ");
            up.Append("RiskEvents=CASE WHEN LEN(@rAppend)=0 THEN RiskEvents ");
            up.Append("WHEN LEN(RiskEvents)=0 THEN STUFF(@rAppend,1,1,'') ELSE RiskEvents+@rAppend END ");
            up.Append("WHERE Sid=@sid AND LogDate=@logDate");
            SqlParameter[] upParams = {
                new SqlParameter("@append", SqlDbType.NVarChar, -1),
                new SqlParameter("@delta", SqlDbType.Int, 4),
                new SqlParameter("@cid", SqlDbType.Int, 4),
                new SqlParameter("@risk", SqlDbType.Int, 4),
                new SqlParameter("@rAppend", SqlDbType.NVarChar, -1),
                new SqlParameter("@sid", SqlDbType.Int, 4),
                new SqlParameter("@logDate", SqlDbType.DateTime)
            };
            upParams[0].Value = appendText;
            upParams[1].Value = msgDelta;
            upParams[2].Value = cid;
            upParams[3].Value = riskScore;
            upParams[4].Value = riskEventsAppend;
            upParams[5].Value = sid;
            upParams[6].Value = logDate;
            int upRows = DbHelperSQL.ExecuteSql(up.ToString(), upParams);
            if (upRows > 0)
                return true;

            // 当天无记录：新建（并发唯一冲突由约束兜底）
            StringBuilder ins = new StringBuilder();
            ins.Append("INSERT INTO AIChatLog(Sid,Snum,Sname,Sgrade,Sclass,Cid,LogDate,Content,MsgCount,RiskScore,RiskEvents) ");
            ins.Append("VALUES(@sid,@snum,@sname,@sgrade,@sclass,@cid,@logDate,@append,@delta,@risk,@riskEvent)");
            SqlParameter[] insParams = {
                new SqlParameter("@sid", SqlDbType.Int, 4),
                new SqlParameter("@snum", SqlDbType.NVarChar, 50),
                new SqlParameter("@sname", SqlDbType.NVarChar, 50),
                new SqlParameter("@sgrade", SqlDbType.Int, 4),
                new SqlParameter("@sclass", SqlDbType.Int, 4),
                new SqlParameter("@cid", SqlDbType.Int, 4),
                new SqlParameter("@logDate", SqlDbType.DateTime),
                new SqlParameter("@append", SqlDbType.NVarChar, -1),
                new SqlParameter("@delta", SqlDbType.Int, 4),
                new SqlParameter("@risk", SqlDbType.Int, 4),
                new SqlParameter("@riskEvent", SqlDbType.NVarChar, -1)
            };
            insParams[0].Value = sid;
            insParams[1].Value = snum == null ? "" : snum;
            insParams[2].Value = sname == null ? "" : sname;
            insParams[3].Value = sgrade;
            insParams[4].Value = sclass;
            insParams[5].Value = cid;
            insParams[6].Value = logDate;
            insParams[7].Value = appendText;
            insParams[8].Value = msgDelta;
            insParams[9].Value = riskScore;
            insParams[10].Value = riskEventsAppend.Length > 0 ? riskEventsAppend.Substring(1) : "";
            try
            {
                return DbHelperSQL.ExecuteSql(ins.ToString(), insParams) > 0;
            }
            catch
            {
                // 并发插入冲突：忽略（数据已在另一事务写入）
                return false;
            }
        }

        /// <summary>按条件查询记录列表</summary>
        public DataSet GetList(string strWhere)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select Id,Sid,Snum,Sname,Sgrade,Sclass,Cid,LogDate,Content,MsgCount,RiskScore,RiskEvents,CreateTime,UpdateTime ");
            strSql.Append(" FROM AIChatLog ");
            if (!string.IsNullOrEmpty(strWhere))
            {
                strSql.Append(" where " + strWhere);
            }
            strSql.Append(" order by LogDate desc, Sgrade, Sclass, Snum ");
            return DbHelperSQL.Query(strSql.ToString());
        }

        /// <summary>DataRow 转实体</summary>
        public LearnSite.Model.AIChatLog DataRowToModel(DataRow row)
        {
            LearnSite.Model.AIChatLog model = new LearnSite.Model.AIChatLog();
            if (row == null) return model;
            if (row["Id"] != null && row["Id"].ToString() != "") model.Id = int.Parse(row["Id"].ToString());
            if (row["Sid"] != null && row["Sid"].ToString() != "") model.Sid = int.Parse(row["Sid"].ToString());
            if (row["Snum"] != null) model.Snum = row["Snum"].ToString();
            if (row["Sname"] != null) model.Sname = row["Sname"].ToString();
            if (row["Sgrade"] != null && row["Sgrade"].ToString() != "") model.Sgrade = int.Parse(row["Sgrade"].ToString());
            if (row["Sclass"] != null && row["Sclass"].ToString() != "") model.Sclass = int.Parse(row["Sclass"].ToString());
            if (row["Cid"] != null && row["Cid"].ToString() != "") model.Cid = int.Parse(row["Cid"].ToString());
            if (row["LogDate"] != null && row["LogDate"].ToString() != "") model.LogDate = (DateTime)row["LogDate"];
            if (row["Content"] != null) model.Content = row["Content"].ToString();
            if (row["MsgCount"] != null && row["MsgCount"].ToString() != "") model.MsgCount = int.Parse(row["MsgCount"].ToString());
            if (row["RiskScore"] != null && row["RiskScore"].ToString() != "") model.RiskScore = int.Parse(row["RiskScore"].ToString());
            if (row["RiskEvents"] != null) model.RiskEvents = row["RiskEvents"].ToString();
            if (row["CreateTime"] != null && row["CreateTime"].ToString() != "") model.CreateTime = (DateTime)row["CreateTime"];
            if (row["UpdateTime"] != null && row["UpdateTime"].ToString() != "") model.UpdateTime = (DateTime)row["UpdateTime"];
            return model;
        }

        /// <summary>DataTable 转实体列表</summary>
        public System.Collections.Generic.List<LearnSite.Model.AIChatLog> DataTableToList(DataTable dt)
        {
            System.Collections.Generic.List<LearnSite.Model.AIChatLog> list = new System.Collections.Generic.List<LearnSite.Model.AIChatLog>();
            foreach (DataRow r in dt.Rows)
            {
                list.Add(DataRowToModel(r));
            }
            return list;
        }
    }
}