using System;

namespace LearnSite.Model
{
    /// <summary>
    /// 课前 / 课后设备检查记录（对应 CheckRecords 表）。
    /// Crole：1=学生课前，2=组长课后，3=教师补录。
    /// </summary>
    public class CheckRecord
    {
        public int Id { get; set; }
        public string PcName { get; set; }
        public string IpAddress { get; set; }
        public string ClassName { get; set; }

        // 8 个检查位：1 = 有问题
        public bool HasRubbish { get; set; }
        public bool DrawerClean { get; set; }
        public bool EquipmentArranged { get; set; }
        public bool ChairAdjusted { get; set; }
        public bool KeyboardMouseDamaged { get; set; }
        public bool CableUnplugged { get; set; }
        public bool PeripheralUnplugged { get; set; }
        public bool ScreenMarked { get; set; }

        public int Snid { get; set; }
        public string Xuehao { get; set; }
        public string Sname { get; set; }
        public string Sclass { get; set; }
        public string Suser { get; set; }
        public string Comment { get; set; }
        public string Ccourse { get; set; }

        public string Cdate { get; set; }
        public string Csession { get; set; }
        public int Crole { get; set; }
        public int CgroupId { get; set; }
        public bool Cnormal { get; set; }
        public int Caudit { get; set; }
        public string CauditJson { get; set; }
        public int CsubjectSid { get; set; }
        public int CoperatorSid { get; set; }
        public int ClinkedId { get; set; }
        public string CmatchJson { get; set; }
    }
}
