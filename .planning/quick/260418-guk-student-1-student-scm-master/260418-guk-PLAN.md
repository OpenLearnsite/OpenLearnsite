---
mode: quick
id: 260418-guk
title: 优化 student 学案导航中中英文混排标题的截断规则
files_modified:
  - student/Scm.master
autonomous: true
---

<objective>
仅在 `student/Scm.master` 的学案导航增强脚本内，把上一轮“固定 10 字符截断”升级为“按显示宽度折算截断”：中文按 1 个字符计，英文、数字和半角符号按半角宽度折算，再在超过阈值时补 `...`，同时保持现有首页胶囊、当前项高亮、锁定项、title 提示和横向滚动行为不变。
</objective>

<context>
@.planning/STATE.md
@AGENTS.md
@student/Scm.master
@.planning/quick/260418-fim-student-scm-nav-items-li-10/260418-fim-SUMMARY.md

- 延续 `260418-fim`：修复继续留在 `student/Scm.master` 的导航增强 IIFE 中，不改 `asp:Menu` 服务端绑定与现有导航结构。
- 本次需求不是简单放宽长度，而是把截断规则改成中英文混排可读的“宽度感知”规则。
</context>

<tasks>

<task type="auto">
  <name>Task 1: 将导航截断逻辑改为中英文宽度感知计算</name>
  <files>student/Scm.master</files>
  <action>重写 `student/Scm.master` 中当前导航标题截断辅助函数：保留原始文本清洗流程，但把“按 `Array.from(...).slice(0, 10)` 截断”改成“按显示宽度累计后截断”。实现规则必须与需求一致：中文和其他全角字符按 1 计，英文大小写、数字、ASCII 半角标点/符号按 0.5 计；累计超过目标宽度时停止，并追加 `...`。需要兼容中英文混排标题，例如纯中文仍接近现有 10 个中文字符上限，而包含英文/数字的标题可显示更多半角内容。保留完整标题到 `data-full-label` / `title`，不要改动 `href`、首页项抽离、返回项、锁定项判定或选中态契约。</action>
  <verify>
    <automated>python3 - &lt;&lt;'PY'
from pathlib import Path
text = Path('student/Scm.master').read_text(encoding='utf-8')
required = ['truncateNavLabel', 'data-full-label', 'title', 'charCodeAt', '...']
for item in required:
    assert item in text, item
assert 'slice(0, maxLength)' not in text
print('width-aware truncation contract present')
PY</automated>
  </verify>
  <done>`student/Scm.master` 使用新的宽度感知截断规则；中文标题上限保持稳定，含英文/数字/半角符号的标题会按半角宽度折算后再截断，并继续保留完整悬停标题。</done>
</task>

<task type="auto">
  <name>Task 2: 复核导航增强链路与旧行为兼容性</name>
  <files>student/Scm.master</files>
  <action>复核同一 IIFE 中截断调用时机，确保宽度感知截断仍发生在选中态识别、锁定项提示和滚动定位兼容的位置；必要时补充注释说明“先裁剪展示文案、再做高亮和锁定态增强”的原因。不要新增 CSS 省略方案，不要改动 `student/Scm.master.cs`，也不要改变 `webform/preview.aspx?lid=...` 等既有高亮匹配逻辑。</action>
  <verify>
    <automated>git diff --check -- student/Scm.master &amp;&amp; python3 - &lt;&lt;'PY'
from pathlib import Path
text = Path('student/Scm.master').read_text(encoding='utf-8')
assert 'applyNavLabel(link);' in text
assert 'markSelected(link);' in text
assert 'scrollIntoView' in text
assert 'href="#"' in text
print('nav behavior hooks preserved')
PY</automated>
  </verify>
  <done>导航增强链路仍保持稳定：首页胶囊、当前项高亮、锁定项锁图标、完整 title 提示与横向滚动定位行为不变，只替换标题截断算法。</done>
</task>

</tasks>

<success_criteria>
- `student/Scm.master` 是唯一业务修改文件。
- 学案导航标题按“中文 1、英文/数字/半角符号 0.5”的规则截断，而不是固定字符数截断。
- 现有首页胶囊、当前项识别、高亮、锁定项和横向滚动行为保持不变。
</success_criteria>
