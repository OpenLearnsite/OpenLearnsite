---
phase: quick-260519-vab
plan: 01
subsystem: teacher-shared-js-audit
tags:
  - quick-task
  - audit-only
  - teacher
  - javascript
dependency_graph:
  requires:
    - teacher/Teach.master
    - teacher/start.aspx
    - js/lesson-modal.js
    - js/attitude-modal.js
  provides:
    - teacher shared script caller/provider audit result
  affects:
    - .planning/quick/260519-vab-audit-teacher-shared-script-hidden-globa/260519-vab-AUDIT.md
tech_stack:
  added: []
  patterns:
    - shared window helper audit
    - Web Forms script load chain verification
key_files:
  created:
    - .planning/quick/260519-vab-audit-teacher-shared-script-hidden-globa/260519-vab-AUDIT.md
    - .planning/quick/260519-vab-audit-teacher-shared-script-hidden-globa/260519-vab-SUMMARY.md
  modified: []
decisions:
  - Keep this quick task audit-only because no additional hidden global dependency breakage was proven.
  - Treat teacher/start.aspx inline notsg as page-local behavior, not a shared-script cross-page provider bug.
metrics:
  completed_date: 2026-05-19
  duration: 未单独计时
  tasks_completed: 2/2
---

# Phase quick-260519-vab Plan 01: teacher shared script hidden global audit Summary

本次 quick 以 audit-only 收口，确认 teacher 侧共享脚本里除已由 quick `260519-uyo` 修复的 `openLessonModal` 外，没有新的“共享 caller 依赖单页 inline provider”的现存断裂。

## 执行结果

### Task 1

- 已建立 teacher 共享脚本全局依赖矩阵。
- 已核对的主要 caller/provider 对：
  - `js/course.js` → `openLessonModal` ← `js/lesson-modal.js` ← `teacher/Teach.master`
  - `js/works.js` → `openLessonModal` ← `js/lesson-modal.js` ← `teacher/Teach.master`
  - `js/student.js` → `openLessonModal` ← `js/lesson-modal.js` ← `teacher/Teach.master`
  - `teacher/start.aspx` 页面事件 → `attitude` / `attitudegroup` ← `js/attitude-modal.js` ← `teacher/start.aspx`
  - `teacher/start.aspx` 页面内联 → `notsg(...)` ← `teacher/start.aspx` inline script
- 审计结论已写入 `260519-vab-AUDIT.md`，包含 caller/provider/load path/risk/action。

### Task 2

- 按计划以 audit-only 结论收口。
- 没有新增生产代码改动。
- 若后续要继续处理，仅有两个已记录但当前无故障证据的观察项：
  - `window.notifyLessonModalSuccess` 在 `lesson-modal.js` 与 `attitude-modal.js` 命名重叠。
  - `js/start.js` 与 `teacher/start.aspx` 有部分行为重叠，但当前没有 teacher 页面实际加载 `js/start.js`。

## 为什么 `openLessonModal` 问题已消除

quick `260519-uyo` 已将 `openLessonModal(...)` 从单页实现提取到 `js/lesson-modal.js`，并由 `teacher/Teach.master` 统一预加载。因此 `js/course.js`、`js/works.js`、`js/student.js` 这些共享 caller 现在都有稳定共享 provider，不再依赖 `teacher/teachermanage.aspx` 私有 inline/global 定义。

## 为什么其余脚本当前不构成同模式故障

- `teacher/start.aspx` 的 `notsg(...)` 仍是本页 inline function，但它只在本页内部使用，不是共享脚本 caller 去依赖它。
- `attitude(...)` / `attitudegroup(...)` 的 provider 明确来自 `teacher/start.aspx` 显式加载的 `js/attitude-modal.js`。
- `js/start.js` 虽然内部也声明了 `notsg/attitude/attitudegroup` 并依赖 `openLessonModal`，但本次审计范围内没有任何 teacher 页面加载它，所以没有形成当前运行时断裂。

## Deviations from Plan

None - plan executed exactly as written.

## Known Stubs

None.

## Self-check: PASSED

- Found: `.planning/quick/260519-vab-audit-teacher-shared-script-hidden-globa/260519-vab-AUDIT.md`
- Found: `.planning/quick/260519-vab-audit-teacher-shared-script-hidden-globa/260519-vab-SUMMARY.md`
- Found commit: `278a567f`

## Notes

- Per task constraints, this summary file is intentionally not committed.
- Per task constraints, `STATE.md` and `ROADMAP.md` were not updated.
