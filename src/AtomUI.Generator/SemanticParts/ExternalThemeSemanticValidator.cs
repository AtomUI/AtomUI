using Microsoft.CodeAnalysis;

namespace AtomUI.Generator;

/// <summary>
/// Validates language templates against referenced controls without generating their APIs again.
/// </summary>
internal static class ExternalThemeSemanticValidator
{
    internal static void Validate(Compilation compilation, IReadOnlyList<ThemeAssetInfo> localAssets,
                                  Action<Diagnostic> report, CancellationToken cancellationToken)
    {
        var contributions = localAssets.SelectMany(asset => asset.SemanticThemes
            .Where(static theme => theme.Language is not null)
            .Select(theme => (Asset: asset, Theme: theme))).ToArray();
        if (contributions.Length == 0)
        {
            return;
        }

        var resolver = new SemanticPartTypeResolver(compilation, Array.Empty<INamedTypeSymbol>());
        var localPackage = compilation.Assembly.Name;
        var assets = localAssets.Select(asset => (Package: localPackage, Asset: asset)).Concat(SemanticThemeFacts.Read(compilation)).ToArray();
        foreach (var language in contributions.GroupBy(static entry => entry.Theme.Language))
        {
            cancellationToken.ThrowIfCancellationRequested();
            var overrides = new Dictionary<INamedTypeSymbol, Location>(SymbolEqualityComparer.Default);
            foreach (var entry in language)
            {
                if (resolver.ResolveTargetType(entry.Theme.TargetType) is not { } target ||
                    SymbolEqualityComparer.Default.Equals(target.ContainingAssembly, compilation.Assembly))
                {
                    continue;
                }
                overrides[target] = entry.Asset.CreateLocation();
            }
            if (overrides.Count == 0)
            {
                continue;
            }

            foreach (var effective in SelectTemplates(compilation, resolver, language.Key!, assets, cancellationToken))
            {
                ValidateRoutes(effective, resolver, overrides, report, cancellationToken);
            }
        }
    }

    private static void ValidateRoutes(ThemeAssetInfo[] effective, SemanticPartTypeResolver resolver,
        Dictionary<INamedTypeSymbol, Location> overrides, Action<Diagnostic> report, CancellationToken cancellationToken)
    {
        var validator = new SemanticPartTemplateValidator(effective, resolver, report);

        foreach (var pair in overrides)
        {
            var declaration = SemanticControlDeclaration.CreateForThemeTarget(pair.Key, pair.Value, cancellationToken);
            validator.Validate(declaration, declaration.Parts);
        }

        // Revalidate an inherited outer contract when its anchor resolves to an overridden inner owner.
        foreach (var group in effective.SelectMany(static asset => asset.SemanticThemes)
                     .Select(theme => (Theme: theme, Target: resolver.ResolveTargetType(theme.TargetType)))
                     .Where(static entry => entry.Target is not null)
                     .GroupBy(static entry => entry.Target!, SymbolEqualityComparer.Default))
        {
            if (group.Key is not INamedTypeSymbol target || overrides.ContainsKey(target))
            {
                continue;
            }
            var location = overrides.Values.First();
            var declaration = SemanticControlDeclaration.CreateForThemeTarget(target, location, cancellationToken);
            var parts = declaration.Parts.Where(part => part.CrossNestedOwners && part.SelectorRoute is { } route &&
                group.SelectMany(entry => entry.Theme.Templates).SelectMany(static template => template.Markers)
                     .Any(marker => route.Split(' ').Contains("." + marker.SelectorClass, StringComparer.Ordinal) &&
                                    resolver.ResolveMarkerType(marker) is { } inner && overrides.ContainsKey(inner))).ToArray();
            if (parts.Length != 0)
            {
                validator.Validate(declaration, parts);
            }
        }
    }

    private static IEnumerable<ThemeAssetInfo[]> SelectTemplates(Compilation compilation, SemanticPartTypeResolver resolver,
        string language, (string Package, ThemeAssetInfo Asset)[] assets, CancellationToken cancellationToken)
    {
        var languageBase = compilation.GetTypeByMetadataName(TargetMarkConstants.DesignLanguageBase);
        var rootToken = compilation.GetTypeByMetadataName(TargetMarkConstants.LanguageDesignToken);
        INamedTypeSymbol? TokenOf(string owner) => resolver.ResolveTypeIdentity(owner) is { } type
            ? DesignLanguages.DesignLanguageRegistrationGenerator.FindLanguageTokenType(type, languageBase) : null;
        var ancestors = new Dictionary<INamedTypeSymbol, int>(SymbolEqualityComparer.Default);
        for (var token = TokenOf(language)?.BaseType; token is not null && token.SpecialType != SpecialType.System_Object &&
             !SymbolEqualityComparer.Default.Equals(token, rootToken); token = token.BaseType)
        {
            ancestors.Add(token, ancestors.Count + 1);
        }

        var ranks = new Dictionary<string, int>(StringComparer.Ordinal) { [language] = 0 };
        int Rank(string owner)
        {
            if (!ranks.TryGetValue(owner, out var rank))
            {
                rank = TokenOf(owner) is { } token && ancestors.TryGetValue(token, out var depth) ? depth : -1;
                ranks.Add(owner, rank);
            }
            return rank;
        }

        var slots = assets.SelectMany(entry => entry.Asset.SemanticThemes
                .Where(static theme => theme.Language is not null)
                .Select(theme => (entry.Package, Theme: theme, Target: resolver.ResolveTargetType(theme.TargetType), Rank: Rank(theme.Language!))))
            .Where(static entry => entry.Target is not null && entry.Rank >= 0)
            .GroupBy(static entry => entry.Target!, (IEqualityComparer<INamedTypeSymbol>)SymbolEqualityComparer.Default)
            .ToArray();
        return SelectPackages(new HashSet<string>(StringComparer.Ordinal));

        IEnumerable<ThemeAssetInfo[]> SelectPackages(HashSet<string> excluded)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var selected = new Dictionary<INamedTypeSymbol, ThemeAssetSemanticThemeInfo>(SymbolEqualityComparer.Default);
            foreach (var slot in slots)
            {
                var nearest = slot.Where(entry => !excluded.Contains(entry.Package))
                    .GroupBy(static entry => entry.Rank).OrderBy(static group => group.Key).FirstOrDefault();
                if (nearest is null)
                {
                    continue;
                }
                var packages = nearest.Select(static entry => entry.Package).Distinct(StringComparer.Ordinal).ToArray();
                if (packages.Length == 1)
                {
                    selected.Add(slot.Key, nearest.First().Theme);
                    continue;
                }

                // Conflicting optional packages can be enabled separately. Choose whole packages,
                // so every control in the variant sees the same set of registered exports.
                foreach (var keep in packages.Contains(compilation.Assembly.Name) ? new[] { compilation.Assembly.Name } : packages)
                {
                    var next = new HashSet<string>(excluded, StringComparer.Ordinal);
                    next.UnionWith(packages.Where(package => package != keep));
                    foreach (var variant in SelectPackages(next))
                    {
                        yield return variant;
                    }
                }
                yield break;
            }

            bool IsSelected(ThemeAssetSemanticThemeInfo theme)
            {
                if (resolver.ResolveTargetType(theme.TargetType) is { } type && selected.TryGetValue(type, out var winner))
                {
                    // Same-key BasedOn resolves through ordinary resources. Its default template
                    // still contributes until the override supplies an unconditional replacement.
                    return ReferenceEquals(winner, theme) || (theme.Language is null && !winner.OverridesBaseTemplate);
                }
                return theme.Language is null;
            }
            yield return assets.Where(entry => !excluded.Contains(entry.Package))
                .Select(entry => Filter(entry.Asset, IsSelected)).ToArray();
        }
    }

    private static ThemeAssetInfo Filter(ThemeAssetInfo asset, Func<ThemeAssetSemanticThemeInfo, bool> predicate)
    {
        var themes = asset.SemanticThemes.Where(predicate).ToArray();
        return themes.Length == asset.SemanticThemes.Count ? asset :
            ThemeAssetInfo.FromSemanticFacts(asset.AssetPath, themes);
    }
}
