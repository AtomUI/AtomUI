using AtomUI.Registration;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Schema;
using Avalonia.Controls;

namespace AtomUI.Theme.Resources;

/// <summary>
/// Selects implicit theme assets by design language and validates inherited slots before resources acquire an owner.
/// </summary>
internal sealed class LanguageThemeIndex
{
    private readonly Dictionary<(string Language, string Style), (string AssetId, object? Provider)> _themes = new();
    private readonly Dictionary<(string Token, string Style), (string Language, string? OtherLanguage)> _inherited = new();
    private readonly HashSet<string> _styleKeys = new(StringComparer.Ordinal);

    internal LanguageThemeIndex(StartupPackageIndex index, IReadOnlyList<IResourceProvider> manualResources,
        IReadOnlyList<DesignLanguageDescriptor> languages)
    {
        // The declaration owns the slot. Only an explicitly identified factory can serve it.
        var manualProviders = index.ManualAssets.Any(static asset => asset.LanguageThemes.Count != 0)
            ? manualResources.OfType<DeferredControlThemeResourceProvider>()
                .ToDictionary(static provider => provider.AssetId, StringComparer.Ordinal)
            : null;
        var assets = index.Assets.Where(static asset => asset.Data.LanguageThemes.Count != 0)
            .Select(static asset => (Data: asset.Data, Provider: (object?)asset))
            .Concat(index.ManualAssets.Where(static data => data.LanguageThemes.Count != 0)
                .Select(data => (Data: data, Provider: (object?)manualProviders!.GetValueOrDefault(data.Id))))
            .OrderBy(static asset => asset.Data.Id, StringComparer.Ordinal);
        var languageTokens = new Dictionary<string, string>(StringComparer.Ordinal);
        var ambiguousStyles = new HashSet<string>(StringComparer.Ordinal);
        foreach (var (data, provider) in assets)
        {
            foreach (var theme in data.LanguageThemes)
            {
                var slot = (theme.LanguageType, theme.ResourceKey);
                if (!_themes.TryAdd(slot, (data.Id, provider)))
                {
                    throw new ThemeSchemaException($"Conflicting language theme '{theme.LanguageType}' / '{theme.ResourceKey}' " +
                        $"in '{_themes[slot].AssetId}' and '{data.Id}'.");
                }
                if (!languageTokens.TryAdd(theme.LanguageType, theme.LanguageTokenType) &&
                    languageTokens[theme.LanguageType] != theme.LanguageTokenType)
                {
                    throw new ThemeSchemaException($"Language theme '{theme.LanguageType}' declares different language Token types.");
                }

                _styleKeys.Add(theme.ResourceKey);
                var inheritedSlot = (theme.LanguageTokenType, theme.ResourceKey);
                if (!_inherited.TryAdd(inheritedSlot, (theme.LanguageType, null)))
                {
                    var (first, other) = _inherited[inheritedSlot];
                    _inherited[inheritedSlot] = (first, other ?? theme.LanguageType);
                    ambiguousStyles.Add(theme.ResourceKey);
                }
            }
        }

        foreach (var entry in _themes.Values)
        {
            if (entry.Provider is null)
            {
                throw new ThemeSchemaException($"Language theme asset '{entry.AssetId}' requires a resource factory registered with that asset ID.");
            }
        }
        var ambiguousKeys = ambiguousStyles.Order(StringComparer.Ordinal).ToArray();
        foreach (var language in languages)
        {
            var owner = StartupPackageIndex.TypeKey(language.Language.GetType());
            if (languageTokens.TryGetValue(owner, out var declaredToken) &&
                declaredToken != StartupPackageIndex.TypeKey(language.LanguageTokenType))
            {
                throw new ThemeSchemaException($"Language theme '{owner}' declares an incompatible language Token type.");
            }
            foreach (var key in ambiguousKeys)
            {
                _ = Find(language, key);
            }
        }
    }

    internal bool Contains(string style) => _styleKeys.Contains(style);

    internal object? Find(DesignLanguageDescriptor language, string style)
    {
        if (!_styleKeys.Contains(style))
        {
            return null;
        }
        if (_themes.TryGetValue((StartupPackageIndex.TypeKey(language.Language.GetType()), style), out var exact))
        {
            return exact.Provider;
        }
        for (var token = language.LanguageTokenType.BaseType;
             token is not null && token != typeof(LanguageDesignToken);
             token = token.BaseType)
        {
            if (!_inherited.TryGetValue((StartupPackageIndex.TypeKey(token), style), out var candidate))
            {
                continue;
            }
            if (candidate.OtherLanguage is { } other)
            {
                throw new ThemeSchemaException($"Language '{language.Id}' has ambiguous inherited theme '{style}' " +
                    $"from '{candidate.Language}' in '{_themes[(candidate.Language, style)].AssetId}' " +
                    $"and '{other}' in '{_themes[(other, style)].AssetId}'.");
            }
            return _themes[(candidate.Language, style)].Provider;
        }
        return null;
    }

    internal IEnumerable<Type> GetStyleTypes() =>
        _themes.Values.Select(static entry => entry.Provider!).Distinct(ReferenceEqualityComparer.Instance)
            .SelectMany(static asset => asset is StartupAssetEntry startup
                ? startup.GetExports()
                : ((DeferredControlThemeResourceProvider)asset).Exports)
            .Where(static export => export.LanguageType is not null)
            .Select(static export => export.TargetType);
}
