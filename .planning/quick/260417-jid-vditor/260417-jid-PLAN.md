---
quick_id: 260417-jid
title: 统一教师页在切回 Vditor 时自动恢复分屏预览模式
status: ready
created: 2026-04-17
type: quick
files_expected:
  - teacher/editor-upload-helper.js
must_haves:
  - `teacher/editor-upload-helper.js` 提供一个共享的 Vditor 分屏恢复补丁，不要求逐页修改 26 个教师脚本。
  - 所有通过 `vditorObj.setValue(...)` 切回/回填内容的教师页，在切回 Vditor 后都会重新落到 `preview.mode = 'both'`。
  - 现有 `js/courseedit.js` 的显式 `preview.mode = 'both'` 逻辑继续兼容，不因共享补丁产生重复报错或切换回归。
---

# Quick Task 260417-jid Plan

## Objective

做一次最小、全局的教师端 Vditor 切换修复：把“切回 Vditor 后自动恢复分屏预览”收敛到共享 helper，而不是继续在每个页面脚本里分别补 `preview.mode = 'both'`。

## Context

- @.planning/STATE.md
- @AGENTS.md
- @teacher/editor-upload-helper.js
- @js/courseedit.js
- @js/missionadd.js
- @js/missionedit.js

- 已确认 26 个教师页的 Vditor 页面都会加载 `../teacher/editor-upload-helper.js`。
- 各页初始化时已经配置 `preview: { mode: 'both' }`，缺口出现在后续 `switchEditor('vditor')` 时再次执行 `vditorObj.setValue(...)` 后，预览布局没有统一被重新拉回分屏。
- `js/courseedit.js` 现有做法是在切换回 Vditor 时手动重设 `vditorObj.vditor.options.preview.mode = 'both'`；`js/missionadd.js` / `js/missionedit.js` 没有这一步，因此代表了当前 repo-wide 漏洞。
- 本次 quick fix 以共享 helper 为主，除非发现无法安全全局拦截，否则不要扩散到几十个页面脚本。

## Task 1

<task type="auto">
  <name>在共享 helper 中注入 Vditor setValue 分屏恢复补丁</name>
  <files>teacher/editor-upload-helper.js</files>
  <action>仅修改 `teacher/editor-upload-helper.js`，增加一个在 helper 加载时自动生效的轻量补丁：拦截 `Vditor.prototype.setValue`（或等价的全局实例入口），在原始 `setValue(...)` 成功执行后，把实例内部 `preview.mode` 安全地重置为 `'both'`，并在需要时触发一次不报错的预览面板刷新。要求：1）必须容错 `window.Vditor` 尚未定义、实例内部结构缺失、旧版字段不存在等情况；2）必须保证补丁幂等，避免重复包裹同一个 prototype；3）不要改动上传辅助现有 API 行为；4）不要引入逐页调用的新契约，因为现有 26 个页面只保证会加载这个 helper。</action>
  <verify>
    <automated>python - &lt;&lt;'PY'
from pathlib import Path
text = Path('teacher/editor-upload-helper.js').read_text(encoding='utf-8')
assert 'setValue' in text
assert 'preview.mode' in text
assert 'both' in text
assert 'LearnSiteEditorUploadHelper' in text
print('shared Vditor split-preview patch present')
PY</automated>
  </verify>
  <done>共享 helper 自身即可保证后续任何 `vditorObj.setValue(...)` 调用都优先把 Vditor 拉回分屏预览，且不会要求页面脚本额外接线。</done>
</task>

## Task 2

<task type="auto">
  <name>用代表性页面切换链路做静态回归校验</name>
  <files>teacher/editor-upload-helper.js</files>
  <action>基于当前已读上下文做最小回归校验，确认共享补丁能覆盖 `js/missionadd.js` 与 `js/missionedit.js` 这类“切回 Vditor 时只调用 `vditorObj.setValue(...)`”的页面，同时不破坏 `js/courseedit.js` 现有的显式 `preview.mode = 'both'` 兜底逻辑。这里不新增页面脚本改动；只需把校验目标锁定为“共享补丁 + 现有页面调用方式兼容”。</action>
  <verify>
    <automated>python - &lt;&lt;'PY'
from pathlib import Path
helper = Path('teacher/editor-upload-helper.js').read_text(encoding='utf-8')
missionadd = Path('js/missionadd.js').read_text(encoding='utf-8')
missionedit = Path('js/missionedit.js').read_text(encoding='utf-8')
courseedit = Path('js/courseedit.js').read_text(encoding='utf-8')
assert 'vditorObj.setValue' in missionadd
assert 'vditorObj.setValue' in missionedit
assert "preview.mode = 'both'" in courseedit
assert 'setValue' in helper and 'both' in helper
print('representative Vditor switch flows are covered by shared helper patch')
PY</automated>
  </verify>
  <done>代表性缺口页继续保持零改动，`courseedit` 的现有显式兜底仍兼容，修复面稳定收敛在共享 helper。</done>
</task>

## Success Criteria

- 改动优先只落在 `teacher/editor-upload-helper.js`。
- 教师页从其它编辑器切回 Vditor、并通过 `setValue(...)` 回填内容时，会自动恢复为分屏预览模式。
- `js/missionadd.js`、`js/missionedit.js` 这类缺口页不需要单独补丁；`js/courseedit.js` 保持现有行为且不会因共享补丁出错。
