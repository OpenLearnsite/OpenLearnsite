---
quick_id: 260417-cnh
title: 修复 teacher/courseedit.aspx 三种编辑器保存链路，确保 Vditor Markdown 与 KindEditor/WangEditor 的修改都能真正持久化
status: ready
created: 2026-04-17
type: quick
files_expected:
  - teacher/courseedit.aspx
  - teacher/courseedit.aspx.cs
  - js/courseedit.js
  - Tests/unit/courseedit-sync.test.js
must_haves:
  - 使用 KindEditor、WangEditor、Vditor 任一编辑器修改内容后，点击“保存学案”都会把当前可见编辑器的最新内容持久化到课程记录。
  - Vditor 编写的 Markdown 保存后刷新页面仍回显最新内容，不再回退到保存前的旧正文。
  - 保存链路不能只依赖 `Btnedit` 的点击事件；真实表单提交路径也必须先完成编辑器内容同步。
  - 此次修复不能破坏三种编辑器之间的切换与既有活动计划助手写入逻辑。
---

# Quick Task 260417-cnh Plan

## Objective

修复 `teacher/courseedit.aspx` 的正文保存链路。当前 `mcontent` 同时承担 WebForms 提交字段和 KindEditor 宿主的角色，Vditor/WangEditor 编辑后仅改 textarea 值并不够，隐藏编辑器实例与真实提交时机之间存在状态覆盖风险，导致刷新后仍显示旧内容。此次修复要把三种编辑器统一到一个可回归验证的保存入口。

## Context

- @teacher/courseedit.aspx
- @teacher/courseedit.aspx.cs
- @js/courseedit.js
- @.planning/quick/260412-ahe-teacher-courseedit-aspx-select-input-vdi/260412-ahe-PLAN.md

## Task 1

<task type="auto" tdd="true">
  <name>建立三编辑器保存回归用例与统一同步契约</name>
  <files>Tests/unit/courseedit-sync.test.js, js/courseedit.js</files>
  <behavior>
    - Test 1: 当前编辑器为 KindEditor 时，提交前同步结果使用 KindEditor 最新 HTML。
    - Test 2: 当前编辑器为 WangEditor 时，提交前同步结果写入 `mcontent`，并同时把 KindEditor 宿主更新到同一份内容，避免旧值在提交阶段反写。
    - Test 3: 当前编辑器为 Vditor 时，提交前同步结果保留最新 Markdown，并同步更新底层提交字段/隐藏宿主，刷新后仍可识别并回显 Markdown。
  </behavior>
  <action>先把 `js/courseedit.js` 中与保存相关的逻辑整理成可测试的统一同步入口（可通过提取纯函数或暴露最小测试钩子完成），围绕“当前可见编辑器 -> WebForms 提交字段 -> KindEditor 宿主/其他编辑器缓存”的单一事实来源建立回归测试。重点覆盖本次缺陷根因：`mcontent` 既是服务端提交字段又被 KindEditor 接管，Vditor/WangEditor 保存后若不把隐藏 KindEditor 状态一并对齐，提交时会被旧内容覆盖。</action>
  <verify>
    <automated>npx vitest run Tests/unit/courseedit-sync.test.js</automated>
  </verify>
  <done>已存在失败前可复现、修复后可通过的自动化回归用例，并明确三种编辑器共享的保存契约。</done>
</task>

## Task 2

<task type="auto">
  <name>把页面保存入口改为统一提交流程并修复 Vditor/WangEditor 持久化</name>
  <files>teacher/courseedit.aspx, js/courseedit.js, teacher/courseedit.aspx.cs</files>
  <action>在页面层把“保存学案”从单纯 `OnClientClick` 扩展为真正覆盖表单提交的统一同步流程：无论点击按钮、触发 `__doPostBack` 还是其他 WebForms 提交路径，都先执行同一套编辑器内容落盘逻辑。`js/courseedit.js` 中修正 `syncContent`/切换逻辑，让当前编辑器内容写入 `mcontent` 后，再把 KindEditor/WangEditor/Vditor 的内部缓存同步到同一份 canonical content，避免任何隐藏实例在 submit 时回写旧值；同时检查 `teacher/courseedit.aspx.cs` 的 `Btnedit_Click` 是否仍按最新 `mcontent.Value` 入库，必要时补保护性处理，但不要改变现有 Markdown 正文的存储语义。</action>
  <verify>
    <automated>npx vitest run Tests/unit/courseedit-sync.test.js</automated>
  </verify>
  <done>三种编辑器的最新内容都通过同一提交入口保存到 `course.Ccontent`；Vditor Markdown 刷新后显示最新版本，KindEditor/WangEditor 保存行为不回退、不串编辑器。</done>
</task>

## Task 3

<task type="auto">
  <name>补页面级自检并锁定回归点</name>
  <files>js/courseedit.js, Tests/unit/courseedit-sync.test.js</files>
  <action>补一组面向页面实际使用方式的轻量自检：覆盖“切换编辑器后直接保存”“活动计划助手向正文追加后立即保存”“空内容/仅 Markdown 语法内容保存”三类场景，确保后续再改编辑器切换逻辑时不会重新引入‘看起来同步了但提交时被旧编辑器状态覆盖’的问题。测试命名和注释写清楚每个场景对应哪条保存风险。</action>
  <verify>
    <automated>npx vitest run Tests/unit/courseedit-sync.test.js</automated>
  </verify>
  <done>回归测试明确覆盖三种高风险路径，执行一次测试即可验证此次缺陷和关键边界场景。</done>
</task>

## Success Criteria

- 在同一门学案中分别用 KindEditor、WangEditor、Vditor 修改正文并保存，刷新后都能看到刚刚保存的新内容。
- Vditor 模式下保存 Markdown 后，重新进入页面会自动识别为 Markdown 内容并回显最新文本，而不是旧 HTML/旧正文。
- 自动化回归测试可稳定通过，并能在未来再次捕获“隐藏编辑器覆盖当前编辑器内容”的问题。
