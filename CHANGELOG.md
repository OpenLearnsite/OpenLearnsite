# 更新日志 (CHANGELOG)

## 2026-12-31

### 问题修复
- **协作文档保存合并缺少历史版本基准**：`vibeoffice` 小组协作保存前自动记录初始基准快照 `_g{组号}.v0.{扩展名}`（优先已有组文件，否则活动范例）；组员在首个版本保存前就打开页面导致 `baseVersion=0` 时，文字、表格、演示三种类型均以 v0 快照或空基准做三方合并，不再提示“缺少可比较的历史版本，无法自动合并，请选择载入最新版或仍然覆盖”；历史版本列表不展示 v0，快照轮转保留 v0；同时兼容演示文稿页面中的 `tags` 附属关系，避免 WPS 等模板修改页面后无法合并。
- **学生端 AI 助手开关与上课页勾选不一致**：`student/aichat.ashx` 改为按当前学生班级读取 `Room.Raichat`（`RoomSwitch.AIChat`），与 `teacher/start.aspx` 的「AI助手」勾选实时一致；关闭时学生首页隐藏 AI 助手入口，不再受旧 Application / Session / website.xml 开关影响。

### 涉及文件
- 协作保存与合并：`vibeoffice/api/save.aspx.cs`、`App_Code/Common/CoopMerge.cs`、`App_Code/Common/CoopDocxMerge.cs`、`App_Code/Common/CoopPptxMerge.cs`、`App_Code/Common/CoopHistory.cs`
- 学生端 AI 助手：`student/aichat.ashx`

## 2026-12-29

### 问题修复
- **Word 文档正文解析容错增强**：`vibeoffice` 打开 `.docx` 时若浏览器严格 XML 解析失败，回退到内置宽容解析器 `L.xmlTree` 再尝试读取正文；主文档路径依次尝试关系指向部件、`word/document.xml` 及其他 `documentN.xml`，全部失败时附带具体损坏部件信息，解决部分模板报 `The document body could not be read; the file may be damaged.` 的问题。
- **旧版浏览器 Office 编辑器兼容**：`vibeoffice/app/common/suite.js` 补齐旧浏览器缺少的 `Object.hasOwn`、`Array/String.prototype.at`、`Object.fromEntries`、`Element.prototype.replaceChildren`、`String.prototype.replaceAll`，解决电子表格打开老师范例文件时报 `Object.hasOwn is not a function` 及旧浏览器初始化中断的问题。
- **演示文稿打开范例文件时序修复**：Lectern 编辑器增加初始化完成标志 `A.ready`，外层 `shell.js` 等待 `sorter` / `notesView` 面板挂载完成后再打开老师范例文件，解决慢电脑上打开 `.pptx` 时报 `Cannot read property 'classList' of undefined` 的问题。

### 涉及文件
- 编辑器兼容与打开流程：`vibeoffice/app/common/dml.js`、`vibeoffice/app/common/suite.js`、`vibeoffice/app/quire/js/docx-read.js`、`vibeoffice/app/lectern/js/app.js`、`vibeoffice/integration/shell.js`

## 2026-12-28

### 新功能
- **填空题支持每空多个可接受答案**：`webform/exam.aspx` 填空题每个空可配置 1～10 个答案，同一空内答案不能重复（忽略大小写和首尾空格），不同空之间允许相同标准答案；学生填写任一备选答案即判该空正确，评分改为按空位逐一匹配，整题按正确空数比例给分；同一道题中学生填写的非空答案不能相同，提交/订正前会提示并定位重复输入框。题库添加页 `exam/question/questionadd.aspx` 与批量导入 `exam/question/questionimport.aspx` 同步支持（导入行用 `@@` 分隔不同空、`##` 分隔同空多个答案），并保留旧数据兼容。
- **题库添加页共有题型样式与试卷编辑器统一**：`exam/question/questionadd.aspx` 中与 `webform/exam.aspx` 共有的单选、多选、判断、填空、简答、连线题改为一致的卡片式编辑界面（选项卡片、判断题卡片、多答案行、左右两列连线），独立题型保持原样。
- **英文打字新增顶部「练习台 / 我的进度 / 排行榜」**：`student/myfinger.aspx` 顶部新增三个页签，保留原有单词练习与键盘/休闲区；「我的进度」按级别展示英文词库跟打状态（`TypeCourseProgress` 的 `mod=en`），「排行榜」展示英文打字速度榜并保留原榜入口。
- **打字排行榜范围统一收敛**：各打字排行榜班级榜仅显示本班前 20 位同学、年级榜仅显示全年级前 50 位同学，按学号去重；校级榜入口全部隐藏，接口收到 `scope=school` 等历史值按班级处理。
- **学生个人信息展示调整**：`student/myinfo.aspx` 右侧个人信息中「表现分」移到「今日表现」后同一行，「学分」后原「表现分」位置改为「积分」；仅当积分系统开放且教师在上课页开启「我的积分」时显示积分，关闭时只隐藏积分并保留学分；学分等级悬停提示改为按 `GetCreditTotal()` 的 13 项学分总和除以 3 计算。
- **数据收集小组协作新增「允许他人编辑」开关**：`teacher/qfmanage.aspx` 勾选「小组协作」后显示该开关；不勾选时同组其他同学不能修改或删除自己先添加的动态字段/条目，勾选后允许其他组员修改或删除；未勾选「小组协作」时开关隐藏且保存强制关闭、效果无效。服务端记录动态字段创建者并持久化到共享草稿，跨刷新有效。

### 问题修复
- **作品未评数纳入全部数据收集未判分提交**：`teacher/works.aspx` 未评数统计放宽为绑定到本学案或挂在本学案导航（`ListMenu.Ltype=40`）的数据收集提交，只要 `QfData.Dscore` 为空或历史 `-1` 即计入，不再要求勾选「计入评价」或填写满分；同时继续排除 `Wtype='typing'` 打字活动记录。
- **优秀作品推荐作者名乱码**：`student/mywork.aspx` 对历史 URL 编码的作者姓名（如 `%e5%ad%a6...`）显示时自动解码并做 HTML 编码，恢复中文显示。
- **学生名册排序调整**：`teacher/student.aspx` 名册改为按学号 `Snum` 升序排列，不再按实际座位号排序。

### 升级增强
- **新增迁移 `1.9.4.55`**：`QfTask` 增加 `Qallowedit` 开关列（bit，默认 0），`QfGroupDraft` 增加 `Qowners` 动态字段归属 JSON 列；脚本带存在性判断可重复执行，兼容新装与老库升级。

### 涉及文件
- 填空题多答案：`webform/exam.js`、`webform/preview.js`、`webform/paper.css`、`webform/QuestionBankApi.ashx`、`webform/convertor.html`、`exam/ImportExamQuestionsToBank.ashx`、`exam/question/questionadd.aspx(.cs)`、`exam/question/questionimport.aspx(.cs)`、`Tests/unit/exam-functions.js`、`Tests/unit/exam.test.js`
- 英文打字与排行榜：`student/myfinger.aspx`、`js/typeboard.js`、`student/typeboard.ashx`、`student/typecourse.ashx`、`student/allchinese.aspx(.cs)`、`student/allfinger.aspx(.cs)`、`student/alltyper.aspx(.cs)`、`student/mychinese.aspx`、`student/mytype.aspx(.cs)`、`student/typeraloud.aspx`、`student/typeraloud.ashx`、`student/typerank.aspx`、`student/typerclass.aspx.cs`
- 个人信息与名册：`student/myinfo.aspx(.cs)`、`student/mywork.aspx.cs`、`teacher/student.aspx.cs`
- 作品统计：`App_Code/Dal/Works.cs`
- 数据收集小组协作：`sql/upgrade/21-qf-collab-allow-edit.sql`、`App_Code/Utility/DbMigration.cs`、`App_Code/Model/QfTask.cs`、`App_Code/Dal/QfTask.cs`、`App_Code/Common/QfCollabStore.cs`、`App_Code/ChatServer/QfCollabHub.cs`、`student/qfc.ashx`、`js/qf-collab.js`、`teacher/qfmanage.aspx(.cs)`

## 2026-12-22

### 新功能
- **课堂测验「显示答案」「允许订正」开关统一**：`webform/exam.aspx` 的测验编辑器与 `webform/preview.aspx` 的模拟学生视图均新增「显示答案」「允许订正」开关，设置统一保存在试卷 `Eorder` JSON 的 `sa` / `ac` 键中；`exam.aspx` 模态预览会根据「显示答案」切换结果详情与仅成绩摘要，`preview.aspx` 的「允许订正」可实时隐藏/显示订正按钮并阻止订正操作，旧试卷缺少 `ac` 时默认允许订正以保持兼容。
- **教师登录后直达上课监管页**：教师账号登录成功或已登录状态访问 `teacher/index.aspx` 时默认跳转 `teacher/start.aspx`，管理员仍进入管理端首页；同步更新 E2E 登录辅助函数。
- **数据收集单页 HTML 上传上限提升至 10MB**：学生收集页与大屏模板的单文件上限由 2MB 调整为 10MB，上传大小校验、页面提示、帮助文档与模板说明同步更新，便于上传含内联图片/CSS/JS 的交互式页面。
- **教师端导航与模板文档补齐**：新增 `docs/help/teacher-start-navigation.md`（按 `teacher/start.aspx` 18 个一级导航整理功能链接层级目录）与 `docs/help/teacher-qf-group-collab-template.md`（数据收集小组协作交互式网页制作与自检要求）。

### 问题修复
- **作品未评数统计口径修正**：`teacher/works.aspx` 的「未评数」及 `worknoscore.aspx` 详情列表统一排除 `Wtype='typing'` 的打字活动自动成绩记录，避免被误当成待批阅作品；同时把开启计入评价的数据收集表未评提交（`Qaswork=1`、`Qfull>0`、`Dscore IS NULL`）纳入未评数，老库缺少相关表字段时自动忽略。
- **管理中心导航高亮与返回入口修正**：补充 `Teach.master` 管理中心页面清单与 `courseschedule` 精确归属，签到/签到查看/评分设置/课表管理/计算机管理/极域/期末总评等页面左侧高亮「管理中心」；新增统一「返回」按钮样式，并在荣誉榜设置、评分设置、签到查看、聊天管理、计算机管理、极域班级模型页面增加返回 `teachermanage.aspx` 的入口，期末总评返回目标改为 `teachermanage.aspx`。
- **作品批阅入口与未评列表显示优化**：`works.aspx` 表头「评价」改为「批阅」，说明文字调整为红色「查看各个学案下各班级提交的作品，点击批阅图标进入详细批阅页面。」；`workcheck.aspx` 首行右侧新增红色 14px 提示「点击下方在线预览按钮进行手动批阅。」；`worknoscore.aspx` 班级筛选框加宽到 80px 使「全部」完整显示，「返回学案」按钮改用统一导航按钮样式避免文字截断。

### 涉及文件
- 测验设置：`webform/exam.aspx`、`webform/exam.js`、`webform/preview.aspx`、`webform/preview.js`
- 作品与批阅：`App_Code/Dal/Works.cs`、`teacher/works.aspx`、`teacher/workcheck.aspx`、`teacher/worknoscore.aspx`
- 教师导航与登录：`teacher/Teach.master`、`teacher/index.aspx.cs`、`Tests/e2e/auth.helper.js`、`teacher/chatmanage.aspx`、`teacher/computers.aspx`、`teacher/honorboardmanage.aspx`、`teacher/mythware.aspx`、`teacher/scoresettings.aspx`、`teacher/signin.aspx`、`pingjia/pingjia.aspx.cs`
- 数据收集上传：`App_Code/Common/QfTemplateHelper.cs`、`teacher/qfmanage.aspx(.cs)`、`docs/help/02-teacher.md`、`docs/help/04-faq.md`
- 文档：`docs/help/teacher-qf-group-collab-template.md`、`docs/help/teacher-start-navigation.md`

## 2026-12-21

### 新功能
- **数据收集网页小组协作**：教师端 `teacher/qfmanage.aspx` 新增「小组协作」开关，开启后同班同组学生进入 `student/qf.aspx` 可共同编辑收集页里的原生填空框，全组共用一份草稿与一份提交；任意成员提交即全组提交，未批阅前可继续修改并重新提交，同组其他成员实时看到提交状态；提交会同步写入组内每个成员的 `QfData` 并联动积分、课堂活动完成记录与今日提交计数，保持现有大屏、批阅、评价与统计兼容。填空框采用字段级暂时占用，聚焦时显示「某某正在填写」，失焦、断线或 15 秒无续锁自动释放，不同成员可同时填写不同空；教师 `teacher/qfdetail.aspx` 对小组任一成员打分或取消打分时整组同步并实时锁定/解除锁定。新增注入式协作层 `js/qf-collab.js` 自动识别模板中的原生 `input/textarea/select/radio/checkbox/contenteditable`，支持断线重连、模板事件触发、动态内容扫描与只读保护；未分组学生自动回退个人模式并提示，关闭开关时保持原有个人填写逻辑，模板无需额外编写协作代码。

### 升级增强
- **新增迁移 `1.9.4.54`**：为 `QfTask` 增加 `Qcollab` 开关列，并新增 `QfGroupDraft` 表保存小组共享草稿与最近一次共享提交（含字段快照、提交状态、提交人与版本号）；脚本带存在性判断可重复执行，兼容新装与老库升级，收集表数据清空或删除时同步清理草稿与内存协作房间。

### 涉及文件
- 数据收集小组协作：`sql/upgrade/20-qf-group-collab.sql`、`App_Code/Utility/DbMigration.cs`、`App_Code/Model/QfTask.cs`、`App_Code/Dal/QfTask.cs`、`App_Code/Bll/QfTask.cs`、`App_Code/Bll/QfData.cs`、`App_Code/Common/QfCollabStore.cs`、`App_Code/ChatServer/QfCollabHub.cs`、`App_Code/ChatServer/ChatServer.cs`、`teacher/qfmanage.aspx(.cs)`、`teacher/qfdetail.aspx.cs`、`student/qfc.ashx`、`student/qf.aspx.cs`、`js/qf-collab.js`

## 2026-12-20

### 新功能
- **上课页面新增「组长检查」开关**：`teacher/start.aspx` 开关区新增「组长检查」复选框（原教师入口链接文字改为「组长检查页」），按教师同步写入本人所有任教班级 `Room.Rleadercheck`；开启后组长学生导航显示「组长检查」入口且 `student/leadercheck.aspx` 可正常填写提交；关闭时入口隐藏、直接访问页面提示未开启并禁止提交；默认关闭（NULL 按关闭处理）；数据库迁移 `1.9.4.53` 为 `Room` 增加 `Rleadercheck` 可空 bit 列；涉及 `RoomSwitch.cs`、`Dal/Room.cs`、`teacher/start.aspx(.cs)`、`student/Scm.master.cs`、`student/leadercheck.aspx.cs`。
- **打字活动新增「词库跟打」内容来源**：`teacher/typingadd.aspx`（同步支持 `teacher/typingedit.aspx`）在「打字类型」选择「英文单词」时，「内容来源」新增「词库跟打」，从 `teacher/typeenglish.aspx`「英文单词」里的启用词表下拉选择，显示词表级别、单词数及前 8 个单词预览，附「管理英文单词」入口；非英文单词题型自动隐藏该来源并切回自拟；保存后在 `Mission.Mcase` 记录 `Source=wordbank` 与词表 `Ids`，编辑页正确回显；学生端 [student/typing.aspx] 通过 `TypingActivityContent` / `TypingBankHelper` 按词表顺序读取单词与中文释义，教师活动详情显示「词库跟打：英文单词词表，共 N 条」；只存词表引用，后续在英文单词页修改词表内容后活动内容随之更新，词表停用或删除后提示内容为空。
- **英文打字新增「词库跟打」与英文词库管理**：新增英文词库按「级别/分类 → 词表 → 单词」组织（`TypeEnglishLevel` / `TypeEnglishList` / `TypeEnglishWord`），默认内置小学/中考/高考/编程 4 个级别；新增 `teacher/typeenglish.aspx(.cs)` 与 `teacher/typeenglishapi.ashx`，在 `teacher/typer.aspx`、`typechinese.aspx`、`typerset.aspx` 统一顶部导航增加「英文单词」页签，可按级别新增词表、批量录入/行内编辑单词（每行 `word | 中文释义`，支持空格短语、撇号、连字符，单表上限 500 词，自动去重与校验），内置级别/词表不可删除、后台新增级别/词表仅创建教师可删除，停用词表学生端不显示；`teacher/typerset.aspx` 新增「英文词库开放级别」区域，与中文文章按年级设置一致（按教师个人 + 年级保存于 `TypeEnglishGradeLevel`，默认开放全部内置级别，支持卡片开关、恢复默认、全部开放）；`student/myfinger.aspx` 保留原有随机单词模式，新增「词库跟打」模式与进度显示，学生按开放词表的顺序逐词输入、显示中文释义，完成一个自动进入下一个，一轮结束显示完成并可直接点「再来一轮」，随机与词库模式可反复切换；新增 `student/FingerBankHandler.ashx` 仅返回当前教师与年级开放且启用的词表，沿用现有英文打字计时、防作弊与成绩保存规则；`js/Finger.js` 增加词库顺序出题与一轮结束钩子；`App_Code/Common/TypeEnglishLevels.cs` 统一级别解析与默认口径。
- **Markdown 写作小组实时协作**：`teacher/markdownadd.aspx(.cs)` 与 `teacher/markdownedit.aspx(.cs)` 新增「小组协作（同组共用一份 Markdown）」开关，复用现有 `Mission.Mgroup` 字段无需迁移；开启后 `student/markdown.aspx(.cs)` 按数据库 `Students` 分组进入协作（老师端/Cookie 组号以数据库为准），未分组学生给出提示并禁止编辑。同组共用一份标题与正文：站点内嵌 `ChatServer`（8188 端口）通过独立 JSON 房间消息 (`md-{lid}-{grade}-{class}-g{gid}`) 实时同步，`App_Code/ChatServer/MarkdownCollabHub.cs` 按房间串行应用文本 OT 操作并变换并发操作；共享文档按组持久化到 `markdown/coop/{学年}/{年级}/{班级}/{cid}/{mid}/_g{组号}.md` 与 `_g{组号}.meta.json`，`markdown/coop/web.config` 拒绝直接访问；WebSocket 不可用时自动降级为 `student/markdowncollab.ashx` 的 HTTP 轮询/提交，恢复后自动追平；`App_Code/ChatServer/MarkdownOt.cs` 与 `js/md-ot.js` 提供客户端与服务端一致的 diff/transform/apply。组员光标使用 CodeMirror bookmark 仅显示名字与彩色竖线，标题编辑实时同步。
- **协作状态提示、本地草稿与只读保护**：协作页顶部状态条在未提交时明确显示「草稿已自动保存 · 尚未提交给老师」，保存成功后显示「已提交给老师（提交人）· 可继续修改」；`js/md-collab.js` 在 `localStorage` 持续保存本地草稿（刷新/断线后提示恢复，保存成功清除），中文输入法组合期间合并提交避免打断输入；教师给组内任一成员评分后全组自动进入只读状态，阻止继续编辑与提交。
- **协作保存与评分联动**：`student/markdowncollab.ashx` 校验学生 Cookie 与数据库小组名单后签发协作令牌；协作保存以房间最新共享文档为准，首次保存直接覆盖成员已有个人作品（已评则整组拦截），为组内每位成员写入 Works 作品与 MenuWorks 完成记录（全组每人算已完成）；服务端加短暂保存锁，组员同时保存时提示「已有组员正在保存，请稍候再试」；`App_Code/Common/CoopScore.cs` 把 `Mcategory=33` 且 `Mgroup=1` 的 Markdown 活动识别为小组协作，教师评分/取消评分同步全组作品。
- **Markdown 范例导入（半成品）**：`teacher/markdownadd.aspx(.cs)` 与 `teacher/markdownedit.aspx(.cs)` 新增「范例（半成品）」区域，可点选导入 `.md / .markdown / .txt` 文件（自动识别 UTF-8、限制 512KB）或直接粘贴/编辑 Markdown 半成品，随活动保存到 `Mission.Mcode`（复用迁移 1.9.4.26 已有列，内容上限 500KB；缺列时提示先执行迁移），支持编辑回显与清空；新增 `App_Code/Common/MarkdownTemplate.cs` 负责范例读写。个人写作学生没有历史作品时，`student/markdown.aspx(.cs)` 首次进入会自动以教师范例作为初始内容，已有作品则保留自己的作品，并在工具栏提供「导入范例」按钮（确认后可用半成品替换当前编辑区）；`MarkdownCollabHub` 在小组共享文档为空且组内无历史作品时自动以教师范例作为共享文档初始内容，协作模式不显示个人「导入范例」按钮。
- **Markdown 写作新增「仅预览模式」开关**：`teacher/markdownadd.aspx(.cs)` 与 `teacher/markdownedit.aspx(.cs)` 新增「仅预览模式」勾选项，配置存于 `Mission.Mexample` 的 `previewonly=1`（无需数据库迁移，由 `App_Code/Common/MarkdownActivityOptions.cs` 统一解析）；开启后 `student/markdown.aspx` 自动进入全预览模式，隐藏源码区并固定工具栏在预览区上方，仅可在预览区直接编辑和使用工具栏按钮，关闭按钮、监听切换与预览图标均不会退出预览，个人模式与小组协作模式均生效；关闭开关后学生恢复正常分栏编辑，已有内容不受影响。
- **在线 Office 活动编辑页界面与普通活动编辑页统一并接入富文本编辑器**：`vibeoffice/activityedit.aspx(.cs)` 改为使用 `teacher/Teach.master` 母版及 `course-content-add.css`、`missionedit.css` 样式，界面结构与 `teacher/missionedit.aspx` 一致（左侧导航、Hero 标题区、活动设置卡片、活动说明编辑器卡片、保存反馈区、底部操作栏）；保留原有标题、编辑器类型、界面主题、发布/协作开关、范例文件上传与范例锁定设置，活动说明改为与 `missionedit.aspx` 相同的 KindEditor / WangEditor / Vditor 三合一富文本编辑器（含 Markdown 导入确认、Vditor 粘贴选项和上传弹窗），原有富文本 HTML 正确回显，保存时通过 `syncContent()` 同步到 `editorContentPayload` 并按 HTML 存回 `Mission.Mcontent`，空标题等校验失败时显示反馈并保留编辑器内容；同时通过 `Form.Enctype` 为母版表单启用 `multipart/form-data`，保证上传/替换范例文件正常。
- **在线 Office 活动新增页界面与普通活动新增页统一并接入富文本编辑器**：`vibeoffice/activityadd.aspx(.cs)` 改为使用 `teacher/Teach.master` 母版及 `course-content-add.css`、`missionadd.css` 样式，界面结构与 `teacher/missionadd.aspx` 一致（左侧导航、顶部 Hero 标题区、活动设置卡片、活动说明编辑器卡片、底部操作栏）；活动说明由纯文本改为复用 KindEditor / WangEditor / Vditor 三合一富文本编辑器（含编辑器切换、Vditor 粘贴选项、图片/文件上传弹窗和 AI 教学助手面板），提交时通过 `syncContent()` 把编辑器 HTML 同步到 `editorContentPayload`，后端按富文本 HTML 保存到 `Mission.Mcontent`，校验失败时保留已编辑内容；`js/missionadd.js` 的 AI 接口地址改为优先读取 `window.__missionaddConfig.aiUrl`（由页面按应用根路径解析），使 `/vibeoffice/` 与 `/teacher/` 下均可正常使用，`teacher/missionadd.aspx` 同步补充该配置。
- **Word 范例锁定支持按颜色底纹限定可填写区域**：`vibeoffice/integration/word-lock.js` 在建立范例基线时识别带颜色底纹的文本（Word 高亮 `hl`，或字符底纹 `shd` 且填充色非 auto/白色）；只要范例中存在这类底纹文字（如 138.docx 中用黄色高亮标出的填空空白），范例锁定就自动切换为「只有带底纹的位置可以输入」：在无底纹的标题、说明、表格等位置输入/粘贴/选中输入都会被阻止并提示，在有底纹的空白位置输入或粘贴纯文本时会自动继承该底纹格式，原有底纹空白字符仍不可删除，自己新增的文字可删除；保存重开后仍保持底纹区域可写，顶部提示变为「范例锁定：仅可在有颜色底纹处补充文本」；范例没有任何文字底纹时保持原来的整篇正文/表格可补充规则；活动编辑页说明同步更新。
- **在线 Office（Word）新增「范例锁定」开关**：`vibeoffice/activityedit.aspx(.cs)` 在范例文件区域新增「范例锁定」勾选项，配置存入 `Mission.Mexample` 的 `lock=1`（与主题、协作参数共用，长度不超过字段上限，无需迁移）；仅文字处理（Word 文档）可开启，开启前必须先上传范例文件，非 Word 编辑器勾选会被拒绝；同时给编辑页表单补上 `enctype="multipart/form-data"`，确保范例文件能正常上传/替换。学生端 `vibeoffice/open.aspx(.cs)` 把 `tplLock` 传给外壳并显示「范例锁定：仅可补充文本」提示；新增 `vibeoffice/integration/word-lock.js` 在文字编辑器里按范例逐段建立基线：学生只能在正文和表格单元格里补充纯文本，选中范例文字后输入只追加不覆盖，不能删除或覆盖范例文字（自己新增的文本可逐字删除或选中删除），不能回车新增段落/换行/分页、不能修改缩进、不能设置字体/加粗/段落格式、不能插入表格/图片/链接等对象、不能新建/打开/替换文档，富文本粘贴和拖拽转为纯文本或阻止，输入法组合前自动折叠选区避免覆盖；保存后重新进入仍保持锁定，关闭开关后恢复正常编辑。
- **Markdown 新增「范例锁定」开关（学生只能补充纯文本内容）**：`teacher/markdownadd.aspx(.cs)` 与 `teacher/markdownedit.aspx(.cs)` 新增「范例锁定」勾选项，配置与仅预览模式一起存于 `Mission.Mexample`（`tpllock=1`，由 `MarkdownActivityOptions` 统一解析，开启时必须先填写范例）；学生端 `student/markdown.aspx(.cs)` 开启后自动固定在全预览模式，隐藏源码区、关闭按钮与导入范例，并隐藏除撤销/重做外的所有工具栏格式按钮；`js/md-preview-edit.js` 通过模板 DOM 骨架校验限制编辑：只能向范例补充纯文本，不能删除或覆盖范例文字、不能回车新建段落/元素、不能粘贴或拖入 HTML、不能输入或触发 Markdown 语法（输入的 `*`、`#`、`|` 等会转义为普通文本，模板内容中的链接/代码等受保护节点不可插入），删除自己新增的文本仍然允许，违规操作会被还原并弹出锁定提示；个人模式与小组协作模式均生效，协作下补充的文本通过 OT 实时同步；`js/md-collab.js` 在快照替换源码后立即刷新预览，避免协作加入时短暂显示旧内容。
- **Markdown 学生预览区直接编辑（个人与小组协作）**：`student/markdown.aspx` 新增 `js/md-preview-edit.js`，个人模式与小组协作模式的右侧 editormd 预览区均可直接编辑：可直接修改文字、回车分段、Ctrl+B 加粗等，编辑后的 DOM 会转回 Markdown 增量写回左侧源码；聚焦预览期间暂停 editormd 自动重渲染避免光标被重置，失焦时同步并恢复正常渲染，粘贴转为纯文本、点击链接不跳转；支持标题、段落、加粗/斜体/删除线、链接、图片、列表、引用、行内代码、代码块、表格、分隔线等往返转换。保存、刷新后保留、导入范例后预览仍可编辑。小组协作模式下预览编辑通过 OT 合并进共享文档，远端更新先合并尚未同步的本地预览修改再刷新预览，并按文本上下文恢复光标；协作加入校验、只读或评分锁定、断线只读时预览同步切换为不可编辑，`Ctrl+Z / Ctrl+Y` 仍只撤销/重做自己的内容。
- **预览区工具栏按钮生效**：光标或选区位于预览区时，点击 editormd 工具栏的加粗、斜体、标题 H1–H5、无序/有序列表、表格、链接、图片、撤销/重做等按钮，会直接作用于预览区当前选区并写回 Markdown 源码，同时保留预览区焦点与选区；插入链接/图片使用提示框输入地址并保持同段落文本，插入表格自动生成 2 列示例并选中表头；个人模式与小组协作模式均生效，小组协作下工具栏操作实时同步给组员且只撤销自己的操作；点击预览图标进入全预览模式时工具栏保持显示并固定在预览区上方，仍可继续使用格式化按钮，再次点击预览图标或关闭按钮可退出预览。
- **Markdown 表格显示与双模式编辑修复**：修正 `student/markdown.aspx` 中 editormd 预览表格默认 `display:block` 导致列宽被挤压、空白处无法点中单元格的问题，改为 `display:table;width:100%` 并为空单元格补充占位高度；在页面加载时修补 marked 0.x 解析表格最后一行末尾空单元格丢列的缺陷；修复 `markdown/plugins/table-dialog/table-dialog.js` 源码模式表格对话框插入时缺少空行及与段落粘连的问题；`js/md-preview-edit.js` 预览模式插入表格不再在中间塞入多余空段落（仅文末保留光标占位），并让源码模式无序/有序列表按钮作用于整行而非仅光标处；编辑模式与全预览模式下加粗、斜体、H1–H5、列表、链接、图片、表格、撤销/重做及空单元格点击输入均已回归验证。
- **协作模式撤销/重做只撤自己的内容**：`js/md-collab.js` 接管协作页撤销/重做（Ctrl+Z、Ctrl+Y、Ctrl+Shift+Z 及 editormd 工具栏撤销/重做），不再使用 CodeMirror 共享本地历史。改为每个学生维护自己的本地编辑历史：记录自己的每次编辑（连续输入在 800ms 内且中间无其他操作时合并为一步），并把每次自己/远端/撤销/重做变更写入有序操作日志；执行撤销或重做时先把该条历史操作按操作日志逐条做 OT 变换到当前文档坐标，再作为新的本地 OT 操作广播给服务端，因此只移除/恢复自己的内容，同时保留组员的远端编辑且最终收敛。远端操作与撤销/重做操作不再进入自己的可撤销栈；初始化、快照重同步、草稿恢复及刷新重新加入时清空撤销/重做历史和 CodeMirror 原生历史，避免刷新后 Ctrl+Z 回退旧内容；历史与操作日志做容量裁剪，超长会话不会无限增长。

### 问题修复
- **已学学案「已提交未评分」标记修正**：`student/myinfo.aspx.cs` 与 `student/mylesson.aspx.cs` 中，已提交但未评分的活动不再在进度/学分色块里显示 `0` 或等第 `O`，统一改为与未提交相同的「—」标记，同时保留「已提交未评分」原来的绿色背景；其中作品类按 `Wscore=0` 判定未评分，数据收集按 `QfData.Dscore=-1` 判定未评分（`Dscore=0` 仍按已评 F 等第显示）；`myinfo` 显分/等第开关开启时均如此，未提交仍为灰色「—」，已完成但无提交内容同样显示「—」并保留绿色。

### 涉及文件
- 英文词库：`sql/upgrade/18-english-wordbank.sql`、`App_Code/Common/TypeEnglishLevels.cs`、`teacher/typeenglish.aspx(.cs)`、`teacher/typeenglishapi.ashx`、`teacher/typerset.aspx`、`teacher/typersetapi.ashx`、`teacher/typer.aspx`、`teacher/typechinese.aspx`、`student/FingerBankHandler.ashx`、`student/myfinger.aspx`、`js/Finger.js`
- 后端：`App_Code/ChatServer/MarkdownOt.cs`、`MarkdownCollabHub.cs`、`MarkdownCollabSave.cs`、`App_Code/ChatServer/ChatServer.cs`、`App_Code/Common/CoopScore.cs`、`App_Code/Common/MarkdownTemplate.cs`、`student/myinfo.aspx.cs`、`student/mylesson.aspx.cs`
- 接口与页面：`student/markdowncollab.ashx`、`student/markdown.aspx(.cs)`、`teacher/markdownadd.aspx(.cs)`、`teacher/markdownedit.aspx(.cs)`
- 前端脚本与配置：`js/md-ot.js`、`js/md-collab.js`、`js/md-preview-edit.js`、`markdown/coop/web.config`、`markdown/plugins/table-dialog/table-dialog.js`
- 在线 Office：`vibeoffice/activityedit.aspx(.cs)`、`vibeoffice/open.aspx(.cs)`、`vibeoffice/integration/word-lock.js`、`vibeoffice/integration/shell.css`
- 测试：`Tests/CommonLogicTests/ChatServer/MarkdownOtTests.cs`、`Tests/CommonLogicTests/CommonLogicTests.csproj`、`Tests/unit/md-ot.test.js`

## 2026-12-19

### 新功能
- **在线 Office 小组协作**：`vibeoffice/activityedit.aspx` 新增「协作文档（小组共用一份）」开关，按活动记在 `Mission.Mexample` 的 `coop=1`；`Mexample` 只有 `nvarchar(50)`，因此编辑器类型改存 `Mfiletype`，地址参数里不再带 `app`。开启后同组学生共用 `_g{组号}.{扩展名}`，版本号写在 `_g{组号}.meta.json`，全组每人都生成 Works 作品记录，教师按组评分后同组同分（`App_Code/Common/CoopScore.cs`，覆盖 `workcheck`、`circleshow`、`workshow`、`worknoscore`、`start` 各评分入口）；未分组学生进入活动时给出提示。活动编辑页同时提供「查看全班协作情况」入口。
- **保存冲突处理与三方合并**：协作保存携带 `baseVersion` 做乐观锁校验，冲突时弹出对话框可选「载入最新版」「合并我的改动」「仍然覆盖」（覆盖需二次确认）。表格文档由 `App_Code/Common/CoopMerge.cs` 用 NPOI 做三方合并，合并值、样式、行高、列宽与合并区域，重叠坐标默认保留组员版本，可勾选「重叠处用我的版本」（`prefer=client`）；每次覆盖保存前自动留历史快照并只保留最近 10 版，不支持合并的格式给出明确提示。
- **在线位置感知与教师观察**：新增 `vibeoffice/api/presence.aspx` 与 `integration/collab.js`，学生端成员条显示同组在线成员与所在位置（表格用彩框标出组员单元格），同一坐标出现多人时给软提示；教师 `vibeoffice/coopview.aspx` 按小组查看全班在线情况，并可把某个学生暂时下线（5 分钟，学生端提示「你已被老师暂时下线」）。
- **组文件历史版本与回滚**：新增 `vibeoffice/coophistory.aspx` 与 `vibeoffice/api/history.aspx`，按版本列出组文件的历史快照，可下载、回滚（回滚本身也生成新版本，不覆盖历史），教师可「重置为范例 / 重置为空白」。
- **评分快照**：教师评分时把当时的组文件冻结为 `_g{组号}.score.v{版本}.{扩展名}`，评阅预览（`workcheck` / `circleshow` 的 `score=1` 入口）优先读评分快照，学生评分后再保存也不会改变已评阅的内容。
- **组长区间分工（D2）**：表格协作活动里组长在协作条点「分工」，为每位组员（含自己）填写负责的单元格区域（如 `A1:C10`、`Sheet1!A1:C10`，多个用逗号分隔，留空不限制），保存在活动目录 `_g{组号}.assign.json`，仅组长可写；组员端协作条自动刷新显示「我的分工」。保存时由 `App_Code/Common/CoopAssign.cs` + `CoopMerge.TryMergeAssigned` 只接受本人区域内的改动（单元格值/样式、行高、列宽、合并区域），区域外保留组员最新内容并忽略，区域内改动自动合入最新版本，不弹冲突框；区域外有改动或服务器已有新版本时保存后自动载入最新版并提示忽略位置与分工区域。组长可随时修改或「清除分工」，清除后恢复原有合并/冲突保存流程。
- **本地草稿、多标签互锁与断线提示（D5）**：协作学生在有未保存修改时每 8 秒把当前文档导出为本地草稿存入 `localStorage`（超过 2.5MB 跳过），重新进入时提示「检测到本地草稿」可选择恢复或丢弃，保存成功后自动清除；同一学生在多个标签页打开同一文档时按 `voTabs` 心跳选出唯一编辑权，先打开的那页继续编辑，后打开的页进入暂停保存（保存按钮显示暂停态，点击给出明确提示），点提示条上的「在此页接管编辑」可转移编辑权，原标签页 3 秒内自动降为暂停保存，交回前先把未保存改动留一份草稿；断线时立即暂存草稿并提示「网络已断开，修改会暂存在本页」，恢复网络后提示可继续保存并在 4 秒后自动收起。以上仅对协作编辑的学生生效，教师预览与普通活动不受影响。
- **自适应心跳与版本缓存（D4）**：协作在线心跳由固定 1 秒改为自适应——选区变化或有未保存修改时保持 1 秒，空闲 8 秒后降为 2 秒、空闲 25 秒后降为 3 秒，位置变化、保存成功（`vo:saved`）、页面重新可见时仍立即补发一次，8 秒在线 TTL 内不会掉线；`presence.aspx` 读取组文件版本 meta 改为经 `CoopVersionCache` 按 meta 路径缓存 2 秒，同组多人同时在线时读盘次数不再随人数线性增长，保存 / 历史版本重置 / 回滚写入 meta 后立即失效保证版本提示及时；教师可访问 `presence.aspx?lid=活动&stats=1` 查看当前在线人数与缓存命中/读盘统计。
- **演示协作文档自动合并**：演示活动（pptx）保存遇到组员已更新时，冲突对话框同样提供「合并我的改动」：后端 `CoopPptxMerge` 以 base 版本为基准按幻灯片序列做三方合并——双方各自新增/删除/修改不同页都能合并（同一位置都新增时组员页在前、我的页在后）；同一页被双方修改时先尝试页内形状级合并（例如一人改标题、另一人改副标题），改到不同形状则都保留；页内形状或整页冲突时默认保留组员版本并提示重叠页码（如「第1页「…」」），勾选「两人都改过的页面用我的版本」则采用我的版本；合并时按需把客户端新增或替换的页及其图片/音视频等媒体资源复制进服务器包，并重排 `presentation.xml` 的页序、页 ID 与关系，保留服务器样式与母版；若合并内容包含图表、备注、内部页链接等复杂对象则拒绝自动合并并提示选择载入最新版或仍然覆盖。演示合并结果原地载入，载入完成后弹出合并结果提示。
- **文字处理协作文档自动合并**：文字处理活动（docx）保存遇到组员已更新时，冲突对话框同样提供「合并我的改动」：后端 `CoopDocxMerge` 以 base 版本为基准按正文块（段落 / 表格）做三方合并——两人改不同段落或各自新增段落时两边内容都保留（同一位置都新增时组员内容在前、我的内容在后）；两人改同一段落时默认保留组员版本并提示重叠位置（如「第1段「…」」），勾选「两人都改过的段落用我的版本」则采用我的版本；合并只改 `word/document.xml`，其余 zip 条目原样保留；若合并内容含图片、链接等依赖关系对象则拒绝自动合并并提示选择载入最新版或仍然覆盖。文字处理合并结果原地载入，并在载入完成后弹出合并结果提示；表格与演示的原有行为保持不变。
- **教师个人账号登录日志（v1）**：教师登录时记录日期、时间、IP、登录结果（成功/失败及失败原因）、设备/浏览器信息；教师端与管理端退出登录时回填退出时间与在线时长。教师信息中心 [teacher/infomation.aspx](teacher/infomation.aspx) 新增「账号登录日志」卡片，仅展示本人最近 20 条记录，并按日期、时间、IP 地址、登录结果、设备/浏览器、退出时间、时长分列展示，当前登录行高亮标记为「本次」；只记录日志所需信息，不保存密码、Cookie 或 Session 令牌，写日志失败不影响正常登录。系统设置页 [manager/setting.aspx](manager/setting.aspx) 同时新增「登录日志」按钮，跳转到 `manager/login_log.aspx` 分页查看当前管理员本人账号的登录记录（与教师日志共用同一张表，只查询不修改）。
- **Markdown 写作独立为课堂内容入口**：`teacher/pixeladd.aspx` 不再提供「Markdown写作」自定义类型，改在 `teacher/courseshow.aspx` 的「Html网页」后面新增「Markdown写作」卡片；新增专属 `teacher/markdownadd.aspx` / `teacher/markdownedit.aspx`，默认使用 Vditor 编辑器（仍可切换到 WangEditor/KindEditor），标题与主题说明均为必填，保存后直接返回 `courseshow.aspx` 课程内容页。活动仍以 `Mcategory=33`、`Ltype=33`、`Mfiletype=markdown` 保存，已有 Markdown 活动无需迁移，可通过课程内容页编辑链接或 `pixelshow.aspx` 编辑按钮继续编辑；同时修复编辑器切换后 KindEditor 在表单提交时覆盖 Vditor/WangEditor 内容的问题。
- **打字设置按教师个人生效与自定义课删除归属**：`TypeGradeLevel` 改为按「教师 + 年级」存储，教师修改打字开放级别只影响自己，同一教师所教同一年级的所有班级共用一份设置；学生端中文文章与拼音词语根据班级对应任教教师读取配置，其他教师互不影响。教师新增的文章/词语课程仍对所有教师共用；`Typer` 增加 `Towner`、`Chinese` 增加 `Nowner` 记录创建教师，页面仅在本人添加的课上显示删除按钮，接口也只允许创建教师本人删除，内置课与其他教师的课不可删除；内置级别不再显示删除入口，自定义级别内存在内置课或其他教师课程时也不能删除，避免误删共享内容。

### 问题修复
- **表格合并后字体变成 220**：`CoopMerge.CloneStyle` 复制字体时把 NPOI 的 `FontHeight`（单位为 twips，11 号字读出来是 220）直接赋给目标字体，被当成 220 号字写进 xlsx，导致点「合并我的改动」刷新后自己的单元格字号变成 220；现改用 `FontHeightInPoints` 按磅复制字号，下划线为 `None` 时不再赋值（避免写出无效的 `<u val="5"/>` 给合并单元格凭空加下划线）。
- **在线 Office 界面去除第三方品牌字样**：页头活动标签改为「文字处理 / 电子表格 / 演示文稿」；编辑器启动页、标题栏、菜单、对话框、提示语、欢迎示例文档、manifest 与 8 个语言字典中的 `Lectern`、`Ledger`、`Quire` 字样统一删除（字典键与翻译值同步替换，保留原有通用文案），同步清理删除后残留的多余空格与孤立标点；内部目录、URL 参数、代码标识、注释、许可证页与拼写词典保持不变，不影响文档读写与协作功能。
- **打字课程课号上限放宽到 999**：内置「语文园地·日积月累」课程使用 `101～107` 课号，原有 `1～99` 校验导致编辑或启用这些课时整批保存报「课号越界」；现将文章打字与词语打字课程编辑页及对应接口的课号范围统一放宽为 `1～999`，保留原课号不动历史数据，新增课自动编号超过 99 也能正常保存。
- **打字设置支持自由勾选全部级别**：`teacher/typerset.aspx` 的级别卡片改为按题库 `TypeTyperLevel` 动态展示全部级别（不再写死每级只显示 3 个），可任意勾选/取消并即时保存；仍保留本年级上下册 + 经典短文的「默认推荐」标记与默认开放逻辑，修复原固定列表遗漏自定义级别的问题。
- **拼音打字页顶部「正确」和「速度」不变化**：`js/Chinese.js` 之前只累计正确字数用于保存，没有回写顶部统计及旧版 `oldspd` 元素，导致 `student/mychinese.aspx` 右上角「正确（词）」「速度」一直显示 0；现每打完一个正确词语更新正确词数，并按「本段正确字数 × 60 ÷ 本段秒数」实时刷新速度（字/分），同时保留原有 20 秒分段保存逻辑。
- **添加打字活动时活动说明留空无法保存**：`teacher/typingadd.aspx(.cs)` 原先把活动说明作为必填校验，说明为空时提示并停留在当前页；现将活动说明改为选填（标题标注“活动说明（选填）”），留空时仍可正常添加打字活动并跳转回学案页面。
- **打字活动页所有题型排版紧凑化**：`student/typing.aspx` 对英文单词、英文短文、中文词语、中文短文统一缩小显示区与输入框高度，移除输入框下方的操作提示文字，空消息区不占高度并收紧与手势键盘区域的上间距；所有题型（含中英文短文）显示区文字/当前字光标与输入框文字光标统一水平居中显示。
- **英文指法页增加记录倒计时提示**：`student/myfinger.aspx` 顶部新增「距记录倒计时」统计与记录规则提示条，实时显示距离下次每满 1 分钟结算还剩多少秒、当前已打字母数，并说明需满 1 分钟或累计 50 个字母、正确率 ≥80% 才会记录成绩，避免学生不清楚要练多久/打多少。
- **打字页本次成绩统计位置调整**：`student/myfinger.aspx` 与 `student/mychinese.aspx` 的本次成绩统计区（正确数、速度、正确率/拼音提示、单词数/累计苹果，以及英文指法的倒计时和记录提示）移到「选择级别」「选择词库」下方展示；同时移除两页输入法操作提示文字，并将「本次成绩 · 详细」「本次成绩 · 苹果」折叠区分别移到「英文英雄榜」「暂停」按钮所在行下方，原有实时统计与交互逻辑保持不变。两页「键盘显示 / 手势键盘 / 经典键盘」切换行移到键盘区域下方；英文指法页打字区改为与拼音页一致的紧凑排版（中文释义提示在上、英文单词在中、输入框在下），并移除输入框与键盘之间的多余空白（空消息区不占位、卡片底部间距收紧）。中文文章页 `student/mytype.aspx` 同步移除上方长操作提示文字，并将「键盘显示 / 手势键盘 / 经典键盘」切换行移到键盘区域下方，同时收起打字句子/蓝色区域与键盘之间的空白（空消息区不占位、主卡片底部间距收紧）。

### 升级增强
- 新增迁移 `1.9.4.52`：英文词库跟打结构，新增 `TypeEnglishLevel`、`TypeEnglishList`、`TypeEnglishWord`、`TypeEnglishGradeLevel` 四张表及索引，并内置 4 个英文级别（小学英语 / 中考英语 / 高考英语 / 编程英语）；脚本带存在性判断可重复执行，不修改原有 `English` 随机字典表与 `en.aspx` 导入功能。
- 新增迁移 `1.9.4.50`：创建 `TeacherLoginLog` 表及 `(Hid, LoginTime DESC)`、`LoginTime DESC` 索引，用于保存教师账号登录日志；脚本带存在性判断可重复执行，兼容新装与老库升级，未执行迁移时按现有待迁移检测提示前往升级页。
- 新增迁移 `1.9.4.51`：`TypeGradeLevel` 增加 `TgHid` 并把主键改为 `(TgHid, TgGrade)`，原按年级的全局配置自动复制给当前任教该年级的教师（旧 `TgHid=0` 行清理）；`Typer` 增加 `Towner`、`Chinese` 增加 `Nowner` 记录创建教师（历史自建课归属为 0，视为共享内容不可删除）；脚本可重复执行。

### 涉及文件
- 活动与进入：`vibeoffice/activityedit.aspx(.cs)`、`vibeoffice/open.aspx(.cs)`、`vibeoffice/integration/shell.js`、`shell.css`、`collab.js`、`collab.css`
- 编辑器文案：`vibeoffice/app/index.html`、`manifest.webmanifest`、各编辑器 `index.html` 与 `js/*.js`、`common/i18n/*.json`
- 接口：`vibeoffice/api/save.aspx.cs`、`api/file.aspx.cs`、`api/presence.aspx(.cs)`、`api/history.aspx(.cs)`、`api/assign.aspx(.cs)`
- 协作页面：`vibeoffice/coopview.aspx(.cs)`、`coopview.css`、`vibeoffice/coophistory.aspx(.cs)`、`coophistory.css`
- 公共逻辑：`App_Code/Common/CoopMerge.cs`、`CoopDocxMerge.cs`、`CoopPptxMerge.cs`、`CoopHistory.cs`、`CoopScore.cs`、`CoopAssign.cs`、`CoopVersionCache.cs`
- 教师评分：`teacher/workcheck.aspx.cs`、`circleshow.aspx.cs`、`workshow.aspx.cs`、`worknoscore.aspx.cs`、`start.aspx.cs`
- 登录日志：`teacher/index.aspx.cs`、`teacher/logout.aspx.cs`、`teacher/infomation.aspx(.cs)`、`manager/index.aspx.cs`、`manager/Manage.master.cs`、`manager/setting.aspx`、`manager/login_log.aspx(.cs)`、`App_Code/Model|Dal|Bll/TeacherLoginLog.cs`、`sql/upgrade/16-teacher-login-log.sql`、`App_Code/Utility/DbMigration.cs`
- Markdown 写作：`teacher/pixeladd.aspx`、`teacher/courseshow.aspx(.cs)`、`css/theme/teacher/courseshow.css`、`teacher/markdownadd.aspx(.cs)`、`teacher/markdownedit.aspx(.cs)`、`teacher/pixelshow.aspx.cs`、`js/pixeladd.js`、`js/pixeledit.js`
- 打字课程：`teacher/typer.aspx`、`teacher/typercourse.ashx`、`teacher/typechinese.aspx`、`teacher/typechineseapi.ashx`、`teacher/typerset.aspx`、`teacher/typersetapi.ashx`、`student/mytype.aspx.cs`、`student/mychinese.aspx(.cs)`、`student/myfinger.aspx`、`js/Chinese.js`、`js/Finger.js`、`App_Code/Common/TypeLevels.cs`、`App_Code/Dal|Bll/TypeGradeLevel.cs`、`sql/upgrade/17-typing-owner-levels.sql`

## 2026-12-18

### 新功能
- **课堂测验新增「显示答案」开关**：`webform/preview.aspx` 教师/模拟学生视图的「题目乱序 / 选项乱序」右侧新增「显示答案」开关，设置与乱序一起保存在试卷 `Eorder` JSON（`sa` 键）中。勾选时学生交卷后照常显示逐题对错、「你的答案」「正确答案」与得分；不勾选时只显示总分、正确题数、正确率，题目详情提示「本次测验不显示答案与题目详情」；已提交且已订正的页面也不再自动标出正确答案。
- **在线 Office 学案活动（在线Office）**：新增活动类型 `45`，由 `vibeoffice/` 承载 VibeOffice 三个纯静态编辑器（文字 `quire` / 表格 `ledger` / 演示 `lectern`）。教师在学案显示页点「在线Office」创建活动（标题、编辑器类型、界面主题、范例文件、活动说明、是否发布），学生在学案里整页进入编辑器，提供保存、重新载入、活动说明、返回学案、下载原件；文件按平台作业目录结构存放于 `vibeoffice/data/{学年}/{年级}/{班级}/{课程}/{活动}/{学号}.{扩展名}`，`data` 目录做目录级封禁，读写统一走 `vibeoffice/api/file.aspx` 与 `api/save.aspx`。
- **学生保存不再自动打分**：保存只记「已提交」（`Works.Wpass=1`、`Wscore=0`），分数由教师在 `teacher/workcheck.aspx` 或 `teacher/circleshow.aspx` 评；教师已打的分不会被学生再次保存覆盖。
- **教师在线预览 Office 作品**：`teacher/workcheck.aspx` 点学生名、`teacher/circleshow.aspx` 作品预览区均直接以只读编辑器打开该学生文档，并提供「下载原件」；非该类作品保持原有下载/预览方式。
- **活动界面主题**：`vibeoffice/activityedit.aspx` 可选经典 / 纸张 / 纸张2016（默认纸张2016），按活动存于 `Mission.Mexample` 的 `look` 参数，进入活动时写入 `vibeoffice.look`，由编辑器首屏直接应用。
- **活动范例文件**：`vibeoffice/activityedit.aspx` 可上传/替换范例（格式需与编辑器类型匹配，≤20MB），学生尚无作品时先打开范例，点「重新载入」恢复范例。

### 问题修复
- **学生页面误显示模拟学生工具**：`webform/preview.aspx.cs` 原先只要浏览器存在教师登录 Cookie 就把页面判定为教师视图，教师账号登录后刷新学生页面会出现「题目乱序 / 选项乱序 / 显示答案 / 查看统计」；现改为仅当前学生会话为模拟学生（`Sid<0`，由 `teacher/start.aspx` 的「模拟学生」入口产生）时才显示这些工具，真实学生页面不再受同浏览器教师登录状态影响。
- **在线 Office 作品读取 404**：保存按学生学年/年级/班级建目录、读取却按作品记录拼路径，口径不一致导致报「读取上次保存的文档失败：HTTP 404」；现学生按自身 Cookie 定位，教师按作品记录定位并在记录缺失时沿目录结构兜底，同时保留旧扁平目录兼容。
- **在线 Office 保存按钮点击无反应**：教师预览模式下按钮被置为 `disabled`，浏览器不触发事件；改为可点击并给出明确提示，保存链路的异常也全部可见（编辑器未就绪、读取/写入失败均显示原因）。
- **试卷指派提示文案对齐 30 下限**：`examext/xexpand/exam/xexamassignui.htm` 的帮助文字与输入占位符由「默认值 40」改为「默认值 30」。

### 涉及文件
- 学生测验页：`webform/preview.aspx`、`webform/preview.aspx.cs`、`webform/preview.js`
- 在线 Office 新增：`vibeoffice/`（`open.aspx(.cs)`、`activityadd.aspx(.cs)`、`activityedit.aspx(.cs)`、`api/file.aspx(.cs)`、`api/save.aspx(.cs)`、`integration/shell.js|shell.css|admin.css`、`web.config`、`data/web.config`、`app/` 静态编辑器）
- 活动接入：`App_Code/Bll/Courses.cs`、`student/Scm.master.cs`、`student/program.aspx.cs`、`student/mylesson.aspx.cs`、`teacher/courseshow.aspx(.cs)`
- 教师预览：`teacher/workcheck.aspx.cs`、`teacher/circleshow.aspx.cs`
- 工程配置：`.gitignore`

## 2026-12-17

### 新功能
- **试卷管理仅显示本人试卷**：`examext` 的「试卷管理」列表不再附带公开试卷，只列 `excreator=当前教师` 的试卷（管理员仍可看全部），避免在他人试卷上误操作。
- **交卷后是否显示答案**：新增试卷开关，按试卷保存到 `xztexam.exshowanswer`（默认 1）。关闭时服务端只回传题号、不下发对错与正确答案，学生交卷后仅看到成绩摘要并提示「本次不显示答案」，避免从接口抓取答案。
- **允许回看答卷**：新增试卷开关 `xztexam.exreview`（默认 0）。开启后，学生在「在线测试」列表的考试名称后可见「看答题」，点击直接打开该试卷并回填本人已保存的作答、标记对错、显示参考答案，效果与交卷后一致；回看接口校验开关与本人提交记录，只读不回写、不做最低正确率拦截。
- **记准确率同样按分值加权**：学生交卷与回看时的准确率统一按「得分 ÷ 满分 × 100」显示，与「计分」模式及服务端 `testcj`、最低准确率门槛、数据浏览统计保持一致；「正确题数」仍单独统计。
- **模拟学生不参与课前检查**：课前检查开启时，模拟学生从 `index.aspx`、学案页、学生页进入均直接放行；`sub.aspx` 对模拟学生立即返回原页或首页，不渲染检查表，真实学生仍需先完成检查。
- **试卷指派最低提交准确率由 40 调整为 30**：指派界面默认值与校验范围改为 `[30，85]`，服务端判分与展示口径同步下限为 30（优秀准确率 80–98 不变）；随机练习的 50 下限不变。
- **用语调整**：`student/typing.aspx` 及其专用脚本中的「成绩」统一改为「数据」；`teacher/courseshow.aspx` 的「添加测验 / 课堂测验」改为「添加小练 / 课堂小练」，栏目列表类型标签显示为「小练」。

### 问题修复
- **试卷开关刷新后状态错位**：`exshowanswer`、`exreview` 为 `bit` 类型，读取时 `ToString()` 得到 `True/False`，与前端 `1/0` 判断不一致，导致刷新后勾选状态与保存值不符、关闭显示答案不生效、「看答题」不出现；现统一用 `Convert.ToBoolean` 转换后再输出。
- **「看答题」点击无反应**：已提交且不允许重做的试卷在列表中打开格显示为 ✓，没有可点击的打开元素，原先模拟点击该元素的实现失效；现把打开试卷流程抽为共用函数，点「看答题」直接以回看模式打开。

### 升级增强
- 新增迁移 `1.9.4.49`：`xztexam` 增加 `exshowanswer`（默认 1，保持历史行为）与 `exreview`（默认 0）；未执行迁移时保存返回缺字段提示，在线测试列表按不允许回看处理，不影响原有判分。

### 涉及文件
- 考试扩展：`examext/index.js`、`examext/xexpand/exam/xexameditui.htm`、`examloadlist.ashx`、`examloadthis.ashx`、`examshowmodesave.ashx`
- 学生作答：`examext/xexpand/stexam/stexamloadlist.ashx`、`stexamloadthis.ashx`、`stexamsubmit.ashx`
- 模拟学生与课前检查：`index.aspx.cs`、`sub.aspx.cs`、`student/Scm.master.cs`、`student/Stud.master.cs`
- 用语与界面：`student/typing.aspx(.cs)`、`js/typing.js`、`teacher/courseshow.aspx(.cs)`
- 数据库迁移：`App_Code/Utility/DbMigration.cs`、`App_Code/Utility/UpdateGrade.cs`

## 2026-12-16

### 新功能
- **题库在教师之间共享**：`exam/question/banklist.aspx` 不再只列当前教师创建的题库，改为列出全部启用题库（含其他教师创建的）及其已用单元，教师可直接查看题目、用于组卷并维护；题库卡片显示创建者（自己显示「我」），编辑与删除对所有教师开放，`UpdateBy` 记录最后修改人，`examext` 的「新增试卷/打开试卷」选题库下拉同样可取用其他教师的题库。
- **试卷结果展示方式可切换**：`examext` 打开试卷后的编辑页在试卷标题右侧新增「学生结果展示」下拉（记准确率 / 计分），按试卷保存到 `xztexam.exshowmode`；学生交卷后的批改提示与「数据浏览」成绩列按设置显示「得分 X 分（满分 Y）」或「正确率 X %」，未达最低正确率的提示文案同步切换，避免同一份试卷在学生端显示口径不一致。
- **试卷支持逐题分值**：`examext` 编辑页新增「本题分值」工具条——点题号后输入分值并「应用到当前题」，按住 `Ctrl` 可多选题目后批量设置同一分值，也可「全部均分」把每题设为 `100/题数`；界面实时显示已设置题数与合计分值，并提供操作提示。判分改为得分=Σ(每题分值×该题得分比例)、满分=各题分值合计、正确率=得分/满分×100；未设置分值的题不计分，整卷均未设置时按每题等权兜底，保证历史试卷仍可正常判分。最低正确率门槛与成绩分析仍按正确率口径，成绩表新增实得分与满分，便于按分值展示。

### 升级增强
- 新增迁移 `1.9.4.47`：`xztexam` 增加 `exshowmode`（0=记准确率，1=计分，默认 0 保持历史行为）；未执行迁移时相关接口返回明确提示，不影响原有判分。
- 新增迁移 `1.9.4.48`：`xztexam` 增加 `exquscore`（逐题分值 JSON），`xztstscore` 增加 `testscore`/`testfull`（实得分与满分，可空）；老库升级后旧成绩仍按正确率展示，新成绩同时记录加权得分。

### 涉及文件
- 教师题库：`exam/question/banklist.aspx(.cs)`、`App_Code/Dal/ExamData.cs`
- 考卷编辑：`examext/index.js`、`examext/xexpand/exam/xexameditui.htm`、`examloadthis.ashx`、`examshowmodesave.ashx`（新增）、`examquscoresave.ashx`（新增）
- 学生作答与成绩：`examext/xexpand/stexam/stexamloadthis.ashx`、`stexamsubmit.ashx`、`stexamstscore.ashx`
- 数据库迁移：`App_Code/Utility/DbMigration.cs`、`App_Code/Utility/UpdateGrade.cs`

## 2026-12-15

### 新功能
- **功能更新说明（Markdown + 离线 HTML 版）**：新增 `docs/updates/2026-12-13/本次更新说明.md` 与 20 张页面截图，按功能记录操作路径、界面变化与使用要点；同时生成单文件 `本次更新说明.html`，截图全部以 base64 内嵌，带粘性目录、速览卡片、图片灯箱放大与打印样式，双击即可离线浏览，不依赖图片目录或外网资源。
- **mmake 图形化编程升级到 fix/mmake4**：整体替换 `mmake/` 站点文件（`index.html`、`css/style.css`、`js/` 与 Blockly 运行库，新增 `js/siot-config.js`、`js/ml5.js`、`js/examples-grade8.js` 与 `assets/` 板卡图），带来工具栏与右侧面板改版、掌控 IOT 接入、八年级官方示例、ML5 图像识别与模拟电路/3D 主板增强；平台定制全部保留：`host-bridge` 在线保存/查看学案/返回学案/只读遮罩、`<!--MMAKE-CFG-->` 配置注入点、只读预览不写本地缓存、串口不可用原因提示、按账号+学案隔离本地缓存、服务端讯飞凭据优先、湘科版教材示例、`mmakeThumb` 类名去冲突。`test/`、`tools/`、`docs/` 等开发目录未部署到站点。

### 问题修复
- **作品批阅「学号排序」点击无反应**：`teacher/workcheck.aspx` 的排序切换只刷新普通作品区，`ShowDoneWorks()` 在活动为「数据收集表」时直接返回，导致收集表列表完全不重绑；现改为收集表模式重新渲染 `ShowQfWorks()`，并按排序项整理提交（时间=`Did`、学号按数值、IP、小组），「投票排序」在收集表中退化为学号排序。普通作品的学号排序同时由字符串比较改为 `TRY_CAST(Wnum AS BIGINT)` 数值比较，避免「10」排在「9」之前。
- **未签到缺席备注弹窗保存后不关闭**：上课页未签到名单点击学生姓名弹出的 `teacher/notsign.aspx`，保存成功后原先只尝试回调 `window.parent` 的通知函数，在 `window.open` 打开的独立窗口里永远不生效，导致窗口停在原地、教师看不到结果；现改为新增或修改成功后自动关闭弹窗，并调用上课页 `myrefresh()` 刷新未签到名单与备注悬停提示。弹窗尺寸由 400×300 调整为 460×640 并居中显示，避免原因列表撑高后「确定」按钮被挤出可视区；同时补上窗口标题「缺席备注」。
- **还原被误提交的本地开发配置**：上一次提交把 `web.config` 的本地 LocalDB 连接串、`App_Data/AspNetRuntimeTemp` 临时编译目录，以及 `website.xml` 的 `WorkIpLimit=False` 写进了仓库，标准部署会拿到本机路径而非通用连接串；本次恢复为仓库通用的 `127.0.0.1` 连接串与 `WorkIpLimit=True`，并补回被覆盖的静态资源 MIME 类型（`.glb`、`.gltf`、`.stl`、`.wasm`、`.mjs`、`.whl`）与环节评价控件注册（`GaugeSetup`、`GaugePanel`），避免 3D 作品预览和环节评价页面在标准部署下失效。

### 涉及文件
- 教师端上课页：`teacher/start.aspx`、`teacher/notsign.aspx`、`teacher/notsign.aspx.cs`
- 教师端作品批阅：`teacher/workcheck.aspx.cs`、`App_Code/Dal/Works.cs`
- 图形化编程：`mmake/`（`index.html`、`css/style.css`、`js/*`、`vendor/blockly/*`、`assets/`、`host-bridge.js`、`host-bridge.css`）
- 配置：`web.config`、`website.xml`
- 更新说明：`docs/updates/2026-12-13/本次更新说明.md`、`本次更新说明.html` 及 `images/` 截图（含新增图 14–20）

## 2026-12-13

### 新功能
- **学生导航改名 + 新增「已学学案」页**：学生顶栏与移动菜单的「我的学案」改为「学习首页」；新增 `student/mylesson.aspx`，按课堂活动逐行列出本学期已完成学案（学案名称按学案合并单元格 / 课堂内容 / 查看 / 学分），「查看」直达对应活动页（按 `Ltype` 映射，数据收集走 `qfshow.aspx`），「学分」用色块显示（灰=未提交、绿=已提交未评分、蓝=已评分、紫=收藏或数据收集满分，与「学习首页」学习进度同口径）；新增 `Dal/Bll.Courses.GetActivities`。
- **「最新表现评语」改为最近五条单项明细**：`student/myinfo.aspx` 右下角改为按时间倒序显示最近 5 条**评语单项**（数据源 `SigninScore`，每条一行：评语单项、该项分值、日期 MM-dd、时间 HH:mm）；`SigninScore` 无数据时回退签到表合并评语。`Dal/Bll.Signin.GetLatestAttitudeNotes` 同步调整。导入类评语（来源=导入）只显示导入表的评语名称，无名称时统一显示「老师统一评价」。
- **学习通知（教师发布 / 学生自动弹窗 / 已读统计 / 撤回）**：上课页「列间距」旁新增「发布通知」按钮，勾选学生后可弹窗输入通知内容（500 字以内）发给对应学生；发送结果与「通知记录」可查看每人已读情况、展开未读名单，并支持**无条件撤回**（已读的也可撤回，学生端不再显示）。学生顶栏与移动菜单新增「学习通知」入口（`student/mynotice.aspx`），有未读时显示右上角实心红点，每 30 秒轮询一次；**学生停留在任意学生页面时，新通知会自动弹窗显示教师姓名、日期、时间与完整内容，必须点击「知道了」才能关闭并标记已读**；通知页每 30 秒自动刷新，同样自动弹出未读通知并逐条确认。涉及 `App_Code/Model/Notice.cs`、`NoticeTarget.cs`、`App_Code/Dal/Notice.cs`、`App_Code/Bll/Notice.cs`、`teacher/NoticeHandler.ashx`、`api/NoticePoll.ashx`、`teacher/start.aspx(.cs)`、`student/mynotice.aspx(.cs)`、`student/Stud.master`。
- **活动计时（教师发起 / 学生跨页面倒计时 / 暂停继续）**：上课页「通知记录」右侧新增「活动计时」按钮，弹窗提供 1/2/3/5 分钟预设、自定义分秒与计时标题，开始后显示运行面板，可暂停、继续、停止、重新计时。学生端通过 `js/lesson-timer.js` 在 `Stud.master` 与 `Scm.master` 全局显示非阻塞悬浮倒计时，按班级生效、任意页面可见。服务器只下发**绝对结束时间 + 服务器当前时间**，学生端用时间偏移本地计算剩余秒数，因此不同学生、不同页面先后打开显示一致，切换页面计时持续；暂停时下发冻结的剩余秒数，归零保留「时间到」直到教师停止或重新计时。涉及 `sql/upgrade/14-activitytimer.sql`、`App_Code/Model/ActivityTimer.cs`、`Dal/ActivityTimer.cs`、`Bll/ActivityTimer.cs`、`teacher/TimerHandler.ashx`、`api/TimerPoll.ashx`、`js/lesson-timer.js`、`teacher/start.aspx(.cs)`、`student/Stud.master`、`student/Scm.master`。
- **网盘开关 / 小组网盘改为按教师同步**：`teacher/start.aspx` 的两个开关改走 `Room.UpdateSwitchByTeacher`，切换后同步到该教师所有任教班级（此前只影响当前年级班级）；关闭网盘总开关时会同时关闭本人所有班级的小组网盘。`UpdateSwitchByTeacher` 白名单补充 `Rshare`、`Rgroupshare`，并清理不再使用的 `UpdateRshare` / `UpdateRgroupshare` 方法。
- **上课页纵向压缩**：`teacher/start.aspx` 右侧内容区减少卡片内边距与间距；周末课表提示、星期下拉框、确定按钮、「平台简要说明」「使用帮助」合并到同一行；隐藏的“本节课学生提问”不再渲染空白卡片，活动推送区域去除多余换行；压缩“今天已签到情况”“今天未签到情况”上下留白；移除作品统计标签的固定 290px 宽度，避免“今天已签到情况”在词语中间换行；在“按学号排 · 简洁视图”右侧增加操作提示。
- **列间距改为等宽网格**：`teacher/start.aspx` 的列间距不再用单个 `td` 的 `padding-right` 挤压左侧座位，改为把座位表切换为 CSS Grid：每个座位一条 `minmax(0,1fr)` 轨道，列间距作为额外的固定宽度空轨道。所有座位始终等宽，间距只占空轨道；机房视图的列头「全选」使用同一套轨道，保持上下对齐。
- **已学学案增加类型列与类型筛选**：`student/mylesson.aspx` 在“课堂内容”右侧新增“类型”列，数据收集（Ltype=40）显示为“交互学习”，其他活动按形态归类（调查、讨论、表单、阅读、编程、在线测验等）。列表右上角增加类型筛选下拉，选项只来自当前已学学案中实际出现的类型；为保持下拉与表格一致，列表改为一次展示全部已学学案。
- **我的资料按钮精简**：`student/myinfo.aspx` 移除“最新作品评语”上方的「我的资料」「平台退出」按钮，页面顶部导航仍保留退出入口。
- **学生顶栏精简**：`student/Stud.master` 桌面导航与移动菜单移除「交互学习」「课堂测验」「学习评价」三个入口（页面本身仍可通过地址访问）。
- **「我的网盘」入口跟随网盘开关**：`student/Stud.master(.cs)` 读取本班 `Room.Rshare`（`Room.IsRshare`），教师在上课页未勾选「网盘开关」时，学生顶栏与移动菜单都不显示「我的网盘」入口。
- **学习通知支持标题与悬浮显示**：`teacher/start.aspx` 的「发布通知」弹窗新增「通知标题（选填）」与「是否悬浮学生页面」勾选框；勾选后可选择「顶部中间 / 底部中间」（默认底部中间）。勾选悬浮时，弹窗「发布通知」右侧出现红色「停止」按钮（工具栏不再单独放置「停止悬浮」）；发布后弹窗保留标题、内容与悬浮设置，再次点「发布通知」会回显本班正在悬浮的通知内容，直到点击红色「停止」才结束并清空。学生端在任意学生页面顶部或底部中间显示对应配色的横幅（与活动计时一样常驻，无关闭按钮），位置由教师在发布时选择（默认底部），须教师点「停止」才消失。涉及 `sql/upgrade/15-notice-float.sql`、`Notice` 表新增 `Ntitle/Nfloat/Nfpos/Nstop`、`App_Code/Model|Dal|Bll/Notice.cs`、`teacher/NoticeHandler.ashx`（`send` 支持标题/悬浮参数，新增 `stopfloat` / `currentfloat`）、`api/NoticePoll.ashx`（`pending` 返回 `float`）、`js/lesson-notice.js`、`student/mynotice.aspx`（悬浮通知显示标题与「悬浮」标记，且不自动弹窗）。
- **学习通知页提示精简**：`student/mynotice.aspx` 头部说明只保留「老师发布的学习提醒」。
- **通知级别（必选）与学生端配色**：`teacher/start.aspx` 发布弹窗在标题上方新增「通知级别」单选开关——绿色任务 / 黄色提醒 / 红色警告，必选（未选时提示「请选择通知级别」并阻止发布）。级别存入 `Notice.Ntype`（1/2/3），学生端弹窗头部与「知道了」按钮、悬浮横幅均按级别显示绿 / 黄 / 红配色；历史数据 `Ntype=0` 保持原蓝色。接口 `send` 校验 `level`，`currentfloat` 与 `NoticePoll` 返回 `level`，`student/mynotice.aspx` 详情弹窗同样按级别配色。
- **游戏库增加游戏类型**：`teacher/pointadmin.aspx?tab=game` 在「运行模式」下方新增「游戏类型」卡片，默认类型为动作类、益智类、射击类、休闲类、体育类、冒险类，可直接修改或用英文分号追加新类型并保存（存 `GameTypes`，游戏归属存 `GameTypeMap`）。类型以按钮形式展示，点击即筛选下方游戏，「全部」显示所有游戏；每个游戏卡片在兑换模式左侧新增「类型：xxx」标签；「编辑各项信息」改为弹窗，新增「游戏类型」下拉并支持保存，保存后卡片标签与筛选同步更新。删除游戏或从列表移除游戏时会同步清理其类型设置。
- **教师导航改名与积分商店入口调整**：`teacher/Teach.master` 左侧导航更名为「上课监管 / 课程备课 / 评价量规 / 自评设置 / 作品评分 / 名单分组 / 管理中心 / 题库检测 / 资源拓展 / AI设置 / 知识文库 / 打字练习 / 学期信息 / 帮助中心 / 运行状态」，并在「打字练习」下方新增「积分商店」直达 `teacher/pointadmin.aspx`（含菜单高亮映射）；`teacher/teachermanage.aspx` 移除「积分与商店」入口。
- **添加游戏弹窗、模式保存与学生端类型筛选**：`teacher/pointadmin.aspx?tab=game` 的「游戏类型」卡片新增「添加游戏」按钮（位于「保存游戏类型」右侧），弹窗沿用游戏列表的目录浏览方式（面包屑 / 上一级 / 可添加目录），选定目录后可填写游戏名称并通过「选择类型」指定类型后加入游戏列表，目录被占用或缺少入口文件时给出提示并保持弹窗；「运行模式」卡片右下新增「模式保存」，只保存全局模式与各游戏模式、不改游戏列表。`student/pointgame.aspx` 的游戏区新增类型选择条（全部 + 当前游戏实际使用的类型），点击类型只显示该类型游戏并自动切换到第一个可见游戏，「全部」恢复显示；未分类游戏仅在「全部」中显示。「运行模式」卡片在「学生入口」说明下增加红色提示，说明网页游戏文件夹的放置与手动添加方式。
- **倒计时窗口可停靠四角**：`js/lesson-timer.js` 在计时窗口左下角增加「左上 / 左下 / 右下 / 右上」四个按钮，点击直接停靠到对应角落（默认左下）；所选位置保存在 `localStorage`，学生切换页面后保持。

### 升级增强
- 新增迁移 `1.9.4.44`：新增 `Notice`（通知主表）与 `NoticeTarget`（接收学生与已读状态）两张表及索引，脚本 `sql/upgrade/13-notice.sql`，幂等。
- 新增迁移 `1.9.4.45`：新增 `ActivityTimer`（活动计时）表及班级索引，脚本 `sql/upgrade/14-activitytimer.sql`，幂等。
- 新增迁移 `1.9.4.46`：`Notice` 增加 `Ntitle`（标题）、`Nfloat`（是否悬浮）、`Nfpos`（悬浮位置）、`Nstop`（是否停止）四个字段，脚本 `sql/upgrade/15-notice-float.sql`，幂等。

### 涉及文件
- 教师端：`teacher/start.aspx(.cs)`、`teacher/NoticeHandler.ashx`、`teacher/TimerHandler.ashx`、`teacher/Teach.master`、`teacher/pointadmin.aspx(.cs)`、`teacher/teachermanage.aspx`
- 学生端：`student/Stud.master(.cs)`、`student/Scm.master(.cs)`、`student/myinfo.aspx(.cs)`、`student/mylesson.aspx(.cs)`、`student/mynotice.aspx(.cs)`、`student/pointgame.aspx(.cs)`
- 通知与计时：`App_Code/Model|Dal|Bll/Notice.cs`、`NoticeTarget.cs`、`ActivityTimer.cs`、`api/NoticePoll.ashx`、`api/TimerPoll.ashx`、`js/lesson-notice.js`、`js/lesson-timer.js`
- 数据库：`sql/upgrade/13-notice.sql`、`14-activitytimer.sql`、`15-notice-float.sql`、`App_Code/Utility/DbMigration.cs`
- 文档：`CHANGELOG.md`、`docs/updates/2026-12-13/本次更新说明.md` 及截图目录

## 2026-12-12

### 新功能
- **上课页新增「已学显分」开关**：控制 `student/myinfo.aspx`「已学学案」的「学习进度」列显示作品分值（未完成为「—」）还是原来的彩色进度块；按班级保存到 `Room.Rshowscore`（默认关闭），与其它开关一样按教师同步。
- **8 个「全局类」开关改为按教师同步**：上课页的「课前检查 / 游戏开关 / 小组讨论 / AI助手 / 学生面板 / 打字宝典 / 学习汇总 / 荣誉榜」从 `website.xml` 全站配置下沉到 `Room` 表，教师在任一班级切换会同步写入他所有任教班级（`Rhid` 范围），其它教师的班级互不影响。
- **20 个上课页开关默认全部关闭**：`Room` 表相关列（8 个新列 + 作品互评/班级密码/问题提问/游戏中心/我的积分）默认值统一为 0，新建班级行也是关闭；某班无房间记录或列为空时一律按关闭处理，`website.xml` 不再参与判定。

### 问题修复
- **已学学案进度漏掉数据收集**：`student/myinfo.aspx` 学习进度改为按活动类型取分——数据收集（`Ltype=40`）取 `QfData.Dscore`、其它活动取 `Works.Wscore`（新增 `Dal/Bll.Courses.WorkrecordDetail`）；同时修正色块口径：灰=未提交、绿=已提交未评分、蓝=已评分/优秀、紫=收藏或数据收集满分，显分模式下列内直接显示分值。
- **学习汇总漏掉数据收集**：`teacher/coursetotal.aspx` 的课堂内容列补上数据收集活动（`Ltype=40`），逐生分值取 `QfData.Dscore`（未判分按 0），新增 `Dal/Bll.QfData.GetClassScore`。
- **学生评价页列序与学分口径调整**：`pingjia/pingjia.aspx` 把「检测」列移到「测验」后、「表单」列移到「阅读」前（页面与 Excel 导出一致）；「学分」不再累加「表现」和「签到」两列；鼠标悬停「学分」「总分」单元格会列出逐项计算过程（总分按当前权重与勾选，签到按 本人天数/本班最多天数）。
- **学生端学分/总分与评价页对齐**：`student/myinfo.aspx` 的「学分」改为 13 项原始分之和（与 `pingjia` 同口径，不含表现、签到），「总分」改为 `Sallscore`（教师权重折算）；新增 `Dal/Bll.Students.GetCreditTotal`。
- **分数/等级开关覆盖学生端学分显示**：`Room.Rlevel` 开启时，`student/myqf.aspx` 学分列、`student/mynewexam.aspx` 学分列（`Acredit`）、`student/qfshow.aspx` 的数据收集得分以及 `student/myinfo.aspx` 已学学案的显分块改为显示等第；新增 `QfData.ScoreGradeText`（非 10/8/6/4/2/0 的分值向下归档）与 `QfData.ToGradeColumn`（整列转等第，未评显示「未评」）；已学学案的作品分沿用 `mywork` 口径（12=G、10=A、8=B…）。

### 升级增强
- 新增迁移 `1.9.4.41`：`Room` 增加 `Rpreclasscheck`/`Rgames`/`Rgroupchat`/`Raichat`/`Rstudentpanel`/`Rtyping`/`Rsummary`/`Rhonors`（可空 bit），脚本 `sql/upgrade/10-room-global-switches.sql`，幂等。
- 新增迁移 `1.9.4.42`：把 NULL 列补齐 0，5 个「出厂默认为开」的列（`Rgauge`/`Rpwdsee`/`Rstuask`/`Rpointgame`/`Rpointmine`）历史值归零，13 列默认约束改为 0，脚本 `sql/upgrade/11-room-switches-default-off.sql`，幂等。
- 新增迁移 `1.9.4.43`：`Room` 增加 `Rshowscore`（已学显分，默认 0），脚本 `sql/upgrade/12-room-showscore.sql`，幂等。

### 涉及文件
- 开关读写：`App_Code/Dal/Room.cs`、`App_Code/Bll/Room.cs`、`App_Code/Common/RoomSwitch.cs`（新增）、`App_Code/Common/CheckGate.cs`、`App_Code/Model/Room.cs`、`teacher/start.aspx(.cs)`
- 学生端读取：`student/Stud.master.cs`、`student/Scm.master.cs`、`student/showmission.aspx.cs`、`student/myfinger.aspx.cs`、`student/myinfo.aspx.cs`、`student/myqf.aspx.cs`、`student/mynewexam.aspx.cs`、`student/qfshow.aspx.cs`、`student/autonomiccategory.aspx.cs`、`index.aspx.cs`
- 迁移与文档：`App_Code/Utility/DbMigration.cs`、`sql/upgrade/10-room-global-switches.sql`、`sql/upgrade/11-room-switches-default-off.sql`、`sql/upgrade/12-room-showscore.sql`、`docs/help/teacher-start.md`、`help/teacher-start.html`

## 2026-12-05

### 新功能
- **Python 常用库课堂活动（Ltype=44）**：教师端新增 `pylibadd.aspx`、`pylibedit.aspx`、`pylibshow.aspx`，可勾选 numpy、pandas、matplotlib、opencv-python、requests、beautifulsoup4 等库并维护起始代码与量规；学生端 `student/pythonlib.aspx` 使用 Pyodide 在浏览器内真实运行，按教师勾选的库自动预加载，支持保存作品、图表输出与返回学案。
- **一键加载扩展库**：`flowchart/index.html` 新增「一键加载扩展库」，学生流程图页（Mflowgen=3）首次运行静默预加载；requests 通过 pyodide-http 接入浏览器网络。
- **作品循环展播支持新互动作品**：`teacher/circleshow.aspx` 对 Python 常用库作品内嵌 `pyworkrun.aspx` 真实运行；流程图作品改从作品 XML 只读渲染（`flowview.aspx`），缩略图文件缺失也能展示，新流程图按学生界面显示图形库、画布与代码三栏。
- **作品评分批量操作与未提交名单**：`teacher/workcheck.aspx`、`teacher/workshow.aspx` 增加「一键已评 / 一键未评」「个人展播」「未提交作品学生列表」，收集表同样支持批量标记。
- **「加载库的流程图」选项**：学案新建/编辑的「代码 ⇄ 流程图」下拉新增第 3 项，学生端首次运行自动加载扩展库。
- **打字活动手势键盘改用真实手型组件**：`student/typing.aspx` 键位区由手绘 SVG 换成与打字宝典同款的 `vkeyboardhand`，展示真实左右手并随目标字符提示按键；新增 `js/typing-hand.js` 负责字符到键名映射、Shift 与符号键判断、组件异步挂载后的重放及收起手势。
- **上课页座位卡得分直达作品**：教师点击学生卡片右下角的作业得分，新标签页打开对应作品（`teacher/circleshow.aspx?…&wid=`）；数据收集活动改为打开该生提交记录（`teacher/qfdetail.aspx?qid=&did=`），座位布局页不跳走。
- **展播与数据收集支持排序和盲评**：`teacher/circleshow.aspx` 姓名行、`teacher/qfdetail.aspx` 显示姓名旁新增排序下拉（时间/学号/IP/小组/投票/机号）与「显示姓名」「显示学号」开关；关闭姓名后列表改用「作品1、作品2…」，已评作品带 ✔。
- **上课页新增「问题提问」开关**：位于「小组讨论」开关之前，按班级保存到 `Room.Rstuask`，关闭后学案页右下角「我有问题」浮窗隐藏。

### 问题修复
- **学生 Python 作品保存后显示为编码串**：恢复作品时按 `Base64 + UrlEncode` 解码，已保存作品无需迁移即可正常显示代码。
- **首次运行误报「运行步数超限」**：步数统计只计算用户代码行，不再把库导入计入，matplotlib 首次导入不再被误判为死循环。
- **Python 运行界面遮挡与缺少返回入口**：输出面板改为分栏不再覆盖代码，工具栏固定在右上角，新增「关闭图表」直接回到编辑区。
- **外站抓取被 CORS 拦截**：新增 `api/PyProxy.ashx` 白名单代理，requests 抓取百度等教学站点可正常返回，非白名单站点给出明确提示。
- **学习页学案小方块溢出**：`.newkc` 尺寸与行高统一为 30×25；同时修复母版重复引入 CSS 导致旧缓存覆盖的问题。`.startdiv` 增加清除浮动，未学学案的复选框与图标回到白色卡片内。
- **中文文章打字榜速度虚高**：同步 `Ptyper` 时误传百分制得分，改传真实速度（字/分），无速度数据时跳过同步。
- **座位卡得分跳到其他课程作品**：按当前所选课程与活动定位学生作品，不再使用全平台最近一次得分记录。
- **未签到区域学号溢出卡片**：10 位学号改为 13px 单行居中显示，卡片内不再超出。
- **手势键盘大写键帽**：`js/vkreal.js` 大写字母键帽按实际大写加粗显示（26px），三个手势键盘打字页更新至 `v=136`。

### 升级增强
- `web.config` 增加 `.whl` 静态 MIME 映射，IIS 下 Pyodide 库文件可直接访问；`pyodide/` 补充 matplotlib、requests、beautifulsoup4 及依赖 wheel，全部支持离线加载。
- 新增迁移 `1.9.4.40`：`Room.Rstuask`（按班级控制学案页「我有问题」浮窗，默认 1），脚本 `sql/upgrade/09-room-stuask.sql`，可在 `upgrade.aspx` 一键执行，幂等。

### 涉及文件
- Python 常用库：`teacher/pylibadd.aspx(.cs)`、`teacher/pylibedit.aspx(.cs)`、`teacher/pylibshow.aspx(.cs)`、`student/pythonlib.aspx(.cs)`、`student/program.aspx.cs`、`student/Scm.master.cs`、`teacher/courseshow.aspx(.cs)`、`teacher/helper.aspx`
- Pyodide 运行时：`flowchart/pyodide-loader.js`、`flowchart/index.html`、`api/PyProxy.ashx`、`pyodide/*.whl`、`web.config`
- 展播与预览：`teacher/circleshow.aspx.cs`、`teacher/pyworkrun.aspx(.cs)`、`teacher/flowview.aspx(.cs)`
- 流程图入口：`teacher/newgraphadd.aspx(.cs)`、`teacher/newgraphedit.aspx(.cs)`、`student/newflowchart.aspx.cs`
- 评分与名单：`teacher/workcheck.aspx(.cs)`、`teacher/workshow.aspx(.cs)`
- 样式与母版：`css/theme/teacher/StyleSheet.css`、`teacher/start.aspx`、`teacher/Teach.master(.cs)`
- 打字活动手势键盘：`student/typing.aspx`、`js/typing.js`、`js/typing-hand.js`、`js/vkreal.js`、`student/mychinese.aspx`、`student/myfinger.aspx`、`student/mytype.aspx`、`App_Code/Bll/TypingActivity.cs`
- 座位卡与展播：`teacher/start.aspx(.cs)`、`teacher/circleshow.aspx(.cs)`、`css/theme/teacher/circleshow.css`、`css/theme/teacher/start-card.css`、`App_Code/Dal/Works.cs`、`App_Code/Bll/Works.cs`
- 数据收集详情：`teacher/qfdetail.aspx(.cs)`
- 问题提问开关：`App_Code/Dal/Room.cs`、`App_Code/Bll/Room.cs`、`App_Code/Utility/DbMigration.cs`、`sql/upgrade/09-room-stuask.sql`、`student/Scm.master.cs`

## 2026-11-27

### 新功能
- **中文打字提前提示下一个按键**：`student/mychinese.aspx` 在经典键盘与手势键盘上提前点亮下一个字母，随拼音逐字母推进；当前字拼音输完即提前指向下一个字的第一个字母，跨字连续输入也能正确对位。
- **手势键盘提示保持 5 秒**：页面主动点亮的提示键不再被 1.2 秒卡键清扫提前复位，无新按键时至少保留 5 秒，学生有足够时间找到键位。
- **打字页专注模式**：`student/typing.aspx` 隐藏母版页顶部导航，避免学生打字时误点跳转打断练习。

### 问题修复
- **中文短文当前字拼音慢一个字**：拼音提示改为按输入框当前已上屏内容实时定位，不再沿用上一轮统计的光标，未输入时显示第一个字的拼音。
- **中文词语打字显示题库标题**：中文词语模式改为读取题库 `Ncontent` 并按标点拆成词语，不再把 `Ntitle`（词表标题）当成要打的字。
- **拼音第二个字提示不显示**：输入法组词时不再用拼音字母个数与汉字个数比较；选字动作覆盖高亮后，提示会在下一次刷新重新点亮。
- **荣誉榜导航图标不显示**：导航引用的 `images/honors.png` 不存在，改为与荣誉榜页标题一致的奖杯内联图标。
- **卡通流程图判断语义被“循环”覆盖**：两条出口都带「是/否」标签时始终按标签走，即使该线绕回前面也不改判成“是否跳出循环”；只有无标签回路才使用循环判断。学生端 `student/newflowchart.aspx` 为薄壳页，随画板文件自动生效。

### 涉及文件
- 打字练习：`js/typing.js`、`student/typing.aspx`、`js/vkreal.js`、`student/myfinger.aspx`、`student/mychinese.aspx`
- 题库解析：`App_Code/Common/TypingActivityContent.cs`
- 学生导航：`student/Scm.master.cs`
- 流程图画板：`flowchart/cartoon.html`

## 2026-11-26

### 新功能
- **学生提问与教师回复**：学案页右下角新增「我有问题」浮窗，学生可针对当前学案提交问题；教师上课页新增「学生提问」面板与独立回复页 `teacher/answer.aspx`，支持按班级查看、未回复优先与手动刷新。数据结构 `StuAsk` 随升级创建。
- **课堂表现申请**：学生个人中心新增「申请表现」入口，按快捷评语提交加分申请；教师签到评价页新增待确认列表，可同意加分或忽略，同意后按表现分 1:1 计入积分。数据结构 `AttitudeApply` 随升级创建。
- **游戏库支持添加与编辑游戏**：教师积分后台「游戏」页新增「添加游戏」，可浏览服务器目录、自动识别 `index.html / index.aspx / play.ashx` 等入口并注册；每个游戏可编辑名称、路径、模式（跟随全局 / 积分兑换 / 免积分 / 关闭）、排序或删除，路径与重名均做校验。学生端游戏路径解析同步支持自定义目录与文件；接入象棋并修正页面编码。
- **积木编程与流程图交互增强**：积木端放大吸附半径、加高空语句槽，支持 C 形积木拖入后自动包裹后续积木，并同步完善仿真、舞台、工具箱与设备介绍；流程图画布支持拖拽平移，连线自动避让图形至少 40 像素。

### 问题修复
- **敏感词管理点击无响应**：页面未输出 `__doPostBack`，删除/添加/清空/禁言确认后请求不提交。改为隐藏字段 `chatAction` / `chatArg` 提交，服务端兼容原有 `__EVENTTARGET`；输入框回车添加同时兼容中文输入法提交候选词的回车。
- **课堂表现积分未计入**：单人评分弹窗调用的 4 参数重载未走积分钩子，且钩子只处理扣分。现在加分 1:1 入账，同一天多次加分互不覆盖；删除明细或撤销加分时反向扣回，并跳过修复前的历史表现分，避免误扣。
- **作品分未计入**：`WorkG/WorkA/WorkB/WorkC/WorkD` 未配置时一律按 0 分发放。现在未配置时使用默认档位 5/4/3/2/1，并写入默认参数，规则参数页与实际发放一致。
- **数据分未计入**：教师手工打分/取消打分只更新 `QfData.Dscore`，不写积分流水。现在打分与取消都会同步作品积分（≥90%→4、≥70%→3、≥50%→2、≥30%→1）。
- **象棋页中文乱码**：`game/chess/index.html` 的 `charset` 由 `gb2312` 改为 `utf-8`。
- **数字校验空值保护**：`WordProcess` 的整数/数字判断补充空字符串保护，避免母版页解析参数时空引用。

### 升级增强
- 新增迁移 1.9.4.38 / 1.9.4.39，可在 `upgrade.aspx` 一键执行，脚本幂等：
  - `StuAsk`：学案学生提问与教师回复，含按学案+班级、学案+学生的索引。
  - `AttitudeApply`：学生表现申请与教师确认状态（0 待确认 / 1 已加分 / 2 已忽略）。
- `PointConfig` 补充作品档位默认值 `WorkG=5`、`WorkA=4`、`WorkB=3`、`WorkC=2`、`WorkD=1`，老库升级后作品评分即可正常发放积分。

### 涉及文件
- 学生提问与表现申请：`App_Code/Bll/StuAsk.cs`、`App_Code/Dal/StuAsk.cs`、`App_Code/Model/StuAsk.cs`、`App_Code/Bll/AttitudeApply.cs`、`App_Code/Dal/AttitudeApply.cs`、`App_Code/Model/AttitudeApply.cs`、`student/myquestion.aspx(.cs)`、`student/applyattitude.aspx(.cs)`、`student/Scm.master(.cs)`、`student/myinfo.aspx`、`student/showcourse.aspx.cs`、`teacher/answer.aspx(.cs)`、`teacher/signinmanage.aspx(.cs)`、`teacher/start.aspx(.cs)`、`css/theme/student/StyleSheet.css`、`App_Code/Common/WordProcessCore.cs`
- 积分与游戏：`App_Code/Common/PointEngine.cs`、`App_Code/Bll/Signin.cs`、`App_Code/Dal/Signin.cs`、`App_Code/Bll/Point.cs`、`teacher/pointadmin.aspx(.cs)`、`teacher/qfdetail.aspx.cs`、`student/point.aspx(.cs)`、`student/pointgame.aspx.cs`、`game/chess/index.html`
- 聊天敏感词：`teacher/chatmanage.aspx(.cs)`、`websocket/sensitive_words.txt`
- 积木与流程图：`mmake/index.html`、`mmake/css/style.css`、`mmake/js/*`、`flowchart/cartoon.html`
- 升级与配置：`App_Code/Utility/UpdateGrade.cs`、`App_Code/Utility/DbMigration.cs`、`website.xml`

## 2026-11-23

### 新功能
- **学生顶栏新增「游戏中心」「我的积分」并按班级控制**：桌面顶栏与移动菜单新增两个入口，积分胶囊显示余额；教师端「开始上课」页新增两个开关，写入 `Room.Rpointgame` / `Room.Rpointmine`，切换班级即加载本班设置，同班老师共享、不同班级互不影响。
- **英文打字界面与拼音模块统一**：`student/myfinger.aspx` 改为与 `mychinese.aspx` 一致的统计卡片、练习卡片与键盘区，右侧导航补齐「入门 / 英文 / 拼音 / 中文」；默认手势键盘、可切经典键盘，手势键盘支持点击演示；单词按「未打淡灰 / 当前黄底黑字 / 打对绿色 / 打错红字粉底」四态着色，当前字母在词中与键盘上同步高亮，输入框直接显示输入内容。
- **积分商店补齐默认商品**：写入 7 件可兑换商品（游戏时长券、免作业卡、换座位卡、优先选课卡、荣誉徽章、个性头像框、精美文具礼包），按商品名判重，老师可在积分后台改价或下架。
- **资料修改权限新增「密码」**：`Room.Rpwdedit` 控制本班学生能否自行改密码，教师端「资料修改权限」新增复选框；个人密码模式且本班允许时才可修改，班级密码模式仍统一禁用。

### 问题修复
- **积分商店显示「该分类下暂时没有商品」**：页面代码与参考包一致，空白原因是 `PointShopItem` 无数据；随升级写入默认商品后恢复展示。
- **游戏中心打开后没有游戏 / 打字游戏入口编译失败**：补齐 `CookieHelp.HasGameTicket` 重载，游戏库与免积分模式按配置展示；水果忍者接入免积分游戏列表。
- **英文打字看不到输入内容**：输入框文字颜色恢复为深色，单词区四态着色独立呈现，不再互相遮挡。
- **收集表新建失败提示不明确**：`teacher/qfmanage.aspx` 新建失败时改为提示「要在学案编辑中添加收集表」。

### 升级增强
- 新增迁移 1.9.4.35–1.9.4.37，可在 `upgrade.aspx` 一键执行：
  - `06-points-shop-items.sql`：写入 7 件默认商品，按名称判重。
  - `07-room-point-switches.sql`：`Room` 增加 `Rpointgame`、`Rpointmine`，默认 1。
  - `08-room-pwdedit.sql`：`Room` 增加 `Rpwdedit`，默认 1（保持原有可改密码行为）。
- 学生端读取本班 `Room` 设置；无班级记录时回落到 `website.xml` 的 `EnablePointGame` / `EnablePointMine`，老库升级后行为不变。

### 涉及文件
- 学生端入口：`student/Stud.master(.cs)`、`teacher/start.aspx(.cs)`、`App_Code/Model/Room.cs`、`App_Code/Dal/Room.cs`、`App_Code/Bll/Room.cs`、`App_Code/Common/XmlHelp.cs`
- 英文打字：`student/myfinger.aspx`、`student/mychinese.aspx`、`student/mytype.aspx`、`student/typeraloud/vendor/vkeyboardhand/keyboard.svg`、`student/typeraloud/vendor/vkeyboardhand/hand.svg`、`student/typeraloud/app.js`
- 密码权限：`teacher/teachermanage.aspx(.cs)`、`profile/mypwd.aspx.cs`
- 游戏与商店：`App_Code/Common/CookieHelp.cs`、`ztype/play.ashx`、`fruitninja/`
- 升级脚本：`sql/upgrade/06-points-shop-items.sql`、`sql/upgrade/07-room-point-switches.sql`、`sql/upgrade/08-room-pwdedit.sql`、`App_Code/Utility/DbMigration.cs`
- 其他：`teacher/qfmanage.aspx.cs`

## 2026-11-22

### 新功能
- **课前检查闭环**：学生课前按节次提交 8 项机房检查，正常记录也入库并防止本节重复提交；学生页与学案页在开关启用后先进入检查，提交后安全返回原页。组长可用本人账号完成本组课后检查，下一节课自动比对双方记录；教师端新增独立逐项审核与设备台账页，保留原检查记录的筛选、编辑、导出和批量删除功能，学生端与上课页补充组长检查、审核入口。
- **打字题库改为「级别 / 册」模型**：新增 `TypeTyperLevel`、`TypeChineseLevel`、`TypeGradeLevel` 等级别表，`Typer` / `Chinese` 补充 `Tlevel`、`Nlevel`、`Tlesson`、`Nlesson`、`Tstatus`、`Nstatus`、`Tcustom`、`Ncustom` 等字段。教师端 `typer.aspx`、`typechinese.aspx` 从逐篇列表改为「级别页签 + 课程卡片」，支持新增课、新增级别、就地编辑正文与勾选启用；`typerset.aspx` 改为按年级开放册次，点击即保存，并支持恢复默认与全部开放。学生端 `mychinese.aspx`、`mytype.aspx` 按级别拉取课文与进度，保留虚拟键盘、随机一篇与进度页签，并恢复「拼音打字 / 中文文章」两模块英雄榜，支持班级 / 年级 / 校级与指标切换；入门盲打榜依赖尚未合入的 TypeAloud，暂不提供。7-9 年级默认映射到六年级上册、六年级下册与经典短文，解决初中班级无对应册次的问题。
- **积分系统**：新增积分账户、流水、参数、商品、兑换与游戏券六张表，配套 `PointEngine` 统一入账。签到、课堂扣分、作品批改与撤销、收集表提交、课件有效学习、学案环节完成均接入积分钩子；课堂扣分按 1:1 扣积分，撤销或删除扣分明细时自动退回。学生端新增「我的积分」与游戏中心，教师端新增积分配置、商品管理、兑换审核与游戏券补发，并在教师管理首页增加入口。课件学习要求停留时长与鼠标/键盘操作次数同时达标，服务端还会校验会话真实经过时间，防止前端伪造。
- **打字活动（Ltype=99）**：教师端课程内容新增「打字活动」卡片，题型可选英文单词 / 英文短文 / 中文词语 / 中文短文，内容来自题库或本课自拟；学生端按范文逐条练习，点完成后由服务端重算完成率、正确率、速度与学分（0~10）并写入作品，可选同步平台原有打字排行榜，教师批阅后成绩锁定。活动配置存 `Mission.Mcase`，复用 Works / MenuWorks 与现有成绩单、总分统计，不新增业务表。
- **打字宝典新增「入门」**：顶部「打字宝典」统一进入 `student/typeraloud.aspx`，右侧入口保留「入门 / 英文 / 拼音 / 中文」四个模块；入门模块提供 240 课分级盲打、断点续学、我的进度与盲打榜，进度与练习流水写入 `TypeAloudProgress` / `TypeAloudSession`，原有的英文 `myfinger.aspx`、拼音 `mychinese.aspx`、中文 `mytype.aspx` 均保留。
- **座位管理与机房布置联动**：教师管理首页新增「座位管理」入口，支持从签到记录导入固定座位、按学号批量分配、单人指定数字座位号、临时换机（本节课有效）与解除绑定；每行新增「改机位名」弹窗直达 `studentseatedit.aspx`。上课页机房视图在 HouseMode 下按后台机房布置（House + Ip）落位，座位表与上课页共用同一套数据。

### 问题修复
- **课堂表现不再继承上一次课的分数**：学习汇总的「课堂表现」改为按学案编号取本节课签到记录，查不到时按学案标题 + 该班最近上课日期兜底，仍查不到返回空表；缺勤学生不再带出上次课遗留分数，查询同步改为参数化。
- **疑似换位置判据改为「签到机位 vs 固定座位」**：原判据「机位尾数 == 学号末两位」只在按学号排座的学校成立，按身高 / 视力排座会全班误报；现在按每生实际座位（有效期内的临时座位优先，其次固定座位）比对，只提示不改数据，全班无座位数据时整块隐藏。
- **数据收集表草稿在不同学生之间串用**：学生打开收集表时，本机 localStorage / sessionStorage 键自动加「收集表 + 学生」前缀，同一浏览器换学生登录不再读到上一位学生的草稿，本人刷新仍保留草稿；教师预览保持全屏蔽。
- **座位表底部行被裁切**：座位表按最低电脑底边动态撑高容器，恢复布置坐标后底部一两行不再被 `overflow:hidden` 裁掉。
- **讯飞 AI 设置页无法编译**：修正 Panel 误用 `Text` 属性与 JSON 空条件索引写法，页面可正常编译加载。
- **硬件模拟作品只读预览页编译失败**：作品关联的 Mission 编号为空时按「未开放互看」处理，消除可空类型传给整型参数的编译错误。
- **积分参数保存会把未配置项写成 0**：积分后台「保存参数」原先会把页面上兜底显示的 0 全部落库，导致课堂表现、作品档位、环节分等未手动填写的项目一并被清零。现在未配置过的数值项在提交 0 时跳过写入，开关按真实默认值展示并只在被改动时保存，首次保存不会再改变默认行为。

### 升级增强
- 打字活动复用既有 Mission / Works 表，座位相关 `TempSeat` 表为上游已有，这两部分**不需要执行数据库迁移**。
- 以上数据库更新已纳入 `upgrade.aspx` 一键升级，不再需要手动逐条执行 SQL：升级脚本外置在 `sql/upgrade/`，由新增的 `SqlScriptRunner` 读取并按批次执行，迁移版本 1.9.4.30–1.9.4.33 依次覆盖打字级别结构、课前检查结构、积分结构与打字字库数据。执行前仍建议先备份数据库；脚本均为幂等判断，可重复执行。
- 打字入门结构由迁移 1.9.4.34 执行 `05-typealoud-structure.sql`：补齐 `TypeAloudSession`、`TypeAloudKeyStat`、`TypeAloudDayStat`、`TypeAloudLevel` 及唯一索引，同样可在 `upgrade.aspx` 一键执行。
- 四个脚本分别对应：`01-typing-structure.sql`（新建 7 张级别 / 进度表并补充字段）、`02-precheck-structure.sql`（补齐 `CheckRecords` 并新建 `ComputerLedger`、`ComputerPhoto`）、`03-points-structure.sql`（新建 `PointAccount`、`PointLedger`、`PointConfig`、`PointShopItem`、`PointExchange`、`PointGameTicket` 六张表）、`04-typing-content.sql`（写入 312 篇打字课文与 141 条拼音词语，按「级别 + 课号」判断，已存在则跳过）。

### 涉及文件
- 课前检查：`App_Code/Model/CheckRecord.cs`、`App_Code/Common/CheckGate.cs`、`App_Code/Common/CheckSession.cs`、`App_Code/Dal/Check.cs`、`App_Code/Bll/Check.cs`、`sub.aspx(.cs)`、`student/leadercheck.aspx(.cs)`、`student/checkphoto.ashx`、`teacher/checkaudit.aspx(.cs)`、`student/Stud.master(.cs)`、`student/Scm.master.cs`、`teacher/start.aspx`、`teacher/check.aspx`
- 打字级别：`App_Code/Common/TypeLevels.cs`、`App_Code/Bll/TypeGradeLevel.cs`、`App_Code/Dal/TypeGradeLevel.cs`、`App_Code/Bll/Typer.cs`、`App_Code/Dal/Typer.cs`、`App_Code/Bll/Chinese.cs`、`App_Code/Dal/Chinese.cs`、`teacher/typer.aspx(.cs)`、`teacher/typechinese.aspx(.cs)`、`teacher/typerset.aspx(.cs)`、`teacher/typercourse.ashx`、`teacher/typechineseapi.ashx`、`teacher/typersetapi.ashx`、`student/mychinese.aspx(.cs)`、`student/mytype.aspx(.cs)`、`student/typecourse.ashx`、`student/typeboard.ashx`、`js/typeboard.js`、`js/typecourse.js`、`js/vkreal.js`、`js/Chinese.js`、`css/theme/teacher/typing-course.css`
- 积分系统：`App_Code/Model/PointModels.cs`、`App_Code/Common/PointEngine.cs`、`App_Code/Common/PointConfig.cs`、`App_Code/Bll/Point.cs`、`App_Code/Dal/Point.cs`、`student/point.aspx(.cs)`、`student/pointgame.aspx(.cs)`、`teacher/pointadmin.aspx(.cs)`、`student/qfc.ashx`、`student/uploadexam.ashx`、`student/learnstatus.ashx`、`student/ware.aspx(.cs)`、`App_Code/Bll/Signin.cs`、`App_Code/Bll/Works.cs`、`teacher/teachermanage.aspx`
- 打字活动：`App_Code/Bll/TypingActivity.cs`、`App_Code/Common/TypingActivityConfig.cs`、`App_Code/Common/TypingActivityContent.cs`、`App_Code/Common/TypingBankHelper.cs`、`teacher/typingadd.aspx(.cs)`、`teacher/typingedit.aspx(.cs)`、`teacher/typingshow.aspx(.cs)`、`student/typing.aspx(.cs)`、`student/typingSave.ashx`、`js/typing*.js`、`teacher/courseshow.aspx(.cs)`、`student/program.aspx.cs`、`student/Scm.master.cs`、`App_Code/Dal/Mission.cs`、`App_Code/Bll/Courses.cs`
- 座位管理：`teacher/seatmanage.aspx(.cs)`、`teacher/teachermanage.aspx`、`teacher/start.aspx(.cs)`、`Seat/seatshow.aspx`、`App_Code/Dal/Students.cs`、`App_Code/Bll/Students.cs`、`App_Code/Bll/Computers.cs`、`App_Code/Bll/Signin.cs`
- 学习汇总：`App_Code/Dal/Signin.cs`
- 数据收集表：`student/qf.aspx.cs`
- 编译修复：`teacher/xfyun.aspx.cs`、`student/mmakeview.aspx.cs`
- 打字入门：`student/typeraloud.aspx(.cs)`、`student/typeraloud.ashx`、`student/typeraloud/`（index.html、app.js、curriculum-data.js、keyboard.js、style.css、wordbank.js、vendor）、`App_Code/Bll/TypeAloud.cs`、`App_Code/Dal/TypeAloud.cs`、`App_Code/Model/TypeAloudProgress.cs`、`App_Code/Model/TypeAloudSession.cs`、`student/Stud.master`
- 升级脚本：`sql/upgrade/01-typing-structure.sql`、`02-precheck-structure.sql`、`03-points-structure.sql`、`04-typing-content.sql`、`05-typealoud-structure.sql`、`App_Code/Utility/SqlScriptRunner.cs`、`App_Code/Utility/DbMigration.cs`

## 2026-11-15

### 问题修复
- **小组评价弹窗内容被裁切**：在「开始上课」页点学生姓名旁的小组图标时，小组评价弹窗只显示顶部一小截，评分下拉和「确定」按钮看不到。原因是该页把容器写成 `height:100vh; overflow:hidden`，而弹窗用 iframe 打开，iframe 里的 `100vh` 恒等于当前 iframe 高度，弹窗按内容高度自适应的测量结果永远是初始的 180px。现改为 `min-height:100vh` 并让内容区 `overflow:visible`，与个人评价弹窗保持一致，弹窗可按实际内容撑开，评语和按钮完整可见。

### 涉及文件
- 教师端评价弹窗：`teacher/attitudegroup.aspx`

## 2026-11-10

### 新功能
- **卡通画板顶部新增「示例」下拉，一键载入顺序 / 分支 / 循环三个示例**：「自动对齐」右侧紧挨着新增「📚 示例」下拉，可选择「顺序结构」（开始 → 起床 → 洗脸刷牙 → 吃早餐 → 背书包 → 去上学）、「分支结构」（下雨判断分出带雨伞 / 不带雨伞再汇合）、「循环结构」（做一道题直到做完，其中「否」分支从判断框左侧上升，汇合到「开始 → 做一道题」这条竖线的高处，再从上方落进「做一道题」），图形、连线端口与「是 / 否」标签位置沿用 `fix/liu.html` 里的三个示例。载入前若画布已有内容会先确认是否替换，载入后自动居中并重置撤销历史；选完自动回到「示例」占位，可重复载入同一示例。
- **流程线可以直接汇合到已有流程线的竖直段（T 型汇合）**：从图形端口拖出流程线，或拖动已有流程线的终点，直接放到任意一条已有流程线的竖直段中段上松手，这条线就汇合到那条线上（不经过目标图形的端口），汇合线的末端同样画箭头，箭头落在汇合点上表示分支走向，主干线的箭头保持不变。汇合关系随 mxGraph 存档保存（`fcMerge` / `fcMergeY`），导出再导入或重新打开作品后仍然保持；主干线被删除或改接后，汇合线自动退回普通连线，不会报错。汇合线选中后和普通流程线一样，每条水平 / 竖直线段的中点都有拖动点，可单独推动某一段（末段始终留在汇合点上），分段偏移随存档保存；上下拖动末段时，如果新高度正好落在某条流程线的竖直段上，汇合点会直接移到那里贴住，不再多出一段竖直延长线绕回旧位置。生成 Python 代码和「运行流程图」按主干线的去向解释这条汇合分支，和直接把线连到主干线目标图形的效果一致。卡通画板（`flowchart/cartoon.html`）同步支持这套汇合交互：判断框左右端口向上绕到竖直流程线，汇合线分段拖动、末段直接贴住，汇合关系保存在自有 XML 的 `merge` / `mergeY` 属性里。
- **卡通画板流程线可以锁定**：点击流程线，在「流程线设置」里新增「🔒 锁定」按钮，锁定后显示「🔓 已锁定（点击解锁）」。锁定状态下删除这条线两端的图形，流程线不会一起消失，而是按删除前的位置留在画布上（仍然可以点选、加标签、改颜色或在解锁后删除）；锁定状态和固定折点随自有 XML 存档（`lock` / `frozen`）保存，导出再导入或重新打开后仍保留。解锁后再删除图形，流程线会照常随图形一起删掉。
- **代码转流程图支持列表下标赋值、`del` 与多目标解包**：`w[0] = 90`、`w[i] += 1`、`d['k'] = v`、`del w[1]`、`a, b = b, a` 现在都能画成处理框，生成 Python 时原样保留，运行流程图时交给 CPython 执行，变量表显示被修改的容器（如 `w = [90, 67, 48]`、`w = [90, 48]`）。以前这些写法会提示「流程图不支持对列表 / 字典元素赋值」「流程图不支持多变量同时赋值」。输出框里用到的解包变量也能正确识别成变量而不是文字。
- **代码转流程图支持迭代 `for`**：`for n in names:`、`for i, v in enumerate(w):`、`for k in d:` 等不再提示「流程图只能表示 for + range()」。生成流程图时画成「还有元素（names）?」判断框加循环体，回边绕回判断框；运行流程图时按 Python 迭代器逐项取值，日志会逐步显示「取到下一项 / 没有更多了」，与「运行 Python」结果一致；循环里的 `break` / `continue`、嵌套循环与出口判断照常工作。
- **迭代 `for` 随存档保存**：判断框上的迭代来源与循环变量存为 `fcIter`，导出 XML、重新打开、导入后都能还原图形并重新生成同样的 `for x in ...:` 代码。

### 问题修复
- **循环回边汇合到主干线中间，并与图形保持 30px**：`while` / `for` 回边原先固定汇合在判断框上沿 20px 处，且上升车道只离中线 40px，会从判断框菱形内部穿过去。现在回边走所有图形的外侧车道（与图形保持 30px），汇合点取「进入判断框那条主干线」竖直段的中点；循环判断框前额外留 20px，汇合点到上下两个图形都有 30px。嵌套循环按层数错开车道——内层贴近图形、外层逐层外扩（双层为 x=190 / 164，三层再各差 26px），内外两条回边一眼能分清；主干线被端点短段切开时先接成一整条再选汇合高度，拐弯的主干线则汇合到该竖直段的中点，不贴着拐角。
- **上下相邻图形的流程线被误判成绕行大圈**：两个图形间距小于 60px 时（如三个示例里间距 38px 的相邻步骤），`orthRoute` 会把「目标落在端口后方」的绕行条件误触发，本该一条直线的连线先向右折出约 100px 再折回，看起来不是直线。现在绕行只在两端约束真正冲突（算出的中段落回出发端口后方）时才启用，上下对齐的图形恢复为一条直线；判断框左右端口向上绕行的行为保持不变。
- **判断框左右端口向上连线会折回穿过图形**：判断框的左右端口连到上方图形时，旧走线会先横到目标中线、再从菱形内部折回去向上，看起来像线穿过了判断框本体。现在中段路由把出发图形也纳入碰撞检测，改为「先水平出线 → 沿图形外侧竖直向上 → 从目标上方进入」；若目标顶部本来就有进线，侧端口这条线会在竖直流程线上汇合（T 型），不再单独绕一圈。
- **卡通画板判断框侧端口向上连不到竖直流程线**：此前卡通画板在拖线时优先吸附 90px 内的图形，两条流程线竖直间距较小时整条主干线都落在吸附范围内，判断框左右端口向上永远只能连到图形、无法汇合到竖直段上。现在落点判定和标准画板一致：指针真正落在图形或圆点上才连图形，落在已有流程线的竖直段上优先建立 T 型汇合，靠近图形才用原来的就近吸附；判断框侧端口向上连到上方图形时也改为「先水平出线 → 沿图形外侧竖直向上 → 进入目标」，不再折回穿过菱形。

### 界面优化
- **卡通画板汇合线也显示箭头**：汇合到已有流程线竖直段上的线，末端现在和标准画板一样画箭头，箭头落在汇合点上表示这条分支的走向；拖动过程中的蓝色虚线预览也带箭头。
- **右侧 Python 代码区支持字号缩放、全屏与隐藏**：代码面板头部新增「A− / A+」调节字号（10–24px，普通代码、行号、编辑框与 Ace 编辑器同步缩放，并记住上次字号）、「⛶ 全屏」把代码区铺满整个窗口（再点「⛶ 退出全屏」复原）、「✕ 隐藏」收起代码区，顶部「🐍 Python 代码」按钮可随时重新打开；隐藏时自动退出全屏。

### 涉及文件
- `flowchart/index.html`（解析器、布局、代码生成、运行器、mxGraph 存档、代码面板工具栏）
- `flowchart/cartoon.html`（卡通画板的 T 型汇合、汇合线箭头、分段拖动、末段直接连住、自有 XML 存档、连接落点优先级、判断框侧端口向上走线、短间距直线走线、流程线锁定、顶部示例下拉）
- `fix/newliu/`（独立静态版本地副本，未纳入版本库）
- `fix/liu.html`（卡通画板三个内置示例的参考来源，未纳入版本库）
- `Tests/unit/flowchart-asset-paths.test.js`（新增列表赋值与迭代 for、代码面板字号 / 全屏 / 隐藏、判断框侧端口向上走线、流程线 T 型汇合、流程线锁定、顶部示例下拉的静态断言）

## 2026-11-09

### 新功能
- **「运行流程图」改用真实 CPython 逐格求值，内置函数与「运行 Python」一致**：此前页面自带的 JS 表达式引擎只支持四则、比较、链式比较与列表下标，`len / abs / round / max / min / sum / str / sorted / math` 等内置函数以及字符串、列表方法都不可用。现在点「运行流程图」会按需加载页面已有的 Pyodide 引擎（与「运行 Python」共用同一套运行时，不额外下载），处理框、输出框和判断条件都交给 CPython 求值：`len(w)`、`max(w)`、`round(sum(w)/4,1)`、`sorted([3,1,2])`、`"a,b".split(",")` 等结果与「运行 Python」完全一致，变量表也按 Python 的 repr 显示（如 `[68.4, 67.7]`、`'hi'`、`203.0`）。首次运行会提示「正在加载 Python 引擎」；引擎加载失败（如站点缺少 `pyodide/` 或直接用 `file://` 打开）时自动退回原简易运行器，并在运行记录里提示「内置函数不支持」，不影响基本赋值、循环与输出。代码转流程图还支持 `import`、`def`、`break` / `continue` 这些结构性语法（见下一条）。
- **结构性语法也能画进流程图（`def` / `import` / `break` / `continue`）**：此前这些语句转流程图会提示「不支持」。现在 `import math`、`from math import pi` 画成处理框，运行时交给 Python 执行，导入的模块后面可以直接调用；`def` 把整段函数体按原样存进「定义函数 f(...)」框，运行时定义函数，后面 `f(x)` 调用照常执行（函数体里的缩进、注释都保留）；`break` / `continue` 画成独立处理框，运行时直接跳出所属循环或进入下一次循环（`for` 的 `continue` 会先跳到 `i += 1` 再判断），嵌套循环按最近一层归属。生成的 Python 代码会原样输出这些关键字和函数体；循环标记、跳转标记与函数体源码随 mxGraph 存档保存（`fcLoop` / `fcBrk` / `fcCont` / `fcJump` / `fcFuncSrc`），重新打开或导出再导入后，跳转与函数定义仍然有效。`class`、`try/except`、函数体外的 `return` 等仍未支持。
- **输入框按 Python 的 int / float / str 规则转换**：`x = int(input())`、`float(input())`、`input()` 生成输入框时会记住各自的转换方式（随 mxGraph 存档保存为 `fcInConv`）。运行时 `int` 输入非整数会按 Python 的报错文案提示并让学生重新输入，`input()` 保留字符串（`'hi' * 2` 这类表达式与 Python 一致）；手画的输入框没写转换方式时仍自动把数字识别为数值，保持课堂好用。
- **支持方法 / 函数调用语句（如 `name_list.append(x)`）**：此前代码转流程图只认赋值和 `print`，`列表.append(...)` 这类调用会报「看不懂这一行」，流程图生成不出来。现在这类调用画成处理框，运行流程图时交给 CPython 执行（变量表会显示被修改的列表内容），生成 Python 代码时原样保留，不再被当成注释丢掉；`name_list = []` → 循环里 `append` → `print(name_list)` 这类代码在两个运行器中都能完整跑通。

### 问题修复
- **循环语句生成的流程图回边直接戳到判断框端点**：`while` / `for` 循环体最后一步往上的回边以前直接连到判断框的左侧端点，箭头挤在菱形边上，看不出「回到条件再判断一次」的走向。现在回边改为 T 型汇合到判断框上方那条流程线的竖直段（`mergeY = 判断框上沿 - 20`），再由主干线从上方落进判断框；`while`、`for … in …`、`for i in range(...)` 以及嵌套循环都按这个走法，手动画线时的汇合逻辑不变。
- **「运行 Python」的输入弹窗不显示 `input('提示语')`**：以前不管代码里写的是 `input('请输入身高：')` 还是别的提示语，弹窗一律显示「Python 需要输入（input）：」，学生看不到题目要求。现在把 `input('…')` 括号里的提示语显示在弹窗上（`h = float(input('请输入身高：'))` 会弹出「请输入身高：」）；没写提示语时才用原来的通用文案，控制台里的输入记录保持不变。
- **`print("a,b".split(","))` 输出被截断成文字**：把代码转成流程图时，单个参数的 `print` 会先按整段是字符串字面量去掉首尾引号，贪婪匹配把 `"a,b".split(",")` 误当成一个字符串，输出框只剩 `a,b".split(","`，运行时就当普通文字原样打印。现在只有「整段确实是一个字符串字面量」时才去掉引号，表达式原样保留，方法调用能正常求值；`输出` 框的表达式识别也做同样处理。
- **`x = input()` 生成代码时被强行改成 `int(input())`**：流程图里输入框的转换方式虽然记住了，但生成 Python 代码时仍一律写成 `int(input(...))`，所以 `x = input("请输入姓名")` 这类代码转成流程图后再点「运行 Python」，输入「张三」会报「不是整数」。现在按输入框记住的 `int / float / str` 还原：`input()` 保持字符串，`int()` / `float()` 才做数字转换。

### 涉及文件
- `flowchart/index.html`（运行器、输入转换、存档字段、字符串字面量识别、循环回边 T 型汇合）
- `fix/newliu/`（独立静态版本地副本，未纳入版本库）
- `Tests/unit/flowchart-asset-paths.test.js`（新增 Pyodide 运行器与输入转换、循环回边 T 型汇合、卡通画板示例下拉的静态断言）

## 2026-11-07

### 新功能
- **独立静态版流程图（本地副本 `fix/newliu/`）**：把 `flowchart/index.html` 连同它依赖的 Ace 编辑器（`ace.js`、`ext-language_tools.js`、`mode-python.js`、`theme-twilight.js`、`snippets/python.js`）、`pyodide-loader.js`、`python-examples.js` 与 Pyodide 运行时复制一份到 `fix/newliu/`，脚本路径改成同目录相对路径，可脱离 ASP.NET 站点单独部署或放到任意静态目录使用。双击（`file://`）打开可直接画流程图、导入导出 XML；浏览器不允许 `file://` 加载本地 Python 引擎，「运行 Python」需通过 http 地址（如本地静态服务器）访问，页面会给出对应提示。该副本含 Pyodide 运行时（约 20MB），仅保存在本地工作区用于单独分发，不纳入版本库；仓库内仍以 `flowchart/` 为唯一源码。

### 问题修复
- **「清空」只清画布、不清 Python 代码**：点顶部「清空」后流程图消失，但右侧「Python 代码」区还留着原代码；如果正处于「✏️ 编辑」状态，点「✓ 完成」还会拿旧代码把流程图重新画回来。现在「清空」会同时清掉代码区（文本框与 Ace 编辑器都清），并复位「代码有改动」标记，退出编辑不再重建流程图；画布已空但代码区有内容时也允许清空。
- **嵌套循环的流程线共用一条车道**：双层 / 三层 `while` 生成流程图后，内外循环的回边都走左侧同一条车道（`x=180`），从判断框右侧下来的「否」分支也都走 `x=396`，两两重叠。现在按嵌套层数错开车道：回边每被包住一层就往外让 26px（双层：`154 / 180`，三层：`128 / 154 / 180`）；判断框被循环包住时，横向出线也按层数加长（双层：`422 / 396`，三层：`448 / 422 / 396`）。实测双层、三层嵌套流程图的连线不再有重叠线段。
- **循环流程图的分支线与回边叠在一起**：`x = 1 / s = 0 / while x<10: … print(s)` 这类带 `while` 的代码生成流程图后，回边（从循环体底部绕回判断框）在循环体中线 `x=300`、`y≈638` 拐弯，「否」分支又从判断框右边下来、经同一中线进入 `print` 框顶部（拐点 `y=632`），两条线重叠约 6px。现在循环块（`while` / `for`）底部额外预留 `LOOP_TAIL=40` 的竖向空间，「否」分支进目标顶部时先横移到中线、再保留 30px 竖段向下进入目标，拐点落在回边拐弯下方（实测 `y=664` vs `638`），两条线不再重叠；旧存档里的紧凑布局在导入时仍走「同侧横向进入」的兜底路径。
- **变量表不刷新**：运行窗口右侧的变量表原来只在点开窗口、执行输入框时更新，普通赋值（`x = 1`、`s = s+x`、`i = i+1`）不会刷新，所以 `x = 1 / s = 0 / while x<10 … print(s)` 这类例子单步观察时变量表一直是空的。现在每执行一个处理框都会同步刷新，单步能看到 `x=1 → s=0 → s=1 → x=2 …` 逐步变化，播放结束停在 `x = 10, s = 45`，输出 `45`，与 Python 一致。

### 界面优化
- **变量表列内容居中**：变量表表头与「变量 / 值」两列内容改为居中显示，和右侧其他信息块的排版保持一致。
- **判断框左右出线统一留 40px 水平段**：代码自动生成流程图时，判断框右侧「否」分支原来只横出 16px 就折向下，而左侧回边进入判断框前横移 40px，两侧不对称。现在判断框左右出线的基础水平段都是 40px（嵌套循环再按层数各加 26px），实测 `while` 例子的「否」分支为 `→40 ↓304 ←120 ↓30`、回边末段为 `→24 →16`（合计 40），`if/else` 两条分支同样各 40px。
- **嵌套图形用相近底色区分层级**：代码自动生成流程图时，`while` / `for` / `if` 内部（含多层嵌套）的图形（不只是判断框）改用同色系、深浅不同的底色，经典配色与彩色配色都生效。经典配色外层为 `#9DC3E6`，第 1 层 `#BBD7EE`、第 2 层 `#86B4DB`；彩色配色按图形类型各有一套（处理 `#dbeafe` / `#bfdbfe`、判断 `#fef3c7` / `#fde68a`、输入输出 `#ede9fe` / `#ddd6fe`、开始结束 `#d1fae5` / `#a7f3d0`），更深的层循环取色。手动改过填充色的图形仍以手动颜色为准；嵌套层数随 mxGraph 存档保存，重新打开保持配色。

### 涉及文件
- 流程图：`flowchart/index.html`
- 独立静态版：`fix/newliu/`（本地副本，未纳入版本库）
- 测试：`Tests/unit/flowchart-asset-paths.test.js`、`Tests/unit/python-examples.test.js`

## 2026-11-06

### 问题修复
- **Python 引擎在部分站点加载失败**：标准画板运行 Python 时提示 `Failed to fetch dynamically imported module: …/pyodide/pyodide.asm.mjs`。原因是有些站点（IIS / Mono XSP4 / 本地静态服务器）不把 `.mjs` 当脚本类型返回，浏览器会拒绝动态加载引擎模块。现在首次加载失败时会自动取回模块源码、包成 blob 模块重试，`.wasm` 与标准库仍按原路径加载，课堂运行不受影响；兜底也失败时给出「站点要有 pyodide 文件夹、`pyodide.asm.mjs` 能正常访问」的明确提示。
- **「运行流程图」认识列表和下标**：处理框里可以写列表赋值 `w = [68.4, 67.7, …]`，表达式支持 `w[i]`、`w[i+1]`、`w[-1]` 与嵌套列表；`print("第", i+1, "个数据", w[i], "超过范围")` 这类多参数输出按 Python 规则用空格拼接。原来遇到 `[` 就报「有不认识的符号」，现在下标越界会提示「这个列表只有 7 个元素」这类看得懂的话；空列表按 Python 规则视为假。
- **判断框支持 Python 链式比较**：`26<=w[i]<=130` 原来按 JavaScript 规则先算出左边真假再和 130 比，结果恒成立，导致流程图跑出来全是「正常」；现在按 Python 语义 `26<=w[i] and w[i]<=130` 计算，判断分支与真实 Python 结果一致。
- **代码面板与流程图运行逐行对齐**：用「编辑代码」生成流程图后，代码面板原先按用户代码原样显示、没有和流程图节点建立对应关系，运行时不会逐行出现/高亮。现在节点会记住自己来自代码的第几行，单步或播放时对应的 Python 行依次出现并高亮；`else:` 行单独按分支处理——只有判断走「否」时才出现并高亮，不再和 `if` 行一起提前冒出。
- **判断框支持幂运算 `**`**：表达式引擎新增 `**`（右结合，`-2**2` 按 Python 算作 -4），`(i%10)**3+(i//10%10)**3+(i//100)**3` 这类水仙花数判断不再报「看不懂 "*"」。同时把「运行流程图」的步数上限从 1000 提到 10000，100~999 这种要循环 900 次（约 3600 步）的例子能完整跑完，不会半路误报死循环。
- **学生端（student/newflowchart.aspx）与画板保持同步**：壳页每次请求都重新读取 `flowchart/index.html` 并注入 `__FC_CFG`，所以列表/下标、链式比较、`**`、代码逐行对齐、`else` 分支高亮这些改动在学生端同样生效（已验证 `/student/` 路径下脚本、`../pyodide/` 都解析正确，无 404）。另外补了两处只在学生端暴露的问题：① `print(a, b)` 的多参数现在随 mxGraph 存档保存（`fcOutArgs`，URL 安全 base64 编码，可安全通过 `uploadgraph.ashx` 写文件与 `.aspx` 读 `Wcode` 时的 `UrlDecode`），学生重新打开学案或载入教师范例后，代码面板不再出现 `print(第 i+1 个数据 …)` 这种没引号的错误代码，输出也恢复成「第 4 个数据 677 超过范围」；② 画板引用的 `pyodide-loader.js`、`python-examples.js` 加了版本号，避免学生机浏览器继续用缓存里的旧加载器、导致 `.mjs` 兼容兜底不生效。
- **顶部「运行流程图」改为先暂停、再让学生选择**：以前点一下就直接自动播放，学生来不及看。现在点击只打开运行窗口并停在起点（进度 0%，代码行全部可见），提示「点『▶ 播放』或『⏭ 单步』开始运行」；之后可以自己选单步逐句观察或播放看整体执行顺序，「重来」「暂停」「关闭」照旧。
- **连线折向下时箭头前多留一段竖线**：水平走线拐成竖向下箭头时，拐点原来固定在目标上方 16px，箭头容易贴着折角；现在空间够就固定留 30px（稍紧时按可用空间递减、最紧保底 16px，绝不越过起点），多条分支汇入「结束」等节点的向下箭头前都有一段完整的竖直流程线。拖动预览与正式绘制使用同一规则。
- **流程线选中效果与卡通画板对齐**：标准画板选中流程线后，线条变蓝加粗；每一段中点出现圆点拖动柄（可上下/左右推动该段）；两端出现小方块，拖到别的图形上即可改接（自动避开不能接入的端口，松开即记入撤销）；旁边红底 × 可直接删除这条线。之前点中线条只改选中状态、不会立即重绘，所以拖动柄要等下一次重绘才出现，现在点中当下就显示。

### 涉及文件
- 流程图：`flowchart/index.html`、`flowchart/pyodide-loader.js`
- 测试：`Tests/unit/flowchart-expr.test.js`（新增）、`Tests/unit/pyodide-loader.test.js`、`Tests/unit/flowchart-asset-paths.test.js`

## 2026-11-05

### 新功能
- **Mmake 工作台同步上游第六十轮**：`mmake/` 合入 `fix/mmake2` 的课堂功能，学生学案、只读预览、帮助中心静态入口共用同一份代码，全部入口同步生效。
  - **画笔**：新增「画笔」拓展设备与 10 个积木（落笔 / 抬笔 / 清空 / 图章 / 颜色增减与设置 / 粗细增减与设置），绘制内容直接留在舞台上，可配合「运动」积木画图。
  - **蓝牙**：新增 BLE HID 键盘 / 鼠标积木（连接状态、发送按键、鼠标移动），拓展库里可直接添加「蓝牙」设备并查看仿真状态。
  - **MQTT 物联网**：新增 SIoT / MQTT 连接、订阅、发布、收到消息等积木，配套本地虚拟消息总线 `mqtt-bus.js`，不连外网也能在课堂上演示发布与订阅。
  - **舞台存档**：角色、背景、情景与画笔轨迹通过 `ZKB.Stage.serialize / restore` 一并写入工程（`zkbmeta`），重新打开工程即可复原舞台。
- **官方 mxml 兼容增强**：新增 educore 系列映射（掌控板 3.0 蓝牙 HID、OLED、加速度计等），修正 `等待直到`、`input / answer`、音乐音符、SIoT 订阅与发布的映射；导入官方示例工程时条件子积木与参数口不再丢失。

### 升级增强
- **设备分类与介绍**：拓展库新增「画笔」「蓝牙」「MQTT」卡片与设备说明，工具箱按添加的设备生成对应分类；分类配色与设备 3D 缩略图同步更新。

### 涉及文件
- 工作台：`mmake/index.html`、`mmake/css/style.css`、`mmake/js/blocks-defs.js`、`mmake/js/devices.js`、`mmake/js/device-intro.js`、`mmake/js/toolbox.js`、`mmake/js/project.js`、`mmake/js/app.js`、`mmake/js/stage.js`、`mmake/js/stage-scene.js`、`mmake/js/sim-board.js`、`mmake/js/sim-engine.js`、`mmake/js/gen-python.js`、`mmake/js/gen-sim.js`、`mmake/js/wirelib.js`、`mmake/js/mqtt-bus.js`（新增）
- 测试：`Tests/unit/mmake-asset-paths.test.js`

## 2026-11-04

### 新功能
- **标准画板补齐编辑交互**：`flowchart/index.html`（学生端 `student/newflowchart.aspx`）选中图形后，右上角出现红色删除标识、右下角出现蓝色放大缩小标识，可直接删除或用鼠标拖拽调整图形大小；文字编辑后在画布空白处点一下即可保存。
- **流程线分段拖动**：卡通画板选中流程线后，每一段（水平 / 垂直）的中点都会出现蓝色拖动点；水平段可上下移动、垂直段可左右移动。贴着端口的线段拖动时，端口两头的位置保持不动，用一小段横 / 竖线把移动后的线段接出来；偏移量随作品一起保存。标准画板同样支持分段拖动，并在 mxGraph 存档里用 `fcSegs` 保存偏移量。
- **说明文字覆盖特效**：卡通画板拖动「说明文字」经过图形上方、尚未松手时，目标图形即显示蓝色描边与呼吸光晕（`absorb-target`）；松手成功覆盖后再叠加一次蓝色闪光（`absorb-flash`，约 0.5 秒）。标准画板效果一致。

### 问题修复
- **同一端口的多条流程线合并**：卡通画板原来会把从同一端口分出的线沿边分散，导致一个图形连到下方两个图形时两条线起点不同；现在出发和汇入都落在端口中心，多条线合在一起。
- **输入输出图形端口错位**：卡通画板「输入 / 输出」平行四边形的上下两个连接点原来各偏移半个斜边（`±k/2`），垂直方向不在一条线上；改为都取图形中轴线，与左右端口水平对齐的规则保持一致。

### 涉及文件
- 流程图：`flowchart/index.html`、`flowchart/cartoon.html`
- 测试：`Tests/unit/flowchart-asset-paths.test.js`

## 2026-11-03

### 新功能
- **手动判断校验**：标准画板与卡通画板运行流程图时，若条件能由当前变量算出真实结果而学生手动选错，弹窗提示「选择正确么？」并保留判断弹窗，等学生重新选择后才继续运行。
- **运行支持 `input()`**：处理框里的 `age = int(input('提示语'))` 这类语句会在运行到该框时弹窗让学生输入，并按 `int()` / `float()` 转换后参与后续判断；判断条件同时兼容 `if ...:`、`≥`、`大于 / 不低于 / 不超过` 等常见写法。

## 2026-11-02

### 新功能
- **学生端硬件模拟入口精简**：`student/mmake.aspx` 隐藏「示例」「教材」「同学作品」三个入口（`allowExamples:false`，`galleryUrl` 保持为空，教师示例不再注入）；`mmakegallery.aspx` 与 `mmakeview.aspx` 仍可按原链接直接访问。
- **版权信息按入口隐藏**：`student/mmake.aspx`（含教师预览）等嵌入 `__MMAKE_CFG` 的页面隐藏底部状态栏右侧版权文字；独立工作台 `/mmake/index.html` 仍保留版权与意见反馈入口。
- **清空按钮按范例状态切换**：`student/newflowchart.aspx` 注入新增的 `exampleXml`（教师范例独立于学生存档）；本课有范例时顶栏按钮显示「恢复范例」，点击可把画布重置为教师范例并清空撤销记录；没有范例时仍为「清空」。标准画板与卡通画板行为一致。
- **说明文字覆盖特效**：卡通画板拖动「说明文字」经过图形上方、尚未松手时，目标图形即显示蓝色描边与呼吸光晕（`absorb-target`）；松手成功覆盖后再叠加一次蓝色闪光（`absorb-flash`，约 0.5 秒）。
- **空白新工程引导**：学生首次进入且本课还没有保存作品时，画布保持空白，中央显示「从左侧拖入积木开始搭建」提示；放下第一块积木后提示自动消失，只读展示页不显示该提示。
- **卡通画板改为手动播放**：`flowchart/cartoon.html` 顶部「运行流程图」只展开运行面板并显示「先不运行，等待手动操作。」，由学生点「播放 / 单步」控制节奏；运行结束按钮由「再放一次」改为「播放」。

### 问题修复
- **浏览器缓存串账号**：学生页注入 `userKey`（学生号 + 学案号），`store.js` 的 localStorage 键与 IndexedDB 库按该标识分库；只读预览页 `readonly:true` 时不再读写本地缓存，换账号登录不再看到上一位同学的作品。
- **单步越过判断框后自动跑完**：卡通画板在单步模式下选择分支后会误把 `playing` 置为真，导致剩余流程自动运行到结束；现在记录 `stepMode`，选完分支只前进一格并停住，等学生继续点「单步」。
- **学生端顶栏文案统一**：「任务说明」「返回课程」「保存到平台」分别改为「查看学案」「返回学案」「在线保存」，与平台学案用语保持一致。
- **连接设备提示区分原因**：Web Serial 不可用时，`serial-link.js` 会区分「file:// 本地文件打开」「非 https/localhost 地址」「浏览器未提供 Web Serial」三种情况给出具体处理建议；其中非 https 站点点击「连接设备」时明确提示「此网站非https无法连接设备。」。

### 升级增强
- **工作台全量改名（hwsim → mmake）**：目录 `hwsim/` 改为 `mmake/`（与上游 Mmake 工程命名一致）；页面地址 `student/mmake.aspx`、`student/mmakegallery.aspx`、`student/mmakeview.aspx`、教师大屏 `teacher/mmakewall.aspx`、保存接口 `student/uploadmmake.ashx` 一并改名，类名、控件名与 `Works.SaveMmake` 同步；写入标识改为 `Wtype=mmake`、`Mfiletype=mmake`。按约定不迁移历史数据：旧记录的 `Wtype/Mfiletype` 仍为 `hwsim`，旧作品预览会回退为默认样式，外部保存的旧书签链接会 404。
- **HW 前缀统一为 Mmake**：宿主配置占位改为 `<!--MMAKE-CFG-->`、注入对象改为 `window.__MMAKE_CFG`；`App_Code/Common/HwTask.cs` 更名为 `MmakeTask.cs`（类名同步）；`host-bridge.js` 对外接口 `HW` 改为 `Mmake`；宿主桥的 `hw-*` DOM id / CSS 类与 `wirelib.js` 的 `hwThumb` 一并改为 `mmake-*` / `mmakeThumb`。

### 涉及文件
- 工作台：`mmake/`（原 `hwsim/`）、`mmake/host-bridge.js(.css)`、`mmake/js/{store,app,xfyun}.js`
- 学生端：`student/mmake.aspx(.cs)`、`student/mmakegallery.aspx(.cs)`、`student/mmakeview.aspx(.cs)`、`student/uploadmmake.ashx`
- 教师端：`teacher/mmakewall.aspx(.cs)`、`teacher/newhwadd.aspx.cs`、`teacher/newhwedit.aspx.cs`、`teacher/newhwshow.aspx.cs`、`teacher/courseshow.aspx(.cs)`、`teacher/helper.aspx`、`teacher/xfyun.aspx.cs`
- 公共类：`App_Code/Common/{MmakeTask,ViewPage}.cs`、`App_Code/Bll/Works.cs`
- 流程图：`flowchart/cartoon.html`
- 测试：`Tests/unit/mmake-asset-paths.test.js`、`Tests/unit/flowchart-asset-paths.test.js`

## 2026-11-01

### 新功能
- **新流程图课堂类型（Ltype=42）**：新增学生端 `student/newflowchart.aspx(.cs)` 与教师端 `newgraphadd` / `newgraphedit` / `newgraphshow`，活动按 `Mission.Mstyle` 选择画板、按 `Mission.Mflowgen` 决定「代码 ⇄ 流程图」开放范围；学生端以 `window.__FC_CFG` 内联注入配置，不再使用 iframe，页面弹窗、输入框与移动端手势行为保持一致。
- **标准画板与通用步骤画板**：`flowchart/index.html` 提供左侧常用图形/标签工具、运行面板（播放、单步、重来、速度、自动判断）与 Python 代码面板；`flowchart/cartoon.html`（通用步骤）提供自动对齐、一键排版、文字标签吸附合并、导入导出 XML，并可直接保存到平台。两个画板统一「开始/结束」圆角矩形（rx=12）、处理步骤直角矩形与直角折线。
- **Pyodide 真实 Python 运行**：新增 `flowchart/pyodide-loader.js` 统一封装引擎加载（并发去重、失败可重试、`file://` 明确报错、stdout/stderr 流式 UTF-8 解码、`input()` 注入、预留 `loadPackages` 扩展库入口），`pyodide/` 内置 0.27 运行时，课堂可离线使用完整语法与标准库；代码面板新增示例下拉（教师工具，学生端隐藏）与「检查代码」入口（默认隐藏）。
- **教师端入口与全局开关**：`teacher/helper.aspx` 静态链接新增「通用步骤」「新流程图」；`teacher/courseshow.aspx` 支持新建、查看、删除与编辑 Ltype=42 活动；`manager/setting.aspx` 新增「代码 ⇄ 流程图」全局开关（`website.xml` 的 `EnableFlowGen`，2 双向 / 1 只流程图→代码 / 0 都关闭）。
- **硬件模拟课堂类型（Ltype=43）**：新增 `mmake/` 静态工作台（Blockly 积木生成 MicroPython，支持虚拟仿真、舞台与 Chromium 浏览器 WebSerial 连真机上传）与 `mmake/host-bridge.js` 平台宿主桥；学生端 `student/mmake.aspx(.cs)` 以薄壳方式注入 `window.__MMAKE_CFG`（工程、保存地址、返回地址、任务说明、自动保存间隔），每 60 秒自动保存，离开页面前用 `sendBeacon` 兜底。教师端新增 `teacher/newhwadd` / `newhwedit` / `newhwshow`，可按环节打开「允许学生互看作品」（`Mission.Mshare`）与「大屏展示」（`Mission.Mshow`）；教师上传的示例工程会出现在学生端「示例」菜单，自动保存按固定文件名覆盖，不随 60 秒保存累积旧文件。
- **硬件模拟互看与大屏**：新增学生端 `student/mmakegallery.aspx(.cs)`（本班作品列表）与 `student/mmakeview.aspx(.cs)`（只读预览，积木不可编辑、不能保存、不能连真机），教师端 `teacher/mmakewall.aspx(.cs)` 提供 15 秒自动刷新的大屏展示；作品保存时同时落盘 `.mxml` 工程、生成的 MicroPython 代码与积木工作区 PNG 缩略图，`App_Code/Common/ViewPage.cs` 支持按缩略图预览 `Wtype=mmake`。
- **硬件模拟 v2：教材示例**：补齐 `mmake/js/textbook-examples.js`，按湘科版六年级上册（认识掌控板、传感器探秘、智能控制）与下册（智能小车、创意作品、综合实践）编排 18 个活动，共 6 个单元；示例以 MicroPython 源码存储，载入时由 `ZKB.Py2Blocks.parse` 反解成积木，学生可直接修改、运行或上传真机。示例内容为项目组自建，教师可按教材逐条校对。有数据时顶部「教材 ▾」入口自动放出（`host-bridge.js` 的 `applyCapabilities`），数据为空时保持隐藏。
- **硬件模拟 v2：讯飞 AI 按教师账号配置**：新增教师端 `teacher/xfyun.aspx(.cs)`「讯飞 AI 技能设置」，按教师账号保存 APPID 与语音/文字/图像三组 APIKey、APISecret；学生进入该教师的硬件模拟学案时，`student/mmake.aspx.cs` 按「学案 → 课程 `Chid` → `Teacher.Txfyun`」取出凭据并以 `window.__MMAKE_CFG.xfyun` 注入，`mmake/js/xfyun.js` 优先使用宿主凭据（不落学生浏览器存储）；学生端 `allowAI:true` 可真实调用 AI 能力，同时 `allowAIConfig:false` 隐藏「⚙ AI 设置」入口，避免学生看到或改动教师的 Key。
- **硬件模拟 v2：WebSerial 真机与 3D 视图**：`mmake/js/serial-link.js`（连接、raw REPL、上传运行）与 `mmake/js/board3d.js`（3D 掌控板 + 扩展板 + 拖拽连线）已随工作台提供；`host-bridge.js` 新增能力自检，在 `navigator.serial` 不可用时记录「请用 Chrome / Edge 且 https 或 localhost」提示，虚拟仿真与舞台不受影响。

### 问题修复
- **新流程图保存失败**：保存请求补齐 `exml` 字段，避免服务端 `@Wdict` 未传值导致 SQL 报错；`Works.SaveGraph` 支持 `thumb`（画板方言 XML）与 `png`（base64）两种缩略图来源，并对宽高与空值做容错，旧客户端行为不变。
- **学生端画板工具栏与宿主按钮消失**：`flowchart/index.html` 的外部脚本改用 `../flowchart/` 前缀，修复被 `student/newflowchart.aspx` 以 `/student/` 路径原样输出时脚本 404、进而整段初始化中断的问题。
- **学生端顶栏精简**：学生页不再显示「示例」下拉与「导出 XML / 导入 XML」（均为教师工具，模拟学生预览也不显示）。
- **通用步骤文字标签吸附**：文字标签拖到图形上改为替换图形文字并删除标签本身，修复标签残留与图形被误删。

### 升级增强
- **数据库迁移 1.9.4.26 / 1.9.4.27**：`Mission` 增加 `Mcode`（代码实例）、`Mflowgen`（学案级代码⇄流程图开关）、`Mstyle`（画板样式：0 标准 / 1 通用步骤）；均为幂等加列，未执行迁移时相关下拉项自动隐藏，老库可正常使用。
- **数据库迁移 1.9.4.28**：`Mission` 增加 `Mshare`（允许学生互看作品）与 `Mshow`（允许大屏展示），由 `App_Code/Common/MmakeTask.cs` 单列按需读写；迁移未执行时两个开关自动禁用并提示，硬件模拟活动本身仍可正常使用。
- **数据库迁移 1.9.4.29**：`Teacher` 增加 `Txfyun`（NVARCHAR(MAX)，按教师账号存讯飞 AI 凭据 JSON），由 `App_Code/Common/XfyunTask.cs` 单列按需读写；迁移未执行时教师端「讯飞 AI 设置」提示并禁用保存，学生端 AI 退回模拟演示，硬件模拟其余功能不受影响。
- **静态资源 MIME**：`web.config` 与 `web.config.docker` 补充 `.wasm`（`application/wasm`）与 `.mjs`（`text/javascript`），保证 IIS / Mono 下 Pyodide 与 ES Module 正常加载。

### 涉及文件
- 学生端：`student/newflowchart.aspx(.cs)`（新增）、`student/program.aspx.cs`、`student/Scm.master.cs`、`student/mytotal.aspx.cs`
- 教师端：`teacher/newgraphadd.aspx(.cs)`、`teacher/newgraphedit.aspx(.cs)`、`teacher/newgraphshow.aspx(.cs)`（新增）、`teacher/courseshow.aspx(.cs)`、`teacher/helper.aspx`、`teacher/start.aspx.cs`、`manager/setting.aspx(.cs)`
- 画板与引擎：`flowchart/index.html`、`flowchart/cartoon.html`、`flowchart/pyodide-loader.js`、`flowchart/python-examples.js`、`pyodide/`（新增本地运行时）
- 公共类与配置：`App_Code/Common/FlowTask.cs`（新增）、`App_Code/Common/XmlHelp.cs`、`App_Code/Bll/{Courses,Works}.cs`、`App_Code/Utility/{UpdateGrade,DbMigration}.cs`、`web.config`、`web.config.docker`
- 测试：`Tests/unit/{pyodide-loader,python-examples,flowchart-asset-paths}.test.js`（新增 35 个用例，单元测试共 139 个全部通过）
- 硬件模拟：`mmake/`（新增工作台与 `vendor/blockly/`）、`mmake/host-bridge.js`、`mmake/host-bridge.css`（新增）、`student/mmake.aspx(.cs)`、`student/uploadmmake.ashx`、`student/mmakegallery.aspx(.cs)`、`student/mmakeview.aspx(.cs)`、`teacher/newhwadd.aspx(.cs)`、`teacher/newhwedit.aspx(.cs)`、`teacher/newhwshow.aspx(.cs)`、`teacher/mmakewall.aspx(.cs)`（新增）、`teacher/courseshow.aspx(.cs)`、`teacher/helper.aspx`、`teacher/start.aspx.cs`、`student/program.aspx.cs`、`student/Scm.master.cs`、`student/mytotal.aspx.cs`、`App_Code/Common/MmakeTask.cs`（新增）、`App_Code/Common/ViewPage.cs`、`App_Code/Bll/{Courses,Works}.cs`、`App_Code/Utility/{UpdateGrade,DbMigration}.cs`
- 硬件模拟 v2：`mmake/js/textbook-examples.js`（教材示例数据）、`mmake/js/xfyun.js`（宿主凭据优先）、`mmake/host-bridge.js`（`allowAIConfig` 与能力自检）、`mmake/index.html`、`student/mmake.aspx.cs`、`teacher/xfyun.aspx(.cs)`（新增）、`teacher/helper.aspx`、`App_Code/Common/XfyunTask.cs`（新增）、`App_Code/Utility/{UpdateGrade,DbMigration}.cs`
- 测试：`Tests/unit/mmake-asset-paths.test.js`（共 22 个用例）

## 2026-10-30 (v2.0.0.8)

### 版本发布
- **v2.0.0.8.20261030184909 发布**：将 dev 分支全部更新合入 master 发布线（上一发布线版本为 v2.0.0.7）。
- 本次版本包含 2026-09-28 至 2026-10-30 的全部更新，重点内容：
  - 新功能：自定义座位与环境视图（按班级拖拽保存座位布局、上课页环境视图、列间距留白、签到偏好记忆）、快捷评语管理增强（支持 emoji 图标与负分）、数据收集表大屏/批阅打分与盲评投影、学案阅读倒计时、3D 作品在线预览（glb/gltf/stl）、AI 密钥按教师账号与班级绑定、检测练习子系统（examext）直连平台题库、题库拖拽题型、学案与活动编辑器记忆上次编辑器模式。
  - 问题修复：评价控件页面级注册避免部署环境解析失败、学案/课程正文统一 Markdown 渲染并放开图片宽度、锁定成员退组按班级持久化、新增学生预填学号算法优化、docx 作品预览留白修复、未签到名单自适应等宽网格布局、总评折算字段修正、版本更新检查带时间戳误报消除等。
  - 升级增强：数据库升级链路补充并更新至 1.9.4.25（新建 SeatLayout、SeatLayoutItem、SeatColGap 表，补充 Teacher.Hsignsort、Teacher.Hscoreweight 等字段）；更新站点基础配置与本地化静态资源。
- 详细条目见下方 2026-09-28 至 2026-10-26 各日期段落，完整发布说明见 `docs/releases/RELEASE_NOTES_2026-10-30.md`。

## 2026-10-26

### 新功能
- **自定义座位与环境视图**：新增 `teacher/zuowei.aspx(.cs)`，按班级用拖拽方式把学生放入「行 × 列」格位并保存（`SeatLayout` / `SeatLayoutItem`）；`teacher/start.aspx(.cs)` 新增 `RBsort=4`「环境视图」，按已保存布局渲染当天签到学生，布局外的学生追加到末尾，未保存布局时回退按学号排序的普通列表。
- **座位列间距**：`start.aspx` 在机房/环境视图提供「列间距」数字设置，按「班级 + 视图」保存到 `SeatColGap`，用于在保持表格宽度的前提下单独拉大某两列之间的留白，方便快速定位学生。
- **签到视图偏好记忆**：新增 `Teacher.Hsignsort`，`start.aspx` 优先读 `Session`、其次读教师偏好；切页返回或退出重新登录后仍保持上次选择的视图，不再每次回落到机房视图。
- **快捷评语管理增强**：`teacher/scoresettings.aspx(.cs)` 支持为快捷评语设置图标（内置常用 emoji 选择器）、录入负整数分值、通过下拉选择要修改/删除的条目；`start.aspx` 工具条新增「管理快捷评语」入口，批量评价增加防重复提交令牌。
- **开始页提交统计补齐**：`start.aspx` 学生卡片新增作品数色点，并按当前学案累计作品数、数据收集表提交数与整课评价提交状态；`student/qfc.ashx` 提交成功后同步更新当天 `Signin.Qwork`，收集表不再因只写 `QfData` 而在开始页漏统计。
- **数据收集表盲评与未交名单**：`teacher/qfdetail.aspx(.cs)` 支持「显示姓名」开关（关闭时以「作品1、作品2…」代替）和「显示未上交名单」，用红底/灰底区分「已签到未交」与「今天未签到」，便于投屏盲评和课堂催交。
- **学案阅读倒计时**：`student/description.aspx` 增加 30 秒阅读倒计时，倒计时结束且已选星级后才允许点击「确定」；切换标签页时暂停、返回继续，并用 `sessionStorage` 保留剩余进度。

### 问题修复
- **快捷评语写入失败仍提示成功**：`App_Code/Bll/GaugeScoreOption` 在 `Insert` 返回 0（底层 `SqlHelper` 吞异常）时显式返回失败；`scoresettings` 保存后重新从数据库加载列表，避免页面显示成功但数据实际未落库。
- **快捷评语分值符号处理**：`teacher/attitude.aspx.cs` 加分项按录入值（允许负数）处理，扣分项统一取负，修复加减分项混用时的符号错误。
- **学习进度页自动刷新残留**：移除 `teacher/learnrate.aspx(.cs)` 的隐藏刷新按钮与 `js/learnrate.js`，该页不再每 5 秒自动回发，减少课堂高峰的无谓请求。

### 升级增强
- **数据库迁移 1.9.4.23 / 1.9.4.24 / 1.9.4.25**（`UpdateTable1954/1955/1956`）：新建 `SeatLayout`、`SeatLayoutItem`、`SeatColGap` 三张表，并为 `Teacher` 增加 `Hsignsort` 字段；均使用 `IF NOT EXISTS` 幂等判断，可在 `upgrade.aspx` 重复执行。

### 涉及文件
- 座位与上课页：`teacher/zuowei.aspx(.cs)`（新增）、`teacher/start.aspx(.cs)`、`css/theme/teacher/start-card.css`
- 评价与评语：`teacher/scoresettings.aspx(.cs)`、`teacher/attitude.aspx.cs`、`teacher/signinmanage.aspx`、`App_Code/{Bll,Dal}/Teacher.cs`、`App_Code/Bll/GaugeScoreOption.cs`
- 收集表：`teacher/qfdetail.aspx(.cs)`、`student/qfc.ashx`、`App_Code/{Bll,Dal}/Signin.cs`
- 学生端：`student/description.aspx`
- 迁移与清理：`App_Code/Utility/{UpdateGrade.cs,DbMigration.cs}`、`teacher/learnrate.aspx(.cs)`、`js/learnrate.js`（删除）

## 2026-10-21

### 新功能
- **学生导航完成标识扩展到评价与收集表**：`student/Scm.master(.cs)` 将已完成的本课评价（`Ltype=41`）、完成自评的活动（`GaugeFeedback.Frole=0`）与已提交的收集表（`QfData`）并入完成集合，导航显示完成勾。评价类改用琥珀色内联 SVG 勾，避免 `U+2714` 被系统 emoji 字体接管后颜色失效；作品与收集表仍用绿色勾，教师可一眼区分「交了作品」和「做了评价」。
- **学期汇总入口**：`pingjia/pingjia.aspx(.cs)` 在「学期查询」旁新增「学期汇总」按钮，携带当前年级/班级跳转 `teacher/gaugeterm.aspx`，减少教师重复选择班级。
- **学案候选与学期卡片统一口径**：新增 `App_Code/Common/CoursePick.cs`（过滤与排序和 `teacher/course.aspx`「我的学案」保持一致）与 `CourseCard.cs`（三上至六下 8 个学期选项卡、正方形学案卡片、作业完成度、按 `Skdj` 上课登记判定「正在学」），供 `teacher/gaugesum.aspx`、`teacher/gaugeterm.aspx`、`student/mycoursegauge.aspx` 复用，避免各页自定义条件造成学案漏列或错列。

### 问题修复
- **收集表提交未计入课堂参与统计**：`student/qfc.ashx` 提交成功后补登 `Bll.MenuWorks.MarkDone`（按 `Ltype=40` 与收集表 id 反查 `Lid`），使 `teacher/learnrate.aspx` 的参与统计包含收集表；补登失败被捕获，不影响提交结果。
- **评价控件在部分部署环境解析失败**：为使用 `GaugeSetup` / `GaugePanel` 的 32 个页面补页面级 `<%@ Register %>` 指令，不再只依赖 `web.config` 的 `<pages><controls>` 全局注册；当目标环境未加载该配置节（如沿用旧 `web.config` 或 Mono/XSP 覆盖配置）时，页面不会再因未知前缀抛解析异常。

### 升级增强
- **Qf 计分补列脚本**：新增 `database/upgrade_qfscore_1931.sql`，提供 `QfTask.Qaswork/Qfull`、`QfData.Dscore/Dfull` 的幂等补列与核对查询，内容与迁移 1.9.4.19 等价，便于运维手动执行或排查。
- **`website.xml` 补充 `UnSignScore`（默认 30）**：便于学校按需调整未签到扣分；代码侧仍有默认值兜底，旧配置不受影响。

### 涉及文件
- 学生端：`student/Scm.master`、`student/Scm.master.cs`、`student/qfc.ashx`、`student/mycoursegauge.aspx(.cs)`、`css/theme/student/course-card.css`
- 教师端：`pingjia/pingjia.aspx(.cs)`、`teacher/gaugesum.aspx.cs`、`teacher/gaugeterm.aspx.cs`、`teacher/{ware,console,program,html,graph,kitymind,pixel,python,qrcode,topic,txtform,mission,excel}add|edit.aspx`、`teacher/qfshow.aspx`
- 学生端补充：`student/{console,program,qfshow,showmission,topicdiscuss,txtform,ware}.aspx`（页面级控件注册）
- 公共类：`App_Code/Common/CourseCard.cs`、`App_Code/Common/CoursePick.cs`（新增）
- 脚本/文档：`database/upgrade_qfscore_1931.sql`、`docs/help/README.md`、`docs/help/teacher-gauge.md`、`docs/help/teacher-qf.md`、`help/teacher-gauge.html`、`website.xml`

## 2026-10-18

> 本轮按 `fix/` 补丁包合并「上课开始页（teacher/start.aspx）界面改造」线，**只取 start 线相关文件**（课堂评价系统 / 数据收集表等其它线暂不引入）。合并遵循「以补丁为准 + 保留本机增量」，未整包覆盖。

### 新功能
- **上课开始页（`teacher/start.aspx`）界面改造（T1–T11）**：
  - **学生卡片**（T3/T10）：签到名单由旧 `div` 列表改为三行卡片（姓名 + 组图标 + 表现分胶囊 / 座位·学号·组号 / 作业分），左侧 4px 完成度色条，作业分显示为红色 `🖊分数`，机器号改为深红 `#991b1b`；**列数仍由服务端 `RepeatColumns` 决定**（机房视图按 `sctm.Column`，表格行优先渲染，机房行列保真，未用 JS 重排），窗口收窄时按宽度逐级收起座位/学号并在 tooltip 保留信息。
  - **多选批量评价**（T5/T7）：卡片左上勾选框 + 工具条「已选 N / 快捷评语 / 分值数字框 / 应用（累加）/ 撤销上次 / 清空」；撤销按本地 undo 栈反向下发，可恢复原评语；单人弹窗为**累加**口径。
  - **按学号评（未签到也能评）**（T6）：`Dal.Signin.EnsureManualSignin` 按 `Qsid+年/月/日` 造 `Signin` 行并打 `Qmachine='手动评价'` 标记；学生迟到登录时标记被真实机器名覆盖、分数保留；「今天签到的同学」与已签到人数均排除该标记。
  - **学号简洁视图**（T9）：`RBsort=1` 时一行 10 人只显示姓名/学号/机器号，新增「未签到也排入名单」开关（依赖 T6 造行）。
  - **疑似换位置提示**（T11）：按「座位号数字 = 学号末两位」判据算出疑似名单，卡片橙色高亮，仅提示不改数据。
  - **上课超时自动释放**（T1）：`Page_Load` 每 2 分钟回发时，若「最近一次上课登记」超过阈值（`website.xml` 的 `TeachingAutoReleaseMinutes`，本次发 60）则自动下课（清 `Session[Hid+"teaching"]` + `Room.Rset=0`），并新增「下课」按钮；**未新增任何列**。
  - **切页回来学案显示不对**（T2）：`Dal.Room.GetCurrentTeachingClass` 的 SQL 补带 `Rcid`，命中上课班级时按 `Rcid` 选中 `DDLCid`。
  - **学案下拉标注**（v67/v68）：下拉项标注【已学】/【未学】，默认选中「已学最后一课的下一课」。
- **评价弹窗改版（T4/T8）**：`js/attitude-modal.js` 弹窗宽度 400→620、评语改 4 列、高度自适应（上限 70vh，超出内部滚动）；`teacher/attitude.aspx(.cs)` 弹窗内点评语为**累加**该分值（实时显示「本次 +N / 累计 M」），并新增「本次评价明细」列表可逐条删除。

### 问题修复
- **快捷评语/评分项分值读取统一 `Math.Abs`**：`attitude.aspx`、`signinmanage.aspx`、`scoresettings.aspx` 的 `data-score` 与显示统一用 `Math.Abs(Convert.ToInt32(Eval("score")))` 配合符号前缀，避免扣分项显示成 `--1`；`ScoreOptions` 从 `website.xml` 读取（此前该 key 不在文件里，`SetValue` 静默失败、自定义加减分项存不下来）。
- **评语累加被 `Qnote` 字段截断**：`Signin.Qnote` 由 `nvarchar(50)` 扩到 `200`，并在写入端加 `LEFT(...)` 截断保护（见迁移 1.9.4.17）。
- **`XmlHelp` 读取含注释的 `website.xml` 抛异常**：`GetValue`/`SetValue` 遍历子节点时跳过非元素节点（`XmlComment`），避免强转抛错。

### 升级增强
- **数据库迁移 1.9.4.17：`Signin.Qnote` 扩到 `NVARCHAR(200)`**（`UpdateGrade.UpdateTable1948`，幂等：读 `sys.columns` 长度，`nvarchar` 的 `max_length` 为字节数，≥400 直接返回）。
- **数据库迁移 1.9.4.18：新增课堂表现分逐条明细表 `SigninScore`**（`UpdateGrade.UpdateTable1949`，幂等：表已存在直接返回；供单人评分页逐条加/删并回退分值）。
- ⚠️ **迁移号说明**：本机迁移号 `1.9.3.2/1.9.3.3` 已被占用（AIChatLog / QfData.Dscore），故补丁里的 Qnote / SigninScore 顺延为 **1.9.4.17 / 1.9.4.18**（补丁原为 1.9.3.2 / 1.9.3.3，未照搬）。
- **`website.xml` 新增 `ScoreOptions`（默认 12 条）与 `TeachingAutoReleaseMinutes`（60）**；其余键（含本机 3D、`EnableGroupChat=true`、`UITheme`、localdb 连接串等）保持本机值不变。

### 涉及文件
- 页面：`teacher/start.aspx`、`teacher/start.aspx.cs`、`teacher/attitude.aspx`、`teacher/attitude.aspx.cs`、`teacher/signinmanage.aspx`、`teacher/scoresettings.aspx`
- 脚本/样式：`js/attitude-modal.js`、`css/theme/teacher/start-card.css`（新增）
- 业务层：`App_Code/Bll/Skdj.cs`、`App_Code/Bll/Signin.cs`
- 数据层：`App_Code/Dal/Skdj.cs`、`App_Code/Dal/Signin.cs`、`App_Code/Dal/Room.cs`
- 工具/迁移：`App_Code/Common/XmlHelp.cs`、`App_Code/Common/XmlHelpCore.cs`、`App_Code/Utility/UpdateGrade.cs`、`App_Code/Utility/DbMigration.cs`
- 配置：`website.xml`

### 新功能（第二轮：课堂评价系统 / 数据收集表配套版）
> 承接上一条 start.aspx 改造，本轮整包引入 `fix/` 补丁的「课堂评价（Gauge）+ 数据收集表（Qf）」配套版，同样遵循「以补丁为准 + 保留本机增量」，**只取 Gauge/Qf 相关文件与 hunk**，未整包覆盖。

- **教师端环节自评配置（GaugeSetup）**：在 `teacher/{ware,console,program,html,graph,kitymind,pixel,python,qrcode,topic,txtform,mission,excel}add|edit` 等 24 个内容增/改页的「基础设置」面板注入 `<ucGauge:GaugeSetup ID="ctlGauge" />`，保存时调用 `ctlGauge.SaveTo(...)` / `SaveByLxid(...)` 把环节的评价配置写入 `GaugeTask`；`web.config` 注册全局 `ucGauge` 前缀（`teacher/controls/GaugeSetup.ascx`）。新增页用 `int newLid = lbll.Add(lmodel); SaveTo(newLid, …)`，编辑页在 `Page_Load` 调 `LoadByLxid/LoadFrom` 回填。
- **学生端自评/互评卡片（GaugePanel）**：`student/{console,program,topicdiscuss,txtform,showmission,ware}.aspx(.cs)` 注入 `<ucGaugePanel:GaugePanel ID="ctlGauge" />`，在提交作品后按 `Bind`/`BindReady` 显示本环节的学生自评（`web.config` 前缀 `ucGaugePanel`，`student/controls/GaugePanel.ascx`）。
- **导航与入口**：`teacher/Teach.master` 增「学生自评 / 学案评价汇总 / 学期评价汇总」三项（`gaugeshow.aspx`、`gaugesum.aspx`、`gaugeterm.aspx`）并接入 section 高亮；`student/Scm.master.cs` 增 `case "40"`（数据收集表 `qfshow.aspx`）与 `case "41"`（整课评价 `student/gauge.aspx`）；`teacher/courseshow.aspx(.cs)` 增「整课评价」入口（`HeroGaugeLink`/`LinkBtnWholeGauge`）与 40/41 类型分支；9 个 `*show.aspx(.cs)` 增「查看学生自评」入口 `LinkGauge`（指向 `gaugeshow.aspx?cid=`）。
- **评价数据页**：`teacher/workcheck.aspx(.cs)` 增「环节自评分」列（`Labelself`，复用 `GaugeCidReport`）；`teacher/gaugeitem.aspx(.cs)` 增「素养类型」列（`GaugeDim` 归轴，条目文本行首方括号）。
- **数据收集表配套 API**：`App_Code/{Dal,Bll}/QfData` 增 `GetScoreByCid/FillFullByQid/MaxScoreByQid`；`QfTask` 增 `Qaswork`（是否算作品）/`Qfull`（标准满分）、`QfData` 增 `Dfull`（满分快照）；`Submit` 时按支架 JSON（`Common.QfScore.TryParse`）解析得分回填。

### 升级增强（Gauge/Qf 迁移）
- **迁移 1.9.4.19**（`UpdateTable1950`）：`QfTask` 加 `Qaswork BIT DEFAULT(0)`、`Qfull INT DEFAULT(0)`；`QfData` 加 `Dfull INT DEFAULT(0)`；**`QfData.Dscore` 由 `int NOT NULL default -1` 改为可空**（摘除默认约束 + `alter column ... int null` + `-1→NULL`），使「NULL=未判分」与既有 `Dscore>=0` 判断口径兼容；并调 `BackfillQfScore` 用 `QfScore.TryParse` 回填历史行。
- **迁移 1.9.4.20**（`UpdateTable1951`）：新建 `GaugeTask` 表（`Thid/Tterm/Tcid/Tlid/Tmid/Tltype/Tself/TselfGid/TselfItems/Tpeer/TpeerGid/TpeerItems/Tdate`）+ 索引 `IX_GaugeTask_Tlid`；`GaugeFeedback` 加 `Frole`(默认 1)/`Fterm`/`Flid` 并回填 `Frole=1`；加宽 `GaugeItem.Mitem`→`nvarchar(200)`、`Gauge.Title`→`200`、`GaugeFeedback.Fselect`→`500`。
- **迁移 1.9.4.21**（`UpdateTable1952`）：再次回填 `GaugeFeedback.Frole`。
- ⚠️ **迁移号说明**：补丁原编号与本机已占用的 `1.9.3.x` 冲突，故按本机序列顺延为 **1.9.4.19 / 1.9.4.20 / 1.9.4.21**。`sql/learnsite.sql` 同步补 `GaugeTask` 建表 + 索引（供新装库）。

### 问题修复
- **`Works.GetGroupWorks` 签名统一**：`App_Code/{Dal,Bll}/Works.GetGroupWorks` 由 `(int Sgroup)` 改为 `(int Sid, int Wmid)`（按 `Sid` 反查 `Sgroup` 并按 `Sgrade/Sclass` 三收口、参数化 SQL），`student/showmission.aspx.cs` 的 `showgroupWork` 改为传 `cook.Sid`，避免按组号取错表。
- **`Computer.TimePassed()` 空值兜底**：登录时间为空或非合法时间（教师页 / 升级前旧 Cookie）时返回 0，不再抛 `ArgumentNullException`。
- **`Bll.GaugeFeedback` 字段补齐**：`App_Code/{Model,Dal,Bll}/GaugeFeedback` 采纳补丁的超集版本（`Frole/Fterm/Flid/Fsid` + `GetListByLidRole/DeleteByFlid/GetListByNum/DeleteByLid`），并在 `BllDataTableMappers.MapGaugeFeedbackList` 补回对应映射；`App_Code/Utility/DbHelperSQL.cs` 采纳补丁版（提供 `WidenColumn` 等）。

### 涉及文件（节选）
- 新增：`teacher/{gaugeset,gaugeshow,gaugesum,gaugeterm,gaugewhole,qfshow}.aspx(.cs)`、`teacher/controls/{GaugeSetup.ascx(.cs)}`、`student/{gauge,mycoursegauge,qfshow}.aspx(.cs)`、`student/controls/GaugePanel.ascx(.cs)`、`student/{gauge-save,gaugewhole-save}.ashx`、`App_Code/{Bll,Dal,Model}/GaugeTask.cs`、`App_Code/Bll/GaugeReport.cs`、`App_Code/Common/{GaugeConfig,GaugeDim,GaugeItems,GaugeRadar,GaugeScore,QfScore}.cs`、`css/theme/{teacher,student}/gauge-*.css`、`js/gauge-panel.js`、`js/gaugeterm.js`
- 修改：上述 24 个 `teacher/*add|edit`、6 个 `student/*` 页、`teacher/Teach.master`、`student/Scm.master(.cs)`、`teacher/courseshow.aspx(.cs)`、9 个 `*show.aspx(.cs)`、`teacher/workcheck.aspx(.cs)`、`teacher/gaugeitem.aspx(.cs)`、`App_Code/{Dal,Bll}/QfData.cs`、`{Dal,Bll,Model}/QfTask.cs`、`App_Code/Utility/{UpdateGrade.cs,DbMigration.cs}`、`web.config`、`website.xml`、`sql/learnsite.sql`

### 显示链路静态核查（收尾验证，未改动任何代码）
> 目的：确认 Gauge/Qf 合并后各页面无「显示类」回归。方法：全站静态扫描 + 全站 `aspnet_compiler` 预编译（0 错误）。结论：**合并范围内无回归**。

- **SkinID 核查（运行期白屏/黄页高发点）**：全站页面用到的 SkinID（`LabelMsgRed`、`GVmission`、`GridViewInfo` 等 36 个）全部在 `App_Themes/{Teacher,Student}/SkinFile.skin` 中有定义，无缺失。
- **CSS `<link>` 核查（按浏览器语义：`..` 在站点根截断）**：teacher 全站与合并新增页的 `<link href>` 全部可解析到实际文件（含 `/css/theme/teacher/{gaugeitem,gauge-show,workcheck}.css`）。`teacher/controls/GaugeSetup.ascx` 的 `../css/theme/teacher/gauge-setup.css` 按宿主页目录（均在 `/teacher/` 下）解析为 `/css/theme/teacher/gauge-setup.css`，正常，无需改。
- **图片/字体 `url()` 核查**：合并范围内（`teacher/*` 与改动的 student 页）**0 缺图**。扫出的其余缺项均为既有第三方/遗留资源（`plugins/canvas-editor` 用根相对 `/canvas-editor/...`、`plugins/luckysheet`、`plugins/canvas-ppt`、`wuziqi`、`ai/handnum` jquery-ui、`js` bootstrap glyphicon、`mxgraph`、`css/theme/student` 背景图、`webform` summernote），与本次合并无关。
- **遗留缺口（真缺，属历史遗留，不在合并范围）**：21 个 student 编辑页引用 `../deepseek/all.min.css`，但仓库根无 `deepseek` 目录、全库无 `all.min.css` → 该 FontAwesome 样式表缺失。影响评估：
  - 涉及页：`draw、excel、handnum、htmledit、htmleditor、iframe、markdown、mqtt、mxgraph、pixel、pptist、programing、pythonblock、pythonblockly、qrcode、sokoban、style、website、webstore、webstoresql、word`。
  - 其中 4 页（`htmledit、htmleditor、pythonblock、pythonblockly`）另链了**可用**的本地 `../code/css/font-awesome.min.css`（FA 4.7.0，`code/fonts/fontawesome-webfont.*` 齐全）→ 图标**实际不受影响**。
  - 其余 **17 页**：`<i class="fa fa-...">` 均带文字标签（保存作品/返回学案/撤销…），缺失仅使**图标空白**，文字与功能不受影响（纯装饰性）。
  - 例外：`mxgraph` 用 `fa-book-open`，该名称为 FA5 才有，FA4.7 中不存在，即便补 FA4 样式表也仍空白。
  - 可选修复（**本次未执行**）：将上述 `../deepseek/all.min.css` 改指仓库内已可用的 `../code/css/font-awesome.min.css`（`student/python.aspx` 即为此写法）。
- ⚠️ 说明：`fix/` 与 `_bak/` 目录**不要随站点发布**（`fix/web.config` 含 `MachineToApplication` 节会导致 `ASPCONFIG` 预编译错误）；线上仅发布站点根内容。

## 2026-10-16

### 新功能
- **学生端学案/课程正文统一 Markdown 渲染**：`student/showcourse.aspx`、`student/description.aspx` 接入 `js/content-show-markdown.js`（配合 `markdown/lib/marked.min.js`、`content-show-markdown.css`），与 `student/showmission.aspx` 使用同一套 Markdown 渲染规则；`description.aspx` 移除原先强制图片 `max-width:500px` 的定时脚本，正文图片改由 Markdown 样式统一控制（最大宽度 100%、圆角），避免宽图被压小、窄图被拉伸。
- **教师编辑页记住上次使用的编辑器并增强 Markdown 识别**：`js/courseedit.js`、`js/missionedit.js` 按学案/活动把上次保存所用的编辑器记入 `localStorage`，再次打开编辑页时优先恢复该编辑器（不再对已有学案/活动一律回落到默认 KindEditor）；同时扩充 Markdown 自动识别规则（图片、引用、加粗、表格、分隔线），并新增 `looksLikeMarkdownContent` 先剥离 `<style>/<script>/<br>` 与 HTML 标签再判定，避免被 KindEditor 包裹过的 Markdown 再次编辑时被误判为非 Markdown。`teacher/courseedit.aspx`、`teacher/missionedit.aspx` 的脚本引用追加 `?v=20261012` 破缓存。

### 问题修复
- **新增学生页预填学号不是「班级最后一个学号的后一位」**：`teacher/studentadd.aspx` 预填学号原先取 `Students.Snum` 的最大值，而 `Snum` 是 `nvarchar` 列，`max()` 按字符串比较（如 `'9'` 会大于 `'10'`），取到的并不是数值最大；同时调用处没有 +1，`DelStudents.GetNewSnum` 仅跳过「已删除学号」列表，在正常班级里会原样返回班里最大的学号本身，导致预填学号与已有学号重复、提交时被「该学号已经存在」拦下。现 `Dal.Students.GetMaxSnum` 只统计纯数字学号并按数值取最大，调用处改为「最大值 + 1」，学生注册页 `student/register.aspx` 的同源问题一并修正。
- **「锁定成员退组」勾选无效**：`teacher/grouping.aspx` 的「锁定成员退组」原先只是页面临时勾选框，不落库、刷新即回到默认状态，也不约束学生端操作，因此看起来「无效」。现在该开关按年级+班级持久化到 `Room.Rquitlock`（默认 1 锁定，与页面默认勾选一致）：勾选/取消会立即保存并提示，若该班级暂无 `Room` 记录会自动补插一条，保证「取消锁定」也能生效；学生端「我的小组」(`profile/mygroup.aspx`) 自行退组时读取同一状态，锁定时提示「老师已锁定本班成员退组」并阻止退组；教师端手动退组时若未解锁也会提示先取消锁定，且组长（`Sleader=1`）不能直接退组，需先撤销组长任命。

### 升级增强
- **数据库迁移 1.9.4.16：`Room` 表新增 `Rquitlock` 列**：为让「锁定成员退组」按班级持久化生效，`Room` 新增 `Rquitlock bit`，默认值 `1`（锁定）。新装/空库由 `sql/learnsite.sql`、`sql/learnsite_xg.sql` 建表语句直接带该列；老库升级由 `DbMigration` 注册的 `1.9.4.16`（`UpdateGrade.UpdateTable1947`，幂等判断 `sys.columns`）自动补齐。**注意**：升级后默认即为「锁定」状态，学生不能自行退组；如需默认放行，教师端在 `teacher/grouping.aspx` 取消勾选即可，或将迁移默认值 `DEFAULT` 改为 `0`。

### 涉及文件
- 学号生成流程：`App_Code/Dal/Students.cs`、`teacher/studentadd.aspx.cs`、`student/register.aspx.cs`
- Markdown 与编辑器：`js/courseedit.js`、`js/missionedit.js`、`teacher/courseedit.aspx`、`teacher/missionedit.aspx`、`student/showmission.aspx`、`student/showcourse.aspx`、`student/description.aspx`
- 分组与退组：`teacher/grouping.aspx`、`teacher/grouping.aspx.cs`、`profile/mygroup.aspx.cs`、`App_Code/Dal/Room.cs`、`App_Code/Bll/Room.cs`、`App_Code/Utility/UpdateGrade.cs`、`App_Code/Utility/DbMigration.cs`、`sql/learnsite.sql`、`sql/learnsite_xg.sql`

## 2026-10-15

### 新功能
- **3D 作品在线预览（glb / gltf / stl）**：新增三维模型在线预览能力。所有走 `ViewPage.SelectWritePlugin` 的作品预览页（学生/教师端作品查看、圈主展示、评价、精品作品、下载作品等）遇到 `glb`、`gltf`、`stl` 类型作品时自动切换为 3D 视图：`ViewPage` 新增三分支调用新方法 `WordProcess.model3dhtml`，通过内嵌 `plugins/model/3Dviewer.html`（本地 three.js r165 + GLTFLoader / STLLoader / OrbitControls）渲染模型，支持鼠标左键旋转、右键平移、滚轮缩放，并按模型包围盒自动取景；模型文件与 glTF 关联资源均按站点根相对路径解析，无需额外部署在线资源。作品类型白名单同步放开，教师/学生可上传并预览上述三类文件。

### 问题修复
- **部分电脑无法在线预览 docx 作品**：内嵌的 `plugins/docx/index.html` 预览脚本在预览组件未就绪、取回的是登录页/错误页、或命中旧缓存响应时都会静默留白（同一作品在不同电脑上表现不一致时最难定位）；且原先使用顶层 `let/const` 声明，存在与页面其它脚本同名变量冲突的风险。现改为 IIFE 封装，脚本地址追加版本号强制刷新缓存、`fetch` 使用 `no-store` 绕过陈旧响应，并在组件缺失、非文件响应（HTTP 错误或返回 `text/html`）或渲染异常时给出明确文字提示与「下载查看」兜底链接，避免继续无声失败。

### 涉及文件
- Docx 预览模板：`plugins/docx/index.html`
- 预览分发：`App_Code/Common/ViewPage.cs`、`App_Code/Common/WordProcess.cs`
- 3D 预览页与本地库：`plugins/model/3Dviewer.html`、`plugins/model/lib/three.module.js`、`plugins/model/lib/GLTFLoader.js`、`plugins/model/lib/STLLoader.js`、`plugins/model/lib/OrbitControls.js`、`plugins/model/lib/BufferGeometryUtils.js`
- 文件类型图标：`images/filetype/stl.gif`、`images/filetype/glb.gif`、`images/filetype/gltf.gif`
- 类型白名单与 MIME 映射：`website.xml`、`web.config`、`web.config.docker`

## 2026-10-12

### 新功能
- **AI API Key 按「教师账号 + 班级」绑定**：`teacher/aiconfig.aspx` 新增/编辑 AI 提供商时，配置自动归属当前登录教师账号（新增 `AIProvider.Hid`），教师只能看到、编辑、删除、设为默认自己账号下的配置，越权操作被拒绝。学生端按「年级/班级 → `Room.Rhid` → 教师账号」定位所用 Key：只有该教师账号配置过 Provider 的学生才能使用 AI（含课堂 AI 助手、学生测验 AI 评估）；其他班级的学生需其对应教师账号也完成配置后方可使用，未配置时助手不可用/测验自动降级为规则评估。教师侧 AI 生成（活动计划、量规）优先取本教师账号的默认 Provider，避免多教师各自设默认后误用他人 Key。
- **入口页待执行迁移自动提示**：登录页与教师首页新增迁移检查，若 `_DbMigrations` 中仍有未执行的迁移记录，先提示再跳转 `upgrade.aspx`，避免旧库在缺列状态下继续进入业务页面引发连锁异常；迁移表读取异常时静默放行，不阻塞正常访问。
- **网页活动新增「完成方式」开关（普通记录 / 数据收集）**：`teacher/wareadd.aspx` 在「发布状态」旁新增开关，写入 `Mission.Mdatacollect`。普通记录维持原行为——学生点「保存」上传作品后才算完成课堂活动任务；数据收集则把该活动的完成判定交给绑定收集页：`student/ware.aspx` 识别首页 `qf{qid}.html`、隐藏「保存」按钮并改为提交状态提示，学生在收集页提交数据后即登记完成记录（导航显示「已完成」），与普通模式点「保存」后的效果一致。

### 问题修复
- **收集表页面信息缺失 / 教师预览串号**：学生从学案菜单打开被绑定为收集页的网页节点时，iframe 原先直连 `~/store/{学案id}/qf{qid}.html` 静态文件，绕过 `student/qf.aspx`、拿不到 `QF_ID`/`QF_ME`，页面表现为「信息缺失」；现由 `student/ware.aspx` 识别该文件并改写为 `qf.aspx` 入口，自动注入身份并支持回填与提交。同时修复同一浏览器内教师与学生 cookie 共存时，教师端「学生详细收集页」显示的是同浏览器登录学生、而非下拉选中学生的问题：`qf.aspx` 与 `qfc.ashx` 在显式带 `sid` 且教师为收集表创建者时强制走教师预览分支，学生端提交身份仍只认 cookie，无法借 `sid` 越权。
- **未签到名单姓名被主题样式压缩**：教师上课页与签到管理页的未签到卡片姓名原先受主题 `.divunline .labelname` 规则影响被压到 9px；改为直接命中元素的 `.unlinename` 类并加 `!important`，同时统一卡内字号，长姓名在窄卡片中仍清晰可读。

### 升级增强
- **数据库迁移 1.9.4.14**：`AIProvider` 表新增 `Hid`（归属教师账号）列；历史记录该列为空，不再对任何教师可见，需教师各自重新配置。同步进 `sql/learnsite.sql`，覆盖全新安装。
- **数据库迁移 1.9.4.15**：`Mission` 表新增 `Mdatacollect`（完成方式：0=普通记录，1=数据收集）列，历史活动默认为 0（普通记录），不影响既有行为。同步进 `sql/learnsite.sql`，覆盖全新安装。

### 涉及文件
- AI 配置与绑定：`teacher/aiconfig.aspx`、`teacher/aiprovider_api.ashx`、`css/theme/teacher/aiconfig.css`、`App_Code/Bll/AIProvider.cs`、`App_Code/Dal/AIProvider.cs`、`App_Code/Model/AIProvider.cs`、`App_Code/Bll/BllDataTableMappers.cs`
- 学生端 AI：`student/aichat.ashx`、`student/uploadexam.ashx`、`webform/uploadanswer.ashx`、`App_Code/Bll/AIActivityPlanDraftGenerator.cs`、`App_Code/Bll/AIGaugeGenerator.cs`、`App_Code/Bll/AIStudentExamGenerator.cs`
- 收集表与学案网页：`student/ware.aspx.cs`、`student/qf.aspx.cs`、`student/qfc.ashx`
- 活动完成方式：`teacher/wareadd.aspx`、`teacher/wareadd.aspx.cs`、`student/ware.aspx`、`App_Code/Model/Mission.cs`、`App_Code/Dal/Mission.cs`
- 迁移与升级：`App_Code/Utility/DbMigration.cs`、`App_Code/Utility/UpdateGrade.cs`、`sql/learnsite.sql`、`index.aspx.cs`、`teacher/index.aspx.cs`
- 教师端布局：`teacher/start.aspx`、`teacher/signinmanage.aspx`

## 2026-10-08

### 新功能
- **评分权重设置按教师持久化**：`pingjia.aspx` 的 7 项评分权重与 16 个计分项勾选改为保存到 `Teacher.Hscoreweight`，改动即存、进入页面自动套用；教师更换设备或浏览器后无需重新配置（旧库缺该字段时自动跳过，降级为不记忆，不影响页面主流程）。

### 问题修复
- **版本更新检查永久误报**：修复 `release.log` 包含构建时间戳时侧边栏始终显示「⭐ 发现新版」的问题。服务端 `ReleaseLogHelper` 原正则限制版本号最多 4 段（`{0,3}`），导致带时间戳的 5 段版本（如 `v2.0.0.7.20260928163932`）被截断为 4 段，而客户端拉取远端原文为 5 段，比对时末段补 0 恒判定远端更新；现将服务端正则放开为无段数上限（`*`），两端解析规则对齐，彻底消除误报。
- **学生总评折算字段错误**：总分折算的「网页」「互评」两项原先引用不存在的 `Swebscore` / `Speerscore`，使整条折算 SQL 报错、总评无法更新；现改为实际字段 `Swebstudy`、`Speerevalscore`。
- **「检测」权重口径修正**：折算中「检测」权重由误作用于「解答」`Sidle` 改为作用于 `Sdetect`（examext 试卷每次准确率累计），并在折算前先刷新 `Sdetect`：只统计当前学期（以 `Signin.Qterm=当前学期` 的实际日期区间为界），未安装 examext 时跳过，避免影响未启用检测的部署。
- **未签到名单错位/溢出**：教师上课页与签到管理页的未签到名单由固定 20 列 `DataList` 改为等宽自适应网格（`RepeatLayout=Flow` + Grid），自动换行、每行撑满、长姓名换行不溢出。

### 升级增强
- **数据库迁移 1.9.4.12**：`Teacher` 表新增 `Hscoreweight`，保存 `pingjia.aspx` 的评分权重与勾选设置，教师跨设备复用。
- **数据库迁移 1.9.4.13**：把 examext 附加表纳入统一迁移，`upgrade.aspx` 升级/全新安装时自动补建 `xztunit`、`xztquesdb`、`xztimgdb`、`xztexam`、`xztqutestrec`、`xztstscore`、`xztsysset`、`xztrandqu`，不再需要手工执行 `examext/帮助说明/Createxztdb.sql`；逐表「不存在才建」，对已装 examext 的库无副作用。建表结构取 examext 现有最新形态（含 `exsource`、`optstats`、`xztstscore.examdata nvarchar(4000)`），并在建表后重跑 1935/1936/1937 兜底补列，避免全新装库时补列先于建表被跳过。
- 以上迁移同步进 `sql/learnsite.sql`，覆盖全新安装。

### 涉及文件
- 版本检测：`App_Code/Common/ReleaseLogHelper.cs`、`Tests/CommonLogicTests/CommonLogicTests.cs`
- 评分与总评：`pingjia/pingjia.aspx.cs`、`App_Code/Bll/Teacher.cs`、`App_Code/Dal/Teacher.cs`、`App_Code/Dal/Students.cs`
- 教师端布局：`teacher/start.aspx`、`teacher/signinmanage.aspx`
- 数据库与升级：`App_Code/Utility/UpdateGrade.cs`、`App_Code/Utility/DbMigration.cs`、`sql/learnsite.sql`

## 2026-10-07

### 新功能
- **教师栏目推送（学生统一跳转）**：教师在上课页每个栏目旁新增「推送」按钮，点击后把栏目写入本班 `Room.Rlid` 并刷新推送时间；学生端母版每 5 秒轮询新接口 `student/navpush.ashx`，以「栏目Id@推送时间」作为一次推送标识，命中后统一跳转到该栏目，同一栏目可重复推送；仅上课中（`Rcid` 有值）下发，避免下课后把学生拉走。
- **学生导航栏目左侧悬浮**：上课页新增「导航栏目」开关，按班级保存到 `Room.Rnavpos`；学生端导航条默认在顶部，开启后可竖排在活动内容左侧悬浮跟随（sticky，宽度随栏目文字自适应，上限约 16 个中文宽），窄屏自动回退顶部。
- **已完成活动绿色标记**：学生导航按钮对已完成栏目显示绿色底色与右侧对勾，覆盖闯关模式与整课活动计划（`MenuWorks` 有该生记录即视为完成）。
- **编辑器「iframe 结构」插入**：教师内容编辑的文件上传弹窗与 KindEditor 插入文件插件新增「iframe结构」按钮，当文件链接为 `.htm/.html` 时一键插入带「全屏 / 还原」按钮的 iframe 结构，便于嵌入在线网页或演示。
- **教师使用帮助入口与单功能帮助页**：上课开始页、备课学案页、检测仪表盘、课堂管理中心新增「使用帮助」按钮，并新增四篇教师单功能帮助页（上课开始、备课、检测与题库、课堂管理中心），同步产出 `help/teacher-*.html`。

### 问题修复
- **登录/签到链路高并发优化**：`Signin`、`Students`、`Computers`、`Room` 的热点查询改为具名参数化 SQL，消除字符串拼接并让查询走索引；`index.aspx` 版本自检结果在进程内缓存，避免每次访问登录页都执行元数据查询，降低高并发下的 CPU 占用。
- **KindEditor 弹窗重复与遮罩残留**：修复编辑器 `clickToolbar` 处理器被原生插件重复注册、懒加载插件在加载期间被重复点击导致一次弹出多个对话框、以及文件管理器关闭后遮罩残留与 `body` 滚动锁死的问题。
- **编辑器尺寸异常**：为各内容编辑器补齐 `width:'100%'` 与显式高度，修复编辑区固定 650px 宽、仅约 100px 高的问题。
- **迁移回填「一刀切」**：「标记已完成」改为只回填到「当前检测版本」及之前，之后的迁移保留为待执行，避免把未真正执行的迁移误标为已完成。
- **历史迁移未登记导致旧库缺列**：将原先只挂在旧库升级分支的 `Quiz/QuizGrade/Result/Room/Signin/Survey/SurveyFeedback/SurveyItem/SurveyQuestion` 补字段迁移补登记到统一迁移链（1.9.4.3–1.9.4.11），修复全新安装或已通过升级的库缺失这些列的问题。
- **空库升级误导**：升级页明确空库（无任何业务表）时必须先导入 `sql/learnsite.sql`，并停止执行升级、给出清晰提示，避免用户误以为升级可替代建库脚本。
- **SQL 批次注释吞语句**：`SqlHelper` 执行多语句脚本时保留换行，修复批次开头 `--` 注释把整批 SQL 一起注释掉、导致建表/加列被静默跳过的问题。
- **快速模式学案漂移**：上课页勾选或切换「快速模式」时同步固化当前学案到 `Room.Rcid`，修复学生登录后进入「我的课程」或上一次旧学案的问题。
- **课堂活动作品统计**：上课签到页新增「活动」下拉，可按当前学案的具体栏目统计作品完成情况。
- **界面细节**：学生学案内容页、活动页、学号查询页头部与留白收敛，学号卡片改为响应式网格并固定清晰；教师端内容编辑按钮统一为 `content-add-primary/secondary` 等样式。

### 升级增强
- **数据库迁移 1.9.4.0**：为 `Signin`（`Qsid+日期`、`日期` 含 `Qsid`、`Qnum+Qdate`）、`Students.Snum`、`Computers.Pip` 补充非聚集索引，优化登录/签到热点查询。
- **数据库迁移 1.9.4.1 / 1.9.4.2**：`Room` 表新增 `Rlid`/`Rpushtime`（栏目推送）与 `Rnavpos`（学生导航位置）。
- **数据库迁移 1.9.4.3–1.9.4.11**：补登记 Quiz、QuizGrade、Result、Room、Signin、Survey、SurveyFeedback、SurveyItem、SurveyQuestion 等历史缺列迁移，均幂等并带表/列存在性守卫。
- 以上迁移由 `upgrade.aspx` 自动补建，并同步 `sql/learnsite.sql` 覆盖全新安装。

### 涉及文件
- 登录与性能：`index.aspx.cs`、`App_Code/Dal/Signin.cs`、`Students.cs`、`Computers.cs`、`Room.cs`、`App_Code/Utility/SqlHelper.cs`
- 导航推送与学生端：`App_Code/Bll/Room.cs`、`teacher/start.aspx(.cs)`、`student/Scm.master(.cs)`、`student/navpush.ashx`
- 编辑器：`teacher/editor-upload-modal.js`、`js/courseedit.js`、`js/missionadd.js`、`js/missionedit.js`、`js/kitymindedit.js` 等编辑器脚本、`kindeditor/plugins/insertfile/insertfile.js`
- 数据库与升级：`App_Code/Utility/DbMigration.cs`、`App_Code/Utility/UpdateGrade.cs`、`manager/dbupgrade.aspx(.cs)`、`upgrade.aspx(.cs)`、`sql/learnsite.sql`
- 帮助文档：`docs/help/teacher-start.md`、`teacher-course.md`、`teacher-exam.md`、`teacher-manage.md`、`docs/help/README.md`、`docs/help/02-teacher.md`、`docs/help/img/`、`help/teacher-*.html`、`teacher/course.aspx`、`teacher/teachermanage.aspx`、`teacher/qfmanage.aspx`、`teacher/helper.aspx`、`exam/examdashboard.aspx`
- 界面样式：`css/theme/shared/shell-density.css`、`css/theme/student/StyleSheet.css`、`css/theme/student/showmission.css`、`css/theme/teacher/htmladd.css`、`student/Stud.master`、`student/mynum.aspx`、`student/showcourse.aspx`、`student/showmission.aspx`、`teacher/Teach.master`、`teacher/*edit.aspx`、`teacher/reorder.aspx`、`teacher/worknoscore.aspx`

## 2026-10-02

### 新功能
- **拖拽题题型**：考试编辑器新增拖拽题，教师上传目标图后可在画布上拖拽绘制热区、为每个热区设置分值与正确答案（支持图片素材或纯文字标签），素材池可打乱顺序、题目总分按热区自动汇总；学生答题页可真正拖拽作答并按热区独立部分给分，放对几个得几个的分。同步新增考试 HTML 模板能力（整卷默认 + 单题覆盖、实时预览、脚本重新执行）。
- **题库单元分类与筛选**：题库（`ExamQuestionBank`）新增「单元」字段，题库列表可按学科/年级/单元筛选并显示分类标签；题目列表可按题型/难度/知识点/标签/年级组合筛选，分页携带筛选条件；年级字典补齐到 1–10 年级。
- **题库批量导出**：题目列表新增批量导出，可按勾选或当前筛选导出为可直接回粘导入页的文本，也可导出 ZIP（自动打包题目引用的图片/音视频，拖拽题素材与热区答案图片一并处理）。
- **examext 检测练习子系统**：新增独立练习/测试子系统 `examext/`，教师可从平台题库选题组卷、设置随机练习、按班级指派并查看逐题/单元/班级分析；学生可进行题库自主复习与在线测试。客观题（单选/多选/判断/填空/多项填空/下拉/拖拽）改为服务端统一判分，学生端取题接口剥离正确答案。学生端 `student/examlist.aspx` 新增「检测练习」入口，管理端设置页与考试仪表盘新增管理端入口。
- **栏目隐藏（`Lhide`）与学生导航自动刷新**：教师上课页可把「已发布」栏目设为隐藏，学生端仍显示栏目名称但显示锁图标、不可进入（与「是否发布」相互独立）；学生导航条每 30 秒轮询新接口 `student/navrender.aspx`，教师隐藏/显示后免刷新自动增删。
- **护眼平台底色主题**：管理端新增「界面外观 - 平台底色」，提供淡豆沙绿（默认）、米杏暖白、浅灰蓝三种护眼底色，保存到 `website.xml`，作用于教师/学生/管理端及未套用母版的独立弹窗工具页。

### 问题修复
- **图片上传/删除接口安全加固**：`webform/upimg.ashx` 的上传、删除、保存操作新增教师登录校验，删除时拒绝 `..` 与目录外路径，修复未授权操作与目录穿越风险。
- **上传文件无限堆积**：图片改按「业务域/年/月」分目录存放，考试作答 JSON 按 `exam_{eid}.json` 覆盖同名，修复旧实现每次保存都生成新随机文件名导致目录持续膨胀的问题。
- **题库导入多空字段冲突与多项填空丢分**：导入多空答案分隔符由 `|` 改为 `@@`，字段数超过 8 个直接报错；多项填空改为把答案写入 `Blanks[].Answer`，使服务端判分器能正确判分。
- **图片路径解析 404**：`exam.js` / `survey.js` 的 `getImageUrl` 修正判断，仅 `http`/`/` 开头直返，其余补 `uploads/` 前缀，修复新式分目录路径被误当完整路径。
- **旧库缺列导致导航点击无反应**：栏目读取/更新对 `Lhide` 列做存在性守卫，并在缺失时自动补建迁移 `1.9.3.9`，修复旧库下隐藏开关点击无效。
- **班级下拉显示/取值错误**：教师作品打包页班级下拉补齐 `DataTextField`/`DataValueField`。
- **离线环境样式/图表丢失**：`filenotfound.htm`、`noaccess.htm`、`test.htm`、`webform/Analysis.aspx`、考试仪表盘的外链 CDN（Tailwind / chart.js）改用本地资源。
- **其他**：作品打包弹窗尺寸由 300 调整为 720×640；教师作品页移除与「学期总评」重复的入口。

### 升级增强
- **数据库迁移 1.9.3.5**：examext 试卷新增 `exsource`（题目来源标记）、作答记录新增 `optstats`（选项分布 JSON）。
- **数据库迁移 1.9.3.6**：examext 新增随机练习题级选择表 `xztrandqu`。
- **数据库迁移 1.9.3.7**：加宽 `xztstscore.examdata` 至 `nvarchar(4000)`，支持 50 题以上试卷完整作答明细。
- **数据库迁移 1.9.3.8**：题库 `ExamQuestionBank` 新增 `Unit` 单元字段。
- **数据库迁移 1.9.3.9**：导航表 `ListMenu` 新增 `Lhide` 隐藏标记。
- 以上迁移均幂等、带表存在性守卫，`upgrade.aspx` 自动补建，并同步 `sql/learnsite.sql`、`sql/learnsite_xg.sql` 覆盖全新安装。

### 涉及文件
- 题库与考试编辑：`exam/question/banklist.aspx(.cs)`、`questionadd.aspx(.cs)`、`questionimport.aspx(.cs)`、`questionlist.aspx(.cs)`、`questionexport.ashx`、`exam/GetGradeList.ashx`、`exam/examdashboard.aspx`、`student/examlist.aspx`、`webform/exam.aspx`、`webform/exam.js`、`webform/preview.js`、`webform/preview.css`、`webform/preview.aspx`、`webform/paper.css`、`webform/tuozhuai.html`、`webform/img/`
- 判分与渲染工具：`App_Code/Utility/ExamGrader.cs`、`ExamQuestionRender.cs`、`ExamBankAnalyzer.cs`、`App_Code/Common/ExamDict.cs`、`App_Code/Bll/Exam.cs`、`App_Code/Dal/ExamData.cs`、`App_Code/Model/Exam.cs`
- examext 检测子系统：`examext/`
- 导航与主题：`App_Code/Bll|Dal|Model/ListMenu.cs`、`App_Code/Common/XmlHelp.cs`、`student/Scm.master(.cs)`、`student/navrender.aspx(.cs)`、`student/Stud.master`、`teacher/start.aspx(.cs)`、`teacher/courseshow.aspx`、`manager/setting.aspx(.cs)`、`manager/Manage.master`、`teacher/Teach.master`、`lessons/prescm.master`、`profile/Pf.master`、`Global.asax`、`css/theme/shared/shadcn-b38ovusq4-baseline.css`、`css/theme/teacher/setting.css`、`website.xml`
- 修复与离线：`webform/upimg.ashx`、`webform/survey.js`、`webform/Analysis.aspx`、`teacher/workpackage.aspx(.cs)`、`teacher/works.aspx(.cs)`、`js/works.js`、`filenotfound.htm`、`noaccess.htm`、`test.htm`
- 数据库与升级：`App_Code/Utility/DbMigration.cs`、`App_Code/Utility/UpdateGrade.cs`、`sql/learnsite.sql`、`sql/learnsite_xg.sql`
- 帮助文档：`docs/help/`、`help/05-overview.html`

## 2026-09-29

### 新功能
- **AI 知识库（学案绑定 + 教师管理）**：教师可在学案编辑页为课程手动指定知识库，或留空按「年级+标题」自动匹配；新增教师「知识库」管理页支持 zip/md 批量上传、列表与删除。学生端 AI 助手按当前学案注入对应知识库内容，回答更贴合本节课堂。
- **学生 AI 对话记录与自动管控**：对话按「学生+日期」落库（`AIChatLog`），并按敏感词、刷屏、重复、乱输入等规则自动计算越界分（`AIChatGuard`）。教师新增「对话审查」页，可按全部/按日/违规筛选、查看详情并批量断开或恢复；另新增规则设置页，可调整提醒/断开阈值、敏感词与白名单。
- **小组聊天每课隔离与教师管控**：聊天记录按「年级-班级-组号-学案」隔离，教师切换学案点「上课」或清空本课后自动通知已打开窗口刷新，避免上一节内容串到本节；上课页新增「清空本课聊天记录」，聊天管理页新增按组清空与禁言/解禁、全部解除、清空全部记录。
- **数据收集表（quickform 式）**：把测验「JSON 定义 + JSON 作答 + 服务端聚合大屏」的范式抽成通用能力，教师可在学案下新建多张收集表、上传学生 H5 与汇总大屏模板；学生经 `/student/qf.aspx?qid=` 填表提交（同一学生重复提交为修改不新增），教师大屏 `/teacher/qfdash.aspx` 无模板时用内置表格视图并 10 秒自刷新，支持 CSV 导出。
- **学生端 AI 助手开关**：教师上课页新增「AI 助手」复选框，控制学生页面右下角机器人入口的显隐，配置持久化到 `website.xml` 的 `EnableAIChat`，缺省为开。
- **学生详细收集页与数据分批阅**：新增 `teacher/qfdetail.aspx`，教师可按学生收集页模板原样查看某个学生填写的具体内容，支持按「班级 / 学号 / 姓名」筛选和「上一个 / 下一个」切换；并可直接打 A–E 数据分（对应 10/8/6/4/2，满分 10）。打过分的学生会被锁定、不能重新提交（前端与服务端同时拦截），可「取消打分」退回未打分状态；姓名下拉对已打分的显示 ✔。收集表列表新增「批阅数」列与「批阅」入口。
- **收集表模板改存学案空间**：绑定学案的收集表，学生收集页与大屏模板改存到学案文件空间 `~/store/{学案id}/qf{收集表id}.html`、`qftpl{收集表id}.html`，随学案包一起分发；未绑定学案仍沿用旧的全局目录，读取时学案空间优先、旧目录兜底。打包前会把历史仅存于 `App_Data` 的模板同步进学案空间。
- **学案包导入导出覆盖收集表/知识库/调查**：导出 `Course.xml` 增加 `QfTask`、`CourseKB` 及 `Survey/SurveyQuestion/SurveyItem`（老库缺表时自动跳过，不影响导出）；导入时收集表生成新 Qid、模板文件按新旧 Qid 映射改名，并导入学案-知识库绑定；旧版学案导入由「仅测验」改为测验与调查都导入。收集表列表支持按学案年级/学期筛选，已绑定学案的显示学案标题与「x年级·第x学期」。
- **学期 H5 分与成绩表标签**：`Students.Svscore`（原「调查」）改为累加「绑定在本年级本学案学期」的收集表数据分，未绑定收集表的分不计入；`pingjia` 成绩表与导出把该列标签由「调查」改为「H5」。

### 问题修复
- **AI 对话管控误判**：修复把数字当成「散落字母噪声」导致正常表述（如「超过18岁」）被记风险分的问题，删除低阈值 `stray-letters-lite` 规则并新增代码/学科标记豁免；修复刷屏时间窗不滑动导致学生当天累计超限后每条消息都被判刷屏的问题；乱输入命中时显示真实类型而非兜底的「无效短消息」。
- **小组聊天窗口界面**：修复表情面板双击后变白、第二次选不中表情，成员栏与表情栏为空，附件栏缺本组附件，成员上下线状态不更新等问题；修正 tinybox 浮层水平居中与聊天窗口媒体查询断点；工具栏图标改用相对路径并加版本参数破缓存。
- **协作填表页版式**：补回 `student/txtform.aspx` 缺失的样式引用，`student/txtformresult.aspx` 帖子列表由表格改为卡片并补充 `box-sizing`、`overflow-x`，避免操作面板掉到页面下方与横向溢出。
- **学案编辑页知识库下拉**：补齐知识库下拉与绑定保存逻辑，避免上游代码覆盖后该下拉为空。
- **数据分默认值导致未打分显示为 F**：`QfData.Dscore` 新增时默认值为 0，而 0 现在等于 F，使未打分的新提交一进来就显示成 F；已在提交时显式写入 -1（不依赖列默认值），并通过迁移把默认约束改为 -1、把历史被回填的 0 分改回未打分。
- **教师预览学生时串内容**：详细收集页以 `?sid=` 只读预览某学生，但收集页模板通常把表单草稿按固定键存进 `localStorage` 且回填是「合并」，不处理会看到上一个学生留下的内容；现预览模式下屏蔽本机存储。
- **收集页脚本注入位置**：`QfTemplateHelper.InjectScript` 优先插到 `<head>` 开标签之后，确保 `qf-client.js` 早于模板自己的脚本执行、能读到注入的 `QF_SID`。
- **升级页「当前版本」口径不一致**：`upgrade.aspx` 的「当前版本」改为取 `_DbMigrations` 里最后一个已执行迁移版本，与「目标版本」同一套编号口径；迁移表不存在时退回旧的表/字段存在性推断。

### 升级增强
- **数据库迁移 1.9.3.0 / 1.9.3.1 / 1.9.3.2**：依次新增 `QfTask`+`QfData`（数据收集表）、`CourseKB`（学案-知识库绑定）、`AIChatLog`+`AIChatGuard`（AI 对话记录与管控）；均用 `TabExists`/`IndexExists` 幂等，`upgrade.aspx` 自动补建，同时覆盖老库升级与全新安装。
- **数据库迁移 1.9.3.3 / 1.9.3.4**：为 `QfData` 增加数据分字段 `Dscore`（-1 未打分，10/8/6/4/2/0 对应 A–F）；随后修正其默认约束为 -1，并把历史被回填的 0 分改为未打分，避免旧提交误显示为 F。
- **教师端入口补充**：左侧导航新增「知识库」「数据收集」两个入口；学案列表行与学案内容页补充「数据收集表」入口，便于直接进入收集表管理页与汇总大屏。

### 涉及文件
- AI 知识库：`App_Code/Common/KbHelper.cs`、`App_Code/Model|Dal|Bll/CourseKB.cs`、`teacher/kbmanage.aspx(.cs)`、`teacher/courseedit.aspx(.cs)`
- AI 对话记录与管控：`App_Code/Common/AIChatGuardHelper.cs`、`App_Code/Model|Dal|Bll/AIChatLog.cs`、`AIChatGuard.cs`、`student/aichat.ashx`、`js/aichat.js`、`teacher/aichatlog.aspx(.cs)`、`teacher/aichatguard.aspx(.cs)`、`css/theme/teacher/aiconfig.css`
- 小组聊天：`App_Code/Common/chathistory.cs`、`App_Code/ChatServer/ChatServer.cs`、`App_Code/Dal/Students.cs`、`student/chat.aspx(.cs)`、`chatpoll.ashx`、`savechat.ashx`、`code/imgchat/chat.js`、`css/theme/student/chat.css`、`js/tinybox.css`、`teacher/chatmanage.aspx(.cs)`
- 数据收集表：`App_Code/Model|Dal|Bll/QfTask.cs`、`QfData.cs`、`App_Code/Common/QfTemplateHelper.cs`、`student/qf.aspx(.cs)`、`qfc.ashx`、`teacher/qfmanage.aspx(.cs)`、`qfdetail.aspx(.cs)`、`qfdash.aspx.cs`、`teacher/course.aspx.cs`、`js/qf-client.js`、`help/qfmanage.html`
- 学案导入导出：`App_Code/Store/ImportCourse.cs`、`App_Code/Store/Package.cs`、`App_Code/Utility/SqlHelper.cs`
- 学生端：`student/Scm.master(.cs)`、`student/Stud.master`、`student/txtform.aspx`、`txtformresult.aspx`
- 教师端与配置：`teacher/Teach.master`、`teacher/start.aspx(.cs)`、`teacher/course.aspx`、`teacher/courseshow.aspx(.cs)`、`teacher/aiconfig.aspx`、`App_Code/Common/XmlHelp.cs`
- 数据库与升级：`App_Code/Utility/DbMigration.cs`、`App_Code/Utility/UpdateGrade.cs`、`App_Code/Dal/Students.cs`、`pingjia/pingjia.aspx(.cs)`、`upgrade.aspx.cs`、`database/upgrade_*.sql`
## 2026-09-28 (v2.0.0.7)

### 版本发布
- **v2.0.0.7 发布**：将 dev 分支全部更新合入 master 发布线（上一发布线版本为 v2.0.0.5，本次发布同时覆盖 dev 线 v2.0.6 及之后的所有更新）。
- 本次版本包含 2026-07-02 至 2026-09-19 的全部更新，重点内容：
  - 新功能：课堂调查活动、上传空间文件夹上传与插入表格面板、导出到 OpenLearn-Next 数据迁移导出、打字计时设置与学生端倒计时自动结算、课堂测验系统、资源免学分下载、分数/等级显示切换。
  - 问题修复：测验多选/填空评分规则、像素画与 Python 绘画作品保存展播、学期成绩表测验列取值、学号查询相片过淡、作品互评投票按钮显示不全、管理导出页跨平台兼容等。
- 详细条目见下方 2026-07-02 至 2026-09-19 各日期段落，完整发布说明见 `docs/releases/RELEASE_NOTES_2026-09-28.md`。

## 2026-09-25

### 新功能
- **学段作息表档案（小学/初中/高中）**：新增 `TimeSlotProfiles` 表并在 `TimeSlots`、`CourseSchedule` 上增加 `ProfileID`，用可配置的年级区间把班级映射到对应学段的作息表。管理员在新增的「系统设置 - 作息学段」（`manager/timeslotprofiles.aspx`）设置各学段对应哪些年级；教师在「课表管理 - 作息时间」按学段维护每节课时间。当前节次判定、上课登记、签到、教师“当前/下一节课”均按班级/学生年级自动选用对应学段作息，解决小初高作息不同却只能共用一套时间的问题。

### 问题修复
- **小组合作组长面板不可见、无法给组员评分**：`Students.Sleader` 为 `bit` 类型，而 `IsLeader`/`IsLeaderSid` 用 `obj.ToString()=="1"` 判断导致恒为 false，组长看不到“小组合作区”；同时 `showmission` 评分表把学生 `Sid` 误当组号查询。现修正组长判定与组号查询，并补齐 `GroupSnum`、`TotalSgscore`，使小组作品得分可正确计入组员总分，且修正了小组名称按组号更新的问题。
- **学案编辑学期/课节下拉框已选值不可见**：母版页对 `main select` 强制 `padding-right:2.4rem`，紧凑下拉框被挤压后已选值被裁掉。已覆盖该右内边距并固定宽度不收缩。
- **上课登记表显示全部教师记录**：`teacher/skdjshow.aspx` 现按当前登录教师的 `Sstid` 过滤列表与导出，只显示本人任教记录。
- **PPTist 在线演示文稿不显示且无外部滚动条**：内嵌片段使用相对资源路径，在 `circleshow` 等页面会解析到错误目录导致 JS/CSS 404；且 PPTist 全局样式把 `html/body` 设为 `overflow:hidden` 锁死页面滚动。已改为绝对路径并恢复外层垂直滚动。

### 升级增强
- **数据库迁移 1.9.2.1**：创建 `TimeSlotProfiles`、补 `TimeSlots.ProfileID`、`CourseSchedule.ProfileID`，并自动创建“默认作息(1-12)”、回填现有课表与节次，升级后行为与升级前一致；`sql/learnsite.sql`、`sql/learnsite_xg.sql` 同步覆盖全新安装。

### 涉及文件
- 分组协作：`App_Code/Dal/Students.cs`、`App_Code/Bll/Students.cs`、`student/showmission.aspx.cs`、`profile/mygroup.aspx.cs`、`teacher/grouping.aspx.cs`
- 作息与课表：`App_Code/Model/TimeSlotProfile.cs`、`App_Code/Dal/TimeSlotProfileDAL.cs`、`App_Code/Bll/TimeSlotProfileBLL.cs`、`App_Code/Model/CourseScheduleModel.cs`、`App_Code/Dal/CourseScheduleDAL.cs`、`App_Code/Bll/CourseScheduleBLL.cs`、`App_Code/Common/TimeSlotHelper.cs`、`kcb/CourseSchedule.aspx(.cs)`、`kcb/TimeSlotManagement.aspx(.cs)`、`manager/timeslotprofiles.aspx(.cs)`、`manager/Manage.master`
- 教师端：`App_Code/Dal/Skdj.cs`、`App_Code/Bll/Skdj.cs`、`teacher/skdjshow.aspx.cs`、`teacher/courseedit.aspx`、`css/theme/teacher/courseedit.css`、`teacher/missionadd.aspx`、`teacher/missionedit.aspx`、`teacher/start.aspx.cs`
- 学生端与接口：`student/register.aspx.cs`、`api/LabLoginApi.ashx`、`App_Code/Dal/Room.cs`、`App_Code/Dal/Courses.cs`
- 数据库与升级：`App_Code/Utility/UpdateGrade.cs`、`App_Code/Utility/DbMigration.cs`、`sql/learnsite.sql`、`sql/learnsite_xg.sql`
- 插件资源：`plugins/PPTist/ppt.html`


## 2026-09-19

### 问题修复
- **测验多选题与填空题评分规则调整**：按教学预期，多选题由“选错扣分”改为“少选按选中正确项比例给分、多选或错选不得分”；填空题由“全对才得分”改为“按空给部分分”，并忽略答题顺序，答案互换位置仍判为正确。改动覆盖教师测验编辑器与预览、学生作答与查看、调查预览共 4 份重复评分逻辑，并同步单元测试。
- **班级学期成绩表“测验”列无数据**：`teacher/termscores.aspx` 的“测验”列误绑定到 `Svscore`（调查得分），已改为绑定真正的测验成绩 `Squiz`，与总分折算中“测验”维度的计算口径一致。
- **学号查询页学生相片显示过淡**：主题样式使 `.stunum` 卡片默认半透明、鼠标悬停才变清晰，导致相片不悬停时发灰。`student/mynum.aspx` 已在页面内联样式覆盖为始终不透明，并去除悬停位移与阴影，相片固定清晰。
- **个人信息页等级标识遮挡头像**：`student/myinfo.aspx` 的等级标识由绝对定位叠在头像右下角改为与头像并排显示，不再遮挡相片。
- **填空题说明文案与实际操作不一致**：测验与调查编辑器的填空题提示由“在题目内容中使用 ___ 标记空白处”改为“在题目内容中使用编辑工具“插入填空符” 标记空白处”，与工具栏按钮保持一致。

### 资源更新
- **学生评语模板更新**：`评语模板/学生评语模板.xls` 内容调整。

### 涉及文件
- 学生端：`student/mynum.aspx`、`student/myinfo.aspx`
- 教师端：`teacher/termscores.aspx`
- 测验与调查：`webform/exam.js`、`webform/preview.js`、`webform/survey.js`、`webform/surveypreview.js`
- 单元测试：`Tests/unit/exam-functions.js`、`Tests/unit/exam.test.js`
- 评语模板：`评语模板/学生评语模板.xls`

## 2026-09-15

### 问题修复
- **展播页 Python 绘画（import turtle）作品运行无反应**：`teacher/circleshow.aspx` 中，只保存了 `.py` 文件、没有写入 `Wcode` 的历史作品会回退到 Brython 模板 `plugins/python/code.htm`，其脚本因一个无效导入中断，导致"运行"按钮无响应且无法绘制 turtle。现改为读取 `.py` 文件并用 Skulpt 模板 `python.htm`/`stu.htm` 渲染，含 `import turtle` 的作品可正常运行动画；同时修复 `code.htm` 的中断导入，并为 `python.htm`/`stu.htm` 增加非 base64 历史数据的解码兜底。
- **展播/预览页 Python 作品封面缺失时出现破图图标**：`plugins/python/python.htm` 的封面图 `#imgcover` 在对应 `.png` 不存在时由浏览器显示"缺失图片"小图标，现改为加载失败自动隐藏。
- **作品互评"请投我一票"按钮显示不全**：`student/myevaluate.aspx` 的投票按钮带有 `SkinID="buttonSkinPink"`，皮肤注入的内联 `width:80px;height:24px;font-size:11pt` 覆盖了 Tailwind 样式导致文字被裁切；已移除该皮肤并为按钮补充 `text-sm` 与 `whitespace-nowrap`，按钮文字完整显示。
- **测验预览单选题、多选题标题前缺少题型标记**：`webform/preview.aspx` 的单选、多选题目只在作答控件上区分，标题前没有提示。现在在标题前内联显示红色 `[单选]` / `[多选]`，即使标题为 `<p>` 等块级元素也与标题保持同一行，不额外换行。

### 涉及文件
- 测验预览：`webform/preview.js`、`webform/preview.css`
- Python 作品预览与展播：`App_Code/Common/WordProcess.cs`、`plugins/python/python.htm`、`plugins/python/stu.htm`、`plugins/python/code.htm`
- 作品互评：`student/myevaluate.aspx`

## 2026-09-13

### 新功能
- **新增"课堂调查"活动类型**：教师学案页新增"添加调查"入口，调查编辑器（`webform/survey.aspx` + `survey.js`）沿用测验的 8 种题型，但不需要分值和正确答案；学生端新增作答页 `webform/surveypreview.aspx`，教师统计页 `webform/surveyanalysis.aspx` 支持单选/多选按选项统计人数与占比、判断统计正确/错误、其它题型按学生列出回答，并可按学生查看完整填写内容。
- **调查问卷与答卷独立建表**：新增 `SurveyPaper` / `SurveyResponse` 两张表，通过迁移 `1.9.2.0` 与 `sql/learnsite.sql` 同时覆盖老库升级与全新安装；`Ltype=2` 由新调查接管，旧 `Survey` 系列表与页面保留停用。
- **填表小组协作增强**：协作房间按"活动 + 小组"隔离，未分组学生各自独立不再互相干扰；同一单元格加入编辑锁（申请/释放、心跳续锁、超时与断线自动释放），避免同组同时填写互相覆盖。

### 问题修复
- **判断题无法选择"错误"选项**：`webform/exam.js` 的 `setQuestionCorrectAnswer` 缺少判断题分支，点击"错误"只改了数据不刷新界面；已补判断题选中态刷新，并给脚本引用加版本号避免浏览器缓存旧文件。
- **填空题的分段/分行不显示**：`webform/preview.js` 的 `renderFillBlank` 用纯文本渲染丢失了 `<p>/<br>` 结构；改为保留原有 HTML 并在文本节点中就地替换 `___`，同时补回段落间距。
- **学案编辑器回车换段看不出分段**：`webform/paper.css` 的全局 `* { margin: 0 }` 压掉了编辑器内 `<p>` 间距，已恢复段落与列表间距。
- **分析页答卷下拉列出全部测验**：`webform/Analysis.aspx.cs` 改为按当前测验所属课程 `Cid` 限定答卷列表。
- **小屏下学生信息/休闲益智区被裁切**：`student/mynum.aspx` 去掉列表卡片的 `max-height: 50vh`，`student/myfinger.aspx` 覆盖母版外层 `overflow-hidden`，保证整页可滚动。
- **长串数字或符号不换行**：`css/theme/student/StyleSheet.css` 的 `.topictext` 增加 `overflow-wrap: anywhere` 等规则，讨论区超长串不再撑破布局。
- **完成调查后学习进度未显示已完成**：`webform/upimg.ashx` 提交调查答卷时补写 `MenuWorks` 完成记录，使 `student/myinfo.aspx` 的"学习进度"对应活动显示为已完成。
- **调查作答页残留评分文案与底纹**：`webform/surveypreview.js` 去除问卷标题下的"满分为NaN分"、每题后的"undefined分"，以及回显时按对错添加的绿/粉底纹。
- **像素画作品保存失败**：`BLL.Works.SavePixel` 读取的表单字段名与前端不一致（前端提交 `content`，后端读 `pxl`），导致 `homework` 下不生成 `.pxl` 文件；已改为读取 `content` 并兼容旧的 `pxl`，前端按服务端返回显示真实成败。
- **展播不显示像素画作品**：`SavePixel` 未把像素数据写入 `Works.Wcode`，而 `circleshow.aspx` 等用 `WordProcess.pixelview(Wcode)` 渲染；已在保存时写入 `Wcode`，并让 `ViewPage` 与 `student/pixel.aspx` 在 `Wcode` 为空时回退读取 `.pxl` 文件。

### 升级增强
- **教师学案页显示顺序调整**：`teacher/courseshow.aspx` 调整为"添加课堂内容 → 导航栏目 → 学案预览"。
- **填表默认不协同**：`teacher/txtformedit.aspx`、`teacher/txtformadd.aspx` 的"是否协同"默认不勾选，需要时手动开启。
- **调查统计未填写名单风格统一**：`webform/surveyanalysis.aspx` 与 `Analysis.aspx` 一致，区分"未登录"和"登录未填写"，逐题回答默认折叠、点击展开。

### 涉及文件
- 调查功能：`webform/survey.aspx`、`webform/survey.aspx.cs`、`webform/survey.js`、`webform/surveypreview.aspx`、`webform/surveypreview.aspx.cs`、`webform/surveypreview.js`、`webform/surveyanalysis.aspx`、`webform/surveyanalysis.aspx.cs`、`webform/surveyanalysisdel.aspx`、`webform/surveyanalysisdel.aspx.cs`
- 调查数据层：`App_Code/Model/SurveyPaper.cs`、`App_Code/Model/SurveyResponse.cs`、`App_Code/Bll/SurveyPaper.cs`、`App_Code/Bll/SurveyResponse.cs`、`App_Code/Dal/SurveyPaper.cs`、`App_Code/Dal/SurveyResponse.cs`
- 数据库与升级：`sql/learnsite.sql`、`App_Code/Utility/DbMigration.cs`、`App_Code/Utility/UpdateGrade.cs`、`App_Code/Dal/ListMenu.cs`、`App_Code/Bll/Courses.cs`
- 教师端：`teacher/courseshow.aspx`、`teacher/courseshow.aspx.cs`、`teacher/txtformedit.aspx`、`teacher/txtformadd.aspx`、`webform/upimg.ashx`
- 学生端与脚本：`student/Scm.master.cs`、`student/mynum.aspx`、`student/myfinger.aspx`、`student/txtform.aspx.cs`、`webform/exam.aspx`、`webform/exam.js`、`webform/preview.js`、`webform/preview.css`、`webform/paper.css`、`webform/Analysis.aspx.cs`、`js/txtform.js`、`App_Code/ChatServer/ChatServer.cs`、`css/theme/student/StyleSheet.css`
- 像素画：`App_Code/Bll/Works.cs`、`App_Code/Common/ViewPage.cs`、`student/pixel.aspx.cs`、`pixelartmaker/pixelartmaker.js`

## 2026-09-09

### 新功能
- **上传空间支持上传文件夹**：教师编辑器"插入文件"弹窗新增"上传文件夹"入口，可一次选择整个文件夹上传，按原始目录结构保存到当前课程上传空间（跟随当前浏览目录），上传完成后自动刷新上传空间并显示可逐层进入的文件夹。
- **上传弹窗新增"插入表格"面板**：把 KindEditor 的"插入表格"改为自定义面板（行列数、宽度、实时预览），不再走浏览器兼容性差的旧对话框。
- **学生讨论需先发表再看他人回复**：`topicdiscuss.aspx` 中学生未发表讨论前不显示他人帖子，需先在回复区发表自己的观点后，才能查看全班同学的回复内容。
- **数据库月度自动备份**：站点任意访问时检查距上次自动备份是否满一个月，到期即在后台执行一次自动备份（`BackupType=auto`），无需人工干预，Windows/IIS 与 Mono/Docker 部署通用。

### 问题修复
- **打字宝典开关未隐藏学生端导航链接**：教师上课页关闭"打字宝典"后，学生导航中的打字宝典入口仍显示。已将链接改为服务端控件并接入开关状态。
- **学年升班刷新重复提交**：`manager/upgrade.aspx` 执行升班后刷新页面会再次提交导致重复操作。改为升级标记存 `Application` 并用跳转刷新，防止会话内与跨会话重复执行。
- **学习进度热力表整列无数据**：`CourseRate` 用学号而非学生主键 `Sid` 去匹配停留记录，导致活动列全部无热力。修正匹配键并让首列正确显示学号。
- **最新 Chrome 下编辑器"插入表格"整页假死**：KindEditor 旧对话框在新版浏览器假死，已将插入表格统一到稳定的自定义弹窗。
- **missionedit 打开自动切换编辑器**：内容疑似 Markdown 时页面会自动跳到 Vditor，现固定默认为"原生编辑器 (KindEditor)"，用户仍可手动切换。
- **文本表单结果页横向溢出**：`txtformresult.aspx` 补充宽度约束与正文折行/资源最大宽度规则，长串与宽图不再撑破全屏。
- **管理端与教师端文案/入口调整**：学习进度表列对齐修复；管理后台左侧导航移除"课程表"入口；教师/管理员删除、备份、升班等提示文案更明确。

### 升级增强
- **上传弹窗稳定性与兼容性**：共享 `EditorUploadModal` 增加"表格"模式；插入图片/Flash/文件等继续走自定义面板，规避 KindEditor 原生对话框。
- **讨论页阅读宽度优化**：帖子列表与讨论回复编辑区统一收窄为 80% 居中，方便课堂投影与阅读。

### 涉及文件
- 编辑器与上传：`teacher/editor-upload-modal.js`、`kindeditor/aspnet/upload_json.aspx.cs`、`js/missionedit.js`、`js/missionadd.js`、`js/courseedit.js`、`js/txtformadd.js`、`js/txtformedit.js`
- 教师端：`teacher/courseshow.aspx`、`css/theme/teacher/courseshow.css`、`teacher/start.aspx.cs`、`App_Code/Bll/Courses.cs`
- 学生端：`student/Stud.master`、`student/Stud.master.cs`、`student/topicdiscuss.aspx`、`student/topicdiscuss.aspx.cs`、`student/txtformresult.aspx`
- 管理端：`manager/Manage.master`、`manager/upgrade.aspx`、`manager/upgrade.aspx.cs`、`manager/backup.aspx`、`manager/teacher.aspx.cs`、`manager/teacheredit.aspx.cs`
- 自动备份：`App_Code/Utility/DbBackup.cs`、`Global.asax`

## 2026-09-06

### 新功能
- **管理后台新增"导出到 OpenLearn-Next"导出页面**：`manager/export_openlearn_next.aspx` 用于向新平台 openlearn-next 迁移数据，一键打包班级（Room）、学生（Students，含登录密码）与未删除课程（Courses）为 `learnsite_to_openlearn_next_*.zip`（内含 `legacy-export.json` 数据清单与 `resources/` 资源目录），供新平台"旧版数据迁移"插件上传导入。课程 HTML 内引用的本站图片/文档等资源自动收集进包，并将链接改写为 `resources/...` 相对引用（导入侧再映射为新平台 `/files/legacy/...` 路径）；指向 .aspx 页面的内部链接与外站链接仅统计不迁移；支持统计预览（含重复学号、缺失资源、外链计数）、可选"仅导出已发布课程"、单文件 30MB/总量 500MB 上限保护。侧边导航"数据备份"下新增"导出新平台"入口。**跨平台兼容**：路径分隔符按运行平台规范化（Mono/Linux 与 Windows IIS 均可正常运行）、zip 条目名置位 UTF-8 EFS 标志保证中文资源路径在新平台导入端与 Windows 解压工具下不乱码、跳过含 Windows 非法字符（`< > : " | ? *`）的资源路径并在预览中列出。
- **教师端新增"学生面板"开关**：`teacher/start.aspx` 增加"学生面板"复选框，用于控制学生学案操作面板中"交互式内容渲染 / Markdown 渲染 / Reveal 演示文稿"三个渲染开关的显示，默认关闭（该区域暂处开发阶段）。
- **文章打字计时设置与学生端倒计时**：`teacher/typer.aspx` 可设置文章打字时长（秒，0 表示不限时）；学生端 `mytype.aspx` 顶部新增倒计时显示，倒计时归零后自动结算打字速度并保存成绩。
- **学案与导航栏目编辑入口**：`teacher/courseshow.aspx` 学案预览标题旁新增"学案编辑"，导航栏目每行在发布前新增"活动编辑"，按活动类型跳转对应编辑器；`courseedit.aspx` 保存学案后直接跳转到学案展示页。

### 问题修复
- **评价页性别修改跳转且未生效**：修改性别不再跳转到组长页，并改为更新真实的学生登录 cookie，同时下拉框回显当前性别。
- **添加学习资源越界报错**：修复 `Soft.Add` 缺少 `@Ffree` 参数导致的 `IndexOutOfRangeException`。
- **评价总评"英文"列统计为 0**：`Students.UpdateSfscore` 改用学号关联 `Pfinger`，英文打字成绩可正确纳入统计。
- **中文打字中零宽字符导致拼音提示失效**：`Typer.js` 初始化时过滤文章中的零宽/不可见字符，保证逐字对齐后继续显示下一字拼音并可正常结算。
- **教师编辑器弹窗在部分电脑整页假死**：移除上传弹窗的整页背景模糊，并为弹窗打开与选区保存加入异常兜底，避免遮罩残留或页面无响应。
- **上课时无当前学案报错**：点击"上课"但该年级没有学案时给出"本年级还没有创建学案"的友好提示，不再抛出字符串转换异常。

### 升级增强
- **学生端界面与文案优化**：学生"系统退出"更名为"平台退出"并统一按钮样式；英文指法页去除自动发音与打字提示音；拼音提示框改用更清晰的字体。
- **教师端界面与提示优化**：学习进度表头改为蓝底白字；学习汇总页按钮底色加深；AI 配置、检测、表格处理等"测试中"功能补红色提示；学案编辑按钮统一主按钮视觉。

### 涉及文件
- 数据迁移导出：`manager/export_openlearn_next.aspx`、`manager/export_openlearn_next.aspx.cs`、`manager/Manage.master`
- 教师上课与配置：`teacher/start.aspx`、`teacher/start.aspx.cs`、`App_Code/Common/XmlHelp.cs`、`website.xml`
- 学生操作面板与打字：`student/showmission.aspx`、`student/showmission.aspx.cs`、`css/theme/student/showmission.css`、`student/mytype.aspx`、`student/mytype.aspx.cs`、`js/Typer.js`、`teacher/typer.aspx`、`teacher/typer.aspx.cs`
- 学生资料与输入页：`profile/mysex.aspx.cs`、`App_Code/Common/CookieHelp.cs`、`student/myinfo.aspx`、`js/myinfo.js`、`student/myfinger.aspx`、`js/Finger.js`、`student/Stud.master`、`student/examlist.aspx`
- 学案与编辑器：`teacher/courseedit.aspx`、`teacher/courseedit.aspx.cs`、`teacher/courseshow.aspx`、`teacher/courseshow.aspx.cs`、`teacher/editor-upload-modal.js`
- 数据访问修复：`App_Code/Dal/Soft.cs`、`App_Code/Dal/Students.cs`
- 界面样式与提示：`css/theme/teacher/courseedit.css`、`css/theme/teacher/courseshow.css`、`css/theme/teacher/editor-upload-modal.css`、`css/theme/teacher/learnrate.css`、`css/theme/teacher/typing-admin.css`、`teacher/coursetotal.aspx`、`teacher/aiconfig.aspx`、`teacher/exceladd.aspx`、`exam/examdashboard.aspx`

## 2026-09-03

### 问题修复
- **教师端名册管理"导出学生信息"点击后回滚页面且无下载**：`teacher/teachermanage.aspx` 数据管理卡片中的"导出学生信息"按钮点击后，因 `App_Code/Dal/Students.cs` 内的 `StudentsToExcel()` 在历史重构中被误置为空桩方法，导致请求仅作为普通 WebForms 回发处理并重新渲染整页，表现为页面跳至顶部且没有任何文件下载。已在 DAL 和 BLL 补充 `StudentsToExcel(int Sgrade, int Sclass)` 实现，支持仅导出当前选中班级的学生信息（按学号升序），同时恢复全校学生导出及 `TermExcel(int hid)` 历史方法以维持向下兼容；并在 `App_Code/Common/DataExcel.cs` 输出流起始处加入 `Response.Clear()`，避免残留页面输出干扰文件流下载。
- **学生端学案展示图片宽度被样式强制覆盖**：`css/theme/student/StyleSheet.css` 中原 `.mission-show-content img` 设置了 `width: auto !important` 和 `max-width: none !important`，导致教师在编辑器中为图片设定的 `width` 属性或行内样式被强制覆盖。通过 `:not([width]):not([style*="width"])` 选择器排除显式设定宽度的图片，使教师指定的图片宽度正常生效，未指定宽度的图片保持原始尺寸且受全局规则防溢出兜底，并更新 `student/Scm.master` 的样式版本号 `ver=622` 刷新客户端缓存。

### 涉及文件
- 学生数据访问与业务层：`App_Code/Dal/Students.cs`、`App_Code/Bll/Students.cs`
- 教师端管理页面：`teacher/teachermanage.aspx`、`teacher/teachermanage.aspx.cs`
- Excel 导出工具类：`App_Code/Common/DataExcel.cs`
- 自动化回归测试：`Tests/TeacherRegressionTests/TeacherRegressionTests.cs`
- 学生端样式与母版页：`css/theme/student/StyleSheet.css`、`student/Scm.master`



### 问题修复
- **课程总评页课堂表现和课堂测验分值不显示**：`teacher/coursetotal.aspx.cs` 中 `GetClassListQattitude` 按 `Qcid=Cid` 过滤签到记录，但签到表的 `Qcid` 来自 `Room.Rcid` 而非课程 `Cid`，导致汇总学生列表时课堂表现和课堂测验两列均为空。改为按 `Qgrade`/`Qclass` + `MAX(Qid)` 子查询取最新记录，不再依赖 `Qcid` 过滤。
- **`mynewexam.aspx` 编译指向错误**：ASPX 头部的 `CodeFile` 和 `Inherits` 仍引用旧的 `myexam.aspx.cs` / `Student_myexam`，与真实文件名 `mynewexam.aspx.cs` / `Student_mynewexam` 不一致，导致页面编译时找不到正确的 code-behind。修正为匹配实际文件名。
- **`pingjia.aspx` 导出 Excel 下载的是页面本身**：原实现使用 `GridView.RenderControl` + `StringWriter` 生成 Excel 内容，但在母版页环境下渲染受母版页生命周期干扰，且 `CompleteRequest()` 后母版页继续输出 HTML，浏览器收到的响应混杂 Excel 内容 + 母版页 HTML。改为直接 `Response.Write` 构建 HTML 表格 + `Response.End()` 提前终止请求，避免母版页输出污染。同时将表头从英文数据库字段名映射为中文，列顺序与页面 GridView 保持一致。
- **`manager/upgrade.aspx` 学年升班执行后学生未升级**：`App_Code/Dal/Students.cs` 的 `Upgrade()` 方法体为空，升班操作走完流程返回成功但数据库无变化。补上 `UPDATE Sgrade = Sgrade + 1` 和清理毕业学生的 `DELETE` 逻辑。
- **数据库备份在本地 LocalDB 下失败**：`DbBackupPhysicalPath` 配置为 Docker 容器路径 `/app/backupdb`，用户在 Windows LocalDB 下运行时不复存在，而 `ModernBackup` 无回退逻辑直接报错。改为配置路径失败后依次回退 SQL Server 默认备份目录和 Web 应用 `~/backupdb` 目录（自动创建），兼容 Docker 和本地部署。
- **km 思维导图预览不可见**：`WordProcess.kmhtml` 原注入完整 HTML 模板（含 `<head>`、Bootstrap、Angular、kityminder）到母版页容器内，导致 CSS/JS 冲突且资源相对路径解析错误。改为 iframe 嵌入 `plugins/km/view.aspx`，`kmhtml` 用 `VirtualPathUtility.ToAbsolute()` 生成绝对路径传给 `view.aspx`，避免相对路径错误。
- **`downwork.aspx` 页面内容被截断**：容器 `max-w-4xl` 宽度不足，改为 `max-w-6xl`，使下载任务列表完整显示。
- **Analysis 年级/班级下拉与 start.aspx 同步并修正 Squiz 为 SUM(Acredit)**：`webform/Analysis.aspx.cs` 年级/班级下拉优先使用学生 Cookie，教师回退 Session/Room，确保下拉选项与 `start.aspx` 保持一致；`Students.UpdateBestSquiz` 从 `MAX(Ascore)` 改为 `SUM(ISNULL(Acredit,0))`，弥补原单次最高分统计在学生多次测验时遗漏成绩的问题。

### 涉及文件
- 课程总评页：`teacher/coursetotal.aspx.cs`、`App_Code/Dal/Signin.cs`
- 学生测验页：`student/mynewexam.aspx`
- 学生评价页：`pingjia/pingjia.aspx.cs`
- 学年升班：`manager/upgrade.aspx.cs`、`App_Code/Dal/Students.cs`
- 数据库备份：`App_Code/Utility/DbBackup.cs`
- km 思维导图：`App_Code/Common/WordProcess.cs`、`plugins/km/view.aspx`
- 下载任务页：`student/downwork.aspx`
- 数据分析页：`webform/Analysis.aspx.cs`、`App_Code/Dal/Students.cs`


## 2026-07-08
### 新功能
- **学生顶部导航新增"课堂测验"入口**：`student/Stud.master` 顶部导航栏（含桌面端和移动端菜单）中"我的作品"后增加"课堂测验"链接，指向 `student/mynewexam.aspx`，方便学生快速进入课堂测验。
- **数据库迁移 1.9.1.8**：`Answers` 表新增 `Acredit (int)` 字段，`Exams` 表新增 `Eorder (nvarchar(50))` 字段（乱序设置），走统一迁移链路，支持新旧库升级。

### 问题修复
- **登录页 Debug 信息泄露班级密码**：`index.aspx.cs` 在班级密码模式下密码错误时，移除原 Debug 输出（含班级密码明文、学生学号等），改为通用提示语"请联系任课老师查看上课页面中设置的上课班级登录密码"，避免安全风险。
- **"探讨反思"编辑/添加页按钮样式被内联样式覆盖**：`lessons/thinkadd.aspx`、`lessons/thinkedit.aspx` 的保存/添加和返回按钮同时存在 `BackColor=WhiteSmoke` 等旧内联样式和 Tailwind 类 `bg-blue-500`，内联样式优先级更高导致按钮显示为灰色。移除冲突内联属性，统一使用 Tailwind 蓝色主题。
- **"探讨反思"弹窗内容宽度溢出、不可拖动**：`js/course.js` 中 `tshow` 弹窗宽度从 560px 增至 860px；`lessons/thinkshow.aspx`、`thinkadd.aspx`、`thinkedit.aspx` 固定 `width:780px` 改为 `max-width:820px`，编辑器宽度改为 `100%`，消除水平滚动条。
- **Pixel Art Maker 页面中文乱码**：`pixelartmaker/index.html` 缺少 `<meta charset="utf-8"/>` 声明，浏览器以错误编码渲染导致中文显示为乱码，补齐编码声明。
- **编程活动开关指令状态文字无颜色区分**：`student/program.aspx.cs` 中"编程未开始！"显示为红色、"编程已开始！"显示为绿色，便于教师和学生快速识别活动状态。开始创作时未开始的提示改为引导教师操作的说明。

### 升级增强
- **数据库迁移版本检测同步至 1.9.1.8**：`UpdateGrade.cs` 的 `GetTargetVersion()` 返回 `"1918"`，`GetCurrentVersion()` 和 `TableCheck()` 增加对 `Exams.Eorder`、`Answers.Acredit` 字段的检测，`upgrade.aspx.cs` 旧版升级路径中补上 `UpdateTable1918()` 调用，确保版本对比区域正确显示最新版本号。

### 涉及文件
- 登录安全：`index.aspx.cs`
- 学生导航：`student/Stud.master`
- 编程活动页：`student/program.aspx.cs`
- Pixel Art：`pixelartmaker/index.html`
- 探讨反思：`lessons/thinkshow.aspx`、`lessons/thinkadd.aspx`、`lessons/thinkedit.aspx`、`js/course.js`
- 数据库迁移：`App_Code/Utility/DbMigration.cs`、`App_Code/Utility/UpdateGrade.cs`
- 升级页面：`upgrade.aspx.cs`


## 2026-07-09
### 新功能
- **分数/等级显示切换**：`teacher/start.aspx` 新增"分数/等级"复选框，勾选后学生端 `mywork.aspx` 和 `downwork.aspx` 的学分列自动切换为 ABCD 等第显示（G=12, A=10, B=8, C=6, D=4, E=2, O=0），便于教师按等级评价而非分值评价。

### 问题修复
- **`downwork.aspx` 等级切换条件永远不满足**：`Works.GetModel(int Wid)` 从未解析数据库中的 `Wclass` 列，导致 `wmodel.Wclass` 始终为 null，`downwork.aspx.cs` 的等级判断条件 `wmodel.Wclass.HasValue` 恒为 false，即使班级已开启分数/等级模式仍显示数值。补全 `Wclass` 列解析。

### 升级增强
- **数据库迁移 1.9.1.9**：`Room` 表新增 `Rlevel (bit)` 字段（分数/等级切换），走统一迁移链路，支持新旧库升级；`sql/learnsite.sql` 及 `sql/learnsite_xg.sql` 同步更新建表脚本。

### 涉及文件
- 分数/等级切换：`teacher/start.aspx`、`teacher/start.aspx.cs`、`App_Code/Dal/Room.cs`、`App_Code/Bll/Room.cs`、`App_Code/Model/Room.cs`
- 学生端学分等级显示：`student/mywork.aspx.cs`、`student/downwork.aspx.cs`
- Wclass 解析修复：`App_Code/Dal/Works.cs`
- 数据库迁移：`App_Code/Utility/DbMigration.cs`、`App_Code/Utility/UpdateGrade.cs`、`sql/learnsite.sql`、`sql/learnsite_xg.sql`
- 升级页面：`upgrade.aspx.cs`

### 问题修复
- **网页编辑器保存始终显示成功但文件未写入**：`htmledit.js` 的 `savehtml()` 传 `cfg.lid`（纯数字）到 `uploadhtml.ashx`，`SaveHtml()` 内部 `id.Split('-')` 期望 `Cid-Mid-Lid` 格式，导致索引越界异常被静默吞掉。改为传 `cfg.id`（Cid-Mid-Lid 格式），同时 `.done()` 检查响应内容中是否含"失败"文字，不再无条件显示"保存成功"。
- **网页编辑器打开已有文件显示空白**：`htmledit.aspx.cs` 从未读取 `html` 参数中的文件路径，ace 编辑器初始化为空。改为解码 `html` 参数、读取 `website/{snum}/{filename}` 文件内容并以 base64 传给前端，`htmledit.js` 解码后填入编辑器。
- **网页类型活动学案面板显示不全**：`htmleditor.aspx` 的 `#mcontext` 缺少 `width` 且使用固定 `height:420px`，内容宽于面板或过长时被截断。改为 `width:500px; height:50%`，暖白背景，与 mxgraph 样式一致。
- **`cover` 空引用风险**：`App_Code/Bll/Works.cs` 中 `cover.ContentLength` 未判空，JS 传空字符串时可能抛 NRE。添加 `cover != null` 检查。

### 新功能
- **Word 文档/像素画活动新增"查看学案"按钮**：`student/word.aspx` 和 `student/pixel.aspx` 工具栏添加"查看学案"按钮（书图标、青绿色），点击后右下角滑出学案内容面板，与 mxgraph 风格一致。`word.css` 新增 `--secondary` 样式。

### 涉及文件
- 网页编辑器修复：`student/htmledit.aspx`、`student/htmledit.aspx.cs`、`js/htmledit.js`、`App_Code/Bll/Works.cs`
- 网页类型学案面板：`student/htmleditor.aspx`
- Word 文档学案：`student/word.aspx`、`css/theme/student/word.css`
- 像素画学案：`student/pixel.aspx`


## 2026-07-10
### 问题修复
- **学生作品列表仍显示已删除课堂活动的作品**：`Dal/Works.cs` 中多条查询（`ShowMywork`、`ShowMyAllWork`、`ShowThisTermWorks` 等）通过 `Wmid=Mid` 连接 `Mission` 表，但未检查 `Mission.Mdelete=0`，教师软删除活动后学生仍可在 `mywork.aspx` 看到该活动的作品。全部补上 `isnull(Mission.Mdelete,0)=0` 过滤。
- **教师删除活动时未清理学生作品**：`courseshow.aspx.cs` 的删除处理器仅删除 `ListMenu` 和关联活动内容表，未删除 `Works` 表中对应 `Wlid` 的作品记录。在每种活动类型删除后追加 `Works.DeleteByLid(Lid)` 调用。

### 涉及文件
- 查询过滤：`App_Code/Dal/Works.cs`
- 删除清理：`teacher/courseshow.aspx.cs`、`App_Code/Bll/Works.cs`、`App_Code/Dal/Works.cs`（新增 `DeleteByLid`）

## 2026-07-07

### 新功能
- **资源页面支持免学分下载**：`Soft` 表新增 `Ffree (bit)` 字段，教师在添加/编辑资源时可勾选"免学分下载"；`ScoreProxy` API 检查 `Ffree` 标志，免学分资源跳过扣分直接放行；学生资源详情页显示绿色"免学分"标识；`GameProxy.aspx`、`ShowTime`、`CanDownloadResource` 等全部检查点均已覆盖。

### 升级增强
- **数据库迁移 1.9.1.7**：`Soft` 表新增 `Ffree` 字段，走统一迁移链路，通过 `dbupgrade.aspx` 一键执行。

### 涉及文件
- 资源管理：`teacher/softadd.aspx`、`teacher/softadd.aspx.cs`、`teacher/softedit.aspx`、`teacher/softedit.aspx.cs`、`teacher/softview.aspx.cs`
- 学生资源页：`student/downfile.aspx`、`student/downfile.aspx.cs`、`student/GameProxy.aspx.cs`
- 数据层：`App_Code/Dal/Soft.cs`、`App_Code/Model/Soft.cs`、`App_Code/Bll/BllDataTableMappers.cs`
- 评分接口：`api/ScoreProxy.ashx`
- 数据库迁移：`App_Code/Utility/DbMigration.cs`、`App_Code/Utility/UpdateGrade.cs`

## 2026-07-03

### 问题修复
- **教师端学生名册页 .NET 4.8 编译兼容**：`teacher/teachermanage.aspx.cs` 中 `LinkButton` 空值检查使用了 C# 6 的 `?.` null 条件运算符（`lbtn?.Text ?? ""`），在 .NET Framework 4.8 下编译报 CS1525。改为三元表达式 `lbtn != null ? lbtn.Text : ""`，回归经典语法以兼容目标框架。
- **编辑学生信息保存后小组/组长信息丢失**：`teacher/studentedit.aspx.cs` 的 `BtnsEdit_Click` 原逻辑新建空白 `Students` 对象仅填写表单可见字段后调用 `Update()`，导致 `Sgroup`、`Sleader` 等不可见字段被 NULL 覆盖。改为从数据库读取现有记录再覆盖可编辑字段，保留小组归属和组长身份。

### 涉及文件
- 学生名册页：`teacher/teachermanage.aspx.cs`
- 学生编辑页：`teacher/studentedit.aspx.cs`

## 2026-07-02

### 新功能
- **学生名册分组按钮自动创建新小组**：`teacher/teachermanage.aspx` 学生列表中，点击无小组学生的「分组」按钮现在会自动分配新组号并将其设为组长，小组 ID 立即显示在按钮后方；已有小组的学生点击「分组」仍为升任组长，已是组长的点击「组长」按钮卸任。配合 `CreateOrToggleGroupLeader` 方法根据学生当前 Sgroup/Sleader 状态自动判断三种场景（卸任/升任/新建），替代了原来仅翻转 Sleader 而忽略 Sgroup=0 的简单逻辑。
- **资源分类与添加页 CSS 美化**：`teacher/softcategory.aspx` 和 `teacher/softadd.aspx` 页面样式统一采用 indigo 紫色系设计，Hero 区增加 SVG 纹理叠加和三层渐变背景，卡片圆角 14px 细边框微阴影，表单聚焦时紫色光晕反馈，补齐 `cate-inline-btn` 等缺失样式类，补上页面 CSS 链接引用。

### 问题修复
- **课表页时间列显示与作息时间修改不一致**：`kcb/CourseSchedule.aspx` 时间列使用 `Container.ItemIndex + 1` 作为 SlotID 查询 TimeSlots 表，但 Repeater 按 DisplayOrder 排序而行索引与自增 SlotID 在删增节次后不再对应，导致课表页显示错误的时间或回退默认值。改为传入 `Eval("SlotID")` 真实主键值，保证与 `kcb/TimeSlotManagement.aspx` 中修改的时间一致。
- **上课时间修改页表格样式溢出**：`kcb/TimeSlotManagement.aspx` 中 `.grid-view` 重复定义、`td { white-space: nowrap }` 阻止换行、容器 `max-width: 600px` 过窄，导致表格内容超出容器宽度。合并样式定义、移除 td 的 nowrap 约束，表格自动适配容器并居中显示。
- **课表页首次加载不恢复已保存班级**：`kcb/CourseSchedule.aspx` 的 `Page_Load` 在初始化学年/学期/节次并绑定 Repeater 后未调用 `LoadScheduleData()`，导致已保存的班级选择在刷新或重新打开页面后不显示（仅在下拉框切换事件中才回填）。在 `BindTimeSlots()` 后补上 `LoadScheduleData()` 调用，确保首次加载即恢复已保存的课表数据。
- **学生端小组显示空白及组长越权加入其他小组**：`App_Code/Dal/Students.cs` 中 `GroupTeam`、`GroupMember`、`FreeMember`、`GetSgtitle`、`GetMySgtitle`、`UpdateSgtitle` 六个方法均为空壳返回 `""` 或 `0`，导致学生 myinfo 侧边栏看不到本组成员、mygroup 页面成员列为空、小组名无法修改。补齐全部六处 SQL 实现，并在 `profile/mygroup.aspx.cs` 增加组长/已入组学生禁止加入其他小组的前置检查。
- **访问资源页综合评分接口列名错误导致服务器错误**：`App_Code/Bll/StudentScoreService.cs` 中 `GetExamScore` 使用错误的列名 `Enum`/`Edate`/`Escore` 查询 `Examresult` 表，实际表名为 `ExamResult`、列名为 `StudentId`/`SubmitTime`/`TotalScore`；`GetSignInScore` 未对聚合结果做 `ISNULL` 和 DBNull 防护；`api/ScoreProxy.ashx` 的 `HasDeductedScore` 缺少建表前置调用。修复三处后访问资源功能恢复正常。
- **访问资源页 alert/confirm 替换为自定义 Modal**：`student/downfile.aspx` 中 23 处 `alert()` 和 1 处 `confirm()` 全部替换为自定义 Modal 弹窗（支持 info/warn/error 三种类型图标、确认/取消双按钮），遮罩层点击可关闭、带弹性入场动画。
- **添加学生时参数化查询逐个报参数缺失**：`App_Code/Dal/Students.cs` 的 `Add()` 和 `Update()` 方法中所有 `SqlParameter.Value` 直接赋 `model.XX`，`int?` 属性为 null 时被底层跳过导致 `@Squiz`→`@Sape`→`@Swscore`…逐个报 "not supplied"。统一改为 `(object)model.XX ?? DBNull.Value` 根治，同时在 `teacher/studentadd.aspx.cs` 补上遗漏的 `Squiz=0` 赋值。
- **"不提交活动"完成后 MenuWorks 记录写入失败导致学案留在未学**：`student/description.aspx` 的 `Btnread_Click` 创建 `MenuWorks` 对象时未设置 `Kaid` 字段（默认为 `null`），而 `App_Code/Dal/MenuWorks.cs` 的 `Add()`/`Update()` 方法同样存在 `int?` 参数直接赋 null 被跳过的问题，导致 SQL 报 `@Kaid` 参数缺失、完成记录未写入、`getoldCids()` 无法查询到对应 Cid，学案始终显示在「未学」列表中。与 Students 表问题同源，`MenuWorks.Add()` 和 `Update()` 共 15 处参数赋值统一加上 `?? DBNull.Value` 防护。

### 涉及文件
- 课表页：`kcb/CourseSchedule.aspx.cs`
- 作息时间页：`kcb/TimeSlotManagement.aspx`
- 学生名册页：`teacher/teachermanage.aspx.cs`
- 资源分类页：`teacher/softcategory.aspx`、`css/theme/teacher/softcategory.css`
- 添加资源页：`teacher/softadd.aspx`、`css/theme/teacher/softadd.css`
- 学生小组页：`profile/mygroup.aspx.cs`
- 资源详情页：`student/downfile.aspx`
- 综合评分服务：`App_Code/Bll/StudentScoreService.cs`
- 评分代理接口：`api/ScoreProxy.ashx`
- 数据访问层：`App_Code/Dal/Students.cs`、`App_Code/Dal/MenuWorks.cs`
- 学生添加页：`teacher/studentadd.aspx.cs`

## 2026-07-01

### 新功能
- **分组页手动新建小组**：`teacher/grouping.aspx` 未分组学生卡片头部新增「+ 新建小组」按钮，勾选学生后点击即可手动创建新小组（首名选中者自动成为组长），无需依赖自动分组便可建立小组结构。新建的小组立即出现在下方小组列表，后续可继续通过各组「参加」按钮添加成员，解决了无预建小组时 GridView 为空、参加按钮不渲染的 UX 死锁问题。

### 涉及文件
- 分组页面：`teacher/grouping.aspx`、`teacher/grouping.aspx.cs`
- 数据访问层：`App_Code/Dal/Students.cs`
- 业务逻辑层：`App_Code/Bll/Students.cs`

## 2026-06-26

### 升级增强
- **代码目录命名规范化**：将 `app_code/`（小写）统一重命名为 `App_Code/`（PascalCase），消除跨平台文件大小写冲突，提升 Linux/Mac 开发环境的兼容性。

### 涉及文件
- 目录整理：`App_Code/Bll/Answers.cs`、`App_Code/Dal/Answers.cs`、`App_Code/Dal/Exams.cs`、`App_Code/Model/Answers.cs`、`App_Code/Model/Exams.cs`（删除小写版本）

## 2026-06-22

### 新功能
- **学生课堂测验页面上线**：新增 `student/mynewexam.aspx` 学生测验页，支持在线答题、提交和结果查看，配套 `Answers`/`Exams` 数据模型（BLL/DAL/Model 全栈）实现完整的测验记录与评分链路。
- **测验预览页功能增强**：`webform/preview.aspx` 新增独立样式表 `preview.css` 和增强版 `preview.js`，测验预览支持图片上传和题目乱序展示，改善教师出题时的预览体验。
- **题库管理 UI 提升**：新增 `webform/questionbank.css` 题库管理样式表，`QuestionBankApi.ashx` 接口同步优化。
- **打字练习实时统计**：`js/Typer.js` 新增实时字数与速度统计显示。

### 升级增强
- **学生评价页与学期总评页 UI 现代化**：`pingjia/pingjia.aspx` 与 `teacher/termscores.aspx` 完成全面的视觉重构，统一采用卡片式布局与现代化配色，优化权重设置区的交互体验和信息层级。
- **测验数据分析页优化**：`webform/Analysis.aspx` 及后台代码重构，新增按班级和年级维度的成绩分析入口，改善教师端测验数据的可读性和导航。
- **测验核心 JS 升级**：`webform/exam.js` 大幅扩展，完善答题交互逻辑、进度展示和提交流程；`uploadanswer.ashx` 同步补齐提交处理。

### 涉及文件
- 学生评价页：`pingjia/pingjia.aspx`、`pingjia/pingjia.aspx.cs`
- 学期总评页：`teacher/termscores.aspx`、`teacher/termscores.aspx.cs`
- 学生测验页：`student/mynewexam.aspx`、`student/mynewexam.aspx.cs`
- 测验答题系统：`webform/exam.aspx`、`webform/exam.aspx.cs`、`webform/exam.js`
- 测验预览：`webform/preview.aspx`、`webform/preview.aspx.cs`、`webform/preview.css`、`webform/preview.js`
- 题库管理：`webform/questionbank.css`、`webform/QuestionBankApi.ashx`
- 图片上传：`webform/upimg.ashx`
- 测验提交：`webform/uploadanswer.ashx`
- 数据分析：`webform/Analysis.aspx`、`webform/Analysis.aspx.cs`
- 打字练习：`js/Typer.js`
- 数据模型：`App_Code/Bll/Answers.cs`、`App_Code/Dal/Answers.cs`、`App_Code/Dal/Exams.cs`、`App_Code/Model/Answers.cs`、`App_Code/Model/Exams.cs`

## 2026-06-06

### 新功能
- **markdown 在线创作页补齐"查看学案"入口**：`student/markdown.aspx` 工具栏新增"查看学案"按钮，点击后弹出与 `htmledit` / `coding` / `pythonblock` / `mxgraph` 等其它在线创作页一致的可拖动浮动窗，标题栏显示活动名称、正文显示教师在 Mission.Mcontent 填写的任务说明，学生无需返回学案列表即可对照任务要求进行 Markdown 写作。

### 问题修复
- **"添加测验"与"不提交活动"完成后学案仍显示在"未学"**：`student/mycourse.aspx.cs` 的 `getoldCids()` 在聚合"该学生已学过的学案 Cid 集合"时只查了 `Works / SurveyFeedback / TopicReply / TxtFormBack / Solves` 五张表，遗漏了 `MenuWorks`；`webform/uploadanswer.ashx`（添加测验）与 `student/description.aspx` 的"确定"按钮（不提交活动）都会写入 `MenuWorks`，因此这两类完成记录不会进入已完成集合，对应学案停留在"未学学案"列表，影响学生自我评估。对齐 `student/myinfo.aspx.cs` 的写法，把 `MenuWorks.readCids` 一并纳入聚合，刷新页面后这两类学案即可正确迁移到"已学学案"。
- **添加学生入学年份下拉为空导致提交抛 `FormatException`**：`App_Code/Dal/Students.cs` 的 `GetYear(int Sgrade)` 此前是空壳实现 `return "";`，导致 `teacher/studentadd.aspx` 的 `SetSyear()` 往 `DDLyear` 插入 Text/Value 都为空的 `ListItem`：下拉框看不到任何选项，点"添加学生"时 `Int32.Parse(DDLyear.SelectedValue)` 对空串抛 `FormatException`。补齐为按 `Sgrade` 查 Students 表第一条 `Syear`，与 2 参数版 `GetYear(int, int)` 查询模式保持一致；`DDLyear / DDLgrade / DDLclass` 三项 `Enabled = false` 仍按产品策略保留。

### 涉及文件
- 学生学案列表页：`student/mycourse.aspx.cs`
- 学生 markdown 在线创作页：`student/markdown.aspx`、`student/markdown.aspx.cs`
- 添加学生页：`teacher/studentadd.aspx`（仅作为受影响入口列出，源代码未改动）
- 数据访问层：`App_Code/Dal/Students.cs`
- 学生端回归测试：`Tests/TeacherRegressionTests/TeacherRegressionTests.cs`
- 公共逻辑回归测试：`Tests/CommonLogicTests/CommonLogicTests.cs`

## 2026-05-30

### 问题修复
- **自动分组按钮样式不可见**：`teacher/grouping.aspx` 中自动分组按钮使用了 `bg-blue-500` 等 Tailwind CSS 工具类，但项目未加载 Tailwind 样式文件，导致按钮前景色与背景色相近几乎不可见。改为使用 `.grp-auto-btn` 实际存在的 CSS 类。
- **自动分组 NullReferenceException 及分组逻辑空桩**：`Students.NoGroupStudents()` 返回 null 导致 DataList 绑定时抛出 `NullReferenceException`，同时 `AutoSleader()` 方法为空桩导致自动分组功能完全不可用。实现完整的未分组学生查询 SQL 及基于积分排序的自动分组算法（最高分者任组长，其余学生均匀分配至各组）。
- **分组页红旗图标水平居中**：`teacher/grouping.aspx` 中小组列表第一列"小组名称"的 `ItemStyle.HorizontalAlign` 原为 `Left`，红旗图标靠左显示与表头不对齐，改为 `Center` 使图标与组名在列内水平居中。
- **学生名册组长按钮琥珀色高亮区分**：`teacher/teachermanage.aspx.cs` 中分组管理列的组长/分组按钮使用相同的内联样式，教师无法一眼区分组长与普通成员。组长按钮现通过 `Style` 属性直接覆写为琥珀色系（金黄底色 + 深棕文字），与普通灰色分组按钮形成明确视觉差异。
- **修改表单按钮样式不可见**：`teacher/txtformedit.aspx` 中"修改表单"按钮使用了 `bg-blue-500` 等 Tailwind CSS 工具类，项目未加载 Tailwind 样式文件导致前景色与背景色接近。改为复用已有 `admin-form-btn--primary` 样式类（紫底白字），与同页面其他按钮视觉统一。
- **主题讨论点赞不即时更新与积分规则修复**：`student/topicdiscuss.aspx` 中 Anthem 控件与 UpdatePanel 冲突导致点赞、教师加减分操作后页面需手动刷新才可见变化。移除 UpdatePanel 让 Anthem 原生 AJAX 生效，点赞和加减分操作即时反映到页面；同时修正积分规则——发表讨论得 2 分，点赞不再额外加分（DAL `UpdateAgree` 移除 `Rscore=Rscore+1`）；左上角"统一加分"按钮由两个 `++` 改为 `+`（全部+2）和 `-`（全部-2，最低0分）。
- **网页编辑页按钮无响应**：`student/htmledit.aspx` 中"查看学案""保存作品""返回学案"三个按钮点击无反应，原因是 `htmledit.js` 缺少 `showMission`、`savehtml`、`closePage` 等函数定义（这些函数仅存在于 `htmleditor.js` 但在本页面未加载）。补齐缺失函数，恢复按钮功能。
- **查看学案改为可拖动浮动窗口**：将学案展示从底部面板改为居中浮动窗口弹出，支持标题栏拖动（限制在视口内），移除遮罩层使编辑器在窗口打开时仍可正常操作，仅通过 × 关闭按钮关闭窗口。
- **img 标签插入格式修正**：html 快捷插入的 `<img>` 标签从无效的 `></img>` 闭合改为自闭合 `/>`。
- **聊天服务 ProcessMessage 静默吞异常导致教师端无法获取消息**：`ChatServer.ProcessMessage` 外层 `catch {}` 将日志写入失败（如 Windows IIS 文件权限不足）的异常静默吞掉，导致消息虽通过 WebSocket 广播给学生、却未写入日志文件，教师端聊天记录管理和消息日志均显示为空。移除空 catch，日志写入失败时记录到事件日志并继续广播，确保消息送达不受影响。
- **HTTPS 轮询模式学生消息不进入教师聊天记录管理**：学生通过 HTTPS 访问时使用轮询模式（`savechat.ashx`），消息仅存于内存 `chathistory`，不经 `ChatLogger` 写入文件日志，导致教师端完全看不到轮询模式下的聊天记录。在 `savechat.ashx` 中新增 `LogToChatServer` 方法，同步将消息写入 ChatServer 日志文件（复用同一敏感词过滤器），确保任意传输模式下教师端均可查询到学生消息。
- **聊天日志查询服务 BOM 首行无法解析**：`ChatLogQueryService.TryParseLine` 的正则 `^\[` 无法匹配以 UTF-8 BOM（`U+FEFF`）开头的日志文件首行，导致每日第一条聊天记录在教师端历史查询中丢失。解析前使用 `TrimStart('﻿')` 去除 BOM 字符。
- **聊天日志代理历史查询路径硬编码**：`ChatLogProxy.ashx` 的 `HandleHistory` 始终使用 `Server.MapPath("~/log/chat")`，若 ChatServer 以不同日志目录启动则查询结果为空。改为优先使用 `server.LogDir`（ChatServer 实际日志目录），fallback 至默认路径。

### 涉及文件
- 分组页面：`teacher/grouping.aspx`、`css/theme/teacher/grouping.css`
- 数据访问层：`App_Code/Dal/Students.cs`
- 学生名册页：`teacher/teachermanage.aspx.cs`
- 表单编辑页：`teacher/txtformedit.aspx`
- 主题讨论页：`student/topicdiscuss.aspx`、`student/topicdiscuss.aspx.cs`
- 数据访问层：`App_Code/Dal/TopicReply.cs`、`App_Code/Bll/TopicReply.cs`
- 网页编辑页：`student/htmledit.aspx`、`student/htmledit.aspx.cs`、`js/htmledit.js`
- 聊天服务：`App_Code/ChatServer/ChatServer.cs`、`App_Code/ChatServer/ChatLogQueryService.cs`
- 聊天消息保存：`student/savechat.ashx`
- 教师聊天管理：`teacher/ChatLogProxy.ashx`

## 2026-05-27

### 问题修复
- **聊天记录查询 Windows 文件共享冲突**：`ChatLogQueryService.Query()` 使用 `File.ReadLines` 延迟迭代长期持有文件句柄，在 Windows 强制文件锁下与 `ChatLogger` 写入操作并发时抛出 `IOException`，导致教师端全班聊天记录查询失败。改为 `ReadAllLinesWithRetry` 一次性读入内存后立即释放句柄，读取失败时重试 3 次后优雅降级为空结果。
- **学生班级秘密登录 Rlogin 列名无效**：`Students.isRlogin()` 的 SQL 直接在 `Students` 表过滤 `Rlogin=1`，但该列实际存在于 `Room` 表而非 `Students` 表，导致学生使用班级秘密登录时抛出 `SqlException: 列名 'Rlogin' 无效`。修正为 JOIN `Room` 表通过 `Sgrade/Sclass` 关联后再判断 `Room.Rlogin` 的值。

### 涉及文件
- 聊天记录查询：`App_Code/ChatServer/ChatLogQueryService.cs`
- 学生登录验证：`App_Code/Dal/Students.cs`

## 2026-05-25 (v2.0.0.5)

### 问题修复
- **课程总评页空值保护**：修复 `coursetotal.aspx` 中 `groupscores()` 桩方法返回 null 导致的 `NullReferenceException`，对返回值和 `DDLCid.SelectedItem` 增加空值检查，异常数据下正常降级显示。
- **分组页面 DataBinding 异常修复**：修复 `grouping.aspx` 中 `ClassGroup` 查询只返回 `Sgroup` 列但前端 GridView 绑定 `Sid/Sname/Sgtitle` 导致的 DataBinding 异常；同时实现 `GroupMembers` 桩方法，修复嵌套 DataList 绑定返回 null 的问题。

### 涉及文件
- 课程总评页：`teacher/coursetotal.aspx.cs`
- 数据访问层：`App_Code/Dal/Students.cs`

## 2026-05-25 (v2.0.0.4)

### 新功能
- **上传库重用与可见视频插入**：重构教师端编辑器上传弹窗，支持上传库资源重用和可见区域视频插入，提升学案编辑效率。(#IJPFJ9)
- **思维导图本地下载按钮**：在 `student/kitymind.aspx` 和 `teacher/kitymindshow.aspx` 新增本地下载入口，配合同步防抖点击防护，避免下载链接误触发。(#IJCTQ)

### 升级增强
- **数据库备份日志分页**：为 `manager/backup.aspx` 的 GridView 启用分页功能，每页10条记录，使用 NumericFirstLast 模式，查询上限从20条提升到200条。(#IJLU7)
- **shadcn baseline 扩展到系统 master shells**：将 `shadcn --preset b38oVUSQ4` 作为整个系统 UI 设计基准，统一扩展到教师端母版页和所有 remaining master shells。(#IJUKL)
- **聊天传输模式优化**：明确 WebSocket 聊天使用 https/WSS 加密传输，提供 http/fallback 降级路径，提升安全性与兼容性。(#IJX2Y)
- **聊天历史查询服务**：新增 `ChatLogQueryService.cs`，为教师端聊天记录查询提供结构化接口，支持多条件过滤和 HTML 编码保护。
- **编辑器上传弹窗样式重写**：新增 `editor-upload-modal.css`，将上传弹窗样式与教师端设计系统对齐，修复多编辑器实例样式污染问题。

### 问题修复
- **Docker 混合部署备份路径不匹配**：彻底修复 `DbBackupPhysicalPath` 在 Docker 混合部署场景下的路径解析问题，确保容器内外路径一致。
- **KindEditor 上传处理器兼容大小写参数**：修复 `KindEditor` 上传 handler 中 `cid/Cid`、`ty/Ty` 等参数大小写不兼容问题。
- **学生打字页布局与交互修复**：中文打字页左对齐排版、加载时显示拼音首字提示；拼音打字苹果累计总数显示；修复打字宝典拼音提示不显示及数据记录丢失问题；IME 输入法下拼音提示不更新。(#IJPFJ9)
- **思维导图下载链接防抖**：为思维导图下载链接增加同步 `preventDefault` 防护，避免与 `exportData('json')` 下载流程冲突。
- **课堂评价页面年级班级选择问题**：修复 `pingjia.aspx` 年级班级下拉选择联动异常。
- **课堂测验多题添加问题**：修复 `exam.aspx` 不能添加多个测验问题的缺陷。
- **给学生加分出错**：修复 `teacher/start.aspx` 中学生加分操作的边界条件处理。
- **课程表时间段列表未初始化错误**：修复 `teacher/kcb.aspx` 页面加载时时间段列表为空的问题。
- **Excel 导入只支持 xls 不支持 xlsx**：扩展 `ip.aspx` 的 Excel 导入功能支持新格式。
- **Seat 目录大小写不一致**：统一 `Seat` 目录引用大小写，修复 Linux 下 404 错误。
- **签到页/机房页/ mythware 页样式修复**：修复 `signin.aspx`、`computers.aspx`、`mythware.aspx` 的样式显示问题。
- **学生页面导航图标一致性**：将学生页面导航中的小图标样式与教师上课页面呈现样式统一。
- **HTML 编辑器预览功能**：为 `student/htmledit.aspx` 添加预览功能，使右侧 iframe 显示内容正常。(#IJMBD9)
- **资料下载需要学分问题**：修复 `student/downfile.aspx` "资料"类型资源下载需要学分的问题。(#IJMWW5)
- **作品列表滚动问题**：修复 `student/mywork.aspx` 作品列表页面无法滚动的问题。(#IJM95J)
- **打字成绩未计入学期总评**：修复教师端打字宝典拼音成绩未计入学期总评的问题。
- **期末总评学分计算问题**：修复期末总评各学分获取数据问题，测验字段从作品中移出单独计算。
- **学生得分计算错误**：修复 `Students.cs` 中 `UpdateAllScore` 方法调用参数数量不足导致的计算错误。
- **服务器日期输入不支持**：移除不支持的服务器日期输入控件。

### 涉及文件
- 上传与编辑器：`teacher/editor-upload-modal.js`、`css/theme/teacher/editor-upload-modal.css`、`js/missionedit.js`
- 思维导图：`student/kitymind.aspx`、`teacher/kitymindshow.aspx`、`js/kitymind.js`
- 数据库备份：`manager/backup.aspx`、`manager/backup.aspx.cs`
- 聊天系统：`App_Code/ChatServer/ChatLogQueryService.cs`、`teacher/chatmanage.aspx`、`teacher/chatmanage.aspx.cs`
- UI 设计系统：`css/theme/teacher/helper.css`、`code/idleturtle.css`、`js/turtleidle.js`
- 学生端页面：`student/showcourse.aspx`、`student/htmledit.aspx`、`student/downfile.aspx`、`student/mywork.aspx`
- 教师端页面：`teacher/pingjia.aspx`、`teacher/exam.aspx`、`teacher/start.aspx`、`teacher/kcb.aspx`、`teacher/ip.aspx`
- 样式修复页：`signin.aspx`、`computers.aspx`、`mythware.aspx`

## 2026-05-20

### 问题修复
- **Sfscore 同步被低速成绩覆盖**：`Pfinger.cs` 中 `saveSpd` 两个重载（3 参和 4 参）的 UPDATE 和 INSERT 四个路径在更新 `Students.Sfscore` 时都直接用当前单次速度覆盖，导致先打出高速再打出低速时 Sfscore 被拉低，评价页英文列不显示最高成绩。改为 `ISNULL((SELECT MAX(Pspd) FROM Pfinger WHERE Psnum=...),0)`，确保始终同步最高速度。
- **studentstats.aspx 空引用异常**：`Students.cs` 的 `GetStudentStats()` 方法未实现，返回 null 导致教师端学生统计页抛出 `NullReferenceException`。实现完整 SQL 查询，联表 Students、Signin、Works 并聚合签到统计、作品统计、加减分等维度数据。
- **pingjia.aspx Stypingskill 列不存在**：GridView 绑定了 `Stypingskill` 列但 DataTable 未包含该列，导致 `HttpException: Property Stypingskill not found`。新增 `AddTypingSkillColumn()` 方法，从 Stscore + Sfscore + Schinese 计算打字技能合计分。
- **中文打字 Enter 键无法切换词语**：`Chinese.js` 中 IME 组合输入期间 `keyup` 事件被浏览器吸收，导致用户输入正确的词语后按 Enter 无法跳到下一个词且提示"请重新输入词语"。新增 `pendingAdvance` 标志位和 `advanceWord()` 函数，匹配成功但 keycount 不足时允许 Enter 补救切换。
- **打字擂台榜按钮样式不渲染**：`allfinger.aspx` 和 `alltyper.aspx` 中按钮使用了 `bg-gradient-to-r from-emerald-* to-teal-*` 等渐变工具类，但项目自定义 Tailwind 构建不含这些类，按钮背景透明不可见。改为 shadcn 风格 `bg-yellow-500 text-white hover:bg-yellow-600 rounded-md shadow-sm`。

### 升级增强
- **指法打字保存条件放宽为 1 分钟或 50 字**：将最低保存门槛从"满 3 分钟且打满 210 字"改为"满 1 分钟或打满 50 字"（OR 逻辑，满足其一即可保存）。涉及 `Finger.js` 配置常量与前端校验、`SaveHandler.ashx` 服务端双重校验、`myfinger.aspx` 页面提示文字。同时新增正确率检查（低于 80% 不保存）替代原字数硬门槛。
- **英雄榜与评价页 shadcn 风格美化**：将 `mychinese.aspx` 和 `myfinger.aspx` 的拼音/英文英雄榜按钮从旧渐变样式统一为 shadcn 设计规范（`bg-yellow-500 rounded-md font-medium transition-colors`）；修复 `pingjia.aspx` 全部 8 个 DropDownList 的 `Width="45px"` 过窄问题，应用项目统一的 select 样式（`bg-slate-50 border rounded-lg focus:ring-blue-500`），使权重数值正常显示。

### 涉及文件
- 英文打字：`js/Finger.js`、`student/SaveHandler.ashx`、`student/myfinger.aspx`
- 中文打字：`js/Chinese.js`、`student/mychinese.aspx`
- 打字排行页：`student/allfinger.aspx`、`student/alltyper.aspx`
- 学生成绩同步：`App_Code/Dal/Pfinger.cs`
- 学生统计数据：`App_Code/Dal/Students.cs`
- 教师评价页：`pingjia/pingjia.aspx`、`pingjia/pingjia.aspx.cs`

## 2026-05-05

### 问题修复
- **style 标签导致编辑器误切换为 Vditor**：courseedit.aspx 学案内容含 `<style>` 标签时，`isLikelyMarkdown()` 将 CSS 的 `* { }` 误判为 Markdown 列表语法，导致 KindEditor 自动切换为 Vditor；此外 `content-show-markdown.js` 的 `getMarkdownSource()` 同样将含 style 的 HTML 误判为 Markdown，用 `marked.parse()` 重新渲染后 HTML 标签被当作文本显示。修复：编辑已有学案时跳过编辑器自动检测；display 页检测到有意义 HTML 结构时跳过 Markdown 渲染，保留服务端渲染结果。(#IJKU3N)
- **myinfo 页面退出按钮文字看不清**：退出按钮 `Text` 初始为空，且 JS 中 `setbar()` 的判断条件 `btnObj.value !== ""` 反了，导致"系统退出"文字永远不会被设置，用户看到的是无文字的红底按钮。修复：服务端直接设置 `Text="系统退出"`，JS 移除无效条件判断。(#IJL0FR)
- **kitymindadd.js 文件损坏导致 switchEditor 未定义**：commit 990d59a 引入占位文本替换了 `isLikelyMarkdown`、`autoSelectInitialEditor`、`safeHtml2Md` 等 8 个函数，导致脚本解析失败，页面编辑器选择器切换时报 `ReferenceError`。修复：从原始提交恢复被替换的函数代码。
- **kitymindadd 页面 KindEditor 宽度受限**：KindEditor 初始化时未指定 `width`，默认继承 textarea 的 830px 固定宽度。添加 `width: '100%'` 使编辑器自适应容器宽度。
- **kitymind.aspx 脚本加载顺序导致 angular 未定义**：`kitymind.js` 使用 `angular.module()` 但其 `<script>` 标签早于 `angular.js` 加载，导致 `ReferenceError: angular is not defined`。修复：将 `kitymind.js` 移至 AngularJS 和 kityminder 组件之后加载。
- **workcheck.aspx 评分卡片优化**：去除学生作品卡片和小组作品卡片的固定宽度限制，使卡片内容自适应；评分按钮（G/A/B/C/D/E）从胶囊形改为矩形标志（`border-radius: 4px`）；当前评分按钮高亮放大显示，未选中按钮半透明减淡，便于教师快速识别评分状态。(#IJJZ64)
- **graphadd.aspx KindEditor 宽度受限**：移除了 `graphadd.css` 中 textarea 的固定 `width: 830px`，并将编辑器容器的 `max-width: 100%` 改为 `max-width: none`，使编辑器自适应容器宽度。
- **graphedit.aspx 页面美化**：将页面从旧的 `cplace/cleft/placehold` 布局迁移至统一的 `content-add` 设计系统，引入绿色主题色系（`--content-add-primary-bg: #15803d`），保持与其他编辑页面一致的视觉风格。新增 `css/theme/teacher/graphedit.css` 作为页面专属样式表。
- **graphedit.aspx 反馈区条件显示**：处理反馈面板仅在 postback 产生错误/成功消息时渲染，初始加载时不再显示空的"处理反馈"标题。
- **graphedit.aspx 实例文件链接高度对齐**：将"查看实例"链接的高度与"发布设置"复选框区域对齐，统一为 `min-height: 2.95rem`。

### 新功能
- **WebSocket 聊天服务器**：新增基于 Mono/.NET 的 WebSocket 聊天服务（端口 8188），为课堂小组讨论提供实时消息推送。包含 RFC 6455 完整协议实现（握手、帧编解码、掩码处理、心跳）、基于 Trie 的敏感词过滤器、按天分文件的聊天日志记录。服务器嵌入 ASP.NET 进程（Global.asax 生命周期管理），新增 `teacher/chatmanage.aspx` 教师管理页面支持启停控制和事件日志查看，作为服务管理的首选方式。(#IJ8EWS)

### 涉及文件
- 编辑器自动检测与同步：`js/courseedit.js`
- 内容展示 Markdown 检测：`js/content-show-markdown.js`
- 学生个人信息页：`student/myinfo.aspx`、`js/myinfo.js`
- 思维导图编辑页：`js/kitymindadd.js`、`teacher/kitymindadd.aspx`
- 思维导图学生页：`student/kitymind.aspx`、`js/kitymind.js`
- 作品检查评分页：`css/theme/teacher/workcheck.css`、`teacher/workcheck.aspx.cs`
- 流程图编辑页美化：`teacher/graphedit.aspx`、`css/theme/teacher/graphedit.css`
- 流程图新建页宽度修复：`css/theme/teacher/graphadd.css`
- WebSocket 聊天服务：`App_Code/ChatServer/ChatServer.cs`、`App_Code/ChatServer/WsContext.cs`、`App_Code/ChatServer/SensitiveFilter.cs`、`App_Code/ChatServer/ChatLogger.cs`、`App_Code/ChatServer/ChatServerManager.cs`、`websocket/Program.cs`、`websocket/sensitive_words.txt`、`websocket/build.sh`、`Global.asax`、`teacher/chatmanage.aspx`、`teacher/chatmanage.aspx.cs`、`teacher/ChatLogProxy.ashx`、`teacher/teachermanage.aspx`、`teacher/Teach.master`、`Dockerfile`、`entrypoint.sh`

## 2026-05-03

### 问题修复
- **program.aspx 侧边栏图标过大**：`prog-sidebar-icon` 内的 SVG 缺少 `width`/`height` 属性，浏览器按默认 300px 渲染导致图标铺满屏幕。补充 `width="16" height="16"`。
- **htmleditor.aspx 点击网页标签不插入内容**：`$(this).html()` 在内容含空白时导致 switch 匹配失败；`style` 标签的插入内容为纯空白，用户无感知。改用 `$.trim($(this).text())` 取纯文本匹配，并修正 `style` 的插入模板为 `<style></style>`。

### 涉及文件
- 编程活动页：`student/program.aspx`
- 网页编辑器脚本：`js/htmleditor.js`

### 新功能
- **学案导航条任务类型图标**：在 `student/showcourse.aspx` 等学案页面的导航条中，每个任务项名称前显示对应类型的 emoji 图标（作业📋、测验📝、讨论💬、编程💻、Python🐍、AI对话🤖等），帮助学生快速识别任务类型。(#IJKU2Z)

### 涉及文件
- 学案导航母版页：`student/Scm.master`、`student/Scm.master.cs`

### 问题修复
- **非闯关模式下作业仍强制按顺序提交**：`student/showmission.aspx.cs` 的前序任务完成检查未受闯关模式开关（`Rpass`）控制，导致无论教师是否勾选闯关模式，学生都必须从第一个作业开始按顺序提交。现在只有闯关模式开启时才执行前序检查，非闯关模式下可任意顺序提交。(#IJKU34)

### 涉及文件
- 学生任务提交页：`student/showmission.aspx.cs`

- **backup.aspx 编译报错 DataView 找不到**：`manager/backup.aspx.cs` 使用了 `DataView` 但缺少 `using System.Data;`，导致页面无法编译。补充该 using 指令。

### 涉及文件
- 数据库备份页：`manager/backup.aspx.cs`

- **中文打字空格计入正确数**：`Typer.js` 的 `checktype` 函数将空格输入视为正确字符并累加计数，导致刷空格可以刷高正确数。移除空格特判，统一按错误处理。(#IJJUYY)
- **中文打字正确数不显示**：`wenzhi` 初始化时仅去除末尾空白，文章内容中的换行符保留，导致用户输入与原文对比时位置错位，`right` 始终为 0。改为去除所有空白字符，同时输入过滤也排除空格。(#IJJUYY)
- **键盘布局在拼音/指法打字页连成一行**：`#keyboard` 的祖先容器使用了 `flex items-center`，导致内部 `float:left` 的按键全部挤成一行。为 `mychinese.aspx` 和 `myfinger.aspx` 的 `#keyboard` 补充 `width:510px; overflow:hidden` 恢复正常换行布局。(#IJJUYY)
- **StyleSheet.css 引用不存在的 bg.png**：`.bg` 类引用了已删除的 `bg.png` 背景图，每次加载页面均触发 404。移除该 `background-image` 声明。
- **typer.aspx 文章列表对齐混乱**：文章标题、文章类型、文章范围等列表头与单元格缺少对齐设置，显示错位。为所有列补充 `HeaderStyle` 和 `ItemStyle` 居中对齐。(#IJJUYY)

### 涉及文件
- 中文打字脚本：`js/Typer.js`
- 拼音打字页：`student/mychinese.aspx`
- 指法打字页：`student/myfinger.aspx`
- 学生端样式：`css/theme/student/StyleSheet.css`
- 打字文章管理：`teacher/typer.aspx`

- **打字练习键盘图片全部 404**：`Finger.js` 和 `Chinese.js` 中图片目录路径使用了 `../Images/Fingering/` 和 `../images/Fingering/`，文件名也使用了 `keyCom.gif`/`keyCom2.gif`，而 Linux 文件系统下实际路径为 `images/fingering/keycom.gif`/`keycom2.gif`（全小写），导致键盘指法图片全部 404。统一修正路径和文件名大小写。(#IJJEXP)
- **打字练习键盘布局连成一行**：`#keyboard` 的祖先容器使用了 `flex items-center`，导致内部 `float:left` 的键盘按键全部挤成一行。为 `#keyboard` 补充 `width:510px; overflow:hidden` 恢复正常换行布局。(#IJJEXP)
- **打字练习页音频自动播放报错**：`autoPlay()` 在用户未与页面交互前被调用，浏览器抛出 `NotAllowedError`。为 `play()` 添加 `.catch()` 静默处理，不影响用户交互后的正常播放。(#IJJEXP)
- **首页及学生页图片 404（chatsleep/robotsleep）**：`index.aspx` 使用了 `../css/` 相对路径引用 StyleSheet.css，导致 CSS 内图片路径解析错误；同时 StyleSheet.css 中图片使用相对路径 `../../images/`，在不同目录层级引用时均会出错。修正 `index.aspx` 路径，并将 CSS 内图片路径改为 `/images/` 绝对路径。

### 涉及文件
- 打字练习脚本：`js/Finger.js`、`js/Chinese.js`
- 打字练习页：`student/myfinger.aspx`
- 学生端样式：`css/theme/student/StyleSheet.css`
- 首页：`index.aspx`

- **机房布置提交后状态不同步**：`seat/computer.aspx` 点击"提交"后，AJAX 成功回调仅更新提示文字，未将内存中的布置数据同步为刚提交的内容，导致用户无法通过"恢复"操作验证提交结果，也无法感知提交是否生效。现在提交成功后同步更新 `window.__computerConfig.this_firstshow`，并为成功/失败消息加上颜色区分。(#IJDQ8G)

### 涉及文件
- 机房布置脚本：`js/seatsave.js`

## 2026-05-03

### 升级增强
- **清理已追踪的编译产物和临时日志**：`Benchmark/bin/`、`PerfBench/bin/` 下的编译输出文件及 `npm_output.log` 此前被错误纳入版本追踪，现从仓库中移除并补充 `.gitignore` 规则，避免后续构建产物再次被提交。

### 涉及文件
- 忽略规则：`.gitignore`

## 2026-05-02

### 问题修复
- **mycourse.aspx 分页器文字颜色不可见**：分页器按钮和页码说明文字使用了 `text-slate-*` 系列颜色类，但项目引用的 `tailwind-utilities-2.2.19.min.css` 是静态提取文件，不包含 `slate` 颜色系列，导致颜色类无效、文字与灰色背景几乎无法区分。将所有 `slate` 颜色类替换为文件中实际存在的 `gray` 系列（`text-gray-600`、`text-gray-700`、`text-gray-900`）。
- **txtformadd.aspx KindEditor 宽度固定 650px**：KindEditor 默认宽度为 650px，初始化时未传入 `width` 参数，导致编辑器无法自适应容器。在 `K.create()` 中加入 `width: '100%'`。
- **txtform.aspx 操作面板图标异常巨大**：内联 SVG 缺少 `width`/`height` 属性，浏览器默认按 300px 渲染，导致图标铺满屏幕。补充 `width="12" height="12"` 属性。

### 涉及文件
- 学生课程页：`student/mycourse.aspx`
- 教师文本表单添加页脚本：`js/txtformadd.js`
- 学生文本表单页：`student/txtform.aspx`


- **学生任务页 CSS 未加载**：`student/showmission.aspx` 中 `<link>` 标签使用 `~/` 加 `runat="server"` 在 Mono/XSP4 环境下不稳定，导致 `showmission.css` 和 `content-show-markdown.css` 未能正确加载，操作面板、切换开关、上传区域等全部无样式。改为与其他学生页一致的相对路径引用。
- **学生任务页 SVG 图标铺满屏幕**：内联 SVG 缺少 `width`/`height` 属性，浏览器默认按 300px 渲染，导致操作面板图标异常放大。在 HTML 中直接为三处 SVG 补充尺寸属性。
- **StyleSheet.css 布局规则污染 showmission 页**：`StyleSheet.css` 的"任务页面美化"节对 `#showcontent` 设置了 `display:flex !important`，与 `showmission.css` 的双列 Grid 布局冲突。将该节及响应式媒体查询中的 `#showcontent` 选择器限定为 `body:not(:has(.prog-wrap)) #showcontent`，排除新版布局页面。
- **Luckysheet 资源路径大小写错误（Linux）**：`plugins/luckysheet/index.html`、`excel.html` 及两个 `luckysheet.umd.js` 打包文件中硬编码了 `../../Plugins/luckysheet/`（大写 P），在 Linux 文件系统下全部 404。统一改为小写 `plugins`。
- **Luckysheet 容器高度为零**：`index.html` 的 `html`/`body` 未设置 `height:100%`，导致 `#lucky { height:90% }` 计算为 0，表格内容区不可见。补充 `html, body { height:100% }` 并将容器改为 `height:100%`。
- **Luckysheet 整页 HTML 直接注入页面**：`xlsxView` 将完整的 `index.html`（含 `<html><head><body>`）嵌入到 `Literal1` 中，导致 DOM 结构混乱、CSS 冲突、luckysheet 定位容器失效。改为生成 `<iframe>` 并通过 `?file=` URL 参数传递文件路径，`index.html` 从 `URLSearchParams` 读取。
- **Office 文件预览走旧 Flash 路径**：`ViewPage.SelectWritePlugin` 用 `Wtype`（活动配置类型，如 `"xls"`）决定渲染方式，但学生实际上传的是 `.xlsx` 文件，导致走 `flashofficehtmltea` 而非 luckysheet。在 `xls/doc/ppt` 等 case 中改为从 `Wurl` 提取实际扩展名，`.xlsx/.docx/.pptx` 分别路由到对应的现代渲染器。

### 涉及文件
- 学生任务页：`student/showmission.aspx`
- 学生端样式：`css/theme/student/showmission.css`、`css/theme/student/StyleSheet.css`
- Luckysheet 插件：`plugins/luckysheet/index.html`、`plugins/luckysheet/excel.html`、`plugins/luckysheet/js/luckysheet.umd.js`、`plugins/luckysheet/static/luckysheet.umd.js`
- 作品渲染：`App_Code/Common/ViewPage.cs`、`App_Code/Common/WordProcess.cs`



### 问题修复
- **KindEditor 弹窗样式冲突修复（续）**：teacher/missionedit.aspx 中 KindEditor 的“插入图片、web视频”弹窗同样存在 CSS 与教师端全局样式冲突问题。复用 missionadd.aspx 已验证的页面内 modal 模式，替换原有 `.ke-dialog` 弹窗，保持与原插件一致的图片上传/链接/标题/对齐/宽高与视频嵌入行为。同时保留 `syncContent()`、Markdown 导入、WangEditor 和 Vditor 现有保存链路不变。

### 涉及文件
- 教师活动编辑页：`teacher/missionedit.aspx`
- 页面脚本：`js/missionedit.js`
- 页面样式：`App_Themes/Teacher/missionedit.css`
- 回归测试：`Tests/TeacherRegressionTests/TeacherRegressionTests.cs`

## 2026-04-30

### 问题修复
- **KindEditor 弹窗样式冲突修复**：teacher/missionadd.aspx 中 KindEditor 的“插入文件、图片、Flash、web视频、思维导图”弹窗因 CSS 与教师端全局样式冲突导致按钮和输入框显示异常。改用页面内自定义 modal 替换原有 `.ke-dialog` 弹窗，移除旧的 TreeWalker/MutationObserver 补丁脚本。新 modal 继续复用 KindEditor 上传后端 `upload_json.aspx`，并补齐 `MissionAdd` 源码级回归测试锁定新交互契约。

### 涉及文件
- 教师活动添加页：`teacher/missionadd.aspx`
- 页面脚本：`js/missionadd.js`
- 页面样式：`App_Themes/Teacher/missionadd.css`
- 回归测试：`Tests/TeacherRegressionTests/TeacherRegressionTests.cs`

## 2026-04-25

### 新功能
- **答题分析页筛选功能增强**：`webform/Analysis.aspx` 新增年级、班级、答卷下拉筛选框，教师可选择目标年级班级和答卷后查看对应的答题分析数据

### 升级增强
- **Answers表订正状态字段补齐**： Answers 表新增 `Arev` 字段用于标记学生答题订正状态，对应的 BLL/DAL/Model 层同步更新
- **数据库迁移版本 1.9.1.5**：新增迁移补齐 Answers 表 Arev 字段，支持老库升级

### 涉及文件
- 答题分析页：`webform/Analysis.aspx`、`webform/Analysis.aspx.cs`
- 答案数据层：`App_Code/Bll/Answers.cs`、`App_Code/Dal/Answers.cs`、`App_Code/Model/Answers.cs`
- 数据库迁移：`App_Code/Utility/DbMigration.cs`、`App_Code/Utility/UpdateGrade.cs`

## 2026-04-23

### 升级增强
- **学生导入模板更新**：更新 `说明必读/学生导入模板.xls`，与当前 Students 表结构保持一致。

### 问题修复
- **切换年级误触发上课状态修复**：`teacher/start.aspx` 中 `Session[Hid + "grade"]` 和 `Session[Hid + "class"]` 同时承担了"记住下拉选择"与"标记上课状态"两个职责，导致教师切换年级后再切回原年级时，PostBack 误判为已开始上课并锁定控件。引入独立的 `Session[Hid + "teaching"]` 专门标记上课状态，页面首次加载时清除，仅在点击"上课"按钮后设置，与年级班级选择 Session 完全解耦。
- **sysinfo.aspx 无 Accept-Language 请求头时 500 修复**：`Computer.GetServerLanguage()` 直接对可能为 null 的 `ServerVariables["HTTP_ACCEPT_LANGUAGE"]` 调用 `.ToString()`，在 curl、GUI 工具等不发送该请求头的客户端下抛出 `NullReferenceException`。改用 `?? ""` 空合并处理。

### 新功能
- **站点统计 JSON API**：新增 `api/SiteStats.ashx`，返回学案总数、学生总数、作品总数、运行时长、进程启动时间、内存占用、数据库大小等字段，供外部 GUI 工具直接消费，无需解析 HTML。

### 涉及文件
- 教师上课页：`teacher/start.aspx.cs`
- 系统信息：`App_Code/Common/Computer.cs`
- 站点统计接口：`api/SiteStats.ashx`
- 学生导入模板：`说明必读/学生导入模板.xls`

## 2026-04-20

### 升级增强
- **Students 表座位与运行时字段补齐**：`sql/learnsite.sql` 补入 `SigninCount`、`Sfixedip`、`Sseat`、`Theme` 四个字段及默认值，新装库可直接获得完整结构；同时新增迁移版本 `1.9.1.4`，老库升级时通过 `UpdateTable1830` 自动补齐缺失字段，避免运行时因字段不存在导致签到、座位、主题功能异常。

### 涉及文件
- 数据库初始化脚本：`sql/learnsite.sql`
- 迁移链与版本检测：`App_Code/Utility/DbMigration.cs`、`App_Code/Utility/UpdateGrade.cs`
- 回归测试：`Tests/TeacherRegressionTests/AdminBootstrapRegressionTests.cs`

## 2026-04-18

### 新功能
- **源码构建来源可见化**：教师端与管理端版本区现在会在保留 `.git` 的源码工作区中补充分支名与短提交号，便于区分“同版本号但来源不同”的实例，并明确开发分支与发布线的比较边界。

### 问题修复
- **初始化与升级重复创建 admin 修复**：收紧数据库初始化与升级链路中的管理员种子写入逻辑，避免新装或升级后出现两个 `admin` 用户、影响默认管理入口识别和后续运维排查。
- **AI Provider 编辑保存与按钮样式修复**：`teacher/aiconfig.aspx` 编辑弹窗改为保留已配置的 API Key，不再把掩码误保存回数据库；同时把测试连接、保存和导入按钮样式收口到局部作用域，修复被母版页全局按钮规则覆盖后的配色和可读性问题，并补强 Windows 下测试请求兼容性。
- **学生学案导航标题截断优化**：`student/Scm.master` 的活动标题截断从简单长度裁剪改为按中英文宽度折算，避免长标题挤压导航布局，同时保留更可读的关键前缀。
- **在线更新检测健壮性修复**：教师端与管理端的远端更新检测改为统一使用仓库 raw `release.log` 和 `update.json`，并对 403、空响应、非 JSON 返回和元数据版本不一致场景做静默降级，避免后台页面控制台继续报错或错误提示下载入口。

### 升级增强
- **版本真值与发布元数据统一**：`release.log` 继续作为系统唯一版本真值，发布脚本在打包前会强制写入版本并校验 `update.json` 同步；本次发版升级到 `v2.0.1.20260418111118`，用四段数字版本兼容现有页面比较逻辑，同时保留时间戳区分不同发布批次。

### 涉及文件
- 发布与版本治理：`release.log`、`update.json`、`scripts/build_release.sh`、`CONTRIBUTING.md`、`docs/releases/RELEASE_NOTES_2026-04-18.md`
- 教师端与管理端版本区：`teacher/Teach.master`、`teacher/Teach.master.cs`、`manager/Manage.master`、`manager/Manage.master.cs`、`teacher/systeminfo.aspx.cs`
- AI Provider 与学生导航：`teacher/aiconfig.aspx`、`student/Scm.master`
- 初始化与回归测试：数据库初始化相关代码与 `Tests/CommonLogicTests`、`Tests/TeacherRegressionTests`

## 2026-04-16

### 新功能
- **学案创建支持选择学期**：在学案创建页面将默认的当前学期文本替换为下拉选择，允许教师在创建时直接指定目标学期。

### 问题修复
- **脑图实例缺失时禁用无效链接**：`teacher/kitymindshow.aspx.cs` 在未配置实例文件时改为显示“暂无实例文件”，同时为教师端后台表单链接补充禁用态样式，避免页面继续渲染空跳转链接造成误点击和视觉混淆。
- **作品展示页皮肤干扰与滚动异常修复**：`teacher/workcheck.aspx` 移除旧的教师主题皮肤和 Tailwind utilities 依赖，改为完全使用独立样式表控制按钮与布局，并在 `workcheck.css` 补齐页面边距、滚动与基础间距规则，避免旧皮肤注入导致按钮样式混杂和页面滚动表现异常。

### 涉及文件
- 教师端学案创建页：`teacher/coursecreate.aspx`、`teacher/coursecreate.aspx.cs`
- 教师端脑图展示页：`teacher/kitymindshow.aspx.cs`、`App_Themes/Teacher/admin-form.css`
- 教师端作品展示页：`teacher/workcheck.aspx`、`App_Themes/Teacher/workcheck.css`

## 2026-04-14

### 新功能
- **在线版本更新检测与下载**：在项目根目录新增 `release.log` 存放本地版本，同时在教师后台与管理后台侧边栏底部的版本号处引入 Gitee 最新版本检测。当有新 release 时，会在版本号下方高亮提示并提供一键下载对应压缩包的入口。

### 问题修复
- **页面全屏布局失效与干扰样式修复**：移除了 `manager/clearold.aspx`、`manager/copygood.aspx`、`manager/dbupgrade.aspx` 等页面错误引用的 `StylesheetTheme="Teacher"`，并彻底清理过期 `SkinID`，解决主题被启用时加载过多不相关 CSS 样式引发的宽度无法自适应全屏及排版冲刷问题。

### 升级增强
- **发布说明目录结构优化**：新建 `docs/releases/` 目录专门用于归档 `RELEASE_NOTES_*.md` 发版说明，以保持项目根目录整洁，并在 `CONTRIBUTING.md` 中同步更新相关路径规约。

### 涉及文件
- 管理后台与升级页：`manager/clearold.aspx`、`manager/copygood.aspx`、`manager/dbupgrade.aspx`
- 结构规约更新：`docs/releases/`、`CONTRIBUTING.md`、`release.log`

## 2026-04-12

### 问题修复
- **学案列表日期列恢复居中显示**：`teacher/course.aspx` 相关样式补齐日期列的居中规则，避免课程管理页中“日期”列与其他操作列视觉错位。
- **课堂守则页返回入口修正**：`student/myrule.aspx` 将原“关闭”按钮改为“返回首页”，避免学生在普通浏览场景下点击后直接关闭窗口。
- **考试管理标题可读性修复**：`exam/examlist.aspx` 为 `exam-hero` 补充深色渐变背景并同步调整标题文字颜色，解决标题与浅背景对比不足的问题。
- **活动预览页选项区横向排布修复**：`teacher/missionshow.aspx` 补齐 `missionshow.css` 引用，并对“是否提交、上次作品、是否发布、小组合作”四个选项做局部样式覆盖，修复其错误继承编辑页整块样式后占满整行的问题。

### 升级增强
- **学案管理页顶部操作区整合**：`teacher/course.aspx` 将“导入学案”“学案仓库”移动到“添加学案”右侧，并补充按钮间距，减少页面底部重复操作区，提高教师端常用操作集中度。
- **活动预览页渲染开关视觉升级**：`teacher/missionshow.aspx` 的 Markdown 与 Reveal 渲染开关改为更清晰的紫蓝渐变风格，增加状态文案、焦点态与层次阴影，提升可辨识性与交互质感。

### 涉及文件
- 教师端学案与活动页：`teacher/course.aspx`、`App_Themes/Teacher/course.css`、`teacher/missionshow.aspx`、`App_Themes/Teacher/missionshow.css`
- 学生与考试页面：`student/myrule.aspx`、`exam/examlist.aspx`

## 2026-04-10

### 新功能
- **首页站点标题支持配置化显示**：`index.aspx` 改为优先展示站点配置中的标题，首页品牌信息可以跟随站点设置统一调整，避免继续写死默认名称
- **学生入口页补齐统一头尾信息**：`student/mynum.aspx`、`student/myrule.aspx`、`student/register.aspx` 新增与首页一致的站点头部和状态页脚，学生在学号查询、课堂守则和注册场景下也能直接看到站点标题、学期、机房主机和教师入口

### 升级增强
- **学生入口页信息展示复用现有站点配置**：相关后台代码统一补齐 `SiteTitle` 读取、页面标题设置与页脚状态展示逻辑，减少学生入口页与首页之间的信息割裂，便于后续继续统一公共入口体验
- **课程页面按钮样式优化**：`teacher/works.aspx` 优化课程操作按钮的尺寸、对齐和交互效果，新增学期总评按钮专用样式，提升按钮可点击区域和视觉层次

### 涉及文件
- 首页与公共入口：`index.aspx`、`index.aspx.cs`
- 学生入口页：`student/mynum.aspx`、`student/mynum.aspx.cs`、`student/myrule.aspx`、`student/myrule.aspx.cs`、`student/register.aspx`、`student/register.aspx.cs`
- 课程页面：`teacher/works.aspx`

## 2026-04-09

### 新功能
- **量规项管理页面卡片式重构**：`teacher/gaugeitem.aspx` 重构为现代卡片式布局，引入独立样式表 `gaugeitem.css`，增加 Hero 区域、说明卡片和量规项列表分区，提升页面可读性和维护性
- **帮助中心页面布局重构**：`teacher/helper.aspx` 统一使用 lesson-shell 布局模式，新增 `helper.css` 样式表，优化信息展示和工具链接网格布局
- **任务添加页 AI 助手面板优化**：`teacher/missionadd.aspx` 的 AI 助手面板增加使用建议提示和更清晰的标题描述，样式通过 `missionadd.css` 独立管理
- **教师端菜单折叠交互增强**：`teacher/Teach.master` 新增菜单折叠状态记忆（localStorage）和平滑过渡动画，提升教师端导航体验

### 问题修复
- **量规项删除按钮空值保护**：`teacher/gaugeitem.aspx.cs` 补齐删除按钮空值判断，避免异常数据下出现 `NullReferenceException`

### 升级增强
- **页面样式表外置化**：为 `gauge.aspx`、`aiconfig.aspx`、`helper.aspx`、`missionadd.aspx` 等页面新增/重构独立样式表，统一资源组织方式，提升离线可用性与后续维护性
- **团队协作文档完善**：新增 `CONTRIBUTING.md` 贡献指南、`.github/pull_request_template.md` PR 模板，并在 `README.md` 中补充协作文档链接

### 涉及文件
- 教师端页面重构：`teacher/gaugeitem.aspx`、`teacher/gauge.aspx`、`teacher/helper.aspx`、`teacher/missionadd.aspx`、`teacher/aiconfig.aspx`、`teacher/Teach.master`
- 样式表资源：`App_Themes/Teacher/gaugeitem.css`、`App_Themes/Teacher/gauge.css`、`App_Themes/Teacher/missionadd.css`、`App_Themes/Teacher/helper.css`、`App_Themes/Teacher/aiconfig.css`
- 团队协作：`CONTRIBUTING.md`、`.github/pull_request_template.md`、`README.md`

## 2026-04-07

### 新功能
- **数据库首次安装初始化增强**：`upgrade.aspx` 现在支持在已连通 SQL Server 但目标数据库不存在时，直接自动创建 `learnsite` 数据库并完成基础表结构导入与初始化迁移；当目标数据库已存在但仍为空库时，也可一键完成建表与初始化
- **后台数据库升级页初始化入口**：`manager/dbupgrade.aspx` 新增“创建数据库并初始化 / 创建数据表并初始化”入口，后台可直接识别“数据库不存在”“空库未初始化”“需要升级”“已是最新版”等不同状态并执行对应操作
- **Reveal.js 演示能力增强**：任务与学案相关页面补充 Reveal.js 演示模式切换、官方主题支持和全屏状态联动，改善学生查看演示型内容时的展示体验

### 问题修复
- **空库初始化握手失败修复**：针对新建数据库后立即连接目标库时偶发出现的 `pre-login handshake` 异常，增加数据库就绪等待与短时重试机制，降低首次初始化失败概率
- **数据库连接与跳转流程修复**：优化升级页和相关入口页的数据库可用性判断、跳转与提示信息，减少连接异常时的误导性提示
- **Reveal.js 与离线资源兼容修复**：将 Reveal.js 主题和相关样式资源补齐为本地化引用，修复主题切换、离线访问和页面局部样式丢失问题

### 升级增强
- **数据库初始化公共工具抽取**：新增 `DatabaseSetupHelper`，统一封装连接配置读取、`master` 可用性检查、目标数据库存在性判断、建库、等待新库可连接与建表重试逻辑，减少升级页与后台升级页的重复实现
- **SQL 脚本导入能力补强**：`SqlHelper` 新增可指定目标连接串的建表导入入口，方便首次安装、空库初始化和后续扩展初始化流程复用
- **页面样式与资源外置化延续**：继续整理教师端、管理端与任务相关页面的内联样式/脚本，统一资源组织方式，提升离线可用性与后续维护性

### 涉及文件
- 数据库初始化与升级：`upgrade.aspx`、`upgrade.aspx.cs`、`manager/dbupgrade.aspx`、`manager/dbupgrade.aspx.cs`、`App_Code/Utility/DatabaseSetupHelper.cs`、`App_Code/Utility/SqlHelper.cs`
- Reveal.js 与任务展示：任务编辑/展示相关页面、Reveal.js 本地主题与样式资源

## 2026-04-06

### 新功能
- **AI 量规生成 skill 场景落地**：`teacher/gauge.aspx` 新增量规创建 AI 流程，点击“添加量规”后通过 SSE 实时显示后端真实进度，自动调用默认 AI Provider 生成量规项，并在 `teacher/gaugeitem.aspx` 中展示生成结果、Provider 名称和明细预览
- **量规 AI 二次生成增强**：`teacher/gaugeitem.aspx` 新增“重新用AI生成一次”和“追加AI生成”两个入口，支持覆盖生成与保留原量规后追加生成，过程同样使用 SSE 实时进度
- **学生测验 AI 评估 skill**：新增默认 `student_exam` 场景 skill“AI测验评估助手”，学生在 `student/myexam.aspx` 提交测验后会自动调用默认 AI Provider 生成评估摘要、分析建议和学习日志，并把结果入库
- **教师端实时动态 AI 详情 modal**：`teacher/start.aspx` 的实时动态学生卡片支持点击查看详情，modal 中展示学生 AI 测验评估概览、Provider、Skill、生成时间、学习日志和可读化答题记录
- **学生测验 AI 评估存储表**：新增 `AIStudentExamAssessment` 表及迁移 `1.9.1.1`，用于保存学生测验 AI 分析结果、答题日志与学习日志
- **问卷设置中心**：新增 `teacher/surveysettings.aspx`，教师可集中配置问卷开关、说明和相关参数，配合 `Survey` 的 BLL/DAL/Model 调整，补齐问卷管理入口
- **测验与问卷体验升级**：重做 `student/myexam.aspx`、`webform/exam.aspx`、`webform/preview.aspx` 与 `lessons/presurvey.aspx` 的界面和交互，并新增问卷设置中心，统一测验、预览、打印和问卷管理体验
- **活动页与编辑器能力增强**：新增 `CustomActivityCatalog`、`IframeUrlHelper`，提升 `student/iframe.aspx` 的活动解析能力，同时升级像素画编辑器以及多类学生活动页、AI 工具页的工具栏和操作体验

### 问题修复
- **量规 AI 重新生成安全性优化**：覆盖模式改为“先生成后替换”，避免 AI 调用失败时先清空原量规项
- **答题日志可读性提升**：教师端实时动态 modal 不再直接显示原始答题 JSON，而是解析为逐题的正确/错误清单和学生作答内容
- **教师端富文本编辑器样式修复**：排查所有接入 Vditor 和 WangEditor 的教师页面，补齐缺失的 CSS 引入，修复 `programedit.aspx` 等页面因漏载样式导致的工具栏、按钮和编辑区错位放大问题
- **静态前端库本地化**：将教师端编辑器资源以及全站使用的 Tailwind utilities、Font Awesome、clipboard.js、FileSaver.js 等静态库切换为本地文件，减少对外部 CDN 的依赖
- **学生测验 AI 评估兼容修复**：当数据库尚未创建 `AIStudentExamAssessment` 表时，学生提交测验不再失败，教师端实时动态也不会因读取 AI 评估表异常而整体失效；同时补充了教师端学生管理页控件类型不一致导致的 `InvalidCastException` 修复
- **Tailwind 本地版本回退修复**：将误替换为 Tailwind v4 本地文件的页面统一改回匹配原 CDN 的 `2.2.19 utilities` 本地版本，修复教师端顶部栏、侧边栏等布局样式回归问题
- **问卷、测验与活动页稳定性修复**：修正 `Survey` 数据映射、测验提交流程、像素画编辑处理和活动目录逻辑，减少教师端与学生端在问卷、测验和活动页中的异常情况
- **课程与升级页逻辑修正**：补齐 `teacher/courseshow.aspx.cs`、`upgrade.aspx.cs`、`start.aspx.cs` 等页面的边界处理，提升课程展示和升级流程稳定性

### 升级增强
- **数据库升级中心预检查**：`upgrade.aspx` 新增数据库类型识别、升级结论、风险等级、待执行迁移列表和风险提示，帮助用户在“解压覆盖旧站点再升级”的场景下先判断是否适合直接升级
- **升级迁移自动补齐**：升级入口现在会在旧补丁链之后自动执行 `DbMigration.RunAllPending()`，确保新版本迁移（例如 `1.9.1.1`）不会因为旧升级入口遗漏而失效
- **升级检查辅助工具**：新增“重新检查数据库”和“导出检查报告”能力，并显示当前连接数据库名、最近预检查时间，以及按结构变更 / 初始化数据 / 性能优化分组的迁移清单
- **升级页长列表与高风险交互优化**：对“升级前检查结果”“风险提示”“待执行迁移”及分组迁移列表增加默认折叠、展开/收起按钮和高风险高亮；当系统判断“不能直接升级”时，会自动禁用升级按钮，避免误操作
- **升级页首屏信息压缩与版本对比优化**：将数据库名、预检查时间和迁移版本对比统一到紧凑概览区，移除多余版本目标卡片，简化为“旧版本 → 新版本”展示，并把升级说明改为默认摘要 + 按需展开，缩短首屏高度

### 涉及文件
- AI 量规与测验评估：`teacher/gauge*`、`teacher/start.aspx`、`student/myexam.aspx`、`student/uploadexam.ashx`
- 问卷与试卷：`teacher/surveysettings.aspx`、`lessons/presurvey.aspx`、`webform/exam.aspx`、`webform/preview.aspx`
- 活动页与编辑器：`student/iframe.aspx`、`student/Scm.master.cs`、`teacher/pixel*.aspx`、`js/toolbar-buttons.css`
- 后端与迁移：`App_Code/Common/*`、`App_Code/Dal/Survey.cs`、`App_Code/Bll/AIStudentExamAssessment.cs`、`App_Code/Utility/DbMigration.cs`

## 2026-04-05

### 新功能
- **学生端 `prog-*` 设计系统落地**：将使用 `Scm.master` 的学生页面统一迁移到 `prog-*` 视觉与布局体系，减少对运行时 Tailwind 的依赖，并统一按钮、卡片、侧栏与内容区样式

### 问题修复
- **学案导航与 sticky 侧栏修复**：调整 `Scm.master` 导航解析逻辑，并移除影响 `position: sticky` 的裁剪样式，修复学案导航不显示和侧栏滚动消失的问题
- **旧皮肤样式覆盖修复**：压制 `buttonSkinPink`、`HyperLinkPink` 等皮肤注入的内联样式，避免按钮尺寸、字号和背景色破坏新版页面布局

### 涉及文件
- 母版页与导航：`student/Scm.master`
- 学生端页面：`student/program.aspx`、`student/showcourse.aspx`、`student/txtform.aspx`、`student/showmission.aspx`、`student/showtask.aspx`、`student/console.aspx` 等

## 2026-04-03

### 新功能
- **教师端界面现代化升级**：manager 与教师后台页面统一改为更轻量的浅色视觉体系，优化卡片、表格、布局宽度、机房选择和上传交互
- **AI 教学能力接入**：任务创建页新增 AI 教学助手侧边栏，`aiprovider_api.ashx` 新增 chat 接口，支持通过默认 AI Provider 生成内容
- **课程与后台功能增强**：课程编辑支持学案封面图上传与预览，管理控制台增加快捷退出入口

### 问题修复
- **空值检查增强**：`start.aspx.cs` 和 `student.aspx.cs` 添加 room model 空值检查，防止 null 引用异常
- **课程列表组件优化**：`courseshow.aspx` 从 GridView 改为 Repeater，简化代码结构
- **删除逻辑优化**：课程菜单删除操作使用模型获取数据，避免依赖行索引
- **复选框样式改进**：教师添加页面的权限复选框使用自定义样式，对齐更合理

### 升级增强
- **后台交互与代码结构优化**：精简课程菜单拖拽排序逻辑，合并冗余分支，并在多个后台页面中同步提升可维护性与交互一致性

### 涉及文件
- 教师与管理后台：`teacher/systeminfo.aspx`、`teacher/works.aspx`、`teacher/student.aspx`、`teacher/index.aspx`、`teacher/Teach.master`
- 课程与任务：`teacher/courseedit.aspx`、`teacher/courseshow.aspx`、`teacher/missionadd.aspx`
- 学生与工具页：`student/chat.aspx`、`student/kitymind.aspx` 及相关学生页面
- AI 与开发环境：`aiprovider_api.ashx`、测试项目、`start_dev.sh`

## 2026-04-02

### 新功能
- **AI 模型提供商管理上线**：新增 `aiprovider.aspx` 页面，支持新增、编辑、删除、测试连接和批量导入 AI Provider 配置，并自动完成建表和默认数据初始化
- **编辑器与教师后台现代化升级**：课程与活动编辑页支持 KindEditor、WangEditor、Vditor 切换，教师后台同步完成一轮现代化 UI 改造
- **学生端与周边工具界面重构**：学生页面及 `student/chat.aspx`、`student/kitymind.aspx` 等工具页改为更现代的自适应布局与交互风格
- **测试与开发环境补强**：引入 xUnit 测试基础设施，并新增 `start_dev.sh` 以简化本地开发环境启动

### 问题修复
- **AI 接口与编辑器兼容修复**：修复 `aiprovider_api.ashx` 编译问题、Vditor `html2md` 初始化异常，并切换到更可用的编辑器静态资源来源
- **教师端页面结构修复**：修复 `teacher/works.aspx`、`teacher/student.aspx`、`teacher/index.aspx` 和 `teacher/Teach.master` 中的结构与样式问题，提升后台页面稳定性
- **开发环境与弹窗逻辑修复**：替换不可用的 MSSQL 镜像，并将教师模块的 TinyBox 弹窗统一为母版页共享 Modal 组件

### 升级增强
- **后台入口与可维护性增强**：教师导航栏新增 AI 模型提供商入口，多个页面在这次重构中同步减少重复代码并提升可维护性

### 涉及文件
- AI Provider 与编辑器：`aiprovider.aspx`、`aiprovider_api.ashx`、`teacher/courseedit.aspx`、`teacher/missionadd.aspx`、`teacher/missionedit.aspx`
- 教师后台：`teacher/systeminfo.aspx`、`teacher/works.aspx`、`teacher/student.aspx`、`teacher/index.aspx`、`teacher/Teach.master`
- 学生与工具页：`student/chat.aspx`、`student/kitymind.aspx` 及相关学生页面
- 测试与开发环境：测试项目、`start_dev.sh`

## 2026-04-01

### 问题修复
- **SQL 注入安全修复**：修复 `SurveyFeedback.GetClassScore` 与 `Soft.cs` 中的 SQL 注入风险，统一改为更安全的参数化查询方式

### 升级增强
- **核心查询与批处理性能优化**：对成绩统计、自动分配、排序、列表拼接和批量更新等逻辑进行集中优化，减少 N+1 查询、字符串分配和逐条数据库写入带来的开销
- **基础代码清理与重构**：清理冗余构造函数、注释代码和多处重复实现，重构 SQL 脚本解析与资源释放逻辑，提升底层代码可维护性

### 涉及文件
- 安全修复：`SurveyFeedback`、`Soft.cs`
- 性能优化：`TopicReply`、`Students`、`Computers`、`TurtleQuestion`、`Courses`、`SoftCategory`、`TxtFormBack`
- 基础重构：`SharpZip.cs`、`UpdateStscore`、`DbLinkEdit`、`SqlHelper`、`SurveyQuestion` 及多个工具类

## 2026-03-31

### 升级增强
- **常规业务更新**：同步罗老师的常规功能与业务调整

## 2026-03-27

### 新功能
- **项目源码基线切换**：以周老师 `LearnSiteCode2026-1-27` 源码为基础继续开展后续改造

### 升级增强
- **工程兼容性升级**：批量统一项目文件编码为 UTF-8，并更新 `web.config` 以支持 .NET 4.8 运行环境

### 涉及文件
- 项目配置与编码：全站项目文件、`web.config`

## 2026-03-01

### 升级增强
- **上游版本同步**：同步 `2026-1-5` 版本的更新内容，为后续改造提供统一基础

## 2026-02-26

### 新功能
- **学案模板补充**：新增来源于 `openlearnsite.com` 的学案模板资源

### 升级增强
- **项目结构与文档整理**：完成项目结构梳理，并更新 `README` 说明文档

### 涉及文件
- 项目结构与文档：目录结构、`README`
- 模板资源：学案模板相关文件

## 2026-02-25

### 新功能
- **Docker 环境配置补充**：新增 `web.config.docker`，为容器化部署与开发环境提供独立配置

### 升级增强
- **项目初始化整理**：统一全站文件编码为 UTF-8，调整目录结构，并同步优化项目说明文档

### 涉及文件
- 配置文件：`web.config.docker`
- 工程整理：全站文件编码、目录结构、项目说明文档

## 2026-01-10

### 新功能
- **源码版本入库**：导入 LearnSite 信息学习平台 `2025-12-30` 版源码，以及 `LearnSiteCode2026-1-5` 版源码

### 涉及文件
- 基础源码：LearnSite 平台初始代码与对应资源文件

## 2025-11-01

### 新功能
- **新课标能力增强**：补充更多符合 `2025-09-19` 新课标要求的功能内容

## 2024-09-14

### 新功能
- **项目初始化**：完成项目初始提交（Initial commit）
