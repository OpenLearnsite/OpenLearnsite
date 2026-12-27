using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace LearnSite.DBUtility
{
    /// <summary>
    /// A migration entry describing one schema change.
    /// </summary>
    public class MigrationEntry
    {
        public string Version { get; set; }
        public string Description { get; set; }
        public Action Apply { get; set; }
    }

    /// <summary>
    /// Result of a single migration execution.
    /// </summary>
    public class MigrationResult
    {
        public string Version { get; set; }
        public string Description { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; }
    }

    /// <summary>
    /// Database-backed migration engine.
    /// Tracks applied migrations in the _DbMigrations table and executes pending ones in order.
    /// </summary>
    public class DbMigration
    {
        private const string TableName = "_DbMigrations";

        // ---------------------------------------------------------------
        // Ordered list of all migrations (historical + new).
        // Each entry maps to an existing UpdateGrade static method.
        // ---------------------------------------------------------------
        public static readonly List<MigrationEntry> AllMigrations = new List<MigrationEntry>
        {
            new MigrationEntry { Version = "1.0.0",  Description = "基础字段更新 (updateDatabase / CreateNewTable)",       Apply = () => { UpdateGrade.updateDatabase(); UpdateGrade.CreateNewTable(); } },
            new MigrationEntry { Version = "1.0.5",  Description = "补丁 105 - 字段补充",                                  Apply = UpdateGrade.UpdateTable105  },
            new MigrationEntry { Version = "1.0.6",  Description = "补丁 106",                                             Apply = UpdateGrade.UpdateTable106  },
            new MigrationEntry { Version = "1.0.7",  Description = "补丁 107",                                             Apply = UpdateGrade.UpdateTable107  },
            new MigrationEntry { Version = "1.0.8",  Description = "Html 扩展名更新",                                     Apply = UpdateGrade.UpdateHtmlToHtm },
            new MigrationEntry { Version = "1.0.80", Description = "补丁 108",                                             Apply = UpdateGrade.UpdateTable108  },
            new MigrationEntry { Version = "1.0.81", Description = "补丁 1081 - Works.Wgrade/Wterm",                       Apply = UpdateGrade.UpdateTable1081 },
            new MigrationEntry { Version = "1.0.82", Description = "补丁 1082",                                             Apply = UpdateGrade.UpdateTable1082 },
            new MigrationEntry { Version = "1.0.92", Description = "补丁 1092",                                             Apply = UpdateGrade.UpdateTable1092 },
            new MigrationEntry { Version = "1.0.93", Description = "补丁 1093",                                             Apply = UpdateGrade.UpdateTable1093 },
            new MigrationEntry { Version = "1.0.94", Description = "补丁 1094",                                             Apply = UpdateGrade.UpdateTable1094 },
            new MigrationEntry { Version = "1.0.95", Description = "补丁 1095",                                             Apply = UpdateGrade.UpdateTable1095 },
            new MigrationEntry { Version = "1.0.96", Description = "补丁 1096",                                             Apply = UpdateGrade.UpdateTable1096 },
            new MigrationEntry { Version = "1.0.98", Description = "补丁 1098",                                             Apply = UpdateGrade.UpdateTable1098 },
            new MigrationEntry { Version = "1.1.0",  Description = "补丁 1100",                                             Apply = UpdateGrade.UpdateTable1100 },
            new MigrationEntry { Version = "1.1.1",  Description = "补丁 1101",                                             Apply = UpdateGrade.UpdateTable1101 },
            new MigrationEntry { Version = "1.1.2",  Description = "补丁 1102",                                             Apply = UpdateGrade.UpdateTable1102 },
            new MigrationEntry { Version = "1.1.3",  Description = "新增已删除学生表 DelStudents",                         Apply = UpdateGrade.UpdateTable1103 },
            new MigrationEntry { Version = "1.1.5",  Description = "补丁 1105",                                             Apply = UpdateGrade.UpdateTable1105 },
            new MigrationEntry { Version = "1.1.6",  Description = "补丁 1106",                                             Apply = UpdateGrade.UpdateTable1106 },
            new MigrationEntry { Version = "1.1.7",  Description = "补丁 1107",                                             Apply = UpdateGrade.UpdateTable1107 },
            new MigrationEntry { Version = "1.1.8",  Description = "补丁 1108",                                             Apply = UpdateGrade.UpdateTable1108 },
            new MigrationEntry { Version = "1.1.9",  Description = "补丁 1109",                                             Apply = UpdateGrade.UpdateTable1109 },
            new MigrationEntry { Version = "1.1.10", Description = "补丁 1110",                                             Apply = UpdateGrade.UpdateTable1110 },
            new MigrationEntry { Version = "1.2.0",  Description = "补丁 1200",                                             Apply = UpdateGrade.UpdateTable1200 },
            new MigrationEntry { Version = "1.2.1",  Description = "补丁 1201",                                             Apply = UpdateGrade.UpdateTable1201 },
            new MigrationEntry { Version = "1.2.2",  Description = "补丁 1202",                                             Apply = UpdateGrade.UpdateTable1202 },
            new MigrationEntry { Version = "1.2.3",  Description = "补丁 1203",                                             Apply = UpdateGrade.UpdateTable1203 },
            new MigrationEntry { Version = "1.2.5",  Description = "补丁 1205",                                             Apply = UpdateGrade.UpdateTable1205 },
            new MigrationEntry { Version = "1.2.6",  Description = "补丁 1206",                                             Apply = UpdateGrade.UpdateTable1206 },
            new MigrationEntry { Version = "1.2.7",  Description = "补丁 1207",                                             Apply = UpdateGrade.UpdateTable1207 },
            new MigrationEntry { Version = "1.2.8",  Description = "补丁 1208",                                             Apply = UpdateGrade.UpdateTable1208 },
            new MigrationEntry { Version = "1.2.9",  Description = "补丁 1209",                                             Apply = UpdateGrade.UpdateTable1209 },
            new MigrationEntry { Version = "1.2.10", Description = "补丁 1210",                                             Apply = UpdateGrade.UpdateTable1210 },
            new MigrationEntry { Version = "1.2.11", Description = "补丁 1211",                                             Apply = UpdateGrade.UpdateTable1211 },
            new MigrationEntry { Version = "1.2.12", Description = "补丁 1212",                                             Apply = UpdateGrade.UpdateTable1212 },
            new MigrationEntry { Version = "1.2.13", Description = "补丁 1213",                                             Apply = UpdateGrade.UpdateTable1213 },
            new MigrationEntry { Version = "1.2.14", Description = "补丁 1214",                                             Apply = UpdateGrade.UpdateTable1214 },
            new MigrationEntry { Version = "1.2.15", Description = "补丁 1215",                                             Apply = UpdateGrade.UpdateTable1215 },
            new MigrationEntry { Version = "1.2.16", Description = "补丁 1216",                                             Apply = UpdateGrade.UpdateTable1216 },
            new MigrationEntry { Version = "1.2.17", Description = "补丁 1217",                                             Apply = UpdateGrade.UpdateTable1217 },
            new MigrationEntry { Version = "1.2.18", Description = "补丁 1218",                                             Apply = UpdateGrade.UpdateTable1218 },
            new MigrationEntry { Version = "1.2.20", Description = "补丁 1220",                                             Apply = UpdateGrade.UpdateTable1220 },
            new MigrationEntry { Version = "1.2.22", Description = "补丁 1222",                                             Apply = UpdateGrade.UpdateTable1222 },
            new MigrationEntry { Version = "1.2.26", Description = "补丁 1226",                                             Apply = UpdateGrade.UpdateTable1226 },
            new MigrationEntry { Version = "1.2.28", Description = "补丁 1228",                                             Apply = UpdateGrade.UpdateTable1228 },
            new MigrationEntry { Version = "1.2.29", Description = "补丁 1229",                                             Apply = UpdateGrade.UpdateTable1229 },
            new MigrationEntry { Version = "1.2.30", Description = "补丁 1230",                                             Apply = UpdateGrade.UpdateTable1230 },
            new MigrationEntry { Version = "1.2.32", Description = "补丁 1232",                                             Apply = UpdateGrade.UpdateTable1232 },
            new MigrationEntry { Version = "1.2.51", Description = "补丁 1251",                                             Apply = UpdateGrade.UpdateTable1251 },
            new MigrationEntry { Version = "1.2.52", Description = "补丁 1252",                                             Apply = UpdateGrade.UpdateTable1252 },
            new MigrationEntry { Version = "1.2.53", Description = "补丁 1253",                                             Apply = UpdateGrade.UpdateTable1253 },
            new MigrationEntry { Version = "1.2.60", Description = "补丁 1260",                                             Apply = UpdateGrade.UpdateTable1260 },
            new MigrationEntry { Version = "1.2.80", Description = "补丁 1280",                                             Apply = UpdateGrade.UpdateTable1280 },
            new MigrationEntry { Version = "1.3.0",  Description = "补丁 1300",                                             Apply = UpdateGrade.UpdateTable1300 },
            new MigrationEntry { Version = "1.3.20", Description = "补丁 1320",                                             Apply = UpdateGrade.UpdateTable1320 },
            new MigrationEntry { Version = "1.3.30", Description = "补丁 1330",                                             Apply = UpdateGrade.UpdateTable1330 },
            new MigrationEntry { Version = "1.3.32", Description = "补丁 1332",                                             Apply = UpdateGrade.UpdateTable1332 },
            new MigrationEntry { Version = "1.3.33", Description = "补丁 1333",                                             Apply = UpdateGrade.UpdateTable1333 },
            new MigrationEntry { Version = "1.3.35", Description = "补丁 1335",                                             Apply = UpdateGrade.UpdateTable1335 },
            new MigrationEntry { Version = "1.3.36", Description = "补丁 1336",                                             Apply = UpdateGrade.UpdateTable1336 },
            new MigrationEntry { Version = "1.3.37", Description = "补丁 1337",                                             Apply = UpdateGrade.UpdateTable1337 },
            new MigrationEntry { Version = "1.3.38", Description = "补丁 1338",                                             Apply = UpdateGrade.UpdateTable1338 },
            new MigrationEntry { Version = "1.3.39", Description = "补丁 1339",                                             Apply = UpdateGrade.UpdateTable1339 },
            new MigrationEntry { Version = "1.3.50", Description = "补丁 1350",                                             Apply = UpdateGrade.UpdateTable1350 },
            new MigrationEntry { Version = "1.3.52", Description = "补丁 1352",                                             Apply = UpdateGrade.UpdateTable1352 },
            new MigrationEntry { Version = "1.3.60", Description = "补丁 1360",                                             Apply = UpdateGrade.UpdateTable1360 },
            new MigrationEntry { Version = "1.3.65", Description = "补丁 1365",                                             Apply = UpdateGrade.UpdateTable1365 },
            new MigrationEntry { Version = "1.5.0",  Description = "English 打字词库 / 扩展字段",                          Apply = () => { UpdateGrade.UpdateTableEnglish(); UpdateGrade.UpdateTable1500(); } },
            new MigrationEntry { Version = "1.6.0",  Description = "补丁 1600",                                             Apply = UpdateGrade.UpdateTable1600 },
            new MigrationEntry { Version = "1.7.0",  Description = "新增 AIProvider 表及默认数据",                         Apply = UpdateGrade.UpdateTable1700 },
            new MigrationEntry { Version = "1.8.0",  Description = "新增 AISkill 表",                                      Apply = UpdateGrade.UpdateTable1800 },
            new MigrationEntry { Version = "1.8.0.1", Description = "新增班级信息表 ClassInfo",                         Apply = UpdateGrade.UpdateTable1801 },
            new MigrationEntry { Version = "1.8.0.2", Description = "新增课程表 CourseSchedule",                     Apply = UpdateGrade.UpdateTable1802 },
            new MigrationEntry { Version = "1.8.0.3", Description = "新增课程表 kechengbiao",                         Apply = UpdateGrade.UpdateTable1803 },
            new MigrationEntry { Version = "1.8.0.4", Description = "新增在线考试 Exam 主表",                               Apply = UpdateGrade.UpdateTable1804 },
            new MigrationEntry { Version = "1.8.0.5", Description = "新增在线考试题库表 ExamQuestionBank",                 Apply = UpdateGrade.UpdateTable1805 },
            new MigrationEntry { Version = "1.8.0.6", Description = "新增在线考试题目表 ExamQuestion",                     Apply = UpdateGrade.UpdateTable1806 },
            new MigrationEntry { Version = "1.8.0.7", Description = "新增在线考试试卷表 ExamPaper",                        Apply = UpdateGrade.UpdateTable1807 },
            new MigrationEntry { Version = "1.8.0.8", Description = "新增在线考试试卷题目关联表 ExamPaperQuestion",         Apply = UpdateGrade.UpdateTable1808 },
            new MigrationEntry { Version = "1.8.0.9", Description = "新增在线考试答卷表 ExamAnswer",                        Apply = UpdateGrade.UpdateTable1809 },
            new MigrationEntry { Version = "1.8.1.0", Description = "新增在线考试作答日志表 ExamAnswerLog",                 Apply = UpdateGrade.UpdateTable1810 },
            new MigrationEntry { Version = "1.8.1.1", Description = "新增在线考试成绩表 ExamResult",                        Apply = UpdateGrade.UpdateTable1811 },
            new MigrationEntry { Version = "1.8.1.2", Description = "新增考试题型字典表 ExamDictQuestionType",             Apply = UpdateGrade.UpdateTable1812 },
            new MigrationEntry { Version = "1.8.1.3", Description = "新增考试问卷表 ExamSurvey",                            Apply = UpdateGrade.UpdateTable1813 },
            new MigrationEntry { Version = "1.8.1.4", Description = "新增考试问卷答卷表 ExamSurveyAnswer",                  Apply = UpdateGrade.UpdateTable1814 },
            new MigrationEntry { Version = "1.8.1.5", Description = "新增荣誉榜设置表 HonorBoardSettings",              Apply = UpdateGrade.UpdateTable1815 },
            new MigrationEntry { Version = "1.8.1.6", Description = "新增荣誉配置表 HonorConfig",                  Apply = UpdateGrade.UpdateTable1816 },
            new MigrationEntry { Version = "1.8.1.7", Description = "新增学生荣誉表 StudentHonors",                Apply = UpdateGrade.UpdateTable1817 },
            new MigrationEntry { Version = "1.8.1.8", Description = "新增表现分数表 performance_score",         Apply = UpdateGrade.UpdateTable1818 },
            new MigrationEntry { Version = "1.8.1.9", Description = "新增授课记录表 Skdj",                              Apply = UpdateGrade.UpdateTable1819 },
            new MigrationEntry { Version = "1.8.2.0", Description = "新增学生成绩表 student_scores",              Apply = UpdateGrade.UpdateTable1820 },
            new MigrationEntry { Version = "1.8.2.1", Description = "新增讲师表 Teachers",                           Apply = UpdateGrade.UpdateTable1821 },
            new MigrationEntry { Version = "1.8.2.2", Description = "新增临时座位表 TempSeat",                           Apply = UpdateGrade.UpdateTable1822 },
            new MigrationEntry { Version = "1.8.2.3", Description = "新增主题设置表 ThemeSettings",                 Apply = UpdateGrade.UpdateTable1823 },
            new MigrationEntry { Version = "1.8.2.4", Description = "新增时间段表 TimeSlots",                         Apply = UpdateGrade.UpdateTable1824 },
            new MigrationEntry { Version = "1.9.0",  Description = "新增 AICustomSkill 表",                                 Apply = UpdateGrade.UpdateTable1900 },
            new MigrationEntry { Version = "1.9.1.0", Description = "新增 MenuWorks 时长字段与索引",              Apply = UpdateGrade.UpdateTable1910 },
            new MigrationEntry { Version = "1.9.1.1",  Description = "新增学生测验 AI 评估表",                             Apply = UpdateGrade.UpdateTable1911 },
            new MigrationEntry { Version = "1.9.1.2",  Description = "为旧版 Survey 测验新增 AI 评价开关字段",              Apply = UpdateGrade.UpdateTable1912 },
            new MigrationEntry { Version = "1.9.1.3",  Description = "新增课程活动计划单草案续写表",                      Apply = UpdateGrade.UpdateTable1913 },
new MigrationEntry { Version = "1.9.1.4", Description = "补齐 Students 座位与主题相关字段",                  Apply = UpdateGrade.UpdateTable1830 },
            new MigrationEntry { Version = "1.9.1.5", Description = "补齐 Answers 表订正状态字段 Arev",                   Apply = UpdateGrade.UpdateTable1915 },
            new MigrationEntry { Version = "1.9.1.6", Description = "补齐 Students 表成绩字段（阅读、互评、网页、自主、游戏、检测、签到）", Apply = UpdateGrade.UpdateTable1916 },
            new MigrationEntry { Version = "1.9.1.7", Description = "Soft 表添加免学分下载字段 Ffree",                         Apply = UpdateGrade.UpdateTable1917 },
            new MigrationEntry { Version = "1.9.1.8", Description = "Answers 表添加 Acredit 字段，Exams 表添加 Eorder 字段",   Apply = UpdateGrade.UpdateTable1918 },
            new MigrationEntry { Version = "1.9.1.9", Description = "Room 表添加分数/等级切换字段 Rlevel",                     Apply = UpdateGrade.UpdateTable1919 },
            new MigrationEntry { Version = "1.9.2.0", Description = "新增调查问卷表 SurveyPaper 与调查答卷表 SurveyResponse", Apply = UpdateGrade.UpdateTable1920 },
            new MigrationEntry { Version = "1.9.2.1", Description = "新增作息表档案 TimeSlotProfiles 并支持按学段/年级区间分套作息", Apply = UpdateGrade.UpdateTable1921 },
            new MigrationEntry { Version = "1.9.3.0", Description = "新增数据收集表 QfTask 与数据表 QfData", Apply = UpdateGrade.UpdateTable1930 },
            new MigrationEntry { Version = "1.9.3.1", Description = "新增学案-知识库绑定表 CourseKB", Apply = UpdateGrade.UpdateTable1931 },
            new MigrationEntry { Version = "1.9.3.2", Description = "新增学生AI对话记录表 AIChatLog 与管控表 AIChatGuard", Apply = UpdateGrade.UpdateTable1932 },
            new MigrationEntry { Version = "1.9.3.3", Description = "QfData 增加数据分字段 Dscore", Apply = UpdateGrade.UpdateTable1933 },
            new MigrationEntry { Version = "1.9.3.4", Description = "修正 QfData.Dscore 默认值为 -1 并把历史 0 分改为未打分", Apply = UpdateGrade.UpdateTable1934 },
            new MigrationEntry { Version = "1.9.3.5", Description = "examext 多题型：xztexam.exsource 与 xztqutestrec.optstats", Apply = UpdateGrade.UpdateTable1935 },
            new MigrationEntry { Version = "1.9.3.6", Description = "examext 随机练习题级选择表 xztrandqu", Apply = UpdateGrade.UpdateTable1936 },
            new MigrationEntry { Version = "1.9.3.7", Description = "加宽 xztstscore.examdata 至 nvarchar(4000)（题库试卷逐题明细）", Apply = UpdateGrade.UpdateTable1937 },
            new MigrationEntry { Version = "1.9.3.8", Description = "题库增加单元字段 ExamQuestionBank.Unit", Apply = UpdateGrade.UpdateTable1938 },
            new MigrationEntry { Version = "1.9.3.9", Description = "导航表增加隐藏标记 ListMenu.Lhide（学生可见名称但不可进入）", Apply = UpdateGrade.UpdateTable1939 },
            new MigrationEntry { Version = "1.9.4.0", Description = "登录链高并发优化：Signin/Students/Computers 热点表补充索引", Apply = UpdateGrade.UpdateTable1940 },
            new MigrationEntry { Version = "1.9.4.1", Description = "教室表增加教师推送栏目标记 Room.Rlid/Rpushtime", Apply = UpdateGrade.UpdateTable1941 },
            new MigrationEntry { Version = "1.9.4.2", Description = "教室表增加学生导航栏目位置标记 Room.Rnavpos", Apply = UpdateGrade.UpdateTable1942 },
            // 以下为历史遗漏登记的补题迁移：这些方法原先只挂在旧库升级 Oldupdate() 分支里，
            // 全新安装（BtnCreateTable_Click）与已通过的库都不会执行，导致 Quiz/QuizGrade/Result/
            // Room/Signin/Survey/SurveyFeedback/SurveyItem/SurveyQuestion 相关列缺失。此处补登记后
            // 由 RunAllPending() 统一按版本执行（方法内部均为 ColumnExists 幂等判断）。
            new MigrationEntry { Version = "1.9.4.3",  Description = "补题：Quiz 表补齐题库关联与配置字段（BankId/Difficulty/Tags/OptionsJson/QuestionConfig/KnowledgePoint/UseCount）", Apply = UpdateGrade.UpdateTable1825 },
            new MigrationEntry { Version = "1.9.4.4",  Description = "补题：QuizGrade 表补齐按题型计分开关字段（Qfill/Qmatch/Qcategory/Qessay/Qnpfield/Qselectfield/Qscorefield/Qmatrixfield/Qmultiblankfield）", Apply = UpdateGrade.UpdateTable1826 },
            new MigrationEntry { Version = "1.9.4.5",  Description = "补题：Result 表补齐主观题作答字段 Ranswer", Apply = UpdateGrade.UpdateTable1827 },
            new MigrationEntry { Version = "1.9.4.6",  Description = "补题：Room 表补齐班级名称/校区/联网标记字段（ClassName/Campus/Rinternet）", Apply = UpdateGrade.UpdateTable1828 },
            new MigrationEntry { Version = "1.9.4.7",  Description = "补题：Signin 表补齐随堂提问字段（Qtitle/Qsession/Qonline）", Apply = UpdateGrade.UpdateTable1829 },
            new MigrationEntry { Version = "1.9.4.8",  Description = "补题：Survey 表补齐学生出题与问卷题型开关字段（YunXuXueShengChuTi/Qscorefield/Qnpfield/Qmatrixfield/Qselectfield）", Apply = UpdateGrade.UpdateTable1831 },
            new MigrationEntry { Version = "1.9.4.9",  Description = "补题：SurveyFeedback 表补齐填空/错题/次数字段（FBlanks/FError/FCiShu）", Apply = UpdateGrade.UpdateTable1832 },
            new MigrationEntry { Version = "1.9.4.10", Description = "补题：SurveyItem 表补齐图片与排序字段（Image/SortOrder）", Apply = UpdateGrade.UpdateTable1833 },
            new MigrationEntry { Version = "1.9.4.11", Description = "补题：SurveyQuestion 表补齐出题人/状态/配置/长度等字段（ChuTiRen/ChuTiRenID/ZhuangTai/DianZan/CanKaoYe/Qtype/QuestionConfig/MinLength/MaxLength/Required/SortOrder）", Apply = UpdateGrade.UpdateTableSurveyQuestionFields },
            new MigrationEntry { Version = "1.9.4.12", Description = "教师表增加评分权重设置字段 Teacher.Hscoreweight（pingjia.aspx 权重/勾选持久化）", Apply = UpdateGrade.UpdateTable1943 },
            new MigrationEntry { Version = "1.9.4.13", Description = "把 examext 附加表纳入统一迁移自动补建（xztunit/xztquesdb/xztimgdb/xztexam/xztqutestrec/xztstscore/xztsysset/xztrandqu）", Apply = UpdateGrade.UpdateTable1944 },
            new MigrationEntry { Version = "1.9.4.14", Description = "AIProvider 增加归属教师字段 Hid（API Key 与教师账号+班级绑定）", Apply = UpdateGrade.UpdateTable1945 },
            new MigrationEntry { Version = "1.9.4.15", Description = "Mission 增加完成方式标记 Mdatacollect（0=普通记录，1=数据收集）", Apply = UpdateGrade.UpdateTable1946 },
            new MigrationEntry { Version = "1.9.4.16", Description = "Room 增加成员退组锁定标记 Rquitlock（锁定状态按班级持久化）", Apply = UpdateGrade.UpdateTable1947 },
            new MigrationEntry { Version = "1.9.4.17", Description = "Signin.Qnote 扩到 NVARCHAR(200)（累加式评语的前提）", Apply = UpdateGrade.UpdateTable1948 },
            new MigrationEntry { Version = "1.9.4.18", Description = "新增课堂表现分逐条明细表 SigninScore（单人评分页可逐条删除）", Apply = UpdateGrade.UpdateTable1949 },
            new MigrationEntry { Version = "1.9.4.19", Description = "数据收集表计入课堂评价：QfTask.Qaswork/Qfull、QfData.Dfull，Dscore 改为可空(NULL=未判分)并回填支架得分", Apply = UpdateGrade.UpdateTable1950 },
            new MigrationEntry { Version = "1.9.4.20", Description = "新增环节评价配置表 GaugeTask，GaugeFeedback 增加 Frole/Fterm/Flid 并加宽文本列", Apply = UpdateGrade.UpdateTable1951 },
            new MigrationEntry { Version = "1.9.4.21", Description = "回填 GaugeFeedback.Frole（历史作品互评统一置 1）", Apply = UpdateGrade.UpdateTable1952 },
            new MigrationEntry { Version = "1.9.4.22", Description = "课堂评价配置入库：新增 GaugeConfig（键值）与 GaugeScoreOption（快捷评语）表", Apply = UpdateGrade.UpdateTable1953 },
            new MigrationEntry { Version = "1.9.4.23", Description = "新增自定义座位布局表 SeatLayout 与 SeatLayoutItem", Apply = UpdateGrade.UpdateTable1954 },
            new MigrationEntry { Version = "1.9.4.24", Description = "新增列间距配置表 SeatColGap（按班级 + 视图）", Apply = UpdateGrade.UpdateTable1955 },
            new MigrationEntry { Version = "1.9.4.25", Description = "教师表增加签到视图偏好字段 Teacher.Hsignsort（退出再登录仍保持所选视图）", Apply = UpdateGrade.UpdateTable1956 },
            new MigrationEntry { Version = "1.9.4.26", Description = "Mission 增加 Mcode（代码实例）/Mflowgen（学案级代码⇄流程图开关）", Apply = UpdateGrade.UpdateTable19426 },
            new MigrationEntry { Version = "1.9.4.27", Description = "Mission 增加 Mstyle（新流程图学案级画板样式：0 标准 / 1 卡通式）", Apply = UpdateGrade.UpdateTable19427 },
            new MigrationEntry { Version = "1.9.4.28", Description = "Mission 增加 Mshare/Mshow（硬件模拟学案：学生互看作品 / 大屏展示开关）", Apply = UpdateGrade.UpdateTable19428 },
            new MigrationEntry { Version = "1.9.4.29", Description = "Teacher 增加 Txfyun（硬件模拟讯飞 AI 凭据，按教师账号）", Apply = UpdateGrade.UpdateTable19429 },
            // 以下迁移执行 sql/upgrade 下的外置脚本，脚本内部均有存在性判断，可重复执行。
            new MigrationEntry { Version = "1.9.4.30", Description = "打字级别结构：新增打字级别/拼音级别等表并补充 Typer/Chinese 字段", Apply = () => { SqlScriptRunner.Run("sql/upgrade/01-typing-structure.sql"); } },
            new MigrationEntry { Version = "1.9.4.31", Description = "课前检查结构：补齐 CheckRecords 并新增 ComputerLedger/ComputerPhoto", Apply = () => { SqlScriptRunner.Run("sql/upgrade/02-precheck-structure.sql"); } },
            new MigrationEntry { Version = "1.9.4.32", Description = "积分结构：新增积分账户/流水/配置/商品/兑换/游戏券等表", Apply = () => { SqlScriptRunner.Run("sql/upgrade/03-points-structure.sql"); } },
            new MigrationEntry { Version = "1.9.4.33", Description = "打字字库数据：导入 312 篇打字课文与 141 条拼音词语", Apply = () => { SqlScriptRunner.Run("sql/upgrade/04-typing-content.sql"); } },
            new MigrationEntry { Version = "1.9.4.34", Description = "打字宝典入门结构：补齐 TypeAloudSession/KeyStat/DayStat/Level 与唯一索引", Apply = () => { SqlScriptRunner.Run("sql/upgrade/05-typealoud-structure.sql"); } },
            new MigrationEntry { Version = "1.9.4.35", Description = "积分商店默认商品：写入 7 件可兑换商品（游戏时长/特权卡/装扮/实物）", Apply = () => { SqlScriptRunner.Run("sql/upgrade/06-points-shop-items.sql"); } },
            new MigrationEntry { Version = "1.9.4.36", Description = "按班级控制学生顶栏「游戏中心」「我的积分」入口（Room.Rpointgame/Rpointmine）", Apply = () => { SqlScriptRunner.Run("sql/upgrade/07-room-point-switches.sql"); } },
            new MigrationEntry { Version = "1.9.4.37", Description = "按班级控制学生自行修改密码权限（Room.Rpwdedit）", Apply = () => { SqlScriptRunner.Run("sql/upgrade/08-room-pwdedit.sql"); } },
            new MigrationEntry { Version = "1.9.4.38", Description = "新增学生提问表 StuAsk（学案「我有问题」与教师端回复）", Apply = UpdateGrade.UpdateTable1957 },
            new MigrationEntry { Version = "1.9.4.39", Description = "新增学生表现申请表 AttitudeApply（学生申请、教师确认加分）", Apply = UpdateGrade.UpdateTable1958 },
            new MigrationEntry { Version = "1.9.4.40", Description = "按班级控制学案页「我有问题」浮窗（Room.Rstuask）", Apply = () => { SqlScriptRunner.Run("sql/upgrade/09-room-stuask.sql"); } },
            new MigrationEntry { Version = "1.9.4.41", Description = "8 个「全局类」开关下沉到班级：课前检查/游戏/小组讨论/AI助手/学生面板/打字宝典/学习汇总/荣誉榜（Room 新列，NULL 回落 website.xml）", Apply = () => { SqlScriptRunner.Run("sql/upgrade/10-room-global-switches.sql"); } },
            new MigrationEntry { Version = "1.9.4.42", Description = "20 个上课页开关默认全部关闭：Room 相关列补齐 0、历史默认为开的 5 列归零、列默认约束改为 0", Apply = () => { SqlScriptRunner.Run("sql/upgrade/11-room-switches-default-off.sql"); } },
            new MigrationEntry { Version = "1.9.4.43", Description = "新增上课页「已学显分」开关（Room.Rshowscore，默认关闭）：myinfo 已学学案的学习进度显示分值", Apply = () => { SqlScriptRunner.Run("sql/upgrade/12-room-showscore.sql"); } },
            new MigrationEntry { Version = "1.9.4.44", Description = "新增学习通知表 Notice/NoticeTarget（教师发布、学生查看已读、教师撤回）", Apply = () => { SqlScriptRunner.Run("sql/upgrade/13-notice.sql"); } },
            new MigrationEntry { Version = "1.9.4.45", Description = "新增活动计时表 ActivityTimer（教师发起、全班学生跨页面倒计时、暂停继续）", Apply = () => { SqlScriptRunner.Run("sql/upgrade/14-activitytimer.sql"); } },
            new MigrationEntry { Version = "1.9.4.46", Description = "学习通知新增标题与悬浮显示（Notice.Ntitle/Nfloat/Nfpos/Nstop）", Apply = () => { SqlScriptRunner.Run("sql/upgrade/15-notice-float.sql"); } },
            new MigrationEntry { Version = "1.9.4.47", Description = "试卷增加学生结果展示方式 xztexam.exshowmode（0=记准确率 1=计分）", Apply = UpdateGrade.UpdateTable1959 },
            new MigrationEntry { Version = "1.9.4.48", Description = "试卷逐题分值 xztexam.exquscore 与成绩表 testscore/testfull", Apply = UpdateGrade.UpdateTable1960 },
            new MigrationEntry { Version = "1.9.4.49", Description = "试卷学生端答案开关：交卷后显示答案 exshowanswer、允许回看答卷 exreview", Apply = UpdateGrade.UpdateTable1961 },
            new MigrationEntry { Version = "1.9.4.50", Description = "新增教师账号登录日志表 TeacherLoginLog（登录时间/IP/结果/设备与退出时长）", Apply = () => { SqlScriptRunner.Run("sql/upgrade/16-teacher-login-log.sql"); } },
            new MigrationEntry { Version = "1.9.4.51", Description = "打字设置按教师个人生效（TypeGradeLevel 增加 TgHid）；Typer/Chinese 记录创建教师用于限制删除", Apply = () => { SqlScriptRunner.Run("sql/upgrade/17-typing-owner-levels.sql"); } },
            new MigrationEntry { Version = "1.9.4.52", Description = "英文词库跟打结构：新增英文级别/词表/单词表与按教师+年级的英文开放设置表", Apply = () => { SqlScriptRunner.Run("sql/upgrade/18-english-wordbank.sql"); } },
            new MigrationEntry { Version = "1.9.4.53", Description = "Room 增加组长检查开关 Rleadercheck（教师上课页开关控制学生组长检查入口与使用）", Apply = () => { SqlScriptRunner.Run("sql/upgrade/19-room-leadercheck-switch.sql"); } },
            new MigrationEntry { Version = "1.9.4.54", Description = "数据收集网页小组协作：QfTask 增加 Qcollab 开关，新增 QfGroupDraft 共享草稿/共享提交表", Apply = () => { SqlScriptRunner.Run("sql/upgrade/20-qf-group-collab.sql"); } },
            new MigrationEntry { Version = "1.9.4.55", Description = "小组协作增加「允许他人编辑」开关 QfTask.Qallowedit 与动态添加字段归属 QfGroupDraft.Qowners", Apply = () => { SqlScriptRunner.Run("sql/upgrade/21-qf-collab-allow-edit.sql"); } },
        };

        // ---------------------------------------------------------------
        // Infrastructure
        // ---------------------------------------------------------------

        /// <summary>
        /// Ensures the _DbMigrations tracking table exists.
        /// </summary>
        public static void EnsureMigrationsTable()
        {
            if (!DbHelperSQL.TabExists(TableName))
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("CREATE TABLE [dbo].[" + TableName + "] (");
                sb.Append("  [MigrationId]  INT           IDENTITY(1,1) PRIMARY KEY,");
                sb.Append("  [Version]      NVARCHAR(20)  NOT NULL,");
                sb.Append("  [Description]  NVARCHAR(200) NOT NULL,");
                sb.Append("  [AppliedAt]    DATETIME      NOT NULL DEFAULT GETDATE(),");
                sb.Append("  [Success]      BIT           NOT NULL DEFAULT 1");
                sb.Append(")");
                DbHelperSQL.ExecuteSql(sb.ToString());
            }
        }

        /// <summary>
        /// Returns the set of version strings already recorded in _DbMigrations.
        /// </summary>
        public static HashSet<string> GetAppliedVersions()
        {
            EnsureMigrationsTable();
            HashSet<string> applied = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            string sql = "SELECT [Version] FROM [dbo].[" + TableName + "] WHERE [Success] = 1";
            DataSet ds = DbHelperSQL.Query(sql);
            if (ds != null && ds.Tables.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                    applied.Add(row["Version"].ToString());
            }
            return applied;
        }

        /// <summary>
        /// Returns migration entries that have not yet been applied successfully.
        /// </summary>
        public static List<MigrationEntry> GetPendingMigrations()
        {
            HashSet<string> applied = GetAppliedVersions();
            List<MigrationEntry> pending = new List<MigrationEntry>();
            foreach (MigrationEntry m in AllMigrations)
            {
                if (!applied.Contains(m.Version))
                    pending.Add(m);
            }
            return pending;
        }

        /// <summary>
        /// 是否存在尚未执行的迁移（供入口页判断是否提示升级）。
        /// 检测过程中任何异常都返回 false，避免因读取迁移表失败而阻塞正常访问。
        /// </summary>
        public static bool HasPendingMigrations()
        {
            try
            {
                List<MigrationEntry> pending = GetPendingMigrations();
                return pending != null && pending.Count > 0;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Returns all rows from _DbMigrations ordered by MigrationId ascending.
        /// </summary>
        public static DataTable GetMigrationHistory()
        {
            EnsureMigrationsTable();
            string sql = "SELECT [MigrationId],[Version],[Description],[AppliedAt],[Success] FROM [dbo].[" + TableName + "] ORDER BY [MigrationId] ASC";
            DataSet ds = DbHelperSQL.Query(sql);
            if (ds != null && ds.Tables.Count > 0)
                return ds.Tables[0];
            return new DataTable();
        }

        /// <summary>
        /// Executes all pending migrations in order and returns a result log.
        /// </summary>
        public static List<MigrationResult> RunAllPending()
        {
            EnsureMigrationsTable();
            List<MigrationEntry> pending = GetPendingMigrations();
            List<MigrationResult> results = new List<MigrationResult>();

            foreach (MigrationEntry m in pending)
            {
                MigrationResult r = ApplyMigration(m);
                results.Add(r);
                if (!r.Success) break; // stop on first failure
            }
            return results;
        }

        /// <summary>
        /// Applies a single migration and records it in _DbMigrations.
        /// </summary>
        public static MigrationResult ApplyMigration(MigrationEntry m)
        {
            MigrationResult result = new MigrationResult
            {
                Version = m.Version,
                Description = m.Description,
                Success = false,
                Message = ""
            };
            try
            {
                m.Apply();
                result.Success = true;
                result.Message = "成功";
                RecordMigration(m.Version, m.Description, true);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                RecordMigration(m.Version, m.Description, false);
            }
            return result;
        }

        private static void RecordMigration(string version, string description, bool success)
        {
            // Truncate description to 200 chars just in case
            if (description != null && description.Length > 200)
                description = description.Substring(0, 200);
            string sql = string.Format(
                "INSERT INTO [dbo].[{0}] ([Version],[Description],[AppliedAt],[Success]) VALUES (N'{1}',N'{2}',GETDATE(),{3})",
                TableName,
                version.Replace("'", "''"),
                description.Replace("'", "''"),
                success ? 1 : 0);
            DbHelperSQL.ExecuteSql(sql);
        }

        /// <summary>
        /// Backfill: 把「当前检测版本」及之前的迁移标记为已应用（不修改数据库结构），
        /// 之后的迁移保持为待执行，避免把没真正执行过的迁移误标为已完成。
        /// 仅在数据库已是最新版（VersionCheck 通过）时执行。
        /// 返回实际回填到的版本号；返回 null 表示未执行。
        /// </summary>
        public static string BackfillApplied()
        {
            EnsureMigrationsTable();
            // Only backfill if the DB is already fully up-to-date (VersionCheck passes)
            if (!UpdateGrade.VersionCheck()) return null;

            int cutoffIndex = GetBackfillCutoffIndex();
            if (cutoffIndex < 0) return null;

            HashSet<string> applied = GetAppliedVersions();
            for (int i = 0; i <= cutoffIndex; i++)
            {
                MigrationEntry m = AllMigrations[i];
                if (!applied.Contains(m.Version))
                    RecordMigration(m.Version, m.Description, true);
            }
            return AllMigrations[cutoffIndex].Version;
        }

        /// <summary>
        /// 回填上限在 AllMigrations 中的下标：把 UpdateGrade.GetCurrentVersion() 检测出的
        /// 历史版本编码（如 1919 / 1800 / 1500）换算成 AllMigrations 的版本号后定位。
        /// 返回 -1 表示检测不到明确版本，此时不做任何回填。
        /// </summary>
        private static int GetBackfillCutoffIndex()
        {
            string mapped;
            switch (UpdateGrade.GetCurrentVersion())
            {
                case "1919": mapped = "1.9.1.9"; break;
                case "1918": mapped = "1.9.1.8"; break;
                case "1916": mapped = "1.9.1.6"; break;
                case "1914": mapped = "1.9.1.4"; break;
                case "1913": mapped = "1.9.1.3"; break;
                case "1912": mapped = "1.9.1.2"; break;
                case "1911": mapped = "1.9.1.1"; break;
                case "1910": mapped = "1.9.1.0"; break;
                case "1900": mapped = "1.9.0";   break;
                case "1800": mapped = "1.8.0";   break;
                case "1700": mapped = "1.7.0";   break;
                case "1600": mapped = "1.6.0";   break;
                case "1500": mapped = "1.5.0";   break;
                case "1365": mapped = "1.3.65";  break;
                default:     mapped = null;      break;
            }
            if (mapped == null) return -1;

            for (int i = 0; i < AllMigrations.Count; i++)
            {
                if (string.Equals(AllMigrations[i].Version, mapped, StringComparison.OrdinalIgnoreCase))
                    return i;
            }
            return -1;
        }
    }
}
