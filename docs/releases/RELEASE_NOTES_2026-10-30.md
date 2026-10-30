# 版本发布说明 - 2026-10-30

## 概要
- **v2.0.0.8 (v2.0.0.8.20261030184909)**：dev 分支全量合入 master 发布线。上一 master 发布线版本为 **v2.0.0.7**（2026-09-28），本次发布包含 2026-09-28 至 2026-10-30 期间的全部更新。

## 重点更新

### 新功能
- **自定义座位与环境视图**：新增 `teacher/zuowei.aspx`，支持按班级拖拽保存学生在「行 × 列」机房环境中的格位；`teacher/start.aspx` 新增环境视图（`RBsort=4`），提供独立列间距留白调整与签到视图偏好记忆（`Teacher.Hsignsort`）。
- **快捷评语管理增强**：`teacher/scoresettings.aspx` 支持为快捷评语配置 emoji 图标与负分扣分项；上课开始页新增「管理快捷评语」入口与防重复提交保护。
- **数据收集表增强与盲评投屏**：数据收集表新增批阅打分、模板改存学案空间并支持导入导出；明细页支持一键切换「显示姓名」盲评模式与「未交名单」红灰高亮分类，学生提交后同步更新开始页进度色点与累计统计。
- **学案阅读倒计时**：`student/description.aspx` 增加 30 秒阅读倒计时与星级反馈门禁，支持切换标签页暂停与 `sessionStorage` 进度保留。
- **3D 作品在线预览**：学生与教师端新增 3D 模型作品（glb / gltf / stl）网页内嵌即时交互预览。
- **AI 教师与班级绑定**：AI Provider 配置支持绑定具体教师账号（`Teacher.Hid`）与班级，实现密钥按教师隔离。
- **检测练习子系统（examext）与题库拖拽题**：题库新增单元分类/筛选/导出及拖拽题题型，新增检测练习子系统并直连题库。
- **学案编辑器记忆与 Markdown 统一**：学案与活动编辑页记住上次使用的编辑器模式，增强 Markdown 识别；学案与正文统一 Markdown 渲染并放开图片宽度限制。
- **作息表档案与主题色**：新增小学/初中/高中学段作息表档案（`kcb`），新增平台护眼底色主题配置。

### 问题修复
- **评价控件页面级注册**：为 32 个页面补页面级 `<%@ Register %>` 声明，彻底解决部分 Mono/覆盖配置环境下因缺少全局配置导致的控件解析异常。
- **快捷评语与加减分处理**：修复评语写入失败仍提示成功、分值正负符号混用异常，移除学习进度页冗余高频回发。
- **锁定成员退组按班级持久化**：解决学生私自退组问题，退组锁定状态按班级正确持久化。
- **文档与作品预览**：修复 docx 作品预览静默留白问题，修复 PPTist 作品内嵌预览滚动条。
- **界面与布局调优**：未签到名单改为自适应等宽网格布局，收敛师生端页面留白并统一现代按钮风格，修复预填学号计算规则。
- **总评与折算规则**：修正学生总评折算字段，对齐检测练习（`Sdetect`）学期权重统计口径。
- **版本更新检测**：放开版本号段数匹配，消除带时间戳多段版本导致的永久更新误报。
- **预编译工程**：修复 `CompilerTest.csproj` 标签语法与重复引用，保障发布自动化脚本稳定运行。

## 重点变更区域
- 座位与上课开始页：`teacher/zuowei.aspx(.cs)`、`teacher/start.aspx(.cs)`、`css/theme/teacher/start-card.css`
- 评价与评语：`teacher/scoresettings.aspx(.cs)`、`teacher/attitude.aspx.cs`、`App_Code/Bll/GaugeScoreOption.cs`
- 数据收集表：`teacher/qf*.aspx`、`student/qf*.aspx`、`student/qfc.ashx`
- 3D 与文档预览：`student/mywork.aspx`、`student/workshow.aspx`、`plugins/model-viewer/`
- 检测与题库：`webform/exam*.aspx`、`examext/`
- 数据库升级与脚本：`App_Code/Utility/{UpdateGrade.cs,DbMigration.cs}`、`sql/learnsite.sql`、`CompilerTest/CompilerTest.csproj`

## 升级说明
- 从 v2.0.0.7 升级：将自动执行 1.9.3.0 至 1.9.4.25 的全部数据库迁移（包括 `SeatLayout`、`SeatLayoutItem`、`SeatColGap` 表创建，及 `Teacher.Hsignsort`、`Teacher.Hscoreweight` 等字段补齐）。
- 数据库脚本均具备幂等保护（`IF NOT EXISTS`），可安全在 `upgrade.aspx` 执行或重复验证。
