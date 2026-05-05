---
id: 260504-wbh
type: quick
branch: fix/courseedit-style-tag-editor-switch-IJKU3N
base: origin/dev
issue: IJKU3N
files_modified:
  - js/courseedit.js
---

# Fix: courseedit.aspx 中 style 标签导致 KindEditor 误切换为 Vditor

## Objective

修复 teacher/courseedit.aspx 中，当保存内容包含 `<style>` 标签时，再次编辑时编辑器自动从 KindEditor 切换为 Vditor 的问题。

## Root Cause

`js/courseedit.js` 的 `isLikelyMarkdown()` 函数中，正则 `/^\s*[-*+]\s/m` 用于检测 Markdown 无序列表项（如 `* item`），但也匹配 CSS 通用选择器 `* { ... }`，导致包含 `<style>` 块的内容被误判为 Markdown，触发编辑器自动切换。

## Task

### Task 1: 在 Markdown 检测前剥离 style 块

**File:** `js/courseedit.js`

**Action:** 在 `autoSelectInitialEditor()` 中调用 `isLikelyMarkdown()` 前，用 regex 移除内容中的 `<style>...</style>` 块。

```javascript
var contentForDetection = field.value.replace(/<style[\s\S]*?<\/style>/gi, '');
if (isLikelyMarkdown(contentForDetection)) {
```

## Commit

```
fix(teacher): 修复 courseedit.aspx 中 style 标签导致编辑器误切换为 Vditor (#IJKU3N)
```
