---
status: complete
updated: 2026-05-24
---

Implemented the shared editor upload modal changes needed for upload-space reuse:

- Added an in-modal upload-space browser backed by
  `kindeditor/aspnet/file_manager_json.aspx`.
- Let teachers choose existing uploaded files, images, videos, Flash files, and
  FreeMind files from the current course space.
- Mapped video uploads from modal mode `video` to backend directory `flv`.
- Allowed relative uploaded video URLs such as `../store/{cid}/demo.mp4` to
  preview and insert as playable `<video>` content.
- Added video display styles for teacher rendered content and the student
  course content page.
- Added unit coverage for upload-space URL building, video directory mapping,
  selecting an uploaded image, selecting an uploaded video, and hiding stale
  upload-space results when switching insertion types.
- Added a browser-level Playwright check for the real modal script that opens
  upload space, selects an existing video, inserts playable `<video>` HTML,
  selects an existing image, and inserts `<img>` HTML.

Verification:

- `node --check teacher/editor-upload-modal.js` passed.
- `node --check js/missionedit.js` passed.
- `npx vitest run Tests/unit/editor-upload-modal.test.js Tests/unit/missionedit-import.test.js Tests/unit/courseedit-sync.test.js` passed.
- `npm run test:unit` passed.
- `node Tests/unit/editor-upload-modal-browser-check.mjs` passed after running
  Chromium with approved elevated sandbox permissions.
- `git diff --check` passed.
