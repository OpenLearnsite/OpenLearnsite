# 附录 · 术语表

正文一律使用下表「术语」一列的写法；括号内是代码/数据库里的名字，供对照与检索。

| 术语 | 代码 / 库名 | 说明 |
| --- | --- | --- |
| 学案 | `Course`、`teacher/course*.aspx` | 一个主题或一节课的教学内容容器，由若干**步骤**组成，学生点进去逐步完成 |
| 学案步骤 | `ListMenu`、`Ltype` | 学案里的每个环节；`Ltype` 决定点开后进入哪个页面（作品、打字、讨论、问卷、编程……） |
| 作品 | `Work` | 学生上传或生成的学习成果，保存在 `store/{学案id}/` 下 |
| 任务 | `Mission`、`teacher/mission*.aspx` | 教师布置的课堂任务 |
| 签到 | sign-in | 上课时学生登录即签到；教师端实时显示已签到 / 未签到名单 |
| 教室、机房 | `Room`、`teacher/computers.aspx` | 上课选择的教学空间，与班级、机器绑定 |
| 上课状态 | Session `teaching` | 教师点「上课开始」进入的状态；点导航离开会退出该状态 |
| 班级 | grade / class | 学生的组织单位，用于选班上课、成绩与统计 |
| 题库 | `ExamQuestionBank` | 题目集合，可含年级、学科、单元 |
| 单元 | `Unit` | 题库内的分类维度，配合年级使用（如「1 初识过程与控制」） |
| 题目 | `ExamQuestion` | 单条题目，含题型、难度、分值、知识点、标签 |
| 题型编码 | 1–15 | 题库与练习 / 测验通用的题型编号，见 [样例：题库建设](teacher-question-bank.md) 附录 |
| 问卷、收集表 | `Qf`、`TxtForm`、`Survey` | 三类收集/调查功能，分别见教师手册对应章节 |
| 荣誉榜 | `HonorBoard` | 学生荣誉展示与教师维护 |
| 打字（英文） | `Typer` | 英文打字练习与评分 |
| 中文打字 | `TypeChinese` | 中文录入练习 |
| 指法 | `Finger` | 指法训练与成绩 |
| 学习汇总 | `Summary` | 学生阶段学习情况汇总页 |
| 自主复习 | `autonomic` | 学生端 `autonomic.aspx` / `autonomiccategory.aspx`：**当前版本是「资源分类」下的作品浏览页**（按分类看学生自主学习提交的作品与学分），尚无题库 / 单元 / 答题 / 判分；带题库与判分的练习在独立子系统 `examext` |
| examext（信息科技基础练习） | `examext/` | 独立挂载的练习 / 测试子系统（`examext/index.htm`），自成一套页面与 `xzt*` 数据表，服务端判分用 `App_Code/Utility/ExamGrader.cs`；**主站不给它挂任何入口**，需手输网址。学生菜单：在线测试 / 随机练习 / 数据浏览 / 单元分析 |
| 在线测试（examext） | `stexam` | examext 里做老师指派的试卷：选卷 → 作答（倒计时、上一题 / 下一题、交卷）→ 服务端判分 |
| 随机练习（examext） | `xztrandqu` | examext 里从老师勾选的随机题池抽题练习，按「答对少、正确率低」优先 |
| 敏感词告警 | `SensitiveAlertStore`、`teacher/chatmanage.aspx` | 课堂聊天内容的安全提示与查看 |

> 待补：随各册正文推进，把新出现的术语（如各步骤类型的具体名称、打分与评价类术语）继续追加到本表。