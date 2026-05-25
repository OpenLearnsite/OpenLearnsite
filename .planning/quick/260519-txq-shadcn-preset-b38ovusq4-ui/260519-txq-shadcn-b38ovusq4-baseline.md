# `b38oVUSQ4` Web Forms baseline bridge

This quick task treats shadcn preset `b38oVUSQ4` as a design-source for the
existing ASP.NET Web Forms shells. It does **not** turn this repository into a
shadcn project.

## Decode summary

Command used:

`npx --yes shadcn@latest preset decode b38oVUSQ4 --json`

Decoded values:

| Key | Value |
|-----|-------|
| code | `b38oVUSQ4` |
| style | `mira` |
| theme | `sky` |
| baseColor | `mist` |
| chartColor | `indigo` |
| font | `inter` |
| fontHeading | `inherit` |
| menuColor | `default` |
| menuAccent | `subtle` |
| radius | `default` |
| iconLibrary | `lucide` |

## Brownfield translation contract

This repository has no `components.json`, no shadcn runtime, and no registry
component source. The preset is used only as a visual source for shared CSS
tokens in `css/theme/shared/shadcn-b38ovusq4-baseline.css`.

## Token mapping

| Preset cue | Web Forms baseline token | Mapping note |
|------------|--------------------------|--------------|
| `theme: sky` + `menuAccent: subtle` | `--ui-primary`, `--ui-ring`, `--shell-nav-active-bg` | Use blue accent for active/focus semantics without changing legacy IA |
| `baseColor: mist` | `--ui-background`, `--ui-surface`, `--ui-surface-muted`, `--ui-border` | Translate to soft slate/white surfaces already consistent with Phase 12 |
| `radius: default` | `--ui-radius-sm/md/lg` | Keep moderate rounded shells rather than introducing pill-heavy UI |
| `style: mira` | `--ui-shadow-sm/md`, `--shell-card-shadow` | Favor clean soft shadows over heavy elevation |
| `font: inter` | no runtime font import | Keep Phase 12 system sans stack; treat Inter as proportion guidance only |
| `iconLibrary: lucide` | existing inline SVG / image icons | Preserve current icon delivery and align stroke/color semantics only |

## Direct adoptions vs semantic remaps

### Directly adopted

- Cool sky/indigo accent family for active and focus states.
- Moderate radius scale for cards and navigation items.
- Light neutral surfaces for page and card backgrounds.
- Soft shadow language for shell chrome.

### Semantically remapped for brownfield shells

- The existing dark header gradient remains in place because Phase 12 requires
  shell preservation. It is exposed as `--shell-header-gradient` rather than
  replaced by a flat preset background.
- Existing system font stack remains the runtime font contract. No webfont
  import is added.
- Existing ASP.NET menu and master-page markup remain unchanged except for
  explicit baseline CSS loading and shell classes.

## Alignment with Phase 12

- Explicit CSS ownership stays intact.
- No global reset is introduced in the baseline CSS.
- No page-level feature CSS is migrated in this quick task.
- Teacher and Student master shells consume the same baseline source first,
  then keep their local CSS/details on top.
