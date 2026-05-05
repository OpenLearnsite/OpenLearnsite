---
quick_id: 260419-dbi
title: 修复全新数据库首次初始化时的缺库报错与建表重放失败
status: completed
created: 2026-04-19
type: quick
files_expected:
  - upgrade.aspx.cs
  - App_Code/Utility/DatabaseSetupHelper.cs
  - Tests/TeacherRegressionTests/AdminBootstrapRegressionTests.cs
  - .planning/STATE.md
must_haves:
  - 必须同时解释并修复两个连续症状：升级页首次打开时对不存在的目标库探测触发 `Cannot open database`，以及初始化链路重试时重放 `sql/learnsite.sql` 导致 `Autonomic` 重复创建失败。
  - 修复必须保持现有 quick workflow gates，不新开初始化通道，继续复用 `upgrade.aspx.cs` 与 `DatabaseSetupHelper`。
  - 必须补回归，锁定“目标库不存在时不提前探测版本”和“目标库已有基础表时不再重放整包建表脚本”两个契约。
verification:
  - dotnet test Tests/TeacherRegressionTests/TeacherRegressionTests.csproj --framework net8.0 --filter AdminBootstrap
---

# Quick Task 260419-dbi Plan

## Objective

修复全新数据库首次初始化失败的问题。当前症状分两段：第一次进入
`upgrade.aspx` 时会先报 `Cannot open database "learnsite" requested by the
login`，随后点击初始化或重试时又因部分基础表已经建成，重放
`sql/learnsite.sql` 报出 `There is already an object named 'Autonomic' in the database.`
这次 quick 修复需要把根因锁定为“缺库场景误探测目标库版本”与“初始化
重试语义过宽导致整包 SQL 被重复执行”，并以最小改动修正。

## Context

- @.planning/STATE.md
- @AGENTS.md
- @upgrade.aspx.cs
- @App_Code/Utility/DatabaseSetupHelper.cs
- @App_Code/Utility/SqlHelper.cs
- @Tests/TeacherRegressionTests/AdminBootstrapRegressionTests.cs
- @sql/learnsite.sql

- `upgrade.aspx.cs:47-61` 在页面加载时即尝试 `IsDatabaseAvailable()` 和
  `UpdateGrade.GetCurrentVersion()`；当 SQL Server 可连通但目标库尚未创建时，
  这一步会直接触发 “Cannot open database” 错误。
- `upgrade.aspx.cs:698-710` 的首次初始化链路会先建库，再调用
  `DatabaseSetupHelper.CreateTableWithRetry(...)`。
- `DatabaseSetupHelper.CreateTableWithRetry(...)` 之前每次重试都会再次执行
  `SqlHelper.CreateTable(connectionString)`，一旦首轮已把 `Autonomic` 等基础表
  建出来，而后续失败发生在更晚阶段，再次整包导入就会撞上“对象已存在”。

## Task 1

<task type="auto" tdd="true">
  <name>补回归锁定首次缺库探测与初始化重放失败模式</name>
  <files>Tests/TeacherRegressionTests/AdminBootstrapRegressionTests.cs</files>
  <behavior>
    - Test 1: 升级页首次加载时，若目标数据库尚不存在，不再直接探测目标库版本。
    - Test 2: 初始化重试时，若目标库已存在业务表，不再重放 `SqlHelper.CreateTable(connectionString)`。
  </behavior>
  <action>在现有 AdminBootstrap 回归文件中追加两条源码级断言，直接锁定本次缺陷的两个根因契约，避免未来再次回退到“先探测缺库目标库”或“每次重试都整包建表”。</action>
  <verify>
    <automated>dotnet test Tests/TeacherRegressionTests/TeacherRegressionTests.csproj --framework net8.0 --filter AdminBootstrap</automated>
  </verify>
  <done>回归能明确指出首次缺库场景和部分初始化成功后的重试场景都被当前实现覆盖。</done>
</task>

## Task 2

<task type="auto">
  <name>收紧升级页缺库探测与初始化重试语义</name>
  <files>upgrade.aspx.cs, App_Code/Utility/DatabaseSetupHelper.cs</files>
  <action>在 `upgrade.aspx.cs` 中先判断目标数据库是否存在，缺库时直接显示“未创建”，不要再去打开目标库读取版本；在 `DatabaseSetupHelper` 中增加“目标库是否已存在用户表”的检查，一旦首轮建表已经成功落库，后续重试只补跑共享 admin guard，不再重放整包 `learnsite.sql`。</action>
  <verify>
    <automated>dotnet test Tests/TeacherRegressionTests/TeacherRegressionTests.csproj --framework net8.0 --filter AdminBootstrap</automated>
  </verify>
  <done>首次初始化流程不再先报缺库异常；若首轮已把基础表建出来，后续重试不会再因 `Autonomic` 已存在而失败。</done>
</task>

## Success Criteria

- `upgrade.aspx` 在“SQL Server 可连通但目标库不存在”场景下不再主动探测缺失库。
- 初始化链路的重试只覆盖“连接/后续补齐”失败，不再无条件重放基础建表脚本。
- `dotnet test Tests/TeacherRegressionTests/TeacherRegressionTests.csproj --framework net8.0 --filter AdminBootstrap` 通过。
