---
phase: quick-260519-wst
plan: wst
subsystem: teacher-start
tags: [webforms, javascript, dead-code, teacher-shell]
requires:
  - phase: quick-260519-vab
    provides: audit evidence that js/start.js is not loaded by any teacher page
provides:
  - removal of unused `js/start.js`
  - explicit record that `teacher/start.aspx` inline helpers remain canonical runtime behavior
affects: [teacher-start, shared-js-audit]
tech-stack:
  added: []
  patterns:
    - remove unreferenced dead code instead of reconnecting speculative runtime paths
key-files:
  created:
    - .planning/quick/260519-wst-remove-dead-start-js/260519-wst-PLAN.md
    - .planning/quick/260519-wst-remove-dead-start-js/260519-wst-SUMMARY.md
  modified:
    - .planning/STATE.md
  deleted:
    - js/start.js
key-decisions:
  - "Do not wire `js/start.js` back into `teacher/start.aspx`; the file was never loaded in production code paths."
  - "Keep `teacher/start.aspx` inline helpers as the current runtime source until there is a concrete need to extract them."
requirements-completed: [QUICK-260519-WST-START-JS-DEAD-CODE]
duration: 4min
completed: 2026-05-19
---

# Phase quick-260519-wst Plan wst: 删除未接入 start.js 总结

**`js/start.js` 已删除。审计证据表明它从未被任何 teacher 页面加载，删除这份与 `teacher/start.aspx` 重复的死脚本不会改变当前运行时行为。**

## Performance

- **Duration:** 4 min
- **Completed:** 2026-05-19T15:12:00Z
- **Tasks:** 2
- **Files changed:** 4

## Accomplishments

- 删除 `js/start.js`，移除一份未接入、与 `teacher/start.aspx` inline 逻辑重复的半成品脚本。
- 更新 `.planning/STATE.md`，把本次 quick 的结论、目录和会话续接信息补齐。
- 新增 quick artifacts，明确记录：当前 `teacher/start.aspx` 仍由页内脚本提供 `myrefresh`、`notsg`、`SuiJiChouWen`，这次不做 speculative extraction。

## Evidence

- `teacher/start.aspx` 内仍直接定义并使用 `myrefresh(...)`、`notsg(...)`、`SuiJiChouWen(...)`。
- 仓库中不存在对 `js/start.js` 的活跃页面加载。
- 仓库中不存在对 `window.__startConfig` 的活跃服务端注入。

## Files Created/Modified

- `js/start.js` - 删除未接入的重复脚本。
- `.planning/STATE.md` - 记录本次 quick 完成状态与决策。
- `.planning/quick/260519-wst-remove-dead-start-js/260519-wst-PLAN.md` - 本次 quick 执行计划。
- `.planning/quick/260519-wst-remove-dead-start-js/260519-wst-SUMMARY.md` - 本次 quick 执行总结。

## Decisions Made

- 不把 `js/start.js` 重新接回 `teacher/start.aspx`，因为这会把“未验证的半成品路径”重新引入运行时。
- 保持 `teacher/start.aspx` 现有 inline helper 不变；如果未来确实要抽离，再以真实页面需求为依据做一次独立 quick。

## Deviations from Plan

None - plan executed exactly as written.

## Self-check: PASSED

- `js/start.js` no longer exists.
- `STATE.md` includes `260519-wst`.
- Quick summary created at `.planning/quick/260519-wst-remove-dead-start-js/260519-wst-SUMMARY.md`.
- Code commit: `a32ca028`
