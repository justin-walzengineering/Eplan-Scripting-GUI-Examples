// ============================================================
// Example   : 19 - Renumber helper
// Purpose   : A simple window in front of Eplan's numbering: choose what to renumber, set the start and step, and confirm before it runs.
// You learn : Running the renumber action, calling Eplan's terminal numbering through reflection, enabling a button only when a safety box is checked,
//             enabling controls based on the user's choices, confirming a change and reporting what changed
// Level     : Intermediate
// Tested in : Eplan Electric P8 2026.0.3 and 2027.0.3 (Run in Eplan 2026)
// Author    : Justin Walz
// License   : MIT (see LICENSE in the repo root)
//
// THIS CHANGES YOUR PROJECT. Try it on a copy first.
// ============================================================

using System;
using System.Collections;              // IEnumerable
using System.Collections.Generic;      // List, Dictionary
using System.Drawing;                  // Point, Size, Color
using System.Reflection;               // reaching Eplan's data model by name (see docs/reaching-the-data-model.md)
using System.Windows.Forms;            // Form, controls
using Eplan.EplApi.ApplicationFramework;   // CommandLineInterpreter, ActionCallingContext
using Eplan.EplApi.Scripting;          // The [Start] attribute

public class RenumberHelperDemo
{
    [Start]
    public void Run()
    {
        RenumberChoice choice;
        using (RenumberForm form = new RenumberForm())
        {
            if (form.ShowDialog() != DialogResult.OK)
            {
                return;
            }
            choice = form.Choice;
        }

        // One more chance to cancel before anything changes.
        bool connections = choice.TypeCode == "CONNECTIONS";
        string summary = "Renumber " + choice.TypeText.ToLowerInvariant() +
                         (choice.OnlySelected ? " (only the selected ones)" : " (all of them)") +
                         (connections ? ", with the project's connection numbering scheme (it decides the numbers, so start and step are not used)."
                                      : ", starting at " + choice.Start + " in steps of " + choice.Step + ".") +
                         (choice.TypeCode == "DEVICES" ? "\r\n" + (choice.OnlyUnnumbered ? "Only tags that still contain a \"?\"." : "ALL device tags.") : "") +
                         (choice.TypeCode == "TERMINALS" ? "\r\nSelected terminals, or all terminals of a selected terminal strip, are numbered with Eplan's terminal numbering (scheme Numeric, page-based)." : "");
        if (MessageBox.Show(summary + "\r\n\r\nThis changes your project. Continue?", "Renumber helper",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
        {
            return;
        }

        // Terminals: the renumber action leaves terminals as they are when it is called from a script (tested in Eplan 2026),
        // so the helper calls the same numbering that Devices > Terminals > Number uses.
        if (choice.TypeCode == "TERMINALS")
        {
            string report;
            try
            {
                report = RenumberTerminals.Run(choice.Start, choice.Step);
            }
            catch (Exception ex)
            {
                Exception inner = ex.InnerException != null ? ex.InnerException : ex;
                MessageBox.Show("The terminals were not numbered:\r\n\r\n" + inner.Message, "Renumber helper", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MessageBox.Show(report, "Renumber helper", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        // Connections: the renumber action showed no change from a script either (tested in Eplan 2026), so the helper
        // calls the service behind Connections > Number, with the scheme the project uses now.
        if (connections)
        {
            string report;
            try
            {
                report = RenumberConnections.Run(choice.OnlySelected);
            }
            catch (Exception ex)
            {
                Exception inner = ex.InnerException != null ? ex.InnerException : ex;
                MessageBox.Show("The connections were not numbered:\r\n\r\n" + inner.Message, "Renumber helper", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MessageBox.Show(report, "Renumber helper", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            // "renumber" is Eplan's numbering action. The parameters mirror the options in the window.
            ActionCallingContext context = new ActionCallingContext();
            context.AddParameter("TYPE", choice.TypeCode);
            context.AddParameter("USESELECTION", choice.OnlySelected ? "1" : "0");
            context.AddParameter("STARTVALUE", choice.Start.ToString());
            context.AddParameter("STEPVALUE", choice.Step.ToString());
            if (choice.TypeCode == "DEVICES")
            {
                context.AddParameter("POSTNUMERATE", choice.OnlyUnnumbered ? "1" : "0");   // 1 = only tags that still have a "?"
            }
            new CommandLineInterpreter().Execute("renumber", context);
        }
        catch (Exception ex)
        {
            MessageBox.Show("The renumbering did not finish:\r\n\r\n" + ex.Message, "Renumber helper", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        MessageBox.Show("The renumber action finished.", "Renumber helper", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}

// What the user chose, in one small object.
public class RenumberChoice
{
    public string TypeCode;        // value for the TYPE parameter
    public string TypeText;        // words for the user
    public bool OnlySelected;
    public bool OnlyUnnumbered;    // devices only
    public int Start;
    public int Step;
}

public class RenumberForm : Form
{
    // The choices: what the user sees and the TYPE value Eplan expects.
    private static readonly string[][] Types = new string[][]
    {
        new string[] { "Devices", "DEVICES" },
        new string[] { "Pages", "PAGES" },
        new string[] { "Terminals", "TERMINALS" },
        new string[] { "Cables", "CABLES" },
        new string[] { "Connections", "CONNECTIONS" }
    };

    private readonly ComboBox typeBox = new ComboBox();
    private readonly CheckBox selectedCheck = new CheckBox();
    private readonly CheckBox unnumberedCheck = new CheckBox();
    private readonly NumericUpDown startBox = new NumericUpDown();
    private readonly NumericUpDown stepBox = new NumericUpDown();
    private readonly CheckBox safeCheck = new CheckBox();
    private readonly Button run = new Button();

    public RenumberChoice Choice;

    public RenumberForm()
    {
        Text = "Renumber helper";
        ClientSize = new Size(440, 330);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MinimizeBox = false;
        MaximizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterScreen;

        AddLabel("Renumber", 16, 20);
        typeBox.Location = new Point(130, 17);
        typeBox.Width = 160;
        typeBox.DropDownStyle = ComboBoxStyle.DropDownList;
        foreach (string[] t in Types) { typeBox.Items.Add(t[0]); }
        typeBox.SelectedIndex = 0;
        typeBox.SelectedIndexChanged += delegate { UpdateEnabled(); };

        selectedCheck.Text = "Only the objects I have selected";
        selectedCheck.Location = new Point(130, 52);
        selectedCheck.AutoSize = true;

        unnumberedCheck.Text = "Devices: only tags that still contain a \"?\"";
        unnumberedCheck.Location = new Point(130, 80);
        unnumberedCheck.AutoSize = true;
        unnumberedCheck.Checked = true;

        AddLabel("Start at", 16, 118);
        startBox.Location = new Point(130, 115);
        startBox.Width = 80;
        startBox.Minimum = 0;
        startBox.Maximum = 99999;
        startBox.Value = 1;

        AddLabel("Step", 16, 150);
        stepBox.Location = new Point(130, 147);
        stepBox.Width = 80;
        stepBox.Minimum = 1;
        stepBox.Maximum = 1000;
        stepBox.Value = 1;

        Label warning = new Label();
        warning.Text = "This changes your project.\r\nTry it on a copy first.";
        warning.ForeColor = Color.Firebrick;
        warning.Font = new Font(Font, FontStyle.Bold);
        warning.Location = new Point(16, 196);
        warning.Size = new Size(400, 40);

        safeCheck.Text = "I am working on a copy, or I have a backup";
        safeCheck.Location = new Point(16, 244);
        safeCheck.AutoSize = true;
        safeCheck.CheckedChanged += delegate { UpdateEnabled(); };

        run.Text = "Renumber...";
        run.Location = new Point(262, 286);
        run.Size = new Size(90, 28);
        run.Click += OnRun;
        Button cancel = new Button();
        cancel.Text = "Cancel";
        cancel.DialogResult = DialogResult.Cancel;
        cancel.Location = new Point(358, 286);
        cancel.Size = new Size(70, 28);
        CancelButton = cancel;

        Controls.AddRange(new Control[] { typeBox, selectedCheck, unnumberedCheck, startBox, stepBox, warning, safeCheck, run, cancel });
        UpdateEnabled();
        RenumberSkin.Apply(this);
    }

    private void AddLabel(string text, int x, int y)
    {
        Label label = new Label();
        label.Text = text;
        label.Location = new Point(x, y);
        label.AutoSize = true;
        Controls.Add(label);
    }

    // The device-only option only makes sense for devices, terminals are always numbered from the selection,
    // and the button waits for the safety box.
    private void UpdateEnabled()
    {
        unnumberedCheck.Enabled = typeBox.SelectedIndex == 0;
        bool terminals = Types[typeBox.SelectedIndex][1] == "TERMINALS";
        if (terminals) { selectedCheck.Checked = true; }
        selectedCheck.Enabled = !terminals;
        // Connections get their numbers from the project's numbering scheme, so start and step do not apply.
        bool connections = Types[typeBox.SelectedIndex][1] == "CONNECTIONS";
        startBox.Enabled = !connections;
        stepBox.Enabled = !connections;
        run.Enabled = safeCheck.Checked;
    }

    private void OnRun(object sender, EventArgs e)
    {
        string[] type = Types[typeBox.SelectedIndex];
        Choice = new RenumberChoice();
        Choice.TypeText = type[0];
        Choice.TypeCode = type[1];
        Choice.OnlySelected = selectedCheck.Checked;
        Choice.OnlyUnnumbered = unnumberedCheck.Checked;
        Choice.Start = (int)startBox.Value;
        Choice.Step = (int)stepBox.Value;
        DialogResult = DialogResult.OK;
    }
}

// ---------------------------------------------------------------
// Terminal numbering through Eplan's own service (the one behind Devices > Terminals > Number).
// The data model is reached by name (reflection), because a script cannot refer to it directly.
// ---------------------------------------------------------------
public static class RenumberTerminals
{
    // Numbers the selected terminals (a selected terminal strip counts as all of its terminals) and returns a short report.
    public static string Run(int start, int step)
    {
        Type selectionType = RenumberDm.FindType("Eplan.EplApi.HEServices.SelectionSet", "Eplan.EplApi.HEServicesu");
        object selection = Activator.CreateInstance(selectionType);
        selectionType.GetProperty("LockSelectionByDefault").SetValue(selection, false, null);   // otherwise the selection comes back empty
        object project = selectionType.GetMethod("GetCurrentProject", new Type[] { typeof(bool) }).Invoke(selection, new object[] { false });
        if (project == null)
        {
            return "No project is open. Open a copy of a project first.";
        }

        // Every terminal of the project, so a selected strip can be turned into its terminals.
        List<object> all = AllTerminals(project);
        List<object> picked = new List<object>();
        bool stripSelected = false;   // true when a whole terminal strip was selected, not single terminals
        IEnumerable selected = RenumberDm.Get(selection, "Selection") as IEnumerable;
        if (selected != null)
        {
            foreach (object item in selected)
            {
                if (item == null) { continue; }
                if (item.GetType().Name == "Terminal")
                {
                    if (!picked.Contains(item)) { picked.Add(item); }
                    continue;
                }
                // A terminal strip is named like "+A1-X1"; its terminals are "+A1-X1:1", "+A1-X1:2" and so on.
                string strip = Convert.ToString(RenumberDm.Get(item, "Name"));
                if (strip.Length == 0 || strip.IndexOf(':') >= 0) { continue; }
                foreach (object terminal in all)
                {
                    if (NameOf(terminal).StartsWith(strip + ":", StringComparison.Ordinal) && !picked.Contains(terminal)) { picked.Add(terminal); stripSelected = true; }
                }
            }
        }
        if (picked.Count == 0)
        {
            return "No terminals were selected, so nothing was changed.\r\n\r\nSelect terminals or a terminal strip in the Terminal strips navigator, then run the script again.";
        }

        // Remember the names of ALL terminals, so the report can say exactly what changed, also outside the selection.
        Dictionary<object, string> before = new Dictionary<object, string>();
        foreach (object terminal in all) { before[terminal] = NameOf(terminal); }

        // Renumber.Terminals takes the terminals as a Function[] array, then the choices of the Number terminals dialog.
        Type functionType = RenumberDm.FindType("Eplan.EplApi.DataModel.Function", "Eplan.EplApi.DataModelu");
        Array terminals = Array.CreateInstance(functionType, picked.Count);
        for (int i = 0; i < picked.Count; i++) { terminals.SetValue(picked[i], i); }
        Type renumberType = RenumberDm.FindType("Eplan.EplApi.HEServices.Renumber", "Eplan.EplApi.HEServicesu");
        MethodInfo method = null;
        foreach (MethodInfo m in renumberType.GetMethods())
        {
            ParameterInfo[] p = m.GetParameters();
            if (m.Name == "Terminals" && p.Length == 17 && p[0].ParameterType.IsArray) { method = m; }
        }
        if (method == null)
        {
            return "This Eplan version does not offer the terminal numbering service, so nothing was changed.";
        }
        ParameterInfo[] ps = method.GetParameters();
        object[] args = new object[]
        {
            terminals,
            Enum.ToObject(ps[1].ParameterType, 1),   // sequence: page-based
            // extent: "all selected terminal strips" (1) numbers the whole strip of every terminal passed in, so it is used only
            // when a strip was selected; single terminals use "selected" (0). Found 2026-12-04: with 1, one terminal selected
            // on a page renumbered its whole strip.
            Enum.ToObject(ps[2].ParameterType, stripSelected ? 1 : 0),
            Enum.ToObject(ps[3].ParameterType, 0),   // N terminals: do not modify
            Enum.ToObject(ps[4].ParameterType, 0),   // PE terminals: do not modify
            Enum.ToObject(ps[5].ParameterType, 0),   // SH terminals: do not modify
            Enum.ToObject(ps[6].ParameterType, 1),   // multiple terminals: number the same
            Enum.ToObject(ps[7].ParameterType, 1),   // terminals with letters: keep the letters
            "Numerisch",                             // the scheme's internal name; the dialog shows it as "Numeric"
            start, step, "", "",                     // start value, increment, prefix, suffix
            false, true, true, false                 // only marked ones, also those controlled by PLC, allow change in sorting, fill gaps
        };
        method.Invoke(Activator.CreateInstance(renumberType), args);

        int changed = 0, outside = 0;
        foreach (object terminal in all)
        {
            if (NameOf(terminal) == before[terminal]) { continue; }
            changed++;
            if (!picked.Contains(terminal)) { outside++; }
        }
        return "Numbered " + picked.Count + " selected terminal(s); " + changed + " terminal(s) got a new number" +
               (outside > 0 ? ", " + outside + " of them outside the selection." : ".");
    }

    private static List<object> AllTerminals(object project)
    {
        Type finderType = RenumberDm.FindType("Eplan.EplApi.DataModel.DMObjectsFinder", "Eplan.EplApi.DataModelu");
        Type filterType = RenumberDm.FindType("Eplan.EplApi.DataModel.FunctionsFilter", "Eplan.EplApi.DataModelu");
        object finder = Activator.CreateInstance(finderType, new object[] { project });
        IEnumerable functions = (IEnumerable)finderType.GetMethod("GetFunctions", new Type[] { filterType })
            .Invoke(finder, new object[] { Activator.CreateInstance(filterType) });
        List<object> list = new List<object>();
        foreach (object f in functions)
        {
            if (f != null && f.GetType().Name == "Terminal") { list.Add(f); }
        }
        return list;
    }

    private static string NameOf(object item)
    {
        return Convert.ToString(RenumberDm.Get(item, "Name"));
    }
}

// ---------------------------------------------------------------
// Connection numbering through Eplan's own service (the one behind Connections > Number).
// ---------------------------------------------------------------
public static class RenumberConnections
{
    // Numbers the selected connections (or all of them) with the project's current scheme and returns a short report.
    public static string Run(bool onlySelected)
    {
        Type selectionType = RenumberDm.FindType("Eplan.EplApi.HEServices.SelectionSet", "Eplan.EplApi.HEServicesu");
        object selection = Activator.CreateInstance(selectionType);
        selectionType.GetProperty("LockSelectionByDefault").SetValue(selection, false, null);
        object project = selectionType.GetMethod("GetCurrentProject", new Type[] { typeof(bool) }).Invoke(selection, new object[] { false });
        if (project == null)
        {
            return "No project is open. Open a copy of a project first.";
        }

        List<object> all = AllConnections(project);
        ArrayList picked = new ArrayList();
        if (onlySelected)
        {
            IEnumerable selected = RenumberDm.Get(selection, "Selection") as IEnumerable;
            if (selected != null)
            {
                foreach (object item in selected)
                {
                    if (item != null && item.GetType().Name == "Connection" && !picked.Contains(item)) { picked.Add(item); }
                }
            }
            if (picked.Count == 0)
            {
                return "No connections were selected, so nothing was changed.\r\n\r\nSelect connections in the Connections navigator, then run the script again.";
            }
        }
        else
        {
            foreach (object c in all) { picked.Add(c); }
        }

        // Remember every designation, so the report can say exactly what changed.
        Dictionary<object, string> before = new Dictionary<object, string>();
        foreach (object c in all) { before[c] = DesignationOf(c); }

        // DesignateConnections(list, scheme, overwrite, ...): an empty scheme name means the scheme the project uses now
        // (checked in Eplan 2026: one connection given a wrong number got the scheme's number back, no other connection changed).
        Type serviceType = RenumberDm.FindType("Eplan.EplApi.HEServices.ConnectionService", "Eplan.EplApi.HEServicesu");
        Type overwriteType = RenumberDm.FindType("Eplan.EplApi.HEServices.ConnectionService+DesignateOverwrition", "Eplan.EplApi.HEServicesu");
        MethodInfo method = serviceType == null || overwriteType == null ? null
            : serviceType.GetMethod("DesignateConnections", new Type[] { typeof(ArrayList), typeof(string), overwriteType, typeof(bool), typeof(bool) });
        if (method == null)
        {
            return "This Eplan version does not offer the connection numbering service, so nothing was changed.";
        }
        object service = Activator.CreateInstance(serviceType);
        try
        {
            method.Invoke(service, new object[] { picked, "", Enum.Parse(overwriteType, "All"), false, false });
        }
        finally
        {
            IDisposable d = service as IDisposable;
            if (d != null) { d.Dispose(); }
        }

        int changed = 0, outside = 0;
        foreach (object c in all)
        {
            if (DesignationOf(c) == before[c]) { continue; }
            changed++;
            if (!picked.Contains(c)) { outside++; }
        }
        return "Numbered " + picked.Count + " connection(s) with the project's scheme; " + changed + " got a new number" +
               (outside > 0 ? ", " + outside + " of them outside the selection." : ".");
    }

    private static List<object> AllConnections(object project)
    {
        Type finderType = RenumberDm.FindType("Eplan.EplApi.DataModel.DMObjectsFinder", "Eplan.EplApi.DataModelu");
        Type filterType = RenumberDm.FindType("Eplan.EplApi.DataModel.ConnectionsFilter", "Eplan.EplApi.DataModelu");
        object finder = Activator.CreateInstance(finderType, new object[] { project });
        IEnumerable found = (IEnumerable)finderType.GetMethod("GetConnections", new Type[] { filterType })
            .Invoke(finder, new object[] { Activator.CreateInstance(filterType) });
        List<object> list = new List<object>();
        foreach (object c in found) { if (c != null) { list.Add(c); } }
        return list;
    }

    // The connection's designation (wire number), read from its property list; empty when it has none.
    private static string DesignationOf(object connection)
    {
        try
        {
            object props = RenumberDm.Get(connection, "Properties");
            foreach (PropertyInfo p in props.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                if (p.Name == "CONNECTION_DESIGNATION" && p.GetIndexParameters().Length == 0)
                {
                    object v = p.GetValue(props, null);
                    return v == null ? "" : Convert.ToString(v);
                }
            }
        }
        catch (Exception) { }
        return "";
    }
}

// Small reflection helpers (the same idea as in example 14).
public static class RenumberDm
{
    public static Type FindType(string fullName, string assemblyName)
    {
        foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            Type found = assembly.GetType(fullName, false);
            if (found != null) { return found; }
        }
        try { return Assembly.Load(assemblyName).GetType(fullName, false); }
        catch (Exception) { return null; }
    }

    // Reads a property by name. Walks the class and its base classes one at a time, because Eplan redeclares some properties.
    public static object Get(object target, string name)
    {
        for (Type t = target.GetType(); t != null; t = t.BaseType)
        {
            PropertyInfo p = t.GetProperty(name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
            if (p != null) { return p.GetValue(target, null); }
        }
        return null;
    }
}

// ---------------------------------------------------------------
// Optional: follow Eplan's dark color scheme.
// Call RenumberSkin.Apply(form) once your window is built. When Eplan is set to a light color scheme this does nothing,
// so the window keeps the normal Windows look. When Eplan is dark, the window, its title bar and its controls turn dark.
// You can copy this class into your own scripts. (Example 04 explains the idea step by step.)
// ---------------------------------------------------------------
public static class RenumberSkin
{
    // A Windows function that colors the title bar. (See example 03 for what [DllImport] means.)
    [System.Runtime.InteropServices.DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

    private static readonly Color Back = Color.FromArgb(32, 32, 32);      // window background
    private static readonly Color Field = Color.FromArgb(45, 45, 45);     // text boxes, buttons, lists
    private static readonly Color Header = Color.FromArgb(55, 55, 55);    // list and grid column headers
    private static readonly Color Text = Color.FromArgb(240, 240, 240);   // text
    private static readonly Color Border = Color.FromArgb(90, 90, 90);    // outlines and grid lines
    private static readonly Color Accent = Color.FromArgb(0, 120, 212);   // selected rows

    // Eplan keeps the color scheme in the setting USER.MF.GuiColorScheme: 0 = automatic (follow Windows), 1 = dark, 2 = light.
    public static bool IsEplanDark()
    {
        try
        {
            int scheme = new Eplan.EplApi.Base.Settings().GetNumericSetting("USER.MF.GuiColorScheme", 0);
            if (scheme == 1) { return true; }
            if (scheme == 2) { return false; }
            object value = Microsoft.Win32.Registry.GetValue(
                @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", "AppsUseLightTheme", 1);
            return (value is int) && ((int)value == 0);               // automatic: ask Windows
        }
        catch (Exception)
        {
            return false;                                              // cannot tell: keep the normal look
        }
    }

    public static void Apply(Form form)
    {
        try
        {
            if (!IsEplanDark())
            {
                return;
            }
            Style(form);
            if (form.IsHandleCreated) { SetTitleBar(form); }
            else { form.HandleCreated += delegate { SetTitleBar(form); }; }
        }
        catch (Exception)
        {
            // Styling is cosmetic: if it fails, the window simply keeps its normal look.
        }
    }

    // Walks through a control and everything inside it, and sets the colors that suit its kind.
    private static void Style(Control c)
    {
        c.ForeColor = Text;

        if (c is Form)
        {
            c.BackColor = Back;
        }
        else if (c is TextBox)
        {
            c.BackColor = Field;
            ((TextBox)c).BorderStyle = BorderStyle.FixedSingle;
        }
        else if (c is ComboBox)
        {
            c.BackColor = Field;
            ((ComboBox)c).FlatStyle = FlatStyle.Flat;
        }
        else if (c is NumericUpDown)
        {
            c.BackColor = Field;
        }
        else if (c is Button)
        {
            Button b = (Button)c;
            b.FlatStyle = FlatStyle.Flat;
            b.BackColor = Field;
            b.FlatAppearance.BorderColor = Border;
            b.UseVisualStyleBackColor = false;
        }
        else if (c is ListView)
        {
            StyleList((ListView)c);
        }
        else if (c is DataGridView)
        {
            StyleGrid((DataGridView)c);
        }

        foreach (Control child in c.Controls)
        {
            Style(child);
        }
    }

    // A list in "Details" view draws its column headers with Windows colors, so we draw them ourselves.
    private static void StyleList(ListView list)
    {
        list.BackColor = Field;
        list.ForeColor = Text;
        list.BorderStyle = BorderStyle.FixedSingle;
        list.OwnerDraw = true;
        list.DrawColumnHeader += delegate(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            using (SolidBrush brush = new SolidBrush(Header))
            {
                e.Graphics.FillRectangle(brush, e.Bounds);
            }
            using (Pen pen = new Pen(Border))
            {
                e.Graphics.DrawLine(pen, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);
            }
            Rectangle area = new Rectangle(e.Bounds.X + 4, e.Bounds.Y, e.Bounds.Width - 6, e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, e.Header.Text, list.Font, area, Text,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
        };
        list.DrawItem += delegate(object sender, DrawListViewItemEventArgs e) { e.DrawDefault = true; };
        list.DrawSubItem += delegate(object sender, DrawListViewSubItemEventArgs e) { e.DrawDefault = true; };
    }

    private static void StyleGrid(DataGridView grid)
    {
        grid.EnableHeadersVisualStyles = false;                       // otherwise Windows ignores our header colors
        grid.BackgroundColor = Back;
        grid.GridColor = Border;
        grid.BorderStyle = BorderStyle.None;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Header;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Text;
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Header;
        grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Text;
        grid.RowHeadersDefaultCellStyle.BackColor = Header;
        grid.DefaultCellStyle.BackColor = Field;
        grid.DefaultCellStyle.ForeColor = Text;
        grid.DefaultCellStyle.SelectionBackColor = Accent;
        grid.DefaultCellStyle.SelectionForeColor = Color.White;
    }

    // 20 = dark title bar. 35 and 36 = caption and text color (Windows 11). A call may fail on older Windows; that is fine.
    private static void SetTitleBar(Form form)
    {
        try
        {
            int useDark = 1;
            if (DwmSetWindowAttribute(form.Handle, 20, ref useDark, 4) != 0)
            {
                DwmSetWindowAttribute(form.Handle, 19, ref useDark, 4);
            }
            int caption = Back.R | (Back.G << 8) | (Back.B << 16);
            int text = Text.R | (Text.G << 8) | (Text.B << 16);
            DwmSetWindowAttribute(form.Handle, 35, ref caption, 4);
            DwmSetWindowAttribute(form.Handle, 36, ref text, 4);
        }
        catch (Exception)
        {
        }
    }
}
