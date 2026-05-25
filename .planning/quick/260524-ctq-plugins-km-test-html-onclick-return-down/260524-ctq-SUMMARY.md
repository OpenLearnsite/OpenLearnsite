---
phase: quick-260524-ctq
plan: ctq
status: complete
subsystem: plugins-km-download-click-guard
tags: [quick-task, kityminder, km-export, click-handler]
requires:
  - quick-260524-cia
provides:
  - 同步阻止 `href="#"` 默认导航
  - 保持既有 `.km` 本地下载链路不变
affects:
  - plugins/km/test.html
tech-stack:
  added: []
  patterns:
    - inline onclick 同步拦截默认行为
    - 继续复用 `editor.minder.exportData('json')` + Blob 下载
key-files:
  created:
    - .planning/quick/260524-ctq-plugins-km-test-html-onclick-return-down/260524-ctq-SUMMARY.md
  modified:
    - plugins/km/test.html
key-decisions:
  - 点击入口负责 `preventDefault()` 与 `return false`，不再依赖 Promise 返回值控制默认行为。
  - `downloadKmFile()` 继续只负责异步导出与失败提示，不改动 `.km` 下载逻辑。
completed: 2026-05-24
commits:
  - b610fd26
---

# Phase quick-260524-ctq Plan ctq: `.km` 下载点击默认行为修复

**把 `plugins/km/test.html` 的“保存到本地”入口改为同步拦截默认点击行为，避免 `<a href="#">` 因 Promise 返回值失效而触发跳顶或 hash 变化，同时保留原有 `.km` 导出下载链路。**

## 本次改动

- 将下载链接从 `onclick="return downloadKmFile();"` 改为 `onclick="return handleKmDownloadClick(event);"`。
- 新增轻量包装函数 `handleKmDownloadClick(event)`，在同步阶段执行 `preventDefault()`，随后调用现有 `downloadKmFile()`，并 `return false`。
- 保持 `downloadKmFile()` 内的 `editor.minder.exportData('json')`、Blob 下载、文件名与错误提示逻辑不变。

## 验证结果

1. `rg -n "onclick=|downloadKmFile|preventDefault|return false|href=\"#\"" plugins/km/test.html`
   - 通过：命中新点击入口、`preventDefault()`、`return false`、`downloadKmFile()` 与 `href="#"`。
2. `rg -n "onclick=|preventDefault|return false|exportData\('json'\)|保存到本地" plugins/km/test.html && ! rg -n 'onclick="return downloadKmFile\(' plugins/km/test.html`
   - 通过：命中新同步拦截与既有导出链路，且旧的 `return downloadKmFile()` 写法已移除。

## Files Created/Modified

- `plugins/km/test.html` - 为“保存到本地”入口增加同步默认行为拦截 wrapper。
- `.planning/quick/260524-ctq-plugins-km-test-html-onclick-return-down/260524-ctq-SUMMARY.md` - 记录本次 quick task 执行结果。

## Deviations from Plan

None - plan executed exactly as written.

## Known Stubs

None.

## Threat Flags

None.

## Self-check: PASSED

- 已确认 `plugins/km/test.html` 存在并包含同步点击拦截。
- 已确认提交 `b610fd26` 存在于 git 历史中。
- 已确认输出文件 `.planning/quick/260524-ctq-plugins-km-test-html-onclick-return-down/260524-ctq-SUMMARY.md` 已生成。
