using AtomUI.Registration;
using AtomUI.Startup.Data;
using AtomUI.Theme.Schema;
using Avalonia.Controls;
using Avalonia.Styling;

namespace AtomUI.Theme.Resources;

/// <summary>
/// Application-owned resource layer. The manifest lookup only narrows the candidate assets; a package
/// provider is materialized when a lookup first probes that asset.
/// </summary>
internal sealed class StartupResourceProvider : IResourceProvider
{
    private ResourceIndex _resources;
    private ResourceIndex? _stagedIndex;
    private readonly WeakReference<ThemeManager>? _themeManager;
    private readonly Dictionary<StartupAssetEntry, DeferredControlThemeResourceProvider> _materialized = [];
    private readonly ThemeResourceOwnerBridge _bridge = new();
    private IResourceHost? _owner;

    internal StartupResourceProvider(StartupPackageIndex index, ThemeManager? themeManager = null)
    {
        _resources = new ResourceIndex(index);
        _themeManager = themeManager is null ? null : new WeakReference<ThemeManager>(themeManager);
    }

    internal void RunUpdate(Action update) => _bridge.RunUpdate(update);

    internal ResourceIndex CurrentIndex => _resources;
    internal static ResourceIndex PrepareIndex(StartupPackageIndex index) => new(index);
    internal void CommitIndex(ResourceIndex index) => _resources = index;
    internal void StageIndex(ResourceIndex? index) => _stagedIndex = index;

    private ResourceIndex ActiveIndex => _stagedIndex is { } staged &&
        _themeManager?.TryGetTarget(out var manager) == true && manager.PackageReadUpdate?.IsCandidateRead == true
            ? staged : _resources;

    internal void ReleaseUnusedResources()
    {
        var active = _resources.Index.Assets.ToHashSet();
        var failures = new List<Exception>();
        foreach (var pair in _materialized.Where(pair => !active.Contains(pair.Key)).ToArray())
        {
            _materialized.Remove(pair.Key);
            ThemeResourceOwnerBridge.TryCleanup(() => ((IResourceProvider)pair.Value).RemoveOwner(_bridge), failures);
        }
        ThemeResourceOwnerBridge.ThrowFailures(failures);
    }

    public IResourceHost? Owner => _owner;
    public event EventHandler? OwnerChanged;
    public bool HasResources => ActiveIndex.Index.Assets.Count != 0;

    public bool TryGetResource(object key, ThemeVariant? theme, out object? value)
    {
        var resources = ActiveIndex;
        List<int>? known = null;
        string? typeIdentity = null;
        if (key is string name)
        {
            resources.KnownNames.TryGetValue(name, out known);
        }
        else if (StartupPackageIndex.ResourceKey(key) is { } identity)
        {
            typeIdentity = identity;
            resources.Known.TryGetValue(identity, out known);
        }
        var knownIndex = 0;
        var unknownIndex = 0;
        while (knownIndex < (known?.Count ?? 0) || unknownIndex < resources.Unknown.Count)
        {
            var knownOrdinal = known is not null && knownIndex < known.Count ? known[knownIndex] : -1;
            var unknownOrdinal = unknownIndex < resources.Unknown.Count ? resources.Unknown[unknownIndex] : -1;
            var ordinal = knownOrdinal > unknownOrdinal ? known![knownIndex++] : resources.Unknown[unknownIndex++];
            var asset = resources.Index.Assets[ordinal];
            if (typeIdentity is not null && asset.Data.IsLanguageThemeKey(typeIdentity))
            {
                continue;
            }
            if (TryGetAssetResource(asset, key, theme, out value))
            {
                if (value is ControlTheme controlTheme && _themeManager?.TryGetTarget(out var manager) == true)
                {
                    manager.NotifyControlThemeResolved(key, controlTheme);
                }
                return true;
            }
        }
        resources.Index.ThrowIfPackageDisabled(key);
        value = null;
        return false;
    }

    internal bool HasTypedThemeExport(Type type)
    {
        var resources = ActiveIndex;
        var key = StartupPackageIndex.ResourceKey(type)!;
        return resources.TypedThemeExports.Contains(key) || resources.LanguageThemeKeys.Contains(key);
    }

    internal StartupAssetEntry? FindLanguageTheme(Type language, Type styleKey) => ActiveIndex.LanguageThemes.GetValueOrDefault(
        new StartupLanguageThemeData(StartupPackageIndex.TypeKey(language), StartupPackageIndex.ResourceKey(styleKey)!));

    internal bool HasLanguageThemeKey(Type styleKey) => ActiveIndex.LanguageThemeKeys.Contains(StartupPackageIndex.ResourceKey(styleKey)!);

    internal ControlTheme GetLanguageTheme(StartupAssetEntry asset, Type styleKey)
    {
        if (TryGetAssetResource(asset, styleKey, null, out var resource) &&
            resource is ControlTheme theme && theme.TargetType == styleKey)
        {
            return theme;
        }
        throw new ThemeSchemaException($"Language theme asset '{asset.Data.Id}' has no ControlTheme for '{styleKey}'.");
    }

    internal IEnumerable<Type> GetLanguageThemeTypes() => ActiveIndex.Index.Assets.Where(asset => asset.Data.LanguageThemes.Count != 0)
        .SelectMany(asset => asset.GetExports()).Where(export => export.LanguageType is not null).Select(export => export.TargetType);

    internal int MaterializeAssets()
    {
        foreach (var asset in _resources.Index.Assets)
        {
            GetProvider(asset).EnsureLoaded(asset.GetExportKeys());
        }
        return _resources.Index.Assets.Count;
    }

    private bool TryGetAssetResource(StartupAssetEntry asset, object key, ThemeVariant? theme, out object? value)
    {
        if (_stagedIndex is not null && _themeManager?.TryGetTarget(out var manager) == true &&
            manager.PackageReadUpdate is { IsCandidateRead: true } update && update.OwnsExistingAsset(asset))
        {
            return TryGetCommittedAssetResource(update, asset, key, theme, out value);
        }
        return GetProvider(asset).TryGetResource(key, theme, out value);
    }

    private bool TryGetCommittedAssetResource(ThemeManager.PackageUpdate update, StartupAssetEntry asset,
        object key, ThemeVariant? theme, out object? value)
    {
        // Isolate captured parameters here: a lambda in the ordinary lookup method allocates
        // its display class before the staging guard. Protect the full query, including AddDeferred.
        var found = false;
        object? captured = null;
        update.RunCommittedRead(() => found = GetProvider(asset).TryGetResource(key, theme, out captured));
        value = captured;
        return found;
    }

    private DeferredControlThemeResourceProvider GetProvider(StartupAssetEntry asset)
    {
        asset.Package.FirstUse();
        return _materialized.TryGetValue(asset, out var provider) ? provider : CreateProvider(asset);
    }

    private DeferredControlThemeResourceProvider CreateProvider(StartupAssetEntry asset)
    {
        // Owner rollback captures the new provider; keep that closure on the cold creation path.
        var registration = asset.GetRegistration();
        var provider = new DeferredControlThemeResourceProvider(registration.AssetId, registration.Factory,
            registration.ResourceKeys, asset.Package.Definition.Id);
        try
        {
            ((IResourceProvider)provider).AddOwner(_bridge);
        }
        catch (Exception error)
        {
            var failures = new List<Exception> { error };
            ThemeResourceOwnerBridge.TryCleanup(() => ((IResourceProvider)provider).RemoveOwner(_bridge), failures);
            ThemeResourceOwnerBridge.ThrowFailures(failures);
            throw;
        }
        _materialized.Add(asset, provider);
        return provider;
    }

    public void AddOwner(IResourceHost owner)
    {
        ArgumentNullException.ThrowIfNull(owner);
        if (_owner is not null)
        {
            throw new InvalidOperationException("Startup resource layer already has an owner.");
        }
        _owner = owner;
        try
        {
            _bridge.RunUpdate(() => _bridge.SetOwner(owner));
            OwnerChanged?.Invoke(this, EventArgs.Empty);
            if (HasResources)
            {
                owner.NotifyHostedResourcesChanged(ResourcesChangedEventArgs.Create());
            }
        }
        catch (Exception error)
        {
            _owner = null;
            var failures = new List<Exception> { error };
            ThemeResourceOwnerBridge.TryCleanup(DetachResources, failures);
            ThemeResourceOwnerBridge.ThrowFailures(failures);
        }
    }

    public void RemoveOwner(IResourceHost owner)
    {
        ArgumentNullException.ThrowIfNull(owner);
        if (!ReferenceEquals(owner, _owner))
        {
            return;
        }
        _owner = null;
        var failures = new List<Exception>();
        ThemeResourceOwnerBridge.TryCleanup(() => OwnerChanged?.Invoke(this, EventArgs.Empty), failures);
        ThemeResourceOwnerBridge.TryCleanup(DetachResources, failures);
        if (HasResources)
        {
            ThemeResourceOwnerBridge.TryCleanup(() => owner.NotifyHostedResourcesChanged(ResourcesChangedEventArgs.Create()), failures);
        }
        ThemeResourceOwnerBridge.ThrowFailures(failures);
    }

    private void DetachResources()
    {
        _bridge.RunUpdate(() =>
        {
            var failures = new List<Exception>();
            foreach (var provider in _materialized.Values)
            {
                ThemeResourceOwnerBridge.TryCleanup(() => ((IResourceProvider)provider).RemoveOwner(_bridge), failures);
            }
            _materialized.Clear();
            ThemeResourceOwnerBridge.TryCleanup(() => _bridge.SetOwner(null), failures);
            ThemeResourceOwnerBridge.ThrowFailures(failures);
        });
    }
    internal sealed class ResourceIndex
    {
        internal ResourceIndex(StartupPackageIndex index)
        {
            Index = index;
            TypedThemeExports = new HashSet<string>(StringComparer.Ordinal);
            for (var ordinal = index.Assets.Count - 1; ordinal >= 0; ordinal--)
            {
                var asset = index.Assets[ordinal].Data;
                foreach (var theme in asset.LanguageThemes)
                {
                    if (!LanguageThemes.TryAdd(theme, index.Assets[ordinal]))
                    {
                        throw new ThemeSchemaException($"Conflicting language theme '{theme.LanguageType}' / '{theme.ResourceKey}' " +
                            $"in '{LanguageThemes[theme].Data.Id}' and '{asset.Id}'.");
                    }
                    LanguageThemeKeys.Add(theme.ResourceKey);
                }
                foreach (var export in asset.Exports)
                {
                    if (export.StartsWith("t:", StringComparison.Ordinal))
                    {
                        TypedThemeExports.Add(export);
                    }
                }
                if (asset.ResourceKeys is not { } keys)
                {
                    Unknown.Add(ordinal);
                    continue;
                }
                foreach (var key in keys)
                {
                    if (asset.IsLanguageThemeKey(key))
                    {
                        continue;
                    }
                    // String resource keys ("s:" + name) are indexed by name so lookups never concatenate.
                    if (key.StartsWith("s:", StringComparison.Ordinal))
                    {
                        Add(KnownNames, key.Substring(2), ordinal);
                    }
                    else
                    {
                        Add(Known, key, ordinal);
                    }
                }
            }
        }

        private static void Add(Dictionary<string, List<int>> map, string key, int ordinal)
        {
            if (!map.TryGetValue(key, out var matches))
            {
                matches = [];
                map.Add(key, matches);
            }
            matches.Add(ordinal);
        }
        internal StartupPackageIndex Index { get; }
        internal HashSet<string> TypedThemeExports { get; }
        internal Dictionary<StartupLanguageThemeData, StartupAssetEntry> LanguageThemes { get; } = new();
        internal HashSet<string> LanguageThemeKeys { get; } = new(StringComparer.Ordinal);
        internal Dictionary<string, List<int>> Known { get; } = new(StringComparer.Ordinal);
        internal Dictionary<string, List<int>> KnownNames { get; } = new(StringComparer.Ordinal);
        internal List<int> Unknown { get; } = [];
    }

}
