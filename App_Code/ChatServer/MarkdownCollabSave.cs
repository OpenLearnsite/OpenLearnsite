using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace LearnSite.ChatServer
{
    /// <summary>
    /// Markdown 小组协作保存：服务端以房间最新共享文档为准，
    /// 为组内每位成员写入 Works 作品记录与 MenuWorks 完成记录（全组每人算已完成）。
    /// </summary>
    public static class MarkdownCollabSave
    {
        public static string Save(HttpContext ctx, LearnSite.Model.Cook cook, string sname)
        {
            if (ctx == null || cook == null) return Err("auth", "请先登录学生账号");
            string snum = (cook.Snum ?? "").Trim();
            if (snum.Length == 0) return Err("auth", "请先登录学生账号");

            int lid = ParsePositive(ctx.Request.QueryString["lid"]);
            if (lid <= 0) lid = ParsePositive(ctx.Request.Form["lid"]);
            string token = (ctx.Request.QueryString["token"] ?? "").Trim();
            if (token.Length == 0) token = (ctx.Request.Form["token"] ?? "").Trim();

            MdSession session;
            MdRoom room;
            if (!MarkdownCollabHub.Instance.TryGetSessionForSave(token, snum, out session, out room))
                return Err("auth", "协作会话已过期，请刷新页面后重试");
            if (lid <= 0) lid = session.Lid;
            if (lid != session.Lid) return Err("invalid", "活动参数不匹配");

            if (MarkdownCollabHub.Instance.IsRoomReadonlyNow(room))
                return Err("readonly", "老师已评价本组作品，不能再提交");

            string lockMsg;
            if (!MarkdownCollabHub.Instance.TryBeginSave(room, session.Snum, session.Sname, out lockMsg))
                return Err("busylock", lockMsg);

            try
            {
                MdSaveSnapshot snap = MarkdownCollabHub.Instance.SnapshotForSave(room);
                string content = snap.Doc ?? "";
                if (content.Trim().Length == 0)
                    return Err("empty", "请先写作，才可以保存！");
                string title = string.IsNullOrEmpty(snap.Title) ? "Markdown作品" : snap.Title;
                title = title.Trim();
                if (title.Length > 200) title = title.Substring(0, 200);

                byte[] coverBytes = null;
                HttpPostedFile cover = ctx.Request.Files["cover"];
                if (cover != null && cover.ContentLength > 0)
                {
                    try
                    {
                        using (Stream input = cover.InputStream)
                        {
                            using (MemoryStream ms = new MemoryStream())
                            {
                                input.CopyTo(ms);
                                coverBytes = ms.ToArray();
                            }
                        }
                    }
                    catch
                    {
                        coverBytes = null;
                    }
                }

                LearnSite.Model.ListMenu lmodel = new LearnSite.BLL.ListMenu().GetModel(lid);
                if (lmodel == null || !lmodel.Lxid.HasValue) return Err("notfound", "活动不存在");
                int cid = Convert.ToInt32(lmodel.Lcid);
                int mid = lmodel.Lxid.Value;
                LearnSite.Model.Mission mission = new LearnSite.BLL.Mission().GetModel(mid);
                if (mission == null || mission.Mcategory != 33 || !mission.Mgroup)
                    return Err("notcoop", "该活动不是 Markdown 小组协作");

                int grade = room.Grade;
                int sclass = room.Sclass;
                int gid = room.Gid;
                int year = room.Year;
                List<MdMember> members = LoadMembers(grade, sclass, gid);
                if (members.Count == 0) return Err("nogroup", "小组名单为空，无法保存");

                LearnSite.BLL.Works wbll = new LearnSite.BLL.Works();
                List<LearnSite.Model.Works> existingList = new List<LearnSite.Model.Works>();
                bool anyChecked = false;
                for (int i = 0; i < members.Count; i++)
                {
                    LearnSite.Model.Works ex = wbll.GetModelByStu(mid, members[i].Snum);
                    existingList.Add(ex);
                    if (ex != null && ex.Wcheck) anyChecked = true;
                }
                if (anyChecked) return Err("readonly", "老师已评价本组作品，不能再提交");

                string MySavePath = LearnSite.Common.WorkUpload.GetWurl(
                    year.ToString(), grade.ToString(), sclass.ToString(), cid.ToString(), mid.ToString());
                DateTime now = DateTime.Now;
                string timeStr = now.ToString("yyyy-MM-dd HH:mm:ss");
                int wmsort = lmodel.Lsort.HasValue ? lmodel.Lsort.Value : 15;
                string Wtime = cook.LoginTime ?? "";
                string Wip = cook.LoginIp ?? "";
                int term = cook.ThisTerm;

                int ktime = 0;
                int kseconds = 0;
                DateTime loginTime;
                if (!string.IsNullOrEmpty(Wtime) && DateTime.TryParse(Wtime, out loginTime))
                {
                    try
                    {
                        ktime = LearnSite.Common.Computer.GoneMinute(loginTime, now);
                        int.TryParse(LearnSite.Common.Computer.Datagone(loginTime, now), out kseconds);
                    }
                    catch
                    {
                        ktime = 0;
                        kseconds = 0;
                    }
                }
                if (kseconds < 0) kseconds = 0;

                for (int i = 0; i < members.Count; i++)
                {
                    MdMember m = members[i];
                    if (m.Snum.Length == 0) continue;
                    string onlyName = m.Snum + "_" + cid.ToString() + "_" + mid.ToString();
                    string Wurl = MySavePath + "/" + onlyName + ".markdown";
                    string Wthumbnail = MySavePath + "/" + onlyName + ".png";

                    if (coverBytes != null && coverBytes.Length > 0)
                    {
                        try
                        {
                            string thumbPath = ctx.Server.MapPath(Wthumbnail);
                            string dir = Path.GetDirectoryName(thumbPath);
                            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
                            File.WriteAllBytes(thumbPath, coverBytes);
                        }
                        catch
                        {
                        }
                    }

                    LearnSite.Model.Works existing = existingList[i];
                    if (existing != null)
                    {
                        // 首次小组保存直接覆盖成员已有个人作品（已评作品在前面已拦截）
                        wbll.UpdateTopic(existing.Wid, Wurl, "", 0, now, true, Wthumbnail, title, content, "markdown", 0);
                    }
                    else
                    {
                        LearnSite.Model.Works wmodel = new LearnSite.Model.Works();
                        wmodel.Wnum = m.Snum;
                        wmodel.Wcid = cid;
                        wmodel.Wmid = mid;
                        wmodel.Wmsort = wmsort;
                        wmodel.Wfilename = "";
                        wmodel.Wtype = "markdown";
                        wmodel.Wurl = Wurl;
                        wmodel.Wlength = 0;
                        wmodel.Wdate = now;
                        wmodel.Wip = Wip;
                        wmodel.Wtime = Wtime;
                        wmodel.Wcan = true;
                        wmodel.Wcheck = false;
                        wmodel.Wegg = 12;
                        wmodel.Whit = 0;
                        wmodel.Wgrade = grade;
                        wmodel.Wterm = term;
                        wmodel.Woffice = false;
                        wmodel.Wsid = m.Sid;
                        wmodel.Wclass = sclass;
                        wmodel.Wname = m.Sname;
                        wmodel.Wyear = year;
                        wmodel.Wflash = false;
                        wmodel.Werror = false;
                        wmodel.Wtitle = title;
                        wmodel.Wcode = content;
                        wmodel.Wdict = "";
                        wmodel.Wlid = lid;
                        wmodel.Wthumbnail = Wthumbnail;
                        wmodel.Wscore = 0;
                        wbll.AddWorkUp(wmodel);
                    }

                    try
                    {
                        // 全组每个人都算「已完成」
                        LearnSite.Model.MenuWorks kmodel = new LearnSite.Model.MenuWorks();
                        kmodel.Ksid = m.Sid;
                        kmodel.Klid = lid;
                        kmodel.Ktime = ktime;
                        kmodel.Kseconds = kseconds;
                        kmodel.Kcheck = false;
                        new LearnSite.BLL.MenuWorks().EnsureCompletion(kmodel);
                    }
                    catch
                    {
                    }
                    try
                    {
                        new LearnSite.BLL.Signin().UpdateQwork(m.Sid, cid);
                    }
                    catch
                    {
                    }
                }

                MarkdownCollabHub.Instance.MarkSaved(room, session.Snum, session.Sname, timeStr);

                var res = new JObject();
                res["ok"] = true;
                res["revision"] = snap.Revision;
                res["time"] = now.ToString("HH:mm:ss");
                res["savedAt"] = timeStr;
                res["snum"] = session.Snum;
                res["sname"] = session.Sname;
                res["title"] = title;
                res["count"] = members.Count;
                return res.ToString(Formatting.None);
            }
            catch (Exception ex)
            {
                return Err("error", "保存失败：" + ex.Message);
            }
            finally
            {
                MarkdownCollabHub.Instance.EndSave(room);
            }
        }

        private static List<MdMember> LoadMembers(int grade, int sclass, int gid)
        {
            var list = new List<MdMember>();
            DataTable dt = LearnSite.DBUtility.DbHelperSQL.Query(
                "select Sid,Snum,Sname,Sleader from Students where Sgrade=@Grade and Sclass=@Sclass and Sgroup=@Gid order by Sleader desc, Snum",
                new SqlParameter[]
                {
                    new SqlParameter("@Grade", grade),
                    new SqlParameter("@Sclass", sclass),
                    new SqlParameter("@Gid", gid)
                }).Tables[0];
            if (dt == null) return list;
            foreach (DataRow row in dt.Rows)
            {
                var m = new MdMember();
                m.Sid = row["Sid"] == DBNull.Value ? 0 : Convert.ToInt32(row["Sid"]);
                m.Snum = row["Snum"] == DBNull.Value ? "" : row["Snum"].ToString().Trim();
                m.Sname = row["Sname"] == DBNull.Value ? "" : row["Sname"].ToString();
                bool leader = false;
                if (dt.Columns.Contains("Sleader") && row["Sleader"] != DBNull.Value)
                {
                    string sv = row["Sleader"].ToString().Trim().ToLowerInvariant();
                    leader = sv == "1" || sv == "true";
                }
                m.Leader = leader;
                if (m.Snum.Length > 0) list.Add(m);
            }
            return list;
        }

        private static int ParsePositive(string value)
        {
            int n;
            if (!string.IsNullOrEmpty(value) && int.TryParse(value.Trim(), out n) && n > 0) return n;
            return 0;
        }

        private static string Err(string code, string message)
        {
            var o = new JObject();
            o["ok"] = false;
            o["code"] = code ?? "";
            o["message"] = message ?? "";
            return o.ToString(Formatting.None);
        }
    }
}
