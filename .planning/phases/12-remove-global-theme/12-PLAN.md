# Execution Plan: Phase 12 (Remove global theme and implement on-demand CSS loading)

## 1. Move CSS Files Out of Theme Directories
To prevent ASP.NET from automatically injecting all CSS files, we will move them out of the `App_Themes` directories while retaining the `.skin` files.
- Create directories: `css/theme/student` and `css/theme/teacher` (if not exist).
- Move all `*.css` files from `App_Themes/Student/` to `css/theme/student/`.
- Move all `*.css` files from `App_Themes/Teacher/` to `css/theme/teacher/`.
- Leave `.skin` files, images, and other assets in the original `App_Themes` directories so ASP.NET's `StylesheetTheme` can continue applying control skins.

## 2. Update Master Pages (Base CSS & HeadContent Placeholder)
We need to explicitly inject the core shared stylesheets and ensure child pages have a place to inject their own styles.
- **Student Master Pages** (`student/Scm.master`, `student/Stud.master`, `profile/Pf.master`):
  - Add explicit links to the base CSS: `<link href="<%= ResolveUrl("~/css/theme/student/StyleSheet.css") %>" rel="stylesheet" />`.
  - Ensure a `<asp:ContentPlaceHolder ID="HeadContent" runat="server" />` (or equivalent, e.g., `id="head"`) is present in the `<head>` tag.
- **Teacher/Manager Master Pages** (`teacher/Teach.master`, `manager/Manage.master`):
  - Add explicit links to the base CSS: `<link href="<%= ResolveUrl("~/css/theme/teacher/StyleSheet.css") %>" rel="stylesheet" />`.
  - Ensure the existing `<asp:ContentPlaceHolder id="head" runat="server">` or similar is available.

## 3. Inject Page-Specific CSS into Child Pages
For each page that previously relied on auto-injected CSS, explicitly link its corresponding CSS file.
- **Process**: Scan `.aspx` files and inject the respective `<link>` inside their `<asp:Content>` block that targets the `<head>` placeholder.
  - Example: `student/showmission.aspx` should explicitly link `showmission.css`.
  - Example: `teacher/courseedit.aspx` should explicitly link `courseedit.css`.
- Pages without a master page should include the `<link>` directly in their `<head>` tag.

## 4. Testing and Verification
- Run the unit tests (`./run_tests.sh --no-e2e`) to ensure no syntax errors were introduced.
- Verify through browser testing that:
  1. The pages render correctly with the styles.
  2. The page `<head>` no longer contains a massive list of auto-injected `<link>` tags.
  3. The `SkinID` properties on `<asp:GridView>` or other ASP.NET controls still apply correctly.
  4. Specifically verify `student/showmission.aspx` to confirm that the CSS collision issue is fixed.
