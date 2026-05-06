---
id: 260504-vhb
type: quick
branch: fix/student-program-online-toggle-IJKUQE
base: origin/dev
autonomous: true
files_modified:
  - student/program.aspx
  - student/program.aspx.cs
issue: IJKUQE
---

# Fix: student/program.aspx missing online activities toggle for teacher-simulated student

## Objective

Restore the "开关指令" toggle button (`BtnBegin`) on `student/program.aspx` that is only visible when a teacher impersonates a student. The button controls the "开启线上活动" (Rscratch) setting for the current grade/class. It was lost during the CSS redesign due to two independent defects:

1. **Code-behind logic bug**: `ShowIpWorkDone()` sets `BtnBegin.Visible = false` in ALL branches, including the teacher-simulation branch where it should be `true`.
2. **Missing CSS link**: `css/theme/student/program.css` (297 lines with button, layout, and skin-override styles) is never loaded by the page. Other student pages (e.g., `showmission.aspx`, `htmleditor.aspx`) link their own CSS but `program.aspx` does not.

## Investigation Findings

**Current state of `BtnBegin`:**
- Markup: Present with `Visible="False"`, `Text="开关指令"`, `CssClass="prog-btn-secondary"`, `SkinID="buttonSkinPink"`
- Code-behind (`ShowIpWorkDone()` line 116-126): `BtnBegin.Visible = false` in BOTH `if/else` branches -- always hidden
- Purpose: Toggles `Room.Rscratch` for the teacher's grade/class (controls whether students can start activities)
- Teacher simulation check: `Snum.StartsWith("s") && cook.Sid < 0` -- matched when teacher uses "模拟学生" from `teacher/start.aspx` (line 804 sets negative Sid in cookies)

**CSS file `css/theme/student/program.css`:**
- Contains full styling for `.prog-btn-secondary`, `.prog-btn-danger`, `.prog-grid`, `.prog-card`, `.prog-sidebar`, etc.
- Includes `!important` overrides to beat ASP.NET SkinID inline styles (line 243-296)
- NOT referenced from `student/program.aspx` or any other file (confirmed via grep across entire project)
- Contrast: `student/showmission.aspx` links its CSS as `<link rel="stylesheet" type="text/css" href="../css/theme/student/showmission.css" />` (line 9)

## Tasks

### Task 1: Fix code-behind -- show BtnBegin for teacher-simulated students

**Files:** `student/program.aspx.cs`

**Action:**
In `ShowIpWorkDone()`, change the teacher-simulation branch (`Snum.StartsWith("s") && cook.Sid < 0`) so `BtnBegin.Visible = true` instead of `false`. Also set the initial `Labelscratch.Text` based on the current `Rscratch` state so the teacher sees the toggle status immediately without needing to click first.

Specifically:
- Change `BtnBegin.Visible = false;` to `BtnBegin.Visible = true;` inside the `if (Snum.StartsWith("s") && cook.Sid < 0)` block
- Add logic to check `Rscratch` state on page load and set `Labelscratch.Text` accordingly:
  - Query `IsRscratch(Qgrade, Qclass)` via `LearnSite.BLL.Room`
  - If true set `Labelscratch.Text = "编程已开始!";` else `Labelscratch.Text = "编程未开始!";`

Do NOT change the normal-student (`else`) branch -- it correctly hides the button.

**Verify:**
```bash
grep -n 'BtnBegin.Visible' student/program.aspx.cs
# Should show: first occurrence = true (teacher branch), second = false (else branch)
```

**Done:**
- Teacher-simulated student sees the "开关指令" button on `student/program.aspx`
- Normal student does NOT see the button
- Initial label shows the current Rscratch state (编程已开始/编程未开始)
- Buttons retain their ASP.NET SkinID-styled appearance (CSS is fixed in Task 2)

### Task 2: Add missing CSS link for program.css

**Files:** `student/program.aspx`

**Action:**
Add the missing CSS link reference after the existing `kindeditor` CSS link (line 7). Consistent with how other student pages link their page-specific CSS.

Insert right after this line:
```asp
<link href="../kindeditor/themes/me/me.css" rel="stylesheet" type="text/css" />
```
Add:
```asp
<link href="../css/theme/student/program.css" rel="stylesheet" type="text/css" />
```

The CSS file `css/theme/student/program.css` exists and contains:
- Base layout rules for `.prog-grid`, `.prog-card`, `.prog-sidebar`, etc.
- Button styling for `.prog-btn`, `.prog-btn-secondary`, `.prog-btn-danger`, `.prog-btn-outline`
- `!important` overrides to beat ASP.NET `SkinID="buttonSkinPink"` inline styles (lines 243-296)
- `.prog-info-label` styling for the `Labelscratch` text

Do NOT add this to a `<asp:Content ID="..." ContentPlaceHolderID="HeadContent" ...>` block -- the page does not use that placeholder from the master page. Place it directly in the page body where inline `<link>` tags are valid (consistent with other student pages).

**Verify:**
```bash
grep -n 'program.css' student/program.aspx
# Should show the new link tag
```

**Done:**
- `student/program.aspx` loads `css/theme/student/program.css` at runtime
- Toggle button and all sidebar elements use the correct modern styling (not raw skin defaults)
- Consistent with how `student/showmission.aspx` (line 9) and other student pages load their CSS

## Verification

1. Code-behind: `BtnBegin.Visible = true` only in teacher-simulation branch
2. CSS: `program.css` linked in page markup
3. Visual: Teacher-simulated student sees styled toggle button in sidebar with correct `.prog-btn-secondary` appearance
4. Visual: Normal student does not see the toggle button
5. Clicking the toggle toggles Rscratch state and label text updates ("编程已开始!" / "编程未开始!")

## Commit Message

```
fix(student): 修复 program.aspx 教师模拟学生时开关指令按钮未显示 (#IJKUQE)
```
