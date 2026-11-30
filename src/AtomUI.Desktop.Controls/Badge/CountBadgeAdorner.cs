using AtomUI.Desktop.Controls.Primitives;
using Avalonia.Data;
using AtomUI.Controls.Commons;
using AtomUI.Desktop.Controls.DesignTokens;

namespace AtomUI.Desktop.Controls;

internal class CountBadgeAdorner : AbstractCountBadgeAdorner
{
    /// <summary>
    /// The label's effective foreground when this adorner draws its instance fill.
    /// </summary>
    public static BindingBase LabelForeground { get; } =
        SurfaceForegroundBinding.ForSolidLabel(CountBadgeTokenKind.TextColor, BadgeColorProperty);

    public static BadgeShadowTokenResourceKeys IndicatorShadowTokenResourceKeys { get; } =
        new(CountBadgeTokenKind.ShadowColor, CountBadgeTokenKind.ShadowSize);
}
