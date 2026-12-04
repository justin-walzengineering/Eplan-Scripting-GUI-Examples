# 24 - CSV preview and device list import

**Level:** Advanced  **File:** [CsvDeviceImport.cs](CsvDeviceImport.cs)  **Status:** Run in Eplan 2026 and 2027

> **The import changes your project.** Try it on a copy first.

![The CSV preview with a warning](screenshot.png)

## What it does

Open a CSV file and see it in a grid **before** anything touches your project. The window detects the delimiter (`;`, `,` or tab), shows the first 200 rows, and **checks the file** for rows with a different number of cells than the header. The **Import into device list...** button stays disabled until the file looks consistent. It then asks to confirm and runs Eplan's `devicelist` action with `TYPE=IMPORT`.

A typical use: people often bring device data in from another tool through an Excel list. This is a safer way to look at that list first.

## Start from an Eplan file

Eplan's CSV importer expects Eplan's own column layout. The simplest route is:
1. Export the device list from Eplan with example 18 (CSV).
2. Edit that file in Excel, keeping the header row and the column order.
3. Open it here, check the preview, and import.

This example does not map columns from some other layout. That would be a good extension.

## What you will learn

- **Parsing CSV** properly: quoted cells, commas inside quotes, doubled quotes and line breaks inside cells
- Detecting a delimiter
- Filling a `DataGridView` (add the columns first, then the rows)
- **Validating before a risky step**, and keeping the button disabled until the check passes
- Running the `devicelist` action with `TYPE=IMPORT`

## How to run it

1. Open a **copy of a project** in Eplan.
2. Copy `CsvDeviceImport.cs` to a folder on your computer.
3. Go to File > Extras > Interfaces, choose **Run** (under Scripts), and select the file.
4. Press **Open...**, choose a CSV file, read the status line, and import if it looks right.

New to scripts? See [How to run a script](../../docs/running-scripts.md).

## Good to know

- **Dark mode:** the window follows Eplan's color scheme. In a dark Eplan it turns dark, and in a light one it keeps the normal Windows look. The code for this is the `CsvImportSkin` class at the end of the script; example 04 explains the idea.
- Eplan's CSV files are usually in the Windows ANSI encoding. If special characters look wrong in the preview, the file may be in another encoding.
- Only the first 200 rows are shown, but the import uses the whole file.
- The CSV reader part has no Eplan code in it. You can copy `CsvReader` into any script.

## Compatibility

| Eplan version | Compiles | Run in Eplan |
|---------------|----------|--------------|
| 2026.0.3 | Yes | Yes (preview, checks and import; rows were imported into the device list) |
| 2027.0.3 | Yes | Yes (run 2026-11-17 on a copy of a demo project: preview with a warning for an uneven row, Import button disabled; the import itself was not run; dark color scheme followed) |

Checked in Eplan 2026: the preview window read a semicolon CSV, showed it in a grid, reported the number of rows and columns, warned about a row with too few columns, and kept the Import button disabled until the file was consistent. The import asked for confirmation (and says to try a copy first) and the device list import action finished without an error. A later run (2026-11-07) used a copy of a demo project whose device list had one entry. The device list was exported with example 18, and a CSV in that same layout (a first line of column names, a second line of property identifiers, then rows) was built with three rows. The preview showed it, the import asked for confirmation, and Eplan said the import finished; Eplan's device list then showed four entries instead of one, and a second export listed them: the entry that was already there, a second row with the same part number as that entry, and the two new part numbers. So the import adds the rows it is given and does not merge rows with the same part number. The earlier test file with made-up column names had changed nothing, so the layout matters: use a file exported by example 18 as the starting point.

The CSV parsing and the checks were tested outside Eplan, including quotes, delimiters and uneven rows.

Run again in Eplan 2026 on 2026-12-04 after the windows were restyled: a CSV in the example 18 layout with three made-up rows was previewed and imported into an empty device list, and a following export with example 18 held the three rows.

## Ideas to extend

- Map the columns of a different file layout to Eplan's.
- Show the rows that fail a check in red.
- Make a backup first (example 26), and report the result with example 22.
