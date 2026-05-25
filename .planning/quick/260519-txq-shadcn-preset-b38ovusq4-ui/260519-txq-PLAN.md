---
phase: quick-260519
plan: txq
type: execute
wave: 1
depends_on: []
files_modified:
  - .planning/phases/12-remove-global-theme/12-UI-SPEC.md
  - .planning/quick/260519-txq-shadcn-preset-b38ovusq4-ui/260519-txq-shadcn-b38ovusq4-baseline.md
  - css/theme/shared/shadcn-b38ovusq4-baseline.css
  - teacher/Teach.master
  - student/Scm.master
autonomous: true
requirements: []
must_haves:
  truths:
    - "仓库内有一个明确引用 shadcn preset `b38oVUSQ4` 的 brownfield UI baseline，而不是口头约定。"
    - "Teacher 与 Student 两个主壳层都显式加载同一份 baseline 样式源。"
    - "新的 baseline 通过 CSS tokens 影响壳层色彩、圆角、阴影与焦点语义，不引入 React/shadcn 运行时。"
  artifacts:
    - path: ".planning/quick/260519-txq-shadcn-preset-b38ovusq4-ui/260519-txq-shadcn-b38ovusq4-baseline.md"
      provides: "将 preset `b38oVUSQ4` 翻译为 Web Forms 可执行设计基线的说明"
    - path: "css/theme/shared/shadcn-b38ovusq4-baseline.css"
      provides: "系统级 UI design tokens 与壳层语义变量"
    - path: "teacher/Teach.master"
      provides: "Teacher shell baseline 样式入口"
    - path: "student/Scm.master"
      provides: "Student lesson shell baseline 样式入口"
  key_links:
    - from: "preset b38oVUSQ4"
      to: "css/theme/shared/shadcn-b38ovusq4-baseline.css"
      via: "手动 token 映射，不执行 shadcn init/apply"
    - from: "css/theme/shared/shadcn-b38ovusq4-baseline.css"
      to: "teacher/Teach.master, student/Scm.master"
      via: "master head 显式 link + shell class"
---

<objective>
把 shadcn preset `b38oVUSQ4` 落成这个 Web Forms 仓库可复用的系统级 UI baseline。

Purpose: 当前仓库不是 React/shadcn 工程，也没有 `components.json`，因此不能把 preset 当成可直接 `apply` 的实现方案；本计划要把它转译为 brownfield 可执行的 design contract + shared CSS token baseline，并先接入 teacher/student 两个核心壳层。

Output: 一份 preset→Web Forms 的基线说明、一份共享 baseline CSS、以及 `teacher/Teach.master` 与 `student/Scm.master` 的显式接入。
</objective>

<execution_context>
@/home/wuxf/.config/opencode/get-shit-done/workflows/execute-plan.md
@/home/wuxf/.config/opencode/get-shit-done/templates/summary.md
</execution_context>

<context>
@.planning/STATE.md
@.planning/phases/12-remove-global-theme/12-UI-SPEC.md
@teacher/Teach.master
@student/Scm.master

<interfaces>
From `teacher/Teach.master`:
```aspx
<link href="~/css/theme/teacher/StyleSheet.css" runat="server" rel="stylesheet" type="text/css" />
<asp:ContentPlaceHolder id="head" runat="server">
</asp:ContentPlaceHolder>
<body ... class="bg-slate-50 font-sans text-slate-800 ...">
```

From `student/Scm.master`:
```aspx
<link href="~/css/theme/student/StyleSheet.css?ver=621" runat="server" rel="stylesheet" type="text/css" />
<asp:ContentPlaceHolder ID="HeadContent" runat="server"></asp:ContentPlaceHolder>
<body ... style="margin:0; background:#f8fafc; ...">
```

From `.planning/phases/12-remove-global-theme/12-UI-SPEC.md`:
```md
| Tool | none |
| Preset | not applicable |
| Component library | none — legacy ASP.NET Web Forms + explicit CSS |
| Registry | none | 
```

执行时要保留 Phase 12 的核心约束：不把仓库改造成 React/shadcn project，不引入 registry 组件源码，只把 preset 作为 design-source，并把结果沉淀为显式 CSS ownership。
</interfaces>
</context>

<tasks>

<task type="auto">
  <name>Task 1: 固化 preset 到 brownfield 设计契约</name>
  <files>.planning/phases/12-remove-global-theme/12-UI-SPEC.md, .planning/quick/260519-txq-shadcn-preset-b38ovusq4-ui/260519-txq-shadcn-b38ovusq4-baseline.md</files>
  <action>
    1. 先运行 `npx shadcn@latest preset decode b38oVUSQ4 --json` 获取 preset 原始结构，但不要运行 `init` / `apply`，因为本仓库没有 `components.json`，且用户要的是设计基准，不是把 Web Forms 伪装成 shadcn project。
    2. 新建 `.planning/quick/260519-txq-shadcn-preset-b38ovusq4-ui/260519-txq-shadcn-b38ovusq4-baseline.md`，明确记录：preset code、decode 摘要、与 Phase 12 现有颜色/字体/间距契约的映射、哪些值直接采用、哪些值需要为了 brownfield 壳层保留现有深色渐变头部而做语义映射。
    3. 更新 `.planning/phases/12-remove-global-theme/12-UI-SPEC.md` 的 `Design System` 与 `Registry Safety` 段落：把 `Preset` 从 `not applicable` 改成 `b38oVUSQ4 (design-source only)`，并明确写出“no `components.json`, no shadcn `apply`, no registry source import; preset is translated into explicit CSS tokens for Web Forms shells”。
    4. 保持 Phase 12 的“显式 CSS 加载、禁止全局污染、壳层保留”原则不变，只改变设计基线来源，避免与已批准的 UI-SPEC 自相矛盾。
  </action>
  <verify>
    <automated>npx shadcn@latest preset decode b38oVUSQ4 --json && grep -n "b38oVUSQ4\|design-source only\|components.json\|registry" .planning/phases/12-remove-global-theme/12-UI-SPEC.md .planning/quick/260519-txq-shadcn-preset-b38ovusq4-ui/260519-txq-shadcn-b38ovusq4-baseline.md</automated>
  </verify>
  <done>仓库内有一份可追溯的 preset 转译说明，且 Phase 12 UI-SPEC 已正式承认 `b38oVUSQ4` 是当前系统 UI baseline 的来源之一。</done>
</task>

<task type="auto">
  <name>Task 2: 创建系统级 baseline token 样式文件</name>
  <files>css/theme/shared/shadcn-b38ovusq4-baseline.css</files>
  <action>
    1. 新建 `css/theme/shared/shadcn-b38ovusq4-baseline.css`，只放 design tokens 与壳层语义变量，不写任何无作用域的 `html`、`body`、`button`、`input` 全局重置，继续遵守 Phase 12 的防污染约束。
    2. 文件至少定义一组稳定 tokens：`--ui-background`、`--ui-surface`、`--ui-surface-muted`、`--ui-foreground`、`--ui-muted-foreground`、`--ui-primary`、`--ui-primary-foreground`、`--ui-border`、`--ui-ring`、`--ui-radius-sm/md/lg`、`--ui-shadow-sm/md`。颜色和圆角来自 `b38oVUSQ4` decode 结果，命名改为本仓库可长期复用的语义名。
    3. 在同一文件里补壳层别名，例如 `.teacher-shell` / `.student-shell` 下的 `--shell-header-gradient`、`--shell-card-radius`、`--shell-card-shadow`、`--shell-nav-active-bg`、`--shell-nav-active-fg`，让现有 master 页可以只替换壳层常量，不需要立刻重写全部页面 CSS。
    4. 文件顶部注释写清楚：源 preset 为 `b38oVUSQ4`、此文件是 Web Forms baseline bridge、后续页面级样式应优先消费这些 tokens，而不是再散落新的硬编码色值。
  </action>
  <verify>
    <automated>grep -n -- "--ui-background\|--ui-primary\|--ui-ring\|--ui-radius-md\|--shell-header-gradient\|--shell-nav-active-bg" css/theme/shared/shadcn-b38ovusq4-baseline.css</automated>
  </verify>
  <done>共享 baseline CSS 已存在，且包含 preset 映射后的系统 tokens 与 Teacher/Student 壳层语义变量。</done>
</task>

<task type="auto">
  <name>Task 3: 把 baseline 接入核心 master shells</name>
  <files>teacher/Teach.master, student/Scm.master</files>
  <action>
    1. 在 `teacher/Teach.master` 和 `student/Scm.master` 的 `<head>` 中显式引入 `~/css/theme/shared/shadcn-b38ovusq4-baseline.css`，顺序放在各自 `StyleSheet.css` 之后、页面级 `ContentPlaceHolder` 之前，让 baseline 先定义 tokens，再由页面 CSS 细化。
    2. 给两个 master 的 `<body>` 增加稳定壳层 class：`teacher-shell`、`student-shell`。不要改现有 `StylesheetTheme` 或页面占位符契约。
    3. 把两份 master 内当前最核心的壳层硬编码值替换为 token 消费：至少覆盖顶部 header/background、主内容卡片圆角/阴影、导航 active 态色值、关键 focus/hover 语义。只替换壳层常量，不扩大到页面级 feature CSS，避免一次性引发 brownfield 大回归。
    4. `teacher/Teach.master` 当前 `head` placeholder 仍是 `id="head"`，本 quick task 不做大范围 placeholder 迁移；只把 baseline 接入现有 teacher/student 主壳层，确保最小改动即可让新 baseline 真正生效。
  </action>
  <verify>
    <automated>grep -n "shadcn-b38ovusq4-baseline.css\|teacher-shell\|student-shell\|var(--ui-\|var(--shell-" teacher/Teach.master student/Scm.master</automated>
  </verify>
  <done>Teacher 与 Student 主壳层都加载了同一份 baseline 文件，并开始消费统一 tokens，而不是继续只靠分散硬编码维持视觉基线。</done>
</task>

</tasks>

<threat_model>
## Trust Boundaries

| Boundary | Description |
|----------|-------------|
| shadcn preset metadata → local planning artifacts | 外部 CLI 输出只作为设计来源，不能直接生成运行时代码 |
| shared baseline CSS → legacy master pages | 新 token 会影响多个页面壳层，必须限制在 shell 级语义，不做全局 reset |

## STRIDE Threat Register

| Threat ID | Category | Component | Disposition | Mitigation Plan |
|-----------|----------|-----------|-------------|-----------------|
| T-txq-01 | T | preset decode ingestion | mitigate | 只记录 decode 结果并手动映射，不执行 `shadcn init/apply`，避免把不兼容脚手架写进 Web Forms 仓库 |
| T-txq-02 | D | shared baseline CSS | mitigate | 禁止在 baseline 文件里写无作用域的全局元素选择器，只暴露 tokens 和 shell 语义变量 |
| T-txq-03 | I | master shell styling | mitigate | 仅替换 header/card/nav 等壳层常量，保持页面级 feature CSS 与业务 DOM 契约不变，降低回归面 |
</threat_model>

<verification>
1. `npx shadcn@latest preset decode b38oVUSQ4 --json` 可成功输出 preset 信息，且仓库中已有对应的转译说明。
2. `teacher/Teach.master` 与 `student/Scm.master` 都能 grep 到 baseline stylesheet 引用、shell class、以及 `var(--ui-` / `var(--shell-` 的 token 消费。
3. `css/theme/shared/shadcn-b38ovusq4-baseline.css` 仅包含 token / shell 语义变量，不出现裸全局 reset。
</verification>

<success_criteria>
1. `b38oVUSQ4` 已被正式登记为本仓库当前 UI baseline 的 design-source，而不是停留在口头说明。
2. 仓库新增一份 shared baseline CSS，能作为后续 brownfield UI 改造的统一 token 来源。
3. Teacher 与 Student 两个核心壳层已接入该 baseline，系统 UI 基准开始由统一 tokens 驱动。
4. 全过程不引入 React/shadcn runtime、`components.json`、registry 组件源码或不兼容的 CLI apply 结果。
</success_criteria>

<output>
After completion, create `.planning/quick/260519-txq-shadcn-preset-b38ovusq4-ui/260519-txq-SUMMARY.md`
</output>
