using AtomUI.Generated.AtomUIDesktopControlsThemesAntDesign;
using AtomUI.Controls.Themes.AntDesign;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Theme.Languages;

[assembly: DesignLanguageThemePackage(typeof(AntDesignLanguage))]

namespace AtomUI.Desktop.Controls.Themes.AntDesign;

/// <summary>
/// Provides the entry point that adds the Ant Design values of the desktop controls to an Ant Design
/// language builder.
/// </summary>
public static class AntDesignDesktopControlsExtensions
{
    /// <summary>
    /// Adds the Ant Design values of the desktop controls and of the shared controls they build on. The control package
    /// itself is enabled by the application (<c>UseDesktopControls()</c>).
    /// </summary>
    public static DesignLanguageBuilder<AntDesignLanguage> AddDesktopControls(this DesignLanguageBuilder<AntDesignLanguage> language)
    {
        ArgumentNullException.ThrowIfNull(language);
        language.AddCommonControls();
        GeneratedControlTokenRuleRegistration.Register(language.Theme);
        return language;
    }
}
