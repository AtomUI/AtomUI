using AtomUI.Theme;
using Avalonia;
using Avalonia.Controls;

namespace AtomUI.ResourceLifecycle.Tests;

internal static partial class Cases
{
    private static async Task ChangeTheme(DemoWindow host,
        List<(Control Control, Observation Row)> controls, DesignLanguageVariant original)
    {
        var next = original.Preset.Split('.')[0] switch
        {
            "AntDesign" => "PrimeNG.Aura",
            "PrimeNG" => "Shadcn.Vega",
            _ => "AntDesign"
        };
        var alternate = new DesignLanguageVariant(next,
            original.Appearance == ThemeAppearance.Light ? ThemeAppearance.Dark : ThemeAppearance.Light,
            !original.Compact);
        var initial = Application.Current!.GetThemeManager()!.CurrentTheme!;
        var changed = await Program.ApplyTheme(host, alternate);
        foreach (var (control, row) in controls)
        {
            row.Check(control.IsLoaded && TopLevel.GetTopLevel(control) == host, "lost on theme change");
            row.Check(initial.Language != changed.Language && initial.Fingerprint != changed.Fingerprint &&
                      initial.Variant.Density != changed.Variant.Density && initial.Appearance != changed.Appearance,
                "theme unchanged");
            row.Tree(control);
        }
        var restored = await Program.ApplyTheme(host, original);
        foreach (var (control, row) in controls)
        {
            row.Check(control.IsLoaded && TopLevel.GetTopLevel(control) == host, "lost on theme restore");
            row.Check(restored.Fingerprint == initial.Fingerprint && restored.Language == initial.Language,
                "theme did not return to its original state");
            row.State = alternate.Key;
            row.Tree(control);
        }
    }
}
