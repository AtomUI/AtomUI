using AtomUI.Theme.Compilation;
using AtomUI.Theme.Configuration;
using AtomUI.Theme.Schema;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Styling;

namespace AtomUI.Theme.Resources;

internal sealed class ThemeTokenResourceProvider : ResourceProvider
{
    // Scope this probe to one key in a synchronous resource walk.
    [ThreadStatic]
    private static SourceProbe t_sourceProbe;

    internal enum ResourceOrigin { Missing, Derived, Configured, Application }

    internal readonly record struct SourcedResource(object? Value, ResourceOrigin Origin)
    {
        internal bool IsFixed => Origin is ResourceOrigin.Configured or ResourceOrigin.Application;
    }

    private record struct SourceProbe(object Key, bool ExplicitOnly, ResourceOrigin Origin);

    private static readonly object s_implicitToken = new();

    [ThreadStatic]
    private static object? t_frameworkTokenProbe;
    private static readonly object s_frameworkToken = new();

    private ThemeSnapshot? _snapshot;
    private readonly ThemeContext? _context;

    internal ThemeTokenResourceProvider(ThemeSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        _snapshot = snapshot;
    }

    internal ThemeTokenResourceProvider(ThemeContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public ThemeSnapshot Snapshot => _context?.Snapshot ?? Volatile.Read(ref _snapshot)!;

    public override bool HasResources => true;

    internal readonly record struct ExplicitTokenLookup(object Key, object? FallbackResourceKey = null, object? DefaultValue = null);

    internal static bool TryFindExplicitTokenResource(StyledElement target, object key, out object? value)
    {
        var source = FindSource(target, key, explicitOnly: true);
        value = source.Value;
        return source.IsFixed;
    }

    // Value and origin come from the same winning resource lookup. The ordinary explicit-only probe
    // can still stop at an implicit own token without materializing its control.
    internal static SourcedResource FindSource(StyledElement target, object key, bool explicitOnly = false)
    {
        var previous = t_sourceProbe;
        t_sourceProbe = new SourceProbe(key, explicitOnly, ResourceOrigin.Application);
        try
        {
            if (target.TryFindResource(key, target.ActualThemeVariant, out var value) && !ReferenceEquals(value, s_implicitToken))
            {
                return new SourcedResource(value, t_sourceProbe.Origin);
            }
            return default;
        }
        finally
        {
            t_sourceProbe = previous;
        }
    }

    private static bool ProbeImplicit(bool configured)
    {
        t_sourceProbe.Origin = configured ? ResourceOrigin.Configured : ResourceOrigin.Derived;
        return !configured && t_sourceProbe.ExplicitOnly;
    }

    internal static bool TryFindApplicationResource(StyledElement target, object key, ThemeVariant variant, out object? value)
    {
        var previous = t_frameworkTokenProbe;
        t_frameworkTokenProbe = key;
        try
        {
            return target.TryFindResource(key, variant, out value) && !ReferenceEquals(value, s_frameworkToken);
        }
        finally
        {
            t_frameworkTokenProbe = previous;
        }
    }

    internal bool ContainsToken(object key) => key is ControlTokenResourceKey or ControlOwnTokenResourceKey ||
        Snapshot.GlobalResources.ContainsKey(key) || Snapshot.Registry.TryGetControlResourceSlot(key, out _) ||
        Snapshot.Registry.TryGetEffectiveGlobalKey(key, out _, out _);


    public override bool TryGetResource(object key, ThemeVariant? theme, out object? value)
    {
        if (t_frameworkTokenProbe is { } probe && Equals(key, probe) && ContainsToken(key))
        {
            value = s_frameworkToken;
            return true;
        }
        var snapshot = Snapshot;
        // Every resource lookup passes here; read the thread-static probe once and compare only while one is active.
        var explicitTokenKey = t_sourceProbe.Key;
        var isExplicitProbe = explicitTokenKey is not null && Equals(key, explicitTokenKey);
        if (key is ControlTokenResourceKey controlKey)
        {
            var controlSlot = controlKey.ControlSlot;
            if (!controlKey.IsBound)
            {
                ControlTokenDescriptor? descriptor;
                if (controlKey.ControlType is { } controlType)
                {
                    if (!snapshot.Registry.TryGetControl(controlType, out descriptor))
                    {
                        throw new InvalidOperationException(
                            $"Control type '{controlType.FullName}' is not registered in the active theme schema.");
                    }
                }
                else if (!snapshot.Registry.TryGetControl(controlKey.Identity, out descriptor))
                {
                    throw new InvalidOperationException(
                        $"Control Token identity '{controlKey.Identity}' is not registered in the active theme schema.");
                }
                controlSlot = descriptor.Slot;
            }

            if ((uint)controlSlot >= (uint)snapshot.Controls.Count)
            {
                value = null;
                return false;
            }

            var resourceKey = snapshot.Registry.GetSharedResourceKey(controlKey.Kind);
            return TryGetEffectiveGlobal(snapshot, controlSlot, resourceKey, isExplicitProbe, out value);
        }

        if (key is ControlOwnTokenResourceKey ownKey)
        {
            ControlTokenDescriptor? descriptor;
            var registered = ownKey.ControlType is { } controlType
                ? snapshot.Registry.TryGetControl(controlType, out descriptor)
                : snapshot.Registry.TryGetControl(ownKey.Identity, out descriptor);
            if (!registered || descriptor is null)
            {
                throw new InvalidOperationException(
                    $"Control owner '{ownKey.ControlType?.FullName ?? ownKey.Identity.ToString()}' is not registered in the active theme schema.");
            }
            if (!snapshot.Registry.TryGetControlResourceSlot(ownKey.ResourceKey, out var ownControlSlot) ||
                ownControlSlot != descriptor.Slot)
            {
                throw new InvalidOperationException(
                    $"Own Token resource key '{ownKey.ResourceKey}' does not belong to Control type " +
                    $"'{descriptor.ControlType.FullName}'.");
            }

            return TryGetOwnResource(snapshot, descriptor.Slot, ownKey.ResourceKey, isExplicitProbe, out value);
        }

        if (snapshot.GlobalResources.TryGetValue(key, out value))
        {
            value = isExplicitProbe && ProbeImplicit(ContainsToken(snapshot.EffectiveConfig.GlobalTokens, key))
                ? s_implicitToken
                : ThemeResourceValue.CloneForConsumer(value);
            return true;
        }
        if (snapshot.Registry.TryGetControlResourceSlot(key, out var resourceControlSlot) &&
            (uint)resourceControlSlot < (uint)snapshot.Controls.Count)
        {
            return TryGetOwnResource(snapshot, resourceControlSlot, key, isExplicitProbe, out value);
        }

        if (snapshot.Registry.TryGetEffectiveGlobalKey(key, out var slot, out var globalKey))
        {
            return TryGetEffectiveGlobal(snapshot, slot, globalKey, isExplicitProbe, out value);
        }

        value = null;
        return false;
    }

    private static bool TryGetEffectiveGlobal(ThemeSnapshot snapshot, int controlSlot, object resourceKey,
        bool isExplicitProbe, out object? value)
    {
        snapshot.Registry.NotifyControlFirstUse(controlSlot);
        var cell = snapshot.Controls.GetCell(controlSlot);
        var found = cell.UsesRootSharedResources
            ? snapshot.GlobalResources.TryGetValue(resourceKey, out value)
            : cell.GetValue().TryGetSharedResource(resourceKey, snapshot.GlobalResources, out value);
        if (found && isExplicitProbe &&
            ProbeImplicit(IsExplicitControlGlobalToken(snapshot, controlSlot, resourceKey)))
        {
            // Stop at the winning resource provider even when its value is implicit.
            value = s_implicitToken;
            return true;
        }
        value = ThemeResourceValue.CloneForConsumer(value);
        return found;
    }

    private static bool TryGetOwnResource(ThemeSnapshot snapshot, int slot, object key, bool explicitProbe, out object? value)
    {
        // A registered own token belongs to this provider even when implicit. An explicit-only
        // lookup must stop here just as a normal lookup does, without materializing the cold control.
        if (explicitProbe && ProbeImplicit(IsExplicitOwnToken(snapshot, slot, key)))
        {
            value = s_implicitToken;
            return true;
        }
        snapshot.Registry.NotifyControlFirstUse(slot);
        var found = snapshot.Controls[slot].ControlResources.TryGetValue(key, out value);
        value = ThemeResourceValue.CloneForConsumer(value);
        return found;
    }

    private static bool IsExplicitControlGlobalToken(ThemeSnapshot snapshot, int controlSlot, object key)
    {
        var config = snapshot.EffectiveConfig;
        config.TryGetControl(snapshot.Registry.GetControlIdentity(controlSlot), out var control);
        return (control is not null && ContainsToken(control.GlobalTokens, key)) ||
               (control is not { IsOwnEvaluationUnit: true } && ContainsToken(config.GlobalTokens, key));
    }

    private static bool IsExplicitOwnToken(ThemeSnapshot snapshot, int controlSlot, object key) =>
        snapshot.EffectiveConfig.TryGetControl(snapshot.Registry.GetControlIdentity(controlSlot), out var control) &&
        ContainsToken(control.OwnTokens, key);

    private static bool ContainsToken(IReadOnlyList<NormalizedTokenValue> tokens, object key)
    {
        foreach (var token in tokens)
        {
            if (Equals(key, token.Descriptor.ResourceKey))
            {
                return true;
            }
        }

        return false;
    }

    internal void PrepareSnapshot(ThemeSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        if (_context is not null)
        {
            throw new InvalidOperationException("A context-backed resource provider is updated through its ThemeContext.");
        }
        Volatile.Write(ref _snapshot, snapshot);
    }

    internal void PublishSnapshotChanged()
    {
        RaiseResourcesChanged();
    }

    public void ReplaceSnapshot(ThemeSnapshot snapshot)
    {
        PrepareSnapshot(snapshot);
        PublishSnapshotChanged();
    }
}
