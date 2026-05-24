---
status: complete
updated: 2026-05-24
issue: IJPFJ9
---

Fixed the Python drawing/distributed student layout reported in Gitee issue
IJPFJ9.

Changes:

- Updated `code/idleturtle.css` so `student/turtleidle.aspx` uses a responsive
  grid instead of a fixed-width flex row.
- Removed the fixed-position drawing canvas from the layout path and placed it
  inside the right panel, so it no longer overlaps or pushes the center editor
  off screen.
- Reduced the left description area's hard minimum width and gave the center
  editor a stable flexible column.
- Added responsive rules that keep the center editor usable at narrower widths
  by moving the drawing panel below the editor row.
- Added a resize hook in `js/turtleidle.js` so the active Ace input cell resizes
  after layout changes.
- Added `Tests/unit/turtleidle-layout-browser-check.mjs` to verify the layout
  constraints in Chromium.

Verification:

- `node --check js/turtleidle.js` passed.
- `npm run test:unit` passed.
- `node Tests/unit/turtleidle-layout-browser-check.mjs` passed with approved
  elevated Chromium permissions.
