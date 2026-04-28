---
phase: quick-260418-d0w-admin-id-admin
plan: 260418-d0w
subsystem: database
tags: [sql-server, webforms, bootstrap, admin, regression-tests]
requires: []
provides:
  - Idempotent admin bootstrap contract across SQL seed and upgrade entry
  - Regression coverage for duplicate admin creation in initialization flows
affects: [upgrade, database-setup, teacher-bootstrap]
tech-stack:
  added: []
  patterns: [Shared admin seed guard in DatabaseSetupHelper, SQL bootstrap guarded by IF NOT EXISTS]
key-files:
  created: [Tests/TeacherRegressionTests/AdminBootstrapRegressionTests.cs]
  modified: [sql/learnsite.sql, App_Code/Utility/DatabaseSetupHelper.cs, upgrade.aspx.cs]
key-decisions:
  - "Treat duplicate admin creation as a shared bootstrap contract problem, not a one-off data cleanup."
  - "Keep SQL seed and runtime upgrade entry both protected so replayed initialization remains idempotent."
patterns-established:
  - "Bootstrap guard: seed admin only when Teacher has no admin row."
  - "Upgrade entry re-applies the shared DatabaseSetupHelper admin guard after migrations."
requirements-completed: []
duration: 26min
completed: 2026-04-18
---

# Phase quick: 260418-d0w Summary

**Admin bootstrap now uses an `IF NOT EXISTS` SQL seed plus a shared runtime
guard in `DatabaseSetupHelper` so repeated init or upgrade flows no longer add a
second `admin` teacher row.**

## Performance

- **Duration:** 26 min
- **Started:** 2026-04-18T09:28:20+08:00
- **Completed:** 2026-04-18T01:54:35Z
- **Tasks:** 3
- **Files modified:** 4

## Accomplishments

- Locked the duplicate-admin evidence chain into focused regression tests.
- Changed `sql/learnsite.sql` from a bare admin insert to an idempotent guarded
  seed.
- Centralized runtime admin seeding in `DatabaseSetupHelper` and kept
  `upgrade.aspx.cs` on that shared contract.

## Task Commits

Each task was committed atomically:

1. **Task 1: 建立 admin 初始化/升级去重回归并锁定根因** - `b43e539`
   (test)
2. **Task 2: 把 admin 种子改成幂等写入并收口初始化入口** - `ff504d3`
   (fix)
3. **Task 3: 补脚本级与入口级自检，防止未来再次引入重复 admin** -
   `1c91c26` (test)

**Plan metadata:** Not committed here per quick-task constraint.

## Files Created/Modified

- `Tests/TeacherRegressionTests/AdminBootstrapRegressionTests.cs` - Encodes the
  root-cause chain and protects the SQL/helper/upgrade admin contract.
- `sql/learnsite.sql` - Guards the default admin seed with `IF NOT EXISTS`.
- `App_Code/Utility/DatabaseSetupHelper.cs` - Adds shared admin bootstrap guard
  and duplicate detection logging.
- `upgrade.aspx.cs` - Re-applies the shared admin guard after pending
  migrations.

## Decisions Made

- Keep the fix inside the existing SQL bootstrap and `DatabaseSetupHelper`
  upgrade path instead of adding a new initialization channel.
- Log duplicate historical admin rows at the shared guard point, but avoid broad
  automatic teacher data rewrites without stronger evidence.

## Deviations from Plan

### Auto-fixed Issues

**1. [Rule 3 - Blocking] Worked around missing net48 test host by verifying the
same AdminBootstrap suite on `net8.0`**

- **Found during:** Task 1 and Task 3 verification
- **Issue:** The repository test command targets `net48;net8.0`, but this Linux
  environment lacks `TestHostNetFramework/testhost.net48.exe`, causing the
  `net48` leg to abort before test assertions run.
- **Fix:** Verified the AdminBootstrap regression suite with `--framework
  net8.0`, plus the required SQL guard script check, while keeping the test code
  itself cross-target compatible.
- **Files modified:** None
- **Verification:** `dotnet test Tests/TeacherRegressionTests/TeacherRegressionTests.csproj --filter AdminBootstrap --framework net8.0`;
  `python3` SQL guard assertion
- **Committed in:** None (environment-only blocker)

---

**Total deviations:** 1 auto-fixed (1 blocking)
**Impact on plan:** No product scope change. The implementation and regression
coverage are complete; only the local `net48` runner dependency is missing in
this environment.

## Issues Encountered

- `dotnet test Tests/TeacherRegressionTests/TeacherRegressionTests.csproj
  --filter AdminBootstrap` aborts on the `net48` target because the SDK install
  on this machine does not include `testhost.net48.exe`. The `net8.0` target and
  SQL contract verification both pass.

## User Setup Required

None - no external service configuration required.

## Next Phase Readiness

- New database init, repeated init, and upgrade replay now share a single-admin
  bootstrap contract.
- If full dual-target local verification is required later, install the missing
  .NET Framework test host/runtime on the execution machine.

## Known Stubs

None.

## Self-Check: PASSED

- FOUND: `.planning/quick/260418-d0w-admin-id-admin/260418-d0w-SUMMARY.md`
- FOUND: `b43e539`
- FOUND: `ff504d3`
- FOUND: `1c91c26`
