using AtomUI.Controls;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Exposes each range handle as a separate value bounded by its neighbours.
/// </summary>
public class SliderThumbAutomationPeer : ControlAutomationPeer, IRangeValueProvider
{
    /// <summary>
    /// Creates the peer for a slider handle.
    /// </summary>
    public SliderThumbAutomationPeer(SliderThumb owner) : base(owner)
    {
    }

    private Slider? Slider => Owner.TemplatedParent as Slider;
    private int Index => ((SliderThumb)Owner).HandleIndex;

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Thumb;

    /// <inheritdoc />
    protected override bool IsContentElementCore() => Slider is { IsRangeMode: true };

    /// <inheritdoc />
    protected override object? GetProviderCore(Type providerType)
    {
        if (providerType == typeof(IRangeValueProvider) && Slider is not { IsRangeMode: true })
        {
            return null;
        }
        return base.GetProviderCore(providerType);
    }

    #region 实现 IRangeValueProvider 接口

    bool IRangeValueProvider.IsReadOnly => !Owner.IsEffectivelyEnabled || Slider is not { IsRangeMode: true };

    double IRangeValueProvider.Minimum => Bounds.minimum;

    double IRangeValueProvider.Maximum => Bounds.maximum;

    double IRangeValueProvider.SmallChange => Slider?.SmallChange ?? 0;

    double IRangeValueProvider.LargeChange => Slider?.LargeChange ?? 0;

    double IRangeValueProvider.Value =>
        Slider is { } slider && Index < slider.EffectiveRange.Count ? slider.EffectiveRange[Index] : 0;

    void IRangeValueProvider.SetValue(double value)
    {
        if (Owner.IsEffectivelyEnabled && Slider is { IsRangeMode: true } slider)
        {
            slider.MoveHandle(Index, value);
        }
    }

    #endregion

    private (double minimum, double maximum) Bounds => Slider is { } slider
        ? SliderRangeMath.GetHandleBounds(slider.EffectiveRange, Index, slider.Minimum, slider.Maximum)
        : default;
}
