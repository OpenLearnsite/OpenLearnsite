using System;

namespace LearnSite.Model
{
    /// <summary>
    /// CourseKB:学案-知识库绑定实体类
    /// </summary>
    [Serializable]
    public class CourseKB
    {
        public CourseKB()
        {}

        #region Model
        private int _id;
        private int _cid;
        private string _kbpath;
        private DateTime _createtime;

        public int Id
        {
            set { _id = value; }
            get { return _id; }
        }

        /// <summary>
        /// 学案ID
        /// </summary>
        public int Cid
        {
            set { _cid = value; }
            get { return _cid; }
        }

        /// <summary>
        /// 知识库文件相对路径（如：三上/第1课.md）
        /// </summary>
        public string KbPath
        {
            set { _kbpath = value; }
            get { return _kbpath; }
        }

        /// <summary>
        /// 绑定时间
        /// </summary>
        public DateTime CreateTime
        {
            set { _createtime = value; }
            get { return _createtime; }
        }
        #endregion Model
    }
}
