---
phase: quick-260417-jid
plan: 260417-jid
subsystem: teacher-editor-shared
tags: [webforms, teacher, vditor, markdown, shared-helper]
requires: []
provides:
  - 教师页切换到 Vditor 时自动恢复分屏预览
  - 共享 helper 统一托管 Vditor 分屏预览恢复逻辑
affects: [teacher/editor-upload-helper.js]
tech-stack:
  added: []
  patterns: ["通过共享 helper 包裹 Vditor.prototype.setValue，统一恢复 preview.mode=both"]
key-files:
  created: []
  modified: [teacher/editor-upload-helper.js]
key-decisions:
  - "优先在所有教师页已加载的 `teacher/editor-upload-helper.js` 中做共享修复，而不是逐页改 26 个脚本。"
  - "保留各页面现有 `preview: { mode: 'both' }` 初始化配置，并让后续 `setValue(...)` 也自动恢复分屏预览。"
patterns-established:
  - "教师端多页面共用的 Vditor 行为差异，优先通过共享 helper 注入幂等补丁统一收口。"
requirements-completed: []
duration: 13min
completed: 2026-04-17
---

# Quick 260417-jid Summary

**统一教师端页面在切换到 Vditor 时自动恢复分屏预览模式，避免继续在各页面脚本中分散补丁。**

## Performance

- **Duration:** 13 min
- **Started:** 2026-04-17T14:02:00+08:00
- **Completed:** 2026-04-17T14:15:35+08:00
- **Tasks:** 2
- **Files modified:** 1

## Accomplishments

- 排查教师端所有支持 Vditor 的页面后确认：26 个页面都已加载 `teacher/editor-upload-helper.js`，且初始化时几乎都设置了 `preview: { mode: 'both' }`。
- 进一步确认真正的缺口不在初始化，而在从其他编辑器切回 Vditor 时，大多数页面只会执行 `vditorObj.setValue(...)`，不会像 `courseedit.js` 一样再次显式恢复 `preview.mode = 'both'`。
- 在 `teacher/editor-upload-helper.js` 中加入幂等的 Vditor 共享补丁，包裹 `Vditor.prototype.setValue`，在回填内容前后都安全地把实例预览模式拉回 `both`，从而覆盖所有已加载该 helper 的教师页面。

## Task Commits

1. **Task 1: 在共享 helper 中注入 Vditor setValue 分屏恢复补丁** - `d5e434b` (fix)
2. **Task 2: 用代表性页面切换链路做静态回归校验** - 无额外代码改动（已校验 `missionadd` / `missionedit` / `courseedit` 与共享 helper 的兼容关系）

## Files Created/Modified

- `teacher/editor-upload-helper.js` - 新增共享的 Vditor 分屏预览恢复补丁，统一覆盖教师端页面切回 Vditor 的行为。

## Decisions Made

- 不逐页修改 `js/missionadd.js`、`js/missionedit.js` 等 26 个页面脚本，避免把同一行为补丁散落到各处。
- 保持 `js/courseedit.js` 原有显式兜底逻辑不变，让共享补丁与现有局部逻辑共存且幂等。

## Deviations from Plan

None - plan executed exactly as written.

## Issues Encountered

- 未发现需要追加页面级补丁；共享 helper 已覆盖本次确认到的教师端 Vditor 入口。

## User Setup Required

None - no external service configuration required.

## Next Phase Readiness

- 后续若新增教师页也加载 `teacher/editor-upload-helper.js` 并使用 `Vditor#setValue(...)`，将自动继承本次分屏预览恢复逻辑。

## Self-Check: PASSED

- Found summary file: `.planning/quick/260417-jid-vditor/260417-jid-SUMMARY.md`
- Found modified file: `teacher/editor-upload-helper.js`
- Found commit: `d5e434b`
