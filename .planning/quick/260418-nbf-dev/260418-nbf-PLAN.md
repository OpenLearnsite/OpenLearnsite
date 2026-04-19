---
quick_id: 260418-nbf
title: 判断当前实例是否为较新的 dev 分支版本
status: ready
created: 2026-04-18
type: quick
files_expected:
  - App_Code/Common/GitBuildInfoHelper.cs
  - App_Code/Common/WordProcess.cs
  - teacher/Teach.master
  - teacher/Teach.master.cs
  - manager/Manage.master
  - manager/Manage.master.cs
  - teacher/systeminfo.aspx.cs
  - Tests/CommonLogicTests/CommonLogicTests.cs
  - Tests/TeacherRegressionTests/TeacherRegressionTests.cs
  - CONTRIBUTING.md
must_haves:
  - `release.log` 继续作为当前版本号唯一真值，不能因为补充 dev 判断而回退为解析页面文案或远端接口。
  - 当站点运行在带 `.git` 的源码工作区时，教师端/管理端至少能展示当前分支名与短提交号，从而判断“这是 dev 上的本地较新版本”。
  - 当当前实例识别为 `dev`（或非发布分支）时，在线更新提示必须明确说明远端比较对象仍是仓库发布元数据，不能把 master 发布结果误写成“你的 dev 一定更旧”。
  - `.git` 缺失、HEAD 异常、ref 缺失或读取失败时必须静默降级，只显示现有 `release.log` 版本，不影响页面主流程。
  - 文档与回归测试必须锁定“版本真值 + 分支识别 + 静默降级”三项契约，避免后续只剩版本号而再次无法判断 dev 版本来源。
---

# Quick Task 260418-nbf Plan

## Task 1

补一层“源码分支识别”服务端契约，在不改变 quick `260418-m34` / `260418-mv0` 已确定版本真值的前提下，新增 `App_Code/Common/GitBuildInfoHelper.cs`（或同级 helper）专门读取仓库工作区的 `.git/HEAD`、对应 ref 文件与 `packed-refs`，返回 `branch`、`commitShort`、`isRepositoryCheckout` 这类最小信息；再在 `WordProcess.cs` 中补统一入口，供母版页代码后端获取“当前版本 + 当前分支/提交摘要”。重点约束：`release.log` 仍只负责版本号，Git 信息只作为附加判断依据；不要把 `.git` 缺失视为错误，也不要要求发布包必须带 `.git`。这样本地如果真跑在 `dev` 且提交比发布版更新，页面就能直接看出“版本号相同但分支/提交不同”。

**验证：** `dotnet test Tests/CommonLogicTests/CommonLogicTests.csproj --framework net8.0 --filter "FullyQualifiedName~GitBuildInfo|FullyQualifiedName~ReleaseLog"` 通过；测试覆盖 `.git/HEAD` 指向分支、detached HEAD、packed-refs 命中与 `.git` 缺失回退场景。

## Task 2

把这套分支/提交信息接到教师端与管理端实际可见的位置：`teacher/Teach.master.cs`、`manager/Manage.master.cs` 输出新的 `data-current-branch` / `data-current-commit`（或等价 server-side label/tooltip），`teacher/Teach.master` 与 `manager/Manage.master` 在现有版本区旁增加轻量 build 标识；`teacher/systeminfo.aspx.cs` 同步补一个更直接的“当前实例来源”展示，便于排查。在线更新脚本保持 quick `260418-mv0` 的 `release.log -> update.json` 流程不变，但若当前分支识别为 `dev` / 非 `master` / 非发布态，就把提示文案改成“当前为开发分支构建，远端比较仅代表发布线版本”，避免用户把 master raw 元数据结果误读为“我本地 dev 一定落后”。不要新增弹窗，不要移除静默降级。

**验证：** `dotnet test Tests/TeacherRegressionTests/TeacherRegressionTests.csproj --framework net8.0 --filter "FullyQualifiedName~VersionDetection|FullyQualifiedName~BuildInfo"` 通过；`rg "data-current-branch|data-current-commit|开发分支构建|release.log" teacher/Teach.master teacher/Teach.master.cs manager/Manage.master manager/Manage.master.cs teacher/systeminfo.aspx.cs` 命中新增契约且未引回旧 release API。

## Task 3

补齐文档与源码级回归，明确“如何判断自己正在用较新的 dev 分支版本”：在 `CONTRIBUTING.md` 增加一小节，写清楚只有源码工作区（保留 `.git`）才能显示分支/提交；发布包通常只能显示 `release.log` 版本，不能反推出是否来自 dev。同步在 `Tests/CommonLogicTests/CommonLogicTests.cs` 与 `Tests/TeacherRegressionTests/TeacherRegressionTests.cs` 锁定三件事：`release.log` 仍是版本真值、Git 信息只是附加元数据、teacher/manager 两端都能在有仓库信息时暴露 branch/commit 并在 dev 场景下调整提示语。这样后续即使继续优化 UI，也不会再丢失“怎么判断当前是 dev 较新版”的核心能力。

**验证：** `dotnet test Tests/CommonLogicTests/CommonLogicTests.csproj --framework net8.0 --filter "FullyQualifiedName~GitBuildInfo|FullyQualifiedName~ReleaseLog" && dotnet test Tests/TeacherRegressionTests/TeacherRegressionTests.csproj --framework net8.0 --filter "FullyQualifiedName~VersionDetection|FullyQualifiedName~BuildInfo"` 通过；`CONTRIBUTING.md` 中能直接找到“dev 分支判断”说明与 `.git` 缺失限制说明。
