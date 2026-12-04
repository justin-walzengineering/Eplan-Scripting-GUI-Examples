# 09 - Page list with search, sort and CSV export

**Level:** Advanced  **File:** [PageList.cs](PageList.cs)  **Status:** Run in Eplan 2026 and 2027

*Read-only: this example never changes your project.*

![The page list, filtered to cable overview pages](screenshot.png)

## What it does

Lists every page of the open project (name, description and page type) in a table. Type words in the search box to narrow the list, click a column heading to sort (click again to reverse), and press **Save as CSV...** to write the pages that are currently shown to a file that Excel opens directly.

## What you will learn

- **Reflection**: how a script reaches Eplan's data model (`Project`, `Page`) when it cannot name those types directly (see the box below)
- Filtering a table by **several words** at once
- A `ListView` with **sortable columns**
- Writing a **CSV** file correctly: quoting cells that contain a delimiter, a quote or a line break
- Wrapping every risky read, so one odd page cannot stop the whole list

## Why reflection?

Eplan's script compiler does not reference the data model assemblies, so a script cannot write `Page` or `Project` as a type name. The data model is still loaded inside Eplan, though. The helper class at the end of the file finds the types by their text names and reads their members by name while the script runs. You can copy that helper into your own scripts.

## How to run it

1. Open a project in Eplan.
2. Copy `PageList.cs` to a folder on your computer.
3. Go to File > Extras > Interfaces, choose **Run** (under Scripts), and select the file.

New to scripts? See [How to run a script](../../docs/running-scripts.md).

## Good to know

- **Dark mode:** the window follows Eplan's color scheme. In a dark Eplan it turns dark, and in a light one it keeps the normal Windows look. The code for this is the `PageListSkin` class at the end of the script; example 04 explains the idea.
- Page names and descriptions are read through the data model. A page with an empty description shows an empty cell.
- A project with thousands of pages can take a few seconds to load.
- This is the example **most likely to need a small adjustment** after the first run in Eplan, because it depends on member names found by reflection. If you see an error, please report the exact message.

## Compatibility

| Eplan version | Compiles | Run in Eplan |
|---------------|----------|--------------|
| 2026.0.3 | Yes | Yes (129 pages listed, search, CSV saved, column sorting) |
| 2027.0.3 | Yes | Yes (run 2026-11-17 on a copy of a demo project: 128 pages listed, search; dark color scheme followed) |

Checked in Eplan 2026 on a copy of a demo project: all 129 pages were listed with name, description and page type, searching narrowed the list, and Save as CSV wrote the shown rows to a file. Sorting was also run in Eplan 2026 on the same copy: clicking the Page, Description and Type headings reordered the 129 rows each time, and clicking a heading a second time reversed the order. The count stayed at 129. Only the order of the rows was looked at; the CSV was not saved again after sorting. During testing, two issues were found and fixed: Eplan failed to lock the project until the selection service's LockSelectionByDefault was set to false, and reading the page description by name hit an 'ambiguous match' because Eplan declares that property more than once, so the helper now scans the property list itself. The CSV uses semicolons between columns.

The member names used (`Project.Pages`, `Page.Name`, `Page.PageTypeName`, `PAGE_NOMINATIOMN`) were checked against the installed 2026 assemblies. The reflection helper was tested outside Eplan against stand-in objects.

Run again in Eplan 2026 on 2026-12-04 after the windows were restyled: the window followed Eplan's dark color scheme, listed all 126 pages of the demo copy, and sorted by type when that heading was clicked.

## Ideas to extend

- Add structure columns (higher-level function, location).
- Double-click a row to jump to that page in Eplan.
- Export to Excel with columns for revision and date.
