---
phase: quick-260519-uyo
plan: uyo
subsystem: ui
tags: [webforms, javascript, tinybox, teacher-shell, modal]
requires:
  - phase: quick-260519-txq
    provides: teacher shell shared asset wiring baseline
provides:
  - shared lesson modal helper for teacher pages using Teach.master
  - single-source openLessonModal and notifyLessonModalSuccess contract
affects: [teacher-course, teacher-works, teacher-manage, shared-js-callers]
tech-stack:
  added: []
  patterns: [shared window helper in common js, master-page asset preloading for legacy callers]
key-files:
  created: [js/lesson-modal.js]
  modified: [teacher/Teach.master, teacher/teachermanage.aspx]
key-decisions:
  - "Move openLessonModal and notifyLessonModalSuccess into a shared browser helper loaded by Teach.master instead of patching each caller page."
  - "Keep existing TinyBox behavior and fallback navigation unchanged so the fix only removes the ReferenceError without altering teacher business flows."
patterns-established:
  - "Pattern: teacher pages that depend on global modal helpers receive them from Teach.master shared script includes."
  - "Pattern: page-local teacher scripts keep only page behavior and do not redefine shared window helpers."
requirements-completed: [QUICK-260519-UYO-OPENLESSONMODAL]
duration: 6min
completed: 2026-05-19
---

# Phase quick-260519-uyo Plan uyo: openLessonModal 共享修复总结

**Teach.master 现在统一预加载 TinyBox 与 lesson modal helper，`teacher/course.aspx`、`teacher/works.aspx`、`teacher/teachermanage.aspx` 等教师页复用同一份 `openLessonModal(...)` 实现，不再出现运行时 `ReferenceError`**

## Performance

- **Duration:** 6 min
- **Started:** 2026-05-19T14:21:18Z
- **Completed:** 2026-05-19T14:27:18Z
- **Tasks:** 2
- **Files modified:** 3

## Accomplishments

- 新增 `js/lesson-modal.js`，集中承载 `openLessonModal` 与 `notifyLessonModalSuccess`。
- 在 `teacher/Teach.master` 统一接入 `tinybox.css`、`tinybox.js` 与共享 helper，覆盖所有继承教师母版的页面。
- 删除 `teacher/teachermanage.aspx` 页面私有 helper 定义，只保留名册面板折叠逻辑。

## Task Commits

Each task was committed atomically:

1. **Task 1: 提取教师页共享 lesson modal helper** - `f2f48de2` (fix)
2. **Task 2: 移除 teachermanage 页面内重复实现并固定共享来源** - `ba2fe617` (fix)

## Files Created/Modified

- `js/lesson-modal.js` - 提供教师页共享的 lesson modal helper，并保留 TinyBox 缺失时的导航兜底。
- `teacher/Teach.master` - 统一加载 TinyBox 资源与共享 helper，让教师母版页在页面脚本执行前具备全局函数契约。
- `teacher/teachermanage.aspx` - 移除重复 helper，只消费母版提供的共享实现。

## Decisions Made

- 将共享 modal helper 收口到独立 JS 文件，并通过 `Teach.master` 一次接线，避免继续对 `js/course.js`、`js/works.js`、`js/student.js` 做逐页补丁。
- 保持 `TINY.box.show(...)` 参数、默认宽高和 `window.location.href = url` 兜底逻辑不变，确保本次修复只解决 helper 缺失，不改变业务交互语义。

## Deviations from Plan

None - plan executed exactly as written.

## Issues Encountered

None.

## User Setup Required

None - no external service configuration required.

## Next Phase Readiness

- 教师侧复用 `openLessonModal(...)` 的旧脚本现在拥有稳定的共享实现来源。
- 后续如果还有教师页需要复用同类弹窗，只需依赖 `Teach.master`，无需再次内联 helper。
