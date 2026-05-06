---
quick_id: 260420-qmh
title: 将 teacher/missionadd.aspx 与 teacher/courseedit.aspx 的 AI 助手改为默认折叠，并统一改用 modal 展示反馈
status: ready
created: 2026-04-20
type: quick
files_expected:
  - teacher/missionadd.aspx
  - teacher/courseedit.aspx
  - teacher/courseedit.aspx.cs
  - App_Themes/Teacher/missionadd.css
  - App_Themes/Teacher/courseedit.css
  - js/missionadd.js
  - js/courseedit.js
  - Tests/TeacherRegressionTests/TeacherRegressionTests.cs
  - .planning/STATE.md
must_haves:
  - `teacher/missionadd.aspx` 中的 AI 教学助手与 `teacher/courseedit.aspx` 中的活动计划助手都改为可折叠面板，并默认处于折叠状态。
  - `teacher/courseedit.aspx` 原有 `course-edit-feedback` 区块移除，保存学案等反馈统一通过 modal 展示。
  - `courseedit.js` 中活动计划助手相关 `alert(...)` 提示统一改为页面内 modal，避免阻断式浏览器提示。
  - 保留现有 quick workflow gates：先记录计划，再做实现与验证，最后更新 `STATE.md`、summary 并形成原子提交。
verification:
  - git diff --check -- teacher/missionadd.aspx teacher/courseedit.aspx teacher/courseedit.aspx.cs App_Themes/Teacher/missionadd.css App_Themes/Teacher/courseedit.css js/missionadd.js js/courseedit.js Tests/TeacherRegressionTests/TeacherRegressionTests.cs .planning/quick/260420-qmh-teacher-ai-panel-collapse-modal-feedback/260420-qmh-PLAN.md
  - node -e "const fs=require('fs'); new Function(fs.readFileSync('js/missionadd.js','utf8')); new Function(fs.readFileSync('js/courseedit.js','utf8'));"
  - dotnet test Tests/TeacherRegressionTests/TeacherRegressionTests.csproj --framework net8.0 --filter "FullyQualifiedName~CourseEdit|FullyQualifiedName~Mission|FullyQualifiedName~TeacherRegressionTests"
---

# Quick Task 260420-qmh Plan

## Objective

把教师端两个 AI 辅助面板都收口成默认折叠的次级工具卡片，减少页面首屏占用；同时把
`teacher/courseedit.aspx` 中保存与活动计划助手的反馈从页面内 feedback 区或浏览器
`alert(...)` 统一替换为页面内 modal，保持同一套、更温和的反馈体验。

## Context

- @.planning/STATE.md
- @teacher/missionadd.aspx
- @teacher/courseedit.aspx
- @teacher/courseedit.aspx.cs
- @App_Themes/Teacher/missionadd.css
- @App_Themes/Teacher/courseedit.css
- @js/missionadd.js
- @js/courseedit.js
- @Tests/TeacherRegressionTests/TeacherRegressionTests.cs

- `teacher/missionadd.aspx` 当前 AI 教学助手默认展开，占据右侧完整高度，但尚无折叠入口。
- `teacher/courseedit.aspx` 的活动计划助手同样默认展开，且页面仍保留旧的
  `course-edit-feedback` 区块；脚本内大量反馈还在直接使用浏览器 `alert(...)`。
- 本次 quick 更适合复用页面内轻量 modal，而不是继续保留一套 feedback 区、一套 alert
  和另一套 toast 的混合状态。

## Task 1

<task type="auto">
  <name>将两个 AI 助手面板改为默认折叠的可展开卡片</name>
  <files>teacher/missionadd.aspx, teacher/courseedit.aspx, App_Themes/Teacher/missionadd.css, App_Themes/Teacher/courseedit.css, js/missionadd.js, js/courseedit.js</files>
  <action>在两个页面中为 AI 面板补充可点击的折叠头部和展开状态属性，默认折叠内容区与 footer；在对应 CSS 中补充折叠态视觉和移动端表现；在脚本中补充最小的 toggle 初始化与交互逻辑，不改动原有 AI 生成、复制、插入和活动计划业务链路。</action>
  <verify>
    <automated>git diff --check -- teacher/missionadd.aspx teacher/courseedit.aspx App_Themes/Teacher/missionadd.css App_Themes/Teacher/courseedit.css js/missionadd.js js/courseedit.js</automated>
    <automated>node -e "const fs=require('fs'); new Function(fs.readFileSync('js/missionadd.js','utf8')); new Function(fs.readFileSync('js/courseedit.js','utf8'));"</automated>
  </verify>
  <done>两个 AI 助手均默认折叠，教师可按需展开，不影响原有编辑器和 AI 请求流程。</done>
</task>

## Task 2

<task type="auto">
  <name>统一 courseedit 反馈为 modal 并移除旧 feedback 区</name>
  <files>teacher/courseedit.aspx, teacher/courseedit.aspx.cs, App_Themes/Teacher/courseedit.css, js/courseedit.js, Tests/TeacherRegressionTests/TeacherRegressionTests.cs</files>
  <action>移除 `course-edit-feedback` 区块，在页面内新增可复用 feedback modal；把保存学案服务端反馈和活动计划助手相关 `alert(...)` 提示都改为调用同一套 modal 展示，保留必须的 `window.confirm(...)` 确认语义；同时补源码级回归断言锁定默认折叠和 modal 反馈契约。</action>
  <verify>
    <automated>dotnet test Tests/TeacherRegressionTests/TeacherRegressionTests.csproj --framework net8.0 --filter "FullyQualifiedName~CourseEdit"</automated>
  </verify>
  <done>`courseedit` 页面不再出现旧 feedback 区或阻断式 alert 提示，改为统一 modal 反馈。</done>
</task>

## Success Criteria

- `teacher/missionadd.aspx` 的 AI 教学助手默认折叠，仍可展开并正常生成/复制/插入内容。
- `teacher/courseedit.aspx` 的活动计划助手默认折叠，仍可展开并正常生成/保存/恢复/发布草案。
- `teacher/courseedit.aspx` 不再渲染旧 `course-edit-feedback` 区块，保存学案和活动计划提示改为 modal。
- quick 计划、验证、summary、`STATE.md` 更新和原子提交完整保留。
