# Quick Plan: 美化teacher/workcheck.aspx中的组件，特别是等级分布部分

**Quick ID**: 260415-utj
**Mode**: quick
**Date**: 2026-04-15

---

## Tasks

### Task 1: 美化等级分布显示组件

**Description**: 将等级分布从纯文本改为可视化条形图组件

**Files**:
- `teacher/workcheck.aspx` - 修改页面结构
- `teacher/workcheck.aspx.cs` - 修改后端数据返回
- `App_Themes/Teacher/workcheck.css` - 添加新样式

**Action**:
1. 修改 `workcheck.aspx.cs` 中的 `CalculateScores()` 方法，返回 JSON 格式的统计数据而不是显示文本
2. 修改 `workcheck.aspx` 中的等级分布区域，用 HTML/CSS 条形图替换 `<asp:Label>` 标签
3. 在 `workcheck.css` 中添加条形图样式和动画效果

**Verify**:
- 访问 workcheck.aspx 页面，确认等级分布显示为彩色条形图
- 条形图显示 G/A/B/C/D/E 六个等级的数量和百分比
- 样式与页面整体设计保持一致

**Done**:
- 等级分布区域显示为可视化条形图
- 每个等级有对应的颜色和百分比显示
- 与整体页面风格统一

---

## Implementation Notes

Current `CalculateScores()` returns plain text like:
```
等级分布：G 0 .  A 2 .  B 3 .  C 1 .  D 0 .  E 0
```

New approach:
1. Return JSON object: `{g: 0, a: 2, b: 3, c: 1, d: 0, e: 0, total: 6}`
2. Render as horizontal bar chart with color-coded bars
3. Show both count and percentage

Grade colors to match existing:
- G (收藏): #f59e0b (amber)
- A (优秀): #3b82f6 (blue)
- B (良好): #10b981 (green)
- C (一般): #fbbf24 (yellow)
- D (落后): #fb923c (orange)
- E (不及格): #f43f5e (red)