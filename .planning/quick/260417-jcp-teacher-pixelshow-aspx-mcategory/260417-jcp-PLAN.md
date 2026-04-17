---
quick_id: 260417-jcp
title: 修复 teacher/pixelshow.aspx.cs 把 Mission.Mcategory 当作可空类型导致的编译阻塞
status: ready
created: 2026-04-17
type: quick
files_expected:
  - teacher/pixelshow.aspx.cs
must_haves:
  - `teacher/pixelshow.aspx.cs` 不再对 `Mission.Mcategory` 使用 `HasValue` / `Value` 等可空写法。
  - 修复优先只落在 consumer 侧，保持 `App_Code/Model/Mission.cs` 与 `teacher/pixeledit.aspx.cs` 现有 `int Mcategory` 契约不变。
  - `teacher/pixelshow.aspx` 重新进入时可正常解析活动分类元数据，不再因类型处理错误触发编译失败。
---

# Quick Task 260417-jcp Plan

## Objective

对 `teacher/pixelshow.aspx.cs` 做最小修复，去掉把 `Mission.Mcategory` 当成 nullable `int?` 的旧写法，使页面在教师为课堂内容选择“主题应用”后再次进入展示页时可以正常编译并继续读取活动分类信息。

## Context

- @.planning/STATE.md
- @AGENTS.md
- @teacher/pixelshow.aspx.cs
- @App_Code/Model/Mission.cs
- @teacher/pixeledit.aspx.cs

- `App_Code/Model/Mission.cs` 已明确定义 `public int Mcategory`，不是 `int?`。
- `teacher/pixeledit.aspx.cs` 保存时直接写入 `mission.Mcategory = Int32.Parse(titleValue);`，producer 侧已经按非可空整型工作。
- 当前阻塞点只在 `teacher/pixelshow.aspx.cs` 第 37 行附近把 `model.Mcategory` 当成 nullable 访问；本次优先只改 consumer，避免扩大范围。

## Task 1

<task type="auto">
  <name>按非可空整型修正 pixelshow 的分类读取</name>
  <files>teacher/pixelshow.aspx.cs</files>
  <action>仅修改 `teacher/pixelshow.aspx.cs` 中 `showmission()` 读取活动分类的逻辑，移除 `model.Mcategory.HasValue` / `model.Mcategory.Value` 这类 nullable 用法，改为直接基于 `int Mcategory` 生成 `category` 字符串并传给 `CustomActivityCatalog.GetMeta(...)`。如果需要保留原本的兜底语义，只允许用非可空整型判断（例如 `model.Mcategory > 0 ? ... : "11"`）处理默认值/旧数据，不要改动 `Mission` 模型或 `pixeledit` 的写入逻辑。</action>
  <verify>
    <automated>python - &lt;&lt;'PY'
from pathlib import Path
text = Path('teacher/pixelshow.aspx.cs').read_text(encoding='utf-8')
assert 'model.Mcategory.HasValue' not in text
assert 'model.Mcategory.Value' not in text
assert 'CustomActivityCatalog.GetMeta(category)' in text
assert 'model.Mcategory' in text
print('pixelshow category access is non-nullable')
PY</automated>
  </verify>
  <done>`teacher/pixelshow.aspx.cs` 与 `Mission.Mcategory` 的真实 `int` 契约一致，页面不再因为 nullable 成员访问而无法编译。</done>
</task>

## Task 2

<task type="auto">
  <name>做最小回归校验并锁定同类错误</name>
  <files>teacher/pixelshow.aspx.cs</files>
  <action>在不扩大改动面的前提下完成针对本次缺陷的最小回归校验：确认 `pixelshow` 仍会把分类值传入 `CustomActivityCatalog`，并检查页面其余位置没有继续把 `Mcategory` 当成 nullable 使用。优先采用轻量静态校验；若仓库已有可接受的快速编译命令，也可追加一次针对 `teacher/pixelshow.aspx.cs` 所在站点的编译 smoke check，但不要为此改动无关文件。</action>
  <verify>
    <automated>python - &lt;&lt;'PY'
from pathlib import Path
text = Path('teacher/pixelshow.aspx.cs').read_text(encoding='utf-8')
assert text.count('Mcategory') &gt;= 1
for bad in ['HasValue', '.Value.ToString() : "11"']:
    assert bad not in text
print('no nullable Mcategory access remains in pixelshow')
PY</automated>
  </verify>
  <done>本次 quick 修复范围仍局限在 consumer 文件，且 `pixelshow` 内不再残留任何 `Mcategory` 的 nullable 假设。</done>
</task>

## Success Criteria

- 代码改动只落在 `teacher/pixelshow.aspx.cs`。
- `teacher/pixelshow.aspx.cs` 不再使用 `Mission.Mcategory` 的 nullable API，编译阻塞点消失。
- 教师在 `teacher/pixeledit.aspx` 选择主题应用并返回 `teacher/pixelshow.aspx` 时，页面可继续读取分类元数据并正常展示。
