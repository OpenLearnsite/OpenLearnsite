# Phase 12: Remove global theme and implement on-demand CSS loading

## Context & Decisions
The system currently uses ASP.NET `StylesheetTheme` globally, which automatically injects all CSS files present in the `App_Themes/{ThemeName}` directory into the pages. This causes severe CSS cross-pollution and styling conflicts (e.g., in `student/showmission.aspx`). The goal of this phase is to stop this global injection and move to an explicit, on-demand CSS loading strategy.

### Implementation Decisions (from discussion)

1. **`.skin` 控件样式的处理策略**: **1-A (保留 Theme，移出 CSS)**
   - Move all `.css` files out of `App_Themes/{ThemeName}/` into a dedicated directory (e.g. `css/theme/`).
   - Retain the `StylesheetTheme="..."` attribute in the `@Page` directives (or web.config). By removing CSS files from the theme directory, ASP.NET will stop injecting CSS automatically, but `.skin` controls will continue to work normally without requiring massive rewrites of legacy controls.

2. **共享基础 CSS（Base CSS）的挂载位置**: **2-A (统一在母版页手动引入)**
   - In master pages (e.g., `student/Scm.master`, `teacher/Teach.master`, `manager/Manage.master`), explicitly add `<link>` tags in the `<head>` section for core shared CSS (such as reset, layout, and shared component styles) that were previously auto-injected.

3. **子页面私有 CSS 的按需挂载方式**: **3-A (新增 HeadContent PlaceHolder)**
   - Modify existing `.master` pages to include a new `<asp:ContentPlaceHolder ID="HeadContent" runat="server" />` within the `<head>` tag.
   - Update individual child pages (like `showmission.aspx`) to inject their specific, page-level CSS using this new placeholder, ensuring styles are loaded correctly and explicitly where needed.

## Success Criteria
- Global CSS pollution is eliminated.
- CSS files are explicitly loaded via `<link>` tags.
- ASP.NET `.skin` control styling continues to work.
- Existing pages render correctly after the migration.
