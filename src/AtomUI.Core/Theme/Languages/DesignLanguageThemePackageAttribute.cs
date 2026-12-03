namespace AtomUI.Theme.Languages;

/// <summary>
/// Declares the design language that owns the implicit ControlTheme exports of this assembly.
/// </summary>
/// <param name="languageType">
/// The registered design language implementation.
/// </param>
[AttributeUsage(AttributeTargets.Assembly)]
public sealed class DesignLanguageThemePackageAttribute(Type languageType) : Attribute
{
    /// <summary>
    /// Gets the registered design language implementation.
    /// </summary>
    public Type LanguageType { get; } = languageType;
}
