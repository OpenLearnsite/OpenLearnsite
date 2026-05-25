---
phase: quick-260417-jvd
plan: 260417-jvd
subsystem: teacher-editor-tests
tags: [webforms, teacher, vditor, save-sync, tests]
requires: []
provides:
  - 教师端所有 Vditor 页面保存契约的仓库级审计测试
  - 明确结论：当前源码中未发现 Vditor 页面保存断链
affects: [Tests/unit/vditor-save-sync-audit.test.js]
tech-stack:
  added: []
  patterns: ["通过仓库扫描测试锁定所有教师端 Vditor 页面、脚本引用、保存前同步钩子与 Vditor 回写契约"]
key-files:
  created: [Tests/unit/vditor-save-sync-audit.test.js]
  modified: []
key-decisions:
  - "本次 quick 先做全量源码审计；在未发现立即缺陷的前提下，优先补 durable regression test，而不是无依据改页面逻辑。"
  - "显式记录允许差异：`problem.aspx` 使用 `syncProblemContent()`，`courseedit.aspx` 使用 `syncEditorsBeforeSubmit()`，其余 Vditor 页面使用 `syncContent()`。"
patterns-established:
  - "多页面共享的编辑器保存契约优先通过仓库级 Vitest 审计测试兜底，而不是只靠人工 spot check。"
requirements-completed: []
duration: 14min
completed: 2026-04-17
---

# Quick 260417-jvd Summary

**审计了当前所有教师端 Vditor 页面是否能够正常保存内容，并新增了一个仓库级回归测试来长期锁定这份保存契约。**

## Performance

- **Duration:** 14 min
- **Started:** 2026-04-17T14:12:00+08:00
- **Completed:** 2026-04-17T14:25:59+08:00
- **Tasks:** 2
- **Files modified:** 1

## Accomplishments

- 盘点并扫描了当前所有包含 `new Vditor(...)` 的教师端脚本，确认对应页面都存在保存前同步入口，且脚本中都能把 Vditor 当前内容回写到真实提交字段。
- 重点复核了 `teacher/problem.aspx` 这类非标准命名页面，确认其保存按钮确实调用 `syncProblemContent()`，并且 `js/problem.js` 会把 Vditor Markdown 写回 `#mcontent`。
- 新增 `Tests/unit/vditor-save-sync-audit.test.js`，用真实仓库文件扫描方式自动审计所有当前教师端 Vditor 页面，覆盖页面脚本引用、保存前同步钩子和 Vditor 回写契约三类检查点。

## Findings

- **当前源码审计未发现教师端 Vditor 页面存在“能编辑但保存不到字段”的立即缺陷。**
- 审计中发现一处“允许差异”而非 bug：`courseedit.aspx` 使用 `syncEditorsBeforeSubmit()`，不是普通页的 `syncContent()`；测试已将其作为显式白名单记录，避免后续误报。

## Task Commits

1. **Task 1: 新增覆盖全部教师 Vditor 页的保存同步审计测试** - `afb0256` (test)
2. **Task 2: 把新审计接到现有代表性编辑器契约回归链路** - 无额外代码改动（已通过新增审计测试与现有 `courseedit` / `missionedit` 契约测试）

## Files Created/Modified

- `Tests/unit/vditor-save-sync-audit.test.js` - 仓库级审计测试，动态枚举教师端所有 Vditor 页面并验证保存同步契约。

## Decisions Made

- 不为了“检查任务”去主动改页面逻辑；在未发现真实保存 bug 时，把结果固化为自动化护栏更符合最小改动原则。
- 将 `problem.aspx` / `courseedit.aspx` 的命名差异显式写入测试映射，确保全量审计既严格又稳定。

## Deviations from Plan

- 执行过程中没有页面级 bug 需要修复，所以最终产出只有审计测试和验证结论，这与计划允许的“若审计全部通过，则只新增 durable regression test”一致。

## Issues Encountered

- 新测试第一次运行时把 `courseedit.aspx` 误判为缺失同步钩子；根因是该页使用 `syncEditorsBeforeSubmit()` 这个特例命名，而不是 `syncContent()`。补齐允许差异映射后测试通过。

## User Setup Required

None - no external service configuration required.

## Next Phase Readiness

- 后续如果新增或修改教师端 Vditor 页面，只要破坏了“页面引用脚本 / 保存前同步入口 / Vditor 回写字段”中的任一契约，这个新测试会直接指出具体页面和缺失点。

## Self-Check: PASSED

- Found summary file: `.planning/quick/260417-jvd-vditor/260417-jvd-SUMMARY.md`
- Found modified file: `Tests/unit/vditor-save-sync-audit.test.js`
- Found commit: `afb0256`
