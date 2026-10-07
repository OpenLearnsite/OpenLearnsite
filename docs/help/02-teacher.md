# 2 · 教师手册

> 编写进度见 [README](README.md)。每章统一按「解决什么 → 入口 → 要点清单 → 本章页面」组织，正文按 [_TEMPLATE.md](_TEMPLATE.md) 展开。
> 本章页面列只收录**已确认**的页面。
> 全站页面的完整归类见 [APPENDIX-pages.md](APPENDIX-pages.md)。

**教师端导航**（左侧固定，取自 [Teach.master](../../teacher/Teach.master)）：

| 菜单   | 页面                           |
| ---- | ---------------------------- |
| 上课   | `teacher/start.aspx`         |
| 备课   | `teacher/course.aspx`        |
| 量规   | `teacher/gauge.aspx`         |
| 作品   | `teacher/works.aspx`         |
| 管理   | `teacher/teachermanage.aspx` |
| 检测   | `exam/examdashboard.aspx`    |
| 资源   | `teacher/soft.aspx`          |
| AI   | `teacher/aiconfig.aspx`      |
| 知识库  | `teacher/kbmanage.aspx`      |
| 数据收集 | `teacher/qfmanage.aspx`      |
| AI对话 | `teacher/aichatlog.aspx`     |
| 打字   | `teacher/typer.aspx`         |
| 信息   | `teacher/infomation.aspx`    |
| 帮助   | `teacher/helper.aspx`        |
| 状态   | `teacher/systeminfo.aspx`    |
| 退出   | `teacher/logout.aspx`        |

> 登录入口见 [01-admin.md](01-admin.md)「管理员怎么登录」：教师与管理员共用 `teacher/index.aspx`，按账号权限分别进入教师端或管理端。

---

## 第 1 章 上课与课堂管理

**解决什么**：从选班上课、签到监控，到巡课加减分、下课的完整流程。

**入口**：左侧菜单「上课」→ [start.aspx](../../teacher/start.aspx)（教师首页）

### 1.1 选班上课（start.aspx）

1. 打开「上课」页，系统会**按课表自动智能选班**（仅周一至周五），不用课表则手动选择班级上课：
   - 当前时间在某节课内 → 顶部提示「当前时间 HH:mm 正在上课：X年级Y班」，并自动选中；
   - 不在课内 → 提示「下节课 hh:mm 开始：X年级Y班」；
   - 当天没有更多课 → 提示「今天没有更多课程安排」。
2. 周末打开时，顶部出现「周末上课，请选择按哪天的课表：」下拉（星期一～星期五，默认星期五），选好后点「确定」。
3. 也可以手动改：`上课选择 [年级] 年级 [班级] 班 [学案]` 三个下拉框（学案下拉只列出**本学期已发布**的学案）。
4. 点「上课」进入上课状态：
   - 若勾选了本页面中间区域的「登记确认」开关，会弹出确认框（内容为「教师 / 班级 / 课程 / 节次」+「确认要登记本次上课信息吗？」）：点「确定」写入上课登记并在签到记录中出现；点「取消」**仍会进入上课状态，但不登记本次上课信息**。
   - 进入后：年级 / 班级 / 学案 / 机房下拉被锁定，同时启用「模拟学生」「刷新」等按钮。
   - 密码框显示：**班级模式**下显示班级密码（3 位）；**个人模式**下显示「个人模式」字样（学生用个人密码登录）。
   - 学案下拉为空时点「上课」会提示：「本年级还没有创建学案或创建的学案所在学期与后台默认当前学期不一致，请先在备课页面建立或观察填写的学期与当前学期是否一致。」

**退出上课状态**：点击左侧其它导航链接（离开本页）即会退出上课状态，相关下拉重新可用。

### 1.2 上课看板（start.aspx）

进入上课状态后，本页同时是一个课堂看板：

| 区域   | 内容与操作                                                   |
| ---- | ------------------------------------------------------- |
| 顶栏链接 | 「学习进度」「作品展示」「学习汇总」（新窗口打开对应统计页，随当前班级/学案）；开启小组讨论后另有「聊天管理」 |
| 顶栏按钮 | 「模拟学生」（以本班学生身份另开学生端）、「随机抽问」、「清空本课聊天记录」                  |
| 作品图例 | 用色块表示作品数：灰=无作品、浅蓝=1 个、蓝=2 个、绿=3 个、深绿=4 个、紫=多个           |
| 已签到  | 「今天已签到情况：N 位」，在线学生以卡片列出（学号、姓名、座位号、组评、表现分）               |
| 未签到  | 「今天未签到情况：N 位」，列出未签到学生的学号、姓名、总学分                         |
| 排序   | 默认「机房视图」，可切换「主机排序 / 学号排序 / 小组排序」                        |
| 学案栏目 | 「已学学案」「未学学案」两组，见 1.3                                    |
| 底部   | 「全班下线」按钮；「服务器日期校准：X年X月X日」（**作品、签到日期以服务器日期为准**）          |

- **自动刷新**：页面每 **120 秒**自动刷新一次；也可点刷新图标手动刷新。
- **随机抽问**：随机高亮一名在线学生并弹出其姓名；无在线学生时提示「当前没有在线学生可以抽问！」。
- **让单个学生重新登录**：点学生卡片上的锁图标，该生被踢下线、需重新登录。
- **全班下线**：点「全班下线」，确认框「您确定要将当前上课班级学生全体下线吗？」。
- **清空本课聊天记录**：只清空**当前班级、当前学案**的小组聊天；确认框「确定清空本班本次课的小组聊天记录吗？\n只影响当前班级当前学案，清空后不可恢复。」

**班级功能开关**（勾选/取消后立即保存到本班设置，学生端立即生效）：

编程控制、作品互评、分数/等级、固定IP登录、闯关模式、快速模式、班级密码、个人模式、课前检查、打字宝典、游戏开关、小组讨论、AI助手、学习汇总、荣誉榜、学生面板、网盘开关、小组网盘、登记确认。

> 「学生面板」页面的提示原文为「此功能还在开发中，学生上交作用中的操作面板功能暂未开发完成，建议不要勾选」。

### 1.3 学案栏目的隐藏与显示

1. 上课页中部的图标列表对应**当前学案已发布（Lshow=1）的栏目**：活动、调查、讨论、表单、编程、描述、Python、流程图、像素画、网页、拼图、积木、导图、表格、二维码、在线文档、演示文稿、海报、风格迁移、图像分类、人脸识别、物联网、手绘画布、推箱子、AI 对话、文字识别、声音分析、井字棋、手写数字识别、Markdown、iframe、文生图、素材库、网站设计等（各自有对应图标）。
2. 点某个栏目的图标，即切换该栏目的**隐藏 / 显示**状态：
   - 隐藏时图标变为锁形、标题变灰；学生端**看得到名称但点不进去**。
   - 该开关**只影响学生能否进入，不改变学案的发布状态**；教师端仍能看到并再次点开。
3. 未学学案列表中的卡片图标用于切换该学案的**发布 / 收回**（发布后学生才可见）。

> 栏目隐藏记在 `ListMenu.Lhide` 字段。若数据库尚未执行迁移 1.9.3.9，点击后系统会自动补齐该列再生效。

### 1.4 缺席备注（notsign.aspx）

从未签到列表点学生进入（弹窗形式，标题为「对…同学缺席备注」）。

1. 选择缺席原因（单选）：**未签到（-30）／请假未到学校（0）／被其他老师留到教室（办公室）（0）／旷课（-100）／其他**。
2. 可填写详细说明；点「添加」（当天首次）或「修改」（当天已有记录）。
3. 保存成功提示「添加缺席备注成功」/「修改缺席备注成功」；同一天重复操作会更新原记录。

### 1.5 签到记录与明细（signin.aspx / signshow.aspx）

**签到记录** [signin.aspx](../../teacher/signin.aspx)（标题「学生签到记录」）：

1. 选择年级 / 班级，列表按日期汇总：序号、年级、班级、年份、月份、日期。
2. 点某行的「查看详细」进入明细页；点「导出签到表」「导出缺席表」分别导出对应表格。

**签到明细** [signshow.aspx](../../teacher/signshow.aspx)（从「查看详细」进入）：

- 已签到明细列：学号、年级、班级、姓名、作品、表现、备注、组评、分值、机号、学期、年月日、星期、节次、上课内容、上课教师、日期。
- 未签到明细列：学号、年级、班级、姓名、表现、班主任、父母、家庭地址、联系电话、缺席原因。
- 支持按学号 / 机号排序。

### 1.6 批量加减分与未签到扣分（signinmanage.aspx）

[signinmanage.aspx](../../teacher/signinmanage.aspx)（签到评价管理）：

1. 先选年级 / 班级 / 机房，作为操作对象。
2. **批量评价**：勾选（可「全选已签到学生」）要处理的学生，选择加分或减分项，点确定批量应用。
3. **未签到统一扣分**：在未签到区输入扣分数，点「执行扣分」对本次未签到学生统一扣分。

### 1.7 分组（grouping.aspx）

[grouping.aspx](../../teacher/grouping.aspx)（标题「分组管理」，从「管理」页带班级参数进入）：

- **新建小组**：勾选若干未分组学生 → 点「+ 新建小组」；**第一个被选中的学生即组长**。
- **调整**：点成员姓名可将其退组。
- **自动分组**：点「自动分组」，按设置的小组人数上限自动分组，**积分最高者自动成为组长**。

### 1.8 座位与机房视图

| 页面                                               | 用途                                                                                            |
| ------------------------------------------------ | --------------------------------------------------------------------------------------------- |
| [seatmanage.aspx](../../teacher/seatmanage.aspx) | 座位编排：按学号分配、从记录导入、清空座位（均带确认提示）                                                                 |
| [myseat.aspx](../../teacher/myseat.aspx)         | 机房座位预览：选择机房后列出机号、IP、坐标，标注「空地」或「电脑」；从 [mythware.aspx](../../teacher/mythware.aspx) 的「机房视图预览」打开 |
| [ipstudent.aspx](../../teacher/ipstudent.aspx)   | 按 IP 查该机近三个月登录过的学生；从 [computers.aspx](../../teacher/computers.aspx) 的 IP 列（`?qip=`）进入         |

> `myseat.aspx` 由 [mythware.aspx](../../teacher/mythware.aspx) 的「机房视图预览」打开；`seatmanage.aspx` 在当前版本**未发现其它页面的入口链接**，可直接通过地址访问（属当前版本的实际状态）。

### 1.9 课后检查（PostClassCheck.aspx）

[PostClassCheck.aspx](../../teacher/PostClassCheck.aspx)（标题「课后检查中心」，副标题「座位巡检、加减分登记与当日记录」）：

1. 页面按 1～40 号座位显示**当日已签到学生**的学号、姓名与表现分。
2. 可「全选已签到学生」「取消选择」。
3. 选择评分类型或手工输入分值，填写理由，提交后提示「操作完成！成功 X 人，失败 Y 人。」并留在本页。
4. 校验提示：未选评分类型或分值为 0 时分别提示「请选择评分类型或输入分值！」「分值不能为 0！」；未选学生提示「请选择学生！」；未填理由提示「请填写理由！」。
5. 提供「返回管理页」「返回课堂启动」两个入口。

> 该页当前版本**未发现其它页面的入口链接**，可直接通过地址访问（属当前版本的实际状态）。

### 1.10 退出登录（logout.aspx）

点右上角「退出」（确认框「确定要退出登录吗？」）→ 清除教师/学生 Cookie 与在线、当前班级、Session 信息，重定向回教师登录页 [teacher/index.aspx](../../teacher/index.aspx)。

### 三、注意事项

- **必须点「上课」进入上课状态**，否则学生端无法按本次课登录签到；「模拟学生」也需先进入上课状态才可用。
- **登记确认**：勾选后点「上课」会先弹确认框；点「取消」只进入上课状态、**不写入上课登记**，签到记录里将没有本次登记。
- **服务器日期**决定签到与作品的日期归属，跨零点或服务器时间不准时请先校准。
- 上课页**每 120 秒自动刷新**，期间手工切换的下拉/勾选会随刷新重新按当前班级状态呈现。
- 「清空本课聊天记录」**不可恢复**，且只影响当前班级当前学案。
- 班级功能开关（如「固定IP登录」「闯关模式」「快速模式」）直接改变学生端行为，请在下课后确认是否需要复位。

### 四、常见问题

| 现象                    | 可能原因                           | 处理                                  |
| --------------------- | ------------------------------ | ----------------------------------- |
| 点「上课」提示「本年级还没有创建学案……」 | 本年级无学案，或学案学期与后台当前学期不一致         | 到「备课」建立学案，或核对学案学期与「系统设置 → 当前学期」是否一致 |
| 上课页看不到某个栏目            | 该栏目未发布，或已被切换为隐藏                | 在「备课」中发布；或在未学学案/栏目上点图标恢复显示          |
| 学生端能看到栏目名称却点不进去       | 该栏目被设为隐藏                       | 在上课页点该栏目图标恢复显示                      |
| 智能选班没有自动选中            | 当前不在课内、当天无课，或当天为周末             | 手动选择年级班级；周末按提示选择按哪天的课表              |
| 未签到学生扣分不对             | 缺席原因不同，分值不同（未签到 -30、旷课 -100 等） | 在缺席备注中选择正确的原因                       |
| 下课后学生仍显示在线            | 未点「全班下线」                       | 点「全班下线」，或让学生重新登录                    |

### 五、本章页面

| 页面                            | 作用                                     |
| ----------------------------- | -------------------------------------- |
| `teacher/start.aspx`          | 教师首页 / 上课看板：智能选班、上课、签到监控、班级功能开关、学案栏目隐藏 |
| `teacher/notsign.aspx`        | 缺席备注弹窗（缺席原因与扣分）                        |
| `teacher/signin.aspx`         | 签到记录汇总、导出签到表 / 缺席表                     |
| `teacher/signshow.aspx`       | 某日签到与未签到明细                             |
| `teacher/signinmanage.aspx`   | 批量加减分、未签到统一扣分                          |
| `teacher/grouping.aspx`       | 分组管理（手工 / 自动分组）                        |
| `teacher/seatmanage.aspx`     | 座位编排（按学号分配、从记录导入、清空）                   |
| `teacher/myseat.aspx`         | 机房座位预览                                 |
| `teacher/ipstudent.aspx`      | 按 IP 查该机登录过的学生                         |
| `teacher/PostClassCheck.aspx` | 课后检查中心（座位巡检、加减分登记）                     |
| `teacher/logout.aspx`         | 退出登录                                   |

## 第 2 章 学案建设

**解决什么**：把一节课的学案建起来并编排内容——建立学案主体、往里添加各种「步骤」，学生端每一步打开哪个页面由步骤类型（Ltype）决定。

**入口**：左侧菜单「备课」→ [course.aspx](../../teacher/course.aspx)（学案管理）；新建 [coursecreate.aspx](../../teacher/coursecreate.aspx)。

### 2.1 学案列表（course.aspx）

[course.aspx](../../teacher/course.aspx)（标题「学案管理」，副标题「集中查看、筛选与维护当前年级学案。」）：

- 顶部三个按钮：「添加学案」「导入学案」「学案仓库」。
- 筛选：`选择年级`（切换即刷新）、`选择学期`（第一学期 / 第二学期，只影响本页显示，不改后台默认学期）；旁显示「后台默认当前为：第N学期」。
- 「学案列表」列：课节、学案（点标题进 [courseshow.aspx](../../teacher/courseshow.aspx)`?cid=`）、类型、打包、发布、作品、探讨、推荐、内容、日期、管理；每页 20 条。
- 行内操作：
  - **打包**：进 [package.aspx](../../teacher/package.aspx)`?cid=`（学案包导出）。
  - **发布**：图标在「已发布 / 未发布」间切换。
  - **作品**：进 [courseanalyse.aspx](../../teacher/courseanalyse.aspx)`?cid=`（作品分析）。
  - **探讨**：进该学案的反思讨论弹窗。
  - **推荐**：为 `True` 时该学案显示在学生作品收藏的学案列表中，`False` 不显示。
  - **内容**：铅笔进 [courseedit.aspx](../../teacher/courseedit.aspx)`?cid=`；剪贴板进 [qfmanage.aspx](../../teacher/qfmanage.aspx)`?cid=`（数据收集表）。
  - **管理**：归档图标，确认框「您确定要将此学案转移到学案仓库中保留吗？」→ 转入 [courseold.aspx](../../teacher/courseold.aspx)。

### 2.2 新建学案（coursecreate.aspx）

[coursecreate.aspx](../../teacher/coursecreate.aspx)（「学案创建」，从「添加学案」进入，地址带 `?cgrade=`）：

| 字段   | 说明                     |
| ---- | ---------------------- |
| 学案名称 | 必填；留空点创建提示「请输入新建学案名称！」 |
| 学案分类 | 取自站点配置 `CourseType`    |
| 教学年级 | 决定本页可选课节数              |
| 按排课节 | 默认取本学期该年级已有学案的下一节      |
| 当前学期 | 第一学期 / 第二学期，默认取后台当前学期  |
| 是否发布 | 默认勾选                   |

- 按钮：「创建学案」「返回学案」。创建成功后自动建立学案保存目录并跳转到学案编辑页。
- 校验：本学期课节超过 `CoursePeriod` 上限时禁用「创建学案」并提示「超过本学期设定的课时数! 请到website.xml中修改CoursePeriod值!」；创建失败提示「创建新学案失败！」。

### 2.3 编辑学案主体（courseedit.aspx）

[courseedit.aspx](../../teacher/courseedit.aspx)（「学案编辑」）负责学案的**正文与基本信息**（步骤编排见 2.4）：

| 字段               | 说明                                                                       |
| ---------------- | ------------------------------------------------------------------------ |
| 学案名称             | 标题                                                                       |
| 学案分类             | 下拉                                                                       |
| 授课年级 / 学期设置 / 课节 | 下拉                                                                       |
| 知识库              | 留空则按「年级+标题」自动匹配，也可手动指定                                                   |
| 发布设置             | 「是否发布」                                                                   |
| 数据收集表            | 列出本学案已有收集表（qid、已收条数、开放中 / 已停止），带「管理 / 大屏 / 学生页」链接；点「新建收集表」新建并跳转 qfmanage |

- **内容编辑**：编辑器可在 `KindEditor（原生） / WangEditor（富文本） / Vditor（Markdown）` 三种模式切换。页面已提示：「若某些按钮点击后页面卡住，可以按F12开发者工具，出现后或关闭后可以正常使用」。
- 顶部铅笔图标编辑课程横幅（弹窗「编辑课程横幅」，支持拖拽上传，按钮「取消」「保存横幅」）。
- 右侧「活动计划助手」：填 `主题 / 知识点` 等生成课堂活动计划草案（页面标注「此功能目前只作为测试使用，需要配置左侧导航中的AI页面的api，还无法实际教学使用」）。
- 底部按钮：「保存学案」「返回列表」。学案内容为空时提示「学案内容不能为空！」；保存成功后跳回 [courseshow.aspx](../../teacher/courseshow.aspx)`?cid=`。

### 2.4 学案详情与步骤编排（courseshow.aspx）

[courseshow.aspx](../../teacher/courseshow.aspx)（「学案详情」，从列表点学案标题进入）是编排课堂内容的中心：

- 顶部「编辑学案」→ courseedit；「数据收集表」→ qfmanage。
- **添加课堂内容**（每张卡片新增一个步骤，落到不同 Ltype，见 2.5）：

| 卡片       | 进入页面                                                       | 生成的 Ltype         |
| -------- | ---------------------------------------------------------- | ----------------- |
| 添加活动     | [missionadd.aspx](../../teacher/missionadd.aspx)`?mcid=`   | 1（勾「是否提交」）或 6（未勾） |
| 添加讨论     | [topicadd.aspx](../../teacher/topicadd.aspx)`?mcid=`       | 3                 |
| 添加测验     | [webform/exam.aspx](../../webform/exam.aspx)`?cid=`        | 39                |
| 添加调查     | [webform/survey.aspx](../../webform/survey.aspx)`?cid=`    | 2                 |
| 添加填表     | [txtformadd.aspx](../../teacher/txtformadd.aspx)`?mcid=`   | 4                 |
| 积木编程     | [programadd.aspx](../../teacher/programadd.aspx)`?mcid=`   | 5                 |
| Python编程 | [pythonadd.aspx](../../teacher/pythonadd.aspx)`?mcid=`     | 8 / 13 / 14（按勾选）  |
| Python测评 | [consoleadd.aspx](../../teacher/consoleadd.aspx)`?cid=`    | 9                 |
| 流程图      | [graphadd.aspx](../../teacher/graphadd.aspx)`?mcid=`       | 10                |
| 主题应用     | [pixeladd.aspx](../../teacher/pixeladd.aspx)`?mcid=`       | 11、17–37（按「应用类型」） |
| Html网页   | [htmladd.aspx](../../teacher/htmladd.aspx)`?mcid=`         | 12                |
| 思维导图     | [kitymindadd.aspx](../../teacher/kitymindadd.aspx)`?mcid=` | 15                |
| 在线表格     | [exceladd.aspx](../../teacher/exceladd.aspx)`?mcid=`       | 16                |
| 网页课件     | [wareadd.aspx](../../teacher/wareadd.aspx)`?mcid=`         | 38                |

- **导航栏目**表：列 顺序（「可拖动左侧手柄调整顺序」，改完点「保存排序」）、类型、导航栏目、操作、发布、删除。
  - 「活动编辑」按该步骤的 Ltype 跳到对应编辑页（见 2.5 表）。
  - 发布按钮提示原文「True已发布（学生导航可见），False未发布（学生导航不可见）；学生能否进入由上课页的隐藏/显示开关控制」。
  - 删除按钮提示「请认真确定是否删除，不可恢复！」，确认框「您确定要删除吗?」。
- **学案预览**：显示学案正文（Markdown 渲染）。
- 带 `?cold=T` 打开（从学案仓库进入）为**只读**：提示「当前为旧版学案视图，部分新增与编辑入口已按原逻辑禁用」，「编辑学案」「添加活动」等入口禁用。

### 2.5 步骤类型（Ltype）全表

学生端每一步打开哪个页面，由该步骤记录的 `Ltype` 决定。下表由教师端 [courseshow.aspx.cs](../../teacher/courseshow.aspx.cs)（导航与编辑跳转）、各新增页（写入 Ltype）、学生端 [Scm.master.cs](../../student/Scm.master.cs) 与 [student/program.aspx.cs](../../student/program.aspx.cs)（学生入口分发）交叉核实：

| Ltype | 步骤类型名称           | 教师端编辑页                                                               | 学生端页面                                                                                                          |
| ----- | ---------------- | -------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------- |
| 1     | 练习（学习活动，勾「是否提交」） | [missionedit.aspx](../../teacher/missionedit.aspx)                   | [showmission.aspx](../../student/showmission.aspx)`?lid=`                                                      |
| 2     | 调查               | [webform/survey.aspx](../../webform/survey.aspx)`?cid=&sid=&lid=`    | [surveypreview.aspx](../../webform/surveypreview.aspx)`?lid=`                                                  |
| 3     | 讨论               | [topicedit.aspx](../../teacher/topicedit.aspx)`?tcid=&tid=&lid=`     | [topicdiscuss.aspx](../../student/topicdiscuss.aspx)`?lid=`                                                    |
| 4     | 填表（表单）           | [txtformedit.aspx](../../teacher/txtformedit.aspx)`?mcid=&mid=&lid=` | [txtform.aspx](../../student/txtform.aspx)`?lid=`                                                              |
| 5     | 积木编程（Scratch）    | [programedit.aspx](../../teacher/programedit.aspx)                   | [coding.aspx](../../student/coding.aspx)`?lid=`                                                                |
| 6     | 描述（阅读，未勾「是否提交」）  | [missionedit.aspx](../../teacher/missionedit.aspx)                   | [description.aspx](../../student/description.aspx)`?lid=`                                                      |
| 7     | ——（未使用）          | **未使用**                                                               | **功能暂时不可用**（当前未使用，无对应学生端页面）                                                                                                         |
| 8     | Python编程（代码）     | [pythonedit.aspx](../../teacher/pythonedit.aspx)                     | [python.aspx](../../student/python.aspx)`?lid=`；勾「绘图」时 [turtleidle.aspx](../../student/turtleidle.aspx)`?lid=` |
| 9     | 测评（交互编程测评）       | [consoleadd.aspx](../../teacher/consoleadd.aspx)`?nid=&cid=`         | [console.aspx](../../student/console.aspx)`?lid=`                                                              |
| 10    | 流程图              | [graphedit.aspx](../../teacher/graphedit.aspx)                       | [mxgraph.aspx](../../student/mxgraph.aspx)`?lid=`                                                              |
| 11    | 像素画              | [pixeledit.aspx](../../teacher/pixeledit.aspx)                       | [pixel.aspx](../../student/pixel.aspx)`?lid=`                                                                  |
| 12    | 网页               | [htmledit.aspx](../../teacher/htmledit.aspx)                         | [htmleditor.aspx](../../student/htmleditor.aspx)`?lid=`                                                        |
| 13    | Python拼图         | [pythonedit.aspx](../../teacher/pythonedit.aspx)                     | [pythonblock.aspx](../../student/pythonblock.aspx)`?lid=`                                                      |
| 14    | Python积木         | [pythonedit.aspx](../../teacher/pythonedit.aspx)                     | [pythonblockly.aspx](../../student/pythonblockly.aspx)`?lid=`                                                  |
| 15    | 思维导图             | [kitymindedit.aspx](../../teacher/kitymindedit.aspx)                 | [kitymind.aspx](../../student/kitymind.aspx)`?lid=`                                                            |
| 16    | 表格处理             | [exceledit.aspx](../../teacher/exceledit.aspx)                       | [excel.aspx](../../student/excel.aspx)`?lid=`                                                                  |
| 17    | 二维码              | [pixeledit.aspx](../../teacher/pixeledit.aspx)                       | [qrcode.aspx](../../student/qrcode.aspx)`?lid=`                                                                |
| 18    | 在线文档             | [pixeledit.aspx](../../teacher/pixeledit.aspx)                       | [word.aspx](../../student/word.aspx)`?lid=`                                                                    |
| 19    | 演示文稿             | [pixeledit.aspx](../../teacher/pixeledit.aspx)                       | [pptist.aspx](../../student/pptist.aspx)`?lid=`                                                                |
| 20    | 海报设计             | [pixeledit.aspx](../../teacher/pixeledit.aspx)                       | **功能暂时不可用**（`fabriceditor/poster.aspx` 页面缺失，当前仓库未找到）                                                               |
| 21    | 风格迁移             | [pixeledit.aspx](../../teacher/pixeledit.aspx)                       | [style.aspx](../../student/style.aspx)`?lid=`                                                                  |
| 22    | 图像分类             | [pixeledit.aspx](../../teacher/pixeledit.aspx)                       | [machine/imageclass.aspx](../../machine/imageclass.aspx)`?lid=`                                                |
| 23    | 人脸识别             | [pixeledit.aspx](../../teacher/pixeledit.aspx)                       | [faceai/face.aspx](../../faceai/face.aspx)`?lid=`                                                              |
| 24    | 物联网MQTT          | [pixeledit.aspx](../../teacher/pixeledit.aspx)                       | [mqtt.aspx](../../student/mqtt.aspx)`?lid=`                                                                    |
| 25    | 手绘画布             | [pixeledit.aspx](../../teacher/pixeledit.aspx)                       | [draw.aspx](../../student/draw.aspx)`?lid=`                                                                    |
| 26    | 推箱子地图            | [pixeledit.aspx](../../teacher/pixeledit.aspx)                       | [sokoban.aspx](../../student/sokoban.aspx)`?lid=`                                                              |
| 27    | 人工智能对话           | [pixeledit.aspx](../../teacher/pixeledit.aspx)                       | **功能暂时不可用**（`deepseek/deepseek.aspx` 页面缺失，当前仓库未找到）                                                                 |
| 28    | 语音合成             | [pixeledit.aspx](../../teacher/pixeledit.aspx)                       | **功能暂时不可用**（`deepseek/speek.aspx` 页面缺失，当前仓库未找到）                                                                    |
| 29    | 文字识别             | [pixeledit.aspx](../../teacher/pixeledit.aspx)                       | **功能暂时不可用**（`deepseek/ocr.aspx` 页面缺失，当前仓库未找到）                                                                      |
| 30    | 声音分析             | [pixeledit.aspx](../../teacher/pixeledit.aspx)                       | **功能暂时不可用**（`deepseek/soundlab.aspx` 页面缺失，当前仓库未找到）                                                                 |
| 31    | 井字棋              | [pixeledit.aspx](../../teacher/pixeledit.aspx)                       | **功能暂时不可用**（`deepseek/tic-tac-toe.aspx` 页面缺失，当前仓库未找到）                                                              |
| 32    | 手写数字识别           | [pixeledit.aspx](../../teacher/pixeledit.aspx)                       | [handnum.aspx](../../student/handnum.aspx)`?lid=`                                                              |
| 33    | Markdown写作       | [pixeledit.aspx](../../teacher/pixeledit.aspx)                       | [markdown.aspx](../../student/markdown.aspx)`?lid=`                                                            |
| 34    | 嵌入本地网页           | [pixeledit.aspx](../../teacher/pixeledit.aspx)                       | [iframe.aspx](../../student/iframe.aspx)`?lid=`                                                                |
| 35    | 文生图              | [pixeledit.aspx](../../teacher/pixeledit.aspx)                       | **功能暂时不可用**（`deepseek/aidraw.aspx` 页面缺失，当前仓库未找到）                                                                   |
| 36    | 素材库              | [pixeledit.aspx](../../teacher/pixeledit.aspx)                       | [webstore.aspx](../../student/webstore.aspx)`?lid=`                                                            |
| 37    | 网站设计             | [pixeledit.aspx](../../teacher/pixeledit.aspx)                       | [website.aspx](../../student/website.aspx)`?lid=`                                                              |
| 38    | 网页课件             | [wareedit.aspx](../../teacher/wareedit.aspx)                         | [ware.aspx](../../student/ware.aspx)`?lid=`                                                                    |
| 39    | 课堂测验             | [webform/exam.aspx](../../webform/exam.aspx)`?cid=&eid=&lid=`        | [webform/preview.aspx](../../webform/preview.aspx)`?lid=`                                                      |

说明：

- 类型 5、8、10–37 在学生导航里统一指向 [program.aspx](../../student/program.aspx)`?lid=`，该页「开始创作」再按 Ltype 打开真正的工具页；上表「学生端页面」列写的是**最终工具页**。
- 类型 11、17–37 共用同一个教师编辑页 [pixeledit.aspx](../../teacher/pixeledit.aspx)，具体子类型由该页「应用类型」下拉决定（选项即上表 11、17–37 的名称）。

> 完整映射说明：类型 **7** 在教师端与学生端所有 `switch` 中都没有分支（**当前未使用**）；类型 **20、27–31、35** 的学生端目标页位于 `fabriceditor/`、`deepseek/` 目录，这些目录在当前仓库中**未找到**，对应学生端功能**暂时不可用**，需补回对应页面后再确认。

### 2.6 各步骤类型的配套资源页（add / edit / show）

除「活动 / 讨论 / 填表 / 调查 / 测验」外，多数步骤类型都有一组「新增主题 / 编辑主题 / 主题预览」页，结构一致：

| 类型                    | 新增                                                                                         | 编辑                                                   | 预览 / 展示                                              |
| --------------------- | ------------------------------------------------------------------------------------------ | ---------------------------------------------------- | ---------------------------------------------------- |
| Python（8 / 13 / 14）   | [pythonadd.aspx](../../teacher/pythonadd.aspx)（「Python编程主题添加」，可勾 `发布`/`分步`/`绘图`/`拼图`/`积木`） | [pythonedit.aspx](../../teacher/pythonedit.aspx)     | [pythonshow.aspx](../../teacher/pythonshow.aspx)     |
| 积木编程（5）               | [programadd.aspx](../../teacher/programadd.aspx)（「编程主题添加」，含「作品继承」）                         | [programedit.aspx](../../teacher/programedit.aspx)   | [programshow.aspx](../../teacher/programshow.aspx)   |
| 流程图（10）               | [graphadd.aspx](../../teacher/graphadd.aspx)（「流程图主题添加」）                                    | [graphedit.aspx](../../teacher/graphedit.aspx)       | [graphshow.aspx](../../teacher/graphshow.aspx)       |
| 像素画 / 自定义主题（11、17–37） | [pixeladd.aspx](../../teacher/pixeladd.aspx)（「自定义主题添加」，含 `应用类型` 下拉）                        | [pixeledit.aspx](../../teacher/pixeledit.aspx)       | [pixelshow.aspx](../../teacher/pixelshow.aspx)       |
| Html网页（12）            | [htmladd.aspx](../../teacher/htmladd.aspx)（「网页主题添加」）                                       | [htmledit.aspx](../../teacher/htmledit.aspx)         | [htmlshow.aspx](../../teacher/htmlshow.aspx)         |
| 思维导图（15）              | [kitymindadd.aspx](../../teacher/kitymindadd.aspx)（「思维导图主题添加」）                             | [kitymindedit.aspx](../../teacher/kitymindedit.aspx) | [kitymindshow.aspx](../../teacher/kitymindshow.aspx) |
| 表格处理（16）              | [exceladd.aspx](../../teacher/exceladd.aspx)（「表格处理主题添加」）                                   | [exceledit.aspx](../../teacher/exceledit.aspx)       | [excelshow.aspx](../../teacher/excelshow.aspx)       |
| 网页课件（38）              | [wareadd.aspx](../../teacher/wareadd.aspx)（「新增网页课件」）                                       | [wareedit.aspx](../../teacher/wareedit.aspx)         | [wareshow.aspx](../../teacher/wareshow.aspx)         |

- 这批「新增主题」页按钮统一为「添加主题」（网页课件为「添加课件」，测评页为「添加测评」）+「返回学案」，大多带「是否发布」（默认勾选）。
- **网页课件** [wareadd.aspx](../../teacher/wareadd.aspx)：填「课件主题」、勾「是否发布」、填「课件首页」，并可上传文件；页面附「学习平台成绩采集集成指南」（把 `window.parent.postMessage(...)` 放进交互网页的提交 / 分数事件，即可把成绩汇总到教师端）。
- **测评**（9）用 [consoleadd.aspx](../../teacher/consoleadd.aspx)（「测评添加修改页面」，按钮「添加测评」）；其判题参数编辑页为 [judgeedit.aspx](../../teacher/judgeedit.aspx)（标题取所在活动名称）。

### 2.7 学案仓库、删除与导入（courseold / coursedel / courseimport）

- **学案仓库** [courseold.aspx](../../teacher/courseold.aspx)（「学案仓库」）：列出被归档的学案（列 年级、学期、课节、仓库学案、类型、操作、日期）。「启用」把学案重新放回学案列表；「删除」进 [coursedel.aspx](../../teacher/coursedel.aspx)`?cid=&grade=`。
- **删除学案** [coursedel.aspx](../../teacher/coursedel.aspx)（「删除学案」，副标题「请再次确认是否删除当前学案，删除后将无法通过当前页面恢复。」）：显示待删除的学案标识，「确定」执行删除、「取消」返回。
- **导入学案** [courseimport.aspx](../../teacher/courseimport.aspx)（「平台专用学案包导入」）：上传学案包后点「立刻导入」，「返回列表」回到学案列表；下方「当前导入的学案列表」列 年级、课节、学案、类型。

### 2.8 学案相关统计与打包

| 页面                                                     | 作用                                        |
| ------------------------------------------------------ | ----------------------------------------- |
| [courseanalyse.aspx](../../teacher/courseanalyse.aspx) | 作品分析（从列表「作品」图标进入）：用「上一项 / 下一项」翻看，「返回学案」返回 |
| [coursetotal.aspx](../../teacher/coursetotal.aspx)     | 某班某学案的「学习汇总」，按钮「导出 Excel」「刷新数据」「关闭」       |
| [package.aspx](../../teacher/package.aspx)             | 「学案包导出」：确认学案信息后「开始打包」，完成后「下载压缩包」；「返回学案」   |
| [workpackage.aspx](../../teacher/workpackage.aspx)     | 「班级作品打包」（见第 3 章 3.5）                      |

### 三、注意事项

- **先建学案、再编排步骤**：学案主体（标题 / 年级 / 学期 / 发布）在 [courseedit.aspx](../../teacher/courseedit.aspx)，每一步的内容在 [courseshow.aspx](../../teacher/courseshow.aspx) 的「添加课堂内容」里新增。
- **发布分两个层级**：学案本身的「是否发布」决定学生能否选到该学案；每个步骤的「已发布 / 未发布」决定该栏目在学生导航中是否可见；而学生**能否点进去**还受上课页的栏目隐藏开关控制。
- **删除不可恢复**：删除步骤会连同该步骤的学生作品一起删除；删除学案前会要求二次确认。
- **学期要对齐**：学案学期需与后台当前学期一致，否则上课页选班 / 选学案时会提示找不到学案。
- **自定义主题别选错「应用类型」**：类型 11、17–37 都由 [pixeladd.aspx](../../teacher/pixeladd.aspx) 的「应用类型」决定，选错会生成错误的步骤类型，需删除重建。

### 四、常见问题

| 现象                    | 可能原因                      | 处理                                        |
| --------------------- | ------------------------- | ----------------------------------------- |
| 点「上课」提示「本年级还没有创建学案……」 | 本年级无学案，或学案学期与后台当前学期不一致    | 在「备课」建学案，或到 courseedit 把学期改成与「后台默认当前学期」一致 |
| 新建学案时「创建学案」按钮不可点      | 本学期课节已达 `CoursePeriod` 上限 | 到 website.xml 调大 CoursePeriod 值           |
| 学生导航里看不到某个步骤          | 该步骤未发布，或学案本身未发布           | 在 courseshow 把该步骤设为「已发布」，并确认学案已发布         |
| 学生看得到步骤名称却进不去         | 该栏目在上课页被设为隐藏              | 在上课页点该栏目图标恢复显示                            |
| 某步骤学生打不开（页面不存在）       | 该 Ltype 的学生端页面缺失          | 见 2.5 表及「完整映射说明」，20、27–31、35 等类型功能暂时不可用             |
| 列表里找不到某学案             | 学案被归档进「学案仓库」              | 到 courseold 点「启用」放回列表                     |

### 五、本章页面

| 页面                                                                                                                                                                                                                | 作用                                              |
| ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ----------------------------------------------- |
| `teacher/course.aspx`                                                                                                                                                                                             | 学案管理列表（发布、推荐、分析、编辑、归档、打包、导入）                    |
| `teacher/coursecreate.aspx`                                                                                                                                                                                       | 新建学案                                            |
| `teacher/courseedit.aspx`                                                                                                                                                                                         | 学案主体编辑（标题 / 年级 / 学期 / 课节 / 知识库 / 发布 / 正文 / 收集表） |
| `teacher/courseshow.aspx`                                                                                                                                                                                         | 学案详情：添加课堂内容、步骤发布与排序、编辑跳转、预览                     |
| `teacher/courseold.aspx`                                                                                                                                                                                          | 学案仓库（归档学案启用 / 删除）                               |
| `teacher/coursedel.aspx`                                                                                                                                                                                          | 删除学案                                            |
| `teacher/courseimport.aspx`                                                                                                                                                                                       | 学案包导入                                           |
| `teacher/courseanalyse.aspx`、`coursetotal.aspx`                                                                                                                                                                   | 作品分析、班级学习汇总                                     |
| `teacher/package.aspx`、`workpackage.aspx`                                                                                                                                                                         | 学案包导出、班级作品打包                                    |
| `teacher/missionadd.aspx`、`topicadd.aspx`、`txtformadd.aspx`、`programadd.aspx`、`pythonadd.aspx`、`consoleadd.aspx`、`graphadd.aspx`、`pixeladd.aspx`、`htmladd.aspx`、`kitymindadd.aspx`、`exceladd.aspx`、`wareadd.aspx` | 各类步骤「新增主题」页                                     |
| `teacher/missionedit.aspx`、`topicedit.aspx`、`txtformedit.aspx`、`programedit.aspx`、`pythonedit.aspx`、`graphedit.aspx`、`pixeledit.aspx`、`htmledit.aspx`、`kitymindedit.aspx`、`exceledit.aspx`、`wareedit.aspx`        | 各类步骤「编辑主题」页                                     |
| `teacher/pythonshow.aspx`、`programshow.aspx`、`graphshow.aspx`、`pixelshow.aspx`、`htmlshow.aspx`、`kitymindshow.aspx`、`excelshow.aspx`、`wareshow.aspx`、`judgeedit.aspx`                                              | 步骤预览 / 参数编辑                                     |
| `webform/survey.aspx`、`webform/exam.aspx`                                                                                                                                                                         | 调查 / 测验步骤编辑器（详见第 6 章）                           |

## 第 3 章 任务与作业

**解决什么**：在学案里布置「学习活动」（任务），学生提交作品，教师查看、评分与展播。

**入口**：左侧菜单「作品」→ [works.aspx](../../teacher/works.aspx)；任务（活动）在「备课」的学案编辑中新增。

### 3.1 新增 / 编辑学习活动（missionadd.aspx / missionedit.aspx）

[missionadd.aspx](../../teacher/missionadd.aspx) 页面标题为「添加学习活动」，是**学案内的一道任务步骤**：

| 字段   | 说明                                                                                                                  |
| ---- | ------------------------------------------------------------------------------------------------------------------- |
| 活动名称 | 任务标题（必填）                                                                                                            |
| 作品类型 | 下拉选择学生要提交的作品类型                                                                                                      |
| 评价标准 | 下拉选择量规（见第 8 章）                                                                                                      |
| 活动选项 | 是否提交（默认勾选）、是否发布（默认勾选）、小组合作、远程图片（自动下载远程图片，有时失效）、上次作品（显示上一节课作品，适合项目学习）                                                |
| 活动说明 | 富文本说明；编辑器可在 **原生编辑器(KindEditor) / 富文本编辑器(WangEditor) / Markdown编辑器(Vditor)** 之间切换（Vditor 粘贴可选「保持原样 / 清理格式 / 粘贴纯文本」） |

- 按钮：「添加活动」（保存并返回学案）、「返回学案」。
- 编辑已有活动用 [missionedit.aspx](../../teacher/missionedit.aspx)，字段与新增一致；预览见 [missionshow.aspx](../../teacher/missionshow.aspx)（「活动预览」）。

> 页面提示：若某些编辑器按钮点击后页面卡住，可按 F12 打开/关闭开发者工具后恢复使用。

### 3.2 作品评价（works.aspx）

[works.aspx](../../teacher/works.aspx)（标题「作品评价」，副标题「按年级筛选当前发布的学案，快速预览并评价各班级学生提交的作品情况。」）：

- 列表列：序号、学案、类型、未评数、评价、日期；点「评价」列的图标进入 [workcheck.aspx](../../teacher/workcheck.aspx)`?cid=…&grade=…`。
- 页面提供「作品打包」入口（见 3.5）。

### 3.3 作品查看与批量评分（workcheck.aspx / workshow.aspx）

- [workcheck.aspx](../../teacher/workcheck.aspx)（标题「作品展示」）：按「学案名称」「活动选择」查看某班该活动提交的作品，图例区分「作品标志」与「评价等级」。
- 在此可对单个作品评分，等级与分数为：

| 按钮  | 含义  | 分值  |
| --- | --- | --- |
| G   | 收藏  | 12  |
| A   | 优秀  | 10  |
| B   | 良好  | 8   |
| C   | 一般  | 6   |
| D   | 落后  | 4   |
| E   | 不及格 | 2   |

- 每个作品旁的「评价状态」勾选框：**取消勾选则评分为 0 并可重新提交；勾选则初始评分为 0 且不可重新提交**。
- 排序方式：时间排序（默认）、学号排序、IP 排序、小组排序、投票排序。
- **批量操作按钮**：批量设为已评（把本班自动得分作品全部设为已评）、一键评A、一键评B、一键已评（不用给分的作品一健全评为 0）、一键未评（所有作品一键未评）、个人展播、小组展播（新窗口自动展播）。

### 3.4 未评分作品（worknoscore.aspx）

[worknoscore.aspx](../../teacher/worknoscore.aspx)（「X班未评作品列表」）：逐件展播本班未评分作品，用「上一项 / 下一项」翻看、「刷新展播」重新载入、「返回学案」回到学案。

### 3.5 作品打包导出（workpackage.aspx）

[workpackage.aspx](../../teacher/workpackage.aspx)（标题「班级作品打包」）：

1. 选择年级、班级、学案，确定要打包的作品目录。
2. 点「作品打包」生成作品包，完成后在下载区给出下载链接。

### 3.6 按学生 / 全体查看作品

| 页面                                                     | 作用                                                        |
| ------------------------------------------------------ | --------------------------------------------------------- |
| [studentwork.aspx](../../teacher/studentwork.aspx)     | 查看某学生作品列表（弹窗，列：年级、班级、学期、学案、活动、学分、加分、鲜花、查看（下载 / 预览）、日期、评价） |
| [studentworks.aspx](../../teacher/studentworks.aspx)   | 作品列表（弹窗，字段同 studentwork，**与 studentwork 的差异待核实**）         |
| [stuworkcircle.aspx](../../teacher/stuworkcircle.aspx) | 某学生的「本学期作品列表」查看页（显示学号、姓名、作品总分，可「上一项 / 下一项」翻看）             |

### 三、注意事项

- 任务的「是否提交」「是否发布」决定学生端是否需要提交、是否可见；「小组合作」开启后按小组提交。
- 评分等级 G/A/B/C/D/E 对应 12/10/8/6/4/2 分；**未评分状态与「评价状态」勾选框是两回事**，后者影响学生能否重新提交。
- 「一键未评」「一键已评」「一键评A / 评B」都是**批量且即时生效**，操作前请确认当前班级与活动是否选对。
- 「远程图片」会尝试自动下载外链图片，页面已提示「有时失效」，离线环境慎用。

### 四、常见问题

| 现象             | 可能原因             | 处理                   |
| -------------- | ---------------- | -------------------- |
| 学生看不到某活动       | 活动未勾选「是否发布」      | 在活动编辑里勾选「是否发布」       |
| 学生提交后教师端未评数为 0 | 作品被自动得分或已被批量设为已评 | 到作品评价里核对，必要时「一键未评」重来 |
| 学生想重新提交却改不了    | 作品已勾选「评价状态」      | 取消该作品的评价状态勾选后可重新提交   |
| 打包后下载慢或失败      | 作品体积大            | 缩小打包范围（按班级 / 学案）后重试  |

### 五、本章页面

| 页面                                                                  | 作用                   |
| ------------------------------------------------------------------- | -------------------- |
| `teacher/missionadd.aspx`、`missionedit.aspx`、`missionshow.aspx`     | 学习活动（任务）新增 / 编辑 / 预览 |
| `teacher/works.aspx`                                                | 作品评价主入口、作品打包入口       |
| `teacher/workcheck.aspx`                                            | 作品展示与评分              |
| `teacher/workshow.aspx`                                             | 作品列表、批量评分与展播         |
| `teacher/worknoscore.aspx`                                          | 未评分作品逐件展播            |
| `teacher/workpackage.aspx`                                          | 班级作品打包导出             |
| `teacher/studentwork.aspx`、`studentworks.aspx`、`stuworkcircle.aspx` | 按学生 / 全体查看作品         |

## 第 4 章 打字、中文打字与指法

**解决什么**：维护打字练习内容（整篇中文文章、拼音词语），按年级下发，查看排行、清理成绩。

**入口**：左侧菜单「打字」→ [typer.aspx](../../teacher/typer.aspx)

> 站点里的「打字」实际分三块：**文章打字**（整篇中文文章，`typer.aspx`）、**拼音词语打字**（`typechinese.aspx`）、**英文指法**（学生端练习，教师端只做成绩清理与打印）。三者各自独立维护。

### 4.1 文章打字管理（typer.aspx）

[typer.aspx](../../teacher/typer.aspx)（界面标题「打字文章管理」，浏览器标题「打字文章浏览页面」）：

- **文章列表**：序号、文章标题、文章类型、文章范围，右侧「编辑」「删除」；每页 20 条，点标题进入 [typeshow.aspx](../../teacher/typeshow.aspx)`?tid=`。
- 顶部三个按钮：**拼音打字管理**（进入 4.3）、**打字设置**（进入 4.2）、**文章添加**（进入 4.4）。

### 4.2 按年级下发文章（typerset.aspx）

[typerset.aspx](../../teacher/typerset.aspx)（「中文打字设置」）：

1. 选择年级（切换即刷新当前已勾选项）。
2. 勾选本年级学生可练的**文章**（复选框为文章标题）。
3. 点「提交选择」保存；「返回列表」回到 4.1。

> 学生端只能看到自己所教年级被勾选的文章。

### 4.3 拼音词语管理（typechinese.aspx）

[typechinese.aspx](../../teacher/typechinese.aspx)（「拼音词语管理」）：

- **词语列表**：序号、词语标题，右侧「编辑」「删除」；每页 20 条。
- 顶部按钮：**打字设置**（[typechineseset.aspx](../../teacher/typechineseset.aspx)，按年级勾选可用词语，操作同 4.2）、**词语添加**（[typechineseadd.aspx](../../teacher/typechineseadd.aspx)）。

### 4.4 新增 / 编辑打字内容

| 页面                                                         | 标题     | 字段与规则                                                               |
| ---------------------------------------------------------- | ------ | ------------------------------------------------------------------- |
| [typeadd.aspx](../../teacher/typeadd.aspx)                 | 新增打字文章 | 文章标题；文章内容（**限 210 个汉字**，提交时自动去空格并裁剪，最长输入 300 字符）；「清除格式」一键去 HTML 与空格 |
| [typeedit.aspx](../../teacher/typeedit.aspx)               | 编辑打字文章 | 同新增；从列表「编辑」进入                                                       |
| [typeshow.aspx](../../teacher/typeshow.aspx)               | 文章展示   | 新增成功后跳转至此（`?tid=`）                                                  |
| [typedel.aspx](../../teacher/typedel.aspx)                 | 删除打字文章 | 从列表「删除」进入                                                           |
| [typechineseadd.aspx](../../teacher/typechineseadd.aspx)   | 新增拼音词语 | 拼音词语标题；词语内容（**不限长度**，建议用中文逗号、句号或空格分隔）；「清除格式」                        |
| [typechineseedit.aspx](../../teacher/typechineseedit.aspx) | 编辑拼音词语 | 同新增                                                                 |
| [typechineseshow.aspx](../../teacher/typechineseshow.aspx) | 拼音词语展示 | `?nid=`                                                             |
| [typechinesedel.aspx](../../teacher/typechinesedel.aspx)   | 删除拼音词语 | 从列表「删除」进入                                                           |

### 4.5 文章打字计时设置（typer.aspx 内）

在 [typer.aspx](../../teacher/typer.aspx) 的「文章打字计时设置」区：

- **文章打字时长**（单位：秒，`0` 表示不限制）：学生打字到达规定秒数后**自动结束并保存成绩**。
- 点「保存设置」写入站点配置（`ArticleTypeSeconds`）；超过 3600 秒会提示「设置的时间不能超过3600秒！」；保存失败会提示确认 `website.xml` 是否可写。

### 4.6 成绩处理与排行打印

在 [typer.aspx](../../teacher/typer.aspx) 的「成绩处理」区（作用范围为**当前教师所教班级**）：

| 操作                             | 说明                                                     | 确认框                   |
| ------------------------------ | ------------------------------------------------------ | --------------------- |
| 清除（[100/200/300/400/500] 以上速度） | 清除所有超过所选速度的打字成绩                                        | 「您确定删除此速度以上的中文指法成绩吗？」 |
| 清除中文打字成绩                       | 清除所教班级的中文打字成绩                                          | 「您确定删除中文指法成绩吗？」       |
| 清除指法打字成绩                       | 清除所教班级的英文指法成绩                                          | 「您确定删除英文指法成绩吗？」       |
| 排行榜打印                          | 新窗口打开 [printtyper.aspx](../../teacher/printtyper.aspx) | —                     |
| 指法英文字典                         | 新窗口打开 `en.aspx`                                        | —                     |

**排行榜打印** [printtyper.aspx](../../teacher/printtyper.aspx)：选择「中文打字 / 英文指法」、年级、人数（1～16，默认 7），点「显示效果」生成卡片（学生姓名 + 年级班级 + 速度「词/分钟」），点「打印」只打印卡片区。

> **指法（英文）内容在教师端没有独立维护页**：内容由站点内置提供，教师侧只做**成绩清理**（见上表）与排行榜打印。学生端练习/排行页为 `student/myfinger.aspx`、`student/allfinger.aspx`、`student/typerrank.aspx` 等（见 [03-student.md](03-student.md)）。

### 三、注意事项

- **先建内容，再按年级下发**：文章/词语都要先在对应列表里添加，再到「打字设置」里勾给年级，学生端才看得到。
- **文章有 210 汉字上限**，拼音词语**不限长度**；文章提交会自动去空格并裁剪，录入时不必手工整理。
- 「文章打字时长」为**全站级**设置（不是按班级），填 0 即不限时；学生到点自动结束并保存。
- 三个「清除」按钮都是**删除成绩且不可恢复**，执行前会弹确认框；清除范围是**当前教师所教班级**，不是单个班。

### 四、常见问题

| 现象         | 可能原因             | 处理                       |
| ---------- | ---------------- | ------------------------ |
| 学生端看不到某篇文章 | 该文章未下发给学生所在年级    | 到「打字设置」勾选该文章并提交          |
| 文章保存后内容变短了 | 超过 210 汉字被自动裁剪   | 精简内容或拆成多篇                |
| 学生打字不自动结束  | 「文章打字时长」为 0（不限时） | 在 typer.aspx 设置时长并保存     |
| 想重练但保留他人成绩 | —                | 用「清除」按班级统一清除，或让学生端重新提交覆盖 |

### 五、本章页面

| 页面                                                                                                | 作用                           |
| ------------------------------------------------------------------------------------------------- | ---------------------------- |
| `teacher/typer.aspx`                                                                              | 打字文章管理：文章列表、计时设置、成绩清理、排行打印入口 |
| `teacher/typerset.aspx`                                                                           | 中文打字设置（按年级下发文章）              |
| `teacher/typeadd.aspx`、`typeedit.aspx`、`typeshow.aspx`、`typedel.aspx`                             | 打字文章新增 / 编辑 / 展示 / 删除        |
| `teacher/typechinese.aspx`                                                                        | 拼音词语管理                       |
| `teacher/typechineseset.aspx`                                                                     | 拼音词语打字设置（按年级下发词语）            |
| `teacher/typechineseadd.aspx`、`typechineseedit.aspx`、`typechineseshow.aspx`、`typechinesedel.aspx` | 拼音词语新增 / 编辑 / 展示 / 删除        |
| `teacher/printtyper.aspx`                                                                         | 排行榜打印（中文打字 / 英文指法）           |

## 第 5 章 问卷与信息收集

**解决什么**：站点里有**三套**收集类功能，先分清用途再选用。

| 功能                     | 本质                               | 教师入口                                                                        | 数据去向                       |
| ---------------------- | -------------------------------- | --------------------------------------------------------------------------- | -------------------------- |
| **数据收集表**（Qf）          | 给 H5 学案配一个「收集页」，学生整包提交结构化数据，可做大屏 | 左侧「数据收集」→ [qfmanage.aspx](../../teacher/qfmanage.aspx)                      | `QfData` 表，同一学生重复提交为**修改** |
| **表单**（TxtForm）        | 在学案里放一份「表格填写」任务（富文本说明）           | 学案编辑里新增表格填写步骤                                                               | 学案内作品/提交体系                 |
| **调查 / 测验**（Survey，旧版） | 学案内的调查或测验活动，可配 AI 评价             | 学案编辑里的 Survey 步骤 + [surveysettings.aspx](../../teacher/surveysettings.aspx) | 学案内活动数据                    |

> **选型**：要「学生整包交数据、教师打数据分、配大屏」选**收集表**；要「学案里发一份可填写的表单说明」选**表单**；要「学案内做调查/测验并按活动开关 AI 评价」选 **Survey**。

### 5.1 数据收集表管理（qfmanage.aspx）

[qfmanage.aspx](../../teacher/qfmanage.aspx)（「数据收集表」，副标题「给 H5 学案建一个收集表，学生提交的数据整包入库；同一学生重复提交为修改，不会新增记录。大屏可用 AI 生成的 HTML 模板展示。」）：

- 右上角有「**使用帮助**」按钮，指向单页帮助 [/help/qfmanage.html](../../help/qfmanage.html)（可作为给页面挂帮助入口的范例）。
- **收集表列表**：顶部可按**年级**、**学期**（第一 / 第二学期）筛选，点「新建收集表」创建。
- **编辑收集表**（基本信息）：
  - **标题**（限 100 字）；
  - **字段**：每行一个，格式 `键|显示名`；**留空则按提交数据自动推断**；
  - **停止收集**：勾选后学生提交将被拒绝，**已有数据保留**。
  - 点「保存设置」。
- **学生收集页与大屏模板**：
  - **学生收集页**：上传单文件 HTML（CSS/JS/图片需内联，≤2MB）；可「上传/替换」「删除」。
  - **大屏模板**：AI 生成的单页 HTML（≤2MB），可含 `<!--QF_DATA-->` 标记；可「上传/替换」「删除」。
- **接入信息**：给出学生收集页里要粘贴的一行脚本，免写死 id：

```html
<script src="…/student/qfc.ashx" data-qf="{qid}"></script>
```

### 5.2 学生明细与数据分（qfdetail.aspx）

[qfdetail.aspx](../../teacher/qfdetail.aspx)（「学生详细收集页」）：

1. 按「班级 / 学号 / 姓名」分别筛选，或用「上一个 / 下一个」切换学生；点「打开学生收集页」可另开学生端原页面。
2. 按收集页原样查看该学生填写的内容，底部显示提交元信息。
3. **数据分**：点 **A–E** 任一等级即保存，并**自动切到下一个学生**（A 最高、E 最低）；**打过分的学生会被锁定、不能重新提交**，点「取消打分」退回未打分状态。
4. 「删除」可删除该学生的提交信息（确认框「确定删除该学生的提交信息吗？删除后无法恢复。」）。

### 5.3 收集数据大屏（qfdash.aspx）

[qfdash.aspx](../../teacher/qfdash.aspx)`?qid=`：**只允许该收集表的创建老师查看**。

- 若上传了**大屏模板**：渲染模板并把数据注入 `window.QF_DATA`（模板可用 `<!--QF_DATA-->` 标记取数）。
- 若**没有模板**：用内置表格视图，**10 秒自动刷新**。

### 5.4 表单（TxtForm）

| 页面                                                 | 说明                                                                                                               |
| -------------------------------------------------- | ---------------------------------------------------------------------------------------------------------------- |
| [txtformadd.aspx](../../teacher/txtformadd.aspx)   | 「添加表格填写」：**表格名称**；表单设置（**是否发布**，默认勾选；**是否协同**）；**填写说明**（KindEditor / WangEditor / Vditor 三编辑器可切换）；按钮「添加表单」「返回学案」 |
| [txtformedit.aspx](../../teacher/txtformedit.aspx) | 编辑表单，字段同新增                                                                                                       |
| [txtformshow.aspx](../../teacher/txtformshow.aspx) | 「表单预览」：显示日期、发布状态、协同状态与表单正文；按钮「编辑内容」「返回学案」                                                                        |

### 5.5 调查 / 测验（Survey）的 AI 评价开关（surveysettings.aspx）

[surveysettings.aspx](../../teacher/surveysettings.aspx)（「旧版 Survey 设置」）：

- 顶部按钮：**返回学案**、**教师预览**、**学生页面**（后两者新窗口打开）、**保存设置**。
- 页面显示该活动的**活动类型、课程编号、Survey 编号**与**活动说明**。
- 核心开关「**启用 AI 评价**」：**按当前调查/测验单独控制**——开启后学生提交时调用 AI 生成测验评估；关闭后只生成规则评估摘要。该设置不影响其它 Survey 活动，也不依赖全局是否默认启用 AI。

> Survey **活动的题目设计**在学案编辑的对应步骤里完成；本页只负责该活动的 AI 评价开关。（Survey 题目编辑器详见第 2 章相关步骤。）

### 三、注意事项

- **收集表靠字段定义驱动**：`字段` 留空时按学生提交的数据自动推断，只有需要固定列名/显示名时才手工填写；字段改名会影响大屏与明细的展示，请谨慎。
- **同一学生重复提交为「修改」而不是新增**记录，所以不会出现同一人多条数据。
- 「停止收集」只**拒绝新的提交**，已有数据仍在；要清空需逐条删除学生记录。
- **数据分 A–E 一旦打分即锁定**该学生，不能再提交；如需重来先「取消打分」。
- 大屏页**只有收集表创建老师能看**；换账号或学生账号访问会提示「该收集表不属于当前教师账号」。
- 表单的「是否协同」开启后多人共同填写；「是否发布」决定学生端是否可见。

### 四、常见问题

| 现象              | 可能原因                      | 处理                            |
| --------------- | ------------------------- | ----------------------------- |
| 学生提交后被拒绝        | 收集表已勾选「停止收集」              | 取消「停止收集」后重新保存                 |
| 学生想改却改不了        | 该学生已被打过数据分                | 在明细页点「取消打分」退回未打分              |
| 大屏打不开 / 无权限     | 当前账号不是该收集表的创建者            | 用创建该收集表的教师账号打开                |
| 大屏显示内置表格而非自定义模板 | 未上传大屏模板或模板不可用             | 在收集表编辑里上传大屏模板（单页 HTML，≤2MB）   |
| 上传学生收集页失败       | 单文件超 2MB，或引用了外部 CSS/JS/图片 | 把样式、脚本、图片内联进单个 HTML，控制在 2MB 内 |

### 五、本章页面

| 页面                                                              | 作用                                          |
| --------------------------------------------------------------- | ------------------------------------------- |
| `teacher/qfmanage.aspx`                                         | 数据收集表管理（列表、字段、停止收集、收集页/大屏模板上传、接入信息）         |
| `teacher/qfdetail.aspx`                                         | 学生详细收集页：查看提交、数据分 A–E、上一个/下一个、删除             |
| `teacher/qfdash.aspx`                                           | 收集数据大屏（模板注入 `window.QF_DATA` / 内置表格 10 秒刷新） |
| `teacher/txtformadd.aspx`、`txtformedit.aspx`、`txtformshow.aspx` | 表单新增 / 编辑 / 预览                              |
| `teacher/surveysettings.aspx`                                   | 旧版 Survey 设置（按活动开关 AI 评价）                   |

## 第 6 章 题库与考试

**解决什么**：本章只覆盖与「做题」直接相关的三块——**学案 / 课堂活动里的「测验」**、**题库建设**，以及**扩展练习子系统 examext 的教师用法**。

> 主站另有一条独立的「考试中心」链路（试卷管理 → 创建检测 → 检测列表 → 检测监控 → 检测成绩），**本手册不展开**；其中 [examdashboard.aspx](../../exam/examdashboard.aspx) 当前仅「题库管理」可用（见 6.4）。

**入口**：学案内测验从「备课」的学案编辑进入；题库管理在 [exam/question/banklist.aspx](../../exam/question/banklist.aspx)；扩展练习 examext 需在浏览器**手动输入网址**打开 [examext/index.htm](../../examext/index.htm)（主站没有任何链接指向 examext）。

### 6.1 学案内的「测验」活动（webform/exam.aspx / preview.aspx）

学案中的测验步骤（`Ltype=39`）是课堂随堂检测，做完当场出分，与考试中心互不相通。

- **教师端编辑器**：[webform/exam.aspx](../../webform/exam.aspx)`?cid=&eid=&lid=`，页面标题「测验编辑器」，可设置标题、描述、题目内容与 AI 评价方式。
- 工具栏按钮（照抄界面）：**模态预览、整卷模板、保存作品、题目乱序、选项乱序、题库导入、导入文件、格式转换、清空题目、返回学案**。
  - 「题库导入」把题库里的题目拉进本次测验（题库见 6.3）；「题目乱序 / 选项乱序」勾选后打乱出题 / 选项顺序。
- **学生端作答**：[webform/preview.aspx](../../webform/preview.aspx)`?lid=`（学案导航中该活动指向此页）。
- 教师打开作答页时，右上角出现「分析」入口 → [webform/Analysis.aspx](../../webform/Analysis.aspx)`?eid=`。

### 6.2 测验答卷分析（webform/Analysis.aspx）

[webform/Analysis.aspx](../../webform/Analysis.aspx)`?eid=`（标题「学生成绩分析」，副标题「查看班级测验得分、用时、题目正确率与未参加名单，支持详细错误分析。」）：

- 顶部筛选**年级 / 班级 / 答卷**（切换即刷新；非教师登录时下拉禁用）。
- 统计区含「班级总人数」「平均用时」等；下方按学生列出成绩（含用时、正确率等）。
- 「题目分析（按错误率排序）」逐题列出正确率 / 错误率；另有「高频错题（错误率≥50%）」。
- 删除某份分析记录用 [webform/analysisdel.aspx](../../webform/analysisdel.aspx)（操作后回到分析页）。

### 6.3 题库管理（exam/question/banklist.aspx）

题库的建立、题目录入（题型 1–15）、批量导入 / 导出迁移见单页样例 **[题库建设](teacher-question-bank.md)**（对应 [exam/question/banklist.aspx](../../exam/question/banklist.aspx)、`questionlist.aspx`、`questionadd.aspx`、`questionimport.aspx`），此处不重复展开。

> 题库在两处被使用：学案测验编辑器工具栏的「题库导入」（见 6.1），以及 examext 组卷（见 6.5）。examext 直接引用同一套平台题库，其「单元 / 知识点」即平台题库。

### 6.4 检测管理仪表盘（examdashboard.aspx）

[examdashboard.aspx](../../exam/examdashboard.aspx)（标题「检测管理仪表盘」，页面提示原文「（功能尚未全部完成，仅可使用"题库管理"——>添加题库，为学案中的添加测验的题库导入所用。）」）当前**只用它的「题库管理」**为学案测验准备题目，入口指向 [exam/question/banklist.aspx](../../exam/question/banklist.aspx)。

> 页面上另列「检测列表 / 检测监控 / 试卷管理 / 创建检测 / 最近检测」等考试中心链路，均不在本手册展开。

### 6.5 examext 扩展练习（教师侧）

**入口**：主站没有任何菜单 / 链接指向 examext，教师需在浏览器**手动输入网址**进入 [examext/index.htm](../../examext/index.htm)（首页标题「信息科技基础练习-LearnSite」，正文提示「请选择开始菜单进入」）。

顶部「开始」菜单有三项：**题库自主复习、学生在线学习、教师管理分析**。教师点「教师管理分析」，页面校验教师 / 管理员登录：

- **未登录**：弹「用户未登录」，提示原文「教师分析管理请先登录LearnSite平台！」，二级菜单栏同时显示该提示。
- **教师或管理员已登录**：登录信息处显示昵称（教师显示其昵称，管理员显示「管理员」），随后加载**教师菜单**。

**教师菜单**（二级菜单，照抄界面）：

| 一级     | 下拉项                                                          |
| ------ | ------------------------------------------------------------ |
| 返回     | 返回主菜单                                                        |
| 系统设置   | 系统单元设置 / 系统数据处理 / 题库自主复习设置 / 在线随机练习设置                         |
| 试卷管理   | 试卷管理                                                         |
| 数据分析   | 试卷整体分析 / 单元数据分析 / 随机数据分析 / 班级试卷数据                             |

下文按菜单项说明（未登录时各接口一般返回「要求管理员或教师身份登录！」类提示）：

- **系统单元设置**：现改为**只读**展示平台题库列表（列「题库编号 / 题库名称（单元=题库，知识点分类）/ 题目数量 / 题库维护」）。右侧说明原文：「examext 已改为直接引用平台题库：此处"单元编号/单元标题"即平台题库的题库编号与题库名称。题库的新增、编辑、删除请在平台"题库管理"中操作；开放自主复习的勾选请使用"自主复习设置"。」
- **系统数据处理**：界面标题「系统后台数据处理说明（清理数据请慎重！清理数据需管理员权限！）」，逐类列出（学生已提交习题答题数据 / 随机练习成绩数据 / 练习卷成绩数据 / 练习试卷 / 题库习题 / 单元、知识点 / 图像文件），各类带「进入清理」。

  > 仅管理员可执行。

- **题库自主复习设置**：界面标题「题库(免登录)自主复习设置」，勾选开放（未选为屏蔽）的单元，「保存设置」提交，页脚提示「更改设置需管理员权限，教师仅查看」。保存前确认原文「确认更新题库免登录自主复习设置？」。对应学生端三项选择：题库浏览复习（复习模式，有提示无批改）/ 题库遍历练习（练习模式，随机乱序，满足数量才批改）/ 题库随机练习（测试模式，随机抽题全部完成后批改）。
- **在线随机练习设置**：界面标题「学生在线随机练习设置」。字段「每单元习题」（0 或空=禁止）、「完卷总时间」（秒，0 或空=默认值）、「提交准确率」（0 或空=最低值 50）；按钮「保存全局设置」「题库重载刷新」「确定&进入」「更新单元设置」「清除单元选择」；标注「设置或更改需管理员权限，教师仅查看」。加载单元习题后**双击题号**选择 / 取消。规则原文：练习卷总题数 = 入选单元数 × 每单元习题设置值，最少 10 题（否则自动禁止），不超过 30 题；未选任何单元习题时提示「所有单元均未选择单元习题 = 禁止随机练习！」。
- **试卷管理**：顶部「编辑选项」下拉——**新增试卷、打开试卷、保存编辑、更改标题、试卷另存、试卷指派、删除试卷**。左侧「试卷标题」（未选时显示「当前未打开试卷」）、试卷习题列表与预览区，工具「调整时更新序号 / 移除出卷 / 置顶 / 前移 / 后移 / 置底」；右侧为单元（题库）下拉、单元习题列表（难度「简单 / 中等 / 较难」可显隐）与「添加入卷」。
  - **新增试卷**：填「试卷标题」（占位「请输入试卷名称(显示标题)」），选「试卷范围：所有班级 / 任教班级」、「试卷类型：单元练习 / 综合复习」，点「创建试卷」。提示原文「新增试卷为无试题空白试卷，创建成功后请打开试卷选题入卷！」；选「单元练习」时必须选单元名称。
  - **试卷指派**（「试卷指派」→ 界面「试卷指派【班级&设置】」）：设「完卷总时间」「提交准确率」「优秀准确率」，勾「允许重复提交」（「习题乱序」「选项乱序」固定勾选、不可修改），下方勾选班级，「保存指派设置」。未打开试卷或试卷无题时不能指派（提示「请先打开需指派的试卷！」等）。
- **数据分析**：
  - **试卷整体分析**：先「请选择试卷」，再勾班级；统计表列「相关班级 / 数据类型（已完成、准确率）/ 总计人次 / 首次(A1-D1) / 重刷(A2-D2)」；下方班级练习表列 序号 / 班级 / 学号 / 姓名 / 正确率 / Star / 分析 / 重刷2。
  - **单元数据分析**：左侧「单元列表(习题数)」，点单元查看该单元数据。
  - **随机数据分析**：按班级看随机练习数据，含「数据清理」与「次数&平均设置」（全部 / 最近3次 / 最近5次 / 最近10次）。
  - **班级试卷数据**：选「班级」「试卷」后「刷新数据」，查看该班试卷数据。

**判分口径**（服务端统一判分，前端不下发答案）：可自动判分题型为 **1 单选、2 多选、3 判断、4 填空、9 多项填空、10 下拉选择、15 拖拽题**；其余题型（5 简答、6 连线、7 分类、8 组合、11 打分、12 / 13 矩阵、14 NPS）不在 v1 自动判分范围。除拖拽题外均为全对得分、全错不得分；**拖拽题按热区分值比例给分**。

> **数据彼此独立**：examext 的试卷 / 随机练习，与主站学案内的「测验」、主站「考试中心」是三套互不相通的数据与判分，成绩不会互相汇总。

### 三、注意事项

- **先建题库、再用题库**：学案测验要靠编辑器工具栏的「题库导入」取题，需先把题库和题目建好；examext 组卷也直接引用同一套平台题库。
- **「题库导入」只拉题目**：题目乱序 / 选项乱序在编辑器里按需勾选，不影响题库本身。
- **examext 需手动进入**：主站没有任何入口指向 examext，必须手输网址；其数据与主站「测验」、主站「考试中心」互不相通。
- **examext 多为管理员权限**：「系统数据处理」「在线随机练习设置」「题库自主复习设置」等设置项，教师仅查看、更改需管理员。
- **examext 试卷范围**：「任教班级」为个人自用，「全部班级」共享给其他教师（编辑与指派）；管理员不受限制。
- **判分题型有限**：examext 只对 1 / 2 / 3 / 4 / 9 / 10 / 15 等题型自动判分（拖拽题按热区比例给分），其余题型不在自动判分范围。

### 四、常见问题

| 现象                    | 可能原因                     | 处理                                    |
| --------------------- | ------------------------ | ------------------------------------- |
| 考试中心（试卷 / 检测等）页打不开     | 该链路尚未完成                  | 当前只用其「题库管理」，其余不展开                     |
| 测验编辑器「题库导入」里没有题目      | 题库未建或未录题                 | 到题库管理创建题库并添加题目                        |
| examext 打不开            | 未从浏览器直接输入网址              | 手动输入 examext/index.htm 进入             |
| examext 提示「教师分析管理请先登录LearnSite平台！」 | 未登录主站或登录已过期              | 先登录主站教师账号，再进 examext                  |
| examext 设置项灰色不能改       | 当前为教师身份，设置需管理员           | 用管理员账号操作                              |
| 学生随机练习提示禁止 / 无题       | 每单元习题为 0、单元未选，或总题数不在 10–30 | 由管理员在「在线随机练习设置」中调整                    |

### 五、本章页面

| 页面                                                                                              | 作用                                        |
| ----------------------------------------------------------------------------------------------- | ----------------------------------------- |
| [exam/question/banklist.aspx](../../exam/question/banklist.aspx)、`questionlist.aspx`、`questionadd.aspx`、`questionimport.aspx` | 题库管理（见 [题库建设](teacher-question-bank.md)） |
| [exam/examdashboard.aspx](../../exam/examdashboard.aspx)                                        | 检测管理仪表盘（当前仅「题库管理」可用）                      |
| [webform/exam.aspx](../../webform/exam.aspx)                                                    | 学案内「测验」活动编辑器（含题库导入）                       |
| [webform/preview.aspx](../../webform/preview.aspx)                                              | 测验作答页（学生端 / 教师预览）                         |
| [webform/Analysis.aspx](../../webform/Analysis.aspx)、[analysisdel.aspx](../../webform/analysisdel.aspx) | 测验答卷分析与删除                                 |
| [examext/index.htm](../../examext/index.htm)                                                    | 扩展练习首页（教师需手动输入网址进入）                       |
| [examext/xexpand/xteachmenu.htm](../../examext/xexpand/xteachmenu.htm)                           | examext 教师菜单（系统设置 / 试卷管理 / 数据分析）           |

## 第 7 章 资源、分享与课堂沟通

**解决什么**：维护并下发教学资源、评价学生自学作品、按课组织教材知识库，以及查看学生作品分享、讨论话题、作品圈展播、课堂聊天与 AI 对话安全。

**入口**：左侧菜单「资源」→ [soft.aspx](../../teacher/soft.aspx)、「知识库」→ [kbmanage.aspx](../../teacher/kbmanage.aspx)、「AI」→ [aiconfig.aspx](../../teacher/aiconfig.aspx)、「AI对话」→ [aichatlog.aspx](../../teacher/aichatlog.aspx)。

### 7.1 资源管理列表（soft.aspx）

[soft.aspx](../../teacher/soft.aspx)（界面标题「资源管理」，副标题「浏览、添加和维护教学资源，按分类筛选查看列表，快速切换发布状态与下载内容。」）：

- 顶部两个按钮：「**+ 添加资源**」→ [softadd.aspx](../../teacher/softadd.aspx)、「**分类管理**」→ [softcategory.aspx](../../teacher/softcategory.aspx)。
- 「资源列表」上方有「分类筛选」下拉（切换即刷新列表）。
- 列表列：序号、属性、标题（点标题进 [softview.aspx](../../teacher/softview.aspx)`?fid=`）、格式、下载、学分、获取（下载链接，新窗口打开）、隐藏、状态、修改日期、管理；每页 **20** 条，分页为「首页 / 上一页 / 下一页 / 尾页」。
- 「状态」列的「切换状态」按钮用于切换该资源的**发布 / 隐藏**（按钮提示原文「发布：无或隐藏：√」）；「隐藏」列以勾选框显示当前是否隐藏。
- 「学分」列显示规则：综合评分制显示「综合N分」（N 为要求得分），原学分制按 10/8/6/4/2 显示「学分A ~ 学分E」。
- 「管理」列的「删除」进 [softdel.aspx](../../teacher/softdel.aspx)`?fid=&furl=`。

### 7.2 添加、编辑与删除资源（softadd / softedit / softdel）

**[softadd.aspx](../../teacher/softadd.aspx)（「添加学习资源」）**：

| 字段    | 说明                                            |
| ----- | --------------------------------------------- |
| 资源名称  | 必填                                            |
| 资源分类  | 取自资源分类管理（7.3）                                 |
| 资源属性  | 教程（默认）／微课／资料／软件／游戏／课程                         |
| 学分限制  | A / B / C / D / E                             |
| 评分方式  | 原学分制（默认）／综合评分制                                |
| 综合得分  | 默认 `60`，限 0–100；学生综合得分达到此值才能访问资源              |
| 是否隐藏  | 勾选则不发布                                        |
| 是否共享  | 未勾选时仅本教师可见（`Fhid=当前教师`）；勾选后共享给其他教师（`Fhid=-1`） |
| 免学分下载 | 开启后学生下载此资源不扣除学分                               |

- 「资源详情内容」支持三种编辑器切换：**原生编辑器 (KindEditor)**（默认）/ 富文本编辑器 (WangEditor) / Markdown编辑器 (Vditor)。
- 「附件及操作」可上传资源文件（软件包、配套素材等，支持任意类型）；按钮为「**添加资源**」「**返回列表**」。
- **规则**：资源属性为「教程 / 微课 / 课程」时允许学生提交自学作品；页面注明「如果资源属性为【教程】或【微课】，则学生在浏览该资源学习时，能够提交自学作品！」。
- 提示语原文：「添加学案资源成功！」「清添加学案资源内容介绍！」（标题或内容为空）「请添加学案资源标题或无资源分类！」。

**[softedit.aspx](../../teacher/softedit.aspx)（资源编辑，从详情页「编辑内容」进入）**：字段与新增基本一致（含「隐藏」「共享」「免学分下载」）；「文件上传」区显示「原上传资源」可点击下载，并可「更新资源」重新上传；按钮为「**保存修改**」「**返回列表**」。提示语原文：「修改资源成功！」「请添加资源内容介绍！」「请添加资源标题！」。

**[softdel.aspx](../../teacher/softdel.aspx)（「删除资源」）**：副标题「请确认是否删除当前资源文件，删除后该资源将无法继续被课程引用。」，显示待删除的「资源路径」，按钮「**确定**」「**返回列表**」。点「确定」**直接删除**（无二次确认框）。

### 7.3 资源分类设置（softcategory.aspx）

[softcategory.aspx](../../teacher/softcategory.aspx)（「资源分类设置」，副标题「管理资源分类，支持添加、编辑、排序和删除操作。」）：

- 「分类列表」：每行可「上 / 下」移动顺序、「编辑」（改为输入框后「更新 / 取消」）、「删除」。
- 删除确认框原文「您确定要删除该资源类别吗?」；若该类别下**已有资源**，会提示「无法删除该类别，因为有此类别的资源存在！」。
- 编辑时类别名称留空会提示「类别名称不能为空！」。
- 「添加分类」：填「类别名称」（限 30 字）后点「添加分类」；留空提示「请输入资源类别！」。
- 右上角「返回资源列表」回到 7.1。

### 7.4 资源详情与学分 / 综合评分规则（softview.aspx）

[softview.aspx](../../teacher/softview.aspx)（从列表点资源标题进入）：

- 信息条显示：资源（属性）、格式、下载、更新、学分 + 正文内容 + 底部「点击下载」（无附件时不显示）。
- 「学分」显示「免学分」（绿色）或该资源的 `Fopen` **原始数值**（综合评分制下为「10000+得分」的原始值）；**本页只显示原始值、不做换算**——换算成「学分A等 / 综合N分」只出现在资源列表 [soft.aspx](../../teacher/soft.aspx)（见 7.1）。
- 按钮：「编辑内容」（进 7.2 的 [softedit.aspx](../../teacher/softedit.aspx)`?fid=`）、「返回列表」。

> **评分方式对照**：原学分制下 `Fopen` 直接取 A~E（10/8/6/4/2）；综合评分制下 `Fopen = 10000 + 综合得分`，学生只有在综合得分达到该值时才能访问资源。免学分下载的资源不扣学分。

### 7.5 自学作品评价（softnomic.aspx）

[softnomic.aspx](../../teacher/softnomic.aspx)（独立页，无母版；浏览器标题「自学园作品评价与展示」，页内标题「自学作品评价」）：用于评价学生学习「教程 / 微课 / 课程」类资源时提交的**自学作品**。

1. 「资源筛选」：先选「资源分类」，再选「资源标题」，列表按所选资源载入相关学生的自学作品。
2. 「播放控制与评分」：按钮「刷新」「重新」「继续」（点击后在「暂停 / 继续」间切换）、「上一项」「下一项」、学生下拉、当前项计数（`Labelnum`）、「删除」（确认框「您确定要删除该作品吗？」，不可恢复）、勾选框「FlashLoop」（展播循环）。
3. **评分**：评语框 + 单选 **G / A / B / C / D / E / O**，对应 **12 / 10 / 8 / 6 / 4 / 2 / 0** 分；**选定等级即保存评语并自动跳到下一位**。
4. **评语留空时按等级自动填入默认评语**：G→「你的作品已进入收藏榜」、A→「你的作品很优秀」、B→「你的作品良好」、C→「你的作品一般」、D→「你的作品有待改进」、E→「你的作品不完整」（O 无默认评语）。
5. 「作品预览」区显示当前作品；底部「刷新展播」（提示「循环展播专用刷新」）。无作品时提示「当前没有学生作品」。

### 7.6 教材知识库管理（kbmanage.aspx）

[kbmanage.aspx](../../teacher/kbmanage.aspx)（「教材知识库管理」）：按册分目录存放教材 Markdown 文件（每课一个 md），**学生端 AI 助手按课加载知识库，整本教材不会被喂给模型**。

| 区块       | 说明                                                                                                                     |
| -------- | ---------------------------------------------------------------------------------------------------------------------- |
| 批量上传     | 「目标册（仅单文件上传时需要）」+「选择文件」（支持多选 .md 或 .zip）+「开始上传」。上传 **.zip** 时按压缩包内目录自动识别「册」（只保留 .md），并忽略目标册选择；上传单个 **.md** 时放入所选目标册    |
| 注入方式设置   | 「全局默认注入方式」下拉：`rag（分块检索）`（默认，省 token）/ `whole（整课注入）`；点「保存默认方式」                                                          |
| 册目录与课程文件 | 列表列「册 / 课程文件 / 注入方式 / 操作」；每行的「注入方式」下拉可**按课单独覆盖**（跟随默认 / rag / whole）；「新建册」填册名（如 `四上`）后点「新建册」；「操作 → 删除」确认框「确定删除该知识库文件？」 |

- 反馈提示：上传成功「上传完成：共 N 个文件，其中 md X 个、zip Y 个。」；上传单个 .md 未选目标册会提示「上传单个 .md 文件时必须选择目标册。」；没有可上传文件时提示「没有成功上传任何文件，请确认选择的是 .md 或 .zip 文件。」。

### 7.7 学生作品分享查看（shareview / sharegview）

这两个页面是**只读的存档查看页**（无母版），从上课页顶部两个网盘图标进入（[start.aspx.cs](../../teacher/start.aspx.cs) 中 `HylkDiskstu` / `HylkDiskGroup` 赋值，需当前已选学案）：

- [shareview.aspx](../../teacher/shareview.aspx)`?wgrade=&wclass=`：浏览器标题为「X年级Y班学生网盘<日期>存档情况」；列：学号、姓名、**网盘文档**（每个文件以类型图标 + 文件名超链接列出，新窗口打开）、总计（文件数）。
- [sharegview.aspx](../../teacher/sharegview.aspx)`?wgrade=&wclass=`：浏览器标题为「X年级Y班小组网盘<日期>存档情况」；列：小组编号、小组名称、组长、**网盘文档**、总计。

> 两页本身不判断班级开关；入口图标出现在上课页顶部。班级功能开关「网盘开关 / 小组网盘」控制的是学生端网盘能力；勾选「小组网盘」前需先启用「网盘开关」，否则提示「请先选中前面的网盘开关，启用网盘系统！」。

### 7.8 讨论话题（topicadd / topicedit / topicshow）

讨论是学案里的一种步骤（`Ltype=3`），从 [courseshow.aspx](../../teacher/courseshow.aspx) 的「添加讨论」进入。

| 页面                                                          | 标题与字段                                                                          | 按钮 / 提示                                                                           |
| ----------------------------------------------------------- | ------------------------------------------------------------------------------ | --------------------------------------------------------------------------------- |
| [topicadd.aspx](../../teacher/topicadd.aspx)`?mcid=`        | 「添加讨论主题」：**讨论主题**、状态设置「**是否暂停**」、讨论说明（KindEditor / WangEditor / Vditor 三编辑器切换） | 「添加主题」「返回学案」；内容或标题为空提示「内容及标题不能为空！」                                                |
| [topicedit.aspx](../../teacher/topicedit.aspx)`?tcid=&tid=` | 字段同上（「讨论主题」「是否暂停」）                                                             | 「修改主题」「主题返回」；提示「内容及标题不能为空！」                                                       |
| [topicshow.aspx](../../teacher/topicshow.aspx)`?tid=`       | 「主题讨论详情」：显示 主题讨论名称 / 日期 / 学案编号 + 正文                                            | 「讨论状态」（在「已暂停 / 已开启」间切换，提示「点击开启讨论 / 点击暂停讨论」）、「编辑内容」、「返回学案」；带 `?cold=T` 打开时「编辑内容」禁用 |

### 7.9 作品圈展播（circleshow / circlegroups）

从 [workcheck.aspx](../../teacher/workcheck.aspx) / [workshow.aspx](../../teacher/workshow.aspx) 的「**个人展播**」「**小组展播**」新窗口打开，用于课堂大屏展播。

**[circleshow.aspx](../../teacher/circleshow.aspx)（浏览器标题「学生文档作品自动展示」）**——个人作品轮播 + 现场评分：

- 顶部标题为「〖活动名称〗」；控制按钮：「刷新」「重新」「继续」（暂停 / 继续切换）、「上一项」「下一项」、学生下拉、当前计数、「刷新展播」、「标记已评」（提示「将自动得分作品设置为已评」）、「删除作品」（确认框「您确定要删除该作品吗？」）。
- 评分区：评语框、「加分」框、单选 **G / A / B / C / D / E / O**；选定等级即保存并自动跳到下一位（评语留空会按等级填入默认评语，如 G→「作品已收藏」、A→「作品很优秀」等）。
- 筛选：「隐藏评语 / 显示评语」切换按钮、「筛Ｇ评」「筛A评」「筛未评」（三者互斥）。
- 带「查看脚本」链接（`Hlcode`，默认隐藏）。

**[circlegroups.aspx](../../teacher/circlegroups.aspx)（浏览器标题「小组作品展示」）**——小组作品轮播：

- 标题为「《活动名称》X.Y班小组作品展示」；点小组名称切换该组；按钮「轮播下一组」「上一组」「播放」（播放时每 8 秒自动切换下一组）「下一组」。
- 显示当前组「组长 / 成员」；可给该组打「学分」（A+ / A / A- / B+ / B / B- / C+ / C / C- / 0）。

> **与 [circlegroup.aspx](../../teacher/circlegroup.aspx) 的区别**：`circlegroup.aspx`（浏览器标题同样为「小组作品展示」）是另一种小组作品列表视图，逐组列出并在组内嵌入作品，「隐 / 显」按钮切换已查看作品、每组可打「学分」、「作品查看」打开作品。当前从展播入口进入的是 `circlegroups.aspx`；`circlegroup.aspx` **当前未发现任何界面入口**，只能直接访问网址。

### 7.10 课堂聊天服务器管理（chatmanage.aspx）

[chatmanage.aspx](../../teacher/chatmanage.aspx)（界面标题「聊天服务器管理」，副标题「管理课堂小组讨论的 WebSocket 实时聊天服务。可在此启动、停止服务并查看系统事件日志。」）：从上课页「**聊天管理**」链接进入（上课页勾选「小组讨论」后启用小组讨论功能）。

| 区块          | 内容                                                                                                                                                                                                |
| ----------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 服务器状态       | 运行状态、已连接客户端、运行时长、端口号（默认 8188）、敏感词数量、日志目录                                                                                                                                                          |
| 服务控制        | 「启动服务器」「停止服务器」（确认框「确定要停止 WebSocket 聊天服务器吗？所有已连接的学生将断开。」）、「重启服务器」（确认框「确定要重启 WebSocket 聊天服务器吗？已连接的学生将短暂断开。」）                                                                                        |
| 事件日志（今日）    | 尾部日志，每 10 秒自动刷新，可点「刷新」                                                                                                                                                                            |
| 聊天消息（今日）    | 原始消息尾部日志，每 10 秒自动刷新                                                                                                                                                                               |
| 全班聊天记录管理    | 按「日期 / 学生关键字 / 小组 / 显示条数（最近 30 / 50 / 100 / 200 条）」查询，点「查询」或「刷新记录」；结果为「时间 / 小组 / 学生 / 消息内容」表                                                                                                      |
| 小组聊天记录清理与禁言 | 「刷新分组列表」「全部解除禁言」；分组表列「年级 / 班级 / 小组 / 本次课（学案）/ 记录数 / 状态 / 操作」，每行可「清空」（确认框「确定清空该小组的聊天记录吗？清空后不可恢复。」）、「禁言」（确认框「确定禁言该小组吗？禁言期间该组学生将无法发言。」）或「解除禁言」；表头「清空全部记录」确认框「确定清空全部小组聊天记录吗？所有班级、所有小组的记录都会被清空，且不可恢复。」 |
| 敏感词管理       | 词条以标签列出（点 × 删除，确认框「确定要删除敏感词 "xx" 吗？」）；输入新词回车或点「添加」；「保存到文件」（写入 `~/websocket/sensitive_words.txt`）、「从文件重新加载」（确认框「重新加载将丢失未保存的修改，确定继续？」）                                                              |

> 聊天记录按「班级 + 小组 + 学案」隔离；记录与禁言状态保存在站点进程内存中，**重启网站进程后会清空、禁言也会失效**。

### 7.11 AI 配置、对话日志与内容安全（aiconfig / aichatlog / aichatguard）

> 仅教师可见。

**[aiconfig.aspx](../../teacher/aiconfig.aspx)（「AI 配置中心」）**：页面顶部标注「目前此项功能仅在测试中，还不能广泛使用实践」。三个区块：

| 区块           | 内容                                                                                              |
| ------------ | ----------------------------------------------------------------------------------------------- |
| AI 提供商       | 「导入 JSON 配置」「添加 AI 提供商」。新增 / 编辑弹窗字段：显示名称、提供商名称、模型名称、API Key、Base URL，按钮「测试连接」「取消」「保存」           |
| AI 提示词       | 「添加提示词」。弹窗字段：提示词名称、提示词内容、是否启用                                                                   |
| AI Skills 管理 | 「添加技能」。弹窗字段：技能名称、提示词内容、应用场景（可多选：AI 对话 / 编程控制台 / 任务辅助 / 写作助手 / 习题解析 / 作品点评 / 量规生成 / 学生测验评估）、是否启用 |

**[aichatlog.aspx](../../teacher/aichatlog.aspx)（「学生 AI 对话审查」）**：查看学生与 AI 助手的对话（**每天每人一条，自动累积**）并人工审核。

1. 「筛选」：日期、学号、内容关键字、勾选「仅看违规」（只列越界分 > 0 的记录）；点「查询」。日期留空则显示全部。
2. 批量操作：「**断开选中学生（主动断开）**」（确认框「确定断开所选学生的 AI 对话？断开后学生无法继续提问，需手动恢复。」）、「**恢复选中学生**」。
3. 列表列：选择、日期、年级、班级、学号、姓名、消息数、越界分、管控状态（正常 / 已提醒 / 已断开）、操作（「查看对话」）。
4. 点「查看对话」在下方「对话详情（人工审核）」区展示当天完整对话与自动判定事件。
5. 右上角「自动判定规则设置」→ [aichatguard.aspx](../../teacher/aichatguard.aspx)。
6. 本页**无导出功能**，属当前版本的实际行为。

**[aichatguard.aspx](../../teacher/aichatguard.aspx)（「AI 对话管控规则」）**：规则保存在 `App_Data/aichat_guard.json`，保存后立即生效。

- 「开关」：「启用管控（勾选后自动判定并记录；取消后仅关闭自动判定）」、「自动提醒/断开（取消后只记录风险不改变状态）」。
- 「敏感词黑名单与学习白名单」：每词一行；命中黑名单扣分，提问含白名单词（怎么 / 为什么 / 解释…）视为正常学习提问不扣分。
- 「阈值与分数」：无效短消息长度、刷屏时间窗、时间窗内消息上限、连续相同消息上限，以及敏感词 / 刷屏 / 重复 / 乱输入扣分、提醒触发分、断开触发分（已提醒后）。判定流程：含白名单词 → 正常；否则累计各项分，达「提醒触发分」先提醒（仍回答），已提醒后再达「断开触发分」即断开。
- 「文案与自动恢复」：首次提醒文案、断开提示文案、自动恢复天数。
- 右上角「返回对话审查」回到 [aichatlog.aspx](../../teacher/aichatlog.aspx)。

### 三、注意事项

- **资源的发布与共享是两个开关**：「状态 → 切换状态」改的是发布 / 隐藏；「是否共享」改的是其他教师能否看到该资源（未勾选仅本教师可见）。
- **删除资源不可恢复**：[softdel.aspx](../../teacher/softdel.aspx) 点「确定」即删除，且**没有二次确认框**；有资源在用的分类无法删除。
- **免学分下载**只影响学生是否扣学分，不影响资源本身的评分方式与学分要求。
- **自学作品评价的等级即评分**：[softnomic.aspx](../../teacher/softnomic.aspx) 选定等级会立即保存并跳到下一位，评语留空将按等级自动填入默认评语，请注意核对。
- **知识库按课加载**：注入方式 `rag` 省 token、`whole` 更全但更耗；每行可单独覆盖，整本教材不会被整包喂给模型。
- **聊天记录与禁言存在内存中**：重启网站进程即清空，禁言失效；「清空全部记录」影响**所有班级、所有小组**。
- **AI 相关功能仍在测试中**（[aiconfig.aspx](../../teacher/aiconfig.aspx) 已标注）；「AI 对话审查」的人工「断开」需手动恢复。

### 四、常见问题

| 现象                     | 可能原因                                    | 处理                                                              |
| ---------------------- | --------------------------------------- | --------------------------------------------------------------- |
| 学生看不到某资源               | 资源处于隐藏状态                                | 在列表「状态」列点「切换状态」发布                                               |
| 其他教师看不到我建的资源           | 新增 / 编辑时未勾选「是否共享」                       | 编辑资源并勾选「是否共享」                                                   |
| 想删资源分类却提示无法删除          | 该类别下还有资源                                | 先把该类别下资源改到其它分类或删除，再删分类                                          |
| 学生自学作品在 softnomic 里找不到 | 资源属性不是「教程 / 微课 / 课程」，或未选对资源分类 / 标题      | 确认资源属性，并在筛选处选对分类与标题                                             |
| 课堂上学生收不到聊天             | 聊天服务器未启动                                | 在 chatmanage 点「启动服务器」                                           |
| 重启网站后学生不再被禁言           | 禁言状态存在内存中                               | 重启后需重新「禁言」                                                      |
| 学生 AI 对话打不开却被提示需恢复     | 被自动判定或教师手动「断开」                          | 在 [aichatlog.aspx](../../teacher/aichatlog.aspx) 勾选该学生点「恢复选中学生」 |
| 网盘存档页打不开 / 请重新登录       | 未带 `wgrade` / `wclass` 参数，或教师 Cookie 失效 | 从上课页顶部网盘图标进入；必要时重新登录                                            |

### 五、本章页面

| 页面                                                               | 作用                                  |
| ---------------------------------------------------------------- | ----------------------------------- |
| `teacher/soft.aspx`                                              | 资源管理列表（分类筛选、发布 / 隐藏、学分显示、进入详情 / 删除） |
| `teacher/softadd.aspx`、`softedit.aspx`、`softdel.aspx`            | 资源新增 / 编辑 / 删除                      |
| `teacher/softcategory.aspx`                                      | 资源分类设置（添加、编辑、上下排序、删除）               |
| `teacher/softview.aspx`                                          | 资源详情（信息条 + 正文 + 点击下载）               |
| `teacher/softnomic.aspx`                                         | 自学作品评价（轮播、评分、评语、删除）                 |
| `teacher/kbmanage.aspx`                                          | 教材知识库管理（zip / md 上传、注入方式、册目录）       |
| `teacher/shareview.aspx`、`sharegview.aspx`                       | 学生网盘 / 小组网盘存档查看                     |
| `teacher/topicadd.aspx`、`topicedit.aspx`、`topicshow.aspx`        | 讨论话题新增 / 编辑 / 展示                    |
| `teacher/circleshow.aspx`、`circlegroups.aspx`、`circlegroup.aspx` | 个人作品展播、小组作品展播                       |
| `teacher/chatmanage.aspx`                                        | 课堂聊天服务器管理（启停、日志、聊天记录、禁言、敏感词）        |
| `teacher/aiconfig.aspx`                                          | AI 配置中心（提供商 / 提示词 / Skills）         |
| `teacher/aichatlog.aspx`                                         | 学生 AI 对话审查（筛选、断开 / 恢复、查看对话）         |
| `teacher/aichatguard.aspx`                                       | AI 对话管控规则设置                         |

## 第 8 章 数据分析与评价

**解决什么**：把课堂表现、学习进度、学期成绩与荣誉集中起来查看和维护；本章还包含**量规（评价量表）**的维护，它正是第 3 章学习活动 / 作品评价里「评价标准」下拉所引用的那一套数据。

**入口**：多数页面从左侧菜单「管理」→ [teachermanage.aspx](../../teacher/teachermanage.aspx) 的「学生工具 / 教学管理」进入；「学习进度」从上课页顶部进入；「量规」从左侧菜单进来。

### 8.1 学习进度（learnrate.aspx）

[learnrate.aspx](../../teacher/learnrate.aspx)（标题「学习进度」，副标题「按学案项目查看班级学习节奏，颜色越深表示用时越长。」；**浏览器标题为“X年级Y班”**）：

- **入口**：上课页（[start.aspx](../../teacher/start.aspx)）顶部「学习进度」链接，新窗口打开，地址为 `learnrate.aspx?wgrade=&wclass=&wcid=`（随当前班级与学案）。
- 顶部下拉可切换本班**本学期**的其它学案（默认选中进入时带过来的 `wcid`）。
- **「班级进度热力表」**：行=学生（首列学号、次列姓名），列=当前学案**已发布**的各栏目（按项目标题），单元格=该学生在该项目上的**停留时长**（秒）。

| 单元格颜色 | 取值口径             |
| ----- | ---------------- |
| 浅绿    | 停留 < 300 秒（完成较快） |
| 常规绿   | 300–600 秒        |
| 深绿    | > 600 秒（停留更久）    |

- **表头底色**由「平均停留时长 + 完成人数占比」综合出的热度渐变得出（浅绿→黄→红，越红越慢/越少人完成），鼠标悬停表头显示「平均停留：X分YY秒，完成 n/N 人」。
- 按钮「**刷新数据**」重新统计；底部显示「最近刷新：HH:mm:ss，耗时 N 毫秒」。

> **统计口径**：单元格数值为该学生在该学案项目上的**停留时长**（取自作品记录 `Kseconds`，缺省时按 `Ktime` 分钟×60 换算，并逐项相减去掉上一项的累计值）。按当前口语化描述：**颜色越深表示用时越长**。

### 8.2 学生统计中心（studentstats.aspx）

[studentstats.aspx](../../teacher/studentstats.aspx)（「学生统计中心」，副标题「查看当前上课班级在指定学期与课程下的签到、作业、表现分和综合得分等统计结果。」）：

- **入口**：左侧「管理」→ [teachermanage.aspx](../../teacher/teachermanage.aspx)「学生工具」→「**学习统计**」。
- **必须先进入上课状态**：没有正在上课的班级时，页面显示「当前没有正在上课的班级，请先在“开始上课”页面选择班级开始上课。」并隐藏其余内容。
- 顶部工具栏：年级 / 班级下拉（默认当前上课班级）、按钮「**返回**」（→ [teachermanage.aspx](../../teacher/teachermanage.aspx)）。
- 筛选：**学期**下拉（`本期(N期)` / `1期(9月-2月)` / `2期(2月-8月)` / `全部`）、**课程**下拉（`全部课程` + 本年级本学期学案列表）。
- 概览卡六项：**学生总数、签到总次数、作业提交总数、平均综合分、加分总次数、扣分总次数**。
- **「学生详细统计」表**列：序号、学号、姓名、座位、应到、签到、作业数、作业分、作品分、测验分、加分次数、扣分次数、加分分数、扣分分数、表现分、加分原因、扣分原因、综合分；每页 30 条。

> **统计口径**：以签到记录（Signin）为基础——**签到次数**=该学期 `Qattitude ≥ 0` 的记录数；**加分次数**=`Qattitude > 0`、**扣分次数**=`Qattitude < 0`；**加分/扣分分数**=对应正/负分值之和；**加分/扣分原因**=对应记录的备注（用「；」拼接）。**作业数/作业分**来自作品表（选「全部课程」时不限学案，选具体课程时按该学案过滤）。**作品分**=`Sscore`、**测验分**=`Squiz`、**表现分**=`Sattitude`、**综合分**=`Stenscore`；**平均综合分**=综合分大于 0 的学生平均值（保留 1 位）。
> 另注意：学期选「**全部**」时传给查询的学期值为 0，签到数据按 `Qterm=0` 过滤，**因此通常取不到签到记录**（当前版本即按 0 处理，并非跨学期汇总）。

### 8.3 期末成绩评定（termview.aspx）

[termview.aspx](../../teacher/termview.aspx)（「期末成绩评定」，副标题「按入学年度、年级、班级和学期筛选期末成绩，并支持浏览与导出 Excel。」）：

- **入口**：从「学期总评中心」（[termscores.aspx](../../teacher/termscores.aspx)）点「**学期查询**」进入（[pingjia/pingjia.aspx](../../pingjia/pingjia.aspx) 也会跳到这里）。
- 筛选：**入学年度 / 年级 / 班级 / 学期**（第一学期 / 第二学期）；按钮「**导出 Excel**」「**成绩浏览**」「**返回查询**」（→ [termscores.aspx](../../teacher/termscores.aspx)）。
- **「成绩列表」**列：编号、学号、年级、班级、姓名、作品、小组、讨论、表单、调查、网页、拼音、英语、中文、表现、总分、评定；每页 25 条；点姓名进 [studentwork.aspx](../../teacher/studentwork.aspx)`?snum=&sgrade=&sterm=`。
- 数据取自学期统计表（TermTotal），即由 8.4「期末总评」生成的**学期存档成绩**。

> **学期切换对学生数据的影响见第 9 章。**

### 8.4 学期总评中心（termscores.aspx）

[termscores.aspx](../../teacher/termscores.aspx)（「学期总评中心」，副标题「集中完成学期成绩折算、自动评价、归档导出与班级总评查看，支持按班级快速切换。」；顶部显示「当前学期 第N学期」）：

- **入口**：当前版本**未发现独立的菜单入口**，一般从 [termview.aspx](../../teacher/termview.aspx) 点「返回查询」进入（属当前版本的实际状态）。
- 「**班级与总评操作**」：先选**年级 / 班级**，再执行下列按钮：

| 按钮       | 作用（含提示原文）                                                                           |
| -------- | ----------------------------------------------------------------------------------- |
| 未评设置 C   | 所教班级**未评作品全部设为 C 即 6 分**（ToolTip：「所教班级未评作品全部设置为 C，即分值 6」）；完成后提示「所教班级未评作品已经被评为C即6分！」 |
| 总分折算     | 先统计各项分数再折算总分（ToolTip：「先统计总分，再得出折算总分」）；完成后提示「统计用时：N毫秒」                               |
| 期末总评     | 自动评定等级并**生成本学期成绩存档**；完成后提示「自动评价用时：N毫秒，本学期成绩自动存档成功！」                                 |
| 导出 Excel | 将学生期末成绩导出为 Excel（ToolTip：「将学生期末成绩以 Excel 表格导出」）                                     |
| 学期查询     | 进入 [termview.aspx](../../teacher/termview.aspx)                                     |
| 返回作品页    | 回到 [works.aspx](../../teacher/works.aspx)                                           |

- 「**总分折算比重**」卡片（各项权重，点击「总分折算」时按此计算）：

| 维度                     | 可选项                        | 默认      |
| ---------------------- | -------------------------- | ------- |
| 作品 + 小组 + 讨论 + 表单 + 测评 | 0–100（步长 10）               | **100** |
| 测验                     | 0–100（步长 10）               | **50**  |
| 打字成绩                   | 0 / 10 / 20 / 30 / 40 / 50 | 0       |
| 课堂表现                   | 0 / 10 / 20 / 30 / 40 / 50 | 0       |
| 表单测评                   | 0 / 10 / 20 / 30 / 40 / 50 | 0       |
| 签到情况                   | 0 / 10 / 20 / 30 / 40 / 50 | 0       |

- **「班级学期成绩表」**列：序号、学号、班级、姓名、作品、小组、讨论、表单、测验、拼音、英语、中文、测评、表现、总分、评定、等级；点姓名进 [studentwork.aspx](../../teacher/studentwork.aspx)`?snum=`。

> **统计口径**：每个维度先按上限 100 计（超过 100 按 100），**总分 = Σ(维度分 × 权重 / 100)**。其中「作品组」= 作品+小组+讨论+表单+测评各分之和；「**签到情况**」= 该生本学期签到天数 ÷ 本班最高签到天数 × 100。期末总评按总分把等级写入成绩存档。
> 注意：本页「表单测评」权重下拉在点击「总分折算」时**未被读取**（当前实现的遗漏：折算只取作品组、测验、打字成绩、课堂表现、签到情况五项权重）；需要更细的维度开关（阅读、互评、自主、H5、网页、检测、游戏等）请用 [pingjia/pingjia.aspx](../../pingjia/pingjia.aspx)。

### 8.5 评分项设置（scoresettings.aspx）

[scoresettings.aspx](../../teacher/scoresettings.aspx)（**浏览器标题「评分项设置」**）：

- **入口**：左侧「管理」→ [teachermanage.aspx](../../teacher/teachermanage.aspx)「教学管理」→「**评分设置**」。
- **本页管理的是「加分 / 扣分项清单」**（供签到、课堂表现加减分时选用），**不是学期成绩的权重**——成绩权重在 8.4 学期总评中心。配置保存在站点配置里，全站生效。
- 「**当前评分项列表**」：绿色标签为加分项（`名称 +分值`）、红色标签为扣分项（`名称 -分值`）。若站点尚未配置，会自动写入一份默认项：

| 默认加分项 | 分值  | 默认扣分项 | 分值  |
| ----- | --- | ----- | --- |
| 卫生优秀  | 20  | 凳子未放  | 20  |
| 纪律良好  | 10  | 乱扔垃圾  | 50  |
| 积极表现  | 15  | 乱动电脑  | 50  |
| 主动提问  | 15  | 迟到早退  | 30  |
| 作业优秀  | 25  | 上课说话  | 15  |
| 帮助同学  | 10  | 扰乱课堂  | 40  |

- 「**添加评分项**」：类型（加分 / 扣分）、名称、分值（1–100）→ 点「添加评分项」。提示原文：未填名称/分值「请填写名称和分值」（前端）、「请填写完整的评分项信息！」；分值非法「请输入有效的分值（1-100）！」；成功「评分项添加成功！」。
- 「**修改评分项**」：类型、原名称、新名称、新分值 → 点「修改评分项」。提示原文：「请输入原名称」（前端）、「请至少修改一项（名称或分值）」（前端）、「未找到该评分项！」、「请输入有效的分值！」；成功「评分项修改成功！」。
- 「**删除评分项**」：类型、名称 → 点「删除评分项」。确认框原文「确定要删除该评分项吗？」，未填提示「请输入要删除的名称」，成功「评分项删除成功！」。
- 页顶有「← 返回上一页」链接。

### 8.6 课堂态度评价（attitude.aspx）

[attitude.aspx](../../teacher/attitude.aspx)（**浏览器标题「课堂评分」**，页内标题「课堂评分」，副标题「对 X 同学进行评价」）：

- **入口**：在上课页（已进入上课状态且已选当前学案）**点击已签到学生的姓名**，以弹窗形式打开（`attitude.aspx?qid=&qname=&qattitude=&qcid=`）。
- **评分**：下拉为 `5 / 4 / 3 / 2 / 1 / 0 / -1 ~ -5`。
- **快捷评语**（单选，选中会同步上方评分）：乐于助人(+2)、表现优秀(+1)、有开小差(-1)、乱扔垃圾(-2)、上课迟到(-3)、损坏公物(-4)。
- **自定义评语**框（ToolTip：「填写好自定义评语后，请手动选择评分！」）；按钮「**确定**」。
- **保存规则**：评分为 **0 时不保存**；评语取「快捷评语文本」；若同时填了自定义评语，则合成为「快捷评语...自定义评语」。成功后提示「对X学习表现评价成功！」，并刷新上课页该学生卡片。
- 异常提示原文：「该页面被您修改过，评分值请用数字！<br/>（采用英语输入法数字）」。

### 8.7 小组评价（attitudegroup.aspx）

[attitudegroup.aspx](../../teacher/attitudegroup.aspx)（**浏览器标题「小组评价」**，副标题「对 X 同学填写小组评语与评分」）：

- **入口**：在上课页**点击组长卡片上的图标**，以弹窗形式打开（`attitudegroup.aspx?sg=&ld=&qd=&qcid=`）。
- **评分**：下拉为 `10 / 9 / 8 / 7 / 6 / 5(默认) / 4 / 3 / 2 / 1 / -1 ~ -5`。
- **小组评语**框（ToolTip：「填写好评语后，请选择评分！」）；按钮「**确定**」。
- **保存规则**：**评语需多于 2 个字**才会保存；成功后提示「成功评价小组表现，当前小组共有N位同学！」，评语与组评分写入该组成员。
- 异常提示原文同 8.6。

###

### 8.8 量规与量规项（gauge.aspx / gaugeitem.aspx）

> **与第 3 章的关联**：[missionadd.aspx](../../teacher/missionadd.aspx) / [missionedit.aspx](../../teacher/missionedit.aspx) 中的「**评价标准**」下拉、以及各「××show.aspx」预览页的「评价标准」链接（`gaugeitem.aspx?gid=`），引用的就是这里维护的量规。**入口**：左侧菜单「量规」→ [gauge.aspx](../../teacher/gauge.aspx)。

**[gauge.aspx](../../teacher/gauge.aspx)（「自定义量化评价标准」，副标题「创建和管理作品互评的量化指标库，支持多种作品类型的评价维度配置」）**：

- 「**量规列表**」列：序号、分类、**标题**（点击进入 [gaugeitem.aspx](../../teacher/gaugeitem.aspx)`?gid=` 编辑具体评价项）、使用次数、日期、操作（✖ 删除）。
- 删除量规会弹出确认框「您确定要删除该评价量规吗?」；若该量规**已有内容项**，会提示「请先删除该评价标准下的内容项！」。页面提示「**评价标准一旦被使用后，将无法删除，请慎重填写！**」。
- 「**添加量规**」：选「作品类型」（取自站点的作品类型列表）、填「量规标题」（占位「例如：Scratch游戏作品互评表」）→ 点「**添加量规**」；创建后会**调用 AI 自动生成评价项**，期间显示「正在生成量规」加载层（1 正在创建量规记录 / 2 正在调用 AI 生成评价项 / 3 正在写入量规项并准备跳转），完成后跳转到量规项页。标题为空提示「请输入自定义评价标准的标题！」；创建失败提示「量规创建失败，请稍后重试！」。
- 页面提示：「当活动中未指定互评评价标准时，系统将自动选取相应作品类型中的第一条评价标准。」

**[gaugeitem.aspx](../../teacher/gaugeitem.aspx)（「量规项管理」，副标题「维护当前量规的评价描述、分值和排序，也可以通过 AI 快速补充或重新生成量规项。」）**：

- 顶部显示**当前量规**标题与「当前 AI Provider：…」。
- 「**AI 辅助与量规说明**」：按钮「**追加AI生成**」（保留现有项再补）与「**重新用AI生成一次**」（清空后整套重来）；生成后显示结果提示（「AI 已为当前量规生成评价项」或「已创建量规，并套用默认推荐模板」）与条目预览。
- 「**量规项列表**」列：序号、评价描述、分值、编辑（行内「编辑 / 保存 / 取消」）、删除；删除确认框「您确定要删除该评价描述吗?」。
- 「**添加量规项**」：**评价描述**、**分值**（`1 / 2 / 3 / 4 / 5 / -1 ~ -5`，默认 2）、**顺序**（`1 ~ 12`，默认自动取为当前项数+1）→ 点「**添加量规项**」；点「**返回列表**」回到 [gauge.aspx](../../teacher/gauge.aspx)。评价描述为空提示「请输入评价描述！」；行内编辑分值非数字提示「分值请输入数字！」。

### 三、注意事项

- **先上课再看统计**：[studentstats.aspx](../../teacher/studentstats.aspx) 依赖「当前正在上课的班级」，未进入上课状态时只显示空态提示。
- **「评分设置」不是成绩权重**：8.5 的 [scoresettings.aspx](../../teacher/scoresettings.aspx) 管理的是**加分 / 扣分项清单**；成绩折算权重在 8.4 的 [termscores.aspx](../../teacher/termscores.aspx)。
- **折算前先核对权重**：「未评设置 C」会把所教班级**未评作品一律设为 6 分**，「总分折算」「期末总评」会覆盖现行总分与学期存档，操作后不易回退，建议先确认班级与权重。
- **学期切换对学生数据的影响见第 9 章。**
- **量规被引用后不能删除**：删除量规前必须先删光它的量规项。

### 四、常见问题

| 现象            | 可能原因                        | 处理                                                                   |
| ------------- | --------------------------- | -------------------------------------------------------------------- |
| 学生统计页只有一句空态提示 | 未进入上课状态                     | 先到「上课」页选班上课，再打开该页                                                    |
| 学习进度表整列为空     | 该学案栏目无学生停留记录，或学案未发布对应栏目     | 确认学案栏目已发布并有学生进入过                                                     |
| 学期成绩「测验」列无数据  | 该班本学期无测验成绩（需先在「总分折算」前采集测验分） | 确认测验活动已产生成绩并执行「总分折算」                                                 |
| 折算后总分与预期不符    | 权重下拉与「未评设置 C」改变了原始分         | 核对 8.4 权重与作品评分，必要时重新折算                                               |
| 学生看不到荣誉榜内容    | 教师显示范围与学生年级 / 班级不匹配，或尚无评定数据 | 调整显示范围；学生端首次进入会自动评定                                                  |
| 量规删不掉         | 该量规已被活动 / 作品引用              | 保留量规，或先解除引用                                                          |
| 添加量规后没有评价项    | AI 生成失败 / 未配置 AI            | 到 [aiconfig.aspx](../../teacher/aiconfig.aspx) 配置 AI，或在量规项页手动「添加量规项」 |

### 五、本章页面

| 页面                              | 作用                              |
| ------------------------------- | ------------------------------- |
| `teacher/learnrate.aspx`        | 学习进度热力表（按学案项目的停留时长与完成情况）        |
| `teacher/studentstats.aspx`     | 学生统计中心（签到、作业、加减分、综合分明细）         |
| `teacher/termscores.aspx`       | 学期总评中心（未评设置、总分折算、期末总评、导出、成绩表）   |
| `teacher/termview.aspx`         | 期末成绩评定（按学年 / 年级 / 班级 / 学期查询与导出） |
| `teacher/scoresettings.aspx`    | 评分项设置（加分 / 扣分项清单维护）             |
| `teacher/attitude.aspx`         | 课堂评分（学生个人表现评价弹窗）                |
| `teacher/attitudegroup.aspx`    | 小组评价（小组评语与评分弹窗）                 |
| `teacher/honorboardmanage.aspx` | 荣誉榜设置（显示范围：全校 / 年级 / 班级）        |
| `teacher/gauge.aspx`            | 自定义量化评价标准（量规列表与 AI 新建量规）        |
| `teacher/gaugeitem.aspx`        | 量规项管理（评价描述、分值、排序，AI 追加 / 重生成）   |

## 第 9 章 班级与学生管理

**解决什么**：维护班级学生名册——筛选查看、新增 / 编辑 / 删除学生，维护学号与机号（机房座位），初始化与重置密码，分组与资料权限设置，并在学期 / 学年切换时妥善处理学生数据。

**入口**：左侧菜单「管理」→ [teachermanage.aspx](../../teacher/teachermanage.aspx)（标题「课堂管理中心」，副标题「汇总学生管理、教学巡检与机房系统工具入口，方便教师在课堂前、中、后快速切换常用管理功能。」）。学生名册直接在「课堂管理中心」内展开操作；[student.aspx](../../teacher/student.aspx) 访问时会自动跳转到该页。

> 本页（课堂管理中心）的**逐项操作说明**见单页 [课堂管理中心（教师）](teacher-manage.md)；本章侧重名册维护的全流程与周边子页面。

### 9.1 课堂管理中心的入口分组（teachermanage.aspx）

页面顶部为渐变标题区「课堂管理中心」，下方按四组卡片汇总教师端管理入口：

| 分组              | 入口                                                                                                                                                                                                                                      | 一句话作用                                                                                                              |
| --------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------ |
| 学生名册与权限（Roster） | 「展开名册」按钮                                                                                                                                                                                                                                | 展开本页**内嵌的学生名册**，进行浏览、密码、分组与资料权限设置（见 9.2）                                                                           |
| 学生工具（Student）   | [表现评价](../../teacher/signinmanage.aspx) / [学习统计](../../teacher/studentstats.aspx) / [期末总评](../../pingjia/pingjia.aspx) / [荣誉榜设置](../../teacher/honorboardmanage.aspx)                                                                   | 批量加减分（第 1 章 1.6）；学生统计中心（第 8 章 8.2）；进入 [pingjia/pingjia.aspx](../../pingjia/pingjia.aspx) 综合评价模块；荣誉榜显示范围（第 8 章 8.8） |
| 教学管理（Teaching）  | [登记查看](../../teacher/skdjshow.aspx) / [签到查看](../../teacher/signin.aspx) / [课前检查](../../teacher/check.aspx) / [课表管理](../../kcb/CourseSchedule.aspx) / [评分设置](../../teacher/scoresettings.aspx) / [聊天服务管理](../../teacher/chatmanage.aspx) | 上课登记记录；签到记录（第 1 章 1.5）；课前检查；机房课表维护；加分 / 扣分项清单（第 8 章 8.5）；WebSocket 聊天服务器（第 7 章 7.10）                               |
| 系统管理（System）    | [机器名 IP 对应表](../../teacher/computers.aspx) / [极域班级模型](../../teacher/mythware.aspx)                                                                                                                                                      | 计算机名与 IP 对应关系；极域广播模型数据维护                                                                                           |

> 「学生名册与权限」默认**收起**，点「展开名册」展开（展开状态记在浏览器 `localStorage`）；带 `?sgrade=&sclass=` 参数进入时自动展开。

### 9.2 学生名册（teachermanage.aspx 内嵌）

展开「学生名册与权限」后：

- **筛选**：顶部「年级」「班级」两个下拉（切换即刷新名册，并记入 Session）。右侧显示「学生总数N位」与「+ 添加学生」按钮（带班级参数以弹窗打开 [studentadd.aspx](../../teacher/studentadd.aspx)`?sgrade=&sclass=&modal=1`，窗口标题「添加学生」）。
- **名册表**列：

| 列                 | 内容与操作                                                                                                                                                      |
| ----------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 序号                | 按当前排序**整体连续编号**（第 2 页从 16 起，跨页递增）；名册每页 **15** 条                                                                                                             |
| 学号                | 学生身份标识                                                                                                                                                     |
| 密码管理              | 以「******」显示，鼠标悬停可见原密码；点「重置」（提示「自动更新密码」，确认框「您确定更新X学号的密码吗?」）后系统随机生成 2 位新密码，并弹出「你的新密码是：XX」                                                                    |
| 年级 / 班级 / 姓名 / 性别 | 基本信息；点**姓名**以弹窗打开学生档案（[studentshow.aspx](../../teacher/studentshow.aspx)）                                                                                  |
| 分组管理              | 「分组」按钮：无小组者点按创建新小组并任组长（确认框「您确定将X学号的同学创建为新小组组长吗?」）；已有小组者点按任组长（「您确定任命X学号的同学为组长吗?」）；已是组长则按钮变「组长」，点按卸任（「您确定撤销X学号的组长任命吗?」）。右侧数字为该生小组号，点按退组（确认框「您确定将X学号的同学退组吗?」） |
| 成绩                | 数字链接，新窗口打开 [studentwork.aspx](../../teacher/studentwork.aspx)`?snum=`（该生作品 / 成绩明细）                                                                         |
| 作品                | 「浏览」链接，新窗口打开 [studentworks.aspx](../../teacher/studentworks.aspx)`?snum=`                                                                                  |
| 表现                | 表现分                                                                                                                                                        |
| 操作                | 「删除」→ [studentdel.aspx](../../teacher/studentdel.aspx)`?sid=&sgrade=&sclass=`（见 9.7）                                                                       |

- **分页**：「第 X / Y 页」与「首页 / 上一页 / 下一页 / 尾页」；无学生时隐藏分页区。
- **数据管理卡**：

| 控件             | 说明                                                                             |
| -------------- | ------------------------------------------------------------------------------ |
| 初始密码 + 「初始化本班」 | 输入框默认 `12345`；点「初始化本班」把本班所有学生密码改为该值（确认框「您确定要将本班学生的个人密码初始化为12345吗？」）            |
| 「转拼音缩写」        | 把仍为初始密码的学生密码改为其姓名拼音缩写                                                          |
| 「导出学生信息」       | 将本班学生基本信息导出 Excel                                                              |
| 「恢复已删学生」       | 进入 [delstudents.aspx](../../teacher/delstudents.aspx)`?sgrade=&sclass=`（见 9.7） |

- **分组与权限设置卡**：

| 控件                       | 说明                                                                                 |
| ------------------------ | ---------------------------------------------------------------------------------- |
| 单组人数上限（`0`–`8`，默认 `6`）   | 修改即保存，供「自动分组」使用                                                                    |
| 「进行分组」                   | 进入 [grouping.aspx](../../teacher/grouping.aspx)`?sgrade=&sclass=`（分组管理，见第 1 章 1.7） |
| 「一键解除分组」                 | 解除本班所有学生分组与组长，完成后提示「解除本班分组共N位同学！」（确认框「您确定要解除本班所有学生的分组及组长吗？」）                       |
| 「允许自行注册」                 | 勾选后允许学生在线注册为本班学员（悬停提示「允许在线注册为本班学员！」/「禁止在线注册为本班学员！」）                                |
| 资料修改权限：班级 / 相片 / 性别 / 姓名 | 勾选后允许学生自行修改对应资料                                                                    |

### 9.3 新增学生（studentadd.aspx）

[studentadd.aspx](../../teacher/studentadd.aspx)`?sgrade=&sclass=&modal=1` 为**弹窗页**（项目约定：`html, body` 背景 `transparent`），标题「新增学生」，副标题「初始密码 12345，成绩与表现默认为 0」。

| 字段                       | 说明                            |
| ------------------------ | ----------------------------- |
| 学号                       | 自动取本班最大学号 +1（并跳过已删除学号的空缺），可修改 |
| 姓名                       | 手动填写                          |
| 入学年份                     | 由年级自动带出，只读                    |
| 性别                       | 男 / 女                         |
| 年级 / 班级                  | 由入口参数带出，只读                    |
| 班主任 / 授课教师 / 学校电话 / 学校地址 | 选填                            |

- 隐藏字段：密码固定 `12345`，表现、成绩固定 `0`。
- 点「添加学生」保存。提示原文：姓名或学号不合法时「姓名、入学年份不能为空！」；学号重复时「该学号已经存在，请重新填写学号！」；成功后关闭弹窗并提示父页刷新。
- **本页不设置座位 / 机号**，座位与机号在 9.5、9.6 单独维护。

### 9.4 学生档案与编辑（studentshow / studentedit）

- [studentshow.aspx](../../teacher/studentshow.aspx)`?sid=`（标题「学生基本信息」，副标题「查看学生个人档案与当前信息，便于核对学生资料。」）：以键值行显示 编号、学号、入学、年级、班级、主任、密码、性别、父母、表现、成绩、电话、地址；点「编辑资料」以弹窗打开编辑页。
- [studentedit.aspx](../../teacher/studentedit.aspx)`?sid=&modal=1`（标题「编辑学生信息」，副标题「维护学生档案信息。学号、入学年份、表现和成绩仍按现有规则保持只读。」）：可改 学号、姓名、班级、班主任、密码、性别、授课教师、学校电话、学校地址；**入学年份、年级、表现、成绩为只读**（悬停提示「密码可修改！」「表现不可修改！」「成绩不可修改！」）。点「保存修改」保存，成功后按钮文字变为「修改成功」并关闭弹窗。

### 9.5 学号修改（studentnumedit.aspx）

[studentnumedit.aspx](../../teacher/studentnumedit.aspx)`?sid=`（标题「学号修改」，页内标题「修改学生学号」）：**单名学生**修改学号（非批量替换）。

1. 页首显示当前学号、学生姓名、年级班级；「新学号」框默认填入当前学号。
2. 页面列出**本班空缺学号**（班级内最小～最大学号之间的空号），最多显示前 10 个，超出显示「… 共 N 个空缺学号」。
3. 点「检查学号」校验：为空提示「请输入新学号！」；与当前相同提示「新学号与当前学号相同，无需修改。」；非数字提示「学号必须为数字！」；已存在提示「该学号已存在，请选择其他学号！」；可用时提示「✓ 学号可用，可以修改。」并启用「确认修改」。
4. 点「确认修改」执行；成功提示「学号修改成功！原学号：X → 新学号：Y」，失败提示「学号修改失败，请重试！」。点「取消」关闭弹窗。

> 页面警示：「修改学号将影响该学生的所有历史记录关联」「新学号不能与现有学号重复」「建议只将转入学生安排到转出学生的空缺学号」。**当前版本未发现本页的界面入口**，只能直接访问网址（属当前版本的实际状态）。

### 9.6 机号修改（studentseatedit.aspx）

[studentseatedit.aspx](../../teacher/studentseatedit.aspx)`?sid=`（标题「机号修改」，页内标题「修改学生机号」）：修改学生**机号（机房座位）**。

1. 页首显示当前机号（临时机号带「(临时)」后缀，无则显示「未设置」）、学生姓名、学号、年级班级。
2. 选择修改方式（单选）：**永久修改（保存到数据库）**（默认）／**临时换机（1小时后自动失效）**。
3. 填「新机号」（必须为数字），点「确认修改」。
   - 永久修改成功：「机号修改成功！原机号：X → 新机号：Y」；
   - 临时换机成功：「临时换机成功！原机号：X → 临时机号：Y（1小时后自动失效）」；
   - 校验提示：「请输入新机号！」「新机号与当前机号相同，无需修改。」「机号修改失败，请重试！」「临时换机失败，请重试！」。
4. 点「取消」关闭弹窗；页面提示「请确保新机号在机房座位范围内」。

> **当前版本未发现本页的界面入口**，只能直接访问网址（属当前版本的实际状态）。座位编排另有 [seatmanage.aspx](../../teacher/seatmanage.aspx)（见第 1 章 1.8）。

### 9.7 删除与恢复学生（studentdel / delstudents）

**[studentdel.aspx](../../teacher/studentdel.aspx)`?sid=&sgrade=&sclass=`（标题「删除学生」）**：副标题「请确认是否删除当前学生档案，删除后该学生将从当前学生列表中移除。」，显示待删「学生姓名」，按钮「确定」「返回列表」。

- 点「确定」：先把该生记入**已删除学生表**（便于日后恢复），再从学生表删除并返回名册。**本页无二次确认框**，点即删除。
- **删除只移除学生档案与名册记录，不会连带删除其作品等数据**——这也是「永久删除」时系统专门提醒不要复用学号的原因（见下）。
- **当前版本只有单个删除**：在名册中逐行点「删除」进入本页；**没有批量删除学生**。

**[delstudents.aspx](../../teacher/delstudents.aspx)`?sgrade=&sclass=`（标题「X年级Y班 已删除学生」）**：副标题「可恢复已删除学生到学生表中，恢复后的个人密码默认为 12345。」。

- 列表列：序号、学号、姓名、入学年度、年级、班级、性别、班主任、父母、联系电话、操作。
- 「恢复」：确认框「您确定要恢复X同学账号吗?」，恢复后密码回到 `12345`、表现与成绩为 0，并把作品等关联数据重新挂到新学号上。
- 「永久删除」：确认框「您确定要永久删除X同学账号吗?」，删后弹出「永久删除该学生账号后，请不要重用这个学生学号以防作品等数据关联。因为作品等关联学号并未作删除！」。
- 底部「返回列表」回到名册。

### 9.8 学期 / 学年切换对学生数据的影响

- **[termview.aspx](../../teacher/termview.aspx)（期末成绩评定，详见第 8 章 8.3）**：本页按「入学年度 / 年级 / 班级 / **学期（第一学期 / 第二学期）**」筛选并导出**期末成绩存档**。**切换学期只改变查看的成绩范围，不会改变学生名册**；「本期成绩与导出见第 8 章 8.3」。
- **学年升班**：真正的「升学期 / 升学年」由**管理员**在 [manager/upgrade.aspx](../../manager/upgrade.aspx)（标题「学年升班」，副标题「将全体学生年级升一年，并清理已毕业班级」）执行：
  1. 学生表**所有年级升一年**，并删除班级表中不存在班级的学生（毕业班随之清理）；
  2. 签到表同步删除学生表中已不存在的记录；
  3. 清除班级选择、把所有已发布学案收回为未发布状态；
  4. 完成后提示「请给任课老师重新选择新学期任教班级!」。
- 页面注意事项原文：**「请学年升班后再新生导入！」**；班级列表须为全校完整班级列表以防误删；处理前先备份数据库。**同一轮只允许执行一次**——已执行则按钮禁用并提示「您已经执行过学年升级操作了，注意请不要重复操作！」。

> 「学年升班」为管理员功能，**仅管理员可见**；教师端只受影响（学生年级变化后需重新选班、学案已被收回）。

### 9.9 批量导入学生名单（教师端无入口）

- **教师端没有批量导入学生的入口**：[teachermanage.aspx](../../teacher/teachermanage.aspx) 只提供「+ 添加学生」（单个新增，见 9.3）；[student.aspx](../../teacher/student.aspx) 直接跳转到课堂管理中心，也不含导入功能。
- 批量导入由**管理员**在 [manager/studentimport.aspx](../../manager/studentimport.aspx)（标题「新生导入」，副标题「通过 Excel 批量导入学生信息。建议先下载模板，检查学号与班级字段，再执行导入。」）完成：
  1. 上传 **.xls** Excel（可勾选「密码转换为姓名拼音缩写」）→ 点「上传 Excel」先导入临时学生表；
  2. 预检查通过后点「导入数据」正式导入平台。
- **Excel 必填字段**：学号、入学年度、年级、班级、姓名、密码、性别；其中**入学年度、年级、班级必须为数字，学号必须为数字且尽量不超过 12 位**。可下载模板「学生信息Excel模板」（`说明必读/学生导入模板.xls`）。
- 系统自动检测重复：与平台已存在学号重复时提示「跟原平台的学号有重复，导入失败！请查看下面平台学号重复的列表.」，并列出重复清单；表内重复超过 20 条则不再展示清单。可点「清除最近导入数据」清除本次临时数据后重试。
- **导入前请先完成「学年升班」**（见 9.8）。

> 本页**仅管理员可见**。

### 三、注意事项

- **学号与机号（座位）是两回事**：**学号**（`Snum`）是学生身份标识，在 9.3 新增时自动生成、在 9.5 可单独修改，且关联作品、签到等全部历史数据；**机号 / 座位**是机房物理位置，在 9.6 单独维护，可「永久修改」或「临时换机（1 小时失效）」，还可用 [seatmanage.aspx](../../teacher/seatmanage.aspx) 按学号批量编排（第 1 章 1.8）。二者**不是一一对应**：换机不影响学号与历史记录。
- **删除学生不删作品**：无论「删除」还是「永久删除」，作品等关联数据都不随之删除，因此**不要复用被删学生的学号**，以免数据串号。
- **初始化本班密码会覆盖全班**：「初始化本班」会把本班所有学生密码改为指定值，操作前请确认。
- **修改学号影响历史关联**：学号是作品、签到等数据的关联键，改成已存在学号会被拒绝。
- **学年升班只允许执行一次**：由管理员执行，会升年级、清毕业班、收回学案；执行或跨年级使用前请先备份、核对班级列表，并遵循「学年升班后再新生导入」。
- **教师端无法批量导入**：名单批量导入只在管理员端，教师端仅支持单个新增。
- [studentnumedit.aspx](../../teacher/studentnumedit.aspx)、[studentseatedit.aspx](../../teacher/studentseatedit.aspx) 当前未发现界面入口，只能直接访问网址。

### 四、常见问题

| 现象                          | 可能原因                 | 处理                                                                      |
| --------------------------- | -------------------- | ----------------------------------------------------------------------- |
| 打开 student.aspx 却跳到「课堂管理中心」 | 该页仅为跳转页，名册已内嵌在课堂管理中心 | 在「管理」页展开「学生名册与权限」操作                                                     |
| 「+ 添加学生」点了没反应               | 未选好年级 / 班级           | 先选择年级与班级，再点添加                                                           |
| 新增学生提示「该学号已经存在」             | 学号与现有（含已删除学号）冲突      | 换一个未使用的学号，或先在 9.7 恢复 / 清理                                               |
| 改学号提示「该学号已存在」               | 新学号被占用               | 从页面列出的「空缺学号」中选一个                                                        |
| 学生换机后机号又变回去                 | 用的是「临时换机」（1 小时后失效）   | 需要长期生效请选「永久修改」                                                          |
| 删除学生后想找回                    | 已删除学生可恢复             | 在名册点「恢复已删学生」，用「恢复」找回（密码回 12345）                                         |
| 想批量导入整班名单                   | 教师端无导入入口             | 请管理员在 [studentimport.aspx](../../manager/studentimport.aspx) 用 Excel 导入 |
| 导入 Excel 失败提示学号重复           | Excel 内部或平台已有重复学号    | 按重复列表修正 Excel，或清除最近导入数据后重试                                              |
| 升班后学生 / 学案异常                | 未先核对班级列表就升班          | 升班前备份、核对全校班级列表；升班后重新选班并重新发布学案                                           |

### 五、本章页面

| 页面                             | 作用                                         |
| ------------------------------ | ------------------------------------------ |
| `teacher/teachermanage.aspx`   | 课堂管理中心：入口汇总 + 内嵌学生名册（筛选、增删、密码、分组、权限、导出、恢复） |
| `teacher/student.aspx`         | 跳转页，自动重定向到 teachermanage.aspx              |
| `teacher/studentadd.aspx`      | 新增学生弹窗（学号自动生成、密码 12345）                    |
| `teacher/studentshow.aspx`     | 学生基本信息（档案查看，可进编辑）                          |
| `teacher/studentedit.aspx`     | 学生信息编辑（学号、班级、密码、联系方式等）                     |
| `teacher/studentnumedit.aspx`  | 学号修改（单名学生，空缺学号提示）                          |
| `teacher/studentseatedit.aspx` | 机号修改（永久 / 临时换机）                            |
| `teacher/studentdel.aspx`      | 删除学生（单个，无二次确认，记入已删除表）                      |
| `teacher/delstudents.aspx`     | 已删除学生：恢复或永久删除                              |
| `teacher/termview.aspx`        | 期末成绩评定（按学期查看 / 导出，详见第 8 章）                 |
| `manager/upgrade.aspx`         | 学年升班（仅管理员，年级升一年、清理毕业班）                     |
| `manager/studentimport.aspx`   | 新生导入（仅管理员，Excel 批量导入）                      |

---

## 页面归类说明

`teacher/` 下原「待归类」的若干页面已逐页核实并归入对应章节（完整清单见 [APPENDIX-pages.md](APPENDIX-pages.md) 第二节）：

- `problem.aspx`（控制台 / 测评 `Ltype=9` 题目的增删改）、`qrcodeadd.aspx`（二维码步骤 `Ltype=17` 的新增页，现由 `pixeladd.aspx` 承担且未发现入口）、`mygraph.aspx`（mxGraph 流程图编辑辅助页，未发现入口）→ 第 2 章。
- `reorder.aspx`（重新分班工具，未发现入口）→ 第 9 章。
- `infomation.aspx`（教师基本信息）、`helper.aspx`（帮助中心）、`systeminfo.aspx`（网站基本情况）、`sitelog.aspx`（站点异常日志）→ 第 1 章。
