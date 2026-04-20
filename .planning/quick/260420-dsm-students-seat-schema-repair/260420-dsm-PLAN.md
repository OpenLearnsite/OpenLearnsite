---
quick_id: 260420-dsm
title: 修复 Students 座位相关字段缺失导致 teacher/teachermanage 报错
status: completed
created: 2026-04-20
type: quick
files_expected:
  - sql/learnsite.sql
  - App_Code/Utility/DbMigration.cs
  - App_Code/Utility/UpdateGrade.cs
  - Tests/TeacherRegressionTests/AdminBootstrapRegressionTests.cs
  - .planning/STATE.md
must_haves:
  - 必须确认 `teacher/teachermanage.aspx.cs -> BLL.Students.GetActualSeat -> DAL.Students.SnumGetModel` 的调用链确实依赖 `Students.Sfixedip` / `Students.Sseat`。
  - 必须确认根因是否为代码已引用新列，但 `sql/learnsite.sql` 或迁移链没有为部分数据库补齐这些列。
  - 若确认缺迁移，新增最小必要的 repair migration，并同步修正全新初始化脚本。
  - 保留 quick workflow gates：先记录计划，再做实现与验证，最后更新 `STATE.md`、summary，并在需要时形成原子提交。
verification:
  - git diff --check -- sql/learnsite.sql App_Code/Utility/DbMigration.cs App_Code/Utility/UpdateGrade.cs Tests/TeacherRegressionTests/AdminBootstrapRegressionTests.cs .planning/quick/260420-dsm-students-seat-schema-repair/260420-dsm-PLAN.md .planning/STATE.md
  - dotnet test Tests/TeacherRegressionTests/TeacherRegressionTests.csproj --framework net8.0 --filter AdminBootstrap
---

# Quick Task 260420-dsm Plan

## Objective

定位 `teacher/teachermanage` 页面报出的 `列名 'Sfixedip' 无效`、`列名 'Sseat' 无效`，确认是否为
`Students` 表 schema 与当前代码不一致，并用最小改动补齐初始化脚本与迁移入口，避免老库和新库继续出现同类报错。

## Context

- @teacher/teachermanage.aspx.cs
- @App_Code/Bll/Students.cs
- @App_Code/Dal/Students.cs
- @App_Code/Utility/UpdateGrade.cs
- @App_Code/Utility/DbMigration.cs
- @sql/learnsite.sql
- @sql/learnsite_xg.sql
- @Tests/TeacherRegressionTests/AdminBootstrapRegressionTests.cs
- @.planning/STATE.md

- `teacher/teachermanage.aspx.cs` 在 `ShowStudents()` 中会调用 `BLL.Students.GetActualSeat(...)`。
- `BLL.Students.GetActualSeat(...)` 会继续调用 `SnumGetModel(...)` 读取学生实体中的 `Sseat`。
- `DAL.Students` 多个查询直接 `SELECT ... Sfixedip, Sseat FROM Students`，只要数据库缺列就会在进入学生管理链路时直接报 SQL 异常。
- 仓库里的新总表脚本 `sql/learnsite_xg.sql` 已包含 `SigninCount/Sfixedip/Sseat/Theme`，但当前初始化脚本 `sql/learnsite.sql` 的 `Students` 建表语句仍未包含这些字段。
- 旧式升级补丁 `UpdateGrade.UpdateTable1830()` 会补这四个字段，但它尚未接入 `_DbMigrations` 的受管迁移列表，因此已经切到新迁移机制的数据库可能不会自动补跑这一补丁。

## Task 1

<task type="auto">
  <name>锁定 Students 缺列根因与 repair migration 契约</name>
  <files>Tests/TeacherRegressionTests/AdminBootstrapRegressionTests.cs</files>
  <action>补源码级回归，锁定 `learnsite.sql` 必须创建 `Students.SigninCount/Sfixedip/Sseat/Theme`，并且 `_DbMigrations` 必须登记一个指向 `UpdateTable1830()` 的 repair migration。</action>
  <verify>
    <automated>dotnet test Tests/TeacherRegressionTests/TeacherRegressionTests.csproj --framework net8.0 --filter AdminBootstrap</automated>
  </verify>
  <done>测试能明确指出 fresh init 脚本与 managed migration 都覆盖了 Students 座位相关字段。</done>
</task>

## Task 2

<task type="auto">
  <name>补齐 Students 座位字段的初始化脚本与迁移登记</name>
  <files>sql/learnsite.sql, App_Code/Utility/DbMigration.cs, App_Code/Utility/UpdateGrade.cs</files>
  <action>在 `sql/learnsite.sql` 的 `Students` 建表定义中补齐缺失字段与默认值；在 `DbMigration.AllMigrations` 中新增最小 repair migration，复用 `UpdateGrade.UpdateTable1830()`；同步让版本判断把这组字段视为最新 schema 的组成部分。</action>
  <verify>
    <automated>git diff --check -- sql/learnsite.sql App_Code/Utility/DbMigration.cs App_Code/Utility/UpdateGrade.cs Tests/TeacherRegressionTests/AdminBootstrapRegressionTests.cs</automated>
    <automated>dotnet test Tests/TeacherRegressionTests/TeacherRegressionTests.csproj --framework net8.0 --filter AdminBootstrap</automated>
  </verify>
  <done>新库初始化直接具备 Students 座位字段；老库若缺字段，可通过新 repair migration 自动补齐。</done>
</task>

## Success Criteria

- `teacher/teachermanage` 报错根因被确认到 `Students` 表 schema 缺列，而不是页面逻辑本身。
- `sql/learnsite.sql` 与当前受管迁移链对 `Students` 表的座位相关字段保持一致。
- `dotnet test Tests/TeacherRegressionTests/TeacherRegressionTests.csproj --framework net8.0 --filter AdminBootstrap` 通过。
