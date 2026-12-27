using System;

namespace LearnSite.Model
{
    /// <summary>
    /// QfTask:数据收集表任务实体类（一个学案可有多个收集表）
    /// </summary>
    [Serializable]
    public class QfTask
    {
        public QfTask()
        {}

        #region Model
        private int _qid;
        private string _qtitle;
        private int _qcid;
        private string _qschema;
        private int _qowner;
        private int _qpublish;
        private DateTime _qdate;
        private int _qaswork;
        private int _qfull;
        private int _qcollab;
        private int _qallowedit;

        /// <summary>
        /// 收集表ID（自增，对外即 qid）
        /// </summary>
        public int Qid
        {
            set { _qid = value; }
            get { return _qid; }
        }

        /// <summary>
        /// 收集表标题
        /// </summary>
        public string Qtitle
        {
            set { _qtitle = value; }
            get { return _qtitle; }
        }

        /// <summary>
        /// 绑定学案ID（0 表示未绑定，可独立使用）
        /// </summary>
        public int Qcid
        {
            set { _qcid = value; }
            get { return _qcid; }
        }

        /// <summary>
        /// 字段声明文本（每行“键|显示名”），为空表示按提交数据自动推断
        /// </summary>
        public string Qschema
        {
            set { _qschema = value; }
            get { return _qschema; }
        }

        /// <summary>
        /// 创建老师 Hid（越权校验用）
        /// </summary>
        public int Qowner
        {
            set { _qowner = value; }
            get { return _qowner; }
        }

        /// <summary>
        /// 收集状态：0=开放收集 1=停止收集
        /// </summary>
        public int Qpublish
        {
            set { _qpublish = value; }
            get { return _qpublish; }
        }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime Qdate
        {
            set { _qdate = value; }
            get { return _qdate; }
        }

        /// <summary>
        /// 这张表算不算「本学案的一件作品」（计入课堂评价）：0=不算 1=算
        /// </summary>
        public int Qaswork
        {
            set { _qaswork = value; }
            get { return _qaswork; }
        }

        /// <summary>
        /// 这张表的标准满分（老师填写；支架 JSON 通常只有得分没有满分）
        /// </summary>
        public int Qfull
        {
            set { _qfull = value; }
            get { return _qfull; }
        }

        /// <summary>
        /// 小组协作开关：0=个人填写，1=同组学生共同编辑网页填空框并共享一份提交
        /// </summary>
        public int Qcollab
        {
            set { _qcollab = value; }
            get { return _qcollab; }
        }

        /// <summary>
        /// 小组协作时的「允许他人编辑」开关：0=他人不能修改或删除自己先添加的内容，1=允许
        /// 仅在 Qcollab=1 时生效
        /// </summary>
        public int Qallowedit
        {
            set { _qallowedit = value; }
            get { return _qallowedit; }
        }
        #endregion Model
    }
}