---
quick_id: 260417-dqn
title: 清理 260417-d9e 本地提交链中误带入的无关 .docx 文件
status: ready
created: 2026-04-17
type: quick
files_expected:
  - homework/2008/7/1/2002/5002/s2200871_2002_5002_68.docx
  - Tests/unit/missionedit-import.test.js
  - js/missionedit.js
  - teacher/missionedit.aspx
  - teacher/missionedit.aspx.cs
  - App_Themes/Teacher/missionedit.css
must_haves:
  - 仅清理 `37dde3d` 提交链中误加入的 `homework/2008/7/1/2002/5002/s2200871_2002_5002_68.docx`，`260417-d9e` 相关 `missionedit` 改动必须完整保留。
  - 只重写本地尚未推送的 `dev` 提交历史；`origin/dev` 已共享历史不得改写。
  - 清理完成后，当前分支相对 `origin/dev` 的文件列表中不再出现该 `.docx`，且工作树保持干净。
verification:
  - git status --short && git diff --name-only origin/dev...HEAD && git log --stat --oneline -- homework/2008/7/1/2002/5002/s2200871_2002_5002_68.docx
---

# Quick Task 260417-dqn Plan

## Objective

把 `260417-d9e` 这一串本地提交里误混入的学生作业 `.docx` 从 git 历史和当前分支差异中清掉，同时保留真正需要的 `missionedit` 代码与测试改动。这个 quick task 只处理本地未推送历史，不做功能变更。

## Context

- @.planning/STATE.md
- @.planning/quick/260417-d9e-teacher-missionedit-aspx-1-2-markdown-ma/260417-d9e-PLAN.md
- `git status -sb` 当前为 `dev...origin/dev [ahead 9]`
- `git show --stat 37dde3d` 可见误提交文件：`homework/2008/7/1/2002/5002/s2200871_2002_5002_68.docx`

## Task 1

<task type="auto">
  <name>冻结清理边界并建立本地回退锚点</name>
  <files>homework/2008/7/1/2002/5002/s2200871_2002_5002_68.docx, Tests/unit/missionedit-import.test.js, js/missionedit.js, teacher/missionedit.aspx, teacher/missionedit.aspx.cs, App_Themes/Teacher/missionedit.css</files>
  <action>先确认工作树为空、目标分支仍是仅本地领先的 `dev`，并为当前 `HEAD` 建一个仅本地使用的安全锚点（例如 `backup/260417-dqn-before-docx-cleanup`）。同时记录误提交文件路径、首次出现的提交 `37dde3d`、以及需要保留的 `missionedit` 文件集合。不要在这一步修改任何业务文件；目标是给后续历史重写提供可回退坐标，避免误伤本地功能提交。</action>
  <verify>
    <automated>git status --short && git branch --show-current && git status -sb && git show --stat --name-only --format=fuller 37dde3d</automated>
  </verify>
  <done>已有明确的回退锚点与清理边界，确认只会处理本地未推送提交，且已锁定唯一需要移除的 `.docx` 路径。</done>
</task>

## Task 2

<task type="auto">
  <name>重写本地提交链并从所有相关提交中剔除误加入的 .docx</name>
  <files>homework/2008/7/1/2002/5002/s2200871_2002_5002_68.docx, Tests/unit/missionedit-import.test.js, js/missionedit.js, teacher/missionedit.aspx, teacher/missionedit.aspx.cs, App_Themes/Teacher/missionedit.css</files>
  <action>基于 Task 1 的安全锚点，对当前本地 `dev` 历史做一次非交互式重写，把 `homework/2008/7/1/2002/5002/s2200871_2002_5002_68.docx` 从 `37dde3d..HEAD` 的提交链中完全移除，同时保留 `missionedit` 的测试、脚本、页面和样式改动。优先使用可脚本化方案（如 `git filter-branch` 的 `index-filter` 针对单一路径执行 `git rm --cached --ignore-unmatch`），不要用 `git rebase -i`。若重写后该 `.docx` 只是在历史里消失但工作树还残留未跟踪文件，再按需删除工作树副本，确保最终分支差异里也没有它。</action>
  <verify>
    <automated>git log --stat --oneline -- homework/2008/7/1/2002/5002/s2200871_2002_5002_68.docx && git diff --name-only origin/dev...HEAD</automated>
  </verify>
  <done>当前 `dev` 相对 `origin/dev` 的差异只剩 `260417-d9e` 真实需要的代码与计划文件，误加入的 `.docx` 不再存在于本地提交链和最终 diff 中。</done>
</task>

## Task 3

<task type="auto">
  <name>验证清理结果并确认 missionedit 改动未受损</name>
  <files>Tests/unit/missionedit-import.test.js, js/missionedit.js, teacher/missionedit.aspx, teacher/missionedit.aspx.cs, App_Themes/Teacher/missionedit.css</files>
  <action>清理完成后，重新检查分支状态、差异文件列表和目标 `.docx` 的提交历史，并补跑 `260417-d9e` 既有自动化验证，确认历史重写没有丢失业务代码。重点核对 `missionedit` 相关文件仍在当前分支差异中，且 Vitest 回归仍通过；不要在验证阶段再引入新的提交整理动作。</action>
  <verify>
    <automated>git status --short && git diff --name-only origin/dev...HEAD && test -z "$(git log --oneline -- homework/2008/7/1/2002/5002/s2200871_2002_5002_68.docx)" && npx vitest run Tests/unit/missionedit-import.test.js</automated>
  </verify>
  <done>工作树干净、误提交 `.docx` 已完全消失、`missionedit` 自动化测试通过，说明这次清理只影响 git 历史卫生，不影响功能结果。</done>
</task>

## Success Criteria

- `git diff --name-only origin/dev...HEAD` 不再列出 `homework/2008/7/1/2002/5002/s2200871_2002_5002_68.docx`。
- `git log --oneline -- homework/2008/7/1/2002/5002/s2200871_2002_5002_68.docx` 在当前分支范围内为空，说明误文件已从本地提交链移除。
- `npx vitest run Tests/unit/missionedit-import.test.js` 仍通过，`260417-d9e` 的真实功能改动未丢失。
- `git status --short` 为空，分支可继续正常提交或后续推送。
