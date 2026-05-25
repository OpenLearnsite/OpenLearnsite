---
phase: quick-260519-vab
plan: 01
type: execute
wave: 1
depends_on: []
files_modified:
  - .planning/quick/260519-vab-audit-teacher-shared-script-hidden-globa/260519-vab-AUDIT.md
  - .planning/quick/260519-vab-audit-teacher-shared-script-hidden-globa/260519-vab-SUMMARY.md
autonomous: true
requirements:
  - quick-260519-vab
must_haves:
  truths:
    - "审计范围内的 teacher 共享脚本都能明确追溯其全局依赖来源。"
    - "若没有新的隐藏全局依赖断裂，结果必须明确记录为 audit-only，无生产代码改动。"
    - "若发现同模式问题，审计结果必须给出具体 caller/provider 证据与最小修复点。"
  artifacts:
    - path: ".planning/quick/260519-vab-audit-teacher-shared-script-hidden-globa/260519-vab-AUDIT.md"
      provides: "teacher 共享脚本全局依赖矩阵与结论"
    - path: ".planning/quick/260519-vab-audit-teacher-shared-script-hidden-globa/260519-vab-SUMMARY.md"
      provides: "本次 quick 审计执行结果摘要"
  key_links:
    - from: "teacher/Teach.master"
      to: "js/lesson-modal.js"
      via: "共享预加载"
      pattern: "lesson-modal\\.js"
    - from: "js/course.js, js/works.js, js/student.js, js/start.js"
      to: "window.openLessonModal"
      via: "共享全局 helper"
      pattern: "openLessonModal\\s*\\("
    - from: "teacher/start.aspx"
      to: "js/attitude-modal.js"
      via: "页面专用 modal 注入"
      pattern: "attitude-modal\\.js"
---

<objective>
核对教师侧共享脚本是否仍存在“调用共享/跨页全局，但定义只藏在单页 inline script”这一类隐式依赖，并把结论沉淀成可复查审计结果。

Purpose: 延续 quick 260519-uyo 对 `openLessonModal(...)` 的修复，防止同模式问题继续潜伏在 teacher 共享脚本中。
Output: 一份带证据的审计矩阵；若无新增断裂，则以 audit-only 结束。
</objective>

<execution_context>
@/home/wuxf/.config/opencode/get-shit-done/workflows/execute-plan.md
@/home/wuxf/.config/opencode/get-shit-done/templates/summary.md
</execution_context>

<context>
@.planning/STATE.md
@teacher/Teach.master
@teacher/course.aspx
@teacher/works.aspx
@teacher/teachermanage.aspx
@teacher/start.aspx
@js/course.js
@js/works.js
@js/student.js
@js/start.js
@js/lesson-modal.js
@js/attitude-modal.js

<interfaces>
From `js/lesson-modal.js`:
```javascript
window.openLessonModal = function (url, title, width, height) { ... };
window.notifyLessonModalSuccess = function (shouldRefresh) { ... };
```

From `js/attitude-modal.js`:
```javascript
window.notifyLessonModalSuccess = function (shouldRefresh) { ... };
window.attitude = function (q, m, a, c) { ... };
window.attitudegroup = function (g, m, q, c) { ... };
```

Current evidence already established before execution:
- `js/course.js` / `js/works.js` / `js/student.js` / `js/start.js` all call `openLessonModal(...)`.
- `teacher/Teach.master` now loads `../js/lesson-modal.js`, so those callers have a shared provider.
- `teacher/start.aspx` loads `../js/attitude-modal.js`, but does **not** load `../js/start.js`; it still keeps `notsg(...)` inline.
- In the audited scope, no current caller has been proven to consume a global that exists only inline on a different page.
</interfaces>
</context>

<tasks>

<task type="auto">
  <name>Task 1: 生成 teacher 共享脚本全局依赖审计矩阵</name>
  <files>.planning/quick/260519-vab-audit-teacher-shared-script-hidden-globa/260519-vab-AUDIT.md</files>
  <action>基于已给定范围逐一建立“shared script caller → global symbol → provider source → loaded by → risk → action”矩阵。必须至少覆盖 `js/course.js`、`js/works.js`、`js/student.js`、`js/start.js`、`js/lesson-modal.js`、`js/attitude-modal.js` 以及对应的 `teacher/*.aspx` / `Teach.master` 载入关系。明确写出：`openLessonModal` 已由 `Teach.master` 统一提供；`start.aspx` 仍是页面内 `notsg(...)`；`attitude` / `attitudegroup` 来源于 `attitude-modal.js`；当前审计范围内若没有新的“跨页 inline-only provider”断裂，则结论必须写成“no additional breakage found”。不要扩展到 student/manager 或未列入范围的脚本。</action>
  <verify>
    <automated>rg -n "openLessonModal|notifyLessonModalSuccess|attitude|attitudegroup|notsg|no additional breakage found" ".planning/quick/260519-vab-audit-teacher-shared-script-hidden-globa/260519-vab-AUDIT.md"</automated>
  </verify>
  <done>审计文档能让后续执行者直接看到每个共享调用点依赖哪个全局、该全局从哪里加载、是否存在同模式断裂，以及是否需要修复。</done>
</task>

<task type="auto">
  <name>Task 2: 以 audit-only 结论收口本次 quick 任务</name>
  <files>.planning/quick/260519-vab-audit-teacher-shared-script-hidden-globa/260519-vab-SUMMARY.md</files>
  <action>若 Task 1 证明本次审计范围内没有新增同模式断裂，则不要改动任何生产代码，只在 `260519-vab-SUMMARY.md` 记录：已核对的 caller/provider 对、为何 `openLessonModal` 问题已被 quick 260519-uyo 消除、为何其余脚本当前不构成“共享脚本依赖单页 inline 全局”的现存故障。若 Task 1 意外发现新增断裂，也不要顺手做 broad refactor；在 summary 中写清具体 caller/provider 证据与最小修复文件，供后续单独 quick 跟进。</action>
  <verify>
    <automated>test -f ".planning/quick/260519-vab-audit-teacher-shared-script-hidden-globa/260519-vab-SUMMARY.md" &amp;&amp; rg -n "audit-only|openLessonModal|no additional breakage|caller|provider" ".planning/quick/260519-vab-audit-teacher-shared-script-hidden-globa/260519-vab-SUMMARY.md"</automated>
  </verify>
  <done>本次 quick 结果被明确收口为“无新增同模式故障”或“发现明确后续修复点”，且没有超出用户要求做额外前端重构。</done>
</task>

</tasks>

<threat_model>
## Trust Boundaries

| Boundary | Description |
|----------|-------------|
| browser page → shared global namespace | 多个 teacher 页面与共享脚本通过 `window.*` 交互，若 provider 来源不清会导致运行时 `ReferenceError` 或错误回调覆盖。 |

## STRIDE Threat Register

| Threat ID | Category | Component | Disposition | Mitigation Plan |
|-----------|----------|-----------|-------------|-----------------|
| T-quick-260519-vab-01 | D | teacher shared JS globals | mitigate | 在审计矩阵中逐项标明 caller/provider/load path，避免共享脚本继续依赖只存在于单页 inline 的全局。 |
| T-quick-260519-vab-02 | T | `window.notifyLessonModalSuccess` global overlap | accept | 当前审计范围内未发现实际调用点触发错误；仅记录为已知命名重叠，除非 Task 1 找到真实 consumer，否则不扩大改动。 |
</threat_model>

<verification>
- `rg -n "openLessonModal\s*\(" js/course.js js/works.js js/student.js js/start.js`
- `rg -n "lesson-modal\.js" teacher/Teach.master`
- `rg -n "attitude-modal\.js" teacher/start.aspx`
- `test -f .planning/quick/260519-vab-audit-teacher-shared-script-hidden-globa/260519-vab-AUDIT.md`
- `test -f .planning/quick/260519-vab-audit-teacher-shared-script-hidden-globa/260519-vab-SUMMARY.md`
</verification>

<success_criteria>
- 审计范围内所有 teacher 共享脚本调用的全局依赖都有明确来源。
- 结论明确说明：除已修复的 `openLessonModal` 外，当前未发现新的同模式现存断裂；若发现异常，也已定位到精确 caller/provider 对。
- 本次 quick 保持窄范围，不做无证据的额外生产代码调整。
</success_criteria>

<output>
After completion, create `.planning/quick/260519-vab-audit-teacher-shared-script-hidden-globa/260519-vab-SUMMARY.md`
</output>
