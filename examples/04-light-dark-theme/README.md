# 04 - Light and dark theme

**Level:** Intermediate  **File:** [LightDarkTheme.cs](LightDarkTheme.cs)

| Dark | Light | Automatic (Windows decides) |
|------|-------|-----------------------------|
| ![Dark theme](screenshot-dark.png) | ![Light theme](screenshot-light.png) | ![Automatic setting](screenshot-automatic.png) |

_All screenshots were taken from the script running in Eplan 2026. The window is a normal Windows window that follows the color scheme selected in Eplan. The status line at the bottom shows which setting it found._

## What it does

Opens a demo window with a **Dark mode** check box. Check it and the whole window updates immediately: background, text, text box, drop-down, buttons, check boxes, and even the title bar. Clear it for light.

A **Match Eplan** button reads the color scheme chosen in Eplan's own options and sets the check box to match. The window also does this when it opens, so your tools match Eplan from the start.

The reusable parts are `ThemeHelper`, `ThemePalette` and `ThemedCheckBox`. Copy them into your own scripts, then call:

```csharp
bool dark = ThemeHelper.IsEplanDark();   // what is Eplan using?
ThemeHelper.Apply(myForm, dark);         // restyle the form and everything on it
```

## What you will learn

- A **palette**: keeping all your colors in one place, with one set for dark mode and one for light mode
- Restyling every control on a window with a loop that visits controls inside controls (recursion)
- Why the standard check box is nearly invisible in dark mode, and how to draw your own (`OnPaint`)
- Coloring the Windows **title bar** with a few lines of P/Invoke
- Reading one of **Eplan's own settings** from a script with the `Settings` class
- Safe fallbacks: styling is cosmetic and should never stop your script

## How Eplan's color scheme is read

Eplan keeps the choice from its options in the setting `USER.MF.GuiColorScheme`:

| Value | Meaning |
|-------|---------|
| 0 | Automatic: follows the Windows "apps" theme |
| 1 | Dark |
| 2 | Light |

The script reads that setting. For 0 it asks Windows (the `AppsUseLightTheme` registry value). If anything fails, it uses dark, which is Eplan's default. This is more reliable than guessing from pixels on the screen.

The meaning of the values comes from Eplan's configuration files, and all three were confirmed in Eplan 2026: set to dark the script reports "Eplan setting: dark", set to light "Eplan setting: light", and set to automatic "Eplan setting: automatic, so Windows decides" (the third screenshot, with Windows in light mode). If you change the scheme in Eplan, Eplan may need a restart before it shows it, and the setting is what the script reads.

## How to load it

1. Copy `LightDarkTheme.cs` to a folder on your computer.
2. In Eplan, go to File > Extras > Interfaces, choose **Run** (under Scripts), and select the file.
3. Check and clear **Dark mode**. Click **Match Eplan**. Compare the window with Eplan itself.

New to scripts? See [How to run a script](../../docs/running-scripts.md) for the menu path and a Quick Access shortcut, and [Getting started](../../docs/getting-started.md).

## Good to know

- Some standard controls ignore colors. The **date picker** stays white, and the drop-down arrow of a **combo box** stays light, in dark mode. Later examples draw replacements.
- The title bar color needs Windows 10 or 11. The caption and text colors only work on Windows 11. On older systems the title bar stays standard, and the rest still works.
- The code is wrapped in `try`/`catch`, so a styling problem can never block a window from opening.
- Each example script is compiled on its own, so these helper classes carry a `Theme` prefix. If you combine several scripts into one Visual Studio project, keep class names unique.

## Compatibility

| Eplan version | Compiles | Run in Eplan |
|---------------|----------|--------------|
| 2026.0.3 | Yes | Yes (dark, light and automatic) |

Checking and clearing the box changed every color as expected, and the script read all three of Eplan 2026's color scheme values correctly. A later run (2026-11-07) repeated automatic with Windows set to light mode: the window opened light and said "Eplan is using: light (Eplan setting: automatic, so Windows decides)". A run on 2026-12-04 covered the last case: with Eplan set to automatic and the Windows app theme set to dark, the window opened dark and said "Eplan is using: dark (Eplan setting: automatic, so Windows decides)".

On screen, text can show faint orange and blue edges in a screenshot. That is normal Windows text smoothing (ClearType), not a wrong color.

## Ideas to extend

- Remember the user's choice instead of reading Eplan's (see the settings example).
- Add a third choice, "Automatic", that always follows Eplan.
- Style a `DataGridView`, `ListBox` or `TabControl` the same way.
- Draw your own date picker for dark mode.
