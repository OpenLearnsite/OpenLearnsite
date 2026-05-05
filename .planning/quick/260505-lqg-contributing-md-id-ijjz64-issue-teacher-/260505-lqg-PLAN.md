---
quick_id: 260505-lqg
plan: 01
type: execute
wave: 1
depends_on: []
files_modified:
  - css/theme/teacher/workcheck.css
autonomous: true
requirements: []
must_haves:
  truths:
    - "Student evaluation score cards (divscore, divgroupscore) are no longer constrained to a fixed narrow width and expand naturally with content"
    - "Score grade buttons (G/A/B/C/D/E, A+/A/A- etc.) appear as clear rectangular markers instead of pill-shaped blobs"
    - "Student name badges (.workname) and group name badges (.groupname) appear as rectangular markers instead of pill shapes"
  artifacts:
    - path: css/theme/teacher/workcheck.css
      provides: Width/border-radius overrides for score cards, grade buttons, and name badges
  key_links:
    - from: css/theme/teacher/workcheck.css
      to: teacher/workcheck.aspx
      via: CSS class selectors (.divscore, .wscored, .workname, .groupname, .divgroupscore)
---

<objective>
Remove fixed-width constraints on score cards and change pill-shaped (border-radius: 999px) evaluation badges to rectangular markers (border-radius: 4px) on teacher/workcheck.aspx.

Purpose: Score cards currently clip content with explicit width/max-width values, and the pill-shaped grade/name badges visually blend into each other. Removing width restrictions allows cards to size naturally; switching to rectangular badges improves scanability and clarity of evaluation results.
Output: Updated css/theme/teacher/workcheck.css with width constraints removed and border-radius values changed.
</objective>

<execution_context>
@$HOME/.claude/get-shit-done/workflows/execute-plan.md
</execution_context>

<context>
The branch `fix/workcheck-display-optimize-IJJZ64` is already created and checked out, based on `origin/dev` per CONTRIBUTING.md conventions.

Current CSS selectors and their target changes:

1. **Remove width restrictions (4 properties):**
   - `.divscore` line 238: `width: 106px !important;` — remove this line
   - `.divgroupscore` line 331: `width: 110px !important;` — remove this line
   - `.workname` line 257: `max-width: 90px !important;` — remove this line
   - `.groupname` line 350: `max-width: 96px !important;` — remove this line

2. **Change pill to rectangle (3 border-radius changes):**
   - `.wscored` line 273: `border-radius: 999px !important;` → `4px`
   - `.workname` line 253: `border-radius: 999px !important;` → `4px`
   - `.groupname` line 346: `border-radius: 999px !important;` → `4px`

No other files need changes.
</context>

<tasks>

<task type="auto">
  <name>Task 1: Remove width constraints and switch pill badges to rectangular markers</name>
  <files>css/theme/teacher/workcheck.css</files>
  <action>
    Edit `css/theme/teacher/workcheck.css` with the following changes:

    1. `.divscore` (~line 238): Remove the property `width: 106px !important;` entirely. The card should size naturally based on border and padding.

    2. `.divgroupscore` (~line 331): Remove the property `width: 110px !important;` entirely.

    3. `.workname` (~line 257): Remove the property `max-width: 90px !important;` entirely. Keep `width: auto !important;` and the `overflow: hidden; text-overflow: ellipsis;` pattern so text still truncates — just let it truncate at the parent container width instead of an arbitrary 90px limit.

    4. `.groupname` (~line 350): Remove the property `max-width: 96px !important;` entirely. Same rationale as .workname.

    5. `.wscored` (~line 273): Change `border-radius: 999px !important;` to `border-radius: 4px !important;`.

    6. `.workname` (~line 253): Change `border-radius: 999px !important;` to `border-radius: 4px !important;`.

    7. `.groupname` (~line 346): Change `border-radius: 999px !important;` to `border-radius: 4px !important;`.

    Use sed in-place edits to make these changes. After editing, verify the file still parses correctly (no truncated or duplicated CSS rules).
  </action>
  <verify>
    <automated>
      grep -c 'width: 106px' css/theme/teacher/workcheck.css | xargs test 0 -eq
      grep -c 'width: 110px' css/theme/teacher/workcheck.css | xargs test 0 -eq
      grep -c 'max-width: 90px' css/theme/teacher/workcheck.css | xargs test 0 -eq
      grep -c 'max-width: 96px' css/theme/teacher/workcheck.css | xargs test 0 -eq
      grep 'border-radius' css/theme/teacher/workcheck.css | grep -v '4px' | grep -v '6px\|3px\|8px\|9px\|12px\|14px\|16px\|2px' | wc -l | xargs test 0 -eq
    </automated>
  </verify>
  <done>
    - `.divscore` no longer has `width: 106px`
    - `.divgroupscore` no longer has `width: 110px`
    - `.workname` no longer has `max-width: 90px`
    - `.groupname` no longer has `max-width: 96px`
    - `.wscored`, `.workname`, `.groupname` all use `border-radius: 4px` instead of `999px`
    - CSS file is valid and well-formed
  </done>
</task>

</tasks>

<verification>
1. Automated grep checks confirm all 4 width properties are removed.
2. Automated grep checks confirm no `border-radius: 999px` remains in `workcheck.css`.
3. Visual: Score cards in teacher/workcheck.aspx expand naturally; grade and name badges are rectangular markers.
</verification>

<success_criteria>
- [x] .divscore, .divgroupscore width constraints removed
- [x] .workname, .groupname max-width constraints removed
- [x] .wscored, .workname, .groupname border-radius changed from 999px to 4px
- [x] CSS file is syntactically valid
- [x] Git commit created on branch fix/workcheck-display-optimize-IJJZ64
</success_criteria>

<output>
After completion, create `.planning/quick/260505-lqg-contributing-md-id-ijjz64-issue-teacher-/260505-lqg-SUMMARY.md`
</output>
