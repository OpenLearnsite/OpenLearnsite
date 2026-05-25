---
phase: quick-260524-d5b
plan: d5b
status: complete
subsystem: lesson-editor-upload-library-video
tags: [quick-task, editor-upload, kindeditor, file-manager, video]
provides:
  - 学案编辑共享上传弹窗支持复用当前课程已上传资源
  - 视频插入课堂内容后默认可见，并保留折叠/展开入口
affects:
  - teacher/editor-upload-modal.js
  - css/theme/teacher/editor-upload-modal.css
tech-stack:
  added: []
  patterns:
    - 复用 KindEditor `filemanagerDialog` 浏览课程资源目录
    - 继续复用 `upload_json.aspx` 作为共享上传入口
    - 原生 `<video>` + 轻量展开/折叠按钮
key-files:
  created:
    - .planning/quick/260524-d5b-lesson-editor-upload-library-video-insert/260524-d5b-SUMMARY.md
  modified:
    - teacher/editor-upload-modal.js
    - css/theme/teacher/editor-upload-modal.css
key-decisions:
  - 不新增新的资源库后端接口，直接复用现有 `file_manager_json.aspx` / `upload_json.aspx`。
  - 把资源复用能力收口在共享 `EditorUploadModal`，让 `missionadd/missionedit/courseedit` 等现有接入页自动获得能力。
  - 不再生成“默认隐藏且没有展开入口”的视频 HTML；默认可见，勾选折叠时也保留清晰的展开按钮。
completed: 2026-05-24
commits:
  - 3671b22c
---

# Phase quick-260524-d5b Plan d5b: 学案上传资源库与视频插入修复

**为学案编辑共享上传弹窗补齐“从上传空间选择”能力，支持在当前课程已上传资源中重新选择图片、视频、文件和思维导图插回编辑器；同时修复视频插入课堂内容后正文区不可见的问题。**

## 本次改动

- 在 `teacher/editor-upload-modal.js` 的文件、图片、Flash、视频、思维导图模式中新增“从上传空间选择”按钮。
- 共享弹窗直接复用当前 KindEditor 实例的 `filemanagerDialog`，浏览课程目录中已有资源；选择后自动回填 URL 和标题，并刷新预览。
- 视频模式新增本地视频上传入口，沿用现有 `upload_json.aspx?dir=flv` 上传 mp4/flv/f4v。
- 重写共享视频 HTML 结构：默认直接显示视频，若勾选“先折叠视频”，插入后仍保留明确的展开/收起按钮和原视频链接，不再出现正文中看不到视频的情况。
- 在 `css/theme/teacher/editor-upload-modal.css` 中补充资源库按钮和视频预览区域样式。

## 验证结果

1. `rg -n "EditorUpload(File|Image|Flash|Video|Freemind)Browse|openFileManager|filemanagerDialog|getFileManagerDir|onBrowseSuccess" teacher/editor-upload-modal.js`
   - 通过：已确认共享弹窗存在资源库浏览入口，并复用 `filemanagerDialog`。
2. `rg -n "EditorUploadVideoUpload|EditorUploadVideoStatus|buildVideoHtml|editor-upload-video-toggle|editor-upload-video-panel" teacher/editor-upload-modal.js css/theme/teacher/editor-upload-modal.css`
   - 通过：已确认视频模式支持上传、资源库选择和可见/可展开结构。
3. `node --check teacher/editor-upload-modal.js`
   - 通过：共享弹窗脚本语法正常。

## Files Created/Modified

- `teacher/editor-upload-modal.js` - 增加上传空间浏览、视频上传入口，并修复视频插入 HTML。
- `css/theme/teacher/editor-upload-modal.css` - 增加资源库按钮与视频展示区域样式。
- `.planning/quick/260524-d5b-lesson-editor-upload-library-video-insert/260524-d5b-SUMMARY.md` - 记录本次 quick task 执行结果。

## Deviations from Plan

None - plan executed exactly as written.

## Known Stubs

- 当前“从上传空间选择”继续依赖 KindEditor 的 file manager，因此只有在页面仍保留 KindEditor 接入对象时才能使用；这与现有共享弹窗的编辑器接入契约保持一致。

## Threat Flags

None.

## Self-check: PASSED

- 已确认共享上传弹窗新增资源复用入口。
- 已确认视频插入结构存在明确可见内容区与展开按钮。
- 已确认提交 `3671b22c` 存在于 git 历史中。
