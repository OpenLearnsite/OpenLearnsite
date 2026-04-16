---
quick_id: 260417-smy
title: 继续优化 student/showmission.aspx 顶部学案导航视觉比例
status: completed
created: 2026-04-17
completed: 2026-04-17
type: quick
files_expected:
  - App_Themes/Student/showmission.css
  - .planning/STATE.md
must_haves:
  - 在上一轮“提高可读性”的基础上，只对 `showmission` 页面顶部学案导航做最小范围 CSS 微调，不改导航结构、菜单顺序、返回行为与移动端横向滚动方式。
  - 继续提升导航文字尺寸，并同步优化字重、间距、选中态与整体视觉比例，确保桌面端和移动端都维持单行导航体验。
  - 完成基本静态校验、quick 计划与总结、`.planning/STATE.md` 更新以及原子提交。
verification:
  - git diff --check -- App_Themes/Student/showmission.css .planning/STATE.md .planning/quick/260417-smy-student-showmission-top-nav-proportion-polish/260417-smy-PLAN.md .planning/quick/260417-smy-student-showmission-top-nav-proportion-polish/260417-smy-SUMMARY.md
---

# Quick Task 260417-smy Plan

## Task 1

复查 `student/Scm.master` 学案导航基线样式与 `showmission.css` 上一轮局部覆盖，确认本次
只需要继续微调字号、字重、间距和选中态，而无需改动导航 DOM 或交互逻辑。

## Task 2

在 `App_Themes/Student/showmission.css` 中仅针对 `showmission` 页面细调导航高度、胶囊与链
接的字号和内边距，并增强当前激活项层级感，保持移动端横向滚动和现有返回链路不变。

## Task 3

完成 `git diff --check` 静态校验，补充 quick 总结和 `.planning/STATE.md`，并创建一次原子
提交。
