using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Text;
using System.Web.Security;
using System.Collections;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Web.UI.WebControls;
namespace LearnSite.DBUtility
{
    /// <summary>
    ///UpdateGrade 的摘要说明
    /// </summary>
    public class UpdateGrade
    {
        public UpdateGrade()
        {
            //
            //TODO: 在此处添加构造函数逻辑
            //
        }
        /// <summary>
        /// 版本更新检测，false为未更新
        /// 每次更新数据库时，请更改检测的表或字段
        /// </summary>
        /// <returns></returns>
        public static bool VersionCheck()
        {
            if (DbHelperSQL.TableCounts("English") < 10)
                return false;
            else
                return TableCheck();//检测数据库表是否完整并最新
        }

        public static string GetTargetVersion()
        {
            return "1919";
        }

        public static string GetCurrentVersion()
        {
            try
            {
                if (DbHelperSQL.ColumnExists("Room", "Rlevel") && DbHelperSQL.TabExists("CourseActivityPlanDraft") && DbHelperSQL.ColumnExists("Survey", "Venableai") && HasCoreExamTables() && HasStudentRuntimeColumns() && HasStudentScoreColumns() && DbHelperSQL.ColumnExists("Exams", "Eorder") && DbHelperSQL.ColumnExists("Answers", "Acredit")) return "1919";
                if (DbHelperSQL.TabExists("CourseActivityPlanDraft") && DbHelperSQL.ColumnExists("Survey", "Venableai") && HasCoreExamTables() && HasStudentRuntimeColumns() && HasStudentScoreColumns() && DbHelperSQL.ColumnExists("Exams", "Eorder") && DbHelperSQL.ColumnExists("Answers", "Acredit")) return "1918";
                if (DbHelperSQL.TabExists("CourseActivityPlanDraft") && DbHelperSQL.ColumnExists("Survey", "Venableai") && HasCoreExamTables() && HasStudentRuntimeColumns() && HasStudentScoreColumns()) return "1916";
                if (DbHelperSQL.TabExists("CourseActivityPlanDraft") && DbHelperSQL.ColumnExists("Survey", "Venableai") && HasCoreExamTables() && HasStudentRuntimeColumns()) return "1914";
                if (DbHelperSQL.TabExists("CourseActivityPlanDraft") && DbHelperSQL.ColumnExists("Survey", "Venableai") && HasCoreExamTables()) return "1913";
                if (DbHelperSQL.ColumnExists("Survey", "Venableai") && HasCoreExamTables()) return "1912";
                if (DbHelperSQL.TabExists("AIStudentExamAssessment") && HasCoreExamTables()) return "1911";
                if (DbHelperSQL.ColumnExists("MenuWorks", "Kseconds")) return "1910";
                if (DbHelperSQL.TabExists("AICustomSkill")) return "1900";
                if (DbHelperSQL.TabExists("AISkill")) return "1800";
                if (DbHelperSQL.TabExists("AIProvider")) return "1700";
                if (DbHelperSQL.TabExists("Answers")) return "1600";
                if (DbHelperSQL.TabExists("Folders")) return "1500";
                if (DbHelperSQL.ColumnExists("Mission", "Microworld")) return "1365";
                return "1.10以下";
            }
            catch
            {
                return "未知";
            }
        }
        public static bool TableExistCheck()
        {
            string CheckTabel = "Students";
            return DbHelperSQL.TabExists(CheckTabel);
        }
        /// <summary>
        /// 检测数据库表是否完整并最新
        /// </summary>
        /// <returns></returns>
        public static bool TableCheck()
        {
            //如果数据库不为空
            if (DBUtility.SqlHelper.CountTable() > 0)
            {
                string CheckTabel = "Answers";//Folders
                string CheckField = "Aid";//这里是每次字段增加时的判断入口FolderId
                if (DbHelperSQL.TabExists(CheckTabel))
                {
                    try
                    {
                        if (!DbHelperSQL.TabExists("AISkill")) return false;
                        if (!DbHelperSQL.TabExists("AICustomSkill")) return false;
                        if (!HasCoreExamTables()) return false;
                        if (!DbHelperSQL.ColumnExists("MenuWorks", "Kseconds")) return false;
                        if (!DbHelperSQL.ColumnExists("Survey", "Venableai")) return false;
                        if (!DbHelperSQL.TabExists("CourseActivityPlanDraft")) return false;
                        if (!HasStudentRuntimeColumns()) return false;
                        if (!HasStudentScoreColumns()) return false;
                        if (!DbHelperSQL.ColumnExists("Exams", "Eorder")) return false;
                        if (!DbHelperSQL.ColumnExists("Answers", "Acredit")) return false;
                        if (!DbHelperSQL.ColumnExists("Room", "Rlevel")) return false;
                        return DbHelperSQL.ColumnExists(CheckTabel, CheckField);
                    }
                    catch
                    {
                        return false;
                    }
                }
                else
                    return false;//如表不存在，则更新
            }
            else
                return false;
        }

        private static bool HasCoreExamTables()
        {
            return DbHelperSQL.TabExists("Exam")
                && DbHelperSQL.TabExists("ExamPaper")
                && DbHelperSQL.TabExists("ExamQuestion")
                && DbHelperSQL.TabExists("ExamPaperQuestion")
                && DbHelperSQL.TabExists("ExamAnswer")
                && DbHelperSQL.TabExists("ExamResult");
        }

        private static bool HasStudentRuntimeColumns()
        {
            return DbHelperSQL.ColumnExists("Students", "SigninCount")
                && DbHelperSQL.ColumnExists("Students", "Sfixedip")
                && DbHelperSQL.ColumnExists("Students", "Sseat")
                && DbHelperSQL.ColumnExists("Students", "Theme");
        }

        private static bool HasStudentScoreColumns()
        {
            return DbHelperSQL.ColumnExists("Students", "Slearnscore")
                && DbHelperSQL.ColumnExists("Students", "Speerevalscore")
                && DbHelperSQL.ColumnExists("Students", "Swebstudy")
                && DbHelperSQL.ColumnExists("Students", "Sautonomic")
                && DbHelperSQL.ColumnExists("Students", "Sgame")
                && DbHelperSQL.ColumnExists("Students", "Sdetect")
                && DbHelperSQL.ColumnExists("Students", "Ssignin");
        }

        public static void updateDatabase()
        {
            string uptable = "Works";
            string upWself = "Wself";
            string upWcan = "Wcan";
            string upWgood = "Wgood";
            if (!DbHelperSQL.ColumnExists(uptable, upWself))
            {
                DbHelperSQL.AddColumn(uptable, upWself, "nvarchar(200)", -1);
            }
            if (!DbHelperSQL.ColumnExists(uptable, upWcan))
            {
                DbHelperSQL.AddColumn(uptable, upWcan, "bit", 1);
            }
            if (!DbHelperSQL.ColumnExists(uptable, upWgood))
            {
                DbHelperSQL.AddColumn(uptable, upWgood, "bit", 0);
                string mysql = "update Works set Wcan=1,Wgood=0";
                DbHelperSQL.ExecuteSql(mysql);
            }
        }

        public static void CreateNewTable()
        {
            if (!DbHelperSQL.TabExists("WorksDiscuss"))
            {
                StringBuilder astr = new StringBuilder();
                astr.Append(" create table WorksDiscuss (");
                astr.Append(" Did int  IDENTITY (1, 1)  primary key not null, ");
                astr.Append(" Dwid int,");
                astr.Append(" Dsnum nvarchar(50),");
                astr.Append(" Dwords NVARCHAR(MAX),");
                astr.Append(" Dtime datetime,");
                astr.Append(" Dip nvarchar(50)");
                astr.Append(" )");

                DbHelperSQL.ExecuteSql(astr.ToString());
            }
        }

        public static void UpdateTable105()
        {
            string studentstable = "Students";
            string Swscore = "Swscore";
            string Stscore = "Stscore";
            string Sallscore = "Sallscore";
            if (!DbHelperSQL.ColumnExists(studentstable, Swscore))
            {
                DbHelperSQL.AddColumn(studentstable, Swscore, "int", 0);
            }
            if (!DbHelperSQL.ColumnExists(studentstable, Stscore))
            {
                DbHelperSQL.AddColumn(studentstable, Stscore, "int", 0);
            }
            if (!DbHelperSQL.ColumnExists(studentstable, Sallscore))
            {
                DbHelperSQL.AddColumn(studentstable, Sallscore, "int", 0);
            }

            string Ptypertable = "Ptyper";
            string Pdegree = "Pdegree";
            if (!DbHelperSQL.ColumnExists(Ptypertable, Pdegree))
            {
                DbHelperSQL.AddColumn(Ptypertable, Pdegree, "int", 0);
            }

            string Quiztable = "Quiz";
            string Qclass = "Qclass";
            string Qselect = "Qselect";
            if (!DbHelperSQL.ColumnExists(Quiztable, Qclass))
            {
                DbHelperSQL.AddColumn(Quiztable, Qclass, "nvarchar(50)", -1);
            }
            if (!DbHelperSQL.ColumnExists(Quiztable, Qselect))
            {
                DbHelperSQL.AddColumn(Quiztable, Qselect, "bit", 0);
            }
        }
        public static void UpdateTable106()
        {
            if (!DbHelperSQL.TabExists("QuizGrade"))
            {
                StringBuilder astr = new StringBuilder();
                astr.Append(" create table QuizGrade (");
                astr.Append(" Qid int  IDENTITY (1, 1)  primary key not null, ");
                astr.Append(" Qobj int DEFAULT 0,");
                astr.Append(" Qclass NVARCHAR(MAX)");
                astr.Append(" )");

                DbHelperSQL.ExecuteSql(astr.ToString());
            }

            string WorksTable = "Works";
            string Wtypestr = "Wtype";
            if (!DbHelperSQL.ColumnExists(WorksTable, Wtypestr))
            {
                DbHelperSQL.AddColumn(WorksTable, Wtypestr, "nvarchar(50)", -1);
                string mysql = "update Works set Wtype=Mfiletype  from Works,Mission where Wmid=Mid";
                DbHelperSQL.ExecuteSql(mysql);//更新增加的字段Wtpye初始值
            }

        }

        public static void UpdateTable107()
        {
            if (!DbHelperSQL.TabExists("NotSign"))
            {
                StringBuilder astr = new StringBuilder();
                astr.Append(" create table NotSign (");
                astr.Append(" Nid int  IDENTITY (1, 1)  primary key not null, ");
                astr.Append(" Nnum nvarchar(50),");
                astr.Append(" Ndate datetime,");
                astr.Append(" Nyear int,");
                astr.Append(" Nmonth int,");
                astr.Append(" Nday int,");
                astr.Append(" Nweek nvarchar(50),");
                astr.Append(" Nnote NVARCHAR(MAX)");
                astr.Append(" )");

                DbHelperSQL.ExecuteSql(astr.ToString());
            }
        }
        /// <summary>
        /// 将原学案类型Html改为Htm，活动类型html改为htm
        /// </summary>
        public static void UpdateHtmlToHtm()
        {
            string mysql = "update Courses set Cclass='Htm' where Cclass='Html'";
            string sqlstr = "update Mission set Mfiletype='htm' where Mfiletype='html'";
            DbHelperSQL.ExecuteSql(mysql);
            DbHelperSQL.ExecuteSql(sqlstr);
        }
        public static void UpdateTable108()
        {
            if (!DbHelperSQL.TabExists("TopicDiscuss"))
            {
                StringBuilder astr = new StringBuilder();
                astr.Append(" create table TopicDiscuss (");
                astr.Append(" Tid int  IDENTITY (1, 1)  primary key not null, ");
                astr.Append(" Tcid int,");
                astr.Append(" Ttitle nvarchar(50),");
                astr.Append(" Tcontent NVARCHAR(MAX),");
                astr.Append(" Tcount int DEFAULT 0,");
                astr.Append(" Tteacher int,");
                astr.Append(" Tdate datetime,");
                astr.Append(" Tclose bit DEFAULT 0,");
                astr.Append(" Tresult NVARCHAR(MAX)");
                astr.Append(" )");

                DbHelperSQL.ExecuteSql(astr.ToString());
            }

            if (!DbHelperSQL.TabExists("TopicReply"))
            {
                StringBuilder bastr = new StringBuilder();
                bastr.Append(" create table TopicReply (");
                bastr.Append(" Rid int  IDENTITY (1, 1)  primary key not null, ");
                bastr.Append(" Rtid int,");
                bastr.Append(" Rsnum nvarchar(50),");
                bastr.Append(" Rwords NVARCHAR(MAX),");
                bastr.Append(" Rtime datetime,");
                bastr.Append(" Rip nvarchar(50),");
                bastr.Append(" Rscore int,");
                bastr.Append(" Rban bit DEFAULT 0,");
                bastr.Append(" Rgrade int,");
                bastr.Append(" Rterm int");
                bastr.Append(" )");

                DbHelperSQL.ExecuteSql(bastr.ToString());
            }
            string TopicReplyTable = "TopicReply";
            string Rgradestr = "Rgrade";
            string Rtermstr = "Rterm";
            if (!DbHelperSQL.ColumnExists(TopicReplyTable, Rgradestr))
            {
                DbHelperSQL.AddColumn(TopicReplyTable, Rgradestr, "int", -1);
            }

            if (!DbHelperSQL.ColumnExists(TopicReplyTable, Rtermstr))
            {
                DbHelperSQL.AddColumn(TopicReplyTable, Rtermstr, "int", -1);
            }

            string SignTable = "Signin";
            string Qgradestr = "Qgrade";
            string Qtermstr = "Qterm";
            if (!DbHelperSQL.ColumnExists(SignTable, Qgradestr))
            {
                DbHelperSQL.AddColumn(SignTable, Qgradestr, "int", -1);
            }

            if (!DbHelperSQL.ColumnExists(SignTable, Qtermstr))
            {
                DbHelperSQL.AddColumn(SignTable, Qtermstr, "int", -1);
            }

            if (!DbHelperSQL.TabExists("Computers"))
            {
                StringBuilder castr = new StringBuilder();
                castr.Append(" create table Computers (");
                castr.Append(" Pid int  IDENTITY (1, 1)  primary key not null, ");
                castr.Append(" Pip nvarchar(50),");
                castr.Append(" Pmachine nvarchar(50),");
                castr.Append(" Plock bit DEFAULT 0,");
                castr.Append(" Pdate datetime");
                castr.Append(" )");

                DbHelperSQL.ExecuteSql(castr.ToString());
            }
            string SoftTabel = "Soft";
            string Fhide = "Fhide";
            if (!DbHelperSQL.ColumnExists(SoftTabel, Fhide))
            {
                DbHelperSQL.AddColumn(SoftTabel, Fhide, "bit", 0);
                string mysql = "update Soft set Fhide=0 where Fhide is null";
                DbHelperSQL.ExecuteSql(mysql);
            }
        }

        public static void UpdateTable1081()
        {
            string WorksTable = "Works";
            string Wgradestr = "Wgrade";
            string Wtermstr = "Wterm";
            string Whitstr = "Whit";
            string Wlscorestr = "Wlscore";
            string Wlemotionstr = "Wlemotion";
            if (!DbHelperSQL.ColumnExists(WorksTable, Wgradestr))
            {
                DbHelperSQL.AddColumn(WorksTable, Wgradestr, "int", -1);
            }

            if (!DbHelperSQL.ColumnExists(WorksTable, Wtermstr))
            {
                DbHelperSQL.AddColumn(WorksTable, Wtermstr, "int", -1);
            }
            if (!DbHelperSQL.ColumnExists(WorksTable, Whitstr))
            {
                DbHelperSQL.AddColumn(WorksTable, Whitstr, "int", 0);
            }
            if (!DbHelperSQL.ColumnExists(WorksTable, Wlscorestr))
            {
                DbHelperSQL.AddColumn(WorksTable, Wlscorestr, "int", 0);
            }
            if (!DbHelperSQL.ColumnExists(WorksTable, Wlemotionstr))
            {
                DbHelperSQL.AddColumn(WorksTable, Wlemotionstr, "int", 0);
            }

            string RoomTable = "Room";
            string Rlockstr = "Rlock";
            if (!DbHelperSQL.ColumnExists(RoomTable, Rlockstr))
            {
                DbHelperSQL.AddColumn(RoomTable, Rlockstr, "bit", 0);
                LearnSite.BLL.Room rbll = new BLL.Room();
                rbll.InitLock();//字段为null时更新为false
            }

            string MissionTable = "Mission";
            string Mgroupstr = "Mgroup";
            if (!DbHelperSQL.ColumnExists(MissionTable, Mgroupstr))
            {
                DbHelperSQL.AddColumn(MissionTable, Mgroupstr, "bit", 0);
                LearnSite.BLL.Mission mbll = new BLL.Mission();
                mbll.InitMgroup();//初始化Mgroup字段为null时更新为false
            }

            string StudentsTable = "Students";
            string Spscorestr = "Spscore";
            string Sgroupstr = "Sgroup";
            string Sleaderstr = "Sleader";
            string Svotestr = "Svote";

            if (!DbHelperSQL.ColumnExists(StudentsTable, Spscorestr))
            {
                DbHelperSQL.AddColumn(StudentsTable, Spscorestr, "int", 0);
            }

            if (!DbHelperSQL.ColumnExists(StudentsTable, Sgroupstr))
            {
                DbHelperSQL.AddColumn(StudentsTable, Sgroupstr, "int", -1);
            }
            if (!DbHelperSQL.ColumnExists(StudentsTable, Sleaderstr))
            {
                DbHelperSQL.AddColumn(StudentsTable, Sleaderstr, "bit", 0);

                LearnSite.BLL.Students sbll = new BLL.Students();
                sbll.InitSleader();//初始化Sleader字段原null为false
            }
            if (!DbHelperSQL.ColumnExists(StudentsTable, Svotestr))
            {
                DbHelperSQL.AddColumn(StudentsTable, Svotestr, "int", 0);
            }
        }

        public static void UpdateTable1082()
        {
            string SoftTabel = "Soft";
            string Fopen = "Fopen";
            if (!DbHelperSQL.ColumnExists(SoftTabel, Fopen))
            {
                DbHelperSQL.AddColumn(SoftTabel, Fopen, "int", 0);
                string mysql = "update Soft set Fopen=0 where Fopen is null";
                DbHelperSQL.ExecuteSql(mysql);
            }

            if (!DbHelperSQL.TabExists("TermTotal"))
            {
                StringBuilder tastr = new StringBuilder();
                tastr.Append(" create table TermTotal (");
                tastr.Append(" Tid int  IDENTITY (1, 1)  primary key not null, ");
                tastr.Append(" Tnum nvarchar(50),");
                tastr.Append(" Tterm int,");
                tastr.Append(" Tgrade int,");
                tastr.Append(" Tscore int,");
                tastr.Append(" Tgscore int,");
                tastr.Append(" Tquiz int,");
                tastr.Append(" Tattitude int,");
                tastr.Append(" Twscore int,");
                tastr.Append(" Ttscore int,");
                tastr.Append(" Tpscore int,");
                tastr.Append(" Tallscore int,");
                tastr.Append(" Tape nvarchar(1)");
                tastr.Append(" )");

                DbHelperSQL.ExecuteSql(tastr.ToString());
            }
            string stustable = "Students";
            string Sgscore = "Sgscore";
            if (!DbHelperSQL.ColumnExists(stustable, Sgscore))
            {
                DbHelperSQL.AddColumn(stustable, Sgscore, "int", 0);
            }

            if (!DbHelperSQL.TabExists("GroupWork"))
            {
                StringBuilder gastr = new StringBuilder();
                gastr.Append(" create table GroupWork (");
                gastr.Append(" Gid int  IDENTITY (1, 1)  primary key not null, ");
                gastr.Append(" Gnum nvarchar(50),");
                gastr.Append(" Gstudents nvarchar(200),");
                gastr.Append(" Gterm int,");
                gastr.Append(" Ggrade int,");
                gastr.Append(" Gclass int,");
                gastr.Append(" Gcid int,");
                gastr.Append(" Gmid int,");
                gastr.Append(" Gfilename nvarchar(50),");
                gastr.Append(" Gtype nvarchar(50),");
                gastr.Append(" Gurl nvarchar(50),");
                gastr.Append(" Glengh int,");
                gastr.Append(" Gscore int,");
                gastr.Append(" Gtime int,");
                gastr.Append(" Gvote int,");
                gastr.Append(" Gcheck bit DEFAULT 0,");
                gastr.Append(" Gnote NVARCHAR(MAX),");
                gastr.Append(" Grank int,");
                gastr.Append(" Ghit int DEFAULT 0,");
                gastr.Append(" Gip nvarchar(50),");
                gastr.Append(" Gdate datetime");
                gastr.Append(" )");

                DbHelperSQL.ExecuteSql(gastr.ToString());
            }
        }

        public static string UpdateTableEnglish()
        {
            string msg = "已经更新过了！";
            if (!DbHelperSQL.TabExists("English"))
            {
                StringBuilder estr = new StringBuilder();
                estr.Append(" create table English (");
                estr.Append(" Eid int  IDENTITY (1, 1)  primary key not null, ");
                estr.Append(" Eword nvarchar(50),");
                estr.Append(" Emeaning NVARCHAR(MAX),");
                estr.Append(" Elevel int");
                estr.Append(" )");

                DbHelperSQL.ExecuteSql(estr.ToString());
            }
            if (DbHelperSQL.TableCounts("English") < 10)
            {
                msg = LearnSite.Common.DataExcel.DataSettoEnglish();//从Excel中导入到English表中
            }
            return msg;
        }

        public static void UpdateTable1092()
        {
            if (!DbHelperSQL.TabExists("Pfinger"))
            {
                StringBuilder Pstr = new StringBuilder();
                Pstr.Append(" create table Pfinger (");
                Pstr.Append(" Pid int  IDENTITY (1, 1)  primary key not null, ");
                Pstr.Append(" Psnum nvarchar(50),");
                Pstr.Append(" Pspd decimal(18, 2),");
                Pstr.Append(" Pyear int,");
                Pstr.Append(" Pmonth int,");
                Pstr.Append(" Pdate datetime,");
                Pstr.Append(" Pdegree int");
                Pstr.Append(" )");

                DbHelperSQL.ExecuteSql(Pstr.ToString());
            }
        }

        public static void UpdateTable1093()
        {
            string RoomTable = "Room";
            string Rlockstr = "Rip";
            if (!DbHelperSQL.ColumnExists(RoomTable, Rlockstr))
            {
                DbHelperSQL.AddColumn(RoomTable, Rlockstr, "nvarchar(50)", -1);
            }
        }

        public static void UpdateTable1094()
        {
            string SigninTable = "Signin";
            string Qmachinestr = "Qmachine";
            if (!DbHelperSQL.ColumnExists(SigninTable, Qmachinestr))
            {
                DbHelperSQL.AddColumn(SigninTable, Qmachinestr, "nvarchar(50)", -1);
            }
        }

        public static void UpdateTable1095()
        {
            string QuizGradeTable = "QuizGrade";
            string Qhidstr = "Qhid";
            string Qonlystr = "Qonly";
            string Qmorestr = "Qmore";
            string Qjudgestr = "Qjudge";
            string Qopenstr = "Qopen";
            string Qanswerstr = "Qanswer";
            if (!DbHelperSQL.ColumnExists(QuizGradeTable, Qhidstr))
            {
                DbHelperSQL.AddColumn(QuizGradeTable, Qhidstr, "int", -1);
            }
            if (!DbHelperSQL.ColumnExists(QuizGradeTable, Qonlystr))
            {
                DbHelperSQL.AddColumn(QuizGradeTable, Qonlystr, "int", -1);
            }
            if (!DbHelperSQL.ColumnExists(QuizGradeTable, Qmorestr))
            {
                DbHelperSQL.AddColumn(QuizGradeTable, Qmorestr, "int", -1);
            }
            if (!DbHelperSQL.ColumnExists(QuizGradeTable, Qjudgestr))
            {
                DbHelperSQL.AddColumn(QuizGradeTable, Qjudgestr, "int", -1);
            }
            if (!DbHelperSQL.ColumnExists(QuizGradeTable, Qopenstr))
            {
                DbHelperSQL.AddColumn(QuizGradeTable, Qopenstr, "bit", 0);
            }
            if (!DbHelperSQL.ColumnExists(QuizGradeTable, Qanswerstr))
            {
                DbHelperSQL.AddColumn(QuizGradeTable, Qanswerstr, "bit", 1);
            }
            if (!DbHelperSQL.TabExists("Summary"))
            {
                StringBuilder Pstr = new StringBuilder();
                Pstr.Append(" create table Summary (");
                Pstr.Append(" Sid int  IDENTITY (1, 1)  primary key not null, ");
                Pstr.Append(" Scid int,");
                Pstr.Append(" Smid int,");
                Pstr.Append(" Shid int,");
                Pstr.Append(" Scontent NVARCHAR(MAX),");
                Pstr.Append(" Sdate datetime,");
                Pstr.Append(" Sgrade int,");
                Pstr.Append(" Sclass int,");
                Pstr.Append(" Syear int,");
                Pstr.Append(" Sshow bit DEFAULT 0");
                Pstr.Append(" )");

                DbHelperSQL.ExecuteSql(Pstr.ToString());
            }
            string SummaryTable = "Summary";
            string Sshowstr = "Sshow";
            if (!DbHelperSQL.ColumnExists(SummaryTable, Sshowstr))
            {
                DbHelperSQL.AddColumn(SummaryTable, Sshowstr, "bit", 0);
            }
        }

        public static void UpdateTable1096()
        {
            string QuizTable = "Quiz";
            string Qrightstr = "Qright";
            string Qwrongstr = "Qwrong";
            string Qaccuracystr = "Qaccuracy";

            if (!DbHelperSQL.ColumnExists(QuizTable, Qrightstr))
            {
                LearnSite.BLL.QuizGrade qgbll = new BLL.QuizGrade();
                qgbll.DeleteNull();//删除更新前空字段记录

                DbHelperSQL.AddColumn(QuizTable, Qrightstr, "int", 0);
            }
            if (!DbHelperSQL.ColumnExists(QuizTable, Qwrongstr))
            {
                DbHelperSQL.AddColumn(QuizTable, Qwrongstr, "int", 0);
            }
            if (!DbHelperSQL.ColumnExists(QuizTable, Qaccuracystr))
            {
                DbHelperSQL.AddColumn(QuizTable, Qaccuracystr, "int", 0);

                LearnSite.BLL.Quiz qbll = new BLL.Quiz();
                qbll.initQuizRW();
            }

            string ResultTable = "Result";
            string Rhistorystr = "Rhistory";
            string Rwrongstr = "Rwrong";
            if (!DbHelperSQL.ColumnExists(ResultTable, Rhistorystr))
            {
                DbHelperSQL.AddColumn(ResultTable, Rhistorystr, "NVARCHAR(MAX)", -1);
            }
            if (!DbHelperSQL.ColumnExists(ResultTable, Rwrongstr))
            {
                DbHelperSQL.AddColumn(ResultTable, Rwrongstr, "NVARCHAR(MAX)", -1);
            }
        }

        public static void UpdateTable1098()
        {
            string WorksTable = "Works";
            string Wofficestr = "Woffice";
            string Wflashstr = "Wflash";
            string Werrorstr = "Werror";
            if (!DbHelperSQL.ColumnExists(WorksTable, Wofficestr))
            {
                DbHelperSQL.AddColumn(WorksTable, Wofficestr, "bit", 0);
            }
            if (!DbHelperSQL.ColumnExists(WorksTable, Wflashstr))
            {
                DbHelperSQL.AddColumn(WorksTable, Wflashstr, "bit", 0);
            }
            if (!DbHelperSQL.ColumnExists(WorksTable, Werrorstr))
            {
                DbHelperSQL.AddColumn(WorksTable, Werrorstr, "bit", 0);
                LearnSite.BLL.Works wbll = new BLL.Works();
                wbll.UpdateWoffice();
            }
        }

        public static void UpdateTable1100()
        {
            string ResultTable = "Result";
            string Rgradestr = "Rgrade";
            string Rtermstr = "Rterm";
            if (!DbHelperSQL.ColumnExists(ResultTable, Rgradestr))
            {
                DbHelperSQL.AddColumn(ResultTable, Rgradestr, "int", 0);
            }
            if (!DbHelperSQL.ColumnExists(ResultTable, Rtermstr))
            {
                DbHelperSQL.AddColumn(ResultTable, Rtermstr, "int", 0);
            }

            string PfingerTable = "Pfinger";
            string PtyperTable = "Ptyper";
            string Pgradestr = "Pgrade";
            string Ptermstr = "Pterm";
            if (!DbHelperSQL.ColumnExists(PfingerTable, Pgradestr))
            {
                DbHelperSQL.AddColumn(PfingerTable, Pgradestr, "int", 0);
            }
            if (!DbHelperSQL.ColumnExists(PfingerTable, Ptermstr))
            {
                DbHelperSQL.AddColumn(PfingerTable, Ptermstr, "int", 0);
            }
            //两张表，相同的字段
            if (!DbHelperSQL.ColumnExists(PtyperTable, Pgradestr))
            {
                DbHelperSQL.AddColumn(PtyperTable, Pgradestr, "int", 0);
            }
            if (!DbHelperSQL.ColumnExists(PtyperTable, Ptermstr))
            {
                DbHelperSQL.AddColumn(PtyperTable, Ptermstr, "int", 0);
            }
        }

        public static void UpdateTable1101()
        {
            string NotSignTable = "NotSign";
            string Ngradestr = "Ngrade";
            string Ntermstr = "Nterm";
            if (!DbHelperSQL.ColumnExists(NotSignTable, Ngradestr))
            {
                DbHelperSQL.AddColumn(NotSignTable, Ngradestr, "int", -1);
            }
            if (!DbHelperSQL.ColumnExists(NotSignTable, Ntermstr))
            {
                DbHelperSQL.AddColumn(NotSignTable, Ntermstr, "int", -1);

                LearnSite.BLL.NotSign nbll = new BLL.NotSign();
                nbll.upgradefix();//从2011年9月到10月
            }
        }

        public static void UpdateTable1102()
        {
            string stustable = "Students";
            string Sfscore = "Sfscore";//英文指法输入成绩统计字段
            if (!DbHelperSQL.ColumnExists(stustable, Sfscore))
            {
                DbHelperSQL.AddColumn(stustable, Sfscore, "int", 0);
                LearnSite.BLL.Students sbll = new BLL.Students();
                sbll.InitSfscore();
            }

            string TermTotaltable = "TermTotal";
            string Tfscore = "Tfscore";//英文指法输入成绩统计字段
            if (!DbHelperSQL.ColumnExists(TermTotaltable, Tfscore))
            {
                DbHelperSQL.AddColumn(TermTotaltable, Tfscore, "int", 0);
            }
        }

        public static void UpdateTable1103()
        {
            if (!DbHelperSQL.TabExists("DelStudents"))
            {
                StringBuilder Dstr = new StringBuilder();
                Dstr.Append(" create table DelStudents (");
                Dstr.Append(" Did int  IDENTITY (1, 1)  primary key not null, ");
                Dstr.Append(" Dnum nvarchar(50),");
                Dstr.Append(" Dyear int,");
                Dstr.Append(" Dgrade int,");
                Dstr.Append(" Dclass int,");
                Dstr.Append(" Dname nvarchar(50),");
                Dstr.Append(" Dsex nvarchar(2),");
                Dstr.Append(" Daddress nvarchar(200),");
                Dstr.Append(" Dphone nvarchar(50),");
                Dstr.Append(" Dparents nvarchar(50),");
                Dstr.Append(" Dheadtheacher nvarchar(50)");
                Dstr.Append(" )");

                DbHelperSQL.ExecuteSql(Dstr.ToString());
            }
        }

        public static void UpdateTable1105()
        {
            if (!DbHelperSQL.TabExists("Gauge"))
            {
                StringBuilder Gstr = new StringBuilder();
                Gstr.Append(" create table Gauge (");
                Gstr.Append(" Gid int  IDENTITY (1, 1)  primary key not null, ");
                Gstr.Append(" Ghid int,");
                Gstr.Append(" Gtype nvarchar(50),");
                Gstr.Append(" Gtitle nvarchar(50),");
                Gstr.Append(" Gcount int,");
                Gstr.Append(" Gdate datetime");
                Gstr.Append(" )");

                DbHelperSQL.ExecuteSql(Gstr.ToString());
            }

            if (!DbHelperSQL.TabExists("GaugeItem"))
            {
                StringBuilder Mstr = new StringBuilder();
                Mstr.Append(" create table GaugeItem (");
                Mstr.Append(" Mid int  IDENTITY (1, 1)  primary key not null, ");
                Mstr.Append(" Mgid int,");
                Mstr.Append(" Mitem nvarchar(50),");
                Mstr.Append(" Mscore int,");
                Mstr.Append(" Msort int");
                Mstr.Append(" )");

                DbHelperSQL.ExecuteSql(Mstr.ToString());
            }

            if (!DbHelperSQL.TabExists("GaugeFeedback"))
            {
                StringBuilder Fstr = new StringBuilder();
                Fstr.Append(" create table GaugeFeedback (");
                Fstr.Append(" Fid int  IDENTITY (1, 1)  primary key not null, ");
                Fstr.Append(" Fnum nvarchar(50),");
                Fstr.Append(" Fgrade int,");
                Fstr.Append(" Fclass int,");
                Fstr.Append(" Fcid int,");
                Fstr.Append(" Fmid int,");
                Fstr.Append(" Fwid int,");
                Fstr.Append(" Fgid int,");
                Fstr.Append(" Fselect nvarchar(50),");
                Fstr.Append(" Fscore int,");
                Fstr.Append(" Fgood bit DEFAULT 0,");
                Fstr.Append(" Fdate datetime");
                Fstr.Append(" )");

                DbHelperSQL.ExecuteSql(Fstr.ToString());
            }

            string MissionTable = "Mission";
            string Mgidstr = "Mgid";
            if (!DbHelperSQL.ColumnExists(MissionTable, Mgidstr))
            {
                DbHelperSQL.AddColumn(MissionTable, Mgidstr, "int", 0);
                LearnSite.BLL.Mission mbll = new BLL.Mission();
                mbll.UpdateMgid();
            }

            string RoomTable = "Room";
            string Rgaugestr = "Rgauge";
            if (!DbHelperSQL.ColumnExists(RoomTable, Rgaugestr))
            {
                DbHelperSQL.AddColumn(RoomTable, Rgaugestr, "bit", 0);
                LearnSite.BLL.Room rbll = new BLL.Room();
                rbll.UpdateRgauge();
            }

            string WorksTable = "Works";
            string Wfscorestr = "Wfscore";
            if (!DbHelperSQL.ColumnExists(WorksTable, Wfscorestr))
            {
                DbHelperSQL.AddColumn(WorksTable, Wfscorestr, "int", 0);
                LearnSite.BLL.Works wbll = new BLL.Works();
                wbll.InitWfscore();
            }
        }

        public static void UpdateTable1106()
        {
            string Coursestable = "Courses";
            string Cdelete = "Cdelete";//学案删除标志字段
            if (!DbHelperSQL.ColumnExists(Coursestable, Cdelete))
            {
                DbHelperSQL.AddColumn(Coursestable, Cdelete, "bit", 0);
                BLL.Courses cbll = new BLL.Courses();
                cbll.InitCdelete();
            }
            string Missiontable = "Mission";
            string Mdelete = "Mdelete";//学案删除标志字段
            if (!DbHelperSQL.ColumnExists(Missiontable, Mdelete))
            {
                DbHelperSQL.AddColumn(Missiontable, Mdelete, "bit", 0);
                BLL.Mission mbll = new BLL.Mission();
                mbll.InitMdelete();
            }
        }
        public static void UpdateTable1107()
        {
            string SoftTabel = "Soft";
            string Fhid = "Fhid";
            if (!DbHelperSQL.ColumnExists(SoftTabel, Fhid))
            {
                DbHelperSQL.AddColumn(SoftTabel, Fhid, "int", 0);
            }

            string SigninTabel = "Signin";
            string Qgroup = "Qgroup";
            string Qgscore = "Qgscore";
            if (!DbHelperSQL.ColumnExists(SigninTabel, Qgroup))
            {
                DbHelperSQL.AddColumn(SigninTabel, Qgroup, "nvarchar(50)", -1);
            }
            if (!DbHelperSQL.ColumnExists(SigninTabel, Qgscore))
            {
                DbHelperSQL.AddColumn(SigninTabel, Qgscore, "int", 0);
            }
        }

        public static void UpdateTable1108()
        {
            string TopicReplyTabel = "TopicReply";
            string Rcid = "Rcid";
            string Rclass = "Rclass";
            LearnSite.BLL.TopicReply rbll = new BLL.TopicReply();
            if (!DbHelperSQL.ColumnExists(TopicReplyTabel, Rcid))
            {
                DbHelperSQL.AddColumn(TopicReplyTabel, Rcid, "int", 0);
                rbll.InitRcid();
            }
            if (!DbHelperSQL.ColumnExists(TopicReplyTabel, Rclass))
            {
                DbHelperSQL.AddColumn(TopicReplyTabel, Rclass, "int", 0);
                rbll.InitRclass();
            }
        }
        public static void UpdateTable1109()
        {
            if (!DbHelperSQL.TabExists("Survey"))
            {
                StringBuilder Vstr = new StringBuilder();
                Vstr.Append(" create table Survey (");
                Vstr.Append(" Vid int  IDENTITY (1, 1)  primary key not null, ");
                Vstr.Append(" Vcid int,");
                Vstr.Append(" Vhid int,");
                Vstr.Append(" Vtitle nvarchar(50),");
                Vstr.Append(" Vcontent NVARCHAR(MAX),");
                Vstr.Append(" Vtype int DEFAULT 0,");
                Vstr.Append(" Vtotal int DEFAULT 0,");
                Vstr.Append(" Vscore int DEFAULT 0,");
                Vstr.Append(" Vaverage int,");
                Vstr.Append(" Vclose bit DEFAULT 0,");
                Vstr.Append(" Vpoint bit DEFAULT 0,");
                Vstr.Append(" Venableai bit DEFAULT 0,");
                Vstr.Append(" Vdate datetime");
                Vstr.Append(" )");

                DbHelperSQL.ExecuteSql(Vstr.ToString());
            }

            if (!DbHelperSQL.TabExists("SurveyClass"))
            {
                StringBuilder Ystr = new StringBuilder();
                Ystr.Append(" create table SurveyClass (");
                Ystr.Append(" Yid int  IDENTITY (1, 1)  primary key not null, ");
                Ystr.Append(" Yyear int,");
                Ystr.Append(" Ygrade int,");
                Ystr.Append(" Yclass int,");
                Ystr.Append(" Yterm int,");
                Ystr.Append(" Ycid int,");
                Ystr.Append(" Yvid int,");
                Ystr.Append(" Yselect NVARCHAR(MAX),");
                Ystr.Append(" Ycount NVARCHAR(MAX),");
                Ystr.Append(" Yscore int,");
                Ystr.Append(" Ydate datetime");
                Ystr.Append(" )");

                DbHelperSQL.ExecuteSql(Ystr.ToString());
            }

            if (!DbHelperSQL.TabExists("SurveyFeedback"))
            {
                StringBuilder Fstr = new StringBuilder();
                Fstr.Append(" create table SurveyFeedback (");
                Fstr.Append(" Fid int  IDENTITY (1, 1)  primary key not null, ");
                Fstr.Append(" Fnum nvarchar(50),");
                Fstr.Append(" Fyear int,");
                Fstr.Append(" Fgrade int,");
                Fstr.Append(" Fclass int,");
                Fstr.Append(" Fterm int,");
                Fstr.Append(" Fcid int,");
                Fstr.Append(" Fvid int,");
                Fstr.Append(" Fvtype int DEFAULT 0,");
                Fstr.Append(" Fselect NVARCHAR(MAX),");
                Fstr.Append(" Fscore int DEFAULT 0,");
                Fstr.Append(" Fdate datetime");
                Fstr.Append(" )");

                DbHelperSQL.ExecuteSql(Fstr.ToString());
            }

            if (!DbHelperSQL.TabExists("SurveyItem"))
            {
                StringBuilder Mstr = new StringBuilder();
                Mstr.Append(" create table SurveyItem (");
                Mstr.Append(" Mid int  IDENTITY (1, 1)  primary key not null, ");
                Mstr.Append(" Mqid int,");
                Mstr.Append(" Mvid int,");
                Mstr.Append(" Mitem NVARCHAR(MAX),");
                Mstr.Append(" Mscore int DEFAULT 0,");
                Mstr.Append(" Mcount int DEFAULT 0");
                Mstr.Append(" )");

                DbHelperSQL.ExecuteSql(Mstr.ToString());
            }

            if (!DbHelperSQL.TabExists("SurveyQuestion"))
            {
                StringBuilder Qstr = new StringBuilder();
                Qstr.Append(" create table SurveyQuestion (");
                Qstr.Append(" Qid int  IDENTITY (1, 1)  primary key not null, ");
                Qstr.Append(" Qvid int,");
                Qstr.Append(" Qcid int,");
                Qstr.Append(" Qtitle NVARCHAR(MAX),");
                Qstr.Append(" Qcount int DEFAULT 0");
                Qstr.Append(" )");

                DbHelperSQL.ExecuteSql(Qstr.ToString());
            }
        }
        private static void UpdateOldThing()
        {
            string mysql = "update Works set Wterm=Cterm from Works,Courses where Wcid=cid";
            DbHelperSQL.ExecuteSql(mysql);
            string mysql2 = "update Works set Wgrade=Cobj from Works,Courses where Wcid=cid";
            DbHelperSQL.ExecuteSql(mysql2);
        }
        /// <summary>
        /// 建立学号索引
        /// </summary>
        public static void CreatIndex()
        {
            DateTime today = DateTime.Now;
            string dd = today.Year.ToString() + today.Month.ToString() + today.Day.ToString();
            string iwnum = "create index Wnum+" + dd + " on Works (Wnum asc)";
            DbHelperSQL.CreatIndex(iwnum);

            string iFnum = "create index Fnum+" + dd + "  on SurveyFeedback (Fnum asc)";
            DbHelperSQL.CreatIndex(iFnum);

            string iRsnum = "create index Rsnum+" + dd + "  on TopicReply (Rsnum asc)";
            DbHelperSQL.CreatIndex(iRsnum);

            string iSnum = "create index Snum+" + dd + "  on Students (Snum asc)";
            DbHelperSQL.CreatIndex(iSnum);

            string iQnum = "create index Qnum+" + dd + "  on Signin (Qnum asc)";
            DbHelperSQL.CreatIndex(iQnum);

            string ilnum = "create index Rnum+" + dd + "  on Result (Rnum asc)";
            DbHelperSQL.CreatIndex(ilnum);

            string iPsnum = "create index Psnum+" + dd + "  on Ptyper (Psnum asc)";
            DbHelperSQL.CreatIndex(iPsnum);

            string iGsnum = "create index Psnum+" + dd + "  on Pfinger (Psnum asc)";
            DbHelperSQL.CreatIndex(iGsnum);

            string iFgnum = "create index Fnum+" + dd + "  on GaugeFeedback (Fnum asc)";
            DbHelperSQL.CreatIndex(iFgnum);

        }


        public static void UpdateTable1110()
        {
            string stustable = "Students";
            string Svscore = "Svscore";//课堂调查测验成绩统计字段
            if (!DbHelperSQL.ColumnExists(stustable, Svscore))
            {
                DbHelperSQL.AddColumn(stustable, Svscore, "int", 0);
                LearnSite.BLL.Students sbll = new BLL.Students();
                sbll.InitSvscore();
            }

            string RoomTable = "Room";
            string RgroupMaxstr = "RgroupMax";//班级小组人数上限
            if (!DbHelperSQL.ColumnExists(RoomTable, RgroupMaxstr))
            {
                DbHelperSQL.AddColumn(RoomTable, RgroupMaxstr, "int", 0);
                LearnSite.BLL.Room rbll = new BLL.Room();
                rbll.UpdateRgroupMax();
            }

            string TermTotalTable = "TermTotal";
            string Tvscorestr = "Tvscore";//学期存档中的课堂调查测验成绩统计字段
            string Tsidstr = "Tsid";
            if (!DbHelperSQL.ColumnExists(TermTotalTable, Tvscorestr))
            {
                DbHelperSQL.AddColumn(TermTotalTable, Tvscorestr, "int", 0);
                CreatIndex();//放这一次性使用
            }
            if (!DbHelperSQL.ColumnExists(TermTotalTable, Tsidstr))
            {
                DbHelperSQL.AddColumn(TermTotalTable, Tsidstr, "int", 0);
                UpdateOldThing();
                string mysql = "update TermTotal set Tsid=Sid from TermTotal,Students where Tnum=Snum";
                DbHelperSQL.ExecuteSql(mysql);
            }
        }
        /// <summary>
        /// 所有有关成绩的表全部增加学生ID编号字段，方便快速查询
        /// </summary>
        public static void UpdateTable1200()
        {
            string WorksTable = "Works";
            string Wclassstr = "Wclass";
            string Wsidstr = "Wsid";
            string Wnamestr = "Wname";
            string Wyearstr = "Wyear";
            if (!DbHelperSQL.ColumnExists(WorksTable, Wclassstr))
            {
                DbHelperSQL.AddColumn(WorksTable, Wclassstr, "int", 0);
            }
            if (!DbHelperSQL.ColumnExists(WorksTable, Wsidstr))
            {
                DbHelperSQL.AddColumn(WorksTable, Wsidstr, "int", 0);
            }
            if (!DbHelperSQL.ColumnExists(WorksTable, Wnamestr))
            {
                DbHelperSQL.AddColumn(WorksTable, Wnamestr, "nvarchar(50)", -1);
                string mysqla = "update Works set Wsid=Sid,Wclass=Sclass,Wname=Sname from Works,Students where Wnum=Snum";
                DbHelperSQL.ExecuteSql(mysqla);
            }
            if (!DbHelperSQL.ColumnExists(WorksTable, Wyearstr))
            {
                DbHelperSQL.AddColumn(WorksTable, Wyearstr, "int", 0);
                string mysqla = "update Works set Wyear=Syear from Works,Students where Wnum=Snum";
                DbHelperSQL.ExecuteSql(mysqla);
            }

            string SurveyFeedbackTable = "SurveyFeedback";
            string Fsidstr = "Fsid";
            if (!DbHelperSQL.ColumnExists(SurveyFeedbackTable, Fsidstr))
            {
                DbHelperSQL.AddColumn(SurveyFeedbackTable, Fsidstr, "int", 0);
                string mysqlb = "update SurveyFeedback set Fsid=Sid from SurveyFeedback,Students where Fnum=Snum";
                DbHelperSQL.ExecuteSql(mysqlb);
            }

            string TopicReplyTable = "TopicReply";
            string Rsidstr = "Rsid";
            string Ryearstr = "Ryear";
            if (!DbHelperSQL.ColumnExists(TopicReplyTable, Rsidstr))
            {
                DbHelperSQL.AddColumn(TopicReplyTable, Rsidstr, "int", 0);
                string mysqlc = "update TopicReply set Rsid=Sid from TopicReply,Students where Rsnum=Snum";
                DbHelperSQL.ExecuteSql(mysqlc);
            }
            if (!DbHelperSQL.ColumnExists(TopicReplyTable, Ryearstr))
            {
                DbHelperSQL.AddColumn(TopicReplyTable, Ryearstr, "int", 0);
                string mysqlc = "update TopicReply set Ryear=Syear from TopicReply,Students where Rsnum=Snum";
                DbHelperSQL.ExecuteSql(mysqlc);
            }

            string SigninTable = "Signin";
            string Qsidstr = "Qsid";
            string Qnamestr = "Qname";
            string Qclassstr = "Qclass";
            string Qsyearstr = "Qsyear";
            if (!DbHelperSQL.ColumnExists(SigninTable, Qsidstr))
            {
                DbHelperSQL.AddColumn(SigninTable, Qsidstr, "int", 0);
            }
            if (!DbHelperSQL.ColumnExists(SigninTable, Qnamestr))
            {
                DbHelperSQL.AddColumn(SigninTable, Qnamestr, "nvarchar(50)", -1);
            }
            if (!DbHelperSQL.ColumnExists(SigninTable, Qclassstr))
            {
                DbHelperSQL.AddColumn(SigninTable, Qclassstr, "int", 0);
                string mysql = "update Signin set Qsid=Sid,Qclass=Sclass,Qname=Sname from Signin,Students where Qnum=Snum";
                DbHelperSQL.ExecuteSql(mysql);
            }
            if (!DbHelperSQL.ColumnExists(SigninTable, Qsyearstr))
            {
                DbHelperSQL.AddColumn(SigninTable, Qsyearstr, "int", 0);
                string mysql = "update Signin set Qsyear=Syear from Signin,Students where Qnum=Snum";
                DbHelperSQL.ExecuteSql(mysql);
            }

            string ResultTable = "Result";
            string Rtsidstr = "Rsid";
            if (!DbHelperSQL.ColumnExists(ResultTable, Rtsidstr))
            {
                DbHelperSQL.AddColumn(ResultTable, Rtsidstr, "int", 0);
                string mysqle = "update Result set Rsid=Sid from Result,Students where Rnum=Snum";
                DbHelperSQL.ExecuteSql(mysqle);
            }

            string PtyperTable = "Ptyper";
            string Psidstr = "Psid";
            if (!DbHelperSQL.ColumnExists(PtyperTable, Psidstr))
            {
                DbHelperSQL.AddColumn(PtyperTable, Psidstr, "int", 0);
                string mysqlf = "update Ptyper set Psid=Sid from Ptyper,Students where Psnum=Snum";
                DbHelperSQL.ExecuteSql(mysqlf);
            }

            string PfingerTable = "Pfinger";
            string Pfsidstr = "Psid";
            if (!DbHelperSQL.ColumnExists(PfingerTable, Pfsidstr))
            {
                DbHelperSQL.AddColumn(PfingerTable, Pfsidstr, "int", 0);
                string mysqlg = "update Pfinger set Psid=Sid from Pfinger,Students where Psnum=Snum";
                DbHelperSQL.ExecuteSql(mysqlg);
            }

            string GaugeFeedbackTable = "GaugeFeedback";
            string Fgsidstr = "Fsid";
            if (!DbHelperSQL.ColumnExists(GaugeFeedbackTable, Fgsidstr))
            {
                DbHelperSQL.AddColumn(GaugeFeedbackTable, Fgsidstr, "int", 0);
                string mysqlh = "update GaugeFeedback set Fsid=Sid from GaugeFeedback,Students where Fnum=Snum";
                DbHelperSQL.ExecuteSql(mysqlh);
            }

            string WorksDiscussTable = "WorksDiscuss";
            string Dsidstr = "Dsid";
            if (!DbHelperSQL.ColumnExists(WorksDiscussTable, Dsidstr))
            {
                DbHelperSQL.AddColumn(WorksDiscussTable, Dsidstr, "int", 0);
                string mysqlj = "update WorksDiscuss set Dsid=Sid from WorksDiscuss,Students where Dsnum=Snum";
                DbHelperSQL.ExecuteSql(mysqlj);
            }
        }

        public static void UpdateTable1201()
        {
            string RoomTable = "Room";
            string Rclasseditstr = "Rclassedit";//班级修改
            string Rphotoeditstr = "Rphotoedit";//班级修改
            string Rsexeditstr = "Rsexedit";//班级修改
            string Rnameeditstr = "Rnameedit";//班级修改

            if (!DbHelperSQL.ColumnExists(RoomTable, Rclasseditstr))
            {
                DbHelperSQL.AddColumn(RoomTable, Rclasseditstr, "bit", 0);
            }

            if (!DbHelperSQL.ColumnExists(RoomTable, Rphotoeditstr))
            {
                DbHelperSQL.AddColumn(RoomTable, Rphotoeditstr, "bit", 0);
            }

            if (!DbHelperSQL.ColumnExists(RoomTable, Rsexeditstr))
            {
                DbHelperSQL.AddColumn(RoomTable, Rsexeditstr, "bit", 0);
            }

            if (!DbHelperSQL.ColumnExists(RoomTable, Rnameeditstr))
            {
                DbHelperSQL.AddColumn(RoomTable, Rnameeditstr, "bit", 0);
                string mysql = "update Room set Rclassedit=0,Rphotoedit=0,Rsexedit=0,Rnameedit=0 where Rclassedit is null";
                DbHelperSQL.ExecuteSql(mysql);
            }
        }

        public static void UpdateTable1202()
        {
            string CoursesTable = "Courses";
            string Cgoodstr = "Cgood";
            if (!DbHelperSQL.ColumnExists(CoursesTable, Cgoodstr))
            {
                DbHelperSQL.AddColumn(CoursesTable, Cgoodstr, "bit", 1);
                string mysqlb = "update Courses set Cgood=1 where Cgood is null";
                DbHelperSQL.ExecuteSql(mysqlb);
            }
        }

        public static void UpdateTable1203()
        {
            if (!DbHelperSQL.TabExists("ListMenu"))
            {
                StringBuilder Lstr = new StringBuilder();
                Lstr.Append(" create table ListMenu (");
                Lstr.Append(" Lid int  IDENTITY (1, 1)  primary key not null, ");
                Lstr.Append(" Lcid int,");
                Lstr.Append(" Lsort int  DEFAULT 0,");
                Lstr.Append(" Ltype int,");
                Lstr.Append(" Lxid int,");
                Lstr.Append(" Lshow bit DEFAULT 1,");
                Lstr.Append(" Ltitle nvarchar(50)");
                Lstr.Append(" )");

                DbHelperSQL.ExecuteSql(Lstr.ToString());
                LearnSite.BLL.ListMenu lbll = new BLL.ListMenu();
                lbll.initbuildmenu();//将旧学案更新到导航表
            }
            string SurveyItemTable = "SurveyItem";
            string Mcidstr = "Mcid";
            if (!DbHelperSQL.ColumnExists(SurveyItemTable, Mcidstr))
            {
                DbHelperSQL.AddColumn(SurveyItemTable, Mcidstr, "int", -1);
                string mysqlb = "update SurveyItem set Mcid=Qcid from SurveyItem,SurveyQuestion where Mqid=Qid ";
                DbHelperSQL.ExecuteSql(mysqlb);
            }
        }
        public static void UpdateTable1205()
        {
            string RoomTable = "Room";
            string RcidStr = "Rcid";//班级学案选择标志
            string RopenStr = "Ropen";//公开课模式，为真则，学生登录后直接进学案导航界面

            if (!DbHelperSQL.ColumnExists(RoomTable, RcidStr))
            {
                DbHelperSQL.AddColumn(RoomTable, RcidStr, "int", -1);
            }
            if (!DbHelperSQL.ColumnExists(RoomTable, RopenStr))
            {
                DbHelperSQL.AddColumn(RoomTable, RopenStr, "bit", 0);
            }

            string TeacherTable = "Teacher";
            string HdeleteStr = "Hdelete";//教师账号删除标志

            if (!DbHelperSQL.ColumnExists(TeacherTable, HdeleteStr))
            {
                DbHelperSQL.AddColumn(TeacherTable, HdeleteStr, "bit", 0);
            }
        }
        /// <summary>
        /// 无条件修补
        /// 将导航活动中不存在的活动标志为删除状态
        /// 根据学号同步一下作品表中的年级与班级跟学生表一致
        /// </summary>
        public static void UpdateTable1205a()
        {
            string mysql = "update Mission set Mdelete=1 where Mid not in (select Lxid from ListMenu where Ltype=1)";
            DbHelperSQL.ExecuteSql(mysql);//将导航活动中不存在的活动标志为删除状态
            string tsql = "update Teacher set Hdelete=0 where Hdelete is null";
            DbHelperSQL.ExecuteSql(tsql);//将原老师账号删除标志初始化
        }

        public static void UpdateTable1206()
        {
            string TeacherTable = "Teacher";
            string HcountStr = "Hcount";//教师学案数

            if (!DbHelperSQL.ColumnExists(TeacherTable, HcountStr))
            {
                DbHelperSQL.AddColumn(TeacherTable, HcountStr, "int", 0);

                LearnSite.DBUtility.UpdateGrade.UpdateTable1205a();//再修复一次旧的；
            }
        }


        public static void UpdateTable1207()
        {
            if (!DbHelperSQL.TabExists("House"))
            {
                StringBuilder Hstr = new StringBuilder();
                Hstr.Append(" create table House (");
                Hstr.Append(" Hid int  IDENTITY (1, 1)  primary key not null, ");
                Hstr.Append(" Hname nvarchar(50),");
                Hstr.Append(" Hseat NVARCHAR(MAX)");
                Hstr.Append(" )");

                DbHelperSQL.ExecuteSql(Hstr.ToString());//创建机房表
            }

            if (!DbHelperSQL.TabExists("Ip"))
            {
                StringBuilder istr = new StringBuilder();
                istr.Append(" create table Ip (");
                istr.Append(" Iid int  IDENTITY (1, 1)  primary key not null, ");
                istr.Append(" Ihid int,");
                istr.Append(" Inum int,");
                istr.Append(" Iip nvarchar(50)");
                istr.Append(" )");

                DbHelperSQL.ExecuteSql(istr.ToString());
            }
        }

        public static void UpdateTable1208()
        {
            string RoomTable = "Room";
            string RseatStr = "Rseat";//班级学案选择标志

            if (!DbHelperSQL.ColumnExists(RoomTable, RseatStr))
            {
                DbHelperSQL.AddColumn(RoomTable, RseatStr, "int", 0);
            }
        }
        public static void Updatefingertyper1208()
        {
            //2012-11-21发现打字和指法成绩更新时未更新当前所在年级及学期
            int term = Int32.Parse(LearnSite.Common.XmlHelp.GetTerm());
            string mysql = "update Pfinger set Pgrade=Sgrade,Pterm=" + term + " from Pfinger,Students where Psnum=Snum and Pdate between '2012-08-30'and '2013-02-01' ";
            DbHelperSQL.ExecuteSql(mysql);
            string sqlstr = "update Ptyper set Pgrade=Sgrade,Pterm=" + term + " from Ptyper,Students where Psnum=Snum and Pdate between '2012-08-30'and '2013-02-01' ";
            DbHelperSQL.ExecuteSql(sqlstr);
        }
        public static void UpdateTable1209()
        {
            string stustable = "Students";
            string Sgtitle = "Sgtitle";//小组名称
            if (!DbHelperSQL.ColumnExists(stustable, Sgtitle))
            {
                DbHelperSQL.AddColumn(stustable, Sgtitle, "nvarchar(50)", -1);
                LearnSite.BLL.Students sbll = new BLL.Students();
                sbll.InitSgtitle();
            }
        }
        public static void UpdateTable1210()
        {
            string termtable = "TermTotal";
            string Tyear = "Tyear";//入学年度
            string Tclass = "Tclass";//班级
            string Tname = "Tname";//姓名 因为历史存档所以增加
            if (!DbHelperSQL.ColumnExists(termtable, Tyear))
            {
                DbHelperSQL.AddColumn(termtable, Tyear, "int", -1);
            }
            if (!DbHelperSQL.ColumnExists(termtable, Tclass))
            {
                DbHelperSQL.AddColumn(termtable, Tclass, "int", -1);
            }
            if (!DbHelperSQL.ColumnExists(termtable, Tname))
            {
                DbHelperSQL.AddColumn(termtable, Tname, "nvarchar(50)", -1);

                LearnSite.BLL.TermTotal tbll = new BLL.TermTotal();
                tbll.initTyearTclassTname();
            }
            string SignTable = "Signin";
            string Qcid = "Qcid";
            if (!DbHelperSQL.ColumnExists(SignTable, Qcid))
            {
                DbHelperSQL.AddColumn(SignTable, Qcid, "int", -1);
            }
            string GroupWorkTable = "GroupWork";
            string Ggroup = "Ggroup";
            if (!DbHelperSQL.ColumnExists(GroupWorkTable, Ggroup))
            {
                DbHelperSQL.AddColumn(GroupWorkTable, Ggroup, "int", -1);
                LearnSite.BLL.GroupWork gbll = new BLL.GroupWork();
                gbll.initGgroup();
            }
            string RoomTable = "Room";
            string Rshare = "Rshare";
            string Rpwdsee = "Rpwdsee";
            string Rgroupshare = "Rgroupshare";
            if (!DbHelperSQL.ColumnExists(RoomTable, Rshare))
            {
                DbHelperSQL.AddColumn(RoomTable, Rshare, "bit", 0);
            }
            if (!DbHelperSQL.ColumnExists(RoomTable, Rpwdsee))
            {
                DbHelperSQL.AddColumn(RoomTable, Rpwdsee, "bit", 0);
                LearnSite.BLL.Room rbll = new BLL.Room();
                rbll.initRshare();
                rbll.initRpwdsee();//初始化
            }
            if (!DbHelperSQL.ColumnExists(RoomTable, Rgroupshare))
            {
                DbHelperSQL.AddColumn(RoomTable, Rgroupshare, "bit", 0);
                LearnSite.BLL.Room rbll = new BLL.Room();
                rbll.initRgroupshare();
            }

            if (!DbHelperSQL.TabExists("ShareDisk"))
            {
                StringBuilder Lstr = new StringBuilder();
                Lstr.Append(" create table ShareDisk (");
                Lstr.Append(" Kid int  IDENTITY (1, 1)  primary key not null, ");
                Lstr.Append(" Kown bit DEFAULT 0,");
                Lstr.Append(" Kyear int,");
                Lstr.Append(" Kgrade int,");
                Lstr.Append(" Kclass int,");
                Lstr.Append(" Kgroup int,");
                Lstr.Append(" Knum nvarchar(50),");
                Lstr.Append(" Kname nvarchar(50),");
                Lstr.Append(" Kfilename nvarchar(50),");
                Lstr.Append(" Kfsize int,");
                Lstr.Append(" Kfurl  nvarchar(200),");
                Lstr.Append(" Kftpe nvarchar(50),");
                Lstr.Append(" Kfdate datetime");
                Lstr.Append(" )");

                DbHelperSQL.ExecuteSql(Lstr.ToString());
            }
        }

        public static void UpdateTable1211()
        {
            string RoomTable = "Room";
            string Rtyper = "Rtyper";
            if (!DbHelperSQL.ColumnExists(RoomTable, Rtyper))
            {
                DbHelperSQL.AddColumn(RoomTable, Rtyper, "nvarchar(200)", -1);
            }
        }

        public static void UpdateTable1212()
        {
            string Coursestable = "Courses";
            string Cold = "Cold";//学案删除标志字段
            if (!DbHelperSQL.ColumnExists(Coursestable, Cold))
            {
                DbHelperSQL.AddColumn(Coursestable, Cold, "bit", 0);
                BLL.Courses cbll = new BLL.Courses();
                cbll.InitCold();
            }
        }

        public static void UpdateTable1213()
        {
            string RoomTable = "Room";
            string Rreg = "Rreg";
            if (!DbHelperSQL.ColumnExists(RoomTable, Rreg))
            {
                DbHelperSQL.AddColumn(RoomTable, Rreg, "bit", 0);
                BLL.Room rbll = new BLL.Room();
                rbll.initRreg();//初始化此字段
            }
        }

        public static void Updateworkswfupload20131111()
        {
            string mysql = "update Works set Wyear=Syear from Works,Students where Wsid=Sid and Wdate >'2013-11-10' and Wdate <'2013-11-19'";
            DbHelperSQL.ExecuteSql(mysql);
        }

        public static void UpdatetopicReply20131119()
        {
            string mysql = "update TopicReply set Rcid=Tcid from TopicReply,TopicDiscuss where Rtid=Tid and Rcid=0";
            DbHelperSQL.ExecuteSql(mysql);
        }

        public static void UpdateTable1214()
        {
            if (!DbHelperSQL.TabExists("SoftCategory"))
            {
                //创建资源分类表
                StringBuilder Ystr = new StringBuilder();
                Ystr.Append(" create table SoftCategory (");
                Ystr.Append(" Yid int  IDENTITY (1, 1)  primary key not null, ");
                Ystr.Append(" Ysort int,");
                Ystr.Append(" Ytitle nvarchar(50),");
                Ystr.Append(" Ycontent nvarchar(200),");
                Ystr.Append(" Yopen bit DEFAULT 0");
                Ystr.Append(" )");
                DbHelperSQL.ExecuteSql(Ystr.ToString());
                Model.SoftCategory ymodel = new Model.SoftCategory();
                ymodel.Yopen = false;
                ymodel.Ysort = 0;
                ymodel.Ytitle = "默认分类";
                ymodel.Ycontent = "升级前的资源归档";
                BLL.SoftCategory ybll = new BLL.SoftCategory();
                ybll.Add(ymodel);
            }
            //资源表增加字段Fyid，并初始化
            string SoftTabel = "Soft";
            string Fyid = "Fyid";
            if (!DbHelperSQL.ColumnExists(SoftTabel, Fyid))
            {
                DbHelperSQL.AddColumn(SoftTabel, Fyid, "int", 1);
                string mysql = "update Soft set Fyid=1 where Fyid is null";
                DbHelperSQL.ExecuteSql(mysql);
            }

        }

        public static void UpdateTable1215()
        {
            if (!DbHelperSQL.TabExists("Autonomic"))
            {
                //创建资源自主学习作品表
                StringBuilder Astr = new StringBuilder();
                Astr.Append(" create table Autonomic (");
                Astr.Append(" Aid int  IDENTITY (1, 1)  primary key not null, ");
                Astr.Append(" Asid  int,");
                Astr.Append(" Anum  nvarchar(50) ,");
                Astr.Append(" Aname nvarchar(50) ,");
                Astr.Append(" Ayid  int,");
                Astr.Append(" Afid  int,");
                Astr.Append(" Atype  nvarchar(50),");
                Astr.Append(" Afilename  nvarchar(50),");
                Astr.Append(" Aurl  nvarchar(200),");
                Astr.Append(" Alength  int,");
                Astr.Append(" Ascore  int DEFAULT 0,");
                Astr.Append(" Adate  datetime,");
                Astr.Append(" Aip  nvarchar(50),");
                Astr.Append(" Avote int DEFAULT 0,");
                Astr.Append(" Aegg  int DEFAULT 0,");
                Astr.Append(" Acheck  bit DEFAULT 0,");
                Astr.Append(" Aself  nvarchar(200),");
                Astr.Append(" Agood  bit DEFAULT 0,");
                Astr.Append(" Ayear  int,");
                Astr.Append(" Agrade  int,");
                Astr.Append(" Aclass  int,");
                Astr.Append(" Aterm  int,");
                Astr.Append(" Ahit  int DEFAULT 0,");
                Astr.Append(" Aoffice  bit DEFAULT 0,");
                Astr.Append(" Aflash  bit DEFAULT 0,");
                Astr.Append(" Aerror  bit DEFAULT 0");
                Astr.Append(" )");
                DbHelperSQL.ExecuteSql(Astr.ToString());
            }

            string studentstable = "Students";
            string Sascore = "Sascore";
            if (!DbHelperSQL.ColumnExists(studentstable, Sascore))
            {
                //增加学生表资源自主学习作品分
                DbHelperSQL.AddColumn(studentstable, Sascore, "int", 0);
            }

            //资源表增加字段Fyid，并初始化
            string SoftTabel = "Soft";
            string Fup = "Fup";
            if (!DbHelperSQL.ColumnExists(SoftTabel, Fup))
            {
                DbHelperSQL.AddColumn(SoftTabel, Fup, "bit", 0);
                string mysql = "update Soft set Fup=0 where Fup is null";
                DbHelperSQL.ExecuteSql(mysql);
            }
        }

        public static void UpdateTable1216()
        {
            string TopicReplyTable = "TopicReply";
            string Reditstr = "Redit";//允许修改
            string Ragreestr = "Ragree";//点赞数
            if (!DbHelperSQL.ColumnExists(TopicReplyTable, Reditstr))
            {
                DbHelperSQL.AddColumn(TopicReplyTable, Reditstr, "bit", 0);
                string mysql = "update TopicReply set Redit=0 where Redit is null";
                DbHelperSQL.ExecuteSql(mysql);
            }

            if (!DbHelperSQL.ColumnExists(TopicReplyTable, Ragreestr))
            {
                DbHelperSQL.AddColumn(TopicReplyTable, Ragreestr, "int", 0);
                string mysql = "update TopicReply set Ragree=0 where Ragree is null";
                DbHelperSQL.ExecuteSql(mysql);
            }
        }

        public static void UpdateTable1217()
        {
            string studentstable = "Students";
            string Skaoxu = "Skaoxu";
            if (!DbHelperSQL.ColumnExists(studentstable, Skaoxu))
            {
                DbHelperSQL.AddColumn(studentstable, Skaoxu, "nvarchar(50)", -1);
            }
        }


        public static void UpdateTable1218()
        {
            string computertable = "Computers";
            string Px = "Px";
            string Py = "Py";
            string Pm = "Pm";//电脑室名称
            if (!DbHelperSQL.ColumnExists(computertable, Px))
            {
                DbHelperSQL.AddColumn(computertable, Px, "int", 0);
            }
            if (!DbHelperSQL.ColumnExists(computertable, Py))
            {
                DbHelperSQL.AddColumn(computertable, Py, "int", 0);
            }
            if (!DbHelperSQL.ColumnExists(computertable, Pm))
            {
                DbHelperSQL.AddColumn(computertable, Pm, "nvarchar(50)", -1);
                LearnSite.BLL.Computers cbll = new BLL.Computers();
                cbll.initPxy();
            }

            string TeacherTable = "Teacher";
            string HnickStr = "Hnick";//教师昵称
            string Hroom = "Hroom";//电脑室

            if (!DbHelperSQL.ColumnExists(TeacherTable, HnickStr))
            {
                DbHelperSQL.AddColumn(TeacherTable, HnickStr, "nvarchar(50)", -1);
            }
            if (!DbHelperSQL.ColumnExists(TeacherTable, Hroom))
            {
                DbHelperSQL.AddColumn(TeacherTable, Hroom, "nvarchar(50)", -1);
                LearnSite.BLL.Teacher tbll = new BLL.Teacher();
                tbll.initHnick();
                string cfix = LearnSite.Common.WordProcess.GetMD5_8bit(DateTime.Now.ToString());//取时间加密码为前缀
                LearnSite.Common.XmlHelp.SetCookiesFix(cfix);
            }

            string studentstable = "Students";
            string Swdscore = "Swdscore";
            if (!DbHelperSQL.ColumnExists(studentstable, Swdscore))
            {
                //增加学生表作品加分
                DbHelperSQL.AddColumn(studentstable, Swdscore, "int", 0);
                LearnSite.BLL.Students sbll = new BLL.Students();
                sbll.initSwdscore();
            }
            string WorksTable = "Works";
            string Wdscore = "Wdscore";
            if (!DbHelperSQL.ColumnExists(WorksTable, Wdscore))
            {
                //增加作业表作品加分
                DbHelperSQL.AddColumn(WorksTable, Wdscore, "int", 0);
                LearnSite.BLL.Works wbll = new BLL.Works();
                wbll.initWdscore();
            }
        }

        public static void UpdateTable1220()
        {
            if (!DbHelperSQL.TabExists("TxtForm"))
            {
                //文本表单表
                StringBuilder Mstr = new StringBuilder();
                Mstr.Append(" create table TxtForm (");
                Mstr.Append(" Mid int  IDENTITY (1, 1)  primary key not null, ");
                Mstr.Append(" Mtitle nvarchar(50),");
                Mstr.Append(" Mcid int,");
                Mstr.Append(" Mcontent NVARCHAR(MAX),");
                Mstr.Append(" Mdate datetime,");
                Mstr.Append(" Mhit int,");
                Mstr.Append(" Mpublish bit DEFAULT 0,");
                Mstr.Append(" Mdelete bit DEFAULT 0");
                Mstr.Append(" )");
                DbHelperSQL.ExecuteSql(Mstr.ToString());
            }

            if (!DbHelperSQL.TabExists("TxtFormBack"))
            {
                //文本表单表
                StringBuilder Tstr = new StringBuilder();
                Tstr.Append(" create table TxtFormBack (");
                Tstr.Append(" Rid int  IDENTITY (1, 1)  primary key not null, ");
                Tstr.Append(" Rmid int,");
                Tstr.Append(" Rsnum nvarchar(50),");
                Tstr.Append(" Rsid int,");
                Tstr.Append(" Rwords NVARCHAR(MAX),");
                Tstr.Append(" Rtime datetime,");
                Tstr.Append(" Rip nvarchar(50),");
                Tstr.Append(" Rscore int DEFAULT 0,");
                Tstr.Append(" Ryear int,");
                Tstr.Append(" Rterm int,");
                Tstr.Append(" Rgrade int,");
                Tstr.Append(" Rclass int,");
                Tstr.Append(" Ragree int,");
                Tstr.Append(" )");
                DbHelperSQL.ExecuteSql(Tstr.ToString());
            }
        }


        public static void UpdateTable1222()
        {
            if (!DbHelperSQL.TabExists("Chinese"))
            {
                //拼音词语表
                StringBuilder Cstr = new StringBuilder();
                Cstr.Append(" create table Chinese (");
                Cstr.Append(" Nid int  IDENTITY (1, 1)  primary key not null, ");
                Cstr.Append(" Ntitle nvarchar(50),");
                Cstr.Append(" Ncontent NVARCHAR(MAX)");
                Cstr.Append(" )");
                DbHelperSQL.ExecuteSql(Cstr.ToString());
            }

            if (!DbHelperSQL.TabExists("Pchinese"))
            {
                StringBuilder Pstr = new StringBuilder();
                Pstr.Append(" create table Pchinese (");
                Pstr.Append(" Pid int  IDENTITY (1, 1)  primary key not null, ");
                Pstr.Append(" Psid int,");
                Pstr.Append(" Psnum nvarchar(50),");
                Pstr.Append(" Papple int DEFAULT 0,");
                Pstr.Append(" Ptotal int DEFAULT 0,");
                Pstr.Append(" Pspeed int DEFAULT 0,");
                Pstr.Append(" Pdegree int,");
                Pstr.Append(" Pyear int,");
                Pstr.Append(" Pgrade int,");
                Pstr.Append(" Pclass int,");
                Pstr.Append(" Pterm int,");
                Pstr.Append(" Pdate datetime");
                Pstr.Append(" )");

                DbHelperSQL.ExecuteSql(Pstr.ToString());
            }
            string RoomTable = "Room";
            string Rchinese = "Rchinese";
            if (!DbHelperSQL.ColumnExists(RoomTable, Rchinese))
            {
                DbHelperSQL.AddColumn(RoomTable, Rchinese, "nvarchar(200)", -1);
            }
        }


        public static void UpdateTable1226()
        {
            string studentstable = "Students";
            string Stxtform = "Stxtform";
            string Schinese = "Schinese";
            if (!DbHelperSQL.ColumnExists(studentstable, Stxtform))
            {
                //增加学生表表单分数
                DbHelperSQL.AddColumn(studentstable, Stxtform, "int", 0);
                LearnSite.BLL.Students sbll = new BLL.Students();
                sbll.initStxtform();
            }

            if (!DbHelperSQL.ColumnExists(studentstable, Schinese))
            {
                //增加学生表中文拼音分数
                DbHelperSQL.AddColumn(studentstable, Schinese, "int", 0);
                LearnSite.BLL.Students sbll = new BLL.Students();
                sbll.initSchinese();
            }

            string TermTotaltable = "TermTotal";
            string Ttxtform = "Ttxtform";
            string Tchinese = "Tchinese";
            if (!DbHelperSQL.ColumnExists(TermTotaltable, Ttxtform))
            {
                //增加统计表表单分数
                DbHelperSQL.AddColumn(TermTotaltable, Ttxtform, "int", 0);
            }

            if (!DbHelperSQL.ColumnExists(TermTotaltable, Tchinese))
            {
                //增加统计表中文拼音分数
                DbHelperSQL.AddColumn(TermTotaltable, Tchinese, "int", 0);
            }
        }
        /// <summary>
        /// 任务表 Mission增加字段Mexample实例（编程实例）
        ///        Mcategory分类（用于区分 提交页面0、描述页面1、编程页面2）
        /// 
        /// 作业表Works增加字段Wthumbnail缩略图（是/否）
        /// </summary>
        public static void UpdateTable1228()
        {
            string missiontalble = "Mission";
            string workstable = "Works";
            string Mexample = "Mexample";
            string Mcategory = "Mcategory";
            string Microworld = "Microworld";
            string Wthumbnail = "Wthumbnail";
            if (!DbHelperSQL.ColumnExists(missiontalble, Mexample))
            {
                DbHelperSQL.AddColumn(missiontalble, Mexample, "nvarchar(50)", -1);
            }
            if (!DbHelperSQL.ColumnExists(missiontalble, Mcategory))
            {
                DbHelperSQL.AddColumn(missiontalble, Mcategory, "int", 0);
                LearnSite.BLL.Mission mbll = new BLL.Mission();
                mbll.InitMcategory();//初始化字段值为0；
            }
            if (!DbHelperSQL.ColumnExists(workstable, Wthumbnail))
            {
                DbHelperSQL.AddColumn(workstable, Wthumbnail, "nvarchar(200)", -1);
            }
            if (!DbHelperSQL.ColumnExists(missiontalble, Microworld))
            {
                DbHelperSQL.AddColumn(missiontalble, Microworld, "bit", 0);
            }
        }

        public static void UpdateTable1229()
        {
            string RoomTable = "Room";
            string Rscratch = "Rscratch";
            if (!DbHelperSQL.ColumnExists(RoomTable, Rscratch))
            {
                DbHelperSQL.AddColumn(RoomTable, Rscratch, "bit", 0);
            }

        }
        public static void FixColumnSize1229()
        {
            string mysql = "alter table Works alter column Wthumbnail nvarchar(200)";
            DbHelperSQL.ExecuteSql(mysql);
        }

        public static void UpdateTable1230()
        {
            string workstable = "Works";
            string Wtitle = "Wtitle";
            if (!DbHelperSQL.ColumnExists(workstable, Wtitle))
            {
                DbHelperSQL.AddColumn(workstable, Wtitle, "nvarchar(200)", -1);
            }

        }

        public static void UpdateTable1232()
        {
            if (!DbHelperSQL.TabExists("Research"))
            {
                StringBuilder Pstr = new StringBuilder();
                Pstr.Append(" create table Research (");
                Pstr.Append(" Rid int  IDENTITY (1, 1)  primary key not null, ");
                Pstr.Append(" Rsid int,");
                Pstr.Append(" Ryear int,");
                Pstr.Append(" Rgrade int,");
                Pstr.Append(" Rclass int,");
                Pstr.Append(" Rterm int,");
                Pstr.Append(" Rlearn SmallMoney,");
                Pstr.Append(" Rplay SmallMoney,");
                Pstr.Append(" Rsleep SmallMoney,");
                Pstr.Append(" Rfree SmallMoney,");
                Pstr.Append(" Rdate datetime");
                Pstr.Append(" )");

                DbHelperSQL.ExecuteSql(Pstr.ToString());
            }

        }

        public static void UpdateTable1251()
        {
            string studentstable = "Students";
            string Stat = "Stat";
            if (!DbHelperSQL.ColumnExists(studentstable, Stat))
            {
                DbHelperSQL.AddColumn(studentstable, Stat, "bit", 0);
            }
        }

        public static void UpdateTable1252()
        {
            string workstable = "Works";
            string Weditday = "Weditday";
            if (!DbHelperSQL.ColumnExists(workstable, Weditday))
            {
                DbHelperSQL.AddColumn(workstable, Weditday, "int", 0);
            }

        }
        public static void UpdateTable1253()
        {
            string studentstable = "Students";
            string Stat = "Stenscore";
            if (!DbHelperSQL.ColumnExists(studentstable, Stat))
            {
                DbHelperSQL.AddColumn(studentstable, Stat, "int", 0);
            }

        }
        public static void UpdateTable1260()
        {
            string workstable = "Works";
            string Wdict = "Wdict";
            if (!DbHelperSQL.ColumnExists(workstable, Wdict))
            {
                DbHelperSQL.AddColumn(workstable, Wdict, "NVARCHAR(MAX)", -1);
            }
            string Wcode = "Wcode";
            if (!DbHelperSQL.ColumnExists(workstable, Wcode))
            {
                DbHelperSQL.AddColumn(workstable, Wcode, "NVARCHAR(MAX)", -1);
            }

            string RoomTable = "Room";
            string Rlogin = "Rlogin";
            if (!DbHelperSQL.ColumnExists(RoomTable, Rlogin))
            {
                DbHelperSQL.AddColumn(RoomTable, Rlogin, "bit", 0);
            }

        }

        public static void UpdateTable1280()
        {
            string missiontalble = "Mission";
            string Mback = "Mback";//海龟画图背景550x400

            if (!DbHelperSQL.ColumnExists(missiontalble, Mback))
            {
                DbHelperSQL.AddColumn(missiontalble, Mback, "nvarchar(200)", -1);
            }

        }

        public static void UpdateTable1300()
        {
            if (!DbHelperSQL.TabExists("Consoles"))
            {

                StringBuilder Gstr = new StringBuilder();
                Gstr.Append(" create table Consoles (");
                Gstr.Append(" Nid int  IDENTITY (1, 1)  primary key not null, ");
                Gstr.Append(" Nhid int,");
                Gstr.Append(" Ncid int,");
                Gstr.Append(" Ntitle nvarchar(50),");
                Gstr.Append(" Ncontent NVARCHAR(MAX),");
                Gstr.Append(" Npublish bit DEFAULT 0,");
                Gstr.Append(" Ndate datetime");
                Gstr.Append(" )");

                DbHelperSQL.ExecuteSql(Gstr.ToString());
            }
            if (!DbHelperSQL.TabExists("Problems"))
            {
                StringBuilder castr = new StringBuilder();
                castr.Append(" create table Problems (");
                castr.Append(" Pid int  IDENTITY (1, 1)  primary key not null, ");
                castr.Append(" Phid int,");
                castr.Append(" Pnid int,");
                castr.Append(" Ptitle nvarchar(200),");
                castr.Append(" Pcode nvarchar(200),");
                castr.Append(" Pouput nvarchar(200),");
                castr.Append(" Pscore int,");
                castr.Append(" Pdate datetime");
                castr.Append(" )");

                DbHelperSQL.ExecuteSql(castr.ToString());
            }

            if (!DbHelperSQL.TabExists("Solves"))
            {
                StringBuilder castr = new StringBuilder();
                castr.Append(" create table Solves (");
                castr.Append(" Vid int  IDENTITY (1, 1)  primary key not null, ");
                castr.Append(" Vpid int,");
                castr.Append(" Vsid int,");
                castr.Append(" Vanswer nvarchar(200),");
                castr.Append(" Vright bit DEFAULT 0,");
                castr.Append(" Vscore int,");
                castr.Append(" Vdate datetime");
                castr.Append(" )");

                DbHelperSQL.ExecuteSql(castr.ToString());
            }

            string SolvesTable = "Solves";
            string Vgradestr = "Vgrade";
            string Vtermstr = "Vterm";

            if (!DbHelperSQL.ColumnExists(SolvesTable, Vgradestr))
            {
                DbHelperSQL.AddColumn(SolvesTable, Vgradestr, "int", -1);
            }
            if (!DbHelperSQL.ColumnExists(SolvesTable, Vtermstr))
            {
                DbHelperSQL.AddColumn(SolvesTable, Vtermstr, "int", -1);
            }
            //1.3.1.0更新
            if (!DbHelperSQL.TabExists("JudgeArg"))
            {
                StringBuilder castr = new StringBuilder();
                castr.Append(" create table JudgeArg (");
                castr.Append(" Jid int  IDENTITY (1, 1)  primary key not null, ");
                castr.Append(" Jhid int,");
                castr.Append(" Jmid int,");
                castr.Append(" Jsleep int DEFAULT 1000,");
                castr.Append(" Jinone nvarchar(50),");
                castr.Append(" Jintwo nvarchar(50),");
                castr.Append(" Jinthree nvarchar(50),");
                castr.Append(" Joutone nvarchar(200),");
                castr.Append(" Joutwo nvarchar(200),");
                castr.Append(" Jouthree nvarchar(200),");
                castr.Append(" Jright bit DEFAULT 0,");
                castr.Append(" Jcode NVARCHAR(MAX) ");
                castr.Append(" )");

                DbHelperSQL.ExecuteSql(castr.ToString());
            }

        }

        public static void UpdateTable1320()
        {
            string workstable = "Works";
            string Wpass = "Wpass";//python自动批改通过标志
            if (!DbHelperSQL.ColumnExists(workstable, Wpass))
            {
                DbHelperSQL.AddColumn(workstable, Wpass, "bit", 0);
            }

            string studentstable = "Students";
            string Sidle = "Sidle";//测评总分
            if (!DbHelperSQL.ColumnExists(studentstable, Sidle))
            {
                DbHelperSQL.AddColumn(studentstable, Sidle, "int", 0);
            }

            LearnSite.BLL.Solves vbll = new BLL.Solves();
            vbll.UpdateVgradeVterm();//修改字段未加前的记录

            string Sztype = "Sztype";//测评总分
            if (!DbHelperSQL.ColumnExists(studentstable, Sztype))
            {
                DbHelperSQL.AddColumn(studentstable, Sztype, "int", 0);
            }

            LearnSite.BLL.Students sbll = new BLL.Students();
            sbll.initSztype();
        }

        public static void UpdateTable1330()
        {
            if (!DbHelperSQL.TabExists("Game"))
            {
                StringBuilder Gstr = new StringBuilder();
                Gstr.Append(" create table Game (");
                Gstr.Append(" Gid int  IDENTITY (1, 1)  primary key not null, ");
                Gstr.Append(" Gsid int,");
                Gstr.Append(" Gsname nvarchar(50),");
                Gstr.Append(" Gnum int,");
                Gstr.Append(" Gtitle nvarchar(50),");
                Gstr.Append(" Gsave int,");
                Gstr.Append(" Gnote NVARCHAR(MAX),");
                Gstr.Append(" Gscore int,");
                Gstr.Append(" Gdate datetime");
                Gstr.Append(" )");

                DbHelperSQL.ExecuteSql(Gstr.ToString());
            }

            string Consolestable = "Consoles";
            string Nbegin = "Nbegin";//python自动批改通过标志
            if (!DbHelperSQL.ColumnExists(Consolestable, Nbegin))
            {
                DbHelperSQL.AddColumn(Consolestable, Nbegin, "bit", 0);
                LearnSite.BLL.Consoles bll = new BLL.Consoles();
                bll.InitNbegin();
            }

        }

        public static void UpdateTable1332()
        {
            string SolvesTable = "Solves";
            string Vyearstr = "Vyear";
            string Vnidstr = "Vnid";
            string Vcidstr = "Vcid";
            string Vclassstr = "Vclass";

            if (!DbHelperSQL.ColumnExists(SolvesTable, Vyearstr))
            {
                DbHelperSQL.AddColumn(SolvesTable, Vyearstr, "int", -1);
            }
            if (!DbHelperSQL.ColumnExists(SolvesTable, Vnidstr))
            {
                DbHelperSQL.AddColumn(SolvesTable, Vnidstr, "int", -1);
            }
            if (!DbHelperSQL.ColumnExists(SolvesTable, Vcidstr))
            {
                DbHelperSQL.AddColumn(SolvesTable, Vcidstr, "int", -1);
            }
            if (!DbHelperSQL.ColumnExists(SolvesTable, Vclassstr))
            {
                DbHelperSQL.AddColumn(SolvesTable, Vclassstr, "int", -1);
            }
            LearnSite.BLL.Solves vbll = new BLL.Solves();
            vbll.init();


            string ProblemsTable = "Problems";
            string Psortstr = "Psort";
            if (!DbHelperSQL.ColumnExists(ProblemsTable, Psortstr))
            {
                DbHelperSQL.AddColumn(ProblemsTable, Psortstr, "int", -1);
            }
            LearnSite.BLL.Problems pbll = new BLL.Problems();
            pbll.init();
        }

        public static void UpdateEnglishLevel3() {
            LearnSite.BLL.English ebll = new BLL.English();
            int level=3;
            int count = ebll.CountLevel(level);//如果没有3的英语单词，则重新导入3
            if (count == 0) {
                LearnSite.Common.DataExcel.DataSetaddEnglish(level);
            }       

        }

        public static void UpdateIdleClass() {
            LearnSite.BLL.Solves bll = new BLL.Solves();
            bll.updateclass();
            bll.updatescore();
        }

        public static void UpdateTable1333()
        {
            string ProblemsTable = "Problems";
            string Pcidstr = "Pcid";
            if (!DbHelperSQL.ColumnExists(ProblemsTable, Pcidstr))
            {
                DbHelperSQL.AddColumn(ProblemsTable, Pcidstr, "int", -1);
            }
            LearnSite.BLL.Problems pbll = new BLL.Problems();
            pbll.initCid();

            string JudgeArgTable = "JudgeArg";
            string Jcidstr = "Jcid";
            if (!DbHelperSQL.ColumnExists(JudgeArgTable, Jcidstr))
            {
                DbHelperSQL.AddColumn(JudgeArgTable, Jcidstr, "int", -1);
                LearnSite.BLL.JudgeArg jbll = new BLL.JudgeArg();
                jbll.initCid();
            }


            string ComputersTable = "Computers";
            string Pnumstr = "Pnum";//自动分配学号
            string Ponstr = "Pon";//登录状态
            if (!DbHelperSQL.ColumnExists(ComputersTable, Pnumstr))
            {
                DbHelperSQL.AddColumn(ComputersTable, Pnumstr, "nvarchar(200)", -1);
            }
            if (!DbHelperSQL.ColumnExists(ComputersTable, Ponstr))
            {
                DbHelperSQL.AddColumn(ComputersTable, Ponstr, "bit", 0);
            }
        }


        public static void UpdateTable1335()
        {
            string JudgeArgTable = "JudgeArg";
            string Jimgstr = "Jimg";//海龟绘图尺寸特征
            if (!DbHelperSQL.ColumnExists(JudgeArgTable, Jimgstr))
            {
                DbHelperSQL.AddColumn(JudgeArgTable, Jimgstr, "nvarchar(200)", -1);
            }

            if (!DbHelperSQL.TabExists("Turtle"))
            {
                StringBuilder Gstr = new StringBuilder();
                Gstr.Append(" create table Turtle (");
                Gstr.Append(" Tid int  IDENTITY (1, 1)  primary key not null, ");
                Gstr.Append(" Thid int,");
                Gstr.Append(" Ttilte nvarchar(50),");
                Gstr.Append(" Tcontent NVARCHAR(MAX),");
                Gstr.Append(" Tdegree int,");//星级难度
                Gstr.Append(" Tsort int,");//题目序号
                Gstr.Append(" Tcode NVARCHAR(MAX),");//代码
                Gstr.Append(" Timg nvarchar(50),");//绘图尺寸特征
                Gstr.Append(" Turl nvarchar(50),");//绘图链接
                Gstr.Append(" Tout nvarchar(200),");//输出结果
                Gstr.Append(" Tdate datetime");
                Gstr.Append(" )");

                DbHelperSQL.ExecuteSql(Gstr.ToString());
            }


            string TurtleTable = "Turtle";
            string Tstudystr = "Tstudy";//作品类型：创作0 探究1
            if (!DbHelperSQL.ColumnExists(TurtleTable, Tstudystr))
            {
                DbHelperSQL.AddColumn(TurtleTable, Tstudystr, "bit", 0);
            }

            string Tsidstr = "Tsid";//学生ID
            string Tscore = "Tscore";//学生ID
            string Tip = "Tip";//ip地址

            if (!DbHelperSQL.ColumnExists(TurtleTable, Tsidstr))
            {
                DbHelperSQL.AddColumn(TurtleTable, Tsidstr, "int", -1);
            }
            if (!DbHelperSQL.ColumnExists(TurtleTable, Tscore))
            {
                DbHelperSQL.AddColumn(TurtleTable, Tscore, "int", -1);
            }
            if (!DbHelperSQL.ColumnExists(TurtleTable, Tip))
            {
                DbHelperSQL.AddColumn(TurtleTable, Tip, "nvarchar(50)", -1);
            }

        }


        public static void UpdateTable1336()
        {
            if (!DbHelperSQL.TabExists("TurtleMatch"))
            {
                StringBuilder Gstr = new StringBuilder();
                Gstr.Append(" create table TurtleMatch (");
                Gstr.Append(" Mid int  IDENTITY (1, 1)  primary key not null, ");
                Gstr.Append(" Mhid int,");
                Gstr.Append(" Mtitle nvarchar(50),");
                Gstr.Append(" Mcontent NVARCHAR(MAX),");
                Gstr.Append(" Mbegin datetime,");
                Gstr.Append(" Mend datetime,");
                Gstr.Append(" Mpublish bit DEFAULT 0,");
                Gstr.Append(" Mdate datetime");
                Gstr.Append(" )");

                DbHelperSQL.ExecuteSql(Gstr.ToString());
            }

            if (!DbHelperSQL.TabExists("TurtleQuestion"))
            {
                StringBuilder Gstr = new StringBuilder();
                Gstr.Append(" create table TurtleQuestion (");
                Gstr.Append(" Qid int  IDENTITY (1, 1)  primary key not null, ");
                Gstr.Append(" Qmid int,");
                Gstr.Append(" Qtitle nvarchar(50),");
                Gstr.Append(" Qcontent NVARCHAR(MAX),");
                Gstr.Append(" Qdegree int,");//星级难度
                Gstr.Append(" Qsort int,");//题目序号
                Gstr.Append(" Qcode NVARCHAR(MAX),");//代码
                Gstr.Append(" Qimg nvarchar(50),");//绘图尺寸特征
                Gstr.Append(" Qurl nvarchar(50),");//绘图链接
                Gstr.Append(" Qout nvarchar(200),");//输出结果
                Gstr.Append(" Qscore int,");//题目分值
                Gstr.Append(" Qdate datetime");
                Gstr.Append(" )");

                DbHelperSQL.ExecuteSql(Gstr.ToString());
            }

            if (!DbHelperSQL.TabExists("TurtleAnswer"))
            {
                StringBuilder Gstr = new StringBuilder();
                Gstr.Append(" create table TurtleAnswer (");
                Gstr.Append(" Aid int  IDENTITY (1, 1)  primary key not null, ");
                Gstr.Append(" Amid int,");
                Gstr.Append(" Aqid int,");
                Gstr.Append(" Acode NVARCHAR(MAX),");
                Gstr.Append(" Aimg nvarchar(50),");
                Gstr.Append(" Aurl nvarchar(50),");
                Gstr.Append(" Aout nvarchar(200),");
                Gstr.Append(" Ascore int,");
                Gstr.Append(" Asid int,");
                Gstr.Append(" Asname nvarchar(50),");
                Gstr.Append(" Alock bit DEFAULT 0,");
                Gstr.Append(" Adate datetime");
                Gstr.Append(" )");

                DbHelperSQL.ExecuteSql(Gstr.ToString());
            }
        }

        public static void UpdateTable1337()
        {
            string JudgeArgTable = "JudgeArg";
            string Jthumbstr = "Jthumb";//海龟绘图尺寸特征
            if (!DbHelperSQL.ColumnExists(JudgeArgTable, Jthumbstr))
            {
                DbHelperSQL.AddColumn(JudgeArgTable, Jthumbstr, "nvarchar(200)", -1);
            }

        }

        public static void UpdateTable1338()
        {
            string missiontalble = "Mission";
            string Mhelp = "Mhelp";//编程帮助

            if (!DbHelperSQL.ColumnExists(missiontalble, Mhelp))
            {
                DbHelperSQL.AddColumn(missiontalble, Mhelp, "bit", 0);
            }

        }

        public static void UpdateTable1339()
        {
            string Coursestable = "Courses";
            string Cbanner = "Cbanner";//学案横幅字段
            if (!DbHelperSQL.ColumnExists(Coursestable, Cbanner))
            {
                DbHelperSQL.AddColumn(Coursestable, Cbanner, "nvarchar(50)", -1);
            }
        }


        public static void UpdateTable1350()
        {
            string TopicReplytable = "TopicReply";
            string Rlid = "Rlid";//讨论3
            if (!DbHelperSQL.ColumnExists(TopicReplytable, Rlid))
            {
                DbHelperSQL.AddColumn(TopicReplytable, Rlid, "int", -1);
            }

            string TxtFormBacktable = "TxtFormBack";
            string aRlid = "Rlid";//填表4
            if (!DbHelperSQL.ColumnExists(TxtFormBacktable, aRlid))
            {
                DbHelperSQL.AddColumn(TxtFormBacktable, aRlid, "int", -1);
            }

            string Solvestable = "Solves";
            string Vlid = "Vlid";//python测评9
            if (!DbHelperSQL.ColumnExists(Solvestable, Vlid))
            {
                DbHelperSQL.AddColumn(Solvestable, Vlid, "int", -1);
            }

            string Workstable = "Works";
            string Wlid = "Wlid";
            //任务：活动、积木编程、python编程、流程图、像素画、网页设计
            //编号：1、5、8、10、11、12、13、14
            if (!DbHelperSQL.ColumnExists(Workstable, Wlid))
            {
                DbHelperSQL.AddColumn(Workstable, Wlid, "int", -1);
            }

            string SurveyFeedbacktable = "SurveyFeedback";
            string Flid = "Flid";//调查2
            if (!DbHelperSQL.ColumnExists(SurveyFeedbacktable, Flid))
            {
                DbHelperSQL.AddColumn(SurveyFeedbacktable, Flid, "int", -1);
            }

            if (!DbHelperSQL.TabExists("MenuWorks"))
            {
                //创建菜单导航任务活动记录表
                StringBuilder Gstr = new StringBuilder();
                Gstr.Append(" create table MenuWorks (");
                Gstr.Append(" kid int  IDENTITY (1, 1)  primary key not null, ");
                Gstr.Append(" ksid int,");
                Gstr.Append(" klid int,");
                Gstr.Append(" ktime int,");
                Gstr.Append(" kcheck bit DEFAULT 0 ");
                Gstr.Append(" )");

                DbHelperSQL.ExecuteSql(Gstr.ToString());
            }

            string RoomTable = "Room";
            string RPass = "Rpass";
            if (!DbHelperSQL.ColumnExists(RoomTable, RPass))
            {
                DbHelperSQL.AddColumn(RoomTable, RPass, "bit", 0);
            }
            string Rtitle = "Rtitle";
            if (!DbHelperSQL.ColumnExists(RoomTable, Rtitle))
            {
                DbHelperSQL.AddColumn(RoomTable, Rtitle, "bit", 0);
            }


            //update Works set Wsid=-Rid from Room where Wsid<0 and  Wyear>=2020 and Wgrade=Rgrade and Wclass=Rclass 
        }


        public static void UpdateTable1352()
        {
            string SurveyItemtable = "SurveyItem";
            string Mblack = "Mblack";//讨论3
            if (!DbHelperSQL.ColumnExists(SurveyItemtable, Mblack))
            {
                DbHelperSQL.AddColumn(SurveyItemtable, Mblack, "bit", 0);
            }
            string SurveyQuestiontable = "SurveyQuestion";
            string Qblack = "Qblack";//讨论3
            if (!DbHelperSQL.ColumnExists(SurveyQuestiontable, Qblack))
            {
                DbHelperSQL.AddColumn(SurveyQuestiontable, Qblack, "bit", 0);
            }
        }


        public static void UpdateTable1360()
        {
            string TxtFormBacktable = "TxtFormBack";
            string rcontent = "Rcontent";//填表内容
            if (!DbHelperSQL.ColumnExists(TxtFormBacktable, rcontent))
            {
                DbHelperSQL.AddColumn(TxtFormBacktable, rcontent, "NVARCHAR(MAX)", -1);
            }
            string MissionTable = "Mission";
            string mcase = "Mcase";//任务实例内容
            if (!DbHelperSQL.ColumnExists(MissionTable, mcase))
            {
                DbHelperSQL.AddColumn(MissionTable, mcase, "NVARCHAR(MAX)", -1);
            }

            string Studentstable = "Students";
            string Steam = "Steam";//推荐组长候选人
            if (!DbHelperSQL.ColumnExists(Studentstable, Steam))
            {
                DbHelperSQL.AddColumn(Studentstable, Steam, "int", 0);
            }

            string TxtFormtable = "TxtForm";
            string Mcollabo = "Mcollabo";//填表内容
            if (!DbHelperSQL.ColumnExists(TxtFormtable, Mcollabo))
            {
                DbHelperSQL.AddColumn(TxtFormtable, Mcollabo, "bit", 0);
            }

        }


        public static void UpdateTable1365()
        {
            string MenuWorkstable = "MenuWorks";
            string kstar = "kstar";//填表内容
            if (!DbHelperSQL.ColumnExists(MenuWorkstable, kstar))
            {
                DbHelperSQL.AddColumn(MenuWorkstable, kstar, "int", -1);
            }
        }

        public static void UpdateTable1500() {

            if (!DbHelperSQL.TabExists("Folders"))
            {
                //创建菜单导航任务活动记录表
                StringBuilder Gstr = new StringBuilder();
                Gstr.Append(" create table Folders (");
                Gstr.Append(" FolderId INT IDENTITY(1,1) PRIMARY KEY, ");
                Gstr.Append(" ParentFolderId int NULL,");
                Gstr.Append(" FolderName NVARCHAR(255) NOT NULL,");
                Gstr.Append(" Path nvarchar(1000) NOT NULL,");
                Gstr.Append(" UserSnum NVARCHAR(50) NOT NULL,");
                Gstr.Append(" CreateTime DATETIME DEFAULT GETDATE(),");
                Gstr.Append(" UpdateTime DATETIME DEFAULT GETDATE() ");
                Gstr.Append(" )");

                DbHelperSQL.ExecuteSql(Gstr.ToString());
            }
            if (!DbHelperSQL.TabExists("Files"))
            {
                //创建菜单导航任务活动记录表
                StringBuilder Gstr = new StringBuilder();
                Gstr.Append(" create table Files (");
                Gstr.Append(" FileId INT IDENTITY(1,1) PRIMARY KEY, ");
                Gstr.Append(" FolderId INT NOT NULL,");
                Gstr.Append(" FileName NVARCHAR(255) NOT NULL,");
                Gstr.Append(" FileSize BIGINT NOT NULL,");
                Gstr.Append(" CreateTime DATETIME DEFAULT GETDATE(),");
                Gstr.Append(" UpdateTime DATETIME DEFAULT GETDATE(),");
                Gstr.Append(" RelativePath nvarchar(1000) NOT NULL, ");
                Gstr.Append(" UserSnum NVARCHAR(50) NOT NULL");
                Gstr.Append(" )");

                DbHelperSQL.ExecuteSql(Gstr.ToString());
            }        
        }
        public static void UpdateTable1600()
        {
            // 创建试卷表 (Exams)
            if (!DbHelperSQL.TabExists("Exams"))
            {
                StringBuilder examStr = new StringBuilder();
                examStr.Append(" CREATE TABLE [dbo].[Exams] (");
                examStr.Append(" [Eid] INT IDENTITY(1,1) PRIMARY KEY, ");
                examStr.Append(" [Etitle] NVARCHAR(200) NOT NULL, ");
                examStr.Append(" [Edescription] NVARCHAR(500) NULL, ");
                examStr.Append(" [Cid] INT NOT NULL, ");
                examStr.Append(" [Hid] INT NOT NULL, ");
                examStr.Append(" [Etime] DATETIME NULL, ");
                examStr.Append(" [Eclose] BIT DEFAULT 1, ");
                examStr.Append(" [Escore] INT DEFAULT 0, ");
                examStr.Append(" [Ecount] INT DEFAULT 0, ");
                examStr.Append(" [Edata] NVARCHAR(MAX) NOT NULL ");
                examStr.Append(" )");

                DbHelperSQL.ExecuteSql(examStr.ToString());
            }

            // 创建答题表 (Answers)
            if (!DbHelperSQL.TabExists("Answers"))
            {
                StringBuilder answerStr = new StringBuilder();
                answerStr.Append(" CREATE TABLE [dbo].[Answers] (");
                answerStr.Append(" [Aid] INT IDENTITY(1,1) PRIMARY KEY, ");
                answerStr.Append(" [Eid] INT NOT NULL, ");
                answerStr.Append(" [Asid] INT NOT NULL, ");
                answerStr.Append(" [Asnum] NVARCHAR(50)  NULL, ");
                answerStr.Append(" [Asname] NVARCHAR(50) NULL, ");
                answerStr.Append(" [Asgrade] INT NULL, ");
                answerStr.Append(" [Asclass] INT NULL, ");
                answerStr.Append(" [Atime] DATETIME NULL, ");
                answerStr.Append(" [Ascore] INT NULL, ");
                answerStr.Append(" [Aspent] INT NULL, ");
                answerStr.Append(" [Adata] NVARCHAR(MAX) NULL ");
                answerStr.Append(" )");

                DbHelperSQL.ExecuteSql(answerStr.ToString());
            }
        }

        public static void UpdateTable1700()
        {
            if (!DbHelperSQL.TabExists("AIProvider"))
            {
                StringBuilder aiStr = new StringBuilder();
                aiStr.Append(" CREATE TABLE [dbo].[AIProvider] (");
                aiStr.Append(" [Id] INT IDENTITY(1,1) PRIMARY KEY, ");
                aiStr.Append(" [DisplayName] NVARCHAR(50) NULL, ");
                aiStr.Append(" [ProviderName] NVARCHAR(50) NULL, ");
                aiStr.Append(" [ModelName] NVARCHAR(50) NULL, ");
                aiStr.Append(" [ApiKey] NVARCHAR(200) NULL, ");
                aiStr.Append(" [BaseUrl] NVARCHAR(200) NULL, ");
                aiStr.Append(" [IsDefault] BIT DEFAULT 0, ");
                aiStr.Append(" [Hid] INT NULL ");
                aiStr.Append(" )");

                DbHelperSQL.ExecuteSql(aiStr.ToString());

                // Insert default models
                StringBuilder defaultStr = new StringBuilder();
                defaultStr.Append(" INSERT INTO [dbo].[AIProvider] (DisplayName, ProviderName, ModelName, ApiKey, BaseUrl, IsDefault) VALUES ");
                defaultStr.Append(" ('通义千问', 'Aliyun', 'qwen-max', '', 'https://dashscope.aliyuncs.com/compatible-mode/v1', 0),");
                defaultStr.Append(" ('DeepSeek', 'DeepSeek', 'deepseek-chat', '', 'https://api.deepseek.com/v1', 1),");
                defaultStr.Append(" ('智谱GLM', 'ZhipuAI', 'glm-4', '', 'https://open.bigmodel.cn/api/paas/v4', 0);");
                DbHelperSQL.ExecuteSql(defaultStr.ToString());
            }

            if (!DbHelperSQL.TabExists("IpNet"))
            {
                StringBuilder netStr = new StringBuilder();
                netStr.Append(" CREATE TABLE [dbo].[IpNet] (");
                netStr.Append(" [Nid] INT IDENTITY(1,1) PRIMARY KEY, ");
                netStr.Append(" [Nnet] NVARCHAR(50) NOT NULL, ");
                netStr.Append(" [Nhid] INT NULL, ");
                netStr.Append(" [Nname] NVARCHAR(100) NULL, ");
                netStr.Append(" [Nremark] NVARCHAR(200) NULL ");
                netStr.Append(" )");

                DbHelperSQL.ExecuteSql(netStr.ToString());
            }
        }

        public static void UpdateTable1800()
        {
            if (!DbHelperSQL.TabExists("AISkill"))
            {
                StringBuilder aiStr = new StringBuilder();
                aiStr.Append(" CREATE TABLE [dbo].[AISkill] (");
                aiStr.Append(" [Id] INT IDENTITY(1,1) PRIMARY KEY, ");
                aiStr.Append(" [SkillName] NVARCHAR(100) NULL, ");
                aiStr.Append(" [PromptContent] NVARCHAR(MAX) NULL, ");
                aiStr.Append(" [IsActive] BIT DEFAULT 1 ");
                aiStr.Append(" )");
                DbHelperSQL.ExecuteSql(aiStr.ToString());
            }
        }

        public static void UpdateTable1900()
        {
            if (!DbHelperSQL.TabExists("AICustomSkill"))
            {
                StringBuilder aiStr = new StringBuilder();
                aiStr.Append(" CREATE TABLE [dbo].[AICustomSkill] (");
                aiStr.Append(" [Id] INT IDENTITY(1,1) PRIMARY KEY, ");
                aiStr.Append(" [SkillName] NVARCHAR(100) NOT NULL, ");
                aiStr.Append(" [PromptContent] NVARCHAR(MAX) NOT NULL, ");
                aiStr.Append(" [SkillScope] NVARCHAR(200) NOT NULL DEFAULT '', ");
                aiStr.Append(" [IsActive] BIT NOT NULL DEFAULT 1 ");
                aiStr.Append(" )");
                DbHelperSQL.ExecuteSql(aiStr.ToString());

                string defaultPrompt = LearnSite.Common.AIGaugeSkillHelper.GetDefaultGaugeSkillPrompt().Replace("'", "''");
                string seedSql = "INSERT INTO [dbo].[AICustomSkill] (SkillName,PromptContent,SkillScope,IsActive) VALUES (N'" + LearnSite.Common.AIGaugeSkillHelper.GetDefaultGaugeSkillName().Replace("'", "''") + "',N'" + defaultPrompt + "',N'gauge',1)";
                DbHelperSQL.ExecuteSql(seedSql);

                string examPrompt = LearnSite.Common.AIStudentExamSkillHelper.GetDefaultSkillPrompt().Replace("'", "''");
                string examSeedSql = "INSERT INTO [dbo].[AICustomSkill] (SkillName,PromptContent,SkillScope,IsActive) VALUES (N'" + LearnSite.Common.AIStudentExamSkillHelper.GetDefaultSkillName().Replace("'", "''") + "',N'" + examPrompt + "',N'student_exam',1)";
                DbHelperSQL.ExecuteSql(examSeedSql);
            }
        }

        public static void UpdateTable1911()
        {
            if (!DbHelperSQL.TabExists("AIStudentExamAssessment"))
            {
                StringBuilder sb = new StringBuilder();
                sb.Append(" CREATE TABLE [dbo].[AIStudentExamAssessment] (");
                sb.Append(" [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,");
                sb.Append(" [Fid] INT NULL,");
                sb.Append(" [Sid] INT NULL,");
                sb.Append(" [Snum] NVARCHAR(50) NULL,");
                sb.Append(" [Sname] NVARCHAR(50) NULL,");
                sb.Append(" [Cid] INT NULL,");
                sb.Append(" [Lid] INT NULL,");
                sb.Append(" [Vid] INT NULL,");
                sb.Append(" [ProviderName] NVARCHAR(100) NULL,");
                sb.Append(" [SkillName] NVARCHAR(100) NULL,");
                sb.Append(" [Summary] NVARCHAR(500) NULL,");
                sb.Append(" [AssessmentContent] NVARCHAR(MAX) NULL,");
                sb.Append(" [LearningLog] NVARCHAR(MAX) NULL,");
                sb.Append(" [AnswerLog] NVARCHAR(MAX) NULL,");
                sb.Append(" [Score] INT NULL,");
                sb.Append(" [QuestionCount] INT NULL,");
                sb.Append(" [IsFallback] BIT NOT NULL DEFAULT 0,");
                sb.Append(" [CreatedAt] DATETIME NOT NULL DEFAULT GETDATE()");
                sb.Append(" )");
                DbHelperSQL.ExecuteSql(sb.ToString());
            }
        }

        public static void UpdateTable1912()
        {
            string surveyTable = "Survey";
            string enableAi = "Venableai";
            if (!DbHelperSQL.ColumnExists(surveyTable, enableAi))
            {
                DbHelperSQL.AddColumn(surveyTable, enableAi, "bit", 0);
                DbHelperSQL.ExecuteSql("update Survey set Venableai = 0 where Venableai is null");
            }
        }

        public static void UpdateTable1913()
        {
            if (!DbHelperSQL.TabExists("CourseActivityPlanDraft"))
            {
                StringBuilder sb = new StringBuilder();
                sb.Append(" CREATE TABLE [dbo].[CourseActivityPlanDraft] (");
                sb.Append(" [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,");
                sb.Append(" [Cid] INT NOT NULL,");
                sb.Append(" [Hid] INT NOT NULL,");
                sb.Append(" [Topic] NVARCHAR(200) NOT NULL,");
                sb.Append(" [Grade] NVARCHAR(50) NULL,");
                sb.Append(" [Duration] NVARCHAR(50) NULL,");
                sb.Append(" [TeachingGoalsInput] NVARCHAR(500) NULL,");
                sb.Append(" [ExistingCourseContentSnapshot] NVARCHAR(MAX) NULL,");
                sb.Append(" [DraftJson] NVARCHAR(MAX) NOT NULL,");
                sb.Append(" [LinkedMissionId] INT NULL,");
                sb.Append(" [LinkedListMenuId] INT NULL,");
                sb.Append(" [CreatedAt] DATETIME NOT NULL DEFAULT GETDATE(),");
                sb.Append(" [UpdatedAt] DATETIME NOT NULL DEFAULT GETDATE()");
                sb.Append(" )");
                DbHelperSQL.ExecuteSql(sb.ToString());
            }

            if (!DbHelperSQL.ColumnExists("CourseActivityPlanDraft", "LinkedMissionId"))
            {
                DbHelperSQL.AddColumn("CourseActivityPlanDraft", "LinkedMissionId", "int", -1);
            }

            if (!DbHelperSQL.ColumnExists("CourseActivityPlanDraft", "LinkedListMenuId"))
            {
                DbHelperSQL.AddColumn("CourseActivityPlanDraft", "LinkedListMenuId", "int", -1);
            }

            string checkIndexSql = "select count(1) from sys.indexes where name='UX_CourseActivityPlanDraft_Cid' and object_id = object_id('CourseActivityPlanDraft')";
            if (DbHelperSQL.FindNum(checkIndexSql) == 0)
            {
                DbHelperSQL.ExecuteSql("create unique nonclustered index UX_CourseActivityPlanDraft_Cid on CourseActivityPlanDraft (Cid asc) include (Hid, UpdatedAt)");
            }
        }

        public static void UpdateTable1915()
        {
            if (!DbHelperSQL.ColumnExists("Answers", "Arev"))
            {
                DbHelperSQL.AddColumn("answers", "Arev", "bit", -1);
            }
        }

        public static void UpdateTable1910()
        {
            string menuWorksTable = "MenuWorks";
            string kseconds = "Kseconds";
            if (!DbHelperSQL.ColumnExists(menuWorksTable, kseconds))
            {
                DbHelperSQL.AddColumn(menuWorksTable, kseconds, "int", 0);
                DbHelperSQL.ExecuteSql("update MenuWorks set Kseconds = isnull(Ktime, 0) * 60 where Kseconds is null or Kseconds = 0");
            }

            string checkIndexSql = "select count(1) from sys.indexes where name='IX_MenuWorks_Klid_Ksid' and object_id = object_id('MenuWorks')";
            if (DbHelperSQL.FindNum(checkIndexSql) == 0)
            {
                string createIndexSql = "create nonclustered index IX_MenuWorks_Klid_Ksid on MenuWorks (Klid asc, Ksid asc) include (Ktime, Kseconds, Kcheck, Kstar)";
                DbHelperSQL.ExecuteSql(createIndexSql);
            }

            if (!DbHelperSQL.TabExists("CheckRecords"))
            {
                StringBuilder str = new StringBuilder();
                str.Append(" CREATE TABLE [dbo].[CheckRecords] (");
                str.Append(" [Id] INT IDENTITY(1,1) PRIMARY KEY, ");
                str.Append(" [PcName] NVARCHAR(50) NULL, ");
                str.Append(" [IpAddress] NVARCHAR(50) NULL, ");
                str.Append(" [ClassName] NVARCHAR(20) NULL, ");
                str.Append(" [HasRubbish] BIT NULL, ");
                str.Append(" [DrawerClean] BIT NULL, ");
                str.Append(" [EquipmentArranged] BIT NULL, ");
                str.Append(" [ChairAdjusted] BIT NULL, ");
                str.Append(" [KeyboardMouseDamaged] BIT NULL, ");
                str.Append(" [CableUnplugged] BIT NULL, ");
                str.Append(" [PeripheralUnplugged] BIT NULL, ");
                str.Append(" [ScreenMarked] BIT NULL, ");
                str.Append(" [SubmitTime] DATETIME DEFAULT GETDATE(), ");
                str.Append(" [snid] INT NULL, ");
                str.Append(" [xuehao] NVARCHAR(20) NULL, ");
                str.Append(" [sname] NVARCHAR(20) NULL, ");
                str.Append(" [suser] NVARCHAR(50) NULL, ");
                str.Append(" [Comment] NVARCHAR(500) NULL ");
                str.Append(" )");
                DbHelperSQL.ExecuteSql(str.ToString());
            }
        }

        public static void UpdateTable1801()
        {
            if (!DbHelperSQL.TabExists("ClassInfo"))
            {
                StringBuilder str = new StringBuilder();
                str.Append(" CREATE TABLE [dbo].[ClassInfo] (");
                str.Append(" [ClassID] INT IDENTITY(1,1) PRIMARY KEY, ");
                str.Append(" [ClassName] NVARCHAR(50) NOT NULL, ");
                str.Append(" [Grade] INT NOT NULL, ");
                str.Append(" [Class] INT NOT NULL, ");
                str.Append(" [IsActive] BIT DEFAULT 1 NOT NULL ");
                str.Append(" )");
                DbHelperSQL.ExecuteSql(str.ToString());
            }
        }

        public static void UpdateTable1802()
        {
            if (!DbHelperSQL.TabExists("CourseSchedule"))
            {
                StringBuilder str = new StringBuilder();
                str.Append(" CREATE TABLE [dbo].[CourseSchedule] (");
                str.Append(" [ScheduleID] INT IDENTITY(1,1) PRIMARY KEY, ");
                str.Append(" [SchoolYear] INT NOT NULL, ");
                str.Append(" [Term] INT NOT NULL, ");
                str.Append(" [WeekDay] INT NOT NULL, ");
                str.Append(" [TimeSlot] INT NOT NULL, ");
                str.Append(" [ClassName] NVARCHAR(50) NULL, ");
                str.Append(" [Subject] NVARCHAR(50) NULL, ");
                str.Append(" [CreateTime] DATETIME NULL, ");
                str.Append(" [TeacherID] INT DEFAULT 0 NOT NULL ");
                str.Append(" )");
                DbHelperSQL.ExecuteSql(str.ToString());
            }
        }

        public static void UpdateTable1803()
        {
            if (!DbHelperSQL.TabExists("kechengbiao"))
            {
                StringBuilder str = new StringBuilder();
                str.Append(" CREATE TABLE [dbo].[kechengbiao] (");
                str.Append(" [Id] INT IDENTITY(1,1) PRIMARY KEY, ");
                str.Append(" [Year] INT NOT NULL, ");
                str.Append(" [Day1] NVARCHAR(255) NOT NULL, ");
                str.Append(" [Day2] NVARCHAR(255) NOT NULL, ");
                str.Append(" [Term] INT NOT NULL, ");
                str.Append(" [TeacherId] INT NOT NULL, ");
                str.Append(" [SubjectId] INT NOT NULL, ");
                str.Append(" [Day3] NVARCHAR(255) NOT NULL, ");
                str.Append(" [Day4] NVARCHAR(255) NOT NULL, ");
                str.Append(" [Day5] NVARCHAR(255) NOT NULL, ");
                str.Append(" [SlotNumber] INT NULL, ");
                str.Append(" [StartTime] TIME NULL, ");
                str.Append(" [EndTime] TIME NULL ");
                str.Append(" )");
                DbHelperSQL.ExecuteSql(str.ToString());
            }
        }

        public static void UpdateTable1804()
        {
            if (!DbHelperSQL.TabExists("Exam"))
            {
                StringBuilder str = new StringBuilder();
                str.Append(" CREATE TABLE [dbo].[Exam] (");
                str.Append(" [ExamId] INT IDENTITY(1,1) PRIMARY KEY, ");
                str.Append(" [ExamCode] NVARCHAR(20) NOT NULL, ");
                str.Append(" [ExamName] NVARCHAR(200) NOT NULL, ");
                str.Append(" [PaperId] INT NOT NULL, ");
                str.Append(" [ExamType] INT DEFAULT 1, ");
                str.Append(" [StartTime] DATETIME NOT NULL, ");
                str.Append(" [EndTime] DATETIME NOT NULL, ");
                str.Append(" [Duration] INT DEFAULT 60, ");
                str.Append(" [LateMinutes] INT DEFAULT 0, ");
                str.Append(" [AllowRetake] INT DEFAULT 0, ");
                str.Append(" [ShowAnswer] INT DEFAULT 0, ");
                str.Append(" [ShowScore] INT DEFAULT 1, ");
                str.Append(" [ShowRank] INT DEFAULT 0, ");
                str.Append(" [AntiCheat] NVARCHAR(MAX) NULL, ");
                str.Append(" [Password] NVARCHAR(100) NULL, ");
                str.Append(" [IpWhitelist] NVARCHAR(MAX) NULL, ");
                str.Append(" [MaxParticipants] INT DEFAULT 0, ");
                str.Append(" [ParticipantType] INT DEFAULT 1, ");
                str.Append(" [Participants] NVARCHAR(MAX) NULL, ");
                str.Append(" [Status] INT DEFAULT 0, ");
                str.Append(" [PublishTime] DATETIME NULL, ");
                str.Append(" [CreateBy] NVARCHAR(50) NULL, ");
                str.Append(" [CreateTime] DATETIME DEFAULT GETDATE(), ");
                str.Append(" [UpdateBy] NVARCHAR(50) NULL, ");
                str.Append(" [UpdateTime] DATETIME NULL, ");
                str.Append(" [TimeMode] INT DEFAULT 1, ");
                str.Append(" [ValidDays] INT DEFAULT 0 ");
                str.Append(" )");
                DbHelperSQL.ExecuteSql(str.ToString());
            }
        }

        public static void UpdateTable1805()
        {
            if (!DbHelperSQL.TabExists("ExamQuestionBank"))
            {
                StringBuilder str = new StringBuilder();
                str.Append(" CREATE TABLE [dbo].[ExamQuestionBank] (");
                str.Append(" [BankId] INT IDENTITY(1,1) PRIMARY KEY, ");
                str.Append(" [BankCode] NVARCHAR(50) NOT NULL, ");
                str.Append(" [BankName] NVARCHAR(100) NOT NULL, ");
                str.Append(" [SubjectId] INT NULL, ");
                str.Append(" [GradeId] INT NULL, ");
                str.Append(" [Description] NVARCHAR(500) NULL, ");
                str.Append(" [QuestionCount] INT DEFAULT 0, ");
                str.Append(" [Status] INT DEFAULT 1, ");
                str.Append(" [CreateBy] NVARCHAR(50) NULL, ");
                str.Append(" [CreateTime] DATETIME DEFAULT GETDATE(), ");
                str.Append(" [UpdateBy] NVARCHAR(50) NULL, ");
                str.Append(" [UpdateTime] DATETIME NULL, ");
                str.Append(" [CourseId] INT NULL ");
                str.Append(" )");
                DbHelperSQL.ExecuteSql(str.ToString());
            }
        }

        public static void UpdateTable1806()
        {
            if (!DbHelperSQL.TabExists("ExamQuestion"))
            {
                StringBuilder str = new StringBuilder();
                str.Append(" CREATE TABLE [dbo].[ExamQuestion] (");
                str.Append(" [QuestionId] BIGINT IDENTITY(1,1) PRIMARY KEY, ");
                str.Append(" [BankId] INT NOT NULL, ");
                str.Append(" [QuestionType] INT NOT NULL, ");
                str.Append(" [QuestionContent] NVARCHAR(MAX) NOT NULL, ");
                str.Append(" [QuestionText] NVARCHAR(1000) NOT NULL, ");
                str.Append(" [Options] NVARCHAR(MAX) NULL, ");
                str.Append(" [Answer] NVARCHAR(MAX) NULL, ");
                str.Append(" [QuestionConfig] NVARCHAR(MAX) NULL, ");
                str.Append(" [Analysis] NVARCHAR(MAX) NULL, ");
                str.Append(" [Score] DECIMAL(5,2) DEFAULT 2.00, ");
                str.Append(" [Difficulty] INT DEFAULT 1, ");
                str.Append(" [KnowledgePoint] NVARCHAR(200) NULL, ");
                str.Append(" [Tags] NVARCHAR(200) NULL, ");
                str.Append(" [Image] NVARCHAR(200) NULL, ");
                str.Append(" [Audio] NVARCHAR(200) NULL, ");
                str.Append(" [Video] NVARCHAR(200) NULL, ");
                str.Append(" [ParentId] BIGINT NULL, ");
                str.Append(" [SortOrder] INT DEFAULT 0, ");
                str.Append(" [Status] INT DEFAULT 1, ");
                str.Append(" [UseCount] INT DEFAULT 0, ");
                str.Append(" [CorrectRate] DECIMAL(5,2) DEFAULT 0.00, ");
                str.Append(" [CreateBy] NVARCHAR(50) NULL, ");
                str.Append(" [CreateTime] DATETIME DEFAULT GETDATE(), ");
                str.Append(" [UpdateBy] NVARCHAR(50) NULL, ");
                str.Append(" [UpdateTime] DATETIME NULL, ");
                str.Append(" [GradeId] INT NULL, ");
                str.Append(" [CourseId] INT NULL ");
                str.Append(" )");
                DbHelperSQL.ExecuteSql(str.ToString());
            }
        }

        public static void UpdateTable1807()
        {
            if (!DbHelperSQL.TabExists("ExamPaper"))
            {
                StringBuilder str = new StringBuilder();
                str.Append(" CREATE TABLE [dbo].[ExamPaper] (");
                str.Append(" [PaperId] INT IDENTITY(1,1) PRIMARY KEY, ");
                str.Append(" [PaperCode] NVARCHAR(20) NOT NULL, ");
                str.Append(" [PaperName] NVARCHAR(200) NOT NULL, ");
                str.Append(" [PaperType] INT DEFAULT 1, ");
                str.Append(" [SubjectId] INT NULL, ");
                str.Append(" [GradeId] INT NULL, ");
                str.Append(" [TotalScore] DECIMAL(5,2) DEFAULT 100.00, ");
                str.Append(" [PassScore] DECIMAL(5,2) DEFAULT 60.00, ");
                str.Append(" [QuestionCount] INT DEFAULT 0, ");
                str.Append(" [Duration] INT DEFAULT 60, ");
                str.Append(" [Description] NVARCHAR(MAX) NULL, ");
                str.Append(" [Sections] NVARCHAR(MAX) NULL, ");
                str.Append(" [RandomConfig] NVARCHAR(MAX) NULL, ");
                str.Append(" [Status] INT DEFAULT 0, ");
                str.Append(" [CreateBy] NVARCHAR(50) NULL, ");
                str.Append(" [CreateTime] DATETIME DEFAULT GETDATE(), ");
                str.Append(" [UpdateBy] NVARCHAR(50) NULL, ");
                str.Append(" [UpdateTime] DATETIME NULL ");
                str.Append(" )");
                DbHelperSQL.ExecuteSql(str.ToString());
            }
        }

        public static void UpdateTable1808()
        {
            if (!DbHelperSQL.TabExists("ExamPaperQuestion"))
            {
                StringBuilder str = new StringBuilder();
                str.Append(" CREATE TABLE [dbo].[ExamPaperQuestion] (");
                str.Append(" [Id] BIGINT IDENTITY(1,1) PRIMARY KEY, ");
                str.Append(" [PaperId] INT NOT NULL, ");
                str.Append(" [QuestionId] BIGINT NOT NULL, ");
                str.Append(" [SectionName] NVARCHAR(100) NULL, ");
                str.Append(" [Score] DECIMAL(5,2) NOT NULL, ");
                str.Append(" [SortOrder] INT DEFAULT 0 ");
                str.Append(" )");
                DbHelperSQL.ExecuteSql(str.ToString());
            }
        }

        public static void UpdateTable1809()
        {
            if (!DbHelperSQL.TabExists("ExamAnswer"))
            {
                StringBuilder str = new StringBuilder();
                str.Append(" CREATE TABLE [dbo].[ExamAnswer] (");
                str.Append(" [AnswerId] BIGINT IDENTITY(1,1) PRIMARY KEY, ");
                str.Append(" [ExamId] INT NOT NULL, ");
                str.Append(" [PaperId] INT NOT NULL, ");
                str.Append(" [StudentId] NVARCHAR(50) NOT NULL, ");
                str.Append(" [StudentName] NVARCHAR(50) NULL, ");
                str.Append(" [ClassId] INT NULL, ");
                str.Append(" [Answers] NVARCHAR(MAX) NULL, ");
                str.Append(" [TempAnswers] NVARCHAR(MAX) NULL, ");
                str.Append(" [RandomQuestions] NVARCHAR(MAX) NULL, ");
                str.Append(" [StartTime] DATETIME NOT NULL, ");
                str.Append(" [SubmitTime] DATETIME NULL, ");
                str.Append(" [Duration] INT DEFAULT 0, ");
                str.Append(" [TotalScore] DECIMAL(5,2) DEFAULT 0, ");
                str.Append(" [ObjectiveScore] DECIMAL(5,2) DEFAULT 0, ");
                str.Append(" [SubjectiveScore] DECIMAL(5,2) DEFAULT 0, ");
                str.Append(" [ScoreDetails] NVARCHAR(MAX) NULL, ");
                str.Append(" [Status] INT DEFAULT 0, ");
                str.Append(" [IpAddress] NVARCHAR(50) NULL, ");
                str.Append(" [UserAgent] NVARCHAR(500) NULL, ");
                str.Append(" [MarkedBy] NVARCHAR(50) NULL, ");
                str.Append(" [MarkTime] DATETIME NULL, ");
                str.Append(" [Remark] NVARCHAR(500) NULL ");
                str.Append(" )");
                DbHelperSQL.ExecuteSql(str.ToString());
            }
        }

        public static void UpdateTable1810()
        {
            if (!DbHelperSQL.TabExists("ExamAnswerLog"))
            {
                StringBuilder str = new StringBuilder();
                str.Append(" CREATE TABLE [dbo].[ExamAnswerLog] (");
                str.Append(" [LogId] BIGINT IDENTITY(1,1) PRIMARY KEY, ");
                str.Append(" [AnswerId] BIGINT NOT NULL, ");
                str.Append(" [EventType] INT NOT NULL, ");
                str.Append(" [EventData] NVARCHAR(MAX) NULL, ");
                str.Append(" [EventTime] DATETIME DEFAULT GETDATE() ");
                str.Append(" )");
                DbHelperSQL.ExecuteSql(str.ToString());
            }
        }

        public static void UpdateTable1811()
        {
            if (!DbHelperSQL.TabExists("ExamResult"))
            {
                StringBuilder str = new StringBuilder();
                str.Append(" CREATE TABLE [dbo].[ExamResult] (");
                str.Append(" [ResultId] BIGINT IDENTITY(1,1) PRIMARY KEY, ");
                str.Append(" [ExamId] INT NOT NULL, ");
                str.Append(" [AnswerId] BIGINT NOT NULL, ");
                str.Append(" [StudentId] NVARCHAR(50) NOT NULL, ");
                str.Append(" [StudentName] NVARCHAR(50) NULL, ");
                str.Append(" [ClassId] INT NULL, ");
                str.Append(" [TotalScore] DECIMAL(5,2) DEFAULT 0, ");
                str.Append(" [ObjectiveScore] DECIMAL(5,2) DEFAULT 0, ");
                str.Append(" [SubjectiveScore] DECIMAL(5,2) DEFAULT 0, ");
                str.Append(" [RankInClass] INT NULL, ");
                str.Append(" [RankInGrade] INT NULL, ");
                str.Append(" [CorrectCount] INT DEFAULT 0, ");
                str.Append(" [WrongCount] INT DEFAULT 0, ");
                str.Append(" [PartialCount] INT DEFAULT 0, ");
                str.Append(" [Duration] INT DEFAULT 0, ");
                str.Append(" [SubmitTime] DATETIME NULL, ");
                str.Append(" [Status] INT DEFAULT 1 ");
                str.Append(" )");
                DbHelperSQL.ExecuteSql(str.ToString());
            }
        }

        public static void UpdateTable1812()
        {
            if (!DbHelperSQL.TabExists("ExamDictQuestionType"))
            {
                StringBuilder str = new StringBuilder();
                str.Append(" CREATE TABLE [dbo].[ExamDictQuestionType] (");
                str.Append(" [TypeId] INT NOT NULL PRIMARY KEY, ");
                str.Append(" [TypeName] NVARCHAR(50) NOT NULL, ");
                str.Append(" [TypeCode] NVARCHAR(20) NOT NULL, ");
                str.Append(" [HasOptions] INT DEFAULT 0, ");
                str.Append(" [AutoScore] INT DEFAULT 1, ");
                str.Append(" [SortOrder] INT DEFAULT 0, ");
                str.Append(" [Status] INT DEFAULT 1 ");
                str.Append(" )");
                DbHelperSQL.ExecuteSql(str.ToString());
            }
        }

        public static void UpdateTable1813()
        {
            if (!DbHelperSQL.TabExists("ExamSurvey"))
            {
                StringBuilder str = new StringBuilder();
                str.Append(" CREATE TABLE [dbo].[ExamSurvey] (");
                str.Append(" [SurveyId] INT IDENTITY(1,1) PRIMARY KEY, ");
                str.Append(" [SurveyCode] NVARCHAR(20) NOT NULL, ");
                str.Append(" [SurveyName] NVARCHAR(200) NOT NULL, ");
                str.Append(" [SurveyType] INT DEFAULT 1, ");
                str.Append(" [Questions] NVARCHAR(MAX) NOT NULL, ");
                str.Append(" [Settings] NVARCHAR(MAX) NULL, ");
                str.Append(" [StartTime] DATETIME NULL, ");
                str.Append(" [EndTime] DATETIME NULL, ");
                str.Append(" [Anonymous] INT DEFAULT 0, ");
                str.Append(" [Status] INT DEFAULT 0, ");
                str.Append(" [CreateBy] NVARCHAR(50) NULL, ");
                str.Append(" [CreateTime] DATETIME DEFAULT GETDATE() ");
                str.Append(" )");
                DbHelperSQL.ExecuteSql(str.ToString());
            }
        }

        public static void UpdateTable1814()
        {
            if (!DbHelperSQL.TabExists("ExamSurveyAnswer"))
            {
                StringBuilder str = new StringBuilder();
                str.Append(" CREATE TABLE [dbo].[ExamSurveyAnswer] (");
                str.Append(" [AnswerId] BIGINT IDENTITY(1,1) PRIMARY KEY, ");
                str.Append(" [SurveyId] INT NOT NULL, ");
                str.Append(" [UserId] NVARCHAR(50) NULL, ");
                str.Append(" [Answers] NVARCHAR(MAX) NOT NULL, ");
                str.Append(" [SubmitTime] DATETIME DEFAULT GETDATE(), ");
                str.Append(" [IpAddress] NVARCHAR(50) NULL ");
                str.Append(" )");
                DbHelperSQL.ExecuteSql(str.ToString());
            }
        }

        public static void UpdateTable1815()
        {
            if (!DbHelperSQL.TabExists("HonorBoardSettings"))
            {
                StringBuilder str = new StringBuilder();
                str.Append(" CREATE TABLE [dbo].[HonorBoardSettings] (");
                str.Append(" [ID] INT IDENTITY(1,1) PRIMARY KEY, ");
                str.Append(" [Syear] NVARCHAR(10) NOT NULL, ");
                str.Append(" [Scope] NVARCHAR(20) NOT NULL, ");
                str.Append(" [Sgrade] INT NULL, ");
                str.Append(" [Sclass] INT NULL, ");
                str.Append(" [CreateTime] DATETIME NULL, ");
                str.Append(" [UpdateTime] DATETIME NULL ");
                str.Append(" )");
                DbHelperSQL.ExecuteSql(str.ToString());
            }
        }

        public static void UpdateTable1816()
        {
            if (!DbHelperSQL.TabExists("HonorConfig"))
            {
                StringBuilder str = new StringBuilder();
                str.Append(" CREATE TABLE [dbo].[HonorConfig] (");
                str.Append(" [HonorCode] NVARCHAR(50) NOT NULL PRIMARY KEY, ");
                str.Append(" [HonorName] NVARCHAR(50) NOT NULL, ");
                str.Append(" [HonorType] NVARCHAR(50) NOT NULL, ");
                str.Append(" [IconClass] NVARCHAR(100) NULL, ");
                str.Append(" [IconEmoji] NVARCHAR(10) NULL, ");
                str.Append(" [Description] NVARCHAR(200) NULL, ");
                str.Append(" [IsActive] BIT DEFAULT 1, ");
                str.Append(" [SortOrder] INT NULL ");
                str.Append(" )");
                DbHelperSQL.ExecuteSql(str.ToString());
            }
        }

        public static void UpdateTable1817()
        {
            if (!DbHelperSQL.TabExists("StudentHonors"))
            {
                StringBuilder str = new StringBuilder();
                str.Append(" CREATE TABLE [dbo].[StudentHonors] (");
                str.Append(" [ID] INT IDENTITY(1,1) PRIMARY KEY, ");
                str.Append(" [Snum] NVARCHAR(50) NOT NULL, ");
                str.Append(" [HonorCode] NVARCHAR(50) NOT NULL, ");
                str.Append(" [HonorLevel] INT DEFAULT 1 NOT NULL, ");
                str.Append(" [EarnDate] DATETIME DEFAULT GETDATE() NOT NULL, ");
                str.Append(" [EarnCount] INT DEFAULT 1 NOT NULL, ");
                str.Append(" [Continuous] INT DEFAULT 1 NOT NULL, ");
                str.Append(" [Term] NVARCHAR(20) NULL, ");
                str.Append(" [Remarks] NVARCHAR(500) NULL ");
                str.Append(" )");
                DbHelperSQL.ExecuteSql(str.ToString());
            }
        }

        public static void UpdateTable1818()
        {
            if (!DbHelperSQL.TabExists("performance_score"))
            {
                StringBuilder str = new StringBuilder();
                str.Append(" CREATE TABLE [dbo].[performance_score] (");
                str.Append(" [Id] INT IDENTITY(1,1) PRIMARY KEY, ");
                str.Append(" [StudentId] NVARCHAR(50) NOT NULL, ");
                str.Append(" [StudentName] NVARCHAR(50) NOT NULL, ");
                str.Append(" [Score] INT NOT NULL, ");
                str.Append(" [Reason] NVARCHAR(255) NULL, ");
                str.Append(" [CreateTime] DATETIME DEFAULT GETDATE() ");
                str.Append(" )");
                DbHelperSQL.ExecuteSql(str.ToString());
            }
        }

        public static void UpdateTable1819()
        {
            if (!DbHelperSQL.TabExists("Skdj"))
            {
                StringBuilder str = new StringBuilder();
                str.Append(" CREATE TABLE [dbo].[Skdj] (");
                str.Append(" [Ssid] INT IDENTITY(1,1) PRIMARY KEY, ");
                str.Append(" [Sstid] INT NULL, ");
                str.Append(" [Ssdate] DATETIME NULL, ");
                str.Append(" [SSyear] INT NULL, ");
                str.Append(" [SSmonth] INT NULL, ");
                str.Append(" [SSday] INT NULL, ");
                str.Append(" [SSweek] NVARCHAR(50) NULL, ");
                str.Append(" [Ssession] NVARCHAR(20) NULL, ");
                str.Append(" [SSgrade] INT NULL, ");
                str.Append(" [SSclass] INT NULL, ");
                str.Append(" [Ssctitle] NVARCHAR(MAX) NULL, ");
                str.Append(" [Sstname] NVARCHAR(50) NULL, ");
                str.Append(" [Ssnotes] NVARCHAR(MAX) NULL ");
                str.Append(" )");
                DbHelperSQL.ExecuteSql(str.ToString());
            }
        }

        public static void UpdateTable1820()
        {
            if (!DbHelperSQL.TabExists("student_scores"))
            {
                StringBuilder str = new StringBuilder();
                str.Append(" CREATE TABLE [dbo].[student_scores] (");
                str.Append(" [ID] INT IDENTITY(1,1) PRIMARY KEY, ");
                str.Append(" [StudentID] NVARCHAR(20) NOT NULL, ");
                str.Append(" [Qattitude] DECIMAL(5,2) DEFAULT 0, ");
                str.Append(" [Wscore] DECIMAL(5,2) DEFAULT 0, ");
                str.Append(" [CreateDate] DATE DEFAULT GETDATE(), ");
                str.Append(" [CreatedAt] DATETIME DEFAULT GETDATE() ");
                str.Append(" )");
                DbHelperSQL.ExecuteSql(str.ToString());
            }
        }

        public static void UpdateTable1821()
        {
            if (!DbHelperSQL.TabExists("Teachers"))
            {
                StringBuilder str = new StringBuilder();
                str.Append(" CREATE TABLE [dbo].[Teachers] (");
                str.Append(" [Tid] INT IDENTITY(1,1) PRIMARY KEY, ");
                str.Append(" [TeacherName] NVARCHAR(50) NULL, ");
                str.Append(" [TeacherPwd] NVARCHAR(50) NULL, ");
                str.Append(" [Theme] NVARCHAR(50) NULL, ");
                str.Append(" [Tdate] DATETIME NULL ");
                str.Append(" )");
                DbHelperSQL.ExecuteSql(str.ToString());
            }
        }

        public static void UpdateTable1822()
        {
            if (!DbHelperSQL.TabExists("TempSeat"))
            {
                StringBuilder str = new StringBuilder();
                str.Append(" CREATE TABLE [dbo].[TempSeat] (");
                str.Append(" [Tid] INT IDENTITY(1,1) PRIMARY KEY, ");
                str.Append(" [Snum] NVARCHAR(50) NOT NULL, ");
                str.Append(" [TempIp] NVARCHAR(50) NULL, ");
                str.Append(" [TempSeat] NVARCHAR(50) NULL, ");
                str.Append(" [ExpireTime] DATETIME NOT NULL, ");
                str.Append(" [CreateTime] DATETIME NOT NULL ");
                str.Append(" )");
                DbHelperSQL.ExecuteSql(str.ToString());
            }
        }

        public static void UpdateTable1823()
        {
            if (!DbHelperSQL.TabExists("ThemeSettings"))
            {
                StringBuilder str = new StringBuilder();
                str.Append(" CREATE TABLE [dbo].[ThemeSettings] (");
                str.Append(" [SettingId] INT IDENTITY(1,1) PRIMARY KEY, ");
                str.Append(" [SettingKey] NVARCHAR(50) NULL, ");
                str.Append(" [SettingValue] NVARCHAR(200) NULL, ");
                str.Append(" [SettingDesc] NVARCHAR(200) NULL, ");
                str.Append(" [CreatedDate] DATETIME NULL ");
                str.Append(" )");
                DbHelperSQL.ExecuteSql(str.ToString());
            }
        }

        public static void UpdateTable1824()
        {
            if (!DbHelperSQL.TabExists("TimeSlots"))
            {
                StringBuilder str = new StringBuilder();
                str.Append(" CREATE TABLE [dbo].[TimeSlots] (");
                str.Append(" [SlotID] INT IDENTITY(1,1) PRIMARY KEY, ");
                str.Append(" [SlotName] NVARCHAR(100) NOT NULL, ");
                str.Append(" [StartTime] TIME NOT NULL, ");
                str.Append(" [EndTime] TIME NOT NULL, ");
                str.Append(" [DisplayOrder] INT NOT NULL ");
                str.Append(" )");
                DbHelperSQL.ExecuteSql(str.ToString());
            }
        }

        /// <summary>
        /// 补丁 1921 — 作息表档案（学段）与年级区间，支持小学/初中/高中不同作息
        /// </summary>
        public static void UpdateTable1921()
        {
            // 1) 作息表档案
            if (!DbHelperSQL.TabExists("TimeSlotProfiles"))
            {
                StringBuilder str = new StringBuilder();
                str.Append(" CREATE TABLE [dbo].[TimeSlotProfiles] (");
                str.Append(" [ProfileID] INT IDENTITY(1,1) PRIMARY KEY, ");
                str.Append(" [ProfileName] NVARCHAR(50) NOT NULL, ");
                str.Append(" [GradeFrom] INT NOT NULL DEFAULT 1, ");
                str.Append(" [GradeTo] INT NOT NULL DEFAULT 12, ");
                str.Append(" [DisplayOrder] INT NOT NULL DEFAULT 0 ");
                str.Append(" )");
                DbHelperSQL.ExecuteSql(str.ToString());
            }

            // 2) TimeSlots 增加 ProfileID
            if (DbHelperSQL.TabExists("TimeSlots") && !DbHelperSQL.ColumnExists("TimeSlots", "ProfileID"))
            {
                DbHelperSQL.AddColumn("TimeSlots", "ProfileID", "int", null);
            }

            // 3) CourseSchedule 增加 ProfileID
            if (DbHelperSQL.TabExists("CourseSchedule") && !DbHelperSQL.ColumnExists("CourseSchedule", "ProfileID"))
            {
                DbHelperSQL.AddColumn("CourseSchedule", "ProfileID", "int", null);
            }

            // 4) 保证至少一个默认档案，并回填现有数据，保持升级后行为不变
            object profileCountObj = DbHelperSQL.GetSingle("SELECT COUNT(1) FROM TimeSlotProfiles");
            int profileCount = profileCountObj != null ? Convert.ToInt32(profileCountObj) : 0;
            if (profileCount == 0)
            {
                DbHelperSQL.ExecuteSql("INSERT INTO TimeSlotProfiles (ProfileName, GradeFrom, GradeTo, DisplayOrder) VALUES (N'默认作息', 1, 12, 0)");
            }

            object defaultProfileObj = DbHelperSQL.GetSingle("SELECT TOP 1 ProfileID FROM TimeSlotProfiles ORDER BY DisplayOrder, ProfileID");
            if (defaultProfileObj != null && defaultProfileObj != DBNull.Value)
            {
                int defaultProfileId = Convert.ToInt32(defaultProfileObj);

                if (DbHelperSQL.TabExists("TimeSlots"))
                {
                    DbHelperSQL.ExecuteSql("UPDATE TimeSlots SET ProfileID=" + defaultProfileId + " WHERE ProfileID IS NULL");
                }

                if (DbHelperSQL.TabExists("CourseSchedule"))
                {
                    DbHelperSQL.ExecuteSql("UPDATE CourseSchedule SET ProfileID=" + defaultProfileId + " WHERE ProfileID IS NULL");
                }
            }
        }

        public static void UpdateTable1825()
        {
            string QuizTable = "Quiz";
            string[] fields = { "BankId", "Difficulty", "Tags", "OptionsJson", "QuestionConfig", "KnowledgePoint", "UseCount" };
            string[] types = { "int", "int", "nvarchar(500)", "nvarchar(MAX)", "nvarchar(MAX)", "nvarchar(200)", "int" };
            object[] defaults = { null, 1, null, null, null, null, 0 };
            
            for (int i = 0; i < fields.Length; i++)
            {
                if (!DbHelperSQL.ColumnExists(QuizTable, fields[i]))
                {
                    DbHelperSQL.AddColumn(QuizTable, fields[i], types[i], defaults[i]);
                }
            }
        }

        public static void UpdateTable1826()
        {
            string QuizGradeTable = "QuizGrade";
            string[] fields = { "Qfill", "Qmatch", "Qcategory", "Qessay", "Qnpfield", "Qselectfield", "Qscorefield", "Qmatrixfield", "Qmultiblankfield" };
            string type = "int";
            object defaultVal = 1;
            
            for (int i = 0; i < fields.Length; i++)
            {
                if (!DbHelperSQL.ColumnExists(QuizGradeTable, fields[i]))
                {
                    if (fields[i] == "Qnpfield" || fields[i] == "Qselectfield" || fields[i] == "Qscorefield" || fields[i] == "Qmatrixfield")
                        defaultVal = 0;
                    else
                        defaultVal = 1;
                    DbHelperSQL.AddColumn(QuizGradeTable, fields[i], type, defaultVal);
                }
            }
        }

        public static void UpdateTable1827()
        {
            string ResultTable = "Result";
            string Ranswer = "Ranswer";
            if (!DbHelperSQL.ColumnExists(ResultTable, Ranswer))
            {
                DbHelperSQL.AddColumn(ResultTable, Ranswer, "NVARCHAR(MAX)", null);
            }
        }

        public static void UpdateTable1828()
        {
            string RoomTable = "Room";
            string[] fields = { "ClassName", "Campus", "Rinternet" };
            string[] types = { "nvarchar(100)", "nvarchar(100)", "bit" };
            object[] defaults = { null, "", 0 };
            
            for (int i = 0; i < fields.Length; i++)
            {
                if (!DbHelperSQL.ColumnExists(RoomTable, fields[i]))
                {
                    DbHelperSQL.AddColumn(RoomTable, fields[i], types[i], defaults[i]);
                }
            }
        }

        public static void UpdateTable1829()
        {
            string SigninTable = "Signin";
            string[] fields = { "Qtitle", "Qsession", "Qonline" };
            string[] types = { "nvarchar(MAX)", "nvarchar(50)", "bit" };
            object[] defaults = { null, null, 0 };
            
            for (int i = 0; i < fields.Length; i++)
            {
                if (!DbHelperSQL.ColumnExists(SigninTable, fields[i]))
                {
                    DbHelperSQL.AddColumn(SigninTable, fields[i], types[i], defaults[i]);
                }
            }
        }

        public static void UpdateTable1830()
        {
            string StudentsTable = "Students";
            string[] fields = { "SigninCount", "Sfixedip", "Sseat", "Theme" };
            string[] types = { "int", "nvarchar(50)", "nvarchar(20)", "nvarchar(50)" };
            object[] defaults = { 0, null, null, null };
            
            for (int i = 0; i < fields.Length; i++)
            {
                if (!DbHelperSQL.ColumnExists(StudentsTable, fields[i]))
                {
                    DbHelperSQL.AddColumn(StudentsTable, fields[i], types[i], defaults[i]);
                }
            }
        }

        public static void UpdateTable1831()
        {
            string SurveyTable = "Survey";
            string[] fields = { "YunXuXueShengChuTi", "Qscorefield", "Qnpfield", "Qmatrixfield", "Qselectfield" };
            string[] types = { "bit", "int", "int", "int", "int" };
            object[] defaults = { 0, 0, 0, 0, 0 };
            
            for (int i = 0; i < fields.Length; i++)
            {
                if (!DbHelperSQL.ColumnExists(SurveyTable, fields[i]))
                {
                    DbHelperSQL.AddColumn(SurveyTable, fields[i], types[i], defaults[i]);
                }
            }
        }

        public static void UpdateTable1832()
        {
            string SurveyFeedbackTable = "SurveyFeedback";
            string[] fields = { "FBlanks", "FError", "FCiShu" };
            string[] types = { "nvarchar(MAX)", "nvarchar(MAX)", "int" };
            object[] defaults = { null, null, 0 };
            
            for (int i = 0; i < fields.Length; i++)
            {
                if (!DbHelperSQL.ColumnExists(SurveyFeedbackTable, fields[i]))
                {
                    DbHelperSQL.AddColumn(SurveyFeedbackTable, fields[i], types[i], defaults[i]);
                }
            }
        }

        public static void UpdateTable1833()
        {
            string SurveyItemTable = "SurveyItem";
            string[] fields = { "Image", "SortOrder" };
            string[] types = { "nvarchar(500)", "int" };
            object[] defaults = { null, 0 };
            
            for (int i = 0; i < fields.Length; i++)
            {
                if (!DbHelperSQL.ColumnExists(SurveyItemTable, fields[i]))
                {
                    DbHelperSQL.AddColumn(SurveyItemTable, fields[i], types[i], defaults[i]);
                }
            }
        }

        public static void UpdateTable1834()
        {
        }

        /// <summary>
        /// 更新Survey表，添加Venableai列
        /// </summary>
        public static void UpdateTableSurveyVenableai()
        {
            string SurveyTable = "Survey";
            string Venableai = "Venableai";
            if (!DbHelperSQL.ColumnExists(SurveyTable, Venableai))
            {
                DbHelperSQL.AddColumn(SurveyTable, Venableai, "bit", 0);
            }
        }

        public static void UpdateTableSurveyQuestionFields()
        {
            string SurveyQuestionTable = "SurveyQuestion";
            string[] fields = { "ChuTiRen", "ChuTiRenID", "ZhuangTai", "DianZan", "CanKaoYe", "Qtype", "QuestionConfig", "MinLength", "MaxLength", "Required", "SortOrder" };
            string[] types = { "nvarchar(50)", "nvarchar(50)", "int", "nvarchar(MAX)", "nvarchar(MAX)", "int", "nvarchar(MAX)", "int", "int", "bit", "int" };
            object[] defaults = { null, null, 1, null, null, 0, null, null, null, 1, 0 };
            
            for (int i = 0; i < fields.Length; i++)
            {
                if (!DbHelperSQL.ColumnExists(SurveyQuestionTable, fields[i]))
                {
                    DbHelperSQL.AddColumn(SurveyQuestionTable, fields[i], types[i], defaults[i]);
                }
            }
        }

        public static void UpdateTable1916()
        {
            string StudentsTable = "Students";
            string[] fields = { "Slearnscore", "Speerevalscore", "Swebstudy", "Sautonomic", "Sgame", "Sdetect", "Ssignin" };
            string[] types = { "int", "int", "int", "int", "int", "int", "int" };
            object[] defaults = { 0, 0, 0, 0, 0, 0, 0 };
            
            for (int i = 0; i < fields.Length; i++)
            {
                if (!DbHelperSQL.ColumnExists(StudentsTable, fields[i]))
                {
                    DbHelperSQL.AddColumn(StudentsTable, fields[i], types[i], defaults[i]);
                }
            }
        }

        public static void InitTimeSlots()
        {
            // 确保作息表档案存在
            UpdateTable1921();

            if (!DbHelperSQL.TabExists("TimeSlots"))
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("CREATE TABLE [dbo].[TimeSlots] (");
                sb.Append("[SlotID] INT IDENTITY(1,1) PRIMARY KEY,");
                sb.Append("[SlotName] NVARCHAR(50) NOT NULL,");
                sb.Append("[StartTime] NVARCHAR(10) NOT NULL,");
                sb.Append("[EndTime] NVARCHAR(10) NOT NULL,");
                sb.Append("[ProfileID] INT NULL,");
                sb.Append("[DisplayOrder] INT NOT NULL DEFAULT 0");
                sb.Append(")");
                DbHelperSQL.ExecuteSql(sb.ToString());
            }

            if (!DbHelperSQL.ColumnExists("TimeSlots", "ProfileID"))
            {
                DbHelperSQL.AddColumn("TimeSlots", "ProfileID", "int", null);
            }

            object defaultProfileObj = DbHelperSQL.GetSingle("SELECT TOP 1 ProfileID FROM TimeSlotProfiles ORDER BY DisplayOrder, ProfileID");
            int defaultProfileId = (defaultProfileObj != null && defaultProfileObj != DBNull.Value) ? Convert.ToInt32(defaultProfileObj) : 0;

            object countObj = DbHelperSQL.GetSingle("SELECT COUNT(1) FROM TimeSlots");
            int count = countObj != null ? Convert.ToInt32(countObj) : 0;

            if (count == 0)
            {
                string[] slotNames = { "第1节", "第2节", "第3节", "第4节", "第5节", "第6节", "第7节", "第8节" };
                string[] startTimes = { "08:00", "08:50", "09:50", "10:40", "14:00", "14:50", "15:40", "16:30" };
                string[] endTimes = { "08:45", "09:35", "10:35", "11:25", "14:45", "15:35", "16:25", "17:15" };

                for (int i = 0; i < slotNames.Length; i++)
                {
                    string sql = string.Format(
                        "INSERT INTO TimeSlots (SlotName, StartTime, EndTime, ProfileID, DisplayOrder) VALUES ('{0}', '{1}:00', '{2}:00', {3}, {4})",
                        slotNames[i], startTimes[i], endTimes[i], defaultProfileId, i + 1);
                    DbHelperSQL.ExecuteSql(sql);
                }
            }

            if (defaultProfileId > 0)
            {
                DbHelperSQL.ExecuteSql("UPDATE TimeSlots SET ProfileID=" + defaultProfileId + " WHERE ProfileID IS NULL");
            }
        }

        /// <summary>
        /// 补丁 1917 — Soft 表添加免学分下载字段 Ffree
        /// </summary>
        public static void UpdateTable1917()
        {
            string table = "Soft";
            if (!DbHelperSQL.ColumnExists(table, "Ffree"))
            {
                DbHelperSQL.AddColumn(table, "Ffree", "bit", 0);
            }
        }

        public static void UpdateTable1918()
        {
            if (!DbHelperSQL.ColumnExists("Answers", "Acredit"))
            {
                DbHelperSQL.AddColumn("Answers", "Acredit", "int", -1);
            }

            if (!DbHelperSQL.ColumnExists("Exams", "Eorder"))
            {
                DbHelperSQL.AddColumn("Exams", "Eorder", "nvarchar(50)", null);
            }
        }

        /// <summary>
        /// 补丁 1919 — Room 表添加分数/等级切换字段 Rlevel
        /// </summary>
        public static void UpdateTable1919()
        {
            if (!DbHelperSQL.ColumnExists("Room", "Rlevel"))
            {
                DbHelperSQL.AddColumn("Room", "Rlevel", "bit", 0);
            }
        }

        /// <summary>
        /// 补丁 1920 — 新增调查问卷表 SurveyPaper 与调查答卷表 SurveyResponse
        /// </summary>
        public static void UpdateTable1920()
        {
            if (!DbHelperSQL.TabExists("SurveyPaper"))
            {
                StringBuilder sb = new StringBuilder();
                sb.Append(" CREATE TABLE [dbo].[SurveyPaper] (");
                sb.Append(" [Sid] INT IDENTITY(1,1) NOT NULL PRIMARY KEY, ");
                sb.Append(" [Stitle] NVARCHAR(100) NULL, ");
                sb.Append(" [Sdescription] NVARCHAR(500) NULL, ");
                sb.Append(" [Scid] INT NULL, ");
                sb.Append(" [Shid] INT NULL, ");
                sb.Append(" [Stime] DATETIME NULL, ");
                sb.Append(" [Sclose] BIT NULL, ");
                sb.Append(" [Scount] INT NULL, ");
                sb.Append(" [Sdata] NTEXT NULL, ");
                sb.Append(" [Sorder] NVARCHAR(50) NULL ");
                sb.Append(" )");
                DbHelperSQL.ExecuteSql(sb.ToString());
            }

            if (!DbHelperSQL.TabExists("SurveyResponse"))
            {
                StringBuilder sb = new StringBuilder();
                sb.Append(" CREATE TABLE [dbo].[SurveyResponse] (");
                sb.Append(" [Rid] INT IDENTITY(1,1) NOT NULL PRIMARY KEY, ");
                sb.Append(" [Sid] INT NULL, ");
                sb.Append(" [Rsid] INT NULL, ");
                sb.Append(" [Rsnum] NVARCHAR(50) NULL, ");
                sb.Append(" [Rsname] NVARCHAR(50) NULL, ");
                sb.Append(" [Rsgrade] INT NULL, ");
                sb.Append(" [Rsclass] INT NULL, ");
                sb.Append(" [Rtime] DATETIME NULL, ");
                sb.Append(" [Rdata] NTEXT NULL ");
                sb.Append(" )");
                DbHelperSQL.ExecuteSql(sb.ToString());
            }
        }

        /// <summary>
        /// 补丁 1930 — 新增数据收集表 QfTask（收集任务，按学案可多个）与收集数据表 QfData（一学生一表一条，重复提交为修改）
        /// </summary>
        public static void UpdateTable1930()
        {
            if (!DbHelperSQL.TabExists("QfTask"))
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("CREATE TABLE [dbo].[QfTask] (");
                sb.Append("[Qid] INT IDENTITY(1,1) PRIMARY KEY,");
                sb.Append("[Qtitle] NVARCHAR(200) NOT NULL DEFAULT '',");
                sb.Append("[Qcid] INT NOT NULL DEFAULT 0,");
                sb.Append("[Qschema] NVARCHAR(MAX) NULL,");
                sb.Append("[Qowner] INT NOT NULL DEFAULT 0,");
                sb.Append("[Qpublish] INT NOT NULL DEFAULT 0,");
                sb.Append("[Qdate] DATETIME NOT NULL DEFAULT GETDATE()");
                sb.Append(")");
                DbHelperSQL.ExecuteSql(sb.ToString());
            }
            if (!DbHelperSQL.IndexExists("QfTask", "IX_QfTask_Qcid"))
            {
                // 与 database/upgrade_qftask_1930.sql 对齐：按学案索引，供 Dal 列出本学案收集表
                DbHelperSQL.ExecuteSql("CREATE NONCLUSTERED INDEX [IX_QfTask_Qcid] ON [dbo].[QfTask]([Qcid])");
            }
            if (!DbHelperSQL.TabExists("QfData"))
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("CREATE TABLE [dbo].[QfData] (");
                sb.Append("[Did] INT IDENTITY(1,1) PRIMARY KEY,");
                sb.Append("[Qid] INT NOT NULL DEFAULT 0,");
                sb.Append("[Dsid] INT NOT NULL DEFAULT 0,");
                sb.Append("[Dsnum] NVARCHAR(50) NOT NULL DEFAULT '',");
                sb.Append("[Dsname] NVARCHAR(50) NOT NULL DEFAULT '',");
                sb.Append("[Dgrade] INT NOT NULL DEFAULT 0,");
                sb.Append("[Dclass] INT NOT NULL DEFAULT 0,");
                sb.Append("[Dgroup] INT NOT NULL DEFAULT 0,");
                sb.Append("[Ddata] NVARCHAR(MAX) NULL,");
                sb.Append("[Dtime] DATETIME NOT NULL DEFAULT GETDATE(),");
                sb.Append("[Dip] NVARCHAR(50) NOT NULL DEFAULT '',");
                sb.Append("CONSTRAINT [UQ_QfData_QidDsid] UNIQUE([Qid],[Dsid])");
                sb.Append(")");
                DbHelperSQL.ExecuteSql(sb.ToString());
            }
            if (!DbHelperSQL.IndexExists("QfData", "IX_QfData_Qid"))
            {
                DbHelperSQL.ExecuteSql("CREATE NONCLUSTERED INDEX [IX_QfData_Qid] ON [dbo].[QfData]([Qid])");
            }
        }

        /// <summary>
        /// 补丁 1931 — 新增 CourseKB 表（学案-知识库绑定，AI 对话按课注入用）
        /// </summary>
        public static void UpdateTable1931()
        {
            if (!DbHelperSQL.TabExists("CourseKB"))
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("CREATE TABLE [dbo].[CourseKB] (");
                sb.Append("[Id] INT IDENTITY(1,1) PRIMARY KEY,");
                sb.Append("[Cid] INT NOT NULL DEFAULT 0,");
                sb.Append("[KbPath] NVARCHAR(255) NOT NULL DEFAULT '',");
                sb.Append("[CreateTime] DATETIME NOT NULL DEFAULT GETDATE()");
                sb.Append(")");
                DbHelperSQL.ExecuteSql(sb.ToString());
            }
            if (!DbHelperSQL.IndexExists("CourseKB", "IX_CourseKB_Cid"))
            {
                // 与 database/upgrade_coursekb.sql 对齐：按学案索引，供 DAL 按 Cid 查询
                DbHelperSQL.ExecuteSql("CREATE NONCLUSTERED INDEX [IX_CourseKB_Cid] ON [dbo].[CourseKB]([Cid])");
            }
        }

        /// <summary>
        /// 补丁 1933 — QfData 增加数据分字段 Dscore
        /// （-1 表示未打分；10/8/6/4/2/0 分别对应 A/B/C/D/E/F，满分 10 分）
        /// </summary>
        public static void UpdateTable1933()
        {
            if (!DbHelperSQL.ColumnExists("QfData", "Dscore"))
            {
                // 不用 AddColumn(...,-1)：那个重载里的 -1 是“不加 default”的哨兵，NOT NULL 列会建失败
                DbHelperSQL.ExecuteSql("alter table QfData add Dscore int not null default -1");
            }
        }

        /// <summary>
        /// 补丁 1934 — 修正 QfData.Dscore 的默认值与历史 0 分。
        /// 该列早先用 default 0 建过，0 现在等于 F（最低等级），
        /// 于是「未打分」的新提交显示成 F，加列时也已把当时的旧提交全部回填成 0。
        /// 这里把默认约束改成 -1，并把被回填出来的 0 分统一改成 -1（未打分）。
        /// </summary>
        public static void UpdateTable1934()
        {
            if (!DbHelperSQL.ColumnExists("QfData", "Dscore"))
                return;

            // 默认约束名由系统生成，需要先查出来再删；一列最多一个默认约束
            DbHelperSQL.ExecuteSql(
                "declare @df sysname;" +
                "select @df=dc.name from sys.default_constraints dc" +
                " join sys.columns c on c.default_object_id=dc.object_id" +
                " where dc.parent_object_id=object_id('QfData') and c.name='Dscore';" +
                "if @df is not null exec('alter table QfData drop constraint '+@df);" +
                "alter table QfData add default -1 for Dscore;");

            // 历史 0 分来自建列时的 default 0 回填，不是老师真的打了 F
            DbHelperSQL.ExecuteSql("update QfData set Dscore=-1 where Dscore=0");
        }

        /// <summary>
        /// 补丁 1935 — examext 多题型改造（直连平台题库）：
        ///  xztexam.exsource 标记试卷题目来源（0=旧 xztquesdb，1=ExamQuestion）；
        ///  xztqutestrec.optstats 存放选项级选择分布 JSON（支持多选与超过4个选项）。
        ///  xzt* 为 examext 独立附加表，可能未建，须先判表是否存在。
        /// </summary>
        public static void UpdateTable1935()
        {
            if (DbHelperSQL.TabExists("xztexam") && !DbHelperSQL.ColumnExists("xztexam", "exsource"))
            {
                DbHelperSQL.ExecuteSql("alter table xztexam add exsource int not null default 0");
            }
            if (DbHelperSQL.TabExists("xztqutestrec") && !DbHelperSQL.ColumnExists("xztqutestrec", "optstats"))
            {
                DbHelperSQL.ExecuteSql("alter table xztqutestrec add optstats nvarchar(max) null");
            }
        }

        /// <summary>
        /// 补丁 1936 — examext 随机练习题级选择表 xztrandqu：
        ///  记录教师为随机练习勾选的平台题库题目（bankid + qid），有行即入选。
        ///  xzt* 为 examext 独立附加表，未安装 examext 时不建表（以 xztunit 是否存在判定）。
        /// </summary>
        public static void UpdateTable1936()
        {
            if (!DbHelperSQL.TabExists("xztunit")) { return; }
            DbHelperSQL.ExecuteSql(
                "IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name='xztrandqu') " +
                "CREATE TABLE [dbo].[xztrandqu](" +
                "[bankid] [int] NOT NULL," +
                "[qid] [bigint] NOT NULL," +
                "CONSTRAINT [PK_xztrandqu] PRIMARY KEY CLUSTERED ([bankid] ASC, [qid] ASC))");
        }

        /// <summary>
        /// 补丁 1937 — 加宽 xztstscore.examdata：
        ///  该列原为 nchar(808)，题库试卷（exsource=1）在此保存学生作答 JSON，
        ///  约 30 题即超长被截断，导致逐题明细分析只能统计到前若干题；
        ///  改为 nvarchar(4000)，可容纳 50 题及以上试卷的完整作答。
        ///  xztstscore 为 examext 附加表，未安装 examext 时不处理。
        /// </summary>
        public static void UpdateTable1937()
        {
            if (!DbHelperSQL.TabExists("xztstscore")) { return; }
            // max_length>0 排除 nvarchar(max)(-1)；<8000 说明尚未加宽（nchar(808) 为 1616 字节）
            DbHelperSQL.ExecuteSql(
                "IF EXISTS (SELECT 1 FROM sys.columns c JOIN sys.tables t ON c.object_id=t.object_id " +
                "WHERE t.name='xztstscore' AND c.name='examdata' AND c.max_length>0 AND c.max_length<8000) " +
                "ALTER TABLE xztstscore ALTER COLUMN examdata nvarchar(4000) NOT NULL");
        }

        /// <summary>
        /// 补丁 1938 — 题库增加单元字段 ExamQuestionBank.Unit（题库分类改为 年级 + 单元）
        /// </summary>
        public static void UpdateTable1938()
        {
            if (!DbHelperSQL.TabExists("ExamQuestionBank")) { return; }
            DbHelperSQL.ExecuteSql(
                "IF NOT EXISTS (SELECT 1 FROM sys.columns c JOIN sys.tables t ON c.object_id=t.object_id " +
                "WHERE t.name='ExamQuestionBank' AND c.name='Unit') " +
                "ALTER TABLE ExamQuestionBank ADD [Unit] nvarchar(100) NULL");
        }

        /// <summary>
        /// 补丁 1939 — 导航表增加隐藏标记 ListMenu.Lhide
        /// 发布(Lshow)=是否出现在 start.aspx 与学生导航；隐藏(Lhide)=学生看得到栏目名称但点不进去
        /// </summary>
        public static void UpdateTable1939()
        {
            if (!DbHelperSQL.TabExists("ListMenu")) { return; }
            DbHelperSQL.ExecuteSql(
                "IF NOT EXISTS (SELECT 1 FROM sys.columns c JOIN sys.tables t ON c.object_id=t.object_id " +
                "WHERE t.name='ListMenu' AND c.name='Lhide') " +
                "ALTER TABLE ListMenu ADD [Lhide] bit NOT NULL DEFAULT 0");
        }

        /// <summary>
        /// 补丁 1940 — 登录链高并发 CPU 优化：为热点表补充缺失索引
        /// Signin 约 200 万行，登录签到按 Qsid+日期 查询/更新原先走全表扫描
        /// </summary>
        public static void UpdateTable1940()
        {
            if (DbHelperSQL.TabExists("Signin"))
            {
                if (!DbHelperSQL.IndexExists("Signin", "IX_Signin_Qsid_Date"))
                    DbHelperSQL.ExecuteSql("create nonclustered index IX_Signin_Qsid_Date on Signin (Qsid asc, Qyear asc, Qmonth asc, Qday asc)");
                if (!DbHelperSQL.IndexExists("Signin", "IX_Signin_Date"))
                    DbHelperSQL.ExecuteSql("create nonclustered index IX_Signin_Date on Signin (Qyear asc, Qmonth asc, Qday asc) include (Qsid)");
                if (!DbHelperSQL.IndexExists("Signin", "IX_Signin_Qnum_Qdate"))
                    DbHelperSQL.ExecuteSql("create nonclustered index IX_Signin_Qnum_Qdate on Signin (Qnum asc, Qdate asc)");
            }
            if (DbHelperSQL.TabExists("Students") && !DbHelperSQL.IndexExists("Students", "IX_Students_Snum"))
                DbHelperSQL.ExecuteSql("create nonclustered index IX_Students_Snum on Students (Snum asc)");
            if (DbHelperSQL.TabExists("Computers") && !DbHelperSQL.IndexExists("Computers", "IX_Computers_Pip"))
                DbHelperSQL.ExecuteSql("create nonclustered index IX_Computers_Pip on Computers (Pip asc)");
        }

        /// <summary>
        /// 补丁 1941 — 教室表增加"教师推送栏目"标记 Room.Rlid / Rpushtime
        /// 教师在上课页点击某个栏目推送给学生后，学生端轮询按本班读取并统一跳转到该栏目
        /// </summary>
        public static void UpdateTable1941()
        {
            if (!DbHelperSQL.TabExists("Room")) { return; }
            DbHelperSQL.ExecuteSql(
                "IF NOT EXISTS (SELECT 1 FROM sys.columns c JOIN sys.tables t ON c.object_id=t.object_id " +
                "WHERE t.name='Room' AND c.name='Rlid') " +
                "ALTER TABLE Room ADD [Rlid] int NOT NULL DEFAULT 0");
            DbHelperSQL.ExecuteSql(
                "IF NOT EXISTS (SELECT 1 FROM sys.columns c JOIN sys.tables t ON c.object_id=t.object_id " +
                "WHERE t.name='Room' AND c.name='Rpushtime') " +
                "ALTER TABLE Room ADD [Rpushtime] datetime NULL");
        }

        /// <summary>
        /// 补丁 1942 — 教室表增加"学生导航栏目位置"标记 Room.Rnavpos
        /// 0=顶部（默认，学案导航条在顶部），1=左侧（悬浮固定在活动内容左侧）
        /// </summary>
        public static void UpdateTable1942()
        {
            if (!DbHelperSQL.TabExists("Room")) { return; }
            DbHelperSQL.ExecuteSql(
                "IF NOT EXISTS (SELECT 1 FROM sys.columns c JOIN sys.tables t ON c.object_id=t.object_id " +
                "WHERE t.name='Room' AND c.name='Rnavpos') " +
                "ALTER TABLE Room ADD [Rnavpos] int NOT NULL DEFAULT 0");
        }

        /// <summary>
        /// 补丁 1943 — 教师表增加"评分权重设置"字段 Teacher.Hscoreweight
        /// 以逗号分隔的短串保存 pingjia.aspx 的 7 项权重与各项勾选，供该教师跨设备复用
        /// </summary>
        public static void UpdateTable1943()
        {
            if (!DbHelperSQL.TabExists("Teacher")) { return; }
            DbHelperSQL.ExecuteSql(
                "IF NOT EXISTS (SELECT 1 FROM sys.columns c JOIN sys.tables t ON c.object_id=t.object_id " +
                "WHERE t.name='Teacher' AND c.name='Hscoreweight') " +
                "ALTER TABLE Teacher ADD [Hscoreweight] nvarchar(500) NULL");
        }

        /// <summary>
        /// 补丁 1945 — AIProvider 增加 Hid（归属教师账号）字段：
        /// API Key 与「教师账号 + 其管辖班级」绑定，学生按班级归到教师后取该教师的默认 Provider。
        /// 历史记录 Hid 为 NULL，不再对任何教师可见（需教师各自重新配置）。
        /// </summary>
        public static void UpdateTable1945()
        {
            if (!DbHelperSQL.TabExists("AIProvider")) { return; }
            DbHelperSQL.ExecuteSql(
                "IF NOT EXISTS (SELECT 1 FROM sys.columns c JOIN sys.tables t ON c.object_id=t.object_id " +
                "WHERE t.name='AIProvider' AND c.name='Hid') " +
                "ALTER TABLE AIProvider ADD [Hid] int NULL");
        }

        /// <summary>
        /// 补丁 1946 — 活动表增加"完成方式"标记 Mission.Mdatacollect
        /// 0=普通记录（默认，学生点「保存」上传作品后算完成课堂活动任务）；
        /// 1=数据收集（学生在其收集页提交数据后即算完成课堂活动任务）
        /// </summary>
        public static void UpdateTable1946()
        {
            if (!DbHelperSQL.TabExists("Mission")) { return; }
            DbHelperSQL.ExecuteSql(
                "IF NOT EXISTS (SELECT 1 FROM sys.columns c JOIN sys.tables t ON c.object_id=t.object_id " +
                "WHERE t.name='Mission' AND c.name='Mdatacollect') " +
                "ALTER TABLE Mission ADD [Mdatacollect] bit NOT NULL DEFAULT 0");
        }

        /// <summary>
        /// 补丁 1947 — 教室表增加「锁定成员退组」标记 Room.Rquitlock
        /// 默认 1（与分组页「锁定成员退组」默认勾选一致）：锁定时学生不能在「我的小组」自行退组，
        /// 教师可在 teacher/grouping.aspx 取消勾选放行；状态按年级+班级持久化，不再是页面临时状态。
        /// </summary>
        public static void UpdateTable1947()
        {
            if (!DbHelperSQL.TabExists("Room")) { return; }
            DbHelperSQL.ExecuteSql(
                "IF NOT EXISTS (SELECT 1 FROM sys.columns c JOIN sys.tables t ON c.object_id=t.object_id " +
                "WHERE t.name='Room' AND c.name='Rquitlock') " +
                "ALTER TABLE Room ADD [Rquitlock] bit NOT NULL DEFAULT 1");
        }

        /// <summary>
        /// 补丁 1944 — 把 examext 附加表纳入统一迁移，升级/全新安装时自动补建，
        /// 无需再手工执行 examext/帮助说明/Createxztdb.sql。
        /// 结构取 examext 现有最新形态（含 xztexam.exsource、xztqutestrec.optstats、
        /// xztstscore.examdata nvarchar(4000) 与 xztrandqu），逐表「不存在才建」，幂等可重复执行。
        /// </summary>
        public static void UpdateTable1944()
        {
            string[,] tables = new string[,] {
                { "xztunit",
                  "CREATE TABLE [dbo].[xztunit](" +
                  "[unitid] [int] NOT NULL," +
                  "[unitname] [nchar](20) NOT NULL," +
                  "[isrand] [int] NOT NULL DEFAULT ((0))," +
                  "[isfree] [int] NOT NULL DEFAULT ((0))," +
                  "[memo] [nchar](200) NULL," +
                  "CONSTRAINT [PK_xztunit] PRIMARY KEY CLUSTERED ([unitid] ASC))" },
                { "xztquesdb",
                  "CREATE TABLE [dbo].[xztquesdb](" +
                  "[xztid] [int] IDENTITY(1,1) NOT NULL," +
                  "[unitid] [int] NOT NULL," +
                  "[xztques] [nchar](520) NOT NULL DEFAULT (N'题目数据待添加编辑')," +
                  "[xztqa] [nchar](100) NOT NULL DEFAULT (N'选项数据待编辑')," +
                  "[xztqb] [nchar](100) NOT NULL DEFAULT (N'选项数据待编辑')," +
                  "[xztqc] [nchar](100) NOT NULL DEFAULT (N'选项数据待编辑')," +
                  "[xztqd] [nchar](100) NOT NULL DEFAULT (N'选项数据待编辑')," +
                  "[xztansw] [nchar](4) NOT NULL DEFAULT (N'A')," +
                  "[isrand] [int] NOT NULL DEFAULT ((0))," +
                  "[isdel] [int] NOT NULL DEFAULT ((0))," +
                  "[xztmode] [int] NOT NULL DEFAULT ((1))," +
                  "[xztlayer] [int] NOT NULL DEFAULT ((1))," +
                  "[xztcreat] [int] NOT NULL DEFAULT ((0)))" },
                { "xztimgdb",
                  "CREATE TABLE [dbo].[xztimgdb](" +
                  "[imgid] [int] IDENTITY(1,1) NOT NULL," +
                  "[imgfile] [nchar](30) NOT NULL," +
                  "[imgdate] [smalldatetime] NULL," +
                  "[imguper] [nchar](10) NULL)" },
                { "xztexam",
                  "CREATE TABLE [dbo].[xztexam](" +
                  "[examid] [int] IDENTITY(1,1) NOT NULL," +
                  "[title] [nchar](30) NOT NULL DEFAULT (N'untitle')," +
                  "[examdata] [nchar](808) NULL DEFAULT (N'0')," +
                  "[exassign] [nchar](400) NULL DEFAULT ((0))," +
                  "[exmaxtime] [int] NOT NULL DEFAULT ((0))," +
                  "[exminpro] [int] NOT NULL DEFAULT ((50))," +
                  "[exresub] [int] NOT NULL DEFAULT ((0))," +
                  "[exunit] [int] NOT NULL DEFAULT ((0))," +
                  "[exrange] [int] NOT NULL DEFAULT ((1))," +
                  "[exsort] [int] NOT NULL DEFAULT ((1))," +
                  "[exoption] [int] NOT NULL DEFAULT ((1))," +
                  "[exsource] [int] NOT NULL DEFAULT ((0))," +
                  "[isdel] [int] NOT NULL DEFAULT ((0))," +
                  "[excreator] [int] NOT NULL DEFAULT ((1))," +
                  "[exdate] [smalldatetime] NULL)" },
                { "xztqutestrec",
                  "CREATE TABLE [dbo].[xztqutestrec](" +
                  "[stid] [int] NOT NULL," +
                  "[xztquid] [int] NOT NULL DEFAULT ((0))," +
                  "[oks] [int] NOT NULL DEFAULT ((0))," +
                  "[ers] [int] NOT NULL DEFAULT ((0))," +
                  "[asels] [int] NOT NULL DEFAULT ((0))," +
                  "[bsels] [int] NOT NULL DEFAULT ((0))," +
                  "[csels] [int] NOT NULL DEFAULT ((0))," +
                  "[dsels] [int] NOT NULL DEFAULT ((0))," +
                  "[optstats] [nvarchar](max) NULL)" },
                { "xztstscore",
                  "CREATE TABLE [dbo].[xztstscore](" +
                  "[stid] [int] NOT NULL," +
                  "[examid] [int] NOT NULL," +
                  "[testdate] [smalldatetime] NULL," +
                  "[testcj] [int] NOT NULL DEFAULT ((0))," +
                  "[examdata] [nvarchar](4000) NOT NULL," +
                  "[testbh] [int] NOT NULL DEFAULT ((1)))" },
                { "xztsysset",
                  "CREATE TABLE [dbo].[xztsysset](" +
                  "[syssetid] [int] IDENTITY(1,1) NOT NULL," +
                  "[setname] [nchar](20) NOT NULL," +
                  "[setdata] [nchar](40) NOT NULL DEFAULT (N'-')," +
                  "CONSTRAINT [PK_xztsysset] PRIMARY KEY CLUSTERED ([setname] ASC))" },
                { "xztrandqu",
                  "CREATE TABLE [dbo].[xztrandqu](" +
                  "[bankid] [int] NOT NULL," +
                  "[qid] [bigint] NOT NULL," +
                  "CONSTRAINT [PK_xztrandqu] PRIMARY KEY CLUSTERED ([bankid] ASC, [qid] ASC))" }
            };

            for (int i = 0; i < tables.GetLength(0); i++)
            {
                if (!DbHelperSQL.TabExists(tables[i, 0]))
                {
                    DbHelperSQL.ExecuteSql(tables[i, 1]);
                }
            }

            // 兜底：1935/1936/1937 的版本号小于 1944，在全新装库时会先于本迁移执行且因表不存在而被跳过。
            // 建表完成后重新调用一次（各自带列/表存在性保护，幂等），确保「对这几个表加列」的动作
            // 一定发生在建表之后，避免表已存在但迁移已被记为 applied 时缺列。
            UpdateTable1935(); // xztexam.exsource、xztqutestrec.optstats
            UpdateTable1936(); // xztrandqu
            UpdateTable1937(); // xztstscore.examdata 加宽
        }

        /// <summary>
        /// 补丁 1932 — 新增学生AI对话记录表 AIChatLog（按学生+天一天一条）与管控状态表 AIChatGuard（按学生一条）
        /// </summary>
        public static void UpdateTable1932()
        {
            if (!DbHelperSQL.TabExists("AIChatLog"))
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("CREATE TABLE [dbo].[AIChatLog] (");
                sb.Append("[Id] INT IDENTITY(1,1) PRIMARY KEY,");
                sb.Append("[Sid] INT NOT NULL DEFAULT 0,");
                sb.Append("[Snum] NVARCHAR(50) NOT NULL DEFAULT '',");
                sb.Append("[Sname] NVARCHAR(50) NOT NULL DEFAULT '',");
                sb.Append("[Sgrade] INT NOT NULL DEFAULT 0,");
                sb.Append("[Sclass] INT NOT NULL DEFAULT 0,");
                sb.Append("[Cid] INT NOT NULL DEFAULT 0,");
                sb.Append("[LogDate] DATETIME NOT NULL DEFAULT GETDATE(),");
                sb.Append("[Content] NVARCHAR(MAX) NOT NULL DEFAULT '',");
                sb.Append("[MsgCount] INT NOT NULL DEFAULT 0,");
                sb.Append("[RiskScore] INT NOT NULL DEFAULT 0,");
                sb.Append("[RiskEvents] NVARCHAR(MAX) NOT NULL DEFAULT '',");
                sb.Append("[CreateTime] DATETIME NOT NULL DEFAULT GETDATE(),");
                sb.Append("[UpdateTime] DATETIME NOT NULL DEFAULT GETDATE(),");
                sb.Append("CONSTRAINT [UQ_AIChatLog_SidDate] UNIQUE([Sid],[LogDate])");
                sb.Append(")");
                DbHelperSQL.ExecuteSql(sb.ToString());
            }
            if (!DbHelperSQL.TabExists("AIChatGuard"))
            {
                StringBuilder sb2 = new StringBuilder();
                sb2.Append("CREATE TABLE [dbo].[AIChatGuard] (");
                sb2.Append("[Id] INT IDENTITY(1,1) PRIMARY KEY,");
                sb2.Append("[Sid] INT NOT NULL DEFAULT 0,");
                sb2.Append("[Snum] NVARCHAR(50) NOT NULL DEFAULT '',");
                sb2.Append("[Sname] NVARCHAR(50) NOT NULL DEFAULT '',");
                sb2.Append("[Sgrade] INT NOT NULL DEFAULT 0,");
                sb2.Append("[Sclass] INT NOT NULL DEFAULT 0,");
                sb2.Append("[Status] INT NOT NULL DEFAULT 0,");
                sb2.Append("[WarnedAt] DATETIME NULL,");
                sb2.Append("[BlockedAt] DATETIME NULL,");
                sb2.Append("[AutoRecoverAt] DATETIME NULL,");
                sb2.Append("[ManualBlock] INT NOT NULL DEFAULT 0,");
                sb2.Append("[Reason] NVARCHAR(400) NOT NULL DEFAULT '',");
                sb2.Append("[FloodCount] INT NOT NULL DEFAULT 0,");
                sb2.Append("[FloodWindowStart] DATETIME NULL,");
                sb2.Append("[UpdateTime] DATETIME NOT NULL DEFAULT GETDATE(),");
                sb2.Append("CONSTRAINT [UQ_AIChatGuard_Sid] UNIQUE([Sid])");
                sb2.Append(")");
                DbHelperSQL.ExecuteSql(sb2.ToString());
            }
        }

        /// <summary>
        /// 1.9.4.17：Signin.Qnote 由 nvarchar(50) 扩到 200。
        ///
        ///   为什么必须扩：v62 起课堂评价口径统一为**累加**，评语按 "; +评语" 逐条拼接
        ///   （Dal.Signin.AddAttitudeScoreList / SelectedAddAttitudeScore），
        ///   每条约 9 个字符 ⇒ 50 字符撑到第 5、6 条就满，再写会被截断。
        ///
        ///   幂等：读 sys.columns 判断当前长度（nvarchar 的 max_length 是**字节**数，
        ///   200 字符 = 400 字节），已经够长就直接返回，可安全重复执行。
        ///
        ///   ⚠️ 版本号说明：本机迁移号 1.9.3.2/1.9.3.3 已被占用（AIChatLog / QfData.Dscore），
        ///      故本补丁的 Qnote / SigninScore 顺延为 1.9.4.17 / 1.9.4.18。
        /// </summary>
        public static void UpdateTable1948()
        {
            if (!DbHelperSQL.TabExists("Signin"))
            {
                return;   // 连签到表都没有，无从扩起
            }
            if (!DbHelperSQL.ColumnExists("Signin", "Qnote"))
            {
                return;
            }
            int len = DbHelperSQL.FindNum("select max_length from sys.columns where object_id=OBJECT_ID('Signin') and name='Qnote'");
            if (len >= 400)
            {
                return;   // 已经是 nvarchar(200)+
            }
            DbHelperSQL.ExecuteSql("ALTER TABLE [dbo].[Signin] ALTER COLUMN [Qnote] NVARCHAR(200) NULL");
        }

        /// <summary>
        /// 1.9.4.18：课堂表现分**逐条明细**表。
        ///
        ///   背景：v62 起分值只累加在 Signin.Qattitude，评语拼在 Qnote 里，
        ///   老师看不到「这节课到底加过哪几条」，也没法只删其中一条。
        ///   本表每加/扣一次写一行；删除一行时把分值扣回、评语去掉那一条。
        ///
        ///   幂等：表已存在直接返回，可重复执行。
        /// </summary>
        public static void UpdateTable1949()
        {
            if (DbHelperSQL.TabExists("SigninScore"))
            {
                return;
            }
            DbHelperSQL.ExecuteSql(@"
CREATE TABLE [dbo].[SigninScore](
    [Scid]    INT IDENTITY(1,1) NOT NULL,
    [Qid]     INT           NOT NULL DEFAULT(0),
    [Qsid]    INT           NOT NULL DEFAULT(0),
    [Qnum]    NVARCHAR(50)  NULL,
    [Qname]   NVARCHAR(50)  NULL,
    [Scdate]  DATETIME      NULL,
    [Sscore]  INT           NOT NULL DEFAULT(0),
    [Snote]   NVARCHAR(200) NULL,
    [Ssource] NVARCHAR(20)  NULL,
    CONSTRAINT [PK_SigninScore] PRIMARY KEY CLUSTERED ([Scid] ASC)
)");
            DbHelperSQL.ExecuteSql("CREATE INDEX [IX_SigninScore_Qid] ON [dbo].[SigninScore]([Qid])");
        }

        /// <summary>
        /// 1.9.4.19：数据收集表（qf）计入课堂评价 —— 给 QfTask / QfData 补列，并把 Dscore 由
        /// 「-1 未打分」改造为「NULL 未判分」，以与课堂评价结算口径对齐。
        ///
        ///   QfTask.Qaswork  这张表算不算「本学案的一件作品」（默认 0 = 不算 ⇒ 升级后行为零变化）
        ///   QfTask.Qfull    这张表的标准满分（老师填）
        ///   QfData.Dscore   该生本次得分（NULL = 没上报 / 支架没判分 ⇒ 该件记 0%）
        ///   QfData.Dfull    该生本次满分快照（每人存一份 ⇒ 老师日后改满分不追改历史成绩）
        ///
        ///   幂等：逐列 ColumnExists 判断；Dscore 改可空前先摘掉旧默认约束，可安全重复执行。
        ///   回填只动「Dscore 为空且能从 Ddata 解析出分」的行，且失败不影响主流程。
        /// </summary>
        public static void UpdateTable1950()
        {
            if (DbHelperSQL.TabExists("QfTask"))
            {
                if (!DbHelperSQL.ColumnExists("QfTask", "Qaswork"))
                {
                    DbHelperSQL.ExecuteSql("ALTER TABLE [dbo].[QfTask] ADD [Qaswork] BIT NOT NULL CONSTRAINT [DF_QfTask_Qaswork] DEFAULT(0)");
                }
                if (!DbHelperSQL.ColumnExists("QfTask", "Qfull"))
                {
                    DbHelperSQL.ExecuteSql("ALTER TABLE [dbo].[QfTask] ADD [Qfull] INT NOT NULL CONSTRAINT [DF_QfTask_Qfull] DEFAULT(0)");
                }
            }

            if (DbHelperSQL.TabExists("QfData"))
            {
                if (!DbHelperSQL.ColumnExists("QfData", "Dfull"))
                {
                    DbHelperSQL.ExecuteSql("ALTER TABLE [dbo].[QfData] ADD [Dfull] INT NOT NULL CONSTRAINT [DF_QfData_Dfull] DEFAULT(0)");
                }
                if (DbHelperSQL.ColumnExists("QfData", "Dscore"))
                {
                    // 老库 Dscore 是 int not null default -1：必须摘默认约束并改为可空，
                    // 否则 NULL 写不进去、课堂评价结算会把「未判分」当成 -100% 一律算 0。
                    DbHelperSQL.ExecuteSql(
                        "declare @df sysname;" +
                        "select @df=dc.name from sys.default_constraints dc " +
                        "  join sys.columns c on c.default_object_id=dc.object_id " +
                        " where dc.parent_object_id=object_id('QfData') and c.name='Dscore';" +
                        "if @df is not null exec('alter table QfData drop constraint '+@df);" +
                        "alter table QfData alter column Dscore int null;" +
                        "update QfData set Dscore=null where Dscore=-1;");
                }
            }

            BackfillQfScore();
        }

        /// <summary>
        /// 回填 QfData.Dscore / Dfull：解析 Ddata 里的 score.total（现行教学支架）。
        /// 老支架（扁平键）没有 score 对象 ⇒ 解析失败即跳过，Dscore 保持 NULL。
        /// 只处理 Dscore 为空的行，重复跑不会覆盖已有值。
        /// </summary>
        private static void BackfillQfScore()
        {
            try
            {
                if (!DbHelperSQL.TabExists("QfData") || !DbHelperSQL.ColumnExists("QfData", "Dscore"))
                {
                    return;
                }
                DataTable dt = DbHelperSQL.Query(
                    "select Did, Ddata from QfData where Dscore is null and Ddata is not null and Ddata <> ''").Tables[0];

                foreach (DataRow row in dt.Rows)
                {
                    int got, full;
                    if (!LearnSite.Common.QfScore.TryParse(Convert.ToString(row["Ddata"]), out got, out full))
                        continue;
                    if (got < 0)
                        continue;

                    SqlParameter[] ps = {
                        new SqlParameter("@Dscore", SqlDbType.Int, 4),
                        new SqlParameter("@Dfull", SqlDbType.Int, 4),
                        new SqlParameter("@Did", SqlDbType.Int, 4)};
                    ps[0].Value = got;
                    ps[1].Value = full > 0 ? full : 0;
                    ps[2].Value = Convert.ToInt32(row["Did"]);

                    DbHelperSQL.ExecuteSql("update QfData set Dscore=@Dscore,Dfull=@Dfull where Did=@Did", ps);
                }
            }
            catch
            {
                // 回填失败不影响主流程：列已经加好，新提交照常写分，老师改满分时也会再补一次
            }
        }

        /// <summary>
        /// 1.9.4.20：新增环节评价配置表 GaugeTask，并为 GaugeFeedback 增加评价角色相关字段
        /// （Frole 0=自评/1=组内互评/2=教师评价、Fterm 学期、Flid 环节），同时加宽若干文本列。
        /// 幂等：表用 TabExists、列用 ColumnExists 判断，可安全重复执行。
        /// </summary>
        public static void UpdateTable1951()
        {
            if (!DbHelperSQL.TabExists("GaugeTask"))
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("CREATE TABLE [dbo].[GaugeTask] (");
                sb.Append("[Tid] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,");
                sb.Append("[Thid] INT NULL,");
                sb.Append("[Tterm] INT NULL,");
                sb.Append("[Tcid] INT NULL,");
                sb.Append("[Tlid] INT NULL,");
                sb.Append("[Tmid] INT NULL,");
                sb.Append("[Tltype] INT NULL,");
                sb.Append("[Tself] BIT NULL DEFAULT(0),");
                sb.Append("[TselfGid] INT NULL DEFAULT(0),");
                sb.Append("[TselfItems] NVARCHAR(2000) NULL,");
                sb.Append("[Tpeer] BIT NULL DEFAULT(0),");
                sb.Append("[TpeerGid] INT NULL DEFAULT(0),");
                sb.Append("[TpeerItems] NVARCHAR(2000) NULL,");
                sb.Append("[Tdate] DATETIME NULL");
                sb.Append(")");
                DbHelperSQL.ExecuteSql(sb.ToString());
                sb.Length = 0;
                sb.Append("CREATE NONCLUSTERED INDEX [IX_GaugeTask_Tlid] ON [dbo].[GaugeTask]([Tlid] ASC)");
                DbHelperSQL.ExecuteSql(sb.ToString());
            }

            // 自评与互评共用 GaugeFeedback，用 Frole 区分评价角色
            if (!DbHelperSQL.ColumnExists("GaugeFeedback", "Frole"))
            {
                // 老数据都是作品互评，默认置 1，保持既有互评统计口径不变
                DbHelperSQL.AddColumn("GaugeFeedback", "Frole", "int", 1);
            }
            if (!DbHelperSQL.ColumnExists("GaugeFeedback", "Fterm"))
            {
                DbHelperSQL.AddColumn("GaugeFeedback", "Fterm", "int", 0);
            }
            if (!DbHelperSQL.ColumnExists("GaugeFeedback", "Flid"))
            {
                DbHelperSQL.AddColumn("GaugeFeedback", "Flid", "int", 0);
            }

            // AddColumn 生成的是「add 列 int default 1」。SQL Server 对「可空列 + 未带 WITH VALUES」
            // 不会把默认值回填到既有行（既有行仍是 NULL），所以这里显式补一次，幂等可重复执行。
            DbHelperSQL.ExecuteSql("update GaugeFeedback set Frole=1 where Frole is null");

            // 评价项描述原来是 nvarchar(50)，写不下长句；自评要一次记录整份量规的选中项，50 字符不够。
            DbHelperSQL.WidenColumn("GaugeItem", "Mitem", "nvarchar(200)");
            DbHelperSQL.WidenColumn("Gauge", "Gtitle", "nvarchar(200)");
            DbHelperSQL.WidenColumn("GaugeFeedback", "Fselect", "nvarchar(500)");
        }

        /// <summary>
        /// 1.9.4.21：回填 GaugeFeedback.Frole（历史作品互评记录统一置 1），幂等可重复执行。
        /// </summary>
        public static void UpdateTable1952()
        {
            if (!DbHelperSQL.TabExists("GaugeFeedback") || !DbHelperSQL.ColumnExists("GaugeFeedback", "Frole"))
            {
                return;
            }
            DbHelperSQL.ExecuteSql("update GaugeFeedback set Frole=1 where Frole is null");
        }

        /// <summary>
        /// 1.9.4.22：课堂评价配置从 website.xml 改为数据库存储。
        ///   GaugeConfig      —— 23 个 Gauge* 键值（权重/折算/附加分/等第/素养维度）
        ///   GaugeScoreOption —— 快捷评语（原 ScoreOptions 整段 JSON 拆成行）
        /// 迁移只建表，不写数据：首次读取时由 GaugeConfig / GaugeScoreOption 自动从
        /// website.xml 导入现有值，避免用户已经调好的参数被默认值覆盖。
        /// 幂等：IF NOT EXISTS 判断，可重复执行。
        /// </summary>
        public static void UpdateTable1953()
        {
            if (!DbHelperSQL.TabExists("GaugeConfig"))
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("CREATE TABLE [dbo].[GaugeConfig] (");
                sb.Append("[Gkey] NVARCHAR(64) NOT NULL PRIMARY KEY,");
                sb.Append("[Gvalue] NVARCHAR(MAX) NOT NULL,");
                sb.Append("[Ggroup] NVARCHAR(32) NULL,");
                sb.Append("[Gdesc] NVARCHAR(200) NULL,");
                sb.Append("[Gsort] INT NOT NULL DEFAULT(0),");
                sb.Append("[Gupdate] DATETIME NOT NULL DEFAULT(GETDATE())");
                sb.Append(")");
                DbHelperSQL.ExecuteSql(sb.ToString());
            }

            if (!DbHelperSQL.TabExists("GaugeScoreOption"))
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("CREATE TABLE [dbo].[GaugeScoreOption] (");
                sb.Append("[Oid] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,");
                sb.Append("[Okind] NVARCHAR(8) NOT NULL,");
                sb.Append("[Oname] NVARCHAR(50) NOT NULL,");
                sb.Append("[Oscore] INT NOT NULL,");
                sb.Append("[Oicon] NVARCHAR(16) NULL,");
                sb.Append("[Osort] INT NOT NULL DEFAULT(0),");
                sb.Append("[Oenabled] BIT NOT NULL DEFAULT(1)");
                sb.Append(")");
                DbHelperSQL.ExecuteSql(sb.ToString());
                sb.Length = 0;
                sb.Append("CREATE NONCLUSTERED INDEX [IX_GaugeScoreOption_Kind] ON [dbo].[GaugeScoreOption]([Okind] ASC, [Osort] ASC)");
                DbHelperSQL.ExecuteSql(sb.ToString());
            }
        }

        /// <summary>
        /// 1.9.4.23：自定义座位排版。
        ///   SeatLayout     —— 每个班级一套布局（行数/列数）
        ///   SeatLayoutItem —— 学生在布局中的固定位置（Px=列、Py=行）
        /// 幂等：IF NOT EXISTS 判断，可重复执行。
        /// </summary>
        public static void UpdateTable1954()
        {
            if (!DbHelperSQL.TabExists("SeatLayout"))
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("CREATE TABLE [dbo].[SeatLayout] (");
                sb.Append("[Slid] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,");
                sb.Append("[Sgrade] INT NOT NULL,");
                sb.Append("[Sclass] INT NOT NULL,");
                sb.Append("[Slrows] INT NOT NULL DEFAULT(6),");
                sb.Append("[Slcols] INT NOT NULL DEFAULT(6),");
                sb.Append("[Slupdate] DATETIME NOT NULL DEFAULT(GETDATE())");
                sb.Append(")");
                DbHelperSQL.ExecuteSql(sb.ToString());
                sb.Length = 0;
                sb.Append("CREATE UNIQUE INDEX [UX_SeatLayout_Class] ON [dbo].[SeatLayout]([Sgrade] ASC, [Sclass] ASC)");
                DbHelperSQL.ExecuteSql(sb.ToString());
            }

            if (!DbHelperSQL.TabExists("SeatLayoutItem"))
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("CREATE TABLE [dbo].[SeatLayoutItem] (");
                sb.Append("[Siid] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,");
                sb.Append("[Sgrade] INT NOT NULL,");
                sb.Append("[Sclass] INT NOT NULL,");
                sb.Append("[Sid] INT NULL,");
                sb.Append("[Snum] NVARCHAR(50) NOT NULL,");
                sb.Append("[Sname] NVARCHAR(50) NULL,");
                sb.Append("[Px] INT NOT NULL,");
                sb.Append("[Py] INT NOT NULL");
                sb.Append(")");
                DbHelperSQL.ExecuteSql(sb.ToString());
                sb.Length = 0;
                sb.Append("CREATE UNIQUE INDEX [UX_SeatLayoutItem_Cell] ON [dbo].[SeatLayoutItem]([Sgrade] ASC, [Sclass] ASC, [Px] ASC, [Py] ASC)");
                DbHelperSQL.ExecuteSql(sb.ToString());
                sb.Length = 0;
                sb.Append("CREATE INDEX [IX_SeatLayoutItem_Class] ON [dbo].[SeatLayoutItem]([Sgrade] ASC, [Sclass] ASC)");
                DbHelperSQL.ExecuteSql(sb.ToString());
            }
        }

        /// <summary>
        /// 1.9.4.24：列间距配置（按班级 + 视图）。
        ///   SeatColGap —— Sview: 3=机房视图、4=环境视图；
        ///   Sgaps 存 N-1 个 0-60 的像素值（第 1 与第 2 列之间、第 2 与第 3 列之间…），逗号分隔。
        /// 幂等：IF NOT EXISTS 判断，可重复执行。
        /// </summary>
        public static void UpdateTable1955()
        {
            if (!DbHelperSQL.TabExists("SeatColGap"))
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("CREATE TABLE [dbo].[SeatColGap] (");
                sb.Append("[Gid] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,");
                sb.Append("[Sgrade] INT NOT NULL,");
                sb.Append("[Sclass] INT NOT NULL,");
                sb.Append("[Sview] INT NOT NULL,");
                sb.Append("[Sgaps] NVARCHAR(200) NOT NULL DEFAULT(''),");
                sb.Append("[Supdate] DATETIME NOT NULL DEFAULT(GETDATE())");
                sb.Append(")");
                DbHelperSQL.ExecuteSql(sb.ToString());
                sb.Length = 0;
                sb.Append("CREATE UNIQUE INDEX [UX_SeatColGap_View] ON [dbo].[SeatColGap]([Sgrade] ASC, [Sclass] ASC, [Sview] ASC)");
                DbHelperSQL.ExecuteSql(sb.ToString());
            }
        }

        /// <summary>
        /// 1.9.4.25：教师表增加签到视图偏好字段 Teacher.Hsignsort。
        /// 记录教师上次选择的视图（4=环境视图、3=机房视图、0/1/2=其他排序），
        /// 退出登录后再次登录仍回显同一个视图。NULL 表示未设置，按 3（机房视图）处理。
        /// 幂等：IF NOT EXISTS 判断，可重复执行。
        /// </summary>
        public static void UpdateTable1956()
        {
            if (!DbHelperSQL.TabExists("Teacher")) { return; }
            DbHelperSQL.ExecuteSql(
                "IF NOT EXISTS (SELECT 1 FROM sys.columns c JOIN sys.tables t ON c.object_id=t.object_id " +
                "WHERE t.name='Teacher' AND c.name='Hsignsort') " +
                "ALTER TABLE Teacher ADD [Hsignsort] int NULL");
        }

        /// <summary>
        /// 1.9.4.26：流程图学案扩展字段。
        ///   Mcode    —— 教师填写的代码实例（NTEXT，可空）
        ///   Mflowgen —— 学案级「代码 ⇄ 流程图」开关（INT，NULL = 跟随全局）
        /// 只加这两列，不登记进 Model/Dal，避免迁移未跑时整条 Mission 读取失败。
        /// </summary>
        public static void UpdateTable19426()
        {
            if (!DbHelperSQL.TabExists("Mission")) { return; }
            if (!DbHelperSQL.ColumnExists("Mission", "Mcode"))
            {
                DbHelperSQL.ExecuteSql("ALTER TABLE [dbo].[Mission] ADD [Mcode] NTEXT NULL");
            }
            if (!DbHelperSQL.ColumnExists("Mission", "Mflowgen"))
            {
                DbHelperSQL.ExecuteSql("ALTER TABLE [dbo].[Mission] ADD [Mflowgen] INT NULL");
            }
        }

        /// <summary>
        /// 1.9.4.27 —— Mission.Mstyle：新流程图（Ltype=42）的学案级画板样式
        ///   0 / NULL = 标准画板（flowchart/index.html）
        ///   1        = 卡通式画板（flowchart/cartoon.html）
        /// 同样只加列，不登记进 Model/Dal。
        /// </summary>
        public static void UpdateTable19427()
        {
            if (!DbHelperSQL.TabExists("Mission")) { return; }
            if (!DbHelperSQL.ColumnExists("Mission", "Mstyle"))
            {
                DbHelperSQL.ExecuteSql("ALTER TABLE [dbo].[Mission] ADD [Mstyle] INT NULL");
            }
        }

        /// <summary>
        /// 1.9.4.28 —— 硬件模拟学案（Ltype=43）的课堂开关：
        ///   Mshare = 1 允许学生互看本环节作品
        ///   Mshow  = 1 允许教师把作品投到大屏
        /// 同样只加列，不登记进 Model/Dal，迁移未跑时 MmakeTask 返回 0、页面照常能用。
        /// </summary>
        public static void UpdateTable19428()
        {
            if (!DbHelperSQL.TabExists("Mission")) { return; }
            if (!DbHelperSQL.ColumnExists("Mission", "Mshare"))
            {
                DbHelperSQL.ExecuteSql("ALTER TABLE [dbo].[Mission] ADD [Mshare] INT NULL");
            }
            if (!DbHelperSQL.ColumnExists("Mission", "Mshow"))
            {
                DbHelperSQL.ExecuteSql("ALTER TABLE [dbo].[Mission] ADD [Mshow] INT NULL");
            }
        }

        /// <summary>
        /// 1.9.4.29 —— Teacher.Txfyun：硬件模拟「讯飞 AI 技能」凭据（按教师账号存）
        ///
        /// 老师在一个地方填好自己的讯飞 APPID 与三套 APIKey/APISecret，
        /// 学生进入该老师学案的硬件模拟时，由服务端把凭据注入页面，
        /// 学生不用（也不该）自己填 Key。
        ///
        /// 存 JSON 文本：
        ///   {"appId":"…","speech":{"apiKey":"…","apiSecret":"…"},
        ///    "text":{…},"image":{…}}
        /// 只加列，不登记进 Model/Dal；迁移未跑时 XfyunTask 安全降级。
        /// </summary>
        public static void UpdateTable19429()
        {
            if (!DbHelperSQL.TabExists("Teacher")) { return; }
            if (!DbHelperSQL.ColumnExists("Teacher", "Txfyun"))
            {
                DbHelperSQL.ExecuteSql("ALTER TABLE [dbo].[Teacher] ADD [Txfyun] NVARCHAR(MAX) NULL");
            }
        }

        /// <summary>
        /// 1.9.4.38：学生提问表 StuAsk —— 学案「我有问题」与教师端「学生提问」回复。
        ///   Sqcid   学案编号（Courses.Cid）
        ///   Sqsid   学生编号（Students.Sid）
        ///   Sqcontent 学生问题（最多 1000 字，页面限制 500 字）
        ///   Sqreply 老师回复（NULL/空 = 未回复）
        /// 幂等：表不存在时才建，重复执行无副作用。
        /// </summary>
        public static void UpdateTable1957()
        {
            if (!DbHelperSQL.TabExists("StuAsk"))
            {
                DbHelperSQL.ExecuteSql(@"
CREATE TABLE [dbo].[StuAsk](
    [Sqid]        INT IDENTITY(1,1) NOT NULL,
    [Sqcid]       INT           NOT NULL DEFAULT(0),
    [Sqsid]       INT           NOT NULL DEFAULT(0),
    [Sqsnum]      NVARCHAR(50)  NULL,
    [Sqsname]     NVARCHAR(50)  NULL,
    [Sqgrade]     INT           NOT NULL DEFAULT(0),
    [Sqclass]     INT           NOT NULL DEFAULT(0),
    [Sqcontent]   NVARCHAR(1000) NOT NULL DEFAULT(''),
    [Sqtime]      DATETIME      NOT NULL DEFAULT(GETDATE()),
    [Sqreply]     NVARCHAR(1000) NULL,
    [Sqreplytime] DATETIME      NULL,
    [Sqhid]       INT           NOT NULL DEFAULT(0),
    [Sqhname]     NVARCHAR(50)  NULL,
    CONSTRAINT [PK_StuAsk] PRIMARY KEY CLUSTERED ([Sqid] ASC)
)");
                DbHelperSQL.ExecuteSql("CREATE INDEX [IX_StuAsk_Cid_Class] ON [dbo].[StuAsk]([Sqcid],[Sqgrade],[Sqclass])");
                DbHelperSQL.ExecuteSql("CREATE INDEX [IX_StuAsk_Cid_Sid] ON [dbo].[StuAsk]([Sqcid],[Sqsid])");
            }
        }

        /// <summary>
        /// 1.9.4.39：学生表现申请表 AttitudeApply —— 学生在“申请表现”浮窗提交，教师签到评价页确认加分。
        ///   Aaqid   提交时对应的签到记录 Signin.Qid
        ///   Aacid   提交时对应的学案编号 Signin.Qcid
        ///   Aatitle 表现名称（来自评价快捷项）
        ///   Aascore 申请加的分值
        ///   Aastatus 0=待确认 1=已加分 2=已忽略
        /// 幂等：表不存在时才建，重复执行无副作用。
        /// </summary>
        public static void UpdateTable1958()
        {
            if (!DbHelperSQL.TabExists("AttitudeApply"))
            {
                DbHelperSQL.ExecuteSql(@"
CREATE TABLE [dbo].[AttitudeApply](
    [Aaid]         INT IDENTITY(1,1) NOT NULL,
    [Aaqid]        INT           NOT NULL DEFAULT(0),
    [Aacid]        INT           NOT NULL DEFAULT(0),
    [Aasid]        INT           NOT NULL DEFAULT(0),
    [Aasnum]       NVARCHAR(50)  NULL,
    [Aasname]      NVARCHAR(50)  NULL,
    [Aagrade]      INT           NOT NULL DEFAULT(0),
    [Aaclass]      INT           NOT NULL DEFAULT(0),
    [Aatitle]      NVARCHAR(100) NOT NULL DEFAULT(''),
    [Aascore]      INT           NOT NULL DEFAULT(0),
    [Aatime]       DATETIME      NOT NULL DEFAULT(GETDATE()),
    [Aastatus]     INT           NOT NULL DEFAULT(0),
    [Aahid]        INT           NOT NULL DEFAULT(0),
    [Aahname]      NVARCHAR(50)  NULL,
    [Aahandletime] DATETIME      NULL,
    CONSTRAINT [PK_AttitudeApply] PRIMARY KEY CLUSTERED ([Aaid] ASC)
)");
                DbHelperSQL.ExecuteSql("CREATE INDEX [IX_AttitudeApply_Class] ON [dbo].[AttitudeApply]([Aagrade],[Aaclass],[Aastatus],[Aatime])");
                DbHelperSQL.ExecuteSql("CREATE INDEX [IX_AttitudeApply_Snum] ON [dbo].[AttitudeApply]([Aasnum],[Aatime])");
            }
        }

        /// <summary>
        /// 1.9.4.47（补丁 1959）：试卷增加「学生结果展示方式」xztexam.exshowmode。
        ///   0=记准确率（显示百分比，默认，保持历史行为）；1=计分（百分制显示得分）。
        /// 现有判分不变：每题等权、满分 100，两种方式数值相同，仅学生端展示单位不同。
        /// xztexam 为 examext 附加表，未安装 examext 时不处理。
        /// </summary>
        public static void UpdateTable1959()
        {
            if (!DbHelperSQL.TabExists("xztexam")) { return; }
            if (!DbHelperSQL.ColumnExists("xztexam", "exshowmode"))
            {
                DbHelperSQL.ExecuteSql("alter table xztexam add exshowmode int not null default 0");
            }
        }

        /// <summary>
        /// 1.9.4.48（补丁 1960）：试卷逐题分值。
        ///   xztexam.exquscore      逐题分值 JSON（{"题号":分值}），为空表示全部按 100/题数 均分；
        ///   xztstscore.testscore   学生本次实得分（按分值加权）；
        ///   xztstscore.testfull    本次试卷满分（各题分值合计）。
        /// 判分公式：得分=Σ(每题分值×该题得分比例)，正确率=得分/满分×100。
        /// xzt* 为 examext 独立附加表，未安装 examext 时不处理。
        /// </summary>
        public static void UpdateTable1960()
        {
            if (DbHelperSQL.TabExists("xztexam") && !DbHelperSQL.ColumnExists("xztexam", "exquscore"))
            {
                DbHelperSQL.ExecuteSql("alter table xztexam add exquscore nvarchar(max) null");
            }
            if (DbHelperSQL.TabExists("xztstscore") && !DbHelperSQL.ColumnExists("xztstscore", "testscore"))
            {
                DbHelperSQL.ExecuteSql("alter table xztstscore add testscore decimal(18,2) null");
            }
            if (DbHelperSQL.TabExists("xztstscore") && !DbHelperSQL.ColumnExists("xztstscore", "testfull"))
            {
                DbHelperSQL.ExecuteSql("alter table xztstscore add testfull decimal(18,2) null");
            }
        }
        /// <summary>
        /// 1.9.4.49（补丁 1961）：试卷学生端答案开关。
        ///   xztexam.exshowanswer  1=交卷后显示答案与对错（默认 1，保持历史行为），0=只显示成绩；
        ///   xztexam.exreview      1=允许学生在「在线测试」列表里回看已提交的答卷，默认 0。
        /// </summary>
        public static void UpdateTable1961()
        {
            if (DbHelperSQL.TabExists("xztexam") && !DbHelperSQL.ColumnExists("xztexam", "exshowanswer"))
            {
                DbHelperSQL.ExecuteSql("alter table xztexam add exshowanswer bit not null constraint DF_xztexam_exshowanswer default(1)");
            }
            if (DbHelperSQL.TabExists("xztexam") && !DbHelperSQL.ColumnExists("xztexam", "exreview"))
            {
                DbHelperSQL.ExecuteSql("alter table xztexam add exreview bit not null constraint DF_xztexam_exreview default(0)");
            }
        }
    }
}
