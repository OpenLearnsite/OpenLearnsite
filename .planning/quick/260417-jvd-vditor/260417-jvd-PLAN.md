---
quick_id: 260417-jvd
title: 审计所有教师端 Vditor 页面保存同步契约
status: ready
created: 2026-04-17
type: quick
files_expected:
  - Tests/unit/vditor-save-sync-audit.test.js
must_haves:
  - `Tests/unit/vditor-save-sync-audit.test.js` 以仓库扫描方式覆盖所有当前存在 `new Vditor(...)` 的教师页，而不是只检查单个代表页。
  - 每个被扫描到的教师页都被断言：页面引入对应 JS、保存按钮存在 `OnClientClick` 同步入口、对应 JS 在 Vditor 分支会把内容回写到真实提交字段。
  - 本次 quick task 默认不改页面逻辑；只有新审计真的抓到缺口时，后续执行才允许最小修复具体页面。
---

# Quick Task 260417-jvd Plan

## Objective

在“源码审计未发现立即回归”的前提下，用一个可持续的仓库级 Vitest 回归测试锁定所有教师端 Vditor 页面保存契约，避免之后新增或改动页面时再次出现“看起来能编辑、实际保存不到字段”的问题。

## Context

- @.planning/STATE.md
- @AGENTS.md
- @package.json
- @Tests/unit/courseedit-sync.test.js
- @Tests/unit/missionedit-import.test.js
- @teacher/problem.aspx
- @js/problem.js

- 已确认当前所有 `new Vditor(...)` JS 文件都已经有某种保存回写逻辑，且 `teacher/problem.aspx` / `js/problem.js` 这一类非标准命名页也没有直接发现缺口。
- 本次 quick scope 要尽量小：优先补“自动化审计护栏”，不要为了找不到的 bug 去重写页面保存逻辑。
- 现有 `courseedit` / `missionedit` 单测已经体现 repo 内编辑器同步契约的写法，本次新增测试应沿用这种“锁契约、少 mock、直接读真实仓库文件”的思路。

## Task 1

<task type="auto">
  <name>新增覆盖全部教师 Vditor 页的保存同步审计测试</name>
  <files>Tests/unit/vditor-save-sync-audit.test.js</files>
  <action>创建一个新的 Vitest 仓库回归测试，直接读取真实的 `teacher/*.aspx` 与 `js/*.js` 文件，不改任何页面逻辑。测试要动态枚举所有包含 `new Vditor(...)` 的教师端脚本，按页面 basename 建立 `teacher/{name}.aspx` ↔ `js/{name}.js` 映射，并覆盖 `problem.aspx` 这种使用 `syncProblemContent()` 的特殊命名。断言至少包括：1）页面实际引用对应 JS；2）页面存在保存按钮的 `OnClientClick` 同步入口（如 `syncContent()` 或 `syncProblemContent()`）；3）对应 JS 存在该同步函数；4）同步函数在 `currentEditor === 'vditor'` 分支会把 Vditor 当前内容写回真实提交字段（如 `mcontent.value = ...` 或等价 payload 字段）。测试失败信息要指明缺失的是哪个页面/脚本/契约点，便于后续精确修复。</action>
  <verify>
    <automated>npx vitest run Tests/unit/vditor-save-sync-audit.test.js</automated>
  </verify>
  <done>仓库里所有当前教师端 Vditor 页面都被自动纳入同一份审计测试，后续新增缺口时会直接在 CI/本地单测中暴露具体页面。</done>
</task>

## Task 2

<task type="auto">
  <name>把新审计接到现有代表性编辑器契约回归链路</name>
  <files>Tests/unit/vditor-save-sync-audit.test.js</files>
  <action>在新测试内补齐最小但明确的允许差异表，确保 repo-wide 审计不会因为历史命名不同而误报，例如 `problem.aspx` 使用 `syncProblemContent()`，而大多数教师页使用 `syncContent()`。不要把断言放宽成“只要出现 Vditor 就算通过”；要把允许差异显式写成白名单/映射，使测试既覆盖 26 个页面，又能稳定表达真实契约。最终验证命令同时运行新审计和现有代表性同步契约测试，确认新增护栏与 `courseedit`、`missionedit` 的既有测试风格兼容。</action>
  <verify>
    <automated>npx vitest run Tests/unit/vditor-save-sync-audit.test.js Tests/unit/courseedit-sync.test.js Tests/unit/missionedit-import.test.js</automated>
  </verify>
  <done>新审计测试既能覆盖全部教师端 Vditor 页，又不会把 `problem` 这类已知合法差异误判为缺陷；现有代表性编辑器同步测试继续通过。</done>
</task>

## Success Criteria

- 新增 1 个 repo 级单元测试文件即可覆盖全部当前教师端 Vditor 页面。
- 测试失败时能直接指出具体页面和缺失契约，而不是只给模糊统计。
- 本次 plan 不要求修改任何教师页保存逻辑；若执行时审计全部通过，则结果应只是新增 durable regression test。
