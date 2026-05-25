---
status: in-progress
created: 2026-05-24
---

让教师学案编辑器的上传 modal 能直接浏览当前学案上传空间，选择已上传的图片、视频和文件后重新插入内容；修正视频上传与插入路径，使本地上传的视频也能作为课堂内容中的可播放片段插入。

## Scope

- Extend the shared `EditorUploadModal` with an in-modal upload-space browser backed by the existing KindEditor file manager JSON endpoint.
- Keep the existing KindEditor filemanager path available only as a compatibility fallback.
- Fix the video upload directory mapping from modal mode `video` to backend directory `flv`.
- Allow uploaded relative course URLs, not only absolute `http(s)` URLs, to preview and insert as videos.
- Verify with targeted static checks or available tests.
