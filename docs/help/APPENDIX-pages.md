# 附录 · 全站页面 → 章节映射表

> **用途**：写正文时按本表把页面归入章节；也能反查「某个页面该写在哪一章」。
> **依据**：`teacher/`、`student/`、`manager/`、`exam/`、`webform/` 下的实际页面清单，加上各分册已确认的「本章页面」列。
> **标记**：本表的页面归属已逐页打开核实；原「待核对」条目已全部归类（见第六节）。
> **覆盖**：管理端 17（`manager/` 目录）· 另含 `Seat/house.aspx` 与站点根目录 `upgrade.aspx` · 教师端 132 · 学生端 86 · 题库与课堂测验 18（`exam/` 6 + `webform/` 4 + `examext/` 8）。

## 一、管理端（第 1 册 · 管理员手册）

### 第 1 章 系统设置

| 页面 | 说明 |
| --- | --- |
| `manager/index.aspx` | 管理端首页 / 入口 |
| `manager/setting.aspx` | 站点级设置（站点名称、首页信息、功能开关等） |

### 第 2 章 班级、教室与机房

| 页面 | 说明 |
| --- | --- |
| `manager/createroom.aspx` | 新建教室 / 机房（菜单名「班级设置」，实为班级列表的批量生成与单个维护） |
| `manager/roomselect.aspx` | 班级选择：给教师分配任教班级（从教师管理列表进入） |
| `manager/divide.aspx` | 重新分班（Excel 按姓名替换班级） |
| `manager/timeslotprofiles.aspx` | 作息学段档案（学段名称 + 年级区间） |
| `manager/upgrade.aspx` | 学年升班（**已核实：不是“升级/迁移入口”，与根目录 `upgrade.aspx` 不同**） |
| `Seat/house.aspx` | 机房布置：机房列表 + 座位图（`Seat/computer.aspx`）+ 编号↔IP 对应（`Seat/ip.aspx`） |
| `teacher/computers.aspx` | 计算机管理（IP 与机器名对应浏览）；**已核实为教师端页面**，从 `teacher/teachermanage.aspx`、`teacher/systeminfo.aspx` 进入 |

### 第 3 章 账号管理

| 页面 | 说明 |
| --- | --- |
| `manager/teacher.aspx` | 教师账号列表 |
| `manager/teacheradd.aspx` | 新增教师账号 |
| `manager/teacheredit.aspx` | 编辑教师账号 |
| `manager/studentimport.aspx` | 批量导入学生名单 |
| `manager/showstudent.aspx` | 学生账号查看 / 检索 |

### 第 4 章 数据维护

| 页面 | 说明 |
| --- | --- |
| `manager/backup.aspx` | 数据备份与恢复（备份文件落在网站 `BackupDb` 目录） |
| `manager/clearold.aspx` | 清理历史数据（过期学年记录、打字成绩、清空班级学生） |
| `manager/copygood.aspx` | 优质内容复制（推荐作品备份到 `GoodStore` 目录） |
| `manager/dbupgrade.aspx` | 数据库升级（创建库/表、一键升级、标记迁移为完成） |
| `manager/export_openlearn_next.aspx` | 导出为 OpenLearn 新版数据（`legacy-export.json` + `resources/`） |
| `upgrade.aspx`（站点根目录，非 `manager/`） | 数据库升级中心：旧版升级与首次安装初始化（**执行后应删除**） |

### 第 5 章 部署与升级

> 本章**没有独立页面**：讲的是 `web.config`、`Dockerfile`、`entrypoint.sh`、`App_Data` 写权限、`/help/` 静态目录放行等部署配置，按 [01-admin.md](01-admin.md) 第 5 章的要点清单展开即可。

## 二、教师端（第 2 册 · 教师手册）

### 第 1 章 上课与课堂管理

| 页面 | 说明 |
| --- | --- |
| `teacher/index.aspx` | 教师端入口（**已核实**：登录后重定向到 `teacher/infomation.aspx`） |
| `teacher/start.aspx` | 教师首页：选班 → 上课开始 → 签到监控 |
| `teacher/signin.aspx` | 签到记录汇总、导出签到表 / 缺席表 |
| `teacher/signshow.aspx` | 某日签到与未签到明细 |
| `teacher/signinmanage.aspx` | 批量加减分、未签到统一扣分 |
| `teacher/notsign.aspx` | 缺席备注弹窗（缺席原因与扣分） |
| `teacher/myseat.aspx` | 机房座位预览（选机房后列机号 / IP / 坐标；**已核实**） |
| `teacher/seatmanage.aspx` | 座位编排（按学号分配 / 从记录导入 / 清空） |
| `teacher/grouping.aspx` | 分组管理（手工 / 自动分组） |
| `teacher/ipstudent.aspx` | 按 IP 查该机近三个月登录过的学生 |
| `teacher/PostClassCheck.aspx` | 课后检查中心（座位巡检、加减分登记；**已核实**当前无其它页面入口） |
| `teacher/logout.aspx` | 退出登录 |
| `teacher/infomation.aspx` | 教师基本信息页：欢迎回来、当前学期、我的班级列表、退出登录（**已核实**：教师登录后 `index.aspx` 重定向到此页） |
| `teacher/helper.aspx` | 帮助中心：安装使用说明、QQ 群、官网地址（左侧菜单「帮助」；**已核实**） |
| `teacher/systeminfo.aspx` | 网站基本情况：服务器信息与数据表统计，可打开异常日志（左侧菜单「状态」；**已核实**） |
| `teacher/sitelog.aspx` | 站点异常日志：无记录时提示「当前未发现异常情况记录！」（从 `systeminfo.aspx` 打开；**已核实**） |

### 第 2 章 学案建设

| 页面 | 说明 |
| --- | --- |
| `teacher/course.aspx` | 学案列表 |
| `teacher/coursecreate.aspx` | 新建学案 |
| `teacher/courseedit.aspx` | 编辑学案与步骤编排 |
| `teacher/courseshow.aspx` | 学案预览 / 展示 |
| `teacher/courseold.aspx` | 往期学案（复用） |
| `teacher/courseimport.aspx` | 学案导入 |
| `teacher/coursedel.aspx` | 学案删除 |
| `teacher/courseanalyse.aspx` | 学案维度分析 |
| `teacher/coursetotal.aspx` | 学案汇总 |
| `teacher/workpackage.aspx` | 作品 / 资源打包 |
| `teacher/package.aspx` | 打包（导入导出） |
| `teacher/problem.aspx` | 控制台 / 测评（`Ltype=9`）题目的增删改（标题「添加试题」；从 `consoleshow.aspx.cs` 带 `?nid=&ncid=&pid=` 跳入；**已核实**） |
| `teacher/qrcodeadd.aspx` | 二维码步骤（`Ltype=17`）主题新增页（标题「二维码主题添加」；现由 `pixeladd.aspx` 承担，本页**未发现界面入口**） |
| `teacher/mygraph.aspx` | mxGraph 流程图编辑辅助页（标题「流程图」，按 `?url=` 读取 XML；**未发现界面入口**） |

**步骤类型对应的配套资源页**（`add` 建 / `edit` 改 / `show` 展示）：

| 步骤类型 | 页面 |
| --- | --- |
| Python 代码 | `teacher/pythonadd.aspx`、`teacher/pythonedit.aspx`、`teacher/pythonshow.aspx` |
| 积木 / 编程工程 | `teacher/programadd.aspx`、`teacher/programedit.aspx`、`teacher/programshow.aspx` |
| 网页 | `teacher/htmladd.aspx`、`teacher/htmledit.aspx`、`teacher/htmlshow.aspx` |
| 表格 | `teacher/exceladd.aspx`、`teacher/exceledit.aspx`、`teacher/excelshow.aspx` |
| 图表 | `teacher/graphadd.aspx`、`teacher/graphedit.aspx`、`teacher/graphshow.aspx` |
| 像素画 | `teacher/pixeladd.aspx`、`teacher/pixeledit.aspx`、`teacher/pixelshow.aspx` |
| 思维导图 | `teacher/kitymindadd.aspx`、`teacher/kitymindedit.aspx`、`teacher/kitymindshow.aspx` |
| 控制台 / 测评 | `teacher/consoleadd.aspx`、`teacher/consolepreview.aspx`、`teacher/consoleshow.aspx` |
| 网页课件 | `teacher/wareadd.aspx`、`teacher/wareedit.aspx`、`teacher/wareshow.aspx` |
| 测评判题参数 | `teacher/judgeedit.aspx` |

> **已核实**：教师端怎么建、学生端怎么打开，以及 `Ltype` 1–39 全表见 [02-teacher.md](02-teacher.md) 第 2 章 2.5、2.6。
> 补充结论：`Ltype=15` 在**学案步骤**里是「思维导图」（非拖拽题，拖拽题是题型编码）；`Ltype=39` 是学案内「课堂测验」（`webform/exam.aspx`）。

### 第 3 章 任务与作业

| 页面 | 说明 |
| --- | --- |
| `teacher/missionadd.aspx` | 新增任务 |
| `teacher/missionedit.aspx` | 编辑任务 |
| `teacher/missionshow.aspx` | 任务展示 |
| `teacher/works.aspx` | 作品列表（作业收件箱） |
| `teacher/workcheck.aspx` | 作品查看 / 批改 |
| `teacher/worknoscore.aspx` | 未评分作品 |
| `teacher/workshow.aspx` | 作品详情 |
| `teacher/studentwork.aspx` | 单个学生的作品 |
| `teacher/studentworks.aspx` | 学生作品汇总 |
| `teacher/stuworkcircle.aspx` | 某学生的「本学期作品列表」查看页（**已核实**） |

### 第 4 章 打字、中文打字与指法

| 页面 | 说明 |
| --- | --- |
| `teacher/typer.aspx` | 英文打字列表 / 入口 |
| `teacher/typeadd.aspx` | 新增打字内容 |
| `teacher/typeedit.aspx` | 编辑打字内容 |
| `teacher/typeshow.aspx` | 打字内容展示 |
| `teacher/typedel.aspx` | 删除打字内容 |
| `teacher/typerset.aspx` | 打字设置（评分 / 排行口径） |
| `teacher/printtyper.aspx` | 打印练习页 |
| `teacher/typechinese.aspx` | 中文打字列表 |
| `teacher/typechineseadd.aspx` | 新增中文打字内容 |
| `teacher/typechineseedit.aspx` | 编辑中文打字内容 |
| `teacher/typechineseshow.aspx` | 中文打字内容展示 |
| `teacher/typechineseset.aspx` | 中文打字设置 |
| `teacher/typechinesedel.aspx` | 删除中文打字内容 |

> 指法（Finger）在教师端**没有独立页面**：相关成绩与清理入口并入文章打字管理 [typer.aspx](../../teacher/typer.aspx)（页内按钮「删除英文指法成绩 / 删除中文指法成绩 / 删除此速度以上的中文指法成绩」），打印排行页 [printtyper.aspx](../../teacher/printtyper.aspx) 也含指法榜（**已核实**）。

### 第 5 章 问卷与信息收集

| 页面 | 说明 |
| --- | --- |
| `teacher/qfmanage.aspx` | 收集页管理（**已有单页帮助 `help/qfmanage.html`，挂入口范例**） |
| `teacher/qfdetail.aspx` | 收集页评分 / 明细（评分后自动跳下一位学生） |
| `teacher/qfdash.aspx` | 收集页大屏展示 |
| `teacher/txtformadd.aspx` | 新建表单 |
| `teacher/txtformedit.aspx` | 编辑表单 |
| `teacher/txtformshow.aspx` | 表单结果查看 |
| `teacher/surveysettings.aspx` | 问卷设置 |

### 第 6 章 题库与考试

> 教师端目录下**没有**本章页面，全部入口在 `exam/question/`、`exam/` 与 `webform/`，见本文档**第四节**。

### 第 7 章 资源、分享与课堂沟通

| 页面 | 说明 |
| --- | --- |
| `teacher/soft.aspx` | 资源管理列表（分类筛选、发布 / 隐藏、学分显示；左侧菜单「资源」） |
| `teacher/softadd.aspx` | 新增资源（学分限制 / 综合评分制 / 共享 / 免学分下载） |
| `teacher/softedit.aspx` | 编辑资源 |
| `teacher/softdel.aspx` | 删除资源（点「确定」即删除，无二次确认） |
| `teacher/softcategory.aspx` | 资源分类设置（增删改与上下排序） |
| `teacher/softview.aspx` | 资源详情（信息条 + 正文 + 点击下载） |
| `teacher/softnomic.aspx` | 自学作品评价与展示（教程 / 微课 / 课程类资源的自学作品评分） |
| `teacher/shareview.aspx` | 学生网盘存档查看（从上课页进入） |
| `teacher/sharegview.aspx` | 小组网盘存档查看（从上课页进入） |
| `teacher/kbmanage.aspx` | 教材知识库管理（按册存放教材 Markdown，学生端 AI 助手按课加载） |
| `teacher/chatmanage.aspx` | 课堂聊天服务器管理（WebSocket 启停 / 日志 / 记录 / 禁言 / 敏感词） |
| `teacher/aichatguard.aspx` | AI 对话管控规则（敏感词、阈值、自动提醒 / 断开） |
| `teacher/aichatlog.aspx` | 学生 AI 对话审查（筛选、「仅看违规」、断开 / 恢复、查看对话） |
| `teacher/aiconfig.aspx` | AI 配置中心（提供商 / 提示词 / AI Skills） |
| `teacher/topicadd.aspx` | 新增讨论话题（学案步骤 `Ltype=3`） |
| `teacher/topicedit.aspx` | 编辑讨论话题 |
| `teacher/topicshow.aspx` | 讨论话题详情与「讨论状态」开关 |
| `teacher/circleshow.aspx` | 个人作品展播（大屏轮播 + 现场评分；`?sg=`） |
| `teacher/circlegroups.aspx` | 小组作品展播（`?sg=`；从展播入口进入的是这一页） |
| `teacher/circlegroup.aspx` | 分组作品列表视图（逐组列出并嵌入作品）；**未发现界面入口** |

### 第 8 章 数据分析与评价

| 页面 | 说明 |
| --- | --- |
| `teacher/learnrate.aspx` | 学习进度热力表（按学案项目看班级学习节奏，从上课页进入） |
| `teacher/studentstats.aspx` | 学生统计中心（签到 / 作业 / 表现分 / 综合分；须先上课） |
| `teacher/termview.aspx` | 期末成绩评定（按学期查看 / 导出 Excel；与第 9 章共用） |
| `teacher/termscores.aspx` | 学期总评中心（折算、自动评价、归档导出；无独立菜单入口） |
| `teacher/scoresettings.aspx` | 评分项设置（加分 / 扣分项清单） |
| `teacher/attitude.aspx` | 课堂态度评价 |
| `teacher/attitudegroup.aspx` | 分组评价 |
| `teacher/honorboardmanage.aspx` | 荣誉榜维护 |
| `teacher/gauge.aspx` | 量规（评价量表）维护——供第 3 章活动 / 作品的「评价标准」引用 |
| `teacher/gaugeitem.aspx` | 量规项（指标）维护 |
| `teacher/mygraph.aspx` | **不属本章**：实为 mxGraph 流程图编辑辅助页（标题「流程图」），已归入第 2 章；未发现界面入口 |

### 第 9 章 班级与学生管理

| 页面 | 说明 |
| --- | --- |
| `teacher/teachermanage.aspx` | **课堂管理中心**（左侧菜单「管理」）：四个入口区块，学生名册入口指向 `student.aspx` |
| `teacher/student.aspx` | **学生名册与权限**：名册浏览（增删 / 密码 / 分组 / 权限 / 导出 / 恢复），从课堂管理中心入口进入 |
| `teacher/studentadd.aspx` | 新增学生（弹窗，学号自动生成、密码 12345；须保持透明背景） |
| `teacher/studentedit.aspx` | 编辑学生信息（弹窗） |
| `teacher/studentdel.aspx` | 删除学生（单个，无二次确认，记入已删除表） |
| `teacher/studentshow.aspx` | 学生基本信息（档案查看，可进编辑） |
| `teacher/delstudents.aspx` | 已删除学生：**恢复 / 永久删除**（不是批量删除，已核实） |
| `teacher/studentnumedit.aspx` | 学号修改（单名学生；当前未发现界面入口） |
| `teacher/studentseatedit.aspx` | 机号修改（永久 / 临时换机；当前未发现界面入口） |
| `teacher/termview.aspx` | 期末成绩评定（学期切换查看，与第 8 章共用） |
| `teacher/reorder.aspx` | 重新分班工具：按年级 / 班级把学生（含今天用个人密码登录者）重新分配到目标班级；**未发现界面入口** |

## 三、学生端（第 3 册 · 学生手册）

> **状态**：本节已随 [03-student.md](03-student.md) 定稿逐页核实，正常使用页已归入八章；下方标注的「未发现界面入口」是当前版本的实际状态。

### 第 1 章 登录与我的信息

| 页面 | 说明 |
| --- | --- |
| `student/myinfo.aspx` | 我的信息（学生首页）：未学 / 已学学案、今天签到的同学、个人信息卡、我的资料 |
| `student/mynum.aspx` | 学号查询（免登录）：按年级 / 班级查学生、复制班级密码 |
| `student/myrule.aspx` | 课堂守则（免登录）：机房课堂 8 条扣分规则 |
| `student/register.aspx` | 学员注册（免登录）：选年级 / 班级 / 性别、填姓名注册，默认密码 `12345` |
| `student/mycourse.aspx` | 我的学案：开启快速模式且当前无开放学案时的登录落点 |

### 第 2 章 进入学案并完成步骤

| 页面 | 说明 |
| --- | --- |
| `student/showcourse.aspx` | 学案首页：学案标题与正文 |
| `student/showtask.aspx` | 任务环节页（旧版）：活动正文 + 右侧操作面板（作品提交区） |
| `student/showmission.aspx` | 任务环节页（新版）：`Ltype=1` 学习活动 / 练习 |
| `student/navrender.aspx` | 学案导航条渲染片段：只输出 `<nav id="scm-lessonav">`，供页面每 30 秒轮询 |
| `student/uploadwork.aspx` / `uploadworkm.aspx` | 个人作品上传接收页（旧 / 新，无界面）；**单文件**，上限 100MB |
| `student/uploadgroup.aspx` / `uploadgroupm.aspx` | 小组作品上传接收页（旧 / 新，无界面）；仅组长可提交 |
| `student/autoupload.aspx` | 「我的网盘」资源作品保存 / 重新提交接收页（无界面） |
| `student/download.aspx` | 专用下载输出页面：预览或直接下载文件 |
| `student/downfile.aspx` | 在线资源详情 / 下载页：按分类与学分条件访问资源 |

### 第 3 章 各种活动页（步骤类型对应的编辑器）

> `Ltype` 5、8、10–37 先经 `student/program.aspx` 分发，再点「开始创作」进下面的工具页；`Ltype` → 工具页全表见 [03-student.md](03-student.md) 第 3.1 节。

| 页面 | 说明 |
| --- | --- |
| `student/program.aspx` | 分发枢纽（`Ltype` 5、8、10–37）：活动正文 + 操作面板 |
| `student/python.aspx` | Python 在线编程（`Ltype=8`） |
| `student/turtleidle.aspx` | Python 绘图编程（`Ltype=8` 绘图分支） |
| `student/coding.aspx` | Scratch3 在线编程（`Ltype=5`） |
| `student/mxgraph.aspx` | 流程图（`Ltype=10`） |
| `student/pythonblock.aspx` / `pythonblockly.aspx` | Python 拼图 / Blockly 积木编程（`Ltype=13` / `14`） |
| `student/console.aspx` | Python 测评面板（`Ltype=9`） |
| `student/pythonIdle.aspx` | Python 交互式测评（由 `console.aspx` 进入） |
| `student/pysolve.aspx` | 班级 Python 测评反馈表（由 `console.aspx` 进入） |
| `student/htmleditor.aspx` | 网页编辑（`Ltype=12`） |
| `student/htmledit.aspx` | 网站设计中的单页编辑器（由 `website.aspx` 进入） |
| `student/website.aspx` | 网站设计（`Ltype=37`） |
| `student/webspace.aspx` | 网页空间：素材上传 / 复制链接（由 `htmleditor.aspx` 进入） |
| `student/pixel.aspx` | 像素画（`Ltype=11`） |
| `student/kitymind.aspx` | 思维导图（`Ltype=15`） |
| `student/draw.aspx` | 在线画布 Excalidraw（`Ltype=25`） |
| `student/markdown.aspx` | Markdown 写作（`Ltype=33`） |
| `student/pptist.aspx` | 在线演示文稿（`Ltype=19`） |
| `student/qrcode.aspx` | 二维码生成器（`Ltype=17`） |
| `student/style.aspx` | 图像风格迁移（`Ltype=21`） |
| `student/word.aspx` | 在线文档 canvas-editor（`Ltype=18`） |
| `student/excel.aspx` | 表格处理（`Ltype=16`） |
| `student/iframe.aspx` | 嵌入网页活动（`Ltype=34`） |
| `student/mqtt.aspx` | 物联网 MQTT（`Ltype=24`） |
| `student/sokoban.aspx` | 推箱子地图编辑器（`Ltype=26`） |
| `student/handnum.aspx` | 手写数字识别（`Ltype=32`；**不是指法页**） |
| `student/webstore.aspx` | 信息科技素材库（`Ltype=36`） |
| `student/webstoresql.aspx` | 信息科技素材库的另一页面（`<title>` 同为「信息科技素材库」，与 `webstore.aspx` 代码一致）；**未发现界面入口** |
| `student/ware.aspx` | 网页课件（`Ltype=38`）：iframe 嵌入课件 + 「保存」 |
| `student/GameProxy.aspx` | 游戏代理页：按学分 / 综合分条件放行（无界面入口链接） |
| `machine/imageclass.aspx` | 机器学习—图像分类（`Ltype=22`，**功能暂时不可用**） |
| `faceai/face.aspx` | 人脸识别入口（`Ltype=23`；子页 `meme.aspx` / `webcam.aspx`，**功能暂时不可用**） |
| `student/programing.aspx`、`codeproject.aspx`、`mpptx.aspx` | **当前未发现界面入口**，**功能暂时不可用** |

### 第 4 章 讨论、问卷与课堂交流

| 页面 | 说明 |
| --- | --- |
| `student/topicdiscuss.aspx` | 主题讨论（`Ltype=3`）：发帖 / 改帖 / 点赞，每人一条 |
| `student/txtform.aspx` | 收集表 / 问卷填写（`Ltype=4`） |
| `student/txtformresult.aspx` | 收集表填写列表：本组 / 本人填表、未填写同学 |
| `student/qf.aspx` | 学生数据收集页：载入老师上传的 H5 收集页并注入学生身份；已批阅时锁定 |
| `student/description.aspx` | 描述活动（`Ltype=6`）：正文 + 学习评价星级 |
| `student/chat.aspx` | 小组在线聊天：消息 / 表情 / 附件 / 在线状态 |
| `student/groupshare.aspx` | 我的网盘 / 小组网盘 / 公共资源弹窗 |
| `student/masterwork.aspx` | 优秀作品库 |
| `student/myevaluate.aspx` | 作品互评：预览同学作品、勾选量规、投票 |
| `student/codeshare.aspx` | Scratch 作品播放页（`?id=` 指定作品）：**当前未发现界面入口** |

### 第 5 章 打字、中文打字与指法

| 页面 | 说明 |
| --- | --- |
| `student/myfinger.aspx` | 英文指法打字（**导航「打字宝典」入口**）：单词 + 含义、手势图 / 虚拟键盘 |
| `student/mytype.aspx` | 中文文章打字：选文章、看拼音提示打汉字、自动保存 |
| `student/mychinese.aspx` | 拼音打字：词语 + 拼音提示、收集苹果 |
| `student/allfinger.aspx` | 英文输入英雄榜（速度） |
| `student/alltyper.aspx` | 中文输入英雄榜（文章 + 速度） |
| `student/allchinese.aspx` | 拼音输入英雄榜（收集苹果数） |
| `student/typerclass.aspx` | 班级成绩：按文章 + 年级 / 班级查看明细 |
| `student/typerank.aspx` | 文字输入擂台榜（中文 / 英文；**未校验登录**） |

### 第 6 章 考试

> 三条链路：**测验**＝课堂测验（`Ltype=39`，作答页 `webform/preview.aspx`）；**练习 / 测试**＝独立子系统 **examext**（当前实际在用的考试 / 练习链路）；**检测 / 考试中心**（页面自标「功能待开发」，手册不展开）。教师侧题库与测验见第四节。

| 页面 | 说明 |
| --- | --- |
| `student/mynewexam.aspx` | 我的测验：课堂测验记录列表（导航「课堂测验」入口） |
| `webform/preview.aspx` | 课堂测验作答页（学生 `?lid=` / 教师预览） |
| `student/myexam.aspx` | 旧版课堂测验作答页（「旧版 Survey 作答」） |
| `examext/index.htm` | 独立子系统入口「信息科技基础练习」（主站**未挂任何链接**，需手输网址） |
| `examext/xexpand/xstudentmenu.htm` | examext 学生菜单：在线测试 / 随机练习 / 数据浏览 / 单元分析 / 返回主菜单 |
| `examext/xexpand/stexam/stexamrunui.htm` | examext 在线测试作答界面（倒计时、上一题 / 下一题、交卷） |
| `examext/xexpand/stexam/stexamsubmit.ashx` | examext 在线测试交卷与判分接口 |
| `examext/xexpand/stfree/stfreetestui.htm` | examext 题库自主复习界面（浏览复习 / 遍历练习 / 随机测试） |
| `examext/xexpand/stfree/stfreesubmit.ashx` | examext 自主复习批改接口 |
| `examext/xexpand/anal/analexamui.htm` | examext 学生「数据浏览」成绩页 |
| `App_Code/Utility/ExamGrader.cs` | examext 服务端判分器（可判分：1/2/3/4/9/10/15） |

> 导航条上的「检测」指向主站自带的检测 / 考试中心（`student/examlist.aspx` 及其答题 / 成绩 / 回顾页），该链路页面自标「功能待开发」，手册不展开。

### 第 7 章 自主复习与练习

> **已核实**：两页在当前版本**只有作品的分类浏览与展示**，没有题库 / 单元 / 答题 / 判分；学生导航中**没有入口**。带题库与判分的「自主复习」是 examext 的「题库自主复习」（见第 6 章 6.6）。

| 页面 | 说明 |
| --- | --- |
| `student/autonomic.aspx` | 资源分类总览（按分类列作品，含学分与优秀标记） |
| `student/autonomiccategory.aspx` | 某分类的作品列表 + 优秀作品榜（**未校验登录**） |

### 第 8 章 我的成长

| 页面 | 说明 |
| --- | --- |
| `student/mywork.aspx` | 我的作品：作品列表 + 优秀作品推荐 |
| `student/downwork.aspx` | 作品下载页：预览、评分 / 加分 / 评语，按条件开放下载 |
| `student/myportfolio.aspx` | 同学作品集（由「我的信息」同学名单弹窗进入，不在导航中） |
| `student/mytotal.aspx` | 学习汇总总表（学案内导航「学习汇总」） |
| `student/summary.aspx` | 课节总结浏览页（顶部导航「学习汇总」；需 `?scid=` 才有内容；带参数的正式入口来自 `summaryedit.aspx` 保存后的跳转） |
| `student/summaryedit.aspx` | 课节总结编辑页（仅教师模拟学生账号可用） |
| `student/myhonors.aspx` | 我的荣誉：个人卡、荣誉统计、荣誉墙、待解锁荣誉 |
| `student/honorboard.aspx` | 荣誉榜（**未校验登录**） |
| `student/attituderank.aspx` | 独立页（未使用母版、需学生登录）：显示「X年级Y班本学期学习表现积分排行」（`GetListSattitude`），弹窗式返回；**未发现入口** |
| `student/myfile.aspx` | 在线资源：资源列表 + 分类筛选 |
| `student/groupshare.aspx` | 我的网盘 / 小组网盘 / 公共资源弹窗（同第 4 章） |

## 四、跨端页面：题库与课堂测验

这些页面不属于某一端目录，按教学场景归入**第 2 册（教师手册）第 6 章**。手册只覆盖三块：**题库管理**（`exam/question/`）、**学案内课堂测验**（`webform/`）、**扩展练习子系统 examext**。主站自带的**检测 / 考试中心**链路（试卷 `exam/paper/` → 检测 `exam/exam*.aspx`，含监控与成绩）页面自标「功能待开发」，手册**不展开**。

**题库管理（`exam/question/`）**

| 页面 | 说明 |
| --- | --- |
| `exam/question/banklist.aspx` | 题库列表 |
| `exam/question/questionlist.aspx` | 题目列表（含勾选导出） |
| `exam/question/questionadd.aspx` | 题目录入 / 编辑（含拖拽题编辑器） |
| `exam/question/questionimport.aspx` | 批量导入题目（8 字段文本 / 图片上传） |
| `exam/question/questionexport.ashx` | 批量导出（文本 / ZIP；接口，见第五节） |
| `exam/examdashboard.aspx` | 检测管理仪表盘（考试链路总入口；当前仅「题库管理」一项可用） |

**学案内课堂测验（`webform/`）**

| 页面 | 说明 |
| --- | --- |
| `webform/exam.aspx` | 学案内「测验」活动编辑器（`?cid=&eid=&lid=`，工具栏含题库导入） |
| `webform/preview.aspx` | 测验作答页（学生端 `?lid=` / 教师预览，教师可进「分析」） |
| `webform/Analysis.aspx` | 测验答卷分析（按年级 / 班级 / 答卷；**已核实**） |
| `webform/analysisdel.aspx` | 测验分析记录删除（**已核实**） |

**扩展练习子系统 examext**

| 页面 | 说明 |
| --- | --- |
| `examext/index.htm` | 独立子系统入口「信息科技基础练习」（主站**未挂任何链接**，需手输网址） |
| `examext/xexpand/xstudentmenu.htm` | examext 学生菜单：在线测试 / 随机练习 / 数据浏览 / 单元分析 / 返回主菜单 |
| `examext/xexpand/stexam/stexamrunui.htm` | examext 在线测试作答界面（倒计时、上一题 / 下一题、交卷） |
| `examext/xexpand/stexam/stexamsubmit.ashx` | examext 在线测试交卷与判分接口 |
| `examext/xexpand/stfree/stfreetestui.htm` | examext 题库自主复习界面（浏览复习 / 遍历练习 / 随机测试） |
| `examext/xexpand/stfree/stfreesubmit.ashx` | examext 自主复习批改接口 |
| `examext/xexpand/anal/analexamui.htm` | examext 学生「数据浏览」成绩页 |
| `App_Code/Utility/ExamGrader.cs` | examext 服务端判分器（可判分：1/2/3/4/9/10/15） |

**问卷（`webform/` 下的旧链路）**

| 页面 | 暂归 |
| --- | --- |
| `webform/survey.aspx` | 第 2 册第 2 章（调查步骤编辑器，`Ltype=2`）；该活动的 AI 评价开关见第 5 章 5.5（**已核实**） |
| `webform/surveypreview.aspx` | 第 2 册第 2 章（调查学生端 / 预览，`Ltype=2`；**已核实**） |
| `webform/surveyanalysis.aspx` | 第 2 册第 8 章（问卷 / 调查统计：按 `?sid=` 列出学生答卷；入口是 [surveypreview.aspx](../../webform/surveypreview.aspx) 的「查看统计」链接；**已核实**） |
| `webform/surveyanalysisdel.aspx` | 第 2 册第 8 章（删除单个学生答卷，确认框「确定删除该学生的答卷吗？」，删后回 `surveyanalysis.aspx`；**已核实**） |

> 题库单页详述见 [teacher-question-bank.md](teacher-question-bank.md)。

## 五、`.ashx` 处理器

`.ashx`（如 `teacher/ChatLogProxy.ashx`、`api/*.ashx`、`stexamsubmit.ashx`）是页面背后的**接口**——负责上传、轮询、导出、判分提交等。手册正文**不逐个成节**，只在对应章节的「实现说明 / 注意事项」里按需提一句（例如：题库导出是 `questionexport.ashx`，参数与返回见 [teacher-question-bank.md](teacher-question-bank.md)）。

## 六、待归类 / 待核对汇总（已清空）

> 本节已无待归类条目：原列的教师端 8 页与学生端 2 页均已逐页核实并归入第二节 / 第三节对应章节，结论备查如下。

### 教师端（0）

`problem.aspx`（控制台 / 测评 `Ltype=9` 题目增删；从 `consoleshow.aspx.cs` 带 `?nid=&ncid=&pid=` 跳入）、`qrcodeadd.aspx`（二维码步骤 `Ltype=17` 新增页，已被 `pixeladd.aspx` 取代且未发现入口）、`mygraph.aspx`（mxGraph 流程图编辑辅助页，未发现入口）→ **第 2 章**；`reorder.aspx`（重新分班工具，未发现入口）→ **第 9 章**；`infomation.aspx`（教师基本信息）、`helper.aspx`（帮助中心）、`systeminfo.aspx`（网站基本情况）、`sitelog.aspx`（站点异常日志）→ **第 1 章**。

> 更早归类移出本节：`check.aspx`（第 9 章「课前检查」）、`mythware.aspx`（第 9 章「极域班级模型」）、`skdjshow.aspx`（第 9 章「登记查看」）、`pythonshow.aspx`（第 2 章 2.6）。

### 学生端（0）

`webstoresql.aspx`（`<title>` 同「信息科技素材库」，与 `webstore.aspx` 代码一致）→ **第 3 章**；`attituderank.aspx`（实际显示「X年级Y班本学期学习表现积分排行」，弹窗式返回）→ **第 8 章**。

> 更早归类移出本节：11 页已随第 3 册定稿归入第三节对应章节（`iframe` / `style` / `qrcode` / `ware` / `showmission` → 第 3 章；`register` / `mycourse` → 第 1 章；`myfile` / `downwork` → 第 8 章；`qf` → 第 4 章）。

## 七、本表的维护方式

- 新增页面时，先在本表对应章节登记，再写正文
- 页面被删除时，在本表删除并顺手更新分册的「本章页面」列
- 「本章页面」列只保留**已确认**页面，未确认的一律留在本附录第六节，不写进正文