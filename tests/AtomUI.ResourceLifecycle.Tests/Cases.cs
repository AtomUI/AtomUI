using System.Reflection;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.VisualTree;
using AtomWindow = AtomUI.Desktop.Controls.Window;

namespace AtomUI.ResourceLifecycle.Tests;

/// <summary>
/// Hosts the selected lifecycle samples in a visible native window throughout the release checks.
/// </summary>
public partial class DemoWindow : AtomWindow
{
    /// <summary>
    /// Creates the shared sample surface before the first native frame.
    /// </summary>
    public DemoWindow()
    {
        InitializeComponent();
    }
}

internal static partial class Cases
{
    private static readonly string[] Assemblies =
    [
        "AtomUI.Native", "AtomUI.Localization", "AtomUI.Core", "AtomUI.Controls.Shared", "AtomUI.Controls",
        "AtomUI.Desktop.Controls", "AtomUI.Desktop.Controls.DataGrid", "AtomUI.Desktop.Controls.ColorPicker",
        "AtomUI.Desktop.Controls.Extras", "AtomUI.Icons.AntDesign"
    ];

    // Test-side inventory also includes parts which can only be obtained from their actual owner.
    internal static readonly Type[] Types = Assemblies.SelectMany(name => Assembly.Load(name).GetTypes())
        .Where(t => typeof(Control).IsAssignableFrom(t) && !t.IsAbstract)
        .OrderBy(t => t.FullName, StringComparer.Ordinal).ToArray();

    private static bool IsIcon(Type t) => t.Assembly.GetName().Name == "AtomUI.Icons.AntDesign";

    private static bool Standalone(Type t) => t.IsVisible && !t.ContainsGenericParameters &&
        t.GetConstructor(Type.EmptyTypes) != null &&
        !typeof(TopLevel).IsAssignableFrom(t) && !typeof(Avalonia.Controls.Primitives.Popup).IsAssignableFrom(t);

    internal static object Paths(Type t) => new
    {
        basic = Standalone(t) ? new[] { "construct", "mount-hide-remount-replace" } : [],
        windows = Standalone(t) ? new[] { "replace-close-window" } : [],
        themes = Standalone(t) ? new[] { "live-theme-roundtrip" } : [],
        owner = Inventory.Value.Where(s => s.Target == t).Select(s => new
        {
            path = s.Path, isolated = IsIsolated(s), group = s.Group,
            subject = (s.Subject ?? s.Target).FullName,
            participants = Parts(s).Select(part => part.FullName)
        }),
        startup = t == typeof(AtomUI.Controls.SplashWindow) ? new[] { "startup-close" } : [],
        requiresOwner = !Standalone(t)
    };

    private static IEnumerable<Type> SelectedTypes() =>
        Types.Where(Standalone).Where(t => Program.Filter is "*" || t.FullName == Program.Filter ||
                                      t.Name == Program.Filter || Program.Filter == "icons" && IsIcon(t) ||
                                      Program.Filter == "widgets" && !IsIcon(t));

    internal static async Task Run(AtomWindow workspace, DesignLanguageVariant? roundTrip)
    {
        var types = SelectedTypes().ToArray();
        var host = new DemoWindow();
        host.Show();
        await Program.Frame(host);
        try
        {
            for (var cycle = 0; cycle < Program.Repeats; cycle++)
            {
                foreach (var group in types.GroupBy(IsIcon))
                {
                    foreach (var batch in group.Chunk(group.Key ? 160 : 12))
                    {
                        var rows = new List<Observation>();
                        if (roundTrip == null)
                        {
                            foreach (var type in batch)
                            {
                                var row = new Observation(type.FullName!, "construct", cycle);
                                rows.Add(row);
                                CreateOnly(type, row);
                            }
                        }
                        await ShowBatch(host, batch, rows, cycle, roundTrip);
                        await Observation.Finish(host, rows);
                    }
                }
            }
        }
        finally
        {
            host.Close();
            await Program.Frame(workspace);
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void CreateOnly(Type type, Observation row)
    {
        row.Track(Activator.CreateInstance(type)!);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static async Task ShowBatch(DemoWindow host, Type[] types, List<Observation> rows, int cycle,
        DesignLanguageVariant? roundTrip)
    {
        Program.Write("begin", new { types = types.Select(t => t.Name), cycle });
        host.Scenario.Text = $"{Program.Variant} · {types[0].Name} … {types[^1].Name}";
        var parent = host.Samples;
        parent.Columns = IsIcon(types[0]) ? 16 : Math.Min(types.Length, 3);
        var controls = new List<(Control Control, Observation Row)>();
        foreach (var type in types)
        {
            var path = roundTrip == null ? "mount-hide-remount-replace" : "live-theme-roundtrip";
            var sample = new Observation(type.FullName!, path, cycle);
            rows.Add(sample);
            var control = (Control)Activator.CreateInstance(type)!;
            if (control is ContentControl { Content: null } content)
            {
                content.Content = new TextBlock { Text = type.Name };
            }
            control.DataContext = new object();
            controls.Add((control, sample));
            parent.Children.Add(control);
        }
        await Program.Frame(host);
        foreach (var (control, row) in controls)
        {
            row.Check(control.IsLoaded && TopLevel.GetTopLevel(control) == host, "first attachment");
            row.Tree(control);
        }
        if (roundTrip is { } original)
        {
            await ChangeTheme(host, controls, original);
        }
        foreach (var (control, _) in controls)
        {
            control.IsVisible = false;
        }
        await Program.Frame(host);
        parent.Children.Clear();
        await Program.Frame(host);
        foreach (var (control, row) in controls)
        {
            row.Check(!control.IsLoaded && TopLevel.GetTopLevel(control) == null, "temporary detach");
            control.DataContext = new object();
            control.IsVisible = true;
            parent.Children.Add(control);
        }
        await Program.Frame(host);
        foreach (var (control, row) in controls)
        {
            row.Check(control.IsLoaded && TopLevel.GetTopLevel(control) == host, "reattach");
        }
        parent.Children.Clear();
        await Program.Frame(host);
        foreach (var (control, row) in controls)
        {
            row.Check(!control.IsLoaded && TopLevel.GetTopLevel(control) == null, "final detach");
        }
    }
}
