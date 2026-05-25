# 260519-vab teacher 共享脚本全局依赖审计

本次审计只覆盖计划限定的 teacher 侧共享脚本与对应页面加载链路，目标是核对是否仍存在“caller 在共享脚本里，但 provider 只藏在某个单页 inline script”这一类隐藏全局依赖断裂。

## 审计范围

- `teacher/Teach.master`
- `teacher/course.aspx`
- `teacher/works.aspx`
- `teacher/teachermanage.aspx`
- `teacher/start.aspx`
- `js/course.js`
- `js/works.js`
- `js/student.js`
- `js/start.js`
- `js/lesson-modal.js`
- `js/attitude-modal.js`

## 全局依赖矩阵

| Shared script caller | Global symbol | Provider source | Loaded by | Risk | Action |
| --- | --- | --- | --- | --- | --- |
| `js/course.js:1-4` `tshow(c)` | `openLessonModal(...)` | `js/lesson-modal.js:6-21` 定义 `window.openLessonModal` | `teacher/Teach.master:176-177` 统一预加载，`teacher/course.aspx:177` 再加载 `../js/course.js` | Low | 已闭环；`openLessonModal` 已由 `Teach.master` 统一提供 |
| `js/works.js:1-4` `package()` | `openLessonModal(...)` | `js/lesson-modal.js:6-21` 定义 `window.openLessonModal` | `teacher/Teach.master:176-177` 统一预加载，`teacher/works.aspx:364` 再加载 `../js/works.js` | Low | 已闭环；无单页 inline provider 依赖 |
| `js/student.js:1-8` `stuShow/stuAdd` | `openLessonModal(...)` | `js/lesson-modal.js:6-21` 定义 `window.openLessonModal` | `teacher/Teach.master:176-177` 统一预加载，`teacher/teachermanage.aspx:474` 再加载 `../js/student.js` | Low | 已闭环；这正是 quick `260519-uyo` 修复后的共享 provider 模式 |
| `js/start.js:26-40` `notsg/attitude/attitudegroup` | `openLessonModal(...)` | `js/lesson-modal.js:6-21` 定义 `window.openLessonModal` | **未发现任何 teacher 页面加载 `js/start.js`**；`rg -n "start\\.js" teacher js` 仅命中文件自身说明 | Info | 记录为未接线的共享脚本，不构成当前运行时 breakage |
| `js/start.js:30-40` `attitude/attitudegroup` | `window.attitude(...)` / `window.attitudegroup(...)` | `js/start.js` 自身也会导出，但当前未加载 | 无页面消费此导出 | Info | 不作为现存故障；teacher/start 实际 provider 不是它 |
| `teacher/start.aspx:354-357` inline `notsg(n,g,m)` | `notsg(...)` | `teacher/start.aspx:354-357` 单页 inline 定义 | `teacher/start.aspx` 页面内直接可用；未依赖跨页共享脚本 | Low | 保持现状；这是页面内自给函数，不是“共享 caller 依赖单页 provider” |
| `teacher/start.aspx` 页面按钮/事件 | `attitude(...)` / `attitudegroup(...)` | `js/attitude-modal.js:79-87` 定义 `window.attitude` / `window.attitudegroup` | `teacher/start.aspx:345-346` 显式加载 `attitude-modal.css` 与 `../js/attitude-modal.js` | Low | 已闭环；provider 明确来自页面专用脚本 |
| 课堂 modal 成功回调 | `notifyLessonModalSuccess(...)` | `js/lesson-modal.js:23-31` 与 `js/attitude-modal.js:71-76` 都有定义 | `Teach.master` 全局加载 lesson modal；`teacher/start.aspx` 额外加载 attitude modal | Medium (命名重叠) | 仅记录已知 overlap；当前审计范围内未找到真实 consumer 因此不扩大改动 |

## 关键证据

### `openLessonModal` 已由共享母版统一提供

- `teacher/Teach.master:176-177`：先加载 `tinybox.js`，再加载 `lesson-modal.js`
- `js/lesson-modal.js:6-21`：定义 `window.openLessonModal = function (...) { ... }`
- `js/course.js:3`、`js/works.js:3`、`js/student.js:3/7`：都直接调用 `openLessonModal(...)`

这说明 quick `260519-uyo` 已把原先藏在单页里的 modal helper 收口到共享 provider，当前 caller/provider 链路清晰。

### `teacher/start.aspx` 仍然保留页面内 `notsg(...)`

- `teacher/start.aspx:354-357`：`notsg(n, g, m)` 仍为 inline function
- 该函数内部调用 `window.open(...)`，不是 `openLessonModal(...)`
- 本页没有加载 `js/start.js`

因此 `notsg(...)` 只是单页内联行为，未形成“共享脚本 caller 依赖别页 inline provider”的同模式问题。

### `attitude` / `attitudegroup` 来自 `attitude-modal.js`

- `teacher/start.aspx:345-346`：加载 `attitude-modal.css` 与 `attitude-modal.js`
- `teacher/start.aspx:358`：页面注释明确写明 `attitude()` 和 `attitudegroup()` 由 `attitude-modal.js` 提供
- `js/attitude-modal.js:79-87`：定义 `window.attitude` 与 `window.attitudegroup`

所以该页相关全局 provider 来源明确，且不是跨页隐藏来源。

### `js/start.js` 当前不是活跃共享依赖源

- `rg -n "start\.js" teacher js` 只命中 `js/start.js` 文件头注释
- 在本次限定范围内，没有任何 `teacher/*.aspx` 或 `Teach.master` 实际加载它

这意味着即使 `js/start.js` 内部存在 `openLessonModal` 依赖，也不会在当前 teacher 页面上触发新的同模式现存断裂。

## 结论

**no additional breakage found**。

除已由 quick `260519-uyo` 修复的 `openLessonModal` 共享 provider 缺口外，本次审计范围内未发现新的“共享脚本依赖只存在于单页 inline script 的全局”现存故障。

## 已知但未升级为修复项的事项

| Item | Evidence | Why not fixed now |
| --- | --- | --- |
| `window.notifyLessonModalSuccess` 命名重叠 | `js/lesson-modal.js:23-31` 与 `js/attitude-modal.js:71-76` | 计划 threat model 已接受该重叠；当前未找到真实 caller 被错误 provider 覆盖的证据 |
| `js/start.js` 与 `teacher/start.aspx` 行为部分重叠 | `js/start.js:26-40`、`teacher/start.aspx:354-358` | 当前 `js/start.js` 未接入 teacher 页面，尚无运行时故障证据；按窄范围要求不做 broad refactor |
