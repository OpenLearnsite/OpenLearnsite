---
phase: quick-260519-uyo
plan: uyo
type: execute
wave: 1
depends_on: []
files_modified:
  - js/lesson-modal.js
  - teacher/Teach.master
  - teacher/teachermanage.aspx
autonomous: true
requirements:
  - QUICK-260519-UYO-OPENLESSONMODAL
must_haves:
  truths:
    - "教师页点击调用 `openLessonModal(...)` 的入口时不再抛出 `ReferenceError`。"
    - "`teacher/course.aspx`、`teacher/works.aspx` 以及其他复用 `Teach.master` 的教师页都能拿到同一份 modal helper。"
    - "`openLessonModal` / `notifyLessonModalSuccess` 只保留一份共享实现，不再由 `teachermanage.aspx` 私有内联定义。"
  artifacts:
    - path: "js/lesson-modal.js"
      provides: "教师页共享的 lesson modal helper"
    - path: "teacher/Teach.master"
      provides: "TinyBox 资源与共享 helper 的全局接线"
    - path: "teacher/teachermanage.aspx"
      provides: "移除页面私有 helper，改为消费共享实现"
  key_links:
    - from: "js/course.js, js/works.js, js/student.js"
      to: "js/lesson-modal.js"
      via: "global window.openLessonModal"
      pattern: "openLessonModal"
    - from: "teacher/Teach.master"
      to: "js/lesson-modal.js"
      via: "shared <script> include"
      pattern: "lesson-modal\.js"
    - from: "teacher/Teach.master"
      to: "js/tinybox.js"
      via: "shared TinyBox dependency include"
      pattern: "tinybox\.js"
---

<objective>
把当前只存在于 `teacher/teachermanage.aspx` 的 `openLessonModal(...)`
提取成教师母版可复用的共享 helper，修复 `teacher/course.aspx`
点击“探讨”时报 `Uncaught ReferenceError`，并顺带覆盖 `js/works.js`
与 `js/student.js` 的同类调用。

Purpose: 用一次共享接线解决所有 `Teach.master` 教师页缺失 helper 的问题，
避免继续在单页内联复制 modal 逻辑。
Output: 1 个共享 JS helper、`Teach.master` 中的全局资源接线、
`teachermanage.aspx` 中移除重复实现。
</objective>

<execution_context>
@/home/wuxf/.config/opencode/get-shit-done/workflows/execute-plan.md
@/home/wuxf/.config/opencode/get-shit-done/templates/summary.md
</execution_context>

<context>
@.planning/STATE.md
@teacher/Teach.master
@teacher/teachermanage.aspx
@teacher/course.aspx
@teacher/course.aspx.cs
@js/course.js
@js/works.js
@js/student.js

<interfaces>
现有调用点：

From `js/course.js`:
```javascript
function tshow(c) {
    var urlat = "../lessons/thinkshow.aspx?cid=" + c;
    openLessonModal(urlat, "课后思考", 560);
}
```

From `js/works.js`:
```javascript
function package() {
    var urlpg = "../teacher/workpackage.aspx";
    openLessonModal(urlpg, "作品打包", 300);
}
```

From `js/student.js`:
```javascript
openLessonModal(urlat, "学生详情", 700);
openLessonModal(urlad, "添加学生", 700);
```

当前唯一实现（需抽共享）：

From `teacher/teachermanage.aspx`:
```javascript
window.openLessonModal = function (url, title, width, height) {
    if (typeof TINY === 'undefined' || !TINY.box) {
        window.location.href = url;
        return;
    }

    TINY.box.show({
        iframe: url,
        boxid: 'frameless',
        width: width || 700,
        height: height || 520,
        fixed: false,
        maskopacity: 60,
        close: true
    });
};
```
</interfaces>
</context>

<tasks>

<task type="auto">
  <name>Task 1: 提取教师页共享 lesson modal helper</name>
  <files>js/lesson-modal.js, teacher/Teach.master</files>
  <action>新建 `js/lesson-modal.js`，把 `openLessonModal` 与 `notifyLessonModalSuccess` 从 `teacher/teachermanage.aspx` 原样收口为 `window` 级共享 helper；保留现有 TinyBox 行为与 `TINY` 缺失时回退到 `window.location.href` 的兜底逻辑，避免任何教师页再次因 helper 未定义而崩溃。然后在 `teacher/Teach.master` 的 `<head>` 中统一接入 `../js/tinybox.css`、`../js/tinybox.js` 与新的 `lesson-modal.js`，位置放在页面 `ContentPlaceHolder head` 可复用的共享资源区，确保 `teacher/course.aspx`、`teacher/works.aspx`、`teacher/teachermanage.aspx` 等所有继承该母版的页面都能在自身脚本执行前拿到 helper。不要对 `js/course.js`、`js/works.js`、`js/student.js` 做 page-by-page 改写，因为目标是共享修复而不是重复补丁。</action>
  <verify>
    <automated>rg -n "window\.openLessonModal|window\.notifyLessonModalSuccess|TINY\.box\.show|window\.location\.href = url" js/lesson-modal.js && rg -n "tinybox\.css|tinybox\.js|lesson-modal\.js" teacher/Teach.master</automated>
  </verify>
  <done>共享 helper 文件存在且包含完整 modal/refresh 契约；`Teach.master` 已统一加载 TinyBox 依赖与 helper，继承该母版的教师页不再依赖页面私有定义。</done>
</task>

<task type="auto">
  <name>Task 2: 移除 teachermanage 页面内重复实现并固定共享来源</name>
  <files>teacher/teachermanage.aspx</files>
  <action>删除 `teacher/teachermanage.aspx` 中重复定义的 `window.openLessonModal` 与 `window.notifyLessonModalSuccess` 代码，只保留该页自己的 roster 面板折叠脚本，确保该页同样改为消费 `Teach.master` 提供的共享 helper。保留页面现有 `toggleStudentPanel` 行为、TinyBox 使用语义和所有管理页交互不变，避免出现“母版一份 + 页面一份”双实现继续漂移。</action>
  <verify>
    <automated>rg -n "openLessonModal|notifyLessonModalSuccess" teacher/teachermanage.aspx teacher/Teach.master js/lesson-modal.js && ! rg -n "window\.openLessonModal|window\.notifyLessonModalSuccess" teacher/teachermanage.aspx</automated>
  </verify>
  <done>`teachermanage.aspx` 不再持有 helper 定义；仓库中共享 helper 的唯一实现落在 `js/lesson-modal.js`，页面只保留自身业务脚本。</done>
</task>

</tasks>

<threat_model>
## Trust Boundaries

| Boundary | Description |
|----------|-------------|
| teacher master shared assets → all teacher pages | 共享脚本一旦接线错误，会同时影响多个教师页的弹窗入口 |
| global modal helper → page-local onclick callers | 全局函数名是多个旧脚本共同依赖的契约，改坏会造成批量运行时错误 |

## STRIDE Threat Register

| Threat ID | Category | Component | Disposition | Mitigation Plan |
|-----------|----------|-----------|-------------|-----------------|
| T-quick-260519-uyo-01 | D | `js/course.js` / `js/works.js` / `js/student.js` callers | mitigate | 通过 `Teach.master` 全局预加载 `lesson-modal.js`，并保留 `TINY` 缺失时的导航兜底，避免再次出现 helper 未定义导致页面操作中断 |
| T-quick-260519-uyo-02 | T | `teacher/teachermanage.aspx` | mitigate | 删除页面私有 helper 定义，确保仓库只保留一份共享实现，防止后续单页改动篡改全局弹窗契约 |
| T-quick-260519-uyo-03 | R | modal navigation behavior | accept | 本修复不引入新输入源或权限边界，剩余风险主要是旧页面视觉/弹窗体验差异，执行时以源码验证和目标页面手测兜底 |
</threat_model>

<verification>
- `rg -n "openLessonModal" js/course.js js/works.js js/student.js js/lesson-modal.js` 应显示调用点仍在，且定义已迁到共享文件。
- `rg -n "tinybox\.css|tinybox\.js|lesson-modal\.js" teacher/Teach.master` 应确认教师母版统一加载依赖。
- `rg -n "window\.openLessonModal|window\.notifyLessonModalSuccess" teacher/teachermanage.aspx` 应无命中。</verification>

<success_criteria>
- `teacher/course.aspx` 所在教师壳层拥有可用的 `openLessonModal(...)`，点击“探讨”不再因函数缺失报错。
- `js/works.js` 与 `js/student.js` 的同类调用自动复用同一份 helper，无需单页补丁。
- `teachermanage.aspx` 的页面内重复实现被移除，后续 modal 逻辑只维护一处。</success_criteria>

<output>
After completion, create `.planning/quick/260519-uyo-uncaught-referenceerror-openlessonmodal-/260519-uyo-SUMMARY.md`
</output>
