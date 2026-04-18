---
phase: quick-260418-hb3
plan: 260418-hb3
subsystem: ui
tags: [webforms, ai-provider, aspnet, javascript, css, regression-tests]
requires: []
provides:
  - AI Provider 编辑保持旧 API Key 的空值契约
  - provider modal 局部按钮样式收口
  - Windows 下 provider 测试请求的 TLS 与脱敏修复
affects: [teacher-aiconfig, provider-testing, regression-tests]
tech-stack:
  added: []
  patterns: [blank-means-keep-secret, provider-modal-scoped-styles, sanitized-provider-test-errors]
key-files:
  created: [Tests/CommonLogicTests/CourseActivityPlanDraftTestShim.cs, .planning/quick/260418-hb3-teacher-aiconfig-aspx-1-ai-provider-moda/260418-hb3-SUMMARY.md]
  modified: [teacher/aiconfig.aspx, js/aiconfig.js, teacher/aiprovider_api.ashx, App_Themes/Teacher/aiconfig.css, Tests/CommonLogicTests/CommonLogicTests.cs, Tests/CommonLogicTests/CommonLogicTests.csproj, Tests/TeacherRegressionTests/TeacherRegressionTests.cs]
key-decisions:
  - "编辑已有 provider 时前端永远不回填脱敏 ApiKey，留空即表示保持旧值。"
  - "provider modal 样式只用 .ai-config #providerModal 前缀覆盖，避免继续触发 Teach.master 的全局 button 规则。"
  - "Windows 兼容修复落在 TestConnection 请求初始化与错误脱敏层，不改现有 OpenAI 兼容请求格式。"
patterns-established:
  - "Secret retention pattern: 编辑密钥类字段时，只有用户明确输入新值才提交覆盖。"
  - "Modal containment pattern: 主题页局部弹窗样式必须带页面容器和弹窗容器前缀。"
requirements-completed: []
duration: 0min
completed: 2026-04-18
---

# Quick task 260418-hb3 Summary

**AI Provider 编辑现在稳定保留旧密钥、provider 弹窗按钮样式只在本页局部生效，且 Windows 下连接测试改为显式 TLS 初始化并对错误消息做密钥脱敏。**

## Performance

- **Duration:** 0min
- **Started:** 2026-04-18T04:38:47Z
- **Completed:** 2026-04-18T04:38:47Z
- **Tasks:** 3
- **Files modified:** 8

## Accomplishments

- 前端编辑 provider 时不再把脱敏 `ApiKey` 回填进密码框，保存/测试只在用户输入新 key 时提交 `apiKey`。
- 后端更新与测试链路改成空值复用旧 key，不再依赖 `StartsWith("********")` 这样的掩码判断。
- provider modal 的关闭、测试、取消、保存按钮增加局部语义类，并用 `.ai-config #providerModal` 选择器收口样式覆盖。
- `TestConnection` 增加 TLS/HTTP 请求初始化与错误脱敏逻辑，避免 Windows 端协议协商问题和响应泄露密钥。

## Task commits

1. **Task 1: 修复 API Key 保留契约** - `196d04a` (fix)
2. **Task 2: 收口 provider modal 按钮样式** - `567328c` (fix)
3. **Task 3: 修复 Windows provider 测试报错** - `ff24947` (fix)

## Files created/modified

- `js/aiconfig.js` - 编辑/复制 provider 时改为空 key 提交契约，并补留空提示文案。
- `teacher/aiconfig.aspx` - 给 provider modal 增加 API key 提示文本与局部按钮语义类。
- `teacher/aiprovider_api.ashx` - 更新空 key 复用逻辑，补 TLS 初始化、请求参数和错误脱敏。
- `App_Themes/Teacher/aiconfig.css` - 只为 provider modal 覆盖局部按钮默认、hover、focus、disabled 样式。
- `Tests/CommonLogicTests/CommonLogicTests.cs` - 增加 API key 保留契约源码回归断言。
- `Tests/CommonLogicTests/CommonLogicTests.csproj` - 补进已有 net8 回归测试所需的 resolver 源文件。
- `Tests/CommonLogicTests/CourseActivityPlanDraftTestShim.cs` - 为 CommonLogicTests 提供最小 BLL shim，绕开现有测试工程依赖缺口。
- `Tests/TeacherRegressionTests/TeacherRegressionTests.cs` - 增加 provider modal 样式与 Windows handler 源码回归断言。

## Decisions made

- 使用“空值保持旧密钥”作为唯一稳定契约，比依赖浏览器收到的掩码字符串更可靠。
- Windows 兼容修复优先采用 `ServicePointManager.SecurityProtocol`、`HttpVersion.Version11`、`KeepAlive = false` 这样的请求初始化，而不是改动 provider payload。
- 回归测试继续使用源码契约断言，避免把真实密钥或真实网络调用带入测试。

## Deviations from plan

### Auto-fixed issues

**1. [Rule 3 - Blocking] 补齐 CommonLogicTests 的依赖缺口以完成计划验证**
- **Found during:** Task 1
- **Issue:** 计划要求运行 `CommonLogicTests` 的 AIProvider 过滤测试，但测试工程原先缺少 `CourseActivityPlanDraft` 与 `WebCoursewareRuntimePayloadResolver` 依赖，导致目标过滤测试前的编译阶段失败。
- **Fix:** 在测试工程中补入 `WebCoursewareRuntimePayloadResolver.cs` 链接，并新增仅供测试编译的 `CourseActivityPlanDraft` shim。
- **Files modified:** `Tests/CommonLogicTests/CommonLogicTests.csproj`, `Tests/CommonLogicTests/CourseActivityPlanDraftTestShim.cs`
- **Verification:** `dotnet test Tests/CommonLogicTests/CommonLogicTests.csproj --framework net8.0 --filter "FullyQualifiedName~AIProvider" --logger "console;verbosity=minimal"`
- **Committed in:** `196d04a`

---

**Total deviations:** 1 auto-fixed (1 blocking)
**Impact on plan:** 仅补测试工程缺失依赖以完成计划指定验证，没有扩大业务范围。

## Issues encountered

- `TeacherRegressionTests` 的 net48 testhost 在当前 Linux SDK 环境缺少 `testhost.net48.exe`，因此改用同一测试项目的 net8.0 目标完成计划中的源码级 AIProvider 回归验证。
- `CommonLogicTests` 的计划命令在当前仓库会先编译全部测试源码，所以需要先修复既有测试项目引用缺口后，才能执行 AIProvider 过滤测试。

## User setup required

None - no external service configuration required.

## Next phase readiness

- teacher 端 AI Provider 编辑、测试和 modal UI 契约已被回归测试锁定，后续相关 quick task 可以直接沿用。
- 若后续需要恢复 net48 本地测试执行，需要补齐当前 SDK 环境中的 .NET Framework testhost。

## Known stubs

- `Tests/CommonLogicTests/CourseActivityPlanDraftTestShim.cs:1` - 该 shim 只用于补齐 CommonLogicTests 编译依赖，不参与真实业务执行；后续若测试工程正式引入完整 BLL/DAL 依赖，可删除此占位实现。

## Self-check: PASSED

- Found summary path: `.planning/quick/260418-hb3-teacher-aiconfig-aspx-1-ai-provider-moda/260418-hb3-SUMMARY.md`
- Found task commits: `196d04a`, `567328c`, `ff24947`
