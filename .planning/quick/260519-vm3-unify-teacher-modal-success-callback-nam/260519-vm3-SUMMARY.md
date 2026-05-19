---
phase: quick-260519-vm3
plan: vm3
subsystem: ui
tags: [webforms, javascript, modal, teacher-shell, iframe]
requires:
  - phase: quick-260519-uyo
    provides: shared lesson modal helper baseline
provides:
  - family-specific teacher modal success callbacks for lesson and attitude flows
  - iframe child pages rewired to the correct modal callback family
affects: [teacher-start, teacher-student, teacher-attitude, lessons-think]
tech-stack:
  added: []
  patterns:
    - family-specific window callback naming for shared teacher modal helpers
    - child-page fallback bridge during parent-script cache transition
key-files:
  created: []
  modified:
    - js/lesson-modal.js
    - js/attitude-modal.js
    - teacher/studentedit.aspx.cs
    - teacher/studentadd.aspx.cs
    - teacher/notsign.aspx.cs
    - teacher/attitude.aspx.cs
    - teacher/attitudegroup.aspx.cs
    - lessons/thinkadd.aspx.cs
    - lessons/thinkedit.aspx.cs
key-decisions:
  - "Remove the shared runtime export `window.notifyLessonModalSuccess` and replace it with family-specific names so `teacher/start.aspx` can safely load both helper scripts."
  - "Keep `closeLessonModal` as a lesson-family compatibility alias, and keep child-page fallback checks local to iframe startup scripts instead of restoring the old parent global."
requirements-completed: [QUICK-260519-VM3-MODAL-CALLBACKS]
duration: 2min
completed: 2026-05-19
---

# Phase quick-260519-vm3 Plan vm3: 教师端 modal success callback 拆分总结

**教师端 lesson modal 与 attitude modal 现在各自使用独立的成功回调名，`teacher/start.aspx` 同页加载两套脚本时不再互相覆盖，现有 iframe 保存成功后的关闭与刷新体验保持不变。**

## Performance

- **Duration:** 2 min
- **Started:** 2026-05-19T14:51:44Z
- **Completed:** 2026-05-19T14:53:20Z
- **Tasks:** 2
- **Files modified:** 9

## Accomplishments

- 在 `js/lesson-modal.js` 中收口 lesson family canonical helper，新增
  `closeTeacherLessonModal` 与 `notifyTeacherLessonModalSuccess`，并保留
  `closeLessonModal` 兼容别名。
- 在 `js/attitude-modal.js` 中将课堂评价成功回调改为
  `notifyTeacherAttitudeModalSuccess`，继续沿用原生 modal 的关闭与延时刷新语义。
- 将学生新增、学生编辑、未签到备注、课后反思、新增/编辑课堂评价等
  iframe 页统一改为优先调用所属 family 的新回调，并在子页中保留最小
  fallback 以覆盖父页脚本缓存未刷新的过渡场景。

## Task Commits

1. **Task 1: 为两类教师弹窗建立独立且统一的父页回调契约** - `d5775ff3` (fix)
2. **Task 2: 将现有 iframe 提交页迁移到 family-specific success callback** - `36281c6f` (fix)

## Files Created/Modified

- `js/lesson-modal.js` - lesson family 专属 close/success callback 契约。
- `js/attitude-modal.js` - attitude family 专属 success callback 契约。
- `teacher/studentedit.aspx.cs` - 学生编辑成功后优先调用 lesson family 新回调。
- `teacher/studentadd.aspx.cs` - 学生新增成功后优先调用 lesson family 新回调。
- `teacher/notsign.aspx.cs` - 未签到备注保存成功后优先调用 lesson family 新回调。
- `teacher/attitude.aspx.cs` - 单人课堂评价保存成功后优先调用 attitude family 新回调。
- `teacher/attitudegroup.aspx.cs` - 小组课堂评价保存成功后优先调用 attitude family 新回调。
- `lessons/thinkadd.aspx.cs` - 课后反思新增成功后优先调用 lesson family 新回调。
- `lessons/thinkedit.aspx.cs` - 课后反思编辑成功后优先调用 lesson family 新回调，返回路径对齐到 `closeTeacherLessonModal`。

## Decisions Made

- 共享旧名 `notifyLessonModalSuccess` 不再由父页 helper 导出，避免
  `teacher/start.aspx` 同页加载 `lesson-modal.js` 与 `attitude-modal.js`
  时出现 load-order hijack。
- 兼容桥仅保留在子页 `RegisterStartupScript(...)` 中，通过
  `typeof window.parent.xxx === 'function'` 条件调用旧名，避免重新把冲突
  全局名暴露回父页运行时。

## Deviations from Plan

None - plan executed exactly as written.

## Known Stubs

None.

## Threat Flags

None.

## Self-Check: PASSED

- Found summary file: `.planning/quick/260519-vm3-unify-teacher-modal-success-callback-nam/260519-vm3-SUMMARY.md`
- Found commit: `d5775ff3`
- Found commit: `36281c6f`
