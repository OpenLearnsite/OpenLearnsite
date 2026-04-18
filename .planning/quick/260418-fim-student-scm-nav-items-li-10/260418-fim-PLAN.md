---
mode: quick
id: 260418-fim
title: 截断 student 学案导航中过长活动名称
files_modified:
  - student/Scm.master
autonomous: true
---

<objective>
仅在 `student/Scm.master` 的学案导航增强脚本中处理
`scm-nav-items` 里的活动名称过长问题：活动名称超过 10 个中文字符时，
按字符截断并显示 `...`，同时保持现有首页胶囊、当前项高亮、锁定项与横向滚动
行为不变。
</objective>

<context>
@.planning/STATE.md
@AGENTS.md
@student/Scm.master

- 延续 `quick 260417-ini` 的约束：优先只在 `student/Scm.master`
  做局部修复，不改学生页面路由、`asp:Menu` 结构或其他页面业务逻辑。
- 本次需求是“固定字符数截断”，不是纯 CSS 宽度省略；不要只用
  `text-overflow: ellipsis` 代替真实字符串裁剪。
</context>

<tasks>

<task type="auto">
  <name>Task 1: 在学案导航脚本中加入 10 字截断逻辑</name>
  <files>student/Scm.master</files>
  <action>在 `student/Scm.master` 的学案导航增强 IIFE 内增加一个仅服务于活动链接文本的截断帮助函数，对 `scm-nav-items` 中各活动 `<li><a>` 的原始标题文本做统一处理：当名称超过 10 个中文字符时，只保留前 10 个字符并追加 `...`。实现时按字符切分，而不是按像素宽度或简单 CSS 溢出隐藏；同时不要影响 `href`、`data-selected`、`aria-current`、首页胶囊抽取、锁定项加锁图标和当前项滚动定位。若链接名称被截断，可把完整名称保留到 `title` 属性，便于悬停查看。</action>
  <verify>
    <automated>python3 - &lt;&lt;'PY'
from pathlib import Path
text = Path('student/Scm.master').read_text(encoding='utf-8')
required = ['10', '...', 'title', 'scm-nav-items', 'href="#"']
for item in required:
    assert item in text, item
assert 'text-overflow: ellipsis' not in text
print('nav truncation contract present')
PY</automated>
  </verify>
  <done>`student/Scm.master` 中存在面向活动导航文本的真实字符截断逻辑；超过 10 个中文字符的名称会显示为“前 10 个字符 + ...”，且现有导航交互契约未被破坏。</done>
</task>

<task type="auto">
  <name>Task 2: 复核导航增强链路，确保截断不破坏现有行为</name>
  <files>student/Scm.master</files>
  <action>复核同一脚本中的执行顺序，确保截断逻辑放在合适的位置，与选中态识别、锁定项 SVG 注入、首页抽取和 `scrollIntoView` 配合正常。若需要补注释或微调处理顺序，也仅限 `student/Scm.master` 内完成；不要扩散到其他 student 页面、不要新增全站样式覆盖、不要改 `asp:Menu` 服务端绑定代码。</action>
  <verify>
    <automated>git diff --check -- student/Scm.master</automated>
  </verify>
  <done>活动名称截断与当前导航增强脚本兼容：首页入口仍单独展示，锁定项仍显示锁图标，当前活动仍可高亮并滚动到可视区域。</done>
</task>

</tasks>

<success_criteria>
- `student/Scm.master` 是唯一需要修改的业务文件。
- `scm-nav-items` 中的活动名称超过 10 个中文字符时，会被真实截断并显示
  `...`。
- 现有首页胶囊、当前项高亮、锁定项图标和横向滚动行为保持不变。
</success_criteria>
