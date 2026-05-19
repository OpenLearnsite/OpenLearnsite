---
phase: quick-260519-x2y
plan: 01
status: complete
subsystem: student-chat-ui
tags: [quick-task, chat-status, websocket, polling, https, ui]
requires:
  - phase: quick-260519-woa
    provides: HTTPS 下 websocket/polling fallback 运行链路
provides:
  - 聊天页显式展示当前传输模式
  - fallback 失败时保留兼容模式语义
  - 聊天状态栏局部视觉层级增强
affects:
  - student/chat.aspx
  - js/chat.js
  - code/imgchat/chat.js
  - css/theme/student/chat.css
tech-stack:
  added: []
  patterns:
    - keep existing websocket and polling runtime unchanged
    - expose current transport mode through existing status bar
key-files:
  created:
    - .planning/quick/260519-x2y-student-chat-aspx-websocket-https/260519-x2y-PLAN.md
    - .planning/quick/260519-x2y-student-chat-aspx-websocket-https/260519-x2y-SUMMARY.md
  modified:
    - student/chat.aspx
    - js/chat.js
    - code/imgchat/chat.js
    - css/theme/student/chat.css
    - .planning/STATE.md
key-decisions:
  - 不改 `connectWebSocket`、`startPollingFallback`、`pollMessages` 的控制流。
  - 继续复用现有 `#chatStatusBar`，只拆出模式标签与状态说明两段文本。
  - fallback 拉取失败时仍明确标注当前属于 HTTPS 兼容轮询链路，避免被误读为聊天功能整体不可用。
requirements-completed: [QUICK-260519-X2Y-STUDENT-CHAT-MODE-VISIBILITY]
completed: 2026-05-19
---

# Phase quick-260519-x2y Plan 01: 强化 `student/chat.aspx` 聊天模式可见性

**`student/chat.aspx` 现在会在状态栏中直接展示当前是“实时模式 · WebSocket”还是“兼容模式 · HTTPS 轮询”，并把连接成功、自动降级、轮询失败三类状态拆成更清晰的提示。**

## 本次改动

- 在 `student/chat.aspx` 的现有 `#chatStatusBar` 中拆出 `#chatStatusMode` 和 `#chatStatusText`，让模式标签与状态说明分开展示。
- 在 `js/chat.js` 中补充 `chattransportlabel`，复用页面已注入的 `transportMode` 配置生成统一模式文案。
- 在 `code/imgchat/chat.js` 的 `updateStatus(...)` 中增加 mode 参数映射，让 `connected`、`fallback`、`disconnected` 状态都能同步更新模式标签。
- 在 `css/theme/student/chat.css` 中补充聊天页局部 badge / 状态条样式，仅增强状态栏层级，不改聊天主布局。

## 为什么这样修

- 上一轮 `260519-woa` 已经把 HTTPS 页面切到 polling fallback，但学生端仍可能把“兼容模式”误解成“没有连上”。
- 当前最小正确修复不是继续改传输链路，而是把运行模式显式写出来，让“可用但非实时”和“真正失败”有肉眼可见的区别。
- 继续复用现有状态条和 transport 配置，风险最小，也不会影响 `savechat.ashx`、`chatpoll.ashx` 与 WebSocket 运行时行为。

## 结果

### WebSocket 成功时

- 状态栏显示“实时模式 · WebSocket”。
- 状态说明显示“当前连接稳定，可实时接收组内消息。”

### HTTPS 兼容模式时

- 状态栏显示“兼容模式 · HTTPS 轮询”。
- 初始 fallback、运行时自动降级都明确提示已切换兼容模式。

### 兼容模式拉取失败时

- 仍保留“兼容模式 · HTTPS 轮询”标签。
- 状态说明明确提示“当前仍处于 HTTPS 轮询链路，请检查网络后刷新”。

## 手动验证建议

1. 在 HTTP 页面打开 `student/chat.aspx`，确认顶部状态栏显示“实时模式 · WebSocket”。
2. 在 HTTPS 页面打开 `student/chat.aspx`，确认顶部状态栏显示“兼容模式 · HTTPS 轮询”。
3. 模拟 WebSocket 建连失败或自动降级，确认状态栏文案改为兼容模式而不是泛化的“未连接”。
4. 断开网络触发 polling 失败，确认状态栏仍保留兼容模式标签，并显示失败说明。

## 验证说明

- 已按计划做源码级静态核对，确认本次只改 `student/chat.aspx`、`js/chat.js`、`code/imgchat/chat.js`、`css/theme/student/chat.css`。
- 未新增或改写 `savechat.ashx`、`chatpoll.ashx`、`App_Code/Common/chathistory.cs` 等业务链路代码。
- 当前仓库没有覆盖该 Web Forms 聊天页运行时的自动化测试，因此本次验证以 grep/self-check 为主。

## Deviations from Plan

None - plan executed exactly as written.

## Self-check: PASSED

- 状态栏已能同时展示“模式标签 + 状态说明”。
- `updateStatus(...)` 已支持按 `websocket/polling` 切换模式文案。
- 样式变更仅限聊天页局部状态栏，不影响消息区、输入区和成员区。
