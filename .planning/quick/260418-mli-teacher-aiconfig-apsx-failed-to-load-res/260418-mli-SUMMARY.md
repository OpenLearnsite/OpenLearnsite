---
phase: quick-260418-mli
plan: 260418-mli
subsystem: release-update-check
tags: [gitee-release, webforms, teacher-shell, manager-shell, regression-tests]
requires:
  - phase: quick-260418-m34
    provides: [release-log-version-contract, data-current-version version source]
provides:
  - teacher 与 manager 母版页在 403、HTML、纯文本和非法 JSON 下静默降级
  - 在线更新检测保留 data-current-version 比较与下载链接回退逻辑
  - 回归测试锁定安全解析 release 响应契约
affects: [teacher-shell, manager-shell, release-check, teacher-aiconfig]
tech-stack:
  added: []
  patterns: [safe-release-response-guard, silent-update-check-downgrade]
key-files:
  created: [.planning/quick/260418-mli-teacher-aiconfig-apsx-failed-to-load-res/260418-mli-SUMMARY.md]
  modified: [teacher/Teach.master, manager/Manage.master, Tests/TeacherRegressionTests/TeacherRegressionTests.cs, .planning/STATE.md]
key-decisions:
  - "远端 release 检测先验证 HTTP 状态与 content-type，再用 res.text() + JSON.parse 做受保护解析，避免裸 res.json() 在非 JSON 响应下抛异常。"
  - "403、HTML 登录页、限流文本、空响应与缺失 tag_name 都统一视为无更新信息，仅输出 console.warn，不打断页面主流程。"
  - "发现新版时继续优先 browser_download_url，缺失时回退 release.html_url 或 release 列表页。"
patterns-established:
  - "Release response guard pattern: teacher/manager 母版页共用状态检查、content-type 守卫和静默降级语义。"
requirements-completed: []
duration: 0min
completed: 2026-04-18
---

# Quick task 260418-mli Summary

**教师端与管理端在线更新检测现在会先守卫 HTTP 状态和内容类型，再安全解析 release JSON，在 Gitee 返回 403、HTML 或非法文本时只记录可读告警而不再触发 JSON 解析异常。**

## Performance

- **Duration:** 0min
- **Started:** 2026-04-18T08:21:28Z
- **Completed:** 2026-04-18T08:22:22Z
- **Tasks:** 2
- **Files modified:** 3

## Accomplishments

- 为 `teacher/Teach.master` 和 `manager/Manage.master` 增加统一的 release 响应守卫，先检查 `res.ok` 和 `content-type`，再通过 `res.text()` + `JSON.parse` 安全解析。
- 把 403、空响应、非 JSON、非法 JSON、缺失 `tag_name` 统一降级为 `console.warn`，保留主流程与页面静默体验。
- 补强 `Tests/TeacherRegressionTests/TeacherRegressionTests.cs`，锁定 data-current-version 契约、安全解析和下载链接回退行为。

## Task commits

1. **Task 1: 收紧 teacher/manager 在线更新检测实现** - `cca658c` (fix)
2. **Task 2: 补强安全解析远端 release 响应回归断言** - `266c89d` (test)

## Files created/modified

- `teacher/Teach.master` - 为教师母版页增加 release 响应状态、内容类型和 JSON 解析保护。
- `manager/Manage.master` - 为管理母版页补齐同样的安全解析与静默降级逻辑。
- `Tests/TeacherRegressionTests/TeacherRegressionTests.cs` - 锁定两个母版页共享的安全解析契约，并防止回退到裸 `res.json()`。

## Decisions made

- 在线更新检测继续信任服务端输出的 `data-current-version`，不回退到解析页面版本文案。
- 非法远端响应属于“无更新信息可用”，应静默降级而不是在控制台抛出 JSON 解析异常。
- 下载入口回退逻辑保持不变，避免修复健壮性时破坏已有升级路径。

## Deviations from plan

None - plan executed exactly as written.

## Issues encountered

None.

## User setup required

None - no external service configuration required.
