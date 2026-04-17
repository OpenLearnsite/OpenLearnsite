---
quick_id: 260417-ini
title: 修复 webform/preview.aspx 学案导航当前活动高亮
status: planned
created: 2026-04-17
type: quick
files_expected:
  - student/Scm.master
  - .planning/STATE.md
must_haves:
  - 明确记录根因：当前前端高亮过度依赖 asp:Menu 选中项渲染到 `<li>` 上的内联 `background-color`，该信号在渲染细节变化或活动切换后不够稳定，导致 `ctl00_Menuact` 中当前活动链接不能可靠高亮。
  - 优先只在 `student/Scm.master` 的学案导航脚本/CSS 中修复，建立独立于内联背景色的稳定选中态判定，让 `webform/preview.aspx` 与其他学生学习页共用同一套高亮行为。
  - 保留现有首页胶囊、锁定项、横向滚动和返回链路，不改 `preview.aspx` 页面业务逻辑；学生切换到任一带 `lid` 的学习活动后，导航中仅当前活动链接高亮。
  - 完成基本静态校验、quick 总结、`.planning/STATE.md` 更新以及原子提交。
verification:
  - git diff --check -- student/Scm.master .planning/STATE.md .planning/quick/260417-ini-webform-preview-aspx-id-ctl00-menuact-di/260417-ini-PLAN.md .planning/quick/260417-ini-webform-preview-aspx-id-ctl00-menuact-di/260417-ini-SUMMARY.md
---

# Quick Task 260417-ini Plan

## Task 1

复查 `webform/preview.aspx` / `webform/preview.aspx.cs` 与 `student/Scm.master` / `student/Scm.master.cs` 的菜单渲染链路，确认当前高亮仅依赖 `asp:Menu` 选中项在 `<li>` 上输出的内联 `background-color`，并记录为什么这个信号对 `preview.aspx?lid=...` 的活动切换不够稳健。

## Task 2

在 `student/Scm.master` 中最小化重构学案导航高亮逻辑：保留现有 `data-selected` 样式契约，但把“当前项是谁”的判定改为以前端可稳定获得的当前 URL / `lid` 为主、内联 `background-color` 为辅的双重识别；给匹配到的链接显式打标并清理旧的选中残留，使 `webform/preview.aspx` 与 `student/showmission.aspx`、`student/program.aspx` 等页面在切换活动后都能稳定高亮当前链接。

## Task 3

完成最小回归验证：至少检查一个 `webform/preview.aspx?lid=...` 场景和一个既有学生活动页场景，确认首页胶囊、锁定项、横向滚动与当前项居中滚动行为未回退；随后执行 `git diff --check`，补充 quick 总结、更新 `.planning/STATE.md`，并创建一次原子提交。
