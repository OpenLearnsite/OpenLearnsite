---
quick_id: 260418-nbf
title: 判断当前实例是否为较新的 dev 分支版本
status: completed
completed: 2026-04-18
commits:
  - a820ec0
  - dda804a
  - b37a37c
files:
  - App_Code/Common/GitBuildInfoHelper.cs
  - App_Code/Common/WordProcess.cs
  - teacher/Teach.master
  - teacher/Teach.master.cs
  - manager/Manage.master
  - manager/Manage.master.cs
  - teacher/systeminfo.aspx
  - teacher/systeminfo.aspx.cs
  - Tests/CommonLogicTests/CommonLogicTests.cs
  - Tests/CommonLogicTests/CommonLogicTests.csproj
  - Tests/TeacherRegressionTests/TeacherRegressionTests.cs
  - CONTRIBUTING.md
---

# Quick Task 260418-nbf Summary

**在保留 `release.log` 为唯一版本真值的前提下，为 teacher/manager 页面补充源码分支与短提交识别，并在 dev 场景明确提示远端比较仅代表发布线版本。**

## Completed work

1. 新增 `GitBuildInfoHelper`，支持读取 `.git/HEAD`、loose refs、`packed-refs`，并在异常时静默降级。
2. 通过 `WordProcess.CurrentBuildInfo()` 统一暴露版本号与 Git 附加元数据。
3. teacher/manager 母版页展示 branch/commit build 标识，且 dev 分支显示“远端比较仅代表发布线版本”提示。
4. `teacher/systeminfo.aspx` 增加“当前实例来源”与“当前分支 / 提交”展示。
5. Common/Teacher 回归测试锁定“版本真值 + 分支识别 + 静默降级”契约。
6. `CONTRIBUTING.md` 补充 dev 分支判断说明（按用户约束未提交，留给后续 docs 提交）。

## Task commits

1. **Task 1** - `a820ec0` `feat(260418-nbf): 增加源码分支识别构建元数据`
2. **Task 2** - `dda804a` `feat(260418-nbf): 在教师端和管理端展示源码构建信息`
3. **Task 3 (code regressions)** - `b37a37c` `test(260418-nbf): 锁定版本真值与 Git 附加元数据契约`

## Verification

- `dotnet test Tests/CommonLogicTests/CommonLogicTests.csproj --framework net8.0 --filter "FullyQualifiedName~GitBuildInfo|FullyQualifiedName~ReleaseLog"`
- `dotnet test Tests/TeacherRegressionTests/TeacherRegressionTests.csproj --framework net8.0 --filter "FullyQualifiedName~VersionDetection|FullyQualifiedName~BuildInfo"`
- `rg "data-current-branch|data-current-commit|开发分支构建|release.log" teacher/Teach.master teacher/Teach.master.cs manager/Manage.master manager/Manage.master.cs teacher/systeminfo.aspx.cs`

## Deviations from plan

None - plan executed as intended.

## Notes for orchestrator

- `CONTRIBUTING.md` is intentionally modified but uncommitted because the quick-task constraint requires per-task commits to stay code-only.
- `.planning/quick/260418-nbf-dev/260418-nbf-SUMMARY.md` is intentionally uncommitted.
