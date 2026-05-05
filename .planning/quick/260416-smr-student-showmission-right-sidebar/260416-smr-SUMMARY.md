---
quick_id: 260416-smr
title: 修复 student/showmission.aspx 操作面板在 Student 主题下未固定到右侧的问题
status: completed
completed: 2026-04-16
files_changed:
  - App_Themes/Student/showmission.css
  - .planning/STATE.md
verification:
  - git diff --check -- App_Themes/Student/showmission.css .planning/STATE.md .planning/quick/260416-smr-student-showmission-right-sidebar/260416-smr-PLAN.md .planning/quick/260416-smr-student-showmission-right-sidebar/260416-smr-SUMMARY.md
---

# Quick Task 260416-smr Summary

## Delivered

- 确认根因不是 `student/showmission.aspx` 结构顺序错误，而是 Student 主题的全局遗留规则 `#showcontent { display:flex !important; flex-direction:column !important; }` 覆盖了 `showmission.css` 的 `.prog-grid` 双栏布局。
- 在 `App_Themes/Student/showmission.css` 中仅对 `#showcontent.prog-grid` 增加页面局部覆盖，并显式指定首个主卡片位于第一列、`.prog-sidebar` 位于第二列，确保“操作面板”回到页面右侧。
- 保留现有移动端单栏回落，不改 `student/showmission.aspx` 标记和 Student 主题其它页面的旧样式行为。

## Verification

- `git diff --check -- App_Themes/Student/showmission.css .planning/STATE.md .planning/quick/260416-smr-student-showmission-right-sidebar/260416-smr-PLAN.md .planning/quick/260416-smr-student-showmission-right-sidebar/260416-smr-SUMMARY.md`

## Notes

- 本次选择在 `showmission.css` 做局部高优先级覆盖，而不是继续修改 `App_Themes/Student/StyleSheet.css` 的旧全局 `#showcontent` 规则，避免影响 `showtask.aspx` 等仍依赖遗留布局的学生端页面。
