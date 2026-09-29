using System;
namespace LearnSite.Model
{
    /// <summary>
    /// 学生AI对话记录（按学生+天一条，当天多轮持续追加）
    /// </summary>
    [Serializable]
    public class AIChatLog
    {
        public int Id { get; set; }
        public int Sid { get; set; }
        public string Snum { get; set; }
        public string Sname { get; set; }
        public int Sgrade { get; set; }
        public int Sclass { get; set; }
        public int Cid { get; set; }
        public DateTime LogDate { get; set; }
        public string Content { get; set; }
        public int MsgCount { get; set; }
        public int RiskScore { get; set; }
        public string RiskEvents { get; set; }
        public DateTime CreateTime { get; set; }
        public DateTime UpdateTime { get; set; }
    }
}