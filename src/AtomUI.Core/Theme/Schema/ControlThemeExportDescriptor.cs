using Avalonia;
using AtomUI.Theme.Languages;

namespace AtomUI.Theme.Schema;

/// <summary>
/// One ControlTheme that a control theme asset exports: the key it is stored under and the type it targets.
/// </summary>
public sealed record ControlThemeExportDescriptor
{
    /// <summary>
    /// Creates an export descriptor.
    /// </summary>
    /// <param name="targetType">
    /// The type the ControlTheme targets. It must derive from <see cref="StyledElement" />.
    /// </param>
    /// <param name="resourceKey">
    /// The key the ControlTheme is stored under in the asset: a <see cref="Type" /> or a <see cref="string" />.
    /// It must not be used by another export of the same registration.
    /// </param>
    /// <exception cref="ArgumentNullException">
    /// An argument is <see langword="null" />.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// The target type does not derive from <see cref="StyledElement" />, or the resource key is neither a
    /// <see cref="Type" /> nor a <see cref="string" />.
    /// </exception>
    public ControlThemeExportDescriptor(Type targetType, object resourceKey)
        : this(targetType, resourceKey, null)
    {
    }

    /// <summary>
    /// Describes a theme export and its optional design language. A language override uses its target type as its key.
    /// </summary>
    /// <param name="targetType">
    /// The styled element targeted by the theme.
    /// </param>
    /// <param name="resourceKey">
    /// The key in the asset dictionary.
    /// </param>
    /// <param name="languageType">
    /// The design language implementation that owns an implicit override.
    /// </param>
    public ControlThemeExportDescriptor(Type targetType, object resourceKey, Type? languageType)
    {
        ArgumentNullException.ThrowIfNull(targetType);
        ArgumentNullException.ThrowIfNull(resourceKey);
        if (!typeof(StyledElement).IsAssignableFrom(targetType))
        {
            throw new ArgumentException("Theme target must derive from StyledElement.", nameof(targetType));
        }
        if (resourceKey is not (Type or string))
        {
            throw new ArgumentException("Theme export keys must be Types or strings.", nameof(resourceKey));
        }
        if (languageType is not null)
        {
            LanguageTokenType = FindLanguageTokenType(languageType);
            if (LanguageTokenType is null)
            {
                throw new ArgumentException("A language theme requires a concrete design language.", nameof(languageType));
            }
            if (!Equals(resourceKey, targetType))
            {
                throw new ArgumentException("A language theme key must match its target type.", nameof(resourceKey));
            }
        }
        TargetType = targetType;
        ResourceKey = resourceKey;
        LanguageType = languageType;
    }

    /// <summary>
    /// The type the ControlTheme targets.
    /// </summary>
    public Type TargetType { get; }
    /// <summary>
    /// The key the ControlTheme is stored under in the asset: a <see cref="Type" /> or a <see cref="string" />.
    /// </summary>
    public object ResourceKey { get; }

    /// <summary>
    /// Gets the design language of an implicit override, or null for an ordinary export.
    /// </summary>
    public Type? LanguageType { get; }

    internal Type? LanguageTokenType { get; }

    private static Type? FindLanguageTokenType(Type language)
    {
        if (language.IsAbstract || language.ContainsGenericParameters || !typeof(DesignLanguage).IsAssignableFrom(language))
        {
            return null;
        }

        for (var type = language.BaseType; type is not null; type = type.BaseType)
        {
            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(DesignLanguage<>))
            {
                return type.GetGenericArguments()[0];
            }
        }
        return null;
    }
}
