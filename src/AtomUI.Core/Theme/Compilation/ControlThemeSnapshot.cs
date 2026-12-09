using AtomUI.Theme.Languages;
using AtomUI.Theme.Schema;

namespace AtomUI.Theme.Compilation;

internal sealed class ControlThemeSnapshot
{
    internal ControlThemeSnapshot(
        int controlSlot,
        DesignVariant variant,
        IReadOnlyDictionary<int, object?> effectiveGlobalTokenDelta,
        IReadOnlyDictionary<object, object?> effectiveGlobalResourceDelta,
        TokenValueTable controlTokenValues,
        IReadOnlyDictionary<object, object?> controlResources,
        GlobalTokenReadSet? globalReads = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(controlSlot);
        ArgumentNullException.ThrowIfNull(effectiveGlobalTokenDelta);
        ArgumentNullException.ThrowIfNull(effectiveGlobalResourceDelta);
        ArgumentNullException.ThrowIfNull(controlTokenValues);
        ArgumentNullException.ThrowIfNull(controlResources);

        ControlSlot                  = controlSlot;
        Variant                      = variant;
        EffectiveGlobalTokenDelta    = effectiveGlobalTokenDelta;
        EffectiveGlobalResourceDelta = effectiveGlobalResourceDelta;
        ControlTokenValues           = controlTokenValues;
        ControlResources             = controlResources;
        GlobalReads                  = globalReads;
        EstimatedRetainedBytes        = ThemeRetainedBytesEstimator.EstimateControl(this);
    }

    internal int ControlSlot { get; }
    /// <summary>
    /// The variant the control's tokens were evaluated in: the scope's, or the appearance and density its own
    /// configuration fixes. Run-time rules of the control view are chosen for this same variant.
    /// </summary>
    internal DesignVariant Variant { get; }

    internal ThemeAppearance Appearance => Variant.Appearance;
    internal IReadOnlyDictionary<int, object?> EffectiveGlobalTokenDelta { get; }
    internal IReadOnlyDictionary<object, object?> EffectiveGlobalResourceDelta { get; }
    internal TokenValueTable ControlTokenValues { get; }
    internal IReadOnlyDictionary<object, object?> ControlResources { get; }

    /// <summary>
    /// The global token slots the control's derivation read, when its result depends on nothing else of the scope:
    /// no global override, no own evaluation unit and no global token written to the view by the control token rule.
    /// <see langword="null" /> otherwise; then a child unit always derives the control again.
    /// </summary>
    internal GlobalTokenReadSet? GlobalReads { get; }
    internal long EstimatedRetainedBytes { get; }

    internal T GetEffectiveGlobalValue<T>(TokenValueTable globalValues, int slot)
    {
        if (EffectiveGlobalTokenDelta.TryGetValue(slot, out var value))
        {
            if (value is T typed)
            {
                return (T)ThemeResourceValue.CloneForConsumer(typed)!;
            }

            if (value is null && default(T) is null)
            {
                return default!;
            }

            throw new InvalidCastException(
                $"Control global Token slot {slot} contains '{value?.GetType().FullName ?? "null"}', not '{typeof(T).FullName}'.");
        }

        return globalValues.Get<T>(slot);
    }

    internal bool TryGetSharedResource(
        object resourceKey,
        IReadOnlyDictionary<object, object?> globalResources,
        out object? value)
    {
        return EffectiveGlobalResourceDelta.TryGetValue(resourceKey, out value) ||
               globalResources.TryGetValue(resourceKey, out value);
    }
}
