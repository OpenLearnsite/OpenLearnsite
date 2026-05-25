---
quick_id: 260416-smx
title: 调整 student/showmission.aspx 顶部学案导航文字尺寸
status: completed
created: 2026-04-16
completed: 2026-04-16
type: quick
files_expected:
  - App_Themes/Student/showmission.css
  - .planning/STATE.md
must_haves:
  - 定位 `student/showmission.aspx` 顶部“首页 / word作业 / 返回”导航的实际样式来源，并确认问题落点在学生母版导航而非页面功能逻辑。
  - 仅在 `showmission` 页面局部提升导航文字可读性，兼顾桌面端与移动端，不改变现有导航结构、菜单顺序或返回行为。
  - 完成基本静态校验、quick 计划与总结、`.planning/STATE.md` 更新以及原子提交。
verification:
  - git diff --check -- App_Themes/Student/showmission.css .planning/STATE.md .planning/quick/260416-smx-student-showmission-top-nav-font-size/260416-smx-PLAN.md .planning/quick/260416-smx-student-showmission-top-nav-font-size/260416-smx-SUMMARY.md
---

# Quick Task 260416-smx Plan

## Task 1

检查 `student/showmission.aspx`、`student/Scm.master` 与 Student 主题样式，确认
顶部学案导航“首页 / word作业 / 返回”的字号、间距和响应式表现由哪些规则控制。

## Task 2

在 `App_Themes/Student/showmission.css` 中增加仅对 `showmission` 页面生效的局部
导航字号覆盖，适度提升首页胶囊、环节项与返回按钮的文字尺寸，并在小屏下保
持紧凑布局与横向滚动可用性。

## Task 3

完成 `git diff --check` 静态校验，补充 quick 总结和 `.planning/STATE.md`，并创
建一次原子提交。
