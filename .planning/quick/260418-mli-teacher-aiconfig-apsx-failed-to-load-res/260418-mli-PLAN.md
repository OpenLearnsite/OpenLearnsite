---
quick_id: 260418-mli
title: 修复 teacher/aiconfig.aspx 页面在线更新检测在 403 或非 JSON 响应下的控制台报错
status: ready
created: 2026-04-18
type: quick
files_expected:
  - teacher/Teach.master
  - manager/Manage.master
  - Tests/TeacherRegressionTests/TeacherRegressionTests.cs
must_haves:
  - 延续 quick 260418-m34 的版本契约：教师端和管理端都继续使用服务端输出的 `data-current-version`（来自 `release.log`）作为当前版本真值，不能回退为解析页面文案。
  - 在线更新检测遇到 Gitee 返回 403、HTML/纯文本响应或缺失 `tag_name` 时，必须静默降级并只输出可读 `console.warn`，不能再出现 `Unexpected non-whitespace character after JSON` 这类 JSON 解析异常。
  - 远端返回合法 release JSON 时，现有“发现新版并展示下载入口”的行为保持不变：优先 `browser_download_url`，否则回退 release 页面。
---

# Quick Task 260418-mli Plan

## Task 1

收紧 `teacher/Teach.master` 与 `manager/Manage.master` 的在线更新检测实现，按 quick 260418-m34 已确定的 `release.log -> data-current-version -> 前端比较` 链路继续工作，但不要再直接假设远端响应一定可被 `res.json()` 成功解析。为两个母版页补一套一致的“响应守卫”契约：先检查 `res.ok`，再检查 `content-type` 是否为 JSON；必要时改为先读 `res.text()` 再在 `try/catch` 中 `JSON.parse`，把 403、登录页 HTML、限流文本、空响应都统一视为“无更新信息可用”并安全返回。保留现有版本归一化、版本比较和下载链接回退逻辑，不要改动 `teacher/aiconfig.aspx` 的 provider 配置脚本，也不要把错误升级为页面弹窗或阻断主流程。

**验证：** `dotnet test Tests/TeacherRegressionTests/TeacherRegressionTests.csproj --framework net8.0 --filter "FullyQualifiedName~VersionDetection"` 通过，并且源码中教师端/管理端的更新检测不再只剩裸 `return res.json();` 这一条脆弱路径。

## Task 2

补强 `Tests/TeacherRegressionTests/TeacherRegressionTests.cs` 的源码级回归断言，锁定两个母版页都具备相同的“安全解析远端 release 响应”契约：继续使用 `https://gitee.com/api/v5/repos/nylon26/openlearnsite/releases/latest`、继续读取 `data-current-version`，同时新增对响应状态/内容类型保护、非 JSON 静默降级和保留下载入口逻辑的断言。断言要覆盖 teacher 与 manager 两个母版页，避免只修 `teacher/aiconfig.aspx` 当前可见入口而让另一端保留同类隐患。

**验证：** `dotnet test Tests/TeacherRegressionTests/TeacherRegressionTests.csproj --framework net8.0 --filter "FullyQualifiedName~VersionDetection"` 通过；`git diff -- teacher/Teach.master manager/Manage.master Tests/TeacherRegressionTests/TeacherRegressionTests.cs` 只包含更新检测健壮性与对应回归测试改动。
