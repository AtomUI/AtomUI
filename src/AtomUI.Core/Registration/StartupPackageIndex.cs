using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using AtomUI.Startup.Data;
using AtomUI.Theme.Schema;

namespace AtomUI.Registration;

/// <summary>
/// Application-owned indexes; the first query that needs the descriptor, the semantic or an asset of a control
/// activates its registration proxy, and a semantic lookup also triggers the first use of the control's package
/// unless <c>notifyFirstUse</c> is <see langword="false" />.
/// </summary>
internal sealed class StartupPackageIndex
{
    private static readonly ConditionalWeakTable<Type, TypeResourceKeys> s_typeKeys = new();
    private readonly Dictionary<string, StartupControlEntry> _byIdentity = new(StringComparer.Ordinal);
    // The same entries keyed by identity parts: token resource lookups resolve a ControlTokenIdentity
    // on every query and must not format "Catalog:Id" to do so.
    private readonly Dictionary<(string Catalog, string Id), StartupControlEntry> _byIdentityParts = new();
    private readonly Dictionary<string, StartupControlEntry> _byType = new(StringComparer.Ordinal);
    private readonly Dictionary<string, StartupControlEntry> _tokenKeyTypes = new(StringComparer.Ordinal);
    private readonly StartupControlEntry[] _controls;
    private readonly StartupControlEntry[] _all;
    private readonly Dictionary<object, int> _manualOwnKeys = new();
    private readonly StartupImage? _image;
    private readonly HashSet<string> _enabledIds;

    private StartupPackageIndex(IReadOnlyList<EnabledControlPackage> packages, StartupImage? image,
        ThemeSchemaRegistry? manualRegistry, IReadOnlyList<ControlSemanticDescriptor>? manualSemantics,
        IReadOnlyList<ControlThemeAssetDescriptor>? manualAssets, StartupPackageIndex? previous = null)
    {
        _image = previous?._image ?? image;
        _enabledIds = packages.Select(package => package.Definition.Id).ToHashSet(StringComparer.Ordinal);
        Packages = packages.ToArray();
        var data = packages.Select(package => previous is null && image is not null
            ? image.GetPackage(package.Definition) : package.Definition.Data).Select((metadata, ordinal) =>
                new StartupPackageData(metadata.Id, metadata.AssemblyName, metadata.Controls,
                    metadata.Assets.Where(asset => packages[ordinal].Definition.ContainsAsset(asset.Id)),
                    metadata.SchemaFingerprint, metadata.GlobalResourceTokens)).ToArray();
        var manual = (previous?._all.Where(entry => entry.Package is null) ?? [])
            .Concat(CreateManualEntries(manualRegistry, manualSemantics ?? [])).ToArray();
        var oldEntries = previous?._all.ToDictionary(entry => entry.Data);
        var manualData = new StartupPackageData("$manual", "$manual", manual.Select(entry => entry.Data),
            (previous?.ManualAssets ?? []).Concat((manualAssets ?? []).Select(DescribeManualAsset)),
            manualRegistry?.Revision.Value ?? 0);
        ManualAssets = manualData.Assets;
        var hasManual = manual.Length != 0 || ManualAssets.Count != 0;
        if (image is null || hasManual || previous is not null)
        {
            StartupManifestLinker.Validate(hasManual ? data.Concat([manualData]) : data,
                Generated.AtomUICore.GeneratedThemeSchema.GetGlobalTokens().Select(token => token.Name));
        }
        CompiledStamp = hasManual || previous is not null ? null : image?.Stamp;
        if (hasManual)
        {
            var fingerprint = new SchemaFingerprintBuilder();
            fingerprint.Add(StartupManifestCodec.Encode(manualData));
            ManualSchemaStamp = fingerprint.Value;
        }
        var all = new List<StartupControlEntry>();
        for (var ordinal = 0; ordinal < packages.Count; ordinal++)
        {
            foreach (var control in data[ordinal].Controls)
            {
                if (!control.Keys.Any(packages[ordinal].Definition.Contains))
                {
                    continue;
                }
                var entry = oldEntries is not null && oldEntries.TryGetValue(control, out var existing)
                    ? existing : new StartupControlEntry(packages[ordinal], control.AssemblyName ?? data[ordinal].AssemblyName, control);
                if (control.HasTokenDescriptor || control.HasSemantic)
                {
                    _byIdentity.Add(control.Identity, entry);
                    _byIdentityParts.Add((control.Catalog, control.Id), entry);
                    _byType.Add(entry.AssemblyName + "|" + control.TypeName, entry);
                }
                all.Add(entry);
            }
        }
        foreach (var entry in manual)
        {
            _byIdentity.Add(entry.Data.Identity, entry);
            _byIdentityParts.Add((entry.Data.Catalog, entry.Data.Id), entry);
            _byType.Add(entry.AssemblyName + "|" + entry.Data.TypeName, entry);
            all.Add(entry);
        }
        _all = all.ToArray();
        _controls = previous is not null
            ? previous.Controls.Concat(all.Where(entry => entry.Data.HasTokenDescriptor && entry.Slot < 0)
                .OrderBy(entry => entry.Data.Catalog, StringComparer.Ordinal).ThenBy(entry => entry.Data.Id, StringComparer.Ordinal)).ToArray()
            : image is null
            ? all.Where(entry => entry.Data.HasTokenDescriptor).OrderBy(entry => entry.Data.Catalog, StringComparer.Ordinal)
                .ThenBy(entry => entry.Data.Id, StringComparer.Ordinal).ToArray()
            : image.ControlOrder.Where(identity => _byIdentity.TryGetValue(identity, out var entry) && entry.Data.HasTokenDescriptor)
                .Select(identity => _byIdentity[identity]).Concat(manual.Where(entry => entry.Data.HasTokenDescriptor)
                    .OrderBy(entry => entry.Data.Catalog, StringComparer.Ordinal).ThenBy(entry => entry.Data.Id, StringComparer.Ordinal)).ToArray();
        if (_controls.Length != all.Count(entry => entry.Data.HasTokenDescriptor))
        {
            throw new InvalidOperationException("Startup image is missing enabled Control slots; rebuild the application.");
        }
        for (var slot = 0; slot < _controls.Length; slot++)
        {
            var entry = _controls[slot];
            if (entry.Slot >= 0 && entry.Slot != slot)
            {
                throw new InvalidOperationException("Existing Control slots cannot be reassigned during package append.");
            }
            entry.Slot = slot;
            if (entry.ManualDescriptor is { } descriptor)
            {
                foreach (var token in descriptor.OwnTokens)
                {
                    _manualOwnKeys.Add(token.ResourceKey, slot);
                }
                if (descriptor.Identity.Keys is { } keys)
                {
                    _tokenKeyTypes.Add(TypeKey(keys.Type), entry);
                }
                continue;
            }
            // Own descriptors name the generated key type explicitly, including external token namespaces.
            // A theme-only owner is local to the package and uses its control's namespace.
            var first = entry.Data.OwnTokens.FirstOrDefault();
            var assembly = first?.KeyAssembly ?? entry.Package!.Definition.Data.AssemblyName;
            var keyType = first?.KeyType ?? entry.Data.TypeName[..(entry.Data.TypeName.LastIndexOf('.') + 1)]
                + "DesignTokens." + entry.Data.Id + "TokenKey";
            _tokenKeyTypes.Add(assembly + "|" + keyType, entry);
        }
        SemanticEntries = all.Where(entry => entry.Data.HasSemantic).ToArray();
        var candidatesByAsset = IndexAssetCandidates(all);
        var assets = new List<StartupAssetEntry>();
        var oldAssets = previous?.Assets.ToDictionary(asset => asset.Data);
        for (var ordinal = 0; ordinal < data.Length; ordinal++)
        {
            var orderedAssets = image is not null && previous is null ? data[ordinal].Assets : data[ordinal].Assets.OrderBy(asset => asset.Phase)
                .ThenBy(asset => asset.Order).ThenBy(asset => asset.Id, StringComparer.Ordinal).ToArray();
            foreach (var asset in orderedAssets)
            {
                // Real TypeMap reachability, including Token-only/Semantic-only triggers, selects
                // the registration proxy. A data string can never make a missing proxy executable.
                if (candidatesByAsset.TryGetValue((packages[ordinal], asset.Id), out var candidates))
                {
                    foreach (var owner in asset.Owners)
                    {
                        if (!_byIdentity.ContainsKey(owner))
                        {
                            throw new InvalidOperationException("Theme asset '" + asset.Id +
                                "' requires an enabled package for Control '" + owner + "'.");
                        }
                    }
                    assets.Add(oldAssets is not null && oldAssets.TryGetValue(asset, out var existingAsset)
                        ? existingAsset : new StartupAssetEntry(asset, candidates.ToArray(), packages[ordinal]));
                }
            }
        }
        Assets = assets.ToArray();
    }

    private static Dictionary<(EnabledControlPackage Package, string AssetId), List<StartupControlEntry>> IndexAssetCandidates(
        IReadOnlyList<StartupControlEntry> entries)
    {
        var result = new Dictionary<(EnabledControlPackage, string), List<StartupControlEntry>>();
        foreach (var entry in entries)
        {
            if (entry.Package is not { } package)
            {
                continue;
            }
            foreach (var assetId in entry.Data.Assets)
            {
                var key = (package, assetId);
                if (!result.TryGetValue(key, out var candidates))
                {
                    candidates = [];
                    result.Add(key, candidates);
                }
                // Preserve registration order and the old Contains semantics if one
                // manifest entry repeats an asset. Its previous addition is still last.
                if (candidates.Count == 0 || !ReferenceEquals(candidates[^1], entry))
                {
                    candidates.Add(entry);
                }
            }
        }
        return result;
    }

    internal static StartupPackageIndex Create(IReadOnlyList<EnabledControlPackage> packages, StartupImage? image = null,
        ThemeSchemaRegistry? manualRegistry = null, IReadOnlyList<ControlSemanticDescriptor>? manualSemantics = null,
        IReadOnlyList<ControlThemeAssetDescriptor>? manualAssets = null) => new(packages, image, manualRegistry, manualSemantics, manualAssets);
    internal StartupPackageIndex Append(IReadOnlyList<EnabledControlPackage> packages,
        ThemeSchemaRegistry? manualRegistry, IReadOnlyList<ControlSemanticDescriptor> manualSemantics,
        IReadOnlyList<ControlThemeAssetDescriptor> manualAssets) =>
        new(Packages.Concat(packages).ToArray(), null, manualRegistry, manualSemantics, manualAssets, this);

    internal IReadOnlyList<EnabledControlPackage> Packages { get; }
    internal IReadOnlyList<StartupControlEntry> Controls => _controls;
    internal IReadOnlyList<StartupControlEntry> SemanticEntries { get; }
    internal IReadOnlyList<StartupAssetEntry> Assets { get; }
    internal IReadOnlyList<StartupAssetData> ManualAssets { get; }
    internal int ControlCount => _controls.Length;
    internal ulong? CompiledStamp { get; }
    internal ulong? ManualSchemaStamp { get; }

    internal void NotifyFirstUse(int slot) => _controls[slot].Package?.FirstUse();

    internal ControlSemanticDescriptor GetSemanticAt(int slot)
    {
        var entry = SemanticEntries[slot];
        var descriptor = entry.GetSemantic();
        entry.Package?.FirstUse();
        return descriptor;
    }

    internal void ThrowIfPackageDisabled(object key)
    {
        if (_image is null)
        {
            return;
        }
        // Every resource lookup miss reaches this check; string keys are matched by name so a miss
        // does not build the "s:" resource key.
        if (key is string name)
        {
            if (_image.TryGetStringResourceOwner(name, out var packageId))
            {
                ThrowIfOwnerDisabled(packageId);
            }
        }
        else if (ResourceKey(key) is { } resourceKey)
        {
            ThrowIfPackageDisabledKey(resourceKey);
        }
    }

    private void ThrowIfPackageDisabledKey(string resourceKey)
    {
        if (_image is not null && _image.TryGetResourceOwner(resourceKey, out var packageId))
        {
            ThrowIfOwnerDisabled(packageId!);
        }
    }

    private void ThrowIfOwnerDisabled(string packageId)
    {
        if (!_enabledIds.Contains(packageId))
        {
            throw new InvalidOperationException("Control package '" + packageId +
                "' is referenced but not enabled. Call its UseXxx() package registration entry before using this resource.");
        }
    }
    internal void Release()
    {
        List<Exception>? failures = null;
        for (var index = Packages.Count - 1; index >= 0; index--)
        {
            try
            {
                Packages[index].Release();
            }
            catch (Exception error)
            {
                (failures ??= []).Add(error);
            }
        }
        if (failures is not null)
        {
            throw new AggregateException("Control package disposal failed.", failures);
        }
    }

    internal bool TryGetControl(Type type, [NotNullWhen(true)] out ControlTokenDescriptor? descriptor)
    {
        if (_byType.TryGetValue(TypeKey(type), out var entry) && entry.Slot >= 0)
        {
            var candidate = entry.GetDescriptor();
            if (candidate.ControlType == type)
            {
                descriptor = candidate;
                return true;
            }
        }
        ThrowIfPackageDisabled(type);
        descriptor = null;
        return false;
    }

    internal bool TryGetControl(ControlTokenIdentity identity, [NotNullWhen(true)] out ControlTokenDescriptor? descriptor)
    {
        if (_byIdentityParts.TryGetValue((identity.Catalog, identity.Id), out var entry) && entry.Slot >= 0)
        {
            var candidate = entry.GetDescriptor();
            if (ControlTokenIdentityCanonicalizer.Matches(identity, candidate.ControlType))
            {
                descriptor = candidate;
                return true;
            }
        }
        ThrowIfPackageDisabledKey("i:" + identity);
        descriptor = null;
        return false;
    }

    internal bool MatchesControlRequirement(ControlTokenIdentity identity, Type ownerType,
        string ownerAssemblyName, string ownerMetadataName)
    {
        if (!_byIdentityParts.TryGetValue((identity.Catalog, identity.Id), out var entry) || entry.Slot < 0 ||
            !entry.Data.HasTokenDescriptor || !ControlTokenIdentityCanonicalizer.Matches(identity, ownerType))
        {
            return false;
        }
        if (entry.ManualDescriptor is { } manual)
        {
            return manual.ControlType == ownerType &&
                   string.Equals(manual.ControlType.FullName, ownerMetadataName, StringComparison.Ordinal) &&
                   string.Equals(manual.ControlType.Assembly.GetName().Name, ownerAssemblyName, StringComparison.Ordinal);
        }
        return string.Equals(entry.AssemblyName, ownerAssemblyName, StringComparison.Ordinal) &&
               string.Equals(entry.Data.TypeName, ownerMetadataName, StringComparison.Ordinal) &&
               string.Equals(ownerType.Assembly.GetName().Name, ownerAssemblyName, StringComparison.Ordinal);
    }

    internal bool TryGetSemantic(Type type, [NotNullWhen(true)] out ControlSemanticDescriptor? descriptor, bool notifyFirstUse = true)
    {
        if (_byType.TryGetValue(TypeKey(type), out var entry) && entry.Data.HasSemantic)
        {
            var candidate = entry.GetSemantic();
            if (candidate.ControlType == type)
            {
                if (notifyFirstUse)
                {
                    entry.Package?.FirstUse();
                }
                descriptor = candidate;
                return true;
            }
        }
        ThrowIfPackageDisabled(type);
        descriptor = null;
        return false;
    }

    internal bool TryGetSemantic(ControlTokenIdentity identity, [NotNullWhen(true)] out ControlSemanticDescriptor? descriptor, bool notifyFirstUse = true)
    {
        if (_byIdentityParts.TryGetValue((identity.Catalog, identity.Id), out var entry) && entry.Data.HasSemantic)
        {
            var candidate = entry.GetSemantic();
            if (ControlTokenIdentityCanonicalizer.Matches(identity, candidate.ControlType))
            {
                if (notifyFirstUse)
                {
                    entry.Package?.FirstUse();
                }
                descriptor = candidate;
                return true;
            }
        }
        ThrowIfPackageDisabledKey("i:" + identity);
        descriptor = null;
        return false;
    }

    internal bool TryGetOwnResourceSlot(object key, out int slot)
    {
        if (_manualOwnKeys.TryGetValue(key, out slot))
        {
            return true;
        }
        if (key is Enum value && TryGetKeyOwner(value.GetType(), out slot))
        {
            var ownSlot = ~(int)key;
            if ((uint)ownSlot < (uint)_controls[slot].Data.OwnTokens.Count)
            {
                return true;
            }
        }
        slot = -1;
        return false;
    }

    internal bool TryGetKeyOwner(Type keyType, out int slot)
    {
        if (_tokenKeyTypes.TryGetValue(TypeKey(keyType), out var entry) &&
            entry.GetDescriptor().Identity.Keys?.Type == keyType)
        {
            slot = entry.Slot;
            return true;
        }
        slot = -1;
        return false;
    }

    private static TypeResourceKeys GetTypeKeys(Type type) =>
        s_typeKeys.GetValue(type, static owner => new TypeResourceKeys(owner));

    internal static string TypeKey(Type type) => GetTypeKeys(type).Key;
    internal static string? ResourceKey(object key) => key switch
    {
        Type type => GetTypeKeys(type).ResourceKey,
        string name => "s:" + name,
        _ => null
    };

    // Values contain only strings: the weak Type key must remain collectible together
    // with its assembly. Do not retain the Type or an application in this cache value.
    private sealed class TypeResourceKeys
    {
        internal TypeResourceKeys(Type type)
        {
            Key = type.Assembly.GetName().Name + "|" + type.FullName;
            ResourceKey = "t:" + Key;
        }

        internal string Key { get; }
        internal string ResourceKey { get; }
    }

    private static StartupAssetData DescribeManualAsset(ControlThemeAssetDescriptor asset) =>
        new(asset.AssetId, asset.AssetUri.ToString(), 1, 0, null,
            asset.RequiredTokenOwners.Select(owner => owner.ToString()),
            asset.SemanticThemeBindings.Select(binding => binding.OwnerIdentity.ToString()),
            asset.ExportedThemes.Where(export => export.LanguageType is null).Select(export => ResourceKey(export.ResourceKey)!),
            asset.RequiredTokenOwners.Select(owner => OwnerData(owner, owner.OwnerType!)),
            asset.SemanticThemeBindings.Select(binding => new StartupSemanticBindingData(
                OwnerData(binding.OwnerIdentity, binding.OwnerIdentity.OwnerType!),
                new StartupSemanticThemeData(binding.PropertyName, binding.TargetType.Assembly.GetName().Name!, binding.TargetType.FullName!))),
            asset.ExportedThemes.Where(export => export.LanguageType is not null).Select(export =>
                new StartupLanguageThemeData(TypeKey(export.LanguageType!), TypeKey(export.LanguageTokenType!), ResourceKey(export.ResourceKey)!)));

    private static StartupOwnerData OwnerData(ControlTokenIdentity identity, Type type) =>
        new(identity.ToString(), type.Assembly.GetName().Name!, type.FullName!);

    private static StartupControlEntry[] CreateManualEntries(ThemeSchemaRegistry? registry,
        IReadOnlyList<ControlSemanticDescriptor> semantics)
    {
        _ = new SemanticPartRegistry(semantics);
        var owners = new Dictionary<Type, (ControlTokenDescriptor? Token, ControlSemanticDescriptor? Semantic)>();
        foreach (var descriptor in registry?.Controls ?? [])
        {
            owners.Add(descriptor.ControlType, (descriptor, null));
        }
        foreach (var semantic in semantics)
        {
            owners.TryGetValue(semantic.ControlType, out var owner);
            if (owner.Token is { } token && token.Identity != semantic.Identity)
            {
                throw new ThemeSchemaException("Manual semantic and Token owners have different identities: " + semantic.Identity);
            }
            owners[semantic.ControlType] = (owner.Token, semantic);
        }
        return owners.Select(pair =>
        {
            var identity = pair.Value.Token?.Identity ?? pair.Value.Semantic!.Identity;
            var assembly = pair.Key.Assembly.GetName().Name!;
            var tokens = pair.Value.Token?.OwnTokens.Select(token => new StartupTokenData(token.Name,
                token.ValueType.FullName!, token.ResourceKey.GetType().FullName!, token.ResourceKey.ToString()!, token.ResourceKey.GetType().Assembly.GetName().Name!)) ?? [];
            var data = new StartupControlData(identity.Catalog, identity.Id, pair.Key.FullName!, ["manual:" + identity],
                tokens, pair.Value.Semantic is not null, pair.Value.Token is not null, assemblyName: assembly,
                semanticThemes: pair.Value.Semantic?.Parts.Where(part => part.Theme is not null).Select(part =>
                    new StartupSemanticThemeData(part.Theme!.PropertyName, part.Theme.TargetType.Assembly.GetName().Name!, part.Theme.TargetType.FullName!)));
            return new StartupControlEntry(null, assembly, data, pair.Value.Token, pair.Value.Semantic);
        }).ToArray();
    }
}

internal sealed class StartupControlEntry
{
    private readonly object _gate = new();
    private MaterializedControlFragment? _fragment;
    private ControlTokenDescriptor? _descriptor;
    private ControlSemanticDescriptor? _semantic;
    private bool _materializing;

    internal StartupControlEntry(EnabledControlPackage? package, string assemblyName, StartupControlData data,
        ControlTokenDescriptor? manualDescriptor = null, ControlSemanticDescriptor? manualSemantic = null)
    {
        Package = package;
        AssemblyName = assemblyName;
        Data = data;
        ManualDescriptor = manualDescriptor;
        _semantic = manualSemantic;
    }

    internal EnabledControlPackage? Package { get; }
    internal ControlTokenDescriptor? ManualDescriptor { get; }
    internal string AssemblyName { get; }
    internal StartupControlData Data { get; }
    internal int Slot { get; set; } = -1;
    internal ControlTokenIdentity Identity => new(Data.Catalog, Data.Id);

    // Descriptors are immutable and published once with release semantics; a warm query reads them
    // without the gate. The first materialization, its failure and recursion detection stay locked.
    internal ControlTokenDescriptor GetDescriptor()
    {
        if (Volatile.Read(ref _descriptor) is { } published)
        {
            return published;
        }
        lock (_gate)
        {
            if (_descriptor is not null)
            {
                return _descriptor;
            }
            var descriptor = ManualDescriptor ?? Materialize().Controls.SingleOrDefault(control =>
                control.Identity == Identity && control.ControlType.FullName == Data.TypeName &&
                control.ControlType.Assembly.GetName().Name == AssemblyName);
            if (descriptor is null || Slot < 0)
            {
                throw new InvalidOperationException("Registration proxy does not satisfy its Control manifest: " + Data.Identity);
            }
            var bound = descriptor.Slot == Slot ? descriptor : descriptor.Bind(Slot);
            Volatile.Write(ref _descriptor, bound);
            return bound;
        }
    }

    internal ControlSemanticDescriptor GetSemantic()
    {
        if (Volatile.Read(ref _semantic) is { } published)
        {
            return published;
        }
        lock (_gate)
        {
            if (_semantic is not null)
            {
                return _semantic;
            }
            var semantic = Materialize().Semantics.SingleOrDefault(semantic =>
                semantic.Identity == Identity && semantic.ControlType.FullName == Data.TypeName &&
                semantic.ControlType.Assembly.GetName().Name == AssemblyName) ??
                throw new InvalidOperationException("Registration proxy does not satisfy its semantic manifest: " + Data.Identity);
            Volatile.Write(ref _semantic, semantic);
            return semantic;
        }
    }

    internal MaterializedControlFragment Materialize()
    {
        lock (_gate)
        {
            if (_fragment is not null)
            {
                return _fragment;
            }
            if (_materializing)
            {
                throw new InvalidOperationException("Recursive Control registration materialization: " + Data.Identity);
            }
            _materializing = true;
            try
            {
                var package = Package ?? throw new InvalidOperationException("Manual descriptors have no registration proxy.");
                ControlRegistrationFragmentAttribute? fragment = null;
                foreach (var key in Data.Keys)
                {
                    if (package.Definition.Contains(key) && (fragment = package.Definition.Resolve(key)) is not null)
                    {
                        break;
                    }
                }
                if (fragment is null)
                {
                    throw new InvalidOperationException("Control package proxy was not selected: " + Data.Identity);
                }
                var builder = new ControlPackageRegistrationBuilder();
                fragment.Add(builder);
                _fragment = builder.CompleteFragment();
                if (StartupEventSource.Log.IsEnabled())
                {
                    StartupEventSource.Log.FragmentMaterialized(package.Definition.Id, Data.TypeName);
                }
                return _fragment;
            }
            finally
            {
                _materializing = false;
            }
        }
    }
}

internal sealed class StartupAssetEntry(StartupAssetData data, StartupControlEntry[] candidates, EnabledControlPackage package)
{
    internal StartupAssetData Data { get; } = data;
    internal EnabledControlPackage Package { get; } = package;

    internal IEnumerable<object> GetExportKeys()
        => GetExports().Select(export => export.ResourceKey);

    internal IEnumerable<ControlThemeExportDescriptor> GetExports()
    {
        foreach (var candidate in candidates)
        {
            var descriptor = candidate.Materialize().Assets.FirstOrDefault(asset => asset.AssetId == Data.Id);
            if (descriptor is not null)
            {
                return descriptor.ExportedThemes;
            }
        }
        return [];
    }

    internal ControlThemeResourceRegistration GetRegistration()
    {
        foreach (var candidate in candidates)
        {
            var registration = candidate.Materialize().Resources.FirstOrDefault(resource => resource.AssetId == Data.Id);
            if (registration is not null)
            {
                return registration;
            }
        }
        throw new InvalidOperationException("Selected package proxy did not provide theme asset: " + Data.Id);
    }
}

internal sealed record MaterializedControlFragment(
    IReadOnlyList<ControlTokenDescriptor> Controls,
    IReadOnlyList<ControlSemanticDescriptor> Semantics,
    IReadOnlyList<ControlThemeAssetDescriptor> Assets,
    IReadOnlyList<ControlThemeResourceRegistration> Resources);
