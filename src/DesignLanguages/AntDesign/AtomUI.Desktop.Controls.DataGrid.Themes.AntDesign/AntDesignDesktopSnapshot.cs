#if ATOMUI_AGENT_DOCS
using System.ComponentModel;
using System.Reflection;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Theme;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;

[assembly: AssemblyMetadata("AtomUIAgent.Theme.ContractVersion", "1")]
[assembly: AssemblyMetadata("AtomUIAgent.Theme.TokenSnapshotProvider",
    "AtomUI.Desktop.Controls.Themes.AntDesign.AntDesignDesktopSnapshot::Export")]

namespace AtomUI.Desktop.Controls.Themes.AntDesign;

/// <summary>
/// Captures the built-in Ant Design desktop baseline. This value package already references the desktop
/// and data grid packages, so the language itself stays independent of controls.
/// </summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class AntDesignDesktopSnapshot
{
    /// <summary>
    /// Evaluates the default style in both appearances and densities, without a named theme or user overrides.
    /// </summary>
    /// <param name="assemblies">
    /// Product outputs supplied by the snapshot worker, including this value package.
    /// </param>
    /// <returns>
    /// Token values and the visual roles declared by the registered packages.
    /// </returns>
    public static string Export(IReadOnlyList<Assembly> assemblies)
    {
        ArgumentNullException.ThrowIfNull(assemblies);
        if (!assemblies.Contains(typeof(AntDesignDesktopSnapshot).Assembly))
        {
            throw new ArgumentException("The Ant Design desktop snapshot requires its value package.", nameof(assemblies));
        }

        var style = AntDesignLanguage.DefaultStyle;
        return DesignTokenSnapshot.Export(
            static builder => builder.UseDesktopDataGrid().UseAntDesign(static language => language.AddDesktopDataGrid()),
            "AtomUI.DesignLanguages.AntDesign", "ant-design",
            [
                ("day", new DesignVariant(style, ThemeAppearance.Light, DesignDensity.Default, DesignIdiom.Desktop)),
                ("night", new DesignVariant(style, ThemeAppearance.Dark, DesignDensity.Default, DesignIdiom.Desktop)),
                ("day-compact", new DesignVariant(style, ThemeAppearance.Light, DesignDensity.Compact, DesignIdiom.Desktop)),
                ("night-compact", new DesignVariant(style, ThemeAppearance.Dark, DesignDensity.Compact, DesignIdiom.Desktop))
            ],
            static snapshot =>
            {
                Generated.AtomUIDesktopControls.GeneratedDesignRoles.Collect(snapshot);
                Generated.AtomUIDesktopControlsDataGrid.GeneratedDesignRoles.Collect(snapshot);
            });
    }
}
#endif
