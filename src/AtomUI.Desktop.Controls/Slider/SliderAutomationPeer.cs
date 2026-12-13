using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Exposes a <see cref="Slider" /> to UI Automation as a slider control.
/// </summary>
public class SliderAutomationPeer : RangeBaseAutomationPeer
{
    /// <summary>
    /// Creates the peer for a slider.
    /// </summary>
    /// <param name="owner">
    /// The slider to expose to UI Automation.
    /// </param>
    public SliderAutomationPeer(Slider owner) : base(owner)
    {
    }

    /// <summary>
    /// Returns <c>Slider</c> as the class name reported to UI Automation clients.
    /// </summary>
    protected override string GetClassNameCore()
    {
        return "Slider";
    }

    /// <summary>
    /// Reports the UI Automation control type <see cref="AutomationControlType.Slider" />.
    /// </summary>
    protected override AutomationControlType GetAutomationControlTypeCore()
    {
        return AutomationControlType.Slider;
    }

    /// <inheritdoc />
    public override bool IsReadOnly => !Owner.IsEffectivelyEnabled || ((Slider)Owner).IsRangeMode;

    /// <inheritdoc />
    protected override object? GetProviderCore(Type providerType)
    {
        // In range mode the handles provide independent bounds. The scalar value is inactive.
        if (providerType == typeof(IRangeValueProvider) && ((Slider)Owner).IsRangeMode)
        {
            return null;
        }
        return base.GetProviderCore(providerType);
    }
}
