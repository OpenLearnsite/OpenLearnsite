---
phase: quick-260524-cia
plan: 01
type: execute
wave: 1
depends_on: []
files_modified:
  - teacher/helper.aspx
  - css/theme/teacher/helper.css
  - plugins/km/test.html
autonomous: true
requirements:
  - quick-260524-cia
must_haves:
  truths:
    - "教师在 `teacher/helper.aspx` 的静态链接区能直接看懂：流程图和在线思维导图都支持先保存半成品到本地，再导入对应课堂内容页。"
    - "教师打开静态在线思维导图后，可以直接下载一个可回传到思维导图课堂内容中的本地 `.km` 半成品文件。"
    - "现有思维导图课堂导入链路继续沿用 `.km` 实例上传与 `json` 导入契约，不改动学生课堂编辑页保存逻辑。"
  artifacts:
    - path: "teacher/helper.aspx"
      provides: "静态链接区中的流程图/思维导图半成品保存与导入说明入口"
    - path: "css/theme/teacher/helper.css"
      provides: "帮助页静态工具卡片的新增说明/操作样式"
    - path: "plugins/km/test.html"
      provides: "在线思维导图本地 `.km` 导出按钮与下载逻辑"
  key_links:
    - from: "teacher/helper.aspx"
      to: "plugins/km/test.html"
      via: "静态链接卡片跳转"
      pattern: "plugins/km/test\.html"
    - from: "plugins/km/test.html"
      to: "teacher/kitymindadd.aspx"
      via: "下载 `.km` 后作为实例文件导入"
      pattern: "\.km|Fupload"
    - from: "student/kitymind.aspx"
      to: "js/kitymind.js"
      via: "课堂页按 `json` 格式读取 `codefile`"
      pattern: "importData\(fileType, codefile\)|fileType = 'json'"
---

<objective>
为 `teacher/helper.aspx` 的静态工具入口补齐“半成品保存 → 课堂导入”说明，并给静态在线思维导图增加本地保存按钮。

Purpose: 让教师像使用流程图静态工具一样，先在帮助页打开在线思维导图做半成品，再下载到本地并导入思维导图课堂学习内容中。
Output: 带明确导入说明的帮助页卡片，以及支持导出 `.km` 文件的静态思维导图页面。
</objective>

<execution_context>
@/home/wuxf/.config/opencode/get-shit-done/workflows/execute-plan.md
@/home/wuxf/.config/opencode/get-shit-done/templates/summary.md
</execution_context>

<context>
@.planning/STATE.md
@teacher/helper.aspx
@css/theme/teacher/helper.css
@plugins/km/test.html
@teacher/kitymindadd.aspx
@teacher/kitymindedit.aspx
@student/kitymind.aspx
@js/kitymind.js

<interfaces>
From `teacher/helper.aspx`:
```aspx
<a href="../mxgraph/index.html" target="_blank" class="helper-tool-link">
<a href="../plugins/km/test.html" target="_blank" class="helper-tool-link">
```

From `teacher/kitymindadd.aspx` and `teacher/kitymindedit.aspx`:
```aspx
<div class="ls-upload" data-accept=".km" ...>
    <asp:FileUpload ID="Fupload" runat="server" />
</div>
```

From `student/kitymind.aspx` / `js/kitymind.js`:
```javascript
var fileType = 'json';
editor.minder.importData(fileType, codefile)
```

From `plugins/km/test.html`:
```javascript
function downfile(link) {
    editor.minder.exportData(exportType).then(function (content) {
        ...
    });
}
```

约束：
- 只增强帮助页中的静态流程图/思维导图使用说明，不重构整块静态链接区。
- 只给 `plugins/km/test.html` 增加本地半成品导出，不改动 `student/kitymind.aspx` / `js/kitymind.js` 的课堂保存到服务器逻辑。
- 导出格式必须对齐现有 `.km` 上传入口和 `json` 导入契约。
</interfaces>
</context>

<tasks>

<task type="auto">
  <name>Task 1: 在帮助页静态链接区补齐流程图/思维导图半成品导入说明</name>
  <files>teacher/helper.aspx, css/theme/teacher/helper.css</files>
  <action>仅增强 `teacher/helper.aspx` 中“流程图”和“在线思维导图”两个静态工具卡片：补充简短说明，明确“可先保存到本地，再在对应课堂内容页导入半成品”的教师工作流；其中思维导图卡片要明确指出导入的是 `.km` 实例文件。同步在 `helper.css` 增加这两个卡片所需的说明文案、辅助标签或次级操作样式，但不要改写其他静态工具入口的跳转地址和视觉层级，保持现有帮助页整体版式不变。</action>
  <verify>
    <automated>rg -n "流程图|思维导图|保存到本地|导入|\.km" teacher/helper.aspx css/theme/teacher/helper.css</automated>
  </verify>
  <done>教师在帮助页静态链接区可以直接看懂流程图与思维导图半成品的“保存后导入”用法，且原有工具入口仍可正常打开。</done>
</task>

<task type="auto">
  <name>Task 2: 为静态在线思维导图增加可导入课堂的本地 `.km` 保存按钮</name>
  <files>plugins/km/test.html</files>
  <action>在 `plugins/km/test.html` 中新增一个可见的“保存到本地”按钮，行为对齐当前流程图静态工具的桌面保存思路，但导出内容必须是可供 `teacher/kitymindadd.aspx` / `teacher/kitymindedit.aspx` 上传的 `.km` 半成品文件，而不是只导出 PNG。实现时直接复用 KityMinder 当前导图数据，导出 `json` 文本后以 Blob 触发浏览器下载，文件名优先使用根节点标题，空标题时回退到稳定默认名；同时做最小文件名清洗，避免非法字符破坏下载。不要引入服务端保存，不要改成课堂页提交接口，也不要删除现有示例页中已有的导出辅助函数，按最小改动把“本地半成品下载”补齐。</action>
  <verify>
    <automated>rg -n "保存到本地|exportData\('json'\)|exportData\(exportType\)|\.km|Blob|download" plugins/km/test.html</automated>
  </verify>
  <done>教师打开静态在线思维导图后，可以直接把当前导图下载为本地 `.km` 文件，用于后续导入思维导图课堂内容。</done>
</task>

</tasks>

<threat_model>
## Trust Boundaries

| Boundary | Description |
|----------|-------------|
| teacher browser → `plugins/km/test.html` export logic | 浏览器中的导图标题和导图内容进入本地下载逻辑。 |
| `plugins/km/test.html` → local file download | 页面把当前导图内容生成为本地 `.km` 文件，不能意外发送到服务端。 |

## STRIDE Threat Register

| Threat ID | Category | Component | Disposition | Mitigation Plan |
|-----------|----------|-----------|-------------|-----------------|
| T-quick-260524-cia-01 | T | `plugins/km/test.html` filename generation | mitigate | 下载文件名基于根节点标题时做非法字符清洗，空标题回退到固定默认名。 |
| T-quick-260524-cia-02 | I | `plugins/km/test.html` export flow | mitigate | 导出逻辑仅使用浏览器 Blob 本地下载，不新增网络请求、不接入课堂保存接口。 |
| T-quick-260524-cia-03 | S | `teacher/helper.aspx` tool guidance | accept | 仅为既有教师帮助页补充静态说明，不新增权限入口或跨角色跳转。 |
</threat_model>

<verification>
- `rg -n "流程图|思维导图|保存到本地|导入|\.km" teacher/helper.aspx css/theme/teacher/helper.css`
- `rg -n "保存到本地|exportData\('json'\)|\.km|Blob|download" plugins/km/test.html`
</verification>

<success_criteria>
- `teacher/helper.aspx` 的静态链接区明确告诉教师：流程图和思维导图都可以先做半成品、保存到本地、再导入课堂内容。
- `plugins/km/test.html` 提供一个真实可用的本地 `.km` 导出按钮。
- 现有思维导图课堂页的服务器保存逻辑和实例上传契约保持不变。
</success_criteria>

<output>
After completion, create `.planning/quick/260524-cia-teacher-helper-aspx/260524-cia-SUMMARY.md`
</output>
