using System;
namespace LearnSite.Model
{
	/// <summary>
	/// GaugeTask:环节评价配置实体类
	/// 用 ListMenu.Lid 做关联键，因此一张表即可覆盖全部环节类型（活动/讨论/填表/积木/Python/流程图/脑图/表格/网页…）
	/// </summary>
	[Serializable]
	public partial class GaugeTask
	{
		public GaugeTask()
		{}
		#region Model
		private int _tid;
		private int? _thid;
		private int? _tterm;
		private int? _tcid;
		private int? _tlid;
		private int? _tmid;
		private int? _tltype;
		private bool? _tself;
		private int? _tselfgid;
		private string _tselfitems;
		private bool? _tpeer;
		private int? _tpeergid;
		private string _tpeeritems;
		private DateTime? _tdate;

		/// <summary>
		/// 
		/// </summary>
		public int Tid
		{
			set{ _tid=value;}
			get{return _tid;}
		}
		/// <summary>
		/// 教师
		/// </summary>
		public int? Thid
		{
			set{ _thid=value;}
			get{return _thid;}
		}
		/// <summary>
		/// 学期
		/// </summary>
		public int? Tterm
		{
			set{ _tterm=value;}
			get{return _tterm;}
		}
		/// <summary>
		/// 学案 Cid
		/// </summary>
		public int? Tcid
		{
			set{ _tcid=value;}
			get{return _tcid;}
		}
		/// <summary>
		/// ListMenu.Lid，关联键
		/// </summary>
		public int? Tlid
		{
			set{ _tlid=value;}
			get{return _tlid;}
		}
		/// <summary>
		/// 环节内容 id（ListMenu.Lxid）
		/// </summary>
		public int? Tmid
		{
			set{ _tmid=value;}
			get{return _tmid;}
		}
		/// <summary>
		/// 环节类型，用于量规自动匹配
		/// </summary>
		public int? Tltype
		{
			set{ _tltype=value;}
			get{return _tltype;}
		}
		/// <summary>
		/// 学生自评开关（默认关）
		/// </summary>
		public bool? Tself
		{
			set{ _tself=value;}
			get{return _tself;}
		}
		/// <summary>
		/// 自评引用的量规 Gid（0=不用模板，走 TselfItems）
		/// </summary>
		public int? TselfGid
		{
			set{ _tselfgid=value;}
			get{return _tselfgid;}
		}
		/// <summary>
		/// 自评自定义单项：一行一条描述（不写回量规库）
		/// </summary>
		public string TselfItems
		{
			set{ _tselfitems=value;}
			get{return _tselfitems;}
		}
		/// <summary>
		/// 组内互评开关（默认关）
		/// </summary>
		public bool? Tpeer
		{
			set{ _tpeer=value;}
			get{return _tpeer;}
		}
		/// <summary>
		/// 互评引用的量规 Gid（0=不用模板）
		/// </summary>
		public int? TpeerGid
		{
			set{ _tpeergid=value;}
			get{return _tpeergid;}
		}
		/// <summary>
		/// 互评自定义单项：一行一条描述
		/// </summary>
		public string TpeerItems
		{
			set{ _tpeeritems=value;}
			get{return _tpeeritems;}
		}
		/// <summary>
		/// 
		/// </summary>
		public DateTime? Tdate
		{
			set{ _tdate=value;}
			get{return _tdate;}
		}
		#endregion Model

	}
}
