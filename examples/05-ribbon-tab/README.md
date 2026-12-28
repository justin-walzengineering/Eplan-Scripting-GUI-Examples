# 05 - Ribbon tab, group and buttons with icons

**Level:** Beginner  **Files:** [RibbonSetup.cs](RibbonSetup.cs), [ButtonHello.cs](ButtonHello.cs), [ButtonTime.cs](ButtonTime.cs), [RibbonRemove.cs](RibbonRemove.cs), [icons/](icons/)

![The Demo Tools tab on Eplan's ribbon, with its Examples group and two buttons](screenshot-ribbon.png)

## What it does

Adds your own **tab** to Eplan's ribbon. The tab has one **group**, and the group has two **buttons**, each with its own icon:

| Button | Runs | Icon |
|--------|------|------|
| Say hello | `ButtonHello.cs` | `icons/hello.svg` (a speech bubble) |
| Show time | `ButtonTime.cs` | `icons/time.svg` (a clock) |

Run `RibbonSetup.cs` once and the tab appears. Run it again and it asks before replacing the tab, so you never end up with two. `RibbonRemove.cs` removes the tab, so you can undo the example cleanly.

A ribbon is built in three levels, and this example follows the same order:

```
Tab            "Demo Tools"
  Group          "Examples"
    Button         "Say hello"   (icon, tooltip, runs a script)
    Button         "Show time"
```

| Setup finished | "Say hello" button | "Show time" button | Remove script |
|----------------|--------------------|--------------------|---------------|
| ![Ribbon created](screenshot-setup.png) | ![Say hello](screenshot-hello.png) | ![Show time](screenshot-time.png) | ![Tab removed](screenshot-remove.png) |

_Screenshots are the message windows from a run in Eplan 2026._

## What you will learn

- Creating a **tab**, a **group** and **buttons** with `RibbonBar`, `RibbonTab` and `RibbonCommandGroup`
- How a button starts a script: the command line `ExecuteScript /ScriptFile:"<path>"`
- Giving a button an **icon** from an `.svg` file
- Adding a **tooltip** and a longer description
- Finding where a script is saved: a few tries (`[CallerFilePath]`, a stack trace) and, when those fail, asking the user to select a file with an `OpenFileDialog`
- Making setup **safe to run twice**, and a matching **remove** script
- Opening the ribbon with `new RibbonBar(false)` inside a `using` block, and why that matters

## Keep the files together

Put everything in one folder, for example `C:\EplanScripts\Ribbon\`:

```
RibbonSetup.cs
RibbonRemove.cs
ButtonHello.cs
ButtonTime.cs
icons\
    hello.svg
    time.svg
```

The buttons need the full path of the scripts, so the setup has to know where you saved them. Eplan does not tell a running script where it is saved, so the setup tries a few ways to find it. If none of them works, **it opens the normal Windows "Open" window and asks you to select `ButtonHello.cs`**; the folder that file is in is then used. (That is what happened in Eplan 2026 when this example was first tested.) The finished message tells you which method worked.

To skip the question, type your folder into the `ScriptFolder` option at the top of `RibbonSetup.cs`, for example `@"C:\EplanScripts\Ribbon"`.

## How to load it

1. Copy the whole example folder to your computer.
2. Close your projects. In Eplan, go to File > Extras > Interfaces, choose **Run** (under Scripts), and select `RibbonSetup.cs`.
3. If an "Open" window appears, select `ButtonHello.cs` in the folder with the example files. Then look for the **Demo Tools** tab. If it does not appear, restart Eplan.
4. Click the buttons. To undo, run `RibbonRemove.cs` the same way (File > Extras > Interfaces > Run).

New to scripts? See [How to run a script](../../docs/running-scripts.md) for the menu path and a Quick Access shortcut, and [Getting started](../../docs/getting-started.md).

## Open the ribbon the safe way

`RibbonBar` takes one value, `true` or `false`. Use **`false`**, inside a `using` block:

```csharp
using (RibbonBar bar = new RibbonBar(false))
{
    // change the ribbon here
}
```

With `true`, Eplan builds the ribbon again when .NET throws the `RibbonBar` object away. A script cannot choose that moment, so it can come while the ribbon is still in use, and Eplan can then close unexpectedly. An earlier version of this example used `true`. If you copied it into your own script, change it to `false`.

The scripts here also do three small things to be careful:

- They keep every ribbon object in a list until the work is finished.
- They look the group up again for each button instead of holding on to an older one.
- They never change the tab that is open on the screen. If your tab is open, they ask you to click another tab first.

It is a good habit to save your work and close your projects before you run any script that changes the ribbon.

## About the icons

Ribbon icons are **SVG** pictures. An SVG file is a text file that describes a shape, so it stays sharp at any size and works on both light and dark backgrounds. The setup script reads the file as text and gives that text to Eplan.

- Eplan's ribbon icons are given to the script as SVG text (or as the number of an icon Eplan already has). A PNG file cannot be passed in the same way.
- The two icons here are simple shapes drawn from scratch. Open them in a text editor to see how they're built, and change a color or shape to make your own.
- Free tools such as Inkscape can draw SVG icons. If you do not have an icon, the button still works; it just appears without a picture.

## Good to know

- Buttons point to the **script file**, so editing `ButtonHello.cs` takes effect the next time the button is clicked. You only need to run the setup again when you change the ribbon itself (names, buttons, icons or folder).
- Ribbon changes may not show until Eplan is restarted.
- Because the buttons store the full path to each script, move the folder only if you run the setup again afterwards.
- On a shared drive, every user needs to run the setup once on their own computer, because each person's ribbon is their own.

## Compatibility

| Eplan version | Compiles | Run in Eplan |
|---------------|----------|--------------|
| 2026.0.3 | Yes | Yes (setup, both buttons and remove) |
| 2027.0.3 | Yes | Yes (setup, both buttons from the ribbon, and remove; run 2026-11-18) |

When this example was tested in Eplan 2026.0.3, the setup could not find its own folder automatically, so it asked for `ButtonHello.cs` (the finished message said "found by: you chose it"). After that the tab was created, both buttons started their scripts, and `RibbonRemove.cs` removed the tab.

The same run in Eplan 2027.0.3 (2026-11-18, with an Eplan sample project open) behaved the same way: the setup asked for `ButtonHello.cs`, and then reported that the tab was added. The **Demo Tools** tab was on the ribbon straight away, without restarting Eplan, with the **Examples** group and both buttons and their icons. "Say hello" and "Show time" each opened their message window, and `RibbonRemove.cs` removed the tab, which was gone from the ribbon right away. Whether a restart is ever needed was not tested, so the README still says to restart if the tab does not appear.

The setup and remove scripts were changed on 2026-12-28 to `new RibbonBar(false)` and run again in 2026.0.3 and 2027.0.3, under a temporary tab name: add, replace and remove all worked, and the other tabs stayed as they were.

## Ideas to extend

- Add a second group, or a third button.
- Put a button next to Eplan's own commands by adding it to an existing tab.
- Point a button at one of your own scripts from another example (for example, example 04).
- Add more icons, and try a different color for light and dark ribbons.
