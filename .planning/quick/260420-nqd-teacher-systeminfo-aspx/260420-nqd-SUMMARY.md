---
phase: quick-260420-nqd-teacher-systeminfo-aspx
plan: 260420-nqd
subsystem: teacher-systeminfo
tags: [webforms, versioning, release-log, teacher]
requires: []
provides:
  - `teacher/systeminfo.aspx` 的“网站平台版本”只显示 `release.log` 版本真值
  - `systeminfo` 源码级回归测试锁定不再拼接 `SysVerUpdate()`
affects: [teacher-systeminfo-version]
tech-stack:
  added: []
  patterns: [release-log-version-truth]
key-files:
  created:
    - .planning/quick/260420-nqd-teacher-systeminfo-aspx/260420-nqd-PLAN.md
    - .planning/quick/260420-nqd-teacher-systeminfo-aspx/260420-nqd-SUMMARY.md
  modified:
    - teacher/systeminfo.aspx.cs
    - Tests/TeacherRegressionTests/TeacherRegressionTests.cs
    - .planning/STATE.md
key-decisions:
  - "`teacher/systeminfo.aspx` 的网站平台版本继续信任 `CurrentBuildInfo().Version`，也就是 `release.log` 版本真值。"
  - "旧的 `SysVerUpdate()` 硬编码日期不再参与该字段展示，因为它不是平台版本来源。"
patterns-established:
  - "当后台页面展示平台版本时，应只消费 `release.log` 或其封装输出，不把旧更新日期、数据库版本号或文案拼进同一字段。"
requirements-completed:
  - "确认 `teacher/systeminfo.aspx` 的网站平台版本字段混入了 `SysVerUpdate()` 硬编码日期，来源不纯"
  - "将网站平台版本修正为仅显示 `LearnSite` + `buildInfo.Version`"
  - "完成 quick workflow 工件更新、验证记录与状态登记"
duration: 0min
completed: 2026-04-20
---

# Quick task 260420-nqd summary

**`teacher/systeminfo.aspx` 里的“网站平台版本”现在只显示 `LearnSite <release.log 版本>`；
根因是该字段原先虽然读了 `CurrentBuildInfo().Version`，但又额外拼接了 `WordProcess.SysVerUpdate()`
返回的硬编码日期 `2026-1-27`，导致展示值不再是纯粹的平台版本真值。**

## Accomplishments

- 确认项目当前版本治理契约已经明确：`release.log` 是系统当前版本号的唯一权威来源，教师端页面展示版本也必须以它为准。
- 定位 `teacher/systeminfo.aspx.cs` 中 `Label6` 的根因：`Label6.Text = "LearnSite" + buildInfo.Version + "版" + WordProcess.SysVerUpdate();` 把 `release.log` 版本和旧硬编码更新日期混在了一起。
- 将 `Label6` 收口为 `"LearnSite " + buildInfo.Version`，确保“网站平台版本”只显示平台版本真值，不再混入无关日期。
- 在 `Tests/TeacherRegressionTests/TeacherRegressionTests.cs` 增加源码级断言，锁定 `systeminfo` 页面必须直接使用 `buildInfo.Version`，且不得再出现 `SysVerUpdate()` 拼接。

## Verification

- `git diff --check -- teacher/systeminfo.aspx.cs Tests/TeacherRegressionTests/TeacherRegressionTests.cs .planning/quick/260420-nqd-teacher-systeminfo-aspx/260420-nqd-PLAN.md`
- `rg -n "Label6\.Text =|SysVerUpdate\(|release\.log 版本作为真值|LearnSite \" \+ buildInfo\.Version" teacher/systeminfo.aspx.cs Tests/TeacherRegressionTests/TeacherRegressionTests.cs`
- `dotnet test "Tests/TeacherRegressionTests/TeacherRegressionTests.csproj" --framework net8.0 --filter "FullyQualifiedName~BuildInfo_ShouldExposeBranchCommitAndSystemInfoInstanceSourceContracts"`
- `dotnet test "Tests/TeacherRegressionTests/TeacherRegressionTests.csproj"`

## Validation Notes

- 定向回归测试通过：`BuildInfo_ShouldExposeBranchCommitAndSystemInfoInstanceSourceContracts` 已验证本次契约。
- 全量 `TeacherRegressionTests` 仍存在与本任务无关的既有失败，包含 `courseedit.aspx`、`ware*.aspx`、`teacher/start.aspx`、`problem.aspx` 等页面的基线断言与本地 net48 testhost 缺失问题；本次未扩散修复这些历史问题。

## Commit

- 代码提交：`df87cb1` (`fix(teacher): 收口系统信息页平台版本来源`)
- 工件提交：`35a5710` (`docs(quick-260420-nqd): 记录 systeminfo 版本来源修复`)
- 工件回填提交：`78f0a47` (`docs(quick-260420-nqd): 回填提交记录`)

## Self-check: PASSED

- Summary file created at `.planning/quick/260420-nqd-teacher-systeminfo-aspx/260420-nqd-SUMMARY.md`.
- Required workflow gates were preserved: init -> plan -> implementation -> verification -> state update -> atomic commits.
