// ============================================================
// Example   : 29 - Showcase ribbon (remove script)
// Purpose   : Remove the "Script Examples" tab that ShowcaseRibbonSetup.cs created.
// You learn : Finding a ribbon tab by name and removing it
// Level     : Beginner
// Tested in : Compile-checked against Eplan Electric P8 2026.0.3 and 2027.0.3 (run in Eplan 2026 and 2027: see README)
// Author    : Justin Walz
// License   : MIT (see LICENSE in the repo root)
// ============================================================

using System;
using System.Windows.Forms;
using Eplan.EplApi.Gui;                            // RibbonBar, RibbonTab
using Eplan.EplApi.Scripting;

public class ShowcaseRibbonRemove
{
    // Must match the TabName value in ShowcaseRibbonSetup.cs.
    private const string TabName = "Script Examples";

    [Start]
    public void Run()
    {
        try
        {
            bool found = false;
            bool isOpen = false;

            // "false" and "using": we decide when we are finished with the ribbon (see RibbonSetup.cs in example 05).
            using (RibbonBar bar = new RibbonBar(false))
            {
                RibbonTab active = null;
                RibbonTab tab = null;
                try
                {
                    active = bar.ActiveTab;               // the tab that is open on the screen
                    tab = bar.GetTab(TabName);            // may throw, or return nothing, if the tab does not exist
                }
                catch (Exception)
                {
                    tab = null;
                }

                found = tab != null;
                isOpen = found && active != null && active.Name == TabName;
                if (found && !isOpen)
                {
                    tab.Remove();                         // removes the tab with its groups and buttons
                }
                GC.KeepAlive(active);                     // keep both objects until the work is done
                GC.KeepAlive(tab);
            }

            if (!found)
            {
                MessageBox.Show("The tab \"" + TabName + "\" was not found. Nothing to remove.",
                    "Remove showcase ribbon", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (isOpen)
            {
                MessageBox.Show("The tab \"" + TabName + "\" is open now. Click another ribbon tab, for example Home, then run this script again.",
                    "Remove showcase ribbon", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            MessageBox.Show("The tab \"" + TabName + "\" was removed.\r\n\r\nIf it is still visible, restart Eplan.",
                "Remove showcase ribbon", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Remove showcase ribbon", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
