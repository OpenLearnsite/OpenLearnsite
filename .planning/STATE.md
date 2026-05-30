---
gsd_state_version: 1.0
milestone: v1.2
milestone_name: AI 整课编排与活动组合
status: completed
stopped_at: context exhaustion at 75% (2026-05-30)
last_updated: "2026-05-30T00:19:47.494Z"
last_activity: "2026-05-24 - Completed quick task 260524-d5b: 补齐学案编辑上传资源库复用能力，并修复视频插入后在课堂内容区不可见的问题"
progress:
  total_phases: 5
  completed_phases: 4
  total_plans: 9
  completed_plans: 8
  percent: 80
---

# Project State

## Project Reference

See: .planning/PROJECT.md (updated 2026-04-11)

**Core value:** Teachers can turn a teaching topic into a concrete, teachable activity plan without having to manually break the lesson into steps.
**Current focus:** Milestone v1.2 completed

## Current Position

Milestone: v1.2 (AI 整课编排与活动组合)
Phase: 11 (composed-runtime-and-progress-visibility)
Plan: 11-02-PLAN.md completed
Status: Phase 11 Plan 02 completed — composed runtime and progress visibility wired into student and teacher surfaces
Last activity: 2026-05-24 - Completed quick task 260524-d5b: 补齐学案编辑上传资源库复用能力，并修复视频插入后在课堂内容区不可见的问题

Progress: [██████████] 100%

## Performance Metrics

**Velocity:**

- Total plans completed: 10
- Average duration: -
- Total execution time: -

**By Phase:**

| Phase | Plans | Total | Avg/Plan |
|-------|-------|-------|----------|
| 01-04 | 8 | - | - |
| 05-07 | 7 | - | - |
| 08-11 | 2 | - | - |
| 08 | 2 | - | - |

**Recent Trend:**

- Last 5 plans: Phase 05-07 completed on 2026-04-11
- Trend: Stable

## Accumulated Context

### Decisions

- [Phase 12 Added]: Remove global theme and implement on-demand CSS loading.
- [v1.2 Roadmap]: Keep `teacher/courseedit.aspx` as the orchestration entry and preview surface.
- [v1.2 Roadmap]: Reuse existing quiz, resource-study, and web courseware activity types before expanding to broader legacy coverage.
- [v1.2 Roadmap]: Treat guided inquiry as the fallback block when existing activity types do not fit the lesson goal.
- [v1.2 Roadmap]: Publish one confirmed composed draft as a combined teacher action, then rely on existing student runtime flows for execution and tracking.
- [quick 260412-mst]: Keep `teacher/missionshow.aspx` toggle markup unchanged and polish the switch purely through theme CSS so the control fits the existing purple-blue card style.
- [quick 260412-ahe]: Keep the activity-plan assistant as a secondary panel on the editor's right side and make the top metadata controls denser for future horizontal expansion.
- [quick 260416-smt]: `student/showmission.aspx` 样式异常的根因不是页面本身额外引用了太多 CSS，而是 `StylesheetTheme="Student"` 自动带入 `htmledit.css` / `htmleditor.css` 的裸 `body` 规则；修复应优先收敛污染源样式作用域，而不是移除 Student 主题。
- [quick 260416-smr]: `student/showmission.aspx` 的“操作面板”没有稳定留在右侧，是因为 Student 主题遗留的全局 `#showcontent` flex 规则用 `!important` 覆盖了页面自己的 `.prog-grid`；最小修复应在 `showmission.css` 做局部高优先级覆盖，而不是继续扩大主题级改动。
- [quick 260416-smi]: `student/showmission.aspx` 的“交互式内容渲染”开关图像没有随开启/关闭文案变化，是因为页面内脚本只更新了 `aria-pressed` 和状态文本，没有同步 `showmission.css` 依赖的 `is-on` 类；最小修复应只补前端状态同步。
- [quick 260416-sms]: `student/showmission.aspx` 其余开关与样式的契约同样依赖 `.prog-toggle-switch.is-on`；最小修复应统一复用按钮 UI 同步逻辑，并补上 Reveal 开关缺失的点击入口，避免再次出现文案、`aria-pressed` 与图像状态不一致。
- [quick 260416-smu]: `student/showmission.aspx` 的作品提交区原本把状态提示、已交作品与上传入口混在一起；最小成体系重构应保留既有提交链路，只在页面局部拆出状态卡、已提交卡和上传动作区，并补上传中按钮反馈。
- [quick 260416-smv]: `student/showmission.aspx` 上传入口的旧式观感根因在于 KindEditor 会隐藏原始 `input` 并插入新的文件上传 DOM；要真正统一视觉，最小修复应直接覆盖其生成的 `.ke-upload-area` / `.ke-button`，而不是只美化原始按钮节点。
- [quick 260416-smw]: `student/showmission.aspx` 上传按钮的“双层按钮”观感不是原始 `input` 与 KindEditor 按钮重叠显示，而是 `showmission.css` 的 `.ke-button-common` 选择器过宽，同时命中了 KindEditor 的外层包裹节点 and 内层按钮输入框；最小修复应只让容器样式落在 `.ke-upload-area > .ke-button-common`。
- [quick 260416-smx]: `student/showmission.aspx` 顶部“首页 / word作业 / 返回”来自 `student/Scm.master` 的学案导航条；针对本页的最小修复应继续落在 `showmission.css` 局部覆盖，温和提升字号与内边距，而不是改动母版导航结构或全站字号基线。
- [quick 260417-smy]: 在上一轮提升可读性的基础上，`student/showmission.aspx` 顶部学案导航仍需要继续校正字重、间距和激活态层级；最小修复仍应只在 `showmission.css` 做局部比例微调，保持母版导航结构、返回行为与移动端横向滚动不变。
- [quick 260417-cnh]: `teacher/courseedit.aspx` 的保存缺陷根因是 `mcontent` 同时承担 WebForms 提交字段与 KindEditor 宿主，Vditor/WangEditor 保存后若不把隐藏编辑器状态一并对齐，真实提交阶段会被旧值覆盖；最小修复应统一“当前可见编辑器 -> mcontent -> 隐藏编辑器缓存”的提交同步入口，并覆盖 submit / __doPostBack 路径。
- [quick 260417-d9e]: `teacher/missionedit.aspx` 的 Markdown 导入同样必须遵守“当前可见编辑器 -> mcontent / payload -> 隐藏编辑器缓存”的统一同步契约；最小修复是在确认覆盖后直接把 Markdown 设为 canonical content 并切到 `Vditor`，同时把空保存反馈卡片改为服务端显隐。
- [quick 260417-dqn]: 本地历史卫生清理应只改写 `origin/dev` 之后未推送的提交；对误带入的单一路径二进制文件，优先用非交互式 `git filter-branch --index-filter` 精确剔除，并验证真实业务 diff 与自动化回归保持不变。
- [quick 260417-epw]: `teacher/missionedit.aspx` 中 Vditor 工具栏按钮的异常圆角来自教师母版对 `main button` 的全局按钮样式覆盖；最小修复应只在 `missionedit.css` 中对本页 Vditor toolbar 做局部样式收口，不影响粘贴按钮和页面主操作按钮。
- [quick 260417-ini]: `student/Scm.master` 的学案导航高亮原先只依赖 `asp:Menu` 在 `<li>` 上输出的内联 `background-color`，对 `webform/preview.aspx?lid=...` 等路由切换不稳定；最小修复应保留现有 `data-selected` 契约，但把当前项识别改为优先按当前 URL/lid 匹配、内联背景色仅作兜底。
- [quick 260418-llo]: `teacher/aiconfig.aspx` provider modal 的主操作按钮若继续混用 Tailwind/通用按钮 class，仍会被 `teacher/Teach.master` 的全局 `button` 规则改写；最小稳定修复应只保留语义 action class，并把颜色契约完整收口到 `.ai-config #providerModal button.ai-provider-modal__action...`。
- [quick 260418-lt1]: 在移除 provider modal 按钮里的工具类后，按钮宽度与 footer flex 行为也必须同步迁回 `.ai-config #providerModal` scoped CSS；否则虽然颜色契约仍在，但布局会再次依赖 markup 中的通用 class。
- [quick 260418-m34]: 版本展示、在线更新检测与发布包版本号必须统一信任 `release.log`；最小成体系修复是新增统一解析契约、让 teacher/manager 母版页消费服务端输出的结构化版本值，并在发布脚本中强制写入同一版本号。
- [quick 260418-mv0]: 在线更新检测必须继续信任服务端输出的 `data-current-version`，远端是否有新版改为先读 raw `release.log`，再按需读 raw `update.json`，并要求两者版本完全一致后才展示更新入口。
- [quick 260418-nbf]: `release.log` 继续只负责版本号；若当前实例运行在保留 `.git` 的源码工作区，则额外暴露 branch/commit 作为构建来源元数据，并在 dev/非发布分支场景明确提示“远端比较仅代表发布线版本”。
- [quick 260419-dbi]: 全新数据库首次初始化失败是两个串联控制流问题：`upgrade.aspx` 在目标库尚不存在时过早读取当前版本，导致先报 `Cannot open database`；随后初始化重试无条件重放 `sql/learnsite.sql`，在首轮已部分建表后撞上 `Autonomic` 已存在。最小修复是先判断目标库是否存在，再读取版本；并让 `CreateTableWithRetry` 在检测到目标库已有用户表后跳过整包建表脚本重放。
- [quick 260420-sdc]: 开发环境启动失败的根因不只是在 `web.config` 改了密码，更在于 compose 仍把 `learnsite-db` / `learnsite-web` 的数据库密码写死，且 `start_dev.sh` 旧 regex 会先匹配注释里的示例 `pwd=`；最小修复是让 compose 真正消费脚本导出的 `DB_PASSWORD`，并只从 `connectionStrings` 里的 `SqlServer` 连接串解析目标密码，再由 `start_dev.sh` 一次带起完整开发栈。
- [quick 260420-qmh]: `teacher/missionadd.aspx` 与 `teacher/courseedit.aspx` 的 AI 助手都属于编辑页中的次级工具，默认展开会挤占教师首屏编辑空间；最小修复是保留现有面板结构与业务链路，只补页面局部折叠契约。`teacher/courseedit.aspx` 的瞬时反馈也不应继续混用旧 feedback section 与浏览器 `alert(...)`；最小收口是移除旧 feedback 区并统一改为页面内 modal，同时保留 `window.confirm(...)` 作为需要教师明确确认的动作边界。
- [quick 260420-dsm]: `teacher/teachermanage` 报错的根因不是页面自己新增了临时 `Sseat` 列，而是 `App_Code/Dal/Students.cs` 多处已经直接查询 `Students.Sfixedip/Sseat`，但 `sql/learnsite.sql` 仍未创建这些字段，且 `_DbMigrations` 也未登记 `UpdateTable1830()`；最小成体系修复是同时补齐 fresh init 脚本与一个受管 repair migration，避免新库和旧库继续 schema 漂移。
- [quick 260420-dip]: `student/description.aspx` 图片尺寸异常不是单一的 Student 主题全局 `img` 规则问题；页面自身还用内联 CSS 和 `fixImages()` 把正文图片恢复成原始尺寸。最小修复应只落在该页本身，把 `#Mcontent` 图片统一限制为 `max-width: 500px`，并停止脚本写死原始像素宽高。
- [quick 260420-nqd]: `teacher/systeminfo.aspx` 的“网站平台版本”字段虽然前半段使用了 `CurrentBuildInfo().Version`，但后半段又拼接了 `WordProcess.SysVerUpdate()` 的硬编码日期；这会把 `release.log` 版本真值与旧更新日期混在一起。最小修复应仅显示 `LearnSite` 与 `buildInfo.Version`，不再混入无关版本来源。
- [quick 260430-wrq]: `teacher/missionadd.aspx` 的 KindEditor “插入文件 / web视频” 若继续依赖挂到 `body` 的 `.ke-dialog`，仍会被 Teacher 全局按钮和输入框样式污染；最小稳定修复是切到页面内 modal，同时继续复用原 `upload_json.aspx` 上传契约，并用源码级回归断言阻止回退。
- [quick 260501-eh9]: `teacher/missionedit.aspx` 的 KindEditor 图片与 web 视频入口同样会受 Teacher 全局样式污染；最小稳定修复是复用 `missionadd` 已验证的页面内 modal 模式，只替换图片与视频交互层，同时保持 `syncContent()`、Markdown 导入、WangEditor 和 Vditor 现有保存链路不变。
- [quick 260519-txq]: `b38oVUSQ4` 在本仓库中只作为 design-source 使用；最小正确落地是把 preset decode 结果翻译成显式 shared CSS tokens，并先接入 `teacher/Teach.master` 与 `student/Scm.master`，而不是引入 shadcn runtime、`components.json` 或 registry 源码。
- [quick 260519-ukl]: 在 `260519-txq` 已建立的 shared baseline 之上，剩余系统母版页也必须显式接入同一份 baseline CSS；最小正确落地是把 `manager/Manage.master`、`student/Stud.master`、`profile/Pf.master` 与 `lessons/prescm.master` 纳入同一套 shell-scoped token 体系，而不是继续维持分散硬编码壳层常量。
- [quick 260519-uyo]: `openLessonModal(...)` 的根因是调用方分散、定义却只内联在 `teacher/teachermanage.aspx`；最小正确修复是把 helper 收口到共享 JS 并由 `teacher/Teach.master` 统一预加载，同时保留 TinyBox 缺失时的导航兜底与既有弹窗参数契约。
- [quick 260519-vab]: 教师端共享脚本的同类风险需要按“caller/provider/load-path”三元关系审计；当前除已修复的 `openLessonModal` 外，没有证据表明还存在新的“共享 caller 依赖单页 inline provider”断裂，因此本轮以 audit-only 收口，不扩大为代码重构。
- [quick 260519-vm3]: `notifyLessonModalSuccess` 同时被 lesson modal 与 attitude modal 两套 helper 导出，会在 `teacher/start.aspx` 同页加载时发生 load-order 覆盖；最小正确修复是按 modal family 拆成独立 success callback 名称，并让各 iframe 子页改为优先调用所属 family 的新回调，同时保留子页侧最小 fallback 以覆盖父页缓存过渡。
- [quick 260519-wst]: `teacher/start.aspx` 与 `js/start.js` 的所谓“重复逻辑”并不是两份活跃实现并存，而是后者根本没有被任何 teacher 页面加载；最小正确收口不是重新接入这份半成品脚本，而是删除未接入死代码，并继续把 `teacher/start.aspx` 页内 helper 视为当前唯一运行时来源。
- [quick 260519-w99]: `student/chat.aspx` 当前会按页面协议自动切换 `ws://` 或 `wss://`，但内嵌 `ChatServer` 只实现了明文 `TcpListener` WebSocket；因此 Windows/IIS/HTTPS 场景下最可疑的根因是 `wss://<host>:8188` 与服务端缺失 TLS 支持不匹配，其次才是启动失败、8188 端口暴露和 IIS AppPool 生命周期问题。
- [quick 260519-woa]: `student/chat.aspx` 的最小正确修复不是在本轮硬补 WSS/TLS，而是保留 HTTP/Linux 的原生 `ws://8188`，同时为 HTTPS 页面显式切到同源 polling fallback；这样 Windows IIS 下不再停在“未连接聊天服务器”，且不破坏现有 Linux 实时聊天链路。
- [quick 260519-x2y]: 在 `260519-woa` 已完成传输兼容修复后，最小正确收口是把聊天运行模式直接暴露在 `student/chat.aspx` 状态栏中，明确区分“实时 WebSocket”“HTTPS 兼容轮询”和“兼容模式失败”，而不是继续扩改 websocket/polling 业务链路。
- [quick 260524-cia]: 静态在线思维导图继续复用 `exportData('json')` 与现有 `.km` 上传契约，新增本地 Blob 下载并在帮助页明确“保存半成品后再导入课堂”的教师工作流。

### Pending Todos

- None.

### Blockers/Concerns

- Mixed publish and composed runtime wiring still need authenticated browser/database UAT against a real teacher session.

### Quick Tasks Completed

| # | Description | Date | Commit | Directory |
|---|-------------|------|--------|-----------|
| 260412-mst | 美化 teacher/missionshow.aspx 中 Markdown 渲染和 Reveal 演示文稿卡片右侧的开关按钮 | 2026-04-12 | - | [260412-mst-missionshow-toggle-polish](./quick/260412-mst-missionshow-toggle-polish/) |
| 260412-ahe | 美化 teacher/courseedit.aspx 中的活动计划助手区域：移动到内容编辑器右侧；美化学案名称、学案分类、授课年级区块并调整 select/input 尺寸；切换到 vditor 时自动进入分屏预览状态 | 2026-04-11 | fd9a3bc | [260412-ahe-teacher-courseedit-aspx-select-input-vdi](./quick/260412-ahe-teacher-courseedit-aspx-select-input-vdi/) |
| 260415-utj | 美化teacher/workcheck.aspx中的组件，特别是等级分布部分 | 2026-04-15 | - | [260415-utj-teacher-workcheck-aspx](./quick/260415-utj-teacher-workcheck-aspx/) |
| 260416-smt | 排查并修复 student/showmission.aspx 页面样式不正常，确认并收敛 Student 主题自动注入的页面专用 CSS 污染 | 2026-04-16 | - | [260416-smt-student-showmission-theme-css-scope](./quick/260416-smt-student-showmission-theme-css-scope/) |
| 260416-smr | 修复 student/showmission.aspx 页面中“操作面板”被 Student 主题遗留 `#showcontent` 布局规则覆盖后未稳定显示在右侧的问题 | 2026-04-16 | - | [260416-smr-student-showmission-right-sidebar](./quick/260416-smr-student-showmission-right-sidebar/) |
| 260416-smi | 修复 student/showmission.aspx 页面“交互式内容渲染”开关文案变化但图像状态未同步的问题 | 2026-04-16 | - | [260416-smi-student-showmission-interactive-toggle-sync](./quick/260416-smi-student-showmission-interactive-toggle-sync/) |
| 260416-sms | 检查并修复 student/showmission.aspx 页面其余开关控件的 UI 状态同步问题 | 2026-04-16 | - | [260416-sms-student-showmission-toggle-ui-sync](./quick/260416-sms-student-showmission-toggle-ui-sync/) |
| 260416-smu | 重构 student/showmission.aspx 页面右侧作品提交区，优化状态层级、已提交提示与上传交互反馈 | 2026-04-16 | - | [260416-smu-student-showmission-upload-panel-refresh](./quick/260416-smu-student-showmission-upload-panel-refresh/) |
| 260416-smv | 美化 student/showmission.aspx 右侧“上传入口”中的“选择文件并提交”按钮，统一为更现代的上传按钮样式 | 2026-04-16 | - | [260416-smv-student-showmission-upload-button-polish](./quick/260416-smv-student-showmission-upload-button-polish/) |
| 260416-smw | 修复 student/showmission.aspx 右侧上传按钮因 KindEditor 结构与 CSS 选择器过宽产生的“双层按钮”观感 | 2026-04-16 | - | [260416-smw-student-showmission-upload-button-double-layer-fix](./quick/260416-smw-student-showmission-upload-button-double-layer-fix/) |
| 260416-smx | 调整 student/showmission.aspx 顶部学案导航区域文字尺寸，提升“首页 / word作业 / 返回”的可读性 | 2026-04-16 | - | [260416-smx-student-showmission-top-nav-font-size](./quick/260416-smx-student-showmission-top-nav-font-size/) |
| 260417-smy | 继续优化 student/showmission.aspx 顶部学案导航样式，提升文字尺寸、字重、间距与激活态比例 | 2026-04-17 | - | [260417-smy-student-showmission-top-nav-proportion-polish](./quick/260417-smy-student-showmission-top-nav-proportion-polish/) |
| 260417-cnh | 修复 teacher/courseedit.aspx 三种编辑器保存链路，确保 Vditor Markdown 与 KindEditor/WangEditor 的修改都能真正持久化 | 2026-04-17 | 6a55df2 | [260417-cnh-teacher-courseedit-aspx-vditor-markdown](./quick/260417-cnh-teacher-courseedit-aspx-vditor-markdown/) |
| 260417-d9e | 优化 teacher/missionedit.aspx 保存反馈显隐，并增加 Markdown 文档导入到 Vditor 的覆盖式导入能力 | 2026-04-17 | 6cbc24b | [260417-d9e-teacher-missionedit-aspx-1-2-markdown-ma](./quick/260417-d9e-teacher-missionedit-aspx-1-2-markdown-ma/) |
| 260417-dqn | 清理 260417-d9e 本地提交链中误带入的无关 .docx 文件 | 2026-04-17 | 86010ee | [260417-dqn-docx-git](./quick/260417-dqn-docx-git/) |
| 260417-epw | 修正 teacher/missionedit.aspx 中 Vditor 工具栏按钮圆角样式 | 2026-04-17 | cbea66c | [260417-epw-teacher-missionedit-aspx-vditor](./quick/260417-epw-teacher-missionedit-aspx-vditor/) |
| 260417-fwu | teacher/aiconfig.aspx页面中的导入 JSON 配置的导入按钮，文字和背景色一致，检查原因并修改为一个合适的背景色 | 2026-04-17 | 3c39957 | [260417-fwu-teacher-aiconfig-aspx-json](./quick/260417-fwu-teacher-aiconfig-aspx-json/) |
| 260417-gbz | teacher/aiconfig.aspx 导入 JSON 弹窗底部导入按钮文字仍不可见，检查原因并修复 | 2026-04-17 | 39416a3 | [260417-gbz-teacher-aiconfig-aspx-json](./quick/260417-gbz-teacher-aiconfig-aspx-json/) |
| 260417-ini | 修复 webform/preview.aspx 学案导航当前活动高亮 | 2026-04-17 | a9b9f38 | [260417-ini-webform-preview-aspx-id-ctl00-menuact-di](./quick/260417-ini-webform-preview-aspx-id-ctl00-menuact-di/) |
| 260417-iv7 | 学生学案导航中的首页入口换成另一种颜色，与其他学习活动明显区分 | 2026-04-17 | 98c93ec | [260417-iv7-student-nav-home-color](./quick/260417-iv7-student-nav-home-color/) |
| 260417-j28 | 课堂守则页面student/myrule.aspx 无法滚动下拉，主要考虑头部通过theme引入了过多多余的css导致 | 2026-04-17 | d361649 | [260417-j28-student-myrule-aspx-theme-css](./quick/260417-j28-student-myrule-aspx-theme-css/) |
| 260417-jcp | 课堂内容的主题应用栏目编辑出错，添加课堂内容选择主题应用后再次进入 teacher/pixelshow.aspx 会因 Mcategory 类型处理错误而编译失败 | 2026-04-17 | 90b2908 | [260417-jcp-teacher-pixelshow-aspx-mcategory](./quick/260417-jcp-teacher-pixelshow-aspx-mcategory/) |
| 260417-jid | 我想在所有页面切换到vditor的时候，都自动切换到分屏预览模式 | 2026-04-17 | d5e434b | [260417-jid-vditor](./quick/260417-jid-vditor/) |
| 260417-jvd | 检查所有存在vditor的页面，是否能够正常的保存内容 | 2026-04-17 | afb0256 | [260417-jvd-vditor](./quick/260417-jvd-vditor/) |
| 260417-vb4 | 我的webconfig中的sqlserver的密码修改了,我希望我的开发环境的docker数据库的密码也改成新的webconfig中的密码,确保能成功连接数据库 | 2026-04-17 | 5aedb1c | [260417-vb4-webconfig-sqlserver-docker-webconfig](./quick/260417-vb4-webconfig-sqlserver-docker-webconfig/) |
| 260418-d0w | 当新的系统初始化之后,或者升级之后,系统里会有两个admin用户,id不一样,检查原因,是什么地方重复添加了admin并修正 | 2026-04-18 | 1c91c26 | [260418-d0w-admin-id-admin](./quick/260418-d0w-admin-id-admin/) |
| 260418-fim | 在student/的页面中的scm-nav-items中的li是学案的活动的导航链接,有的活动的名称过长,我需要在这里进行一个过长的学案名称的截断的处理,最多保留10个中文字符,超出的截断,然后显示... | 2026-04-18 | de6e20b | [260418-fim-student-scm-nav-items-li-10](./quick/260418-fim-student-scm-nav-items-li-10/) |
| 260418-guk | 优化 student 学案导航标题截断规则：中文按 1 个字符计，英文/数字/半角符号按半角宽度折算，在 student/Scm.master 中实现更精细的截断并保持现有导航行为不变 | 2026-04-18 | f25e411 | [260418-guk-student-1-student-scm-master](./quick/260418-guk-student-1-student-scm-master/) |
| 260418-hb3 | 在teacher/aiconfig.aspx存在几个问题,1,弹出的设置AI Provider的编辑的Modal中,api-key并没有被有效的保存,保存成了掩码,2,按钮的样式有问题,可能被其他无关的css引入干扰了;3,在windows下提示错误,错误截图在用户提供的截图中 | 2026-04-18 | ff24947 | [260418-hb3-teacher-aiconfig-aspx-1-ai-provider-moda](./quick/260418-hb3-teacher-aiconfig-aspx-1-ai-provider-moda/) |
| 260418-llo | 收紧 teacher/aiconfig.aspx 中 AI Provider 编辑弹窗测试连接与保存按钮的背景色样式覆盖 | 2026-04-18 | c398f41 | [260418-llo-ai-modal](./quick/260418-llo-ai-modal/) |
| 260418-lt1 | 调整 teacher/aiconfig.aspx 中 AI Provider 编辑弹窗测试连接与保存按钮的局部背景色 | 2026-04-18 | 80bc8e2 | [260418-lt1-ai-provider](./quick/260418-lt1-ai-provider/) |
| 260418-m34 | 重新梳理版本检测与发布写入 release.log 的流程，并同步更新 CONTRIBUTING.md | 2026-04-18 | 5c18283 | [260418-m34-https-gitee-com-nylon26-openlearnsite-re](./quick/260418-m34-https-gitee-com-nylon26-openlearnsite-re/) |
| 260418-mv0 | 将系统的新版本检测切换为仓库 raw release.log + update.json 方案 | 2026-04-18 | 4491b01, 2d12aea, d236285 | [260418-mv0-gitee-release-api-release-log-update-jso](./quick/260418-mv0-gitee-release-api-release-log-update-jso/) |
| 260418-nbf | 判断当前实例是否为较新的 dev 分支版本 | 2026-04-18 | a820ec0, dda804a, b37a37c | [260418-nbf-dev](./quick/260418-nbf-dev/) |
| 260418-r01 | 切换到 master 分支,然后按照 CONTRIBUTING.md 的约定发布一个新的 release,注意更新 release.log,主版本号改为 v2.0.1,后面按照约定跟上时间戳 | 2026-04-18 | pending | [260418-r01-release-2-0-1](./quick/260418-r01-release-2-0-1/) |
| 260419-dbi | 修复全新数据库初始化时先报缺库登录失败、再因 `Autonomic` 重复创建导致初始化失败的问题 | 2026-04-19 | pending | [260419-dbi-database-init-first-run-failure](./quick/260419-dbi-database-init-first-run-failure/) |
| 260420-sdc | 修复开发环境启动配置，确保 `web.config` 数据库密码变更后 `scripts/start_dev.sh` 能同步带起数据库与 Web 服务 | 2026-04-20 | pending | [260420-sdc-dev-startup-password-sync](./quick/260420-sdc-dev-startup-password-sync/) |
| 260420-qmh | 将 `teacher/missionadd.aspx` 和 `teacher/courseedit.aspx` 的 AI 助手改为默认折叠，并将 `courseedit` 反馈统一改为 modal | 2026-04-20 | pending | [260420-qmh-teacher-ai-panel-collapse-modal-feedback](./quick/260420-qmh-teacher-ai-panel-collapse-modal-feedback/) |
| 260420-dsm | 修复 `Students` 座位相关字段缺失，避免 `teacher/teachermanage` 因 `Sfixedip` / `Sseat` 无效而报错 | 2026-04-20 | - | [260420-dsm-students-seat-schema-repair](./quick/260420-dsm-students-seat-schema-repair/) |
| 260420-dip | 修复 `student/description.aspx` 页面正文图片被全局样式与本页反向覆盖后无法稳定限制宽度的问题 | 2026-04-20 | - | [260420-dip-student-description-image-max-width](./quick/260420-dip-student-description-image-max-width/) |
| 260420-nqd | 检查 `teacher/systeminfo.aspx` 页面中的网站平台版本来源并修正为正确来源 | 2026-04-20 | df87cb1, 35a5710, 78f0a47 | [260420-nqd-teacher-systeminfo-aspx](./quick/260420-nqd-teacher-systeminfo-aspx/) |
| 260421-fyl | 修复 student/mxgraph.aspx 页面控制台提示保存失败 | 2026-04-21 | 38acb55 | [260421-fyl-student-mxgraph-aspx](./quick/260421-fyl-student-mxgraph-aspx/) |
| 260430-wrq | 按 CONTRIBUTING.md 创建 fix 分支，并用页面内 modal 替换 teacher/missionadd.aspx 的 KindEditor 插入文件与 web 视频弹窗 | 2026-04-30 | ed26919, c1d658d, 3474f67 | [260430-wrq-contributing-md-ije81r-issue-teacher-mis](./quick/260430-wrq-contributing-md-ije81r-issue-teacher-mis/) |
| 260501-eh9 | teacher/missionedit.aspx页面中的上传图片,视频中这几个弹窗,也使用teacher/missionadd.aspx中的modal弹窗的方式处理,保持原来的行为 | 2026-05-01 | 4ba000e, e4fec68, 8ae62c4 | [260501-eh9-teacher-missionedit-aspx-teacher-mission](./quick/260501-eh9-teacher-missionedit-aspx-teacher-mission/) |
| 260504-vhb | 修复 student/program.aspx 模拟学生页面中丢失的线上活动开关按钮 (#IJKUQE) | 2026-05-04 | a10c7d6 | [260504-vhb-student-program-aspx-css](./quick/260504-vhb-student-program-aspx-css/) |
| 260504-wbh | 修复 courseedit.aspx 中 style 标签导致编辑器误切换为 Vditor (#IJKU3N) | 2026-05-04 | 98af53d | [260504-wbh-courseedit-aspx-style-kindeditor-vditor](./quick/260504-wbh-courseedit-aspx-style-kindeditor-vditor/) |
| 260505-lqg | 优化 teacher/workcheck.aspx 去除宽度限制并改用矩形评价标志 (#IJJZ64) | 2026-05-05 | 9591a7c | [260505-lqg-contributing-md-id-ijjz64-issue-teacher-](./quick/260505-lqg-contributing-md-id-ijjz64-issue-teacher-/) |
| 260507-u18 | 在exam.aspx中添加"从旧版学案中导入试题"按钮，解析Course.xml转换为examData JSON格式 | 2026-05-07 | afa65d9 | [260507-u18-webform-exam-aspx-course-xml-survey-surv](./quick/260507-u18-webform-exam-aspx-course-xml-survey-surv/) |
| 260507-ue3 | 在ImportCourse.cs中添加Survey/SurveyQuestion/SurveyItem的ZIP包导入支持 | 2026-05-07 | 897ef83 | [260507-ue3-exam-aspx-xml-teacher-course-aspx-zip-co](./quick/260507-ue3-exam-aspx-xml-teacher-course-aspx-zip-co/) |
| 260507-ura | 修复ZIP导入图片文件路径处理+Survey路径替换+导入进度提示 | 2026-05-07 | ed3d31d | [260507-ura-zip-store-course-xml-img-src-zip-store](./quick/260507-ura-zip-store-course-xml-img-src-zip-store/) |
| 260509-t0e | 学生页面导航中的小图标样式需要和教师上课页面中呈现的样式一致 | 2026-05-09 | dfe819d | [260509-t0e-student-nav-icon-consistency](./quick/260509-t0e-student-nav-icon-consistency/) |
| 260519-txq | 将 shadcn preset `b38oVUSQ4` 落成 Web Forms 可执行的系统级 UI baseline，并接入 teacher/student 两个主壳层 | 2026-05-19 | 92358b13, d9d23989, 6de98513 | [260519-txq-shadcn-preset-b38ovusq4-ui](./quick/260519-txq-shadcn-preset-b38ovusq4-ui/) |
| 260519-ukl | 将 shadcn preset `b38oVUSQ4` baseline 扩展到剩余系统 master shells，覆盖 manager、student dashboard、profile 与 preview 壳层 | 2026-05-19 | 7ece7811, 15105a6e | [260519-ukl-shadcn-preset-b38ovusq4-baseline-master-](./quick/260519-ukl-shadcn-preset-b38ovusq4-baseline-master-/) |
| 260519-uyo | 修复教师页 `openLessonModal(...)` 缺失，将 helper 提取到共享 JS 并由 Teach.master 统一加载 | 2026-05-19 | f2f48de2, ba2fe617 | [260519-uyo-uncaught-referenceerror-openlessonmodal-](./quick/260519-uyo-uncaught-referenceerror-openlessonmodal-/) |
| 260519-vab | 审计教师端共享脚本对页内私有全局函数的隐式依赖，并确认除 `openLessonModal` 外无新增同模式故障 | 2026-05-19 | 278a567f | [260519-vab-audit-teacher-shared-script-hidden-globa](./quick/260519-vab-audit-teacher-shared-script-hidden-globa/) |
| 260519-vm3 | 拆分教师端 lesson/attitude modal 成功回调命名，移除 `notifyLessonModalSuccess` 的共享重名覆盖 | 2026-05-19 | d5775ff3, 36281c6f | [260519-vm3-unify-teacher-modal-success-callback-nam](./quick/260519-vm3-unify-teacher-modal-success-callback-nam/) |
| 260519-wst | 删除 `teacher/start.aspx` 对应的未接入重复脚本 `js/start.js`，保留当前页内 helper 作为唯一运行时来源 | 2026-05-19 | a32ca028 | [260519-wst-remove-dead-start-js](./quick/260519-wst-remove-dead-start-js/) |
| 260519-w99 | 排查 `/student/chat.aspx` 在 Windows 下提示未连接聊天服务器、Linux 下正常的可能原因 | 2026-05-19 | 1cbcdff2 | [260519-w99-student-chat-aspx-windows-linux](./quick/260519-w99-student-chat-aspx-windows-linux/) |
| 260519-woa | 修复 `/student/chat.aspx` 在 Windows HTTPS/IIS 下的聊天兼容问题，保留 Linux WebSocket 并增加 polling fallback | 2026-05-19 | 3faf260f | [260519-woa-student-chat-aspx-windows-https-iis-linu](./quick/260519-woa-student-chat-aspx-windows-https-iis-linu/) |
| 260519-x2y | 增强 `/student/chat.aspx` 聊天状态栏的模式可见性，明确区分实时 WebSocket 与 HTTPS 兼容轮询 | 2026-05-19 | 234ecfad | [260519-x2y-student-chat-aspx-websocket-https](./quick/260519-x2y-student-chat-aspx-websocket-https/) |
| 260524-c2r | 在教师后台teacher/chatmanage.aspx看不到学生发过的消息记录。希望在这里增加一个可以让老师管理全班学生聊天记录的功能 | 2026-05-24 | 493ba7ff, 533f1d5e, 0d68c9f4, e4c9b640, 60700e68 | [260524-c2r-teacher-chatmanage-aspx](./quick/260524-c2r-teacher-chatmanage-aspx/) |
| 260524-cia | 在 `teacher/helper.aspx` 静态链接区补齐流程图/在线思维导图“保存到本地后导入课堂”说明，并为 `plugins/km/test.html` 增加可上传回课堂的 `.km` 本地保存按钮 | 2026-05-24 | d3053514, aa08b90a, 80f1b525 | [260524-cia-teacher-helper-aspx](./quick/260524-cia-teacher-helper-aspx/) |
| 260524-ctq | 修复 `plugins/km/test.html` 中 `.km` 下载链接因 Promise 返回值导致的默认跳顶风险 | 2026-05-24 | b610fd26, 61ea5201 | [260524-ctq-plugins-km-test-html-onclick-return-down](./quick/260524-ctq-plugins-km-test-html-onclick-return-down/) |
| 260524-d1p | 修复 `teacher/chatmanage.aspx` 在 Mono/WebForms 下因 `runat="server"` 的 `<input type="date">` 无法映射控件类型而触发的页面解析错误 | 2026-05-24 | f3fab29a | [260524-d1p-teacher-chatmanage-aspx-mono-webforms-ru](./quick/260524-d1p-teacher-chatmanage-aspx-mono-webforms-ru/) |
| 260524-d5b | 补齐学案编辑中的上传文件空间复用能力，支持从已上传资源中重新插入图片/视频/附件，并修复视频插入后在课堂内容区不可见的问题 | 2026-05-24 | 3671b22c | [260524-d5b-lesson-editor-upload-library-video-insert](./quick/260524-d5b-lesson-editor-upload-library-video-insert/) |

## Session Continuity

Last session: 2026-05-30T00:19:47.480Z
Stopped at: context exhaustion at 75% (2026-05-30)
Resume file: None
