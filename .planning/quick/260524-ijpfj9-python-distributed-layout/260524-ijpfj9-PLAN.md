---
status: in-progress
created: 2026-05-24
issue: IJPFJ9
---

Fix Gitee issue IJPFJ9: in the student Python drawing/distributed page
`student/turtleidle.aspx`, the center coding area is incomplete when the
teacher selects the distributed mode for a Python programming activity.

## Scope

- Keep the existing WebForms page and Skulpt/Ace runtime.
- Fix the three-column layout so the description, code editor, and drawing
  canvas fit normal classroom screen widths.
- Avoid reverting or disturbing the existing upload-space work in the same
  working tree.
- Verify the CSS/JS statically and with a lightweight browser layout check.
