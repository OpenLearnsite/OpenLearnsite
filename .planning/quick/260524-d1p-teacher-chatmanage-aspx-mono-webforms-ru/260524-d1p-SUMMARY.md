---
phase: quick-260524-d1p
plan: d1p
status: complete
subsystem: teacher-chatmanage-mono-parser-compat
tags: [quick-task, mono, webforms, teacher-chatmanage, parser-fix]
requires:
  - quick-260524-c2r
provides:
  - 移除不兼容的 `runat="server"` date input 写法
  - 保留聊天管理页默认日期与前端查询契约
affects:
  - teacher/chatmanage.aspx
  - teacher/chatmanage.aspx.cs
tech-stack:
  added: []
  patterns:
    - 普通 HTML date input + 服务端表达式默认值
    - 移除 code-behind 对不兼容控件实例的直接访问
key-files:
  created:
    - .planning/quick/260524-d1p-teacher-chatmanage-aspx-mono-webforms-ru/260524-d1p-SUMMARY.md
  modified:
    - teacher/chatmanage.aspx
    - teacher/chatmanage.aspx.cs
key-decisions:
  - 不把 `type="date"` 输入继续作为 WebForms 服务器控件处理，避免 Mono 解析阶段报 `Unable to map input type control to a Type.`。
  - 继续保留 `id="txtHistoryDate"`，让现有前端 `refreshHistory()` 读取逻辑不需要改动。
  - 默认日期与 `max` 直接通过服务端表达式输出，避免 code-behind 依赖不兼容控件类型。
completed: 2026-05-24
commits:
  - f3fab29a
---

# Phase quick-260524-d1p Plan d1p: 修复 teacher/chatmanage.aspx 页面解析错误

**修复 `teacher/chatmanage.aspx` 在当前 Mono/WebForms 运行时因 `runat="server"` 的 `<input type="date">` 无法映射控件类型而触发的 HTTP 500 页面解析错误，同时保留聊天记录管理页的默认日期和前端查询契约。**

## 本次改动

- 将 `teacher/chatmanage.aspx` 中的 `txtHistoryDate` 从 `runat="server"` 的 `<input type="date">` 改为普通 HTML 输入。
- 使用 `<%= DateTime.Today.ToString("yyyy-MM-dd") %>` 直接输出默认日期和 `max` 属性，保持页面首次加载时为当天。
- 从 `teacher/chatmanage.aspx.cs` 中移除 `txtHistoryDate.Attributes["max"]` 与 `txtHistoryDate.Value` 的直接访问，避免页面编译/解析阶段继续尝试映射该服务器控件。

## 验证结果

1. `rg -n "txtHistoryDate|runat=\"server\"|type=\"date\"|Attributes\[\"max\"\]|\.Value" teacher/chatmanage.aspx teacher/chatmanage.aspx.cs`
   - 通过：`teacher/chatmanage.aspx` 仍保留 `id="txtHistoryDate"` 和 `type="date"`；不再存在 `runat="server"`、`.Attributes["max"]` 或 `.Value` 的不兼容访问。
2. `git diff -- teacher/chatmanage.aspx teacher/chatmanage.aspx.cs`
   - 通过：确认修复仅涉及日期输入标记及其 code-behind 访问方式，没有扩散到聊天记录查询或敏感词管理逻辑。

## Files Created/Modified

- `teacher/chatmanage.aspx` - 将不兼容的 date 服务器控件改为普通 HTML date input，并直接输出默认日期与 `max`。
- `teacher/chatmanage.aspx.cs` - 移除对 `txtHistoryDate` 服务器控件实例的直接赋值。
- `.planning/quick/260524-d1p-teacher-chatmanage-aspx-mono-webforms-ru/260524-d1p-SUMMARY.md` - 记录本次 quick task 执行结果。

## Deviations from Plan

None - plan executed exactly as written.

## Known Stubs

None.

## Threat Flags

None.

## Self-check: PASSED

- 已确认 `teacher/chatmanage.aspx` 不再包含 `runat="server"` 的 `<input type="date">`。
- 已确认 `teacher/chatmanage.aspx.cs` 不再直接访问 `txtHistoryDate.Attributes[...]` 或 `txtHistoryDate.Value`。
- 已确认提交 `f3fab29a` 存在于 git 历史中。
