---
phase: quick-260419-dbi-database-init-first-run-failure
plan: 260419-dbi
subsystem: database
tags: [sql-server, webforms, bootstrap, retry, regression-tests]
requires: []
provides:
  - Missing-target-db-safe upgrade page load
  - One-shot base schema import semantics during init retry
affects: [upgrade, database-setup, first-run-init]
tech-stack:
  added: []
  patterns: [Guard target database existence before version probe, Skip SQL bootstrap replay after partial schema creation]
key-files:
  created: [.planning/quick/260419-dbi-database-init-first-run-failure/260419-dbi-PLAN.md]
  modified: [upgrade.aspx.cs, App_Code/Utility/DatabaseSetupHelper.cs, Tests/TeacherRegressionTests/AdminBootstrapRegressionTests.cs, .planning/STATE.md]
key-decisions:
  - "Treat the first-run failure as two linked control-flow bugs: an early missing-db probe and an over-broad SQL replay retry."
  - "Keep the fix inside the existing upgrade/init path instead of introducing a separate bootstrap mode."
patterns-established:
  - "Upgrade page only reads current DB version after confirming the target database exists."
  - "Init retry may re-enter admin/bootstrap guards, but must not replay `sql/learnsite.sql` once user tables already exist."
requirements-completed:
  - "定位首次初始化双重失败根因并做最小正确修复"
  - "保留 quick workflow gates 并补齐回归"
duration: 35min
completed: 2026-04-19
---

# Phase quick: 260419-dbi Summary

**首次初始化现在先判断目标库是否存在，再决定是否读取版本；同时初始化
重试一旦发现基础表已落库，就不再重放 `sql/learnsite.sql`，从而一起消除
缺库探测报错和 `Autonomic` 重复创建失败。**

## Performance

- **Duration:** 35 min
- **Started:** 2026-04-19T10:20:00+08:00
- **Completed:** 2026-04-19T02:55:00Z
- **Tasks:** 2
- **Files modified:** 5

## Accomplishments

- Root-caused the first failure to `upgrade.aspx` probing current version before the target DB exists.
- Root-caused the second failure to `CreateTableWithRetry(...)` replaying the full base SQL script after partial schema creation.
- Added focused regression assertions so both contracts stay locked.

## Files Created/Modified

- `upgrade.aspx.cs` - Skips current-version probing until the target database actually exists.
- `App_Code/Utility/DatabaseSetupHelper.cs` - Detects partially initialized target DBs and avoids replaying the base schema script on retry.
- `Tests/TeacherRegressionTests/AdminBootstrapRegressionTests.cs` - Adds source-level regression checks for both first-run failure modes.
- `.planning/quick/260419-dbi-database-init-first-run-failure/260419-dbi-PLAN.md` - Captures the quick plan and gates.
- `.planning/STATE.md` - Records the new quick-task decision and completion entry.

## Decisions Made

- Keep first-run handling inside the current upgrade page instead of adding a separate installer flow.
- Treat existing user tables as evidence that the base schema already landed, so retry can safely skip SQL replay and continue with shared guards.

## Verification

- `dotnet test Tests/TeacherRegressionTests/TeacherRegressionTests.csproj --framework net8.0 --filter AdminBootstrap`

## Known Limitations

- This quick fix intentionally does not make `sql/learnsite.sql` itself fully idempotent table-by-table; it narrows retry behavior so the script is only imported once per fresh database creation path.

## Self-Check: PASSED

- FOUND: `.planning/quick/260419-dbi-database-init-first-run-failure/260419-dbi-PLAN.md`
- FOUND: `.planning/quick/260419-dbi-database-init-first-run-failure/260419-dbi-SUMMARY.md`
