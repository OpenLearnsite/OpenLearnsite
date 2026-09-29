using System;
namespace LearnSite.Model
{
    /// <summary>
    /// 学生AI对话管控状态（按学生一条，跨天全局）。Status: 0=normal 1=warned 2=blocked
    /// </summary>
    [Serializable]
    public class AIChatGuard
    {
        public int Id { get; set; }
        public int Sid { get; set; }
        public string Snum { get; set; }
        public string Sname { get; set; }
        public int Sgrade { get; set; }
        public int Sclass { get; set; }
        public int Status { get; set; }
        public DateTime? WarnedAt { get; set; }
        public DateTime? BlockedAt { get; set; }
        public DateTime? AutoRecoverAt { get; set; }
        public int ManualBlock { get; set; }
        public string Reason { get; set; }
        public int FloodCount { get; set; }
        public DateTime? FloodWindowStart { get; set; }
        public DateTime UpdateTime { get; set; }
    }
}