---
quick_id: 260416-smx
title: 调整 student/showmission.aspx 顶部学案导航文字尺寸
status: completed
completed: 2026-04-16
files_changed:
  - App_Themes/Student/showmission.css
  - .planning/STATE.md
verification:
  - git diff --check -- App_Themes/Student/showmission.css .planning/STATE.md .planning/quick/260416-smx-student-showmission-top-nav-font-size/260416-smx-PLAN.md .planning/quick/260416-smx-student-showmission-top-nav-font-size/260416-smx-SUMMARY.md
---

# Quick Task 260416-smx Summary

## Delivered

- 确认 `student/showmission.aspx` 顶部看到的“首页 / word作业 / 返回”并不在页
  面自身标记中，而是由 `student/Scm.master` 的学案导航条渲染；原始字号分别
  只有 `0.8rem`、`0.8125rem`，在 `showmission` 当前视觉密度下偏小。
- 在 `App_Themes/Student/showmission.css` 中增加仅对 `showmission` 页面生效的
  局部覆盖，适度提升首页胶囊、导航项和返回按钮的字号与内边距，保持导航结
  构、链接顺序和返回逻辑不变。
- 为移动端保留横向滚动导航，仅把小屏字号回落到更紧凑但仍明显高于原值的尺
  寸，兼顾可读性与单行密度。

## Verification

- `git diff --check -- App_Themes/Student/showmission.css .planning/STATE.md .planning/quick/260416-smx-student-showmission-top-nav-font-size/260416-smx-PLAN.md .planning/quick/260416-smx-student-showmission-top-nav-font-size/260416-smx-SUMMARY.md`

## Notes

- 本次没有改 `student/Scm.master` 全局导航基线样式，而是继续沿用 `showmission`
  页局部 CSS 覆盖策略，避免影响其它仍复用相同母版但视觉密度不同的学生页。
