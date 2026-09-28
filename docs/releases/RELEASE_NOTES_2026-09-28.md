# 版本发布说明 - 2026-09-28

## 概要
- **v2.0.0.7**：dev 分支全量合入 master 发布线。上一 master 发布线版本为 **v2.0.0.5**（2026-05-25），本次发布同时覆盖 dev 线 **v2.0.6**（2026-07-19）及其后的全部更新。

## 重点更新

### 新功能
- **课堂调查活动**：教师学案页新增"添加调查"入口，沿用测验 8 种题型但不需分值与正确答案；学生作答页 `webform/surveypreview.aspx`，教师统计页 `webform/surveyanalysis.aspx` 支持按选项统计与按学生查看答卷；新增 `SurveyPaper` / `SurveyResponse` 两张表（迁移 1.9.2.0）。
- **导出到 OpenLearn-Next**：管理后台新增 `manager/export_openlearn_next.aspx`，一键打包班级、学生与课程为迁移包（`legacy-export.json` + `resources/`），供新平台"旧版数据迁移"插件导入；含统计预览与容量保护，Linux/Mono 与 Windows IIS 双平台兼容。
- **上传空间文件夹上传**：教师编辑器"插入文件"弹窗支持整文件夹上传，按原始目录结构保存；新增插入表格面板。
- **打字计时设置**：教师端可设置打字计时，学生端倒计时结束自动结算。
- **课堂测验系统**：学生课堂测验页 `student/mynewexam.aspx` 上线，支持在线答题、提交与结果查看，配套 Answers/Exams 全栈数据模型。
- **资源免学分下载**：`Soft` 表新增 `Ffree` 字段，教师可勾选"免学分下载"，学生端显示绿色标识。
- **分数/等级显示切换**：`teacher/start.aspx` 新增复选框，学生端学分列可切换为 ABCD 等第显示。
- **上课页学生面板开关**：教师上课页新增学生面板开关，无学案时给出提示。

### 问题修复
- **测验评分规则**：多选题改为按选中正确项比例给分、错选不得分；填空题改为按空给部分分并忽略答题顺序。
- **学期成绩表**：`teacher/termscores.aspx` "测验"列改绑真正的测验成绩 `Squiz`。
- **像素画 / Python 绘画作品**：修复作品保存与展播、`import turtle` 作品运行无反应问题。
- **学生端界面**：学号查询页相片显示过淡、个人信息页等级标识遮挡头像、作品互评投票按钮显示不全、学案展示图片宽度被样式覆盖、性别修改等问题。
- **管理端**：导出页跨平台兼容（修复 `SetLevel` 对象初始化器在 Mono 下编译错误）、学生名册导出支持仅导出当前班级。
- **教师端**：资源新增与英文成绩统计、学案编辑界面增强。
- 删除课堂活动时自动过滤并清理关联学生作品。

## 重点变更区域
- 课堂调查：`webform/survey.aspx`、`webform/surveypreview.aspx`、`webform/surveyanalysis.aspx`、`webform/survey.js`、`sql/learnsite.sql`
- 数据迁移导出：`manager/export_openlearn_next.aspx`
- 测验评分：`webform/exam.js`、`webform/preview.js`、`webform/survey.js`、`Tests/unit/exam-functions.js`
- 学生端：`student/mynum.aspx`、`student/myinfo.aspx`、`student/mywork.aspx`、`student/myevaluate.aspx`
- 教师端：`teacher/termscores.aspx`、`teacher/start.aspx`、`teacher/teachermanage.aspx`

## 升级说明
- 从 v2.0.0.5 或更早版本升级：会自动执行 v2.0.6 与 v2.0.0.7 之间的全部数据库迁移（含 `SurveyPaper` / `SurveyResponse`、`Soft.Ffree` 等）。
- 课堂调查（`Ltype=2`）由新调查系统接管，旧 `Survey` 系列表与页面保留停用，无需手工处理。
- 升级前请按惯例做好数据库与站点目录备份。
