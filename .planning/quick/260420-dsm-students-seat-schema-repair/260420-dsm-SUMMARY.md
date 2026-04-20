---
phase: quick-260420-dsm-students-seat-schema-repair
plan: 260420-dsm
subsystem: database
tags: [sql-server, students, migration, bootstrap, teacher-manage]
requires: []
provides:
  - `Students` 座位相关字段在 fresh init 脚本中直接创建
  - 受管迁移链可补齐旧库缺失的 `Sfixedip/Sseat` 等字段
affects: [teacher-teachermanage, students-dal, database-bootstrap, migrations]
tech-stack:
  added: []
  patterns: [repair-migration, bootstrap-schema-parity]
key-files:
  created:
    - .planning/quick/260420-dsm-students-seat-schema-repair/260420-dsm-PLAN.md
    - .planning/quick/260420-dsm-students-seat-schema-repair/260420-dsm-SUMMARY.md
  modified:
    - sql/learnsite.sql
    - App_Code/Utility/DbMigration.cs
    - App_Code/Utility/UpdateGrade.cs
    - Tests/TeacherRegressionTests/AdminBootstrapRegressionTests.cs
    - .planning/STATE.md
key-decisions:
  - "将 `teacher/teachermanage` 报错根因收敛为 `Students` 表缺少 `Sfixedip/Sseat` 字段，而不是页面排序或 DataTable 临时列逻辑。"
  - "同时修正 fresh init 脚本和 `_DbMigrations` 受管迁移链，避免新库和已启用迁移的旧库继续分叉。"
patterns-established:
  - "当 `sql/learnsite.sql` 与 `learnsite_xg.sql` / `UpdateGrade` 出现 schema 漂移时，优先补齐初始化脚本并追加最小 repair migration。"
requirements-completed:
  - "确认报错是代码已引用新列但数据库未迁移"
  - "新增最小必要 repair migration，并同步修正初始化脚本"
  - "完成 quick workflow 计划、验证与状态产物更新"
duration: 0min
completed: 2026-04-20
---

# Quick task 260420-dsm summary

**`teacher/teachermanage.aspx.cs -> BLL.Students.GetActualSeat -> DAL.Students.SnumGetModel` 调用链会直接读取
`Students.Sfixedip/Sseat`；当前报错根因是仓库的 `sql/learnsite.sql` 仍未创建这些字段，而迁移链也没有把
`UpdateTable1830()` 登记为受管 migration，导致部分数据库一直缺列。**

## Accomplishments

- 确认 `teacher/teachermanage` 的报错来自 `DAL.Students` 多处 `SELECT ... Sfixedip, Sseat FROM Students`，不是页面内临时排序列逻辑。
- 在 `sql/learnsite.sql` 的 `Students` 表定义中补齐 `SigninCount/Sfixedip/Sseat/Theme`，让全新初始化库直接具备所需字段。
- 在 `DbMigration.AllMigrations` 中新增 `1.9.1.4` repair migration，复用 `UpdateGrade.UpdateTable1830()` 为旧库补齐字段。
- 在 `UpdateGrade` 的目标/当前版本判断中把这组字段纳入最新 schema 判定，并补源码级回归锁定契约。

## Verification

- `git diff --check -- sql/learnsite.sql App_Code/Utility/DbMigration.cs App_Code/Utility/UpdateGrade.cs Tests/TeacherRegressionTests/AdminBootstrapRegressionTests.cs .planning/quick/260420-dsm-students-seat-schema-repair/260420-dsm-PLAN.md`
- `dotnet test Tests/TeacherRegressionTests/TeacherRegressionTests.csproj --framework net8.0 --filter AdminBootstrap`

## Commit

- 未创建提交。本次 quick workflow 已完成计划、实现、验证与状态产物更新，但当前指令未要求必须落单独 git commit。

## Self-check: PASSED

- Summary file created at `.planning/quick/260420-dsm-students-seat-schema-repair/260420-dsm-SUMMARY.md`.
- Required workflow gates were preserved: plan -> implementation -> verification -> state update.
