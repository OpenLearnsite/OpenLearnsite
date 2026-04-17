---
phase: quick-260417-ini
plan: 260417-ini
subsystem: student-navigation
tags: [webforms, student, navigation, preview, highlight]
requires: []
provides:
  - 学生学案导航改为优先按当前 URL/lid 判定当前活动高亮
affects: [student/Scm.master, webform/preview.aspx, student/showmission.aspx, student/program.aspx]
tech-stack:
  added: []
  patterns: ["asp:Menu 增强脚本优先使用当前 URL/lid 判定选中项，内联背景色仅作兜底"]
key-files:
  created: []
  modified: [student/Scm.master]
key-decisions:
  - "保留现有 data-selected 样式契约，只重写 student/Scm.master 前端选中态识别逻辑，不改 preview.aspx 页面业务链路。"
  - "当前活动优先按当前页面 URL 与 lid 匹配，只有无法判定时才回退到 asp:Menu 输出的 li 内联 background-color。"
patterns-established:
  - "学生学案导航高亮不再依赖单一渲染细节信号，页面切换后仍能稳定识别当前环节。"
requirements-completed: []
duration: 29min
completed: 2026-04-17
---

# Quick 260417-ini Summary

**修复 student/Scm.master 学案导航高亮逻辑，让 `webform/preview.aspx?lid=...` 与既有学生学习页都能按当前 URL/lid 稳定高亮当前活动。**

## Performance

- **Duration:** 29 min
- **Started:** 2026-04-17T05:01:00Z
- **Completed:** 2026-04-17T05:30:33Z
- **Tasks:** 3
- **Files modified:** 1

## Accomplishments

- 确认根因：`student/Scm.master` 现有增强脚本仅靠 `asp:Menu` 选中项落在 `<li>` 上的内联 `background-color` 判断当前活动，这个信号对 `preview.aspx?lid=...` 等路由切换不稳定。
- 在 `student/Scm.master` 中最小化重构高亮逻辑：保留 `data-selected` 契约，改为优先读取当前 URL 与 `lid` 匹配菜单项，内联背景色仅作兜底。
- 补上旧选中残留清理与显式 `aria-current` 标记，保持首页胶囊、锁定项、横向滚动和当前项居中滚动行为不变。

## Task Commits

1. **Task 1: 复查菜单渲染链路并确认根因** - 无代码改动（结论并入 Task 2 实施）
2. **Task 2: 最小化重构学案导航高亮逻辑** - `a9b9f38` (fix)
3. **Task 3: 最小回归验证与静态校验** - 无代码改动（已执行 `git diff --check -- student/Scm.master` 与 URL/lid 选择逻辑场景验证）

## Files Created/Modified

- `student/Scm.master` - 学案导航增强脚本改为优先按当前 URL/lid 判定选中项，并清理旧内联选中残留。

## Decisions Made

- 保持修复局部化，只调整 `student/Scm.master` 的导航增强脚本，不改 `webform/preview.aspx` / `preview.aspx.cs` 或 `student/Scm.master.cs` 的业务菜单生成逻辑。
- 继续保留对旧 `asp:Menu` 选中内联背景色的兼容兜底，避免影响既有学生页场景。

## Deviations from Plan

None - plan executed exactly as written.

## Issues Encountered

- 初次 Node 静态验证脚本因正则转义写错触发语法错误；已立即修正并重跑，不影响代码实现。

## User Setup Required

None - no external service configuration required.

## Next Phase Readiness

- `webform/preview.aspx?lid=...` 与 `student/showmission.aspx?lid=...` 场景现在共享同一套更稳定的活动高亮判定逻辑。
- 本次未改动菜单数据源、返回链路和锁定逻辑，后续如需继续优化仅需在母版导航层扩展。

## Self-Check: PASSED

- Found summary file: `.planning/quick/260417-ini-webform-preview-aspx-id-ctl00-menuact-di/260417-ini-SUMMARY.md`
- Found modified file: `student/Scm.master`
- Found commit: `a9b9f38`
