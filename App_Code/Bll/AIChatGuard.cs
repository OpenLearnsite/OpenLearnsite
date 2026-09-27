using System;
using System.Collections.Generic;
using LearnSite.Model;
namespace LearnSite.BLL
{
    /// <summary>
    /// AIChatGuard 业务类（学生AI对话管控状态）
    /// </summary>
    public partial class AIChatGuard
    {
        private readonly LearnSite.DAL.AIChatGuard dal = new LearnSite.DAL.AIChatGuard();
        public AIChatGuard()
        { }

        public LearnSite.Model.AIChatGuard GetBySid(int sid)
        {
            return dal.GetBySid(sid);
        }

        public void EnsureExists(LearnSite.Model.AIChatGuard model)
        {
            dal.EnsureExists(model);
        }

        public void SetStatus(int sid, int status, string reason, int manualBlock, DateTime? warnedAt, DateTime? blockedAt, DateTime? autoRecoverAt)
        {
            dal.SetStatus(sid, status, reason, manualBlock, warnedAt, blockedAt, autoRecoverAt);
        }

        public void UpdateFlood(int sid, int floodCount, DateTime? floodWindowStart)
        {
            dal.UpdateFlood(sid, floodCount, floodWindowStart);
        }

        /// <summary>批量断开/恢复（教师操作，手动）</summary>
        public int BatchSetStatus(int[] sids, int status, string reason)
        {
            return dal.BatchSetStatus(sids, status, 1, reason);
        }
    }
}