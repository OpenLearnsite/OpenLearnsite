# 5 · 平台简要说明（初学者版）

> 给第一次接触平台的人：师生怎么登录、管理员最少要做什么、教师怎么上一节课、学生怎么跟着学案做活动。
> 本文只讲最基础的主线，细节见各分册。更多应用说明可以浏览[网站]([学习网站-learnsite](https://www.openlearnsite.com/))

## 一、平台是什么、谁在用

一句话：**老师建「学案」，学生登录后按学案做课堂活动、提交作品，老师课上巡课与批改评价。**

这里的「学案」就是一节课的教学活动安排：里面按顺序放若干个**步骤**，每个步骤对应一种课堂活动（阅读、讨论、测验、编程、作品提交……）。学生登录后从学案首页沿顶部导航条一步步往下做。

三方交接小表：

| 角色  | 主要负责                        |
| --- | --------------------------- |
| 管理员 | 基本配置 / 建教师账号 / 建班级 / 导入学生信息 |
| 教师  | 建学案 / 建活动 / 上课 / 展示         |
| 学生  | 登录签到 / 做活动 / 交作品            |

前后依赖关系：

```
建账号 + 建班级  →  建学案并发布  →  点「上课」  →  学生登录签到、做活动、交作品  →  批改与评价
（管理员）          （教师·课前）  （教师·课中）        （学生·课中）               （教师·课后）
```

## 二、三个角色与两个登录页

站点有**两个登录页**，按角色分开；两个页面都**不需要在下拉框里选角色**，系统按账号本身判断。

| 角色  | 登录入口                                                                                        | 登录后落到哪一页                                                                                                                                                                                                          |
| --- | ------------------------------------------------------------------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 学生  | 站点首页 [index.aspx](../../index.aspx)（登录卡片标题「登录窗口」，只有「学号」「密码」两个输入框和「登 录」按钮）                   | **不固定**：可能先进课前检查页 [sub.aspx](../../sub.aspx)，或直接进当前学案 [showcourse.aspx](../../student/showcourse.aspx)；没有开放学案时进「我的学案」[mycourse.aspx](../../student/mycourse.aspx) 或「我的信息」[myinfo.aspx](../../student/myinfo.aspx) |
| 教师  | 站点首页 [index.aspx](../../index.aspx)左下角的「教师平台」[teacher/index.aspx](../../teacher/index.aspx) | [teacher/infomation.aspx](../../teacher/infomation.aspx)（页面标题「教师基本信息页面」，「我的班级列表」）                                                                                                                                 |
| 管理员 | 与教师**同一个**登录页 [teacher/index.aspx](../../teacher/index.aspx)                                | [manager/index.aspx](../../manager/index.aspx)（「系统管理后台」）                                                                                                                                                          |

两个登录页的样子（图 1、图 2）：

![图 1 · 学生登录页（index.aspx），只有「学号」和「密码」两个输入框](img/login/01-student-login.png)

![图 2 · 教师登录页（teacher/index.aspx），教师与管理员共用](img/login/02-teacher-login.png)

- **学生登录页**（[index.aspx](../../index.aspx)）下方还有**免登录入口**，不用登录就能直接打开：
  - 「学号查询」[student/mynum.aspx](../../student/mynum.aspx)：免输入账号，选年级 / 班级查学生，可复制本班「班级密码」。
  - 「课堂守则」[student/myrule.aspx](../../student/myrule.aspx)：机房课堂的扣分规则。
- 学生登录页页脚有「教师平台」链接，指向教师登录页。
- **教师端与管理员端没有各自独立的登录页**：用带管理员标志的账号登录就进管理端，用普通教师账号登录就进教师端。
- **账号从哪来**：教师账号由管理员在「教师管理 → 添加教师」创建（不勾选「设置为管理员」）；学生账号由管理员用「新生导入」**批量导入**，教师也可在上课前于教师端学生管理里**单独添加个别学生**。

## 三、管理员：最少要做的 5 件事

| 要干的事        | 在哪一页                                                                                                                          | 一句话说明                                                              |
| ----------- | ----------------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------ |
| 1 站点设置      | [manager/setting.aspx](../../manager/setting.aspx)（左侧「系统设置」）                                                                  | 设站点名（点「修改」按钮保存）、「当前学期」，以及学生登录方式（个人密码 / 班级密码）等功能开关；除网站名称外多数项选中即自动保存 |
| 2 建班级       | [manager/createroom.aspx](../../manager/createroom.aspx)（班级设置）、[Seat/house.aspx](../../Seat/house.aspx)（机房布置，非必须）             | 「班级设置」批量生成或单个添加班级（展示为 `8.1` 形式）；「机房布置」维护机房列表与电脑座位图、编号↔IP 对应表（非必须）  |
| 3 账号管理      | [manager/teacher.aspx](../../manager/teacher.aspx)（教师管理）、[manager/studentimport.aspx](../../manager/studentimport.aspx)（新生导入） | 建教师账号（账号 / 昵称 / 密码三项必填）；新生导入页有学生用 Excel模板， 两步导入（先上传到临时表，再「导入数据」）   |
| 4 数据维护      | [manager/backup.aspx](../../manager/backup.aspx)、[manager/clearold.aspx](../../manager/clearold.aspx)                         | 备份与恢复（定期备份）、清理历史数据（**不可恢复**，清理前先备份）                                |
| 5 首次安装 / 迁移 | 站点根目录 [upgrade.aspx](../../upgrade.aspx)                                                                                      | 首次部署或旧版升级后访问它完成初始化 / 迁移；**执行完必须删除该页**（连同 `upgrade.aspx.cs`）        |

对应的三个页面（图 3、图 4、图 5）：

![图 3 · 系统设置（manager/setting.aspx），设站点名与「当前学期」等](img/manager/01-setting.png)

![图 4 · 班级设置（manager/createroom.aspx），批量生成或单个添加班级](img/manager/02-createroom.png)

![图 5 · 新生导入（manager/studentimport.aspx），先上传再「导入数据」两步走](img/manager/03-studentimport.png)

> 具体参数与操作见 [01-admin.md](01-admin.md)。

## 四、教师：一节课的主线

教师登录后落到「教师基本信息页面」（图 6），左侧菜单就是教师端的全部功能入口。

![图 6 · 教师基本信息页面（teacher/infomation.aspx），登录后的落地页](img/teacher/01-infomation.png)

### 课前：把课准备好

- 打开左侧菜单「备课」[teacher/course.aspx](../../teacher/course.aspx) 建学案；在学案详情 [courseshow.aspx](../../teacher/courseshow.aspx) 的**「添加课堂内容」**里加步骤，**每个步骤对应一种课堂活动**。学案内可以增加「数据收集表」。
- 「添加课堂内容」是一排卡片，常见的有：添加活动（本地作业上交 / 阅读信息）、添加讨论、添加测验、添加问卷、添加填表，以及在线积木编程、在线Python 编程、在线流程图、在线思维导图等；点卡片即新增一个步骤。
- 步骤建好后在「导航栏目」表里可以拖动调整顺序（改完点「保存排序」）、发布、删除。
- 步骤要**发布**学生才看得到；需要做测验时先在题库准备（见下方「题库与测验」）。

学案列表页（图 7）集中管理本学期的全部学案：

![图 7 · 学案管理（teacher/course.aspx），添加学案 / 导入学案 / 学案仓库](img/teacher/02-course.png)

### 上课：进入课堂

- 打开左侧菜单「上课」[teacher/start.aspx](../../teacher/start.aspx)，用「上课选择」下的**年级 / 班 / 学案**三个下拉选好（学案下拉只列出本学期已发布学案），点**「上课」**。
- 系统会**按课表自动智能选班**（仅周一至周五；周末会提示选择按哪天的课表），课表设置在左侧菜单「管理」[teacher/teachermanage.aspx](../../teacher/teachermanage.aspx)中的「课表管理」[kcb/CourseSchedule.aspx](../../kcb/CourseSchedule.aspx)，初次使用添加作息表。
- 进入上课状态后年级 / 班级 / 学案下拉被**锁定**；点左侧其它导航离开本页即**退出上课状态**。
- 学生登录即**自动签到**，页面显示「**今天已签到情况：X 位**」「**今天未签到情况：X 位**」。
- 点**「上课」**即可点击**「模拟学生」**，以学生的视角演示平台的操作和说明，也为线上创作开关指令的开启作用。

上课开始页面（图 8）：上方是「上课选择」三个下拉，下方是签到看板与各班栏目开关。

![图 8 · 上课开始页面（teacher/start.aspx），签到看板与栏目开关](img/teacher/03-start.png)

### 课中：巡课与即时评分

- 从学案步骤进入活动页开展活动；教师在本页巡课、查看学生本机文件提交或线上作品提交、**即时评分**。
- 上课页中部的栏目图标可切换**隐藏 / 显示**：隐藏时学生看得到名称但点不进去，且**不影响学案本身的发布状态**，目的是让学生了解本节课的活动任务有哪些。
- 看板可按「机房视图 / 主机排序 / 学号排序 / 小组排序」切换；「全班下线」可一次让全班退出。
- 一排开关指令，鼠标移上去就有提示说明。如「打字宝典」，勾选就是允许学生可以进行打字练习。
- 点在进入平台的学生名字上可以进行表现分的评分。

### 课后：批改与分析

- 作品批改与等级评定：左侧菜单「作品」[teacher/works.aspx](../../teacher/works.aspx)。
- 进度、统计、期末：
  - 学习进度 [teacher/learnrate.aspx](../../teacher/learnrate.aspx)（班级进度热力表，颜色越深用时越长）
  - 学生统计 [teacher/studentstats.aspx](../../teacher/studentstats.aspx)（签到 / 作业 / 表现分 / 综合分）
  - 期末成绩评定 [teacher/termview.aspx](../../teacher/termview.aspx)（可导出 Excel）

### 按需才用的三样

- **打字**：[teacher/typer.aspx](../../teacher/typer.aspx)（界面标题「打字文章管理」）维护整篇中文文章与「文章打字时长」；文章还要到 [typerset.aspx](../../teacher/typerset.aspx)（「中文打字设置」）里**按年级勾选下发**，学生才看得见。拼音词语与英文指法各有自己的入口与设置页。
- **问卷与收集**：[teacher/qfmanage.aspx](../../teacher/qfmanage.aspx) 建「数据收集表」，学生整包提交结构化数据，可配大屏；同一学生重复提交为修改。
- **题库与测验**：题库在 [exam/question/banklist.aspx](../../exam/question/banklist.aspx)；学案里加「添加测验」生成 **`Ltype=39`** 的课堂测验，编辑页 [webform/exam.aspx](../../webform/exam.aspx)（可用工具栏「题库导入」拉题），学生作答页 [webform/preview.aspx](../../webform/preview.aspx)。考试是在examext中。

## 五、学生：一节课的主线

- 登录 [index.aspx](../../index.aspx)（「学号」必须是纯数字，「密码」只能是字母和数字）→ 登录成功即**自动签到** → 落到「我的信息」[student/myinfo.aspx](../../student/myinfo.aspx)，或按站点设置直达学案。
- 进学案：在「我的信息」左侧「未学学案」点学案名称，进入 [showcourse.aspx](../../student/showcourse.aspx)；按页面顶部**「学案导航条」**一步步做活动。
- 交作品：在步骤页右侧「操作面板」的「作品提交区」选文件上传，成功后提示「**作品已经提交成功！**」，页面自动刷新。
- 登录失败时登录窗口内会用红字提示，常见的如：「学号必须为数字！」「密码只能包含字母和数字！」「用户名或密码错误！『当前为个人密码模式』」；班级密码模式下要用本班统一密码（可在「学号查询」页复制）。

学生登录后的两页（图 9、图 10）：先在「我的信息」里挑学案，进学案后按顶部导航条一步步做。

![图 9 · 我的信息（student/myinfo.aspx），左侧「未学学案」点名称进学案](img/student/01-myinfo.png)

![图 10 · 学案首页（student/showcourse.aspx），顶部就是「学案导航条」](img/student/02-showcourse.png)

常用页面清单：

| 要干的事          | 页面                                                                                                             |
| ------------- | -------------------------------------------------------------------------------------------------------------- |
| 我的作品          | [student/mywork.aspx](../../student/mywork.aspx)                                                               |
| 打字宝典          | [student/myfinger.aspx](../../student/myfinger.aspx)                                                           |
| 课堂测验（列表 / 作答） | [student/mynewexam.aspx](../../student/mynewexam.aspx)（作答页 [webform/preview.aspx](../../webform/preview.aspx)） |
| 在线资源          | [student/myfile.aspx](../../student/myfile.aspx)                                                               |
| 我的网盘（弹窗）      | [student/groupshare.aspx](../../student/groupshare.aspx)                                                       |

几条必须知道的约束：

- **作品一旦被老师评价就不能再交**：状态显示「已锁定」，提示「该活动作品已被老师评价，当前不能重新提交！」。
- 已提交但还没评分时可以修改后重交，提示「你已经提交过该活动作品，可修改后重新提交！」。
- **小组作品只有组长能交**：只有组长能看到并提交「小组合作区」。
- 导航条栏目前的图标表示状态：**对勾＝已完成**，**锁图标且文字变灰点不进去**＝未解锁或被教师隐藏。
- 导航条**每 30 秒自动同步一次**：教师隐藏或显示环节后，学生端最多 30 秒自动增删对应栏目，不用手动刷新。

## 六、三个角色怎么配合

| 谁依赖谁                 | 后果                                                  |
| -------------------- | --------------------------------------------------- |
| 没有账号 → 无法登录          | 学生 / 教师都得先由管理员建好账号                                  |
| 没有建班级与学案 → 无法上课      | 学案下拉为空时点「上课」会提示「本年级还没有创建学案或创建的学案所在学期与后台默认当前学期不一致……」 |
| 学案步骤没发布 → 学生看不到      | 未发布的步骤不出现在学生导航里                                     |
| 教师不点「上课」 → 没有签到与栏目开关 | 学生端无法按本次课登录签到；上课页的栏目隐藏 / 显示开关也不生效                   |

## 七、遇到问题

只列最基础的几条，其余见 [04-faq.md](04-faq.md)。

| 现象                               | 怎么办                                                                                                              |
| -------------------------------- | ---------------------------------------------------------------------------------------------------------------- |
| 要让学生上交一种作业，文件类型在活动页面里没有，如何添加文件类型 | 在website.xml配置文件里，看到一行<add key=”WorksType” value=”ino\|cpp\|sb\|sb2\|sb3\|py\|skp\|dxf\|dae\|……”在后面添加即可，注意原有的样式。 |
| 如何添加新的学案分类的名称                    | 希望有自己的学案分类，比如人工智能等，在website.xml配置文件里，看到一行在后面添加即可，注意原有的样式。                                                        |
| 上传作品失败、无提示                       | 换常见格式再试；大文件先压缩；仍失败请联系维护者检查目录权限                                                                                   |
| 看不到某个菜单                          | 该功能只对特定角色可见，用对应角色的账号登录                                                                                           |
| 学生看不到某个步骤 / 点不进去                 | 该步骤未发布或被设为隐藏，让老师在 [courseshow.aspx](../../teacher/courseshow.aspx) 发布或在上课页恢复显示                                   |
| 点「上课」提示还没创建学案                    | 到「备课」建学案，或核对学案学期与「系统设置 → 当前学期」是否一致                                                                               |

## 八、安装与升级

具体安装方法详见[此链接]([leanrsite安装与升级最新说明-学习网站-learnsite](https://www.openlearnsite.com/2026/09/18/leanrsite_info/))，

## 九、常用页面速查表

| 角色  | 要干的事                    | 页面路径                                                                                                                                                                         |
| --- | ----------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 全部  | 学生登录 / 注册 / 学号查询 / 课堂守则 | [index.aspx](../../index.aspx)                                                                                                                                               |
| 全部  | 教师与管理员登录                | [teacher/index.aspx](../../teacher/index.aspx)                                                                                                                               |
| 管理员 | 系统设置                    | [manager/setting.aspx](../../manager/setting.aspx)                                                                                                                           |
| 管理员 | 管理端首页                   | [manager/index.aspx](../../manager/index.aspx)                                                                                                                               |
| 管理员 | 班级设置                    | [manager/createroom.aspx](../../manager/createroom.aspx)                                                                                                                     |
| 管理员 | 机房布置                    | [Seat/house.aspx](../../Seat/house.aspx)                                                                                                                                     |
| 管理员 | 教师管理                    | [manager/teacher.aspx](../../manager/teacher.aspx)                                                                                                                           |
| 管理员 | 新生导入                    | [manager/studentimport.aspx](../../manager/studentimport.aspx)                                                                                                               |
| 管理员 | 数据备份 / 清理 / 数据库升级       | [manager/backup.aspx](../../manager/backup.aspx) · [manager/clearold.aspx](../../manager/clearold.aspx) · [manager/dbupgrade.aspx](../../manager/dbupgrade.aspx)             |
| 管理员 | 首次安装 / 迁移入口             | [upgrade.aspx](../../upgrade.aspx)                                                                                                                                           |
| 教师  | 上课与签到看板                 | [teacher/start.aspx](../../teacher/start.aspx)                                                                                                                               |
| 教师  | 学案管理（备课）                | [teacher/course.aspx](../../teacher/course.aspx)                                                                                                                             |
| 教师  | 学案详情与步骤编排               | [teacher/courseshow.aspx](../../teacher/courseshow.aspx)                                                                                                                     |
| 教师  | 作品评价                    | [teacher/works.aspx](../../teacher/works.aspx)                                                                                                                               |
| 教师  | 学习进度 / 学生统计 / 期末成绩      | [teacher/learnrate.aspx](../../teacher/learnrate.aspx) · [teacher/studentstats.aspx](../../teacher/studentstats.aspx) · [teacher/termview.aspx](../../teacher/termview.aspx) |
| 教师  | 荣誉榜设置                   | [teacher/honorboardmanage.aspx](../../teacher/honorboardmanage.aspx)                                                                                                         |
| 教师  | 打字 / 问卷收集 / 题库          | [teacher/typer.aspx](../../teacher/typer.aspx) · [teacher/qfmanage.aspx](../../teacher/qfmanage.aspx) · [exam/question/banklist.aspx](../../exam/question/banklist.aspx)     |
| 学生  | 我的信息                    | [student/myinfo.aspx](../../student/myinfo.aspx)                                                                                                                             |
| 学生  | 学案首页                    | [student/showcourse.aspx](../../student/showcourse.aspx)                                                                                                                     |
| 学生  | 我的作品                    | [student/mywork.aspx](../../student/mywork.aspx)                                                                                                                             |
| 学生  | 课堂测验                    | [student/mynewexam.aspx](../../student/mynewexam.aspx)                                                                                                                       |
| 学生  | 在线资源                    | [student/myfile.aspx](../../student/myfile.aspx)                                                                                                                             |

---

想看更多：[00-getting-started.md](00-getting-started.md)、[01-admin.md](01-admin.md)、[02-teacher.md](02-teacher.md)、[03-student.md](03-student.md)、[04-faq.md](04-faq.md)、[GLOSSARY.md](GLOSSARY.md)。
