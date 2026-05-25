---
quick_id: 260416-smt
title: 排查并修复 student/showmission.aspx 页面样式不正常，确认 StylesheetTheme="Student" 与主题 CSS 自动注入的影响
status: completed
completed: 2026-04-16
files_changed:
  - App_Themes/Student/htmledit.css
  - App_Themes/Student/htmleditor.css
  - .planning/STATE.md
verification:
  - git diff --check -- App_Themes/Student/htmledit.css App_Themes/Student/htmleditor.css .planning/quick/260416-smt-student-showmission-theme-css-scope/260416-smt-PLAN.md
  - grep -n "^\\s*body\\s*\\{$" App_Themes/Student/*.css
commit: TO_BE_FILLED
---

# Quick Task 260416-smt Summary

## Root Cause

- `student/showmission.aspx` 本身只显式引入了 `showmission.css` 和若干 Markdown / Reveal 相关样式。
- 真正的异常来源是页面声明了 `StylesheetTheme="Student"`，ASP.NET 会自动把 `App_Themes/Student/` 下的主题样式加载进页面。
- `App_Themes/Student/htmledit.css` 和 `App_Themes/Student/htmleditor.css` 中存在裸 `body { overflow: hidden; margin: 0; }` 全局规则；这些规则本来只服务 `student/htmledit.aspx` / `student/htmleditor.aspx`，但被主题自动注入后污染了 `student/showmission.aspx`，导致页面滚动和整体布局表现异常。

## Delivered

- 将 `App_Themes/Student/htmledit.css` 的 `body` 规则收敛为 `html:has(.html_banner) body`，仅在 HTML 编辑页结构存在时生效。
- 将 `App_Themes/Student/htmleditor.css` 做同样处理，阻止该页面专用布局规则泄漏到 `showmission.aspx`。
- 保持 `student/showmission.aspx` 与 `StylesheetTheme="Student"` 不变，避免扩大改动面；修复直接落在确认的污染源上。

## Verification

- `git diff --check -- App_Themes/Student/htmledit.css App_Themes/Student/htmleditor.css .planning/quick/260416-smt-student-showmission-theme-css-scope/260416-smt-PLAN.md`
- 检查 `App_Themes/Student/*.css` 中的裸 `body` 规则，确认本次根因文件已不再使用全局 `body` 选择器。

## Notes

- `StylesheetTheme="Student"` 不是直接 bug，但它放大了主题目录中页面专用 CSS 的副作用；后续若继续治理 Student 主题，优先检查 `iframe.css`、`mxgraph.css`、`webstore.css` 等仍含全局 `body` 规则的文件是否也需要按页面作用域收敛。
