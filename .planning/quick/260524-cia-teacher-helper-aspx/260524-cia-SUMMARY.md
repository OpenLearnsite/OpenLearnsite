---
phase: quick-260524-cia
plan: 01
status: complete
subsystem: teacher-helper-kitymind
tags: [quick-task, helper-page, kitymind, km-export, webforms]
requires: []
provides:
  - 帮助页静态工具卡片中的半成品保存与课堂导入说明
  - 静态在线思维导图页面的本地 `.km` 下载按钮
  - 基于根节点标题的最小文件名清洗与默认回退名
affects:
  - teacher/helper.aspx
  - css/theme/teacher/helper.css
  - plugins/km/test.html
tech-stack:
  added: []
  patterns:
    - 保持 Web Forms 帮助页原有入口结构，仅在目标卡片追加说明区
    - 继续复用 KityMinder `exportData('json')` 作为 `.km` 上传契约内容
    - 浏览器侧通过 Blob 触发本地下载，不新增服务端保存接口
key-files:
  created:
    - .planning/quick/260524-cia-teacher-helper-aspx/260524-cia-SUMMARY.md
  modified:
    - teacher/helper.aspx
    - css/theme/teacher/helper.css
    - plugins/km/test.html
key-decisions:
  - 帮助页只增强“流程图”和“在线思维导图”两个卡片，不改动其他静态入口的跳转与层级。
  - 静态思维导图继续沿用 `json` 导出内容，并以 `.km` 扩展名下载供教师上传导入。
  - 下载文件名基于根节点标题做最小清洗，空标题统一回退到 `kitymind-half-finished.km`。
requirements-completed: [quick-260524-cia]
completed: 2026-05-24
commits:
  - d3053514
  - aa08b90a
---

# Phase quick-260524-cia Plan 01: 帮助页导入说明与 `.km` 本地保存补齐

**教师现在可以直接在帮助页看懂“先保存半成品到本地，再导入课堂内容”的流程，并在静态在线思维导图里一键下载可上传到 `teacher/kitymindadd.aspx` / `teacher/kitymindedit.aspx` 的 `.km` 半成品文件。**

## 本次改动

- 在 `teacher/helper.aspx` 的静态链接区，仅为“流程图”和“在线思维导图”两个卡片补充半成品使用说明。
- 在 `css/theme/teacher/helper.css` 增加局部说明样式，保持原有帮助页整体版式和其他卡片层级不变。
- 在 `plugins/km/test.html` 新增可见的“保存到本地”按钮。
- 新增 `downloadKmFile()`，直接调用 `editor.minder.exportData('json')`，通过 `Blob` 触发浏览器下载 `.km` 文件。
- 新增文件名清洗逻辑：根节点标题去首尾空白、替换非法字符、空标题回退到稳定默认名 `kitymind-half-finished.km`。
- 保留 `student/kitymind.aspx` 与 `js/kitymind.js` 的课堂保存到服务器逻辑不变，也未新增任何服务端接口。

## 验证结果

### 自动化/命令验证

1. `rg -n "流程图|思维导图|保存到本地|导入|\.km" teacher/helper.aspx css/theme/teacher/helper.css`
   - **通过**。
   - 命中帮助页新增的流程图/思维导图说明文案与 `.km` 标签。
2. `rg -n "保存到本地|exportData\('json'\)|\.km|Blob|download" plugins/km/test.html`
   - **通过**。
   - 命中新按钮、`exportData('json')`、`Blob` 下载、`.km` 文件名与 `download` 逻辑。

## Task Commits

1. **Task 1: 在帮助页静态链接区补齐流程图/思维导图半成品导入说明** - `d3053514` (feat)
2. **Task 2: 为静态在线思维导图增加可导入课堂的本地 `.km` 保存按钮** - `aa08b90a` (feat)

## Files Created/Modified

- `teacher/helper.aspx` - 为流程图和在线思维导图卡片补充“保存到本地后导入课堂”的说明。
- `css/theme/teacher/helper.css` - 新增说明标签与说明文案样式，保持卡片原有视觉层级。
- `plugins/km/test.html` - 新增 `.km` 本地下载按钮、Blob 下载逻辑、文件名清洗与默认名回退。

## Decisions Made

- 保持计划要求的最小改动范围，不触碰学生课堂页和现有服务器保存链路。
- `.km` 半成品下载只走浏览器本地 `Blob`，满足“不新增服务端接口”的约束。

## Deviations from Plan

None - plan executed exactly as written.

## Known Stubs

None.

## Threat Flags

None.

## Self-check: PASSED

- 已确认 `teacher/helper.aspx`、`css/theme/teacher/helper.css`、`plugins/km/test.html` 改动文件存在。
- 已确认提交 `d3053514`、`aa08b90a` 存在于 git 历史中。
- 已确认输出文件 `.planning/quick/260524-cia-teacher-helper-aspx/260524-cia-SUMMARY.md` 已生成。
