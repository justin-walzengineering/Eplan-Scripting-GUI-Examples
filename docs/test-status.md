# Test status

Every example has been run in Eplan Electric P8 2026 (2026.0.3) and in Eplan Electric P8 2027 (2027.0.3), mostly on a copy of a demo project. For two examples, some options or cases have not been tried yet. This page lists them in one place so you can see what was checked and what is still open.

"Partly tested" means exactly what the example's README says was run. Nothing here is a claim that the open cases fail; they have not been tried.

Each README has a Compatibility section with the full details.

## What is still open

| # | Example | Checked in Eplan 2026 | Not tried yet | Kind of test |
|---|---------|-----------------------|---------------|--------------|
| 06 | [Remember size and position](../examples/06-remember-window/) | Saved and restored position and size, off-screen fallback, maximized, monitors on the right and left, Forget then Close (run 2026-11-07) | A monitor that is actually unplugged | Only changes the demo's own entry in the Windows registry |
| 19 | [Renumber helper](../examples/19-renumber-helper/) | Pages, cables and devices changed as expected (runs 2026-11-07 and 2026-12-04); connections now go through the service behind Connections > Number with the project's scheme (one wrong number fixed with no other change, then the window on all 762, 2026-12-04); terminals now go through Eplan's terminal numbering service and changed as expected for a strip selected in the navigator, one terminal selected on a page and nothing selected (2026-12-04) | Connections selected in the navigator; devices with only tags that contain a ? | Writes to a copy |

## Fully run examples

01, 02, 03, 04, 05, 07, 08, 09, 10, 11, 12, 13, 14, 15, 16, 17, 18, 20, 21, 22, 23, 24, 25 and 26 have no open cases listed. Example 18 was run with a CSV export of a device list that had four entries, and example 24 imported a CSV in that layout, with the new rows showing in a second export (both 2026-11-07).


## Eplan 2027 (run 2026-11-17)

All examples were started from the ribbon tab of example 29 in Eplan 2027.0.3 (Update 1), on a copy of a demo project, and each opened and worked. The project had 128 pages, 2369 parts in the parts database and 717 project properties. What was and was not tried:

| Area | Result in 2027 |
|------|----------------|
| Windows and dialogs (01, 02, 03, 04, 06, 07, 08, 12, 13, 16, 22) | Worked. 04 switched between dark and light; 06 remembered its position; 08 kept its values. |
| Project data (09, 10, 11, 14, 25) | Worked. 14 wrote the properties of a mounting panel selected in a 3D layout (selected objects on a schematic page were not tried). |
| Actions (17, 18, 19, 20, 23, 24, 26) | Worked on the copy. The PDF export, XML device list export, backup, renumber (devices with a "?" in the tag; nothing to change) and a one-page bulk edit ran. The device list of the demo project is empty, so 18 wrote an empty list and now says so. The CSV import button of 24 was not pressed. |
| Helpers (15, 21, 27, 28) | Worked. |
| 05 | Not run on its own. Example 29 uses the same ribbon calls and was run. |

After the 2027 run the examples were restyled to follow Eplan's dark color scheme, and a few texts were reworded. These changes compile in 2026 and 2027, and were checked by running the examples in 2027. Examples 04, 07, 09, 14, 18, 19, 23 and 24 were run again in Eplan 2026 on 2026-12-04; 03, 08, 11 and 12 were opened in Eplan 2026 on 2026-11-17.

## Helping out

If you try one of the open cases, work on a copy of a project, not the original. Then tell us what you saw, whether it worked or not. You can open an issue on the repository.
