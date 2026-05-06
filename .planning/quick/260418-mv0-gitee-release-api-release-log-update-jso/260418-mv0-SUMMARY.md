---
phase: quick-260418-mv0
plan: 260418-mv0
subsystem: release-versioning
tags: [release-log, update-json, gitee-raw, webforms, docs]
requires: []
provides:
  - teacher/manager 在线更新检测切换到 raw release.log + update.json
  - 发布流程校验 update.json 与 release.log 同步
  - 回归测试锁定 raw 元数据契约
affects: [teacher-shell, manager-shell, release-script, contributing, regression-tests]
tech-stack:
  added: [update.json]
  patterns: [raw-release-metadata, silent-update-downgrade, release-metadata-validation]
key-files:
  created: [.planning/quick/260418-mv0-gitee-release-api-release-log-update-jso/260418-mv0-SUMMARY.md, update.json]
  modified: [scripts/build_release.sh, CONTRIBUTING.md, teacher/Teach.master, manager/Manage.master, Tests/TeacherRegressionTests/TeacherRegressionTests.cs, .planning/STATE.md]
key-decisions:
  - "远端是否有新版本只读取 raw release.log，远端下载入口与更新说明只读取 raw update.json。"
  - "raw update.json 即使没有 JSON content-type，也按文本解析后做 JSON 校验，以兼容仓库 raw 返回。"
  - "downloadUrl 缺失时回退 htmlUrl 或 releases 页面，但两个字段都缺失时静默不展示更新入口。"
patterns-established:
  - "Version detection pattern: 先比较 release.log，再按需读取 update.json，且 version 必须一致。"
requirements-completed: []
duration: 0min
completed: 2026-04-18
---

# Quick task 260418-mv0 Summary

**系统在线更新检测已从 Gitee release API 切换为仓库 raw `release.log`
和 `update.json` 双文件契约，页面继续只依赖服务端输出的
`data-current-version`，并在任何远端异常下静默降级。**

## Performance

- **Duration:** 0min
- **Completed:** 2026-04-18T08:39:11Z
- **Tasks:** 3
- **Files modified:** 6

## Accomplishments

- 新增根目录 `update.json`，并在发布脚本中强制校验它与
  `release.log` 的版本同步。
- 将教师端与管理端的更新检测改成先读 raw `release.log`，仅在远端
  版本更高时再读 raw `update.json`。
- 更新回归测试，防止后续退回 `releases/latest`、`tag_name` 或
  `browser_download_url` 依赖。

## Task commits

1. **Task 1: 建立远端更新元数据契约** - `4491b01` (build)
2. **Task 2: 切换 teacher/manager 更新检测到 raw 元数据** - `2d12aea` (fix)
3. **Task 3: 补强版本检测源码级回归断言** - `d236285` (test)

## Files created/modified

- `update.json` - 新的远端更新元数据契约文件。
- `scripts/build_release.sh` - 发布前写入 `release.log` 并校验
  `update.json` 字段与版本一致。
- `CONTRIBUTING.md` - 明确 raw 元数据维护与发版步骤。
- `teacher/Teach.master` - 改为读取 raw `release.log` 与 `update.json`。
- `manager/Manage.master` - 改为读取 raw `release.log` 与 `update.json`。
- `Tests/TeacherRegressionTests/TeacherRegressionTests.cs` - 锁定新契约与
  静默降级行为。

## Decisions made

- 仓库 raw `update.json` 视为文本读取后再做 JSON 解析，避免因响应头差异误判。
- 更新入口只有在 `update.json.version` 与远端 `release.log` 完全一致时才展示。
- `downloadUrl`、`htmlUrl` 全缺失时不再退回硬编码弹窗，而是直接静默跳过。

## Deviations from plan

### Auto-fixed issues

**1. [Rule 1 - Bug] 兼容 raw `update.json` 的非 JSON content-type 返回**
- **Found during:** Task 2
- **Issue:** 仓库 raw 地址可能返回普通文本 content-type，若强依赖
  `content-type` 包含 `json` 会错误跳过合法 `update.json`。
- **Fix:** 改为始终读取文本后执行 `JSON.parse`，解析失败再静默降级。
- **Files modified:** `teacher/Teach.master`, `manager/Manage.master`

**2. [Rule 2 - Missing critical functionality] 补齐更新链接缺失时的静默保护**
- **Found during:** Task 2
- **Issue:** 当 `downloadUrl` 与 `htmlUrl` 都缺失时，页面仍会回退到硬编码
  releases 页，不符合“链接缺失时不展示更新入口”的约束。
- **Fix:** 新增 `hasUpdateLink` 校验，链接全缺失时只 `console.warn` 并跳过显示。
- **Files modified:** `teacher/Teach.master`, `manager/Manage.master`

## Issues encountered

- 原有 `VersionDetection` 回归测试仍断言 `releases/latest` 与 `tag_name`，
  已在 Task 3 同步更新。

## Self-check: PASSED

- Found summary path: `.planning/quick/260418-mv0-gitee-release-api-release-log-update-jso/260418-mv0-SUMMARY.md`
- Found task commits: `4491b01`, `2d12aea`, `d236285`
