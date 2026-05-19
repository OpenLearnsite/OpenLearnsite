---
phase: quick-260519-woa
plan: 01
type: execute
wave: 1
depends_on: []
files_modified:
  - student/chat.aspx.cs
  - student/chat.aspx
  - js/chat.js
  - code/imgchat/chat.js
  - student/savechat.ashx
  - App_Code/Common/chathistory.cs
  - student/chatpoll.ashx
  - teacher/chatmanage.aspx.cs
autonomous: true
requirements:
  - quick-260519-woa
must_haves:
  truths:
    - "Linux 现有 `ws://:8188` 聊天链路保持可用，不因 Windows 兜底改坏。"
    - "Windows HTTPS/IIS 下即使 `wss://:8188` 失败，学生页也不再直接停在未连接状态，而是进入可工作的稳定兜底模式。"
    - "教师侧能看出当前是原生 WebSocket 运行，还是仅剩 HTTPS 兜底链路可用。"
  artifacts:
    - path: "student/chatpoll.ashx"
      provides: "聊天兜底轮询入口"
    - path: "code/imgchat/chat.js"
      provides: "WebSocket 优先、失败自动降级的前端聊天运行时"
    - path: "student/chat.aspx.cs"
      provides: "页面注入 Windows HTTPS 场景所需的聊天运行配置"
  key_links:
    - from: "student/chat.aspx.cs"
      to: "student/chat.aspx"
      via: "window.__chatConfig"
      pattern: "__chatConfig"
    - from: "code/imgchat/chat.js"
      to: "student/chatpoll.ashx"
      via: "WebSocket 失败后的 polling fallback"
      pattern: "chatpoll\.ashx|fallback"
    - from: "teacher/chatmanage.aspx.cs"
      to: "LearnSite.ChatServer.ChatServer"
      via: "运行状态与 HTTPS/WSS 限制提示"
      pattern: "IsRunning|8188|HTTPS"
---

<objective>
为 `/student/chat.aspx` 制定最小修复方案：保留 Linux 现有明文 WebSocket 聊天链路，在 Windows HTTPS/IIS 下补一个稳定兜底，而不是重写聊天服务或强行给内嵌 `ChatServer` 增加 TLS。

Purpose: 先保住现有可用链路，再让 HTTPS 场景不因 `wss://:8188` 不成立而整页不可用。
Output: 单个 quick 修复计划，覆盖运行配置、前端降级和最小诊断提示。
</objective>

<execution_context>
@/home/wuxf/.config/opencode/get-shit-done/workflows/execute-plan.md
@/home/wuxf/.config/opencode/get-shit-done/templates/summary.md
</execution_context>

<context>
@.planning/STATE.md
@.planning/quick/260519-w99-student-chat-aspx-windows-linux/260519-w99-FINDINGS.md
@student/chat.aspx.cs
@student/chat.aspx
@js/chat.js
@code/imgchat/chat.js
@student/savechat.ashx
@App_Code/Common/chathistory.cs
@teacher/chatmanage.aspx.cs
@Global.asax

<interfaces>
From `student/chat.aspx`:
```javascript
window.__chatConfig = {
  head, sname, snum, sgtitle, sgroup, history, serverIp
};
```

From `code/imgchat/chat.js`:
```javascript
var wsProtocol = location.protocol === 'https:' ? 'wss://' : 'ws://';
var wsurl = wsProtocol + hostip + ':8188/';
window.ws = new WebSocket(wsurl);
```

From `student/savechat.ashx` + `App_Code/Common/chathistory.cs`:
```csharp
string dic = HttpContext.Current.Request.Form["dic"];
LearnSite.Common.chathistory.add(dic);
string jsonData = JsonConvert.SerializeObject(list);
```

Locked direction from request + prior finding:
- 继续保留 Linux 现有 WebSocket 行为，不重做聊天服务。
- 按 `260519-w99` 结论处理 `https -> wss://8188` 与明文 `TcpListener` 不匹配问题。
- Windows HTTPS/IIS 场景优先补 fallback，不在本 quick 中扩成 TLS/WSS 服务器改造。
</interfaces>
</context>

<tasks>

<task type="auto">
  <name>Task 1: 定义页面级聊天运行配置，显式区分原生 WebSocket 与 HTTPS 兜底模式</name>
  <files>student/chat.aspx.cs, student/chat.aspx, js/chat.js</files>
  <action>在 `student/chat.aspx.cs` 增加页面注入配置，按本次用户方向生成“是否允许直连 `ws/wss`、轮询地址、轮询间隔、当前页是否 HTTPS、状态文案”等字段；保持 Linux/HTTP 默认仍优先走现有 `ws://host:8188`，不要改掉现有 `serverIp` 直连契约。对 Windows HTTPS/IIS 场景，按 `260519-w99` 结论把“不要盲目只尝试 `wss://host:8188`”编码成显式前端配置，而不是继续让前端只靠 `location.protocol` 猜测。同步更新 `student/chat.aspx` 注入的 `window.__chatConfig` 与状态栏文案，让后续脚本能根据配置切到 fallback，并向学生展示“实时连接中 / 已切换兼容模式”两类状态。</action>
  <verify>
    <automated>rg -n "poll|fallback|https|serverIp|__chatConfig" student/chat.aspx.cs student/chat.aspx js/chat.js</automated>
  </verify>
  <done>页面启动时已经有足够配置去区分 Linux 原生链路和 Windows HTTPS 兜底链路，不再只有 `serverIp` 一个字段。</done>
</task>

<task type="auto" tdd="true">
  <name>Task 2: 为 `wss` 失败补轮询兜底，保持发送链路继续复用现有保存逻辑</name>
  <files>code/imgchat/chat.js, student/chatpoll.ashx, student/savechat.ashx, App_Code/Common/chathistory.cs</files>
  <behavior>
    - Test 1: HTTP/Linux 场景 WebSocket 成功时，页面继续按现有方式实时收发，不进入 polling fallback。
    - Test 2: HTTPS/Windows 场景若 `wss://host:8188` 打开失败或超时，页面自动切到 `chatpoll.ashx` 拉取新消息，状态栏显示兼容模式而不是“未连接聊天服务器”。
    - Test 3: 发送消息时仍复用 `savechat.ashx` 写入历史；fallback 模式下同组新消息可被轮询增量读到，避免整页刷新才看到。
  </behavior>
  <action>保持 `code/imgchat/chat.js` 的 WebSocket 为首选，不改 Linux 既有 `open/message/close` 行为；仅补“连接失败/超时后自动降级”的状态机。新增 `student/chatpoll.ashx`，基于 `App_Code/Common/chathistory.cs` 提供最小增量读取能力，例如按客户端最后看到的索引返回同组新增消息；必要时给 `chathistory` 增加线程安全读取和按序号切片接口，但不要把内存历史结构重写成数据库或消息队列。`student/savechat.ashx` 保持现有 POST 保存职责，只在需要时返回更明确的写入结果，供前端在 fallback 模式下安全确认本地发送已入历史。前端要避免双通道重复渲染：WebSocket 成功时禁用 polling，只有降级后才启动轮询。</action>
  <verify>
    <automated>rg -n "chatpoll\.ashx|fallback|setInterval|readyState|savechat|GetSince|since" code/imgchat/chat.js student/chatpoll.ashx student/savechat.ashx App_Code/Common/chathistory.cs</automated>
  </verify>
  <done>实时 WebSocket 仍是默认链路；当 `wss` 不可用时，学生页仍能看到同组新消息并继续发送，而不是直接报未连接。</done>
</task>

<task type="auto">
  <name>Task 3: 给教师管理页补最小诊断提示，避免把 HTTPS 协议不匹配误判成服务未启动</name>
  <files>teacher/chatmanage.aspx.cs</files>
  <action>在 `teacher/chatmanage.aspx.cs` 的状态输出附近补最小诊断说明：当 `ChatServer` 运行中时，明确提示其监听的是内嵌明文 `8188` 端口，HTTPS 页面若未走页面级 fallback，`wss://` 仍可能失败；当服务未运行时，继续沿用现有“已停止”状态。不要把教师管理页扩成复杂配置中心，只补一段针对本 quick 的运维提示，帮助区分“服务未启动”和“HTTPS/WSS 协议不匹配但 fallback 应可接管”两类场景。</action>
  <verify>
    <automated>rg -n "HTTPS|WSS|8188|运行中|已停止|兼容模式|fallback" teacher/chatmanage.aspx.cs</automated>
  </verify>
  <done>教师侧能读出当前问题更像服务状态问题还是 HTTPS 协议问题，减少 Windows 环境误诊。</done>
</task>

</tasks>

<threat_model>
## Trust Boundaries

| Boundary | Description |
|----------|-------------|
| browser → `ws://` / `wss://` `:8188` | 浏览器协议与内嵌聊天服务能力不一致时，实时链路会直接失败。 |
| browser → `student/chatpoll.ashx` | 兜底轮询入口接收未受信任请求参数，必须限制范围并只返回当前学生组可见消息。 |
| ASP.NET app → in-memory `chathistory` | 多请求并发读写内存历史时，若没有顺序与边界控制，可能漏读、重读或抛异常。 |

## STRIDE Threat Register

| Threat ID | Category | Component | Disposition | Mitigation Plan |
|-----------|----------|-----------|-------------|-----------------|
| T-quick-260519-woa-01 | D | `code/imgchat/chat.js` connect path | mitigate | WebSocket 失败后自动切换到受控 polling fallback，避免 HTTPS 页面完全失联。 |
| T-quick-260519-woa-02 | I | `student/chatpoll.ashx` | mitigate | 仅返回当前登录学生所在小组的增量消息；对 `since` 做整数校验和上限控制。 |
| T-quick-260519-woa-03 | T | `App_Code/Common/chathistory.cs` | mitigate | 为历史列表读取增加线程安全与增量切片接口，避免并发读写造成错乱。 |
| T-quick-260519-woa-04 | R | `teacher/chatmanage.aspx.cs` | accept | 本 quick 只补诊断提示，不新增审计系统；依旧以现有事件日志和页面状态为主。 |
</threat_model>

<verification>
- `rg -n "__chatConfig|poll|fallback|https" student/chat.aspx.cs student/chat.aspx js/chat.js`
- `rg -n "new WebSocket|chatpoll\.ashx|setInterval|readyState|updateStatus" code/imgchat/chat.js`
- `rg -n "class chathistory|add\(|get\(|List<string>|lock|since|index" App_Code/Common/chathistory.cs`
- `test -f student/chatpoll.ashx`
- `rg -n "HTTPS|WSS|8188|兼容模式" teacher/chatmanage.aspx.cs`
</verification>

<success_criteria>
- Linux/HTTP 场景仍优先走现有 WebSocket，不需要改部署即可继续工作。
- Windows HTTPS/IIS 场景下即使 `wss://host:8188` 失败，学生页也能自动进入兼容模式继续聊天。
- 教师管理页能辅助判断当前是服务没启动，还是 HTTPS 协议不匹配但已有 fallback。
</success_criteria>

<output>
After completion, create `.planning/quick/260519-woa-student-chat-aspx-windows-https-iis-linu/260519-woa-SUMMARY.md`
</output>
