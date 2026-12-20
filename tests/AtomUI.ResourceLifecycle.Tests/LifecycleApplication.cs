using AtomUI.Controls;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.DesignLanguages.PrimeNG;
using AtomUI.DesignLanguages.Shadcn;
using AtomUI.Desktop.Controls;
using AtomUI.Localization;
using AtomUI.Theme;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.ResourceLifecycle.Tests;

internal sealed partial class LifecycleApplication : Application
{
    internal static void Configure(IAtomUIBuilder builder)
    {
        builder.WithApplicationId("AtomUI.ResourceLifecycle");
        builder.UseLanguages(LanguageTags.EnUS, [LanguageTags.EnUS]);
        builder.UseDesktopControls();
        builder.UseDesktopExtras();
        builder.UseDesktopColorPicker();
        builder.UseDesktopDataGrid();
        builder.UseAntDesign(static language => language.WithDefaultTheme(AntDesignThemes.DaybreakBlue));
        builder.UsePrimeNG();
        builder.UseShadcn();
        builder.WithInitialDesignLanguage<AntDesignLanguage>();
        builder.UseSplash(SplashMode.Always, splash => splash.WithTitle("AtomUI · Resource lifecycle"));
        builder.UseMainWindow(static _ => Task.FromResult<Avalonia.Controls.Window>(new DemoWindow()));
    }
}

internal readonly record struct DesignLanguageVariant(string Preset, ThemeAppearance Appearance, bool Compact)
{
    private static readonly string[] Presets =
    [
        "AntDesign", "PrimeNG.Aura", "PrimeNG.Lara", "PrimeNG.Nora",
        "Shadcn.Vega", "Shadcn.Nova", "Shadcn.Maia", "Shadcn.Lyra",
        "Shadcn.Mira", "Shadcn.Luma", "Shadcn.Sera", "Shadcn.Rhea"
    ];

    internal string Key => $"{Preset}.{Appearance}.{(Compact ? "Compact" : "Normal")}";

    internal static IEnumerable<DesignLanguageVariant> All =>
        from preset in Presets
        from appearance in new[] { ThemeAppearance.Light, ThemeAppearance.Dark }
        from compact in new[] { false, true }
        select new DesignLanguageVariant(preset, appearance, compact);

    internal ThemeRequest Request(IThemeManager manager)
    {
        var parts = Preset.Split('.');
        var language = manager.Languages.Single(l => l.Id == parts[0]);
        var style = parts.Length > 1 ? new DesignStyle(parts[1]) : language.DefaultStyle;
        var selection = ThemeSelection.Of(language.Id, style).WithAppearance(Appearance);
        if (Compact)
        {
            selection = selection.WithDensity(DesignDensity.Compact);
        }
        return ThemeSelectionResolver.Resolve(manager.Languages, manager.Themes, selection).Request;
    }
}
