# OpenLearnSite 使用帮助手册

面向**教师 / 学生 / 管理员**的站点使用说明。

本目录的 Markdown 是**唯一源**（便于 diff、协作、审阅）；站点里给使用者看的成品是 HTML，发布到 `help/` 目录（`/help/` 已允许直接访问静态文件）。

## 分册导航

| 分册 | 文件 | 读者 | 状态 |
| --- | --- | --- | --- |
| 0 · 10 分钟上手 | [00-getting-started.md](00-getting-started.md) | 全部 | 正文 |
| 1 · 管理员手册 | [01-admin.md](01-admin.md) | 管理员 | 正文（含少量 **待补**，仅第 5 章部署细项） |
| 2 · 教师手册 | [02-teacher.md](02-teacher.md) | 教师 | 正文（九章已写实，含 Ltype 全表；待补已清） |
| 3 · 学生手册 | [03-student.md](03-student.md) | 学生 | 正文（八章已写实；待补已清） |
| 4 · 常见问题与排错 | [04-faq.md](04-faq.md) | 全部 | 正文（十一节） |
| 5 · 平台简要说明（初学者版） | [05-overview.md](05-overview.md) | 全部 | 正文 |
| 附录 · 全站页面 → 章节映射表 | [APPENDIX-pages.md](APPENDIX-pages.md) | 编写者 | 已建（待核对项已全部归类，第六节已清空） |
| 附录 · 术语表 | [GLOSSARY.md](GLOSSARY.md) | 全部 | 已建 |
| 编写用模板 | [_TEMPLATE.md](_TEMPLATE.md) | 编写者 | 已建 |
| **样例：题库建设** | [teacher-question-bank.md](teacher-question-bank.md) | 编写者 / 教师 | **已填写，作为样板** |
| 单功能页 · 上课开始页 | [teacher-start.md](teacher-start.md) | 教师 | 正文（模拟学生 / 栏目隐藏推送 / 开关 / 签到评价） |
| 单功能页 · 备课（学案管理） | [teacher-course.md](teacher-course.md) | 教师 | 正文（学案列表 / 添加课堂内容 / 内容类型全表 / 学案仓库） |
| 单功能页 · 检测与题库 | [teacher-exam.md](teacher-exam.md) | 教师 | 正文（三条链路 / 检测仪表盘 / 题库管理 / examext 教师与学生侧） |
| 单功能页 · 课堂管理中心 | [teacher-manage.md](teacher-manage.md) | 教师 | 正文（四区块入口 / 内嵌学生名册 12 列 / 分组与权限 / 典型流程） |
| 单功能页 · 课堂评价 | [teacher-gauge.md](teacher-gauge.md) | 教师 / 学生 | 正文（环节自评 / 整课评价 / 汇总） |
| 单功能页 · 数据收集表 | [teacher-qf.md](teacher-qf.md) | 教师 / 学生 | 正文（建表 / 填报 / 逐生打分 / 大屏） |
| 单功能页 · 流程图（学生） | [student-newflowchart.md](student-newflowchart.md) | 学生 / 教师 | 正文（标准 / 卡通画板、运行与判断、范例与保存） |

## 命名与发布约定

- 文件名小写 ASCII 连字符：分册 `NN-name.md`；单功能页 `<角色>-<功能>.md`
- 单功能页文件名尽量对应页面：`teacher-question-bank.md` ↔ `exam/question/` 下的题库系列
- 发布：导出为 `help/<同名>.html`，**不在站点里做 md 实时渲染**
- 页面挂帮助入口，与 [teacher/qfmanage.aspx](../../teacher/qfmanage.aspx) 右上角现有一致：

```aspx
<asp:HyperLink runat="server" NavigateUrl="~/help/teacher-question-bank.html"
    Target="_blank" CssClass="qf-help">使用帮助</asp:HyperLink>
```

## 导出流程（md → help/*.html）

源在 `docs/help/`，成品在 `help/`，**同名换扩展名**（`05-overview.md` → `help/05-overview.html`）。站点不做 md 实时渲染，所以每次改完 md 都要手工重导一次。

仓库当前**没有 md 构建链路**（`package.json` 里只有 Vitest / Playwright），因此按下面的手工流程做。首个按本流程产出的是 [05-overview.md](05-overview.md) → `help/05-overview.html`。

### 一、导出步骤

1. 确认源已定稿：`grep 待补`，并确认要用的截图已在 [img/](img/) 就位。
2. 复制 [help/qfmanage.html](../../help/qfmanage.html) 的 `<head><style>`（样式内联，不引外部 CSS）与整体骨架作为新文件。
3. 按「二、路径换算」改链接，按「三、元素映射」改正文。
4. 过一遍「四、校验清单」。
5. 在对应页面的右上角挂帮助入口（见上一节的 `asp:HyperLink` 片段）。

### 二、路径换算（最易错，先做）

源里的链接都以 `docs/help/` 为起点；成品在 `help/`，**少一级目录，整体少一个 `../`**：

| 源里的写法 | 成品里的写法 | 例子 |
| --- | --- | --- |
| `../../<仓库路径>` | `../<仓库路径>` | `../../teacher/start.aspx` → `../teacher/start.aspx` |
| `img/<页面名>/NN-xxx.png` | `../docs/help/img/<页面名>/NN-xxx.png` | 截图反向引用（图片**不复制**进 `help/`） |
| `<同名>.md` | `<同名>.html` | `04-faq.md` → `04-faq.html` |

- 一律用**相对路径**（`../teacher/...`），不要写成 `/teacher/...` 的根绝对路径：虚拟目录部署下根绝对路径会指错。
- 图片走 `/docs/` 静态访问：`web.config` 未拦截该目录，`.png` 按默认静态文件处理；若维护者日后收紧了目录权限，需改为把图片一并放进 `help/img/` 并同步改引用。

### 三、元素映射

| Markdown | HTML |
| --- | --- |
| `# 标题` | `<header><h1>` + `<p>` 副标题（取源里紧跟的 `>` 引言） |
| `## 一、xxx` | `<nav>` 里一条锚点 + 一个 `<section id="xxx"><h2>一、xxx</h2>` |
| `### xxx` | 所在 `<section>` 内的 `<h3>` |
| 段落 | `<p>` |
| `-` / `1.` 列表 | `<ul>` / `<ol>`；嵌套列表再套一层 `<ul>` |
| 表格 | `<table>` + `<thead>`/`<tbody>`；源里为转义写的 `\|` 还原成 `|` |
| `> 提示` | `<div class="tip">`（需强调风险时用 `<div class="warn">`） |
| 围栏代码块 | `<pre><code>`，保留原缩进、勿重排对齐 |
| `**粗体**` / `` `行内码` `` | `<b>` / `<code>` |
| `![图注](img/NN-xxx.png)` | `<figure class="shot"><img src="..." alt="图注"><figcaption>图注</figcaption></figure>` |
| 结尾的 `---` 分隔线 | 省略，改由 `<footer>` 收尾 |

### 四、校验清单

- [ ] `<h1>` 只有 1 个；`<h2>` 数量与源的 `##` 一致
- [ ] `<nav>` 每条 `href="#x"` 都能跳到对应的 `<section id="x">`
- [ ] 全文搜 `../../`：成品里应为 **0**，且正文里不含任何 `.md"`
- [ ] 每个 `<img src>` 从 `help/xxx.html` 出发都能拼到真实文件；图号与源一致
- [ ] 表格 / `<figure>` / 列表标签成对闭合（逐个数一遍）
- [ ] 正文无残留 Markdown 记号：搜 `==`、`**`、`` ` ``、`\|`
- [ ] `<meta charset="utf-8">`、`<html lang="zh-CN">` 在位，文件存为 UTF-8

### 五、若以后要自动化

思路：用 `marked` 或 `markdown-it` 转正文，再挂一个小的自定义渲染规则做两件专属处理——① 按第二节把 `../../X` 改写成 `../X`、`NN-*.md` 改写成 `NN-*.html`；② 把引用块输出成 `.tip`。最后套上 `help/qfmanage.html` 的 `<style>` 包壳即可。仓库未装这些依赖，装之前先确认与现有 Vitest / Playwright 工具链不冲突。

## 写作规范

1. 每篇都从 [_TEMPLATE.md](_TEMPLATE.md) 起手，保持一致骨架
2. 只写**当前版本**的行为；历史变更交给 [CHANGELOG.md](../../CHANGELOG.md)
3. 权限差异显式标注：`> 仅教师可见`、`> 仅管理员可见`
4. 术语统一，新增术语先补进 [GLOSSARY.md](GLOSSARY.md)
5. 未写内容统一留 `**待补**`（便于 grep 统计进度），不要凭印象编步骤
6. 截图放 `docs/help/img/<页面名>/01-xxx.png`，图号与步骤号一致
7. 页面文件名一律写成可点击的仓库相对路径，方便校对

## 进度看板

- [x] 附录：全站页面 → 章节映射表 → [APPENDIX-pages.md](APPENDIX-pages.md)（已列全量页面，待核对项已全部归类，第六节已清空）
- [x] 分册 0 正文 → [00-getting-started.md](00-getting-started.md)（两个登录页、三角色落点、一次课堂闭环步骤表）
- [x] 分册 1 正文（管理员）→ [01-admin.md](01-admin.md)（五章已写实，含登录入口与机房布置；仅第 5 章环境细项留 **待补**）
- [x] 分册 2 正文（教师）→ [02-teacher.md](02-teacher.md)（九章已写实；第 2 章含 `Ltype` 1–39 全表，第 6 章为测验、题库管理与 examext；待补已清）
- [x] 分册 3 正文（学生）→ [03-student.md](03-student.md)（八章已写实：登录与我的信息、进入学案、各种活动页（含 `Ltype` → 工具页表）、讨论问卷、打字、测验与考试（课堂测验 `webform/preview.aspx` + `examext` 子系统）、自学资源浏览、我的成长；待补已清）
- [x] 分册 4 正文 → [04-faq.md](04-faq.md)（十一节：登录账号 / 页面慢 / 上传下载 / 学案课堂 / 打字问卷 / 聊天与 AI / examext / 题目导入导出 / 离线内网 / 升级迁移 / 报问题）
- [x] 分册 5 平台简要说明 → [05-overview.md](05-overview.md)（三角色主线速览）
- [x] 导出流程说明（md → help/*.html）→ 见上文「导出流程」；首个成品 `help/05-overview.html`（脚本自动化仍待做，见该节第五节）

## 已明确的写作边界

- 手册写「怎么用」，不写「为什么这样设计」；设计原因放 `.trae/documents/` 与 [docs/releases/](../releases/)
- 不逐页写 200+ 个页面：正文按教学场景组织，页面级细节进各章末的「本章页面」表格与附录映射表