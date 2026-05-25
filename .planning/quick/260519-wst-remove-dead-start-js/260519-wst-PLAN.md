---
phase: quick-260519-wst
plan: wst
type: execute
wave: 1
depends_on:
  - quick-260519-vab
files_modified:
  - js/start.js
  - .planning/STATE.md
  - .planning/quick/260519-wst-remove-dead-start-js/260519-wst-PLAN.md
  - .planning/quick/260519-wst-remove-dead-start-js/260519-wst-SUMMARY.md
autonomous: true
requirements:
  - QUICK-260519-WST-START-JS-DEAD-CODE
must_haves:
  truths:
    - "`teacher/start.aspx` 当前没有加载 `js/start.js`，因此运行时行为不能依赖这份脚本。"
    - "`teacher/start.aspx` 现有 inline `myrefresh`、`notsg`、`SuiJiChouWen` 继续保持当前运行时来源不变。"
    - "仓库中不再保留与 `teacher/start.aspx` 重复、但未接入的 `js/start.js` 死代码。"
  artifacts:
    - path: "js/start.js"
      provides: "删除未接入且与 start.aspx 重复的教师页死脚本"
    - path: ".planning/quick/260519-wst-remove-dead-start-js/260519-wst-SUMMARY.md"
      provides: "记录 start.js 为未接入死脚本的证据与收口结论"
  key_links:
    - from: "teacher/start.aspx"
      to: "inline script"
      via: "page-local runtime helpers"
      pattern: "myrefresh|notsg|SuiJiChouWen"
    - from: "js/start.js"
      to: "no pages"
      via: "repo-wide grep"
      pattern: "start\\.js|__startConfig"
---

<objective>
删除 `teacher/start.aspx` 对应的未接入重复脚本 `js/start.js`。

Purpose: quick `260519-vab` 已记录 `js/start.js` 与 `teacher/start.aspx`
有行为重叠，但没有任何教师页实际加载该脚本。当前最小正确修复不是把这份半成品脚本重新接回页面，而是删除未接入的重复实现，避免后续继续误判它是活跃 provider。

Output: 删除 `js/start.js`，并补充 quick summary 与 `STATE.md`，明确
`teacher/start.aspx` 的 inline helper 仍是当前唯一运行时来源。
</objective>

<execution_context>
@/home/wuxf/.config/opencode/get-shit-done/workflows/execute-plan.md
@/home/wuxf/.config/opencode/get-shit-done/templates/summary.md
</execution_context>

<context>
@.planning/STATE.md
@.planning/quick/260519-vab-audit-teacher-shared-script-hidden-globa/260519-vab-SUMMARY.md
@teacher/start.aspx
@js/start.js

<interfaces>
From `teacher/start.aspx`:
```aspx
<asp:Button OnClientClick="return SuiJiChouWen();" ID="BtnChouWen" ... />
<script type="text/javascript">
    function myrefresh() { ... }
    function notsg(n, g, m) { ... }
    function SuiJiChouWen() { ... }
</script>
```

From `js/start.js`:
```javascript
window.myrefresh = myrefresh;
window.notsg = notsg;
window.attitude = attitude;
window.attitudegroup = attitudegroup;
```

审计证据（quick `260519-vab`）已经确认：当前没有任何 teacher 页面加载 `js/start.js`，也没有任何服务端代码注入 `window.__startConfig`。
</interfaces>
</context>

<tasks>

<task type="auto">
  <name>Task 1: 删除未接入的 start.js 死代码</name>
  <files>js/start.js</files>
  <action>删除 `js/start.js`。不要改动 `teacher/start.aspx` 的 inline 逻辑，也不要尝试把 `js/start.js` 重新接回页面，因为当前没有证据表明该脚本是活跃运行时依赖。目标是清除与页面行为重复、但未被任何入口加载的半成品脚本，降低后续维护误导。</action>
  <verify>
    <automated>! rg -n "start\\.js" teacher js . && ! rg -n "__startConfig" teacher js .</automated>
  </verify>
  <done>仓库中不再保留未接入的 `js/start.js`，`teacher/start.aspx` 保持当前页面内脚本行为不变。</done>
</task>

<task type="auto">
  <name>Task 2: 记录收口结论并同步 STATE</name>
  <files>.planning/STATE.md, .planning/quick/260519-wst-remove-dead-start-js/260519-wst-SUMMARY.md</files>
  <action>新增 quick summary，写清楚：`js/start.js` 是未接入死代码、删除不会改变运行时行为；`teacher/start.aspx` 仍然通过页内脚本提供 `myrefresh`、`notsg`、`SuiJiChouWen`。同步更新 `STATE.md` 的最后活动、决策列表、Quick Tasks Completed 表和 Session Continuity。</action>
  <verify>
    <automated>rg -n "260519-wst|start\.js|未接入死脚本" .planning/STATE.md .planning/quick/260519-wst-remove-dead-start-js/260519-wst-SUMMARY.md</automated>
  </verify>
  <done>planning 产物与 `STATE.md` 已记录本次删除 dead script 的依据和结果。</done>
</task>

</tasks>

<verification>
- `rg -n "start\.js" .` 只应命中新的 quick artifacts 或历史审计文档，不应再命中活跃代码引用。
- `rg -n "__startConfig" .` 不应再命中活跃代码引用。
- `teacher/start.aspx` 保持原有 inline helper，页面运行时来源不变。</verification>

<success_criteria>
- `js/start.js` 已删除。
- 没有页面引用 `js/start.js` 或 `window.__startConfig`。
- `STATE.md` 与 quick summary 已记录“删除 dead script、保留现有 inline runtime”的结论。</success_criteria>

<output>
After completion, create `.planning/quick/260519-wst-remove-dead-start-js/260519-wst-SUMMARY.md`
</output>
