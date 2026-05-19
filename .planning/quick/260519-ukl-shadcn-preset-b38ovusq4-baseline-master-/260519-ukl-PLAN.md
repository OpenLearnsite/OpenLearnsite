---
phase: quick-260519-ukl
plan: ukl
type: execute
wave: 1
depends_on: []
files_modified:
  - css/theme/shared/shadcn-b38ovusq4-baseline.css
  - manager/Manage.master
  - student/Stud.master
  - profile/Pf.master
  - lessons/prescm.master
autonomous: true
requirements:
  - QUICK-260519-UKL-SHELL-BASELINE
must_haves:
  truths:
    - "剩余 4 个 master shells 都显式加载 b38oVUSQ4 baseline shared CSS。"
    - "manager、student dashboard、profile、lesson preview 壳层都通过 shell-scoped class 消费同一组语义 token。"
    - "现有页面级 CSS 占位符、脚本和导航行为保持不变，没有引入 shadcn runtime 或全局 reset。"
  artifacts:
    - path: "css/theme/shared/shadcn-b38ovusq4-baseline.css"
      provides: "manager / lightweight student shells 可复用的 shared semantic tokens"
    - path: "manager/Manage.master"
      provides: "manager shell baseline stylesheet wiring and token-based chrome"
    - path: "student/Stud.master"
      provides: "student dashboard shell baseline stylesheet wiring and token-based chrome"
    - path: "profile/Pf.master"
      provides: "profile shell baseline stylesheet wiring"
    - path: "lessons/prescm.master"
      provides: "lesson preview shell baseline stylesheet wiring"
  key_links:
    - from: "manager/Manage.master"
      to: "css/theme/shared/shadcn-b38ovusq4-baseline.css"
      via: "explicit <link runat=\"server\"> in <head>"
      pattern: "shadcn-b38ovusq4-baseline\\.css"
    - from: "student/Stud.master"
      to: "css/theme/shared/shadcn-b38ovusq4-baseline.css"
      via: "explicit <link> + body shell class"
      pattern: "student-shell|shadcn-b38ovusq4-baseline\\.css"
    - from: "profile/Pf.master, lessons/prescm.master"
      to: "css/theme/shared/shadcn-b38ovusq4-baseline.css"
      via: "lightweight shell class hookup"
      pattern: "student-shell|profile-shell|preview-shell"
---

<objective>
把 `b38oVUSQ4` baseline 从已接入的 `teacher/Teach.master`、`student/Scm.master`
扩展到剩余系统 master shells，并保持 Phase 12 的 shell-preservation 约束。

Purpose: 让 manager / student dashboard / profile / lessons preview 共享同一套显式
shell token 来源，继续清理旧主题隐式 CSS 依赖。
Output: 1 个小范围 token 扩展 + 4 个 master shell 的显式接线与最小壳层样式对齐。
</objective>

<execution_context>
@/home/wuxf/.config/opencode/get-shit-done/workflows/execute-plan.md
@/home/wuxf/.config/opencode/get-shit-done/templates/summary.md
</execution_context>

<context>
@.planning/STATE.md
@.planning/phases/12-remove-global-theme/12-UI-SPEC.md
@css/theme/shared/shadcn-b38ovusq4-baseline.css
@manager/Manage.master
@student/Stud.master
@profile/Pf.master
@lessons/prescm.master
@.planning/quick/260519-txq-shadcn-preset-b38ovusq4-ui/260519-txq-SUMMARY.md

<interfaces>
已落地的接线模式（直接复用，不再重新设计）：

From `teacher/Teach.master`:
```aspx
<link href="~/css/theme/shared/shadcn-b38ovusq4-baseline.css" runat="server" rel="stylesheet" type="text/css" />
<body onload="prettyPrint();" class="teacher-shell ..." style="background: var(--shell-surface); color: var(--ui-foreground);">
```

From `student/Scm.master`:
```aspx
<link href="~/css/theme/shared/shadcn-b38ovusq4-baseline.css" runat="server" rel="stylesheet" type="text/css" />
<body onload="prettyPrint();" class="student-shell" style="background:var(--shell-surface); color:var(--ui-foreground); ...">
```

Phase 12 CSS loading contract:
- `manager/Manage.master` 继续显式加载 `~/css/theme/teacher/StyleSheet.css` 与 tailwind utilities。
- `student/Stud.master` 继续显式加载 `~/css/theme/student/StyleSheet.css`、Font Awesome、TinyBox 与 tailwind utilities。
- `profile/Pf.master`、`lessons/prescm.master` 继续保留各自 page-level `HeadContent` 占位，不引入页面重构。
</interfaces>
</context>

<tasks>

<task type="auto">
  <name>Task 1: 为剩余 shells 补齐最小 baseline token 覆盖面</name>
  <files>css/theme/shared/shadcn-b38ovusq4-baseline.css</files>
  <action>在 shared baseline 中做最小扩展：把 manager shell 与轻量 student shells（`Stud.master`、`Pf.master`、`prescm.master`）纳入现有 `--ui-*` / `--shell-*` 语义 token 体系；若确实缺少支撑这些壳层的变量，只新增少量 shell 级 token（例如 card border / shell muted surface / lightweight header surface 这类壳层变量），并保持“design-source only”原则。禁止新增全局 `html/body/main/button/input` reset，禁止把任何单页选择器、业务组件样式或 React/shadcn runtime 产物带入 shared CSS。</action>
  <verify>
    <automated>rg -n "manager-shell|profile-shell|preview-shell|student-shell" css/theme/shared/shadcn-b38ovusq4-baseline.css</automated>
  </verify>
  <done>shared baseline 能为 4 个未接入 master 提供所需语义 token，且文件仍只承载 shared shell token / scoped shell rules，不扩散到页面级样式。</done>
</task>

<task type="auto">
  <name>Task 2: 把 baseline 显式接入剩余 4 个 master shells</name>
  <files>manager/Manage.master, student/Stud.master, profile/Pf.master, lessons/prescm.master</files>
  <action>按 `teacher/Teach.master` 与 `student/Scm.master` 已验证的模式接线：在 4 个 master 的 `<head>` 中显式引入 `~/css/theme/shared/shadcn-b38ovusq4-baseline.css`，且放在各自现有 shared theme CSS 之后、`HeadContent` 之前；给 `<body>` 或最外层 shell 容器补上稳定的 shell class，使 shared token 能落到对应壳层。对 `Manage.master` 与 `Stud.master` 中当前写死在 inline `<style>` 里的 shell chrome（header / sidebar / topbar / content card / hover / active / focus）仅做 token 化替换，保留原结构、脚本、导航项、TinyBox/Font Awesome 引用和 `HeadContent` 占位。`Pf.master` 与 `prescm.master` 只做轻量接线与必要的壳层背景/前景 token 落位，不改子页布局，不重写 `Menuact`、`ShowRoad`、登出或导航逻辑。</action>
  <verify>
    <automated>rg -n "shadcn-b38ovusq4-baseline\.css|manager-shell|student-shell|profile-shell|preview-shell|var\(--shell-|var\(--ui-" manager/Manage.master student/Stud.master profile/Pf.master lessons/prescm.master</automated>
  </verify>
  <done>4 个 master 都显式加载 baseline CSS；Manage/Stud 的壳层主视觉改为消费 shared token；Pf/prescm 也具备 shell class 与 baseline surface，且页面级占位、脚本与导航行为不变。</done>
</task>

</tasks>

<threat_model>
## Trust Boundaries

| Boundary | Description |
|----------|-------------|
| shared shell CSS → legacy master pages | shared token 进入多个历史母版页，若作用域过宽会产生跨页样式污染 |
| master shell chrome → page-level CSS | 壳层 token 化若覆盖过深，可能误伤页面私有布局和交互样式 |

## STRIDE Threat Register

| Threat ID | Category | Component | Disposition | Mitigation Plan |
|-----------|----------|-----------|-------------|-----------------|
| T-quick-260519-ukl-01 | T | `css/theme/shared/shadcn-b38ovusq4-baseline.css` | mitigate | 仅新增 shell-scoped token / selector；禁止引入 broad reset 与 page-specific selector，避免 shared CSS 篡改页面布局契约 |
| T-quick-260519-ukl-02 | D | `manager/Manage.master`, `student/Stud.master`, `profile/Pf.master`, `lessons/prescm.master` | mitigate | 接线时只替换 shell chrome 的颜色/阴影/圆角来源，不改 `HeadContent`、脚本、菜单和内容占位，降低页面样式失效风险 |
| T-quick-260519-ukl-03 | R | shell integration scope | accept | 本任务不引入鉴权、数据写入或外部输入处理；剩余风险主要是视觉回退，由源码 grep 与后续执行验收兜底 |
</threat_model>

<verification>
- `rg -n "shadcn-b38ovusq4-baseline\.css" manager/Manage.master student/Stud.master profile/Pf.master lessons/prescm.master` 应命中 4 个 master。
- `rg -n "var\(--shell-|var\(--ui-" manager/Manage.master student/Stud.master profile/Pf.master lessons/prescm.master` 应显示壳层样式已改为消费 shared token。
- 手工 diff 只应落在 shared baseline 与 4 个 master shell 文件，不出现页面级改造。</verification>

<success_criteria>
- 剩余 4 个 master shells 全部显式接入 `b38oVUSQ4` baseline。
- shared baseline 只增加支持这些壳层所需的最小 token / scoped rule，没有重新引入全局主题污染。
- `Manage.master`、`Stud.master` 的壳层视觉来源统一到 shared token；`Pf.master`、`prescm.master` 保持轻量接线与现有行为。
</success_criteria>

<output>
After completion, create `.planning/quick/260519-ukl-shadcn-preset-b38ovusq4-baseline-master-/260519-ukl-SUMMARY.md`
</output>
