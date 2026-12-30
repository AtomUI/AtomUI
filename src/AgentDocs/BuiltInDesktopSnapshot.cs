using System.ComponentModel;
using System.Reflection;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.DesignLanguages.PrimeNG;
using AtomUI.DesignLanguages.Shadcn;
using AtomUI.Desktop.Controls;
using AtomUI.Desktop.Controls.Themes.AntDesign;
using AtomUI.Desktop.Controls.Themes.PrimeNG;
using AtomUI.Desktop.Controls.Themes.Shadcn;
using AtomUI.Theme;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using AtomUI.Theme.Schema;

[assembly: AssemblyMetadata("AtomUIAgent.Theme.ContractVersion", "1")]
[assembly: AssemblyMetadata("AtomUIAgent.Theme.TokenSnapshotProvider",
    "AtomUI.DesignLanguages.BuiltInDesktopSnapshot::Export")]

namespace AtomUI.DesignLanguages;

/// <summary>
/// Samples the built-in languages with the same desktop controls, using each language's own value packages.
/// </summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class BuiltInDesktopSnapshot
{
    /// <summary>
    /// Compiles the desktop variants of each registered language without named themes or application overrides.
    /// </summary>
    /// <param name="assemblies">
    /// Verified product outputs containing the language and value packages.
    /// </param>
    /// <returns>
    /// One product snapshot with separate language records and unambiguous variant identifiers.
    /// </returns>
    public static string Export(IReadOnlyList<Assembly> assemblies)
    {
        ArgumentNullException.ThrowIfNull(assemblies);
        foreach (var package in new[]
                 {
                     typeof(AntDesignLanguage).Assembly, typeof(AntDesignDataGridExtensions).Assembly,
                     typeof(PrimeNGLanguage).Assembly, typeof(PrimeNGDataGridExtensions).Assembly,
                     typeof(ShadcnLanguage).Assembly, typeof(ShadcnDataGridExtensions).Assembly
                 })
        {
            if (!assemblies.Contains(package))
            {
                throw new ArgumentException($"Missing product output '{package.GetName().Name}'.", nameof(assemblies));
            }
        }

        return DesignTokenSnapshot.Export(
            static builder => builder.UseDesktopDataGrid()
                .UseAntDesign(static language => language.AddDesktopDataGrid())
                .UsePrimeNG(static language => language.AddDesktopDataGrid())
                .UseShadcn(static language => language.AddDesktopDataGrid()),
            Plan,
            static snapshot =>
            {
                Generated.AtomUIControls.GeneratedDesignRoles.Collect(snapshot);
                Generated.AtomUIDesktopControls.GeneratedDesignRoles.Collect(snapshot);
                Generated.AtomUIDesktopControlsDataGrid.GeneratedDesignRoles.Collect(snapshot);
            });
    }

    private static DesignTokenSnapshot.LanguagePlan Plan(DesignLanguageDescriptor language)
    {
        var (packageId, key) = language.Language switch
        {
            AntDesignLanguage => ("AtomUI.DesignLanguages.AntDesign", "ant-design"),
            PrimeNGLanguage => ("AtomUI.DesignLanguages.PrimeNG", "prime-ng"),
            ShadcnLanguage => ("AtomUI.DesignLanguages.Shadcn", "shadcn"),
            _ => throw new InvalidOperationException($"Unmapped desktop language '{language.Id}'.")
        };

        var variants = new List<(string, DesignVariant)>();
        var baseline = language.DefaultVariant(DesignIdiom.Desktop);
        foreach (var style in language.Axes.Styles.OrderByDescending(s => s == baseline.Style))
        {
            // Preserve the published Ant Design day/night IDs. Other styles include their language key.
            var prefix = language.Language is AntDesignLanguage && style == AntDesignLanguage.DefaultStyle
                ? string.Empty : $"{key}-{style.Id.ToLowerInvariant()}-";
            foreach (var density in language.Axes.Densities.OrderByDescending(d => d == baseline.Density))
            {
                var suffix = density == DesignDensity.Default ? string.Empty : "-" + density.Id.ToLowerInvariant();
                var light = baseline with { Style = style, Density = density, Appearance = ThemeAppearance.Light };
                variants.Add((prefix + "day" + suffix, light));
                variants.Add((prefix + "night" + suffix, light with { Appearance = ThemeAppearance.Dark }));
            }
        }
        return new DesignTokenSnapshot.LanguagePlan(packageId, key, variants);
    }
}
