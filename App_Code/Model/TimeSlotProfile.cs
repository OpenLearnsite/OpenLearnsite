using System;

namespace LearnSite.Model
{
    /// <summary>
    /// 作息表档案（学段）：小学/初中/高中等，用年级区间对应班级
    /// </summary>
    public class TimeSlotProfile
    {
        private int _profileID;
        private string _profileName;
        private int _gradeFrom;
        private int _gradeTo;
        private int _displayOrder;

        public int ProfileID
        {
            get { return _profileID; }
            set { _profileID = value; }
        }

        public string ProfileName
        {
            get { return _profileName; }
            set { _profileName = value; }
        }

        public int GradeFrom
        {
            get { return _gradeFrom; }
            set { _gradeFrom = value; }
        }

        public int GradeTo
        {
            get { return _gradeTo; }
            set { _gradeTo = value; }
        }

        public int DisplayOrder
        {
            get { return _displayOrder; }
            set { _displayOrder = value; }
        }
    }
}
