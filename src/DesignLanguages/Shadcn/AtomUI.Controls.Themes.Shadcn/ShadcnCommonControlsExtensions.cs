using AtomUI.Generated.AtomUIControlsThemesShadcn;
using AtomUI.DesignLanguages.Shadcn;
using AtomUI.Theme.Languages;

[assembly: DesignLanguageThemePackage(typeof(ShadcnLanguage))]

namespace AtomUI.Controls.Themes.Shadcn;

/// <summary>
/// Provides <see cref="AddCommonControls" />, the entry point that adds the shadcn values of the shared controls.
/// </summary>
public static class ShadcnCommonControlsExtensions
{
    /// <summary>
    /// Registers the shadcn values of the shared controls (<c>AtomUI.Controls</c>). The idiom value packages call
    /// it (<c>AddDesktopControls</c>); the shared controls are enabled by the idiom's control package.
    /// </summary>
    public static DesignLanguageBuilder<ShadcnLanguage> AddCommonControls(this DesignLanguageBuilder<ShadcnLanguage> language)
    {
        ArgumentNullException.ThrowIfNull(language);
        GeneratedControlTokenRuleRegistration.Register(language.Theme);
        return language;
    }
}
