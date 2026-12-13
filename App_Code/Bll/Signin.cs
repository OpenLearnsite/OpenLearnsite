using System;
using System.Data;
using System.Collections.Generic;
using System.Text;
using LearnSite.Model;
using System.Collections;
namespace LearnSite.BLL
{
	/// <summary>
	/// 业务逻辑类Signin 的摘要说明。
	/// </summary>
	public class Signin
	{
		private readonly LearnSite.DAL.Signin dal=new LearnSite.DAL.Signin();
		public Signin()
		{}
		#region  成员方法

		/// <summary>
		/// 得到最大ID
		/// </summary>
		public int GetMaxId()
		{
			return dal.GetMaxId();
		}

		/// <summary>
		/// 是否存在该记录
		/// </summary>
		public bool Exists(int Qid)
		{
			return dal.Exists(Qid);
		}

		/// <summary>
		/// 增加一条数据
		/// </summary>
		public int  Add(LearnSite.Model.Signin model)
		{
			return dal.Add(model);
		}

		/// <summary>
		/// 更新一条数据
		/// </summary>
		public void Update(LearnSite.Model.Signin model)
		{
			dal.Update(model);
		}
                /// <summary>
        /// 更新该学号今天的作品数量
        /// </summary>
        /// <param name="Qnum"></param>
        /// <param name="Qwork"></param>
        public void UpdateQwork(int Qsid, int Wcid)
        {
            dal.UpdateQwork(Qsid,Wcid);
        }

        /// <summary>数据收集提交后更新今天签到行的作品计数（供 start.aspx 统计/上色）</summary>
        public void UpdateQworkByQf(int Qsid, int Qfid)
        {
            dal.UpdateQworkByQf(Qsid, Qfid);
        }
                /// <summary>
        /// 更新一条数据（给学生学习表现评分）
        /// </summary>
        public void UpdateAttitude(int Qid, int Qattitude, string Qnote, int Qcid)
        {
            dal.UpdateAttitude(Qid, Qattitude, Qnote,Qcid);
        }

		/// <summary>
		/// 删除一条数据
		/// </summary>
		public void Delete(int Qid)
		{

			dal.Delete(Qid);
		}

        /// <summary>
        /// 清除几年前的签到记录
        /// </summary>
        /// <param name="Wyear"></param>
        public int DeleteOldyear(int Wyear)
        {
            return dal.DeleteOldyear(Wyear);
        }
		/// <summary>
		/// 得到一个对象实体
		/// </summary>
		public LearnSite.Model.Signin GetModel(int Qid)
		{

			return dal.GetModel(Qid);
		}

        /// <summary>
        /// 根据学号得到一个对象实体，最近的签到记录
        /// </summary>
        public LearnSite.Model.Signin GetModelm(string Qnum)
        {
            return dal.GetModelm(Qnum);
        }
		/// <summary>
		/// 得到一个对象实体，从缓存中。
		/// </summary>
		public LearnSite.Model.Signin GetModelByCache(int Qid)
		{

			string CacheKey = "SigninModel-" + Qid;
            object objModel = LearnSite.Common.DataCache.GetCache(CacheKey);
			if (objModel == null)
			{
				try
				{
					objModel = dal.GetModel(Qid);
					if (objModel != null)
					{
                        int ModelCache = LearnSite.Common.ConfigHelper.GetConfigInt("ModelCache");
                        LearnSite.Common.DataCache.SetCache(CacheKey, objModel, DateTime.Now.AddMinutes(ModelCache), TimeSpan.Zero);
					}
				}
				catch{}
			}
			return (LearnSite.Model.Signin)objModel;
		}

		/// <summary>
		/// 获得数据列表
		/// </summary>
		public DataSet GetList(string strWhere)
		{
			return dal.GetList(strWhere);
		}
		/// <summary>
		/// 获得前几行数据
		/// </summary>
		public DataSet GetList(int Top,string strWhere,string filedOrder)
		{
			return dal.GetList(Top,strWhere,filedOrder);
		}
		/// <summary>
		/// 获得数据列表
		/// </summary>
		public List<LearnSite.Model.Signin> GetModelList(string strWhere)
		{
			DataSet ds = dal.GetList(strWhere);
			return DataTableToList(ds.Tables[0]);
		}
        /// <summary>
        /// 获得数据列表
        /// </summary>
        public List<LearnSite.Model.Signin> DataTableToList(DataTable dt)
        {
            return BllDataTableMappers.MapSigninList(dt);
        }
		/// <summary>
		/// 获得数据列表
		/// </summary>
		public DataSet GetAllList()
		{
			return GetList("");
		}

        /// <summary>
        /// 学生界面今天签到显示
        /// </summary>
        /// <param name="Sgrade"></param>
        /// <param name="Sclass"></param>
        /// <param name="Qyear"></param>
        /// <param name="Qmonth"></param>
        /// <param name="Qday"></param>
        /// <returns></returns>
        public DataTable  OnlineToday(int Sgrade, int Sclass, int Qyear, int Qmonth, int Qday)
        {
          return  dal.OnlineToday(Sgrade, Sclass, Qyear, Qmonth, Qday).Tables[0];
        }

        /// <summary>
        /// 查询班级签到列表
        /// </summary>
        /// <param name="Qgrade"></param>
        /// <param name="Qclass"></param>
        /// <returns></returns>
        public DataSet GetSignClass(int Sgrade, int Sclass)
        {
           return dal.GetSignClass(Sgrade, Sclass);
        }

         /// <summary>
        /// 查询班级某年某月某日的详细 已签到记录11111111
        /// </summary>
        /// <param name="Qgrade"></param>
        /// <param name="Qclass"></param>
        /// <param name="Qyear"></param>
        /// <param name="Qmonth"></param>
        /// <param name="Qday"></param>
        public DataSet Signclassdetail(int Sgrade, int Sclass, int Qyear, int Qmonth, int Qday)
        {
            return dal.Signclassdetail(Sgrade, Sclass, Qyear, Qmonth, Qday);
        }
        public DataSet SignclassdetailSort(int Sgrade, int Sclass, int Qyear, int Qmonth, int Qday, string Qtitle, int sort, string Qsession)
        {
            return dal.SignclassdetailSort(Sgrade, Sclass, Qyear, Qmonth, Qday, Qtitle, sort, Qsession);
        }
        /// <summary>
        /// 某班级签到导出到Excel
        /// </summary>
        public void SignExcel(int Sgrade, int Sclass, int Qterm)
        {
            dal.SignExcel(Sgrade, Sclass, Qterm);
        }
        /// <summary>
        /// 根据学号查询签到记录，按年级、学期排序
        /// </summary>
        /// <param name="Snum"></param>
        /// <returns></returns>
        public DataSet SignSnumdetail(string Snum)
        {
            return dal.SignSnumdetail(Snum);
        }

        /// <summary>
        /// 查询班级某年某月某日的详细 未签到记录0000000
        /// </summary>
        /// <param name="Qgrade"></param>
        /// <param name="Qclass"></param>
        /// <param name="Qyear"></param>
        /// <param name="Qmonth"></param>
        /// <param name="Qday"></param>
        public DataSet NoSignclassdetail(int Sgrade, int Sclass, int Qyear, int Qmonth, int Qday)
        {
            return dal.NoSignclassdetail(Sgrade, Sclass, Qyear, Qmonth, Qday);
        }


        /// <summary>
        /// 获取今天签到的同学
        /// </summary>
        /// <param name="Sgrade"></param>
        /// <param name="Sclass"></param>
        /// <returns></returns>
        public DataTable GetSiginStudents(int Sgrade, int Sclass)
        {
            return dal.GetSiginStudents(Sgrade, Sclass);
        }
        /// <summary>
        /// 查询开始上课页面，班级签到列表
        /// </summary>
        /// <param name="Qgrade"></param>
        /// <param name="Qclass"></param>
        /// <param name="Qyear"></param>
        /// <param name="Qmonth"></param>
        /// <param name="Qday"></param>
        /// <returns></returns>
        public DataTable  StartSignClass(int Sgrade, int Sclass, int Qyear, int Qmonth, int Qday, string signsort)
        {
            return dal.StartSignClass(Sgrade, Sclass,Qyear,Qmonth,Qday,signsort).Tables[0];
        }

        /// <summary>
        /// 查询开始上课页面，班级签到列表
        /// </summary>
        /// <param name="Sgrade"></param>
        /// <param name="Sclass"></param>
        /// <param name="Qyear"></param>
        /// <param name="Qmonth"></param>
        /// <param name="Qday"></param>
        /// <param name="signsort"></param>
        /// <param name="hid"></param>
        /// <returns></returns>
        /// <summary>
        /// v62 / T9：学号排序·简洁视图数据源（含 Sid 与 Qpresent，可选并入未签到）
        /// </summary>
        public DataTable StartSignSimple(int Sgrade, int Sclass, int Qyear, int Qmonth, int Qday, bool includeAbsent)
        {
            return dal.StartSignSimple(Sgrade, Sclass, Qyear, Qmonth, Qday, includeAbsent);
        }

        /// <summary>v62：累加表现分（批量评价 / 弹窗累加共用）</summary>
        public int AddAttitudeScoreList(List<int> qids, int delta, string addNote, int qcid)
        {
            // 单人弹窗默认按「个人」来源，并统一走积分联动
            return AddAttitudeScoreList(qids, delta, addNote, qcid, "个人");
        }

        /// <summary>v64：同上，额外标记来源（“个人” / “批量”），写进明细表 Ssource</summary>
        public int AddAttitudeScoreList(List<int> qids, int delta, string addNote, int qcid, string source)
        {
            int r = dal.AddAttitudeScoreList(qids, delta, addNote, qcid, source);
            HookAttitudePoints(qids, delta, addNote, source);
            return r;
        }

        /// <summary>取某学生今天的签到记录（Qid/Qcid/Qattitude），未签到返回 null</summary>
        public DataTable GetTodaySignin(string Qnum)
        {
            return dal.GetTodaySignin(Qnum);
        }

        /// <summary>
        /// 积分联动：表现分 1:1 换算积分（加分入账、扣分扣积分）。
        /// 加分与扣分都用当天唯一的 objId，保证同一天多次操作互不覆盖。
        /// 积分异常不能影响表现分主流程，全部吞掉。
        /// </summary>
        private void HookAttitudePoints(List<int> qids, int delta, string addNote, string source)
        {
            if (qids == null || qids.Count == 0 || delta == 0) { return; }
            try
            {
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < qids.Count; i++)
                {
                    if (i > 0) { sb.Append(","); }
                    sb.Append(qids[i]);
                }
                DataSet ds = LearnSite.DBUtility.DbHelperSQL.Query("SELECT Qid,Qsid FROM Signin WHERE Qid IN (" + sb.ToString() + ")");
                if (ds == null || ds.Tables.Count == 0) { return; }
                string day = DateTime.Now.ToString("yyyy-MM-dd");
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    int ssid = Convert.ToInt32(row["Qsid"]);
                    // 每次操作生成唯一 objId，避免被「同一来源+对象+自然日只记一次」挡住
                    string objId = row["Qid"].ToString() + "-" + day + "-" + System.Guid.NewGuid().ToString("N");
                    if (delta < 0)
                    {
                        LearnSite.Common.PointEngine.OnAttitudeDeduct(ssid, -delta, addNote, objId, source);
                    }
                    else
                    {
                        LearnSite.Common.PointEngine.OnAttitudeAward(ssid, delta, addNote, objId, source);
                    }
                }
            }
            catch { }
        }

        /// <summary>v62：撤销一次累加（分值减回、评语恢复原样）</summary>
        public int UndoAttitudeScore(int Qid, int delta, string origNote)
        {
            int r = dal.UndoAttitudeScore(Qid, delta, origNote);
            // 积分：撤销的是扣分（delta<0）→ 把当时扣的积分退回；撤销的是加分（delta>0）→ 把加的积分扣回
            if (delta < 0) { RefundAttitude(Qid, -delta); }
            else if (delta > 0) { ReverseAttitudeAward(Qid, delta, DateTime.Now); }
            return r;
        }

        /// <summary>表现分退回积分：删掉这条签到记录当天对应的扣分流水，再重算账户</summary>
        private static void RefundAttitude(int qid, int points)
        {
            if (qid <= 0 || points <= 0) { return; }
            try
            {
                object o = LearnSite.DBUtility.DbHelperSQL.GetSingle(
                    "SELECT TOP 1 Qsid FROM Signin WHERE Qid=@qid",
                    new System.Data.SqlClient.SqlParameter("@qid", qid));
                if (o == null || o == DBNull.Value) { return; }
                LearnSite.Common.PointEngine.OnAttitudeRefund(Convert.ToInt32(o), points,
                    qid.ToString() + "-" + DateTime.Now.ToString("yyyy-MM-dd"));
            }
            catch { }
        }

        /// <summary>撤销表现加分：只有当天的加分确实入过账，才写一条负向 attitude 流水扣回。</summary>
        private static void ReverseAttitudeAward(int qid, int points, DateTime day)
        {
            if (qid <= 0 || points <= 0) { return; }
            try
            {
                object o = LearnSite.DBUtility.DbHelperSQL.GetSingle(
                    "SELECT TOP 1 Qsid FROM Signin WHERE Qid=@qid",
                    new System.Data.SqlClient.SqlParameter("@qid", qid));
                if (o == null || o == DBNull.Value) { return; }
                int ssid = Convert.ToInt32(o);

                // 修复前的历史表现分没有对应积分流水，不能反向扣分
                string prefix = qid.ToString() + "-" + day.ToString("yyyy-MM-dd") + "-";
                object hit = LearnSite.DBUtility.DbHelperSQL.GetSingle(
                    "SELECT TOP 1 Id FROM PointLedger WHERE Ssid=@ssid AND Source='attitude' AND Delta>0 AND ObjId LIKE @p",
                    new System.Data.SqlClient.SqlParameter("@ssid", ssid),
                    new System.Data.SqlClient.SqlParameter("@p", prefix + "%"));
                if (hit == null || hit == DBNull.Value) { return; }

                string objId = prefix + "undo-" + System.Guid.NewGuid().ToString("N");
                LearnSite.Common.PointEngine.OnAttitudeAwardRefund(ssid, points,
                    "撤销表现加分", objId, "system");
            }
            catch { }
        }

        /// <summary>v64：本课加减分明细（最新在前）——单人评分页的「本课表现分」列表</summary>
        public DataTable GetScoreDetails(int Qid)
        {
            return dal.GetScoreDetails(Qid);
        }

        /// <summary>v64：删除一条加减分明细（分值回落、评语去掉这一条）</summary>
        public int DeleteScoreDetail(int Scid)
        {
            // 先把分值与发生日期取出来：删的是扣分（负数）就退回积分，删的是加分（正数）就扣回积分
            int qid = 0, score = 0;
            DateTime scdate = DateTime.Now;
            try
            {
                DataSet ds = LearnSite.DBUtility.DbHelperSQL.Query(
                    "SELECT TOP 1 Qid,Sscore,Scdate FROM SigninScore WHERE Scid=@Scid",
                    new System.Data.SqlClient.SqlParameter("@Scid", Scid));
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    qid = ds.Tables[0].Rows[0]["Qid"] == DBNull.Value ? 0 : Convert.ToInt32(ds.Tables[0].Rows[0]["Qid"]);
                    score = ds.Tables[0].Rows[0]["Sscore"] == DBNull.Value ? 0 : Convert.ToInt32(ds.Tables[0].Rows[0]["Sscore"]);
                    if (ds.Tables[0].Rows[0]["Scdate"] != DBNull.Value)
                    {
                        scdate = Convert.ToDateTime(ds.Tables[0].Rows[0]["Scdate"]);
                    }
                }
            }
            catch { }

            int r = dal.DeleteScoreDetail(Scid);
            if (r > 0)
            {
                if (score < 0) { RefundAttitude(qid, -score); }
                else if (score > 0) { ReverseAttitudeAward(qid, score, scdate); }
            }
            return r;
        }

        /// <summary>v62 / T6：未签到学生造行（Qmachine='手动评价'），返回 Qid</summary>
        public int EnsureManualSignin(string Qnum, string Qname, int Qgrade, int Qclass, int Qsyear, int Qterm, string Qtitle, string Qsession)
        {
            return dal.EnsureManualSignin(Qnum, Qname, Qgrade, Qclass, Qsyear, Qterm, Qtitle, Qsession);
        }

        /// <summary>
        /// 机房视图（电脑室/极域模型模式）：pcroom 为 Computers.Pm 电脑室名称
        /// </summary>
        public SeatCollect StartSignTable(int Sgrade, int Sclass, int Qyear, int Qmonth, int Qday, string pcroom)
        {
            SeatCollect sct = BuildBaseSignTable(Sgrade, Sclass, Qyear, Qmonth, Qday);
            if (!string.IsNullOrEmpty(pcroom) && sct.Online > 0)
            {
                SeatCollect cmpsct = new Computers().GetSeat(pcroom);//select Pip,Pmachine,Px,Py from Computers
                FillSignSeats(sct, cmpsct);
            }
            return sct;
        }

        /// <summary>
        /// 机房视图（HouseMode=手工机房布置模式）：hid 为 House.Hid。
        /// 学生签到IP → Ip表换座位号 → 布置页坐标(Hseat)定行列。
        /// 后台怎么布置，上课页就怎么排，与座位表(seatshow.aspx)同一套数据。
        /// </summary>
        public SeatCollect StartSignTableHouse(int Sgrade, int Sclass, int Qyear, int Qmonth, int Qday, int hid)
        {
            SeatCollect sct = BuildBaseSignTable(Sgrade, Sclass, Qyear, Qmonth, Qday);
            if (hid > 0 && sct.Online > 0)
            {
                SeatCollect cmpsct = GetHouseSeatCollect(hid);
                if (cmpsct != null && cmpsct.Online > 0)
                {
                    FillSignSeats(sct, cmpsct);
                }
            }
            return sct;
        }

        private SeatCollect BuildBaseSignTable(int Sgrade, int Sclass, int Qyear, int Qmonth, int Qday)
        {
            SeatCollect sct = new SeatCollect();
            sct.Dt = dal.StartSignClass(Sgrade, Sclass, Qyear, Qmonth, Qday, "1").Tables[0];
            sct.Online = sct.Dt.Rows.Count;//在线人数
            sct.Column = 8;//列数
            return sct;
        }

        /// <summary>
        /// 从 House(Hseat)+Ip 构建「Pip,Pmachine,Px,Py」机位坐标表（与 Computers.GetSeat 同构）：
        /// Ip.Iip→Pip、Ip.Inum→Pmachine（空机位显示座位号）、Hseat 里该座位号的布置坐标→Px/Py。
        /// 坐标标准化复用 Bll.Computers.GetSeatFromTable（60px 吸附 + 补空位）。
        /// 机房没配机位、或没在布置页保存过坐标时返回 null，调用方退化为普通名单。
        /// </summary>
        private SeatCollect GetHouseSeatCollect(int hid)
        {
            Computers cbll = new LearnSite.BLL.Computers();
            House hbll = new LearnSite.BLL.House();
            string hseat = hbll.GetHseat(hid);
            DataTable ipdt = new LearnSite.BLL.Ip().GetHouseIp(hid);
            if (ipdt.Rows.Count < 1 || string.IsNullOrEmpty(hseat))
            {
                return null;
            }
            //Hseat 格式：行数-总座位数-排序-布置页偏移-座位号:x,y|座位号:x,y|...
            Dictionary<string, string> cookmap = new Dictionary<string, string>();
            string[] parts = hseat.Split(new char[] { '-' }, 5);
            if (parts.Length >= 5)
            {
                string[] cooks = parts[4].Split('|');
                foreach (string cook in cooks)
                {
                    int ci = cook.IndexOf(':');
                    if (ci < 1) continue;
                    string inum = cook.Substring(0, ci);
                    if (!cookmap.ContainsKey(inum))
                    {
                        cookmap.Add(inum, cook.Substring(ci + 1));
                    }
                }
            }
            if (cookmap.Count < 1)
            {
                return null;
            }
            DataTable mdt = new DataTable();
            mdt.Columns.Add("Pip", typeof(string));
            mdt.Columns.Add("Pmachine", typeof(string));
            mdt.Columns.Add("Px", typeof(int));
            mdt.Columns.Add("Py", typeof(int));
            foreach (DataRow r in ipdt.Rows)
            {
                string inum = r["Inum"].ToString();
                if (!cookmap.ContainsKey(inum)) continue;
                string[] xy = cookmap[inum].Split(',');
                double dx, dy;
                if (xy.Length != 2 || !Double.TryParse(xy[0], out dx) || !Double.TryParse(xy[1], out dy)) continue;
                DataRow nr = mdt.NewRow();
                nr["Pip"] = r["Iip"].ToString();
                nr["Pmachine"] = inum;//空机位显示座位号
                nr["Px"] = (int)Math.Round(dx);
                nr["Py"] = (int)Math.Round(dy);
                mdt.Rows.Add(nr);
            }
            if (mdt.Rows.Count < 1)
            {
                return null;
            }
            //布置页的行距通常只有 40px（列距 70~80px），容差必须小于行距，
            //用默认 60 会把相邻两行并成一行、列数也可能算错，这里取 25px。
            return cbll.GetSeatFromTable(mdt, 25);
        }

        /// <summary>
        /// 把机位坐标表匹配到签到学生：有学生的机位赋坐标，空机位补一行占位，
        /// IP 不在本机位表的学生挪到末尾（v63），最后按 Py、Px 行优先排序。
        /// </summary>
        private static void FillSignSeats(SeatCollect sct, SeatCollect cmpsct)
        {
            //Qid,Qip, Qnum, Qname,Sleader,Sgroup,Sgtitle,left(Qmachine,12) as QmachineShort,right(Qdate,8) as Qdate,Qattitude,Qnote,Qwork,Qgroup,Qgscore
            DataTable studt = sct.Dt;
            sct.Column = cmpsct.Column;
            DataTable cmpdt = cmpsct.Dt;
            int scount = studt.Rows.Count;
                int pcount = cmpdt.Rows.Count;
                ArrayList empty = new ArrayList();
                if (scount > 0 && pcount > 0)
                {
                    studt.Columns.Add("Px", typeof(int));
                    studt.Columns.Add("Py", typeof(int));//增加坐标字段
                    for (int i = 0; i < pcount; i++)
                    {
                        string pip = cmpdt.Rows[i][0].ToString();
                        bool find = false;
                        int tempj = -1;
                        for (int j = 0; j < scount; j++)
                        {
                            string sip = studt.Rows[j][1].ToString();
                            if (pip.Equals(sip))
                            {
                                find = true;//如果相等，说明找到，跳出循环
                                tempj = j;
                                break;
                            }
                        }
                        if (!find)
                        {
                            empty.Add(i); //如果找不到，则收集序号
                        }
                        else
                        {
                            if (tempj > -1) //如果找到，则给学生表增加坐标位置
                            {
                                studt.Rows[tempj][13] = cmpdt.Rows[i][2];
                                studt.Rows[tempj][14] = cmpdt.Rows[i][3];
                            }
                        }
                    }

                    for (int k = 0; k < empty.Count; k++)
                    {
                        int emindex = Int32.Parse(empty[k].ToString());
                        //select Pip,Pmachine,Px,Py from Computers
                        string pm = cmpdt.Rows[emindex][1].ToString();
                        int px = Int32.Parse(cmpdt.Rows[emindex][2].ToString());
                        int py = Int32.Parse(cmpdt.Rows[emindex][3].ToString());
                        DataRow dr = studt.NewRow();
                        //select distinct Qid,Qip, Qnum, Qname,Sleader,Sgroup,Sgtitle,Qattitude,left(Qmachine,12) as QmachineShort,Qnote,Qwork,Qgroup,Qgscore
                        dr[0] = 0;
                        dr[1] = "";
                        dr[2] = "";
                        dr[3] = "";
                        dr[4] = false;
                        dr[5] = 0;
                        dr[6] = "";
                        dr[7] = 0;
                        dr[8] = pm;
                        dr[9] = "";
                        dr[10] = 0;
                        dr[11] = 0;
                        dr[12] = 0;
                        dr[13] = px;
                        dr[14] = py;
                        studt.Rows.Add(dr);
                    }
                    // v63：IP 不在本机房座位表里的学生（Px/Py 还是默认 0）**不能排在最前面**。
                    // 原来它们会占掉第一行第一格，把 DJF41 那一整列往下挤、还多出一行（实测 9 行）。
                    // 这里统一挪到最后：Py 给一个极大值，机房 6 列 × 8 行的格子一个不动。
                    int tailPy = 900000;
                    for (int m = 0; m < studt.Rows.Count; m++)
                    {
                        int mpx = studt.Rows[m][13] == DBNull.Value ? 0 : Convert.ToInt32(studt.Rows[m][13]);
                        int mpy = studt.Rows[m][14] == DBNull.Value ? 0 : Convert.ToInt32(studt.Rows[m][14]);
                        if (mpx == 0 && mpy == 0 && studt.Rows[m][3].ToString() != "")
                        {
                            studt.Rows[m][13] = 0;
                            studt.Rows[m][14] = tailPy;
                            tailPy++;
                        }
                    }

                    // v63：改「行优先」排序（Py 先、Px 后），配合页面 DLonline.RepeatDirection=Horizontal
                    //      ⇒ 表格每行 = 同一排的 6 个机位，机房行列才不会错位
                    DataView dv = studt.DefaultView;
                    dv.Sort = "Py Asc , Px Asc";
                    DataTable dt = dv.ToTable();
                    sct.Dt = dt;
                }
        }


        /// <summary>
        /// 查询开始上课页面，班级没有签到列表
        /// </summary>
        /// <param name="Qgrade"></param>
        /// <param name="Qclass"></param>
        /// <param name="Qyear"></param>
        /// <param name="Qmonth"></param>
        /// <param name="Qday"></param>
        /// <returns></returns>
        public DataTable StartNoSignClass(int Sgrade, int Sclass, int Syear, int Qyear, int Qmonth, int Qday)
        {
            return dal.StartNoSignClass(Sgrade, Sclass,Syear,Qyear,Qmonth,Qday);
        }
                /// <summary>
        /// 查询开始上课页面，班级没有签到列表
        /// </summary>
        /// <param name="Qgrade"></param>
        /// <param name="Qclass"></param>
        /// <param name="Qyear"></param>
        /// <param name="Qmonth"></param>
        /// <param name="Qday"></param>
        /// <returns></returns>
        public DataTable StartNoSignClassTwo(int Sgrade, int Sclass, int Syear, int Qyear, int Qmonth, int Qday)
        {
            return dal.StartNoSignClassTwo(Sgrade, Sclass, Syear, Qyear, Qmonth, Qday);
        }
        /// <summary>
        /// 返回本班今天作品未提交的学生 Qid, Qnum, Sname,Sscore
        /// </summary>
        /// <param name="Sgrade"></param>
        /// <param name="Sclass"></param>
        /// <returns></returns>
        public DataSet GetNoWorkStudents(int Sgrade, int Sclass)
        {
            int Qyear=DateTime.Now.Year;
            int Qmonth=DateTime.Now.Month;
            int Qday=DateTime.Now.Day;
            int Qwork = 0;

            return dal.GetNoWorkStudents(Sgrade, Sclass, Qyear, Qmonth, Qday, Qwork);
        }
        /// <summary>
        /// 在签到表中删除学生表中不存在班级的学生
        /// </summary>
        public void Upgrade()
        {
            dal.Upgrade();
        }

                /// <summary>
        ///签到，如果今天的签到记录不存在则增加一条
        ///签到参数：学号、日期、IP
        /// 
        ///模传递参数Qnum,Qdate,Qyear,Qmonth,Qday,Qweek,Qip
        /// </summary>
        /// <param name="smodel"></param>
        public int SigninToday(string Qnum, DateTime Qdate, string Qip, int Qgrade, int Qterm, int Qsid, string Qname, int Qclass, int Qsyear, string Qtitle, string Qsession)
        {
            int r = dal.SigninToday(Qnum, Qdate, Qip, Qgrade, Qterm, Qsid, Qname, Qclass, Qsyear, Qtitle, Qsession);
            // 2 = 本次新建签到记录；同一自然日重复签到不会重复发分（流水唯一索引兜底）
            if (r == 2)
            {
                LearnSite.Common.PointEngine.OnSignin(Qsid, Qnum);
            }
            return r;
        }

        /// <summary>
        /// 判断当前登录的IP是否与最近日期登录的IP一致
        /// 判断当前登录的IP是否与Students表中的固定IP一致
        /// 注意：此方法检查的是Students.Sfixedip字段（固定IP），不是历史登录IP
        /// </summary>
        /// <param name="Qnum">学号</param>
        /// <param name="LoginIp">当前登录IP</param>
        /// <returns>true:允许登录(IP匹配或未设置固定IP); false:IP不匹配，拒绝登录</returns>
        public bool IsSameIp(string Qnum, string LoginIp)
        {
            return dal.IsSameIp(Qnum, LoginIp);
        }

        /// <summary>
        /// 获取最近三个月内本机登录过的学生姓名
        /// </summary>
        /// <param name="Qip"></param>
        /// <returns></returns>
        public DataSet GetIpStudents(string Qip)
        {
            return dal.GetIpStudents(Qip);
        }
        /// <summary>
        /// 更新组评价
        /// </summary>
        /// <param name="Sgroup"></param>
        /// <param name="Qgroup"></param>
        /// <param name="Qgscore"></param>
        /// <returns></returns>
        public int UpdateSgroup(int Sgroup, string Qgroup, int Qgscore, int Qcid)
        {
            return dal.UpdateSgroup(Sgroup, Qgroup, Qgscore,Qcid);
        }

        /// <summary>
        /// 删除该班级的签到记录
        /// </summary>
        /// <param name="Qgrade"></param>
        /// <param name="Qclass"></param>
        /// <param name="Qsyear"></param>
        /// <returns></returns>
        public int DelSignClass(int Qgrade, int Qclass, int Qsyear)
        {
            return dal.DelSignClass(Qgrade, Qclass, Qsyear);
        }
        /// <summary>
        /// 获取最近一个月所教班级签到学生的姓名和IP列表
        /// Qsid,Qgrade,Qclass,Qname,Qip
        /// </summary>
        /// <param name="Rhid"></param>
        /// <param name="months"></param>
        /// <returns></returns>
        public DataTable GetQnameQip(int Rhid, int weeks)
        {
            return dal.GetQnameQip(Rhid, weeks);
        }

        /// <summary>
        /// 获得该本班本课的课堂表现
        /// </summary>
        /// <param name="Sgrade"></param>
        /// <param name="Sclass"></param>
        /// <param name="Qcid"></param>
        /// <returns></returns>
        public DataTable GetClassListQattitude(int Sgrade, int Sclass, int Qcid)
        {
            return dal.GetClassListQattitude(Sgrade, Sclass, Qcid);
        }

        /// <summary>
        /// 获取组长的小组表现分
        /// </summary>
        /// <param name="Qnum"></param>
        /// <param name="Qcid"></param>
        /// <returns></returns>
        public string GetLeaderQgroup(string Qnum, int Qcid)
        {
            return dal.GetLeaderQgroup(Qnum, Qcid);
        }

        /// <summary>
        /// 获取组长的小组表现分
        /// </summary>
        /// <param name="Qsid"></param>
        /// <param name="Qcid"></param>
        /// <returns></returns>
        public int GetLeaderQgroup(int Qsid, int Qcid)
        {
            return dal.GetLeaderQgroup(Qsid, Qcid);
        }
		/// <summary>
		/// 获得数据列表
		/// </summary>
		//public DataSet GetList(int PageSize,int PageIndex,string strWhere)
		//{
			//return dal.GetList(PageSize,PageIndex,strWhere);
		//}
        //新增按年份导出签到数据 罗启斌
        public System.Data.DataSet GetSigninListByYear(int year)
        {
            return dal.GetSigninListByYear(year);
        }
        public System.Data.DataSet GetAllSigninList()
        {
            return dal.GetAllSigninList();
        }

        /// <summary>
        /// 获取指定年级班级当天的签到列表
        /// </summary>
        /// <param name="Sgrade">年级</param>
        /// <param name="Sclass">班级</param>
        /// <returns>签到数据集</returns>
        public DataSet GetTodaySigninList(int Sgrade, int Sclass)
        {
            return dal.GetTodaySigninList(Sgrade, Sclass);
        }

        /// <summary>
        /// 获取指定学生当天的表现分
        /// </summary>
        /// <param name="Snum">学号</param>
        /// <returns>表现分</returns>
        public int GetTodayAttitudeBySnum(string Snum)
        {
            return dal.GetTodayAttitudeBySnum(Snum);
        }

        /// <summary>
        /// 获取指定学生最近的表现评语（含分值、日期时间），按时间倒序
        /// </summary>
        /// <param name="Snum">学号</param>
        /// <param name="top">取最近几条</param>
        public DataTable GetLatestAttitudeNotes(string Snum, int top)
        {
            return dal.GetLatestAttitudeNotes(Snum, top);
        }

        /// <summary>
        /// 批量给当天已签到的学生加学习表现分
        /// </summary>
        /// <param name="Sgrade">年级</param>
        /// <param name="Sclass">班级</param>
        /// <param name="addScore">加分数值</param>
        /// <param name="reason">加分原因</param>
        /// <returns>影响的学生数量</returns>
        public int BatchAddAttitudeScore(int Sgrade, int Sclass, int addScore, string reason)
        {
            return dal.BatchAddAttitudeScore(Sgrade, Sclass, addScore, reason);
        }

        /// <summary>
        /// 批量给当天已签到的学生扣学习表现分
        /// </summary>
        /// <param name="Sgrade">年级</param>
        /// <param name="Sclass">班级</param>
        /// <param name="subScore">扣分数值</param>
        /// <param name="reason">扣分原因</param>
        /// <returns>影响的学生数量</returns>
        public int BatchSubAttitudeScore(int Sgrade, int Sclass, int subScore, string reason)
        {
            return dal.BatchSubAttitudeScore(Sgrade, Sclass, subScore, reason);
        }

        /// <summary>
        /// 给选中的学生加学习表现分
        /// </summary>
        /// <param name="selectedIds">选中的签到记录ID列表</param>
        /// <param name="addScore">加分数值</param>
        /// <param name="reason">加分原因</param>
        /// <returns>影响的学生数量</returns>
        public int SelectedAddAttitudeScore(List<int> selectedIds, int addScore, string reason)
        {
            return dal.SelectedAddAttitudeScore(selectedIds, addScore, reason);
        }

        /// <summary>
        /// 给选中的学生扣学习表现分
        /// </summary>
        /// <param name="selectedIds">选中的签到记录ID列表</param>
        /// <param name="subScore">扣分数值</param>
        /// <param name="reason">扣分原因</param>
        /// <returns>影响的学生数量</returns>
        public int SelectedSubAttitudeScore(List<int> selectedIds, int subScore, string reason)
        {
            return dal.SelectedSubAttitudeScore(selectedIds, subScore, reason);
        }
        
        /// <summary>
        /// 为未签到的学生加分
        /// </summary>
        /// <param name="grade">年级</param>
        /// <param name="classNum">班级</param>
        /// <param name="score">分数</param>
        /// <param name="reason">原因</param>
        /// <returns>影响的学生数量</returns>
        public int AddScoreToUnsignStudents(int grade, int classNum, int score, string reason)
        {
            return dal.AddScoreToUnsignStudents(grade, classNum, score, reason);
        }
        
        /// <summary>
        /// 为未签到的学生减分
        /// </summary>
        /// <param name="grade">年级</param>
        /// <param name="classNum">班级</param>
        /// <param name="score">分数</param>
        /// <param name="reason">原因</param>
        /// <returns>影响的学生数量</returns>
        public int SubScoreToUnsignStudents(int grade, int classNum, int score, string reason)
        {
            return dal.SubScoreToUnsignStudents(grade, classNum, score, reason);
        }
        
        /// <summary>
        /// 根据学生ID和课程ID获取签到记录
        /// </summary>
        /// <param name="Sid">学生ID</param>
        /// <param name="Cid">课程ID</param>
        /// <returns>签到记录列表</returns>
        public DataTable GetStudentSigninBySidCid(int Sid, int Cid)
        {
            return dal.GetStudentSigninBySidCid(Sid, Cid);
        }

        //新增按年份导出签到数据 罗启斌
		#endregion  成员方法
	}
}
