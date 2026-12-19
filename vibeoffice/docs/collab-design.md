# 在线 Office 小组协作文档详细设计（一）：在线位置感知与软锁

- 状态：设计稿（暂未实施）
- 日期：2026-12-18
- 前置：`vibeoffice/` 已上线 `Ltype=45`「在线Office」活动、目录级封禁、范例文件、教师在线预览
- 本文覆盖：**P1（底座 + 位置感知 + 软锁 + 冲突显式提示）**；组长区间分工（P2.5）、NPOI 三方合并（P2）只留接口钩子

---

## 1. 目标与边界

### 1.1 本期目标

1. `activityedit.aspx` 增加「协作文档」开关（默认关）；开启后同组学生共用一份文档。
2. 实时显示**在线组员**以及各自**正在编辑的位置**：表格为 `工作表!单元格/区域` 并在画布上叠彩色框；文字为段落；演示为页码。
3. 保存带 `baseVersion` 版本校验：不同步覆盖别人的内容，冲突时**显式提示**并由学生选择「载入最新版 / 仍然覆盖 / 取消」。
4. 支持「随时看到别人新保存的版本」提示条（不打断输入，点击才载入）。
5. 教师端 `workcheck.aspx`、`circleshow.aspx` 可只读打开小组共享文件；教师评分按小组同步到全体成员。
6. **教师端「全班协作观察页」**：教师可实时查看本活动下全班各组在线/离线成员、各自正在编辑的位置、未保存状态、当前版本与最后保存人（见 §5.6、§6.7）。
7. 口径约定（已确认）：协作活动按组写入**全员 Works**各一条（全组同分）；`MenuWorks` 完成记录**只给保存者**写一条；同一学生多标签页只保留最后心跳的标签。

### 1.2 明确不做（非目标）

- **不做** OT/CRDT 级别的逐字实时协同（VibeOffice 内核对每人都是一份完整内存副本，技术上做不到，除非换 OnlyOffice/Collabora 容器或重写内核）。
- **不做** docx/pptx 的内容级自动合并（P1 只做版本冲突提示；P2 才考虑 NPOI 的 xlsx 单元格合并）。
- **不改** `vibeoffice/app/**` 下任何 VibeOffice 厂商文件（保持「复制即用、可整体升级」）。
- **不建新表、不做数据库迁移**。

### 1.3 与既有决定的关系

- `Ltype=45`、数据目录封禁、学生保存不打分、教师评分等决定全部保持。
- 协作开关不删除已有的个人文件；开关来回切换不丢数据。

---

## 2. 总体架构

```
浏览器（学生 A / B）                                      站点（IIS 单进程）
┌───────────────────────────────────────────┐        ┌────────────────────────────────┐
│ open.aspx（外壳）                          │        │ api/presence.aspx  ★新增        │
│  ├ shell.js   保存/打开/状态/冲突对话框     │ ◀─1s─▶ │   Application 内存在线表        │
│  ├ collab.js  ★新增：位置采集/上报/渲染    │  心跳   │   TTL 8s，惰性清理              │
│  └ <iframe src="app/{quire|ledger|lectern}">│        │ api/file.aspx     读组文件/meta │
│       ↑ 同源只读访问状态与事件（不注入脚本） │        │ api/save.aspx     写盘+版本+Works│
└───────────────────────────────────────────┘        │ 磁盘 data/…/_g{gid}.{ext}      │
                                                     │      data/…/_g{gid}.meta.json   │
                                                     └────────────────────────────────┘
```

关键决策及理由：

| 决策 | 选择 | 理由 |
|---|---|---|
| 实时通道 | **先用 HTTP 轮询**（1s 心跳），JSON 协议预留 WS 升级 | 平台现有 WebSocket 服务（`websocket/Program.cs`，8188）是独立进程，与站点进程**内存不共享**；若在站点存在线表，WS 推送要先跨进程取数。轮询直接走站点，同进程读写 `Application`，无迁移、HTTPS 原生可用。40 人每 1s 一次 ≈ 40 QPS，量很小（为满足「位置跟随 ≤1 秒」验收项），若需降负载可改回 2s。 |
| 组标识 | 用平台现有班级小组 **`Students.Sgroup`**（配合 `Sgrade/Sclass` 定位成员），组长用 `Students.Sleader` | 平台已有 `teacher/grouping.aspx` 分组、`profile/mygroup.aspx`、组长/组员体系，零新页面。 |
| 身份与组号来源 | 服务端每次从 **`Students` 表按 Sid 查当前 `Sgroup/Sleader`**，不用 Cookie 里的 `Sgroup` | `Cook.Sgroup` 是登录时写入 Cookie 的，课堂中途老师改组会过期。 |
| 版本信息存哪 | 与组文件同目录的旁路文件 `_g{gid}.meta.json` | 不建表、不改迁移；随目录隔离天然按活动分开。 |
| 组文件命名 | `_g{Sgroup}.{ext}`（下划线前缀为保留名，与现有 `_tpl` 一致） | 与个人文件 `{学号}.{ext}` 不会冲突。 |
| 采集方式 | 外壳页 (`open.aspx`) 同源读取 iframe 的 `contentWindow.L.app` 与 `contentDocument` | 不给子页注入 `<script>`，避免子页 CSP 限制；完全不动 `app/**`。 |

---

## 3. 数据与文件布局

### 3.1 活动配置（沿用现有存储方式，无迁移）

活动地址存 `Mission.Mexample`，只追加 `coop` 参数：

```
/vibeoffice/open.aspx?app=ledger&look=paper2016&coop=1
```

- `activityedit.aspx` 增加复选框「协作文档（小组共用一份）」。
- 默认关（不带 `coop` 参数）。
- 保存时按勾选情况拼接/去掉 `&coop=1`；其余参数（`app`、`look`）逻辑不变。

### 3.2 目录与文件

```
vibeoffice/data/{学年}/{年级}/{班级}/{cid}/{lxid}/
  ├ 20260103.docx              个人模式（现状，不变）
  ├ _g2.xlsx                   协作模式：第 2 组共享文件
  ├ _g2.meta.json              协作模式：版本元数据
  └ ...
```

- `{学年}/{年级}/{班级}` 取保存者当前 Cookie 值（沿用现有写入口径）；`cid/lxid` 从 `ListMenu` 取，活动天然隔离。
- 列表/统计时忽略 `_` 开头的组文件与 `_tpl` 目录。

### 3.3 版本元数据 `_g{gid}.meta.json`

```json
{
  "version": 5,
  "size": 12345,
  "mtimeUtcTicks": "639098123456789012",
  "lastSnum": "20260103",
  "lastSname": "张三",
  "lastTime": "2026-12-18 14:33:10"
}
```

- 文件不存在视为 `version = 0`。
- **写盘顺序**：`Application` 锁内 → 校验 `baseVersion` → 写文档临时文件 `xxx.tmp.{guid}` → `File.Replace`（目标不存在用 `File.Move`）原子替换 → 同样方式写 `meta.json` → 解锁。
- 锁粒度：`Application` 全局锁内只做「比较 + 两次小文件写」，保存频率低（每学生每几分钟一次），可接受。
- 说明：该锁仅在**单个 IIS 工作进程**内有效；若部署启用了 web garden 或多台负载均衡，需改用 DB 行/文件锁（见 §12 风险）。

### 3.4 数据库与 Works

不新增表。协作模式下一次成功保存要做的事：

1. **保存者 Works**：沿用现有 upsert（`Wmid=Lxid`、`Wtype=34`、`Wurl=/vibeoffice/api/file.aspx?lid={Lid}&gid={gid}`），`Wpass=1`、新记录 `Wscore=0`（不打分，教师评）。
2. **组内其他成员的 Works**：为每位成员各保证一条（同一 `Wmid`、同一 `Wurl`、`Wnum=成员学号`）；新插入的 `Wscore=0`，已存在的分数不覆盖。**（已确认：接受全员各写一条 Works，学习汇总中按人数各占一行、全组同分）**
3. **MenuWorks 完成记录**：**（已确认）只给保存者写一条**，与现有上传类活动一致，不给全组写。
4. **评分同步（教师端）**：`teacher/workcheck.aspx` / `teacher/circleshow.aspx` 保存分数时，若该 `Wmid` 对应活动 `coop=1`，把同班同 `Sgroup` 全体成员的该活动 Works 一并更新为同一分数（实现为两个页面各一个约 15 行的私有方法，避免为共享工具触碰 `App_Code`；逻辑相同，改动需同步）。

> 需要老师端知晓的副作用：开启协作后，组内每个成员在学习汇总中都会出现该活动的一条记录（分数相同），这是「全组同分」的直接结果。

---

## 4. 位置采集（不改 `app/**`）

### 4.1 接入方式与生命周期

- 新增 `vibeoffice/integration/collab.js` 与 `collab.css`，`open.aspx` 在 `shell.js` 之后引入。
- 仅在 `coop=1` 且当前是学生模式时启动；否则脚本第一行 `return`，**不发任何网络请求**。
- `shell.js` 增加 3 个自定义事件（`document` 上派发），供 `collab.js` 解耦订阅：
  - `vo:ready`（编辑器装好并完成首次打开/喂文件后）
  - `vo:saved`（`detail: { version, size, mtime, time }`）
  - `vo:reload-request`（`collab.js` 请外壳载入最新版时调用，或直接调用 `shell.js` 暴露的 `window.__voShell.openLatest()`）
- `collab.js` 只在**父页面上下文**执行，经 `frame.contentWindow` / `frame.contentDocument` 读状态、加监听。不给子页写脚本（子页 CSP 可能禁止内联/外部脚本注入）。
- 所有读取都包 `try/catch`；失败退化为 `{type:"none", label:"在线"}`，绝不中断编辑器。

### 4.2 表格 ledger（重点）

已核实的内部对象（均为 0 基）：

| 内容 | 读取方式 | 依据 |
|---|---|---|
| 当前工作簿 | `A = win.L.app; b = A.books[A.cur]` | `app.js` 的 `A.books` / `A.cur` |
| 当前工作表 | `s = b.sheets[b.active]`（`b.active` 为可见表索引） | `app.js` L348、L429 |
| 当前选区 | `s.view.sel = { r, c, ranges: [{r1,c1,r2,c2}] }` | `app.js` L1497、`xlsx-read.js` L593 |
| 选区/切表/内容变化事件 | `win.L.bus.on('selection' | 'sheet' | 'changed' | 'book', fn)` | `app.js` L753、L1528 |
| 单元格→画布矩形 | `G().cellRect(r, c)` → `{x, y, w, h, pane, fr}` | `grid.js` L357-L364 |

- 位置对象示例（`Sheet` 名取 `s.name`，A1 标签自行用 0 基转字母实现，不依赖 `F` 是否对外暴露）：

```json
{ "type": "cell", "sheet": "Sheet1", "r": 2, "c": 1, "r2": 3, "c2": 3, "label": "Sheet1!B3:D5" }
```

- 集合选区取 `ranges[0]` 的起止范围；单选时 `r1=r2=r.c`。
- 节流：`selection` 事件 debounce 200ms 内合并；位置变化即时上报一次；无变化靠 1s 心跳保活。
- 若 `G` 无法从外部访问（升级后可能变化），经 `L` 上导出的对象逐级探测（如 `win.L.grid` 等，实现时按真实导出结构确定），失败则只报文本标签不画框。

**画布彩色覆盖层（父页实现）**

1. `open.aspx` 在 `.vo-stage` 内新增 `<div id="voPeers" class="vo-peers"></div>`（`position:absolute; inset:0; pointer-events:none`）。
2. 对每个远端成员，取其 `cellRect(r1,c1)` 与 `(r2+1,c2+1)` 计算矩形，加上
   `iframe.getBoundingClientRect()` 与子页 `canvas.gcv` 的 `getBoundingClientRect()` 偏移，得到父页坐标。
3. 画 `2px` 彩色边框（按学号哈希分 8 色调色板，每人固定一色）与左上角小标签（姓名 + 位置文本）。
4. 重算时机：远端位置更新时、子页 `selection/sheet/changed` 事件后、`scroll`/`resize` 捕获事件、以及 500ms 兜底采样；若计算结果落在 iframe 可视区外则隐藏框（成员条仍显示文字位置）。
5. 多人在同一格：框并列加粗并合并标签「张三、李四 · B3」；不改 canvas 本身，不拦截鼠标事件。

### 4.3 文字 quire

- 选区来源：子页 `win.getSelection()` 的 `anchorNode/focusNode`；监听 `win.document.addEventListener('selectionchange', fn)`（`editor.js` L683 已有同源用法），debounce 300ms。
- 段落号：从锚点向上找最近的块级祖先元素（`editor.js` 中内容根为 `LY.root`，实现时取该根或 contenteditable 容器），用前兄弟计数得 1 基段落号：
  `{ "type": "para", "para": 3, "label": "第 3 段" }`
- 数据变化后刷新：`win.L.bus.on('doc-changed', fn)`。
- 取不到内容根或选区不在编辑区 → `{ "type": "none", "label": "在线" }`。

### 4.4 演示 lectern

- 当前演示状态对象是 `win.L.pres`（`app.js` L428 `VO.opened(file, L.pres)`），当前页 `idx = win.L.pres.idx`（0 基，显示 +1）：
  `{ "type": "slide", "slide": 5, "label": "第 5 页" }`
- 事件：`win.L.bus.on('slide-modified' | 'slides-changed', fn)`。

### 4.5 统一位置对象与「同位置」判定

```text
type=cell  → 用 sheet + 矩形 (r1,c1,r2,c2) 判断重叠（含边界相交）
type=para  → 同一 para 视为同位置
type=slide → 同一 slide（仅作提醒，不算数据冲突）
type=none  → 只显示"在线"
```

P1 里「同位置」只触发**软提示**（§6.3），不阻止输入。

---

## 5. 接口协议

### 5.1 新增 `vibeoffice/api/presence.aspx`（`.aspx` + `.aspx.cs`，沿用现有 CodeFile 动态编译方式）

**职责**：一次请求同时完成「上报我的位置」与「拉取组员位置 + 当前文件版本」。GET/POST 共用处理。

- **鉴权**：`CookieHelp.IsStudentLogin()`；教师登录时只读（忽略 POST 的上报内容，返回同样结构）。未登录返回 `{"ok":false,"code":"auth"}`。
- **身份与分组**：由 `Cook(Sid/Snum/Sname)` 取人，再查 `Students` 表取当前 `Sgroup、Sleader`（**不信任请求体里的学号/组号**）。
- **请求**（`POST api/presence.aspx?lid=113`，`Content-Type: application/json`）：

```json
{
  "tabId": "t-8f3a2c",
  "app": "ledger",
  "dirty": true,
  "version": 3,
  "pos": { "type": "cell", "sheet": "Sheet1", "r": 2, "c": 1, "r2": 2, "c2": 1, "label": "Sheet1!B3" }
}
```

- **响应**（学生仅返回**本组**成员；1s 心跳的响应顺带带回版本信息，无需额外接口）：

```json
{
  "ok": true,
  "now": 1766039590000,
  "coop": true,
  "groupId": 2,
  "leader": false,
  "version": {
    "n": 3,
    "lastSnum": "20260103",
    "lastSname": "张三",
    "time": "14:33:10",
    "size": 12345
  },
  "members": [
    {
      "snum": "20260103", "sname": "张三", "leader": false,
      "tabId": "t-8f3a2c", "dirty": true, "app": "ledger",
      "pos": { "type": "cell", "label": "Sheet1!B3" },
      "age": 420, "version": 3
    }
  ]
}
```

- **在线表规则**（存 `Application["vo_presence_" + lid]`，`Application.Lock()` 内读写）：
  - 条目字段：`sid, snum, sname, leader, sgroup, tabId, app, dirty, pos, version, lastSeen`。
  - 同一活动下按 `snum` 去重：同一学生多个标签页只保留**最近一次心跳**的那条（`tabId` 更新为当前）。
  - 过期：`now - lastSeen > 8000ms` 即视为离线，读取时剔除（惰性清理，不另起定时器；单活动上限 200 条防止异常请求撑内存）。
  - 离开：`POST api/presence.aspx?lid=113&bye=1&tabId=...`（页面 `pagehide` 时用 `navigator.sendBeacon`），立即移除该 tab。
  - 响应带 `version`：从 `_g{gid}.meta.json` 读，可在 `Application` 里按 `lid|gid` 缓存版本号，`save.aspx` 写成功时同步刷新缓存，避免每次心跳读盘。
- **教师查看（`all=1`，供「全班协作观察页」使用）**：
  - 教师登录后请求 `GET api/presence.aspx?lid=113&all=1`（只读，**不写入在线表**，也不允许教师冒充学生上报）；
  - 响应在普通结构之外增加 `groups` 数组：按 `sgroup`（同班内）分组，同时带上 `Sgrade/Sclass` 区分班级；
  - **离线成员也要列出**：服务端按「当前上课班级」（`LearnSite.BLL.Room().GetCurrentTeachingClass(tcook.Hid)`，用法同 `teacher/start.aspx.cs` 的 `TryTeachingClass`）取该班学生名单与分组（`Students` 表的 `Sgrade/Sclass/Sgroup/Sleader`，复用 `BLL.Students` 已有查询），与在线表合并：在线成员取 `pos/dirty/version/age`，离线成员只给姓名/学号/组长标记；
  - 若取不到当前上课班级（老师未点「开始上课」），则退化为只返回当前在线出现的班级与组，并在响应的 `notice` 字段给出提示文案；
  - 教师响应结构：

```json
{
  "ok": true,
  "coop": true,
  "now": 1766039590000,
  "notice": "",
  "version": { "n": 3, "lastSnum": "20260103", "lastSname": "张三", "time": "14:33:10", "size": 12345 },
  "groups": [
    {
      "sgrade": 7, "sclass": 2, "sgroup": 2,
      "groupTitle": "第 2 组",
      "onlineCount": 2, "memberCount": 4,
      "members": [
        { "snum": "20260103", "sname": "张三", "leader": true, "online": true,
          "tabId": "t-8f3a2c", "app": "ledger", "dirty": true,
          "pos": { "type": "cell", "label": "Sheet1!B3" }, "age": 420, "version": 3 },
        { "snum": "20260104", "sname": "李四", "leader": false, "online": false }
      ]
    }
  ]
}
```
- **输入防护**：`pos.label`/`sheet`/`tabId` 截断（label/sheet ≤ 64、tabId ≤ 40），数值 clamp 到 `0..1048576`；`pos.type` 只认 `cell|para|slide|none`；非法 JSON 返回 `{"ok":false,"code":"bad"}`，不抛 500。
- 响应头 `Cache-Control: no-store`。

### 5.2 修改 `vibeoffice/api/save.aspx`

- 请求变为：`POST api/save.aspx?lid=113&baseVersion=3&tabId=t-8f3a2c`（body 仍是文件字节，沿用现有 `ReadBody`）。
- **协作判定**：`ListMenu.Ltype==45` 且 `Mission.Mexample` 含 `coop=1` 且当前学生 `Sgroup > 0`。
  - 不满足 → 走现有个人逻辑，行为不变（响应只多返回一个 `version` 字段，用 mtimeTicks 或 meta，前端存起来即可）。
  - `Sgroup == 0` → `{"ok":false,"code":"nogroup","message":"本活动为小组协作，你还没有分组"}`。
  - 成功响应新增：`{"ok":true,"version":4,"size":12345,"mtime":"...","time":"14:33:10"}`（保留原字段）。
- **冲突响应**（HTTP 200，便于现有前端统一按 JSON 处理；不使用 HTTP 409 以免部分代理拦截）：

```json
{
  "ok": false,
  "code": "conflict",
  "message": "李四 在 14:33 保存了更新的版本（你在第 3 版）",
  "current": {
    "version": 4, "lastSnum": "20250105", "lastSname": "李四",
    "time": "14:33:10", "size": 12400,
    "pos": { "type": "cell", "label": "Sheet1!A1" }
  }
}
```

- **覆盖重试**：用户确认「仍然覆盖」后，前端用最新 `version` 作为 `baseVersion` 再 POST 一次，附加 `force=1`；服务端仍做 `baseVersion == 当前版本` 严格校验（`force` 仅用于日志/审计，不跳过校验）。
- **保存成功时同步**：更新在线表里保存者的 `version`（如有）；下一次其他人的心跳就会拿到新版本号并提示。
- Works 更新按 §3.4 执行。

### 5.3 修改 `vibeoffice/api/file.aspx`

- 协作读取：`api/file.aspx?lid=113&gid=2`
  - 学生：只允许 `gid == 当前 Students.Sgroup`，否则 `Deny("只能查看本组文档")`；
  - 教师：可读任意 `gid`；
  - `meta=1` 返回 `{exists, size, mtime, version, lastSname}`（版本来自 meta 文件），供外壳初始化与冲突提示。
- 个人读取 `?lid=&num=` 完全保持现状。
- 现有 `tpl=1` 范例分支不受影响。

### 5.4 修改 `vibeoffice/open.aspx` / `open.aspx.cs`

- 解析 `coop`：`Mexample` 或 query 有 `coop=1` 即为协作活动。
- 协作模式下（学生）：
  - 服务端按 `Sid` 查当前 `Sgroup`、`Sleader`；`Sgroup == 0` 时给出「未分组」提示页并禁用保存；
  - `fileUrl = api/file.aspx?lid={lid}&gid={gid}`，`saveUrl = api/save.aspx?lid={lid}`；
  - 找组文件：`_g{gid}.{ext}`（同「范例→组文件→空白」顺序：组文件存在则打开；否则范例；否则空白）；
  - `ConfigJson` 新增：`coop:true/false`、`gid`、`groupId`、`leader`、`presenceUrl:"api/presence.aspx?lid=" + lid`；
  - 页面新增：成员条占位 `<div id="voPeerBar"></div>`、覆盖层 `<div id="voPeers"></div>`、冲突对话框容器（可动态创建）；
  - 引入 `collab.css`、`collab.js`。
- 教师预览、个人模式（`coop=false`）：不引入协作逻辑（`collab.js` 读到 `coop:false` 直接退出）。

### 5.5 修改 `vibeoffice/activityedit.aspx` / `.cs`

- 在「界面主题」下方新增：

```text
[ ] 协作文档（小组共用一份）
    开启后同组学生编辑同一份文件，组员可实时看到彼此位置；需要已按班级分组
```

- 读取：`QueryValue(mission.Mexample, "coop") == "1"` → 勾选。
- 保存：`Mexample = "/vibeoffice/open.aspx?app=" + app + "&look=" + look + (coop ? "&coop=1" : "")`。
- `activityadd.aspx` 可暂不加（默认关闭），教师在编辑页再打开。
- 编辑页增加一个次按钮「**查看全班协作情况**」（仅当 `coop=1` 时显示），新窗口打开 `vibeoffice/coopview.aspx?lid={Lid}`。

### 5.6 新增 `vibeoffice/coopview.aspx` / `.cs`（教师「全班协作观察页」）

- **入口**：`activityedit.aspx` 的「查看全班协作情况」按钮；可另在 `teacher/courseshow.aspx` 的 Ltype=45 且 coop 活动行加一个「协作」链接（可选，不改不影响主流程）。
- **鉴权**：`CookieHelp.JudgeTeacherCookies()`；非教师拒绝。
- **参数**：`lid`（活动编号）；若带 `mid`/`cid` 仅用于回显标题与返回链接。
- **数据**：每 2 秒 `GET api/presence.aspx?lid={lid}&all=1`（教师只读，不写在线表），获取 `groups`（含在线/离线成员、位置、dirty、版本与最后保存人）。
- **展示**（见 §6.7）：顶部活动标题与版本信息；每组一张卡片，成员列表标明在线/离线、组长、位置、未保存；组卡片右上角「只读打开组文件」→ `open.aspx?lid={lid}&gid={sgroup}`（教师身份自动进只读预览，不产生在线记录）。
- **容错**：接口失败时保留上次数据并显示「协作信息暂不可用，重试中」；未开始上课无法取到班级名单时显示接口 `notice` 并仅展示在线成员。
- **不写任何数据**：页面只读，不修改文件、Works 或在线表。

---

## 6. 前端交互设计

### 6.1 工具条下方「同组在线」条

```
同组在线  ● 张三（组长 · 表格 Sheet1!B3 · 未保存）   ● 李四（第 3 页）   ● 我（B7）
```

- 颜色点 = 该成员在画布上的彩框颜色，按学号哈希稳定分配 8 色调色板。
- 离线成员不显示；「我」不画框。
- 位置文本随心跳或本地状态实时更新；`dirty` 时附加「未保存」小字。
- 点击成员项不跳转（P1 不定位），只作展示。

### 6.2 网格彩色覆盖层

- 仅表格应用：在别人正在编辑的单元格/区域外画 2px 彩框 + 左上角姓名小标签；颜色与成员条一致。
- `pointer-events:none`，不挡输入与点击；格子滚出视口时不画框。
- 文字/演示应用：无覆盖层，仅成员条显示段落/页码位置。

### 6.3 同位置提醒（软锁）

- 本地选区与某组员位置重叠（按 §4.5 判定）时，状态栏（`#voStatus`）改为黄色提示：
  `张三 正在编辑 Sheet1!B3，注意不要重复修改`
- 仅提示，不禁用输入；离开该位置后恢复默认状态。
- 保存时若仍有重叠且版本已变，走 §6.4 的冲突对话框（不静默覆盖）。

### 6.4 保存冲突对话框（自绘，三按钮）

- 原因：`open.aspx` 是顶层页面（不是被 `iframe.aspx` 套 sandbox 的那种），但项目统一用自绘浮层，避免与平台其他页面风格不一致及某些内嵌环境对 `window.confirm` 的拦截。
- 内容：`李四 在 14:33 保存了更新的版本`，附「他当时的位置：Sheet1!A1」。
- 三个按钮：
  1. **载入最新版**（放弃我的修改）→ 调外壳 `openLatest()`（复用现有 `feedFile` + `api/file.aspx`）→ 更新 `baseVersion`、清 `dirty`；
  2. **仍然覆盖** → 二次确认「本次保存会覆盖李四刚保存的内容」→ 用 `current.version` 作为 `baseVersion` 再保存一次并带 `force=1`；
  3. **取消** → 关闭，保留未保存修改，状态栏显示「保存已取消，有未保存修改」。

### 6.5 别人保存了新版本

- 心跳响应 `version.n > 本地 baseVersion` 且不是本标签页自己的保存：
  - 本地无未保存修改：顶部浅色提示条「张三 已在 14:33 保存新版本 [载入最新版]」，点击才载入（不自动刷新，避免打断输入与光标位置）；
  - 本地有未保存修改：黄色提示条「组员已更新（第 N 版），你本地还有未保存修改；保存时会提示冲突」。
- 自己保存成功后：`baseVersion = 响应 version`，清除提示条。

### 6.6 未分组与预览

- 未分组学生（`Sgroup=0`）：页面显示「本活动为小组协作，你还没有分组，请联系老师分组后再进入」，不打开编辑器、不写文件。
- 教师预览（`mode=preview`）：不发送 presence、不显示成员条（P1 不做教师观察界面），仍可只读查看、下载原件。
- 教师在 `workcheck.aspx` / `circleshow.aspx` 点组内任意学生预览：因为 `Wurl` 已带 `gid`，两个页面的解析要从 `num` 扩展为同时认识 `gid`，打开 `open.aspx?lid=..&gid=..`（只读，`mode=preview`）。

### 6.7 教师「全班协作观察页」（`coopview.aspx`）

```
在线 Office · 全班协作情况              活动：小组报告（文字处理）  当前第 3 版 · 最后保存：张三 14:33:10
                                                                     [刷新] 自动刷新中（2s）

┌─ 第 1 组（组长：张三）  在线 2/4 ─────────────────────────────┐
│ ● 张三（组长）  在线  Sheet1!B3              未保存    [只读打开组文件] │
│ ● 王五        在线  第 5 页                  已保存                    │
│ ○ 李四        离线                                                      │
│ ○ 赵六        离线                                                      │
└──────────────────────────────────────────────────────────┘
┌─ 第 2 组（组长：陈七）  在线 1/4 ─────────────────────────────┐
│ ...
```

- 组卡片：组号/组长、在线人数/总人数、`只读打开组文件` 按钮。
- 成员行：状态点（在线绿 / 离线灰）、组长标记、位置文本（`Sheet1!B3`、`第 3 段`、`第 5 页`）、未保存/已保存、`dirty` 标记。
- 排序：在线在前、组长在前；离线成员灰显但始终列出（依赖接口返回班级名单，见 §5.1）。
- 顶部显示当前版本与最后保存人/时间；版本变化不明显闪烁刷新即可（不做动画）。
- 页面完全只读；教师若要评分仍走 `workcheck.aspx` / `circleshow.aspx`。

---

## 7. 服务端保存算法（伪代码）

```text
SaveCoop(lid, student, bytes, baseVersion, tabId):
    lmodel = ListMenu.GetModel(lid)
    if lmodel == null || lmodel.Ltype != 45: fail
    mission = Mission.GetModel(lmodel.Lxid)
    if !HasCoop(mission.Mexample): return SavePersonal(existing flow)
    gid = DB.Students(学号/Sid).Sgroup          // 实时查库
    if gid <= 0: return { ok:false, code:"nogroup" }

    key = lid + "|" + gid
    Application.Lock()
    try:
        meta = ReadMeta(dataPath)               // 缺省 version=0
        cur  = meta.version
        if cur > 0 && baseVersion != cur:
            return { ok:false, code:"conflict", current: meta + lastKnownPos }
        tmp = filePath + ".tmp." + guid
        File.WriteAllBytes(tmp, bytes)
        if File.Exists(filePath): File.Replace(tmp, filePath, null)
        else: File.Move(tmp, filePath)
        newVer = cur + 1
        WriteMetaAtomically(...)                // version/newVer/size/lastSnum/lastSname/time
        versionCache[key] = newVer
        UpsertWorks(xl: saver => existing flow,
                    all members => ensure Works row, Wscore=0 for new)
        return { ok:true, version:newVer, size, mtime, time }
    finally:
        Application.UnLock()
```

- 失败也不留下半包：临时文件写在成功后原子替换；异常时尽力删除临时文件。
- `UpsertWorks` 的 SQL 与现有 `save.aspx.cs` 一致，只是 `Wurl` 换为 `?lid=..&gid=..`、多遍历成员。
- 个人模式保存逻辑一行不改。

---

## 8. 权限与安全

| 面 | 规则 |
|---|---|
| 身份 | `presence/save/file` 全部要求平台 Cookie 登录；身份信息只取服务端 Cookie / DB，不采信请求体里的学号、姓名、组号 |
| 组隔离 | 学生只能读本组 `_g{gid}`；`file.aspx` 校验 `gid == 当前 Students.Sgroup`；`presence` 响应只含本组成员 |
| 教师 | 教师 `file.aspx` 可读任意 `gid`（沿用现有 `num` 的教师权限）；`presence` 只读，POST 被忽略 |
| 物理路径 | `data` 目录维持目录级封禁（`vibeoffice/web.config` + `data/web.config`），一律走接口 |
| 输入 | `gid/lid/baseVersion` 整数校验；`tabId/pos` 长度截断；JSON 输出转义（沿用 `JsonString` 的 `<` 转义） |
| 内存 | 在线表每活动上限 200 条；心跳异常不写盘、不抛 500 |
| 跨域/注入 | 不改 `app/**`；`collab.js` 与 iframe 同源，读取均 `try/catch` |

---

## 9. 性能与容量估算

| 项 | 数值 |
|---|---|
| 心跳频率 | 每标签页 1s 一次 POST（位置变化时额外立即发一次，间隔 ≥300ms） |
| 40 人一个班同时打开 | ≈ 20 请求/秒；请求体 < 0.5KB，响应 1–2KB（同组通常 4–8 人） |
| 服务端开销 | `Application` 锁内做字典读写 + 惰性剔除过期项；版本号走缓存，不每次读盘 |
| 页面不可见 | `visibilitychange` 为 hidden 时**停止心跳**，8s 后 TTL 自动剔除；恢复可见立即补报 |
| 浏览器开销 | 位置读取与覆盖层重算 debounce 200–500ms；表格滚动时最多 2 次/秒重绘 DOM 覆盖层 |

如后续班级规模或并发显著增大，再考虑把心跳周期改为 3s 或升级 WebSocket 传输（协议与响应结构不变，§14）。

---

## 10. 降级与容错

1. **presence 接口不可用**（404/500/超时）：`collab.js` 不弹窗，只在状态栏显示「协作信息暂不可用」，每 30s 重试；不影响编辑与保存。协作保存的冲突校验在 `save.aspx` 内完成，不依赖 presence。
2. **读取不到应用内部结构**（厂商升级改了 `sel` 字段名）：位置退化为 `{type:"none",label:"在线"}`，成员仍能显示在线，无格框。
3. **离开/关页**：`pagehide` → `navigator.sendBeacon(bye=1)`；没发出的靠 8s TTL 清理。
4. **同一学生多标签页**：在线表只保留最近心跳那一个；两个标签同时编辑同一份文件仍靠保存冲突提示兜底（P1 不做单标签互锁）。
5. **分组中途变化**：心跳响应中的 `groupId` 与页面初始 `gid` 不一致时，提示「分组已变化，请刷新页面」（刷新后使用新组号；旧组文件保留，不迁移）。
6. **保存时未找到 meta**（旧文件）：视为 version 0，直接接受首次写并生成 meta。

---

## 11. 验收标准（按阶段）

### 阶段 A：协作开关与组文件（不含 presence）

- [ ] 开关关闭：一切行为与当前一致，无额外网络请求。
- [ ] 开关开启：同组 A、B 进入打开同一份组文件；其他组学生单独打开自己组文件/空白，无法读取别的组（直接请求 `file.aspx?gid=其他组` 被拒绝）。
- [ ] 未分组学生打开协作活动：提示去分组，不写文件。
- [ ] A 保存后关闭再进入能看到自己内容；B 刷新后能打开 A 保存的文件。
- [ ] A 修改后 B 不刷新直接保存 → 收到冲突对话框（含 A 姓名、时间、位置），三种选择均生效且不丢数据。

### 阶段 B：位置感知与软锁

- [ ] A 在表格选中 `C5`，B 的成员条显示「A · Sheet1!C5」，画布上出现带姓名的彩色框；A 移到 `D8` 后 ≤1s B 侧跟随。
- [ ] 文字应用：A 停在第 3 段，B 看到「第 3 段」；演示：A 在第 5 页，B 看到「第 5 页」。
- [ ] B 也选到 `C5` 时状态栏提示「A 正在编辑 Sheet1!C5…」；离开后提示消失。
- [ ] 两人都选中同一格再保存：后保存者收到冲突对话框，不静默覆盖。
- [ ] A 保存新版本（B 无修改）→ B 出现「载入最新版」提示条，点击后可看到 A 的内容；B 有未保存修改时只提示，不自动替换。
- [ ] 关闭 A 标签页，B 侧 8 秒内 A 从成员条消失；断网同样被清理。
- [ ] 教师 `workcheck.aspx`、`circleshow.aspx` 点该组学生名字能只读打开组文件；非协作作品行为不变。
- [ ] 教师从 `activityedit.aspx` 点「查看全班协作情况」打开观察页：按组列出全体成员（含离线），在线者显示位置与未保存状态；2 秒自动刷新；未开始上课时按接口 `notice` 降级展示在线成员。
- [ ] 观察页点「只读打开组文件」能预览该组当前文件，且不会把教师写入在线表。

### 阶段 C：评分与数据一致性

- [ ] 学生保存后 `Works` 中该组每个成员各有 1 条记录，`Wurl` 指向同一 `gid` 文件，`Wscore=0`（已确认口径）。
- [ ] `MenuWorks` 完成记录只有保存者那一条（已确认口径）。
- [ ] 教师在 `workcheck.aspx` 给组内任一成员打分后，同组其他成员学习汇总同分。
- [ ] 学生再次保存不会把教师已打的分数清零。

---

## 12. 改动文件清单

| 类型 | 文件 | 说明 |
|---|---|---|
| 新增 | `vibeoffice/api/presence.aspx`、`presence.aspx.cs` | 心跳上报 + 组员位置/版本下发；在线表存 `Application`；`bye=1` 离开；教师 `all=1` 全班观察（含离线名单） |
| 新增 | `vibeoffice/coopview.aspx`、`coopview.aspx.cs` | 教师「全班协作观察页」：按组展示在线/离线、位置、未保存、版本；2s 轮询；只读打开组文件 |
| 新增 | `vibeoffice/integration/collab.js` | 位置采集（三应用）、1s 心跳、成员条渲染、ledger 覆盖层、冲突/新版本交互 |
| 新增 | `vibeoffice/integration/collab.css` | 成员条、覆盖层、提示条、冲突对话框样式 |
| 修改 | `vibeoffice/open.aspx`、`open.aspx.cs` | 解析 `coop`；查询当前 `Sgroup/Sleader`；组文件定位；配置输出；协作 DOM 容器与脚本引用 |
| 修改 | `vibeoffice/integration/shell.js` | 保存请求追加 `baseVersion/tabId`；解析冲突响应并派发 `vo:conflict`；成功更新版本并派发 `vo:saved`；`openLatest()` 供冲突框调用 |
| 修改 | `vibeoffice/api/save.aspx.cs` | 协作分支：组路径、原子写、版本校验、冲突响应、全员 Works、`MenuWorks` 仅保存者、`version` 返回 |
| 修改 | `vibeoffice/api/file.aspx.cs` | `gid` 读取与组权限校验、`meta=1` 返回 `version` |
| 修改 | `vibeoffice/activityedit.aspx`、`.cs` | 「协作文档」复选框，保存/读取 `coop` 参数；`coop=1` 时显示「查看全班协作情况」入口 |
| 修改 | `teacher/workcheck.aspx.cs`、`teacher/circleshow.aspx.cs` | 预览链接识别 `gid`；教师评分同步到同组（每人约 15 行私有方法） |
| 不动 | `vibeoffice/app/**` | 不改任何 VibeOffice 厂商文件 |
| 不动 | 数据库 | 无新表、无迁移；`Works/Students/ListMenu/Mission` 均为现有字段 |
| 不动 | `vibeoffice/data/web.config` | 目录级封禁保持原样 |

---

## 13. 已确认口径（2026-12-18）

1. **Works 全员写入**：已确认接受。协作活动保存后组内每位成员各有一条 Works（`Wurl` 相同指向组文件、新记录 `Wscore=0`），学习汇总按人数各占一行、教师评分后全组同分。
2. **`MenuWorks` 完成记录**：已确认**只给保存者**写一条，不给全组写。
3. **同一学生多标签页**：已确认仅保留最后心跳的标签；不做单窗口强提示。
4. **教师查看全班在线情况**：已确认要做。新增教师「全班协作观察页」`vibeoffice/coopview.aspx`（入口在 `activityedit.aspx`），通过 `presence.aspx?all=1` 获取按组划分的全员名单（含离线）、位置、未保存与版本信息（§5.6、§6.7）。

### 实施时仍需注意的假设（非待拍板，遇实际情况按此处理）

- **班级名单来源**：观察页按教师当前上课班级（`LearnSite.BLL.Room().GetCurrentTeachingClass(tcook.Hid)`）取学生与分组；若老师尚未「开始上课」取不到班级，则按在线成员所在班级展示并给出 `notice` 提示。
- **同班多班共用活动**：组号 `Sgroup` 仅班内唯一；本设计以「一个活动归属一个上课班级」为前提（现有按班建课模式）。如后续有同一学案多班同时使用的场景，需要把年级/班级纳入组文件目录与在线表键。
- **组长/分组中途变化**：保存与在线表均以 `Students` 表实时值（`Sgroup/Sleader`）为准；页面发现 `groupId` 变化时提示刷新。

---

## 14. 风险与后续扩展钩子

### 风险

- **单工作进程假设**：`Application` 在线表与保存锁只在单个 IIS 工作进程内有效；若使用 web garden / 多节点，需要改为 DB 在线表或文件锁（部署前确认）。单机默认配置满足。
- **内部状态名随厂商升级变化**：`s.view.sel`、`L.pres.idx`、`L.bus` 等不是公开 API；`collab.js` 用特性探测与降级，升级 VibeOffice 版本后需回归位置采集（验收阶段 B 可覆盖）。
- **文本/演示没有单元格级锁**：只能提示「同一段落/同一页」，保存冲突靠 `baseVersion` 拦下，不做段落级合并。
- **在线表丢失**：应用池回收或重启清空在线表，客户端下一次心跳自动重新登记（无持久化需求）。

### 后续挂钩（不在本期实施）

- **P2.5 组长区间分工**：`presence` 已携带 `leader/groupId`；在 `save.aspx` 冲突校验前插入「只接受本成员区间改动、区间外保留服务器版本」的过滤逻辑；区间存 `GroupWork.Gnote` 或新增旁路配置。
- **P2 表格三方合并**：保存时额外保留上一版快照（如 `_g{gid}.base.{ext}`）；用 `Bin/NPOI.dll` 按 `sheet/行/列` 做 base→current 与 base→new 比较，不重叠自动合并，重叠返回坐标；`baseVersion` 与冲突响应结构不变。
- **WebSocket 升级**：仅把「1s 心跳 POST」替换为 WS 消息推送，消息字段与 `presence.aspx` 响应保持一致；若 WS 仍为独立进程，需要它自己能查库或由站点转发在线表。

---

## 附录 A：A1 单元格标签换算（JS，0 基）

```js
function colName(c) {
    var s = '';
    c = c + 1;
    while (c > 0) {
        var m = (c - 1) % 26;
        s = String.fromCharCode(65 + m) + s;
        c = Math.floor((c - 1) / 26);
    }
    return s;
}
function cellLabel(r, c) { return colName(c) + (r + 1); }
```

## 附录 B：心跳 JSON 最小示例

```json
// POST api/presence.aspx?lid=113
{"tabId":"t-8f3a2c","app":"ledger","dirty":false,"version":3,
 "pos":{"type":"cell","sheet":"Sheet1","r":2,"c":1,"r2":2,"c2":1,"label":"Sheet1!B3"}}

// 响应
{"ok":true,"coop":true,"groupId":2,"leader":false,
 "version":{"n":3,"lastSnum":"20260103","lastSname":"张三","time":"14:33:10","size":12345},
 "members":[{"snum":"20260103","sname":"张三","leader":false,"dirty":false,
             "app":"ledger","pos":{"type":"cell","label":"Sheet1!B3"},"age":420,"version":3}]}
```
