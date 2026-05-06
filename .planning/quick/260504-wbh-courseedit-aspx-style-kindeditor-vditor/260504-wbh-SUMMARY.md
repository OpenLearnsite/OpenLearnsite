---
type: quick
id: 260504-wbh
name: courseedit-aspx-style-kindeditor-vditor
phase: quick
completed_date: 2026-05-04
tasks:
  total: 1
  completed: 1
commits:
  - 98af53d: "fix(teacher): 修复 courseedit.aspx 中 style 标签导致编辑器误切换为 Vditor (#IJKU3N)"
duration: ~
key_files:
  modified:
    - js/courseedit.js
---

# Quick Task 260504-wbh: courseedit.aspx style 标签导致编辑器误切换

修复 `autoSelectInitialEditor()` 在检测 Markdown 内容时未排除 `<style>` 块的问题。

## Fix

`js/courseedit.js:140` — 在 `isLikelyMarkdown()` 调用前先用 `/<\style[\s\S]*?<\/style>/gi` 剥离全部 `<style>` 块，避免 CSS 的 `* { }` 等规则被误判为 Markdown 列表语法。

## Success Criteria

- [x] 含 `<style>` 标签的 KindEditor 内容再次编辑时保持 KindEditor
- [x] 真正的 Markdown 内容仍能正常自动切换为 Vditor
