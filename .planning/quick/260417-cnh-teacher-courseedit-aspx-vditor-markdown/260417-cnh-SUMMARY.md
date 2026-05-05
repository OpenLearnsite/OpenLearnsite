---
quick_id: 260417-cnh
title: 修复 teacher/courseedit.aspx 三种编辑器保存链路，确保 Vditor Markdown 与 KindEditor/WangEditor 的修改都能真正持久化
status: completed
completed: 2026-04-17
files_changed:
  - js/courseedit.js
  - teacher/courseedit.aspx
  - teacher/courseedit.aspx.cs
  - Tests/unit/courseedit-sync.test.js
  - .planning/STATE.md
verification:
  - npx vitest run Tests/unit/courseedit-sync.test.js
---

# Quick Task 260417-cnh Summary

## Delivered

- 为 `teacher/courseedit.aspx` 的三种编辑器补了统一保存契约：提交前先把当前可见编辑器内容收敛成一份 canonical content，再同步到 WebForms 提交字段、KindEditor 宿主和 Vditor 缓存，避免隐藏编辑器把旧值反写回来。
- 在 `js/courseedit.js` 中新增统一提交流程，除了按钮 `OnClientClick` 外，还覆盖了表单 `submit` 与 `__doPostBack` 路径；这样无论是直接点“保存学案”、切换编辑器后立即提交，还是其它 WebForms 提交入口，都会先完成编辑器内容同步。
- 保持 `teacher/courseedit.aspx.cs` 继续以 `mcontent.Value` 为准入库，并补了空白内容保护，避免仅空格或被规范化后的空正文误入库。
- 新增 `Tests/unit/courseedit-sync.test.js`，覆盖 KindEditor / WangEditor / Vditor 三种主链路，以及“切换编辑器后直接保存”“活动计划助手追加后立即保存”“仅 Markdown 语法内容保存”三类高风险回归场景。

## Verification

- `npx vitest run Tests/unit/courseedit-sync.test.js`

## Notes

- 本次没有改动 Markdown 的存储语义：Vditor 仍以 Markdown 文本入库，但在提交前会同步隐藏宿主状态，避免刷新后回退到旧 HTML 或旧正文。
