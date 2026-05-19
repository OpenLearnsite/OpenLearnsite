---
phase: quick-260519-ukl
plan: ukl
subsystem: ui
tags: [webforms, css, master-pages, shadcn, design-tokens]
requires:
  - phase: 12-remove-global-theme
    provides: explicit css loading contract and shell-preservation rules
provides:
  - remaining master shell baseline integration for manager, student dashboard, profile, and preview
  - shared shell tokens extended for manager and lightweight student shells
affects: [manager-shell, student-shell, profile-shell, preview-shell, phase-12-ui-spec]
tech-stack:
  added: []
  patterns: [explicit master-page baseline loading, shell-scoped token consumption, design-source-only preset translation]
key-files:
  created: []
  modified: [css/theme/shared/shadcn-b38ovusq4-baseline.css, manager/Manage.master, student/Stud.master, profile/Pf.master, lessons/prescm.master]
key-decisions:
  - "Keep the baseline extension shell-scoped and avoid any global reset or page-specific selector drift."
  - "Use lightweight wrapper classes for profile and preview shells instead of redesigning their internal layout."
patterns-established:
  - "Pattern: remaining master pages load the shared baseline CSS explicitly before HeadContent."
  - "Pattern: shell chrome colors, borders, radii, and focus states consume shared `--ui-*` and `--shell-*` tokens."
requirements-completed: [QUICK-260519-UKL-SHELL-BASELINE]
duration: 4min
completed: 2026-05-19
---

# Phase quick-260519-ukl Plan ukl: baseline master shell summary

**b38oVUSQ4 baseline now covers the remaining manager, student dashboard, profile, and lesson preview master shells through explicit token-backed wiring**

## Performance

- **Duration:** 4 min
- **Started:** 2026-05-19T14:04:22Z
- **Completed:** 2026-05-19T14:08:51Z
- **Tasks:** 2
- **Files modified:** 5

## Accomplishments

- Extended the shared baseline token file for manager and lightweight student shells.
- Added explicit baseline CSS links to the four remaining master shells.
- Tokenized manager and student dashboard shell chrome while keeping profile and preview shells minimal.

## Task Commits

Each task was committed atomically:

1. **Task 1: 为剩余 shells 补齐最小 baseline token 覆盖面** - `7ece7811` (feat)
2. **Task 2: 把 baseline 显式接入剩余 4 个 master shells** - `15105a6e` (feat)

## Files Created/Modified

- `css/theme/shared/shadcn-b38ovusq4-baseline.css` - Extends shared shell tokens for manager, profile, and preview contexts.
- `manager/Manage.master` - Loads the baseline CSS and maps manager header, sidebar, cards, and logout chrome to shared tokens.
- `student/Stud.master` - Loads the baseline CSS and maps dashboard topbar and content card surfaces to shared tokens.
- `profile/Pf.master` - Adds explicit baseline wiring and a lightweight profile shell wrapper.
- `lessons/prescm.master` - Adds explicit baseline wiring and token-backed preview shell surfaces.

## Decisions Made

- Kept the baseline extension inside shared shell tokens only, matching the Phase 12 no-reset and no page-specific selector contract.
- Left `Pf.master` and `prescm.master` as thin shell wrappers so existing content placeholders, scripts, and navigation behavior stay unchanged.

## Deviations from Plan

None - plan executed exactly as written.

## Issues Encountered

None.

## User Setup Required

None - no external service configuration required.

## Next Phase Readiness

- All targeted master shells now consume the same shared baseline token source.
- Future shell or page cleanup can continue replacing hard-coded chrome values without reintroducing implicit theme coupling.
