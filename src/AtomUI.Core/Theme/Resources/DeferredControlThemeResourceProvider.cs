using Avalonia.Controls;
using Avalonia.Styling;
using AtomUI.Theme.Schema;

namespace AtomUI.Theme.Resources;

/// <summary>
/// A lazy proxy for a static theme resource. Its local owner bridge keeps the bindings of the inner
/// dictionaries working, and the first load does not broadcast the whole resource tree to the host.
/// As in the rest of the Avalonia resource system, this type is accessed on the UI thread only.
/// </summary>
internal sealed class DeferredControlThemeResourceProvider : IResourceProvider
{
    private readonly string _assetId;
    private readonly string _packageId;
    private readonly IReadOnlyList<ControlThemeExportDescriptor>? _exports;
    private readonly Func<IResourceProvider> _factory;
    private readonly ThemeResourceOwnerBridge _ownerBridge;
    private IResourceProvider? _inner;
    private IResourceHost? _owner;
    private bool _isLoading;

    internal DeferredControlThemeResourceProvider(string assetId, Func<IResourceProvider> factory,
        IReadOnlySet<object>? resourceKeys = null, string? packageId = null, IReadOnlyList<ControlThemeExportDescriptor>? exports = null)
    {
        _assetId = assetId;
        _packageId = packageId ?? string.Empty;
        _exports = exports;
        _factory = factory;
        ResourceKeys = resourceKeys;
        _ownerBridge = new ThemeResourceOwnerBridge();
    }

    // Explicit validation uses the same attached owner and factory path, including empty-key
    // dictionaries. Export lookups also instantiate typed-theme AddDeferred entries.
    internal void EnsureLoaded(IEnumerable<object>? exportedKeys = null)
    {
        var resources = Load();
        foreach (var key in (ResourceKeys ?? Enumerable.Empty<object>()).Concat(Exports.Select(export => export.ResourceKey))
            .Concat(exportedKeys ?? []).Distinct())
        {
            resources.TryGetResource(key, ThemeVariant.Default, out _);
            resources.TryGetResource(key, ThemeVariant.Light, out _);
            resources.TryGetResource(key, ThemeVariant.Dark, out _);
        }
    }

    internal bool IsLoaded => _inner is not null;
    internal string AssetId => _assetId;
    internal IReadOnlySet<object>? ResourceKeys { get; }
    internal IReadOnlyList<ControlThemeExportDescriptor> Exports => _exports ?? [];

    internal bool IsLanguageThemeKey(object key)
    {
        for (var index = 0; index < Exports.Count; index++)
        {
            var export = Exports[index];
            if (export.LanguageType is not null && Equals(export.ResourceKey, key))
            {
                return true;
            }
        }
        return false;
    }
    public IResourceHost? Owner => _owner;
    public bool HasResources => _inner?.HasResources ?? true;
    public event EventHandler? OwnerChanged;

    public bool TryGetResource(object key, ThemeVariant? theme, out object? value)
    {
        // Same as ResourceInclude: a lookup that re-enters this provider through the global resource table while the
        // inner provider is being created is treated as a miss.
        if (_isLoading)
        {
            value = null;
            return false;
        }
        return Load().TryGetResource(key, theme, out value);
    }

    void IResourceProvider.AddOwner(IResourceHost owner)
    {
        ArgumentNullException.ThrowIfNull(owner);
        if (_owner is not null)
        {
            throw new InvalidOperationException("The resource provider already has a parent.");
        }
        _owner = owner;
        try
        {
            if (_inner is not null)
            {
                AttachInnerOwner();
            }
            OwnerChanged?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception exception)
        {
            // Keep the original attach exception and the exceptions thrown by the rollback. The stored owner is cleared
            // first, so the provider has left this attach before the inner provider is detached.
            var failures = new List<Exception> { exception };
            _owner = null;
            ThemeResourceOwnerBridge.TryCleanup(() => DetachInnerOwner(_inner), failures);
            ThemeResourceOwnerBridge.ThrowFailures(failures);
        }
    }

    void IResourceProvider.RemoveOwner(IResourceHost owner)
    {
        if (!ReferenceEquals(_owner, owner))
        {
            return;
        }
        _owner = null;
        var failures = new List<Exception>();
        ThemeResourceOwnerBridge.TryCleanup(() => DetachInnerOwner(_inner), failures);
        ThemeResourceOwnerBridge.TryCleanup(() => OwnerChanged?.Invoke(this, EventArgs.Empty), failures);
        ThemeResourceOwnerBridge.ThrowFailures(failures);
    }

    private IResourceProvider Load()
    {
        if (_inner is { } loaded)
        {
            return loaded;
        }
        _isLoading = true;
        try
        {
            _ownerBridge.RunUpdate(() =>
            {
                _inner = _factory() ?? throw new InvalidOperationException(
                    $"Theme resource factory '{_assetId}' returned null.");
                if (_owner is not null)
                {
                    AttachInnerOwner();
                }
            });
        }
        catch (Exception exception)
        {
            var failures = new List<Exception> { exception };
            var failed = _inner;
            _inner = null;
            ThemeResourceOwnerBridge.TryCleanup(() => DetachInnerOwner(failed), failures);
            ThemeResourceOwnerBridge.ThrowFailures(failures);
        }
        finally
        {
            _isLoading = false;
        }
        if (StartupEventSource.Log.IsEnabled())
        {
            StartupEventSource.Log.ThemeAssetMaterialized(_packageId, _assetId);
        }
        return _inner!;
    }

    private void AttachInnerOwner()
    {
        _ownerBridge.RunUpdate(() =>
        {
            _ownerBridge.SetOwner(_owner);
            _inner!.AddOwner(_ownerBridge);
        });
    }

    private void DetachInnerOwner(IResourceProvider? inner)
    {
        _ownerBridge.RunUpdate(() =>
        {
            var failures = new List<Exception>();
            try
            {
                ThemeResourceOwnerBridge.TryCleanup(() => inner?.RemoveOwner(_ownerBridge), failures);
            }
            finally
            {
                ThemeResourceOwnerBridge.TryCleanup(() => _ownerBridge.SetOwner(null), failures);
            }
            ThemeResourceOwnerBridge.ThrowFailures(failures);
        });
    }
}
