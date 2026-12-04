# 19 - Renumber helper

**Level:** Intermediate  **File:** [RenumberHelper.cs](RenumberHelper.cs)  **Status:** Run in Eplan 2026 and 2027

> **This changes your project.** Try it on a copy first.

![The renumber helper filled in](screenshot.png)

## What it does

A simple window in front of Eplan's own numbering. Choose what to renumber (devices, pages, terminals, cables or connections), whether to renumber only the objects you have selected, and the start value and step. For devices you can limit it to tags that still contain a `?`. Terminals are numbered with the same service that Devices > Terminals > Number uses, from the terminals or terminal strips you have selected, and the script tells you how many got a new number (also any outside your selection).

Two safety steps protect you: the **Renumber...** button stays disabled until you check "I am working on a copy, or I have a backup", and a final **Yes/No** question shows exactly what is about to happen.

## What you will learn

- Running the `renumber` action with `TYPE`, `USESELECTION`, `STARTVALUE`, `STEPVALUE` and `POSTNUMERATE`
- Calling Eplan's terminal numbering (`Renumber.Terminals`) through reflection, with the same choices as the Number terminals dialog
- Reporting what a change did, by comparing names before and after
- Enabling and disabling controls depending on other choices
- Holding a user's choices in one small object and passing it on
- Adding a deliberate safety step before a project-changing action

## How to run it

1. Open a **copy of a project** in Eplan.
2. Copy `RenumberHelper.cs` to a folder on your computer.
3. Go to File > Extras > Interfaces, choose **Run** (under Scripts), and select the file.
4. Choose what to renumber, check the safety box, press **Renumber...**, and confirm.

To renumber only some objects, select them in Eplan first and check "Only the objects I have selected". For terminals, select terminals or a terminal strip in the Terminal strips navigator first; the box is always on for terminals.

New to scripts? See [How to run a script](../../docs/running-scripts.md).

## Good to know

- **Dark mode:** the window follows Eplan's color scheme. In a dark Eplan it turns dark, and in a light one it keeps the normal Windows look. The code for this is the `RenumberSkin` class at the end of the script; example 04 explains the idea.
- The action does what Eplan's numbering function does with your configured numbering scheme. This window only chooses the options.
- Some parameters only apply to some types. The device-only option is disabled for the others.
- Terminals use the Number terminals dialog's usual choices: scheme Numeric, page-based, potential terminals (PE, N, SH) left as they are, multiple terminals numbered the same, letters kept. The script passes the scheme by its internal name, `Numerisch`; the name shown in the dialog is not accepted there.
- The start value and step also apply to pages, terminals and cables, as Eplan documents.
- Connections are numbered with the connection numbering scheme the project already uses (the service behind Connections > Number), so start and step are greyed out for them. Select connections in the Connections navigator, or leave the box unticked to number them all.
- Whether you can undo the result depends on Eplan. Work on a copy.

## Compatibility

| Eplan version | Compiles | Run in Eplan |
|---------------|----------|--------------|
| 2026.0.3 | Yes | Yes (pages, cables, devices, terminals and connections changed as expected; the connection code was run without the window) |
| 2027.0.3 | Yes | Not yet run in Eplan 2027 |

Checked in Eplan 2026 on a copy of a demo project: the button stayed disabled until the 'working on a copy' box was checked, the confirmation described exactly what would happen (pages, only the selected ones, start 100, step 10), and after Yes the three selected pages were renumbered /100, /110 and /120 while the other pages kept their numbers. A later run (2026-11-07) tried the other types on the same copy, each with 'only the objects I have selected' and one object selected in its navigator, and the confirmation described each one correctly. Cables: cable CBL1 became CBL50 (start 50, step 5) and the other cables kept their names. Devices (one device, all tags, start 200), terminals (one terminal, start 20) and connections (one connection, start 700): Eplan reported 'The renumber action finished' with no error, but the name shown in the navigator did not change, so an effect was not confirmed for these three. Those are one-object tests; whether they change anything depends on the project's numbering scheme, and 'only tags that still contain a ?' for devices was not tried because the demo has no such tags.

Devices were shown to change on 2026-12-04 (Eplan 2026, a copy of a demo project): one circuit breaker was given the made-up tag -CB9999 by hand, selected, and renumbered with 'only the objects I have selected', all tags, start 50. Eplan rebuilt the tag as -CB0107, the one the project's numbering scheme gives that position, so the start value did not appear in the name. The contacts of two contactors, selected the same way, did not change. The 16 terminals of a ground bar, selected on the page and renumbered with start 20, kept their numbers.

Terminals were tested once more on a real 7-terminal strip on the same day: one terminal was given the wrong number 440 by hand, and the helper was run with Terminals, 'only the objects I have selected', start 1, step 1. Eplan reported 'The renumber action finished' but nothing changed, whether the terminals were selected on the page or the strip was selected in the Terminal strips navigator. Eplan's own command (Devices > Terminals > Number, scheme Numeric, all selected strips, start 1) on the same strip set 440 back to 4 and changed nothing else. So the `renumber` action with `TYPE=TERMINALS` called from a script did not number terminals in this test.

The script was then changed to number terminals through the service behind Devices > Terminals > Number. Checked in Eplan 2026 on 2026-12-04 on the same strip of the demo copy, selected in the Terminal strips navigator: start 10 gave 10 to 16 and the report said 7 terminals got a new number; a second run with start 1 gave 1 to 7 again. A script that lists every terminal of the project showed no other terminal changed.

Later the same day: with nothing selected the script said so and changed nothing. With one terminal selected on the page, an early version renumbered the whole strip and reported only one change; the script now numbers single terminals on their own (only a selected strip is numbered as a whole) and counts changes across the whole project. After that fix, one terminal selected on the page and start 40 changed only that terminal (4 became 40), and the strip selected in the navigator with start 1 changed it back; the report said 1 terminal got a new number both times.

Connections were changed the same way on 2026-12-04, because the renumber action showed no change for them either: the script now calls the service behind Connections > Number with the project's current scheme. Checked in Eplan 2026 on the demo copy by running that code without the window: one connection was given the made-up number TEST999, then numbered on its own; it got the number the scheme gives it, and none of the other 761 connections changed. Numbering all connections then gave 508 of the 762 a new number in about 3 seconds. Then the window itself was run on the same copy: with Connections chosen, start and step were greyed out, the confirmation said the project's scheme decides the numbers, and with 'only the objects I have selected' unticked the report said 762 connections were numbered and 0 got a new number (they already had the scheme's numbers). Numbering only connections selected in the Connections navigator was not tried.

## Ideas to extend

- Add the optional `IDENTIFIER` filter (for example `X*`) for devices.
- Offer a numbering scheme choice (`CONFIGSCHEME`).
- Report what happened with the results window (example 22), and make a backup first (example 26).
