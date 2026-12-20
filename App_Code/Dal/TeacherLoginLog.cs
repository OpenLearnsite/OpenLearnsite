using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using LearnSite.DBUtility;

namespace LearnSite.DAL
{
    /// <summary>
    /// 教师账号登录日志数据访问类。
    /// </summary>
    public class TeacherLoginLog
    {
        /// <summary>
        /// 写入一条登录记录，返回新日志主键；失败由调用方兜底处理。
        /// </summary>
        public long Add(LearnSite.Model.TeacherLoginLog model)
        {
            string sql = @"INSERT INTO TeacherLoginLog
                (Hid, Hname, LoginTime, LoginIp, LoginResult, FailReason, UserAgent, Browser, OsName, DeviceType)
                VALUES
                (@Hid, @Hname, @LoginTime, @LoginIp, @LoginResult, @FailReason, @UserAgent, @Browser, @OsName, @DeviceType);
                SELECT CAST(SCOPE_IDENTITY() AS BIGINT);";
            SqlParameter[] parameters = {
                new SqlParameter("@Hid", SqlDbType.Int, 4),
                new SqlParameter("@Hname", SqlDbType.NVarChar, 50),
                new SqlParameter("@LoginTime", SqlDbType.DateTime),
                new SqlParameter("@LoginIp", SqlDbType.VarChar, 45),
                new SqlParameter("@LoginResult", SqlDbType.Bit),
                new SqlParameter("@FailReason", SqlDbType.NVarChar, 100),
                new SqlParameter("@UserAgent", SqlDbType.NVarChar, 500),
                new SqlParameter("@Browser", SqlDbType.NVarChar, 50),
                new SqlParameter("@OsName", SqlDbType.NVarChar, 50),
                new SqlParameter("@DeviceType", SqlDbType.NVarChar, 20)
            };
            parameters[0].Value = model.Hid;
            parameters[1].Value = model.Hname ?? "";
            parameters[2].Value = model.LoginTime;
            parameters[3].Value = string.IsNullOrEmpty(model.LoginIp) ? (object)DBNull.Value : model.LoginIp;
            parameters[4].Value = model.LoginResult;
            parameters[5].Value = string.IsNullOrEmpty(model.FailReason) ? (object)DBNull.Value : model.FailReason;
            parameters[6].Value = string.IsNullOrEmpty(model.UserAgent) ? (object)DBNull.Value : model.UserAgent;
            parameters[7].Value = string.IsNullOrEmpty(model.Browser) ? (object)DBNull.Value : model.Browser;
            parameters[8].Value = string.IsNullOrEmpty(model.OsName) ? (object)DBNull.Value : model.OsName;
            parameters[9].Value = string.IsNullOrEmpty(model.DeviceType) ? (object)DBNull.Value : model.DeviceType;

            object obj = DbHelperSQL.GetSingle(sql, parameters);
            if (obj == null || obj == DBNull.Value)
                return 0;
            return Convert.ToInt64(obj);
        }

        /// <summary>
        /// 按登录名解析教师主键，用于把密码错误等失败记录归到对应账号；查不到返回 0。
        /// </summary>
        public int GetTeacherIdByName(string hname)
        {
            if (string.IsNullOrWhiteSpace(hname)) return 0;
            SqlParameter[] parameters = {
                new SqlParameter("@Hname", SqlDbType.NVarChar, 50)
            };
            parameters[0].Value = hname.Trim();
            object obj = DbHelperSQL.GetSingle("SELECT TOP 1 Hid FROM Teacher WHERE Hname = @Hname", parameters);
            if (obj == null || obj == DBNull.Value) return 0;
            int hid;
            return int.TryParse(obj.ToString(), out hid) ? hid : 0;
        }

        /// <summary>
        /// 退出登录时回填退出时间与在线时长（仅首次回填）。
        /// </summary>
        public int MarkLogout(long logId, DateTime logoutTime)
        {
            string sql = @"UPDATE TeacherLoginLog
                SET LogoutTime = @LogoutTime,
                    DurationSeconds = CASE WHEN @LogoutTime >= LoginTime THEN DATEDIFF(SECOND, LoginTime, @LogoutTime) ELSE 0 END
                WHERE LogId = @LogId AND LogoutTime IS NULL";
            SqlParameter[] parameters = {
                new SqlParameter("@LogoutTime", SqlDbType.DateTime),
                new SqlParameter("@LogId", SqlDbType.BigInt)
            };
            parameters[0].Value = logoutTime;
            parameters[1].Value = logId;
            return DbHelperSQL.ExecuteSql(sql, parameters);
        }

        /// <summary>
        /// 读取指定教师最近的登录日志（含成功与失败记录）。
        /// </summary>
        public List<LearnSite.Model.TeacherLoginLog> GetRecent(int hid, int topN)
        {
            if (hid <= 0) return new List<LearnSite.Model.TeacherLoginLog>();
            if (topN <= 0) topN = 20;
            if (topN > 100) topN = 100;

            string sql = @"SELECT TOP (@TopN)
                LogId, Hid, Hname, LoginTime, LoginIp, LoginResult, FailReason,
                UserAgent, Browser, OsName, DeviceType, LogoutTime, DurationSeconds
                FROM TeacherLoginLog
                WHERE Hid = @Hid
                ORDER BY LoginTime DESC, LogId DESC";
            SqlParameter[] parameters = {
                new SqlParameter("@TopN", SqlDbType.Int, 4),
                new SqlParameter("@Hid", SqlDbType.Int, 4)
            };
            parameters[0].Value = topN;
            parameters[1].Value = hid;

            List<LearnSite.Model.TeacherLoginLog> list = new List<LearnSite.Model.TeacherLoginLog>();
            DataSet ds = DbHelperSQL.Query(sql, parameters);
            if (ds == null || ds.Tables.Count == 0) return list;

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                LearnSite.Model.TeacherLoginLog model = new LearnSite.Model.TeacherLoginLog();
                model.LogId = row["LogId"] == DBNull.Value ? 0 : Convert.ToInt64(row["LogId"]);
                model.Hid = row["Hid"] == DBNull.Value ? 0 : Convert.ToInt32(row["Hid"]);
                model.Hname = row["Hname"] == DBNull.Value ? "" : row["Hname"].ToString();
                model.LoginTime = row["LoginTime"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(row["LoginTime"]);
                model.LoginIp = row["LoginIp"] == DBNull.Value ? "" : row["LoginIp"].ToString();
                model.LoginResult = row["LoginResult"] != DBNull.Value && Convert.ToBoolean(row["LoginResult"]);
                model.FailReason = row["FailReason"] == DBNull.Value ? "" : row["FailReason"].ToString();
                model.UserAgent = row["UserAgent"] == DBNull.Value ? "" : row["UserAgent"].ToString();
                model.Browser = row["Browser"] == DBNull.Value ? "" : row["Browser"].ToString();
                model.OsName = row["OsName"] == DBNull.Value ? "" : row["OsName"].ToString();
                model.DeviceType = row["DeviceType"] == DBNull.Value ? "" : row["DeviceType"].ToString();
                model.LogoutTime = row["LogoutTime"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["LogoutTime"]);
                model.DurationSeconds = row["DurationSeconds"] == DBNull.Value ? (int?)null : Convert.ToInt32(row["DurationSeconds"]);
                list.Add(model);
            }
            return list;
        }

        /// <summary>
        /// 分页读取指定教师的登录日志，返回总条数。
        /// </summary>
        public List<LearnSite.Model.TeacherLoginLog> GetPagedByHid(int hid, int pageIndex, int pageSize, out int total)
        {
            total = 0;
            List<LearnSite.Model.TeacherLoginLog> list = new List<LearnSite.Model.TeacherLoginLog>();
            if (hid <= 0) return list;
            if (pageIndex < 1) pageIndex = 1;
            if (pageSize <= 0) pageSize = 20;
            if (pageSize > 100) pageSize = 100;

            SqlParameter[] countParameters = {
                new SqlParameter("@Hid", SqlDbType.Int, 4)
            };
            countParameters[0].Value = hid;
            object countObj = DbHelperSQL.GetSingle("SELECT COUNT(1) FROM TeacherLoginLog WHERE Hid = @Hid", countParameters);
            if (countObj != null && countObj != DBNull.Value)
                int.TryParse(countObj.ToString(), out total);
            if (total <= 0) return list;

            int startRow = (pageIndex - 1) * pageSize + 1;
            int endRow = pageIndex * pageSize;
            string sql = @"SELECT LogId, Hid, Hname, LoginTime, LoginIp, LoginResult, FailReason,
                UserAgent, Browser, OsName, DeviceType, LogoutTime, DurationSeconds
                FROM (
                    SELECT LogId, Hid, Hname, LoginTime, LoginIp, LoginResult, FailReason,
                        UserAgent, Browser, OsName, DeviceType, LogoutTime, DurationSeconds,
                        ROW_NUMBER() OVER (ORDER BY LoginTime DESC, LogId DESC) AS RowNum
                    FROM TeacherLoginLog
                    WHERE Hid = @Hid
                ) T
                WHERE RowNum BETWEEN @StartRow AND @EndRow
                ORDER BY RowNum";
            SqlParameter[] parameters = {
                new SqlParameter("@Hid", SqlDbType.Int, 4),
                new SqlParameter("@StartRow", SqlDbType.Int, 4),
                new SqlParameter("@EndRow", SqlDbType.Int, 4)
            };
            parameters[0].Value = hid;
            parameters[1].Value = startRow;
            parameters[2].Value = endRow;

            DataSet ds = DbHelperSQL.Query(sql, parameters);
            if (ds == null || ds.Tables.Count == 0) return list;
            foreach (DataRow row in ds.Tables[0].Rows)
            {
                LearnSite.Model.TeacherLoginLog model = new LearnSite.Model.TeacherLoginLog();
                model.LogId = row["LogId"] == DBNull.Value ? 0 : Convert.ToInt64(row["LogId"]);
                model.Hid = row["Hid"] == DBNull.Value ? 0 : Convert.ToInt32(row["Hid"]);
                model.Hname = row["Hname"] == DBNull.Value ? "" : row["Hname"].ToString();
                model.LoginTime = row["LoginTime"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(row["LoginTime"]);
                model.LoginIp = row["LoginIp"] == DBNull.Value ? "" : row["LoginIp"].ToString();
                model.LoginResult = row["LoginResult"] != DBNull.Value && Convert.ToBoolean(row["LoginResult"]);
                model.FailReason = row["FailReason"] == DBNull.Value ? "" : row["FailReason"].ToString();
                model.UserAgent = row["UserAgent"] == DBNull.Value ? "" : row["UserAgent"].ToString();
                model.Browser = row["Browser"] == DBNull.Value ? "" : row["Browser"].ToString();
                model.OsName = row["OsName"] == DBNull.Value ? "" : row["OsName"].ToString();
                model.DeviceType = row["DeviceType"] == DBNull.Value ? "" : row["DeviceType"].ToString();
                model.LogoutTime = row["LogoutTime"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["LogoutTime"]);
                model.DurationSeconds = row["DurationSeconds"] == DBNull.Value ? (int?)null : Convert.ToInt32(row["DurationSeconds"]);
                list.Add(model);
            }
            return list;
        }
    }
}
