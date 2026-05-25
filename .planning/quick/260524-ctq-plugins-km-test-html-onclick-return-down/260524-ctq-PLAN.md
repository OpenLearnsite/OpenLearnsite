---
phase: quick-260524-ctq
plan: ctq
type: execute
wave: 1
depends_on:
  - quick-260524-cia
files_modified:
  - plugins/km/test.html
autonomous: true
requirements:
  - QUICK-260524-CTQ-KM-DOWNLOAD-CLICK-GUARD
must_haves:
  truths:
    - "点击 `plugins/km/test.html` 的‘保存到本地’不会再触发 `href=\"#\"` 的跳顶或 hash 变化。"
    - "`.km` 本地下载链路继续复用现有 `editor.minder.exportData('json')`，不新增服务端接口。"
    - "下载失败时仍保留现有浏览器侧错误提示。"
  artifacts:
    - path: "plugins/km/test.html"
      provides: "同步拦截默认点击行为并保留现有 `.km` 导出逻辑"
  key_links:
    - from: "plugins/km/test.html"
      to: "downloadKmFile()"
      via: "保存到本地点击入口"
      pattern: "onclick|preventDefault|return false|exportData\('json'\)"
---

<objective>
修正 `plugins/km/test.html` 中 `.km` 本地保存按钮的点击契约。

Purpose: 当前按钮使用 `onclick="return downloadKmFile();"`，但 `downloadKmFile()`
返回的是 Promise；下载本身通常能工作，但 `href="#"` 仍可能带来一次轻微跳顶或
hash 变化。最小正确修复是同步拦截默认导航，再继续沿用现有异步导出下载链路。

Output: 一个只改 `plugins/km/test.html` 的最小前端修复，确保点击行为稳定且 `.km`
导出能力不回退。
</objective>

<execution_context>
@/home/wuxf/.config/opencode/get-shit-done/workflows/execute-plan.md
@/home/wuxf/.config/opencode/get-shit-done/templates/summary.md
</execution_context>

<context>
@.planning/STATE.md
@.planning/quick/260524-cia-teacher-helper-aspx/260524-cia-SUMMARY.md
@plugins/km/test.html

<interfaces>
From `plugins/km/test.html`:
```html
<a href="#" onclick="return downloadKmFile();" class="export export--local">保存到本地</a>
```

```javascript
function downloadKmFile() {
    return editor.minder.exportData('json').then(function (content) {
        var blob = new Blob([content], { type: 'application/json;charset=utf-8' });
        triggerBlobDownload(blob, title + '.km');
        return false;
    }).catch(function (error) {
        console.error(error);
        alert('保存到本地失败，请重试。');
        return false;
    });
}
```

quick `260524-cia` 已确定：`.km` 下载必须继续复用 `exportData('json')` 与本地
Blob 下载，不扩展到新的服务端保存接口。
</interfaces>
</context>

<tasks>

<task type="auto">
  <name>Task 1: 同步拦截默认点击行为并保留现有下载链路</name>
  <files>plugins/km/test.html</files>
  <action>把“保存到本地”的点击入口改成同步阻止 `<a href="#">` 默认导航的契约，再从该入口调用现有 `downloadKmFile()`。可通过新增轻量 click wrapper（例如接收 `event` 后立即 `preventDefault()` 并 `return false`）或等价的同步拦截方式完成；不要依赖 Promise 返回值去阻止默认行为，也不要改动 `.km` 导出内容、文件名清洗、Blob 下载和失败提示逻辑。</action>
  <verify>
    <automated>rg -n "onclick=|preventDefault|return false|exportData\('json'\)|保存到本地" plugins/km/test.html</automated>
  </verify>
  <done>点击入口已经在同步阶段阻止默认跳转，`.km` 下载仍然通过现有 `exportData('json')` → Blob 流程执行。</done>
</task>

<task type="auto">
  <name>Task 2: 清理异步返回语义，避免再次误用 Promise 作为 DOM 返回值</name>
  <files>plugins/km/test.html</files>
  <action>收口 `downloadKmFile()` 与点击入口之间的职责：点击入口负责阻止默认行为，`downloadKmFile()` 只负责异步导出与错误处理。保留 Promise 链用于导出流程本身，但不要再让 markup 通过 `return downloadKmFile()` 绑定默认行为控制，避免未来再次引入 `href="#"` 与 Promise 返回值混用的问题。</action>
  <verify>
    <automated>! rg -n 'onclick="return downloadKmFile\(' plugins/km/test.html</automated>
  </verify>
  <done>`plugins/km/test.html` 中不再存在“把 Promise-returning 函数直接当作 inline onclick 返回值”的写法。</done>
</task>

</tasks>

<threat_model>
## Trust Boundaries

| Boundary | Description |
|----------|-------------|
| browser click → client export handler | 用户点击会进入前端导出逻辑，但不跨到新的服务端接口 |

## STRIDE Threat Register

| Threat ID | Category | Component | Disposition | Mitigation Plan |
|-----------|----------|-----------|-------------|-----------------|
| T-quick-260524-ctq-01 | T | `plugins/km/test.html` click handler | mitigate | 在同步点击阶段阻止默认导航，避免 `href="#"` 带来的意外页面状态变更影响下载体验 |
| T-quick-260524-ctq-02 | D | `downloadKmFile()` | accept | 仍沿用既有浏览器侧导出链路；失败仅影响本次本地下载，已有 `console.error` + `alert` 反馈 |
</threat_model>

<verification>
- `rg -n 'onclick="return downloadKmFile\(' plugins/km/test.html` 不应再命中。
- `rg -n 'preventDefault|return false|exportData\('"'"'json'"'"'\)' plugins/km/test.html` 应命中新的同步拦截与原有导出链路。
- 手工打开 `plugins/km/test.html` 后点击“保存到本地”，地址栏不应出现新的 `#` 导航副作用。</verification>

<success_criteria>
- `plugins/km/test.html` 的下载按钮不再依赖 Promise 返回值阻止默认行为。
- `.km` 下载链路、文件名清洗与失败提示保持可用。
- 点击“保存到本地”时不会再有 `href="#"` 造成的轻微跳顶或 hash 变化风险。</success_criteria>

<output>
After completion, create `.planning/quick/260524-ctq-plugins-km-test-html-onclick-return-down/260524-ctq-SUMMARY.md`
</output>
